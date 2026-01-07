using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000B2 RID: 178
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ScheduleFormatConditionConverter : TypeConverter
	{
		// Token: 0x06000DE1 RID: 3553 RVA: 0x000679E8 File Offset: 0x00065BE8
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x00067A00 File Offset: 0x00065C00
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(ScheduleFormatCondition).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
