using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private Parser parser = new Parser();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileReadResult result = parser.ReadCode(openFileDialog1.FileName);

                if (result.ErrorCode == FileReadErrorCode.Success)
                {
                    button2.Enabled = true;
                    richTextBox1.Text = parser.Code;
                    dataGridView1.Rows.Clear();
                    dataGridView2.Rows.Clear();
                    textBoxTotalSpan.Text = "";
                    textBoxQFull.Text = "";
                    textBoxQIO.Text = "";
                }
                else
                {
                    button2.Enabled = false;
                }

                MessageBox.Show(result.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataFlowResult result = parser.Analyze();

            textBoxTotalSpan.Text = result.TotalSpan.ToString();
            textBoxQFull.Text = result.GetChapinQ(false).ToString("F1");
            textBoxQIO.Text = result.GetChapinQ(true).ToString("F1");

            // --- Таблица: Спен программы ---
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("Name", "Идентификатор");
            dataGridView1.Columns.Add("Count", "Кол-во вхождений (n)");
            dataGridView1.Columns.Add("Span", "Спен (n - 1)");

            dataGridView1.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns["Count"].Width = 140;
            dataGridView1.Columns["Span"].Width = 120;

            foreach (var v in result.Variables)
            {
                dataGridView1.Rows.Add(v.Name, v.Count, v.Span);
            }

            int totalSpanRowIndex = dataGridView1.Rows.Add("Суммарный спен", "", result.TotalSpan.ToString());
            dataGridView1.Rows[totalSpanRowIndex].DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView1.Rows[totalSpanRowIndex].DefaultCellStyle.BackColor = Color.FromArgb(227, 242, 253);

            // --- Таблица: Метрики Чепина ---
            BuildChepinTable(result);
        }

        private void BuildChepinTable(DataFlowResult result)
        {
            dataGridView2.Rows.Clear();
            dataGridView2.Columns.Clear();

            // 1. Создаем 9 столбцов
            dataGridView2.Columns.Add("Group", "Группа переменных");
            dataGridView2.Columns[0].MinimumWidth = 200;
            dataGridView2.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView2.Columns[0].FillWeight = 180;
            dataGridView2.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Полная метрика
            dataGridView2.Columns.Add("P1", "P");
            dataGridView2.Columns.Add("M1", "M");
            dataGridView2.Columns.Add("C1", "C");
            dataGridView2.Columns.Add("T1", "T");

            // Метрика ввода/вывода
            dataGridView2.Columns.Add("P2", "P");
            dataGridView2.Columns.Add("M2", "M");
            dataGridView2.Columns.Add("C2", "C");
            dataGridView2.Columns.Add("T2", "T");

            for (int i = 1; i < 9; i++)
            {
                dataGridView2.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dataGridView2.Columns[i].FillWeight = 100;
                dataGridView2.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Перенос текста и высота шапки
            dataGridView2.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView2.ColumnHeadersHeight = 65;

            // Отписка и подписка на события
            dataGridView2.Paint -= dataGridView2_Paint;
            dataGridView2.Paint += dataGridView2_Paint;
            dataGridView2.CellPainting -= dataGridView2_CellPainting;
            dataGridView2.CellPainting += dataGridView2_CellPainting;
            dataGridView2.Resize -= DataGridView2_Resize;
            dataGridView2.Resize += DataGridView2_Resize;

            // Данные
            string pFull = string.Join(", ", result.GetNames('P', false));
            string mFull = string.Join(", ", result.GetNames('M', false));
            string cFull = string.Join(", ", result.GetNames('C', false));
            string tFull = string.Join(", ", result.GetNames('T', false));

            string pIO = string.Join(", ", result.GetNames('P', true));
            string mIO = string.Join(", ", result.GetNames('M', true));
            string cIO = string.Join(", ", result.GetNames('C', true));
            string tIO = string.Join(", ", result.GetNames('T', true));

            int p1 = result.CountIn('P', false);
            int m1 = result.CountIn('M', false);
            int c1 = result.CountIn('C', false);
            int t1 = result.CountIn('T', false);
            double q1 = result.GetChapinQ(false);

            int p2 = result.CountIn('P', true);
            int m2 = result.CountIn('M', true);
            int c2 = result.CountIn('C', true);
            int t2 = result.CountIn('T', true);
            double q2 = result.GetChapinQ(true);

            // Строка 0: Переменные
            dataGridView2.Rows.Add("Переменные, относящиеся к группе",
                pFull, mFull, cFull, tFull,
                pIO, mIO, cIO, tIO);

            // Строка 1: Количество
            dataGridView2.Rows.Add("Количество переменных в группе",
                $"p = {p1}", $"m = {m1}", $"c = {c1}", $"t = {t1}",
                $"p = {p2}", $"m = {m2}", $"c = {c2}", $"t = {t2}");

            // Формулы расчёта
            string qText1 = $"Q = 1*{p1} + 2*{m1} + 3*{c1} + 0,5*{t1} = {q1:F1}";
            string qText2 = $"Q = 1*{p2} + 2*{m2} + 3*{c2} + 0,5*{t2} = {q2:F1}";

            // Строка 2: Метрика Чепина
            int rowIdx = dataGridView2.Rows.Add("Метрика Чепина", "", "", "", "", "", "", "", "");
            dataGridView2.Rows[rowIdx].Tag = new Tuple<string, string>(qText1, qText2);

            // Стилизация
            dataGridView2.Rows[1].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridView2.Rows[1].DefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            dataGridView2.Rows[2].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridView2.Rows[2].DefaultCellStyle.BackColor = Color.FromArgb(227, 242, 253);

            AdjustRowHeights();
            dataGridView2.Invalidate();
        }

        private void AdjustRowHeights()
        {
            if (dataGridView2.Rows.Count == 0) return;

            int availableHeight = dataGridView2.ClientSize.Height - dataGridView2.ColumnHeadersHeight;
            if (availableHeight <= 0) return;

            // Ширина колонок в режиме Fill: пропорционально FillWeight
            double totalWeight = 0;
            foreach (DataGridViewColumn col in dataGridView2.Columns) totalWeight += col.FillWeight;

            // Первая строка (списки переменных): высота по самому длинному тексту
            int neededHeight = 50;
            DataGridViewRow firstRow = dataGridView2.Rows[0];
            foreach (DataGridViewCell cell in firstRow.Cells)
            {
                string text = Convert.ToString(cell.Value) ?? string.Empty;
                DataGridViewColumn col = cell.OwningColumn;
                int colWidth = (int)(dataGridView2.ClientSize.Width * col.FillWeight / totalWeight);
                colWidth = Math.Max(col.MinimumWidth, colWidth) - 16;
                if (colWidth < 20) colWidth = 20;

                Size size = TextRenderer.MeasureText(
                    text,
                    dataGridView2.Font,
                    new Size(colWidth, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                neededHeight = Math.Max(neededHeight, size.Height + 24);
            }
            firstRow.Height = neededHeight;

            // Остальные строки делят оставшееся место (минимум 50)
            int otherRows = Math.Max(1, dataGridView2.Rows.Count - 1);
            int rowHeight = Math.Max(50, (availableHeight - neededHeight) / otherRows);
            for (int i = 1; i < dataGridView2.Rows.Count; i++)
            {
                dataGridView2.Rows[i].Height = rowHeight;
            }
        }

        private void DataGridView2_Resize(object sender, EventArgs e)
        {
            AdjustRowHeights();
            dataGridView2.Invalidate();
        }

        private void dataGridView2_Paint(object sender, PaintEventArgs e)
        {
            if (dataGridView2.Columns.Count < 9) return;

            string[] headers = { "Полная метрика Чепина", "Метрика Чепина ввода/вывода" };

            // Отрисовка первого столбца шапки
            Rectangle firstHeaderRect = dataGridView2.GetCellDisplayRectangle(0, -1, true);
            if (firstHeaderRect.Width > 0)
            {
                e.Graphics.FillRectangle(new SolidBrush(dataGridView2.ColumnHeadersDefaultCellStyle.BackColor), firstHeaderRect);
                e.Graphics.DrawRectangle(Pens.LightGray, firstHeaderRect);
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    e.Graphics.DrawString("Группа переменных", dataGridView2.ColumnHeadersDefaultCellStyle.Font, Brushes.Black, firstHeaderRect, sf);
                }
            }

            for (int i = 0; i < 2; i++)
            {
                int startIndex = 1 + (i * 4);
                Rectangle r1 = dataGridView2.GetCellDisplayRectangle(startIndex, -1, true);
                Rectangle r2 = dataGridView2.GetCellDisplayRectangle(startIndex + 3, -1, true);

                int topHeaderHeight = dataGridView2.ColumnHeadersHeight / 2;
                Rectangle headerRect = new Rectangle(r1.X, r1.Y, r2.X + r2.Width - r1.X, topHeaderHeight);

                e.Graphics.FillRectangle(new SolidBrush(dataGridView2.ColumnHeadersDefaultCellStyle.BackColor), headerRect);
                e.Graphics.DrawRectangle(Pens.LightGray, headerRect);

                using (Font headerFont = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    e.Graphics.DrawString(headers[i], headerFont, Brushes.Black, headerRect, format);
                }

                // Отрисовка P, M, C, T под заголовками
                string[] subHeaders = { "P", "M", "C", "T" };
                for (int j = 0; j < 4; j++)
                {
                    Rectangle subRect = dataGridView2.GetCellDisplayRectangle(startIndex + j, -1, true);
                    subRect.Y += topHeaderHeight;
                    subRect.Height -= topHeaderHeight;

                    e.Graphics.FillRectangle(new SolidBrush(dataGridView2.ColumnHeadersDefaultCellStyle.BackColor), subRect);
                    e.Graphics.DrawRectangle(Pens.LightGray, subRect);

                    using (StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        e.Graphics.DrawString(subHeaders[j], dataGridView2.ColumnHeadersDefaultCellStyle.Font, Brushes.Black, subRect, format);
                    }
                }
            }
        }

        private void dataGridView2_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView2.Rows[e.RowIndex].Tag is Tuple<string, string> formulas)
            {
                // Отрисовка левой объединенной секции (P1-T1)
                if (e.ColumnIndex >= 1 && e.ColumnIndex <= 4)
                {
                    if (e.ColumnIndex == 1)
                    {
                        MergeAndPaintRow3(e, 1, 4, formulas.Item1);
                    }
                    e.Handled = true;
                }
                // Отрисовка правой объединенной секции (P2-T2)
                else if (e.ColumnIndex >= 5 && e.ColumnIndex <= 8)
                {
                    if (e.ColumnIndex == 5)
                    {
                        MergeAndPaintRow3(e, 5, 8, formulas.Item2);
                    }
                    e.Handled = true;
                }
            }
        }

        private void MergeAndPaintRow3(DataGridViewCellPaintingEventArgs e, int startCol, int endCol, string textToDraw)
        {
            Rectangle rect1 = dataGridView2.GetCellDisplayRectangle(startCol, e.RowIndex, true);
            Rectangle rect2 = dataGridView2.GetCellDisplayRectangle(endCol, e.RowIndex, true);

            Rectangle mergedRect = new Rectangle(
                rect1.X,
                rect1.Y,
                rect2.X + rect2.Width - rect1.X,
                rect1.Height
            );

            // 1. Фона ячейки
            Color backColor = dataGridView2.Rows[e.RowIndex].DefaultCellStyle.BackColor;
            if (backColor.IsEmpty) backColor = Color.FromArgb(227, 242, 253);

            using (Brush backBrush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(backBrush, mergedRect);
            }

            // 2. Граница вокруг объединенной ячейки
            e.Graphics.DrawRectangle(Pens.LightGray, mergedRect.X, mergedRect.Y, mergedRect.Width - 1, mergedRect.Height - 1);

            // 3. Текст формулы (черный цвет, шрифт из строки)
            Font textFont = dataGridView2.Rows[e.RowIndex].DefaultCellStyle.Font ?? dataGridView2.Font;
            using (StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                e.Graphics.DrawString(textToDraw, textFont, Brushes.Black, mergedRect, format);
            }
        }
    }
}