using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200011B RID: 283
	[DefaultProperty("ChildControl")]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[ToolboxItem(true)]
	[Designer(typeof(ContainerDesigner))]
	public class UIPager : Control, IFormatStyleOwner, ISupportVisualStyles
	{
		// Token: 0x06001BC9 RID: 7113 RVA: 0x000B1614 File Offset: 0x000AF814
		public UIPager()
		{
			this.c();
			this.a();
			this.a = new JNSDH(this.VisualStyle, this.UseThemes, this.d(), this.Office2007ColorScheme, this.Office2007CustomColor);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			this.TabStop = false;
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x000B16CE File Offset: 0x000AF8CE
		private void a(object A_1, EventArgs A_2)
		{
			this.e();
			base.Invalidate();
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x000B16DC File Offset: 0x000AF8DC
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

		// Token: 0x06001BCC RID: 7116 RVA: 0x000B173D File Offset: 0x000AF93D
		private void a()
		{
			this.a = new Container();
			base.Size = new Size(200, 100);
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x000B175C File Offset: 0x000AF95C
		internal UIBarsLicenseProvider.b b()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x000B1774 File Offset: 0x000AF974
		private void c()
		{
			if (UIPager.c)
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
						LicenseManager.LockContext(UIPager.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIPager), this);
						if (this.a != null)
						{
							UIPager.c = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UIPager.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIPager), this);
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x000B183C File Offset: 0x000AFA3C
		void IFormatStyleOwner.PropertyChange()
		{
			base.Invalidate(true);
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001BD0 RID: 7120 RVA: 0x000B1845 File Offset: 0x000AFA45
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001BD1 RID: 7121 RVA: 0x000B1848 File Offset: 0x000AFA48
		// (set) Token: 0x06001BD2 RID: 7122 RVA: 0x000B1850 File Offset: 0x000AFA50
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

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001BD3 RID: 7123 RVA: 0x000B1859 File Offset: 0x000AFA59
		// (set) Token: 0x06001BD4 RID: 7124 RVA: 0x000B1861 File Offset: 0x000AFA61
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

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06001BD5 RID: 7125 RVA: 0x000B186A File Offset: 0x000AFA6A
		// (set) Token: 0x06001BD6 RID: 7126 RVA: 0x000B1872 File Offset: 0x000AFA72
		[Description("Specifies the minimum size that the control should have before displaying the scollbar.")]
		public Size MinSize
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
					this.m();
				}
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x000B188F File Offset: 0x000AFA8F
		// (set) Token: 0x06001BD8 RID: 7128 RVA: 0x000B1897 File Offset: 0x000AFA97
		[DefaultValue(10)]
		[Description("Indicates the size of the scroll buttons.")]
		public int ScrollButtonSize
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
					this.m();
				}
			}
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x000B18AF File Offset: 0x000AFAAF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMinSize()
		{
			return !(this.a == new Size(100, 100));
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x000B18C8 File Offset: 0x000AFAC8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMinSize()
		{
			this.MinSize = new Size(100, 100);
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06001BDB RID: 7131 RVA: 0x000B18D9 File Offset: 0x000AFAD9
		// (set) Token: 0x06001BDC RID: 7132 RVA: 0x000B18F5 File Offset: 0x000AFAF5
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public bool UseThemes
		{
			get
			{
				if (this.d() != null)
				{
					return this.d().UseThemes;
				}
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.e();
				}
			}
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x000B190D File Offset: 0x000AFB0D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.d;
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x000B1918 File Offset: 0x000AFB18
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001BDF RID: 7135 RVA: 0x000B1924 File Offset: 0x000AFB24
		// (set) Token: 0x06001BE0 RID: 7136 RVA: 0x000B1970 File Offset: 0x000AFB70
		[Description("Specifies the the appearance of the control.")]
		public PanelVisualStyle VisualStyle
		{
			get
			{
				if (this.d() == null)
				{
					return this.a;
				}
				if (this.d().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return PanelVisualStyle.Standard;
				}
				if (this.d().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return PanelVisualStyle.VS2005;
				}
				if (this.d().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return PanelVisualStyle.Office2007;
				}
				return PanelVisualStyle.Office2003;
			}
			set
			{
				if (value == PanelVisualStyle.UseDefault)
				{
					value = PanelVisualStyle.Standard;
				}
				if (!Enum.IsDefined(typeof(PanelVisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.e();
				}
			}
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x000B19AB File Offset: 0x000AFBAB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != PanelVisualStyle.Office2003;
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x000B19B9 File Offset: 0x000AFBB9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = PanelVisualStyle.Office2003;
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001BE3 RID: 7139 RVA: 0x000B19C2 File Offset: 0x000AFBC2
		// (set) Token: 0x06001BE4 RID: 7140 RVA: 0x000B19E3 File Offset: 0x000AFBE3
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[Localizable(false)]
		[DefaultValue(Office2007ColorScheme.Default)]
		public Office2007ColorScheme Office2007ColorScheme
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
				if (!Enum.IsDefined(typeof(Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.e();
					base.Invalidate();
				}
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001BE5 RID: 7141 RVA: 0x000B1A1E File Offset: 0x000AFC1E
		// (set) Token: 0x06001BE6 RID: 7142 RVA: 0x000B1A3A File Offset: 0x000AFC3A
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.d() != null)
				{
					return this.d().Office2007CustomColor;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.e();
					base.Invalidate();
				}
			}
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x000B1A5D File Offset: 0x000AFC5D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x000B1A6D File Offset: 0x000AFC6D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x000B1A7A File Offset: 0x000AFC7A
		// (set) Token: 0x06001BEA RID: 7146 RVA: 0x000B1A84 File Offset: 0x000AFC84
		[Category("Appearance")]
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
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
					this.e();
				}
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x000B1AE5 File Offset: 0x000AFCE5
		// (set) Token: 0x06001BEC RID: 7148 RVA: 0x000B1AED File Offset: 0x000AFCED
		[DefaultValue(null)]
		[Category("Appearance")]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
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
					this.e();
				}
			}
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x000B1B0A File Offset: 0x000AFD0A
		internal JanusColorScheme d()
		{
			return this.a;
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x000B1B12 File Offset: 0x000AFD12
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x000B1B1C File Offset: 0x000AFD1C
		private void e()
		{
			this.a(this.f());
			if (this.a != null)
			{
				this.a.a(this.VisualStyle, this.UseThemes, this.d(), this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			this.m();
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x000B1B6C File Offset: 0x000AFD6C
		internal JanusColorScheme f()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x000B1B8E File Offset: 0x000AFD8E
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.f())
			{
				this.e();
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001BF2 RID: 7154 RVA: 0x000B1BAC File Offset: 0x000AFDAC
		// (set) Token: 0x06001BF3 RID: 7155 RVA: 0x000B1BB4 File Offset: 0x000AFDB4
		[Description("Determines how the inner area is drawn.")]
		[DefaultValue(PanelInnerAreaStyle.Window)]
		[Localizable(false)]
		public PanelInnerAreaStyle InnerAreaStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == PanelInnerAreaStyle.UseDefault)
				{
					value = PanelInnerAreaStyle.Window;
				}
				if (!Enum.IsDefined(typeof(PanelInnerAreaStyle), value))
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

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x000B1BEF File Offset: 0x000AFDEF
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the inner area of the control.")]
		public UIFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIFormatStyle(this);
				}
				return this.a;
			}
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x000B1C0B File Offset: 0x000AFE0B
		internal int g()
		{
			return this.b;
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x000B1C14 File Offset: 0x000AFE14
		internal void a(int A_1)
		{
			if (A_1 > 0 || base.Height > this.MinSize.Height)
			{
				A_1 = 0;
			}
			else if (base.Height - A_1 > this.MinSize.Height)
			{
				A_1 = base.Height - this.MinSize.Height;
			}
			if (this.b != A_1)
			{
				this.b = A_1;
				this.m();
			}
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x000B1C85 File Offset: 0x000AFE85
		internal int h()
		{
			return this.c;
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x000B1C90 File Offset: 0x000AFE90
		internal void b(int A_1)
		{
			if (A_1 > 0 || base.Width > this.MinSize.Width)
			{
				A_1 = 0;
			}
			else if (base.Width - A_1 > this.MinSize.Width)
			{
				A_1 = base.Width - this.MinSize.Width;
			}
			if (this.c != A_1)
			{
				this.c = A_1;
				this.m();
			}
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x000B1D01 File Offset: 0x000AFF01
		private JNSCL i()
		{
			return this.a;
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x000B1D0C File Offset: 0x000AFF0C
		private void a(JNSCL A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.b(new EventHandler(this.d));
					this.a.Dispose();
					this.a = null;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a(new EventHandler(this.d));
					base.Controls.Add(this.a);
				}
			}
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x000B1D8A File Offset: 0x000AFF8A
		private JNSCL j()
		{
			return this.b;
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x000B1D94 File Offset: 0x000AFF94
		private void b(JNSCL A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.b(new EventHandler(this.e));
					this.b.Dispose();
					this.b = null;
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.a(new EventHandler(this.e));
					base.Controls.Add(this.b);
				}
			}
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x000B1E12 File Offset: 0x000B0012
		private JNSCL k()
		{
			return this.c;
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x000B1E1C File Offset: 0x000B001C
		private void c(JNSCL A_1)
		{
			if (this.c != A_1)
			{
				if (this.c != null)
				{
					this.c.b(new EventHandler(this.b));
					this.c.Dispose();
					this.c = null;
				}
				this.c = A_1;
				if (this.c != null)
				{
					this.c.a(new EventHandler(this.b));
					base.Controls.Add(this.c);
				}
			}
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x000B1E9A File Offset: 0x000B009A
		private JNSCL l()
		{
			return this.d;
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x000B1EA4 File Offset: 0x000B00A4
		private void d(JNSCL A_1)
		{
			if (this.d != A_1)
			{
				if (this.d != null)
				{
					this.d.b(new EventHandler(this.c));
					this.d.Dispose();
					this.d = null;
				}
				this.d = A_1;
				if (this.d != null)
				{
					this.d.a(new EventHandler(this.c));
					base.Controls.Add(this.d);
				}
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001C01 RID: 7169 RVA: 0x000B1F22 File Offset: 0x000B0122
		// (set) Token: 0x06001C02 RID: 7170 RVA: 0x000B1F2A File Offset: 0x000B012A
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001C03 RID: 7171 RVA: 0x000B1F33 File Offset: 0x000B0133
		// (set) Token: 0x06001C04 RID: 7172 RVA: 0x000B1F3B File Offset: 0x000B013B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new int TabIndex
		{
			get
			{
				return base.TabIndex;
			}
			set
			{
				base.TabIndex = value;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001C05 RID: 7173 RVA: 0x000B1F44 File Offset: 0x000B0144
		// (set) Token: 0x06001C06 RID: 7174 RVA: 0x000B1F4C File Offset: 0x000B014C
		[Browsable(false)]
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001C07 RID: 7175 RVA: 0x000B1F55 File Offset: 0x000B0155
		// (set) Token: 0x06001C08 RID: 7176 RVA: 0x000B1F60 File Offset: 0x000B0160
		[Description("Represents the control contained by the pager.")]
		[Editor(typeof(ControlEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		public Control ChildControl
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null && base.Controls.Contains(this.a))
					{
						this.a.DockChanged -= this.f;
						this.a.Resize -= this.g;
						this.a.LocationChanged -= this.g;
						base.Controls.Remove(this.a);
					}
					this.b = 0;
					this.c = 0;
					this.a = value;
					if (this.a != null)
					{
						this.a.Dock = DockStyle.None;
						this.a.DockChanged += this.f;
						this.a.Resize += this.g;
						this.a.LocationChanged += this.g;
						if (!base.Controls.Contains(this.a))
						{
							base.Controls.Add(this.a);
						}
					}
					this.m();
				}
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001C09 RID: 7177 RVA: 0x000B2082 File Offset: 0x000B0282
		// (set) Token: 0x06001C0A RID: 7178 RVA: 0x000B208A File Offset: 0x000B028A
		[Description("Specifies the how the UIPager should scroll its contents.")]
		[DefaultValue(ScrollMode.Vertical)]
		public ScrollMode ScrollMode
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
					if (this.a == ScrollMode.Horizontal)
					{
						this.a(0);
					}
					else if (this.ScrollMode == ScrollMode.Vertical)
					{
						this.b(0);
					}
					this.m();
				}
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001C0B RID: 7179 RVA: 0x000B20C3 File Offset: 0x000B02C3
		// (set) Token: 0x06001C0C RID: 7180 RVA: 0x000B20CB File Offset: 0x000B02CB
		[DefaultValue(5)]
		[Description("Specifies the value that will be added or subtracted to the Location of the child control after scrolling the UIPager")]
		public int ScrollStep
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentException();
				}
				if (this.d != value)
				{
					this.d = value;
					this.m();
				}
			}
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x000B20F0 File Offset: 0x000B02F0
		private void b(object A_1, EventArgs A_2)
		{
			if (this.e)
			{
				return;
			}
			this.e = true;
			int oldValue = -this.g() / this.d;
			this.a(this.g() - this.d);
			int newValue = -this.g() / this.d;
			this.e = false;
			if (this.c != null)
			{
				ScrollEventArgs scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallIncrement, oldValue, newValue);
				this.OnScroll(scrollEventArgs);
			}
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x000B2164 File Offset: 0x000B0364
		private void c(object A_1, EventArgs A_2)
		{
			if (this.e)
			{
				return;
			}
			this.e = true;
			int oldValue = -this.h() / this.d;
			this.b(this.h() - this.d);
			int newValue = -this.h() / this.d;
			this.e = false;
			if (this.d != null)
			{
				ScrollEventArgs scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallIncrement, oldValue, newValue);
				this.OnScroll(scrollEventArgs);
			}
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x000B21D8 File Offset: 0x000B03D8
		private void d(object A_1, EventArgs A_2)
		{
			if (this.e)
			{
				return;
			}
			this.e = true;
			int oldValue = -this.h() / this.d;
			this.b(this.h() + this.d);
			int newValue = -this.h() / this.d;
			this.e = false;
			if (this.a != null)
			{
				ScrollEventArgs scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallIncrement, oldValue, newValue);
				this.OnScroll(scrollEventArgs);
			}
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x000B224C File Offset: 0x000B044C
		private void e(object A_1, EventArgs A_2)
		{
			if (this.e)
			{
				return;
			}
			this.e = true;
			int oldValue = -this.g() / this.d;
			this.a(this.g() + this.d);
			int newValue = -this.g() / this.d;
			this.e = false;
			if (this.b != null)
			{
				ScrollEventArgs scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallIncrement, oldValue, newValue);
				this.OnScroll(scrollEventArgs);
			}
		}

		// Token: 0x1400007A RID: 122
		// (add) Token: 0x06001C11 RID: 7185 RVA: 0x000B22BD File Offset: 0x000B04BD
		// (remove) Token: 0x06001C12 RID: 7186 RVA: 0x000B22D0 File Offset: 0x000B04D0
		[Description("Event fired when the user scrolls the UIPager control.")]
		public event ScrollEventHandler Scroll
		{
			add
			{
				base.Events.AddHandler(UIPager.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPager.b, value);
			}
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x000B22E4 File Offset: 0x000B04E4
		protected virtual void OnScroll(ScrollEventArgs e)
		{
			ScrollEventHandler scrollEventHandler = base.Events[UIPager.b] as ScrollEventHandler;
			if (scrollEventHandler != null)
			{
				scrollEventHandler(this, e);
			}
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x000B2312 File Offset: 0x000B0512
		private void f(object A_1, EventArgs A_2)
		{
			if (this.ChildControl != null)
			{
				this.ChildControl.Dock = DockStyle.None;
			}
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x000B2328 File Offset: 0x000B0528
		private void g(object A_1, EventArgs A_2)
		{
			if (!this.a && this.a != null)
			{
				if (this.ScrollMode == ScrollMode.Vertical)
				{
					this.a(this.ChildControl.Top);
				}
				else if (this.ScrollMode == ScrollMode.Both)
				{
					this.a(this.ChildControl.Top);
					this.b(this.ChildControl.Left);
				}
				else
				{
					this.b(this.ChildControl.Left);
				}
				this.m();
			}
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x000B23A4 File Offset: 0x000B05A4
		private void m()
		{
			base.Invalidate(true);
			this.n();
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x000B23B4 File Offset: 0x000B05B4
		private void n()
		{
			if (this.a)
			{
				return;
			}
			this.a = true;
			if (this.ChildControl != null)
			{
				this.ChildControl.SuspendLayout();
				Point empty = Point.Empty;
				Size size = base.Size;
				if (this.a == ScrollMode.Vertical || this.a == ScrollMode.Both)
				{
					empty = new Point(this.c, this.b);
					if (this.MinSize.Height + this.b > base.Size.Height)
					{
						if (this.c == null)
						{
							this.c(new JNSCL());
							this.k().a(-this.d);
						}
						this.c.b = true;
						this.k().b(base.Height - this.MinSize.Height);
						this.c.Bounds = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Bottom - this.a, base.ClientRectangle.Width, this.a);
						this.c.a = this.VisualStyle;
						this.c.a = this.d();
						this.c.a = this.UseThemes;
						this.c.a = this.Office2007CustomColor;
						this.c.a = this.Office2007ColorScheme;
						this.c.a = this.a;
						this.c.BringToFront();
						this.c.d(-this.g());
					}
					else
					{
						if (this.MinSize.Height > base.Size.Height)
						{
							this.a(base.Size.Height - this.MinSize.Height);
						}
						else
						{
							this.a(0);
						}
						this.c(null);
					}
					if (this.b < 0)
					{
						if (this.j() == null)
						{
							this.b(new JNSCL());
							this.j().a(this.d);
						}
						this.b.b = true;
						this.j().c(this.MinSize.Height - base.Height);
						this.b.Bounds = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top, base.ClientRectangle.Width, this.a);
						this.b.a = this.VisualStyle;
						this.b.a = this.d();
						this.b.a = this.UseThemes;
						this.b.a = this.Office2007CustomColor;
						this.b.a = this.Office2007ColorScheme;
						this.b.a = this.a;
						this.b.BringToFront();
						this.b.d(this.g());
					}
					else
					{
						this.b(null);
					}
					size = new Size(size.Width, base.Size.Height - this.b);
				}
				else
				{
					this.c(null);
					this.b(null);
				}
				if (this.a == ScrollMode.Horizontal || this.a == ScrollMode.Both)
				{
					empty = new Point(this.c, this.b);
					if (this.MinSize.Width + this.c > base.Size.Width)
					{
						if (this.d == null)
						{
							this.d(new JNSCL());
							this.l().a(-this.d);
						}
						this.d.b = false;
						this.d.b(base.Width - this.MinSize.Width);
						this.d.Bounds = new Rectangle(base.ClientRectangle.Right - this.a, base.ClientRectangle.Top, this.a, base.ClientRectangle.Height);
						this.d.a = this.VisualStyle;
						this.d.a = this.d();
						this.d.a = this.UseThemes;
						this.d.a = this.Office2007CustomColor;
						this.d.a = this.Office2007ColorScheme;
						this.d.a = this.a;
						this.d.BringToFront();
						this.d.d(-this.h());
					}
					else
					{
						if (this.MinSize.Width > base.Size.Width)
						{
							this.b(base.Size.Width - this.MinSize.Width);
						}
						else
						{
							this.b(0);
						}
						this.d(null);
					}
					if (this.h() < 0)
					{
						if (this.a == null)
						{
							this.a(new JNSCL());
							this.a.a(this.d);
						}
						this.a.b = false;
						this.a.c(this.MinSize.Width - base.Width);
						this.a.Bounds = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top, this.a, base.ClientRectangle.Height);
						this.a.a = this.VisualStyle;
						this.a.a = this.d();
						this.a.a = this.UseThemes;
						this.a.a = this.Office2007CustomColor;
						this.a.a = this.Office2007ColorScheme;
						this.a.a = this.a;
						this.a.BringToFront();
						this.a.d(this.h());
					}
					else
					{
						this.a(null);
					}
					size = new Size(base.Size.Width - this.c, size.Height);
				}
				else
				{
					this.a(null);
					this.d(null);
				}
				this.ChildControl.Bounds = new Rectangle(empty, size);
				this.ChildControl.ResumeLayout(true);
			}
			this.a = false;
			this.b = false;
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x000B2A6C File Offset: 0x000B0C6C
		protected override void OnControlAdded(ControlEventArgs e)
		{
			base.OnControlAdded(e);
			if (e.Control.GetType() != typeof(JNSCL))
			{
				if (this.ChildControl == null)
				{
					this.ChildControl = e.Control;
					return;
				}
				if (e.Control != this.ChildControl)
				{
					throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓘᓗᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓌᓊᓗᒉᓋᓎᒉᓊᓜᓜᓒᓐᓗᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᒹᓊᓐᓎᓛ"));
				}
			}
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x000B2ACA File Offset: 0x000B0CCA
		protected override void OnControlRemoved(ControlEventArgs e)
		{
			base.OnControlRemoved(e);
			if (e.Control.GetType() != typeof(JNSCL) && this.ChildControl == e.Control)
			{
				this.ChildControl = null;
			}
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x000B2AFF File Offset: 0x000B0CFF
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.m();
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x000B2B0E File Offset: 0x000B0D0E
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.a.a();
			base.Invalidate();
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x000B2B28 File Offset: 0x000B0D28
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			if (e.Delta > 0)
			{
				if (this.j() != null)
				{
					this.e(this, EventArgs.Empty);
					return;
				}
			}
			else if (this.k() != null)
			{
				this.b(this, EventArgs.Empty);
			}
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x000B2B64 File Offset: 0x000B0D64
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			if (this.b)
			{
				this.n();
			}
			if (this.InnerAreaStyle == PanelInnerAreaStyle.UseFormatStyle)
			{
				UIFormatStyle uiformatStyle = new UIFormatStyle(this.FormatStyle);
				JNSBD.a(e.Graphics, uiformatStyle, base.ClientRectangle, base.ClientRectangle);
				uiformatStyle.b();
				return;
			}
			this.a(e.Graphics);
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x000B2BC8 File Offset: 0x000B0DC8
		private void a(Graphics A_1)
		{
			Brush brush = null;
			switch (this.a)
			{
			case PanelInnerAreaStyle.ContainerPanel:
				brush = new SolidBrush(this.a.a(PanelColors.InnerContainer));
				break;
			case PanelInnerAreaStyle.Window:
				brush = new SolidBrush(this.a.a(PanelColors.InnerWindow));
				break;
			case PanelInnerAreaStyle.AppWorkspace:
				brush = new SolidBrush(this.a.a(PanelColors.InnerWorkspace));
				break;
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, base.ClientRectangle);
				brush.Dispose();
			}
		}

		// Token: 0x04000B7E RID: 2942
		private Container a;

		// Token: 0x04000B7F RID: 2943
		private bool a;

		// Token: 0x04000B80 RID: 2944
		private bool b = true;

		// Token: 0x04000B81 RID: 2945
		private JNSDH a;

		// Token: 0x04000B82 RID: 2946
		private UIBarsLicenseProvider.a a;

		// Token: 0x04000B83 RID: 2947
		private static readonly object a = new object();

		// Token: 0x04000B84 RID: 2948
		private static bool c;

		// Token: 0x04000B85 RID: 2949
		private Size a = new Size(100, 100);

		// Token: 0x04000B86 RID: 2950
		private int a = 10;

		// Token: 0x04000B87 RID: 2951
		private bool d = true;

		// Token: 0x04000B88 RID: 2952
		private PanelVisualStyle a = PanelVisualStyle.Office2003;

		// Token: 0x04000B89 RID: 2953
		private Office2007ColorScheme a;

		// Token: 0x04000B8A RID: 2954
		private Color a;

		// Token: 0x04000B8B RID: 2955
		private VisualStyleManager a;

		// Token: 0x04000B8C RID: 2956
		private string a;

		// Token: 0x04000B8D RID: 2957
		private JanusColorScheme a;

		// Token: 0x04000B8E RID: 2958
		private PanelInnerAreaStyle a = PanelInnerAreaStyle.Window;

		// Token: 0x04000B8F RID: 2959
		private UIFormatStyle a;

		// Token: 0x04000B90 RID: 2960
		private int b;

		// Token: 0x04000B91 RID: 2961
		private int c;

		// Token: 0x04000B92 RID: 2962
		private JNSCL a;

		// Token: 0x04000B93 RID: 2963
		private JNSCL b;

		// Token: 0x04000B94 RID: 2964
		private JNSCL c;

		// Token: 0x04000B95 RID: 2965
		private JNSCL d;

		// Token: 0x04000B96 RID: 2966
		private Control a;

		// Token: 0x04000B97 RID: 2967
		private ScrollMode a;

		// Token: 0x04000B98 RID: 2968
		private int d = 5;

		// Token: 0x04000B99 RID: 2969
		private bool e;

		// Token: 0x04000B9A RID: 2970
		private static readonly object b = new object();
	}
}
