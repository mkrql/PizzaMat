using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace PizzaMat
{
	public partial class Form1 : Form
	{
		private void NastavZaobleni(Control control, int radius)
		{
			var path = new GraphicsPath();
			int d = radius * 2;
			Rectangle rect = control.ClientRectangle;

			path.AddArc(rect.X, rect.Y, d, d, 180, 90);
			path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
			path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
			path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);

			path.CloseFigure();
			control.Region = new Region(path);
		}

		private int countDown = 0;
		private int countUp = 20;


		public Form1()
		{
			InitializeComponent();
			button1.FlatStyle = FlatStyle.Flat;
			button1.FlatAppearance.BorderSize = 0;
			NastavZaobleni(button1, 7);
			NastavZaobleni(button2, 7);
			NastavZaobleni(button3, 7);
			NastavZaobleni(label7, 7);
			button1.FlatStyle = FlatStyle.Flat;
			button1.FlatAppearance.BorderSize = 0;
			button2.FlatAppearance.BorderSize = 0;
			button2.FlatStyle = FlatStyle.Flat;
			button3.FlatAppearance.BorderSize = 0;
			button3.FlatStyle = FlatStyle.Flat;
			label7.FlatStyle = FlatStyle.Flat;


			AktualizujCas();

			timer1.Interval = 1000;
			timer1.Enabled = true;

			
		}

		private void pictureBoxUI_Click(object sender, EventArgs e)
		{

		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{

		}

		private void button1_Click(object sender, EventArgs e)
		{
			
		}

		private void pictureBox1_Click(object sender, EventArgs e)
		{

		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			AktualizujCas();
		}

		private void AktualizujCas()
		{
			label1.Text = DateTime.Now.ToString("HH:mm");
		}

		private void button11_Click(object sender, EventArgs e)
		{

		}

		private void button13_Click(object sender, EventArgs e)
		{

		}

		private void button10_Click(object sender, EventArgs e)
		{

		}

		private void button12_Click(object sender, EventArgs e)
		{

		}

		private void button14_Click(object sender, EventArgs e)
		{

		}

		private void button5_Click(object sender, EventArgs e)
		{

		}

		private void pictureBox5_Click(object sender, EventArgs e)
		{

		}
	}
}
