using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _9.hafta_5.proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n=Convert.ToInt32(textBox1.Text);
            listBox1.Items.Clear();
            for(int i=0;i<n;i++)
                listBox1.Items.Add(Fibonacci(i));

        }
        int Fibonacci (int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;
            return Fibonacci(n - 1) + Fibonacci(n - 2);
            //return n <= 1 ? n : Fibonacci(n - 1) + Fibonacci(n - 2);
        }
    }
}
