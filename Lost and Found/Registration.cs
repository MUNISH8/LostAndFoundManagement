
using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Lost_and_Found
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void loginlabel5_Click(object sender, EventArgs e)
        {
            Login l1 = new Login();
            l1.Show();
            this.Hide();
        }

        private void Registerbutton_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(NAMEBox1.Text) ||
               string.IsNullOrWhiteSpace(EmailBox2.Text) ||
               string.IsNullOrWhiteSpace(PhonenumberBox3.Text) ||
               string.IsNullOrWhiteSpace(passwordBox4.Text) ||
               string.IsNullOrWhiteSpace(confirmpasswordBox5.Text))
            {
                MessageBox.Show("Please Fill All The Fields");
                return;
            }
            if (passwordBox4.Text != confirmpasswordBox5.Text)
            {
                MessageBox.Show("Passwors do not match");
                return;
            }
            string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";


            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand checkcmd = new SqlCommand("SELECT COUNT(*) FROM USERSLF WHERE Email=@Email OR Phone=@Phone", con);
                checkcmd.Parameters.AddWithValue("@Email", EmailBox2.Text);
                checkcmd.Parameters.AddWithValue("@Phone", PhonenumberBox3.Text);
                int count = (int)checkcmd.ExecuteScalar();
                if(count>0)
                {
                    MessageBox.Show("User Already Exists.");
                    return;
                }
                SqlCommand cmd = new SqlCommand("INSERT INTO UsersLF (Name,Email,Phone,Password) VALUES(@Name,@Email,@Phone,@Password)", con);
                cmd.Parameters.AddWithValue("@Name", NAMEBox1.Text);
                cmd.Parameters.AddWithValue("@Email", EmailBox2.Text);
                cmd.Parameters.AddWithValue("@Phone", PhonenumberBox3.Text);
                cmd.Parameters.AddWithValue("@Password", passwordBox4.Text);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Registration Successful");
            Login l2 = new Login();
            l2.Show();
            this.Hide();
        }
    }
}
       
    

        
    







