using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000046 RID: 70
	public class ExplorerBarItemConverter : TypeConverter
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x0001C652 File Offset: 0x0001A852
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001C66C File Offset: 0x0001A86C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(ExplorerBarItem).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
