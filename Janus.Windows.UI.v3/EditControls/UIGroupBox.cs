using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common;
using Janus.Windows.UI;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Internal;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000F0 RID: 240
	[Designer(typeof(ContainerDesigner))]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[ToolboxItem(true)]
	public class UIGroupBox : ScrollableControl, IFormatStyleOwner, ISupportInitialize, ISupportVisualStyles
	{
		// Token: 0x060019C6 RID: 6598 RVA: 0x000A5648 File Offset: 0x000A3848
		public UIGroupBox()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				this.c();
			}
			this.a();
			base.SetStyle(ControlStyles.ContainerControl, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			this.a = new UIFormatStyle(this);
			this.b = new UIFormatStyle(this);
			this.TabStop = false;
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x000A5755 File Offset: 0x000A3955
		private void a(object A_1, EventArgs A_2)
		{
			this.a = null;
			base.Invalidate(true);
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x000A5768 File Offset: 0x000A3968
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
			base.Dispose(disposing);
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x000A57C9 File Offset: 0x000A39C9
		private void a()
		{
			this.a = new Container();
			base.Size = new Size(200, 100);
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x000A57E8 File Offset: 0x000A39E8
		internal UIBarsLicenseProvider.b b()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x000A5800 File Offset: 0x000A3A00
		private void c()
		{
			if (UIGroupBox.b)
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
						LicenseManager.LockContext(UIGroupBox.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIGroupBox), this);
						if (this.a != null)
						{
							UIGroupBox.b = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UIGroupBox.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIGroupBox), this);
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060019CC RID: 6604 RVA: 0x000A58C8 File Offset: 0x000A3AC8
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x000A58CB File Offset: 0x000A3ACB
		void IFormatStyleOwner.PropertyChange()
		{
			this.l();
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x000A58D3 File Offset: 0x000A3AD3
		void ISupportInitialize.BeginInit()
		{
			this.c = true;
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x000A58DC File Offset: 0x000A3ADC
		void ISupportInitialize.EndInit()
		{
			if (this.c)
			{
				this.c = false;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x060019D0 RID: 6608 RVA: 0x000A58ED File Offset: 0x000A3AED
		// (set) Token: 0x060019D1 RID: 6609 RVA: 0x000A58F5 File Offset: 0x000A3AF5
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(false)]
		[Browsable(false)]
		public new bool TabStop
		{
			get
			{
				return base.TabStop;
			}
			set
			{
				base.TabStop = value;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x060019D2 RID: 6610 RVA: 0x000A58FE File Offset: 0x000A3AFE
		// (set) Token: 0x060019D3 RID: 6611 RVA: 0x000A591A File Offset: 0x000A3B1A
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public bool UseThemes
		{
			get
			{
				if (this.f() != null)
				{
					return this.f().UseThemes;
				}
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x060019D4 RID: 6612 RVA: 0x000A5932 File Offset: 0x000A3B32
		// (set) Token: 0x060019D5 RID: 6613 RVA: 0x000A5954 File Offset: 0x000A3B54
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

		// Token: 0x060019D6 RID: 6614 RVA: 0x000A5995 File Offset: 0x000A3B95
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.l();
			}
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x000A59B6 File Offset: 0x000A3BB6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x000A59C3 File Offset: 0x000A3BC3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.d;
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x000A59CE File Offset: 0x000A3BCE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x000A59D7 File Offset: 0x000A3BD7
		internal bool d()
		{
			return this.VisualStyle == PanelVisualStyle.Office2003 || this.VisualStyle == PanelVisualStyle.VS2005 || this.VisualStyle == PanelVisualStyle.Office2007;
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x060019DB RID: 6619 RVA: 0x000A59F8 File Offset: 0x000A3BF8
		// (set) Token: 0x060019DC RID: 6620 RVA: 0x000A5A44 File Offset: 0x000A3C44
		[Description("Specifies after which appearance style the control will be formatted")]
		public PanelVisualStyle VisualStyle
		{
			get
			{
				if (this.f() == null)
				{
					return this.a;
				}
				if (this.f().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return PanelVisualStyle.Standard;
				}
				if (this.f().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return PanelVisualStyle.VS2005;
				}
				if (this.f().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return PanelVisualStyle.Office2007;
				}
				return PanelVisualStyle.Office2003;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelVisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x000A5A79 File Offset: 0x000A3C79
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != PanelVisualStyle.Standard;
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x000A5A87 File Offset: 0x000A3C87
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = PanelVisualStyle.Standard;
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x060019DF RID: 6623 RVA: 0x000A5A90 File Offset: 0x000A3C90
		// (set) Token: 0x060019E0 RID: 6624 RVA: 0x000A5A98 File Offset: 0x000A3C98
		[DefaultValue(null)]
		[Category("Appearance")]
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
					this.g();
				}
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x000A5AF9 File Offset: 0x000A3CF9
		// (set) Token: 0x060019E2 RID: 6626 RVA: 0x000A5B1A File Offset: 0x000A3D1A
		[DefaultValue(Janus.Windows.UI.Office2007ColorScheme.Default)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[Localizable(false)]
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
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x060019E3 RID: 6627 RVA: 0x000A5B57 File Offset: 0x000A3D57
		// (set) Token: 0x060019E4 RID: 6628 RVA: 0x000A5B73 File Offset: 0x000A3D73
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.f() != null)
				{
					return this.f().Office2007CustomColor;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a = null;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x000A5B98 File Offset: 0x000A3D98
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x000A5BA8 File Offset: 0x000A3DA8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x000A5BB5 File Offset: 0x000A3DB5
		internal JNSBQ e()
		{
			if (this.a == null)
			{
				this.a = new JNSBQ(this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			return this.a;
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x060019E8 RID: 6632 RVA: 0x000A5BDC File Offset: 0x000A3DDC
		// (set) Token: 0x060019E9 RID: 6633 RVA: 0x000A5BE4 File Offset: 0x000A3DE4
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[Category("Appearance")]
		[DefaultValue(null)]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ColorSchemeConverter))]
		public string ColorScheme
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
					this.g();
				}
			}
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x000A5C01 File Offset: 0x000A3E01
		internal JanusColorScheme f()
		{
			return this.a;
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x000A5C09 File Offset: 0x000A3E09
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x000A5C12 File Offset: 0x000A3E12
		private void g()
		{
			this.a = null;
			this.a(this.h());
			base.Invalidate();
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x000A5C2D File Offset: 0x000A3E2D
		internal JanusColorScheme h()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x000A5C4F File Offset: 0x000A3E4F
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.h())
			{
				this.g();
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x060019EF RID: 6639 RVA: 0x000A5C70 File Offset: 0x000A3E70
		public override Rectangle DisplayRectangle
		{
			get
			{
				int num = 0;
				try
				{
					UIFormatStyle uiformatStyle = this.n();
					uiformatStyle = uiformatStyle.a(this.a);
					int num2 = 0;
					if (this.Text.Length > 0)
					{
						num2 = uiformatStyle.a(this.Font).Height + 1;
					}
					Size size = this.k();
					if (num2 < size.Height)
					{
						num = size.Height;
					}
					else
					{
						num = num2;
					}
				}
				catch
				{
				}
				Rectangle displayRectangle = base.DisplayRectangle;
				if (this.a == FrameStyle.Frame)
				{
					if (num == 0)
					{
						num = 6;
					}
					displayRectangle.Width -= 6;
					displayRectangle.X += 3;
					displayRectangle.Height -= num + 5;
					displayRectangle.Y += num + 2;
				}
				else if (num > 0 || this.a != FrameStyle.None)
				{
					if (num == 0)
					{
						num = 6;
					}
					displayRectangle.Height -= num + 5;
					displayRectangle.Y += num + 2;
				}
				return displayRectangle;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060019F0 RID: 6640 RVA: 0x000A5D78 File Offset: 0x000A3F78
		// (set) Token: 0x060019F1 RID: 6641 RVA: 0x000A5D80 File Offset: 0x000A3F80
		public new Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				if (!this.c && value.A < 255 && this.a != BackgroundStyle.Default)
				{
					throw new ArgumentException(global::a.a("ᒽᓛᓊᓗᓜᓙᓊᓛᓎᓗᓝᒉᓌᓘᓕᓘᓛᓜᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓜᓎᓝᒉᓒᓏᒉᓝᓑᓎᒉᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓒᓜᒉᓜᓎᓝᒉᓊᓜᒉᒭᓎᓏᓊᓞᓕᓝ"));
				}
				base.BackColor = value;
			}
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x000A5DB8 File Offset: 0x000A3FB8
		internal Color i()
		{
			if (this.BackColor == SystemColors.Control && this.VisualStyle != PanelVisualStyle.Office2007 && (!this.UseThemes || !JNSG.a(this.d())))
			{
				return JNSBD.a(ColorName.Control, this.f());
			}
			return this.BackColor;
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x000A5E08 File Offset: 0x000A4008
		internal Color j()
		{
			if (this.ForeColor == SystemColors.ControlText && this.f() != null)
			{
				return this.f().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060019F4 RID: 6644 RVA: 0x000A5E36 File Offset: 0x000A4036
		// (set) Token: 0x060019F5 RID: 6645 RVA: 0x000A5E40 File Offset: 0x000A4040
		[DefaultValue(BackgroundStyle.Default)]
		[Description("Specifies the background style for the control")]
		public BackgroundStyle BackgroundStyle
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
					if (this.a != BackgroundStyle.Default && this.BackColor.A != 255)
					{
						this.BackColor = SystemColors.Control;
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060019F6 RID: 6646 RVA: 0x000A5E8B File Offset: 0x000A408B
		// (set) Token: 0x060019F7 RID: 6647 RVA: 0x000A5E93 File Offset: 0x000A4093
		[DefaultValue(FrameStyle.Frame)]
		[Description("Specifies the frame style of the control.")]
		public FrameStyle FrameStyle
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
					base.OnResize(EventArgs.Empty);
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x060019F8 RID: 6648 RVA: 0x000A5EB6 File Offset: 0x000A40B6
		// (set) Token: 0x060019F9 RID: 6649 RVA: 0x000A5EBE File Offset: 0x000A40BE
		[Description("The icon that is displayed on the control.")]
		[Localizable(true)]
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
					this.l();
				}
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060019FA RID: 6650 RVA: 0x000A5ED6 File Offset: 0x000A40D6
		// (set) Token: 0x060019FB RID: 6651 RVA: 0x000A5EDE File Offset: 0x000A40DE
		[Description("The image that is displayed on the control.")]
		[DefaultValue(null)]
		[Localizable(true)]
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
					base.OnResize(EventArgs.Empty);
					this.l();
				}
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060019FC RID: 6652 RVA: 0x000A5F01 File Offset: 0x000A4101
		// (set) Token: 0x060019FD RID: 6653 RVA: 0x000A5F09 File Offset: 0x000A4109
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Description("Represents the index of the image in the ImageList associated with this control.")]
		[Localizable(true)]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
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
					this.b = global::a.a("");
					base.OnResize(EventArgs.Empty);
					this.l();
				}
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060019FE RID: 6654 RVA: 0x000A5F3C File Offset: 0x000A413C
		// (set) Token: 0x060019FF RID: 6655 RVA: 0x000A5F44 File Offset: 0x000A4144
		[Description("The key accessor for the image in the ImageList associated with this control.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Localizable(true)]
		public string ImageKey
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
					this.a = -1;
					base.OnResize(EventArgs.Empty);
					this.l();
				}
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001A00 RID: 6656 RVA: 0x000A5F82 File Offset: 0x000A4182
		// (set) Token: 0x06001A01 RID: 6657 RVA: 0x000A5F8A File Offset: 0x000A418A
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
					base.OnResize(EventArgs.Empty);
					this.l();
				}
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001A02 RID: 6658 RVA: 0x000A5FAD File Offset: 0x000A41AD
		// (set) Token: 0x06001A03 RID: 6659 RVA: 0x000A5FB5 File Offset: 0x000A41B5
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
					base.OnResize(EventArgs.Empty);
					this.l();
				}
			}
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x000A5FDD File Offset: 0x000A41DD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageSize()
		{
			return this.a.Width != 16 || this.a.Height != 16;
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x000A6002 File Offset: 0x000A4202
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageSize()
		{
			this.ImageSize = new Size(16, 16);
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001A06 RID: 6662 RVA: 0x000A6013 File Offset: 0x000A4213
		// (set) Token: 0x06001A07 RID: 6663 RVA: 0x000A601B File Offset: 0x000A421B
		[DefaultValue(ImageHorizontalAlignment.BeforeText)]
		[Description("Determines the horizontal alignment of the image.")]
		[Localizable(false)]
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
					this.l();
				}
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001A08 RID: 6664 RVA: 0x000A6033 File Offset: 0x000A4233
		// (set) Token: 0x06001A09 RID: 6665 RVA: 0x000A603B File Offset: 0x000A423B
		[Localizable(false)]
		[Description("Determines the alignment of the text.")]
		[DefaultValue(TextAlignment.Near)]
		public TextAlignment TextAlignment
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
				if (value == TextAlignment.Empty)
				{
					value = TextAlignment.Near;
				}
				if (value != this.a)
				{
					this.a = value;
					this.l();
				}
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001A0A RID: 6666 RVA: 0x000A6076 File Offset: 0x000A4276
		[Description("Represents the format style properties used to draw the control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle FormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001A0B RID: 6667 RVA: 0x000A607E File Offset: 0x000A427E
		// (set) Token: 0x06001A0C RID: 6668 RVA: 0x000A6086 File Offset: 0x000A4286
		[Description("Represents the color of the border around a the control. This property works only when the control is not painted using Windows XP Visual Stlyes.")]
		public Color BorderColor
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x000A60A3 File Offset: 0x000A42A3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBorderColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x000A60B3 File Offset: 0x000A42B3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBorderColor()
		{
			this.BorderColor = Color.Empty;
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001A0F RID: 6671 RVA: 0x000A60C0 File Offset: 0x000A42C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the format style properties used to draw the control when it is disabled.")]
		public UIFormatStyle DisabledFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x000A60C8 File Offset: 0x000A42C8
		private Size k()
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
				if (this.b.Length > 0 && this.ImageList.Images.ContainsKey(this.b))
				{
					result = this.a.ImageSize;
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

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001A11 RID: 6673 RVA: 0x000A618E File Offset: 0x000A438E
		// (set) Token: 0x06001A12 RID: 6674 RVA: 0x000A6196 File Offset: 0x000A4396
		[DefaultValue(4)]
		public int TextOffset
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
					this.l();
				}
			}
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x000A61B0 File Offset: 0x000A43B0
		private void a(Graphics A_1, JNSBW A_2, UIFormatStyle A_3)
		{
			Font font = A_3.a(this.Font);
			int num = font.Height + 1;
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Inflate(-this.b * 2, 0);
			Size a_ = this.k();
			this.b = clientRectangle;
			this.b.Height = num;
			int num2 = 0;
			if (this.Text.Length > 0)
			{
				num2 = (int)A_2.a(A_1, this.Text, font, 0).Width + 1;
			}
			if (num2 > clientRectangle.Width)
			{
				num2 = clientRectangle.Width;
			}
			if (!a_.IsEmpty)
			{
				int x = JNSBD.a(A_1, a_, ref this.b, this.a, this.Text, A_2, this.Font);
				this.a = new Rectangle(x, clientRectangle.Top, this.a.Width, this.a.Height);
				if (num > this.a.Height)
				{
					this.a.Height = num;
				}
				else
				{
					this.b.Height = this.a.Height;
				}
				if (this.b.Width != num2)
				{
					switch (this.a)
					{
					case TextAlignment.Near:
						if (this.RightToLeft == RightToLeft.Yes)
						{
							this.b.X = this.b.Right - num2;
						}
						break;
					case TextAlignment.Center:
						this.b.X = (this.b.Width - num2) / 2;
						break;
					case TextAlignment.Far:
						if (this.RightToLeft != RightToLeft.Yes)
						{
							this.b.X = this.b.Right - num2;
						}
						break;
					}
				}
				this.b.Width = num2;
				if (this.Text.Length == 0)
				{
					this.c = this.a;
				}
				else if (this.a.X <= this.b.X)
				{
					this.c = new Rectangle(this.a.X, this.a.Y, this.b.Right - this.a.X, this.a.Height);
				}
				else
				{
					this.c = new Rectangle(this.b.X, this.a.Y, this.a.Right - this.b.X, this.a.Height);
				}
			}
			else
			{
				this.a = Rectangle.Empty;
				switch (this.a)
				{
				case TextAlignment.Near:
					if (this.RightToLeft == RightToLeft.Yes)
					{
						this.b.X = this.b.Right - num2;
					}
					break;
				case TextAlignment.Center:
					this.b.X = (this.b.Width - num2) / 2;
					break;
				case TextAlignment.Far:
					if (this.RightToLeft != RightToLeft.Yes)
					{
						this.b.X = this.b.Right - num2;
					}
					break;
				}
				this.b.Width = num2;
				this.c = this.b;
			}
			this.a = false;
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x000A64E5 File Offset: 0x000A46E5
		private void l()
		{
			this.a = true;
			base.Invalidate(true);
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x000A64F5 File Offset: 0x000A46F5
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			base.OnResize(EventArgs.Empty);
			this.l();
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x000A650F File Offset: 0x000A470F
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			this.l();
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x000A651E File Offset: 0x000A471E
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.l();
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x000A652D File Offset: 0x000A472D
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 276 || m.Msg == 277)
			{
				base.Invalidate(true);
			}
			base.WndProc(ref m);
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x000A6557 File Offset: 0x000A4757
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.l();
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x000A6568 File Offset: 0x000A4768
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessMnemonic(char charCode)
		{
			if (base.Enabled && base.Visible && Control.IsMnemonic(charCode, this.Text))
			{
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					base.SelectNextControl(this, true, true, false, true);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				return true;
			}
			return base.ProcessMnemonic(charCode);
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x000A65D0 File Offset: 0x000A47D0
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			base.OnResize(EventArgs.Empty);
			this.l();
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x000A65EC File Offset: 0x000A47EC
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			if (base.Width == 0 || base.Height == 0)
			{
				return;
			}
			UIFormatStyle uiformatStyle = this.n();
			uiformatStyle = uiformatStyle.a(this.a);
			if (!base.Enabled)
			{
				uiformatStyle = uiformatStyle.a(this.b);
			}
			if (this.VisualStyle == PanelVisualStyle.Office2007 || (this.UseThemes && JNSG.a(this.d())))
			{
				this.a = new JNSAX(global::a.a("ᒫᓞᓝᓝᓘᓗ"), this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			this.a(e.Graphics, uiformatStyle, this.a != null);
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			uiformatStyle.b();
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x000A66B8 File Offset: 0x000A48B8
		protected override void OnPaint(PaintEventArgs e)
		{
			JNSBW jnsbw = this.m();
			UIFormatStyle uiformatStyle = this.n();
			uiformatStyle = uiformatStyle.a(this.a);
			if (!base.Enabled)
			{
				uiformatStyle = uiformatStyle.a(this.b);
			}
			TextAlignment textAlignment = this.a;
			if (this.RightToLeft == RightToLeft.Yes)
			{
				if (textAlignment == TextAlignment.Far)
				{
					textAlignment = TextAlignment.Near;
				}
				else if (textAlignment == TextAlignment.Near)
				{
					textAlignment = TextAlignment.Far;
				}
			}
			if (this.VisualStyle == PanelVisualStyle.Office2007 || (this.UseThemes && JNSG.a(this.d())))
			{
				this.a = new JNSAX(global::a.a("ᒫᓞᓝᓝᓘᓗ"), this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			if (this.a)
			{
				this.a(e.Graphics, jnsbw, uiformatStyle);
			}
			this.a(e.Graphics, uiformatStyle, this.a != null);
			this.a(e.Graphics, uiformatStyle, textAlignment);
			this.a(e.Graphics, uiformatStyle, jnsbw);
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			jnsbw.c();
			base.OnPaint(e);
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x000A67CC File Offset: 0x000A49CC
		private void a(Graphics A_1, UIFormatStyle A_2, bool A_3)
		{
			if (base.ClientRectangle.Width == 0 || base.ClientRectangle.Height == 0)
			{
				return;
			}
			Janus.Windows.UI.Office2007ColorScheme office2007ColorScheme = this.Office2007ColorScheme;
			Color color = this.Office2007CustomColor;
			if (office2007ColorScheme == Janus.Windows.UI.Office2007ColorScheme.Default)
			{
				office2007ColorScheme = JNSBD.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (color.IsEmpty)
			{
				color = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			switch (this.BackgroundStyle)
			{
			case BackgroundStyle.Default:
				if (!A_3 || this.d())
				{
					JNSBD.a(A_1, A_2, base.ClientRectangle, base.ClientRectangle);
					return;
				}
				return;
			case BackgroundStyle.Rebar:
				goto IL_241;
			case BackgroundStyle.TabPage:
				goto IL_412;
			case BackgroundStyle.Panel:
				goto IL_377;
			case BackgroundStyle.ExplorerBarGroupBackground:
				break;
			case BackgroundStyle.ExplorerBarBackground:
			{
				if (this.VisualStyle == PanelVisualStyle.Office2007)
				{
					JNSAX.b(A_1, base.ClientRectangle, office2007ColorScheme, color);
					return;
				}
				if (A_3)
				{
					JNSAX.a(A_1, base.ClientRectangle, this.d(), this.VisualStyle);
					return;
				}
				Color color2 = JNSBD.a(ColorName.Window, this.f());
				if (this.d())
				{
					Color color3 = JNSBD.a(ColorName.Control, this.f());
					JNSBD.a(A_1, new UIFormatStyle
					{
						BackgroundGradientMode = BackgroundGradientMode.Vertical,
						BackColor = JNSBD.a(color3, color2, 0.5f),
						BackColorGradient = color3
					}, base.ClientRectangle, base.ClientRectangle);
					return;
				}
				using (Brush brush = new SolidBrush(color2))
				{
					A_1.FillRectangle(brush, base.ClientRectangle);
					return;
				}
				break;
			}
			default:
				return;
			}
			if (A_3 && this.VisualStyle == PanelVisualStyle.VS2005)
			{
				JNSAX.a(A_1, base.ClientRectangle, this.d(), this.VisualStyle);
				return;
			}
			if (this.VisualStyle == PanelVisualStyle.Office2007)
			{
				JNSAX.a(A_1, base.ClientRectangle, office2007ColorScheme, color);
				return;
			}
			if (A_3)
			{
				JNSAX.a(A_1, base.ClientRectangle, this.d());
				return;
			}
			Color color4 = JNSBD.a(ColorName.Window, this.f());
			if (this.d())
			{
				Color a_ = JNSBD.a(ColorName.Control, this.f());
				JNSBD.a(A_1, new UIFormatStyle
				{
					BackgroundGradientMode = BackgroundGradientMode.Vertical,
					BackColor = JNSBD.a(a_, color4, 0.15f),
					BackColorGradient = JNSBD.a(a_, color4, 0.2f)
				}, base.ClientRectangle, base.ClientRectangle);
				return;
			}
			using (Brush brush2 = new SolidBrush(color4))
			{
				A_1.FillRectangle(brush2, base.ClientRectangle);
				return;
			}
			IL_241:
			if (A_3)
			{
				JNSAX jnsax = new JNSAX(global::a.a("ᒻᓎᓋᓊᓛ"), this.VisualStyle, office2007ColorScheme, color);
				switch (this.VisualStyle)
				{
				case PanelVisualStyle.Standard:
					jnsax.a(A_1, base.ClientRectangle, base.ClientRectangle, true, DockStyle.Top, Janus.Windows.UI.VisualStyle.Standard);
					goto IL_2E5;
				case PanelVisualStyle.Office2003:
					jnsax.a(A_1, base.ClientRectangle, base.ClientRectangle, true, DockStyle.Top, Janus.Windows.UI.VisualStyle.Office2003);
					goto IL_2E5;
				case PanelVisualStyle.Office2007:
					jnsax.a(A_1, base.ClientRectangle, base.ClientRectangle, true, DockStyle.Top, Janus.Windows.UI.VisualStyle.Office2007);
					goto IL_2E5;
				}
				jnsax.a(A_1, base.ClientRectangle, base.ClientRectangle, true, DockStyle.Top, Janus.Windows.UI.VisualStyle.VS2005);
				IL_2E5:
				jnsax.a();
				return;
			}
			Color color5 = JNSBD.a(ColorName.Control, this.f());
			if (this.d())
			{
				JNSBD.a(A_1, new UIFormatStyle
				{
					BackColor = color5,
					BackColorGradient = JNSBD.a(color5, JNSBD.a(ColorName.Window, this.f()), 0.2f),
					BackgroundGradientMode = BackgroundGradientMode.Horizontal
				}, base.ClientRectangle, base.ClientRectangle);
				return;
			}
			using (Brush brush3 = new SolidBrush(color5))
			{
				A_1.FillRectangle(brush3, base.ClientRectangle);
				return;
			}
			IL_377:
			if (this.d())
			{
				Color color6;
				if (A_3)
				{
					color6 = this.a.m;
				}
				else
				{
					Color a_2 = JNSBD.a(ColorName.Control, this.f());
					Color a_3 = JNSBD.a(ColorName.Window, this.f());
					color6 = JNSBD.a(a_2, a_3, 0.21f);
				}
				Brush brush4 = new SolidBrush(color6);
				A_1.FillRectangle(brush4, base.ClientRectangle);
				brush4.Dispose();
				return;
			}
			Color color7 = JNSBD.a(ColorName.Control, this.f());
			using (Brush brush5 = new SolidBrush(color7))
			{
				A_1.FillRectangle(brush5, base.ClientRectangle);
				return;
			}
			IL_412:
			if (this.VisualStyle == PanelVisualStyle.Office2007)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Inflate(1, 1);
				this.e().a(A_1, clientRectangle, TabStripAlignment.Top);
				return;
			}
			if (this.d())
			{
				UIFormatStyle uiformatStyle = new UIFormatStyle();
				Color color8;
				if (A_3)
				{
					color8 = JNSAX.a(this.VisualStyle == PanelVisualStyle.Office2003);
				}
				else
				{
					color8 = JNSBD.a(ColorName.Control, this.f());
				}
				uiformatStyle.BackColor = color8;
				uiformatStyle.BackColorGradient = JNSBD.a(color8, JNSBD.a(ColorName.Window, this.f()), 0.35f);
				uiformatStyle.BackgroundGradientMode = BackgroundGradientMode.Vertical;
				JNSBD.a(A_1, uiformatStyle, base.ClientRectangle, base.ClientRectangle);
				return;
			}
			if (A_3)
			{
				JNSAX.a(A_1, base.ClientRectangle, VisualStyleElement.Tab.Body.Normal);
				return;
			}
			Color color9 = JNSBD.a(ColorName.Control, this.f());
			using (Brush brush6 = new SolidBrush(color9))
			{
				A_1.FillRectangle(brush6, base.ClientRectangle);
			}
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x000A6D14 File Offset: 0x000A4F14
		private void a(Graphics A_1, UIFormatStyle A_2, JNSBW A_3)
		{
			if (!this.a.IsEmpty)
			{
				Size size = this.k();
				new Rectangle(this.a.Location, size);
				Image a_ = null;
				int a_2 = -1;
				if (this.a != null)
				{
					a_ = this.a;
				}
				else if (this.ImageList != null)
				{
					if (this.b.Length > 0 && this.a.Images.ContainsKey(this.b))
					{
						a_ = this.ImageList.Images[this.b];
						a_2 = this.ImageList.Images.IndexOfKey(this.b);
					}
					else if (this.a >= 0 && this.a < this.a.Images.Count)
					{
						a_ = this.ImageList.Images[this.a];
						a_2 = this.ImageIndex;
					}
				}
				this.a.X = this.a.X + (this.a.Width - size.Width) / 2;
				this.a.Y = this.a.Y + (this.a.Height - size.Height) / 2;
				this.a.Size = size;
				JNSBD.a(A_1, this.Icon, a_, a_2, this.ImageList, this.a, base.Enabled, false, false, this.i(), Janus.Windows.UI.VisualStyle.Standard, this.UseThemes, null);
			}
			Brush brush;
			if (this.a != null && !this.d())
			{
				brush = this.a.a(base.Enabled);
			}
			else
			{
				brush = JNSBD.a(A_2.ForeColor, A_2.Alpha, A_2.ForeColorAlphaMode);
			}
			if (brush != null)
			{
				A_3.a(A_1, this.Text, this.b, A_2.a(this.Font), brush);
				brush.Dispose();
			}
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x000A6EF4 File Offset: 0x000A50F4
		private JNSBW m()
		{
			JNSBW jnsbw = new JNSBW(!this.UseCompatibleTextRendering);
			jnsbw.a(false);
			jnsbw.a(this.RightToLeft);
			jnsbw.a(StringTrimming.Character);
			jnsbw.c(true);
			if (this.a == TextAlignment.Center)
			{
				jnsbw.a(StringAlignment.Center);
			}
			else if (this.a == TextAlignment.Far)
			{
				jnsbw.a(StringAlignment.Far);
			}
			else
			{
				jnsbw.a(StringAlignment.Near);
			}
			jnsbw.b(StringAlignment.Near);
			return jnsbw;
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x000A6F64 File Offset: 0x000A5164
		private UIFormatStyle n()
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			uiformatStyle.BackgroundImage = this.BackgroundImage;
			uiformatStyle.BackColor = this.i();
			if (this.VisualStyle == PanelVisualStyle.Office2007)
			{
				if (base.Enabled)
				{
					uiformatStyle.ForeColor = this.e().o;
				}
				else
				{
					uiformatStyle.ForeColor = this.e().p;
				}
			}
			else if (base.Enabled)
			{
				uiformatStyle.ForeColor = this.j();
			}
			else
			{
				uiformatStyle.ForeColor = JNSBD.a(ColorName.GrayText, this.f());
			}
			return uiformatStyle;
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x000A6FF0 File Offset: 0x000A51F0
		private void a(Graphics A_1, UIFormatStyle A_2, TextAlignment A_3)
		{
			if (this.a == FrameStyle.None)
			{
				return;
			}
			Color backColor = A_2.BackColor;
			Rectangle rectangle = new Rectangle(base.ClientRectangle.X, base.ClientRectangle.Y + 6, base.ClientRectangle.Width, base.ClientRectangle.Height - 6);
			if (this.a != null || this.d())
			{
				Pen pen;
				if (this.b.IsEmpty)
				{
					if (this.a != null)
					{
						if (this.VisualStyle == PanelVisualStyle.Office2007)
						{
							pen = new Pen(this.a.b);
						}
						else
						{
							pen = new Pen(this.a.a(base.Enabled, this.d()));
						}
					}
					else
					{
						pen = new Pen(JNSBD.a(ColorName.ControlDark, this.f()));
					}
				}
				else
				{
					pen = new Pen(this.b);
				}
				if (this.a != FrameStyle.Top)
				{
					A_1.DrawLine(pen, rectangle.X, rectangle.Y + 2, rectangle.X + 2, rectangle.Y);
					A_1.DrawLine(pen, rectangle.X, rectangle.Y + 3, rectangle.X + 3, rectangle.Y);
					A_1.DrawLine(pen, rectangle.X + 2, rectangle.Y, this.c.X, rectangle.Y);
					A_1.DrawLine(pen, this.c.Right, rectangle.Y, rectangle.Right - 4, rectangle.Y);
					A_1.DrawLine(pen, rectangle.Right - 4, rectangle.Y, rectangle.Right - 1, rectangle.Y + 3);
					A_1.DrawLine(pen, rectangle.Right - 3, rectangle.Y, rectangle.Right - 1, rectangle.Y + 2);
					A_1.DrawLine(pen, rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 4);
					A_1.DrawLine(pen, rectangle.Right - 1, rectangle.Bottom - 4, rectangle.Right - 4, rectangle.Bottom - 1);
					A_1.DrawLine(pen, rectangle.Right - 1, rectangle.Bottom - 3, rectangle.Right - 3, rectangle.Bottom - 1);
					A_1.DrawLine(pen, rectangle.Right - 4, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
					A_1.DrawLine(pen, rectangle.X + 3, rectangle.Bottom - 1, rectangle.X, rectangle.Bottom - 4);
					A_1.DrawLine(pen, rectangle.X + 2, rectangle.Bottom - 1, rectangle.X, rectangle.Bottom - 3);
					A_1.DrawLine(pen, rectangle.X, rectangle.Y + 2, rectangle.X, rectangle.Bottom - 4);
					return;
				}
				if (A_3 != TextAlignment.Near)
				{
					A_1.DrawLine(pen, rectangle.X, rectangle.Y, this.c.X, rectangle.Y);
				}
				if (A_3 != TextAlignment.Far)
				{
					A_1.DrawLine(pen, this.c.Right, rectangle.Y, rectangle.Right - 1, rectangle.Y);
					return;
				}
			}
			else
			{
				Control control = JNSBD.b(this);
				if (this.b.IsEmpty)
				{
					while (backColor == Color.Transparent || backColor.IsEmpty)
					{
						if (control == null)
						{
							break;
						}
						backColor = control.BackColor;
						control = JNSBD.b(control);
					}
				}
				else
				{
					backColor = this.b;
				}
				Pen pen2 = new Pen(ControlPaint.Dark(backColor, 0f));
				Pen pen3 = new Pen(ControlPaint.LightLight(backColor));
				if (this.a == FrameStyle.Top)
				{
					if (A_3 != TextAlignment.Near)
					{
						A_1.DrawLine(pen2, rectangle.X, rectangle.Y, this.c.X, rectangle.Y);
						A_1.DrawLine(pen3, rectangle.X, rectangle.Y + 1, this.c.X, rectangle.Y + 1);
					}
					if (A_3 != TextAlignment.Far)
					{
						A_1.DrawLine(pen2, this.c.Right, rectangle.Y, rectangle.Right - 1, rectangle.Y);
						A_1.DrawLine(pen3, this.c.Right, rectangle.Y + 1, rectangle.Right - 1, rectangle.Y + 1);
						return;
					}
				}
				else
				{
					A_1.DrawLine(pen3, rectangle.X + 1, rectangle.Y + 1, this.c.X, rectangle.Y + 1);
					A_1.DrawLine(pen3, this.c.Right, rectangle.Y + 1, rectangle.Right - 1, rectangle.Y + 1);
					A_1.DrawLine(pen3, rectangle.X + 1, rectangle.Y + 1, rectangle.X + 1, rectangle.Bottom - 1);
					A_1.DrawLine(pen3, rectangle.X, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Bottom - 1);
					A_1.DrawLine(pen3, rectangle.Right - 1, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Y);
					rectangle.Height--;
					rectangle.Width--;
					A_1.DrawLine(pen2, rectangle.X, rectangle.Y, this.c.X, rectangle.Y);
					A_1.DrawLine(pen2, this.c.Right, rectangle.Y, rectangle.Right - 1, rectangle.Y);
					A_1.DrawLine(pen2, rectangle.X, rectangle.Y, rectangle.X, rectangle.Bottom - 1);
					A_1.DrawLine(pen2, rectangle.X, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Bottom - 1);
					A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Y);
				}
			}
		}

		// Token: 0x04000A91 RID: 2705
		private Container a;

		// Token: 0x04000A92 RID: 2706
		private JNSAX a;

		// Token: 0x04000A93 RID: 2707
		private bool a = true;

		// Token: 0x04000A94 RID: 2708
		private Rectangle a = Rectangle.Empty;

		// Token: 0x04000A95 RID: 2709
		private Rectangle b = Rectangle.Empty;

		// Token: 0x04000A96 RID: 2710
		private Rectangle c = Rectangle.Empty;

		// Token: 0x04000A97 RID: 2711
		private Janus.Windows.UI.Office2007ColorScheme a;

		// Token: 0x04000A98 RID: 2712
		private UIBarsLicenseProvider.a a;

		// Token: 0x04000A99 RID: 2713
		private static readonly object a = new object();

		// Token: 0x04000A9A RID: 2714
		private static bool b;

		// Token: 0x04000A9B RID: 2715
		private bool c;

		// Token: 0x04000A9C RID: 2716
		private bool d = true;

		// Token: 0x04000A9D RID: 2717
		private bool? a;

		// Token: 0x04000A9E RID: 2718
		private PanelVisualStyle a = PanelVisualStyle.Standard;

		// Token: 0x04000A9F RID: 2719
		private VisualStyleManager a;

		// Token: 0x04000AA0 RID: 2720
		private Color a;

		// Token: 0x04000AA1 RID: 2721
		private JNSBQ a;

		// Token: 0x04000AA2 RID: 2722
		private string a;

		// Token: 0x04000AA3 RID: 2723
		private JanusColorScheme a;

		// Token: 0x04000AA4 RID: 2724
		private BackgroundStyle a;

		// Token: 0x04000AA5 RID: 2725
		private FrameStyle a = FrameStyle.Frame;

		// Token: 0x04000AA6 RID: 2726
		private Icon a;

		// Token: 0x04000AA7 RID: 2727
		private Image a;

		// Token: 0x04000AA8 RID: 2728
		private int a = -1;

		// Token: 0x04000AA9 RID: 2729
		private string b = global::a.a("");

		// Token: 0x04000AAA RID: 2730
		private ImageList a;

		// Token: 0x04000AAB RID: 2731
		private Size a = new Size(16, 16);

		// Token: 0x04000AAC RID: 2732
		private ImageHorizontalAlignment a = ImageHorizontalAlignment.BeforeText;

		// Token: 0x04000AAD RID: 2733
		private TextAlignment a = TextAlignment.Near;

		// Token: 0x04000AAE RID: 2734
		private UIFormatStyle a;

		// Token: 0x04000AAF RID: 2735
		private Color b;

		// Token: 0x04000AB0 RID: 2736
		private UIFormatStyle b;

		// Token: 0x04000AB1 RID: 2737
		private int b = 4;
	}
}
