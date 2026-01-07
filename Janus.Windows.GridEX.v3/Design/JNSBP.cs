using System;
using System.ComponentModel;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000104 RID: 260
	internal class JNSBP : ICustomTypeDescriptor
	{
		// Token: 0x06001808 RID: 6152 RVA: 0x00095564 File Offset: 0x00093764
		internal JNSBP(GridEXColumn column)
		{
			this.a = column;
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x00095573 File Offset: 0x00093773
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this.a);
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x00095580 File Offset: 0x00093780
		string ICustomTypeDescriptor.GetClassName()
		{
			return global::a.a("ᒰᓛᓒᓍᒮᓁᒬᓘᓕᓞᓖᓗ");
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x0009558C File Offset: 0x0009378C
		string ICustomTypeDescriptor.GetComponentName()
		{
			return string.Concat(new object[]
			{
				global::a.a("ᒬᓘᓕᓞᓖᓗᓄ"),
				this.a.Index,
				global::a.a("ᓆᒉᒖᒉᒐ"),
				this.a.Key,
				global::a.a("ᒐ")
			});
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x000955EE File Offset: 0x000937EE
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return TypeDescriptor.GetConverter(this.a);
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x000955FB File Offset: 0x000937FB
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this.a);
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x00095608 File Offset: 0x00093808
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return TypeDescriptor.GetProperties(this.a).Find(global::a.a("ᒬᓊᓙᓝᓒᓘᓗ"), true);
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x00095625 File Offset: 0x00093825
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this.a, editorBaseType);
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x00095633 File Offset: 0x00093833
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this.a, attributes);
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x00095641 File Offset: 0x00093841
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return TypeDescriptor.GetEvents(this.a);
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x0009564E File Offset: 0x0009384E
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			return this.a();
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x00095656 File Offset: 0x00093856
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return this.a();
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x00095660 File Offset: 0x00093860
		private PropertyDescriptorCollection a()
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(this.a);
			return new PropertyDescriptorCollection(new PropertyDescriptor[]
			{
				properties[global::a.a("ᒬᓊᓙᓝᓒᓘᓗ")],
				properties[global::a.a("ᒬᓘᓕᒼᓙᓊᓗ")],
				properties[global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒬᓘᓕᓞᓖᓗ")],
				properties[global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒻᓘᓠ")],
				properties[global::a.a("ᒱᓎᓊᓍᓎᓛᒪᓕᓒᓐᓗᓖᓎᓗᓝ")],
				properties[global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎ")],
				properties[global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ")],
				properties[global::a.a("ᒱᓎᓊᓍᓎᓛᒵᓒᓗᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ")],
				properties[global::a.a("ᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎ")],
				properties[global::a.a("ᒻᓘᓠᒼᓙᓊᓗ")]
			});
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x00095748 File Offset: 0x00093948
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this.a;
		}

		// Token: 0x04000949 RID: 2377
		private GridEXColumn a;
	}
}
