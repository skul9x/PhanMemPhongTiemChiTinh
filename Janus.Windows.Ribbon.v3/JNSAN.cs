using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000A3 RID: 163
	internal partial class JNSAN : JNSAM
	{
		// Token: 0x06000DC6 RID: 3526 RVA: 0x0005B578 File Offset: 0x00059778
		public JNSAN(ControlBoxMenu controlBoxMenu) : base(controlBoxMenu.Ribbon, null, null, null)
		{
			this.a = controlBoxMenu;
			this.a = controlBoxMenu.Ribbon;
			this.c = new Size(12, 24);
			this.g = 18;
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0005B62C File Offset: 0x0005982C
		private new void a()
		{
			this.a = new List<JNSD>();
			if (this.a != null)
			{
				foreach (JNSD item in this.a.a)
				{
					this.a.Add(item);
				}
			}
			if (this.b != null)
			{
				foreach (JNSD item2 in this.b.a)
				{
					this.a.Add(item2);
				}
			}
			if (this.c != null)
			{
				for (int i = this.c.a.Count - 1; i >= 0; i--)
				{
					this.a.Add(this.c.a[i]);
				}
			}
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0005B72C File Offset: 0x0005992C
		public override void DropCommand(DropDownCommand cmd)
		{
			if (cmd.j() is DropDownCommand && cmd.j() != base.d())
			{
				this.DropCommand(cmd.j() as DropDownCommand);
				if (base.i() != null)
				{
					base.i().DropCommand(cmd);
				}
				return;
			}
			foreach (object obj in this.a)
			{
				JNSD jnsd = (JNSD)obj;
				if (jnsd is JNSU)
				{
					JNSU jnsu = (JNSU)jnsd;
					using (IEnumerator<JNSD> enumerator2 = jnsu.a.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							JNSD jnsd2 = enumerator2.Current;
							if (jnsd2.a() == cmd && jnsd2.HasChildren)
							{
								this.ShowChildMenu(jnsd2, true);
								return;
							}
						}
						continue;
					}
				}
				if (jnsd.a() == cmd && jnsd.HasChildren)
				{
					this.ShowChildMenu(jnsd, true);
					break;
				}
			}
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x0005B844 File Offset: 0x00059A44
		public override void ComputeMenuBounds(Graphics g)
		{
			int num = 0;
			this.a = new ArrayList();
			JNSF jnsf = new JNSF(!this.a.UseCompatibleTextRendering);
			jnsf.c(true);
			int num2 = this.c.Height;
			this.d = 0;
			int num3 = 0;
			int num4 = 0;
			this.a = 0;
			if (this.a.LeftCommands.Count > 0 || this.m)
			{
				this.a = new JNSU(this.a.LeftCommands, this, this, this.a.SmallItemHeight, ControlBoxPanelType.Left);
				this.a.CalculateFullItemWidth(g, jnsf, this.Font);
				if (this.a.LeftPanelWidth > 0 && this.a.a.Count > 0)
				{
					this.a.a = this.a.LeftPanelWidth;
				}
				if (this.a.a > 0)
				{
					this.a.Add(this.a);
					num += this.a.a;
					num3 = this.a.a(this.a.SmallItemHeight);
				}
				else
				{
					this.a = null;
				}
			}
			else
			{
				this.a = null;
			}
			if (this.a.RightCommands.Count > 0 || this.m)
			{
				this.b = new JNSU(this.a.RightCommands, this, this, this.a.SmallItemHeight, ControlBoxPanelType.Right);
				this.b.CalculateFullItemWidth(g, jnsf, this.Font);
				if (this.a.RightPanelWidth > 0 && this.b.a.Count > 0)
				{
					this.b.a = this.a.RightPanelWidth;
				}
				if (this.b.a > 0)
				{
					this.a.Add(this.b);
					num += this.b.a;
					num4 = this.b.a(this.a.SmallItemHeight);
				}
				else
				{
					this.b = null;
				}
			}
			else
			{
				this.b = null;
			}
			if (this.a.BottomCommands.Count > 0 || this.m)
			{
				this.c = new JNSU(this.a.BottomCommands, this, this, this.a.SmallItemHeight, ControlBoxPanelType.Bottom);
				this.c.CalculateFullItemWidth(g, jnsf, this.Font);
				if (this.c.a > 0)
				{
					this.a.Add(this.c);
					this.a = this.c.a(this.a.SmallItemHeight) + 1;
					if (this.c.a > num)
					{
						num = this.c.a;
					}
				}
				else
				{
					this.c = null;
				}
			}
			else
			{
				this.c = null;
			}
			if (num4 > num3)
			{
				num2 += num4;
			}
			else
			{
				num2 += num3;
			}
			this.a();
			num2 += this.a;
			num += this.c.Width;
			Size size = new Size(num, num2);
			Point location = base.a(size);
			if (size.Height > this.a)
			{
				size.Height = this.a;
				size.Width += SystemInformation.VerticalScrollBarWidth;
				location = base.a(size);
				this.j = true;
			}
			base.Bounds = new Rectangle(location, size);
			this.ComputeLayout(g, jnsf);
			this.b = false;
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0005BBBC File Offset: 0x00059DBC
		public override void ComputeLayout(Graphics g, JNSF textRenderer)
		{
			base.SuspendLayout();
			this.a = base.ClientRectangle;
			this.a.Inflate(-this.c.Width / 2, 0);
			this.a.Height = this.a.Height - (this.c.Height + this.a);
			this.a.Y = this.a.Y + this.g;
			int left = this.a.Left;
			int top = this.a.Top;
			int height = this.a.Height;
			int num = left;
			if (this.a != null)
			{
				this.a.ComputeLayout(g, textRenderer, num, top, this.a.a, height);
				num += this.a.a;
			}
			if (this.b != null)
			{
				this.b.ComputeLayout(g, textRenderer, num, top, this.b.a, height);
			}
			if (this.c != null)
			{
				this.c.ComputeLayout(g, textRenderer, left, this.a.Bottom + 4, this.a.Width, this.a.SmallItemHeight);
			}
			if (this.FocusItem == null && this.c)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.b && jnsd.CommandType != CommandType.Separator && (jnsd.CommandType != CommandType.Gallery || ((JNSCG)jnsd).c()))
					{
						this.FocusItem = jnsd;
						break;
					}
				}
				this.c = false;
			}
			base.ResumeLayout();
			this.a = false;
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0005BD80 File Offset: 0x00059F80
		internal override void ShowChildMenu(JNSD item, bool selectItem)
		{
			if ((base.i() == null || base.i().a.a() != item.a()) && base.a(CommandCloseReason.CommandFocused))
			{
				DropDownCommand dropDownCommand = item.a() as DropDownCommand;
				if (dropDownCommand != null && dropDownCommand.c())
				{
					JNSAM jnsam = new JNSAM(this, dropDownCommand.Commands, item, item.a() as DropDownCommand);
					if (this.a != null && this.a.a.Contains(item))
					{
						if (this.b != null)
						{
							jnsam.b = new Size(this.b.a.Width - 4, this.a.Height);
							jnsam.c = base.PointToScreen(new Point(this.a.a.Right, this.a.a.Top));
						}
						else if (this.a.RightPanelWidth > 0)
						{
							jnsam.b = new Size(this.a.RightPanelWidth - 4, this.a.Height);
							jnsam.c = base.PointToScreen(new Point(this.a.a.Right, this.a.a.Top));
						}
						jnsam.a = CommandSizeStyle.Large;
					}
					jnsam.d = false;
					jnsam.e = false;
					jnsam.c = selectItem;
					jnsam.a(base.PointToScreen(item.a.Location));
				}
			}
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0005BF0C File Offset: 0x0005A10C
		protected override void DrawBorder(Graphics g)
		{
			Rectangle a_ = base.ClientRectangle;
			using (Pen pen = new Pen(this.a.ce))
			{
				a_ = JNSDL.a(g, pen, a_);
			}
			using (Pen pen2 = new Pen(this.a.cf))
			{
				a_ = JNSDL.a(g, pen2, a_);
			}
			int num = (this.c.Width - 8) / 2;
			int num2 = 14;
			int num3 = 2 + this.a;
			Rectangle rectangle = new Rectangle(a_.Left, a_.Top, a_.Width, num2);
			Rectangle rect = new Rectangle(a_.Left, num2, num, a_.Height - num2 - this.a);
			Rectangle rect2 = new Rectangle(a_.Right - num, num2, num, a_.Height - num2 - this.a);
			Rectangle rect3 = new Rectangle(a_.Left, a_.Bottom - num3, a_.Width, num3);
			using (Brush brush = new SolidBrush(this.a.cg))
			{
				g.FillRectangle(brush, rect);
				g.FillRectangle(brush, rect2);
			}
			int num4 = rectangle.Height / 2;
			Rectangle rect4 = new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, num4);
			Rectangle rect5 = new Rectangle(rectangle.X, rect4.Bottom, rectangle.Width, rectangle.Bottom - rect4.Bottom);
			using (Brush brush2 = new LinearGradientBrush(rect4, this.a.ch, this.a.ci, LinearGradientMode.Vertical))
			{
				g.FillRectangle(brush2, rect4);
			}
			using (Brush brush3 = new LinearGradientBrush(rect5, this.a.cj, this.a.ck, LinearGradientMode.Vertical))
			{
				g.FillRectangle(brush3, rect5);
			}
			if (num3 >= 4)
			{
				num4 = num3 / 2;
				rect4 = new Rectangle(rect3.X, rect3.Y, rect3.Width, num4 - 1);
				rect5 = new Rectangle(rect3.X, rect4.Bottom, rect3.Width, rect3.Bottom - rect4.Bottom);
				using (Brush brush4 = new LinearGradientBrush(rect4, this.a.cl, this.a.cm, LinearGradientMode.Vertical))
				{
					g.FillRectangle(brush4, rect4);
				}
				rect5.Y--;
				using (Brush brush5 = new LinearGradientBrush(rect5, this.a.cn, this.a.dd, LinearGradientMode.Vertical))
				{
					rect5.Y++;
					g.FillRectangle(brush5, rect5);
					goto IL_2FF;
				}
			}
			using (Brush brush6 = new SolidBrush(this.a.cg))
			{
				g.FillRectangle(brush6, rect3);
			}
			IL_2FF:
			Rectangle a_2 = new Rectangle(rect.Right, rectangle.Bottom, rect2.X - rect.Right, rect3.Top - rectangle.Bottom);
			using (Pen pen3 = new Pen(this.a.cf))
			{
				a_2 = JNSDL.a(g, pen3, a_2);
			}
			using (Pen pen4 = new Pen(this.a.ce))
			{
				a_2 = JNSDL.a(g, pen4, a_2);
			}
			this.a(g);
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0005C328 File Offset: 0x0005A528
		protected override void OnDragDrop(DragEventArgs e)
		{
			this.FocusItem = null;
			if (e.Data.GetDataPresent(typeof(JNSCO)))
			{
				JNSCO jnsco = (JNSCO)e.Data.GetData(typeof(JNSCO));
				Point point = base.PointToClient(new Point(e.X, e.Y));
				JNSD jnsd = base.a(point.X, point.Y);
				if (jnsd != null && jnsd != jnsco.a())
				{
					if (this.a.a.Contains(jnsd))
					{
						int num = this.a.a.IndexOf(jnsd);
						if (this.a.LeftCommands.Contains(jnsco.a().a()))
						{
							this.a.LeftCommands.a(num, jnsco.a().a());
						}
						else
						{
							this.a.a(jnsco.a().a());
							this.a.LeftCommands.Insert(num, jnsco.a().a());
						}
					}
					else if (this.b.a.Contains(jnsd))
					{
						int num = this.b.a.IndexOf(jnsd);
						if (this.a.RightCommands.Contains(jnsco.a().a()))
						{
							this.a.RightCommands.a(num, jnsco.a().a());
						}
						else
						{
							this.a.a(jnsco.a().a());
							this.a.RightCommands.Insert(num, jnsco.a().a());
						}
					}
					else if (this.c.a.Contains(jnsd))
					{
						int num = this.c.a.IndexOf(jnsd);
						if (this.a.BottomCommands.Contains(jnsco.a().a()))
						{
							this.a.BottomCommands.a(num, jnsco.a().a());
						}
						else
						{
							this.a.a(jnsco.a().a());
							this.a.BottomCommands.Insert(num, jnsco.a().a());
						}
					}
					base.y();
				}
			}
			base.OnDragDrop(e);
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0005C58C File Offset: 0x0005A78C
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.ClientRectangle.Width <= 0 || base.ClientRectangle.Height <= 0)
			{
				return;
			}
			using (Brush brush = new SolidBrush(this.a.m))
			{
				e.Graphics.FillRectangle(brush, base.ClientRectangle);
			}
			this.DrawBorder(e.Graphics);
			if (this.a != null && this.a.Count > 0)
			{
				JNSF jnsf = new JNSF(!this.a.UseCompatibleTextRendering);
				jnsf.c(true);
				if (this.b)
				{
					this.ComputeMenuBounds(e.Graphics);
				}
				if (this.a)
				{
					this.ComputeLayout(e.Graphics, jnsf);
				}
				Color foreColor = this.ForeColor;
				if (base.a() != null)
				{
					foreColor = base.a().ForeColorDark;
				}
				foreach (object obj in this.a)
				{
					JNSD jnsd = (JNSD)obj;
					jnsd.Paint(e.Graphics, jnsf, this.a.ColorScheme, this.Font, foreColor, e.ClipRectangle);
				}
			}
			if (this.a != null && this.b != null)
			{
				using (Pen pen = new Pen(this.a.o))
				{
					e.Graphics.DrawLine(pen, this.a.a.Right, this.a.a.Top, this.a.a.Right, this.a.a.Bottom - 1);
				}
			}
			if (this.m)
			{
				base.a(e.Graphics);
			}
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0005C790 File Offset: 0x0005A990
		private new void a(Graphics A_1)
		{
			if (this.a.a != null)
			{
				Rectangle rectangle = this.a.b;
				if (this.a.h())
				{
					rectangle.Y -= this.a.j;
				}
				if (this.a.a.Pushed || this.a.a.a())
				{
					JNSBL.b(A_1, rectangle, this.a);
				}
				else if (this.a.a.Hot || this.a.a.Active || this.a.a.c)
				{
					if (this.a.a.c != 255)
					{
						JNSBL.a(A_1, rectangle, this.a);
					}
					JNSBL.a(A_1, rectangle, this.a.a.c, this.a);
				}
				else
				{
					JNSBL.a(A_1, rectangle, this.a);
				}
				if (this.a.m() != null)
				{
					Rectangle a_ = rectangle;
					a_.Inflate(-6, -6);
					a_.X++;
					a_.Y++;
					JNSDL.a(A_1, this.a.m().Icon, a_, true, SystemColors.Window, this.a.j());
				}
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0005C8FC File Offset: 0x0005AAFC
		public override void HandleKeyLeft()
		{
			if (this.FocusItem != null && base.i() == null)
			{
				if (this.b != null && this.b.a.Contains(this.FocusItem))
				{
					if (this.a != null)
					{
						int a_ = this.a.a.X + 4;
						int a_2 = this.FocusItem.a.Top + this.FocusItem.a.Height / 2;
						JNSD jnsd = this.a.a(a_, a_2);
						if (jnsd == null)
						{
							this.FocusItem = this.a.c();
						}
						if (jnsd != null)
						{
							this.FocusItem = jnsd;
						}
					}
					return;
				}
				if (this.a != null && this.a.a.Contains(this.FocusItem))
				{
					if (this.b != null)
					{
						int a_3 = this.b.a.X + 4;
						int a_4 = this.FocusItem.a.Top + this.FocusItem.a.Height / 2;
						JNSD jnsd2 = this.b.a(a_3, a_4);
						if (jnsd2 == null)
						{
							this.FocusItem = this.b.c();
						}
						if (jnsd2 != null)
						{
							this.FocusItem = jnsd2;
						}
					}
					return;
				}
				if (this.c != null && this.c.a.Contains(this.FocusItem))
				{
					int num = this.c.a.IndexOf(this.FocusItem);
					for (int i = num - 1; i >= 0; i--)
					{
						if (this.c.a[i].a)
						{
							this.FocusItem = this.c.a[i];
							return;
						}
					}
					for (int j = this.c.a.Count - 1; j >= 0; j--)
					{
						if (this.c.a[j].a)
						{
							this.FocusItem = this.c.a[j];
							return;
						}
					}
				}
			}
			if (this.a is JNSAM)
			{
				base.b(CommandCloseReason.Keyboard);
			}
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0005CB30 File Offset: 0x0005AD30
		public override void HandleKeyRight()
		{
			if (this.FocusItem != null && base.i() == null)
			{
				if (this.FocusItem.b && this.FocusItem.HasChildren)
				{
					this.ShowChildMenu(this.FocusItem, true);
					return;
				}
				if (this.a != null && this.a.a.Contains(this.FocusItem))
				{
					if (this.b != null)
					{
						int a_ = this.b.a.X + 4;
						int a_2 = this.FocusItem.a.Top + this.FocusItem.a.Height / 2;
						JNSD jnsd = this.b.a(a_, a_2);
						if (jnsd == null)
						{
							this.FocusItem = this.b.c();
						}
						if (jnsd != null)
						{
							this.FocusItem = jnsd;
						}
					}
					return;
				}
				if (this.b != null && this.b.a.Contains(this.FocusItem))
				{
					if (this.a != null)
					{
						int a_3 = this.a.a.X + 4;
						int a_4 = this.FocusItem.a.Top + this.FocusItem.a.Height / 2;
						JNSD jnsd2 = this.a.a(a_3, a_4);
						if (jnsd2 == null)
						{
							this.FocusItem = this.a.c();
						}
						if (jnsd2 != null)
						{
							this.FocusItem = jnsd2;
						}
					}
					return;
				}
				if (this.c != null && this.c.a.Contains(this.FocusItem))
				{
					int num = this.c.a.IndexOf(this.FocusItem);
					for (int i = num + 1; i < this.c.a.Count; i++)
					{
						if (this.c.a[i].a)
						{
							this.FocusItem = this.c.a[i];
							return;
						}
					}
					for (int j = 0; j < this.c.a.Count; j++)
					{
						if (this.c.a[j].a)
						{
							this.FocusItem = this.c.a[j];
							return;
						}
					}
				}
			}
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0005CD84 File Offset: 0x0005AF84
		public override void SelectPrevious()
		{
			int num = -1;
			if (this.FocusItem != null)
			{
				num = this.a.IndexOf(this.FocusItem) - 1;
			}
			int count = this.a.Count;
			if (count <= 0)
			{
				return;
			}
			if (num < 0)
			{
				num = this.a.Count - 1;
			}
			int i = num;
			while (i >= 0)
			{
				JNSD jnsd = this.a[i];
				if (jnsd.CommandType == CommandType.Separator)
				{
					if (num == 0)
					{
						jnsd = this.b();
						if (jnsd == null)
						{
							return;
						}
						goto IL_8A;
					}
				}
				else if (jnsd.CommandType != CommandType.Gallery || ((JNSCG)jnsd).b())
				{
					goto IL_8A;
				}
				i--;
				continue;
				IL_8A:
				this.FocusItem = jnsd;
				if (jnsd.a.Bottom > this.a.Bottom)
				{
					base.a(base.f() + (jnsd.a.Bottom - this.a.Bottom));
					return;
				}
				if (jnsd.a.Top < this.a.Top)
				{
					base.a(base.f() - (this.a.Top - jnsd.a.Top));
					return;
				}
				break;
			}
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x0005CEA8 File Offset: 0x0005B0A8
		public override void SelectNext()
		{
			int num = 0;
			if (this.FocusItem != null)
			{
				num = this.a.IndexOf(this.FocusItem) + 1;
			}
			int num2 = this.a.Count;
			if (num2 <= 0)
			{
				return;
			}
			JNSD jnsd = this.a[num2 - 1];
			if (jnsd.CommandType == CommandType.Separator)
			{
				num2--;
			}
			if (num > num2 - 1)
			{
				this.FocusItem = null;
				this.c = true;
				base.a(0);
				base.x();
				return;
			}
			for (int i = num; i < num2; i++)
			{
				JNSD jnsd2 = this.a[i];
				if (jnsd2.CommandType != CommandType.Separator)
				{
					if (jnsd2.CommandType != CommandType.Gallery || ((JNSCG)jnsd2).c())
					{
						this.FocusItem = jnsd2;
						if (jnsd2.a.Bottom > this.a.Bottom)
						{
							base.a(base.f() + (jnsd2.a.Bottom - this.a.Bottom));
							return;
						}
						break;
					}
				}
				else if (num == num2 - 1)
				{
					this.FocusItem = null;
					this.c = true;
					base.a(0);
					base.x();
				}
			}
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0005CFD0 File Offset: 0x0005B1D0
		private new JNSD b()
		{
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				JNSD jnsd = (JNSD)this.a[i];
				if (jnsd.CommandType != CommandType.Separator)
				{
					return jnsd;
				}
			}
			return null;
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0005D014 File Offset: 0x0005B214
		internal override IList<JNSCY> GetKeyTips(Graphics g, JNSF textRenderer)
		{
			if (base.i() != null)
			{
				return base.i().GetKeyTips(g, textRenderer);
			}
			IList<JNSCY> list = new List<JNSCY>();
			if (base.a() != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a() is JNSA)
					{
						JNSA jnsa = (JNSA)jnsd.a();
						if (jnsa.HasKeyTip)
						{
							Point keyTipLocation = jnsd.GetKeyTipLocation(g, textRenderer, this.Font, jnsa.KeyTip);
							if (keyTipLocation.Y < base.ClientRectangle.Bottom && keyTipLocation.Y >= base.ClientRectangle.Top)
							{
								JNSG jnsg = new JNSG(this.Font, this.a.UseCompatibleTextRendering, jnsa.KeyTip, this.a);
								jnsg.d = jnsd.a().IsEnabled;
								jnsg.b(true);
								jnsg.a(this.a.ParentControl, base.PointToScreen(keyTipLocation));
								JNSCY item = new JNSCY(jnsa.KeyTip, jnsd.a(), jnsd, jnsg, jnsg.d);
								list.Add(item);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0005D180 File Offset: 0x0005B380
		internal override bool OnComponentSelected(ISelectionService sS)
		{
			base.b(false);
			if (sS != null && sS.SelectionCount > 0)
			{
				foreach (object obj in sS.GetSelectedComponents())
				{
					Component component = (Component)obj;
					if (component is CommandBase)
					{
						CommandBase commandBase = component as CommandBase;
						if (base.d() == component)
						{
							base.d(null);
							return true;
						}
						bool flag = commandBase is GalleryItem;
						foreach (JNSD jnsd in this.a)
						{
							if (flag)
							{
								if (jnsd.a() == commandBase.j())
								{
									base.d(null);
									return true;
								}
							}
							else if (jnsd.a() == commandBase)
							{
								base.d(jnsd);
								return true;
							}
						}
					}
				}
				base.d(null);
				if (base.i() != null)
				{
					if (!base.i().OnComponentSelected(sS))
					{
						base.m();
					}
					return false;
				}
				base.m();
				return false;
			}
			base.d(null);
			if (base.i() != null)
			{
				base.i().OnComponentSelected(sS);
				return false;
			}
			return false;
		}

		// Token: 0x04000701 RID: 1793
		private new int a;
	}
}
