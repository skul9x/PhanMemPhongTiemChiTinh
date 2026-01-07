using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000050 RID: 80
	public class ButtonBarItemConverter : TypeConverter
	{
		// Token: 0x06000488 RID: 1160 RVA: 0x000211D7 File Offset: 0x0001F3D7
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x000211F0 File Offset: 0x0001F3F0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(ButtonBarItem).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
