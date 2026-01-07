using System;
using System.ComponentModel;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x0200001F RID: 31
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class UIPopupSettings : IFormatStyleOwner, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00022F49 File Offset: 0x00021149
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x00022F4C File Offset: 0x0002114C
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00022F4F File Offset: 0x0002114F
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00022F54 File Offset: 0x00021154
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒮᓖᓙᓝᓢ"), typeof(bool), true);
			this.b = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒪᓛᓎᓊᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			this.c = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓗᓏᓛᓎᓚᓞᓎᓗᓝᒲᓝᓎᓖᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			this.a = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓒᓍᓎᓋᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			this.a = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓒᓍᓎᓋᓊᓛᒿᓒᓜᓒᓋᓕᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓒᓍᓎᓋᓊᓛᓀᓒᓍᓝᓑ"), typeof(int), 24);
			this.a = null;
			PropertyValue propertyValue = reader[global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.StateStyles);
			}
			this.a = (VisualStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x000230A8 File Offset: 0x000212A8
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.b != null && !this.b.b())
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒪᓛᓎᓊᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.c != null && !this.c.b())
			{
				info.AddValue(global::a.a("ᒲᓗᓏᓛᓎᓚᓞᓎᓗᓝᒲᓝᓎᓖᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.a != null && !this.a.b())
			{
				info.AddValue(global::a.a("ᒼᓒᓍᓎᓋᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒼᓒᓍᓎᓋᓊᓛᒿᓒᓜᓒᓋᓕᓎ"), this.a);
			}
			if (this.a != 24)
			{
				info.AddValue(global::a.a("ᒼᓒᓍᓎᓋᓊᓛᓀᓒᓍᓝᓑ"), this.a);
			}
			if (this.a != null && this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.StateStyles);
			}
			if (this.a != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), this.a);
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒮᓖᓙᓝᓢ"), this.a);
			}
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x000231EF File Offset: 0x000213EF
		public UIPopupSettings()
		{
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00023206 File Offset: 0x00021406
		internal UIPopupSettings(JNSA owner) : this(owner, VisualStyle.Default, true)
		{
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00023211 File Offset: 0x00021411
		internal UIPopupSettings(JNSA owner, VisualStyle style, bool empty)
		{
			this.a = owner;
			this.a = empty;
			this.a = style;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00023240 File Offset: 0x00021440
		internal UIPopupSettings(UIPopupSettings baseSettings)
		{
			this.a = null;
			this.b = new UIFormatStyle(baseSettings.ImageAreaFormatStyle);
			this.c = new UIFormatStyle(baseSettings.InfrequentItemsFormatStyle);
			this.a = new UIFormatStyle(baseSettings.SidebarFormatStyle);
			this.a = baseSettings.a;
			this.a = baseSettings.a;
			this.a = new UIStateStyles(baseSettings.StateStyles);
			this.a = baseSettings.a;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x000232D4 File Offset: 0x000214D4
		internal UIPopupSettings a()
		{
			return new UIPopupSettings(this);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000232EC File Offset: 0x000214EC
		internal UIPopupSettings a(UIPopupSettings A_1, UIStateStyles A_2)
		{
			UIPopupSettings uipopupSettings = new UIPopupSettings(this);
			if (!A_1.ImageAreaFormatStyle.a())
			{
				uipopupSettings.b = uipopupSettings.InfrequentItemsFormatStyle.a(A_1.ImageAreaFormatStyle);
			}
			if (!A_1.InfrequentItemsFormatStyle.a())
			{
				uipopupSettings.c = uipopupSettings.InfrequentItemsFormatStyle.a(A_1.InfrequentItemsFormatStyle);
			}
			if (!A_1.SidebarFormatStyle.a())
			{
				uipopupSettings.a = uipopupSettings.a.a(A_1.SidebarFormatStyle);
			}
			if (A_1.a != VisualStyle.Default)
			{
				uipopupSettings.a = A_1.a();
			}
			if (A_1.SidebarVisible != InheritableBoolean.Default)
			{
				uipopupSettings.a = A_1.SidebarVisible;
			}
			if (A_1.a != 24)
			{
				uipopupSettings.a = A_1.a;
			}
			if (A_2 != null)
			{
				uipopupSettings.a = uipopupSettings.StateStyles.a(A_2);
			}
			uipopupSettings.a = uipopupSettings.a.a(A_1.StateStyles);
			return uipopupSettings;
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x000233D7 File Offset: 0x000215D7
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x000233DF File Offset: 0x000215DF
		[Description("Specifies whether a custom bar is displayed on the left side of the popup window.")]
		[DefaultValue(InheritableBoolean.Default)]
		public InheritableBoolean SidebarVisible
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
					this.b();
				}
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x000233F7 File Offset: 0x000215F7
		[Description("The format style properties used to draw the custom bar on the left side.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle SidebarFormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIFormatStyle(this);
				}
				return this.a;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x00023413 File Offset: 0x00021613
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the format style properties used to draw the background of the area where the images and checkboxes are displayed.")]
		public UIFormatStyle ImageAreaFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new UIFormatStyle(this);
				}
				return this.b;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0002342F File Offset: 0x0002162F
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x0002344B File Offset: 0x0002164B
		[Description("The format style properties used to draw the commands that are not frequently used.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle InfrequentItemsFormatStyle
		{
			get
			{
				if (this.c == null)
				{
					this.c = new UIFormatStyle(this);
				}
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.b();
				}
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x00023463 File Offset: 0x00021663
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x0002346B File Offset: 0x0002166B
		[Description("The width of the custom bar that will be displayed on the left of the popup window.")]
		[DefaultValue(24)]
		public int SidebarWidth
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
					this.b();
				}
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00023483 File Offset: 0x00021683
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object that holds the format styles used to draw the commands in their different states.")]
		public UIStateStyles StateStyles
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIStateStyles(this);
				}
				return this.a;
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0002349F File Offset: 0x0002169F
		internal VisualStyle a()
		{
			return this.a;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x000234A7 File Offset: 0x000216A7
		internal void a(VisualStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x000234B0 File Offset: 0x000216B0
		internal void a()
		{
			if (this.b != null)
			{
				this.b.b();
			}
			if (this.c != null)
			{
				this.c.b();
			}
			if (this.a != null)
			{
				this.a.b();
			}
			if (this.a != null)
			{
				this.a.a();
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00023509 File Offset: 0x00021709
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.b = null;
			this.c = null;
			this.a = null;
			this.a = InheritableBoolean.Default;
			this.a = 24;
			this.a = null;
			this.b();
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0002353C File Offset: 0x0002173C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return (this.b != null && !this.b.b()) || (this.c != null && !this.c.b()) || (this.a != null && !this.a.b()) || this.a != InheritableBoolean.Default || this.a != 24 || (this.a != null && this.a.ShouldSerialize());
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x000235BC File Offset: 0x000217BC
		private void b()
		{
			if (this.a != null)
			{
				this.a.OnInvalidateCommand();
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x000235D1 File Offset: 0x000217D1
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x000235D4 File Offset: 0x000217D4
		void IFormatStyleOwner.PropertyChange()
		{
			this.b();
		}

		// Token: 0x040001F9 RID: 505
		private bool a = true;

		// Token: 0x040001FA RID: 506
		internal JNSA a;

		// Token: 0x040001FB RID: 507
		private InheritableBoolean a;

		// Token: 0x040001FC RID: 508
		private UIFormatStyle a;

		// Token: 0x040001FD RID: 509
		private UIFormatStyle b;

		// Token: 0x040001FE RID: 510
		private UIFormatStyle c;

		// Token: 0x040001FF RID: 511
		private int a = 24;

		// Token: 0x04000200 RID: 512
		private UIStateStyles a;

		// Token: 0x04000201 RID: 513
		private VisualStyle a;
	}
}
