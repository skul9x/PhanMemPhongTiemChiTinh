using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200006F RID: 111
	internal class JNSW
	{
		// Token: 0x06000A86 RID: 2694 RVA: 0x000455F4 File Offset: 0x000437F4
		public JNSW(Ribbon ribbon)
		{
			this.a = ribbon;
			this.b = new JNSD();
			this.a = new JNSD();
			this.a.a = false;
			this.b.a = false;
			this.a = true;
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0004564B File Offset: 0x0004384B
		public int a()
		{
			return this.a;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00045653 File Offset: 0x00043853
		public void a(int A_1)
		{
			if (A_1 > 0)
			{
				A_1 = 0;
			}
			if (this.a != A_1)
			{
				this.a = A_1;
				this.f();
				this.a.Invalidate();
			}
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0004567D File Offset: 0x0004387D
		public IList<JNSAY> a()
		{
			return this.a;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00045685 File Offset: 0x00043885
		public JNSAY a()
		{
			return this.a;
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0004568D File Offset: 0x0004388D
		public void a(JNSAY A_1)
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
			}
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x000456C7 File Offset: 0x000438C7
		public bool a()
		{
			return this.c;
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x000456D0 File Offset: 0x000438D0
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.a.Pushed = A_1;
				if (A_1)
				{
					this.b(SystemInformation.DoubleClickTime);
					this.a(this.a() + 5);
					return;
				}
				this.a();
			}
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0004571C File Offset: 0x0004391C
		public bool b()
		{
			return this.e;
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00045724 File Offset: 0x00043924
		public void b(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.a.Hot = A_1;
				this.a.Invalidate(this.a.a);
				if (A_1)
				{
					if (this.a() && (this.a == null || !this.a.Enabled))
					{
						this.b(40);
						return;
					}
				}
				else
				{
					this.a();
				}
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00045792 File Offset: 0x00043992
		public bool c()
		{
			return this.d;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0004579C File Offset: 0x0004399C
		public void c(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.b.Hot = A_1;
				this.a.Invalidate(this.b.a);
				if (A_1)
				{
					if (this.d() && (this.a == null || !this.a.Enabled))
					{
						this.b(40);
						return;
					}
				}
				else
				{
					this.a();
				}
			}
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0004580A File Offset: 0x00043A0A
		public bool d()
		{
			return this.b;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00045814 File Offset: 0x00043A14
		public void d(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.b.Pushed = A_1;
				if (A_1)
				{
					this.b(SystemInformation.DoubleClickTime);
					this.a(this.a() - 5);
					return;
				}
				this.a();
			}
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00045860 File Offset: 0x00043A60
		private void a()
		{
			if (this.a != null)
			{
				try
				{
					Timer timer = this.a;
					this.a = null;
					timer.Stop();
					timer.Tick -= this.a;
					if (timer != null)
					{
						timer.Dispose();
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x000458BC File Offset: 0x00043ABC
		private void b(int A_1)
		{
			if (this.a == null)
			{
				this.a = new Timer();
				this.a.Tick += this.a;
			}
			this.a.Interval = A_1;
			this.a.Start();
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0004590A File Offset: 0x00043B0A
		private void a(object A_1, EventArgs A_2)
		{
			this.a.Interval = 40;
			if (this.c)
			{
				this.a(this.a() + 5);
				return;
			}
			if (this.b)
			{
				this.a(this.a() - 5);
			}
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00045946 File Offset: 0x00043B46
		public void b()
		{
			this.a = true;
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00045950 File Offset: 0x00043B50
		public JNSAY a(RibbonTab A_1)
		{
			if (this.a != null)
			{
				foreach (JNSAY jnsay in this.a)
				{
					if (jnsay.a() == A_1)
					{
						return jnsay;
					}
				}
			}
			return null;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x000459B0 File Offset: 0x00043BB0
		public void c()
		{
			if (this.a.Count > 0)
			{
				foreach (JNSAY jnsay in this.a())
				{
					if (jnsay.b)
					{
						this.a.SelectedTab = jnsay.a();
						this.a.a(jnsay);
					}
				}
			}
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00045A2C File Offset: 0x00043C2C
		public void d()
		{
			if (this.a.Count > 0)
			{
				for (int i = this.a().Count - 1; i >= 0; i--)
				{
					JNSAY jnsay = this.a()[i];
					if (jnsay.b)
					{
						this.a.SelectedTab = jnsay.a();
						this.a.a(jnsay);
					}
				}
			}
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00045A94 File Offset: 0x00043C94
		public void e(bool A_1)
		{
			int num = 0;
			if (this.a != null && this.a.Count > 0)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					JNSAY jnsay = this.a[i];
					if (jnsay.a() == this.a.SelectedTab)
					{
						num = i + 1;
						break;
					}
				}
				if (num > this.a.Count - 1)
				{
					if (!A_1)
					{
						return;
					}
					num = 0;
				}
				this.a.SelectedTab = this.a[num].a();
			}
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00045B28 File Offset: 0x00043D28
		public void f(bool A_1)
		{
			int num = 0;
			if (this.a != null && this.a.Count > 0)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					JNSAY jnsay = this.a[i];
					if (jnsay.a() == this.a.SelectedTab)
					{
						num = i - 1;
						break;
					}
				}
				if (num < 0)
				{
					if (!A_1)
					{
						return;
					}
					num = this.a.Count - 1;
				}
				this.a.SelectedTab = this.a[num].a();
			}
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00045BBC File Offset: 0x00043DBC
		public Rectangle a(RibbonContextualTab A_1)
		{
			int num = -1;
			int num2 = 0;
			if (this.a != null)
			{
				foreach (JNSAY jnsay in this.a)
				{
					if (A_1.Tabs.Contains(jnsay.a()))
					{
						if (num == -1 || jnsay.a.Left < num)
						{
							num = jnsay.a.Left;
						}
						if (jnsay.a.Right > num2)
						{
							num2 = jnsay.a.Right;
						}
					}
				}
			}
			if (num2 <= 0)
			{
				return Rectangle.Empty;
			}
			return new Rectangle(num - 2, 0, num2 - num + 5, 0);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00045C74 File Offset: 0x00043E74
		internal Rectangle a(JNSAY A_1)
		{
			Rectangle result = A_1.a;
			if (result.X < this.a.a.Right)
			{
				int width = result.Width - (this.a.a.Right - result.X);
				result.X = this.a.a.Right;
				result.Width = width;
			}
			if (result.Right > this.b.a.X)
			{
				int width2 = result.Width - (result.Right - this.b.a.X);
				result.Width = width2;
			}
			return result;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00045D24 File Offset: 0x00043F24
		public void e()
		{
			this.a = false;
			if (this.a != null && this.a != null)
			{
				this.a.Controls.Clear();
			}
			this.a = new List<JNSAY>();
			foreach (object obj in this.a.Tabs)
			{
				RibbonTab ribbonTab = (RibbonTab)obj;
				if (ribbonTab.Visible)
				{
					this.a.Add(new JNSAY(ribbonTab, this.a));
				}
			}
			foreach (RibbonContextualTab ribbonContextualTab in this.a.i())
			{
				foreach (object obj2 in ribbonContextualTab.Tabs)
				{
					RibbonTab tab = (RibbonTab)obj2;
					this.a.Add(new JNSAY(tab, this.a, true));
				}
			}
			if (this.a.g())
			{
				this.a.Add(new JNSBI(this.a));
			}
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00045E94 File Offset: 0x00044094
		public void a(Graphics A_1, Rectangle A_2, int A_3)
		{
			if (this.a)
			{
				this.e();
			}
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				this.a = Rectangle.Empty;
				this.b = Rectangle.Empty;
				return;
			}
			this.a = A_2;
			int num = A_2.Width - this.c;
			if (this.a.al())
			{
				if (this.a == null)
				{
					this.a = new JNSBD(this.a);
				}
				int num2 = this.a.w() * 3;
				Rectangle a_ = new Rectangle(A_2.Right - num2 - 1, A_2.Y + (A_2.Height - this.a.w()) / 2, num2, this.a.w());
				this.a.a(a_, 0);
				num -= num2;
			}
			else
			{
				this.a = null;
			}
			this.b = new Rectangle(A_2.X + this.c, A_2.Y, num, A_2.Height);
			if (this.a.Count == 0)
			{
				return;
			}
			JNSF textRenderer = new JNSF(!this.a.UseCompatibleTextRendering);
			int num3 = 0;
			RibbonContextualTab ribbonContextualTab = null;
			int num4 = 0;
			foreach (JNSAY jnsay in this.a)
			{
				if (jnsay.a)
				{
					jnsay.CalculateFullItemWidth(A_1, textRenderer, this.a.Font);
					num3 += jnsay.a;
					if (jnsay.a() != null && jnsay.a().d() is RibbonContextualTab)
					{
						if (ribbonContextualTab != null && jnsay.a().d() != ribbonContextualTab)
						{
							num3 += 2;
							num4 += 2;
						}
						ribbonContextualTab = (jnsay.a().d() as RibbonContextualTab);
					}
				}
			}
			int num5 = this.b.Width - num3;
			this.g = false;
			if (num5 > 0)
			{
				int num6 = num5 / this.a.Count;
				if (num6 > 11)
				{
					num6 = 11;
				}
				foreach (JNSAY jnsay2 in this.a)
				{
					jnsay2.a = num6;
				}
				if (num6 < 11)
				{
					num5 -= num6 * this.a.Count;
					for (int i = 0; i < num5; i++)
					{
						this.a[i].a++;
					}
				}
			}
			else if (num3 > this.b.Width)
			{
				num3 -= num4;
				num4 = 0;
				this.g = true;
				int num7 = (this.b.Width - this.a()) / this.a.Count;
				if (num7 < this.a.TabMinWidth)
				{
					num7 = this.a.TabMinWidth;
				}
				int j = 0;
				ArrayList arrayList = new ArrayList();
				foreach (JNSAY jnsay3 in this.a)
				{
					jnsay3.a = 0;
					if (jnsay3.a > num7)
					{
						arrayList.Add(jnsay3);
					}
					else
					{
						j += num7 - jnsay3.a;
					}
				}
				if (j > 0 && arrayList.Count > 0)
				{
					foreach (object obj in arrayList)
					{
						JNSAY jnsay4 = (JNSAY)obj;
						jnsay4.b = num7;
					}
					int num8 = j / arrayList.Count;
					while (j > 0)
					{
						for (int k = 0; k < arrayList.Count; k++)
						{
							JNSAY jnsay5 = (JNSAY)arrayList[k];
							if (jnsay5.a > jnsay5.b)
							{
								jnsay5.b++;
								j--;
								if (j <= 0)
								{
									break;
								}
							}
							else
							{
								arrayList.Remove(jnsay5);
								k--;
							}
						}
						if (arrayList.Count == 0)
						{
							j = 0;
						}
					}
				}
			}
			int num9 = this.b.X;
			ribbonContextualTab = null;
			foreach (JNSAY jnsay6 in this.a)
			{
				if (num4 > 0 && jnsay6.a() != null && jnsay6.a().d() is RibbonContextualTab)
				{
					if (ribbonContextualTab != null && jnsay6.a().d() != ribbonContextualTab)
					{
						num9 += 2;
					}
					ribbonContextualTab = (jnsay6.a().d() as RibbonContextualTab);
				}
				jnsay6.ComputeLayout(A_1, textRenderer, num9 + 2, this.b.Y + 2, jnsay6.b - 5, this.b.Height - 2);
				num9 += jnsay6.a.Width + 5;
			}
			this.b = num9 - 5;
			if (this.b.Right < num9 - 5)
			{
				this.f();
				return;
			}
			this.c = Rectangle.Empty;
			this.a.a = false;
			this.b.a = false;
			this.c(false);
			this.b(false);
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0004643C File Offset: 0x0004463C
		public void f()
		{
			int num = this.a();
			if (this.a() < 0)
			{
				int num2 = this.b.Right - this.b;
				if (num2 > this.a())
				{
					num = num2;
				}
			}
			int num3 = this.b.X + num;
			foreach (JNSAY jnsay in this.a)
			{
				jnsay.a(num3);
				num3 += jnsay.a.Width + 5;
			}
			if (this.b.Right < this.b)
			{
				this.a(this.b);
				return;
			}
			this.c = Rectangle.Empty;
			this.a.a = false;
			this.b.a = false;
			this.c(false);
			this.b(false);
			this.a();
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00046534 File Offset: 0x00044734
		private void a(Rectangle A_1)
		{
			int num = this.b.X;
			int width = this.b.Width;
			if (this.a() < 0)
			{
				this.a.a = true;
				this.a.a = new Rectangle(A_1.X + 1, A_1.Y + 1, 13, A_1.Height - 2);
				num = this.a.a.Right;
			}
			else
			{
				this.a.a = false;
				this.b(false);
				if (this.c)
				{
					this.a();
				}
			}
			if (this.a.Count > 0 && this.a[this.a.Count - 1].a.Right > A_1.Right)
			{
				this.b.a = true;
				int x = A_1.Right - 1 - 13;
				this.b.a = new Rectangle(x, A_1.Y + 1, 13, A_1.Height - 2);
				width = this.b.a.Left - num;
			}
			else
			{
				this.b.a = false;
				this.c(false);
				if (this.b)
				{
					this.a();
				}
			}
			this.c = new Rectangle(num, A_1.Y, width, A_1.Height + 1);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x0004669C File Offset: 0x0004489C
		public JNSAY a(int A_1, int A_2)
		{
			if (this.a != null)
			{
				foreach (JNSAY jnsay in this.a)
				{
					if (jnsay.a.Contains(A_1, A_2))
					{
						return jnsay;
					}
				}
			}
			return null;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00046700 File Offset: 0x00044900
		public void a(Graphics A_1, Rectangle A_2)
		{
			JNSF jnsf = new JNSF(!this.a.UseCompatibleTextRendering);
			jnsf.a(StringAlignment.Near);
			jnsf.b(StringAlignment.Center);
			if (this.a.IsEmpty)
			{
				return;
			}
			using (Brush brush = new SolidBrush(this.a.a.x))
			{
				A_1.FillRectangle(brush, this.a);
			}
			if (this.a.Dock == DockStyle.Top && this.a.k() && this.a.HandlesTitleBar && !this.a.h())
			{
				using (Pen pen = new Pen(this.a.a.av))
				{
					A_1.DrawLine(pen, this.a.X, this.a.Y, this.a.Right, this.a.Y);
				}
			}
			if (this.a.a)
			{
				this.b(A_1, this.a.a, this.a);
			}
			if (this.b.a)
			{
				this.a(A_1, this.a.a, this.b);
			}
			Region region = null;
			Region clip = A_1.Clip;
			if (!this.c.IsEmpty)
			{
				region = new Region(this.c);
				A_1.Clip = region;
			}
			Pen pen2 = null;
			Brush brush2 = null;
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSAY jnsay = this.a[i];
				if (jnsay.Selected)
				{
					jnsay.Paint(A_1, jnsf, this.a.a, this.a.Font, this.a.ForeColorDark, A_2);
				}
				else
				{
					jnsay.Paint(A_1, jnsf, this.a.a, this.a.Font, this.a.ForeColorLight, A_2);
				}
				if (this.g && i < this.a.Count - 1)
				{
					if (pen2 == null)
					{
						brush2 = new LinearGradientBrush(new Point(jnsay.a.Right + 3, jnsay.a.Top - 2), new Point(jnsay.a.Right + 3, jnsay.a.Top + 5), Color.FromArgb(80, this.a.a.dc), this.a.a.dc);
						pen2 = new Pen(brush2);
					}
					A_1.DrawLine(pen2, jnsay.a.Right + 3, this.a.Top, jnsay.a.Right + 3, this.a.Top + 5);
					using (Pen pen3 = new Pen(this.a.a.dc))
					{
						A_1.DrawLine(pen3, jnsay.a.Right + 3, jnsay.a.Top + 4, jnsay.a.Right + 3, jnsay.a.Bottom - 1);
					}
				}
			}
			if (pen2 != null)
			{
				pen2.Dispose();
				brush2.Dispose();
			}
			if (this.a.a != null && this.a.a.a != null && this.a.a.a.Count > 0)
			{
				foreach (JNSX jnsx in this.a.a.a)
				{
					Rectangle rect = new Rectangle(jnsx.a.X, this.a.Y, jnsx.a.Width, this.a.Height + 2);
					if (rect.Width > 0 && rect.Height > 0)
					{
						Brush brush3 = new LinearGradientBrush(rect, Color.FromArgb(127, this.a.a.dC), Color.Transparent, LinearGradientMode.Vertical);
						Pen pen4 = new Pen(brush3);
						if (jnsx.a)
						{
							Rectangle rectangle = jnsx.a;
							if (this.a.j())
							{
								rectangle.Offset(-this.a.a.a().Width, 0);
							}
							if (jnsx.a)
							{
								A_1.DrawLine(pen4, rectangle.X, this.a.Y, rectangle.X, this.a.Bottom - 1);
							}
							if (rectangle.Width == jnsx.a.Width)
							{
								A_1.DrawLine(pen4, rectangle.Right - 1, this.a.Y, rectangle.Right - 1, this.a.Bottom - 1);
							}
						}
						brush3.Dispose();
						pen4.Dispose();
					}
				}
			}
			if (region != null)
			{
				A_1.Clip = clip;
				region.Dispose();
			}
			if (this.a != null)
			{
				this.a.a(A_1);
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00046CA8 File Offset: 0x00044EA8
		private void a(Graphics A_1, JNSDG A_2, JNSC A_3)
		{
			Rectangle rectangle = A_3.a;
			if (rectangle.Height <= 0 || rectangle.Width <= 0)
			{
				return;
			}
			rectangle.Height--;
			rectangle.Width--;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(rectangle.X, rectangle.Y, rectangle.Right - 4, rectangle.Y);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(rectangle.Right - 1, rectangle.Y + 4, rectangle.Right - 1, rectangle.Bottom - 4);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Bottom - 7, 6, 6, 90f, -90f);
			graphicsPath.AddLine(rectangle.Right - 4, rectangle.Bottom - 1, rectangle.X, rectangle.Bottom - 1);
			graphicsPath.AddLine(rectangle.X, rectangle.Bottom - 1, rectangle.X, rectangle.Y);
			Region clip = A_1.Clip;
			Region region = new Region(graphicsPath);
			A_1.Clip = region;
			Rectangle rect = rectangle;
			rect.Height = (int)((double)rectangle.Height * 0.35);
			Rectangle rect2 = new Rectangle(rectangle.X, rect.Bottom, rectangle.Width, rectangle.Height - rect.Height);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			if (A_3.Pushed && A_3.Hot)
			{
				JNSBL.a(A_1, rectangle, A_2, true);
			}
			else if (A_3.Hot)
			{
				JNSBL.e(A_1, rectangle, A_2, true);
			}
			else
			{
				using (Brush brush = new LinearGradientBrush(rect, A_2.dy, A_2.dz, LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush, rect);
				}
				using (Brush brush2 = new LinearGradientBrush(rect2, A_2.dA, A_2.dB, LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush2, rect2);
				}
			}
			A_1.Clip = clip;
			region.Dispose();
			Rectangle rect3 = rectangle;
			rect3.Height = this.a.s().Height;
			if (rect3.Height == 0)
			{
				rect3.Height = 69;
			}
			Brush brush3 = new LinearGradientBrush(rectangle, Color.FromArgb(10, Color.White), A_2.E, LinearGradientMode.Vertical);
			Pen pen = new Pen(brush3);
			A_1.DrawLine(pen, rectangle.X + 1, rectangle.Y + 1, rectangle.Right - 3, rectangle.Y + 1);
			A_1.DrawLine(pen, rectangle.Right - 2, rectangle.Y + 3, rectangle.Right - 2, rectangle.Bottom - 3);
			A_1.DrawLine(pen, rectangle.Right - 3, rectangle.Bottom - 2, rectangle.X + 1, rectangle.Bottom - 2);
			if (!A_3.Hot)
			{
				A_1.DrawLine(Pens.White, rectangle.X + 1, rectangle.Bottom - 2, rectangle.X + 1, rectangle.Y + 1);
			}
			Brush brush4 = new LinearGradientBrush(rect3, A_2.du, A_2.dv, LinearGradientMode.Vertical);
			Pen pen2 = new Pen(brush4);
			A_1.DrawLine(pen2, rectangle.X, rectangle.Y, rectangle.Right - 4, rectangle.Y);
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			A_1.DrawArc(pen2, rectangle.Right - 7, rectangle.Y, 6, 6, -90, 90);
			A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 4);
			A_1.DrawArc(pen2, rectangle.Right - 7, rectangle.Bottom - 7, 6, 6, 90, -90);
			A_1.SmoothingMode = smoothingMode;
			Brush brush5 = new LinearGradientBrush(rectangle, A_2.S, A_2.dv, LinearGradientMode.Vertical);
			Pen pen3 = new Pen(brush5);
			A_1.DrawLine(pen3, rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X, rectangle.Bottom - 1);
			A_1.DrawLine(pen3, rectangle.X, rectangle.Bottom - 2, rectangle.X, rectangle.Y + 1);
			Pen pen4 = new Pen(Color.FromArgb(130, A_2.dv));
			A_1.DrawLine(pen4, rectangle.X, rectangle.Bottom, rectangle.Right - 5, rectangle.Bottom);
			A_1.DrawArc(pen4, rectangle.Right - 7, rectangle.Bottom - 6, 6, 6, 90, -90);
			pen4.Dispose();
			pen4 = new Pen(Color.FromArgb(50, A_2.dv));
			A_1.DrawLine(pen4, rectangle.X, rectangle.Bottom + 1, rectangle.Right - 5, rectangle.Bottom + 1);
			A_1.DrawArc(pen4, rectangle.Right - 7, rectangle.Bottom - 5, 6, 6, 90, -90);
			Brush brush6 = new LinearGradientBrush(new Point(rectangle.Right, rectangle.Y + 4), new Point(rectangle.Right, rectangle.Bottom - 3), Color.FromArgb(50, A_2.dv), Color.FromArgb(80, A_2.dv));
			pen4.Dispose();
			pen4 = new Pen(brush6);
			A_1.DrawLine(pen4, rectangle.Right, rectangle.Y + 4, rectangle.Right, rectangle.Bottom - 3);
			A_1.SmoothingMode = smoothingMode;
			Rectangle rect4 = new Rectangle(A_3.a.X + (A_3.a.Width - 3) / 2, A_3.a.Y + (A_3.a.Height - 5) / 2, 3, 5);
			Color dw = A_2.dw;
			Color dx = A_2.dx;
			rect4.X--;
			Brush brush7 = new LinearGradientBrush(rect4, dx, dw, LinearGradientMode.Horizontal);
			rect4.X++;
			Pen pen5 = new Pen(brush7);
			A_1.DrawLine(pen5, rect4.X, rect4.Y, rect4.X, rect4.Y + 4);
			A_1.DrawLine(pen5, rect4.X + 1, rect4.Y + 1, rect4.X + 1, rect4.Y + 3);
			A_1.DrawLine(pen5, (float)(rect4.X + 2), (float)(rect4.Y + 2), (float)(rect4.X + 2), (float)rect4.Y + 2.5f);
			pen.Dispose();
			pen2.Dispose();
			pen3.Dispose();
			brush3.Dispose();
			brush4.Dispose();
			brush5.Dispose();
			pen4.Dispose();
			brush6.Dispose();
			pen5.Dispose();
			brush7.Dispose();
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x000473C8 File Offset: 0x000455C8
		private void b(Graphics A_1, JNSDG A_2, JNSC A_3)
		{
			Rectangle rectangle = A_3.a;
			if (rectangle.Height <= 0 || rectangle.Width <= 0)
			{
				return;
			}
			rectangle.Height--;
			rectangle.Width--;
			rectangle.X++;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(rectangle.Right - 1, rectangle.Y, rectangle.X + 3, rectangle.Y);
			graphicsPath.AddArc(rectangle.X, rectangle.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(rectangle.X, rectangle.Y + 3, rectangle.X, rectangle.Bottom - 4);
			graphicsPath.AddArc(rectangle.X, rectangle.Bottom - 7, 6, 6, 180f, -90f);
			graphicsPath.AddLine(rectangle.X + 3, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Bottom - 1);
			graphicsPath.AddLine(rectangle.Right - 1, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Y);
			Region clip = A_1.Clip;
			Region region = new Region(graphicsPath);
			A_1.Clip = region;
			Rectangle rect = rectangle;
			rect.Height = (int)((double)rectangle.Height * 0.35);
			Rectangle rect2 = new Rectangle(rectangle.X, rect.Bottom, rectangle.Width, rectangle.Height - rect.Height);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			if (A_3.Pushed && A_3.Hot)
			{
				JNSBL.a(A_1, rectangle, A_2, true);
			}
			else if (A_3.Hot)
			{
				JNSBL.e(A_1, rectangle, A_2, true);
			}
			else
			{
				using (Brush brush = new LinearGradientBrush(rect, A_2.dy, A_2.dz, LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush, rect);
				}
				rect2.Y--;
				using (Brush brush2 = new LinearGradientBrush(rect2, A_2.dA, A_2.dB, LinearGradientMode.Vertical))
				{
					rect2.Y++;
					A_1.FillRectangle(brush2, rect2);
				}
			}
			A_1.Clip = clip;
			region.Dispose();
			Rectangle rect3 = rectangle;
			rect3.Height = this.a.s().Height;
			if (rect3.Height == 0)
			{
				rect3.Height = 69;
			}
			Brush brush3 = new LinearGradientBrush(rectangle, Color.FromArgb(10, Color.White), A_2.E, LinearGradientMode.Vertical);
			Pen pen = new Pen(brush3);
			A_1.DrawLine(pen, rectangle.X + 3, rectangle.Y + 1, rectangle.Right - 1, rectangle.Y + 1);
			A_1.DrawLine(pen, rectangle.X + 1, rectangle.Y + 3, rectangle.X + 1, rectangle.Bottom - 3);
			A_1.DrawLine(pen, rectangle.X + 3, rectangle.Bottom - 2, rectangle.Right - 1, rectangle.Bottom - 2);
			if (!A_3.Hot)
			{
				A_1.DrawLine(Pens.White, rectangle.Right - 2, rectangle.Bottom - 2, rectangle.Right - 2, rectangle.Y + 1);
			}
			Brush brush4 = new LinearGradientBrush(rect3, A_2.du, A_2.dv, LinearGradientMode.Vertical);
			Pen pen2 = new Pen(brush4);
			A_1.DrawLine(pen2, rectangle.X + 3, rectangle.Y, rectangle.Right - 1, rectangle.Y);
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			A_1.DrawArc(pen2, rectangle.X, rectangle.Y, 6, 6, -180, 90);
			A_1.DrawLine(pen2, rectangle.X, rectangle.Y + 2, rectangle.X, rectangle.Bottom - 4);
			A_1.DrawArc(pen2, rectangle.X, rectangle.Bottom - 7, 6, 6, 180, -90);
			A_1.SmoothingMode = smoothingMode;
			Brush brush5 = new LinearGradientBrush(rectangle, A_2.S, A_2.dv, LinearGradientMode.Vertical);
			Pen pen3 = new Pen(brush5);
			A_1.DrawLine(pen3, rectangle.X + 2, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Bottom - 1);
			A_1.DrawLine(pen3, rectangle.Right - 1, rectangle.Bottom - 2, rectangle.Right - 1, rectangle.Y + 1);
			Pen pen4 = new Pen(Color.FromArgb(130, A_2.dv));
			A_1.DrawLine(pen4, rectangle.X + 4, rectangle.Bottom, rectangle.Right - 1, rectangle.Bottom);
			A_1.DrawArc(pen4, rectangle.X, rectangle.Bottom - 6, 6, 6, 180, -90);
			pen4.Dispose();
			pen4 = new Pen(Color.FromArgb(50, A_2.dv));
			A_1.DrawLine(pen4, rectangle.X + 3, rectangle.Bottom + 1, rectangle.Right - 1, rectangle.Bottom + 1);
			A_1.DrawArc(pen4, rectangle.X - 1, rectangle.Bottom - 6, 6, 6, 180, -90);
			Brush brush6 = new LinearGradientBrush(new Point(rectangle.X - 1, rectangle.Y + 4), new Point(rectangle.X - 1, rectangle.Bottom - 3), Color.FromArgb(50, A_2.dv), Color.FromArgb(80, A_2.dv));
			pen4.Dispose();
			pen4 = new Pen(brush6);
			A_1.DrawLine(pen4, rectangle.X - 1, rectangle.Y + 4, rectangle.X - 1, rectangle.Bottom - 4);
			A_1.SmoothingMode = smoothingMode;
			Rectangle rect4 = new Rectangle(A_3.a.X + (A_3.a.Width - 3) / 2, A_3.a.Y + (A_3.a.Height - 5) / 2, 3, 5);
			Color dw = A_2.dw;
			Color dx = A_2.dx;
			rect4.X--;
			Brush brush7 = new LinearGradientBrush(rect4, dw, dx, LinearGradientMode.Horizontal);
			rect4.X++;
			Pen pen5 = new Pen(brush7);
			A_1.DrawLine(pen5, rect4.X + 2, rect4.Y, rect4.X + 2, rect4.Y + 4);
			A_1.DrawLine(pen5, rect4.X + 1, rect4.Y + 1, rect4.X + 1, rect4.Y + 3);
			A_1.DrawLine(pen5, (float)rect4.X, (float)(rect4.Y + 2), (float)rect4.X, (float)rect4.Y + 2.5f);
			pen4.Dispose();
			brush6.Dispose();
			brush7.Dispose();
			pen5.Dispose();
			pen.Dispose();
			pen2.Dispose();
			pen3.Dispose();
			brush3.Dispose();
			brush4.Dispose();
			brush5.Dispose();
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00047B30 File Offset: 0x00045D30
		public HitTest a(int A_1, int A_2)
		{
			if (this.b.a && this.b.a.Contains(A_1, A_2))
			{
				return HitTest.TabScrollButton;
			}
			if (this.a.a && this.a.a.Contains(A_1, A_2))
			{
				return HitTest.TabScrollButton;
			}
			JNSAY jnsay = this.a(A_1, A_2);
			if (jnsay != null)
			{
				return HitTest.RibbonTab;
			}
			return HitTest.None;
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00047B94 File Offset: 0x00045D94
		public bool a(MouseEventArgs A_1)
		{
			if (A_1.Button == MouseButtons.Left)
			{
				if (this.a != null && this.a.b(A_1))
				{
					this.f = true;
					return true;
				}
				if (this.b.a && this.b.a.Contains(A_1.X, A_1.Y))
				{
					this.d(true);
					this.f = true;
					return true;
				}
				if (this.a.a && this.a.a.Contains(A_1.X, A_1.Y))
				{
					this.a(true);
					this.f = true;
					return true;
				}
			}
			JNSAY jnsay = this.a(A_1.X, A_1.Y);
			if (jnsay != null)
			{
				this.f = true;
				this.b = jnsay;
				if (A_1.Button == MouseButtons.Left && jnsay.a() != null && jnsay.a().Enabled)
				{
					if (this.a.a == jnsay)
					{
						this.a.w = true;
					}
					else
					{
						this.a.w = false;
						if (jnsay.a() == this.a.SelectedTab)
						{
							this.a.a = jnsay;
						}
						else
						{
							this.a.a = null;
						}
					}
					bool flag = jnsay.a() == this.a.SelectedTab;
					this.a.SelectedTab = jnsay.a();
					if (this.a.Minimized)
					{
						this.a(null);
						if (this.a.d() != null && this.a.d() is JNSAZ)
						{
							if (flag)
							{
								this.a.a(null);
							}
							else
							{
								this.a.a.a();
							}
						}
						else
						{
							this.h();
						}
					}
				}
			}
			if (this.a.Contains(A_1.X, A_1.Y))
			{
				this.f = true;
				return true;
			}
			return false;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00047D94 File Offset: 0x00045F94
		public bool b(MouseEventArgs A_1)
		{
			if (this.f && this.a != null)
			{
				this.d(false);
				this.a(false);
				this.f = false;
				if (this.a != null)
				{
					this.a.a(A_1);
				}
				JNSAY jnsay = this.a(A_1.X, A_1.Y);
				if (A_1.Button == MouseButtons.Right && jnsay == this.b)
				{
					this.a.a(null, false);
				}
				if (jnsay != null)
				{
					jnsay.OnMouseUp(A_1);
				}
				this.b = null;
				return true;
			}
			return false;
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00047E28 File Offset: 0x00046028
		public bool c(MouseEventArgs A_1)
		{
			if (!this.a.Contains(A_1.X, A_1.Y))
			{
				this.a(null);
				this.b(false);
				this.c(false);
				if (this.a != null)
				{
					this.a.a(null);
				}
				return false;
			}
			if (this.a != null && this.a.c(A_1))
			{
				return true;
			}
			if (this.b.a)
			{
				Rectangle rectangle = this.b.a;
				rectangle.Inflate(1, 1);
				if (rectangle.Contains(A_1.X, A_1.Y))
				{
					this.a(null);
					this.c(true);
					return true;
				}
				this.c(false);
			}
			if (this.a.a)
			{
				Rectangle rectangle2 = this.a.a;
				rectangle2.Inflate(1, 1);
				if (rectangle2.Contains(A_1.X, A_1.Y))
				{
					this.a(null);
					this.b(true);
					return true;
				}
				this.b(false);
			}
			JNSAY jnsay = this.a(A_1.X, A_1.Y);
			if (jnsay != null && jnsay.a() != null && !jnsay.a().Enabled)
			{
				jnsay = null;
			}
			this.a(jnsay);
			return true;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00047F65 File Offset: 0x00046165
		public void g()
		{
			if (this.a != null)
			{
				this.a.a(null);
			}
			this.a(null);
			this.c(false);
			this.b(false);
			this.a();
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00047F98 File Offset: 0x00046198
		internal void h()
		{
			this.a.d(true);
			JNSAZ jnsaz = new JNSAZ(this.a);
			jnsaz.a(this.a.PointToScreen(new Point(this.a.X, this.a.Bottom)));
			this.a.d(false);
		}

		// Token: 0x040005D1 RID: 1489
		private const int _Deleted;

		// Token: 0x040005D2 RID: 1490
		private Ribbon a;

		// Token: 0x040005D3 RID: 1491
		internal IList<JNSAY> a;

		// Token: 0x040005D4 RID: 1492
		private int a;

		// Token: 0x040005D5 RID: 1493
		private JNSC a;

		// Token: 0x040005D6 RID: 1494
		private JNSC b;

		// Token: 0x040005D7 RID: 1495
		private bool a;

		// Token: 0x040005D8 RID: 1496
		private Timer a;

		// Token: 0x040005D9 RID: 1497
		private bool b;

		// Token: 0x040005DA RID: 1498
		private bool c;

		// Token: 0x040005DB RID: 1499
		private bool d;

		// Token: 0x040005DC RID: 1500
		private bool e;

		// Token: 0x040005DD RID: 1501
		public Rectangle a;

		// Token: 0x040005DE RID: 1502
		private Rectangle b;

		// Token: 0x040005DF RID: 1503
		private int b;

		// Token: 0x040005E0 RID: 1504
		private bool f;

		// Token: 0x040005E1 RID: 1505
		private Rectangle c;

		// Token: 0x040005E2 RID: 1506
		private int c = 48;

		// Token: 0x040005E3 RID: 1507
		private JNSAY a;

		// Token: 0x040005E4 RID: 1508
		private JNSAY b;

		// Token: 0x040005E5 RID: 1509
		private JNSBD a;

		// Token: 0x040005E6 RID: 1510
		private bool g;
	}
}
