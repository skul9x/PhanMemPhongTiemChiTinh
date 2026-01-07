using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.ButtonBar.Design;
using Janus.Windows.ButtonBar.Internal;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000003 RID: 3
	[DefaultProperty("Groups")]
	[LicenseProvider(typeof(ButtonBarLicenseProvider))]
	[DefaultEvent("ItemClick")]
	[Designer(typeof(ButtonBarDesigner))]
	public class ButtonBar : Control, JNSG, ISupportInitialize, IJanusXmlLayoutsSupport, ISupportVisualStyles, IPersistComponentSettings
	{
		// Token: 0x06000006 RID: 6 RVA: 0x000020D0 File Offset: 0x000002D0
		public ButtonBar()
		{
			this.d();
			this.g();
			this.f();
			base.SetStyle(ControlStyles.Selectable, false);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002246 File Offset: 0x00000446
		internal ButtonBarLicenseProvider.b a()
		{
			return this.a.a();
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002253 File Offset: 0x00000453
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002256 File Offset: 0x00000456
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002259 File Offset: 0x00000459
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000225C File Offset: 0x0000045C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.b(info);
			base.Invalidate();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000226B File Offset: 0x0000046B
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			this.a(info);
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᓜ"), this.a);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002298 File Offset: 0x00000498
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000022A0 File Offset: 0x000004A0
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000022A9 File Offset: 0x000004A9
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000022B1 File Offset: 0x000004B1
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

		// Token: 0x06000011 RID: 17 RVA: 0x000022BC File Offset: 0x000004BC
		internal JanusApplicationSettings b()
		{
			if (this.a == null)
			{
				this.a = new JanusApplicationSettings(this, this.SettingsKey);
			}
			else if (string.Compare(this.a.SettingsKey, this.SettingsKey, true) != 0)
			{
				this.a = new JanusApplicationSettings(this, this.SettingsKey);
			}
			return this.a;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002318 File Offset: 0x00000518
		public void LoadComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			if (this.c)
			{
				MemoryStream memoryStream = new MemoryStream();
				this.SaveLayoutFile(memoryStream);
				byte[] defaultLayoutSettings = memoryStream.ToArray();
				this.b().DefaultLayoutSettings = defaultLayoutSettings;
				memoryStream.Close();
				memoryStream.Dispose();
			}
			byte[] layoutSettings = this.b().LayoutSettings;
			if (layoutSettings != null && layoutSettings.Length > 0)
			{
				MemoryStream memoryStream2 = new MemoryStream(layoutSettings);
				this.LoadLayoutFile(memoryStream2);
				memoryStream2.Close();
				memoryStream2.Dispose();
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002395 File Offset: 0x00000595
		public void ResetComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			this.b().Reset();
			this.LoadComponentSettings();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000023B4 File Offset: 0x000005B4
		public void SaveComponentSettings()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.SaveLayoutFile(memoryStream);
			byte[] layoutSettings = memoryStream.ToArray();
			this.b().LayoutSettings = layoutSettings;
			this.b().Save();
			memoryStream.Close();
			memoryStream.Dispose();
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000023FA File Offset: 0x000005FA
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002402 File Offset: 0x00000602
		[DefaultValue(false)]
		[Description("Indicates whether the control should automatically persist its application settings properties.")]
		public bool SaveSettings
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000240C File Offset: 0x0000060C
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002464 File Offset: 0x00000664
		[Description("Gets or sets the value of the application settings key for the current instance of the control.")]
		public string SettingsKey
		{
			get
			{
				if ((this.a == null || this.a.Length == 0) && base.Name != null && base.Name.Length > 0)
				{
					return base.Name;
				}
				if (this.a == null)
				{
					return global::a.a("");
				}
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000246D File Offset: 0x0000066D
		internal bool c()
		{
			return this.c;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002475 File Offset: 0x00000675
		void ISupportInitialize.BeginInit()
		{
			this.c = true;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002480 File Offset: 0x00000680
		void ISupportInitialize.EndInit()
		{
			if (this.c)
			{
				this.a = this.a.b();
				if (this.a != null)
				{
					this.a.a(this);
				}
				this.OnLayoutLoad(EventArgs.Empty);
				this.c = false;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000024CC File Offset: 0x000006CC
		// (set) Token: 0x0600001D RID: 29 RVA: 0x000024D4 File Offset: 0x000006D4
		[Category("Behavior")]
		[DefaultValue(UnfoldEffect.Slide)]
		[Description("Specifies which effect is used when groups are expanded/collapsed.")]
		public UnfoldEffect UnfoldEffect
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

		// Token: 0x0600001E RID: 30 RVA: 0x000024E0 File Offset: 0x000006E0
		public static string GetButtonBarVersion()
		{
			string localPath = new Uri(typeof(ButtonBar).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000251C File Offset: 0x0000071C
		private void d()
		{
			if (ButtonBar.d)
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
						LicenseManager.CurrentContext = new JNSR();
						LicenseManager.LockContext(ButtonBar.a);
						this.a = (ButtonBarLicenseProvider.a)LicenseManager.Validate(typeof(ButtonBar), this);
						if (this.a != null)
						{
							ButtonBar.d = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(ButtonBar.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (ButtonBarLicenseProvider.a)LicenseManager.Validate(typeof(ButtonBar), this);
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000025E4 File Offset: 0x000007E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ButtonBarLayoutCollection Layouts
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000025EC File Offset: 0x000007EC
		// (set) Token: 0x06000022 RID: 34 RVA: 0x000025F4 File Offset: 0x000007F4
		[DefaultValue(null)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ButtonBarLayout CurrentLayout
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.a() != this)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕ"));
				}
				if (value != null && !value.a())
				{
					throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
				}
				if (this.a != value)
				{
					CancelEventArgs cancelEventArgs = new CancelEventArgs(false);
					this.OnCurrentLayoutChanging(cancelEventArgs);
					if (cancelEventArgs.Cancel)
					{
						return;
					}
					if (this.a != null)
					{
						this.a.a(null);
						this.a.a = false;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.a(this);
					}
					if (this.c)
					{
						return;
					}
					this.e();
				}
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000026A4 File Offset: 0x000008A4
		private void e()
		{
			this.b = this.a;
			ButtonBarLayout buttonBarLayout = null;
			if (this.a != null)
			{
				buttonBarLayout = this.a.a();
			}
			if (buttonBarLayout == null || buttonBarLayout.LayoutString == global::a.a(""))
			{
				this.b(new JanusLayoutReader());
			}
			else
			{
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(buttonBarLayout);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this);
				}
				if (!this.c)
				{
					base.Update();
					this.OnLayoutLoad(EventArgs.Empty);
				}
			}
			this.OnCurrentLayoutChanged(EventArgs.Empty);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002740 File Offset: 0x00000940
		public void LoadLayout(ButtonBarLayout layout)
		{
			if (layout == null || layout.LayoutString == global::a.a(""))
			{
				throw new ArgumentNullException();
			}
			if (!layout.a())
			{
				throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
			}
			layout = layout.a();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(layout);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this);
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000027B0 File Offset: 0x000009B0
		public ButtonBarLayout GetLayout()
		{
			ButtonBarLayout buttonBarLayout = new ButtonBarLayout();
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			this.b(janusLayoutWriter);
			JanusLayoutWriter.StoreInLayout(global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛ"), janusLayoutWriter, buttonBarLayout);
			return buttonBarLayout;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000027E4 File Offset: 0x000009E4
		private void a(JanusLayoutWriter A_1)
		{
			if (this.VisualStyleAreas.a())
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒪᓛᓎᓊᓜ"), this.VisualStyleAreas);
			}
			if (this.BackColor != SystemColors.Control)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.BackColor);
			}
			if (this.ShouldSerializeBlendColor())
			{
				A_1.AddValue(global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), this.d);
			}
			if (this.ShouldSerializeDropLineColor())
			{
				A_1.AddValue(global::a.a("ᒭᓛᓘᓙᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.ShouldSerializeFlatBorderColor())
			{
				A_1.AddValue(global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), this.b);
			}
			if (this.a.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.b.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.b);
			}
			if (this.ShouldSerializeGroupsBackgroundFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᓜᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.ShouldSerializeLargeImageSize())
			{
				A_1.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.b);
			}
			if (this.ShouldSerializeSmallImageSize())
			{
				A_1.AddValue(global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.a);
			}
			if (!this.r)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒭᓛᓊᓐᒰᓛᓘᓞᓙᓜ"), this.r);
			}
			if (this.k != 255)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓙᓑᓊ"), this.k);
			}
			if (this.a != AlphaMode.Opaque)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.a);
			}
			if (this.b != AlphaMode.Empty)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.b);
			}
			if (this.BackgroundImage != null)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), this.BackgroundImage);
			}
			if (this.a != ImageDrawMode.Stretched)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != BorderStyle.Light3D)
			{
				A_1.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != 0f)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), this.a);
			}
			if (this.a != -1)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.b.Length > 0)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒴᓎᓢ"), this.b);
			}
			if (this.c != -1)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.c);
			}
			if (this.d.Length > 0)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒴᓎᓢ"), this.d);
			}
			if (this.b != -1)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.b);
			}
			if (this.c.Length > 0)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒴᓎᓢ"), this.c);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), this.a.Value);
			}
			if (this.DragMode != DragMode.Automatic)
			{
				A_1.AddValue(global::a.a("ᒭᓛᓊᓐᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != DragStyle.DropLine)
			{
				A_1.AddValue(global::a.a("ᒭᓛᓊᓐᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.Font != Control.DefaultFont)
			{
				A_1.AddValue(global::a.a("ᒯᓘᓗᓝ"), this.Font);
			}
			if (this.c != AlphaMode.Empty)
			{
				A_1.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.c);
			}
			if (this.a != GroupAppearance.Light3D)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), this.a);
			}
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᓜ"), this.a);
			}
			if (!this.j)
			{
				A_1.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒰᓛᓘᓞᓙᒿᓒᓜᓒᓋᓕᓎ"), this.j);
			}
			if (this.a != ItemAppearance.PopUp)
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), this.a);
			}
			if (!this.i)
			{
				A_1.AddValue(global::a.a("ᒴᓎᓎᓙᒼᓎᓕᓎᓌᓝᓒᓘᓗ"), this.i);
			}
			if (this.a != ButtonBarOrientation.Vertical)
			{
				A_1.AddValue(global::a.a("ᒸᓛᓒᓎᓗᓝᓊᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != OwnerDrawnArea.None)
			{
				A_1.AddValue(global::a.a("ᒸᓠᓗᓎᓛᒭᓛᓊᓠᓗᒪᓛᓎᓊ"), this.a);
			}
			if (this.a != ScrollLocation.GroupsLevel)
			{
				A_1.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒵᓘᓌᓊᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != SelectionArea.FullItem)
			{
				A_1.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓒᓘᓗᒪᓛᓎᓊ"), this.a);
			}
			if (this.x)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓊᓍᓘᓠᒸᓗᒱᓘᓟᓎᓛ"), this.x);
			}
			if (!this.q)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), this.q);
			}
			if (this.a != ThemedArea.All)
			{
				A_1.AddValue(global::a.a("ᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜ"), this.a);
			}
			if (this.a != VisualStyle.Standard)
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), this.a);
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002DD3 File Offset: 0x00000FD3
		private void a(JanusLayoutReader A_1, string A_2, ButtonBarFormatStyle A_3)
		{
			A_3.Reset();
			A_1.DeserializeObject(A_2, A_3);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002DE4 File Offset: 0x00000FE4
		private void a(JanusLayoutReader A_1)
		{
			this.BackColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.Control);
			this.d = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓛᓘᓙᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Red);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			object propertyValue = JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), typeof(bool), null);
			if (propertyValue != null)
			{
				this.a = new bool?((bool)propertyValue);
			}
			this.b.Reset();
			A_1.DeserializeObject(global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.b);
			PropertyValue propertyValue2 = A_1[global::a.a("ᒲᓝᓎᓖᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.b.FormatStyle);
			}
			propertyValue2 = A_1[global::a.a("ᒱᓘᓟᓎᓛᒲᓝᓎᓖᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.b.HotFormatStyle);
			}
			propertyValue2 = A_1[global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓝᓎᓖᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.b.SelectedFormatStyle);
			}
			this.a.Reset();
			A_1.DeserializeObject(global::a.a("ᒰᓛᓘᓞᓙᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			propertyValue2 = A_1[global::a.a("ᒰᓛᓘᓞᓙᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.a.FormatStyle);
			}
			this.a(A_1, global::a.a("ᒰᓛᓘᓞᓙᓜᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			this.b = (Size)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			A_1.DeserializeObject(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒪᓛᓎᓊᓜ"), this.VisualStyleAreas);
			this.VisualStyle = (VisualStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Standard);
			this.r = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒭᓛᓊᓐᒰᓛᓘᓞᓙᓜ"), typeof(bool), true);
			this.k = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓙᓑᓊ"), typeof(int), 255);
			this.a = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Opaque);
			this.b = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.BackgroundImage = (Image)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (ImageDrawMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), typeof(ImageDrawMode), ImageDrawMode.Stretched);
			this.a = (BorderStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(BorderStyle), BorderStyle.Light3D);
			this.a = (float)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), typeof(float), 0f);
			this.a = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.b = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.c = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.d = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.b = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.c = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (DragMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓛᓊᓐᒶᓘᓍᓎ"), typeof(DragMode), DragMode.Automatic);
			this.a = (DragStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓛᓊᓐᒼᓝᓢᓕᓎ"), typeof(DragStyle), DragStyle.DropLine);
			this.Font = (Font)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓗᓝ"), typeof(Font), Control.DefaultFont);
			this.c = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.a = (GroupAppearance)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓘᓞᓙᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), typeof(GroupAppearance), GroupAppearance.Light3D);
			PropertyValue propertyValue3 = A_1[global::a.a("ᒰᓛᓘᓞᓙᓜ")];
			this.a.Clear();
			this.a = new ButtonBarGroupCollection(this);
			if (propertyValue3 != null)
			{
				propertyValue3.DeserializeObject(this.a);
			}
			this.j = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓎᓊᓍᓎᓛᒰᓛᓘᓞᓙᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.a = (ItemAppearance)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓝᓎᓖᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), typeof(ItemAppearance), ItemAppearance.PopUp);
			this.i = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒴᓎᓎᓙᒼᓎᓕᓎᓌᓝᓒᓘᓗ"), typeof(bool), true);
			this.a = (ButtonBarOrientation)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓛᓒᓎᓗᓝᓊᓝᓒᓘᓗ"), typeof(ButtonBarOrientation), ButtonBarOrientation.Vertical);
			this.a = (OwnerDrawnArea)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓠᓗᓎᓛᒭᓛᓊᓠᓗᒪᓛᓎᓊ"), typeof(OwnerDrawnArea), OwnerDrawnArea.None);
			this.ScrollLocation = (ScrollLocation)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓌᓛᓘᓕᓕᒵᓘᓌᓊᓝᓒᓘᓗ"), typeof(ScrollLocation), ScrollLocation.GroupsLevel);
			this.a = (SelectionArea)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓎᓕᓎᓌᓝᓒᓘᓗᒪᓛᓎᓊ"), typeof(SelectionArea), SelectionArea.FullItem);
			this.x = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓊᓍᓘᓠᒸᓗᒱᓘᓟᓎᓛ"), typeof(bool), false);
			this.q = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), typeof(bool), true);
			this.a = (ThemedArea)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜ"), typeof(ThemedArea), ThemedArea.All);
			this.a(true);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000359B File Offset: 0x0000179B
		internal void b(JanusLayoutWriter A_1)
		{
			this.a(A_1);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000035A4 File Offset: 0x000017A4
		internal void b(JanusLayoutReader A_1)
		{
			this.a(A_1);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000035B0 File Offset: 0x000017B0
		public void LoadLayoutFile(Stream stream)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(stream);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ")];
			if (propertyValue != null)
			{
				this.CurrentLayout = null;
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				this.b(layoutReader);
				this.a.Clear();
				propertyValue = layoutReader[global::a.a("ᒵᓊᓢᓘᓞᓝᓜ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this.a);
				}
				ButtonBarLayout buttonBarLayout = this.a.b();
				if (buttonBarLayout != null)
				{
					this.CurrentLayout = buttonBarLayout;
					return;
				}
				this.CurrentLayout = null;
				this.OnLayoutLoad(EventArgs.Empty);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003644 File Offset: 0x00001844
		public void SaveLayoutFile(Stream stream)
		{
			if (this.a != null)
			{
				this.a.Update();
			}
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒫᓞᓝᓝᓘᓗᒫᓊᓛᒗᒫᓞᓝᓝᓘᓗᒫᓊᓛ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003694 File Offset: 0x00001894
		private void f()
		{
			VisualStyleManager.Office2007DefaultChanged += this.a;
			this.a.Images.Clear();
			Image image = JNSJ.a(JNSF.a());
			Image image2 = JNSJ.a(JNSF.d());
			Image image3 = JNSJ.a(JNSF.b());
			Image image4 = JNSJ.a(JNSF.c());
			if (image != null)
			{
				this.a.Images.Add(image);
			}
			if (image2 != null)
			{
				this.a.Images.Add(image2);
			}
			if (image3 != null)
			{
				this.a.Images.Add(image3);
			}
			if (image4 != null)
			{
				this.a.Images.Add(image4);
			}
			this.a = new ButtonBarVisualStyleAreas(this);
			this.a = new ButtonBarGroupCollection(this);
			this.a = BorderStyle.Light3D;
			this.a = new ButtonBarLayoutCollection(this);
			this.y();
			this.a(true);
			this.a = null;
			this.a = Rectangle.Empty;
			this.a = new JNSN(this, -1, this.a, this.GroupAppearance, this.a, this.FlatBorderColor, this.a);
			this.b = new JNSN(this, 1, this.a, this.GroupAppearance, this.a, this.FlatBorderColor, this.a);
			this.a.a(new EventHandler(this.c));
			this.b.Visible = true;
			this.a.Visible = true;
			this.b.Bounds = Rectangle.Empty;
			this.a.Bounds = Rectangle.Empty;
			this.b.a(new EventHandler(this.d));
			this.b = new ButtonBarFormatStyle(this, PredefinedStyle.GroupBackground);
			this.a = new ButtonBarFormatStyle(this, PredefinedStyle.Groups);
			this.c = new ButtonBarFormatStyle(this, PredefinedStyle.Items);
			this.f = new ButtonBarFormatStyle(this, PredefinedStyle.Hot);
			this.e = new ButtonBarFormatStyle(this, PredefinedStyle.Hot);
			this.d = new ButtonBarFormatStyle(this, PredefinedStyle.Selected);
			this.b = new ButtonBarStateStyles(this, this.c, this.e, this.d);
			this.a = new ButtonBarStateStyles(this, this.a, this.f, null);
			this.b.DisabledFormatStyle.a(PredefinedStyle.Disabled);
			this.b.PressedFormatStyle.a(PredefinedStyle.Pressed);
			this.a.DisabledFormatStyle.a(PredefinedStyle.Disabled);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			this.b.BringToFront();
			this.ScrollLocation = ScrollLocation.ItemsLevel;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003930 File Offset: 0x00001B30
		private void a(object A_1, EventArgs A_2)
		{
			this.H();
			base.Invalidate(true);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003940 File Offset: 0x00001B40
		protected override void Dispose(bool disposing)
		{
			if (this.b && !base.DesignMode)
			{
				this.SaveComponentSettings();
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			this.w();
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000039C0 File Offset: 0x00001BC0
		private void g()
		{
			this.a = new Container();
			this.a = new Timer(this.a);
			this.a = new ImageList(this.a);
			this.a = new TextBox();
			this.a.Tick += this.b;
			this.a.ColorDepth = ColorDepth.Depth8Bit;
			this.a.ImageSize = new Size(15, 15);
			this.a.TransparentColor = Color.Magenta;
			this.a.AutoSize = false;
			this.a.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.a.Location = new Point(230, 17);
			this.a.Multiline = true;
			this.a.Name = global::a.a("ᓝᓡᓝᒻᓎᓗᓊᓖᓎ");
			this.a.Size = new Size(0, 0);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("");
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003AD0 File Offset: 0x00001CD0
		private void b(object A_1, EventArgs A_2)
		{
			if (this.e)
			{
				this.a(null, null);
				if (this.g)
				{
					this.q();
					return;
				}
				if (this.h)
				{
					this.r();
					return;
				}
			}
			else if (this.f && this.a.Enabled)
			{
				this.c = null;
				this.f(null);
				if (!this.k && this.b.Height > 0 && this.b.Width > 0 && this.a == UnfoldEffect.Slide)
				{
					if (!this.s)
					{
						this.e(this.a);
					}
					else
					{
						this.SelectedGroup = this.a;
					}
				}
				else
				{
					this.SelectedGroup = this.a;
				}
				base.Update();
				this.a.Stop();
				this.f = false;
				this.a = null;
				this.h = -1;
				this.a.Stop();
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003BC4 File Offset: 0x00001DC4
		public void SetButtonBarStyle(ButtonBarStyle style)
		{
			if (!Enum.IsDefined(typeof(ButtonBarStyle), style))
			{
				throw new InvalidEnumArgumentException();
			}
			this.c = AlphaMode.Empty;
			this.b = AlphaMode.Empty;
			if (style == ButtonBarStyle.Office2003)
			{
				this.a = VisualStyle.Office2003;
			}
			else if (style == ButtonBarStyle.VS2005)
			{
				this.a = VisualStyle.VS2005;
			}
			else if (style == ButtonBarStyle.Office2007)
			{
				this.a = VisualStyle.Office2007;
			}
			else
			{
				this.a = VisualStyle.Standard;
			}
			switch (style)
			{
			case ButtonBarStyle.OfficeXP:
				this.a(ButtonBarView.LargeIcons, Alignment.Center);
				this.k();
				break;
			case ButtonBarStyle.Office2000:
				this.a(ButtonBarView.LargeIcons, Alignment.Center);
				this.j();
				break;
			case ButtonBarStyle.OutlookExpress:
				this.a(ButtonBarView.LargeIcons, Alignment.Center);
				this.i();
				break;
			case ButtonBarStyle.VisualStudio:
				this.a(ButtonBarView.SmallIcons, Alignment.Near);
				this.h();
				break;
			case ButtonBarStyle.CommonDialog:
				this.a(ButtonBarView.LargeIcons, Alignment.Center);
				this.o();
				break;
			case ButtonBarStyle.Office2003:
				this.a(ButtonBarView.LargeIcons, Alignment.Center);
				this.l();
				break;
			case ButtonBarStyle.VS2005:
				this.a(ButtonBarView.SmallIcons, Alignment.Center);
				this.n();
				break;
			case ButtonBarStyle.Office2007:
				this.a(ButtonBarView.LargeIcons, Alignment.Center);
				this.m();
				break;
			}
			this.b.a(style);
			this.H();
			this.a(true);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003CF0 File Offset: 0x00001EF0
		private void a(ButtonBarView A_1, Alignment A_2)
		{
			this.GroupAppearance = GroupAppearance.Light3D;
			this.HeaderGroupVisible = true;
			this.BorderStyle = BorderStyle.Light3D;
			this.ItemsStateStyles.Reset();
			this.GroupsBackgroundFormatStyle.Reset();
			this.GroupsStateStyles.Reset();
			this.ResetBlendColor();
			this.k = -1;
			this.DragStyle = DragStyle.DropLine;
			foreach (object obj in this.a)
			{
				ButtonBarGroup buttonBarGroup = (ButtonBarGroup)obj;
				buttonBarGroup.View = A_1;
				buttonBarGroup.ImageAlignment = Alignment.Near;
				buttonBarGroup.TextAlignment = A_2;
				buttonBarGroup.e();
				buttonBarGroup.d();
				buttonBarGroup.ResetBackgroundFormatStyle();
				foreach (object obj2 in buttonBarGroup.Items)
				{
					ButtonBarItem buttonBarItem = (ButtonBarItem)obj2;
					buttonBarItem.ImageAlignment = Alignment.Near;
					buttonBarItem.TextAlignment = Alignment.Near;
					buttonBarItem.g();
				}
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003E14 File Offset: 0x00002014
		private void h()
		{
			this.a = DragStyle.InvertedRect;
			this.ScrollLocation = ScrollLocation.GroupsLevel;
			this.KeepSelection = true;
			this.a = ItemAppearance.PopUp;
			this.a = SelectionArea.FullItem;
			this.ItemsStateStyles.SelectedFormatStyle.a(ButtonBarStyle.VisualStudio);
			this.x = false;
			this.a(true);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003E63 File Offset: 0x00002063
		private void i()
		{
			this.ScrollLocation = ScrollLocation.ItemsLevel;
			this.KeepSelection = true;
			this.a = SelectionArea.FullItem;
			this.a = ItemAppearance.PopUp;
			this.x = false;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003E88 File Offset: 0x00002088
		private void j()
		{
			this.ScrollLocation = ScrollLocation.ItemsLevel;
			this.KeepSelection = false;
			this.a = SelectionArea.Image;
			this.a = ItemAppearance.PopUp;
			this.a = ItemAppearance.PopUp;
			this.x = false;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003EB4 File Offset: 0x000020B4
		private void k()
		{
			this.ScrollLocation = ScrollLocation.ItemsLevel;
			this.KeepSelection = false;
			this.a = SelectionArea.Image;
			this.a = ItemAppearance.Flat;
			this.ItemsStateStyles.SelectedFormatStyle.a(ButtonBarStyle.OfficeXP);
			this.ItemsStateStyles.HotFormatStyle.a(ButtonBarStyle.OfficeXP);
			this.ItemsStateStyles.PressedFormatStyle.a(ButtonBarStyle.OfficeXP);
			this.x = true;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003F18 File Offset: 0x00002118
		private void l()
		{
			this.ScrollLocation = ScrollLocation.ItemsLevel;
			this.KeepSelection = true;
			this.a = SelectionArea.Image;
			this.x = true;
			this.a = ItemAppearance.Flat;
			this.ItemsStateStyles.SelectedFormatStyle.a(ButtonBarStyle.Office2003);
			this.ItemsStateStyles.HotFormatStyle.a(ButtonBarStyle.Office2003);
			this.ItemsStateStyles.PressedFormatStyle.a(ButtonBarStyle.Office2003);
			this.GroupsStateStyles.FormatStyle.a(ButtonBarStyle.Office2003);
			this.GroupsStateStyles.HotFormatStyle.a(ButtonBarStyle.Office2003);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003FA0 File Offset: 0x000021A0
		private void m()
		{
			this.ScrollLocation = ScrollLocation.ItemsLevel;
			this.KeepSelection = true;
			this.a = SelectionArea.Image;
			this.x = true;
			this.a = ItemAppearance.Flat;
			this.ItemsStateStyles.SelectedFormatStyle.a(ButtonBarStyle.Office2007);
			this.ItemsStateStyles.HotFormatStyle.a(ButtonBarStyle.Office2007);
			this.ItemsStateStyles.PressedFormatStyle.a(ButtonBarStyle.Office2007);
			this.GroupsStateStyles.FormatStyle.a(ButtonBarStyle.Office2007);
			this.GroupsStateStyles.HotFormatStyle.a(ButtonBarStyle.Office2007);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004028 File Offset: 0x00002228
		private void n()
		{
			this.ScrollLocation = ScrollLocation.ItemsLevel;
			this.KeepSelection = true;
			this.a = SelectionArea.FullItem;
			this.x = true;
			this.a = ItemAppearance.Flat;
			this.ItemsStateStyles.SelectedFormatStyle.a(ButtonBarStyle.VS2005);
			this.ItemsStateStyles.HotFormatStyle.a(ButtonBarStyle.VS2005);
			this.ItemsStateStyles.PressedFormatStyle.a(ButtonBarStyle.VS2005);
			this.GroupsStateStyles.FormatStyle.a(ButtonBarStyle.VS2005);
			this.GroupsStateStyles.HotFormatStyle.a(ButtonBarStyle.VS2005);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000040B0 File Offset: 0x000022B0
		private void o()
		{
			this.HeaderGroupVisible = false;
			this.ScrollLocation = ScrollLocation.ItemsLevel;
			this.KeepSelection = true;
			this.a = SelectionArea.FullItem;
			this.a = ItemAppearance.Flat;
			this.ItemsStateStyles.SelectedFormatStyle.a(ButtonBarStyle.CommonDialog);
			this.ItemsStateStyles.HotFormatStyle.a(ButtonBarStyle.CommonDialog);
			this.ItemsStateStyles.PressedFormatStyle.a(ButtonBarStyle.CommonDialog);
			this.x = true;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600003C RID: 60 RVA: 0x0000411A File Offset: 0x0000231A
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00004122 File Offset: 0x00002322
		[Category("Behavior")]
		[DefaultValue(DragStyle.DropLine)]
		[Description("Specifies how the drop target will be represented in a drag operation.")]
		public DragStyle DragStyle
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
				}
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00004134 File Offset: 0x00002334
		public HitTest HitTest()
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			return this.HitTest(point);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004158 File Offset: 0x00002358
		public HitTest HitTest(int x, int y)
		{
			Point point = new Point(x, y);
			return this.HitTest(point);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004178 File Offset: 0x00002378
		public HitTest HitTest(Point point)
		{
			if (point.Y < this.b.Top || point.Y > this.b.Bottom)
			{
				if (this.b(point.X, point.Y) != null)
				{
					return Janus.Windows.ButtonBar.HitTest.ButtonBarGroup;
				}
			}
			else if (this.a(point.X, point.Y) != null)
			{
				return Janus.Windows.ButtonBar.HitTest.ButtonBarItem;
			}
			return Janus.Windows.ButtonBar.HitTest.None;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000041E0 File Offset: 0x000023E0
		public ButtonBarItem GetItemFromPoint()
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			return this.a(point.X, point.Y);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000420F File Offset: 0x0000240F
		public ButtonBarItem GetItemFromPoint(int x, int y)
		{
			return this.a(x, y);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004219 File Offset: 0x00002419
		public ButtonBarItem GetItemFromPoint(Point point)
		{
			return this.a(point.X, point.Y);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004230 File Offset: 0x00002430
		public ButtonBarGroup GetGroupFromPoint()
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			return this.b(point.X, point.Y);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000425F File Offset: 0x0000245F
		public ButtonBarGroup GetGroupFromPoint(int x, int y)
		{
			return this.b(x, y);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004269 File Offset: 0x00002469
		public ButtonBarGroup GetGroupFromPoint(Point point)
		{
			return this.b(point.X, point.Y);
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000047 RID: 71 RVA: 0x0000427F File Offset: 0x0000247F
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00004287 File Offset: 0x00002487
		[Category("Behavior")]
		[Description("Indicates if the ButtonBarItem appears sunken while its selected.")]
		[DefaultValue(true)]
		public bool KeepSelection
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
					if (this.e != null)
					{
						if (!value)
						{
							this.e.a = ItemState.Normal;
						}
						else
						{
							this.e.a = ItemState.Selected;
						}
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000042C4 File Offset: 0x000024C4
		private void p()
		{
			this.a.g();
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000042EB File Offset: 0x000024EB
		private void c(object A_1, EventArgs A_2)
		{
			this.q();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000042F3 File Offset: 0x000024F3
		private void d(object A_1, EventArgs A_2)
		{
			this.r();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000042FC File Offset: 0x000024FC
		internal void q()
		{
			long num = DateTime.Now.Ticks;
			bool flag = false;
			if (this.a == ButtonBarOrientation.Horizontal)
			{
				flag = true;
			}
			ButtonBarItem buttonBarItem = this.j(this.d);
			if (this.c == null)
			{
				return;
			}
			ButtonBarItem buttonBarItem2 = this.c(this.c.b);
			if (buttonBarItem2 == null)
			{
				return;
			}
			if (this.d.View == ButtonBarView.SmallIcons)
			{
				int height = buttonBarItem2.c().Height;
				int width = buttonBarItem2.c().Width;
				foreach (object obj in this.d.Items)
				{
					ButtonBarItem buttonBarItem3 = (ButtonBarItem)obj;
					if (!flag)
					{
						ButtonBarItem buttonBarItem4 = buttonBarItem3;
						buttonBarItem4.h(buttonBarItem4.i() + height);
					}
					else
					{
						ButtonBarItem buttonBarItem5 = buttonBarItem3;
						buttonBarItem5.g(buttonBarItem5.h() + width);
					}
				}
				base.Invalidate(this.b);
				this.p();
				if (buttonBarItem == null)
				{
					this.b.a(false);
				}
				else if (!flag)
				{
					if (buttonBarItem.c().Bottom > this.b.Bottom && !this.b.c())
					{
						this.b.a(true);
					}
				}
				else if (buttonBarItem.c().Right > this.b.Right && !this.b.c())
				{
					this.b.a(true);
				}
			}
			else
			{
				int num2 = buttonBarItem2.c().Height + buttonBarItem2.b().Height + 10;
				int num3 = buttonBarItem2.c().Width + 25;
				bool flag2 = false;
				if (this.SelectionArea == SelectionArea.FullItem)
				{
					flag2 = true;
					num2 = buttonBarItem2.c().Height;
					num3 -= 25;
				}
				foreach (object obj2 in this.d.Items)
				{
					ButtonBarItem buttonBarItem6 = (ButtonBarItem)obj2;
					if (!flag)
					{
						ButtonBarItem buttonBarItem7 = buttonBarItem6;
						buttonBarItem7.h(buttonBarItem7.i() + num2);
						if (!flag2)
						{
							buttonBarItem6.d(buttonBarItem6.c().Bottom + 2);
						}
						else
						{
							buttonBarItem6.b(buttonBarItem6.c().Y + 5);
							buttonBarItem6.d(buttonBarItem6.a().Bottom + 2);
						}
					}
					else
					{
						ButtonBarItem buttonBarItem8 = buttonBarItem6;
						buttonBarItem8.g(buttonBarItem8.h() + num3);
						if (!flag2)
						{
							ButtonBarItem buttonBarItem9 = buttonBarItem6;
							buttonBarItem9.c(buttonBarItem9.c() + num3);
						}
						else
						{
							ButtonBarItem buttonBarItem10 = buttonBarItem6;
							buttonBarItem10.a(buttonBarItem10.a() + num3);
							buttonBarItem6.c(buttonBarItem6.c().Left);
						}
					}
				}
				base.Invalidate(this.b);
				if (!flag)
				{
					if (buttonBarItem.b().Bottom > this.b.Bottom && !this.b.c())
					{
						this.b.a(true);
					}
				}
				else if (buttonBarItem.b().Right > this.b.Right && !this.b.c())
				{
					this.b.a(true);
				}
			}
			if (!flag || this.d.View == ButtonBarView.LargeIcons)
			{
				this.c = buttonBarItem2;
			}
			else
			{
				this.c = this.a(this.b.Left + 1, this.b.Top + 1);
			}
			if (this.c != null && this.c.Index == 0)
			{
				this.a.a(false);
			}
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000046FC File Offset: 0x000028FC
		internal void r()
		{
			try
			{
				long num = DateTime.Now.Ticks;
				bool flag = false;
				if (this.a == ButtonBarOrientation.Horizontal)
				{
					flag = true;
				}
				ButtonBarItem buttonBarItem = this.j(this.d);
				if (this.c != null)
				{
					ButtonBarItem buttonBarItem2 = this.b(this.c.b);
					if (this.d.View == ButtonBarView.SmallIcons)
					{
						foreach (object obj in this.d.Items)
						{
							ButtonBarItem buttonBarItem3 = (ButtonBarItem)obj;
							if (!flag)
							{
								ButtonBarItem buttonBarItem4 = buttonBarItem3;
								buttonBarItem4.h(buttonBarItem4.i() - this.c.c().Height);
							}
							else
							{
								ButtonBarItem buttonBarItem5 = buttonBarItem3;
								buttonBarItem5.g(buttonBarItem5.h() - this.c.c().Width);
							}
						}
						base.Invalidate(this.b);
						this.p();
						if (this.c.Index < buttonBarItem.b)
						{
							if (!flag)
							{
								this.c = buttonBarItem2;
							}
							else
							{
								this.c = this.a(this.b.Left + 1, this.b.Top + 1);
							}
						}
						if (this.c.Index > 0 && !this.a.c())
						{
							this.a.a(true);
						}
						if (!flag)
						{
							if (buttonBarItem == null || buttonBarItem.c().Bottom < this.b.Bottom)
							{
								this.b.a(false);
							}
						}
						else if (buttonBarItem == null || buttonBarItem.c().Right < this.b.Right)
						{
							this.b.a(false);
						}
					}
					else
					{
						int num2 = this.c.c().Height + this.c.b().Height + 10;
						int num3 = this.c.c().Width + 25;
						bool flag2 = false;
						if (this.SelectionArea == SelectionArea.FullItem)
						{
							flag2 = true;
							num2 = this.c.c().Height;
							num3 -= 25;
						}
						foreach (object obj2 in this.d.Items)
						{
							ButtonBarItem buttonBarItem6 = (ButtonBarItem)obj2;
							if (!flag)
							{
								ButtonBarItem buttonBarItem7 = buttonBarItem6;
								buttonBarItem7.h(buttonBarItem7.i() - num2);
								if (!flag2)
								{
									buttonBarItem6.d(buttonBarItem6.c().Bottom + 2);
								}
								else
								{
									buttonBarItem6.b(buttonBarItem6.c().Y + 5);
									buttonBarItem6.d(buttonBarItem6.a().Bottom + 2);
								}
							}
							else
							{
								ButtonBarItem buttonBarItem8 = buttonBarItem6;
								buttonBarItem8.g(buttonBarItem8.h() - num3);
								if (!flag2)
								{
									ButtonBarItem buttonBarItem9 = buttonBarItem6;
									buttonBarItem9.c(buttonBarItem9.c() - num3);
								}
								else
								{
									buttonBarItem6.c(buttonBarItem6.c().Left);
									ButtonBarItem buttonBarItem10 = buttonBarItem6;
									buttonBarItem10.a(buttonBarItem10.a() - num3);
								}
							}
						}
						base.Invalidate(this.b);
						if (buttonBarItem2 != null && this.c.Index < buttonBarItem2.b)
						{
							this.c = buttonBarItem2;
						}
						if (this.c != null && this.c.Index > 0 && !this.a.c())
						{
							this.a.a(true);
						}
						if (!flag)
						{
							if (buttonBarItem.b().Bottom < this.b.Bottom)
							{
								this.b.a(false);
							}
						}
						else if (buttonBarItem.b().Right < this.b.Right)
						{
							this.b.a(false);
						}
					}
					num = DateTime.Now.Ticks - num;
				}
			}
			catch
			{
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00004B54 File Offset: 0x00002D54
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00004B5C File Offset: 0x00002D5C
		[Category("Appearance")]
		[DefaultValue(null)]
		[Description("The ImageList that contains the Image objects used by the ButtonBarGroup objects and ButtonBarItem objects with small icons.")]
		public ImageList SmallImageList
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
					this.a(false);
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00004B75 File Offset: 0x00002D75
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00004B80 File Offset: 0x00002D80
		[Description("Indicates the location of the scroll buttons in the ButtonBar.")]
		[DefaultValue(ScrollLocation.ItemsLevel)]
		[Category("Behavior")]
		public ScrollLocation ScrollLocation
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
					this.b.a(true);
					this.b.Bounds = Rectangle.Empty;
					this.b.a = value;
					this.a.a(true);
					this.a.Bounds = Rectangle.Empty;
					this.a.a = value;
					this.a(true);
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00004BF4 File Offset: 0x00002DF4
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00004BFC File Offset: 0x00002DFC
		[Description("The ImageList that contains the Image objects to use when displaying ButtonBarItems as large icons in the ButtonBar.")]
		[Category("Appearance")]
		[DefaultValue(null)]
		public ImageList LargeImageList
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
					this.a(false);
				}
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00004C18 File Offset: 0x00002E18
		private Size a(ButtonBarGroup A_1)
		{
			if (this.a != Size.Empty)
			{
				return this.a;
			}
			if (A_1.Icon != null)
			{
				return A_1.Icon.Size;
			}
			if (A_1.Image != null)
			{
				return A_1.Image.Size;
			}
			if (this.b != null)
			{
				return this.b.ImageSize;
			}
			return new Size(16, 16);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00004C84 File Offset: 0x00002E84
		private Size a(ButtonBarItem A_1)
		{
			if (A_1.Group.View == ButtonBarView.LargeIcons)
			{
				if (this.b != Size.Empty)
				{
					return this.b;
				}
				if (A_1.Icon != null)
				{
					return A_1.Icon.Size;
				}
				if (A_1.Image != null)
				{
					return A_1.Image.Size;
				}
				if (this.c != null)
				{
					return this.c.ImageSize;
				}
				return new Size(32, 32);
			}
			else
			{
				if (this.a != Size.Empty)
				{
					return this.a;
				}
				if (A_1.Icon != null)
				{
					return A_1.Icon.Size;
				}
				if (A_1.Image != null)
				{
					return A_1.Image.Size;
				}
				if (this.b != null)
				{
					return this.b.ImageSize;
				}
				return new Size(16, 16);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00004D5C File Offset: 0x00002F5C
		private int a(Graphics A_1, ButtonBarGroup A_2)
		{
			ButtonBarFormatStyle buttonBarFormatStyle = this.h(A_2);
			if ((A_2.a & ItemState.Focus) != ItemState.Normal)
			{
				buttonBarFormatStyle = buttonBarFormatStyle.a(this.f);
			}
			Font font = buttonBarFormatStyle.a(this.Font);
			int num = (int)font.GetHeight(A_1);
			int height = this.a(A_2).Height;
			if (height > num)
			{
				num = height;
			}
			return num + 6;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004DB8 File Offset: 0x00002FB8
		private int a(Graphics A_1, ButtonBarItem A_2, ButtonBarFormatStyle A_3)
		{
			Font font = A_3.a(this.Font);
			int num = (int)font.GetHeight(A_1);
			int height = this.a(A_2).Height;
			if (height > num)
			{
				num = height;
			}
			return num + 6;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004DF4 File Offset: 0x00002FF4
		private void b(Graphics A_1, ButtonBarGroup A_2)
		{
			ButtonBarStateStyles buttonBarStateStyles = this.ItemsStateStyles.a(A_2.ItemsStateStyles);
			ButtonBarFormatStyle formatStyle = buttonBarStateStyles.FormatStyle;
			ButtonBarFormatStyle buttonBarFormatStyle = null;
			JNSI jnsi = new JNSI(!this.UseCompatibleTextRendering);
			jnsi.a(StringAlignment.Center);
			jnsi.b(StringAlignment.Center);
			int num = this.b.Top;
			int num2;
			if (this.c == null || !this.c.Visible)
			{
				this.c = this.i(this.d);
				num2 = this.b.Left;
			}
			else
			{
				num2 = this.c.c().Left;
			}
			if (this.c == null)
			{
				return;
			}
			if (A_2.View == ButtonBarView.LargeIcons)
			{
				jnsi.a(true);
				int num3 = 32;
				int num4 = 32;
				int num5 = (int)formatStyle.a(this.Font).GetHeight(A_1);
				num = (this.b.Height - (num4 + 3 + num5 * 2)) / 2;
				num2 = this.b.Left + 12;
				for (int i = this.c.b; i < A_2.Items.Count; i++)
				{
					ButtonBarItem buttonBarItem = A_2.Items[i];
					if (buttonBarItem.Visible)
					{
						buttonBarFormatStyle = buttonBarStateStyles.a(buttonBarItem.StateStyles).FormatStyle;
						Font a_ = buttonBarFormatStyle.a(this.Font);
						Size size = this.a(buttonBarItem);
						num3 = size.Width;
						num4 = size.Height;
						Rectangle a_2 = new Rectangle(num2, num, num3, num4);
						a_2.Inflate(2, 2);
						buttonBarItem.c(a_2);
						Rectangle a_3 = new Rectangle(a_2.Left - 10, buttonBarItem.c().Bottom, buttonBarItem.c().Width + 20, this.b.Bottom - buttonBarItem.c().Bottom);
						a_3.Height = (int)jnsi.a(A_1, buttonBarItem.Text, a_, a_3.Width).Height + 6;
						buttonBarItem.b(a_3);
						num2 += buttonBarItem.c().Width + 25;
						buttonBarFormatStyle.d();
					}
				}
				if (this.c.b > 0)
				{
					num2 = this.c.b().Left - 5;
					for (int j = this.c.b - 1; j >= 0; j--)
					{
						ButtonBarItem buttonBarItem2 = A_2.Items[j];
						if (buttonBarItem2.Visible)
						{
							Size size = this.a(buttonBarItem2);
							num3 = size.Width + 4;
							num4 = size.Height;
							num2 -= num3 + 20;
							Rectangle a_4 = new Rectangle(num2 + 10, num, num3, num4);
							a_4.Inflate(0, 2);
							buttonBarItem2.c(a_4);
							Rectangle a_5 = new Rectangle(num2, buttonBarItem2.c().Bottom, buttonBarItem2.c().Width + 20, this.b.Bottom - buttonBarItem2.c().Bottom);
							buttonBarItem2.b(a_5);
							num2 = a_4.Left - 15;
						}
					}
				}
			}
			else
			{
				int num6 = 0;
				ArrayList arrayList = new ArrayList();
				for (int k = this.c.b; k < A_2.Items.Count; k++)
				{
					ButtonBarItem buttonBarItem3 = A_2.Items[k];
					if (buttonBarItem3.Visible)
					{
						buttonBarFormatStyle = buttonBarStateStyles.a(buttonBarItem3.StateStyles).FormatStyle;
						int num3 = this.a(buttonBarItem3).Width + 9;
						if (buttonBarItem3.Text.Length > 0)
						{
							Font a_6 = buttonBarFormatStyle.a(this.Font);
							num3 += (int)jnsi.a(A_1, buttonBarItem3.Text, a_6, 0).Width + 3;
						}
						buttonBarItem3.a = 0;
						int num4 = this.a(A_1, buttonBarItem3, buttonBarFormatStyle);
						if (num4 + num > this.b.Bottom)
						{
							num2 += num6;
							num = this.b.Top;
							foreach (object obj in arrayList)
							{
								ButtonBarItem buttonBarItem4 = (ButtonBarItem)obj;
								buttonBarItem4.i(num6);
							}
							num6 = num3;
							arrayList.Clear();
						}
						if (num3 > num6)
						{
							num6 = num3;
						}
						buttonBarItem3.c(new Rectangle(num2, num, num3, num4));
						num += num4;
						arrayList.Add(buttonBarItem3);
						buttonBarFormatStyle.d();
					}
				}
				foreach (object obj2 in arrayList)
				{
					ButtonBarItem buttonBarItem5 = (ButtonBarItem)obj2;
					buttonBarItem5.i(num6);
				}
				arrayList.Clear();
				if (this.c.b > 0)
				{
					num6 = 0;
					num = this.b.Bottom;
					num2 = this.b.Left;
					for (int l = this.c.b - 1; l >= 0; l--)
					{
						ButtonBarItem buttonBarItem6 = A_2.Items[l];
						if (buttonBarItem6.Visible)
						{
							buttonBarFormatStyle = buttonBarStateStyles.a(buttonBarItem6.StateStyles).FormatStyle;
							int num3 = this.a(buttonBarItem6).Width + 9;
							if (buttonBarItem6.Text.Length > 0)
							{
								Font a_7 = buttonBarFormatStyle.a(this.Font);
								num3 += (int)jnsi.a(A_1, buttonBarItem6.Text, a_7, 0).Width + 3;
							}
							if (num3 > num6)
							{
								num6 = num3;
							}
							buttonBarItem6.a = 0;
							int num4 = this.a(A_1, buttonBarItem6, buttonBarFormatStyle);
							num -= num4;
							buttonBarItem6.c(new Rectangle(num2, num, num3, num4));
							arrayList.Add(buttonBarItem6);
							if (num - num4 < this.b.Top)
							{
								num2 -= num6;
								int value = num - this.b.Top;
								foreach (object obj3 in arrayList)
								{
									ButtonBarItem buttonBarItem7 = (ButtonBarItem)obj3;
									buttonBarItem7.i(num6);
									ButtonBarItem buttonBarItem8 = buttonBarItem7;
									buttonBarItem8.g(buttonBarItem8.h() - num6);
									ButtonBarItem buttonBarItem9 = buttonBarItem7;
									buttonBarItem9.h(buttonBarItem9.i() - Math.Abs(value));
								}
								num = this.b.Bottom;
								num6 = 0;
								arrayList.Clear();
							}
							buttonBarFormatStyle.d();
						}
					}
				}
				int value2 = num - this.b.Top;
				foreach (object obj4 in arrayList)
				{
					ButtonBarItem buttonBarItem10 = (ButtonBarItem)obj4;
					buttonBarItem10.i(num6);
					ButtonBarItem buttonBarItem11 = buttonBarItem10;
					buttonBarItem11.g(buttonBarItem11.h() - num6);
					ButtonBarItem buttonBarItem12 = buttonBarItem10;
					buttonBarItem12.h(buttonBarItem12.i() - Math.Abs(value2));
				}
				arrayList.Clear();
			}
			jnsi.c();
			formatStyle.d();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00005590 File Offset: 0x00003790
		private void c(Graphics A_1, ButtonBarGroup A_2)
		{
			ButtonBarStateStyles buttonBarStateStyles = this.ItemsStateStyles.a(A_2.ItemsStateStyles);
			int num = this.b.Top;
			int num2 = this.b.Left;
			if (this.c == null || !this.c.Visible)
			{
				this.c = this.i(this.d);
			}
			int num3;
			if (this.c != null)
			{
				int width = this.c.ImageSize.Width;
				num3 = this.c.ImageSize.Height;
			}
			else
			{
				num3 = 32;
			}
			if (this.c == null)
			{
				return;
			}
			JNSI jnsi = new JNSI(!this.UseCompatibleTextRendering);
			jnsi.a(StringAlignment.Center);
			jnsi.a(true);
			if (this.a == ButtonBarOrientation.Vertical)
			{
				int num4 = this.b.Width;
				for (int i = this.c.b; i < A_2.Items.Count; i++)
				{
					ButtonBarItem buttonBarItem = A_2.Items[i];
					if (buttonBarItem.Visible)
					{
						ButtonBarFormatStyle formatStyle = buttonBarStateStyles.a(buttonBarItem.StateStyles).FormatStyle;
						Size size = this.a(buttonBarItem);
						int width = size.Width;
						num3 = size.Height;
						int num5 = (num4 - width) / 2;
						Font font = formatStyle.a(this.Font);
						Rectangle a_ = new Rectangle(num2, num + num3 + 7, num4, (int)font.GetHeight(A_1));
						a_.Height = (int)jnsi.a(A_1, buttonBarItem.Text, font, a_.Width).Height;
						a_.Width++;
						a_.X = num2 + (num4 - a_.Width) / 2;
						buttonBarItem.b(a_);
						int num6 = buttonBarItem.b().Bottom + 5 - num;
						buttonBarItem.c(new Rectangle(num2, num, num4, num6));
						buttonBarItem.a(new Rectangle(num5, num + 5, width, num3));
						num = buttonBarItem.c().Bottom;
						formatStyle.d();
					}
				}
				if (this.c.b > 0)
				{
					num = this.c.c().Top;
					for (int j = this.c.b - 1; j >= 0; j--)
					{
						ButtonBarItem buttonBarItem2 = A_2.Items[j];
						if (buttonBarItem2.Visible)
						{
							ButtonBarFormatStyle formatStyle = buttonBarStateStyles.a(buttonBarItem2.StateStyles).FormatStyle;
							Size size = this.a(buttonBarItem2);
							int width = size.Width;
							num3 = size.Height;
							int num5 = (num4 - width) / 2;
							Font font2 = formatStyle.a(this.Font);
							Rectangle a_2 = new Rectangle(num2, 0, num4, (int)font2.GetHeight(A_1));
							a_2.Size = jnsi.a(A_1, buttonBarItem2.Text, font2, a_2.Width).ToSize();
							a_2.Width++;
							a_2.X = num2 + (num4 - a_2.Width) / 2;
							buttonBarItem2.b(a_2);
							int num6 = buttonBarItem2.b().Height + num3 + 12;
							num -= num6;
							buttonBarItem2.c(new Rectangle(num2, num, num4, num6));
							buttonBarItem2.a(new Rectangle(num5, num + 5, width, num3));
							buttonBarItem2.d(buttonBarItem2.a().Bottom + 2);
							formatStyle.d();
						}
					}
					return;
				}
			}
			else
			{
				int num6 = this.b.Bottom - this.b.Top;
				ButtonBarFormatStyle formatStyle2 = buttonBarStateStyles.FormatStyle;
				int num7 = (int)formatStyle2.a(this.Font).GetHeight(A_1) * 2;
				formatStyle2.d();
				int num8 = num;
				num8 += (num6 - num3 - num7) / 2;
				for (int k = this.c.b; k < A_2.Items.Count; k++)
				{
					ButtonBarItem buttonBarItem3 = A_2.Items[k];
					if (buttonBarItem3.Visible)
					{
						ButtonBarFormatStyle formatStyle = buttonBarStateStyles.a(buttonBarItem3.StateStyles).FormatStyle;
						Size size = this.a(buttonBarItem3);
						int width = size.Width;
						num3 = size.Height;
						int num4 = width + 24;
						int num5 = (num4 - width) / 2 + num2;
						Font font3 = formatStyle.a(this.Font);
						Rectangle a_3 = new Rectangle(num2, num8 + num3 + 4, num4, (int)font3.GetHeight(A_1));
						a_3.Height = (int)jnsi.a(A_1, buttonBarItem3.Text, font3, a_3.Width).Height;
						buttonBarItem3.b(a_3);
						buttonBarItem3.c(new Rectangle(num2, num, num4, num6));
						buttonBarItem3.a(new Rectangle(num5, num8, width, num3));
						num2 = buttonBarItem3.c().Right;
						formatStyle.d();
					}
				}
				if (this.c.b > 0)
				{
					num2 = this.c.c().Left;
					for (int l = this.c.b - 1; l >= 0; l--)
					{
						ButtonBarItem buttonBarItem4 = A_2.Items[l];
						if (buttonBarItem4.Visible)
						{
							ButtonBarFormatStyle formatStyle = buttonBarStateStyles.a(buttonBarItem4.StateStyles).FormatStyle;
							Size size = this.a(buttonBarItem4);
							int width = size.Width;
							num3 = size.Height;
							int num4 = width + 24;
							num2 -= num4;
							int num5 = (num4 - width) / 2 + num2;
							Font font4 = formatStyle.a(this.Font);
							Rectangle a_4 = new Rectangle(num2, num8 + num3 + 4, num4, (int)font4.GetHeight(A_1));
							a_4.Height = (int)jnsi.a(A_1, buttonBarItem4.Text, font4, a_4.Width).Height;
							buttonBarItem4.b(a_4);
							buttonBarItem4.c(new Rectangle(num2, num, num4, num6));
							buttonBarItem4.a(new Rectangle(num5, num8, width, num3));
							formatStyle.d();
						}
					}
				}
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005BD0 File Offset: 0x00003DD0
		private void d(Graphics A_1, ButtonBarGroup A_2)
		{
			if (A_2 == null || A_2.Container)
			{
				return;
			}
			if (A_2.Items.Count > 0 && A_2.Visible)
			{
				if (A_2.View == ButtonBarView.LargeIcons && this.a == SelectionArea.FullItem)
				{
					this.c(A_1, A_2);
					return;
				}
				if (this.Orientation == ButtonBarOrientation.Horizontal)
				{
					this.b(A_1, A_2);
					return;
				}
				int num;
				if (this.c == null || !this.c.Visible)
				{
					this.c = this.i(this.d);
					num = this.b.Top;
				}
				else
				{
					num = this.c.c().Top;
				}
				if (this.c == null)
				{
					return;
				}
				ButtonBarStateStyles buttonBarStateStyles = this.ItemsStateStyles.a(A_2.ItemsStateStyles);
				if (A_2.View == ButtonBarView.SmallIcons)
				{
					JNSI jnsi = new JNSI(!this.UseCompatibleTextRendering);
					for (int i = this.c.b; i < A_2.Items.Count; i++)
					{
						ButtonBarItem buttonBarItem = A_2.Items[i];
						if (buttonBarItem.Visible)
						{
							ButtonBarFormatStyle formatStyle = buttonBarStateStyles.a(buttonBarItem.StateStyles).FormatStyle;
							int num2 = this.a(buttonBarItem).Width + 9;
							if (buttonBarItem.Text.Length > 0)
							{
								Font a_ = formatStyle.a(this.Font);
								num2 += (int)jnsi.a(A_1, buttonBarItem.Text, a_, 0).Width + 3;
							}
							buttonBarItem.a = num2;
							int num3 = this.a(A_1, buttonBarItem, formatStyle);
							buttonBarItem.c(new Rectangle(this.b.Left, num, this.b.Width, num3));
							num += num3;
							formatStyle.d();
						}
					}
					if (this.c.b > 0)
					{
						num = this.c.c().Top;
						for (int j = this.c.b - 1; j >= 0; j--)
						{
							ButtonBarItem buttonBarItem2 = A_2.Items[j];
							if (buttonBarItem2.Visible)
							{
								ButtonBarFormatStyle formatStyle = buttonBarStateStyles.a(buttonBarItem2.StateStyles).FormatStyle;
								int num4 = this.a(buttonBarItem2).Width + 9;
								if (buttonBarItem2.Text.Length > 0)
								{
									Font a_2 = formatStyle.a(this.Font);
									num4 += (int)jnsi.a(A_1, buttonBarItem2.Text, a_2, 0).Width + 3;
								}
								buttonBarItem2.a = num4;
								int num5 = this.a(A_1, buttonBarItem2, formatStyle);
								num -= num5;
								buttonBarItem2.c(new Rectangle(this.b.Left, num, this.b.Width, num5));
								formatStyle.d();
							}
						}
						jnsi.c();
						return;
					}
				}
				else if (A_2.View == ButtonBarView.LargeIcons)
				{
					int num6;
					if (this.c != null)
					{
						num6 = this.c.ImageSize.Width;
						int height = this.c.ImageSize.Height;
					}
					else
					{
						num6 = 32;
					}
					int num7 = (this.a.Width - num6) / 2;
					if (num == this.b.Top)
					{
						num += 10;
					}
					else
					{
						num += 2;
					}
					JNSI jnsi2 = new JNSI(!this.UseCompatibleTextRendering);
					jnsi2.a(StringAlignment.Center);
					jnsi2.a(true);
					Size size = Size.Empty;
					for (int k = this.c.b; k < A_2.Items.Count; k++)
					{
						ButtonBarItem buttonBarItem3 = A_2.Items[k];
						if (buttonBarItem3.Visible)
						{
							ButtonBarFormatStyle formatStyle = buttonBarStateStyles.a(buttonBarItem3.StateStyles).FormatStyle;
							size = this.a(buttonBarItem3);
							num6 = size.Width;
							int height = size.Height;
							num7 = (this.a.Width - num6) / 2;
							Rectangle a_3 = new Rectangle(num7, num, num6, height);
							a_3.Inflate(2, 2);
							buttonBarItem3.c(a_3);
							Font font = formatStyle.a(this.Font);
							Rectangle a_4 = new Rectangle(0, buttonBarItem3.c().Bottom + 5, this.b.Width, (int)font.GetHeight(A_1));
							a_4.Size = jnsi2.a(A_1, buttonBarItem3.Text, font, a_4.Width).ToSize();
							a_4.X = this.b.Left + (this.b.Width - a_4.Width) / 2;
							a_4.Inflate(3, 3);
							buttonBarItem3.b(a_4);
							num = buttonBarItem3.b().Bottom + 10;
							formatStyle.d();
						}
					}
					if (this.c.b > 0)
					{
						num = this.c.c().Top;
						for (int l = this.c.b - 1; l >= 0; l--)
						{
							ButtonBarItem buttonBarItem4 = A_2.Items[l];
							if (buttonBarItem4.Visible)
							{
								ButtonBarFormatStyle formatStyle = buttonBarStateStyles.a(buttonBarItem4.StateStyles).FormatStyle;
								size = this.a(buttonBarItem4);
								num6 = size.Width;
								int height = size.Height;
								num7 = (this.a.Width - num6) / 2;
								Rectangle a_5 = new Rectangle(num7, num, num6, height);
								a_5.Inflate(2, 2);
								buttonBarItem4.c(a_5);
								Font font2 = formatStyle.a(this.Font);
								Rectangle a_6 = new Rectangle(0, buttonBarItem4.c().Bottom + 5, this.b.Width, (int)font2.GetHeight(A_1));
								a_6.Size = jnsi2.a(A_1, buttonBarItem4.Text, font2, a_6.Width).ToSize();
								a_6.X = this.b.Left + (this.b.Width - a_6.Width) / 2;
								a_6.Inflate(3, 3);
								buttonBarItem4.b(a_6);
								num -= buttonBarItem4.b().Height + buttonBarItem4.c().Height + 10;
								buttonBarItem4.h(num);
								buttonBarItem4.d(buttonBarItem4.c().Bottom);
								formatStyle.d();
							}
						}
					}
				}
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00006264 File Offset: 0x00004464
		private void a(Graphics A_1)
		{
			int top = this.a.Top;
			int num = this.a.Right;
			int height = this.a.Height;
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				ButtonBarGroup buttonBarGroup = this.a[i];
				if (buttonBarGroup.Selected)
				{
					break;
				}
				if (buttonBarGroup.Visible)
				{
					int num2 = this.a(A_1, buttonBarGroup);
					num -= num2;
					Rectangle a_ = new Rectangle(num, top, num2, height);
					buttonBarGroup.a(a_);
					if (buttonBarGroup.Container)
					{
						this.k = true;
						if (buttonBarGroup.ContainerControl == null)
						{
							this.f(buttonBarGroup);
						}
						ButtonBarContainerControl containerControl = buttonBarGroup.ContainerControl;
						if (containerControl.a == null)
						{
							containerControl.a = this;
							containerControl.a = buttonBarGroup;
						}
						containerControl.Visible = false;
					}
				}
				else
				{
					if (buttonBarGroup.ContainerControl != null)
					{
						buttonBarGroup.ContainerControl.Visible = false;
					}
					buttonBarGroup.a(Rectangle.Empty);
				}
			}
			this.b.Width = num - this.b.Left;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00006388 File Offset: 0x00004588
		private void b(Graphics A_1)
		{
			int num = this.a.Bottom;
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				ButtonBarGroup buttonBarGroup = this.a[i];
				if (buttonBarGroup.Selected)
				{
					break;
				}
				if (buttonBarGroup.Visible)
				{
					int num2 = this.a(A_1, this.a[i]);
					num -= num2;
					Rectangle a_ = new Rectangle(this.a.Left, num, this.a.Width, num2);
					this.a[i].a(a_);
					if (buttonBarGroup.Container)
					{
						this.k = true;
						if (buttonBarGroup.ContainerControl == null)
						{
							this.f(buttonBarGroup);
						}
						ButtonBarContainerControl containerControl = buttonBarGroup.ContainerControl;
						if (containerControl.a == null)
						{
							containerControl.a = this;
							containerControl.a = buttonBarGroup;
						}
						containerControl.Visible = false;
					}
				}
				else
				{
					if (buttonBarGroup.ContainerControl != null)
					{
						buttonBarGroup.ContainerControl.Visible = false;
					}
					this.a[i].a(Rectangle.Empty);
				}
			}
			this.b.Height = num - this.b.Top;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000064B9 File Offset: 0x000046B9
		// (set) Token: 0x0600005E RID: 94 RVA: 0x000064C1 File Offset: 0x000046C1
		[Description("Gets or sets a value indicating whether the header of the groups are visible.")]
		[Category("Appearance")]
		[DefaultValue(true)]
		public bool HeaderGroupVisible
		{
			get
			{
				return this.j;
			}
			set
			{
				if (this.j != value)
				{
					this.j = value;
					this.a(true);
				}
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000064DC File Offset: 0x000046DC
		private void c(Graphics A_1)
		{
			int num = this.a.Left;
			int top = this.a.Top;
			int height = this.a.Height;
			int horizontalScrollBarArrowWidth = SystemInformation.HorizontalScrollBarArrowWidth;
			int horizontalScrollBarHeight = SystemInformation.HorizontalScrollBarHeight;
			if (this.j && this.d != null)
			{
				using (IEnumerator enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						ButtonBarGroup buttonBarGroup = (ButtonBarGroup)obj;
						if (buttonBarGroup.Visible)
						{
							int num2 = this.a(A_1, buttonBarGroup);
							Rectangle a_ = new Rectangle(num, top, num2, height);
							buttonBarGroup.a(a_);
							if (buttonBarGroup.Container)
							{
								this.k = true;
								if (buttonBarGroup.ContainerControl == null)
								{
									this.f(buttonBarGroup);
								}
								ButtonBarContainerControl containerControl = buttonBarGroup.ContainerControl;
								if (containerControl.a == null)
								{
									containerControl.a = this;
									containerControl.a = buttonBarGroup;
								}
								containerControl.Visible = false;
							}
							if (buttonBarGroup.Selected && buttonBarGroup.a != this.a.Count - 1)
							{
								this.b.X = buttonBarGroup.Bounds.Right;
								this.b.Height = this.a.Height;
								this.b.Y = top;
								this.a(A_1);
								break;
							}
							num += num2;
						}
						else
						{
							if (buttonBarGroup.ContainerControl != null)
							{
								buttonBarGroup.ContainerControl.Visible = false;
							}
							buttonBarGroup.a(Rectangle.Empty);
						}
					}
					goto IL_350;
				}
				goto IL_193;
				IL_350:
				if (this.a == ScrollLocation.GroupsLevel)
				{
					Rectangle bounds = this.d.Bounds;
					int width = this.d.Bounds.Width;
					bounds.Height -= width;
					bounds.Y += width;
					this.d.a(bounds);
					this.a.Location = new Point(this.d.Bounds.Left, this.a.Top);
					this.a.Size = new Size(width, width);
					ButtonBarGroup buttonBarGroup2 = this.s();
					if (this.d == buttonBarGroup2)
					{
						this.y = true;
						this.b.X = this.d.Bounds.Right;
						this.b.Width = this.a.Right - this.b.X - width;
						this.b.Y = top;
						this.b.Height = this.a.Height;
						this.b.Location = new Point(this.b.Right, this.a.Top);
						this.b.Size = new Size(width, width);
					}
					else
					{
						bounds = buttonBarGroup2.Bounds;
						width = buttonBarGroup2.Bounds.Width;
						bounds.Y += width;
						bounds.Height -= width;
						buttonBarGroup2.a(bounds);
						this.b.Location = new Point(buttonBarGroup2.Bounds.Left, this.a.Top);
						this.b.Size = new Size(width, width);
					}
				}
				else
				{
					if (this.d.a == this.a.Count - 1)
					{
						this.b.X = this.d.Bounds.Right;
						this.b.Width = this.a.Width - this.b.X;
						this.b.Y = this.a.Top;
						this.b.Height = this.a.Height;
					}
					this.a.Location = new Point(this.b.Left + 5, this.b.Top + 6);
					this.a.Size = new Size(horizontalScrollBarArrowWidth, horizontalScrollBarHeight);
					this.b.Location = new Point(this.b.Right - (horizontalScrollBarArrowWidth + 5), this.b.Top + 6);
					this.b.Size = new Size(horizontalScrollBarArrowWidth, horizontalScrollBarHeight);
				}
				if (this.d != null && this.d.d && this.d.ContainerControl != null)
				{
					this.d.ContainerControl.Bounds = this.b;
					this.d.ContainerControl.Visible = true;
				}
				this.u();
				return;
			}
			IL_193:
			this.b = this.a;
			foreach (object obj2 in this.a)
			{
				ButtonBarGroup buttonBarGroup3 = (ButtonBarGroup)obj2;
				buttonBarGroup3.a(Rectangle.Empty);
				if (buttonBarGroup3.Container)
				{
					this.k = true;
					if (buttonBarGroup3.ContainerControl != null)
					{
						buttonBarGroup3.ContainerControl.Visible = false;
					}
					buttonBarGroup3.a(Rectangle.Empty);
				}
			}
			if (this.a == ScrollLocation.GroupsLevel)
			{
				this.a.Location = new Point(this.b.Left, top);
				this.a.Size = new Size(horizontalScrollBarArrowWidth, horizontalScrollBarHeight);
				this.b.Location = new Point(this.b.Right - horizontalScrollBarArrowWidth, top);
				this.b.Size = new Size(horizontalScrollBarArrowWidth, horizontalScrollBarHeight);
			}
			else
			{
				this.a.Location = new Point(this.b.Left + 5, this.b.Top + 6);
				this.a.Size = new Size(horizontalScrollBarArrowWidth, horizontalScrollBarHeight);
				this.b.Location = new Point(this.b.Right - (horizontalScrollBarArrowWidth + 5), this.b.Top + 6);
				this.b.Size = new Size(horizontalScrollBarArrowWidth, horizontalScrollBarHeight);
			}
			if (this.d != null && this.d.d && this.d.ContainerControl != null)
			{
				this.d.ContainerControl.Bounds = this.b;
				this.d.ContainerControl.Visible = true;
			}
			this.u();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00006BA8 File Offset: 0x00004DA8
		internal void a(ButtonBarGroup A_1, bool A_2)
		{
			if (!A_2 && A_1 == this.d)
			{
				ButtonBarGroup buttonBarGroup = this.s();
				if (this.d == buttonBarGroup)
				{
					buttonBarGroup = this.t();
				}
				this.SelectedGroup = buttonBarGroup;
			}
			else if (A_2 && this.d == null)
			{
				this.SelectedGroup = A_1;
			}
			this.a(true);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00006BFC File Offset: 0x00004DFC
		private ButtonBarGroup s()
		{
			for (int i = this.d.a + 1; i < this.a.Count; i++)
			{
				if (this.a[i].Visible)
				{
					return this.a[i];
				}
			}
			if (this.d != null)
			{
				return this.d;
			}
			return null;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006C5C File Offset: 0x00004E5C
		private ButtonBarGroup t()
		{
			for (int i = this.d.a - 1; i >= 0; i--)
			{
				if (this.a[i].Visible)
				{
					return this.a[i];
				}
			}
			return this.d;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00006CA8 File Offset: 0x00004EA8
		private void u()
		{
			VisualStyle a_ = this.c(ThemedArea.ScrollButton);
			if (this.a == ButtonBarOrientation.Vertical)
			{
				if (this.a == ScrollLocation.GroupsLevel && (this.a == GroupAppearance.Flat || this.a == GroupAppearance.PopUp || JNSJ.a(a_)))
				{
					BorderFlags borderFlags = BorderFlags.Bottom;
					if (this.C() == BorderStyle.None && this.a.Bounds.Top == this.a.Top)
					{
						borderFlags |= BorderFlags.Top;
					}
					if (this.C() != BorderStyle.Flat)
					{
						borderFlags |= BorderFlags.Right;
					}
					if (!this.j || this.a.Count == 0)
					{
						borderFlags |= BorderFlags.Left;
					}
					this.a.a = borderFlags;
					borderFlags = BorderFlags.Top;
					if (this.C() != BorderStyle.Flat)
					{
						borderFlags |= BorderFlags.Right;
					}
					if (this.b.Bounds.Bottom != this.a.Bottom)
					{
						borderFlags |= BorderFlags.Bottom;
					}
					else if (this.C() != BorderStyle.Flat)
					{
						borderFlags |= BorderFlags.Bottom;
					}
					if (!this.j || this.a.Count == 0)
					{
						borderFlags |= BorderFlags.Left;
					}
					else
					{
						ButtonBarGroup buttonBarGroup = this.s();
						if (this.d == buttonBarGroup)
						{
							borderFlags |= BorderFlags.Left;
						}
					}
					this.b.a = borderFlags;
					return;
				}
				this.b.a = BorderFlags.All;
				this.a.a = BorderFlags.All;
				return;
			}
			else
			{
				if (this.a == ScrollLocation.GroupsLevel && (this.a == GroupAppearance.Flat || this.a == GroupAppearance.PopUp || JNSJ.a(a_)))
				{
					BorderFlags borderFlags2 = BorderFlags.Right;
					if (this.C() == BorderStyle.None && this.a.Bounds.Left == this.a.Left)
					{
						borderFlags2 |= BorderFlags.Left;
					}
					if (this.C() != BorderStyle.Flat)
					{
						borderFlags2 |= BorderFlags.Top;
					}
					borderFlags2 |= BorderFlags.Bottom;
					this.a.a = borderFlags2;
					borderFlags2 = BorderFlags.Left;
					if (this.C() != BorderStyle.Flat)
					{
						borderFlags2 |= BorderFlags.Top;
					}
					if (this.b.Bounds.Right != this.a.Right)
					{
						borderFlags2 |= BorderFlags.Right;
					}
					else if (this.C() != BorderStyle.Flat)
					{
						borderFlags2 |= BorderFlags.Right;
					}
					borderFlags2 |= BorderFlags.Bottom;
					this.b.a = borderFlags2;
					return;
				}
				this.b.a = BorderFlags.All;
				this.a.a = BorderFlags.All;
				return;
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00006ED0 File Offset: 0x000050D0
		private void d(Graphics A_1)
		{
			try
			{
				long num = DateTime.Now.Ticks;
				this.y = false;
				int num2 = this.a.Top;
				this.k = false;
				if (this.Orientation == ButtonBarOrientation.Horizontal)
				{
					this.c(A_1);
				}
				else
				{
					int verticalScrollBarArrowHeight = SystemInformation.VerticalScrollBarArrowHeight;
					int verticalScrollBarWidth = SystemInformation.VerticalScrollBarWidth;
					if (this.j && this.d != null)
					{
						using (IEnumerator enumerator = this.a.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								ButtonBarGroup buttonBarGroup = (ButtonBarGroup)obj;
								if (buttonBarGroup.Visible)
								{
									int num3 = this.a(A_1, buttonBarGroup);
									Rectangle a_ = new Rectangle(this.a.Left, num2, this.a.Width, num3);
									buttonBarGroup.a(a_);
									if (buttonBarGroup.Container)
									{
										this.k = true;
										if (buttonBarGroup.ContainerControl == null)
										{
											this.f(buttonBarGroup);
										}
										ButtonBarContainerControl containerControl = buttonBarGroup.ContainerControl;
										if (containerControl.a == null)
										{
											containerControl.a = this;
											containerControl.a = buttonBarGroup;
										}
										containerControl.Visible = false;
									}
									if (buttonBarGroup.Selected && buttonBarGroup.Index != this.a.Count - 1)
									{
										this.b.X = this.a.Left;
										this.b.Width = this.a.Width;
										this.b.Y = buttonBarGroup.Bounds.Bottom;
										this.b(A_1);
										num2 += num3;
										break;
									}
									num2 += num3;
								}
								else
								{
									if (buttonBarGroup.d && buttonBarGroup.ContainerControl != null)
									{
										buttonBarGroup.ContainerControl.Visible = false;
									}
									buttonBarGroup.a(Rectangle.Empty);
								}
							}
							goto IL_3AA;
						}
						goto IL_1D8;
						IL_3AA:
						if (this.a == ScrollLocation.GroupsLevel)
						{
							Rectangle bounds = this.d.Bounds;
							int height = bounds.Height;
							bounds.Width -= height;
							this.d.a(bounds);
							this.a.Location = new Point(this.d.Bounds.Right, this.d.Bounds.Top);
							this.a.Size = new Size(height, height);
							ButtonBarGroup buttonBarGroup2 = this.s();
							if (this.d == buttonBarGroup2)
							{
								this.y = true;
								this.b.X = this.a.Left;
								this.b.Width = this.a.Width;
								this.b.Y = this.d.Bounds.Bottom;
								this.b.Height = this.a.Bottom - this.b.Top - height;
								this.b.Location = new Point(this.a.Left, this.b.Bottom);
								this.b.Size = new Size(height, height);
							}
							else
							{
								bounds = buttonBarGroup2.Bounds;
								height = bounds.Height;
								bounds.Width -= height;
								buttonBarGroup2.a(bounds);
								this.b.Location = new Point(buttonBarGroup2.Bounds.Right, this.b.Bottom);
								this.b.Size = new Size(height, height);
							}
						}
						else
						{
							ButtonBarGroup buttonBarGroup3 = this.s();
							if (this.d == buttonBarGroup3)
							{
								this.b.X = this.a.Left;
								this.b.Width = this.a.Width;
								this.b.Y = num2;
								this.b.Height = this.a.Bottom - this.b.Top;
							}
							this.a.Location = new Point(this.b.Right - (verticalScrollBarWidth + 5), this.b.Top + 6);
							this.a.Size = new Size(verticalScrollBarWidth, verticalScrollBarArrowHeight);
							this.b.Location = new Point(this.b.Right - (verticalScrollBarWidth + 5), this.b.Bottom - (verticalScrollBarArrowHeight + 5));
							this.b.Size = new Size(verticalScrollBarWidth, verticalScrollBarArrowHeight);
						}
						if (this.d != null && this.d.d && this.d.ContainerControl != null)
						{
							this.d.ContainerControl.Bounds = this.b;
							this.d.ContainerControl.Visible = true;
						}
						this.u();
						num = DateTime.Now.Ticks - num;
						return;
					}
					IL_1D8:
					this.b = this.a;
					foreach (object obj2 in this.a)
					{
						ButtonBarGroup buttonBarGroup4 = (ButtonBarGroup)obj2;
						buttonBarGroup4.a(Rectangle.Empty);
						if (buttonBarGroup4.d && buttonBarGroup4.ContainerControl != null)
						{
							buttonBarGroup4.ContainerControl.Visible = false;
						}
						buttonBarGroup4.a(Rectangle.Empty);
					}
					if (this.a == ScrollLocation.GroupsLevel)
					{
						this.a.Location = new Point(this.b.Right - verticalScrollBarWidth, this.b.Top);
						this.a.Size = new Size(verticalScrollBarWidth, verticalScrollBarArrowHeight);
						this.b.Location = new Point(this.b.Right - verticalScrollBarWidth, this.b.Bottom - verticalScrollBarArrowHeight);
						this.b.Size = new Size(verticalScrollBarWidth, verticalScrollBarArrowHeight);
					}
					else
					{
						this.a.Location = new Point(this.b.Right - (verticalScrollBarWidth + 5), this.b.Top + 6);
						this.a.Size = new Size(verticalScrollBarWidth, verticalScrollBarArrowHeight);
						this.b.Location = new Point(this.b.Right - (verticalScrollBarWidth + 5), this.b.Bottom - (verticalScrollBarArrowHeight + 5));
						this.b.Size = new Size(verticalScrollBarWidth, verticalScrollBarArrowHeight);
					}
					this.u();
					if (this.d != null && this.d.d && this.d.ContainerControl != null)
					{
						this.d.ContainerControl.Bounds = this.b;
						this.d.ContainerControl.Visible = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000075E8 File Offset: 0x000057E8
		private ButtonBarItem a(int A_1, int A_2)
		{
			if (this.d == null)
			{
				return null;
			}
			if (this.b.Contains(A_1, A_2))
			{
				foreach (object obj in this.d.Items)
				{
					ButtonBarItem buttonBarItem = (ButtonBarItem)obj;
					if (buttonBarItem.c().Contains(A_1, A_2))
					{
						return buttonBarItem;
					}
					if (this.d.View == ButtonBarView.LargeIcons)
					{
						Rectangle rectangle = buttonBarItem.b();
						rectangle.Inflate(0, 2);
						if (rectangle.Contains(A_1, A_2))
						{
							return buttonBarItem;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000076A8 File Offset: 0x000058A8
		private ButtonBarGroup b(int A_1, int A_2)
		{
			foreach (object obj in this.a)
			{
				ButtonBarGroup buttonBarGroup = (ButtonBarGroup)obj;
				if (buttonBarGroup.Bounds.Contains(A_1, A_2))
				{
					return buttonBarGroup;
				}
			}
			return null;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00007718 File Offset: 0x00005918
		protected override void OnParentVisibleChanged(EventArgs e)
		{
			base.OnParentVisibleChanged(e);
			this.w();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00007728 File Offset: 0x00005928
		protected override void OnDragDrop(DragEventArgs e)
		{
			if (this.n || (this.d.Container && this.b != null))
			{
				base.OnDragDrop(e);
				return;
			}
			if (this.a == DragMode.AutomaticNoMove)
			{
				base.OnDragDrop(e);
				return;
			}
			Point pt = new Point(e.X, e.Y);
			pt = base.PointToClient(pt);
			bool flag = true;
			if (this.DragStyle == DragStyle.InvertedRect)
			{
				flag = false;
			}
			if (this.a == ButtonBarOrientation.Horizontal && this.d.View == ButtonBarView.SmallIcons && this.c != null)
			{
				flag = false;
				if (this.b.b < this.c.b)
				{
					this.c = this.b(this.c.b);
				}
			}
			if (this.b != null)
			{
				this.a(null, null);
				ButtonBarItem buttonBarItem = this.j(this.d);
				if (this.b.Contains(pt))
				{
					ButtonBarItem buttonBarItem2 = this.a(pt.X, pt.Y);
					if (buttonBarItem2 == this.b)
					{
						base.OnDragDrop(e);
						return;
					}
					if (buttonBarItem2 != null)
					{
						int num = this.b.b;
						int index = this.c.b;
						int num2 = buttonBarItem2.b;
						ButtonBarGroup buttonBarGroup = this.b.a.a();
						if (num2 > num && flag && buttonBarItem2.a.a() == buttonBarGroup)
						{
							num2--;
						}
						buttonBarGroup.Items.Remove(this.b);
						if (buttonBarGroup == this.d)
						{
							if (buttonBarItem2 == buttonBarItem && flag)
							{
								if (!this.m)
								{
									this.d.Items.Insert(num2, this.b);
								}
								else
								{
									this.d.Items.Insert(num2 + 1, this.b);
								}
							}
							else
							{
								this.d.Items.Insert(num2, this.b);
							}
							if (buttonBarItem2 == this.c)
							{
								this.c = this.b;
								if (this.a == ButtonBarOrientation.Vertical)
								{
									this.c.h(buttonBarItem2.c().Top);
								}
								else
								{
									this.c.g(buttonBarItem2.c().Left);
								}
							}
							else if (this.b == this.c)
							{
								this.c = this.d.Items[index];
								if (this.a == ButtonBarOrientation.Vertical)
								{
									this.c.h(this.b.c().Top);
								}
								else
								{
									this.c.g(this.b.c().Left);
								}
							}
						}
						else
						{
							if (buttonBarItem2.b == buttonBarItem.b && this.m)
							{
								this.d.Items.Insert(num2 + 1, this.b);
								this.m = false;
							}
							else
							{
								this.d.Items.Insert(num2, this.b);
							}
							if (buttonBarItem2 == this.c)
							{
								this.c = this.d.Items[index];
								if (this.a == ButtonBarOrientation.Vertical)
								{
									this.c.h(buttonBarItem2.c().Top);
								}
								else
								{
									this.c.g(buttonBarItem2.c().Left);
								}
							}
						}
					}
					else
					{
						this.c = null;
						ButtonBarGroup buttonBarGroup2 = this.b.a.a();
						buttonBarGroup2.Items.Remove(this.b);
						this.d.Items.Add(this.b);
					}
					if (this.h != -1)
					{
						this.e(null, null);
					}
				}
			}
			else if (this.c != null)
			{
				ButtonBarGroup buttonBarGroup3 = this.b(pt.X, pt.Y);
				if (buttonBarGroup3 != null)
				{
					bool flag2 = false;
					int index2 = buttonBarGroup3.a;
					if (this.c.Selected)
					{
						flag2 = true;
					}
					this.a.a = false;
					this.a.Remove(this.c);
					this.a.Insert(index2, this.c);
					this.a.a = true;
					if (flag2)
					{
						this.c.Selected = true;
					}
					this.c = null;
				}
			}
			base.OnDragDrop(e);
			base.Invalidate();
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00007B91 File Offset: 0x00005D91
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00007B99 File Offset: 0x00005D99
		[Category("Appearance")]
		[Editor(typeof(SmallImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[Description("Specifies the default index value of the image displayed in the groups.")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		public int DefaultGroupImageIndex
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
					this.a(false);
				}
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00007BC2 File Offset: 0x00005DC2
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00007BCA File Offset: 0x00005DCA
		[DefaultValue("")]
		[Editor(typeof(SmallImageKeyEditor), typeof(UITypeEditor))]
		[Description("Specifies the default key accessor for the image in the ImageList  displayed in the groups.")]
		[Category("Appearance")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		public string DefaultGroupImageKey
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
					this.a(false);
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00007BFE File Offset: 0x00005DFE
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00007C06 File Offset: 0x00005E06
		[Category("Appearance")]
		[Description("Specifies the default image list index value of the image displayed by the items when thy are in small icons view.")]
		[Editor(typeof(SmallImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		public int DefaultItemSmallImageIndex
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
					this.c = global::a.a("");
					this.a(false);
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00007C2F File Offset: 0x00005E2F
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00007C37 File Offset: 0x00005E37
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		[DefaultValue("")]
		[Description("Specifies the default key accessor for the image in the ImageList displayed by the items when thy are in small icons view.")]
		[Editor(typeof(SmallImageKeyEditor), typeof(UITypeEditor))]
		[Category("Appearance")]
		public string DefaultItemSmallImageKey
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
					this.b = -1;
					this.a(false);
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00007C6B File Offset: 0x00005E6B
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00007C73 File Offset: 0x00005E73
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		[DefaultValue(-1)]
		[Category("Appearance")]
		[Editor(typeof(LargeImageIndexEditor), typeof(UITypeEditor))]
		[Description("Specifies the default image list index value of the image displayed by the items when thy are in large icons view.")]
		public int DefaultItemLargeImageIndex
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
					this.d = global::a.a("");
					this.a(false);
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00007C9C File Offset: 0x00005E9C
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00007CA4 File Offset: 0x00005EA4
		[Category("Appearance")]
		[Description("Specifies the default key accessor for the image in the ImageList displayed by the items when thy are in large icons view.")]
		[DefaultValue("")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		[Editor(typeof(LargeImageKeyEditor), typeof(UITypeEditor))]
		public string DefaultItemLargeImageKey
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
					this.c = -1;
					this.a(false);
				}
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00007CD8 File Offset: 0x00005ED8
		private int b(ButtonBarGroup A_1)
		{
			if (A_1.Image == null && A_1.Icon == null)
			{
				try
				{
					if (this.b != null)
					{
						if (!A_1.Enabled || !base.Enabled)
						{
							if (A_1.DisabledImageIndex >= 0 && A_1.DisabledImageIndex < this.b.Images.Count)
							{
								return A_1.DisabledImageIndex;
							}
						}
						else if ((A_1.a == ItemState.Focus || A_1.a == ItemState.SelectedFocus) && A_1.FocusImageIndex >= 0 && A_1.FocusImageIndex < this.b.Images.Count)
						{
							return A_1.FocusImageIndex;
						}
						if (A_1.ImageIndex >= 0 && A_1.ImageIndex < this.b.Images.Count)
						{
							return A_1.ImageIndex;
						}
						if (this.b.Length > 0 && this.b.Images.ContainsKey(this.b))
						{
							return this.b.Images.IndexOfKey(this.b);
						}
						if (this.a >= 0 && this.a < this.b.Images.Count)
						{
							return this.a;
						}
					}
				}
				catch
				{
					return -1;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00007E3C File Offset: 0x0000603C
		private int c(ButtonBarGroup A_1)
		{
			if (A_1.Image == null && A_1.Icon == null)
			{
				try
				{
					if (this.b != null)
					{
						if (!A_1.Enabled || !base.Enabled)
						{
							if (A_1.DisabledImageKey.Length > 0 && this.b.Images.ContainsKey(A_1.DisabledImageKey))
							{
								return this.b.Images.IndexOfKey(A_1.DisabledImageKey);
							}
						}
						else if ((A_1.a == ItemState.Focus || A_1.a == ItemState.SelectedFocus) && A_1.FocusImageKey.Length > 0 && this.b.Images.ContainsKey(A_1.FocusImageKey))
						{
							return this.b.Images.IndexOfKey(A_1.FocusImageKey);
						}
						if (A_1.ImageKey.Length > 0 && this.b.Images.ContainsKey(A_1.ImageKey))
						{
							return this.b.Images.IndexOfKey(A_1.ImageKey);
						}
					}
				}
				catch
				{
					return -1;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00007F6C File Offset: 0x0000616C
		private Image d(ButtonBarGroup A_1)
		{
			if (A_1.Image != null)
			{
				return A_1.Image;
			}
			try
			{
				if (this.b != null)
				{
					int num = this.c(A_1);
					if (num == -1)
					{
						num = this.b(A_1);
					}
					if (num >= 0 && num < this.b.Images.Count)
					{
						return this.b.Images[num];
					}
				}
			}
			catch
			{
				return null;
			}
			return null;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00007FEC File Offset: 0x000061EC
		private int b(ButtonBarItem A_1)
		{
			if (A_1.Image == null && A_1.Icon == null)
			{
				try
				{
					if (!A_1.Enabled || !base.Enabled || !this.d.Enabled)
					{
						if (this.d.View == ButtonBarView.LargeIcons && this.c != null && A_1.LargeImageDisabledKey.Length > 0 && this.c.Images.ContainsKey(A_1.LargeImageDisabledKey))
						{
							return this.c.Images.IndexOfKey(A_1.LargeImageDisabledKey);
						}
						if (this.d.View == ButtonBarView.SmallIcons && this.b != null && A_1.SmallImageDisabledKey.Length > 0 && this.b.Images.ContainsKey(A_1.SmallImageDisabledKey))
						{
							return this.b.Images.IndexOfKey(A_1.SmallImageDisabledKey);
						}
					}
					else if (A_1.a == ItemState.Focus || A_1.a == ItemState.SelectedFocus)
					{
						if (this.d.View == ButtonBarView.LargeIcons)
						{
							if (this.c != null && A_1.LargeImageFocusKey.Length > 0 && this.c.Images.ContainsKey(A_1.LargeImageFocusKey))
							{
								return this.c.Images.IndexOfKey(A_1.LargeImageFocusKey);
							}
						}
						else if (this.b != null && A_1.SmallImageFocusKey.Length > 0 && this.b.Images.ContainsKey(A_1.SmallImageFocusKey))
						{
							return this.b.Images.IndexOfKey(A_1.SmallImageFocusKey);
						}
					}
					if (this.d.View == ButtonBarView.LargeIcons)
					{
						if (this.c != null && A_1.LargeImageKey.Length > 0 && this.c.Images.ContainsKey(A_1.LargeImageKey))
						{
							return this.c.Images.IndexOfKey(A_1.LargeImageKey);
						}
					}
					else if (this.b != null && A_1.SmallImageKey.Length > 0 && this.b.Images.ContainsKey(A_1.SmallImageKey))
					{
						return this.b.Images.IndexOfKey(A_1.SmallImageKey);
					}
				}
				catch
				{
					return -1;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000826C File Offset: 0x0000646C
		private int c(ButtonBarItem A_1)
		{
			if (A_1.Image == null && A_1.Icon == null)
			{
				try
				{
					if (!A_1.Enabled || !base.Enabled || !this.d.Enabled)
					{
						if (this.d.View == ButtonBarView.LargeIcons && this.c != null && A_1.LargeImageDisabledIndex >= 0 && A_1.LargeImageDisabledIndex < this.c.Images.Count)
						{
							return A_1.LargeImageDisabledIndex;
						}
						if (this.d.View == ButtonBarView.SmallIcons && this.b != null && A_1.SmallImageDisabledIndex >= 0 && A_1.SmallImageDisabledIndex < this.b.Images.Count)
						{
							return A_1.SmallImageDisabledIndex;
						}
					}
					else if (A_1.a == ItemState.Focus || A_1.a == ItemState.SelectedFocus)
					{
						if (this.d.View == ButtonBarView.LargeIcons)
						{
							if (this.c != null && A_1.LargeImageFocusIndex >= 0 && A_1.LargeImageFocusIndex < this.c.Images.Count)
							{
								return A_1.LargeImageFocusIndex;
							}
						}
						else if (this.b != null && A_1.SmallImageFocusIndex >= 0 && A_1.SmallImageFocusIndex < this.b.Images.Count)
						{
							return A_1.SmallImageFocusIndex;
						}
					}
					if (this.d.View == ButtonBarView.LargeIcons)
					{
						if (this.c != null)
						{
							if (A_1.LargeImageIndex >= 0 && A_1.LargeImageIndex < this.c.Images.Count)
							{
								return A_1.LargeImageIndex;
							}
							if (this.d.Length > 0 && this.c.Images.ContainsKey(this.d))
							{
								return this.c.Images.IndexOfKey(this.d);
							}
							if (this.c >= 0 && this.c < this.c.Images.Count)
							{
								return this.c;
							}
						}
					}
					else if (this.b != null)
					{
						if (A_1.SmallImageIndex >= 0 && A_1.SmallImageIndex < this.b.Images.Count)
						{
							return A_1.SmallImageIndex;
						}
						if (this.c.Length > 0 && this.b.Images.ContainsKey(this.c))
						{
							return this.b.Images.IndexOfKey(this.c);
						}
						if (this.b >= 0 && this.c < this.b.Images.Count)
						{
							return this.b;
						}
					}
				}
				catch
				{
					return -1;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000854C File Offset: 0x0000674C
		private Image d(ButtonBarItem A_1)
		{
			if (A_1.Image != null)
			{
				return A_1.Image;
			}
			try
			{
				ImageList imageList;
				if (this.d.View == ButtonBarView.LargeIcons)
				{
					imageList = this.c;
				}
				else
				{
					imageList = this.b;
				}
				if (imageList != null)
				{
					int num = this.b(A_1);
					if (num == -1)
					{
						num = this.c(A_1);
					}
					if (num >= 0 && num < imageList.Images.Count)
					{
						return imageList.Images[num];
					}
				}
			}
			catch
			{
				return null;
			}
			return null;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000085DC File Offset: 0x000067DC
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000085E4 File Offset: 0x000067E4
		[Description("Specifies the color of the line indicating the drop target.")]
		[Category("Appearance")]
		public Color DropLineColor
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
				}
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000085FB File Offset: 0x000067FB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDropLineColor()
		{
			this.DropLineColor = Color.Red;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00008608 File Offset: 0x00006808
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDropLineColor()
		{
			return !this.a.Equals(Color.Red);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00008628 File Offset: 0x00006828
		private void a(Graphics A_1, int A_2)
		{
			int num = 0;
			int num2 = this.e;
			bool flag = false;
			if (this.a == ButtonBarOrientation.Horizontal && this.d.View == ButtonBarView.LargeIcons)
			{
				flag = true;
			}
			if (A_2 == this.c.b && !this.m)
			{
				if (!flag)
				{
					num = this.b.Top + 8;
				}
				else
				{
					num = this.b.Left + 8;
				}
			}
			else if (A_2 != -1)
			{
				if (!flag)
				{
					if (!this.m)
					{
						Rectangle rectangle = this.d.Items[A_2].c();
						num = rectangle.Top;
						if (this.d.View == ButtonBarView.SmallIcons)
						{
							this.e = rectangle.Left + 3;
							this.f = rectangle.Right - 3;
							if (this.a == ButtonBarOrientation.Horizontal)
							{
								num = rectangle.Bottom - 3;
							}
						}
					}
					else if (this.d.View == ButtonBarView.LargeIcons)
					{
						num = this.d.Items[A_2].b().Bottom;
					}
					else
					{
						Rectangle rectangle2 = this.d.Items[A_2].c();
						num = rectangle2.Bottom;
						this.e = rectangle2.Left + 3;
						this.f = rectangle2.Right - 3;
					}
				}
				else if (!this.m)
				{
					if (this.d.View == ButtonBarView.LargeIcons)
					{
						num = this.d.Items[A_2].b().Left - 3;
					}
					else
					{
						num = this.d.Items[A_2].c().Left - 3;
					}
				}
				else if (this.d.View == ButtonBarView.LargeIcons)
				{
					num = this.d.Items[A_2].b().Right;
				}
				else
				{
					num = this.d.Items[A_2].c().Right;
				}
			}
			else if (this.d != -1)
			{
				if (!flag)
				{
					if (this.d - 8 < this.b.Top)
					{
						this.d = this.b.Top + 8;
					}
					base.Invalidate(new Rectangle(this.b.Left, this.d - 8, this.b.Width, 20));
				}
				else
				{
					if (this.d - 8 < this.b.Left)
					{
						this.d = this.b.Left + 8;
					}
					base.Invalidate(new Rectangle(this.d - 8, this.b.Top, 20, this.b.Height));
				}
				this.d = -1;
				return;
			}
			if (this.d != num || this.e != num2)
			{
				if (this.d != -1)
				{
					if (!flag)
					{
						if (this.d - 8 < this.b.Top)
						{
							this.d = this.b.Top + 8;
						}
						base.Invalidate(new Rectangle(this.b.Left, this.d - 8, this.b.Width, 20));
					}
					else
					{
						if (this.d - 8 < this.b.Left)
						{
							this.d = this.b.Left + 8;
						}
						base.Invalidate(new Rectangle(this.d - 8, this.b.Top, 20, this.b.Height));
					}
					this.d = -1;
					return;
				}
				if (num != 0)
				{
					this.d = num;
					this.b(A_1, this.d, false);
				}
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000089F4 File Offset: 0x00006BF4
		private void e(Graphics A_1, ButtonBarGroup A_2)
		{
			bool flag = false;
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			if (this.h != -1)
			{
				Rectangle bounds = this.a[this.h].Bounds;
				if (!this.a(ThemedArea.Groups))
				{
					this.a(A_1, bounds);
				}
				else
				{
					base.Invalidate(bounds);
					base.Update();
				}
			}
			if (A_2 == null)
			{
				this.h = -1;
			}
			else
			{
				this.h = A_2.a;
				this.a(A_1, A_2.Bounds);
			}
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00008A84 File Offset: 0x00006C84
		private void a(Graphics A_1, ButtonBarItem A_2)
		{
			Rectangle rectangle;
			if (this.g != -1)
			{
				rectangle = this.d.Items[this.g].c();
				if (!this.a(ThemedArea.Items))
				{
					if (rectangle.Right > this.b.Right)
					{
						rectangle.Width = this.b.Right - rectangle.Left;
					}
					this.a(A_1, rectangle);
				}
				else
				{
					this.g = -1;
					base.Invalidate(rectangle);
					base.Update();
				}
			}
			if (A_2 == null)
			{
				this.g = -1;
				return;
			}
			this.g = A_2.b;
			rectangle = A_2.c();
			if (rectangle.Right > this.b.Right)
			{
				rectangle.Width = this.b.Right - rectangle.Left;
			}
			this.a(A_1, rectangle);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00008B60 File Offset: 0x00006D60
		private void a(Graphics A_1, int A_2, bool A_3)
		{
			bool flag = false;
			Point[] array = new Point[3];
			Point[] array2 = new Point[3];
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			Region clip = A_1.Clip;
			Region region = new Region(this.b);
			A_1.Clip = region;
			ButtonBarFormatStyle buttonBarFormatStyle = null;
			ButtonBarFormatStyle buttonBarFormatStyle2 = null;
			ButtonBarFormatStyle buttonBarFormatStyle3 = null;
			if (A_3)
			{
				if (this.d - 8 < this.b.Left)
				{
					this.d = this.b.Left + 8;
				}
				base.Invalidate(new Rectangle(this.d - 8, this.b.Top, 15, this.b.Height));
				this.d = -1;
				return;
			}
			Brush brush = new SolidBrush(this.a);
			this.d = A_2;
			bool flag2 = true;
			int num = 0;
			ButtonBarItem buttonBarItem = this.j(this.d);
			if (buttonBarItem != null)
			{
				if (this.d.View == ButtonBarView.LargeIcons)
				{
					num = buttonBarItem.b().Right;
				}
				else
				{
					num = buttonBarItem.c().Right;
				}
			}
			if (this.c == null || A_2 == this.b.Left + 8)
			{
				A_2 = this.b.Left + 5;
				if (A_3)
				{
					this.d = A_2;
				}
				int num2 = this.a.Top + 5;
				array[0] = new Point(A_2 + 8, num2);
				array[1] = new Point(A_2, num2);
				array[2] = new Point(A_2, num2 + 8);
				num2 = this.a.Bottom - 5;
				array2[0] = new Point(A_2 + 8, num2);
				array2[1] = new Point(A_2, num2);
				array2[2] = new Point(A_2, num2 - 8);
			}
			else if (A_2 == num && (this.m || A_3))
			{
				int num2 = this.a.Top + 5;
				array[0] = new Point(A_2 - 8, num2);
				array[1] = new Point(A_2, num2);
				array[2] = new Point(A_2, num2 + 8);
				num2 = this.a.Bottom - 5;
				array2[0] = new Point(A_2 - 8, num2);
				array2[1] = new Point(A_2, num2);
				array2[2] = new Point(A_2, num2 - 8);
			}
			else
			{
				int num2 = this.a.Top + 5;
				array[0] = new Point(A_2 + 5, num2);
				array[1] = new Point(A_2 - 5, num2);
				array[2] = new Point(A_2, num2 + 8);
				num2 = this.a.Bottom - 5;
				array2[0] = new Point(A_2 + 5, num2);
				array2[1] = new Point(A_2 - 5, num2);
				array2[2] = new Point(A_2, num2 - 8);
			}
			if (brush != null)
			{
				A_1.FillPolygon(brush, array);
				A_1.DrawLine(new Pen(brush), array[2], array2[2]);
				A_1.FillPolygon(brush, array2);
			}
			if (flag2)
			{
				brush.Dispose();
			}
			else
			{
				buttonBarFormatStyle.d();
				buttonBarFormatStyle2.d();
				buttonBarFormatStyle3.d();
			}
			A_1.Clip = clip;
			region.Dispose();
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00008F24 File Offset: 0x00007124
		private void b(Graphics A_1, int A_2, bool A_3)
		{
			ButtonBarItem buttonBarItem = this.j(this.d);
			if (this.a == ButtonBarOrientation.Horizontal && (this.d.View == ButtonBarView.LargeIcons || buttonBarItem == null))
			{
				this.a(A_1, A_2, A_3);
				return;
			}
			bool flag = false;
			Point[] array = new Point[3];
			Point[] array2 = new Point[3];
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			Region clip = A_1.Clip;
			Region region = new Region(this.b);
			A_1.Clip = region;
			ButtonBarFormatStyle buttonBarFormatStyle = null;
			ButtonBarFormatStyle buttonBarFormatStyle2 = null;
			ButtonBarFormatStyle buttonBarFormatStyle3 = null;
			if (A_3)
			{
				if (this.d - 8 < this.b.Top)
				{
					this.d = this.b.Top + 8;
				}
				base.Invalidate(new Rectangle(this.b.Left, this.d - 8, this.b.Width, 15));
				this.d = -1;
				return;
			}
			Brush brush = new SolidBrush(this.a);
			this.d = A_2;
			bool flag2 = true;
			int num = 0;
			if (buttonBarItem != null)
			{
				if (this.d.View == ButtonBarView.LargeIcons)
				{
					num = buttonBarItem.b().Bottom;
				}
				else
				{
					num = buttonBarItem.c().Bottom;
				}
				if (A_2 == 0)
				{
					A_2 = num;
					this.d = A_2;
					this.m = true;
				}
			}
			bool flag3 = true;
			bool flag4 = false;
			int num2;
			int num3;
			if (this.a == ButtonBarOrientation.Horizontal)
			{
				num2 = this.e;
				num3 = this.f;
				if (this.d.View == ButtonBarView.LargeIcons)
				{
					flag3 = false;
				}
				flag4 = true;
			}
			else
			{
				num2 = this.a.Left + 5;
				num3 = this.a.Right - 5;
			}
			if (this.c == null || (A_2 == this.b.Top + 8 && flag3))
			{
				if (!flag4)
				{
					A_2 = this.b.Top + 5;
				}
				else
				{
					A_2 = this.b.Top + 1;
				}
				if (A_3)
				{
					this.d = A_2;
				}
				array[0] = new Point(num2, A_2 + 8);
				array[1] = new Point(num2, A_2);
				array[2] = new Point(num2 + 8, A_2);
				array2[0] = new Point(num3, A_2 + 8);
				array2[1] = new Point(num3, A_2);
				array2[2] = new Point(num3 - 8, A_2);
			}
			else if (A_2 == num && (this.m || A_3))
			{
				array[0] = new Point(num2, A_2 - 8);
				array[1] = new Point(num2, A_2);
				array[2] = new Point(num2 + 8, A_2);
				array2[0] = new Point(num3, A_2 - 8);
				array2[1] = new Point(num3, A_2);
				array2[2] = new Point(num3 - 8, A_2);
			}
			else
			{
				array[0] = new Point(num2, A_2 + 5);
				array[1] = new Point(num2, A_2 - 5);
				array[2] = new Point(num2 + 8, A_2);
				array2[0] = new Point(num3, A_2 + 5);
				array2[1] = new Point(num3, A_2 - 5);
				array2[2] = new Point(num3 - 8, A_2);
			}
			if (brush != null)
			{
				A_1.FillPolygon(brush, array);
				A_1.DrawLine(new Pen(brush), array[2], array2[2]);
				A_1.FillPolygon(brush, array2);
			}
			if (flag2)
			{
				brush.Dispose();
			}
			else
			{
				buttonBarFormatStyle.d();
				buttonBarFormatStyle2.d();
				buttonBarFormatStyle3.d();
			}
			A_1.Clip = clip;
			region.Dispose();
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00009341 File Offset: 0x00007541
		internal Brush a(Rectangle A_1)
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(Color.FromArgb(100, SystemColors.Highlight));
			}
			return this.a;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00009368 File Offset: 0x00007568
		private void v()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.m = false;
			this.h = -1;
			this.d = -1;
			this.l = true;
			this.c = null;
			this.b = null;
			if (this.e != null && !this.i)
			{
				this.e.a = ItemState.Normal;
			}
			base.Invalidate();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000093DC File Offset: 0x000075DC
		private void a(Graphics A_1, Rectangle A_2)
		{
			bool flag = false;
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			if (!this.a(ThemedArea.Items))
			{
				A_2.Location = base.PointToScreen(A_2.Location);
				ControlPaint.FillReversibleRectangle(A_2, Color.Empty);
			}
			else
			{
				A_1.FillRectangle(this.a(A_2), A_2);
			}
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000943C File Offset: 0x0000763C
		protected override void OnDragLeave(EventArgs e)
		{
			base.OnDragLeave(e);
			if (this.a == DragMode.AutomaticNoMove || this.n)
			{
				return;
			}
			if (this.d != -1)
			{
				ButtonBarItem buttonBarItem = this.j(this.d);
				if (this.a == ButtonBarOrientation.Horizontal && (this.d.View == ButtonBarView.LargeIcons || buttonBarItem == null))
				{
					if (this.d - 8 < this.b.Left)
					{
						this.d = this.b.Left + 8;
					}
					base.Invalidate(new Rectangle(this.d - 8, this.b.Top, 15, this.b.Height));
				}
				else
				{
					if (this.d - 8 < this.b.Top)
					{
						this.d = this.b.Top + 8;
					}
					base.Invalidate(new Rectangle(this.b.Left, this.d - 8, this.b.Width, 15));
				}
				this.d = -1;
			}
			if (this.g != -1)
			{
				this.a(null, null);
			}
			if (this.h != -1)
			{
				this.e(null, null);
			}
			if (this.a.Enabled)
			{
				this.a.Stop();
				this.e = false;
				this.f = false;
				this.h = false;
				this.g = false;
				this.a = null;
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000095A4 File Offset: 0x000077A4
		private int c(int A_1, int A_2)
		{
			if (this.a == ButtonBarOrientation.Vertical)
			{
				if (A_2 + 10 >= this.b.Bottom && this.b.c())
				{
					return 2;
				}
				if (A_2 - 10 <= this.b.Top && this.a.c())
				{
					return 1;
				}
			}
			else
			{
				if (A_1 + 10 >= this.b.Right && this.b.c())
				{
					return 2;
				}
				if (A_1 - 10 <= this.b.Left && this.a.c())
				{
					return 1;
				}
			}
			return -1;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000963A File Offset: 0x0000783A
		protected override void OnDragOver(DragEventArgs e)
		{
			e.Effect = DragDropEffects.Move;
			base.OnDragOver(e);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000964C File Offset: 0x0000784C
		private void d(int A_1, int A_2)
		{
			if (this.a == DragMode.AutomaticNoMove || this.n)
			{
				return;
			}
			Point pt = new Point(A_1, A_2);
			if (!this.b.Contains(pt))
			{
				if (this.e && this.a.Enabled)
				{
					this.a.Stop();
					this.e = false;
					this.f = false;
					this.h = false;
					this.g = false;
					this.a = null;
				}
				ButtonBarGroup buttonBarGroup = this.b(pt.X, pt.Y);
				Graphics graphics = base.CreateGraphics();
				this.a(graphics, null);
				if (this.b != null && this.a == DragMode.Automatic)
				{
					if (buttonBarGroup != this.d && buttonBarGroup != null)
					{
						if (this.h != buttonBarGroup.a)
						{
							this.e(graphics, buttonBarGroup);
						}
						this.a.Interval = 400;
						this.a = buttonBarGroup;
						this.f = true;
						this.a.Start();
					}
				}
				else if (this.c != null && this.c != buttonBarGroup && buttonBarGroup != null)
				{
					if (buttonBarGroup.a != this.h)
					{
						this.e(graphics, buttonBarGroup);
					}
				}
				else if (this.c == buttonBarGroup && this.h != -1)
				{
					this.e(graphics, null);
				}
				graphics.Dispose();
				return;
			}
			if (this.b != null && !this.d.Container)
			{
				if (this.a.Enabled && this.f)
				{
					this.a(null, null);
					this.a.Stop();
					this.e = false;
					this.f = false;
					this.h = false;
					this.g = false;
					this.a = null;
				}
				int num = this.c(pt.X, pt.Y);
				if (num == 2)
				{
					if (!this.a.Enabled)
					{
						this.a(null, null);
						this.a.Interval = 100;
						this.h = true;
						this.e = true;
						this.a.Start();
					}
				}
				else if (num == 1)
				{
					if (!this.a.Enabled)
					{
						this.a(null, null);
						this.a.Interval = 100;
						this.g = true;
						this.e = true;
						this.a.Start();
					}
				}
				else if (this.a.Enabled)
				{
					this.e = false;
					this.f = false;
					this.h = false;
					this.g = false;
					this.a.Stop();
				}
				ButtonBarItem buttonBarItem = this.a(pt.X, pt.Y);
				ButtonBarItem buttonBarItem2 = this.j(this.d);
				if (buttonBarItem == null && buttonBarItem2 != null)
				{
					buttonBarItem = buttonBarItem2;
					if (this.a == ButtonBarOrientation.Vertical)
					{
						if (pt.Y < buttonBarItem.b().Bottom)
						{
							buttonBarItem = null;
						}
					}
					else
					{
						int right = buttonBarItem.b().Right;
						if (this.d.View == ButtonBarView.SmallIcons)
						{
							right = buttonBarItem.c().Right;
						}
						if (pt.X < right)
						{
							buttonBarItem = null;
						}
					}
				}
				Graphics graphics2 = base.CreateGraphics();
				if (this.h != this.d.a)
				{
					this.e(graphics2, this.d);
				}
				if (buttonBarItem != null && buttonBarItem != this.b)
				{
					int bottom = buttonBarItem.b().Bottom;
					if (this.d.View == ButtonBarView.SmallIcons || this.a == SelectionArea.FullItem)
					{
						bottom = buttonBarItem.c().Bottom;
					}
					if (this.a == DragStyle.InvertedRect)
					{
						if (buttonBarItem.b != this.g)
						{
							this.a(graphics2, buttonBarItem);
						}
					}
					else if (bottom <= this.b.Bottom)
					{
						int num2 = buttonBarItem.b;
						if (num2 != this.b.b + 1 || this.d != this.b.a.a())
						{
							if (buttonBarItem == buttonBarItem2)
							{
								if (this.a == ButtonBarOrientation.Vertical)
								{
									int num3 = (bottom - buttonBarItem.c().Top) / 2;
									if (pt.Y <= buttonBarItem.c().Top + num3)
									{
										this.m = false;
										this.a(graphics2, num2);
									}
									else
									{
										this.m = true;
										this.a(graphics2, num2);
									}
								}
								else
								{
									int num4 = buttonBarItem.c().Width / 2;
									int right2 = buttonBarItem.b().Right;
									if (this.d.View == ButtonBarView.SmallIcons)
									{
										int right3 = buttonBarItem.c().Right;
									}
									if (pt.X <= buttonBarItem.c().Left + num4)
									{
										this.m = false;
										this.a(graphics2, num2);
									}
									else
									{
										this.m = true;
										this.a(graphics2, num2);
									}
								}
							}
							else
							{
								this.m = false;
								this.a(graphics2, num2);
							}
						}
						else if (buttonBarItem.b == buttonBarItem2.b)
						{
							this.m = true;
							this.a(graphics2, num2);
						}
						else if (this.d != -1)
						{
							this.a(graphics2, -1);
						}
					}
				}
				else
				{
					if (buttonBarItem2 == null)
					{
						this.b(graphics2, 0, false);
					}
					else if (this.DragStyle == DragStyle.DropLine)
					{
						this.a(graphics2, -1);
					}
					if (this.DragStyle == DragStyle.InvertedRect)
					{
						this.a(graphics2, null);
					}
				}
				graphics2.Dispose();
				return;
			}
			if (this.h != -1)
			{
				this.e(null, null);
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00009BE0 File Offset: 0x00007DE0
		private bool e(int A_1, int A_2)
		{
			Size dragSize = SystemInformation.DragSize;
			Rectangle rectangle = new Rectangle(this.a.X - dragSize.Width, this.a.Y - dragSize.Height, dragSize.Width * 2, dragSize.Height * 2);
			return !rectangle.Contains(A_1, A_2);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00009C40 File Offset: 0x00007E40
		protected override void OnDragEnter(DragEventArgs e)
		{
			e.Effect = DragDropEffects.Move;
			base.OnDragEnter(e);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00009C50 File Offset: 0x00007E50
		protected override void OnQueryContinueDrag(QueryContinueDragEventArgs e)
		{
			if (e.Action != DragAction.Continue && this.b != null)
			{
				if (this.b != this.e || !this.i)
				{
					this.b.a = ItemState.Normal;
				}
				this.a = null;
				return;
			}
			base.OnQueryContinueDrag(e);
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			this.d(point.X, point.Y);
			if (this.l)
			{
				e.Action = DragAction.Cancel;
				return;
			}
			if (e.EscapePressed)
			{
				if (this.d != -1)
				{
					this.a(null, -1);
				}
				if (this.g != -1)
				{
					this.a(null, null);
				}
				if (this.h != -1)
				{
					this.e(null, null);
				}
				e.Action = DragAction.Cancel;
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00009D12 File Offset: 0x00007F12
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.f(null);
			this.g(null);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00009D2C File Offset: 0x00007F2C
		private void a(string A_1)
		{
			if (this.q)
			{
				Form form = null;
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					form = base.FindForm();
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (form == null || form.ContainsFocus)
				{
					if (JNSJ.a())
					{
						if (this.a == null)
						{
							if (this.a == null)
							{
								this.a = new JNSE(this.Font, this.UseCompatibleTextRendering);
							}
							if (this.I() != null)
							{
								this.a.b(this.I().InfoColor);
								this.a.a(this.I().InfoTextColor);
							}
							this.a.a(this.Font);
							this.a.a(A_1, this);
							return;
						}
					}
					else
					{
						if (this.a != null)
						{
							this.a.Dispose();
							this.a = null;
						}
						this.a = new ToolTip();
						this.a.SetToolTip(this, A_1);
					}
				}
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00009E38 File Offset: 0x00008038
		private void w()
		{
			if (this.a != null)
			{
				this.a.r();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.i = -1;
			this.j = -1;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00009E88 File Offset: 0x00008088
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			if (base.Enabled)
			{
				this.b.a(this.b.c());
				this.a.a(this.a.c());
			}
			else
			{
				this.p = this.b.c();
				this.o = this.a.c();
				this.b.a(false);
				this.a.a(false);
			}
			this.G();
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00009F12 File Offset: 0x00008112
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00009F1A File Offset: 0x0000811A
		[Category("Behavior")]
		[DefaultValue(true)]
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a group or item.")]
		public bool ShowToolTips
		{
			get
			{
				return this.q;
			}
			set
			{
				this.q = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00009F23 File Offset: 0x00008123
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00009F44 File Offset: 0x00008144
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
					this.a(false);
				}
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00009F86 File Offset: 0x00008186
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.a(false);
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00009FA8 File Offset: 0x000081A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00009FB8 File Offset: 0x000081B8
		private void a(Cursor A_1)
		{
			if (A_1 == null)
			{
				if (this.a != null)
				{
					base.Cursor = this.a;
					this.a = null;
					return;
				}
			}
			else if (A_1 != this.Cursor)
			{
				if (this.a == null)
				{
					this.a = this.Cursor;
				}
				base.Cursor = A_1;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000A020 File Offset: 0x00008220
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (e.Button == MouseButtons.Left && this.a != Point.Empty && this.a != DragMode.Manual)
			{
				Point position = Cursor.Position;
				if (this.e(position.X, position.Y))
				{
					if (this.b != null)
					{
						bool allowDrop = this.AllowDrop;
						JNSJ.a(this, true);
						base.DoDragDrop(this.b, DragDropEffects.All);
						this.v();
						JNSJ.a(this, allowDrop);
						this.a = Point.Empty;
						this.l = false;
						return;
					}
					if (this.c != null && this.r)
					{
						bool allowDrop2 = this.AllowDrop;
						JNSJ.a(this, true);
						base.DoDragDrop(this.c, DragDropEffects.All);
						this.v();
						JNSJ.a(this, allowDrop2);
						this.a = Point.Empty;
						this.l = false;
					}
				}
				return;
			}
			if (!this.b.Contains(e.X, e.Y))
			{
				ButtonBarGroup buttonBarGroup = this.b(e.X, e.Y);
				if (buttonBarGroup != null && (e.Button != MouseButtons.Left || buttonBarGroup == this.c) && buttonBarGroup.Enabled)
				{
					this.a(buttonBarGroup.Cursor);
					if (buttonBarGroup.ToolTipText != string.Empty && this.j != buttonBarGroup.a)
					{
						this.j = buttonBarGroup.a;
						this.a(buttonBarGroup.ToolTipText);
					}
					else if (this.j != buttonBarGroup.a)
					{
						this.w();
					}
					this.g(buttonBarGroup);
				}
				else
				{
					this.a(null);
					this.w();
					this.g(null);
				}
				this.f(null);
				return;
			}
			ButtonBarItem buttonBarItem = this.a(e.X, e.Y);
			this.g(null);
			if (buttonBarItem != null && (e.Button != MouseButtons.Left || buttonBarItem == this.b) && buttonBarItem.Enabled && this.d.Enabled)
			{
				this.a(buttonBarItem.Cursor);
				if (buttonBarItem.ToolTipText != string.Empty && this.i != buttonBarItem.b)
				{
					this.i = buttonBarItem.b;
					this.a(buttonBarItem.ToolTipText);
				}
				else if (this.i != buttonBarItem.b)
				{
					this.w();
				}
				this.f(buttonBarItem);
				return;
			}
			this.a(null);
			this.w();
			this.f(null);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600009A RID: 154 RVA: 0x0000A2B9 File Offset: 0x000084B9
		// (set) Token: 0x0600009B RID: 155 RVA: 0x0000A2C1 File Offset: 0x000084C1
		[Category("Behavior")]
		[DefaultValue(true)]
		[Description("Indicates whether the user can drag groups to change their position in the ButtonBar.")]
		public bool AllowDragGroups
		{
			get
			{
				return this.r;
			}
			set
			{
				this.r = value;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000A2CC File Offset: 0x000084CC
		public void RenameItem(ButtonBarItem item)
		{
			base.Update();
			if (base.Controls.Contains(this.a))
			{
				this.x();
			}
			if (item == null)
			{
				return;
			}
			this.a.Tag = item;
			this.a.Text = item.Text;
			Rectangle bounds = item.b();
			if (this.d.View == ButtonBarView.SmallIcons)
			{
				bounds = item.c();
			}
			else if (this.a == SelectionArea.FullItem)
			{
				bounds.Height += 6;
			}
			else if (this.a == ButtonBarOrientation.Horizontal)
			{
				base.CreateGraphics();
			}
			bounds.Inflate(-2, -2);
			this.a.Bounds = bounds;
			this.a.SelectionStart = item.Text.Length;
			this.a.ScrollToCaret();
			base.Controls.Add(this.a);
			JNSJ.a(this.a);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000A3B8 File Offset: 0x000085B8
		public void RenameGroup(ButtonBarGroup group)
		{
			base.Update();
			if (base.Controls.Contains(this.a))
			{
				this.x();
			}
			if (group == null)
			{
				return;
			}
			this.a.Tag = group;
			this.a.Text = group.Text;
			Rectangle bounds = group.Bounds;
			bounds.Inflate(-2, -2);
			this.a.Bounds = bounds;
			this.a.SelectionStart = group.Text.Length;
			this.a.ScrollToCaret();
			base.Controls.Add(this.a);
			JNSJ.a(this.a);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000A461 File Offset: 0x00008661
		protected override void OnLeave(EventArgs e)
		{
			this.x();
			base.OnLeave(e);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000A474 File Offset: 0x00008674
		private bool x()
		{
			if (this.a.Tag != null)
			{
				if (this.a.Tag is ButtonBarItem)
				{
					ButtonBarItem buttonBarItem = (ButtonBarItem)this.a.Tag;
					if (this.a.Text != buttonBarItem.Text)
					{
						buttonBarItem.Text = this.a.Text;
						this.OnItemRenamed(new ItemEventArgs(buttonBarItem));
					}
					if (base.Controls.Contains(this.a))
					{
						base.Controls.Remove(this.a);
						return true;
					}
				}
				else if (this.a.Tag is ButtonBarGroup)
				{
					ButtonBarGroup buttonBarGroup = (ButtonBarGroup)this.a.Tag;
					if (this.a.Text != buttonBarGroup.Text)
					{
						buttonBarGroup.Text = this.a.Text;
						this.OnGroupRenamed(new GroupEventArgs(buttonBarGroup));
					}
					if (base.Controls.Contains(this.a))
					{
						base.Controls.Remove(this.a);
						return true;
					}
				}
				this.a.Tag = null;
			}
			return false;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000A5A0 File Offset: 0x000087A0
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys key)
		{
			if (key == Keys.Return)
			{
				if (this.x())
				{
					return true;
				}
			}
			else if (key == Keys.Escape)
			{
				this.a.Tag = null;
				if (base.Controls.Contains(this.a))
				{
					base.Controls.Remove(this.a);
					return true;
				}
			}
			return base.ProcessDialogKey(key);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000A5FC File Offset: 0x000087FC
		private void a(int A_1)
		{
			if (base.Created && base.ClientRectangle.Width > 0 && base.ClientRectangle.Height > 0)
			{
				if (A_1 < 0)
				{
					if (this.b != null && this.b.Visible && this.b.c())
					{
						this.r();
						return;
					}
				}
				else if (A_1 > 0 && this.a != null && this.a.Visible && this.a.c())
				{
					this.q();
				}
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000A68C File Offset: 0x0000888C
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			this.a(e.Delta);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000A6A1 File Offset: 0x000088A1
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.a(false);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000A6B4 File Offset: 0x000088B4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			JNSJ.a(this);
			this.x();
			this.a = Cursor.Position;
			if (e.Button == MouseButtons.Left)
			{
				if (this.b.Contains(e.X, e.Y))
				{
					ButtonBarItem buttonBarItem = this.a(e.X, e.Y);
					if (buttonBarItem != null && buttonBarItem.Enabled && this.d.Enabled)
					{
						this.f(null);
						buttonBarItem.a = ItemState.SelectedFocus;
						this.a = buttonBarItem;
						this.f(buttonBarItem);
						this.b = buttonBarItem;
						return;
					}
				}
				else
				{
					ButtonBarGroup buttonBarGroup = this.b(e.X, e.Y);
					if (buttonBarGroup != null && buttonBarGroup.Enabled)
					{
						buttonBarGroup.a = ItemState.Selected;
						this.b = buttonBarGroup;
						base.Invalidate(buttonBarGroup.Bounds);
						this.b = null;
						this.c = buttonBarGroup;
					}
				}
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000A79E File Offset: 0x0000899E
		internal bool a(OwnerDrawnArea A_1)
		{
			return (this.a & A_1) != OwnerDrawnArea.None;
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000A7AD File Offset: 0x000089AD
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x0000A7B5 File Offset: 0x000089B5
		[Description("Gets or sets a value specifying which area of a ButtonBar control needs to be drawn manually.")]
		[Editor(typeof(JNSM), typeof(UITypeEditor))]
		[TypeConverter(typeof(FlagsEnumConverter))]
		[Category("Behavior")]
		[DefaultValue(OwnerDrawnArea.None)]
		public OwnerDrawnArea OwnerDrawnArea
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000A7BE File Offset: 0x000089BE
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x0000A7E3 File Offset: 0x000089E3
		[TypeConverter(typeof(FlagsEnumConverter))]
		[Description("Gets or sets a value specifying which parts of the ButtonBar will be drawn using Windows XP Visual Styles.")]
		[Editor(typeof(JNSM), typeof(UITypeEditor))]
		[Category("Appearance")]
		public ThemedArea ThemedAreas
		{
			get
			{
				if (this.a == null)
				{
					return this.a;
				}
				if (this.a.UseThemes)
				{
					return ThemedArea.All;
				}
				return ThemedArea.None;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a(false);
				}
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000A7FC File Offset: 0x000089FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeThemedAreas()
		{
			return this.a != ThemedArea.All;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000A80E File Offset: 0x00008A0E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetThemedAreas()
		{
			this.ThemedAreas = ThemedArea.All;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000A81C File Offset: 0x00008A1C
		internal bool a(long A_1)
		{
			long num = DateTime.Now.Ticks - A_1;
			return num >= 150000L;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000A848 File Offset: 0x00008A48
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.a = Point.Empty;
			if (!this.b.Contains(e.X, e.Y))
			{
				ButtonBarGroup buttonBarGroup = this.b(e.X, e.Y);
				if (buttonBarGroup != null && buttonBarGroup.a == ItemState.Selected)
				{
					GroupEventArgs groupEventArgs = new GroupEventArgs(buttonBarGroup);
					this.OnGroupClick(groupEventArgs);
					buttonBarGroup.a = ItemState.Normal;
					base.Invalidate(buttonBarGroup.Bounds);
					base.Update();
					if (buttonBarGroup != this.d)
					{
						this.f(null);
						if (!this.k && this.b.Height > 0 && this.b.Width > 0 && this.a == UnfoldEffect.Slide)
						{
							this.e(buttonBarGroup);
						}
						else
						{
							this.SelectedGroup = buttonBarGroup;
						}
					}
				}
			}
			else
			{
				ButtonBarItem buttonBarItem = this.a(e.X, e.Y);
				if (buttonBarItem != null)
				{
					if (buttonBarItem == this.a)
					{
						new ItemEventArgs(buttonBarItem);
						if (this.a != null)
						{
							this.a.a();
							this.a.b();
							this.a = null;
						}
						this.SelectedItem = buttonBarItem;
						this.a = null;
						buttonBarItem.InvokeOnClick();
						base.Invalidate();
					}
					else if (this.a != null)
					{
						this.a.a = ItemState.Normal;
						this.g(this.a);
						this.a = null;
					}
				}
				else if (this.a != null)
				{
					this.a.a = ItemState.Normal;
					this.g(this.a);
					this.a = null;
				}
			}
			this.c = null;
			this.b = null;
			if (this.e != null && this.e.a != ItemState.Normal && !this.i)
			{
				this.f(this.e);
				this.f(null);
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000AA1C File Offset: 0x00008C1C
		internal void e(ButtonBarItem A_1)
		{
			ItemEventArgs itemEventArgs = new ItemEventArgs(A_1);
			this.OnItemClick(itemEventArgs);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000AA38 File Offset: 0x00008C38
		private void e(ButtonBarGroup A_1)
		{
			this.g = -1;
			long ticks = DateTime.Now.Ticks;
			if (!A_1.Enabled || this.s)
			{
				return;
			}
			this.s = true;
			if (this.a != null)
			{
				this.a.Stop();
			}
			ButtonBarGroup buttonBarGroup = this.d;
			this.SelectedGroup = A_1;
			this.u = true;
			this.t = true;
			bool flag = true;
			Rectangle empty = Rectangle.Empty;
			if (!this.v)
			{
				this.s = false;
				if (this.h != -1)
				{
					this.e(null, null);
					this.h = -1;
				}
				return;
			}
			this.b.Visible = false;
			this.a.Visible = false;
			bool flag2 = false;
			if (this.a == ButtonBarOrientation.Horizontal)
			{
				flag2 = true;
			}
			this.d = buttonBarGroup;
			int num = 0;
			Graphics graphics = base.CreateGraphics();
			BufferedGraphicsContext bufferedGraphicsContext = BufferedGraphicsManager.Current;
			if (this.a == ScrollLocation.GroupsLevel)
			{
				Rectangle bounds = this.d.Bounds;
				Rectangle a_ = Rectangle.Empty;
				if (this.d.a < this.a.Count - 1)
				{
					a_ = this.a[this.d.a + 1].Bounds;
				}
				if (!flag2)
				{
					bounds.Width = this.b.Width;
					a_.Width = this.b.Width;
					this.c = new Rectangle(0, 0, this.a.Width + this.a.Left, A_1.Bounds.Bottom);
					empty = new Rectangle(0, this.b.Top, this.a.Width + this.a.Left, A_1.Bounds.Bottom - this.d.Bounds.Bottom);
				}
				else
				{
					bounds.Height = this.b.Height;
					a_.Height = this.b.Height;
					bounds.Y = this.b.Top;
					a_.Y = this.b.Top;
					this.c = new Rectangle(0, 0, A_1.Bounds.Right, this.a.Height + this.a.Top);
					empty = new Rectangle(this.b.Left + 1, 0, A_1.Bounds.Right - this.d.Bounds.Right, this.a.Height + this.a.Top);
				}
				this.d.a(bounds);
				if (this.d.a < this.a.Count - 1)
				{
					this.a[this.d.a + 1].a(a_);
				}
			}
			else if (!flag2)
			{
				this.c = new Rectangle(0, 0, this.a.Width + this.a.Left, A_1.Bounds.Bottom);
				empty = new Rectangle(0, this.b.Top, this.a.Width + this.a.Left, A_1.Bounds.Bottom - this.d.Bounds.Bottom);
			}
			else
			{
				this.c = new Rectangle(0, 0, A_1.Bounds.Right, this.a.Height + this.a.Top);
				empty = new Rectangle(this.b.Left + 1, 0, A_1.Bounds.Right - this.d.Bounds.Right, this.a.Height + this.a.Top);
			}
			BufferedGraphics bufferedGraphics;
			if (A_1.a < buttonBarGroup.a)
			{
				if (!flag2)
				{
					this.c = new Rectangle(0, 0, base.ClientRectangle.Width, this.b.Bottom - A_1.Bounds.Bottom);
					empty = new Rectangle(this.a.Left, A_1.Bounds.Bottom, this.a.Width + this.a.Left, this.b.Bottom - A_1.Bounds.Bottom);
				}
				else
				{
					this.c = new Rectangle(A_1.Bounds.Right, this.a.Top, this.b.Right - A_1.Bounds.Right, this.a.Height + this.a.Top);
					empty = new Rectangle(A_1.Bounds.Right, this.a.Top, this.b.Right - A_1.Bounds.Right, this.a.Height + this.a.Top);
				}
				if (this.c.Width <= 0 || this.c.Height <= 0)
				{
					this.s = false;
					return;
				}
				int top = this.d.Bounds.Top;
				this.a = new Bitmap(this.c.Width, this.c.Height, graphics);
				Graphics graphics2 = Graphics.FromImage(this.a);
				bufferedGraphics = bufferedGraphicsContext.Allocate(graphics2, new Rectangle(0, 0, empty.Width, empty.Height));
				graphics2 = bufferedGraphics.Graphics;
				if (!flag2)
				{
					num = this.b.Height;
				}
				else
				{
					num = this.b.Width;
				}
				this.a(graphics2, empty, true);
				bufferedGraphics.Render();
				this.p();
				this.d = A_1;
				this.d(graphics2);
				try
				{
					this.d(graphics2, A_1);
				}
				catch
				{
					this.a(true);
					bufferedGraphics.Dispose();
					this.s = false;
					return;
				}
				this.b = new Bitmap(this.c.Width, this.c.Height, graphics);
				graphics2.Dispose();
				this.a = new SolidBrush(this.N());
				graphics2 = Graphics.FromImage(this.b);
				bufferedGraphics = bufferedGraphicsContext.Allocate(graphics2, new Rectangle(0, 0, empty.Width, empty.Height));
				graphics2 = bufferedGraphics.Graphics;
				this.a(graphics2, empty, true);
				bufferedGraphics.Render();
				graphics2.Dispose();
				graphics.Clip = new Region(empty);
				int num2 = 10;
				if (!flag2)
				{
					this.c.Y = A_1.Bounds.Bottom;
					Rectangle destRect = new Rectangle(this.c.Left, A_1.Bounds.Bottom, this.c.Width, 0);
					while (flag)
					{
						if (this.a(ticks))
						{
							ticks = DateTime.Now.Ticks;
							if (this.c.Y > num)
							{
								this.c.Y = this.b.Bottom - A_1.Bounds.Height;
								flag = false;
							}
							graphics.DrawImage(this.a, this.c, this.c.Left, destRect.Top, this.c.Width, this.c.Height, GraphicsUnit.Pixel);
							graphics.DrawImage(this.b, destRect, destRect.Left, destRect.Top, destRect.Width, destRect.Height, GraphicsUnit.Pixel);
							this.c.Y = this.c.Y + num2;
							destRect.Height += num2;
							num2 += 10;
						}
					}
					goto IL_D0C;
				}
				this.c.X = A_1.Bounds.Right;
				Rectangle destRect2 = new Rectangle(A_1.Bounds.Right, this.c.Top, 0, this.c.Height);
				while (flag)
				{
					if (this.a(ticks))
					{
						ticks = DateTime.Now.Ticks;
						if (this.c.X > num)
						{
							this.c.X = this.b.Right - A_1.Bounds.Width;
							flag = false;
						}
						graphics.DrawImage(this.a, this.c, destRect2.Left, this.c.Top, this.c.Width, this.c.Height, GraphicsUnit.Pixel);
						graphics.DrawImage(this.b, destRect2, destRect2.Left, destRect2.Top, destRect2.Width, destRect2.Height, GraphicsUnit.Pixel);
						this.c.X = this.c.X + num2;
						destRect2.Width += num2;
						num2 += 10;
					}
				}
				goto IL_D0C;
			}
			else if (this.c.Width <= 0 || this.c.Height <= 0)
			{
				this.s = false;
			}
			else
			{
				int bottom = this.b.Bottom;
				int right = this.b.Right;
				int bottom2 = this.d.Bounds.Bottom;
				int right2 = this.d.Bounds.Right;
				this.a = new Bitmap(this.c.Width, this.c.Height, graphics);
				Graphics graphics3 = Graphics.FromImage(this.a);
				bufferedGraphics = bufferedGraphicsContext.Allocate(graphics3, new Rectangle(0, 0, empty.Width, empty.Height));
				graphics3 = bufferedGraphics.Graphics;
				this.a(graphics3, empty, true);
				bufferedGraphics.Render();
				this.p();
				this.d = A_1;
				this.d(graphics3);
				try
				{
					this.d(graphics3, A_1);
				}
				catch
				{
					this.a(true);
					bufferedGraphics.Dispose();
					this.s = false;
					return;
				}
				this.b = new Bitmap(this.c.Width, this.c.Height, graphics);
				graphics3.Dispose();
				graphics3 = Graphics.FromImage(this.b);
				bufferedGraphics = bufferedGraphicsContext.Allocate(graphics3, new Rectangle(0, 0, this.c.Width, this.c.Height));
				graphics3 = bufferedGraphics.Graphics;
				this.a(graphics3, this.a, true);
				bufferedGraphics.Render();
				graphics3.Dispose();
				graphics.Clip = new Region(empty);
				this.c.X = 0;
				this.c.Y = 0;
				if (this.y)
				{
					bottom = this.a.Bottom;
					right = this.a.Right;
				}
				int num3 = 10;
				if (!flag2)
				{
					Rectangle destRect3 = new Rectangle(this.c.Left, bottom, this.c.Width, this.c.Height);
					while (flag)
					{
						if (this.a(ticks))
						{
							ticks = DateTime.Now.Ticks;
							if (destRect3.Y < this.b.Top)
							{
								flag = false;
								destRect3.Y = this.b.Top;
							}
							graphics.DrawImage(this.a, this.c);
							graphics.DrawImage(this.b, destRect3, destRect3.Left, bottom2, destRect3.Width, destRect3.Height, GraphicsUnit.Pixel);
							this.c.Y = this.c.Y - num3;
							destRect3.Y -= num3;
							num3 += 10;
						}
					}
					goto IL_D0C;
				}
				Rectangle destRect4 = new Rectangle(right, this.c.Top, this.c.Width, this.c.Height);
				while (flag)
				{
					if (this.a(ticks))
					{
						ticks = DateTime.Now.Ticks;
						if (destRect4.X < this.b.Left)
						{
							flag = false;
							destRect4.X = this.b.Left;
						}
						graphics.DrawImage(this.a, this.c);
						graphics.DrawImage(this.b, destRect4, right2, destRect4.Top, destRect4.Width, destRect4.Height, GraphicsUnit.Pixel);
						this.c.X = this.c.X - num3;
						destRect4.X -= num3;
						num3 += 10;
					}
				}
				goto IL_D0C;
			}
			return;
			IL_D0C:
			this.b.Visible = true;
			this.a.Visible = true;
			this.p();
			this.a.Dispose();
			this.b.Dispose();
			graphics.Dispose();
			bufferedGraphics.Dispose();
			this.s = false;
			base.Invalidate();
			base.Update();
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000B7C4 File Offset: 0x000099C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public ButtonBarGroupCollection Groups
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000B7CC File Offset: 0x000099CC
		internal void a(ButtonBarGroupCollection A_1)
		{
			this.a = A_1;
			this.a(true);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000B7DC File Offset: 0x000099DC
		internal void y()
		{
			this.t = false;
			base.Invalidate();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000B7EC File Offset: 0x000099EC
		internal void f(ButtonBarGroup A_1)
		{
			if (!A_1.Container)
			{
				if (A_1.ContainerControl != null)
				{
					A_1.ContainerControl.Dispose();
					A_1.ContainerControl = null;
				}
			}
			else if (A_1.ContainerControl == null)
			{
				ButtonBarContainerControl buttonBarContainerControl = new ButtonBarContainerControl(this, A_1);
				A_1.ContainerControl = buttonBarContainerControl;
				buttonBarContainerControl.Bounds = Rectangle.Empty;
				if (base.Container != null)
				{
					base.Container.Add(buttonBarContainerControl);
				}
				base.Controls.Add(buttonBarContainerControl);
			}
			else if (A_1.ContainerControl.a == null)
			{
				A_1.ContainerControl.a = A_1;
				A_1.ContainerControl.a = this;
			}
			this.a(true);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000B88D File Offset: 0x00009A8D
		internal void a(bool A_1)
		{
			this.f(null);
			if (A_1)
			{
				this.c = null;
			}
			this.u = false;
			this.t = false;
			base.Invalidate(base.ClientRectangle, true);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000B8BB File Offset: 0x00009ABB
		internal void z()
		{
			base.Invalidate();
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x0000B8C3 File Offset: 0x00009AC3
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x0000B8F4 File Offset: 0x00009AF4
		[Description("The color of the border of the control and headers when its border style is flat.")]
		[Category("Appearance")]
		public Color FlatBorderColor
		{
			get
			{
				if (!this.b.IsEmpty)
				{
					return this.b;
				}
				if (this.a != null)
				{
					return this.a.ControlDarkColor;
				}
				return SystemColors.ControlDark;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.a.g(value);
					if (this.b != null)
					{
						this.b.a.g(this.FlatBorderColor);
						this.b.Invalidate();
					}
					if (this.a != null)
					{
						this.a.a.g(this.FlatBorderColor);
						this.a.Invalidate();
					}
					base.Invalidate(base.ClientRectangle);
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000B980 File Offset: 0x00009B80
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000B990 File Offset: 0x00009B90
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = Color.Empty;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000B99D File Offset: 0x00009B9D
		private ButtonBarGroup A()
		{
			return this.b;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000B9A8 File Offset: 0x00009BA8
		private void g(ButtonBarGroup A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.a = ItemState.Normal;
					base.Invalidate(this.b.Bounds);
				}
				this.b = A_1;
				if (this.b != null)
				{
					if (this.b.a != ItemState.Selected)
					{
						this.b.a = ItemState.Focus;
					}
					base.Invalidate(this.b.Bounds);
				}
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000BA1D File Offset: 0x00009C1D
		private ButtonBarItem B()
		{
			return this.d;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000BA28 File Offset: 0x00009C28
		private void f(ButtonBarItem A_1)
		{
			if (A_1 != this.d)
			{
				if (this.d != null)
				{
					if (this.d.a == ItemState.SelectedFocus || (this.d.a == ItemState.Selected && this.i))
					{
						this.d.a = ItemState.Selected;
					}
					else
					{
						this.d.a = ItemState.Normal;
					}
					if (this.a != null)
					{
						this.a.a();
						this.a.b();
						this.a = null;
					}
					this.g(this.d);
				}
				this.d = A_1;
				if (this.d != null && this.d != this.a.Tag)
				{
					if ((this.d == this.e && this.i) || this.d.a == ItemState.SelectedFocus)
					{
						if (this.i)
						{
							this.d.a = ItemState.SelectedFocus;
						}
						else
						{
							this.d.a = ItemState.Selected;
						}
					}
					else
					{
						this.d.a = ItemState.Focus;
					}
					if (this.d.View == ButtonBarView.SmallIcons)
					{
						this.t = false;
						if (this.d.a > this.d.c().Width)
						{
							SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
							securityPermission.Assert();
							try
							{
								try
								{
									this.a = new JNSK(this.d, this.d.a, this.d.c().Height);
									Graphics graphics = this.a.a();
									graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
									this.b = new Point(-this.d.c().X, -this.d.c().Y);
									graphics.TranslateTransform((float)(-(float)this.d.c().X), (float)(-(float)this.d.c().Y));
									Rectangle rectangle = new Rectangle(this.d.c().X, this.d.c().Y, this.d.a, this.d.c().Height);
									ButtonBarStateStyles a_ = this.ItemsStateStyles.a(this.d.Group.ItemsStateStyles);
									ButtonBarFormatStyle buttonBarFormatStyle = this.a(this.d, a_);
									ButtonBarFormatStyle buttonBarFormatStyle2 = this.L();
									ButtonBarFormatStyle a_2 = buttonBarFormatStyle2.a(this.b);
									buttonBarFormatStyle = buttonBarFormatStyle.a(a_2);
									if (buttonBarFormatStyle.BackColor.IsEmpty)
									{
										buttonBarFormatStyle.BackColor = this.N();
									}
									Rectangle rectangle2 = new Rectangle(this.b.X, this.b.Y, rectangle.Width, this.b.Height);
									this.a(graphics, rectangle2, buttonBarFormatStyle.b(rectangle2), rectangle);
									this.a = false;
									this.a(graphics, this.d, rectangle, buttonBarFormatStyle, true);
									this.a = true;
									buttonBarFormatStyle.d();
									graphics.Dispose();
									Point a_3 = this.d.c().Location;
									a_3 = base.PointToScreen(a_3);
									this.a.a(a_3);
								}
								catch
								{
									this.g(this.d);
								}
								return;
							}
							finally
							{
								CodeAccessPermission.RevertAssert();
							}
						}
						this.g(this.d);
						return;
					}
					this.g(this.d);
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0000BDE4 File Offset: 0x00009FE4
		// (set) Token: 0x060000BF RID: 191 RVA: 0x0000BDEC File Offset: 0x00009FEC
		[Description("The ButtonBarItem object currently selected.")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ButtonBarItem SelectedItem
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					ItemCancelEventArgs itemCancelEventArgs = new ItemCancelEventArgs(value);
					this.OnSelectingItem(itemCancelEventArgs);
					if (itemCancelEventArgs.Cancel)
					{
						value.a = ItemState.Normal;
						value.a(false);
						base.Invalidate();
						return;
					}
					if (this.e != null)
					{
						this.e.a = ItemState.Normal;
						this.e.a(false);
						base.Invalidate(Rectangle.Inflate(this.e.c(), 4, 4));
						base.Update();
					}
					this.e = value;
					if (this.e != null)
					{
						this.e.a(true);
					}
					EventArgs eventArgs = new EventArgs();
					this.OnItemSelected(eventArgs);
					if (this.e != null)
					{
						if (this.e.a.a() != this.d)
						{
							this.SelectedGroup = this.e.a.a();
							base.Update();
						}
						if (this.i)
						{
							this.e.a = ItemState.Selected;
						}
						this.EnsureVisible(this.e);
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x0000BEF8 File Offset: 0x0000A0F8
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x0000BF00 File Offset: 0x0000A100
		[DefaultValue(DragMode.Automatic)]
		[Category("Behavior")]
		public DragMode DragMode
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

		// Token: 0x060000C2 RID: 194 RVA: 0x0000BF0C File Offset: 0x0000A10C
		public void EnsureVisible(ButtonBarItem item)
		{
			if (!base.Visible || !item.Visible || item.ButtonBar != this || !item.Group.Visible)
			{
				return;
			}
			if (!this.u)
			{
				Graphics graphics = base.CreateGraphics();
				this.d(graphics);
				graphics.Dispose();
			}
			if (this.c == null)
			{
				base.Update();
				if (this.c == null)
				{
					return;
				}
			}
			if (this.d != item.Group)
			{
				this.SelectedGroup = item.Group;
				base.Update();
			}
			if (!this.t)
			{
				Graphics graphics2 = base.CreateGraphics();
				this.d(graphics2, this.SelectedGroup);
				graphics2.Dispose();
			}
			if (this.a == ButtonBarOrientation.Vertical)
			{
				while (item.g() > this.b.Bottom)
				{
					this.r();
				}
				while (item.c().Top < this.b.Top)
				{
					this.q();
				}
			}
			else
			{
				while (item.c().Right > this.b.Right)
				{
					this.r();
				}
				while (item.c().Left < this.b.Left)
				{
					this.q();
				}
			}
			base.Invalidate();
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000C048 File Offset: 0x0000A248
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x0000C050 File Offset: 0x0000A250
		[Browsable(false)]
		[Description("The ButtonBarGroup object currently selected.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ButtonBarGroup SelectedGroup
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value != this.d)
				{
					if (value == null && this.a.Count > 0)
					{
						throw new ArgumentNullException();
					}
					GroupCancelEventArgs groupCancelEventArgs = new GroupCancelEventArgs(value);
					this.OnSelectingGroup(groupCancelEventArgs);
					if (groupCancelEventArgs.Cancel)
					{
						this.v = false;
						return;
					}
					this.v = true;
					if (this.d != null)
					{
						this.d.a(false);
					}
					this.d = value;
					EventArgs eventArgs = new EventArgs();
					this.c = null;
					if (this.d != null)
					{
						this.d.a(true);
					}
					this.f(null);
					this.OnGroupSelected(eventArgs);
					if (this.d != null && !this.d.Visible)
					{
						this.a(this.d, false);
					}
					this.a(true);
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x0000C118 File Offset: 0x0000A318
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000C120 File Offset: 0x0000A320
		[Category("Appearance")]
		[Description("Determines the appearance of the groups' headers in the ButtonBar.")]
		[DefaultValue(GroupAppearance.Light3D)]
		public GroupAppearance GroupAppearance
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
					if (this.b != null)
					{
						this.b.b(value);
					}
					if (this.a != null)
					{
						this.a.b(value);
					}
					this.a(false);
				}
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000C16C File Offset: 0x0000A36C
		internal BorderStyle C()
		{
			if (this.BorderStyle == BorderStyle.None)
			{
				return this.BorderStyle;
			}
			if (JNSJ.a(this.c(ThemedArea.Border)))
			{
				return BorderStyle.Flat;
			}
			return this.BorderStyle;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x0000C194 File Offset: 0x0000A394
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000C19C File Offset: 0x0000A39C
		[Category("Appearance")]
		[DefaultValue(BorderStyle.Light3D)]
		[Description("The ButtonBar's border style.")]
		public BorderStyle BorderStyle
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
					if (this.b != null)
					{
						this.b.a(value);
					}
					if (this.a != null)
					{
						this.a.a(value);
					}
					this.a(false);
				}
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000C1E8 File Offset: 0x0000A3E8
		private Image D()
		{
			if (this.d != null && this.d.BackgroundImage != null)
			{
				return this.d.BackgroundImage;
			}
			if (this.BackgroundImage != null)
			{
				return this.BackgroundImage;
			}
			return null;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000C21B File Offset: 0x0000A41B
		private ImageDrawMode E()
		{
			if (this.d != null && this.SelectedGroup.BackgroundImage != null)
			{
				return this.d.BackGroundImageDrawMode;
			}
			return this.a;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000C244 File Offset: 0x0000A444
		internal bool a(ThemedArea A_1)
		{
			return this.c(A_1) == VisualStyle.Office2007 || (this.w && (this.ThemedAreas & A_1) != ThemedArea.None);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000C267 File Offset: 0x0000A467
		private bool F()
		{
			return this.w;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000C26F File Offset: 0x0000A46F
		private void b(bool A_1)
		{
			if (this.w != A_1)
			{
				this.w = A_1;
				this.a(false);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000CF RID: 207 RVA: 0x0000C288 File Offset: 0x0000A488
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x0000C290 File Offset: 0x0000A490
		[Description("Indicates the default percentage of the BlendColor to use with the ButtonBarFormatStyle objects associated with this ButtonBar.")]
		[DefaultValue(0f)]
		[Category("Appearance")]
		public float DefaultBlend
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0f || value > 1f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000C2C0 File Offset: 0x0000A4C0
		protected override void OnPaint(PaintEventArgs e)
		{
			long num = DateTime.Now.Ticks;
			if (e.ClipRectangle == Rectangle.Empty)
			{
				base.OnPaint(e);
				return;
			}
			if (this.ThemedAreas != ThemedArea.None && JNSL.a(JNSJ.a(this.VisualStyle)))
			{
				this.b(true);
			}
			else
			{
				this.b(false);
			}
			if (this.a == null && (this.w || this.VisualStyle == VisualStyle.Office2007))
			{
				this.a = new JNSL(this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			this.b = Point.Empty;
			this.a(e.Graphics, e.ClipRectangle, true);
			this.G();
			this.p();
			num = DateTime.Now.Ticks - num;
			base.OnPaint(e);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000C396 File Offset: 0x0000A596
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.a(false);
			base.Update();
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000C3AC File Offset: 0x0000A5AC
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x0000C3AE File Offset: 0x0000A5AE
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x0000C3B6 File Offset: 0x0000A5B6
		[Category("Behavior")]
		[DefaultValue(ButtonBarOrientation.Vertical)]
		[Description("Specifies the orientation of the ButtonBar control.")]
		public ButtonBarOrientation Orientation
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
					this.b.a(this.a);
					this.a.a(this.a);
					this.a(true);
				}
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000C3F4 File Offset: 0x0000A5F4
		internal void a(Graphics A_1, ButtonBarFormatStyle A_2, string A_3, Font A_4, JNSI A_5, Rectangle A_6, bool A_7, AlphaMode A_8)
		{
			if (A_7)
			{
				Brush brush;
				if (this.I() != null)
				{
					brush = A_2.a(this.I().GrayTextColor);
				}
				else
				{
					brush = A_2.a(SystemColors.GrayText);
				}
				if (brush != null)
				{
					A_5.a(A_1, A_3, A_6, A_4, brush);
					brush.Dispose();
					return;
				}
			}
			else
			{
				Color baseColor = A_2.BackColor;
				if (baseColor.IsEmpty)
				{
					baseColor = this.N();
				}
				Brush brush2 = JNSJ.a(ControlPaint.LightLight(baseColor), this.k, A_8);
				Brush brush3 = JNSJ.a(ControlPaint.Dark(baseColor, 0f), this.k, this.AlphaMode);
				if (!A_7 && brush2 != null && brush3 != null)
				{
					A_5.a(A_1, A_3, A_6, A_4, brush2);
					A_6.Offset(-1, -1);
					A_5.a(A_1, A_3, A_6, A_4, brush3);
					brush3.Dispose();
					brush2.Dispose();
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x0000C4CB File Offset: 0x0000A6CB
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x0000C4D3 File Offset: 0x0000A6D3
		[Category("Appearance")]
		[Description("Determines the size that images will have when drawing a group or an item in small icons view.")]
		[Localizable(true)]
		public Size SmallImageSize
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
					this.a(false);
				}
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000C4F1 File Offset: 0x0000A6F1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSmallImageSize()
		{
			return !this.a.Equals(Size.Empty);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000C511 File Offset: 0x0000A711
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSmallImageSize()
		{
			this.SmallImageSize = Size.Empty;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000DB RID: 219 RVA: 0x0000C51E File Offset: 0x0000A71E
		// (set) Token: 0x060000DC RID: 220 RVA: 0x0000C526 File Offset: 0x0000A726
		[Localizable(true)]
		[Description("Determines the size that images will have when drawing an item in large icons view.")]
		[Category("Appearance")]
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
					this.a(false);
				}
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000C544 File Offset: 0x0000A744
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeImageSize()
		{
			return !this.b.Equals(Size.Empty);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000C564 File Offset: 0x0000A764
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeImageSize()
		{
			this.LargeImageSize = Size.Empty;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000C571 File Offset: 0x0000A771
		internal void a(DrawButtonBarAreaEventArgs A_1)
		{
			this.OnDrawButtonBarArea(A_1);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000C57C File Offset: 0x0000A77C
		private ButtonBarFormatStyle a(ButtonBarArea A_1, object A_2)
		{
			if (A_1 == ButtonBarArea.GroupHeader)
			{
				ButtonBarGroup a_ = (ButtonBarGroup)A_2;
				return this.h(a_);
			}
			if (A_1 == ButtonBarArea.Item)
			{
				ButtonBarItem buttonBarItem = (ButtonBarItem)A_2;
				ButtonBarGroup group = buttonBarItem.Group;
				ButtonBarStateStyles a_2 = this.b.a(group.ItemsStateStyles);
				return this.a(buttonBarItem, a_2);
			}
			ButtonBarGroup buttonBarGroup = A_2 as ButtonBarGroup;
			if (buttonBarGroup != null)
			{
				return this.b.a(buttonBarGroup.BackgroundFormatStyle);
			}
			return this.L();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000C5F0 File Offset: 0x0000A7F0
		internal Brush b(ButtonBarArea A_1, object A_2)
		{
			if (A_1 == ButtonBarArea.Background)
			{
				ButtonBarFormatStyle buttonBarFormatStyle = this.L().a(this.b);
				return buttonBarFormatStyle.b(this.b);
			}
			if (A_1 == ButtonBarArea.GroupHeader)
			{
				ButtonBarFormatStyle buttonBarFormatStyle2 = this.a(A_1, A_2);
				ButtonBarGroup buttonBarGroup = A_2 as ButtonBarGroup;
				if (buttonBarFormatStyle2 != null)
				{
					return buttonBarFormatStyle2.a(buttonBarGroup.Bounds);
				}
				return null;
			}
			else
			{
				if (A_1 == ButtonBarArea.Item)
				{
					ButtonBarItem buttonBarItem = (ButtonBarItem)A_2;
					ButtonBarFormatStyle buttonBarFormatStyle3 = this.a(A_1, A_2);
					return buttonBarFormatStyle3.a(buttonBarItem.c());
				}
				ButtonBarFormatStyle buttonBarFormatStyle4 = this.a(A_1, A_2);
				return buttonBarFormatStyle4.a(this.b);
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000C680 File Offset: 0x0000A880
		internal Color c(ButtonBarArea A_1, object A_2)
		{
			if (A_1 == ButtonBarArea.Background)
			{
				return this.N();
			}
			ButtonBarFormatStyle buttonBarFormatStyle = this.a(A_1, A_2);
			return buttonBarFormatStyle.BackColor;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000C6A8 File Offset: 0x0000A8A8
		internal Brush d(ButtonBarArea A_1, object A_2)
		{
			ButtonBarFormatStyle buttonBarFormatStyle = this.a(A_1, A_2);
			return buttonBarFormatStyle.a(this.M());
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000C6CC File Offset: 0x0000A8CC
		internal Color e(ButtonBarArea A_1, object A_2)
		{
			ButtonBarFormatStyle buttonBarFormatStyle = this.a(A_1, A_2);
			return buttonBarFormatStyle.a(this.M());
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000C6F0 File Offset: 0x0000A8F0
		internal void a(Graphics A_1, ButtonBarArea A_2, object A_3)
		{
			if (A_2 == ButtonBarArea.Background)
			{
				this.a(A_1, base.ClientRectangle, false);
				return;
			}
			if (A_2 == ButtonBarArea.GroupHeader)
			{
				ButtonBarGroup buttonBarGroup = A_3 as ButtonBarGroup;
				ButtonBarFormatStyle buttonBarFormatStyle = this.a(A_2, A_3);
				this.a(A_1, buttonBarGroup, buttonBarGroup.Bounds, buttonBarFormatStyle, false);
				buttonBarFormatStyle.d();
				return;
			}
			ButtonBarFormatStyle buttonBarFormatStyle2 = this.a(A_2, A_3);
			if (A_2 == ButtonBarArea.GroupBackground)
			{
				Region clip = A_1.Clip;
				Region region = new Region(this.b);
				A_1.Clip = region;
				if (this.y)
				{
					Rectangle rectangle = this.b;
					if (this.a == ButtonBarOrientation.Horizontal)
					{
						rectangle.Width = this.a.Right - this.b.Left;
					}
					else
					{
						rectangle.Height = this.a.Bottom - this.b.Top;
					}
					region.Dispose();
					region = new Region(rectangle);
					A_1.Clip = region;
					this.a(A_1, rectangle, buttonBarFormatStyle2.b(rectangle), this.b);
				}
				else
				{
					this.a(A_1, this.b, buttonBarFormatStyle2.b(this.b), this.b);
				}
				A_1.Clip = clip;
				if (region != null)
				{
					region.Dispose();
				}
			}
			else
			{
				ButtonBarItem buttonBarItem = A_3 as ButtonBarItem;
				if (buttonBarItem != null)
				{
					ButtonBarGroup group = buttonBarItem.Group;
					if (group.View == ButtonBarView.SmallIcons)
					{
						this.a(A_1, buttonBarItem, buttonBarItem.c(), buttonBarFormatStyle2, false);
					}
					else
					{
						this.a(A_1, buttonBarItem, buttonBarFormatStyle2, false);
					}
				}
			}
			buttonBarFormatStyle2.d();
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000C86C File Offset: 0x0000AA6C
		private void a(Graphics A_1, ButtonBarGroup A_2, Rectangle A_3, ButtonBarFormatStyle A_4, bool A_5)
		{
			long num = DateTime.Now.Ticks;
			VisualStyle visualStyle = this.c(ThemedArea.Groups);
			Brush brush = null;
			Brush brush2 = null;
			bool flag = true;
			Rectangle empty = Rectangle.Empty;
			Rectangle rectangle = A_3;
			rectangle.Inflate(-2, -2);
			bool flag2 = false;
			rectangle.X += 2;
			rectangle.Width -= 2;
			bool flag3 = false;
			if (this.a == ButtonBarOrientation.Horizontal)
			{
				flag3 = true;
			}
			bool flag4 = false;
			bool flag5 = A_2.Enabled && base.Enabled;
			float a_ = 90f;
			GroupAppearance groupAppearance = this.a;
			Rectangle empty2 = Rectangle.Empty;
			if (A_2.a == ItemState.Focus)
			{
				flag4 = true;
				if (this.a == GroupAppearance.Light3D && !JNSJ.a(visualStyle))
				{
					groupAppearance = GroupAppearance.Standard;
				}
			}
			else if (A_2.a == ItemState.Selected || A_2.a == ItemState.SelectedFocus)
			{
				if (!JNSJ.a(visualStyle))
				{
					flag2 = true;
				}
				else if (visualStyle == VisualStyle.Office2007)
				{
					flag2 = true;
				}
				else
				{
					flag4 = true;
				}
			}
			this.a.a(A_4.BackColor);
			BorderFlags borderFlags = BorderFlags.None;
			if ((!flag4 && groupAppearance == GroupAppearance.PopUp) || groupAppearance == GroupAppearance.Flat || JNSJ.a(visualStyle))
			{
				if (this.a == ButtonBarOrientation.Vertical)
				{
					if (A_2.a == 0 && this.C() == BorderStyle.None)
					{
						borderFlags |= BorderFlags.Top;
					}
					if (this.C() == BorderStyle.None)
					{
						borderFlags |= BorderFlags.Left;
					}
					if (A_3.Top == this.b.Bottom)
					{
						borderFlags |= BorderFlags.Top;
					}
					if ((this.C() != BorderStyle.Flat && A_3.Bottom == this.a.Bottom) || A_3.Bottom != this.a.Bottom)
					{
						borderFlags |= BorderFlags.Bottom;
					}
					if (A_3.Right != this.a.Right || (this.C() != BorderStyle.Flat && !JNSJ.a(visualStyle)))
					{
						borderFlags |= BorderFlags.Right;
					}
				}
				else
				{
					if (A_2.a == 0 && this.C() == BorderStyle.None)
					{
						borderFlags |= BorderFlags.Left;
					}
					if (this.C() == BorderStyle.None)
					{
						borderFlags |= BorderFlags.Bottom;
					}
					if (A_3.Left == this.b.Right)
					{
						borderFlags |= BorderFlags.Left;
					}
					if ((this.C() != BorderStyle.Flat && A_3.Right == this.a.Right) || A_3.Right != this.a.Right)
					{
						borderFlags |= BorderFlags.Right;
					}
					if (A_3.Top == this.a.Top && this.BorderStyle == BorderStyle.None)
					{
						borderFlags |= BorderFlags.Top;
					}
				}
				if (!this.a(ThemedArea.Groups))
				{
					if (JNSJ.a(visualStyle))
					{
						this.a.a(A_1, A_3, flag4, flag2, GroupAppearance.Flat, borderFlags, A_4);
					}
					else
					{
						this.a.a(A_1, A_3, flag4, flag2, groupAppearance, borderFlags, A_4);
					}
				}
			}
			else
			{
				borderFlags = BorderFlags.All;
				if (!this.a(ThemedArea.Groups))
				{
					this.a.a(A_1, A_3, flag4, flag2, groupAppearance, borderFlags, A_4);
				}
			}
			if (!flag)
			{
				brush.Dispose();
				flag = true;
			}
			Image image = this.d(A_2);
			if (image != null || A_2.Icon != null)
			{
				Size size = this.a(A_2);
				int height = size.Height;
				int width = size.Width;
				int num2 = (A_3.Height - height) / 2 + A_3.Top;
				int num3 = (A_3.Width - width) / 2;
				if (A_2.ImageAlignment == Alignment.Near)
				{
					if (!flag3)
					{
						empty2 = new Rectangle(A_3.Left + 5, num2, width, height);
						rectangle.X = empty2.Right + 4;
						rectangle.Width -= empty2.Width + 9;
					}
					else
					{
						empty2 = new Rectangle(num3, A_3.Top + 4, width, height);
						rectangle.Y = empty2.Bottom + 4;
						rectangle.Height -= empty2.Height + 8;
					}
				}
				else if (A_2.ImageAlignment == Alignment.Far)
				{
					if (!flag3)
					{
						empty2 = new Rectangle(A_3.Right - width - 5, num2, width, height);
						rectangle.Width -= empty2.Width + 9;
					}
					else
					{
						empty2 = new Rectangle(num3, A_3.Bottom - height - 4, width, height);
						if (A_2.TextAlignment == Alignment.Far)
						{
							rectangle.Height = empty2.Top - 4;
						}
						rectangle.Height -= empty2.Height + 8;
					}
				}
				else
				{
					empty2 = new Rectangle(num3, num2, width, height);
				}
				if (flag2)
				{
					empty2.Offset(1, 1);
					rectangle.Offset(1, 1);
				}
				if (!this.a(ThemedArea.Groups))
				{
					int num4 = this.c(A_2);
					if (num4 == -1)
					{
						num4 = this.b(A_2);
					}
					JNSJ.a(A_1, A_2.Icon, image, num4, this.b, flag5, empty2, A_4.BackColor);
				}
			}
			JNSI jnsi = new JNSI(!this.UseCompatibleTextRendering);
			if (A_2.TextAlignment == Alignment.Near)
			{
				jnsi.a(StringAlignment.Near);
			}
			else if (A_2.TextAlignment == Alignment.Far)
			{
				jnsi.a(StringAlignment.Far);
			}
			else
			{
				jnsi.a(StringAlignment.Center);
			}
			jnsi.b(StringAlignment.Center);
			jnsi.a(StringTrimming.EllipsisCharacter);
			if (flag3)
			{
				a_ = 0f;
				if (A_5)
				{
					jnsi.d(true);
					if (!this.a(ThemedArea.Groups))
					{
						this.a(A_1, A_2, rectangle, jnsi, A_4);
						jnsi.c();
						return;
					}
				}
			}
			Font font = A_4.a(this.Font);
			if (this.a(ThemedArea.Groups))
			{
				if (this.a == null)
				{
					this.a = new JNSL(this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
				}
				this.a.a(A_1, A_3, empty2, rectangle, font, A_2.Text, flag4, flag2, image, A_2.Icon, flag5, jnsi, A_4.a(this.M()), a_, A_5, visualStyle, borderFlags);
				if (!flag5 && A_5)
				{
					rectangle.Offset(1, 1);
					this.a(A_1, A_4, A_2.Text, font, jnsi, rectangle, false, A_4.ForeColorAlphaMode);
				}
			}
			else if (A_5)
			{
				if (flag5)
				{
					jnsi.a(A_1, A_2.Text, rectangle, font, A_4.a(this.M()));
				}
				else
				{
					rectangle.Offset(1, 1);
					bool a_2 = false;
					if (this.a == GroupAppearance.Flat)
					{
						a_2 = true;
					}
					this.a(A_1, A_4, A_2.Text, font, jnsi, rectangle, a_2, A_4.ForeColorAlphaMode);
				}
			}
			jnsi.c();
			if (!flag)
			{
				brush2.Dispose();
			}
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000CEE0 File Offset: 0x0000B0E0
		private void g(ButtonBarItem A_1)
		{
			if (this.d != null)
			{
				base.Invalidate(A_1.c());
				if (this.d.View == ButtonBarView.LargeIcons)
				{
					base.Invalidate(A_1.b());
				}
				base.Update();
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000CF16 File Offset: 0x0000B116
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x0000CF1E File Offset: 0x0000B11E
		[Description("Indicates whether the image of the items should be painted with a shadow when the mouse hovers over them.")]
		[Category("Behavior")]
		[DefaultValue(false)]
		public bool ShadowOnHover
		{
			get
			{
				return this.x;
			}
			set
			{
				if (value != this.x)
				{
					this.x = value;
				}
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000CF30 File Offset: 0x0000B130
		public ButtonBarLayout FindLayout(string key)
		{
			return this.a(this.Layouts, key);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000CF40 File Offset: 0x0000B140
		private ButtonBarLayout a(ButtonBarLayoutCollection A_1, string A_2)
		{
			foreach (object obj in A_1)
			{
				ButtonBarLayout buttonBarLayout = (ButtonBarLayout)obj;
				if (string.Compare(buttonBarLayout.Key, A_2, true, CultureInfo.InvariantCulture) == 0)
				{
					return buttonBarLayout;
				}
				ButtonBarLayout buttonBarLayout2 = this.a(buttonBarLayout.ChildLayouts, A_2);
				if (buttonBarLayout2 != null)
				{
					return buttonBarLayout2;
				}
			}
			return null;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000CFC0 File Offset: 0x0000B1C0
		internal void a(Graphics A_1, Rectangle A_2, Rectangle A_3)
		{
			if (this.a(ThemedArea.Background))
			{
				this.a(A_1, A_2, null, A_3);
				return;
			}
			if (this.d != null)
			{
				ButtonBarFormatStyle buttonBarFormatStyle = this.L();
				ButtonBarFormatStyle buttonBarFormatStyle2 = buttonBarFormatStyle.a(this.GroupsBackgroundFormatStyle);
				ButtonBarFormatStyle buttonBarFormatStyle3 = buttonBarFormatStyle2.a(this.SelectedGroup.BackgroundFormatStyle);
				this.a(A_1, A_2, buttonBarFormatStyle3.b(A_2), A_3);
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000D020 File Offset: 0x0000B220
		private void a(Graphics A_1, Rectangle A_2, Brush A_3, Rectangle A_4)
		{
			if (this.a(ThemedArea.Background))
			{
				Rectangle rect = Rectangle.Intersect(A_4, A_2);
				if (rect.Width == 0 || rect.Height == 0)
				{
					return;
				}
				if (this.a == null)
				{
					this.a = new JNSL(this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
				}
				VisualStyle a_ = this.c(ThemedArea.Background);
				float a_2 = 0f;
				if (this.a == ButtonBarOrientation.Horizontal)
				{
					a_2 = 90f;
				}
				Brush brush = this.a.a(this.a, a_, a_2);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rect);
					brush.Dispose();
					return;
				}
			}
			else
			{
				Rectangle rectangle = Rectangle.Intersect(A_4, A_2);
				if (rectangle.Width == 0 || rectangle.Height == 0)
				{
					return;
				}
				if (A_3 != null)
				{
					A_1.FillRectangle(A_3, rectangle);
				}
				Image image = this.D();
				ImageDrawMode imageDrawMode = this.E();
				if (image != null)
				{
					switch (imageDrawMode)
					{
					case ImageDrawMode.Stretched:
						this.c(A_1, image, A_2, rectangle);
						return;
					case ImageDrawMode.Tiled:
						this.a(A_1, image, A_2, rectangle);
						break;
					case ImageDrawMode.Centered:
						this.b(A_1, image, A_2, rectangle);
						return;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000D140 File Offset: 0x0000B340
		private void a(Graphics A_1, Image A_2, Rectangle A_3, Rectangle A_4)
		{
			int i = A_3.X;
			for (int j = A_3.Y; j < A_3.Bottom; j += A_2.Height)
			{
				while (i < A_3.Right)
				{
					Rectangle destRect = new Rectangle(i, j, A_2.Width, A_2.Height);
					A_1.DrawImage(A_2, destRect, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel);
					i += A_2.Width;
				}
				i = A_3.X;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000D1BC File Offset: 0x0000B3BC
		private void b(Graphics A_1, Image A_2, Rectangle A_3, Rectangle A_4)
		{
			int num = A_3.X + (A_3.Width - A_2.Width) / 2;
			int num2 = A_3.Y + (A_3.Height - A_2.Height) / 2;
			A_1.DrawImage(A_2, new Rectangle(num, num2, A_2.Width, A_2.Height), 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000D224 File Offset: 0x0000B424
		private void c(Graphics A_1, Image A_2, Rectangle A_3, Rectangle A_4)
		{
			A_1.DrawImage(A_2, A_3, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel);
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000F1 RID: 241 RVA: 0x0000D23D File Offset: 0x0000B43D
		// (remove) Token: 0x060000F2 RID: 242 RVA: 0x0000D250 File Offset: 0x0000B450
		[Description("Event fired when a new ButtonBarGroup is about to be selected by either a programmatic modification or user interaction.")]
		public event GroupCancelEventHandler SelectingGroup
		{
			add
			{
				base.Events.AddHandler(ButtonBar.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonBar.b, value);
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000D264 File Offset: 0x0000B464
		protected virtual void OnSelectingGroup(GroupCancelEventArgs e)
		{
			GroupCancelEventHandler groupCancelEventHandler = base.Events[ButtonBar.b] as GroupCancelEventHandler;
			if (groupCancelEventHandler != null)
			{
				groupCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000F4 RID: 244 RVA: 0x0000D292 File Offset: 0x0000B492
		// (remove) Token: 0x060000F5 RID: 245 RVA: 0x0000D2A5 File Offset: 0x0000B4A5
		[Description("Event fired when a new ButtonBarGroup is selected by either a programmatic modification or user interaction.")]
		public event EventHandler GroupSelected
		{
			add
			{
				base.Events.AddHandler(ButtonBar.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonBar.c, value);
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000D2B8 File Offset: 0x0000B4B8
		protected virtual void OnGroupSelected(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ButtonBar.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000F7 RID: 247 RVA: 0x0000D2E6 File Offset: 0x0000B4E6
		// (remove) Token: 0x060000F8 RID: 248 RVA: 0x0000D2F9 File Offset: 0x0000B4F9
		[Description("Event fired when a new ButtonBarItem is about to be selected by either a programmatic modification or user interaction.")]
		public event ItemCancelEventHandler SelectingItem
		{
			add
			{
				base.Events.AddHandler(ButtonBar.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonBar.d, value);
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000D30C File Offset: 0x0000B50C
		protected virtual void OnSelectingItem(ItemCancelEventArgs e)
		{
			ItemCancelEventHandler itemCancelEventHandler = base.Events[ButtonBar.d] as ItemCancelEventHandler;
			if (itemCancelEventHandler != null)
			{
				itemCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000FA RID: 250 RVA: 0x0000D33A File Offset: 0x0000B53A
		// (remove) Token: 0x060000FB RID: 251 RVA: 0x0000D34D File Offset: 0x0000B54D
		[Description("Event fired when a new ButtonBarItem is selected by either a programmatic modification or user interaction.")]
		public event EventHandler ItemSelected
		{
			add
			{
				base.Events.AddHandler(ButtonBar.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonBar.e, value);
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000D360 File Offset: 0x0000B560
		protected virtual void OnItemSelected(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ButtonBar.e] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000FD RID: 253 RVA: 0x0000D38E File Offset: 0x0000B58E
		// (remove) Token: 0x060000FE RID: 254 RVA: 0x0000D3A1 File Offset: 0x0000B5A1
		[Description("Event fired when the user clicks on a ButtonBarItem.")]
		public event ItemEventHandler ItemClick
		{
			add
			{
				base.Events.AddHandler(ButtonBar.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonBar.f, value);
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000D3B4 File Offset: 0x0000B5B4
		protected virtual void OnItemClick(ItemEventArgs e)
		{
			ItemEventHandler itemEventHandler = base.Events[ButtonBar.f] as ItemEventHandler;
			if (itemEventHandler != null)
			{
				itemEventHandler(this, e);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000100 RID: 256 RVA: 0x0000D3E2 File Offset: 0x0000B5E2
		// (remove) Token: 0x06000101 RID: 257 RVA: 0x0000D3F5 File Offset: 0x0000B5F5
		[Description("Event fired when the user clicks on a ButtonBarGroup.")]
		public event GroupEventHandler GroupClick
		{
			add
			{
				base.Events.AddHandler(ButtonBar.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonBar.g, value);
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000D408 File Offset: 0x0000B608
		protected virtual void OnGroupClick(GroupEventArgs e)
		{
			GroupEventHandler groupEventHandler = base.Events[ButtonBar.g] as GroupEventHandler;
			if (groupEventHandler != null)
			{
				groupEventHandler(this, e);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000103 RID: 259 RVA: 0x0000D436 File Offset: 0x0000B636
		// (remove) Token: 0x06000104 RID: 260 RVA: 0x0000D449 File Offset: 0x0000B649
		[Description("Event fired when the user renamed a ButtonBarGroup.")]
		public event GroupEventHandler GroupRenamed
		{
			add
			{
				base.Events.AddHandler(ButtonBar.h, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonBar.h, value);
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000D45C File Offset: 0x0000B65C
		protected virtual void OnGroupRenamed(GroupEventArgs e)
		{
			GroupEventHandler groupEventHandler = base.Events[ButtonBar.h] as GroupEventHandler;
			if (groupEventHandler != null)
			{
				groupEventHandler(this, e);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000106 RID: 262 RVA: 0x0000D48A File Offset: 0x0000B68A
		// (remove) Token: 0x06000107 RID: 263 RVA: 0x0000D49D File Offset: 0x0000B69D
		[Description("Event fired when the user renamed a ButtonBarItem.")]
		public event ItemEventHandler ItemRenamed
		{
			add
			{
				base.Events.AddHandler(ButtonBar.i, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonBar.i, value);
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000D4B0 File Offset: 0x0000B6B0
		protected virtual void OnItemRenamed(ItemEventArgs e)
		{
			ItemEventHandler itemEventHandler = base.Events[ButtonBar.i] as ItemEventHandler;
			if (itemEventHandler != null)
			{
				itemEventHandler(this, e);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000109 RID: 265 RVA: 0x0000D4DE File Offset: 0x0000B6DE
		// (remove) Token: 0x0600010A RID: 266 RVA: 0x0000D4F1 File Offset: 0x0000B6F1
		public event DrawButtonBarAreaEventHandler DrawButtonBarArea
		{
			add
			{
				base.Events.AddHandler(ButtonBar.j, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonBar.j, value);
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000D504 File Offset: 0x0000B704
		protected virtual void OnDrawButtonBarArea(DrawButtonBarAreaEventArgs e)
		{
			DrawButtonBarAreaEventHandler drawButtonBarAreaEventHandler = base.Events[ButtonBar.j] as DrawButtonBarAreaEventHandler;
			if (drawButtonBarAreaEventHandler != null)
			{
				drawButtonBarAreaEventHandler(this, e);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600010C RID: 268 RVA: 0x0000D532 File Offset: 0x0000B732
		// (remove) Token: 0x0600010D RID: 269 RVA: 0x0000D545 File Offset: 0x0000B745
		[Description("Occurs after a layout is loaded.")]
		public event EventHandler LayoutLoad
		{
			add
			{
				base.Events.AddHandler(ButtonBar.k, value);
			}
			remove
			{
				base.Events.AddHandler(ButtonBar.k, value);
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000D558 File Offset: 0x0000B758
		protected virtual void OnLayoutLoad(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ButtonBar.k] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600010F RID: 271 RVA: 0x0000D586 File Offset: 0x0000B786
		// (remove) Token: 0x06000110 RID: 272 RVA: 0x0000D599 File Offset: 0x0000B799
		[Description("Occurs after the CurrentLayout property has changed.")]
		public event EventHandler CurrentLayoutChanged
		{
			add
			{
				base.Events.AddHandler(ButtonBar.l, value);
			}
			remove
			{
				base.Events.AddHandler(ButtonBar.l, value);
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000D5AC File Offset: 0x0000B7AC
		protected virtual void OnCurrentLayoutChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ButtonBar.l] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000112 RID: 274 RVA: 0x0000D5DA File Offset: 0x0000B7DA
		// (remove) Token: 0x06000113 RID: 275 RVA: 0x0000D5ED File Offset: 0x0000B7ED
		[Description("Occurs before the CurrentLayout property changes")]
		public event CancelEventHandler CurrentLayoutChanging
		{
			add
			{
				base.Events.AddHandler(ButtonBar.m, value);
			}
			remove
			{
				base.Events.AddHandler(ButtonBar.m, value);
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000D600 File Offset: 0x0000B800
		protected virtual void OnCurrentLayoutChanging(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[ButtonBar.m] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000D630 File Offset: 0x0000B830
		private void b(Graphics A_1, Rectangle A_2)
		{
			if (!this.j)
			{
				return;
			}
			bool flag = false;
			bool flag2 = this.a(OwnerDrawnArea.GroupHeader);
			foreach (object obj in this.a)
			{
				ButtonBarGroup buttonBarGroup = (ButtonBarGroup)obj;
				if (buttonBarGroup.Visible)
				{
					Rectangle rectangle = Rectangle.Intersect(A_2, buttonBarGroup.Bounds);
					if (rectangle.Width > 0 && rectangle.Height > 0)
					{
						ButtonBarFormatStyle buttonBarFormatStyle = this.h(buttonBarGroup);
						if (flag2)
						{
							DrawButtonBarAreaEventArgs drawButtonBarAreaEventArgs = new DrawButtonBarAreaEventArgs(A_1, this, ButtonBarArea.GroupHeader, buttonBarGroup.Bounds, buttonBarGroup);
							this.OnDrawButtonBarArea(drawButtonBarAreaEventArgs);
							flag = drawButtonBarAreaEventArgs.Handled;
						}
						if (!flag)
						{
							this.a(A_1, buttonBarGroup, buttonBarGroup.Bounds, buttonBarFormatStyle, true);
						}
						buttonBarFormatStyle.d();
					}
				}
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000D710 File Offset: 0x0000B910
		private ButtonBarFormatStyle h(ButtonBarGroup A_1)
		{
			ButtonBarStateStyles buttonBarStateStyles = this.GroupsStateStyles.a(A_1.StateStyles);
			ButtonBarFormatStyle buttonBarFormatStyle = this.L();
			buttonBarFormatStyle = buttonBarFormatStyle.a(buttonBarStateStyles.FormatStyle);
			if (!A_1.Enabled || !base.Enabled)
			{
				return buttonBarFormatStyle.a(buttonBarStateStyles.DisabledFormatStyle);
			}
			switch (A_1.a)
			{
			case ItemState.Selected:
				return buttonBarFormatStyle.a(buttonBarStateStyles.SelectedFormatStyle);
			case ItemState.Focus:
				return buttonBarFormatStyle.a(buttonBarStateStyles.HotFormatStyle);
			case ItemState.SelectedFocus:
				return buttonBarFormatStyle.a(buttonBarStateStyles.PressedFormatStyle);
			default:
				return buttonBarFormatStyle;
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000D7A8 File Offset: 0x0000B9A8
		private ButtonBarFormatStyle a(ButtonBarItem A_1, ButtonBarStateStyles A_2)
		{
			ButtonBarStateStyles buttonBarStateStyles = A_2.a(A_1.StateStyles);
			ButtonBarFormatStyle buttonBarFormatStyle = new ButtonBarFormatStyle(buttonBarStateStyles.FormatStyle);
			if (!A_1.Enabled || !A_1.Group.Enabled || !base.Enabled)
			{
				return buttonBarFormatStyle.a(buttonBarStateStyles.DisabledFormatStyle);
			}
			switch (A_1.a)
			{
			case ItemState.Selected:
				return buttonBarFormatStyle.a(buttonBarStateStyles.SelectedFormatStyle);
			case ItemState.Focus:
				return buttonBarFormatStyle.a(buttonBarStateStyles.HotFormatStyle);
			case ItemState.SelectedFocus:
				return buttonBarFormatStyle.a(buttonBarStateStyles.PressedFormatStyle);
			default:
				return buttonBarFormatStyle;
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000D840 File Offset: 0x0000BA40
		private void a(Graphics A_1, Rectangle A_2, ButtonBarStateStyles A_3, ButtonBarFormatStyle A_4)
		{
			if (this.Groups.Count <= 0)
			{
				return;
			}
			Region clip = A_1.Clip;
			Region region = new Region(this.b);
			A_1.Clip = region;
			bool flag = this.a(OwnerDrawnArea.GroupBackground);
			bool flag2 = this.a(OwnerDrawnArea.Items);
			bool flag3 = false;
			ButtonBarFormatStyle buttonBarFormatStyle = A_4.a(this.b);
			buttonBarFormatStyle = buttonBarFormatStyle.a(this.SelectedGroup.BackgroundFormatStyle);
			if (this.y)
			{
				Rectangle rectangle = this.b;
				if (this.a == ButtonBarOrientation.Horizontal)
				{
					rectangle.Width = this.a.Right - this.b.Left;
				}
				else
				{
					rectangle.Height = this.a.Bottom - this.b.Top;
				}
				region.Dispose();
				region = new Region(rectangle);
				A_1.Clip = region;
				if (flag)
				{
					DrawButtonBarAreaEventArgs drawButtonBarAreaEventArgs = new DrawButtonBarAreaEventArgs(A_1, this, ButtonBarArea.GroupBackground, rectangle, null);
					this.OnDrawButtonBarArea(drawButtonBarAreaEventArgs);
					flag3 = drawButtonBarAreaEventArgs.Handled;
				}
				if (!flag3)
				{
					this.a(A_1, rectangle, buttonBarFormatStyle.b(rectangle), A_2);
				}
				region.Dispose();
				region = new Region(this.b);
				A_1.Clip = region;
			}
			else
			{
				if (flag)
				{
					DrawButtonBarAreaEventArgs drawButtonBarAreaEventArgs2 = new DrawButtonBarAreaEventArgs(A_1, this, ButtonBarArea.GroupBackground, this.b, null);
					this.OnDrawButtonBarArea(drawButtonBarAreaEventArgs2);
					flag3 = drawButtonBarAreaEventArgs2.Handled;
				}
				if (!flag3)
				{
					this.a(A_1, this.b, buttonBarFormatStyle.b(this.b), A_2);
				}
			}
			flag3 = false;
			Rectangle rectangle2 = Rectangle.Intersect(A_2, this.b);
			if (this.d.View == ButtonBarView.SmallIcons)
			{
				using (IEnumerator enumerator = this.d.Items.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						ButtonBarItem buttonBarItem = (ButtonBarItem)obj;
						if (buttonBarItem.Visible)
						{
							if (!Rectangle.Intersect(rectangle2, buttonBarItem.c()).IsEmpty)
							{
								ButtonBarFormatStyle buttonBarFormatStyle2 = this.a(buttonBarItem, A_3);
								if (flag2)
								{
									DrawButtonBarAreaEventArgs drawButtonBarAreaEventArgs3 = new DrawButtonBarAreaEventArgs(A_1, this, ButtonBarArea.Item, buttonBarItem.c(), buttonBarItem);
									this.OnDrawButtonBarArea(drawButtonBarAreaEventArgs3);
									flag3 = drawButtonBarAreaEventArgs3.Handled;
								}
								if (!flag3)
								{
									this.a(A_1, buttonBarItem, buttonBarItem.c(), buttonBarFormatStyle2, true);
								}
								buttonBarFormatStyle2.d();
							}
						}
						else
						{
							buttonBarItem.c(Rectangle.Empty);
							buttonBarItem.b(Rectangle.Empty);
							buttonBarItem.a(Rectangle.Empty);
						}
					}
					goto IL_34E;
				}
			}
			foreach (object obj2 in this.d.Items)
			{
				ButtonBarItem buttonBarItem2 = (ButtonBarItem)obj2;
				if (buttonBarItem2.Visible)
				{
					if (!Rectangle.Intersect(rectangle2, Rectangle.Union(buttonBarItem2.c(), buttonBarItem2.b())).IsEmpty)
					{
						ButtonBarFormatStyle buttonBarFormatStyle2 = this.a(buttonBarItem2, A_3);
						if (flag2)
						{
							DrawButtonBarAreaEventArgs drawButtonBarAreaEventArgs4 = new DrawButtonBarAreaEventArgs(A_1, this, ButtonBarArea.Item, buttonBarItem2.c(), buttonBarItem2);
							this.OnDrawButtonBarArea(drawButtonBarAreaEventArgs4);
							flag3 = drawButtonBarAreaEventArgs4.Handled;
						}
						if (!flag3)
						{
							this.a(A_1, buttonBarItem2, buttonBarFormatStyle2, true);
						}
						buttonBarFormatStyle2.d();
					}
				}
				else
				{
					buttonBarItem2.c(Rectangle.Empty);
					buttonBarItem2.b(Rectangle.Empty);
					buttonBarItem2.a(Rectangle.Empty);
				}
			}
			IL_34E:
			A_1.Clip = clip;
			region.Dispose();
			region = null;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000DBC8 File Offset: 0x0000BDC8
		private ButtonBarItem i(ButtonBarGroup A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			foreach (object obj in A_1.Items)
			{
				ButtonBarItem buttonBarItem = (ButtonBarItem)obj;
				if (buttonBarItem.Visible)
				{
					return buttonBarItem;
				}
			}
			return null;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000DC30 File Offset: 0x0000BE30
		private ButtonBarItem j(ButtonBarGroup A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			for (int i = A_1.Items.Count - 1; i >= 0; i--)
			{
				ButtonBarItem buttonBarItem = A_1.Items[i];
				if (buttonBarItem.Visible)
				{
					return buttonBarItem;
				}
			}
			return null;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000DC74 File Offset: 0x0000BE74
		private ButtonBarItem b(int A_1)
		{
			ButtonBarGroup buttonBarGroup = this.d;
			if (buttonBarGroup == null)
			{
				return null;
			}
			for (int i = A_1 + 1; i < buttonBarGroup.Items.Count; i++)
			{
				ButtonBarItem buttonBarItem = buttonBarGroup.Items[i];
				if (buttonBarItem.Visible)
				{
					return buttonBarItem;
				}
			}
			return null;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
		private ButtonBarItem c(int A_1)
		{
			ButtonBarGroup buttonBarGroup = this.d;
			if (buttonBarGroup == null)
			{
				return null;
			}
			for (int i = A_1 - 1; i >= 0; i--)
			{
				ButtonBarItem buttonBarItem = buttonBarGroup.Items[i];
				if (buttonBarItem.Visible)
				{
					return buttonBarItem;
				}
			}
			return null;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000DD00 File Offset: 0x0000BF00
		private void G()
		{
			ButtonBarItem buttonBarItem = this.i(this.d);
			ButtonBarItem buttonBarItem2 = this.j(this.d);
			if (this.a == ButtonBarOrientation.Vertical)
			{
				if (this.b.Height <= 0)
				{
					this.a.a(false);
					this.b.a(false);
					return;
				}
				if (this.c == null || buttonBarItem == null || (this.c.b == buttonBarItem.b && this.c.c().Top >= this.b.Top))
				{
					this.a.a(false);
				}
				else
				{
					this.a.a(true);
				}
				if (this.d == null || buttonBarItem2 == null)
				{
					this.b.a(false);
					return;
				}
				if (this.d.View == ButtonBarView.LargeIcons)
				{
					if (this.c == null)
					{
						this.b.a(false);
						return;
					}
					if (buttonBarItem2.b().Bottom <= this.b.Bottom || this.c.b == buttonBarItem2.b)
					{
						this.b.a(false);
						return;
					}
					this.b.a(true);
					return;
				}
				else
				{
					if (buttonBarItem2.c().Bottom <= this.b.Bottom)
					{
						this.b.a(false);
						return;
					}
					this.b.a(true);
					return;
				}
			}
			else
			{
				if (this.b.Width <= 0)
				{
					this.a.a(false);
					this.b.a(false);
					return;
				}
				if (this.c == null || buttonBarItem == null || (this.c.b == buttonBarItem.b && this.c.c().Left >= this.b.Left))
				{
					this.a.a(false);
				}
				else
				{
					this.a.a(true);
				}
				if (this.d == null || this.d.Items.Count <= 0)
				{
					this.b.a(false);
					return;
				}
				ButtonBarItem buttonBarItem3 = this.j(this.d);
				if (buttonBarItem3 == null)
				{
					this.b.a(false);
					return;
				}
				if (buttonBarItem3.c().Right + 10 <= this.b.Right || this.c == buttonBarItem3)
				{
					this.b.a(false);
					return;
				}
				if (this.c == null)
				{
					this.b.a(false);
					return;
				}
				if (buttonBarItem3.c().Left != this.c.c().Left)
				{
					this.b.a(true);
					return;
				}
				this.b.a(false);
				return;
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000DFC8 File Offset: 0x0000C1C8
		internal void b(ThemedArea A_1)
		{
			if (A_1 == ThemedArea.Border)
			{
				this.a(false);
				return;
			}
			VisualStyle a_ = this.c(A_1);
			switch (A_1)
			{
			case ThemedArea.Background:
				this.GroupsBackgroundFormatStyle.a(a_);
				break;
			case ThemedArea.Border:
				this.a(false);
				break;
			case ThemedArea.Background | ThemedArea.Border:
				break;
			case ThemedArea.Groups:
				this.GroupsStateStyles.FormatStyle.a(a_);
				this.GroupsStateStyles.HotFormatStyle.a(a_);
				this.a(false);
				break;
			default:
				if (A_1 == ThemedArea.Items)
				{
					this.ItemsStateStyles.HotFormatStyle.a(a_);
					this.ItemsStateStyles.SelectedFormatStyle.a(a_);
					this.ItemsStateStyles.PressedFormatStyle.a(a_);
					this.ItemsStateStyles.FormatStyle.a(a_);
				}
				break;
			}
			this.H();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000E098 File Offset: 0x0000C298
		private void H()
		{
			this.a(this.b);
			this.a(this.GroupsStateStyles.FormatStyle);
			this.a(this.GroupsStateStyles.DisabledFormatStyle);
			this.a(this.ItemsStateStyles.FormatStyle);
			this.a(this.ItemsStateStyles.HotFormatStyle);
			this.a(this.ItemsStateStyles.SelectedFormatStyle);
			this.a(this.ItemsStateStyles.PressedFormatStyle);
			this.a(this.ItemsStateStyles.DisabledFormatStyle);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000E128 File Offset: 0x0000C328
		private void a(ButtonBarFormatStyle A_1)
		{
			ButtonBarStyle buttonBarStyle = A_1.a();
			if (buttonBarStyle == ButtonBarStyle.Default)
			{
				VisualStyle visualStyle = A_1.a();
				if (visualStyle == VisualStyle.Default)
				{
					visualStyle = this.VisualStyle;
				}
				buttonBarStyle = ButtonBarStyle.Office2000;
				if (visualStyle == VisualStyle.Office2003)
				{
					buttonBarStyle = ButtonBarStyle.Office2003;
				}
				else if (visualStyle == VisualStyle.VS2005)
				{
					buttonBarStyle = ButtonBarStyle.VS2005;
				}
				else if (visualStyle == VisualStyle.Office2007)
				{
					buttonBarStyle = ButtonBarStyle.Office2007;
				}
			}
			Office2007ControlRenderer a_ = null;
			if (buttonBarStyle == ButtonBarStyle.Office2007)
			{
				a_ = Office2007SchemeInformation.GetControlRenderer(JNSJ.a(this.Office2007ColorScheme), this.Office2007CustomColor);
			}
			A_1.a(buttonBarStyle, this.I(), a_);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000E194 File Offset: 0x0000C394
		private void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			ButtonBarFormatStyle buttonBarFormatStyle = this.L();
			Rectangle a_ = base.ClientRectangle;
			VisualStyle a_2 = this.c(ThemedArea.Background);
			if (this.a(ThemedArea.Background))
			{
				if (this.a == null)
				{
					this.a = new JNSL(this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
				}
				float a_3 = 0f;
				if (this.a == ButtonBarOrientation.Horizontal)
				{
					a_3 = 90f;
				}
				Brush brush = this.a.a(base.ClientRectangle, a_2, a_3);
				if (brush != null)
				{
					A_1.FillRectangle(brush, A_2);
					brush.Dispose();
				}
			}
			else
			{
				ButtonBarFormatStyle buttonBarFormatStyle2 = new ButtonBarFormatStyle(this.GroupsBackgroundFormatStyle);
				if (buttonBarFormatStyle2.BackColor.IsEmpty)
				{
					buttonBarFormatStyle2.BackColor = this.N();
				}
				Brush brush2 = buttonBarFormatStyle2.b(base.ClientRectangle);
				if (brush2 != null)
				{
					A_1.FillRectangle(brush2, A_2);
					buttonBarFormatStyle2.d();
				}
			}
			this.a = a_;
			newBorderStyle a_4 = newBorderStyle.SunkenLight3D;
			if (this.a(ThemedArea.Border) && this.C() != BorderStyle.None)
			{
				if (this.a == null)
				{
					this.a = new JNSL(this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
				}
				a_.Inflate(-1, -1);
			}
			else
			{
				if (this.C() == BorderStyle.Standard)
				{
					a_4 = newBorderStyle.Sunken;
				}
				else if (this.C() == BorderStyle.Flat)
				{
					a_4 = newBorderStyle.Flat;
				}
				if (this.C() != BorderStyle.None)
				{
					this.a.a(this.N());
					this.a.g(this.FlatBorderColor);
					a_ = this.a.a(A_1, this.a, base.ClientRectangle, a_4);
				}
			}
			this.a = a_;
			if (A_3)
			{
				if (!this.u)
				{
					this.d(A_1);
					this.u = true;
				}
				if (!this.t)
				{
					this.d(A_1, this.d);
					this.t = true;
				}
				if (this.d != null && !this.d.Container)
				{
					ButtonBarStateStyles buttonBarStateStyles = new ButtonBarStateStyles(this.b);
					buttonBarStateStyles = buttonBarStateStyles.a(this.d.ItemsStateStyles);
					this.a(A_1, A_2, buttonBarStateStyles, buttonBarFormatStyle);
				}
				this.b(A_1, A_2);
			}
			a_ = base.ClientRectangle;
			this.a = a_;
			if (this.a(ThemedArea.Border) && this.C() != BorderStyle.None)
			{
				if (JNSJ.a(this.c(ThemedArea.Border)))
				{
					Pen pen = new Pen(this.a.k);
					a_ = JNSJ.a(A_1, pen, a_);
					pen.Dispose();
				}
				else
				{
					a_ = JNSJ.a(A_1, this.a.a(), a_);
				}
			}
			else if (this.C() != BorderStyle.None)
			{
				this.a.a(this.N());
				this.a.g(this.FlatBorderColor);
				a_ = this.a.a(A_1, this.a, base.ClientRectangle, a_4);
			}
			this.a = a_;
			buttonBarFormatStyle.d();
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000E466 File Offset: 0x0000C666
		// (set) Token: 0x06000123 RID: 291 RVA: 0x0000E46E File Offset: 0x0000C66E
		[DefaultValue(ImageDrawMode.Stretched)]
		[Category("Appearance")]
		[Description("Specifies how the background image of the ButtonBar is drawn.")]
		public ImageDrawMode BackgroundImageDrawMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ImageDrawMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate(this.b);
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0000E4A9 File Offset: 0x0000C6A9
		// (set) Token: 0x06000125 RID: 293 RVA: 0x0000E4B1 File Offset: 0x0000C6B1
		[DefaultValue(SelectionArea.Image)]
		[Category("Appearance")]
		[Description("Specifies which part of the ButtonBarItem objects will be selected when the mouse pointer moves over them.")]
		public SelectionArea SelectionArea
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
					this.y();
				}
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000E4CC File Offset: 0x0000C6CC
		internal VisualStyle c(ThemedArea A_1)
		{
			VisualStyle visualStyle = VisualStyle.Default;
			switch (A_1)
			{
			case ThemedArea.Background:
				visualStyle = this.VisualStyleAreas.BackgroundStyle;
				break;
			case ThemedArea.Border:
				visualStyle = this.VisualStyleAreas.ControlBorderStyle;
				break;
			case ThemedArea.Background | ThemedArea.Border:
				break;
			case ThemedArea.Groups:
				visualStyle = this.VisualStyleAreas.GroupsStyle;
				break;
			default:
				if (A_1 == ThemedArea.Items)
				{
					visualStyle = this.VisualStyleAreas.ItemsStyle;
				}
				break;
			}
			if (visualStyle == VisualStyle.Default)
			{
				visualStyle = this.VisualStyle;
			}
			return visualStyle;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000E53C File Offset: 0x0000C73C
		[Description("Returns the ButtonBarAreasStyle object used to specify the Style for the areas in the ButtonBar control.")]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ButtonBarVisualStyleAreas VisualStyleAreas
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000E544 File Offset: 0x0000C744
		// (set) Token: 0x06000129 RID: 297 RVA: 0x0000E594 File Offset: 0x0000C794
		[Description("Specifies the the appearance for the ButtonBar control.")]
		[Category("Appearance")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.a == null)
				{
					return this.a;
				}
				if (this.a.VisualStyle == Janus.Windows.Common.VisualStyle.Office2003)
				{
					return VisualStyle.Office2003;
				}
				if (this.a.VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return VisualStyle.VS2005;
				}
				if (this.a.VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return VisualStyle.Office2007;
				}
				return VisualStyle.Standard;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == VisualStyle.Default)
				{
					value = VisualStyle.Standard;
				}
				if (this.a != value)
				{
					this.a = value;
					this.b.a(ButtonBarStyle.Default);
					this.GroupsStateStyles.FormatStyle.a(ButtonBarStyle.Default);
					this.ItemsStateStyles.FormatStyle.a(ButtonBarStyle.Default);
					this.ItemsStateStyles.HotFormatStyle.a(ButtonBarStyle.Default);
					this.ItemsStateStyles.SelectedFormatStyle.a(ButtonBarStyle.Default);
					this.ItemsStateStyles.PressedFormatStyle.a(ButtonBarStyle.Default);
					this.H();
					this.a(false);
				}
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000E642 File Offset: 0x0000C842
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Standard;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000E650 File Offset: 0x0000C850
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Standard;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600012C RID: 300 RVA: 0x0000E659 File Offset: 0x0000C859
		// (set) Token: 0x0600012D RID: 301 RVA: 0x0000E67A File Offset: 0x0000C87A
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[DefaultValue(Office2007ColorScheme.Default)]
		[Localizable(false)]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return JNSJ.a(this.a.Office2007ColorScheme);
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
					this.H();
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600012E RID: 302 RVA: 0x0000E6B6 File Offset: 0x0000C8B6
		// (set) Token: 0x0600012F RID: 303 RVA: 0x0000E6D2 File Offset: 0x0000C8D2
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.I() != null)
				{
					return this.I().Office2007CustomColor;
				}
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.H();
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000E6F6 File Offset: 0x0000C8F6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000E706 File Offset: 0x0000C906
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000132 RID: 306 RVA: 0x0000E713 File Offset: 0x0000C913
		// (set) Token: 0x06000133 RID: 307 RVA: 0x0000E71C File Offset: 0x0000C91C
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
					this.J();
				}
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000134 RID: 308 RVA: 0x0000E77D File Offset: 0x0000C97D
		// (set) Token: 0x06000135 RID: 309 RVA: 0x0000E785 File Offset: 0x0000C985
		[DefaultValue(null)]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[Category("Appearance")]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		public string ColorScheme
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
					this.J();
				}
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000E7A2 File Offset: 0x0000C9A2
		internal JanusColorScheme I()
		{
			return this.a;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000E7AA File Offset: 0x0000C9AA
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000E7B3 File Offset: 0x0000C9B3
		private void J()
		{
			this.a(this.K());
			this.H();
			if (this.a != null)
			{
				this.a.a(this.I());
			}
			this.a(false);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000E7E7 File Offset: 0x0000C9E7
		internal JanusColorScheme K()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.e];
			}
			return null;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000E809 File Offset: 0x0000CA09
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.K())
			{
				this.J();
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600013B RID: 315 RVA: 0x0000E827 File Offset: 0x0000CA27
		// (set) Token: 0x0600013C RID: 316 RVA: 0x0000E82F File Offset: 0x0000CA2F
		[DefaultValue(ItemAppearance.PopUp)]
		[Category("Appearance")]
		[Description("Indicates the appearance of the ButtonBarItem objects in the ButtonBar control.")]
		public ItemAppearance ItemAppearance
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

		// Token: 0x0600013D RID: 317 RVA: 0x0000E848 File Offset: 0x0000CA48
		private void a(Graphics A_1, ButtonBarItem A_2, ButtonBarFormatStyle A_3, bool A_4)
		{
			Rectangle empty = Rectangle.Empty;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = this.a(ThemedArea.Items);
			bool flag4 = A_2.Enabled && base.Enabled && this.d.Enabled;
			VisualStyle visualStyle = this.c(ThemedArea.Items);
			GroupAppearance a_ = GroupAppearance.Flat;
			Rectangle rectangle = A_2.c();
			Rectangle rectangle2 = rectangle;
			bool flag5 = true;
			if (this.a == SelectionArea.FullItem)
			{
				rectangle2 = A_2.a();
			}
			else
			{
				rectangle2.Inflate(-2, -2);
			}
			if (A_2.a == ItemState.Selected && flag4)
			{
				flag = true;
			}
			else if (A_2.a == ItemState.Focus && flag4)
			{
				flag2 = true;
			}
			else if (A_2.a == ItemState.SelectedFocus && flag4)
			{
				flag2 = true;
				flag = true;
			}
			if ((flag2 || flag) && this.a == ItemAppearance.PopUp)
			{
				a_ = GroupAppearance.PopUp;
			}
			if (!flag3)
			{
				if (A_3.BackColor.IsEmpty)
				{
					this.a.a(this.GroupsBackgroundFormatStyle.BackColor);
					this.a.g(this.FlatBorderColor);
				}
				else
				{
					this.a.a(A_3.BackColor);
					this.a.g(SystemColors.Highlight);
				}
				if (this.a.a().IsEmpty)
				{
					this.a.a(this.N());
					this.a.g(this.FlatBorderColor);
				}
				this.a.a(A_1, rectangle, flag2, flag, a_, A_3);
			}
			else
			{
				if (this.a == null)
				{
					this.a = new JNSL(this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
				}
				if (JNSJ.a(visualStyle))
				{
					if (flag2 || flag)
					{
						this.a.a(A_1, visualStyle, rectangle, flag2, flag);
					}
				}
				else
				{
					this.a.a(A_1, rectangle, flag2, flag, flag4, this.b);
				}
			}
			if (flag && (this.a == ItemAppearance.PopUp || flag3))
			{
				rectangle2.Offset(1, 1);
			}
			Image a_2 = this.d(A_2);
			if (flag2 && flag4 && this.x)
			{
				JNSJ.a(A_1, A_2.Icon, a_2, rectangle2);
			}
			else
			{
				int num = this.b(A_2);
				if (num == -1)
				{
					num = this.c(A_2);
				}
				JNSJ.a(A_1, A_2.Icon, a_2, num, this.c, flag4, rectangle2, A_3.BackColor);
			}
			if (flag5 && A_4)
			{
				this.a(A_1, A_2, A_3, visualStyle);
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000EA98 File Offset: 0x0000CC98
		private void a(Graphics A_1, ButtonBarGroup A_2, Rectangle A_3, JNSI A_4, ButtonBarFormatStyle A_5)
		{
			A_4.b(StringAlignment.Center);
			Font a_ = A_5.a(this.Font);
			if (!A_2.Enabled)
			{
				A_3.Offset(1, 1);
				bool a_2 = false;
				if (this.a == GroupAppearance.Flat)
				{
					a_2 = true;
				}
				this.a(A_1, A_5, A_2.Text, a_, A_4, A_3, a_2, A_5.ForeColorAlphaMode);
				return;
			}
			A_4.a(A_1, A_2.Text, A_3, a_, A_5.a(this.M()));
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000EB14 File Offset: 0x0000CD14
		private void a(Graphics A_1, ButtonBarItem A_2, ButtonBarFormatStyle A_3, VisualStyle A_4)
		{
			bool a_ = false;
			if (this.a == ItemAppearance.Flat || JNSJ.a(A_4))
			{
				a_ = true;
			}
			Rectangle rectangle = A_2.b();
			JNSI jnsi = new JNSI(!this.UseCompatibleTextRendering);
			Font a_2 = A_3.a(this.Font);
			jnsi.a(StringAlignment.Center);
			jnsi.a(StringTrimming.EllipsisCharacter);
			jnsi.a(true);
			if (!A_2.Enabled || !base.Enabled || !this.d.Enabled)
			{
				rectangle.Offset(1, 1);
				this.a(A_1, A_3, A_2.Text, a_2, jnsi, rectangle, a_, A_3.ForeColorAlphaMode);
			}
			else
			{
				jnsi.a(A_1, A_2.Text, rectangle, a_2, A_3.a(this.M()));
			}
			jnsi.c();
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000EBD0 File Offset: 0x0000CDD0
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.H();
			base.Invalidate(true);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000EBE8 File Offset: 0x0000CDE8
		private void a(Graphics A_1, ButtonBarItem A_2, Rectangle A_3, ButtonBarFormatStyle A_4, bool A_5)
		{
			Rectangle empty = Rectangle.Empty;
			JNSI jnsi = new JNSI(!this.UseCompatibleTextRendering);
			if (this.a == ButtonBarOrientation.Horizontal && A_3.Right > this.b.Right)
			{
				A_3.Width = this.b.Right - A_3.X;
			}
			Rectangle rectangle = A_3;
			Rectangle rectangle2 = A_3;
			rectangle.X += 2;
			rectangle.Width -= 2;
			Image a_ = this.d(A_2);
			GroupAppearance a_2 = GroupAppearance.Flat;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = this.a(ThemedArea.Items);
			bool flag4 = A_2.Enabled && base.Enabled && this.d.Enabled;
			Size size = this.a(A_2);
			int height = size.Height;
			int width = size.Width;
			VisualStyle visualStyle = this.c(ThemedArea.Items);
			if (A_2.ImageAlignment == Alignment.Near)
			{
				rectangle2 = new Rectangle(A_3.Left + 5, A_3.Top + 2, width, height);
				if (A_2.TextAlignment == Alignment.Near)
				{
					rectangle.X = rectangle2.Right + 4;
					rectangle.Width -= rectangle2.Width + 9;
				}
			}
			else if (A_2.ImageAlignment == Alignment.Far)
			{
				rectangle2 = new Rectangle(A_3.Right - width - 5, A_3.Top + 2, width, height);
				if (A_2.TextAlignment == Alignment.Far)
				{
					rectangle.Width -= rectangle2.Width + 9;
				}
			}
			else
			{
				int num = A_3.Left + (A_3.Width - width) / 2;
				rectangle2 = new Rectangle(num, A_3.Top + 2, width, height);
			}
			if (this.a == SelectionArea.Image)
			{
				A_3 = rectangle2;
				A_3.Inflate(2, 2);
				A_3.Height += 2;
			}
			if (A_2.a == ItemState.Selected)
			{
				flag2 = true;
			}
			else if (A_2.a == ItemState.Focus)
			{
				flag = true;
			}
			else if (A_2.a == ItemState.SelectedFocus)
			{
				flag = true;
				flag2 = true;
			}
			if ((flag || flag2) && this.a == ItemAppearance.PopUp)
			{
				a_2 = GroupAppearance.PopUp;
			}
			if (!flag3)
			{
				if (A_4.BackColor.IsEmpty)
				{
					this.a.a(this.GroupsBackgroundFormatStyle.BackColor);
					this.a.g(this.FlatBorderColor);
				}
				else
				{
					this.a.a(A_4.BackColor);
					this.a.g(SystemColors.Highlight);
				}
				if (this.a.a().IsEmpty)
				{
					this.a.a(this.N());
					this.a.g(this.FlatBorderColor);
				}
				this.a.a(A_1, A_3, flag, flag2, a_2, A_4);
			}
			else
			{
				if (this.a == null)
				{
					this.a = new JNSL(this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
				}
				if (JNSJ.a(visualStyle))
				{
					if (flag || flag2)
					{
						this.a.a(A_1, visualStyle, A_3, flag, flag2);
					}
				}
				else
				{
					this.a.a(A_1, A_3, flag, flag2, flag4, this.b);
				}
			}
			if (flag2 && (this.ItemAppearance == ItemAppearance.PopUp || flag3))
			{
				rectangle2.Offset(1, 1);
				if (this.a == SelectionArea.FullItem)
				{
					rectangle.Offset(1, 1);
				}
			}
			if (flag4 && flag && this.x)
			{
				rectangle2.Offset(1, 1);
				JNSJ.a(A_1, A_2.Icon, a_, rectangle2);
			}
			else if (this.a)
			{
				int num2 = this.b(A_2);
				if (num2 == -1)
				{
					num2 = this.c(A_2);
				}
				JNSJ.a(A_1, A_2.Icon, a_, num2, this.b, flag4, rectangle2, A_4.BackColor);
			}
			else
			{
				JNSJ.a(A_1, A_2.Icon, a_, -1, null, flag4, rectangle2, A_4.BackColor);
			}
			if (A_2.TextAlignment == Alignment.Near)
			{
				jnsi.a(StringAlignment.Near);
			}
			else if (A_2.TextAlignment == Alignment.Far)
			{
				jnsi.a(StringAlignment.Far);
			}
			else
			{
				jnsi.a(StringAlignment.Center);
			}
			jnsi.b(StringAlignment.Center);
			Font a_3 = A_4.a(this.Font);
			jnsi.a(StringTrimming.EllipsisCharacter);
			if (A_5)
			{
				if (flag4)
				{
					jnsi.a(A_1, A_2.Text, rectangle, a_3, A_4.a(this.M()));
				}
				else
				{
					rectangle.Offset(1, 1);
					bool a_4 = false;
					if (this.a == ItemAppearance.Flat || JNSJ.a(visualStyle))
					{
						a_4 = true;
					}
					this.a(A_1, A_4, A_2.Text, a_3, jnsi, rectangle, a_4, A_4.ForeColorAlphaMode);
				}
			}
			jnsi.c();
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000142 RID: 322 RVA: 0x0000F069 File Offset: 0x0000D269
		// (set) Token: 0x06000143 RID: 323 RVA: 0x0000F098 File Offset: 0x0000D298
		[Category("Appearance")]
		[Description("The color that blends with the BackColor and BackColorGradient properties of the ButtonBarFormatStyle when its Blend or BlendGradient properties are not zero.")]
		public Color BlendColor
		{
			get
			{
				if (!this.d.IsEmpty)
				{
					return this.d;
				}
				if (this.I() != null)
				{
					return this.I().WindowColor;
				}
				return SystemColors.Window;
			}
			set
			{
				if (!this.d.Equals(value))
				{
					this.d = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000F0C0 File Offset: 0x0000D2C0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBlendColor()
		{
			this.BlendColor = Color.Empty;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000F0CD File Offset: 0x0000D2CD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBlendColor()
		{
			return !this.d.IsEmpty;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000146 RID: 326 RVA: 0x0000F0DD File Offset: 0x0000D2DD
		ButtonBar JNSG.ButtonBar
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0000F0E0 File Offset: 0x0000D2E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		[Description("Represents the object that holds the format styles used to draw the groups' header in their different states.")]
		public ButtonBarStateStyles GroupsStateStyles
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0000F0E8 File Offset: 0x0000D2E8
		[Obsolete("'GroupFormatStyle' is obsolete: This property has been deprecated. Use the GroupsStateStyle.FormatStyle property instead.")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Description("The ButtonBarFormatStyle object used to draw the groups' header in the ButtonBar control.")]
		public ButtonBarFormatStyle GroupsFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000F0F0 File Offset: 0x0000D2F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGroupsFormatStyle()
		{
			return this.a.ShouldSerialize();
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000F0FD File Offset: 0x0000D2FD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGroupsFormatStyle()
		{
			if (this.a.ShouldSerialize())
			{
				this.a.Reset();
				this.a(false);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0000F11E File Offset: 0x0000D31E
		[Description("The ButtonBarFormatStyle object used to draw the groups' background in the ButtonBar control.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		public ButtonBarFormatStyle GroupsBackgroundFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000F126 File Offset: 0x0000D326
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGroupsBackgroundFormatStyle()
		{
			return this.b.ShouldSerialize();
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000F133 File Offset: 0x0000D333
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGroupsBackgroundFormatStyle()
		{
			if (this.b.ShouldSerialize())
			{
				this.b.Reset();
				base.Invalidate();
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000F153 File Offset: 0x0000D353
		[Description("Represents the object that holds the format styles used to draw the items in their different states.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		public ButtonBarStateStyles ItemsStateStyles
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600014F RID: 335 RVA: 0x0000F15B File Offset: 0x0000D35B
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Description("The ButtonBarFormatStyle object used to draw the items in the ButtonBar control.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Obsolete("'ItemsFormatStyle' is obsolete: This property has been deprecated. Use the ItemsStateStyles.FormatStyle property instead.")]
		public ButtonBarFormatStyle ItemsFormatStyle
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000F163 File Offset: 0x0000D363
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemsFormatStyle()
		{
			return this.c.ShouldSerialize();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000F170 File Offset: 0x0000D370
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemsFormatStyle()
		{
			if (this.c.ShouldSerialize())
			{
				this.c.Reset();
				this.y();
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000152 RID: 338 RVA: 0x0000F190 File Offset: 0x0000D390
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("'SelectedItemFormatStyle' is obsolete: This property has been deprecated. Use the ItemsStateStyles.SelectedFormatStyle property instead.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The ButtonBarFormatStyle object used to draw the selected item in the ButtonBar.")]
		[Browsable(false)]
		public ButtonBarFormatStyle SelectedItemFormatStyle
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000F198 File Offset: 0x0000D398
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedItemFormatStyle()
		{
			return this.d.ShouldSerialize();
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000F1A5 File Offset: 0x0000D3A5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedItemFormatStyle()
		{
			if (this.d.ShouldSerialize())
			{
				this.d.Reset();
				base.Invalidate();
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000F1C5 File Offset: 0x0000D3C5
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The ButtonBarFormatStyle object used to draw the items in the ButtonBar control when the mouse is over them.")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Obsolete("'HoverItemFormatStyle' is obsolete: This property has been deprecated. Use the ItemsStateStyles.HotFormatStyle property instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ButtonBarFormatStyle HoverItemFormatStyle
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000F1CD File Offset: 0x0000D3CD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverItemFormatStyle()
		{
			return this.e.ShouldSerialize();
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000F1DA File Offset: 0x0000D3DA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverItemFormatStyle()
		{
			if (this.e.ShouldSerialize())
			{
				this.e.Reset();
				this.y();
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000158 RID: 344 RVA: 0x0000F1FA File Offset: 0x0000D3FA
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Description("The ButtonBarFormatStyle object used to draw the groups' header in the ButtonBar control when the mouse is over them.")]
		[Browsable(false)]
		[Obsolete("'HoverGroupFormatStyle' is obsolete: This property has been deprecated. Use the GroupsStateStyles.HotFormatStyle property instead.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ButtonBarFormatStyle HoverGroupFormatStyle
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000F202 File Offset: 0x0000D402
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverGroupFormatStyle()
		{
			return this.f.ShouldSerialize();
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000F20F File Offset: 0x0000D40F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverGroupFormatStyle()
		{
			if (this.f.ShouldSerialize())
			{
				this.f.Reset();
				base.Invalidate(true);
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000F230 File Offset: 0x0000D430
		internal ButtonBarFormatStyle L()
		{
			ButtonBarFormatStyle buttonBarFormatStyle = new ButtonBarFormatStyle();
			buttonBarFormatStyle.a(this.k, this.O(), this.P());
			buttonBarFormatStyle.BackColor = this.N();
			buttonBarFormatStyle.ForeColor = this.M();
			return buttonBarFormatStyle;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000F274 File Offset: 0x0000D474
		internal Color M()
		{
			if (this.ForeColor == SystemColors.ControlText && this.I() != null)
			{
				return this.I().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000F2A2 File Offset: 0x0000D4A2
		internal Color N()
		{
			if (this.BackColor == SystemColors.Control && this.I() != null)
			{
				return this.I().ControlColor;
			}
			return this.BackColor;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000F2D0 File Offset: 0x0000D4D0
		// (set) Token: 0x0600015F RID: 351 RVA: 0x0000F2D8 File Offset: 0x0000D4D8
		[Description("Specifies the level of alpha (transparency) used to draw the objects in the ButtonBar control.")]
		[DefaultValue(-1)]
		[Category("Appearance")]
		public int Alpha
		{
			get
			{
				return this.k;
			}
			set
			{
				if (value < -1 || value > 255)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.k)
				{
					this.k = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000160 RID: 352 RVA: 0x0000F302 File Offset: 0x0000D502
		// (set) Token: 0x06000161 RID: 353 RVA: 0x0000F30A File Offset: 0x0000D50A
		[Category("Appearance")]
		[Description("Specifies the level of alpha to use in the ButtonBar control.")]
		[DefaultValue(AlphaMode.Opaque)]
		public AlphaMode AlphaMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == AlphaMode.Empty)
				{
					throw new ArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0000F348 File Offset: 0x0000D548
		// (set) Token: 0x06000163 RID: 355 RVA: 0x0000F350 File Offset: 0x0000D550
		[DefaultValue(AlphaMode.Empty)]
		[Description("Specifies the level of alpha (transparency) to use in the background.")]
		[Category("Appearance")]
		public AlphaMode BackColorAlphaMode
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0000F385 File Offset: 0x0000D585
		// (set) Token: 0x06000165 RID: 357 RVA: 0x0000F38D File Offset: 0x0000D58D
		[Category("Appearance")]
		[DefaultValue(AlphaMode.Empty)]
		[Description("Specifyies the level of alpha (transparency) to use in the foreground.")]
		public AlphaMode ForeColorAlphaMode
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.c != value)
				{
					this.c = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000F3C2 File Offset: 0x0000D5C2
		private AlphaMode O()
		{
			if (this.b != AlphaMode.Empty)
			{
				return this.b;
			}
			return this.a;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000F3D9 File Offset: 0x0000D5D9
		private AlphaMode P()
		{
			if (this.c != AlphaMode.Empty)
			{
				return this.c;
			}
			return this.a;
		}

		// Token: 0x04000001 RID: 1
		private const int _Deleted;

		// Token: 0x04000002 RID: 2
		public const int AlphaEmpty = -1;

		// Token: 0x04000003 RID: 3
		private IContainer a;

		// Token: 0x04000004 RID: 4
		private Timer a;

		// Token: 0x04000005 RID: 5
		internal JNSN a;

		// Token: 0x04000006 RID: 6
		private ImageList a;

		// Token: 0x04000007 RID: 7
		private TextBox a;

		// Token: 0x04000008 RID: 8
		internal JNSN b;

		// Token: 0x04000009 RID: 9
		private ButtonBarLicenseProvider.a a;

		// Token: 0x0400000A RID: 10
		private bool a = true;

		// Token: 0x0400000B RID: 11
		private ButtonBarItem a;

		// Token: 0x0400000C RID: 12
		private JanusApplicationSettings a;

		// Token: 0x0400000D RID: 13
		private bool b;

		// Token: 0x0400000E RID: 14
		private string a;

		// Token: 0x0400000F RID: 15
		private bool c;

		// Token: 0x04000010 RID: 16
		private UnfoldEffect a;

		// Token: 0x04000011 RID: 17
		private static readonly object a = new object();

		// Token: 0x04000012 RID: 18
		private static bool d;

		// Token: 0x04000013 RID: 19
		private ButtonBarLayoutCollection a;

		// Token: 0x04000014 RID: 20
		private ButtonBarLayout a;

		// Token: 0x04000015 RID: 21
		private ButtonBarLayout b;

		// Token: 0x04000016 RID: 22
		private bool e;

		// Token: 0x04000017 RID: 23
		private bool f;

		// Token: 0x04000018 RID: 24
		private bool g;

		// Token: 0x04000019 RID: 25
		private bool h;

		// Token: 0x0400001A RID: 26
		private DragStyle a;

		// Token: 0x0400001B RID: 27
		private bool i = true;

		// Token: 0x0400001C RID: 28
		private ButtonBarGroup a;

		// Token: 0x0400001D RID: 29
		private ImageList b;

		// Token: 0x0400001E RID: 30
		private ScrollLocation a;

		// Token: 0x0400001F RID: 31
		private ImageList c;

		// Token: 0x04000020 RID: 32
		private SolidBrush a;

		// Token: 0x04000021 RID: 33
		private Rectangle a;

		// Token: 0x04000022 RID: 34
		internal Rectangle b = Rectangle.Empty;

		// Token: 0x04000023 RID: 35
		private bool j = true;

		// Token: 0x04000024 RID: 36
		private bool k;

		// Token: 0x04000025 RID: 37
		private int a = -1;

		// Token: 0x04000026 RID: 38
		private string b = global::a.a("");

		// Token: 0x04000027 RID: 39
		private int b = -1;

		// Token: 0x04000028 RID: 40
		private string c = global::a.a("");

		// Token: 0x04000029 RID: 41
		private int c = -1;

		// Token: 0x0400002A RID: 42
		private string d = global::a.a("");

		// Token: 0x0400002B RID: 43
		private Color a = Color.Red;

		// Token: 0x0400002C RID: 44
		private int d = -1;

		// Token: 0x0400002D RID: 45
		private int e;

		// Token: 0x0400002E RID: 46
		private int f;

		// Token: 0x0400002F RID: 47
		private int g = -1;

		// Token: 0x04000030 RID: 48
		private int h = -1;

		// Token: 0x04000031 RID: 49
		private Brush a;

		// Token: 0x04000032 RID: 50
		private bool l;

		// Token: 0x04000033 RID: 51
		private bool m;

		// Token: 0x04000034 RID: 52
		private ToolTip a;

		// Token: 0x04000035 RID: 53
		private JNSE a;

		// Token: 0x04000036 RID: 54
		private bool n;

		// Token: 0x04000037 RID: 55
		private bool o;

		// Token: 0x04000038 RID: 56
		private bool p;

		// Token: 0x04000039 RID: 57
		private bool q = true;

		// Token: 0x0400003A RID: 58
		private bool? a;

		// Token: 0x0400003B RID: 59
		private int i = -1;

		// Token: 0x0400003C RID: 60
		private int j = -1;

		// Token: 0x0400003D RID: 61
		private Cursor a;

		// Token: 0x0400003E RID: 62
		private bool r = true;

		// Token: 0x0400003F RID: 63
		private Point a = Point.Empty;

		// Token: 0x04000040 RID: 64
		private OwnerDrawnArea a;

		// Token: 0x04000041 RID: 65
		private ThemedArea a = ThemedArea.All;

		// Token: 0x04000042 RID: 66
		private Bitmap a;

		// Token: 0x04000043 RID: 67
		private Bitmap b;

		// Token: 0x04000044 RID: 68
		private Rectangle c = Rectangle.Empty;

		// Token: 0x04000045 RID: 69
		private bool s;

		// Token: 0x04000046 RID: 70
		private ButtonBarGroupCollection a;

		// Token: 0x04000047 RID: 71
		private bool t;

		// Token: 0x04000048 RID: 72
		private bool u;

		// Token: 0x04000049 RID: 73
		private Color b = Color.Empty;

		// Token: 0x0400004A RID: 74
		private ButtonBarItem b;

		// Token: 0x0400004B RID: 75
		internal ButtonBarItem c;

		// Token: 0x0400004C RID: 76
		private ButtonBarItem d;

		// Token: 0x0400004D RID: 77
		private JNSK a;

		// Token: 0x0400004E RID: 78
		private ButtonBarGroup b;

		// Token: 0x0400004F RID: 79
		private ButtonBarGroup c;

		// Token: 0x04000050 RID: 80
		internal ButtonBarItem e;

		// Token: 0x04000051 RID: 81
		private DragMode a = DragMode.Automatic;

		// Token: 0x04000052 RID: 82
		private bool v;

		// Token: 0x04000053 RID: 83
		internal ButtonBarGroup d;

		// Token: 0x04000054 RID: 84
		private GroupAppearance a;

		// Token: 0x04000055 RID: 85
		private BorderStyle a;

		// Token: 0x04000056 RID: 86
		private bool w = true;

		// Token: 0x04000057 RID: 87
		private float a;

		// Token: 0x04000058 RID: 88
		private ButtonBarOrientation a;

		// Token: 0x04000059 RID: 89
		private Size a = Size.Empty;

		// Token: 0x0400005A RID: 90
		private Size b = Size.Empty;

		// Token: 0x0400005B RID: 91
		private JNSQ a = new JNSQ();

		// Token: 0x0400005C RID: 92
		private JNSL a;

		// Token: 0x0400005D RID: 93
		private bool x;

		// Token: 0x0400005E RID: 94
		private static readonly object b = new object();

		// Token: 0x0400005F RID: 95
		private static readonly object c = new object();

		// Token: 0x04000060 RID: 96
		private static readonly object d = new object();

		// Token: 0x04000061 RID: 97
		private static readonly object e = new object();

		// Token: 0x04000062 RID: 98
		private static readonly object f = new object();

		// Token: 0x04000063 RID: 99
		private static readonly object g = new object();

		// Token: 0x04000064 RID: 100
		private static readonly object h = new object();

		// Token: 0x04000065 RID: 101
		private static readonly object i = new object();

		// Token: 0x04000066 RID: 102
		private static readonly object j = new object();

		// Token: 0x04000067 RID: 103
		private static readonly object k = new object();

		// Token: 0x04000068 RID: 104
		private static readonly object l = new object();

		// Token: 0x04000069 RID: 105
		private static readonly object m = new object();

		// Token: 0x0400006A RID: 106
		private bool y;

		// Token: 0x0400006B RID: 107
		private ImageDrawMode a;

		// Token: 0x0400006C RID: 108
		private SelectionArea a;

		// Token: 0x0400006D RID: 109
		private ButtonBarVisualStyleAreas a;

		// Token: 0x0400006E RID: 110
		private VisualStyle a = VisualStyle.Standard;

		// Token: 0x0400006F RID: 111
		private Office2007ColorScheme a;

		// Token: 0x04000070 RID: 112
		private Color c;

		// Token: 0x04000071 RID: 113
		private VisualStyleManager a;

		// Token: 0x04000072 RID: 114
		private string e;

		// Token: 0x04000073 RID: 115
		private JanusColorScheme a;

		// Token: 0x04000074 RID: 116
		private ItemAppearance a;

		// Token: 0x04000075 RID: 117
		private Point b;

		// Token: 0x04000076 RID: 118
		private Color d = Color.Empty;

		// Token: 0x04000077 RID: 119
		private ButtonBarStateStyles a;

		// Token: 0x04000078 RID: 120
		private ButtonBarFormatStyle a;

		// Token: 0x04000079 RID: 121
		private ButtonBarFormatStyle b;

		// Token: 0x0400007A RID: 122
		private ButtonBarStateStyles b;

		// Token: 0x0400007B RID: 123
		private ButtonBarFormatStyle c;

		// Token: 0x0400007C RID: 124
		private ButtonBarFormatStyle d;

		// Token: 0x0400007D RID: 125
		private ButtonBarFormatStyle e;

		// Token: 0x0400007E RID: 126
		private ButtonBarFormatStyle f;

		// Token: 0x0400007F RID: 127
		private int k = -1;

		// Token: 0x04000080 RID: 128
		private AlphaMode a = AlphaMode.Opaque;

		// Token: 0x04000081 RID: 129
		private AlphaMode b;

		// Token: 0x04000082 RID: 130
		private AlphaMode c;
	}
}
