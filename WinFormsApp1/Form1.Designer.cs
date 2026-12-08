namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            label1 = new Label();
            button1 = new Button();
            openFileDialog1 = new OpenFileDialog();
            dataGridView1 = new DataGridView();
            dataGridView2 = new DataGridView();
            label4 = new Label();
            label6 = new Label();
            labelCL = new Label();
            textBoxTotalSpan = new TextBox();
            textBoxQFull = new TextBox();
            textBoxQIO = new TextBox();
            button2 = new Button();
            richTextBox1 = new RichTextBox();
            labelTitle = new Label();
            labelFound = new Label();
            labelStatements = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(20, 955);
            label1.Name = "label1";
            label1.Size = new Size(132, 23);
            label1.TabIndex = 36;
            label1.Text = "Выберите файл:";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button1.BackColor = Color.FromArgb(30, 144, 255);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(160, 948);
            button1.Name = "button1";
            button1.Size = new Size(160, 38);
            button1.TabIndex = 35;
            button1.Text = "Открыть файл";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "Go Files (*.go)|*.go|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            // 
            // dataGridView1 (Спен программы - опущен вниз)
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 248, 255);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(144, 202, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(33, 33, 33);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(224, 224, 224);
            dataGridView1.Location = new Point(660, 560);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 28;
            dataGridView1.Size = new Size(480, 370);
            dataGridView1.TabIndex = 3;
            // 
            // dataGridView2 (Метрики Чепина - расширена по ширине)
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(240, 248, 255);
            dataGridView2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView2.BackgroundColor = Color.White;
            dataGridView2.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(144, 202, 249);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(33, 33, 33);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView2.EnableHeadersVisualStyles = false;
            dataGridView2.GridColor = Color.FromArgb(224, 224, 224);
            dataGridView2.Location = new Point(660, 50);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.RowTemplate.Height = 28;
            dataGridView2.Size = new Size(1230, 450);
            dataGridView2.TabIndex = 4;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(1220, 640);
            label4.Name = "label4";
            label4.Size = new Size(245, 25);
            label4.TabIndex = 31;
            label4.Text = "Полная метрика Чепина (Q):";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(1220, 680);
            label6.Name = "label6";
            label6.Size = new Size(281, 25);
            label6.TabIndex = 30;
            label6.Text = "Метрика Чепина ввода/вывода:";
            // 
            // labelCL
            // 
            labelCL.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelCL.AutoSize = true;
            labelCL.Font = new Font("Segoe UI", 11F);
            labelCL.Location = new Point(1220, 600);
            labelCL.Name = "labelCL";
            labelCL.Size = new Size(244, 25);
            labelCL.TabIndex = 32;
            labelCL.Text = "Суммарный спен программы:";
            // 
            // textBoxTotalSpan
            // 
            textBoxTotalSpan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            textBoxTotalSpan.BackColor = Color.FromArgb(240, 248, 255);
            textBoxTotalSpan.BorderStyle = BorderStyle.FixedSingle;
            textBoxTotalSpan.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textBoxTotalSpan.ForeColor = Color.FromArgb(30, 136, 229);
            textBoxTotalSpan.Location = new Point(1520, 595);
            textBoxTotalSpan.Name = "textBoxTotalSpan";
            textBoxTotalSpan.ReadOnly = true;
            textBoxTotalSpan.Size = new Size(120, 34);
            textBoxTotalSpan.TabIndex = 28;
            textBoxTotalSpan.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxQFull
            // 
            textBoxQFull.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            textBoxQFull.BackColor = Color.FromArgb(240, 248, 255);
            textBoxQFull.BorderStyle = BorderStyle.FixedSingle;
            textBoxQFull.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textBoxQFull.ForeColor = Color.FromArgb(30, 136, 229);
            textBoxQFull.Location = new Point(1520, 635);
            textBoxQFull.Name = "textBoxQFull";
            textBoxQFull.ReadOnly = true;
            textBoxQFull.Size = new Size(120, 34);
            textBoxQFull.TabIndex = 27;
            textBoxQFull.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxQIO
            // 
            textBoxQIO.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            textBoxQIO.BackColor = Color.FromArgb(240, 248, 255);
            textBoxQIO.BorderStyle = BorderStyle.FixedSingle;
            textBoxQIO.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textBoxQIO.ForeColor = Color.FromArgb(30, 136, 229);
            textBoxQIO.Location = new Point(1520, 675);
            textBoxQIO.Name = "textBoxQIO";
            textBoxQIO.ReadOnly = true;
            textBoxQIO.Size = new Size(120, 34);
            textBoxQIO.TabIndex = 26;
            textBoxQIO.TextAlign = HorizontalAlignment.Right;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button2.BackColor = Color.FromArgb(30, 144, 255);
            button2.Enabled = false;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(1220, 730);
            button2.Name = "button2";
            button2.Size = new Size(420, 50);
            button2.TabIndex = 34;
            button2.Text = "Рассчитать метрики потока данных";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            richTextBox1.BackColor = Color.White;
            richTextBox1.BorderStyle = BorderStyle.FixedSingle;
            richTextBox1.Font = new Font("Consolas", 10F);
            richTextBox1.ForeColor = Color.FromArgb(33, 33, 33);
            richTextBox1.Location = new Point(20, 50);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(620, 880);
            richTextBox1.TabIndex = 21;
            richTextBox1.Text = "";
            // 
            // labelTitle
            // 
            labelTitle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(30, 136, 229);
            labelTitle.Location = new Point(1220, 555);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(248, 32);
            labelTitle.TabIndex = 33;
            labelTitle.Text = "Итоговые метрики";
            // 
            // labelFound (Спен программы - опущен вниз к своей таблице)
            // 
            labelFound.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelFound.AutoSize = true;
            labelFound.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelFound.ForeColor = Color.FromArgb(30, 136, 229);
            labelFound.Location = new Point(660, 525);
            labelFound.Name = "labelFound";
            labelFound.Size = new Size(174, 28);
            labelFound.TabIndex = 24;
            labelFound.Text = "Спен программы";
            // 
            // labelStatements
            // 
            labelStatements.AutoSize = true;
            labelStatements.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelStatements.ForeColor = Color.FromArgb(30, 136, 229);
            labelStatements.Location = new Point(660, 15);
            labelStatements.Name = "labelStatements";
            labelStatements.Size = new Size(176, 28);
            labelStatements.TabIndex = 22;
            labelStatements.Text = "Метрики Чепина";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 252, 255);
            ClientSize = new Size(1920, 1055);
            Controls.Add(richTextBox1);
            Controls.Add(labelStatements);
            Controls.Add(labelFound);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
            Controls.Add(textBoxQIO);
            Controls.Add(textBoxQFull);
            Controls.Add(textBoxTotalSpan);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(labelCL);
            Controls.Add(labelTitle);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Метрики сложности потока данных (Go)";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private Button button1;
        private OpenFileDialog openFileDialog1;
        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
        private Label label4;
        private Label label6;
        private Label labelCL;
        private TextBox textBoxTotalSpan;
        private TextBox textBoxQFull;
        private TextBox textBoxQIO;
        private Button button2;
        private RichTextBox richTextBox1;
        private Label labelTitle;
        private Label labelFound;
        private Label labelStatements;
    }
}