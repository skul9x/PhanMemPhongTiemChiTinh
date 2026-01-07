using System;
using System.ComponentModel;
using System.Windows.Forms;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000184 RID: 388
	internal class JNSDC : ICustomTypeDescriptor
	{
		// Token: 0x06001EF6 RID: 7926 RVA: 0x000C3172 File Offset: 0x000C1372
		internal JNSDC(UIPanelBase panel, string filter)
		{
			this.a = panel;
			this.a = filter;
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x000C3188 File Offset: 0x000C1388
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this.a);
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x000C3195 File Offset: 0x000C1395
		string ICustomTypeDescriptor.GetClassName()
		{
			return global::a.a("ᒾᒲᒹᓊᓗᓎᓕ");
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000C31A1 File Offset: 0x000C13A1
		string ICustomTypeDescriptor.GetComponentName()
		{
			return this.a.Name;
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x000C31AE File Offset: 0x000C13AE
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return TypeDescriptor.GetConverter(this.a);
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x000C31BB File Offset: 0x000C13BB
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this.a);
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x000C31C8 File Offset: 0x000C13C8
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x000C31CB File Offset: 0x000C13CB
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this.a, editorBaseType);
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x000C31D9 File Offset: 0x000C13D9
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this.a, attributes);
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x000C31E7 File Offset: 0x000C13E7
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return TypeDescriptor.GetEvents(this.a);
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x000C31F4 File Offset: 0x000C13F4
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			return this.a();
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x000C31FC File Offset: 0x000C13FC
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return this.a();
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x000C3204 File Offset: 0x000C1404
		private PropertyDescriptorCollection a()
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(this.a);
			PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
			if (this.a == global::a.a("ᒫᓎᓑᓊᓟᓒᓘᓛ"))
			{
				try
				{
					propertyDescriptorCollection.Add(properties[global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓜᓒᓣᓎ")]);
					propertyDescriptorCollection.Add(properties[global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒭᓛᓊᓐ")]);
					propertyDescriptorCollection.Add(properties[global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒭᓛᓘᓙ")]);
					propertyDescriptorCollection.Add(properties[global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒭᓘᓞᓋᓕᓎᒬᓕᓒᓌᓔᒪᓌᓝᓒᓘᓗ")]);
					propertyDescriptorCollection.Add(properties[global::a.a("ᒾᓜᓎᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗᒼᓝᓢᓕᓎ")]);
					return propertyDescriptorCollection;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
					return propertyDescriptorCollection;
				}
			}
			if (this.a == global::a.a("ᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"))
			{
				propertyDescriptorCollection.Add(properties[global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒿᓒᓜᓒᓋᓕᓎ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒲᓗᓏᓘᒽᓎᓡᓝ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒲᓗᓏᓘᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒭᓒᓜᓙᓕᓊᓢᒶᓘᓍᓎ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒱᓎᓒᓐᓑᓝ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒽᓊᓋᒭᓒᓜᓙᓕᓊᓢ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒲᓖᓊᓐᓎ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒲᓌᓘᓗ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒵᓊᓛᓐᓎᒲᓌᓘᓗ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗᒬᓘᓕᓘᓛ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒫᓘᓛᓍᓎᓛᒹᓊᓗᓎᓕᒬᓘᓕᓘᓛ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒼᓝᓢᓕᓎ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")]);
				propertyDescriptorCollection.Add(properties[global::a.a("ᒲᓗᓏᓘᒽᓎᓡᓝᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")]);
				if (this.a is UIPanel)
				{
					propertyDescriptorCollection.Add(properties[global::a.a("ᒲᓗᓗᓎᓛᒪᓛᓎᓊᒼᓝᓢᓕᓎ")]);
					propertyDescriptorCollection.Add(properties[global::a.a("ᒲᓗᓗᓎᓛᒬᓘᓗᓝᓊᓒᓗᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")]);
				}
			}
			else if (this.a == global::a.a("ᒪᓕᓕ"))
			{
				propertyDescriptorCollection = properties;
			}
			return propertyDescriptorCollection;
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x000C3574 File Offset: 0x000C1774
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this.a;
		}

		// Token: 0x04000D87 RID: 3463
		private UIPanelBase a;

		// Token: 0x04000D88 RID: 3464
		private string a;
	}
}
