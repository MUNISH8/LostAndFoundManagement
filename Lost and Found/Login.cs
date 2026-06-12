using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lost_and_Found
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Singuplabel3_Click(object sender, EventArgs e)
        {
            Registration r1 = new Registration();
            r1.Show();
            this.Hide();
        }

        private void Loginbutton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EmailBox2.Text) || string.IsNullOrWhiteSpace(passwordBox4.Text))
            {
                MessageBox.Show("Please Enter Both Email and Password");
            }
            SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT Role FROM UsersLF WHERE Email=@Email AND Password=@Password", con);
            cmd.Parameters.AddWithValue("@Email", EmailBox2.Text);
            cmd.Parameters.AddWithValue("@Password", passwordBox4.Text);
            object result = cmd.ExecuteScalar();
            if(result!=null)
            {
                Session.Role = result.ToString();
                MessageBox.Show("Login Successful");
                this.Hide();
                DashBoard dB1 = new DashBoard();
                dB1.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Email Or Password.");
            }
            con.Close();
        }

    }
}
