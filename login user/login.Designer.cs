namespace login_user
{
    partial class login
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
            this.username = new System.Windows.Forms.Label();
            this.password = new System.Windows.Forms.Label();
            this.email = new System.Windows.Forms.Label();
            this.textbox_username = new System.Windows.Forms.TextBox();
            this.textbox_password = new System.Windows.Forms.TextBox();
            this.textbox_email = new System.Windows.Forms.TextBox();
            this.loginn = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // username
            // 
            this.username.AutoSize = true;
            this.username.Location = new System.Drawing.Point(662, 72);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(63, 16);
            this.username.TabIndex = 0;
            this.username.Text = "نام کاربری";
            // 
            // password
            // 
            this.password.AutoSize = true;
            this.password.Location = new System.Drawing.Point(674, 124);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(51, 16);
            this.password.TabIndex = 1;
            this.password.Text = "رمز عبور";
            // 
            // email
            // 
            this.email.AutoSize = true;
            this.email.Location = new System.Drawing.Point(688, 176);
            this.email.Name = "email";
            this.email.Size = new System.Drawing.Size(31, 16);
            this.email.TabIndex = 2;
            this.email.Text = "ایمیل";
            // 
            // textbox_username
            // 
            this.textbox_username.Location = new System.Drawing.Point(491, 72);
            this.textbox_username.Name = "textbox_username";
            this.textbox_username.Size = new System.Drawing.Size(100, 22);
            this.textbox_username.TabIndex = 3;
            // 
            // textbox_password
            // 
            this.textbox_password.Location = new System.Drawing.Point(491, 118);
            this.textbox_password.Name = "textbox_password";
            this.textbox_password.Size = new System.Drawing.Size(100, 22);
            this.textbox_password.TabIndex = 4;
            // 
            // textbox_email
            // 
            this.textbox_email.Location = new System.Drawing.Point(491, 170);
            this.textbox_email.Name = "textbox_email";
            this.textbox_email.Size = new System.Drawing.Size(100, 22);
            this.textbox_email.TabIndex = 5;
            // 
            // loginn
            // 
            this.loginn.Location = new System.Drawing.Point(357, 286);
            this.loginn.Name = "loginn";
            this.loginn.Size = new System.Drawing.Size(75, 23);
            this.loginn.TabIndex = 6;
            this.loginn.Text = "ورود";
            this.loginn.UseVisualStyleBackColor = true;
            this.loginn.Click += new System.EventHandler(this.loginn_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(357, 335);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "انصراف";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.loginn);
            this.Controls.Add(this.textbox_email);
            this.Controls.Add(this.textbox_password);
            this.Controls.Add(this.textbox_username);
            this.Controls.Add(this.email);
            this.Controls.Add(this.password);
            this.Controls.Add(this.username);
            this.Name = "login";
            this.Text = "login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label username;
        private System.Windows.Forms.Label password;
        private System.Windows.Forms.Label email;
        private System.Windows.Forms.TextBox textbox_username;
        private System.Windows.Forms.TextBox textbox_password;
        private System.Windows.Forms.TextBox textbox_email;
        private System.Windows.Forms.Button loginn;
        private System.Windows.Forms.Button button1;
    }
}