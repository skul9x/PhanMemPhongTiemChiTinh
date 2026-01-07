using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.ButtonBar.Design;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200000A RID: 10
	[DesignerSerializer(typeof(ButtonBarItemSerializer), typeof(CodeDomSerializer))]
	[TypeConverter(typeof(ButtonBarItemConverter))]
	[DefaultProperty("Text")]
	public class ButtonBarItem : JNSG, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00011B0C File Offset: 0x0000FD0C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00011B14 File Offset: 0x0000FD14
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00011B17 File Offset: 0x0000FD17
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00011B1C File Offset: 0x0000FD1C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒬᓞᓛᓜᓘᓛ"), this.a);
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.a);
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
			if (this.m != -1)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒲᓗᓍᓎᓡ"), this.m);
			}
			if (this.f.Length > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒴᓎᓢ"), this.f);
			}
			if (this.n != -1)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒲᓗᓍᓎᓡ"), this.n);
			}
			if (this.g.Length > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒴᓎᓢ"), this.g);
			}
			if (this.l != -1)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.l);
			}
			if (this.e.Length > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒴᓎᓢ"), this.e);
			}
			if (this.c)
			{
				info.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍ"), this.c);
			}
			if (this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.o != -1)
			{
				info.AddValue(global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒲᓗᓍᓎᓡ"), this.o);
			}
			if (this.h.Length > 0)
			{
				info.AddValue(global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒴᓎᓢ"), this.h);
			}
			if (this.p != -1)
			{
				info.AddValue(global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒲᓗᓍᓎᓡ"), this.p);
			}
			if (this.i.Length > 0)
			{
				info.AddValue(global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒴᓎᓢ"), this.i);
			}
			if (this.q != -1)
			{
				info.AddValue(global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.q);
			}
			if (this.j.Length > 0)
			{
				info.AddValue(global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒴᓎᓢ"), this.j);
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
			if (!this.b)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.b);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00011F84 File Offset: 0x00010184
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (Cursor)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓞᓛᓜᓘᓛ"), typeof(Cursor), null);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), true);
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (Alignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(Alignment), Alignment.Near);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.m = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.f = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.n = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.g = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.l = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.e = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.c = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍ"), typeof(bool), false);
			this.a.Reset();
			info.DeserializeObject(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			PropertyValue propertyValue = info[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a.FormatStyle);
			}
			this.o = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.h = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.p = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.i = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒯᓘᓌᓞᓜᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.q = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.j = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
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
						goto IL_3FD;
					}
					catch
					{
						this.a = text;
						goto IL_3FD;
					}
				}
				this.a = text;
			}
			else
			{
				this.a = null;
			}
			IL_3FD:
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒼᓝᓛᓒᓗᓐ"), typeof(string), global::a.a(""));
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.b = (Alignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(Alignment), Alignment.Near);
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00012484 File Offset: 0x00010684
		public ButtonBarItem() : this(global::a.a(""))
		{
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00012496 File Offset: 0x00010696
		public ButtonBarItem(string text) : this(text, -1)
		{
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000124A0 File Offset: 0x000106A0
		public ButtonBarItem(string text, int smallImageIndex)
		{
			this.a = string.Empty;
			this.b = global::a.a("");
			this.c = string.Empty;
			this.d = global::a.a("");
			this.a = true;
			this.b = true;
			this.a = Rectangle.Empty;
			this.b = Rectangle.Empty;
			this.l = -1;
			this.e = global::a.a("");
			this.m = -1;
			this.f = global::a.a("");
			this.n = -1;
			this.g = global::a.a("");
			this.o = -1;
			this.h = global::a.a("");
			this.p = -1;
			this.i = global::a.a("");
			this.q = -1;
			this.j = global::a.a("");
			base..ctor();
			this.c = text;
			this.b = Alignment.Near;
			this.q = smallImageIndex;
			this.a = new ButtonBarStateStyles(this, this.FormatStyle, null, null);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000125C0 File Offset: 0x000107C0
		internal ButtonBarItem a()
		{
			ButtonBarItem buttonBarItem = (ButtonBarItem)base.MemberwiseClone();
			buttonBarItem.a = null;
			return buttonBarItem;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000125E1 File Offset: 0x000107E1
		public void InvokeOnClick()
		{
			this.OnClick(new ItemEventArgs(this));
			if (this.ButtonBar != null)
			{
				this.ButtonBar.e(this);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00012603 File Offset: 0x00010803
		// (set) Token: 0x060001DB RID: 475 RVA: 0x0001260B File Offset: 0x0001080B
		[Description("The cursor that is displayed when the mouse pointer is over the item.")]
		[DefaultValue(null)]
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

		// Token: 0x060001DC RID: 476 RVA: 0x00012614 File Offset: 0x00010814
		public ButtonBarItem(string text, int smallImageIndex, int largeImageIndex)
		{
			this.a = string.Empty;
			this.b = global::a.a("");
			this.c = string.Empty;
			this.d = global::a.a("");
			this.a = true;
			this.b = true;
			this.a = Rectangle.Empty;
			this.b = Rectangle.Empty;
			this.l = -1;
			this.e = global::a.a("");
			this.m = -1;
			this.f = global::a.a("");
			this.n = -1;
			this.g = global::a.a("");
			this.o = -1;
			this.h = global::a.a("");
			this.p = -1;
			this.i = global::a.a("");
			this.q = -1;
			this.j = global::a.a("");
			base..ctor();
			this.c = text;
			this.TextAlignment = Alignment.Near;
			this.q = smallImageIndex;
			this.l = largeImageIndex;
			this.a = new ButtonBarStateStyles(this, this.FormatStyle, null, null);
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0001273B File Offset: 0x0001093B
		// (set) Token: 0x060001DE RID: 478 RVA: 0x00012743 File Offset: 0x00010943
		[Description("A string that uniquely identifies this ButtonBarItem in a collection.")]
		[DefaultValue("")]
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

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0001274C File Offset: 0x0001094C
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x00012754 File Offset: 0x00010954
		[DefaultValue(null)]
		[Browsable(false)]
		[Description("An object that contains data to associate with the ButtonBarItem.")]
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0001275D File Offset: 0x0001095D
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x00012765 File Offset: 0x00010965
		[DefaultValue("")]
		[Description("A string that contains data to associate with the ButtonBarItem.")]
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0001276E File Offset: 0x0001096E
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x00012776 File Offset: 0x00010976
		[Localizable(true)]
		[Description("The text displayed on the ButtonBarItem.")]
		[DefaultValue("")]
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
					this.f();
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00012793 File Offset: 0x00010993
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0001279B File Offset: 0x0001099B
		[DefaultValue("")]
		[Localizable(true)]
		[Description("The text that appears as a ToolTip for the ButtonBarItem.")]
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

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x000127B2 File Offset: 0x000109B2
		[Browsable(false)]
		public int Index
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x000127BA File Offset: 0x000109BA
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x000127C2 File Offset: 0x000109C2
		[Localizable(true)]
		[DefaultValue(true)]
		[Description("Indicates whether the ButtonBarItem is enabled.")]
		public bool Enabled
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

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001EA RID: 490 RVA: 0x000127DA File Offset: 0x000109DA
		// (set) Token: 0x060001EB RID: 491 RVA: 0x000127E2 File Offset: 0x000109E2
		[DefaultValue(true)]
		[Description("Indicates whether the ButtonBarItem is visible.")]
		[Localizable(true)]
		public bool Visible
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

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001EC RID: 492 RVA: 0x000127FA File Offset: 0x000109FA
		// (set) Token: 0x060001ED RID: 493 RVA: 0x00012802 File Offset: 0x00010A02
		[Description("The alignment of the image in the ButtonBarItem.")]
		[DefaultValue(Alignment.Near)]
		[Localizable(true)]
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
					this.e();
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00012837 File Offset: 0x00010A37
		// (set) Token: 0x060001EF RID: 495 RVA: 0x0001283F File Offset: 0x00010A3F
		[Description("The alignment of the text in the ButtonBarItem.")]
		[DefaultValue(Alignment.Near)]
		[Localizable(true)]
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
					this.e();
				}
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00012874 File Offset: 0x00010A74
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0001287C File Offset: 0x00010A7C
		internal void a(Rectangle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00012899 File Offset: 0x00010A99
		private void a()
		{
			this.c = this.a.Left;
			this.d = this.a.Top;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x000128BD File Offset: 0x00010ABD
		internal int a()
		{
			return this.c;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000128C5 File Offset: 0x00010AC5
		internal void a(int A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.a.X = this.c;
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000128E8 File Offset: 0x00010AE8
		internal int b()
		{
			return this.d;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000128F0 File Offset: 0x00010AF0
		internal void b(int A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.a.Y = this.d;
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00012913 File Offset: 0x00010B13
		internal Rectangle b()
		{
			return this.b;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0001291B File Offset: 0x00010B1B
		internal void b(Rectangle A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.b();
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00012938 File Offset: 0x00010B38
		private void b()
		{
			this.e = this.b.X;
			this.f = this.b.Y;
			this.g = this.b.Width;
			this.h = this.b.Height;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00012989 File Offset: 0x00010B89
		internal int c()
		{
			return this.e;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00012991 File Offset: 0x00010B91
		internal void c(int A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.b.X = this.e;
			}
		}

		// Token: 0x060001FC RID: 508 RVA: 0x000129B4 File Offset: 0x00010BB4
		internal int d()
		{
			return this.f;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x000129BC File Offset: 0x00010BBC
		internal void d(int A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				this.b.Y = this.f;
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x000129DF File Offset: 0x00010BDF
		internal int e()
		{
			return this.g;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000129E7 File Offset: 0x00010BE7
		internal void e(int A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				this.b.Width = this.g;
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00012A0A File Offset: 0x00010C0A
		internal int f()
		{
			return this.h;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00012A12 File Offset: 0x00010C12
		internal void f(int A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
				this.b.Height = this.h;
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00012A35 File Offset: 0x00010C35
		internal Rectangle c()
		{
			return this.c;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00012A3D File Offset: 0x00010C3D
		internal void c(Rectangle A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.c();
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00012A5C File Offset: 0x00010C5C
		[Browsable(false)]
		public Rectangle Bounds
		{
			get
			{
				if (this.Group != null && this.Group.View == ButtonBarView.LargeIcons && this.ButtonBar != null && this.ButtonBar.SelectionArea == SelectionArea.Image)
				{
					Rectangle result = this.c;
					result.X = this.b().X;
					result.Width = this.b().Width;
					result.Height += this.b().Bottom - this.c.Bottom;
					return result;
				}
				return this.c;
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00012AF5 File Offset: 0x00010CF5
		internal int g()
		{
			if (this.Group == null)
			{
				return 0;
			}
			if (this.Group.View == ButtonBarView.LargeIcons)
			{
				return this.b.Bottom;
			}
			return this.c.Bottom;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00012B26 File Offset: 0x00010D26
		private void c()
		{
			this.i = this.c.X;
			this.j = this.c.Y;
			this.k = this.c.Width;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00012B5B File Offset: 0x00010D5B
		internal int h()
		{
			return this.i;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00012B63 File Offset: 0x00010D63
		internal void g(int A_1)
		{
			if (this.i != A_1)
			{
				this.i = A_1;
				this.c.X = this.i;
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00012B86 File Offset: 0x00010D86
		internal int i()
		{
			return this.j;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00012B8E File Offset: 0x00010D8E
		internal void h(int A_1)
		{
			if (this.j != A_1)
			{
				this.j = A_1;
				this.c.Y = this.j;
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00012BB1 File Offset: 0x00010DB1
		internal int j()
		{
			return this.k;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00012BB9 File Offset: 0x00010DB9
		internal void i(int A_1)
		{
			if (this.k != A_1)
			{
				this.k = A_1;
				this.c.Width = this.k;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00012BDC File Offset: 0x00010DDC
		// (set) Token: 0x0600020E RID: 526 RVA: 0x00012BE4 File Offset: 0x00010DE4
		[DefaultValue(null)]
		[Localizable(true)]
		[Description("The icon that is displayed on the ButtonBarItem.")]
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
					this.f();
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00012BFC File Offset: 0x00010DFC
		// (set) Token: 0x06000210 RID: 528 RVA: 0x00012C04 File Offset: 0x00010E04
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Description("The image that is displayed on the ButtonBarItem.")]
		[Localizable(true)]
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
					this.f();
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000211 RID: 529 RVA: 0x00012C1C File Offset: 0x00010E1C
		// (set) Token: 0x06000212 RID: 530 RVA: 0x00012C24 File Offset: 0x00010E24
		[DefaultValue(-1)]
		[Description("The image list index value of the image displayed by the ButtonBarItem when it is in large icons view.")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		[Editor(typeof(LargeImageIndexEditor), typeof(UITypeEditor))]
		public int LargeImageIndex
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
					this.e = global::a.a("");
					this.f();
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000213 RID: 531 RVA: 0x00012C4C File Offset: 0x00010E4C
		// (set) Token: 0x06000214 RID: 532 RVA: 0x00012C54 File Offset: 0x00010E54
		[Editor(typeof(LargeImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		[Description("Gets or sets the key accessor for the image in the ImageList displayed by the ButtonBarItem when it is in large icons view.")]
		public string LargeImageKey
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
					this.l = -1;
					this.f();
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00012C87 File Offset: 0x00010E87
		// (set) Token: 0x06000216 RID: 534 RVA: 0x00012C8F File Offset: 0x00010E8F
		[DefaultValue(-1)]
		[Editor(typeof(LargeImageIndexEditor), typeof(UITypeEditor))]
		[Description("The image list index value of the image displayed by the ButtonBarItem when it is in large icons view and disabled.")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		public int LargeImageDisabledIndex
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
					this.f = global::a.a("");
					this.f();
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00012CB7 File Offset: 0x00010EB7
		// (set) Token: 0x06000218 RID: 536 RVA: 0x00012CBF File Offset: 0x00010EBF
		[DefaultValue("")]
		[Description("The key accessor for the image in the ImageList displayed by the ButtonBarItem when it is in large icons view and disabled.")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		[Editor(typeof(LargeImageKeyEditor), typeof(UITypeEditor))]
		public string LargeImageDisabledKey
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
					this.m = -1;
					this.f();
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000219 RID: 537 RVA: 0x00012CF2 File Offset: 0x00010EF2
		// (set) Token: 0x0600021A RID: 538 RVA: 0x00012CFA File Offset: 0x00010EFA
		[Description("The image list index value of the image displayed by the ButtonBarItem when it is in large icons view and the mouse is over it.")]
		[Editor(typeof(LargeImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		[DefaultValue(-1)]
		public int LargeImageFocusIndex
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
					this.g = global::a.a("");
					this.f();
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00012D22 File Offset: 0x00010F22
		// (set) Token: 0x0600021C RID: 540 RVA: 0x00012D2A File Offset: 0x00010F2A
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		[Editor(typeof(LargeImageKeyEditor), typeof(UITypeEditor))]
		[Description("The key accessor for the image in the ImageList displayed by the ButtonBarItem when it is in large icons view and the mouse is over it.")]
		[DefaultValue("")]
		public string LargeImageFocusKey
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
					this.n = -1;
					this.f();
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600021D RID: 541 RVA: 0x00012D5D File Offset: 0x00010F5D
		// (set) Token: 0x0600021E RID: 542 RVA: 0x00012D65 File Offset: 0x00010F65
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		[Editor(typeof(SmallImageIndexEditor), typeof(UITypeEditor))]
		[Description("The image list index value of the image displayed by the ButtonBarItem when it is in small icons view and disabled.")]
		[DefaultValue(-1)]
		public int SmallImageDisabledIndex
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
					this.h = global::a.a("");
					this.f();
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00012D8D File Offset: 0x00010F8D
		// (set) Token: 0x06000220 RID: 544 RVA: 0x00012D95 File Offset: 0x00010F95
		[Editor(typeof(SmallImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		[Description("The key accessor for the image in the ImageList displayed by the ButtonBarItem when it is in small icons view and disabled.")]
		public string SmallImageDisabledKey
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
					this.p = -1;
					this.f();
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00012DC8 File Offset: 0x00010FC8
		// (set) Token: 0x06000222 RID: 546 RVA: 0x00012DD0 File Offset: 0x00010FD0
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		[Description("The image list index value of the image displayed by the ButtonBarItem when it is in small icons view and the mouse is over it.")]
		[Editor(typeof(SmallImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		public int SmallImageFocusIndex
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
					this.i = global::a.a("");
					this.f();
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00012DF8 File Offset: 0x00010FF8
		// (set) Token: 0x06000224 RID: 548 RVA: 0x00012E00 File Offset: 0x00011000
		[DefaultValue("")]
		[Description("The key accessor for the image in the ImageList displayed by the ButtonBarItem when it is in small icons view and the mouse is over it.")]
		[Editor(typeof(SmallImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		public string SmallImageFocusKey
		{
			get
			{
				return this.i;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.i != value)
				{
					this.i = value;
					this.p = -1;
					this.f();
				}
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000225 RID: 549 RVA: 0x00012E33 File Offset: 0x00011033
		// (set) Token: 0x06000226 RID: 550 RVA: 0x00012E3B File Offset: 0x0001103B
		[Description("The image list index value of the image displayed by the ButtonBarItem when it is in small view.")]
		[Editor(typeof(SmallImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		[DefaultValue(-1)]
		public int SmallImageIndex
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
					this.j = global::a.a("");
					this.f();
				}
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000227 RID: 551 RVA: 0x00012E63 File Offset: 0x00011063
		// (set) Token: 0x06000228 RID: 552 RVA: 0x00012E6B File Offset: 0x0001106B
		[DefaultValue("")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		[Editor(typeof(SmallImageKeyEditor), typeof(UITypeEditor))]
		[Description("The key accessor for the image in the ImageList displayed by the ButtonBarItem when it is in small view.")]
		public string SmallImageKey
		{
			get
			{
				return this.j;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.j != value)
				{
					this.j = value;
					this.q = -1;
					this.f();
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000229 RID: 553 RVA: 0x00012E9E File Offset: 0x0001109E
		[Browsable(false)]
		public bool Selected
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00012EA6 File Offset: 0x000110A6
		internal void a(bool A_1)
		{
			if (A_1 != this.c)
			{
				if (this.a == null)
				{
					throw new InvalidOperationException();
				}
				this.c = A_1;
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00012EC6 File Offset: 0x000110C6
		private void d()
		{
			if (this.a != null && this.a.a().Selected)
			{
				this.a.a();
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00012EED File Offset: 0x000110ED
		private void e()
		{
			if (this.a != null && this.a.a().Selected)
			{
				this.a.b();
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00012F14 File Offset: 0x00011114
		private void f()
		{
			if (this.a != null && this.a.a().Selected)
			{
				this.a.a();
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00012F3B File Offset: 0x0001113B
		[Browsable(false)]
		public ButtonBar ButtonBar
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a().ButtonBar;
				}
				return null;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600022F RID: 559 RVA: 0x00012F57 File Offset: 0x00011157
		[Browsable(false)]
		public ButtonBarGroup Group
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

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00012F6E File Offset: 0x0001116E
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object that holds the format styles used to draw the item in its different states.")]
		public ButtonBarStateStyles StateStyles
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00012F76 File Offset: 0x00011176
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Obsolete("'FormatStyle' is obsolete: This property has been deprecated. Use the StateStyles.FormatStyle property instead")]
		[Browsable(false)]
		[Description("The ButtonBarFormatStyle object used to draw this item in the ButtonBar control.")]
		public ButtonBarFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ButtonBarFormatStyle(this, PredefinedStyle.None);
				}
				return this.a;
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00012F93 File Offset: 0x00011193
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.a != null && this.a.ShouldSerialize();
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00012FAC File Offset: 0x000111AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			if (this.a == null)
			{
				this.a = new ButtonBarFormatStyle(this, PredefinedStyle.None);
			}
			if (this.a.ShouldSerialize())
			{
				this.a.Reset();
				if (this.ButtonBar != null)
				{
					this.ButtonBar.y();
				}
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00012FF9 File Offset: 0x000111F9
		internal void g()
		{
			if (this.a != null && this.a.ShouldSerialize())
			{
				this.a.Reset();
				if (this.ButtonBar != null)
				{
					this.ButtonBar.y();
				}
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000235 RID: 565 RVA: 0x0001302E File Offset: 0x0001122E
		// (remove) Token: 0x06000236 RID: 566 RVA: 0x00013047 File Offset: 0x00011247
		[Description("Occurs when the ButtonBarItem is clicked.")]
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

		// Token: 0x06000237 RID: 567 RVA: 0x00013060 File Offset: 0x00011260
		protected virtual void OnClick(ItemEventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x040000A6 RID: 166
		private Cursor a;

		// Token: 0x040000A7 RID: 167
		private string a;

		// Token: 0x040000A8 RID: 168
		private object a;

		// Token: 0x040000A9 RID: 169
		private string b;

		// Token: 0x040000AA RID: 170
		internal int a;

		// Token: 0x040000AB RID: 171
		internal ButtonBarItemCollection a;

		// Token: 0x040000AC RID: 172
		private string c;

		// Token: 0x040000AD RID: 173
		private string d;

		// Token: 0x040000AE RID: 174
		internal int b;

		// Token: 0x040000AF RID: 175
		private bool a;

		// Token: 0x040000B0 RID: 176
		private bool b;

		// Token: 0x040000B1 RID: 177
		private Alignment a;

		// Token: 0x040000B2 RID: 178
		private Alignment b;

		// Token: 0x040000B3 RID: 179
		private Rectangle a;

		// Token: 0x040000B4 RID: 180
		private int c;

		// Token: 0x040000B5 RID: 181
		private int d;

		// Token: 0x040000B6 RID: 182
		private Rectangle b;

		// Token: 0x040000B7 RID: 183
		private int e;

		// Token: 0x040000B8 RID: 184
		private int f;

		// Token: 0x040000B9 RID: 185
		private int g;

		// Token: 0x040000BA RID: 186
		private int h;

		// Token: 0x040000BB RID: 187
		private Rectangle c;

		// Token: 0x040000BC RID: 188
		private int i;

		// Token: 0x040000BD RID: 189
		private int j;

		// Token: 0x040000BE RID: 190
		private int k;

		// Token: 0x040000BF RID: 191
		private Icon a;

		// Token: 0x040000C0 RID: 192
		private Image a;

		// Token: 0x040000C1 RID: 193
		private int l;

		// Token: 0x040000C2 RID: 194
		private string e;

		// Token: 0x040000C3 RID: 195
		private int m;

		// Token: 0x040000C4 RID: 196
		private string f;

		// Token: 0x040000C5 RID: 197
		private int n;

		// Token: 0x040000C6 RID: 198
		private string g;

		// Token: 0x040000C7 RID: 199
		private int o;

		// Token: 0x040000C8 RID: 200
		private string h;

		// Token: 0x040000C9 RID: 201
		private int p;

		// Token: 0x040000CA RID: 202
		private string i;

		// Token: 0x040000CB RID: 203
		private int q;

		// Token: 0x040000CC RID: 204
		private string j;

		// Token: 0x040000CD RID: 205
		internal ItemState a;

		// Token: 0x040000CE RID: 206
		private bool c;

		// Token: 0x040000CF RID: 207
		private ButtonBarStateStyles a;

		// Token: 0x040000D0 RID: 208
		private ButtonBarFormatStyle a;

		// Token: 0x040000D1 RID: 209
		private ItemEventHandler a;
	}
}
