using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.UI.Tab
{
	// Token: 0x02000169 RID: 361
	public class UITabLayoutConverter : TypeConverter
	{
		// Token: 0x06001DB6 RID: 7606 RVA: 0x000B9872 File Offset: 0x000B7A72
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor);
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x000B9884 File Offset: 0x000B7A84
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
