using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lab23
{
    public partial class lab23 : Form
    {
        private float r = 40; // значення за замовчуванням
        private float h = 20; // значення за замовчуванням

        public lab23()
        {
            InitializeComponent();
        }

        private void lab23_Load(object sender, EventArgs e)
        {
            txtR.Text = r.ToString();
            txtH.Text = h.ToString();
        }

        private void btnresult_Click(object sender, EventArgs e)
        {
            if (float.TryParse(txtR.Text, out float valR))
                r = valR;
            if (float.TryParse(txtH.Text, out float valH))
                h = valH;

            this.Invalidate(); // перемалювати
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            int centerX = this.Width / 2;
            int centerY = this.Height / 2;

            // Система координат
            Pen axisPen = new Pen(Color.Black, 2);
            g.DrawLine(axisPen, 50, centerY, this.Width - 50, centerY); // R-вісь
            g.DrawLine(axisPen, centerX, 50, centerX, this.Height - 50); // H-вісь

            // Написи осей
            Font font = new Font("Arial", 10);
            g.DrawString("R", font, Brushes.Black, this.Width - 60, centerY + 5);
            g.DrawString("H", font, Brushes.Black, centerX + 5, 60);

            // Позначки на осях
            int stepPixels = 50; // кожні 50 пікселів
            float stepValue = stepPixels / 6f; // відповідне значення при scale=6

            for (int i = -8; i <= 8; i++)
            {
                // R-вісь
                int posX = centerX + i * stepPixels;
                float valueX = i * stepValue;
                g.DrawString(valueX.ToString("0"), font, Brushes.Gray, posX, centerY + 5);

                // H-вісь
                int posY = centerY - i * stepPixels;
                float valueY = i * stepValue;
                g.DrawString(valueY.ToString("0"), font, Brushes.Gray, centerX + 5, posY);
            }

            // Масштаб
            float scale = 6f;

            // Область визначення t
            float tMin = 0;
            float tMax = 8 * (float)Math.PI;
            float step = 0.05f;

            // Малювання кривої
            List<PointF> points = new List<PointF>();
            for (float t = tMin; t <= tMax; t += step)
            {
                float x = r * t - h * (float)Math.Sin(t);
                float y = r - h * (float)Math.Cos(t);

                points.Add(new PointF(centerX + x / scale, centerY - y / scale));
            }

            if (points.Count > 1)
            {
                Pen curvePen = new Pen(Color.Blue, 2);
                g.DrawLines(curvePen, points.ToArray());
            }
        }
    }
}
