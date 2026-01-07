using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x0200000C RID: 12
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class ExplorerBarStateStyles : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00011DA8 File Offset: 0x0000FFA8
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00011DAB File Offset: 0x0000FFAB
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00011DAE File Offset: 0x0000FFAE
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00011DB4 File Offset: 0x0000FFB4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			PropertyValue propertyValue = reader[global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.DisabledFormatStyle);
			}
			propertyValue = reader[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.FormatStyle);
			}
			propertyValue = reader[global::a.a("ᒱᓘᓝᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.HotFormatStyle);
			}
			propertyValue = reader[global::a.a("ᒹᓛᓎᓜᓜᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.PressedFormatStyle);
			}
			propertyValue = reader[global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.SelectedFormatStyle);
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00011E64 File Offset: 0x00010064
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.c != null && !this.c.a())
			{
				info.AddValue(global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.a != null && !this.a.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.b != null && !this.b.a())
			{
				info.AddValue(global::a.a("ᒱᓘᓝᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.e != null && !this.e.a())
			{
				info.AddValue(global::a.a("ᒹᓛᓎᓜᓜᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.e);
			}
			if (this.d != null && !this.d.a())
			{
				info.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.d);
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00011F48 File Offset: 0x00010148
		internal ExplorerBarStateStyles(JNSA owner)
		{
			this.a = owner;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00011F57 File Offset: 0x00010157
		internal ExplorerBarStateStyles(JNSA owner, ExplorerBarFormatStyle formatStyle, ExplorerBarFormatStyle hotFormatStyle, ExplorerBarFormatStyle selectedFormatStyle) : this(owner)
		{
			if (formatStyle != null)
			{
				this.a = formatStyle;
			}
			if (hotFormatStyle != null)
			{
				this.b = hotFormatStyle;
			}
			if (selectedFormatStyle != null)
			{
				this.d = selectedFormatStyle;
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00011F80 File Offset: 0x00010180
		public ExplorerBarStateStyles()
		{
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00011F88 File Offset: 0x00010188
		internal ExplorerBarStateStyles(ExplorerBarStateStyles baseStyles)
		{
			this.a = null;
			this.d = new ExplorerBarFormatStyle(baseStyles.SelectedFormatStyle);
			this.c = new ExplorerBarFormatStyle(baseStyles.DisabledFormatStyle);
			this.a = new ExplorerBarFormatStyle(baseStyles.FormatStyle);
			this.b = new ExplorerBarFormatStyle(baseStyles.HotFormatStyle);
			this.e = new ExplorerBarFormatStyle(baseStyles.PressedFormatStyle);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00011FF8 File Offset: 0x000101F8
		internal ExplorerBarStateStyles a(ExplorerBarStateStyles A_1)
		{
			ExplorerBarStateStyles explorerBarStateStyles = new ExplorerBarStateStyles(this);
			if (!A_1.SelectedFormatStyle.a())
			{
				explorerBarStateStyles.d = explorerBarStateStyles.SelectedFormatStyle.a(A_1.SelectedFormatStyle);
			}
			if (!A_1.PressedFormatStyle.a())
			{
				explorerBarStateStyles.e = explorerBarStateStyles.PressedFormatStyle.a(A_1.PressedFormatStyle);
			}
			if (!A_1.DisabledFormatStyle.a())
			{
				explorerBarStateStyles.c = explorerBarStateStyles.DisabledFormatStyle.a(A_1.DisabledFormatStyle);
			}
			if (!A_1.FormatStyle.a())
			{
				explorerBarStateStyles.a = explorerBarStateStyles.FormatStyle.a(A_1.FormatStyle);
			}
			if (!A_1.HotFormatStyle.a())
			{
				explorerBarStateStyles.b = explorerBarStateStyles.HotFormatStyle.a(A_1.HotFormatStyle);
			}
			return explorerBarStateStyles;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000278 RID: 632 RVA: 0x000120C1 File Offset: 0x000102C1
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the items.")]
		public ExplorerBarFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ExplorerBarFormatStyle(this.a);
				}
				return this.a;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000279 RID: 633 RVA: 0x000120E2 File Offset: 0x000102E2
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the items when the mouse is over them.")]
		public ExplorerBarFormatStyle HotFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new ExplorerBarFormatStyle(this.a);
				}
				return this.b;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00012103 File Offset: 0x00010303
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the disabled items.")]
		public ExplorerBarFormatStyle DisabledFormatStyle
		{
			get
			{
				if (this.c == null)
				{
					this.c = new ExplorerBarFormatStyle(this.a);
				}
				return this.c;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00012124 File Offset: 0x00010324
		[Description("Represent the format style used to draw the selected items.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ExplorerBarFormatStyle SelectedFormatStyle
		{
			get
			{
				if (this.d == null)
				{
					this.d = new ExplorerBarFormatStyle(this.a);
				}
				return this.d;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600027C RID: 636 RVA: 0x00012145 File Offset: 0x00010345
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the items when they are pressed or when the item is selected and the mouse is over them.")]
		public ExplorerBarFormatStyle PressedFormatStyle
		{
			get
			{
				if (this.e == null)
				{
					this.e = new ExplorerBarFormatStyle(this.a);
				}
				return this.e;
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00012168 File Offset: 0x00010368
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return (this.c != null && !this.c.a()) || (this.a != null && !this.a.a()) || (this.b != null && !this.b.a()) || (this.e != null && !this.e.a()) || (this.d != null && !this.d.a());
		}

		// Token: 0x0600027E RID: 638 RVA: 0x000121EC File Offset: 0x000103EC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			if (this.c != null)
			{
				this.c.Reset();
			}
			if (this.a != null)
			{
				this.a.Reset();
			}
			if (this.b != null)
			{
				this.b.Reset();
			}
			if (this.e != null)
			{
				this.e.Reset();
			}
			if (this.d != null)
			{
				this.d.Reset();
			}
			if (this.a != null && this.a.ExplorerBar != null)
			{
				this.a.ExplorerBar.m();
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00012280 File Offset: 0x00010480
		internal void a()
		{
			if (this.a != null)
			{
				this.a.d();
			}
			if (this.b != null)
			{
				this.b.d();
			}
			if (this.d != null)
			{
				this.d.d();
			}
			if (this.c != null)
			{
				this.c.d();
			}
		}

		// Token: 0x040000DD RID: 221
		internal JNSA a;

		// Token: 0x040000DE RID: 222
		private ExplorerBarFormatStyle a;

		// Token: 0x040000DF RID: 223
		private ExplorerBarFormatStyle b;

		// Token: 0x040000E0 RID: 224
		private ExplorerBarFormatStyle c;

		// Token: 0x040000E1 RID: 225
		private ExplorerBarFormatStyle d;

		// Token: 0x040000E2 RID: 226
		private ExplorerBarFormatStyle e;
	}
}
