using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace gorbunovgemo2
{
    public partial class Form7 : Form
    {
        Model1 db = new Model1();
        users users;
        public Form7(users u )
        {
            InitializeComponent();
            users = u;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Model1 db = new Model1();
            DateTime creation_date = dateTimePicker1.Value;
            DateTime delivery_date = dateTimePicker2.Value;
            var pickuppoint_id = Int32.Parse(comboBox1.Text);
            var user_id = Int32.Parse(comboBox2.Text);
            var code = textBox1.Text;
            var status_id = Int32.Parse(comboBox3.Text);
            db.order.Add(
                new order
                {
                    creation_date = creation_date,
                    delivery_date = delivery_date,
                    pickuppoint_id = pickuppoint_id,
                    user_id = user_id,
                    code = code,
                    status_id = status_id
                }
                );

            db.SaveChanges();
            MessageBox.Show("Заказ добавлен");
             
           



        }
       

        private void Form7_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gorbunovdemoDataSet.order". При необходимости она может быть перемещена или удалена.
            this.orderTableAdapter.Fill(this.gorbunovdemoDataSet.order);

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вы вошли на страницу  администратора", "Информация");
            Form2 f = new Form2(users); // Создаём экземпляр второй формы
            f.Show();            // Открываем вторую форму
            this.Hide();
        }
    }
}
