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
    public partial class Form4 : Form
    {
      Model1 db = new Model1();
        users users;
        public Form4(users u)
        {
            users = u;
            InitializeComponent();
            label1.Text = users.name ?? "";
            label2.Text = users.surname ?? "";

            foreach (var item3 in db.product)
            {
                UserControl1 pr = new UserControl1(item3);
                flowLayoutPanel1.Controls.Add(pr);
            }
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
