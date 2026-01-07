using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200000A RID: 10
	[Designer(typeof(JNSDJ))]
	[LicenseProvider(typeof(RibbonLicenseProvider))]
	[ProvideProperty("ContextMenu", typeof(Component))]
	public class RibbonContextMenu : Component, JNSQ, JNSAG, IExtenderProvider, IMessageFilter
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x0000EFE3 File Offset: 0x0000D1E3
		public RibbonContextMenu()
		{
			this.b();
			this.j();
			this.e();
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000EFFD File Offset: 0x0000D1FD
		public RibbonContextMenu(IContainer container)
		{
			this.b();
			container.Add(this);
			this.j();
			this.e();
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000F01E File Offset: 0x0000D21E
		public RibbonContextMenu(string key)
		{
			this.j();
			this.e();
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000F032 File Offset: 0x0000D232
		void JNSQ.InsertCommand(int index, CommandBase command)
		{
			this.Commands.Insert(index, command);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000F041 File Offset: 0x0000D241
		void JNSQ.RemoveCore(CommandBase command)
		{
			this.Commands.b(command);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000F04F File Offset: 0x0000D24F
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
			this.f();
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000F08C File Offset: 0x0000D28C
		void JNSQ.CommandRemoved(CommandBase command)
		{
			if (base.Container != null && command.Container != null)
			{
				command.Container.Remove(command);
			}
			this.f();
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000F0B0 File Offset: 0x0000D2B0
		void JNSQ.CommandClicked(CommandEventArgs e)
		{
			if (this.c() != null)
			{
				this.c().b(CommandCloseReason.CommandClicked);
			}
			this.OnCommandClick(e);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000F0CE File Offset: 0x0000D2CE
		bool JNSQ.CommandDropDownClosing(DropDownClosingEventArgs e)
		{
			this.OnCommandDropDownClosing(e);
			return e.Cancel;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000F0DD File Offset: 0x0000D2DD
		void JNSQ.CommandDropDownClosed(CommandEventArgs e)
		{
			this.OnCommandDropDownClosed(e);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000F0E6 File Offset: 0x0000D2E6
		void JNSQ.CommandDropDownOpened(CommandEventArgs e)
		{
			this.OnCommandDropDownOpened(e);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000F0EF File Offset: 0x0000D2EF
		bool JNSQ.CommandDropDownOpening(CommandCancelEventArgs e)
		{
			this.OnCommandDropDownOpening(e);
			return e.Cancel;
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000F0FE File Offset: 0x0000D2FE
		Ribbon JNSQ.Ribbon
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000F101 File Offset: 0x0000D301
		CommandType JNSQ.CommandType
		{
			get
			{
				return CommandType.ContextMenu;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000F105 File Offset: 0x0000D305
		CommandSizeStyle JNSQ.DefaultSizeStyle
		{
			get
			{
				return CommandSizeStyle.Small;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000F108 File Offset: 0x0000D308
		bool JNSQ.IsEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000F10B File Offset: 0x0000D30B
		BoxStyle JNSQ.LayoutDirection
		{
			get
			{
				return BoxStyle.Vertical;
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000F10E File Offset: 0x0000D30E
		void JNSQ.CommandDisposed(CommandEventArgs e)
		{
			if (this.Commands.Contains(e.Command))
			{
				this.Commands.Remove(e.Command);
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000F134 File Offset: 0x0000D334
		bool JNSQ.CanBeParentTo(CommandType commandType)
		{
			switch (commandType)
			{
			case CommandType.RibbonGroup:
			case CommandType.GalleryItem:
				break;
			default:
				if (commandType != CommandType.StatusBarPanel)
				{
					return true;
				}
				break;
			}
			return false;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000F15C File Offset: 0x0000D35C
		CommandCollection JNSQ.Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000F164 File Offset: 0x0000D364
		void JNSQ.CommandCheckedChanged(CommandEventArgs e)
		{
			ButtonCommand buttonCommand = e.Command as ButtonCommand;
			if (buttonCommand != null && buttonCommand.Checked && buttonCommand.ActAsOptionButton)
			{
				foreach (object obj in this.Commands)
				{
					CommandBase commandBase = (CommandBase)obj;
					if (commandBase is ButtonCommand && commandBase != e.Command && ((ButtonCommand)commandBase).ActAsOptionButton)
					{
						((ButtonCommand)commandBase).Checked = false;
					}
				}
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000F200 File Offset: 0x0000D400
		internal RibbonLicenseProvider.b a()
		{
			return this.a.a();
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000F210 File Offset: 0x0000D410
		public static string GetRibbonVersionString()
		{
			string localPath = new Uri(typeof(Ribbon).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000F24C File Offset: 0x0000D44C
		private void b()
		{
			if (RibbonContextMenu.d)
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
						LicenseManager.LockContext(RibbonContextMenu.a);
						this.a = (RibbonLicenseProvider.a)LicenseManager.Validate(typeof(Ribbon), this);
						if (this.a != null)
						{
							RibbonContextMenu.d = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(RibbonContextMenu.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (RibbonLicenseProvider.a)LicenseManager.Validate(typeof(Ribbon), this);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000F314 File Offset: 0x0000D514
		bool IExtenderProvider.CanExtend(object target)
		{
			return target is Control || target is NotifyIcon;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000F32B File Offset: 0x0000D52B
		[DefaultValue(false)]
		public bool GetContextMenu(Component component)
		{
			return this.a != null && this.a.Contains(component);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000F346 File Offset: 0x0000D546
		internal JNSAM c()
		{
			return this.a;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000F34E File Offset: 0x0000D54E
		internal void a(JNSAM A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Dispose();
					this.OnClosed(EventArgs.Empty);
				}
				this.a = A_1;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000F37E File Offset: 0x0000D57E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CommandCollection Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000F386 File Offset: 0x0000D586
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000F38E File Offset: 0x0000D58E
		[Description("Represents the key used to identify the ContextMenu in a collection")]
		[DefaultValue("")]
		public string Key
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

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000F3A5 File Offset: 0x0000D5A5
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000F3AD File Offset: 0x0000D5AD
		[Browsable(false)]
		[DefaultValue("")]
		public string Name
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

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000F3C4 File Offset: 0x0000D5C4
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000F3CC File Offset: 0x0000D5CC
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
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
					if (this.a == null)
					{
						this.a = this.Site.Name;
					}
					if (base.Site.Name != null)
					{
						this.b = base.Site.Name;
					}
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000F47D File Offset: 0x0000D67D
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000F485 File Offset: 0x0000D685
		[Localizable(true)]
		[Description("Represents the ImageList to use when displaying commands as small icons in the control.")]
		[DefaultValue(null)]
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
					this.f();
				}
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000F49D File Offset: 0x0000D69D
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000F4A5 File Offset: 0x0000D6A5
		[DefaultValue(null)]
		[Localizable(true)]
		[Description("Represents the ImageList to use when displaying items as large icons in the control.")]
		public ImageList LargeImageList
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
					this.f();
				}
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000F4BD File Offset: 0x0000D6BD
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000F4C5 File Offset: 0x0000D6C5
		[Localizable(true)]
		[Description("Determines the size that images will have when drawing a command in small icons view.")]
		public Size SmallImageSize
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
					this.f();
				}
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000F4E2 File Offset: 0x0000D6E2
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0000F4EA File Offset: 0x0000D6EA
		[Localizable(true)]
		[Description("Determines the size that images will have when drawing a command in large icons view.")]
		public Size LargeImageSize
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
					this.f();
				}
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000F507 File Offset: 0x0000D707
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000F50F File Offset: 0x0000D70F
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a command.")]
		[DefaultValue(true)]
		public bool ShowToolTips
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

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000F518 File Offset: 0x0000D718
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x0000F520 File Offset: 0x0000D720
		[DefaultValue(false)]
		[Localizable(true)]
		[Description("Indicates whether the shortcut of the command is displayed on its tooltip")]
		public bool ShowShortcutInToolTips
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

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000F529 File Offset: 0x0000D729
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000F531 File Offset: 0x0000D731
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

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000F54E File Offset: 0x0000D74E
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000F556 File Offset: 0x0000D756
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

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000F56E File Offset: 0x0000D76E
		[Browsable(false)]
		[DefaultValue(null)]
		public Control SourceControl
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000F576 File Offset: 0x0000D776
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x0000F598 File Offset: 0x0000D798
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
					this.f();
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000F5D9 File Offset: 0x0000D7D9
		[Browsable(false)]
		public bool IsVisible
		{
			get
			{
				return this.a != null;
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000F5E7 File Offset: 0x0000D7E7
		internal ContextMenu d()
		{
			if (this.a == null)
			{
				this.a = new ContextMenu();
			}
			return this.a;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000F604 File Offset: 0x0000D804
		private void e()
		{
			this.a = new CommandCollection(this, false);
			this.b = Size.Empty;
			this.a = Size.Empty;
			this.a = true;
			this.a = Office2007ColorScheme.Default;
			this.a = Color.Empty;
			this.i();
			this.a = global::a.a("");
			this.a = 0;
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000F67B File Offset: 0x0000D87B
		internal void f()
		{
			if (this.c() != null)
			{
				this.a.a(null, true);
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000F694 File Offset: 0x0000D894
		private void g()
		{
			if (!this.b)
			{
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
				this.b = true;
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000F6DC File Offset: 0x0000D8DC
		private void h()
		{
			if (this.b)
			{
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
				this.b = false;
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000F734 File Offset: 0x0000D934
		public void SetContextMenu(Component component, bool value)
		{
			if (component != null)
			{
				if (this.a == null)
				{
					this.a = new ArrayList();
				}
				if (this.a.Contains(component) && !value)
				{
					if (component is Control && ((Control)component).ContextMenu == this.d())
					{
						((Control)component).ContextMenu = null;
					}
					this.a.Remove(component);
					if (component is Control)
					{
						((Control)component).MouseUp -= this.a;
						((Control)component).KeyUp -= this.a;
						return;
					}
					if (component is NotifyIcon)
					{
						((NotifyIcon)component).MouseUp -= this.a;
						return;
					}
				}
				else
				{
					try
					{
						if (value && !this.a.Contains(component))
						{
							this.a.Add(component);
							this.g();
							if (component is Control)
							{
								if (component is TextBox)
								{
									((Control)component).ContextMenu = this.d();
								}
								((Control)component).MouseUp += this.a;
								((Control)component).KeyUp += this.a;
							}
							else if (component is NotifyIcon)
							{
								((NotifyIcon)component).MouseUp += this.a;
							}
						}
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000F8B0 File Offset: 0x0000DAB0
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (A_1 is Control)
			{
				if (A_2.Button != MouseButtons.Right)
				{
					return;
				}
				try
				{
					Control control = A_1 as Control;
					ContextMenu contextMenu = null;
					if (control != null)
					{
						contextMenu = control.ContextMenu;
						control.ContextMenu = null;
					}
					this.Show(A_1 as Control);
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
				this.Show();
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000F928 File Offset: 0x0000DB28
		private void a(object A_1, KeyEventArgs A_2)
		{
			if (A_2.KeyData == Keys.Apps)
			{
				Point empty = Point.Empty;
				if (A_1 is TextBoxBase)
				{
					JNSAU.j j = default(JNSAU.j);
					if (JNSAU.a(ref j))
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
				this.Show(control, empty);
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000F9B0 File Offset: 0x0000DBB0
		private bool a(Shortcut A_1)
		{
			foreach (object obj in this.Commands)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.SearchShortcut(A_1))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000FA14 File Offset: 0x0000DC14
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000FA21 File Offset: 0x0000DC21
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.f();
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000FA42 File Offset: 0x0000DC42
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000FA52 File Offset: 0x0000DC52
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0000FA5F File Offset: 0x0000DC5F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSmallImageSize()
		{
			return !this.b.Equals(Size.Empty);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0000FA7F File Offset: 0x0000DC7F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSmallImageSize()
		{
			this.SmallImageSize = Size.Empty;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000FA8C File Offset: 0x0000DC8C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeImageSize()
		{
			return !this.a.Equals(Size.Empty);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000FAAC File Offset: 0x0000DCAC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeImageSize()
		{
			this.LargeImageSize = Size.Empty;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000FABC File Offset: 0x0000DCBC
		private void a(object A_1, ComponentRenameEventArgs A_2)
		{
			if (this.Site != null && this.Site.Name != null)
			{
				this.b = this.Site.Name;
			}
			if (A_2.Component is CommandBase)
			{
				CommandBase commandBase = (CommandBase)A_2.Component;
				commandBase.f();
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000FB10 File Offset: 0x0000DD10
		internal bool a(CommandCloseReason A_1)
		{
			if (this.c() == null)
			{
				return true;
			}
			if (this.c().d() == null || !(this.c().d() is DropDownCommand))
			{
				DropDownClosingEventArgs dropDownClosingEventArgs = new DropDownClosingEventArgs(null, A_1);
				this.OnClosing(dropDownClosingEventArgs);
				if (!dropDownClosingEventArgs.Cancel)
				{
					this.a(null);
				}
				return !dropDownClosingEventArgs.Cancel;
			}
			DropDownCommand dropDownCommand = this.c().d() as DropDownCommand;
			if (dropDownCommand.a(A_1))
			{
				this.a(null);
				return true;
			}
			return false;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000FB92 File Offset: 0x0000DD92
		public void Show()
		{
			this.a(null, Cursor.Position);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000FBA0 File Offset: 0x0000DDA0
		public void Show(Control control)
		{
			this.a(control, Cursor.Position);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000FBB0 File Offset: 0x0000DDB0
		public void Show(Control control, int x, int y)
		{
			Point point = new Point(x, y);
			point = control.PointToScreen(point);
			this.a(control, point);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000FBD6 File Offset: 0x0000DDD6
		public void Show(Control control, Point pos)
		{
			pos = control.PointToScreen(pos);
			this.a(control, pos);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000FBE9 File Offset: 0x0000DDE9
		public void Show(Point pos)
		{
			this.a(null, pos);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000FBF4 File Offset: 0x0000DDF4
		internal void a(Control A_1, Point A_2)
		{
			this.a = A_1;
			CancelEventArgs cancelEventArgs = new CancelEventArgs();
			this.OnOpening(cancelEventArgs);
			if (cancelEventArgs.Cancel)
			{
				return;
			}
			if (this.a.Count == 0 && !base.DesignMode)
			{
				return;
			}
			JNSAM jnsam = null;
			if (jnsam == null)
			{
				jnsam = new JNSAM(this, this.a, null, null);
			}
			jnsam.d = this.c;
			jnsam.h = this.a;
			this.a(jnsam);
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (Form.ActiveForm == null)
				{
					this.c().o = true;
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			this.OnOpened(EventArgs.Empty);
			jnsam.a(A_2);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000FCB4 File Offset: 0x0000DEB4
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

		// Token: 0x06000305 RID: 773 RVA: 0x0000FD0F File Offset: 0x0000DF0F
		private bool a(Control A_1)
		{
			while (A_1 != null)
			{
				if (this.a.Contains(A_1) && A_1.Enabled)
				{
					return true;
				}
				A_1 = A_1.Parent;
			}
			return false;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000FD37 File Offset: 0x0000DF37
		private void i()
		{
			this.a = new JNSDG(Office2007SchemeInformation.GetSchemeColors(JNSDL.a(this.a), this.a));
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000FD5A File Offset: 0x0000DF5A
		private void a(object A_1, EventArgs A_2)
		{
			this.i();
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000FD62 File Offset: 0x0000DF62
		internal void a(Component A_1, string A_2)
		{
			if (this.a != null)
			{
				this.a.a(A_1, A_2);
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000309 RID: 777 RVA: 0x0000FD79 File Offset: 0x0000DF79
		// (remove) Token: 0x0600030A RID: 778 RVA: 0x0000FD8C File Offset: 0x0000DF8C
		[Description("Occurs when the drop-down window of one of the commands is about to be closed.")]
		public event DropDownClosingEventHandler CommandDropDownClosing
		{
			add
			{
				base.Events.AddHandler(RibbonContextMenu.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonContextMenu.b, value);
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000FDA0 File Offset: 0x0000DFA0
		protected virtual void OnCommandDropDownClosing(DropDownClosingEventArgs e)
		{
			DropDownClosingEventHandler dropDownClosingEventHandler = base.Events[RibbonContextMenu.b] as DropDownClosingEventHandler;
			if (dropDownClosingEventHandler != null)
			{
				dropDownClosingEventHandler(this, e);
			}
		}

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x0600030C RID: 780 RVA: 0x0000FDCE File Offset: 0x0000DFCE
		// (remove) Token: 0x0600030D RID: 781 RVA: 0x0000FDE1 File Offset: 0x0000DFE1
		[Description("Occurs when the drop-down window of one of the commands is closed.")]
		public event CommandEventHandler CommandDropDownClosed
		{
			add
			{
				base.Events.AddHandler(RibbonContextMenu.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonContextMenu.c, value);
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000FDF4 File Offset: 0x0000DFF4
		protected virtual void OnCommandDropDownClosed(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[RibbonContextMenu.c] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x0600030F RID: 783 RVA: 0x0000FE22 File Offset: 0x0000E022
		// (remove) Token: 0x06000310 RID: 784 RVA: 0x0000FE35 File Offset: 0x0000E035
		[Description("Occurs when the drop-down window of one of the commands is opening.")]
		public event CommandCancelEventHandler CommandDropDownOpening
		{
			add
			{
				base.Events.AddHandler(RibbonContextMenu.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonContextMenu.d, value);
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000FE48 File Offset: 0x0000E048
		protected virtual void OnCommandDropDownOpening(CommandCancelEventArgs e)
		{
			CommandCancelEventHandler commandCancelEventHandler = base.Events[RibbonContextMenu.d] as CommandCancelEventHandler;
			if (commandCancelEventHandler != null)
			{
				commandCancelEventHandler(this, e);
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000312 RID: 786 RVA: 0x0000FE76 File Offset: 0x0000E076
		// (remove) Token: 0x06000313 RID: 787 RVA: 0x0000FE89 File Offset: 0x0000E089
		[Description("Occurs when the drop-down window of one of the commands is opened.")]
		public event CommandEventHandler CommandDropDownOpened
		{
			add
			{
				base.Events.AddHandler(RibbonContextMenu.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonContextMenu.e, value);
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000FE9C File Offset: 0x0000E09C
		protected virtual void OnCommandDropDownOpened(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[RibbonContextMenu.e] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000315 RID: 789 RVA: 0x0000FECA File Offset: 0x0000E0CA
		// (remove) Token: 0x06000316 RID: 790 RVA: 0x0000FEDD File Offset: 0x0000E0DD
		[Description("Occurs when the user clicks on a Command.")]
		public event CommandEventHandler CommandClick
		{
			add
			{
				base.Events.AddHandler(RibbonContextMenu.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonContextMenu.f, value);
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000FEF0 File Offset: 0x0000E0F0
		protected virtual void OnCommandClick(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[RibbonContextMenu.f] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000318 RID: 792 RVA: 0x0000FF1E File Offset: 0x0000E11E
		// (remove) Token: 0x06000319 RID: 793 RVA: 0x0000FF31 File Offset: 0x0000E131
		[Description("Occurs before the context menu is closed.")]
		public event EventHandler Closed
		{
			add
			{
				base.Events.AddHandler(RibbonContextMenu.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonContextMenu.g, value);
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000FF44 File Offset: 0x0000E144
		protected virtual void OnClosed(EventArgs e)
		{
			EventHandler eventHandler = base.Events[RibbonContextMenu.g] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x0600031B RID: 795 RVA: 0x0000FF72 File Offset: 0x0000E172
		// (remove) Token: 0x0600031C RID: 796 RVA: 0x0000FF85 File Offset: 0x0000E185
		[Description("Occurs when the context menu is about to be closed.")]
		public event DropDownClosingEventHandler Closing
		{
			add
			{
				base.Events.AddHandler(RibbonContextMenu.h, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonContextMenu.h, value);
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000FF98 File Offset: 0x0000E198
		protected virtual void OnClosing(DropDownClosingEventArgs e)
		{
			DropDownClosingEventHandler dropDownClosingEventHandler = base.Events[RibbonContextMenu.h] as DropDownClosingEventHandler;
			if (dropDownClosingEventHandler != null)
			{
				dropDownClosingEventHandler(this, e);
			}
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x0600031E RID: 798 RVA: 0x0000FFC6 File Offset: 0x0000E1C6
		// (remove) Token: 0x0600031F RID: 799 RVA: 0x0000FFD9 File Offset: 0x0000E1D9
		[Description("Occurs before the context menu is displayed.")]
		public event EventHandler Opened
		{
			add
			{
				base.Events.AddHandler(RibbonContextMenu.i, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonContextMenu.i, value);
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000FFEC File Offset: 0x0000E1EC
		protected virtual void OnOpened(EventArgs e)
		{
			EventHandler eventHandler = base.Events[RibbonContextMenu.i] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000321 RID: 801 RVA: 0x0001001A File Offset: 0x0000E21A
		// (remove) Token: 0x06000322 RID: 802 RVA: 0x0001002D File Offset: 0x0000E22D
		[Description("Occurs when the context menu is about to be displayed.")]
		public event CancelEventHandler Opening
		{
			add
			{
				base.Events.AddHandler(RibbonContextMenu.j, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonContextMenu.j, value);
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00010040 File Offset: 0x0000E240
		protected virtual void OnOpening(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[RibbonContextMenu.j] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00010070 File Offset: 0x0000E270
		Control JNSAG.ParentControl
		{
			get
			{
				JNSAM jnsam = this.a;
				if (jnsam != null)
				{
					while (jnsam.i() != null)
					{
						jnsam = jnsam.i();
					}
				}
				return jnsam;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00010099 File Offset: 0x0000E299
		int JNSAG.SmallItemHeight
		{
			get
			{
				return 25;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000326 RID: 806 RVA: 0x000100A0 File Offset: 0x0000E2A0
		Size JNSAG.SmallImageSize
		{
			get
			{
				if (!this.SmallImageSize.IsEmpty)
				{
					return this.SmallImageSize;
				}
				if (this.b != null)
				{
					return this.b.ImageSize;
				}
				return new Size(16, 16);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000327 RID: 807 RVA: 0x000100E4 File Offset: 0x0000E2E4
		Size JNSAG.LargeImageSize
		{
			get
			{
				if (!this.LargeImageSize.IsEmpty)
				{
					return this.LargeImageSize;
				}
				if (this.LargeImageList != null)
				{
					return this.LargeImageList.ImageSize;
				}
				return new Size(32, 32);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00010128 File Offset: 0x0000E328
		Font JNSAG.Font
		{
			get
			{
				if (this.a == null)
				{
					return Control.DefaultFont;
				}
				Form form = JNSDL.a(this.a);
				if (form != null)
				{
					return form.Font;
				}
				return this.a.Font;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000329 RID: 809 RVA: 0x00010164 File Offset: 0x0000E364
		JNSDG JNSAG.ColorScheme
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0001016C File Offset: 0x0000E36C
		// (set) Token: 0x0600032B RID: 811 RVA: 0x0001016F File Offset: 0x0000E36F
		JNSD JNSAG.FocusItem
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00010171 File Offset: 0x0000E371
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00010174 File Offset: 0x0000E374
		JNSD JNSAG.MouseDownItem
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00010176 File Offset: 0x0000E376
		ImageList JNSAG.GetImageList(CommandBase command)
		{
			return this.ImageList;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0001017E File Offset: 0x0000E37E
		ImageList JNSAG.GetLargeImageList(CommandBase commmand)
		{
			return this.LargeImageList;
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00010186 File Offset: 0x0000E386
		int JNSAG.MaxItemRows
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000331 RID: 817 RVA: 0x00010189 File Offset: 0x0000E389
		// (set) Token: 0x06000332 RID: 818 RVA: 0x0001018C File Offset: 0x0000E38C
		JNSD JNSAG.ActiveInputItem
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0001018E File Offset: 0x0000E38E
		ISite JNSAG.Site
		{
			get
			{
				return this.Site;
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00010198 File Offset: 0x0000E398
		Point JNSAG.PointToScreen(Point clientPoint)
		{
			JNSAM jnsam = this.a;
			if (jnsam != null)
			{
				while (jnsam.i() != null)
				{
					jnsam = jnsam.i();
				}
				return jnsam.PointToScreen(clientPoint);
			}
			return clientPoint;
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000335 RID: 821 RVA: 0x000101C9 File Offset: 0x0000E3C9
		bool JNSAG.UseCompatibleTextRendering
		{
			get
			{
				return this.UseCompatibleTextRendering;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000336 RID: 822 RVA: 0x000101D1 File Offset: 0x0000E3D1
		RightToLeft JNSAG.RightToLeft
		{
			get
			{
				return RightToLeft.No;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000337 RID: 823 RVA: 0x000101D4 File Offset: 0x0000E3D4
		bool JNSAG.IsInDesignMode
		{
			get
			{
				return base.DesignMode;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000338 RID: 824 RVA: 0x000101DC File Offset: 0x0000E3DC
		// (set) Token: 0x06000339 RID: 825 RVA: 0x000101E4 File Offset: 0x0000E3E4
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

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600033A RID: 826 RVA: 0x000101ED File Offset: 0x0000E3ED
		CommandCollection JNSAG.Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600033B RID: 827 RVA: 0x000101F5 File Offset: 0x0000E3F5
		Form JNSAG.ParentForm
		{
			get
			{
				if (this.a != null)
				{
					return JNSDL.a(this.a);
				}
				return null;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0001020C File Offset: 0x0000E40C
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0001020F File Offset: 0x0000E40F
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

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00010211 File Offset: 0x0000E411
		bool JNSAG.ShowToolTips
		{
			get
			{
				return this.ShowToolTips;
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00010219 File Offset: 0x0000E419
		void JNSAG.ShowQuickCustomizeMenu(CommandBase command)
		{
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0001021B File Offset: 0x0000E41B
		Ribbon JNSAG.Ribbon
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00010220 File Offset: 0x0000E420
		bool IMessageFilter.PreFilterMessage(ref Message msg)
		{
			if (msg.Msg == 256)
			{
				int num = this.a(msg.WParam);
				Shortcut shortcut = (Shortcut)num;
				if (Enum.IsDefined(typeof(Shortcut), shortcut))
				{
					SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
					securityPermission.Assert();
					Control control = null;
					try
					{
						control = Control.FromHandle(msg.HWnd);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					if (control != null && this.a(control) && this.a(shortcut))
					{
						return true;
					}
				}
			}
			else if (msg.Msg == 260)
			{
				Shortcut shortcut2;
				if ((int)msg.WParam == 121)
				{
					int num2 = this.a(msg.WParam);
					shortcut2 = (Shortcut)num2;
				}
				else
				{
					shortcut2 = (Shortcut)262144 + (int)msg.WParam;
				}
				if (Enum.IsDefined(typeof(Shortcut), shortcut2))
				{
					SecurityPermission securityPermission2 = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
					securityPermission2.Assert();
					Control control2 = null;
					try
					{
						control2 = Control.FromHandle(msg.HWnd);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					if (control2 != null && this.a(control2) && this.a(shortcut2))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00010364 File Offset: 0x0000E564
		protected override void Dispose(bool disposing)
		{
			this.h();
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			if (this.a != null)
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in this.a)
				{
					Component value = (Component)obj;
					arrayList.Add(value);
				}
				foreach (object obj2 in arrayList)
				{
					Component component = (Component)obj2;
					this.SetContextMenu(component, false);
				}
				this.a = null;
			}
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.Dispose();
				}
				for (int i = 0; i < this.Commands.Count; i++)
				{
					this.Commands[i].a(null);
					this.Commands[i].a = null;
					this.Commands[i].Dispose();
				}
			}
			base.Events.Dispose();
			base.Dispose(disposing);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x000104B4 File Offset: 0x0000E6B4
		private void j()
		{
			this.a = new Container();
		}

		// Token: 0x040000D2 RID: 210
		private CommandCollection a;

		// Token: 0x040000D3 RID: 211
		private JNSAM a;

		// Token: 0x040000D4 RID: 212
		private string a;

		// Token: 0x040000D5 RID: 213
		private ImageList a;

		// Token: 0x040000D6 RID: 214
		private ImageList b;

		// Token: 0x040000D7 RID: 215
		internal Control a;

		// Token: 0x040000D8 RID: 216
		private Size a;

		// Token: 0x040000D9 RID: 217
		private Size b;

		// Token: 0x040000DA RID: 218
		private bool a;

		// Token: 0x040000DB RID: 219
		internal JNSDG a;

		// Token: 0x040000DC RID: 220
		private bool? a;

		// Token: 0x040000DD RID: 221
		private ContextMenu a;

		// Token: 0x040000DE RID: 222
		private ArrayList a;

		// Token: 0x040000DF RID: 223
		private bool b;

		// Token: 0x040000E0 RID: 224
		internal Size c;

		// Token: 0x040000E1 RID: 225
		private Office2007ColorScheme a;

		// Token: 0x040000E2 RID: 226
		private Color a;

		// Token: 0x040000E3 RID: 227
		internal int a;

		// Token: 0x040000E4 RID: 228
		private RibbonLicenseProvider.a a;

		// Token: 0x040000E5 RID: 229
		private bool c;

		// Token: 0x040000E6 RID: 230
		private string b;

		// Token: 0x040000E7 RID: 231
		internal JNSDJ a;

		// Token: 0x040000E8 RID: 232
		private static readonly object a = new object();

		// Token: 0x040000E9 RID: 233
		private static bool d;

		// Token: 0x040000EA RID: 234
		private static readonly object b = new object();

		// Token: 0x040000EB RID: 235
		private static readonly object c = new object();

		// Token: 0x040000EC RID: 236
		private static readonly object d = new object();

		// Token: 0x040000ED RID: 237
		private static readonly object e = new object();

		// Token: 0x040000EE RID: 238
		private static readonly object f = new object();

		// Token: 0x040000EF RID: 239
		private static readonly object g = new object();

		// Token: 0x040000F0 RID: 240
		private static readonly object h = new object();

		// Token: 0x040000F1 RID: 241
		private static readonly object i = new object();

		// Token: 0x040000F2 RID: 242
		private static readonly object j = new object();

		// Token: 0x040000F3 RID: 243
		private IContainer a;
	}
}
