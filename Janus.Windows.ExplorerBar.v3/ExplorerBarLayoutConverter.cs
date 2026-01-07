using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x0200005A RID: 90
	public class ExplorerBarLayoutConverter : TypeConverter
	{
		// Token: 0x0600057C RID: 1404 RVA: 0x00022EA0 File Offset: 0x000210A0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00022EB4 File Offset: 0x000210B4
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
