using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ArrayEsercizio
{
    public partial class Form1 : Form
    {
        public struct ContoBancario
        {
            public string Nome;
            public int Conto;
            public int Saldo;

           
            public ContoBancario(string nome, int conto, int saldo)
            {
                Nome = nome;
                Conto = conto;
                Saldo = saldo;
            }
        }

        ContoBancario[] clienti = new ContoBancario[]
        {
            new ContoBancario("ROSSI MARIO", 11264, 11534),
            new ContoBancario("BIANCHI LUIGI", 99780, -2345),
            new ContoBancario("BELLI GIULIA", 00342, 3451),
            new ContoBancario("DOTTI FABIO", 03419, 127),
            new ContoBancario("MERLI GIANNA", 34562, 45673),
            new ContoBancario("ZERI GIULIO", 09887, -13),
            new ContoBancario("BOTTI MARIA", 02341, 3452)
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Inserire i parametri", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string val = Convert.ToString(textBox2.Text);
                for (int i = 0; i < clienti.Length; i++)
                {
                    if (val == clienti[i].Nome)
                    {
                        label3.Text = Convert.ToString(clienti[i].Conto);
                        label1.Text = Convert.ToString(clienti[i].Saldo);
                    }
                }
            }
        }

      
        private void button5_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Inserire i parametri", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                int n = Convert.ToInt32(textBox3.Text);
                for (int i = 0; i < clienti.Length; i++)
                {
                    if (n == clienti[i].Conto)
                    {
                        label6.Text = clienti[i].Nome;
                        label7.Text = Convert.ToString(clienti[i].Saldo);
                    }
                }
            }
        }

      
        private void button1_Click(object sender, EventArgs e)
        {
            int sMax = 0;
            string nMax = " ";
            for (int i = 0; i < clienti.Length; i++)
            {
                if (i == 0)
                {
                    sMax = clienti[i].Saldo;
                    nMax = clienti[i].Nome;
                }
                else if (sMax < clienti[i].Saldo)
                {
                    sMax = clienti[i].Saldo;
                    nMax = clienti[i].Nome;
                }
            }
            label8.Text = nMax;
        }

       
        private void button2_Click(object sender, EventArgs e)
        {
            label9.Text = "";
            for (int i = 0; i < clienti.Length; i++)
            {
                if (clienti[i].Saldo < 0)
                {
                    label9.Text = label9.Text + " " + clienti[i].Nome;
                }
            }
        }

        
        private void button3_Click(object sender, EventArgs e)
        {
            double somma = 0;
            for (int i = 0; i < clienti.Length; i++)
            {
                somma = somma + clienti[i].Saldo;
            }

            double media = somma / clienti.Length;
            label10.Text = media.ToString("F2");
        }

      
        private void button6_Click(object sender, EventArgs e)
        { ContoBancario[] clientiCopy = (ContoBancario[])clienti.Clone();

            for (int i = 0; i < clientiCopy.Length; i++)
            {
                for (int j = i + 1; j < clientiCopy.Length; j++)
                {
                    if (clientiCopy[i].Saldo > clientiCopy[j].Saldo)
                    {
                        
                        ContoBancario temp = clientiCopy[i];
                        clientiCopy[i] = clientiCopy[j];
                        clientiCopy[j] = temp;
                    }
                }
            }

            label11.Text = "";
            for (int i = 0; i < clientiCopy.Length; i++)
            {
                label11.Text += clientiCopy[i].Nome + "\n";
            }
        }

       
        private void button7_Click(object sender, EventArgs e)
        {
           
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();

            for (int i = 0; i < clienti.Length; i++)
            {
                listBox1.Items.Add(clienti[i].Nome);
                listBox2.Items.Add(clienti[i].Conto);
                listBox3.Items.Add(clienti[i].Saldo);
            }
        }
    }
}