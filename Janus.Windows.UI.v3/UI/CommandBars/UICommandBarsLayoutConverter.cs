using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x0200017B RID: 379
	public class UICommandBarsLayoutConverter : TypeConverter
	{
		// Token: 0x06001EDC RID: 7900 RVA: 0x000C2D4A File Offset: 0x000C0F4A
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor);
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x000C2D5C File Offset: 0x000C0F5C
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
