using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gorbunovgemo2
{
    public partial class Form6 : Form
    {
        Model1 db = new Model1();
        users users;
        public Form6(users u)
        {
            InitializeComponent();
            users = u;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Model1 db = new Model1();
            var name_tovar = comboBox1.Text.Trim();
            var articul = textBox1.Text.Trim();
            var price = decimal.Parse(numericUpDown3.Text);
            var sale = decimal.Parse(numericUpDown1.Text);
            var provider = Int32.Parse(comboBox2.Text);
            var manufacturer = Int32.Parse(comboBox3.Text);
            var categori = Int32.Parse(comboBox4.Text);
            var count = decimal.Parse(numericUpDown2.Text);
            var description = textBox2.Text.Trim();
            var photo = textBox3.Text.Trim();
            var unit = Int32.Parse(comboBox5.Text);
            db.product.Add(
                new product
                {

                    name_tovar = name_tovar,
                    article = articul,
                    provider_id = provider,
                    manufacturer_id = manufacturer,
                    category_id = categori,
                    price = price,
                    sale = sale,
                    count = count,
                    description = description,
                    photo = photo,
                    unit = unit,
                }
                );




            db.SaveChanges();
            MessageBox.Show("Товар добавлен");


        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gorbunovdemoDataSet.unit". При необходимости она может быть перемещена или удалена.
            this.unitTableAdapter.Fill(this.gorbunovdemoDataSet.unit);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gorbunovdemoDataSet.categori". При необходимости она может быть перемещена или удалена.
            this.categoriTableAdapter.Fill(this.gorbunovdemoDataSet.categori);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gorbunovdemoDataSet.manufacturer". При необходимости она может быть перемещена или удалена.
            this.manufacturerTableAdapter.Fill(this.gorbunovdemoDataSet.manufacturer);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gorbunovdemoDataSet.provider". При необходимости она может быть перемещена или удалена.
            this.providerTableAdapter.Fill(this.gorbunovdemoDataSet.provider);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gorbunovdemoDataSet.product". При необходимости она может быть перемещена или удалена.
            this.productTableAdapter.Fill(this.gorbunovdemoDataSet.product);

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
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
