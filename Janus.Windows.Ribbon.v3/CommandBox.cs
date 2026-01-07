using System;
using System.ComponentModel;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000085 RID: 133
	[Designer(typeof(JNSBP))]
	public class CommandBox : CommandBase, JNSQ, JNSA
	{
		// Token: 0x06000C0D RID: 3085 RVA: 0x000504A1 File Offset: 0x0004E6A1
		public CommandBox()
		{
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x000504A9 File Offset: 0x0004E6A9
		public CommandBox(string key, BoxStyle boxStyle) : base(key)
		{
			this.a = boxStyle;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x000504B9 File Offset: 0x0004E6B9
		void JNSQ.InsertCommand(int index, CommandBase command)
		{
			this.Commands.Insert(index, command);
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x000504C8 File Offset: 0x0004E6C8
		void JNSQ.RemoveCore(CommandBase command)
		{
			this.Commands.b(command);
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x000504D6 File Offset: 0x0004E6D6
		void JNSQ.CommandAdded(CommandBase command)
		{
			if (base.j() != null)
			{
				base.j().CommandAdded(command);
			}
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x000504EC File Offset: 0x0004E6EC
		void JNSQ.CommandRemoved(CommandBase command)
		{
			if (base.j() != null)
			{
				base.j().CommandRemoved(command);
			}
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00050502 File Offset: 0x0004E702
		void JNSQ.CommandClicked(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandClicked(e);
			}
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00050518 File Offset: 0x0004E718
		bool JNSQ.CommandDropDownClosing(DropDownClosingEventArgs e)
		{
			return base.j() != null && base.j().CommandDropDownClosing(e);
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00050530 File Offset: 0x0004E730
		void JNSQ.CommandDropDownClosed(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandDropDownClosed(e);
			}
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00050546 File Offset: 0x0004E746
		void JNSQ.CommandDropDownOpened(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandDropDownOpened(e);
			}
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0005055C File Offset: 0x0004E75C
		bool JNSQ.CommandDropDownOpening(CommandCancelEventArgs e)
		{
			return base.j() != null && base.j().CommandDropDownOpening(e);
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000C18 RID: 3096 RVA: 0x00050574 File Offset: 0x0004E774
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

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x0005058B File Offset: 0x0004E78B
		CommandType JNSQ.CommandType
		{
			get
			{
				return CommandType.Box;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x0005058E File Offset: 0x0004E78E
		CommandSizeStyle JNSQ.DefaultSizeStyle
		{
			get
			{
				return CommandSizeStyle.Large;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00050591 File Offset: 0x0004E791
		bool JNSQ.IsEnabled
		{
			get
			{
				return this.IsEnabled;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x00050599 File Offset: 0x0004E799
		BoxStyle JNSQ.LayoutDirection
		{
			get
			{
				return this.BoxStyle;
			}
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x000505A1 File Offset: 0x0004E7A1
		void JNSQ.CommandDisposed(CommandEventArgs e)
		{
			if (this.Commands.Contains(e.Command))
			{
				this.Commands.Remove(e.Command);
			}
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x000505C8 File Offset: 0x0004E7C8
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

		// Token: 0x06000C1F RID: 3103 RVA: 0x00050618 File Offset: 0x0004E818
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

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x000506B4 File Offset: 0x0004E8B4
		bool JNSA.HasKeyTip
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x000506B7 File Offset: 0x0004E8B7
		string JNSA.KeyTip
		{
			get
			{
				return global::a.a("");
			}
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x000506C4 File Offset: 0x0004E8C4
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

		// Token: 0x06000C23 RID: 3107 RVA: 0x0005071A File Offset: 0x0004E91A
		internal override void InitializeFields()
		{
			base.InitializeFields();
			this.a = new CommandCollection(this, false);
			this.a = BoxStyle.Vertical;
			this.a = 0;
			this.b = true;
			this.b = CommandMergeType.MergeItems;
			base.MergeType = this.b;
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x00050757 File Offset: 0x0004E957
		private new void a()
		{
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0005075C File Offset: 0x0004E95C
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

		// Token: 0x06000C26 RID: 3110 RVA: 0x000507D0 File Offset: 0x0004E9D0
		public override object Clone()
		{
			CommandBox commandBox = new CommandBox();
			commandBox.b = this.b;
			commandBox.a = this.a;
			commandBox.a = this.a;
			commandBox.a = this.a.a(commandBox);
			commandBox.Enabled = this.Enabled;
			commandBox.a = this.a;
			commandBox.Key = base.Key;
			commandBox.Tag = base.Tag;
			commandBox.Visible = base.Visible;
			commandBox.AllowAddToQuickAccessBar = base.AllowAddToQuickAccessBar;
			return commandBox;
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x00050862 File Offset: 0x0004EA62
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x0005086A File Offset: 0x0004EA6A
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

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x00050879 File Offset: 0x0004EA79
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x00050881 File Offset: 0x0004EA81
		[DefaultValue(BoxStyle.Vertical)]
		[Description("Specifies the orientation of the commands in a CommandBox.")]
		public BoxStyle BoxStyle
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
					base.a(global::a.a("ᒫᓘᓡᒼᓝᓢᓕᓎ"));
				}
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x000508A3 File Offset: 0x0004EAA3
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public CommandCollection Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x000508AB File Offset: 0x0004EAAB
		// (set) Token: 0x06000C2D RID: 3117 RVA: 0x000508B3 File Offset: 0x0004EAB3
		[Description("Specifies whether the items will be centered in the bounds of the CommandBox.")]
		[DefaultValue(false)]
		public bool CenterItems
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
					base.a(global::a.a("ᒬᓎᓗᓝᓎᓛᒲᓝᓎᓖᓜ"));
				}
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x000508D5 File Offset: 0x0004EAD5
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x000508DD File Offset: 0x0004EADD
		[DefaultValue(0)]
		[Description("Indicates the space between the items in the box")]
		public int ItemsSpace
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value < 0)
					{
						throw new ArgumentException(global::a.a("ᒲᓝᓎᓖᒼᓙᓊᓌᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓎᓚᓞᓊᓕᒉᓘᓛᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓗᒉᓣᓎᓛᓘ"));
					}
					this.a = value;
					base.a(global::a.a("ᒲᓝᓎᓖᓜᒼᓙᓊᓌᓎ"));
				}
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x00050913 File Offset: 0x0004EB13
		// (set) Token: 0x06000C31 RID: 3121 RVA: 0x0005091B File Offset: 0x0004EB1B
		[Description("Specifies whether the items in the box can change its SizeStyle and display properties to fit in the area of the Ribbon.")]
		[DefaultValue(true)]
		public bool AllowAutoSizeItems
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
					base.a(global::a.a("ᒪᓕᓕᓘᓠᒪᓞᓝᓘᒼᓒᓣᓎᒲᓝᓎᓖᓜ"));
				}
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x0005093D File Offset: 0x0004EB3D
		internal override CommandType CommandType
		{
			get
			{
				return CommandType.Box;
			}
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x00050940 File Offset: 0x0004EB40
		internal override void Serialize(JanusLayoutWriter writer)
		{
			base.Serialize(writer);
			if (!this.b)
			{
				writer.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒪᓞᓝᓘᒼᓒᓣᓎᒲᓝᓎᓖᓜ"), this.b);
			}
			if (this.a != BoxStyle.Vertical)
			{
				writer.AddValue(global::a.a("ᒫᓘᓡᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a)
			{
				writer.AddValue(global::a.a("ᒬᓎᓗᓝᓎᓛᒲᓝᓎᓖᓜ"), this.a);
			}
			if (this.a != null && this.a.Count > 0)
			{
				writer.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), this.a);
			}
			if (this.a != 0)
			{
				writer.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒼᓙᓊᓌᓎ"), this.a);
			}
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00050A0C File Offset: 0x0004EC0C
		internal override void Deserialize(JanusLayoutReader reader)
		{
			base.Deserialize(reader);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒪᓞᓝᓘᒼᓒᓣᓎᒲᓝᓎᓖᓜ"), typeof(bool), true);
			this.a = (BoxStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓘᓡᒼᓝᓢᓕᓎ"), typeof(BoxStyle), BoxStyle.Vertical);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓎᓗᓝᓎᓛᒲᓝᓎᓖᓜ"), typeof(bool), false);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓝᓎᓖᓜᒼᓙᓊᓌᓎ"), typeof(int), 0);
			this.a(reader);
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00050AD4 File Offset: 0x0004ECD4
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

		// Token: 0x04000646 RID: 1606
		private new CommandCollection a;

		// Token: 0x04000647 RID: 1607
		private new bool a;

		// Token: 0x04000648 RID: 1608
		private new int a;

		// Token: 0x04000649 RID: 1609
		private new BoxStyle a;

		// Token: 0x0400064A RID: 1610
		private new bool b;
	}
}
