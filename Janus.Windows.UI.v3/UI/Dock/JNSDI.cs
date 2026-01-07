using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.UI.Dock.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x020000EB RID: 235
	internal class JNSDI : JNSK
	{
		// Token: 0x06001963 RID: 6499 RVA: 0x000A225E File Offset: 0x000A045E
		internal JNSDI(UIPanelGroup panelGroup) : base(panelGroup)
		{
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x000A2268 File Offset: 0x000A0468
		internal override void RefreshGroupLayout()
		{
			if (base.a().Count > 0 && (base.a() == null || base.a().Closed || base.a().ParentGroup != this.a))
			{
				base.a((UIPanelBase)base.a()[0]);
			}
			if (base.a() != null)
			{
				base.a().BringToFront();
			}
			if (this.DisplayRectangle.IsEmpty)
			{
				return;
			}
			int num = 0;
			if (base.a().Count > 1 && this.a.an() == null)
			{
				this.a = new JNSAM();
				for (int i = 0; i < base.a().Count; i++)
				{
					JNSAN jnsan = new JNSAN((UIPanelBase)base.a()[i]);
					if (jnsan.a() == this.a)
					{
						jnsan.a = true;
					}
					if (jnsan.a() == this.a.SelectedPanel)
					{
						jnsan.b = true;
					}
					switch (this.a.i())
					{
					case TabDisplayMode.ImageAndTextOnSelected:
						jnsan.a(true);
						if (jnsan.a() != this.a.SelectedPanel)
						{
							jnsan.b(false);
						}
						break;
					case TabDisplayMode.Image:
						jnsan.a(true);
						jnsan.b(false);
						break;
					case TabDisplayMode.Text:
						jnsan.a(false);
						jnsan.b(true);
						break;
					}
					this.a.a(jnsan);
				}
				Graphics graphics = this.a.CreateGraphics();
				Size a_ = this.a.a(graphics, this.a.Font, 1);
				graphics.Dispose();
				num = a_.Height + 1;
				Rectangle displayRectangle = this.DisplayRectangle;
				if (this.a.h() == TabAlignment.Bottom)
				{
					displayRectangle.Y = displayRectangle.Bottom - num;
				}
				displayRectangle.Height = num;
				this.a.a(displayRectangle);
				this.a.a(a_, displayRectangle.Size);
			}
			else
			{
				this.a = null;
			}
			Rectangle displayRectangle2 = this.DisplayRectangle;
			displayRectangle2.Height -= num;
			if (this.a.h() == TabAlignment.Top)
			{
				displayRectangle2.Y += num;
			}
			foreach (object obj in base.a())
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				uipanelBase.Bounds = displayRectangle2;
			}
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x000A2500 File Offset: 0x000A0700
		internal override BorderEdges GetChildPanelEdges(UIPanelBase panel)
		{
			if (panel.AutoHide)
			{
				return base.GetChildPanelEdges(panel);
			}
			if (this.a.am())
			{
				return BorderEdges.None;
			}
			if (this.a == null)
			{
				return base.GetChildPanelEdges(panel);
			}
			if (this.a.h() == TabAlignment.Top)
			{
				return BorderEdges.Left | BorderEdges.Right | BorderEdges.Bottom;
			}
			return BorderEdges.Left | BorderEdges.Top | BorderEdges.Right;
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x000A2550 File Offset: 0x000A0750
		internal new JNSAN a(int A_1, int A_2)
		{
			if (this.a != null)
			{
				foreach (object obj in ((IEnumerable)this.a))
				{
					JNSAN jnsan = (JNSAN)obj;
					Rectangle rectangle = jnsan.a();
					rectangle.Offset(this.a.a().Location);
					if (rectangle.Contains(A_1, A_2))
					{
						return jnsan;
					}
				}
			}
			return null;
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001967 RID: 6503 RVA: 0x000A25E4 File Offset: 0x000A07E4
		internal override Size MinimumSize
		{
			get
			{
				int num = -1;
				int num2 = -1;
				foreach (object obj in base.a())
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					Size minimumSize = uipanelBase.GetMinimumSize();
					if (num2 < minimumSize.Height)
					{
						num2 = minimumSize.Height;
					}
					if (num < minimumSize.Width)
					{
						num = minimumSize.Width;
					}
				}
				if (this.a != null)
				{
					num2 += this.a.a().Height;
				}
				return new Size(num, num2);
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x000A2694 File Offset: 0x000A0894
		internal override Size MaximumSize
		{
			get
			{
				int num = 0;
				int num2 = 0;
				foreach (object obj in base.a())
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					Size maximumSize = uipanelBase.GetMaximumSize();
					if (num2 > maximumSize.Height || num2 == 0)
					{
						num2 = maximumSize.Height;
					}
					if (num > maximumSize.Width || num == 0)
					{
						num = maximumSize.Width;
					}
				}
				if (num2 > 0 && this.a != null)
				{
					num2 += this.a.a().Height;
				}
				return new Size(num, num2);
			}
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x000A274C File Offset: 0x000A094C
		internal override PanelDropInfo GetDropInfo(UIPanelBase panel, Point screenPoint)
		{
			if (this.a == null)
			{
				return null;
			}
			Point pt = this.a.PointToClient(screenPoint);
			if (this.a.a().Contains(pt))
			{
				PanelDropInfo panelDropInfo = new PanelDropInfo();
				panelDropInfo.a = PanelGroupStyle.Tab;
				panelDropInfo.a = false;
				panelDropInfo.a = this.a;
				panelDropInfo.a = base.a().Bounds;
				panelDropInfo.a.Location = this.a.PointToScreen(panelDropInfo.a.Location);
				panelDropInfo.b = Rectangle.Empty;
				if (pt.X <= this.a.b())
				{
					panelDropInfo.a = 0;
					panelDropInfo.b = this.a.a(0).a();
				}
				else
				{
					JNSAN jnsan = this.a(pt.X, pt.Y);
					if (jnsan != null)
					{
						panelDropInfo.a = jnsan.a().A();
						if (panel.ParentGroup == this.a && panel.A() < panelDropInfo.a)
						{
							panelDropInfo.a++;
						}
						panelDropInfo.b = jnsan.a();
					}
					else
					{
						panelDropInfo.a = this.a.Panels.Count;
						Rectangle b = this.a.a(this.a.a() - 1).a();
						if (panel.ParentGroup != this.a)
						{
							b.X = b.Right;
						}
						panelDropInfo.b = b;
					}
				}
				panelDropInfo.b.Offset(this.a.a().Location);
				panelDropInfo.b.Location = this.a.PointToScreen(panelDropInfo.b.Location);
				if (panelDropInfo.b.Width > panelDropInfo.a.Width)
				{
					panelDropInfo.b.Width = panelDropInfo.a.Width;
				}
				if (panelDropInfo.b.Right > panelDropInfo.a.Right)
				{
					panelDropInfo.b.X = panelDropInfo.a.Right - panelDropInfo.b.Width;
				}
				return panelDropInfo;
			}
			return null;
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x000A2984 File Offset: 0x000A0B84
		internal override Rectangle GetNewTabBounds()
		{
			if (this.a != null)
			{
				Rectangle result = this.a.a(this.a.a() - 1).a();
				result.X = result.Right;
				if (result.Right > this.a.a().Right)
				{
					result.Width /= 2;
					result.X = this.a.a().Right - result.Width;
				}
				result.Offset(this.a.a().Location);
				if (this.a != null)
				{
					result.Location = this.a.PointToScreen(result.Location);
				}
				return result;
			}
			return Rectangle.Empty;
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x000A2A58 File Offset: 0x000A0C58
		internal override bool ProcessMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				JNSAN jnsan = this.a(e.X, e.Y);
				if (jnsan != null && jnsan.a() != null && jnsan.a().Enabled)
				{
					base.a(jnsan.a());
					base.a().Activate();
					if (!this.a.StaticGroup)
					{
						this.a = jnsan;
						this.a = this.a.a();
						this.a.Offset(this.a.a().Location);
					}
				}
			}
			return true;
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x000A2AFC File Offset: 0x000A0CFC
		internal override bool ProcessMouseMove(MouseEventArgs e)
		{
			if (this.a != null)
			{
				if (!this.a.Contains(e.X, e.Y))
				{
					UIPanelBase uipanelBase = this.a.a();
					this.a = null;
					if (uipanelBase.T())
					{
						this.a.PanelManager.a(uipanelBase, e.X, 10);
					}
				}
			}
			else if (e.Button == MouseButtons.None)
			{
				JNSAN jnsan = this.a(e.X, e.Y);
				if (jnsan == null)
				{
					if (this.a != null)
					{
						this.a = null;
						this.a.X();
					}
				}
				else if (this.a != jnsan.a())
				{
					this.a = jnsan.a();
					this.a.X();
				}
			}
			return true;
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x000A2BC3 File Offset: 0x000A0DC3
		internal override bool ProcessMouseUp(MouseEventArgs e)
		{
			this.a = null;
			return true;
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x000A2BD0 File Offset: 0x000A0DD0
		internal override void ProcessPaint(PaintEventArgs e)
		{
			if (this.a != null)
			{
				JNSAH jnsah = this.a.PanelManager.j();
				if (this.a.h() == TabAlignment.Top)
				{
					jnsah.DrawTabStrip(e.Graphics, this.a, this.a.a(), this.a.PanelManager.l(), this.a.SelectedPanel.al(), PanelDockStyle.Top);
				}
				else
				{
					jnsah.DrawTabStrip(e.Graphics, this.a, this.a.a(), this.a.PanelManager.l(), this.a.SelectedPanel.al(), PanelDockStyle.Bottom);
				}
				JNSAN jnsan = null;
				foreach (object obj in ((IEnumerable)this.a))
				{
					JNSAN jnsan2 = (JNSAN)obj;
					if (base.a() == jnsan2.a())
					{
						jnsan = jnsan2;
					}
					else
					{
						this.a(e.Graphics, jnsah, jnsan2);
					}
				}
				if (jnsan != null)
				{
					this.a(e.Graphics, jnsah, jnsan);
				}
			}
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x000A2D00 File Offset: 0x000A0F00
		private new void a(Graphics A_1, JNSAH A_2, JNSAN A_3)
		{
			Rectangle bounds = A_3.a();
			bounds.Offset(this.a.a().Location);
			ButtonState buttonState = ButtonState.Normal;
			if (base.a() == A_3.a())
			{
				if (A_3.a)
				{
					buttonState = ButtonState.Pressed;
				}
				else
				{
					buttonState = ButtonState.Selected;
				}
			}
			else if (A_3.a)
			{
				buttonState = ButtonState.Hot;
			}
			if (!A_3.a().Enabled)
			{
				buttonState = ButtonState.Disabled;
			}
			UIFormatStyle formatStyle = A_3.a().a(buttonState);
			A_2.DrawTabHorizontal(A_1, A_3.a(), this.a.h(), formatStyle, buttonState, bounds);
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x000A2D8F File Offset: 0x000A0F8F
		internal override void OnSelectedPanelChanged(bool activate)
		{
			if (base.a() != null)
			{
				base.a().BringToFront();
			}
			this.a.Invalidate();
			this.RefreshGroupLayout();
			base.OnSelectedPanelChanged(activate);
		}

		// Token: 0x06001971 RID: 6513 RVA: 0x000A2DBC File Offset: 0x000A0FBC
		internal override bool ShouldDragGroup()
		{
			return true;
		}

		// Token: 0x06001972 RID: 6514 RVA: 0x000A2DBF File Offset: 0x000A0FBF
		internal override void ProcessChildDropInfo(PanelDropInfo dropInfo)
		{
			if (dropInfo.a)
			{
				if (dropInfo.a != PanelGroupStyle.VerticalTiles && dropInfo.a != PanelGroupStyle.HorizontalTiles)
				{
					dropInfo.a = false;
					dropInfo.a = base.a().Count;
				}
				dropInfo.a = this.a;
			}
		}

		// Token: 0x06001973 RID: 6515 RVA: 0x000A2E00 File Offset: 0x000A1000
		internal override bool ProcessDoubleClick()
		{
			if (!this.a.StaticGroup)
			{
				Point point = this.a.PointToClient(Cursor.Position);
				JNSAN jnsan = this.a(point.X, point.Y);
				if (jnsan != null && jnsan.a() != null && jnsan.a().n() == CaptionDoubleClickAction.ToggleDockState)
				{
					if (jnsan.a().I())
					{
						jnsan.a().DockPanel();
					}
					else
					{
						jnsan.a().UndockPanel();
					}
				}
			}
			return false;
		}

		// Token: 0x06001974 RID: 6516 RVA: 0x000A2E7F File Offset: 0x000A107F
		internal override bool ProcessCloseButtonClick(UIPanelBase panel)
		{
			if (this.a.I())
			{
				this.a.Closed = true;
				return true;
			}
			return false;
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x000A2EA0 File Offset: 0x000A10A0
		internal override bool ProcessAutoHideButtonClick(UIPanelBase panel)
		{
			if (this.a.AutoHide == panel.AutoHide)
			{
				this.a.AutoHide = !this.a.AutoHide;
			}
			else
			{
				panel.AutoHide = !panel.AutoHide;
			}
			if (this.a.PanelManager != null)
			{
				this.a.PanelManager.U();
			}
			this.a.SelectedPanel = panel;
			this.a.X();
			if (!panel.AutoHide)
			{
				panel.Activate();
			}
			return true;
		}

		// Token: 0x04000A76 RID: 2678
		private new JNSAM a;

		// Token: 0x04000A77 RID: 2679
		private new JNSAN a;

		// Token: 0x04000A78 RID: 2680
		private new Rectangle a;

		// Token: 0x04000A79 RID: 2681
		private new UIPanelBase a;
	}
}
