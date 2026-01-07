using System;
using System.Drawing;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock.Internal;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x020000EC RID: 236
	internal class JNSAZ : JNSK
	{
		// Token: 0x06001976 RID: 6518 RVA: 0x000A2F2D File Offset: 0x000A112D
		internal JNSAZ(UIPanelGroup panelGroup) : base(panelGroup)
		{
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x000A2F38 File Offset: 0x000A1138
		internal override void RefreshGroupLayout()
		{
			if (base.a().Count > 0 && (base.a() == null || base.a().Closed))
			{
				base.a((UIPanelBase)base.a()[0]);
			}
			if (base.a() != null)
			{
				base.a().BringToFront();
				Rectangle displayRectangle = this.DisplayRectangle;
				foreach (object obj in base.a())
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					uipanelBase.Bounds = displayRectangle;
				}
				return;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001978 RID: 6520 RVA: 0x000A2FE8 File Offset: 0x000A11E8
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
				return new Size(num, num2);
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001979 RID: 6521 RVA: 0x000A3078 File Offset: 0x000A1278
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
				return new Size(num, num2);
			}
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x000A3110 File Offset: 0x000A1310
		internal override void OnSelectedPanelChanged(bool activate)
		{
			if (base.a() != null)
			{
				base.a().X();
				base.a().BringToFront();
			}
			this.a.Invalidate();
			base.OnSelectedPanelChanged(activate);
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x000A3142 File Offset: 0x000A1342
		internal override bool ShouldDragGroup()
		{
			return true;
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x000A3145 File Offset: 0x000A1345
		internal override bool ProcessCloseButtonClick(UIPanelBase panel)
		{
			this.a.Closed = true;
			return true;
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x000A3154 File Offset: 0x000A1354
		internal override bool ProcessCaptionButtonDown(UIPanelBase panel, Rectangle buttonBounds)
		{
			this.a = true;
			panel.Invalidate();
			panel.Update();
			this.a(buttonBounds);
			this.a = false;
			panel.Invalidate();
			panel.Update();
			return true;
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x000A3184 File Offset: 0x000A1384
		internal override void ProcessChildDropInfo(PanelDropInfo dropInfo)
		{
			if (dropInfo.a)
			{
				if (dropInfo.a == PanelGroupStyle.VerticalTiles)
				{
					dropInfo.a.Height = this.DisplayRectangle.Height;
				}
				else if (dropInfo.a == PanelGroupStyle.HorizontalTiles)
				{
					dropInfo.a.Width = dropInfo.a.Bounds.Width;
				}
				if (dropInfo.a != PanelGroupStyle.HorizontalTiles && dropInfo.a != PanelGroupStyle.VerticalTiles)
				{
					dropInfo.a = false;
					dropInfo.a = base.a().Count;
					dropInfo.a.Height = this.a.DisplayRectangle.Height;
					dropInfo.b = new Rectangle(dropInfo.a.X, dropInfo.a.Top + dropInfo.a.Z(), dropInfo.a.Width, 0);
				}
				dropInfo.a = this.a;
			}
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x000A3272 File Offset: 0x000A1472
		internal override bool ProcessCaptionDoubleClick(UIPanelBase panel)
		{
			if (this.a.I())
			{
				this.a.DockPanel();
			}
			else
			{
				this.a.UndockPanel();
			}
			return true;
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x000A329C File Offset: 0x000A149C
		private new void a(Rectangle A_1)
		{
			UICommandManager uicommandManager = new UICommandManager();
			UIContextMenu uicontextMenu = new UIContextMenu();
			uicommandManager.ContextMenus.Add(uicontextMenu);
			uicommandManager.SmallImageSize = this.a.PanelManager.Q();
			uicontextMenu.a(this.a.b());
			if (this.a.PanelManager.UseThemes)
			{
				uicontextMenu.UseThemes = InheritableBoolean.True;
			}
			else
			{
				uicontextMenu.UseThemes = InheritableBoolean.False;
			}
			if (this.a.PanelManager.VisualStyle == PanelVisualStyle.Standard)
			{
				uicontextMenu.VisualStyle = VisualStyle.OfficeXP;
			}
			else if (this.a.PanelManager.VisualStyle == PanelVisualStyle.VS2005)
			{
				uicontextMenu.VisualStyle = VisualStyle.VS2005;
			}
			else
			{
				uicontextMenu.VisualStyle = VisualStyle.Office2003;
			}
			uicontextMenu.CommandClick += this.a;
			int num = 0;
			foreach (object obj in base.a())
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				UICommand uicommand = new UICommand(global::a.a("ᒹᓊᓗᓎᓕ") + num);
				num++;
				uicommand.Text = uipanelBase.Text;
				uicommand.Tag = uipanelBase;
				JNSH jnsh = uipanelBase.@as();
				if (jnsh.a != null)
				{
					uicommand.Icon = uipanelBase.Icon;
				}
				else if (jnsh.a != null)
				{
					uicommand.Image = uipanelBase.Image;
				}
				else
				{
					uicommandManager.ImageList = jnsh.a;
					uicommand.ImageIndex = jnsh.a;
					uicommand.ImageKey = jnsh.a;
				}
				if (uipanelBase == base.a())
				{
					uicommand.Checked = InheritableBoolean.True;
				}
				uicommand.IsEnabled = uipanelBase.Enabled;
				uicontextMenu.Commands.Add(uicommand);
			}
			uicontextMenu.f = true;
			uicontextMenu.Show(base.a(), new Point(A_1.Right, A_1.Bottom + 1));
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x000A3498 File Offset: 0x000A1698
		internal override bool PaintChildCaptionBar(Graphics g, JNSDN captionBar)
		{
			if (this.a)
			{
				captionBar.a(g, this.a, 0, 0);
				return true;
			}
			return false;
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x000A34B4 File Offset: 0x000A16B4
		private new void a(object A_1, CommandEventArgs A_2)
		{
			UIPanelBase a_ = (UIPanelBase)A_2.Command.Tag;
			base.a(a_);
			((UIContextMenu)A_1).Dispose();
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x000A34E4 File Offset: 0x000A16E4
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

		// Token: 0x06001984 RID: 6532 RVA: 0x000A3571 File Offset: 0x000A1771
		internal override bool TreatChildPanelTextAsButton()
		{
			return true;
		}

		// Token: 0x04000A7A RID: 2682
		private new bool a;
	}
}
