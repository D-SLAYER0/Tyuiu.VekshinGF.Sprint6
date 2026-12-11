namespace Tyuiu.VekshinGF.Sprint6.Task3.V12
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label5 = new Label();
            groupBox1 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dataGridView1 = new DataGridView();
            label6 = new Label();
            textBoxStop = new TextBox();
            label4 = new Label();
            textBoxStart = new TextBox();
            buttonResult = new Button();
            buttonHelp = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(81, 433);
            label5.Name = "label5";
            label5.Size = new Size(88, 20);
            label5.TabIndex = 25;
            label5.Text = "Старт шага:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(146, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(671, 345);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(198, 102);
            label2.Name = "label2";
            label2.Size = new Size(419, 220);
            label2.TabIndex = 1;
            label2.Text = "Графический интерфейс оформить по шаблону из лекции.\r\n\r\n-6 -13  -1  -7  10\r\n\r\n  14 -18  18   1  11\r\n\r\n  -2 -17 -15 -10  -8\r\n\r\n  19  -4  -6 -11   8\r\n\r\n -17  17  14  13  19\r\n";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 77);
            label1.Name = "label1";
            label1.Size = new Size(670, 20);
            label1.TabIndex = 0;
            label1.Text = "Протабулировать функцию sin(2x) на заданном диапазоне. Результат вывести в виде таблицы.";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Controls.Add(label6);
            groupBox2.Font = new Font("Consolas", 8.25F);
            groupBox2.Location = new Point(855, 80);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(465, 337);
            groupBox2.TabIndex = 22;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(17, 87);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(442, 230);
            dataGridView1.TabIndex = 18;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 32);
            label6.Name = "label6";
            label6.Size = new Size(88, 17);
            label6.TabIndex = 0;
            label6.Text = "Результат:";
            // 
            // textBoxStop
            // 
            textBoxStop.Location = new Point(269, 481);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(125, 27);
            textBoxStop.TabIndex = 21;
            textBoxStop.Text = "5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(269, 433);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 20;
            label4.Text = "Конец шага:";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(69, 481);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(125, 27);
            textBoxStart.TabIndex = 19;
            textBoxStart.Text = "-5";
            // 
            // buttonResult
            // 
            buttonResult.Location = new Point(1022, 501);
            buttonResult.Name = "buttonResult";
            buttonResult.Size = new Size(94, 29);
            buttonResult.TabIndex = 24;
            buttonResult.Text = "Выполнить";
            buttonResult.UseVisualStyleBackColor = true;
            buttonResult.Click += buttonResult_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(855, 501);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(94, 29);
            buttonHelp.TabIndex = 23;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1386, 594);
            Controls.Add(label5);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(textBoxStop);
            Controls.Add(label4);
            Controls.Add(textBoxStart);
            Controls.Add(buttonResult);
            Controls.Add(buttonHelp);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private DataGridView dataGridView1;
        private Label label6;
        private TextBox textBoxStop;
        private Label label4;
        private TextBox textBoxStart;
        private Button buttonResult;
        private Button buttonHelp;
    }
}
