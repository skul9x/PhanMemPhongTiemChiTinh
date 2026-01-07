using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Dock.Internal;
using Janus.Windows.UI.Internal;
using Janus.Windows.UI.StatusBar;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000011 RID: 17
	[ToolboxItem(true)]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[ProvideProperty("ContextMenu", typeof(Component))]
	[Designer(typeof(CommandManagerDesigner))]
	[DefaultEvent("CommandClick")]
	public class UICommandManager : Component, JNSA, IFormatStyleOwner, JNSS, ISupportInitialize, IJanusXmlLayoutsSupport, IMessageFilter, IExtenderProvider, ISupportVisualStyles, IPersistComponentSettings
	{
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00013E98 File Offset: 0x00012098
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00013E9B File Offset: 0x0001209B
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x00013E9E File Offset: 0x0001209E
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00013EA1 File Offset: 0x000120A1
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a(reader);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00013EAA File Offset: 0x000120AA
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

		// Token: 0x060003EA RID: 1002 RVA: 0x00013EEA File Offset: 0x000120EA
		void ISupportInitialize.BeginInit()
		{
			this.e = true;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00013EF4 File Offset: 0x000120F4
		void ISupportInitialize.EndInit()
		{
			try
			{
				if (this.e)
				{
					this.e = false;
					if (this.a != null)
					{
						this.LayoutStream = this.a;
						this.a = null;
					}
					if (this.a != null)
					{
						this.b(this.a);
					}
					if (this.c != null && this.c.v())
					{
						this.b(this.c);
					}
					if (this.d != null && this.d.v())
					{
						this.b(this.d);
					}
					if (this.b != null && this.b.v())
					{
						this.b(this.b);
					}
					foreach (object obj in this.a)
					{
						UICommand uicommand = (UICommand)obj;
						if (uicommand.BaseCommand != null)
						{
							throw new InvalidOperationException(global::a.a("ᒪᒉᓌᓘᓖᓖᓊᓗᓍᒉᓠᓒᓝᓑᒉᓊᒉᒫᓊᓜᓎᒬᓘᓖᓖᓊᓗᓍᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"));
						}
						if (!this.b(uicommand, uicommand.Key))
						{
							throw new ArgumentException(string.Format(global::a.a("ᒪᒉᒬᓘᓖᓖᓊᓗᓍᒉᓠᓒᓝᓑᒉᓔᓎᓢᒉᒐᓤᒙᓦᒐᒉᓊᓕᓛᓎᓊᓍᓢᒉᓎᓡᓒᓜᓝᒗ"), uicommand.Key));
						}
					}
					foreach (object obj2 in this.Commands)
					{
						UICommand a_ = (UICommand)obj2;
						this.a(a_);
					}
					foreach (object obj3 in this.a)
					{
						UICommandBar uicommandBar = (UICommandBar)obj3;
						if (!this.a(uicommandBar, uicommandBar.Key))
						{
							throw new ArgumentException(string.Format(global::a.a("ᒪᒉᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒉᓠᓒᓝᓑᒉᓔᓎᓢᒉᒐᓤᒙᓦᒐᒉᓊᓕᓛᓎᓊᓍᓢᒉᓎᓡᓒᓜᓝᒗ"), uicommandBar.Key));
						}
						uicommandBar.b();
					}
					foreach (object obj4 in this.a)
					{
						UIContextMenu uicontextMenu = (UIContextMenu)obj4;
						if (!this.a(uicontextMenu, uicontextMenu.Key))
						{
							throw new ArgumentException(string.Format(global::a.a("ᒪᒉᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞᒉᓠᓒᓝᓑᒉᓔᓎᓢᒉᒐᓤᒙᓦᒐᒉᓊᓕᓛᓎᓊᓍᓢᒉᓎᓡᓒᓜᓝᒗ"), uicontextMenu.Key));
						}
						uicontextMenu.g();
					}
					this.e = true;
					this.TopRebar.p();
					if (this.a.Container == null)
					{
						this.a(this.a, global::a.a("ᒽᓘᓙᒻᓎᓋᓊᓛ"));
					}
					this.BottomRebar.p();
					if (this.b.Container == null)
					{
						this.a(this.b, global::a.a("ᒫᓘᓝᓝᓘᓖᒻᓎᓋᓊᓛ"));
					}
					this.LeftRebar.p();
					if (this.c.Container == null)
					{
						this.a(this.c, global::a.a("ᒵᓎᓏᓝᒻᓎᓋᓊᓛ"));
					}
					this.RightRebar.p();
					if (this.d.Container == null)
					{
						this.a(this.d, global::a.a("ᒻᓒᓐᓑᓝᒻᓎᓋᓊᓛ"));
					}
					this.e = false;
					this.r();
					this.SaveDefaults();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00014294 File Offset: 0x00012494
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0001429C File Offset: 0x0001249C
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

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x000142A5 File Offset: 0x000124A5
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x000142AD File Offset: 0x000124AD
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

		// Token: 0x060003F0 RID: 1008 RVA: 0x000142B6 File Offset: 0x000124B6
		void JNSA.OnCommandPopUp(CommandEventArgs e)
		{
			this.OnCommandPopup(e);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x000142BF File Offset: 0x000124BF
		void JNSA.OnCommandCloseUp(CommandEventArgs e)
		{
			this.OnCommandCloseUp(e);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x000142C8 File Offset: 0x000124C8
		void JNSA.OnCommandClosing(CommandClosingEventArgs e)
		{
			this.OnCommandClosing(e);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x000142D1 File Offset: 0x000124D1
		void JNSA.OnCommandAdded(JNSCI e)
		{
			if (!this.g)
			{
				this.a(e);
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x000142E2 File Offset: 0x000124E2
		void JNSA.OnCommandExpanded(CommandEventArgs e)
		{
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000142E4 File Offset: 0x000124E4
		void JNSA.OnCommandControlValueChanged(CommandEventArgs e)
		{
			if (!this.g)
			{
				this.OnCommandControlValueChanged(e);
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000142F5 File Offset: 0x000124F5
		void JNSA.OnCommandRemoved(JNSCI e)
		{
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000142F7 File Offset: 0x000124F7
		void JNSA.OnCommandHover(CommandEventArgs e)
		{
			this.OnCommandMouseHover(e);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00014300 File Offset: 0x00012500
		void JNSA.OnCommandMouseLeave(CommandEventArgs e)
		{
			this.OnCommandMouseLeave(e);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00014309 File Offset: 0x00012509
		void JNSA.OnCommandClicked(CommandEventArgs e)
		{
			if (this.a != null && this.a.P() == null)
			{
				this.d(null);
			}
			this.OnCommandClick(e);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0001432E File Offset: 0x0001252E
		void IFormatStyleOwner.PropertyChange()
		{
			this.r();
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00014336 File Offset: 0x00012536
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00014339 File Offset: 0x00012539
		void JNSA.OnCommandCollapsed(CommandEventArgs e)
		{
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0001433B File Offset: 0x0001253B
		void JNSA.OnInvalidateCommand()
		{
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00014340 File Offset: 0x00012540
		void JNSS.OnBarAdded(UICommandBar commandBar)
		{
			try
			{
				commandBar.a = this;
				if (base.DesignMode && base.Container != null && commandBar.Container == null)
				{
					base.Container.Add(commandBar);
				}
				if (!this.g)
				{
					commandBar.k = true;
					commandBar.DockStyle = commandBar.DockStyle;
					commandBar.c();
					CommandBarEventArgs commandBarEventArgs = new CommandBarEventArgs(commandBar);
					this.r = true;
					this.OnCommandBarAdded(commandBarEventArgs);
					this.r();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x000143CC File Offset: 0x000125CC
		void JNSS.OnBarRemoved(UICommandBar commandBar)
		{
			commandBar.a(null);
			commandBar.a(null);
			if (base.DesignMode && base.Container != null && commandBar.Container != null)
			{
				commandBar.Commands.f();
				for (int i = 0; i < commandBar.Commands.Count; i++)
				{
					UICommand uicommand = commandBar.Commands[i];
					uicommand.T();
				}
			}
			if (!this.g)
			{
				CommandBarEventArgs commandBarEventArgs = new CommandBarEventArgs(commandBar);
				this.r = true;
				this.OnCommandBarRemoved(commandBarEventArgs);
				this.r();
				commandBar.a = null;
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0001445D File Offset: 0x0001265D
		UICommandManager JNSS.GetCommandManagerOwner()
		{
			return this;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00014460 File Offset: 0x00012660
		void JNSS.Invalidate()
		{
			if (!this.g)
			{
				this.r = true;
				this.r();
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x00014477 File Offset: 0x00012677
		bool JNSS.IsInitializing
		{
			get
			{
				return this.f();
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0001447F File Offset: 0x0001267F
		bool JNSA.IsInitializing
		{
			get
			{
				return this.f();
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00014487 File Offset: 0x00012687
		ISite JNSA.OwnerSite
		{
			get
			{
				return base.Site;
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0001448F File Offset: 0x0001268F
		UICommandManager JNSA.GetCommandManager()
		{
			return this;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00014494 File Offset: 0x00012694
		ImageList JNSA.GetImageList(bool smallIcons, UICommand cmd)
		{
			if (smallIcons)
			{
				if (cmd != null && cmd.l() && this.a != null)
				{
					return this.a;
				}
				return this.b;
			}
			else
			{
				if (cmd != null && cmd.l() && this.c != null)
				{
					return this.c;
				}
				return this.d;
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x000144E8 File Offset: 0x000126E8
		internal JanusApplicationSettings a()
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

		// Token: 0x06000408 RID: 1032 RVA: 0x00014544 File Offset: 0x00012744
		public void LoadComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			if (this.e)
			{
				((ISupportInitialize)this).EndInit();
				MemoryStream memoryStream = new MemoryStream();
				this.SaveLayoutFile(memoryStream);
				byte[] defaultLayoutSettings = memoryStream.ToArray();
				this.a().DefaultLayoutSettings = defaultLayoutSettings;
				memoryStream.Close();
				memoryStream.Dispose();
			}
			byte[] layoutSettings = this.a().LayoutSettings;
			if (layoutSettings != null && layoutSettings.Length > 0)
			{
				MemoryStream memoryStream2 = new MemoryStream(layoutSettings);
				this.LoadLayoutFile(memoryStream2);
				memoryStream2.Close();
				memoryStream2.Dispose();
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000145C7 File Offset: 0x000127C7
		public void ResetComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			this.a().Reset();
			this.LoadComponentSettings();
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x000145E4 File Offset: 0x000127E4
		public void SaveComponentSettings()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.SaveLayoutFile(memoryStream);
			byte[] layoutSettings = memoryStream.ToArray();
			this.a().LayoutSettings = layoutSettings;
			this.a().Save();
			memoryStream.Close();
			memoryStream.Dispose();
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0001462A File Offset: 0x0001282A
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x00014632 File Offset: 0x00012832
		[DefaultValue(false)]
		[Description("Indicates whether the control should automatically persist its application settings properties.")]
		public bool SaveSettings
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

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0001463C File Offset: 0x0001283C
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x000146AB File Offset: 0x000128AB
		[Description("Gets or sets the value of the application settings key for the current instance of the control.")]
		public string SettingsKey
		{
			get
			{
				if ((this.a == null || this.a.Length == 0) && this.Site != null && this.Site.Name != null && this.Site.Name.Length > 0)
				{
					return this.Site.Name;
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

		// Token: 0x0600040F RID: 1039 RVA: 0x000146B4 File Offset: 0x000128B4
		protected override void Dispose(bool disposing)
		{
			if (this.a && !base.DesignMode)
			{
				this.SaveComponentSettings();
			}
			this.b = true;
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.Dispose();
				}
				if (this.a != null)
				{
					this.a = null;
				}
				if (this.a != null)
				{
					this.TopRebar.Dispose();
					this.a = null;
				}
				if (this.c != null)
				{
					this.LeftRebar.Dispose();
					this.c = null;
				}
				if (this.d != null)
				{
					this.RightRebar.Dispose();
					this.d = null;
				}
				if (this.b != null)
				{
					this.BottomRebar.Dispose();
					this.b = null;
				}
				this.a.f();
				for (int i = 0; i < this.a.Count; i++)
				{
					UICommand uicommand = this.a[i];
					uicommand.T();
				}
			}
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			if (this.a != null)
			{
				this.a.Resize -= this.h;
				this.a.ParentChanged -= this.g;
				this.a.Layout -= this.a;
				this.a.SystemColorsChanged -= this.b;
				this.a.HandleCreated -= this.g;
				this.a = null;
				if (this.a != null)
				{
					foreach (object obj in this.a.Controls)
					{
						Control control = (Control)obj;
						if (control is MdiClient)
						{
							JNSBY.b((MdiClient)control);
						}
					}
					this.a.MdiChildActivate -= this.f;
					this.a.ControlAdded -= this.b;
					this.a.ControlRemoved -= this.a;
					this.a.Activated -= this.e;
					this.a = null;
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
				}
			}
			if (this.a != null)
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj2 in this.a)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
					arrayList.Add(dictionaryEntry);
				}
				foreach (object obj3 in arrayList)
				{
					this.SetContextMenu((Component)((DictionaryEntry)obj3).Key, null);
				}
				this.a = null;
			}
			for (int j = 0; j < this.ContextMenus.Count; j++)
			{
				UIContextMenu uicontextMenu = this.a[j];
				uicontextMenu.Dispose();
				j--;
			}
			base.Events.Dispose();
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.a = null;
			}
			if (this.a != null)
			{
				this.a.a = null;
				this.a.CommandClick -= this.a;
				this.a.Dispose();
				this.a = null;
			}
			if (this.b != null)
			{
				try
				{
					if (!this.b.b)
					{
						this.b.a(null);
						this.b = null;
					}
				}
				catch
				{
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00014B04 File Offset: 0x00012D04
		private void a(UICommand A_1)
		{
			if (this.e)
			{
				return;
			}
			if (A_1.CommandType == CommandType.ComboBoxCommand && this.a != null && this.a.IsHandleCreated)
			{
				A_1.GetUIComboBox().BindingContext = this.a.BindingContext;
			}
			foreach (object obj in A_1.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.BaseCommand != null)
				{
					if (uicommand.BaseCommand.CommandManager == null)
					{
						this.Commands.Add(uicommand.BaseCommand);
					}
				}
				else if (uicommand.CommandType == CommandType.Separator)
				{
					uicommand.a(this.w());
				}
				else if (uicommand.Key.Length > 0)
				{
					UICommand uicommand2 = this.Commands.b(uicommand.Key);
					if (uicommand2 != null)
					{
						uicommand.a(uicommand2);
					}
				}
				if (uicommand.BaseCommand == A_1)
				{
					throw new InvalidOperationException(global::a.a("ᒪᒉᓌᓘᓖᓖᓊᓗᓍᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓌᓑᓒᓕᓍᒉᓘᓏᒉᓒᓝᓜᒉᓋᓊᓜᓎᒉᓌᓘᓖᓖᓊᓗᓍ"));
				}
				this.a(uicommand);
			}
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00014C24 File Offset: 0x00012E24
		internal bool a(UICommand A_1, string A_2)
		{
			if (A_2.IndexOf(global::a.a("ᒉ")) != -1)
			{
				throw new ArgumentException(global::a.a("ᒲᓍᓎᓗᓝᓒᓏᓒᓎᓛᒉᒐ") + A_2 + global::a.a("ᒐᒉᓒᓜᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍ"));
			}
			if (A_2.IndexOf(global::a.a("ᒗ")) != -1)
			{
				throw new ArgumentException(global::a.a("ᒲᓍᓎᓗᓝᓒᓏᓒᓎᓛᒉᒐ") + A_2 + global::a.a("ᒐᒉᓒᓜᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍ"));
			}
			if (A_2.IndexOf(global::a.a("ᒖ")) != -1)
			{
				throw new ArgumentException(global::a.a("ᒲᓍᓎᓗᓝᓒᓏᓒᓎᓛᒉᒐ") + A_2 + global::a.a("ᒐᒉᓒᓜᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍ"));
			}
			if (!this.a.a(A_1, A_2, true))
			{
				return false;
			}
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (!uicommandBar.Commands.a(A_1, A_2, false))
				{
					return false;
				}
			}
			foreach (object obj2 in this.a)
			{
				UIContextMenu uicontextMenu = (UIContextMenu)obj2;
				if (!uicontextMenu.Commands.a(A_1, A_2, false))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00014D98 File Offset: 0x00012F98
		bool IExtenderProvider.CanExtend(object target)
		{
			if (target is Control)
			{
				if (!(target is UICommandBar) && !(target is UIRebar) && !(target is JNSAV))
				{
					return true;
				}
			}
			else if (target is NotifyIcon)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00014DC7 File Offset: 0x00012FC7
		[Editor(typeof(ContextMenuEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ContextMenuConverter))]
		[DefaultValue(null)]
		public UIContextMenu GetContextMenu(Component component)
		{
			if (this.a != null && this.a.Contains(component))
			{
				return (UIContextMenu)this.a[component];
			}
			return null;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00014DF2 File Offset: 0x00012FF2
		internal ContextMenu b()
		{
			if (this.a == null)
			{
				this.a = new ContextMenu();
			}
			return this.a;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00014E10 File Offset: 0x00013010
		[Editor(typeof(ContextMenuEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ContextMenuConverter))]
		public void SetContextMenu(Component component, UIContextMenu ctMenu)
		{
			if (component != null)
			{
				if (this.a == null)
				{
					this.a = new Hashtable();
				}
				if (this.a.Contains(component))
				{
					if (component is Control && ((Control)component).ContextMenu == this.b())
					{
						((Control)component).ContextMenu = null;
					}
					this.a.Remove(component);
					this.SetContextMenu(component, null);
				}
				try
				{
					if (ctMenu != null)
					{
						this.a.Add(component, ctMenu);
						if (component is Control)
						{
							if (component is TextBox)
							{
								((Control)component).ContextMenu = this.b();
							}
							((Control)component).MouseUp += this.b;
							((Control)component).MouseDown += this.a;
							((Control)component).KeyUp += this.a;
						}
						else if (component is NotifyIcon)
						{
							((NotifyIcon)component).MouseUp += this.b;
						}
					}
					else if (component is Control)
					{
						((Control)component).MouseUp -= this.b;
						((Control)component).MouseDown -= this.a;
						((Control)component).KeyUp -= this.a;
					}
					else if (component is NotifyIcon)
					{
						((NotifyIcon)component).MouseUp -= this.b;
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00014FB0 File Offset: 0x000131B0
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null && this.a.Count > 0 && A_1 is Control && A_2.Button == MouseButtons.Right && this.a != null && this.a.ContainsKey(A_1 as Component))
			{
				UIContextMenu uicontextMenu = (UIContextMenu)this.a[A_1 as Component];
				if (uicontextMenu != null)
				{
					uicontextMenu.a(true);
				}
			}
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00015024 File Offset: 0x00013224
		private void b(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null && this.a.Count > 0)
			{
				if (A_1 is Control)
				{
					if (A_2.Button != MouseButtons.Right || this.a == null || !this.a.ContainsKey(A_1 as Component))
					{
						return;
					}
					UIContextMenu uicontextMenu = (UIContextMenu)this.a[A_1 as Component];
					if (uicontextMenu == null || !uicontextMenu.c())
					{
						return;
					}
					uicontextMenu.a(false);
					try
					{
						Control control = A_1 as Control;
						ContextMenu contextMenu = null;
						if (control != null)
						{
							contextMenu = control.ContextMenu;
							control.ContextMenu = null;
						}
						uicontextMenu.Show(A_1 as Control);
						if (control != null)
						{
							control.ContextMenu = contextMenu;
						}
						return;
					}
					catch
					{
						return;
					}
				}
				if (A_1 is Component)
				{
					this.a(A_1 as Component);
				}
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0001510C File Offset: 0x0001330C
		private void a(object A_1, KeyEventArgs A_2)
		{
			if (A_2.KeyData == Keys.Apps && this.a != null && this.a.ContainsKey(A_1))
			{
				UIContextMenu uicontextMenu = (UIContextMenu)this.a[A_1];
				if (uicontextMenu != null)
				{
					Point empty = Point.Empty;
					if (A_1 is TextBoxBase)
					{
						JNSBI.j j = default(JNSBI.j);
						if (JNSBI.a(ref j))
						{
							empty.X = j.a;
							empty.Y = j.b;
						}
					}
					Control control = A_1 as Control;
					if (empty.IsEmpty)
					{
						empty.X = control.Width / 2;
						empty.Y = control.Height / 2;
					}
					uicontextMenu.Show(control, empty);
				}
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x000151C8 File Offset: 0x000133C8
		private bool a(Control A_1)
		{
			if (this.c() != null)
			{
				foreach (object obj in this.c())
				{
					Control control = (Control)obj;
					IntPtr handle = control.Handle;
					if (control is ITextBoxOwner)
					{
						ITextBoxOwner textBoxOwner = (ITextBoxOwner)control;
						if (textBoxOwner.TextBoxControl == null)
						{
							continue;
						}
						handle = textBoxOwner.TextBoxControl.Handle;
					}
					if (handle == A_1.Handle)
					{
						this.EditContextMenu.a(A_1);
						JNSBD.a(A_1);
						this.EditContextMenu.Show(A_1);
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0001528C File Offset: 0x0001348C
		private bool a(Component A_1)
		{
			if (this.a != null && this.a.ContainsKey(A_1))
			{
				UIContextMenu uicontextMenu = (UIContextMenu)this.a[A_1];
				if (uicontextMenu != null)
				{
					if (A_1 is Control)
					{
						uicontextMenu.Show(A_1 as Control);
					}
					else
					{
						uicontextMenu.Show(null);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x000152E4 File Offset: 0x000134E4
		private ArrayList c()
		{
			return this.EditContextMenu.a;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x000152F4 File Offset: 0x000134F4
		public UICommandManager(IContainer container)
		{
			this.e();
			try
			{
				this.h();
				this.i();
				if (container != null)
				{
					container.Add(this);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x000153D0 File Offset: 0x000135D0
		internal UIBarsLicenseProvider.b d()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x000153E8 File Offset: 0x000135E8
		private void e()
		{
			if (UICommandManager.d)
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
						LicenseManager.LockContext(UICommandManager.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UICommandManager), this);
						if (this.a != null)
						{
							UICommandManager.d = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UICommandManager.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UICommandManager), this);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x000154B0 File Offset: 0x000136B0
		internal bool f()
		{
			return this.e;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x000154B8 File Offset: 0x000136B8
		internal bool g()
		{
			return this.f;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x000154C0 File Offset: 0x000136C0
		internal void a(bool A_1)
		{
			this.f = A_1;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000154CC File Offset: 0x000136CC
		public UICommandManager()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				this.e();
			}
			this.h();
			this.i();
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0001559C File Offset: 0x0001379C
		private void h()
		{
			if (this.a == null)
			{
				this.a = new UIEditContextMenu(this);
				this.a.CommandClick += this.a;
			}
			this.a = Guid.NewGuid();
			this.a = new UICommandBarsLayoutCollection(this);
			this.a = new UICommandCollection(this);
			this.a = new UICommandBarCollection(this);
			this.a = new UIContextMenuCollection(this);
			this.a = new UICommandCategoryCollection(this);
			this.a = new JNSAP();
			this.m = true;
			VisualStyleManager.Office2007DefaultChanged += this.a;
			this.y();
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00015644 File Offset: 0x00013844
		private void a(object A_1, EventArgs A_2)
		{
			this.r();
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0001564C File Offset: 0x0001384C
		internal UIPopupSettings a(VisualStyle A_1)
		{
			UIPopupSettings uipopupSettings = new UIPopupSettings();
			bool flag = false;
			if (A_1 != this.VisualStyle)
			{
				this.a.a(A_1, this.o());
				flag = true;
			}
			uipopupSettings.StateStyles.FormatStyle.BackColor = this.a.i;
			uipopupSettings.ImageAreaFormatStyle.BackColor = this.a.e;
			uipopupSettings.ImageAreaFormatStyle.BackColorGradient = this.a.f;
			uipopupSettings.InfrequentItemsFormatStyle.BackColor = this.a.g;
			uipopupSettings.InfrequentItemsFormatStyle.BackColorGradient = this.a.h;
			uipopupSettings = uipopupSettings.a(this.PopupSettings, this.b(this.VisualStyle));
			if (A_1 == VisualStyle.Standard)
			{
				uipopupSettings.StateStyles.HotFormatStyle.BackColor = JNSBD.a(ColorName.Highlight, this.o());
				uipopupSettings.StateStyles.HotFormatStyle.ForeColor = JNSBD.a(ColorName.HighlightText, this.o());
			}
			if (flag)
			{
				this.a.a(this.VisualStyle, this.o());
			}
			return uipopupSettings;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00015764 File Offset: 0x00013964
		internal UIStateStyles b(VisualStyle A_1)
		{
			UIStateStyles uistateStyles = new UIStateStyles();
			bool flag = false;
			if (A_1 != this.VisualStyle)
			{
				this.a.a(A_1, this.o());
				flag = true;
			}
			uistateStyles.DisabledFormatStyle.ForeColor = JNSBD.a(ColorName.GrayText, this.o());
			uistateStyles.HotFormatStyle.BackColor = this.a.m;
			uistateStyles.PressedFormatStyle.BackColor = this.a.n;
			uistateStyles.SelectedFormatStyle.BackColor = this.a.o;
			uistateStyles = uistateStyles.a(this.CommandsStateStyles);
			if (flag)
			{
				this.a.a(this.VisualStyle, this.o());
			}
			return uistateStyles;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00015818 File Offset: 0x00013A18
		internal UIFormatStyle a(PredefinedStyle A_1)
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			switch (A_1)
			{
			case PredefinedStyle.Rebar:
				uiformatStyle.BackColor = this.a.k;
				uiformatStyle.BackColorGradient = this.a.l;
				break;
			case PredefinedStyle.CommandBar:
				uiformatStyle.BackColor = this.a.a;
				uiformatStyle.BackColorGradient = this.a.b;
				break;
			}
			return uiformatStyle;
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00015886 File Offset: 0x00013A86
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x00015890 File Offset: 0x00013A90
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
						IExtenderProviderService extenderProviderService = (IExtenderProviderService)base.Site.GetService(typeof(IExtenderProviderService));
						if (extenderProviderService != null && this.EditContextMenu != null)
						{
							extenderProviderService.RemoveExtenderProvider(this.EditContextMenu);
						}
						IComponentChangeService componentChangeService = (IComponentChangeService)base.Site.GetService(typeof(IComponentChangeService));
						if (componentChangeService != null)
						{
							componentChangeService.ComponentRename -= this.a;
						}
					}
					base.Site = value;
					if (value != null)
					{
						IExtenderProviderService extenderProviderService2 = (IExtenderProviderService)value.GetService(typeof(IExtenderProviderService));
						if (extenderProviderService2 != null && this.EditContextMenu != null)
						{
							extenderProviderService2.AddExtenderProvider(this.EditContextMenu);
						}
						IComponentChangeService componentChangeService2 = (IComponentChangeService)value.GetService(typeof(IComponentChangeService));
						if (componentChangeService2 != null)
						{
							componentChangeService2.ComponentRename += this.a;
						}
					}
				}
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00015978 File Offset: 0x00013B78
		private void a(object A_1, ComponentRenameEventArgs A_2)
		{
			if (A_2.Component is UICommand)
			{
				UICommand uicommand = (UICommand)A_2.Component;
				if (!this.a(uicommand, A_2.NewName))
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᒉᓌᓘᓖᓙᓘᓗᓎᓗᓝᒉᓗᓊᓖᓎᓍᒉᒐ") + A_2.NewName + global::a.a("ᒐᒗᒉᒬᓘᓖᓙᓘᓗᓎᓗᓝᓜᒉᓖᓞᓜᓝᒉᓑᓊᓟᓎᒉᓞᓗᓒᓚᓞᓎᒉᓗᓊᓖᓎᓜᒕᒉᓊᓗᓍᒉᓗᓊᓖᓎᓜᒉᓖᓞᓜᓝᒉᓋᓎᒉᓌᓊᓜᓎᒖᓒᓗᓜᓎᓗᓜᓒᓝᓒᓟᓎᒗᒉᒉᒪᒉᓗᓊᓖᓎᒉᓊᓕᓜᓘᒉᓌᓊᓗᓗᓘᓝᒉᓌᓘᓗᓏᓕᓒᓌᓝᒉᓠᓒᓝᓑᒉᓝᓑᓎᒉᓗᓊᓖᓎᒉᓘᓏᒉᓊᓗᓢᒉᓌᓘᓖᓙᓘᓗᓎᓗᓝᒉᓒᓗᒉᓊᓗᒉᓒᓗᓑᓎᓛᓒᓝᓎᓍᒉᓌᓕᓊᓜᓜᒗ"));
				}
				if (uicommand.CommandManager == this)
				{
					uicommand.g();
				}
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x000159E1 File Offset: 0x00013BE1
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public UIEditContextMenu EditContextMenu
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x000159E9 File Offset: 0x00013BE9
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x000159F1 File Offset: 0x00013BF1
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public Guid Id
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

		// Token: 0x0600042E RID: 1070 RVA: 0x00015A08 File Offset: 0x00013C08
		public static string GetUIVersionString()
		{
			string localPath = new Uri(typeof(UICommandManager).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00015A41 File Offset: 0x00013C41
		private void i()
		{
			this.a = new Container();
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00015A4E File Offset: 0x00013C4E
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x00015A58 File Offset: 0x00013C58
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[DefaultValue(null)]
		public UICommandBarsLayout CurrentLayout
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
							if (!this.e)
							{
								this.j();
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

		// Token: 0x06000432 RID: 1074 RVA: 0x00015B20 File Offset: 0x00013D20
		private void j()
		{
			this.b = this.a;
			UICommandBarsLayout uicommandBarsLayout = null;
			if (this.a != null)
			{
				uicommandBarsLayout = this.a.a();
			}
			if (uicommandBarsLayout == null || uicommandBarsLayout.LayoutString == global::a.a(""))
			{
				this.a(new JanusLayoutReader());
			}
			else
			{
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(uicommandBarsLayout);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this);
				}
				if (!this.e)
				{
					this.OnLayoutLoad(EventArgs.Empty);
				}
			}
			this.OnCurrentLayoutChanged(EventArgs.Empty);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00015BB8 File Offset: 0x00013DB8
		public void LoadLayout(UICommandBarsLayout layout)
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
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this);
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00015C10 File Offset: 0x00013E10
		public void LoadLayoutFile(Stream stream)
		{
			try
			{
				long num = DateTime.Now.Ticks;
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(stream);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ")];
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
					UICommandBarsLayout uicommandBarsLayout = this.a.b();
					if (uicommandBarsLayout != null)
					{
						this.CurrentLayout = uicommandBarsLayout;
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

		// Token: 0x06000435 RID: 1077 RVA: 0x00015CD8 File Offset: 0x00013ED8
		public void SaveLayoutFile(Stream stream)
		{
			UICommandManager uicommandManager = this.c;
			if (this.c != null)
			{
				this.a(null);
			}
			if (this.a != null)
			{
				this.a.Update();
			}
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒗᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ")
			}, true);
			janusLayoutWriter.FillStream(stream);
			if (uicommandManager != null)
			{
				this.a(uicommandManager);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x00015D48 File Offset: 0x00013F48
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public UICommandBarsLayoutCollection Layouts
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00015D50 File Offset: 0x00013F50
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x00015D90 File Offset: 0x00013F90
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(null)]
		[Browsable(false)]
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
					if (!this.e)
					{
						this.LoadLayoutFile(value);
						return;
					}
					this.a = value;
				}
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00015DAC File Offset: 0x00013FAC
		public UICommandBarsLayout GetLayout()
		{
			UICommandBarsLayout uicommandBarsLayout = new UICommandBarsLayout();
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			this.a(janusLayoutWriter);
			JanusLayoutWriter.StoreInLayout(global::a.a("ᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"), janusLayoutWriter, uicommandBarsLayout);
			return uicommandBarsLayout;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00015DE0 File Offset: 0x00013FE0
		internal void a(JanusLayoutWriter A_1)
		{
			UICommandManager uicommandManager = this.c;
			if (this.c != null)
			{
				this.a(null);
			}
			if (this.b != InheritableBoolean.Default)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒬᓕᓘᓜᓎ"), this.b);
			}
			if (this.a != InheritableBoolean.Default)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒬᓞᓜᓝᓘᓖᓒᓣᓎ"), this.a);
			}
			if (!this.u)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), this.u);
			}
			if (this.n)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓠᓊᓢᓜᒼᓑᓘᓠᒯᓞᓕᓕᒶᓎᓗᓞ"), this.n);
			}
			if (this.b != null)
			{
				A_1.AddValue(global::a.a("ᒫᓘᓝᓝᓘᓖᒻᓎᓋᓊᓛ"), this.b);
			}
			if (this.a != null && this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓒᓎᓜ"), this.a);
			}
			if (this.a != null && this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜ"), this.a);
			}
			if (this.a != null && !this.a.a())
			{
				A_1.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != null && this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), this.a);
			}
			if (this.a != null && this.a.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.a != CommandStyle.Default)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != null && this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞᓜ"), this.a);
			}
			if (this.b != 0)
			{
				A_1.AddValue(global::a.a("ᒭᓊᓢᓜᒯᓘᓛᒲᓗᓏᓛᓎᓚᓞᓎᓗᓌᓢ"), this.b);
			}
			if (this.c != null)
			{
				A_1.AddValue(global::a.a("ᒵᓎᓏᓝᒻᓎᓋᓊᓛ"), this.c);
			}
			if (this.ShouldSerializeBuiltInTextsData())
			{
				A_1.AddValue(global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ"), this.a);
			}
			if (this.k)
			{
				A_1.AddValue(global::a.a("ᒵᓘᓌᓔᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜ"), this.k);
			}
			if (this.a != DropDownAnimation.System)
			{
				A_1.AddValue(global::a.a("ᒶᓎᓗᓞᒪᓗᓒᓖᓊᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != null && this.a.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒹᓘᓙᓞᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), this.a);
			}
			if (this.a != View.SmallIcons)
			{
				A_1.AddValue(global::a.a("ᒹᓘᓙᓞᓙᒿᓒᓎᓠ"), this.a);
			}
			if (this.d != null)
			{
				A_1.AddValue(global::a.a("ᒻᓒᓐᓑᓝᒻᓎᓋᓊᓛ"), this.d);
			}
			if (this.a != ShortcutBehavior.Always)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓛᓝᓌᓞᓝᒫᓎᓑᓊᓟᓒᓘᓛ"), this.a);
			}
			if (this.c != InheritableBoolean.Default)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒬᓞᓜᓝᓘᓖᓒᓣᓎᒫᓞᓝᓝᓘᓗ"), this.c);
			}
			if (this.a != 5000)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒯᓞᓕᓕᒶᓎᓗᓞᒭᓎᓕᓊᓢ"), this.a);
			}
			if (!this.l)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒺᓞᓒᓌᓔᒬᓞᓜᓝᓘᓖᓒᓣᓎᒶᓎᓗᓞ"), this.l);
			}
			if (!this.m)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒼᓑᓊᓍᓘᓠᒾᓗᓍᓎᓛᒶᓎᓗᓞᓜ"), this.m);
			}
			if (this.o)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒼᓑᓘᓛᓝᓌᓞᓝᒲᓗᒽᓘᓘᓕᒽᓒᓙᓜ"), this.o);
			}
			if (!this.v)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), this.v);
			}
			if (this.w)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᒸᓗᒶᓎᓗᓞᓜ"), this.ShowToolTipOnMenus);
			}
			if (this.a != VisualStyle.Office2003)
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.TextAlign != TextAlign.Right)
			{
				A_1.AddValue(global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗ"), this.a);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒽᓘᓙᒻᓎᓋᓊᓛ"), this.a);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), this.a);
			}
			if (!this.p)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒯᓘᓗᓝᒲᓗᒯᓘᓗᓝᒷᓊᓖᓎᓜ"), this.p);
			}
			if (!this.i)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒶᓗᓎᓖᓘᓗᓒᓌ"), this.i);
			}
			if (!this.j)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), this.j);
			}
			if (this.b != View.SmallIcons)
			{
				A_1.AddValue(global::a.a("ᒿᓒᓎᓠ"), this.b);
			}
			if (uicommandManager != null)
			{
				this.a(uicommandManager);
			}
			this.r();
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00016334 File Offset: 0x00014534
		internal void a(JanusLayoutReader A_1)
		{
			this.g = true;
			this.h = true;
			this.a = (VisualStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Office2003);
			this.j = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), typeof(bool), true);
			object propertyValue = JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), typeof(bool), null);
			if (propertyValue != null)
			{
				this.a = new bool?((bool)propertyValue);
			}
			this.i = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒶᓗᓎᓖᓘᓗᓒᓌ"), typeof(bool), true);
			this.b = (View)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓎᓠ"), typeof(View), View.SmallIcons);
			this.a = (ShortcutBehavior)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓛᓝᓌᓞᓝᒫᓎᓑᓊᓟᓒᓘᓛ"), typeof(ShortcutBehavior), ShortcutBehavior.Always);
			PropertyValue propertyValue2 = A_1[global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓒᓎᓜ")];
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.a);
			}
			else
			{
				this.a.Clear();
			}
			this.b = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓢᓜᒯᓘᓛᒲᓗᓏᓛᓎᓚᓞᓎᓗᓌᓢ"), typeof(int), 0);
			PropertyValue propertyValue3 = A_1[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ")];
			UICommandCollection uicommandCollection = new UICommandCollection(this);
			if (propertyValue3 != null)
			{
				JanusLayoutReader layoutReader = propertyValue3.GetLayoutReader();
				if (layoutReader != null)
				{
					int num = layoutReader.Count;
					if (layoutReader[global::a.a("ᒶᓎᓛᓐᓎᓍᒬᓘᓖᓖᓊᓗᓍᓜ")] != null)
					{
						num--;
					}
					for (int i = 0; i < num; i++)
					{
						PropertyValue propertyValue4 = layoutReader[i];
						UICommand uicommand = this.a.b(propertyValue4.Name);
						if (uicommand == null)
						{
							uicommand = new UICommand(propertyValue4.Name);
							uicommand.a = this;
						}
						propertyValue4.DeserializeObject(uicommand);
						uicommandCollection.c(uicommand);
					}
					for (int j = 0; j < this.a.Count; j++)
					{
						UICommand command = this.a[j];
						if (!uicommandCollection.Contains(command))
						{
							this.a.Remove(command);
							j--;
						}
					}
					this.a.g();
					this.a = uicommandCollection;
					for (int k = 0; k < num; k++)
					{
						PropertyValue propertyValue5 = layoutReader[k];
						UICommand uicommand2 = this.a.b(propertyValue5.Name);
						if (uicommand2 != null)
						{
							uicommand2.a(propertyValue5, this);
						}
					}
				}
				this.a.a(propertyValue3);
			}
			else
			{
				this.a.g();
				this.a = uicommandCollection;
			}
			PropertyValue propertyValue6 = A_1[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜ")];
			UICommandBarCollection uicommandBarCollection = new UICommandBarCollection(this);
			if (propertyValue6 != null)
			{
				JanusLayoutReader layoutReader2 = propertyValue6.GetLayoutReader();
				if (layoutReader2 != null)
				{
					int num2 = layoutReader2.Count;
					if (layoutReader2[global::a.a("ᒶᓎᓛᓐᓎᓍᒫᓊᓛᓜ")] != null)
					{
						num2--;
					}
					for (int l = 0; l < num2; l++)
					{
						PropertyValue propertyValue7 = layoutReader2[l];
						UICommandBar uicommandBar = this.a.a(propertyValue7.Name);
						if (uicommandBar == null)
						{
							uicommandBar = new UICommandBar(propertyValue7.Name);
							uicommandBar.a = this;
						}
						propertyValue7.DeserializeObject(uicommandBar);
						uicommandBarCollection.a(uicommandBar);
						uicommandBar.a = this;
						if (base.DesignMode && base.Container != null && uicommandBar.Container == null)
						{
							base.Container.Add(uicommandBar);
						}
					}
					PropertyValue propertyValue8 = layoutReader2[global::a.a("ᒶᓎᓛᓐᓎᓍᒫᓊᓛᓜ")];
					if (propertyValue8 != null)
					{
						JanusLayoutReader layoutReader3 = propertyValue8.GetLayoutReader();
						if (layoutReader3 != null)
						{
							uicommandBarCollection.a = new UICommandBarCollection(this, false);
							for (int m = 0; m < layoutReader3.Count; m++)
							{
								PropertyValue propertyValue9 = layoutReader3[m];
								UICommandBar uicommandBar2 = this.a.a(propertyValue9.Name);
								if (uicommandBar2 == null)
								{
									uicommandBar2 = new UICommandBar(propertyValue9.Name);
								}
								uicommandBar2.g(true);
								propertyValue9.DeserializeObject(uicommandBar2);
								uicommandBarCollection.a.Add(uicommandBar2);
							}
						}
					}
				}
			}
			for (int n = 0; n < this.a.Count; n++)
			{
				UICommandBar uicommandBar3 = this.a[n];
				if (!uicommandBarCollection.Contains(uicommandBar3))
				{
					this.a.Remove(uicommandBar3);
					n--;
				}
				else
				{
					((JNSS)this).OnBarAdded(uicommandBar3);
				}
			}
			this.a = uicommandBarCollection;
			this.a.b();
			PropertyValue propertyValue10 = A_1[global::a.a("ᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞᓜ")];
			UIContextMenuCollection uicontextMenuCollection = new UIContextMenuCollection(this);
			if (propertyValue10 != null)
			{
				JanusLayoutReader layoutReader4 = propertyValue10.GetLayoutReader();
				if (layoutReader4 != null)
				{
					for (int num3 = 0; num3 < layoutReader4.Count; num3++)
					{
						PropertyValue propertyValue11 = layoutReader4[num3];
						UIContextMenu uicontextMenu = this.a.a(propertyValue11.Name);
						if (uicontextMenu == null)
						{
							uicontextMenu = new UIContextMenu(propertyValue11.Name);
							uicontextMenu.a = this;
						}
						propertyValue11.DeserializeObject(uicontextMenu);
						uicontextMenuCollection.Add(uicontextMenu);
					}
				}
			}
			for (int num4 = 0; num4 < this.a.Count; num4++)
			{
				UIContextMenu contextMenu = this.a[num4];
				if (!uicontextMenuCollection.Contains(contextMenu))
				{
					this.a.Remove(contextMenu);
					num4--;
				}
			}
			this.a = uicontextMenuCollection;
			this.a.b();
			PropertyValue propertyValue12 = A_1[global::a.a("ᒫᓘᓝᓝᓘᓖᒻᓎᓋᓊᓛ")];
			if (propertyValue12 != null)
			{
				propertyValue12.DeserializeObject(this.BottomRebar);
			}
			propertyValue12 = A_1[global::a.a("ᒻᓒᓐᓑᓝᒻᓎᓋᓊᓛ")];
			if (propertyValue12 != null)
			{
				propertyValue12.DeserializeObject(this.RightRebar);
			}
			propertyValue12 = A_1[global::a.a("ᒽᓘᓙᒻᓎᓋᓊᓛ")];
			if (propertyValue12 != null)
			{
				propertyValue12.DeserializeObject(this.TopRebar);
			}
			propertyValue12 = A_1[global::a.a("ᒵᓎᓏᓝᒻᓎᓋᓊᓛ")];
			if (propertyValue12 != null)
			{
				propertyValue12.DeserializeObject(this.LeftRebar);
			}
			if (this.TopRebar.v())
			{
				this.b(this.TopRebar);
			}
			if (this.LeftRebar.v())
			{
				this.b(this.LeftRebar);
			}
			if (this.RightRebar.v())
			{
				this.b(this.RightRebar);
			}
			if (this.BottomRebar.v())
			{
				this.b(this.BottomRebar);
			}
			this.b = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒬᓕᓘᓜᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.a = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒬᓞᓜᓝᓘᓖᓒᓣᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.c = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒬᓞᓜᓝᓘᓖᓒᓣᓎᒫᓞᓝᓝᓘᓗ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.n = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓠᓊᓢᓜᒼᓑᓘᓠᒯᓞᓕᓕᒶᓎᓗᓞ"), typeof(bool), false);
			this.a = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.a = null;
			propertyValue12 = A_1[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue12 != null)
			{
				propertyValue12.DeserializeObject(this.CommandsStateStyles);
			}
			this.a = (CommandStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒼᓝᓢᓕᓎ"), typeof(CommandStyle), CommandStyle.Default);
			this.k = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒵᓘᓌᓔᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜ"), typeof(bool), false);
			this.a = (DropDownAnimation)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓎᓗᓞᒪᓗᓒᓖᓊᓝᓒᓘᓗ"), typeof(DropDownAnimation), DropDownAnimation.System);
			this.a = (UIPopupSettings)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒹᓘᓙᓞᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), typeof(UIPopupSettings), null);
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.a = (View)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒹᓘᓙᓞᓙᒿᓒᓎᓠ"), typeof(View), View.SmallIcons);
			propertyValue12 = A_1[global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ")];
			if (propertyValue12 != null)
			{
				propertyValue12.DeserializeObject(this.a);
			}
			this.u = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), typeof(bool), true);
			this.l = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒺᓞᓒᓌᓔᒬᓞᓜᓝᓘᓖᓒᓣᓎᒶᓎᓗᓞ"), typeof(bool), true);
			this.v = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), typeof(bool), true);
			this.m = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒼᓑᓊᓍᓘᓠᒾᓗᓍᓎᓛᒶᓎᓗᓞᓜ"), typeof(bool), true);
			this.w = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᒸᓗᒶᓎᓗᓞᓜ"), typeof(bool), false);
			this.a = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒯᓞᓕᓕᒶᓎᓗᓞᒭᓎᓕᓊᓢ"), typeof(int), 5000);
			this.o = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒼᓑᓘᓛᓝᓌᓞᓝᒲᓗᒽᓘᓘᓕᒽᓒᓙᓜ"), typeof(bool), false);
			this.a = (TextAlign)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗ"), typeof(TextAlign), TextAlign.Right);
			this.p = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒯᓘᓗᓝᒲᓗᒯᓘᓗᓝᒷᓊᓖᓎᓜ"), typeof(bool), true);
			this.c = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒬᓞᓜᓝᓘᓖᓒᓣᓎᒫᓞᓝᓝᓘᓗ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.y();
			this.h = false;
			this.g = false;
			this.r = true;
			this.B();
			this.r();
			this.TopRebar.r();
			this.BottomRebar.r();
			this.RightRebar.r();
			this.LeftRebar.r();
			this.TopRebar.t();
			this.LeftRebar.t();
			this.RightRebar.t();
			this.BottomRebar.t();
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00016E10 File Offset: 0x00015010
		public Color GetDefaultColor(CommandColors commandColor)
		{
			return this.GetDefaultColor(commandColor, this.VisualStyle, this.UseThemes, JNSBD.a(VisualStyleManager.DefaultOffice2007ColorScheme), VisualStyleManager.DefaultOffice2007CustomColor);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00016E34 File Offset: 0x00015034
		public static Color GetColor(CommandColors commandColor, VisualStyle style, bool useThemes)
		{
			Office2007ColorScheme office2007ColorScheme;
			switch (VisualStyleManager.DefaultOffice2007ColorScheme)
			{
			case Janus.Windows.Common.Office2007ColorScheme.Blue:
				office2007ColorScheme = Office2007ColorScheme.Blue;
				break;
			case Janus.Windows.Common.Office2007ColorScheme.Silver:
				office2007ColorScheme = Office2007ColorScheme.Silver;
				break;
			case Janus.Windows.Common.Office2007ColorScheme.Black:
				office2007ColorScheme = Office2007ColorScheme.Black;
				break;
			case Janus.Windows.Common.Office2007ColorScheme.Custom:
				office2007ColorScheme = Office2007ColorScheme.Custom;
				break;
			default:
				office2007ColorScheme = Office2007ColorScheme.Black;
				break;
			}
			return UICommandManager.GetColor(commandColor, style, useThemes, office2007ColorScheme, VisualStyleManager.DefaultOffice2007CustomColor);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00016E84 File Offset: 0x00015084
		public static Color GetColor(CommandColors commandColor, VisualStyle style, bool useThemes, Office2007ColorScheme office2007ColorScheme, Color office2007CustomColor)
		{
			JNSAP jnsap = null;
			JNSAX jnsax = null;
			bool flag = style == VisualStyle.Office2003 || style == VisualStyle.VS2005 || style == VisualStyle.Office2007;
			if (style == VisualStyle.Office2007)
			{
				useThemes = true;
			}
			if (style == VisualStyle.Office2007 || (useThemes && JNSG.a(flag)))
			{
				if (commandColor == CommandColors.Rebar || commandColor == CommandColors.RebarGradient)
				{
					jnsax = new JNSAX(global::a.a("ᒻᓎᓋᓊᓛ"), style, office2007ColorScheme, office2007CustomColor);
				}
				else
				{
					jnsax = new JNSAX(global::a.a("ᒽᓘᓘᓕᓋᓊᓛ"), style, office2007ColorScheme, office2007CustomColor);
				}
			}
			else
			{
				useThemes = false;
				jnsap = new JNSAP();
				jnsap.a(style);
			}
			switch (commandColor)
			{
			case CommandColors.Border:
				if (useThemes)
				{
					return jnsax.b;
				}
				return SystemColors.ControlDark;
			case CommandColors.CommandBar:
				if (!useThemes)
				{
					return jnsap.a;
				}
				if (flag)
				{
					return jnsax.s;
				}
				break;
			case CommandColors.CommandBarGradient:
				if (!useThemes)
				{
					return jnsap.b;
				}
				if (flag)
				{
					return jnsax.t;
				}
				break;
			case CommandColors.CustomizeButton:
				if (flag)
				{
					if (useThemes)
					{
						return jnsax.v;
					}
					return JNSBD.a(SystemColors.ControlDark, SystemColors.Window, 0.75f);
				}
				break;
			case CommandColors.CustomizeButtonGradient:
				if (flag)
				{
					if (useThemes)
					{
						return jnsax.w;
					}
					return SystemColors.ControlDark;
				}
				break;
			case CommandColors.ImageArea:
				if (!useThemes)
				{
					return jnsap.e;
				}
				if (flag)
				{
					return jnsax.y;
				}
				break;
			case CommandColors.ImageAreaGradient:
				if (!useThemes)
				{
					return jnsap.f;
				}
				if (flag)
				{
					return jnsax.z;
				}
				break;
			case CommandColors.InfrequentImageArea:
				if (!useThemes)
				{
					return jnsap.g;
				}
				if (flag)
				{
					return jnsax.A;
				}
				break;
			case CommandColors.InfrequentImageAreaGradient:
				if (!useThemes)
				{
					return jnsap.h;
				}
				if (flag)
				{
					return jnsax.B;
				}
				break;
			case CommandColors.Menu:
				if (!useThemes)
				{
					return jnsap.i;
				}
				if (flag)
				{
					return jnsax.x;
				}
				return SystemColors.Menu;
			case CommandColors.FloatingBar:
				if (useThemes && flag)
				{
					return jnsax.I;
				}
				break;
			case CommandColors.FloatingBarCaption:
				if (useThemes)
				{
					if (flag)
					{
						return JNSAX.a(style, office2007ColorScheme, office2007CustomColor);
					}
					return SystemColors.ActiveCaption;
				}
				else
				{
					if (style == VisualStyle.Office2003)
					{
						return JNSBD.a(SystemColors.ControlDark, SystemColors.ControlDarkDark, 0.85f);
					}
					if (style == VisualStyle.OfficeXP)
					{
						return SystemColors.ControlDark;
					}
					return SystemColors.Highlight;
				}
				break;
			case CommandColors.Rebar:
				if (useThemes)
				{
					return jnsax.q;
				}
				return jnsap.k;
			case CommandColors.RebarGradient:
				if (useThemes)
				{
					return jnsax.r;
				}
				return jnsap.l;
			case CommandColors.HotElement:
				if (!useThemes)
				{
					return jnsap.m;
				}
				if (flag)
				{
					return jnsax.i;
				}
				return SystemColors.Highlight;
			case CommandColors.HotElementGradient:
				if (useThemes && flag)
				{
					return jnsax.j;
				}
				break;
			case CommandColors.PressedElement:
				if (!useThemes)
				{
					return jnsap.n;
				}
				if (flag)
				{
					return jnsax.k;
				}
				return SystemColors.Highlight;
			case CommandColors.PressedElementGradient:
				if (useThemes && flag)
				{
					return jnsax.l;
				}
				break;
			case CommandColors.SelectedElement:
				if (!useThemes)
				{
					return jnsap.o;
				}
				if (flag)
				{
					return jnsax.g;
				}
				return SystemColors.Highlight;
			case CommandColors.SelectedElementGradient:
				if (useThemes && flag)
				{
					return jnsax.h;
				}
				break;
			default:
				return Color.Empty;
			}
			return Color.Empty;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00017144 File Offset: 0x00015344
		public Color GetDefaultColor(CommandColors commandColor, VisualStyle style, bool useThemes)
		{
			return this.GetDefaultColor(commandColor, style, useThemes, this.Office2007ColorScheme, this.Office2007CustomColor);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0001715C File Offset: 0x0001535C
		public Color GetDefaultColor(CommandColors commandColor, VisualStyle style, bool useThemes, Office2007ColorScheme office2007ColorScheme, Color office2007CustomColor)
		{
			JNSAP jnsap = null;
			JNSAX jnsax = null;
			bool flag = style == VisualStyle.Office2003 || style == VisualStyle.VS2005 || style == VisualStyle.Office2007;
			if (style == VisualStyle.Office2007)
			{
				useThemes = true;
			}
			if (this.VisualStyle == VisualStyle.Office2007 || (useThemes && JNSG.a(flag)))
			{
				if (commandColor == CommandColors.Rebar || commandColor == CommandColors.RebarGradient)
				{
					jnsax = new JNSAX(global::a.a("ᒻᓎᓋᓊᓛ"), style, office2007ColorScheme, office2007CustomColor);
				}
				else
				{
					jnsax = new JNSAX(global::a.a("ᒽᓘᓘᓕᓋᓊᓛ"), style, office2007ColorScheme, office2007CustomColor);
				}
			}
			else
			{
				useThemes = false;
				jnsap = new JNSAP();
				jnsap.a(style, this.o());
			}
			switch (commandColor)
			{
			case CommandColors.Border:
				if (useThemes)
				{
					return jnsax.b;
				}
				return JNSBD.a(ColorName.ControlDark, this.o());
			case CommandColors.CommandBar:
				if (!useThemes)
				{
					return jnsap.a;
				}
				if (flag)
				{
					return jnsax.s;
				}
				break;
			case CommandColors.CommandBarGradient:
				if (!useThemes)
				{
					return jnsap.b;
				}
				if (flag)
				{
					return jnsax.t;
				}
				break;
			case CommandColors.CustomizeButton:
				if (flag)
				{
					if (useThemes)
					{
						return jnsax.v;
					}
					return JNSBD.a(JNSBD.a(ColorName.ControlDark, this.o()), JNSBD.a(ColorName.Window, this.o()), 0.75f);
				}
				break;
			case CommandColors.CustomizeButtonGradient:
				if (flag)
				{
					if (useThemes)
					{
						return jnsax.w;
					}
					return JNSBD.a(ColorName.ControlDark, this.o());
				}
				break;
			case CommandColors.ImageArea:
				if (!useThemes)
				{
					return jnsap.e;
				}
				if (flag)
				{
					return jnsax.y;
				}
				break;
			case CommandColors.ImageAreaGradient:
				if (!useThemes)
				{
					return jnsap.f;
				}
				if (flag)
				{
					return jnsax.z;
				}
				break;
			case CommandColors.InfrequentImageArea:
				if (!useThemes)
				{
					return jnsap.g;
				}
				if (flag)
				{
					return jnsax.A;
				}
				break;
			case CommandColors.InfrequentImageAreaGradient:
				if (!useThemes)
				{
					return jnsap.h;
				}
				if (flag)
				{
					return jnsax.B;
				}
				break;
			case CommandColors.Menu:
				if (!useThemes)
				{
					return jnsap.i;
				}
				if (flag)
				{
					return jnsax.x;
				}
				return JNSBD.a(ColorName.Menu, this.o());
			case CommandColors.FloatingBar:
				if (useThemes && flag)
				{
					return jnsax.I;
				}
				break;
			case CommandColors.FloatingBarCaption:
				if (useThemes)
				{
					if (flag)
					{
						return JNSAX.a(style, office2007ColorScheme, office2007CustomColor);
					}
					return JNSBD.a(ColorName.ActiveCaption, this.o());
				}
				else
				{
					if (style == VisualStyle.Office2003)
					{
						Color baseColor = JNSBD.a(ColorName.Control, this.o());
						Color a_ = ControlPaint.DarkDark(baseColor);
						return JNSBD.a(JNSBD.a(ColorName.ControlDark, this.o()), a_, 0.85f);
					}
					if (style == VisualStyle.OfficeXP)
					{
						return JNSBD.a(ColorName.ControlDark, this.o());
					}
					return JNSBD.a(ColorName.Highlight, this.o());
				}
				break;
			case CommandColors.Rebar:
				if (useThemes)
				{
					return jnsax.q;
				}
				return jnsap.k;
			case CommandColors.RebarGradient:
				if (useThemes)
				{
					return jnsax.r;
				}
				return jnsap.l;
			case CommandColors.HotElement:
				if (!useThemes)
				{
					return jnsap.m;
				}
				if (flag)
				{
					return jnsax.i;
				}
				return JNSBD.a(ColorName.Highlight, this.o());
			case CommandColors.HotElementGradient:
				if (useThemes && flag)
				{
					return jnsax.j;
				}
				break;
			case CommandColors.PressedElement:
				if (!useThemes)
				{
					return jnsap.n;
				}
				if (flag)
				{
					return jnsax.k;
				}
				return JNSBD.a(ColorName.Highlight, this.o());
			case CommandColors.PressedElementGradient:
				if (useThemes && flag)
				{
					return jnsax.l;
				}
				break;
			case CommandColors.SelectedElement:
				if (!useThemes)
				{
					return jnsap.o;
				}
				if (flag)
				{
					return jnsax.g;
				}
				return JNSBD.a(ColorName.Highlight, this.o());
			case CommandColors.SelectedElementGradient:
				if (useThemes && flag)
				{
					return jnsax.h;
				}
				break;
			default:
				return Color.Empty;
			}
			return Color.Empty;
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00017497 File Offset: 0x00015697
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public UICommandCollection Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0001749F File Offset: 0x0001569F
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UICommandCategoryCollection Categories
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x000174A7 File Offset: 0x000156A7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UICommandBarCollection CommandBars
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x000174AF File Offset: 0x000156AF
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIContextMenuCollection ContextMenus
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x000174B7 File Offset: 0x000156B7
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x000174D8 File Offset: 0x000156D8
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
					this.r();
				}
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00017519 File Offset: 0x00015719
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00017521 File Offset: 0x00015721
		[Description("If True the first character preceded by an ampersand (&) will be used as the command's mnemonic key")]
		[DefaultValue(true)]
		public bool UseMnemonic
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
					this.r();
				}
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00017539 File Offset: 0x00015739
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.r();
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0001755A File Offset: 0x0001575A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00017567 File Offset: 0x00015767
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00017583 File Offset: 0x00015783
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
					this.r = true;
					this.r();
					this.OnUseThemesChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000175AD File Offset: 0x000157AD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.j;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x000175B8 File Offset: 0x000157B8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x000175C1 File Offset: 0x000157C1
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

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x000175DD File Offset: 0x000157DD
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x000175EA File Offset: 0x000157EA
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

		// Token: 0x06000452 RID: 1106 RVA: 0x000175F8 File Offset: 0x000157F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBuiltInTextsData()
		{
			return this.BuiltInTexts.a();
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00017605 File Offset: 0x00015805
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBuiltInTextsData()
		{
			this.BuiltInTexts.Reset();
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00017614 File Offset: 0x00015814
		private bool k()
		{
			bool result = false;
			if (this.a.Controls.Contains(this.TopRebar))
			{
				this.a.Controls.Remove(this.TopRebar);
				result = true;
			}
			if (this.a.Controls.Contains(this.LeftRebar))
			{
				this.a.Controls.Remove(this.LeftRebar);
				result = true;
			}
			if (this.a.Controls.Contains(this.RightRebar))
			{
				this.a.Controls.Remove(this.RightRebar);
				result = true;
			}
			if (this.a.Controls.Contains(this.BottomRebar))
			{
				this.a.Controls.Remove(this.BottomRebar);
				result = true;
			}
			return result;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x000176E4 File Offset: 0x000158E4
		internal void l()
		{
			if (!this.e)
			{
				if (this.a == null)
				{
					return;
				}
				this.b(this.TopRebar);
				this.b(this.LeftRebar);
				this.b(this.RightRebar);
				this.b(this.BottomRebar);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00017732 File Offset: 0x00015932
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0001773C File Offset: 0x0001593C
		[Description("Represents the Control that will be the parent for the UIRebar controls containing the commandbars.")]
		public Control ContainerControl
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					bool flag = false;
					if (this.a != null)
					{
						flag = this.k();
						this.a.Resize -= this.h;
						this.a.ParentChanged -= this.g;
						this.a.Layout -= this.a;
						this.a.SystemColorsChanged -= this.b;
						this.a.HandleCreated -= this.g;
						this.a.VisibleChanged -= this.g;
						this.a(null);
					}
					this.a = value;
					if (this.a != null)
					{
						if (this.a is Form)
						{
							this.a(this.a as Form);
						}
						if (this.a != null)
						{
							this.a(JNSBD.a(this.a));
						}
						if (flag)
						{
							this.l();
						}
						this.a.Resize += this.h;
						this.a.ParentChanged += this.g;
						this.a.SystemColorsChanged += this.b;
						this.a.Layout += this.a;
						this.a.HandleCreated += this.g;
						this.a.VisibleChanged += this.g;
						if (!this.e)
						{
							foreach (object obj in this.CommandBars)
							{
								UICommandBar uicommandBar = (UICommandBar)obj;
								uicommandBar.k = true;
								uicommandBar.DockStyle = uicommandBar.DockStyle;
							}
						}
					}
					this.OnContainerControlChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00017944 File Offset: 0x00015B44
		internal JNSAO m()
		{
			return this.a;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0001794C File Offset: 0x00015B4C
		internal void a(JNSAO A_1)
		{
			if (this.a != A_1)
			{
				JNSAO jnsao = this.a;
				this.a = A_1;
				if (jnsao != null)
				{
					jnsao.SelectedCommand = null;
				}
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001797A File Offset: 0x00015B7A
		internal UICommand n()
		{
			return this.a;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00017982 File Offset: 0x00015B82
		internal void b(UICommand A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.d(EventArgs.Empty);
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x0001799F File Offset: 0x00015B9F
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x000179A7 File Offset: 0x00015BA7
		[Description("Determines whether the commandbars are locked and can not be moved by the user.")]
		[Localizable(true)]
		[DefaultValue(false)]
		public bool LockCommandBars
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
					this.r();
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x000179BF File Offset: 0x00015BBF
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x000179C7 File Offset: 0x00015BC7
		[Localizable(true)]
		[DefaultValue(true)]
		[Description("Determines whether a popup menu will appear when the user right-click on the UIRebar or UICommandBar controls.")]
		public bool ShowQuickCustomizeMenu
		{
			get
			{
				return this.l;
			}
			set
			{
				this.l = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x000179D0 File Offset: 0x00015BD0
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x000179D8 File Offset: 0x00015BD8
		[Description("Specifies whether the user can customize the associated CommandBars.")]
		[Localizable(false)]
		[DefaultValue(InheritableBoolean.Default)]
		public InheritableBoolean AllowCustomize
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

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x000179EA File Offset: 0x00015BEA
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x000179F2 File Offset: 0x00015BF2
		[Description("Specifies whether the user can close the associated CommandBars.")]
		[DefaultValue(InheritableBoolean.Default)]
		[Localizable(false)]
		public InheritableBoolean AllowClose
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

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x00017A04 File Offset: 0x00015C04
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00017A0C File Offset: 0x00015C0C
		[Description("Specifies which commands should fire its click event when its shortcut is pressed")]
		[DefaultValue(ShortcutBehavior.Always)]
		public ShortcutBehavior ShortcutBehavior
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

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x00017A15 File Offset: 0x00015C15
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x00017A1D File Offset: 0x00015C1D
		[Description("Inidcates whether the customize button will be shown in the toolbars.")]
		[Localizable(false)]
		[DefaultValue(InheritableBoolean.Default)]
		public InheritableBoolean ShowCustomizeButton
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
					this.r();
				}
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x00017A35 File Offset: 0x00015C35
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x00017A3D File Offset: 0x00015C3D
		[Description("Specifies whether a shadow is painted under the drop down menus")]
		[DefaultValue(true)]
		public bool ShowShadowUnderMenus
		{
			get
			{
				return this.m;
			}
			set
			{
				if (this.m != value)
				{
					this.m = value;
				}
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x00017A4F File Offset: 0x00015C4F
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x00017A57 File Offset: 0x00015C57
		[Description("Inidcates whether the whether the 'add or remove buttons' command will be displayed in the toolbars.")]
		[DefaultValue(InheritableBoolean.Default)]
		[Localizable(false)]
		public InheritableBoolean ShowAddRemoveButton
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
				}
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00017A69 File Offset: 0x00015C69
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x00017A71 File Offset: 0x00015C71
		[Localizable(true)]
		[Description("Specifies whether the popup window will show all its commands regardless of their frequency.")]
		[DefaultValue(false)]
		public bool AlwaysShowFullMenus
		{
			get
			{
				return this.n;
			}
			set
			{
				this.n = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x00017A7A File Offset: 0x00015C7A
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x00017A82 File Offset: 0x00015C82
		[Localizable(true)]
		[DefaultValue(5000)]
		[Description("Specifies the time, in milliseconds, that have to pass before the popup window displays all its commands.")]
		public int ShowFullMenuDelay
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

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x00017A8B File Offset: 0x00015C8B
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x00017A93 File Offset: 0x00015C93
		[DefaultValue(false)]
		[Localizable(true)]
		[Description("Indicates whether the shortcut of the command is displayed on its tooltip")]
		public bool ShowShortcutInToolTips
		{
			get
			{
				return this.o;
			}
			set
			{
				this.o = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x00017A9C File Offset: 0x00015C9C
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x00017AA4 File Offset: 0x00015CA4
		[Localizable(true)]
		[Description("Specifying whether the font names are displayed using their corresponding Font in a UIFontPicker control.")]
		[DefaultValue(true)]
		public bool UseFontInFontNames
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
					this.r();
				}
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00017ABC File Offset: 0x00015CBC
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00017B08 File Offset: 0x00015D08
		[Description("Specifies the default appearance style for the objects assigned to this UICommandManager.")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.o() == null)
				{
					return this.a;
				}
				if (this.o().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return VisualStyle.Standard;
				}
				if (this.o().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return VisualStyle.VS2005;
				}
				if (this.o().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return VisualStyle.Office2007;
				}
				return VisualStyle.Office2003;
			}
			set
			{
				Color a_ = JNSBD.a(SystemColors.Control, SystemColors.Highlight, 0.1f);
				Color color = JNSBD.a(a_, SystemColors.Window, 0.33f);
				float num = (float)(color.R + color.G + color.B) / 3f / 255f;
				if (num >= 0.85f)
				{
					float num2 = num - 0.45f;
					JNSBD.a(JNSBD.a(a_, Color.Black, 1f - num2), SystemColors.Window, 0.33f);
				}
				JNSBD.a(JNSBD.a(SystemColors.Control, SystemColors.Highlight, 0.8f), SystemColors.Window, 0.53f);
				JNSBD.a(SystemColors.Highlight, SystemColors.Window, 0.5f);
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
					this.OnVisualStyleChanged(EventArgs.Empty);
					this.y();
				}
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00017C0F File Offset: 0x00015E0F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Office2003;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00017C1D File Offset: 0x00015E1D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Office2003;
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00017C26 File Offset: 0x00015E26
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00017C47 File Offset: 0x00015E47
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
					this.r();
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00017C7C File Offset: 0x00015E7C
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00017C98 File Offset: 0x00015E98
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
					this.r();
				}
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00017CB5 File Offset: 0x00015EB5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00017CC5 File Offset: 0x00015EC5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00017CD2 File Offset: 0x00015ED2
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x00017CDC File Offset: 0x00015EDC
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
		[DefaultValue(null)]
		[Category("Appearance")]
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

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00017D3D File Offset: 0x00015F3D
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x00017D45 File Offset: 0x00015F45
		[Category("Appearance")]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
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

		// Token: 0x06000482 RID: 1154 RVA: 0x00017D62 File Offset: 0x00015F62
		internal JanusColorScheme o()
		{
			return this.a;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00017D6A File Offset: 0x00015F6A
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00017D73 File Offset: 0x00015F73
		private void p()
		{
			this.a(this.q());
			this.y();
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00017D87 File Offset: 0x00015F87
		internal JanusColorScheme q()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.b];
			}
			return null;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00017DA9 File Offset: 0x00015FA9
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.q())
			{
				this.p();
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00017DC7 File Offset: 0x00015FC7
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object that holds the format styles used to draw the commands in their different states.")]
		public UIStateStyles CommandsStateStyles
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

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00017DE3 File Offset: 0x00015FE3
		[Description("Represents the format style properties used to draw the popup window that contains the child commands.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIPopupSettings PopupSettings
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIPopupSettings(this, this.VisualStyle, false);
				}
				return this.a;
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00017E06 File Offset: 0x00016006
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializePopupSettings()
		{
			return this.a != null && this.a.ShouldSerialize();
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00017E1D File Offset: 0x0001601D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetPopupSettings()
		{
			if (this.ShouldSerializePopupSettings())
			{
				this.a.Reset();
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00017E32 File Offset: 0x00016032
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00017E44 File Offset: 0x00016044
		[DefaultValue(DropDownAnimation.System)]
		[Description("Specifies the animation style used to show popup menus")]
		[Localizable(false)]
		public DropDownAnimation MenuAnimation
		{
			get
			{
				if (this.a == DropDownAnimation.Default)
				{
					return DropDownAnimation.System;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(DropDownAnimation), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00017E6A File Offset: 0x0001606A
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the format style properties used to draw the UICommandBar objects in the CommandBars collection.")]
		public UIFormatStyle CommandBarsFormatStyle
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

		// Token: 0x0600048E RID: 1166 RVA: 0x00017E88 File Offset: 0x00016088
		internal void r()
		{
			if (this.c != null && JNSBD.b(this.c) != null)
			{
				this.c.l();
			}
			if (this.a != null && JNSBD.b(this.a) != null)
			{
				this.a.l();
			}
			if (this.b != null && JNSBD.b(this.b) != null)
			{
				this.b.l();
			}
			if (this.d != null && JNSBD.b(this.d) != null)
			{
				this.d.l();
			}
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSAV jnsav = (JNSAV)obj;
					jnsav.j();
				}
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00017F68 File Offset: 0x00016168
		internal void s()
		{
			CancelDialogEventArgs cancelDialogEventArgs = new CancelDialogEventArgs(this, DialogType.Keyboard);
			this.OnShowingCustomizeDialog(cancelDialogEventArgs);
			if (!cancelDialogEventArgs.Cancel)
			{
				if (this.o() != null && !this.UseThemes)
				{
					cancelDialogEventArgs.Dialog.BackColor = this.o().ControlColor;
					this.VisualStyleManager.AddControl(cancelDialogEventArgs.Dialog, true);
				}
				cancelDialogEventArgs.Dialog.ShowDialog();
				DialogEventArgs dialogEventArgs = new DialogEventArgs(cancelDialogEventArgs.Dialog);
				this.OnCustomizeDialogShown(dialogEventArgs);
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00017FE4 File Offset: 0x000161E4
		public void ShowCustomizeDialog()
		{
			CancelDialogEventArgs cancelDialogEventArgs = new CancelDialogEventArgs(this, DialogType.Customize);
			this.OnShowingCustomizeDialog(cancelDialogEventArgs);
			if (!cancelDialogEventArgs.Cancel)
			{
				this.q = true;
				this.r();
				if (this.o() != null && !this.UseThemes)
				{
					cancelDialogEventArgs.Dialog.BackColor = this.o().ControlColor;
					this.VisualStyleManager.AddControl(cancelDialogEventArgs.Dialog, true);
				}
				if (cancelDialogEventArgs.Dialog is CustomizeForm)
				{
					CustomizeForm customizeForm = (CustomizeForm)cancelDialogEventArgs.Dialog;
					this.u();
					customizeForm.Show();
					customizeForm.h();
					this.t();
					using (IEnumerator enumerator = this.CommandBars.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							UICommandBar uicommandBar = (UICommandBar)obj;
							uicommandBar.h(null);
							uicommandBar.h(-1);
							uicommandBar.a(null);
						}
						goto IL_ED;
					}
				}
				cancelDialogEventArgs.Dialog.ShowDialog();
				IL_ED:
				this.q = false;
				this.r();
				DialogEventArgs dialogEventArgs = new DialogEventArgs(cancelDialogEventArgs.Dialog);
				this.OnCustomizeDialogShown(dialogEventArgs);
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00018110 File Offset: 0x00016310
		private void t()
		{
			if (this.a != null)
			{
				while (this.a.o())
				{
				}
			}
			if (this.c != null)
			{
				while (this.c.o())
				{
				}
			}
			if (this.b != null)
			{
				while (this.b.o())
				{
				}
			}
			if (this.d != null)
			{
				while (this.d.o())
				{
				}
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00018174 File Offset: 0x00016374
		private void u()
		{
			if (this.a != null && this.a.v())
			{
				while (this.a.n())
				{
				}
			}
			if (this.c != null && this.c.v())
			{
				while (this.c.n())
				{
				}
			}
			if (this.b != null && this.b.v())
			{
				while (this.b.n())
				{
				}
			}
			if (this.d != null && this.d.v())
			{
				while (this.d.n())
				{
				}
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0001820C File Offset: 0x0001640C
		internal void b(bool A_1)
		{
			if (this.z() == null)
			{
				return;
			}
			Control activeControl = this.z().ActiveControl;
			if (activeControl == null || (!activeControl.Capture && !A_1))
			{
				this.c(null);
				return;
			}
			if (this.a != null && this.a.ContainsFocus)
			{
				activeControl = this.a;
			}
			if (this.c != null && this.c.ContainsFocus)
			{
				activeControl = this.c;
			}
			if (this.b != null && this.b.ContainsFocus)
			{
				activeControl = this.b;
			}
			if (this.d != null && this.d.ContainsFocus)
			{
				activeControl = this.d;
			}
			if (activeControl != null)
			{
				Form form = JNSBD.a(activeControl);
				if (form != null)
				{
					UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
					uipermission.Assert();
					try
					{
						if (this.ContainerControl is ContainerControl)
						{
							((ContainerControl)this.ContainerControl).ActiveControl = null;
						}
						else
						{
							this.z().ActiveControl = null;
						}
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
			this.c(null);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0001831C File Offset: 0x0001651C
		internal UIContextMenu v()
		{
			if (this.a == null || this.r)
			{
				this.x();
				this.r = false;
			}
			return this.a;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00018344 File Offset: 0x00016544
		private void a(object A_1, CommandEventArgs A_2)
		{
			TextBoxBase textBoxBase = this.EditContextMenu.c();
			string key;
			if (textBoxBase != null && (key = A_2.Command.Key) != null)
			{
				if (key == global::a.a("ᓌᓖᓍᒾᓗᓍᓘ"))
				{
					textBoxBase.Undo();
					return;
				}
				if (key == global::a.a("ᓌᓖᓍᒬᓞᓝ"))
				{
					textBoxBase.Cut();
					return;
				}
				if (key == global::a.a("ᓌᓖᓍᒬᓘᓙᓢ"))
				{
					textBoxBase.Copy();
					return;
				}
				if (key == global::a.a("ᓌᓖᓍᒹᓊᓜᓝᓎ"))
				{
					textBoxBase.Paste();
					return;
				}
				if (!(key == global::a.a("ᓌᓖᓍᒼᓎᓕᓎᓌᓝᒪᓕᓕ")))
				{
					return;
				}
				textBoxBase.SelectAll();
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x000183F0 File Offset: 0x000165F0
		private void b(object A_1, CommandEventArgs A_2)
		{
			UICommand uicommand = this.n();
			if (uicommand == null)
			{
				return;
			}
			string key;
			if ((key = A_2.Command.Key) != null)
			{
				if (key == global::a.a("ᒻᓎᓜᓎᓝ"))
				{
					uicommand.W();
					return;
				}
				if (key == global::a.a("ᒭᓎᓕᓎᓝᓎ"))
				{
					this.m().SelectedCommand = null;
					this.m().Commands.Remove(uicommand);
					return;
				}
				if (key == global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒼᓝᓢᓕᓎ"))
				{
					uicommand.CommandStyle = CommandStyle.Default;
					return;
				}
				if (key == global::a.a("ᒽᓎᓡᓝᒪᓕᓠᓊᓢᓜ"))
				{
					uicommand.CommandStyle = CommandStyle.Text;
					return;
				}
				if (key == global::a.a("ᒲᓖᓊᓐᓎᒽᓎᓡᓝ"))
				{
					uicommand.CommandStyle = CommandStyle.TextImage;
					return;
				}
				if (!(key == global::a.a("ᒫᓎᓐᓒᓗᒰᓛᓘᓞᓙ")))
				{
					return;
				}
				UICommand uicommand2 = null;
				int index = 0;
				if (this.m().LayoutItems != null)
				{
					JNSE jnse = this.m().LayoutItems.a(uicommand);
					if (jnse != null && jnse.a > 0)
					{
						index = jnse.a;
						uicommand2 = ((JNSE)this.m().LayoutItems.a(jnse.a - 1)).a;
					}
				}
				if (uicommand2 != null)
				{
					if (uicommand2.ag())
					{
						this.m().Commands.Remove(uicommand2);
						return;
					}
					UICommand command = new UICommand(this.w());
					this.m().Commands.Insert(index, command);
				}
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00018564 File Offset: 0x00016764
		private void c(object A_1, CommandEventArgs A_2)
		{
			if (A_2.Command.ab() == global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ"))
			{
				if (A_2.Command.Tag != null)
				{
					UICommandBar uicommandBar = (UICommandBar)A_2.Command.Tag;
					if (uicommandBar.p())
					{
						uicommandBar.Visible = !uicommandBar.Visible;
						return;
					}
				}
			}
			else if (A_2.Command.ab() == global::a.a("ᒬᓞᓜᓝᓘᓖᓒᓣᓎ"))
			{
				this.v().a(null);
				this.ShowCustomizeDialog();
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x000185F4 File Offset: 0x000167F4
		internal void a(Point A_1, int A_2)
		{
			if (this.m() == null)
			{
				return;
			}
			UICommand uicommand = this.n();
			UIContextMenu uicontextMenu = this.c(this.n());
			uicontextMenu.a = this;
			if (!A_1.IsEmpty)
			{
				uicontextMenu.a(this.m().Control, A_1, A_2);
			}
			else
			{
				uicontextMenu.Show(this.n().Control);
			}
			TextBox textBox = uicontextMenu.Commands[global::a.a("ᒷᓊᓖᓎ")].GetTextBox();
			if (uicommand != null)
			{
				uicommand.Text = textBox.Text;
			}
			textBox.Dispose();
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00018686 File Offset: 0x00016886
		internal void b(Control A_1)
		{
			this.a(A_1, Point.Empty);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00018694 File Offset: 0x00016894
		internal void a(Control A_1, Point A_2)
		{
			UIContextMenu uicontextMenu = this.v();
			foreach (object obj in uicontextMenu.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.ab() == global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ") && uicommand.Tag != null)
				{
					UICommandBar uicommandBar = (UICommandBar)uicommand.Tag;
					uicommand.IsChecked = uicommandBar.Visible;
				}
			}
			uicontextMenu.a = this;
			if (!A_2.IsEmpty)
			{
				uicontextMenu.Show(A_1, A_2);
				return;
			}
			uicontextMenu.Show(A_1);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00018748 File Offset: 0x00016948
		public void SaveDefaults()
		{
			foreach (object obj in this.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.Commands.d();
			}
			foreach (object obj2 in this.CommandBars)
			{
				UICommandBar uicommandBar = (UICommandBar)obj2;
				uicommandBar.Commands.d();
			}
			foreach (object obj3 in this.ContextMenus)
			{
				UIContextMenu uicontextMenu = (UIContextMenu)obj3;
				uicontextMenu.Commands.d();
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00018850 File Offset: 0x00016A50
		internal UICommand w()
		{
			if (this.b == null)
			{
				this.b = new UICommand(global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ"), global::a.a(""), CommandType.Separator);
				this.b.a = this;
			}
			return this.b;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00018890 File Offset: 0x00016A90
		private UIContextMenu c(UICommand A_1)
		{
			UIContextMenu uicontextMenu = new UIContextMenu();
			uicontextMenu.CommandClick += this.b;
			string text = this.BuiltInTexts[CommandsBuiltInText.Reset];
			UICommand uicommand = new UICommand(global::a.a("ᒻᓎᓜᓎᓝ"), text);
			UICommand command = new UICommand(uicommand);
			uicontextMenu.Commands.Add(command);
			text = this.BuiltInTexts[CommandsBuiltInText.Delete];
			uicommand = new UICommand(global::a.a("ᒭᓎᓕᓎᓝᓎ"), text);
			command = new UICommand(uicommand);
			uicontextMenu.Commands.Add(command);
			command = new UICommand(global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛᒚ"), global::a.a(""), CommandType.Separator);
			uicontextMenu.Commands.Add(command);
			text = this.BuiltInTexts[CommandsBuiltInText.Name];
			uicommand = new UICommand(global::a.a("ᒷᓊᓖᓎ"), text, CommandType.TextBoxCommand);
			uicommand.a = this;
			command = new UICommand(uicommand);
			uicontextMenu.Commands.Add(command);
			uicommand.ControlValue = A_1.p();
			command = new UICommand(global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛᒛ"), global::a.a(""), CommandType.Separator);
			uicontextMenu.Commands.Add(command);
			text = this.BuiltInTexts[CommandsBuiltInText.DefaultStyle];
			uicommand = new UICommand(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒼᓝᓢᓕᓎ"), text);
			if (A_1.J() == CommandStyle.Default)
			{
				uicommand.Checked = InheritableBoolean.True;
			}
			command = new UICommand(uicommand);
			uicontextMenu.Commands.Add(command);
			text = this.BuiltInTexts[CommandsBuiltInText.TextAlways];
			uicommand = new UICommand(global::a.a("ᒽᓎᓡᓝᒪᓕᓠᓊᓢᓜ"), text);
			if (A_1.J() == CommandStyle.Text)
			{
				uicommand.Checked = InheritableBoolean.True;
			}
			command = new UICommand(uicommand);
			uicontextMenu.Commands.Add(command);
			text = this.BuiltInTexts[CommandsBuiltInText.ImageAndText];
			uicommand = new UICommand(global::a.a("ᒲᓖᓊᓐᓎᒽᓎᓡᓝ"), text);
			if (A_1.J() == CommandStyle.TextImage)
			{
				uicommand.Checked = InheritableBoolean.True;
			}
			command = new UICommand(uicommand);
			uicontextMenu.Commands.Add(command);
			command = new UICommand(global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛᒜ"), global::a.a(""), CommandType.Separator);
			uicontextMenu.Commands.Add(command);
			text = this.BuiltInTexts[CommandsBuiltInText.BeginGroup];
			uicommand = new UICommand(global::a.a("ᒫᓎᓐᓒᓗᒰᓛᓘᓞᓙ"), text);
			if (this.m().LayoutItems != null)
			{
				JNSE jnse = this.m().LayoutItems.a(A_1);
				if (jnse != null)
				{
					if (jnse.a > 0)
					{
						JNSE jnse2 = (JNSE)this.m().LayoutItems.a(jnse.a - 1);
						if (jnse2 != null && jnse2.a != null && jnse2.a.ag())
						{
							uicommand.Checked = InheritableBoolean.True;
						}
					}
					else
					{
						uicommand.Enabled = InheritableBoolean.False;
					}
				}
			}
			command = new UICommand(uicommand);
			uicontextMenu.Commands.Add(command);
			return uicontextMenu;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00018B48 File Offset: 0x00016D48
		private void x()
		{
			this.a = new UIContextMenu();
			this.a.CommandClick += this.c;
			foreach (object obj in this.CommandBars)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.CommandBarType == CommandBarType.ToolBar)
				{
					string str = global::a.a("");
					if (uicommandBar.a >= 0)
					{
						str = uicommandBar.g().ToString();
					}
					UICommand uicommand = new UICommand(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ") + str, uicommandBar.Text);
					uicommand.a(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ"));
					uicommand.Tag = uicommandBar;
					UICommand command = new UICommand(uicommand);
					this.a.Commands.Add(command);
				}
			}
			string text = this.BuiltInTexts[CommandsBuiltInText.Customize];
			UICommand uicommand2 = new UICommand(global::a.a("ᒬᓞᓜᓝᓘᓖᓒᓣᓎ"), text);
			uicommand2.a(global::a.a("ᒬᓞᓜᓝᓘᓖᓒᓣᓎ"));
			if (this.a == InheritableBoolean.False)
			{
				uicommand2.Enabled = InheritableBoolean.False;
			}
			UICommand command2 = new UICommand(uicommand2);
			this.a.Commands.Add(command2);
			this.a.a = this;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00018CAC File Offset: 0x00016EAC
		internal void a(UICommandBar A_1)
		{
			CancelDialogEventArgs cancelDialogEventArgs;
			if (A_1 == null)
			{
				cancelDialogEventArgs = new CancelDialogEventArgs(this, DialogType.NewCommandBar);
				if (base.DesignMode)
				{
					string text = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒚ");
					int num = 1;
					while (!this.a(null, text))
					{
						num++;
						text = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ") + num;
					}
					((NameCommandBarForm)cancelDialogEventArgs.Dialog).ToolbarName = text;
				}
				this.OnShowingCustomizeDialog(cancelDialogEventArgs);
			}
			else
			{
				cancelDialogEventArgs = new CancelDialogEventArgs(this, DialogType.RenameCommandBar);
				((NameCommandBarForm)cancelDialogEventArgs.Dialog).a(A_1);
				this.OnShowingCustomizeDialog(cancelDialogEventArgs);
			}
			if (!cancelDialogEventArgs.Cancel)
			{
				if (cancelDialogEventArgs.Dialog is NameCommandBarForm)
				{
					((NameCommandBarForm)cancelDialogEventArgs.Dialog).a(A_1);
				}
				if (this.o() != null && !this.UseThemes)
				{
					cancelDialogEventArgs.Dialog.BackColor = this.o().ControlColor;
					this.VisualStyleManager.AddControl(cancelDialogEventArgs.Dialog, true);
				}
				cancelDialogEventArgs.Dialog.ShowDialog();
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00018DA3 File Offset: 0x00016FA3
		internal UICommand a(Shortcut A_1)
		{
			return this.a(A_1, this.Commands);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00018DB4 File Offset: 0x00016FB4
		private UICommand a(Shortcut A_1, UICommandCollection A_2)
		{
			foreach (object obj in A_2)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.Shortcut == A_1)
				{
					return uicommand;
				}
				UICommand uicommand2 = this.a(A_1, uicommand.Commands);
				if (uicommand2 != null)
				{
					return uicommand2;
				}
			}
			return null;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00018E2C File Offset: 0x0001702C
		private void a(object A_1, LayoutEventArgs A_2)
		{
			this.E();
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00018E34 File Offset: 0x00017034
		private void b(object A_1, EventArgs A_2)
		{
			this.y();
			this.OnSystemColorsChanged(A_2);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00018E43 File Offset: 0x00017043
		private void y()
		{
			this.a.a(this.VisualStyle, this.o());
			this.r = true;
			this.r();
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00018E69 File Offset: 0x00017069
		internal Form z()
		{
			return this.a;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00018E74 File Offset: 0x00017074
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
							JNSBY.b((MdiClient)control);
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
					this.a.MdiChildActivate -= this.f;
					this.a.ControlAdded -= this.b;
					this.a.ControlRemoved -= this.a;
					this.a.Activated -= this.e;
				}
				this.a = A_1;
				if (this.a != null)
				{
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
					foreach (object obj2 in this.a.Controls)
					{
						Control control2 = (Control)obj2;
						if (control2 is MdiClient)
						{
							JNSBY.a((MdiClient)control2);
							break;
						}
					}
					this.a.MdiChildActivate += this.f;
					this.a.ControlAdded += this.b;
					this.a.ControlRemoved += this.a;
					this.a.Activated += this.e;
				}
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00019088 File Offset: 0x00017288
		private UICommandManager b(Form A_1)
		{
			try
			{
				foreach (object obj in A_1.Controls)
				{
					Control control = (Control)obj;
					if (control is UIRebar)
					{
						return ((UIRebar)control).CommandManager;
					}
				}
				foreach (Form form in A_1.OwnedForms)
				{
					if (form is JNSAV)
					{
						return ((JNSAV)form).d().CommandManager;
					}
				}
			}
			catch
			{
				return null;
			}
			return null;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00019148 File Offset: 0x00017348
		private void c(object A_1, EventArgs A_2)
		{
			this.a = this.c;
			this.a(null);
			this.a.c(new EventHandler(this.d));
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00019174 File Offset: 0x00017374
		private void d(object A_1, EventArgs A_2)
		{
			this.a(this.a);
			this.a.d(new EventHandler(this.d));
			this.a = null;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x000191A0 File Offset: 0x000173A0
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x000191A8 File Offset: 0x000173A8
		[DefaultValue(true)]
		[Description("Specifies whether the UIPanelManager keeps the properties of merged toolbars once the merged toolbars are released.")]
		public bool KeepMergeSettings
		{
			get
			{
				return this.s;
			}
			set
			{
				if (this.s != value)
				{
					this.s = value;
				}
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000191BA File Offset: 0x000173BA
		internal UICommandManager A()
		{
			return this.c;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x000191C4 File Offset: 0x000173C4
		internal void a(UICommandManager A_1)
		{
			if (this.c != A_1)
			{
				this.a(EventArgs.Empty);
				long num = DateTime.Now.Ticks;
				this.r = true;
				if (this.c != null)
				{
					this.c.b(new JNSCJ(this.a));
					this.c.b(new EventHandler(this.c));
					this.c.b = null;
					this.C();
					this.c.TopRebar.u();
					this.c.LeftRebar.u();
					this.c.BottomRebar.u();
					this.c.RightRebar.u();
				}
				this.c = A_1;
				if (this.c != null)
				{
					this.b(A_1);
					this.c.TopRebar.u();
					this.c.LeftRebar.u();
					this.c.BottomRebar.u();
					this.c.RightRebar.u();
					this.c.a(new JNSCJ(this.a));
					this.c.a(new EventHandler(this.c));
					this.c.b = this;
				}
				this.B();
				this.b(EventArgs.Empty);
				num = DateTime.Now.Ticks - num;
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001933C File Offset: 0x0001753C
		private void a(EventHandler A_1)
		{
			base.Events.AddHandler(UICommandManager.b, A_1);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001934F File Offset: 0x0001754F
		private void b(EventHandler A_1)
		{
			base.Events.RemoveHandler(UICommandManager.b, A_1);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00019364 File Offset: 0x00017564
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[UICommandManager.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00019392 File Offset: 0x00017592
		private void c(EventHandler A_1)
		{
			base.Events.AddHandler(UICommandManager.c, A_1);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x000193A5 File Offset: 0x000175A5
		private void d(EventHandler A_1)
		{
			base.Events.RemoveHandler(UICommandManager.c, A_1);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x000193B8 File Offset: 0x000175B8
		private void b(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[UICommandManager.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x000193E8 File Offset: 0x000175E8
		private void B()
		{
			if (this.TopRebar.m().Count == 0)
			{
				this.d(this.TopRebar);
			}
			else
			{
				this.TopRebar.q();
			}
			if (this.BottomRebar.m().Count == 0)
			{
				this.d(this.BottomRebar);
			}
			else
			{
				this.BottomRebar.q();
			}
			if (this.LeftRebar.m().Count == 0)
			{
				this.d(this.LeftRebar);
			}
			else
			{
				this.LeftRebar.q();
			}
			if (this.RightRebar.m().Count == 0)
			{
				this.d(this.RightRebar);
				return;
			}
			this.RightRebar.q();
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x000194A0 File Offset: 0x000176A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUsageData()
		{
			foreach (object obj in this.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.ResetUsageData();
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x000194F8 File Offset: 0x000176F8
		private void a(object A_1, JNSCI A_2)
		{
			UICommand uicommand;
			if (A_2.b() != null)
			{
				uicommand = A_2.b();
			}
			else
			{
				uicommand = A_2.a();
			}
			if (uicommand.BaseCommand != null)
			{
				uicommand = uicommand.BaseCommand;
			}
			this.Commands.b(uicommand);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001953A File Offset: 0x0001773A
		public void MergeCommandManager(UICommandManager mergedManager)
		{
			this.t = true;
			this.a(mergedManager);
			this.t = false;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00019554 File Offset: 0x00017754
		internal void b(UICommandManager A_1)
		{
			this.g = true;
			if (this.c == null)
			{
				this.c = A_1;
			}
			this.c.g = true;
			this.c.Commands.h();
			foreach (object obj in A_1.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.a(this.a, true);
			}
			this.a = A_1.ImageList;
			this.c = A_1.LargeImageList;
			foreach (object obj2 in this.Commands)
			{
				UICommand uicommand2 = (UICommand)obj2;
				if (uicommand2.Commands.a != null)
				{
					UICommand uicommand3 = A_1.Commands.b(uicommand2.Key);
					if (uicommand3 != null)
					{
						if (uicommand3.MergeType == CommandMergeType.MergeItems)
						{
							uicommand2.Commands.a(uicommand3.Commands, A_1);
						}
					}
					else
					{
						uicommand2.Commands.a(null, A_1);
						uicommand2.Commands.b = false;
					}
				}
			}
			this.CommandBars.a(A_1);
			this.c.g = false;
			this.g = false;
			this.TopRebar.r();
			this.LeftRebar.r();
			this.RightRebar.r();
			this.BottomRebar.r();
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000196EC File Offset: 0x000178EC
		public void UnmergeCommandManager()
		{
			this.t = true;
			this.a(null);
			this.t = false;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00019704 File Offset: 0x00017904
		internal void C()
		{
			this.g = true;
			foreach (object obj in this.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.Commands.a != null)
				{
					try
					{
						UICommandCollection uicommandCollection = uicommand.Commands.a();
						if (uicommandCollection != null)
						{
							uicommand.a(uicommandCollection);
						}
					}
					catch
					{
					}
				}
			}
			this.a = null;
			this.c = null;
			this.CommandBars.a(this.c, this.t);
			this.c.Commands.i();
			this.c.Commands.a(this.Id);
			foreach (object obj2 in this.c.CommandBars)
			{
				UICommandBar uicommandBar = (UICommandBar)obj2;
				uicommandBar.Commands.a(this.Id);
			}
			this.r();
			this.g = false;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001984C File Offset: 0x00017A4C
		internal ImageList a(View A_1, UICommand A_2)
		{
			if (A_1 == View.SmallIcons)
			{
				if (A_2 != null && A_2.l() && this.a != null)
				{
					return this.a;
				}
				return this.ImageList;
			}
			else
			{
				if (A_2 != null && A_2.l() && this.c != null)
				{
					return this.c;
				}
				return this.LargeImageList;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x0001989E File Offset: 0x00017A9E
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x000198A6 File Offset: 0x00017AA6
		[Localizable(true)]
		[DefaultValue(true)]
		[Description("Specifies whether the UICommandManager will merge its commandbars with the commandbars form a UICommandManager in a MDI Parent or MDI Child form.")]
		public bool AllowMerge
		{
			get
			{
				return this.u;
			}
			set
			{
				this.u = value;
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x000198AF File Offset: 0x00017AAF
		private void e(object A_1, EventArgs A_2)
		{
			if (this.H() != null && this.H().P() == null)
			{
				this.d(null);
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x000198CD File Offset: 0x00017ACD
		private void a(object A_1, ControlEventArgs A_2)
		{
			if (A_2.Control is MdiClient)
			{
				JNSBY.b((MdiClient)A_2.Control);
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000198EC File Offset: 0x00017AEC
		private void b(object A_1, ControlEventArgs A_2)
		{
			if (A_2.Control is MdiClient)
			{
				foreach (object obj in this.CommandBars)
				{
					UICommandBar uicommandBar = (UICommandBar)obj;
					if (uicommandBar.CommandBarType == CommandBarType.Menu)
					{
						JNSBY.a((MdiClient)A_2.Control);
						break;
					}
				}
			}
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00019968 File Offset: 0x00017B68
		private void f(object A_1, EventArgs A_2)
		{
			if (this.a != this.z())
			{
				return;
			}
			if (this.z().IsMdiContainer)
			{
				if (this.z().ActiveMdiChild != null && this.AllowMerge)
				{
					UICommandManager uicommandManager = this.b(this.z().ActiveMdiChild);
					if (uicommandManager != null && uicommandManager.AllowMerge)
					{
						this.a(uicommandManager);
						this.r();
						return;
					}
				}
				if (this.AllowMerge)
				{
					this.a(null);
				}
				if (this.K() == null)
				{
					this.z().Width++;
					this.z().Width--;
				}
			}
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00019A10 File Offset: 0x00017C10
		private void g(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				if (this.a is Form)
				{
					this.a(this.a as Form);
				}
				if (this.a != null)
				{
					this.a(JNSBD.a(this.a));
					return;
				}
			}
			else
			{
				this.a(null);
			}
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00019A64 File Offset: 0x00017C64
		private void h(object A_1, EventArgs A_2)
		{
			this.r();
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00019A6C File Offset: 0x00017C6C
		internal JNSCH D()
		{
			if (this.a == null)
			{
				this.a = new JNSCH(this);
			}
			return this.a;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00019A88 File Offset: 0x00017C88
		internal string a(string A_1)
		{
			if (this.a(null, A_1))
			{
				return A_1;
			}
			int num = 0;
			string text = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ") + num;
			while (!this.b(null, text))
			{
				num++;
				text = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ") + num;
			}
			return text;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00019AE0 File Offset: 0x00017CE0
		private void a(UIRebar A_1)
		{
			switch (A_1.b())
			{
			case BarsDockStyle.Left:
				this.a(A_1, global::a.a("ᒵᓎᓏᓝᒻᓎᓋᓊᓛ"));
				return;
			case BarsDockStyle.Top:
				this.a(A_1, global::a.a("ᒽᓘᓙᒻᓎᓋᓊᓛ"));
				return;
			case BarsDockStyle.Bottom:
				this.a(A_1, global::a.a("ᒫᓘᓝᓝᓘᓖᒻᓎᓋᓊᓛ"));
				return;
			case BarsDockStyle.Right:
				this.a(A_1, global::a.a("ᒻᓒᓐᓑᓝᒻᓎᓋᓊᓛ"));
				return;
			default:
				return;
			}
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00019B54 File Offset: 0x00017D54
		private void a(UIRebar A_1, string A_2)
		{
			if (base.Container != null && base.DesignMode)
			{
				int num = 1;
				string name = A_2 + num.ToString();
				INameCreationService nameCreationService = (INameCreationService)this.Site.GetService(typeof(INameCreationService));
				if (nameCreationService != null)
				{
					try
					{
						while (!nameCreationService.IsValidName(name))
						{
							num++;
							name = A_2 + num.ToString();
						}
					}
					catch
					{
						base.Container.Add(A_1);
						return;
					}
					try
					{
						base.Container.Add(A_1, name);
						return;
					}
					catch
					{
						base.Container.Add(A_1);
						return;
					}
				}
				base.Container.Add(A_1);
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00019C1C File Offset: 0x00017E1C
		internal void b(UIRebar A_1)
		{
			A_1.b(true);
			if (base.DesignMode && base.Container != null && A_1.Container == null)
			{
				this.a(A_1);
			}
			if (!this.e)
			{
				if (this.a == null)
				{
					return;
				}
				if (!this.a.Controls.Contains(A_1))
				{
					this.a.Controls.Add(A_1);
				}
				this.c(A_1);
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00019C8C File Offset: 0x00017E8C
		internal void E()
		{
			if (this.a == null)
			{
				return;
			}
			this.a.SuspendLayout();
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this.a.Controls.Count; i++)
			{
				Control control = this.a.Controls[i];
				arrayList.Add(control);
				if (control is UIRebar)
				{
					if ((control.Dock == DockStyle.Top || control.Dock == DockStyle.Bottom) && i > num2)
					{
						num2 = i;
					}
					if (i > num)
					{
						num = i;
					}
				}
				else if ((control is UIStatusBar || control is StatusBar) && i > num)
				{
					num = i;
					num3 = i;
				}
			}
			if (num >= 0)
			{
				for (int j = arrayList.Count - 1; j >= 0; j--)
				{
					Control control = (Control)arrayList[j];
					if (!(control is UIRebar) && !(control is UIStatusBar) && !(control is StatusBar) && j > num)
					{
						this.a.Controls.SetChildIndex(control, num);
					}
					else if (num2 > 0 && control is UIRebar)
					{
						if (control.Dock == DockStyle.Right || control.Dock == DockStyle.Left)
						{
							if (j > num2)
							{
								this.a.Controls.SetChildIndex(control, num2);
							}
						}
						else if (control.Dock == DockStyle.Bottom && num3 >= 0 && j > num3)
						{
							this.ContainerControl.Controls.SetChildIndex(control, num3);
						}
					}
				}
			}
			this.a.ResumeLayout();
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00019E0C File Offset: 0x0001800C
		private void c(UIRebar A_1)
		{
			int childIndex = this.a.Controls.GetChildIndex(A_1);
			int num = childIndex;
			if (A_1.c)
			{
				if (this.c != null && this.c.v())
				{
					int childIndex2 = this.a.Controls.GetChildIndex(this.c, false);
					if (num < childIndex2)
					{
						num = childIndex2;
					}
				}
				if (this.d != null && this.d.v())
				{
					int childIndex3 = this.a.Controls.GetChildIndex(this.d, false);
					if (num < childIndex3)
					{
						num = childIndex3;
					}
				}
			}
			else
			{
				if (this.a != null && this.a.v())
				{
					int childIndex4 = this.a.Controls.GetChildIndex(this.a, false);
					if (num > childIndex4)
					{
						num = childIndex4;
					}
				}
				if (this.b != null && this.b.v())
				{
					int childIndex5 = this.a.Controls.GetChildIndex(this.b, false);
					if (num > childIndex5)
					{
						num = childIndex5;
					}
				}
			}
			if (num != childIndex)
			{
				this.a.Controls.SetChildIndex(A_1, num);
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00019F28 File Offset: 0x00018128
		internal void d(UIRebar A_1)
		{
			if (!this.g)
			{
				if (this.a != null && this.a.Controls.Contains(A_1))
				{
					this.a.Controls.Remove(A_1);
				}
				if (!A_1.IsDisposed)
				{
					A_1.b(false);
				}
			}
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00019F78 File Offset: 0x00018178
		private bool F()
		{
			return this.CommandsStateStyles.SelectedFormatStyle.a() && this.CommandsStateStyles.PressedFormatStyle.a() && this.CommandsStateStyles.DisabledFormatStyle.a() && this.CommandsStateStyles.FormatStyle.a() && this.CommandsStateStyles.HotFormatStyle.a();
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00019FEA File Offset: 0x000181EA
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x00019FF2 File Offset: 0x000181F2
		[Localizable(true)]
		[DefaultValue(true)]
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a command.")]
		public bool ShowToolTips
		{
			get
			{
				return this.v;
			}
			set
			{
				this.v = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00019FFB File Offset: 0x000181FB
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x0001A003 File Offset: 0x00018203
		[DefaultValue(false)]
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a command in a menu window.")]
		public bool ShowToolTipOnMenus
		{
			get
			{
				return this.w;
			}
			set
			{
				this.w = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0001A00C File Offset: 0x0001820C
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x0001A04A File Offset: 0x0001824A
		[Description("Represents the control that contains the UICommandBar controls at the top of the container control.")]
		[DefaultValue(null)]
		[Browsable(false)]
		public UIRebar TopRebar
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIRebar(this);
				}
				else if (this.a.IsDisposed)
				{
					this.a = null;
					this.a = new UIRebar(this);
				}
				return this.a;
			}
			set
			{
				if (!this.e)
				{
					throw new InvalidOperationException();
				}
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0001A06C File Offset: 0x0001826C
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x0001A0CD File Offset: 0x000182CD
		[DefaultValue(null)]
		[Browsable(false)]
		[Description("Represents the control that contains the UICommandBar controls at the bottom of the container control.")]
		public UIRebar BottomRebar
		{
			get
			{
				if (this.b == null)
				{
					this.b = new UIRebar(this);
					this.b.Dock = DockStyle.Bottom;
				}
				else if (this.b.IsDisposed)
				{
					this.b = null;
					this.b = new UIRebar(this);
					this.b.Dock = DockStyle.Bottom;
				}
				return this.b;
			}
			set
			{
				if (!this.e)
				{
					throw new InvalidOperationException();
				}
				if (this.b != value)
				{
					this.b = value;
				}
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0001A0F0 File Offset: 0x000182F0
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x0001A151 File Offset: 0x00018351
		[Description("Represents the control that contains the UICommandBar controls on the left side of the container control.")]
		[DefaultValue(null)]
		[Browsable(false)]
		public UIRebar LeftRebar
		{
			get
			{
				if (this.c == null)
				{
					this.c = new UIRebar(this);
					this.c.Dock = DockStyle.Left;
				}
				else if (this.c.IsDisposed)
				{
					this.c = null;
					this.c = new UIRebar(this);
					this.c.Dock = DockStyle.Left;
				}
				return this.c;
			}
			set
			{
				if (!this.e)
				{
					throw new InvalidOperationException();
				}
				if (this.c != value)
				{
					this.c = value;
				}
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0001A174 File Offset: 0x00018374
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x0001A1D5 File Offset: 0x000183D5
		[Browsable(false)]
		[Description("Represents the control that contains the UICommandBar controls on the right side of the container control.")]
		[DefaultValue(null)]
		public UIRebar RightRebar
		{
			get
			{
				if (this.d == null)
				{
					this.d = new UIRebar(this);
					this.d.Dock = DockStyle.Right;
				}
				else if (this.d.IsDisposed)
				{
					this.d = null;
					this.d = new UIRebar(this);
					this.d.Dock = DockStyle.Right;
				}
				return this.d;
			}
			set
			{
				if (!this.e)
				{
					throw new InvalidOperationException();
				}
				if (this.d != value)
				{
					this.d = value;
				}
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0001A1F5 File Offset: 0x000183F5
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x0001A1FD File Offset: 0x000183FD
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		public object Tag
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

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0001A206 File Offset: 0x00018406
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x0001A20E File Offset: 0x0001840E
		[DefaultValue(CommandStyle.Default)]
		[Description("Specifies how the commands will be drawn on a UICommandBar.")]
		public CommandStyle CommandsStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CommandStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.r();
				}
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x0001A243 File Offset: 0x00018443
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0001A24B File Offset: 0x0001844B
		[Localizable(true)]
		[DefaultValue(null)]
		[Description("The ImageList to use when displaying commands as small icons.")]
		public ImageList ImageList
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
					this.r();
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x0001A263 File Offset: 0x00018463
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x0001A26B File Offset: 0x0001846B
		[DefaultValue(null)]
		[Localizable(true)]
		[Description("The ImageList to use when displaying commands as large icons.")]
		public ImageList LargeImageList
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
					this.r();
				}
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0001A283 File Offset: 0x00018483
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x0001A295 File Offset: 0x00018495
		[Description("Indicates how the text of the commands are aligned, relative to their area, in the commanbars")]
		[DefaultValue(TextAlign.Right)]
		[Localizable(false)]
		public TextAlign TextAlign
		{
			get
			{
				if (this.a == TextAlign.Default)
				{
					return TextAlign.Right;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlign), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.r();
				}
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0001A2CA File Offset: 0x000184CA
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x0001A2D2 File Offset: 0x000184D2
		[Localizable(true)]
		[Description("Represents the default number of days that a command could pass without being clicked before it became infrequent.")]
		[DefaultValue(0)]
		public int DaysForInfrequency
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this.b = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x0001A2E2 File Offset: 0x000184E2
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0001A2F9 File Offset: 0x000184F9
		[Localizable(false)]
		[DefaultValue(View.SmallIcons)]
		[Description("Specifies which ImageList will be used to get the images for the UICommand objects in a popup window.")]
		public View PopupView
		{
			get
			{
				if (this.a == View.Default)
				{
					return this.View;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(View), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.r();
				}
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0001A32E File Offset: 0x0001852E
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x0001A340 File Offset: 0x00018540
		[DefaultValue(View.SmallIcons)]
		[Description("Specifies which ImageList will be used to get the images for the UICommand objects.")]
		[Localizable(false)]
		public View View
		{
			get
			{
				if (this.b == View.Default)
				{
					return View.SmallIcons;
				}
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(View), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.b != value)
				{
					this.b = value;
					this.r();
					for (int i = this.a.Count - 1; i >= 0; i--)
					{
						UICommandBar uicommandBar = this.a[i];
						uicommandBar.Z();
					}
					this.TopRebar.s();
					this.LeftRebar.s();
					this.RightRebar.s();
					this.BottomRebar.s();
					this.OnViewChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001A3E4 File Offset: 0x000185E4
		internal bool b(UICommand A_1, string A_2)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this.a)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand != A_1 && string.Compare(uicommand.Key, A_2, true, invariantCulture) == 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001A45C File Offset: 0x0001865C
		internal bool a(UIContextMenu A_1, string A_2)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this.a)
			{
				UIContextMenu uicontextMenu = (UIContextMenu)obj;
				if (uicontextMenu != A_1 && string.Compare(uicontextMenu.Key, A_2, true, invariantCulture) == 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001A4D4 File Offset: 0x000186D4
		internal bool a(UICommandBar A_1, string A_2)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar != A_1 && string.Compare(uicommandBar.Key, A_2, true, invariantCulture) == 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001A54C File Offset: 0x0001874C
		internal bool b(UICommandBar A_1)
		{
			if (this.e)
			{
				return true;
			}
			CancelCommandBarEventArgs cancelCommandBarEventArgs = new CancelCommandBarEventArgs(A_1);
			this.OnAddingCommandBar(cancelCommandBarEventArgs);
			return !cancelCommandBarEventArgs.Cancel;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001A57C File Offset: 0x0001877C
		internal bool c(UICommandBar A_1)
		{
			CancelCommandBarEventArgs cancelCommandBarEventArgs = new CancelCommandBarEventArgs(A_1);
			this.a(cancelCommandBarEventArgs);
			return !cancelCommandBarEventArgs.Cancel;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001A5A0 File Offset: 0x000187A0
		internal Control G()
		{
			return this.b;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001A5A8 File Offset: 0x000187A8
		internal void c(Control A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001A5BA File Offset: 0x000187BA
		internal UICommandBar H()
		{
			return this.a;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001A5C4 File Offset: 0x000187C4
		internal void d(UICommandBar A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					UICommandBar uicommandBar = this.a;
					this.a = null;
					uicommandBar.c = false;
					if (uicommandBar.e != null)
					{
						uicommandBar.e.c(false);
					}
					uicommandBar.a(null);
					uicommandBar.e(null);
				}
				this.a = A_1;
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001A620 File Offset: 0x00018820
		internal void a(CommandCloseReason A_1)
		{
			if (this.a != null)
			{
				if (!this.a.a(A_1))
				{
					return;
				}
				UICommandBar uicommandBar = this.a;
				this.a = null;
				uicommandBar.c = false;
				if (uicommandBar.e != null)
				{
					uicommandBar.e.c(false);
				}
				uicommandBar.a(null);
				uicommandBar.e(null);
			}
			this.a = null;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001A684 File Offset: 0x00018884
		internal void I()
		{
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				uicommandBar.V();
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001A6DC File Offset: 0x000188DC
		internal bool e(UICommandBar A_1)
		{
			return this.b == null && (this.a == null || this.a == A_1);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001A6FC File Offset: 0x000188FC
		internal bool J()
		{
			return base.DesignMode;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001A704 File Offset: 0x00018904
		internal void a(UIContextMenu A_1)
		{
			A_1.a = this;
			if (base.DesignMode && base.Container != null && A_1.Container == null)
			{
				base.Container.Add(A_1);
			}
			A_1.i();
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001A737 File Offset: 0x00018937
		internal void b(UIContextMenu A_1)
		{
			if (base.DesignMode && base.Container != null && A_1.Container != null)
			{
				A_1.Container.Remove(A_1);
			}
			A_1.a = null;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001A764 File Offset: 0x00018964
		private UICommandBar K()
		{
			foreach (object obj in this.CommandBars)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.Visible && uicommandBar.Enabled && uicommandBar.CommandBarType == CommandBarType.Menu)
				{
					return uicommandBar;
				}
			}
			return null;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001A7D8 File Offset: 0x000189D8
		internal bool L()
		{
			if (this.H() == null || this.CommandBars.Count == 1)
			{
				return false;
			}
			int num = this.CommandBars.IndexOf(this.H());
			if (num >= 0)
			{
				for (int i = num + 1; i < this.CommandBars.Count; i++)
				{
					UICommandBar uicommandBar = this.CommandBars[i];
					if (uicommandBar.Visible)
					{
						uicommandBar.a = Cursor.Position;
						this.d(uicommandBar);
						uicommandBar.ax();
						return true;
					}
				}
				for (int j = num - 1; j >= 0; j--)
				{
					UICommandBar uicommandBar2 = this.CommandBars[j];
					if (uicommandBar2.Visible)
					{
						uicommandBar2.a = Cursor.Position;
						this.d(uicommandBar2);
						uicommandBar2.ax();
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0001A8A0 File Offset: 0x00018AA0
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

		// Token: 0x060004FB RID: 1275 RVA: 0x0001A8FC File Offset: 0x00018AFC
		private bool a(char A_1)
		{
			if (this.H() != null && this.H().a(A_1))
			{
				return true;
			}
			foreach (object obj in this.CommandBars)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.Enabled && uicommandBar.Visible && uicommandBar.a(A_1))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0001A988 File Offset: 0x00018B88
		private bool a(Shortcut A_1, Control A_2, Message A_3)
		{
			foreach (object obj in this.CommandBars)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.a(A_1, uicommandBar.Commands, A_2, A_3))
				{
					return true;
				}
			}
			if (this.a == ShortcutBehavior.Always)
			{
				foreach (object obj2 in this.Commands)
				{
					UICommand uicommand = (UICommand)obj2;
					if (uicommand.IsVisible && uicommand.IsEnabled && uicommand.Shortcut == A_1)
					{
						if (A_2 == null || A_2.PreProcessControlMessage(ref A_3) == PreProcessControlState.MessageNotNeeded)
						{
							uicommand.ar();
						}
						else if (A_2 != null)
						{
							JNSBI.b b = default(JNSBI.b);
							b.a = A_3.HWnd;
							b.c = A_3.LParam;
							b.b = A_3.WParam;
							b.a = A_3.Msg;
							JNSBI.a(ref b);
							JNSBI.b(ref b);
						}
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0001AADC File Offset: 0x00018CDC
		private bool a(ref Message A_1)
		{
			bool result = false;
			if (this.a == null || !this.a.Enabled || !this.a.Visible)
			{
				return false;
			}
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (this.z() != Form.ActiveForm && (Form.ActiveForm == null || Form.ActiveForm.ActiveMdiChild == null || Form.ActiveForm.ActiveMdiChild != this.z()))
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
			if (msg <= 164)
			{
				if (msg != 28)
				{
					if (msg != 161 && msg != 164)
					{
						return result;
					}
				}
				else
				{
					if (this.H() != null)
					{
						this.a(CommandCloseReason.AppFocusChange);
						return result;
					}
					return result;
				}
			}
			else if (msg <= 262)
			{
				if (msg != 167)
				{
					switch (msg)
					{
					case 256:
					{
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
										goto IL_40F;
									}
									if (this.H() != null)
									{
										this.a(CommandCloseReason.Keyboard);
										return true;
									}
									return result;
								}
								else
								{
									if (this.H() != null)
									{
										if (this.H().W() != null && this.H().W().b())
										{
											if (this.H().W().d)
											{
												if (this.H().W().a != null && this.H().W().a.Control != null)
												{
													JNSBD.a(this.H().W().a.Control);
												}
											}
											else if (this.H().W().a != null && this.H().W().a.IsParent)
											{
												if (this.H().I())
												{
													this.H().aC();
												}
												else
												{
													this.H().aw();
												}
											}
											else if (this.H().W().a != null)
											{
												this.H().W().a.ar();
											}
										}
										return true;
									}
									return result;
								}
							}
						}
						else
						{
							switch (num2)
							{
							case 37:
								if (this.H() != null)
								{
									this.H().aw();
									return true;
								}
								return result;
							case 38:
								if (this.H() != null)
								{
									this.H().aB();
									return true;
								}
								return result;
							case 39:
								break;
							case 40:
								if (this.H() != null)
								{
									this.H().aC();
									return true;
								}
								return result;
							default:
								if (num2 != 93)
								{
									if (num2 != 131081)
									{
										goto IL_40F;
									}
									if (this.H() != null)
									{
										this.L();
										return result;
									}
									return result;
								}
								else
								{
									if (this.c() == null)
									{
										return result;
									}
									Control control = null;
									SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
									securityPermission.Assert();
									try
									{
										control = Control.FromHandle(A_1.HWnd);
									}
									catch
									{
									}
									finally
									{
										CodeAccessPermission.RevertAssert();
									}
									if (control != null && this.a(control))
									{
										return true;
									}
									return result;
								}
								break;
							}
						}
						if (this.H() != null)
						{
							this.H().aD();
							return true;
						}
						return result;
						IL_40F:
						Shortcut shortcut = (Shortcut)num;
						if (!Enum.IsDefined(typeof(Shortcut), shortcut))
						{
							return result;
						}
						SecurityPermission securityPermission2 = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
						securityPermission2.Assert();
						Control control2 = null;
						try
						{
							control2 = Control.FromHandle(A_1.HWnd);
						}
						catch
						{
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
						}
						if (this.a != null && this.a.Count > 0 && control2 != null && this.a.ContainsKey(control2))
						{
							if (control2.PreProcessControlMessage(ref A_1) != PreProcessControlState.MessageNotNeeded)
							{
								return result;
							}
							UIContextMenu uicontextMenu = (UIContextMenu)this.a[control2];
							if (uicontextMenu != null && uicontextMenu.a(shortcut, uicontextMenu.Commands, control2, A_1))
							{
								return true;
							}
						}
						if (this.H() != null && this.H().P() == null)
						{
							if (this.H().a(shortcut, this.H().Commands, control2, A_1))
							{
								return true;
							}
							if (this.a(shortcut, control2, A_1))
							{
								return true;
							}
							return result;
						}
						else
						{
							if (this.a == null)
							{
								return result;
							}
							Control a_ = null;
							SecurityPermission securityPermission3 = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
							securityPermission3.Assert();
							try
							{
								a_ = Control.FromHandle(A_1.HWnd);
							}
							catch
							{
							}
							finally
							{
								CodeAccessPermission.RevertAssert();
							}
							if (this.a(shortcut, a_, A_1))
							{
								return true;
							}
							return result;
						}
						break;
					}
					case 257:
						if ((int)A_1.WParam == 93 && this.H() != null && this.H().P() == null)
						{
							Point a_2 = Point.Empty;
							if (this.H().W() != null)
							{
								a_2 = this.H().W().c.Location;
							}
							this.a(this.H(), a_2);
							this.d(null);
							return true;
						}
						return result;
					case 258:
						if (this.H() != null)
						{
							this.a((char)((int)A_1.WParam));
							return true;
						}
						return result;
					case 259:
						return result;
					case 260:
						break;
					case 261:
						if (Control.ModifierKeys != Keys.Control && ((int)A_1.WParam == 18 || (int)A_1.WParam == 121) && (!this.c || (int)A_1.WParam != 121))
						{
							if (this.H() != null)
							{
								this.d(null);
							}
							else if (this.x)
							{
								UICommandBar uicommandBar = this.K();
								if (uicommandBar != null && uicommandBar.aM())
								{
									this.d(uicommandBar);
								}
							}
							else
							{
								this.x = true;
							}
							return true;
						}
						return result;
					case 262:
					{
						if (this.H() != null)
						{
							return result;
						}
						bool flag = false;
						Shortcut shortcut2;
						if ((int)A_1.WParam == 121)
						{
							int num3 = this.a(A_1.WParam);
							shortcut2 = (Shortcut)num3;
						}
						else
						{
							flag = true;
							shortcut2 = (Shortcut)262144 + (int)A_1.WParam;
						}
						if (Enum.IsDefined(typeof(Shortcut), shortcut2) && (!flag || !char.IsLetterOrDigit((char)((int)A_1.WParam))))
						{
							return result;
						}
						UICommandBar uicommandBar2 = this.K();
						int num4 = A_1.LParam.ToInt32();
						if ((num4 & 4194304) == 4194304)
						{
							return result;
						}
						char a_3 = (char)((int)A_1.WParam);
						if (!char.IsLetterOrDigit(a_3))
						{
							return result;
						}
						if (uicommandBar2 != null && uicommandBar2.a(a_3))
						{
							return true;
						}
						if (this.a == null)
						{
							return result;
						}
						using (IEnumerator enumerator = this.CommandBars.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								UICommandBar uicommandBar3 = (UICommandBar)obj;
								if (uicommandBar3.Visible && uicommandBar3.Enabled && uicommandBar3.a(a_3))
								{
									result = true;
									break;
								}
							}
							return result;
						}
						break;
					}
					default:
						return result;
					}
					this.c = false;
					if (this.H() != null)
					{
						if ((int)A_1.WParam != 18 && (int)A_1.WParam != 121)
						{
							Shortcut shortcut3 = (Shortcut)262144 + (int)A_1.WParam;
							if (!Enum.IsDefined(typeof(Shortcut), shortcut3))
							{
								this.a((char)((int)A_1.WParam));
							}
							return true;
						}
						this.x = false;
						result = true;
						this.d(null);
						return result;
					}
					else
					{
						Shortcut shortcut4;
						if ((int)A_1.WParam == 121)
						{
							int num5 = this.a(A_1.WParam);
							shortcut4 = (Shortcut)num5;
						}
						else
						{
							shortcut4 = (Shortcut)262144 + (int)A_1.WParam;
						}
						if (!Enum.IsDefined(typeof(Shortcut), shortcut4))
						{
							return result;
						}
						SecurityPermission securityPermission4 = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
						securityPermission4.Assert();
						Control control3 = null;
						try
						{
							control3 = Control.FromHandle(A_1.HWnd);
						}
						catch
						{
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
						}
						if (this.a != null && this.a.Count > 0 && control3 != null && this.a.ContainsKey(control3))
						{
							UIContextMenu uicontextMenu2 = (UIContextMenu)this.a[control3];
							if (uicontextMenu2 != null && uicontextMenu2.a(shortcut4, uicontextMenu2.Commands, control3, A_1))
							{
								if (shortcut4 == Shortcut.F10)
								{
									this.c = true;
								}
								return true;
							}
						}
						if (this.H() != null && this.H().P() == null)
						{
							if (this.H().a(shortcut4, this.H().Commands, control3, A_1))
							{
								return true;
							}
							if (this.a(shortcut4, control3, A_1))
							{
								if (shortcut4 == Shortcut.F10)
								{
									this.c = true;
								}
								return true;
							}
							return result;
						}
						else
						{
							if (this.a != null && this.a(shortcut4, control3, A_1))
							{
								if (shortcut4 == Shortcut.F10)
								{
									this.c = true;
								}
								return true;
							}
							return result;
						}
					}
				}
			}
			else
			{
				switch (msg)
				{
				case 513:
				case 516:
				case 519:
					break;
				case 514:
				case 515:
				case 518:
					return result;
				case 517:
				{
					if (this.c() == null)
					{
						return result;
					}
					Control control4 = null;
					SecurityPermission securityPermission5 = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
					securityPermission5.Assert();
					try
					{
						control4 = Control.FromHandle(A_1.HWnd);
					}
					catch
					{
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					if (control4 != null && this.a(control4))
					{
						return true;
					}
					return result;
				}
				default:
					if (msg != 523)
					{
						return result;
					}
					break;
				}
			}
			if (this.H() != null)
			{
				this.a(CommandCloseReason.AppClicked);
			}
			this.b(false);
			return false;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0001B56C File Offset: 0x0001976C
		bool IMessageFilter.PreFilterMessage(ref Message msg)
		{
			return this.a(ref msg);
		}

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x060004FF RID: 1279 RVA: 0x0001B575 File Offset: 0x00019775
		// (remove) Token: 0x06000500 RID: 1280 RVA: 0x0001B588 File Offset: 0x00019788
		[Description("Occurs after a layout is loaded.")]
		public event EventHandler LayoutLoad
		{
			add
			{
				base.Events.AddHandler(UICommandManager.e, value);
			}
			remove
			{
				base.Events.AddHandler(UICommandManager.e, value);
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0001B59C File Offset: 0x0001979C
		protected virtual void OnLayoutLoad(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UICommandManager.e] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06000502 RID: 1282 RVA: 0x0001B5CA File Offset: 0x000197CA
		// (remove) Token: 0x06000503 RID: 1283 RVA: 0x0001B5DD File Offset: 0x000197DD
		[Description("Occurs after the CurrentLayout property has changed.")]
		public event EventHandler CurrentLayoutChanged
		{
			add
			{
				base.Events.AddHandler(UICommandManager.f, value);
			}
			remove
			{
				base.Events.AddHandler(UICommandManager.f, value);
			}
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001B5F0 File Offset: 0x000197F0
		protected virtual void OnCurrentLayoutChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UICommandManager.f] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06000505 RID: 1285 RVA: 0x0001B61E File Offset: 0x0001981E
		// (remove) Token: 0x06000506 RID: 1286 RVA: 0x0001B631 File Offset: 0x00019831
		[Description("Occurs before the CurrentLayout property has changed")]
		public event CancelEventHandler CurrentLayoutChanging
		{
			add
			{
				base.Events.AddHandler(UICommandManager.g, value);
			}
			remove
			{
				base.Events.AddHandler(UICommandManager.g, value);
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001B644 File Offset: 0x00019844
		protected virtual void OnCurrentLayoutChanging(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[UICommandManager.g] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06000508 RID: 1288 RVA: 0x0001B672 File Offset: 0x00019872
		// (remove) Token: 0x06000509 RID: 1289 RVA: 0x0001B685 File Offset: 0x00019885
		[Description("Occurs when the View property has changed.")]
		public event EventHandler ViewChanged
		{
			add
			{
				base.Events.AddHandler(UICommandManager.h, value);
			}
			remove
			{
				base.Events.AddHandler(UICommandManager.h, value);
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001B698 File Offset: 0x00019898
		protected virtual void OnViewChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UICommandManager.h] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x0600050B RID: 1291 RVA: 0x0001B6C6 File Offset: 0x000198C6
		// (remove) Token: 0x0600050C RID: 1292 RVA: 0x0001B6D9 File Offset: 0x000198D9
		[Description("Event fired when a UICommandBar is about to be added to the CommandBars collection.")]
		public event CancelCommandBarEventHandler AddingCommandBar
		{
			add
			{
				base.Events.AddHandler(UICommandManager.i, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.i, value);
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001B6EC File Offset: 0x000198EC
		protected virtual void OnAddingCommandBar(CancelCommandBarEventArgs e)
		{
			CancelCommandBarEventHandler cancelCommandBarEventHandler = base.Events[UICommandManager.i] as CancelCommandBarEventHandler;
			if (cancelCommandBarEventHandler != null)
			{
				cancelCommandBarEventHandler(this, e);
			}
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x0600050E RID: 1294 RVA: 0x0001B71A File Offset: 0x0001991A
		// (remove) Token: 0x0600050F RID: 1295 RVA: 0x0001B72D File Offset: 0x0001992D
		[Description("Event fired when the VisualStyle property changes.")]
		public event EventHandler VisualStyleChanged
		{
			add
			{
				base.Events.AddHandler(UICommandManager.j, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.j, value);
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001B740 File Offset: 0x00019940
		protected virtual void OnVisualStyleChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UICommandManager.j] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06000511 RID: 1297 RVA: 0x0001B76E File Offset: 0x0001996E
		// (remove) Token: 0x06000512 RID: 1298 RVA: 0x0001B781 File Offset: 0x00019981
		[Description("Event fired when the system colors change.")]
		public event EventHandler SystemColorsChanged
		{
			add
			{
				base.Events.AddHandler(UICommandManager.k, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.k, value);
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001B794 File Offset: 0x00019994
		protected virtual void OnSystemColorsChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UICommandManager.k] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06000514 RID: 1300 RVA: 0x0001B7C2 File Offset: 0x000199C2
		// (remove) Token: 0x06000515 RID: 1301 RVA: 0x0001B7D5 File Offset: 0x000199D5
		[Description("Event fired when the ContainerControl property changes.")]
		public event EventHandler ContainerControlChanged
		{
			add
			{
				base.Events.AddHandler(UICommandManager.l, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.l, value);
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0001B7E8 File Offset: 0x000199E8
		protected virtual void OnContainerControlChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UICommandManager.l] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06000517 RID: 1303 RVA: 0x0001B816 File Offset: 0x00019A16
		// (remove) Token: 0x06000518 RID: 1304 RVA: 0x0001B829 File Offset: 0x00019A29
		[Description("Event fired when the UseThemes property changes.")]
		public event EventHandler UseThemesChanged
		{
			add
			{
				base.Events.AddHandler(UICommandManager.m, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.m, value);
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001B83C File Offset: 0x00019A3C
		protected virtual void OnUseThemesChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UICommandManager.m] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0001B86A File Offset: 0x00019A6A
		internal void e(EventHandler A_1)
		{
			base.Events.AddHandler(UICommandManager.n, A_1);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0001B87D File Offset: 0x00019A7D
		internal void f(EventHandler A_1)
		{
			base.Events.RemoveHandler(UICommandManager.n, A_1);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001B890 File Offset: 0x00019A90
		internal void c(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[UICommandManager.n] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0001B8BE File Offset: 0x00019ABE
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0001B8C6 File Offset: 0x00019AC6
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
					this.r();
				}
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001B8E3 File Offset: 0x00019AE3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSmallImageSize()
		{
			return !this.a.Equals(new Size(16, 16));
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001B907 File Offset: 0x00019B07
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSmallImageSize()
		{
			this.SmallImageSize = new Size(16, 16);
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0001B918 File Offset: 0x00019B18
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0001B920 File Offset: 0x00019B20
		[Description("Determines the size that images will have when drawing a command in large icons view.")]
		[Localizable(true)]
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
					this.r();
				}
			}
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001B93D File Offset: 0x00019B3D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeImageSize()
		{
			return !this.b.Equals(new Size(24, 24));
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001B961 File Offset: 0x00019B61
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeImageSize()
		{
			this.LargeImageSize = new Size(24, 24);
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001B972 File Offset: 0x00019B72
		internal void a(CancelCommandBarEventHandler A_1)
		{
			base.Events.AddHandler(UICommandManager.o, A_1);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001B985 File Offset: 0x00019B85
		internal void b(CancelCommandBarEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommandManager.o, A_1);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001B998 File Offset: 0x00019B98
		internal void a(CancelCommandBarEventArgs A_1)
		{
			CancelCommandBarEventHandler cancelCommandBarEventHandler = base.Events[UICommandManager.o] as CancelCommandBarEventHandler;
			if (cancelCommandBarEventHandler != null)
			{
				cancelCommandBarEventHandler(this, A_1);
			}
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06000528 RID: 1320 RVA: 0x0001B9C6 File Offset: 0x00019BC6
		// (remove) Token: 0x06000529 RID: 1321 RVA: 0x0001B9D9 File Offset: 0x00019BD9
		[Description("Event fired when a UICommandBar was added to the CommandBars collection")]
		public event CommandBarEventHandler CommandBarAdded
		{
			add
			{
				base.Events.AddHandler(UICommandManager.p, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.p, value);
			}
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0001B9EC File Offset: 0x00019BEC
		protected virtual void OnCommandBarAdded(CommandBarEventArgs e)
		{
			CommandBarEventHandler commandBarEventHandler = base.Events[UICommandManager.p] as CommandBarEventHandler;
			if (commandBarEventHandler != null)
			{
				commandBarEventHandler(this, e);
			}
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x0600052B RID: 1323 RVA: 0x0001BA1A File Offset: 0x00019C1A
		// (remove) Token: 0x0600052C RID: 1324 RVA: 0x0001BA2D File Offset: 0x00019C2D
		[Description("Event fired when a UICommandBar was removed from the CommandBars collection")]
		public event CommandBarEventHandler CommandBarRemoved
		{
			add
			{
				base.Events.AddHandler(UICommandManager.q, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.q, value);
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001BA40 File Offset: 0x00019C40
		protected virtual void OnCommandBarRemoved(CommandBarEventArgs e)
		{
			CommandBarEventHandler commandBarEventHandler = base.Events[UICommandManager.q] as CommandBarEventHandler;
			if (commandBarEventHandler != null)
			{
				commandBarEventHandler(this, e);
			}
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001BA6E File Offset: 0x00019C6E
		internal void a(JNSCJ A_1)
		{
			base.Events.AddHandler(UICommandManager.r, A_1);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001BA81 File Offset: 0x00019C81
		internal void b(JNSCJ A_1)
		{
			base.Events.RemoveHandler(UICommandManager.q, A_1);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001BA94 File Offset: 0x00019C94
		internal void a(JNSCI A_1)
		{
			JNSCJ jnscj = base.Events[UICommandManager.r] as JNSCJ;
			if (jnscj != null)
			{
				jnscj(this, A_1);
			}
		}

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06000531 RID: 1329 RVA: 0x0001BAC2 File Offset: 0x00019CC2
		// (remove) Token: 0x06000532 RID: 1330 RVA: 0x0001BAD5 File Offset: 0x00019CD5
		[Description("Occurs when the mouse pointer hovers over one of the command.")]
		public event CommandEventHandler CommandMouseHover
		{
			add
			{
				base.Events.AddHandler(UICommandManager.s, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.s, value);
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001BAE8 File Offset: 0x00019CE8
		protected virtual void OnCommandMouseHover(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandManager.s] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06000534 RID: 1332 RVA: 0x0001BB16 File Offset: 0x00019D16
		// (remove) Token: 0x06000535 RID: 1333 RVA: 0x0001BB29 File Offset: 0x00019D29
		[Description("Occurs when the mouse pointer leaves one of the command.")]
		public event CommandEventHandler CommandMouseLeave
		{
			add
			{
				base.Events.AddHandler(UICommandManager.t, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.t, value);
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001BB3C File Offset: 0x00019D3C
		protected virtual void OnCommandMouseLeave(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandManager.t] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06000537 RID: 1335 RVA: 0x0001BB6A File Offset: 0x00019D6A
		// (remove) Token: 0x06000538 RID: 1336 RVA: 0x0001BB7D File Offset: 0x00019D7D
		[Description("Occurs when the user clicks on a UICommand.")]
		public event CommandEventHandler CommandClick
		{
			add
			{
				base.Events.AddHandler(UICommandManager.u, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.u, value);
			}
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001BB90 File Offset: 0x00019D90
		protected virtual void OnCommandClick(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandManager.u] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x0600053A RID: 1338 RVA: 0x0001BBBE File Offset: 0x00019DBE
		// (remove) Token: 0x0600053B RID: 1339 RVA: 0x0001BBD1 File Offset: 0x00019DD1
		[Description("Event fired when the ControlValue property of one of the commands has changed.")]
		public event CommandEventHandler CommandControlValueChanged
		{
			add
			{
				base.Events.AddHandler(UICommandManager.v, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.v, value);
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001BBE4 File Offset: 0x00019DE4
		protected virtual void OnCommandControlValueChanged(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandManager.v] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x0600053D RID: 1341 RVA: 0x0001BC12 File Offset: 0x00019E12
		// (remove) Token: 0x0600053E RID: 1342 RVA: 0x0001BC25 File Offset: 0x00019E25
		[Description("Occurs when the drop-down window of one of the commands is dismissed and disappears.")]
		public event CommandEventHandler CommandCloseUp
		{
			add
			{
				base.Events.AddHandler(UICommandManager.w, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.w, value);
			}
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001BC38 File Offset: 0x00019E38
		protected virtual void OnCommandCloseUp(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandManager.w] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06000540 RID: 1344 RVA: 0x0001BC66 File Offset: 0x00019E66
		// (remove) Token: 0x06000541 RID: 1345 RVA: 0x0001BC79 File Offset: 0x00019E79
		[Description("Occurs when the drop-down window of one of the commands is about to be closed.")]
		public event CommandClosingEventHandler CommandClosing
		{
			add
			{
				base.Events.AddHandler(UICommandManager.x, value);
			}
			remove
			{
				base.Events.AddHandler(UICommandManager.x, value);
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0001BC8C File Offset: 0x00019E8C
		protected virtual void OnCommandClosing(CommandClosingEventArgs e)
		{
			CommandClosingEventHandler commandClosingEventHandler = base.Events[UICommandManager.x] as CommandClosingEventHandler;
			if (commandClosingEventHandler != null)
			{
				commandClosingEventHandler(this, e);
			}
		}

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06000543 RID: 1347 RVA: 0x0001BCBA File Offset: 0x00019EBA
		// (remove) Token: 0x06000544 RID: 1348 RVA: 0x0001BCCD File Offset: 0x00019ECD
		[Description("Occurs before one of the commands in the UICommandManager displays its list of subcommands.")]
		public event CommandEventHandler CommandPopup
		{
			add
			{
				base.Events.AddHandler(UICommandManager.y, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.y, value);
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001BCE0 File Offset: 0x00019EE0
		protected virtual void OnCommandPopup(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandManager.y] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001BD0E File Offset: 0x00019F0E
		internal void g(EventHandler A_1)
		{
			base.Events.AddHandler(UICommandManager.z, A_1);
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0001BD21 File Offset: 0x00019F21
		internal void h(EventHandler A_1)
		{
			base.Events.RemoveHandler(UICommandManager.z, A_1);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0001BD34 File Offset: 0x00019F34
		internal void d(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[UICommandManager.z] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x06000549 RID: 1353 RVA: 0x0001BD62 File Offset: 0x00019F62
		// (remove) Token: 0x0600054A RID: 1354 RVA: 0x0001BD75 File Offset: 0x00019F75
		[Description("Occurs when one of the dialogs used for customization is about to be shown.")]
		public event CancelDialogEventHandler ShowingCustomizeDialog
		{
			add
			{
				base.Events.AddHandler(UICommandManager.A, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.A, value);
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0001BD88 File Offset: 0x00019F88
		protected virtual void OnShowingCustomizeDialog(CancelDialogEventArgs e)
		{
			CancelDialogEventHandler cancelDialogEventHandler = base.Events[UICommandManager.A] as CancelDialogEventHandler;
			if (cancelDialogEventHandler != null)
			{
				cancelDialogEventHandler(this, e);
			}
		}

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x0600054C RID: 1356 RVA: 0x0001BDB6 File Offset: 0x00019FB6
		// (remove) Token: 0x0600054D RID: 1357 RVA: 0x0001BDC9 File Offset: 0x00019FC9
		[Description("Occurs when one of the dialogs used for customization is shown.")]
		public event DialogEventHandler CustomizeDialogShown
		{
			add
			{
				base.Events.AddHandler(UICommandManager.B, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandManager.B, value);
			}
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001BDDC File Offset: 0x00019FDC
		protected virtual void OnCustomizeDialogShown(DialogEventArgs e)
		{
			DialogEventHandler dialogEventHandler = base.Events[UICommandManager.B] as DialogEventHandler;
			if (dialogEventHandler != null)
			{
				dialogEventHandler(this, e);
			}
		}

		// Token: 0x040000E8 RID: 232
		private JanusApplicationSettings a;

		// Token: 0x040000E9 RID: 233
		private bool a;

		// Token: 0x040000EA RID: 234
		private string a;

		// Token: 0x040000EB RID: 235
		internal bool b;

		// Token: 0x040000EC RID: 236
		private ContextMenu a;

		// Token: 0x040000ED RID: 237
		private bool c;

		// Token: 0x040000EE RID: 238
		private Hashtable a;

		// Token: 0x040000EF RID: 239
		private Container a;

		// Token: 0x040000F0 RID: 240
		private UIBarsLicenseProvider.a a;

		// Token: 0x040000F1 RID: 241
		private static readonly object a = new object();

		// Token: 0x040000F2 RID: 242
		private static bool d;

		// Token: 0x040000F3 RID: 243
		private bool e;

		// Token: 0x040000F4 RID: 244
		private bool f;

		// Token: 0x040000F5 RID: 245
		private JNSAP a;

		// Token: 0x040000F6 RID: 246
		private UIEditContextMenu a;

		// Token: 0x040000F7 RID: 247
		private Guid a = Guid.Empty;

		// Token: 0x040000F8 RID: 248
		private UICommandBarsLayout a;

		// Token: 0x040000F9 RID: 249
		private UICommandBarsLayout b;

		// Token: 0x040000FA RID: 250
		private UICommandBarsLayoutCollection a;

		// Token: 0x040000FB RID: 251
		private Stream a;

		// Token: 0x040000FC RID: 252
		internal bool g;

		// Token: 0x040000FD RID: 253
		internal bool h;

		// Token: 0x040000FE RID: 254
		private UICommandCollection a;

		// Token: 0x040000FF RID: 255
		private UICommandCategoryCollection a;

		// Token: 0x04000100 RID: 256
		private UICommandBarCollection a;

		// Token: 0x04000101 RID: 257
		private UIContextMenuCollection a;

		// Token: 0x04000102 RID: 258
		private bool? a;

		// Token: 0x04000103 RID: 259
		private bool i = true;

		// Token: 0x04000104 RID: 260
		private bool j = true;

		// Token: 0x04000105 RID: 261
		private BuiltInTextList a;

		// Token: 0x04000106 RID: 262
		private Control a;

		// Token: 0x04000107 RID: 263
		private JNSAO a;

		// Token: 0x04000108 RID: 264
		private UICommand a;

		// Token: 0x04000109 RID: 265
		private bool k;

		// Token: 0x0400010A RID: 266
		private bool l = true;

		// Token: 0x0400010B RID: 267
		private InheritableBoolean a;

		// Token: 0x0400010C RID: 268
		private InheritableBoolean b;

		// Token: 0x0400010D RID: 269
		private ShortcutBehavior a;

		// Token: 0x0400010E RID: 270
		private InheritableBoolean c;

		// Token: 0x0400010F RID: 271
		private bool m;

		// Token: 0x04000110 RID: 272
		private InheritableBoolean d;

		// Token: 0x04000111 RID: 273
		private bool n;

		// Token: 0x04000112 RID: 274
		private int a = 5000;

		// Token: 0x04000113 RID: 275
		private bool o;

		// Token: 0x04000114 RID: 276
		private bool p = true;

		// Token: 0x04000115 RID: 277
		private VisualStyle a = VisualStyle.Office2003;

		// Token: 0x04000116 RID: 278
		private Office2007ColorScheme a;

		// Token: 0x04000117 RID: 279
		private Color a;

		// Token: 0x04000118 RID: 280
		private VisualStyleManager a;

		// Token: 0x04000119 RID: 281
		private string b;

		// Token: 0x0400011A RID: 282
		private JanusColorScheme a;

		// Token: 0x0400011B RID: 283
		private UIStateStyles a;

		// Token: 0x0400011C RID: 284
		private UIPopupSettings a;

		// Token: 0x0400011D RID: 285
		private DropDownAnimation a = DropDownAnimation.System;

		// Token: 0x0400011E RID: 286
		private UIFormatStyle a;

		// Token: 0x0400011F RID: 287
		internal bool q;

		// Token: 0x04000120 RID: 288
		private bool r = true;

		// Token: 0x04000121 RID: 289
		private UIContextMenu a;

		// Token: 0x04000122 RID: 290
		private UICommand b;

		// Token: 0x04000123 RID: 291
		private Form a;

		// Token: 0x04000124 RID: 292
		private UICommandManager a;

		// Token: 0x04000125 RID: 293
		private bool s = true;

		// Token: 0x04000126 RID: 294
		private UICommandManager b;

		// Token: 0x04000127 RID: 295
		private UICommandManager c;

		// Token: 0x04000128 RID: 296
		private static readonly object b = new object();

		// Token: 0x04000129 RID: 297
		private static readonly object c = new object();

		// Token: 0x0400012A RID: 298
		private bool t;

		// Token: 0x0400012B RID: 299
		private bool u = true;

		// Token: 0x0400012C RID: 300
		private JNSCH a;

		// Token: 0x0400012D RID: 301
		private bool v = true;

		// Token: 0x0400012E RID: 302
		private bool w;

		// Token: 0x0400012F RID: 303
		private UIRebar a;

		// Token: 0x04000130 RID: 304
		private UIRebar b;

		// Token: 0x04000131 RID: 305
		private UIRebar c;

		// Token: 0x04000132 RID: 306
		private UIRebar d;

		// Token: 0x04000133 RID: 307
		private object d;

		// Token: 0x04000134 RID: 308
		private CommandStyle a;

		// Token: 0x04000135 RID: 309
		internal ImageList a;

		// Token: 0x04000136 RID: 310
		private ImageList b;

		// Token: 0x04000137 RID: 311
		internal ImageList c;

		// Token: 0x04000138 RID: 312
		private ImageList d;

		// Token: 0x04000139 RID: 313
		private TextAlign a = TextAlign.Right;

		// Token: 0x0400013A RID: 314
		private int b;

		// Token: 0x0400013B RID: 315
		private View a = View.SmallIcons;

		// Token: 0x0400013C RID: 316
		private View b = View.SmallIcons;

		// Token: 0x0400013D RID: 317
		private Control b;

		// Token: 0x0400013E RID: 318
		private UICommandBar a;

		// Token: 0x0400013F RID: 319
		private bool x = true;

		// Token: 0x04000140 RID: 320
		private static readonly object e = new object();

		// Token: 0x04000141 RID: 321
		private static readonly object f = new object();

		// Token: 0x04000142 RID: 322
		private static readonly object g = new object();

		// Token: 0x04000143 RID: 323
		private static readonly object h = new object();

		// Token: 0x04000144 RID: 324
		private static readonly object i = new object();

		// Token: 0x04000145 RID: 325
		private static readonly object j = new object();

		// Token: 0x04000146 RID: 326
		private static readonly object k = new object();

		// Token: 0x04000147 RID: 327
		private static readonly object l = new object();

		// Token: 0x04000148 RID: 328
		private static readonly object m = new object();

		// Token: 0x04000149 RID: 329
		private static readonly object n = new object();

		// Token: 0x0400014A RID: 330
		private Size a = new Size(16, 16);

		// Token: 0x0400014B RID: 331
		private Size b = new Size(24, 24);

		// Token: 0x0400014C RID: 332
		private static readonly object o = new object();

		// Token: 0x0400014D RID: 333
		private static readonly object p = new object();

		// Token: 0x0400014E RID: 334
		private static readonly object q = new object();

		// Token: 0x0400014F RID: 335
		private static readonly object r = new object();

		// Token: 0x04000150 RID: 336
		private static readonly object s = new object();

		// Token: 0x04000151 RID: 337
		private static readonly object t = new object();

		// Token: 0x04000152 RID: 338
		private static readonly object u = new object();

		// Token: 0x04000153 RID: 339
		private static readonly object v = new object();

		// Token: 0x04000154 RID: 340
		private static readonly object w = new object();

		// Token: 0x04000155 RID: 341
		private static readonly object x = new object();

		// Token: 0x04000156 RID: 342
		private static readonly object y = new object();

		// Token: 0x04000157 RID: 343
		private static readonly object z = new object();

		// Token: 0x04000158 RID: 344
		private static readonly object A = new object();

		// Token: 0x04000159 RID: 345
		private static readonly object B = new object();
	}
}
