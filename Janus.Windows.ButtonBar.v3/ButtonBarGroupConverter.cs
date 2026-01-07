using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000027 RID: 39
	public class ButtonBarGroupConverter : TypeConverter
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0001AA71 File Offset: 0x00018C71
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0001AA8C File Offset: 0x00018C8C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(ButtonBarGroup).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
