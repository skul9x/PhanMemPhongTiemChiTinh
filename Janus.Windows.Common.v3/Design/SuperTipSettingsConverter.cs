using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Common.Design
{
	// Token: 0x02000026 RID: 38
	public class SuperTipSettingsConverter : TypeConverter
	{
		// Token: 0x06000244 RID: 580 RVA: 0x0001A974 File Offset: 0x00019974
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0001A988 File Offset: 0x00019988
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor) && value != null)
			{
				ConstructorInfo constructor = value.GetType().GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
