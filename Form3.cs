using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gorbunovgemo2
{
    public partial class Form3 : Form
    {
        Model1 db = new Model1();
        users users;
        public Form3(users u)
        {
            users = u;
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
                UserControl2 pr = new UserControl2(item1);
                flowLayoutPanel2.Controls.Add(pr);
            }
        }

        private void Form3_Load(object sender, EventArgs e)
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

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
