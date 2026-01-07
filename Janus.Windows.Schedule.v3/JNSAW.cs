using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000B8 RID: 184
	internal class JNSAW
	{
		// Token: 0x06000DF4 RID: 3572 RVA: 0x00067BE3 File Offset: 0x00065DE3
		internal JNSAW(Office2007ColorScheme officeColorScheme, Color officeCustomColor)
		{
			if (officeColorScheme == Office2007ColorScheme.Default)
			{
				officeColorScheme = JNSW.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (officeCustomColor.IsEmpty)
			{
				officeCustomColor = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			this.a = officeColorScheme;
			this.D = officeCustomColor;
			this.a();
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x00067C20 File Offset: 0x00065E20
		public void a()
		{
			this.w = Color.FromArgb(247, 207, 113);
			this.x = Color.FromArgb(247, 207, 113);
			this.y = Color.FromArgb(239, 155, 31);
			this.z = Color.FromArgb(245, 194, 92);
			this.A = Color.FromArgb(250, 226, 142);
			this.p = Color.FromArgb(238, 147, 17);
			this.q = Color.FromArgb(247, 190, 87);
			this.r = Color.FromArgb(190, 190, 190);
			switch (this.a)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				this.a = Color.FromArgb(227, 239, 255);
				this.b = Color.FromArgb(165, 191, 225);
				this.c = Color.FromArgb(128, 205, 219, 238);
				this.d = Color.FromArgb(165, 191, 225);
				this.e = Color.FromArgb(229, 236, 246);
				this.f = Color.FromArgb(213, 225, 241);
				this.g = Color.FromArgb(193, 211, 235);
				this.h = Color.FromArgb(210, 223, 240);
				this.o = Color.FromArgb(141, 174, 217);
				this.i = Color.FromArgb(101, 147, 207);
				this.j = Color.FromArgb(94, 140, 201);
				this.k = Color.FromArgb(255, 255, 255);
				this.l = Color.FromArgb(190, 209, 234);
				this.s = Color.FromArgb(255, 255, 255);
				this.t = Color.FromArgb(190, 209, 234);
				this.m = Color.FromArgb(93, 140, 201);
				this.n = Color.FromArgb(75, 113, 162);
				this.u = Color.FromArgb(227, 239, 255);
				this.v = Color.FromArgb(101, 147, 207);
				this.B = Color.FromArgb(188, 208, 234);
				this.C = Color.FromArgb(139, 173, 216);
				return;
			case Office2007ColorScheme.Silver:
				this.a = Color.FromArgb(240, 241, 242);
				this.j = Color.FromArgb(145, 153, 164);
				this.b = Color.FromArgb(199, 203, 209);
				this.c = Color.FromArgb(128, 210, 214, 218);
				this.d = Color.FromArgb(199, 203, 209);
				this.e = Color.FromArgb(220, 223, 226);
				this.f = Color.FromArgb(210, 213, 218);
				this.g = Color.FromArgb(179, 185, 192);
				this.h = Color.FromArgb(206, 209, 214);
				this.o = Color.FromArgb(176, 182, 190);
				this.i = Color.FromArgb(134, 134, 134);
				this.k = Color.FromArgb(241, 241, 242);
				this.l = Color.FromArgb(195, 198, 208);
				this.s = Color.FromArgb(255, 255, 255);
				this.t = Color.FromArgb(210, 215, 218);
				this.m = Color.FromArgb(145, 153, 164);
				this.n = Color.FromArgb(131, 137, 146);
				this.u = Color.FromArgb(240, 241, 242);
				this.v = Color.FromArgb(111, 112, 116);
				this.B = Color.FromArgb(208, 211, 218);
				this.C = Color.FromArgb(179, 184, 192);
				return;
			case Office2007ColorScheme.Black:
				this.a = Color.FromArgb(240, 241, 242);
				this.j = Color.FromArgb(145, 153, 164);
				this.b = Color.FromArgb(199, 203, 209);
				this.c = Color.FromArgb(128, 210, 214, 218);
				this.d = Color.FromArgb(199, 203, 209);
				this.e = Color.FromArgb(220, 223, 226);
				this.f = Color.FromArgb(210, 213, 218);
				this.g = Color.FromArgb(179, 185, 192);
				this.h = Color.FromArgb(206, 209, 214);
				this.o = Color.FromArgb(176, 182, 190);
				this.i = Color.FromArgb(137, 137, 137);
				this.k = Color.FromArgb(241, 241, 242);
				this.l = Color.FromArgb(195, 198, 208);
				this.s = Color.FromArgb(255, 255, 255);
				this.t = Color.FromArgb(210, 215, 218);
				this.m = Color.FromArgb(145, 153, 164);
				this.n = Color.FromArgb(117, 123, 132);
				this.u = Color.FromArgb(240, 241, 242);
				this.v = Color.FromArgb(76, 83, 92);
				this.B = Color.FromArgb(208, 211, 218);
				this.C = Color.FromArgb(179, 184, 192);
				return;
			case Office2007ColorScheme.Custom:
				this.a(this.D);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x00068368 File Offset: 0x00066568
		private void a(Color A_1)
		{
			float brightness = A_1.GetBrightness();
			if ((double)brightness <= 0.25)
			{
				this.c(A_1);
				return;
			}
			if ((double)brightness >= 0.75)
			{
				this.d(A_1);
				return;
			}
			this.b(A_1);
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x000683B0 File Offset: 0x000665B0
		private void b(Color A_1)
		{
			Color a_ = JNSW.a(A_1, Color.White, 25);
			this.i = A_1;
			this.a = JNSW.a(A_1, Color.White, 80);
			this.j = JNSW.a(A_1, Color.White, 40);
			this.b = JNSW.a(A_1, Color.White, 65);
			this.c = Color.FromArgb(128, this.b);
			this.d = JNSW.a(A_1, Color.White, 65);
			this.e = JNSW.a(A_1, Color.White, 85);
			this.f = JNSW.a(A_1, Color.White, 75);
			this.g = JNSW.a(A_1, Color.White, 66);
			this.h = JNSW.a(A_1, Color.White, 80);
			this.o = JNSW.a(A_1, Color.White, 50);
			this.u = JNSW.a(a_, Color.White, 80);
			this.v = A_1;
			this.k = JNSW.a(A_1, Color.White, 90);
			this.l = JNSW.a(A_1, Color.White, 75);
			this.s = Color.FromArgb(255, 255, 255);
			this.t = JNSW.a(A_1, Color.White, 40);
			this.m = JNSW.a(A_1, Color.White, 35);
			this.n = JNSW.a(A_1, Color.White, 25);
			this.B = JNSW.a(A_1, Color.White, 75);
			this.C = JNSW.a(A_1, Color.White, 56);
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x00068550 File Offset: 0x00066750
		private void c(Color A_1)
		{
			Color a_ = A_1;
			A_1 = JNSW.a(A_1, Color.White, 40);
			Color a_2 = A_1;
			Color color = JNSW.a(a_, Color.White, 25);
			this.i = color;
			this.v = color;
			this.a = JNSW.a(A_1, Color.White, 80);
			this.j = JNSW.a(A_1, Color.White, 40);
			this.b = JNSW.a(A_1, Color.White, 65);
			this.c = Color.FromArgb(128, this.b);
			this.d = JNSW.a(A_1, Color.White, 65);
			this.e = JNSW.a(A_1, Color.White, 85);
			this.f = JNSW.a(A_1, Color.White, 75);
			this.g = JNSW.a(A_1, Color.White, 66);
			this.h = JNSW.a(A_1, Color.White, 80);
			this.o = JNSW.a(A_1, Color.White, 50);
			this.u = JNSW.a(a_2, Color.White, 80);
			this.s = Color.FromArgb(255, 255, 255);
			this.t = JNSW.a(a_, Color.White, 60);
			this.k = JNSW.a(a_, Color.White, 90);
			this.l = JNSW.a(a_, Color.White, 75);
			this.m = JNSW.a(a_, Color.White, 45);
			this.n = JNSW.a(a_, Color.White, 35);
			this.B = JNSW.a(A_1, Color.White, 55);
			this.C = JNSW.a(A_1, Color.White, 46);
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x00068700 File Offset: 0x00066900
		private void d(Color A_1)
		{
			Color a_ = A_1;
			if ((double)A_1.GetBrightness() > 0.95)
			{
				A_1 = JNSW.a(A_1, Color.Black, 30);
			}
			else
			{
				A_1 = JNSW.a(A_1, Color.Black, 10);
			}
			Color color = JNSW.a(A_1, Color.Black, 10);
			this.i = color;
			this.v = color;
			this.a = JNSW.a(A_1, Color.White, 80);
			this.j = JNSW.a(A_1, Color.White, 40);
			this.b = JNSW.a(A_1, Color.White, 65);
			this.c = Color.FromArgb(128, this.b);
			this.d = JNSW.a(A_1, Color.White, 65);
			this.e = JNSW.a(A_1, Color.White, 85);
			this.f = JNSW.a(A_1, Color.White, 75);
			this.g = JNSW.a(A_1, Color.White, 66);
			this.h = JNSW.a(A_1, Color.White, 80);
			this.o = JNSW.a(A_1, Color.White, 50);
			this.u = JNSW.a(a_, Color.White, 80);
			this.k = JNSW.a(A_1, Color.White, 90);
			this.l = JNSW.a(A_1, Color.White, 75);
			this.s = Color.FromArgb(255, 255, 255);
			this.t = JNSW.a(A_1, Color.White, 40);
			this.m = JNSW.a(A_1, Color.White, 35);
			this.n = JNSW.a(A_1, Color.White, 25);
			this.B = JNSW.a(A_1, Color.White, 75);
			this.C = JNSW.a(A_1, Color.White, 56);
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x000688D4 File Offset: 0x00066AD4
		public void a(Graphics A_1, Rectangle A_2)
		{
			using (Brush brush = new SolidBrush(this.d))
			{
				A_1.FillRectangle(brush, A_2);
			}
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x00068914 File Offset: 0x00066B14
		public void b(Graphics A_1, Rectangle A_2)
		{
			using (Brush brush = new SolidBrush(this.a))
			{
				A_1.FillRectangle(brush, A_2);
			}
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x00068954 File Offset: 0x00066B54
		public Rectangle a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, BorderFlags A_5)
		{
			int num = (int)((float)A_2.Height * 0.5f);
			Rectangle rect = new Rectangle(A_2.X, A_2.Y, A_2.Width, num);
			Rectangle rect2 = new Rectangle(A_2.X, A_2.Y + num, A_2.Width, A_2.Height - num);
			Pen pen;
			if (A_3)
			{
				using (Brush brush = new SolidBrush(this.w))
				{
					A_1.FillRectangle(brush, rect);
				}
				using (Brush brush2 = new LinearGradientBrush(rect2, this.y, this.z, LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush2, rect2);
				}
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_2, Color.Transparent, this.A, LinearGradientMode.Horizontal);
				linearGradientBrush.SetSigmaBellShape(0.5f);
				A_1.FillRectangle(linearGradientBrush, A_2);
				linearGradientBrush.Dispose();
				pen = new Pen(this.p);
			}
			else
			{
				using (Brush brush3 = new LinearGradientBrush(rect, this.e, this.f, LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush3, rect);
				}
				rect2.Height++;
				using (Brush brush4 = new LinearGradientBrush(rect2, this.g, this.h, LinearGradientMode.Vertical))
				{
					rect2.Height--;
					A_1.FillRectangle(brush4, rect2);
				}
				if (A_4)
				{
					using (Brush brush5 = new SolidBrush(Color.FromArgb(75, Color.White)))
					{
						A_1.FillRectangle(brush5, A_2);
					}
				}
				pen = new Pen(this.o);
			}
			if ((A_5 & BorderFlags.Left) != BorderFlags.None)
			{
				A_1.DrawLine(pen, A_2.Left, A_2.Top, A_2.Left, A_2.Bottom - 1);
			}
			if ((A_5 & BorderFlags.Top) != BorderFlags.None)
			{
				A_1.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			}
			if ((A_5 & BorderFlags.Bottom) != BorderFlags.None)
			{
				A_1.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			}
			if ((A_5 & BorderFlags.Right) != BorderFlags.None)
			{
				A_1.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			}
			pen.Dispose();
			return A_2;
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x00068BF8 File Offset: 0x00066DF8
		public void a(Graphics A_1, JNSAU A_2, ScheduleFormatStyle A_3, Color A_4, bool A_5, bool A_6, TimeSpan A_7, int A_8)
		{
			Rectangle rectangle = A_2.a;
			Color color = A_3.BackColor;
			Color color2 = A_3.BackColorGradient;
			Color a_ = this.m;
			Color color3 = this.n;
			bool a_2 = false;
			if (A_2.b)
			{
				color = Color.FromArgb(95, this.s);
				color2 = Color.FromArgb(95, this.t);
				a_2 = true;
			}
			else if (color.IsEmpty && color2.IsEmpty)
			{
				if (A_2.a() == ScheduleView.MonthView || A_2.b)
				{
					color = Color.FromArgb(186, this.k);
					color2 = Color.FromArgb(186, this.l);
				}
				else
				{
					color = this.k;
					color2 = this.l;
				}
			}
			else if (color2.IsEmpty)
			{
				color2 = color;
				color3 = ControlPaint.Dark(color, 0.3f);
				a_ = JNSW.a(color3, Color.White, 0.8f);
				color = JNSW.a(color, Color.White, 0.66f);
			}
			else if (color.IsEmpty)
			{
				color3 = ControlPaint.Dark(color2);
				a_ = JNSW.a(color3, Color.White, 0.8f);
			}
			GraphicsPath graphicsPath = this.a(rectangle, (int)A_7.TotalMinutes, A_8, A_2.a());
			Brush brush = null;
			if (rectangle.Width <= 0 || rectangle.Height <= 0)
			{
				return;
			}
			if (A_6)
			{
				brush = new LinearGradientBrush(rectangle, color, color2, LinearGradientMode.Vertical);
			}
			else
			{
				brush = new SolidBrush(Color.White);
			}
			if (brush != null)
			{
				A_1.FillPath(brush, graphicsPath);
			}
			bool a_3 = false;
			if (!A_4.IsEmpty && A_4 != Color.Blue && A_2.a() == ScheduleView.DayView)
			{
				if (A_7.TotalMinutes < (double)A_8)
				{
					int height = Math.Max((int)(A_7.TotalMinutes / (double)A_8 * (double)rectangle.Height), 5);
					using (Brush brush2 = new SolidBrush(A_4))
					{
						A_1.FillRectangle(brush2, rectangle.X, rectangle.Y, 5, height);
						goto IL_24E;
					}
				}
				Region region = new Region(graphicsPath);
				Region clip = A_1.Clip;
				A_1.Clip = region;
				using (Brush brush3 = new SolidBrush(A_4))
				{
					A_1.FillRectangle(brush3, rectangle.X + 1, rectangle.Y + 1, 4, rectangle.Height - 2);
				}
				A_1.Clip = clip;
				region.Dispose();
				IL_24E:
				a_3 = true;
			}
			this.a(A_1, rectangle, a_, color3, a_3, A_5, A_2.d(), A_2.g(), a_2, A_2.a() == ScheduleView.DayView && !A_2.a(), (int)A_7.TotalMinutes, A_8);
			graphicsPath.Dispose();
			brush.Dispose();
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x00068EBC File Offset: 0x000670BC
		private void a(Graphics A_1, Rectangle A_2, Color A_3, Color A_4, bool A_5, bool A_6, bool A_7, bool A_8, bool A_9, bool A_10, int A_11, int A_12)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			Pen pen = null;
			Pen pen2 = null;
			if (A_6)
			{
				pen = new Pen(Color.Black);
				pen2 = new Pen(Color.Black);
			}
			else
			{
				A_2.Y--;
				using (Brush brush = new LinearGradientBrush(A_2, A_3, A_4, LinearGradientMode.Vertical))
				{
					A_2.Y++;
					pen = new Pen(brush);
				}
				Rectangle rect = Rectangle.Inflate(A_2, -1, -1);
				rect.Y--;
				rect.Height++;
				if (!A_9)
				{
					using (Brush brush2 = new LinearGradientBrush(rect, Color.FromArgb(100, Color.White), Color.Transparent, LinearGradientMode.Vertical))
					{
						pen2 = new Pen(brush2);
						goto IL_D5;
					}
				}
				pen2 = new Pen(Color.Transparent);
			}
			IL_D5:
			if (A_7 && A_8)
			{
				if (A_11 < A_12 && A_10)
				{
					int num = Math.Max((int)((double)A_11 / (double)A_12 * (double)A_2.Height), 5);
					A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 3, A_2.Y);
					A_1.DrawArc(pen, A_2.Right - 7, A_2.Y, 6, 6, -90, 90);
					A_1.DrawLine(pen, A_2.Right - 1, A_2.Y + 3, A_2.Right - 1, A_2.Bottom - 5);
					A_1.DrawArc(pen, A_2.Right - 7, A_2.Bottom - 7, 6, 6, 0, 90);
					A_1.DrawLine(pen, A_2.Right - 3, A_2.Bottom - 1, A_2.X + 9, A_2.Bottom - 1);
					A_1.DrawArc(pen, A_2.X + 5, A_2.Bottom - 7, 6, 6, 90, 90);
					A_1.DrawLine(pen, A_2.X + 5, A_2.Bottom - 5, A_2.X + 5, A_2.Y + num);
					A_1.DrawLine(pen, A_2.X + 5, A_2.Top + num, A_2.X, A_2.Top + num);
					A_1.DrawLine(pen, A_2.X, A_2.Top + num, A_2.X, A_2.Y);
					A_2.Inflate(-1, -1);
					A_1.DrawLine(pen2, A_2.X, A_2.Y, A_2.Right - 3, A_2.Y);
					A_1.DrawArc(pen2, A_2.Right - 7, A_2.Y, 6, 6, -90, 90);
					A_1.DrawLine(pen2, A_2.Right - 1, A_2.Y + 3, A_2.Right - 1, A_2.Bottom - 5);
					A_1.DrawArc(pen2, A_2.Right - 7, A_2.Bottom - 7, 6, 6, 0, 90);
					A_1.DrawLine(pen2, A_2.Right - 3, A_2.Bottom - 1, A_2.X + 9, A_2.Bottom - 1);
					A_1.DrawArc(pen2, A_2.X + 5, A_2.Bottom - 7, 6, 6, 90, 90);
					A_1.DrawLine(pen2, A_2.X + 5, A_2.Bottom - 5, A_2.X + 5, A_2.Y + num);
					A_1.DrawLine(pen2, A_2.X + 5, A_2.Top + num, A_2.X, A_2.Top + num);
					A_1.DrawLine(pen2, A_2.X, A_2.Top + num, A_2.X, A_2.Y);
					if (A_5)
					{
						A_1.DrawLine(pen, A_2.X + 4, A_2.Y - 1, A_2.X + 4, A_2.Y + num);
					}
				}
				else
				{
					A_1.DrawArc(pen, A_2.X, A_2.Y, 6, 6, -180, 90);
					A_1.DrawLine(pen, A_2.X + 4, A_2.Y, A_2.Right - 3, A_2.Y);
					A_1.DrawArc(pen, A_2.Right - 7, A_2.Y, 6, 6, -90, 90);
					A_1.DrawLine(pen, A_2.Right - 1, A_2.Y + 3, A_2.Right - 1, A_2.Bottom - 5);
					A_1.DrawArc(pen, A_2.Right - 7, A_2.Bottom - 7, 6, 6, 0, 90);
					A_1.DrawLine(pen, A_2.Right - 3, A_2.Bottom - 1, A_2.X + 4, A_2.Bottom - 1);
					A_1.DrawArc(pen, A_2.X, A_2.Bottom - 7, 6, 6, 90, 90);
					A_1.DrawLine(pen, A_2.X, A_2.Bottom - 5, A_2.X, A_2.Y + 3);
					A_2.Inflate(-1, -1);
					A_1.DrawArc(pen2, A_2.X, A_2.Y, 4, 4, -180, 90);
					A_1.DrawLine(pen2, A_2.X + 3, A_2.Y, A_2.Right - 3, A_2.Y);
					A_1.DrawArc(pen2, A_2.Right - 5, A_2.Y, 4, 4, -90, 90);
					A_1.DrawLine(pen2, A_2.Right - 1, A_2.Y + 3, A_2.Right - 1, A_2.Bottom - 3);
					A_1.DrawArc(pen2, A_2.Right - 5, A_2.Bottom - 5, 4, 4, 0, 90);
					A_1.DrawLine(pen2, A_2.Right - 3, A_2.Bottom - 1, A_2.X + 3, A_2.Bottom - 1);
					A_1.DrawArc(pen2, A_2.X, A_2.Bottom - 5, 4, 4, 90, 90);
					A_1.DrawLine(pen2, A_2.X, A_2.Bottom - 3, A_2.X, A_2.Y + 3);
					if (A_5)
					{
						A_1.DrawLine(pen, A_2.X + 4, A_2.Y - 1, A_2.X + 4, A_2.Bottom);
					}
				}
			}
			else if (A_8)
			{
				A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 3, A_2.Y);
				A_1.DrawArc(pen, A_2.Right - 7, A_2.Y, 6, 6, -90, 90);
				A_1.DrawLine(pen, A_2.Right - 1, A_2.Y + 3, A_2.Right - 1, A_2.Bottom - 5);
				A_1.DrawArc(pen, A_2.Right - 7, A_2.Bottom - 7, 6, 6, 0, 90);
				A_1.DrawLine(pen, A_2.Right - 3, A_2.Bottom - 1, A_2.X, A_2.Bottom - 1);
				A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.X, A_2.Y);
				A_2.Inflate(-1, -1);
				A_1.DrawLine(pen2, A_2.X, A_2.Y, A_2.Right - 3, A_2.Y);
				A_1.DrawArc(pen2, A_2.Right - 5, A_2.Y, 4, 4, -90, 90);
				A_1.DrawLine(pen2, A_2.Right - 1, A_2.Y + 3, A_2.Right - 1, A_2.Bottom - 3);
				A_1.DrawArc(pen2, A_2.Right - 5, A_2.Bottom - 5, 4, 4, 0, 90);
				A_1.DrawLine(pen2, A_2.Right - 3, A_2.Bottom - 1, A_2.X, A_2.Bottom - 1);
				A_1.DrawLine(pen2, A_2.X, A_2.Bottom - 1, A_2.X, A_2.Y);
			}
			else if (A_7)
			{
				A_1.DrawArc(pen, A_2.X, A_2.Y, 6, 6, -180, 90);
				A_1.DrawLine(pen, A_2.X + 4, A_2.Y, A_2.Right - 1, A_2.Y);
				A_1.DrawLine(pen, A_2.Right - 1, A_2.Y, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(pen, A_2.Right - 1, A_2.Bottom - 1, A_2.X + 4, A_2.Bottom - 1);
				A_1.DrawArc(pen, A_2.X, A_2.Bottom - 7, 6, 6, 90, 90);
				A_1.DrawLine(pen, A_2.X, A_2.Bottom - 5, A_2.X, A_2.Y + 3);
				A_2.Inflate(-1, -1);
				A_1.DrawArc(pen2, A_2.X, A_2.Y, 4, 4, -180, 90);
				A_1.DrawLine(pen2, A_2.X + 3, A_2.Y, A_2.Right - 1, A_2.Y);
				A_1.DrawLine(pen2, A_2.Right - 1, A_2.Y, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(pen2, A_2.Right - 1, A_2.Bottom - 1, A_2.X + 3, A_2.Bottom - 1);
				A_1.DrawArc(pen2, A_2.X, A_2.Bottom - 5, 4, 4, 90, 90);
				A_1.DrawLine(pen2, A_2.X, A_2.Bottom - 3, A_2.X, A_2.Y + 3);
			}
			else
			{
				JNSW.a(A_1, pen, A_2);
				A_2.Inflate(-1, -1);
				JNSW.a(A_1, pen2, A_2);
			}
			A_1.SmoothingMode = smoothingMode;
			if (A_6)
			{
				this.a(A_1, Rectangle.Inflate(A_2, 1, 1), A_7, A_8, A_10);
			}
			pen.Dispose();
			pen2.Dispose();
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x00069924 File Offset: 0x00067B24
		private void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			if (A_5)
			{
				int num = A_2.X + (A_2.Width - 5) / 2;
				Rectangle rectangle = new Rectangle(num, A_2.Y - 1, 5, 5);
				Rectangle rectangle2 = new Rectangle(num, A_2.Bottom - 4, 5, 5);
				A_1.FillRectangle(Brushes.White, rectangle);
				A_1.FillRectangle(Brushes.White, rectangle2);
				JNSW.a(A_1, Pens.Black, rectangle);
				JNSW.a(A_1, Pens.Black, rectangle2);
				return;
			}
			if (A_3)
			{
				int num2 = A_2.Y + (A_2.Height - 5) / 2;
				Rectangle rectangle3 = new Rectangle(A_2.X - 1, num2, 5, 5);
				A_1.FillRectangle(Brushes.White, rectangle3);
				JNSW.a(A_1, Pens.Black, rectangle3);
			}
			if (A_4)
			{
				int num3 = A_2.Y + (A_2.Height - 5) / 2;
				Rectangle rectangle4 = new Rectangle(A_2.Right - 4, num3, 5, 5);
				A_1.FillRectangle(Brushes.White, rectangle4);
				JNSW.a(A_1, Pens.Black, rectangle4);
			}
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x00069A30 File Offset: 0x00067C30
		internal GraphicsPath a(Rectangle A_1, int A_2, int A_3, ScheduleView A_4)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			if (A_2 < A_3 && A_4 == ScheduleView.DayView)
			{
				int num = Math.Max((int)((double)A_2 / (double)A_3 * (double)A_1.Height), 5);
				graphicsPath.AddLine(A_1.X, A_1.Y, A_1.Right - 3, A_1.Y);
				graphicsPath.AddArc(A_1.Right - 7, A_1.Y, 6, 6, -90f, 90f);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Y + 3, A_1.Right - 1, A_1.Bottom - 5);
				graphicsPath.AddArc(A_1.Right - 7, A_1.Bottom - 7, 6, 6, 0f, 90f);
				graphicsPath.AddLine(A_1.Right - 3, A_1.Bottom - 1, A_1.X + 9, A_1.Bottom - 1);
				graphicsPath.AddArc(A_1.X + 5, A_1.Bottom - 7, 6, 6, 90f, 90f);
				graphicsPath.AddLine(A_1.X + 5, A_1.Bottom - 5, A_1.X + 5, A_1.Y + num);
				graphicsPath.AddLine(A_1.X + 5, A_1.Top + num, A_1.X, A_1.Top + num);
				graphicsPath.AddLine(A_1.X, A_1.Top + num, A_1.X, A_1.Y);
			}
			else
			{
				graphicsPath.AddArc(A_1.X, A_1.Y, 6, 6, -180f, 90f);
				graphicsPath.AddLine(A_1.X + 4, A_1.Y, A_1.Right - 3, A_1.Y);
				graphicsPath.AddArc(A_1.Right - 7, A_1.Y, 6, 6, -90f, 90f);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Y + 4, A_1.Right - 1, A_1.Bottom - 5);
				graphicsPath.AddArc(A_1.Right - 7, A_1.Bottom - 7, 6, 6, 0f, 90f);
				graphicsPath.AddLine(A_1.Right - 3, A_1.Bottom - 1, A_1.X + 4, A_1.Bottom - 1);
				graphicsPath.AddArc(A_1.X, A_1.Bottom - 7, 6, 6, 90f, 90f);
				graphicsPath.AddLine(A_1.X, A_1.Bottom - 5, A_1.X, A_1.Y + 3);
			}
			return graphicsPath;
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x00069CF0 File Offset: 0x00067EF0
		internal void c(Graphics A_1, Rectangle A_2)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			Color color = Color.FromArgb(30, Color.Black);
			Color color2 = Color.FromArgb(23, Color.Black);
			Rectangle rect = new Rectangle(A_2.Right, A_2.Top + 5, 6, A_2.Height - 5);
			Rectangle rect2 = new Rectangle(A_2.X + 5, A_2.Bottom, A_2.Width - 5, 6);
			Pen pen = null;
			if (rect.Width > 0 && rect.Height > 0)
			{
				using (Brush brush = new LinearGradientBrush(rect, color, color2, LinearGradientMode.Horizontal))
				{
					pen = new Pen(brush);
				}
				A_1.DrawLine(pen, A_2.Right, A_2.Y + 5, A_2.Right, A_2.Bottom - 1);
				A_1.DrawLine(pen, A_2.Right + 1, A_2.Y + 5, A_2.Right + 1, A_2.Bottom - 1);
				A_1.DrawLine(pen, A_2.Right + 2, A_2.Y + 6, A_2.Right + 2, A_2.Bottom - 1);
				A_1.DrawLine(pen, A_2.Right + 3, A_2.Y + 7, A_2.Right + 3, A_2.Bottom - 1);
				A_1.DrawLine(pen, A_2.Right + 4, A_2.Y + 8, A_2.Right + 4, A_2.Bottom - 1);
				pen.Dispose();
			}
			color = Color.FromArgb(35, Color.Black);
			if (rect2.Width > 0 && rect2.Height > 0)
			{
				using (Brush brush2 = new LinearGradientBrush(rect2, color, color2, LinearGradientMode.Vertical))
				{
					pen = new Pen(brush2);
				}
				A_1.DrawLine(pen, A_2.X + 5, A_2.Bottom, A_2.Right + 4, A_2.Bottom);
				A_1.DrawLine(pen, A_2.X + 5, A_2.Bottom + 1, A_2.Right + 4, A_2.Bottom + 1);
				A_1.DrawLine(pen, A_2.X + 6, A_2.Bottom + 2, A_2.Right + 3, A_2.Bottom + 2);
				A_1.DrawLine(pen, A_2.X + 7, A_2.Bottom + 3, A_2.Right + 2, A_2.Bottom + 3);
				A_1.DrawLine(pen, A_2.X + 8, A_2.Bottom + 4, A_2.Right + 1, A_2.Bottom + 4);
				pen.Dispose();
			}
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x00069FD4 File Offset: 0x000681D4
		public void a(Graphics A_1, Rectangle A_2, int A_3, bool A_4)
		{
			int num = 9;
			int num2;
			if (A_3 > 0)
			{
				num2 = A_2.Top + (A_2.Height - num) / 2;
			}
			else
			{
				num2 = A_2.Top + (A_2.Height - num) / 2 + num - 1;
			}
			int left = A_2.Left;
			Color color;
			if (A_4)
			{
				color = this.q;
			}
			else
			{
				color = this.r;
			}
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			int num3 = num2 + A_3 * num;
			if (A_3 > 0)
			{
				num3--;
			}
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(left, num2, left + 12, num2);
			graphicsPath.AddLine(left + 12, num2, left + 7, num3);
			graphicsPath.AddLine(left + 7, num3, left, num2);
			graphicsPath.CloseAllFigures();
			using (Brush brush = new SolidBrush(color))
			{
				A_1.FillPath(brush, graphicsPath);
			}
			A_1.DrawPath(Pens.White, graphicsPath);
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0006A0D4 File Offset: 0x000682D4
		internal void a(Graphics A_1, JNSAT A_2)
		{
			Pen pen = new Pen(this.i);
			Rectangle clientRectangle = A_2.ClientRectangle;
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			clientRectangle.Width--;
			clientRectangle.Height--;
			GraphicsPath graphicsPath = new GraphicsPath();
			int num = 9;
			int num2 = num * 2;
			Brush brush = null;
			brush = new LinearGradientBrush(clientRectangle, this.B, this.C, LinearGradientMode.Horizontal);
			if (A_2.a == FindButtonType.FindPrevious)
			{
				graphicsPath.AddLine(clientRectangle.X, clientRectangle.Y, clientRectangle.Right - num, clientRectangle.Y);
				graphicsPath.AddArc(clientRectangle.Right - num2, clientRectangle.Y, num2, num2, 270f, 90f);
				graphicsPath.AddLine(clientRectangle.Right, clientRectangle.Y + num, clientRectangle.Right, clientRectangle.Bottom - num);
				graphicsPath.AddArc(clientRectangle.Right - num2, clientRectangle.Bottom - num2, num2, num2, 0f, 90f);
				graphicsPath.AddLine(clientRectangle.Right - num2, clientRectangle.Bottom, clientRectangle.X, clientRectangle.Bottom);
				graphicsPath.AddLine(clientRectangle.X, clientRectangle.Bottom, clientRectangle.X, clientRectangle.Y);
			}
			else
			{
				graphicsPath.AddLine(clientRectangle.Right, clientRectangle.Y, clientRectangle.X + num, clientRectangle.Y);
				graphicsPath.AddArc(clientRectangle.X, clientRectangle.Y, num2, num2, 270f, -90f);
				graphicsPath.AddLine(clientRectangle.X, clientRectangle.Y + num, clientRectangle.X, clientRectangle.Bottom - num);
				graphicsPath.AddArc(clientRectangle.X, clientRectangle.Bottom - num2, num2, num2, 180f, -90f);
				graphicsPath.AddLine(clientRectangle.X + num2, clientRectangle.Bottom, clientRectangle.Right, clientRectangle.Bottom);
				graphicsPath.AddLine(clientRectangle.Right, clientRectangle.Bottom, clientRectangle.Right, clientRectangle.Y);
			}
			A_1.FillPath(brush, graphicsPath);
			if (A_2.a())
			{
				Color color = Color.FromArgb(60, Color.White);
				Color color2 = Color.FromArgb(10, Color.White);
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_2.ClientRectangle, color, color2, LinearGradientMode.ForwardDiagonal);
				Blend blend = new Blend();
				Blend blend2 = blend;
				float[] array = new float[3];
				array[1] = 1f;
				blend2.Factors = array;
				blend.Positions = new float[]
				{
					0f,
					0.5f,
					1f
				};
				linearGradientBrush.Blend = blend;
				A_1.FillPath(linearGradientBrush, graphicsPath);
				linearGradientBrush.Dispose();
			}
			A_1.DrawPath(pen, graphicsPath);
			A_1.SmoothingMode = smoothingMode;
			this.b(A_1, A_2);
			if (!A_2.a)
			{
				if (A_2.Enabled)
				{
					using (Brush brush2 = new SolidBrush(Color.Black))
					{
						this.a(A_1, A_2.Text, A_2.a.DayFont, brush2, A_2.a);
						goto IL_36E;
					}
				}
				using (Brush brush3 = new SolidBrush(SystemColors.GrayText))
				{
					this.a(A_1, A_2.Text, A_2.a.DayFont, brush3, A_2.a);
				}
			}
			IL_36E:
			pen.Dispose();
			brush.Dispose();
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0006A478 File Offset: 0x00068678
		private void b(Graphics A_1, JNSAT A_2)
		{
			int num = (A_2.Width - 9) / 2 + 1;
			int num2 = 11;
			Pen pen;
			if (A_2.Enabled)
			{
				pen = new Pen(Color.Black);
			}
			else
			{
				pen = new Pen(SystemColors.GrayText);
			}
			if (A_2.a == FindButtonType.FindPrevious)
			{
				A_1.DrawLine(pen, num, num2, num, num2 + 8);
				num += 6;
				num2++;
				for (int i = 0; i < 4; i++)
				{
					A_1.DrawLine(pen, num, num2, num - 1, num2);
					num2++;
					num--;
				}
				num++;
				for (int j = 0; j < 3; j++)
				{
					A_1.DrawLine(pen, num, num2, num + 1, num2);
					num2++;
					num++;
				}
			}
			else
			{
				num2++;
				for (int k = 0; k < 4; k++)
				{
					A_1.DrawLine(pen, num, num2, num + 1, num2);
					num2++;
					num++;
				}
				num--;
				for (int l = 0; l < 3; l++)
				{
					A_1.DrawLine(pen, num, num2, num - 1, num2);
					num2++;
					num--;
				}
				num2 = 11;
				num = (A_2.Width - 9) / 2 + 7;
				A_1.DrawLine(pen, num, num2, num, num2 + 8);
			}
			pen.Dispose();
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0006A598 File Offset: 0x00068798
		private void a(Graphics A_1, string A_2, Font A_3, Brush A_4, Rectangle A_5)
		{
			Matrix matrix = new Matrix();
			Point point = new Point(A_5.X + A_5.Width / 2 + 1, A_5.Y + A_5.Height / 2 + 1);
			A_1.ResetTransform();
			matrix.RotateAt(-90f, point);
			A_1.Transform = matrix;
			A_5 = new Rectangle(point.X - A_5.Height / 2, point.Y - A_5.Width / 2 - 2, A_5.Height, A_5.Width);
			JNSA jnsa = new JNSA(false);
			jnsa.a(StringAlignment.Center);
			jnsa.b(StringAlignment.Center);
			jnsa.b(true);
			jnsa.a(A_1, A_2, A_5, A_3, A_4);
			A_1.ResetTransform();
			matrix.Dispose();
		}

		// Token: 0x040006CD RID: 1741
		public Color a;

		// Token: 0x040006CE RID: 1742
		public Color b;

		// Token: 0x040006CF RID: 1743
		public Color c;

		// Token: 0x040006D0 RID: 1744
		public Color d;

		// Token: 0x040006D1 RID: 1745
		public Color e;

		// Token: 0x040006D2 RID: 1746
		public Color f;

		// Token: 0x040006D3 RID: 1747
		public Color g;

		// Token: 0x040006D4 RID: 1748
		public Color h;

		// Token: 0x040006D5 RID: 1749
		public Color i;

		// Token: 0x040006D6 RID: 1750
		public Color j;

		// Token: 0x040006D7 RID: 1751
		public Color k;

		// Token: 0x040006D8 RID: 1752
		public Color l;

		// Token: 0x040006D9 RID: 1753
		public Color m;

		// Token: 0x040006DA RID: 1754
		public Color n;

		// Token: 0x040006DB RID: 1755
		public Color o;

		// Token: 0x040006DC RID: 1756
		public Color p;

		// Token: 0x040006DD RID: 1757
		public Color q;

		// Token: 0x040006DE RID: 1758
		public Color r;

		// Token: 0x040006DF RID: 1759
		public Color s;

		// Token: 0x040006E0 RID: 1760
		public Color t;

		// Token: 0x040006E1 RID: 1761
		public Color u;

		// Token: 0x040006E2 RID: 1762
		public Color v;

		// Token: 0x040006E3 RID: 1763
		private Color w;

		// Token: 0x040006E4 RID: 1764
		private Color x;

		// Token: 0x040006E5 RID: 1765
		private Color y;

		// Token: 0x040006E6 RID: 1766
		private Color z;

		// Token: 0x040006E7 RID: 1767
		private Color A;

		// Token: 0x040006E8 RID: 1768
		public Color B;

		// Token: 0x040006E9 RID: 1769
		public Color C;

		// Token: 0x040006EA RID: 1770
		private Office2007ColorScheme a;

		// Token: 0x040006EB RID: 1771
		private Color D;
	}
}
