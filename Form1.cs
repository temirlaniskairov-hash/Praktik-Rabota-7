using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ПР___7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int[] Mas = new int[35];

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            Random rand = new Random();
            for (int i = 0; i < 35; i++)
            {
                Mas[i] = rand.Next(-50, 50);
                listBox1.Items.Add($"Mas[{i}] = {Mas[i]}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            int S = 0;           
            long P = 1;          
            bool hasOdd = false; 
            for (int i = 0; i < 35; i++)
            {
                if (Math.Abs(Mas[i]) % 2 == 0 && Mas[i] < 3)
                {
                    S += Mas[i];
                }
                if (Math.Abs(Mas[i]) % 2 != 0 && Mas[i] > 1)
                {
                    P *= Mas[i];
                    hasOdd = true;
                }
                listBox2.Items.Add("Mas[" + i.ToString() + "] = " + Mas[i].ToString());
            }
            if (!hasOdd)
            {
                P = 0;
            }
            long R = S + P;
            listBox2.Items.Add("-----------------------------------------");
            listBox2.Items.Add($"Сумма S (четные < 3) = {S}");
            listBox2.Items.Add($"Произведение P (нечетные > 1) = {P}");
            listBox2.Items.Add($"Результат R = S + P = {R}");
        }
    }
}
