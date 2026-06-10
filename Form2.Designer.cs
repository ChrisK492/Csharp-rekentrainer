namespace C__Rekentrainer
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            maxsom = new Label();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            textBox1 = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            huidigsom = new Label();
            Atext = new Label();
            tekentekst = new Label();
            Btekst = new Label();
            label1 = new Label();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // maxsom
            // 
            maxsom.AutoSize = true;
            maxsom.Font = new Font("Showcard Gothic", 12F);
            maxsom.ForeColor = SystemColors.ButtonFace;
            maxsom.Location = new Point(34, 12);
            maxsom.Name = "maxsom";
            maxsom.Size = new Size(39, 26);
            maxsom.TabIndex = 0;
            maxsom.Text = " / 5";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 64, 0);
            button1.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(390, 12);
            button1.Name = "button1";
            button1.Size = new Size(126, 73);
            button1.TabIndex = 1;
            button1.Text = "start sommen";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngimg_com___chalk_PNG14;
            pictureBox1.Location = new Point(-39, 111);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(112, 142);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(391, 180);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 4;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // huidigsom
            // 
            huidigsom.AutoSize = true;
            huidigsom.Font = new Font("Showcard Gothic", 12F);
            huidigsom.ForeColor = SystemColors.ButtonHighlight;
            huidigsom.Location = new Point(17, 12);
            huidigsom.Name = "huidigsom";
            huidigsom.Size = new Size(24, 26);
            huidigsom.TabIndex = 5;
            huidigsom.Text = "0";
            // 
            // Atext
            // 
            Atext.AutoSize = true;
            Atext.BackColor = Color.Transparent;
            Atext.Font = new Font("Vladimir Script", 50F);
            Atext.ForeColor = Color.White;
            Atext.Location = new Point(52, 133);
            Atext.Name = "Atext";
            Atext.Size = new Size(107, 102);
            Atext.TabIndex = 2;
            Atext.Text = "A";
            // 
            // tekentekst
            // 
            tekentekst.AutoSize = true;
            tekentekst.Font = new Font("Vladimir Script", 49.8000031F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tekentekst.ForeColor = SystemColors.ButtonHighlight;
            tekentekst.Location = new Point(153, 133);
            tekentekst.Name = "tekentekst";
            tekentekst.Size = new Size(82, 102);
            tekentekst.TabIndex = 6;
            tekentekst.Text = "+";
            // 
            // Btekst
            // 
            Btekst.AutoSize = true;
            Btekst.Font = new Font("Vladimir Script", 49.8000031F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btekst.ForeColor = SystemColors.ButtonHighlight;
            Btekst.Location = new Point(216, 133);
            Btekst.Name = "Btekst";
            Btekst.Size = new Size(107, 102);
            Btekst.TabIndex = 7;
            Btekst.Text = "B";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 30F);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(322, 145);
            label1.Name = "label1";
            label1.Size = new Size(63, 67);
            label1.TabIndex = 8;
            label1.Text = "=";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 64, 0);
            button2.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ControlLightLight;
            button2.Location = new Point(381, 226);
            button2.Name = "button2";
            button2.Size = new Size(135, 44);
            button2.TabIndex = 9;
            button2.Text = "controleren";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOliveGreen;
            ClientSize = new Size(528, 450);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(Btekst);
            Controls.Add(tekentekst);
            Controls.Add(huidigsom);
            Controls.Add(textBox1);
            Controls.Add(Atext);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(maxsom);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label maxsom;
        private Button button1;
        private PictureBox pictureBox1;
        private TextBox textBox1;
        private ContextMenuStrip contextMenuStrip1;
        private Label huidigsom;
        private Label Atext;
        private Label tekentekst;
        private Label Btekst;
        private Label label1;
        private Button button2;
    }
}