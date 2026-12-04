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
        public Form1()
        {
            InitializeComponent();
        }
        


        string[] nome = new string[] { "ROSSI MARIO", "BIANCHI LUIGI", "BELLI GIULIA", "DOTTI FABIO", "MERLI GIANNA", "ZERI GIULIO", "BOTTI MARIA" };
        int[] conto = new int[] { 11264, 99780, 00342, 03419, 34562, 09887, 02341 };
        int[] saldo = new int[] { 11534, -2345, 3451, 127, 45673, -13, 3452 };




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
                for (int i = 0; i < 7; i++)
                {
                    if (val == nome[i])
                    {
                        label3.Text = Convert.ToString(conto[i]);
                        label1.Text = Convert.ToString(saldo[i]);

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
                for (int i = 0; i < 7; i++)
                {
                    if (n == conto[i])
                    {
                        label6.Text = nome[i];
                        label7.Text = Convert.ToString(saldo[i]);
                    }
                }
            }
              
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sMax = 0;
            string nMax = " ";
            for (int i = 0; i < 7; i++)
            {
                if (i == 0)
                {
                    sMax = saldo[i];
                    nMax = nome[i];
                }
                else if (sMax < saldo[i])
                {
                    sMax = saldo[i];
                    nMax = nome[i];
                }

            }
            label8.Text = nMax;


        }

        private void button2_Click(object sender, EventArgs e)
        {
            label9.Text = "";
            for (int i = 0; i < 7; i++)
            {
                if (saldo[i] < 0)
                {
                    label9.Text = label9.Text + " "  + nome[i];


                }



            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double somma = 0; 
            for (int i = 0; i < 7; i++)
            {
                somma = somma + saldo[i]; 
            }

            double media = somma / 7;

            label10.Text = media.ToString("F2");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            double[] saldoConto = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            string[] Cognome = { "ROSSI", "BIANCHI", "BELLI", "DOTTI", "MERLI", "ZERI", "BOTTI" };
            string[] numeroConto = { "11264, 99780, 00342, 03419, 34562, 09887, 02341" };
            string[] nomCopy = (string[])Cognome.Clone();
            double[] saldiCopy = (double[])saldoConto.Clone();
            for (int i = 0; i < saldiCopy.Length; i++)
            {
                for (int j = i + 1; j < saldiCopy.Length; j++)
                {
                    if (saldiCopy[i] > saldiCopy[j])
                    {
                        double tempoSaldo = saldiCopy[i];
                        saldiCopy[i] = saldiCopy[j];
                        saldiCopy[j] = tempoSaldo;

                        string tempCognome = nomCopy[i];
                        nomCopy[i] = nomCopy[j];
                        nomCopy[j] = tempCognome;
                    }
                }
            }
            label11.Text = "";
            for (int i = 0; i < nomCopy.Length; i++)
            {
                label11.Text += nomCopy[i].ToString() + "\n";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 7; i++)
            {
                listBox1.Items.Add(nome[i]);
                listBox2.Items.Add(conto[i]);
                listBox3.Items.Add(saldo[i]);
            }
        }
    }
}
        
    




