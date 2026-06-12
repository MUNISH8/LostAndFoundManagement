using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lost_and_Found
{
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
            this.Load += DashBoard_Load;
        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Admin")
            {
                AdminPanelbutton2.Visible = false;
            }
        }
        private void Dashboardbutton2_Click(object sender, EventArgs e)
        {
            DashBoard d1 = new DashBoard();
            d1.Show();
            this.Hide();
        }

        private void Logoutbutton1_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }
    }
}
