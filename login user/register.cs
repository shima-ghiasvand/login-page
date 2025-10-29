using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace login_user
{
    public partial class btn_register : Form
    {
        
        public btn_register()
        {
            InitializeComponent();
        }
        
        private void btn_registerr_Click(object sender, EventArgs e)
        {
            string username = textbox_username.Text.Trim();
            string password = textBox_password.Text.Trim().Normalize();
            string pass2 = textBox_pass2.Text.Trim();

            string pattern = @"^(?=.*\d)(?=.*[A-Za-z])[A-Za-z\d]{8,}$";
            bool haspersian = Regex.IsMatch(password, @"[\u0600-\u06FF\uFB8A\u067E\u0686\u06AF\u06CC]");
            if(haspersian)
            {
                MessageBox.Show("خطا","حروف فارسی نباید وارد کنی",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            else if(!Regex.IsMatch(password,pattern))
            {
                MessageBox.Show("خطا","رمزعبور باید حداقل 8 کاراکتر و شامل یک عدد باشد",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            else
            {
                MessageBox.Show("اطلاعات با موفقیت ثبت شد");
            }
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("نام کاربری وارد نشده است");
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("مقدار پسورد وارد نشده است");
                
            }
            if (password != pass2)
            {
                MessageBox.Show("تکرار رمز عبور اشتباه است");
            }
        }

        private void cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
