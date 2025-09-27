using System;
using System.Windows.Forms;

namespace Citimatic
{
    public partial class IntroForm : Form
    {
        public IntroForm()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void SwitchFormAction(object sender, EventArgs e)
        {
            EndAnimationTimer.Stop();
            AuthForm authForm = new AuthForm();
            authForm.Show();
            this.Hide();
        }
    }
}
