namespace Tyuiu.VekshinGF.Sprint6.Task1.V8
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
            groupBox1 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            textBoxStart = new TextBox();
            label4 = new Label();
            textBoxStop = new TextBox();
            groupBox2 = new GroupBox();
            textBoxResult = new TextBox();
            label6 = new Label();
            buttonHelp = new Button();
            buttonResult = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(136, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(671, 125);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(198, 102);
            label2.Name = "label2";
            label2.Size = new Size(266, 20);
            label2.TabIndex = 1;
            label2.Text = "F(x) = cos(x) / (x - 0.4) + sin(x) * 8x + 2 ";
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
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 187);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 2;
            label3.Text = "Старт шага:";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(12, 235);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(125, 27);
            textBoxStart.TabIndex = 3;
            textBoxStart.Text = "-5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(212, 187);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 4;
            label4.Text = "Конец шага:";
            // 
            // textBoxStop
            // 
            textBoxStop.Location = new Point(212, 235);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(125, 27);
            textBoxStop.TabIndex = 5;
            textBoxStop.Text = "5";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxResult);
            groupBox2.Controls.Add(label6);
            groupBox2.Font = new Font("Consolas", 8.25F);
            groupBox2.Location = new Point(813, 23);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(237, 337);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(0, 66);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(237, 271);
            textBoxResult.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 32);
            label6.Name = "label6";
            label6.Size = new Size(88, 17);
            label6.TabIndex = 0;
            label6.Text = "Результат:";
            label6.Click += label6_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(778, 462);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(94, 29);
            buttonHelp.TabIndex = 7;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonResult
            // 
            buttonResult.Location = new Point(936, 462);
            buttonResult.Name = "buttonResult";
            buttonResult.Size = new Size(94, 29);
            buttonResult.TabIndex = 8;
            buttonResult.Text = "Выполнить";
            buttonResult.UseVisualStyleBackColor = true;
            buttonResult.Click += buttonResult_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1066, 538);
            Controls.Add(buttonResult);
            Controls.Add(buttonHelp);
            Controls.Add(groupBox2);
            Controls.Add(textBoxStop);
            Controls.Add(label4);
            Controls.Add(textBoxStart);
            Controls.Add(label3);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox textBoxStart;
        private Label label4;
        private TextBox textBoxStop;
        private GroupBox groupBox2;
        private TextBox textBoxResult;
        private Label label6;
        private Button buttonHelp;
        private Button buttonResult;
    }
}
