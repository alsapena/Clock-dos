/*
 * Created by SharpDevelop.
 * User: papir
 * Date: 8/2/2025
 * Time: 3:38 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Resources;
using System.Windows.Forms;

namespace Clock
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void PictureBox1Paint(object sender, PaintEventArgs e)
		{
			int thickness = 20;
			
			int margin = 15;
			
			Rectangle r = new Rectangle(margin,margin,pictureBox1.Width - 2*margin,pictureBox1.Height - 2*margin);
			
			PaintClock(e.Graphics,r,50,thickness);
			
//			e.Graphics.DrawRectangle(Pens.Red,r);
		}

		void PaintLines(Graphics g, Rectangle r, int thickness)
		{
			float a1 = r.Width / 2f - thickness*3;
	        float b1 = r.Height / 2f - thickness*3;
	        
	        float a2 = r.Width / 2f;
	        float b2 = r.Height / 2f;
	        
	        
	        			
			for (int i = 0; i < 12; i++)
			{
				double theta = (i*30 - 90)*Math.PI/180;
		        
				double t1 = Math.Atan2(a1 * Math.Sin(theta), b1 * Math.Cos(theta));
				double t2 = Math.Atan2(a2 * Math.Sin(theta), b2 * Math.Cos(theta));
		        
		        
		        float x1 = r.X + a2 + (a1 * (float)Math.Cos(t1));//centro 0,0
		        float y1 = r.Y + b2 + (b1 * (float)Math.Sin(t1));
		        
		        float x2 = r.X + a2 + (a2 * (float)Math.Cos(t2));//centro 0,0
		        float y2 = r.Y + b2 + (b2 * (float)Math.Sin(t2));
		        
		        g.DrawLine(new Pen(Color.White,2),x1,y1,x2,y2);
			}
		}

		void PaintPoints(Graphics g, Rectangle r, int thickness)
		{
			float a1 = r.Width / 2f;
	        float b1 = r.Height / 2f;
	        
	                			
			for (int i = 0; i < 12; i++)
			{
				double theta = (i*30 - 90)*Math.PI/180;
		        
				double t1 = Math.Atan2(a1 * Math.Sin(theta), b1 * Math.Cos(theta));
				
		        
		        float x1 = r.X + a1 - thickness/2f + (a1 * (float)Math.Cos(t1));//centro 0,0
		        float y1 = r.Y + b1 - thickness/2f + (b1 * (float)Math.Sin(t1));
		        
		        
		        g.FillEllipse(Brushes.LightSlateGray,x1,y1,10,10);
			}
		}

		GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
		{
			    GraphicsPath path = new GraphicsPath();
			    // Ajustamos el radio para que no supere la mitad del lado menor
			    radius = Math.Min(radius, Math.Min(rect.Width / 2, rect.Height / 2));
			
			    // Arco superior izquierdo
			    path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
			    // Arco superior derecho
			    path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
			    // Arco inferior derecho
			    path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
			    // Arco inferior izquierdo
			    path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
			    path.CloseFigure();
			
			    return path;
		}
		
		void PaintImage(Graphics g,Rectangle rect,bool am, int radius)
		{
			   
    		g.SmoothingMode = SmoothingMode.AntiAlias; // Para bordes suaves

		    // Rectángulo donde se dibujará la imagen (tamaño y posición)
//		    Rectangle rect = new Rectangle(50, 50, 200, 150);
//		    int radio = 50; // radio de redondeo
		
		    // Crear el path redondeado
		    using (GraphicsPath path = GetRoundedRectangle(rect, radius))
		    {
		        // Guardar el estado actual del clip
		        Region oldRegion = g.Clip;
		        // Aplicar el recorte con el path
		        g.SetClip(path);
		
		        // Dibujar la imagen (carga tu imagen desde archivo, recursos, etc.)
		        ResourceManager resoure = new ResourceManager("Clock.Properties.Resource", Assembly.GetExecutingAssembly());
		        Image imagen = (am)?(Bitmap)resoure.GetObject("luffysunShort"):(Bitmap)resoure.GetObject("luffymoonShort");
		        // Dibuja la imagen ajustada al rectángulo (puedes usar otros modos)
		        g.DrawImage(imagen, rect);
		
		        // Restaurar el clip original
		        g.Clip = oldRegion;
		    }
		}
		
		void PaintClock(Graphics g, Rectangle r, int radius,int thickness)
		{
			
			Color back = Color.White;
			Color colorHora = Color.FromArgb(80,100,251);
			Color colorMinuto = Color.FromArgb(100,250,80);
			Color colorSegundo = Color.FromArgb(250,120,100);
			
//			int h = DateTime.Now.Hour;
//			int m = DateTime.Now.Minute;
//			int s = DateTime.Now.Second;//(int)numericUpDown1.Value;//
//			int mili = DateTime.Now.Millisecond;
			
			int total = trackBar1.Value;
			
			int s = total % 60;
			int m = (total/60)%60;
			int h = (total/(60*60))%24;
			int mili = 0;
			
			
			int thicknessSecond = thickness;
			int thicknessMinute = thickness + thickness/3;
			int thicknessHora = thickness + thickness/2;
			
//			g.DrawRectangle(Pens.Black,r);
			
			PaintPoints(g,r,thickness);
			
			//seconds
//			PaintCircleRadius(g,r.X + thickness,r.Y + thickness,r.Width - 2*thickness ,r.Height -2*thickness,radius,back,thickness);
			
			float sf = s + (mili%1000)/1000f;
			
			PaintCircleRadiusPercent(g,r.X + thickness,r.Y + thickness,r.Width - 2*thickness ,r.Height -2*thickness,radius,colorSegundo,thicknessSecond,(sf)*100f/60f,s);
//			
//			minutes	
//			PaintCircleRadius(g,r.X + 2*thickness + thickness/2,r.Y + 2*thickness + thickness/2,r.Width - 4*thickness - + thickness,r.Height - 4*thickness - thickness,radius - thickness, back, thickness);
			
			int increment = thickness + thicknessSecond + thickness/2;
			
			PaintCircleRadiusPercent(g,r.X + increment,r.Y + increment,r.Width - 2*increment,r.Height - 2*increment,radius - thickness, colorMinuto, thicknessMinute,(m + s/60f)*100/60,m);
//			
//			//hours
			int pradius = (int)(radius - 2*thickness == 0?1:radius - 2*thickness);
			
			int increment1 = increment + thicknessMinute + thickness/2;
//			PaintCircleRadius(g,r.X + 3*thickness + thickness ,r.Y + 3*thickness + thickness,r.Width - 6*thickness - 2*thickness ,r.Height - 6*thickness - 2*thickness,pradius,back,thickness);
			PaintCircleRadiusPercent(g,r.X + increment1,r.Y + increment1,r.Width - 2*increment1 ,r.Height - 2*increment1,pradius,colorHora,thicknessHora,(h%12 + m/60f)*100/12,h%12);
//			
////			g.DrawEllipse(Pens.Aqua,r.X + thickness + thickness/2,r.Y + thickness + thickness/2,2*(radius - thickness),2*(radius - thickness));
			
//			PaintLines(g,r,thickness);
//			
//			PaintText(g,r,radius,thickness);

			int increment2 = increment1 + thicknessHora + thickness/2;
			Rectangle recti = new Rectangle(r.X + increment2,r.Y + increment2,r.Width - 2*increment2 ,r.Height - 2*increment2);
			
			PaintCenter(g,recti,h,m);
			
//			PaintImage(g,recti,(h <= 12),Math.Min(recti.Height,recti.Width));
						
		}

		void PaintText(Graphics g, Rectangle r, int radius, int thickness)
		{
			StringFormat sf = new StringFormat();
			sf.Alignment = StringAlignment.Center;
			sf.LineAlignment = StringAlignment.Center;
						
			int width = r.Width - 8*thickness;
			int height = r.Height - 8*thickness;
			
			
			int onethird = 2*height/5;
			
			int remainder = height - onethird*2;
				
			string hour = DateTime.Now.ToString("hh");
			
			string minute = DateTime.Now.ToString("mm");
			
			Rectangle recText = new Rectangle(r.X + 3*thickness,r.Y + 3*thickness,width,height - 2*onethird);
			
			Rectangle recHour = new Rectangle(r.X + 3*thickness,r.Y + 3*thickness + remainder,width,onethird);
			
			Rectangle recMinute = new Rectangle(r.X + 3*thickness,r.Y + 3*thickness + remainder + onethird,width,onethird);
			
//			g.DrawRectangle(Pens.Brown,rec);
			
			string dayofweek = DateTime.Now.ToString("ddd");
			
			string text = string.Format("{0},{1} :{2}",dayofweek,DateTime.Now.Day,DateTime.Now.ToString("ss"));
			
			g.DrawString(text, new Font("Arial",(height - 2*onethird)*0.9f,FontStyle.Bold,GraphicsUnit.Pixel),Brushes.White,recText,sf);
			
			g.DrawString(hour, new Font("Arial",onethird*0.9f,FontStyle.Bold,GraphicsUnit.Pixel),Brushes.White,recHour,sf);
			g.DrawString(minute, new Font("Arial",onethird*0.9f,FontStyle.Bold,GraphicsUnit.Pixel),Brushes.White,recMinute,sf);
			
		}
		
		void PaintCircleRadius(Graphics g,int x,int y,int width,int height,int radius,Color color,int thickness)
		{
			Pen p = new Pen(color,thickness - 1);
			
			int t = thickness/2;
			
			int w =  t;
			int h = - 2*radius - t;				
			
			//all cirlce
			g.DrawArc(p,x + w,y + t,width - 2*t,height - 2*t,267,360);			
			
		}
		
		float interval = 100;
		float tick = 0;
		float parche = 0;
		
		void PaintCircleRadiusPercent(Graphics g,int x,int y,int width,int height,int radius,Color color,int thickness,float percent,int number)
		{
			Pen p = new Pen(color,thickness);
			
			int t = thickness/2;
			
			int w =  t;
			int h = - 2*radius - t;
			
			float w2 = width/2f; //12.5 %
			float h2 = height/2f; //also 12.5 %

			float percentC = ((float)percent) * 360.0f / 100.0f;
			
			//all circle
			g.DrawArc(p,x + w,y + t,width - 2*t,height - 2*t,270,percentC);
			
			float a = width  / 2f - t;
	        float b = height / 2f - t;
	        double theta = (percentC - 93)*Math.PI/180;
	        double t1 = Math.Atan2(a * Math.Sin(theta), b * Math.Cos(theta));
	        
	        float cx = pictureBox1.Width/2f;
			float cy = pictureBox1.Height/2f;
	        float x1 = x + w2 + (a * (float)Math.Cos(t1));//centro 0,0
	        float y1 = y + h2 + (b * (float)Math.Sin(t1));
				
			PaintTip(g,color,x1, y1,thickness,number);
			
		}

		void PaintTip(Graphics g, Color color, float x, float y, int thickness)
		{
			g.FillEllipse(new SolidBrush(color),x - thickness/2 ,y - thickness/2,thickness,thickness);
			g.FillEllipse(new SolidBrush(Color.Black),x - thickness*0.2f,y - thickness*0.2f,thickness*0.4f,thickness*0.4f);
			
		}
		
		void PaintTip(Graphics g, Color color, float x, float y, int thickness,int number)
		{
			g.FillEllipse(new SolidBrush(color),x - thickness/2 ,y - thickness/2,thickness,thickness);
//			g.FillEllipse(new SolidBrush(Color.Black),x - thickness*0.2f,y - thickness*0.2f,thickness*0.4f,thickness*0.4f);
			
			StringFormat sf = new StringFormat();
			sf.Alignment = StringAlignment.Center;
			sf.LineAlignment = StringAlignment.Center;
			
			RectangleF recText = new RectangleF(x - thickness,y - thickness,thickness*2,thickness*2);
			
						
			g.DrawString(number.ToString(), new Font("Arial",thickness*0.5f,FontStyle.Bold,GraphicsUnit.Pixel),Brushes.Black,recText,sf);
		}
		
		static float ToRadian(float anngle)
		{
			return anngle*(float)Math.PI/180;
		}
		
		void PictureBox1SizeChanged(object sender, EventArgs e)
		{
			Invalidate();
		}
		
		void Timer1Tick(object sender, EventArgs e)
		{
			tick += timer1.Interval;
//			parche = 0;
			
			if(tick > 1000)
			{
//				parche = 1;
				tick = 0;
			}
			
			pictureBox1.Invalidate();
			label1.Text = DateTime.Now.ToString();
		}
		
		void NumericUpDown1ValueChanged(object sender, EventArgs e)
		{
//			pictureBox1.Invalidate();
		}
		
		void TrackBar1ValueChanged(object sender, EventArgs e)
		{	
			pictureBox1.Invalidate();
			pictureBox2.Invalidate();
		}
		
		void PictureBox2Paint(object sender, PaintEventArgs e)
		{
			int total = trackBar1.Value;
			
			int s = total % 60;
			int m = (total/60)%60;
			int h = (total/(60*60))%24;
			int mili = 0;
			
			PaintCenter(e.Graphics,new Rectangle(0,0,pictureBox2.Width,pictureBox2.Height),h,m);

		}
		
		void PaintCenter(Graphics g, Rectangle rect,int h,int m)
		{
			g.SmoothingMode = SmoothingMode.AntiAlias;
	        g.InterpolationMode = InterpolationMode.HighQualityBicubic; // Para mejor calidad si usas imágenes
	
	         
	        // Definir el círculo central (ajusta tamaño y posición según tu diseño)
	        
	        
	        // 1. OBTENER COLORES DEL CIELO USANDO TUPLE
	        Tuple<Color, Color> skyColors = SkyHelper.GetSkyColors(h,m);
	        Color topColor = skyColors.Item1;
	        Color bottomColor = skyColors.Item2;
	
	        // 2. DIBUJAR EL CIELO DEGRADADO DENTRO DEL CÍRCULO
	        using (LinearGradientBrush skyBrush = new LinearGradientBrush(
	            new Point(rect.X, rect.Y),
	            new Point(rect.X, rect.Bottom),
	            topColor, bottomColor))
	        {
	            g.FillEllipse(skyBrush, rect);
	        }
	
	        double radiusFactor = 0.7;
	        
	        // 3. DIBUJAR SOL O LUNA
	        PointF sunPos = SkyHelper.GetSunPosition(rect,h,m,radiusFactor);
	        int sunSize = 20;
//	        int hour = now.Hour;
	
	        if (h >= 6 && h <= 18)
	        {
	            // === DIBUJAR SOL ===
	            // Opción 1: Con PathGradientBrush (degradado radial)
	            using (GraphicsPath path = new GraphicsPath())
	            {
	                path.AddEllipse(sunPos.X - sunSize/2, sunPos.Y - sunSize/2, sunSize, sunSize);
	                using (PathGradientBrush sunBrush = new PathGradientBrush(path))
	                {
	                    sunBrush.CenterColor = Color.White;
	                    sunBrush.SurroundColors = new Color[] { Color.Yellow };
	                    g.FillEllipse(sunBrush, sunPos.X - sunSize/2, sunPos.Y - sunSize/2, sunSize, sunSize);
	                }
	            }
	            // Resplandor (opcional)
	            using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb(60, Color.Yellow)))
	            {
	                int glowSize = 40;
	                g.FillEllipse(glowBrush, sunPos.X - glowSize/2, sunPos.Y - glowSize/2, glowSize, glowSize);
	            }
	        }
	        else
	        {
	            // === DIBUJAR LUNA (media luna) ===
	            // Base de la luna
	            using (SolidBrush moonBrush = new SolidBrush(Color.FromArgb(230, 230, 255)))
	            {
	                g.FillEllipse(moonBrush, sunPos.X - sunSize/2, sunPos.Y - sunSize/2, sunSize, sunSize);
	            }
	            // Sombra para efecto de media luna (usando el color superior del cielo)
	            using (SolidBrush shadowBrush = new SolidBrush(topColor))
	            {
	                g.FillEllipse(shadowBrush, sunPos.X - sunSize/2 + 10, sunPos.Y - sunSize/2, sunSize, sunSize);
	            }
	        }
	
	        // 4. ESTRELLAS (solo de noche)
	        if (h < 6 || h > 18)
	        {
	            Random rand = new Random();
	            int starCount = 25;
	            using (SolidBrush starBrush = new SolidBrush(Color.FromArgb(200, 255, 255, 200)))
	            {
	                for (int i = 0; i < starCount; i++)
	                {
	                    // Generar punto aleatorio dentro del círculo
	                    double angle = rand.NextDouble() * 2 * Math.PI;
	                    double radius = rand.NextDouble() * rect.Width / 2 * 0.9;
	                    int sx = (int)(rect.X + rect.Width / 2 + radius * Math.Cos(angle));
	                    int sy = (int)(rect.Y + rect.Height / 2 + radius * Math.Sin(angle));
	                    int starSize = rand.Next(2, 5);
	                    g.FillEllipse(starBrush, sx, sy, starSize, starSize);
	                }
	            }
	        }
	
//	        // 5. BORDE DEL CÍRCULO (opcional, para dar marco)
//	        using (Pen borderPen = new Pen(Color.FromArgb(80, Color.Black), 2))
//	        {
//	            g.DrawEllipse(borderPen, circleRect);
//	        }
	        
	        int[] interval = new int[]{0,7,8,12,18,20,24};
	        
	        ResourceManager resoure = new ResourceManager("Clock.Properties.Resource", Assembly.GetExecutingAssembly());
		        
	        string[] images = new string[]{
	        		"sleepy",
	        		"wakeUp",
	        		"happy",
	        		"happy",
	        		"tired",
	        		"sleepy"};
	        
	        float l = rect.Width - (rect.Width *0.7f + sunSize);
	        
	        RectangleF recI = new RectangleF(rect.X + l,rect.Y + l,rect.Width - 2*l,rect.Height - 2*l);
	        
	        for (int i = 0; i < interval.Length - 1; i++)
	        {
	        	if(h >= interval[i] && h < interval[i + 1])
	        	{
	        		Image image = (Bitmap)resoure.GetObject(images[i]);
	        		
	        		g.DrawImage(image,recI);
	        		
	        		break;
	        	}	        	
	        }
	        
	        
	        
		}
	}
}
