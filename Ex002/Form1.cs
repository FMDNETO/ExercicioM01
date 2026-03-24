using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ex002
{
    public partial class Form1 : Form
    {
        string[] texto = { "MEU", "BRASIL", "BRASILEIRO" };
        public Form1()
        {
            ;
            InitializeComponent();
        }

        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            await Task.Delay(1000);
            lblTexto1.Visible = true;
            lblTexto1.Text = texto[0];
            lblTexto1.BackColor = Color.Blue;
            lblTexto1.ForeColor = Color.White;
            
            await Task.Delay(1000);
            lblTexto2.Visible = true;
            lblTexto2.Text = texto[1];
            lblTexto2.BackColor = Color.Yellow;
            lblTexto2.ForeColor = Color.Green;

            await Task.Delay(1000);
            lblTexto3.Visible = true;
            lblTexto3.Text = texto[2];
            lblTexto3.BackColor = Color.Green;
            lblTexto3.ForeColor = Color.Yellow;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
