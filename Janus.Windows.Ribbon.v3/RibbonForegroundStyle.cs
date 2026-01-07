using System;
using System.ComponentModel;
using System.Drawing;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000012 RID: 18
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class RibbonForegroundStyle : IJanusXmlLayoutsSupport
	{
		// Token: 0x060003B3 RID: 947 RVA: 0x00011570 File Offset: 0x0000F770
		internal RibbonForegroundStyle(JNSB owner)
		{
			this.a = Color.Empty;
			this.a = owner;
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0001158A File Offset: 0x0000F78A
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x00011594 File Offset: 0x0000F794
		[DefaultValue(null)]
		[Description("Indicate whether the Font object used is bold.")]
		public bool? FontBold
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

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x000115DF File Offset: 0x0000F7DF
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x000115E8 File Offset: 0x0000F7E8
		[DefaultValue(null)]
		[Description("Indicates whether the Font object used is italic.")]
		public bool? FontItalic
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
					this.a();
				}
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00011633 File Offset: 0x0000F833
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x0001163C File Offset: 0x0000F83C
		[DefaultValue(null)]
		[Description("Indicates whether the Font object used is underlined.")]
		public bool? FontUnderline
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
					this.a();
				}
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00011687 File Offset: 0x0000F887
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00011690 File Offset: 0x0000F890
		[Description("Indicates whether the Font specifies a horizontal line through the font.")]
		[DefaultValue(null)]
		public bool? FontStrikeout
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
					this.a();
				}
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003BC RID: 956 RVA: 0x000116DB File Offset: 0x0000F8DB
		// (set) Token: 0x060003BD RID: 957 RVA: 0x000116E3 File Offset: 0x0000F8E3
		[Description("The foreground color for this RibbonForegroundStyle.")]
		public Color ForeColor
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

		// Token: 0x060003BE RID: 958 RVA: 0x00011700 File Offset: 0x0000F900
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00011710 File Offset: 0x0000F910
		public void ResetForeColor()
		{
			this.ForeColor = Color.Empty;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0001171D File Offset: 0x0000F91D
		private void a()
		{
			if (this.a != null)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00011734 File Offset: 0x0000F934
		internal RibbonForegroundStyle a(JNSB A_1)
		{
			return new RibbonForegroundStyle(A_1)
			{
				a = this.a,
				b = this.b,
				d = this.d,
				c = this.c,
				a = this.a
			};
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00011785 File Offset: 0x0000F985
		internal Color a(Color A_1, Color A_2, bool A_3)
		{
			if (!A_3)
			{
				return A_2;
			}
			if (!this.a.IsEmpty)
			{
				return this.a;
			}
			return A_1;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x000117A4 File Offset: 0x0000F9A4
		internal Font a(Font A_1)
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a != null || this.b != null || this.d != null || this.c == null)
			{
				this.a(A_1);
				return this.a;
			}
			return A_1;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00011804 File Offset: 0x0000FA04
		private void a(Font A_1)
		{
			FontStyle fontStyle = FontStyle.Regular;
			bool flag;
			if (this.a == null)
			{
				flag = A_1.Bold;
			}
			else
			{
				flag = (this.a.Value && this.a.Value);
			}
			bool flag2;
			if (this.b == null)
			{
				flag2 = A_1.Italic;
			}
			else
			{
				flag2 = (this.b.Value && this.b.Value);
			}
			bool flag3;
			if (this.d == null)
			{
				flag3 = A_1.Strikeout;
			}
			else
			{
				flag3 = (this.d.Value && this.d.Value);
			}
			bool flag4;
			if (this.c == null)
			{
				flag4 = A_1.Underline;
			}
			else
			{
				flag4 = (this.c.Value && this.c.Value);
			}
			if (flag)
			{
				fontStyle |= FontStyle.Bold;
			}
			if (flag2)
			{
				fontStyle |= FontStyle.Italic;
			}
			if (flag3)
			{
				fontStyle |= FontStyle.Strikeout;
			}
			if (flag4)
			{
				fontStyle |= FontStyle.Underline;
			}
			this.a = new Font(A_1.Name, A_1.Size, fontStyle);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0001191D File Offset: 0x0000FB1D
		internal void b()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001193C File Offset: 0x0000FB3C
		internal bool a()
		{
			return this.a != null || this.b != null || this.d != null || this.c != null || !this.a.IsEmpty;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00011998 File Offset: 0x0000FB98
		internal void c()
		{
			this.a = Color.Empty;
			this.a = null;
			this.b = null;
			this.d = null;
			this.c = null;
			this.a();
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x000119E6 File Offset: 0x0000FBE6
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x000119E9 File Offset: 0x0000FBE9
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003CA RID: 970 RVA: 0x000119EC File Offset: 0x0000FBEC
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000119F0 File Offset: 0x0000FBF0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			object propertyValue = JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), typeof(bool), null);
			if (propertyValue != null)
			{
				this.a = new bool?((bool)propertyValue);
			}
			else
			{
				this.a = null;
			}
			object propertyValue2 = JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓘᓗᓝᒲᓝᓊᓕᓒᓌ"), typeof(bool), null);
			if (propertyValue2 != null)
			{
				this.b = new bool?((bool)propertyValue2);
			}
			else
			{
				this.b = null;
			}
			object propertyValue3 = JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓘᓗᓝᒼᓝᓛᓒᓔᓎᓘᓞᓝ"), typeof(bool), null);
			if (propertyValue3 != null)
			{
				this.d = new bool?((bool)propertyValue3);
			}
			else
			{
				this.d = null;
			}
			object propertyValue4 = JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓘᓗᓝᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), typeof(bool), null);
			if (propertyValue4 != null)
			{
				this.c = new bool?((bool)propertyValue4);
			}
			else
			{
				this.c = null;
			}
			this.a = (Color)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00011B24 File Offset: 0x0000FD24
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter writer)
		{
			if (!this.a.IsEmpty)
			{
				writer.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.a != null)
			{
				writer.AddValue(global::a.a("ᒯᓘᓗᓝᒫᓘᓕᓍ"), this.a.Value);
			}
			if (this.b != null)
			{
				writer.AddValue(global::a.a("ᒯᓘᓗᓝᒲᓝᓊᓕᓒᓌ"), this.b.Value);
			}
			if (this.d != null)
			{
				writer.AddValue(global::a.a("ᒯᓘᓗᓝᒼᓝᓛᓒᓔᓎᓘᓞᓝ"), this.d.Value);
			}
			if (this.c != null)
			{
				writer.AddValue(global::a.a("ᒯᓘᓗᓝᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), this.c.Value);
			}
		}

		// Token: 0x04000125 RID: 293
		private bool? a;

		// Token: 0x04000126 RID: 294
		private bool? b;

		// Token: 0x04000127 RID: 295
		private bool? c;

		// Token: 0x04000128 RID: 296
		private bool? d;

		// Token: 0x04000129 RID: 297
		private Color a;

		// Token: 0x0400012A RID: 298
		private JNSB a;

		// Token: 0x0400012B RID: 299
		private Font a;
	}
}
