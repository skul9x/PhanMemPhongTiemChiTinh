using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001B2 RID: 434
	public class GridEXLayoutConverter : TypeConverter
	{
		// Token: 0x06001C3E RID: 7230 RVA: 0x000A92A0 File Offset: 0x000A74A0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor);
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x000A92B4 File Offset: 0x000A74B4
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
