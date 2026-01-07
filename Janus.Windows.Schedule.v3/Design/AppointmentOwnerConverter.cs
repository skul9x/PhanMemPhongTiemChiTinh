using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000AF RID: 175
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class AppointmentOwnerConverter : TypeConverter
	{
		// Token: 0x06000DD8 RID: 3544 RVA: 0x000678A4 File Offset: 0x00065AA4
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x000678BC File Offset: 0x00065ABC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(ScheduleAppointmentOwner).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
