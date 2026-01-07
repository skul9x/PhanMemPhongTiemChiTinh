using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Tab
{
	// Token: 0x020000AF RID: 175
	[DefaultEvent("SelectedTabChanged")]
	[ToolboxItem(true)]
	[Designer(typeof(JanusTabDesigner))]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[DefaultProperty("TabPages")]
	public class UITab : Control, IFormatStyleOwner, ISupportInitialize, IJanusXmlLayoutsSupport, ISupportVisualStyles, IPersistComponentSettings
	{
		// Token: 0x060013B6 RID: 5046 RVA: 0x0007B508 File Offset: 0x00079708
		public UITab()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				this.b();
			}
			this.f();
			this.d();
			base.SetStyle(ControlStyles.ContainerControl, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x0007B612 File Offset: 0x00079812
		internal UIBarsLicenseProvider.b a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x0007B62C File Offset: 0x0007982C
		private void b()
		{
			if (UITab.a)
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
						LicenseManager.LockContext(UITab.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UITab), this);
						if (this.a != null)
						{
							UITab.a = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UITab.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UITab), this);
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x0007B6F4 File Offset: 0x000798F4
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x0007B6F7 File Offset: 0x000798F7
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x0007B6FA File Offset: 0x000798FA
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x0007B6FD File Offset: 0x000798FD
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a(reader);
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x0007B706 File Offset: 0x00079906
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != null)
			{
				this.a.Update();
			}
			this.a(info);
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᓜ"), this.a);
			}
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x0007B746 File Offset: 0x00079946
		void ISupportInitialize.BeginInit()
		{
			this.b = true;
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x0007B74F File Offset: 0x0007994F
		void ISupportInitialize.EndInit()
		{
			this.b = false;
			if (this.b == null && this.s())
			{
				this.SelectedTab = this.a[0];
				return;
			}
			this.r();
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x0007B781 File Offset: 0x00079981
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x0007B784 File Offset: 0x00079984
		void IFormatStyleOwner.PropertyChange()
		{
			this.g();
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x0007B78C File Offset: 0x0007998C
		// (set) Token: 0x060013C3 RID: 5059 RVA: 0x0007B794 File Offset: 0x00079994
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

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060013C4 RID: 5060 RVA: 0x0007B79D File Offset: 0x0007999D
		// (set) Token: 0x060013C5 RID: 5061 RVA: 0x0007B7A5 File Offset: 0x000799A5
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

		// Token: 0x060013C6 RID: 5062 RVA: 0x0007B7B0 File Offset: 0x000799B0
		internal JanusApplicationSettings c()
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

		// Token: 0x060013C7 RID: 5063 RVA: 0x0007B80C File Offset: 0x00079A0C
		public void LoadComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			if (this.b)
			{
				((ISupportInitialize)this).EndInit();
				MemoryStream memoryStream = new MemoryStream();
				this.SaveLayoutFile(memoryStream);
				byte[] defaultLayoutSettings = memoryStream.ToArray();
				this.c().DefaultLayoutSettings = defaultLayoutSettings;
				memoryStream.Close();
				memoryStream.Dispose();
			}
			byte[] layoutSettings = this.c().LayoutSettings;
			if (layoutSettings != null && layoutSettings.Length > 0)
			{
				MemoryStream memoryStream2 = new MemoryStream(layoutSettings);
				this.LoadLayoutFile(memoryStream2);
				memoryStream2.Close();
				memoryStream2.Dispose();
			}
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x0007B88F File Offset: 0x00079A8F
		public void ResetComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			this.c().Reset();
			this.LoadComponentSettings();
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x0007B8AC File Offset: 0x00079AAC
		public void SaveComponentSettings()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.SaveLayoutFile(memoryStream);
			byte[] layoutSettings = memoryStream.ToArray();
			this.c().LayoutSettings = layoutSettings;
			try
			{
				this.c().Save();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
			memoryStream.Close();
			memoryStream.Dispose();
			memoryStream = null;
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060013CA RID: 5066 RVA: 0x0007B914 File Offset: 0x00079B14
		// (set) Token: 0x060013CB RID: 5067 RVA: 0x0007B91C File Offset: 0x00079B1C
		[DefaultValue(false)]
		[Description("Indicates whether the control should automatically persist its application settings properties.")]
		public bool SaveSettings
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

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060013CC RID: 5068 RVA: 0x0007B928 File Offset: 0x00079B28
		// (set) Token: 0x060013CD RID: 5069 RVA: 0x0007B980 File Offset: 0x00079B80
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

		// Token: 0x060013CE RID: 5070 RVA: 0x0007B98C File Offset: 0x00079B8C
		private void d()
		{
			this.a = new UITabPageCollection(this);
			this.a = new JNSCE(this);
			this.b = new UIFormatStyle(this);
			this.a = new UITabLayoutCollection(this);
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x0007B9DA File Offset: 0x00079BDA
		private void a(object A_1, EventArgs A_2)
		{
			this.a = null;
			base.Invalidate(true);
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060013D0 RID: 5072 RVA: 0x0007B9EA File Offset: 0x00079BEA
		public override Rectangle DisplayRectangle
		{
			get
			{
				if (this.e)
				{
					this.r();
				}
				if (this.b != null)
				{
					return this.b.Bounds;
				}
				return this.b;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060013D1 RID: 5073 RVA: 0x0007BA14 File Offset: 0x00079C14
		// (set) Token: 0x060013D2 RID: 5074 RVA: 0x0007BA1C File Offset: 0x00079C1C
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public UITabLayout CurrentLayout
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.b() != this)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕ"));
				}
				if (value != null && !value.a())
				{
					throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
				}
				try
				{
					if (this.a != value)
					{
						CancelEventArgs cancelEventArgs = new CancelEventArgs(false);
						this.OnCurrentLayoutChanging(cancelEventArgs);
						if (!cancelEventArgs.Cancel)
						{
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
							if (!this.b)
							{
								this.e();
							}
						}
					}
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x0007BAE4 File Offset: 0x00079CE4
		private void e()
		{
			this.b = this.a;
			UITabLayout uitabLayout = null;
			if (this.a != null)
			{
				uitabLayout = this.a.a();
			}
			if (uitabLayout == null || uitabLayout.LayoutString == global::a.a(""))
			{
				this.a(new JanusLayoutReader());
			}
			else
			{
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(uitabLayout);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒽᓊᓋ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this);
				}
				if (!this.b)
				{
					this.OnLayoutLoad(EventArgs.Empty);
				}
			}
			this.OnCurrentLayoutChanged(EventArgs.Empty);
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x0007BB7C File Offset: 0x00079D7C
		public void LoadLayout(UITabLayout layout)
		{
			if (layout == null)
			{
				throw new ArgumentNullException();
			}
			if (!layout.a())
			{
				throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
			}
			layout = layout.a();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(layout);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒽᓊᓋ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this);
			}
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x0007BBD4 File Offset: 0x00079DD4
		public void LoadLayoutFile(Stream stream)
		{
			try
			{
				long num = DateTime.Now.Ticks;
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(stream);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒽᓊᓋᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ")];
				if (propertyValue != null)
				{
					JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
					this.a(layoutReader);
					this.a.Clear();
					propertyValue = layoutReader[global::a.a("ᒵᓊᓢᓘᓞᓝᓜ")];
					if (propertyValue != null)
					{
						propertyValue.DeserializeObject(this.a);
					}
					UITabLayout uitabLayout = this.a.b();
					if (uitabLayout != null)
					{
						this.CurrentLayout = uitabLayout;
					}
					else
					{
						this.CurrentLayout = null;
						this.OnLayoutLoad(EventArgs.Empty);
					}
				}
				num = DateTime.Now.Ticks - num;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x0007BC9C File Offset: 0x00079E9C
		public void SaveLayoutFile(Stream stream)
		{
			if (this.a != null)
			{
				this.a.Update();
			}
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒾᒲᒽᓊᓋᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒽᓊᓋᒗᒾᒲᒽᓊᓋ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060013D7 RID: 5079 RVA: 0x0007BCEC File Offset: 0x00079EEC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public UITabLayoutCollection Layouts
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060013D8 RID: 5080 RVA: 0x0007BCF4 File Offset: 0x00079EF4
		// (set) Token: 0x060013D9 RID: 5081 RVA: 0x0007BD34 File Offset: 0x00079F34
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[Localizable(true)]
		[DefaultValue(null)]
		public Stream LayoutStream
		{
			get
			{
				if (this.a != null && this.a.Count == 0)
				{
					return null;
				}
				MemoryStream memoryStream = new MemoryStream();
				this.SaveLayoutFile(memoryStream);
				memoryStream.Flush();
				memoryStream.Position = 0L;
				return memoryStream;
			}
			set
			{
				if (value != null)
				{
					if (!this.b)
					{
						this.LoadLayoutFile(value);
						return;
					}
					this.a = value;
				}
			}
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x0007BD50 File Offset: 0x00079F50
		public UITabLayout GetLayout()
		{
			UITabLayout uitabLayout = new UITabLayout();
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			this.a(janusLayoutWriter);
			JanusLayoutWriter.StoreInLayout(global::a.a("ᒾᒲᒽᓊᓋ"), janusLayoutWriter, uitabLayout);
			return uitabLayout;
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x0007BD84 File Offset: 0x00079F84
		internal void a(JanusLayoutWriter A_1)
		{
			if (this.b != 2)
			{
				A_1.AddValue(global::a.a("ᒯᓒᓛᓜᓝᒽᓊᓋᒸᓏᓏᓜᓎᓝ"), this.b);
			}
			if (!this.FocusOnClick)
			{
				A_1.AddValue(global::a.a("ᒯᓘᓌᓞᓜᒸᓗᒬᓕᓒᓌᓔ"), this.FocusOnClick);
			}
			if (this.a.Width != 16 || this.a.Height != 16)
			{
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.a);
			}
			if (!this.b.IsEmpty)
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᒼᓒᓣᓎ"), this.b);
			}
			if (this.f)
			{
				A_1.AddValue(global::a.a("ᒶᓞᓕᓝᓒᒵᓒᓗᓎ"), this.f);
			}
			if (this.b != null && !this.b.a())
			{
				A_1.AddValue(global::a.a("ᒹᓊᓗᓎᓕᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.SelectedIndex != -1)
			{
				A_1.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓍᓎᓡ"), this.SelectedIndex);
			}
			if (this.i)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗ"), this.i);
			}
			if (!this.k)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒯᓘᓌᓞᓜᒻᓎᓌᓝᓊᓗᓐᓕᓎ"), this.k);
			}
			if (!this.h)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓊᓋᓜ"), this.h);
			}
			if (!this.g)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), this.g);
			}
			if (this.TabDisplay != TabDisplay.ImageAndText)
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"), this.TabDisplay);
			}
			if (this.a != null && this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᒹᓊᓐᓎᓜ"), this.a);
			}
			if (this.a != null && !this.a.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.a != TabStripAlignment.Top)
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᒼᓝᓛᓒᓙᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.a != null && !this.a.a())
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᒼᓝᓛᓒᓙᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != 2)
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᒼᓝᓛᓒᓙᒸᓏᓏᓜᓎᓝ"), this.a);
			}
			if (this.a != TextOrientation.Default)
			{
				A_1.AddValue(global::a.a("ᒽᓎᓡᓝᒸᓛᓒᓎᓗᓝᓊᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), this.a);
			}
			if (!this.j)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), this.j);
			}
			if (this.a != TabVisualStyle.Light3D)
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), this.a);
			}
			this.g();
			this.h();
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x0007C0C4 File Offset: 0x0007A2C4
		internal void a(JanusLayoutReader A_1)
		{
			PropertyValue propertyValue = A_1[global::a.a("ᒽᓊᓋᒹᓊᓐᓎᓜ")];
			UITabPageCollection uitabPageCollection = new UITabPageCollection(this);
			if (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				if (layoutReader != null)
				{
					for (int i = 0; i < layoutReader.Count; i++)
					{
						PropertyValue propertyValue2 = layoutReader[i];
						JanusLayoutReader layoutReader2 = propertyValue2.GetLayoutReader();
						string a_ = (string)JanusLayoutReader.GetPropertyValue(layoutReader2, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
						UITabPage uitabPage = this.a.a(a_);
						if (uitabPage == null)
						{
							uitabPage = new UITabPage(propertyValue2.Name);
						}
						propertyValue2.DeserializeObject(uitabPage);
						uitabPageCollection.Add(uitabPage);
					}
				}
			}
			for (int j = 0; j < this.a.Count; j++)
			{
				UITabPage tabPage = this.a[j];
				if (!uitabPageCollection.Contains(tabPage))
				{
					this.a.Remove(tabPage);
					j--;
				}
			}
			this.a = uitabPageCollection;
			this.a.b();
			this.j = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), typeof(bool), true);
			object propertyValue3 = JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), typeof(bool), null);
			if (propertyValue3 != null)
			{
				this.a = new bool?((bool)propertyValue3);
			}
			else
			{
				this.a = null;
			}
			this.b = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓒᓛᓜᓝᒽᓊᓋᒸᓏᓏᓜᓎᓝ"), typeof(int), 2);
			this.t = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓌᓞᓜᒸᓗᒬᓕᓒᓌᓔ"), typeof(bool), true);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), new Size(16, 16));
			this.b = (Size)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓝᓎᓖᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			this.f = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓞᓕᓝᓒᒵᓒᓗᓎ"), typeof(bool), false);
			this.b = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒹᓊᓗᓎᓕᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.b != null)
			{
				this.b.a = this;
			}
			else
			{
				this.b = new UIFormatStyle(this);
			}
			this.i = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗ"), typeof(bool), false);
			this.k = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒯᓘᓌᓞᓜᒻᓎᓌᓝᓊᓗᓐᓕᓎ"), typeof(bool), true);
			this.h = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒽᓊᓋᓜ"), typeof(bool), true);
			this.g = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), typeof(bool), true);
			this.TabDisplay = (TabDisplay)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ"), typeof(TabDisplay), TabDisplay.ImageAndText);
			this.a = null;
			PropertyValue propertyValue4 = A_1[global::a.a("ᒽᓊᓋᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue4 != null)
			{
				propertyValue4.DeserializeObject(this.TabsStateStyles);
			}
			this.a = (TabStripAlignment)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓊᓋᒼᓝᓛᓒᓙᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(TabStripAlignment), TabStripAlignment.Top);
			this.a = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓊᓋᒼᓝᓛᓒᓙᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.a = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓊᓋᒼᓝᓛᓒᓙᒸᓏᓏᓜᓎᓝ"), typeof(int), 2);
			this.a = (TextOrientation)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓎᓡᓝᒸᓛᓒᓎᓗᓝᓊᓝᓒᓘᓗ"), typeof(TextOrientation), TextOrientation.Default);
			this.a = (TabVisualStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(TabVisualStyle), TabVisualStyle.Light3D);
			int num = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓍᓎᓡ"), typeof(int), -1);
			if (num != -1)
			{
				if (this.a.Count > num)
				{
					this.SelectedIndex = num;
				}
				else
				{
					this.SelectedIndex = -1;
				}
			}
			else
			{
				this.SelectedIndex = -1;
			}
			this.g();
			this.h();
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x0007C5B4 File Offset: 0x0007A7B4
		protected override void Dispose(bool disposing)
		{
			if (this.c && !base.DesignMode)
			{
				this.SaveComponentSettings();
			}
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060013DE RID: 5086 RVA: 0x0007C62B File Offset: 0x0007A82B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(TabPagesEditor), typeof(UITypeEditor))]
		[Description("The collection of tab pages in this tab control.")]
		public UITabPageCollection TabPages
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x0007C633 File Offset: 0x0007A833
		private void f()
		{
			this.a = new Container();
			base.Size = new Size(200, 100);
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060013E0 RID: 5088 RVA: 0x0007C652 File Offset: 0x0007A852
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Control.ControlCollection Controls
		{
			get
			{
				return base.Controls;
			}
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x0007C65C File Offset: 0x0007A85C
		internal void a(UITabPage A_1)
		{
			if (base.Container != null && A_1.Container == null)
			{
				base.Container.Add(A_1);
			}
			if (!this.Controls.Contains(A_1))
			{
				this.Controls.Add(A_1);
			}
			bool flag = this.b != null && !this.b.TabVisible && A_1.TabVisible;
			if (A_1.b || this.a.Count == 1 || flag)
			{
				if (!this.b)
				{
					this.SelectedTab = A_1;
					A_1.Visible = true;
					if (this.e && base.IsHandleCreated)
					{
						Graphics graphics = base.CreateGraphics();
						this.b(graphics);
						graphics.Dispose();
					}
				}
			}
			else
			{
				A_1.Visible = false;
			}
			base.Invalidate(true);
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x0007C724 File Offset: 0x0007A924
		internal void b(UITabPage A_1)
		{
			if (A_1.Selected)
			{
				for (int i = A_1.a + 1; i < this.a.Count; i++)
				{
					UITabPage uitabPage = this.a[i];
					if (uitabPage.TabVisible)
					{
						this.SelectedTab = uitabPage;
						return;
					}
				}
				for (int j = A_1.a - 1; j >= 0; j--)
				{
					UITabPage uitabPage2 = this.a[j];
					if (uitabPage2.Visible)
					{
						this.SelectedTab = uitabPage2;
						return;
					}
				}
				return;
			}
			this.SelectedTab = A_1;
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x0007C7AB File Offset: 0x0007A9AB
		// (set) Token: 0x060013E4 RID: 5092 RVA: 0x0007C7B3 File Offset: 0x0007A9B3
		[Description("Specifies the parts of the border that will be painted in the control. This property has no effect using Windows XP style.")]
		[DefaultValue(PageBorder.All)]
		public PageBorder PageBorder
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
					this.h();
				}
			}
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x0007C7CC File Offset: 0x0007A9CC
		internal void c(UITabPage A_1)
		{
			if (A_1.Selected)
			{
				if (this.TabPages.Count > 0)
				{
					this.SelectedTab = this.a(A_1.a, true);
				}
				else
				{
					this.b = null;
				}
			}
			if (base.Container != null && A_1.Container != null)
			{
				A_1.Container.Remove(A_1);
			}
			if (this.Controls.Contains(A_1))
			{
				try
				{
					if (A_1.ContainsFocus)
					{
						base.Focus();
					}
					this.Controls.Remove(A_1);
				}
				catch
				{
				}
			}
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x0007C868 File Offset: 0x0007AA68
		private UITabPage a(int A_1, bool A_2)
		{
			for (int i = A_1; i < this.a.Count; i++)
			{
				UITabPage uitabPage = this.a[i];
				if (uitabPage.TabVisible && uitabPage.Enabled)
				{
					return uitabPage;
				}
			}
			if (!A_2)
			{
				return null;
			}
			if (this.TabPages.Count > A_1)
			{
				return this.a[A_1];
			}
			return this.a[this.a.Count - 1];
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x0007C8E4 File Offset: 0x0007AAE4
		private UITabPage a(int A_1)
		{
			for (int i = A_1; i >= 0; i--)
			{
				UITabPage uitabPage = this.a[i];
				if (uitabPage.TabVisible && uitabPage.Enabled)
				{
					return uitabPage;
				}
			}
			return null;
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x0007C920 File Offset: 0x0007AB20
		internal void g()
		{
			this.d = 0;
			foreach (object obj in this.a)
			{
				UITabPage uitabPage = (UITabPage)obj;
				uitabPage.d = true;
			}
			this.h();
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x0007C988 File Offset: 0x0007AB88
		internal void h()
		{
			this.e = true;
			base.Invalidate(true);
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x0007C998 File Offset: 0x0007AB98
		// (set) Token: 0x060013EB RID: 5099 RVA: 0x0007C9A0 File Offset: 0x0007ABA0
		[Description("Indicates the area of the control where the tabs are aligned.")]
		[Localizable(false)]
		[DefaultValue(TabStripAlignment.Top)]
		public TabStripAlignment TabStripAlignment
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
						this.b.g();
					}
					this.g();
				}
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060013EC RID: 5100 RVA: 0x0007C9CB File Offset: 0x0007ABCB
		// (set) Token: 0x060013ED RID: 5101 RVA: 0x0007C9D3 File Offset: 0x0007ABD3
		[DefaultValue(TabDisplay.ImageAndText)]
		[Localizable(false)]
		[Description("Specifies the how the tab pages will be drawn on the control.")]
		public TabDisplay TabDisplay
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

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060013EE RID: 5102 RVA: 0x0007C9EB File Offset: 0x0007ABEB
		// (set) Token: 0x060013EF RID: 5103 RVA: 0x0007C9F3 File Offset: 0x0007ABF3
		[Description("Specifies the orientation of the text of the pages in the control.")]
		[Localizable(false)]
		[DefaultValue(TextOrientation.Default)]
		public TextOrientation TextOrientation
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

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060013F0 RID: 5104 RVA: 0x0007CA0B File Offset: 0x0007AC0B
		// (set) Token: 0x060013F1 RID: 5105 RVA: 0x0007CA13 File Offset: 0x0007AC13
		[Description("Indicates whether more than one row of tabs can be displayed.")]
		[DefaultValue(false)]
		[Localizable(true)]
		public bool MultiLine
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
					this.g();
				}
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060013F2 RID: 5106 RVA: 0x0007CA2B File Offset: 0x0007AC2B
		// (set) Token: 0x060013F3 RID: 5107 RVA: 0x0007CA33 File Offset: 0x0007AC33
		[Browsable(false)]
		[Localizable(true)]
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

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x0007CA3C File Offset: 0x0007AC3C
		// (set) Token: 0x060013F5 RID: 5109 RVA: 0x0007CA44 File Offset: 0x0007AC44
		[DefaultValue(true)]
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a tab page.")]
		[Localizable(true)]
		public bool ShowToolTips
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x0007CA4D File Offset: 0x0007AC4D
		// (set) Token: 0x060013F7 RID: 5111 RVA: 0x0007CA55 File Offset: 0x0007AC55
		[Description("Represents the offset of the tab strip in the control.")]
		[Localizable(true)]
		[DefaultValue(2)]
		public int TabStripOffset
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 2)
				{
					value = 2;
				}
				if (this.a != value)
				{
					this.a = value;
					this.h();
				}
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x0007CA74 File Offset: 0x0007AC74
		// (set) Token: 0x060013F9 RID: 5113 RVA: 0x0007CA7C File Offset: 0x0007AC7C
		[Localizable(true)]
		[Description("Represents the offset of the first tab page in the control.")]
		[DefaultValue(2)]
		public int FirstTabOffset
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value < 2)
				{
					value = 2;
				}
				if (this.b != value)
				{
					this.b = value;
					this.h();
				}
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x0007CA9B File Offset: 0x0007AC9B
		// (set) Token: 0x060013FB RID: 5115 RVA: 0x0007CAA3 File Offset: 0x0007ACA3
		[Description("Indicates whether the tab strip will be displayed in the control.")]
		[DefaultValue(true)]
		public bool ShowTabs
		{
			get
			{
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					this.h();
				}
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x0007CABB File Offset: 0x0007ACBB
		// (set) Token: 0x060013FD RID: 5117 RVA: 0x0007CAD8 File Offset: 0x0007ACD8
		[DefaultValue(-1)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int SelectedIndex
		{
			get
			{
				if (this.b != null)
				{
					return this.b.a;
				}
				return this.c;
			}
			set
			{
				if (this.SelectedIndex != value)
				{
					if (this.a.Count == 0)
					{
						this.c = -1;
						return;
					}
					if (value >= 0)
					{
						this.c = value;
						if (this.a.Count > value)
						{
							this.SelectedTab = this.a[value];
						}
					}
				}
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060013FE RID: 5118 RVA: 0x0007CB2E File Offset: 0x0007AD2E
		// (set) Token: 0x060013FF RID: 5119 RVA: 0x0007CB36 File Offset: 0x0007AD36
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public UITabPage InputFocusTab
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
					this.EnsureVisible(this.a);
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06001400 RID: 5120 RVA: 0x0007CB5A File Offset: 0x0007AD5A
		// (set) Token: 0x06001401 RID: 5121 RVA: 0x0007CB62 File Offset: 0x0007AD62
		[Description("Specifies whether a button for closing the selected tab is displayed. This property has no effect if the Multiline property of the UITab is set as true.")]
		[DefaultValue(false)]
		public bool ShowCloseButton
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
					this.h();
				}
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06001402 RID: 5122 RVA: 0x0007CB7A File Offset: 0x0007AD7A
		// (set) Token: 0x06001403 RID: 5123 RVA: 0x0007CB84 File Offset: 0x0007AD84
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public UITabPage SelectedTab
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (value == null && this.s())
					{
						throw new ArgumentNullException();
					}
					if (value != null && !this.a.Contains(value) && JNSBD.b(value) != this)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᒼᓎᓕᓎᓌᓝᓎᓍᒽᓊᓋᒉᓖᓞᓜᓝᒉᓋᓎᒉᓒᓗᒉᓝᓑᓎᒉᒽᓊᓋᒹᓊᓐᓎᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕ"));
					}
					if (value != null && !value.TabVisible)
					{
						this.c(value.Index);
						return;
					}
					TabCancelEventArgs tabCancelEventArgs = new TabCancelEventArgs(this.b, value);
					this.OnChangingSelectedTab(tabCancelEventArgs);
					if (tabCancelEventArgs.Cancel && this.b != null)
					{
						return;
					}
					TabEventArgs tabEventArgs = new TabEventArgs(this.b, value);
					if (this.b != null)
					{
						this.b.Visible = false;
						this.b.b = false;
					}
					this.b = value;
					if (this.a != value)
					{
						this.a = value;
					}
					if (this.b != null)
					{
						this.b.Visible = true;
						this.b.b = true;
					}
					else
					{
						this.f = -1;
					}
					this.g();
					if (this.e)
					{
						Form form = JNSBD.a(this);
						if (form != null && !form.Disposing && form.Visible)
						{
							Graphics graphics = base.CreateGraphics();
							this.b(graphics);
							graphics.Dispose();
						}
					}
					if (!this.MultiLine)
					{
						this.EnsureVisible(this.b);
					}
					base.Update();
					this.OnSelectedTabChanged(tabEventArgs);
					if (this.b != null)
					{
						JNSCD jnscd = this.a.a(this.b);
						if (jnscd != null)
						{
							try
							{
								Form form2 = JNSBD.a(this);
								if (form2 != null && !form2.Disposing && form2.Visible)
								{
									base.AccessibilityNotifyClients(AccessibleEvents.Focus, jnscd.a);
								}
							}
							catch
							{
							}
						}
					}
				}
			}
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x0007CD48 File Offset: 0x0007AF48
		public void EnsureVisible(UITabPage tabPage)
		{
			if (tabPage != null)
			{
				JNSCD jnscd = this.a.a(tabPage);
				if (jnscd != null)
				{
					bool flag = false;
					if (this.f != tabPage.Index)
					{
						if (this.m)
						{
							int num = this.a.Right;
							if (this.a != null && this.a.a())
							{
								num = this.a.c.Left;
							}
							if (jnscd.c.Right >= num)
							{
								if (this.f < this.a.Count - 1)
								{
									this.f++;
									flag = true;
								}
							}
							else if (jnscd.c.X < this.a.Left && this.f > 0)
							{
								this.f--;
								flag = true;
							}
						}
						else
						{
							int num2 = this.a.Bottom;
							if (this.a != null && this.a.a())
							{
								num2 = this.a.c.Top;
							}
							if (jnscd.c.Bottom >= num2)
							{
								if (this.f < this.a.Count - 1)
								{
									this.f++;
									flag = true;
								}
							}
							else if (jnscd.c.Top < this.a.Top && this.f > 0)
							{
								this.f--;
								flag = true;
							}
						}
						if (flag)
						{
							Form form = JNSBD.a(this);
							if (form != null && !form.Disposing && form.Visible)
							{
								Graphics graphics = base.CreateGraphics();
								this.b(graphics);
								graphics.Dispose();
							}
							this.EnsureVisible(tabPage);
							base.Invalidate();
						}
					}
				}
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06001405 RID: 5125 RVA: 0x0007CF15 File Offset: 0x0007B115
		// (set) Token: 0x06001406 RID: 5126 RVA: 0x0007CF1D File Offset: 0x0007B11D
		[Description("The ImageList object from which this tabs takes its images.")]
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
					this.g();
				}
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06001407 RID: 5127 RVA: 0x0007CF35 File Offset: 0x0007B135
		// (set) Token: 0x06001408 RID: 5128 RVA: 0x0007CF3D File Offset: 0x0007B13D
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
					this.h();
				}
			}
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x0007CF5A File Offset: 0x0007B15A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageSize()
		{
			return !this.a.Equals(new Size(16, 16));
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x0007CF7E File Offset: 0x0007B17E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageSize()
		{
			this.ImageSize = new Size(16, 16);
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x0600140B RID: 5131 RVA: 0x0007CF8F File Offset: 0x0007B18F
		// (set) Token: 0x0600140C RID: 5132 RVA: 0x0007CF97 File Offset: 0x0007B197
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

		// Token: 0x0600140D RID: 5133 RVA: 0x0007CFA0 File Offset: 0x0007B1A0
		internal Color i()
		{
			if (this.BackColor == SystemColors.Control && this.VisualStyle != TabVisualStyle.Office2007 && (!this.UseThemes || !JNSG.a(this.m())))
			{
				return JNSBD.a(ColorName.Control, this.o());
			}
			return this.BackColor;
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x0007CFF0 File Offset: 0x0007B1F0
		internal Color j()
		{
			if (this.ForeColor == SystemColors.ControlText && this.o() != null)
			{
				return this.o().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x0600140F RID: 5135 RVA: 0x0007D01E File Offset: 0x0007B21E
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The format style properties used to draw the background of the tab strip.")]
		public UIFormatStyle TabStripFormatStyle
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

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x0007D03A File Offset: 0x0007B23A
		[Description("Represents the format style properties used to draw the background of the UITabPage.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle PanelFormatStyle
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

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06001411 RID: 5137 RVA: 0x0007D056 File Offset: 0x0007B256
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object that holds the format styles used to draw the tab pages in their different states.")]
		public UIStateStyles TabsStateStyles
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIStateStyles(this);
				}
				return this.a;
			}
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x0007D072 File Offset: 0x0007B272
		internal int k()
		{
			return this.d;
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x0007D07A File Offset: 0x0007B27A
		internal void b(int A_1)
		{
			if (this.d < A_1)
			{
				this.d = A_1;
			}
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x0007D08C File Offset: 0x0007B28C
		private int a(Graphics A_1)
		{
			if (!this.s())
			{
				return 0;
			}
			if (this.k() == 0)
			{
				foreach (object obj in this.TabPages)
				{
					UITabPage uitabPage = (UITabPage)obj;
					uitabPage.a(A_1);
				}
			}
			return this.k();
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06001415 RID: 5141 RVA: 0x0007D100 File Offset: 0x0007B300
		// (set) Token: 0x06001416 RID: 5142 RVA: 0x0007D108 File Offset: 0x0007B308
		[Description("Indicates the size of the control's tabs.")]
		[Localizable(true)]
		public Size ItemSize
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
					this.g();
				}
			}
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x0007D125 File Offset: 0x0007B325
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemSize()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x0007D135 File Offset: 0x0007B335
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemSize()
		{
			this.ItemSize = Size.Empty;
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06001419 RID: 5145 RVA: 0x0007D142 File Offset: 0x0007B342
		// (set) Token: 0x0600141A RID: 5146 RVA: 0x0007D164 File Offset: 0x0007B364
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
					this.g();
				}
			}
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x0007D1A5 File Offset: 0x0007B3A5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.g();
			}
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x0007D1C6 File Offset: 0x0007B3C6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x0007D1D3 File Offset: 0x0007B3D3
		// (set) Token: 0x0600141E RID: 5150 RVA: 0x0007D1EF File Offset: 0x0007B3EF
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public bool UseThemes
		{
			get
			{
				if (this.o() != null)
				{
					return this.o().UseThemes;
				}
				return this.j;
			}
			set
			{
				if (this.j != value)
				{
					this.j = value;
					this.h();
				}
			}
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x0007D207 File Offset: 0x0007B407
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.j;
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x0007D212 File Offset: 0x0007B412
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06001421 RID: 5153 RVA: 0x0007D21B File Offset: 0x0007B41B
		// (set) Token: 0x06001422 RID: 5154 RVA: 0x0007D223 File Offset: 0x0007B423
		[Description("Indicates how tabs are sized.")]
		[Localizable(true)]
		[DefaultValue(TabSizeMode.Normal)]
		public TabSizeMode SizeMode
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

		// Token: 0x06001423 RID: 5155 RVA: 0x0007D23C File Offset: 0x0007B43C
		private void a(Graphics A_1, int A_2, int A_3)
		{
			this.a = new ArrayList();
			int num = base.ClientRectangle.Top + A_3;
			int num2 = base.ClientRectangle.Left + A_2;
			bool flag = this.a == TabStripAlignment.Left;
			if (!flag)
			{
				num2 = base.ClientRectangle.Right - this.e - A_2;
			}
			this.a = new Rectangle(num2, num, this.e, base.ClientRectangle.Height);
			ArrayList arrayList = new ArrayList();
			int num3 = 0;
			int a_ = 0;
			int num4 = 0;
			if (this.VisualStyle == TabVisualStyle.Flat && !this.u)
			{
				num4 = 2;
			}
			int num5 = 0;
			bool flag2 = true;
			int num6;
			foreach (object obj in this.TabPages)
			{
				UITabPage uitabPage = (UITabPage)obj;
				if (uitabPage.d)
				{
					uitabPage.a(A_1);
				}
				JNSCD jnscd = new JNSCD(uitabPage.Text, uitabPage, this.a);
				if (!uitabPage.TabVisible)
				{
					jnscd.a(false);
					this.a.a(jnscd);
					uitabPage.Visible = false;
				}
				else
				{
					jnscd.b(uitabPage.Enabled && base.Enabled);
					jnscd.a = this.d(uitabPage);
					this.a.a(jnscd);
					if (num5 > 0 && num3 + uitabPage.c().Height > base.Height - A_3)
					{
						flag2 = true;
						this.a.Width = this.a.Width + this.e;
						if (flag)
						{
							num2 += this.e;
						}
						else
						{
							num2 -= this.e;
							this.a.X = this.a.X - this.e;
						}
						num = base.ClientRectangle.Top + A_3;
						if (this.a == TabSizeMode.FillToRight)
						{
							int y = num;
							num6 = base.Height - num3 - A_3;
							if (num6 > 0)
							{
								int num7;
								if (arrayList.Count > 0)
								{
									num7 = num6 % arrayList.Count;
									num6 /= arrayList.Count;
								}
								else
								{
									num7 = 0;
								}
								int num8 = 0;
								foreach (object obj2 in arrayList)
								{
									JNSCD jnscd2 = (JNSCD)obj2;
									Rectangle rectangle = jnscd2.c;
									rectangle.Height += num6;
									rectangle.Y = y;
									if (num8 == arrayList.Count - 1)
									{
										if (jnscd2.d() && !this.m())
										{
											rectangle.Height -= 2;
										}
										rectangle.Height += num7;
									}
									jnscd2.b = rectangle;
									jnscd2.c = rectangle;
									y = rectangle.Bottom;
									num8++;
								}
							}
						}
						this.a.Add(arrayList);
						arrayList = new ArrayList();
						num3 = 0;
					}
					num5++;
					Rectangle rectangle2;
					if (flag)
					{
						rectangle2 = new Rectangle(num2 + num4, num, this.e - num4, uitabPage.c().Height);
					}
					else
					{
						rectangle2 = new Rectangle(num2, num, this.e - num4, uitabPage.c().Height);
					}
					if (rectangle2.Height > base.Height - A_3)
					{
						rectangle2.Height = base.Height - A_3;
					}
					jnscd.c = rectangle2;
					jnscd.b = rectangle2;
					jnscd.a = this.a.Count;
					arrayList.Add(jnscd);
					num += uitabPage.c().Height;
					num3 += uitabPage.c().Height;
					jnscd.a = flag2;
					if (this.m() && uitabPage == this.b && flag2 && this.a != TextOrientation.Horizontal)
					{
						jnscd.a(true);
						JNSCD jnscd3 = jnscd;
						jnscd3.c.Height = jnscd3.c.Height + jnscd.c.Width;
						num3 += jnscd.c.Width;
						num += jnscd.c.Width;
					}
					if (this.a == TextOrientation.Horizontal)
					{
						jnscd.b(false);
					}
					jnscd.b = true;
					flag2 = false;
					jnscd.b = true;
					if (uitabPage == this.b)
					{
						jnscd.d(true);
						a_ = this.a.Count;
					}
					else
					{
						uitabPage.Visible = false;
					}
				}
			}
			this.a.Add(arrayList);
			num6 = base.Height - num3 - A_3;
			if (this.a == TabSizeMode.FillToRight && num6 > 0 && arrayList.Count > 0)
			{
				int num7 = num6 % arrayList.Count;
				num6 /= arrayList.Count;
				int y = base.ClientRectangle.Top + A_3;
				int num9 = 0;
				foreach (object obj3 in arrayList)
				{
					JNSCD jnscd4 = (JNSCD)obj3;
					Rectangle rectangle = jnscd4.c;
					rectangle.Height += num6;
					rectangle.Y = y;
					if (num9 == arrayList.Count - 1)
					{
						if (jnscd4.d() && !this.m())
						{
							rectangle.Height -= 2;
						}
						rectangle.Height += num7;
					}
					jnscd4.b = rectangle;
					jnscd4.c = rectangle;
					y = rectangle.Bottom;
					num9++;
				}
			}
			if (this.a.Count > 1)
			{
				this.a(this.a, a_, false);
			}
			this.l();
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x0007D870 File Offset: 0x0007BA70
		private void b(Graphics A_1, int A_2, int A_3)
		{
			int num = base.ClientRectangle.Top + A_3;
			int num2 = base.ClientRectangle.Left + A_2;
			bool flag = this.a == TabStripAlignment.Top;
			if (!flag)
			{
				num = base.ClientRectangle.Bottom - this.e - A_3;
			}
			this.a = new Rectangle(num2, num, base.ClientRectangle.Width, this.e);
			this.a = new ArrayList();
			ArrayList arrayList = new ArrayList();
			int num3 = 0;
			int a_ = 0;
			int num4 = 0;
			if (this.VisualStyle == TabVisualStyle.Flat && !this.u)
			{
				num4 = 2;
			}
			int num5 = 0;
			bool flag2 = true;
			int num6;
			foreach (object obj in this.TabPages)
			{
				UITabPage uitabPage = (UITabPage)obj;
				if (uitabPage.d)
				{
					uitabPage.a(A_1);
				}
				JNSCD jnscd = new JNSCD(uitabPage.Text, uitabPage, this.a);
				if (!uitabPage.TabVisible)
				{
					jnscd.a(false);
					this.a.a(jnscd);
					uitabPage.Visible = false;
				}
				else
				{
					jnscd.b(base.Enabled && uitabPage.Enabled);
					jnscd.a = this.d(uitabPage);
					this.a.a(jnscd);
					if (num3 + uitabPage.c().Width > base.Width - A_2 && num5 > 0)
					{
						flag2 = true;
						this.a.Height = this.a.Height + this.e;
						if (flag)
						{
							num += this.e;
						}
						else
						{
							num -= this.e;
							this.a.Y = this.a.Y - this.e;
						}
						num2 = base.ClientRectangle.Left + A_2;
						if (this.a == TabSizeMode.FillToRight)
						{
							int x = num2;
							num6 = base.Width - num3 - A_2;
							if (num6 > 0)
							{
								int num7;
								if (arrayList.Count > 0)
								{
									num7 = num6 % arrayList.Count;
									num6 /= arrayList.Count;
								}
								else
								{
									num7 = 0;
								}
								int num8 = 0;
								foreach (object obj2 in arrayList)
								{
									JNSCD jnscd2 = (JNSCD)obj2;
									Rectangle rectangle = jnscd2.c;
									rectangle.Width += num6;
									rectangle.X = x;
									if (num8 == arrayList.Count - 1)
									{
										if (jnscd2.d() && !this.m())
										{
											rectangle.Width -= 2;
										}
										rectangle.Width += num7;
									}
									jnscd2.b = rectangle;
									jnscd2.c = rectangle;
									x = rectangle.Right;
									num8++;
								}
							}
						}
						this.a.Add(arrayList);
						arrayList = new ArrayList();
						num3 = 0;
					}
					num5++;
					Rectangle rectangle2;
					if (flag)
					{
						rectangle2 = new Rectangle(num2, num + num4, uitabPage.c().Width, this.e - num4);
					}
					else
					{
						rectangle2 = new Rectangle(num2, num, uitabPage.c().Width, this.e - num4);
					}
					if (rectangle2.Width > base.Width - A_2)
					{
						rectangle2.Width = base.Width - A_2;
					}
					jnscd.c = rectangle2;
					arrayList.Add(jnscd);
					jnscd.a = this.a.Count;
					num2 += uitabPage.c().Width;
					num3 += uitabPage.c().Width;
					jnscd.a = flag2;
					if (this.m() && uitabPage == this.b && flag2 && this.a != TextOrientation.Vertical)
					{
						JNSCD jnscd3 = jnscd;
						jnscd3.c.Width = jnscd3.c.Width + jnscd.c.Height;
						jnscd.a(true);
						num3 += jnscd.c.Height;
						num2 += jnscd.c.Height;
					}
					if (this.a == TextOrientation.Vertical)
					{
						jnscd.b(false);
					}
					jnscd.b = true;
					flag2 = false;
					if (uitabPage == this.b)
					{
						jnscd.d(true);
						a_ = this.a.Count;
					}
					else
					{
						uitabPage.Visible = false;
					}
				}
			}
			this.a.Add(arrayList);
			num6 = base.Width - num3 - A_2;
			if (this.a == TabSizeMode.FillToRight && num6 > 0 && arrayList.Count > 0)
			{
				int num7 = num6 % arrayList.Count;
				num6 /= arrayList.Count;
				int x = base.ClientRectangle.Left + A_2;
				int num9 = 0;
				foreach (object obj3 in arrayList)
				{
					JNSCD jnscd4 = (JNSCD)obj3;
					Rectangle rectangle = jnscd4.c;
					rectangle.Width += num6;
					rectangle.X = x;
					if (num9 == arrayList.Count - 1)
					{
						if (jnscd4.d() && !this.m())
						{
							rectangle.Width -= 2;
						}
						rectangle.Width += num7;
					}
					jnscd4.b = rectangle;
					jnscd4.c = rectangle;
					x = rectangle.Right;
					num9++;
				}
			}
			if (this.a.Count > 1)
			{
				this.a(this.a, a_, true);
			}
			this.l();
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x0007DE94 File Offset: 0x0007C094
		private void l()
		{
			bool flag = this.VisualStyle == TabVisualStyle.Flat && !this.u;
			bool flag2 = this.TabStripAlignment == TabStripAlignment.Top || this.TabStripAlignment == TabStripAlignment.Left;
			bool flag3 = this.m();
			foreach (object obj in this.a)
			{
				JNSCD jnscd = (JNSCD)obj;
				Size size = jnscd.c.Size;
				Rectangle rectangle = jnscd.c;
				if (jnscd.d())
				{
					if (!flag3)
					{
						if (flag)
						{
							rectangle.Inflate(1, 1);
							if (this.l)
							{
								rectangle.Width--;
								if (!flag2)
								{
									rectangle.Y--;
								}
							}
							else
							{
								rectangle.Height--;
								if (!flag2)
								{
									rectangle.X--;
								}
							}
						}
						else
						{
							rectangle.Inflate(2, 2);
						}
						jnscd.c = rectangle;
					}
					else if (this.VisualStyle == TabVisualStyle.Office2007)
					{
						switch (this.a)
						{
						case TabStripAlignment.Top:
							rectangle.Height++;
							break;
						case TabStripAlignment.Left:
							rectangle.Width++;
							break;
						case TabStripAlignment.Right:
							rectangle.Width += 2;
							rectangle.X--;
							break;
						case TabStripAlignment.Bottom:
							rectangle.Height += 2;
							rectangle.Y--;
							break;
						}
						jnscd.c = rectangle;
					}
				}
				if (flag3 && (!this.MultiLine || jnscd.a()) && this.VisualStyle != TabVisualStyle.Office2007)
				{
					if (this.m)
					{
						if (this.a != TextOrientation.Vertical)
						{
							rectangle.Width -= rectangle.Height;
							rectangle.X += rectangle.Height;
						}
						else
						{
							rectangle.Width -= 5;
							rectangle.X += 5;
						}
					}
					else if (this.a != TextOrientation.Horizontal)
					{
						rectangle.Height -= rectangle.Width;
						rectangle.Y += rectangle.Width;
					}
					else
					{
						rectangle.Height -= 5;
						rectangle.Y += 5;
					}
				}
				if ((this.a != TabDisplay.Text && jnscd.a != null) || jnscd.a().Icon != null)
				{
					if (this.TabDisplay == TabDisplay.Image || jnscd.a.Length == 0)
					{
						jnscd.a = rectangle;
						jnscd.b = Rectangle.Empty;
					}
					else
					{
						Size size2 = Size.Empty;
						if (!this.a.IsEmpty)
						{
							size2 = this.a;
						}
						else if (jnscd.a().Icon != null)
						{
							size2 = jnscd.a().Icon.Size;
						}
						else
						{
							size2 = jnscd.a.Size;
						}
						UITabPage uitabPage = jnscd.a();
						if (this.l)
						{
							if (size2.Width >= size.Width)
							{
								jnscd.a = Rectangle.Empty;
								jnscd.b = rectangle;
							}
							else
							{
								int num = (rectangle.Width - uitabPage.c().Width) / 2;
								if (num <= 3)
								{
									num = 3;
								}
								jnscd.a = new Rectangle(rectangle.X + num, rectangle.Y, size2.Width, rectangle.Height);
								jnscd.b = new Rectangle(rectangle.X + size2.Width + num, rectangle.Y, rectangle.Width - (size2.Width + num + 3), rectangle.Height);
							}
						}
						else if (size2.Height >= size.Height)
						{
							jnscd.a = Rectangle.Empty;
							jnscd.b = rectangle;
						}
						else
						{
							int num2 = (rectangle.Height - uitabPage.c().Height) / 2;
							if (num2 <= 3)
							{
								num2 = 3;
							}
							jnscd.a = new Rectangle(rectangle.X, rectangle.Y + num2, rectangle.Width, size2.Height);
							jnscd.b = new Rectangle(rectangle.X, rectangle.Y + size2.Height + num2, rectangle.Width, rectangle.Height - (size2.Height + num2 + 3));
						}
					}
				}
				else
				{
					jnscd.b = rectangle;
					jnscd.a = Rectangle.Empty;
				}
				if (jnscd.d() && !flag3)
				{
					if (this.l)
					{
						if (!jnscd.a.IsEmpty)
						{
							jnscd.a.Offset(0, -1);
						}
						if (!jnscd.b.IsEmpty)
						{
							jnscd.b.Offset(0, -1);
						}
					}
					else
					{
						if (!jnscd.a.IsEmpty)
						{
							jnscd.a.Offset(-1, 0);
						}
						if (!jnscd.b.IsEmpty)
						{
							jnscd.b.Offset(-1, 0);
						}
					}
				}
			}
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x0007E3DC File Offset: 0x0007C5DC
		private void a(ArrayList A_1, int A_2, bool A_3)
		{
			if (A_2 != A_1.Count)
			{
				ArrayList arrayList = (ArrayList)A_1[A_2];
				ArrayList arrayList2 = (ArrayList)A_1[A_1.Count - 1];
				int num;
				int num2;
				if (A_3)
				{
					num = ((JNSCD)arrayList[0]).c.Top;
					num2 = ((JNSCD)arrayList2[0]).c.Top;
				}
				else
				{
					num = ((JNSCD)arrayList[0]).c.Left;
					num2 = ((JNSCD)arrayList2[0]).c.Left;
				}
				foreach (object obj in arrayList)
				{
					JNSCD jnscd = (JNSCD)obj;
					jnscd.a = this.a.Count - 1;
					if (A_3)
					{
						jnscd.c.Y = num2;
						jnscd.a.Y = num2;
						jnscd.b.Y = num2;
					}
					else
					{
						jnscd.c.X = num2;
						jnscd.a.X = num2;
						jnscd.b.X = num2;
					}
				}
				foreach (object obj2 in arrayList2)
				{
					JNSCD jnscd2 = (JNSCD)obj2;
					jnscd2.a = A_2;
					if (A_3)
					{
						jnscd2.c.Y = num;
						jnscd2.a.Y = num;
						jnscd2.b.Y = num;
					}
					else
					{
						jnscd2.c.X = num;
						jnscd2.b.X = num;
						jnscd2.a.X = num;
					}
				}
				A_1[A_2] = arrayList2;
				A_1[A_1.Count - 1] = arrayList;
			}
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x0007E5DC File Offset: 0x0007C7DC
		internal bool m()
		{
			return this.VisualStyle == TabVisualStyle.Office2003 || this.VisualStyle == TabVisualStyle.VS2005 || this.VisualStyle == TabVisualStyle.Office2007;
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x0007E5FC File Offset: 0x0007C7FC
		// (set) Token: 0x06001429 RID: 5161 RVA: 0x0007E648 File Offset: 0x0007C848
		[Localizable(false)]
		[Description("Specifies the visual appearance of the control's tabs.")]
		public TabVisualStyle VisualStyle
		{
			get
			{
				if (this.o() == null)
				{
					return this.a;
				}
				if (this.o().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return TabVisualStyle.Light3D;
				}
				if (this.o().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return TabVisualStyle.VS2005;
				}
				if (this.o().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return TabVisualStyle.Office2007;
				}
				return TabVisualStyle.Office2003;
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

		// Token: 0x0600142A RID: 5162 RVA: 0x0007E660 File Offset: 0x0007C860
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != TabVisualStyle.Light3D;
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x0007E66E File Offset: 0x0007C86E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = TabVisualStyle.Light3D;
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600142C RID: 5164 RVA: 0x0007E677 File Offset: 0x0007C877
		// (set) Token: 0x0600142D RID: 5165 RVA: 0x0007E698 File Offset: 0x0007C898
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
					this.a = null;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x0007E6D5 File Offset: 0x0007C8D5
		// (set) Token: 0x0600142F RID: 5167 RVA: 0x0007E6F1 File Offset: 0x0007C8F1
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.o() != null)
				{
					return this.o().Office2007CustomColor;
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

		// Token: 0x06001430 RID: 5168 RVA: 0x0007E716 File Offset: 0x0007C916
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x0007E726 File Offset: 0x0007C926
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x0007E733 File Offset: 0x0007C933
		// (set) Token: 0x06001433 RID: 5171 RVA: 0x0007E73C File Offset: 0x0007C93C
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
					this.p();
				}
			}
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x0007E79D File Offset: 0x0007C99D
		internal JNSBQ n()
		{
			if (this.a == null)
			{
				this.a = new JNSBQ(this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			return this.a;
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06001435 RID: 5173 RVA: 0x0007E7C4 File Offset: 0x0007C9C4
		// (set) Token: 0x06001436 RID: 5174 RVA: 0x0007E7CC File Offset: 0x0007C9CC
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[Category("Appearance")]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[DefaultValue(null)]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		public string ColorScheme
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
					this.p();
				}
			}
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x0007E7E9 File Offset: 0x0007C9E9
		internal JanusColorScheme o()
		{
			return this.a;
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x0007E7F1 File Offset: 0x0007C9F1
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x0007E7FA File Offset: 0x0007C9FA
		private void p()
		{
			this.a = null;
			this.a(this.q());
			this.g();
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x0007E815 File Offset: 0x0007CA15
		internal JanusColorScheme q()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.b];
			}
			return null;
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x0007E837 File Offset: 0x0007CA37
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.q())
			{
				this.p();
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x0007E855 File Offset: 0x0007CA55
		// (set) Token: 0x0600143D RID: 5181 RVA: 0x0007E85D File Offset: 0x0007CA5D
		[DefaultValue(true)]
		[Description("Indicates whether the control should display focus rectangles on the tab pages.")]
		public bool ShowFocusRectangle
		{
			get
			{
				return this.k;
			}
			set
			{
				if (this.k != value)
				{
					this.k = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x0600143E RID: 5182 RVA: 0x0007E875 File Offset: 0x0007CA75
		// (set) Token: 0x0600143F RID: 5183 RVA: 0x0007E897 File Offset: 0x0007CA97
		[Description("The color of the border of the control when it´s border is Flat.")]
		public Color FlatBorderColor
		{
			get
			{
				if (this.b.IsEmpty)
				{
					return JNSBD.a(ColorName.ControlDark, this.o());
				}
				return this.b;
			}
			set
			{
				if (!this.b.Equals(value))
				{
					this.b = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x0007E8BF File Offset: 0x0007CABF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x0007E8CF File Offset: 0x0007CACF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = Color.Empty;
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x0007E8DC File Offset: 0x0007CADC
		private void r()
		{
			int tabStripOffset = this.TabStripOffset;
			if (this.h)
			{
				if (this.a.IsEmpty)
				{
					this.b(null);
				}
				switch (this.a)
				{
				case TabStripAlignment.Top:
					this.b = new Rectangle(base.ClientRectangle.Left, this.a.Bottom, base.Width, base.Height - this.a.Height - tabStripOffset);
					break;
				case TabStripAlignment.Left:
					this.b = new Rectangle(this.a.Right, base.ClientRectangle.Top, base.Width - this.a.Width - tabStripOffset, base.Height);
					break;
				case TabStripAlignment.Right:
					this.b = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top, base.Width - this.a.Width - tabStripOffset, base.Height);
					break;
				case TabStripAlignment.Bottom:
					this.b = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top, base.Width, base.Height - this.a.Height - tabStripOffset);
					break;
				}
			}
			else
			{
				this.b = base.ClientRectangle;
			}
			if (this.UseThemes && JNSG.a(this.m()) && !this.m())
			{
				Rectangle bounds = this.b;
				if (this.a == TabStripAlignment.Left || this.a == TabStripAlignment.Top)
				{
					bounds.Offset(1, 1);
				}
				else if (this.a == TabStripAlignment.Right)
				{
					bounds.Offset(3, 1);
				}
				else
				{
					bounds.Offset(1, 3);
				}
				bounds.Width -= 4;
				bounds.Height -= 4;
				if (this.b != null)
				{
					this.b.Bounds = bounds;
				}
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5;
			if (this.VisualStyle == TabVisualStyle.Normal)
			{
				num5 = 2;
			}
			else
			{
				num5 = 1;
			}
			if (this.a == PageBorder.All)
			{
				num = num5;
				num4 = num5;
				num3 = num5;
				num2 = num5;
			}
			else if (this.a == PageBorder.StripLine)
			{
				switch (this.a)
				{
				case TabStripAlignment.Top:
					num4 = num5;
					break;
				case TabStripAlignment.Left:
					num = num5;
					break;
				case TabStripAlignment.Right:
					num2 = num5;
					break;
				case TabStripAlignment.Bottom:
					num3 = num5;
					break;
				}
			}
			this.b = new Rectangle(this.b.Left + num, this.b.Top + num4, this.b.Width - num - num2, this.b.Height - num4 - num3);
			if (this.b == null || !(this.b != this.b.Bounds))
			{
				this.b = new Rectangle(this.b.Left - num, this.b.Top - num4, this.b.Width + num + num2, this.b.Height + num4 + num3);
				return;
			}
			this.b.Bounds = this.b;
			if (this.b.Bounds == this.b)
			{
				this.r();
				return;
			}
			base.Invalidate();
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x0007EC34 File Offset: 0x0007CE34
		internal void a(bool A_1, Graphics A_2)
		{
			if (this.l != A_1)
			{
				this.l = A_1;
				foreach (object obj in this.TabPages)
				{
					UITabPage uitabPage = (UITabPage)obj;
					uitabPage.a(A_2);
				}
			}
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x0007ECA0 File Offset: 0x0007CEA0
		internal void c(int A_1)
		{
			for (int i = A_1 + 1; i < this.a.Count; i++)
			{
				UITabPage uitabPage = this.a[i];
				if (uitabPage.TabVisible)
				{
					this.SelectedTab = uitabPage;
					return;
				}
			}
			for (int j = A_1 - 1; j >= 0; j--)
			{
				UITabPage uitabPage2 = this.a[j];
				if (uitabPage2.TabVisible)
				{
					this.SelectedTab = uitabPage2;
					return;
				}
			}
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0007ED10 File Offset: 0x0007CF10
		internal bool s()
		{
			foreach (object obj in this.TabPages)
			{
				UITabPage uitabPage = (UITabPage)obj;
				if (uitabPage.TabVisible)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x0007ED74 File Offset: 0x0007CF74
		internal void b(Graphics A_1)
		{
			if (this.a == TabStripAlignment.Top || this.a == TabStripAlignment.Bottom)
			{
				this.m = true;
				if (this.a == TextOrientation.Vertical)
				{
					this.a(false, A_1);
				}
				else
				{
					this.a(true, A_1);
				}
			}
			else
			{
				this.m = false;
				if (this.a == TextOrientation.Horizontal)
				{
					this.a(true, A_1);
				}
				else
				{
					this.a(false, A_1);
				}
			}
			this.e = this.a(A_1);
			this.a.Clear();
			this.a = null;
			if (!this.s())
			{
				this.a = Rectangle.Empty;
				this.e = false;
				return;
			}
			if (this.b == null)
			{
				this.b = this.TabPages[0];
			}
			int num;
			int num2;
			if (this.m)
			{
				num = this.a;
				num2 = this.b;
			}
			else
			{
				num2 = this.a;
				num = this.b;
			}
			if (!this.h)
			{
				this.a = Rectangle.Empty;
				this.r();
				foreach (object obj in this.a)
				{
					UITabPage uitabPage = (UITabPage)obj;
					if (!uitabPage.Selected || !uitabPage.TabVisible)
					{
						uitabPage.Visible = false;
					}
				}
				this.e = false;
				return;
			}
			if (this.f)
			{
				if (this.b != null)
				{
					this.b = null;
				}
				if (this.a != null)
				{
					this.a = null;
				}
				if (this.c != null)
				{
					this.c = null;
				}
				this.f = -1;
				if (this.m)
				{
					this.b(A_1, num2, num);
				}
				else
				{
					this.a(A_1, num2, num);
				}
				this.e = false;
				this.r();
				return;
			}
			bool flag = false;
			if (this.f == -1)
			{
				this.f = 0;
				flag = true;
			}
			else if (this.f > this.TabPages.Count)
			{
				this.f = this.TabPages.Count - 1;
			}
			int num3 = base.ClientRectangle.Top + num;
			int num4 = base.ClientRectangle.Left + num2;
			bool flag2 = false;
			bool flag3 = false;
			if (this.m)
			{
				if (this.a == TabStripAlignment.Bottom)
				{
					num3 = base.ClientRectangle.Bottom - this.e - num;
				}
				this.a = new Rectangle(num4, num3, base.ClientRectangle.Width - num4, this.e);
				for (int i = this.f; i < this.TabPages.Count; i++)
				{
					UITabPage uitabPage2 = this.a[i];
					if (uitabPage2.d)
					{
						uitabPage2.a(A_1);
					}
					JNSCD jnscd = new JNSCD(uitabPage2.Text, uitabPage2, this.a);
					if (!uitabPage2.TabVisible)
					{
						jnscd.a(false);
						uitabPage2.Visible = false;
						jnscd.a = i;
						this.a.a(jnscd);
					}
					else
					{
						if (uitabPage2 == this.b)
						{
							jnscd.d(true);
							jnscd.a(true);
						}
						else
						{
							uitabPage2.Visible = false;
						}
						if (!flag3)
						{
							flag3 = true;
							jnscd.a(true);
						}
						jnscd.b(uitabPage2.Enabled && base.Enabled);
						jnscd.a = this.d(uitabPage2);
						Rectangle empty = Rectangle.Empty;
						empty = new Rectangle(num4, num3, uitabPage2.c().Width, this.e);
						jnscd.c = empty;
						jnscd.b = empty;
						if (this.m() && this.VisualStyle != TabVisualStyle.Office2007)
						{
							if (this.a != TextOrientation.Vertical)
							{
								JNSCD jnscd2 = jnscd;
								jnscd2.c.Width = jnscd2.c.Width + jnscd.c.Height;
							}
							else
							{
								jnscd.b(false);
								jnscd.a(false);
								JNSCD jnscd3 = jnscd;
								jnscd3.c.Width = jnscd3.c.Width + 5;
							}
							num4 += 5;
						}
						num4 += uitabPage2.c().Width;
						this.a.a(jnscd);
						jnscd.a = i;
					}
				}
				if (this.m())
				{
					num4 += this.a.Height;
				}
				if (num4 >= base.ClientRectangle.Right)
				{
					flag2 = true;
				}
				num4 = base.ClientRectangle.Left + num2;
				for (int j = this.f - 1; j >= 0; j--)
				{
					UITabPage uitabPage3 = this.a[j];
					if (uitabPage3.d)
					{
						uitabPage3.a(A_1);
					}
					JNSCD jnscd4 = new JNSCD(uitabPage3.Text, uitabPage3, this.a);
					if (!uitabPage3.TabVisible)
					{
						jnscd4.a(false);
						jnscd4.a = j;
						uitabPage3.Visible = false;
						this.a.a(jnscd4);
					}
					else
					{
						jnscd4.b(base.Enabled && uitabPage3.Enabled);
						if (uitabPage3 == this.b)
						{
							jnscd4.d(true);
							jnscd4.a(true);
						}
						else
						{
							uitabPage3.Visible = false;
						}
						jnscd4.a = this.d(uitabPage3);
						num4 -= uitabPage3.c().Width;
						Rectangle rectangle = new Rectangle(num4, num3, uitabPage3.c().Width, this.e);
						jnscd4.c = rectangle;
						jnscd4.b = rectangle;
						jnscd4.a(false);
						if (this.m())
						{
							if (this.a != TextOrientation.Vertical)
							{
								JNSCD jnscd5 = jnscd4;
								jnscd5.c.Width = jnscd5.c.Width + jnscd4.c.Height;
							}
							else
							{
								jnscd4.b(false);
								jnscd4.a(false);
								JNSCD jnscd6 = jnscd4;
								jnscd6.c.Width = jnscd6.c.Width + 5;
							}
						}
						this.a.a(jnscd4);
						jnscd4.a = j;
					}
				}
				if (num4 < base.ClientRectangle.Left + this.FirstTabOffset)
				{
					flag2 = true;
				}
			}
			else
			{
				if (this.a == TabStripAlignment.Right)
				{
					num4 = base.ClientRectangle.Right - this.e - num2;
				}
				this.a = new Rectangle(num4, num3, this.e, base.ClientRectangle.Height - num3);
				for (int k = this.f; k < this.a.Count; k++)
				{
					UITabPage uitabPage4 = this.a[k];
					if (uitabPage4.d)
					{
						uitabPage4.a(A_1);
					}
					JNSCD jnscd7 = new JNSCD(uitabPage4.Text, uitabPage4, this.a);
					if (!uitabPage4.TabVisible)
					{
						jnscd7.a(false);
						jnscd7.a = k;
						this.a.a(jnscd7);
						uitabPage4.Visible = false;
					}
					else
					{
						jnscd7.b(base.Enabled && uitabPage4.Enabled);
						if (uitabPage4 == this.b)
						{
							jnscd7.d(true);
							jnscd7.a(true);
						}
						else
						{
							uitabPage4.Visible = false;
						}
						if (!flag3)
						{
							flag3 = true;
							jnscd7.a(true);
						}
						jnscd7.a = this.d(uitabPage4);
						Rectangle rectangle2 = new Rectangle(num4, num3, this.e, uitabPage4.c().Height);
						jnscd7.c = rectangle2;
						jnscd7.b = rectangle2;
						if (this.m() && this.VisualStyle != TabVisualStyle.Office2007)
						{
							if (this.a != TextOrientation.Horizontal)
							{
								JNSCD jnscd8 = jnscd7;
								jnscd8.c.Height = jnscd8.c.Height + jnscd7.c.Width;
							}
							else
							{
								jnscd7.b(false);
								jnscd7.a(false);
								JNSCD jnscd9 = jnscd7;
								jnscd9.c.Height = jnscd9.c.Height + 5;
							}
							num3 += 5;
						}
						num3 += uitabPage4.c().Height;
						this.a.a(jnscd7);
						jnscd7.a = k;
					}
				}
				if (this.m())
				{
					num3 += this.a.Width;
				}
				if (num3 >= base.ClientRectangle.Bottom)
				{
					flag2 = true;
				}
				num3 = base.ClientRectangle.Top + num;
				for (int l = this.f - 1; l >= 0; l--)
				{
					UITabPage uitabPage5 = this.a[l];
					if (uitabPage5.d)
					{
						uitabPage5.a(A_1);
					}
					JNSCD jnscd10 = new JNSCD(uitabPage5.Text, uitabPage5, this.a);
					if (!uitabPage5.TabVisible)
					{
						jnscd10.a(false);
						jnscd10.a = l;
						this.a.a(jnscd10);
						uitabPage5.Visible = false;
					}
					else
					{
						jnscd10.b(base.Enabled && uitabPage5.Enabled);
						if (uitabPage5 == this.b)
						{
							jnscd10.d(true);
							jnscd10.a(true);
						}
						else
						{
							uitabPage5.Visible = false;
						}
						jnscd10.a = this.d(uitabPage5);
						num3 -= uitabPage5.c().Height;
						Rectangle rectangle3 = new Rectangle(num4, num3, this.e, uitabPage5.c().Height);
						jnscd10.c = rectangle3;
						jnscd10.a(false);
						if (this.m() && this.VisualStyle != TabVisualStyle.Office2007)
						{
							if (this.a != TextOrientation.Horizontal)
							{
								JNSCD jnscd11 = jnscd10;
								jnscd11.c.Height = jnscd11.c.Height + jnscd10.c.Width;
							}
							else
							{
								jnscd10.b(false);
								jnscd10.a(false);
								JNSCD jnscd12 = jnscd10;
								jnscd12.c.Height = jnscd12.c.Height + 5;
							}
						}
						jnscd10.b = rectangle3;
						this.a.a(jnscd10);
						jnscd10.a = l;
					}
				}
				if (num3 < base.ClientRectangle.Top + this.FirstTabOffset)
				{
					flag2 = true;
				}
			}
			this.l();
			this.r();
			this.t();
			if (flag2)
			{
				this.u();
				if (!this.m())
				{
					goto IL_B3B;
				}
				if (this.m)
				{
					int left = this.a.c.Left;
					using (IEnumerator enumerator2 = this.a.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							JNSCD jnscd13 = (JNSCD)obj2;
							if (jnscd13.c.Right > left)
							{
								jnscd13.a(false);
							}
						}
						goto IL_B3B;
					}
				}
				int top = this.a.c.Top;
				using (IEnumerator enumerator3 = this.a.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						object obj3 = enumerator3.Current;
						JNSCD jnscd14 = (JNSCD)obj3;
						if (jnscd14.c.Bottom > top)
						{
							jnscd14.a(false);
						}
					}
					goto IL_B3B;
				}
			}
			if (this.b != null)
			{
				this.b = null;
			}
			if (this.a != null)
			{
				this.a = null;
			}
			this.e(false);
			this.d(false);
			this.a(false);
			this.b(false);
			IL_B3B:
			if (flag)
			{
				this.EnsureVisible(this.b);
			}
			this.e = false;
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x0007F8FC File Offset: 0x0007DAFC
		private void t()
		{
			if (this.i && this.b != null)
			{
				this.c = new JNSCD(this);
				bool flag = this.VisualStyle == TabVisualStyle.Flat && !this.M();
				int num = 0;
				if (flag)
				{
					num = 2;
				}
				int num2 = 16;
				if (this.m())
				{
					num2 = 16;
				}
				Rectangle empty = Rectangle.Empty;
				switch (this.a)
				{
				case TabStripAlignment.Top:
				case TabStripAlignment.Bottom:
				{
					int x = base.ClientRectangle.Right - num2;
					this.c.c = new Rectangle(x, this.a.Top + num, num2, num2);
					break;
				}
				case TabStripAlignment.Left:
				case TabStripAlignment.Right:
				{
					int y = base.ClientRectangle.Bottom - num2;
					this.c.c = new Rectangle(this.a.X + num, y, num2, num2);
					break;
				}
				}
				this.c.b(this.b.AllowClose);
				return;
			}
			this.c = null;
			this.f(false);
			this.c(false);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x0007FA10 File Offset: 0x0007DC10
		private void u()
		{
			if (this.a == null)
			{
				this.a = new JNSCD(this);
			}
			if (this.b == null)
			{
				this.b = new JNSCD(this);
			}
			bool flag = this.VisualStyle == TabVisualStyle.Flat && !this.M();
			int num = 0;
			if (flag)
			{
				num = 2;
			}
			int num2 = 16;
			if (this.m())
			{
				num2 = 16;
			}
			Rectangle empty = Rectangle.Empty;
			switch (this.a)
			{
			case TabStripAlignment.Top:
			case TabStripAlignment.Bottom:
			{
				int num3;
				if (this.c != null)
				{
					num3 = this.c.c.Left - num2;
				}
				else
				{
					num3 = base.ClientRectangle.Right - num2;
				}
				this.a.c = new Rectangle(num3 - num2, this.a.Top + num, num2, num2);
				this.b.c = new Rectangle(num3, this.a.Top + num, num2, num2);
				break;
			}
			case TabStripAlignment.Left:
			case TabStripAlignment.Right:
			{
				int num4;
				if (this.c != null)
				{
					num4 = this.c.c.Top - num2;
				}
				else
				{
					num4 = base.ClientRectangle.Bottom - num2;
				}
				this.a.c = new Rectangle(this.a.X + num, num4 - num2, num2, num2);
				this.b.c = new Rectangle(this.a.X + num, num4, num2, num2);
				break;
			}
			}
			if (this.f == 0)
			{
				this.a.b(false);
			}
			else
			{
				this.a.b(true);
			}
			if (this.f == this.a.Count - 1)
			{
				this.b.b(false);
				return;
			}
			int i = this.a.Count - 1;
			while (i >= 0)
			{
				JNSCD jnscd = (JNSCD)this.a.a(i);
				if (jnscd.a())
				{
					if (this.m)
					{
						if (jnscd.c.Right <= this.a.c.Left)
						{
							this.b.b(false);
							return;
						}
						this.b.b(true);
						return;
					}
					else
					{
						if (jnscd.c.Bottom <= this.a.c.Top)
						{
							this.b.b(false);
							return;
						}
						this.b.b(true);
						return;
					}
				}
				else
				{
					i--;
				}
			}
			this.b.b(true);
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x0007FC88 File Offset: 0x0007DE88
		internal Image d(UITabPage A_1)
		{
			if (A_1.Image != null)
			{
				return A_1.Image;
			}
			if (this.ImageList != null)
			{
				try
				{
					if (A_1.ImageKey.Length > 0 && this.ImageList.Images.ContainsKey(A_1.ImageKey))
					{
						return this.ImageList.Images[A_1.ImageKey];
					}
					if (A_1.ImageIndex >= 0 && A_1.ImageIndex < this.ImageList.Images.Count)
					{
						return this.ImageList.Images[A_1.ImageIndex];
					}
				}
				catch
				{
					return null;
				}
			}
			return null;
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x0007FD44 File Offset: 0x0007DF44
		internal JNSCD a(int A_1, int A_2)
		{
			if (this.a.Count > 0)
			{
				if (this.m())
				{
					JNSCD jnscd = this.a.a(this.b);
					if (jnscd != null && jnscd.a(A_1, A_2, this.VisualStyle != TabVisualStyle.Office2007))
					{
						return jnscd;
					}
					using (IEnumerator enumerator = this.a.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							JNSCD jnscd2 = (JNSCD)obj;
							if (jnscd2 != jnscd && jnscd2.a(A_1, A_2, jnscd2.a == this.f && !this.f && this.VisualStyle != TabVisualStyle.Office2007))
							{
								return jnscd2;
							}
						}
						goto IL_10B;
					}
				}
				foreach (object obj2 in this.a)
				{
					JNSCD jnscd3 = (JNSCD)obj2;
					if (jnscd3.c.Contains(A_1, A_2))
					{
						return jnscd3;
					}
				}
			}
			IL_10B:
			return null;
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x0007FE7C File Offset: 0x0007E07C
		public UITabPage GetTabAt(int x, int y)
		{
			JNSCD jnscd = this.a(x, y);
			if (jnscd != null)
			{
				return jnscd.a();
			}
			return null;
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x0007FE9D File Offset: 0x0007E09D
		public UITabPage GetTabAt(Point pt)
		{
			return this.GetTabAt(pt.X, pt.Y);
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x0007FEB4 File Offset: 0x0007E0B4
		public UITabPage GetTabAt()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.GetTabAt(point.X, point.Y);
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x0007FEE4 File Offset: 0x0007E0E4
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.a != null)
			{
				this.a.d = false;
			}
			if (this.b != null)
			{
				this.b.d = false;
			}
			if (this.c != null && this.c.d)
			{
				this.c.d = false;
				if (this.c.c.Contains(e.X, e.Y))
				{
					TabCancelEventArgs tabCancelEventArgs = new TabCancelEventArgs(null, this.b);
					this.OnClosingTab(tabCancelEventArgs);
					if (!tabCancelEventArgs.Cancel)
					{
						TabEventArgs tabEventArgs = new TabEventArgs(null, this.b);
						this.SelectedTab.TabVisible = false;
						this.OnTabClosed(tabEventArgs);
					}
				}
			}
			this.c(false);
			this.a(false);
			this.b(false);
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x0007FFB0 File Offset: 0x0007E1B0
		private void v()
		{
			int a_ = this.a.a + 1;
			UITabPage uitabPage = this.a(a_, false);
			if (uitabPage != null)
			{
				this.InputFocusTab = uitabPage;
				if (!this.MultiLine)
				{
					this.SelectedTab = this.InputFocusTab;
				}
			}
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x0007FFF4 File Offset: 0x0007E1F4
		private void w()
		{
			int a_ = this.b.a + 1;
			UITabPage uitabPage = this.a(a_, false);
			if (uitabPage != null)
			{
				this.InputFocusTab = uitabPage;
				if (!this.MultiLine)
				{
					this.SelectedTab = this.InputFocusTab;
					return;
				}
			}
			else
			{
				for (int i = 0; i < this.b.Index; i++)
				{
					uitabPage = this.TabPages[i];
					if (uitabPage.TabVisible && uitabPage.Enabled)
					{
						this.InputFocusTab = uitabPage;
						this.SelectedTab = this.InputFocusTab;
						return;
					}
				}
			}
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x00080080 File Offset: 0x0007E280
		private void x()
		{
			int a_ = this.b.a - 1;
			UITabPage uitabPage = this.a(a_);
			if (uitabPage != null)
			{
				this.InputFocusTab = uitabPage;
				if (!this.MultiLine)
				{
					this.SelectedTab = this.InputFocusTab;
					return;
				}
			}
			else
			{
				for (int i = this.a.Count - 1; i >= 0; i--)
				{
					uitabPage = this.TabPages[i];
					if (uitabPage.TabVisible && uitabPage.Enabled)
					{
						this.InputFocusTab = uitabPage;
						this.SelectedTab = this.InputFocusTab;
						return;
					}
				}
			}
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x0008010C File Offset: 0x0007E30C
		private void y()
		{
			int a_ = this.a.a - 1;
			UITabPage uitabPage = this.a(a_);
			if (uitabPage != null)
			{
				this.InputFocusTab = uitabPage;
				if (!this.MultiLine)
				{
					this.SelectedTab = this.InputFocusTab;
				}
			}
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x00080150 File Offset: 0x0007E350
		private void z()
		{
			if (this.MultiLine)
			{
				JNSCD jnscd = this.a.a(this.a);
				if (jnscd != null && jnscd.a < this.a.Count - 1)
				{
					Rectangle rectangle = jnscd.c;
					ArrayList arrayList = (ArrayList)this.a[jnscd.a + 1];
					if (this.m)
					{
						using (IEnumerator enumerator = arrayList.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								JNSCD jnscd2 = (JNSCD)obj;
								if (jnscd2.c.Right >= rectangle.X)
								{
									this.InputFocusTab = jnscd2.a();
									break;
								}
							}
							return;
						}
					}
					foreach (object obj2 in arrayList)
					{
						JNSCD jnscd3 = (JNSCD)obj2;
						if (jnscd3.c.Bottom >= rectangle.Y)
						{
							this.InputFocusTab = jnscd3.a();
							break;
						}
					}
				}
			}
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x00080294 File Offset: 0x0007E494
		private void A()
		{
			if (this.MultiLine)
			{
				JNSCD jnscd = this.a.a(this.a);
				if (jnscd != null && jnscd.a > 0)
				{
					Rectangle rectangle = jnscd.c;
					ArrayList arrayList = (ArrayList)this.a[jnscd.a - 1];
					if (this.m)
					{
						using (IEnumerator enumerator = arrayList.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								JNSCD jnscd2 = (JNSCD)obj;
								if (jnscd2.c.Right >= rectangle.X)
								{
									this.InputFocusTab = jnscd2.a();
									break;
								}
							}
							return;
						}
					}
					foreach (object obj2 in arrayList)
					{
						JNSCD jnscd3 = (JNSCD)obj2;
						if (jnscd3.c.Bottom >= rectangle.Y)
						{
							this.InputFocusTab = jnscd3.a();
							break;
						}
					}
				}
			}
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x000803CC File Offset: 0x0007E5CC
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessMnemonic(char charCode)
		{
			if (base.Enabled && base.Visible)
			{
				foreach (object obj in this.a)
				{
					UITabPage uitabPage = (UITabPage)obj;
					if (uitabPage.Enabled && uitabPage.TabVisible && Control.IsMnemonic(charCode, uitabPage.Text))
					{
						if (!uitabPage.Selected)
						{
							this.SelectedTab = uitabPage;
						}
						if (this.FocusOnClick)
						{
							uitabPage.Focus();
						}
						else
						{
							uitabPage.SelectNextControl(uitabPage, true, true, true, true);
						}
						return true;
					}
				}
			}
			return base.ProcessMnemonic(charCode);
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x0008048C File Offset: 0x0007E68C
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (this.b != null && this.ShowTabs)
			{
				if (keyData == (Keys.LButton | Keys.Back | Keys.Shift | Keys.Control))
				{
					this.x();
					return true;
				}
				if (keyData == (Keys.LButton | Keys.Back | Keys.Control))
				{
					this.w();
					return true;
				}
			}
			if (this.a != null)
			{
				if (keyData != Keys.Return)
				{
					switch (keyData)
					{
					case Keys.Left:
						switch (this.TabStripAlignment)
						{
						case TabStripAlignment.Top:
						case TabStripAlignment.Bottom:
							this.y();
							break;
						case TabStripAlignment.Left:
							this.A();
							break;
						case TabStripAlignment.Right:
							this.z();
							break;
						}
						return true;
					case Keys.Up:
						switch (this.TabStripAlignment)
						{
						case TabStripAlignment.Top:
							this.A();
							break;
						case TabStripAlignment.Left:
						case TabStripAlignment.Right:
							this.y();
							break;
						case TabStripAlignment.Bottom:
							this.z();
							break;
						}
						return true;
					case Keys.Right:
						switch (this.TabStripAlignment)
						{
						case TabStripAlignment.Top:
						case TabStripAlignment.Bottom:
							this.v();
							break;
						case TabStripAlignment.Left:
							this.z();
							break;
						case TabStripAlignment.Right:
							this.A();
							break;
						}
						return true;
					case Keys.Down:
						switch (this.TabStripAlignment)
						{
						case TabStripAlignment.Top:
							this.z();
							break;
						case TabStripAlignment.Left:
						case TabStripAlignment.Right:
							this.v();
							break;
						case TabStripAlignment.Bottom:
							this.A();
							break;
						}
						return true;
					}
				}
				else if (this.a.Enabled && this.SelectedTab != this.a)
				{
					this.SelectedTab = this.a;
					return true;
				}
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x0008060D File Offset: 0x0007E80D
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			JNSBD.a(this, false);
			this.InputFocusTab = null;
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x00080624 File Offset: 0x0007E824
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			this.InputFocusTab = this.SelectedTab;
			base.Invalidate();
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x0008063F File Offset: 0x0007E83F
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new JNSCP(this);
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x00080648 File Offset: 0x0007E848
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (this.a.Contains(e.X, e.Y))
			{
				if (this.a(new Point(e.X, e.Y), true, e.Button == MouseButtons.Left, true))
				{
					return;
				}
				JNSCD jnscd = this.a(e.X, e.Y);
				if (jnscd != null && jnscd.a().Enabled && jnscd.a())
				{
					if (this.t)
					{
						JNSBD.a(this);
						if (!this.Focused && !base.DesignMode)
						{
							return;
						}
						this.InputFocusTab = jnscd.a();
					}
					this.SelectedTab = jnscd.a();
				}
			}
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x00080704 File Offset: 0x0007E904
		internal bool B()
		{
			return this.n;
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x0008070C File Offset: 0x0007E90C
		internal void a(bool A_1)
		{
			if (this.n != A_1)
			{
				this.n = A_1;
				if (this.a != null)
				{
					this.a.d(A_1);
				}
				if (A_1)
				{
					this.I();
					if (this.a == null)
					{
						this.a = new Timer();
						this.a.Tick += this.b;
					}
					this.a.Interval = SystemInformation.DoubleClickTime;
					this.a.Start();
				}
				else if (this.a != null)
				{
					try
					{
						Timer timer = this.a;
						this.a = null;
						timer.Stop();
						timer.Tick -= this.b;
						if (timer != null)
						{
							timer.Dispose();
						}
					}
					catch
					{
					}
				}
				if (this.a != null)
				{
					try
					{
						base.AccessibilityNotifyClients(AccessibleEvents.Focus, this.a.Count);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x00080810 File Offset: 0x0007EA10
		internal bool C()
		{
			return this.o;
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x00080818 File Offset: 0x0007EA18
		internal void b(bool A_1)
		{
			if (this.o != A_1)
			{
				this.o = A_1;
				if (this.b != null)
				{
					this.b.d(A_1);
				}
				if (A_1)
				{
					this.J();
					if (this.a == null)
					{
						this.a = new Timer();
						this.a.Tick += this.b;
					}
					this.a.Interval = SystemInformation.DoubleClickTime;
					this.a.Start();
				}
				else if (this.a != null)
				{
					try
					{
						Timer timer = this.a;
						this.a = null;
						timer.Stop();
						timer.Tick -= this.b;
						if (timer != null)
						{
							timer.Dispose();
						}
					}
					catch
					{
					}
				}
				if (this.b != null)
				{
					try
					{
						base.AccessibilityNotifyClients(AccessibleEvents.Focus, this.a.Count + 1);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0008091C File Offset: 0x0007EB1C
		internal bool D()
		{
			return this.p;
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x00080924 File Offset: 0x0007EB24
		internal void c(bool A_1)
		{
			if (this.p != A_1)
			{
				this.p = A_1;
				if (this.c != null)
				{
					this.c.d(A_1);
				}
			}
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x0008094A File Offset: 0x0007EB4A
		internal bool E()
		{
			return this.q;
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x00080952 File Offset: 0x0007EB52
		internal void d(bool A_1)
		{
			if (this.q != A_1)
			{
				this.q = A_1;
				if (this.b != null)
				{
					this.b.c(A_1);
				}
			}
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x00080978 File Offset: 0x0007EB78
		internal bool F()
		{
			return this.r;
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x00080980 File Offset: 0x0007EB80
		internal void e(bool A_1)
		{
			if (this.r != A_1)
			{
				this.r = A_1;
				if (this.a != null)
				{
					this.a.c(A_1);
				}
			}
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x000809A6 File Offset: 0x0007EBA6
		internal bool G()
		{
			return this.s;
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x000809AE File Offset: 0x0007EBAE
		internal void f(bool A_1)
		{
			if (this.s != A_1)
			{
				this.s = A_1;
				if (this.c != null)
				{
					this.c.c(A_1);
				}
			}
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x000809D4 File Offset: 0x0007EBD4
		internal void H()
		{
			if (this.c != null && this.b != null)
			{
				this.c.b(this.b.AllowClose);
			}
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x000809FC File Offset: 0x0007EBFC
		internal void I()
		{
			if (this.a != null && this.a.b() && this.f > 0)
			{
				this.f--;
				this.h();
			}
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x00080A30 File Offset: 0x0007EC30
		internal void J()
		{
			if (this.b != null && this.b.b() && this.f < this.a.Count - 1)
			{
				this.f++;
				this.h();
			}
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x00080A70 File Offset: 0x0007EC70
		private bool a(Point A_1, bool A_2, bool A_3, bool A_4)
		{
			if (this.a != null)
			{
				if (this.a.c.Contains(A_1))
				{
					this.d(false);
					this.f(false);
					if (this.a.b())
					{
						this.e(A_2);
						if (A_3 && (this.a.d || A_4))
						{
							this.a.d = true;
							this.a(A_3);
						}
					}
					return true;
				}
				this.e(false);
				this.a(false);
			}
			if (this.b != null)
			{
				if (this.b.c.Contains(A_1))
				{
					this.f(false);
					if (this.b.b())
					{
						this.d(A_2);
						if (A_3 && (this.b.d || A_4))
						{
							this.b.d = true;
							this.b(A_3);
						}
					}
					return true;
				}
				this.d(false);
				this.b(false);
			}
			if (this.c != null)
			{
				if (this.c.c.Contains(A_1))
				{
					if (this.c.b())
					{
						this.f(A_2);
						if (A_3 && (this.c.d || A_4))
						{
							this.c.d = true;
							this.c(A_3);
						}
					}
					return true;
				}
				this.f(false);
				this.c(false);
			}
			return false;
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x00080BC5 File Offset: 0x0007EDC5
		// (set) Token: 0x0600146C RID: 5228 RVA: 0x00080BCD File Offset: 0x0007EDCD
		[Localizable(true)]
		[Description("Indicates whether the control can receive keyboard focus")]
		[DefaultValue(true)]
		public bool FocusOnClick
		{
			get
			{
				return this.t;
			}
			set
			{
				this.t = value;
			}
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x00080BD8 File Offset: 0x0007EDD8
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.a.Contains(e.X, e.Y))
			{
				Point a_ = new Point(e.X, e.Y);
				if (e.Button == MouseButtons.Left && this.a(a_, true, true, false))
				{
					return;
				}
				if (this.a(a_, true, false, false))
				{
					this.b(null);
					return;
				}
				JNSCD a_2 = this.a(e.X, e.Y);
				this.b(a_2);
			}
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x00080C60 File Offset: 0x0007EE60
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.e(false);
			this.d(false);
			this.a(false);
			this.b(false);
			this.b(null);
			this.f(false);
			this.c(false);
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x00080C9A File Offset: 0x0007EE9A
		internal void K()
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

		// Token: 0x06001470 RID: 5232 RVA: 0x00080CD0 File Offset: 0x0007EED0
		private void a(JNSCD A_1)
		{
			if (A_1 == null || A_1.a() == null || (A_1.a().ToolTipText != null && A_1.a().ToolTipText.Length == 0))
			{
				this.K();
				return;
			}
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
			if (form == null || !form.ContainsFocus)
			{
				this.K();
				return;
			}
			if (this.ShowToolTips)
			{
				string toolTipText = A_1.a().ToolTipText;
				if (JNSG.c())
				{
					if (this.a == null)
					{
						this.a = new JNSCC(this.Font, this.o(), this.UseCompatibleTextRendering);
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

		// Token: 0x06001471 RID: 5233 RVA: 0x00080DD8 File Offset: 0x0007EFD8
		internal JNSCD L()
		{
			return this.d;
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x00080DE0 File Offset: 0x0007EFE0
		internal void b(JNSCD A_1)
		{
			if (this.d != A_1)
			{
				if (this.d != null)
				{
					this.d.c(false);
				}
				this.d = A_1;
				this.a(this.d);
				if (this.d != null && this.d.a().Enabled)
				{
					this.d.c(true);
				}
				if (this.f && this.m())
				{
					base.Invalidate();
				}
			}
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x00080E59 File Offset: 0x0007F059
		internal bool M()
		{
			return this.u;
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x00080E61 File Offset: 0x0007F061
		internal void g(bool A_1)
		{
			if (this.u != A_1)
			{
				this.u = A_1;
				this.h();
			}
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x00080E7C File Offset: 0x0007F07C
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.VisualStyle == TabVisualStyle.Office2007 || (this.UseThemes && JNSG.a(this.m())))
			{
				this.g(true);
				if (this.a == null)
				{
					this.a = new JNSAX(global::a.a("ᒽᓊᓋ"), this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
				}
			}
			else
			{
				this.g(false);
			}
			if (this.e)
			{
				this.b(e.Graphics);
			}
			UIStateStyles uistateStyles = this.h(false);
			if (this.a == null || this.m())
			{
				this.a(e.Graphics, e.ClipRectangle);
			}
			if (!this.s())
			{
				if (!this.u)
				{
					UIFormatStyle panelFormatStyle = this.PanelFormatStyle;
					JNSBD.a(e.Graphics, panelFormatStyle, e.ClipRectangle, base.ClientRectangle);
					panelFormatStyle.b();
				}
				this.a(e.Graphics, base.ClientRectangle, uistateStyles);
				uistateStyles.a();
				if (this.a != null)
				{
					this.a.a();
					this.a = null;
				}
				return;
			}
			this.a(e.Graphics, this.b, uistateStyles);
			if (!this.a.IsEmpty)
			{
				Rectangle rectangle = this.a;
				rectangle.Inflate(2, 2);
				if (e.Graphics.ClipBounds.IntersectsWith(rectangle))
				{
					this.b(e.Graphics, uistateStyles);
					this.c(e.Graphics);
				}
			}
			uistateStyles.a();
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			base.OnPaint(e);
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x00081018 File Offset: 0x0007F218
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible && this.v)
			{
				foreach (object obj in this.a)
				{
					UITabPage uitabPage = (UITabPage)obj;
					if (!uitabPage.Selected)
					{
						uitabPage.Visible = true;
						uitabPage.Visible = false;
					}
				}
				this.v = false;
			}
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x000810A0 File Offset: 0x0007F2A0
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (base.Created && base.ClientRectangle.Width > 0 && base.ClientRectangle.Height > 0)
			{
				try
				{
					Graphics graphics = base.CreateGraphics();
					this.b(null);
					graphics.Dispose();
				}
				catch
				{
				}
			}
			this.h();
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x00081110 File Offset: 0x0007F310
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.g();
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x0008111F File Offset: 0x0007F31F
		private bool c(JNSCD A_1)
		{
			return this.a != TabDisplay.Image && (this.a != TabDisplay.ImageAndTextOnSelected || A_1.d());
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x0008113D File Offset: 0x0007F33D
		private int d(JNSCD A_1)
		{
			if (A_1.d())
			{
				return 3;
			}
			if (!A_1.b())
			{
				return 4;
			}
			if (A_1.c())
			{
				return 2;
			}
			return 1;
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x00081160 File Offset: 0x0007F360
		private JNSBW N()
		{
			JNSBW jnsbw = new JNSBW(!this.UseCompatibleTextRendering);
			jnsbw.b(StringAlignment.Center);
			jnsbw.a(StringAlignment.Center);
			jnsbw.a(false);
			jnsbw.a(StringTrimming.EllipsisCharacter);
			jnsbw.b(true);
			if (!this.l)
			{
				jnsbw.d(true);
			}
			jnsbw.c(true);
			return jnsbw;
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x000811B8 File Offset: 0x0007F3B8
		private void a(Graphics A_1, UIStateStyles A_2)
		{
			if (this.a == null)
			{
				this.a = new JNSAX(global::a.a("ᒽᓊᓋ"), this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			Rectangle empty = Rectangle.Empty;
			JNSCD jnscd = null;
			JNSBW a_ = this.N();
			foreach (object obj in this.a)
			{
				JNSCD jnscd2 = (JNSCD)obj;
				empty = jnscd2.c;
				if (jnscd2.a() && !Rectangle.Intersect(this.a, empty).IsEmpty)
				{
					int a_2 = this.d(jnscd2);
					if (jnscd2.d())
					{
						jnscd = jnscd2;
					}
					else
					{
						this.c(jnscd2);
						this.a.a(A_1, empty, this.a, 1, a_2, false);
						UIStateStyles uistateStyles = A_2.a(jnscd2.a().StateStyles);
						UIFormatStyle uiformatStyle = this.a(uistateStyles, jnscd2.b(), jnscd2.c(), jnscd2.d());
						this.a(A_1, jnscd2, uiformatStyle.a(this.Font), a_, uiformatStyle.a(), false, false, SystemColors.Menu);
						A_2.a();
						uiformatStyle.b();
					}
				}
			}
			if (jnscd != null)
			{
				bool a_3 = false;
				int a_4 = this.d(jnscd);
				empty = jnscd.c;
				int num = 1;
				if (this.m)
				{
					if (empty.X == base.ClientRectangle.X)
					{
						num = 2;
					}
					if (empty.Right == base.ClientRectangle.Right)
					{
						if (num == 2)
						{
							empty.Width -= 2;
							a_3 = true;
						}
						else
						{
							num = 3;
						}
					}
				}
				else
				{
					if (empty.Y == base.ClientRectangle.Y)
					{
						num = 2;
					}
					if (empty.Bottom == base.ClientRectangle.Bottom)
					{
						if (num == 2)
						{
							empty.Height -= 2;
							a_3 = true;
						}
						else
						{
							num = 3;
						}
					}
				}
				this.c(jnscd);
				this.a.a(A_1, empty, this.a, num, a_4, a_3);
				UIStateStyles uistateStyles = A_2.a(jnscd.a().StateStyles);
				UIFormatStyle uiformatStyle = this.a(uistateStyles, jnscd.b(), jnscd.c(), true);
				this.a(A_1, jnscd, uiformatStyle.a(this.Font), a_, uiformatStyle.a(), false, true, SystemColors.Menu);
				uiformatStyle.b();
				uistateStyles.a();
			}
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x00081468 File Offset: 0x0007F668
		private void a(Graphics A_1, JNSCD A_2, Font A_3, JNSBW A_4, Brush A_5, bool A_6, bool A_7, Color A_8)
		{
			bool flag = this.VisualStyle == TabVisualStyle.Office2003 || this.VisualStyle == TabVisualStyle.VS2005;
			if (!A_2.a.IsEmpty && this.a != TabDisplay.Text)
			{
				Size size = Size.Empty;
				Rectangle a_ = A_2.a;
				if (!this.a.IsEmpty)
				{
					size = this.a;
				}
				else if (A_2.a().Icon != null)
				{
					size = A_2.a().Icon.Size;
				}
				else if (A_2.a != null)
				{
					size = A_2.a.Size;
				}
				a_.X += (a_.Width - size.Width) / 2;
				a_.Y += (a_.Height - size.Height) / 2;
				if (this.a == TabStripAlignment.Bottom)
				{
					a_.Y--;
				}
				if (this.a == TabStripAlignment.Left)
				{
					a_.X--;
				}
				a_.Size = size;
				int a_2 = -1;
				if (A_2.a().Image == null && this.ImageList != null)
				{
					if (A_2.a().ImageKey.Length > 0 && this.ImageList.Images.ContainsKey(A_2.a().ImageKey))
					{
						a_2 = this.ImageList.Images.IndexOfKey(A_2.a().ImageKey);
					}
					else if (A_2.a().ImageIndex >= 0 && A_2.a().ImageIndex < this.ImageList.Images.Count)
					{
						a_2 = A_2.a().ImageIndex;
					}
				}
				JNSBD.a(A_1, A_2.a().Icon, A_2.a, a_2, this.ImageList, a_, A_2.b(), A_2.c(), A_7, A_8, Janus.Windows.UI.VisualStyle.Standard, this.UseThemes, null);
			}
			if (this.c(A_2) && A_5 != null && !A_2.b.IsEmpty)
			{
				Rectangle a_3 = A_2.b;
				A_4.a(A_1, A_2.a, a_3, A_3, A_5);
			}
			if (this.k && this.Focused && A_2.a() == this.InputFocusTab)
			{
				Rectangle a_4 = A_2.c;
				if (flag)
				{
					if (this.m)
					{
						if (!this.f || A_2.a())
						{
							if (this.a != TextOrientation.Vertical)
							{
								a_4.Width -= a_4.Height;
								a_4.X += a_4.Height;
							}
							else
							{
								a_4.Width -= 5;
								a_4.X += 5;
								a_4.Inflate(0, -1);
							}
						}
						a_4.Inflate(-2, -1);
						if (this.a == TabStripAlignment.Top)
						{
							a_4.Y++;
						}
						else
						{
							a_4.Y--;
						}
					}
					else
					{
						if (!this.f || A_2.a())
						{
							if (this.a != TextOrientation.Horizontal)
							{
								a_4.Height -= a_4.Width;
								a_4.Y += a_4.Width;
							}
							else
							{
								a_4.Height -= 5;
								a_4.Y += 5;
								a_4.Inflate(-1, 0);
							}
						}
						a_4.Inflate(-1, -2);
						if (this.a == TabStripAlignment.Left)
						{
							a_4.X++;
						}
						else
						{
							a_4.X--;
						}
					}
				}
				else if (this.VisualStyle == TabVisualStyle.Office2007)
				{
					if (this.m)
					{
						a_4.Inflate(-3, -1);
						if (this.a == TabStripAlignment.Top)
						{
							a_4.Y++;
						}
						else
						{
							a_4.Y--;
						}
					}
					else
					{
						a_4.Inflate(-1, -3);
						if (this.a == TabStripAlignment.Left)
						{
							a_4.X++;
						}
						else
						{
							a_4.X--;
						}
					}
				}
				else
				{
					a_4.Inflate(-3, -3);
				}
				Pen pen;
				if (A_5 != null)
				{
					pen = new Pen(A_5);
				}
				else
				{
					pen = new Pen(this.j());
				}
				pen.DashStyle = DashStyle.Dot;
				JNSBD.a(A_1, pen, a_4);
				pen.Dispose();
			}
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x000818D0 File Offset: 0x0007FAD0
		private void c(Graphics A_1)
		{
			if (this.c != null)
			{
				if (this.u && !this.m())
				{
					this.a.f(A_1, this.c.c, this.c.c(), this.c.d(), base.Enabled && this.c.b());
				}
				else
				{
					if (this.VisualStyle == TabVisualStyle.Flat)
					{
						UIFormatStyle uiformatStyle = new UIFormatStyle(this.TabStripFormatStyle);
						if (uiformatStyle.BackColor.IsEmpty)
						{
							uiformatStyle.BackColor = this.i();
						}
						Rectangle empty = Rectangle.Empty;
						if (this.m)
						{
							empty = new Rectangle(this.c.c.Left, this.a.Y, this.c.c.Width, this.a.Height);
						}
						else
						{
							empty = new Rectangle(this.a.X, this.c.c.Top, this.a.Width, this.c.c.Height);
						}
						Brush brush = uiformatStyle.a(empty);
						if (brush != null)
						{
							A_1.FillRectangle(brush, empty);
						}
						uiformatStyle.b();
					}
					this.a(A_1, this.c.c, true, -1, this.l, this.c.c(), this.c.d(), base.Enabled && this.c.b());
				}
			}
			if (this.a != null)
			{
				if (this.u && !this.m())
				{
					if (this.m)
					{
						this.a.g(A_1, this.a.c, this.a.c(), this.a.d(), base.Enabled && this.a.b());
						this.a.e(A_1, this.b.c, this.b.c(), this.b.d(), base.Enabled && this.b.b());
						return;
					}
					this.a.h(A_1, this.a.c, this.a.c(), this.a.d(), base.Enabled && this.a.b());
					this.a.d(A_1, this.b.c, this.b.c(), this.b.d(), base.Enabled && this.b.b());
					return;
				}
				else
				{
					if (this.VisualStyle == TabVisualStyle.Flat)
					{
						UIFormatStyle uiformatStyle2 = new UIFormatStyle(this.TabStripFormatStyle);
						if (uiformatStyle2.BackColor.IsEmpty)
						{
							uiformatStyle2.BackColor = this.i();
						}
						Rectangle empty2 = Rectangle.Empty;
						if (this.m)
						{
							empty2 = new Rectangle(this.a.c.Left, this.a.Y, this.a.c.Width * 2, this.a.Height);
						}
						else
						{
							empty2 = new Rectangle(this.a.X, this.a.c.Top, this.a.Width, this.a.c.Height * 2);
						}
						Brush brush2 = uiformatStyle2.a(empty2);
						if (brush2 != null)
						{
							A_1.FillRectangle(brush2, empty2);
						}
						uiformatStyle2.b();
					}
					this.a(A_1, this.a.c, false, -1, this.m, this.a.c(), this.a.d(), base.Enabled && this.a.b());
					this.a(A_1, this.b.c, false, 1, this.m, this.b.c(), this.b.d(), base.Enabled && this.b.b());
				}
			}
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x00081D04 File Offset: 0x0007FF04
		private void a(Graphics A_1, Rectangle A_2, bool A_3, int A_4, bool A_5, bool A_6, bool A_7, bool A_8)
		{
			UIStateStyles uistateStyles = this.h(true);
			if (this.VisualStyle == TabVisualStyle.Flat)
			{
				Rectangle a_ = A_2;
				if (A_8)
				{
					if (A_7)
					{
						a_.Height--;
						a_.Width--;
						JNSBD.a(A_1, JNSBD.a(ColorName.Control, this.a), a_, BorderStyle.SunkenLight3D);
					}
					else if (A_6)
					{
						a_.Height--;
						a_.Width--;
						JNSBD.a(A_1, JNSBD.a(ColorName.Control, this.a), a_, BorderStyle.RaisedLight3D);
					}
				}
				Pen pen = new Pen(JNSBD.a(Color.Black, JNSBD.a(ColorName.Control, this.o()), 0.46f));
				if (A_3)
				{
					Image image = JNSBD.a(JNSAC.s());
					if (image != null)
					{
						JNSBD.a(A_1, image, A_2, JNSBD.a(Color.Black, JNSBD.a(ColorName.Control, this.o()), 0.46f));
					}
				}
				else if (A_5)
				{
					JNSBD.b(A_1, A_2.Height, A_2, A_4, pen, A_8);
				}
				else
				{
					JNSBD.a(A_1, A_2.Width, A_2, A_4, pen, A_8);
				}
				pen.Dispose();
				return;
			}
			UIFormatStyle uiformatStyle = null;
			if (this.a != null)
			{
				if (A_6 || A_7)
				{
					this.a.a(A_1, A_2, A_6, A_7, A_8, false, true, this.m, this.VisualStyle == TabVisualStyle.Office2007);
				}
			}
			else
			{
				uiformatStyle = uistateStyles.FormatStyle;
				if (A_6 && A_8)
				{
					if (A_7)
					{
						uiformatStyle = uistateStyles.PressedFormatStyle;
					}
					else
					{
						uiformatStyle = uistateStyles.HotFormatStyle;
					}
				}
				if (uiformatStyle.BackColor.IsEmpty && !this.m())
				{
					uiformatStyle.BackColor = this.i();
					if (uiformatStyle.BackColor.Equals(Color.Transparent))
					{
						uiformatStyle.BackColor = SystemColors.Control;
					}
				}
				Brush brush = uiformatStyle.a(A_2);
				if (brush != null)
				{
					A_1.FillRectangle(brush, A_2);
				}
				uiformatStyle.b();
			}
			int a_2 = A_2.Height + 1;
			int a_3 = A_2.Width + 1;
			if (this.m())
			{
				if ((A_6 || (A_7 && A_8)) && this.a == null)
				{
					Pen pen2 = new Pen(uiformatStyle.a(A_6, A_7, this.o()));
					JNSBD.a(A_1, pen2, A_2);
					pen2.Dispose();
				}
			}
			else
			{
				Color a_4 = JNSBD.a(ColorName.Control, this.o());
				if (A_7 && A_8)
				{
					if (this.VisualStyle == TabVisualStyle.Normal)
					{
						A_2 = JNSBD.a(A_1, a_4, A_2, BorderStyle.Sunken);
					}
					else
					{
						A_2 = JNSBD.a(A_1, a_4, A_2, BorderStyle.SunkenLight3D);
					}
				}
				else if (this.VisualStyle == TabVisualStyle.Normal)
				{
					A_2 = JNSBD.a(A_1, a_4, A_2, BorderStyle.Raised);
				}
				else
				{
					A_2 = JNSBD.a(A_1, a_4, A_2, BorderStyle.RaisedLight3D);
				}
			}
			Color color;
			if (A_8)
			{
				color = JNSBD.a(ColorName.ControlText, this.o());
			}
			else
			{
				color = JNSBD.a(ColorName.GrayText, this.o());
			}
			if (A_3)
			{
				Image image2 = JNSBD.a(JNSAC.s());
				if (image2 != null)
				{
					JNSBD.a(A_1, image2, A_2, color);
					return;
				}
			}
			else
			{
				Pen pen3 = new Pen(color);
				if (A_5)
				{
					JNSBD.a(A_1, a_2, A_2, A_4, pen3);
				}
				else
				{
					JNSBD.b(A_1, a_3, A_2, A_4, pen3);
				}
				pen3.Dispose();
			}
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x0008203A File Offset: 0x0008023A
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.h();
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x0008204C File Offset: 0x0008024C
		public static string GetUIVersionString()
		{
			string localPath = new Uri(typeof(UITab).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x00082088 File Offset: 0x00080288
		internal UIStateStyles h(bool A_1)
		{
			UIStateStyles uistateStyles = new UIStateStyles();
			if (this.VisualStyle == TabVisualStyle.Office2003 || (this.m() && A_1))
			{
				Color color = JNSBD.a(ColorName.Highlight, this.o());
				Color a_ = JNSBD.a(ColorName.Control, this.o());
				Color a_2 = JNSBD.a(ColorName.Window, this.o());
				uistateStyles.DisabledFormatStyle.ForeColor = JNSBD.a(ColorName.GrayText, this.o());
				Color color2 = JNSBD.a(a_, color, 0.1f);
				Color color3 = JNSBD.a(color2, a_2, 0.33f);
				float num = (float)(color3.R + color3.G + color3.B) / 3f / 255f;
				if (num >= 0.85f)
				{
					float num2 = num - 0.45f;
					color2 = JNSBD.a(JNSBD.a(color2, Color.Black, 1f - num2), a_2, 0.33f);
				}
				else
				{
					color2 = color3;
				}
				uistateStyles.HotFormatStyle.BackColor = color2;
				if (A_1)
				{
					uistateStyles.SelectedFormatStyle.BackColor = JNSBD.a(JNSBD.a(a_, color, 0.8f), a_2, 0.53f);
					uistateStyles.PressedFormatStyle.BackColor = JNSBD.a(color, a_2, 0.5f);
					uistateStyles.SelectedFormatStyle.BackColor = JNSBD.a(color, a_2, 0.5f);
				}
			}
			else if (this.VisualStyle == TabVisualStyle.VS2005)
			{
				Color backColor = JNSBD.a(ColorName.Window, this.o());
				uistateStyles.SelectedFormatStyle.BackColor = backColor;
			}
			else if (this.VisualStyle == TabVisualStyle.Office2007)
			{
				uistateStyles.DisabledFormatStyle.ForeColor = this.n().p;
			}
			uistateStyles.FormatStyle.ForeColor = this.j();
			return uistateStyles.a(this.TabsStateStyles);
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0008223C File Offset: 0x0008043C
		internal UIFormatStyle a(UIStateStyles A_1, bool A_2, bool A_3, bool A_4)
		{
			if (!base.Enabled)
			{
				A_2 = false;
			}
			UIFormatStyle uiformatStyle = new UIFormatStyle(A_1.FormatStyle);
			if (!A_2)
			{
				uiformatStyle = uiformatStyle.a(A_1.DisabledFormatStyle);
			}
			else
			{
				if (A_4)
				{
					uiformatStyle = uiformatStyle.a(A_1.SelectedFormatStyle);
				}
				if (A_3)
				{
					uiformatStyle = uiformatStyle.a(A_1.HotFormatStyle);
				}
				if (A_4 && A_3)
				{
					uiformatStyle = uiformatStyle.a(A_1.PressedFormatStyle);
				}
			}
			if (uiformatStyle.ForeColor.IsEmpty)
			{
				uiformatStyle.ForeColor = this.j();
			}
			return uiformatStyle;
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x000822C4 File Offset: 0x000804C4
		private void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			Pen pen = new Pen(this.i());
			int num = 2;
			int num2 = 2;
			if (A_3)
			{
				num = 1;
				num2 = 1;
			}
			switch (this.a)
			{
			case TabStripAlignment.Top:
				A_1.DrawLine(pen, A_2.Left + num2, A_2.Bottom - num, A_2.Right - num2 - 1, A_2.Bottom - num);
				if (this.VisualStyle == TabVisualStyle.Normal)
				{
					A_1.DrawLine(pen, A_2.Left + num2, A_2.Bottom - num + 1, A_2.Right - num2 - 1, A_2.Bottom - num + 1);
				}
				break;
			case TabStripAlignment.Left:
				A_1.DrawLine(pen, A_2.Right - num, A_2.Top + num2, A_2.Right - num, A_2.Bottom - num2 - 1);
				if (this.VisualStyle == TabVisualStyle.Normal)
				{
					A_1.DrawLine(pen, A_2.Right - num + 1, A_2.Top + num2, A_2.Right - num + 1, A_2.Bottom - num2 - 1);
				}
				break;
			case TabStripAlignment.Right:
				if (!A_3)
				{
					num--;
				}
				A_1.DrawLine(pen, A_2.Left + num, A_2.Top + num2, A_2.Left + num, A_2.Bottom - num2 - 1);
				if (this.VisualStyle == TabVisualStyle.Normal)
				{
					A_1.DrawLine(pen, A_2.Left + num - 1, A_2.Top + num2, A_2.Left + num - 1, A_2.Bottom - num2 - 1);
				}
				break;
			case TabStripAlignment.Bottom:
				if (!A_3)
				{
					num--;
				}
				A_1.DrawLine(pen, A_2.Left + num2, A_2.Top + num, A_2.Right - num2 - 1, A_2.Top + num);
				if (this.VisualStyle == TabVisualStyle.Normal)
				{
					A_1.DrawLine(pen, A_2.Left + num2, A_2.Top + num - 1, A_2.Right - num2 - 1, A_2.Top + num - 1);
				}
				break;
			}
			pen.Dispose();
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x000824D4 File Offset: 0x000806D4
		private void a(Graphics A_1, Rectangle A_2)
		{
			if (this.BackColor != Color.Transparent)
			{
				UIFormatStyle uiformatStyle = new UIFormatStyle(this.TabStripFormatStyle);
				if (this.VisualStyle == TabVisualStyle.Office2003 || this.VisualStyle == TabVisualStyle.Office2007)
				{
					if (uiformatStyle.BackColor.IsEmpty)
					{
						if (this.a == null)
						{
							uiformatStyle.BackColor = JNSBD.a(ColorName.Control, this.o());
						}
						else
						{
							uiformatStyle.BackColor = this.a.N;
						}
					}
					if (uiformatStyle.BackColorGradient.IsEmpty)
					{
						uiformatStyle.BackColorGradient = JNSBD.a(ColorName.Window, this.a);
					}
				}
				else if (this.VisualStyle == TabVisualStyle.Office2007)
				{
					uiformatStyle.BackColor = this.a.N;
				}
				else if (this.a != null && this.VisualStyle == TabVisualStyle.VS2005)
				{
					uiformatStyle.BackColor = this.a.N;
				}
				else if (this.a == null && uiformatStyle.BackColor.IsEmpty)
				{
					uiformatStyle.BackColor = this.i();
				}
				Rectangle clientRectangle = base.ClientRectangle;
				switch (this.TabStripAlignment)
				{
				case TabStripAlignment.Top:
					if (uiformatStyle.BackgroundGradientMode == BackgroundGradientMode.Empty && this.VisualStyle == TabVisualStyle.Office2003)
					{
						uiformatStyle.BackgroundGradientMode = BackgroundGradientMode.Vertical;
					}
					clientRectangle.Height = this.a.Bottom;
					break;
				case TabStripAlignment.Left:
					clientRectangle.Width = this.a.Right;
					if (uiformatStyle.BackgroundGradientMode == BackgroundGradientMode.Empty && this.VisualStyle == TabVisualStyle.Office2003)
					{
						uiformatStyle.BackgroundGradientMode = BackgroundGradientMode.Horizontal;
					}
					break;
				case TabStripAlignment.Right:
					clientRectangle.X = this.a.Left;
					clientRectangle.Width = base.ClientRectangle.Right - this.a.Left;
					if (this.VisualStyle == TabVisualStyle.Office2003)
					{
						if (uiformatStyle.BackgroundGradientMode == BackgroundGradientMode.Empty)
						{
							uiformatStyle.BackgroundGradientMode = BackgroundGradientMode.Horizontal;
						}
						Color backColor = uiformatStyle.BackColor;
						uiformatStyle.BackColor = uiformatStyle.BackColorGradient;
						uiformatStyle.BackColorGradient = backColor;
					}
					break;
				case TabStripAlignment.Bottom:
					clientRectangle.Y = this.a.Top;
					clientRectangle.Height = base.ClientRectangle.Bottom - this.a.Top;
					if (this.VisualStyle == TabVisualStyle.Office2003)
					{
						if (uiformatStyle.BackgroundGradientMode == BackgroundGradientMode.Empty)
						{
							uiformatStyle.BackgroundGradientMode = BackgroundGradientMode.Vertical;
						}
						Color backColor = uiformatStyle.BackColor;
						uiformatStyle.BackColor = uiformatStyle.BackColorGradient;
						uiformatStyle.BackColorGradient = backColor;
					}
					break;
				}
				JNSBD.a(A_1, uiformatStyle, A_2, clientRectangle);
			}
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x00082740 File Offset: 0x00080940
		private void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, int A_5, bool A_6)
		{
			if (this.a == TabStripAlignment.Top)
			{
				if (A_3)
				{
					this.n().b(A_1, A_2, A_3, A_4);
					return;
				}
				if (A_4)
				{
					this.n().a(A_1, A_2, A_3, A_4);
					return;
				}
				if (A_6)
				{
					Brush brush = new LinearGradientBrush(new Point(A_2.Right, A_2.Top - 2), new Point(A_2.Right, A_2.Top + 5), Color.FromArgb(80, this.n().q), this.n().q);
					Pen pen = new Pen(brush);
					A_1.DrawLine(pen, A_2.Right, A_2.Top, A_2.Right, A_2.Top + 5);
					using (Pen pen2 = new Pen(this.n().q))
					{
						A_1.DrawLine(pen2, A_2.Right, A_2.Top + 4, A_2.Right, A_2.Bottom - 1);
					}
					brush.Dispose();
					pen.Dispose();
					return;
				}
			}
			else if (A_2.Height > 0 && A_2.Width > 0)
			{
				Bitmap bitmap;
				Graphics graphics;
				if (this.a == TabStripAlignment.Bottom)
				{
					Rectangle a_ = new Rectangle(0, 0, A_2.Width, A_2.Height);
					bitmap = new Bitmap(A_2.Width, A_2.Height);
					graphics = Graphics.FromImage(bitmap);
					if (A_3)
					{
						this.n().b(graphics, a_, A_3, A_4);
					}
					else if (A_4)
					{
						this.n().a(graphics, a_, A_3, A_4);
					}
					bitmap.RotateFlip(RotateFlipType.Rotate180FlipX);
				}
				else if (this.a == TabStripAlignment.Right)
				{
					Rectangle a_2 = new Rectangle(0, 0, A_2.Height, A_2.Width);
					bitmap = new Bitmap(A_2.Height, A_2.Width);
					graphics = Graphics.FromImage(bitmap);
					if (A_3)
					{
						this.n().b(graphics, a_2, A_3, A_4);
					}
					else if (A_4)
					{
						this.n().a(graphics, a_2, A_3, A_4);
					}
					bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
				}
				else
				{
					Rectangle a_3 = new Rectangle(0, 0, A_2.Height, A_2.Width);
					bitmap = new Bitmap(A_2.Height, A_2.Width);
					graphics = Graphics.FromImage(bitmap);
					if (A_3)
					{
						this.n().b(graphics, a_3, A_3, A_4);
					}
					else if (A_4)
					{
						this.n().a(graphics, a_3, A_3, A_4);
					}
					bitmap.RotateFlip(RotateFlipType.Rotate90FlipX);
				}
				A_1.DrawImageUnscaled(bitmap, A_2);
				bitmap.Dispose();
				graphics.Dispose();
			}
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x000829EC File Offset: 0x00080BEC
		private void b(Graphics A_1, UIStateStyles A_2)
		{
			if (this.u && !this.m())
			{
				this.a(A_1, A_2);
				return;
			}
			Rectangle rectangle = this.a;
			rectangle.Inflate(2, 2);
			Region region = new Region(rectangle);
			Region clip = A_1.Clip;
			A_1.Clip = region;
			bool flag = this.VisualStyle == TabVisualStyle.Flat;
			if (this.TabStripAlignment != TabStripAlignment.Top)
			{
				TabStripAlignment tabStripAlignment = this.TabStripAlignment;
			}
			JNSBW jnsbw = this.N();
			Rectangle empty = Rectangle.Empty;
			Rectangle rectangle2 = Rectangle.Empty;
			UIFormatStyle uiformatStyle = null;
			Brush a_ = null;
			Color color = this.i();
			if (color == Color.Transparent)
			{
				for (Control control = JNSBD.b(this); control != null; control = JNSBD.b(control))
				{
					color = control.BackColor;
					if (color != Color.Transparent)
					{
						break;
					}
				}
				if (color == SystemColors.Control)
				{
					color = JNSBD.a(ColorName.Control, this.o());
				}
			}
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSCD jnscd = (JNSCD)this.a.a(i);
				empty = jnscd.c;
				if (jnscd.a() && !Rectangle.Intersect(this.a, empty).IsEmpty)
				{
					UIStateStyles uistateStyles = A_2.a(jnscd.a().StateStyles);
					UIFormatStyle uiformatStyle2 = this.a(uistateStyles, jnscd.b(), jnscd.c(), jnscd.d());
					Brush a_2 = uiformatStyle2.a();
					if (flag)
					{
						Color a_3 = uiformatStyle2.BackColor;
						if (a_3.IsEmpty)
						{
							a_3 = color;
						}
						JNSBD.a(A_1, empty, this.a, this.FlatBorderColor, a_3, jnscd.d(), this.m);
						JNSBD.a(A_1, uiformatStyle2, rectangle, empty);
						if (uiformatStyle2.BackColor.IsEmpty)
						{
							this.a(A_1, empty, true);
						}
					}
					else if (this.m())
					{
						if (this.VisualStyle == TabVisualStyle.Office2007)
						{
							bool a_4 = true;
							if (i < this.a.Count - 1)
							{
								JNSD jnsd = this.a.a(i + 1);
								if (jnsd.d())
								{
									a_4 = false;
								}
							}
							else if (i == this.a.Count - 1 && !this.f)
							{
								a_4 = false;
							}
							this.a(A_1, jnscd.c, jnscd.d(), jnscd.c(), jnscd.a, a_4);
						}
						else
						{
							jnscd.a(A_1, this.a, this.FlatBorderColor, uiformatStyle2, this.VisualStyle, color, this.a, jnscd.d(), jnscd.c());
						}
					}
					else
					{
						Rectangle a_5 = JNSBD.a(A_1, this.VisualStyle, this.a, uiformatStyle2.BackColor, color, empty, base.ClientRectangle, false, this.m, a_);
						JNSBD.a(A_1, uiformatStyle2, rectangle, a_5);
					}
					if (jnscd.d() && !flag)
					{
						rectangle2 = empty;
						uiformatStyle = uiformatStyle2;
					}
					this.a(A_1, jnscd, uiformatStyle2.a(this.Font), jnsbw, a_2, flag, jnscd.d(), uiformatStyle2.BackColor);
					uistateStyles.a();
					uiformatStyle2.b();
				}
			}
			if (rectangle2 != Rectangle.Empty)
			{
				if (!this.m())
				{
					JNSBD.a(A_1, this.VisualStyle, this.a, uiformatStyle.BackColor, color, rectangle2, base.ClientRectangle, true, this.m, uiformatStyle.a(rectangle2));
					if (uiformatStyle.BackColor.IsEmpty)
					{
						this.a(A_1, rectangle2, false);
					}
				}
				uiformatStyle.b();
			}
			A_1.Clip = clip;
			region.Dispose();
			jnsbw.c();
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x00082DA5 File Offset: 0x00080FA5
		private void b(object A_1, EventArgs A_2)
		{
			this.a.Interval = 100;
			if (this.n)
			{
				this.I();
				return;
			}
			if (this.o)
			{
				this.J();
			}
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x00082DD4 File Offset: 0x00080FD4
		private void a(Graphics A_1, Rectangle A_2, UIStateStyles A_3)
		{
			if (this.u)
			{
				if (this.a == null)
				{
					this.a = new JNSAX(global::a.a("ᒽᓊᓋ"), this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
				}
				if (!this.m())
				{
					Bitmap bitmap = null;
					JNSBD.a(A_1, ref bitmap, A_2, A_2, this.a, VisualStyleElement.Tab.Pane.Normal);
					if (bitmap != null)
					{
						bitmap.Dispose();
						bitmap = null;
						return;
					}
				}
				else
				{
					if (this.VisualStyle == TabVisualStyle.Office2007)
					{
						this.n().a(A_1, A_2, true);
						return;
					}
					if (this.a != PageBorder.None)
					{
						JNSBD.a(A_1, this.a.a(), A_2);
					}
				}
				return;
			}
			if (this.a == PageBorder.None)
			{
				return;
			}
			if (this.m())
			{
				Pen pen = new Pen(this.FlatBorderColor);
				JNSBD.a(A_1, pen, A_2);
				pen.Dispose();
				return;
			}
			JNSCD jnscd = this.a.a(this.b);
			UIFormatStyle uiformatStyle;
			if (jnscd != null)
			{
				UIStateStyles a_ = A_3.a(jnscd.a().StateStyles);
				uiformatStyle = this.a(a_, jnscd.b(), false, false);
			}
			else
			{
				uiformatStyle = this.a(A_3, base.Enabled, false, false);
			}
			BorderStyle a_2 = BorderStyle.Raised;
			if (this.VisualStyle == TabVisualStyle.Flat || this.VisualStyle == TabVisualStyle.Light3D)
			{
				a_2 = BorderStyle.RaisedLight3D;
			}
			Color color = uiformatStyle.BackColor;
			if (color.IsEmpty)
			{
				color = this.i();
				if (color == Color.Transparent)
				{
					for (Control control = JNSBD.b(this); control != null; control = JNSBD.b(control))
					{
						color = control.BackColor;
						if (color != Color.Transparent)
						{
							break;
						}
					}
				}
			}
			JNSBD.a(A_1, color, A_2, a_2);
		}

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x0600148A RID: 5258 RVA: 0x00082F73 File Offset: 0x00081173
		// (remove) Token: 0x0600148B RID: 5259 RVA: 0x00082F86 File Offset: 0x00081186
		[Description("Occurs after a layout is loaded.")]
		public event EventHandler LayoutLoad
		{
			add
			{
				base.Events.AddHandler(UITab.b, value);
			}
			remove
			{
				base.Events.AddHandler(UITab.b, value);
			}
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x00082F9C File Offset: 0x0008119C
		protected virtual void OnLayoutLoad(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UITab.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x0600148D RID: 5261 RVA: 0x00082FCA File Offset: 0x000811CA
		// (remove) Token: 0x0600148E RID: 5262 RVA: 0x00082FDD File Offset: 0x000811DD
		[Description("Occurs after the CurrentLayout property has changed.")]
		public event EventHandler CurrentLayoutChanged
		{
			add
			{
				base.Events.AddHandler(UITab.c, value);
			}
			remove
			{
				base.Events.AddHandler(UITab.c, value);
			}
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x00082FF0 File Offset: 0x000811F0
		protected virtual void OnCurrentLayoutChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UITab.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06001490 RID: 5264 RVA: 0x0008301E File Offset: 0x0008121E
		// (remove) Token: 0x06001491 RID: 5265 RVA: 0x00083031 File Offset: 0x00081231
		[Description("Occurs before the CurrentLayout property has changed")]
		public event CancelEventHandler CurrentLayoutChanging
		{
			add
			{
				base.Events.AddHandler(UITab.d, value);
			}
			remove
			{
				base.Events.AddHandler(UITab.d, value);
			}
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x00083044 File Offset: 0x00081244
		protected virtual void OnCurrentLayoutChanging(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[UITab.d] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06001493 RID: 5267 RVA: 0x00083072 File Offset: 0x00081272
		// (remove) Token: 0x06001494 RID: 5268 RVA: 0x00083085 File Offset: 0x00081285
		[Description("Event fired when the SelectedTab is about to be closed.")]
		public event TabCancelEventHandler ClosingTab
		{
			add
			{
				base.Events.AddHandler(UITab.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(UITab.e, value);
			}
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x00083098 File Offset: 0x00081298
		protected virtual void OnClosingTab(TabCancelEventArgs e)
		{
			TabCancelEventHandler tabCancelEventHandler = base.Events[UITab.e] as TabCancelEventHandler;
			if (tabCancelEventHandler != null)
			{
				tabCancelEventHandler(this, e);
			}
		}

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x06001496 RID: 5270 RVA: 0x000830C6 File Offset: 0x000812C6
		// (remove) Token: 0x06001497 RID: 5271 RVA: 0x000830D9 File Offset: 0x000812D9
		[Description("Event fired when the SelectedTab is closed.")]
		public event TabEventHandler TabClosed
		{
			add
			{
				base.Events.AddHandler(UITab.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(UITab.f, value);
			}
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x000830EC File Offset: 0x000812EC
		protected virtual void OnTabClosed(TabEventArgs e)
		{
			TabEventHandler tabEventHandler = base.Events[UITab.f] as TabEventHandler;
			if (tabEventHandler != null)
			{
				tabEventHandler(this, e);
			}
		}

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x06001499 RID: 5273 RVA: 0x0008311A File Offset: 0x0008131A
		// (remove) Token: 0x0600149A RID: 5274 RVA: 0x0008312D File Offset: 0x0008132D
		[Description("Event fired when the SelectedTab property has changed.")]
		public event TabEventHandler SelectedTabChanged
		{
			add
			{
				base.Events.AddHandler(UITab.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(UITab.g, value);
			}
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x00083140 File Offset: 0x00081340
		protected virtual void OnSelectedTabChanged(TabEventArgs e)
		{
			TabEventHandler tabEventHandler = base.Events[UITab.g] as TabEventHandler;
			if (tabEventHandler != null)
			{
				tabEventHandler(this, e);
			}
		}

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x0600149C RID: 5276 RVA: 0x0008316E File Offset: 0x0008136E
		// (remove) Token: 0x0600149D RID: 5277 RVA: 0x00083181 File Offset: 0x00081381
		[Description("Event fired when a new UITabPage is about to be selected")]
		public event TabCancelEventHandler ChangingSelectedTab
		{
			add
			{
				base.Events.AddHandler(UITab.h, value);
			}
			remove
			{
				base.Events.RemoveHandler(UITab.h, value);
			}
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x00083194 File Offset: 0x00081394
		protected virtual void OnChangingSelectedTab(TabCancelEventArgs e)
		{
			TabCancelEventHandler tabCancelEventHandler = base.Events[UITab.h] as TabCancelEventHandler;
			if (tabCancelEventHandler != null)
			{
				tabCancelEventHandler(this, e);
			}
		}

		// Token: 0x04000793 RID: 1939
		private Timer a;

		// Token: 0x04000794 RID: 1940
		private Container a;

		// Token: 0x04000795 RID: 1941
		private UIBarsLicenseProvider.a a;

		// Token: 0x04000796 RID: 1942
		private static readonly object a = new object();

		// Token: 0x04000797 RID: 1943
		private static bool a;

		// Token: 0x04000798 RID: 1944
		private bool b;

		// Token: 0x04000799 RID: 1945
		private JanusApplicationSettings a;

		// Token: 0x0400079A RID: 1946
		private bool c;

		// Token: 0x0400079B RID: 1947
		private string a;

		// Token: 0x0400079C RID: 1948
		private UITabLayout a;

		// Token: 0x0400079D RID: 1949
		private UITabLayout b;

		// Token: 0x0400079E RID: 1950
		private UITabLayoutCollection a;

		// Token: 0x0400079F RID: 1951
		private Stream a;

		// Token: 0x040007A0 RID: 1952
		internal bool d;

		// Token: 0x040007A1 RID: 1953
		private UITabPageCollection a;

		// Token: 0x040007A2 RID: 1954
		internal bool e = true;

		// Token: 0x040007A3 RID: 1955
		private PageBorder a;

		// Token: 0x040007A4 RID: 1956
		private TabStripAlignment a;

		// Token: 0x040007A5 RID: 1957
		private TabDisplay a;

		// Token: 0x040007A6 RID: 1958
		private TextOrientation a;

		// Token: 0x040007A7 RID: 1959
		private bool f;

		// Token: 0x040007A8 RID: 1960
		private bool g = true;

		// Token: 0x040007A9 RID: 1961
		private int a = 2;

		// Token: 0x040007AA RID: 1962
		private int b = 2;

		// Token: 0x040007AB RID: 1963
		private bool h = true;

		// Token: 0x040007AC RID: 1964
		private int c = -1;

		// Token: 0x040007AD RID: 1965
		private UITabPage a;

		// Token: 0x040007AE RID: 1966
		private bool i;

		// Token: 0x040007AF RID: 1967
		internal UITabPage b;

		// Token: 0x040007B0 RID: 1968
		private ImageList a;

		// Token: 0x040007B1 RID: 1969
		private Size a = new Size(16, 16);

		// Token: 0x040007B2 RID: 1970
		private UIFormatStyle a;

		// Token: 0x040007B3 RID: 1971
		private UIFormatStyle b;

		// Token: 0x040007B4 RID: 1972
		private UIStateStyles a;

		// Token: 0x040007B5 RID: 1973
		private int d;

		// Token: 0x040007B6 RID: 1974
		private Size b = new Size(0, 0);

		// Token: 0x040007B7 RID: 1975
		private bool? a;

		// Token: 0x040007B8 RID: 1976
		private bool j = true;

		// Token: 0x040007B9 RID: 1977
		private TabSizeMode a;

		// Token: 0x040007BA RID: 1978
		internal JNSCE a;

		// Token: 0x040007BB RID: 1979
		private int e;

		// Token: 0x040007BC RID: 1980
		private Rectangle a = Rectangle.Empty;

		// Token: 0x040007BD RID: 1981
		private ArrayList a;

		// Token: 0x040007BE RID: 1982
		private Rectangle b = Rectangle.Empty;

		// Token: 0x040007BF RID: 1983
		private TabVisualStyle a = TabVisualStyle.Light3D;

		// Token: 0x040007C0 RID: 1984
		private Office2007ColorScheme a;

		// Token: 0x040007C1 RID: 1985
		private Color a;

		// Token: 0x040007C2 RID: 1986
		private VisualStyleManager a;

		// Token: 0x040007C3 RID: 1987
		private JNSBQ a;

		// Token: 0x040007C4 RID: 1988
		private string b;

		// Token: 0x040007C5 RID: 1989
		private JanusColorScheme a;

		// Token: 0x040007C6 RID: 1990
		private bool k = true;

		// Token: 0x040007C7 RID: 1991
		private Color b = Color.Empty;

		// Token: 0x040007C8 RID: 1992
		internal bool l = true;

		// Token: 0x040007C9 RID: 1993
		internal bool m = true;

		// Token: 0x040007CA RID: 1994
		internal JNSCD a;

		// Token: 0x040007CB RID: 1995
		internal JNSCD b;

		// Token: 0x040007CC RID: 1996
		internal JNSCD c;

		// Token: 0x040007CD RID: 1997
		private int f = -1;

		// Token: 0x040007CE RID: 1998
		private bool n;

		// Token: 0x040007CF RID: 1999
		private bool o;

		// Token: 0x040007D0 RID: 2000
		private bool p;

		// Token: 0x040007D1 RID: 2001
		private bool q;

		// Token: 0x040007D2 RID: 2002
		private bool r;

		// Token: 0x040007D3 RID: 2003
		private bool s;

		// Token: 0x040007D4 RID: 2004
		private bool t = true;

		// Token: 0x040007D5 RID: 2005
		private JNSCC a;

		// Token: 0x040007D6 RID: 2006
		private ToolTip a;

		// Token: 0x040007D7 RID: 2007
		private JNSCD d;

		// Token: 0x040007D8 RID: 2008
		private bool u;

		// Token: 0x040007D9 RID: 2009
		private JNSAX a;

		// Token: 0x040007DA RID: 2010
		private bool v = true;

		// Token: 0x040007DB RID: 2011
		private static readonly object b = new object();

		// Token: 0x040007DC RID: 2012
		private static readonly object c = new object();

		// Token: 0x040007DD RID: 2013
		private static readonly object d = new object();

		// Token: 0x040007DE RID: 2014
		private static readonly object e = new object();

		// Token: 0x040007DF RID: 2015
		private static readonly object f = new object();

		// Token: 0x040007E0 RID: 2016
		private static readonly object g = new object();

		// Token: 0x040007E1 RID: 2017
		private static readonly object h = new object();
	}
}
