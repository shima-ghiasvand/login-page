using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace login_user
{
    public partial class ForgotPassword : Form
    {
        public ForgotPassword()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string user = textBox_user.Text;
            string newpassword = textBox_newpass.Text;
            string newpass2 = textBox_newpass2.Text;

            string pattern = @"^(?=.*\d)(?=.*[A-Za-z])[A-Za-z\d]{8,}$";
            bool haspersian2 = Regex.IsMatch(newpassword, @"[\u0600-\u06FF\uFB8A\u067E\u0686\u06AF\u06CC]");
            if (haspersian2)
            {
                MessageBox.Show("حروف فارسی نباید وارد کنی", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (!Regex.IsMatch(newpassword, pattern))
            {
                MessageBox.Show("خطا", "رمزعبور باید حداقل 8 کاراکتر و شامل یک عدد باشد", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(user) && string.IsNullOrEmpty(newpassword) &&string.IsNullOrEmpty(newpass2))
            {
                MessageBox.Show("لطفا همه ی فیلدها پر بشن");
                return;
            }
            if(newpassword != newpass2)
            {
                MessageBox.Show("تکرار رمز عبور صحیح نیست");
                return;
            }
            else
            {
                MessageBox.Show("رمز جدید ثبت شد");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
