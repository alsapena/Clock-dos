/*
 * Created by SharpDevelop.
 * User: papirot
 * Date: 7/1/2026
 * Time: 20:57
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;

namespace Clock
{

	public static class SkyHelper
	{
	    // Devuelve los colores superior e inferior del degradado vertical
	    public static Tuple<Color, Color> GetSkyColors(int hour, int minute)
	    {
	        double totalMinutes = hour * 60 + minute;
	        // Puntos clave en minutos desde medianoche
	        int[] keyMinutes = { 0, 6 * 60, 12 * 60, 18 * 60, 24 * 60 };
	        // Colores para la parte superior del cielo
	        Color[] topColors = {
	            Color.FromArgb(10, 10, 30),   // 00:00 noche
	            Color.FromArgb(255, 150, 100), // 06:00 amanecer
	            Color.FromArgb(100, 180, 255), // 12:00 mediodía
	            Color.FromArgb(255, 100, 50),  // 18:00 atardecer
	            Color.FromArgb(10, 10, 30)     // 24:00 noche (cierre)
	        };
	        // Colores para la parte inferior (cerca del horizonte)
	        Color[] bottomColors = {
	            Color.FromArgb(20, 20, 40),
	            Color.FromArgb(200, 100, 50),
	            Color.FromArgb(150, 200, 255),
	            Color.FromArgb(200, 80, 30),
	            Color.FromArgb(20, 20, 40)
	        };
	
	        // Interpolar entre los puntos clave
	        for (int i = 0; i < keyMinutes.Length - 1; i++)
	        {
	            if (totalMinutes >= keyMinutes[i] && totalMinutes <= keyMinutes[i + 1])
	            {
	                double t = (totalMinutes - keyMinutes[i]) / (keyMinutes[i + 1] - keyMinutes[i]);
	                Color top = LerpColor(topColors[i], topColors[i + 1], t);
	                Color bottom = LerpColor(bottomColors[i], bottomColors[i + 1], t);
	                return new Tuple<Color, Color>(top, bottom);
	            }
	        }
	        
	        return new Tuple<Color, Color>(topColors[0], bottomColors[0]);
	    }
	
	    // Interpolación lineal de colores
	    private static Color LerpColor(Color a, Color b, double t)
	    {
	        int r = (int)(a.R + (b.R - a.R) * t);
	        int g = (int)(a.G + (b.G - a.G) * t);
	        int bl = (int)(a.B + (b.B - a.B) * t);
	        
	        return Color.FromArgb(r, g, bl);
	    }
	
	    // Calcula la posición del sol (o luna) dentro del círculo
	    public static PointF GetSunPosition(Rectangle circleRect, int h,int m, double radiusFactor = 0.6)
	    {
	        int hour = h;
	        int minute = m;
	        double totalMinutes = hour * 60 + minute;
	        // El sol sale a las 6:00 (ángulo -90°), está en el cenit a las 12:00 (0°), se pone a las 18:00 (90°)
	        // Mapeamos de 6:00 a 18:00 en un rango de -pi/2 a pi/2
	        double angle;
	        
	        if (totalMinutes >= 6 * 60 && totalMinutes <= 18 * 60)
	        {
	            double progress = (totalMinutes - 6 * 60) / (12 * 60); // 0..1
	            angle = -Math.PI / 2 + progress * Math.PI; // de -90° a 90°
	        }
	        else if (totalMinutes < 6 * 60) // antes del amanecer, el sol está bajo el horizonte (no se ve)
	        {
	            angle = -Math.PI / 2 - (6 * 60 - totalMinutes) / (6 * 60) * Math.PI / 2; // bajo el horizonte izquierdo
	        }
	        else // después del atardecer
	        {
	            angle = Math.PI / 2 + (totalMinutes - 18 * 60) / (6 * 60) * Math.PI / 2; // bajo el horizonte derecho
	        }
	
	        int cx = circleRect.X + circleRect.Width / 2;
	        int cy = circleRect.Y + circleRect.Height / 2;
	        int radius = circleRect.Width / 2;
	        float x = cx + (float)(radius * radiusFactor * Math.Cos(angle));
	        float y = cy + (float)(radius * radiusFactor * Math.Sin(angle));
	        return new PointF(x, y);
	    }
	}
}
