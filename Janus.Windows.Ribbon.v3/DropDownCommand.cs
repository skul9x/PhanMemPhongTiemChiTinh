using System;
using System.ComponentModel;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200002D RID: 45
	public class DropDownCommand : ButtonCommand, JNSQ
	{
		// Token: 0x0600061C RID: 1564 RVA: 0x00025899 File Offset: 0x00023A99
		public DropDownCommand()
		{
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x000258A1 File Offset: 0x00023AA1
		public DropDownCommand(string key) : base(key)
		{
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x000258AA File Offset: 0x00023AAA
		public DropDownCommand(string key, string text) : this(key, text, -1)
		{
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x000258B5 File Offset: 0x00023AB5
		public DropDownCommand(string key, string text, int imageIndex) : base(key)
		{
			base.Key = key;
			base.Text = text;
			base.ImageIndex = imageIndex;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x000258D3 File Offset: 0x00023AD3
		void JNSQ.CommandAdded(CommandBase command)
		{
			if (base.j() != null)
			{
				base.j().CommandAdded(command);
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x000258E9 File Offset: 0x00023AE9
		void JNSQ.CommandRemoved(CommandBase command)
		{
			if (base.j() != null)
			{
				base.j().CommandRemoved(command);
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x000258FF File Offset: 0x00023AFF
		void JNSQ.CommandClicked(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandClicked(e);
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00025915 File Offset: 0x00023B15
		bool JNSQ.CommandDropDownClosing(DropDownClosingEventArgs e)
		{
			return base.j() != null && base.j().CommandDropDownClosing(e);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0002592D File Offset: 0x00023B2D
		void JNSQ.CommandDropDownClosed(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandDropDownClosed(e);
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00025943 File Offset: 0x00023B43
		void JNSQ.CommandDropDownOpened(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandDropDownOpened(e);
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00025959 File Offset: 0x00023B59
		bool JNSQ.CommandDropDownOpening(CommandCancelEventArgs e)
		{
			return base.j() != null && base.j().CommandDropDownOpening(e);
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x00025971 File Offset: 0x00023B71
		Ribbon JNSQ.Ribbon
		{
			get
			{
				if (base.j() != null)
				{
					return base.j().Ribbon;
				}
				return null;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x00025988 File Offset: 0x00023B88
		CommandType JNSQ.CommandType
		{
			get
			{
				return this.CommandType;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x00025990 File Offset: 0x00023B90
		CommandSizeStyle JNSQ.DefaultSizeStyle
		{
			get
			{
				if (this.a == CommandSizeStyle.Default)
				{
					return CommandSizeStyle.Small;
				}
				return this.a;
			}
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x000259A2 File Offset: 0x00023BA2
		void JNSQ.CommandDisposed(CommandEventArgs e)
		{
			this.CommandDisposed(e.Command);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000259B0 File Offset: 0x00023BB0
		void JNSQ.RemoveCore(CommandBase command)
		{
			this.Commands.b(command);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x000259BE File Offset: 0x00023BBE
		void JNSQ.InsertCommand(int index, CommandBase command)
		{
			this.Commands.Insert(index, command);
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x000259CD File Offset: 0x00023BCD
		bool JNSQ.IsEnabled
		{
			get
			{
				return this.IsEnabled;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x000259D5 File Offset: 0x00023BD5
		BoxStyle JNSQ.LayoutDirection
		{
			get
			{
				return BoxStyle.Vertical;
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x000259D8 File Offset: 0x00023BD8
		bool JNSQ.CanBeParentTo(CommandType commandType)
		{
			switch (commandType)
			{
			case CommandType.LargeButton:
			case CommandType.SmallButton:
			case CommandType.DropDownButton:
			case CommandType.ContainerControl:
			case CommandType.Gallery:
			case CommandType.Separator:
			case CommandType.Label:
				return true;
			}
			return false;
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00025A28 File Offset: 0x00023C28
		CommandCollection JNSQ.Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00025A30 File Offset: 0x00023C30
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

		// Token: 0x06000632 RID: 1586 RVA: 0x00025ACC File Offset: 0x00023CCC
		private new void a()
		{
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00025ACE File Offset: 0x00023CCE
		internal override void InitializeFields()
		{
			base.InitializeFields();
			this.a = new CommandCollection(this, false);
			this.a = DropDownButtonStyle.DropDown;
			this.a = CommandSizeStyle.Default;
			this.a = 25;
			this.b = CommandMergeType.MergeItems;
			base.MergeType = this.b;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00025B0C File Offset: 0x00023D0C
		internal virtual void CommandDisposed(CommandBase cmd)
		{
			if (this.Commands.Contains(cmd))
			{
				this.Commands.Remove(cmd);
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00025B28 File Offset: 0x00023D28
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					CommandBase commandBase = this.a[i];
					commandBase.a(null);
					commandBase.a = null;
					commandBase.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x00025B7E File Offset: 0x00023D7E
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x00025B86 File Offset: 0x00023D86
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
				this.a();
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x00025B95 File Offset: 0x00023D95
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public CommandCollection Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x00025B9D File Offset: 0x00023D9D
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x00025BA5 File Offset: 0x00023DA5
		[DefaultValue(DropDownButtonStyle.DropDown)]
		[Description("Represents the style and behavior of the DropDownButton.")]
		public DropDownButtonStyle DropDownStyle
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
					base.a(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒼᓝᓢᓕᓎ"));
				}
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00025BC7 File Offset: 0x00023DC7
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x00025BCF File Offset: 0x00023DCF
		[Description("Specifies how the child commands are displayed in the menu window.")]
		[DefaultValue(CommandSizeStyle.Default)]
		public CommandSizeStyle CommandsSizeStyle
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
					base.a(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒼᓒᓣᓎᒼᓝᓢᓕᓎ"));
				}
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x00025BF1 File Offset: 0x00023DF1
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x00025BF9 File Offset: 0x00023DF9
		[DefaultValue(25)]
		[Description("Indicates the maximum number of child commands to display in the dropdown list.")]
		public int MaxDropDownItems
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

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x00025C02 File Offset: 0x00023E02
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x00025C0A File Offset: 0x00023E0A
		[DefaultValue(false)]
		[Description("Specifies whether the user can change the height of the drop down window by dragging a bar at the bottom of menu.")]
		public bool AllowDropDownResize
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

		// Token: 0x06000641 RID: 1601 RVA: 0x00025C1C File Offset: 0x00023E1C
		public void DropDown()
		{
			if (base.Ribbon != null)
			{
				base.Ribbon.b(this);
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00025C32 File Offset: 0x00023E32
		public void CloseUp()
		{
			if (base.Ribbon != null)
			{
				base.Ribbon.a(this);
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00025C48 File Offset: 0x00023E48
		internal override bool SearchShortcut(Shortcut shortcut)
		{
			if (!base.Visible || !this.Enabled)
			{
				return false;
			}
			if (base.Shortcut == shortcut)
			{
				this.InvokeOnClick();
				return true;
			}
			foreach (object obj in this.Commands)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.SearchShortcut(shortcut))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00025CD0 File Offset: 0x00023ED0
		public override object Clone()
		{
			DropDownCommand dropDownCommand = new DropDownCommand();
			dropDownCommand.a = this.a;
			dropDownCommand.a = this.a;
			dropDownCommand.a = this.a.a(dropDownCommand);
			dropDownCommand.a = this.a;
			dropDownCommand.Description = base.Description;
			dropDownCommand.Enabled = this.Enabled;
			dropDownCommand.Icon = base.Icon;
			dropDownCommand.Image = base.Image;
			dropDownCommand.ImageIndex = base.ImageIndex;
			dropDownCommand.Key = base.Key;
			dropDownCommand.KeyTip = base.KeyTip;
			dropDownCommand.LargeIcon = base.LargeIcon;
			dropDownCommand.LargeImage = base.LargeImage;
			dropDownCommand.LargeImageIndex = base.LargeImageIndex;
			dropDownCommand.a = this.a;
			dropDownCommand.Shortcut = base.Shortcut;
			dropDownCommand.SizeStyle = this.SizeStyle;
			dropDownCommand.Style = base.Style;
			dropDownCommand.AllowAddToQuickAccessBar = base.AllowAddToQuickAccessBar;
			if (this.a != null)
			{
				dropDownCommand.a = this.a.Clone();
				dropDownCommand.a.ImageListProvider = dropDownCommand;
			}
			dropDownCommand.Tag = base.Tag;
			dropDownCommand.Text = base.Text;
			dropDownCommand.Visible = base.Visible;
			return dropDownCommand;
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00025E17 File Offset: 0x00024017
		internal override CommandType CommandType
		{
			get
			{
				return CommandType.DropDownButton;
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00025E1C File Offset: 0x0002401C
		internal new bool a(CommandCloseReason A_1)
		{
			DropDownClosingEventArgs dropDownClosingEventArgs = new DropDownClosingEventArgs(this, A_1);
			if (base.j() != null)
			{
				dropDownClosingEventArgs.Cancel = base.j().CommandDropDownClosing(dropDownClosingEventArgs);
			}
			this.OnDropDownClosing(dropDownClosingEventArgs);
			return !dropDownClosingEventArgs.Cancel;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00025E5C File Offset: 0x0002405C
		internal new void b()
		{
			CommandEventArgs e = new CommandEventArgs(this);
			if (base.j() != null)
			{
				base.j().CommandDropDownClosed(e);
			}
			this.OnDropDownClosed(e);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00025E8C File Offset: 0x0002408C
		internal new bool c()
		{
			CommandCancelEventArgs commandCancelEventArgs = new CommandCancelEventArgs(this);
			if (base.j() != null)
			{
				commandCancelEventArgs.Cancel = base.j().CommandDropDownOpening(commandCancelEventArgs);
			}
			this.OnDropDownOpening(commandCancelEventArgs);
			return !commandCancelEventArgs.Cancel;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00025ECC File Offset: 0x000240CC
		internal new void d()
		{
			CommandEventArgs e = new CommandEventArgs(this);
			if (base.j() != null)
			{
				base.j().CommandDropDownOpened(e);
			}
			this.OnDropDownOpened(e);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00025EFC File Offset: 0x000240FC
		internal override void Serialize(JanusLayoutWriter writer)
		{
			base.Serialize(writer);
			if (this.a)
			{
				writer.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒭᓛᓘᓙᒭᓘᓠᓗᒻᓎᓜᓒᓣᓎ"), this.a);
			}
			if (this.a != DropDownButtonStyle.DropDown)
			{
				writer.AddValue(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != CommandSizeStyle.Default)
			{
				writer.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒼᓒᓣᓎᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != 25)
			{
				writer.AddValue(global::a.a("ᒶᓊᓡᒭᓛᓘᓙᒭᓘᓠᓗᒲᓝᓎᓖᓜ"), this.a);
			}
			if (this.a != null && this.a.Count > 0)
			{
				writer.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), this.a);
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00025FCC File Offset: 0x000241CC
		internal override void Deserialize(JanusLayoutReader reader)
		{
			base.Deserialize(reader);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒭᓛᓘᓙᒭᓘᓠᓗᒻᓎᓜᓒᓣᓎ"), typeof(bool), false);
			this.a = (DropDownButtonStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒼᓝᓢᓕᓎ"), typeof(DropDownButtonStyle), DropDownButtonStyle.DropDown);
			this.a = (CommandSizeStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒼᓒᓣᓎᒼᓝᓢᓕᓎ"), typeof(CommandSizeStyle), CommandSizeStyle.Default);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓊᓡᒭᓛᓘᓙᒭᓘᓠᓗᒲᓝᓎᓖᓜ"), typeof(int), 25);
			this.a(reader);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00026094 File Offset: 0x00024294
		private new void a(JanusLayoutReader A_1)
		{
			PropertyValue propertyValue = A_1[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ")];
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

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x0600064D RID: 1613 RVA: 0x000260ED File Offset: 0x000242ED
		// (remove) Token: 0x0600064E RID: 1614 RVA: 0x00026100 File Offset: 0x00024300
		[Description("Occurs when the drop-down window of subitems is about to be closed.")]
		public event DropDownClosingEventHandler DropDownClosing
		{
			add
			{
				base.Events.AddHandler(DropDownCommand.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(DropDownCommand.a, value);
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00026114 File Offset: 0x00024314
		protected virtual void OnDropDownClosing(DropDownClosingEventArgs e)
		{
			DropDownClosingEventHandler dropDownClosingEventHandler = base.Events[DropDownCommand.a] as DropDownClosingEventHandler;
			if (dropDownClosingEventHandler != null)
			{
				dropDownClosingEventHandler(this, e);
			}
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06000650 RID: 1616 RVA: 0x00026142 File Offset: 0x00024342
		// (remove) Token: 0x06000651 RID: 1617 RVA: 0x00026155 File Offset: 0x00024355
		[Description("Occurs when the drop-down window of subitems is closed.")]
		public event CommandEventHandler DropDownClosed
		{
			add
			{
				base.Events.AddHandler(DropDownCommand.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(DropDownCommand.b, value);
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00026168 File Offset: 0x00024368
		protected virtual void OnDropDownClosed(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[DropDownCommand.b] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06000653 RID: 1619 RVA: 0x00026196 File Offset: 0x00024396
		// (remove) Token: 0x06000654 RID: 1620 RVA: 0x000261A9 File Offset: 0x000243A9
		[Description("Occurs when the drop-down window of subitems is opening.")]
		public event CommandCancelEventHandler DropDownOpening
		{
			add
			{
				base.Events.AddHandler(DropDownCommand.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(DropDownCommand.c, value);
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x000261BC File Offset: 0x000243BC
		protected virtual void OnDropDownOpening(CommandCancelEventArgs e)
		{
			CommandCancelEventHandler commandCancelEventHandler = base.Events[DropDownCommand.c] as CommandCancelEventHandler;
			if (commandCancelEventHandler != null)
			{
				commandCancelEventHandler(this, e);
			}
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06000656 RID: 1622 RVA: 0x000261EA File Offset: 0x000243EA
		// (remove) Token: 0x06000657 RID: 1623 RVA: 0x000261FD File Offset: 0x000243FD
		[Description("Occurs when the drop-down window of subitems is opened.")]
		public event CommandEventHandler DropDownOpened
		{
			add
			{
				base.Events.AddHandler(DropDownCommand.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(DropDownCommand.d, value);
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00026210 File Offset: 0x00024410
		protected virtual void OnDropDownOpened(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[DropDownCommand.d] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x0400041C RID: 1052
		internal new CommandCollection a;

		// Token: 0x0400041D RID: 1053
		private new DropDownButtonStyle a;

		// Token: 0x0400041E RID: 1054
		private new int a;

		// Token: 0x0400041F RID: 1055
		private new bool a;

		// Token: 0x04000420 RID: 1056
		private new CommandSizeStyle a;

		// Token: 0x04000421 RID: 1057
		private new static readonly object a = new object();

		// Token: 0x04000422 RID: 1058
		private new static readonly object b = new object();

		// Token: 0x04000423 RID: 1059
		private static readonly object c = new object();

		// Token: 0x04000424 RID: 1060
		private static readonly object d = new object();
	}
}
