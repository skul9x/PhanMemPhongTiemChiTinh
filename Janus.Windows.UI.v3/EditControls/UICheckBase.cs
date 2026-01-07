using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.EditControls.Design;
using Janus.Windows.UI;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000B8 RID: 184
	[Designer(typeof(BaseEditControlDesigner))]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[ToolboxItem(false)]
	public class UICheckBase : Control, IFormatStyleOwner, ISupportVisualStyles, JNSAA
	{
		// Token: 0x06001661 RID: 5729 RVA: 0x00092580 File Offset: 0x00090780
		public UICheckBase()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				this.b();
			}
			this.c();
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			this.a = new UIFormatStyle(this);
			this.a = new JNSCY();
			this.a.a(this.a, this.h());
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x000926C3 File Offset: 0x000908C3
		private void a(object A_1, EventArgs A_2)
		{
			this.a = null;
			base.Invalidate();
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x000926D2 File Offset: 0x000908D2
		internal UIBarsLicenseProvider.b a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x000926EC File Offset: 0x000908EC
		internal void b()
		{
			if (UICheckBase.b)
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
						LicenseManager.LockContext(UICheckBase.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UICheckBox), this);
						if (this.a != null)
						{
							UICheckBase.b = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UICheckBase.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UICheckBox), this);
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x000927B4 File Offset: 0x000909B4
		void IFormatStyleOwner.PropertyChange()
		{
			this.n();
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001666 RID: 5734 RVA: 0x000927BC File Offset: 0x000909BC
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001667 RID: 5735 RVA: 0x000927BF File Offset: 0x000909BF
		// (set) Token: 0x06001668 RID: 5736 RVA: 0x000927C7 File Offset: 0x000909C7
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

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06001669 RID: 5737 RVA: 0x000927D0 File Offset: 0x000909D0
		// (set) Token: 0x0600166A RID: 5738 RVA: 0x000927D8 File Offset: 0x000909D8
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

		// Token: 0x0600166B RID: 5739 RVA: 0x000927E1 File Offset: 0x000909E1
		private void c()
		{
			this.a = new Container();
			base.Size = new Size(104, 23);
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x0600166C RID: 5740 RVA: 0x000927FD File Offset: 0x000909FD
		int JNSAA.Offset
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x00092808 File Offset: 0x00090A08
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			this.m();
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x0009286F File Offset: 0x00090A6F
		internal Color d()
		{
			if (this.ForeColor == SystemColors.ControlText && this.h() != null)
			{
				return this.h().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x000928A0 File Offset: 0x00090AA0
		internal Color e()
		{
			if (this.BackColor == SystemColors.Control && this.VisualStyle != Janus.Windows.UI.VisualStyle.Office2007 && (!this.UseThemes || !JNSG.a(this.f())))
			{
				return JNSBD.a(ColorName.Control, this.h());
			}
			return this.BackColor;
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06001670 RID: 5744 RVA: 0x000928F0 File Offset: 0x00090AF0
		// (set) Token: 0x06001671 RID: 5745 RVA: 0x000928F8 File Offset: 0x00090AF8
		[Description("Determines the appearance of the check box control")]
		[DefaultValue(System.Windows.Forms.Appearance.Normal)]
		public System.Windows.Forms.Appearance Appearance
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
					this.n();
				}
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06001672 RID: 5746 RVA: 0x00092910 File Offset: 0x00090B10
		// (set) Token: 0x06001673 RID: 5747 RVA: 0x00092918 File Offset: 0x00090B18
		[Description("Indicates whether the Checked or CheckState values and the check box's appearance are automatically changed when the check box is clicked.")]
		[DefaultValue(true)]
		public bool AutoCheck
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001674 RID: 5748 RVA: 0x00092921 File Offset: 0x00090B21
		// (set) Token: 0x06001675 RID: 5749 RVA: 0x00092929 File Offset: 0x00090B29
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Browsable(true)]
		[DefaultValue(false)]
		[Description("Indicates whether the control will automatically size itself to fit its contents.")]
		[Localizable(true)]
		public new bool AutoSize
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value != this.d)
				{
					this.d = value;
					this.n();
				}
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001676 RID: 5750 RVA: 0x00092941 File Offset: 0x00090B41
		// (set) Token: 0x06001677 RID: 5751 RVA: 0x00092949 File Offset: 0x00090B49
		[DefaultValue(null)]
		[Localizable(true)]
		[Description("The image that is displayed on the control.")]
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
					this.n();
				}
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001678 RID: 5752 RVA: 0x00092961 File Offset: 0x00090B61
		// (set) Token: 0x06001679 RID: 5753 RVA: 0x00092969 File Offset: 0x00090B69
		[DefaultValue(ContentAlignment.MiddleLeft)]
		[Description("Determines the location of the check box inside the control")]
		public ContentAlignment CheckAlign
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
					this.n();
				}
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x0600167A RID: 5754 RVA: 0x00092981 File Offset: 0x00090B81
		// (set) Token: 0x0600167B RID: 5755 RVA: 0x00092989 File Offset: 0x00090B89
		[DefaultValue(Janus.Windows.EditControls.ImageAlignment.Center)]
		[Description("Determines the vertical alignment of the image.")]
		public ImageAlignment ImageVerticalAlignment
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
					this.n();
				}
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x0600167C RID: 5756 RVA: 0x000929A1 File Offset: 0x00090BA1
		// (set) Token: 0x0600167D RID: 5757 RVA: 0x000929A9 File Offset: 0x00090BA9
		[Description("Determines the vertical alignment of the text.")]
		[DefaultValue(TextAlignment.Center)]
		[Localizable(false)]
		public TextAlignment TextVerticalAlignment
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
					this.n();
				}
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x0600167E RID: 5758 RVA: 0x000929DE File Offset: 0x00090BDE
		// (set) Token: 0x0600167F RID: 5759 RVA: 0x000929E6 File Offset: 0x00090BE6
		[DefaultValue(null)]
		[Localizable(true)]
		[Description("The icon that is displayed on the control.")]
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
					this.n();
				}
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06001680 RID: 5760 RVA: 0x000929FE File Offset: 0x00090BFE
		// (set) Token: 0x06001681 RID: 5761 RVA: 0x00092A06 File Offset: 0x00090C06
		[DefaultValue(null)]
		[Description("The ImageList that contains the images used in the control.")]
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
					this.n();
				}
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06001682 RID: 5762 RVA: 0x00092A1E File Offset: 0x00090C1E
		// (set) Token: 0x06001683 RID: 5763 RVA: 0x00092A26 File Offset: 0x00090C26
		[Description("Represents the index of the image in the ImageList associated with this control.")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[Localizable(true)]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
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
					this.n();
				}
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06001684 RID: 5764 RVA: 0x00092A4E File Offset: 0x00090C4E
		// (set) Token: 0x06001685 RID: 5765 RVA: 0x00092A56 File Offset: 0x00090C56
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Localizable(true)]
		[Description("Represents the key accessor for the image in the ImageList associated with this control.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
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
					this.n();
				}
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001686 RID: 5766 RVA: 0x00092A89 File Offset: 0x00090C89
		// (set) Token: 0x06001687 RID: 5767 RVA: 0x00092A91 File Offset: 0x00090C91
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
					this.n();
				}
			}
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x00092AAE File Offset: 0x00090CAE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageSize()
		{
			return this.a.Width != 16 || this.a.Height != 16;
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x00092AD3 File Offset: 0x00090CD3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageSize()
		{
			this.ImageSize = new Size(16, 16);
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x0600168A RID: 5770 RVA: 0x00092AE4 File Offset: 0x00090CE4
		// (set) Token: 0x0600168B RID: 5771 RVA: 0x00092AEC File Offset: 0x00090CEC
		[Description("The text that is shown when the mouse hovers over the control.")]
		[DefaultValue("")]
		[Localizable(true)]
		public string ToolTipText
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x0600168C RID: 5772 RVA: 0x00092AF5 File Offset: 0x00090CF5
		// (set) Token: 0x0600168D RID: 5773 RVA: 0x00092AFD File Offset: 0x00090CFD
		[DefaultValue(true)]
		[Description("Indicates whether the control should display focus rectangles.")]
		public bool ShowFocusRectangle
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

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x0600168E RID: 5774 RVA: 0x00092B15 File Offset: 0x00090D15
		// (set) Token: 0x0600168F RID: 5775 RVA: 0x00092B1D File Offset: 0x00090D1D
		[Localizable(false)]
		[DefaultValue(ImageHorizontalAlignment.BeforeText)]
		[Description("Determines the horizontal alignment of the image.")]
		public ImageHorizontalAlignment ImageAlignment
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
					this.n();
				}
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001690 RID: 5776 RVA: 0x00092B35 File Offset: 0x00090D35
		// (set) Token: 0x06001691 RID: 5777 RVA: 0x00092B58 File Offset: 0x00090D58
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
					this.n();
				}
			}
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x00092B99 File Offset: 0x00090D99
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.n();
			}
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x00092BBA File Offset: 0x00090DBA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001694 RID: 5780 RVA: 0x00092BC7 File Offset: 0x00090DC7
		// (set) Token: 0x06001695 RID: 5781 RVA: 0x00092BE3 File Offset: 0x00090DE3
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public bool UseThemes
		{
			get
			{
				if (this.h() != null)
				{
					return this.h().UseThemes;
				}
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x00092BFB File Offset: 0x00090DFB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.f;
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x00092C06 File Offset: 0x00090E06
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x00092C0F File Offset: 0x00090E0F
		internal bool f()
		{
			return this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2003 || this.VisualStyle == Janus.Windows.UI.VisualStyle.VS2005 || this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007;
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001699 RID: 5785 RVA: 0x00092C30 File Offset: 0x00090E30
		// (set) Token: 0x0600169A RID: 5786 RVA: 0x00092C7C File Offset: 0x00090E7C
		[Description("Specifies after which appearance style the control will be formatted")]
		[Localizable(false)]
		public Janus.Windows.UI.VisualStyle VisualStyle
		{
			get
			{
				if (this.h() == null)
				{
					return this.a;
				}
				if (this.h().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return Janus.Windows.UI.VisualStyle.Standard;
				}
				if (this.h().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return Janus.Windows.UI.VisualStyle.VS2005;
				}
				if (this.h().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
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
					this.i();
				}
			}
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x00092CB7 File Offset: 0x00090EB7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != Janus.Windows.UI.VisualStyle.Standard;
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x00092CC5 File Offset: 0x00090EC5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = Janus.Windows.UI.VisualStyle.Standard;
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x0600169D RID: 5789 RVA: 0x00092CCE File Offset: 0x00090ECE
		// (set) Token: 0x0600169E RID: 5790 RVA: 0x00092CD8 File Offset: 0x00090ED8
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
					this.i();
				}
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x0600169F RID: 5791 RVA: 0x00092D39 File Offset: 0x00090F39
		// (set) Token: 0x060016A0 RID: 5792 RVA: 0x00092D5A File Offset: 0x00090F5A
		[Localizable(false)]
		[DefaultValue(Janus.Windows.UI.Office2007ColorScheme.Default)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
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
					this.a = null;
					this.n();
				}
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x060016A1 RID: 5793 RVA: 0x00092D96 File Offset: 0x00090F96
		// (set) Token: 0x060016A2 RID: 5794 RVA: 0x00092DB2 File Offset: 0x00090FB2
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.h() != null)
				{
					return this.h().Office2007CustomColor;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a = null;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x00092DD6 File Offset: 0x00090FD6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x00092DE6 File Offset: 0x00090FE6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x00092DF3 File Offset: 0x00090FF3
		internal Office2007ControlRenderer g()
		{
			if (this.a == null)
			{
				this.a = Office2007SchemeInformation.GetControlRenderer(JNSBD.a(this.Office2007ColorScheme), this.Office2007CustomColor);
			}
			return this.a;
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x060016A6 RID: 5798 RVA: 0x00092E1F File Offset: 0x0009101F
		// (set) Token: 0x060016A7 RID: 5799 RVA: 0x00092E27 File Offset: 0x00091027
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[Category("Appearance")]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[DefaultValue(null)]
		public string ColorScheme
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
					this.i();
				}
			}
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x00092E44 File Offset: 0x00091044
		internal JanusColorScheme h()
		{
			return this.a;
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x00092E4C File Offset: 0x0009104C
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x00092E55 File Offset: 0x00091055
		private void i()
		{
			this.a = null;
			this.a(this.j());
			this.a.a(this.VisualStyle, this.h());
			this.n();
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x00092E87 File Offset: 0x00091087
		internal JanusColorScheme j()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.c];
			}
			return null;
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x00092EA9 File Offset: 0x000910A9
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.j())
			{
				this.i();
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x060016AD RID: 5805 RVA: 0x00092EC7 File Offset: 0x000910C7
		// (set) Token: 0x060016AE RID: 5806 RVA: 0x00092ECF File Offset: 0x000910CF
		[DefaultValue(TextAlignment.Near)]
		[Description("Determines the alignment of the text.")]
		[Localizable(false)]
		public TextAlignment TextAlignment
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
				if (value == TextAlignment.Empty)
				{
					value = TextAlignment.Near;
				}
				if (value != this.b)
				{
					this.b = value;
					this.n();
				}
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x060016AF RID: 5807 RVA: 0x00092F0A File Offset: 0x0009110A
		[Description("Represents the format style properties used to draw the control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle FormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x00092F12 File Offset: 0x00091112
		internal bool k()
		{
			return this.g;
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x00092F1A File Offset: 0x0009111A
		internal void a(bool A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				if (this.g)
				{
					this.a(this.b);
				}
				else
				{
					this.a(global::a.a(""));
				}
				base.Invalidate();
			}
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x00092F58 File Offset: 0x00091158
		internal bool l()
		{
			return this.h;
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x00092F60 File Offset: 0x00091160
		internal void b(bool A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x00092F78 File Offset: 0x00091178
		internal void m()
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

		// Token: 0x060016B5 RID: 5813 RVA: 0x00092FB0 File Offset: 0x000911B0
		private void a(string A_1)
		{
			if (A_1 == null || A_1.Length == 0)
			{
				this.m();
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
				this.a = new JNSCC(this.Font, this.h(), this.UseCompatibleTextRendering);
				this.a.a(A_1, this);
				return;
			}
			this.a.a(A_1);
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x00093042 File Offset: 0x00091242
		private void n()
		{
			this.a = true;
			base.Invalidate();
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x00093054 File Offset: 0x00091254
		private Rectangle a(int A_1, ref Rectangle A_2)
		{
			if (this.a == System.Windows.Forms.Appearance.Button)
			{
				return Rectangle.Empty;
			}
			ContentAlignment contentAlignment = this.CheckAlign;
			if (this.RightToLeft == RightToLeft.Yes)
			{
				ContentAlignment contentAlignment2 = contentAlignment;
				if (contentAlignment2 <= ContentAlignment.MiddleLeft)
				{
					if (contentAlignment2 != ContentAlignment.TopLeft)
					{
						if (contentAlignment2 != ContentAlignment.TopRight)
						{
							if (contentAlignment2 == ContentAlignment.MiddleLeft)
							{
								contentAlignment = ContentAlignment.MiddleRight;
							}
						}
						else
						{
							contentAlignment = ContentAlignment.TopLeft;
						}
					}
					else
					{
						contentAlignment = ContentAlignment.TopRight;
					}
				}
				else if (contentAlignment2 != ContentAlignment.MiddleRight)
				{
					if (contentAlignment2 != ContentAlignment.BottomLeft)
					{
						if (contentAlignment2 == ContentAlignment.BottomRight)
						{
							contentAlignment = ContentAlignment.BottomLeft;
						}
					}
					else
					{
						contentAlignment = ContentAlignment.BottomRight;
					}
				}
				else
				{
					contentAlignment = ContentAlignment.MiddleLeft;
				}
			}
			ContentAlignment contentAlignment3 = contentAlignment;
			int num;
			if (contentAlignment3 <= ContentAlignment.BottomLeft)
			{
				switch (contentAlignment3)
				{
				case ContentAlignment.TopLeft:
				case ContentAlignment.TopCenter:
				case ContentAlignment.TopRight:
					num = A_2.Top;
					goto IL_DE;
				case (ContentAlignment)3:
					goto IL_CC;
				default:
					if (contentAlignment3 != ContentAlignment.BottomLeft)
					{
						goto IL_CC;
					}
					break;
				}
			}
			else if (contentAlignment3 != ContentAlignment.BottomCenter && contentAlignment3 != ContentAlignment.BottomRight)
			{
				goto IL_CC;
			}
			num = A_2.Bottom - A_1;
			goto IL_DE;
			IL_CC:
			num = A_2.Y + (A_2.Height - A_1) / 2;
			IL_DE:
			if (num < 0)
			{
				num = 0;
			}
			Rectangle empty = Rectangle.Empty;
			ContentAlignment contentAlignment4 = contentAlignment;
			if (contentAlignment4 <= ContentAlignment.MiddleCenter)
			{
				switch (contentAlignment4)
				{
				case ContentAlignment.TopLeft:
					break;
				case ContentAlignment.TopCenter:
					goto IL_180;
				case (ContentAlignment)3:
					return empty;
				case ContentAlignment.TopRight:
					goto IL_1A5;
				default:
					if (contentAlignment4 != ContentAlignment.MiddleLeft)
					{
						if (contentAlignment4 != ContentAlignment.MiddleCenter)
						{
							return empty;
						}
						goto IL_180;
					}
					break;
				}
			}
			else if (contentAlignment4 <= ContentAlignment.BottomLeft)
			{
				if (contentAlignment4 == ContentAlignment.MiddleRight)
				{
					goto IL_1A5;
				}
				if (contentAlignment4 != ContentAlignment.BottomLeft)
				{
					return empty;
				}
			}
			else
			{
				if (contentAlignment4 == ContentAlignment.BottomCenter)
				{
					goto IL_180;
				}
				if (contentAlignment4 != ContentAlignment.BottomRight)
				{
					return empty;
				}
				goto IL_1A5;
			}
			empty = new Rectangle(A_2.X, num, A_1, A_1);
			A_2.Width -= A_1 + 2;
			A_2.X += A_1 + 2;
			return empty;
			IL_180:
			int num2 = A_2.X + (A_2.Width - A_1) / 2;
			if (num2 < 0)
			{
				num2 = 0;
			}
			empty = new Rectangle(num2, num, A_1, A_1);
			return empty;
			IL_1A5:
			empty = new Rectangle(A_2.Right - A_1 - 1, num, A_1, A_1);
			A_2.Width -= A_1 + 2;
			return empty;
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x0009322C File Offset: 0x0009142C
		private void a(Graphics A_1, Font A_2, Size A_3, JNSBW A_4)
		{
			int num = base.Height;
			int num2 = base.Width;
			if (this.Dock != DockStyle.Right && this.Dock != DockStyle.Left)
			{
				num = A_2.Height;
				if (A_3.Height > num)
				{
					num = A_3.Height;
				}
				num += 4;
				num += base.Padding.Top + base.Padding.Bottom;
			}
			if (this.Dock != DockStyle.Bottom && this.Dock != DockStyle.Top && this.Dock != DockStyle.Fill)
			{
				int num3 = (int)A_4.a(A_1, this.Text, A_2, 0).Width;
				num2 = 13 + num3 + 4;
				if (!A_3.IsEmpty)
				{
					num2 += A_3.Width + 4;
				}
				num2 += base.Padding.Left + base.Padding.Right;
			}
			base.Size = new Size(num2, num);
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x00093318 File Offset: 0x00091518
		internal void a(Graphics A_1, UIFormatStyle A_2, JNSBW A_3)
		{
			Size size = this.p();
			Font font = A_2.a(this.Font);
			if (this.AutoSize)
			{
				this.a(A_1, font, size, A_3);
			}
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.X += base.Padding.Left;
			clientRectangle.Y += base.Padding.Top;
			clientRectangle.Width -= base.Padding.Left + base.Padding.Right;
			clientRectangle.Height -= base.Padding.Bottom + base.Padding.Top;
			this.a = this.a(13, ref clientRectangle);
			this.c = clientRectangle;
			if (!size.IsEmpty)
			{
				int num = this.c.Width;
				if (this.a != ImageHorizontalAlignment.Center)
				{
					num -= size.Width;
				}
				int x = JNSBD.a(A_1, size, ref this.c, num, this.a, this.Text, A_3, font);
				int num2 = clientRectangle.Top;
				if (this.a == Janus.Windows.EditControls.ImageAlignment.Center)
				{
					num2 = clientRectangle.Y + (clientRectangle.Height - size.Height) / 2;
				}
				else if (this.a == Janus.Windows.EditControls.ImageAlignment.Bottom)
				{
					num2 = clientRectangle.Bottom - size.Height - 1;
				}
				if (num2 < 0)
				{
					num2 = 0;
				}
				this.b = new Rectangle(x, num2, size.Width, size.Height);
			}
			else
			{
				this.b = Rectangle.Empty;
				JNSBD.a(A_1, size, ref this.c, this.c.Width, this.a, this.Text, A_3, font);
			}
			int num3 = (int)A_3.a(A_1, this.Text, font, this.c.Width).Height;
			if (this.a == TextAlignment.Near)
			{
				this.c.Y = clientRectangle.Top;
				this.b = clientRectangle.Top + num3 + 1;
			}
			else if (this.a == TextAlignment.Far)
			{
				this.c.Y = clientRectangle.Bottom - this.c.Height - 1;
				this.b = this.c.Y + num3 + 1;
			}
			else
			{
				this.c.Height = clientRectangle.Height - 2;
				int num4 = (this.c.Height - num3) / 2;
				this.b = num4 + num3;
			}
			if (this.c.Y < 0)
			{
				this.c.Y = 0;
			}
			this.a = false;
		}

		// Token: 0x060016BA RID: 5818 RVA: 0x000935D0 File Offset: 0x000917D0
		private int o()
		{
			if (this.ImageList != null)
			{
				if (this.a.Length > 0 && this.ImageList.Images.ContainsKey(this.a))
				{
					return this.ImageList.Images.IndexOfKey(this.a);
				}
				if (this.a >= 0 && this.a < this.a.Images.Count)
				{
					return this.a;
				}
			}
			return -1;
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x0009364C File Offset: 0x0009184C
		private Size p()
		{
			Size result = Size.Empty;
			if (this.a != null)
			{
				result = this.a.Size;
			}
			else if (this.a != null)
			{
				result = this.a.Size;
			}
			else if (this.a != null)
			{
				if (this.a.Length > 0 && this.ImageList.Images.ContainsKey(this.a))
				{
					result = this.ImageList.ImageSize;
				}
				else if (this.a >= 0 && this.a < this.a.Images.Count)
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

		// Token: 0x060016BC RID: 5820 RVA: 0x00093712 File Offset: 0x00091912
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			this.n();
			base.OnRightToLeftChanged(e);
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x00093721 File Offset: 0x00091921
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			this.n();
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x00093730 File Offset: 0x00091930
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			base.Invalidate();
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x0009373F File Offset: 0x0009193F
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			JNSBD.a(this, false);
			base.Invalidate();
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x00093758 File Offset: 0x00091958
		protected override void OnMouseEnter(EventArgs e)
		{
			Form form = JNSBD.a(this);
			if (form != null && form.ContainsFocus)
			{
				this.a(true);
			}
			base.OnMouseEnter(e);
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x00093785 File Offset: 0x00091985
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(false);
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x00093795 File Offset: 0x00091995
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.a.a(this.a, this.h());
			base.Invalidate();
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x000937BC File Offset: 0x000919BC
		protected override void OnMouseMove(MouseEventArgs me)
		{
			base.OnMouseMove(me);
			if (base.Enabled)
			{
				Form form = JNSBD.a(this);
				if (form != null && form.ContainsFocus)
				{
					if (!base.ClientRectangle.Contains(me.X, me.Y))
					{
						this.a(false);
						return;
					}
					this.a(true);
				}
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x060016C4 RID: 5828 RVA: 0x00093815 File Offset: 0x00091A15
		// (set) Token: 0x060016C5 RID: 5829 RVA: 0x0009381D File Offset: 0x00091A1D
		[DefaultValue(true)]
		[Description("Indicates whether the control automatically wraps words to the beginning of the next line when necessary.")]
		public bool WordWrap
		{
			get
			{
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					this.i = value;
					this.n();
				}
			}
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x00093835 File Offset: 0x00091A35
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			JNSBD.a(this);
			if (e.Button == MouseButtons.Left)
			{
				this.b(true);
			}
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x00093859 File Offset: 0x00091A59
		protected override void OnPaddingChanged(EventArgs e)
		{
			base.OnPaddingChanged(e);
			this.n();
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x00093868 File Offset: 0x00091A68
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.n();
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x00093877 File Offset: 0x00091A77
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.n();
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x00093888 File Offset: 0x00091A88
		internal void a(Graphics A_1, UIFormatStyle A_2, bool A_3, bool A_4, bool A_5, bool A_6, bool A_7)
		{
			Pen pen;
			if (base.Enabled)
			{
				Brush brush;
				if (A_4 || A_5 || A_3)
				{
					if (A_4 && (A_5 || A_3))
					{
						brush = new SolidBrush(this.a.d);
					}
					else if (A_4)
					{
						brush = new SolidBrush(this.a.c);
					}
					else
					{
						brush = new SolidBrush(this.a.e);
					}
					pen = new Pen(JNSBD.a(ColorName.Highlight, this.h()));
				}
				else
				{
					Color color = JNSBD.a(ColorName.ControlDark, this.h());
					if (!A_7)
					{
						if (this.f())
						{
							brush = new LinearGradientBrush(base.ClientRectangle, this.a.a, this.a.b, LinearGradientMode.Vertical);
							Blend blend = new Blend(4);
							blend.Positions = new float[]
							{
								0f,
								0.53f,
								0.53f,
								1f
							};
							blend.Factors = new float[]
							{
								0f,
								0.3f,
								0.35f,
								1f
							};
							((LinearGradientBrush)brush).Blend = blend;
							pen = new Pen(color);
						}
						else
						{
							A_2.Blend = 0.5f;
							brush = A_2.a(base.ClientRectangle);
							pen = new Pen(ControlPaint.Dark(A_2.a()));
						}
					}
					else
					{
						brush = new SolidBrush(JNSBD.a(ColorName.Control, this.h()));
						pen = new Pen(color);
					}
				}
				if (brush != null)
				{
					A_1.FillRectangle(brush, base.ClientRectangle);
					brush.Dispose();
				}
			}
			else
			{
				pen = new Pen(JNSBD.a(ColorName.ControlDark, this.h()));
			}
			if (pen != null)
			{
				JNSBD.a(A_1, pen, base.ClientRectangle);
				pen.Dispose();
			}
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x00093A18 File Offset: 0x00091C18
		internal void a(Graphics A_1, UIFormatStyle A_2, Rectangle A_3, bool A_4, bool A_5)
		{
			bool flag = base.Enabled && !A_5;
			bool flag2 = this.k();
			bool flag3 = this.l() || A_4;
			Rectangle clientRectangle = base.ClientRectangle;
			bool flag4 = true;
			if (this.f())
			{
				if (this.a != null)
				{
					this.a.a(A_1, clientRectangle, flag2, flag3, flag, false, true, true, this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007);
					return;
				}
				this.a(A_1, A_2, A_4, flag2, flag3, flag, A_5);
				return;
			}
			else
			{
				if (this.a != null)
				{
					this.a.d(A_1, base.ClientRectangle, flag2 || A_4, flag3 || A_4, flag, base.ContainsFocus);
					return;
				}
				if (this.VisualStyle == Janus.Windows.UI.VisualStyle.OfficeXP)
				{
					this.a(A_1, A_2, A_4, flag2, flag3, flag, A_5);
					return;
				}
				JNSBD.a(A_1, A_2, A_3, clientRectangle);
				if (flag4)
				{
					this.a(A_1, clientRectangle, A_2, A_4, flag2, flag3, A_5);
				}
				return;
			}
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x00093AFC File Offset: 0x00091CFC
		private void a(Graphics A_1, Rectangle A_2, UIFormatStyle A_3, bool A_4, bool A_5, bool A_6, bool A_7)
		{
			if ((A_5 && A_6) || A_4)
			{
				JNSBD.a(A_1, A_3.BackColor, A_2, Janus.Windows.UI.BorderStyle.SunkenLight3D);
				return;
			}
			if (A_7)
			{
				using (Pen pen = new Pen(JNSBD.a(ColorName.ControlDark, this.h())))
				{
					JNSBD.a(A_1, pen, A_2);
					return;
				}
			}
			JNSBD.a(A_1, A_3.BackColor, A_2, Janus.Windows.UI.BorderStyle.RaisedLight3D);
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x00093B70 File Offset: 0x00091D70
		internal void b(Graphics A_1, UIFormatStyle A_2, JNSBW A_3)
		{
			if (!this.b.IsEmpty)
			{
				Image a_ = null;
				bool flag = false;
				if (this.a != null)
				{
					a_ = this.a;
				}
				else if (this.ImageList != null)
				{
					int num = this.o();
					if (num >= 0 && num <= this.a.Images.Count)
					{
						a_ = this.ImageList.Images[num];
						JNSBD.a(A_1, this.Icon, a_, num, this.ImageList, this.b, base.Enabled, false, false, A_2.BackColor, Janus.Windows.UI.VisualStyle.Standard, this.UseThemes, null);
						flag = true;
					}
				}
				if (!flag)
				{
					JNSBD.a(A_1, this.Icon, a_, -1, null, this.b, base.Enabled, false, false, A_2.BackColor, Janus.Windows.UI.VisualStyle.Standard, this.UseThemes, null);
				}
			}
			Color a_2 = A_2.c();
			if (!a_2.IsEmpty)
			{
				A_3.a(A_1, this.Text, this.c, A_2.a(this.Font), a_2);
			}
			if (this.Focused && this.ShowFocusRectangle)
			{
				Pen pen = new Pen(SystemColors.WindowFrame);
				pen.DashStyle = DashStyle.Dot;
				Rectangle clientRectangle = this.c;
				if (this.a == System.Windows.Forms.Appearance.Button)
				{
					clientRectangle = base.ClientRectangle;
					clientRectangle.Inflate(-3, -3);
				}
				else
				{
					if (!this.UseCompatibleTextRendering)
					{
						clientRectangle.Inflate(2, 0);
					}
					if (clientRectangle.Height > base.ClientRectangle.Height)
					{
						clientRectangle.Height = base.ClientRectangle.Height;
					}
				}
				JNSBD.a(A_1, pen, clientRectangle);
				pen.Dispose();
			}
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x00093D0C File Offset: 0x00091F0C
		internal JNSBW q()
		{
			JNSBW jnsbw = new JNSBW(!this.UseCompatibleTextRendering);
			jnsbw.a(this.RightToLeft);
			jnsbw.b(true);
			jnsbw.c(true);
			jnsbw.a(StringTrimming.EllipsisCharacter);
			if (this.b == TextAlignment.Center)
			{
				jnsbw.a(StringAlignment.Center);
			}
			else if (this.b == TextAlignment.Far)
			{
				jnsbw.a(StringAlignment.Far);
			}
			else
			{
				jnsbw.a(StringAlignment.Near);
			}
			if (this.a == TextAlignment.Near)
			{
				jnsbw.b(StringAlignment.Near);
			}
			else if (this.a == TextAlignment.Far)
			{
				jnsbw.b(StringAlignment.Far);
			}
			else
			{
				jnsbw.b(StringAlignment.Center);
			}
			if (!this.AutoSize)
			{
				jnsbw.a(this.WordWrap);
			}
			return jnsbw;
		}

		// Token: 0x0400089C RID: 2204
		private Container a;

		// Token: 0x0400089D RID: 2205
		internal bool a = true;

		// Token: 0x0400089E RID: 2206
		internal Rectangle a = Rectangle.Empty;

		// Token: 0x0400089F RID: 2207
		internal Rectangle b = Rectangle.Empty;

		// Token: 0x040008A0 RID: 2208
		internal Rectangle c = Rectangle.Empty;

		// Token: 0x040008A1 RID: 2209
		internal JNSAX a;

		// Token: 0x040008A2 RID: 2210
		internal JNSCY a;

		// Token: 0x040008A3 RID: 2211
		private Janus.Windows.UI.Office2007ColorScheme a;

		// Token: 0x040008A4 RID: 2212
		private UIBarsLicenseProvider.a a;

		// Token: 0x040008A5 RID: 2213
		private static readonly object a = new object();

		// Token: 0x040008A6 RID: 2214
		private static bool b;

		// Token: 0x040008A7 RID: 2215
		private System.Windows.Forms.Appearance a;

		// Token: 0x040008A8 RID: 2216
		private bool c = true;

		// Token: 0x040008A9 RID: 2217
		private bool d;

		// Token: 0x040008AA RID: 2218
		private Image a;

		// Token: 0x040008AB RID: 2219
		private ContentAlignment a = ContentAlignment.MiddleLeft;

		// Token: 0x040008AC RID: 2220
		private ImageAlignment a;

		// Token: 0x040008AD RID: 2221
		private TextAlignment a = TextAlignment.Center;

		// Token: 0x040008AE RID: 2222
		private Icon a;

		// Token: 0x040008AF RID: 2223
		private ImageList a;

		// Token: 0x040008B0 RID: 2224
		private int a = -1;

		// Token: 0x040008B1 RID: 2225
		private string a = global::a.a("");

		// Token: 0x040008B2 RID: 2226
		private Size a = new Size(16, 16);

		// Token: 0x040008B3 RID: 2227
		private string b = global::a.a("");

		// Token: 0x040008B4 RID: 2228
		private bool e = true;

		// Token: 0x040008B5 RID: 2229
		private ImageHorizontalAlignment a = ImageHorizontalAlignment.BeforeText;

		// Token: 0x040008B6 RID: 2230
		private bool? a;

		// Token: 0x040008B7 RID: 2231
		private bool f = true;

		// Token: 0x040008B8 RID: 2232
		private Janus.Windows.UI.VisualStyle a = Janus.Windows.UI.VisualStyle.Standard;

		// Token: 0x040008B9 RID: 2233
		private VisualStyleManager a;

		// Token: 0x040008BA RID: 2234
		private Color a;

		// Token: 0x040008BB RID: 2235
		private Office2007ControlRenderer a;

		// Token: 0x040008BC RID: 2236
		private string c;

		// Token: 0x040008BD RID: 2237
		private JanusColorScheme a;

		// Token: 0x040008BE RID: 2238
		private TextAlignment b = TextAlignment.Near;

		// Token: 0x040008BF RID: 2239
		private UIFormatStyle a;

		// Token: 0x040008C0 RID: 2240
		private bool g;

		// Token: 0x040008C1 RID: 2241
		private bool h;

		// Token: 0x040008C2 RID: 2242
		private JNSCC a;

		// Token: 0x040008C3 RID: 2243
		private ToolTip a;

		// Token: 0x040008C4 RID: 2244
		private int b;

		// Token: 0x040008C5 RID: 2245
		private bool i = true;
	}
}
