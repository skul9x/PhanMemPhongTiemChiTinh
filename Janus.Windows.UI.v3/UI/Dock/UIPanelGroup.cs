using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Dock.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200000D RID: 13
	[ToolboxItem(false)]
	[DefaultEvent("SelectedPanelChanged")]
	public class UIPanelGroup : UIPanelBase, JNSV, IJanusXmlLayoutsSupport, JNSI
	{
		// Token: 0x06000355 RID: 853 RVA: 0x0001237A File Offset: 0x0001057A
		public UIPanelGroup()
		{
			this.a();
			base.InitializeControl(Guid.NewGuid());
			base.aw().a(this.a);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000123A4 File Offset: 0x000105A4
		public UIPanelGroup(PanelGroupStyle groupStyle)
		{
			this.a();
			base.InitializeControl(Guid.NewGuid());
			this.GroupStyle = groupStyle;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000123C4 File Offset: 0x000105C4
		internal UIPanelGroup(Guid id)
		{
			this.a();
			base.InitializeControl(id);
			base.aw().a(this.a);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x000123EC File Offset: 0x000105EC
		private new void a()
		{
			this.a = -1;
			this.d = true;
			this.e = true;
			this.b = -1;
			this.a = false;
			this.a = new UIPanelCollection(this, true);
			this.a = PanelGroupStyle.HorizontalTiles;
			this.a = this.a(this.a);
			this.a = TabDisplayMode.UseDefault;
			this.a = TabAlignment.UseDefault;
			this.a(true);
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00012457 File Offset: 0x00010657
		// (set) Token: 0x0600035A RID: 858 RVA: 0x0001245F File Offset: 0x0001065F
		[DefaultValue(true)]
		[Localizable(true)]
		[Description("Determines whether the 'Configure Buttons' menu is shown in an Outlook Navigator group.")]
		public bool ShowOutlookNavigatorConfigureMenu
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					if (this.a == PanelGroupStyle.OutlookNavigator)
					{
						base.X();
					}
				}
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00012480 File Offset: 0x00010680
		// (set) Token: 0x0600035C RID: 860 RVA: 0x00012488 File Offset: 0x00010688
		[DefaultValue(-1)]
		[Description("Determines how many panel buttons are visible in an Outlook Navigator group.")]
		[Localizable(true)]
		public int VisibleOutlookButtons
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (this.a == PanelGroupStyle.OutlookNavigator)
					{
						this.RefreshLayout();
					}
				}
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600035D RID: 861 RVA: 0x000124A9 File Offset: 0x000106A9
		// (set) Token: 0x0600035E RID: 862 RVA: 0x000124B1 File Offset: 0x000106B1
		[Localizable(true)]
		[DefaultValue(true)]
		[Description("Determines whether the visible buttons in an Outlook Navigator group can be resized.")]
		public bool AllowOutlookButtonsResize
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					if (this.a == PanelGroupStyle.OutlookNavigator)
					{
						base.X();
					}
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600035F RID: 863 RVA: 0x000124D2 File Offset: 0x000106D2
		// (set) Token: 0x06000360 RID: 864 RVA: 0x000124F8 File Offset: 0x000106F8
		[Description("determines whether the panel group should be static and not allow users to remove its panels or to add new panels to it.")]
		[Localizable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public bool StaticGroup
		{
			get
			{
				if (this.a)
				{
					return true;
				}
				if (base.ParentGroup != null)
				{
					return base.ParentGroup.a;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a.a(this.a);
					this.b.a(this.a);
					if (this.StaticGroup)
					{
						this.a(false);
					}
					base.X();
					if (!base.aj() && base.PanelManager != null)
					{
						base.PanelManager.RemoveRedundantGroups();
					}
				}
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00012568 File Offset: 0x00010768
		private new JNSK a(PanelGroupStyle A_1)
		{
			switch (A_1)
			{
			case PanelGroupStyle.HorizontalTiles:
				return new JNSL(this, JNSL.TileOrientation.Horizontal);
			case PanelGroupStyle.VerticalTiles:
				return new JNSL(this, JNSL.TileOrientation.Vertical);
			case PanelGroupStyle.Tab:
				return new JNSDI(this);
			case PanelGroupStyle.OfficeTaskPane:
				return new JNSAZ(this);
			case PanelGroupStyle.OutlookNavigator:
				return new JNSDB(this);
			default:
				return null;
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x000125B9 File Offset: 0x000107B9
		internal new Rectangle b()
		{
			return this.a.GetNewTabBounds();
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000125C8 File Offset: 0x000107C8
		protected override void OnEndInitialize()
		{
			foreach (object obj in ((IEnumerable)this.a))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				uipanelBase.ak();
			}
			base.OnEndInitialize();
			if (this.k())
			{
				if (this.a.Count > 0)
				{
					foreach (object obj2 in ((IEnumerable)this.Panels))
					{
						UIPanelBase uipanelBase2 = (UIPanelBase)obj2;
						if (!uipanelBase2.Closed && uipanelBase2 != this.SelectedPanel && uipanelBase2 is UIPanel)
						{
							((UIPanel)uipanelBase2).InnerContainer.a(false);
						}
					}
				}
				if (this.SelectedPanel != null)
				{
					this.m();
				}
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x000126C0 File Offset: 0x000108C0
		internal new void c()
		{
			if (this.a == PanelGroupStyle.OutlookNavigator)
			{
				this.RefreshLayout();
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000365 RID: 869 RVA: 0x000126D1 File Offset: 0x000108D1
		protected override bool HasCaption
		{
			get
			{
				if (this.a)
				{
					return !this.k() && base.HasCaption;
				}
				return this.a != null && this.a.HasCaption;
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00012704 File Offset: 0x00010904
		internal new int d()
		{
			if (this.HasCaption && this.a != null)
			{
				return this.a.a().Height;
			}
			return 0;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00012736 File Offset: 0x00010936
		internal new bool e()
		{
			return this.a.TreatChildPanelTextAsButton();
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00012744 File Offset: 0x00010944
		protected override bool HasBorderPanel
		{
			get
			{
				return (this.a == null || !this.a.IsTab || base.an() == null) && (base.BorderPanel == InheritableBoolean.True || (base.BorderPanel != InheritableBoolean.False && this.a.HasBorderPanel));
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00012791 File Offset: 0x00010991
		internal new BorderEdges a(UIPanelBase A_1)
		{
			return this.a.GetChildPanelEdges(A_1);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0001279F File Offset: 0x0001099F
		internal new bool f()
		{
			return this.b || (base.ParentGroup != null && base.ParentGroup.f());
		}

		// Token: 0x0600036B RID: 875 RVA: 0x000127C0 File Offset: 0x000109C0
		protected override void RefreshLayout()
		{
			if (base.IsDisposed || base.PanelManager == null || base.aj())
			{
				return;
			}
			foreach (object obj in ((IEnumerable)this.a))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				uipanelBase.X();
			}
			this.a.a();
			base.RefreshLayout();
			if (this.f())
			{
				return;
			}
			bool flag = false;
			if (this.a.a().Count == 0)
			{
				flag = true;
			}
			if (this.g() != flag)
			{
				this.a(flag);
				if (this.Closed)
				{
					return;
				}
			}
			base.SuspendLayout();
			this.a.a();
			this.a.RefreshGroupLayout();
			base.aB();
			base.ResumeLayout(true);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x000128A4 File Offset: 0x00010AA4
		private new bool g()
		{
			return this.c;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x000128AC File Offset: 0x00010AAC
		private new void a(bool A_1)
		{
			if (A_1 && this.StaticGroup)
			{
				return;
			}
			if (this.c != A_1)
			{
				this.c = A_1;
				this.OnClosedChanged();
			}
		}

		// Token: 0x0600036E RID: 878 RVA: 0x000128D0 File Offset: 0x00010AD0
		public void SuspendGroupLayout()
		{
			this.b = true;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x000128DC File Offset: 0x00010ADC
		public void ResumeGroupLayout()
		{
			this.b = false;
			foreach (object obj in ((IEnumerable)this.a))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase is UIPanelGroup)
				{
					((UIPanelGroup)uipanelBase).ResumeGroupLayout();
				}
			}
			this.RefreshLayout();
			base.S();
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00012954 File Offset: 0x00010B54
		protected override bool GetVisibilityCore()
		{
			return !this.Closed && (this.StaticGroup || this.a.Count > 0);
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00012978 File Offset: 0x00010B78
		// (set) Token: 0x06000372 RID: 882 RVA: 0x000129A8 File Offset: 0x00010BA8
		[Description("Determines whether the panel group is visible.")]
		public override bool Closed
		{
			get
			{
				if (this.StaticGroup || this.a.Count == 0)
				{
					return base.Closed;
				}
				return this.c || base.Closed;
			}
			set
			{
				if (this.StaticGroup)
				{
					base.Closed = value;
				}
				if (value != this.Closed)
				{
					bool closed = this.Closed;
					if (!base.V())
					{
						return;
					}
					this.SuspendGroupLayout();
					ArrayList arrayList = new ArrayList();
					foreach (object obj in ((IEnumerable)this.Panels))
					{
						UIPanelBase value2 = (UIPanelBase)obj;
						arrayList.Add(value2);
					}
					foreach (object obj2 in arrayList)
					{
						UIPanelBase uipanelBase = (UIPanelBase)obj2;
						uipanelBase.Closed = value;
					}
					this.ResumeGroupLayout();
					if (closed != this.Closed)
					{
						this.OnClosedChanged();
					}
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00012AA0 File Offset: 0x00010CA0
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00012B20 File Offset: 0x00010D20
		[Localizable(true)]
		[Description("Determines whether the panel should automatically hide itself when it is not activated.")]
		public override bool AutoHide
		{
			get
			{
				if (this.StaticGroup)
				{
					return base.AutoHide;
				}
				foreach (object obj in ((IEnumerable)this.a))
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					if (!uipanelBase.AutoHide)
					{
						return false;
					}
				}
				return this.a.Count > 0;
			}
			set
			{
				if (this.StaticGroup || base.aj())
				{
					base.AutoHide = value;
					return;
				}
				if (value != this.AutoHide)
				{
					bool autoHide = this.AutoHide;
					if (!base.W())
					{
						return;
					}
					foreach (object obj in ((IEnumerable)this.Panels))
					{
						UIPanelBase uipanelBase = (UIPanelBase)obj;
						uipanelBase.AutoHide = value;
						uipanelBase.Q();
					}
					if (autoHide != this.AutoHide)
					{
						if (base.PanelManager != null)
						{
							base.PanelManager.h(this);
						}
						this.OnAutoHideChanged();
					}
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00012BD4 File Offset: 0x00010DD4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public UIPanelCollection Panels
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00012BDC File Offset: 0x00010DDC
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00012BF3 File Offset: 0x00010DF3
		[Browsable(false)]
		[DefaultValue(null)]
		public UIPanelBase SelectedPanel
		{
			get
			{
				if (this.k())
				{
					return this.a.a();
				}
				return null;
			}
			set
			{
				this.a.a(value);
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00012C01 File Offset: 0x00010E01
		public void SelectPanel(UIPanelBase panel, bool giveFocus)
		{
			this.a.a(panel, giveFocus);
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00012C10 File Offset: 0x00010E10
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00012C18 File Offset: 0x00010E18
		[DefaultValue(PanelGroupStyle.HorizontalTiles)]
		[Description("Determines the style of the UIPanelGroup.")]
		public PanelGroupStyle GroupStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelGroupStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.Dispose();
					}
					this.a = value;
					this.a.a(this.a);
					this.b.a(this.a);
					this.a = this.a(this.a);
					base.X();
				}
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00012C9F File Offset: 0x00010E9F
		// (set) Token: 0x0600037C RID: 892 RVA: 0x00012CA7 File Offset: 0x00010EA7
		[DefaultValue(TabDisplayMode.UseDefault)]
		[Description("Determines how the tab, representing the panel in an AutoHideStrip, is displayed.")]
		[Localizable(false)]
		public TabDisplayMode TabDisplay
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TabDisplayMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.a == PanelGroupStyle.Tab)
					{
						base.X();
					}
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00012CE5 File Offset: 0x00010EE5
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00012CED File Offset: 0x00010EED
		[Localizable(false)]
		[Description("Indicates the area of the control where the tabs are aligned.")]
		[DefaultValue(TabAlignment.UseDefault)]
		public TabAlignment TabAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TabAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.a == PanelGroupStyle.Tab)
					{
						base.X();
					}
				}
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00012D2B File Offset: 0x00010F2B
		internal new TabAlignment h()
		{
			if (this.a != TabAlignment.UseDefault)
			{
				return this.a;
			}
			if (base.PanelManager != null)
			{
				return base.PanelManager.DefaultPanelSettings.TabAlignment;
			}
			return TabAlignment.Bottom;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00012D56 File Offset: 0x00010F56
		internal new TabDisplayMode i()
		{
			if (this.a != TabDisplayMode.UseDefault)
			{
				return this.a;
			}
			if (base.PanelManager != null)
			{
				return base.PanelManager.DefaultPanelSettings.TabDisplay;
			}
			return TabDisplayMode.ImageAndText;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00012D81 File Offset: 0x00010F81
		internal new bool b(UIPanelBase A_1)
		{
			return this.a == PanelGroupStyle.OfficeTaskPane && base.T();
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00012D94 File Offset: 0x00010F94
		public bool ContainsPanel(UIPanelBase panel)
		{
			if (panel == this)
			{
				return true;
			}
			foreach (object obj in ((IEnumerable)this.a))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (panel == uipanelBase)
				{
					return true;
				}
				if (uipanelBase is UIPanelGroup && ((UIPanelGroup)uipanelBase).ContainsPanel(panel))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00012E14 File Offset: 0x00011014
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.PanelManager != null)
			{
				this.a.ProcessPaint(e);
			}
			base.OnPaint(e);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00012E31 File Offset: 0x00011031
		protected override void OnDoubleClick(EventArgs e)
		{
			if (this.a.ProcessDoubleClick())
			{
				base.OnDoubleClick(e);
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00012E47 File Offset: 0x00011047
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (this.a.ProcessMouseDown(e))
			{
				base.OnMouseDown(e);
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00012E60 File Offset: 0x00011060
		private new void b(bool A_1)
		{
			foreach (object obj in ((IEnumerable)this.a))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase is UIPanel)
				{
					if (uipanelBase != this.SelectedPanel)
					{
						((UIPanel)uipanelBase).InnerContainer.a(A_1);
					}
				}
				else if (uipanelBase != this.SelectedPanel)
				{
					((UIPanelGroup)uipanelBase).b(A_1);
				}
				else
				{
					((UIPanelGroup)uipanelBase).b(true);
				}
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00012EFC File Offset: 0x000110FC
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (this.k() && (keyData == Keys.Tab || keyData == (Keys.LButton | Keys.Back | Keys.Shift)))
			{
				this.b(false);
				return base.ProcessDialogKey(keyData);
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00012F36 File Offset: 0x00011136
		// (set) Token: 0x06000389 RID: 905 RVA: 0x00012F3E File Offset: 0x0001113E
		[DefaultValue(-1)]
		[Description("Specifies the width of the splitter bar in a tiled panel group.")]
		[Localizable(true)]
		public int SplitterSize
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					if (!this.k())
					{
						base.X();
					}
				}
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00012F5E File Offset: 0x0001115E
		internal new int j()
		{
			if (this.b >= 0)
			{
				return this.b;
			}
			if (base.PanelManager != null)
			{
				return base.PanelManager.SplitterSize;
			}
			return 4;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00012F85 File Offset: 0x00011185
		private new void a(PanelDockState A_1)
		{
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00012F88 File Offset: 0x00011188
		// (set) Token: 0x0600038D RID: 909 RVA: 0x00012FCF File Offset: 0x000111CF
		public override Cursor Cursor
		{
			get
			{
				if (!this.AutoHide || base.AutoHideActive)
				{
					Point pt = base.PointToClient(Cursor.Position);
					Cursor cursor = this.a.GetCursor(pt);
					if (cursor != null)
					{
						return cursor;
					}
				}
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00012FD8 File Offset: 0x000111D8
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.a.ProcessMouseMove(e))
			{
				base.OnMouseMove(e);
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00012FEF File Offset: 0x000111EF
		protected override void OnMouseLeave(EventArgs e)
		{
			this.a.ProcessMouseMove(new MouseEventArgs(MouseButtons.None, 0, -1, -1, 0));
			base.OnMouseLeave(e);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00013010 File Offset: 0x00011210
		public override void Activate()
		{
			base.Activate();
			if (this.SelectedPanel != null)
			{
				this.SelectedPanel.Activate();
				return;
			}
			if (this.a.a().Count > 0)
			{
				((UIPanelBase)this.a.a()[0]).Activate();
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00013065 File Offset: 0x00011265
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (this.a.ProcessMouseUp(e))
			{
				base.OnMouseUp(e);
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001307C File Offset: 0x0001127C
		protected override void OnMouseCaptureChanged(EventArgs e)
		{
			base.OnMouseCaptureChanged(e);
			bool capture = base.Capture;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001308C File Offset: 0x0001128C
		internal new bool k()
		{
			return this.a.IsTab;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0001309C File Offset: 0x0001129C
		public UIPanelBase GetPanelAt()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.GetPanelAt(point.X, point.Y);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x000130C9 File Offset: 0x000112C9
		public UIPanelBase GetPanelAt(Point pt)
		{
			return this.GetPanelAt(pt.X, pt.Y);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x000130E0 File Offset: 0x000112E0
		public UIPanelBase GetPanelAt(int x, int y)
		{
			if (this.a != null)
			{
				if (this.a is JNSDB)
				{
					JNSM jnsm = ((JNSDB)this.a).a(x, y, true);
					if (jnsm != null)
					{
						return jnsm.a();
					}
				}
				else if (this.a is JNSDI)
				{
					JNSAN jnsan = ((JNSDI)this.a).a(x, y);
					if (jnsan != null)
					{
						return jnsan.a();
					}
				}
			}
			return null;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0001314B File Offset: 0x0001134B
		protected override void OnPanelManagerChanged()
		{
			base.OnPanelManagerChanged();
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00013154 File Offset: 0x00011354
		internal void c(UIPanelBase A_1)
		{
			if (!base.aj())
			{
				if (base.PanelManager != null)
				{
					if (A_1.PanelManager != null && A_1.PanelManager != base.PanelManager)
					{
						throw new InvalidOperationException(global::a.a("ᒪᒉᓙᓊᓗᓎᓕᒉᓊᓜᓜᓘᓌᓒᓊᓝᓎᓍᒉᓝᓘᒉᓊᒉᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓊᒉᓙᓊᓛᓎᓗᓝᒉᓐᓛᓘᓞᓙᒉᓝᓑᓊᓝᒉᓒᓜᒉᓗᓘᓝᒉᓑᓊᓗᓍᓕᓎᓍᒉᓋᓢᒉᓝᓑᓎᒉᓜᓊᓖᓎᒉᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒗᑳᑶᒪᓍᓍᒉᓝᓑᓎᒉᒹᓊᓗᓎᓕᒰᓛᓘᓞᓙᒉᓝᓘᒉᓝᓑᓎᒉᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒉᓋᓎᓏᓘᓛᓎᒉᓊᓍᓍᓒᓗᓐᒉᓝᓑᓎᒉᒹᓊᓗᓎᓕᒗ"));
					}
				}
				else if (A_1.PanelManager != base.PanelManager)
				{
					throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᒹᓊᓗᓎᓕᓜᒉᓊᓜᓜᓘᓌᓒᓊᓝᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓜᓊᓖᓎᒉᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒉᓝᓑᓎᒉᓐᓛᓘᓞᓙᒉᓒᓜᒉᓊᓜᓜᓘᓌᓒᓊᓝᓎᓍᒉᓝᓘᒉᓌᓊᓗᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᒹᓊᓗᓎᓕᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
				}
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x000131B5 File Offset: 0x000113B5
		internal bool d(UIPanelBase A_1)
		{
			if (this.StaticGroup && this.k())
			{
				if (base.PanelManager != null)
				{
					base.PanelManager.G();
				}
				this.Closed = true;
				return true;
			}
			return this.a.ProcessCloseButtonClick(A_1);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x000131EF File Offset: 0x000113EF
		internal new void a(UIPanelBase A_1, Rectangle A_2)
		{
			this.a.ProcessCaptionButtonDown(A_1, A_2);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x000131FF File Offset: 0x000113FF
		internal bool e(UIPanelBase A_1)
		{
			return base.n() != CaptionDoubleClickAction.ToggleDockState || this.AutoHide || (base.ParentGroup != null && base.ParentGroup.StaticGroup) || this.a.ProcessCaptionDoubleClick(A_1);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00013235 File Offset: 0x00011435
		internal bool f(UIPanelBase A_1)
		{
			if (this.StaticGroup && this.k())
			{
				this.AutoHide = !this.AutoHide;
				return true;
			}
			return this.a.ProcessAutoHideButtonClick(A_1);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00013264 File Offset: 0x00011464
		protected override void OnDockPanel()
		{
			if (this.StaticGroup)
			{
				base.c(PanelDockState.Docked);
				if (base.PanelManager != null)
				{
					base.PanelManager.a(base.Id, PanelDockState.Floating, PanelDockState.Docked);
					return;
				}
			}
			else
			{
				foreach (object obj in ((IEnumerable)this.a))
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					uipanelBase.z();
				}
				this.a.a();
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000132F4 File Offset: 0x000114F4
		protected override void OnUndockPanel()
		{
			if (!this.StaticGroup && !this.k())
			{
				using (IEnumerator enumerator = ((IEnumerable)this.a).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UIPanelBase uipanelBase = (UIPanelBase)obj;
						uipanelBase.B();
					}
					return;
				}
			}
			base.c(PanelDockState.Floating);
			if (base.PanelManager != null)
			{
				base.PanelManager.a(base.Id, PanelDockState.Docked, PanelDockState.Floating);
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00013380 File Offset: 0x00011580
		public override Size GetMinimumSize()
		{
			Size minimumSize = base.MinimumSize;
			Size minimumSize2 = this.a.MinimumSize;
			if (minimumSize.Width < minimumSize2.Width)
			{
				minimumSize.Width = minimumSize2.Width;
			}
			if (minimumSize.Height < minimumSize2.Height)
			{
				minimumSize.Height = minimumSize2.Height;
			}
			return minimumSize;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000133E0 File Offset: 0x000115E0
		public override Size GetMaximumSize()
		{
			Size maximumSize = base.MaximumSize;
			Size maximumSize2 = this.a.MaximumSize;
			if (maximumSize.Width == -1 || maximumSize.Width > maximumSize2.Width)
			{
				maximumSize.Width = maximumSize2.Width;
			}
			if (maximumSize.Height == -1 || maximumSize.Height > maximumSize2.Height)
			{
				maximumSize.Height = maximumSize2.Height;
			}
			if (maximumSize.Width == -1)
			{
				maximumSize.Width = 0;
			}
			if (maximumSize.Height == -1)
			{
				maximumSize.Height = 0;
			}
			return maximumSize;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00013475 File Offset: 0x00011675
		internal bool l()
		{
			return this.a.ShouldDragGroup();
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00013484 File Offset: 0x00011684
		PanelDropInfo JNSV.GetDropInfo(UIPanelBase panel, Point screenPoint)
		{
			if (this.StaticGroup)
			{
				return base.a(panel, screenPoint);
			}
			if (panel == this)
			{
				return null;
			}
			if (panel.Contains(this))
			{
				return null;
			}
			PanelDropInfo panelDropInfo = null;
			if (base.ParentGroup != null || base.DockStyle != PanelDockStyle.Fill)
			{
				panelDropInfo = this.a.GetDropInfo(panel, screenPoint);
				if (panelDropInfo != null)
				{
					return panelDropInfo;
				}
			}
			foreach (object obj in this.a.a())
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				panelDropInfo = ((JNSV)uipanelBase).GetDropInfo(panel, screenPoint);
				if (panelDropInfo != null)
				{
					break;
				}
			}
			if (panelDropInfo != null)
			{
				if (this.a.Contains(panelDropInfo.a))
				{
					this.a.ProcessChildDropInfo(panelDropInfo);
				}
				return panelDropInfo;
			}
			panelDropInfo = base.a(panel, screenPoint);
			if (base.PanelManager.DockingStyleMode != DockingStyleMode.Standard || panelDropInfo == null)
			{
				return panelDropInfo;
			}
			if (panelDropInfo.a != null)
			{
				return panelDropInfo;
			}
			return null;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001357C File Offset: 0x0001177C
		internal new bool a(Graphics A_1, JNSDN A_2)
		{
			return this.a.PaintChildCaptionBar(A_1, A_2);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0001358C File Offset: 0x0001178C
		internal new bool a(UIPanelBase A_1, bool A_2)
		{
			if (!this.k() || base.aj())
			{
				return true;
			}
			if (A_1 != null && base.Visible && A_2 && base.CanFocus && A_1.CanFocus)
			{
				A_1.Focus();
				Form form = JNSBD.a(this);
				if ((form == null || !form.IsMdiContainer || form.ActiveMdiChild == null) && !A_1.r() && !A_1.ContainsFocus && A_1.CanFocus && !base.DesignMode)
				{
					return false;
				}
			}
			PanelActionCancelEventArgs panelActionCancelEventArgs = new PanelActionCancelEventArgs(A_1, false);
			this.OnSelectedPanelChanging(panelActionCancelEventArgs);
			if (panelActionCancelEventArgs.Cancel)
			{
				return !panelActionCancelEventArgs.Cancel;
			}
			if (base.PanelManager != null)
			{
				GroupSelectedPanelChangingEventArgs groupSelectedPanelChangingEventArgs = new GroupSelectedPanelChangingEventArgs(this, A_1);
				base.PanelManager.a(groupSelectedPanelChangingEventArgs);
				return !groupSelectedPanelChangingEventArgs.Cancel;
			}
			return true;
		}

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x060003A5 RID: 933 RVA: 0x0001365A File Offset: 0x0001185A
		// (remove) Token: 0x060003A6 RID: 934 RVA: 0x0001366D File Offset: 0x0001186D
		public event PanelActionCancelEventHandler SelectedPanelChanging
		{
			add
			{
				base.Events.AddHandler(UIPanelGroup.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelGroup.b, value);
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00013680 File Offset: 0x00011880
		protected virtual void OnSelectedPanelChanging(PanelActionCancelEventArgs e)
		{
			PanelActionCancelEventHandler panelActionCancelEventHandler = base.Events[UIPanelGroup.b] as PanelActionCancelEventHandler;
			if (panelActionCancelEventHandler != null)
			{
				panelActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x060003A8 RID: 936 RVA: 0x000136AE File Offset: 0x000118AE
		// (remove) Token: 0x060003A9 RID: 937 RVA: 0x000136C1 File Offset: 0x000118C1
		public event PanelActionEventHandler SelectedPanelChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelGroup.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelGroup.a, value);
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x000136D4 File Offset: 0x000118D4
		protected virtual void OnSelectedPanelChanged(PanelActionEventArgs e)
		{
			PanelActionEventHandler panelActionEventHandler = base.Events[UIPanelGroup.a] as PanelActionEventHandler;
			if (panelActionEventHandler != null)
			{
				panelActionEventHandler(this, e);
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00013704 File Offset: 0x00011904
		internal void m()
		{
			if (this.k() && !base.aj())
			{
				this.OnSelectedPanelChanged(new PanelActionEventArgs(this.SelectedPanel));
				if (base.PanelManager != null)
				{
					GroupSelectedPanelChangedEventArgs a_ = new GroupSelectedPanelChangedEventArgs(this, this.SelectedPanel);
					base.PanelManager.a(a_);
				}
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00013753 File Offset: 0x00011953
		private new void a(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00013755 File Offset: 0x00011955
		private new void b(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00013758 File Offset: 0x00011958
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return base.Id.ToString();
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00013779 File Offset: 0x00011979
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0001377C File Offset: 0x0001197C
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00013780 File Offset: 0x00011980
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			base.Deserialize(reader);
			this.d = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓑᓘᓠᒸᓞᓝᓕᓘᓘᓔᒷᓊᓟᓒᓐᓊᓝᓘᓛᒬᓘᓗᓏᓒᓐᓞᓛᓎᒶᓎᓗᓞ"), typeof(bool), true);
			this.e = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒸᓞᓝᓕᓘᓘᓔᒫᓞᓝᓝᓘᓗᓜᒻᓎᓜᓒᓣᓎ"), typeof(bool), true);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒮᓗᓝᓒᓝᓢᒹᓊᓗᓎᓕ"), typeof(bool), false);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓜᓒᓋᓕᓎᒸᓞᓝᓕᓘᓘᓔᒫᓞᓝᓝᓘᓗᓜ"), typeof(int), -1);
			this.a = (TabDisplayMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"), typeof(TabDisplayMode), TabDisplayMode.UseDefault);
			this.a = (TabAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓋᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(TabAlignment), TabAlignment.UseDefault);
			this.GroupStyle = (PanelGroupStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎ"), typeof(PanelGroupStyle), PanelGroupStyle.HorizontalTiles);
			this.b = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓙᓕᓒᓝᓝᓎᓛᒼᓒᓣᓎ"), typeof(int), -1);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x000138EC File Offset: 0x00011AEC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			base.Serialize(info);
			info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎ"), this.a);
			if (!this.e)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒸᓞᓝᓕᓘᓘᓔᒫᓞᓝᓝᓘᓗᓜᒻᓎᓜᓒᓣᓎ"), this.e);
			}
			if (this.a)
			{
				info.AddValue(global::a.a("ᒲᓜᒮᓗᓝᓒᓝᓢᒹᓊᓗᓎᓕ"), this.a);
			}
			if (this.a != TabAlignment.UseDefault)
			{
				info.AddValue(global::a.a("ᒽᓊᓋᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.a != TabDisplayMode.UseDefault)
			{
				info.AddValue(global::a.a("ᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"), this.a);
			}
			if (!this.d)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒸᓞᓝᓕᓘᓘᓔᒷᓊᓟᓒᓐᓊᓝᓘᓛᒬᓘᓗᓏᓒᓐᓞᓛᓎᒶᓎᓗᓞ"), this.d);
			}
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎᒸᓞᓝᓕᓘᓘᓔᒫᓞᓝᓝᓘᓗᓜ"), this.a);
			}
			if (this.b != -1)
			{
				info.AddValue(global::a.a("ᒼᓙᓕᓒᓝᓝᓎᓛᒼᓒᓣᓎ"), this.b);
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00013A12 File Offset: 0x00011C12
		JNSDL JNSI.GetPanelInfo(PanelDockState dockState)
		{
			if (dockState == base.j())
			{
				return base.aw();
			}
			return null;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00013A28 File Offset: 0x00011C28
		bool JNSI.OnPanelAdd(UIPanelBase panel, int index)
		{
			if (panel == this)
			{
				throw new ArgumentException(global::a.a("ᒹᓊᓗᓎᓕᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓙᓊᓛᓎᓗᓝᓎᓍᒉᓋᓢᒉᓒᓝᓜᓎᓕᓏᒉᓘᓛᒉᓋᓢᒉᓊᒉᓌᓑᓒᓕᓍᒉᓙᓊᓗᓎᓕᒗ"));
			}
			for (UIPanelGroup parentGroup = base.ParentGroup; parentGroup != null; parentGroup = parentGroup.ParentGroup)
			{
				if (parentGroup == panel)
				{
					throw new ArgumentException(global::a.a("ᒹᓊᓗᓎᓕᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓙᓊᓛᓎᓗᓝᓎᓍᒉᓋᓢᒉᓒᓝᓜᓎᓕᓏᒉᓘᓛᒉᓋᓢᒉᓊᒉᓌᓑᓒᓕᓍᒉᓙᓊᓗᓎᓕᒗ"));
				}
			}
			return true;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00013A74 File Offset: 0x00011C74
		void JNSI.OnPanelAdded(UIPanelBase panel)
		{
			if (this.k() && !UIPanelManager.l(panel))
			{
				UIPanelGroup uipanelGroup = (UIPanelGroup)panel;
				ArrayList arrayList = new ArrayList();
				foreach (object obj in ((IEnumerable)uipanelGroup.Panels))
				{
					UIPanelBase value = (UIPanelBase)obj;
					arrayList.Add(value);
				}
				foreach (object obj2 in arrayList)
				{
					UIPanelBase panel2 = (UIPanelBase)obj2;
					this.a.Add(panel2);
				}
				this.a.Remove(panel);
				return;
			}
			if (!this.StaticGroup)
			{
				bool? flag = null;
				foreach (object obj3 in ((IEnumerable)this.a))
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj3;
					if (uipanelBase != panel)
					{
						if (!uipanelBase.AutoHide)
						{
							flag = new bool?(false);
							break;
						}
						flag = new bool?(true);
					}
				}
				if (flag != null)
				{
					panel.AutoHide = flag.Value;
					panel.R();
					panel.Q();
				}
			}
			panel.b(this.DockState);
			base.aw().a().a(panel.Id, this.a.IndexOf(panel));
			base.X();
			if (base.PanelManager != null && this.AutoHide)
			{
				base.PanelManager.K();
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00013C44 File Offset: 0x00011E44
		bool JNSI.OnPanelMove(UIPanelBase panel, int index)
		{
			return true;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00013C47 File Offset: 0x00011E47
		void JNSI.OnPanelMoved(UIPanelBase panel)
		{
			base.aw().a().a(panel.Id, this.a.IndexOf(panel));
			base.X();
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00013C71 File Offset: 0x00011E71
		bool JNSI.OnPanelRemove(UIPanelBase panel)
		{
			return true;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00013C74 File Offset: 0x00011E74
		void JNSI.OnPanelRemoved(UIPanelBase panel)
		{
			this.a.a();
			if (panel == this.SelectedPanel)
			{
				this.SelectedPanel = null;
				this.a.a();
			}
			base.X();
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00013CA2 File Offset: 0x00011EA2
		UIPanelCollection JNSI.Panels
		{
			get
			{
				return this.Panels;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00013CAA File Offset: 0x00011EAA
		Guid JNSI.Id
		{
			get
			{
				return base.Id;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00013CB2 File Offset: 0x00011EB2
		UIPanelManager JNSI.PanelManager
		{
			get
			{
				return base.PanelManager;
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00013CBA File Offset: 0x00011EBA
		void JNSI.InvalidateLayout()
		{
			base.X();
		}

		// Token: 0x040000D7 RID: 215
		private const PanelGroupStyle _Deleted;

		// Token: 0x040000D8 RID: 216
		private new bool a;

		// Token: 0x040000D9 RID: 217
		private new UIPanelCollection a;

		// Token: 0x040000DA RID: 218
		internal new JNSK a;

		// Token: 0x040000DB RID: 219
		private new bool b;

		// Token: 0x040000DC RID: 220
		private new bool c;

		// Token: 0x040000DD RID: 221
		private new PanelGroupStyle a;

		// Token: 0x040000DE RID: 222
		private new int a;

		// Token: 0x040000DF RID: 223
		private bool d;

		// Token: 0x040000E0 RID: 224
		private new TabDisplayMode a;

		// Token: 0x040000E1 RID: 225
		private new TabAlignment a;

		// Token: 0x040000E2 RID: 226
		private bool e;

		// Token: 0x040000E3 RID: 227
		private new int b;

		// Token: 0x040000E4 RID: 228
		private new static readonly object a = new object();

		// Token: 0x040000E5 RID: 229
		private new static readonly object b = new object();
	}
}
