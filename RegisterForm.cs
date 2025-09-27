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
    public partial class RegisterForm : Form
    {
        bool logincheckstatus;
        bool datacheckstatus;

        public RegisterForm()
        {
            InitializeComponent();
            this.CenterToScreen();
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

        private void LoginCheck()
        {
            string query = "SELECT * FROM Users WHERE Login = @Login";
            DataTable result = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@Login", LoginTBox.Text));

            if (result.Rows.Count > 0)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!");
                logincheckstatus = false;
            }
            else
            {
                logincheckstatus = true;
            }
        }

        private void DataCheck()
        {
            if (PasswordTBox.Text == "" || LoginTBox.Text == "")
            {
                MessageBox.Show("Сначала заполните все поля!");
                datacheckstatus = false;
                return;
            }
            else if (PasswordTBox.Text.Length < 5)
            {
                MessageBox.Show("Длина пароля должна достигать 5 символов!");
                datacheckstatus = false;
                return;
            }
            else if (RepeatPasswordTBox.Text != PasswordTBox.Text)
            {
                MessageBox.Show("Пароли не совпадают!");
                datacheckstatus = false;
                return;
            }
            else
            {
                datacheckstatus = true;
            }
        }

        public void Register()
        {
            string hashedpassword = ComputeMd5Hash(PasswordTBox.Text);

            string query = "INSERT INTO Users (Login, Password, Role) VALUES (@Login, @Password, @Role)";
            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query,
                new SQLiteParameter("@Login", LoginTBox.Text),
                new SQLiteParameter("@Password", hashedpassword),
                new SQLiteParameter("@Role", "User"));

            if (rowsAffected > 0)
            {
                MessageBox.Show("Регистрация прошла успешно, теперь вы можете войти!");
                AuthForm authForm = new AuthForm();
                authForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Ошибка добавления пользователя.");
            }
        }

        private void AuthButton_Click(object sender, EventArgs e)
        {
            AuthForm authForm = new AuthForm();
            authForm.Show();
            this.Hide();
        }

        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            DataCheck();
            if (datacheckstatus == false)
            {
                return;
            }
            LoginCheck();
            if (logincheckstatus == false)
            {
                return;
            }
            Register();
        }
    }
}
