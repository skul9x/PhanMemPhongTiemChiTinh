using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x02000088 RID: 136
	[DefaultMember("Item")]
	internal class JNSCR : IEnumerable
	{
		// Token: 0x060010DE RID: 4318 RVA: 0x00063D24 File Offset: 0x00061F24
		internal JNSCR(UIMdiTabGroup tabControl)
		{
			this.a = tabControl.PanelManager.TabbedMdiSettings.ShowCloseButton;
			this.a = tabControl.PanelManager.TabbedMdiSettings.a();
			this.b = (this.a == TabScrollButtons.UseContextMenu);
			if (this.b)
			{
				this.a = TabScrollButtons.Never;
			}
			this.a = tabControl;
			this.c = tabControl.PanelManager.TabbedMdiSettings.a();
			this.b = 7;
			this.a = new ArrayList();
			this.d();
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x00063DB8 File Offset: 0x00061FB8
		internal void a()
		{
			if (this.a != null)
			{
				this.a.CommandClick -= this.a;
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x00063E10 File Offset: 0x00062010
		internal JNSU a()
		{
			if (this.a)
			{
				return this.b;
			}
			return null;
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x00063E22 File Offset: 0x00062022
		internal JNSU b()
		{
			if (this.b)
			{
				return this.a;
			}
			return null;
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x00063E34 File Offset: 0x00062034
		internal Rectangle a(Rectangle A_1)
		{
			return this.a;
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x00063E3C File Offset: 0x0006203C
		internal void a(JNSU A_1, JNSU A_2)
		{
			int num = 0;
			if (this.a() > 0)
			{
				num = ((JNSU)this.a[0]).a().X;
			}
			this.a.Remove(A_1);
			int num2 = this.a.IndexOf(A_2);
			if (A_1.a().X < A_2.a().X)
			{
				num2++;
			}
			this.a.Insert(num2, A_1);
			foreach (object obj in this.a)
			{
				JNSU jnsu = (JNSU)obj;
				jnsu.a(new Point(num, jnsu.a().Y));
				num += jnsu.a().Width + jnsu.a();
			}
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x00063F40 File Offset: 0x00062140
		internal void a(JNSU A_1)
		{
			if (this.b)
			{
				this.a.Insert(0, A_1);
			}
			else
			{
				this.a.Add(A_1);
			}
			UICommand uicommand = new UICommand(global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + this.a.Count, A_1.a());
			uicommand.Tag = A_1;
			if (A_1.a() != null)
			{
				JNSH jnsh = A_1.a().a();
				if (jnsh != null)
				{
					uicommand.Icon = jnsh.a;
				}
			}
			this.a.Commands.Add(uicommand);
			this.a.Commands.b();
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x00063FE7 File Offset: 0x000621E7
		internal void b()
		{
			this.a.Clear();
			this.a.Commands.Clear();
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x00064004 File Offset: 0x00062204
		internal int a()
		{
			return this.a.Count;
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x00064011 File Offset: 0x00062211
		internal ItemOrientation a()
		{
			return this.a;
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x00064019 File Offset: 0x00062219
		internal void a(ItemOrientation A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x00064022 File Offset: 0x00062222
		internal int b()
		{
			if (this.a >= this.a())
			{
				this.a = this.a() - 1;
			}
			else if (this.a == -1 && this.a() > 0)
			{
				this.a = 0;
			}
			return this.a;
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x00064064 File Offset: 0x00062264
		internal void a(int A_1)
		{
			int num = this.c();
			if (A_1 >= num)
			{
				A_1 = num;
			}
			if (A_1 < 0)
			{
				if (this.a() == 0)
				{
					A_1 = -1;
				}
				else
				{
					A_1 = 0;
				}
			}
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x000640AC File Offset: 0x000622AC
		private void c()
		{
			this.d = false;
			if (this.b)
			{
				if (this.a.Count > 1)
				{
					foreach (object obj in this.a)
					{
						JNSU jnsu = (JNSU)obj;
						jnsu.b(jnsu.a().Right < this.a.Right - 1);
						if (!jnsu.c())
						{
							this.d = true;
						}
					}
					JNSU jnsu2 = this.a[0] as JNSU;
					jnsu2.b(true);
					return;
				}
			}
			else
			{
				if (this.c != null)
				{
					this.c.f = (this.d() == 0);
				}
				if (this.d != null)
				{
					if (this.a() == 0)
					{
						this.d.f = true;
					}
					else
					{
						Rectangle rectangle = this.a(this.a() - 1, false);
						if (rectangle.IsEmpty)
						{
							this.d.f = false;
						}
						else
						{
							this.d.f = (rectangle.Right < this.a.Right);
						}
					}
				}
				if ((this.c != null && !this.c.f) || (this.d != null && !this.d.f))
				{
					this.d = true;
				}
			}
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x00064224 File Offset: 0x00062424
		internal Rectangle a(int A_1, bool A_2)
		{
			if (A_1 < this.b())
			{
				return Rectangle.Empty;
			}
			Rectangle result;
			if (A_2)
			{
				result = this.a(A_1).b();
			}
			else
			{
				result = this.a(A_1).a();
			}
			int num = this.d();
			result.Offset(-num, 0);
			if (result.X > this.a.Right)
			{
				return Rectangle.Empty;
			}
			return result;
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x0006428C File Offset: 0x0006248C
		internal Rectangle a(JNSU A_1, bool A_2)
		{
			int a_ = this.a.IndexOf(A_1);
			return this.a(a_, A_2);
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x000642B0 File Offset: 0x000624B0
		internal bool a(Form A_1)
		{
			int num = this.a(A_1);
			if (num != -1)
			{
				if (num < this.b())
				{
					this.a(num);
					return true;
				}
				Rectangle rectangle = this.a(num, false);
				if (rectangle.IsEmpty || rectangle.Right > this.a.Right)
				{
					int num2 = 0;
					for (int i = num; i >= 0; i--)
					{
						num2 += this.a(i).a().Width;
						if (num2 > this.a.Width)
						{
							if (i == num)
							{
								this.a(num);
							}
							else
							{
								this.a(i + 1);
							}
							return true;
						}
					}
					this.a(0);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0006435C File Offset: 0x0006255C
		internal int c()
		{
			int num = 0;
			int i = this.a() - 1;
			while (i >= 0)
			{
				num += this.a(i).a().Width;
				if (num > this.a.Width)
				{
					if (i == this.a() - 1)
					{
						return i;
					}
					return i + 1;
				}
				else
				{
					i--;
				}
			}
			return 0;
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x000643B8 File Offset: 0x000625B8
		internal int d()
		{
			if (this.b() >= 0)
			{
				return this.a(this.a).a().X - this.b;
			}
			return 0;
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x000643F0 File Offset: 0x000625F0
		internal Size a(Graphics A_1, Font A_2, int A_3, Rectangle A_4, int A_5)
		{
			int num = this.b;
			int num2 = 0;
			int maxTabSize = this.a.PanelManager.TabbedMdiSettings.MaxTabSize;
			if (A_5 != -1)
			{
				num2 = A_5;
			}
			else
			{
				foreach (object obj in this.a)
				{
					JNSU jnsu = (JNSU)obj;
					int num3 = jnsu.a(A_1, this.c, this.a.a(jnsu.a(), jnsu.a(), false), A_2, A_3, this.a);
					if (num3 > num2)
					{
						num2 = num3;
					}
				}
			}
			foreach (object obj2 in this.a)
			{
				JNSU jnsu2 = (JNSU)obj2;
				jnsu2.a(new Point(num, 0));
				jnsu2.a(jnsu2.a(A_1, this.c, this.a.a(jnsu2.a(), jnsu2.a(), false), A_2, A_3, this.a, num2));
				if (maxTabSize > 0 && jnsu2.a().Width > maxTabSize)
				{
					jnsu2.a(new Size(maxTabSize, jnsu2.a().Height));
				}
				num += jnsu2.a().Width + jnsu2.a();
			}
			num += this.b;
			this.e = false;
			int num4 = A_4.Right - 3;
			int num5 = 16;
			int num6 = 16;
			if (this.a)
			{
				num4 -= num5;
				this.b = new JNSU(TabButtonType.Close, null, false);
				this.b.a(new Point(num4, A_4.Y + 1 + (num2 - num6) / 2));
				this.b.a(new Size(num5, num6));
				this.e = true;
			}
			else
			{
				this.b = null;
			}
			if (this.b)
			{
				num4 -= num5;
				this.a = new JNSU(TabButtonType.ActiveFiles, null, false);
				this.a.a(new Point(num4, A_4.Y + 1 + (num2 - num6) / 2));
				this.a.a(new Size(num5, num6));
				this.e = true;
			}
			else
			{
				this.a = null;
			}
			num5 = 11;
			if (this.a == TabScrollButtons.Always || (this.a == TabScrollButtons.Automatic && num4 < num))
			{
				num4 -= num5;
				this.d = new JNSU(TabButtonType.ScrollRight, null, false);
				this.d.a(new Point(num4, A_4.Y + 1 + (num2 - num6) / 2));
				this.d.a(new Size(num5, num6));
				num4 -= num5;
				this.c = new JNSU(TabButtonType.ScrollLeft, null, false);
				this.c.a(new Point(num4, A_4.Y + 1 + (num2 - num6) / 2));
				this.c.a(new Size(num5, num6));
				this.e = true;
			}
			else
			{
				this.c = null;
				this.d = null;
			}
			if (this.e)
			{
				num4 -= 3;
			}
			else
			{
				num4 = A_4.Right;
			}
			this.a = Rectangle.FromLTRB(A_4.X, A_4.Y, num4, A_4.Bottom);
			this.c();
			return new Size(num, num2);
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x0006478C File Offset: 0x0006298C
		internal bool a()
		{
			return this.e;
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x00064794 File Offset: 0x00062994
		internal JNSU c()
		{
			return this.c;
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0006479C File Offset: 0x0006299C
		internal JNSU d()
		{
			return this.d;
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x000647A4 File Offset: 0x000629A4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x000647B1 File Offset: 0x000629B1
		internal JNSU a(int A_1)
		{
			return (JNSU)this.a[A_1];
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x000647C4 File Offset: 0x000629C4
		internal int e()
		{
			return this.b;
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x000647CC File Offset: 0x000629CC
		internal void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x000647D5 File Offset: 0x000629D5
		internal Rectangle a()
		{
			return this.b;
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x000647DD File Offset: 0x000629DD
		internal void a(Rectangle A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x000647E6 File Offset: 0x000629E6
		internal JNSU e()
		{
			return this.e;
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x000647EE File Offset: 0x000629EE
		internal void b(JNSU A_1)
		{
			if (this.e != A_1)
			{
				if (this.e != null)
				{
					this.e.a = false;
				}
				this.e = A_1;
				if (this.e != null)
				{
					this.e.a = true;
				}
			}
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x00064828 File Offset: 0x00062A28
		internal JNSU a(Form A_1)
		{
			foreach (object obj in this.a)
			{
				JNSU jnsu = (JNSU)obj;
				if (jnsu.a().Form == A_1)
				{
					return jnsu;
				}
			}
			return null;
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x00064890 File Offset: 0x00062A90
		internal int a(Form A_1)
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				if (this.a(i).a().Form == A_1)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x000648CC File Offset: 0x00062ACC
		internal JNSU a(Form A_1, int A_2, int A_3)
		{
			if (this.a && this.b.a(false, A_2, A_3))
			{
				return this.b;
			}
			if (this.b && this.a != null && this.a.a(false, A_2, A_3))
			{
				return this.a;
			}
			if (this.c != null && this.c.a(false, A_2, A_3))
			{
				return this.c;
			}
			if (this.d != null && this.d.a(false, A_2, A_3))
			{
				return this.d;
			}
			int num = this.a(A_1);
			if (num != -1)
			{
				JNSU jnsu = this.a(num);
				if (jnsu.a(this.a(num, false), this.c, A_2, A_3))
				{
					return jnsu;
				}
			}
			for (int i = 0; i < this.a(); i++)
			{
				JNSU jnsu2 = this.a(i);
				if (jnsu2.a(this.a(i, false), this.c, A_2, A_3))
				{
					return jnsu2;
				}
			}
			return null;
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x000649C0 File Offset: 0x00062BC0
		private void d()
		{
			this.a = new UICommandManager();
			this.a = new UIContextMenu(this.a, global::a.a("ᒪᓌᓝᓒᓟᓎᒯᓒᓕᓎᓜᒶᓎᓗᓞ"));
			this.a.VisualStyleManager = this.a.PanelManager.VisualStyleManager;
			this.a.ColorScheme = this.a.PanelManager.ColorScheme;
			switch (this.a.PanelManager.TabbedMdiSettings.a())
			{
			case PanelVisualStyle.Office2003:
				this.a.VisualStyle = VisualStyle.Office2003;
				break;
			case PanelVisualStyle.VS2005:
				this.a.VisualStyle = VisualStyle.VS2005;
				break;
			default:
				this.a.VisualStyle = VisualStyle.OfficeXP;
				break;
			}
			this.a.CommandClick += this.a;
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x00064A90 File Offset: 0x00062C90
		internal bool b()
		{
			return this.f;
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x00064A98 File Offset: 0x00062C98
		internal void a(bool A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				this.a.Invalidate(this.a.a());
			}
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x00064AC0 File Offset: 0x00062CC0
		internal void e()
		{
			Point point = new Point(this.a.a().X, this.a.a().Bottom);
			this.a(true);
			PanelVisualStyle visualStyle = this.a.PanelManager.TabbedMdiSettings.VisualStyle;
			if (visualStyle == PanelVisualStyle.UseDefault)
			{
				visualStyle = this.a.PanelManager.VisualStyle;
			}
			switch (visualStyle)
			{
			case PanelVisualStyle.Standard:
				this.a.VisualStyle = VisualStyle.OfficeXP;
				break;
			case PanelVisualStyle.Office2003:
				this.a.VisualStyle = VisualStyle.Office2003;
				break;
			case PanelVisualStyle.VS2005:
				this.a.VisualStyle = VisualStyle.VS2005;
				break;
			case PanelVisualStyle.Office2007:
				this.a.VisualStyle = VisualStyle.Office2007;
				break;
			}
			if (this.a.PanelManager.UseThemes)
			{
				this.a.UseThemes = InheritableBoolean.True;
			}
			else
			{
				this.a.UseThemes = InheritableBoolean.False;
			}
			this.a.Office2007ColorScheme = this.a.PanelManager.Office2007ColorScheme;
			this.a.Office2007CustomColor = this.a.PanelManager.Office2007CustomColor;
			point = this.a.PointToScreen(point);
			this.a.Show(point);
			this.a(false);
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x00064C04 File Offset: 0x00062E04
		private void a(object A_1, CommandEventArgs A_2)
		{
			JNSU jnsu = A_2.Command.Tag as JNSU;
			if (jnsu != null)
			{
				if (jnsu.a().Right > this.a.Right - 1)
				{
					this.a.b(jnsu.a());
				}
				this.a.c(jnsu);
			}
		}

		// Token: 0x0400062D RID: 1581
		internal bool a;

		// Token: 0x0400062E RID: 1582
		internal bool b;

		// Token: 0x0400062F RID: 1583
		private JNSU a;

		// Token: 0x04000630 RID: 1584
		private JNSU b;

		// Token: 0x04000631 RID: 1585
		private UIMdiTabGroup a;

		// Token: 0x04000632 RID: 1586
		private ArrayList a;

		// Token: 0x04000633 RID: 1587
		private ItemOrientation a;

		// Token: 0x04000634 RID: 1588
		private bool c;

		// Token: 0x04000635 RID: 1589
		private TabScrollButtons a;

		// Token: 0x04000636 RID: 1590
		private UIContextMenu a;

		// Token: 0x04000637 RID: 1591
		private UICommandManager a;

		// Token: 0x04000638 RID: 1592
		internal bool d;

		// Token: 0x04000639 RID: 1593
		private int a;

		// Token: 0x0400063A RID: 1594
		private Rectangle a;

		// Token: 0x0400063B RID: 1595
		private JNSU c;

		// Token: 0x0400063C RID: 1596
		private JNSU d;

		// Token: 0x0400063D RID: 1597
		private bool e;

		// Token: 0x0400063E RID: 1598
		private int b;

		// Token: 0x0400063F RID: 1599
		private Rectangle b;

		// Token: 0x04000640 RID: 1600
		private JNSU e;

		// Token: 0x04000641 RID: 1601
		private bool f;
	}
}
