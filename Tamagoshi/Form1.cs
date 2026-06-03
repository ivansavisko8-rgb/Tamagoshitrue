namespace Tamagoshi
{
    public partial class Form1 : Form
    {
        int sleep = 0;
        public Form1()
        {
            InitializeComponent();
            pictureBox1.Image = imageList1.Images[0];
        }

        private void button1_Click(object sender, EventArgs e)
        {
            progressBar1.Value -= 100;
            pictureBox1.Image = imageList1.Images[1];
        }
        private void button2_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = imageList1.Images[3];
            sleep = 1;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Value++;
            if (sleep==1)
                progressBar2.Value-=10;
            else
                progressBar2.Value++;
            progressBar3.Value--;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = imageList1.Images[4];
            if (progressBar3.Value< progressBar3.Maximum-100)  
            progressBar3.Value += 100;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = imageList1.Images[0];
            sleep = 0;
        }
    }
}
