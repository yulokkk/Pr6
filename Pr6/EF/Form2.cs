using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pr6.EF;

namespace Pr6.EF
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ModelEF model = new ModelEF();
            if(model.UsersHash.ToList().Any(x =>
            x.Login == textBox1.Text && 
            x.Password == SHA256Builder.ConvertToHash(textBox2.Text)))
            {
                MessageBox.Show("пользователь найде!");
                return;
            }
            MessageBox.Show("Пользователь не найден!");
        }
    }
}
