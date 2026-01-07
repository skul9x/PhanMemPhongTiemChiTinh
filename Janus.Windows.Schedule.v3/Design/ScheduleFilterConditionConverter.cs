using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000B0 RID: 176
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ScheduleFilterConditionConverter : TypeConverter
	{
		// Token: 0x06000DDB RID: 3547 RVA: 0x00067910 File Offset: 0x00065B10
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x00067928 File Offset: 0x00065B28
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(ScheduleFilterCondition).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
