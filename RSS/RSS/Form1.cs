using Microsoft.Data.SqlClient;
using RSS.DatabaseHelper;
using System.Data;

namespace RSS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            string email = textBox1.Text;
            string password = textBox2.Text;
            var reulst = DbHelper.ExecuteSQLQuery($"Select * from [User] where Email='{email}' and Password='{password}'");
            if (reulst.Rows.Count > 0)
            {
                Hide();
                Form2 form = new Form2();
                // Show or activate the second form
                form.Show();
            }
            else
            {
                MessageBox.Show("Wrong Username and Email", "Warning");
            }

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}