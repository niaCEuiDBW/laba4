using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Drawing; 
namespace laba4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            dataGridView1.Rows.Clear();
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);

          
            double xStart, xEnd, dx, a;

           
            try
            {
                
                var style = System.Globalization.NumberStyles.Any;
                var culture = System.Globalization.CultureInfo.InvariantCulture;

                xStart = double.Parse(textBox1.Text.Replace(',', '.'), style, culture);
                xEnd = double.Parse(textBox2.Text.Replace(',', '.'), style, culture);
                dx = double.Parse(textBox3.Text.Replace(',', '.'), style, culture);
                a = double.Parse(textBox4.Text.Replace(',', '.'), style, culture);
            }
            catch
            {
                MessageBox.Show("Ошибка! Проверьте, что все поля заполнены числами.", "Ошибка ввода");
                return;
            }

           
            int w = pictureBox1.Width;
            int h = pictureBox1.Height;
            int centerX = w / 2;
            int centerY = h / 2;
            double scale = 30;

            Pen penAxes = new Pen(Color.Black, 1);
            Pen penGraph = new Pen(Color.Red, 2);

            
            if (checkBox2.Checked)
            {
                g.DrawLine(penAxes, 0, centerY, w, centerY); 
                g.DrawLine(penAxes, centerX, 0, centerX, h);
            }

           
            double x = xStart;
            float prevSX = 0, prevSY = 0; 
            bool firstPoint = true;

            while (x <= xEnd + 0.00001)
            {
                double y;

              
                if (x <= 0)
                {
                    y = x * Math.Sin(x + 4);
                }
                else if (x > 0 && x <= a)
                {
                    y = Math.Log(4 * x * x + 1);
                }
                else
                {
                    y = Math.Log(Math.Pow(5 + x * x, 1.0 / 5.0));
                }

             
                if (checkBox1.Checked)
                {
                    dataGridView1.Rows.Add(Math.Round(x, 2), Math.Round(y, 4));
                }

              
                if (checkBox2.Checked)
                {
                   
                    float sx = (float)(centerX + x * scale);
                    float sy = (float)(centerY - y * scale);

                    if (!firstPoint)
                    {
                        
                        g.DrawLine(penGraph, prevSX, prevSY, sx, sy);
                    }

                    prevSX = sx;
                    prevSY = sy;
                    firstPoint = false;
                }

                x += dx; 
            }
        }



     
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
         
            dataGridView1.Visible = checkBox1.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Visible = checkBox2.Checked;
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
