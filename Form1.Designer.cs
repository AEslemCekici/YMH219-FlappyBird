namespace YMH219_FlappyBird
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
            picKus = new PictureBox();
            picZemin = new PictureBox();
            lblSkor = new Label();
            lblEnYuksek = new Label();
            pnlMesaj = new Panel();
            lblBaşlik = new Label();
            lblDetay = new Label();
            btnYeniOyun = new Button();
            timtmrOyuner1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picKus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picZemin).BeginInit();
            pnlMesaj.SuspendLayout();
            SuspendLayout();
            // 
            // picKus
            // 
            picKus.BackColor = Color.Transparent;
            picKus.Location = new Point(80, 250);
            picKus.Name = "picKus";
            picKus.Size = new Size(34, 28);
            picKus.TabIndex = 0;
            picKus.TabStop = false;
            // 
            // picZemin
            // 
            picZemin.BackColor = Color.SaddleBrown;
            picZemin.Dock = DockStyle.Bottom;
            picZemin.Location = new Point(0, 533);
            picZemin.Name = "picZemin";
            picZemin.Size = new Size(432, 70);
            picZemin.TabIndex = 1;
            picZemin.TabStop = false;
            // 
            // lblSkor
            // 
            lblSkor.AutoSize = true;
            lblSkor.BackColor = Color.DarkSlateGray;
            lblSkor.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSkor.ForeColor = Color.White;
            lblSkor.Location = new Point(12, 12);
            lblSkor.Name = "lblSkor";
            lblSkor.Padding = new Padding(6);
            lblSkor.Size = new Size(101, 43);
            lblSkor.TabIndex = 2;
            lblSkor.Text = "Skor: 0";
            // 
            // lblEnYuksek
            // 
            lblEnYuksek.AutoSize = true;
            lblEnYuksek.BackColor = Color.DarkSlateGray;
            lblEnYuksek.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblEnYuksek.ForeColor = Color.Gold;
            lblEnYuksek.Location = new Point(250, 12);
            lblEnYuksek.Name = "lblEnYuksek";
            lblEnYuksek.Padding = new Padding(6);
            lblEnYuksek.Size = new Size(159, 43);
            lblEnYuksek.TabIndex = 3;
            lblEnYuksek.Text = "En Yüksek: 0";
            // 
            // pnlMesaj
            // 
            pnlMesaj.BackColor = Color.Cornsilk;
            pnlMesaj.BorderStyle = BorderStyle.FixedSingle;
            pnlMesaj.Controls.Add(btnYeniOyun);
            pnlMesaj.Controls.Add(lblDetay);
            pnlMesaj.Controls.Add(lblBaşlik);
            pnlMesaj.Location = new Point(67, 150);
            pnlMesaj.Name = "pnlMesaj";
            pnlMesaj.Size = new Size(300, 230);
            pnlMesaj.TabIndex = 4;
            // 
            // lblBaşlik
            // 
            lblBaşlik.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaşlik.ForeColor = Color.OrangeRed;
            lblBaşlik.Location = new Point(0, 20);
            lblBaşlik.Name = "lblBaşlik";
            lblBaşlik.Size = new Size(298, 50);
            lblBaşlik.TabIndex = 5;
            lblBaşlik.Text = "FLAPPY BİRD";
            lblBaşlik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDetay
            // 
            lblDetay.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblDetay.ForeColor = Color.DarkSlateGray;
            lblDetay.Location = new Point(0, 87);
            lblDetay.Name = "lblDetay";
            lblDetay.Size = new Size(298, 70);
            lblDetay.TabIndex = 5;
            lblDetay.Text = "Boşluk veya Yukarı Ok ile zıpla";
            lblDetay.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnYeniOyun
            // 
            btnYeniOyun.BackColor = Color.ForestGreen;
            btnYeniOyun.Cursor = Cursors.Hand;
            btnYeniOyun.FlatStyle = FlatStyle.Flat;
            btnYeniOyun.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnYeniOyun.ForeColor = Color.White;
            btnYeniOyun.Location = new Point(69, 165);
            btnYeniOyun.Name = "btnYeniOyun";
            btnYeniOyun.Size = new Size(160, 45);
            btnYeniOyun.TabIndex = 6;
            btnYeniOyun.Text = "Yeni Oyun";
            btnYeniOyun.UseVisualStyleBackColor = false;
            // 
            // timtmrOyuner1
            // 
            timtmrOyuner1.Interval = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(432, 603);
            Controls.Add(pnlMesaj);
            Controls.Add(lblEnYuksek);
            Controls.Add(lblSkor);
            Controls.Add(picZemin);
            Controls.Add(picKus);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Flappy Bird";
            ((System.ComponentModel.ISupportInitialize)picKus).EndInit();
            ((System.ComponentModel.ISupportInitialize)picZemin).EndInit();
            pnlMesaj.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picKus;
        private PictureBox picZemin;
        private Label lblSkor;
        private Label lblEnYuksek;
        private Panel pnlMesaj;
        private Label lblDetay;
        private Label lblBaşlik;
        private Button btnYeniOyun;
        private System.Windows.Forms.Timer timtmrOyuner1;
    }
}
