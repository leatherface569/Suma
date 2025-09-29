using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Suma
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int numero1) && int.TryParse(textBox2.Text, out int numero2))
            {
                int suma = numero1 + numero2;
                MessageBox.Show($"La suma es: {suma}", "Resultado");
            }
            else
            {
                MessageBox.Show("Por favor, ingrese números válidos en ambos campos.", "Error");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            MessageBox.Show($"Gracias por usar Winforms no SPAM:{textBox1.Text}");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }
    }
}
