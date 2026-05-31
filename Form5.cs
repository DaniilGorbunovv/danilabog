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
    public partial class Form5 : Form
    {
        Model1 db = new Model1();
        public Form5()
        {
            InitializeComponent();
            foreach (var item in db.product)
            {
                UserControl1 pr = new UserControl1(item);
                flowLayoutPanel1.Controls.Add(pr);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вы перешли на страницу авторизации", "Информация");
            Form1 f;
            f = new Form1();
            f.Show();
            this.Hide();

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }
    }
}
