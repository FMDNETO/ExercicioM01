using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ex004
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            

            if (txtReal.Text == "")
            {
                MessageBox.Show("Digite um número real para continuar.");
                return;
            }
            else
            {
                float.TryParse(txtReal.Text, out float numero);
                label2.Visible = true;
                label3.Visible = true;
                label4.Visible = true;

                label2.Text = $"Você digitou o valor: {txtReal.Text}";

                label3.Text = $"A parte inteira do número é:  {(int)numero:D}";

                label4.Text = $"Arredondando, temos o número: {Math.Round(numero)}";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
