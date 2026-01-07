using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200000B RID: 11
	[Designer(typeof(JNSY))]
	[DesignTimeVisible(false)]
	[ToolboxItem(false)]
	public class RibbonTab : Component, JNSQ, JNSB, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000345 RID: 837 RVA: 0x00010535 File Offset: 0x0000E735
		public RibbonTab()
		{
			this.n();
			this.g();
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00010550 File Offset: 0x0000E750
		public RibbonTab(string text) : this()
		{
			this.a = text;
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0001055F File Offset: 0x0000E75F
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00010567 File Offset: 0x0000E767
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0001056A File Offset: 0x0000E76A
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00010570 File Offset: 0x0000E770
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.e = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
			this.c = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), typeof(bool), true);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), true);
			PropertyValue propertyValue = reader[global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.c();
			}
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.d = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), null);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), null);
			this.b = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢᒽᓒᓙ"), typeof(string), global::a.a(""));
			this.d = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓎᓛᓐᓎᒸᓛᓍᓎᓛ"), typeof(int), -1);
			this.a = (CommandMergeType)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓎᓛᓐᓎᒽᓢᓙᓎ"), typeof(CommandMergeType), CommandMergeType.MergeItems);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			string text = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 != null)
				{
					try
					{
						Type type = Type.GetType(text2);
						if (type != null)
						{
							this.a = PropertyValue.ConvertValue(text, type);
						}
						else
						{
							this.a = text;
						}
						goto IL_2D8;
					}
					catch
					{
						this.a = text;
						goto IL_2D8;
					}
				}
				this.a = text;
			}
			else
			{
				this.a = null;
			}
			IL_2D8:
			this.a(reader);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0001086C File Offset: 0x0000EA6C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter writer)
		{
			if (!this.c)
			{
				writer.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), this.c);
			}
			if (!this.b)
			{
				writer.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.b);
			}
			if (this.a.a())
			{
				writer.AddValue(global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a.Count > 0)
			{
				writer.AddValue(global::a.a("ᒰᓛᓘᓞᓙᓜ"), this.a);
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
			if (this.d != null)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.d);
			}
			if (this.c != null)
			{
				writer.AddValue(global::a.a("ᒴᓎᓢ"), this.c);
			}
			if (this.b.Length > 0)
			{
				writer.AddValue(global::a.a("ᒴᓎᓢᒽᓒᓙ"), this.b);
			}
			if (this.a != CommandMergeType.MergeItems)
			{
				writer.AddValue(global::a.a("ᒶᓎᓛᓐᓎᒽᓢᓙᓎ"), this.a);
			}
			if (this.d != -1)
			{
				writer.AddValue(global::a.a("ᒶᓎᓛᓐᓎᒸᓛᓍᓎᓛ"), this.d);
			}
			if (this.e != null && this.e.Length > 0)
			{
				writer.AddValue(global::a.a("ᒷᓊᓖᓎ"), this.Name);
			}
			if (this.a != null)
			{
				if (this.a.GetType() != typeof(string))
				{
					writer.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				writer.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
			if (this.a.Length > 0)
			{
				writer.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.a);
			}
			if (!this.a)
			{
				writer.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.a);
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00010AD6 File Offset: 0x0000ECD6
		void JNSQ.InsertCommand(int index, CommandBase command)
		{
			if (command is RibbonGroup)
			{
				this.Groups.Insert(index, command as RibbonGroup);
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00010AF2 File Offset: 0x0000ECF2
		void JNSQ.RemoveCore(CommandBase command)
		{
			this.Groups.a(command);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00010B00 File Offset: 0x0000ED00
		void JNSQ.CommandAdded(CommandBase command)
		{
			if (this.Ribbon != null)
			{
				((JNSQ)this.Ribbon).CommandAdded(command);
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00010B16 File Offset: 0x0000ED16
		void JNSQ.CommandRemoved(CommandBase command)
		{
			if (this.Ribbon != null)
			{
				((JNSQ)this.Ribbon).CommandRemoved(command);
			}
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00010B2C File Offset: 0x0000ED2C
		void JNSQ.CommandClicked(CommandEventArgs e)
		{
			if (this.Ribbon != null)
			{
				((JNSQ)this.Ribbon).CommandClicked(e);
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00010B42 File Offset: 0x0000ED42
		bool JNSQ.CommandDropDownClosing(DropDownClosingEventArgs e)
		{
			return this.Ribbon != null && ((JNSQ)this.Ribbon).CommandDropDownClosing(e);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00010B5A File Offset: 0x0000ED5A
		void JNSQ.CommandDropDownClosed(CommandEventArgs e)
		{
			if (this.Ribbon != null)
			{
				((JNSQ)this.Ribbon).CommandDropDownClosed(e);
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00010B70 File Offset: 0x0000ED70
		void JNSQ.CommandDropDownOpened(CommandEventArgs e)
		{
			if (this.Ribbon != null)
			{
				((JNSQ)this.Ribbon).CommandDropDownOpened(e);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00010B86 File Offset: 0x0000ED86
		bool JNSQ.CommandDropDownOpening(CommandCancelEventArgs e)
		{
			return this.Ribbon != null && ((JNSQ)this.Ribbon).CommandDropDownOpening(e);
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000355 RID: 853 RVA: 0x00010B9E File Offset: 0x0000ED9E
		Ribbon JNSQ.Ribbon
		{
			get
			{
				return this.Ribbon;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00010BA6 File Offset: 0x0000EDA6
		CommandType JNSQ.CommandType
		{
			get
			{
				return CommandType.RibbonTab;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000357 RID: 855 RVA: 0x00010BA9 File Offset: 0x0000EDA9
		CommandSizeStyle JNSQ.DefaultSizeStyle
		{
			get
			{
				return CommandSizeStyle.Small;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00010BAC File Offset: 0x0000EDAC
		bool JNSQ.IsEnabled
		{
			get
			{
				return this.f();
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00010BB4 File Offset: 0x0000EDB4
		BoxStyle JNSQ.LayoutDirection
		{
			get
			{
				return BoxStyle.Horizontal;
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00010BB7 File Offset: 0x0000EDB7
		void JNSQ.CommandDisposed(CommandEventArgs e)
		{
			if (this.Groups.Contains(e.Command as RibbonGroup))
			{
				this.Groups.Remove(e.Command as RibbonGroup);
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00010BE7 File Offset: 0x0000EDE7
		bool JNSQ.CanBeParentTo(CommandType commandType)
		{
			return commandType == CommandType.RibbonGroup;
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00010BF1 File Offset: 0x0000EDF1
		CommandCollection JNSQ.Commands
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00010BF4 File Offset: 0x0000EDF4
		void JNSQ.CommandCheckedChanged(CommandEventArgs e)
		{
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00010BF6 File Offset: 0x0000EDF6
		[Browsable(false)]
		public Rectangle Bounds
		{
			get
			{
				if (this.Ribbon != null)
				{
					return this.Ribbon.a(this);
				}
				return Rectangle.Empty;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00010C12 File Offset: 0x0000EE12
		// (set) Token: 0x06000360 RID: 864 RVA: 0x00010C1A File Offset: 0x0000EE1A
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
				this.b = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00010C36 File Offset: 0x0000EE36
		// (set) Token: 0x06000362 RID: 866 RVA: 0x00010C3E File Offset: 0x0000EE3E
		[Description("Represents the text displayed on the tab.")]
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
					this.c(false);
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00010C6F File Offset: 0x0000EE6F
		// (set) Token: 0x06000364 RID: 868 RVA: 0x00010C77 File Offset: 0x0000EE77
		[Localizable(true)]
		[Description("Reppresents the image displayed on the tab.")]
		[DefaultValue(null)]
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
					this.c(false);
				}
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00010C90 File Offset: 0x0000EE90
		// (set) Token: 0x06000366 RID: 870 RVA: 0x00010C98 File Offset: 0x0000EE98
		[Description("Reppresents the icon displayed on the tab.")]
		[DefaultValue(null)]
		[Localizable(true)]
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
					this.c(false);
				}
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000367 RID: 871 RVA: 0x00010CB1 File Offset: 0x0000EEB1
		// (set) Token: 0x06000368 RID: 872 RVA: 0x00010CB9 File Offset: 0x0000EEB9
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageIndexConverter))]
		[Localizable(true)]
		[DefaultValue(-1)]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Description("Represents the image list index value of the image displayed on the tab.")]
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
					this.c(false);
				}
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000369 RID: 873 RVA: 0x00010CD2 File Offset: 0x0000EED2
		// (set) Token: 0x0600036A RID: 874 RVA: 0x00010CDA File Offset: 0x0000EEDA
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[Description("Represents the key accessor for the image in the ImageList displayed on the tab.")]
		[Localizable(true)]
		[DefaultValue(null)]
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageKeyConverter))]
		public string ImageKey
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
					this.c(false);
				}
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00010CF8 File Offset: 0x0000EEF8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public RibbonGroupCollection Groups
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00010D00 File Offset: 0x0000EF00
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object that holds the the color and FontStyle used to draw the tab´s text.")]
		public RibbonForegroundStyle ForegroundStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600036D RID: 877 RVA: 0x00010D08 File Offset: 0x0000EF08
		// (set) Token: 0x0600036E RID: 878 RVA: 0x00010D10 File Offset: 0x0000EF10
		[Browsable(false)]
		public bool Selected
		{
			get
			{
				return this.e();
			}
			set
			{
				if (this.Ribbon != null)
				{
					this.Ribbon.SelectedTab = this;
				}
				if (this.a != null && this.a.Tabs.Contains(this))
				{
					this.a.SelectedTab = this;
				}
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00010D4D File Offset: 0x0000EF4D
		// (set) Token: 0x06000370 RID: 880 RVA: 0x00010D55 File Offset: 0x0000EF55
		[DefaultValue(null)]
		[Browsable(false)]
		public object Tag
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

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00010D5E File Offset: 0x0000EF5E
		// (set) Token: 0x06000372 RID: 882 RVA: 0x00010D70 File Offset: 0x0000EF70
		[Description("Indicates whether the tab is visible or hidded.")]
		[DefaultValue(true)]
		public bool Visible
		{
			get
			{
				return !this.e && this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.c(true);
				}
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00010D89 File Offset: 0x0000EF89
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00010D91 File Offset: 0x0000EF91
		[DefaultValue(true)]
		[Description("Indicates whether the tab is enabled.")]
		public bool Enabled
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
					this.i();
				}
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00010DA9 File Offset: 0x0000EFA9
		// (set) Token: 0x06000376 RID: 886 RVA: 0x00010DB1 File Offset: 0x0000EFB1
		[DefaultValue("")]
		[Description("Represents the key used to identify an object in a collection")]
		public string Key
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value != null && value.Length <= 0)
				{
					throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒴᓎᓢᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓋᓕᓊᓗᓔᒗ"));
				}
				this.c = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00010DD6 File Offset: 0x0000EFD6
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00010DDE File Offset: 0x0000EFDE
		[DefaultValue(-1)]
		[Localizable(true)]
		[Description("Determines the relative position of the Tab when the Ribbon is merged.")]
		public int MergeOrder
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

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00010DE7 File Offset: 0x0000EFE7
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00010DEF File Offset: 0x0000EFEF
		[Description("Determines how the tab is handled when merging the Ribbon control")]
		[DefaultValue(CommandMergeType.MergeItems)]
		public CommandMergeType MergeType
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CommandMergeType), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00010E1E File Offset: 0x0000F01E
		internal bool a()
		{
			return this.d;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00010E26 File Offset: 0x0000F026
		internal void a(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00010E2F File Offset: 0x0000F02F
		internal void a(Ribbon A_1, bool A_2)
		{
			if (this.d != A_2)
			{
				if (!A_2)
				{
					if (this.b != A_1)
					{
						return;
					}
				}
				else
				{
					this.b = A_1;
				}
				this.d = A_2;
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00010E55 File Offset: 0x0000F055
		internal int b()
		{
			return this.b;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00010E5D File Offset: 0x0000F05D
		internal void a(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00010E66 File Offset: 0x0000F066
		internal int c()
		{
			return this.c;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00010E6E File Offset: 0x0000F06E
		internal void b(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00010E77 File Offset: 0x0000F077
		internal JNSAD d()
		{
			return this.a;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00010E7F File Offset: 0x0000F07F
		internal void a(JNSAD A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00010E88 File Offset: 0x0000F088
		internal bool e()
		{
			return this.f;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00010E90 File Offset: 0x0000F090
		internal void b(bool A_1)
		{
			this.f = A_1;
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00010E99 File Offset: 0x0000F099
		[Browsable(false)]
		public Ribbon Ribbon
		{
			get
			{
				if (this.d() != null)
				{
					return this.d().Ribbon;
				}
				return null;
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00010EB0 File Offset: 0x0000F0B0
		internal bool f()
		{
			return this.Enabled && (this.d() == null || this.d().IsEnabled);
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00010ED1 File Offset: 0x0000F0D1
		// (set) Token: 0x06000389 RID: 905 RVA: 0x00010ED9 File Offset: 0x0000F0D9
		[DefaultValue(true)]
		[Description("Specifies whether the RibbonTab should be merged when the its parent Ribbon gets merged.")]
		public bool AllowMerge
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

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00010EE2 File Offset: 0x0000F0E2
		// (set) Token: 0x0600038B RID: 907 RVA: 0x00010EEA File Offset: 0x0000F0EA
		[Browsable(false)]
		[DefaultValue("")]
		public string Name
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
				}
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00010F01 File Offset: 0x0000F101
		void JNSB.Invalidate()
		{
			if (this.Ribbon != null)
			{
				this.Ribbon.Invalidate();
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00010F18 File Offset: 0x0000F118
		private void g()
		{
			this.a = new RibbonGroupCollection(this);
			this.c = global::a.a("");
			this.b = global::a.a("");
			this.a = global::a.a("");
			this.a = true;
			this.b = true;
			this.a = -1;
			this.c = true;
			this.d = -1;
			this.b = -1;
			this.c = -1;
			this.a = CommandMergeType.MergeItems;
			this.a = new RibbonForegroundStyle(this);
			this.e = 0;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00010FAC File Offset: 0x0000F1AC
		internal void h()
		{
			if (this.Site != null && this.Site.Name != null)
			{
				this.Name = this.Site.Name;
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00010FD4 File Offset: 0x0000F1D4
		private void a(JanusLayoutReader A_1)
		{
			PropertyValue propertyValue = A_1[global::a.a("ᒰᓛᓘᓞᓙᓜ")];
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

		// Token: 0x06000390 RID: 912 RVA: 0x00011030 File Offset: 0x0000F230
		internal bool a(Shortcut A_1)
		{
			if (!this.Visible || !this.Enabled)
			{
				return false;
			}
			foreach (object obj in this.a)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)obj;
				if (ribbonGroup.SearchShortcut(A_1))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x000110A4 File Offset: 0x0000F2A4
		internal void c(bool A_1)
		{
			if (this.Ribbon != null)
			{
				this.Ribbon.f(A_1);
			}
			if (this.a != null)
			{
				this.a.f(A_1);
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000110CE File Offset: 0x0000F2CE
		internal void i()
		{
			if (this.Ribbon != null)
			{
				this.Ribbon.Invalidate(true);
			}
			if (this.a != null)
			{
				this.a.Invalidate(true);
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x000110F8 File Offset: 0x0000F2F8
		public RibbonTab Clone()
		{
			RibbonTab ribbonTab = new RibbonTab();
			ribbonTab.b = this.b;
			ribbonTab.a = this.a.a(ribbonTab);
			ribbonTab.a = this.a;
			ribbonTab.a = this.a;
			ribbonTab.a = this.a;
			ribbonTab.c = this.c;
			ribbonTab.b = this.b;
			ribbonTab.a = this.a;
			ribbonTab.a = this.a;
			ribbonTab.a = this.a;
			ribbonTab.a = this.a.a(ribbonTab);
			return ribbonTab;
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000394 RID: 916 RVA: 0x0001119C File Offset: 0x0000F39C
		// (set) Token: 0x06000395 RID: 917 RVA: 0x000111A4 File Offset: 0x0000F3A4
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
				this.l();
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x000111B4 File Offset: 0x0000F3B4
		internal bool j()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) == InheritanceAttribute.NotInherited;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x000111F8 File Offset: 0x0000F3F8
		internal bool k()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) != InheritanceAttribute.InheritedReadOnly;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0001123C File Offset: 0x0000F43C
		private void l()
		{
			if (this.Site != null)
			{
				if (this.c == null)
				{
					this.c = this.Site.Name;
				}
				if (base.Site.Name != null)
				{
					this.Name = base.Site.Name;
				}
			}
			if (this.Site != null)
			{
				if (this.c == null)
				{
					this.c = this.Site.Name;
				}
				if (base.Site.Name != null)
				{
					this.Name = base.Site.Name;
				}
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x000112C7 File Offset: 0x0000F4C7
		internal bool m()
		{
			return this.e;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x000112CF File Offset: 0x0000F4CF
		internal void d(bool A_1)
		{
			this.e = A_1;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x000112D8 File Offset: 0x0000F4D8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			if (disposing)
			{
				if (this.d() != null)
				{
					this.d().TabDisposed(this);
				}
				foreach (object obj in this.Groups)
				{
					RibbonGroup ribbonGroup = (RibbonGroup)obj;
					ribbonGroup.a(null);
					ribbonGroup.Dispose();
				}
				this.a = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00011374 File Offset: 0x0000F574
		private void n()
		{
			this.a = new Container();
		}

		// Token: 0x040000F4 RID: 244
		private string a;

		// Token: 0x040000F5 RID: 245
		private string b;

		// Token: 0x040000F6 RID: 246
		private string c;

		// Token: 0x040000F7 RID: 247
		private Image a;

		// Token: 0x040000F8 RID: 248
		private Icon a;

		// Token: 0x040000F9 RID: 249
		private int a;

		// Token: 0x040000FA RID: 250
		private RibbonGroupCollection a;

		// Token: 0x040000FB RID: 251
		private bool a;

		// Token: 0x040000FC RID: 252
		private bool b;

		// Token: 0x040000FD RID: 253
		private object a;

		// Token: 0x040000FE RID: 254
		private JNSAD a;

		// Token: 0x040000FF RID: 255
		private int b;

		// Token: 0x04000100 RID: 256
		private int c;

		// Token: 0x04000101 RID: 257
		private bool c;

		// Token: 0x04000102 RID: 258
		private int d = -1;

		// Token: 0x04000103 RID: 259
		private CommandMergeType a;

		// Token: 0x04000104 RID: 260
		private bool d;

		// Token: 0x04000105 RID: 261
		private bool e;

		// Token: 0x04000106 RID: 262
		internal RibbonTab a;

		// Token: 0x04000107 RID: 263
		private string d;

		// Token: 0x04000108 RID: 264
		private RibbonForegroundStyle a;

		// Token: 0x04000109 RID: 265
		private string e;

		// Token: 0x0400010A RID: 266
		internal int e;

		// Token: 0x0400010B RID: 267
		private bool f;

		// Token: 0x0400010C RID: 268
		internal Ribbon a;

		// Token: 0x0400010D RID: 269
		internal Ribbon b;

		// Token: 0x0400010E RID: 270
		private IContainer a;
	}
}
