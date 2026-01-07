using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000B1 RID: 177
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ScheduleStoredFilterConverter : TypeConverter
	{
		// Token: 0x06000DDE RID: 3550 RVA: 0x0006797C File Offset: 0x00065B7C
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x00067994 File Offset: 0x00065B94
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(ScheduleStoredFilter).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
