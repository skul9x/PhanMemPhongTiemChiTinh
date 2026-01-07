using System;
using System.ComponentModel;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000084 RID: 132
	[Designer(typeof(JNSCK))]
	public class ButtonGroup : CommandBase, JNSQ, JNSA
	{
		// Token: 0x06000BEC RID: 3052 RVA: 0x0005008F File Offset: 0x0004E28F
		public ButtonGroup()
		{
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00050097 File Offset: 0x0004E297
		public ButtonGroup(string key) : base(key)
		{
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x000500A0 File Offset: 0x0004E2A0
		void JNSQ.InsertCommand(int index, CommandBase command)
		{
			this.Commands.Insert(index, command);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x000500AF File Offset: 0x0004E2AF
		void JNSQ.RemoveCore(CommandBase command)
		{
			this.Commands.b(command);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x000500BD File Offset: 0x0004E2BD
		void JNSQ.CommandAdded(CommandBase command)
		{
			if (base.j() != null)
			{
				base.j().CommandAdded(command);
			}
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x000500D3 File Offset: 0x0004E2D3
		void JNSQ.CommandRemoved(CommandBase command)
		{
			if (base.j() != null)
			{
				base.j().CommandRemoved(command);
			}
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x000500E9 File Offset: 0x0004E2E9
		void JNSQ.CommandClicked(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandClicked(e);
			}
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x000500FF File Offset: 0x0004E2FF
		bool JNSQ.CommandDropDownClosing(DropDownClosingEventArgs e)
		{
			return base.j() != null && base.j().CommandDropDownClosing(e);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00050117 File Offset: 0x0004E317
		void JNSQ.CommandDropDownClosed(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandDropDownClosed(e);
			}
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x0005012D File Offset: 0x0004E32D
		void JNSQ.CommandDropDownOpened(CommandEventArgs e)
		{
			if (base.j() != null)
			{
				base.j().CommandDropDownOpened(e);
			}
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00050143 File Offset: 0x0004E343
		bool JNSQ.CommandDropDownOpening(CommandCancelEventArgs e)
		{
			return base.j() != null && base.j().CommandDropDownOpening(e);
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0005015B File Offset: 0x0004E35B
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

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x00050172 File Offset: 0x0004E372
		CommandType JNSQ.CommandType
		{
			get
			{
				return CommandType.ButtonGroup;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x00050175 File Offset: 0x0004E375
		CommandSizeStyle JNSQ.DefaultSizeStyle
		{
			get
			{
				return CommandSizeStyle.Small;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x00050178 File Offset: 0x0004E378
		bool JNSQ.IsEnabled
		{
			get
			{
				return this.IsEnabled;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x00050180 File Offset: 0x0004E380
		BoxStyle JNSQ.LayoutDirection
		{
			get
			{
				return BoxStyle.Horizontal;
			}
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00050183 File Offset: 0x0004E383
		void JNSQ.CommandDisposed(CommandEventArgs e)
		{
			if (this.Commands.Contains(e.Command))
			{
				this.Commands.Remove(e.Command);
			}
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x000501AC File Offset: 0x0004E3AC
		bool JNSQ.CanBeParentTo(CommandType commandType)
		{
			switch (commandType)
			{
			case CommandType.LargeButton:
			case CommandType.SmallButton:
			case CommandType.DropDownButton:
			case CommandType.ContainerControl:
				break;
			case CommandType.ButtonGroup:
				return false;
			default:
				if (commandType != CommandType.Gallery)
				{
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x000501E0 File Offset: 0x0004E3E0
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

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x0005027C File Offset: 0x0004E47C
		bool JNSA.HasKeyTip
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x0005027F File Offset: 0x0004E47F
		string JNSA.KeyTip
		{
			get
			{
				return global::a.a("");
			}
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0005028C File Offset: 0x0004E48C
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

		// Token: 0x06000C02 RID: 3074 RVA: 0x000502E2 File Offset: 0x0004E4E2
		internal override void InitializeFields()
		{
			base.InitializeFields();
			this.a = new CommandCollection(this, false);
			this.b = CommandMergeType.MergeItems;
			base.MergeType = this.b;
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0005030A File Offset: 0x0004E50A
		internal override void Serialize(JanusLayoutWriter writer)
		{
			base.Serialize(writer);
			if (this.a.Count > 0)
			{
				writer.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), this.a);
			}
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00050337 File Offset: 0x0004E537
		internal override void Deserialize(JanusLayoutReader reader)
		{
			base.Deserialize(reader);
			this.a(reader);
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000C05 RID: 3077 RVA: 0x00050347 File Offset: 0x0004E547
		internal override CommandType CommandType
		{
			get
			{
				return CommandType.ButtonGroup;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x0005034A File Offset: 0x0004E54A
		// (set) Token: 0x06000C07 RID: 3079 RVA: 0x00050352 File Offset: 0x0004E552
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

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000C08 RID: 3080 RVA: 0x00050361 File Offset: 0x0004E561
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public CommandCollection Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0005036C File Offset: 0x0004E56C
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

		// Token: 0x06000C0A RID: 3082 RVA: 0x000503E0 File Offset: 0x0004E5E0
		private new void a()
		{
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x000503E4 File Offset: 0x0004E5E4
		public override object Clone()
		{
			ButtonGroup buttonGroup = new ButtonGroup();
			buttonGroup.a = this.a.a(buttonGroup);
			buttonGroup.Enabled = this.Enabled;
			buttonGroup.Key = base.Key;
			buttonGroup.Tag = base.Tag;
			buttonGroup.Visible = base.Visible;
			buttonGroup.AllowAddToQuickAccessBar = base.AllowAddToQuickAccessBar;
			return buttonGroup;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00050448 File Offset: 0x0004E648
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

		// Token: 0x04000645 RID: 1605
		private new CommandCollection a;
	}
}
