using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Dock.Internal;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200000C RID: 12
	[ToolboxItem(false)]
	[Designer(typeof(UIPanelBaseDesigner))]
	public abstract class UIPanelBase : Control, JNSV, IFormatStyleOwner, ISupportInitialize, JNSJ, ISupportVisualStyles
	{
		// Token: 0x06000220 RID: 544 RVA: 0x0000C8D8 File Offset: 0x0000AAD8
		protected void InitializeControl(Guid id)
		{
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			this.a = PanelTextAlignment.UseDefault;
			this.a = PanelImageAlignment.UseDefault;
			this.e = global::a.a("");
			this.a = id;
			this.a = new JNSDL(this);
			this.a.a(base.Size);
			this.a.b(true);
			this.b = new JNSDL(this);
			this.a = ActiveCaptionMode.UseDefault;
			this.a = CaptionDoubleClickAction.Default;
			this.i = InheritableBoolean.Default;
			this.a = PanelCaptionStyle.UseDefault;
			this.a = Color.Empty;
			this.b = InheritableBoolean.Default;
			this.c = InheritableBoolean.Default;
			this.b = Color.Empty;
			this.b = new UIFormatStyle(this);
			this.a = new UIFormatStyle(this);
			this.c = new UIFormatStyle(this);
			this.c = -1;
			this.a = InheritableBoolean.Default;
			this.d = false;
			this.g = InheritableBoolean.Default;
			this.h = InheritableBoolean.Default;
			this.e = InheritableBoolean.Default;
			this.f = InheritableBoolean.Default;
			base.Dock = System.Windows.Forms.DockStyle.Left;
			this.f = false;
			this.a = new Size(-1, -1);
			this.b = new Size(-1, -1);
			this.a = PanelDockState.Docked;
			this.a = -1;
			this.a = global::a.a("");
			this.a = null;
			this.a = null;
			this.b = -1;
			this.b = global::a.a("");
			this.b = null;
			this.b = null;
			this.a = PanelCaptionDisplayMode.UseDefault;
			this.a = new UIStateStyles(this);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.UserMouse, true);
			base.SetStyle(ControlStyles.Selectable, false);
			this.k = false;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000CAA8 File Offset: 0x0000ACA8
		void JNSJ.CancelSizing()
		{
			this.a(0, 0, true);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000CAB3 File Offset: 0x0000ACB3
		void JNSJ.EraseSizingBar()
		{
			this.x();
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000CABB File Offset: 0x0000ACBB
		bool JNSJ.AllowCancelDrag
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000CABE File Offset: 0x0000ACBE
		PanelDropInfo JNSV.GetDropInfo(UIPanelBase panel, Point screenPoint)
		{
			return this.a(panel, screenPoint);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
		internal PanelDropInfo a(UIPanelBase A_1, Point A_2)
		{
			if (A_1 == this)
			{
				return null;
			}
			if (A_1.Contains(this))
			{
				return null;
			}
			if (A_1 != this && this.U() && this.PanelManager != null)
			{
				Point point = base.PointToClient(A_2);
				if (this.a != null && this.PanelManager.DefaultTabGroupStyle != TabGroupStyle.None && this.a.a().Contains(point))
				{
					if (this.PanelManager.DockingStyleMode == DockingStyleMode.VS2005)
					{
						this.PanelManager.b(this);
					}
					return this.af();
				}
				if (this.PanelManager.DockingStyleMode == DockingStyleMode.VS2005)
				{
					PanelDropInfo panelDropInfo = new PanelDropInfo();
					if (this.DisplayRectangle.Contains(point))
					{
						this.PanelManager.b(this);
						return panelDropInfo;
					}
				}
				else
				{
					PanelDropInfo panelDropInfo = this.a(point);
					if (panelDropInfo != null)
					{
						return panelDropInfo;
					}
					panelDropInfo = new PanelDropInfo();
					if (this.b.Contains(point))
					{
						panelDropInfo.a = false;
						panelDropInfo.a = this.DockStyle;
						panelDropInfo.a = this.DockState;
						Size size = this.PanelManager.a(A_1, this.DockStyle, base.Size);
						Point point2 = Point.Empty;
						switch (this.DockStyle)
						{
						case PanelDockStyle.Left:
							point2 = new Point(base.Right, base.Top);
							break;
						case PanelDockStyle.Top:
							point2 = new Point(base.Left, base.Bottom);
							break;
						case PanelDockStyle.Bottom:
							point2 = new Point(base.Left, base.Top - size.Height);
							break;
						case PanelDockStyle.Right:
							point2 = new Point(base.Left - size.Width, base.Top);
							break;
						}
						Control control = JNSBD.b(this);
						if (control != null)
						{
							point2 = control.PointToScreen(point2);
						}
						else
						{
							point2 = base.PointToScreen(point2);
						}
						panelDropInfo.a = new Rectangle(point2, size);
						int num = -1;
						if (A_1.y() && A_1.DockState == PanelDockState.Docked)
						{
							num = A_1.a.Panels.IndexOf(A_1);
						}
						panelDropInfo.a = this.a.Panels.IndexOf(this) + 1;
						if (num != -1 && num < panelDropInfo.a)
						{
							panelDropInfo.a--;
						}
						return panelDropInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000CCFF File Offset: 0x0000AEFF
		void IFormatStyleOwner.PropertyChange()
		{
			this.RefreshLayout();
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000CD07 File Offset: 0x0000AF07
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000CD0A File Offset: 0x0000AF0A
		void ISupportInitialize.BeginInit()
		{
			if (!this.g)
			{
				this.g = true;
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000CD1B File Offset: 0x0000AF1B
		void ISupportInitialize.EndInit()
		{
			if (this.g)
			{
				this.g = false;
				this.ao();
				this.OnEndInitialize();
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000CD38 File Offset: 0x0000AF38
		// (set) Token: 0x0600022B RID: 555 RVA: 0x0000CD40 File Offset: 0x0000AF40
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return this.c();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0000CD49 File Offset: 0x0000AF49
		// (set) Token: 0x0600022D RID: 557 RVA: 0x0000CD51 File Offset: 0x0000AF51
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
		{
			get
			{
				return this.b();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000CD5A File Offset: 0x0000AF5A
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000CD62 File Offset: 0x0000AF62
		[Description("Determines which action is executed when the user double clicks the caption bar.")]
		[DefaultValue(CaptionDoubleClickAction.Default)]
		public CaptionDoubleClickAction CaptionDoubleClickAction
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000CD6B File Offset: 0x0000AF6B
		// (set) Token: 0x06000231 RID: 561 RVA: 0x0000CD73 File Offset: 0x0000AF73
		[DefaultValue(InheritableBoolean.Default)]
		[Localizable(false)]
		[Description("Indicates whether the caption bar is shown.")]
		[Category("Caption")]
		public InheritableBoolean CaptionVisible
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.RefreshLayout();
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000CDA8 File Offset: 0x0000AFA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Settings used to draw the caption bar")]
		[Category("Caption Format Settings")]
		public UIFormatStyle CaptionFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000233 RID: 563 RVA: 0x0000CDB0 File Offset: 0x0000AFB0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Caption Format Settings")]
		[Description("Settings used to draw the info text in the caption bar")]
		public UIFormatStyle InfoTextFormatStyle
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000CDB8 File Offset: 0x0000AFB8
		[Category("Caption Format Settings")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Settings used to draw the caption bar when the panel is active.")]
		public UIFormatStyle ActiveCaptionFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0000CDC0 File Offset: 0x0000AFC0
		// (set) Token: 0x06000236 RID: 566 RVA: 0x0000CDC8 File Offset: 0x0000AFC8
		[Category("Panel Borders")]
		[Description("Indicates the border color of a panel.")]
		public Color BorderPanelColor
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!this.a.Equals(value))
				{
					this.a = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000CDF1 File Offset: 0x0000AFF1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBorderPanelColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000CE01 File Offset: 0x0000B001
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBorderPanelColor()
		{
			this.BorderPanelColor = Color.Empty;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0000CE0E File Offset: 0x0000B00E
		// (set) Token: 0x0600023A RID: 570 RVA: 0x0000CE18 File Offset: 0x0000B018
		[Localizable(false)]
		[Category("Caption")]
		[DefaultValue(TabDisplayMode.UseDefault)]
		[Description("Determines how the tab, representing the panel in an AutoHideStrip, is displayed.")]
		public TabDisplayMode AutoHideTabDisplay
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
					if (this.e && this.PanelManager != null)
					{
						this.PanelManager.K();
					}
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000CE6D File Offset: 0x0000B06D
		// (set) Token: 0x0600023C RID: 572 RVA: 0x0000CE94 File Offset: 0x0000B094
		[Description("Determines whether the control is docked or floating.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(false)]
		public virtual PanelDockState DockState
		{
			get
			{
				if (this.ParentGroup == null || this.h)
				{
					return this.a;
				}
				return this.ParentGroup.DockState;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelDockState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == this.DockState)
				{
					return;
				}
				if (this.ParentGroup != null && !this.g)
				{
					throw new InvalidOperationException(global::a.a("ᒭᓘᓌᓔᒼᓝᓊᓝᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓌᓑᓊᓗᓐᓎᓍᒉᓒᓗᒉᓊᒉᓙᓊᓗᓎᓕᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓊᒉᒰᓛᓘᓞᓙᒗ"));
				}
				if (this.a != value)
				{
					PanelDockState a_ = this.a;
					this.c(value);
					if (this.PanelManager != null)
					{
						this.PanelManager.a(this.Id, a_, this.a);
					}
					this.m();
				}
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000CF25 File Offset: 0x0000B125
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDockState()
		{
			return this.ParentGroup != null && this.a != PanelDockState.Docked;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000CF3D File Offset: 0x0000B13D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDockState()
		{
			if (this.ParentGroup == null)
			{
				this.DockState = PanelDockState.Docked;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000CF4E File Offset: 0x0000B14E
		[Browsable(false)]
		public int PreferredCaptionHeight
		{
			get
			{
				return this.Y();
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000CF56 File Offset: 0x0000B156
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000CF5E File Offset: 0x0000B15E
		[Localizable(true)]
		[DefaultValue(-1)]
		[Description("The height of the caption bar in a panel or -1 to use the default height.")]
		[Category("Caption")]
		public int CaptionHeight
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒱᓎᓒᓐᓑᓝᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒙᒉᓘᓛᒉᓞᓜᓎᒉᒖᒚᒉᓝᓘᒉᓞᓜᓎᒉᓝᓑᓎᒉᓍᓎᓏᓊᓞᓕᓝᒉᒹᓊᓗᓎᓕᒬᓊᓙᓝᓒᓘᓗᒼᓒᓣᓎᒗ"));
				}
				if (this.c != value)
				{
					this.c = value;
					this.RefreshLayout();
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000CF8A File Offset: 0x0000B18A
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000CF92 File Offset: 0x0000B192
		[Description("Determines when the panel should paint its caption bar using the active caption style.")]
		[Localizable(false)]
		[DefaultValue(ActiveCaptionMode.UseDefault)]
		public ActiveCaptionMode ActiveCaptionMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ActiveCaptionMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.RefreshLayout();
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000CFC7 File Offset: 0x0000B1C7
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000CFD0 File Offset: 0x0000B1D0
		[Browsable(false)]
		[Localizable(false)]
		[Obsolete("This property is obsolete. Use ActiveCaptionMode property instead.")]
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Determines whether the panels should use the ActiveCaptionFormatStyle to draw the caption bar when it is active.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public InheritableBoolean UseActiveCaptionStyle
		{
			get
			{
				return this.i;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.i != value)
				{
					this.i = value;
					if (value == InheritableBoolean.True)
					{
						this.ActiveCaptionMode = ActiveCaptionMode.PanelFocus;
						return;
					}
					if (value == InheritableBoolean.False)
					{
						this.ActiveCaptionMode = ActiveCaptionMode.Never;
						return;
					}
					this.ActiveCaptionMode = ActiveCaptionMode.UseDefault;
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000D029 File Offset: 0x0000B229
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000D031 File Offset: 0x0000B231
		[Description("Determines whether the panel can be resized.")]
		[DefaultValue(InheritableBoolean.Default)]
		[Localizable(false)]
		public InheritableBoolean AllowResize
		{
			get
			{
				return this.d;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.d = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000D057 File Offset: 0x0000B257
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000D05F File Offset: 0x0000B25F
		[Category("Caption Format Settings")]
		[DefaultValue(PanelCaptionStyle.UseDefault)]
		[Description("Determines which predefined style will be used to draw the background of the caption bar.")]
		[Localizable(false)]
		public PanelCaptionStyle CaptionStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelCaptionStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.X();
				}
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000D094 File Offset: 0x0000B294
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFloatingLocation()
		{
			return this.b.a() == this.b && this.FloatingLocation != new Point(-1, -1);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000D0BD File Offset: 0x0000B2BD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFloatingLocation()
		{
			this.FloatingLocation = new Point(-1, -1);
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000D0CC File Offset: 0x0000B2CC
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000D0D4 File Offset: 0x0000B2D4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Guid Id
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == Guid.Empty)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᒲᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓗᒉᓎᓖᓙᓝᓢᒉᒰᓞᓒᓍᒗ"));
				}
				if (this.a != value)
				{
					this.a = value;
					this.a.a(this.a);
					this.b.a(this.a);
				}
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000D135 File Offset: 0x0000B335
		internal void a(Guid A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0000D14C File Offset: 0x0000B34C
		[Browsable(false)]
		public bool IsActive
		{
			get
			{
				return (!this.c || !(this is UIPanelGroup) || ((UIPanelGroup)this).Panels.Count <= 0) && this.c;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000D179 File Offset: 0x0000B379
		[Browsable(false)]
		public UIFloatingWindow FloatingWindow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000D181 File Offset: 0x0000B381
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0000D189 File Offset: 0x0000B389
		[Localizable(false)]
		[Description("Determines whether users can drop other panels over the control to create new panel groups.")]
		public InheritableBoolean AllowPanelDrop
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
				}
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000D19B File Offset: 0x0000B39B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAllowPanelDrop()
		{
			return this.f != InheritableBoolean.Default;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000D1A9 File Offset: 0x0000B3A9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAllowPanelDrop()
		{
			this.AllowPanelDrop = InheritableBoolean.Default;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000D1B2 File Offset: 0x0000B3B2
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000D1BC File Offset: 0x0000B3BC
		[Localizable(false)]
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Determines whether the panel can be dragged to change its DockStyle or to create groups with other panels.")]
		public InheritableBoolean AllowPanelDrag
		{
			get
			{
				return this.e;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.e != value)
				{
					this.e = value;
					this.X();
					if (this.ParentGroup != null)
					{
						this.ParentGroup.X();
					}
				}
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000D20F File Offset: 0x0000B40F
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000D217 File Offset: 0x0000B417
		[Localizable(false)]
		[Description("Indicates whether the auto hide button is visible.")]
		[DefaultValue(InheritableBoolean.Default)]
		[Category("Caption")]
		public InheritableBoolean AutoHideButtonVisible
		{
			get
			{
				return this.h;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.h != value)
				{
					this.h = value;
					this.RefreshLayout();
				}
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000D24C File Offset: 0x0000B44C
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000D254 File Offset: 0x0000B454
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Indicates whether the close button is visible.")]
		[Category("Caption")]
		[Localizable(false)]
		public InheritableBoolean CloseButtonVisible
		{
			get
			{
				return this.g;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.g != value)
				{
					this.g = value;
					this.X();
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000D289 File Offset: 0x0000B489
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public UIPanelManager PanelManager
		{
			get
			{
				if (this.a != null)
				{
					return this.a;
				}
				if (this.a == null)
				{
					return null;
				}
				return this.a.PanelManager;
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000D2AF File Offset: 0x0000B4AF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializePanelManager()
		{
			return this.ParentGroup == null && this.PanelManager != null;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000D2C7 File Offset: 0x0000B4C7
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000D2E4 File Offset: 0x0000B4E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public UIPanelGroup ParentGroup
		{
			get
			{
				if (this.a is UIPanelGroup)
				{
					return (UIPanelGroup)this.a;
				}
				return null;
			}
			set
			{
				if (value != this.ParentGroup)
				{
					UIPanelManager panelManager = this.PanelManager;
					if (this.ParentGroup != null)
					{
						this.ParentGroup.Panels.Remove(this);
					}
					if (value != null)
					{
						value.Panels.Add(this);
						return;
					}
					panelManager.Panels.Add(this);
				}
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000D336 File Offset: 0x0000B536
		protected virtual void OnParentGroupChanged()
		{
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000D338 File Offset: 0x0000B538
		// (set) Token: 0x06000261 RID: 609 RVA: 0x0000D340 File Offset: 0x0000B540
		[Category("Panel Borders")]
		[Description("Indicates whether the panel is drawn with a border around it.")]
		[DefaultValue(InheritableBoolean.Default)]
		[Localizable(false)]
		public InheritableBoolean BorderPanel
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.b != value)
				{
					this.b = value;
					this.X();
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000D375 File Offset: 0x0000B575
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000D380 File Offset: 0x0000B580
		[DefaultValue(null)]
		public UIPanelCaptionContainer ContainerCaptionControl
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					this.ContainerCaption = false;
				}
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.ab();
					}
					this.a = value;
					if (this.a != null)
					{
						if (this.a.Panel != this)
						{
							this.a.Panel = this;
						}
						this.a.MouseDown += this.c;
						this.a.MouseUp += this.b;
						this.a.MouseMove += this.a;
						this.a.DoubleClick += this.b;
						this.a.MouseLeave += this.a;
						this.Controls.Add(this.a);
					}
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000D461 File Offset: 0x0000B661
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000D469 File Offset: 0x0000B669
		[DefaultValue(false)]
		[Description("Indicates whether the caption of the panel should act as a container for other controls.")]
		public bool ContainerCaption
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
					this.RefreshLayout();
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000D481 File Offset: 0x0000B681
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000D489 File Offset: 0x0000B689
		[Description("Determines what is displayed in the caption bar.")]
		[DefaultValue(PanelCaptionDisplayMode.UseDefault)]
		[Localizable(false)]
		[Category("Caption")]
		public PanelCaptionDisplayMode CaptionDisplayMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelCaptionDisplayMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.X();
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000D4BE File Offset: 0x0000B6BE
		[Description("The UIStateStyles that holds the format styles used to draw the tab representing the panel in their different states.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIStateStyles TabStateStyles
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000D4C6 File Offset: 0x0000B6C6
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0000D4CE File Offset: 0x0000B6CE
		[Localizable(true)]
		[DefaultValue(null)]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[Category("Image")]
		[Description("The image that is displayed on the panel caption.")]
		public Image Image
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
					if (this.ParentGroup != null)
					{
						this.ParentGroup.X();
					}
					this.X();
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000D4F9 File Offset: 0x0000B6F9
		// (set) Token: 0x0600026C RID: 620 RVA: 0x0000D501 File Offset: 0x0000B701
		[Description("The index of the image in the image list displayed on the panel.")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Category("Image")]
		[Localizable(true)]
		public int ImageIndex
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
					this.a = global::a.a("");
					if (this.ParentGroup != null)
					{
						this.ParentGroup.X();
					}
					this.X();
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000D53C File Offset: 0x0000B73C
		// (set) Token: 0x0600026E RID: 622 RVA: 0x0000D544 File Offset: 0x0000B744
		[Description("The key accessor for the image in the ImageList displayed on the panel.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Category("Image")]
		[Localizable(true)]
		[DefaultValue("")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		public string ImageKey
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.a != value)
				{
					this.a = value;
					this.a = -1;
					if (this.ParentGroup != null)
					{
						this.ParentGroup.X();
					}
					this.X();
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000D595 File Offset: 0x0000B795
		// (set) Token: 0x06000270 RID: 624 RVA: 0x0000D59D File Offset: 0x0000B79D
		[Localizable(true)]
		[Category("Image")]
		[Description("The Icon that is displayed on the panel.")]
		[DefaultValue(null)]
		public Icon Icon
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
					if (this.ParentGroup != null)
					{
						this.ParentGroup.X();
					}
					this.X();
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000D5C8 File Offset: 0x0000B7C8
		// (set) Token: 0x06000272 RID: 626 RVA: 0x0000D5D0 File Offset: 0x0000B7D0
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Localizable(true)]
		[Category("Tab Image in Outlook Navigator")]
		[Description("The image that is displayed on the button representing the panel in an OutlookNavigator group.")]
		public Image LargeImage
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
					if (this.ParentGroup != null)
					{
						this.ParentGroup.X();
					}
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000D5F5 File Offset: 0x0000B7F5
		// (set) Token: 0x06000274 RID: 628 RVA: 0x0000D5FD File Offset: 0x0000B7FD
		[Description("The icon that is displayed on the button representing the panel in an OutlookNavigator group.")]
		[Category("Tab Image in Outlook Navigator")]
		[DefaultValue(null)]
		[Localizable(true)]
		public Icon LargeIcon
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
					if (this.ParentGroup != null)
					{
						this.ParentGroup.X();
					}
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000275 RID: 629 RVA: 0x0000D622 File Offset: 0x0000B822
		// (set) Token: 0x06000276 RID: 630 RVA: 0x0000D62A File Offset: 0x0000B82A
		[Editor(typeof(LargeImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Category("Tab Image in Outlook Navigator")]
		[Localizable(true)]
		[Description("The index of the image in the image list that is displayed on the button representing the panel in an OutlookNavigator group.")]
		public int LargeImageIndex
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
					this.b = global::a.a("");
					if (this.ParentGroup != null)
					{
						this.ParentGroup.X();
					}
				}
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000277 RID: 631 RVA: 0x0000D65F File Offset: 0x0000B85F
		// (set) Token: 0x06000278 RID: 632 RVA: 0x0000D667 File Offset: 0x0000B867
		[Editor(typeof(LargeImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Description("The key accessor for the image in the ImageList displayed on the button representing the panel in an OutlookNavigator group.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Category("Tab Image in Outlook Navigator")]
		[Localizable(true)]
		public string LargeImageKey
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.b != value)
				{
					this.b = value;
					this.b = -1;
					if (this.ParentGroup != null)
					{
						this.ParentGroup.X();
					}
				}
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000D6A8 File Offset: 0x0000B8A8
		public void DockPanel()
		{
			if (this.DockState == PanelDockState.Floating && this.ParentGroup != null && this.ParentGroup.StaticGroup)
			{
				throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᒭᓘᓌᓔᒉᓊᒉᓙᓊᓗᓎᓕᒉᓝᓑᓊᓝᒉᓒᓜᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓊᓗᒉᒪᓌᓝᒪᓜᒼᓒᓗᓐᓕᓎᒹᓊᓗᓎᓕᒉᓐᓛᓘᓞᓙᒗ"));
			}
			UIPanelManager panelManager = this.PanelManager;
			this.z();
			if (panelManager != null)
			{
				panelManager.U();
				panelManager.S();
			}
			if (JNSBD.b(this) != null)
			{
				this.Activate();
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000D710 File Offset: 0x0000B910
		public void UndockPanel()
		{
			if (this.DockState == PanelDockState.Docked && this.ParentGroup != null && this.ParentGroup.StaticGroup)
			{
				throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᒾᓗᓍᓘᓌᓔᒉᓊᒉᓙᓊᓗᓎᓕᒉᓝᓑᓊᓝᒉᓒᓜᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓊᓗᒉᒪᓌᓝᒪᓜᒼᓒᓗᓐᓕᓎᒹᓊᓗᓎᓕᒉᓐᓛᓘᓞᓙᒗ"));
			}
			this.B();
			this.PanelManager.U();
			this.Activate();
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000D761 File Offset: 0x0000B961
		public UIPanelGroup CreateGroup(PanelGroupStyle groupStyle, UIPanelBase panelToGroupWith)
		{
			if (panelToGroupWith == null)
			{
				throw new ArgumentNullException(global::a.a("ᓙᓊᓗᓎᓕᒽᓘᒰᓛᓘᓞᓙᓀᓒᓝᓑ"));
			}
			return this.a(groupStyle, panelToGroupWith, 1);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000D780 File Offset: 0x0000B980
		public virtual void Activate()
		{
			if (this.Closed)
			{
				return;
			}
			if (this.ParentGroup != null)
			{
				this.ParentGroup.SelectedPanel = this;
			}
			if (this.a != null)
			{
				this.a.Invalidate();
			}
			if (this.a() != null)
			{
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					this.a().Activate();
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			if (this.f() != null && this.r())
			{
				this.f().a(this, true);
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000D814 File Offset: 0x0000BA14
		private UIFloatingWindow a()
		{
			if (this.ParentGroup != null)
			{
				return this.ParentGroup.a();
			}
			return this.a;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000D830 File Offset: 0x0000BA30
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000D844 File Offset: 0x0000BA44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Description("Specifies to which edge of the container control a panel is docked to.")]
		[Localizable(false)]
		public PanelDockStyle DockStyle
		{
			get
			{
				return this.a.a().a();
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelDockStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.ParentGroup != null)
				{
					throw new InvalidOperationException(global::a.a("ᒭᓘᓌᓔᒼᓝᓢᓕᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓙᓊᓗᓎᓕᓜᒉᓝᓑᓊᓝᒉᓊᓛᓎᒉᓙᓊᓛᓝᒉᓘᓏᒉᓊᒉᓐᓛᓘᓞᓙᒗᑳᑶᒼᓎᓝᒉᓝᓑᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓒᓗᒉᓝᓑᓎᒉᓙᓊᓗᓎᓕᒉᓐᓛᓘᓞᓙᒉᓒᓗᓜᓝᓎᓊᓍᒗ"));
				}
				if (!this.a(value))
				{
					return;
				}
				if (this.DockStyle != value)
				{
					if (this.PanelManager != null && !this.k)
					{
						this.a.b(((JNSI)this.PanelManager).GetPanelInfo(PanelDockState.Docked));
					}
					this.aw().a(value);
					this.OnDockStyleChanged();
					if (this.PanelManager != null)
					{
						this.PanelManager.j(this);
					}
				}
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000D8E6 File Offset: 0x0000BAE6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDockStyle()
		{
			return this.ParentGroup == null && this.DockStyle != PanelDockStyle.Left;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000D8FE File Offset: 0x0000BAFE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDockStyle()
		{
			if (this.ParentGroup == null)
			{
				this.DockStyle = PanelDockStyle.Left;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000D90F File Offset: 0x0000BB0F
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000D918 File Offset: 0x0000BB18
		[Description("Determines whether the panel should automatically hide itself when it is not activated.")]
		[DefaultValue(false)]
		[Localizable(true)]
		public virtual bool AutoHide
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value && this.ParentGroup != null && this.ParentGroup.StaticGroup)
				{
					throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓜᓎᓝᒉᒪᓞᓝᓘᒱᓒᓍᓎᒉᓒᓗᒉᓊᒉᓙᓊᓗᓎᓕᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓊᓗᒉᒪᓌᓝᓜᒪᓜᒼᓒᓗᓐᓕᓎᒹᓊᓗᓎᓕᒉᒰᓛᓘᓞᓙᒗ"));
				}
				if (value != this.AutoHide)
				{
					if (!this.W())
					{
						return;
					}
					this.e = value;
					if (this.PanelManager != null)
					{
						this.PanelManager.h(this);
					}
					this.OnAutoHideChanged();
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000D980 File Offset: 0x0000BB80
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000D990 File Offset: 0x0000BB90
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool AutoHideActive
		{
			get
			{
				return this.a != null;
			}
			set
			{
				if (this.r())
				{
					if (value)
					{
						if (this.f() != null)
						{
							this.f().a(this, false);
							return;
						}
					}
					else
					{
						if (this.f() != null)
						{
							this.f().e();
							return;
						}
						if (this.a != null)
						{
							this.a.a(true);
						}
					}
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000D9E6 File Offset: 0x0000BBE6
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0000D9EE File Offset: 0x0000BBEE
		[DefaultValue(false)]
		[Localizable(true)]
		[Description("Determines whether the panel is visible.")]
		public virtual bool Closed
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value != this.Closed)
				{
					if (!this.V())
					{
						return;
					}
					this.f = value;
					this.OnClosedChanged();
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000DA0F File Offset: 0x0000BC0F
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0000DA18 File Offset: 0x0000BC18
		[Localizable(true)]
		[Description("The maximum size the panel can be resized to.")]
		public new Size MaximumSize
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value.Height < -1 || value.Width < -1)
				{
					throw new ArgumentException(global::a.a("ᒶᓊᓡᓒᓖᓞᓖᒉᒼᓒᓣᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒙᒗᒉᓘᓛᒉᒖᒚᒉᓝᓘᒉᓞᓜᓎᒉᓝᓑᓎᒉᓍᓎᓏᓊᓞᓕᓝᒉᓖᓊᓡᓒᓖᓞᓖᒉᓜᓒᓣᓎᒗ"));
				}
				if (this.b != value)
				{
					this.b = value;
					this.S();
				}
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000DA64 File Offset: 0x0000BC64
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMaximumSize()
		{
			this.MaximumSize = new Size(-1, -1);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000DA73 File Offset: 0x0000BC73
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMaximumSize()
		{
			return this.b != new Size(-1, -1);
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000DA87 File Offset: 0x0000BC87
		// (set) Token: 0x0600028D RID: 653 RVA: 0x0000DA90 File Offset: 0x0000BC90
		[Localizable(true)]
		[Description("The minimum size the panel can be resized to.")]
		public new Size MinimumSize
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value.Height < -1 || value.Width < -1)
				{
					throw new ArgumentException(global::a.a("ᒶᓒᓗᓒᓖᓞᓖᒉᒼᓒᓣᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒙᒗᒉᓘᓛᒉᒖᒚᒉᓝᓘᒉᓞᓜᓎᒉᓝᓑᓎᒉᓍᓎᓏᓊᓞᓕᓝᒉᓖᓒᓗᓒᓖᓞᓖᒉᒑᓝᓑᓎᒉᓜᓒᓣᓎᒉᓘᓏᒉᓝᓑᓎᒉᓙᓊᓗᓎᓕᒉᓌᓊᓙᓝᓒᓘᓗᒒᒗ"));
				}
				if (this.a != value)
				{
					this.a = value;
					this.S();
				}
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000DADC File Offset: 0x0000BCDC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMinimumSize()
		{
			this.a = new Size(-1, -1);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000DAEB File Offset: 0x0000BCEB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMinimumSize()
		{
			return this.a != new Size(-1, -1);
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000DAFF File Offset: 0x0000BCFF
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0000DB07 File Offset: 0x0000BD07
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000DB10 File Offset: 0x0000BD10
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0000DB18 File Offset: 0x0000BD18
		[DefaultValue(InheritableBoolean.Default)]
		[Localizable(false)]
		[Description("Indicates whether the caption is drawn with a border around it.")]
		[Category("Panel Borders")]
		public InheritableBoolean BorderCaption
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.c != value)
				{
					this.c = value;
					this.RefreshLayout();
				}
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000DB4D File Offset: 0x0000BD4D
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0000DB55 File Offset: 0x0000BD55
		[Category("Panel Borders")]
		[Description("Indicates the border color of the caption bar.")]
		public Color BorderCaptionColor
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!this.b.Equals(value))
				{
					this.b = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000DB7E File Offset: 0x0000BD7E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBorderCaptionColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000DB8E File Offset: 0x0000BD8E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBorderCaptionColor()
		{
			this.BorderCaptionColor = Color.Empty;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000DB9B File Offset: 0x0000BD9B
		internal VisualStyleManager b()
		{
			if (this.PanelManager != null)
			{
				return this.PanelManager.VisualStyleManager;
			}
			return null;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000DBB2 File Offset: 0x0000BDB2
		internal void a(VisualStyleManager A_1)
		{
			if (this.PanelManager != null)
			{
				this.PanelManager.VisualStyleManager = A_1;
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000DBC8 File Offset: 0x0000BDC8
		internal string c()
		{
			return this.d;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000DBD0 File Offset: 0x0000BDD0
		internal void a(string A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				if (this.PanelManager != null)
				{
					this.PanelManager.ColorScheme = A_1;
				}
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000DBFB File Offset: 0x0000BDFB
		internal JanusColorScheme d()
		{
			if (this.PanelManager != null)
			{
				return this.PanelManager.v();
			}
			return null;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000DC12 File Offset: 0x0000BE12
		internal bool e()
		{
			return this.b;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000DC1A File Offset: 0x0000BE1A
		internal void a(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000DC23 File Offset: 0x0000BE23
		internal UIAutoHideStrip f()
		{
			if (this.ParentGroup != null && this.ParentGroup.StaticGroup && this.ParentGroup.k())
			{
				return this.ParentGroup.f();
			}
			return this.a;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000DC59 File Offset: 0x0000BE59
		internal void a(UIAutoHideStrip A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000DC64 File Offset: 0x0000BE64
		private UIFormatStyle a(bool A_1, bool A_2, bool A_3, bool A_4)
		{
			if (A_4)
			{
				return this.a.DisabledFormatStyle;
			}
			if (A_3)
			{
				return this.a.PressedFormatStyle;
			}
			if (A_2)
			{
				return this.a.SelectedFormatStyle;
			}
			if (A_1)
			{
				return this.a.HotFormatStyle;
			}
			return this.a.FormatStyle;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000DCBC File Offset: 0x0000BEBC
		internal bool g()
		{
			ActiveCaptionMode activeCaptionMode = this.ActiveCaptionMode;
			if (activeCaptionMode == ActiveCaptionMode.UseDefault)
			{
				if (this.PanelManager != null)
				{
					activeCaptionMode = this.PanelManager.DefaultPanelSettings.ActiveCaptionMode;
				}
				else
				{
					activeCaptionMode = ActiveCaptionMode.PanelFocus;
				}
			}
			if (activeCaptionMode == ActiveCaptionMode.PanelFocus)
			{
				return base.ContainsFocus;
			}
			return activeCaptionMode == ActiveCaptionMode.ContainerCaptionFocus && this.a != null && this.a.ContainsFocus;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000DD14 File Offset: 0x0000BF14
		internal PanelCaptionStyle h()
		{
			if (this.a != PanelCaptionStyle.UseDefault)
			{
				return this.a;
			}
			if (this.PanelManager != null)
			{
				return this.PanelManager.DefaultPanelSettings.CaptionStyle;
			}
			return PanelCaptionStyle.Standard;
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000DD3F File Offset: 0x0000BF3F
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000DD47 File Offset: 0x0000BF47
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓜᓎᓝᒉᒭᓘᓌᓔᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓍᓒᓛᓎᓌᓝᓕᓢᒉᓒᓗᒉᓊᒉᓙᓊᓗᓎᓕᒗᑳᑶᒾᓜᓎᒉᒭᓘᓌᓔᒼᓝᓢᓕᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓒᓗᓜᓝᓎᓊᓍᒗ"));
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000DD58 File Offset: 0x0000BF58
		protected override void OnDockChanged(EventArgs e)
		{
			if (!this.a)
			{
				this.M();
				return;
			}
			base.OnDockChanged(e);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000DD70 File Offset: 0x0000BF70
		internal DockStyle i()
		{
			return base.Dock;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000DD78 File Offset: 0x0000BF78
		internal void a(DockStyle A_1)
		{
			if (base.Dock != A_1)
			{
				this.a = true;
				base.Dock = A_1;
				this.a = false;
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000DD98 File Offset: 0x0000BF98
		internal PanelDockState j()
		{
			return this.a;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000DDA0 File Offset: 0x0000BFA0
		internal void a(PanelDockState A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000DDAC File Offset: 0x0000BFAC
		internal void k()
		{
			if (this.a != null)
			{
				UIFloatingWindow uifloatingWindow = this.a;
				uifloatingWindow.a(null);
				uifloatingWindow.Close();
				uifloatingWindow.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000DDE2 File Offset: 0x0000BFE2
		private void l()
		{
			if (this.PanelManager != null && this.a == null)
			{
				this.a = new UIFloatingWindow(this.PanelManager, this);
				this.a.a();
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000DE14 File Offset: 0x0000C014
		private void m()
		{
			if (this is JNSI)
			{
				JNSI jnsi = (JNSI)this;
				foreach (object obj in ((IEnumerable)jnsi.Panels))
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					uipanelBase.b(this.a);
				}
			}
			this.L();
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000DE88 File Offset: 0x0000C088
		internal void b(PanelDockState A_1)
		{
			if (this.DockState != A_1)
			{
				this.a = A_1;
				this.m();
				return;
			}
			this.a = A_1;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000DEA8 File Offset: 0x0000C0A8
		internal void c(PanelDockState A_1)
		{
			this.a = A_1;
			if (this.PanelManager != null && this.aw().b() == null)
			{
				this.aw().b(((JNSI)this.PanelManager).GetPanelInfo(this.a));
			}
			this.a.b(A_1 == PanelDockState.Docked);
			this.b.b(A_1 == PanelDockState.Floating);
			if (this is JNSI)
			{
				UIPanelCollection panels = ((JNSI)this).Panels;
				foreach (object obj in ((IEnumerable)panels))
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					uipanelBase.c(A_1);
				}
			}
			if (this.PanelManager != null)
			{
				this.h = true;
				this.PanelManager.k(this);
				this.h = false;
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000DF88 File Offset: 0x0000C188
		private Control a(Control A_1)
		{
			if (!(A_1 is ContainerControl))
			{
				return A_1;
			}
			ContainerControl containerControl = (ContainerControl)A_1;
			if (containerControl.ActiveControl != null)
			{
				return this.a(containerControl.ActiveControl);
			}
			return containerControl;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000DFBC File Offset: 0x0000C1BC
		internal void b(Control A_1)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (A_1 != base.Parent)
				{
					Form form = base.FindForm();
					if (form != null && (form.ActiveControl == this || base.Contains(this.a(form.ActiveControl))))
					{
						if (this.PanelManager != null && this.PanelManager.ContainerControl != null)
						{
							if (this.PanelManager.ContainerControl.FindForm() == form)
							{
								if (form.IsMdiChild && form.ActiveMdiChild != null)
								{
									form.ActiveMdiChild.Focus();
								}
								else
								{
									this.PanelManager.V();
								}
							}
						}
						else if (form is UIFloatingWindow)
						{
							form.Focus();
						}
						else if (base.Parent != null)
						{
							base.Parent.Focus();
						}
					}
					base.Parent = A_1;
				}
			}
			catch
			{
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000E0B4 File Offset: 0x0000C2B4
		protected override void Select(bool directed, bool forward)
		{
			if (directed)
			{
				base.SelectNextControl(null, forward, true, true, false);
				return;
			}
			if (!base.SelectNextControl(null, true, true, true, false))
			{
				base.Focus();
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000E0DA File Offset: 0x0000C2DA
		internal CaptionDoubleClickAction n()
		{
			if (this.a != CaptionDoubleClickAction.Default)
			{
				return this.a;
			}
			if (this.PanelManager != null)
			{
				return this.PanelManager.DefaultPanelSettings.CaptionDoubleClickAction;
			}
			return CaptionDoubleClickAction.ToggleDockState;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000E105 File Offset: 0x0000C305
		internal TabDisplayMode o()
		{
			if (this.a != TabDisplayMode.UseDefault)
			{
				return this.a;
			}
			if (this.PanelManager != null)
			{
				return this.PanelManager.DefaultPanelSettings.AutoHideTabDisplay;
			}
			return TabDisplayMode.ImageAndTextOnSelected;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000E130 File Offset: 0x0000C330
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && !base.IsDisposed && !base.DesignMode && this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				if (this.a != null)
				{
					this.ab();
					if (this.a != null)
					{
						this.a.Dispose();
						this.a = null;
					}
				}
				base.Dispose(disposing);
				this.DestroyHandle();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000E1B4 File Offset: 0x0000C3B4
		internal bool p()
		{
			if (this.c == InheritableBoolean.Default)
			{
				if (this.PanelManager != null)
				{
					return this.PanelManager.DefaultPanelSettings.BorderCaption;
				}
			}
			else if (this.c == InheritableBoolean.False)
			{
				return false;
			}
			return true;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000E1E3 File Offset: 0x0000C3E3
		internal Color q()
		{
			if (!this.b.IsEmpty)
			{
				return this.b;
			}
			if (this.PanelManager != null)
			{
				return this.PanelManager.DefaultPanelSettings.BorderCaptionColor;
			}
			return JNSBD.a(ColorName.ControlDark, this.d());
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000E21E File Offset: 0x0000C41E
		internal bool r()
		{
			if (this.ParentGroup != null && this.ParentGroup.k() && this.ParentGroup.StaticGroup)
			{
				return this.ParentGroup.r();
			}
			return this.AutoHide;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000E254 File Offset: 0x0000C454
		internal int s()
		{
			if (this.PanelManager != null && this.PanelManager.VisualStyle == PanelVisualStyle.Office2003)
			{
				return 3;
			}
			return 1;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000E26F File Offset: 0x0000C46F
		internal int t()
		{
			if (this.PanelManager != null && this.PanelManager.VisualStyle == PanelVisualStyle.Office2003)
			{
				return 4;
			}
			return 2;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000E28A File Offset: 0x0000C48A
		internal bool u()
		{
			return base.DesignMode;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000E294 File Offset: 0x0000C494
		internal void a(UIPanelGroup A_1, PanelDockState A_2, PanelDockStyle A_3)
		{
			if (A_1 == null)
			{
				this.ac();
				if (this.a != A_2)
				{
					PanelDockState panelDockState = this.a;
					this.a = A_2;
					this.ParentGroup = null;
					if (A_2 == PanelDockState.Docked)
					{
						this.DockStyle = A_3;
					}
					this.a = panelDockState;
					this.DockState = A_2;
				}
				else
				{
					this.ParentGroup = null;
					if (A_2 == PanelDockState.Docked)
					{
						this.SetBoundsCore(base.Left, base.Top, base.Width, base.Height, BoundsSpecified.All);
						this.DockStyle = A_3;
					}
					else if (this.a != null && this.FloatingLocation != new Point(-1, -1))
					{
						this.a.Location = this.FloatingLocation;
					}
				}
				this.ad();
				return;
			}
			this.ParentGroup = A_1;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000E353 File Offset: 0x0000C553
		internal bool v()
		{
			return this.ParentGroup != null && this.ParentGroup.b(this);
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000E36C File Offset: 0x0000C56C
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000E3E9 File Offset: 0x0000C5E9
		public override Cursor Cursor
		{
			get
			{
				if (this.a != null && this.a.c() != null && this.a.b() == this.a.c())
				{
					return Cursors.SizeAll;
				}
				Point p = Cursor.Position;
				p = base.PointToClient(p);
				ResizeMode resizeMode = this.a(p.X, p.Y);
				if (resizeMode == ResizeMode.Horizontal)
				{
					return Cursors.HSplit;
				}
				if (resizeMode == ResizeMode.Vertical)
				{
					return Cursors.VSplit;
				}
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000E3F2 File Offset: 0x0000C5F2
		internal bool w()
		{
			return !base.ContainsFocus && this.a == ResizeMode.NoResize;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000E409 File Offset: 0x0000C609
		private ResizeMode a(int A_1, int A_2)
		{
			if (this.b.IsEmpty || !this.ap() || !this.b.Contains(A_1, A_2))
			{
				return ResizeMode.NoResize;
			}
			if (this.N())
			{
				return ResizeMode.Vertical;
			}
			return ResizeMode.Horizontal;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000E43C File Offset: 0x0000C63C
		private void b(int A_1, int A_2)
		{
			if (this.PanelManager != null)
			{
				if (this.N())
				{
					int num = 40;
					int width = this.GetMinimumSize().Width;
					int width2 = this.GetMaximumSize().Width;
					int num2;
					if (this.AutoHide)
					{
						num2 = this.PanelManager.B().Width;
					}
					else
					{
						num2 = base.Width + this.PanelManager.C().Width;
					}
					int num3 = num2 - num - width;
					if (width2 > 0 && width2 < num3 + width)
					{
						num3 = width2 - width;
					}
					if (this.DockStyle == PanelDockStyle.Left)
					{
						this.d = new Rectangle(width, 0, num3, base.Height);
					}
					else
					{
						int num4 = base.Width - width;
						this.d = new Rectangle(num4 - num3, 0, num3, base.Height);
					}
				}
				else
				{
					int num5 = 40;
					int height = this.GetMinimumSize().Height;
					int height2 = this.GetMaximumSize().Height;
					int num6;
					if (this.AutoHide)
					{
						num6 = this.PanelManager.B().Height;
					}
					else
					{
						num6 = base.Height + this.PanelManager.C().Height;
					}
					int num7 = num6 - num5 - height;
					if (height2 > 0 && height2 < num7 + height)
					{
						num7 = height2 - height;
					}
					if (this.DockStyle == PanelDockStyle.Top)
					{
						this.d = new Rectangle(0, height, base.Width, num7);
					}
					else
					{
						int num8 = base.Height - height;
						this.d = new Rectangle(0, num8 - num7, base.Width, num7);
					}
				}
				this.d.Location = base.PointToScreen(this.d.Location);
				this.e = this.b;
				if (!this.e.IsEmpty)
				{
					this.e.Location = base.PointToScreen(this.e.Location);
					JNSN.a(this.e, this.ae());
					this.a = this.e.Location;
				}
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

		// Token: 0x060002C3 RID: 707 RVA: 0x0000E698 File Offset: 0x0000C898
		private Rectangle c(int A_1, int A_2)
		{
			Point point = base.PointToScreen(new Point(A_1, A_2));
			Rectangle empty = Rectangle.Empty;
			if (this.a == ResizeMode.Horizontal)
			{
				int num = point.Y - this.ae() / 2;
				if (num < this.d.Y)
				{
					num = this.d.Y;
				}
				else if (num + this.ae() > this.d.Bottom)
				{
					num = this.d.Bottom - this.ae();
				}
				empty = new Rectangle(this.d.X, num, this.d.Width, this.ae());
			}
			else if (this.a == ResizeMode.Vertical)
			{
				int num = point.X - this.ae() / 2;
				if (num < this.d.Left)
				{
					num = this.d.Left;
				}
				else if (num + this.ae() > this.d.Right)
				{
					num = this.d.Right - this.ae();
				}
				empty = new Rectangle(num, this.d.Y, this.ae(), this.d.Height);
			}
			return empty;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000E7C4 File Offset: 0x0000C9C4
		private void d(int A_1, int A_2)
		{
			Rectangle left = this.c(A_1, A_2);
			if (left.IsEmpty)
			{
				this.c(A_1, A_2);
			}
			if (left != this.e)
			{
				if (!this.i)
				{
					JNSN.a(this.e, this.ae());
				}
				this.e = left;
				JNSN.a(this.e, this.ae());
				this.i = false;
				return;
			}
			if (this.i)
			{
				JNSN.a(this.e, this.ae());
				this.i = false;
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000E853 File Offset: 0x0000CA53
		internal void x()
		{
			if (!this.i)
			{
				JNSN.a(this.e, this.ae());
				this.i = true;
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000E878 File Offset: 0x0000CA78
		internal void a(int A_1, int A_2, bool A_3)
		{
			if (!this.a.IsEmpty)
			{
				this.a = Rectangle.Empty;
			}
			if (this.a == ResizeMode.NoResize)
			{
				return;
			}
			this.PanelManager.a(global::a.a("ᒼᓒᓣᓎᒉᒹᓊᓗᓎᓕ"), this);
			JNSN.a(this.e, this.ae());
			if (!A_3)
			{
				if (this.a == ResizeMode.Horizontal)
				{
					int num = base.Height;
					if (this.DockStyle == PanelDockStyle.Top)
					{
						num += this.e.Y - this.a.Y;
					}
					else
					{
						num += this.a.Y - this.e.Y;
					}
					if (num < this.P().Height)
					{
						num = this.P().Height;
					}
					base.Height = num;
				}
				else if (this.a == ResizeMode.Vertical)
				{
					int num2 = base.Width;
					if (this.DockStyle == PanelDockStyle.Left)
					{
						num2 += this.e.X - this.a.X;
					}
					else
					{
						num2 += this.a.X - this.e.X;
					}
					base.Width = num2;
				}
				this.d = Rectangle.Empty;
			}
			else
			{
				JNSBD.a(this, false);
			}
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
			this.a = ResizeMode.NoResize;
			this.e = Rectangle.Empty;
			try
			{
				this.PanelManager.b(global::a.a("ᒼᓒᓣᓎᒉᒹᓊᓗᓎᓕ"), this);
			}
			catch
			{
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000EA4C File Offset: 0x0000CC4C
		internal bool y()
		{
			return this.ParentGroup == null;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000EA57 File Offset: 0x0000CC57
		protected virtual void OnDockPanel()
		{
			this.c(PanelDockState.Docked);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000EA60 File Offset: 0x0000CC60
		internal void z()
		{
			if (this.a != PanelDockState.Docked)
			{
				this.OnDockPanel();
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000EA70 File Offset: 0x0000CC70
		internal int A()
		{
			if (this.a == null)
			{
				return -1;
			}
			return this.a.Panels.IndexOf(this);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000EA90 File Offset: 0x0000CC90
		internal UIPanelGroup a(PanelGroupStyle A_1, UIPanelBase A_2, int A_3)
		{
			this.av();
			Size size = base.Size;
			if (this.PanelManager != null)
			{
				this.PanelManager.SuspendPanelLayout();
			}
			UIPanelGroup uipanelGroup = new UIPanelGroup();
			uipanelGroup.Bounds = base.Bounds;
			if (this.a != null)
			{
				this.a.a(uipanelGroup);
			}
			uipanelGroup.GroupStyle = A_1;
			uipanelGroup.Size = base.Size;
			uipanelGroup.DockStyle = this.DockStyle;
			uipanelGroup.DockState = this.DockState;
			JNSDL jnsdl = uipanelGroup.aw();
			this.aw().a(jnsdl);
			jnsdl.c(true);
			this.aw().a.a().a(this.aw(), jnsdl);
			jnsdl.a(A_1);
			uipanelGroup.ac();
			uipanelGroup.k = true;
			int index = this.a.Panels.IndexOf(this);
			this.a.Panels.Insert(index, uipanelGroup);
			uipanelGroup.k = false;
			A_2.c(uipanelGroup.DockState);
			if (A_3 == 0)
			{
				uipanelGroup.Panels.Add(A_2);
				uipanelGroup.Panels.Add(this);
			}
			else
			{
				uipanelGroup.Panels.Add(this);
				uipanelGroup.Panels.Add(A_2);
			}
			if (uipanelGroup.ParentGroup != null)
			{
				uipanelGroup.ParentGroup.ad();
			}
			if (base.Container != null)
			{
				base.Container.Add(uipanelGroup);
			}
			if (this.PanelManager != null)
			{
				this.PanelManager.ResumePanelLayout();
			}
			uipanelGroup.ad();
			if (this.PanelManager != null)
			{
				this.PanelManager.a(uipanelGroup);
			}
			return uipanelGroup;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000EC1A File Offset: 0x0000CE1A
		protected virtual void OnUndockPanel()
		{
			this.c(PanelDockState.Floating);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000EC23 File Offset: 0x0000CE23
		internal void B()
		{
			if (this.DockState != PanelDockState.Floating)
			{
				this.OnUndockPanel();
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000EC34 File Offset: 0x0000CE34
		internal void C()
		{
			if (this.a != null)
			{
				Point pt = base.PointToClient(Cursor.Position);
				if (!this.AutoHide && this.a.a().Contains(pt))
				{
					PanelDockStyle dockStyle = this.DockStyle;
					if (this.DockState == PanelDockState.Docked && this.ParentGroup != null)
					{
						if (this.ParentGroup.k())
						{
							if (this.ParentGroup.ParentGroup == null)
							{
								PanelDockStyle dockStyle2 = this.ParentGroup.DockStyle;
							}
							else
							{
								this.ParentGroup.a.a();
							}
						}
						else
						{
							this.a.a();
						}
					}
					PanelDockState dockState = this.DockState;
					if (this.ParentGroup != null)
					{
						if (this.ParentGroup.StaticGroup && !this.ParentGroup.k())
						{
							return;
						}
						if (this.ParentGroup.e(this))
						{
							return;
						}
					}
					if (this.n() == CaptionDoubleClickAction.ToggleDockState)
					{
						if (this.I())
						{
							this.DockPanel();
							return;
						}
						this.UndockPanel();
					}
				}
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000ED31 File Offset: 0x0000CF31
		protected override void OnDoubleClick(EventArgs e)
		{
			this.C();
			base.OnDoubleClick(e);
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000ED40 File Offset: 0x0000CF40
		public override Rectangle DisplayRectangle
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000ED48 File Offset: 0x0000CF48
		internal void a(UIFloatingWindow A_1)
		{
			this.a = A_1;
			this.RefreshLayout();
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000ED58 File Offset: 0x0000CF58
		internal bool D()
		{
			if (this.I() && !this.AutoHide)
			{
				return false;
			}
			if (this.DockStyle == PanelDockStyle.Fill)
			{
				return false;
			}
			if (this.ParentGroup != null && this.ParentGroup.StaticGroup)
			{
				return this.ParentGroup.k() && this.ParentGroup.D();
			}
			if (this.h == InheritableBoolean.Default)
			{
				if (this.PanelManager != null)
				{
					return this.PanelManager.DefaultPanelSettings.AutoHideButtonVisible;
				}
			}
			else if (this.h == InheritableBoolean.False)
			{
				return false;
			}
			return true;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000EDDF File Offset: 0x0000CFDF
		internal bool E()
		{
			return this.ParentGroup != null && this.ParentGroup.e() && !this.r();
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000EE04 File Offset: 0x0000D004
		internal bool F()
		{
			if (this.ParentGroup != null && this.ParentGroup.StaticGroup)
			{
				return this.ParentGroup.k() && this.ParentGroup.F();
			}
			if (this.g == InheritableBoolean.Default)
			{
				if (this.PanelManager != null)
				{
					return this.PanelManager.DefaultPanelSettings.CloseButtonVisible;
				}
			}
			else if (this.g == InheritableBoolean.False)
			{
				return false;
			}
			return true;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000EE6E File Offset: 0x0000D06E
		internal bool G()
		{
			return !base.Enabled || (this.ParentGroup != null && this.ParentGroup.G());
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000EE8F File Offset: 0x0000D08F
		internal bool H()
		{
			return this.ParentGroup == null && this.a == PanelDockState.Floating;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000EEA4 File Offset: 0x0000D0A4
		internal bool I()
		{
			return this.DockState == PanelDockState.Floating;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000EEAF File Offset: 0x0000D0AF
		private bool J()
		{
			return this.PanelManager == null || !this.PanelManager.i;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000EECC File Offset: 0x0000D0CC
		protected override void OnResize(EventArgs e)
		{
			if (this.PanelManager == null || !this.PanelManager.k)
			{
				this.X();
				base.OnResize(e);
				if (this.y())
				{
					this.aw().a().a(base.Size);
					return;
				}
			}
			else
			{
				base.OnResize(e);
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000EF21 File Offset: 0x0000D121
		protected override void OnLocationChanged(EventArgs e)
		{
			base.OnLocationChanged(e);
			if (this.PanelManager != null && this.PanelManager.VisualStyle == PanelVisualStyle.VS2005)
			{
				base.Invalidate(true);
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000EF47 File Offset: 0x0000D147
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.X();
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000EF58 File Offset: 0x0000D158
		protected override void OnTextChanged(EventArgs e)
		{
			if (this.HasCaption)
			{
				this.RefreshLayout();
			}
			if (this.ParentGroup != null)
			{
				this.ParentGroup.X();
				if (this.PanelManager != null && this.ParentGroup.r())
				{
					this.PanelManager.K();
				}
			}
			if (this.PanelManager != null && this.AutoHide)
			{
				this.PanelManager.K();
			}
			this.c = this.Text;
			base.OnTextChanged(e);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000EFD4 File Offset: 0x0000D1D4
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			base.Invalidate(true);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000EFE4 File Offset: 0x0000D1E4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (this.a != null && this.a.c(e))
			{
				return;
			}
			if (e.Button == MouseButtons.Left)
			{
				this.a = this.a(e.X, e.Y);
				if (this.a != ResizeMode.NoResize)
				{
					this.b(e.X, e.Y);
				}
				if (this.a != null && this.a.a().Contains(e.X, e.Y))
				{
					this.Activate();
					if (this.T())
					{
						Size dragSize = SystemInformation.DragSize;
						this.a = new Rectangle(e.X - dragSize.Width / 2, e.Y - dragSize.Height / 2, dragSize.Width, dragSize.Height);
					}
				}
			}
			else if (e.Button == MouseButtons.Right && this.a != null && this.a.a().Contains(e.X, e.Y))
			{
				this.Activate();
			}
			base.OnMouseDown(e);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000F10C File Offset: 0x0000D30C
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.a != null && this.a.a(e))
			{
				return;
			}
			if (!this.a.IsEmpty && !this.a.Contains(e.X, e.Y))
			{
				this.K();
			}
			if (this.a != ResizeMode.NoResize)
			{
				this.d(e.X, e.Y);
				return;
			}
			base.OnMouseMove(e);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000F180 File Offset: 0x0000D380
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (this.a != null && this.a.b(e))
			{
				return;
			}
			if (this.a != ResizeMode.NoResize)
			{
				this.a(e.X, e.Y, false);
			}
			this.a = Rectangle.Empty;
			JNSBD.a(this, false);
			base.OnMouseUp(e);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000F1D8 File Offset: 0x0000D3D8
		protected override void OnMouseLeave(EventArgs e)
		{
			if (this.a != null)
			{
				this.a.a();
			}
			base.OnMouseLeave(e);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000F1F4 File Offset: 0x0000D3F4
		protected override void OnEnter(EventArgs e)
		{
			this.RefreshLayout();
			base.OnEnter(e);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000F203 File Offset: 0x0000D403
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			base.Invalidate();
			if (this.ParentGroup != null)
			{
				this.ParentGroup.Invalidate();
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000F225 File Offset: 0x0000D425
		protected override void OnLeave(EventArgs e)
		{
			this.RefreshLayout();
			base.OnLeave(e);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000F234 File Offset: 0x0000D434
		private void K()
		{
			if (this.ParentGroup != null && this.ParentGroup.l())
			{
				if (this.ParentGroup.T())
				{
					this.PanelManager.a(this.ParentGroup, this.a.X + this.a.Width / 2, this.a.Y + this.a.Height / 2);
				}
			}
			else
			{
				this.PanelManager.a(this, this.a.X + this.a.Width / 2, this.a.Y + this.a.Height / 2);
			}
			this.a = Rectangle.Empty;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000F2F4 File Offset: 0x0000D4F4
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.PanelManager == null)
			{
				base.OnPaint(e);
				return;
			}
			if (!this.b.IsEmpty)
			{
				this.PanelManager.j().DrawBackground(e.Graphics, this, this.b);
			}
			if (this.am())
			{
				Rectangle borderRect = this.c;
				borderRect.Inflate(1, 1);
				if (this.ParentGroup != null)
				{
					BorderEdges borderEdges = this.ParentGroup.a(this);
					if ((borderEdges & BorderEdges.Bottom) == BorderEdges.None)
					{
						borderRect.Height++;
					}
					if ((borderEdges & BorderEdges.Top) == BorderEdges.None)
					{
						borderRect.Y--;
						borderRect.Height++;
					}
					if ((borderEdges & BorderEdges.Left) == BorderEdges.None)
					{
						borderRect.X--;
						borderRect.Width++;
					}
					if ((borderEdges & BorderEdges.Right) == BorderEdges.None)
					{
						borderRect.Width++;
					}
				}
				this.PanelManager.j().DrawPanelBorder(e.Graphics, this, borderRect);
			}
			if (!this.ContainerCaption)
			{
				this.a(e.Graphics);
			}
			base.OnPaint(e);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000F40C File Offset: 0x0000D60C
		internal void a(UIPanelGroup A_1)
		{
			if (A_1 != this.ParentGroup)
			{
				this.ParentGroup = A_1;
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000F41E File Offset: 0x0000D61E
		protected virtual void OnPanelManagerChanging()
		{
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000F420 File Offset: 0x0000D620
		protected virtual void OnPanelManagerChanged()
		{
			if (this.ParentGroup != null && this.ParentGroup.PanelManager != this.PanelManager)
			{
				this.ParentGroup = null;
			}
			if (this.e)
			{
				this.OnAutoHideChanged();
			}
			this.ak();
			this.L();
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000F460 File Offset: 0x0000D660
		internal void L()
		{
			if (this.j)
			{
				return;
			}
			if (this.AutoHide)
			{
				this.k();
				this.b(this.a);
			}
			else
			{
				if (!this.y() || !this.I() || this.PanelManager == null || this.AutoHide)
				{
					this.k();
				}
				if (this.ParentGroup != null)
				{
					this.b(this.ParentGroup);
				}
				else if (this.PanelManager == null)
				{
					this.b(null);
				}
				else if (this.y() && this.a == PanelDockState.Floating)
				{
					if (this is UIPanelGroup && ((UIPanelGroup)this).Panels.Count == 0 && !((UIPanelGroup)this).StaticGroup)
					{
						return;
					}
					this.l();
				}
				else
				{
					this.b(this.PanelManager.ContainerControl);
				}
			}
			this.M();
			this.X();
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000F540 File Offset: 0x0000D740
		private void M()
		{
			if (this.ParentGroup != null || this.DockState != PanelDockState.Docked || this.AutoHide)
			{
				this.a(System.Windows.Forms.DockStyle.None);
				return;
			}
			switch (this.DockStyle)
			{
			case PanelDockStyle.Left:
				this.a(System.Windows.Forms.DockStyle.Left);
				return;
			case PanelDockStyle.Top:
				this.a(System.Windows.Forms.DockStyle.Top);
				return;
			case PanelDockStyle.Bottom:
				this.a(System.Windows.Forms.DockStyle.Bottom);
				return;
			case PanelDockStyle.Right:
				this.a(System.Windows.Forms.DockStyle.Right);
				return;
			case PanelDockStyle.Fill:
				this.a(System.Windows.Forms.DockStyle.Fill);
				return;
			default:
				return;
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000F5B6 File Offset: 0x0000D7B6
		internal bool N()
		{
			return this.DockStyle == PanelDockStyle.Left || this.DockStyle == PanelDockStyle.Right;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000F5CB File Offset: 0x0000D7CB
		private bool a(PanelDockStyle A_1)
		{
			return true;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000F5CE File Offset: 0x0000D7CE
		protected virtual void OnDockStyleChanged()
		{
			this.M();
			this.X();
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000F5DC File Offset: 0x0000D7DC
		public virtual Size GetMaximumSize()
		{
			Size result = this.b;
			if (result.Width == -1)
			{
				result.Width = 0;
			}
			if (result.Height == -1)
			{
				result.Height = 0;
			}
			return result;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000F618 File Offset: 0x0000D818
		private Size O()
		{
			Size maximumSize = this.GetMaximumSize();
			if (this.N())
			{
				if (!this.b.IsEmpty && maximumSize.Width > 0)
				{
					maximumSize.Width += this.ae();
				}
			}
			else if (!this.b.IsEmpty && maximumSize.Height > 0)
			{
				maximumSize.Height += this.ae();
			}
			return maximumSize;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000F690 File Offset: 0x0000D890
		public virtual Size GetMinimumSize()
		{
			Size result = this.a;
			if (result.Width == -1)
			{
				result.Width = 40;
			}
			if (result.Height == -1)
			{
				result.Height = 40;
			}
			return result;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000F6CC File Offset: 0x0000D8CC
		private Size P()
		{
			Size minimumSize = this.GetMinimumSize();
			if (this.N())
			{
				if (!this.b.IsEmpty)
				{
					minimumSize.Width += this.ae();
				}
			}
			else if (!this.b.IsEmpty)
			{
				minimumSize.Height += this.ae();
			}
			return minimumSize;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000F72D File Offset: 0x0000D92D
		protected virtual void OnClosedChanged()
		{
			if (this.aj())
			{
				return;
			}
			this.PanelManager.g(this);
			this.Q();
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000F74A File Offset: 0x0000D94A
		protected virtual bool GetVisibilityCore()
		{
			return !this.Closed;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000F758 File Offset: 0x0000D958
		internal void Q()
		{
			bool visibilityCore = this.GetVisibilityCore();
			if (this.H() && this.a != null)
			{
				this.a.Visible = visibilityCore;
				base.Visible = visibilityCore;
			}
			else if (!visibilityCore || this.AutoHide)
			{
				base.Visible = false;
			}
			else
			{
				this.M();
				base.Visible = true;
			}
			if (this.a != null)
			{
				this.a.a(false);
			}
			if (this.a != null)
			{
				this.a.i();
			}
			if (this.ParentGroup != null)
			{
				if (this.ParentGroup.f() != null)
				{
					this.ParentGroup.f().i();
				}
				this.ParentGroup.X();
				this.ParentGroup.S();
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000F814 File Offset: 0x0000DA14
		internal void R()
		{
			this.OnAutoHideChanged();
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000F81C File Offset: 0x0000DA1C
		protected virtual void OnAutoHideChanged()
		{
			if (this.PanelManager != null)
			{
				this.PanelManager.a(this, this.AutoHide);
			}
			this.L();
			this.Q();
			if (this.ParentGroup != null)
			{
				this.ParentGroup.X();
				this.ParentGroup.S();
				this.ParentGroup.L();
			}
			else
			{
				this.X();
			}
			if (this.AutoHide && this.PanelManager != null)
			{
				this.PanelManager.K();
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0000F89C File Offset: 0x0000DA9C
		internal void S()
		{
			if (this.y() && this.DockStyle != PanelDockStyle.Fill)
			{
				Size size = this.O();
				Size size2 = this.P();
				Size size3 = base.Size;
				if (this.I() || this.N())
				{
					if (size.Width > 0 && size3.Width > size.Width)
					{
						size3.Width = size.Width;
					}
					if (size3.Width < size2.Width)
					{
						size3.Width = size2.Width;
					}
				}
				if (this.I() || !this.N())
				{
					if (size.Height > 0 && size3.Height > size.Height)
					{
						size3.Height = size.Height;
					}
					if (size3.Height < size2.Height)
					{
						size3.Height = size2.Height;
					}
				}
				base.Size = size3;
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0000F988 File Offset: 0x0000DB88
		internal bool T()
		{
			if (this.AutoHide)
			{
				return false;
			}
			if (this.ParentGroup != null && this.ParentGroup.StaticGroup && !this.ParentGroup.k())
			{
				return false;
			}
			if (this.e == InheritableBoolean.Default)
			{
				return this.PanelManager != null && this.PanelManager.AllowPanelDrag;
			}
			return this.e == InheritableBoolean.True;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000F9F0 File Offset: 0x0000DBF0
		internal bool U()
		{
			if (this.Closed || this.AutoHide)
			{
				return false;
			}
			switch (this.f)
			{
			case InheritableBoolean.True:
				return true;
			case InheritableBoolean.False:
				return false;
			default:
				return this.PanelManager != null && this.PanelManager.AllowPanelDrop;
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000FA41 File Offset: 0x0000DC41
		internal bool V()
		{
			return this.PanelManager == null || this.PanelManager.f(this);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000FA59 File Offset: 0x0000DC59
		internal bool W()
		{
			return this.PanelManager == null || this.PanelManager.e(this);
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000FA74 File Offset: 0x0000DC74
		internal void X()
		{
			if (this.aj() || this.j)
			{
				return;
			}
			if (this.f() != null && this.an() == null)
			{
				this.f().i();
			}
			if (!base.DesignMode)
			{
				Form form = JNSBD.a(this);
				if (form != null && !form.IsHandleCreated)
				{
					return;
				}
			}
			this.c = base.ClientRectangle;
			if (this.y() || this.AutoHide)
			{
				int num = this.ae();
				if (this.a == PanelDockState.Floating && !this.AutoHide)
				{
					this.b = Rectangle.Empty;
				}
				else
				{
					switch (this.DockStyle)
					{
					case PanelDockStyle.Left:
						this.c.Width = this.c.Width - num;
						this.b = new Rectangle(this.c.Right, this.c.Y, num, this.c.Height);
						break;
					case PanelDockStyle.Top:
						this.c.Height = this.c.Height - num;
						this.b = new Rectangle(this.c.X, this.c.Bottom, this.c.Width, num);
						break;
					case PanelDockStyle.Bottom:
						this.b = new Rectangle(this.c.X, this.c.Y, this.c.Width, num);
						this.c.Y = this.c.Y + num;
						this.c.Height = this.c.Height - num;
						break;
					case PanelDockStyle.Right:
						this.b = new Rectangle(this.c.X, this.c.Y, num, this.c.Height);
						this.c.X = this.c.X + num;
						this.c.Width = this.c.Width - num;
						break;
					case PanelDockStyle.Fill:
						this.b = Rectangle.Empty;
						break;
					}
				}
			}
			else
			{
				this.b = Rectangle.Empty;
			}
			if (this.HasBorderPanel)
			{
				this.c.Inflate(-1, -1);
			}
			this.RefreshLayout();
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000FCA0 File Offset: 0x0000DEA0
		internal Font a(UIFormatStyle A_1)
		{
			Font font;
			if (this.PanelManager != null && this.PanelManager.ContainerControl != null)
			{
				font = this.PanelManager.ContainerControl.Font;
			}
			else
			{
				font = this.Font;
			}
			return A_1.a(font);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000FCE4 File Offset: 0x0000DEE4
		internal int Y()
		{
			if (this.PanelManager != null && this.PanelManager.DefaultPanelSettings.CaptionHeight != -1)
			{
				return this.PanelManager.DefaultPanelSettings.CaptionHeight;
			}
			if (this.c != -1)
			{
				return this.c;
			}
			UIFormatStyle uiformatStyle = this.a(this.H(), base.Enabled);
			Font font = this.a(uiformatStyle);
			int num = -1;
			if (this.PanelManager != null)
			{
				num = this.PanelManager.j().GetCaptionSize(this, font, uiformatStyle);
			}
			if (num == -1)
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000FD6D File Offset: 0x0000DF6D
		internal int Z()
		{
			if (this.c != -1)
			{
				return this.c;
			}
			return this.Y();
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000FD88 File Offset: 0x0000DF88
		private void aa()
		{
			if (this.a == null)
			{
				this.a = new UIPanelCaptionContainer(this);
				this.a.MouseDown += this.c;
				this.a.MouseUp += this.b;
				this.a.MouseMove += this.a;
				this.a.DoubleClick += this.b;
				this.a.MouseLeave += this.a;
			}
			if (!this.Controls.Contains(this.a))
			{
				this.Controls.Add(this.a);
			}
			if (base.Container != null && this.a.Container == null)
			{
				string name = this.Name + global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒬᓘᓗᓝᓊᓒᓗᓎᓛ");
				try
				{
					base.Container.Add(this.ContainerCaptionControl, name);
				}
				catch
				{
					base.Container.Add(this.ContainerCaptionControl);
					if (this.ContainerCaptionControl.Site != null)
					{
						this.ContainerCaptionControl.Name = this.ContainerCaptionControl.Site.Name;
					}
				}
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000FECC File Offset: 0x0000E0CC
		private void ab()
		{
			if (this.a != null && this.Controls.Contains(this.a))
			{
				this.a.MouseDown -= this.c;
				this.a.MouseUp -= this.b;
				this.a.MouseMove -= this.a;
				this.a.DoubleClick -= this.b;
				this.a.MouseLeave -= this.a;
				if (base.DesignMode)
				{
					this.a.Dispose();
					this.a = null;
					return;
				}
				this.Controls.Remove(this.a);
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000FF99 File Offset: 0x0000E199
		private void a(object A_1, EventArgs A_2)
		{
			this.OnMouseLeave(A_2);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000FFA4 File Offset: 0x0000E1A4
		private void a(object A_1, MouseEventArgs A_2)
		{
			MouseEventArgs mouseEventArgs = JNSBD.a(A_1 as Control, this, A_2);
			this.OnMouseMove(mouseEventArgs);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000FFC8 File Offset: 0x0000E1C8
		private void b(object A_1, MouseEventArgs A_2)
		{
			MouseEventArgs mouseEventArgs = JNSBD.a(A_1 as Control, this, A_2);
			this.OnMouseUp(mouseEventArgs);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000FFEA File Offset: 0x0000E1EA
		private void b(object A_1, EventArgs A_2)
		{
			this.OnDoubleClick(A_2);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000FFF4 File Offset: 0x0000E1F4
		private void c(object A_1, MouseEventArgs A_2)
		{
			MouseEventArgs mouseEventArgs = JNSBD.a(A_1 as Control, this, A_2);
			this.OnMouseDown(mouseEventArgs);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00010018 File Offset: 0x0000E218
		protected virtual void RefreshLayout()
		{
			if (this.PanelManager == null || !base.Visible)
			{
				return;
			}
			this.f = this.DisplayRectangle;
			if (this.d)
			{
				this.aa();
			}
			else
			{
				this.ab();
			}
			if (this.HasCaption)
			{
				this.a = new JNSDN(this);
				this.f.Y = this.f.Y + (this.a.a().Height - 1);
				this.f.Height = this.f.Height - (this.a.a().Height - 1);
				if (this.a != null && this.d)
				{
					this.a.a = true;
					this.a.Bounds = this.a.a();
					this.a.a = false;
				}
			}
			else
			{
				this.a = null;
			}
			this.aB();
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0001010A File Offset: 0x0000E30A
		internal void ac()
		{
			this.j = true;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00010113 File Offset: 0x0000E313
		internal void ad()
		{
			this.j = false;
			this.L();
			this.X();
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00010128 File Offset: 0x0000E328
		internal UIFormatStyle a(bool A_1, bool A_2)
		{
			UIFormatStyle uiformatStyle;
			if (this.PanelManager != null)
			{
				uiformatStyle = this.PanelManager.a(this.h(), false);
			}
			else
			{
				uiformatStyle = new UIFormatStyle();
			}
			uiformatStyle = uiformatStyle.a(this.b);
			if (!A_2)
			{
				if (this.PanelManager != null)
				{
					uiformatStyle = uiformatStyle.a(this.PanelManager.q());
				}
			}
			else if (this.g())
			{
				if (this.PanelManager != null)
				{
					uiformatStyle = uiformatStyle.a(this.PanelManager.p());
				}
				uiformatStyle = uiformatStyle.a(this.a);
			}
			return uiformatStyle;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000101B4 File Offset: 0x0000E3B4
		internal UIFormatStyle b(bool A_1)
		{
			UIFormatStyle uiformatStyle = this.a(A_1, base.Enabled);
			if (this.PanelManager != null)
			{
				uiformatStyle = uiformatStyle.a(this.PanelManager.DefaultPanelSettings.InfoTextFormatStyle);
			}
			return uiformatStyle.a(this.c);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000101FC File Offset: 0x0000E3FC
		internal int ae()
		{
			if (this.PanelManager != null)
			{
				return this.PanelManager.SplitterSize;
			}
			return 4;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00010213 File Offset: 0x0000E413
		public override BindingContext BindingContext
		{
			get
			{
				if (this.PanelManager != null && this.PanelManager.ContainerControl != null)
				{
					return this.PanelManager.ContainerControl.BindingContext;
				}
				return base.BindingContext;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00010244 File Offset: 0x0000E444
		protected virtual bool HasCaption
		{
			get
			{
				switch (this.a)
				{
				case InheritableBoolean.Default:
					if (this.PanelManager != null)
					{
						return this.PanelManager.DefaultPanelSettings.CaptionVisible;
					}
					break;
				case InheritableBoolean.False:
					return false;
				}
				return true;
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00010288 File Offset: 0x0000E488
		internal void a(PanelButtonType A_1)
		{
			switch (A_1)
			{
			case PanelButtonType.CloseButton:
				if (this.ParentGroup != null && this.ParentGroup.d(this))
				{
					return;
				}
				this.Closed = true;
				return;
			case PanelButtonType.AutoHideButton:
				if (this.ParentGroup != null && this.ParentGroup.f(this))
				{
					return;
				}
				this.AutoHide = !this.AutoHide;
				if (!this.AutoHide)
				{
					this.Activate();
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000102FC File Offset: 0x0000E4FC
		internal void a(Rectangle A_1, PanelButtonType A_2)
		{
			if (A_2 != PanelButtonType.CaptionButton)
			{
				return;
			}
			if (this.ParentGroup != null)
			{
				this.ParentGroup.a(this, A_1);
			}
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00010325 File Offset: 0x0000E525
		private void a(Graphics A_1)
		{
			if (this.a != null && this.PanelManager != null)
			{
				if (this.ParentGroup != null && this.ParentGroup.a(A_1, this.a))
				{
					return;
				}
				this.a.a(A_1, false, 0, 0);
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00010364 File Offset: 0x0000E564
		internal PanelDropInfo af()
		{
			int num = 20;
			int num2 = 4;
			int width = 40;
			PanelDropInfo panelDropInfo = new PanelDropInfo();
			panelDropInfo.a = true;
			panelDropInfo.a = this.DisplayRectangle;
			panelDropInfo.a = (PanelGroupStyle)this.PanelManager.DefaultTabGroupStyle;
			if (panelDropInfo.a == PanelGroupStyle.Tab && (this.ParentGroup == null || this.ParentGroup.GroupStyle != PanelGroupStyle.Tab))
			{
				PanelDropInfo panelDropInfo2 = panelDropInfo;
				panelDropInfo2.a.Height = panelDropInfo2.a.Height - num;
			}
			panelDropInfo.a.Location = base.PointToScreen(panelDropInfo.a.Location);
			panelDropInfo.a = 1;
			panelDropInfo.a = this;
			if (panelDropInfo.a == PanelGroupStyle.Tab)
			{
				if (this.ParentGroup == null || this.ParentGroup.GroupStyle != PanelGroupStyle.Tab)
				{
					panelDropInfo.b = new Rectangle(panelDropInfo.a.X + num2, panelDropInfo.a.Bottom, width, num);
				}
				else
				{
					panelDropInfo.b = this.ParentGroup.b();
					panelDropInfo.b.Y = panelDropInfo.a.Bottom;
				}
			}
			else
			{
				panelDropInfo.b = new Rectangle(panelDropInfo.a.X, panelDropInfo.a.Top + this.Z(), panelDropInfo.a.Width, 0);
			}
			panelDropInfo.a = this.DockState;
			return panelDropInfo;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x000104B0 File Offset: 0x0000E6B0
		internal void a(PanelDropInfo A_1)
		{
			int num = 20;
			int num2 = 4;
			int width = 40;
			A_1.a = this.DisplayRectangle;
			if (A_1.a == PanelGroupStyle.Tab)
			{
				A_1.a.Height = A_1.a.Height - num;
			}
			A_1.a.Location = base.PointToScreen(A_1.a.Location);
			if (A_1.a == PanelGroupStyle.Tab)
			{
				A_1.b = new Rectangle(A_1.a.X + num2, A_1.a.Bottom, width, num);
				return;
			}
			A_1.b = new Rectangle(A_1.a.X, A_1.a.Top + this.Z(), A_1.a.Width, 0);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0001056C File Offset: 0x0000E76C
		internal void ag()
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

		// Token: 0x06000316 RID: 790 RVA: 0x000105A4 File Offset: 0x0000E7A4
		internal void b(string A_1)
		{
			if (A_1.Length <= 0 || base.DesignMode)
			{
				this.ag();
				return;
			}
			if (!JNSG.c())
			{
				if (this.a == null)
				{
					this.a = new ToolTip();
				}
				this.a.SetToolTip(this, A_1);
				return;
			}
			if (this.a == null)
			{
				bool useCompatibleTextRendering = false;
				if (this.PanelManager != null)
				{
					useCompatibleTextRendering = this.PanelManager.UseCompatibleTextRendering;
				}
				this.a = new JNSCC(this.Font, this.d(), useCompatibleTextRendering);
				this.a.a(false);
				this.a.a(A_1, this);
				return;
			}
			this.a.a(A_1);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0001064D File Offset: 0x0000E84D
		internal Rectangle ah()
		{
			return this.f;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00010658 File Offset: 0x0000E858
		internal PanelDropInfo b(PanelDockStyle A_1)
		{
			PanelDropInfo panelDropInfo = new PanelDropInfo();
			Rectangle displayRectangle = this.DisplayRectangle;
			if (this.HasBorderPanel)
			{
				displayRectangle.Inflate(1, 1);
			}
			if (this.ParentGroup != null && this.ParentGroup.k())
			{
				displayRectangle.Height = this.ParentGroup.DisplayRectangle.Height;
			}
			switch (A_1)
			{
			case PanelDockStyle.Left:
				panelDropInfo.a = PanelGroupStyle.VerticalTiles;
				panelDropInfo.a = 0;
				displayRectangle.Width = (displayRectangle.Width - this.ae()) / 2;
				break;
			case PanelDockStyle.Top:
				panelDropInfo.a = PanelGroupStyle.HorizontalTiles;
				panelDropInfo.a = 0;
				displayRectangle.Height = (displayRectangle.Height - this.ae()) / 2;
				break;
			case PanelDockStyle.Bottom:
				panelDropInfo.a = PanelGroupStyle.HorizontalTiles;
				panelDropInfo.a = 1;
				displayRectangle.Height = (displayRectangle.Height - this.ae()) / 2;
				displayRectangle.Y = displayRectangle.Bottom + this.ae();
				break;
			case PanelDockStyle.Right:
				panelDropInfo.a = PanelGroupStyle.VerticalTiles;
				panelDropInfo.a = 1;
				displayRectangle.Width = (displayRectangle.Width - this.ae()) / 2;
				displayRectangle.X = displayRectangle.Right + this.ae();
				break;
			}
			panelDropInfo.a = true;
			panelDropInfo.a = this;
			panelDropInfo.a = this.DockStyle;
			panelDropInfo.a = this.a;
			displayRectangle.Location = base.PointToScreen(displayRectangle.Location);
			panelDropInfo.a = displayRectangle;
			return panelDropInfo;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000107D8 File Offset: 0x0000E9D8
		private PanelDropInfo a(Point A_1)
		{
			Rectangle rectangle = this.f;
			if (this.PanelManager.DefaultTabGroupStyle == TabGroupStyle.None)
			{
				rectangle = this.c;
			}
			if (rectangle.Contains(A_1))
			{
				PanelDropInfo panelDropInfo = new PanelDropInfo();
				Rectangle displayRectangle = this.DisplayRectangle;
				if (this.HasBorderPanel)
				{
					displayRectangle.Inflate(1, 1);
				}
				if (this.ParentGroup != null && this.ParentGroup.k())
				{
					displayRectangle.Height = this.ParentGroup.DisplayRectangle.Height;
				}
				if (A_1.X < this.f.X + 12)
				{
					panelDropInfo.a = PanelGroupStyle.VerticalTiles;
					panelDropInfo.a = 0;
					displayRectangle.Width = (displayRectangle.Width - this.ae()) / 2;
				}
				else if (A_1.Y < this.f.Y + 12)
				{
					panelDropInfo.a = PanelGroupStyle.HorizontalTiles;
					panelDropInfo.a = 0;
					displayRectangle.Height = (displayRectangle.Height - this.ae()) / 2;
				}
				else if (A_1.X > this.f.Right - 12)
				{
					panelDropInfo.a = PanelGroupStyle.VerticalTiles;
					panelDropInfo.a = 1;
					displayRectangle.Width = (displayRectangle.Width - this.ae()) / 2;
					displayRectangle.X = displayRectangle.Right + this.ae();
				}
				else
				{
					if (A_1.Y <= this.f.Bottom - 12)
					{
						return null;
					}
					panelDropInfo.a = PanelGroupStyle.HorizontalTiles;
					panelDropInfo.a = 1;
					displayRectangle.Height = (displayRectangle.Height - this.ae()) / 2;
					displayRectangle.Y = displayRectangle.Bottom + this.ae();
				}
				panelDropInfo.a = true;
				panelDropInfo.a = this;
				panelDropInfo.a = this.DockStyle;
				panelDropInfo.a = this.a;
				displayRectangle.Location = base.PointToScreen(displayRectangle.Location);
				panelDropInfo.a = displayRectangle;
				return panelDropInfo;
			}
			return null;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x000109C8 File Offset: 0x0000EBC8
		internal void ai()
		{
			if (this.H())
			{
				if (!base.DesignMode)
				{
					this.k();
					this.l();
					return;
				}
				if (this.PanelManager != null)
				{
					this.k();
					this.l();
				}
				if (this.a == null)
				{
					this.b(null);
				}
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00010A15 File Offset: 0x0000EC15
		internal bool aj()
		{
			return this.j || this.PanelManager == null || this.PanelManager.c();
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00010A36 File Offset: 0x0000EC36
		internal void ak()
		{
			if (!this.aj())
			{
				this.OnEndInitialize();
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00010A46 File Offset: 0x0000EC46
		protected virtual void OnEndInitialize()
		{
			this.X();
			this.Q();
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00010A54 File Offset: 0x0000EC54
		internal Color al()
		{
			Color result;
			if (this.PanelManager != null)
			{
				result = this.PanelManager.DefaultPanelSettings.BorderPanelColor;
			}
			else
			{
				result = JNSBD.a(ColorName.ControlDark, this.d());
			}
			if (!this.a.IsEmpty)
			{
				result = this.a;
			}
			return result;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00010A9E File Offset: 0x0000EC9E
		internal bool am()
		{
			return this.HasBorderPanel;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00010AA6 File Offset: 0x0000ECA6
		protected virtual bool HasBorderPanel
		{
			get
			{
				if (this.b == InheritableBoolean.Default)
				{
					if (this.PanelManager != null)
					{
						return this.PanelManager.DefaultPanelSettings.BorderPanel;
					}
				}
				else if (this.b == InheritableBoolean.False)
				{
					return false;
				}
				return true;
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00010AD5 File Offset: 0x0000ECD5
		internal JNSCM an()
		{
			return this.a;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00010ADD File Offset: 0x0000ECDD
		internal void a(JNSCM A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00010AE8 File Offset: 0x0000ECE8
		private void ao()
		{
			Control control = JNSBD.b(this);
			if (control == this.a)
			{
				return;
			}
			if (control != null && this.PanelManager == null && control != this.ParentGroup)
			{
				throw new InvalidOperationException(global::a.a("ᒪᒉᒐ") + base.GetType().Name + global::a.a("ᒐᒉᓌᓊᓗᒉᓗᓘᓝᒉᓊᓌᓝᒉᓊᓜᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗᑳᑶᑶᒽᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓖᓞᓜᓝᒉᓋᓎᒉᓊᓜᓜᓘᓌᓒᓊᓝᓎᓍᒉᓠᓒᓝᓑᒉᓊᒉᒾᒲᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒉᓋᓎᓏᓘᓛᓎᒉᓊᓍᓍᓒᓗᓐᒉᓒᓝᒉᓝᓘᒉᓊᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
			}
			if (this.PanelManager != null && control != null)
			{
				string message = global::a.a("ᒽᓑᓎᒉᒹᓊᓛᓎᓗᓝᒉᓌᓘᓗᓝᓛᓘᓕᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓝᓑᓎᒉᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒉᓘᓏᒉᓒᓝᓜᒉᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒉᓘᓛᒉᓒᓝᓜᒉᒹᓊᓛᓎᓗᓝᒰᓛᓘᓞᓙᒗ");
				if (this.ParentGroup != null)
				{
					if (control != this.ParentGroup)
					{
						throw new InvalidOperationException(message);
					}
				}
				else if (control != this.a && control != this.PanelManager.ContainerControl)
				{
					throw new InvalidOperationException(message);
				}
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00010B90 File Offset: 0x0000ED90
		protected override void OnParentChanged(EventArgs e)
		{
			if (!this.aj())
			{
				this.ao();
			}
			base.OnParentChanged(e);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00010BA7 File Offset: 0x0000EDA7
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			this.RefreshLayout();
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00010BB8 File Offset: 0x0000EDB8
		internal bool ap()
		{
			switch (this.d)
			{
			case InheritableBoolean.True:
				return true;
			case InheritableBoolean.False:
				return false;
			default:
				return this.PanelManager == null || this.PanelManager.AllowPanelResize;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00010BF7 File Offset: 0x0000EDF7
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Control.ControlCollection Controls
		{
			get
			{
				return base.Controls;
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00010BFF File Offset: 0x0000EDFF
		internal PanelCaptionDisplayMode aq()
		{
			if (this.a != PanelCaptionDisplayMode.UseDefault)
			{
				return this.a;
			}
			if (this.PanelManager != null)
			{
				return this.PanelManager.DefaultPanelSettings.CaptionDisplayMode;
			}
			return PanelCaptionDisplayMode.ImageAndText;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00010C2C File Offset: 0x0000EE2C
		internal JNSH ar()
		{
			JNSH jnsh = new JNSH();
			if (this.b != null)
			{
				jnsh.a = this.b;
			}
			else if (this.b != null)
			{
				jnsh.a = this.b;
			}
			else if (this.PanelManager != null)
			{
				jnsh.a = this.b;
				jnsh.a = this.b;
				jnsh.a = this.PanelManager.LargeImageList;
			}
			if (jnsh.a())
			{
				return this.@as();
			}
			return jnsh;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00010CAC File Offset: 0x0000EEAC
		internal JNSH @as()
		{
			JNSH jnsh = new JNSH();
			if (this.a != null)
			{
				jnsh.a = this.a;
			}
			else if (this.a != null)
			{
				jnsh.a = this.a;
			}
			else
			{
				jnsh.a = this.PanelManager.ImageList;
				jnsh.a = this.a;
				jnsh.a = this.a;
			}
			return jnsh;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00010D15 File Offset: 0x0000EF15
		protected override void OnGotFocus(EventArgs e)
		{
			this.c(true);
			base.OnGotFocus(e);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00010D25 File Offset: 0x0000EF25
		protected override void OnLostFocus(EventArgs e)
		{
			this.c(base.ContainsFocus);
			base.OnLostFocus(e);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00010D3C File Offset: 0x0000EF3C
		internal void c(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				if (this.PanelManager != null)
				{
					this.PanelManager.d(this);
				}
				base.Invalidate(true);
				for (UIPanelBase parentGroup = this.ParentGroup; parentGroup != null; parentGroup = parentGroup.ParentGroup)
				{
					parentGroup.Invalidate(true);
				}
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00010D90 File Offset: 0x0000EF90
		internal UIFormatStyle a(ButtonState A_1)
		{
			if (this.PanelManager == null)
			{
				return this.a.FormatStyle;
			}
			UIFormatStyle uiformatStyle = this.PanelManager.c(false, false, false, false);
			uiformatStyle = uiformatStyle.a(this.a.FormatStyle);
			bool a_ = A_1 == ButtonState.Pressed;
			bool a_2 = A_1 == ButtonState.Hot;
			bool a_3 = A_1 == ButtonState.Selected;
			UIFormatStyle a_4 = this.PanelManager.c(a_2, a_3, a_, !base.Enabled);
			uiformatStyle = uiformatStyle.a(a_4);
			return uiformatStyle.a(this.a(a_2, a_3, a_, !base.Enabled));
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00010E20 File Offset: 0x0000F020
		internal UIFormatStyle b(ButtonState A_1)
		{
			UIFormatStyle uiformatStyle = this.PanelManager.b(false, false, false, false);
			uiformatStyle = uiformatStyle.a(this.a.FormatStyle);
			bool a_ = A_1 == ButtonState.Pressed;
			bool a_2 = A_1 == ButtonState.Hot;
			bool a_3 = A_1 == ButtonState.Selected;
			UIFormatStyle a_4 = this.PanelManager.b(a_2, a_3, a_, !base.Enabled);
			uiformatStyle = uiformatStyle.a(a_4);
			return uiformatStyle.a(this.a(a_2, a_3, a_, !base.Enabled));
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00010E9C File Offset: 0x0000F09C
		internal UIFormatStyle c(ButtonState A_1)
		{
			if (this.PanelManager == null)
			{
				return new UIFormatStyle();
			}
			UIFormatStyle uiformatStyle = this.PanelManager.a(false, false, false, false);
			uiformatStyle = uiformatStyle.a(this.a.FormatStyle);
			bool a_ = A_1 == ButtonState.Pressed;
			bool a_2 = A_1 == ButtonState.Hot;
			bool a_3 = A_1 == ButtonState.Selected;
			UIFormatStyle uiformatStyle2 = this.PanelManager.a(a_2, a_3, a_, !base.Enabled);
			uiformatStyle = uiformatStyle.a(uiformatStyle2);
			uiformatStyle.BackColorGradient = uiformatStyle2.BackColorGradient;
			return uiformatStyle.a(this.a(a_2, a_3, a_, !base.Enabled));
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00010F34 File Offset: 0x0000F134
		internal UIFormatStyle a(UIFormatStyle A_1, ButtonState A_2)
		{
			bool a_ = A_2 == ButtonState.Pressed;
			bool a_2 = A_2 == ButtonState.Hot;
			bool a_3 = A_2 == ButtonState.Selected;
			UIFormatStyle a_4 = this.PanelManager.d(a_2, a_3, a_, !base.Enabled);
			return A_1.a(a_4);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00010F74 File Offset: 0x0000F174
		protected void Deserialize(JanusLayoutReader reader)
		{
			this.a = (Guid)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓍ"), typeof(Guid), Guid.NewGuid());
			PropertyValue propertyValue = reader[global::a.a("ᒽᓊᓋᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.a = null;
				this.a = new UIStateStyles(this);
			}
			propertyValue = reader[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.Reset();
			}
			propertyValue = reader[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒬᓊᓙᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b);
			}
			else
			{
				this.a.Reset();
			}
			propertyValue = reader[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓏᓘᒽᓎᓡᓝ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.c);
			}
			else
			{
				this.c.Reset();
			}
			this.a = (ActiveCaptionMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗᒶᓘᓍᓎ"), typeof(ActiveCaptionMode), ActiveCaptionMode.UseDefault);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.b = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.b = (Icon)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.b = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.b = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (PanelCaptionDisplayMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒭᓒᓜᓙᓕᓊᓢᒶᓘᓍᓎ"), typeof(PanelCaptionDisplayMode), PanelCaptionDisplayMode.UseDefault);
			this.a = (TabDisplayMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"), typeof(TabDisplayMode), TabDisplayMode.UseDefault);
			this.a = (PanelCaptionStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒼᓝᓢᓕᓎ"), typeof(PanelCaptionStyle), PanelCaptionStyle.UseDefault);
			this.a = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.c = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.b = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.d = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓜᓒᓣᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.e = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒭᓛᓊᓐ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.f = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒭᓛᓘᓙ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.g = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.h = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.UseActiveCaptionStyle = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒾᓜᓎᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗᒼᓝᓢᓕᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.c = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒱᓎᓒᓐᓑᓝ"), typeof(int), -1);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓒᓗᓒᓖᓞᓖᒼᓒᓣᓎ"), typeof(Size), new Size(-1, -1));
			this.b = (Size)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓊᓡᓒᓖᓞᓖᒼᓒᓣᓎ"), typeof(Size), new Size(-1, -1));
			this.AutoHide = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎ"), typeof(bool), false);
			this.f = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓕᓘᓜᓎᓍ"), typeof(bool), false);
			this.aw().a((PanelDockStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓘᓌᓔᒼᓝᓢᓕᓎ"), typeof(PanelDockStyle), PanelDockStyle.Left));
			this.a = (PanelDockState)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓘᓌᓔᒼᓝᓊᓝᓎ"), typeof(PanelDockState), PanelDockState.Docked);
			this.Text = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.e = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓗᓏᓘᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.d = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓊᓙᓝᓒᓘᓗ"), typeof(bool), false);
			this.a = (PanelTextAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(PanelTextAlignment), PanelTextAlignment.UseDefault);
			this.a = (PanelImageAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(PanelImageAlignment), PanelImageAlignment.UseDefault);
			this.b = (PanelTextAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓗᓏᓘᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(PanelTextAlignment), PanelTextAlignment.UseDefault);
			string typeName = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐᒽᓢᓙᓎ"), typeof(string), global::a.a(""));
			if (typeName == global::a.a(""))
			{
				base.Tag = JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			}
			else
			{
				base.Tag = JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐ"), typeof(string), null);
				try
				{
					base.Tag = PropertyValue.ConvertValue((string)base.Tag, Type.GetType(typeName));
				}
				catch
				{
				}
			}
			this.Name = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00011774 File Offset: 0x0000F974
		protected void Serialize(JanusLayoutWriter info)
		{
			if (this.a != ActiveCaptionMode.UseDefault)
			{
				info.AddValue(global::a.a("ᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗᒶᓘᓍᓎ"), this.a);
			}
			if (this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒽᓊᓋᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎ"), this.b);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓌᓘᓗ"), this.a);
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓌᓘᓗ"), this.b);
			}
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.a);
			}
			if (this.b != -1)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.b);
			}
			if (this.b.Length > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒴᓎᓢ"), this.b);
			}
			if (this.a != PanelCaptionDisplayMode.UseDefault)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒭᓒᓜᓙᓕᓊᓢᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != TabDisplayMode.UseDefault)
			{
				info.AddValue(global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"), this.a);
			}
			if (this.a != PanelCaptionStyle.UseDefault)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), this.a);
			}
			info.AddValue(global::a.a("ᒲᓍ"), this.a);
			if (!this.a.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗ"), this.a);
			}
			if (!this.b.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒬᓊᓙᓝᓒᓘᓗ"), this.b);
			}
			if (!this.c.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓏᓘᒽᓎᓡᓝ"), this.c);
			}
			if (this.c != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗ"), this.c);
			}
			if (this.b != Color.Empty)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗᒬᓘᓕᓘᓛ"), this.b);
			}
			if (this.b != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕ"), this.b);
			}
			if (this.a != Color.Empty)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.c != -1)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒱᓎᓒᓐᓑᓝ"), this.c);
			}
			if (this.a != new Size(-1, -1))
			{
				info.AddValue(global::a.a("ᒶᓒᓗᓒᓖᓞᓖᒼᓒᓣᓎ"), this.a);
			}
			if (this.b != new Size(-1, -1))
			{
				info.AddValue(global::a.a("ᒶᓊᓡᓒᓖᓞᓖᒼᓒᓣᓎ"), this.b);
			}
			if (this.d != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓜᓒᓣᓎ"), this.d);
			}
			if (this.e != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒭᓛᓊᓐ"), this.e);
			}
			if (this.ShouldSerializeAllowPanelDrop())
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒭᓛᓘᓙ"), this.f);
			}
			if (this.g != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), this.g);
			}
			if (this.d)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓊᓙᓝᓒᓘᓗ"), this.d);
			}
			if (this.h != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), this.h);
			}
			if (this.e)
			{
				info.AddValue(global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎ"), this.e);
			}
			if (this.f)
			{
				info.AddValue(global::a.a("ᒬᓕᓘᓜᓎᓍ"), this.f);
			}
			if (this.y() && this.DockStyle != PanelDockStyle.Left)
			{
				info.AddValue(global::a.a("ᒭᓘᓌᓔᒼᓝᓢᓕᓎ"), this.DockStyle);
			}
			if (this.a != PanelDockState.Docked)
			{
				info.AddValue(global::a.a("ᒭᓘᓌᓔᒼᓝᓊᓝᓎ"), this.DockState);
			}
			if (this.Text != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.Text);
			}
			else if (this.c != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.c);
			}
			if (this.e != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒲᓗᓏᓘᒽᓎᓡᓝ"), this.e);
			}
			if (this.a != PanelTextAlignment.UseDefault)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.a != PanelImageAlignment.UseDefault)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.b != PanelTextAlignment.UseDefault)
			{
				info.AddValue(global::a.a("ᒲᓗᓏᓘᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.b);
			}
			if (base.Tag != null)
			{
				if (!(base.Tag is string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎ"), base.Tag.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒽᓊᓐ"), base.Tag);
			}
			string name = this.Name;
			if (this.Site != null)
			{
				name = this.Site.Name;
			}
			if (name != null && name.Length > 0)
			{
				info.AddValue(global::a.a("ᒷᓊᓖᓎ"), name);
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00011DDC File Offset: 0x0000FFDC
		internal object at()
		{
			return this.a;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00011DE4 File Offset: 0x0000FFE4
		internal void a(object A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00011DED File Offset: 0x0000FFED
		internal void a(UIPanelManager A_1, UIPanelGroup A_2)
		{
			this.ParentGroup = A_2;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000337 RID: 823 RVA: 0x00011DF6 File Offset: 0x0000FFF6
		// (set) Token: 0x06000338 RID: 824 RVA: 0x00011DFE File Offset: 0x0000FFFE
		public new string Name
		{
			get
			{
				return base.Name;
			}
			set
			{
				base.Name = value;
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00011E07 File Offset: 0x00010007
		internal void a(JNSI A_1)
		{
			this.k = true;
			this.b(A_1);
			this.k = false;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00011E1E File Offset: 0x0001001E
		internal JNSI au()
		{
			return this.a;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00011E28 File Offset: 0x00010028
		internal void b(JNSI A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					JNSI jnsi = this.a;
					this.a = A_1;
					jnsi.Panels.Remove(this);
				}
				this.a = A_1;
				if (this.a is UIPanelGroup)
				{
					this.ParentGroup = (UIPanelGroup)this.a;
					this.c(this.ParentGroup.DockState);
				}
				else
				{
					this.ParentGroup = null;
				}
				if (this.a == null && this.a != null)
				{
					this.a.j();
				}
				this.OnParentGroupChanged();
				this.L();
				this.ax();
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00011ECF File Offset: 0x000100CF
		protected override Size DefaultSize
		{
			get
			{
				return new Size(200, 200);
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00011EE0 File Offset: 0x000100E0
		internal int av()
		{
			JNSDL jnsdl = this.aw().a(this.au().GetPanelInfo(this.a));
			if (jnsdl != null)
			{
				return jnsdl.a();
			}
			return this.aw().a();
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00011F20 File Offset: 0x00010120
		internal void a(int A_1)
		{
			JNSDL jnsdl = this.aw().a(this.au().GetPanelInfo(this.a));
			if (jnsdl != null)
			{
				jnsdl.a(A_1);
				return;
			}
			this.aw().a(A_1);
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600033F RID: 831 RVA: 0x00011F61 File Offset: 0x00010161
		// (set) Token: 0x06000340 RID: 832 RVA: 0x00011F74 File Offset: 0x00010174
		[Description("Location of the panel when it acts as a floating panel.")]
		public Point FloatingLocation
		{
			get
			{
				return this.b.a().a();
			}
			set
			{
				if (this.FloatingLocation != value)
				{
					this.b.a().a(value);
					if (this.a != null && this.FloatingLocation != new Point(-1, -1))
					{
						this.a.Location = this.FloatingLocation;
					}
				}
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000341 RID: 833 RVA: 0x00011FD0 File Offset: 0x000101D0
		// (set) Token: 0x06000342 RID: 834 RVA: 0x00012005 File Offset: 0x00010205
		[Description("The size of a panel when its DockState is Floating.")]
		public Size FloatingSize
		{
			get
			{
				Size size = this.b.a().a();
				if (size == new Size(-1, -1))
				{
					return this.DefaultSize;
				}
				return size;
			}
			set
			{
				if (this.FloatingSize != value)
				{
					this.b.a().a(value);
					if (this.a != null)
					{
						this.a.Size = this.FloatingSize;
					}
				}
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0001203F File Offset: 0x0001023F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFloatingSize()
		{
			return this.b.a() == this.b && this.FloatingSize != this.DefaultSize;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00012067 File Offset: 0x00010267
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFloatingSize()
		{
			this.FloatingSize = this.DefaultSize;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00012075 File Offset: 0x00010275
		internal JNSDL aw()
		{
			if (this.a == PanelDockState.Docked)
			{
				return this.a;
			}
			return this.b;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0001208C File Offset: 0x0001028C
		private void ax()
		{
			if (!this.k)
			{
				if (this.a == null)
				{
					this.aw().b(null);
					return;
				}
				this.aw().b(this.a.GetPanelInfo(this.a));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000347 RID: 839 RVA: 0x000120C7 File Offset: 0x000102C7
		// (set) Token: 0x06000348 RID: 840 RVA: 0x000120CF File Offset: 0x000102CF
		[DefaultValue(PanelTextAlignment.UseDefault)]
		[Category("Caption")]
		[Description("Determines the alignment of the text in the panel caption.")]
		public PanelTextAlignment TextAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelTextAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.RefreshLayout();
				}
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00012104 File Offset: 0x00010304
		internal PanelTextAlignment ay()
		{
			if (this.a != PanelTextAlignment.UseDefault)
			{
				return this.a;
			}
			if (this.PanelManager == null)
			{
				return PanelTextAlignment.Near;
			}
			return this.PanelManager.DefaultPanelSettings.TextAlignment;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0001212F File Offset: 0x0001032F
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00012137 File Offset: 0x00010337
		[Category("Caption")]
		[DefaultValue(PanelImageAlignment.UseDefault)]
		[Description("Determines the alignment of the image in the panel caption.")]
		public PanelImageAlignment ImageAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelImageAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.RefreshLayout();
				}
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0001216C File Offset: 0x0001036C
		internal PanelImageAlignment az()
		{
			if (this.a != PanelImageAlignment.UseDefault)
			{
				return this.a;
			}
			if (this.PanelManager == null)
			{
				return PanelImageAlignment.Near;
			}
			return this.PanelManager.DefaultPanelSettings.ImageAlignment;
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00012197 File Offset: 0x00010397
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0001219F File Offset: 0x0001039F
		[DefaultValue(PanelTextAlignment.UseDefault)]
		[Description("Determines the alignment of the InfoText in the panel caption.")]
		[Category("Caption")]
		public PanelTextAlignment InfoTextAlignment
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelTextAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.RefreshLayout();
				}
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000121D4 File Offset: 0x000103D4
		internal PanelTextAlignment aA()
		{
			if (this.b != PanelTextAlignment.UseDefault)
			{
				return this.b;
			}
			if (this.PanelManager == null)
			{
				return PanelTextAlignment.Far;
			}
			return this.PanelManager.DefaultPanelSettings.InfoTextAlignment;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000350 RID: 848 RVA: 0x000121FF File Offset: 0x000103FF
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00012207 File Offset: 0x00010407
		[Description("Text to be displayed in the caption of a panel separated from the Panel's Text.")]
		[DefaultValue("")]
		[Category("Caption")]
		public string InfoText
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (this.e != value)
				{
					this.e = value;
					this.RefreshLayout();
				}
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00012230 File Offset: 0x00010430
		internal void aB()
		{
			Region region = new Region(base.ClientRectangle);
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				region.Exclude(control.Bounds);
			}
			base.Invalidate(region, false);
			region.Dispose();
		}

		// Token: 0x06000353 RID: 851 RVA: 0x000122A8 File Offset: 0x000104A8
		public virtual Size CalculateSize(Size clientSize)
		{
			Size result = clientSize;
			if (this.y() && this.I())
			{
				switch (this.DockStyle)
				{
				case PanelDockStyle.Left:
				case PanelDockStyle.Right:
					result.Width += this.ae();
					break;
				case PanelDockStyle.Top:
				case PanelDockStyle.Bottom:
					result.Height += this.ae();
					break;
				}
			}
			if (this.HasBorderPanel)
			{
				result.Width += 2;
				result.Height += 2;
			}
			if (this.a != null)
			{
				result.Height += this.a.a().Height - 1;
			}
			return result;
		}

		// Token: 0x04000090 RID: 144
		private object a;

		// Token: 0x04000091 RID: 145
		private bool a;

		// Token: 0x04000092 RID: 146
		private bool b;

		// Token: 0x04000093 RID: 147
		private UIAutoHideStrip a;

		// Token: 0x04000094 RID: 148
		private Rectangle a;

		// Token: 0x04000095 RID: 149
		internal JNSDN a;

		// Token: 0x04000096 RID: 150
		internal UIFloatingWindow a;

		// Token: 0x04000097 RID: 151
		private Rectangle b;

		// Token: 0x04000098 RID: 152
		private Rectangle c;

		// Token: 0x04000099 RID: 153
		private bool c;

		// Token: 0x0400009A RID: 154
		private TabDisplayMode a;

		// Token: 0x0400009B RID: 155
		private PanelCaptionDisplayMode a;

		// Token: 0x0400009C RID: 156
		private PanelCaptionStyle a;

		// Token: 0x0400009D RID: 157
		private InheritableBoolean a;

		// Token: 0x0400009E RID: 158
		private CaptionDoubleClickAction a;

		// Token: 0x0400009F RID: 159
		private UIStateStyles a;

		// Token: 0x040000A0 RID: 160
		private UIFormatStyle a;

		// Token: 0x040000A1 RID: 161
		private UIFormatStyle b;

		// Token: 0x040000A2 RID: 162
		private UIFormatStyle c;

		// Token: 0x040000A3 RID: 163
		private Image a;

		// Token: 0x040000A4 RID: 164
		private Icon a;

		// Token: 0x040000A5 RID: 165
		private int a;

		// Token: 0x040000A6 RID: 166
		private string a;

		// Token: 0x040000A7 RID: 167
		private Image b;

		// Token: 0x040000A8 RID: 168
		private Icon b;

		// Token: 0x040000A9 RID: 169
		private int b;

		// Token: 0x040000AA RID: 170
		private string b;

		// Token: 0x040000AB RID: 171
		private Guid a;

		// Token: 0x040000AC RID: 172
		private Color a;

		// Token: 0x040000AD RID: 173
		private bool d;

		// Token: 0x040000AE RID: 174
		private UIPanelCaptionContainer a;

		// Token: 0x040000AF RID: 175
		private InheritableBoolean b;

		// Token: 0x040000B0 RID: 176
		private Color b;

		// Token: 0x040000B1 RID: 177
		private InheritableBoolean c;

		// Token: 0x040000B2 RID: 178
		private Size a;

		// Token: 0x040000B3 RID: 179
		private Size b;

		// Token: 0x040000B4 RID: 180
		private int c;

		// Token: 0x040000B5 RID: 181
		private InheritableBoolean d;

		// Token: 0x040000B6 RID: 182
		private InheritableBoolean e;

		// Token: 0x040000B7 RID: 183
		private InheritableBoolean f;

		// Token: 0x040000B8 RID: 184
		private InheritableBoolean g;

		// Token: 0x040000B9 RID: 185
		private InheritableBoolean h;

		// Token: 0x040000BA RID: 186
		private InheritableBoolean i;

		// Token: 0x040000BB RID: 187
		private bool e;

		// Token: 0x040000BC RID: 188
		private bool f;

		// Token: 0x040000BD RID: 189
		private ActiveCaptionMode a;

		// Token: 0x040000BE RID: 190
		private PanelDockState a;

		// Token: 0x040000BF RID: 191
		private string c = global::a.a("");

		// Token: 0x040000C0 RID: 192
		private bool g;

		// Token: 0x040000C1 RID: 193
		private bool h;

		// Token: 0x040000C2 RID: 194
		internal UIPanelManager a;

		// Token: 0x040000C3 RID: 195
		private string d;

		// Token: 0x040000C4 RID: 196
		private ResizeMode a;

		// Token: 0x040000C5 RID: 197
		private Rectangle d;

		// Token: 0x040000C6 RID: 198
		private Rectangle e;

		// Token: 0x040000C7 RID: 199
		private Point a;

		// Token: 0x040000C8 RID: 200
		private JNSDJ a;

		// Token: 0x040000C9 RID: 201
		private bool i;

		// Token: 0x040000CA RID: 202
		private bool j;

		// Token: 0x040000CB RID: 203
		private JNSCC a;

		// Token: 0x040000CC RID: 204
		private ToolTip a;

		// Token: 0x040000CD RID: 205
		private Rectangle f;

		// Token: 0x040000CE RID: 206
		private JNSCM a;

		// Token: 0x040000CF RID: 207
		private JNSI a;

		// Token: 0x040000D0 RID: 208
		internal JNSDL a;

		// Token: 0x040000D1 RID: 209
		internal JNSDL b;

		// Token: 0x040000D2 RID: 210
		internal bool k;

		// Token: 0x040000D3 RID: 211
		private PanelTextAlignment a;

		// Token: 0x040000D4 RID: 212
		private PanelImageAlignment a;

		// Token: 0x040000D5 RID: 213
		private PanelTextAlignment b;

		// Token: 0x040000D6 RID: 214
		private string e;
	}
}
