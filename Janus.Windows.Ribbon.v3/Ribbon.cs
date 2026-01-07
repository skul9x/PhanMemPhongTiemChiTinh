using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000007 RID: 7
	[DefaultEvent("CommandClick")]
	[LicenseProvider(typeof(RibbonLicenseProvider))]
	[ToolboxItem(true)]
	[Designer(typeof(RibbonDesigner))]
	public class Ribbon : Control, JNSQ, JNSAD, IMessageFilter, JNSAG, JNSAE, IJanusXmlLayoutsSupport, ISupportInitialize, IPersistComponentSettings
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00003C20 File Offset: 0x00001E20
		public Ribbon()
		{
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.Selectable, false);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			this.b();
			this.au();
			this.O();
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00003C8F File Offset: 0x00001E8F
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00003C92 File Offset: 0x00001E92
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00003C95 File Offset: 0x00001E95
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003C98 File Offset: 0x00001E98
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a(reader);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003CA1 File Offset: 0x00001EA1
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

		// Token: 0x0600007D RID: 125 RVA: 0x00003CE1 File Offset: 0x00001EE1
		void ISupportInitialize.BeginInit()
		{
			this.k = true;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003CEC File Offset: 0x00001EEC
		void ISupportInitialize.EndInit()
		{
			try
			{
				if (this.k)
				{
					this.k = false;
					if (this.a is JNSBK)
					{
						((JNSBK)this.a).a();
					}
					if (this.a != null)
					{
						this.LayoutStream = this.a;
						this.a = null;
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003D58 File Offset: 0x00001F58
		internal RibbonLicenseProvider.b a()
		{
			return this.a.a();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003D68 File Offset: 0x00001F68
		public static string GetRibbonVersionString()
		{
			string localPath = new Uri(typeof(Ribbon).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003DA4 File Offset: 0x00001FA4
		private void b()
		{
			if (Ribbon.C)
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
						LicenseManager.LockContext(Ribbon.b);
						this.a = (RibbonLicenseProvider.a)LicenseManager.Validate(typeof(Ribbon), this);
						if (this.a != null)
						{
							Ribbon.C = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(Ribbon.b);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (RibbonLicenseProvider.a)LicenseManager.Validate(typeof(Ribbon), this);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003E6C File Offset: 0x0000206C
		void JNSAD.TabDisposed(RibbonTab tab)
		{
			if (this.Tabs.Contains(tab))
			{
				this.Tabs.Remove(tab);
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003E88 File Offset: 0x00002088
		void JNSAD.TabAdded(RibbonTab tab)
		{
			if (base.Container != null && tab.Container == null)
			{
				base.Container.Add(tab);
				if (tab.Key.Length == 0)
				{
					tab.Key = tab.Name;
				}
				using (IEnumerator enumerator = tab.Groups.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						RibbonGroup ribbonGroup = (RibbonGroup)obj;
						if (ribbonGroup.Container == null)
						{
							tab.Container.Add(ribbonGroup);
							if (ribbonGroup.Key.Length == 0)
							{
								ribbonGroup.Key = ribbonGroup.Name;
							}
						}
					}
					goto IL_BE;
				}
			}
			if (tab.Container != null && tab.Key.Length == 0)
			{
				tab.Key = tab.Name;
			}
			IL_BE:
			this.f(true);
			if (this.a == null && tab.Visible)
			{
				if (tab.d() is RibbonContextualTab)
				{
					RibbonContextualTab ribbonContextualTab = tab.d() as RibbonContextualTab;
					if (ribbonContextualTab.Active)
					{
						this.SelectedTab = tab;
					}
				}
				else
				{
					this.SelectedTab = tab;
				}
			}
			if (this.a != null)
			{
				this.a.c();
			}
			this.I();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003FC4 File Offset: 0x000021C4
		void JNSAD.TabRemoved(RibbonTab tab)
		{
			if (base.Container != null && tab.Container != null)
			{
				tab.Container.Remove(tab);
			}
			if (this.a != null)
			{
				this.a.c();
			}
			this.f(true);
			this.I();
			if (this.SelectedTab == tab)
			{
				this.Q();
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000401C File Offset: 0x0000221C
		void JNSAD.RemoveCore(RibbonTab tab)
		{
			this.Tabs.a(tab);
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000086 RID: 134 RVA: 0x0000402A File Offset: 0x0000222A
		Ribbon JNSAD.Ribbon
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000087 RID: 135 RVA: 0x0000402D File Offset: 0x0000222D
		bool JNSAD.IsEnabled
		{
			get
			{
				return base.Enabled;
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004035 File Offset: 0x00002235
		void JNSQ.InsertCommand(int index, CommandBase command)
		{
			this.QuickAccessCommands.Insert(index, command);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004044 File Offset: 0x00002244
		void JNSQ.RemoveCore(CommandBase command)
		{
			if (this.QuickAccessCommands.Contains(command))
			{
				this.QuickAccessCommands.b(command);
			}
			if (this.QuickAccessCustomizeList.Contains(command))
			{
				this.QuickAccessCustomizeList.b(command);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000407C File Offset: 0x0000227C
		void JNSQ.CommandAdded(CommandBase command)
		{
			if (base.Container != null && command.Container == null)
			{
				base.Container.Add(command);
				if (command.Key.Length == 0)
				{
					command.Key = command.Name;
				}
			}
			else if (command.Container != null && command.Key.Length == 0)
			{
				command.Key = command.Name;
			}
			if (this.a != null)
			{
				this.a.a();
			}
			if (this.a != null)
			{
				this.a.d();
			}
			if (this.a != null)
			{
				this.a.b();
			}
			if (this.d() != null)
			{
				this.d().a(command, false);
			}
			this.F();
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004138 File Offset: 0x00002338
		void JNSQ.CommandRemoved(CommandBase command)
		{
			if (base.Container != null && command.Container != null && command.j() == null)
			{
				command.Container.Remove(command);
			}
			if (this.a != null)
			{
				this.a.d();
			}
			if (this.a != null)
			{
				this.a.b();
			}
			if (this.a != null)
			{
				this.a.a();
			}
			if (this.d() != null)
			{
				this.d().a(command, true);
			}
			this.F();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000041BD File Offset: 0x000023BD
		void JNSQ.CommandClicked(CommandEventArgs e)
		{
			this.a(false);
			if (this.d() != null)
			{
				this.d().b(CommandCloseReason.CommandClicked);
			}
			if (!base.DesignMode)
			{
				this.OnCommandClick(e);
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000041EA File Offset: 0x000023EA
		bool JNSQ.CommandDropDownClosing(DropDownClosingEventArgs e)
		{
			this.OnCommandDropDownClosing(e);
			return e.Cancel;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000041F9 File Offset: 0x000023F9
		void JNSQ.CommandDropDownClosed(CommandEventArgs e)
		{
			this.OnCommandDropDownClosed(e);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004202 File Offset: 0x00002402
		void JNSQ.CommandDropDownOpened(CommandEventArgs e)
		{
			this.OnCommandDropDownOpened(e);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000420B File Offset: 0x0000240B
		bool JNSQ.CommandDropDownOpening(CommandCancelEventArgs e)
		{
			this.OnCommandDropDownOpening(e);
			return e.Cancel;
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000091 RID: 145 RVA: 0x0000421A File Offset: 0x0000241A
		Ribbon JNSQ.Ribbon
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000092 RID: 146 RVA: 0x0000421D File Offset: 0x0000241D
		CommandType JNSQ.CommandType
		{
			get
			{
				return CommandType.Ribbon;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004220 File Offset: 0x00002420
		CommandSizeStyle JNSQ.DefaultSizeStyle
		{
			get
			{
				return CommandSizeStyle.Default;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004223 File Offset: 0x00002423
		bool JNSQ.IsEnabled
		{
			get
			{
				return base.Enabled;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000095 RID: 149 RVA: 0x0000422B File Offset: 0x0000242B
		BoxStyle JNSQ.LayoutDirection
		{
			get
			{
				return BoxStyle.Horizontal;
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004230 File Offset: 0x00002430
		void JNSQ.CommandDisposed(CommandEventArgs e)
		{
			if (this.QuickAccessCommands.Contains(e.Command))
			{
				this.QuickAccessCommands.Remove(e.Command);
			}
			if (this.QuickAccessCustomizeList.Contains(e.Command))
			{
				this.QuickAccessCustomizeList.Remove(e.Command);
			}
			if (this.ControlBoxMenu.LeftCommands.Contains(e.Command))
			{
				this.ControlBoxMenu.LeftCommands.Remove(e.Command);
			}
			if (this.ControlBoxMenu.RightCommands.Contains(e.Command))
			{
				this.ControlBoxMenu.RightCommands.Remove(e.Command);
			}
			if (this.ControlBoxMenu.BottomCommands.Contains(e.Command))
			{
				this.ControlBoxMenu.BottomCommands.Remove(e.Command);
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004310 File Offset: 0x00002510
		bool JNSQ.CanBeParentTo(CommandType commandType)
		{
			switch (commandType)
			{
			case CommandType.ButtonGroup:
			case CommandType.Box:
				break;
			case CommandType.ContainerControl:
				return true;
			default:
				if (commandType != CommandType.GalleryItem && commandType != CommandType.StatusBarPanel)
				{
					return true;
				}
				break;
			}
			return false;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00004340 File Offset: 0x00002540
		CommandCollection JNSQ.Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004348 File Offset: 0x00002548
		void JNSQ.CommandCheckedChanged(CommandEventArgs e)
		{
			if (this.ControlBoxMenu.LeftCommands.Contains(e.Command))
			{
				ButtonCommand buttonCommand = e.Command as ButtonCommand;
				if (buttonCommand != null && buttonCommand.Checked && buttonCommand.ActAsOptionButton)
				{
					foreach (object obj in this.ControlBoxMenu.LeftCommands)
					{
						CommandBase commandBase = (CommandBase)obj;
						if (commandBase is ButtonCommand && commandBase != e.Command && ((ButtonCommand)commandBase).ActAsOptionButton)
						{
							((ButtonCommand)commandBase).Checked = false;
						}
					}
				}
			}
			if (this.ControlBoxMenu.RightCommands.Contains(e.Command))
			{
				ButtonCommand buttonCommand2 = e.Command as ButtonCommand;
				if (buttonCommand2 != null && buttonCommand2.Checked && buttonCommand2.ActAsOptionButton)
				{
					foreach (object obj2 in this.ControlBoxMenu.RightCommands)
					{
						CommandBase commandBase2 = (CommandBase)obj2;
						if (commandBase2 is ButtonCommand && commandBase2 != e.Command && ((ButtonCommand)commandBase2).ActAsOptionButton)
						{
							((ButtonCommand)commandBase2).Checked = false;
						}
					}
				}
			}
			if (this.ControlBoxMenu.BottomCommands.Contains(e.Command))
			{
				ButtonCommand buttonCommand3 = e.Command as ButtonCommand;
				if (buttonCommand3 != null && buttonCommand3.Checked && buttonCommand3.ActAsOptionButton)
				{
					foreach (object obj3 in this.ControlBoxMenu.BottomCommands)
					{
						CommandBase commandBase3 = (CommandBase)obj3;
						if (commandBase3 is ButtonCommand && commandBase3 != e.Command && ((ButtonCommand)commandBase3).ActAsOptionButton)
						{
							((ButtonCommand)commandBase3).Checked = false;
						}
					}
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004578 File Offset: 0x00002778
		Control JNSAE.Control
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000457B File Offset: 0x0000277B
		Point JNSAE.PointToClient(Point screenPoint)
		{
			return base.PointToClient(screenPoint);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004584 File Offset: 0x00002784
		Rectangle JNSAE.GetCommandBounds(CommandBase command)
		{
			return this.a(command);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000458D File Offset: 0x0000278D
		CommandBase JNSAE.GetCommandAt(Point pt)
		{
			return this.GetCommandAt(pt);
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00004596 File Offset: 0x00002796
		JNSDG JNSAE.ColorScheme
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000045A0 File Offset: 0x000027A0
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

		// Token: 0x060000A0 RID: 160 RVA: 0x000045FC File Offset: 0x000027FC
		public void LoadComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			if (this.k)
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

		// Token: 0x060000A1 RID: 161 RVA: 0x0000467F File Offset: 0x0000287F
		public void ResetComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			this.c().Reset();
			this.LoadComponentSettings();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000469C File Offset: 0x0000289C
		public void SaveComponentSettings()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.SaveLayoutFile(memoryStream);
			byte[] layoutSettings = memoryStream.ToArray();
			this.c().LayoutSettings = layoutSettings;
			this.c().Save();
			memoryStream.Close();
			memoryStream.Dispose();
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000046E2 File Offset: 0x000028E2
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x000046EA File Offset: 0x000028EA
		[Description("Indicates whether the control should automatically persist its application settings properties.")]
		[DefaultValue(false)]
		public bool SaveSettings
		{
			get
			{
				return this.D;
			}
			set
			{
				this.D = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000046F4 File Offset: 0x000028F4
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00004763 File Offset: 0x00002963
		[Description("Gets or sets the value of the application settings key for the current instance of the control.")]
		public string SettingsKey
		{
			get
			{
				if ((this.d == null || this.d.Length == 0) && this.Site != null && this.Site.Name != null && this.Site.Name.Length > 0)
				{
					return this.Site.Name;
				}
				if (this.d == null)
				{
					return global::a.a("");
				}
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x0000476C File Offset: 0x0000296C
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00004774 File Offset: 0x00002974
		[DefaultValue(true)]
		[Localizable(true)]
		[Description("Specifies whether the Ribbon will merge its commands with the commands form a Ribbon in a MDI Parent or MDI Child form.")]
		public bool AllowMerge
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x0000477D File Offset: 0x0000297D
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public BuiltInTextList BuiltInTexts
		{
			get
			{
				if (this.a == null)
				{
					this.a = new BuiltInTextList(this);
				}
				return this.a;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00004799 File Offset: 0x00002999
		// (set) Token: 0x060000AB RID: 171 RVA: 0x000047A6 File Offset: 0x000029A6
		[Browsable(false)]
		[Localizable(true)]
		public string BuiltInTextsData
		{
			get
			{
				return this.BuiltInTexts.b();
			}
			set
			{
				this.BuiltInTexts.a(value);
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000047B4 File Offset: 0x000029B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBuiltInTextsData()
		{
			return this.BuiltInTexts.a();
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000047C1 File Offset: 0x000029C1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBuiltInTextsData()
		{
			this.BuiltInTexts.Reset();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000047CE File Offset: 0x000029CE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeImageSize()
		{
			return this.b.Width != 32 || this.b.Height != 32;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000047F1 File Offset: 0x000029F1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeImageSize()
		{
			this.LargeImageSize = new Size(32, 32);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00004802 File Offset: 0x00002A02
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMinimumFormSize()
		{
			return !this.d.IsEmpty;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004812 File Offset: 0x00002A12
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMinimumFormSize()
		{
			this.MinimumFormSize = Size.Empty;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000481F File Offset: 0x00002A1F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000482F File Offset: 0x00002A2F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000483C File Offset: 0x00002A3C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.C();
				this.F();
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004863 File Offset: 0x00002A63
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004870 File Offset: 0x00002A70
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSmallImageSize()
		{
			return this.a.Width != 16 || this.a.Height != 16;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004893 File Offset: 0x00002A93
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSmallImageSize()
		{
			this.SmallImageSize = new Size(16, 16);
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000048A4 File Offset: 0x00002AA4
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x000048AC File Offset: 0x00002AAC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000048B5 File Offset: 0x00002AB5
		// (set) Token: 0x060000BB RID: 187 RVA: 0x000048BD File Offset: 0x00002ABD
		[Description("Represents the Color used to paint the foreground of the dark parts in the Ribbon")]
		public Color ForeColorLight
		{
			get
			{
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

		// Token: 0x060000BC RID: 188 RVA: 0x000048E8 File Offset: 0x00002AE8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColorLight()
		{
			return !this.ForeColorLight.Equals(this.a.dm);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000491C File Offset: 0x00002B1C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetForeColorLight()
		{
			this.ForeColorLight = this.a.dm;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0000492F File Offset: 0x00002B2F
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00004937 File Offset: 0x00002B37
		[Description("Represents the Color used to paint the foreground of the light parts in the Ribbon")]
		public Color ForeColorDark
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!this.c.Equals(value))
				{
					this.c = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004960 File Offset: 0x00002B60
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColorDark()
		{
			return !this.ForeColorDark.Equals(this.a.dn);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004994 File Offset: 0x00002B94
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetForeColorDark()
		{
			this.ForeColorDark = this.a.dn;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000049A7 File Offset: 0x00002BA7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDocumentName()
		{
			return this.b.Length > 0;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000049B7 File Offset: 0x00002BB7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDocumentName()
		{
			this.DocumentName = global::a.a("");
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x000049C9 File Offset: 0x00002BC9
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x000049D4 File Offset: 0x00002BD4
		[Description("Inidcates whether the customize button will be displayed in the quick access bar.")]
		[DefaultValue(true)]
		public bool ShowCustomizeButton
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
					if (this.a == QuickAccessPosition.AboveRibbon)
					{
						if (this.a != null)
						{
							this.a.d();
							this.a.f();
						}
					}
					else
					{
						this.F();
					}
					if (this.a != null)
					{
						this.a.b();
					}
				}
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00004A32 File Offset: 0x00002C32
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00004A3A File Offset: 0x00002C3A
		[DefaultValue(ControlBoxDoubleClickAction.CloseForm)]
		public ControlBoxDoubleClickAction ControlBoxDoubleClickAction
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00004A43 File Offset: 0x00002C43
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00004A4B File Offset: 0x00002C4B
		[Description("Represents the period of time the ToolTip remains visible if the pointer is stationary on a control with specified ToolTip text.")]
		[DefaultValue(9000)]
		public int SuperTipDelay
		{
			get
			{
				return this.k;
			}
			set
			{
				this.k = value;
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004A54 File Offset: 0x00002C54
		internal JNSAM d()
		{
			return this.a;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004A5C File Offset: 0x00002C5C
		internal void a(JNSAM A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					JNSAU.a(this.a.Handle, 200U, 589824U);
					this.a.b(new CommandEventHandler(this.a));
					this.a.Dispose();
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a(new CommandEventHandler(this.a));
				}
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00004ADD File Offset: 0x00002CDD
		internal JNSD e()
		{
			return this.c;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004AE5 File Offset: 0x00002CE5
		internal void a(JNSD A_1)
		{
			if (this.c != A_1)
			{
				if (this.c != null)
				{
					this.c.Active = false;
				}
				this.c = A_1;
				if (this.c != null)
				{
					this.c.Active = true;
				}
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004B1F File Offset: 0x00002D1F
		internal bool f()
		{
			return this.e;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00004B28 File Offset: 0x00002D28
		internal void a(bool A_1)
		{
			if (this.e != A_1)
			{
				this.a = null;
				this.a = global::a.a("");
				this.e = A_1;
				if (this.e)
				{
					if (this.a != null && this.a != null)
					{
						this.a(this.a.a(this.a));
						this.aa();
						return;
					}
					this.a(null);
					this.ab();
					return;
				}
				else
				{
					this.a(null);
					this.ab();
				}
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00004BAD File Offset: 0x00002DAD
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00004BB5 File Offset: 0x00002DB5
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override string Text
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00004BBE File Offset: 0x00002DBE
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00004BC6 File Offset: 0x00002DC6
		[DefaultValue(DockStyle.Top)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override DockStyle Dock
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00004BCF File Offset: 0x00002DCF
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00004BD8 File Offset: 0x00002DD8
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				if (base.Site != value)
				{
					if (base.Site != null)
					{
						IComponentChangeService componentChangeService = (IComponentChangeService)base.Site.GetService(typeof(IComponentChangeService));
						if (componentChangeService != null)
						{
							componentChangeService.ComponentRename -= this.a;
						}
					}
					base.Site = value;
					if (value != null)
					{
						IComponentChangeService componentChangeService2 = (IComponentChangeService)value.GetService(typeof(IComponentChangeService));
						if (componentChangeService2 != null)
						{
							componentChangeService2.ComponentRename += this.a;
						}
					}
				}
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00004C5B File Offset: 0x00002E5B
		internal bool g()
		{
			return this.r;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00004C63 File Offset: 0x00002E63
		internal void b(bool A_1)
		{
			if (this.a != null && this.d() != null)
			{
				A_1 = false;
			}
			if (this.r != A_1 && !this.s)
			{
				this.r = A_1;
				this.G();
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00004C96 File Offset: 0x00002E96
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00004C9E File Offset: 0x00002E9E
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a command.")]
		[DefaultValue(true)]
		public bool ShowToolTips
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00004CA7 File Offset: 0x00002EA7
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00004CD0 File Offset: 0x00002ED0
		[Localizable(true)]
		[Description("Represents the Text of the Form.")]
		public string DocumentName
		{
			get
			{
				if (this.b.Length == 0 && this.a != null)
				{
					return this.a.Text;
				}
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
					if (this.a != null)
					{
						if (this.a != null)
						{
							this.a.d();
						}
						this.a.m();
						this.a.Refresh();
					}
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00004D36 File Offset: 0x00002F36
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00004D40 File Offset: 0x00002F40
		[Localizable(true)]
		[DefaultValue("")]
		[Description("Represents the name of the application that will be displayed in the title bar of Form.")]
		public string ApplicationName
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"));
				}
				if (this.c != value)
				{
					this.c = value;
					if (this.a != null)
					{
						if (this.a != null)
						{
							this.a.d();
						}
						this.a.m();
						this.a.Refresh();
					}
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00004DA6 File Offset: 0x00002FA6
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00004DAE File Offset: 0x00002FAE
		[Description("Represents the Font used to draw the text in the title bar of the Form.")]
		[DefaultValue(null)]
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
					if (this.a != null)
					{
						this.a.m();
						base.Invalidate();
					}
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00004DED File Offset: 0x00002FED
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00004DF8 File Offset: 0x00002FF8
		[DefaultValue(true)]
		[Description("Specifies whether the Ribbon can paint its contents in the Title bar of the Form.")]
		public bool HandlesTitleBar
		{
			get
			{
				return this.x;
			}
			set
			{
				if (this.x != value)
				{
					this.x = value;
					if (!value)
					{
						if (this.a != null)
						{
							if (this.a != null && this.a.IsHandleCreated)
							{
								JNSAU.b(this.m().Handle, global::a.a("ᒳᓊᓗᓞᓜᓈᒻᓒᓋᓋᓘᓗ"));
							}
							this.a.Dispose();
							this.a = null;
						}
						this.C();
						this.K();
						Rectangle a_ = new Rectangle(base.ClientRectangle.X, base.ClientRectangle.Y, base.ClientRectangle.Width, this.j);
						this.a.a(a_);
						if (this.a != null)
						{
							this.a.Width--;
							this.a.Width++;
							if (!this.a.IsDisposed && !this.a.Disposing)
							{
								JNSAU.a(this.a.Handle, IntPtr.Zero, IntPtr.Zero, 1025);
							}
						}
					}
					else
					{
						this.B();
						this.C();
					}
					this.G();
					this.I();
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00004F39 File Offset: 0x00003139
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00004F41 File Offset: 0x00003141
		[Description("Specifies whether a bar at the top of the Ribbon is added to display the ContextualTabs")]
		[DefaultValue(true)]
		public bool ShowCaptionBar
		{
			get
			{
				return this.o;
			}
			set
			{
				if (this.o != value)
				{
					this.o = value;
					this.L();
					this.C();
					this.G();
				}
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00004F65 File Offset: 0x00003165
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00004F6D File Offset: 0x0000316D
		[Description("Specifies whether the ControlBox's button should be displayed.")]
		[DefaultValue(true)]
		public bool ShowControlBoxButton
		{
			get
			{
				return this.p;
			}
			set
			{
				if (this.p != value)
				{
					this.p = value;
					if (this.a != null)
					{
						this.a.d();
					}
					this.I();
					base.Invalidate();
				}
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004F9E File Offset: 0x0000319E
		internal bool h()
		{
			return this.o;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00004FAB File Offset: 0x000031AB
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00004FB3 File Offset: 0x000031B3
		[DefaultValue(3)]
		[Description("Specifies the number of small commands that can be placed vertically in the ribbon.")]
		public int ItemRows
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value < 1)
					{
						throw new ArgumentException(global::a.a("ᒶᓊᓡᒲᓝᓎᓖᒻᓘᓠᓜᒉᓖᓞᓜᓝᒉᓋᓎᒉᓎᓚᓞᓊᓕᒉᓘᓛᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓗᒉᒚ"));
					}
					this.a = value;
					this.C();
				}
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00004FDF File Offset: 0x000031DF
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00004FE7 File Offset: 0x000031E7
		[Description("Represents the width of the supertip for the commands")]
		[DefaultValue(210)]
		public int SuperTipWidth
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00004FF0 File Offset: 0x000031F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public CommandCollection QuickAccessCommands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00004FF8 File Offset: 0x000031F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CommandCollection QuickAccessCustomizeList
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00005000 File Offset: 0x00003200
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public ControlBoxMenu ControlBoxMenu
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00005008 File Offset: 0x00003208
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public RibbonContextualTabCollection ContextualTabs
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00005010 File Offset: 0x00003210
		internal List<RibbonContextualTab> i()
		{
			return this.a;
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00005018 File Offset: 0x00003218
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public RibbonTabCollection Tabs
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00005020 File Offset: 0x00003220
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00005028 File Offset: 0x00003228
		[Localizable(true)]
		[Description("Determines the size that images will have when drawing a command in small icons view.")]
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
					this.C();
					this.F();
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000504B File Offset: 0x0000324B
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00005053 File Offset: 0x00003253
		[Localizable(true)]
		[Description("Determines the size that images will have when drawing a command in large icons view.")]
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
					this.F();
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00005070 File Offset: 0x00003270
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00005078 File Offset: 0x00003278
		[DefaultValue(null)]
		[Localizable(true)]
		[Description("The ImageList to use when displaying commands as small icons.")]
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
					if (this.a != null && this.a.ImageList == null)
					{
						this.a.ImageList = this.a;
					}
					this.F();
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000050B6 File Offset: 0x000032B6
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000050BE File Offset: 0x000032BE
		[DefaultValue(false)]
		[Description("Specifies whether the Ribbon should display its full contents or only the tab strip.")]
		public bool Minimized
		{
			get
			{
				return this.l;
			}
			set
			{
				if (this.l != value)
				{
					this.l = value;
					this.C();
					this.G();
					this.OnMinimizedChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000050E7 File Offset: 0x000032E7
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000050EF File Offset: 0x000032EF
		[DefaultValue(QuickAccessPosition.AboveRibbon)]
		[Description("Specifies the location of the quick access bar in the Ribbon.")]
		public QuickAccessPosition QuickAccessPosition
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
					this.a = null;
					this.C();
					if (this.a != null)
					{
						this.a.d();
						this.a.f();
					}
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0000512C File Offset: 0x0000332C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public CommandBase FocusedCommand
		{
			get
			{
				if (this.a != null && this.a.FocusItem != null)
				{
					return this.a.FocusItem.a();
				}
				if (this.a != null && this.a.a() != null && this.a.a().a() != null)
				{
					JNSD jnsd = this.a.a().a();
					while (jnsd is JNSAO)
					{
						JNSAO jnsao = jnsd as JNSAO;
						if (jnsao.a() != null)
						{
							jnsd = jnsao.a();
						}
					}
					if (jnsd != null)
					{
						return jnsd.a();
					}
					return null;
				}
				else
				{
					if (this.a != null && this.a.a() != null)
					{
						return this.a.a().a();
					}
					if (this.a != null)
					{
						return this.a.a();
					}
					return null;
				}
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000051FE File Offset: 0x000033FE
		internal bool j()
		{
			return this.n && this.E && this.HandlesTitleBar && !base.DesignMode && (this.m() == null || !this.m().IsMdiChild);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00005238 File Offset: 0x00003438
		internal bool k()
		{
			return this.q;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00005240 File Offset: 0x00003440
		internal void c(bool A_1)
		{
			if (A_1 != this.q)
			{
				this.q = A_1;
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005252 File Offset: 0x00003452
		internal bool l()
		{
			return this.a == null || this.a.b();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00005269 File Offset: 0x00003469
		internal Form m()
		{
			return this.a;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00005274 File Offset: 0x00003474
		internal void a(Form A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					foreach (object obj in this.a.Controls)
					{
						Control control = (Control)obj;
						if (control is MdiClient)
						{
							JNSI.b((MdiClient)control);
						}
					}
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
					this.a.MdiChildActivate -= this.e;
					this.a.ControlAdded -= this.b;
					this.a.ControlRemoved -= this.a;
					this.a.Activated -= this.c;
					this.a.Deactivate -= this.d;
					this.a.HandleCreated -= this.b;
					this.a.HandleDestroyed -= this.a;
					this.a.Resize -= this.g;
					this.a.a(IntPtr.Zero);
				}
				if (this.a != null)
				{
					if (this.a != null && this.a.IsHandleCreated)
					{
						JNSAU.b(this.m().Handle, global::a.a("ᒳᓊᓗᓞᓜᓈᒻᓒᓋᓋᓘᓗ"));
					}
					this.a.Dispose();
					this.a = null;
					if (this.a != null)
					{
						this.a.Width--;
						this.a.Width++;
					}
				}
				this.a = A_1;
				this.c(this.m() == base.Parent);
				if (this.a != null && this.k())
				{
					this.e(true);
					SecurityPermission securityPermission2 = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
					securityPermission2.Assert();
					try
					{
						Application.AddMessageFilter(this);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					if (!base.DesignMode)
					{
						foreach (object obj2 in this.a.Controls)
						{
							Control control2 = (Control)obj2;
							if (control2 is MdiClient)
							{
								JNSI.a((MdiClient)control2);
								break;
							}
						}
					}
					this.B();
					this.a.MdiChildActivate += this.e;
					this.a.ControlAdded += this.b;
					this.a.ControlRemoved += this.a;
					this.a.Activated += this.c;
					this.a.Deactivate += this.d;
					this.a.HandleCreated += this.b;
					this.a.HandleDestroyed += this.a;
					this.a.Resize += this.g;
					if (this.a is JNSS)
					{
						base.RecreateHandle();
					}
				}
				this.C();
				this.G();
				this.H();
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00005620 File Offset: 0x00003820
		internal bool n()
		{
			return this.m() != null && this.k() && this.m().WindowState == FormWindowState.Maximized;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00005644 File Offset: 0x00003844
		internal bool o()
		{
			Office2007ColorScheme office2007ColorScheme = this.a;
			if (office2007ColorScheme == Office2007ColorScheme.Default)
			{
				office2007ColorScheme = JNSDL.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (office2007ColorScheme == Office2007ColorScheme.Black)
			{
				return true;
			}
			if (office2007ColorScheme == Office2007ColorScheme.Custom)
			{
				Color defaultOffice2007CustomColor = this.a;
				if (defaultOffice2007CustomColor.IsEmpty)
				{
					defaultOffice2007CustomColor = VisualStyleManager.DefaultOffice2007CustomColor;
				}
				if (defaultOffice2007CustomColor.GetBrightness() <= 0.25f)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00005697 File Offset: 0x00003897
		internal bool p()
		{
			return base.DesignMode;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000569F File Offset: 0x0000389F
		internal Size q()
		{
			if (this.m() != base.Parent)
			{
				return Size.Empty;
			}
			return this.c;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000056BB File Offset: 0x000038BB
		internal void a(Size A_1)
		{
			this.c = A_1;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000107 RID: 263 RVA: 0x000056C4 File Offset: 0x000038C4
		// (set) Token: 0x06000108 RID: 264 RVA: 0x000056CC File Offset: 0x000038CC
		[Description("Specifies whether the glass effect for the Form's caption is enabled when the application is running under Windows Vista.")]
		[DefaultValue(true)]
		public bool EnableGlassEffect
		{
			get
			{
				return this.E;
			}
			set
			{
				if (this.E != value)
				{
					this.E = value;
					if (this.a != null && !base.DesignMode)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓒᓜᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓜᓎᓝᒉᓋᓎᓏᓘᓛᓎᒉᓝᓑᓎᒉᒻᓒᓋᓋᓘᓗᒉᓒᓜᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᒯᓘᓛᓖᒗ"));
					}
					if (this.a != null)
					{
						if (this.a != null && this.a.IsHandleCreated)
						{
							JNSAU.b(this.m().Handle, global::a.a("ᒳᓊᓗᓞᓜᓈᒻᓒᓋᓋᓘᓗ"));
						}
						this.a.Dispose();
						this.a = null;
					}
					if (this.a != null)
					{
						this.B();
					}
					if (this.a != null)
					{
						this.a.d();
					}
					this.C();
					this.G();
					this.H();
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00005789 File Offset: 0x00003989
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00005791 File Offset: 0x00003991
		[DefaultValue(null)]
		[Description("The ImageList to use when displaying commands as large icons.")]
		public ImageList LargeImageList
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
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600010B RID: 267 RVA: 0x000057A3 File Offset: 0x000039A3
		// (set) Token: 0x0600010C RID: 268 RVA: 0x000057C4 File Offset: 0x000039C4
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
					this.C();
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00005805 File Offset: 0x00003A05
		// (set) Token: 0x0600010E RID: 270 RVA: 0x0000580D File Offset: 0x00003A0D
		[Description("Specifies the minimum width of the tab pages.")]
		[DefaultValue(34)]
		public int TabMinWidth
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
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600010F RID: 271 RVA: 0x0000581F File Offset: 0x00003A1F
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00005827 File Offset: 0x00003A27
		[Description("Specifies the height of the tab strip")]
		[DefaultValue(-1)]
		public int TabStripHeight
		{
			get
			{
				return this.l;
			}
			set
			{
				if (this.l != value)
				{
					this.l = value;
					this.C();
					this.G();
					this.F();
					this.f(false);
					this.I();
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00005858 File Offset: 0x00003A58
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00005860 File Offset: 0x00003A60
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public RibbonTab SelectedTab
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value == null && this.r())
					{
						throw new ArgumentNullException();
					}
					TabCancelEventArgs tabCancelEventArgs = new TabCancelEventArgs(this.a, value);
					this.OnChangingSelectedTab(tabCancelEventArgs);
					if (tabCancelEventArgs.Cancel && this.a != null && value != null)
					{
						return;
					}
					if (this.a == null || value == null)
					{
						if (this.a != null)
						{
							this.a.b(false);
						}
						this.a = value;
						this.C();
					}
					if (this.a != null)
					{
						this.a.b(false);
					}
					this.a = value;
					this.f(false);
					if (this.a != null)
					{
						if (this.a != null)
						{
							this.a.b(true);
							this.a.a(this.a.e);
						}
						else
						{
							this.a.a(0);
						}
						this.a.a();
					}
					this.F();
					TabEventArgs tabEventArgs = new TabEventArgs(this.a, value);
					this.OnSelectedTabChanged(tabEventArgs);
				}
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00005968 File Offset: 0x00003B68
		internal bool r()
		{
			foreach (object obj in this.Tabs)
			{
				RibbonTab ribbonTab = (RibbonTab)obj;
				if (ribbonTab.Visible)
				{
					return true;
				}
			}
			foreach (RibbonContextualTab ribbonContextualTab in this.i())
			{
				if (ribbonContextualTab.Visible)
				{
					foreach (object obj2 in ribbonContextualTab.Tabs)
					{
						Ribbon ribbon = (Ribbon)obj2;
						if (ribbon.Visible)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00005A6C File Offset: 0x00003C6C
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00005A74 File Offset: 0x00003C74
		[Description("Indicates whether the shortcut of the command is displayed on its tooltip")]
		[Localizable(true)]
		[DefaultValue(false)]
		public bool ShowShortcutInToolTips
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00005A7D File Offset: 0x00003C7D
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00005A85 File Offset: 0x00003C85
		[DefaultValue(true)]
		public bool ShowQuickCustomizeMenu
		{
			get
			{
				return this.B;
			}
			set
			{
				this.B = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00005A8E File Offset: 0x00003C8E
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00005A96 File Offset: 0x00003C96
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
					this.ar();
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00005AB3 File Offset: 0x00003CB3
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00005ABB File Offset: 0x00003CBB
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
					this.ar();
				}
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00005AD3 File Offset: 0x00003CD3
		internal Rectangle s()
		{
			return this.a;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00005ADC File Offset: 0x00003CDC
		internal int t()
		{
			if (this.i <= 0)
			{
				return base.ClientRectangle.Width - 2;
			}
			return this.i;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00005B09 File Offset: 0x00003D09
		internal bool u()
		{
			return this.m;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00005B11 File Offset: 0x00003D11
		internal void d(bool A_1)
		{
			if (this.m != A_1)
			{
				this.m = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00005B29 File Offset: 0x00003D29
		internal int v()
		{
			return this.f;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00005B31 File Offset: 0x00003D31
		internal void a(int A_1)
		{
			this.f = A_1;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005B3A File Offset: 0x00003D3A
		internal int w()
		{
			return this.d;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005B42 File Offset: 0x00003D42
		internal object x()
		{
			return this.a;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005B4A File Offset: 0x00003D4A
		internal void a(object A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005B53 File Offset: 0x00003D53
		internal JNSD y()
		{
			return this.b;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00005B5B File Offset: 0x00003D5B
		internal void b(JNSD A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.Pushed = false;
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.Pushed = true;
				}
				base.Invalidate();
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00005B9B File Offset: 0x00003D9B
		internal JNSD z()
		{
			return this.a;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00005BA4 File Offset: 0x00003DA4
		internal void c(JNSD A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.b();
					this.a.Hot = false;
					if (this.a.a() is JNSP)
					{
						((JNSP)this.a.a()).InvokeMouseLeave();
					}
				}
				if (A_1 != null)
				{
					if (A_1.a() is JNSP)
					{
						((JNSP)A_1.a()).InvokeMouseEnter();
					}
					if (!A_1.Focusable)
					{
						A_1 = null;
					}
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Hot = true;
				}
				this.d(this.a);
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00005C55 File Offset: 0x00003E55
		internal int A()
		{
			if (this.a != null)
			{
				return this.a.a.Count;
			}
			return 0;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00005C71 File Offset: 0x00003E71
		public void UnmergeRibbon()
		{
			this.a(null);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00005C7A File Offset: 0x00003E7A
		public void MergeRibbon(Ribbon mergedRibbon)
		{
			this.a(mergedRibbon);
			this.G = false;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00005C8C File Offset: 0x00003E8C
		public RibbonTab GetTabAt(int x, int y)
		{
			if (this.a != null)
			{
				JNSAY jnsay = this.a.a(x, y);
				if (jnsay != null)
				{
					return jnsay.a();
				}
			}
			return null;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00005CBA File Offset: 0x00003EBA
		public RibbonTab GetTabAt(Point pt)
		{
			return this.GetTabAt(pt.X, pt.Y);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00005CD0 File Offset: 0x00003ED0
		public RibbonTab GetTabAt()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.GetTabAt(point.X, point.Y);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00005CFD File Offset: 0x00003EFD
		public CommandBase GetCommandAt(Point pt)
		{
			if (this.a != null)
			{
				return this.a.a(pt.X, pt.Y);
			}
			return null;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00005D22 File Offset: 0x00003F22
		public CommandBase GetCommandAt()
		{
			return this.GetCommandAt(base.PointToClient(Cursor.Position));
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00005D35 File Offset: 0x00003F35
		public CommandBase GetCommandAt(int x, int y)
		{
			if (this.a != null)
			{
				return this.a.a(x, y);
			}
			return null;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00005D50 File Offset: 0x00003F50
		public CommandCollection GetAllCommands()
		{
			Hashtable hashtable = new Hashtable();
			this.a(this.QuickAccessCommands, hashtable);
			this.a(this.QuickAccessCustomizeList, hashtable);
			this.a(this.ControlBoxMenu.LeftCommands, hashtable);
			this.a(this.ControlBoxMenu.RightCommands, hashtable);
			this.a(this.ControlBoxMenu.BottomCommands, hashtable);
			foreach (object obj in this.a)
			{
				RibbonTab ribbonTab = (RibbonTab)obj;
				this.a(ribbonTab.Groups, hashtable);
			}
			foreach (object obj2 in this.a)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)obj2;
				foreach (object obj3 in ribbonContextualTab.Tabs)
				{
					RibbonTab ribbonTab2 = (RibbonTab)obj3;
					this.a(ribbonTab2.Groups, hashtable);
				}
			}
			CommandCollection commandCollection = new CommandCollection(null, false);
			int num = 0;
			foreach (object obj4 in hashtable.Values)
			{
				CommandBase command = (CommandBase)obj4;
				commandCollection.Add(command);
				num++;
			}
			return commandCollection;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00005F10 File Offset: 0x00004110
		private void a(CommandCollection A_1, Hashtable A_2)
		{
			foreach (object obj in A_1)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (!A_2.ContainsKey(commandBase))
				{
					A_2.Add(commandBase, commandBase);
					if (commandBase is DropDownCommand)
					{
						this.a(((DropDownCommand)commandBase).Commands, A_2);
					}
					if (commandBase is Gallery)
					{
						this.a(((Gallery)commandBase).GalleryItems, A_2);
					}
					if (commandBase is CommandBox)
					{
						this.a(((CommandBox)commandBase).Commands, A_2);
					}
					if (commandBase is ButtonGroup)
					{
						this.a(((ButtonGroup)commandBase).Commands, A_2);
					}
				}
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00005FDC File Offset: 0x000041DC
		private void a(GalleryItemCollection A_1, Hashtable A_2)
		{
			foreach (object obj in A_1)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (!A_2.ContainsKey(commandBase))
				{
					A_2.Add(commandBase, commandBase);
				}
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000603C File Offset: 0x0000423C
		private void a(RibbonGroupCollection A_1, Hashtable A_2)
		{
			foreach (object obj in A_1)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)obj;
				if (!A_2.ContainsKey(ribbonGroup))
				{
					A_2.Add(ribbonGroup, ribbonGroup);
					this.a(ribbonGroup.Commands, A_2);
				}
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000060A8 File Offset: 0x000042A8
		internal Rectangle a(RibbonTab A_1)
		{
			if (!base.IsHandleCreated)
			{
				return Rectangle.Empty;
			}
			if (this.a)
			{
				this.E();
				this.D();
			}
			JNSAY jnsay = this.a.a(A_1);
			if (jnsay != null)
			{
				return jnsay.a;
			}
			return Rectangle.Empty;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000060F4 File Offset: 0x000042F4
		internal Rectangle a(CommandBase A_1)
		{
			JNSD jnsd = this.b(A_1);
			if (jnsd != null)
			{
				Rectangle result = jnsd.a;
				if (jnsd is JNSBT)
				{
					result.Inflate(0, -3);
				}
				return result;
			}
			return Rectangle.Empty;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000612C File Offset: 0x0000432C
		internal JNSD b(CommandBase A_1)
		{
			if (!base.IsHandleCreated)
			{
				return null;
			}
			if (this.a)
			{
				this.E();
			}
			if (this.b)
			{
				this.D();
			}
			JNSD jnsd = this.a.a(A_1);
			if (jnsd == null && this.d() != null)
			{
				jnsd = this.d().b(A_1);
			}
			return jnsd;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00006188 File Offset: 0x00004388
		internal void a(RibbonContextualTab A_1)
		{
			if (!A_1.Active && !base.DesignMode)
			{
				if (this.a.Contains(A_1))
				{
					this.a.Remove(A_1);
					this.a.b();
					this.a.c();
					this.f(false);
					if (A_1.Tabs.Contains(this.a))
					{
						this.Q();
					}
				}
			}
			else
			{
				if (!this.a.Contains(A_1))
				{
					this.a.Add(A_1);
				}
				this.a.b();
				if (this.a != null)
				{
					this.a.c();
				}
				if (this.a == null)
				{
					this.Q();
				}
				this.f(false);
				this.F();
			}
			if (this.a != null)
			{
				this.a.Refresh();
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00006264 File Offset: 0x00004464
		internal void a(RibbonContextualTab A_1, bool A_2)
		{
			if (A_2 && base.Container != null && A_1.Container == null)
			{
				if (A_1.Name != null && A_1.Name.Length > 0)
				{
					base.Container.Add(A_1, A_1.Name);
				}
				else
				{
					base.Container.Add(A_1);
				}
				if (A_1.Key.Length == 0)
				{
					A_1.Key = A_1.Name;
				}
			}
			A_1.m();
			if (!A_1.Active && !base.DesignMode)
			{
				if (this.m() != null)
				{
					if (A_1.Controls.Contains(this.m()))
					{
						A_1.Active = true;
						return;
					}
					for (Control control = this.m().ActiveControl; control != null; control = JNSDL.a(control))
					{
						if (A_1.Controls.Contains(control))
						{
							A_1.Active = true;
							return;
						}
					}
					return;
				}
			}
			else
			{
				this.a(A_1);
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00006344 File Offset: 0x00004544
		internal void b(RibbonContextualTab A_1, bool A_2)
		{
			if (A_2 && A_1.Container != null)
			{
				A_1.Container.Remove(A_1);
			}
			A_1.n();
			if (!A_1.e())
			{
				A_1.Active = false;
			}
			if (this.a.Contains(A_1))
			{
				this.a.Remove(A_1);
				this.a.b();
				this.a.c();
				this.f(false);
				if (A_1.Tabs.Contains(this.a))
				{
					this.Q();
				}
			}
			this.a.b();
			if (this.a != null)
			{
				this.a.c();
			}
			this.G();
			this.I();
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000063F8 File Offset: 0x000045F8
		internal bool b(RibbonContextualTab A_1)
		{
			if (base.ContainsFocus)
			{
				return true;
			}
			if (this.m() != null && !this.m().ContainsFocus)
			{
				return true;
			}
			foreach (object obj in A_1.Controls)
			{
				Control control = (Control)obj;
				if (control.ContainsFocus)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000647C File Offset: 0x0000467C
		internal HitTest a(int A_1, int A_2)
		{
			if (!this.b.IsEmpty && this.b.Contains(A_1, A_2))
			{
				return HitTest.ControlBoxButton;
			}
			if (this.a != null && this.a.a != null && this.a.a.a.Contains(A_1, A_2))
			{
				return HitTest.CustomizeButton;
			}
			HitTest hitTest = this.a.a(A_1, A_2);
			if (hitTest == HitTest.None)
			{
				hitTest = this.a.a(A_1, A_2);
			}
			return hitTest;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000064F8 File Offset: 0x000046F8
		private void B()
		{
			if (this.k() && this.Dock == DockStyle.Top && base.Location.Y == 0 && this.HandlesTitleBar && this.a.IsHandleCreated)
			{
				if (this.a != null)
				{
					JNSAU.a(this.m().Handle, global::a.a("ᒳᓊᓗᓞᓜᓈᒻᓒᓋᓋᓘᓗ"), new IntPtr(1));
				}
				if (this.j())
				{
					this.a = new JNSS(this.m(), this);
				}
				else
				{
					this.a = new JNSBK(this.m(), this);
				}
				this.K();
				if (this.a != null)
				{
					this.a.SetCaptionBounds(this.a.ClientRectangle);
					this.a.Refresh();
					this.H();
					return;
				}
				Rectangle a_ = new Rectangle(base.ClientRectangle.X, base.ClientRectangle.Y, base.ClientRectangle.Width, this.j);
				this.a.a(a_);
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000661B File Offset: 0x0000481B
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			this.C();
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000662A File Offset: 0x0000482A
		internal void C()
		{
			this.e(this.n());
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00006638 File Offset: 0x00004838
		internal void e(bool A_1)
		{
			if (this.J || this.H)
			{
				return;
			}
			try
			{
				if (this.h())
				{
					int num = SystemInformation.CaptionHeight;
					if (this.a != null && (this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.SizableToolWindow))
					{
						num = SystemInformation.ToolWindowCaptionHeight;
					}
					if (num < 26)
					{
						num = 26;
					}
					this.j = num;
					if (this.k() && this.HandlesTitleBar)
					{
						this.j += 4;
						if (this.j() && A_1)
						{
						}
					}
				}
				else
				{
					this.j = 0;
				}
				this.d = this.a.Height;
				if (this.Font.Height + 1 > this.d)
				{
					this.d = this.Font.Height + 1;
				}
				this.d += 6;
				if (this.l != -1)
				{
					this.e = this.l;
				}
				else
				{
					this.e = this.d + 2;
				}
				if (this.I)
				{
					this.e = 0;
				}
				if (this.m() != null && this.m().FormBorderStyle == FormBorderStyle.None)
				{
					this.j = 0;
				}
				this.h = this.Font.Height;
				if (this.h < 14)
				{
					this.h = 14;
				}
				if (!this.l)
				{
					int num2 = this.d * this.ItemRows + 1 + this.h + 4;
					if (this.a != null)
					{
						this.b = this.e + num2 + 7;
						this.a = new Rectangle(1, this.e + this.j, base.ClientRectangle.Width - 2, num2 + 7);
					}
					else
					{
						this.b = this.e;
						this.a = new Rectangle(1, this.e + this.j, 0, 0);
					}
				}
				else
				{
					this.b = this.e + 2;
					this.a = new Rectangle(1, this.e + this.j, 0, 0);
				}
				if (this.a != null && this.h())
				{
					Rectangle a_ = new Rectangle(base.ClientRectangle.X, base.ClientRectangle.Y, base.ClientRectangle.Width, this.j);
					if (this.j() && this.a != null)
					{
						a_.Width = this.v();
					}
					this.a.a(a_);
				}
				if (this.a == QuickAccessPosition.BelowRibbon)
				{
					int num3 = 26;
					this.b += num3;
					if (this.a == null)
					{
						this.a = new JNSCV(this);
					}
				}
				this.b += this.j;
				base.Height = this.b;
			}
			catch
			{
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00006928 File Offset: 0x00004B28
		internal Rectangle a(Graphics A_1, RibbonContextualTab A_2)
		{
			if (this.a != null)
			{
				if (this.a)
				{
					this.a(A_1, false);
					this.D();
				}
				return this.a.a(A_2);
			}
			return Rectangle.Empty;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000695C File Offset: 0x00004B5C
		private void a(Graphics A_1)
		{
			this.a.Width = this.t();
			if (this.a.Width > 0 && this.a.Height > 0)
			{
				this.b = false;
				if (!this.l)
				{
					this.a.a(A_1, this.a);
				}
				else
				{
					this.a.a(A_1, this.a.a);
				}
				if (this.a != null)
				{
					this.a(this, EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000069EC File Offset: 0x00004BEC
		private void a(Graphics A_1, bool A_2)
		{
			Rectangle empty = Rectangle.Empty;
			if (!this.I)
			{
				empty = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top + this.j, base.ClientRectangle.Width, this.e);
			}
			this.a = false;
			this.a.a(A_1, empty, this.f);
			if (this.SelectedTab == null)
			{
				this.a = new Rectangle(this.a.X, this.a.Top, 0, 0);
			}
			if (this.a != null && A_2)
			{
				this.a(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00006AA8 File Offset: 0x00004CA8
		private void D()
		{
			using (Graphics graphics = base.CreateGraphics())
			{
				this.a(graphics);
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006AE0 File Offset: 0x00004CE0
		private void E()
		{
			using (Graphics graphics = base.CreateGraphics())
			{
				this.a(graphics, true);
			}
			this.D();
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006B20 File Offset: 0x00004D20
		internal void a(CommandBase A_1, string A_2)
		{
			if (this.a.Contains(A_1))
			{
				if (this.a != null)
				{
					this.a.d();
				}
				if ((A_2 == global::a.a("ᒿᓒᓜᓒᓋᓕᓎ") || A_2 == global::a.a("ᒲᓝᓎᓖᒽᓢᓙᓎ")) && this.a != null)
				{
					this.a.b();
				}
			}
			if (this.d() != null)
			{
				this.d().a(A_1, false);
			}
			if ((A_2 == global::a.a("ᒿᓒᓜᓒᓋᓕᓎ") || A_2 == global::a.a("ᒮᓗᓊᓋᓕᓎᓍ") || A_2 == global::a.a("ᒬᓘᓗᓝᓛᓘᓕ") || A_2 == global::a.a("ᒲᓝᓎᓖᒽᓢᓙᓎ")) && this.a != null)
			{
				this.a.a();
			}
			this.b = true;
			base.Invalidate();
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00006C04 File Offset: 0x00004E04
		internal void f(bool A_1)
		{
			this.a = true;
			this.F();
			if (A_1 && this.a != null)
			{
				this.a.b();
			}
			base.Invalidate();
			if (this.j() && this.a != null)
			{
				this.I();
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00006C50 File Offset: 0x00004E50
		internal void F()
		{
			this.b = true;
			base.Invalidate();
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00006C5F File Offset: 0x00004E5F
		internal void G()
		{
			this.a = true;
			this.b = true;
			if (this.a != null)
			{
				this.a.b();
			}
			if (this.a != null)
			{
				this.a.a();
			}
			base.Invalidate(true);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00006C9C File Offset: 0x00004E9C
		internal void H()
		{
			if (this.a != null)
			{
				this.a.InvalidateNonClientArea();
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006CB1 File Offset: 0x00004EB1
		internal void I()
		{
			if (this.a != null && !this.H)
			{
				this.a.Refresh();
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00006CCE File Offset: 0x00004ECE
		internal bool J()
		{
			return this.a != null;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00006CDC File Offset: 0x00004EDC
		private void K()
		{
			IntPtr a_ = IntPtr.Zero;
			if (this.m() != null && this.m().IsHandleCreated)
			{
				a_ = this.m().Handle;
			}
			if (this.a != null)
			{
				if (this.h())
				{
					if (this.k() && this.HandlesTitleBar)
					{
						this.a.a(a_);
						return;
					}
					this.a.a(IntPtr.Zero);
					return;
				}
				else
				{
					this.a.a(a_);
				}
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00006D5C File Offset: 0x00004F5C
		internal void L()
		{
			bool flag = false;
			if (this.o)
			{
				if (this.j())
				{
					flag = true;
				}
				else if (!this.k() || !this.HandlesTitleBar)
				{
					flag = true;
				}
				else if (this.Dock != DockStyle.Top || base.Location.Y != 0)
				{
					flag = true;
				}
			}
			if (flag != this.F)
			{
				if (this.a == null)
				{
					this.B();
				}
				this.C();
				this.F();
				this.H();
			}
			this.K();
			if (this.a != null && flag)
			{
				Rectangle a_ = new Rectangle(base.ClientRectangle.X, base.ClientRectangle.Y, base.ClientRectangle.Width, this.j);
				this.a.a(a_);
			}
			this.F = flag;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00006E34 File Offset: 0x00005034
		internal void M()
		{
			base.Invalidate(true);
			if (this.a != null)
			{
				this.a.Invalidate();
			}
			if (this.d() != null)
			{
				this.d().z();
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00006E64 File Offset: 0x00005064
		internal void a(CommandBase A_1, CommandCollection A_2)
		{
			if (this.a == A_2)
			{
				CommandEventArgs commandEventArgs = new CommandEventArgs(A_1);
				this.OnQuickAccessCommandAdded(commandEventArgs);
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006E88 File Offset: 0x00005088
		internal void b(CommandBase A_1, CommandCollection A_2)
		{
			if (this.a == A_2)
			{
				CommandEventArgs commandEventArgs = new CommandEventArgs(A_1);
				this.OnQuickAccessCommandRemoved(commandEventArgs);
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006EAC File Offset: 0x000050AC
		internal void a(DropDownCommand A_1)
		{
			if (this.d() != null)
			{
				if (this.d().d() == A_1)
				{
					this.a(CommandCloseReason.CloseCalled);
					return;
				}
				this.d().a(A_1);
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006EDC File Offset: 0x000050DC
		internal void b(DropDownCommand A_1)
		{
			if (!A_1.Enabled || !A_1.Visible)
			{
				return;
			}
			JNSQ jnsq = A_1.j();
			while (jnsq != null)
			{
				if (jnsq is RibbonTab)
				{
					RibbonTab ribbonTab = (RibbonTab)jnsq;
					if (ribbonTab == this.SelectedTab)
					{
						break;
					}
					using (Graphics graphics = base.CreateGraphics())
					{
						this.SelectedTab = ribbonTab;
						this.a(graphics);
						break;
					}
				}
				if (jnsq is RibbonGroup)
				{
					if (this.a != null)
					{
						JNSCE jnsce = this.a.a(jnsq as RibbonGroup);
						if (jnsce == null)
						{
							jnsce = this.a.a(A_1);
						}
						if (jnsce != null && jnsce.a)
						{
							this.a = A_1;
							if (jnsce.b() && this.d() != null)
							{
								this.d().DropCommand(this.a);
							}
							else
							{
								jnsce.d();
							}
							this.a = null;
							return;
						}
						if (jnsce != null)
						{
							jnsq = jnsce.a().j();
						}
						else
						{
							jnsq = ((CommandBase)jnsq).j();
						}
					}
					else
					{
						jnsq = ((CommandBase)jnsq).j();
					}
				}
				else
				{
					if (!(jnsq is CommandBase))
					{
						break;
					}
					jnsq = ((CommandBase)jnsq).j();
				}
			}
			if (A_1.j() is DropDownCommand)
			{
				if (this.d() != null && this.d().d() == A_1.j())
				{
					this.d().DropCommand(A_1);
					return;
				}
				if (this.a == null)
				{
					this.a = A_1;
				}
				this.b(A_1.j() as DropDownCommand);
				this.a = null;
				return;
			}
			else
			{
				if (jnsq == this)
				{
					bool flag = false;
					if (this.ControlBoxMenu.LeftCommands.Contains(A_1) || this.ControlBoxMenu.RightCommands.Contains(A_1) || this.ControlBoxMenu.BottomCommands.Contains(A_1))
					{
						flag = true;
					}
					if (flag)
					{
						if (this.d() != null)
						{
							this.d().DropCommand(A_1);
							return;
						}
						if (this.a != null)
						{
							if (this.a == null)
							{
								this.a = A_1;
							}
							this.ah();
							this.a = null;
						}
					}
					return;
				}
				foreach (JNSCE jnsce2 in this.a.a)
				{
					foreach (JNSD jnsd in jnsce2.a)
					{
						if (jnsd.a() == A_1)
						{
							if (jnsd is JNSJ)
							{
								((JNSJ)jnsd).DropDown(true);
								break;
							}
							break;
						}
					}
				}
				return;
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00007198 File Offset: 0x00005398
		protected override void OnLeave(EventArgs e)
		{
			if (this.a.Count > 0)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					RibbonContextualTab ribbonContextualTab = this.a[i];
					if (ribbonContextualTab.Controls.Contains(this.m()))
					{
						ribbonContextualTab.Active = true;
					}
					else
					{
						for (Control control = this.m().ActiveControl; control != null; control = JNSDL.a(control))
						{
							if (ribbonContextualTab.Controls.Contains(control))
							{
								ribbonContextualTab.Active = true;
								break;
							}
						}
						if (ribbonContextualTab.Controls.Count > 0)
						{
							ribbonContextualTab.Active = false;
							i--;
						}
					}
				}
			}
			base.OnLeave(e);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00007247 File Offset: 0x00005447
		protected override void OnPaintBackground(PaintEventArgs pevent)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000724C File Offset: 0x0000544C
		protected override void OnPaint(PaintEventArgs e)
		{
			long num = DateTime.Now.Ticks;
			if (!this.A || this.a == null)
			{
				if (this.a == null)
				{
					this.at();
				}
				this.a(base.ClientRectangle);
			}
			if (this.A)
			{
				this.a.Render(e.Graphics);
			}
			num = DateTime.Now.Ticks - num;
			base.OnPaint(e);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000072C4 File Offset: 0x000054C4
		private void a(Graphics A_1, Rectangle A_2)
		{
			if (this.a == null)
			{
				this.a(JNSDL.a(this));
			}
			if (this.a)
			{
				this.a(A_1, true);
				this.a(A_1);
				if (this.QuickAccessPosition == QuickAccessPosition.BelowRibbon && this.a != null)
				{
					this.a.ComputeLayout(A_1, this.s().X, this.s().Bottom);
					while (this.a.a > this.s().Width)
					{
						if (!this.a.a())
						{
							break;
						}
						this.a.Shrink(A_1);
						if (this.a.a <= 0)
						{
							break;
						}
					}
				}
			}
			else if (this.b)
			{
				this.a(A_1);
				if (this.QuickAccessPosition == QuickAccessPosition.BelowRibbon && this.a != null)
				{
					this.a.ComputeLayout(A_1, this.s().X, this.s().Bottom);
					while (this.a.a > this.s().Width && this.a.a())
					{
						this.a.Shrink(A_1);
						if (this.a.a <= 0)
						{
							break;
						}
					}
				}
			}
			if (this.a.Width > 0 && this.a.Height > 0)
			{
				Rectangle rect = new Rectangle(0, this.e + this.j, base.ClientRectangle.Width, base.ClientRectangle.Height - this.e - this.j);
				if (rect.Height <= 0 || rect.Width <= 0)
				{
					goto IL_224;
				}
				using (Brush brush = new LinearGradientBrush(rect, this.a.x, this.a.w, LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush, rect);
					goto IL_224;
				}
			}
			using (Brush brush2 = new SolidBrush(this.a.x))
			{
				A_1.FillRectangle(brush2, base.ClientRectangle);
			}
			IL_224:
			if (this.h() && (!this.j() || this.a.a() == IntPtr.Zero))
			{
				this.a.a(A_1, true);
			}
			if (!this.l)
			{
				this.a.b(A_1, A_2);
			}
			if (this.QuickAccessPosition == QuickAccessPosition.BelowRibbon)
			{
				this.a.OnPaint(A_1, this.a, A_2);
			}
			this.a.a(A_1, A_2);
			this.b(A_1);
			if (this.l)
			{
				Pen pen = new Pen(this.a.B);
				Pen pen2 = new Pen(Color.FromArgb(120, SystemColors.Control));
				A_1.DrawLine(pen, base.ClientRectangle.X, base.ClientRectangle.Bottom - 2, base.ClientRectangle.Right - 1, base.ClientRectangle.Bottom - 2);
				A_1.DrawLine(pen2, base.ClientRectangle.X, base.ClientRectangle.Bottom - 1, base.ClientRectangle.Right - 1, base.ClientRectangle.Bottom - 1);
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000764C File Offset: 0x0000584C
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.b != base.Height)
			{
				this.C();
			}
			if (this.h() && (!this.j() || !this.k() || !this.HandlesTitleBar))
			{
				Rectangle a_ = new Rectangle(base.ClientRectangle.X, base.ClientRectangle.Y, base.ClientRectangle.Width, this.j);
				this.a.a(a_);
			}
			this.a.d();
			this.f(false);
			if (this.a != null && !this.a.a.IsEmpty && base.IsHandleCreated)
			{
				if (this.a.a() != 0)
				{
					this.i = base.ClientRectangle.Width - 2;
					this.F();
				}
				else
				{
					this.i = base.ClientRectangle.Width - 2;
					this.F();
				}
			}
			else
			{
				this.i = base.ClientRectangle.Width - 2;
				this.F();
			}
			if (base.Parent != null)
			{
				if (this.j() && this.k())
				{
					Rectangle clientRectangle = base.ClientRectangle;
					clientRectangle.Y += this.j;
					clientRectangle.Height -= this.j;
					Region region = new Region(clientRectangle);
					base.Region = region;
					if (!this.Minimized)
					{
						Region region2 = new Region(clientRectangle);
						this.m().Invalidate(region2);
						return;
					}
				}
				else
				{
					base.Region = null;
				}
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00007808 File Offset: 0x00005A08
		internal void N()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Y += this.j;
			clientRectangle.Height -= this.j;
			Region region = new Region(clientRectangle);
			base.Region = region;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00007852 File Offset: 0x00005A52
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.C();
			this.F();
			this.f(false);
			if (this.a != null)
			{
				this.a.Font = this.Font;
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00007887 File Offset: 0x00005A87
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			this.a(JNSDL.a(this));
			this.c(base.Parent == this.m());
			this.L();
			this.C();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000078BC File Offset: 0x00005ABC
		protected override void OnLocationChanged(EventArgs e)
		{
			base.OnLocationChanged(e);
			this.L();
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000078CC File Offset: 0x00005ACC
		protected override void OnDoubleClick(EventArgs e)
		{
			base.OnDoubleClick(e);
			if (this.a != null && this.a != null && this.x && this.ControlBoxDoubleClickAction == ControlBoxDoubleClickAction.CloseForm)
			{
				Point pt = base.PointToClient(Cursor.Position);
				if (this.b.Contains(pt))
				{
					this.a.Close();
					return;
				}
			}
			if (this.a != null)
			{
				Point point = base.PointToClient(Cursor.Position);
				JNSAY jnsay = this.a.a(point.X, point.Y);
				if (jnsay != null && jnsay.a() != null)
				{
					if (!this.Minimized && this.w)
					{
						this.Minimized = true;
						return;
					}
					if (this.Minimized)
					{
						this.Minimized = false;
						this.a(null);
					}
				}
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000798D File Offset: 0x00005B8D
		protected override void OnClick(EventArgs e)
		{
			if (this.w)
			{
				base.OnClick(e);
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000079A0 File Offset: 0x00005BA0
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 132 && this.a != null && this.a != null && !this.j() && this.ShowCaptionBar)
			{
				Point point = new Point(m.LParam.ToInt32());
				Point pt = base.PointToClient(point);
				if (this.a != null && this.a.FormBorderStyle != FormBorderStyle.None && this.a.a().Contains(pt))
				{
					m.Result = (IntPtr)(-1L);
					return;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00007A38 File Offset: 0x00005C38
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.d(null);
			if (e.Button == MouseButtons.Left)
			{
				if (base.ContainsFocus && this.m() != null)
				{
					this.m().ActiveControl = null;
				}
				if (this.h() && this.a.d(new Point(e.X, e.Y)))
				{
					return;
				}
				if (this.b.Contains(e.X, e.Y))
				{
					this.ah();
					return;
				}
			}
			base.OnMouseDown(e);
			if (this.a.a(e))
			{
				return;
			}
			if (this.a == QuickAccessPosition.BelowRibbon && this.a != null && this.a.a(new Point(e.X, e.Y), e.Button))
			{
				return;
			}
			this.a.b(e);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00007B18 File Offset: 0x00005D18
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.h() && this.a.a(new Point(e.X, e.Y), e.Button))
			{
				this.b(null);
				return;
			}
			if (this.a == QuickAccessPosition.BelowRibbon && this.a != null && this.a.b(new Point(e.X, e.Y), e.Button))
			{
				return;
			}
			if (this.a != null && this.a.b(e))
			{
				this.b(null);
			}
			if (this.a != null && this.a.a(e))
			{
				this.b(null);
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00007BD0 File Offset: 0x00005DD0
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.m() == null || (!this.m().ContainsFocus && !this.m().IsMdiChild))
			{
				base.OnMouseMove(e);
				return;
			}
			if (this.h())
			{
				if (this.a.a(new Point(e.X, e.Y)))
				{
					this.a.a(null);
					this.a.a(null);
					return;
				}
			}
			else
			{
				if (this.b.Contains(e.X, e.Y))
				{
					this.a.a(this.a);
					return;
				}
				this.a.a(null);
			}
			base.OnMouseMove(e);
			if (this.a.c(e))
			{
				this.a.a(null);
				this.a.a(null);
				return;
			}
			if (this.a == QuickAccessPosition.BelowRibbon && this.a != null && this.a.a(new Point(e.X, e.Y)))
			{
				return;
			}
			if (!this.l || this.u())
			{
				this.a.c(e);
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00007CF8 File Offset: 0x00005EF8
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			if (this.h())
			{
				this.a.e();
			}
			this.a.g();
			this.a.g();
			if (this.a != null)
			{
				this.a.a(null);
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00007D4C File Offset: 0x00005F4C
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (!this.u)
			{
				this.P();
			}
			if (this.a != null)
			{
				this.a.c();
			}
			if (this.a != null && !this.j() && this.m() != null)
			{
				this.m().Width++;
				this.m().Width--;
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00007DBF File Offset: 0x00005FBF
		protected override void SetVisibleCore(bool value)
		{
			if (!this.u)
			{
				this.v = value;
			}
			base.SetVisibleCore(value);
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000167 RID: 359 RVA: 0x00007DD7 File Offset: 0x00005FD7
		// (remove) Token: 0x06000168 RID: 360 RVA: 0x00007DEA File Offset: 0x00005FEA
		[Description("Occurs when the drop-down window of one of the commands is about to be closed.")]
		public event DropDownClosingEventHandler CommandDropDownClosing
		{
			add
			{
				base.Events.AddHandler(Ribbon.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.c, value);
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00007E00 File Offset: 0x00006000
		protected virtual void OnCommandDropDownClosing(DropDownClosingEventArgs e)
		{
			DropDownClosingEventHandler dropDownClosingEventHandler = base.Events[Ribbon.c] as DropDownClosingEventHandler;
			if (dropDownClosingEventHandler != null)
			{
				dropDownClosingEventHandler(this, e);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600016A RID: 362 RVA: 0x00007E2E File Offset: 0x0000602E
		// (remove) Token: 0x0600016B RID: 363 RVA: 0x00007E41 File Offset: 0x00006041
		[Description("Occurs when the drop-down window of one of the commands is closed.")]
		public event CommandEventHandler CommandDropDownClosed
		{
			add
			{
				base.Events.AddHandler(Ribbon.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.d, value);
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00007E54 File Offset: 0x00006054
		protected virtual void OnCommandDropDownClosed(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[Ribbon.d] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600016D RID: 365 RVA: 0x00007E82 File Offset: 0x00006082
		// (remove) Token: 0x0600016E RID: 366 RVA: 0x00007E95 File Offset: 0x00006095
		[Description("Occurs when the drop-down window of one of the commands is opening.")]
		public event CommandCancelEventHandler CommandDropDownOpening
		{
			add
			{
				base.Events.AddHandler(Ribbon.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.e, value);
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00007EA8 File Offset: 0x000060A8
		protected virtual void OnCommandDropDownOpening(CommandCancelEventArgs e)
		{
			CommandCancelEventHandler commandCancelEventHandler = base.Events[Ribbon.e] as CommandCancelEventHandler;
			if (commandCancelEventHandler != null)
			{
				commandCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000170 RID: 368 RVA: 0x00007ED6 File Offset: 0x000060D6
		// (remove) Token: 0x06000171 RID: 369 RVA: 0x00007EE9 File Offset: 0x000060E9
		[Description("Occurs when the drop-down window of one of the commands is opened.")]
		public event CommandEventHandler CommandDropDownOpened
		{
			add
			{
				base.Events.AddHandler(Ribbon.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.f, value);
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00007EFC File Offset: 0x000060FC
		protected virtual void OnCommandDropDownOpened(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[Ribbon.f] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000173 RID: 371 RVA: 0x00007F2A File Offset: 0x0000612A
		// (remove) Token: 0x06000174 RID: 372 RVA: 0x00007F3D File Offset: 0x0000613D
		[Description("Occurs when the user clicks on a Command.")]
		public event CommandEventHandler CommandClick
		{
			add
			{
				base.Events.AddHandler(Ribbon.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.g, value);
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00007F50 File Offset: 0x00006150
		protected virtual void OnCommandClick(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[Ribbon.g] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000176 RID: 374 RVA: 0x00007F7E File Offset: 0x0000617E
		// (remove) Token: 0x06000177 RID: 375 RVA: 0x00007F91 File Offset: 0x00006191
		[Description("Occurs when a Command is added to the QuickAccesssCommands collection. .")]
		public event CommandEventHandler QuickAccessCommandAdded
		{
			add
			{
				base.Events.AddHandler(Ribbon.h, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.h, value);
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00007FA4 File Offset: 0x000061A4
		protected virtual void OnQuickAccessCommandAdded(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[Ribbon.h] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000179 RID: 377 RVA: 0x00007FD2 File Offset: 0x000061D2
		// (remove) Token: 0x0600017A RID: 378 RVA: 0x00007FE5 File Offset: 0x000061E5
		[Description("Occurs when a Command is removed from the QuickAccesssCommands collection. .")]
		public event CommandEventHandler QuickAccessCommandRemoved
		{
			add
			{
				base.Events.AddHandler(Ribbon.i, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.i, value);
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00007FF8 File Offset: 0x000061F8
		protected virtual void OnQuickAccessCommandRemoved(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[Ribbon.i] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600017C RID: 380 RVA: 0x00008026 File Offset: 0x00006226
		// (remove) Token: 0x0600017D RID: 381 RVA: 0x00008039 File Offset: 0x00006239
		[Description("Occurs when a command in the CustomizeMenu is clicked.")]
		public event CustomizeCommandClickEventHandler CustomizeCommandClick
		{
			add
			{
				base.Events.AddHandler(Ribbon.j, value);
			}
			remove
			{
				base.Events.AddHandler(Ribbon.j, value);
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000804C File Offset: 0x0000624C
		protected virtual void OnCustomizeCommandClick(CustomizeCommandClickEventArgs e)
		{
			CustomizeCommandClickEventHandler customizeCommandClickEventHandler = base.Events[Ribbon.j] as CustomizeCommandClickEventHandler;
			if (customizeCommandClickEventHandler != null)
			{
				customizeCommandClickEventHandler(this, e);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600017F RID: 383 RVA: 0x0000807A File Offset: 0x0000627A
		// (remove) Token: 0x06000180 RID: 384 RVA: 0x0000808D File Offset: 0x0000628D
		[Description("Occurs after a layout is loaded.")]
		public event EventHandler LayoutLoad
		{
			add
			{
				base.Events.AddHandler(Ribbon.k, value);
			}
			remove
			{
				base.Events.AddHandler(Ribbon.k, value);
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000080A0 File Offset: 0x000062A0
		protected virtual void OnLayoutLoad(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Ribbon.k] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000182 RID: 386 RVA: 0x000080CE File Offset: 0x000062CE
		// (remove) Token: 0x06000183 RID: 387 RVA: 0x000080E1 File Offset: 0x000062E1
		[Description("Occurs after the CurrentLayout property has changed.")]
		public event EventHandler CurrentLayoutChanged
		{
			add
			{
				base.Events.AddHandler(Ribbon.l, value);
			}
			remove
			{
				base.Events.AddHandler(Ribbon.l, value);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000080F4 File Offset: 0x000062F4
		protected virtual void OnCurrentLayoutChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Ribbon.l] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000185 RID: 389 RVA: 0x00008122 File Offset: 0x00006322
		// (remove) Token: 0x06000186 RID: 390 RVA: 0x00008135 File Offset: 0x00006335
		[Description("Occurs before the CurrentLayout property has changed")]
		public event CancelEventHandler CurrentLayoutChanging
		{
			add
			{
				base.Events.AddHandler(Ribbon.m, value);
			}
			remove
			{
				base.Events.AddHandler(Ribbon.m, value);
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00008148 File Offset: 0x00006348
		protected virtual void OnCurrentLayoutChanging(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[Ribbon.m] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000188 RID: 392 RVA: 0x00008176 File Offset: 0x00006376
		// (remove) Token: 0x06000189 RID: 393 RVA: 0x00008189 File Offset: 0x00006389
		[Description("Event fired when the SelectedTab property has changed.")]
		public event TabEventHandler SelectedTabChanged
		{
			add
			{
				base.Events.AddHandler(Ribbon.n, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.n, value);
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000819C File Offset: 0x0000639C
		protected virtual void OnSelectedTabChanged(TabEventArgs e)
		{
			TabEventHandler tabEventHandler = base.Events[Ribbon.n] as TabEventHandler;
			if (tabEventHandler != null)
			{
				tabEventHandler(this, e);
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600018B RID: 395 RVA: 0x000081CA File Offset: 0x000063CA
		// (remove) Token: 0x0600018C RID: 396 RVA: 0x000081DD File Offset: 0x000063DD
		[Description("Event fired when a new RibbonTab is about to be selected")]
		public event TabCancelEventHandler ChangingSelectedTab
		{
			add
			{
				base.Events.AddHandler(Ribbon.o, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.o, value);
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000081F0 File Offset: 0x000063F0
		protected virtual void OnChangingSelectedTab(TabCancelEventArgs e)
		{
			TabCancelEventHandler tabCancelEventHandler = base.Events[Ribbon.o] as TabCancelEventHandler;
			if (tabCancelEventHandler != null)
			{
				tabCancelEventHandler(this, e);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x0600018E RID: 398 RVA: 0x0000821E File Offset: 0x0000641E
		// (remove) Token: 0x0600018F RID: 399 RVA: 0x00008231 File Offset: 0x00006431
		[Description("Event fired when the Minimized property has changed.")]
		public event EventHandler MinimizedChanged
		{
			add
			{
				base.Events.AddHandler(Ribbon.p, value);
			}
			remove
			{
				base.Events.AddHandler(Ribbon.p, value);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00008244 File Offset: 0x00006444
		protected virtual void OnMinimizedChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Ribbon.p] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000191 RID: 401 RVA: 0x00008272 File Offset: 0x00006472
		// (remove) Token: 0x06000192 RID: 402 RVA: 0x00008285 File Offset: 0x00006485
		[Description("Event fired when the ControlBox menu is about to be opened.")]
		public event CancelEventHandler ControlBoxOpening
		{
			add
			{
				base.Events.AddHandler(Ribbon.q, value);
			}
			remove
			{
				base.Events.AddHandler(Ribbon.q, value);
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00008298 File Offset: 0x00006498
		protected virtual void OnControlBoxOpening(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[Ribbon.q] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000194 RID: 404 RVA: 0x000082C6 File Offset: 0x000064C6
		// (remove) Token: 0x06000195 RID: 405 RVA: 0x000082D9 File Offset: 0x000064D9
		[Description("Occurs when the ControlBoxMenu is opened.")]
		public event EventHandler ControlBoxOpened
		{
			add
			{
				base.Events.AddHandler(Ribbon.r, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.r, value);
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000082EC File Offset: 0x000064EC
		protected virtual void OnControlBoxOpened(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Ribbon.r] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000197 RID: 407 RVA: 0x0000831A File Offset: 0x0000651A
		// (remove) Token: 0x06000198 RID: 408 RVA: 0x0000832D File Offset: 0x0000652D
		[Description("Occurs when the ControlBox menu is about to be closed.")]
		public event CancelEventHandler ControlBoxClosing
		{
			add
			{
				base.Events.AddHandler(Ribbon.s, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.s, value);
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00008340 File Offset: 0x00006540
		protected virtual void OnControlBoxClosing(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[Ribbon.s] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x0600019A RID: 410 RVA: 0x0000836E File Offset: 0x0000656E
		// (remove) Token: 0x0600019B RID: 411 RVA: 0x00008381 File Offset: 0x00006581
		[Description("Occurs when the ControlBox menu is closed.")]
		public event EventHandler ControlBoxClosed
		{
			add
			{
				base.Events.AddHandler(Ribbon.t, value);
			}
			remove
			{
				base.Events.RemoveHandler(Ribbon.t, value);
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00008394 File Offset: 0x00006594
		protected virtual void OnControlBoxClosed(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Ribbon.t] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000083C2 File Offset: 0x000065C2
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x000083DB File Offset: 0x000065DB
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x000083F4 File Offset: 0x000065F4
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000840D File Offset: 0x0000660D
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00008426 File Offset: 0x00006626
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void e(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Combine(this.c, A_1);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000843F File Offset: 0x0000663F
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void f(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Remove(this.c, A_1);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00008458 File Offset: 0x00006658
		private void O()
		{
			if (Environment.OSVersion.Version.Major >= 6)
			{
				bool flag = false;
				JNSAU.a(ref flag);
				if (flag && !base.DesignMode)
				{
					this.n = true;
				}
				else
				{
					this.n = false;
				}
			}
			else
			{
				this.n = false;
			}
			this.a = new JanusSuperTip();
			this.a.Font = this.Font;
			this.c = global::a.a("");
			this.b = global::a.a("");
			this.d = Size.Empty;
			this.v = true;
			this.a = new BuiltInTextList(this);
			this.k = 9000;
			this.a = new CommandCollection(this, true);
			this.b = new CommandCollection(this, true);
			this.a = new ControlBoxMenu(this);
			this.a = new RibbonTabCollection(this);
			this.a = new RibbonContextualTabCollection(this);
			this.a = new RibbonLayoutCollection(this);
			this.a = Office2007ColorScheme.Default;
			this.a = Color.Empty;
			this.ar();
			this.a = 3;
			this.a = new Size(16, 16);
			this.b = new Size(32, 32);
			this.c = new Size(4, 4);
			this.a = true;
			this.b = true;
			this.a = new JNSW(this);
			this.a = new JNSCM(this, this);
			this.a = new JNSCP(this);
			this.a = new List<RibbonContextualTab>();
			this.x = true;
			this.j = 0;
			this.c = 34;
			this.l = -1;
			this.g = true;
			this.g = 210;
			this.c = true;
			this.j = true;
			this.o = true;
			this.p = true;
			this.B = true;
			this.a = ControlBoxDoubleClickAction.CloseForm;
			VisualStyleManager.Office2007DefaultChanged += this.f;
			this.C();
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000864B File Offset: 0x0000684B
		[Description("Represents the JanusSuperTip component to show the supertip settings of the commands")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public JanusSuperTip SuperTipComponent
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00008653 File Offset: 0x00006853
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				JNSAU.b(this.m().Handle, global::a.a("ᒳᓊᓗᓞᓜᓈᒻᓒᓋᓋᓘᓗ"));
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00008678 File Offset: 0x00006878
		private void b(object A_1, EventArgs A_2)
		{
			this.K();
			if (this.a != null)
			{
				JNSAU.b(this.m().Handle, global::a.a("ᒳᓊᓗᓞᓜᓈᒻᓒᓋᓋᓘᓗ"));
				this.a.Dispose();
				this.a = null;
			}
			this.B();
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000086C6 File Offset: 0x000068C6
		private void c(object A_1, EventArgs A_2)
		{
			if (this.d() == null)
			{
				this.a(false);
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000086D7 File Offset: 0x000068D7
		private void d(object A_1, EventArgs A_2)
		{
			this.ae();
			if (this.d() == null)
			{
				this.a(false);
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000086F0 File Offset: 0x000068F0
		private void e(object A_1, EventArgs A_2)
		{
			if (!this.k())
			{
				return;
			}
			this.an();
			if (this.m().IsMdiContainer)
			{
				if (this.b != null && this.AllowMerge)
				{
					Ribbon ribbon = this.b(this.b);
					if (ribbon != null && ribbon.AllowMerge)
					{
						this.a(ribbon);
						this.G = true;
						this.G();
						return;
					}
				}
				if (this.AllowMerge && this.G)
				{
					this.a(null);
				}
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000876D File Offset: 0x0000696D
		private void f(object A_1, EventArgs A_2)
		{
			this.ar();
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00008778 File Offset: 0x00006978
		private void a(object A_1, ComponentRenameEventArgs A_2)
		{
			if (A_2.Component is CommandBase)
			{
				CommandBase commandBase = (CommandBase)A_2.Component;
				if (commandBase.Ribbon == this)
				{
					commandBase.f();
					return;
				}
			}
			else if (A_2.Component is RibbonTab)
			{
				RibbonTab ribbonTab = (RibbonTab)A_2.Component;
				if (ribbonTab.Ribbon == this)
				{
					ribbonTab.h();
					return;
				}
			}
			else if (A_2.Component is RibbonContextualTab)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)A_2.Component;
				if (ribbonContextualTab.Ribbon == this)
				{
					ribbonContextualTab.j();
				}
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000087FF File Offset: 0x000069FF
		private void a(object A_1, ControlEventArgs A_2)
		{
			if (A_2.Control is MdiClient)
			{
				JNSI.b((MdiClient)A_2.Control);
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000881E File Offset: 0x00006A1E
		private void b(object A_1, ControlEventArgs A_2)
		{
			if (!base.DesignMode && this.m().IsHandleCreated && A_2.Control is MdiClient && this.k())
			{
				JNSI.a((MdiClient)A_2.Control);
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000885A File Offset: 0x00006A5A
		private void g(object A_1, EventArgs A_2)
		{
			this.P();
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00008864 File Offset: 0x00006A64
		private void P()
		{
			this.u = true;
			if (base.DesignMode)
			{
				return;
			}
			if (this.m() != null && this.m().Visible && this.m().WindowState != FormWindowState.Minimized)
			{
				if (this.MinimumFormSize.Width > 0 && this.MinimumFormSize.Width >= this.m().Width)
				{
					base.Visible = false;
					return;
				}
				if (this.MinimumFormSize.Height > 0 && this.MinimumFormSize.Height >= this.m().Height)
				{
					base.Visible = false;
					return;
				}
				base.Visible = this.v;
			}
			this.u = false;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00008928 File Offset: 0x00006B28
		private void a(object A_1, CommandEventArgs A_2)
		{
			if (this.a != null && this.a != A_2.Command)
			{
				this.d().DropCommand(this.a);
				this.a = null;
				return;
			}
			if (this.f)
			{
				this.Z();
				this.f = false;
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000897C File Offset: 0x00006B7C
		private void h(object A_1, EventArgs A_2)
		{
			if (this.i > base.ClientRectangle.Width - 2)
			{
				this.i -= 10;
				if (this.i + this.a.a() < base.ClientRectangle.Width - 2)
				{
					this.i = base.ClientRectangle.Width - 2;
					this.af();
				}
			}
			else
			{
				this.i += 10;
				if (this.i + this.a.a() > base.ClientRectangle.Width - 2)
				{
					this.i = base.ClientRectangle.Width - 2;
					this.af();
				}
			}
			this.F();
			base.Update();
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00008A4E File Offset: 0x00006C4E
		private void i(object A_1, EventArgs A_2)
		{
			this.ae();
			if (!this.f())
			{
				this.a(true);
				this.y = true;
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00008A6C File Offset: 0x00006C6C
		private void b(int A_1)
		{
			if (base.Created && base.ClientRectangle.Width > 0 && base.ClientRectangle.Height > 0)
			{
				if (A_1 < 0)
				{
					this.a.e(false);
					return;
				}
				if (A_1 > 0)
				{
					this.a.f(false);
				}
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00008AC4 File Offset: 0x00006CC4
		private void Q()
		{
			if (this.Tabs.Count > 0)
			{
				int num = 0;
				if (this.a != null)
				{
					num = this.SelectedTab.b();
				}
				for (int i = num; i < this.a.Count; i++)
				{
					RibbonTab ribbonTab = this.a[i];
					if (ribbonTab.Visible)
					{
						this.SelectedTab = ribbonTab;
						return;
					}
				}
				for (int j = 0; j < this.a.Count; j++)
				{
					RibbonTab ribbonTab2 = this.a[j];
					if (ribbonTab2.Visible)
					{
						this.SelectedTab = ribbonTab2;
						return;
					}
				}
				return;
			}
			if (this.a != null && this.a.Count > 0)
			{
				foreach (RibbonContextualTab ribbonContextualTab in this.a)
				{
					foreach (object obj in ribbonContextualTab.Tabs)
					{
						RibbonTab ribbonTab3 = (RibbonTab)obj;
						if (ribbonTab3.Visible)
						{
							this.SelectedTab = ribbonTab3;
							return;
						}
					}
				}
				this.SelectedTab = null;
				return;
			}
			this.SelectedTab = null;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00008C2C File Offset: 0x00006E2C
		private int a(IntPtr A_1)
		{
			int num = (int)A_1;
			if ((Control.ModifierKeys & Keys.Alt) != Keys.Alt)
			{
				if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
				{
					num += 65536;
				}
				if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
				{
					num += 131072;
				}
			}
			return num;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00008C88 File Offset: 0x00006E88
		private void R()
		{
			this.ab();
			this.a = null;
			this.a = global::a.a("");
			if (this.a != null && this.a.a(this.e()))
			{
				((JNSAF)this.a).MoveDown(this.e());
				return;
			}
			this.a.c(this.e());
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00008CF4 File Offset: 0x00006EF4
		private void S()
		{
			this.ab();
			this.a = null;
			this.a = global::a.a("");
			if (this.a != null && this.a.a(this.e()))
			{
				((JNSAF)this.a).MoveUp(this.e());
				return;
			}
			if (this.e() is JNSAY)
			{
				if (this.a == QuickAccessPosition.AboveRibbon && this.a != null)
				{
					this.a.a(this.e().a.X + this.e().a.Width / 2);
					return;
				}
			}
			else if (!this.a.c(this.e()))
			{
				this.a(this.a.a(this.SelectedTab));
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00008DC8 File Offset: 0x00006FC8
		private void T()
		{
			this.ab();
			this.a = null;
			this.a = global::a.a("");
			if (this.a != null && this.e() == this.a)
			{
				this.a.d();
				return;
			}
			if (this.a != null && this.a.a(this.e()))
			{
				((JNSAF)this.a).MoveLeft(this.e());
				return;
			}
			if (this.e() != null && !(this.e() is JNSAY))
			{
				this.a.a(this.e());
				return;
			}
			if (this.a.a.IndexOf((JNSAY)this.e()) == 0 && ((JNSAY)this.e()).a() == this.a && this.a != null)
			{
				this.a(this.a);
				return;
			}
			this.a.f(true);
			this.a(this.a.a(this.a));
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00008ED8 File Offset: 0x000070D8
		private void U()
		{
			this.ab();
			this.a = null;
			this.a = global::a.a("");
			if (this.a != null && this.e() == this.a)
			{
				this.a.c();
				return;
			}
			if (this.a != null && this.a.a(this.e()))
			{
				((JNSAF)this.a).MoveRight(this.e());
				return;
			}
			if (this.e() != null && !(this.e() is JNSAY))
			{
				this.a.b(this.e());
				return;
			}
			if (this.e() != null && this.a.a.IndexOf((JNSAY)this.e()) == this.a.a.Count - 1 && ((JNSAY)this.e()).a() == this.a && this.a != null)
			{
				this.a(this.a);
				return;
			}
			this.a.e(true);
			this.a(this.a.a(this.a));
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00009004 File Offset: 0x00007204
		private void V()
		{
			this.ab();
			this.a = null;
			this.a = global::a.a("");
			if (this.a != null && this.e() == this.a)
			{
				if (this.a != null)
				{
					((JNSAF)this.a).MoveNext(null);
					return;
				}
				JNSAY jnsay = this.a.a(this.SelectedTab);
				if (jnsay != null)
				{
					this.a(jnsay);
					return;
				}
			}
			else
			{
				if (this.a != null && this.a.a(this.e()))
				{
					((JNSAF)this.a).MoveNext(this.e());
					return;
				}
				if (this.e() is JNSAY)
				{
					if (!this.a.b())
					{
						this.a.e(false);
						return;
					}
				}
				else if (this.a != null && !this.a.b(this.e()))
				{
					if (this.a != null)
					{
						this.a(this.a);
						return;
					}
					if (this.a != null)
					{
						((JNSAF)this.a).MoveNext(null);
					}
				}
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00009118 File Offset: 0x00007318
		private void W()
		{
			this.ab();
			this.a = null;
			this.a = global::a.a("");
			if (this.a != null && this.e() == this.a)
			{
				this.a.c();
				return;
			}
			if (this.a != null && this.a.a(this.e()))
			{
				((JNSAF)this.a).MovePrevious(this.e());
				return;
			}
			if (this.e() is JNSAY)
			{
				if (this.a != null)
				{
					((JNSAF)this.a).MovePrevious(null);
					return;
				}
				if (this.a != null)
				{
					this.a(this.a);
					return;
				}
			}
			else if (this.a != null && !this.a.a(this.e()))
			{
				JNSAY jnsay = this.a.a(this.SelectedTab);
				if (jnsay != null)
				{
					this.a(jnsay);
				}
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00009204 File Offset: 0x00007404
		private bool a(ref Message A_1)
		{
			bool result = false;
			Control control = JNSDL.a(this);
			if (control == null || !control.Enabled)
			{
				return false;
			}
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (this.m() != Form.ActiveForm && (Form.ActiveForm == null || Form.ActiveForm.ActiveMdiChild == null || Form.ActiveForm.ActiveMdiChild != this.m()))
				{
					return false;
				}
			}
			catch
			{
				return false;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			int msg = A_1.Msg;
			if (msg <= 167)
			{
				if (msg <= 161)
				{
					if (msg == 28)
					{
						this.a(false);
						return result;
					}
					if (msg != 161)
					{
						return result;
					}
				}
				else if (msg != 164 && msg != 167)
				{
					return result;
				}
			}
			else if (msg <= 513)
			{
				switch (msg)
				{
				case 256:
				{
					this.ae();
					int num = this.a(A_1.WParam);
					int num2 = num;
					if (num2 <= 27)
					{
						if (num2 != 9)
						{
							if (num2 != 13)
							{
								if (num2 != 27)
								{
									goto IL_38F;
								}
								if (this.f())
								{
									this.Y();
									return true;
								}
								return result;
							}
						}
						else
						{
							if (this.f())
							{
								if (Control.ModifierKeys == Keys.Shift)
								{
									this.W();
								}
								else
								{
									this.V();
								}
								return true;
							}
							return result;
						}
					}
					else
					{
						switch (num2)
						{
						case 32:
							break;
						case 33:
						case 34:
						case 35:
						case 36:
							goto IL_38F;
						case 37:
							if (this.f())
							{
								this.T();
								return true;
							}
							return result;
						case 38:
							if (this.f())
							{
								this.S();
								return true;
							}
							return result;
						case 39:
							if (this.f())
							{
								this.U();
								return true;
							}
							return result;
						case 40:
							if (this.f())
							{
								this.R();
								return true;
							}
							return result;
						default:
							if (num2 != 115)
							{
								if (num2 != 65545)
								{
									goto IL_38F;
								}
								if (this.f())
								{
									this.W();
									return true;
								}
								return result;
							}
							else
							{
								if (this.f())
								{
									if (this.e() is JNSJ)
									{
										((JNSJ)this.e()).DropDown(true);
									}
									return true;
								}
								return result;
							}
							break;
						}
					}
					if (this.f())
					{
						if (this.e() != null && (this.e().a() == null || this.e().a().Enabled))
						{
							if (this.e() is JNSJ)
							{
								((JNSJ)this.e()).DropDown(true);
							}
							else if (this.e().a() is JNSP)
							{
								this.e().a().InvokeOnClick();
							}
						}
						return true;
					}
					return result;
					IL_38F:
					Shortcut shortcut = (Shortcut)num;
					if (Enum.IsDefined(typeof(Shortcut), shortcut) && this.a(shortcut))
					{
						return true;
					}
					return result;
				}
				case 257:
				case 259:
					return result;
				case 258:
					if (this.f())
					{
						return this.a((char)((int)A_1.WParam));
					}
					return result;
				case 260:
				{
					if (this.f())
					{
						if ((int)A_1.WParam != 18 && (int)A_1.WParam != 121)
						{
							Shortcut shortcut2 = (Shortcut)262144 + (int)A_1.WParam;
							if (!Enum.IsDefined(typeof(Shortcut), shortcut2))
							{
								this.a((char)((int)A_1.WParam));
							}
						}
						return true;
					}
					Shortcut shortcut3;
					if ((int)A_1.WParam == 121)
					{
						int num3 = this.a(A_1.WParam);
						shortcut3 = (Shortcut)num3;
					}
					else
					{
						shortcut3 = (Shortcut)262144 + (int)A_1.WParam;
					}
					if (Enum.IsDefined(typeof(Shortcut), shortcut3))
					{
						this.ae();
						if (this.a(shortcut3))
						{
							return true;
						}
						if ((int)A_1.WParam == 121)
						{
							this.a(true);
							this.z = true;
							return result;
						}
						return result;
					}
					else
					{
						if ((int)A_1.WParam == 18)
						{
							this.ad();
							return result;
						}
						this.ae();
						return result;
					}
					break;
				}
				case 261:
					this.ae();
					if (Control.ModifierKeys != Keys.Control)
					{
						if ((int)A_1.WParam == 121)
						{
							if (!this.z)
							{
								this.a(false);
							}
							result = true;
						}
						else if ((int)A_1.WParam == 18)
						{
							if (!this.y)
							{
								this.a(!this.f());
							}
							result = true;
						}
					}
					this.z = false;
					this.y = false;
					return result;
				case 262:
				{
					if (this.f())
					{
						return result;
					}
					bool flag = false;
					Shortcut shortcut4;
					if ((int)A_1.WParam == 121)
					{
						int num4 = this.a(A_1.WParam);
						shortcut4 = (Shortcut)num4;
					}
					else
					{
						flag = true;
						shortcut4 = (Shortcut)262144 + (int)A_1.WParam;
					}
					if (Enum.IsDefined(typeof(Shortcut), shortcut4) && (!flag || !char.IsLetterOrDigit((char)((int)A_1.WParam))))
					{
						return result;
					}
					int num5 = A_1.LParam.ToInt32();
					if ((num5 & 4194304) == 4194304)
					{
						return result;
					}
					char a_ = (char)((int)A_1.WParam);
					if (char.IsLetterOrDigit(a_))
					{
						this.a(true);
						this.a(a_);
						return result;
					}
					return result;
				}
				default:
					if (msg != 513)
					{
						return result;
					}
					break;
				}
			}
			else if (msg != 516)
			{
				switch (msg)
				{
				case 519:
				case 523:
					break;
				case 520:
				case 521:
					return result;
				case 522:
					if (!this.Minimized && base.ClientRectangle.Contains(base.PointToClient(Cursor.Position)) && (!base.ContainsFocus || this.Focused))
					{
						int a_2 = (int)A_1.WParam / 65536 / 120;
						this.b(a_2);
						return true;
					}
					return result;
				default:
					return result;
				}
			}
			this.a(false);
			return result;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000985C File Offset: 0x00007A5C
		internal bool a(CommandCloseReason A_1)
		{
			if (this.d() == null)
			{
				return true;
			}
			if (this.d().d() != null && this.d().d() is DropDownCommand)
			{
				DropDownCommand dropDownCommand = this.d().d() as DropDownCommand;
				if (dropDownCommand.a(A_1))
				{
					if (A_1 != CommandCloseReason.Keyboard)
					{
						this.a(false);
					}
					this.a(null);
					return true;
				}
				return false;
			}
			else
			{
				CancelEventArgs cancelEventArgs = new CancelEventArgs();
				this.OnControlBoxClosing(cancelEventArgs);
				if (cancelEventArgs.Cancel)
				{
					return false;
				}
				if (A_1 != CommandCloseReason.Keyboard)
				{
					this.a(false);
				}
				this.a(null);
				this.OnControlBoxClosed(EventArgs.Empty);
				return true;
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000098FC File Offset: 0x00007AFC
		internal void d(JNSD A_1)
		{
			ButtonCommand buttonCommand = null;
			SuperTipSettings superTipSettings = null;
			CommandBase commandBase = null;
			if (A_1 != null)
			{
				commandBase = A_1.a();
				if (A_1.a is ButtonCommand)
				{
					buttonCommand = (A_1.a() as ButtonCommand);
					superTipSettings = ((ButtonCommand)A_1.a()).SuperTipSettings;
				}
				else if (A_1.a() is GalleryItem)
				{
					superTipSettings = ((GalleryItem)A_1.a()).SuperTipSettings;
				}
				else if (A_1.a() is RibbonGroup)
				{
					superTipSettings = ((RibbonGroup)A_1.a()).SuperTipSettings;
				}
				else if (A_1 is JNSBA)
				{
					JNSCE jnsce = A_1.a as JNSCE;
					if (jnsce != null)
					{
						commandBase = jnsce.a();
						superTipSettings = jnsce.a().DialogButtonSuperTipSettings;
					}
				}
			}
			if (A_1 == null || commandBase == null || superTipSettings == null || superTipSettings.IsEmpty)
			{
				this.X();
				return;
			}
			if (commandBase != this.a)
			{
				this.X();
				this.a = commandBase;
				string text = global::a.a("");
				if (this.ShowShortcutInToolTips && buttonCommand != null && buttonCommand.Shortcut != Shortcut.None)
				{
					text = text + global::a.a("ᒉᒑ") + JNSDL.a(buttonCommand.Shortcut) + global::a.a("ᒒ");
				}
				SuperTipSettings superTipSettings2 = superTipSettings.Clone();
				superTipSettings2.HeaderText += text;
				this.a.InitialDelay = 900;
				if (this.k <= 0)
				{
					this.a.ShowAlways = true;
				}
				else
				{
					this.a.ShowAlways = false;
					this.a.AutoPopDelay = this.k;
				}
				this.a.BodyWidth = this.SuperTipWidth;
				this.a.Office2007ColorScheme = JNSDL.a(this.Office2007ColorScheme);
				this.a.Office2007CustomColor = this.Office2007CustomColor;
				Point point = new Point(A_1.a.X, A_1.f + 2);
				if (this.a != null && this.a.a(A_1))
				{
					point = this.a.PointToScreen(A_1, new Point(A_1.a.X, A_1.a.Bottom + 5));
				}
				else if (A_1.a() != null)
				{
					if (A_1.a() is JNSAM)
					{
						point = new Point(A_1.a.X, A_1.a.Bottom + 2);
					}
					point = A_1.a().PointToScreen(point);
				}
				else
				{
					point = base.PointToScreen(point);
				}
				this.a.Show(superTipSettings2, this, point, this.k);
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00009B85 File Offset: 0x00007D85
		internal void X()
		{
			if (this.a != null)
			{
				this.a.HideActiveToolTip();
			}
			this.a = null;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00009BA4 File Offset: 0x00007DA4
		private bool a(Shortcut A_1)
		{
			if (this.a != null)
			{
				foreach (object obj in this.Tabs)
				{
					RibbonTab ribbonTab = (RibbonTab)obj;
					if (ribbonTab.a(A_1))
					{
						return true;
					}
				}
				foreach (RibbonContextualTab ribbonContextualTab in this.i())
				{
					if (ribbonContextualTab.a(A_1))
					{
						return true;
					}
				}
				foreach (object obj2 in this.ControlBoxMenu.LeftCommands)
				{
					CommandBase commandBase = (CommandBase)obj2;
					if (commandBase.SearchShortcut(A_1))
					{
						return true;
					}
				}
				foreach (object obj3 in this.ControlBoxMenu.RightCommands)
				{
					CommandBase commandBase2 = (CommandBase)obj3;
					if (commandBase2.SearchShortcut(A_1))
					{
						return true;
					}
				}
				foreach (object obj4 in this.ControlBoxMenu.BottomCommands)
				{
					CommandBase commandBase3 = (CommandBase)obj4;
					if (commandBase3.SearchShortcut(A_1))
					{
						return true;
					}
				}
			}
			foreach (object obj5 in this.QuickAccessCommands)
			{
				CommandBase commandBase4 = (CommandBase)obj5;
				if (commandBase4.SearchShortcut(A_1))
				{
					return true;
				}
			}
			foreach (object obj6 in this.QuickAccessCustomizeList)
			{
				CommandBase commandBase5 = (CommandBase)obj6;
				if (commandBase5.SearchShortcut(A_1))
				{
					return true;
				}
			}
			if (A_1 == Shortcut.CtrlF1)
			{
				this.Minimized = !this.Minimized;
				return true;
			}
			return false;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00009E54 File Offset: 0x00008054
		internal bool a(char A_1)
		{
			this.a += A_1.ToString();
			if (this.a != null)
			{
				IList<JNSCY> list = new List<JNSCY>();
				foreach (JNSCY jnscy in this.a)
				{
					if (string.Compare(this.a, jnscy.a(), true) == 0)
					{
						this.a = global::a.a("");
						if (jnscy.a())
						{
							this.a(jnscy.a(), jnscy.a());
						}
						else
						{
							this.a(false);
						}
						return true;
					}
					if (jnscy.a().Length > this.a.Length)
					{
						string strA = jnscy.a().Substring(0, this.a.Length);
						if (string.Compare(strA, this.a, true) == 0)
						{
							list.Add(jnscy);
						}
					}
				}
				if (list.Count == 0)
				{
					this.a = this.a.Remove(this.a.Length - 1);
					return false;
				}
				this.a(list);
				return false;
			}
			return false;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00009F94 File Offset: 0x00008194
		internal void Y()
		{
			this.a = global::a.a("");
			this.ab();
			if (this.a != null)
			{
				if (this.a is Ribbon)
				{
					this.a(false);
					return;
				}
				if (this.a is RibbonTab)
				{
					this.aa();
					return;
				}
				if (this.a is RibbonGroup)
				{
					if (this.d() != null)
					{
						this.a = this.SelectedTab;
						this.Z();
						return;
					}
					this.b(this.SelectedTab);
					return;
				}
				else if (this.a is DropDownCommand)
				{
					JNSQ jnsq = ((CommandBase)this.a).j();
					if (jnsq != null)
					{
						if (jnsq is DropDownCommand)
						{
							this.Z();
							return;
						}
						if (jnsq == this)
						{
							if (this.d() != null && this.d() is JNSAN && this.a != null)
							{
								this.Z();
								return;
							}
							if (this.a != null)
							{
								jnsq = this.a;
							}
						}
						this.a = jnsq;
						this.Y();
						return;
					}
				}
			}
			else
			{
				this.a(false);
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000A09C File Offset: 0x0000829C
		private void a(object A_1, JNSD A_2)
		{
			this.ab();
			if (A_1 is RibbonTab)
			{
				RibbonTab ribbonTab = (RibbonTab)A_1;
				this.SelectedTab = ribbonTab;
				this.a(this.a.a(this.a));
				if (this.Minimized)
				{
					this.f = true;
					this.a = ribbonTab;
					this.a.h();
					this.f = false;
					return;
				}
				if (this.a)
				{
					this.E();
				}
				if (this.b)
				{
					this.D();
				}
				this.b(ribbonTab);
				return;
			}
			else if (A_1 is RibbonGroup)
			{
				if (A_2 is JNSBA)
				{
					((RibbonGroup)A_1).c();
					this.a(false);
					return;
				}
				this.f = true;
				this.a = A_1;
				if (this.a != null && A_2 is JNSJ)
				{
					((JNSJ)A_2).DropDown(false);
				}
				this.f = false;
				return;
			}
			else
			{
				if (A_2 is JNSJ)
				{
					if (A_1 == null)
					{
						this.a = this.a;
					}
					this.f = true;
					if (A_2 is JNSBJ)
					{
						((JNSJ)A_2).DropDown(false);
					}
					else
					{
						CommandBase commandBase = A_1 as CommandBase;
						if (commandBase.Enabled)
						{
							if (A_1 is DropDownCommand)
							{
								DropDownCommand dropDownCommand = A_1 as DropDownCommand;
								if (dropDownCommand.Commands.Count > 0)
								{
									this.b(dropDownCommand);
								}
								else
								{
									dropDownCommand.InvokeOnClick();
								}
							}
							else if (A_1 is JNSP)
							{
								((CommandBase)A_1).InvokeOnClick();
							}
						}
					}
					this.f = false;
					return;
				}
				if (A_1 is ContainerControl)
				{
					ContainerControlCommand containerControlCommand = (ContainerControlCommand)A_1;
					if (containerControlCommand.Control != null)
					{
						containerControlCommand.Control.Focus();
						return;
					}
				}
				else if (A_1 is JNSP && ((CommandBase)A_1).Enabled)
				{
					((CommandBase)A_1).InvokeOnClick();
				}
				return;
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000A254 File Offset: 0x00008454
		private void a(IList<JNSCY> A_1)
		{
			foreach (JNSCY jnscy in this.a)
			{
				if (!A_1.Contains(jnscy))
				{
					jnscy.a();
				}
			}
			this.a = A_1;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000A2B0 File Offset: 0x000084B0
		private void Z()
		{
			Graphics graphics = base.CreateGraphics();
			JNSF textRenderer = new JNSF(!this.UseCompatibleTextRendering);
			if (this.d() != null)
			{
				this.a = this.d().GetKeyTips(graphics, textRenderer);
			}
			graphics.Dispose();
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000A2F4 File Offset: 0x000084F4
		private void b(RibbonTab A_1)
		{
			this.a = A_1;
			this.a = new List<JNSCY>();
			Graphics graphics = base.CreateGraphics();
			JNSF textRenderer = new JNSF(!this.UseCompatibleTextRendering);
			foreach (JNSAF jnsaf in this.a.a)
			{
				Rectangle rectangle = (jnsaf as JNSD).a;
				bool showToolTip = rectangle.Left >= base.ClientRectangle.X && rectangle.Right <= base.ClientRectangle.Right;
				jnsaf.AddKeyTips(graphics, textRenderer, this.Font, this.a, showToolTip);
			}
			graphics.Dispose();
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000A3CC File Offset: 0x000085CC
		private void aa()
		{
			try
			{
				this.a = this;
				this.a = new List<JNSCY>();
				Graphics graphics = base.CreateGraphics();
				JNSF textRenderer = new JNSF(!this.UseCompatibleTextRendering);
				if (this.a != null && this.a.a() != null)
				{
					foreach (JNSAY jnsay in this.a.a())
					{
						if (jnsay.a() != null && jnsay.a().KeyTip != null && jnsay.a().KeyTip.Length > 0)
						{
							JNSG jnsg = new JNSG(this.Font, this.UseCompatibleTextRendering, jnsay.a().KeyTip, this.a);
							jnsg.b(true);
							jnsg.d = jnsay.a().f();
							jnsg.a(this, base.PointToScreen(jnsay.GetKeyTipLocation(graphics, textRenderer, this.Font, jnsay.a().KeyTip)));
							JNSCY item = new JNSCY(jnsay.a().KeyTip, jnsay.a(), jnsay, jnsg, jnsg.d);
							this.a.Add(item);
						}
					}
				}
				if (this.a != null && this.ControlBoxMenu.KeyTip != null && this.ControlBoxMenu.KeyTip.Length > 0)
				{
					JNSG jnsg2 = new JNSG(this.Font, this.UseCompatibleTextRendering, this.ControlBoxMenu.KeyTip, this.a);
					jnsg2.b(true);
					jnsg2.a(this, base.PointToScreen(this.a.GetKeyTipLocation(graphics, textRenderer, this.Font, this.ControlBoxMenu.KeyTip)));
					JNSCY item2 = new JNSCY(this.ControlBoxMenu.KeyTip, null, this.a, jnsg2, jnsg2.d);
					this.a.Add(item2);
				}
				if (this.a != null)
				{
					((JNSAF)this.a).AddKeyTips(graphics, textRenderer, this.Font, this.a, true);
				}
				graphics.Dispose();
			}
			catch
			{
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000A630 File Offset: 0x00008830
		private void ab()
		{
			if (this.a != null)
			{
				foreach (JNSCY jnscy in this.a)
				{
					jnscy.a();
				}
				this.a = null;
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000A68C File Offset: 0x0000888C
		private void ac()
		{
			if (this.i > base.ClientRectangle.Width - 2)
			{
				this.i += 10;
				if (this.i + this.a.a() - 10 <= base.ClientRectangle.Width - 2)
				{
					this.i = base.ClientRectangle.Width - 2;
					this.af();
				}
			}
			else
			{
				this.i -= 10;
				if (this.i >= this.a.b())
				{
					this.i = base.ClientRectangle.Width - 2;
					this.af();
				}
			}
			this.F();
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000A74C File Offset: 0x0000894C
		private void ad()
		{
			if (this.b == null)
			{
				this.b = new Timer();
				this.b.Interval = 1000;
				this.b.Tick += this.i;
				this.b.Start();
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000A79E File Offset: 0x0000899E
		private void ae()
		{
			if (this.b != null)
			{
				this.b.Stop();
				this.b.Tick -= this.i;
				this.b.Dispose();
				this.b = null;
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000A7DC File Offset: 0x000089DC
		private void af()
		{
			if (this.a != null)
			{
				this.a.Stop();
				this.a.Tick -= this.h;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000A81A File Offset: 0x00008A1A
		internal void a(Gallery A_1, GalleryItem A_2)
		{
			if (this.a != null)
			{
				this.a.a(A_1, A_2);
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000A834 File Offset: 0x00008A34
		internal void ag()
		{
			if (base.IsHandleCreated && !base.IsDisposed)
			{
				Graphics graphics = base.CreateGraphics();
				using (Brush brush = new SolidBrush(this.a.x))
				{
					graphics.FillRectangle(brush, this.b);
				}
				graphics.Dispose();
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000A898 File Offset: 0x00008A98
		internal void b(Graphics A_1)
		{
			if (!this.ShowCaptionBar)
			{
				if (this.a == null || (this.b.IsEmpty && this.ShowControlBoxButton))
				{
					this.a = new JNSBJ(this);
					if (!this.h())
					{
						this.b = new Rectangle(4, base.ClientRectangle.Y + 4, 36, 36);
					}
					else
					{
						this.b = new Rectangle(4, 4 + this.q().Height, 36, 36);
					}
				}
				else if (!this.ShowControlBoxButton)
				{
					this.a = null;
					this.b = Rectangle.Empty;
				}
			}
			if (this.a != null && this.b.Bottom > 0 && this.ShowControlBoxButton)
			{
				if (this.a.Pushed || this.a.a())
				{
					JNSBL.b(A_1, this.b, this.a);
				}
				else if (this.a.Hot || this.a.Active || this.a.c)
				{
					if (this.a.c != 255)
					{
						JNSBL.a(A_1, this.b, this.a);
					}
					JNSBL.a(A_1, this.b, this.a.c, this.a);
				}
				else
				{
					JNSBL.a(A_1, this.b, this.a);
				}
				if (this.m() != null)
				{
					Rectangle a_ = this.b;
					a_.Inflate(-6, -6);
					a_.X++;
					a_.Y++;
					JNSDL.a(A_1, this.m().Icon, a_, true, SystemColors.Window, this.j());
				}
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000AA68 File Offset: 0x00008C68
		internal void ah()
		{
			if (this.a != null && this.a.c())
			{
				return;
			}
			if (this.a != null && !this.a.a())
			{
				if (base.DesignMode && this.a != null)
				{
					this.a.a(this);
				}
				CancelEventArgs cancelEventArgs = new CancelEventArgs();
				this.OnControlBoxOpening(cancelEventArgs);
				if (cancelEventArgs.Cancel)
				{
					return;
				}
				JNSAN jnsan = new JNSAN(this.a);
				this.OnControlBoxOpened(EventArgs.Empty);
				jnsan.a = CommandSizeStyle.Large;
				this.a.a(true);
				if (this.h())
				{
					jnsan.a(base.PointToScreen(new Point(0, this.j)));
				}
				else
				{
					jnsan.a(base.PointToScreen(new Point(0, 0)));
				}
				if (this.a != null)
				{
					this.a.a(false);
					this.a.Hot = false;
					this.a.Pushed = false;
				}
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000AB66 File Offset: 0x00008D66
		internal void a(Point A_1, Size A_2)
		{
			this.ai();
			this.a.c = A_2;
			this.a.Show(this, base.PointToClient(A_1));
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000AB90 File Offset: 0x00008D90
		internal void a(CommandBase A_1, bool A_2)
		{
			if (!this.ShowQuickCustomizeMenu)
			{
				return;
			}
			if (A_1 is GalleryItem)
			{
				A_1 = (A_1.j() as CommandBase);
			}
			if (this.a != null)
			{
				this.a.CommandClick -= this.b;
				this.a.Dispose();
			}
			this.a = new RibbonContextMenu();
			this.a.Office2007CustomColor = this.Office2007CustomColor;
			this.a.Office2007ColorScheme = this.Office2007ColorScheme;
			if (A_1 != null && A_1.AllowAddToQuickAccessBar && this.QuickAccessCommands.a(A_1))
			{
				if (A_2)
				{
					ButtonCommand buttonCommand = new ButtonCommand(global::a.a("ᒻᓎᓖᓘᓟᓎᒯᓛᓘᓖᒺᒪ"));
					buttonCommand.Text = this.a[RibbonBuiltInText.RemoveFromQA];
					if (buttonCommand.Text != null && buttonCommand.Text.Length > 0)
					{
						buttonCommand.Tag = A_1;
						this.a.Commands.Add(buttonCommand);
					}
				}
				else
				{
					ButtonCommand buttonCommand2 = new ButtonCommand(global::a.a("ᒪᓍᓍᒽᓘᒺᒪ"));
					buttonCommand2.Text = this.a[RibbonBuiltInText.AddToQA];
					if (buttonCommand2.Text != null && buttonCommand2.Text.Length > 0)
					{
						buttonCommand2.Tag = A_1;
						if (this.a.Contains(A_1))
						{
							buttonCommand2.Enabled = false;
						}
						this.a.Commands.Add(buttonCommand2);
					}
				}
				SeparatorCommand command = new SeparatorCommand();
				this.a.Commands.Add(command);
			}
			ButtonCommand buttonCommand3 = new ButtonCommand(global::a.a("ᓌᓖᓍᒶᓘᓛᓎᒬᓘᓖᓖᓊᓗᓍᓜ"));
			buttonCommand3.Text = this.a[RibbonBuiltInText.CustomizeMoreCommands];
			if (buttonCommand3.Text != null && buttonCommand3.Text.Length > 0)
			{
				this.a.Commands.Add(buttonCommand3);
			}
			ButtonCommand buttonCommand4 = new ButtonCommand(global::a.a("ᓌᓖᓍᒺᒪᒹᓘᓜᓒᓝᓒᓘᓗ"));
			if (this.a == QuickAccessPosition.AboveRibbon)
			{
				buttonCommand4.Text = this.a[RibbonBuiltInText.ShowBelowRibbon];
			}
			else
			{
				buttonCommand4.Text = this.a[RibbonBuiltInText.ShowAboveRibbon];
			}
			if (buttonCommand4.Text != null && buttonCommand4.Text.Length > 0)
			{
				this.a.Commands.Add(buttonCommand4);
			}
			ButtonCommand buttonCommand5 = new ButtonCommand(global::a.a("ᓌᓖᓍᒶᓒᓗᓒᓖᓒᓣᓎ"));
			buttonCommand5.Text = this.a[RibbonBuiltInText.MinimizeRibbon];
			if (this.l)
			{
				buttonCommand5.Checked = true;
			}
			if (buttonCommand5.Text != null && buttonCommand5.Text.Length > 0)
			{
				this.a.Commands.Add(buttonCommand5);
			}
			this.a.CommandClick += this.b;
			this.a.Show(this);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000AE40 File Offset: 0x00009040
		private void ai()
		{
			if (this.a != null)
			{
				this.a.CommandClick -= this.b;
				this.a.Dispose();
			}
			this.a = new RibbonContextMenu();
			this.a.Office2007CustomColor = this.Office2007CustomColor;
			this.a.Office2007ColorScheme = this.Office2007ColorScheme;
			SeparatorCommand separatorCommand = new SeparatorCommand(global::a.a("ᓌᓖᓍᒽᓒᓝᓕᓎ"));
			separatorCommand.Title = this.a[RibbonBuiltInText.CustomizeQA];
			separatorCommand.ForegroundStyle.FontBold = new bool?(true);
			this.a.Commands.Add(separatorCommand);
			if (this.b.Count > 0)
			{
				foreach (object obj in this.b)
				{
					CommandBase commandBase = (CommandBase)obj;
					string text = commandBase.Key;
					if (commandBase is ButtonCommand)
					{
						text = ((ButtonCommand)commandBase).Text;
					}
					else if (commandBase is RibbonGroup)
					{
						text = ((RibbonGroup)commandBase).Text;
					}
					ButtonCommand buttonCommand = new ButtonCommand();
					buttonCommand.Key = commandBase.Key;
					buttonCommand.Text = text;
					buttonCommand.Tag = commandBase;
					buttonCommand.CheckOnClick = true;
					if (this.a.Contains(commandBase))
					{
						buttonCommand.Checked = true;
					}
					this.a.Commands.Add(buttonCommand);
				}
				SeparatorCommand command = new SeparatorCommand();
				this.a.Commands.Add(command);
			}
			ButtonCommand buttonCommand2 = new ButtonCommand(global::a.a("ᓌᓖᓍᒶᓘᓛᓎᒬᓘᓖᓖᓊᓗᓍᓜ"));
			buttonCommand2.Text = this.a[RibbonBuiltInText.CustomizeMoreCommands];
			if (buttonCommand2.Text != null && buttonCommand2.Text.Length > 0)
			{
				this.a.Commands.Add(buttonCommand2);
			}
			ButtonCommand buttonCommand3 = new ButtonCommand(global::a.a("ᓌᓖᓍᒺᒪᒹᓘᓜᓒᓝᓒᓘᓗ"));
			if (this.a == QuickAccessPosition.AboveRibbon)
			{
				buttonCommand3.Text = this.a[RibbonBuiltInText.ShowBelowRibbon];
			}
			else
			{
				buttonCommand3.Text = this.a[RibbonBuiltInText.ShowAboveRibbon];
			}
			if (buttonCommand3.Text != null && buttonCommand3.Text.Length > 0)
			{
				this.a.Commands.Add(buttonCommand3);
			}
			ButtonCommand buttonCommand4 = new ButtonCommand(global::a.a("ᓌᓖᓍᒶᓒᓗᓒᓖᓒᓣᓎ"));
			buttonCommand4.Text = this.a[RibbonBuiltInText.MinimizeRibbon];
			if (this.l)
			{
				buttonCommand4.Checked = true;
			}
			if (buttonCommand4.Text != null && buttonCommand4.Text.Length > 0)
			{
				this.a.Commands.Add(buttonCommand4);
			}
			this.a.CommandClick += this.b;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000B114 File Offset: 0x00009314
		private void b(object A_1, CommandEventArgs A_2)
		{
			if (A_2.Command.Tag != null && A_2.Command.Tag is CommandBase)
			{
				CommandBase commandBase = A_2.Command.Tag as CommandBase;
				if (A_2.Command.Key == global::a.a("ᒪᓍᓍᒽᓘᒺᒪ"))
				{
					CustomizeCommandClickEventArgs customizeCommandClickEventArgs = new CustomizeCommandClickEventArgs(CustomizeCommandButton.AddToQuickAccessBar);
					this.OnCustomizeCommandClick(customizeCommandClickEventArgs);
					if (customizeCommandClickEventArgs.DoDefaultAction)
					{
						this.a.Add(commandBase);
						if (commandBase.g() && this.a != null)
						{
							this.a.QuickAccessCommands.Add(commandBase);
						}
					}
					return;
				}
				if (A_2.Command.Key == global::a.a("ᒻᓎᓖᓘᓟᓎᒯᓛᓘᓖᒺᒪ"))
				{
					CustomizeCommandClickEventArgs customizeCommandClickEventArgs = new CustomizeCommandClickEventArgs(CustomizeCommandButton.RemoveFromQuickAccessBar);
					this.OnCustomizeCommandClick(customizeCommandClickEventArgs);
					if (customizeCommandClickEventArgs.DoDefaultAction)
					{
						this.a.Remove(commandBase);
						if (commandBase.g() && this.a != null && this.a.QuickAccessCommands.Contains(commandBase))
						{
							this.a.QuickAccessCommands.Remove(commandBase);
						}
					}
					return;
				}
				if (A_2.Command is ButtonCommand)
				{
					if (((ButtonCommand)A_2.Command).Checked)
					{
						if (!this.a.Contains(commandBase))
						{
							this.a.Add(commandBase);
						}
					}
					else if (this.a.Contains(commandBase))
					{
						this.a.Remove(commandBase);
					}
				}
			}
			else if (A_2.Command.Key == global::a.a("ᓌᓖᓍᒺᒪᒹᓘᓜᓒᓝᓒᓘᓗ"))
			{
				CustomizeCommandClickEventArgs customizeCommandClickEventArgs = new CustomizeCommandClickEventArgs(CustomizeCommandButton.QuickAccessBarPosition);
				this.OnCustomizeCommandClick(customizeCommandClickEventArgs);
				if (customizeCommandClickEventArgs.DoDefaultAction)
				{
					if (this.a == QuickAccessPosition.AboveRibbon)
					{
						this.QuickAccessPosition = QuickAccessPosition.BelowRibbon;
					}
					else
					{
						this.QuickAccessPosition = QuickAccessPosition.AboveRibbon;
					}
				}
			}
			else if (A_2.Command.Key == global::a.a("ᓌᓖᓍᒶᓒᓗᓒᓖᓒᓣᓎ"))
			{
				CustomizeCommandClickEventArgs customizeCommandClickEventArgs = new CustomizeCommandClickEventArgs(CustomizeCommandButton.MinimizeRibbon);
				this.OnCustomizeCommandClick(customizeCommandClickEventArgs);
				if (customizeCommandClickEventArgs.DoDefaultAction)
				{
					this.Minimized = !this.Minimized;
				}
			}
			else if (A_2.Command.Key == global::a.a("ᓌᓖᓍᒶᓘᓛᓎᒬᓘᓖᓖᓊᓗᓍᓜ"))
			{
				CustomizeCommandClickEventArgs customizeCommandClickEventArgs = new CustomizeCommandClickEventArgs(CustomizeCommandButton.MoreCommands);
				this.OnCustomizeCommandClick(customizeCommandClickEventArgs);
			}
			this.a(null);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000B353 File Offset: 0x00009553
		bool IMessageFilter.PreFilterMessage(ref Message msg)
		{
			return this.a(ref msg);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000B35C File Offset: 0x0000955C
		private Ribbon b(Form A_1)
		{
			try
			{
				foreach (object obj in A_1.Controls)
				{
					Control control = (Control)obj;
					if (control is Ribbon)
					{
						return (Ribbon)control;
					}
				}
			}
			catch
			{
				return null;
			}
			return null;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000B3D8 File Offset: 0x000095D8
		internal Ribbon aj()
		{
			return this.a;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000B3E0 File Offset: 0x000095E0
		internal void a(Ribbon A_1)
		{
			if (this.a != A_1)
			{
				if (this.b != null)
				{
					this.b(this, EventArgs.Empty);
				}
				long num = DateTime.Now.Ticks;
				this.H = true;
				if (this.a != null)
				{
					Ribbon ribbon = this.a;
					ribbon.b = (EventHandler)Delegate.Remove(ribbon.b, new EventHandler(this.j));
					this.ak();
				}
				this.a = A_1;
				if (this.a != null)
				{
					if (this.a.b != null)
					{
						this.a.b.ak();
					}
					this.b(A_1);
					this.a.b = this;
					Ribbon ribbon2 = this.a;
					ribbon2.b = (EventHandler)Delegate.Combine(ribbon2.b, new EventHandler(this.j));
				}
				this.H = false;
				if (this.a != null)
				{
					this.a.f();
				}
				this.I();
				if (this.c != null)
				{
					this.c(this, EventArgs.Empty);
				}
				num = DateTime.Now.Ticks - num;
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000B50C File Offset: 0x0000970C
		internal void ak()
		{
			this.a.CommandClick -= this.c;
			this.c = null;
			this.d = null;
			this.a.d();
			this.b.d();
			this.a.f();
			this.Tabs.f();
			this.a.LeftCommands.d();
			this.a.RightCommands.d();
			this.a.BottomCommands.d();
			if (!this.Tabs.Contains(this.a))
			{
				RibbonTab ribbonTab = null;
				if (this.a != null)
				{
					ribbonTab = this.Tabs.b(this.a.Key);
				}
				if (ribbonTab != null)
				{
					this.SelectedTab = ribbonTab;
				}
				else if (this.Tabs.Count > 0)
				{
					this.SelectedTab = this.Tabs[0];
				}
				else
				{
					this.SelectedTab = null;
				}
			}
			if (this.a == null || !this.a.Visible)
			{
				this.Q();
			}
			if (this.a.b == this)
			{
				this.a.g(false);
				this.a.b = null;
			}
			this.G();
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000B64C File Offset: 0x0000984C
		internal void b(Ribbon A_1)
		{
			this.c = A_1.ImageList;
			this.d = A_1.LargeImageList;
			this.a.a(this.a.a);
			this.b.a(this.a.b);
			this.a.LeftCommands.a(this.a.a.LeftCommands);
			this.a.RightCommands.a(this.a.a.RightCommands);
			this.a.BottomCommands.a(this.a.a.BottomCommands);
			this.a.a(this.a.a);
			this.a.a(this.a.Tabs);
			if (!this.Tabs.Contains(this.a) && this.a != null)
			{
				RibbonTab ribbonTab = this.Tabs.b(this.a.Key);
				if (ribbonTab != null)
				{
					this.a = ribbonTab;
				}
				else if (this.Tabs.Count > 0)
				{
					this.a = this.Tabs[0];
				}
				else
				{
					this.a = null;
				}
			}
			if (this.a == null || !this.a.Visible)
			{
				this.Q();
			}
			this.a.CommandClick += this.c;
			this.a.g(true);
			this.G();
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000B7D4 File Offset: 0x000099D4
		private void c(object A_1, CommandEventArgs A_2)
		{
			if (this.d() != null)
			{
				this.d().b(CommandCloseReason.CommandClicked);
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000B7EC File Offset: 0x000099EC
		private void g(bool A_1)
		{
			if (A_1)
			{
				this.h = base.Visible;
				this.ContextualTabs.c();
				this.Tabs.d();
				this.f(true);
				if (!this.a.Contains(this.a))
				{
					this.Q();
				}
				else
				{
					this.a.b(false);
				}
				if (this.a == null)
				{
					this.I = true;
				}
			}
			else
			{
				this.ContextualTabs.d();
				this.Tabs.e();
				this.f(true);
				if (this.a == null)
				{
					this.Q();
				}
				else
				{
					this.a.b(true);
				}
				base.Visible = this.h;
				this.I = false;
			}
			this.C();
			this.F();
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000B8B5 File Offset: 0x00009AB5
		private void j(object A_1, EventArgs A_2)
		{
			this.c = this.a;
			this.a(null);
			Ribbon ribbon = this.c;
			ribbon.c = (EventHandler)Delegate.Combine(ribbon.c, new EventHandler(this.k));
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000B8F1 File Offset: 0x00009AF1
		private void k(object A_1, EventArgs A_2)
		{
			this.a(this.c);
			Ribbon ribbon = this.c;
			ribbon.c = (EventHandler)Delegate.Remove(ribbon.c, new EventHandler(this.k));
			this.c = null;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000B92D File Offset: 0x00009B2D
		int JNSAG.SmallItemHeight
		{
			get
			{
				return this.w();
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000B935 File Offset: 0x00009B35
		Size JNSAG.SmallImageSize
		{
			get
			{
				return this.SmallImageSize;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000B93D File Offset: 0x00009B3D
		Size JNSAG.LargeImageSize
		{
			get
			{
				return this.LargeImageSize;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000B945 File Offset: 0x00009B45
		Font JNSAG.Font
		{
			get
			{
				return this.Font;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000B94D File Offset: 0x00009B4D
		JNSDG JNSAG.ColorScheme
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000B955 File Offset: 0x00009B55
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x0000B95D File Offset: 0x00009B5D
		JNSD JNSAG.FocusItem
		{
			get
			{
				return this.z();
			}
			set
			{
				this.c(value);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000B966 File Offset: 0x00009B66
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x0000B96E File Offset: 0x00009B6E
		JNSD JNSAG.MouseDownItem
		{
			get
			{
				return this.y();
			}
			set
			{
				this.b(value);
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000B977 File Offset: 0x00009B77
		ImageList JNSAG.GetImageList(CommandBase command)
		{
			if (command != null && command.g() && this.a != null)
			{
				return this.c;
			}
			return this.ImageList;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000B999 File Offset: 0x00009B99
		ImageList JNSAG.GetLargeImageList(CommandBase command)
		{
			if (command.g() && this.a != null)
			{
				return this.d;
			}
			return this.b;
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000B9B8 File Offset: 0x00009BB8
		int JNSAG.MaxItemRows
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000B9C0 File Offset: 0x00009BC0
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000B9C8 File Offset: 0x00009BC8
		JNSD JNSAG.ActiveInputItem
		{
			get
			{
				return this.e();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000B9D1 File Offset: 0x00009BD1
		ISite JNSAG.Site
		{
			get
			{
				return this.Site;
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000B9D9 File Offset: 0x00009BD9
		Point JNSAG.PointToScreen(Point clientPoint)
		{
			return base.PointToScreen(clientPoint);
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000B9E2 File Offset: 0x00009BE2
		bool JNSAG.UseCompatibleTextRendering
		{
			get
			{
				return this.UseCompatibleTextRendering;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000B9EA File Offset: 0x00009BEA
		bool JNSAG.IsInDesignMode
		{
			get
			{
				return base.DesignMode;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000B9F2 File Offset: 0x00009BF2
		Control JNSAG.ParentControl
		{
			get
			{
				if (this.l && this.d() != null)
				{
					return this.a;
				}
				return this;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000BA0C File Offset: 0x00009C0C
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000BA14 File Offset: 0x00009C14
		JNSAM JNSAG.ChildMenu
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000BA1D File Offset: 0x00009C1D
		CommandCollection JNSAG.Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000BA25 File Offset: 0x00009C25
		Form JNSAG.ParentForm
		{
			get
			{
				return this.m();
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000BA2D File Offset: 0x00009C2D
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000BA30 File Offset: 0x00009C30
		JNSD JNSAG.SelectedItem
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000BA32 File Offset: 0x00009C32
		bool JNSAG.ShowToolTips
		{
			get
			{
				return this.ShowToolTips;
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000BA3A File Offset: 0x00009C3A
		void JNSAG.ShowQuickCustomizeMenu(CommandBase command)
		{
			this.a(command, this.t);
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000BA49 File Offset: 0x00009C49
		Ribbon JNSAG.Ribbon
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000BA4C File Offset: 0x00009C4C
		internal bool al()
		{
			if (this.b != null)
			{
				return this.b.WindowState == FormWindowState.Maximized;
			}
			return this.i;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000BA6B File Offset: 0x00009C6B
		internal void h(bool A_1)
		{
			if (this.i != A_1)
			{
				this.i = A_1;
				this.f(false);
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000BA84 File Offset: 0x00009C84
		internal Form am()
		{
			return this.b;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000BA8C File Offset: 0x00009C8C
		private void an()
		{
			if (this.b != null)
			{
				this.b.SizeChanged -= this.l;
			}
			if (this.a != null)
			{
				this.b = this.a.ActiveMdiChild;
				if (this.b != null)
				{
					this.b.SizeChanged += this.l;
					this.h(this.b.WindowState == FormWindowState.Maximized);
				}
				else
				{
					this.h(false);
				}
				this.f(false);
				return;
			}
			this.b = null;
			this.h(false);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000BB23 File Offset: 0x00009D23
		private void l(object A_1, EventArgs A_2)
		{
			if (this.b != null)
			{
				this.h(this.b.WindowState == FormWindowState.Maximized);
				return;
			}
			this.h(false);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000BB49 File Offset: 0x00009D49
		internal void ao()
		{
			if (this.b != null)
			{
				this.b.Close();
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000BB5E File Offset: 0x00009D5E
		internal void ap()
		{
			if (this.b != null)
			{
				this.b.WindowState = FormWindowState.Normal;
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000BB74 File Offset: 0x00009D74
		internal void aq()
		{
			if (this.b != null)
			{
				this.b.WindowState = FormWindowState.Minimized;
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000BB8C File Offset: 0x00009D8C
		private void ar()
		{
			this.a = new JNSDG(Office2007SchemeInformation.GetSchemeColors(JNSDL.a(this.a), this.a));
			this.ForeColorDark = this.a.dn;
			this.ForeColorLight = this.a.dm;
			if (this.a != null)
			{
				this.a.n();
			}
			base.Invalidate();
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000BBF5 File Offset: 0x00009DF5
		internal void a(Component A_1, string A_2)
		{
			if (this.a != null)
			{
				this.a.a(A_1, A_2);
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000BC0C File Offset: 0x00009E0C
		internal void c(CommandBase A_1)
		{
			if (this.a != null)
			{
				this.a.a(A_1);
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000BC23 File Offset: 0x00009E23
		internal void a(Component A_1)
		{
			if (this.a != null)
			{
				this.a.a(A_1);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000BC3A File Offset: 0x00009E3A
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000BC44 File Offset: 0x00009E44
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public RibbonLayout CurrentLayout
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
							if (!this.k)
							{
								this.@as();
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

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000BD0C File Offset: 0x00009F0C
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000BD14 File Offset: 0x00009F14
		[Description("Represents the minimum size of the Form required to display the Ribbon.")]
		public Size MinimumFormSize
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
					this.P();
				}
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000BD34 File Offset: 0x00009F34
		private void @as()
		{
			this.b = this.a;
			RibbonLayout ribbonLayout = null;
			if (this.a != null)
			{
				ribbonLayout = this.a.a();
			}
			if (ribbonLayout == null || ribbonLayout.LayoutString == global::a.a(""))
			{
				this.a(new JanusLayoutReader());
			}
			else
			{
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(ribbonLayout);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this);
				}
				if (!this.k)
				{
					this.OnLayoutLoad(EventArgs.Empty);
				}
			}
			this.OnCurrentLayoutChanged(EventArgs.Empty);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000BDCC File Offset: 0x00009FCC
		public void LoadLayout(RibbonLayout layout)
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
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this);
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000BE24 File Offset: 0x0000A024
		public void LoadLayoutFile(Stream stream)
		{
			try
			{
				Ribbon ribbon = this.a;
				if (this.aj() != null)
				{
					this.a(null);
				}
				long num = DateTime.Now.Ticks;
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(stream);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ")];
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
					RibbonLayout ribbonLayout = this.a.b();
					if (ribbonLayout != null)
					{
						this.CurrentLayout = ribbonLayout;
					}
					else
					{
						this.CurrentLayout = null;
						this.OnLayoutLoad(EventArgs.Empty);
					}
				}
				if (ribbon != null)
				{
					this.a(ribbon);
				}
				num = DateTime.Now.Ticks - num;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000BF0C File Offset: 0x0000A10C
		public void SaveLayoutFile(Stream stream)
		{
			Ribbon ribbon = this.a;
			if (ribbon != null)
			{
				ribbon.H = true;
			}
			if (this.aj() != null)
			{
				this.a(null);
			}
			if (this.a != null)
			{
				this.a.Update();
			}
			long num = DateTime.Now.Ticks;
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒻᓒᓋᓋᓘᓗᒗᒻᓒᓋᓋᓘᓗ")
			}, true);
			janusLayoutWriter.FillStream(stream);
			if (ribbon != null)
			{
				this.a(ribbon);
				ribbon.H = false;
			}
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000BFAD File Offset: 0x0000A1AD
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public RibbonLayoutCollection Layouts
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000BFB8 File Offset: 0x0000A1B8
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0000BFF8 File Offset: 0x0000A1F8
		[Browsable(false)]
		[DefaultValue(null)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Localizable(true)]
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
					if (!this.k)
					{
						this.LoadLayoutFile(value);
						return;
					}
					this.a = value;
				}
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000C014 File Offset: 0x0000A214
		public RibbonLayout GetLayout()
		{
			RibbonLayout ribbonLayout = new RibbonLayout();
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			this.a(janusLayoutWriter);
			JanusLayoutWriter.StoreInLayout(global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ"), janusLayoutWriter, ribbonLayout);
			return ribbonLayout;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000C048 File Offset: 0x0000A248
		internal void a(JanusLayoutWriter A_1)
		{
			if (!this.g)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), this.g);
			}
			if (this.c.Length > 0)
			{
				A_1.AddValue(global::a.a("ᒪᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗᒷᓊᓖᓎ"), this.c);
			}
			if (this.ShouldSerializeBuiltInTextsData())
			{
				A_1.AddValue(global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ"), this.a);
			}
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓗᓝᓎᓡᓝᓞᓊᓕᒽᓊᓋᓜ"), this.a);
			}
			A_1.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓡᒶᓎᓗᓞ"), this.a);
			if (this.b.Length > 0)
			{
				A_1.AddValue(global::a.a("ᒭᓘᓌᓞᓖᓎᓗᓝᒷᓊᓖᓎ"), this.b);
			}
			if (this.ShouldSerializeForeColorDark())
			{
				A_1.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒭᓊᓛᓔ"), this.c);
			}
			if (this.ShouldSerializeForeColorLight())
			{
				A_1.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒵᓒᓐᓑᓝ"), this.b);
			}
			if (!this.HandlesTitleBar)
			{
				A_1.AddValue(global::a.a("ᒱᓊᓗᓍᓕᓎᓜᒽᓒᓝᓕᓎᒫᓊᓛ"), this.HandlesTitleBar);
			}
			if (this.a != 3)
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᒻᓘᓠᓜ"), this.a);
			}
			if (this.ShouldSerializeLargeImageSize())
			{
				A_1.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.b);
			}
			if (this.Minimized)
			{
				A_1.AddValue(global::a.a("ᒶᓒᓗᓒᓖᓒᓣᓎᓍ"), this.l);
			}
			if (!this.MinimumFormSize.IsEmpty)
			{
				A_1.AddValue(global::a.a("ᒶᓒᓗᓒᓖᓞᓖᒯᓘᓛᓖᒼᓒᓣᓎ"), this.d);
			}
			if (this.a != Office2007ColorScheme.Default)
			{
				A_1.AddValue(global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎ"), this.a);
			}
			if (!this.a.IsEmpty)
			{
				A_1.AddValue(global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓞᓜᓝᓘᓖᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒬᓘᓖᓖᓊᓗᓍᓜ"), this.a);
			}
			if (this.b.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒬᓞᓜᓝᓘᓖᓒᓣᓎᒵᓒᓜᓝ"), this.b);
			}
			if (this.a != QuickAccessPosition.AboveRibbon)
			{
				A_1.AddValue(global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒹᓘᓜᓒᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒽᓊᓋᒲᓗᓍᓎᓡ"), this.a.b());
			}
			if (!this.ShowCaptionBar)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒬᓊᓙᓝᓒᓘᓗᒫᓊᓛ"), this.o);
			}
			if (!this.ShowControlBoxButton)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒬᓘᓗᓝᓛᓘᓕᒫᓘᓡᒫᓞᓝᓝᓘᓗ"), this.ShowControlBoxButton);
			}
			if (!this.j)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒬᓞᓜᓝᓘᓖᓒᓣᓎᒫᓞᓝᓝᓘᓗ"), this.j);
			}
			if (!this.B)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒺᓞᓒᓌᓔᒬᓞᓜᓝᓘᓖᓒᓣᓎᒶᓎᓗᓞ"), this.B);
			}
			if (this.d)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒼᓑᓘᓛᓝᓌᓞᓝᒲᓗᒽᓘᓘᓕᒽᓒᓙᓜ"), this.d);
			}
			if (!this.c)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), this.c);
			}
			if (this.ShouldSerializeSmallImageSize())
			{
				A_1.AddValue(global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.a);
			}
			if (this.k != 9000)
			{
				A_1.AddValue(global::a.a("ᒼᓞᓙᓎᓛᒽᓒᓙᒭᓎᓕᓊᓢ"), this.k);
			}
			if (this.g != 210)
			{
				A_1.AddValue(global::a.a("ᒼᓞᓙᓎᓛᒽᓒᓙᓀᓒᓍᓝᓑ"), this.g);
			}
			if (this.c != 34)
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᒶᓒᓗᓀᓒᓍᓝᓑ"), this.c);
			}
			if (this.l != -1)
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᒼᓝᓛᓒᓙᒱᓎᓒᓐᓑᓝ"), this.l);
			}
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᓜ"), this.a);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒽᓒᓝᓕᓎᒫᓊᓛᒯᓘᓗᓝ"), this.a);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), this.a);
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000C4EC File Offset: 0x0000A6EC
		internal void a(JanusLayoutReader A_1)
		{
			this.g = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), typeof(bool), true);
			PropertyValue propertyValue = A_1[global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			propertyValue = A_1[global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓡᒶᓎᓗᓞ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			this.k = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓞᓙᓎᓛᒽᓒᓙᒭᓎᓕᓊᓢ"), typeof(int), 9000);
			this.b = (Size)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), new Size(32, 32));
			this.a = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓝᓎᓖᒻᓘᓠᓜ"), typeof(int), 3);
			this.a = (QuickAccessPosition)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒹᓘᓜᓒᓝᓒᓘᓗ"), typeof(QuickAccessPosition), QuickAccessPosition.AboveRibbon);
			this.j = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒬᓞᓜᓝᓘᓖᓒᓣᓎᒫᓞᓝᓝᓘᓗ"), typeof(bool), true);
			this.d = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒼᓑᓘᓛᓝᓌᓞᓝᒲᓗᒽᓘᓘᓕᒽᓒᓙᓜ"), typeof(bool), false);
			this.c = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), typeof(bool), true);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), new Size(16, 16));
			this.g = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓞᓙᓎᓛᒽᓒᓙᓀᓒᓍᓝᓑ"), typeof(int), 210);
			this.c = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓊᓋᒶᓒᓗᓀᓒᓍᓝᓑ"), typeof(int), 34);
			this.c = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
			this.b = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓘᓌᓞᓖᓎᓗᓝᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
			this.c = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒭᓊᓛᓔ"), typeof(Color), this.a.dn);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒵᓒᓐᓑᓝ"), typeof(Color), this.a.dm);
			this.x = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓊᓗᓍᓕᓎᓜᒽᓒᓝᓕᓎᒫᓊᓛ"), typeof(bool), true);
			this.l = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓒᓗᓒᓖᓒᓣᓎᓍ"), typeof(bool), false);
			this.d = (Size)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓒᓗᓒᓖᓞᓖᒯᓘᓛᓖᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			this.a = (Office2007ColorScheme)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎ"), typeof(Office2007ColorScheme), Office2007ColorScheme.Default);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓞᓜᓝᓘᓖᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.o = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒬᓊᓙᓝᓒᓘᓗᒫᓊᓛ"), typeof(bool), true);
			this.p = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒬᓘᓗᓝᓛᓘᓕᒫᓘᓡᒫᓞᓝᓝᓘᓗ"), typeof(bool), true);
			this.a = (Font)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓒᓝᓕᓎᒫᓊᓛᒯᓘᓗᓝ"), typeof(Font), null);
			this.l = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓊᓋᒼᓝᓛᓒᓙᒱᓎᓒᓐᓑᓝ"), typeof(int), -1);
			this.B = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒺᓞᓒᓌᓔᒬᓞᓜᓝᓘᓖᓒᓣᓎᒶᓎᓗᓞ"), typeof(bool), true);
			object propertyValue2 = JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), typeof(bool), null);
			if (propertyValue2 != null)
			{
				this.a = new bool?((bool)propertyValue2);
			}
			else
			{
				this.a = null;
			}
			this.e(A_1);
			this.d(A_1);
			this.c(A_1);
			this.b(A_1);
			if (this.a != null)
			{
				this.a.b(false);
			}
			this.a = null;
			int num = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒽᓊᓋᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.Q();
			this.C();
			this.G();
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000CA54 File Offset: 0x0000AC54
		private void b(JanusLayoutReader A_1)
		{
			PropertyValue propertyValue = A_1[global::a.a("ᒽᓊᓋᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
				return;
			}
			for (int i = 0; i < this.a.Count; i++)
			{
				this.a[i].Dispose();
				i--;
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000CAB0 File Offset: 0x0000ACB0
		private void c(JanusLayoutReader A_1)
		{
			PropertyValue propertyValue = A_1[global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒬᓞᓜᓝᓘᓖᓒᓣᓎᒵᓒᓜᓝ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b);
				return;
			}
			this.b.Clear();
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000CAEC File Offset: 0x0000ACEC
		private void d(JanusLayoutReader A_1)
		{
			PropertyValue propertyValue = A_1[global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒬᓘᓖᓖᓊᓗᓍᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
				return;
			}
			this.a.Clear();
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000CB28 File Offset: 0x0000AD28
		private void e(JanusLayoutReader A_1)
		{
			PropertyValue propertyValue = A_1[global::a.a("ᒬᓘᓗᓝᓎᓡᓝᓞᓊᓕᒽᓊᓋᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
				return;
			}
			for (int i = 0; i < this.a.Count; i++)
			{
				this.a[i].Dispose();
				i--;
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000CB81 File Offset: 0x0000AD81
		private void a(Rectangle A_1)
		{
			if (this.A)
			{
				return;
			}
			if (this.a == null)
			{
				return;
			}
			this.a(this.a.Graphics, A_1);
			this.A = true;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000CBAE File Offset: 0x0000ADAE
		protected override void OnInvalidated(InvalidateEventArgs e)
		{
			this.A = false;
			base.OnInvalidated(e);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000CBC0 File Offset: 0x0000ADC0
		private void at()
		{
			this.DoubleBuffered = false;
			if (!base.IsHandleCreated)
			{
				return;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			Rectangle bounds = base.Bounds;
			if (bounds.Width <= 0 || bounds.Height <= 0)
			{
				return;
			}
			BufferedGraphicsManager.Current.MaximumBuffer = new Size(base.Bounds.Width + 1, base.Bounds.Height + 1);
			bounds.Location = new Point(0, 0);
			Graphics targetGraphics = base.CreateGraphics();
			this.a = BufferedGraphicsManager.Current.Allocate(targetGraphics, bounds);
			this.A = false;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000CC70 File Offset: 0x0000AE70
		protected override void Dispose(bool disposing)
		{
			if (this.D && !base.DesignMode)
			{
				this.SaveComponentSettings();
			}
			this.J = true;
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			this.ae();
			if (this.a != null)
			{
				this.a.CommandClick -= this.b;
				this.a.Dispose();
			}
			VisualStyleManager.Office2007DefaultChanged -= this.f;
			this.X();
			for (int i = 0; i < this.QuickAccessCommands.Count; i++)
			{
				this.QuickAccessCommands[i].a(null);
				this.QuickAccessCommands[i].a = null;
				this.QuickAccessCommands[i].Dispose();
			}
			for (int j = 0; j < this.b.Count; j++)
			{
				this.b[j].a(null);
				this.b[j].a = null;
				this.b[j].Dispose();
			}
			for (int k = 0; k < this.Tabs.Count; k++)
			{
				this.Tabs[k].a(null);
				this.Tabs[k].Dispose();
			}
			for (int l = 0; l < this.ContextualTabs.Count; l++)
			{
				this.ContextualTabs[l].a = null;
				this.ContextualTabs[l].Dispose();
			}
			if (this.m() != null)
			{
				this.a(null);
			}
			if (this.a != null)
			{
				this.a = null;
			}
			if (this.b != null)
			{
				try
				{
					if (!this.b.J)
					{
						this.b.a(null);
					}
				}
				catch
				{
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000CE5C File Offset: 0x0000B05C
		private void au()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Ribbon));
			this.e = new ImageList(this.a);
			base.SuspendLayout();
			this.e.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓖᓕᒭᓎᓜᓒᓐᓗᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.e.TransparentColor = Color.Transparent;
			this.e.Images.SetKeyName(0, global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(1, global::a.a("ᒫᓞᓝᓝᓘᓗᒰᓛᓘᓞᓙᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(2, global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(3, global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(4, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(5, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓘᓡᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(6, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒭᓛᓘᓙᒭᓘᓠᓗᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(7, global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(8, global::a.a("ᒭᓎᓕᓎᓝᓎᒛᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(9, global::a.a("ᒮᓍᓒᓝᒫᓘᓡᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(10, global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(11, global::a.a("ᒵᓊᓋᓎᓕᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(12, global::a.a("ᒶᓘᓟᓎᒭᓘᓠᓗᒗᓒᓌᓘ"));
			this.e.Images.SetKeyName(13, global::a.a("ᒶᓘᓟᓎᒾᓙᒗᓒᓌᓘ"));
			this.Dock = DockStyle.Top;
			base.ResumeLayout(false);
		}

		// Token: 0x04000023 RID: 35
		internal const string _Deleted;

		// Token: 0x04000024 RID: 36
		internal const string $FD$230;

		// Token: 0x04000025 RID: 37
		internal RibbonDesigner a;

		// Token: 0x04000026 RID: 38
		private CommandCollection a;

		// Token: 0x04000027 RID: 39
		private CommandCollection b;

		// Token: 0x04000028 RID: 40
		private ControlBoxMenu a;

		// Token: 0x04000029 RID: 41
		private RibbonTabCollection a;

		// Token: 0x0400002A RID: 42
		private RibbonContextualTabCollection a;

		// Token: 0x0400002B RID: 43
		private List<RibbonContextualTab> a;

		// Token: 0x0400002C RID: 44
		private Size a;

		// Token: 0x0400002D RID: 45
		private Size b;

		// Token: 0x0400002E RID: 46
		private int a;

		// Token: 0x0400002F RID: 47
		private bool? a;

		// Token: 0x04000030 RID: 48
		private int b;

		// Token: 0x04000031 RID: 49
		private ImageList a;

		// Token: 0x04000032 RID: 50
		private ImageList b;

		// Token: 0x04000033 RID: 51
		internal JNSW a;

		// Token: 0x04000034 RID: 52
		internal JNSCM a;

		// Token: 0x04000035 RID: 53
		internal JNSCV a;

		// Token: 0x04000036 RID: 54
		private bool a;

		// Token: 0x04000037 RID: 55
		private bool b;

		// Token: 0x04000038 RID: 56
		private bool c = true;

		// Token: 0x04000039 RID: 57
		private int c;

		// Token: 0x0400003A RID: 58
		private RibbonTab a;

		// Token: 0x0400003B RID: 59
		internal JNSDG a;

		// Token: 0x0400003C RID: 60
		private int d;

		// Token: 0x0400003D RID: 61
		internal int e;

		// Token: 0x0400003E RID: 62
		private Rectangle a;

		// Token: 0x0400003F RID: 63
		private Form a;

		// Token: 0x04000040 RID: 64
		internal JNSR a;

		// Token: 0x04000041 RID: 65
		private JNSAM a;

		// Token: 0x04000042 RID: 66
		private int f;

		// Token: 0x04000043 RID: 67
		private int g;

		// Token: 0x04000044 RID: 68
		private CommandBase a;

		// Token: 0x04000045 RID: 69
		private bool d;

		// Token: 0x04000046 RID: 70
		internal JanusSuperTip a;

		// Token: 0x04000047 RID: 71
		private JNSD a;

		// Token: 0x04000048 RID: 72
		private JNSD b;

		// Token: 0x04000049 RID: 73
		private IList<JNSCY> a;

		// Token: 0x0400004A RID: 74
		internal int h;

		// Token: 0x0400004B RID: 75
		private bool e;

		// Token: 0x0400004C RID: 76
		private JNSD c;

		// Token: 0x0400004D RID: 77
		private string a;

		// Token: 0x0400004E RID: 78
		private bool f;

		// Token: 0x0400004F RID: 79
		private DropDownCommand a;

		// Token: 0x04000050 RID: 80
		private object a;

		// Token: 0x04000051 RID: 81
		private Timer a;

		// Token: 0x04000052 RID: 82
		private int i;

		// Token: 0x04000053 RID: 83
		private bool g;

		// Token: 0x04000054 RID: 84
		private Ribbon a;

		// Token: 0x04000055 RID: 85
		internal Ribbon b;

		// Token: 0x04000056 RID: 86
		private ImageList c;

		// Token: 0x04000057 RID: 87
		private ImageList d;

		// Token: 0x04000058 RID: 88
		private bool h;

		// Token: 0x04000059 RID: 89
		private Ribbon c;

		// Token: 0x0400005A RID: 90
		internal JNSCP a;

		// Token: 0x0400005B RID: 91
		internal Rectangle b;

		// Token: 0x0400005C RID: 92
		private bool i;

		// Token: 0x0400005D RID: 93
		private Form b;

		// Token: 0x0400005E RID: 94
		private bool j;

		// Token: 0x0400005F RID: 95
		private RibbonLicenseProvider.a a;

		// Token: 0x04000060 RID: 96
		private BuiltInTextList a;

		// Token: 0x04000061 RID: 97
		private RibbonLayout a;

		// Token: 0x04000062 RID: 98
		private RibbonLayout b;

		// Token: 0x04000063 RID: 99
		private RibbonLayoutCollection a;

		// Token: 0x04000064 RID: 100
		private bool k;

		// Token: 0x04000065 RID: 101
		private QuickAccessPosition a;

		// Token: 0x04000066 RID: 102
		private Stream a;

		// Token: 0x04000067 RID: 103
		private bool l;

		// Token: 0x04000068 RID: 104
		private bool m;

		// Token: 0x04000069 RID: 105
		internal JNSBJ a;

		// Token: 0x0400006A RID: 106
		internal RibbonContextMenu a;

		// Token: 0x0400006B RID: 107
		internal int j;

		// Token: 0x0400006C RID: 108
		internal bool n;

		// Token: 0x0400006D RID: 109
		private bool o;

		// Token: 0x0400006E RID: 110
		private bool p;

		// Token: 0x0400006F RID: 111
		private Size c;

		// Token: 0x04000070 RID: 112
		private bool q;

		// Token: 0x04000071 RID: 113
		private Office2007ColorScheme a;

		// Token: 0x04000072 RID: 114
		private Color a;

		// Token: 0x04000073 RID: 115
		private bool r;

		// Token: 0x04000074 RID: 116
		internal bool s;

		// Token: 0x04000075 RID: 117
		internal bool t;

		// Token: 0x04000076 RID: 118
		private bool u;

		// Token: 0x04000077 RID: 119
		private bool v;

		// Token: 0x04000078 RID: 120
		private Size d;

		// Token: 0x04000079 RID: 121
		private Color b;

		// Token: 0x0400007A RID: 122
		private Color c;

		// Token: 0x0400007B RID: 123
		internal JNSAY a;

		// Token: 0x0400007C RID: 124
		internal bool w;

		// Token: 0x0400007D RID: 125
		private bool x;

		// Token: 0x0400007E RID: 126
		private string b;

		// Token: 0x0400007F RID: 127
		private string c;

		// Token: 0x04000080 RID: 128
		private Font a;

		// Token: 0x04000081 RID: 129
		private Timer b;

		// Token: 0x04000082 RID: 130
		private bool y;

		// Token: 0x04000083 RID: 131
		private bool z;

		// Token: 0x04000084 RID: 132
		private BufferedGraphics a;

		// Token: 0x04000085 RID: 133
		private bool A;

		// Token: 0x04000086 RID: 134
		private int k;

		// Token: 0x04000087 RID: 135
		private int l;

		// Token: 0x04000088 RID: 136
		private bool B;

		// Token: 0x04000089 RID: 137
		private ControlBoxDoubleClickAction a;

		// Token: 0x0400008A RID: 138
		private static readonly object b = new object();

		// Token: 0x0400008B RID: 139
		private static bool C;

		// Token: 0x0400008C RID: 140
		private JanusApplicationSettings a;

		// Token: 0x0400008D RID: 141
		private bool D;

		// Token: 0x0400008E RID: 142
		private string d;

		// Token: 0x0400008F RID: 143
		private bool E = true;

		// Token: 0x04000090 RID: 144
		private bool F;

		// Token: 0x04000091 RID: 145
		private static readonly object c = new object();

		// Token: 0x04000092 RID: 146
		private static readonly object d = new object();

		// Token: 0x04000093 RID: 147
		private static readonly object e = new object();

		// Token: 0x04000094 RID: 148
		private static readonly object f = new object();

		// Token: 0x04000095 RID: 149
		private static readonly object g = new object();

		// Token: 0x04000096 RID: 150
		private static readonly object h = new object();

		// Token: 0x04000097 RID: 151
		private static readonly object i = new object();

		// Token: 0x04000098 RID: 152
		private static readonly object j = new object();

		// Token: 0x04000099 RID: 153
		private static readonly object k = new object();

		// Token: 0x0400009A RID: 154
		private static readonly object l = new object();

		// Token: 0x0400009B RID: 155
		private static readonly object m = new object();

		// Token: 0x0400009C RID: 156
		private static readonly object n = new object();

		// Token: 0x0400009D RID: 157
		private static readonly object o = new object();

		// Token: 0x0400009E RID: 158
		private static readonly object p = new object();

		// Token: 0x0400009F RID: 159
		private static readonly object q = new object();

		// Token: 0x040000A0 RID: 160
		private static readonly object r = new object();

		// Token: 0x040000A1 RID: 161
		private static readonly object s = new object();

		// Token: 0x040000A2 RID: 162
		private static readonly object t = new object();

		// Token: 0x040000A3 RID: 163
		private EventHandler a;

		// Token: 0x040000A4 RID: 164
		private EventHandler b;

		// Token: 0x040000A5 RID: 165
		private EventHandler c;

		// Token: 0x040000A6 RID: 166
		private bool G = true;

		// Token: 0x040000A7 RID: 167
		internal bool H;

		// Token: 0x040000A8 RID: 168
		internal bool I;

		// Token: 0x040000A9 RID: 169
		private IContainer a;

		// Token: 0x040000AA RID: 170
		internal bool J;

		// Token: 0x040000AB RID: 171
		internal ImageList e;
	}
}
