namespace Tamagoshi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            imageList1 = new ImageList(components);
            pictureBox1 = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            progressBar1 = new ProgressBar();
            progressBar2 = new ProgressBar();
            progressBar3 = new ProgressBar();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "1 (1).jpg");
            imageList1.Images.SetKeyName(1, "3 (1).jpg");
            imageList1.Images.SetKeyName(2, "2 (1).jpg");
            imageList1.Images.SetKeyName(3, "4 (1).jpg");
            imageList1.Images.SetKeyName(4, "5 (1).jpg");
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(187, 176);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(367, 309);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(187, 72);
            button1.Name = "button1";
            button1.Size = new Size(116, 39);
            button1.TabIndex = 1;
            button1.Text = "Годувати";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(309, 72);
            button2.Name = "button2";
            button2.Size = new Size(116, 39);
            button2.TabIndex = 2;
            button2.Text = "Спати";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(549, 73);
            button3.Name = "button3";
            button3.Size = new Size(125, 38);
            button3.TabIndex = 3;
            button3.Text = "Гуляти";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 10;
            timer1.Tick += timer1_Tick;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(886, 176);
            progressBar1.Maximum = 10000;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(206, 35);
            progressBar1.TabIndex = 4;
            progressBar1.Value = 5000;
            // 
            // progressBar2
            // 
            progressBar2.Location = new Point(886, 252);
            progressBar2.Maximum = 10000;
            progressBar2.Name = "progressBar2";
            progressBar2.Size = new Size(206, 35);
            progressBar2.TabIndex = 5;
            progressBar2.Value = 5000;
            // 
            // progressBar3
            // 
            progressBar3.Location = new Point(886, 329);
            progressBar3.Maximum = 10000;
            progressBar3.Name = "progressBar3";
            progressBar3.Size = new Size(206, 35);
            progressBar3.TabIndex = 6;
            progressBar3.Value = 10000;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(810, 176);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 8;
            label1.Text = "Голод";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(810, 252);
            label2.Name = "label2";
            label2.Size = new Size(41, 15);
            label2.TabIndex = 9;
            label2.Text = "Втома";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(810, 329);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 10;
            label3.Text = "Щястя";
            // 
            // button4
            // 
            button4.Location = new Point(431, 72);
            button4.Name = "button4";
            button4.Size = new Size(115, 39);
            button4.TabIndex = 11;
            button4.Text = "wake up";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1151, 617);
            Controls.Add(button4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(progressBar3);
            Controls.Add(progressBar2);
            Controls.Add(progressBar1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ImageList imageList1;
        private PictureBox pictureBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private System.Windows.Forms.Timer timer1;
        private ProgressBar progressBar1;
        private ProgressBar progressBar2;
        private ProgressBar progressBar3;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button4;
    }
}
