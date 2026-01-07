using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200003A RID: 58
	internal class JNSCM
	{
		// Token: 0x0600077C RID: 1916 RVA: 0x0003362F File Offset: 0x0003182F
		public JNSCM(Ribbon ribbon, JNSAG itemOwner)
		{
			this.a = ribbon;
			this.a = itemOwner;
			this.a = true;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00033654 File Offset: 0x00031854
		internal int a()
		{
			return this.a;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0003365C File Offset: 0x0003185C
		internal void a(int A_1)
		{
			if (A_1 > 0)
			{
				A_1 = 0;
			}
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a.SelectedTab != null)
				{
					this.a.SelectedTab.e = this.a;
				}
				this.c();
				this.a.Invalidate();
			}
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x000336B4 File Offset: 0x000318B4
		public int b()
		{
			return this.b;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x000336BC File Offset: 0x000318BC
		public bool a()
		{
			return this.b != null || this.c != null;
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x000336D3 File Offset: 0x000318D3
		internal JNSC a()
		{
			return this.a;
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x000336DC File Offset: 0x000318DC
		internal void a(JNSC A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Hot = false;
					this.a(this.a.a);
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a(null);
					this.a.Hot = true;
					this.a(this.a.a);
				}
			}
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0003374A File Offset: 0x0003194A
		internal JNSCE a()
		{
			return this.a;
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00033754 File Offset: 0x00031954
		internal void a(JNSCE A_1)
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
					this.a(null);
				}
			}
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x000337A0 File Offset: 0x000319A0
		internal void a(Rectangle A_1)
		{
			if (this.a != null)
			{
				this.a.Invalidate(A_1);
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000337B6 File Offset: 0x000319B6
		internal void a()
		{
			this.a = true;
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000337C0 File Offset: 0x000319C0
		internal void a(Gallery A_1, GalleryItem A_2)
		{
			if (this.a == null)
			{
				return;
			}
			JNSBT jnsbt = null;
			foreach (JNSCE jnsce in this.a)
			{
				foreach (JNSD jnsd in jnsce.a)
				{
					if (jnsd.CommandType == CommandType.Gallery && jnsd.a() == A_1)
					{
						jnsbt = (jnsd as JNSBT);
						break;
					}
				}
			}
			if (jnsbt != null)
			{
				jnsbt.a(A_2);
			}
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00033874 File Offset: 0x00031A74
		public HitTest a(int A_1, int A_2)
		{
			if (!this.a.Contains(A_1, A_2))
			{
				return HitTest.None;
			}
			if (this.b != null && this.b.a.Contains(A_1, A_2))
			{
				return HitTest.RibbonScrollButton;
			}
			if (this.c != null && this.c.a.Contains(A_1, A_2))
			{
				return HitTest.RibbonScrollButton;
			}
			JNSCE jnsce = this.a(A_1, A_2);
			if (jnsce != null)
			{
				return HitTest.Command;
			}
			return HitTest.RibbonBackground;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x000338E0 File Offset: 0x00031AE0
		internal CommandBase a(int A_1, int A_2)
		{
			if (this.a.Contains(A_1, A_2))
			{
				if (this.b != null && this.b.a.Contains(A_1, A_2))
				{
					return null;
				}
				if (this.c != null && this.c.a.Contains(A_1, A_2))
				{
					return null;
				}
				JNSCE jnsce = this.a(A_1, A_2);
				if (jnsce != null)
				{
					CommandBase commandAt = ((JNSAF)jnsce).GetCommandAt(A_1, A_2);
					if (commandAt != null)
					{
						return commandAt;
					}
					if (jnsce.a(A_1, A_2) != null)
					{
						return null;
					}
					return jnsce.a();
				}
			}
			return null;
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00033968 File Offset: 0x00031B68
		internal JNSD a(CommandBase A_1)
		{
			if (this.a != null)
			{
				foreach (JNSCE jnsce in this.a)
				{
					if (jnsce.a() == A_1)
					{
						return jnsce;
					}
					JNSD commandLayoutItem = ((JNSAF)jnsce).GetCommandLayoutItem(A_1);
					if (commandLayoutItem != null)
					{
						return commandLayoutItem;
					}
				}
			}
			return null;
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x000339D8 File Offset: 0x00031BD8
		private JNSCE a(JNSD A_1)
		{
			for (JNSD jnsd = A_1.a; jnsd != null; jnsd = jnsd.a)
			{
				if (jnsd is JNSCE)
				{
					return jnsd as JNSCE;
				}
			}
			return null;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00033A08 File Offset: 0x00031C08
		public bool b()
		{
			foreach (JNSAF jnsaf in this.a)
			{
				if (jnsaf.MoveDown(null))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00033A60 File Offset: 0x00031C60
		public bool c()
		{
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				JNSCE jnsce = this.a[i];
				if (jnsce.a != null)
				{
					this.a.a(jnsce.a);
					return true;
				}
				if (((JNSAF)jnsce).SelectLastItem())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00033AB8 File Offset: 0x00031CB8
		public void a(JNSD A_1)
		{
			if (A_1 != null)
			{
				if (A_1 is JNSBA)
				{
					JNSCE item = (JNSCE)A_1.a;
					int num = this.a.IndexOf(item);
					for (int i = num - 1; i >= 0; i--)
					{
						JNSCE jnsce = this.a[i];
						if (jnsce.a != null)
						{
							this.a.a(jnsce.a);
							return;
						}
					}
					for (int j = this.a.Count - 1; j >= 0; j--)
					{
						JNSCE jnsce2 = this.a[j];
						if (jnsce2.a != null)
						{
							this.a.a(jnsce2.a);
							return;
						}
					}
					return;
				}
				if (A_1.a is JNSAF && !((JNSAF)A_1.a).MoveLeft(A_1))
				{
					JNSCE item2 = this.a(A_1);
					int num2 = this.a.IndexOf(item2);
					for (int k = num2 - 1; k >= 0; k--)
					{
						JNSCE jnsce3 = this.a[k];
						if (((JNSAF)jnsce3).MoveLeft(null))
						{
							return;
						}
					}
					for (int l = this.a.Count - 1; l >= 0; l--)
					{
						JNSCE jnsce4 = this.a[l];
						if (((JNSAF)jnsce4).MoveLeft(null))
						{
							return;
						}
					}
				}
			}
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00033C10 File Offset: 0x00031E10
		public bool a(JNSD A_1)
		{
			if (A_1 != null)
			{
				if (A_1 is JNSBA)
				{
					JNSCE jnsce = (JNSCE)A_1.a;
					if (((JNSAF)jnsce).SelectLastItem())
					{
						return true;
					}
					int num = this.a.IndexOf(jnsce);
					for (int i = num - 1; i >= 0; i--)
					{
						JNSCE jnsce2 = this.a[i];
						if (jnsce2.a != null)
						{
							this.a.a(jnsce2.a);
							return true;
						}
						if (((JNSAF)jnsce2).MovePrevious(null))
						{
							return true;
						}
					}
				}
				else if (A_1.a is JNSAF)
				{
					if (((JNSAF)A_1.a).MovePrevious(A_1))
					{
						return true;
					}
					JNSCE item = this.a(A_1);
					int num2 = this.a.IndexOf(item);
					for (int j = num2 - 1; j >= 0; j--)
					{
						JNSCE jnsce3 = this.a[j];
						if (((JNSAF)jnsce3).MovePrevious(null))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00033D00 File Offset: 0x00031F00
		public bool b(JNSD A_1)
		{
			if (A_1 != null)
			{
				if (A_1 is JNSBA)
				{
					JNSCE item = (JNSCE)A_1.a;
					int num = this.a.IndexOf(item);
					for (int i = num + 1; i < this.a.Count; i++)
					{
						JNSCE jnsce = this.a[i];
						if (((JNSAF)jnsce).MoveNext(null))
						{
							return true;
						}
					}
				}
				else if (A_1.a is JNSAF)
				{
					if (((JNSAF)A_1.a).MoveNext(A_1))
					{
						return true;
					}
					JNSCE jnsce2 = this.a(A_1);
					if (jnsce2.a != null)
					{
						this.a.a(jnsce2.a);
						return true;
					}
					int num2 = this.a.IndexOf(jnsce2);
					for (int j = num2 + 1; j < this.a.Count; j++)
					{
						JNSCE jnsce3 = this.a[j];
						if (((JNSAF)jnsce3).MoveNext(null))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00033E04 File Offset: 0x00032004
		public void b(JNSD A_1)
		{
			if (A_1 != null)
			{
				if (A_1 is JNSBA)
				{
					JNSCE item = (JNSCE)A_1.a;
					int num = this.a.IndexOf(item);
					for (int i = num + 1; i < this.a.Count; i++)
					{
						JNSCE jnsce = this.a[i];
						if (jnsce.a != null)
						{
							this.a.a(jnsce.a);
							return;
						}
					}
					for (int j = 0; j < this.a.Count; j++)
					{
						JNSCE jnsce2 = this.a[j];
						if (jnsce2.a != null)
						{
							this.a.a(jnsce2.a);
							return;
						}
					}
					return;
				}
				if (A_1.a is JNSAF && !((JNSAF)A_1.a).MoveRight(A_1))
				{
					JNSCE item2 = this.a(A_1);
					int num2 = this.a.IndexOf(item2);
					for (int k = num2 + 1; k < this.a.Count; k++)
					{
						JNSCE jnsce3 = this.a[k];
						if (((JNSAF)jnsce3).MoveRight(null))
						{
							return;
						}
					}
					for (int l = 0; l < this.a.Count; l++)
					{
						JNSCE jnsce4 = this.a[l];
						if (((JNSAF)jnsce4).MoveRight(null))
						{
							return;
						}
					}
				}
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00033F70 File Offset: 0x00032170
		public void c(JNSD A_1)
		{
			if (A_1 is JNSAY)
			{
				A_1 = null;
			}
			foreach (JNSAF jnsaf in this.a)
			{
				if (jnsaf.MoveDown(A_1))
				{
					break;
				}
			}
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00033FCC File Offset: 0x000321CC
		public bool c(JNSD A_1)
		{
			if (A_1 is JNSAY)
			{
				A_1 = null;
			}
			foreach (JNSAF jnsaf in this.a)
			{
				if (jnsaf.MoveUp(A_1))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00034030 File Offset: 0x00032230
		public void b()
		{
			this.a = false;
			if (this.a != null)
			{
				this.a.ParentControl.Controls.Clear();
			}
			this.a = new List<JNSCE>();
			if (this.a.SelectedTab != null)
			{
				foreach (object obj in this.a.SelectedTab.Groups)
				{
					RibbonGroup ribbonGroup = (RibbonGroup)obj;
					if (ribbonGroup.Visible)
					{
						JNSCE item = new JNSCE(ribbonGroup, this.a, this.a);
						this.a.Add(item);
					}
				}
				if (this.a.g())
				{
					JNSCF item2 = new JNSCF(this.a, this.a);
					this.a.Add(item2);
				}
			}
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00034120 File Offset: 0x00032320
		public void a(Graphics A_1, Rectangle A_2)
		{
			long num = DateTime.Now.Ticks;
			if (!this.a && (A_2.Width == 0 || A_2.Height == 0) && this.a.QuickAccessPosition == QuickAccessPosition.AboveRibbon)
			{
				this.a.ParentControl.Controls.Clear();
				this.a = true;
				return;
			}
			if (this.a)
			{
				this.b();
			}
			this.a = A_2;
			A_2.Inflate(-3, -3);
			A_2.Height -= 2;
			this.b = A_2;
			if (this.b.Height > 0)
			{
				JNSF jnsf = new JNSF(!this.a.UseCompatibleTextRendering);
				this.b = 0;
				foreach (JNSCE jnsce in this.a)
				{
					jnsce.CalculateFullItemWidth(A_1, jnsf, this.a.Font);
					this.b += jnsce.a;
				}
				this.b += (this.a.Count - 1) * 2;
				this.a(A_1, jnsf, this.a());
			}
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00034280 File Offset: 0x00032480
		private void c()
		{
			Graphics graphics = this.a.CreateGraphics();
			JNSF a_ = new JNSF(!this.a.UseCompatibleTextRendering);
			this.a(graphics, a_, this.a());
			graphics.Dispose();
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x000342C4 File Offset: 0x000324C4
		public bool a(Graphics A_1, JNSF A_2)
		{
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				JNSCE jnsce = this.a[i];
				if (jnsce.b != null && jnsce.b.Count > 0)
				{
					for (int j = jnsce.b.Count - 1; j >= 0; j--)
					{
						JNSCT jnsct = jnsce.b[j];
						if (jnsct.a(false))
						{
							this.b -= jnsce.a;
							jnsct.a();
							jnsce.a(A_1, A_2, this.a.Font);
							this.b += jnsce.a;
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00034384 File Offset: 0x00032584
		private void a(Graphics A_1, JNSF A_2, int A_3)
		{
			if (this.b > this.b.Width)
			{
				if (this.a(A_1, A_2))
				{
					this.a(A_1, A_2, A_3);
					return;
				}
				if (this.a(A_1, this.b, this.b.Width))
				{
					this.b = 0;
					foreach (JNSCE jnsce in this.a)
					{
						this.b += jnsce.a;
					}
					this.b += (this.a.Count - 1) * 2;
				}
			}
			if (this.b > this.b.Width)
			{
				if (!this.a(A_1, A_2, this.b.Width, false))
				{
					this.d();
				}
				else
				{
					this.b = 0;
					foreach (JNSCE jnsce2 in this.a)
					{
						this.b += jnsce2.a;
					}
					this.b = null;
					this.c = null;
				}
			}
			else
			{
				this.b = null;
				this.c = null;
			}
			int num = this.b.Left + A_3;
			int top = this.b.Top;
			foreach (JNSCE jnsce3 in this.a)
			{
				jnsce3.ComputeLayout(A_1, A_2, num, top, jnsce3.a, this.b.Height);
				num += jnsce3.a.Width + 2;
			}
			this.b = num - A_3;
			if (A_3 < 0 && A_3 + this.b < this.a.Right - 2)
			{
				int num2 = this.a.Right - 2 - this.b;
				if (num2 > 0)
				{
					num2 = 0;
				}
				this.a(A_1, A_2, num2);
			}
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x000345BC File Offset: 0x000327BC
		private void d()
		{
			if (this.d)
			{
				return;
			}
			if (this.a() < 0)
			{
				this.b = new JNSC();
				this.b.a = new Rectangle(this.a.X - 1, this.a.Y, 13, this.a.Height - 2);
			}
			else
			{
				this.b = null;
			}
			if (this.b + this.a() > this.a.Right - 2)
			{
				this.c = new JNSC();
				this.c.a = new Rectangle(this.a.Right - 12, this.a.Y, 13, this.a.Height - 2);
				return;
			}
			this.c = null;
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00034690 File Offset: 0x00032890
		public bool a(Graphics A_1, int A_2, int A_3)
		{
			bool result = false;
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				JNSCE jnsce = this.a[i];
				if (jnsce.a > jnsce.d && jnsce.a > jnsce.c)
				{
					result = true;
					int num = jnsce.a - jnsce.d;
					if (num > A_2 - A_3)
					{
						num = A_2 - A_3;
					}
					jnsce.a -= num;
					if (jnsce.a < jnsce.c)
					{
						int num2 = jnsce.c - jnsce.a;
						jnsce.a = jnsce.c;
						num -= num2;
					}
					jnsce.b = jnsce.a;
					jnsce.a = jnsce.a;
					A_2 -= num;
					if (A_2 == A_3)
					{
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00034764 File Offset: 0x00032964
		private bool a(Graphics A_1, JNSF A_2, int A_3, bool A_4)
		{
			bool flag = false;
			if (this.a.p())
			{
				return false;
			}
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				JNSCE jnsce = this.a[i];
				if (jnsce.a(true) || (A_4 && !jnsce.a))
				{
					jnsce.a(A_1, A_2, A_4, this.a.Font);
					flag = true;
					break;
				}
			}
			if (flag)
			{
				int num = 0;
				foreach (JNSCE jnsce2 in this.a)
				{
					num += jnsce2.a;
				}
				num += (this.a.Count - 1) * 2;
				return num <= A_3 || this.a(A_1, A_2, A_3, A_4);
			}
			return !A_4 && this.a(A_1, A_2, A_3, true);
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00034858 File Offset: 0x00032A58
		private void e()
		{
			this.c = 50;
			this.c = true;
			this.d = true;
			this.b = null;
			if (this.a == null)
			{
				this.a = new Timer();
				this.a.Interval = this.c;
				this.a.Tick += this.a;
			}
			this.a.Start();
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x000348C8 File Offset: 0x00032AC8
		private void f()
		{
			this.c = 50;
			this.c = false;
			this.d = true;
			this.c = null;
			if (this.a == null)
			{
				this.a = new Timer();
				this.a.Interval = this.c;
				this.a.Tick += this.a;
			}
			this.a.Start();
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00034938 File Offset: 0x00032B38
		public void b(Graphics A_1, Rectangle A_2)
		{
			if (this.a.Width <= 0 || this.a.Height <= 0)
			{
				return;
			}
			GraphicsPath path = this.a(A_1);
			Region region = new Region(path);
			Rectangle rect = this.a;
			rect.Inflate(-1, -1);
			region = new Region(rect);
			Region clip = A_1.Clip;
			A_1.Clip = region;
			if (this.a != null)
			{
				JNSF jnsf = new JNSF(!this.a.UseCompatibleTextRendering);
				jnsf.b(StringAlignment.Center);
				foreach (JNSCE jnsce in this.a)
				{
					Rectangle rectangle = Rectangle.Intersect(jnsce.a, A_2);
					if (rectangle.Width > 0 && rectangle.Height > 0)
					{
						jnsce.Paint(A_1, jnsf, this.a.a, this.a.Font, this.a.ForeColorLight, A_2);
					}
				}
			}
			A_1.Clip = clip;
			region.Dispose();
			if (this.b != null)
			{
				this.a(A_1, this.a.a, this.b);
			}
			if (this.c != null)
			{
				this.b(A_1, this.a.a, this.c);
			}
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00034A9C File Offset: 0x00032C9C
		private void a(Graphics A_1, JNSDG A_2, JNSC A_3)
		{
			Rectangle rectangle = A_3.a;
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
			rect.Height = (int)((double)rectangle.Height * 0.2);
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

		// Token: 0x060007A0 RID: 1952 RVA: 0x000351EC File Offset: 0x000333EC
		private void b(Graphics A_1, JNSDG A_2, JNSC A_3)
		{
			Rectangle rectangle = A_3.a;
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
			rect.Height = (int)((double)rectangle.Height * 0.2);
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

		// Token: 0x060007A1 RID: 1953 RVA: 0x000358F8 File Offset: 0x00033AF8
		private GraphicsPath a(Graphics A_1)
		{
			Rectangle rectangle = this.a;
			rectangle.Height -= 2;
			Rectangle a_ = rectangle;
			a_.Inflate(-1, -1);
			JNSAY jnsay = null;
			if (!this.a.Minimized)
			{
				jnsay = this.a.a.a(this.a.SelectedTab);
			}
			this.c(A_1, a_);
			Color z = this.a.a.B;
			if (this.a.SelectedTab != null && this.a.SelectedTab.d() is RibbonContextualTab)
			{
				z = this.a.a.z;
			}
			Color baseColor = this.a.a.C;
			Color f = this.a.a.F;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle, z, f, LinearGradientMode.Vertical);
			Pen pen = new Pen(linearGradientBrush);
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rectangle, Color.FromArgb(10, baseColor), Color.FromArgb(255, baseColor), LinearGradientMode.Vertical);
			Pen pen2 = new Pen(linearGradientBrush2);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rectangle.X, rectangle.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Bottom - 7, 6, 6, 90f, -90f);
			graphicsPath.AddLine(rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
			graphicsPath.AddArc(rectangle.X, rectangle.Bottom - 7, 6, 6, 180f, -90f);
			graphicsPath.AddLine(rectangle.X, rectangle.Bottom - 3, rectangle.X, rectangle.Y + 2);
			A_1.DrawArc(pen, rectangle.X, rectangle.Y, 6, 6, -180, 90);
			if (jnsay != null)
			{
				Rectangle rectangle2 = this.a.a.a(jnsay);
				if (rectangle2.Width > 0)
				{
					A_1.DrawLine(pen, rectangle.X + 2, rectangle.Y, rectangle2.X - 1, rectangle.Y);
					A_1.DrawLine(pen, rectangle2.Right + 1, rectangle.Y, rectangle.Right - 3, rectangle.Y);
				}
				else
				{
					A_1.DrawLine(pen, rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
				}
			}
			else
			{
				A_1.DrawLine(pen, rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			}
			A_1.DrawArc(pen, rectangle.Right - 7, rectangle.Y, 6, 6, -90, 90);
			A_1.DrawLine(pen, rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
			A_1.DrawArc(pen, rectangle.Right - 7, rectangle.Bottom - 7, 6, 6, 90, -90);
			A_1.DrawLine(pen, rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
			A_1.DrawArc(pen, rectangle.X, rectangle.Bottom - 7, 6, 6, 180, -90);
			A_1.DrawLine(pen, rectangle.X, rectangle.Bottom - 3, rectangle.X, rectangle.Y + 2);
			A_1.DrawLine(pen2, a_.X + 2, a_.Y, a_.Right - 3, a_.Y);
			A_1.DrawLine(pen2, a_.Right - 1, a_.Y + 2, a_.Right - 1, a_.Bottom - 3);
			A_1.DrawLine(pen2, a_.Right - 3, a_.Bottom - 1, a_.X + 2, a_.Bottom - 1);
			A_1.DrawLine(pen2, a_.X, a_.Bottom - 3, a_.X, a_.Y + 2);
			A_1.DrawArc(pen2, a_.X, a_.Y, 4, 4, -180, 90);
			A_1.DrawArc(pen2, a_.Right - 5, a_.Y, 4, 4, -90, 90);
			A_1.DrawArc(pen2, a_.Right - 5, a_.Bottom - 5, 4, 4, 90, -90);
			A_1.DrawArc(pen2, a_.X, a_.Bottom - 5, 4, 4, 180, -90);
			Pen pen3 = new Pen(Color.FromArgb(130, f));
			A_1.DrawLine(pen3, rectangle.X + 3, rectangle.Bottom, rectangle.Right - 4, rectangle.Bottom);
			A_1.DrawArc(pen3, rectangle.X, rectangle.Bottom - 6, 6, 6, 190, -90);
			A_1.DrawArc(pen3, rectangle.Right - 7, rectangle.Bottom - 6, 6, 6, 90, -90);
			pen3.Dispose();
			pen3 = new Pen(Color.FromArgb(50, f));
			A_1.DrawLine(pen3, rectangle.X + 4, rectangle.Bottom + 1, rectangle.Right - 5, rectangle.Bottom + 1);
			A_1.DrawArc(pen3, rectangle.X, rectangle.Bottom - 5, 6, 6, 190, -90);
			A_1.DrawArc(pen3, rectangle.Right - 7, rectangle.Bottom - 5, 6, 6, 90, -90);
			Brush brush = new LinearGradientBrush(new Point(rectangle.Right, rectangle.Y + 4), new Point(rectangle.Right, rectangle.Bottom - 3), Color.FromArgb(25, f), Color.FromArgb(180, f));
			pen3.Dispose();
			pen3 = new Pen(brush);
			A_1.DrawLine(pen3, rectangle.Right, rectangle.Y + 5, rectangle.Right, rectangle.Bottom - 3);
			A_1.SmoothingMode = smoothingMode;
			linearGradientBrush.Dispose();
			pen.Dispose();
			linearGradientBrush2.Dispose();
			pen2.Dispose();
			pen3.Dispose();
			brush.Dispose();
			return graphicsPath;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00035FE4 File Offset: 0x000341E4
		private void c(Graphics A_1, Rectangle A_2)
		{
			if (A_2.Width <= 0 || A_2.Height <= 0 || this.a.SelectedTab == null)
			{
				return;
			}
			if (this.a.SelectedTab.d() is RibbonContextualTab)
			{
				Color color = Color.FromArgb(249, 238, 238);
				Rectangle rect = A_2;
				rect.Inflate(0, -4);
				rect.Y--;
				using (Brush brush = new LinearGradientBrush(rect, color, Color.White, LinearGradientMode.Vertical))
				{
					rect.Y++;
					A_1.FillRectangle(brush, rect);
				}
				Rectangle rect2 = new Rectangle(A_2.X, A_2.Y - 1, A_2.Width, 5);
				Color backColor = ((RibbonContextualTab)this.a.SelectedTab.d()).BackColor;
				A_1.FillRectangle(Brushes.White, rect2);
				using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect2, Color.FromArgb(90, backColor), Color.FromArgb(10, backColor), LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(linearGradientBrush, rect2);
				}
				rect2 = new Rectangle(A_2.X, A_2.Bottom - 6, A_2.Width, 5);
				A_1.FillRectangle(Brushes.White, rect2);
				using (LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect2, Color.FromArgb(10, Color.Black), Color.FromArgb(5, Color.Black), LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(linearGradientBrush2, rect2);
				}
				return;
			}
			int num = (int)((float)A_2.Height * 0.2f);
			Rectangle rect3 = new Rectangle(A_2.X, A_2.Y, A_2.Width, num);
			LinearGradientBrush linearGradientBrush3 = new LinearGradientBrush(rect3, this.a.a.G, this.a.a.H, LinearGradientMode.Vertical);
			A_1.FillRectangle(linearGradientBrush3, rect3);
			linearGradientBrush3.Dispose();
			Rectangle rect4 = new Rectangle(A_2.X, A_2.Y + num, A_2.Width, A_2.Height - num);
			rect4.Y--;
			linearGradientBrush3 = new LinearGradientBrush(rect4, this.a.a.I, this.a.a.J, LinearGradientMode.Vertical);
			rect4.Y++;
			linearGradientBrush3.Blend = new Blend(3)
			{
				Positions = new float[]
				{
					0f,
					0.5f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0.3f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush3, rect4);
			linearGradientBrush3.Dispose();
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x000362D8 File Offset: 0x000344D8
		public void g()
		{
			if (this.a() != null)
			{
				this.a().a(null);
				this.a(null);
			}
			this.a(null);
			this.a.c(null);
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00036308 File Offset: 0x00034508
		public bool a(MouseEventArgs A_1)
		{
			if (this.b)
			{
				this.b = false;
				JNSCE jnsce = this.a(A_1.X, A_1.Y);
				if (jnsce != null)
				{
					jnsce.OnMouseUp(A_1);
				}
				return true;
			}
			return false;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00036344 File Offset: 0x00034544
		public bool b(MouseEventArgs A_1)
		{
			if (this.b != null && this.b.a.Contains(A_1.X, A_1.Y))
			{
				this.e();
				this.b = true;
				this.a(null);
				return true;
			}
			if (this.c != null && this.c.a.Contains(A_1.X, A_1.Y))
			{
				this.f();
				this.b = true;
				this.a(null);
				return true;
			}
			JNSCE jnsce = this.a(A_1.X, A_1.Y);
			if (jnsce != null)
			{
				this.b = true;
				jnsce.OnMouseDown(A_1);
				return true;
			}
			return false;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x000363F0 File Offset: 0x000345F0
		public bool c(MouseEventArgs A_1)
		{
			if (A_1.Button != MouseButtons.None && !this.b)
			{
				return false;
			}
			if (this.d)
			{
				return true;
			}
			if (this.b != null && this.b.a.Contains(A_1.X, A_1.Y))
			{
				this.a(this.b);
				return true;
			}
			if (this.c != null && this.c.a.Contains(A_1.X, A_1.Y))
			{
				this.a(this.c);
				return true;
			}
			this.a(null);
			JNSCE jnsce = this.a(A_1.X, A_1.Y);
			if (jnsce != null && jnsce.a() != null && !jnsce.a().Enabled)
			{
				this.a(null);
			}
			else
			{
				this.a(jnsce);
			}
			if (jnsce != null)
			{
				jnsce.OnMouseMove(A_1);
				return true;
			}
			return false;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x000364D0 File Offset: 0x000346D0
		public JNSCE a(CommandBase A_1)
		{
			foreach (JNSCE jnsce in this.a)
			{
				if (jnsce.a().Commands.Contains(A_1))
				{
					return jnsce;
				}
			}
			return null;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00036530 File Offset: 0x00034730
		public JNSCE a(RibbonGroup A_1)
		{
			foreach (JNSCE jnsce in this.a)
			{
				if (jnsce.a() == A_1)
				{
					return jnsce;
				}
			}
			return null;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00036588 File Offset: 0x00034788
		internal JNSCE a(int A_1, int A_2)
		{
			if (this.a != null)
			{
				foreach (JNSCE jnsce in this.a)
				{
					if (jnsce.a.Contains(A_1, A_2))
					{
						return jnsce;
					}
				}
			}
			return null;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x000365EC File Offset: 0x000347EC
		private void a(object A_1, EventArgs A_2)
		{
			this.c -= 20;
			if (this.c < 10)
			{
				this.c = 10;
			}
			this.a.Interval = this.c;
			if (this.c)
			{
				int num = this.a + 10;
				if (num >= 0)
				{
					this.h();
					num = 0;
				}
				this.a(num);
				return;
			}
			int num2 = this.b.Width - this.b;
			int num3 = this.a - 10;
			if (num3 <= num2)
			{
				this.h();
				num3 = num2;
			}
			this.a(num3);
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00036684 File Offset: 0x00034884
		private void h()
		{
			this.d = false;
			if (this.a != null)
			{
				this.a.Stop();
				this.a.Tick -= this.a;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x000366D4 File Offset: 0x000348D4
		internal void b(JNSCE A_1)
		{
			Rectangle rectangle = this.b;
			if (this.b != null && this.b.a)
			{
				rectangle.X += this.b.a.Width;
				rectangle.Width -= this.b.a.Width;
			}
			if (this.c != null && this.c.a)
			{
				rectangle.Width -= this.c.a.Width;
			}
			if (A_1.a.X < rectangle.X)
			{
				this.a(this.a() - (A_1.a.X - rectangle.X));
			}
			if (A_1.a.Right > rectangle.Right)
			{
				this.a(this.a() - (A_1.a.Right - rectangle.Right));
			}
		}

		// Token: 0x040004A6 RID: 1190
		private Ribbon a;

		// Token: 0x040004A7 RID: 1191
		public IList<JNSCE> a;

		// Token: 0x040004A8 RID: 1192
		private bool a;

		// Token: 0x040004A9 RID: 1193
		private JNSCE a;

		// Token: 0x040004AA RID: 1194
		private JNSC a;

		// Token: 0x040004AB RID: 1195
		public Rectangle a;

		// Token: 0x040004AC RID: 1196
		private bool b;

		// Token: 0x040004AD RID: 1197
		private JNSC b;

		// Token: 0x040004AE RID: 1198
		private JNSC c;

		// Token: 0x040004AF RID: 1199
		private int a;

		// Token: 0x040004B0 RID: 1200
		private int b;

		// Token: 0x040004B1 RID: 1201
		public Rectangle b;

		// Token: 0x040004B2 RID: 1202
		private Timer a;

		// Token: 0x040004B3 RID: 1203
		private bool c;

		// Token: 0x040004B4 RID: 1204
		private bool d;

		// Token: 0x040004B5 RID: 1205
		private int c = 30;

		// Token: 0x040004B6 RID: 1206
		private JNSAG a;
	}
}
