using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace beauty_salon
{
    public partial class FormEd : Form
    {
        public FormEd()
        {
            InitializeComponent();
        }

        private void FormEd_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "beauty_salonDataSet.appointments". При необходимости она может быть перемещена или удалена.
            this.appointmentsTableAdapter.Fill(this.beauty_salonDataSet.appointments);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "beauty_salonDataSet.clients". При необходимости она может быть перемещена или удалена.
            this.clientsTableAdapter.Fill(this.beauty_salonDataSet.clients);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Validate(); // Проверка правильности заполнения всех элементов ввода
            appointmentsBindingSource.EndEdit(); // Завершение редактирования текущей записи
            appointmentsTableAdapter.Update(beauty_salonDataSet); // Обновление базы данных на основе внесённых изменений
        }
    }
}
