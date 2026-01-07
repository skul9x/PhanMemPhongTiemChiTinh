using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI
{
	// Token: 0x0200001E RID: 30
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class UIStateStyles : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x00022A05 File Offset: 0x00020C05
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00022A08 File Offset: 0x00020C08
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x00022A0B File Offset: 0x00020C0B
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00022A10 File Offset: 0x00020C10
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.c = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.c != null)
			{
				this.c.a = this.a;
			}
			this.a = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.a != null)
			{
				this.a.a = this.a;
			}
			this.b = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒱᓘᓝᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.b != null)
			{
				this.b.a = this.a;
			}
			this.e = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓛᓎᓜᓜᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.e != null)
			{
				this.e.a = this.a;
			}
			this.d = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.d != null)
			{
				this.d.a = this.a;
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00022B58 File Offset: 0x00020D58
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.c != null && !this.c.b())
			{
				info.AddValue(global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.a != null && !this.a.b())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.b != null && !this.b.b())
			{
				info.AddValue(global::a.a("ᒱᓘᓝᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.e != null && !this.e.b())
			{
				info.AddValue(global::a.a("ᒹᓛᓎᓜᓜᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.e);
			}
			if (this.d != null && !this.d.b())
			{
				info.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.d);
			}
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00022C3C File Offset: 0x00020E3C
		internal UIStateStyles(IFormatStyleOwner owner)
		{
			this.a = owner;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00022C4B File Offset: 0x00020E4B
		public UIStateStyles()
		{
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00022C54 File Offset: 0x00020E54
		internal UIStateStyles(UIStateStyles baseStyles)
		{
			this.a = null;
			this.d = new UIFormatStyle(baseStyles.SelectedFormatStyle);
			this.c = new UIFormatStyle(baseStyles.DisabledFormatStyle);
			this.a = new UIFormatStyle(baseStyles.FormatStyle);
			this.b = new UIFormatStyle(baseStyles.HotFormatStyle);
			this.e = new UIFormatStyle(baseStyles.PressedFormatStyle);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00022CC4 File Offset: 0x00020EC4
		internal UIStateStyles a(UIStateStyles A_1)
		{
			UIStateStyles uistateStyles = new UIStateStyles(this);
			if (!A_1.SelectedFormatStyle.a())
			{
				uistateStyles.d = uistateStyles.SelectedFormatStyle.a(A_1.SelectedFormatStyle);
			}
			if (!A_1.PressedFormatStyle.a())
			{
				uistateStyles.e = uistateStyles.PressedFormatStyle.a(A_1.PressedFormatStyle);
			}
			if (!A_1.DisabledFormatStyle.a())
			{
				uistateStyles.c = uistateStyles.DisabledFormatStyle.a(A_1.DisabledFormatStyle);
			}
			if (!A_1.FormatStyle.a())
			{
				uistateStyles.a = uistateStyles.FormatStyle.a(A_1.FormatStyle);
			}
			if (!A_1.HotFormatStyle.a())
			{
				uistateStyles.b = uistateStyles.HotFormatStyle.a(A_1.HotFormatStyle);
			}
			return uistateStyles;
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x00022D8D File Offset: 0x00020F8D
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the items.")]
		public UIFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIFormatStyle(this.a);
				}
				return this.a;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00022DAE File Offset: 0x00020FAE
		[Description("Represent the format style used to draw the items when the mouse is over them.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle HotFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new UIFormatStyle(this.a);
				}
				return this.b;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x00022DCF File Offset: 0x00020FCF
		[Description("Represent the format style used to draw the disabled items.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle DisabledFormatStyle
		{
			get
			{
				if (this.c == null)
				{
					this.c = new UIFormatStyle(this.a);
				}
				return this.c;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00022DF0 File Offset: 0x00020FF0
		[Description("Represent the format style used to draw the selected items.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle SelectedFormatStyle
		{
			get
			{
				if (this.d == null)
				{
					this.d = new UIFormatStyle(this.a);
				}
				return this.d;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x00022E11 File Offset: 0x00021011
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the items when they are pressed or when the item is selected and the mouse is over them.")]
		public UIFormatStyle PressedFormatStyle
		{
			get
			{
				if (this.e == null)
				{
					this.e = new UIFormatStyle(this.a);
				}
				return this.e;
			}
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00022E34 File Offset: 0x00021034
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return (this.c != null && !this.c.b()) || (this.a != null && !this.a.b()) || (this.b != null && !this.b.b()) || (this.e != null && !this.e.b()) || (this.d != null && !this.d.b());
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00022EB5 File Offset: 0x000210B5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.c = null;
			this.a = null;
			this.b = null;
			this.e = null;
			this.d = null;
			if (this.a != null)
			{
				this.a.PropertyChange();
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00022EF0 File Offset: 0x000210F0
		internal void a()
		{
			if (this.a != null)
			{
				this.a.b();
			}
			if (this.b != null)
			{
				this.b.b();
			}
			if (this.d != null)
			{
				this.d.b();
			}
			if (this.c != null)
			{
				this.c.b();
			}
		}

		// Token: 0x040001F3 RID: 499
		internal IFormatStyleOwner a;

		// Token: 0x040001F4 RID: 500
		private UIFormatStyle a;

		// Token: 0x040001F5 RID: 501
		private UIFormatStyle b;

		// Token: 0x040001F6 RID: 502
		private UIFormatStyle c;

		// Token: 0x040001F7 RID: 503
		private UIFormatStyle d;

		// Token: 0x040001F8 RID: 504
		private UIFormatStyle e;
	}
}
