using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.UI;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000115 RID: 277
	[DefaultEvent("ValueChanged")]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[ToolboxItem(true)]
	[DefaultProperty("Value")]
	[DefaultBindingProperty("Value")]
	public class UIProgressBar : Control, IFormatStyleOwner, ISupportVisualStyles
	{
		// Token: 0x06001B62 RID: 7010 RVA: 0x000AFC70 File Offset: 0x000ADE70
		public UIProgressBar()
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
			this.b = new UIFormatStyle(this);
			this.a = new UIFormatStyle(this);
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x000AFD2E File Offset: 0x000ADF2E
		private void a(object A_1, EventArgs A_2)
		{
			base.Invalidate();
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x000AFD38 File Offset: 0x000ADF38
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

		// Token: 0x06001B65 RID: 7013 RVA: 0x000AFD99 File Offset: 0x000ADF99
		internal UIBarsLicenseProvider.b a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x000AFDB0 File Offset: 0x000ADFB0
		private void b()
		{
			if (UIProgressBar.a)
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
						LicenseManager.LockContext(UIProgressBar.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIProgressBar), this);
						if (this.a != null)
						{
							UIProgressBar.a = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UIProgressBar.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIProgressBar), this);
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x000AFE78 File Offset: 0x000AE078
		private void c()
		{
			this.a = new Container();
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x000AFE85 File Offset: 0x000AE085
		void IFormatStyleOwner.PropertyChange()
		{
			base.Invalidate();
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001B69 RID: 7017 RVA: 0x000AFE8D File Offset: 0x000AE08D
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001B6A RID: 7018 RVA: 0x000AFE90 File Offset: 0x000AE090
		// (set) Token: 0x06001B6B RID: 7019 RVA: 0x000AFE98 File Offset: 0x000AE098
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

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06001B6C RID: 7020 RVA: 0x000AFEA1 File Offset: 0x000AE0A1
		// (set) Token: 0x06001B6D RID: 7021 RVA: 0x000AFEA9 File Offset: 0x000AE0A9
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

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06001B6E RID: 7022 RVA: 0x000AFEB2 File Offset: 0x000AE0B2
		// (set) Token: 0x06001B6F RID: 7023 RVA: 0x000AFEBA File Offset: 0x000AE0BA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public new string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06001B70 RID: 7024 RVA: 0x000AFEC3 File Offset: 0x000AE0C3
		// (set) Token: 0x06001B71 RID: 7025 RVA: 0x000AFECB File Offset: 0x000AE0CB
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06001B72 RID: 7026 RVA: 0x000AFED4 File Offset: 0x000AE0D4
		// (set) Token: 0x06001B73 RID: 7027 RVA: 0x000AFEDC File Offset: 0x000AE0DC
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

		// Token: 0x06001B74 RID: 7028 RVA: 0x000AFEE5 File Offset: 0x000AE0E5
		internal Color d()
		{
			if (this.ForeColor == SystemColors.ControlText && this.f() != null)
			{
				return this.f().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06001B75 RID: 7029 RVA: 0x000AFF13 File Offset: 0x000AE113
		// (set) Token: 0x06001B76 RID: 7030 RVA: 0x000AFF1B File Offset: 0x000AE11B
		[Description("The border style of the control.")]
		[DefaultValue(Janus.Windows.UI.BorderStyle.SunkenLight3D)]
		public Janus.Windows.UI.BorderStyle BorderStyle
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06001B77 RID: 7031 RVA: 0x000AFF33 File Offset: 0x000AE133
		// (set) Token: 0x06001B78 RID: 7032 RVA: 0x000AFF3C File Offset: 0x000AE13C
		[Description("Represents the current position for the progress bar, in the range specified by the Minimum and Maximum properties.")]
		[Bindable(BindableSupport.Yes)]
		[DefaultValue(0)]
		public int Value
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value > this.b || value < this.c)
					{
						throw new Exception(global::a.a("ᒐ") + value.ToString() + global::a.a("ᒐᒉᓒᓜᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒿᓊᓕᓞᓎᒐᒗᒉᒐᒿᓊᓕᓞᓎᒐᒉᓜᓑᓘᓞᓕᓍᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒐᒶᓒᓗᓒᓖᓞᓖᒐᒉᓊᓗᓍᒉᒐᒶᓊᓡᓒᓖᓞᓖᒐᒗ"));
					}
					this.a = value;
					this.OnValueChanged(EventArgs.Empty);
					base.Invalidate();
					base.Update();
				}
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001B79 RID: 7033 RVA: 0x000AFFA8 File Offset: 0x000AE1A8
		// (set) Token: 0x06001B7A RID: 7034 RVA: 0x000AFFB0 File Offset: 0x000AE1B0
		[DefaultValue(100)]
		[Description("Represents the maximum value of the range of the control.")]
		public int Maximum
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (value < this.c)
					{
						this.c = value;
					}
					this.b = value;
					if (this.Value > this.b)
					{
						this.Value = this.b;
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001B7B RID: 7035 RVA: 0x000AFFFD File Offset: 0x000AE1FD
		// (set) Token: 0x06001B7C RID: 7036 RVA: 0x000B0008 File Offset: 0x000AE208
		[DefaultValue(0)]
		[Description("Represents the minimum value of the range of the control.")]
		public int Minimum
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					if (value > this.b)
					{
						this.b = value;
					}
					this.c = value;
					if (this.Value < this.c)
					{
						this.Value = this.c;
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001B7D RID: 7037 RVA: 0x000B0055 File Offset: 0x000AE255
		// (set) Token: 0x06001B7E RID: 7038 RVA: 0x000B0071 File Offset: 0x000AE271
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public bool UseThemes
		{
			get
			{
				if (this.f() != null)
				{
					return this.f().UseThemes;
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

		// Token: 0x06001B7F RID: 7039 RVA: 0x000B0089 File Offset: 0x000AE289
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.b;
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x000B0094 File Offset: 0x000AE294
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06001B81 RID: 7041 RVA: 0x000B009D File Offset: 0x000AE29D
		// (set) Token: 0x06001B82 RID: 7042 RVA: 0x000B00BF File Offset: 0x000AE2BF
		[Description("The color of the border of the control when it´s border is Flat.")]
		public Color FlatBorderColor
		{
			get
			{
				if (this.a.IsEmpty)
				{
					return JNSBD.a(ColorName.ControlDark, this.f());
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

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06001B83 RID: 7043 RVA: 0x000B00DC File Offset: 0x000AE2DC
		[Description("The format style properties used to draw the progress bar of the control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle ProgressFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001B84 RID: 7044 RVA: 0x000B00E4 File Offset: 0x000AE2E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The format style properties used to draw the background of the control.")]
		public UIFormatStyle BackgroundFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001B85 RID: 7045 RVA: 0x000B00EC File Offset: 0x000AE2EC
		// (set) Token: 0x06001B86 RID: 7046 RVA: 0x000B00F4 File Offset: 0x000AE2F4
		[DefaultValue(false)]
		[Description("Specifies whether a text, representing the percentage of the value, will be draw in the control.")]
		public bool ShowPercentage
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001B87 RID: 7047 RVA: 0x000B010C File Offset: 0x000AE30C
		// (set) Token: 0x06001B88 RID: 7048 RVA: 0x000B0114 File Offset: 0x000AE314
		[Description("Determines how the the text is aligned")]
		[DefaultValue(StringAlignment.Center)]
		public StringAlignment StringAlignment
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x000B012C File Offset: 0x000AE32C
		internal bool e()
		{
			return this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2003 || this.VisualStyle == Janus.Windows.UI.VisualStyle.VS2005 || this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007;
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001B8A RID: 7050 RVA: 0x000B014C File Offset: 0x000AE34C
		// (set) Token: 0x06001B8B RID: 7051 RVA: 0x000B0198 File Offset: 0x000AE398
		[Description("Specifies after which appearance style the control will be formatted")]
		public Janus.Windows.UI.VisualStyle VisualStyle
		{
			get
			{
				if (this.f() == null)
				{
					return this.a;
				}
				if (this.f().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return Janus.Windows.UI.VisualStyle.Standard;
				}
				if (this.f().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return Janus.Windows.UI.VisualStyle.VS2005;
				}
				if (this.f().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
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
					value = Janus.Windows.UI.VisualStyle.OfficeXP;
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x000B01D3 File Offset: 0x000AE3D3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != Janus.Windows.UI.VisualStyle.Standard;
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x000B01E1 File Offset: 0x000AE3E1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = Janus.Windows.UI.VisualStyle.Standard;
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001B8E RID: 7054 RVA: 0x000B01EA File Offset: 0x000AE3EA
		// (set) Token: 0x06001B8F RID: 7055 RVA: 0x000B020B File Offset: 0x000AE40B
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[DefaultValue(Janus.Windows.UI.Office2007ColorScheme.Default)]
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x000B0240 File Offset: 0x000AE440
		// (set) Token: 0x06001B91 RID: 7057 RVA: 0x000B025C File Offset: 0x000AE45C
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.f() != null)
				{
					return this.f().Office2007CustomColor;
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

		// Token: 0x06001B92 RID: 7058 RVA: 0x000B0279 File Offset: 0x000AE479
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06001B93 RID: 7059 RVA: 0x000B0289 File Offset: 0x000AE489
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06001B94 RID: 7060 RVA: 0x000B0296 File Offset: 0x000AE496
		// (set) Token: 0x06001B95 RID: 7061 RVA: 0x000B02A0 File Offset: 0x000AE4A0
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
		[Category("Appearance")]
		[DefaultValue(null)]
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

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06001B96 RID: 7062 RVA: 0x000B0301 File Offset: 0x000AE501
		// (set) Token: 0x06001B97 RID: 7063 RVA: 0x000B0309 File Offset: 0x000AE509
		[Category("Appearance")]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[DefaultValue(null)]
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

		// Token: 0x06001B98 RID: 7064 RVA: 0x000B0326 File Offset: 0x000AE526
		internal JanusColorScheme f()
		{
			return this.a;
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x000B032E File Offset: 0x000AE52E
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x000B0337 File Offset: 0x000AE537
		private void g()
		{
			this.a(this.h());
			base.Invalidate();
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x000B034B File Offset: 0x000AE54B
		internal JanusColorScheme h()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x000B036D File Offset: 0x000AE56D
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.h())
			{
				this.g();
			}
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x000B038B File Offset: 0x000AE58B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = Color.Empty;
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x000B0398 File Offset: 0x000AE598
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x000B03A8 File Offset: 0x000AE5A8
		private UIFormatStyle i()
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			Color color = JNSBD.a(ColorName.Control, this.f());
			if (this.e())
			{
				Color a_ = JNSBD.a(ColorName.Window, this.f());
				uiformatStyle.BackColor = JNSBD.a(color, a_, 0.25f);
				uiformatStyle.BackColorGradient = color;
				uiformatStyle.BackgroundGradientMode = BackgroundGradientMode.Horizontal;
			}
			else
			{
				uiformatStyle.BackColor = color;
			}
			return uiformatStyle.a(this.BackgroundFormatStyle);
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x000B0414 File Offset: 0x000AE614
		private UIFormatStyle j()
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			if (this.VisualStyle == Janus.Windows.UI.VisualStyle.OfficeXP || this.e())
			{
				Color a_ = JNSBD.a(ColorName.Control, this.f());
				Color a_2 = JNSBD.a(ColorName.Highlight, this.f());
				Color a_3 = JNSBD.a(ColorName.Window, this.f());
				Color a_4 = JNSBD.a(a_, a_2, 0.1f);
				Color backColor = JNSBD.a(a_4, a_3, 0.33f);
				float num = (float)(backColor.R + backColor.G + backColor.B) / 3f / 255f;
				if (num >= 0.85f)
				{
					float num2 = num - 0.45f;
					backColor = JNSBD.a(JNSBD.a(a_4, Color.Black, 1f - num2), a_3, 0.33f);
				}
				uiformatStyle.BackColor = backColor;
				uiformatStyle.ForeColor = this.d();
			}
			else
			{
				uiformatStyle.BackColor = JNSBD.a(ColorName.Highlight, this.f());
				uiformatStyle.ForeColor = JNSBD.a(ColorName.HighlightText, this.f());
			}
			return uiformatStyle.a(this.ProgressFormatStyle);
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x000B0524 File Offset: 0x000AE724
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007 || (this.UseThemes && JNSG.a(this.e())))
			{
				this.a = new JNSAX(global::a.a("ᒹᓛᓘᓐᓎᓜᓜᒫᓊᓛ"), this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			int num = this.Value;
			UIFormatStyle uiformatStyle = this.j();
			Rectangle a_ = base.ClientRectangle;
			Bitmap bitmap = new Bitmap(base.Width, base.Height);
			Graphics graphics = Graphics.FromImage(bitmap);
			if (this.a != null)
			{
				if (this.e())
				{
					if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007)
					{
						this.a.a(graphics, base.ClientRectangle, false, false, true, true);
					}
					else
					{
						this.a.a(graphics, base.ClientRectangle, false, false, true, true, true);
					}
					Rectangle clientRectangle = base.ClientRectangle;
					clientRectangle.Inflate(-3, -3);
					if (this.b - this.c > 0)
					{
						clientRectangle.Width = clientRectangle.Width * (num - this.c) / (this.b - this.c);
					}
					else
					{
						clientRectangle.Width = 0;
					}
					if (clientRectangle.Width > 0)
					{
						if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007)
						{
							this.a.a(graphics, clientRectangle, true, false, true, true);
						}
						else
						{
							this.a.a(graphics, clientRectangle, true, false, true, true, true);
						}
					}
				}
				else
				{
					if (this.b - this.c > 0)
					{
						num = (int)(((float)num - (float)this.c) / (float)(this.b - this.c) * 100f);
					}
					else
					{
						num = 0;
					}
					this.a.a(graphics, base.ClientRectangle, num);
					uiformatStyle.ForeColor = this.d();
					num = this.Value;
				}
				a_.Inflate(-3, -3);
			}
			else
			{
				UIFormatStyle uiformatStyle2 = this.i();
				JNSBD.a(graphics, uiformatStyle2, e.ClipRectangle, base.ClientRectangle);
				Rectangle rectangle = base.ClientRectangle;
				if (this.BorderStyle != Janus.Windows.UI.BorderStyle.None)
				{
					if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Standard && this.BorderStyle != Janus.Windows.UI.BorderStyle.Flat)
					{
						rectangle = JNSBD.a(graphics, uiformatStyle2.BackColor, rectangle, this.BorderStyle);
					}
					else
					{
						Pen pen = new Pen(this.FlatBorderColor);
						rectangle = JNSBD.a(graphics, pen, rectangle);
						pen.Dispose();
					}
				}
				uiformatStyle2.b();
				rectangle.Inflate(-3, -3);
				a_ = rectangle;
				if (this.b - this.c > 0)
				{
					rectangle.Width = (int)((float)rectangle.Width * ((float)num - (float)this.c) / (float)(this.b - this.c));
				}
				else
				{
					rectangle.Width = 0;
				}
				uiformatStyle.a(rectangle);
				if (rectangle.Width > 0)
				{
					JNSBD.a(graphics, uiformatStyle, e.ClipRectangle, rectangle);
					if (this.VisualStyle != Janus.Windows.UI.VisualStyle.Standard)
					{
						using (Pen pen2 = new Pen(JNSBD.a(ColorName.Highlight, this.f())))
						{
							JNSBD.a(graphics, pen2, rectangle);
						}
					}
				}
			}
			if (this.RightToLeft == RightToLeft.Yes)
			{
				bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
			}
			e.Graphics.DrawImage(bitmap, base.ClientRectangle);
			graphics.Dispose();
			graphics = null;
			bitmap.Dispose();
			bitmap = null;
			if (this.c)
			{
				int num2 = 0;
				if (this.b - this.c > 0)
				{
					num2 = (int)(((float)num - (float)this.c) / (float)(this.b - this.c) * 100f);
				}
				string a_2 = num2.ToString() + global::a.a("ᒎ");
				JNSBW jnsbw = new JNSBW(true);
				jnsbw.b(StringAlignment.Center);
				jnsbw.a(false);
				jnsbw.a(this.a);
				jnsbw.a(this.RightToLeft);
				jnsbw.a(e.Graphics, a_2, a_, uiformatStyle.a(this.Font), uiformatStyle.a());
				jnsbw.c();
			}
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			uiformatStyle.b();
			base.OnPaint(e);
		}

		// Token: 0x14000079 RID: 121
		// (add) Token: 0x06001BA2 RID: 7074 RVA: 0x000B0940 File Offset: 0x000AEB40
		// (remove) Token: 0x06001BA3 RID: 7075 RVA: 0x000B0953 File Offset: 0x000AEB53
		[Description("Event fired when the Value property has changed.")]
		public event EventHandler ValueChanged
		{
			add
			{
				base.Events.AddHandler(UIProgressBar.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIProgressBar.b, value);
			}
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x000B0968 File Offset: 0x000AEB68
		protected virtual void OnValueChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIProgressBar.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x04000B62 RID: 2914
		private Container a;

		// Token: 0x04000B63 RID: 2915
		private UIBarsLicenseProvider.a a;

		// Token: 0x04000B64 RID: 2916
		private static readonly object a = new object();

		// Token: 0x04000B65 RID: 2917
		private static bool a;

		// Token: 0x04000B66 RID: 2918
		private Janus.Windows.UI.BorderStyle a = Janus.Windows.UI.BorderStyle.SunkenLight3D;

		// Token: 0x04000B67 RID: 2919
		private int a;

		// Token: 0x04000B68 RID: 2920
		private int b = 100;

		// Token: 0x04000B69 RID: 2921
		private int c;

		// Token: 0x04000B6A RID: 2922
		private bool b = true;

		// Token: 0x04000B6B RID: 2923
		private Color a = Color.Empty;

		// Token: 0x04000B6C RID: 2924
		private UIFormatStyle a;

		// Token: 0x04000B6D RID: 2925
		private UIFormatStyle b;

		// Token: 0x04000B6E RID: 2926
		private bool c;

		// Token: 0x04000B6F RID: 2927
		private StringAlignment a = StringAlignment.Center;

		// Token: 0x04000B70 RID: 2928
		private Janus.Windows.UI.VisualStyle a = Janus.Windows.UI.VisualStyle.Standard;

		// Token: 0x04000B71 RID: 2929
		private Janus.Windows.UI.Office2007ColorScheme a;

		// Token: 0x04000B72 RID: 2930
		private Color b;

		// Token: 0x04000B73 RID: 2931
		private VisualStyleManager a;

		// Token: 0x04000B74 RID: 2932
		private string a;

		// Token: 0x04000B75 RID: 2933
		private JanusColorScheme a;

		// Token: 0x04000B76 RID: 2934
		private JNSAX a;

		// Token: 0x04000B77 RID: 2935
		private static readonly object b = new object();
	}
}
