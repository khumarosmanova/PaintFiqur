using System.Drawing.Imaging;

namespace paint
{
    public partial class Form1 : Form
    {
        Bitmap bmp;
        Graphics g;
        Point p;             
        Point current;        
        bool drawing = false;

        Pen pen = new Pen(Color.Black, 3);
        Pen eraserPen = new Pen(Color.White, 20);

        public Form1()
        {
            InitializeComponent();
            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            pictureBox1.Image = bmp;

            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

       
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0: pen.Color = Color.Black; break;
                case 1: pen.Color = Color.Red; break;
                case 2: pen.Color = Color.Green; break;
                case 3: pen.Color = Color.Blue; break;
            }
        }

        
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            pen.Width = trackBar1.Value;
            label1.Text = "Bold: " + trackBar1.Value.ToString();
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            p = e.Location;
            current = e.Location;
            drawing = true;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!drawing) return;

            string tool = comboBox2.Text;
            if (tool == "Qələm")
            {
                g.DrawLine(pen, p, e.Location);
                p = e.Location;
            }
            else if (tool == "Pozan")
            {
                g.DrawLine(eraserPen, p, e.Location);
                p = e.Location;
            }
            else
            {
                current = e.Location;   
            }
            pictureBox1.Refresh();
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (!drawing) return;
            drawing = false;
            DrawShape(g, p, e.Location);   
            pictureBox1.Refresh();
        }

        
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (drawing)
                DrawShape(e.Graphics, p, current);
        }

        void DrawShape(Graphics gr, Point a, Point b)
        {
            Rectangle r = new Rectangle(
                Math.Min(a.X, b.X), Math.Min(a.Y, b.Y),
                Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y));

            switch (comboBox2.Text)
            {
                case "Xətt":
                    gr.DrawLine(pen, a, b);
                    break;
                case "Düzbucaqlı":
                    gr.DrawRectangle(pen, r);
                    break;
                case "Ellips":
                    gr.DrawEllipse(pen, r);
                    break;
                case "Üçbucaq":
                    Point[] tri =
                    {
                        new Point(r.X + r.Width / 2, r.Top),
                        new Point(r.Right, r.Bottom),
                        new Point(r.Left, r.Bottom)
                    };
                    gr.DrawPolygon(pen, tri);
                    break;
            }
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sv = new SaveFileDialog();
            sv.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
            if (sv.ShowDialog() == DialogResult.OK)
            {
                ImageFormat format = ImageFormat.Png;
                if (sv.FilterIndex == 2)
                {
                    format = ImageFormat.Jpeg;
                }
                bmp.Save(sv.FileName, format);
                MessageBox.Show("Image saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
