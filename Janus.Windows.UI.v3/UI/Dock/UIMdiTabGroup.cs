using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Dock.Internal;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000060 RID: 96
	[ToolboxItem(false)]
	public class UIMdiTabGroup : Control, JNSJ, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000F9B RID: 3995 RVA: 0x0005DFC4 File Offset: 0x0005C1C4
		internal UIMdiTabGroup(JNSBA mdiHandler)
		{
			this.a = global::a.a("");
			this.a = -1f;
			this.a = mdiHandler;
			this.a = true;
			this.a = new ArrayList();
			this.a = new JNSCR(this);
			base.SetStyle(ControlStyles.Selectable, false);
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x0005E030 File Offset: 0x0005C230
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				if (this.b != null)
				{
					this.b.Dispose();
					this.b = null;
				}
				this.a = null;
				this.b(null);
				if (this.a != null)
				{
					this.a.a();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x0005E0A8 File Offset: 0x0005C2A8
		public UIMdiChildTab GetChildTabAt(Point pt)
		{
			return this.GetChildTabAt(pt.X, pt.Y);
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x0005E0C0 File Offset: 0x0005C2C0
		public UIMdiChildTab GetChildTabAt()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.GetChildTabAt(point.X, point.Y);
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x0005E0F0 File Offset: 0x0005C2F0
		public UIMdiChildTab GetChildTabAt(int x, int y)
		{
			JNSU jnsu = this.a(x, y);
			if (jnsu != null)
			{
				return jnsu.a();
			}
			return null;
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0005E114 File Offset: 0x0005C314
		public MdiTabHitTest HitTest()
		{
			Point p = Cursor.Position;
			p = base.PointToClient(p);
			return this.HitTest(p.X, p.Y);
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0005E143 File Offset: 0x0005C343
		public MdiTabHitTest HitTest(Point pt)
		{
			return this.HitTest(pt.X, pt.Y);
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x0005E15C File Offset: 0x0005C35C
		public MdiTabHitTest HitTest(int x, int y)
		{
			JNSU jnsu = this.a(x, y);
			if (jnsu != null)
			{
				switch (jnsu.a())
				{
				case TabButtonType.ChildForm:
					return MdiTabHitTest.ChildTab;
				case TabButtonType.ScrollLeft:
					return MdiTabHitTest.ScrollLeft;
				case TabButtonType.ScrollRight:
					return MdiTabHitTest.ScrollRight;
				case TabButtonType.Close:
					return MdiTabHitTest.CloseButton;
				case TabButtonType.ActiveFiles:
					return MdiTabHitTest.ActiveFiles;
				}
			}
			return MdiTabHitTest.None;
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x0005E1A4 File Offset: 0x0005C3A4
		private int a()
		{
			Graphics graphics = base.CreateGraphics();
			if (this.a != null)
			{
				this.a = this.a.a(graphics, this.Font, 1, base.ClientRectangle, -1).Height + 1;
				graphics.Dispose();
				return this.a;
			}
			return 20;
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x0005E1FB File Offset: 0x0005C3FB
		internal JNSBA b()
		{
			return this.a;
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x0005E203 File Offset: 0x0005C403
		public int GroupIndex
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a().IndexOf(this);
				}
				return -1;
			}
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x0005E220 File Offset: 0x0005C420
		public bool ContainsForm(Form form)
		{
			foreach (object obj in ((IEnumerable)this.a))
			{
				JNSU jnsu = (JNSU)obj;
				if (jnsu.a().Form == form)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x0005E288 File Offset: 0x0005C488
		[Browsable(false)]
		public UIMdiChildTab[] MdiTabs
		{
			get
			{
				UIMdiChildTab[] array = new UIMdiChildTab[this.a.a()];
				for (int i = 0; i < this.a.a(); i++)
				{
					array[i] = this.a.a(i).a();
				}
				return array;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x0005E2D1 File Offset: 0x0005C4D1
		public UIPanelManager PanelManager
		{
			get
			{
				return this.a.a();
			}
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0005E2DE File Offset: 0x0005C4DE
		internal Rectangle c()
		{
			return this.a;
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0005E2E6 File Offset: 0x0005C4E6
		internal void a(Rectangle A_1)
		{
			this.a = A_1;
			this.b(true);
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0005E2F8 File Offset: 0x0005C4F8
		internal UIFormatStyle a(UIMdiChildTab A_1, ButtonState A_2, bool A_3)
		{
			UIFormatStyle uiformatStyle = this.PanelManager.a(A_2, A_3);
			if (A_3)
			{
				return uiformatStyle;
			}
			uiformatStyle.a(this.PanelManager.b(ButtonState.Normal));
			if (A_1 != null)
			{
				if (this.PanelManager.TabbedMdiSettings.a() == PanelVisualStyle.Office2003 || this.PanelManager.TabbedMdiSettings.a() == PanelVisualStyle.VS2005 || this.PanelManager.TabbedMdiSettings.a() == PanelVisualStyle.Office2007)
				{
					UIFormatStyle uiformatStyle2 = new UIFormatStyle(A_1.StateStyles.FormatStyle);
					if (!uiformatStyle2.BackColor.IsEmpty && uiformatStyle2.BackColorGradient == Color.Empty)
					{
						uiformatStyle2.BackColorGradient = A_1.StateStyles.FormatStyle.BackColor;
						uiformatStyle2.BackColor = JNSBD.a(Color.White, A_1.StateStyles.FormatStyle.BackColor, 0.75f);
						uiformatStyle2.BlendGradient = uiformatStyle2.Blend;
					}
					uiformatStyle = uiformatStyle.a(uiformatStyle2);
				}
				else
				{
					uiformatStyle = uiformatStyle.a(A_1.StateStyles.FormatStyle);
				}
			}
			uiformatStyle = uiformatStyle.a(this.PanelManager.b(A_2));
			if (A_1 != null)
			{
				UIFormatStyle uiformatStyle3 = null;
				switch (A_2)
				{
				case ButtonState.Hot:
					uiformatStyle3 = new UIFormatStyle(A_1.StateStyles.HotFormatStyle);
					break;
				case ButtonState.Selected:
					uiformatStyle3 = new UIFormatStyle(A_1.StateStyles.SelectedFormatStyle);
					break;
				case ButtonState.Pressed:
					uiformatStyle3 = new UIFormatStyle(A_1.StateStyles.PressedFormatStyle);
					break;
				}
				if (uiformatStyle3 != null)
				{
					if ((this.PanelManager.TabbedMdiSettings.a() == PanelVisualStyle.Office2003 || this.PanelManager.TabbedMdiSettings.a() == PanelVisualStyle.Office2007) && !uiformatStyle3.BackColor.IsEmpty && uiformatStyle3.BackColorGradient == Color.Empty)
					{
						uiformatStyle3.BackColorGradient = uiformatStyle3.BackColor;
						uiformatStyle3.BackColor = JNSBD.a(Color.White, uiformatStyle3.BackColorGradient, 0.75f);
						uiformatStyle3.BlendGradient = uiformatStyle3.Blend;
					}
					uiformatStyle = uiformatStyle.a(uiformatStyle3);
				}
			}
			return uiformatStyle;
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x0005E500 File Offset: 0x0005C700
		internal void a(bool A_1)
		{
			if (base.IsDisposed)
			{
				return;
			}
			int a_ = 0;
			if (this.a != null)
			{
				if (this.PanelManager.TabbedMdiSettings.ScrollButtons != TabScrollButtons.UseContextMenu)
				{
					a_ = this.a.b();
				}
				this.a.a();
			}
			this.a = new JNSCR(this);
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSU jnsu = new JNSU(TabButtonType.ChildForm, (UIMdiChildTab)this.a[i], this.PanelManager.UseCompatibleTextRendering);
				if (jnsu.a().Form == this.d())
				{
					jnsu.a(true);
				}
				this.a.a(jnsu);
				if (this.a != null && this.a.a() == TabButtonType.ChildForm && jnsu.a().Form == this.a.a().Form)
				{
					this.a = jnsu;
				}
			}
			Graphics graphics = base.CreateGraphics();
			Size size;
			if (A_1)
			{
				size = this.a.a(graphics, this.Font, 1, base.ClientRectangle, -1);
			}
			else
			{
				size = this.a.a(graphics, this.Font, 1, base.ClientRectangle, this.a);
			}
			graphics.Dispose();
			this.a.a(a_);
			int height = size.Height;
			if (A_1 && height != this.a)
			{
				this.a = height;
				this.b(true);
			}
			base.Invalidate();
			if (this.a.a() != null)
			{
				this.a.a().Invalidate();
			}
			foreach (object obj in this.a)
			{
				UIMdiChildTab uimdiChildTab = (UIMdiChildTab)obj;
				uimdiChildTab.a();
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x0005E6F0 File Offset: 0x0005C8F0
		public UIMdiChildTab SelectedTab
		{
			get
			{
				if (this.a != null)
				{
					foreach (object obj in this.a)
					{
						UIMdiChildTab uimdiChildTab = (UIMdiChildTab)obj;
						if (uimdiChildTab.Form == this.a)
						{
							return uimdiChildTab;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0005E760 File Offset: 0x0005C960
		internal Form d()
		{
			return this.a;
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0005E768 File Offset: 0x0005C968
		internal void a(Form A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a(false);
				this.a.d();
				if (this.a != null)
				{
					this.a.BringToFront();
				}
			}
			if (this.a.a(A_1))
			{
				base.Invalidate();
			}
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0005E7C0 File Offset: 0x0005C9C0
		internal UIMdiChildTab b(Form A_1)
		{
			UIMdiChildTab uimdiChildTab = new UIMdiChildTab(this, A_1);
			this.PanelManager.a(uimdiChildTab);
			this.a.Add(uimdiChildTab);
			this.a(true);
			this.PanelManager.g(uimdiChildTab);
			if (this.a != null)
			{
				this.a.BringToFront();
			}
			return uimdiChildTab;
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0005E815 File Offset: 0x0005CA15
		internal void a(UIMdiChildTab A_1)
		{
			A_1.a(this);
			this.a.Add(A_1);
			this.a(true);
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0005E834 File Offset: 0x0005CA34
		internal UIMdiChildTab a(Form A_1, bool A_2)
		{
			UIMdiChildTab result = null;
			int num = -1;
			for (int i = 0; i < this.a.Count; i++)
			{
				UIMdiChildTab uimdiChildTab = (UIMdiChildTab)this.a[i];
				if (uimdiChildTab.Form == A_1)
				{
					result = uimdiChildTab;
					if (A_2)
					{
						this.PanelManager.c(uimdiChildTab);
						uimdiChildTab.b();
					}
					else
					{
						uimdiChildTab.a(null);
					}
					this.a.Remove(uimdiChildTab);
					num = i;
					break;
				}
			}
			this.a(true);
			if (this.SelectedTab == null)
			{
				if (num > this.a.Count - 1)
				{
					num = this.a.Count - 1;
				}
				if (num >= 0)
				{
					this.a(((UIMdiChildTab)this.a[num]).Form);
					this.d().BringToFront();
					this.a.Refresh();
				}
			}
			if (this.a.a(this.a))
			{
				base.Invalidate();
			}
			return result;
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0005E923 File Offset: 0x0005CB23
		public Rectangle FormRectangle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x0005E92B File Offset: 0x0005CB2B
		public int TabCount
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0005E938 File Offset: 0x0005CB38
		private void b(bool A_1)
		{
			Rectangle bounds = this.a;
			if (A_1)
			{
				this.a();
			}
			bounds.Height = this.a;
			if (bounds.Height > this.a.Height)
			{
				bounds.Height = this.a.Height;
			}
			else
			{
				bounds.Height = this.a;
			}
			Point point = bounds.Location;
			if (this.a.a() != null)
			{
				point = this.a.a().PointToScreen(point);
			}
			point = this.a.a().PointToClient(point);
			bounds.Location = point;
			base.Bounds = bounds;
			this.b = this.a;
			this.b.Y = this.b.Y + bounds.Height;
			this.b.Height = this.b.Height - bounds.Height;
			this.b = this.PanelManager.TabbedMdiSettings.WindowPadding.a(this.b);
			if (this.b.Height < 0)
			{
				this.b.Height = 0;
			}
			if (this.b.Width < 0)
			{
				this.b.Height = 0;
			}
			foreach (object obj in this.a)
			{
				UIMdiChildTab uimdiChildTab = (UIMdiChildTab)obj;
				uimdiChildTab.a();
			}
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0005EAC4 File Offset: 0x0005CCC4
		protected override void OnPaint(PaintEventArgs pe)
		{
			JNSAH jnsah = this.PanelManager.k();
			UIFormatStyle formatStyle = this.PanelManager.m();
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Height = this.a;
			jnsah.DrawTabStrip(pe.Graphics, this, clientRectangle, formatStyle, this.PanelManager.TabbedMdiSettings.BorderColor, PanelDockStyle.Top);
			Rectangle rectangle = this.a.a(base.ClientRectangle);
			Region region = new Region(rectangle);
			Region clip = pe.Graphics.Clip;
			pe.Graphics.Clip = region;
			int num = -1;
			for (int i = this.a.a() - 1; i >= 0; i--)
			{
				JNSU jnsu = this.a.a(i);
				Rectangle bounds = this.a.a(i, false);
				if (!bounds.IsEmpty && jnsu.c())
				{
					if (jnsu.a().Form == this.a)
					{
						num = i;
					}
					else
					{
						if (this.PanelManager.TabbedMdiSettings.a())
						{
							bounds.Y += 4;
							bounds.Height -= 4;
						}
						else
						{
							bounds.Y += 2;
							bounds.Height -= 2;
						}
						UIFormatStyle formatStyle2 = this.a(jnsu.a(), jnsu.a(), false);
						jnsah.DrawMdiTabBackground(pe.Graphics, this, formatStyle2, jnsu.a(), bounds, false);
						bounds = this.a.a(i, true);
						if (!bounds.IsEmpty)
						{
							bounds.Y++;
							bounds.Height -= 2;
							jnsah.DrawMdiTabForeground(pe.Graphics, this, jnsu.a(), formatStyle2, jnsu.a(), bounds, rectangle);
						}
					}
				}
			}
			if (num != -1)
			{
				JNSU jnsu2 = this.a.a(num);
				Rectangle bounds2 = this.a.a(num, false);
				if (this.PanelManager.TabbedMdiSettings.a())
				{
					bounds2.Y += 4;
					bounds2.Height -= 4;
				}
				else
				{
					bounds2.Y += 2;
					bounds2.Height -= 2;
				}
				ButtonState buttonState;
				if (this.PanelManager.TabbedMdiSettings.a() == PanelVisualStyle.Office2003 || this.PanelManager.TabbedMdiSettings.a() == PanelVisualStyle.Office2007)
				{
					buttonState = jnsu2.a();
				}
				else
				{
					buttonState = jnsu2.b();
				}
				UIFormatStyle formatStyle3 = this.a(jnsu2.a(), buttonState, false);
				jnsah.DrawMdiTabBackground(pe.Graphics, this, formatStyle3, buttonState, bounds2, true);
				bounds2 = this.a.a(num, true);
				if (!bounds2.IsEmpty)
				{
					bounds2.Y++;
					bounds2.Height -= 2;
					formatStyle3 = this.a(jnsu2.a(), jnsu2.a(), false);
					jnsah.DrawMdiTabForeground(pe.Graphics, this, jnsu2.a(), formatStyle3, jnsu2.a(), bounds2, rectangle);
				}
			}
			pe.Graphics.Clip = clip;
			region.Dispose();
			if (this.a.a() != null)
			{
				jnsah.DrawPanelButton(pe.Graphics, PanelCaptionStyle.Standard, null, PanelButtonType.CloseButton, this.a.a().a(), this.a.a().a(), null, this.a(null, this.a.a().a(), true), UIPanelManager.a(0, this.PanelManager.DefaultPanelSettings));
			}
			if (this.a.b() != null)
			{
				ButtonState buttonState2 = this.a.b().a();
				if (this.a.b())
				{
					buttonState2 = ButtonState.Hot;
				}
				if (this.a.d)
				{
					jnsah.DrawPanelButton(pe.Graphics, PanelCaptionStyle.Standard, null, PanelButtonType.ActiveFiles, this.a.b().a(), buttonState2, null, this.a(null, buttonState2, true), UIPanelManager.a(6, this.PanelManager.DefaultPanelSettings));
				}
				else
				{
					jnsah.DrawPanelButton(pe.Graphics, PanelCaptionStyle.Standard, null, PanelButtonType.ActiveFiles, this.a.b().a(), buttonState2, null, this.a(null, buttonState2, true), UIPanelManager.a(5, this.PanelManager.DefaultPanelSettings));
				}
			}
			if (this.a.c() != null)
			{
				jnsah.DrawPanelButton(pe.Graphics, PanelCaptionStyle.Standard, null, PanelButtonType.ScrollLeft, this.a.c().a(), this.a.c().a(), null, this.a(null, this.a.c().a(), true), null);
			}
			if (this.a.c() != null)
			{
				jnsah.DrawPanelButton(pe.Graphics, PanelCaptionStyle.Standard, null, PanelButtonType.ScrollRight, this.a.d().a(), this.a.d().a(), null, this.a(null, this.a.d().a(), true), null);
			}
			rectangle.Width++;
			rectangle.Inflate(0, -1);
			if (this.PanelManager.TabbedMdiSettings.a() != PanelVisualStyle.VS2005)
			{
				jnsah.DrawSeparator(pe.Graphics, this.PanelManager.TabbedMdiSettings.BorderColor, rectangle);
			}
			base.OnPaint(pe);
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0005F016 File Offset: 0x0005D216
		protected override void OnResize(EventArgs e)
		{
			this.a(false);
			base.OnResize(e);
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0005F028 File Offset: 0x0005D228
		private JNSU a(int A_1, int A_2)
		{
			return this.a.a(this.a, A_1, A_2);
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0005F04A File Offset: 0x0005D24A
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			base.Invalidate();
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0005F05C File Offset: 0x0005D25C
		protected override void OnClick(EventArgs e)
		{
			Point point = base.PointToClient(Cursor.Position);
			JNSU jnsu = this.a(point.X, point.Y);
			if (jnsu != null && jnsu.a() != null && this.PanelManager != null)
			{
				this.PanelManager.d(jnsu.a());
			}
			base.OnClick(e);
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0005F0B8 File Offset: 0x0005D2B8
		protected override void OnDoubleClick(EventArgs e)
		{
			Point point = base.PointToClient(Cursor.Position);
			JNSU jnsu = this.a(point.X, point.Y);
			if (jnsu != null && jnsu.a() != null && this.PanelManager != null)
			{
				this.PanelManager.e(jnsu.a());
			}
			base.OnDoubleClick(e);
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0005F114 File Offset: 0x0005D314
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			JNSU jnsu = this.a(e.X, e.Y);
			if (jnsu != null && this.PanelManager != null && jnsu.a() != null)
			{
				this.PanelManager.b(jnsu.a(), e);
			}
			if (this.a != null && this.a.a(false, e.X, e.Y))
			{
				if (this.a.a() == TabButtonType.Close)
				{
					bool flag = this.PanelManager.b(this.SelectedTab);
					if (!flag)
					{
						goto IL_125;
					}
					UIMdiChildTab selectedTab = this.SelectedTab;
					this.d().Close();
					if (this.a == null || this.a.a() <= 0 || this.ContainsForm(this.a.a().ActiveMdiChild))
					{
						goto IL_125;
					}
					UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
					uipermission.Assert();
					try
					{
						this.a.a(this.a.a() - 1).a().Form.Activate();
						goto IL_125;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				if (this.a.a() == TabButtonType.ActiveFiles)
				{
					this.a.e();
				}
			}
			IL_125:
			this.c(null);
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x0005F260 File Offset: 0x0005D460
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.b(null);
			JNSU jnsu = this.a(e.X, e.Y);
			if (e.Button == MouseButtons.Left && jnsu != null)
			{
				this.c(jnsu);
				if (this.PanelManager != null && jnsu.a() != null)
				{
					this.PanelManager.a(jnsu.a(), e);
					jnsu = null;
				}
			}
			if (jnsu != null && this.PanelManager != null && jnsu.a() != null)
			{
				this.PanelManager.a(jnsu.a(), e);
			}
			base.OnMouseDown(e);
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0005F2EE File Offset: 0x0005D4EE
		internal void e()
		{
			if (this.a != null)
			{
				this.a.q();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0005F324 File Offset: 0x0005D524
		internal void a(JNSU A_1)
		{
			if (A_1 == null || A_1.f)
			{
				this.a(global::a.a(""), Rectangle.Empty);
				return;
			}
			if (A_1.a() == TabButtonType.Close)
			{
				this.a(this.PanelManager.BuiltInTexts[PanelsBuiltInText.CloseMdiToolTip], Rectangle.Empty);
				return;
			}
			if (A_1.a() == TabButtonType.ActiveFiles)
			{
				this.a(this.PanelManager.BuiltInTexts[PanelsBuiltInText.ActiveFilesToolTip], Rectangle.Empty);
				return;
			}
			if (A_1.a() == TabButtonType.ScrollLeft)
			{
				this.a(this.PanelManager.BuiltInTexts[PanelsBuiltInText.ScrollMdiLeftToolTip], Rectangle.Empty);
				return;
			}
			if (A_1.a() == TabButtonType.ScrollRight)
			{
				this.a(this.PanelManager.BuiltInTexts[PanelsBuiltInText.ScrollMdiRightToolTip], Rectangle.Empty);
				return;
			}
			Rectangle a_ = this.a.a(A_1, false);
			this.a(A_1.a().ToolTipText, a_);
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0005F40C File Offset: 0x0005D60C
		internal void a(string A_1, Rectangle A_2)
		{
			if (A_1.Length <= 0)
			{
				this.e();
				return;
			}
			if (!JNSG.c())
			{
				if (this.a == null)
				{
					this.a = new ToolTip();
					this.a.ShowAlways = true;
				}
				this.a.SetToolTip(this, A_1);
				return;
			}
			if (this.a == null)
			{
				JanusColorScheme colorScheme = null;
				bool useCompatibleTextRendering = false;
				if (this.PanelManager != null)
				{
					colorScheme = this.PanelManager.v();
					useCompatibleTextRendering = this.PanelManager.UseCompatibleTextRendering;
				}
				this.a = new JNSCC(this.Font, colorScheme, useCompatibleTextRendering);
				if (!A_2.IsEmpty)
				{
					this.a.a = base.PointToScreen(new Point(A_2.X + 4, A_2.Bottom - 12));
				}
				this.a.a(A_1, this);
				return;
			}
			if (!A_2.IsEmpty)
			{
				this.a.a = base.PointToScreen(new Point(A_2.X + 4, A_2.Bottom - 12));
			}
			this.a.a(A_1);
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0005F51D File Offset: 0x0005D71D
		internal JNSU f()
		{
			return this.a.e();
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0005F52A File Offset: 0x0005D72A
		internal void b(JNSU A_1)
		{
			if (this.f() != A_1)
			{
				this.a.b(A_1);
				this.a(A_1);
				base.Invalidate();
			}
			if (this.f() == null)
			{
				this.h();
				return;
			}
			this.g();
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0005F564 File Offset: 0x0005D764
		private void g()
		{
			if (this.a == null)
			{
				this.a = new Timer();
				this.a.Interval = 250;
				this.a.Tick += this.a;
				this.a.Enabled = true;
			}
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0005F5B8 File Offset: 0x0005D7B8
		private void h()
		{
			try
			{
				if (this.a != null)
				{
					Timer timer = this.a;
					this.a = null;
					timer.Enabled = false;
					timer.Stop();
					timer.Tick -= this.a;
					if (timer != null)
					{
						timer.Dispose();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0005F61C File Offset: 0x0005D81C
		private void a(object A_1, EventArgs A_2)
		{
			Point pt = base.PointToClient(Cursor.Position);
			if (!base.ClientRectangle.Contains(pt))
			{
				this.b(null);
			}
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0005F64D File Offset: 0x0005D84D
		internal JNSU i()
		{
			return this.a;
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0005F658 File Offset: 0x0005D858
		internal void c(JNSU A_1)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.d(false);
					this.a.g = false;
				}
				this.a = A_1;
				if (this.a != null)
				{
					if (this.a.a() == TabButtonType.ChildForm)
					{
						uipermission.Assert();
						try
						{
							this.a.a().Form.Activate();
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
						}
						if (this.a != null && this.a.a().Form != null)
						{
							if (this.a.a().Form.ActiveControl != null)
							{
								this.a.a().Form.ActiveControl.Select();
							}
							else
							{
								this.a.a().Form.Select();
							}
						}
						else
						{
							this.a.a().Select();
						}
					}
					else
					{
						this.a.g = true;
					}
					if (this.a != null)
					{
						if (this.a.a() == TabButtonType.ScrollRight)
						{
							JNSCR jnscr = this.a;
							jnscr.a(jnscr.b() + 1);
							this.j();
						}
						if (this.a.a() == TabButtonType.ScrollLeft)
						{
							JNSCR jnscr2 = this.a;
							jnscr2.a(jnscr2.b() - 1);
							this.j();
						}
					}
				}
				base.Invalidate();
				return;
			}
			if (this.a != null && this.a.a() == TabButtonType.ChildForm)
			{
				uipermission.Assert();
				try
				{
					this.a.a().Form.Activate();
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0005F80C File Offset: 0x0005DA0C
		private void j()
		{
			if (this.b == null)
			{
				this.b = new Timer();
				this.b.Interval = 150;
				this.b.Tick += this.b;
				this.b.Enabled = true;
			}
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0005F860 File Offset: 0x0005DA60
		private void k()
		{
			try
			{
				if (this.b != null)
				{
					Timer timer = this.b;
					this.b = null;
					timer.Stop();
					timer.Tick -= this.b;
					if (timer != null)
					{
						timer.Dispose();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0005F8BC File Offset: 0x0005DABC
		private void b(object A_1, EventArgs A_2)
		{
			if (!base.Capture || this.a == null)
			{
				this.k();
				return;
			}
			if (this.a.g && !this.a.f)
			{
				if (this.a.a() == TabButtonType.ScrollLeft)
				{
					JNSCR jnscr = this.a;
					jnscr.a(jnscr.b() - 1);
					base.Invalidate();
				}
				else if (this.a.a() == TabButtonType.ScrollRight)
				{
					JNSCR jnscr2 = this.a;
					jnscr2.a(jnscr2.b() + 1);
					base.Invalidate();
				}
			}
			if (this.b != null)
			{
				this.b.Interval = 200;
			}
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0005F964 File Offset: 0x0005DB64
		protected override void OnMouseMove(MouseEventArgs e)
		{
			this.a.e();
			Control control = JNSBD.a(this);
			if (control != null && control.ContainsFocus && e.Button == MouseButtons.None)
			{
				this.b(this.a(e.X, e.Y));
			}
			else
			{
				this.b(null);
			}
			if (this.a != null)
			{
				if (this.a.a() == TabButtonType.ChildForm)
				{
					if (this.a != null)
					{
						this.p();
					}
					else
					{
						this.o();
					}
				}
				else
				{
					bool g = this.a.g;
					this.a.g = this.a.a(false, e.X, e.Y);
					if (this.a.g != g)
					{
						base.Invalidate();
					}
				}
			}
			base.OnMouseMove(e);
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0005FA2F File Offset: 0x0005DC2F
		protected override void OnMouseLeave(EventArgs e)
		{
			this.b(null);
			this.c(null);
			base.OnMouseLeave(e);
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0005FA46 File Offset: 0x0005DC46
		internal bool l()
		{
			return this.c;
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0005FA50 File Offset: 0x0005DC50
		internal void c(bool A_1)
		{
			if (this.c != A_1)
			{
				if (this.c)
				{
					this.a.Dispose();
					this.a = null;
				}
				this.c = A_1;
				if (this.c)
				{
					this.a = new UISplitterMdi(this);
					UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
					uipermission.Assert();
					try
					{
						this.a.Parent = base.Parent;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					this.a.Visible = true;
				}
			}
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0005FAE0 File Offset: 0x0005DCE0
		internal UISplitterMdi m()
		{
			return this.a;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0005FAE8 File Offset: 0x0005DCE8
		void JNSJ.CancelSizing()
		{
			this.d(true);
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0005FAF1 File Offset: 0x0005DCF1
		void JNSJ.EraseSizingBar()
		{
			this.n();
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x0005FAF9 File Offset: 0x0005DCF9
		bool JNSJ.AllowCancelDrag
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0005FB04 File Offset: 0x0005DD04
		private void n()
		{
			if (this.PanelManager.TabbedMdiSettings.DockingStyleMode == DockingStyleMode.VS2005)
			{
				this.q();
				return;
			}
			if (!this.c.IsEmpty)
			{
				JNSBD.a(new Rectangle[]
				{
					this.c
				});
				this.c = Rectangle.Empty;
			}
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0005FB64 File Offset: 0x0005DD64
		private void d(bool A_1)
		{
			if (!this.d)
			{
				return;
			}
			Cursor.Current = Cursors.Default;
			this.d = false;
			this.n();
			if (this.a != null)
			{
				this.a.a();
				SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
				securityPermission.Assert();
				try
				{
					Application.RemoveMessageFilter(this.a);
				}
				catch
				{
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				this.a = null;
			}
			if (!A_1)
			{
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				if (this.a != null)
				{
					this.a.a(this.a, this.i().a().Form);
					uipermission.Assert();
					try
					{
						this.i().a().Form.Activate();
						goto IL_12B;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				if (this.b != -1)
				{
					if (this.PanelManager.MdiTabGroups.Length <= 1)
					{
						this.PanelManager.TabbedMdiSettings.GroupOrientation = this.a;
					}
					this.a.a(this.b, this.i().a().Form);
					uipermission.Assert();
					try
					{
						this.i().a().Form.Activate();
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
			IL_12B:
			this.a = null;
			this.b = -1;
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0005FCE0 File Offset: 0x0005DEE0
		private void o()
		{
			if (this.d)
			{
				return;
			}
			if (this.PanelManager.TabbedMdiSettings.AllowDrag && this.a.a().MdiChildren.Length > 1)
			{
				this.b = -1;
				this.d = true;
				this.a = new JNSDJ(this);
				SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
				securityPermission.Assert();
				try
				{
					Application.AddMessageFilter(this.a);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0005FD68 File Offset: 0x0005DF68
		private bool a(MdiGroupOrientation A_1)
		{
			return A_1 == this.PanelManager.TabbedMdiSettings.GroupOrientation || this.a.a().Count < 2;
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x0005FD94 File Offset: 0x0005DF94
		private Cursor a(int A_1)
		{
			if (A_1 == 0)
			{
				if (this.a == null)
				{
					Stream stream = new MemoryStream(JNSAC.a());
					this.a = new Cursor(stream);
					stream.Close();
				}
				return this.a;
			}
			if (this.b == null)
			{
				Stream stream = new MemoryStream(JNSAC.b());
				this.b = new Cursor(stream);
				stream.Close();
			}
			return this.b;
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0005FE0C File Offset: 0x0005E00C
		private void p()
		{
			this.a = null;
			this.b = -1;
			Point position = Cursor.Position;
			Point pt = base.PointToClient(position);
			JNSU jnsu = this.a(pt.X, pt.Y);
			if (jnsu != null && jnsu.a() == TabButtonType.ChildForm && jnsu != this.a)
			{
				this.a(this.a, jnsu);
			}
			if (!base.ClientRectangle.Contains(pt))
			{
				Point pt2 = this.a.a().PointToClient(position);
				if (!this.a.a().ClientRectangle.Contains(pt2))
				{
					Cursor.Current = this.a(1);
					this.d(Rectangle.Empty);
					return;
				}
				Cursor.Current = this.a(0);
				foreach (object obj in this.a.a())
				{
					UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)obj;
					Point pt3 = uimdiTabGroup.PointToClient(position);
					if (uimdiTabGroup.ClientRectangle.Contains(pt3))
					{
						this.a = uimdiTabGroup;
						Rectangle formRectangle = uimdiTabGroup.FormRectangle;
						formRectangle.X -= this.PanelManager.TabbedMdiSettings.WindowPadding.Left;
						formRectangle.Y -= this.PanelManager.TabbedMdiSettings.WindowPadding.Top;
						formRectangle.Width += this.PanelManager.TabbedMdiSettings.WindowPadding.Left + this.PanelManager.TabbedMdiSettings.WindowPadding.Right;
						formRectangle.Height += this.PanelManager.TabbedMdiSettings.WindowPadding.Top + this.PanelManager.TabbedMdiSettings.WindowPadding.Bottom;
						formRectangle.Location = this.a.a().PointToScreen(formRectangle.Location);
						this.d(formRectangle);
						break;
					}
					if (uimdiTabGroup.l())
					{
						pt3 = uimdiTabGroup.m().PointToClient(position);
						Rectangle clientRectangle = uimdiTabGroup.a.ClientRectangle;
						if (this.PanelManager.TabbedMdiSettings.GroupOrientation == MdiGroupOrientation.Horizontal)
						{
							clientRectangle.Y -= 12;
							clientRectangle.Height += 12;
						}
						else
						{
							clientRectangle.X -= 12;
							clientRectangle.Width += 12;
						}
						if (clientRectangle.Contains(pt3))
						{
							this.b = uimdiTabGroup.GroupIndex + 1;
							if (this.TabCount == 1 && (this.b == this.GroupIndex || this.b == this.GroupIndex + 1))
							{
								this.b = -1;
							}
							if (this.b != -1)
							{
								Rectangle a_ = uimdiTabGroup.c();
								if (this.PanelManager.TabbedMdiSettings.GroupOrientation == MdiGroupOrientation.Horizontal)
								{
									a_.Y += a_.Height / 2;
								}
								else
								{
									a_.X += a_.Width / 2;
								}
								a_.Location = this.a.a().PointToScreen(a_.Location);
								this.d(a_);
								break;
							}
						}
					}
				}
				if (this.a == null && this.b == -1)
				{
					Rectangle empty = Rectangle.Empty;
					Rectangle clientRectangle2 = this.a.a().ClientRectangle;
					if (clientRectangle2.X + 12 >= pt2.X)
					{
						if (this.a(MdiGroupOrientation.Vertical))
						{
							this.a = MdiGroupOrientation.Vertical;
							this.b = 0;
							empty = new Rectangle(clientRectangle2.X, clientRectangle2.Y, clientRectangle2.Width / (this.a.a().Count + 1), clientRectangle2.Height);
						}
					}
					else if (clientRectangle2.Right - 12 <= pt2.X)
					{
						if (this.a(MdiGroupOrientation.Vertical))
						{
							this.a = MdiGroupOrientation.Vertical;
							this.b = this.a.a().Count;
							empty = new Rectangle(clientRectangle2.Right - clientRectangle2.Width / (this.a.a().Count + 1), clientRectangle2.Y, clientRectangle2.Width / (this.a.a().Count + 1), clientRectangle2.Height);
						}
					}
					else if (clientRectangle2.Bottom - 12 <= pt2.Y && this.a(MdiGroupOrientation.Horizontal))
					{
						this.a = MdiGroupOrientation.Horizontal;
						this.b = this.a.a().Count;
						empty = new Rectangle(clientRectangle2.X, clientRectangle2.Bottom - clientRectangle2.Height / (this.a.a().Count + 1), clientRectangle2.Width, clientRectangle2.Height / (this.a.a().Count + 1));
					}
					if (!empty.IsEmpty)
					{
						empty.Location = this.a.a().PointToScreen(empty.Location);
					}
					this.d(empty);
					return;
				}
			}
			else
			{
				Cursor.Current = Cursors.Default;
				this.d(Rectangle.Empty);
			}
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0006038C File Offset: 0x0005E58C
		internal GraphicsPath b(Rectangle A_1)
		{
			int num = 3;
			GraphicsPath graphicsPath = new GraphicsPath();
			float value = (float)A_1.Height / 4f;
			int num2 = Convert.ToInt32(value);
			A_1.Offset(0, 3);
			A_1.Width += 2;
			A_1.Height -= 2;
			graphicsPath.AddLine(A_1.X - 2, A_1.Bottom, A_1.X + 2, A_1.Bottom - 2);
			graphicsPath.AddLine(A_1.X + 2, A_1.Bottom - 2, A_1.X + A_1.Height - 3, A_1.Top + 3);
			graphicsPath.AddLine(A_1.X + A_1.Height - 3, A_1.Top + 3, A_1.X + A_1.Height + 2, A_1.Top);
			graphicsPath.AddLine(A_1.X + A_1.Height + num2, A_1.Top, A_1.Right - num, A_1.Top);
			graphicsPath.AddArc(A_1.Right - num * 2, A_1.Y, num * 2, num * 2, 270f, 90f);
			graphicsPath.AddLine(A_1.Right, A_1.Y + num, A_1.Right, A_1.Bottom);
			return graphicsPath;
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x000604EC File Offset: 0x0005E6EC
		private void c(Rectangle A_1)
		{
			Rectangle bounds = A_1;
			GraphicsPath graphicsPath;
			if (this.a != null)
			{
				bounds.Y -= this.a.a;
				bounds.Height += this.a.a;
				graphicsPath = new GraphicsPath();
				Rectangle a_ = this.a.a.a(this.a.a.b(), false);
				if (this.PanelManager.u())
				{
					graphicsPath.AddPath(this.b(a_), true);
				}
				else
				{
					graphicsPath.AddRectangle(new Rectangle(a_.X, 0, a_.Width, this.a.a));
				}
				graphicsPath.AddRectangle(new Rectangle(new Point(0, this.a.a), A_1.Size));
				graphicsPath.CloseAllFigures();
			}
			else
			{
				graphicsPath = new GraphicsPath();
				graphicsPath.AddRectangle(new Rectangle(Point.Empty, A_1.Size));
				graphicsPath.CloseAllFigures();
			}
			if (this.a == null)
			{
				this.a = new JNSBZ(this.PanelManager, DropTargetType.Preview);
			}
			this.a.a(graphicsPath);
			this.a.Bounds = bounds;
			this.a = false;
			this.a.c();
			this.a = true;
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0006063D File Offset: 0x0005E83D
		private void q()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x00060659 File Offset: 0x0005E859
		private Rectangle r()
		{
			return this.c;
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x00060664 File Offset: 0x0005E864
		private void d(Rectangle A_1)
		{
			if (this.c != A_1)
			{
				if (!this.c.IsEmpty)
				{
					if (this.PanelManager.TabbedMdiSettings.DockingStyleMode == DockingStyleMode.VS2005)
					{
						this.q();
					}
					else
					{
						JNSBD.a(new Rectangle[]
						{
							this.c
						});
					}
				}
				this.c = A_1;
				if (!this.c.IsEmpty)
				{
					if (this.PanelManager.TabbedMdiSettings.DockingStyleMode == DockingStyleMode.VS2005)
					{
						this.c(this.c);
						return;
					}
					JNSBD.a(new Rectangle[]
					{
						this.c
					});
				}
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x0006071C File Offset: 0x0005E91C
		internal void a(JNSU A_1, JNSU A_2)
		{
			this.a.a(A_1, A_2);
			this.a.Clear();
			foreach (object obj in ((IEnumerable)this.a))
			{
				JNSU jnsu = (JNSU)obj;
				if (jnsu.a() == TabButtonType.ChildForm)
				{
					this.a.Add(jnsu.a());
				}
			}
			base.Invalidate();
			base.Update();
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x000607AC File Offset: 0x0005E9AC
		internal void b(UIMdiChildTab A_1)
		{
			if (this.a.Contains(A_1))
			{
				this.a.Remove(A_1);
			}
			this.a.Add(A_1);
			this.a(false);
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x000607DC File Offset: 0x0005E9DC
		// (set) Token: 0x06000FE1 RID: 4065 RVA: 0x000607E4 File Offset: 0x0005E9E4
		public string Key
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x000607ED File Offset: 0x0005E9ED
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x000607F0 File Offset: 0x0005E9F0
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x000607F3 File Offset: 0x0005E9F3
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒽᓊᓋ");
			}
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x00060800 File Offset: 0x0005EA00
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			if (this.a != null)
			{
				this.a.a = true;
			}
			this.b = true;
			UIMdiChildTab uimdiChildTab = null;
			this.a = (float)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓒᓣᓎ"), typeof(float), -1f);
			int num = 0;
			for (PropertyValue propertyValue = reader[global::a.a("ᒽᓊᓋ") + num]; propertyValue != null; propertyValue = reader[global::a.a("ᒽᓊᓋ") + num])
			{
				UIMdiChildTab uimdiChildTab2 = new UIMdiChildTab(this, null);
				propertyValue.DeserializeObject(uimdiChildTab2);
				if (this.PanelManager.f(uimdiChildTab2))
				{
					this.a.Add(uimdiChildTab2);
					if (uimdiChildTab2.a)
					{
						uimdiChildTab = uimdiChildTab2;
					}
				}
				else
				{
					uimdiChildTab2.b();
				}
				num++;
			}
			this.a(true);
			if (uimdiChildTab == null)
			{
				if (this.a.Count > 0)
				{
					this.a(((UIMdiChildTab)this.a[0]).Form);
				}
			}
			else
			{
				this.a(uimdiChildTab.Form);
			}
			this.b = false;
			this.e = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒼᓎᓕᓎᓌᓝᓎᓍ"), typeof(bool), false);
			if (this.a != null)
			{
				this.a.a = false;
			}
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x00060960 File Offset: 0x0005EB60
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			info.AddValue(global::a.a("ᒼᓒᓣᓎ"), this.a);
			if (this.a.a() == this)
			{
				info.AddValue(global::a.a("ᒲᓜᒼᓎᓕᓎᓌᓝᓎᓍ"), true);
			}
			int num = 0;
			foreach (object obj in this.a)
			{
				UIMdiChildTab value = (UIMdiChildTab)obj;
				info.AddValue(global::a.a("ᒽᓊᓋ") + num, value);
				num++;
			}
		}

		// Token: 0x0400059E RID: 1438
		private string a;

		// Token: 0x0400059F RID: 1439
		internal float a;

		// Token: 0x040005A0 RID: 1440
		private Rectangle a;

		// Token: 0x040005A1 RID: 1441
		internal ArrayList a;

		// Token: 0x040005A2 RID: 1442
		private Rectangle b;

		// Token: 0x040005A3 RID: 1443
		private JNSBA a;

		// Token: 0x040005A4 RID: 1444
		private JNSCR a;

		// Token: 0x040005A5 RID: 1445
		private int a;

		// Token: 0x040005A6 RID: 1446
		private JNSBZ a;

		// Token: 0x040005A7 RID: 1447
		private bool a;

		// Token: 0x040005A8 RID: 1448
		private Form a;

		// Token: 0x040005A9 RID: 1449
		internal bool b;

		// Token: 0x040005AA RID: 1450
		private JNSCC a;

		// Token: 0x040005AB RID: 1451
		private ToolTip a;

		// Token: 0x040005AC RID: 1452
		private Timer a;

		// Token: 0x040005AD RID: 1453
		private JNSU a;

		// Token: 0x040005AE RID: 1454
		private Timer b;

		// Token: 0x040005AF RID: 1455
		private UISplitterMdi a;

		// Token: 0x040005B0 RID: 1456
		private bool c;

		// Token: 0x040005B1 RID: 1457
		private Rectangle c;

		// Token: 0x040005B2 RID: 1458
		private JNSDJ a;

		// Token: 0x040005B3 RID: 1459
		private bool d;

		// Token: 0x040005B4 RID: 1460
		private UIMdiTabGroup a;

		// Token: 0x040005B5 RID: 1461
		private MdiGroupOrientation a;

		// Token: 0x040005B6 RID: 1462
		private int b;

		// Token: 0x040005B7 RID: 1463
		private Cursor a;

		// Token: 0x040005B8 RID: 1464
		private Cursor b;

		// Token: 0x040005B9 RID: 1465
		internal bool e;
	}
}
