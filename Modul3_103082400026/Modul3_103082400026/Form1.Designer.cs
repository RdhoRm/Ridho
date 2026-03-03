namespace Modul3_103082400026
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
            KIRIM = new Button();
            MASUKAN = new TextBox();
            OUTPUT = new Label();
            SuspendLayout();
            // 
            // KIRIM
            // 
            KIRIM.Location = new Point(290, 33);
            KIRIM.Name = "KIRIM";
            KIRIM.Size = new Size(104, 35);
            KIRIM.TabIndex = 0;
            KIRIM.Text = "Kirim ";
            KIRIM.UseVisualStyleBackColor = true;
            KIRIM.Click += button1_Click;
            // 
            // textBox1
            // 
            MASUKAN.Location = new Point(57, 40);
            MASUKAN.Name = "MASUKAN";
            MASUKAN.Size = new Size(208, 23);
            MASUKAN.TabIndex = 1;
            MASUKAN.TextChanged += textBox1_TextChanged;
            // 
            // OUTPUT
            // 
            OUTPUT.AutoSize = true;
            OUTPUT.Location = new Point(78, 97);
            OUTPUT.Name = "OUTPUT";
            OUTPUT.Size = new Size(51, 15);
            OUTPUT.TabIndex = 2;
            OUTPUT.Text = "OUTPUT";
            OUTPUT.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(OUTPUT);
            Controls.Add(MASUKAN);
            Controls.Add(KIRIM);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button KIRIM;
        private TextBox MASUKAN;
        private Label OUTPUT;
    }
}
