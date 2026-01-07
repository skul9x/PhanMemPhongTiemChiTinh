using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.UI.Dock.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200006D RID: 109
	internal abstract class JNSK
	{
		// Token: 0x0600103E RID: 4158 RVA: 0x00062A32 File Offset: 0x00060C32
		internal JNSK(UIPanelGroup panelGroup)
		{
			this.a = panelGroup;
			this.a = new ArrayList();
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x00062A4C File Offset: 0x00060C4C
		internal virtual Rectangle GetNewTabBounds()
		{
			return Rectangle.Empty;
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x00062A53 File Offset: 0x00060C53
		internal virtual bool IsTab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x00062A58 File Offset: 0x00060C58
		internal virtual Rectangle DisplayRectangle
		{
			get
			{
				if (this.a != null)
				{
					return this.a.ah();
				}
				return Rectangle.Empty;
			}
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x00062A80 File Offset: 0x00060C80
		internal ArrayList a()
		{
			return this.a;
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x00062A88 File Offset: 0x00060C88
		internal void a()
		{
			this.c();
			this.a = new ArrayList();
			foreach (object obj in ((IEnumerable)this.a.Panels))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (!uipanelBase.Closed && !uipanelBase.AutoHide)
				{
					this.a.Add(uipanelBase);
				}
			}
			this.b();
		}

		// Token: 0x06001044 RID: 4164
		internal abstract void RefreshGroupLayout();

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06001045 RID: 4165
		internal abstract Size MinimumSize { get; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001046 RID: 4166
		internal abstract Size MaximumSize { get; }

		// Token: 0x06001047 RID: 4167 RVA: 0x00062B14 File Offset: 0x00060D14
		internal virtual BorderEdges GetChildPanelEdges(UIPanelBase childPanel)
		{
			if ((childPanel != null && childPanel.an() != null) || (this.a != null && !this.a.am()))
			{
				return BorderEdges.All;
			}
			return BorderEdges.None;
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x00062B3A File Offset: 0x00060D3A
		internal virtual bool AcceptsGroups
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x00062B3D File Offset: 0x00060D3D
		internal virtual bool HasBorderPanel
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x00062B40 File Offset: 0x00060D40
		internal virtual void Dispose()
		{
			this.a = null;
			this.c();
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x00062B4F File Offset: 0x00060D4F
		internal virtual bool ProcessDoubleClick()
		{
			return true;
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x00062B52 File Offset: 0x00060D52
		internal virtual bool ProcessMouseDown(MouseEventArgs e)
		{
			return true;
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x00062B55 File Offset: 0x00060D55
		internal virtual bool ProcessMouseMove(MouseEventArgs e)
		{
			return true;
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x00062B58 File Offset: 0x00060D58
		internal virtual bool ProcessMouseUp(MouseEventArgs e)
		{
			return true;
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x00062B5B File Offset: 0x00060D5B
		internal virtual Cursor GetCursor(Point pt)
		{
			return null;
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x00062B5E File Offset: 0x00060D5E
		internal virtual void ProcessPaint(PaintEventArgs e)
		{
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x00062B60 File Offset: 0x00060D60
		internal UIPanelBase a()
		{
			return this.a;
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x00062B68 File Offset: 0x00060D68
		internal void a(UIPanelBase A_1)
		{
			if (this.a != A_1)
			{
				if (!this.CanSelectedPanelChange(A_1, true) && this.a != null && this.a.Contains(this.a))
				{
					return;
				}
				if (this.a is UIPanel && this.IsTab)
				{
					((UIPanel)this.a).InnerContainer.a(false);
				}
				this.a = A_1;
				if (this.a is UIPanel && this.IsTab)
				{
					((UIPanel)this.a).InnerContainer.a(true);
				}
				this.OnSelectedPanelChanged(true);
			}
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x00062C0B File Offset: 0x00060E0B
		internal void a(UIPanelBase A_1, bool A_2)
		{
			if (!this.CanSelectedPanelChange(A_1, A_2) && this.a != null && this.a.Contains(this.a))
			{
				return;
			}
			this.a = A_1;
			this.OnSelectedPanelChanged(A_2);
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x00062C41 File Offset: 0x00060E41
		internal virtual bool CanSelectedPanelChange(UIPanelBase panel, bool giveFocus)
		{
			return this.a.a(panel, giveFocus);
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x00062C50 File Offset: 0x00060E50
		internal virtual bool ProcessCloseButtonClick(UIPanelBase panel)
		{
			return false;
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x00062C53 File Offset: 0x00060E53
		internal virtual bool ProcessCaptionButtonDown(UIPanelBase panel, Rectangle buttonBounds)
		{
			return false;
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x00062C56 File Offset: 0x00060E56
		internal virtual bool ProcessAutoHideButtonClick(UIPanelBase panel)
		{
			return false;
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x00062C59 File Offset: 0x00060E59
		internal virtual bool ProcessCaptionDoubleClick(UIPanelBase panel)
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

		// Token: 0x06001059 RID: 4185 RVA: 0x00062C81 File Offset: 0x00060E81
		internal virtual void OnSelectedPanelChanged(bool activate)
		{
			if (this.a != null && !this.a.r() && activate)
			{
				this.a.Activate();
			}
			this.a.m();
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x00062CB1 File Offset: 0x00060EB1
		internal virtual bool ShouldDragGroup()
		{
			return false;
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x00062CB4 File Offset: 0x00060EB4
		internal virtual PanelDropInfo GetDropInfo(UIPanelBase panel, Point screenPoint)
		{
			return null;
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x00062CB7 File Offset: 0x00060EB7
		internal virtual void SetPanelBounds(UIPanelBase panel, int index, Rectangle screenRectangle)
		{
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x00062CB9 File Offset: 0x00060EB9
		internal virtual void ChildPanelShow(UIPanelBase panel)
		{
			this.a();
			this.RefreshGroupLayout();
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x00062CC7 File Offset: 0x00060EC7
		internal virtual void ChildPanelHide(UIPanelBase panel)
		{
			this.a();
			this.RefreshGroupLayout();
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x00062CD5 File Offset: 0x00060ED5
		internal virtual void ProcessChildDropInfo(PanelDropInfo dropInfo)
		{
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x00062CD7 File Offset: 0x00060ED7
		internal virtual bool HasCaption
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x00062CDA File Offset: 0x00060EDA
		internal virtual bool TreatChildPanelTextAsButton()
		{
			return false;
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x00062CDD File Offset: 0x00060EDD
		internal virtual bool PaintChildCaptionBar(Graphics g, JNSDN captionBar)
		{
			return false;
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x00062CE0 File Offset: 0x00060EE0
		internal void b()
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					uipanelBase.Resize += this.a;
					uipanelBase.Move += this.b;
				}
			}
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x00062D60 File Offset: 0x00060F60
		internal void c()
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					uipanelBase.Resize -= this.a;
					uipanelBase.Move -= this.b;
				}
			}
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x00062DE0 File Offset: 0x00060FE0
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.Contains(A_1) && ((UIPanelBase)A_1).an() == null)
			{
				this.OnPanelResize((UIPanelBase)A_1);
			}
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x00062E09 File Offset: 0x00061009
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a.Contains(A_1) && ((UIPanelBase)A_1).an() == null)
			{
				this.RefreshGroupLayout();
			}
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x00062E2C File Offset: 0x0006102C
		internal virtual void OnPanelResize(UIPanelBase panel)
		{
			this.RefreshGroupLayout();
		}

		// Token: 0x0400060C RID: 1548
		protected UIPanelGroup a;

		// Token: 0x0400060D RID: 1549
		private UIPanelBase a;

		// Token: 0x0400060E RID: 1550
		private ArrayList a;
	}
}
