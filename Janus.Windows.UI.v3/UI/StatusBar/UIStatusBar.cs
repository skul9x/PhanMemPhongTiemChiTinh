using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.StatusBar
{
	// Token: 0x0200010A RID: 266
	[DefaultProperty("Panels")]
	[DefaultEvent("PanelClick")]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	public class UIStatusBar : Control, IFormatStyleOwner, IMessageFilter, ISupportVisualStyles
	{
		// Token: 0x06001AC1 RID: 6849 RVA: 0x000AC464 File Offset: 0x000AA664
		public UIStatusBar()
		{
			this.c();
			this.a();
			this.a = new UIStatusBarPanelCollection(this);
			this.Dock = DockStyle.Bottom;
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			VisualStyleManager.Office2007DefaultChanged += this.a;
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				Application.AddMessageFilter(this);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x000AC554 File Offset: 0x000AA754
		private void a(object A_1, EventArgs A_2)
		{
			base.Invalidate();
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x000AC55C File Offset: 0x000AA75C
		bool IMessageFilter.PreFilterMessage(ref Message msg)
		{
			if (msg.Msg == 6)
			{
				this.c = true;
			}
			else if (msg.Msg == 257)
			{
				int num = (int)msg.WParam;
				int num2 = num;
				if (num2 != 20 && num2 != 45)
				{
					switch (num2)
					{
					case 144:
					case 145:
						break;
					default:
						return false;
					}
				}
				this.c = true;
				base.Invalidate();
			}
			return false;
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x000AC5C4 File Offset: 0x000AA7C4
		void IFormatStyleOwner.PropertyChange()
		{
			this.e();
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x000AC5CC File Offset: 0x000AA7CC
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x000AC5CF File Offset: 0x000AA7CF
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x000AC5DC File Offset: 0x000AA7DC
		// (set) Token: 0x06001AC8 RID: 6856 RVA: 0x000AC5E4 File Offset: 0x000AA7E4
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

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x000AC5ED File Offset: 0x000AA7ED
		// (set) Token: 0x06001ACA RID: 6858 RVA: 0x000AC5F5 File Offset: 0x000AA7F5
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

		// Token: 0x06001ACB RID: 6859 RVA: 0x000AC5FE File Offset: 0x000AA7FE
		internal UIBarsLicenseProvider.b b()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x000AC618 File Offset: 0x000AA818
		private void c()
		{
			if (UIStatusBar.b)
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
						LicenseManager.LockContext(UIStatusBar.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIStatusBar), this);
						if (this.a != null)
						{
							UIStatusBar.b = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UIStatusBar.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIStatusBar), this);
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x000AC6E0 File Offset: 0x000AA8E0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				Application.RemoveMessageFilter(this);
			}
			catch
			{
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			base.Dispose(disposing);
		}

		// Token: 0x14000076 RID: 118
		// (add) Token: 0x06001ACE RID: 6862 RVA: 0x000AC780 File Offset: 0x000AA980
		// (remove) Token: 0x06001ACF RID: 6863 RVA: 0x000AC793 File Offset: 0x000AA993
		[Description("Occurs when the mouse pointer hovers over one of the panels.")]
		public event StatusBarEventHandler PanelHover
		{
			add
			{
				base.Events.AddHandler(UIStatusBar.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIStatusBar.b, value);
			}
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x000AC7A8 File Offset: 0x000AA9A8
		protected virtual void OnPanelHover(StatusBarEventArgs e)
		{
			StatusBarEventHandler statusBarEventHandler = base.Events[UIStatusBar.b] as StatusBarEventHandler;
			if (statusBarEventHandler != null)
			{
				statusBarEventHandler(this, e);
			}
		}

		// Token: 0x14000077 RID: 119
		// (add) Token: 0x06001AD1 RID: 6865 RVA: 0x000AC7D6 File Offset: 0x000AA9D6
		// (remove) Token: 0x06001AD2 RID: 6866 RVA: 0x000AC7E9 File Offset: 0x000AA9E9
		[Description("Occurs when the user clicks on one of the panels.")]
		public event StatusBarEventHandler PanelClick
		{
			add
			{
				base.Events.AddHandler(UIStatusBar.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIStatusBar.c, value);
			}
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x000AC7FC File Offset: 0x000AA9FC
		protected virtual void OnPanelClick(StatusBarEventArgs e)
		{
			StatusBarEventHandler statusBarEventHandler = base.Events[UIStatusBar.c] as StatusBarEventHandler;
			if (statusBarEventHandler != null)
			{
				statusBarEventHandler(this, e);
			}
		}

		// Token: 0x14000078 RID: 120
		// (add) Token: 0x06001AD4 RID: 6868 RVA: 0x000AC82A File Offset: 0x000AAA2A
		// (remove) Token: 0x06001AD5 RID: 6869 RVA: 0x000AC83D File Offset: 0x000AAA3D
		[Description("Occurs when a panel is double-clicked.")]
		public event StatusBarEventHandler PanelDoubleClick
		{
			add
			{
				base.Events.AddHandler(UIStatusBar.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIStatusBar.d, value);
			}
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x000AC850 File Offset: 0x000AAA50
		protected virtual void OnPanelDoubleClick(StatusBarEventArgs e)
		{
			StatusBarEventHandler statusBarEventHandler = base.Events[UIStatusBar.d] as StatusBarEventHandler;
			if (statusBarEventHandler != null)
			{
				statusBarEventHandler(this, e);
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x000AC87E File Offset: 0x000AAA7E
		// (set) Token: 0x06001AD8 RID: 6872 RVA: 0x000AC886 File Offset: 0x000AAA86
		[DefaultValue(DockStyle.Bottom)]
		public new DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06001AD9 RID: 6873 RVA: 0x000AC88F File Offset: 0x000AAA8F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the collection of panels contained whithin the control.")]
		public UIStatusBarPanelCollection Panels
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x000AC898 File Offset: 0x000AAA98
		internal void d()
		{
			foreach (object obj in this.a)
			{
				UIStatusBarPanel uistatusBarPanel = (UIStatusBarPanel)obj;
				if (uistatusBarPanel.PanelType == StatusBarPanelType.ToggleKeyState)
				{
					byte[] array = new byte[256];
					JNSBI.a(array);
					switch (uistatusBarPanel.ToggleKeyValue)
					{
					case ToggleKeyValue.NumLock:
						uistatusBarPanel.a(array[144] != 0);
						break;
					case ToggleKeyValue.CapsLock:
						uistatusBarPanel.a(array[20] != 0);
						break;
					case ToggleKeyValue.Insert:
						uistatusBarPanel.a(array[45] != 0);
						break;
					case ToggleKeyValue.ScrollLock:
						uistatusBarPanel.a(array[145] != 0);
						break;
					}
				}
			}
			this.c = false;
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x000AC980 File Offset: 0x000AAB80
		internal void e()
		{
			this.a = true;
			base.Invalidate();
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x000AC98F File Offset: 0x000AAB8F
		internal Form f()
		{
			return this.a;
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x000AC998 File Offset: 0x000AAB98
		internal void a(Form A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Activated -= this.b;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Activated += this.b;
				}
			}
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x000AC9F3 File Offset: 0x000AABF3
		private void b(object A_1, EventArgs A_2)
		{
			this.c = true;
			base.Invalidate();
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x000ACA04 File Offset: 0x000AAC04
		private bool g()
		{
			Control control = JNSBD.b(this);
			if (control != null && control is Form)
			{
				Form form = control as Form;
				if (form.WindowState == FormWindowState.Normal && (form.FormBorderStyle == FormBorderStyle.Sizable || form.FormBorderStyle == FormBorderStyle.SizableToolWindow))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06001AE0 RID: 6880 RVA: 0x000ACA47 File Offset: 0x000AAC47
		// (set) Token: 0x06001AE1 RID: 6881 RVA: 0x000ACA68 File Offset: 0x000AAC68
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
					this.e();
				}
			}
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x000ACAA9 File Offset: 0x000AACA9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.e();
			}
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x000ACACA File Offset: 0x000AACCA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x000ACAD7 File Offset: 0x000AACD7
		// (set) Token: 0x06001AE5 RID: 6885 RVA: 0x000ACAF3 File Offset: 0x000AACF3
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public bool UseThemes
		{
			get
			{
				if (this.h() != null)
				{
					return this.h().UseThemes;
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

		// Token: 0x06001AE6 RID: 6886 RVA: 0x000ACB0B File Offset: 0x000AAD0B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.d;
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x000ACB16 File Offset: 0x000AAD16
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x000ACB1F File Offset: 0x000AAD1F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the format style properties used to draw panels associated with this control.")]
		public UIFormatStyle PanelsFormatStyle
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

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x000ACB3B File Offset: 0x000AAD3B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the format style properties used to draw panels associated with this control when the mouse is over them.")]
		public UIFormatStyle HotPanelsFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new UIFormatStyle(this);
				}
				return this.b;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x000ACB58 File Offset: 0x000AAD58
		// (set) Token: 0x06001AEB RID: 6891 RVA: 0x000ACBA4 File Offset: 0x000AADA4
		[Description("Specifies after which appearance style the control will be formatted")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.h() == null)
				{
					return this.a;
				}
				if (this.h().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return VisualStyle.Standard;
				}
				if (this.h().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return VisualStyle.VS2005;
				}
				if (this.h().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return VisualStyle.Office2007;
				}
				return VisualStyle.Office2003;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == VisualStyle.Default)
				{
					value = VisualStyle.Office2003;
				}
				if (this.a != value)
				{
					this.a = value;
					this.e();
				}
			}
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x000ACBDF File Offset: 0x000AADDF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Office2003;
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x000ACBED File Offset: 0x000AADED
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Office2003;
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001AEE RID: 6894 RVA: 0x000ACBF6 File Offset: 0x000AADF6
		// (set) Token: 0x06001AEF RID: 6895 RVA: 0x000ACC17 File Offset: 0x000AAE17
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[DefaultValue(Office2007ColorScheme.Default)]
		[Localizable(false)]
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x000ACC4C File Offset: 0x000AAE4C
		// (set) Token: 0x06001AF1 RID: 6897 RVA: 0x000ACC68 File Offset: 0x000AAE68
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x000ACC85 File Offset: 0x000AAE85
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x000ACC95 File Offset: 0x000AAE95
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x000ACCA2 File Offset: 0x000AAEA2
		// (set) Token: 0x06001AF5 RID: 6901 RVA: 0x000ACCAC File Offset: 0x000AAEAC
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

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x000ACD0D File Offset: 0x000AAF0D
		// (set) Token: 0x06001AF7 RID: 6903 RVA: 0x000ACD15 File Offset: 0x000AAF15
		[DefaultValue(null)]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[Category("Appearance")]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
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
					this.i();
				}
			}
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x000ACD32 File Offset: 0x000AAF32
		internal JanusColorScheme h()
		{
			return this.a;
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x000ACD3A File Offset: 0x000AAF3A
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x000ACD43 File Offset: 0x000AAF43
		private void i()
		{
			this.a(this.j());
			this.e();
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x000ACD57 File Offset: 0x000AAF57
		internal JanusColorScheme j()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x000ACD79 File Offset: 0x000AAF79
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.j())
			{
				this.i();
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x000ACD97 File Offset: 0x000AAF97
		// (set) Token: 0x06001AFE RID: 6910 RVA: 0x000ACD9F File Offset: 0x000AAF9F
		[Description("The ImageList that contains the images used in the control.")]
		[Localizable(true)]
		[DefaultValue(null)]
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
					this.e();
				}
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x000ACDB7 File Offset: 0x000AAFB7
		// (set) Token: 0x06001B00 RID: 6912 RVA: 0x000ACDBF File Offset: 0x000AAFBF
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
					this.e();
				}
			}
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x000ACDDC File Offset: 0x000AAFDC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageSize()
		{
			return !this.a.Equals(new Size(16, 16));
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x000ACE00 File Offset: 0x000AB000
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageSize()
		{
			this.ImageSize = new Size(16, 16);
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x000ACE14 File Offset: 0x000AB014
		private int a(Graphics A_1, UIStatusBarPanel A_2, JNSBW A_3, UIFormatStyle A_4)
		{
			int num = this.a(A_2).Width;
			string text = A_2.a();
			if (text.Length > 0)
			{
				UIFormatStyle uiformatStyle = A_4.a(A_2.FormatStyle);
				Font a_ = uiformatStyle.a(this.Font);
				num += (int)A_3.a(A_1, text, a_, 0).Width + 4;
				uiformatStyle.b();
			}
			if (num + 4 < A_2.MinWidth)
			{
				return A_2.MinWidth;
			}
			return num + 4;
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x000ACE94 File Offset: 0x000AB094
		private int b(Graphics A_1, UIStatusBarPanel A_2, JNSBW A_3, UIFormatStyle A_4)
		{
			if (A_2.AutoSize == StatusBarPanelAutoSize.Contents)
			{
				return this.a(A_1, A_2, A_3, A_4);
			}
			if (A_2.AutoSize == StatusBarPanelAutoSize.Spring)
			{
				return A_2.MinWidth;
			}
			if (A_2.MinWidth > A_2.f)
			{
				return A_2.MinWidth;
			}
			return A_2.Width;
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x000ACEE4 File Offset: 0x000AB0E4
		private Size a(UIStatusBarPanel A_1)
		{
			Size result = Size.Empty;
			if (A_1.Icon != null)
			{
				result = A_1.Icon.Size;
			}
			else if (A_1.Image != null)
			{
				result = A_1.Image.Size;
			}
			else if (this.a != null)
			{
				if (A_1.ImageKey.Length > 0 && this.a.Images.ContainsKey(A_1.ImageKey))
				{
					result = this.a.ImageSize;
				}
				else if (A_1.ImageIndex >= 0 && A_1.ImageIndex < this.a.Images.Count)
				{
					result = this.a.ImageSize;
				}
			}
			if (!result.IsEmpty)
			{
				if (!this.a.IsEmpty)
				{
					return this.a;
				}
				result.Height += 4;
				result.Width += 6;
			}
			return result;
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x000ACFC8 File Offset: 0x000AB1C8
		private void c(object A_1, EventArgs A_2)
		{
			this.e();
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x000ACFD0 File Offset: 0x000AB1D0
		internal void b(UIStatusBarPanel A_1)
		{
			if (base.Controls.Contains(A_1.Control))
			{
				A_1.Control.Resize -= this.c;
				base.Controls.Remove(A_1.Control);
			}
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x000AD010 File Offset: 0x000AB210
		private void a(Graphics A_1, UIStatusBarPanel A_2, UIFormatStyle A_3, JNSBW A_4, int A_5)
		{
			int y = 2;
			int height = base.ClientRectangle.Height - 4;
			A_2.c = new Rectangle(A_5, y, A_2.f, height);
			if (A_2.PanelType == StatusBarPanelType.Item || A_2.PanelType == StatusBarPanelType.ToggleKeyState)
			{
				string text = A_2.a();
				Size size = this.a(A_2);
				Rectangle rectangle = A_2.c;
				if (!size.IsEmpty)
				{
					switch (A_2.Alignment)
					{
					case HorizontalAlignment.Left:
						A_2.b = new Rectangle(A_5 + 1, y, size.Width, height);
						rectangle.Width -= size.Width;
						rectangle.X += size.Width;
						break;
					case HorizontalAlignment.Right:
					{
						int x = A_2.c.Right - size.Width - 1;
						A_2.b = new Rectangle(x, y, size.Width, height);
						rectangle.Width -= size.Width;
						break;
					}
					case HorizontalAlignment.Center:
						if (text.Length > 0)
						{
							UIFormatStyle uiformatStyle = A_3.a(A_2.FormatStyle);
							Font a_ = uiformatStyle.a(this.Font);
							int num = (int)A_4.a(A_1, text, a_, 0).Width + 2;
							uiformatStyle.b();
							int num2 = A_5;
							if (A_2.c.Width > num + size.Width)
							{
								num2 += (A_2.c.Width - num - size.Width) / 2;
							}
							A_2.b = new Rectangle(num2, y, size.Width, height);
							rectangle.X += num2 - A_5 + size.Width;
							rectangle.Width -= num2 - A_5 + size.Width;
						}
						else
						{
							int x2 = A_5 + (A_2.c.Width - size.Width) / 2;
							A_2.b = new Rectangle(x2, y, size.Width, height);
						}
						break;
					}
				}
				A_2.a = rectangle;
				return;
			}
			A_2.b = Rectangle.Empty;
			A_2.a = Rectangle.Empty;
			A_2.c = new Rectangle(A_5, y, A_2.f, height);
			if (A_2.PanelType == StatusBarPanelType.ControlContainer && A_2.Control != null)
			{
				A_2.Control.Resize -= this.c;
				A_2.Control.Bounds = A_2.c;
				if (!base.Controls.Contains(A_2.Control))
				{
					base.Controls.Add(A_2.Control);
				}
				A_2.Control.Resize += this.c;
			}
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x000AD2D0 File Offset: 0x000AB4D0
		private void a(Graphics A_1, JNSBW A_2, UIFormatStyle A_3)
		{
			int num = base.Width - 3;
			if (this.g())
			{
				this.a = new JNSD();
				num -= 18;
			}
			else
			{
				this.a = null;
				num -= 3;
			}
			int num2 = 0;
			if (this.a.Count > 0)
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in this.a)
				{
					UIStatusBarPanel uistatusBarPanel = (UIStatusBarPanel)obj;
					if (uistatusBarPanel.Visible)
					{
						num2++;
						uistatusBarPanel.f = this.b(A_1, uistatusBarPanel, A_2, A_3);
						if (uistatusBarPanel.AutoSize == StatusBarPanelAutoSize.Spring)
						{
							arrayList.Add(uistatusBarPanel);
						}
						num -= uistatusBarPanel.Width;
					}
				}
				if (num > 0 && arrayList.Count > 0)
				{
					if (this.VisualStyle == VisualStyle.Standard && !this.k())
					{
						num -= 5 * (num2 - 1);
					}
					else if (!this.k() || this.VisualStyle == VisualStyle.Office2003 || this.VisualStyle == VisualStyle.VS2005 || this.VisualStyle == VisualStyle.Office2007)
					{
						num -= 2 * (num2 - 1);
					}
					if (num > 0)
					{
						int num3 = num / arrayList.Count;
						int num4 = num - num3 * arrayList.Count;
						foreach (object obj2 in arrayList)
						{
							UIStatusBarPanel uistatusBarPanel2 = (UIStatusBarPanel)obj2;
							uistatusBarPanel2.f += num3;
							if (num4 > 0)
							{
								uistatusBarPanel2.f += num4;
								num4 = 0;
							}
						}
					}
				}
				int num5 = 3;
				foreach (object obj3 in this.a)
				{
					UIStatusBarPanel uistatusBarPanel3 = (UIStatusBarPanel)obj3;
					if (uistatusBarPanel3.Visible)
					{
						this.a(A_1, uistatusBarPanel3, A_3, A_2, num5);
						if (this.VisualStyle == VisualStyle.Standard && !this.k())
						{
							num5 += uistatusBarPanel3.f + 5;
						}
						else if (!this.k() || this.VisualStyle == VisualStyle.Office2003 || this.VisualStyle == VisualStyle.VS2005 || this.VisualStyle == VisualStyle.Office2007)
						{
							num5 += uistatusBarPanel3.f + 2;
						}
						else
						{
							num5 += uistatusBarPanel3.f;
						}
					}
				}
			}
			if (this.a != null)
			{
				this.a.c = new Rectangle(base.ClientRectangle.Right - 19, base.ClientRectangle.Top, 19, base.ClientRectangle.Height);
			}
			this.a = false;
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x000AD5A0 File Offset: 0x000AB7A0
		internal bool k()
		{
			return this.e;
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x000AD5A8 File Offset: 0x000AB7A8
		internal void a(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.e();
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06001B0C RID: 6924 RVA: 0x000AD5C0 File Offset: 0x000AB7C0
		// (set) Token: 0x06001B0D RID: 6925 RVA: 0x000AD600 File Offset: 0x000AB800
		public override Cursor Cursor
		{
			get
			{
				if (this.a != null)
				{
					Point pt = base.PointToClient(Cursor.Position);
					if (this.a.c.Contains(pt))
					{
						return Cursors.SizeNWSE;
					}
				}
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x000AD609 File Offset: 0x000AB809
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.e();
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x000AD618 File Offset: 0x000AB818
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			Form a_ = JNSBD.a(this);
			this.a(a_);
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x000AD63A File Offset: 0x000AB83A
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.e();
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x000AD64C File Offset: 0x000AB84C
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData == Keys.Escape && !this.a.IsEmpty)
			{
				this.a = Point.Empty;
				if (!this.b.IsEmpty)
				{
					JNSBD.b(this).Size = this.b;
				}
				this.b = Size.Empty;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x000AD6A8 File Offset: 0x000AB8A8
		public UIStatusBarPanel GetPanelAt(int x, int y)
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					UIStatusBarPanel uistatusBarPanel = (UIStatusBarPanel)obj;
					if (uistatusBarPanel.Visible && uistatusBarPanel.c.Contains(x, y))
					{
						return uistatusBarPanel;
					}
				}
			}
			return null;
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x000AD720 File Offset: 0x000AB920
		public UIStatusBarPanel GetPanelAt(Point pt)
		{
			return this.GetPanelAt(pt.X, pt.Y);
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x000AD738 File Offset: 0x000AB938
		public UIStatusBarPanel GetPanelAt()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.GetPanelAt(point.X, point.Y);
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x000AD765 File Offset: 0x000AB965
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.d(null);
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x000AD778 File Offset: 0x000AB978
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (!(this.a != Point.Empty))
			{
				UIStatusBarPanel panelAt = this.GetPanelAt(e.X, e.Y);
				this.d(panelAt);
				return;
			}
			if (base.Capture)
			{
				Point position = Cursor.Position;
				Size size = new Size(this.a.X - position.X, this.a.Y - position.Y);
				Control control = JNSBD.b(this);
				size = new Size(control.Size.Width - size.Width, control.Size.Height - size.Height);
				control.Size = size;
				if (control.Size.Width != size.Width)
				{
					position.X += control.Size.Width - size.Width;
				}
				if (control.Size.Height != size.Height)
				{
					position.Y += control.Size.Height - size.Height;
				}
				this.a = position;
				control.Update();
				return;
			}
			this.a = Point.Empty;
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x000AD8D0 File Offset: 0x000ABAD0
		protected override void OnClick(EventArgs e)
		{
			base.OnClick(e);
			UIStatusBarPanel panelAt = this.GetPanelAt();
			if (panelAt != null)
			{
				StatusBarEventArgs statusBarEventArgs = new StatusBarEventArgs(panelAt);
				this.OnPanelClick(statusBarEventArgs);
			}
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x000AD8FC File Offset: 0x000ABAFC
		protected override void OnDoubleClick(EventArgs e)
		{
			base.OnDoubleClick(e);
			UIStatusBarPanel panelAt = this.GetPanelAt();
			if (panelAt != null)
			{
				StatusBarEventArgs statusBarEventArgs = new StatusBarEventArgs(panelAt);
				this.OnPanelDoubleClick(statusBarEventArgs);
			}
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x000AD928 File Offset: 0x000ABB28
		internal void l()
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

		// Token: 0x06001B1A RID: 6938 RVA: 0x000AD960 File Offset: 0x000ABB60
		private void c(UIStatusBarPanel A_1)
		{
			if (A_1 == null || (A_1.ToolTipText != null && A_1.ToolTipText.Length == 0))
			{
				this.l();
				return;
			}
			if (this.ShowToolTips)
			{
				string toolTipText = A_1.ToolTipText;
				if (JNSG.c())
				{
					if (this.a == null)
					{
						this.a = new JNSCC(this.Font, this.h(), this.UseCompatibleTextRendering);
						this.a.a(toolTipText, this);
						return;
					}
					this.a.a(toolTipText);
					return;
				}
				else
				{
					if (this.a == null)
					{
						this.a = new ToolTip();
						this.a.ShowAlways = true;
					}
					this.a.SetToolTip(this, toolTipText);
				}
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x000ADA0E File Offset: 0x000ABC0E
		// (set) Token: 0x06001B1C RID: 6940 RVA: 0x000ADA16 File Offset: 0x000ABC16
		[Localizable(true)]
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a panel.")]
		[DefaultValue(true)]
		public bool ShowToolTips
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x000ADA1F File Offset: 0x000ABC1F
		internal UIStatusBarPanel m()
		{
			return this.a;
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x000ADA28 File Offset: 0x000ABC28
		internal void d(UIStatusBarPanel A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.b(false);
				}
				this.a = A_1;
				this.c(this.a);
				if (this.a != null)
				{
					this.a.b(true);
					StatusBarEventArgs statusBarEventArgs = new StatusBarEventArgs(this.a);
					this.OnPanelHover(statusBarEventArgs);
				}
			}
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x000ADA8C File Offset: 0x000ABC8C
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.a = Point.Empty;
			this.b = Size.Empty;
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x000ADAAC File Offset: 0x000ABCAC
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (this.a != null && this.a.c.Contains(e.X, e.Y))
			{
				this.a = Cursor.Position;
				this.b = JNSBD.b(this).Size;
			}
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x000ADB02 File Offset: 0x000ABD02
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 28)
			{
				this.c = true;
				base.Invalidate();
			}
			base.WndProc(ref m);
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x000ADB22 File Offset: 0x000ABD22
		// (set) Token: 0x06001B23 RID: 6947 RVA: 0x000ADB2A File Offset: 0x000ABD2A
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

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001B24 RID: 6948 RVA: 0x000ADB33 File Offset: 0x000ABD33
		// (set) Token: 0x06001B25 RID: 6949 RVA: 0x000ADB3B File Offset: 0x000ABD3B
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x06001B26 RID: 6950 RVA: 0x000ADB44 File Offset: 0x000ABD44
		internal Color n()
		{
			if (this.ForeColor == SystemColors.ControlText && this.h() != null)
			{
				return this.h().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x000ADB72 File Offset: 0x000ABD72
		internal Color o()
		{
			if (this.BackColor == SystemColors.Control)
			{
				return JNSBD.a(ColorName.Control, this.h());
			}
			return this.BackColor;
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001B28 RID: 6952 RVA: 0x000ADB99 File Offset: 0x000ABD99
		// (set) Token: 0x06001B29 RID: 6953 RVA: 0x000ADBA1 File Offset: 0x000ABDA1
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

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001B2A RID: 6954 RVA: 0x000ADBAA File Offset: 0x000ABDAA
		// (set) Token: 0x06001B2B RID: 6955 RVA: 0x000ADBCC File Offset: 0x000ABDCC
		[Description("The color of the border of the panels")]
		public Color PanelsBorderColor
		{
			get
			{
				if (this.b.IsEmpty)
				{
					return JNSBD.a(ColorName.ControlDark, this.h());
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

		// Token: 0x06001B2C RID: 6956 RVA: 0x000ADBE9 File Offset: 0x000ABDE9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializePanelsBorderColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x000ADBF9 File Offset: 0x000ABDF9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetPanelsBorderColor()
		{
			this.PanelsBorderColor = Color.Empty;
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x000ADC08 File Offset: 0x000ABE08
		private Color e(UIStatusBarPanel A_1)
		{
			if (A_1.BorderColor.IsEmpty)
			{
				return this.PanelsBorderColor;
			}
			return A_1.BorderColor;
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x000ADC34 File Offset: 0x000ABE34
		private JNSBW p()
		{
			JNSBW jnsbw = new JNSBW(!this.UseCompatibleTextRendering);
			jnsbw.a(false);
			jnsbw.b(StringAlignment.Center);
			jnsbw.a(StringTrimming.EllipsisCharacter);
			return jnsbw;
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x000ADC68 File Offset: 0x000ABE68
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.c)
			{
				this.d();
			}
			JNSBW jnsbw = this.p();
			UIFormatStyle uiformatStyle = new UIFormatStyle(this.PanelsFormatStyle);
			Region region = null;
			Region clip = null;
			if (this.VisualStyle == VisualStyle.Office2007)
			{
				this.a(true);
			}
			else if (this.UseThemes && JNSG.a(this.VisualStyle == VisualStyle.Office2003 || this.VisualStyle == VisualStyle.VS2005))
			{
				this.a(true);
			}
			else
			{
				this.a(false);
			}
			if (this.a)
			{
				this.a(e.Graphics, jnsbw, uiformatStyle);
			}
			if (this.k())
			{
				if (this.a == null)
				{
					this.a = new JNSAX(global::a.a("ᒻᓎᓋᓊᓛ"), this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
				}
				if (this.VisualStyle == VisualStyle.Office2007)
				{
					this.a.c(e.Graphics, base.ClientRectangle);
				}
				else
				{
					this.a.d(e.Graphics, base.ClientRectangle);
				}
			}
			else
			{
				Brush brush = null;
				if (this.VisualStyle == VisualStyle.Office2003 || this.VisualStyle == VisualStyle.VS2005 || this.VisualStyle == VisualStyle.Office2007)
				{
					Color color = JNSBD.a(ColorName.Control, this.h());
					Color color2 = JNSBD.a(color, JNSBD.a(ColorName.Window, this.h()), 0.2f);
					if (base.ClientRectangle.Width > 0 && base.ClientRectangle.Height > 0)
					{
						brush = new LinearGradientBrush(base.ClientRectangle, color2, color, LinearGradientMode.Vertical);
					}
				}
				else
				{
					brush = new SolidBrush(this.o());
				}
				if (brush != null)
				{
					e.Graphics.FillRectangle(brush, base.ClientRectangle);
					brush.Dispose();
				}
			}
			if (uiformatStyle.ForeColor.IsEmpty && this.ForeColor == SystemColors.ControlText)
			{
				if (this.VisualStyle == VisualStyle.Office2007)
				{
					uiformatStyle.ForeColor = this.a.aa;
				}
				else
				{
					uiformatStyle.ForeColor = this.n();
				}
			}
			if (this.a != null)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Width = this.a.c.Left + 1;
				region = new Region(clientRectangle);
				clip = e.Graphics.Clip;
				e.Graphics.Clip = region;
			}
			foreach (object obj in this.a)
			{
				UIStatusBarPanel uistatusBarPanel = (UIStatusBarPanel)obj;
				if (uistatusBarPanel.Visible)
				{
					Rectangle rectangle = Rectangle.Intersect(e.ClipRectangle, uistatusBarPanel.c);
					if (rectangle.Width > 0 && rectangle.Height > 0)
					{
						this.a(e.Graphics, uistatusBarPanel, uiformatStyle, jnsbw);
					}
				}
			}
			if (region != null)
			{
				region.Dispose();
				region = null;
				e.Graphics.Clip = clip;
			}
			if (this.a != null)
			{
				if (this.a != null)
				{
					this.a.a(e.Graphics, this.a.c, this.VisualStyle);
				}
				else
				{
					this.a(e.Graphics, uiformatStyle);
				}
			}
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			uiformatStyle.b();
			jnsbw.c();
			base.OnPaint(e);
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x000ADFC4 File Offset: 0x000AC1C4
		private bool a(Graphics A_1, UIStatusBarPanel A_2, Color A_3)
		{
			Rectangle a_ = A_2.b;
			Size size = this.a(A_2);
			a_.X += (a_.Width - size.Width) / 2;
			a_.Y += (a_.Height - size.Height) / 2;
			a_.Size = size;
			Image image = A_2.Image;
			int a_2 = -1;
			if (image == null && this.a != null)
			{
				if (A_2.ImageKey.Length > 0 && this.a.Images.ContainsKey(A_2.ImageKey))
				{
					image = this.a.Images[A_2.ImageKey];
					a_2 = this.a.Images.IndexOfKey(A_2.ImageKey);
				}
				else if (A_2.ImageIndex >= 0 && A_2.ImageIndex < this.a.Images.Count)
				{
					image = this.a.Images[A_2.ImageIndex];
					a_2 = A_2.ImageIndex;
				}
			}
			if (image != null || A_2.Icon != null)
			{
				JNSBD.a(A_1, A_2.Icon, image, a_2, this.ImageList, a_, base.Enabled, false, false, A_3, this.VisualStyle, this.k(), null);
				return true;
			}
			return false;
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x000AE110 File Offset: 0x000AC310
		private void a(Graphics A_1, UIFormatStyle A_2)
		{
			Rectangle rectangle = this.a.c;
			rectangle.Y += 3;
			rectangle.X += 2;
			rectangle.Height -= 3;
			JNSBD.a(A_1, A_2, rectangle, rectangle);
			Pen pen = new Pen(JNSBD.a(ColorName.ControlDark, this.h()));
			Pen pen2 = new Pen(ControlPaint.LightLight(JNSBD.a(ColorName.Control, this.h())));
			Rectangle rectangle2 = this.a.c;
			rectangle2.Width--;
			rectangle2.Height--;
			A_1.DrawLine(pen, rectangle2.Right - 2, rectangle2.Bottom - 1, rectangle2.Right - 1, rectangle2.Bottom - 2);
			A_1.DrawLine(pen, rectangle2.Right - 3, rectangle2.Bottom - 1, rectangle2.Right - 1, rectangle2.Bottom - 3);
			A_1.DrawLine(pen2, rectangle2.Right - 4, rectangle2.Bottom - 1, rectangle2.Right - 1, rectangle2.Bottom - 4);
			A_1.DrawLine(pen, rectangle2.Right - 6, rectangle2.Bottom - 1, rectangle2.Right - 1, rectangle2.Bottom - 6);
			A_1.DrawLine(pen, rectangle2.Right - 7, rectangle2.Bottom - 1, rectangle2.Right - 1, rectangle2.Bottom - 7);
			A_1.DrawLine(pen2, rectangle2.Right - 8, rectangle2.Bottom - 1, rectangle2.Right - 1, rectangle2.Bottom - 8);
			A_1.DrawLine(pen, rectangle2.Right - 10, rectangle2.Bottom - 1, rectangle2.Right - 1, rectangle2.Bottom - 10);
			A_1.DrawLine(pen, rectangle2.Right - 11, rectangle2.Bottom - 1, rectangle2.Right - 1, rectangle2.Bottom - 11);
			A_1.DrawLine(pen2, rectangle2.Right - 12, rectangle2.Bottom - 1, rectangle2.Right - 1, rectangle2.Bottom - 12);
			pen.Dispose();
			pen2.Dispose();
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x000AE348 File Offset: 0x000AC548
		private void a(Graphics A_1, UIStatusBarPanel A_2, UIFormatStyle A_3, JNSBW A_4)
		{
			UIFormatStyle uiformatStyle = A_3.a(A_2.FormatStyle);
			if (A_2.b())
			{
				uiformatStyle = uiformatStyle.a(this.HotPanelsFormatStyle);
				uiformatStyle = uiformatStyle.a(A_2.HotFormatStyle);
			}
			if (this.a == null)
			{
				JNSBD.a(A_1, uiformatStyle, A_2.c, A_2.c);
			}
			if (A_2.PanelType == StatusBarPanelType.Item || A_2.PanelType == StatusBarPanelType.ToggleKeyState)
			{
				string text = A_2.a();
				bool flag = this.a(A_1, A_2, uiformatStyle.BackColor);
				if (text.Length > 0)
				{
					if (A_2.Alignment == HorizontalAlignment.Left)
					{
						A_4.a(StringAlignment.Near);
					}
					else if (A_2.Alignment == HorizontalAlignment.Right)
					{
						A_4.a(StringAlignment.Far);
					}
					else if (!flag)
					{
						A_4.a(StringAlignment.Center);
					}
					else
					{
						A_4.a(StringAlignment.Near);
					}
					Font a_ = uiformatStyle.a(this.Font);
					A_4.a(A_1, text, A_2.a, a_, uiformatStyle.c());
				}
			}
			else if (A_2.PanelType == StatusBarPanelType.ProgressBar)
			{
				int num = A_2.ProgressBarValue;
				if (A_2.ProgressBarMaxValue - A_2.ProgressBarMinValue > 0)
				{
					num = (int)((float)num / (float)(A_2.ProgressBarMaxValue - A_2.ProgressBarMinValue) * 100f);
				}
				else
				{
					num = 0;
				}
				if (this.a != null && JNSG.a())
				{
					if (num > 0)
					{
						this.a.a(A_1, A_2.c, num);
					}
				}
				else if (num > 0)
				{
					Rectangle rect = A_2.c;
					rect.Inflate(-3, -3);
					rect.Width = rect.Width * num / 100;
					using (Brush brush = new SolidBrush(JNSBD.a(ColorName.Highlight, this.h())))
					{
						A_1.FillRectangle(brush, rect);
					}
				}
			}
			if (A_2.DrawBorder)
			{
				if (!this.k())
				{
					Color a_2 = uiformatStyle.BackColor;
					if (a_2.IsEmpty)
					{
						a_2 = this.o();
					}
					if (this.VisualStyle == VisualStyle.Standard)
					{
						JNSBD.a(A_1, a_2, A_2.c, BorderStyle.SunkenLight3D);
					}
					else
					{
						Pen pen = new Pen(this.e(A_2));
						JNSBD.a(A_1, pen, A_2.c);
						pen.Dispose();
					}
				}
				else
				{
					this.a.b(A_1, A_2.c, this.VisualStyle);
				}
			}
			uiformatStyle.b();
		}

		// Token: 0x04000B36 RID: 2870
		private Container a;

		// Token: 0x04000B37 RID: 2871
		private bool a = true;

		// Token: 0x04000B38 RID: 2872
		private JNSD a;

		// Token: 0x04000B39 RID: 2873
		private UIBarsLicenseProvider.a a;

		// Token: 0x04000B3A RID: 2874
		private static readonly object a = new object();

		// Token: 0x04000B3B RID: 2875
		private static bool b;

		// Token: 0x04000B3C RID: 2876
		private static readonly object b = new object();

		// Token: 0x04000B3D RID: 2877
		private static readonly object c = new object();

		// Token: 0x04000B3E RID: 2878
		private static readonly object d = new object();

		// Token: 0x04000B3F RID: 2879
		private UIStatusBarPanelCollection a;

		// Token: 0x04000B40 RID: 2880
		private bool c = true;

		// Token: 0x04000B41 RID: 2881
		private Form a;

		// Token: 0x04000B42 RID: 2882
		private bool? a;

		// Token: 0x04000B43 RID: 2883
		private bool d = true;

		// Token: 0x04000B44 RID: 2884
		private UIFormatStyle a;

		// Token: 0x04000B45 RID: 2885
		private UIFormatStyle b;

		// Token: 0x04000B46 RID: 2886
		private VisualStyle a = VisualStyle.Office2003;

		// Token: 0x04000B47 RID: 2887
		private Office2007ColorScheme a;

		// Token: 0x04000B48 RID: 2888
		private Color a;

		// Token: 0x04000B49 RID: 2889
		private VisualStyleManager a;

		// Token: 0x04000B4A RID: 2890
		private string a;

		// Token: 0x04000B4B RID: 2891
		private JanusColorScheme a;

		// Token: 0x04000B4C RID: 2892
		private ImageList a;

		// Token: 0x04000B4D RID: 2893
		private Size a = new Size(16, 16);

		// Token: 0x04000B4E RID: 2894
		private bool e;

		// Token: 0x04000B4F RID: 2895
		private JNSCC a;

		// Token: 0x04000B50 RID: 2896
		private ToolTip a;

		// Token: 0x04000B51 RID: 2897
		private bool f = true;

		// Token: 0x04000B52 RID: 2898
		private UIStatusBarPanel a;

		// Token: 0x04000B53 RID: 2899
		private Point a = Point.Empty;

		// Token: 0x04000B54 RID: 2900
		private Size b = Size.Empty;

		// Token: 0x04000B55 RID: 2901
		private Color b = Color.Empty;

		// Token: 0x04000B56 RID: 2902
		private JNSAX a;
	}
}
