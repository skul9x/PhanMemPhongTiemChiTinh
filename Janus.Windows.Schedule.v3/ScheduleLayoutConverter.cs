using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000EA RID: 234
	public class ScheduleLayoutConverter : TypeConverter
	{
		// Token: 0x06000F17 RID: 3863 RVA: 0x0006FF3F File Offset: 0x0006E13F
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor);
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0006FF54 File Offset: 0x0006E154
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
