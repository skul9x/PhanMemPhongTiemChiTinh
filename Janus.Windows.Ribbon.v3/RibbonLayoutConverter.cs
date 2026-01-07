using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000EF RID: 239
	public class RibbonLayoutConverter : TypeConverter
	{
		// Token: 0x06000FC8 RID: 4040 RVA: 0x0006B6B3 File Offset: 0x000698B3
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor);
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0006B6C8 File Offset: 0x000698C8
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
