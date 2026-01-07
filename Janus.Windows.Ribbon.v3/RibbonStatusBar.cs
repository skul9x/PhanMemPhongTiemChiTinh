using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000009 RID: 9
	[Designer(typeof(StatusBarDesigner))]
	[ToolboxItem(true)]
	[DefaultEvent("CommandClick")]
	[LicenseProvider(typeof(RibbonLicenseProvider))]
	public class RibbonStatusBar : Control, JNSQ, JNSAG, JNSAE
	{
		// Token: 0x06000221 RID: 545 RVA: 0x0000D168 File Offset: 0x0000B368
		public RibbonStatusBar()
		{
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.Selectable, false);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			this.b();
			this.o();
			this.c();
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000D1C2 File Offset: 0x0000B3C2
		// (set) Token: 0x06000223 RID: 547 RVA: 0x0000D1CA File Offset: 0x0000B3CA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x06000224 RID: 548 RVA: 0x0000D1D3 File Offset: 0x0000B3D3
		void JNSQ.InsertCommand(int index, CommandBase command)
		{
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000D1D5 File Offset: 0x0000B3D5
		void JNSQ.RemoveCore(CommandBase command)
		{
			if (this.LeftPanelCommands.Contains(command))
			{
				this.LeftPanelCommands.b(command);
			}
			if (this.RightPanelCommands.Contains(command))
			{
				this.RightPanelCommands.b(command);
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000D20C File Offset: 0x0000B40C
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
			if (this.h() != null)
			{
				this.h().a(command, false);
			}
			this.e();
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000D26C File Offset: 0x0000B46C
		void JNSQ.CommandRemoved(CommandBase command)
		{
			if (base.Container != null && command.Container != null)
			{
				command.Container.Remove(command);
			}
			if (command is ContainerControlCommand)
			{
				Control control = ((ContainerControlCommand)command).Control;
				if (control != null && base.Controls.Contains(control))
				{
					base.Controls.Remove(control);
				}
			}
			if (this.h() != null)
			{
				this.h().a(command, true);
			}
			this.e();
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000D2E1 File Offset: 0x0000B4E1
		void JNSQ.CommandClicked(CommandEventArgs e)
		{
			if (this.h() != null)
			{
				this.h().b(CommandCloseReason.CommandClicked);
			}
			this.OnCommandClick(e);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000D2FF File Offset: 0x0000B4FF
		bool JNSQ.CommandDropDownClosing(DropDownClosingEventArgs e)
		{
			this.OnCommandDropDownClosing(e);
			return e.Cancel;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000D30E File Offset: 0x0000B50E
		void JNSQ.CommandDropDownClosed(CommandEventArgs e)
		{
			this.OnCommandDropDownClosed(e);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000D317 File Offset: 0x0000B517
		void JNSQ.CommandDropDownOpened(CommandEventArgs e)
		{
			this.OnCommandDropDownOpened(e);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000D320 File Offset: 0x0000B520
		bool JNSQ.CommandDropDownOpening(CommandCancelEventArgs e)
		{
			this.OnCommandDropDownOpening(e);
			return e.Cancel;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600022D RID: 557 RVA: 0x0000D32F File Offset: 0x0000B52F
		Ribbon JNSQ.Ribbon
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000D332 File Offset: 0x0000B532
		CommandType JNSQ.CommandType
		{
			get
			{
				return CommandType.StatusBar;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600022F RID: 559 RVA: 0x0000D336 File Offset: 0x0000B536
		CommandSizeStyle JNSQ.DefaultSizeStyle
		{
			get
			{
				return CommandSizeStyle.Default;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000D339 File Offset: 0x0000B539
		bool JNSQ.IsEnabled
		{
			get
			{
				return base.Enabled;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000231 RID: 561 RVA: 0x0000D341 File Offset: 0x0000B541
		BoxStyle JNSQ.LayoutDirection
		{
			get
			{
				return BoxStyle.Horizontal;
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000D344 File Offset: 0x0000B544
		void JNSQ.CommandDisposed(CommandEventArgs e)
		{
			if (this.LeftPanelCommands.Contains(e.Command))
			{
				this.LeftPanelCommands.Remove(e.Command);
			}
			if (this.RightPanelCommands.Contains(e.Command))
			{
				this.RightPanelCommands.Remove(e.Command);
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000D39C File Offset: 0x0000B59C
		bool JNSQ.CanBeParentTo(CommandType commandType)
		{
			switch (commandType)
			{
			case CommandType.Box:
			case CommandType.RibbonGroup:
			case CommandType.GalleryItem:
			case CommandType.Gallery:
				return false;
			}
			return true;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000D3D0 File Offset: 0x0000B5D0
		CommandCollection JNSQ.Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000D3D8 File Offset: 0x0000B5D8
		void JNSQ.CommandCheckedChanged(CommandEventArgs e)
		{
			if (this.a.Contains(e.Command))
			{
				ButtonCommand buttonCommand = e.Command as ButtonCommand;
				if (buttonCommand != null && buttonCommand.Checked && buttonCommand.ActAsOptionButton)
				{
					foreach (object obj in this.a)
					{
						CommandBase commandBase = (CommandBase)obj;
						if (commandBase is ButtonCommand && commandBase != e.Command && ((ButtonCommand)commandBase).ActAsOptionButton)
						{
							((ButtonCommand)commandBase).Checked = false;
						}
					}
				}
			}
			if (this.b.Contains(e.Command))
			{
				ButtonCommand buttonCommand2 = e.Command as ButtonCommand;
				if (buttonCommand2 != null && buttonCommand2.Checked && buttonCommand2.ActAsOptionButton)
				{
					foreach (object obj2 in this.b)
					{
						CommandBase commandBase2 = (CommandBase)obj2;
						if (commandBase2 is ButtonCommand && commandBase2 != e.Command && ((ButtonCommand)commandBase2).ActAsOptionButton)
						{
							((ButtonCommand)commandBase2).Checked = false;
						}
					}
				}
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000D538 File Offset: 0x0000B738
		int JNSAG.SmallItemHeight
		{
			get
			{
				int num = this.a.Height;
				if (this.Font.Height + 1 > num)
				{
					num = this.Font.Height + 1;
				}
				return num + 6;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000D572 File Offset: 0x0000B772
		Size JNSAG.SmallImageSize
		{
			get
			{
				return this.ImageSize;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000D57A File Offset: 0x0000B77A
		Size JNSAG.LargeImageSize
		{
			get
			{
				return this.ImageSize;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0000D582 File Offset: 0x0000B782
		Font JNSAG.Font
		{
			get
			{
				return this.Font;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000D58A File Offset: 0x0000B78A
		JNSDG JNSAG.ColorScheme
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000D592 File Offset: 0x0000B792
		// (set) Token: 0x0600023C RID: 572 RVA: 0x0000D59A File Offset: 0x0000B79A
		JNSD JNSAG.FocusItem
		{
			get
			{
				return this.j();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000D5A3 File Offset: 0x0000B7A3
		// (set) Token: 0x0600023E RID: 574 RVA: 0x0000D5AB File Offset: 0x0000B7AB
		JNSD JNSAG.MouseDownItem
		{
			get
			{
				return this.k();
			}
			set
			{
				this.b(value);
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000D5B4 File Offset: 0x0000B7B4
		ImageList JNSAG.GetImageList(CommandBase command)
		{
			return this.ImageList;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		ImageList JNSAG.GetLargeImageList(CommandBase command)
		{
			return null;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000D5BF File Offset: 0x0000B7BF
		int JNSAG.MaxItemRows
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000D5C2 File Offset: 0x0000B7C2
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000D5C5 File Offset: 0x0000B7C5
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000D5C7 File Offset: 0x0000B7C7
		ISite JNSAG.Site
		{
			get
			{
				return this.Site;
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000D5CF File Offset: 0x0000B7CF
		Point JNSAG.PointToScreen(Point clientPoint)
		{
			return base.PointToScreen(clientPoint);
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000D5D8 File Offset: 0x0000B7D8
		bool JNSAG.UseCompatibleTextRendering
		{
			get
			{
				return this.UseCompatibleTextRendering;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000D5E0 File Offset: 0x0000B7E0
		bool JNSAG.IsInDesignMode
		{
			get
			{
				return base.DesignMode;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000D5E8 File Offset: 0x0000B7E8
		Control JNSAG.ParentControl
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000D5EB File Offset: 0x0000B7EB
		// (set) Token: 0x0600024A RID: 586 RVA: 0x0000D5F3 File Offset: 0x0000B7F3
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

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000D5FC File Offset: 0x0000B7FC
		CommandCollection JNSAG.Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000D604 File Offset: 0x0000B804
		Form JNSAG.ParentForm
		{
			get
			{
				return JNSDL.a(this);
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000D60C File Offset: 0x0000B80C
		// (set) Token: 0x0600024E RID: 590 RVA: 0x0000D60F File Offset: 0x0000B80F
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

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0000D611 File Offset: 0x0000B811
		bool JNSAG.ShowToolTips
		{
			get
			{
				return this.ShowToolTips;
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000D619 File Offset: 0x0000B819
		void JNSAG.ShowQuickCustomizeMenu(CommandBase command)
		{
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000D61B File Offset: 0x0000B81B
		Ribbon JNSAG.Ribbon
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000D61E File Offset: 0x0000B81E
		internal RibbonLicenseProvider.b a()
		{
			return this.a.a();
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000D62C File Offset: 0x0000B82C
		public static string GetRibbonVersionString()
		{
			string localPath = new Uri(typeof(Ribbon).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000D668 File Offset: 0x0000B868
		private void b()
		{
			if (RibbonStatusBar.f)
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
						LicenseManager.LockContext(RibbonStatusBar.a);
						this.a = (RibbonLicenseProvider.a)LicenseManager.Validate(typeof(Ribbon), this);
						if (this.a != null)
						{
							RibbonStatusBar.f = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(RibbonStatusBar.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (RibbonLicenseProvider.a)LicenseManager.Validate(typeof(Ribbon), this);
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000D730 File Offset: 0x0000B930
		Control JNSAE.Control
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000D733 File Offset: 0x0000B933
		Point JNSAE.PointToClient(Point screenPoint)
		{
			return base.PointToClient(screenPoint);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000D73C File Offset: 0x0000B93C
		Rectangle JNSAE.GetCommandBounds(CommandBase command)
		{
			JNSD jnsd = this.b(command);
			if (jnsd != null)
			{
				return jnsd.a;
			}
			return Rectangle.Empty;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000D760 File Offset: 0x0000B960
		CommandBase JNSAE.GetCommandAt(Point pt)
		{
			return this.a(pt);
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000D769 File Offset: 0x0000B969
		JNSDG JNSAE.ColorScheme
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000D774 File Offset: 0x0000B974
		internal void c()
		{
			this.Dock = DockStyle.Bottom;
			this.a = new CommandCollection(this, false);
			this.b = new CommandCollection(this, false);
			this.a = new JanusSuperTip();
			this.a = new JNSDE(this.a, this, StatusBarPanelType.LeftPanel);
			this.b = new JNSDE(this.b, this, StatusBarPanelType.RightPanel);
			this.a = new Size(16, 16);
			this.d();
			VisualStyleManager.Office2007DefaultChanged += this.a;
			this.b = 210;
			this.a = 9000;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000D80F File Offset: 0x0000BA0F
		private void a(object A_1, EventArgs A_2)
		{
			this.d();
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000D817 File Offset: 0x0000BA17
		private void d()
		{
			this.a = new JNSDG(Office2007SchemeInformation.GetSchemeColors(JNSDL.a(this.a), this.a));
			this.ForeColor = this.a.dm;
			base.Invalidate();
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000D851 File Offset: 0x0000BA51
		internal void e()
		{
			if (this.a != null)
			{
				this.a.a();
			}
			if (this.b != null)
			{
				this.b.a();
			}
			this.f();
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000D87F File Offset: 0x0000BA7F
		internal void f()
		{
			this.a = true;
			if (this.a != null)
			{
				this.a.a();
			}
			if (this.b != null)
			{
				this.b.a();
			}
			base.Invalidate(true);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000D8B8 File Offset: 0x0000BAB8
		internal CommandBase a(Point A_1)
		{
			if (this.a != null)
			{
				CommandBase commandBase = this.a.a(A_1.X, A_1.Y);
				if (commandBase != null)
				{
					return commandBase;
				}
			}
			if (this.b != null)
			{
				return this.b.a(A_1.X, A_1.Y);
			}
			return null;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000D911 File Offset: 0x0000BB11
		internal CommandBase g()
		{
			return this.a(base.PointToClient(Cursor.Position));
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000D924 File Offset: 0x0000BB24
		internal HitTest a(int A_1, int A_2)
		{
			if (!this.a.IsEmpty && this.a.Contains(A_1, A_2))
			{
				return HitTest.StatusBarResizePanel;
			}
			if (this.a != null)
			{
				JNSD jnsd = this.a.a(A_1, A_2);
				if (jnsd != null)
				{
					return HitTest.Command;
				}
			}
			if (this.b != null)
			{
				JNSD jnsd2 = this.b.a(A_1, A_2);
				if (jnsd2 != null)
				{
					return HitTest.Command;
				}
			}
			return HitTest.None;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000D988 File Offset: 0x0000BB88
		public CommandCollection GetAllCommands()
		{
			Hashtable hashtable = new Hashtable();
			this.a(this.LeftPanelCommands, hashtable);
			this.a(this.RightPanelCommands, hashtable);
			CommandCollection commandCollection = new CommandCollection(null, false);
			foreach (object obj in hashtable.Values)
			{
				CommandBase command = (CommandBase)obj;
				commandCollection.Add(command);
			}
			return commandCollection;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000DA10 File Offset: 0x0000BC10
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
				}
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000DA88 File Offset: 0x0000BC88
		internal JNSDE b(int A_1, int A_2)
		{
			if (this.a != null && this.a.a.Contains(A_1, A_2))
			{
				return this.a;
			}
			if (this.b != null && this.b.a.Contains(A_1, A_2))
			{
				return this.b;
			}
			return null;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000DADC File Offset: 0x0000BCDC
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

		// Token: 0x06000266 RID: 614 RVA: 0x0000DB14 File Offset: 0x0000BD14
		internal JNSD b(CommandBase A_1)
		{
			if (!base.IsHandleCreated)
			{
				return null;
			}
			if (this.a)
			{
				Graphics graphics = base.CreateGraphics();
				JNSF jnsf = new JNSF(!this.UseCompatibleTextRendering);
				this.a(graphics, jnsf, false);
				jnsf.c();
				graphics.Dispose();
			}
			JNSD jnsd = this.a.b(A_1);
			if (jnsd != null)
			{
				return jnsd;
			}
			jnsd = this.b.b(A_1);
			if (jnsd != null)
			{
				return jnsd;
			}
			if (this.h() != null)
			{
				jnsd = this.h().b(A_1);
			}
			return jnsd;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000DB9C File Offset: 0x0000BD9C
		internal void a(Component A_1, string A_2)
		{
			if (this.a != null)
			{
				this.a.a(A_1, A_2);
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000DBB4 File Offset: 0x0000BDB4
		private void a(object A_1, ComponentRenameEventArgs A_2)
		{
			if (A_2.Component is CommandBase)
			{
				CommandBase commandBase = (CommandBase)A_2.Component;
				commandBase.f();
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000DBE0 File Offset: 0x0000BDE0
		internal void c(CommandBase A_1)
		{
			if (this.a != null)
			{
				this.a.a(A_1);
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000DBF8 File Offset: 0x0000BDF8
		private void a(int A_1)
		{
			bool flag = false;
			foreach (JNSD jnsd in this.a.a)
			{
				if (jnsd is JNSCW && ((StatusBarPanel)jnsd.a()).AutoSize == StatusBarPanelAutoSize.Spring)
				{
					flag = true;
				}
			}
			foreach (JNSD jnsd2 in this.b.a)
			{
				if (jnsd2 is JNSCW && ((StatusBarPanel)jnsd2.a()).AutoSize == StatusBarPanelAutoSize.Spring)
				{
					flag = true;
				}
			}
			if (flag)
			{
				while (A_1 > 0)
				{
					foreach (JNSD jnsd3 in this.a.a)
					{
						if (jnsd3 is JNSCW && ((StatusBarPanel)jnsd3.a()).AutoSize == StatusBarPanelAutoSize.Spring)
						{
							jnsd3.a++;
							A_1--;
							if (A_1 == 0)
							{
								break;
							}
						}
					}
					foreach (JNSD jnsd4 in this.b.a)
					{
						if (jnsd4 is JNSCW && ((StatusBarPanel)jnsd4.a()).AutoSize == StatusBarPanelAutoSize.Spring)
						{
							jnsd4.a++;
							A_1--;
							if (A_1 == 0)
							{
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000DDBC File Offset: 0x0000BFBC
		internal void a(Graphics A_1, JNSF A_2, bool A_3)
		{
			this.a = false;
			int num = this.a.a(A_1, A_2, this.Font);
			int num2 = this.b.a(A_1, A_2, this.Font);
			if (num + num2 < base.Width)
			{
				this.a(base.Width - (num + num2));
			}
			num2 = this.b.a();
			int num3 = base.Width - num2;
			Rectangle a_ = new Rectangle(0, 1, num3, base.Height - 1);
			Rectangle a_2 = new Rectangle(num3, 1, base.Width - num3, base.Height - 1);
			this.a.a(A_1, A_2, a_);
			this.b.a(A_1, A_2, a_2);
			if (A_3 && this.a != null)
			{
				this.a(this, EventArgs.Empty);
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000DE8C File Offset: 0x0000C08C
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0000DE94 File Offset: 0x0000C094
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

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000DE9D File Offset: 0x0000C09D
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000DEA5 File Offset: 0x0000C0A5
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

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
		public override Cursor Cursor
		{
			get
			{
				if (this.l() && this.b != null)
				{
					Point pt = base.PointToClient(Cursor.Position);
					if (this.b.b.Contains(pt))
					{
						return Cursors.SizeNWSE;
					}
				}
				return base.Cursor;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000DEF8 File Offset: 0x0000C0F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CommandCollection LeftPanelCommands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000DF00 File Offset: 0x0000C100
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CommandCollection RightPanelCommands
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000DF08 File Offset: 0x0000C108
		internal JNSAM h()
		{
			return this.a;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000DF10 File Offset: 0x0000C110
		internal void a(JNSAM A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					JNSAU.a(this.a.Handle, 200U, 589824U);
					this.a.Dispose();
				}
				this.a = A_1;
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000DF50 File Offset: 0x0000C150
		internal bool i()
		{
			return this.d;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000DF58 File Offset: 0x0000C158
		internal void a(bool A_1)
		{
			if (this.a != null && this.h() != null)
			{
				A_1 = false;
			}
			if (this.d != A_1 && !this.e)
			{
				this.d = A_1;
				this.e();
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000DF8B File Offset: 0x0000C18B
		internal JNSD j()
		{
			return this.a;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000DF94 File Offset: 0x0000C194
		internal void a(JNSD A_1)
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
				if (A_1 != null && A_1.a() is JNSP)
				{
					((JNSP)A_1.a()).InvokeMouseEnter();
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Hot = true;
				}
				this.c(this.a);
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000E03A File Offset: 0x0000C23A
		internal JNSD k()
		{
			return this.b;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000E042 File Offset: 0x0000C242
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

		// Token: 0x0600027B RID: 635 RVA: 0x0000E084 File Offset: 0x0000C284
		internal bool l()
		{
			Control control = JNSDL.a(this);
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

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000E0C7 File Offset: 0x0000C2C7
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000E0CF File Offset: 0x0000C2CF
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
					this.d();
				}
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000E0EC File Offset: 0x0000C2EC
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000E0F4 File Offset: 0x0000C2F4
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[DefaultValue(Office2007ColorScheme.Default)]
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
					this.d();
				}
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000E10C File Offset: 0x0000C30C
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000E114 File Offset: 0x0000C314
		[DefaultValue(true)]
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a command.")]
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

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000E11D File Offset: 0x0000C31D
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000E125 File Offset: 0x0000C325
		[DefaultValue(9000)]
		[Description("Represents the period of time the ToolTip remains visible if the pointer is stationary on a control with specified ToolTip text.")]
		public int SuperTipDelay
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

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000E12E File Offset: 0x0000C32E
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000E136 File Offset: 0x0000C336
		[DefaultValue(210)]
		[Description("Represents the width of the supertip for the commands")]
		public int SuperTipWidth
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

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000E13F File Offset: 0x0000C33F
		[Description("Represents the JanusSuperTip component to show the supertip settings of the commands")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public JanusSuperTip SuperTipComponent
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000E147 File Offset: 0x0000C347
		// (set) Token: 0x06000288 RID: 648 RVA: 0x0000E168 File Offset: 0x0000C368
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000E1A9 File Offset: 0x0000C3A9
		// (set) Token: 0x0600028A RID: 650 RVA: 0x0000E1B1 File Offset: 0x0000C3B1
		[Description("The ImageList to use when displaying commands as small icons.")]
		[DefaultValue(null)]
		[Localizable(true)]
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
					this.f();
				}
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000E1C9 File Offset: 0x0000C3C9
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0000E1D1 File Offset: 0x0000C3D1
		[Localizable(true)]
		[Description("Determines the size that images will have when drawing a command.")]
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
					this.f();
				}
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000E1EE File Offset: 0x0000C3EE
		// (set) Token: 0x0600028E RID: 654 RVA: 0x0000E1F8 File Offset: 0x0000C3F8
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
				}
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x0600028F RID: 655 RVA: 0x0000E272 File Offset: 0x0000C472
		// (remove) Token: 0x06000290 RID: 656 RVA: 0x0000E285 File Offset: 0x0000C485
		[Description("Occurs when the drop-down window of one of the commands is about to be closed.")]
		public event DropDownClosingEventHandler CommandDropDownClosing
		{
			add
			{
				base.Events.AddHandler(RibbonStatusBar.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonStatusBar.b, value);
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000E298 File Offset: 0x0000C498
		protected virtual void OnCommandDropDownClosing(DropDownClosingEventArgs e)
		{
			DropDownClosingEventHandler dropDownClosingEventHandler = base.Events[RibbonStatusBar.b] as DropDownClosingEventHandler;
			if (dropDownClosingEventHandler != null)
			{
				dropDownClosingEventHandler(this, e);
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000292 RID: 658 RVA: 0x0000E2C6 File Offset: 0x0000C4C6
		// (remove) Token: 0x06000293 RID: 659 RVA: 0x0000E2D9 File Offset: 0x0000C4D9
		[Description("Occurs when the drop-down window of one of the commands is closed.")]
		public event CommandEventHandler CommandDropDownClosed
		{
			add
			{
				base.Events.AddHandler(RibbonStatusBar.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonStatusBar.c, value);
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000E2EC File Offset: 0x0000C4EC
		protected virtual void OnCommandDropDownClosed(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[RibbonStatusBar.c] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000295 RID: 661 RVA: 0x0000E31A File Offset: 0x0000C51A
		// (remove) Token: 0x06000296 RID: 662 RVA: 0x0000E32D File Offset: 0x0000C52D
		[Description("Occurs when the drop-down window of one of the commands is opening.")]
		public event CommandCancelEventHandler CommandDropDownOpening
		{
			add
			{
				base.Events.AddHandler(RibbonStatusBar.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonStatusBar.d, value);
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000E340 File Offset: 0x0000C540
		protected virtual void OnCommandDropDownOpening(CommandCancelEventArgs e)
		{
			CommandCancelEventHandler commandCancelEventHandler = base.Events[RibbonStatusBar.d] as CommandCancelEventHandler;
			if (commandCancelEventHandler != null)
			{
				commandCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000298 RID: 664 RVA: 0x0000E36E File Offset: 0x0000C56E
		// (remove) Token: 0x06000299 RID: 665 RVA: 0x0000E381 File Offset: 0x0000C581
		[Description("Occurs when the drop-down window of one of the commands is opened.")]
		public event CommandEventHandler CommandDropDownOpened
		{
			add
			{
				base.Events.AddHandler(RibbonStatusBar.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonStatusBar.e, value);
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000E394 File Offset: 0x0000C594
		protected virtual void OnCommandDropDownOpened(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[RibbonStatusBar.e] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x0600029B RID: 667 RVA: 0x0000E3C2 File Offset: 0x0000C5C2
		// (remove) Token: 0x0600029C RID: 668 RVA: 0x0000E3D5 File Offset: 0x0000C5D5
		[Description("Occurs when the user clicks on a Command.")]
		public event CommandEventHandler CommandClick
		{
			add
			{
				base.Events.AddHandler(RibbonStatusBar.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonStatusBar.f, value);
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000E3E8 File Offset: 0x0000C5E8
		protected virtual void OnCommandClick(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[RibbonStatusBar.f] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000E416 File Offset: 0x0000C616
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000E42F File Offset: 0x0000C62F
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000E448 File Offset: 0x0000C648
		internal bool a(CommandCloseReason A_1)
		{
			if (this.h() == null)
			{
				return true;
			}
			if (this.h().d() == null || !(this.h().d() is DropDownCommand))
			{
				this.a(null);
				return true;
			}
			DropDownCommand dropDownCommand = this.h().d() as DropDownCommand;
			if (dropDownCommand.a(A_1))
			{
				this.a(null);
				return true;
			}
			return false;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000E4AC File Offset: 0x0000C6AC
		internal void c(JNSD A_1)
		{
			ButtonCommand buttonCommand = null;
			if (A_1 != null)
			{
				buttonCommand = (A_1.a() as ButtonCommand);
			}
			if (buttonCommand == null || buttonCommand.SuperTipSettings.IsEmpty)
			{
				this.m();
				return;
			}
			if (buttonCommand != this.a)
			{
				this.m();
				this.a = buttonCommand;
				string str = global::a.a("");
				Point point = new Point(A_1.a.X, A_1.a.Bottom);
				if (A_1.a() != null)
				{
					point = A_1.a().PointToScreen(point);
				}
				else
				{
					point = base.PointToScreen(point);
				}
				SuperTipSettings superTipSettings = buttonCommand.a.Clone();
				superTipSettings.HeaderText += str;
				this.a.Office2007ColorScheme = JNSDL.a(this.Office2007ColorScheme);
				this.a.Office2007CustomColor = this.Office2007CustomColor;
				this.a.InitialDelay = 900;
				if (this.a <= 0)
				{
					this.a.ShowAlways = true;
				}
				else
				{
					this.a.ShowAlways = false;
					this.a.AutoPopDelay = this.a;
				}
				this.a.BodyWidth = this.SuperTipWidth;
				this.a.Show(superTipSettings, this, point, this.a);
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000E5EF File Offset: 0x0000C7EF
		internal void m()
		{
			if (this.a != null)
			{
				this.a.HideActiveToolTip();
			}
			this.a = null;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000E60B File Offset: 0x0000C80B
		private void a(Rectangle A_1)
		{
			if (this.b)
			{
				return;
			}
			if (this.a == null)
			{
				return;
			}
			this.a(this.a.Graphics, A_1);
			this.b = true;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000E638 File Offset: 0x0000C838
		private void n()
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
			Graphics graphics = base.CreateGraphics();
			this.a = BufferedGraphicsManager.Current.Allocate(graphics, bounds);
			graphics.Dispose();
			this.b = false;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000E6EE File Offset: 0x0000C8EE
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(null);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000E700 File Offset: 0x0000C900
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.a != Point.Empty)
			{
				if (base.Capture)
				{
					Point position = Cursor.Position;
					Size size = new Size(this.a.X - position.X, this.a.Y - position.Y);
					Control control = JNSDL.a(this);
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
				return;
			}
			else
			{
				if (this.a.c(e))
				{
					return;
				}
				if (this.b.c(e))
				{
					return;
				}
				this.a(null);
				return;
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000E862 File Offset: 0x0000CA62
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.a.a(e))
			{
				this.b(null);
				return;
			}
			if (this.b.a(e))
			{
				this.b(null);
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000E898 File Offset: 0x0000CA98
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left && this.a.Contains(e.X, e.Y))
			{
				this.a = Cursor.Position;
				this.b = JNSDL.a(this).Size;
				return;
			}
			if (this.a.b(e))
			{
				return;
			}
			this.b.b(e);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000E90B File Offset: 0x0000CB0B
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.f();
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000E91A File Offset: 0x0000CB1A
		protected override void OnInvalidated(InvalidateEventArgs e)
		{
			this.b = false;
			base.OnInvalidated(e);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000E92A File Offset: 0x0000CB2A
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a(e.Graphics, e.ClipRectangle);
			base.OnPaint(e);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000E948 File Offset: 0x0000CB48
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData == Keys.Escape && !this.a.IsEmpty)
			{
				this.a = Point.Empty;
				if (!this.b.IsEmpty)
				{
					JNSDL.a(this).Size = this.b;
				}
				this.b = Size.Empty;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000E9A4 File Offset: 0x0000CBA4
		private void a(Graphics A_1, Rectangle A_2)
		{
			JNSF jnsf = new JNSF(!this.UseCompatibleTextRendering);
			if (this.a)
			{
				this.a(A_1, jnsf, true);
			}
			using (Pen pen = new Pen(this.a.e))
			{
				A_1.DrawLine(pen, base.ClientRectangle.X, base.ClientRectangle.Y, base.ClientRectangle.Right - 1, base.ClientRectangle.Y);
			}
			this.a.a(A_1, jnsf, this.a, this.Font, A_2);
			this.b.a(A_1, jnsf, this.a, this.Font, A_2);
			jnsf.c();
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000EA7C File Offset: 0x0000CC7C
		internal void a(Graphics A_1, Rectangle A_2, int A_3)
		{
			if (this.a)
			{
				JNSF jnsf = new JNSF(!this.UseCompatibleTextRendering);
				this.a(A_1, jnsf, false);
				jnsf.c();
			}
			try
			{
				if (this.a != null)
				{
					Rectangle a_ = new Rectangle(A_2.X + A_3, A_2.Y, this.a.a.Width, A_2.Height);
					this.a.a(A_1, this.a, a_);
				}
				if (this.b != null)
				{
					Rectangle a_2 = new Rectangle(A_2.X + this.a.a.Width + A_3, A_2.Y, this.b.a.Width, A_2.Height);
					this.b.a(A_1, this.a, a_2);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000EB68 File Offset: 0x0000CD68
		internal void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			if (this.a)
			{
				JNSF jnsf = new JNSF(!this.UseCompatibleTextRendering);
				this.a(A_1, jnsf, false);
				jnsf.c();
			}
			if (this.a != null)
			{
				if (A_2.Width > 0)
				{
					using (Pen pen = new Pen(this.a.e))
					{
						A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
					}
				}
				Rectangle a_ = A_2;
				a_.Y++;
				this.a.b(A_1, this.a, a_);
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000EC24 File Offset: 0x0000CE24
		internal void b(Graphics A_1, Rectangle A_2)
		{
			if (this.a)
			{
				JNSF jnsf = new JNSF(!this.UseCompatibleTextRendering);
				this.a(A_1, jnsf, false);
				jnsf.c();
			}
			if (this.a != null)
			{
				using (Pen pen = new Pen(this.a.e))
				{
					A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
				}
				Rectangle a_ = A_2;
				a_.Y++;
				this.b.b(A_1, this.a, a_);
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000ECD8 File Offset: 0x0000CED8
		protected override void Dispose(bool disposing)
		{
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			this.m();
			for (int i = 0; i < this.a.Count; i++)
			{
				this.a[i].a(null);
				this.a[i].a = null;
				this.a[i].Dispose();
			}
			for (int j = 0; j < this.b.Count; j++)
			{
				this.b[j].a(null);
				this.b[j].a = null;
				this.b[j].Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000EDB0 File Offset: 0x0000CFB0
		private void o()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(RibbonStatusBar));
			this.b = new ImageList(this.a);
			base.SuspendLayout();
			this.b.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓖᓕᒭᓎᓜᓒᓐᓗᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.b.TransparentColor = Color.Transparent;
			this.b.Images.SetKeyName(0, global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(1, global::a.a("ᒫᓞᓝᓝᓘᓗᒰᓛᓘᓞᓙᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(2, global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(3, global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(4, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(5, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓘᓡᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(6, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒭᓛᓘᓙᒭᓘᓠᓗᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(7, global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(8, global::a.a("ᒭᓎᓕᓎᓝᓎᒛᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(9, global::a.a("ᒮᓍᓒᓝᒫᓘᓡᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(10, global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(11, global::a.a("ᒵᓊᓋᓎᓕᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(12, global::a.a("ᒶᓘᓟᓎᒭᓘᓠᓗᒗᓒᓌᓘ"));
			this.b.Images.SetKeyName(13, global::a.a("ᒶᓘᓟᓎᒾᓙᒗᓒᓌᓘ"));
			base.ResumeLayout(false);
		}

		// Token: 0x040000AC RID: 172
		private CommandCollection a;

		// Token: 0x040000AD RID: 173
		private CommandCollection b;

		// Token: 0x040000AE RID: 174
		private bool a;

		// Token: 0x040000AF RID: 175
		private JNSAM a;

		// Token: 0x040000B0 RID: 176
		private BufferedGraphics a;

		// Token: 0x040000B1 RID: 177
		private bool b;

		// Token: 0x040000B2 RID: 178
		private Size a;

		// Token: 0x040000B3 RID: 179
		private JNSD a;

		// Token: 0x040000B4 RID: 180
		private JNSD b;

		// Token: 0x040000B5 RID: 181
		internal JNSDG a;

		// Token: 0x040000B6 RID: 182
		private bool c;

		// Token: 0x040000B7 RID: 183
		private Office2007ColorScheme a;

		// Token: 0x040000B8 RID: 184
		private Color a;

		// Token: 0x040000B9 RID: 185
		private bool? a;

		// Token: 0x040000BA RID: 186
		private ImageList a;

		// Token: 0x040000BB RID: 187
		private JNSDE a;

		// Token: 0x040000BC RID: 188
		private JNSDE b;

		// Token: 0x040000BD RID: 189
		internal JanusSuperTip a;

		// Token: 0x040000BE RID: 190
		private ButtonCommand a;

		// Token: 0x040000BF RID: 191
		private Point a;

		// Token: 0x040000C0 RID: 192
		private Size b;

		// Token: 0x040000C1 RID: 193
		internal Rectangle a;

		// Token: 0x040000C2 RID: 194
		private RibbonLicenseProvider.a a;

		// Token: 0x040000C3 RID: 195
		private bool d;

		// Token: 0x040000C4 RID: 196
		internal StatusBarDesigner a;

		// Token: 0x040000C5 RID: 197
		internal bool e;

		// Token: 0x040000C6 RID: 198
		private int a;

		// Token: 0x040000C7 RID: 199
		private int b;

		// Token: 0x040000C8 RID: 200
		private static readonly object a = new object();

		// Token: 0x040000C9 RID: 201
		private static bool f;

		// Token: 0x040000CA RID: 202
		private static readonly object b = new object();

		// Token: 0x040000CB RID: 203
		private static readonly object c = new object();

		// Token: 0x040000CC RID: 204
		private static readonly object d = new object();

		// Token: 0x040000CD RID: 205
		private static readonly object e = new object();

		// Token: 0x040000CE RID: 206
		private static readonly object f = new object();

		// Token: 0x040000CF RID: 207
		private EventHandler a;

		// Token: 0x040000D0 RID: 208
		private IContainer a;

		// Token: 0x040000D1 RID: 209
		internal ImageList b;
	}
}
