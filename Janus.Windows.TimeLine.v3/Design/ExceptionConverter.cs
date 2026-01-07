using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x0200007F RID: 127
	public class ExceptionConverter : TypeConverter
	{
		// Token: 0x060009A7 RID: 2471 RVA: 0x0003744C File Offset: 0x0003564C
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00037464 File Offset: 0x00035664
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(WorkingHourException).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
