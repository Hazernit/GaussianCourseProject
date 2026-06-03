using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GaussianCourseProject
{
    public partial class IntroForm : Form
    {
        public IntroForm()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("На следующем этапе здесь откроется основная форма расчёта.");

            //MainForm mainForm = new MainForm();
            //mainForm.Show();

            //this.Hide();

            MainForm mainForm = new MainForm();

            mainForm.FormClosed += (s, args) => this.Close();

            mainForm.Show();
            this.Hide();
        }
    }
}
