using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WinFormsApp1
{
    public enum TokKind { Ident, Number, Str, Punct }

    public class Token
    {
        public TokKind Kind;
        public string Text = string.Empty;
        public int Line;
    }

    public class VarInfo
    {
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
        public char Group { get; set; } // 'P', 'M', 'C', 'T'
        public bool InIO { get; set; }

        public int Span => Count > 0 ? Count - 1 : 0;
    }

    public class DataFlowResult
    {
        public const double A1 = 1.0;
        public const double A2 = 2.0;
        public const double A3 = 3.0;
        public const double A4 = 0.5;

        public List<VarInfo> Variables { get; set; } = new List<VarInfo>();

        public int TotalSpan => Variables.Sum(v => v.Span);

        public List<string> GetNames(char group, bool ioOnly)
        {
            return Variables
                .Where(v => v.Group == group && (!ioOnly || v.InIO))
                .Select(v => v.Name)
                .ToList();
        }

        public int CountIn(char group, bool ioOnly)
        {
            return GetNames(group, ioOnly).Count;
        }

        public double GetChapinQ(bool ioOnly)
        {
            return A1 * CountIn('P', ioOnly) +
                   A2 * CountIn('M', ioOnly) +
                   A3 * CountIn('C', ioOnly) +
                   A4 * CountIn('T', ioOnly);
        }
    }

    internal class Parser
    {
        private string code = string.Empty;
        public string Code => code;

        public FileReadResult ReadCode(string filePath)
        {
            try
            {
                code = File.ReadAllText(filePath);
                return new FileReadResult
                {
                    ErrorCode = FileReadErrorCode.Success,
                    Message = "Файл успешно прочитан."
                };
            }
            catch (Exception ex)
            {
                return new FileReadResult
                {
                    ErrorCode = FileReadErrorCode.UnknownError,
                    Message = ex.Message
                };
            }
        }

        public DataFlowResult Analyze()
        {
            return AnalyzeGoCode(code);
        }

        private static readonly HashSet<string> Keywords = new HashSet<string>(new string[] {
            "break","case","chan","const","continue","default","defer","else","fallthrough",
            "for","func","go","goto","if","import","interface","map","package","range",
            "return","select","struct","switch","type","var" });

        private static readonly HashSet<string> Predeclared = new HashSet<string>(new string[] {
            "bool","byte","complex64","complex128","error","float32","float64","int","int8",
            "int16","int32","int64","rune","string","uint","uint8","uint16","uint32","uint64",
            "uintptr","any","comparable","true","false","iota","nil","append","cap","clear",
            "close","complex","copy","delete","imag","len","make","max","min","new","panic",
            "print","println","real","recover","_" });

        private static readonly HashSet<string> StdPackages = new HashSet<string>(new string[] {
            "fmt","math","os","strings","strconv","sort","time","bufio","errors","rand",
            "sync","unicode","bytes","io","bits","utf8","big","cmplx","slices","maps" });

        private static readonly HashSet<string> AssignOps = new HashSet<string>(new string[] {
            "=",":=","+=","-=","*=","/=","%=","&=","|=","^=","<<=",">>=","&^=" });

        private static readonly HashSet<string> StopWords = new HashSet<string>(new string[] {
            "if","for","switch","else","case","default","go","defer","return","select","var","const" });

        private static readonly HashSet<string> OutputFuncs = new HashSet<string>(new string[] {
            "Print","Println","Printf","Fprint","Fprintln","Fprintf" });

        private static readonly HashSet<string> InputFuncs = new HashSet<string>(new string[] {
            "Scan","Scanln","Scanf","Fscan","Fscanln","Fscanf","Sscan","Sscanln","Sscanf" });

        public static DataFlowResult AnalyzeGoCode(string source)
        {
            List<Token> t = Tokenize(source);
            int n = t.Count;

            HashSet<string> packages = new HashSet<string>(StdPackages);
            CollectImports(t, packages);

            bool[] isVar = new bool[n];
            for (int i = 0; i < n; i++) isVar[i] = IsVariableToken(t, i, packages);

            bool[] defOnly = new bool[n];
            HashSet<string> assigned = new HashSet<string>();
            HashSet<string> control = new HashSet<string>();
            HashSet<string> io = new HashSet<string>();

            for (int i = 0; i < n; i++)
            {
                Token tk = t[i];
                if (tk.Kind == TokKind.Ident && (tk.Text == "var" || tk.Text == "const"))
                    MarkVarNames(t, i, isVar, defOnly, null);
                else if (tk.Kind == TokKind.Ident && tk.Text == "func")
                    MarkFuncParams(t, i, isVar, defOnly);
                else if (tk.Kind == TokKind.Punct &&
                         (AssignOps.Contains(tk.Text) || tk.Text == "++" || tk.Text == "--"))
                    MarkTargets(t, i, isVar, defOnly, assigned);
            }

            for (int i = 0; i < n; i++)
            {
                int open = -1;
                bool isIn = false, isOut = false;
                if (t[i].Kind == TokKind.Ident && Is(t, i + 1, ".") && i + 3 < n &&
                    t[i + 2].Kind == TokKind.Ident && Is(t, i + 3, "(") && packages.Contains(t[i].Text))
                {
                    string nm = t[i + 2].Text;
                    isOut = OutputFuncs.Contains(nm);
                    isIn = InputFuncs.Contains(nm);
                    open = i + 3;
                }
                else if (t[i].Kind == TokKind.Ident && (t[i].Text == "print" || t[i].Text == "println") &&
                         Is(t, i + 1, "(") && !Is(t, i - 1, "."))
                {
                    isOut = true;
                    open = i + 1;
                }
                if (open < 0 || (!isIn && !isOut)) continue;

                int end = MatchParen(t, open);
                for (int k = open + 1; k < end; k++)
                {
                    if (!isVar[k]) continue;
                    io.Add(t[k].Text);
                    if (isIn && Is(t, k - 1, "&")) defOnly[k] = true;
                }
            }

            // Передача адреса &x в подпрограмму (кроме Scan) - переменная модифицируется
            for (int i = 0; i + 1 < n; i++)
            {
                if (!Is(t, i, "&") || !isVar[i + 1] || defOnly[i + 1]) continue;
                bool unary = i == 0 ||
                             (t[i - 1].Kind == TokKind.Punct && t[i - 1].Text != ")" && t[i - 1].Text != "]");
                if (unary) assigned.Add(t[i + 1].Text);
            }

            for (int i = 0; i < n; i++)
            {
                if (t[i].Kind != TokKind.Ident) continue;
                string kw = t[i].Text;

                if (kw == "if" || kw == "switch")
                {
                    int end = HeaderEnd(t, i + 1, false);
                    if (end > i + 1)
                    {
                        List<int[]> seg = Segments(t, i + 1, end);
                        int[] last = seg[seg.Count - 1];
                        AddControl(t, last[0], last[1], isVar, control);
                    }
                }
                else if (kw == "for")
                {
                    int end = HeaderEnd(t, i + 1, false);
                    if (end <= i + 1) continue;
                    int rangeAt = -1;
                    int depth = 0;
                    for (int k = i + 1; k < end; k++)
                    {
                        if (t[k].Kind == TokKind.Punct)
                        {
                            if (t[k].Text == "(" || t[k].Text == "[") depth++;
                            else if (t[k].Text == ")" || t[k].Text == "]") depth--;
                        }
                        else if (depth == 0 && t[k].Kind == TokKind.Ident && t[k].Text == "range")
                        {
                            rangeAt = k;
                            break;
                        }
                    }
                    if (rangeAt >= 0)
                    {
                        AddControl(t, rangeAt + 1, end, isVar, control);
                    }
                    else
                    {
                        List<int[]> seg = Segments(t, i + 1, end);
                        if (seg.Count >= 2) AddControl(t, seg[1][0], seg[1][1], isVar, control);
                        else AddControl(t, seg[0][0], seg[0][1], isVar, control);
                    }
                }
                else if (kw == "case")
                {
                    int end = HeaderEnd(t, i + 1, true);
                    AddControl(t, i + 1, end, isVar, control);
                }
            }

            DataFlowResult res = new DataFlowResult();
            Dictionary<string, VarInfo> map = new Dictionary<string, VarInfo>();
            HashSet<string> used = new HashSet<string>();

            for (int k = 0; k < n; k++)
            {
                if (!isVar[k]) continue;
                string name = t[k].Text;
                if (!map.TryGetValue(name, out VarInfo? vi))
                {
                    vi = new VarInfo { Name = name };
                    map[name] = vi;
                    res.Variables.Add(vi);
                }
                vi.Count++;
                if (!defOnly[k]) used.Add(name);
            }

            foreach (VarInfo v in res.Variables)
            {
                if (control.Contains(v.Name)) v.Group = 'C';
                else if (!used.Contains(v.Name)) v.Group = 'T';
                else if (assigned.Contains(v.Name)) v.Group = 'M';
                else v.Group = 'P';
                v.InIO = io.Contains(v.Name);
            }
            return res;
        }

        private static bool Is(List<Token> t, int i, string text)
        {
            return i >= 0 && i < t.Count && t[i].Kind == TokKind.Punct && t[i].Text == text;
        }

        private static int MatchParen(List<Token> t, int open)
        {
            int depth = 0;
            for (int k = open; k < t.Count; k++)
            {
                if (Is(t, k, "(")) depth++;
                else if (Is(t, k, ")"))
                {
                    depth--;
                    if (depth == 0) return k;
                }
            }
            return t.Count;
        }

        private static void CollectImports(List<Token> t, HashSet<string> packages)
        {
            int n = t.Count;
            for (int i = 0; i < n; i++)
            {
                if (t[i].Kind != TokKind.Ident || t[i].Text != "import") continue;
                if (Is(t, i + 1, "("))
                {
                    int end = MatchParen(t, i + 1);
                    for (int k = i + 2; k < end && k < n; k++) AddImport(t, k, packages);
                }
                else
                {
                    for (int k = i + 1; k < n && k <= i + 2; k++) AddImport(t, k, packages);
                }
            }
        }

        private static void AddImport(List<Token> t, int k, HashSet<string> packages)
        {
            if (t[k].Kind == TokKind.Str)
            {
                string p = t[k].Text.Trim('"', '`');
                int sl = p.LastIndexOf('/');
                packages.Add(sl >= 0 ? p.Substring(sl + 1) : p);
            }
            else if (t[k].Kind == TokKind.Ident && k + 1 < t.Count && t[k + 1].Kind == TokKind.Str)
            {
                packages.Add(t[k].Text);
            }
        }

        private static bool IsVariableToken(List<Token> t, int i, HashSet<string> packages)
        {
            Token tk = t[i];
            if (tk.Kind != TokKind.Ident) return false;
            string name = tk.Text;
            if (Keywords.Contains(name) || Predeclared.Contains(name)) return false;
            if (Is(t, i - 1, ".")) return false;
            if (i > 0 && t[i - 1].Kind == TokKind.Ident && t[i - 1].Text == "package") return false;
            if (packages.Contains(name) && Is(t, i + 1, ".")) return false;
            if (Is(t, i + 1, "(")) return false;
            return true;
        }

        private static void MarkVarNames(List<Token> t, int varIdx, bool[] isVar, bool[] defOnly, HashSet<string>? assigned)
        {
            int k = varIdx + 1;
            while (k < t.Count && isVar[k])
            {
                defOnly[k] = true;
                if (assigned != null) assigned.Add(t[k].Text);
                k++;
                if (Is(t, k, ",")) { k++; continue; }
                break;
            }
        }

        private static void MarkFuncParams(List<Token> t, int funcIdx, bool[] isVar, bool[] defOnly)
        {
            int k = funcIdx + 1;
            // получатель метода: func (r *Type) Name(...)
            if (Is(t, k, "("))
            {
                int recvEnd = MatchParen(t, k);
                MarkParamList(t, k, recvEnd, isVar, defOnly);
                k = recvEnd + 1;
            }
            if (k < t.Count && t[k].Kind == TokKind.Ident) k++;
            if (!Is(t, k, "(")) return;
            int end = MatchParen(t, k);
            MarkParamList(t, k, end, isVar, defOnly);
            // именованные результаты: func f() (sum int, ok bool)
            if (Is(t, end + 1, "("))
                MarkParamList(t, end + 1, MatchParen(t, end + 1), isVar, defOnly);
        }

        private static void MarkParamList(List<Token> t, int open, int end, bool[] isVar, bool[] defOnly)
        {
            for (int j = open + 1; j < end && j < t.Count; j++)
            {
                if (!isVar[j]) continue;
                Token? nx = (j + 1 < t.Count) ? t[j + 1] : null;
                if (nx == null) continue;
                bool nameLike = (nx.Kind == TokKind.Punct && (nx.Text == "," || nx.Text == "*" || nx.Text == "[" || nx.Text == "..."))
                                || nx.Kind == TokKind.Ident;
                if (nameLike) defOnly[j] = true;
            }
        }

        private static void MarkTargets(List<Token> t, int opIdx, bool[] isVar, bool[] defOnly, HashSet<string> assigned)
        {
            int depth = 0;
            int j = opIdx - 1;
            for (; j >= 0; j--)
            {
                Token tj = t[j];
                if (tj.Kind == TokKind.Punct)
                {
                    string s = tj.Text;
                    if (s == ")" || s == "]") depth++;
                    else if (s == "(" || s == "[")
                    {
                        if (depth == 0) break;
                        depth--;
                    }
                    else if (depth == 0 && (s == ";" || s == "{" || s == "}" || s == ":")) break;
                }
                else if (tj.Kind == TokKind.Ident && depth == 0 && StopWords.Contains(tj.Text))
                {
                    break;
                }
            }

            if (j >= 0 && t[j].Kind == TokKind.Ident && (t[j].Text == "var" || t[j].Text == "const"))
            {
                if (t[opIdx].Text == "=") MarkVarNames(t, j, isVar, defOnly, assigned);
                return;
            }

            depth = 0;
            for (int k = j + 1; k < opIdx; k++)
            {
                Token tk = t[k];
                if (tk.Kind == TokKind.Punct)
                {
                    if (tk.Text == "(" || tk.Text == "[") depth++;
                    else if (tk.Text == ")" || tk.Text == "]") depth--;
                    continue;
                }
                if (depth == 0 && isVar[k])
                {
                    // arr[i] = ..., *p = ..., obj.f = ... меняют уже существующий объект:
                    // это и модификация, и использование (а не просто определение имени)
                    bool indirect = Is(t, k + 1, "[") || Is(t, k + 1, ".") || Is(t, k - 1, "*");
                    if (!indirect) defOnly[k] = true;
                    assigned.Add(tk.Text);
                }
            }
        }

        private static int HeaderEnd(List<Token> t, int from, bool colon)
        {
            int n = t.Count;
            int depth = 0;
            for (int j = from; j < n; j++)
            {
                Token x = t[j];
                if (x.Kind != TokKind.Punct) continue;
                string s = x.Text;
                if (s == "(" || s == "[") depth++;
                else if (s == ")" || s == "]") depth--;
                else if (depth == 0)
                {
                    if (colon && s == ":") return j;
                    if (!colon && s == "{")
                    {
                        bool lit = j > 1 && t[j - 1].Kind == TokKind.Ident && Is(t, j - 2, "]");
                        if (!lit) return j;
                        int d = 0;
                        for (; j < n; j++)
                        {
                            if (Is(t, j, "{")) d++;
                            else if (Is(t, j, "}"))
                            {
                                d--;
                                if (d == 0) break;
                            }
                        }
                    }
                }
            }
            return n;
        }

        private static List<int[]> Segments(List<Token> t, int from, int end)
        {
            List<int[]> res = new List<int[]>();
            int depth = 0, st = from;
            for (int k = from; k < end; k++)
            {
                if (t[k].Kind != TokKind.Punct) continue;
                string s = t[k].Text;
                if (s == "(" || s == "[") depth++;
                else if (s == ")" || s == "]") depth--;
                else if (depth == 0 && s == ";")
                {
                    res.Add(new int[] { st, k });
                    st = k + 1;
                }
            }
            res.Add(new int[] { st, end });
            return res;
        }

        private static void AddControl(List<Token> t, int from, int end, bool[] isVar, HashSet<string> control)
        {
            for (int k = from; k < end && k < t.Count; k++)
                if (isVar[k]) control.Add(t[k].Text);
        }

        private static bool NeedsSemicolon(List<Token> tokens)
        {
            if (tokens.Count == 0) return false;
            Token last = tokens[tokens.Count - 1];
            switch (last.Kind)
            {
                case TokKind.Number:
                case TokKind.Str:
                    return true;
                case TokKind.Ident:
                    if (Keywords.Contains(last.Text))
                        return last.Text == "break" || last.Text == "continue" ||
                               last.Text == "fallthrough" || last.Text == "return";
                    return true;
                default:
                    string s = last.Text;
                    return s == ")" || s == "]" || s == "}" || s == "++" || s == "--";
            }
        }

        private static void AddTok(List<Token> list, TokKind kind, string text, int line)
        {
            Token tk = new Token { Kind = kind, Text = text, Line = line };
            list.Add(tk);
        }

        private static List<Token> Tokenize(string s)
        {
            List<Token> tokens = new List<Token>();
            int n = s.Length;
            int i = 0;
            int line = 1;
            string[] three = new string[] { "<<=", ">>=", "&^=", "..." };
            string[] two = new string[] { ":=", "+=", "-=", "*=", "/=", "%=", "&=", "|=", "^=",
                "<<", ">>", "&&", "||", "<-", "++", "--", "==", "!=", "<=", ">=", "&^" };

            while (i < n)
            {
                char c = s[i];

                if (c == '\n')
                {
                    if (NeedsSemicolon(tokens)) AddTok(tokens, TokKind.Punct, ";", line);
                    line++;
                    i++;
                    continue;
                }
                if (char.IsWhiteSpace(c)) { i++; continue; }

                if (c == '/' && i + 1 < n && s[i + 1] == '/')
                {
                    while (i < n && s[i] != '\n') i++;
                    continue;
                }
                if (c == '/' && i + 1 < n && s[i + 1] == '*')
                {
                    int e = s.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    int stop = e < 0 ? n : e + 2;
                    bool nl = false;
                    for (int k = i; k < stop; k++)
                        if (s[k] == '\n') { line++; nl = true; }
                    if (nl && NeedsSemicolon(tokens)) AddTok(tokens, TokKind.Punct, ";", line);
                    i = stop;
                    continue;
                }

                if (c == '"' || c == '\'')
                {
                    int st = i;
                    i++;
                    while (i < n && s[i] != c && s[i] != '\n')
                    {
                        if (s[i] == '\\' && i + 1 < n) i++;
                        i++;
                    }
                    if (i < n && s[i] == c) i++;
                    AddTok(tokens, TokKind.Str, s.Substring(st, i - st), line);
                    continue;
                }
                if (c == '`')
                {
                    int st = i;
                    i++;
                    while (i < n && s[i] != '`')
                    {
                        if (s[i] == '\n') line++;
                        i++;
                    }
                    if (i < n) i++;
                    AddTok(tokens, TokKind.Str, s.Substring(st, i - st), line);
                    continue;
                }

                if (char.IsDigit(c) || (c == '.' && i + 1 < n && char.IsDigit(s[i + 1])))
                {
                    int st = i;
                    bool hex = c == '0' && i + 1 < n && (s[i + 1] == 'x' || s[i + 1] == 'X');
                    i++;
                    while (i < n)
                    {
                        char d = s[i];
                        if (char.IsLetterOrDigit(d) || d == '_' || d == '.') i++;
                        else if ((d == '+' || d == '-') && !hex && (s[i - 1] == 'e' || s[i - 1] == 'E')) i++;
                        else break;
                    }
                    AddTok(tokens, TokKind.Number, s.Substring(st, i - st), line);
                    continue;
                }

                if (char.IsLetter(c) || c == '_')
                {
                    int st = i;
                    while (i < n && (char.IsLetterOrDigit(s[i]) || s[i] == '_')) i++;
                    AddTok(tokens, TokKind.Ident, s.Substring(st, i - st), line);
                    continue;
                }

                string? op = null;
                if (i + 3 <= n)
                {
                    string x3 = s.Substring(i, 3);
                    foreach (string o in three) if (o == x3) { op = o; break; }
                }
                if (op == null && i + 2 <= n)
                {
                    string x2 = s.Substring(i, 2);
                    foreach (string o in two) if (o == x2) { op = o; break; }
                }
                if (op == null) op = c.ToString();
                AddTok(tokens, TokKind.Punct, op, line);
                i += op.Length;
            }

            if (NeedsSemicolon(tokens)) AddTok(tokens, TokKind.Punct, ";", line);
            return tokens;
        }
    }

    public enum FileReadErrorCode
    {
        Success,
        UnknownError
    }

    public struct FileReadResult
    {
        public FileReadErrorCode ErrorCode { get; set; }
        public string Message { get; set; }
    }
}