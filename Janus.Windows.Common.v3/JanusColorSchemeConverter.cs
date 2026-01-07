using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Common
{
	// Token: 0x02000031 RID: 49
	public class JanusColorSchemeConverter : TypeConverter
	{
		// Token: 0x06000269 RID: 617 RVA: 0x0001AB80 File Offset: 0x00019B80
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0001AB98 File Offset: 0x00019B98
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(JanusColorScheme).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
