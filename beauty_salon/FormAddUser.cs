using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace beauty_salon
{
    public partial class FormAddUser : Form
    {
        public FormAddUser()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int role;
            // добавили запись в таблицу авторизации 
            if (textBox3.Text == "Пользователь")
            {
                role = 1;
                SqlConnection conn = new SqlConnection(Properties.Settings.Default.beauty_salonConnectionString);
                conn.Open();
                SqlCommand com = conn.CreateCommand();
                com.CommandText = @"INSERT INTO autorization (login, password, role) VALUES (@login, @password, @role)";
                com.Parameters.Add("@login", SqlDbType.NVarChar).Value = textBox1.Text.ToString();
                com.Parameters.Add("@password", SqlDbType.NVarChar).Value = textBox2.Text.ToString();
                com.Parameters.Add("@role", SqlDbType.Int).Value = role;
                com.ExecuteNonQuery();
            }
            if (textBox3.Text == "Сотрудник")
            { 
                role = 0;
                SqlConnection conn = new SqlConnection(Properties.Settings.Default.beauty_salonConnectionString);
                conn.Open();
                SqlCommand com = conn.CreateCommand();
                com.CommandText = @"INSERT INTO autorization (login, password, role) VALUES (@login, @password, @role)";
                com.Parameters.Add("@login", SqlDbType.NVarChar).Value = textBox1.Text.ToString();
                com.Parameters.Add("@password", SqlDbType.NVarChar).Value = textBox2.Text.ToString();
                com.Parameters.Add("@role", SqlDbType.Int).Value = role;
                com.ExecuteNonQuery();

            }
            
                

        }

        private void FormAddUser_Load(object sender, EventArgs e)
        {

        }
    }
}
