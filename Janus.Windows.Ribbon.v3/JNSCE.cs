using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000033 RID: 51
	internal class JNSCE : JNSAO, JNSAF, JNSJ
	{
		// Token: 0x060006BA RID: 1722 RVA: 0x000297A8 File Offset: 0x000279A8
		internal JNSCE(RibbonGroup group, Ribbon ribbon, JNSAG owner) : base(group, owner, null)
		{
			if (group != null)
			{
				this.b = (group.Text.IndexOf(global::a.a("ᒉ")) <= 0);
			}
			this.a = ribbon;
			this.f = 255;
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x000297F4 File Offset: 0x000279F4
		public new RibbonGroup a()
		{
			return this.a as RibbonGroup;
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00029801 File Offset: 0x00027A01
		public new string a()
		{
			if (!this.a || this.b)
			{
				return this.a().Text;
			}
			return this.a().Text + global::a.a("ᒉᒉ");
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00029839 File Offset: 0x00027A39
		public new bool a()
		{
			return this.d;
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00029844 File Offset: 0x00027A44
		public new void a(bool A_1)
		{
			if (this.a != null && this.a.a != null && this.a.d() != null)
			{
				A_1 = false;
			}
			if (this.d != A_1)
			{
				this.d = A_1;
				this.a.F();
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00029891 File Offset: 0x00027A91
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00029899 File Offset: 0x00027A99
		public override bool Hot
		{
			get
			{
				return base.Hot;
			}
			set
			{
				if (base.Hot != value)
				{
					base.Hot = value;
					if (!value && this.a != null)
					{
						this.a.Hot = false;
					}
					if (!this.a)
					{
						this.e();
					}
				}
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x000298D0 File Offset: 0x00027AD0
		public new bool b()
		{
			return this.c;
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x000298D8 File Offset: 0x00027AD8
		public new void b(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000298F0 File Offset: 0x00027AF0
		private new void a(JNSCT A_1)
		{
			if (this.b == null)
			{
				this.b = new List<JNSCT>();
			}
			this.b.Add(A_1);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00029914 File Offset: 0x00027B14
		public new void a(Graphics A_1, JNSF A_2, Font A_3)
		{
			if (this.a)
			{
				this.e = (int)A_2.a(A_1, global::a.a("ᒉᒉ"), this.a().ForegroundStyle, A_3, 0, 0).Width;
				if (this.e < 12)
				{
					this.e = 12;
				}
				int num;
				if (!this.b)
				{
					num = JNSDL.a(A_1, A_2, this.a(), this.a().ForegroundStyle, A_3, 0, this.e);
					if (JNSDL.a(A_1, this.a().Text, new Rectangle(0, 0, num, A_3.Height * 2), base.a().Font).Right > (float)(num - 4))
					{
						num += this.e;
					}
				}
				else
				{
					num = (int)A_2.a(A_1, this.a().Text, this.a().ForegroundStyle, A_3, 0, 0).Width;
				}
				if (num > base.a().LargeImageSize.Width + 10)
				{
					this.a = num;
				}
				else
				{
					this.a = base.a().LargeImageSize.Width + 10;
				}
				A_2.a(false);
				return;
			}
			int itemsSpace = this.a().ItemsSpace;
			int num2 = 0;
			int num3 = base.a().SmallItemHeight * base.a().MaxItemRows;
			int num4 = 0;
			int num5 = 0;
			foreach (JNSD jnsd in this.a)
			{
				jnsd.CalculateFullItemWidth(A_1, A_2, A_3);
				int num6 = base.a(jnsd, num3);
				if (num4 + num6 > num3)
				{
					num5 += num2 + itemsSpace;
					num4 = num6;
					num2 = jnsd.a;
				}
				else if (jnsd.a > num2)
				{
					num2 = jnsd.a;
					num4 += num6 + itemsSpace;
				}
				else
				{
					num4 += num6 + itemsSpace;
				}
				jnsd.f = this.a.Bottom;
			}
			if (this.a != null)
			{
				this.a.f = this.a.Bottom;
			}
			if (num2 > 0)
			{
				num5 += num2;
			}
			if (this.b > num5)
			{
				this.a = true;
				this.a(A_1, A_2, A_3);
				return;
			}
			this.a = num5 + 4;
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00029B78 File Offset: 0x00027D78
		private new void a(Rectangle A_1)
		{
			if (base.a() != null && base.a().ParentControl != null)
			{
				base.a().ParentControl.Invalidate(A_1);
				base.a().ParentControl.Update();
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00029BB0 File Offset: 0x00027DB0
		public new bool a(int A_1, int A_2, bool A_3)
		{
			if (A_1 >= this.a.Count || A_1 < 0)
			{
				return false;
			}
			JNSCT jnsct = this.a[A_1];
			int num = base.a().MaxItemRows - 1;
			if (jnsct.a.Count - 2 > num && jnsct.a.Count % 3 != 0)
			{
				num = jnsct.a.Count % 3;
			}
			if (A_2 > num)
			{
				A_2 = num;
			}
			if (A_2 > jnsct.a.Count - 1)
			{
				A_2 = jnsct.a.Count - 1;
			}
			if (jnsct.a == CommandType.LargeButton)
			{
				A_2 = 0;
			}
			JNSD jnsd;
			if (A_3)
			{
				jnsd = jnsct.a[A_2];
			}
			else
			{
				int num2 = jnsct.a.Count % 3;
				if (A_2 > 0 && num2 > 0 && base.a().MaxItemRows > num2)
				{
					A_2--;
				}
				jnsd = jnsct.a[jnsct.a.Count - A_2 - 1];
			}
			if (jnsd.a() is SeparatorCommand)
			{
				if (A_3)
				{
					return this.a(A_1 + 1, A_2, A_3);
				}
				return this.a(A_1 - 1, A_2, A_3);
			}
			else if (jnsd.a is JNSAF && jnsd.a != this)
			{
				if (A_3)
				{
					return ((JNSAF)jnsd.a).MoveRight(null);
				}
				return ((JNSAF)jnsd.a).MoveLeft(null);
			}
			else
			{
				if (!(jnsd is JNSAF))
				{
					base.a().ActiveInputItem = jnsd;
					return true;
				}
				if (A_3)
				{
					return ((JNSAF)jnsd).SelectFirstItem();
				}
				return ((JNSAF)jnsd).SelectLastItem();
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00029D3C File Offset: 0x00027F3C
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			int num = (int)textRenderer.a(g, keyTip, font, 0, 0).Width;
			int x = this.a.X + (this.a.Width - num) / 2;
			int y = this.a.Bottom - 1;
			return new Point(x, y);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00029D90 File Offset: 0x00027F90
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = new List<JNSD>();
			this.a = false;
			int itemsSpace = this.a().ItemsSpace;
			int num = 0;
			int num2 = base.a().SmallItemHeight * base.a().MaxItemRows;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			this.a = new List<JNSCT>();
			this.b = null;
			JNSCT jnsct = null;
			bool flag = false;
			bool flag2 = false;
			foreach (object obj in this.a().Commands)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.Visible)
				{
					JNSD jnsd = base.a(commandBase);
					jnsd.CalculateFullItemWidth(g, textRenderer, font);
					int num6 = base.a(jnsd, num2);
					if (num3 + num6 > num2)
					{
						num5 = 0;
						num4 += num + itemsSpace;
						num3 = num6 + itemsSpace;
						if (jnsct != null)
						{
							jnsct.a(num);
							if (flag2 || jnsd.CommandType == CommandType.ContainerControl || (jnsd.CommandType == CommandType.ButtonGroup && num6 != this.a.w()))
							{
								flag = true;
							}
						}
						num = jnsd.a;
					}
					else if (jnsd.a > num)
					{
						num = jnsd.a;
						num3 += num6 + itemsSpace;
					}
					else
					{
						num3 += num6 + itemsSpace;
					}
					CommandType commandType = jnsd.CommandType;
					if (commandType == CommandType.ButtonGroup || commandType == CommandType.ContainerControl)
					{
						flag2 = true;
						commandType = CommandType.SmallButton;
					}
					if (jnsct == null || commandType != jnsct.a || flag)
					{
						flag = false;
						if (jnsct != null && jnsct.a() <= 0)
						{
							jnsct.a(num);
						}
						num5 = 0;
						jnsct = new JNSCT(this.a, commandType);
						this.a.Add(jnsct);
						if (commandType == CommandType.Gallery)
						{
							this.a(jnsct);
						}
					}
					jnsd.d = num5;
					jnsd.e = this.a.Count - 1;
					jnsct.a.Add(jnsd);
					this.a.Add(jnsd);
					num5++;
					if (num5 >= base.a().MaxItemRows)
					{
						num5 = 0;
					}
				}
			}
			if (jnsct != null)
			{
				jnsct.a(num);
			}
			foreach (JNSCT jnsct2 in this.a)
			{
				foreach (JNSD jnsd2 in jnsct2.a)
				{
					if (jnsd2.CommandType == CommandType.ContainerControl)
					{
						jnsd2.b = jnsct2.a();
					}
				}
			}
			if (this.a())
			{
				JNSD jnsd = new JNSAL(this.a, this);
				jnsd.CalculateFullItemWidth(g, textRenderer, font);
				int num7 = base.a(jnsd, num2);
				if (num3 + num7 > num2)
				{
					num5 = 0;
					num4 += num + itemsSpace;
					num3 = num7 + itemsSpace;
					num = jnsd.a;
				}
				else if (jnsd.a > num)
				{
					num = jnsd.a;
					num3 += num7 + itemsSpace;
				}
				else
				{
					num3 += num7 + itemsSpace;
				}
				CommandType commandType2 = jnsd.CommandType;
				if (jnsct == null || commandType2 != jnsct.a)
				{
					num5 = 0;
					jnsct = new JNSCT(this.a, commandType2);
					this.a.Add(jnsct);
				}
				jnsd.d = num5;
				jnsd.e = this.a.Count - 1;
				jnsct.a.Add(jnsd);
				this.a.Add(jnsd);
				num5++;
				if (num5 >= base.a().MaxItemRows)
				{
					num5 = 0;
				}
			}
			if (num > 0)
			{
				num4 += num;
			}
			this.a = num4 + 4;
			if (!this.a)
			{
				this.a += 4;
			}
			this.d = this.a;
			int num8 = (int)textRenderer.a(g, this.a(), this.a().ForegroundStyle, font, 0, 0).Width + 1;
			if (this.a)
			{
				num8 += 2;
			}
			int num9 = 0;
			this.a = num8 + num9 + 2;
			this.b = this.a;
			this.c = this.a.w() + num9 + 2;
			if (this.a > this.a)
			{
				this.a = this.a;
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0002A21C File Offset: 0x0002841C
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			if (this.a || this.a)
			{
				this.c = new Rectangle(left, top + 5, base.a().LargeImageSize.Width, base.a().LargeImageSize.Height);
				Size smallImageSize = base.a().SmallImageSize;
				int num = (int)((double)this.c.Height * 0.2) + 1;
				this.c = new Rectangle(this.c.X + (this.c.Width - smallImageSize.Width) / 2, this.c.Y + (this.c.Height - smallImageSize.Height - num) / 2, smallImageSize.Width, smallImageSize.Height);
			}
			else
			{
				this.c = Rectangle.Empty;
				this.c = Rectangle.Empty;
			}
			if (!this.a)
			{
				int num2 = width;
				this.b = new Rectangle(left + 1, top + itemHeight - this.a.h - 1, width - 2, this.a.h);
				if (this.a().DialogButtonVisible)
				{
					this.a = new JNSBA(base.a(), this);
					this.a.a = new Rectangle(left + width - 17, this.b.Top + (this.b.Height - 16) / 2, 15, 14);
					num2 -= 18;
				}
				else
				{
					this.a = null;
				}
				this.b = new Rectangle(left, top + itemHeight - this.a.h - 1, num2, this.a.h + 1);
			}
			else
			{
				int num2 = (int)textRenderer.a(g, this.a(), this.a().ForegroundStyle, base.a().Font, 0, 0).Width;
				this.a = null;
				this.b = new Rectangle(left, top + base.a().LargeImageSize.Height + 12, width, base.a().Font.Height * 2);
				Font a_ = this.a().ForegroundStyle.a(base.a().Font);
				this.a = JNSDL.a(g, textRenderer, this.a().Text, this.b, a_, this.e, this.b);
				this.a().ForegroundStyle.b();
				base.a();
				this.b = Rectangle.Empty;
			}
			this.a = new Rectangle(left, top, width, itemHeight);
			if (!this.a)
			{
				this.a(g, textRenderer, width);
				if (this.a().CenterItems)
				{
					this.a();
				}
			}
			this.b();
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0002A500 File Offset: 0x00028700
		private new void a(Graphics A_1, JNSF A_2, int A_3)
		{
			int num = this.a.Left + 4;
			int num2 = this.a.Top + 2;
			int itemsSpace = this.a().ItemsSpace;
			int num3 = 0;
			int num4 = base.a().SmallItemHeight * base.a().MaxItemRows;
			foreach (JNSD jnsd in this.a)
			{
				int num5 = base.a(jnsd, base.a().SmallItemHeight * base.a().MaxItemRows);
				if (num2 + num5 > this.a.Top + num4 + 2)
				{
					num2 = this.a.Top + 2;
					num += num3 + itemsSpace;
					num3 = 0;
				}
				jnsd.f = this.a.Bottom;
				jnsd.ComputeLayout(A_1, A_2, num, num2, jnsd.b, num5);
				if (num5 < base.a().SmallItemHeight)
				{
					num5 = base.a().SmallItemHeight;
				}
				num2 += num5 + itemsSpace;
				if (jnsd.a.Width > num3)
				{
					num3 = jnsd.a.Width;
				}
			}
			if (this.a != null)
			{
				this.a.f = this.a.Bottom;
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0002A668 File Offset: 0x00028868
		private new void a()
		{
			int a_ = base.a().SmallItemHeight * base.a().MaxItemRows;
			foreach (JNSCT jnsct in this.a)
			{
				jnsct.a(a_, this.a().ItemsSpace);
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0002A6D8 File Offset: 0x000288D8
		public new bool a(bool A_1)
		{
			if (this.a != null && this.a.p())
			{
				return false;
			}
			if (this.a() == null)
			{
				return false;
			}
			if (this.a > this.d && this.a > this.c)
			{
				return true;
			}
			if (this.a().AllowAutoSizeItems && !this.a)
			{
				foreach (JNSCT jnsct in this.a)
				{
					if (jnsct.a(A_1))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0002A784 File Offset: 0x00028984
		public new void a(Graphics A_1, JNSF A_2, bool A_3, Font A_4)
		{
			if (this.a() != null)
			{
				if (this.a().AllowAutoSizeItems)
				{
					for (int i = this.a.Count - 1; i >= 0; i--)
					{
						JNSCT jnsct = this.a[i];
						if (jnsct.a(true))
						{
							jnsct.a();
							this.a(A_1, A_2, A_4);
							break;
						}
					}
				}
				if (A_3)
				{
					this.a = true;
					this.a(A_1, A_2, A_4);
				}
			}
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0002A7FC File Offset: 0x000289FC
		private new void b()
		{
			if (this.a)
			{
				int width = this.a.Width;
				if (!this.c.IsEmpty)
				{
					int num = (width - this.c.Width) / 2;
					num += this.a.X;
					this.c.X = num;
					num = (width - this.c.Width) / 2;
					num += this.a.X;
					this.c.X = num;
				}
			}
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0002A880 File Offset: 0x00028A80
		public new void c()
		{
			if (this.a != null)
			{
				JNSCM jnscm = this.a.a;
				jnscm.b(this);
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0002A8A8 File Offset: 0x00028AA8
		public new void d()
		{
			this.c();
			this.b(true);
			JNSCU jnscu = new JNSCU(this.a, this.a().Commands, this, this.a());
			jnscu.Disposed += this.a;
			jnscu.a(base.a().PointToScreen(new Point(this.a.X, this.a.Top)));
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0002A91E File Offset: 0x00028B1E
		private new void a(object A_1, EventArgs A_2)
		{
			this.b(false);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0002A928 File Offset: 0x00028B28
		private new void a(Graphics A_1, JNSF A_2, JNSDG A_3, Font A_4, Color A_5)
		{
			Rectangle rect = this.b;
			rect.Y--;
			if (rect.Width <= 0 || rect.Height <= 0)
			{
				return;
			}
			if (this.b.Width <= 0 || this.b.Height <= 0)
			{
				return;
			}
			if (this.Hot || this.f != 255)
			{
				if (this.f < 255)
				{
					using (Brush brush = new LinearGradientBrush(rect, A_3.K, A_3.L, LinearGradientMode.Vertical))
					{
						A_1.FillRectangle(brush, this.b);
					}
				}
				using (Brush brush2 = new LinearGradientBrush(rect, Color.FromArgb(this.f, A_3.Q), Color.FromArgb(this.f, A_3.R), LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush2, this.b);
				}
				using (Pen pen = new Pen(Color.FromArgb(10, Color.White)))
				{
					A_1.DrawLine(pen, this.b.Left, this.b.Y, this.b.X, this.b.Bottom - 1);
					goto IL_1BB;
				}
			}
			using (Brush brush3 = new LinearGradientBrush(rect, A_3.K, A_3.L, LinearGradientMode.Vertical))
			{
				A_1.FillRectangle(brush3, this.b);
			}
			using (Pen pen2 = new Pen(Color.FromArgb(30, Color.White)))
			{
				A_1.DrawLine(pen2, this.b.Left, this.b.Y, this.b.X, this.b.Bottom - 1);
			}
			IL_1BB:
			A_2.a(StringAlignment.Center);
			A_2.b(StringAlignment.Center);
			A_2.a(StringTrimming.EllipsisCharacter);
			A_2.a(A_1, this.a(), this.b, this.a().ForegroundStyle, A_4, A_5, A_3.ei, this.a.IsEnabled);
			if (this.a().DialogButtonVisible)
			{
				this.a.Paint(A_1, A_2, A_3, A_4, A_5, Rectangle.Empty);
			}
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0002AB9C File Offset: 0x00028D9C
		private new void a(Graphics A_1, JNSDG A_2)
		{
			Rectangle rectangle = this.a;
			rectangle.Inflate(-2, -2);
			int num = rectangle.Height - this.b.Height + 1;
			int num2 = (int)((double)num * 0.2) - 3;
			Rectangle rect = new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, num2);
			Rectangle rect2 = new Rectangle(rectangle.X, rect.Bottom, rectangle.Width, num - num2);
			Brush brush = new LinearGradientBrush(rect, A_2.Y, A_2.Z, LinearGradientMode.Vertical);
			Brush brush2 = new LinearGradientBrush(Rectangle.Inflate(rect2, 0, 1), A_2.aa, A_2.ab, LinearGradientMode.Vertical);
			A_1.FillRectangle(brush, rect);
			A_1.FillRectangle(brush2, rect2);
			brush.Dispose();
			brush2.Dispose();
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0002AC70 File Offset: 0x00028E70
		private new void b(Graphics A_1, JNSDG A_2)
		{
			Rectangle rectangle = this.a;
			rectangle.Inflate(-1, -2);
			int num = rectangle.Height - this.b.Height + 1;
			int num2 = (int)((double)num * 0.2);
			Rectangle rect = new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, num2);
			Rectangle rect2 = new Rectangle(rectangle.X, rect.Bottom, rectangle.Width, num - num2);
			Brush brush;
			Brush brush2;
			if (this.a)
			{
				brush = new LinearGradientBrush(rect, Color.FromArgb(this.f, A_2.ds), Color.FromArgb(this.f, A_2.ds), LinearGradientMode.Vertical);
				brush2 = new LinearGradientBrush(rect2, Color.FromArgb(this.f, A_2.dq), Color.FromArgb(this.f, A_2.dr), LinearGradientMode.Vertical);
			}
			else
			{
				brush = new LinearGradientBrush(rect, Color.FromArgb(this.f, A_2.M), Color.FromArgb(this.f, A_2.N), LinearGradientMode.Vertical);
				rect2.Y--;
				brush2 = new LinearGradientBrush(rect2, Color.FromArgb(this.f, A_2.O), Color.FromArgb(this.f, A_2.P), LinearGradientMode.Vertical);
				rect2.Y++;
			}
			A_1.FillRectangle(brush, rect);
			A_1.FillRectangle(brush2, rect2);
			brush.Dispose();
			brush2.Dispose();
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0002ADE8 File Offset: 0x00028FE8
		private new void c(Graphics A_1, JNSDG A_2)
		{
			this.b(A_1, A_2);
			Color color = A_2.U;
			Color color2 = A_2.V;
			if (this.a)
			{
				color = A_2.@do;
				color2 = A_2.dp;
			}
			if (this.f < 255)
			{
				if (!this.a)
				{
					color = A_2.S;
					color2 = A_2.T;
				}
				else
				{
					color = A_2.W;
					color2 = A_2.X;
				}
			}
			Rectangle rect = this.a;
			rect.Height++;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color, color2, LinearGradientMode.Vertical);
			Pen pen = new Pen(linearGradientBrush);
			Rectangle rectangle = this.a;
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rectangle.X, rectangle.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Bottom - 7, 6, 6, 0f, 90f);
			graphicsPath.AddLine(rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
			graphicsPath.AddArc(rectangle.X, rectangle.Bottom - 7, 6, 6, 90f, 90f);
			graphicsPath.AddLine(rectangle.X, rectangle.Bottom - 3, rectangle.X, rectangle.Y + 2);
			A_1.DrawPath(pen, graphicsPath);
			rectangle.Inflate(-1, -1);
			A_1.SmoothingMode = smoothingMode;
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect, Color.FromArgb(125, Color.White), Color.FromArgb(125, Color.White), LinearGradientMode.Vertical);
			Pen pen2 = new Pen(linearGradientBrush2);
			if (this.a.Office2007ColorScheme == Office2007ColorScheme.Blue || this.a.Office2007ColorScheme == Office2007ColorScheme.Default)
			{
				A_1.DrawLine(pen2, rectangle.X + 1, rectangle.Y, rectangle.Right - 2, rectangle.Y);
				A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Y + 1, rectangle.Right - 1, rectangle.Bottom - 2);
				A_1.DrawLine(pen2, rectangle.Right - 2, rectangle.Bottom - 1, rectangle.X + 1, rectangle.Bottom - 1);
				A_1.DrawLine(pen2, rectangle.X, rectangle.Bottom - 2, rectangle.X, rectangle.Y + 1);
			}
			else
			{
				A_1.DrawLine(pen2, rectangle.X + 1, rectangle.Y, rectangle.Right - 2, rectangle.Y);
				A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Y + 1, rectangle.Right - 1, rectangle.Bottom - 2 - this.b.Height);
				A_1.DrawLine(pen2, rectangle.X, rectangle.Bottom - 2 - this.b.Height, rectangle.X, rectangle.Y + 1);
			}
			linearGradientBrush2.Dispose();
			pen2.Dispose();
			linearGradientBrush.Dispose();
			pen.Dispose();
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0002B18C File Offset: 0x0002938C
		public new void d(Graphics A_1, JNSDG A_2)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(this.a.X, this.a.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(this.a.X + 2, this.a.Y, this.a.Right - 3, this.a.Y);
			graphicsPath.AddArc(this.a.Right - 7, this.a.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(this.a.Right - 1, this.a.Y + 2, this.a.Right - 1, this.a.Bottom - 3);
			graphicsPath.AddArc(this.a.Right - 7, this.a.Bottom - 7, 6, 6, 0f, 90f);
			graphicsPath.AddLine(this.a.Right - 3, this.a.Bottom - 1, this.a.X + 2, this.a.Bottom - 1);
			graphicsPath.AddArc(this.a.X, this.a.Bottom - 7, 6, 6, 90f, 90f);
			graphicsPath.AddLine(this.a.X, this.a.Bottom - 3, this.a.X, this.a.Y + 2);
			A_1.SmoothingMode = SmoothingMode.None;
			Rectangle rectangle = this.a;
			rectangle.Inflate(-1, -1);
			int num = Convert.ToInt32(Math.Round((double)((float)this.a.Height * 0.2f))) - 1;
			rectangle = new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, num + 1);
			Rectangle rect = rectangle;
			rect.Y--;
			rect.Height += 2;
			Brush brush = new LinearGradientBrush(rect, A_2.cJ, A_2.cK, LinearGradientMode.Vertical);
			rectangle.Height++;
			A_1.FillRectangle(brush, rectangle);
			brush.Dispose();
			rectangle = Rectangle.FromLTRB(rectangle.X, rectangle.Y + num, rectangle.Right, this.a.Bottom - 2);
			rect = rectangle;
			brush = new LinearGradientBrush(rect, A_2.cL, A_2.cM, LinearGradientMode.Vertical);
			rectangle.Y++;
			A_1.FillRectangle(brush, rectangle);
			brush.Dispose();
			rect = this.a;
			rect.Inflate(-1, 0);
			rect.Height = 4;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, A_2.cN, Color.FromArgb(0, A_2.cN), LinearGradientMode.Vertical);
			linearGradientBrush.Blend = new Blend
			{
				Positions = new float[]
				{
					0f,
					0.25f,
					0.5f,
					0.75f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0.3f,
					0.66f,
					0.9f,
					1f
				}
			};
			rect.Height--;
			rect.Y++;
			A_1.FillRectangle(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			rect = new Rectangle(this.a.X, this.a.Top - 1, this.a.Width, this.a.Height + 2);
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect, A_2.cH, A_2.cI, LinearGradientMode.Vertical);
			using (Pen pen = new Pen(linearGradientBrush2))
			{
				A_1.DrawPath(pen, graphicsPath);
				graphicsPath.Dispose();
			}
			linearGradientBrush2.Dispose();
			linearGradientBrush2 = new LinearGradientBrush(rect, Color.FromArgb(40, Color.White), Color.FromArgb(8, Color.White), LinearGradientMode.Vertical);
			linearGradientBrush2.SetSigmaBellShape(0.2f, 0.5f);
			using (Pen pen2 = new Pen(linearGradientBrush2))
			{
				A_1.DrawLine(pen2, this.a.X + 1, this.a.Y + 2, this.a.X + 1, this.a.Bottom - 3);
			}
			Rectangle rect2 = new Rectangle(this.a.X + 1, this.a.Bottom - 2, this.a.Width - 2, 2);
			A_1.FillRectangle(linearGradientBrush2, rect2);
			linearGradientBrush2.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0002B644 File Offset: 0x00029844
		internal new void e(Graphics A_1, JNSDG A_2)
		{
			if (this.Hot)
			{
				this.c(A_1, A_2);
				return;
			}
			this.a(A_1, A_2);
			Color w = A_2.W;
			Color x = A_2.X;
			Rectangle rect = this.a;
			rect.Height++;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, w, x, LinearGradientMode.Vertical);
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect, Color.FromArgb(125, Color.White), Color.FromArgb(40, Color.White), LinearGradientMode.Vertical);
			Pen pen = new Pen(linearGradientBrush);
			Rectangle rectangle = this.a;
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rectangle.X, rectangle.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Bottom - 7, 6, 6, 0f, 90f);
			graphicsPath.AddLine(rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
			graphicsPath.AddArc(rectangle.X, rectangle.Bottom - 7, 6, 6, 90f, 90f);
			graphicsPath.AddLine(rectangle.X, rectangle.Bottom - 3, rectangle.X, rectangle.Y + 2);
			A_1.DrawPath(pen, graphicsPath);
			rectangle.Inflate(-1, -1);
			A_1.SmoothingMode = smoothingMode;
			Pen pen2 = new Pen(linearGradientBrush2);
			A_1.DrawLine(pen2, rectangle.X + 1, rectangle.Y, rectangle.Right - 2, rectangle.Y);
			A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Y + 1, rectangle.Right - 1, rectangle.Bottom - 2);
			A_1.DrawLine(pen2, rectangle.Right - 2, rectangle.Bottom - 1, rectangle.X + 1, rectangle.Bottom - 1);
			A_1.DrawLine(pen2, rectangle.X, rectangle.Bottom - 2, rectangle.X, rectangle.Y + 1);
			pen2.Dispose();
			linearGradientBrush.Dispose();
			pen.Dispose();
			linearGradientBrush2.Dispose();
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0002B8F8 File Offset: 0x00029AF8
		private new void f(Graphics A_1, JNSDG A_2)
		{
			if (this.Hot || this.f != 255)
			{
				this.c(A_1, A_2);
				return;
			}
			Color s = A_2.S;
			Color t = A_2.T;
			Rectangle rect = this.a;
			rect.Height++;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.FromArgb(150, Color.White), Color.FromArgb(150, Color.White), LinearGradientMode.Vertical);
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(Rectangle.Inflate(rect, 0, 1), s, t, LinearGradientMode.Vertical);
			Pen pen = new Pen(linearGradientBrush2);
			Pen pen2 = new Pen(linearGradientBrush);
			Rectangle rectangle = this.a;
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			rectangle.Offset(1, 1);
			GraphicsPath graphicsPath = new GraphicsPath();
			A_1.DrawArc(pen2, rectangle.X, rectangle.Y, 6, 6, -180, 90);
			A_1.DrawLine(pen2, rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			A_1.DrawArc(pen2, rectangle.Right - 7, rectangle.Y, 6, 6, -90, 90);
			A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
			A_1.DrawArc(pen2, rectangle.Right - 7, rectangle.Bottom - 7, 6, 6, 0, 90);
			A_1.DrawLine(pen2, rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
			A_1.DrawArc(pen2, rectangle.X, rectangle.Bottom - 7, 6, 6, 90, 90);
			A_1.DrawLine(pen2, rectangle.X, rectangle.Bottom - 3 - this.b.Height, rectangle.X, rectangle.Y + 2);
			A_1.DrawPath(pen2, graphicsPath);
			rectangle.Offset(-1, -1);
			graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rectangle.X, rectangle.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Bottom - 7, 6, 6, 0f, 90f);
			graphicsPath.AddLine(rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
			graphicsPath.AddArc(rectangle.X, rectangle.Bottom - 7, 6, 6, 90f, 90f);
			graphicsPath.AddLine(rectangle.X, rectangle.Bottom - 3, rectangle.X, rectangle.Y + 2);
			A_1.DrawPath(pen, graphicsPath);
			A_1.SmoothingMode = smoothingMode;
			linearGradientBrush.Dispose();
			pen2.Dispose();
			linearGradientBrush2.Dispose();
			pen.Dispose();
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0002BC5C File Offset: 0x00029E5C
		private void g(Graphics A_1, JNSDG A_2)
		{
			Rectangle rectangle = this.c;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rectangle.X, rectangle.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 4);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Bottom - 7, 6, 6, 0f, 90f);
			graphicsPath.AddLine(rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
			graphicsPath.AddArc(rectangle.X, rectangle.Bottom - 7, 6, 6, 90f, 90f);
			graphicsPath.AddLine(rectangle.X, rectangle.Bottom - 3, rectangle.X, rectangle.Y + 2);
			Rectangle rect = rectangle;
			rect.Inflate(-1, -1);
			Brush brush = new LinearGradientBrush(rect, Color.FromArgb(80, Color.White), Color.FromArgb(160, Color.White), LinearGradientMode.Vertical);
			A_1.FillRectangle(brush, rect);
			int num = (int)((double)rectangle.Height * 0.2) + 1;
			Rectangle rect2 = new Rectangle(rectangle.X + 1, rectangle.Bottom - 1 - num, rectangle.Width - 2, num);
			using (Brush brush2 = new SolidBrush(A_2.K))
			{
				A_1.FillRectangle(brush2, rect2);
			}
			Pen pen = new Pen(A_2.W);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			A_1.DrawPath(pen, graphicsPath);
			A_1.SmoothingMode = smoothingMode;
			pen.Dispose();
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0002BE7C File Offset: 0x0002A07C
		private new Region a()
		{
			Rectangle rectangle = this.a;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rectangle.X, rectangle.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(rectangle.X + 2, rectangle.Y, rectangle.Right - 2, rectangle.Y);
			graphicsPath.AddArc(rectangle.Right - 6, rectangle.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(rectangle.Right, rectangle.Y + 2, rectangle.Right, rectangle.Bottom - 2);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Bottom - 6, 6, 6, 0f, 90f);
			graphicsPath.AddLine(rectangle.Right - 2, rectangle.Bottom, rectangle.X + 2, rectangle.Bottom);
			graphicsPath.AddArc(rectangle.X, rectangle.Bottom - 6, 6, 6, 90f, 90f);
			graphicsPath.AddLine(rectangle.X, rectangle.Bottom - 2, rectangle.X, rectangle.Y + 2);
			return new Region(graphicsPath);
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0002BFBC File Offset: 0x0002A1BC
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			if (this.a)
			{
				if (this.b())
				{
					this.d(g, colorScheme);
				}
				else
				{
					this.e(g, colorScheme);
				}
				textRenderer.a(true);
				textRenderer.a(StringAlignment.Center);
				textRenderer.b(StringAlignment.Near);
				foreColor = this.a.ForeColorDark;
				textRenderer.a(g, this.a(), this.b, this.a().ForegroundStyle, font, foreColor, colorScheme.ei, this.a.IsEnabled);
				Rectangle a_ = this.a;
				a_.Offset(0, 1);
				using (Pen pen = new Pen(Color.FromArgb(130, Color.White)))
				{
					JNSDL.a(g, this.e, a_, 1, pen);
				}
				Color color = colorScheme.bU;
				if (!this.a.IsEnabled)
				{
					color = colorScheme.bV;
				}
				using (Pen pen2 = new Pen(color))
				{
					JNSDL.a(g, this.e, this.a, 1, pen2);
					goto IL_180;
				}
			}
			this.a(g, textRenderer, colorScheme, font, foreColor);
			this.f(g, colorScheme);
			foreach (JNSD jnsd in this.a)
			{
				Rectangle rectangle = Rectangle.Intersect(clipRectangle, jnsd.a);
				if (rectangle.Width > 0 && rectangle.Height > 0)
				{
					jnsd.Paint(g, textRenderer, colorScheme, font, this.a.ForeColorDark, clipRectangle);
				}
			}
			IL_180:
			if (!this.c.IsEmpty)
			{
				this.g(g, colorScheme);
				JNSDL.a(g, this.a().Icon, this.a().Image, this.a().ImageIndex, this.a().ImageKey, base.a().GetImageList(base.a()), this.c, this.a().IsEnabled, false);
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0002C1DC File Offset: 0x0002A3DC
		public override void OnMouseDown(MouseEventArgs e)
		{
			if (!this.a().Enabled)
			{
				base.OnMouseDown(e);
				return;
			}
			if (this.a)
			{
				if (e.Button == MouseButtons.Left)
				{
					this.d();
					return;
				}
			}
			else
			{
				if (this.a != null && e.Button == MouseButtons.Left)
				{
					bool flag = this.a.a.Contains(e.X, e.Y);
					if (flag != this.a.Pushed)
					{
						this.a.Pushed = flag;
					}
				}
				base.OnMouseDown(e);
			}
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0002C270 File Offset: 0x0002A470
		public override void OnMouseMove(MouseEventArgs e)
		{
			if (this.a != null && this.a().Enabled)
			{
				this.a.Hot = this.a.a.Contains(e.X, e.Y);
			}
			base.OnMouseMove(e);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0002C2C0 File Offset: 0x0002A4C0
		public override void OnMouseUp(MouseEventArgs e)
		{
			if (this.a != null && this.a.Pushed && this.a().Enabled)
			{
				this.a.Pushed = false;
				this.a.Hot = false;
				if (this.a.a.Contains(e.X, e.Y))
				{
					this.a().c();
					return;
				}
			}
			else
			{
				base.OnMouseUp(e);
			}
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0002C338 File Offset: 0x0002A538
		internal override JNSM GetDropInfo(Point pt, CommandBase command)
		{
			if (this.a)
			{
				return null;
			}
			if (this.a.Count == 0)
			{
				return new JNSM
				{
					a = this.a,
					a = 0
				};
			}
			Rectangle rectangle = this.a;
			rectangle.Inflate(-2, -2);
			rectangle.Height -= this.b.Height;
			if (rectangle.Contains(pt))
			{
				foreach (JNSCT jnsct in this.a)
				{
					Rectangle rectangle2 = jnsct.a();
					if (rectangle2.X <= pt.X && rectangle2.Right >= pt.X)
					{
						if (jnsct.a.Count == 1 && jnsct.a[0].a() == command)
						{
							return null;
						}
						JNSM jnsm;
						if (pt.Y < rectangle2.Y)
						{
							jnsm = new JNSM();
							JNSD jnsd = jnsct.a[0];
							jnsm.a = new Rectangle(rectangle2.X, jnsd.a.Y, rectangle2.Width, jnsd.a.Height);
							jnsm.a = this.a.IndexOf(jnsd);
							return jnsm;
						}
						JNSD jnsd2 = jnsct.a[jnsct.a.Count - 1];
						jnsm = new JNSM();
						jnsm.a = new Rectangle(rectangle2.X, jnsd2.a.Y + jnsd2.a.Height, rectangle2.Width, jnsd2.a.Height);
						jnsm.a = this.a.IndexOf(jnsd2);
						if (!jnsct.a(command))
						{
							jnsm.a++;
						}
						return jnsm;
					}
				}
			}
			return null;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0002C558 File Offset: 0x0002A758
		private new void e()
		{
			if (this.a == null)
			{
				if (this.Hot)
				{
					this.f = 100;
				}
				else
				{
					this.f = 200;
				}
				this.a = new Timer();
				this.a.Interval = 100;
				this.a.Tick += this.b;
				this.a.Start();
			}
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0002C5C4 File Offset: 0x0002A7C4
		private new void f()
		{
			if (this.a != null)
			{
				this.a.Stop();
				this.a.Tick -= this.b;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0002C604 File Offset: 0x0002A804
		private new void b(object A_1, EventArgs A_2)
		{
			if (this.Hot)
			{
				this.f += 55;
				if (this.f >= 255)
				{
					this.f = 255;
					this.f();
				}
				else
				{
					this.a.Interval = 50;
				}
			}
			else
			{
				this.f -= 55;
				if (this.f < 100)
				{
					this.f = 255;
					this.f();
				}
				else
				{
					this.a.Interval = 50;
				}
			}
			if (base.a() != null && base.a().ParentControl != null)
			{
				base.a().ParentControl.Invalidate(this.a);
				base.a().ParentControl.Update();
			}
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0002C6CC File Offset: 0x0002A8CC
		bool JNSAF.SelectLastItem()
		{
			int i = this.a.Count - 1;
			while (i >= 0)
			{
				JNSD jnsd = this.a[i];
				if (!(jnsd.a() is SeparatorCommand))
				{
					if (jnsd is JNSAF && ((JNSAF)jnsd).SelectLastItem())
					{
						return true;
					}
					base.a().ActiveInputItem = jnsd;
					return true;
				}
				else
				{
					i--;
				}
			}
			return false;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0002C734 File Offset: 0x0002A934
		bool JNSAF.SelectFirstItem()
		{
			foreach (JNSD jnsd in this.a)
			{
				if (!(jnsd.a() is SeparatorCommand))
				{
					if (jnsd is JNSAF && ((JNSAF)jnsd).SelectFirstItem())
					{
						return true;
					}
					base.a().ActiveInputItem = jnsd;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0002C7B4 File Offset: 0x0002A9B4
		bool JNSAF.MoveNext(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				if (((JNSAF)this).SelectFirstItem())
				{
					return true;
				}
				if (this.a != null)
				{
					base.a().ActiveInputItem = this.a;
					return true;
				}
				return false;
			}
			else
			{
				JNSCT jnsct = this.a[selectedItem.e];
				if (jnsct.b(selectedItem))
				{
					return true;
				}
				int a_ = 0;
				int a_2 = selectedItem.e + 1;
				return this.a(a_2, a_, true);
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0002C81C File Offset: 0x0002AA1C
		bool JNSAF.MovePrevious(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				if (((JNSAF)this).SelectLastItem())
				{
					return true;
				}
				if (this.a != null)
				{
					base.a().ActiveInputItem = this.a;
					return true;
				}
				return false;
			}
			else
			{
				JNSCT jnsct = this.a[selectedItem.e];
				if (jnsct.a(selectedItem))
				{
					return true;
				}
				int a_ = 0;
				int a_2 = selectedItem.e - 1;
				return this.a(a_2, a_, false);
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0002C884 File Offset: 0x0002AA84
		bool JNSAF.MoveRight(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectFirstItem();
			}
			JNSCT jnsct = this.a[selectedItem.e];
			if (jnsct.c(selectedItem))
			{
				return true;
			}
			int a_ = selectedItem.d;
			int a_2 = selectedItem.e + 1;
			if (selectedItem.CommandType == CommandType.LargeButton)
			{
				a_ = base.a().MaxItemRows / 2;
			}
			return this.a(a_2, a_, true);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0002C8E8 File Offset: 0x0002AAE8
		bool JNSAF.MoveLeft(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectLastItem();
			}
			JNSCT jnsct = this.a[selectedItem.e];
			if (jnsct.d(selectedItem))
			{
				return true;
			}
			int a_ = selectedItem.d;
			int a_2 = selectedItem.e - 1;
			if (selectedItem.CommandType == CommandType.LargeButton)
			{
				a_ = base.a().MaxItemRows / 2;
			}
			return this.a(a_2, a_, false);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0002C94C File Offset: 0x0002AB4C
		bool JNSAF.MoveDown(JNSD selectedItem)
		{
			int num;
			if (selectedItem == null)
			{
				num = 0;
			}
			else
			{
				if (selectedItem == this.a)
				{
					return this.a.a != null && this.a.QuickAccessPosition == QuickAccessPosition.BelowRibbon && this.a.a.a(this.a.X + this.a.Width / 2);
				}
				if (selectedItem.a != this)
				{
					if (selectedItem.a is JNSAF)
					{
						return ((JNSAF)selectedItem.a).MoveDown(selectedItem);
					}
					selectedItem = selectedItem.a;
					while (selectedItem != null && selectedItem.a != this)
					{
						selectedItem = selectedItem.a;
					}
				}
				if (selectedItem == null)
				{
					return false;
				}
				num = selectedItem.e;
			}
			JNSCT jnsct = null;
			if (num >= 0 && this.a.Count > num)
			{
				jnsct = this.a[num];
			}
			if (jnsct != null)
			{
				bool flag = jnsct.e(selectedItem);
				if (!flag)
				{
					if (this.a != null)
					{
						this.a.a(this.a);
						flag = true;
					}
					else if (this.a.QuickAccessPosition == QuickAccessPosition.BelowRibbon && this.a.a != null)
					{
						flag = this.a.a.a(this.a.X + this.a.Width / 2);
					}
				}
				return flag;
			}
			return false;
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0002CA9C File Offset: 0x0002AC9C
		bool JNSAF.MoveUp(JNSD selectedItem)
		{
			int num;
			if (selectedItem == null)
			{
				num = 0;
				if (this.a != null)
				{
					this.a.a(this.a);
					return true;
				}
			}
			else
			{
				if (selectedItem.a != this)
				{
					if (selectedItem.a is JNSAF)
					{
						return ((JNSAF)selectedItem.a).MoveUp(selectedItem);
					}
					selectedItem = selectedItem.a;
					while (selectedItem != null && selectedItem.a != this)
					{
						selectedItem = selectedItem.a;
					}
				}
				if (selectedItem == null)
				{
					return false;
				}
				if (selectedItem == this.a)
				{
					selectedItem = null;
					num = 0;
				}
				else
				{
					num = selectedItem.e;
				}
			}
			JNSCT jnsct = null;
			if (num >= 0)
			{
				jnsct = this.a[num];
			}
			return jnsct != null && jnsct.f(selectedItem);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0002CB4C File Offset: 0x0002AD4C
		CommandBase JNSAF.GetCommandAt(int x, int y)
		{
			if (this.a.Contains(x, y))
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a.Contains(x, y))
					{
						if (jnsd is JNSAF)
						{
							return ((JNSAF)jnsd).GetCommandAt(x, y);
						}
						return jnsd.a();
					}
				}
				return this.a();
			}
			return null;
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0002CBDC File Offset: 0x0002ADDC
		JNSD JNSAF.GetCommandLayoutItem(CommandBase command)
		{
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd.a() == command)
				{
					return jnsd;
				}
				if (jnsd is JNSAF)
				{
					JNSD commandLayoutItem = ((JNSAF)jnsd).GetCommandLayoutItem(command);
					if (commandLayoutItem != null)
					{
						return commandLayoutItem;
					}
				}
			}
			return null;
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0002CC50 File Offset: 0x0002AE50
		void JNSAF.AddKeyTips(Graphics g, JNSF textRenderer, Font font, IList<JNSCY> keyTips, bool showToolTip)
		{
			bool useCompatibleTextRendering = base.a().UseCompatibleTextRendering;
			if (this.a != null && this.a().DialogButtonKeyTip.Length > 0)
			{
				JNSG jnsg = new JNSG(font, useCompatibleTextRendering, this.a().DialogButtonKeyTip, this.a().Ribbon.a);
				jnsg.b(true);
				jnsg.d = this.a().IsEnabled;
				if (!this.a && showToolTip)
				{
					jnsg.a(base.a().ParentControl, base.a().PointToScreen(this.a.GetKeyTipLocation(g, textRenderer, font, this.a().DialogButtonKeyTip)));
				}
				JNSCY item = new JNSCY(this.a().DialogButtonKeyTip, this.a(), this.a, jnsg, jnsg.d);
				keyTips.Add(item);
			}
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd is JNSAF)
				{
					((JNSAF)jnsd).AddKeyTips(g, textRenderer, font, keyTips, !this.a && showToolTip);
				}
				else if (jnsd.a() is JNSA)
				{
					JNSA jnsa = (JNSA)jnsd.a();
					if (jnsa.HasKeyTip)
					{
						JNSG jnsg = new JNSG(font, useCompatibleTextRendering, jnsa.KeyTip, this.a().Ribbon.a);
						jnsg.b(true);
						jnsg.d = jnsd.a().IsEnabled;
						if (!this.a && showToolTip)
						{
							jnsg.a(base.a().ParentControl, base.a().PointToScreen(jnsd.GetKeyTipLocation(g, textRenderer, font, jnsa.KeyTip)));
						}
						JNSCY item2 = new JNSCY(jnsa.KeyTip, jnsd.a(), jnsd, jnsg, jnsg.d);
						keyTips.Add(item2);
					}
				}
			}
			if (this.a)
			{
				JNSA jnsa2 = this.a();
				if (jnsa2.HasKeyTip)
				{
					JNSG jnsg = new JNSG(font, useCompatibleTextRendering, jnsa2.KeyTip, this.a().Ribbon.a);
					jnsg.b(true);
					jnsg.d = this.a().IsEnabled;
					if (showToolTip)
					{
						jnsg.a(base.a().ParentControl, base.a().PointToScreen(this.GetKeyTipLocation(g, textRenderer, font, jnsa2.KeyTip)));
					}
					JNSCY item3 = new JNSCY(jnsa2.KeyTip, this.a(), this, jnsg, jnsg.d);
					keyTips.Add(item3);
				}
			}
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0002CF14 File Offset: 0x0002B114
		void JNSAF.RemoveControls()
		{
			base.a();
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0002CF1C File Offset: 0x0002B11C
		void JNSJ.DropDown(bool selectFirstItem)
		{
			this.d();
		}

		// Token: 0x04000447 RID: 1095
		private new IList<JNSCT> a;

		// Token: 0x04000448 RID: 1096
		internal new IList<JNSCT> b;

		// Token: 0x04000449 RID: 1097
		public new bool a;

		// Token: 0x0400044A RID: 1098
		internal new int a;

		// Token: 0x0400044B RID: 1099
		internal new int b;

		// Token: 0x0400044C RID: 1100
		internal new int c;

		// Token: 0x0400044D RID: 1101
		internal new int d;

		// Token: 0x0400044E RID: 1102
		private new Rectangle a;

		// Token: 0x0400044F RID: 1103
		private new bool b;

		// Token: 0x04000450 RID: 1104
		private new int e;

		// Token: 0x04000451 RID: 1105
		private new Rectangle b;

		// Token: 0x04000452 RID: 1106
		internal new JNSBA a;

		// Token: 0x04000453 RID: 1107
		private new Ribbon a;

		// Token: 0x04000454 RID: 1108
		private new Timer a;

		// Token: 0x04000455 RID: 1109
		private new int f;

		// Token: 0x04000456 RID: 1110
		private new Rectangle c;

		// Token: 0x04000457 RID: 1111
		private new bool c;

		// Token: 0x04000458 RID: 1112
		private new bool d;
	}
}
