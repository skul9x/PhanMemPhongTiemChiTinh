using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000019 RID: 25
	internal partial class JNSAM : Form, JNSAG, JNST
	{
		// Token: 0x06000436 RID: 1078 RVA: 0x000140B8 File Offset: 0x000122B8
		public JNSAM(JNSAG owner, CommandCollection commands, JNSD item, DropDownCommand parentCommand)
		{
			this.G();
			if (item != null)
			{
				item.Active = true;
				if (item is JNSE)
				{
					((JNSE)item).a(true);
				}
			}
			base.FormBorderStyle = FormBorderStyle.None;
			base.ShowInTaskbar = false;
			this.a = owner;
			this.a.ChildMenu = this;
			this.a = commands;
			this.a = DropDownResizeMode.None;
			this.a = parentCommand;
			if (parentCommand != null)
			{
				if (parentCommand != null)
				{
					this.b = parentCommand.MaxDropDownItems;
					if (parentCommand.AllowDropDownResize)
					{
						this.a = DropDownResizeMode.Height;
					}
				}
				if (parentCommand is Gallery)
				{
					if (this.a == DropDownResizeMode.Height && ((Gallery)parentCommand).AllowResizeColumns)
					{
						this.a = DropDownResizeMode.Both;
					}
				}
				else
				{
					this.a = PopupMenuType.CommandList;
				}
			}
			else if (item != null && item.a() is RibbonGroup)
			{
				this.a = PopupMenuType.RibbonGroupCommands;
			}
			this.Font = this.a.Font;
			if (this.a() != null)
			{
				this.a = this.a().a;
			}
			if (this.a == null)
			{
				this.a = new JanusSuperTip();
				this.a.Font = this.Font;
			}
			this.e = -1;
			this.m = this.a.IsInDesignMode;
			this.a = this.a.ColorScheme;
			this.f = (this.a.RightToLeft == RightToLeft.Yes);
			this.a = item;
			this.h = 0;
			this.d = true;
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			base.SetStyle(ControlStyles.ContainerControl, true);
			base.SetStyle(ControlStyles.Selectable, false);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00014285 File Offset: 0x00012485
		internal Ribbon a()
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a is JNSAM)
			{
				return ((JNSAM)this.a).a();
			}
			return this.a as Ribbon;
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x000142BF File Offset: 0x000124BF
		internal RibbonStatusBar b()
		{
			if (this.a is JNSAM)
			{
				return ((JNSAM)this.a).b();
			}
			return this.a as RibbonStatusBar;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000142EA File Offset: 0x000124EA
		internal RibbonContextMenu c()
		{
			if (this.a is JNSAM)
			{
				return ((JNSAM)this.a).c();
			}
			return this.a as RibbonContextMenu;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00014315 File Offset: 0x00012515
		bool JNST.CanAddCommand(CommandType commandType)
		{
			return true;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00014318 File Offset: 0x00012518
		void JNST.AddNewCommand(CommandBase command, bool editItem)
		{
			JNSQ jnsq = this.d() as JNSQ;
			if (jnsq == null && this.a is RibbonContextMenu)
			{
				jnsq = (this.a as JNSQ);
			}
			this.a(command, jnsq, editItem);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00014356 File Offset: 0x00012556
		Point JNST.PointToScreen(Point clientPoint)
		{
			return base.PointToScreen(clientPoint);
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0001435F File Offset: 0x0001255F
		Control JNST.Control
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00014362 File Offset: 0x00012562
		ImageList JNST.DesingerImageList
		{
			get
			{
				if (this.a() != null)
				{
					return this.a().e;
				}
				return null;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0001437C File Offset: 0x0001257C
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				if (!this.m)
				{
					createParams.Parent = IntPtr.Zero;
					createParams.Style = int.MinValue;
					createParams.Style |= 67108864;
					createParams.Style |= 33554432;
					createParams.ExStyle += 8;
					createParams.ExStyle += 128;
					if (Environment.OSVersion.Platform != PlatformID.Win32NT)
					{
						createParams.ExStyle += 134217728;
					}
					else if (Environment.OSVersion.Version.Major > 4)
					{
						createParams.ExStyle += 134217728;
					}
				}
				return createParams;
			}
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0001443B File Offset: 0x0001263B
		internal CommandBase d()
		{
			return this.a;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00014443 File Offset: 0x00012643
		internal JNSBC e()
		{
			return this.a;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0001444B File Offset: 0x0001264B
		internal void a(JNSBC A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00014454 File Offset: 0x00012654
		internal int f()
		{
			return this.c;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0001445C File Offset: 0x0001265C
		internal void a(int A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.x();
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00014474 File Offset: 0x00012674
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x000144C6 File Offset: 0x000126C6
		public override Cursor Cursor
		{
			get
			{
				if (!base.IsDisposed && !base.Disposing)
				{
					Point pt = base.PointToClient(Cursor.Position);
					if (this.d.Contains(pt))
					{
						if (this.a == DropDownResizeMode.Height)
						{
							return Cursors.SizeNS;
						}
						return Cursors.SizeNWSE;
					}
				}
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x000144CF File Offset: 0x000126CF
		public int g()
		{
			return this.e;
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x000144D7 File Offset: 0x000126D7
		public void b(int A_1)
		{
			this.e = A_1;
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x000144E0 File Offset: 0x000126E0
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x000144E8 File Offset: 0x000126E8
		internal virtual JNSD FocusItem
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (this.b != null)
					{
						if (value == null && this.i() != null && this.b == this.a.a)
						{
							return;
						}
						this.b.Hot = false;
						if (value != null)
						{
							this.v();
						}
						if (this.b.a() is JNSP)
						{
							((JNSP)this.b.a()).InvokeMouseLeave();
						}
					}
					if (value != null)
					{
						if (value.a() is JNSP)
						{
							((JNSP)value.a()).InvokeMouseEnter();
						}
						if (!value.Focusable)
						{
							value = null;
						}
					}
					this.b = value;
					if (this.b != null)
					{
						if (this.a is JNSAM)
						{
							((JNSAM)this.a).FocusItem = null;
						}
						if (this.i() != null && value != null)
						{
							if (this.i().a != value)
							{
								this.c(400);
							}
							else
							{
								this.w();
							}
						}
						if (this.b != this.h())
						{
							if (this.i() != null && this.a.a == this.b)
							{
								this.a(this.b);
							}
							else
							{
								this.a(null);
							}
						}
						this.b.Hot = true;
					}
					this.b(this.b);
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00014647 File Offset: 0x00012847
		public JNSD h()
		{
			return this.d;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00014650 File Offset: 0x00012850
		public void a(JNSD A_1)
		{
			if (this.d != A_1)
			{
				if (this.d != null)
				{
					this.d.Selected = false;
				}
				this.d = A_1;
				if (this.d != null)
				{
					this.v();
					this.w();
					this.d.Selected = true;
				}
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000146A1 File Offset: 0x000128A1
		internal JNSAM i()
		{
			return this.a;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x000146AC File Offset: 0x000128AC
		internal void a(JNSAM A_1)
		{
			if (this.a != A_1)
			{
				this.w();
				if (this.a != null)
				{
					JNSAU.a(this.a.Handle, 200U, 589824U);
					this.a.b(new CommandEventHandler(this.b));
					this.a.Dispose();
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a(new CommandEventHandler(this.b));
				}
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00014733 File Offset: 0x00012933
		internal void j()
		{
			base.Show();
			base.BringToFront();
			if (this.i() != null)
			{
				this.i().Show();
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00014754 File Offset: 0x00012954
		internal void k()
		{
			base.Hide();
			if (this.i() != null)
			{
				this.i().Hide();
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00014770 File Offset: 0x00012970
		internal void a(Point A_1)
		{
			try
			{
				base.AccessibilityNotifyClients(AccessibleEvents.SystemMenuPopupStart, 0);
			}
			catch
			{
			}
			if (base.IsDisposed || base.Disposing)
			{
				return;
			}
			if (this.a is MdiListCommand)
			{
				this.l();
			}
			if (this.a != null)
			{
				this.c = new Rectangle(A_1, this.a.a.Size);
			}
			else
			{
				this.c = new Rectangle(A_1, this.d);
			}
			this.b = this.c;
			Graphics graphics = base.CreateGraphics();
			this.ComputeMenuBounds(graphics);
			graphics.Dispose();
			if (this.a != null && this.a.Count == 0 && base.Controls.Count == 0)
			{
				this.m();
				return;
			}
			JNSAU.a(base.Handle, 4);
			if (Control.MouseButtons != MouseButtons.None)
			{
				this.h = true;
			}
			if (this.o)
			{
				JNSAU.f(base.Handle);
				this.o = false;
			}
			if (this.a == null && !this.m && JNSDL.a())
			{
				this.a = new JNSDI(this.a.eg);
				Point location = base.Location;
				Size size = new Size(base.Bounds.Width + 4, base.Bounds.Height + 4);
				Point location2 = base.PointToClient(this.b.Location);
				this.a.a = new Rectangle(location2, this.b.Size);
				this.a.a(new Rectangle(location, size));
			}
			this.OnDropDown(new CommandEventArgs(this.d()));
			if (this.a != null && this.a.a() is DropDownCommand)
			{
				((DropDownCommand)this.a.a()).d();
			}
			if (!this.m)
			{
				JNSAU.b();
				this.p();
				if (!base.IsDisposed)
				{
					this.m();
					return;
				}
			}
			else
			{
				base.Owner = this.a.ParentForm;
				if (base.Owner == null)
				{
					base.TopMost = true;
				}
				if (!base.IsDisposed && !base.Disposing)
				{
					base.Show();
				}
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000149B8 File Offset: 0x00012BB8
		public Rectangle a(CommandBase A_1)
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSD jnsd = (JNSD)obj;
					if (jnsd.a == A_1)
					{
						return jnsd.a;
					}
				}
				if (this.i() != null)
				{
					return this.i().a(A_1);
				}
			}
			return Rectangle.Empty;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00014A40 File Offset: 0x00012C40
		public JNSD b(CommandBase A_1)
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSD jnsd = (JNSD)obj;
					if (jnsd.a == A_1)
					{
						return jnsd;
					}
				}
				if (this.i() != null)
				{
					return this.i().b(A_1);
				}
			}
			return null;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00014AC0 File Offset: 0x00012CC0
		internal JNSD a(int A_1, int A_2)
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSD jnsd = (JNSD)obj;
					if (jnsd.a.Contains(A_1, A_2))
					{
						if (jnsd is JNSU)
						{
							return ((JNSU)jnsd).a(A_1, A_2);
						}
						return jnsd;
					}
				}
			}
			return null;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00014B48 File Offset: 0x00012D48
		protected JNSD c(CommandBase A_1)
		{
			if (A_1 == this.b)
			{
				CommandSizeStyle commandSizeStyle = CommandSizeStyle.Small;
				if (A_1 is ButtonCommand)
				{
					commandSizeStyle = ((ButtonCommand)A_1).GetSizeStyle();
					if (commandSizeStyle == CommandSizeStyle.Default)
					{
						commandSizeStyle = this.a;
					}
				}
				this.a = new JNSDN(A_1, this, commandSizeStyle);
				return this.a;
			}
			CommandType commandType = A_1.CommandType;
			if (commandType == CommandType.ContainerControl)
			{
				return new JNSAW(A_1 as ContainerControlCommand, this);
			}
			switch (commandType)
			{
			case CommandType.Gallery:
				return new JNSCG(A_1 as Gallery, this, this.g(), this);
			case CommandType.Separator:
				return new JNSDB(A_1, this);
			default:
			{
				CommandSizeStyle sizeStyle = ((ButtonCommand)A_1).GetSizeStyle();
				if (sizeStyle == CommandSizeStyle.Default)
				{
					sizeStyle = this.a;
				}
				if (sizeStyle == CommandSizeStyle.Large)
				{
					return new JNSCN(A_1 as ButtonCommand, this);
				}
				return new JNSAH(A_1 as ButtonCommand, this);
			}
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00014C10 File Offset: 0x00012E10
		protected int a(JNSD A_1, int A_2)
		{
			CommandType commandType = A_1.CommandType;
			switch (commandType)
			{
			case CommandType.LargeButton:
				return ((JNSCN)A_1).a;
			case CommandType.SmallButton:
				return A_2;
			case CommandType.DropDownButton:
			case CommandType.ButtonGroup:
				break;
			case CommandType.ContainerControl:
			{
				if (!(A_1 is JNSAV) || ((JNSAV)A_1).a() == null)
				{
					return A_2;
				}
				int height = ((JNSAV)A_1).a().Height;
				if (height < A_2)
				{
					return A_2;
				}
				return height;
			}
			default:
				switch (commandType)
				{
				case CommandType.Gallery:
					return ((JNSCG)A_1).b().Height;
				case CommandType.Separator:
					if (A_1 is JNSBO)
					{
						return 2;
					}
					return ((JNSDB)A_1).a(this.Font);
				}
				break;
			}
			return A_2;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00014CC4 File Offset: 0x00012EC4
		internal void l()
		{
			if (this.a != null && this.a != null && this.a.a() is MdiListCommand)
			{
				Form parentForm = this.a.ParentForm;
				if (parentForm != null && parentForm.MdiChildren.Length > 0)
				{
					DropDownCommand dropDownCommand = this.a.a() as DropDownCommand;
					this.a = new List<CommandBase>();
					if (dropDownCommand.Commands.Count > 0)
					{
						SeparatorCommand item = new SeparatorCommand();
						this.a.Add(item);
					}
					int num = 1;
					bool showFormIcon = ((MdiListCommand)this.a.a()).ShowFormIcon;
					foreach (Form form in parentForm.MdiChildren)
					{
						ButtonCommand buttonCommand = new ButtonCommand();
						buttonCommand.Text = form.Text;
						buttonCommand.KeyTip = num.ToString();
						buttonCommand.CheckOnClick = true;
						if (showFormIcon)
						{
							buttonCommand.Icon = form.Icon;
						}
						if (parentForm.ActiveMdiChild == form)
						{
							buttonCommand.Checked = true;
						}
						buttonCommand.Tag = form;
						this.a.Add(buttonCommand);
						buttonCommand.Click += this.a;
						num++;
					}
				}
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00014E18 File Offset: 0x00013018
		public virtual void ComputeLayout(Graphics g, JNSF textRenderer)
		{
			base.SuspendLayout();
			this.a = base.ClientRectangle;
			this.a.Inflate(-this.c.Width / 2, 0);
			this.a.Height = this.a.Height - this.c.Height;
			this.a.Y = this.a.Y + this.g;
			int num = this.a.Width;
			if (this.j)
			{
				num -= SystemInformation.VerticalScrollBarWidth;
			}
			int smallItemHeight = this.a.SmallItemHeight;
			if (this.a != DropDownResizeMode.None)
			{
				if (this.a == DropDownResizeMode.Height)
				{
					this.e = new Rectangle(this.a.X, base.ClientRectangle.Bottom - 9, this.a.Width, 8);
					this.d = this.e;
				}
				else
				{
					this.e = new Rectangle(this.a.Left, base.ClientRectangle.Bottom - 12, this.a.Width, 11);
					this.d = new Rectangle(this.a.Right - 11, base.ClientRectangle.Bottom - 12, 11, 11);
				}
				this.a.Height = this.a.Height - this.e.Height;
			}
			else
			{
				this.e = Rectangle.Empty;
				this.d = Rectangle.Empty;
			}
			if (this.c < 0)
			{
				this.c = 0;
			}
			int top = this.a.Top;
			int num2 = top - this.c;
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSD jnsd = (JNSD)this.a[i];
				int num3 = this.a(jnsd, smallItemHeight);
				jnsd.ComputeLayout(g, textRenderer, this.a.Left, num2, num, num3);
				if (jnsd is JNSAW && (jnsd.a.Top < this.a.Top || jnsd.a.Bottom > this.a.Bottom))
				{
					((JNSAW)jnsd).a();
				}
				num2 += num3;
			}
			if (this.b == null && this.c)
			{
				foreach (object obj in this.a)
				{
					JNSD jnsd2 = (JNSD)obj;
					if (jnsd2.b && jnsd2.CommandType != CommandType.Separator && (jnsd2.CommandType != CommandType.Gallery || ((JNSCG)jnsd2).c()))
					{
						this.FocusItem = jnsd2;
						break;
					}
				}
				this.c = false;
			}
			if (num2 < this.a.Bottom)
			{
				this.c -= this.a.Bottom - num2;
			}
			int a_ = this.a.SmallItemHeight;
			if (this.a != null && this.a.a() is DropDownCommand && ((DropDownCommand)this.a.a()).CommandsSizeStyle == CommandSizeStyle.Large)
			{
				a_ = this.a.LargeImageSize.Height + 12;
			}
			if (this.j)
			{
				this.a(this.a, 0, this.d - 1, this.a.Height, this.c, a_);
			}
			base.ResumeLayout();
			this.a = false;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x000151C0 File Offset: 0x000133C0
		internal void a(Rectangle A_1, int A_2, int A_3, int A_4, int A_5, int A_6)
		{
			try
			{
				if (this.b == null)
				{
					this.b = new JNSBC(ScrollBarType.Vertical);
					this.b.a(new ScrollEventHandler(this.a));
					this.b.MouseDown += this.b;
					this.b.MouseUp += this.a;
				}
				this.b.b(A_2);
				this.b.c(A_3);
				if (A_4 > 0)
				{
					this.b.a(A_4);
				}
				else
				{
					this.b.a(A_6);
				}
				this.b.e(A_6);
				this.b.d(A_5);
				if (A_3 <= A_4)
				{
					this.b.Enabled = false;
				}
				else
				{
					this.b.Enabled = true;
				}
				int verticalScrollBarWidth = SystemInformation.VerticalScrollBarWidth;
				if (this.RightToLeft == RightToLeft.Yes)
				{
					this.b.Location = new Point(A_1.X, A_1.Top);
				}
				else
				{
					this.b.Location = new Point(A_1.Right - verticalScrollBarWidth, A_1.Top);
				}
				this.b.Size = new Size(verticalScrollBarWidth, A_1.Height);
				if (!base.Controls.Contains(this.b))
				{
					base.Controls.Add(this.b);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00015344 File Offset: 0x00013544
		protected void a(JNSD A_1, int A_2, ArrayList A_3, ref JNSCX A_4)
		{
			if (A_4 == null || !A_4.a(A_1.CommandType))
			{
				if (this.a.Count > 0 && A_4 != null && A_1.CommandType != CommandType.Gallery && A_4.a() != CommandType.Gallery)
				{
					JNSBO jnsbo = new JNSBO();
					jnsbo.a(A_3.Count);
					A_3.Add(jnsbo);
					A_4.a(jnsbo);
				}
				if (A_1.CommandType == CommandType.Separator)
				{
					A_4 = new JNSCX(CommandType.SmallButton);
				}
				else
				{
					A_4 = new JNSCX(A_1.CommandType);
				}
				this.a.Add(A_4);
			}
			A_4.a(A_1);
			A_1.a(A_3.Count);
			A_3.Insert(A_2, A_1);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00015400 File Offset: 0x00013600
		protected void a(JNSCG A_1, int A_2)
		{
			JNSCX jnscx = null;
			foreach (object obj in A_1.a().Commands)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.Visible)
				{
					JNSD a_ = this.c(commandBase);
					this.a(a_, A_2, this.a, ref jnscx);
					A_2++;
				}
			}
			if (this.m)
			{
				this.a(A_1.a(), A_2, this.a, ref jnscx);
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x000154A0 File Offset: 0x000136A0
		public virtual void ComputeMenuBounds(Graphics g)
		{
			this.a = new ArrayList();
			JNSF jnsf = new JNSF(!this.a.UseCompatibleTextRendering);
			jnsf.c(true);
			int num = 0;
			int num2 = this.c.Height;
			this.d = 0;
			int smallItemHeight = this.a.SmallItemHeight;
			int num3 = 0;
			this.a = new List<JNSCX>();
			JNSCX jnscx = null;
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				control.MouseEnter -= this.c;
				control.MouseLeave -= this.d;
			}
			base.Controls.Clear();
			if (this.a is Gallery)
			{
				JNSCG a_ = new JNSCG(this.a as Gallery, this, this.g(), this, false);
				this.a(a_, 0, this.a, ref jnscx);
			}
			else
			{
				foreach (object obj2 in this.a)
				{
					CommandBase commandBase = (CommandBase)obj2;
					if (commandBase.Visible)
					{
						JNSD a_2 = this.c(commandBase);
						this.a(a_2, this.a.Count, this.a, ref jnscx);
					}
				}
			}
			if (this.m && !(this.a is Gallery))
			{
				this.a(this.D(), this.a.Count, this.a, ref jnscx);
			}
			if (this.a != null)
			{
				foreach (CommandBase a_3 in this.a)
				{
					JNSD a_4 = this.c(a_3);
					this.a(a_4, this.a.Count, this.a, ref jnscx);
				}
			}
			JNSDH comparer = new JNSDH();
			this.a.Sort(comparer);
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSD jnsd = (JNSD)this.a[i];
				if (jnsd.CommandType == CommandType.Gallery)
				{
					this.a((JNSCG)jnsd, i + 1);
				}
			}
			bool flag = false;
			this.f = 0;
			int num4 = num2;
			foreach (object obj3 in this.a)
			{
				JNSD jnsd2 = (JNSD)obj3;
				jnsd2.CalculateFullItemWidth(g, jnsf, this.a.Font);
				int num5 = this.a(jnsd2, smallItemHeight);
				if (jnsd2.CommandType != CommandType.Gallery)
				{
					num3++;
					this.d += num5;
					if (jnsd2.a > this.f)
					{
						this.f = jnsd2.a;
					}
				}
				else
				{
					if (this.a == DropDownResizeMode.None && ((Gallery)jnsd2.a()).AllowDropDownResize)
					{
						this.a = DropDownResizeMode.Height;
					}
					if (this.a == DropDownResizeMode.Height && ((Gallery)jnsd2.a()).AllowResizeColumns)
					{
						this.a = DropDownResizeMode.Both;
					}
					flag = true;
				}
				if (this.b <= 0 || num3 < this.b)
				{
					num2 += num5;
				}
				else
				{
					this.j = true;
				}
				if (jnsd2.a > num)
				{
					num = jnsd2.a;
				}
			}
			if (!this.j && this.a != DropDownResizeMode.None && !flag)
			{
				this.j = true;
			}
			num4 += this.d;
			num += this.c.Width;
			if (this.a != DropDownResizeMode.None)
			{
				if (this.a == DropDownResizeMode.Height)
				{
					num2 += 8;
					num4 += 8;
				}
				else
				{
					num2 += 11;
					num4 += 11;
				}
			}
			if (this.j)
			{
				num += SystemInformation.VerticalScrollBarWidth;
			}
			if (num < this.b.Width)
			{
				num = this.b.Width;
			}
			if (num2 < this.b.Height)
			{
				num2 = this.b.Height;
			}
			Size size = new Size(num, num2);
			Point location = this.a(size);
			if (size.Height > this.a)
			{
				size.Height = this.a;
				if (flag)
				{
					int width = size.Width;
					this.a(g, jnsf, this.a, num4, ref width);
					size = new Size(width, size.Height);
				}
				else if (!this.j)
				{
					size.Width += SystemInformation.VerticalScrollBarWidth;
					this.j = true;
				}
				location = this.a(size);
			}
			base.Bounds = new Rectangle(location, size);
			this.ComputeLayout(g, jnsf);
			this.b = false;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x000159B4 File Offset: 0x00013BB4
		private void a(Graphics A_1, JNSF A_2, int A_3, int A_4, ref int A_5)
		{
			int num = A_3 - A_4;
			IList<JNSCG> list = new List<JNSCG>();
			foreach (object obj in this.a)
			{
				JNSD jnsd = (JNSD)obj;
				if (jnsd is JNSCG)
				{
					list.Add(jnsd as JNSCG);
				}
			}
			int num2 = num / list.Count;
			int num3 = num % list.Count;
			for (int i = 0; i < list.Count; i++)
			{
				JNSCG jnscg = list[i];
				jnscg.b();
				jnscg.a = true;
				if (i == list.Count - 1)
				{
					jnscg.a(new Size(jnscg.b().Width + SystemInformation.VerticalScrollBarWidth, num2 + num3));
				}
				else
				{
					jnscg.a(new Size(jnscg.b().Width + SystemInformation.VerticalScrollBarWidth, num2));
				}
				jnscg.CalculateFullItemWidth(A_1, A_2, this.a.Font);
				if (jnscg.a + this.c.Width > A_5)
				{
					A_5 = jnscg.a + this.c.Width;
				}
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00015B10 File Offset: 0x00013D10
		protected Point a(Size A_1)
		{
			this.b = this.c;
			Rectangle workingArea = Screen.GetWorkingArea(this.b);
			Point location = this.b.Location;
			if (!this.c.IsEmpty)
			{
				location = this.c;
			}
			if (this.e && !this.d)
			{
				location.X -= this.b.Width;
			}
			if (this.f && this.d)
			{
				location.X = this.b.Right - A_1.Width;
				if (location.X < workingArea.X)
				{
					location.X = workingArea.X;
				}
			}
			if (this.d)
			{
				this.e = false;
				if (location.Y + A_1.Height + this.b.Height > workingArea.Bottom && workingArea.Bottom - this.b.Bottom < this.b.Top - workingArea.Top)
				{
					this.e = true;
				}
				if (!this.e)
				{
					if (this.a != null)
					{
						location.Y = this.b.Bottom;
					}
					this.a = workingArea.Bottom - this.b.Bottom;
				}
				else
				{
					if (this.h > 0)
					{
						this.b.Y = this.b.Y - this.h;
					}
					if (this.a != null)
					{
						location.Y = this.b.Top - A_1.Height;
					}
					else
					{
						location.Y = this.b.Top - A_1.Height - this.d.Height;
					}
					if (location.Y < 0)
					{
						A_1.Height = location.Y;
						location.Y = 0;
					}
					if (location.Y < workingArea.Top)
					{
						location.Y = workingArea.Top;
					}
					this.a = this.b.Top - workingArea.Top;
				}
				if (this.b.Left + A_1.Width > workingArea.Right)
				{
					location.X = workingArea.Right - A_1.Width;
				}
			}
			else
			{
				if (location.X + A_1.Width + this.b.Width > workingArea.Right && workingArea.Right - this.b.Right < this.b.X - workingArea.X)
				{
					this.e = true;
				}
				if (!this.e)
				{
					location.X = this.b.Right;
				}
				else
				{
					location.X = this.b.Left - A_1.Width;
					if (location.X < workingArea.Left)
					{
						location.X = workingArea.Left;
					}
				}
				if (this.b.Top + A_1.Height > workingArea.Bottom)
				{
					location.Y = workingArea.Bottom - A_1.Height;
				}
				this.a = workingArea.Height;
				if (location.Y < workingArea.Top)
				{
					location.Y = workingArea.Top;
				}
			}
			return location;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00015E6C File Offset: 0x0001406C
		internal bool a(CommandCloseReason A_1)
		{
			if (this.a != null)
			{
				if (this.a.a != null)
				{
					if (this.a.a.a() is DropDownCommand)
					{
						DropDownCommand dropDownCommand = this.a.a.a as DropDownCommand;
						if (!dropDownCommand.a(A_1))
						{
							return false;
						}
					}
				}
				else if (this.a is RibbonContextMenu)
				{
					if (((RibbonContextMenu)this.a).a(A_1))
					{
						this.a(null);
						return true;
					}
					return false;
				}
				this.a(null);
				return true;
			}
			return true;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00015EFC File Offset: 0x000140FC
		public void m()
		{
			if (this.a is Ribbon)
			{
				((Ribbon)this.a).a(false);
				this.a.ChildMenu = null;
				return;
			}
			if (this.a is JNSAM)
			{
				((JNSAM)this.a).m();
				return;
			}
			if (this.a is RibbonContextMenu)
			{
				this.a.ChildMenu = null;
				return;
			}
			if (this.a is RibbonStatusBar)
			{
				((RibbonStatusBar)this.a).a(null);
			}
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00015F8C File Offset: 0x0001418C
		public bool b(CommandCloseReason A_1)
		{
			if (this.a is JNSAM)
			{
				return ((JNSAM)this.a).a(A_1);
			}
			if (this.a is Ribbon)
			{
				return ((Ribbon)this.a).a(A_1);
			}
			if (this.a is RibbonContextMenu)
			{
				return ((RibbonContextMenu)this.a).a(A_1);
			}
			return !(this.a is RibbonStatusBar) || ((RibbonStatusBar)this.a).a(A_1);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00016018 File Offset: 0x00014218
		public bool c(CommandCloseReason A_1)
		{
			if (this.a is JNSAM)
			{
				return ((JNSAM)this.a).c(A_1);
			}
			if (this.a is Ribbon)
			{
				return ((Ribbon)this.a).a(A_1);
			}
			if (this.a is RibbonContextMenu)
			{
				return ((RibbonContextMenu)this.a).a(A_1);
			}
			return !(this.a is RibbonStatusBar) || ((RibbonStatusBar)this.a).a(A_1);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x000160A2 File Offset: 0x000142A2
		public void a(DropDownCommand A_1)
		{
			if (this.i() != null)
			{
				if (this.i().d() == A_1)
				{
					this.a(CommandCloseReason.CloseCalled);
					return;
				}
				this.i().a(A_1);
			}
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x000160D0 File Offset: 0x000142D0
		public virtual void DropCommand(DropDownCommand cmd)
		{
			if (cmd.j() is DropDownCommand && cmd.j() != this.d())
			{
				this.DropCommand(cmd.j() as DropDownCommand);
				if (this.i() != null)
				{
					this.i().DropCommand(cmd);
				}
				return;
			}
			foreach (object obj in this.a)
			{
				JNSD jnsd = (JNSD)obj;
				if (jnsd.a() == cmd && jnsd.HasChildren)
				{
					this.ShowChildMenu(jnsd, true);
					break;
				}
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00016180 File Offset: 0x00014380
		private JNSD n()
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

		// Token: 0x06000466 RID: 1126 RVA: 0x000161C4 File Offset: 0x000143C4
		public virtual void SelectPrevious()
		{
			int num = -1;
			if (this.b != null)
			{
				num = this.a.IndexOf(this.b) - 1;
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
				JNSD jnsd = (JNSD)this.a[i];
				if (jnsd.CommandType == CommandType.Separator)
				{
					if (num == 0)
					{
						jnsd = this.n();
						if (jnsd == null)
						{
							return;
						}
						goto IL_8F;
					}
				}
				else if (jnsd.CommandType != CommandType.Gallery || ((JNSCG)jnsd).b())
				{
					goto IL_8F;
				}
				i--;
				continue;
				IL_8F:
				this.FocusItem = jnsd;
				if (jnsd.a.Bottom > this.a.Bottom)
				{
					this.a(this.f() + (jnsd.a.Bottom - this.a.Bottom));
					return;
				}
				if (jnsd.a.Top < this.a.Top)
				{
					this.a(this.f() - (this.a.Top - jnsd.a.Top));
					return;
				}
				break;
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x000162EC File Offset: 0x000144EC
		public virtual void SelectNext()
		{
			int num = 0;
			if (this.b != null)
			{
				num = this.a.IndexOf(this.b) + 1;
			}
			int num2 = this.a.Count;
			if (num2 <= 0)
			{
				return;
			}
			JNSD jnsd = (JNSD)this.a[num2 - 1];
			if (jnsd.CommandType == CommandType.Separator)
			{
				num2--;
			}
			if (num > num2 - 1)
			{
				this.FocusItem = null;
				this.c = true;
				this.a(0);
				this.x();
				return;
			}
			for (int i = num; i < num2; i++)
			{
				JNSD jnsd2 = (JNSD)this.a[i];
				if (jnsd2.CommandType != CommandType.Separator)
				{
					if (jnsd2.CommandType != CommandType.Gallery || ((JNSCG)jnsd2).c())
					{
						this.FocusItem = jnsd2;
						if (jnsd2.a.Bottom > this.a.Bottom)
						{
							this.a(this.f() + (jnsd2.a.Bottom - this.a.Bottom));
							return;
						}
						break;
					}
				}
				else if (num == num2 - 1)
				{
					this.FocusItem = null;
					this.c = true;
					this.a(0);
					this.x();
				}
			}
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001641D File Offset: 0x0001461D
		public virtual void HandleKeyUp()
		{
			if (this.b is JNSCG)
			{
				((JNSCG)this.b).c();
				return;
			}
			this.SelectPrevious();
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00016443 File Offset: 0x00014643
		public virtual void HandleKeyDown()
		{
			if (this.b is JNSCG)
			{
				((JNSCG)this.b).d();
				return;
			}
			this.SelectNext();
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00016469 File Offset: 0x00014669
		public virtual void HandleKeyLeft()
		{
			if (this.b != null && this.b is JNSCG)
			{
				((JNSCG)this.b).e();
				return;
			}
			if (this.a is JNSAM)
			{
				this.b(CommandCloseReason.Keyboard);
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000164A8 File Offset: 0x000146A8
		public virtual void HandleKeyRight()
		{
			if (this.b != null && this.a == null)
			{
				if (this.b is JNSCG)
				{
					((JNSCG)this.b).f();
					return;
				}
				if (this.b.b && this.b.HasChildren)
				{
					this.ShowChildMenu(this.b, true);
				}
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0001650C File Offset: 0x0001470C
		private void a(char A_1)
		{
			A_1 = char.ToLower(A_1);
			if (this.i() == null && this.a != null)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					CommandBase commandBase = ((JNSD)this.a[i]).a();
					if (commandBase != null && commandBase.HasMnemonic && commandBase.IsEnabled && commandBase.Visible && commandBase is ButtonCommand)
					{
						char c = char.ToLower(((ButtonCommand)commandBase).Mnemonic);
						if (A_1 == c)
						{
							this.FocusItem = (JNSD)this.a[i];
							if (this.FocusItem.HasChildren)
							{
								this.ShowChildMenu(this.FocusItem, true);
								return;
							}
							this.v();
							this.b(CommandCloseReason.CommandClicked);
							commandBase.InvokeOnClick();
							return;
						}
					}
					else if (this.a[i] is JNSU && ((JNSU)this.a[i]).a(A_1))
					{
						return;
					}
				}
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00016618 File Offset: 0x00014818
		private void o()
		{
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSBC)
				{
					((JNSBC)control).q();
				}
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00016680 File Offset: 0x00014880
		protected virtual void OnWMMouseDown(JNSAU.k msg)
		{
			JNSAU.j a_ = default(JNSAU.j);
			Point position = Cursor.Position;
			a_.a = position.X;
			a_.b = position.Y;
			if (!base.Bounds.Contains(a_.a, a_.b))
			{
				if (!this.b(a_))
				{
					if (!this.a(msg.a, base.Controls))
					{
						this.c(CommandCloseReason.AppClicked);
						return;
					}
				}
				else
				{
					JNSAM jnsam = this.a(a_);
					if (jnsam != null)
					{
						jnsam.a(CommandCloseReason.AppClicked);
						return;
					}
				}
			}
			else if (msg.a == base.Handle)
			{
				Point pt = base.PointToClient(position);
				JNSD jnsd = null;
				if (base.ClientRectangle.Contains(pt))
				{
					jnsd = this.a(pt.X, pt.Y);
					if (jnsd != null && (!jnsd.b || jnsd.CommandType == CommandType.Separator))
					{
						jnsd = null;
					}
				}
				if (jnsd != this.FocusItem)
				{
					this.FocusItem = jnsd;
				}
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00016788 File Offset: 0x00014988
		protected virtual void OnWMMouseUp(JNSAU.k msg)
		{
			JNSAU.j a_ = default(JNSAU.j);
			Point position = Cursor.Position;
			a_.a = position.X;
			a_.b = position.Y;
			if (!this.b(a_))
			{
				if (this.a(msg.a, base.Controls))
				{
					SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
					securityPermission.Assert();
					Control childControl = null;
					try
					{
						childControl = Control.FromHandle(msg.a);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					CommandBase parentCommand = this.GetParentCommand(childControl, ref this.g);
					if (parentCommand != null)
					{
						return;
					}
				}
				if (this.h || this.i)
				{
					this.h = false;
					return;
				}
				if (this.a(msg.a, base.Controls))
				{
					SecurityPermission securityPermission2 = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
					securityPermission2.Assert();
					Control childControl2 = null;
					try
					{
						childControl2 = Control.FromHandle(msg.a);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					CommandBase parentCommand2 = this.GetParentCommand(childControl2, ref this.g);
					if (parentCommand2 != null)
					{
						return;
					}
				}
				if (this.b(CommandCloseReason.AppClicked))
				{
					this.g = true;
					return;
				}
			}
			else if (msg.a != base.Handle)
			{
				if (this.h)
				{
					this.h = false;
					return;
				}
				SecurityPermission securityPermission3 = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
				securityPermission3.Assert();
				Control control = null;
				try
				{
					control = Control.FromHandle(msg.a);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (control != null)
				{
					if (this.GetParentCommand(control, ref this.g) == null && !this.a(control.Handle))
					{
						while (control != null)
						{
							if (base.Controls.Contains(control))
							{
								return;
							}
							control = control.Parent;
						}
						this.g = true;
						return;
					}
				}
				else
				{
					this.g = true;
				}
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00016964 File Offset: 0x00014B64
		private void p()
		{
			JNSAU.k msg = default(JNSAU.k);
			bool flag = false;
			JNSAU.j a_ = default(JNSAU.j);
			bool flag2 = false;
			while (!this.g)
			{
				if (JNSAU.a())
				{
					while (!this.g && JNSAU.a(ref msg, IntPtr.Zero, 0U, 0U, 0U))
					{
						bool flag3 = false;
						int width = this.a.Width;
						int height = this.a.Height;
						int num = msg.a;
						if (num <= 172)
						{
							if (num != 32)
							{
								switch (num)
								{
								case 161:
								case 164:
								case 167:
								case 171:
									goto IL_1F9;
								case 162:
								case 163:
								case 165:
								case 166:
								case 168:
								case 169:
								case 172:
									goto IL_1AD;
								}
							}
							else if (msg.a == base.Handle)
							{
								Point position = Cursor.Position;
								if (!base.Bounds.Contains(position))
								{
									flag3 = true;
								}
							}
						}
						else
						{
							switch (num)
							{
							case 256:
								break;
							case 257:
							case 261:
								if (!this.a(msg.a, base.Controls))
								{
									flag3 = true;
									goto IL_50F;
								}
								goto IL_50F;
							case 258:
								flag3 = false;
								flag2 = false;
								if (!this.a(msg.a, base.Controls))
								{
									flag2 = true;
									goto IL_50F;
								}
								goto IL_50F;
							case 259:
								goto IL_50F;
							case 260:
								if ((int)msg.b == 18)
								{
									this.g = true;
									flag3 = true;
									goto IL_50F;
								}
								if (this.a(msg.a, base.Controls))
								{
									goto IL_50F;
								}
								msg.a = 256;
								break;
							default:
								switch (num)
								{
								case 512:
								{
									if (base.IsDisposed || !(msg.a != base.Handle))
									{
										this.l = true;
										goto IL_50F;
									}
									Point position = Cursor.Position;
									a_.a = position.X;
									a_.b = position.Y;
									if (this.l)
									{
										this.OnMouseLeave(EventArgs.Empty);
									}
									if (!this.b(a_))
									{
										if (this.a != IntPtr.Zero)
										{
											JNSAU.a(this.a, 675, IntPtr.Zero, IntPtr.Zero);
										}
										flag3 = true;
										goto IL_50F;
									}
									goto IL_50F;
								}
								case 513:
								case 516:
								case 519:
								case 523:
									goto IL_1F9;
								case 514:
								case 515:
								case 517:
								case 518:
								case 520:
								case 521:
								case 524:
									goto IL_1AD;
								case 522:
								{
									if (!this.j)
									{
										goto IL_50F;
									}
									Point position = Cursor.Position;
									a_.a = position.X;
									a_.b = position.Y;
									if (base.Bounds.Contains(a_.a, a_.b))
									{
										long num2 = msg.b.ToInt64() / 65536L / 120L;
										this.d((int)num2);
										flag3 = true;
										goto IL_50F;
									}
									goto IL_50F;
								}
								default:
									goto IL_50F;
								}
								break;
							}
							flag2 = false;
							if (!this.a(msg.a, base.Controls))
							{
								flag2 = true;
								flag3 = true;
								int num3 = (int)msg.b;
								if (num3 <= 13)
								{
									if (num3 == 9)
									{
										this.HandleKeyDown();
										goto IL_50F;
									}
									if (num3 == 13)
									{
										if (this.FocusItem == null || !this.FocusItem.b)
										{
											goto IL_50F;
										}
										JNSAU.k k = default(JNSAU.k);
										JNSAU.a(ref k, IntPtr.Zero, 0U, 0U);
										flag3 = false;
										flag = true;
										if (this.FocusItem is JNSCG)
										{
											((JNSCG)this.FocusItem).g();
											goto IL_50F;
										}
										this.c(this.FocusItem);
										goto IL_50F;
									}
								}
								else if (num3 != 27)
								{
									switch (num3)
									{
									case 37:
										this.HandleKeyLeft();
										goto IL_50F;
									case 38:
										this.HandleKeyUp();
										goto IL_50F;
									case 39:
										this.HandleKeyRight();
										goto IL_50F;
									case 40:
										this.HandleKeyDown();
										goto IL_50F;
									}
								}
								else
								{
									if (this.i)
									{
										this.a(true);
										flag3 = true;
										goto IL_50F;
									}
									Ribbon ribbon = this.a();
									if (this.b(CommandCloseReason.Keyboard) && ribbon != null && ribbon.f() && ribbon.x() != null)
									{
										ribbon.Y();
										goto IL_50F;
									}
									goto IL_50F;
								}
								flag3 = false;
							}
							else if ((int)msg.b == 13)
							{
								JNSAU.e(JNSAU.a(IntPtr.Zero, 32512U));
								if (this.FocusItem != null)
								{
									this.v();
									this.b(CommandCloseReason.CommandClicked);
									if (this.FocusItem.a().Enabled)
									{
										this.FocusItem.a().InvokeOnClick();
									}
								}
								this.g = true;
							}
						}
						IL_50F:
						if (flag3)
						{
							JNSAU.k k2 = default(JNSAU.k);
							JNSAU.a(ref k2, IntPtr.Zero, 0U, 0U);
							continue;
						}
						if (!flag)
						{
							if (!JNSAU.a(ref msg, IntPtr.Zero, 0U, 0U))
							{
								continue;
							}
							if ((msg.a == 256 || msg.a == 258) && flag2)
							{
								msg.a = base.Handle;
							}
							JNSAU.a(ref msg);
							try
							{
								JNSAU.b(ref msg);
								continue;
							}
							catch (SEHException)
							{
								continue;
							}
						}
						flag = false;
						continue;
						IL_1AD:
						if (base.Capture && !this.i)
						{
							JNSDL.a(this, false);
							goto IL_50F;
						}
						if (this.a == null || !(this.a.Handle == msg.a))
						{
							this.OnWMMouseUp(msg);
							goto IL_50F;
						}
						goto IL_50F;
						IL_1F9:
						this.h = false;
						this.OnWMMouseDown(msg);
						goto IL_50F;
					}
				}
			}
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00016F2C File Offset: 0x0001512C
		internal virtual IList<JNSCY> GetKeyTips(Graphics g, JNSF textRenderer)
		{
			if (this.i() != null)
			{
				return this.i().GetKeyTips(g, textRenderer);
			}
			IList<JNSCY> list = new List<JNSCY>();
			if (this.a() != null)
			{
				this.a().a(this.d());
				foreach (object obj in this.a)
				{
					JNSD jnsd = (JNSD)obj;
					if (!(jnsd.a() is Gallery) && jnsd.a() is JNSA)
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

		// Token: 0x06000472 RID: 1138 RVA: 0x000170C8 File Offset: 0x000152C8
		private JNSAM a(JNSAU.j A_1)
		{
			if (this.a is JNSAM)
			{
				JNSAM jnsam = (JNSAM)this.a;
				if (jnsam.Bounds.Contains(A_1.a, A_1.b))
				{
					return jnsam;
				}
				if (jnsam.a is JNSAM)
				{
					return ((JNSAM)jnsam.a).a(A_1);
				}
			}
			return null;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00017130 File Offset: 0x00015330
		private bool b(JNSAU.j A_1)
		{
			return base.Bounds.Contains(A_1.a, A_1.b) || (this.a is JNSAM && ((JNSAM)this.a).b(A_1));
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0001717D File Offset: 0x0001537D
		protected virtual ContainerControlCommand GetParentCommand(Control childControl, ref bool exitLoop)
		{
			return this.a(childControl, ref exitLoop, this.a);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00017190 File Offset: 0x00015390
		internal ContainerControlCommand a(Control A_1, ref bool A_2, ArrayList A_3)
		{
			if (A_3 == null)
			{
				return null;
			}
			foreach (object obj in A_3)
			{
				JNSD jnsd = (JNSD)obj;
				if (jnsd is JNSAO)
				{
					ArrayList arrayList = new ArrayList();
					foreach (JNSD value in ((JNSAO)jnsd).a)
					{
						arrayList.Add(value);
					}
					ContainerControlCommand containerControlCommand = this.a(A_1, ref A_2, arrayList);
					if (containerControlCommand != null)
					{
						return containerControlCommand;
					}
				}
				if (jnsd.CommandType == CommandType.ContainerControl)
				{
					ContainerControlCommand containerControlCommand2 = ((JNSAV)jnsd).a();
					if (containerControlCommand2.Control != null)
					{
						if (containerControlCommand2.Control == A_1)
						{
							return containerControlCommand2;
						}
						if (JNSAU.a(containerControlCommand2.Control.Handle, A_1.Handle))
						{
							return containerControlCommand2;
						}
						for (Control control = JNSDL.a(A_1); control != null; control = JNSDL.a(control))
						{
							if (control == containerControlCommand2.Control)
							{
								return containerControlCommand2;
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x000172D4 File Offset: 0x000154D4
		internal void q()
		{
			if (this.a != null)
			{
				this.a.HideActiveToolTip();
			}
			this.a = null;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000172F0 File Offset: 0x000154F0
		internal void b(JNSD A_1)
		{
			ButtonCommand buttonCommand = null;
			if (A_1 != null)
			{
				buttonCommand = (A_1.a() as ButtonCommand);
			}
			if (buttonCommand == null || buttonCommand.SuperTipSettings.IsEmpty)
			{
				this.q();
				return;
			}
			if (!this.q)
			{
				this.q();
				return;
			}
			if (buttonCommand != this.a)
			{
				this.q();
				this.a = buttonCommand;
				string text = global::a.a("");
				if (this.r() && buttonCommand.Shortcut != Shortcut.None)
				{
					text = text + global::a.a("ᒉᒑ") + JNSDL.a(buttonCommand.Shortcut) + global::a.a("ᒒ");
				}
				Point position = new Point(base.PointToClient(Cursor.Position).X, A_1.a.Bottom + 10);
				position = base.PointToScreen(position);
				SuperTipSettings superTipSettings = buttonCommand.a.Clone();
				superTipSettings.HeaderText += text;
				this.a.Office2007ColorScheme = JNSDL.a(this.s());
				this.a.Office2007CustomColor = this.t();
				this.a.InitialDelay = 900;
				this.a.AutoPopDelay = 2000;
				if (this.a() != null)
				{
					if (this.a().SuperTipDelay <= 0)
					{
						this.a.ShowAlways = true;
					}
					else
					{
						this.a.ShowAlways = false;
						this.a.AutoPopDelay = this.a().SuperTipDelay;
					}
				}
				if (this.a != null)
				{
					this.a.Show(superTipSettings, this, position, this.a().SuperTipDelay);
					return;
				}
				this.a.Show(superTipSettings, this, position, 9000);
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000174A0 File Offset: 0x000156A0
		private bool r()
		{
			if (this.a != null)
			{
				if (this.a is JNSAM)
				{
					return ((JNSAM)this.a).r();
				}
				if (this.a is Ribbon)
				{
					return ((Ribbon)this.a).ShowShortcutInToolTips;
				}
				if (this.a is RibbonContextMenu)
				{
					return ((RibbonContextMenu)this.a).ShowShortcutInToolTips;
				}
			}
			return false;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00017510 File Offset: 0x00015710
		private Office2007ColorScheme s()
		{
			if (this.a != null)
			{
				if (this.a is JNSAM)
				{
					return ((JNSAM)this.a).s();
				}
				if (this.a is Ribbon)
				{
					return ((Ribbon)this.a).Office2007ColorScheme;
				}
				if (this.a is RibbonContextMenu)
				{
					return ((RibbonContextMenu)this.a).Office2007ColorScheme;
				}
			}
			return Office2007ColorScheme.Default;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00017580 File Offset: 0x00015780
		private Color t()
		{
			if (this.a != null)
			{
				if (this.a is JNSAM)
				{
					return ((JNSAM)this.a).t();
				}
				if (this.a is Ribbon)
				{
					return ((Ribbon)this.a).Office2007CustomColor;
				}
				if (this.a is RibbonContextMenu)
				{
					return ((RibbonContextMenu)this.a).Office2007CustomColor;
				}
			}
			return Color.Empty;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000175F4 File Offset: 0x000157F4
		private void c(JNSD A_1)
		{
			this.v();
			if (A_1.a() is ContainerControlCommand)
			{
				Control control = ((ContainerControlCommand)A_1.a()).Control;
				if (control != null)
				{
					JNSDL.a(control);
					return;
				}
			}
			else
			{
				if (A_1.HasChildren)
				{
					if (A_1 is JNSAH)
					{
						JNSAH jnsah = A_1 as JNSAH;
						if (jnsah != null && jnsah.d)
						{
							this.b(CommandCloseReason.CommandClicked);
							if (A_1.a().Enabled)
							{
								A_1.a().InvokeOnClick();
							}
							return;
						}
					}
					this.ShowChildMenu(A_1, true);
					return;
				}
				if (A_1.a().CanBeClicked)
				{
					this.b(CommandCloseReason.CommandClicked);
					if (A_1.a().Enabled)
					{
						A_1.a().InvokeOnClick();
					}
				}
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x000176AC File Offset: 0x000158AC
		private bool a(IntPtr A_1, Control.ControlCollection A_2)
		{
			foreach (object obj in A_2)
			{
				Control control = (Control)obj;
				if (control.Handle == A_1)
				{
					return true;
				}
				if (JNSAU.a(control.Handle, A_1))
				{
					return true;
				}
				Control control2 = Control.FromHandle(A_1);
				if (control2 != null)
				{
					for (control2 = JNSDL.a(control2); control2 != null; control2 = JNSDL.a(control2))
					{
						if (control2 == control)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00017748 File Offset: 0x00015948
		private bool a(IntPtr A_1)
		{
			if (this.a is JNSAM)
			{
				JNSAM jnsam = (JNSAM)this.a;
				while (jnsam != null)
				{
					if (jnsam.Handle == A_1)
					{
						return true;
					}
					if (jnsam.a is JNSAM)
					{
						jnsam = (JNSAM)jnsam.a;
					}
					else
					{
						jnsam = null;
					}
				}
			}
			return false;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x000177A4 File Offset: 0x000159A4
		private void u()
		{
			if (this.a == null)
			{
				this.a = new Timer();
				this.a.Interval = 400;
				this.a.Tick += this.b;
			}
			this.a.Start();
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x000177F8 File Offset: 0x000159F8
		internal void v()
		{
			try
			{
				if (this.a != null)
				{
					Timer timer = this.a;
					this.a = null;
					timer.Stop();
					if (timer != null)
					{
						timer.Tick -= this.b;
						if (timer != null)
						{
							timer.Dispose();
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00017858 File Offset: 0x00015A58
		private void c(int A_1)
		{
			if (this.b == null)
			{
				this.b = new Timer();
				this.b.Tick += this.a;
				this.b.Interval = A_1;
				this.b.Start();
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x000178A8 File Offset: 0x00015AA8
		private void w()
		{
			try
			{
				if (this.b != null)
				{
					Timer timer = this.b;
					this.b = null;
					timer.Stop();
					if (timer != null)
					{
						timer.Tick -= this.a;
						if (timer != null)
						{
							timer.Dispose();
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00017908 File Offset: 0x00015B08
		internal virtual void ShowChildMenu(JNSD item, bool selectItem)
		{
			if ((this.i() == null || this.i().a.a() != item.a()) && this.a(CommandCloseReason.CommandFocused))
			{
				DropDownCommand dropDownCommand = item.a() as DropDownCommand;
				if (dropDownCommand != null && dropDownCommand.c())
				{
					JNSAM jnsam = new JNSAM(this, dropDownCommand.Commands, item, item.a() as DropDownCommand);
					jnsam.a = this.a;
					if (this.a != PopupMenuType.RibbonGroupCommands)
					{
						jnsam.d = false;
						jnsam.e = false;
					}
					jnsam.c = selectItem;
					jnsam.a(base.PointToScreen(item.a.Location));
				}
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x000179AF File Offset: 0x00015BAF
		internal void x()
		{
			this.a = true;
			base.Invalidate(true);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x000179BF File Offset: 0x00015BBF
		internal void y()
		{
			this.b = true;
			base.Invalidate(true);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x000179D0 File Offset: 0x00015BD0
		internal void a(CommandBase A_1, bool A_2)
		{
			if (A_2 || (this.a != null && this.a.Contains(A_1)))
			{
				this.y();
			}
			if (A_1 != null && A_1.j() is Gallery)
			{
				this.y();
			}
			if (this.i() != null)
			{
				this.i().a(A_1, A_2);
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00017A27 File Offset: 0x00015C27
		internal void z()
		{
			base.Invalidate();
			if (this.i() != null)
			{
				this.i().z();
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00017A44 File Offset: 0x00015C44
		internal bool a(int A_1, int A_2, Point A_3)
		{
			Size dragSize = SystemInformation.DragSize;
			Rectangle rectangle = new Rectangle(A_3.X - dragSize.Width, A_3.Y - dragSize.Height, dragSize.Width * 2, dragSize.Height * 2);
			return !rectangle.Contains(A_1, A_2);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00017A9C File Offset: 0x00015C9C
		private void a(bool A_1)
		{
			if (A_1)
			{
				base.Size = this.a;
				this.y();
			}
			else if (base.Capture)
			{
				JNSDL.a(this, false);
			}
			this.i = false;
			this.a = Point.Empty;
			this.a = base.Size;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00017AF0 File Offset: 0x00015CF0
		private void A()
		{
			this.b = Point.Empty;
			this.AllowDrop = true;
			this.a(null);
			JNSCO data = new JNSCO(this.B());
			base.DoDragDrop(data, DragDropEffects.All);
			this.AllowDrop = false;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00017B38 File Offset: 0x00015D38
		private void b(Point A_1)
		{
			this.i = true;
			JNSDL.a(this, true);
			if (this.k)
			{
				if (A_1.Y < this.d.Top)
				{
					return;
				}
				this.k = false;
			}
			int num = 0;
			int num2 = A_1.Y - this.a.Y;
			int num3 = SystemInformation.VerticalScrollBarArrowHeight * 2 + 4;
			num3 += this.e.Height;
			if (base.Size.Height + num2 < num3)
			{
				this.k = true;
				A_1.Y = this.d.Top;
				num2 = num3 - base.Size.Height;
			}
			foreach (object obj in this.a)
			{
				JNSD jnsd = (JNSD)obj;
				if (jnsd.CommandType == CommandType.Gallery)
				{
					JNSCG jnscg = jnsd as JNSCG;
					if (this.a == DropDownResizeMode.Both)
					{
						num = A_1.X - this.a.X;
						if (base.Size.Width + num < this.f)
						{
							this.k = true;
							A_1.X = this.d.X;
							num = this.f - base.Size.Width;
						}
					}
					Size size = jnscg.b();
					jnscg.a(new Size(jnscg.b().Width + num, jnscg.b().Height + num2));
					num2 = jnscg.b().Height - size.Height;
					num = jnscg.b().Width - size.Width;
					if (size.Height == jnscg.b().Height && !this.d.Contains(this.d.X, A_1.Y))
					{
						A_1.Y = this.d.Top;
					}
					if (size.Width == jnscg.b().Width && A_1.X < this.d.X && !this.d.Contains(A_1.X, this.d.Y))
					{
						A_1.X = this.d.X;
					}
				}
			}
			this.a = A_1;
			base.Size = new Size(base.Size.Width + num, base.Size.Height + num2);
			this.x();
			base.Update();
			if (this.a != null && this.a.ParentForm != null)
			{
				if (this.a is JNSAM)
				{
					((JNSAM)this.a).Update();
				}
				this.a.ParentForm.Invalidate();
				this.a.ParentForm.Update();
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00017E64 File Offset: 0x00016064
		private void d(int A_1)
		{
			Point point = base.PointToClient(Cursor.Position);
			JNSD jnsd = this.a(point.X, point.Y);
			if (jnsd is JNSCG)
			{
				((JNSCG)jnsd).c(A_1);
				return;
			}
			if (this.b != null)
			{
				if (A_1 < 0)
				{
					JNSBC jnsbc = this.b;
					jnsbc.d(jnsbc.g() + this.b.h());
				}
				else if (A_1 > 0)
				{
					JNSBC jnsbc2 = this.b;
					jnsbc2.d(jnsbc2.g() - this.b.h());
				}
				this.a(this.b.g());
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00017F04 File Offset: 0x00016104
		private void a(object A_1, CommandEventArgs A_2)
		{
			if (A_2.Command.Tag != null && A_2.Command.Tag is Form)
			{
				Form form = A_2.Command.Tag as Form;
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					form.Activate();
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			this.g = true;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00017F74 File Offset: 0x00016174
		private void a(object A_1, ScrollEventArgs A_2)
		{
			this.a(A_2.NewValue);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00017F82 File Offset: 0x00016182
		private void a(object A_1, MouseEventArgs A_2)
		{
			this.a(null);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00017F8B File Offset: 0x0001618B
		private void b(object A_1, MouseEventArgs A_2)
		{
			this.a(this.b);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00017F9C File Offset: 0x0001619C
		private void a(object A_1, EventArgs A_2)
		{
			this.w();
			if (this.a != null)
			{
				Point pt = this.a.PointToClient(Cursor.Position);
				if (!this.a.ClientRectangle.Contains(pt))
				{
					this.a(CommandCloseReason.CommandFocused);
				}
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00017FE8 File Offset: 0x000161E8
		private void b(object A_1, EventArgs A_2)
		{
			this.v();
			if (!base.IsDisposed && !base.Disposing)
			{
				if (this.b != null && this.b.HasChildren)
				{
					try
					{
						this.ShowChildMenu(this.b, false);
					}
					catch
					{
					}
					return;
				}
				this.a(CommandCloseReason.CommandFocused);
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0001804C File Offset: 0x0001624C
		private void b(object A_1, CommandEventArgs A_2)
		{
			this.OnDropDown(A_2);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00018058 File Offset: 0x00016258
		protected void c(object A_1, EventArgs A_2)
		{
			Control control = A_1 as Control;
			if (control != null)
			{
				this.a = control.Handle;
			}
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0001807B File Offset: 0x0001627B
		protected void d(object A_1, EventArgs A_2)
		{
			this.a = IntPtr.Zero;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00018088 File Offset: 0x00016288
		internal virtual bool OnComponentSelected(ISelectionService sS)
		{
			this.b(false);
			if (sS != null && sS.SelectionCount > 0)
			{
				foreach (object obj in this.a)
				{
					JNSD jnsd = (JNSD)obj;
					if (jnsd is JNSCG)
					{
						((JNSCG)jnsd).a(null);
					}
				}
				foreach (object obj2 in sS.GetSelectedComponents())
				{
					Component component = (Component)obj2;
					if (component is CommandBase)
					{
						CommandBase commandBase = component as CommandBase;
						if (this.d() == component)
						{
							this.d(null);
							return true;
						}
						bool flag = commandBase is GalleryItem;
						foreach (object obj3 in this.a)
						{
							JNSD jnsd2 = (JNSD)obj3;
							if (flag)
							{
								if (jnsd2.a() == commandBase.j())
								{
									if (jnsd2 is JNSCG)
									{
										((JNSCG)jnsd2).a(commandBase);
									}
									else
									{
										this.d(null);
									}
									return true;
								}
							}
							else if (jnsd2.a() == commandBase)
							{
								this.d(jnsd2);
								return true;
							}
						}
					}
				}
				this.d(null);
				if (this.i() == null)
				{
					this.m();
					return false;
				}
				if (!this.i().OnComponentSelected(sS))
				{
					this.m();
					return false;
				}
				return true;
			}
			this.d(null);
			if (this.i() != null)
			{
				this.i().OnComponentSelected(sS);
				return false;
			}
			return false;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00018280 File Offset: 0x00016480
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (this.m)
			{
				if (m.Msg == 28)
				{
					this.b(false);
					if (base.Owner == null)
					{
						this.m();
					}
				}
				else if (m.Msg == 33)
				{
					m.Result = (IntPtr)3;
					return;
				}
				base.WndProc(ref m);
				return;
			}
			int msg = m.Msg;
			if (msg != 28)
			{
				if (msg == 33)
				{
					m.Result = (IntPtr)3;
					return;
				}
				if (msg == 258)
				{
					if (this.a() != null && this.a().f())
					{
						this.a().a((char)((int)m.WParam));
						return;
					}
					this.a((char)((int)m.WParam));
					return;
				}
				else
				{
					base.WndProc(ref m);
				}
			}
			else if (!this.o)
			{
				this.b(CommandCloseReason.AppFocusChange);
				return;
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00018354 File Offset: 0x00016554
		protected override void OnPaint(PaintEventArgs e)
		{
			using (Brush brush = new SolidBrush(this.a.m))
			{
				e.Graphics.FillRectangle(brush, base.ClientRectangle);
			}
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
				if (this.a() != null)
				{
					foreColor = this.a().ForeColorDark;
				}
				else
				{
					foreColor = this.a.ColorScheme.dn;
				}
				foreach (JNSCX jnscx in this.a)
				{
					if (jnscx.a() == CommandType.SmallButton)
					{
						Rectangle a_ = new Rectangle(this.a.X, jnscx.a[0].a.Top, this.a.SmallImageSize.Width + 8, jnscx.a());
						this.a(e.Graphics, a_, this.a.ColorScheme);
					}
					foreach (JNSD jnsd in jnscx.a)
					{
						Rectangle rectangle = Rectangle.Intersect(e.ClipRectangle, jnsd.a);
						if (rectangle.Width > 0 && rectangle.Height > 0)
						{
							jnsd.Paint(e.Graphics, jnsf, this.a.ColorScheme, this.Font, foreColor, e.ClipRectangle);
						}
					}
				}
			}
			if (this.m)
			{
				this.a(e.Graphics);
			}
			if (this.a != DropDownResizeMode.None)
			{
				this.b(e.Graphics);
			}
			this.DrawBorder(e.Graphics);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00018594 File Offset: 0x00016794
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			this.l = true;
			if (this.a != null)
			{
				this.a.SelectedItem = this.a;
			}
			if (!this.a.IsEmpty && (this.i || this.a(e.X, e.Y, this.a)))
			{
				this.FocusItem = null;
				this.b(new Point(e.X, e.Y));
				return;
			}
			if (!this.b.IsEmpty && this.a(e.X, e.Y, this.b))
			{
				this.A();
				return;
			}
			if (this.a != null && this.a.Capture)
			{
				return;
			}
			if (this.e.Contains(e.X, e.Y))
			{
				this.FocusItem = null;
				return;
			}
			JNSD jnsd = this.a(e.X, e.Y);
			if (this.m)
			{
				if (jnsd is JNSBN)
				{
					jnsd.OnMouseMove(e);
				}
				this.e(jnsd);
				if (jnsd is JNSCG)
				{
					JNSCG jnscg = jnsd as JNSCG;
					jnscg.b(jnscg.a(e.X, e.Y));
				}
				return;
			}
			if (jnsd != null)
			{
				jnsd.OnMouseMove(e);
			}
			if (jnsd != this.FocusItem)
			{
				this.q = true;
				this.FocusItem = jnsd;
				this.q = false;
				if (this.FocusItem != null && jnsd != null && jnsd.a() != null && jnsd.HasChildren && (this.i() == null || this.i().a != jnsd))
				{
					if (this.a() != null)
					{
						this.a().a(false);
					}
					this.u();
				}
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00018747 File Offset: 0x00016947
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.l = false;
			this.FocusItem = null;
			this.e(null);
			if (this.a() != null)
			{
				this.a().c(null);
				this.a().X();
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00018784 File Offset: 0x00016984
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (this.a() != null)
			{
				this.a().a(false);
			}
			if (this.d.Contains(e.X, e.Y))
			{
				this.a = base.Size;
				this.a = new Point(e.X, e.Y);
				return;
			}
			if (this.m)
			{
				JNSD jnsd = this.a(e.X, e.Y);
				if (jnsd != null)
				{
					if (jnsd is JNSBN)
					{
						jnsd.OnMouseDown(e);
						return;
					}
					if (jnsd.CommandType == CommandType.Gallery)
					{
						JNSD jnsd2 = ((JNSCG)jnsd).a(e.X, e.Y);
						if (jnsd2 != null)
						{
							jnsd = jnsd2;
						}
					}
					if (jnsd.a() != null && jnsd.a().j() != null)
					{
						this.b = new Point(e.X, e.Y);
						this.d(jnsd.a());
						return;
					}
				}
			}
			else
			{
				JNSD jnsd3 = this.a(e.X, e.Y);
				if (jnsd3 is JNSU)
				{
					jnsd3.OnMouseDown(e);
					return;
				}
				if (jnsd3 != null && jnsd3.a != null && jnsd3.a.Enabled)
				{
					jnsd3.OnMouseDown(e);
				}
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x000188C0 File Offset: 0x00016AC0
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.b = Point.Empty;
			if (this.i)
			{
				if (e.Button != MouseButtons.Left)
				{
					return;
				}
				this.a(false);
				return;
			}
			else
			{
				if (this.m)
				{
					JNSD jnsd = this.a(e.X, e.Y);
					if (jnsd != null)
					{
						if (e.Button == MouseButtons.Left)
						{
							this.a(jnsd, e);
							return;
						}
						if (e.Button == MouseButtons.Right)
						{
							this.g(jnsd);
						}
					}
					return;
				}
				JNSD jnsd2 = this.a(e.X, e.Y);
				if (jnsd2 is JNSU)
				{
					jnsd2.OnMouseUp(e);
					return;
				}
				if (jnsd2 != null && jnsd2.a != null && jnsd2.a.Enabled)
				{
					if (jnsd2.CommandType == CommandType.Gallery || e.Button != MouseButtons.Left)
					{
						if (this.a() != null && e.Button == MouseButtons.Right && this.a().ShowQuickCustomizeMenu)
						{
							((JNSAG)this.a()).ShowQuickCustomizeMenu(jnsd2.a());
							this.m();
						}
						jnsd2.OnMouseUp(e);
						return;
					}
					if (jnsd2.a() is JNSP)
					{
						this.c(jnsd2);
					}
				}
				return;
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000189F0 File Offset: 0x00016BF0
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.l = true;
			if (this.a is JNSAM)
			{
				this.a.SelectedItem = this.a;
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00018A20 File Offset: 0x00016C20
		protected override void OnDragOver(DragEventArgs drgevent)
		{
			if (drgevent.Data.GetDataPresent(typeof(JNSCO)))
			{
				Point point = base.PointToClient(new Point(drgevent.X, drgevent.Y));
				JNSD jnsd = this.a(point.X, point.Y);
				if (!(jnsd is JNSBN))
				{
					if (Control.ModifierKeys == Keys.Control)
					{
						drgevent.Effect = DragDropEffects.Copy;
					}
					else
					{
						drgevent.Effect = DragDropEffects.Move;
					}
					this.FocusItem = jnsd;
				}
				else
				{
					drgevent.Effect = DragDropEffects.None;
					this.FocusItem = null;
				}
			}
			base.OnDragOver(drgevent);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00018AB3 File Offset: 0x00016CB3
		protected override void OnDragLeave(EventArgs e)
		{
			this.FocusItem = null;
			base.OnDragLeave(e);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00018AC4 File Offset: 0x00016CC4
		protected override void OnDragDrop(DragEventArgs e)
		{
			this.FocusItem = null;
			if (e.Data.GetDataPresent(typeof(JNSCO)))
			{
				JNSCO jnsco = (JNSCO)e.Data.GetData(typeof(JNSCO));
				Point point = base.PointToClient(new Point(e.X, e.Y));
				JNSD jnsd = this.a(point.X, point.Y);
				if (jnsd != null && jnsd != jnsco.a())
				{
					int a_ = this.a.IndexOf(jnsd);
					if (this.a is RibbonContextMenu)
					{
						this.c().a(this.a as RibbonContextMenu, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"));
					}
					else if (this.a is CommandBase)
					{
						if (this.a() != null)
						{
							this.a().a(this.a as CommandBase, global::a.a("ᒴᓎᓢ"));
						}
						if (this.c() != null)
						{
							this.c().a(this.a as CommandBase, global::a.a("ᒴᓎᓢ"));
						}
						if (this.b() != null)
						{
							this.b().a(this.a as CommandBase, global::a.a("ᒴᓎᓢ"));
						}
					}
					else if (this.a is Ribbon)
					{
						this.a().a(this.a(), global::a.a("ᒽᓎᓡᓝ"));
					}
					else if (this.a is RibbonStatusBar)
					{
						this.b().a(this.a as RibbonStatusBar, global::a.a("ᒽᓎᓡᓝ"));
					}
					this.a.a(a_, jnsco.a().a());
					this.y();
				}
			}
			base.OnDragDrop(e);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00018C8D File Offset: 0x00016E8D
		protected override void OnControlAdded(ControlEventArgs e)
		{
			base.OnControlAdded(e);
			e.Control.MouseEnter += this.c;
			e.Control.MouseLeave += this.d;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00018CC4 File Offset: 0x00016EC4
		protected override void OnControlRemoved(ControlEventArgs e)
		{
			base.OnControlRemoved(e);
			e.Control.MouseEnter -= this.c;
			e.Control.MouseLeave -= this.d;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00018CFB File Offset: 0x00016EFB
		public void a(CommandEventHandler A_1)
		{
			base.Events.AddHandler(JNSAM.a, A_1);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00018D0E File Offset: 0x00016F0E
		public void b(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(JNSAM.a, A_1);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00018D24 File Offset: 0x00016F24
		protected virtual void OnDropDown(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[JNSAM.a] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00018D54 File Offset: 0x00016F54
		protected override void OnResize(EventArgs e)
		{
			if (this.a != null)
			{
				this.a.b(new Rectangle(base.Location, new Size(base.Bounds.Width + 4, base.Bounds.Height + 4)));
			}
			base.OnResize(e);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00018DAB File Offset: 0x00016FAB
		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			base.OnFormClosing(e);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00018DB4 File Offset: 0x00016FB4
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (!base.Visible)
			{
				if (this.a != null)
				{
					this.a.DestroyHandle();
					this.a = null;
				}
				if (this.a != null)
				{
					this.a.p = false;
					this.a.Visible = false;
					this.a.p = true;
				}
				if (this.p)
				{
					JNSAU.a(base.Handle, 200U, 589824U);
					return;
				}
			}
			else if (this.a == null && !this.m && JNSDL.a())
			{
				this.a = new JNSDI(this.a.eg);
				if (this is JNSCU || this is JNSAZ)
				{
					this.a.a(new Rectangle(base.Location, new Size(base.Bounds.Width + 4, base.Bounds.Height + 3)));
					return;
				}
				if (this is JNSCC)
				{
					this.a.a(new Rectangle(base.Location, new Size(base.Bounds.Width + 3, base.Bounds.Height + 3)));
					return;
				}
				this.a.a(new Rectangle(base.Location, new Size(base.Bounds.Width + 4, base.Bounds.Height + 4)));
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00018F3C File Offset: 0x0001713C
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (this.m)
			{
				if (keyData == Keys.Return)
				{
					if (this.a != null)
					{
						this.b(false);
					}
					else if (this.B() != null)
					{
						this.f(this.B());
					}
					return true;
				}
				if (keyData == Keys.Escape)
				{
					this.b(true);
					return true;
				}
				if (keyData == Keys.F2)
				{
					if (this.B() != null)
					{
						this.f(this.B());
					}
					return true;
				}
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00018FB4 File Offset: 0x000171B4
		private void a(Graphics A_1, Rectangle A_2, DashStyle A_3)
		{
			Pen pen = new Pen(Color.Black);
			pen.DashStyle = A_3;
			if (A_2.Height <= 4)
			{
				A_2.Y -= 2;
				A_2.Height = 4;
			}
			JNSDL.a(A_1, pen, A_2);
			pen.Dispose();
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00019004 File Offset: 0x00017204
		protected void a(Graphics A_1)
		{
			if (this.C() != null && !(this.C() is JNSBN) && this.C().a() != this.b)
			{
				this.a(A_1, this.C().a, DashStyle.Dot);
			}
			if (this.B() != null && this.B().a() != this.b)
			{
				this.a(A_1, this.B().a, DashStyle.Solid);
			}
			if (this.a.Site != null)
			{
				ISelectionService selectionService = (ISelectionService)this.a.Site.GetService(typeof(ISelectionService));
				if (selectionService != null && selectionService.SelectionCount > 1)
				{
					foreach (object obj in selectionService.GetSelectedComponents())
					{
						Component component = (Component)obj;
						if (component is CommandBase)
						{
							foreach (object obj2 in this.a)
							{
								JNSD jnsd = (JNSD)obj2;
								if (jnsd.a == component)
								{
									this.a(A_1, jnsd.a, DashStyle.Dot);
									break;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00019170 File Offset: 0x00017370
		protected virtual void DrawBorder(Graphics g)
		{
			using (Pen pen = new Pen(this.a.l))
			{
				JNSDL.a(g, pen, base.ClientRectangle);
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000191B8 File Offset: 0x000173B8
		private void b(Graphics A_1)
		{
			if (this.e.Height > 0 && this.e.Width > 0)
			{
				Rectangle rect = this.e;
				rect.Y--;
				Brush brush = new LinearGradientBrush(rect, Color.White, this.a.r, LinearGradientMode.Vertical);
				A_1.FillRectangle(brush, this.e);
				using (Pen pen = new Pen(this.a.q))
				{
					A_1.DrawLine(pen, this.e.X, this.e.Y, this.e.Right - 1, this.e.Y);
				}
				brush.Dispose();
				if (this.a == DropDownResizeMode.Height)
				{
					int num = 17;
					int num2 = this.e.X + (this.e.Width - num) / 2;
					int num3 = this.e.Y + (this.e.Height - 2) / 2;
					for (int i = 0; i < 4; i++)
					{
						A_1.FillRectangle(Brushes.White, new Rectangle(num2 - 1, num3 + 1, 2, 2));
						using (Pen pen2 = new Pen(this.a.s))
						{
							A_1.DrawLine(pen2, (float)num2, (float)num3, (float)num2 + 0.5f, (float)num3);
						}
						using (Pen pen3 = new Pen(this.a.t))
						{
							A_1.DrawLine(pen3, (float)(num2 + 1), (float)num3, (float)num2 + 1.5f, (float)num3);
						}
						using (Pen pen4 = new Pen(this.a.u))
						{
							A_1.DrawLine(pen4, (float)num2, (float)(num3 + 1), (float)num2 + 0.5f, (float)(num3 + 1));
						}
						using (Pen pen5 = new Pen(this.a.v))
						{
							A_1.DrawLine(pen5, (float)(num2 + 1), (float)(num3 + 1), (float)num2 + 1.5f, (float)(num3 + 1));
						}
						num2 += 5;
					}
					return;
				}
				int num4 = 6;
				int num5 = this.d.Right - (this.d.Width - num4) / 2 - 2;
				int num6 = this.d.Y + (this.d.Height - num4) / 2 + 1;
				A_1.FillRectangle(Brushes.White, new Rectangle(num5 - 1, num6 + 1, 2, 2));
				using (Pen pen6 = new Pen(this.a.s))
				{
					A_1.DrawLine(pen6, (float)num5, (float)num6, (float)num5 + 0.5f, (float)num6);
				}
				using (Pen pen7 = new Pen(this.a.t))
				{
					A_1.DrawLine(pen7, (float)(num5 + 1), (float)num6, (float)num5 + 1.5f, (float)num6);
				}
				using (Pen pen8 = new Pen(this.a.u))
				{
					A_1.DrawLine(pen8, (float)num5, (float)(num6 + 1), (float)num5 + 0.5f, (float)(num6 + 1));
				}
				using (Pen pen9 = new Pen(this.a.v))
				{
					A_1.DrawLine(pen9, (float)(num5 + 1), (float)(num6 + 1), (float)num5 + 1.5f, (float)(num6 + 1));
				}
				num6 += 4;
				A_1.FillRectangle(Brushes.White, new Rectangle(num5 - 1, num6 + 1, 2, 2));
				using (Pen pen10 = new Pen(this.a.s))
				{
					A_1.DrawLine(pen10, (float)num5, (float)num6, (float)num5 + 0.5f, (float)num6);
				}
				using (Pen pen11 = new Pen(this.a.t))
				{
					A_1.DrawLine(pen11, (float)(num5 + 1), (float)num6, (float)num5 + 1.5f, (float)num6);
				}
				using (Pen pen12 = new Pen(this.a.u))
				{
					A_1.DrawLine(pen12, (float)num5, (float)(num6 + 1), (float)num5 + 0.5f, (float)(num6 + 1));
				}
				using (Pen pen13 = new Pen(this.a.v))
				{
					A_1.DrawLine(pen13, (float)(num5 + 1), (float)(num6 + 1), (float)num5 + 1.5f, (float)(num6 + 1));
				}
				num5 -= 4;
				A_1.FillRectangle(Brushes.White, new Rectangle(num5 - 1, num6 + 1, 2, 2));
				using (Pen pen14 = new Pen(this.a.s))
				{
					A_1.DrawLine(pen14, (float)num5, (float)num6, (float)num5 + 0.5f, (float)num6);
				}
				using (Pen pen15 = new Pen(this.a.t))
				{
					A_1.DrawLine(pen15, (float)(num5 + 1), (float)num6, (float)num5 + 1.5f, (float)num6);
				}
				using (Pen pen16 = new Pen(this.a.u))
				{
					A_1.DrawLine(pen16, (float)num5, (float)(num6 + 1), (float)num5 + 0.5f, (float)(num6 + 1));
				}
				using (Pen pen17 = new Pen(this.a.v))
				{
					A_1.DrawLine(pen17, (float)(num5 + 1), (float)(num6 + 1), (float)num5 + 1.5f, (float)(num6 + 1));
				}
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00019838 File Offset: 0x00017A38
		private void a(Graphics A_1, Rectangle A_2, JNSDG A_3)
		{
			using (Brush brush = new SolidBrush(A_3.n))
			{
				A_1.FillRectangle(brush, A_2);
			}
			using (Pen pen = new Pen(A_3.o))
			{
				A_1.DrawLine(pen, A_2.Right, A_2.Y, A_2.Right, A_2.Bottom - 1);
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000198C0 File Offset: 0x00017AC0
		internal JNSD B()
		{
			return this.e;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x000198C8 File Offset: 0x00017AC8
		internal void d(JNSD A_1)
		{
			if (this.e != A_1)
			{
				if (A_1 != null && A_1.a().j() == null)
				{
					this.a(null);
					A_1 = null;
				}
				this.e = A_1;
				if (this.e != null)
				{
					if (this.e.CommandType != CommandType.Gallery && this.e.a() is DropDownCommand)
					{
						this.ShowChildMenu(this.e, false);
					}
					else
					{
						this.a(null);
					}
				}
				base.Invalidate();
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00019944 File Offset: 0x00017B44
		internal JNSD C()
		{
			return this.c;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0001994C File Offset: 0x00017B4C
		internal void e(JNSD A_1)
		{
			if (this.c != A_1)
			{
				if (this.c != null)
				{
					if (this.c is JNSBN)
					{
						this.c.Hot = false;
					}
					else if (this.c.CommandType == CommandType.Gallery)
					{
						((JNSCG)this.c).b(null);
					}
				}
				if (A_1 is JNSBN)
				{
					A_1.Hot = true;
				}
				this.c = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x000199C1 File Offset: 0x00017BC1
		public JNSBN D()
		{
			if (this.a == null)
			{
				this.a = new JNSBN(this, this, true);
			}
			return this.a;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x000199DF File Offset: 0x00017BDF
		public void a(JNSBN A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Dispose();
				}
				this.a = A_1;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00019A04 File Offset: 0x00017C04
		private bool E()
		{
			if (this.n && this.a.Site != null)
			{
				ISelectionService selectionService = (ISelectionService)this.a.Site.GetService(typeof(ISelectionService));
				if (selectionService != null && selectionService.SelectionCount > 1)
				{
					return false;
				}
			}
			return this.n;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00019A5C File Offset: 0x00017C5C
		private void a(Component A_1, string A_2)
		{
			if (A_1 != null && A_1.Site != null)
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)A_1.Site.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					PropertyDescriptor member = TypeDescriptor.GetProperties(A_1).Find(A_2, true);
					componentChangeService.OnComponentChanging(A_1, member);
				}
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00019AA8 File Offset: 0x00017CA8
		private void a(Component A_1, string A_2, object A_3, object A_4)
		{
			if (A_1 != null && A_1.Site != null)
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)A_1.Site.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					PropertyDescriptor member = TypeDescriptor.GetProperties(A_1).Find(A_2, true);
					componentChangeService.OnComponentChanged(A_1, member, A_3, A_4);
				}
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00019AF8 File Offset: 0x00017CF8
		internal void a(CommandBase A_1, CommandCollection A_2, bool A_3)
		{
			this.b(false);
			if (A_2 != null)
			{
				this.c = A_1;
				this.n = true;
				if (this.E() && A_3)
				{
					this.b = A_1;
				}
				this.n = false;
				this.a(null);
				if (this.d() != null && this.d().Ribbon != null)
				{
					this.d().Ribbon.a(this.d(), global::a.a("ᒴᓎᓢ"));
				}
				else if (this.a() != null)
				{
					this.a().a(this.a, global::a.a("ᒽᓎᓡᓝ"));
				}
				A_2.Add(A_1);
				this.y();
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00019BA8 File Offset: 0x00017DA8
		internal void a(CommandBase A_1, JNSQ A_2, bool A_3)
		{
			this.b(false);
			if (A_2 != null)
			{
				this.c = A_1;
				this.n = true;
				if (this.E() && A_3)
				{
					this.b = A_1;
				}
				this.n = false;
				this.a(null);
				if (this.d() != null && this.d().Ribbon != null)
				{
					this.d().Ribbon.a(this.d(), global::a.a("ᒴᓎᓢ"));
				}
				else if (this.a() != null)
				{
					this.a().a(this.a, global::a.a("ᒽᓎᓡᓝ"));
				}
				A_2.Commands.Add(A_1);
				this.y();
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00019C5C File Offset: 0x00017E5C
		internal void b(bool A_1)
		{
			if (this.a != null)
			{
				if (!A_1 && this.a.a().Text.Length == 0)
				{
					A_1 = true;
				}
				string text = this.a.a().Text;
				this.a.a();
				this.a = null;
				if (!A_1)
				{
					if (this.b is ButtonCommand)
					{
						ButtonCommand buttonCommand = (ButtonCommand)this.b;
						if (buttonCommand.Text != text)
						{
							if (this.a() != null)
							{
								if (this.a is RibbonContextMenu)
								{
									this.a().a(this.a as RibbonContextMenu, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"));
								}
								else if (this.a is CommandBase)
								{
									this.a().a(this.a as CommandBase, global::a.a("ᒴᓎᓢ"));
								}
								else if (this.a is Ribbon)
								{
									this.a().a(this.a(), global::a.a("ᒽᓎᓡᓝ"));
								}
							}
							else if (this.a is RibbonStatusBar)
							{
								((RibbonStatusBar)this.a).a(this.a as RibbonStatusBar, global::a.a("ᒽᓎᓡᓝ"));
							}
							else if (this.a is RibbonContextMenu)
							{
								((RibbonContextMenu)this.a).a(this.a as RibbonContextMenu, global::a.a("ᒽᓎᓡᓝ"));
							}
							this.a(buttonCommand, global::a.a("ᒽᓎᓡᓝ"));
							object text2 = buttonCommand.Text;
							buttonCommand.Text = text;
							this.a(buttonCommand, global::a.a("ᒽᓎᓡᓝ"), text2, text);
						}
					}
				}
				else if (this.c == this.b)
				{
					this.c.Dispose();
				}
				this.c = null;
				this.b = null;
				this.y();
				return;
			}
			if (this.i() != null)
			{
				this.i().b(A_1);
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00019E60 File Offset: 0x00018060
		internal void F()
		{
			if (this.c != null)
			{
				DropDownCommand dropDownCommand = this.d() as DropDownCommand;
				if (dropDownCommand != null && dropDownCommand.Commands.Contains(this.c))
				{
					dropDownCommand.Commands.Remove(this.c);
				}
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00019EA8 File Offset: 0x000180A8
		private void f(JNSD A_1)
		{
			if (A_1 != null && this.E())
			{
				this.b = A_1.a();
				this.y();
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00019EC8 File Offset: 0x000180C8
		private void g(JNSD A_1)
		{
			if (A_1 != null && A_1.a() != null)
			{
				RibbonContextMenu ribbonContextMenu = new RibbonContextMenu();
				if (this.a() != null)
				{
					ribbonContextMenu.ImageList = this.a().e;
				}
				ButtonCommand buttonCommand = new ButtonCommand(global::a.a("ᒭᓎᓕᓎᓝᓎ"), global::a.a("ᒭᓎᓕᓎᓝᓎ"));
				buttonCommand.ImageIndex = 8;
				ButtonCommand buttonCommand2 = new ButtonCommand(global::a.a("ᒶᓘᓟᓎᒾᓙ"), global::a.a("ᒶᓘᓟᓎᒉᓞᓙ"));
				buttonCommand2.ImageIndex = 13;
				ButtonCommand buttonCommand3 = new ButtonCommand(global::a.a("ᒶᓘᓟᓎᒭᓘᓠᓗ"), global::a.a("ᒶᓘᓟᓎᒉᓍᓘᓠᓗ"));
				buttonCommand3.ImageIndex = 12;
				ButtonCommand buttonCommand4 = new ButtonCommand(global::a.a("ᒪᓍᓍᒺᒪ"), global::a.a("ᒪᓍᓍᒉᓝᓘᒉᒺᓞᓒᓌᓔᒉᒪᓌᓌᓎᓜᓜᒉᒽᓘᓘᓕᓋᓊᓛᒗᒗᒗ"));
				if (A_1.a().h() == 0)
				{
					buttonCommand2.Enabled = false;
				}
				if (A_1.a().h() == A_1.a().j().Commands.Count - 1)
				{
					buttonCommand3.Enabled = false;
				}
				if (this.a() == null || this.a().QuickAccessCommands.Contains(A_1.a()))
				{
					buttonCommand4.Visible = false;
				}
				buttonCommand.Tag = A_1.a();
				buttonCommand3.Tag = A_1.a();
				buttonCommand2.Tag = A_1.a();
				buttonCommand4.Tag = A_1.a();
				ribbonContextMenu.Commands.Add(buttonCommand);
				ribbonContextMenu.Commands.Add(buttonCommand2);
				ribbonContextMenu.Commands.Add(buttonCommand3);
				ribbonContextMenu.Commands.Add(new SeparatorCommand());
				ribbonContextMenu.Commands.Add(buttonCommand4);
				ribbonContextMenu.CommandClick += this.c;
				ribbonContextMenu.Show();
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001A078 File Offset: 0x00018278
		private void c(object A_1, CommandEventArgs A_2)
		{
			CommandBase commandBase = A_2.Command.Tag as CommandBase;
			string key;
			if (commandBase != null && (key = A_2.Command.Key) != null)
			{
				if (!(key == global::a.a("ᒭᓎᓕᓎᓝᓎ")))
				{
					if (!(key == global::a.a("ᒶᓘᓟᓎᒾᓙ")))
					{
						if (!(key == global::a.a("ᒶᓘᓟᓎᒭᓘᓠᓗ")))
						{
							if (key == global::a.a("ᒪᓍᓍᒺᒪ"))
							{
								if (this.a() != null)
								{
									this.a().QuickAccessCommands.Add(commandBase);
								}
							}
						}
						else
						{
							int num = commandBase.h();
							if (this.a() != null)
							{
								if (this.a is RibbonContextMenu)
								{
									this.a().a(this.a as RibbonContextMenu, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"));
								}
								else if (this.a is CommandBase)
								{
									this.a().a(this.a as CommandBase, global::a.a("ᒴᓎᓢ"));
								}
								else if (this.a is Ribbon)
								{
									this.a().a(this.a(), global::a.a("ᒽᓎᓡᓝ"));
								}
							}
							CommandCollection commandCollection = commandBase.a;
							if (commandCollection != null)
							{
								commandCollection.Remove(commandBase);
								commandCollection.Insert(num + 1, commandBase);
							}
						}
					}
					else
					{
						int num2 = commandBase.h();
						if (this.a() != null)
						{
							if (this.a is RibbonContextMenu)
							{
								this.a().a(this.a as RibbonContextMenu, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"));
							}
							else if (this.a is CommandBase)
							{
								this.a().a(this.a as CommandBase, global::a.a("ᒴᓎᓢ"));
							}
							else if (this.a is Ribbon)
							{
								this.a().a(this.a(), global::a.a("ᒽᓎᓡᓝ"));
							}
						}
						CommandCollection commandCollection2 = commandBase.a;
						if (commandCollection2 != null)
						{
							commandCollection2.Remove(commandBase);
							commandCollection2.Insert(num2 - 1, commandBase);
						}
					}
				}
				else
				{
					commandBase.Dispose();
				}
			}
			RibbonContextMenu ribbonContextMenu = A_1 as RibbonContextMenu;
			ribbonContextMenu.CommandClick -= this.c;
			ribbonContextMenu.Dispose();
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001A2C0 File Offset: 0x000184C0
		private void a(JNSD A_1, MouseEventArgs A_2)
		{
			if (A_1 is JNSBN)
			{
				A_1.OnMouseUp(A_2);
				return;
			}
			if (A_1 is JNSCG)
			{
				JNSCG jnscg = (JNSCG)A_1;
				JNSD jnsd = jnscg.a(A_2.X, A_2.Y);
				if (jnsd is JNSCQ)
				{
					jnsd.OnMouseUp(A_2);
					return;
				}
			}
			else if (A_1 is JNSAH && this.n)
			{
				this.f(A_1);
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001A328 File Offset: 0x00018528
		private void d(CommandBase A_1)
		{
			if (this.a.Site != null)
			{
				ISelectionService selectionService = (ISelectionService)this.a.Site.GetService(typeof(ISelectionService));
				if (selectionService != null)
				{
					if (selectionService.PrimarySelection == A_1)
					{
						this.n = true;
					}
					else
					{
						this.n = false;
					}
					ArrayList arrayList = new ArrayList();
					bool flag = false;
					if (Control.ModifierKeys == Keys.Control)
					{
						this.n = false;
						foreach (object obj in selectionService.GetSelectedComponents())
						{
							Component component = (Component)obj;
							if (component != A_1)
							{
								arrayList.Add(component);
							}
							else
							{
								flag = true;
							}
						}
					}
					if (!flag)
					{
						arrayList.Add(A_1);
					}
					selectionService.SetSelectedComponents(arrayList, SelectionTypes.Replace);
				}
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0001A410 File Offset: 0x00018610
		Control JNSAG.ParentControl
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0001A413 File Offset: 0x00018613
		int JNSAG.SmallItemHeight
		{
			get
			{
				return this.a.SmallItemHeight;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0001A420 File Offset: 0x00018620
		Size JNSAG.SmallImageSize
		{
			get
			{
				return this.a.SmallImageSize;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0001A42D File Offset: 0x0001862D
		Size JNSAG.LargeImageSize
		{
			get
			{
				return this.a.LargeImageSize;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0001A43A File Offset: 0x0001863A
		Font JNSAG.Font
		{
			get
			{
				return this.a.Font;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0001A447 File Offset: 0x00018647
		JNSDG JNSAG.ColorScheme
		{
			get
			{
				return this.a.ColorScheme;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0001A454 File Offset: 0x00018654
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x0001A45C File Offset: 0x0001865C
		JNSD JNSAG.FocusItem
		{
			get
			{
				return this.FocusItem;
			}
			set
			{
				this.FocusItem = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0001A465 File Offset: 0x00018665
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0001A47C File Offset: 0x0001867C
		JNSD JNSAG.MouseDownItem
		{
			get
			{
				if (this.a != null)
				{
					return this.a.MouseDownItem;
				}
				return null;
			}
			set
			{
				this.a.MouseDownItem = value;
			}
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001A48A File Offset: 0x0001868A
		ImageList JNSAG.GetImageList(CommandBase command)
		{
			return this.a.GetImageList(command);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0001A498 File Offset: 0x00018698
		ImageList JNSAG.GetLargeImageList(CommandBase command)
		{
			return this.a.GetLargeImageList(command);
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x0001A4A6 File Offset: 0x000186A6
		int JNSAG.MaxItemRows
		{
			get
			{
				return this.a.MaxItemRows;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0001A4B3 File Offset: 0x000186B3
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x0001A4C0 File Offset: 0x000186C0
		JNSD JNSAG.ActiveInputItem
		{
			get
			{
				return this.a.ActiveInputItem;
			}
			set
			{
				this.a.ActiveInputItem = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0001A4CE File Offset: 0x000186CE
		ISite JNSAG.Site
		{
			get
			{
				return this.a.Site;
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001A4DB File Offset: 0x000186DB
		Point JNSAG.PointToScreen(Point clientPoint)
		{
			return base.PointToScreen(clientPoint);
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0001A4E4 File Offset: 0x000186E4
		bool JNSAG.UseCompatibleTextRendering
		{
			get
			{
				return this.a.UseCompatibleTextRendering;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0001A4F1 File Offset: 0x000186F1
		RightToLeft JNSAG.RightToLeft
		{
			get
			{
				return this.a.RightToLeft;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0001A4FE File Offset: 0x000186FE
		bool JNSAG.IsInDesignMode
		{
			get
			{
				return this.a.IsInDesignMode;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0001A50B File Offset: 0x0001870B
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x0001A513 File Offset: 0x00018713
		JNSAM JNSAG.ChildMenu
		{
			get
			{
				return this.i();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0001A51C File Offset: 0x0001871C
		CommandCollection JNSAG.Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0001A524 File Offset: 0x00018724
		Form JNSAG.ParentForm
		{
			get
			{
				return this.a.ParentForm;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0001A531 File Offset: 0x00018731
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0001A539 File Offset: 0x00018739
		JNSD JNSAG.SelectedItem
		{
			get
			{
				return this.h();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0001A542 File Offset: 0x00018742
		bool JNSAG.ShowToolTips
		{
			get
			{
				return this.a.ShowToolTips;
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0001A54F File Offset: 0x0001874F
		void JNSAG.ShowQuickCustomizeMenu(CommandBase command)
		{
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x0001A551 File Offset: 0x00018751
		Ribbon JNSAG.Ribbon
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0001A878 File Offset: 0x00018A78
		private void G()
		{
			this.a = new Container();
			this.c = new Size(4, 4);
			this.g = 2;
			this.a = CommandSizeStyle.Small;
		}

		// Token: 0x0400025D RID: 605
		protected Rectangle a;

		// Token: 0x04000260 RID: 608
		protected Rectangle b;

		// Token: 0x04000261 RID: 609
		protected Rectangle c;

		// Token: 0x04000262 RID: 610
		protected bool a;

		// Token: 0x04000263 RID: 611
		protected bool b;

		// Token: 0x04000266 RID: 614
		internal bool c;

		// Token: 0x04000267 RID: 615
		internal bool d;

		// Token: 0x04000268 RID: 616
		internal bool e;

		// Token: 0x04000269 RID: 617
		private bool f;

		// Token: 0x0400026A RID: 618
		protected int a;

		// Token: 0x0400026C RID: 620
		private bool h;

		// Token: 0x0400026E RID: 622
		private JNSD c;

		// Token: 0x0400026F RID: 623
		private JNSAM a;

		// Token: 0x04000271 RID: 625
		private Timer a;

		// Token: 0x04000272 RID: 626
		private Timer b;

		// Token: 0x04000273 RID: 627
		protected int b;

		// Token: 0x04000274 RID: 628
		private Rectangle d;

		// Token: 0x04000275 RID: 629
		private Rectangle e;

		// Token: 0x04000276 RID: 630
		private bool i;

		// Token: 0x04000277 RID: 631
		private Point a;

		// Token: 0x04000278 RID: 632
		private DropDownResizeMode a;

		// Token: 0x04000279 RID: 633
		private Size a;

		// Token: 0x0400027A RID: 634
		private JNSBC a;

		// Token: 0x0400027D RID: 637
		private int c;

		// Token: 0x0400027E RID: 638
		protected bool j;

		// Token: 0x0400027F RID: 639
		private bool k;

		// Token: 0x04000280 RID: 640
		private PopupMenuType a;

		// Token: 0x04000281 RID: 641
		protected int d;

		// Token: 0x04000282 RID: 642
		private List<CommandBase> a;

		// Token: 0x04000283 RID: 643
		internal bool l;

		// Token: 0x04000286 RID: 646
		internal bool m;

		// Token: 0x04000287 RID: 647
		private JNSBN a;

		// Token: 0x04000288 RID: 648
		internal JNSDN a;

		// Token: 0x04000289 RID: 649
		private JNSD e;

		// Token: 0x0400028A RID: 650
		internal CommandBase b;

		// Token: 0x0400028B RID: 651
		private CommandBase c;

		// Token: 0x0400028C RID: 652
		private bool n;

		// Token: 0x0400028D RID: 653
		private Point b;

		// Token: 0x0400028E RID: 654
		public Size b;

		// Token: 0x0400028F RID: 655
		public Point c;

		// Token: 0x04000290 RID: 656
		internal bool o;

		// Token: 0x04000291 RID: 657
		private int e;

		// Token: 0x04000292 RID: 658
		protected int f;

		// Token: 0x04000293 RID: 659
		private bool p = true;

		// Token: 0x04000294 RID: 660
		protected Ribbon a;

		// Token: 0x04000295 RID: 661
		private IntPtr a;

		// Token: 0x04000296 RID: 662
		protected Size c;

		// Token: 0x04000297 RID: 663
		protected int g;

		// Token: 0x04000298 RID: 664
		internal Size d;

		// Token: 0x04000299 RID: 665
		internal CommandSizeStyle a;

		// Token: 0x0400029B RID: 667
		internal int h;

		// Token: 0x0400029E RID: 670
		private bool q;

		// Token: 0x0400029F RID: 671
		private static readonly object a = new object();
	}
}
