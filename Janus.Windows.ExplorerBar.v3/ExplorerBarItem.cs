using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.ExplorerBar.Design;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000016 RID: 22
	[TypeConverter(typeof(ExplorerBarItemConverter))]
	[DefaultProperty("Text")]
	public class ExplorerBarItem : JNSA, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002DF RID: 735 RVA: 0x00013F9F File Offset: 0x0001219F
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00013FA7 File Offset: 0x000121A7
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x00013FAA File Offset: 0x000121AA
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00013FB0 File Offset: 0x000121B0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒬᓞᓛᓜᓘᓛ"), this.a);
			}
			if (!this.d)
			{
				info.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.d);
			}
			if (this.b != -1)
			{
				info.AddValue(global::a.a("ᒱᓎᓒᓐᓑᓝ"), this.b);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓌᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.a != Alignment.Near)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.a != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.n != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒲᓗᓍᓎᓡ"), this.n);
			}
			if (this.e.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒴᓎᓢ"), this.e);
			}
			if (this.p != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒲᓗᓍᓎᓡ"), this.p);
			}
			if (this.g.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒴᓎᓢ"), this.g);
			}
			if (this.q != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.q);
			}
			if (this.h.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.h);
			}
			if (this.o != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓍᓎᓡ"), this.o);
			}
			if (this.f.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒼᓎᓕᓎᓌᓝᓎᓍᒴᓎᓢ"), this.f);
			}
			if (this.a != ItemType.LinkButton)
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᒽᓢᓙᓎ"), this.a);
			}
			if (!this.b)
			{
				info.AddValue(global::a.a("ᓀᓘᓛᓍᓀᓛᓊᓙ"), this.b);
			}
			if (this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.a != Shortcut.None)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓛᓝᓌᓞᓝ"), this.a);
			}
			if (this.f)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛ"), this.f);
			}
			if (this.m >= 0)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒱᓎᓒᓐᓑᓝ"), this.m);
			}
			if (this.a != null)
			{
				if (this.a.GetType() != typeof(string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				if (this.a.GetType().IsEnum)
				{
					int num = (int)this.a;
					info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
				}
				else
				{
					if (this.a.GetType() != typeof(string))
					{
						info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
					}
					info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
				}
			}
			if (this.b != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓊᓐᒼᓝᓛᓒᓗᓐ"), this.b);
			}
			if (this.c != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.c);
			}
			if (this.b != Alignment.Near)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.b);
			}
			if (this.d != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), this.d);
			}
			if (!this.e)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.e);
			}
			if (this.a != 0)
			{
				info.AddValue(global::a.a("ᒲᓗᓍᓎᓗᓝ"), this.a);
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0001445C File Offset: 0x0001265C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (Cursor)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓞᓛᓜᓘᓛ"), typeof(Cursor), null);
			this.d = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), true);
			this.b = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓒᓐᓑᓝ"), typeof(int), -1);
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓗᓍᓎᓗᓝ"), typeof(int), 0);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (Alignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(Alignment), Alignment.Near);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.n = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.e = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.o = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.f = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒼᓎᓕᓎᓌᓝᓎᓍᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.p = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.g = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.q = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.h = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (ItemType)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓝᓎᓖᒽᓢᓙᓎ"), typeof(ItemType), ItemType.LinkButton);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓘᓛᓍᓀᓛᓊᓙ"), typeof(bool), true);
			this.a = (Shortcut)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓑᓘᓛᓝᓌᓞᓝ"), typeof(Shortcut), Shortcut.None);
			this.a.Reset();
			info.DeserializeObject(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			PropertyValue propertyValue = info[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a.FormatStyle);
			}
			this.m = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒱᓎᓒᓐᓑᓝ"), typeof(int), -1);
			this.Container = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛ"), typeof(bool), false);
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 != null)
				{
					try
					{
						Type type = Type.GetType(text2);
						this.a = PropertyValue.ConvertValue(text, type);
						goto IL_44B;
					}
					catch
					{
						this.a = text;
						goto IL_44B;
					}
				}
				this.a = text;
			}
			else
			{
				this.a = null;
			}
			IL_44B:
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒼᓝᓛᓒᓗᓐ"), typeof(string), global::a.a(""));
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.b = (Alignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(Alignment), Alignment.Near);
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.e = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000149A8 File Offset: 0x00012BA8
		public ExplorerBarItem() : this(global::a.a(""))
		{
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000149BA File Offset: 0x00012BBA
		public ExplorerBarItem(string text) : this(text, -1)
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x000149C4 File Offset: 0x00012BC4
		public ExplorerBarItem(string text, ItemType itemType)
		{
			this.a = string.Empty;
			this.b = -1;
			this.b = global::a.a("");
			this.c = string.Empty;
			this.b = true;
			this.c = true;
			this.d = global::a.a("");
			this.d = true;
			this.e = true;
			this.a = Rectangle.Empty;
			this.b = Rectangle.Empty;
			this.m = -1;
			this.n = -1;
			this.e = global::a.a("");
			this.o = -1;
			this.f = global::a.a("");
			this.p = -1;
			this.g = global::a.a("");
			this.q = -1;
			this.h = global::a.a("");
			base..ctor();
			this.c = text;
			this.a = itemType;
			this.a = new ExplorerBarStateStyles(this, this.FormatStyle, null, null);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00014ACC File Offset: 0x00012CCC
		public ExplorerBarItem(string text, int imageIndex)
		{
			this.a = string.Empty;
			this.b = -1;
			this.b = global::a.a("");
			this.c = string.Empty;
			this.b = true;
			this.c = true;
			this.d = global::a.a("");
			this.d = true;
			this.e = true;
			this.a = Rectangle.Empty;
			this.b = Rectangle.Empty;
			this.m = -1;
			this.n = -1;
			this.e = global::a.a("");
			this.o = -1;
			this.f = global::a.a("");
			this.p = -1;
			this.g = global::a.a("");
			this.q = -1;
			this.h = global::a.a("");
			base..ctor();
			this.c = text;
			this.b = Alignment.Near;
			this.q = imageIndex;
			this.a = new ExplorerBarStateStyles(this, this.FormatStyle, null, null);
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00014BDA File Offset: 0x00012DDA
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x00014BE2 File Offset: 0x00012DE2
		[DefaultValue("")]
		[Description("A string that uniquely identifies this ExplorerBarItem in a collection.")]
		public string Key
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

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00014BEB File Offset: 0x00012DEB
		// (set) Token: 0x060002EB RID: 747 RVA: 0x00014BF3 File Offset: 0x00012DF3
		[DefaultValue(Shortcut.None)]
		[Description("Represents the shortcut key associated with the item. ")]
		public Shortcut Shortcut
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00014BFC File Offset: 0x00012DFC
		// (set) Token: 0x060002ED RID: 749 RVA: 0x00014C04 File Offset: 0x00012E04
		[DefaultValue(false)]
		public bool Selected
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
					if (this.ExplorerBar != null)
					{
						if (value)
						{
							this.ExplorerBar.SelectedItem = this;
							return;
						}
						this.ExplorerBar.SelectedItem = null;
					}
				}
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002EE RID: 750 RVA: 0x00014C3A File Offset: 0x00012E3A
		// (set) Token: 0x060002EF RID: 751 RVA: 0x00014C42 File Offset: 0x00012E42
		[DefaultValue(0)]
		[Description("Indicates the distance to indent the item")]
		public int Indent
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

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00014C5A File Offset: 0x00012E5A
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x00014C62 File Offset: 0x00012E62
		[Localizable(true)]
		[DefaultValue(-1)]
		[Description("The height of the ExplorerBarItem in pixels.")]
		public int Height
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
					this.e();
				}
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00014C7A File Offset: 0x00012E7A
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x00014C82 File Offset: 0x00012E82
		[DefaultValue(null)]
		[Description("The cursor that is displayed when the mouse pointer is over the item.")]
		[Localizable(true)]
		public Cursor Cursor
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

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00014C8B File Offset: 0x00012E8B
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x00014C93 File Offset: 0x00012E93
		[Browsable(false)]
		[DefaultValue(null)]
		[Description("Contains data to associate with the ExplorerBarItem.")]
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

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00014C9C File Offset: 0x00012E9C
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x00014CA4 File Offset: 0x00012EA4
		[Description("Contains data to associate with the ExplorerBarItem.")]
		[DefaultValue("")]
		public string TagString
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

		// Token: 0x060002F8 RID: 760 RVA: 0x00014CB0 File Offset: 0x00012EB0
		internal ExplorerBarItem a()
		{
			ExplorerBarItem explorerBarItem = (ExplorerBarItem)base.MemberwiseClone();
			explorerBarItem.a = null;
			return explorerBarItem;
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x00014CD1 File Offset: 0x00012ED1
		// (set) Token: 0x060002FA RID: 762 RVA: 0x00014CD9 File Offset: 0x00012ED9
		[DefaultValue(null)]
		[Description("The icon that is displayed on the ExplorerBarItem.")]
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
					this.e();
				}
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002FB RID: 763 RVA: 0x00014CF1 File Offset: 0x00012EF1
		// (set) Token: 0x060002FC RID: 764 RVA: 0x00014CF9 File Offset: 0x00012EF9
		[DefaultValue("")]
		[Description("The text displayed on the ExplorerBarItem.")]
		[Localizable(true)]
		public string Text
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value != this.c)
				{
					this.c = value;
					this.e();
				}
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002FD RID: 765 RVA: 0x00014D16 File Offset: 0x00012F16
		// (set) Token: 0x060002FE RID: 766 RVA: 0x00014D1E File Offset: 0x00012F1E
		[Description("Indicates whether the item automatically wraps words to the beginning of the next line when necessary.")]
		[DefaultValue(true)]
		public bool WordWrap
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
					this.d();
				}
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00014D36 File Offset: 0x00012F36
		internal bool a()
		{
			return this.c;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00014D3E File Offset: 0x00012F3E
		internal void a(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00014D47 File Offset: 0x00012F47
		// (set) Token: 0x06000302 RID: 770 RVA: 0x00014D4F File Offset: 0x00012F4F
		[DefaultValue("")]
		[Description("The text that appears as a ToolTip for the ExplorerBarItem.")]
		[Localizable(true)]
		public string ToolTipText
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

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000303 RID: 771 RVA: 0x00014D66 File Offset: 0x00012F66
		[Description("Gets the position of the ExplorerBarItem in the ExplorerBarItemCollection.")]
		[Browsable(false)]
		public int Index
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00014D6E File Offset: 0x00012F6E
		// (set) Token: 0x06000305 RID: 773 RVA: 0x00014D76 File Offset: 0x00012F76
		[Description("Indicates whether the ExplorerBarItem is enabled.")]
		[DefaultValue(true)]
		[Localizable(true)]
		public bool Enabled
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
					if (this.a != null)
					{
						this.a.Enabled = value;
					}
					this.d();
				}
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00014DA2 File Offset: 0x00012FA2
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00014DAA File Offset: 0x00012FAA
		[Description("Indicates whether the ExplorerBarItem is visible.")]
		[DefaultValue(true)]
		[Localizable(true)]
		public bool Visible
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
					this.e();
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00014DC2 File Offset: 0x00012FC2
		// (set) Token: 0x06000309 RID: 777 RVA: 0x00014DCA File Offset: 0x00012FCA
		[DefaultValue(Alignment.Near)]
		[Localizable(true)]
		[Description("The alignment of the image in the ExplorerBarItem.")]
		public Alignment ImageAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Alignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.d();
				}
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00014DFF File Offset: 0x00012FFF
		// (set) Token: 0x0600030B RID: 779 RVA: 0x00014E07 File Offset: 0x00013007
		[Description("The alignment of the text in the ExplorerBarItem.")]
		[Localizable(true)]
		[DefaultValue(Alignment.Near)]
		public Alignment TextAlignment
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Alignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.b != value)
				{
					this.b = value;
					this.d();
				}
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00014E3C File Offset: 0x0001303C
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00014E44 File Offset: 0x00013044
		internal void a(Rectangle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00014E61 File Offset: 0x00013061
		private void a()
		{
			this.d = this.a.Left;
			this.e = this.a.Top;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00014E85 File Offset: 0x00013085
		internal int a()
		{
			return this.d;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00014E8D File Offset: 0x0001308D
		internal void a(int A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.a.X = this.d;
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00014EB0 File Offset: 0x000130B0
		internal int b()
		{
			return this.e;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00014EB8 File Offset: 0x000130B8
		internal void b(int A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.a.Y = this.e;
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00014EDB File Offset: 0x000130DB
		internal Rectangle b()
		{
			return this.b;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00014EE3 File Offset: 0x000130E3
		internal void b(Rectangle A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.b();
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00014F00 File Offset: 0x00013100
		private void b()
		{
			this.f = this.b.X;
			this.g = this.b.Y;
			this.h = this.b.Width;
			this.i = this.b.Height;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00014F51 File Offset: 0x00013151
		internal int c()
		{
			return this.f;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00014F59 File Offset: 0x00013159
		internal void c(int A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				this.b.X = this.f;
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00014F7C File Offset: 0x0001317C
		internal int d()
		{
			return this.g;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00014F84 File Offset: 0x00013184
		internal void d(int A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				this.b.Y = this.g;
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00014FA7 File Offset: 0x000131A7
		internal int e()
		{
			return this.h;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00014FAF File Offset: 0x000131AF
		internal void e(int A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
				this.b.Width = this.h;
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00014FD2 File Offset: 0x000131D2
		internal int f()
		{
			return this.i;
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00014FDA File Offset: 0x000131DA
		internal void f(int A_1)
		{
			if (this.i != A_1)
			{
				this.i = A_1;
				this.b.Height = this.i;
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00014FFD File Offset: 0x000131FD
		internal Rectangle c()
		{
			return this.c;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00015008 File Offset: 0x00013208
		internal void c(Rectangle A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				if (this.a != null)
				{
					Rectangle bounds = A_1;
					if (this.ExplorerBar != null && this.ExplorerBar.d(this.Group))
					{
						bounds.X++;
						bounds.Width -= 2;
					}
					if (!A_1.IsEmpty)
					{
						this.a.Bounds = bounds;
					}
				}
				this.c();
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00015088 File Offset: 0x00013288
		[Browsable(false)]
		public Rectangle Bounds
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00015090 File Offset: 0x00013290
		private void c()
		{
			this.j = this.c.X;
			this.k = this.c.Y;
			this.l = this.c.Width;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x000150C5 File Offset: 0x000132C5
		internal int g()
		{
			return this.j;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x000150CD File Offset: 0x000132CD
		internal void g(int A_1)
		{
			if (this.j != A_1)
			{
				this.j = A_1;
				this.c.X = this.j;
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x000150F0 File Offset: 0x000132F0
		internal int h()
		{
			return this.k;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000150F8 File Offset: 0x000132F8
		internal void h(int A_1)
		{
			if (this.k != A_1)
			{
				this.k = A_1;
				this.c.Y = this.k;
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0001511B File Offset: 0x0001331B
		internal int i()
		{
			return this.l;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00015123 File Offset: 0x00013323
		internal void i(int A_1)
		{
			if (this.l != A_1)
			{
				this.l = A_1;
				this.c.Width = this.l;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00015146 File Offset: 0x00013346
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00015150 File Offset: 0x00013350
		[DefaultValue(null)]
		[Description("The ExplorerBarContainerControl associated to the item acting as container for other controls.")]
		public ExplorerBarContainerControl ContainerControl
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					if (this.f && value == null)
					{
						this.Container = false;
					}
					this.a = value;
					if (this.a != null && this.a != null)
					{
						this.a.b = this.ExplorerBar;
					}
					if (this.a != null)
					{
						this.a.d = this;
					}
					this.e();
				}
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600032A RID: 810 RVA: 0x000151BA File Offset: 0x000133BA
		// (set) Token: 0x0600032B RID: 811 RVA: 0x000151C2 File Offset: 0x000133C2
		[Description("Indicates whether the item should act as a container for other controls.")]
		[DefaultValue(false)]
		public bool Container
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
					if (this.ExplorerBar != null)
					{
						this.ExplorerBar.d(this);
					}
				}
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600032C RID: 812 RVA: 0x000151E8 File Offset: 0x000133E8
		// (set) Token: 0x0600032D RID: 813 RVA: 0x000151F0 File Offset: 0x000133F0
		[Localizable(true)]
		[Description("The height of the ExplorerBarContainerControl in pixels.")]
		[DefaultValue(-1)]
		public int ContainerHeight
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
					if (this.f)
					{
						this.e();
					}
				}
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00015210 File Offset: 0x00013410
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00015218 File Offset: 0x00013418
		[Localizable(true)]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Description("The image that is displayed on the ExplorerBarItem.")]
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
					this.e();
				}
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00015230 File Offset: 0x00013430
		// (set) Token: 0x06000331 RID: 817 RVA: 0x00015238 File Offset: 0x00013438
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Description("The index value of the image displayed by the ExplorerBarGroup when it is disabled.")]
		public int ImageDisabledIndex
		{
			get
			{
				return this.n;
			}
			set
			{
				if (this.n != value)
				{
					this.n = value;
					this.e = global::a.a("");
					this.e();
				}
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00015260 File Offset: 0x00013460
		// (set) Token: 0x06000333 RID: 819 RVA: 0x00015268 File Offset: 0x00013468
		[Description("The key accessor for the image in the ImageList displayed by the ExplorerBarGroup when it is disabled.")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageKeyConverter))]
		[DefaultValue("")]
		public string ImageDisabledKey
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.e != value)
				{
					this.e = value;
					this.n = -1;
					this.e();
				}
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0001529B File Offset: 0x0001349B
		// (set) Token: 0x06000335 RID: 821 RVA: 0x000152A3 File Offset: 0x000134A3
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[Description("The index value of the image displayed by the ExplorerBarItem when the item is selected.")]
		public int ImageSelectedIndex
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
					this.f = global::a.a("");
					this.e();
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000336 RID: 822 RVA: 0x000152CB File Offset: 0x000134CB
		// (set) Token: 0x06000337 RID: 823 RVA: 0x000152D3 File Offset: 0x000134D3
		[Description("The key accessor for the image in the ImageList displayed by the ExplorerBarItem when the item is selected.")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageKeyConverter))]
		[DefaultValue("")]
		public string ImageSelectedKey
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.f != value)
				{
					this.f = value;
					this.o = -1;
					this.e();
				}
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00015306 File Offset: 0x00013506
		// (set) Token: 0x06000339 RID: 825 RVA: 0x0001530E File Offset: 0x0001350E
		[Description("The index value of the image displayed by the ExplorerBarItem when the mouse moves over it.")]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		public int ImageFocusIndex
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
					this.g = global::a.a("");
					this.e();
				}
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00015336 File Offset: 0x00013536
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0001533E File Offset: 0x0001353E
		[Description("The key accessor for the image in the ImageList displayed by the ExplorerBarItem when the mouse moves over it.")]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageKeyConverter))]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		public string ImageFocusKey
		{
			get
			{
				return this.g;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.g != value)
				{
					this.g = value;
					this.p = -1;
					this.e();
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00015371 File Offset: 0x00013571
		// (set) Token: 0x0600033D RID: 829 RVA: 0x00015379 File Offset: 0x00013579
		[Description("Indicates the type of the item represented by the ExplorerBarItem object in the ExplorerBar control.")]
		[DefaultValue(ItemType.LinkButton)]
		public ItemType ItemType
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
					this.e();
				}
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00015391 File Offset: 0x00013591
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00015399 File Offset: 0x00013599
		[Description("The index value of the image displayed by the ExplorerBarItem.")]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		public int ImageIndex
		{
			get
			{
				return this.q;
			}
			set
			{
				if (this.q != value)
				{
					this.q = value;
					this.h = global::a.a("");
					this.e();
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000340 RID: 832 RVA: 0x000153C1 File Offset: 0x000135C1
		// (set) Token: 0x06000341 RID: 833 RVA: 0x000153C9 File Offset: 0x000135C9
		[Description("The key accessor for the image in the ImageList displayed by the ExplorerBarItem.")]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageKeyConverter))]
		[DefaultValue("")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		public string ImageKey
		{
			get
			{
				return this.h;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.h != value)
				{
					this.h = value;
					this.q = -1;
					this.e();
				}
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x000153FC File Offset: 0x000135FC
		private void d()
		{
			if (this.a != null)
			{
				this.a.b();
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00015411 File Offset: 0x00013611
		private void e()
		{
			if (this.a != null)
			{
				this.a.a();
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00015426 File Offset: 0x00013626
		public void InvokeOnClick()
		{
			this.OnClick(new ItemEventArgs(this));
			if (this.ExplorerBar != null)
			{
				this.ExplorerBar.i(this);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000345 RID: 837 RVA: 0x00015448 File Offset: 0x00013648
		[Browsable(false)]
		public ExplorerBar ExplorerBar
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a().ExplorerBar;
				}
				return null;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00015464 File Offset: 0x00013664
		[Browsable(false)]
		public ExplorerBarGroup Group
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a();
				}
				return null;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0001547B File Offset: 0x0001367B
		[Description("Represents the object that holds the format styles used to draw the item in its different states.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ExplorerBarStateStyles StateStyles
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00015483 File Offset: 0x00013683
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[Description("The ExplorerBarFormatStyle object used to draw this item in the ExplorerBar control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Obsolete("'FormatStyle' is obsolete: This property has been deprecated. Use the StateStyles.FormatStyle property instead")]
		public ExplorerBarFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ExplorerBarFormatStyle(this);
				}
				return this.a;
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0001549F File Offset: 0x0001369F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			if (this.a != null)
			{
				this.a.a = null;
			}
			this.a = new ExplorerBarFormatStyle(this);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x000154C1 File Offset: 0x000136C1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.a != null && !this.a.a();
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600034B RID: 843 RVA: 0x000154DB File Offset: 0x000136DB
		// (remove) Token: 0x0600034C RID: 844 RVA: 0x000154F4 File Offset: 0x000136F4
		[Description("Occurs when the ExplorerBarItem is clicked.")]
		public event ItemEventHandler Click
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (ItemEventHandler)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (ItemEventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0001550D File Offset: 0x0001370D
		protected virtual void OnClick(ItemEventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x0400011F RID: 287
		private string a;

		// Token: 0x04000120 RID: 288
		private Shortcut a;

		// Token: 0x04000121 RID: 289
		internal bool a;

		// Token: 0x04000122 RID: 290
		private int a;

		// Token: 0x04000123 RID: 291
		private int b;

		// Token: 0x04000124 RID: 292
		private Cursor a;

		// Token: 0x04000125 RID: 293
		private object a;

		// Token: 0x04000126 RID: 294
		private string b;

		// Token: 0x04000127 RID: 295
		private Icon a;

		// Token: 0x04000128 RID: 296
		internal ExplorerBarItemCollection a;

		// Token: 0x04000129 RID: 297
		private string c;

		// Token: 0x0400012A RID: 298
		private bool b;

		// Token: 0x0400012B RID: 299
		private bool c;

		// Token: 0x0400012C RID: 300
		private string d;

		// Token: 0x0400012D RID: 301
		internal int c;

		// Token: 0x0400012E RID: 302
		private bool d;

		// Token: 0x0400012F RID: 303
		private bool e;

		// Token: 0x04000130 RID: 304
		private Alignment a;

		// Token: 0x04000131 RID: 305
		private Alignment b;

		// Token: 0x04000132 RID: 306
		private Rectangle a;

		// Token: 0x04000133 RID: 307
		private int d;

		// Token: 0x04000134 RID: 308
		private int e;

		// Token: 0x04000135 RID: 309
		private Rectangle b;

		// Token: 0x04000136 RID: 310
		private int f;

		// Token: 0x04000137 RID: 311
		private int g;

		// Token: 0x04000138 RID: 312
		private int h;

		// Token: 0x04000139 RID: 313
		private int i;

		// Token: 0x0400013A RID: 314
		private Rectangle c;

		// Token: 0x0400013B RID: 315
		private int j;

		// Token: 0x0400013C RID: 316
		private int k;

		// Token: 0x0400013D RID: 317
		private int l;

		// Token: 0x0400013E RID: 318
		private ExplorerBarContainerControl a;

		// Token: 0x0400013F RID: 319
		internal bool f;

		// Token: 0x04000140 RID: 320
		private int m;

		// Token: 0x04000141 RID: 321
		private Image a;

		// Token: 0x04000142 RID: 322
		private int n;

		// Token: 0x04000143 RID: 323
		private string e;

		// Token: 0x04000144 RID: 324
		private int o;

		// Token: 0x04000145 RID: 325
		private string f;

		// Token: 0x04000146 RID: 326
		private int p;

		// Token: 0x04000147 RID: 327
		private string g;

		// Token: 0x04000148 RID: 328
		private ItemType a;

		// Token: 0x04000149 RID: 329
		private int q;

		// Token: 0x0400014A RID: 330
		private string h;

		// Token: 0x0400014B RID: 331
		internal ItemState a;

		// Token: 0x0400014C RID: 332
		private ExplorerBarStateStyles a;

		// Token: 0x0400014D RID: 333
		private ExplorerBarFormatStyle a;

		// Token: 0x0400014E RID: 334
		private ItemEventHandler a;
	}
}
