using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace Citimatic
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void DeleteUser()
        {
            string query = "DELETE FROM Users WHERE Login = @Login";
            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, new SQLiteParameter("@Login", LoginTBox.Text));

            if (rowsAffected > 0)
            {
                MessageBox.Show("Пользователь удален из базы данных.");
            }
            else
            {
                MessageBox.Show("Пользователь не найден.");
            }
        }

        private void ConfirmChanges()
        {
            string query = "UPDATE Users SET Role = @Role WHERE Login = @Login";
            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query,
                new SQLiteParameter("@Login", LoginTBox.Text),
                new SQLiteParameter("@Role", RoleCBox.SelectedItem.ToString()));

            if (rowsAffected > 0)
            {
                MessageBox.Show("Роль пользователя успешно обновлена!");
            }
            else
            {
                MessageBox.Show("Ошибка обновления роли пользователя.");
            }
        }

        private void LeaveButton_Click(object sender, EventArgs e)
        {
            MenuForm menuForm = new MenuForm();
            menuForm.Show();
            this.Hide();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы точно хотите удалить пользователя?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DeleteUser();
            }
        }

        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            ConfirmChanges();
        }
    }
}
