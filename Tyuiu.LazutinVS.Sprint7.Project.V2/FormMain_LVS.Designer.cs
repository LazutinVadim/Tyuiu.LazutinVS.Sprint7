
namespace Tyuiu.LazutinVS.Sprint7.Project.V2
{
    partial class FormMain_LVS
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
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            buttonOpenFile_LVS = new Button();
            openFileDialog_LVS = new OpenFileDialog();
            dataGridView_LVS = new DataGridView();
            buttonSaveFile_LVS = new Button();
            buttonStats_LVS = new Button();
            textBoxStats_LVS = new TextBox();
            chartDiagr_LVS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            textBoxSearch_LVS = new TextBox();
            buttonHelp_LVS = new Button();
            saveFileDialog_LVS = new SaveFileDialog();
            toolTipHelp_LVS = new ToolTip(components);
            labelSearch_LVS = new Label();
            labelStats_LVS = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView_LVS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartDiagr_LVS).BeginInit();
            SuspendLayout();
            // 
            // buttonOpenFile_LVS
            // 
            buttonOpenFile_LVS.Location = new Point(12, 12);
            buttonOpenFile_LVS.Name = "buttonOpenFile_LVS";
            buttonOpenFile_LVS.Size = new Size(168, 65);
            buttonOpenFile_LVS.TabIndex = 0;
            buttonOpenFile_LVS.Text = "Открыть файл";
            buttonOpenFile_LVS.UseVisualStyleBackColor = true;
            buttonOpenFile_LVS.Click += buttonOpenFile_LVS_Click;
            // 
            // openFileDialog_LVS
            // 
            openFileDialog_LVS.FileName = "openFileDialog_LVS";
            // 
            // dataGridView_LVS
            // 
            dataGridView_LVS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_LVS.Location = new Point(12, 374);
            dataGridView_LVS.Name = "dataGridView_LVS";
            dataGridView_LVS.RowHeadersWidth = 62;
            dataGridView_LVS.Size = new Size(675, 322);
            dataGridView_LVS.TabIndex = 1;
            // 
            // buttonSaveFile_LVS
            // 
            buttonSaveFile_LVS.BackColor = SystemColors.Control;
            buttonSaveFile_LVS.BackgroundImageLayout = ImageLayout.None;
            buttonSaveFile_LVS.Enabled = false;
            buttonSaveFile_LVS.Location = new Point(186, 12);
            buttonSaveFile_LVS.Name = "buttonSaveFile_LVS";
            buttonSaveFile_LVS.Size = new Size(159, 65);
            buttonSaveFile_LVS.TabIndex = 2;
            buttonSaveFile_LVS.Text = "Сохранить файл";
            buttonSaveFile_LVS.UseVisualStyleBackColor = false;
            buttonSaveFile_LVS.Click += ButtonSaveFile_LVS_Click;
            // 
            // buttonStats_LVS
            // 
            buttonStats_LVS.BackColor = SystemColors.Control;
            buttonStats_LVS.BackgroundImageLayout = ImageLayout.None;
            buttonStats_LVS.Enabled = false;
            buttonStats_LVS.Location = new Point(351, 12);
            buttonStats_LVS.Name = "buttonStats_LVS";
            buttonStats_LVS.Size = new Size(159, 65);
            buttonStats_LVS.TabIndex = 3;
            buttonStats_LVS.Text = "Ввод";
            buttonStats_LVS.UseVisualStyleBackColor = false;
            buttonStats_LVS.Click += buttonStats_LVS_Click;
            // 
            // textBoxStats_LVS
            // 
            textBoxStats_LVS.Location = new Point(1030, 143);
            textBoxStats_LVS.Multiline = true;
            textBoxStats_LVS.Name = "textBoxStats_LVS";
            textBoxStats_LVS.Size = new Size(274, 215);
            textBoxStats_LVS.TabIndex = 4;
            // 
            // chartDiagr_LVS
            // 
            chartArea1.Name = "ChartArea1";
            chartDiagr_LVS.ChartAreas.Add(chartArea1);
            chartDiagr_LVS.Location = new Point(693, 374);
            chartDiagr_LVS.Name = "chartDiagr_LVS";
            chartDiagr_LVS.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Berry;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            series1.Name = "Series1";
            chartDiagr_LVS.Series.Add(series1);
            chartDiagr_LVS.Size = new Size(611, 322);
            chartDiagr_LVS.TabIndex = 5;
            title1.Name = "Title1";
            chartDiagr_LVS.Titles.Add(title1);
            chartDiagr_LVS.Click += chartDiagr_LVS_Click;
            // 
            // textBoxSearch_LVS
            // 
            textBoxSearch_LVS.Location = new Point(12, 327);
            textBoxSearch_LVS.Name = "textBoxSearch_LVS";
            textBoxSearch_LVS.Size = new Size(271, 31);
            textBoxSearch_LVS.TabIndex = 6;
            textBoxSearch_LVS.TextChanged += textBoxSearch_LVS_TextChanged_1;
            // 
            // buttonHelp_LVS
            // 
            buttonHelp_LVS.Location = new Point(1167, 12);
            buttonHelp_LVS.Name = "buttonHelp_LVS";
            buttonHelp_LVS.Size = new Size(137, 65);
            buttonHelp_LVS.TabIndex = 7;
            buttonHelp_LVS.Text = "Справка";
            buttonHelp_LVS.UseVisualStyleBackColor = true;
            buttonHelp_LVS.Click += buttonHelp_LVS_Click_1;
            // 
            // labelSearch_LVS
            // 
            labelSearch_LVS.AutoSize = true;
            labelSearch_LVS.Location = new Point(12, 299);
            labelSearch_LVS.Name = "labelSearch_LVS";
            labelSearch_LVS.Size = new Size(63, 25);
            labelSearch_LVS.TabIndex = 8;
            labelSearch_LVS.Text = "Поиск";
            // 
            // labelStats_LVS
            // 
            labelStats_LVS.AutoSize = true;
            labelStats_LVS.Location = new Point(1205, 115);
            labelStats_LVS.Name = "labelStats_LVS";
            labelStats_LVS.Size = new Size(99, 25);
            labelStats_LVS.TabIndex = 9;
            labelStats_LVS.Text = "Статистика";
            // 
            // FormMain_LVS
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1316, 715);
            Controls.Add(labelStats_LVS);
            Controls.Add(labelSearch_LVS);
            Controls.Add(buttonHelp_LVS);
            Controls.Add(textBoxSearch_LVS);
            Controls.Add(chartDiagr_LVS);
            Controls.Add(textBoxStats_LVS);
            Controls.Add(buttonStats_LVS);
            Controls.Add(buttonSaveFile_LVS);
            Controls.Add(dataGridView_LVS);
            Controls.Add(buttonOpenFile_LVS);
            Name = "FormMain_LVS";
            Text = "FormMain";
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView_LVS).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartDiagr_LVS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        private Button buttonOpenFile_LVS;
        private OpenFileDialog openFileDialog_LVS;
        private DataGridView dataGridView_LVS;
        private Button buttonSaveFile_LVS;
        private Button buttonStats_LVS;
        private TextBox textBoxStats_LVS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiagr_LVS;
        private TextBox textBoxSearch_LVS;
        private Button buttonHelp_LVS;
        private SaveFileDialog saveFileDialog_LVS;
        private ToolTip toolTipHelp_LVS;
        private Label labelSearch_LVS;
        private Label labelStats_LVS;
    }
}
