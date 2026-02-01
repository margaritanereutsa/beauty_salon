using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;




namespace beauty_salon
{
    public partial class Form1 : Form
    {
        // создание списка
        List<appointments> appointmentss = new List<appointments>();
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
                if (Properties.Settings.Default.role == 0)
                {
                    button1.Visible = true;
                    button1.Enabled = true;
                }
                LoadDB(); // загрузка данных из бд
                Print();  // отображение данных из бд
        }

        void LoadDB()
        {
            appointmentss.Clear(); // Очищаем список перед новой загрузкой

            // Создаём объект подключения к SQL Server
            SqlConnection conn = new SqlConnection();
            // Используем строку подключения из настроек проекта
            conn.ConnectionString = Properties.Settings.Default.beauty_salonConnectionString;
            conn.Open(); // Открываем соединение

            // Создаём команду SQL-запроса
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT 
                        p.appointment_id,
                        p.client_id,
                        pt.first_name,
                        pt.phone,
                        p.master_id,
                        p.service_id,
                        p.appointment_date,
                        p.start_time,
                        p.end_time,
                        p.status,
                        p.total_price,
                        p.prepayment,
                        p.notes
                        FROM appointments p
                        JOIN clients pt ON p.client_id = pt.""client_id"""; // соединение таблиц

            SqlDataReader reader = cmd.ExecuteReader(); // выполнение запроса и читка результата

            while (reader.Read()) 
            {
                appointments p = new appointments(); // создание новой услуги

                // Присваиваем значения из БД полям объекта
                p.appointment_id = Convert.ToInt32(reader["appointment_id"]);
                p.client_id = Convert.ToInt32(reader["client_id"]);
                p.master_id = Convert.ToInt32(reader["master_id"]);
                p.service_id = Convert.ToInt32(reader["service_id"]);
                p.appointment_date = Convert.ToDateTime(reader["appointment_date"]).Date;
                p.start_time = TimeSpan.Parse(reader["start_time"].ToString());
                p.end_time = TimeSpan.Parse(reader["end_time"].ToString());
                p.status = (reader["status"]).ToString();
                p.total_price = Convert.ToInt32(reader["total_price"]);
                p.prepayment = Convert.ToInt32(reader["prepayment"]);
                p.notes = (reader["notes"]).ToString();
                p.first_name = reader["first_name"].ToString();
                p.phone = reader["phone"].ToString();
                appointmentss.Add(p); // добавление в список
            }

            reader.Close(); // Закрываем чтение данных
            conn.Close();   // Закрываем соединение
        }
        // Метод для отрисовки интерфейса 
        void Print()
        {
            flowLayoutPanel1.Controls.Clear(); // Удаляем старые панели
            autorization a = new autorization();
            
            foreach (appointments p in appointmentss) // Проходим по каждой услуге
            {

                Panel panel = new Panel
                {
                    Size = new Size(600, 110), // Размер панели
                    BorderStyle = BorderStyle.FixedSingle, // Обводка
                    Padding = new Padding(10), // Внутренний отступ
                    Margin = new Padding(10) // Внешний отступ

                };

                // инфа о клиенте
                Label clientinfo = new Label
                {
                    Text = $"Клиент: {p.first_name} | {p.phone}",
                    Font = new Font("Arial", 12, FontStyle.Bold),
                    Dock = DockStyle.Top // Прикреплён к верхней части панели
                };

                // дата услуги
                Label date = new Label
                {
                    Text = $"Дата процедуры: {p.appointment_date}",
                    Font = new Font("Arial", 10),
                    Dock = DockStyle.Top
                };

                // время начала услуги
                Label starttime = new Label
                {
                    Text = $"Начало процедуры: {p.start_time}",
                    Font = new Font("Arial", 10),
                    Dock = DockStyle.Top
                };

                // время конца услуги
                Label endtime = new Label
                {
                    Text = $"Конец процедуры: {p.end_time}",
                    Font = new Font("Arial", 10),
                    Dock = DockStyle.Top
                };

                // Полная цена
                Label price = new Label
                {
                    Text = $"Стоимость (руб): {p.total_price}",
                    Font = new Font("Arial", 10),
                    Width = 190,
                    Location = new Point(panel.Width - 300, 10) // Смещение вправо
                };

                // Кнопка редактирования
                System.Windows.Forms.Button button_edit = new System.Windows.Forms.Button
                {
                    Text = "Р", 
                    Location = new Point(panel.Width - 140, panel.Height - 40),
                    Height = 30,
                    Width = 30
                };

                // Кнопка доп информации о услуге
                System.Windows.Forms.Button button_dopinfo = new System.Windows.Forms.Button
                {
                    Text = "Info", // 
                    Location = new Point(panel.Width - 90, panel.Height - 40),
                    Height = 30,
                    Width = 70
                };

                // Обработчик события нажатия на кнопку редактирования
                button_edit.Click += (sender, e) => EditAPP(p);

                // Обработчик события нажатия на кнопку редактирования
                button_dopinfo.Click += (sender, e) => DopInfa(p);

                // разделение ролей и добавление элементов на панель
                if (Properties.Settings.Default.role == 0)
                {
                    panel.Controls.Add(button_dopinfo);
                    panel.Controls.Add(button_edit);
                    panel.Controls.Add(price);
                    panel.Controls.Add(endtime);
                    panel.Controls.Add(starttime);
                    panel.Controls.Add(date);
                    panel.Controls.Add(clientinfo);
                }
                else 
                {
                    panel.Controls.Add(price);
                    panel.Controls.Add(endtime);
                    panel.Controls.Add(starttime);
                    panel.Controls.Add(date);
                    panel.Controls.Add(clientinfo);
                }




                // Добавляем панель на форму
                flowLayoutPanel1.Controls.Add(panel);
            }
        }

        private void DopInfa(appointments p)
        {
            FormInfo f = new FormInfo();

            // Фильтруем BindingSource, чтобы показать нужную информацию о записи на форме доп инфы
            f.clientsBindingSource.Filter = $"client_id = {p.client_id}";

            f.ShowDialog(); 


        }

        private void EditAPP(appointments p)
        {
            FormEd f = new FormEd(); 

        
            

            f.ShowDialog(); 

    
            LoadDB();
            Print();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddProd f = new AddProd(); // Открываем форму добавления
            if (f.ShowDialog() == DialogResult.OK) // Если пользователь нажал "ОК"
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = Properties.Settings.Default.beauty_salonConnectionString;
                conn.Open();

                SqlCommand cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO services 
                    (service_id, service_name, description, duration_minutes, price, category)
                    VALUES 
                    (@service_id, @service_name, @description, @duration_minutes, @price, @category)";

                cmd.Parameters.Add("@service_id", SqlDbType.Int).Value = Convert.ToInt32(f.textBox2.Text);
                cmd.Parameters.Add("@service_name", SqlDbType.VarChar).Value = f.textBox3.Text;
                cmd.Parameters.Add("@description", SqlDbType.Text).Value = f.textBox4.Text;
                cmd.Parameters.Add("@duration_minutes", SqlDbType.Int).Value = Convert.ToInt32(f.textBox1.Text);
                cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = Convert.ToDecimal(f.textBox5.Text);
                cmd.Parameters.Add("@category", SqlDbType.VarChar).Value = f.textBox6.Text;
                cmd.ExecuteNonQuery(); 

               
                LoadDB();
                Print();
            }
        }
    }
}
