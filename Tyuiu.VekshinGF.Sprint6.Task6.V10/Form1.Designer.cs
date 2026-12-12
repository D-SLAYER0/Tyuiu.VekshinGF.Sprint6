namespace Tyuiu.VekshinGF.Sprint6.Task6.V10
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
            buttonResult = new Button();
            buttonLoad = new Button();
            groupBox2 = new GroupBox();
            textBoxOut = new TextBox();
            label6 = new Label();
            groupBox1 = new GroupBox();
            label2 = new Label();
            textBoxIn = new TextBox();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // buttonResult
            // 
            buttonResult.Location = new Point(913, 496);
            buttonResult.Name = "buttonResult";
            buttonResult.Size = new Size(94, 29);
            buttonResult.TabIndex = 12;
            buttonResult.Text = "Выполнить";
            buttonResult.UseVisualStyleBackColor = true;
            buttonResult.Click += buttonResult_Click;
            // 
            // buttonLoad
            // 
            buttonLoad.Location = new Point(794, 496);
            buttonLoad.Name = "buttonLoad";
            buttonLoad.Size = new Size(94, 29);
            buttonLoad.TabIndex = 11;
            buttonLoad.Text = "Загрузить";
            buttonLoad.UseVisualStyleBackColor = true;
            buttonLoad.Click += buttonHelp_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxOut);
            groupBox2.Controls.Add(label6);
            groupBox2.Font = new Font("Consolas", 8.25F);
            groupBox2.Location = new Point(804, 50);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(237, 337);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // textBoxOut
            // 
            textBoxOut.Location = new Point(0, 60);
            textBoxOut.Multiline = true;
            textBoxOut.Name = "textBoxOut";
            textBoxOut.ReadOnly = true;
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            textBoxOut.Size = new Size(237, 271);
            textBoxOut.TabIndex = 7;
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
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(35, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(671, 125);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 53);
            label2.Name = "label2";
            label2.Size = new Size(661, 20);
            label2.TabIndex = 1;
            label2.Text = "Вывести слова в которых встречается w в результирующею строку и вывести ее в textBoxOut.";
            // 
            // textBoxIn
            // 
            textBoxIn.Enabled = false;
            textBoxIn.Font = new Font("Consolas", 8.25F);
            textBoxIn.Location = new Point(70, 180);
            textBoxIn.Multiline = true;
            textBoxIn.Name = "textBoxIn";
            textBoxIn.ScrollBars = ScrollBars.Vertical;
            textBoxIn.Size = new Size(197, 248);
            textBoxIn.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1135, 592);
            Controls.Add(textBoxIn);
            Controls.Add(buttonResult);
            Controls.Add(buttonLoad);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonResult;
        private Button buttonLoad;
        private GroupBox groupBox2;
        private TextBox textBoxOut;
        private Label label6;
        private GroupBox groupBox1;
        private Label label2;
        private TextBox textBoxIn;
    }
}
