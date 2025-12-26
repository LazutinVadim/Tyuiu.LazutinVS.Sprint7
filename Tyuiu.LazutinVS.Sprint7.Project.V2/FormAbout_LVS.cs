using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tyuiu.LazutinVS.Sprint7.Project.V2
{
    public partial class FormAbout_LVS : Form
    {
        public FormAbout_LVS()
        {
            InitializeComponent();
        }
        private void FormAbout_LVS_Load(object sender, EventArgs e)
        {
            this.Text = "О программе";
            this.Size = new System.Drawing.Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label labelInfo = new Label();
            labelInfo.Text = "Разработчик: Лазутин.В.С.\n" +
                             "Группа: РППб-25-1\n\n" +
                             "Sprint 7.";
            labelInfo.AutoSize = false;
            labelInfo.Dock = DockStyle.Fill; 
            labelInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Создаем кнопку ОК
            Button buttonOk = new Button();
            buttonOk.Text = "OK";
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Dock = DockStyle.Bottom; // Прилепить вниз
            buttonOk.Height = 40;
            buttonOk.Click += (s, e) => { this.Close(); };

            this.Controls.Add(labelInfo);
            this.Controls.Add(buttonOk);
        }

    }
}
