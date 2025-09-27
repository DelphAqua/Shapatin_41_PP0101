using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Citimatic
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
            this.CenterToScreen();
            CheckUserStatus();
        }

        private void CheckUserStatus()
        {
            switch (GlobalData.UserRole)
            {
                case "Admin":
                    break;

                case "User":
                    UsersButton.Enabled = false;
                    UsersButton.BackgroundImage = Properties.Resources.AdminButtonDisabled;
                    ReportsButton.Enabled = false;
                    ReportsButton.BackgroundImage = Properties.Resources.ReportsButtonDisabled;
                    break;

                case "Chief":
                    UsersButton.Enabled = false;
                    UsersButton.BackgroundImage = Properties.Resources.AdminButtonDisabled;
                    break;
            }
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void UsersButton_Click(object sender, EventArgs e)
        {
            AdminForm adminForm = new AdminForm();
            adminForm.Show();
            this.Hide();
        }

        private void GraphicButton_Click(object sender, EventArgs e)
        {
            GraphicForm graphicForm = new GraphicForm();
            graphicForm.Show();
            this.Hide();
        }

        private void ReportsButton_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.Show();
            this.Hide();
        }
    }
}
