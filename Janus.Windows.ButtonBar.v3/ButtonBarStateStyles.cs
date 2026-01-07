using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000025 RID: 37
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class ButtonBarStateStyles : IJanusXmlLayoutsSupport
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060003CF RID: 975 RVA: 0x0001A4FE File Offset: 0x000186FE
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0001A501 File Offset: 0x00018701
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x0001A504 File Offset: 0x00018704
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0001A508 File Offset: 0x00018708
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

		// Token: 0x060003D3 RID: 979 RVA: 0x0001A5B8 File Offset: 0x000187B8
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

		// Token: 0x060003D4 RID: 980 RVA: 0x0001A69C File Offset: 0x0001889C
		internal ButtonBarStateStyles(JNSG owner)
		{
			this.a = owner;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0001A6AB File Offset: 0x000188AB
		internal ButtonBarStateStyles(JNSG owner, ButtonBarFormatStyle formatStyle, ButtonBarFormatStyle hotFormatStyle, ButtonBarFormatStyle selectedFormatStyle) : this(owner)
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

		// Token: 0x060003D6 RID: 982 RVA: 0x0001A6D4 File Offset: 0x000188D4
		public ButtonBarStateStyles()
		{
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0001A6DC File Offset: 0x000188DC
		internal ButtonBarStateStyles(ButtonBarStateStyles baseStyles)
		{
			this.a = null;
			this.d = new ButtonBarFormatStyle(baseStyles.SelectedFormatStyle);
			this.c = new ButtonBarFormatStyle(baseStyles.DisabledFormatStyle);
			this.a = new ButtonBarFormatStyle(baseStyles.FormatStyle);
			this.b = new ButtonBarFormatStyle(baseStyles.HotFormatStyle);
			this.e = new ButtonBarFormatStyle(baseStyles.PressedFormatStyle);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0001A74C File Offset: 0x0001894C
		internal ButtonBarStateStyles a(ButtonBarStateStyles A_1)
		{
			ButtonBarStateStyles buttonBarStateStyles = new ButtonBarStateStyles(this);
			if (!A_1.SelectedFormatStyle.a())
			{
				buttonBarStateStyles.d = buttonBarStateStyles.SelectedFormatStyle.a(A_1.SelectedFormatStyle);
			}
			if (!A_1.PressedFormatStyle.a())
			{
				buttonBarStateStyles.e = buttonBarStateStyles.PressedFormatStyle.a(A_1.PressedFormatStyle);
			}
			if (!A_1.DisabledFormatStyle.a())
			{
				buttonBarStateStyles.c = buttonBarStateStyles.DisabledFormatStyle.a(A_1.DisabledFormatStyle);
			}
			if (!A_1.FormatStyle.a())
			{
				buttonBarStateStyles.a = buttonBarStateStyles.FormatStyle.a(A_1.FormatStyle);
			}
			if (!A_1.HotFormatStyle.a())
			{
				buttonBarStateStyles.b = buttonBarStateStyles.HotFormatStyle.a(A_1.HotFormatStyle);
			}
			return buttonBarStateStyles;
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x0001A815 File Offset: 0x00018A15
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the items.")]
		public ButtonBarFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ButtonBarFormatStyle(this.a);
				}
				return this.a;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0001A836 File Offset: 0x00018A36
		[Description("Represent the format style used to draw the items when the mouse is over them.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ButtonBarFormatStyle HotFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new ButtonBarFormatStyle(this.a);
				}
				return this.b;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0001A857 File Offset: 0x00018A57
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the disabled items.")]
		public ButtonBarFormatStyle DisabledFormatStyle
		{
			get
			{
				if (this.c == null)
				{
					this.c = new ButtonBarFormatStyle(this.a);
				}
				return this.c;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0001A878 File Offset: 0x00018A78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the selected items.")]
		public ButtonBarFormatStyle SelectedFormatStyle
		{
			get
			{
				if (this.d == null)
				{
					this.d = new ButtonBarFormatStyle(this.a);
				}
				return this.d;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0001A899 File Offset: 0x00018A99
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the items when they are pressed or when the item is selected and the mouse is over them.")]
		public ButtonBarFormatStyle PressedFormatStyle
		{
			get
			{
				if (this.e == null)
				{
					this.e = new ButtonBarFormatStyle(this.a);
				}
				return this.e;
			}
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0001A8BC File Offset: 0x00018ABC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return (this.c != null && !this.c.a()) || (this.a != null && !this.a.a()) || (this.b != null && !this.b.a()) || (this.e != null && !this.e.a()) || (this.d != null && !this.d.a());
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0001A940 File Offset: 0x00018B40
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			if (this.c != null)
			{
				this.c.a(ButtonBarStyle.Default);
				this.c.Reset();
			}
			if (this.a != null)
			{
				this.a.a(ButtonBarStyle.Default);
				this.a.Reset();
			}
			if (this.b != null)
			{
				this.b.a(ButtonBarStyle.Default);
				this.b.Reset();
			}
			if (this.e != null)
			{
				this.e.a(ButtonBarStyle.Default);
				this.e.Reset();
			}
			if (this.d != null)
			{
				this.d.a(ButtonBarStyle.Default);
				this.d.Reset();
			}
			if (this.a != null && this.a.ButtonBar != null)
			{
				this.a.ButtonBar.a(false);
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0001AA10 File Offset: 0x00018C10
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

		// Token: 0x040001B2 RID: 434
		internal JNSG a;

		// Token: 0x040001B3 RID: 435
		private ButtonBarFormatStyle a;

		// Token: 0x040001B4 RID: 436
		private ButtonBarFormatStyle b;

		// Token: 0x040001B5 RID: 437
		private ButtonBarFormatStyle c;

		// Token: 0x040001B6 RID: 438
		private ButtonBarFormatStyle d;

		// Token: 0x040001B7 RID: 439
		private ButtonBarFormatStyle e;
	}
}
