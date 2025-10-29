using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace login_user
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void loginn_Click(object sender, EventArgs e)
        {
            string username = textbox_username.Text;
            string password = textbox_password.Text;
            string email = textbox_email.Text;

            if (!string.IsNullOrEmpty(username) &&
                !string.IsNullOrEmpty(password) &&
                !string.IsNullOrEmpty(email))
            {
                
                MessageBox.Show("ورود با موفقیت ثبت شد");
                this.Close();
            }

            else
            {
                MessageBox.Show("یکی از مقادیر خواسته شده تکمیل نشده است");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
