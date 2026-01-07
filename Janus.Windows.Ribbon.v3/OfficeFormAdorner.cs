using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000D2 RID: 210
	[ToolboxItem(true)]
	[LicenseProvider(typeof(RibbonLicenseProvider))]
	[Designer(typeof(OfficeFormAdornerDesigner))]
	public class OfficeFormAdorner : Component, ISupportInitialize
	{
		// Token: 0x06000ED4 RID: 3796 RVA: 0x00063E44 File Offset: 0x00062044
		protected override void Dispose(bool disposing)
		{
			VisualStyleManager.Office2007DefaultChanged -= this.e;
			if (disposing && this.a != null)
			{
				this.a.Dispose();
				if (this.b != null)
				{
					this.b.SizeChanged -= this.d;
				}
			}
			this.Form = null;
			base.Dispose(disposing);
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00063EA5 File Offset: 0x000620A5
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00063EB2 File Offset: 0x000620B2
		public OfficeFormAdorner()
		{
			this.d();
			this.a();
			this.b();
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00063ED3 File Offset: 0x000620D3
		public OfficeFormAdorner(IContainer container)
		{
			this.d();
			container.Add(this);
			this.a();
			this.b();
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x00063EFC File Offset: 0x000620FC
		private void b()
		{
			this.a = Office2007ColorScheme.Default;
			this.a = Color.Empty;
			this.a = global::a.a("");
			this.b = global::a.a("");
			this.i();
			VisualStyleManager.Office2007DefaultChanged += this.e;
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00063F52 File Offset: 0x00062152
		internal RibbonLicenseProvider.b c()
		{
			return this.a.a();
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00063F60 File Offset: 0x00062160
		public static string GetRibbonVersionString()
		{
			string localPath = new Uri(typeof(Ribbon).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00063F9C File Offset: 0x0006219C
		private void d()
		{
			if (OfficeFormAdorner.a)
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
						LicenseManager.CurrentContext = new JNSCS();
						LicenseManager.LockContext(OfficeFormAdorner.a);
						this.a = (RibbonLicenseProvider.a)LicenseManager.Validate(typeof(Ribbon), this);
						if (this.a != null)
						{
							OfficeFormAdorner.a = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(OfficeFormAdorner.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (RibbonLicenseProvider.a)LicenseManager.Validate(typeof(Ribbon), this);
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x00064064 File Offset: 0x00062264
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x0006406C File Offset: 0x0006226C
		[Description("Represents the Form that will be painted with the Office2007 style")]
		[DefaultValue(null)]
		public Form Form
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
						this.a.HandleCreated -= this.c;
						this.a.MdiChildActivate -= this.b;
						this.a.Disposed -= this.a;
						if (this.a != null)
						{
							if (this.a.WindowState == FormWindowState.Maximized)
							{
								this.a.Region = null;
								this.a.InvalidateNonClientArea();
							}
							this.a.Dispose();
							this.a = null;
							this.a.Height--;
							this.a.Height++;
						}
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.HandleCreated += this.c;
						this.a.MdiChildActivate += this.b;
						this.a.Disposed += this.a;
						this.g();
					}
				}
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00064194 File Offset: 0x00062394
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x0006419C File Offset: 0x0006239C
		[DefaultValue(true)]
		[Description("Specifies whether the glass effect for the Form's caption is enabled when the application is running under Windows Vista.")]
		public bool EnableGlassEffect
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
					if (this.a != null && !base.DesignMode)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓒᓜᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓜᓎᓝᒉᓋᓎᓏᓘᓛᓎᒉᓝᓑᓎᒉᒯᓘᓛᓖᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓒᓜᒉᓊᓜᓜᓒᓐᓗᓎᓍᒗ"));
					}
				}
			}
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x000641D0 File Offset: 0x000623D0
		internal bool e()
		{
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) == InheritanceAttribute.Inherited;
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00064207 File Offset: 0x00062407
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00064223 File Offset: 0x00062423
		private void b(object A_1, EventArgs A_2)
		{
			this.f();
			this.j();
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00064231 File Offset: 0x00062431
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.Dispose();
			}
			this.g();
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x0006424C File Offset: 0x0006244C
		private void d(object A_1, EventArgs A_2)
		{
			this.j();
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00064254 File Offset: 0x00062454
		private void f()
		{
			if (this.b != null)
			{
				this.b.SizeChanged -= this.d;
			}
			if (this.a != null)
			{
				this.b = this.a.ActiveMdiChild;
				if (this.b != null)
				{
					this.b.SizeChanged += this.d;
					return;
				}
			}
			else
			{
				this.b = null;
			}
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x000642C0 File Offset: 0x000624C0
		private void g()
		{
			bool flag = false;
			if (this.b && Environment.OSVersion.Version.Major >= 6)
			{
				JNSAU.a(ref flag);
				if (flag && base.DesignMode)
				{
					flag = false;
				}
			}
			if (flag)
			{
				return;
			}
			if (this.a != null && this.a.IsHandleCreated)
			{
				this.a = new JNSBR(this.Form, this);
				this.a.InvalidateNonClientArea();
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x00064333 File Offset: 0x00062533
		// (set) Token: 0x06000EE8 RID: 3816 RVA: 0x0006435C File Offset: 0x0006255C
		[Description("Represents the Text of the Form.")]
		[Localizable(true)]
		public string DocumentName
		{
			get
			{
				if (this.a.Length == 0 && this.a != null)
				{
					return this.a.Text;
				}
				return this.a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"));
				}
				if (this.a != value)
				{
					this.a = value;
					this.j();
				}
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x0006438C File Offset: 0x0006258C
		// (set) Token: 0x06000EEA RID: 3818 RVA: 0x00064394 File Offset: 0x00062594
		[DefaultValue("")]
		[Description("Represents the name of the application that will be displayed in the title bar of Form.")]
		[Localizable(true)]
		public string ApplicationName
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"));
				}
				if (this.b != value)
				{
					this.b = value;
					this.j();
				}
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x000643C4 File Offset: 0x000625C4
		// (set) Token: 0x06000EEC RID: 3820 RVA: 0x000643CC File Offset: 0x000625CC
		[DefaultValue(null)]
		[Description("Represents the Font used to draw the text in the title bar of the Form.")]
		public Font TitleBarFont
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
						this.a.a = null;
					}
					this.j();
				}
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x000643F8 File Offset: 0x000625F8
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x00064400 File Offset: 0x00062600
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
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

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x0006441D File Offset: 0x0006261D
		// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x00064425 File Offset: 0x00062625
		[DefaultValue(Office2007ColorScheme.Default)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		public Office2007ColorScheme Office2007ColorScheme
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

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0006443D File Offset: 0x0006263D
		internal bool h()
		{
			return base.DesignMode;
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x00064445 File Offset: 0x00062645
		private void i()
		{
			this.a = new JNSDG(Office2007SchemeInformation.GetSchemeColors(JNSDL.a(this.a), this.a));
			if (this.a != null)
			{
				this.a.InvalidateNonClientArea();
			}
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0006447B File Offset: 0x0006267B
		private void e(object A_1, EventArgs A_2)
		{
			this.i();
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x00064483 File Offset: 0x00062683
		private void j()
		{
			if (this.a != null)
			{
				this.a.m();
			}
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x00064498 File Offset: 0x00062698
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDocumentName()
		{
			return this.a.Length > 0;
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x000644A8 File Offset: 0x000626A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDocumentName()
		{
			this.DocumentName = global::a.a("");
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x000644BA File Offset: 0x000626BA
		void ISupportInitialize.BeginInit()
		{
			this.c = true;
			if (this.a is JNSBR)
			{
				((JNSBR)this.a).a();
			}
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x000644E0 File Offset: 0x000626E0
		void ISupportInitialize.EndInit()
		{
			this.c = false;
		}

		// Token: 0x040007EF RID: 2031
		private IContainer a;

		// Token: 0x040007F0 RID: 2032
		private Form a;

		// Token: 0x040007F1 RID: 2033
		internal JNSR a;

		// Token: 0x040007F2 RID: 2034
		internal JNSDG a;

		// Token: 0x040007F3 RID: 2035
		private Office2007ColorScheme a;

		// Token: 0x040007F4 RID: 2036
		private Color a;

		// Token: 0x040007F5 RID: 2037
		private string a;

		// Token: 0x040007F6 RID: 2038
		private string b;

		// Token: 0x040007F7 RID: 2039
		private Font a;

		// Token: 0x040007F8 RID: 2040
		private Form b;

		// Token: 0x040007F9 RID: 2041
		private RibbonLicenseProvider.a a;

		// Token: 0x040007FA RID: 2042
		private static readonly object a = new object();

		// Token: 0x040007FB RID: 2043
		private static bool a;

		// Token: 0x040007FC RID: 2044
		private bool b = true;

		// Token: 0x040007FD RID: 2045
		internal bool c;
	}
}
