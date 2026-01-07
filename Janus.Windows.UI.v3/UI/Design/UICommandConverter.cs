using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000189 RID: 393
	public class UICommandConverter : TypeConverter
	{
		// Token: 0x06001F10 RID: 7952 RVA: 0x000C3764 File Offset: 0x000C1964
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x000C3780 File Offset: 0x000C1980
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				string text = (string)value.GetType().GetProperty(a.a("ᒴᓎᓢ")).GetValue(value, new object[0]);
				ConstructorInfo constructor = value.GetType().GetConstructor(new Type[]
				{
					typeof(string)
				});
				return new InstanceDescriptor(constructor, new object[]
				{
					text
				}, false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
