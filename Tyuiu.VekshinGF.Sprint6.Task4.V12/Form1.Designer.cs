namespace Tyuiu.VekshinGF.Sprint6.Task4.V12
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            buttonResult = new Button();
            buttonHelp = new Button();
            groupBox2 = new GroupBox();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            label6 = new Label();
            textBoxStop = new TextBox();
            label4 = new Label();
            textBoxStart = new TextBox();
            label3 = new Label();
            groupBox1 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            textBoxResult = new TextBox();
            dataGridView1 = new DataGridView();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // buttonResult
            // 
            buttonResult.Location = new Point(582, 543);
            buttonResult.Name = "buttonResult";
            buttonResult.Size = new Size(94, 29);
            buttonResult.TabIndex = 16;
            buttonResult.Text = "Выполнить";
            buttonResult.UseVisualStyleBackColor = true;
            buttonResult.Click += buttonResult_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(468, 543);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(94, 29);
            buttonHelp.TabIndex = 15;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Controls.Add(chart1);
            groupBox2.Controls.Add(textBoxResult);
            groupBox2.Controls.Add(label6);
            groupBox2.Font = new Font("Consolas", 8.25F);
            groupBox2.Location = new Point(699, 29);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(866, 559);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(485, 77);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(375, 375);
            chart1.TabIndex = 17;
            chart1.Text = "chart1";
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
            textBoxStop.Location = new Point(280, 366);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(125, 27);
            textBoxStop.TabIndex = 13;
            textBoxStop.Text = "5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(280, 318);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 12;
            label4.Text = "Конец шага:";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(80, 366);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(125, 27);
            textBoxStart.TabIndex = 11;
            textBoxStart.Text = "-5";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 318);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 10;
            label3.Text = "Старт шага:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(6, 29);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(687, 226);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(198, 102);
            label2.Name = "label2";
            label2.Size = new Size(292, 20);
            label2.TabIndex = 1;
            label2.Text = "F(x) = sin(x) + 2 / (3x + 0.5) - 2 * cos(x) * 2x";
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
            // textBoxResult
            // 
            textBoxResult.Location = new Point(0, 66);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(237, 432);
            textBoxResult.TabIndex = 7;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(243, 66);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(236, 432);
            dataGridView1.TabIndex = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1577, 600);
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
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonResult;
        private Button buttonHelp;
        private GroupBox groupBox2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Label label6;
        private TextBox textBoxStop;
        private Label label4;
        private TextBox textBoxStart;
        private Label label3;
        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private DataGridView dataGridView1;
        private TextBox textBoxResult;
    }
}
