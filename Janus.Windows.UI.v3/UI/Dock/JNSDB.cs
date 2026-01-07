using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock.Internal;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x020000ED RID: 237
	internal class JNSDB : JNSK, IPanelButtonOwner
	{
		// Token: 0x06001985 RID: 6533 RVA: 0x000A3574 File Offset: 0x000A1774
		internal JNSDB(UIPanelGroup panelGroup) : base(panelGroup)
		{
			this.a = new ArrayList();
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x000A3588 File Offset: 0x000A1788
		internal override void RefreshGroupLayout()
		{
			if (base.a().Count > 0)
			{
				if (base.a() == null || base.a().Closed || base.a().ParentGroup != this.a)
				{
					base.a((UIPanelBase)base.a()[0]);
				}
			}
			else if (base.a() != null && this.a.ContainsPanel(base.a()))
			{
				base.a().Visible = true;
			}
			else if (base.a() == null && this.a.Panels.Count > 0)
			{
				base.a(this.a.Panels[0]);
			}
			if (base.a() != null)
			{
				base.a().BringToFront();
				if (this.a.an() == null)
				{
					this.a();
					using (IEnumerator enumerator = ((IEnumerable)this.a.Panels).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							UIPanelBase uipanelBase = (UIPanelBase)obj;
							uipanelBase.Bounds = this.a;
							if (uipanelBase.Closed && uipanelBase != base.a())
							{
								uipanelBase.Visible = false;
							}
						}
						return;
					}
				}
				foreach (object obj2 in ((IEnumerable)this.a.Panels))
				{
					UIPanelBase uipanelBase2 = (UIPanelBase)obj2;
					uipanelBase2.Bounds = this.DisplayRectangle;
				}
				return;
			}
			if (this.a != null)
			{
				this.a = new ArrayList();
			}
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x000A3744 File Offset: 0x000A1944
		void IPanelButtonOwner.Invalidate(object panelButton)
		{
			JNSM jnsm = panelButton as JNSM;
			if (jnsm == null)
			{
				return;
			}
			if (!this.a && this.a != null)
			{
				this.a.Invalidate(jnsm.a());
			}
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x000A377D File Offset: 0x000A197D
		private new JNSM a()
		{
			return this.a;
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x000A3785 File Offset: 0x000A1985
		private new void a(JNSM A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.c(false);
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.c(true);
				}
			}
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x000A37BF File Offset: 0x000A19BF
		private new JNSM b()
		{
			return this.b;
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x000A37C8 File Offset: 0x000A19C8
		private void b(JNSM A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.a(false);
				}
				this.b = A_1;
				string a_ = global::a.a("");
				if (this.b != null)
				{
					this.b.a(true);
					if (this.b.b() == global::a.a("ᒼᓎᓖᓒ"))
					{
						a_ = this.b.a().Text;
					}
				}
				this.a.b(a_);
			}
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x000A3851 File Offset: 0x000A1A51
		private new JNSM c()
		{
			return this.c;
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x000A3859 File Offset: 0x000A1A59
		private void c(JNSM A_1)
		{
			if (this.c != A_1)
			{
				if (this.c != null)
				{
					this.c.b(false);
				}
				this.c = A_1;
				if (this.c != null)
				{
					this.c.b(true);
				}
			}
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x000A3894 File Offset: 0x000A1A94
		private new JNSM a(UIPanelBase A_1)
		{
			foreach (object obj in this.a)
			{
				JNSM jnsm = (JNSM)obj;
				if (jnsm.a() == A_1 && jnsm.b().Length == 0)
				{
					return jnsm;
				}
			}
			return null;
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x0600198F RID: 6543 RVA: 0x000A3904 File Offset: 0x000A1B04
		internal override bool HasBorderPanel
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x000A3907 File Offset: 0x000A1B07
		private new int a()
		{
			if (this.a.VisibleOutlookButtons == -1 || this.a.VisibleOutlookButtons > base.a().Count)
			{
				return base.a().Count;
			}
			return this.a.VisibleOutlookButtons;
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x000A3946 File Offset: 0x000A1B46
		private new void a(int A_1)
		{
			if (A_1 >= base.a().Count)
			{
				A_1 = -1;
			}
			if (this.a.VisibleOutlookButtons != A_1)
			{
				this.a.VisibleOutlookButtons = A_1;
			}
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x000A3974 File Offset: 0x000A1B74
		private new void a()
		{
			this.a.Clear();
			Rectangle displayRectangle = this.DisplayRectangle;
			if (this.a.am())
			{
				displayRectangle.Inflate(1, 1);
			}
			this.a = true;
			int num = 0;
			num = base.a().GetMinimumSize().Height;
			int num2 = displayRectangle.Height - num;
			int num3 = 0;
			JNSM jnsm = null;
			this.b = this.b();
			this.a = 6;
			if (this.a != null && this.a.PanelManager != null && this.a.PanelManager.VisualStyle == PanelVisualStyle.Office2007)
			{
				this.a = 8;
			}
			if (this.a.AllowOutlookButtonsResize)
			{
				this.d = new JNSM(this, null);
				this.d.b(global::a.a("ᒻᓎᓜᓒᓣᓎ"));
				this.d.a(new Rectangle(displayRectangle.X, 0, displayRectangle.Width, this.a));
				this.a.Add(this.d);
				num3 += this.a;
				jnsm = new JNSM(this, null);
				jnsm.a(new Rectangle(displayRectangle.X, 0, displayRectangle.Width, this.b - 1));
				jnsm.b(global::a.a("ᒶᓘᓛᓎᒲᓝᓎᓖᓜ"));
				jnsm.e = false;
				num3 += this.b;
			}
			else
			{
				this.d = null;
			}
			int num4 = this.a();
			for (int i = 0; i < num4; i++)
			{
				num3 += this.b;
				if (num3 > num2)
				{
					num3 -= this.b;
					num4 = i;
					break;
				}
				UIPanelBase uipanelBase = (UIPanelBase)base.a()[i];
				JNSM jnsm2 = new JNSM(this, uipanelBase);
				jnsm2.a(new Rectangle(displayRectangle.X, 0, displayRectangle.Width, this.b));
				jnsm2.e = true;
				jnsm2.a(uipanelBase.ar());
				jnsm2.a(uipanelBase.Text);
				jnsm2.b(base.a() == uipanelBase);
				this.a.Add(jnsm2);
			}
			if (jnsm != null)
			{
				this.a.Add(jnsm);
			}
			num = displayRectangle.Height - num3;
			if (num < base.a().GetMinimumSize().Height)
			{
				num = base.a().GetMinimumSize().Height;
			}
			int num5 = displayRectangle.Y + num;
			foreach (object obj in this.a)
			{
				JNSM jnsm3 = (JNSM)obj;
				Rectangle a_ = jnsm3.a();
				a_.Y = num5;
				num5 += a_.Height;
				a_.Height++;
				jnsm3.a(a_);
			}
			int num6 = displayRectangle.Right - 1;
			if (this.a.ShowOutlookNavigatorConfigureMenu && this.a.Count > 0)
			{
				JNSM jnsm4 = (JNSM)this.a[this.a.Count - 1];
				JNSM jnsm5 = new JNSM(this, null);
				jnsm5.a(new Rectangle(jnsm4.a().Right - 19, jnsm4.a().Top + 1, 18, jnsm4.a().Height - 2));
				jnsm5.b(global::a.a("ᒬᓑᓎᓟᓛᓘᓗ"));
				this.a.Add(jnsm5);
				num6 = jnsm5.a().X;
			}
			if (jnsm != null)
			{
				int num7 = 22;
				int num8 = (num6 - displayRectangle.X) / num7;
				this.c = num4 + num8;
				if (this.c > base.a().Count)
				{
					this.c = base.a().Count;
				}
				this.c--;
				for (int j = this.c; j >= num4; j--)
				{
					num6 -= num7 - 1;
					UIPanelBase uipanelBase2 = (UIPanelBase)base.a()[j];
					JNSM jnsm6 = new JNSM(this, uipanelBase2);
					jnsm6.a(new Rectangle(num6, jnsm.a().Top + 1, num7, this.b - 2));
					jnsm6.b(global::a.a("ᒼᓎᓖᓒ"));
					jnsm6.a(uipanelBase2.@as());
					jnsm6.b(base.a() == uipanelBase2);
					this.a.Add(jnsm6);
				}
			}
			if (!this.a.StaticGroup)
			{
				for (int k = this.a.Count - 1; k >= 0; k--)
				{
					JNSM jnsm7 = (JNSM)this.a[k];
					if (jnsm7.a() != null && jnsm7.b().Length == 0 && jnsm7.a().T())
					{
						JNSM jnsm8 = new JNSM(this, jnsm7.a());
						jnsm8.e = false;
						jnsm8.b(global::a.a("ᒰᓛᓊᓋ"));
						jnsm8.a(new Rectangle(jnsm7.a().X, jnsm7.a().Y, 12, jnsm7.a().Height));
						this.a.Add(jnsm8);
					}
				}
			}
			this.a = new Rectangle(displayRectangle.X, displayRectangle.Top, displayRectangle.Width, num);
			this.a = false;
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x000A3F50 File Offset: 0x000A2150
		private new int b()
		{
			Font font = this.a();
			int num = (int)font.GetHeight();
			int num2 = 24;
			if (num < num2)
			{
				num = num2;
			}
			return num + 8;
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x000A3F7A File Offset: 0x000A217A
		private new Font a()
		{
			return this.a.Font;
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x000A3F88 File Offset: 0x000A2188
		internal override void ProcessPaint(PaintEventArgs e)
		{
			if (this.a != null)
			{
				JNSAH a_ = this.a.PanelManager.j();
				foreach (object obj in this.a)
				{
					JNSM a_2 = (JNSM)obj;
					this.a(e.Graphics, a_, a_2);
				}
			}
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x000A4004 File Offset: 0x000A2204
		private new void a(Graphics A_1, JNSAH A_2, JNSM A_3)
		{
			string text;
			UIFormatStyle uiformatStyle;
			if ((text = A_3.b()) != null)
			{
				if (text == global::a.a("ᒻᓎᓜᓒᓣᓎ"))
				{
					A_2.DrawResizeBar(A_1, this.a, A_3.a());
					return;
				}
				if (text == global::a.a("ᒶᓘᓛᓎᒲᓝᓎᓖᓜ"))
				{
					uiformatStyle = this.a(A_3);
					A_2.DrawBarGroupButtonBackground(A_1, A_3.a(), A_3.a(), ButtonState.Normal, uiformatStyle);
					A_2.DrawBarGroupButtonBorder(A_1, this.a, A_3.a(), ButtonState.Normal);
					return;
				}
				if (text == global::a.a("ᒰᓛᓊᓋ"))
				{
					A_2.DrawGrabItem(A_1, A_3.a());
					return;
				}
				if (text == global::a.a("ᒬᓑᓎᓟᓛᓘᓗ"))
				{
					uiformatStyle = this.a(A_3);
					A_2.DrawBarGroupSmallButtonBackground(A_1, null, A_3.a(), A_3.a(), uiformatStyle);
					A_2.DrawBarGroupChevron(A_1, A_3.a(), A_3.a(), uiformatStyle);
					return;
				}
				if (text == global::a.a("ᒼᓎᓖᓒ"))
				{
					uiformatStyle = this.a(A_3);
					A_2.DrawBarGroupSmallButton(A_1, A_3.a(), A_3.a(), A_3.a(), A_3.a(), uiformatStyle);
					return;
				}
			}
			uiformatStyle = this.a(A_3);
			A_2.DrawBarGroupButton(A_1, A_3.a(), A_3.a(), A_3.a(), A_3.a(), A_3.a(), uiformatStyle, A_3.a().a(uiformatStyle));
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x000A416B File Offset: 0x000A236B
		private new UIFormatStyle a(JNSM A_1)
		{
			if (A_1.a() == null)
			{
				return this.a.PanelManager.a(A_1.a());
			}
			return A_1.a().c(A_1.a());
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001998 RID: 6552 RVA: 0x000A41A0 File Offset: 0x000A23A0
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
					if (num < minimumSize.Width)
					{
						num = minimumSize.Width;
					}
				}
				if (base.a() != null)
				{
					num2 = base.a().GetMinimumSize().Height;
				}
				if (!this.a.AllowOutlookButtonsResize)
				{
					num2 += this.b * base.a().Count + this.a + 1;
				}
				else
				{
					num2 += this.b + this.a + 1;
				}
				return new Size(num, num2);
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001999 RID: 6553 RVA: 0x000A427C File Offset: 0x000A247C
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

		// Token: 0x0600199A RID: 6554 RVA: 0x000A4314 File Offset: 0x000A2514
		internal override void OnSelectedPanelChanged(bool activate)
		{
			if (base.a() != null)
			{
				base.a().X();
				base.a().BringToFront();
			}
			else if (base.a().Count > 0 && (base.a() == null || base.a().Closed))
			{
				base.a((UIPanelBase)base.a()[0]);
			}
			UIPanelBase uipanelBase = null;
			if (this.b != null)
			{
				uipanelBase = this.b.a();
			}
			this.a.X();
			if (uipanelBase != null)
			{
				this.b(this.a(uipanelBase));
			}
			this.a.Update();
			base.OnSelectedPanelChanged(activate);
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x000A43BE File Offset: 0x000A25BE
		internal override bool ShouldDragGroup()
		{
			return true;
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x000A43C1 File Offset: 0x000A25C1
		internal override bool ProcessCloseButtonClick(UIPanelBase panel)
		{
			if (this.a.I())
			{
				this.a.Closed = true;
				return true;
			}
			return false;
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x000A43E0 File Offset: 0x000A25E0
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

		// Token: 0x0600199E RID: 6558 RVA: 0x000A446D File Offset: 0x000A266D
		internal override PanelDropInfo GetDropInfo(UIPanelBase panel, Point screenPoint)
		{
			return base.GetDropInfo(panel, screenPoint);
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x000A4478 File Offset: 0x000A2678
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

		// Token: 0x060019A0 RID: 6560 RVA: 0x000A4566 File Offset: 0x000A2766
		internal override BorderEdges GetChildPanelEdges(UIPanelBase childPanel)
		{
			if (childPanel.an() == null)
			{
				return BorderEdges.Left | BorderEdges.Top | BorderEdges.Right;
			}
			return base.GetChildPanelEdges(childPanel);
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x000A4579 File Offset: 0x000A2779
		private new JNSM a(int A_1, int A_2)
		{
			return this.a(A_1, A_2, true);
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x000A4584 File Offset: 0x000A2784
		internal new JNSM a(int A_1, int A_2, bool A_3)
		{
			if (this.a != null)
			{
				for (int i = this.a.Count - 1; i >= 0; i--)
				{
					JNSM jnsm = (JNSM)this.a[i];
					if ((!A_3 || jnsm.e) && jnsm.a().Contains(A_1, A_2))
					{
						return jnsm;
					}
				}
			}
			return null;
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x000A45E4 File Offset: 0x000A27E4
		internal override bool ProcessMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.b(null);
				JNSM jnsm = this.a(e.X, e.Y, false);
				if (jnsm != null && jnsm.b() == global::a.a("ᒬᓑᓎᓟᓛᓘᓗ"))
				{
					jnsm.b(true);
					this.d(jnsm);
					jnsm.b(false);
					return false;
				}
				if (jnsm == null || jnsm.b() == global::a.a("ᒶᓘᓛᓎᒲᓝᓎᓖᓜ"))
				{
					this.a(null);
				}
				else
				{
					this.a(jnsm);
				}
			}
			return true;
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x000A4678 File Offset: 0x000A2878
		private new Icon a(string A_1)
		{
			Stream manifestResourceStream = typeof(UIFormatStyle).Assembly.GetManifestResourceStream(typeof(UIFormatStyle), A_1);
			return new Icon(manifestResourceStream, 16, 16);
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x000A46B4 File Offset: 0x000A28B4
		private new void a(UIContextMenu A_1)
		{
			if (this.c < base.a().Count - 1)
			{
				A_1.Commands.AddSeparator();
				for (int i = base.a().Count - 1; i > this.c; i--)
				{
					UIPanelBase uipanelBase = (UIPanelBase)base.a()[i];
					UICommand uicommand = new UICommand(global::a.a("ᒹᓊᓗᓎᓕ") + i, uipanelBase.Text);
					uicommand.TagString = global::a.a("ᒲᓗᓟᓒᓜᓒᓋᓕᓎᒹᓊᓗᓎᓕ");
					JNSH jnsh = uipanelBase.@as();
					if (jnsh.a != null)
					{
						uicommand.Icon = jnsh.a;
					}
					else if (jnsh.a != null)
					{
						uicommand.Image = jnsh.a;
					}
					else
					{
						uicommand.ImageIndex = jnsh.a;
						uicommand.ImageKey = jnsh.a;
					}
					uicommand.Tag = uipanelBase;
					A_1.Commands.Add(uicommand);
				}
			}
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x000A47AC File Offset: 0x000A29AC
		private void d(JNSM A_1)
		{
			UICommandManager uicommandManager = new UICommandManager();
			UIContextMenu uicontextMenu = new UIContextMenu();
			uicommandManager.ContextMenus.Add(uicontextMenu);
			uicommandManager.SmallImageSize = this.a.PanelManager.Q();
			string text;
			if (this.a.AllowOutlookButtonsResize)
			{
				text = this.a.PanelManager.BuiltInTexts[PanelsBuiltInText.ShowMoreButtons];
				if (text.Length > 0)
				{
					UICommand uicommand = new UICommand(global::a.a("ᒶᓘᓛᓎ"), text);
					uicommand.TagString = global::a.a("ᒶᓘᓛᓎ");
					uicommand.Image = JNSBD.a(JNSAC.A());
					if (this.a() == -1 || this.a() == base.a().Count)
					{
						uicommand.Enabled = InheritableBoolean.False;
					}
					uicontextMenu.Commands.Add(uicommand);
				}
				text = this.a.PanelManager.BuiltInTexts[PanelsBuiltInText.ShowFewerButtons];
				if (text.Length > 0)
				{
					UICommand uicommand = new UICommand(global::a.a("ᒯᓎᓠᓎᓛ"), text);
					uicommand.TagString = global::a.a("ᒯᓎᓠᓎᓛ");
					uicommand.Image = JNSBD.a(JNSAC.z());
					if (this.a() == 0)
					{
						uicommand.Enabled = InheritableBoolean.False;
					}
					uicontextMenu.Commands.Add(uicommand);
				}
			}
			text = this.a.PanelManager.BuiltInTexts[PanelsBuiltInText.AddOrRemoveButtons];
			if (text.Length > 0)
			{
				UICommand uicommand = new UICommand(global::a.a("ᒪᓍᓍᒸᓛᒻᓎᓖᓘᓟᓎ"), text);
				uicommand.TagString = global::a.a("ᒪᓍᓍᒸᓛᒻᓎᓖᓘᓟᓎ");
				for (int i = 0; i < this.a.Panels.Count; i++)
				{
					UICommand uicommand2 = new UICommand(global::a.a("ᒹᓊᓗᓎᓕ") + i, this.a.Panels[i].Text);
					JNSH jnsh = this.a.Panels[i].@as();
					if (jnsh.a != null)
					{
						uicommand2.Icon = jnsh.a;
					}
					else if (jnsh.a != null)
					{
						uicommand2.Image = jnsh.a;
					}
					else
					{
						uicommand2.ImageIndex = jnsh.a;
						uicommand2.ImageKey = jnsh.a;
						uicommandManager.ImageList = jnsh.a;
					}
					if (!this.a.Panels[i].Closed)
					{
						uicommand2.Checked = InheritableBoolean.True;
					}
					uicommand2.Tag = this.a.Panels[i];
					uicommand.Commands.Add(uicommand2);
				}
				uicontextMenu.Commands.Add(uicommand);
			}
			this.a(uicontextMenu);
			uicontextMenu.a(this.a.b());
			if (this.a.PanelManager.UseThemes)
			{
				uicontextMenu.UseThemes = InheritableBoolean.True;
			}
			else
			{
				uicontextMenu.UseThemes = InheritableBoolean.False;
			}
			if (this.a.PanelManager.VisualStyle == PanelVisualStyle.Office2003)
			{
				uicontextMenu.VisualStyle = VisualStyle.Office2003;
			}
			else if (this.a.PanelManager.VisualStyle == PanelVisualStyle.VS2005)
			{
				uicontextMenu.VisualStyle = VisualStyle.VS2005;
			}
			else if (this.a.PanelManager.VisualStyle == PanelVisualStyle.Office2007)
			{
				uicontextMenu.VisualStyle = VisualStyle.Office2007;
			}
			else
			{
				uicontextMenu.VisualStyle = VisualStyle.OfficeXP;
			}
			if (uicontextMenu.Commands.Count > 0)
			{
				uicontextMenu.CommandClick += this.a;
				uicontextMenu.Show(this.a, new Point(A_1.a().Right, A_1.a().Y + A_1.a().Height / 2));
			}
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x000A4B40 File Offset: 0x000A2D40
		private new void a(object A_1, CommandEventArgs A_2)
		{
			string tagString;
			if ((tagString = A_2.Command.TagString) != null)
			{
				if (!(tagString == global::a.a("ᒶᓘᓛᓎ")))
				{
					if (!(tagString == global::a.a("ᒯᓎᓠᓎᓛ")))
					{
						if (tagString == global::a.a("ᒲᓗᓟᓒᓜᓒᓋᓕᓎᒹᓊᓗᓎᓕ"))
						{
							if (A_2.Command.Tag is UIPanelBase)
							{
								base.a((UIPanelBase)A_2.Command.Tag);
								return;
							}
							return;
						}
					}
					else
					{
						if (this.a() == -1)
						{
							this.a(base.a().Count - 1);
							return;
						}
						if (this.a() > 0)
						{
							this.a(this.a() - 1);
							return;
						}
						return;
					}
				}
				else
				{
					if (this.a() != -1)
					{
						this.a(this.a() + 1);
						return;
					}
					return;
				}
			}
			if (A_2.Command.Tag is UIPanelBase)
			{
				((UIPanelBase)A_2.Command.Tag).Closed = !((UIPanelBase)A_2.Command.Tag).Closed;
			}
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x000A4C50 File Offset: 0x000A2E50
		internal override bool ProcessDoubleClick()
		{
			Point point = this.a.PointToClient(Cursor.Position);
			JNSM jnsm = this.a(point.X, point.Y, false);
			if (jnsm != null && jnsm.a() != null && jnsm.b() == global::a.a("ᒰᓛᓊᓋ") && jnsm.a().n() == CaptionDoubleClickAction.ToggleDockState)
			{
				if (jnsm.a().I())
				{
					jnsm.a().DockPanel();
				}
				else
				{
					jnsm.a().UndockPanel();
				}
			}
			return false;
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x000A4CDC File Offset: 0x000A2EDC
		internal override bool ProcessMouseMove(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.None)
			{
				this.b(this.a(e.X, e.Y));
			}
			else if (this.a.Capture && this.a != null)
			{
				if (this.a == this.d)
				{
					int num = e.Y;
					if (e.Y > this.d.a().Top - this.b && e.Y < this.d.a().Bottom + this.b)
					{
						return true;
					}
					if (num < base.a().GetMinimumSize().Height)
					{
						num = base.a().GetMinimumSize().Height;
					}
					int num2 = this.DisplayRectangle.Height - num;
					int num3 = num2 / this.b;
					if (e.Y < this.d.a().Bottom)
					{
						num3--;
					}
					if (num3 >= 0)
					{
						this.a(num3);
						this.a(this.d);
					}
				}
				else if (this.a.b() == global::a.a("ᒰᓛᓊᓋ") && !this.a.a().Contains(e.X, e.Y))
				{
					this.a.a().PanelManager.a(this.a.a(), 10, 10);
				}
				this.a.c(this.a.a().Contains(e.X, e.Y));
			}
			return true;
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x000A4E98 File Offset: 0x000A3098
		internal override bool ProcessMouseUp(MouseEventArgs e)
		{
			if (this.a != null)
			{
				if (this.a.a().Contains(e.X, e.Y) && this.a.a() != null && this.a.a().Enabled)
				{
					this.b(this.a(e.X, e.Y));
					base.a(this.a.a());
				}
				this.a(null);
			}
			this.b(this.a(e.X, e.Y));
			return true;
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x000A4F38 File Offset: 0x000A3138
		internal override Cursor GetCursor(Point pt)
		{
			JNSM jnsm = this.a(pt.X, pt.Y);
			if (this.a != null)
			{
				for (int i = this.a.Count - 1; i >= 0; i--)
				{
					JNSM jnsm2 = (JNSM)this.a[i];
					if (jnsm2.a().Contains(pt))
					{
						jnsm = jnsm2;
						break;
					}
				}
			}
			if (jnsm != null)
			{
				if (jnsm == this.d)
				{
					return Cursors.SizeNS;
				}
				if (jnsm.b() == global::a.a("ᒰᓛᓊᓋ"))
				{
					return Cursors.SizeAll;
				}
				if (jnsm.b() != global::a.a("ᒶᓘᓛᓎᒲᓝᓎᓖᓜ"))
				{
					return Cursors.Hand;
				}
			}
			return null;
		}

		// Token: 0x04000A7B RID: 2683
		private new int a;

		// Token: 0x04000A7C RID: 2684
		private new bool a;

		// Token: 0x04000A7D RID: 2685
		private new JNSM a;

		// Token: 0x04000A7E RID: 2686
		private new JNSM b;

		// Token: 0x04000A7F RID: 2687
		private new JNSM c;

		// Token: 0x04000A80 RID: 2688
		private new ArrayList a;

		// Token: 0x04000A81 RID: 2689
		private JNSM d;

		// Token: 0x04000A82 RID: 2690
		private new Rectangle a;

		// Token: 0x04000A83 RID: 2691
		private new int b;

		// Token: 0x04000A84 RID: 2692
		private new int c;
	}
}
