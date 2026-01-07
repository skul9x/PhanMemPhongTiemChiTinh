using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200003F RID: 63
	[Designer(typeof(JNSBP))]
	public class RibbonGroup : CommandBase, JNSQ, JNSA, JNSB
	{
		// Token: 0x060007DC RID: 2012 RVA: 0x0003740A File Offset: 0x0003560A
		public RibbonGroup()
		{
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00037412 File Offset: 0x00035612
		public RibbonGroup(string key) : base(key)
		{
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0003741B File Offset: 0x0003561B
		public RibbonGroup(string key, string text) : base(key)
		{
			base.Key = key;
			this.Text = text;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00037432 File Offset: 0x00035632
		void JNSQ.InsertCommand(int index, CommandBase command)
		{
			this.Commands.Insert(index, command);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00037441 File Offset: 0x00035641
		void JNSQ.RemoveCore(CommandBase command)
		{
			this.Commands.b(command);
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0003744F File Offset: 0x0003564F
		void JNSQ.CommandAdded(CommandBase command)
		{
			if (base.j() != null)
			{
				base.j().CommandAdded(command);
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00037465 File Offset: 0x00035665
		void JNSQ.CommandRemoved(CommandBase command)
		{
			if (base.j() != null)
			{
				base.j().CommandRemoved(command);
			}
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0003747B File Offset: 0x0003567B
		void JNSQ.CommandClicked(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandClicked(e);
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00037491 File Offset: 0x00035691
		bool JNSQ.CommandDropDownClosing(DropDownClosingEventArgs e)
		{
			return base.j() != null && base.j().CommandDropDownClosing(e);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x000374A9 File Offset: 0x000356A9
		void JNSQ.CommandDropDownClosed(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandDropDownClosed(e);
			}
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x000374BF File Offset: 0x000356BF
		void JNSQ.CommandDropDownOpened(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandDropDownOpened(e);
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x000374D5 File Offset: 0x000356D5
		bool JNSQ.CommandDropDownOpening(CommandCancelEventArgs e)
		{
			return base.j() != null && base.j().CommandDropDownOpening(e);
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x000374ED File Offset: 0x000356ED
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

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x00037504 File Offset: 0x00035704
		CommandType JNSQ.CommandType
		{
			get
			{
				return CommandType.RibbonGroup;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x00037508 File Offset: 0x00035708
		CommandSizeStyle JNSQ.DefaultSizeStyle
		{
			get
			{
				return CommandSizeStyle.Large;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x0003750B File Offset: 0x0003570B
		bool JNSQ.IsEnabled
		{
			get
			{
				return this.IsEnabled;
			}
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00037513 File Offset: 0x00035713
		void JNSQ.CommandDisposed(CommandEventArgs e)
		{
			if (this.Commands.Contains(e.Command))
			{
				this.Commands.Remove(e.Command);
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00037539 File Offset: 0x00035739
		BoxStyle JNSQ.LayoutDirection
		{
			get
			{
				return BoxStyle.Vertical;
			}
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0003753C File Offset: 0x0003573C
		bool JNSQ.CanBeParentTo(CommandType commandType)
		{
			switch (commandType)
			{
			case CommandType.LargeButton:
			case CommandType.SmallButton:
			case CommandType.DropDownButton:
			case CommandType.ButtonGroup:
			case CommandType.ContainerControl:
			case CommandType.Box:
			case CommandType.Gallery:
			case CommandType.Separator:
			case CommandType.Label:
				return true;
			}
			return false;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0003758C File Offset: 0x0003578C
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

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x00037628 File Offset: 0x00035828
		bool JNSA.HasKeyTip
		{
			get
			{
				return this.b.Length > 0;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x0003763B File Offset: 0x0003583B
		string JNSA.KeyTip
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00037643 File Offset: 0x00035843
		internal new RibbonTab a()
		{
			return this.a;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0003764B File Offset: 0x0003584B
		internal new void a(RibbonTab A_1)
		{
			this.a = A_1;
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x00037654 File Offset: 0x00035854
		// (set) Token: 0x060007F5 RID: 2037 RVA: 0x0003765C File Offset: 0x0003585C
		[DefaultValue("")]
		[Description("Represents the letter to press after the Alt key to activate the command.")]
		public string KeyTip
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
				}
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x00037686 File Offset: 0x00035886
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x0003768E File Offset: 0x0003588E
		[Description("Represents the character used as the key tip for the dialog button.")]
		[DefaultValue("")]
		public string DialogButtonKeyTip
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"));
				}
				if (this.d != value)
				{
					this.d = value;
				}
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x000376B8 File Offset: 0x000358B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(SuperTipSettingsConverter))]
		[Editor(typeof(SuperTipSettingsEditor), typeof(UITypeEditor))]
		[Description("Represents the settings used to customize the supertip of the dialog button.")]
		public SuperTipSettings DialogButtonSuperTipSettings
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x000376C0 File Offset: 0x000358C0
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x000376C8 File Offset: 0x000358C8
		[DefaultValue(null)]
		[Localizable(true)]
		[Description("Reppresents the image displayed on the group when it is shrunk.")]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		public Image Image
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
					base.a(global::a.a("ᒲᓖᓊᓐᓎ"));
				}
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x000376EA File Offset: 0x000358EA
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x000376F2 File Offset: 0x000358F2
		[Localizable(true)]
		[Description("Represents the image list index value of the image displayed on the group when it is shrunk.")]
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		public int ImageIndex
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
					base.a(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"));
				}
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x00037714 File Offset: 0x00035914
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x0003771C File Offset: 0x0003591C
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageKeyConverter))]
		[DefaultValue(null)]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[Description("Represents the key accessor for the image in the ImageList displayed on the group when it is shrunk.")]
		[Localizable(true)]
		public string ImageKey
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
					base.a(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"));
				}
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x00037743 File Offset: 0x00035943
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x0003774B File Offset: 0x0003594B
		[Localizable(true)]
		[Description("Represents the Icon displayed on the displayed on the group when it is shrunk..")]
		[DefaultValue(null)]
		public Icon Icon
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
					base.a(global::a.a("ᒲᓌᓘᓗ"));
				}
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x0003776D File Offset: 0x0003596D
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x00037775 File Offset: 0x00035975
		[Description("Represents the text displayed on the group.")]
		[DefaultValue("")]
		[Localizable(true)]
		public string Text
		{
			get
			{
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
					base.a(global::a.a("ᒽᓎᓡᓝ"));
				}
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x000377AF File Offset: 0x000359AF
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CommandCollection Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x000377B7 File Offset: 0x000359B7
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(SuperTipSettingsEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(SuperTipSettingsConverter))]
		[Description("Represents the settings used to customize the supertip of the command.")]
		public SuperTipSettings SuperTipSettings
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x000377BF File Offset: 0x000359BF
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x000377C7 File Offset: 0x000359C7
		[Description("Specifies whether the items in the group can change its SizeStyle and display properties to fit in the area of the Ribbon.")]
		[DefaultValue(true)]
		public bool AllowAutoSizeItems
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
					base.a(global::a.a("ᒪᓕᓕᓘᓠᒪᓞᓝᓘᒼᓒᓣᓎᒲᓝᓎᓖᓜ"));
				}
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x000377E9 File Offset: 0x000359E9
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x000377F1 File Offset: 0x000359F1
		[Description("Indicates the space between the items in the group")]
		[DefaultValue(0)]
		public int ItemsSpace
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (value < 0)
					{
						throw new ArgumentException(global::a.a("ᒲᓝᓎᓖᒼᓙᓊᓌᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓎᓚᓞᓊᓕᒉᓘᓛᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓗᒉᓣᓎᓛᓘ"));
					}
					this.b = value;
					base.a(global::a.a("ᒲᓝᓎᓖᓜᒼᓙᓊᓌᓎ"));
				}
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00037827 File Offset: 0x00035A27
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x0003782F File Offset: 0x00035A2F
		[DefaultValue(false)]
		[Description("Specifies whether the option button on the group's footer is visible.")]
		public bool DialogButtonVisible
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
					base.a(global::a.a("ᒭᓒᓊᓕᓘᓐᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"));
				}
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x00037851 File Offset: 0x00035A51
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x00037859 File Offset: 0x00035A59
		[Description("Specifies whether the items will be vertically centered in the group.")]
		[DefaultValue(false)]
		public bool CenterItems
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
					base.a(global::a.a("ᒬᓎᓗᓝᓎᓛᒲᓝᓎᓖᓜ"));
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x0003787B File Offset: 0x00035A7B
		[Description("Represents the object that holds the the color and FontStyle used to draw the group´s text.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public RibbonForegroundStyle ForegroundStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00037883 File Offset: 0x00035A83
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x0003788B File Offset: 0x00035A8B
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
				this.b();
			}
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0003789C File Offset: 0x00035A9C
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

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x000378F2 File Offset: 0x00035AF2
		internal override CommandType CommandType
		{
			get
			{
				return CommandType.RibbonGroup;
			}
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x000378F8 File Offset: 0x00035AF8
		internal override void InitializeFields()
		{
			base.InitializeFields();
			this.a = new CommandCollection(this, false);
			this.a = global::a.a("");
			this.b = global::a.a("");
			this.b = 0;
			this.a = -1;
			this.a = true;
			this.a = new SuperTipSettings();
			this.a.ImageListProvider = this;
			this.b = new SuperTipSettings();
			this.b.ImageListProvider = this;
			this.d = global::a.a("");
			this.b = CommandMergeType.MergeItems;
			base.MergeType = this.b;
			this.a = new RibbonForegroundStyle(this);
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000379AC File Offset: 0x00035BAC
		internal override bool SearchShortcut(Shortcut shortcut)
		{
			if (!base.Visible || !this.Enabled)
			{
				return false;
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

		// Token: 0x06000814 RID: 2068 RVA: 0x00037A20 File Offset: 0x00035C20
		public override object Clone()
		{
			RibbonGroup ribbonGroup = new RibbonGroup();
			ribbonGroup.a = this.a;
			ribbonGroup.c = this.c;
			ribbonGroup.a = this.a.a(ribbonGroup);
			ribbonGroup.Enabled = this.Enabled;
			ribbonGroup.a = this.a;
			ribbonGroup.a = this.a;
			ribbonGroup.a = this.a;
			ribbonGroup.ItemsSpace = this.ItemsSpace;
			ribbonGroup.Key = base.Key;
			ribbonGroup.b = this.b;
			ribbonGroup.b = this.b;
			ribbonGroup.AllowAddToQuickAccessBar = base.AllowAddToQuickAccessBar;
			if (this.a != null)
			{
				ribbonGroup.a = this.a.Clone();
				ribbonGroup.a.ImageListProvider = ribbonGroup;
			}
			if (this.b != null)
			{
				ribbonGroup.b = this.b.Clone();
				ribbonGroup.b.ImageListProvider = ribbonGroup;
			}
			ribbonGroup.Tag = base.Tag;
			ribbonGroup.a = this.a;
			ribbonGroup.Visible = base.Visible;
			ribbonGroup.a = this.a.a(ribbonGroup);
			return ribbonGroup;
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00037B4C File Offset: 0x00035D4C
		internal override void Serialize(JanusLayoutWriter writer)
		{
			base.Serialize(writer);
			if (!this.a)
			{
				writer.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒪᓞᓝᓘᒼᓒᓣᓎᒲᓝᓎᓖᓜ"), this.a);
			}
			if (this.c)
			{
				writer.AddValue(global::a.a("ᒬᓎᓗᓝᓎᓛᒲᓝᓎᓖᓜ"), this.c);
			}
			if (this.a.Count > 0)
			{
				writer.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), this.a);
			}
			if (this.a.a())
			{
				writer.AddValue(global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != null)
			{
				writer.AddValue(global::a.a("ᒲᓌᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.a != -1)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.c != null)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.c);
			}
			if (this.b != 0)
			{
				writer.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒼᓙᓊᓌᓎ"), this.b);
			}
			if (this.b.Length > 0)
			{
				writer.AddValue(global::a.a("ᒴᓎᓢᒽᓒᓙ"), this.b);
			}
			if (this.d.Length > 0)
			{
				writer.AddValue(global::a.a("ᒭᓒᓊᓕᓘᓐᒫᓞᓝᓝᓘᓗᒴᓎᓢᒽᓒᓙ"), this.d);
			}
			if (this.b)
			{
				writer.AddValue(global::a.a("ᒭᓒᓊᓕᓘᓐᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), this.b);
			}
			if (this.b != null && !this.b.IsEmpty)
			{
				writer.AddValue(global::a.a("ᒭᓒᓊᓕᓘᓐᒫᓞᓝᓝᓘᓗᒼᓞᓙᓎᓛᒽᓒᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), this.b);
			}
			if (this.a != null && !this.a.IsEmpty)
			{
				writer.AddValue(global::a.a("ᒼᓞᓙᓙᓎᓛᒽᓒᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), this.a);
			}
			if (this.a.Length > 0)
			{
				writer.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.a);
			}
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00037D74 File Offset: 0x00035F74
		internal override void Deserialize(JanusLayoutReader reader)
		{
			base.Deserialize(reader);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒪᓞᓝᓘᒼᓒᓣᓎᒲᓝᓎᓖᓜ"), typeof(bool), true);
			this.c = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓎᓗᓝᓎᓛᒲᓝᓎᓖᓜ"), typeof(bool), false);
			PropertyValue propertyValue = reader[global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.c();
			}
			propertyValue = reader[global::a.a("ᒼᓞᓙᓎᓛᒽᓒᓙᒼᓎᓝᓝᓒᓗᓐᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.SuperTipSettings);
			}
			else
			{
				this.a = new SuperTipSettings();
				this.a.ImageListProvider = this;
			}
			propertyValue = reader[global::a.a("ᒭᓒᓊᓕᓘᓐᒫᓞᓝᓝᓘᓗᒼᓞᓙᓎᓛᒽᓒᓙᒼᓎᓝᓝᓒᓗᓐᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.DialogButtonSuperTipSettings);
			}
			else
			{
				this.b = new SuperTipSettings();
				this.b.ImageListProvider = this;
			}
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.b = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓝᓎᓖᓜᒼᓙᓊᓌᓎ"), typeof(int), 0);
			this.b = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢᒽᓒᓙ"), typeof(string), global::a.a(""));
			this.b = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓒᓊᓕᓘᓐᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), false);
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.d = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓒᓊᓕᓘᓐᒫᓞᓝᓝᓘᓗᒴᓎᓢᒽᓒᓙ"), typeof(string), global::a.a(""));
			this.a(reader);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0003800D File Offset: 0x0003620D
		private new void b()
		{
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00038010 File Offset: 0x00036210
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

		// Token: 0x06000819 RID: 2073 RVA: 0x00038069 File Offset: 0x00036269
		internal new void c()
		{
			this.OnDialogButtonClick(EventArgs.Empty);
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x0600081A RID: 2074 RVA: 0x00038076 File Offset: 0x00036276
		// (remove) Token: 0x0600081B RID: 2075 RVA: 0x00038089 File Offset: 0x00036289
		[Description("Occurs when the option button is clicked.")]
		public event EventHandler DialogButtonClick
		{
			add
			{
				base.Events.AddHandler(RibbonGroup.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(RibbonGroup.a, value);
			}
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0003809C File Offset: 0x0003629C
		protected virtual void OnDialogButtonClick(EventArgs e)
		{
			EventHandler eventHandler = base.Events[RibbonGroup.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x000380CA File Offset: 0x000362CA
		void JNSB.Invalidate()
		{
			base.l();
		}

		// Token: 0x040004C1 RID: 1217
		private new Image a;

		// Token: 0x040004C2 RID: 1218
		private new int a;

		// Token: 0x040004C3 RID: 1219
		private new Icon a;

		// Token: 0x040004C4 RID: 1220
		private new string a;

		// Token: 0x040004C5 RID: 1221
		private new string b;

		// Token: 0x040004C6 RID: 1222
		private new int b;

		// Token: 0x040004C7 RID: 1223
		private new CommandCollection a;

		// Token: 0x040004C8 RID: 1224
		private new SuperTipSettings a;

		// Token: 0x040004C9 RID: 1225
		private new bool a;

		// Token: 0x040004CA RID: 1226
		private new RibbonTab a;

		// Token: 0x040004CB RID: 1227
		private new bool b;

		// Token: 0x040004CC RID: 1228
		private bool c;

		// Token: 0x040004CD RID: 1229
		private string c;

		// Token: 0x040004CE RID: 1230
		private string d;

		// Token: 0x040004CF RID: 1231
		private new RibbonForegroundStyle a;

		// Token: 0x040004D0 RID: 1232
		private new SuperTipSettings b;

		// Token: 0x040004D1 RID: 1233
		private new static readonly object a = new object();
	}
}
