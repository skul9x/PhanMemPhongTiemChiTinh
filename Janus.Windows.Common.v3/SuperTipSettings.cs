using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common.Design;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Common
{
	// Token: 0x0200000A RID: 10
	[TypeConverter(typeof(SuperTipSettingsConverter))]
	[Editor(typeof(SuperTipSettingsEditor), typeof(UITypeEditor))]
	public class SuperTipSettings : IJanusXmlLayoutsSupport
	{
		// Token: 0x0600008E RID: 142 RVA: 0x000043A8 File Offset: 0x000033A8
		public SuperTipSettings()
		{
			this.a = global::a.a("");
			this.b = global::a.a("");
			this.c = global::a.a("");
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00004437 File Offset: 0x00003437
		// (set) Token: 0x06000090 RID: 144 RVA: 0x0000443F File Offset: 0x0000343F
		[DefaultValue("")]
		[Description("The text to display as tool tip for a control.")]
		public string Text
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004448 File Offset: 0x00003448
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00004450 File Offset: 0x00003450
		public IImageListProvider ImageListProvider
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004459 File Offset: 0x00003459
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00004461 File Offset: 0x00003461
		[DefaultValue(false)]
		[Description("Determines whether the Text in a tooltip should be wrapped or treated as a single line.")]
		public bool WordWrap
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000095 RID: 149 RVA: 0x0000446A File Offset: 0x0000346A
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00004472 File Offset: 0x00003472
		[DefaultValue("")]
		[Description("The text displayed as the header in a tool tip.")]
		public string HeaderText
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0000447B File Offset: 0x0000347B
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00004483 File Offset: 0x00003483
		[DefaultValue("")]
		[Description("The text displayed as the footer in a tool tip.")]
		public string FooterText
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

		// Token: 0x06000099 RID: 153 RVA: 0x0000448C File Offset: 0x0000348C
		private bool a()
		{
			return this.a == null && this.a == -1 && this.d.Length == 0;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000044AF File Offset: 0x000034AF
		private bool b()
		{
			return this.b == null && this.c == -1 && this.f.Length == 0;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000044D2 File Offset: 0x000034D2
		private bool c()
		{
			return this.c == null && this.b == -1 && this.e.Length == 0;
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600009C RID: 156 RVA: 0x000044F8 File Offset: 0x000034F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public bool IsEmpty
		{
			get
			{
				return string.IsNullOrEmpty(this.a) && string.IsNullOrEmpty(this.b) && string.IsNullOrEmpty(this.c) && this.a() && this.b() && this.c();
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004544 File Offset: 0x00003544
		internal bool d()
		{
			return string.IsNullOrEmpty(this.b) && string.IsNullOrEmpty(this.c) && this.b() && this.c();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004570 File Offset: 0x00003570
		internal Image a(JanusSuperTip A_1)
		{
			ImageList imageList = this.a(A_1);
			if (this.a != null)
			{
				return this.a;
			}
			if (this.d.Length > 0)
			{
				if (imageList != null && imageList.Images.ContainsKey(this.d))
				{
					return imageList.Images[this.d];
				}
			}
			else if (imageList != null && this.a >= 0 && this.a < imageList.Images.Count)
			{
				return imageList.Images[this.a];
			}
			return null;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000045FC File Offset: 0x000035FC
		internal ImageList a(JanusSuperTip A_1)
		{
			if (this.ImageListProvider != null && this.ImageListProvider.ImageList != null)
			{
				return this.ImageListProvider.ImageList;
			}
			if (A_1 != null)
			{
				return A_1.ImageList;
			}
			return null;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000462C File Offset: 0x0000362C
		internal Image b(JanusSuperTip A_1)
		{
			ImageList imageList = this.a(A_1);
			if (this.b != null)
			{
				return this.b;
			}
			if (this.f.Length > 0)
			{
				if (imageList != null && imageList.Images.ContainsKey(this.f))
				{
					return imageList.Images[this.f];
				}
			}
			else if (imageList != null && this.c >= 0 && this.c < imageList.Images.Count)
			{
				return imageList.Images[this.c];
			}
			return null;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000046B8 File Offset: 0x000036B8
		internal Image c(JanusSuperTip A_1)
		{
			ImageList imageList = this.a(A_1);
			if (this.c != null)
			{
				return this.c;
			}
			if (this.e.Length > 0)
			{
				if (imageList != null && imageList.Images.ContainsKey(this.e))
				{
					return imageList.Images[this.e];
				}
			}
			else if (imageList != null && this.b >= 0 && this.b < imageList.Images.Count)
			{
				return imageList.Images[this.b];
			}
			return null;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00004744 File Offset: 0x00003744
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x0000474C File Offset: 0x0000374C
		[DefaultValue(ToolTipStyle.Office2007)]
		[Description("Specifies the visual style of a tool tip.")]
		public ToolTipStyle ToolTipStyle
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00004755 File Offset: 0x00003755
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x0000475D File Offset: 0x0000375D
		[Description("Specifies the Image displayed in a tool tip.")]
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
					if (this.a != null)
					{
						this.a = -1;
						this.d = global::a.a("");
					}
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000478E File Offset: 0x0000378E
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00004796 File Offset: 0x00003796
		[Description("The ImageList index of the image displayed in a tool tip.")]
		[DefaultValue(-1)]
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
					if (this.a >= 0)
					{
						this.d = global::a.a("");
						this.a = null;
					}
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x000047C8 File Offset: 0x000037C8
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x000047D0 File Offset: 0x000037D0
		[DefaultValue("")]
		[Description("The key of the image displayed in a tool tip.")]
		public string ImageKey
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.d != value)
				{
					this.d = value;
					if (this.d.Length > 0)
					{
						this.a = -1;
						this.a = null;
					}
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000AA RID: 170 RVA: 0x0000481D File Offset: 0x0000381D
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00004825 File Offset: 0x00003825
		[DefaultValue(null)]
		[Description("Specifies the Image displayed in the header of a tool tip.")]
		public Image HeaderImage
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
					if (this.b != null)
					{
						this.c = -1;
						this.f = global::a.a("");
					}
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00004856 File Offset: 0x00003856
		// (set) Token: 0x060000AD RID: 173 RVA: 0x0000485E File Offset: 0x0000385E
		[Description("Specifies the Image displayed in the footer of a tool tip.")]
		[DefaultValue(null)]
		public Image FooterImage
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
					if (this.c != null)
					{
						this.b = -1;
						this.e = global::a.a("");
					}
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000AE RID: 174 RVA: 0x0000488F File Offset: 0x0000388F
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00004897 File Offset: 0x00003897
		[DefaultValue(-1)]
		[Description("The ImageList index of the image displayed in the footer of a tool tip.")]
		public int FooterImageIndex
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
					if (this.b >= 0)
					{
						this.e = global::a.a("");
						this.c = null;
					}
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000048C9 File Offset: 0x000038C9
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x000048D4 File Offset: 0x000038D4
		[DefaultValue("")]
		[Description("The key of the image displayed in the footer of a tool tip.")]
		public string FooterImageKey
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
					if (this.e.Length > 0)
					{
						this.b = -1;
						this.c = null;
					}
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00004921 File Offset: 0x00003921
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00004929 File Offset: 0x00003929
		[Description("The ImageList index of the image displayed in the header of a tool tip.")]
		[DefaultValue(-1)]
		public int HeaderImageIndex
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
					if (this.c >= 0)
					{
						this.f = global::a.a("");
						this.b = null;
					}
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x0000495B File Offset: 0x0000395B
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00004964 File Offset: 0x00003964
		[Description("The key of the image displayed in the header of a tool tip.")]
		[DefaultValue("")]
		public string HeaderImageKey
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
					if (this.f.Length > 0)
					{
						this.c = -1;
						this.b = null;
					}
				}
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000049B4 File Offset: 0x000039B4
		public SuperTipSettings Clone()
		{
			return new SuperTipSettings
			{
				c = this.c,
				b = this.b,
				e = this.e,
				c = this.c,
				b = this.b,
				c = this.c,
				f = this.f,
				b = this.b,
				a = this.a,
				a = this.a,
				d = this.d,
				a = this.a,
				a = this.a,
				a = this.a
			};
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004A70 File Offset: 0x00003A70
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter janusWriter)
		{
			if (this.c != null)
			{
				janusWriter.AddValue(global::a.a("ᒯᓘᓘᓝᓎᓛᒲᓖᓊᓐᓎ"), this.c);
			}
			if (this.b != -1)
			{
				janusWriter.AddValue(global::a.a("ᒯᓘᓘᓝᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.b);
			}
			if (this.e.Length > 0)
			{
				janusWriter.AddValue(global::a.a("ᒯᓘᓘᓝᓎᓛᒲᓖᓊᓐᓎᒴᓎᓢ"), this.e);
			}
			if (this.c.Length > 0)
			{
				janusWriter.AddValue(global::a.a("ᒯᓘᓘᓝᓎᓛᒽᓎᓡᓝ"), this.c);
			}
			if (this.b != null)
			{
				janusWriter.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎ"), this.b);
			}
			if (this.c != -1)
			{
				janusWriter.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.c);
			}
			if (this.f.Length > 0)
			{
				janusWriter.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒴᓎᓢ"), this.f);
			}
			if (this.b.Length > 0)
			{
				janusWriter.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒽᓎᓡᓝ"), this.b);
			}
			if (this.a != null)
			{
				janusWriter.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.a != -1)
			{
				janusWriter.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.d.Length > 0)
			{
				janusWriter.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.d);
			}
			if (this.a.Length > 0)
			{
				janusWriter.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.a);
			}
			if (this.a != ToolTipStyle.Office2007)
			{
				janusWriter.AddValue(global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a)
			{
				janusWriter.AddValue(global::a.a("ᓀᓘᓛᓍᓀᓛᓊᓙ"), this.a);
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00004C64 File Offset: 0x00003C64
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader janusReader)
		{
			this.c = (Image)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒯᓘᓘᓝᓎᓛᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.b = (int)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒯᓘᓘᓝᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.e = (string)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒯᓘᓘᓝᓎᓛᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.c = (string)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒯᓘᓘᓝᓎᓛᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.b = (Image)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.c = (int)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.f = (string)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.b = (string)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒱᓎᓊᓍᓎᓛᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.a = (Image)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (int)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.d = (string)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (string)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.a = (ToolTipStyle)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒼᓝᓢᓕᓎ"), typeof(ToolTipStyle), ToolTipStyle.Office2007);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(janusReader, global::a.a("ᓀᓘᓛᓍᓀᓛᓊᓙ"), typeof(bool), false);
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00004ED4 File Offset: 0x00003ED4
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00004ED7 File Offset: 0x00003ED7
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00004EDA File Offset: 0x00003EDA
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("");
			}
		}

		// Token: 0x04000038 RID: 56
		private IImageListProvider a;

		// Token: 0x04000039 RID: 57
		private string a;

		// Token: 0x0400003A RID: 58
		private string b;

		// Token: 0x0400003B RID: 59
		private string c;

		// Token: 0x0400003C RID: 60
		private bool a;

		// Token: 0x0400003D RID: 61
		private ToolTipStyle a = ToolTipStyle.Office2007;

		// Token: 0x0400003E RID: 62
		private Image a;

		// Token: 0x0400003F RID: 63
		private int a = -1;

		// Token: 0x04000040 RID: 64
		private string d = global::a.a("");

		// Token: 0x04000041 RID: 65
		private Image b;

		// Token: 0x04000042 RID: 66
		private Image c;

		// Token: 0x04000043 RID: 67
		private int b = -1;

		// Token: 0x04000044 RID: 68
		private string e = global::a.a("");

		// Token: 0x04000045 RID: 69
		private int c = -1;

		// Token: 0x04000046 RID: 70
		private string f = global::a.a("");
	}
}
