using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.ButtonBar.Design;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200000B RID: 11
	[TypeConverter(typeof(ButtonBarGroupConverter))]
	[DefaultProperty("Text")]
	[DesignerSerializer(typeof(ButtonBarGroupSerializer), typeof(CodeDomSerializer))]
	public class ButtonBarGroup : JNSG, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00013077 File Offset: 0x00011277
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0001307F File Offset: 0x0001127F
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00013082 File Offset: 0x00011282
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00013088 File Offset: 0x00011288
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.b = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (ImageDrawMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), typeof(ImageDrawMode), ImageDrawMode.Stretched);
			this.Container = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛ"), typeof(bool), false);
			this.a = (Cursor)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓞᓛᓜᓘᓛ"), typeof(Cursor), null);
			this.c = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), true);
			this.b = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓌᓞᓜᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓌᓞᓜᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.b.Reset();
			this.a.Reset();
			info.DeserializeObject(global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.b);
			info.DeserializeObject(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			PropertyValue propertyValue = info[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a.FormatStyle);
			}
			propertyValue = info[global::a.a("ᒲᓝᓎᓖᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b.FormatStyle);
			}
			this.a(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.BackgroundFormatStyle);
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.b = (Alignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(Alignment), Alignment.Near);
			this.d = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.e = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			PropertyValue propertyValue2 = info[global::a.a("ᒲᓝᓎᓖᓜ")];
			this.a = new ButtonBarItemCollection(this);
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.a);
			}
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.c = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍ"), typeof(bool), false);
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
						goto IL_3F7;
					}
					catch
					{
						this.a = text;
						goto IL_3F7;
					}
				}
				this.a = text;
			}
			else
			{
				this.a = null;
			}
			IL_3F7:
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒼᓝᓛᓒᓗᓐ"), typeof(string), global::a.a(""));
			this.f = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.a = (Alignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(Alignment), Alignment.Near);
			this.g = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.a = (ButtonBarView)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓒᓎᓠ"), typeof(ButtonBarView), ButtonBarView.LargeIcons);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x000135AC File Offset: 0x000117AC
		private void a(JanusLayoutReader A_1, string A_2, ButtonBarFormatStyle A_3)
		{
			A_3.Reset();
			A_1.DeserializeObject(A_2, A_3);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x000135C0 File Offset: 0x000117C0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), this.b);
			}
			if (this.a != ImageDrawMode.Stretched)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), this.a);
			}
			if (this.d)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛ"), this.d);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒬᓞᓛᓜᓘᓛ"), this.a);
			}
			if (this.c != -1)
			{
				info.AddValue(global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.c);
			}
			if (this.d.Length > 0)
			{
				info.AddValue(global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), this.d);
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.a);
			}
			if (this.b != -1)
			{
				info.AddValue(global::a.a("ᒯᓘᓌᓞᓜᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.b);
			}
			if (this.c.Length > 0)
			{
				info.AddValue(global::a.a("ᒯᓘᓌᓞᓜᒲᓖᓊᓐᓎᒴᓎᓢ"), this.c);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓌᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.b != Alignment.Near)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.b);
			}
			if (this.d != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.d);
			}
			if (this.e.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.e);
			}
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᓜ"), this.a);
			}
			if (this.b.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.b);
			}
			if (this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.ShouldSerializeBackgroundFormatStyle())
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.b != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.b);
			}
			if (this.c)
			{
				info.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍ"), this.c);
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
			if (this.a != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓊᓐᒼᓝᓛᓒᓗᓐ"), this.a);
			}
			if (this.f != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.f);
			}
			if (this.a != Alignment.Near)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.g != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), this.g);
			}
			if (this.a != ButtonBarView.LargeIcons)
			{
				info.AddValue(global::a.a("ᒿᓒᓎᓠ"), this.a);
			}
			if (!this.b)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.b);
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00013A3D File Offset: 0x00011C3D
		public ButtonBarGroup() : this(global::a.a(""))
		{
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00013A50 File Offset: 0x00011C50
		public ButtonBarGroup(string text)
		{
			this.f = text;
			this.a = new ButtonBarItemCollection(this);
			this.a = Alignment.Center;
			this.a = new ButtonBarStateStyles(this, this.FormatStyle, null, null);
			this.b = new ButtonBarStateStyles(this, this.ItemsFormatStyle, null, null);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00013B3A File Offset: 0x00011D3A
		internal void a()
		{
			if (this.a != null && this.a.a() != null && this == this.a.a().SelectedGroup)
			{
				this.a.a();
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00013B6F File Offset: 0x00011D6F
		internal void b()
		{
			if (this.a != null)
			{
				this.a.b();
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00013B84 File Offset: 0x00011D84
		internal void c()
		{
			if (this.a != null)
			{
				this.a.c();
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00013B9C File Offset: 0x00011D9C
		internal ButtonBarGroup a()
		{
			ButtonBarGroup buttonBarGroup = (ButtonBarGroup)base.MemberwiseClone();
			buttonBarGroup.a = new ButtonBarItemCollection(buttonBarGroup);
			buttonBarGroup.a = null;
			buttonBarGroup.a = this.a;
			return buttonBarGroup;
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000244 RID: 580 RVA: 0x00013BD5 File Offset: 0x00011DD5
		// (set) Token: 0x06000245 RID: 581 RVA: 0x00013BDD File Offset: 0x00011DDD
		[DefaultValue(null)]
		[Description("The cursor that is displayed when the mouse pointer is over the group.")]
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

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00013BE6 File Offset: 0x00011DE6
		// (set) Token: 0x06000247 RID: 583 RVA: 0x00013BEE File Offset: 0x00011DEE
		[Description("An object that contains data to associate with the ButtonBarGroup.")]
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

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00013BF7 File Offset: 0x00011DF7
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00013BFF File Offset: 0x00011DFF
		[DefaultValue("")]
		[Description("A string that contains data to associate with the ButtonBarGroup.")]
		public string TagString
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

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600024A RID: 586 RVA: 0x00013C08 File Offset: 0x00011E08
		[Browsable(false)]
		[Description("The position of the ButtonBarGroup in the ButtonBarGroupCollection.")]
		public int Index
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00013C10 File Offset: 0x00011E10
		// (set) Token: 0x0600024C RID: 588 RVA: 0x00013C18 File Offset: 0x00011E18
		[DefaultValue("")]
		[Description("A string that uniquely identifies this ButtonBarGroup in a collection.")]
		public string Key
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

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00013C21 File Offset: 0x00011E21
		// (set) Token: 0x0600024E RID: 590 RVA: 0x00013C29 File Offset: 0x00011E29
		[Description("Specifies how ButtonBarItem objects whitin this group are displayed in the ButtonBar control.")]
		[DefaultValue(ButtonBarView.LargeIcons)]
		public ButtonBarView View
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ButtonBarView), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00013C5E File Offset: 0x00011E5E
		// (set) Token: 0x06000250 RID: 592 RVA: 0x00013C66 File Offset: 0x00011E66
		[Description("The alignment of the text in the ButtonBarGroup.")]
		[Localizable(true)]
		[DefaultValue(Alignment.Center)]
		public Alignment TextAlignment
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
					this.c();
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00013C9B File Offset: 0x00011E9B
		// (set) Token: 0x06000252 RID: 594 RVA: 0x00013CA3 File Offset: 0x00011EA3
		[DefaultValue(Alignment.Near)]
		[Localizable(true)]
		[Description("The alignment of the image in the ButtonBarGroup.")]
		public Alignment ImageAlignment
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
					this.c();
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00013CD8 File Offset: 0x00011ED8
		// (set) Token: 0x06000254 RID: 596 RVA: 0x00013CE0 File Offset: 0x00011EE0
		[DefaultValue(true)]
		[Description("Indicates whether the ButtonBarGroup is enabled.")]
		[Localizable(true)]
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
					this.c();
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00013CF8 File Offset: 0x00011EF8
		// (set) Token: 0x06000256 RID: 598 RVA: 0x00013D00 File Offset: 0x00011F00
		[Description("Indicates whether the ButtonBarGroup is visble.")]
		[Localizable(true)]
		[DefaultValue(true)]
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
					if (this.a != null)
					{
						this.a.a().a(this, value);
					}
				}
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00013D2C File Offset: 0x00011F2C
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00013D34 File Offset: 0x00011F34
		internal void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00013D3D File Offset: 0x00011F3D
		[Browsable(false)]
		public Rectangle Bounds
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00013D45 File Offset: 0x00011F45
		[Browsable(false)]
		public int HeaderHeight
		{
			get
			{
				return this.a.Height;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00013D52 File Offset: 0x00011F52
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("A collection containing all the items in this group.")]
		[Browsable(false)]
		public ButtonBarItemCollection Items
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00013D5A File Offset: 0x00011F5A
		// (set) Token: 0x0600025D RID: 605 RVA: 0x00013D62 File Offset: 0x00011F62
		[Localizable(true)]
		[DefaultValue(null)]
		[Description("Gets or sets the icon that is displayed on the ButtonBarGroup.")]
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
					this.a();
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00013D7A File Offset: 0x00011F7A
		// (set) Token: 0x0600025F RID: 607 RVA: 0x00013D82 File Offset: 0x00011F82
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[Description("The image that is displayed on the ButtonBarGroup.")]
		[Localizable(true)]
		[DefaultValue(null)]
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
					this.a();
				}
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00013D9A File Offset: 0x00011F9A
		// (set) Token: 0x06000261 RID: 609 RVA: 0x00013DA2 File Offset: 0x00011FA2
		[Description("The image list index value of the image displayed by the ButtonBarGroup when the mouse moves over it.")]
		[Editor(typeof(SmallImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		public int FocusImageIndex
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
					this.c = global::a.a("");
					this.a();
				}
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00013DCA File Offset: 0x00011FCA
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00013DD2 File Offset: 0x00011FD2
		[Description("The key accessor for the image in the ImageList displayed by the ButtonBarGroup when the mouse moves over it.")]
		[DefaultValue("")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		[Editor(typeof(SmallImageKeyEditor), typeof(UITypeEditor))]
		public string FocusImageKey
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.c != value)
				{
					this.c = value;
					this.b = -1;
					this.a();
				}
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00013E05 File Offset: 0x00012005
		// (set) Token: 0x06000265 RID: 613 RVA: 0x00013E0D File Offset: 0x0001200D
		[Description("The image list index value of the image displayed by the ButtonBarGroup when it is disabled.")]
		[Editor(typeof(SmallImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		public int DisabledImageIndex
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
					this.d = global::a.a("");
					this.a();
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00013E35 File Offset: 0x00012035
		// (set) Token: 0x06000267 RID: 615 RVA: 0x00013E3D File Offset: 0x0001203D
		[Description("The key accessor for the image in the ImageList displayed by the ButtonBarGroup when it is disabled.")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		[DefaultValue("")]
		[Editor(typeof(SmallImageKeyEditor), typeof(UITypeEditor))]
		public string DisabledImageKey
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d == null)
				{
					this.d = global::a.a("");
				}
				if (this.d != value)
				{
					this.d = value;
					this.c = -1;
					this.a();
				}
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00013E79 File Offset: 0x00012079
		// (set) Token: 0x06000269 RID: 617 RVA: 0x00013E81 File Offset: 0x00012081
		[Editor(typeof(SmallImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageIndexConverter))]
		[Description("The image list index value of the image displayed by the ButtonBarGroup.")]
		[DefaultValue(-1)]
		public int ImageIndex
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
					this.e = global::a.a("");
					this.a();
				}
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00013EA9 File Offset: 0x000120A9
		// (set) Token: 0x0600026B RID: 619 RVA: 0x00013EB1 File Offset: 0x000120B1
		[Description("The or sets the key accessor for the image in the ImageList displayed by the ButtonBarGroup.")]
		[TypeConverter(typeof(Janus.Windows.ButtonBar.Design.ImageKeyConverter))]
		[Editor(typeof(SmallImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		public string ImageKey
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
					this.d = -1;
					this.a();
				}
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00013EE4 File Offset: 0x000120E4
		// (set) Token: 0x0600026D RID: 621 RVA: 0x00013EEC File Offset: 0x000120EC
		[Description("The text displayed on the ButtonBarGroup.")]
		[DefaultValue("")]
		[Localizable(true)]
		public string Text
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
					this.c();
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00013F09 File Offset: 0x00012109
		// (set) Token: 0x0600026F RID: 623 RVA: 0x00013F11 File Offset: 0x00012111
		[DefaultValue("")]
		[Localizable(true)]
		[Description("The text that appears as a ToolTip for the ButtonBarGroup.")]
		public string ToolTipText
		{
			get
			{
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00013F28 File Offset: 0x00012128
		// (set) Token: 0x06000271 RID: 625 RVA: 0x00013F30 File Offset: 0x00012130
		[Description("Indicates whether this ButtonBarGroup is selected.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public bool Selected
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value != this.c)
				{
					if (!value || this.a == null)
					{
						throw new InvalidOperationException();
					}
					this.a.a().SelectedGroup = this;
				}
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00013F5D File Offset: 0x0001215D
		internal void a(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00013F66 File Offset: 0x00012166
		// (set) Token: 0x06000274 RID: 628 RVA: 0x00013F6E File Offset: 0x0001216E
		[Description("The background image displayed by the ButtonBar when this ButtonBarGroup is selected.")]
		[DefaultValue(null)]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		public Image BackgroundImage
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
					this.c();
				}
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00013F86 File Offset: 0x00012186
		// (set) Token: 0x06000276 RID: 630 RVA: 0x00013F8E File Offset: 0x0001218E
		[Description("Specifies how the background image is draw on the ButtonBar.")]
		[DefaultValue(ImageDrawMode.Stretched)]
		public ImageDrawMode BackGroundImageDrawMode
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
					this.c();
				}
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00013FA6 File Offset: 0x000121A6
		// (set) Token: 0x06000278 RID: 632 RVA: 0x00013FAE File Offset: 0x000121AE
		[DefaultValue(false)]
		[Description("Indicates whether the group should act as a container for other controls.")]
		public bool Container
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
						this.a.a(this);
					}
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00013FD4 File Offset: 0x000121D4
		// (set) Token: 0x0600027A RID: 634 RVA: 0x00013FDC File Offset: 0x000121DC
		[Description("The ButtonBarContainerControl associated to a ButtonBarGroup acting as container for other controls.")]
		[DefaultValue(null)]
		public ButtonBarContainerControl ContainerControl
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					if (this.d && value == null)
					{
						this.Container = false;
					}
					this.a = value;
					if (this.a != null && this.a != null)
					{
						this.a.a = this.a.a();
						this.a.a = this;
					}
					this.a();
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00014043 File Offset: 0x00012243
		[Browsable(false)]
		public ButtonBar ButtonBar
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

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0001405A File Offset: 0x0001225A
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("Gets the ButtonBarFormatStyle used to draw this ButtonBarGroup in the ButtonBar control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Obsolete("'FormatStyle' is obsolete: This property has been deprecated. Use the StateStyles.FormatStyle property instead")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00014077 File Offset: 0x00012277
		[Description("Represents the object that holds the format styles used to draw the header in its different states.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ButtonBarStateStyles StateStyles
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0001407F File Offset: 0x0001227F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.a != null && this.a.ShouldSerialize();
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00014096 File Offset: 0x00012296
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			if (this.a == null)
			{
				this.a = new ButtonBarFormatStyle(this, PredefinedStyle.None);
				return;
			}
			if (this.a.ShouldSerialize())
			{
				this.a.Reset();
				this.a();
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x000140CC File Offset: 0x000122CC
		internal void d()
		{
			if (this.a != null && this.a.ShouldSerialize())
			{
				this.a.Reset();
				this.a();
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x000140F4 File Offset: 0x000122F4
		internal void e()
		{
			if (this.b != null && this.b.ShouldSerialize())
			{
				this.b.Reset();
				this.b();
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0001411C File Offset: 0x0001231C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("'ItemsFormatStyle' is obsolete: This property has been deprecated. Use the ItemsStateStyles.FormatStyle property instead")]
		[Description("The ButtonBarFormatStyle used to draw the ButtonBarItem objects whitin this group.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ButtonBarFormatStyle ItemsFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new ButtonBarFormatStyle(this, PredefinedStyle.None);
				}
				return this.b;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00014139 File Offset: 0x00012339
		[Description("Represents the object that holds the format styles used to draw the items whitin this group in their different states.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ButtonBarStateStyles ItemsStateStyles
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00014141 File Offset: 0x00012341
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Gets the ButtonBarFormatStyle used to draw the background of this ButtonBarGroup in the ButtonBar control.")]
		public ButtonBarFormatStyle BackgroundFormatStyle
		{
			get
			{
				if (this.c == null)
				{
					this.c = new ButtonBarFormatStyle(this, PredefinedStyle.None);
				}
				return this.c;
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0001415E File Offset: 0x0001235E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackgroundFormatStyle()
		{
			return this.c != null && this.c.ShouldSerialize();
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00014175 File Offset: 0x00012375
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackgroundFormatStyle()
		{
			if (this.c == null)
			{
				this.c = new ButtonBarFormatStyle(this, PredefinedStyle.None);
				return;
			}
			if (this.c.ShouldSerialize())
			{
				this.c.Reset();
				this.b();
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x000141AB File Offset: 0x000123AB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemsFormatStyle()
		{
			return this.b != null && this.b.ShouldSerialize();
		}

		// Token: 0x06000288 RID: 648 RVA: 0x000141C2 File Offset: 0x000123C2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemsFormatStyle()
		{
			if (this.b == null)
			{
				this.b = new ButtonBarFormatStyle(this, PredefinedStyle.None);
				return;
			}
			if (this.b.ShouldSerialize())
			{
				this.b.Reset();
				this.b();
			}
		}

		// Token: 0x040000D2 RID: 210
		internal ButtonBarGroupCollection a;

		// Token: 0x040000D3 RID: 211
		private Cursor a;

		// Token: 0x040000D4 RID: 212
		private object a;

		// Token: 0x040000D5 RID: 213
		private string a = global::a.a("");

		// Token: 0x040000D6 RID: 214
		internal int a;

		// Token: 0x040000D7 RID: 215
		private string b = string.Empty;

		// Token: 0x040000D8 RID: 216
		private ButtonBarView a = ButtonBarView.LargeIcons;

		// Token: 0x040000D9 RID: 217
		private Alignment a;

		// Token: 0x040000DA RID: 218
		private Alignment b;

		// Token: 0x040000DB RID: 219
		private bool a = true;

		// Token: 0x040000DC RID: 220
		private bool b = true;

		// Token: 0x040000DD RID: 221
		internal ItemState a;

		// Token: 0x040000DE RID: 222
		private Rectangle a;

		// Token: 0x040000DF RID: 223
		private ButtonBarItemCollection a;

		// Token: 0x040000E0 RID: 224
		private Icon a;

		// Token: 0x040000E1 RID: 225
		private Image a;

		// Token: 0x040000E2 RID: 226
		private int b = -1;

		// Token: 0x040000E3 RID: 227
		private string c = global::a.a("");

		// Token: 0x040000E4 RID: 228
		private int c = -1;

		// Token: 0x040000E5 RID: 229
		private string d = global::a.a("");

		// Token: 0x040000E6 RID: 230
		private int d = -1;

		// Token: 0x040000E7 RID: 231
		private string e = global::a.a("");

		// Token: 0x040000E8 RID: 232
		private string f = global::a.a("");

		// Token: 0x040000E9 RID: 233
		private string g = global::a.a("");

		// Token: 0x040000EA RID: 234
		private bool c;

		// Token: 0x040000EB RID: 235
		private Image b;

		// Token: 0x040000EC RID: 236
		private ImageDrawMode a;

		// Token: 0x040000ED RID: 237
		internal bool d;

		// Token: 0x040000EE RID: 238
		private ButtonBarContainerControl a;

		// Token: 0x040000EF RID: 239
		private ButtonBarFormatStyle a;

		// Token: 0x040000F0 RID: 240
		private ButtonBarStateStyles a;

		// Token: 0x040000F1 RID: 241
		private ButtonBarFormatStyle b;

		// Token: 0x040000F2 RID: 242
		private ButtonBarStateStyles b;

		// Token: 0x040000F3 RID: 243
		private ButtonBarFormatStyle c;
	}
}
