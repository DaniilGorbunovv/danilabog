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
    public partial class UserControl1 : UserControl
    {
        public UserControl1(product item)
        {

            InitializeComponent();
            string pic;
            if (!string.IsNullOrEmpty(item.photo))
            {
                pic = item.photo;
            }
            else
            {
                pic = "picture.png";
            }   
            
            string filePath = $"C:\\Users\\gorbu\\source\\repos\\gorbunovgemo2\\Resources\\{pic}";
        
            if (System.IO.File.Exists(filePath))
            {
                pictureBox1.Image = Image.FromFile(filePath);
            }
            else
            {
                Console.WriteLine($"Файл не найден: {filePath}");
            }
      
            label1.Text = "Наименование:  " + item.name_tovar; 
            label2.Text = "Описание:  " + item.description;
            label3.Text = "Поставщик:  " + item.provider_id;
            label4.Text = "Цена:  " + Convert.ToString(((float)item.price)) + ".p";
            label5.Text = "Количество:  " + Convert.ToString(((float)item.count)); 
            label6.Text = "Скидка:  " + Convert.ToString(((float)item.sale)) + "%";
            if(item.count == 0)
            {
                BackColor = Color.Gray;
            }
            else {
                BackColor = Color.Chartreuse;

            }
            if (item.sale >= 15 && item.count > 0)
            {
                BackColor = Color.SeaGreen;
            }
            
        }
        
        

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
