namespace WinFormsApp1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Painel = new Panel();
            ButtonClose = new Button();
            label1 = new Label();
            button1 = new Button();
            panel1 = new Panel();
            button3 = new Button();
            Painel.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Painel
            // 
            Painel.BackColor = SystemColors.HotTrack;
            Painel.Controls.Add(ButtonClose);
            Painel.Controls.Add(label1);
            Painel.Controls.Add(button1);
            Painel.Dock = DockStyle.Top;
            Painel.Location = new Point(0, 0);
            Painel.Name = "Painel";
            Painel.Size = new Size(800, 92);
            Painel.TabIndex = 0;
            Painel.Paint += panel1_Paint;
            // 
            // ButtonClose
            // 
            ButtonClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ButtonClose.FlatAppearance.BorderColor = Color.White;
            ButtonClose.FlatAppearance.BorderSize = 0;
            ButtonClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            ButtonClose.FlatAppearance.MouseOverBackColor = Color.Red;
            ButtonClose.FlatStyle = FlatStyle.Flat;
            ButtonClose.Image = (Image)resources.GetObject("ButtonClose.Image");
            ButtonClose.Location = new Point(713, 34);
            ButtonClose.Name = "ButtonClose";
            ButtonClose.Size = new Size(40, 40);
            ButtonClose.TabIndex = 2;
            ButtonClose.UseVisualStyleBackColor = true;
            ButtonClose.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe Print", 30F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(285, 71);
            label1.TabIndex = 1;
            label1.Text = "Meu Sistema";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.FlatAppearance.BorderColor = Color.White;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            button1.FlatAppearance.MouseOverBackColor = Color.Red;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(1147, 204);
            button1.Name = "button1";
            button1.Size = new Size(28, 26);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(button3);
            panel1.Dock = DockStyle.Left;
            panel1.ForeColor = SystemColors.ControlLightLight;
            panel1.Location = new Point(0, 92);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 358);
            panel1.TabIndex = 1;
            // 
            // button3
            // 
            button3.FlatAppearance.BorderColor = Color.White;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseDownBackColor = Color.White;
            button3.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe Print", 15F);
            button3.ForeColor = Color.Black;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(33, 21);
            button3.Name = "button3";
            button3.Size = new Size(128, 47);
            button3.TabIndex = 0;
            button3.Text = "Clientes";
            button3.TextAlign = ContentAlignment.MiddleRight;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(Painel);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            Painel.ResumeLayout(false);
            Painel.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel Painel;
        private Button button1;
        private Label label1;
        private Panel panel1;
        private Button ButtonClose;
        private Button button3;
    }
}
