using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.EditControls.Design;
using Janus.Windows.UI;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000B0 RID: 176
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[Designer(typeof(BaseEditControlDesigner))]
	public class UIButton : Control, IFormatStyleOwner, IButtonControl, ISupportVisualStyles, JNSAA
	{
		// Token: 0x060014A0 RID: 5280 RVA: 0x00083224 File Offset: 0x00081424
		public UIButton()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				this.b();
			}
			this.c();
			this.a = new UIFormatStyle(this);
			this.a = new UIStateStyles(this);
			this.a = new JNSCY();
			this.a.a(this.VisualStyle, this.e());
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.Selectable, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			base.SetStyle(ControlStyles.StandardClick, true);
			base.SetStyle(ControlStyles.StandardDoubleClick, false);
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x0008341A File Offset: 0x0008161A
		private void a(object A_1, EventArgs A_2)
		{
			base.Invalidate();
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x00083424 File Offset: 0x00081624
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			this.q();
			base.Dispose(disposing);
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x0008348B File Offset: 0x0008168B
		internal UIBarsLicenseProvider.b a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x000834A4 File Offset: 0x000816A4
		internal void b()
		{
			if (UIButton.a)
			{
				return;
			}
			if (LicenseManager.CurrentContext.UsageMode == LicenseUsageMode.Runtime)
			{
				lock (typeof(LicenseManager))
				{
					LicenseContext currentContext = LicenseManager.CurrentContext;
					try
					{
						LicenseManager.CurrentContext = new JNSBH();
						LicenseManager.LockContext(UIButton.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIButton), this);
						if (this.a != null)
						{
							UIButton.a = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UIButton.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIButton), this);
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060014A5 RID: 5285 RVA: 0x0008356C File Offset: 0x0008176C
		// (set) Token: 0x060014A6 RID: 5286 RVA: 0x00083574 File Offset: 0x00081774
		[Description("The dialog result produced in a modal form by clicking the button.")]
		[DefaultValue(DialogResult.None)]
		public DialogResult DialogResult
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

		// Token: 0x060014A7 RID: 5287 RVA: 0x0008357D File Offset: 0x0008177D
		public void NotifyDefault(bool value)
		{
			this.b = value;
			if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Standard)
			{
				this.l();
				return;
			}
			base.Invalidate();
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x0008359C File Offset: 0x0008179C
		public void PerformClick()
		{
			if (!base.Enabled)
			{
				return;
			}
			Control control = JNSBD.b(this);
			while (control != null)
			{
				if (control is ContainerControl)
				{
					ContainerControl containerControl = (ContainerControl)control;
					if (!containerControl.Validate())
					{
						return;
					}
					break;
				}
				else
				{
					control = JNSBD.b(control);
				}
			}
			if (this.n() == ButtonStyle.DropDown && this.a != null)
			{
				this.DropDown();
			}
			this.b(true);
			this.OnClick(EventArgs.Empty);
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x00083606 File Offset: 0x00081806
		private void c()
		{
			this.a = new Container();
			base.Size = new Size(75, 23);
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x00083622 File Offset: 0x00081822
		void IFormatStyleOwner.PropertyChange()
		{
			this.l();
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x0008362A File Offset: 0x0008182A
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060014AC RID: 5292 RVA: 0x0008362D File Offset: 0x0008182D
		// (set) Token: 0x060014AD RID: 5293 RVA: 0x00083635 File Offset: 0x00081835
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return this.ColorScheme;
			}
			set
			{
				this.ColorScheme = value;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x0008363E File Offset: 0x0008183E
		// (set) Token: 0x060014AF RID: 5295 RVA: 0x00083646 File Offset: 0x00081846
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
		{
			get
			{
				return this.VisualStyleManager;
			}
			set
			{
				this.VisualStyleManager = value;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x0008364F File Offset: 0x0008184F
		int JNSAA.Offset
		{
			get
			{
				if (!this.c.IsEmpty)
				{
					return this.c.Bottom - 4;
				}
				return 0;
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x0008366D File Offset: 0x0008186D
		// (set) Token: 0x060014B2 RID: 5298 RVA: 0x00083675 File Offset: 0x00081875
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060014B3 RID: 5299 RVA: 0x0008367E File Offset: 0x0008187E
		// (set) Token: 0x060014B4 RID: 5300 RVA: 0x00083686 File Offset: 0x00081886
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060014B5 RID: 5301 RVA: 0x0008368F File Offset: 0x0008188F
		// (set) Token: 0x060014B6 RID: 5302 RVA: 0x00083697 File Offset: 0x00081897
		[Description("Indicates whether the control automatically wraps words to the beginning of the next line when necessary.")]
		[DefaultValue(true)]
		public bool WordWrap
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
					this.l();
				}
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x000836AF File Offset: 0x000818AF
		// (set) Token: 0x060014B8 RID: 5304 RVA: 0x000836B7 File Offset: 0x000818B7
		[Description("Represents the image that is displayed on the button control.")]
		[DefaultValue(null)]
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
					this.l();
				}
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x000836CF File Offset: 0x000818CF
		// (set) Token: 0x060014BA RID: 5306 RVA: 0x000836D7 File Offset: 0x000818D7
		[DefaultValue(null)]
		[Description("Represents the Icon displayed on the button.")]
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
					this.l();
				}
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x000836EF File Offset: 0x000818EF
		// (set) Token: 0x060014BC RID: 5308 RVA: 0x000836F7 File Offset: 0x000818F7
		[Localizable(true)]
		[Description("The size used to draw images and icons on panels")]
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
					this.l();
				}
			}
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x00083714 File Offset: 0x00081914
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageSize()
		{
			return this.a.Width != 16 || this.a.Height != 16;
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x00083739 File Offset: 0x00081939
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageSize()
		{
			this.ImageSize = new Size(16, 16);
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x0008374A File Offset: 0x0008194A
		// (set) Token: 0x060014C0 RID: 5312 RVA: 0x00083752 File Offset: 0x00081952
		[DefaultValue(ButtonStyle.Default)]
		[Description("Specifies the style and behavior of the button")]
		public ButtonStyle ButtonStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ButtonStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.l();
				}
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x00083787 File Offset: 0x00081987
		// (set) Token: 0x060014C2 RID: 5314 RVA: 0x0008378F File Offset: 0x0008198F
		[DefaultValue(null)]
		[Description("The image list to get the image to display in the face of the control.")]
		public ImageList ImageList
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
					this.l();
				}
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x000837A7 File Offset: 0x000819A7
		// (set) Token: 0x060014C4 RID: 5316 RVA: 0x000837AF File Offset: 0x000819AF
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[DefaultValue(-1)]
		[Localizable(true)]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Description("The index of the image in the image list to display in the face of the control.")]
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
					if (this.a != null)
					{
						this.l();
					}
				}
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x000837DF File Offset: 0x000819DF
		// (set) Token: 0x060014C6 RID: 5318 RVA: 0x000837E7 File Offset: 0x000819E7
		[Localizable(true)]
		[Description("The key accessor for the image in the ImageList displayed on the face of the control.")]
		[DefaultValue("")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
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
					if (this.a != null)
					{
						this.l();
					}
				}
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x00083822 File Offset: 0x00081A22
		// (set) Token: 0x060014C8 RID: 5320 RVA: 0x0008382A File Offset: 0x00081A2A
		[Localizable(true)]
		[Description("Represents the image list index value of the image displayed by the control when the mouse is over it.")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		public int HotImageIndex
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
					if (this.ImageList != null)
					{
						this.l();
					}
				}
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x0008385A File Offset: 0x00081A5A
		// (set) Token: 0x060014CA RID: 5322 RVA: 0x00083862 File Offset: 0x00081A62
		[Description("The key accessor for the image in the ImageList displayed by the control when the mouse is over it.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Localizable(true)]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		public string HotImageKey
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
					if (this.ImageList != null)
					{
						this.l();
					}
				}
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x0008389D File Offset: 0x00081A9D
		// (set) Token: 0x060014CC RID: 5324 RVA: 0x000838A5 File Offset: 0x00081AA5
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Description("Represents the image list index value of the image displayed by the button when it is disabled.")]
		[Localizable(true)]
		public int DisabledImageIndex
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
					this.c = global::a.a("");
					if (!base.Enabled && this.ImageList != null)
					{
						this.l();
					}
				}
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x000838DD File Offset: 0x00081ADD
		// (set) Token: 0x060014CE RID: 5326 RVA: 0x000838E8 File Offset: 0x00081AE8
		[Description("The key accessor for the image in the ImageList displayed by the button when it is disabled.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[Localizable(true)]
		[DefaultValue("")]
		public string DisabledImageKey
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.c != value)
				{
					this.c = value;
					this.c = -1;
					if (!base.Enabled && this.ImageList != null)
					{
						this.l();
					}
				}
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x00083936 File Offset: 0x00081B36
		// (set) Token: 0x060014D0 RID: 5328 RVA: 0x0008393E File Offset: 0x00081B3E
		[Localizable(true)]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[Description("The image list index value of the image displayed by the control when it is pressed.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		public int PressedImageIndex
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
					this.d = global::a.a("");
					if (this.ImageList != null)
					{
						this.l();
					}
				}
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060014D1 RID: 5329 RVA: 0x0008396E File Offset: 0x00081B6E
		// (set) Token: 0x060014D2 RID: 5330 RVA: 0x00083976 File Offset: 0x00081B76
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Description("The key accessor for the image in the ImageList displayed by the control when it is pressed.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Localizable(true)]
		public string PressedImageKey
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.d != value)
				{
					this.d = value;
					this.d = -1;
					if (this.ImageList != null)
					{
						this.l();
					}
				}
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060014D3 RID: 5331 RVA: 0x000839B1 File Offset: 0x00081BB1
		// (set) Token: 0x060014D4 RID: 5332 RVA: 0x000839B9 File Offset: 0x00081BB9
		[DefaultValue(TextAlignment.Center)]
		[Localizable(false)]
		[Description("Determines the horizontal alignment of the text.")]
		public TextAlignment TextHorizontalAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new ArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.l();
				}
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060014D5 RID: 5333 RVA: 0x000839EE File Offset: 0x00081BEE
		// (set) Token: 0x060014D6 RID: 5334 RVA: 0x000839F6 File Offset: 0x00081BF6
		[Localizable(false)]
		[Description("Determines the vertical alignment of the text.")]
		[DefaultValue(TextAlignment.Center)]
		public TextAlignment TextVerticalAlignment
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new ArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.l();
				}
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060014D7 RID: 5335 RVA: 0x00083A2B File Offset: 0x00081C2B
		// (set) Token: 0x060014D8 RID: 5336 RVA: 0x00083A33 File Offset: 0x00081C33
		[DefaultValue(ImageHorizontalAlignment.BeforeText)]
		[Description("Determines the horizontal alignment of the image.")]
		public ImageHorizontalAlignment ImageHorizontalAlignment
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
					this.l();
				}
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x00083A4B File Offset: 0x00081C4B
		// (set) Token: 0x060014DA RID: 5338 RVA: 0x00083A53 File Offset: 0x00081C53
		[Description("Determines the vertical alignment of the image.")]
		[DefaultValue(ImageVerticalAlignment.Center)]
		public ImageVerticalAlignment ImageVerticalAlignment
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
					this.l();
				}
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060014DB RID: 5339 RVA: 0x00083A6B File Offset: 0x00081C6B
		// (set) Token: 0x060014DC RID: 5340 RVA: 0x00083A73 File Offset: 0x00081C73
		[Description("Specifies the visual appearance of the control.")]
		[DefaultValue(Janus.Windows.UI.Appearance.Light3D)]
		public Janus.Windows.UI.Appearance Appearance
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Janus.Windows.UI.Appearance), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.l();
				}
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060014DD RID: 5341 RVA: 0x00083AA8 File Offset: 0x00081CA8
		// (set) Token: 0x060014DE RID: 5342 RVA: 0x00083AB0 File Offset: 0x00081CB0
		[Description("The text that is shown when the mouse hovers over the control.")]
		[DefaultValue("")]
		[Localizable(true)]
		public string ToolTipText
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x00083AB9 File Offset: 0x00081CB9
		// (set) Token: 0x060014E0 RID: 5344 RVA: 0x00083AD5 File Offset: 0x00081CD5
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public bool UseThemes
		{
			get
			{
				if (this.e() != null)
				{
					return this.e().UseThemes;
				}
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.ResetColorScheme();
				}
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x00083AED File Offset: 0x00081CED
		// (set) Token: 0x060014E2 RID: 5346 RVA: 0x00083B10 File Offset: 0x00081D10
		[Description("Specifies whether the text rendering should be compatible with previous release of Windows Forms.")]
		public bool UseCompatibleTextRendering
		{
			get
			{
				if (this.a == null)
				{
					return VisualStyleManager.DefaultUseCompatibleTextRendering;
				}
				return this.a.Value;
			}
			set
			{
				if (this.a != value)
				{
					this.a = new bool?(value);
					this.l();
				}
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x00083B51 File Offset: 0x00081D51
		// (set) Token: 0x060014E4 RID: 5348 RVA: 0x00083B59 File Offset: 0x00081D59
		[Description("If True the first character preceded by an ampersand (&) will be used as the button's mnemonic key")]
		[DefaultValue(true)]
		public bool UseMnemonic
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x00083B71 File Offset: 0x00081D71
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.l();
			}
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x00083B92 File Offset: 0x00081D92
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x00083B9F File Offset: 0x00081D9F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.d;
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x00083BAA File Offset: 0x00081DAA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060014E9 RID: 5353 RVA: 0x00083BB3 File Offset: 0x00081DB3
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object used to draw the button when it has the focus.")]
		public UIFormatStyle ActiveFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x00083BBB File Offset: 0x00081DBB
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object that holds the format styles used to draw the button in its different states.")]
		public UIStateStyles StateStyles
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x00083BC3 File Offset: 0x00081DC3
		// (set) Token: 0x060014EC RID: 5356 RVA: 0x00083BE5 File Offset: 0x00081DE5
		[Description("The color of the border of the control when it´s border is Flat.")]
		public Color FlatBorderColor
		{
			get
			{
				if (this.a.IsEmpty)
				{
					return JNSBD.a(ColorName.ControlDark, this.e());
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x00083C02 File Offset: 0x00081E02
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = Color.Empty;
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x00083C0F File Offset: 0x00081E0F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x00083C1F File Offset: 0x00081E1F
		internal bool d()
		{
			return this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2003 || this.VisualStyle == Janus.Windows.UI.VisualStyle.VS2005 || this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007;
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060014F0 RID: 5360 RVA: 0x00083C40 File Offset: 0x00081E40
		// (set) Token: 0x060014F1 RID: 5361 RVA: 0x00083C8C File Offset: 0x00081E8C
		[Description("Specifies after which appearance style the control will be formatted")]
		public Janus.Windows.UI.VisualStyle VisualStyle
		{
			get
			{
				if (this.e() == null)
				{
					return this.a;
				}
				if (this.e().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return Janus.Windows.UI.VisualStyle.Standard;
				}
				if (this.e().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return Janus.Windows.UI.VisualStyle.VS2005;
				}
				if (this.e().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return Janus.Windows.UI.VisualStyle.Office2007;
				}
				return Janus.Windows.UI.VisualStyle.Office2003;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Janus.Windows.UI.VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == Janus.Windows.UI.VisualStyle.Default)
				{
					value = Janus.Windows.UI.VisualStyle.Standard;
				}
				if (this.a != value)
				{
					this.a = value;
					this.ResetColorScheme();
				}
			}
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x00083CC7 File Offset: 0x00081EC7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != Janus.Windows.UI.VisualStyle.Standard;
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x00083CD5 File Offset: 0x00081ED5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = Janus.Windows.UI.VisualStyle.Standard;
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x00083CDE File Offset: 0x00081EDE
		// (set) Token: 0x060014F5 RID: 5365 RVA: 0x00083CFF File Offset: 0x00081EFF
		[Localizable(false)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[DefaultValue(Janus.Windows.UI.Office2007ColorScheme.Default)]
		public Janus.Windows.UI.Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return JNSBD.a(this.a.Office2007ColorScheme);
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Janus.Windows.UI.Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x00083D34 File Offset: 0x00081F34
		// (set) Token: 0x060014F7 RID: 5367 RVA: 0x00083D50 File Offset: 0x00081F50
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.e() != null)
				{
					return this.e().Office2007CustomColor;
				}
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x00083D6D File Offset: 0x00081F6D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x00083D7D File Offset: 0x00081F7D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x00083D8A File Offset: 0x00081F8A
		// (set) Token: 0x060014FB RID: 5371 RVA: 0x00083D94 File Offset: 0x00081F94
		[Category("Appearance")]
		[DefaultValue(null)]
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
		public VisualStyleManager VisualStyleManager
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.ColorSchemeChanged -= this.a;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.ColorSchemeChanged += this.a;
					}
					this.ResetColorScheme();
				}
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x00083DF5 File Offset: 0x00081FF5
		// (set) Token: 0x060014FD RID: 5373 RVA: 0x00083DFD File Offset: 0x00081FFD
		[Category("Appearance")]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[DefaultValue(null)]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		public string ColorScheme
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
					this.ResetColorScheme();
				}
			}
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x00083E1A File Offset: 0x0008201A
		internal JanusColorScheme e()
		{
			return this.a;
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x00083E22 File Offset: 0x00082022
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x00083E2C File Offset: 0x0008202C
		internal virtual void ResetColorScheme()
		{
			this.a(this.f());
			if (this.a != null)
			{
				this.a.VisualStyle = this.VisualStyle;
				if (this.UseThemes)
				{
					this.a.UseThemes = InheritableBoolean.True;
				}
				else
				{
					this.a.UseThemes = InheritableBoolean.False;
				}
			}
			this.a.a(this.VisualStyle, this.e());
			this.l();
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x00083E9D File Offset: 0x0008209D
		internal JanusColorScheme f()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.f];
			}
			return null;
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x00083EBF File Offset: 0x000820BF
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.f())
			{
				this.ResetColorScheme();
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001503 RID: 5379 RVA: 0x00083EDD File Offset: 0x000820DD
		// (set) Token: 0x06001504 RID: 5380 RVA: 0x00083EE5 File Offset: 0x000820E5
		[DefaultValue(true)]
		[Description("Indicaties whether the button will be highlighted when active.")]
		public bool HighlightActiveButton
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
					this.l();
				}
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x00083EFD File Offset: 0x000820FD
		// (set) Token: 0x06001506 RID: 5382 RVA: 0x00083F05 File Offset: 0x00082105
		[Description("Indicates whether the control should display focus rectangles on the tab pages.")]
		[DefaultValue(true)]
		public bool ShowFocusRectangle
		{
			get
			{
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x00083F1D File Offset: 0x0008211D
		// (set) Token: 0x06001508 RID: 5384 RVA: 0x00083F25 File Offset: 0x00082125
		[Editor(typeof(AssociatedCommandEditor), typeof(UITypeEditor))]
		[Description("Represents the Key of the UICommand in the DropDownContextMenu that will behave as the default command. For instance when the user clicks in the button the Click event of the command will be fired")]
		[TypeConverter(typeof(AssociatedCommandConverter))]
		[Localizable(true)]
		[DefaultValue("")]
		public string AssociatedUICommand
		{
			get
			{
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
				}
			}
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x00083F3C File Offset: 0x0008213C
		internal UICommand g()
		{
			if (this.g.Length > 0 && this.DropDownContextMenu != null)
			{
				return this.DropDownContextMenu.Commands.b(this.g);
			}
			return null;
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x0600150A RID: 5386 RVA: 0x00083F6C File Offset: 0x0008216C
		// (set) Token: 0x0600150B RID: 5387 RVA: 0x00083F74 File Offset: 0x00082174
		[TypeConverter(typeof(ContextMenuConverter))]
		[DefaultValue(null)]
		[Editor(typeof(ContextMenuEditor), typeof(UITypeEditor))]
		[Description("Represents the menu to be displayed in the drop-down button.")]
		public virtual UIContextMenu DropDownContextMenu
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
					if (this.a != null)
					{
						this.a.VisualStyle = this.VisualStyle;
						if (this.UseThemes)
						{
							this.a.UseThemes = InheritableBoolean.True;
						}
						else
						{
							this.a.UseThemes = InheritableBoolean.False;
						}
					}
					this.l();
				}
			}
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x00083FD2 File Offset: 0x000821D2
		internal bool h()
		{
			return (!this.h && this.k()) || this.h;
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x00083FEC File Offset: 0x000821EC
		internal void a(bool A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
				if (this.h)
				{
					this.a(this.e);
				}
				else
				{
					this.a(global::a.a(""));
				}
				base.Invalidate();
			}
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x0008402A File Offset: 0x0008222A
		internal bool i()
		{
			return (!this.i && this.j() && this.n() == ButtonStyle.DropDown) || this.i;
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x0008404D File Offset: 0x0008224D
		internal void b(bool A_1)
		{
			if (this.i != A_1)
			{
				this.i = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x00084065 File Offset: 0x00082265
		private bool j()
		{
			return this.j || (!this.k && this.i && this.n() == ButtonStyle.DropDown) || this.k;
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x00084092 File Offset: 0x00082292
		private void c(bool A_1)
		{
			if (this.k != A_1)
			{
				this.k = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x000840AA File Offset: 0x000822AA
		private bool k()
		{
			return this.j || this.l;
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x000840BC File Offset: 0x000822BC
		private void d(bool A_1)
		{
			if (this.l != A_1)
			{
				this.l = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x000840D4 File Offset: 0x000822D4
		internal void l()
		{
			this.m = true;
			base.Invalidate();
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x000840E4 File Offset: 0x000822E4
		internal Image a(bool A_1, bool A_2)
		{
			Image image = this.Image;
			if (image == null && this.g() != null)
			{
				image = this.g().Image;
			}
			if (image == null && this.ImageList != null)
			{
				int num = this.b(A_1, A_2);
				if (num >= 0 && num < this.ImageList.Images.Count)
				{
					return this.ImageList.Images[num];
				}
			}
			return image;
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x00084150 File Offset: 0x00082350
		internal int b(bool A_1, bool A_2)
		{
			if (this.Image == null && this.ImageList != null)
			{
				if (!base.Enabled || (this.g() != null && !this.g().IsEnabled))
				{
					if (this.c.Length > 0 && this.ImageList.Images.ContainsKey(this.c))
					{
						return this.ImageList.Images.IndexOfKey(this.c);
					}
					if (this.c >= 0 && this.c < this.ImageList.Images.Count)
					{
						return this.c;
					}
					if (this.g() != null)
					{
						if (this.g().DisabledImageKey.Length > 0 && this.ImageList.Images.ContainsKey(this.g().DisabledImageKey))
						{
							return this.ImageList.Images.IndexOfKey(this.g().DisabledImageKey);
						}
						if (this.g().DisabledImageIndex >= 0 && this.g().DisabledImageIndex < this.ImageList.Images.Count)
						{
							return this.g().DisabledImageIndex;
						}
					}
				}
				else if (A_2 && A_1)
				{
					if (this.d.Length > 0 && this.ImageList.Images.ContainsKey(this.d))
					{
						return this.ImageList.Images.IndexOfKey(this.d);
					}
					if (this.d >= 0 && this.d < this.ImageList.Images.Count)
					{
						return this.d;
					}
					if (this.g() != null)
					{
						if (this.g().SelectedImageKey.Length > 0 && this.ImageList.Images.ContainsKey(this.g().SelectedImageKey))
						{
							return this.ImageList.Images.IndexOfKey(this.g().SelectedImageKey);
						}
						if (this.g().SelectedImageIndex >= 0 && this.g().SelectedImageIndex < this.ImageList.Images.Count)
						{
							return this.g().SelectedImageIndex;
						}
					}
				}
				else if (A_1)
				{
					if (this.b.Length > 0 && this.ImageList.Images.ContainsKey(this.b))
					{
						return this.ImageList.Images.IndexOfKey(this.b);
					}
					if (this.b >= 0 && this.b < this.ImageList.Images.Count)
					{
						return this.b;
					}
					if (this.g() != null)
					{
						if (this.g().HotImageKey.Length > 0 && this.ImageList.Images.ContainsKey(this.g().HotImageKey))
						{
							return this.ImageList.Images.IndexOfKey(this.g().HotImageKey);
						}
						if (this.g().HotImageIndex >= 0 && this.g().HotImageIndex < this.ImageList.Images.Count)
						{
							return this.g().HotImageIndex;
						}
					}
				}
				if (this.a.Length > 0 && this.ImageList.Images.ContainsKey(this.a))
				{
					return this.ImageList.Images.IndexOfKey(this.a);
				}
				if (this.a >= 0 && this.a < this.ImageList.Images.Count)
				{
					return this.a;
				}
				if (this.g() != null)
				{
					if (this.g().ImageKey.Length > 0 && this.ImageList.Images.ContainsKey(this.g().ImageKey))
					{
						return this.ImageList.Images.IndexOfKey(this.g().ImageKey);
					}
					if (this.g().ImageIndex >= 0 && this.g().ImageIndex < this.ImageList.Images.Count)
					{
						return this.g().ImageIndex;
					}
				}
			}
			return -1;
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x00084588 File Offset: 0x00082788
		private void m()
		{
			this.e = base.ClientRectangle;
			if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007 || (this.UseThemes && JNSG.a(this.d())))
			{
				this.e.Inflate(-2, -2);
				return;
			}
			switch (this.a)
			{
			case Janus.Windows.UI.Appearance.Empty:
			case Janus.Windows.UI.Appearance.Flat:
			case Janus.Windows.UI.Appearance.Light3D:
				this.e.Inflate(-1, -1);
				return;
			case Janus.Windows.UI.Appearance.Normal:
				this.e.Inflate(-2, -2);
				break;
			case Janus.Windows.UI.Appearance.FlatBorderless:
				break;
			default:
				return;
			}
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x0008460E File Offset: 0x0008280E
		internal ButtonStyle n()
		{
			if (this.a != ButtonStyle.Default)
			{
				return this.a;
			}
			if (this.a != null)
			{
				return ButtonStyle.DropDownButton;
			}
			return ButtonStyle.Button;
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x0008462C File Offset: 0x0008282C
		protected virtual Size GetImageSize()
		{
			Size result = Size.Empty;
			Icon icon = this.a;
			Image image = this.a(false, false);
			if (icon == null && this.g() != null)
			{
				icon = this.g().Icon;
			}
			if (icon != null)
			{
				result = icon.Size;
			}
			else if (image != null)
			{
				result = image.Size;
			}
			else if (this.a != null)
			{
				int num = this.b(false, false);
				if (num >= 0)
				{
					result = this.a.ImageSize;
				}
			}
			if (!result.IsEmpty && !this.a.IsEmpty)
			{
				return this.a;
			}
			return result;
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x000846C0 File Offset: 0x000828C0
		private void a(Graphics A_1, JNSBW A_2)
		{
			this.m();
			Size imageSize = this.GetImageSize();
			this.c = this.e;
			int verticalScrollBarWidth = SystemInformation.VerticalScrollBarWidth;
			this.a = base.ClientRectangle;
			bool flag = false;
			if (this.b && this.f && this.VisualStyle == Janus.Windows.UI.VisualStyle.Standard && (!JNSG.a(false) || !this.UseThemes))
			{
				if (this.a == Janus.Windows.UI.Appearance.Flat)
				{
					flag = true;
				}
				if (this.a != Janus.Windows.UI.Appearance.FlatBorderless)
				{
					this.a.Inflate(-1, -1);
				}
				else
				{
					this.a.Inflate(1, 1);
				}
			}
			if (this.n() == ButtonStyle.DropDown || this.n() == ButtonStyle.DropDownButton)
			{
				if (this.RightToLeft == RightToLeft.Yes)
				{
					if (flag)
					{
						this.b = new Rectangle(this.a.Left, this.a.Top, verticalScrollBarWidth, this.a.Height);
					}
					else
					{
						this.b = new Rectangle(this.a.Left, this.a.Top, verticalScrollBarWidth + 1, this.a.Height);
					}
					this.c = new Rectangle(this.c.Left + verticalScrollBarWidth, this.c.Top, this.c.Width - verticalScrollBarWidth, this.c.Height);
					this.a.X = this.a.X + verticalScrollBarWidth;
					this.a.Width = this.a.Width - verticalScrollBarWidth;
				}
				else
				{
					if (flag)
					{
						this.b = new Rectangle(this.a.Right - verticalScrollBarWidth, this.a.Top, verticalScrollBarWidth, this.a.Height);
					}
					else
					{
						this.b = new Rectangle(this.a.Right - verticalScrollBarWidth - 1, this.a.Top, verticalScrollBarWidth + 1, this.a.Height);
					}
					if (this.b.X > 0)
					{
						this.c = new Rectangle(this.c.Left, this.c.Top, this.c.Width - verticalScrollBarWidth, this.c.Height);
					}
					else
					{
						this.c = Rectangle.Empty;
					}
					this.a.Width = this.a.Width - verticalScrollBarWidth;
				}
			}
			else
			{
				this.b = Rectangle.Empty;
			}
			if (!imageSize.IsEmpty)
			{
				int num = this.c.Width;
				if (this.a != ImageHorizontalAlignment.Center)
				{
					num -= imageSize.Width;
				}
				int x = JNSBD.a(A_1, imageSize, ref this.c, num, this.a, this.ButtonText, A_2, this.Font);
				int y = JNSBD.a(A_1, imageSize, ref this.c, this.a, this.ButtonText, this.Font, A_2);
				this.d = new Rectangle(x, y, imageSize.Width, imageSize.Height);
			}
			else
			{
				this.d = Rectangle.Empty;
			}
			if (this.ButtonStyle == ButtonStyle.Ellipsis)
			{
				this.c.X = this.c.X + (this.c.Width - 8) / 2;
				if (this.b == TextAlignment.Far)
				{
					this.c.Y = this.c.Bottom - 4;
				}
				else if (this.b == TextAlignment.Near)
				{
					this.c.Y = this.c.Y + 2;
				}
				else
				{
					this.c.Y = this.c.Y + (this.c.Height - 2) / 2;
				}
			}
			this.m = false;
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x00084A46 File Offset: 0x00082C46
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			this.l();
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x0600151C RID: 5404 RVA: 0x00084A55 File Offset: 0x00082C55
		protected virtual string ButtonText
		{
			get
			{
				if (this.ButtonStyle == ButtonStyle.Ellipsis)
				{
					return global::a.a("ᒗᒗᒗ");
				}
				return this.Text;
			}
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x00084A74 File Offset: 0x00082C74
		public ButtonHitTest HitTest()
		{
			Point p = Cursor.Position;
			p = base.PointToClient(p);
			return this.HitTest(p.X, p.Y);
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x00084AA3 File Offset: 0x00082CA3
		public ButtonHitTest HitTest(Point pt)
		{
			return this.HitTest(pt.X, pt.Y);
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x00084ABC File Offset: 0x00082CBC
		public ButtonHitTest HitTest(int x, int y)
		{
			if (!base.ClientRectangle.Contains(x, y))
			{
				return ButtonHitTest.None;
			}
			if (this.b.Contains(x, y))
			{
				return ButtonHitTest.DropDownButton;
			}
			if (this.a != null && this.a.s() != null)
			{
				base.PointToScreen(new Point(x, y));
				if (this.a.s().Bounds.Contains(x, y))
				{
					return ButtonHitTest.DropDownMenu;
				}
			}
			return ButtonHitTest.Button;
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x00084B30 File Offset: 0x00082D30
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessMnemonic(char charCode)
		{
			if (base.Enabled && base.Visible && Control.IsMnemonic(charCode, this.Text))
			{
				this.b(true);
				this.PerformClick();
				return true;
			}
			return base.ProcessMnemonic(charCode);
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x00084B66 File Offset: 0x00082D66
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new JNSCX(this);
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x00084B70 File Offset: 0x00082D70
		private JNSBW o()
		{
			JNSBW jnsbw = new JNSBW(!this.UseCompatibleTextRendering);
			switch (this.TextHorizontalAlignment)
			{
			case TextAlignment.Empty:
			case TextAlignment.Center:
				jnsbw.a(StringAlignment.Center);
				break;
			case TextAlignment.Near:
				jnsbw.a(StringAlignment.Near);
				break;
			case TextAlignment.Far:
				jnsbw.a(StringAlignment.Far);
				break;
			}
			switch (this.TextVerticalAlignment)
			{
			case TextAlignment.Empty:
			case TextAlignment.Center:
				jnsbw.b(StringAlignment.Center);
				break;
			case TextAlignment.Near:
				jnsbw.b(StringAlignment.Near);
				break;
			case TextAlignment.Far:
				jnsbw.b(StringAlignment.Far);
				break;
			}
			jnsbw.a(this.RightToLeft);
			jnsbw.a(this.WordWrap);
			if (this.UseMnemonic)
			{
				jnsbw.c(true);
			}
			if (!this.c)
			{
				jnsbw.a(StringTrimming.EllipsisCharacter);
			}
			return jnsbw;
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x00084C34 File Offset: 0x00082E34
		protected override void OnClick(EventArgs e)
		{
			if (!this.j)
			{
				Form form = JNSBD.a(this);
				if (form != null && this.DialogResult != DialogResult.None)
				{
					form.DialogResult = this.DialogResult;
				}
				if (this.g() != null)
				{
					this.g().InvokeOnClick();
				}
				base.OnClick(e);
			}
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x00084C81 File Offset: 0x00082E81
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.l();
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x00084C90 File Offset: 0x00082E90
		protected override void OnLostFocus(EventArgs e)
		{
			base.Invalidate();
			this.a(false);
			this.d(false);
			this.b(false);
			base.OnLostFocus(e);
			JNSBD.a(this, false);
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x00084CBB File Offset: 0x00082EBB
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			base.Invalidate();
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x00084CCC File Offset: 0x00082ECC
		internal UIStateStyles p()
		{
			UIStateStyles uistateStyles = new UIStateStyles();
			uistateStyles.FormatStyle.ForeColor = JNSBD.a(ColorName.ControlText, this.e());
			uistateStyles.FormatStyle.BackColor = this.a.a;
			uistateStyles.FormatStyle.BackColorGradient = this.a.b;
			uistateStyles.HotFormatStyle.BackColor = this.a.c;
			uistateStyles.PressedFormatStyle.BackColor = this.a.d;
			uistateStyles.SelectedFormatStyle.BackColor = this.a.e;
			uistateStyles.DisabledFormatStyle.ForeColor = this.a.f;
			uistateStyles.DisabledFormatStyle.BackColor = this.a.g;
			if (this.d())
			{
				uistateStyles.DisabledFormatStyle.BackgroundGradientMode = BackgroundGradientMode.Solid;
			}
			return uistateStyles.a(this.StateStyles);
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x00084DB4 File Offset: 0x00082FB4
		private UIFormatStyle c(bool A_1, bool A_2)
		{
			UIStateStyles uistateStyles = this.p();
			if (this.g() != null)
			{
				uistateStyles.a(this.g().StateStyles);
			}
			UIFormatStyle uiformatStyle = new UIFormatStyle(uistateStyles.FormatStyle);
			if (base.ContainsFocus)
			{
				uiformatStyle = uiformatStyle.a(this.a);
			}
			if (!base.Enabled)
			{
				uiformatStyle = uiformatStyle.a(uistateStyles.DisabledFormatStyle);
			}
			else if (A_1 && A_2)
			{
				uiformatStyle = uiformatStyle.a(uistateStyles.PressedFormatStyle);
			}
			else if (A_2)
			{
				uiformatStyle = uiformatStyle.a(uistateStyles.SelectedFormatStyle);
			}
			else if (A_1)
			{
				uiformatStyle = uiformatStyle.a(uistateStyles.HotFormatStyle);
			}
			return uiformatStyle;
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x00084E52 File Offset: 0x00083052
		internal void q()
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

		// Token: 0x0600152A RID: 5418 RVA: 0x00084E88 File Offset: 0x00083088
		private void a(string A_1)
		{
			if (A_1 == null || A_1.Length == 0)
			{
				this.q();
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
				this.a = new JNSCC(this.Font, this.e(), this.UseCompatibleTextRendering);
				this.a.a(A_1, this);
				return;
			}
			this.a.a(A_1);
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x00084F1A File Offset: 0x0008311A
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.a.a(this.VisualStyle, this.e());
			base.Invalidate();
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x00084F40 File Offset: 0x00083140
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (base.Enabled)
			{
				if (this.b.Contains(e.X, e.Y))
				{
					this.d(true);
					return;
				}
				if (this.g() == null || this.g().IsEnabled)
				{
					if (base.ClientRectangle.Contains(e.X, e.Y))
					{
						this.a(true);
						return;
					}
					this.a(false);
					return;
				}
			}
			else
			{
				this.a(false);
				this.d(false);
			}
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x00084FCC File Offset: 0x000831CC
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (base.Enabled && e.Button == MouseButtons.Left)
			{
				JNSBD.a(this);
				if (this.b.Contains(e.X, e.Y))
				{
					this.c(true);
				}
				else if (this.g() == null || this.g().IsEnabled)
				{
					this.b(true);
				}
				if ((this.n() == ButtonStyle.DropDown || this.n() == ButtonStyle.DropDownButton) && this.a != null && (this.n() == ButtonStyle.DropDown || this.b.Contains(e.X, e.Y)))
				{
					this.DropDown();
				}
			}
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x00085084 File Offset: 0x00083284
		public void DropDown()
		{
			if (this.a != null)
			{
				if (!this.j)
				{
					this.c(true);
					base.Update();
					this.j = true;
					this.a.b = base.Height;
					this.a.c = base.Width;
					this.a.Show(this, new Point(base.ClientRectangle.Left, base.ClientRectangle.Bottom));
					this.a.b = -1;
					this.a.c = -1;
					this.j = false;
					this.c(false);
					this.d(false);
					this.b(false);
					this.a(false);
					base.Invalidate();
					return;
				}
				this.a.Close();
				this.j = false;
				this.c(false);
				this.b(false);
			}
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x0008516C File Offset: 0x0008336C
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.c(false);
			this.b(false);
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x00085183 File Offset: 0x00083383
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.d(false);
			this.a(false);
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x0008519A File Offset: 0x0008339A
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			this.l();
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x000851AC File Offset: 0x000833AC
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (!e.Handled && base.Enabled && base.Visible)
			{
				if (e.KeyData == Keys.Down || (e.KeyData == Keys.Up && this.n() == ButtonStyle.DropDown))
				{
					this.a(true);
					this.b(true);
					this.PerformClick();
					return;
				}
				if (e.KeyData == Keys.Return || e.KeyData == Keys.Space)
				{
					this.a(true);
					this.b(true);
					if (e.KeyData == Keys.Return)
					{
						this.PerformClick();
					}
				}
			}
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x0008523C File Offset: 0x0008343C
		protected override void OnKeyUp(KeyEventArgs e)
		{
			base.OnKeyUp(e);
			if (this.i())
			{
				if (e.KeyData == Keys.Return || e.KeyData == Keys.Space)
				{
					this.a(false);
					this.b(false);
				}
				if (!e.Handled && base.Enabled && base.Visible && e.KeyData == Keys.Space)
				{
					this.PerformClick();
				}
			}
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x000852A4 File Offset: 0x000834A4
		protected override bool IsInputKey(Keys keyData)
		{
			switch (keyData)
			{
			case Keys.Up:
			case Keys.Down:
				return this.n() == ButtonStyle.DropDown || base.IsInputKey(keyData);
			}
			return base.IsInputKey(keyData);
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x000852E4 File Offset: 0x000834E4
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.a(false);
			this.b(false);
			base.Invalidate();
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x00085301 File Offset: 0x00083501
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.l();
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x00085310 File Offset: 0x00083510
		protected override void OnPaint(PaintEventArgs e)
		{
			JNSBW jnsbw = this.o();
			if (this.m)
			{
				this.a(e.Graphics, jnsbw);
			}
			bool flag = this.b && this.f && base.Enabled;
			bool flag2 = this.i() || (this.VisualStyle != Janus.Windows.UI.VisualStyle.Standard && flag);
			UIFormatStyle uiformatStyle = this.c(this.h(), flag2);
			bool flag3 = this.a != Janus.Windows.UI.Appearance.FlatBorderless || flag2 || this.i() || (this.d() && this.h);
			bool flag4 = (this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007 || (this.UseThemes && JNSG.a(this.d()))) && (base.Enabled || !this.d());
			if (flag4)
			{
				this.a = new JNSAX(global::a.a("ᒫᓞᓝᓝᓘᓗ"), this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
				if (this.d())
				{
					bool a_ = this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007;
					if (this.n() == ButtonStyle.DropDown)
					{
						this.a.a(e.Graphics, base.ClientRectangle, this.h(), this.i() || flag, true, false, flag3, true, a_);
					}
					else
					{
						this.a.a(e.Graphics, this.a, this.h(), this.i() || flag, true, false, flag3, true, a_);
					}
					if (this.n() == ButtonStyle.DropDown || this.n() == ButtonStyle.DropDownButton)
					{
						Rectangle a_2 = this.b;
						if (this.n() == ButtonStyle.DropDownButton)
						{
							this.a.a(e.Graphics, this.b, this.h(), this.j() || flag, base.Enabled, false, flag3, true, a_);
						}
						Pen pen = new Pen(uiformatStyle.a());
						JNSBD.b(e.Graphics, 11, a_2, 1, pen);
						pen.Dispose();
					}
				}
				else
				{
					this.a.d(e.Graphics, base.ClientRectangle, this.h(), this.i() || this.j(), base.Enabled, flag);
					if (this.n() == ButtonStyle.DropDown || this.n() == ButtonStyle.DropDownButton)
					{
						Rectangle a_3 = this.b;
						if (this.n() == ButtonStyle.DropDownButton)
						{
							if (this.RightToLeft == RightToLeft.Yes)
							{
								e.Graphics.DrawLine(SystemPens.ControlDark, a_3.Right - 2, a_3.Y + 4, a_3.Right - 2, a_3.Bottom - 5);
								e.Graphics.DrawLine(SystemPens.ControlLightLight, a_3.Right - 1, a_3.Y + 4, a_3.Right - 1, a_3.Bottom - 5);
							}
							else
							{
								e.Graphics.DrawLine(SystemPens.ControlDark, a_3.X, a_3.Y + 4, a_3.X, a_3.Bottom - 5);
								e.Graphics.DrawLine(SystemPens.ControlLightLight, a_3.X + 1, a_3.Y + 4, a_3.X + 1, a_3.Bottom - 5);
							}
						}
						a_3.Inflate(2, 0);
						Pen pen2 = new Pen(uiformatStyle.a());
						JNSBD.b(e.Graphics, 11, a_3, 1, pen2);
						pen2.Dispose();
					}
				}
			}
			else
			{
				if (this.n() == ButtonStyle.DropDown)
				{
					this.a(e.Graphics, uiformatStyle, base.ClientRectangle, e.ClipRectangle, this.h(), flag2, flag3);
				}
				else
				{
					this.a(e.Graphics, uiformatStyle, this.a, e.ClipRectangle, this.h(), flag2, flag3);
				}
				if (this.n() == ButtonStyle.DropDown || this.n() == ButtonStyle.DropDownButton)
				{
					UIFormatStyle a_4 = this.c(this.h(), this.j() || flag2);
					Rectangle rectangle = this.b;
					if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Standard && this.a != Janus.Windows.UI.Appearance.Flat && this.a != Janus.Windows.UI.Appearance.FlatBorderless)
					{
						if (this.RightToLeft != RightToLeft.Yes)
						{
							rectangle.X++;
							rectangle.Width--;
						}
						else
						{
							rectangle.Width--;
						}
					}
					if (this.n() == ButtonStyle.DropDownButton)
					{
						this.a(e.Graphics, a_4, rectangle, e.ClipRectangle, this.h(), this.j() || flag2, flag3 && this.n() == ButtonStyle.DropDownButton);
					}
					Pen pen3 = new Pen(uiformatStyle.a());
					JNSBD.b(e.Graphics, 11, rectangle, 1, pen3);
					pen3.Dispose();
				}
			}
			Region region = new Region(this.e);
			Region clip = e.Graphics.Clip;
			e.Graphics.Clip = region;
			this.DrawImage(e.Graphics, uiformatStyle);
			this.a(e.Graphics, uiformatStyle, jnsbw);
			if (this.Focused && this.ShowFocusRectangle)
			{
				Pen pen4 = new Pen(SystemColors.WindowFrame);
				pen4.DashStyle = DashStyle.Dot;
				Rectangle a_5 = this.a;
				a_5.Inflate(-3, -3);
				JNSBD.a(e.Graphics, pen4, a_5);
				pen4.Dispose();
			}
			uiformatStyle.b();
			jnsbw.c();
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			e.Graphics.Clip = clip;
			region.Dispose();
			base.OnPaint(e);
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x00085894 File Offset: 0x00083A94
		private void a(Graphics A_1, UIFormatStyle A_2, JNSBW A_3)
		{
			if (this.ButtonStyle == ButtonStyle.Ellipsis)
			{
				int num = this.c.X;
				int top = this.c.Top;
				for (int i = 0; i < 3; i++)
				{
					Rectangle rect = new Rectangle(num, top, 2, 2);
					A_1.FillRectangle(A_2.a(), rect);
					num += 3;
				}
				return;
			}
			if (this.ButtonText.Length > 0 && A_2.a() != null && !this.c.IsEmpty)
			{
				Color a_ = A_2.c();
				if (!a_.IsEmpty)
				{
					if (base.Enabled || this.d() || this.a != null || this.a == Janus.Windows.UI.Appearance.Flat || this.a == Janus.Windows.UI.Appearance.FlatBorderless)
					{
						A_3.a(A_1, this.ButtonText, this.c, A_2.a(this.Font), a_);
						return;
					}
					ControlPaint.DrawStringDisabled(A_1, this.ButtonText, A_2.a(this.Font), A_2.BackColor, this.c, A_3.a());
				}
			}
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x000859A0 File Offset: 0x00083BA0
		protected virtual void DrawImage(Graphics g, UIFormatStyle style)
		{
			if (!this.d.IsEmpty)
			{
				Image a_ = this.a(this.h(), this.i());
				int a_2 = this.b(this.h(), this.i());
				Icon icon = this.a;
				if (icon == null && this.g() != null)
				{
					icon = this.g().Icon;
				}
				JNSBD.a(g, icon, a_, a_2, this.a, this.d, base.Enabled, false, false, style.BackColor, this.VisualStyle, this.UseThemes, null);
			}
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x00085A30 File Offset: 0x00083C30
		private void a(Graphics A_1, UIFormatStyle A_2, Rectangle A_3, Rectangle A_4, bool A_5, bool A_6, bool A_7)
		{
			if (this.d())
			{
				if (A_3.Height > 0 && A_3.Width > 0)
				{
					if (A_6 || A_5)
					{
						JNSBD.a(A_1, A_2, A_4, A_3);
						if (A_7)
						{
							Pen pen = new Pen(A_2.a(A_5, A_6, this.e()));
							JNSBD.a(A_1, pen, A_3);
							pen.Dispose();
							return;
						}
					}
					else
					{
						LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_3, A_2.a(), A_2.b(), LinearGradientMode.Vertical);
						linearGradientBrush.Blend = new Blend(4)
						{
							Positions = new float[]
							{
								0f,
								0.53f,
								0.53f,
								1f
							},
							Factors = new float[]
							{
								0f,
								0.3f,
								0.35f,
								1f
							}
						};
						A_1.FillRectangle(linearGradientBrush, A_3);
						linearGradientBrush.Dispose();
						if (A_7)
						{
							Pen pen2 = new Pen(this.FlatBorderColor);
							JNSBD.a(A_1, pen2, A_3);
							pen2.Dispose();
							return;
						}
					}
				}
			}
			else if (this.VisualStyle == Janus.Windows.UI.VisualStyle.OfficeXP)
			{
				JNSBD.a(A_1, A_2, A_4, A_3);
				if (A_6 || A_5)
				{
					if (A_7)
					{
						Pen pen3 = new Pen(A_2.a(A_5, A_6, this.e()));
						JNSBD.a(A_1, pen3, A_3);
						pen3.Dispose();
						return;
					}
				}
				else if (A_7)
				{
					Pen pen4 = new Pen(this.FlatBorderColor);
					JNSBD.a(A_1, pen4, A_3);
					pen4.Dispose();
					return;
				}
			}
			else
			{
				JNSBD.a(A_1, A_2, A_4, A_3);
				if (A_7)
				{
					this.a(A_1, A_3, A_2, A_5, this.i);
				}
			}
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x00085BB8 File Offset: 0x00083DB8
		private void a(Graphics A_1, Rectangle A_2, UIFormatStyle A_3, bool A_4, bool A_5)
		{
			if (this.b && this.f)
			{
				JNSBD.a(A_1, Pens.Black, base.ClientRectangle);
			}
			switch (this.a)
			{
			case Janus.Windows.UI.Appearance.Empty:
			case Janus.Windows.UI.Appearance.Light3D:
				if (A_4 && A_5)
				{
					JNSBD.a(A_1, A_3.BackColor, A_2, Janus.Windows.UI.BorderStyle.SunkenLight3D);
					return;
				}
				JNSBD.a(A_1, A_3.BackColor, A_2, Janus.Windows.UI.BorderStyle.RaisedLight3D);
				return;
			case Janus.Windows.UI.Appearance.Flat:
			{
				Pen pen = new Pen(this.FlatBorderColor);
				JNSBD.a(A_1, pen, A_2);
				pen.Dispose();
				return;
			}
			case Janus.Windows.UI.Appearance.Normal:
				if (A_4 && A_5)
				{
					JNSBD.a(A_1, A_3.BackColor, A_2, Janus.Windows.UI.BorderStyle.Sunken);
					return;
				}
				JNSBD.a(A_1, A_3.BackColor, A_2, Janus.Windows.UI.BorderStyle.Raised);
				return;
			default:
				return;
			}
		}

		// Token: 0x040007E2 RID: 2018
		private Container a;

		// Token: 0x040007E3 RID: 2019
		internal JNSCY a;

		// Token: 0x040007E4 RID: 2020
		private Rectangle a = Rectangle.Empty;

		// Token: 0x040007E5 RID: 2021
		private Rectangle b = Rectangle.Empty;

		// Token: 0x040007E6 RID: 2022
		private Rectangle c = Rectangle.Empty;

		// Token: 0x040007E7 RID: 2023
		internal Rectangle d = Rectangle.Empty;

		// Token: 0x040007E8 RID: 2024
		private UIBarsLicenseProvider.a a;

		// Token: 0x040007E9 RID: 2025
		private static readonly object a = new object();

		// Token: 0x040007EA RID: 2026
		private static bool a;

		// Token: 0x040007EB RID: 2027
		private DialogResult a;

		// Token: 0x040007EC RID: 2028
		private bool b;

		// Token: 0x040007ED RID: 2029
		private bool c = true;

		// Token: 0x040007EE RID: 2030
		private Image a;

		// Token: 0x040007EF RID: 2031
		private Icon a;

		// Token: 0x040007F0 RID: 2032
		private Size a = new Size(16, 16);

		// Token: 0x040007F1 RID: 2033
		private ButtonStyle a;

		// Token: 0x040007F2 RID: 2034
		private ImageList a;

		// Token: 0x040007F3 RID: 2035
		private int a = -1;

		// Token: 0x040007F4 RID: 2036
		private string a = global::a.a("");

		// Token: 0x040007F5 RID: 2037
		private int b = -1;

		// Token: 0x040007F6 RID: 2038
		private string b = global::a.a("");

		// Token: 0x040007F7 RID: 2039
		private int c = -1;

		// Token: 0x040007F8 RID: 2040
		private string c = global::a.a("");

		// Token: 0x040007F9 RID: 2041
		private int d = -1;

		// Token: 0x040007FA RID: 2042
		private string d = global::a.a("");

		// Token: 0x040007FB RID: 2043
		private TextAlignment a = TextAlignment.Center;

		// Token: 0x040007FC RID: 2044
		private TextAlignment b = TextAlignment.Center;

		// Token: 0x040007FD RID: 2045
		private ImageHorizontalAlignment a = ImageHorizontalAlignment.BeforeText;

		// Token: 0x040007FE RID: 2046
		private ImageVerticalAlignment a = ImageVerticalAlignment.Center;

		// Token: 0x040007FF RID: 2047
		private Janus.Windows.UI.Appearance a = Janus.Windows.UI.Appearance.Light3D;

		// Token: 0x04000800 RID: 2048
		private string e = global::a.a("");

		// Token: 0x04000801 RID: 2049
		private bool d = true;

		// Token: 0x04000802 RID: 2050
		private bool? a;

		// Token: 0x04000803 RID: 2051
		private bool e = true;

		// Token: 0x04000804 RID: 2052
		private UIFormatStyle a;

		// Token: 0x04000805 RID: 2053
		private UIStateStyles a;

		// Token: 0x04000806 RID: 2054
		private Color a = Color.Empty;

		// Token: 0x04000807 RID: 2055
		private Janus.Windows.UI.VisualStyle a = Janus.Windows.UI.VisualStyle.Standard;

		// Token: 0x04000808 RID: 2056
		private Janus.Windows.UI.Office2007ColorScheme a;

		// Token: 0x04000809 RID: 2057
		private Color b;

		// Token: 0x0400080A RID: 2058
		private VisualStyleManager a;

		// Token: 0x0400080B RID: 2059
		private string f;

		// Token: 0x0400080C RID: 2060
		private JanusColorScheme a;

		// Token: 0x0400080D RID: 2061
		private bool f = true;

		// Token: 0x0400080E RID: 2062
		private bool g = true;

		// Token: 0x0400080F RID: 2063
		private string g = global::a.a("");

		// Token: 0x04000810 RID: 2064
		private UIContextMenu a;

		// Token: 0x04000811 RID: 2065
		private bool h;

		// Token: 0x04000812 RID: 2066
		private bool i;

		// Token: 0x04000813 RID: 2067
		private bool j;

		// Token: 0x04000814 RID: 2068
		private bool k;

		// Token: 0x04000815 RID: 2069
		private bool l;

		// Token: 0x04000816 RID: 2070
		private Rectangle e = Rectangle.Empty;

		// Token: 0x04000817 RID: 2071
		private bool m = true;

		// Token: 0x04000818 RID: 2072
		private JNSCC a;

		// Token: 0x04000819 RID: 2073
		private ToolTip a;

		// Token: 0x0400081A RID: 2074
		private JNSAX a;
	}
}
