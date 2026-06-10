namespace C__Rekentrainer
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
            Naamtext = new TextBox();
            Niveaukeuze = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            button1 = new Button();
            aantalsommenText = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)aantalsommenText).BeginInit();
            SuspendLayout();
            // 
            // Naamtext
            // 
            Naamtext.Location = new Point(168, 114);
            Naamtext.Name = "Naamtext";
            Naamtext.Size = new Size(277, 27);
            Naamtext.TabIndex = 0;
            // 
            // Niveaukeuze
            // 
            Niveaukeuze.DropDownHeight = 200;
            Niveaukeuze.DropDownStyle = ComboBoxStyle.DropDownList;
            Niveaukeuze.FormattingEnabled = true;
            Niveaukeuze.IntegralHeight = false;
            Niveaukeuze.ItemHeight = 20;
            Niveaukeuze.Location = new Point(168, 154);
            Niveaukeuze.Name = "Niveaukeuze";
            Niveaukeuze.Size = new Size(277, 28);
            Niveaukeuze.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Gill Sans Ultra Bold", 20F);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(95, 31);
            label1.Name = "label1";
            label1.Size = new Size(367, 48);
            label1.TabIndex = 2;
            label1.Text = "C# Rekentrainer";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(95, 118);
            label2.Name = "label2";
            label2.Size = new Size(54, 18);
            label2.TabIndex = 3;
            label2.Text = "Naam:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(95, 164);
            label3.Name = "label3";
            label3.Size = new Size(67, 18);
            label3.TabIndex = 4;
            label3.Text = "Niveau:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.calculator_isolated_on_transparant_background_3d_illustration_high_resolution_png;
            pictureBox1.Location = new Point(287, 262);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(283, 194);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(28, 210);
            label4.Name = "label4";
            label4.Size = new Size(134, 18);
            label4.TabIndex = 7;
            label4.Text = "aantal sommen:";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 64, 0);
            button1.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(168, 262);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 8;
            button1.Text = "verder";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // aantalsommenText
            // 
            aantalsommenText.Location = new Point(168, 201);
            aantalsommenText.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            aantalsommenText.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            aantalsommenText.Name = "aantalsommenText";
            aantalsommenText.Size = new Size(277, 27);
            aantalsommenText.TabIndex = 9;
            aantalsommenText.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrange;
            ClientSize = new Size(582, 478);
            Controls.Add(aantalsommenText);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Niveaukeuze);
            Controls.Add(Naamtext);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)aantalsommenText).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Naamtext;
        private ComboBox Niveaukeuze;
        private Label label1;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox1;
        private Label label4;
        private Button button1;
        private NumericUpDown aantalsommenText;
    }
}
