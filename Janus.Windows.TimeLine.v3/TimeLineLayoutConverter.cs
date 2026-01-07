using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000042 RID: 66
	public class TimeLineLayoutConverter : TypeConverter
	{
		// Token: 0x060007B5 RID: 1973 RVA: 0x0002F1E0 File Offset: 0x0002D3E0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0002F1F4 File Offset: 0x0002D3F4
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
