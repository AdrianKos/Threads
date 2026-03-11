namespace Threads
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
            pcbColor = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            btnIniciar = new Button();
            ((System.ComponentModel.ISupportInitialize)pcbColor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pcbColor
            // 
            pcbColor.Location = new Point(12, 12);
            pcbColor.Name = "pcbColor";
            pcbColor.Size = new Size(207, 301);
            pcbColor.TabIndex = 0;
            pcbColor.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(276, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(232, 301);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Location = new Point(563, 12);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(200, 301);
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(347, 360);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(75, 23);
            btnIniciar.TabIndex = 3;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(775, 450);
            Controls.Add(btnIniciar);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pcbColor);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pcbColor).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pcbColor;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Button btnIniciar;
    }
}
