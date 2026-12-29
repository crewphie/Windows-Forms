using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _11.hafta_1.proje
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }


        Form1 frm1 = new Form1();
        Form2 frm2 = new Form2();
        Form3 frm3 = new Form3();
        int k, l, m;

        private void timer1_Tick(object sender, EventArgs e)
        {
            frm1.pictureBox1.Location = new Point(k, 10);
            if(k>60)
            
                timer2.Enabled = true;
            
            if (k > 255)
            {
                timer1.Enabled = false;
                k = -150;
            }
            k++;

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            frm2.pictureBox1.Location = new Point(l, 10);
            if (l > 60)
            
                timer3.Enabled = true;
            
            if (l > 255)
            {


                timer2.Enabled = false;
                l = -150;
            }
            l++;

        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            frm3.pictureBox1.Location = new Point(m, 10);
            if (m > 60)
            
                timer1.Enabled = true;
            
            if (m > 255)
            {


                timer3.Enabled = false;
                m = -150;
            }
            m++;
        }

        private void playToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm1.MdiParent = this;
            frm2.MdiParent = this;
            frm3.MdiParent = this;

            if(openFileDialog1.ShowDialog()==DialogResult.OK)
            {
                // Handle the file open logic here
                frm3.pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                m=frm3.pictureBox1.Location.X;
                frm3.Show();
                frm2.pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                l = frm2.pictureBox1.Location.X;
                frm2.Show();
                frm1.pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                k = frm1.pictureBox1.Location.X;
                frm1.Show();


            }
            this.LayoutMdi(MdiLayout.TileVertical);
            //başlat ve resim ekle
        }
    }
}
