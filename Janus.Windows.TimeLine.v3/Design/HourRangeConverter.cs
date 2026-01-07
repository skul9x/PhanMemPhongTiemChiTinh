using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x0200006C RID: 108
	public class HourRangeConverter : ExpandableObjectConverter
	{
		// Token: 0x0600092F RID: 2351 RVA: 0x00034C6C File Offset: 0x00032E6C
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x00034C84 File Offset: 0x00032E84
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(TimeLineHourRange).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
