using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000AE RID: 174
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ScheduleFieldConverter : TypeConverter
	{
		// Token: 0x06000DD5 RID: 3541 RVA: 0x00067837 File Offset: 0x00065A37
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x00067850 File Offset: 0x00065A50
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(ScheduleField).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
