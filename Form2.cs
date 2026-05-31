using gorbunovgemo2.gorbunovdemoDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gorbunovgemo2
{
    public partial class Form2 : Form
    {

        Model1 db = new Model1 ();
        users users;
        public Form2(users u)
        {                                                                                                                                                                                                                                           
            users =  u;
            InitializeComponent();
            
            label4.Text = users.name ?? "";
            label5.Text = users.surname ?? "";
            
           
            foreach (var item in db.product)
            {
                UserControl1 pr = new UserControl1(item);
                flowLayoutPanel1.Controls.Add(pr);
            }
            foreach (var item1 in db.order)
            {
                UserControl2 pr1 = new UserControl2(item1);
                flowLayoutPanel2.Controls.Add(pr1);

            }
          




        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gorbunovdemoDataSet.product". При необходимости она может быть перемещена или удалена.
            this.productTableAdapter.Fill(this.gorbunovdemoDataSet.product);

        }

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вы перешли на страницу авторизации", "Информация");
            Form1 f;
            f = new Form1();
            f.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Добавление товара", "Информация");
            Form6 f;
            f = new Form6(users);
            f.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e) // поиск
        {
            using (Model1 db = new Model1())
            {

                var products = db.product.Where(prod => prod.name_tovar.Contains(textBox1.Text)).ToList();

                if (products.Count > 0)
                {
                    // Очищаем панель
                    flowLayoutPanel1.Controls.Clear();

                    // Отображаем все найденные товары
                    foreach (var productobj in products)
                    {
                        UserControl1 pr = new UserControl1(productobj);
                        flowLayoutPanel1.Controls.Add(pr);
                    }

                    MessageBox.Show($"Найдено товаров: {products.Count}");
                }
                else
                {
                    MessageBox.Show("Товары не найдены");
                }


               
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

         

                


            }

        private void button5_Click(object sender, EventArgs e)
        {
           
        }

        private void bindingNavigator1_RefreshItems(object sender, EventArgs e)
        {
            this.Validate();
            this.productBindingSource.EndEdit();
            this.productTableAdapter.Update(this.gorbunovdemoDataSet);
        }

        private void label4_Click(object sender, EventArgs e)
        {
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Добавление заказа", "Информация");
            Form7 f;
            f = new Form7(users);
            f.Show();
            this.Hide();
        }
    }
    }

