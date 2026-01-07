using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000EB RID: 235
	public class HourRangeConverter : ExpandableObjectConverter
	{
		// Token: 0x06000F1A RID: 3866 RVA: 0x0006FFA7 File Offset: 0x0006E1A7
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x0006FFC0 File Offset: 0x0006E1C0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(ScheduleHourRange).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
