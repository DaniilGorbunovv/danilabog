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
    public partial class UserControl2 : UserControl
    {
       
        private order order1;
        private product product1;
    Model1 db = new Model1();
       






        public UserControl2(order item1 )
        {
           
            InitializeComponent();

            order1 = item1;
            label1.Text = "Код заказа: " + item1.code;
            label2.Text = "Статус: " + item1.status?.status1;
            label3.Text = "Пункт выдачи: " + $"{"г." + item1.postuppoint?.city},{"ул." + item1.postuppoint?.street},{"д." + item1.postuppoint?.building}";
            label4.Text = "Дата заказа: " + item1.creation_date;
            label5.Text = "Дата доставки: " + item1.delivery_date;
            if (item1.status_id == 2)
            {
                BackColor = Color.Green;
            }
            else  
            {
                BackColor = Color.Gray;
            }

            
            
               


            
        }
        

        private void UserControl2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            
        }
    }
}
