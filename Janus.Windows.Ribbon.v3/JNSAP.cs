using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000A6 RID: 166
	internal class JNSAP : JNSAO, JNSAF
	{
		// Token: 0x06000E16 RID: 3606 RVA: 0x0005EBA2 File Offset: 0x0005CDA2
		public JNSAP(CommandBox command, JNSAG owner, JNSD layoutItemOwner) : base(command, owner, layoutItemOwner)
		{
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0005EBAD File Offset: 0x0005CDAD
		public new CommandBox a()
		{
			return this.a as CommandBox;
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x0005EBBA File Offset: 0x0005CDBA
		public override bool Focusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x0005EBBD File Offset: 0x0005CDBD
		public override CommandType CommandType
		{
			get
			{
				return CommandType.Box;
			}
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0005EBC0 File Offset: 0x0005CDC0
		public new int a(int A_1)
		{
			if (this.a().BoxStyle == BoxStyle.Horizontal)
			{
				int num = base.a().SmallItemHeight;
				foreach (JNSD a_ in this.a)
				{
					int num2 = base.a(a_, A_1);
					if (num2 > num)
					{
						num = num2;
					}
				}
				return num;
			}
			return A_1;
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0005EC34 File Offset: 0x0005CE34
		internal override JNSM GetDropInfo(Point pt, CommandBase command)
		{
			if (this.a.Count == 0)
			{
				return new JNSM
				{
					a = this.a,
					a = 0
				};
			}
			bool flag = Control.ModifierKeys == Keys.Control;
			foreach (JNSCT jnsct in this.a)
			{
				Rectangle rectangle = jnsct.a();
				if (this.a().BoxStyle == BoxStyle.Vertical)
				{
					if (rectangle.X <= pt.X && rectangle.Right >= pt.X)
					{
						if (!flag && jnsct.a.Count == 1 && jnsct.a[0].a() == command)
						{
							return null;
						}
						JNSM jnsm;
						if (pt.Y < rectangle.Y)
						{
							jnsm = new JNSM();
							JNSD jnsd = jnsct.a[0];
							jnsm.a = new Rectangle(rectangle.X, jnsd.a.Y, rectangle.Width, jnsd.a.Height);
							jnsm.a = this.a.IndexOf(jnsd);
							return jnsm;
						}
						JNSD jnsd2 = jnsct.a[jnsct.a.Count - 1];
						jnsm = new JNSM();
						jnsm.a = new Rectangle(rectangle.X, jnsd2.a.Y + jnsd2.a.Height, rectangle.Width, jnsd2.a.Height);
						jnsm.a = this.a.IndexOf(jnsd2);
						if (flag || !jnsct.a(command))
						{
							jnsm.a++;
						}
						return jnsm;
					}
				}
				else if (rectangle.Y <= pt.Y && rectangle.Bottom >= pt.Y)
				{
					if (!flag && jnsct.a.Count == 1 && jnsct.a[0].a() == command)
					{
						return null;
					}
					JNSM jnsm;
					if (pt.X < rectangle.X)
					{
						jnsm = new JNSM();
						JNSD jnsd3 = jnsct.a[0];
						jnsm.a = new Rectangle(jnsd3.a.X, rectangle.Y, jnsd3.a.Width, rectangle.Height);
						jnsm.a = this.a.IndexOf(jnsd3);
						return jnsm;
					}
					JNSD jnsd4 = jnsct.a()[jnsct.a.Count - 1];
					jnsm = new JNSM();
					jnsm.a = new Rectangle(jnsd4.a.X + jnsd4.a.Width - 10, rectangle.Y, jnsd4.a.Width, rectangle.Height);
					jnsm.a = this.a.IndexOf(jnsd4);
					if (flag || !jnsct.a(command))
					{
						jnsm.a++;
					}
					return jnsm;
				}
			}
			return null;
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0005EF90 File Offset: 0x0005D190
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = new List<JNSD>();
			int num = 0;
			int num2 = base.a().SmallItemHeight * base.a().MaxItemRows;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int itemsSpace = this.a().ItemsSpace;
			this.a = new List<JNSCT>();
			JNSCT jnsct = null;
			if (this.a().BoxStyle == BoxStyle.Vertical)
			{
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
							num3 = num6;
							num = jnsd.a;
						}
						else if (jnsd.a > num)
						{
							num = jnsd.a;
							num3 += num6;
						}
						else
						{
							num3 += num6;
						}
						CommandType commandType = jnsd.CommandType;
						if (commandType == CommandType.ButtonGroup || commandType == CommandType.ContainerControl)
						{
							commandType = CommandType.SmallButton;
						}
						if (jnsct == null || commandType != jnsct.a)
						{
							num5 = 0;
							jnsct = new JNSCT(base.a(), commandType);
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
				}
				if (num > 0)
				{
					num4 += num;
				}
			}
			else
			{
				foreach (object obj2 in this.a().Commands)
				{
					CommandBase commandBase2 = (CommandBase)obj2;
					if (commandBase2.Visible)
					{
						JNSD jnsd = base.a(commandBase2);
						jnsd.CalculateFullItemWidth(g, textRenderer, font);
						jnsd.d = 0;
						jnsd.e = 0;
						if (jnsct == null)
						{
							CommandType commandType2 = jnsd.CommandType;
							if (commandType2 == CommandType.ButtonGroup || commandType2 == CommandType.ContainerControl)
							{
								commandType2 = CommandType.SmallButton;
							}
							jnsct = new JNSCT(base.a(), commandType2);
							this.a.Add(jnsct);
						}
						jnsct.a.Add(jnsd);
						this.a.Add(jnsd);
						num4 += jnsd.a;
					}
				}
				num4 += (this.a.Count - 1) * itemsSpace;
			}
			if (num4 == 0 && base.a().IsInDesignMode)
			{
				num4 = num2;
			}
			this.a = num4;
			this.b = this.a;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0005F27C File Offset: 0x0005D47C
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int height)
		{
			this.a = new Rectangle(left, top, width, height);
			int num = this.a.Left;
			int num2 = this.a.Top;
			int num3 = 0;
			int num4 = base.a().SmallItemHeight * base.a().MaxItemRows;
			int itemsSpace = this.a().ItemsSpace;
			if (this.a().BoxStyle == BoxStyle.Vertical)
			{
				using (IEnumerator<JNSD> enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						JNSD jnsd = enumerator.Current;
						int num5 = base.a(jnsd, base.a().SmallItemHeight * base.a().MaxItemRows);
						if (num2 + num5 > this.a.Top + num4 + 2)
						{
							num2 = this.a.Top;
							num += num3;
							num3 = 0;
						}
						jnsd.f = this.f;
						jnsd.ComputeLayout(g, textRenderer, num, num2, jnsd.b, num5);
						num2 += num5 + itemsSpace;
						if (jnsd.a.Width > num3)
						{
							num3 = jnsd.a.Width;
						}
					}
					goto IL_1A9;
				}
			}
			foreach (JNSD jnsd2 in this.a)
			{
				int itemHeight = base.a(jnsd2, base.a().SmallItemHeight * base.a().MaxItemRows);
				jnsd2.f = this.f;
				jnsd2.ComputeLayout(g, textRenderer, num, num2, jnsd2.b, itemHeight);
				num += jnsd2.a.Width + itemsSpace;
			}
			IL_1A9:
			if (this.a().CenterItems && this.a().BoxStyle == BoxStyle.Vertical)
			{
				this.a();
			}
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0005F470 File Offset: 0x0005D670
		private new void a()
		{
			int height = this.a.Height;
			foreach (JNSCT jnsct in this.a)
			{
				jnsct.a(height, this.a().ItemsSpace);
			}
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0005F4D4 File Offset: 0x0005D6D4
		public new bool a()
		{
			if (((CommandBox)base.a()).AllowAutoSizeItems)
			{
				foreach (JNSCT jnsct in this.a)
				{
					if (jnsct.a(true))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0005F53C File Offset: 0x0005D73C
		public new void a(Graphics A_1, JNSF A_2, bool A_3, Font A_4)
		{
			if (((CommandBox)base.a()).AllowAutoSizeItems)
			{
				for (int i = this.a.Count - 1; i >= 0; i--)
				{
					JNSCT jnsct = this.a[i];
					if (jnsct.a(true))
					{
						jnsct.a();
						return;
					}
				}
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0005F590 File Offset: 0x0005D790
		public override void MoveY(int y)
		{
			base.MoveY(y);
			foreach (JNSD jnsd in this.a)
			{
				jnsd.MoveY(y);
			}
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0005F5E4 File Offset: 0x0005D7E4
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

		// Token: 0x06000E23 RID: 3619 RVA: 0x0005F770 File Offset: 0x0005D970
		bool JNSAF.MoveNext(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectFirstItem();
			}
			JNSCT jnsct = this.a[selectedItem.e];
			if (jnsct.b(selectedItem))
			{
				return true;
			}
			int a_ = 0;
			int a_2 = selectedItem.e + 1;
			return this.a(a_2, a_, true);
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0005F7C0 File Offset: 0x0005D9C0
		bool JNSAF.MovePrevious(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectLastItem();
			}
			JNSCT jnsct = this.a[selectedItem.e];
			if (jnsct.a(selectedItem))
			{
				return true;
			}
			int a_ = 0;
			int a_2 = selectedItem.e - 1;
			return this.a(a_2, a_, false);
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0005F810 File Offset: 0x0005DA10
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
			return this.a(a_2, a_, true) || (this.a is JNSAF && ((JNSAF)this.a).MoveRight(this));
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x0005F898 File Offset: 0x0005DA98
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
			return this.a(a_2, a_, false) || (this.a is JNSAF && ((JNSAF)this.a).MoveLeft(this));
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0005F920 File Offset: 0x0005DB20
		bool JNSAF.MoveDown(JNSD selectedItem)
		{
			if (this.a().BoxStyle == BoxStyle.Vertical)
			{
				int num;
				if (selectedItem == null)
				{
					num = 0;
				}
				else
				{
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
				if (num >= 0)
				{
					jnsct = this.a[num];
				}
				if (jnsct != null)
				{
					return jnsct.e(selectedItem);
				}
			}
			return false;
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0005F9B4 File Offset: 0x0005DBB4
		bool JNSAF.MoveUp(JNSD selectedItem)
		{
			if (this.a().BoxStyle == BoxStyle.Vertical)
			{
				int num;
				if (selectedItem == null)
				{
					num = 0;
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
					num = selectedItem.e;
				}
				JNSCT jnsct = null;
				if (num >= 0)
				{
					jnsct = this.a[num];
				}
				if (jnsct != null)
				{
					return jnsct.f(selectedItem);
				}
			}
			return false;
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0005FA48 File Offset: 0x0005DC48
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

		// Token: 0x06000E2A RID: 3626 RVA: 0x0005FAB0 File Offset: 0x0005DCB0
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

		// Token: 0x06000E2B RID: 3627 RVA: 0x0005FB30 File Offset: 0x0005DD30
		void JNSAF.AddKeyTips(Graphics g, JNSF textRenderer, Font font, IList<JNSCY> keyTips, bool showToolTip)
		{
			bool useCompatibleTextRendering = base.a().UseCompatibleTextRendering;
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd is JNSAF)
				{
					((JNSAF)jnsd).AddKeyTips(g, textRenderer, font, keyTips, showToolTip);
				}
				else if (jnsd.a() is JNSA)
				{
					JNSA jnsa = (JNSA)jnsd.a();
					if (jnsa.HasKeyTip)
					{
						JNSG jnsg = new JNSG(font, useCompatibleTextRendering, jnsa.KeyTip, base.a().Ribbon.a);
						jnsg.b(true);
						jnsg.d = jnsd.a().IsEnabled;
						if (showToolTip)
						{
							jnsg.a(base.a().ParentControl, base.a().PointToScreen(jnsd.GetKeyTipLocation(g, textRenderer, font, jnsa.KeyTip)));
						}
						JNSCY item = new JNSCY(jnsa.KeyTip, jnsd.a(), jnsd, jnsg, jnsg.d);
						keyTips.Add(item);
					}
				}
			}
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0005FC5C File Offset: 0x0005DE5C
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
				return base.a();
			}
			return null;
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0005FCEC File Offset: 0x0005DEEC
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

		// Token: 0x06000E2E RID: 3630 RVA: 0x0005FD60 File Offset: 0x0005DF60
		void JNSAF.RemoveControls()
		{
			if (base.a() != null && base.a().ParentControl != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd is JNSAV)
					{
						Control control = ((JNSAV)jnsd).a();
						if (base.a().ParentControl.Controls.Contains(control))
						{
							base.a().ParentControl.Controls.Remove(control);
						}
					}
					else if (jnsd is JNSAF)
					{
						((JNSAF)jnsd).RemoveControls();
					}
				}
			}
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0005FE18 File Offset: 0x0005E018
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			if (base.a().IsInDesignMode)
			{
				Pen pen = new Pen(Color.Black);
				pen.DashStyle = DashStyle.Dot;
				JNSDL.a(g, pen, this.a);
				pen.Dispose();
			}
			foreach (JNSD jnsd in this.a)
			{
				Rectangle rectangle = Rectangle.Intersect(clipRectangle, jnsd.a);
				if (rectangle.Width > 0 && rectangle.Height > 0)
				{
					jnsd.Paint(g, textRenderer, colorScheme, font, foreColor, clipRectangle);
				}
			}
		}

		// Token: 0x04000717 RID: 1815
		private new IList<JNSCT> a;
	}
}
