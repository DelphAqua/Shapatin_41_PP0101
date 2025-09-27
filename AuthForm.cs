using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Citimatic
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
            this.CenterToScreen();
            DatabaseHelper.InitializeDatabase();
        }

        private string ComputeMd5Hash(string rawData)
        {
            using (MD5 md5Hash = MD5.Create())
            {
                byte[] bytes = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void GetUserInfo()
        {
            string query = "SELECT * FROM Users WHERE Login = @Login";
            DataTable result = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@Login", LoginTBox.Text));

            if (result.Rows.Count > 0)
            {
                DataRow row = result.Rows[0];
                GlobalData.UserLogin = row["Login"].ToString();
                GlobalData.UserRole = row["Role"].ToString();
            }
            else
            {
                MessageBox.Show("Ошибка чтения таблицы.");
            }
        }

        private void Authorization()
        {
            string hashedpassword = ComputeMd5Hash(PasswordTBox.Text);

            string query = "SELECT * FROM Users WHERE Login = @Login AND Password = @Password";
            DataTable result = DatabaseHelper.ExecuteQuery(query, 
                new SQLiteParameter("@Login", LoginTBox.Text),
                new SQLiteParameter("@Password", hashedpassword));

            if (result.Rows.Count > 0)
            {
                GetUserInfo();
                MenuForm menuForm = new MenuForm();
                menuForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Данные для входа неверны!");
            }
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            if (PasswordTBox.Text != "" || LoginTBox.Text != "")
            {
                Authorization();
            }
            else
            {
                MessageBox.Show("Сначала заполните все поля!");
            }
        }
    }
}
