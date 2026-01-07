using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200004F RID: 79
	internal class JNSCP
	{
		// Token: 0x060008D1 RID: 2257 RVA: 0x0003B5F9 File Offset: 0x000397F9
		public JNSCP(Ribbon ribbon)
		{
			this.a = ribbon;
			this.a = true;
			this.b = true;
			this.a = IntPtr.Zero;
			this.a = Size.Empty;
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0003B62C File Offset: 0x0003982C
		public void a()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0003B648 File Offset: 0x00039848
		private JNSC a()
		{
			if (this.a.J())
			{
				return this.a.a.c;
			}
			return null;
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0003B669 File Offset: 0x00039869
		private JNSC b()
		{
			if (this.a.J())
			{
				return this.a.a.e;
			}
			return null;
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0003B68A File Offset: 0x0003988A
		private JNSC c()
		{
			if (this.a.J())
			{
				return this.a.a.f;
			}
			return null;
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0003B6AB File Offset: 0x000398AB
		private JNSC d()
		{
			if (this.a.J())
			{
				return this.a.a.d;
			}
			return null;
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0003B6CC File Offset: 0x000398CC
		public IntPtr a()
		{
			return this.a;
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0003B6D4 File Offset: 0x000398D4
		public void a(IntPtr A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0003B6DD File Offset: 0x000398DD
		public Rectangle a()
		{
			return this.a;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0003B6E5 File Offset: 0x000398E5
		public void a(Rectangle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.e = this.a;
				this.b = true;
			}
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0003B70F File Offset: 0x0003990F
		public Rectangle b()
		{
			return this.a.a;
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0003B71C File Offset: 0x0003991C
		public int a()
		{
			int num = this.a().Height;
			if (num > 4)
			{
				num = 4;
			}
			return num;
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0003B73F File Offset: 0x0003993F
		public Size a()
		{
			return this.a;
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0003B747 File Offset: 0x00039947
		public void a(Size A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.b = true;
			}
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0003B768 File Offset: 0x00039968
		public string a()
		{
			string text = global::a.a("");
			if (this.a != null && this.a.m() != null)
			{
				text = this.a.DocumentName;
				if (text.Length > 0 && this.a.ApplicationName.Length > 0)
				{
					text += global::a.a("ᒉᒖᒉ");
				}
			}
			return text;
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0003B7D0 File Offset: 0x000399D0
		public string b()
		{
			string result = global::a.a("");
			if (this.a != null && this.a.m() != null)
			{
				result = this.a.ApplicationName;
			}
			return result;
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0003B80C File Offset: 0x00039A0C
		public string c()
		{
			string text = global::a.a("");
			if (this.a != null && this.a.m() != null)
			{
				text = this.a.DocumentName;
				if (text.Length > 0 && this.a.ApplicationName.Length > 0)
				{
					text += global::a.a("ᒉᒖᒉ");
				}
				text += this.a.ApplicationName;
			}
			return text;
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0003B885 File Offset: 0x00039A85
		public JNSDG a()
		{
			if (this.a != null)
			{
				return this.a.a;
			}
			return null;
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0003B89C File Offset: 0x00039A9C
		public JNSC e()
		{
			return this.a;
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0003B8A4 File Offset: 0x00039AA4
		public void a(JNSC A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Hot = false;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Hot = true;
				}
				this.f();
			}
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0003B8E4 File Offset: 0x00039AE4
		public JNSC f()
		{
			return this.b;
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0003B8EC File Offset: 0x00039AEC
		public void b(JNSC A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.Pushed = false;
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.Pushed = true;
				}
				this.f();
			}
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0003B92C File Offset: 0x00039B2C
		internal JNSC g()
		{
			return this.c;
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0003B934 File Offset: 0x00039B34
		internal void c(JNSC A_1)
		{
			if (this.c != A_1)
			{
				if (this.c != null)
				{
					this.c.Pushed = false;
				}
				this.c = A_1;
				if (this.c != null)
				{
					this.d(null);
					this.c.Pushed = true;
				}
				this.f();
			}
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0003B986 File Offset: 0x00039B86
		internal JNSC h()
		{
			return this.d;
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0003B98E File Offset: 0x00039B8E
		internal void d(JNSC A_1)
		{
			if (this.d != A_1)
			{
				if (this.d != null)
				{
					this.d.Hot = false;
				}
				this.d = A_1;
				if (this.d != null)
				{
					this.d.Hot = true;
				}
				this.f();
			}
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0003B9D0 File Offset: 0x00039BD0
		public void b()
		{
			this.a = new List<JNSX>();
			if (this.a.Visible && !this.a.I)
			{
				foreach (RibbonContextualTab tab in this.a.i())
				{
					this.a.Add(new JNSX(tab, this.a));
				}
			}
			this.a = false;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0003BA64 File Offset: 0x00039C64
		internal void c()
		{
			this.a = true;
			this.b = true;
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0003BA74 File Offset: 0x00039C74
		internal void d()
		{
			this.b = true;
			this.g();
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0003BA84 File Offset: 0x00039C84
		public Font a()
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a.TitleBarFont != null)
			{
				this.a = new Font(this.a.TitleBarFont.FontFamily, SystemFonts.CaptionFont.Size, this.a.TitleBarFont.Style);
				return this.a;
			}
			return SystemFonts.CaptionFont;
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0003BAF0 File Offset: 0x00039CF0
		public bool a(Point A_1)
		{
			if (this.a != null && this.a.a.Contains(A_1))
			{
				if (this.a != null)
				{
					this.a.a(null);
				}
				this.a(this.a);
				return true;
			}
			if (this.d.Contains(A_1))
			{
				return true;
			}
			this.a(null);
			return this.a != null && this.a.a(A_1);
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0003BB6A File Offset: 0x00039D6A
		private void a(Point A_1, int A_2, IntPtr A_3)
		{
			this.c = true;
			this.a = A_1;
			JNSAU.a(this.a.m().Handle, A_2, A_3, IntPtr.Zero);
			this.c = false;
			this.a = Point.Empty;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0003BBAC File Offset: 0x00039DAC
		public bool b(Point A_1)
		{
			if (this.a != null)
			{
				this.a.d(null);
			}
			if (this.d.Contains(A_1))
			{
				return this.a != null && !this.a.ShowControlBoxButton;
			}
			return (this.a != null && this.a.a.Contains(A_1)) || (this.a != null && this.a.a(A_1, MouseButtons.Right));
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0003BC30 File Offset: 0x00039E30
		public bool c(Point A_1)
		{
			if (this.a != null && this.a.a.Contains(A_1))
			{
				if (!this.a.p() && this.a.ControlBoxDoubleClickAction == ControlBoxDoubleClickAction.CloseForm && this.a.m() != null)
				{
					this.a.m().Close();
				}
				return true;
			}
			Rectangle rectangle = this.d;
			rectangle.Inflate(1, 1);
			return rectangle.Contains(A_1) && (this.a != null && !this.a.ShowControlBoxButton);
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0003BCC8 File Offset: 0x00039EC8
		public bool d(Point A_1)
		{
			if (this.a != null)
			{
				this.a.d(null);
			}
			if (this.d.Contains(A_1))
			{
				return this.a != null && !this.a.ShowControlBoxButton;
			}
			if (this.a != null && this.a.a.Contains(A_1))
			{
				this.b(this.a);
				this.a.ah();
				return true;
			}
			if (this.a != null && this.a.a(A_1, MouseButtons.Left))
			{
				return true;
			}
			if (this.a != null)
			{
				foreach (JNSX jnsx in this.a)
				{
					if (jnsx.a.Contains(A_1))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0003BDB8 File Offset: 0x00039FB8
		public bool a(Point A_1, MouseButtons A_2)
		{
			this.b(null);
			if (A_2 == MouseButtons.Right && this.a != null && this.a.a.Contains(A_1))
			{
				this.a.a(null, false);
				return true;
			}
			if (this.a != null && this.a.b(A_1, A_2))
			{
				this.a.b(null);
				return true;
			}
			if (A_2 == MouseButtons.Left)
			{
				if (this.a != null)
				{
					foreach (JNSX jnsx in this.a)
					{
						if (jnsx.a.Contains(A_1))
						{
							foreach (object obj in jnsx.a().Tabs)
							{
								RibbonTab ribbonTab = (RibbonTab)obj;
								if (ribbonTab.Visible && ribbonTab.Enabled)
								{
									this.a.SelectedTab = ribbonTab;
									if (this.a.Minimized)
									{
										this.a.a.h();
									}
									if (this.a.p())
									{
										this.a.a(jnsx.a());
									}
									return true;
								}
							}
						}
					}
				}
				if (this.a != null && this.a.a.Contains(A_1))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0003BF54 File Offset: 0x0003A154
		public void e()
		{
			this.d(null);
			this.c(null);
			if (this.e() == this.a)
			{
				Rectangle rectangle = this.a.b;
				if (!rectangle.Contains(this.a.PointToClient(Cursor.Position)))
				{
					this.a(null);
				}
			}
			else
			{
				this.a(null);
			}
			if (this.a != null)
			{
				this.a.a(null);
			}
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0003BFC8 File Offset: 0x0003A1C8
		public void a(Graphics A_1, JNSF A_2)
		{
			if (this.a)
			{
				this.b();
			}
			if (this.a.Visible && this.a.ShowControlBoxButton && !this.a.I)
			{
				if (this.a.a == null)
				{
					this.a.a = new JNSBJ(this.a);
				}
			}
			else
			{
				this.a.a = null;
			}
			this.a = this.a.a;
			this.b = false;
			int num = 0;
			if (!this.a.h())
			{
				this.a.b = new Rectangle(4, this.e.Y + this.a() - this.e.Height + 4, 36, 36);
			}
			else
			{
				if (this.a.n() && !this.a.j())
				{
					num += 4;
				}
				if (!this.a.q().IsEmpty)
				{
					this.a.b = new Rectangle(this.e.X + 4, this.e.Y + this.a.q().Height + num, 36, 36);
				}
				else
				{
					this.a.b = new Rectangle(this.e.X + 4, this.e.Y + 4, 36, 36);
				}
				if (this.a.n() && !this.a.j())
				{
					num -= 2;
				}
			}
			if (this.a == IntPtr.Zero)
			{
				this.a = Size.Empty;
			}
			else
			{
				this.a = this.a.q();
			}
			int num2 = 36;
			if (this.a != null)
			{
				if (this.a.j())
				{
					this.a.a = new Rectangle(this.e.X + 4 + this.a.Width, this.e.Y + 8 + num, 36, 36);
				}
				else
				{
					this.a.a = new Rectangle(this.e.X + 4, this.e.Y + 8 + num, 36, 36);
				}
				this.d = Rectangle.Empty;
			}
			else
			{
				this.d = new Rectangle(this.e.X + 4, this.e.Y + 4, this.e.Height - 8, this.e.Height - 8);
				if (this.a.QuickAccessCommands.Count == 0)
				{
					num2 = this.e.Height - 8;
				}
			}
			int num3 = this.e.Width - num2 - 12;
			int num4 = this.e.X + 10 + num2;
			if (this.b() != null)
			{
				num3 -= this.b().a.Width;
			}
			if (this.d() != null)
			{
				num3 -= this.d().a.Width;
			}
			if (this.a() != null)
			{
				num3 -= this.a().a.Width;
			}
			if (this.c() != null)
			{
				num3 -= this.c().a.Width;
			}
			num3 -= this.a.Width;
			num4 += this.a.Width;
			if (this.a.Visible && !this.a.I && this.a.QuickAccessPosition == QuickAccessPosition.AboveRibbon)
			{
				if (this.a == null)
				{
					this.a = new JNSDM(this.a, this);
					this.a.a = this.a;
				}
				if (this.a.Height > 0)
				{
					this.a.ComputeLayout(A_1, num4, this.e.Y + 4 + 1 + num);
				}
				else
				{
					this.a.ComputeLayout(A_1, num4, this.e.Y + 1 + num);
				}
				if (this.a.a.Width > 0)
				{
					int num5 = num3 - (this.a.a.Width + 20);
					while (num5 < 30 && this.a.a())
					{
						this.a.Shrink(A_1);
						if (this.a.a.Width > 0)
						{
							num5 = num3 - (this.a.a.Width + 20);
						}
						else
						{
							num5 = num3 - 10;
						}
					}
					num3 = num5;
					if (this.a.a.Width > 0)
					{
						num4 += this.a.a.Width + 20;
					}
					else
					{
						num4 += 10;
					}
				}
			}
			else
			{
				this.a = null;
			}
			Rectangle rectangle = new Rectangle(num4, this.e.Y + num, num3, this.e.Height);
			int num6 = -1;
			int num7 = -1;
			foreach (JNSX jnsx in this.a)
			{
				Rectangle rectangle2 = this.a.a(A_1, jnsx.a());
				if (rectangle2.IsEmpty)
				{
					jnsx.a = false;
				}
				else
				{
					if (rectangle2.X < num4)
					{
						if (this.a != null && this.a.a.Width > 0)
						{
							int num8 = rectangle2.X - (this.a.a.Width + 20);
							while (num8 < 30 && this.a.a())
							{
								this.a.Shrink(A_1);
								if (this.a.a.Width > 0)
								{
									num8 = rectangle2.X - (this.a.a.Width + 20);
								}
								else
								{
									num8 = rectangle2.X - 10;
								}
							}
							if (this.a.a.Width > 0)
							{
								num4 += this.a.a.Width + 20;
							}
							else
							{
								num4 += 10;
							}
						}
						else
						{
							int num9 = num4 - rectangle2.X - 10;
							rectangle2.X = num4 - 10;
							rectangle2.Width -= num9;
							jnsx.a = false;
						}
					}
					else
					{
						jnsx.a = true;
					}
					if (this.a.j())
					{
						rectangle2.Offset(this.a.Width, 0);
					}
					jnsx.a = rectangle2;
					if (rectangle2.Right > rectangle.Right)
					{
						rectangle2.Width = rectangle.Right - rectangle2.X;
					}
					if (rectangle2.Width <= 0)
					{
						jnsx.a = Rectangle.Empty;
						jnsx.a = false;
					}
					else
					{
						jnsx.a = true;
						if (num6 == -1 || rectangle2.X < num6)
						{
							num6 = rectangle2.X;
						}
						if (num7 == -1 || rectangle2.Right > num7)
						{
							num7 = rectangle2.Right;
						}
						jnsx.ComputeLayout(A_1, A_2, rectangle2.Left, this.e.Top, rectangle2.Width, this.e.Height);
					}
				}
			}
			Rectangle rectangle3 = Rectangle.Empty;
			A_2.a(StringAlignment.Center);
			if (num6 != -1)
			{
				string a_ = this.a() + this.b();
				int num10 = (int)A_2.a(A_1, a_, this.a(), 0, 0).Width;
				Rectangle rectangle4 = new Rectangle(rectangle.Left, rectangle.Top, num6 - rectangle.Left, this.e.Height);
				if ((rectangle.Right - num10) / 2 > num7)
				{
					rectangle3 = new Rectangle(num7, rectangle.Top, rectangle.Right - num7, rectangle.Height);
				}
				else if (rectangle4.Width < num10)
				{
					Rectangle rectangle5 = new Rectangle(num7, this.e.Top + this.a.Height, rectangle.Right - num7, this.e.Height - this.a.Height);
					if (rectangle5.Width > num10)
					{
						rectangle3 = rectangle5;
					}
					else
					{
						rectangle3 = rectangle4;
					}
				}
				else
				{
					rectangle3 = rectangle4;
				}
			}
			else
			{
				rectangle3 = new Rectangle(rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height);
			}
			if (!rectangle3.IsEmpty)
			{
				int num11 = (int)A_2.a(A_1, this.a(), this.a(), 0, 0).Width;
				int num12 = 0;
				if (this.b().Length > 0)
				{
					num12 = (int)A_2.a(A_1, this.b(), this.a(), 0, 0).Width;
				}
				if (num11 + num12 > rectangle3.Width)
				{
					int num13 = (int)A_2.a(A_1, global::a.a("ᓀ"), this.a(), 0, 0).Width;
					if (rectangle3.Width - num11 <= num13)
					{
						num12 = num13;
						num11 = rectangle3.Width - num12;
					}
					else
					{
						num12 = rectangle3.Width - num11;
					}
					this.c = new Rectangle(rectangle3.X, rectangle3.Y, num11, rectangle3.Height);
					this.b = new Rectangle(this.c.Right, rectangle3.Y, num12, rectangle3.Height);
					return;
				}
				if (this.a.Visible && !this.a.I)
				{
					this.c = new Rectangle(rectangle3.X + (rectangle3.Width - num11 - num12) / 2, rectangle3.Y, num11, rectangle3.Height);
				}
				else
				{
					this.c = new Rectangle(rectangle3.X, rectangle3.Y, num11, rectangle3.Height);
				}
				this.b = new Rectangle(this.c.Right, rectangle3.Y, num12, rectangle3.Height);
			}
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0003C9FC File Offset: 0x0003ABFC
		private void a(Graphics A_1, Rectangle A_2)
		{
			A_1.FillRectangle(Brushes.White, A_2);
			Color aw = this.a().aw;
			Color cO = this.a().cO;
			Rectangle rect = new Rectangle(A_2.X, A_2.Y + 1, A_2.Width, A_2.Height - 2);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.Empty, Color.Empty, LinearGradientMode.Vertical);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					this.a().cP,
					this.a().cQ,
					this.a().cR,
					this.a().cS,
					this.a().cT,
					this.a().cU
				},
				Positions = new float[]
				{
					0f,
					0.11111111f,
					0.11111111f,
					0.2962963f,
					0.2962963f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			Pen pen = new Pen(cO);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			pen.Dispose();
			pen = new Pen(aw);
			A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
			pen.Dispose();
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0003CBA8 File Offset: 0x0003ADA8
		private void b(Graphics A_1, Rectangle A_2)
		{
			A_1.FillRectangle(Brushes.White, A_2);
			Color aA = this.a().aA;
			Color cY = this.a().cY;
			Rectangle rect = new Rectangle(A_2.X, A_2.Y + 1, A_2.Width, A_2.Height - 2);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.Empty, Color.Empty, LinearGradientMode.Vertical);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					this.a().cV,
					this.a().cW,
					this.a().cX,
					this.a().cY
				},
				Positions = new float[]
				{
					0f,
					0.2962963f,
					0.2962963f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			Pen pen = new Pen(cY);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			pen.Dispose();
			pen = new Pen(aA);
			A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
			pen.Dispose();
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0003CD24 File Offset: 0x0003AF24
		private void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			new Rectangle(A_2.X, A_2.Y, A_2.Width - 1, A_2.Height - 1);
			Rectangle a_ = A_2;
			if (this.a.l())
			{
				Color aw = this.a().aw;
				Color ax = this.a().ax;
				Color ay = this.a().ay;
				Color az = this.a().az;
				if (A_3)
				{
					this.a(A_1, a_);
				}
			}
			else
			{
				Color aA = this.a().aA;
				Color aB = this.a().aB;
				Color aC = this.a().aC;
				Color aD = this.a().aD;
				if (A_3)
				{
					this.b(A_1, a_);
				}
			}
			using (Pen pen = new Pen(this.a().au))
			{
				A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right, A_2.Bottom - 1);
			}
			this.a(A_1);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0003CE3C File Offset: 0x0003B03C
		public void a(Graphics A_1, bool A_2)
		{
			long num = DateTime.Now.Ticks;
			Region region = null;
			Region clip = null;
			if (this.a == IntPtr.Zero || (this.a.m() != null && this.a.m().FormBorderStyle == FormBorderStyle.None))
			{
				using (Brush brush = new SolidBrush(this.a.a.x))
				{
					A_1.FillRectangle(brush, this.a());
					goto IL_A8;
				}
			}
			clip = A_1.Clip;
			region = new Region(this.a());
			A_1.Clip = region;
			if (!this.a.j())
			{
				this.a(A_1, this.a(), true);
			}
			IL_A8:
			bool useTextRenderer = true;
			if (this.a.j() && this.a.k() && this.a.n())
			{
				useTextRenderer = false;
			}
			JNSF jnsf = new JNSF(useTextRenderer);
			jnsf.b(true);
			if (this.b)
			{
				this.a(A_1, jnsf);
			}
			if (this.a.Visible && !this.a.I)
			{
				if (this.a != null)
				{
					if (this.a != null)
					{
						Rectangle rc = this.a.b;
						rc.Inflate(6, 6);
						this.a.Invalidate(rc);
					}
					this.a.Paint(A_1, jnsf, this.a.a, this.a.Font, this.a.ForeColorDark, Rectangle.Empty);
				}
				if (this.a != null)
				{
					this.a.OnPaint(A_1, this.a.a, Rectangle.Empty);
				}
				foreach (JNSX jnsx in this.a)
				{
					if (jnsx.a)
					{
						jnsx.Paint(A_1, jnsf, this.a.a, this.a.Font, this.a.ForeColorLight, Rectangle.Empty);
					}
				}
			}
			if (this.a != IntPtr.Zero && this.c().Length > 0)
			{
				Color color = this.a.a.dD;
				Color color2 = this.a.a.dF;
				if (!A_2)
				{
					color = this.a.a.dE;
					color2 = this.a.a.dG;
				}
				if ((!this.a.Visible || this.a.I) && !this.d.IsEmpty)
				{
					Rectangle a_ = this.d;
					a_.Inflate(-3, -3);
					JNSDL.a(A_1, this.a.m().Icon, a_, true, SystemColors.Window, this.a.j() && this.a.k());
				}
				if (this.a.j() && this.a.k())
				{
					if (this.a().Length > 0 && this.b().Length > 0)
					{
						Rectangle a_2 = this.c;
						a_2.Width += this.b.Width;
						string a_3 = this.a() + this.b();
						JNSDL.a(A_1, a_3, this.a(), a_2, 10, this.a.n());
					}
					else
					{
						if (this.a().Length > 0)
						{
							Rectangle a_4 = this.c;
							string a_5 = this.a();
							JNSDL.a(A_1, a_5, this.a(), a_4, 10, this.a.n());
						}
						if (this.b().Length > 0)
						{
							Rectangle a_6 = this.b;
							JNSDL.a(A_1, this.b(), this.a(), a_6, 10, this.a.n());
						}
					}
				}
				else
				{
					jnsf.a(StringAlignment.Near);
					jnsf.b(StringAlignment.Center);
					jnsf.a(StringTrimming.EllipsisCharacter);
					if (this.a().Length > 0 && this.c.Width > 0)
					{
						using (Brush brush2 = new SolidBrush(color))
						{
							jnsf.a(A_1, this.a(), this.c, this.a(), brush2);
						}
					}
					if (this.b().Length > 0 && this.b.Width > 0)
					{
						using (Brush brush3 = new SolidBrush(color2))
						{
							jnsf.a(A_1, this.b(), this.b, this.a(), brush3);
						}
					}
				}
			}
			num = DateTime.Now.Ticks - num;
			if (region != null)
			{
				A_1.Clip = clip;
				region.Dispose();
			}
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0003D350 File Offset: 0x0003B550
		internal void f()
		{
			if (this.a != IntPtr.Zero && this.a != null && this.a.j())
			{
				this.a.I();
				return;
			}
			this.a.Invalidate(this.a());
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0003D3A1 File Offset: 0x0003B5A1
		internal void g()
		{
			if (this.a != IntPtr.Zero)
			{
				this.a.H();
				return;
			}
			this.a.Invalidate(this.a());
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0003D3D4 File Offset: 0x0003B5D4
		internal void h()
		{
			if (this.a != null)
			{
				this.a.Invalidate();
				using (Graphics graphics = this.a.CreateGraphics())
				{
					this.a(graphics);
				}
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0003D424 File Offset: 0x0003B624
		internal void a(Graphics A_1)
		{
			long num = DateTime.Now.Ticks;
			if (this.a() != null && this.a().a)
			{
				this.e(A_1);
			}
			if (this.d() != null && this.d().a)
			{
				this.c(A_1);
			}
			if (this.b() != null && this.b().a)
			{
				this.d(A_1);
			}
			if (this.c() != null && this.c().a)
			{
				this.b(A_1);
			}
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0003D4C0 File Offset: 0x0003B6C0
		private void b(Graphics A_1)
		{
			if (this.c().a.Width <= 0 || this.c().a.Height <= 0)
			{
				return;
			}
			Rectangle a_ = this.c().a;
			a_.Offset(-this.a.q().Width, 0);
			JNSBL.b(A_1, a_, this.a(), this.c().Hot, this.c().Pushed);
			JNSBL.b(A_1, a_, this.a(), this.a.l(), this.c().Hot, this.c().Pushed);
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0003D570 File Offset: 0x0003B770
		private void c(Graphics A_1)
		{
			if (this.d().a.Width <= 0 || this.d().a.Height <= 0)
			{
				return;
			}
			Rectangle a_ = this.d().a;
			a_.Offset(-this.a.q().Width, 0);
			JNSBL.b(A_1, a_, this.a(), this.d().Hot, this.d().Pushed);
			if (this.a.m().WindowState == FormWindowState.Maximized)
			{
				JNSBL.a(A_1, a_, this.a(), this.a.l(), this.d().Hot, this.d().Pushed);
				return;
			}
			JNSBL.b(A_1, a_, this.a(), this.a.l(), this.d().Hot, this.d().Pushed, this.d().b);
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0003D66C File Offset: 0x0003B86C
		private void d(Graphics A_1)
		{
			if (this.b().a.Width <= 0 || this.b().a.Height <= 0)
			{
				return;
			}
			Rectangle a_ = this.b().a;
			a_.Offset(-this.a.q().Width, 0);
			JNSBL.b(A_1, a_, this.a(), this.b().Hot, this.b().Pushed);
			JNSBL.a(A_1, a_, this.a(), this.a.l(), this.b().Hot, this.b().Pushed, this.b().b);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0003D724 File Offset: 0x0003B924
		private void e(Graphics A_1)
		{
			if (this.a().a.Width <= 0 || this.a().a.Height <= 0)
			{
				return;
			}
			Rectangle a_ = this.a().a;
			a_.Offset(-this.a.q().Width, 0);
			JNSBL.b(A_1, a_, this.a(), this.a().Hot, this.a().Pushed);
			JNSBL.c(A_1, a_, this.a(), this.a.l(), this.a().Hot, this.a().Pushed);
		}

		// Token: 0x0400050A RID: 1290
		private Ribbon a;

		// Token: 0x0400050B RID: 1291
		private Rectangle a;

		// Token: 0x0400050C RID: 1292
		internal IList<JNSX> a;

		// Token: 0x0400050D RID: 1293
		private bool a;

		// Token: 0x0400050E RID: 1294
		internal bool b;

		// Token: 0x0400050F RID: 1295
		private Size a;

		// Token: 0x04000510 RID: 1296
		private Rectangle b;

		// Token: 0x04000511 RID: 1297
		private Rectangle c;

		// Token: 0x04000512 RID: 1298
		private IntPtr a;

		// Token: 0x04000513 RID: 1299
		private JNSC a;

		// Token: 0x04000514 RID: 1300
		private JNSC b;

		// Token: 0x04000515 RID: 1301
		private JNSC c;

		// Token: 0x04000516 RID: 1302
		private JNSC d;

		// Token: 0x04000517 RID: 1303
		private JNSDM a;

		// Token: 0x04000518 RID: 1304
		private JNSD a;

		// Token: 0x04000519 RID: 1305
		internal Rectangle d;

		// Token: 0x0400051A RID: 1306
		internal Font a;

		// Token: 0x0400051B RID: 1307
		private Rectangle e;

		// Token: 0x0400051C RID: 1308
		private Point a;

		// Token: 0x0400051D RID: 1309
		internal bool c;
	}
}
