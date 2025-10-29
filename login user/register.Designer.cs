namespace login_user
{
    partial class btn_register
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
            this.pass2 = new System.Windows.Forms.Label();
            this.textbox_username = new System.Windows.Forms.TextBox();
            this.textBox_password = new System.Windows.Forms.TextBox();
            this.textBox_pass2 = new System.Windows.Forms.TextBox();
            this.btn_registerr = new System.Windows.Forms.Button();
            this.cancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // username
            // 
            this.username.AutoSize = true;
            this.username.Location = new System.Drawing.Point(681, 51);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(63, 16);
            this.username.TabIndex = 0;
            this.username.Text = "نام کاربری";
            // 
            // password
            // 
            this.password.AutoSize = true;
            this.password.Location = new System.Drawing.Point(681, 108);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(48, 16);
            this.password.TabIndex = 1;
            this.password.Text = "رمزعبور";
            // 
            // pass2
            // 
            this.pass2.AutoSize = true;
            this.pass2.Location = new System.Drawing.Point(681, 169);
            this.pass2.Name = "pass2";
            this.pass2.Size = new System.Drawing.Size(78, 16);
            this.pass2.TabIndex = 2;
            this.pass2.Text = "تکرار رمزعبور";
            // 
            // textbox_username
            // 
            this.textbox_username.Location = new System.Drawing.Point(537, 44);
            this.textbox_username.Name = "textbox_username";
            this.textbox_username.Size = new System.Drawing.Size(100, 22);
            this.textbox_username.TabIndex = 3;
            // 
            // textBox_password
            // 
            this.textBox_password.Location = new System.Drawing.Point(537, 102);
            this.textBox_password.Name = "textBox_password";
            this.textBox_password.Size = new System.Drawing.Size(100, 22);
            this.textBox_password.TabIndex = 4;
            // 
            // textBox_pass2
            // 
            this.textBox_pass2.Location = new System.Drawing.Point(537, 169);
            this.textBox_pass2.Name = "textBox_pass2";
            this.textBox_pass2.Size = new System.Drawing.Size(100, 22);
            this.textBox_pass2.TabIndex = 5;
            // 
            // btn_registerr
            // 
            this.btn_registerr.Location = new System.Drawing.Point(412, 261);
            this.btn_registerr.Name = "btn_registerr";
            this.btn_registerr.Size = new System.Drawing.Size(75, 23);
            this.btn_registerr.TabIndex = 6;
            this.btn_registerr.Text = "ثبت نام";
            this.btn_registerr.UseVisualStyleBackColor = true;
            this.btn_registerr.Click += new System.EventHandler(this.btn_registerr_Click);
            // 
            // cancel
            // 
            this.cancel.Location = new System.Drawing.Point(412, 323);
            this.cancel.Name = "cancel";
            this.cancel.Size = new System.Drawing.Size(75, 23);
            this.cancel.TabIndex = 7;
            this.cancel.Text = "انصراف";
            this.cancel.UseVisualStyleBackColor = true;
            this.cancel.Click += new System.EventHandler(this.cancel_Click);
            // 
            // btn_register
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cancel);
            this.Controls.Add(this.btn_registerr);
            this.Controls.Add(this.textBox_pass2);
            this.Controls.Add(this.textBox_password);
            this.Controls.Add(this.textbox_username);
            this.Controls.Add(this.pass2);
            this.Controls.Add(this.password);
            this.Controls.Add(this.username);
            this.Name = "btn_register";
            this.Text = "register";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label username;
        private System.Windows.Forms.Label password;
        private System.Windows.Forms.Label pass2;
        private System.Windows.Forms.TextBox textbox_username;
        private System.Windows.Forms.TextBox textBox_password;
        private System.Windows.Forms.TextBox textBox_pass2;
        private System.Windows.Forms.Button btn_registerr;
        private System.Windows.Forms.Button cancel;
    }
}