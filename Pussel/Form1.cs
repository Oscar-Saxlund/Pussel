using Pussel.Properties;
using System.Security.Cryptography;

namespace Pussel
{
    public partial class Form1 : Form
    {
        int ruta1 = 0;
        int ruta2 = 0;
        int ruta3 = 0;
        int ruta4 = 0;

        public Form1()
        {
            InitializeComponent();
        }



        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ruta1 = ruta1 + 1;
            if (ruta1 == 1)
            {
                pictureBox1.Image = Properties.Resources.kepupleft;
            }
            if (ruta1 == 2)
            {
                pictureBox1.Image = Properties.Resources.appleupleft;
            }
            if (ruta1 == 3)
            {
                pictureBox1.Image = Properties.Resources.antupleft;
            }
            if (ruta1 == 4)
            {
                ruta1 = 0;
            }
            rätt();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ruta2 = ruta2 + 1;
            if (ruta2 == 1)
            {
                pictureBox2.Image = Properties.Resources.antdownleft;
            }
            if (ruta2 == 2)
            {
                pictureBox2.Image = Properties.Resources.appledownleft;
            }
            if (ruta2 == 3)
            {
                pictureBox2.Image = Properties.Resources.kevdownleft;
            }
            if (ruta2 == 4)
            {
                ruta2 = 0;
            }
            rätt();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            ruta3 = ruta3 + 1;
            if (ruta3 == 1)
            {
                pictureBox3.Image = Properties.Resources.appleupright;
            }
            if (ruta3 == 2)
            {
                pictureBox3.Image = Properties.Resources.antupright;
            }
            if (ruta3 == 3)
            {
                pictureBox3.Image = Properties.Resources.kevupright;
            }
            if (ruta3 == 4)
            {
                ruta3 = 0;
            }
            rätt();
        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            ruta4 = ruta4 + 1;
            if (ruta4 == 1)
            {
                pictureBox4.Image = Properties.Resources.kevdownright;
            }
            if (ruta4 == 2)
            {
                pictureBox4.Image = Properties.Resources.antdownright;
            }
            if (ruta4 == 3)
            {
                pictureBox4.Image = Properties.Resources.appledownright;
            }
            if (ruta4 == 4)
            {
                ruta4 = 0;
            }
            rätt();

        }
        private void rätt()
        {
            if (ruta1 == 1 && ruta2 == 3 && ruta3 == 3 && ruta4 == 1)
            {
                MessageBox.Show("rätt!");
            }
            if (ruta1 == 3 && ruta2 == 1 && ruta3 == 2 && ruta4 == 2)
            {
                MessageBox.Show("rätt!");
            }
            if (ruta1 == 2 && ruta2 == 2 && ruta3 == 1 && ruta4 == 3)
            {
                MessageBox.Show("rätt!");
            }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ruta1 = RandomNumberGenerator.GetInt32(1, 4);
            if (ruta1 == 1)
            {
                pictureBox1.Image = Properties.Resources.kepupleft;
            }
            if (ruta1 == 2)
            {
                pictureBox1.Image = Properties.Resources.appleupleft;
            }
            if (ruta1 == 3)
            {
                pictureBox1.Image = Properties.Resources.antupleft;
            }
            ruta2 = RandomNumberGenerator.GetInt32(1, 4);
            if (ruta2 == 1)
            {
                pictureBox2.Image = Properties.Resources.antdownleft;
            }
            if (ruta2 == 2)
            {
                pictureBox2.Image = Properties.Resources.appledownleft;
            }
            if (ruta2 == 3)
            {
                pictureBox2.Image = Properties.Resources.kevdownleft;
            }
            ruta3 = RandomNumberGenerator.GetInt32(1, 4);
            if (ruta3 == 1)
            {
                pictureBox3.Image = Properties.Resources.appleupright;
            }
            if (ruta3 == 2)
            {
                pictureBox3.Image = Properties.Resources.antupright;
            }
            if (ruta3 == 3)
            {
                pictureBox3.Image = Properties.Resources.kevupright;
            }
            ruta4 = RandomNumberGenerator.GetInt32(1, 4);
            if (ruta4 == 1)
            {
                pictureBox4.Image = Properties.Resources.kevdownright;
            }
            if (ruta4 == 2)
            {
                pictureBox4.Image = Properties.Resources.antdownright;
            }
            if (ruta4 == 3)
            {
                pictureBox4.Image = Properties.Resources.appledownright;
            }
        }
    }
}
