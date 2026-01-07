using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200004D RID: 77
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class DefaultPanelSettings : IFormatStyleOwner, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000E38 RID: 3640 RVA: 0x00050EC0 File Offset: 0x0004F0C0
		internal DefaultPanelSettings(UIPanelManager panelManager)
		{
			this.b();
			this.a = panelManager;
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x00050ED8 File Offset: 0x0004F0D8
		private void a()
		{
			this.a.a = null;
			this.a = null;
			this.e.a = null;
			this.e = null;
			this.a.a = null;
			this.a = null;
			this.c.a = null;
			this.c = null;
			this.b.a = null;
			this.b = null;
			this.d.a = null;
			this.d = null;
			this.f.a = null;
			this.f = null;
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x00050F6C File Offset: 0x0004F16C
		private void b()
		{
			this.a = PanelImageAlignment.Near;
			this.a = PanelTextAlignment.Near;
			this.b = PanelTextAlignment.Far;
			this.a = new Size(0, 0);
			this.b = new Size(24, 24);
			this.a = TabDisplayMode.ImageAndTextOnSelected;
			this.b = TabDisplayMode.ImageAndText;
			this.a = TabAlignment.Bottom;
			this.a = CaptionDoubleClickAction.ToggleDockState;
			this.a = new UIStateStyles(this);
			this.e = new UIFormatStyle(this);
			this.a = true;
			this.a = PanelInnerAreaStyle.UseFormatStyle;
			this.ResetBorderCaptionColor();
			this.ResetBorderPanelColor();
			this.e = true;
			this.f = true;
			this.b = true;
			this.c = new Size(40, 40);
			this.d = new Size(0, 0);
			this.a = -1;
			this.c = true;
			this.d = true;
			this.a = ActiveCaptionMode.PanelFocus;
			this.a = PanelCaptionDisplayMode.ImageAndText;
			this.b = new UIFormatStyle(this);
			this.c = new UIFormatStyle(this);
			this.d = new UIFormatStyle(this);
			this.a = new UIFormatStyle(this);
			this.f = new UIFormatStyle(this);
			this.a = PanelCaptionStyle.Standard;
			this.a = null;
			this.b = null;
			this.c = null;
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x000510A4 File Offset: 0x0004F2A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a();
			this.b();
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x000510B4 File Offset: 0x0004F2B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return this.a.ShouldSerialize() || !this.e.a() || !this.a || this.a != PanelInnerAreaStyle.UseFormatStyle || this.ShouldSerializeBorderCaptionColor() || this.ShouldSerializeBorderPanelColor() || !this.e || !this.f || !this.b || this.c != new Size(40, 40) || this.d != new Size(0, 0) || this.a != -1 || !this.c || !this.d || this.a != PanelCaptionDisplayMode.ImageAndText || !this.b.a() || !this.c.a() || !this.d.a() || !this.a.a() || this.a != PanelCaptionStyle.Standard || this.a != CaptionDoubleClickAction.ToggleDockState || !this.a.IsEmpty || this.ShouldSerializeLargeImageSize() || this.b != PanelTextAlignment.Far || this.a != PanelTextAlignment.Near || this.a != PanelImageAlignment.Near || !this.f.a() || this.b != null || this.c != null || this.a != null;
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x00051238 File Offset: 0x0004F438
		// (set) Token: 0x06000E3E RID: 3646 RVA: 0x00051240 File Offset: 0x0004F440
		[Description("Determines which action is executed when the user double clicks the caption of a panel.")]
		[DefaultValue(CaptionDoubleClickAction.ToggleDockState)]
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

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x00051249 File Offset: 0x0004F449
		[Description("The UIStateStyles that holds the format styles used to the tabs of a panel group in their different states.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIStateStyles TabStateStyles
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x00051251 File Offset: 0x0004F451
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x0005125C File Offset: 0x0004F45C
		[DefaultValue(ActiveCaptionMode.PanelFocus)]
		[Description("Determines when the panel should paints its caption bar using the active caption style.")]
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
				if (value == ActiveCaptionMode.UseDefault)
				{
					value = ActiveCaptionMode.PanelFocus;
				}
				if (this.a != value)
				{
					this.a = value;
					this.a(global::a.a("ᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗᒶᓘᓍᓎ"));
				}
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x000512AC File Offset: 0x0004F4AC
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x000512B4 File Offset: 0x0004F4B4
		[Description("Determines whether the active panels should use the ActiveCaptionFormatStyle to draw its caption bar.")]
		[Obsolete("This property is obsolete. Use ActiveCaptionMode property instead.")]
		[Browsable(false)]
		[DefaultValue(true)]
		[Localizable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool UseActiveCaptionStyle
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
					if (value)
					{
						this.ActiveCaptionMode = ActiveCaptionMode.PanelFocus;
						return;
					}
					this.ActiveCaptionMode = ActiveCaptionMode.Never;
				}
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x000512D8 File Offset: 0x0004F4D8
		// (set) Token: 0x06000E45 RID: 3653 RVA: 0x000512E0 File Offset: 0x0004F4E0
		[Description("Determines how the inner area of a panel is drawn.")]
		[DefaultValue(PanelInnerAreaStyle.UseFormatStyle)]
		[Localizable(false)]
		public PanelInnerAreaStyle InnerAreaStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelInnerAreaStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == PanelInnerAreaStyle.UseDefault)
				{
					value = PanelInnerAreaStyle.UseFormatStyle;
				}
				if (this.a != value)
				{
					this.a = value;
					this.a(global::a.a("ᒲᓗᓗᓎᓛᒪᓛᓎᓊᒼᓝᓢᓕᓎ"));
				}
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x00051330 File Offset: 0x0004F530
		// (set) Token: 0x06000E47 RID: 3655 RVA: 0x00051338 File Offset: 0x0004F538
		[Localizable(false)]
		[Description("Determines which predefined style will be used to draw the background of the caption bar in a panel.")]
		[DefaultValue(PanelCaptionStyle.Standard)]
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
				if (value == PanelCaptionStyle.UseDefault)
				{
					value = PanelCaptionStyle.Standard;
				}
				if (value != this.a)
				{
					this.a = value;
					this.a(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒼᓝᓢᓕᓎ"));
				}
			}
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x00051388 File Offset: 0x0004F588
		private void a(string A_1)
		{
			if (this.a != null)
			{
				this.a.a(A_1);
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0005139E File Offset: 0x0004F59E
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x000513A6 File Offset: 0x0004F5A6
		[Localizable(true)]
		[DefaultValue(true)]
		[Description("Indicates whether the caption of a panel is drawn with a border around it.")]
		public bool BorderCaption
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
					this.a(global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗ"));
				}
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x000513C8 File Offset: 0x0004F5C8
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x000513D0 File Offset: 0x0004F5D0
		[Localizable(false)]
		[DefaultValue(PanelCaptionDisplayMode.ImageAndText)]
		[Description("Determines what is displayed in the caption bar of a panel.")]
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
				if (value == PanelCaptionDisplayMode.UseDefault)
				{
					value = PanelCaptionDisplayMode.ImageAndText;
				}
				if (this.a != value)
				{
					this.a = value;
					this.a(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒭᓒᓜᓙᓕᓊᓢᒶᓘᓍᓎ"));
				}
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00051420 File Offset: 0x0004F620
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x00051428 File Offset: 0x0004F628
		[Description("Indicates whether the panels are drawn with a border around it.")]
		[DefaultValue(true)]
		public bool BorderPanel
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
					this.a(global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕ"));
				}
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x0005144A File Offset: 0x0004F64A
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x00051452 File Offset: 0x0004F652
		[Description("Indicates whether the caption bar is shown.")]
		[DefaultValue(true)]
		[Localizable(true)]
		public bool CaptionVisible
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
					this.a(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒿᓒᓜᓒᓋᓕᓎ"));
				}
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x00051474 File Offset: 0x0004F674
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x0005147C File Offset: 0x0004F67C
		[Description("Indicates whether the close button is visible.")]
		[DefaultValue(true)]
		[Localizable(true)]
		public bool CloseButtonVisible
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.a(global::a.a("ᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"));
				}
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x0005149E File Offset: 0x0004F69E
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x000514A6 File Offset: 0x0004F6A6
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[Description("Represents the custom image that will be displayed in the close button.")]
		[DefaultValue(null)]
		public Image CloseButtonImage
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
					this.a(global::a.a("ᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎ"));
				}
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x000514C8 File Offset: 0x0004F6C8
		// (set) Token: 0x06000E56 RID: 3670 RVA: 0x000514D0 File Offset: 0x0004F6D0
		[DefaultValue(null)]
		[Description("Represents the custom image that will be displayed in the pin button.")]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		public Image PinButtonImage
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
					this.a(global::a.a("ᒹᓒᓗᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎ"));
				}
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x000514F2 File Offset: 0x0004F6F2
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x000514FA File Offset: 0x0004F6FA
		[DefaultValue(null)]
		[Description("Represents the custom image that will be displayed in the unpin button.")]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		public Image UnpinButtonImage
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.a(global::a.a("ᒾᓗᓙᓒᓗᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎ"));
				}
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0005151C File Offset: 0x0004F71C
		// (set) Token: 0x06000E5A RID: 3674 RVA: 0x00051524 File Offset: 0x0004F724
		[Description("Indicates whether the auto hide button is visible.")]
		[Localizable(true)]
		[DefaultValue(true)]
		public bool AutoHideButtonVisible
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
					this.a(global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"));
				}
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x00051546 File Offset: 0x0004F746
		// (set) Token: 0x06000E5C RID: 3676 RVA: 0x00051550 File Offset: 0x0004F750
		[Localizable(true)]
		[Description("Default minimum size for panels.")]
		public Size MinimumSize
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value.Height < -1 || value.Width < -1)
				{
					throw new ArgumentException(global::a.a("ᒶᓒᓗᓒᓖᓞᓖᒉᒼᓒᓣᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒙᒗᒉᓘᓛᒉᒖᒚᒉᓝᓘᒉᓞᓜᓎᒉᓝᓑᓎᒉᓍᓎᓏᓊᓞᓕᓝᒉᓖᓒᓗᓒᓖᓞᓖᒉᒑᓝᓑᓎᒉᓜᓒᓣᓎᒉᓘᓏᒉᓝᓑᓎᒉᓙᓊᓗᓎᓕᒉᓌᓊᓙᓝᓒᓘᓗᒒᒗ"));
				}
				if (value != this.c)
				{
					this.c = value;
					this.a(global::a.a("ᒶᓒᓗᓒᓖᓞᓖᒼᓒᓣᓎ"));
				}
			}
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x000515A6 File Offset: 0x0004F7A6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMinimumSize()
		{
			return this.c != new Size(40, 40);
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x000515BC File Offset: 0x0004F7BC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMinimumSize()
		{
			this.MinimumSize = new Size(0, 0);
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x000515CB File Offset: 0x0004F7CB
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x000515D4 File Offset: 0x0004F7D4
		[Localizable(true)]
		[Description("Default maximum size for panels.")]
		public Size MaximumSize
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value.Height < 0 || value.Width < 0)
				{
					throw new ArgumentException(global::a.a("ᒶᓊᓡᓒᓖᓞᓖᒉᒼᓒᓣᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒙᒗ"));
				}
				if (value != this.d)
				{
					this.d = value;
					this.a(global::a.a("ᒶᓊᓡᓒᓖᓞᓖᒼᓒᓣᓎ"));
				}
			}
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0005162A File Offset: 0x0004F82A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMaximumSize()
		{
			return this.d != new Size(0, 0);
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0005163E File Offset: 0x0004F83E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMaximumSize()
		{
			this.MaximumSize = new Size(0, 0);
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x0005164D File Offset: 0x0004F84D
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x00051655 File Offset: 0x0004F855
		[Description("The default height of the caption bar in a panel or -1 to size the caption automatically.")]
		[DefaultValue(-1)]
		[Localizable(true)]
		public int CaptionHeight
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒱᓎᓒᓐᓑᓝᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒙᒉᓘᓛᒉᓞᓜᓎᒉᒖᒚᒉᓝᓘᒉᓜᓙᓎᓌᓒᓏᓢᒉᓊᓞᓝᓘᒉᓜᓒᓣᓎᒉᓒᓗᒉᓙᓊᓗᓎᓕᒉᓌᓊᓙᓝᓒᓘᓗᓜᒗ"));
				}
				if (value != this.a)
				{
					this.a = value;
					this.a(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒱᓎᓒᓐᓑᓝ"));
				}
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x0005168B File Offset: 0x0004F88B
		[Description("Settings used to draw the caption bar of panels with CaptionStyle 'Standard'.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle CaptionFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x00051693 File Offset: 0x0004F893
		[Description("Settings used to draw the info text in the caption bar a panel.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle InfoTextFormatStyle
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x0005169B File Offset: 0x0004F89B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Settings used to draw the inner area of panels with InnerAreaStyle defined as 'UseFormatStyle'.")]
		public UIFormatStyle InnerContainerFormatStyle
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x000516A3 File Offset: 0x0004F8A3
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Settings used to draw the caption bar of panels with CaptionStyle 'Dark'.")]
		public UIFormatStyle DarkCaptionFormatStyle
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x000516AB File Offset: 0x0004F8AB
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Settings used to draw the caption bar of panels with CaptionStyle 'Light'.")]
		public UIFormatStyle LightCaptionFormatStyle
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x000516B3 File Offset: 0x0004F8B3
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("FormatStyles")]
		[Description("Settings used to draw the caption bar of an active panel.")]
		public UIFormatStyle ActiveCaptionFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x000516BB File Offset: 0x0004F8BB
		// (set) Token: 0x06000E6C RID: 3692 RVA: 0x000516DE File Offset: 0x0004F8DE
		[Description("Indicates the border color of a panel.")]
		public Color BorderPanelColor
		{
			get
			{
				if (this.b.IsEmpty)
				{
					return this.a.GetDefaultColor(PanelColors.Border);
				}
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.a(global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕᒬᓘᓕᓘᓛ"));
				}
			}
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00051705 File Offset: 0x0004F905
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBorderPanelColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x00051715 File Offset: 0x0004F915
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBorderPanelColor()
		{
			this.b = Color.Empty;
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00051722 File Offset: 0x0004F922
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x00051745 File Offset: 0x0004F945
		[Description("Indicates the border color of the caption bar in a panel.")]
		public Color BorderCaptionColor
		{
			get
			{
				if (this.a.IsEmpty)
				{
					return this.a.GetDefaultColor(PanelColors.Border);
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a(global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗᒬᓘᓕᓘᓛ"));
				}
			}
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x0005176C File Offset: 0x0004F96C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBorderCaptionColor()
		{
			return this.a != Color.Empty;
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x0005177E File Offset: 0x0004F97E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBorderCaptionColor()
		{
			this.BorderCaptionColor = Color.Empty;
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x0005178B File Offset: 0x0004F98B
		void IFormatStyleOwner.PropertyChange()
		{
			this.a(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"));
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x0005179D File Offset: 0x0004F99D
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x000517A0 File Offset: 0x0004F9A0
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x000517A8 File Offset: 0x0004F9A8
		[Localizable(false)]
		[DefaultValue(TabDisplayMode.ImageAndText)]
		[Description("Specifies the how the tab pages will be drawn on a tab group.")]
		public TabDisplayMode TabDisplay
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TabDisplayMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == TabDisplayMode.UseDefault)
				{
					value = TabDisplayMode.ImageAndText;
				}
				if (this.b != value)
				{
					this.b = value;
					this.a(global::a.a("ᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"));
				}
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x000517F8 File Offset: 0x0004F9F8
		// (set) Token: 0x06000E78 RID: 3704 RVA: 0x00051800 File Offset: 0x0004FA00
		[Localizable(false)]
		[DefaultValue(TabAlignment.Bottom)]
		[Description("Specifies the area of the panel group where the tabs are aligned.")]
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
				if (value == TabAlignment.UseDefault)
				{
					value = TabAlignment.Bottom;
				}
				if (this.a != value)
				{
					this.a = value;
					this.a(global::a.a("ᒽᓊᓋᒪᓕᓒᓐᓗᓖᓎᓗᓝ"));
				}
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00051850 File Offset: 0x0004FA50
		// (set) Token: 0x06000E7A RID: 3706 RVA: 0x00051858 File Offset: 0x0004FA58
		[Localizable(false)]
		[DefaultValue(TabDisplayMode.ImageAndTextOnSelected)]
		[Description("Determines how tabs are displayed in an autohide strip.")]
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
				if (value == TabDisplayMode.UseDefault)
				{
					value = TabDisplayMode.ImageAndTextOnSelected;
				}
				if (this.a != value)
				{
					this.a = value;
					this.a(global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"));
				}
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x000518A8 File Offset: 0x0004FAA8
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x000518B0 File Offset: 0x0004FAB0
		[Description("The size used to draw images and icons on panels")]
		[Localizable(true)]
		public Size ImageSize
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
					this.a(global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"));
				}
			}
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x000518D7 File Offset: 0x0004FAD7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageSize()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x000518E7 File Offset: 0x0004FAE7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageSize()
		{
			this.ImageSize = new Size(0, 0);
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x000518F6 File Offset: 0x0004FAF6
		// (set) Token: 0x06000E80 RID: 3712 RVA: 0x000518FE File Offset: 0x0004FAFE
		[Description("The size used to draw images and icons on panel buttons of an Outlook Navigator Group.")]
		[Localizable(true)]
		public Size LargeImageSize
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
					this.a(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒼᓒᓣᓎ"));
				}
			}
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x00051925 File Offset: 0x0004FB25
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeImageSize()
		{
			return this.b.Width != 24 || this.b.Height != 24;
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x0005194A File Offset: 0x0004FB4A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeImageSize()
		{
			this.LargeImageSize = new Size(24, 24);
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x0005195B File Offset: 0x0004FB5B
		// (set) Token: 0x06000E84 RID: 3716 RVA: 0x00051964 File Offset: 0x0004FB64
		[DefaultValue(PanelTextAlignment.Near)]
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
				if (value == PanelTextAlignment.UseDefault)
				{
					value = PanelTextAlignment.Near;
				}
				if (value != this.a)
				{
					this.a = value;
					this.a(global::a.a("ᒹᓊᓗᓎᓕᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"));
				}
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x000519B4 File Offset: 0x0004FBB4
		// (set) Token: 0x06000E86 RID: 3718 RVA: 0x000519BC File Offset: 0x0004FBBC
		[Description("Determines the alignment of the image in the panel caption.")]
		[DefaultValue(PanelImageAlignment.Near)]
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
				if (value == PanelImageAlignment.UseDefault)
				{
					value = PanelImageAlignment.Near;
				}
				if (value != this.a)
				{
					this.a = value;
					this.a(global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"));
				}
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x00051A0C File Offset: 0x0004FC0C
		// (set) Token: 0x06000E88 RID: 3720 RVA: 0x00051A14 File Offset: 0x0004FC14
		[Description("Determines the alignment of the InfoText in the panel caption.")]
		[DefaultValue(PanelTextAlignment.Far)]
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
				if (value == PanelTextAlignment.UseDefault)
				{
					value = PanelTextAlignment.Far;
				}
				if (value != this.b)
				{
					this.b = value;
					this.a(global::a.a("ᒲᓗᓏᓘᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"));
				}
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x00051A64 File Offset: 0x0004FC64
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x00051A67 File Offset: 0x0004FC67
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x00051A6A File Offset: 0x0004FC6A
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x00051A70 File Offset: 0x0004FC70
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			PropertyValue propertyValue = reader[global::a.a("ᒽᓊᓋᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.Reset();
			}
			propertyValue = reader[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓗᓎᓛᒬᓘᓗᓝᓊᓒᓗᓎᓛ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.e);
			}
			else
			{
				this.e.Reset();
			}
			propertyValue = reader[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒬᓊᓙᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b);
			}
			else
			{
				this.b.Reset();
			}
			propertyValue = reader[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒭᓊᓛᓔᒬᓊᓙᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.c);
			}
			else
			{
				this.c.Reset();
			}
			propertyValue = reader[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒵᓒᓐᓑᓝᒬᓊᓙᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.d);
			}
			else
			{
				this.d.Reset();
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
			propertyValue = reader[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓏᓘᒽᓎᓡᓝ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.f);
			}
			else
			{
				this.f.Reset();
			}
			this.a = (ActiveCaptionMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗᒶᓘᓍᓎ"), typeof(ActiveCaptionMode), ActiveCaptionMode.PanelFocus);
			this.a = (TabDisplayMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"), typeof(TabDisplayMode), TabDisplayMode.ImageAndTextOnSelected);
			this.b = (TabDisplayMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"), typeof(TabDisplayMode), TabDisplayMode.ImageAndText);
			this.a = (TabAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓋᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(TabAlignment), TabAlignment.Bottom);
			this.UseActiveCaptionStyle = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒾᓜᓎᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗᒼᓝᓢᓕᓎ"), typeof(bool), true);
			this.a = (CaptionDoubleClickAction)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒭᓘᓞᓋᓕᓎᒬᓕᓒᓌᓔᒪᓌᓝᓒᓘᓗ"), typeof(CaptionDoubleClickAction), CaptionDoubleClickAction.ToggleDockState);
			this.a = (PanelInnerAreaStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓗᓗᓎᓛᒪᓛᓎᓊᒼᓝᓢᓕᓎ"), typeof(PanelInnerAreaStyle), PanelInnerAreaStyle.UseFormatStyle);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.e = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗ"), typeof(bool), true);
			this.f = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕ"), typeof(bool), true);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.c = (Size)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓒᓗᓒᓖᓞᓖᒼᓒᓣᓎ"), typeof(Size), new Size(40, 40));
			this.d = (Size)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓊᓡᓒᓖᓞᓖᒼᓒᓣᓎ"), typeof(Size), new Size(0, 0));
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒱᓎᓒᓐᓑᓝ"), typeof(int), -1);
			this.c = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.d = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.a = (PanelCaptionDisplayMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒭᓒᓜᓙᓕᓊᓢᒶᓘᓍᓎ"), typeof(PanelCaptionDisplayMode), PanelCaptionDisplayMode.ImageAndText);
			this.a = (PanelCaptionStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒼᓝᓢᓕᓎ"), typeof(PanelCaptionStyle), PanelCaptionStyle.Standard);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), new Size(0, 0));
			this.b = (Size)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), new Size(24, 24));
			this.a = (PanelTextAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(PanelTextAlignment), PanelTextAlignment.Near);
			this.b = (PanelTextAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓗᓏᓘᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(PanelTextAlignment), PanelTextAlignment.Far);
			this.a = (PanelImageAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(PanelImageAlignment), PanelImageAlignment.Near);
			this.b = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓒᓗᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.c = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒾᓗᓙᓒᓗᒫᓞᓝᓝᓘᓗᒲᓊᓖᓐᓎ"), typeof(Image), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎ"), typeof(Image), null);
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x00052058 File Offset: 0x00050258
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (!this.a.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != ActiveCaptionMode.PanelFocus)
			{
				info.AddValue(global::a.a("ᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗᒶᓘᓍᓎ"), this.a);
			}
			if (!this.d)
			{
				info.AddValue(global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), this.d);
			}
			if (this.a != TabDisplayMode.ImageAndTextOnSelected)
			{
				info.AddValue(global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"), this.a);
			}
			if (!this.e)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗ"), this.e);
			}
			if (this.a != Color.Empty)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗᒬᓘᓕᓘᓛ"), this.a);
			}
			if (!this.f)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕ"), this.f);
			}
			if (this.b != Color.Empty)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕᒬᓘᓕᓘᓛ"), this.b);
			}
			if (!this.c.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒭᓊᓛᓔᒬᓊᓙᓝᓒᓘᓗ"), this.c);
			}
			if (!this.f.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓏᓘᒽᓎᓡᓝ"), this.f);
			}
			if (this.a != PanelCaptionDisplayMode.ImageAndText)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒭᓒᓜᓙᓕᓊᓢᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != CaptionDoubleClickAction.ToggleDockState)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒭᓘᓞᓋᓕᓎᒬᓕᓒᓌᓔᒪᓌᓝᓒᓘᓗ"), this.a);
			}
			if (!this.b.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒬᓊᓙᓝᓒᓘᓗ"), this.b);
			}
			if (!this.d.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒵᓒᓐᓑᓝᒬᓊᓙᓝᓒᓘᓗ"), this.d);
			}
			if (!this.b)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), this.b);
			}
			if (!this.c)
			{
				info.AddValue(global::a.a("ᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), this.c);
			}
			if (!this.e.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓗᓎᓛᒬᓘᓗᓝᓊᓒᓗᓎᓛ"), this.e);
			}
			if (this.c != new Size(40, 40))
			{
				info.AddValue(global::a.a("ᒶᓒᓗᓒᓖᓞᓖᒼᓒᓣᓎ"), this.c);
			}
			if (this.d != new Size(0, 0))
			{
				info.AddValue(global::a.a("ᒶᓊᓡᓒᓖᓞᓖᒼᓒᓣᓎ"), this.d);
			}
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒱᓎᓒᓐᓑᓝ"), this.a);
			}
			if (this.a != PanelCaptionStyle.Standard)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != PanelInnerAreaStyle.UseFormatStyle)
			{
				info.AddValue(global::a.a("ᒲᓗᓗᓎᓛᒪᓛᓎᓊᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != TabAlignment.Bottom)
			{
				info.AddValue(global::a.a("ᒽᓊᓋᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.b != TabDisplayMode.ImageAndText)
			{
				info.AddValue(global::a.a("ᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"), this.b);
			}
			if (this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒽᓊᓋᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (!this.a.IsEmpty)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.a);
			}
			if (this.ShouldSerializeLargeImageSize())
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.b);
			}
			if (this.a != PanelTextAlignment.Near)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.a != PanelImageAlignment.Near)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.b != PanelTextAlignment.Far)
			{
				info.AddValue(global::a.a("ᒲᓗᓏᓘᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.b);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒹᓒᓗᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎ"), this.b);
			}
			if (this.c != null)
			{
				info.AddValue(global::a.a("ᒾᓗᓙᓒᓗᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎ"), this.c);
			}
		}

		// Token: 0x0400050C RID: 1292
		private Size a;

		// Token: 0x0400050D RID: 1293
		private Size b;

		// Token: 0x0400050E RID: 1294
		private TabDisplayMode a;

		// Token: 0x0400050F RID: 1295
		private TabDisplayMode b;

		// Token: 0x04000510 RID: 1296
		private TabAlignment a;

		// Token: 0x04000511 RID: 1297
		private bool a;

		// Token: 0x04000512 RID: 1298
		private PanelInnerAreaStyle a;

		// Token: 0x04000513 RID: 1299
		private PanelCaptionStyle a;

		// Token: 0x04000514 RID: 1300
		private UIPanelManager a;

		// Token: 0x04000515 RID: 1301
		private bool b;

		// Token: 0x04000516 RID: 1302
		private bool c;

		// Token: 0x04000517 RID: 1303
		private bool d;

		// Token: 0x04000518 RID: 1304
		private Size c;

		// Token: 0x04000519 RID: 1305
		private Size d;

		// Token: 0x0400051A RID: 1306
		private UIFormatStyle a;

		// Token: 0x0400051B RID: 1307
		private UIFormatStyle b;

		// Token: 0x0400051C RID: 1308
		private UIFormatStyle c;

		// Token: 0x0400051D RID: 1309
		private UIFormatStyle d;

		// Token: 0x0400051E RID: 1310
		private UIFormatStyle e;

		// Token: 0x0400051F RID: 1311
		private UIFormatStyle f;

		// Token: 0x04000520 RID: 1312
		private UIStateStyles a;

		// Token: 0x04000521 RID: 1313
		private Color a;

		// Token: 0x04000522 RID: 1314
		private Color b;

		// Token: 0x04000523 RID: 1315
		private bool e;

		// Token: 0x04000524 RID: 1316
		private bool f;

		// Token: 0x04000525 RID: 1317
		private ActiveCaptionMode a;

		// Token: 0x04000526 RID: 1318
		private PanelCaptionDisplayMode a;

		// Token: 0x04000527 RID: 1319
		private CaptionDoubleClickAction a;

		// Token: 0x04000528 RID: 1320
		private int a;

		// Token: 0x04000529 RID: 1321
		private PanelTextAlignment a;

		// Token: 0x0400052A RID: 1322
		private PanelImageAlignment a;

		// Token: 0x0400052B RID: 1323
		private Image a;

		// Token: 0x0400052C RID: 1324
		private Image b;

		// Token: 0x0400052D RID: 1325
		private Image c;

		// Token: 0x0400052E RID: 1326
		private PanelTextAlignment b;
	}
}
