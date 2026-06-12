namespace Lost_and_Found
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            label6 = new Label();
            EmailBox2 = new TextBox();
            label8 = new Label();
            passwordBox4 = new TextBox();
            label1 = new Label();
            Loginbutton = new Button();
            label2 = new Label();
            Singuplabel3 = new Label();
            panel1 = new Panel();
            label3 = new Label();
            picturepanel2 = new Panel();
            label4 = new Label();
            Registrationpaneltext1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(544, 166);
            label6.Name = "label6";
            label6.Size = new Size(39, 15);
            label6.TabIndex = 13;
            label6.Text = "Email ";
            // 
            // EmailBox2
            // 
            EmailBox2.Location = new Point(544, 184);
            EmailBox2.Name = "EmailBox2";
            EmailBox2.Size = new Size(190, 23);
            EmailBox2.TabIndex = 12;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(544, 229);
            label8.Name = "label8";
            label8.Size = new Size(59, 15);
            label8.TabIndex = 15;
            label8.Text = "Password";
            // 
            // passwordBox4
            // 
            passwordBox4.Location = new Point(544, 247);
            passwordBox4.Name = "passwordBox4";
            passwordBox4.Size = new Size(190, 23);
            passwordBox4.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(534, 90);
            label1.Name = "label1";
            label1.Size = new Size(225, 30);
            label1.TabIndex = 16;
            label1.Text = "Lost and Found Portal";
            // 
            // Loginbutton
            // 
            Loginbutton.BackColor = Color.FromArgb(128, 128, 255);
            Loginbutton.Location = new Point(571, 294);
            Loginbutton.Name = "Loginbutton";
            Loginbutton.Size = new Size(135, 33);
            Loginbutton.TabIndex = 17;
            Loginbutton.Text = "Login";
            Loginbutton.UseVisualStyleBackColor = false;
            Loginbutton.Click += Loginbutton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(554, 345);
            label2.Name = "label2";
            label2.Size = new Size(131, 15);
            label2.TabIndex = 18;
            label2.Text = "Don't have an aacount?";
            // 
            // Singuplabel3
            // 
            Singuplabel3.AutoSize = true;
            Singuplabel3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Singuplabel3.ForeColor = SystemColors.Highlight;
            Singuplabel3.Location = new Point(684, 345);
            Singuplabel3.Name = "Singuplabel3";
            Singuplabel3.Size = new Size(50, 15);
            Singuplabel3.TabIndex = 19;
            Singuplabel3.Text = "Sign Up";
            Singuplabel3.Click += Singuplabel3_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLightLight;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(picturepanel2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(Registrationpaneltext1);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(469, 558);
            panel1.TabIndex = 20;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaption;
            label3.Location = new Point(156, 56);
            label3.Name = "label3";
            label3.Size = new Size(171, 30);
            label3.TabIndex = 3;
            label3.Text = "WELCOME BACK";
            // 
            // picturepanel2
            // 
            picturepanel2.BackgroundImage = (Image)resources.GetObject("picturepanel2.BackgroundImage");
            picturepanel2.Location = new Point(41, 89);
            picturepanel2.Name = "picturepanel2";
            picturepanel2.Size = new Size(399, 286);
            picturepanel2.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            label4.Location = new Point(131, 414);
            label4.Name = "label4";
            label4.Size = new Size(229, 25);
            label4.TabIndex = 1;
            label4.Text = "Reconnect with the world";
            // 
            // Registrationpaneltext1
            // 
            Registrationpaneltext1.AutoSize = true;
            Registrationpaneltext1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            Registrationpaneltext1.Location = new Point(144, 389);
            Registrationpaneltext1.Name = "Registrationpaneltext1";
            Registrationpaneltext1.Size = new Size(193, 25);
            Registrationpaneltext1.TabIndex = 0;
            Registrationpaneltext1.Text = "Find what you've lost";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(845, 560);
            Controls.Add(panel1);
            Controls.Add(Singuplabel3);
            Controls.Add(label2);
            Controls.Add(Loginbutton);
            Controls.Add(label1);
            Controls.Add(label8);
            Controls.Add(passwordBox4);
            Controls.Add(label6);
            Controls.Add(EmailBox2);
            Name = "Login";
            Text = "Login";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label6;
        private TextBox EmailBox2;
        private Label label8;
        private TextBox passwordBox4;
        private Label label1;
        private Button Loginbutton;
        private Label label2;
        private Label Singuplabel3;
        private Panel panel1;
        private Label label3;
        private Panel picturepanel2;
        private Label label4;
        private Label Registrationpaneltext1;
    }
}