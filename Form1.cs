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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim().Equals("") || textBox2.Text.Trim().Equals(""))
            {
                MessageBox.Show("Введите логин или пароль");
                return;
            }
            try
            {
                Model1 db = new Model1();
                users u = db.users.FirstOrDefault(x => x.login == textBox1.Text && x.password == textBox2.Text);
                if (u != null)
                {
                    switch (u.role_id)
                    {
                        case 1:
                            {
                                MessageBox.Show("Вы вошли как администратор", "Информация");
                                Form2 f;
                                f = new Form2(u);
                                f.Show();
                                this.Hide();
                                break;
                            }
                        case 2:
                            {
                                MessageBox.Show("Вы вошли как менеджер", "Информация");
                                Form3 f;
                                f = new Form3(u);
                                f.Show();
                                this.Hide();
                                break;
                            }
                        case 3:
                            {
                                MessageBox.Show("Вы вошли как авторизованный клиент", "Информация");
                                Form4 f;
                                f = new Form4(u);
                                f.Show();
                                this.Hide();
                                break;
                            }
                    }
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                }
            }
            catch (Exception err)
            {
                MessageBox.Show("Ошибка + \n" + err.Message);
                return;
            }

        
            
            }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вы вошли как гость", "Информация");
            Form5 f;
            f = new Form5();
            f.Show();
            this.Hide();
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    } 
    
}
