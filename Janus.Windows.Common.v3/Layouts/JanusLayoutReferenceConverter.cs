using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Common.Layouts
{
	// Token: 0x02000027 RID: 39
	public class JanusLayoutReferenceConverter : TypeConverter
	{
		// Token: 0x06000247 RID: 583 RVA: 0x0001A9DB File Offset: 0x000199DB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0001A9F4 File Offset: 0x000199F4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				JanusLayoutReference janusLayoutReference = (JanusLayoutReference)value;
				ConstructorInfo constructor = typeof(JanusLayoutReference).GetConstructor(new Type[]
				{
					typeof(string)
				});
				return new InstanceDescriptor(constructor, new object[]
				{
					janusLayoutReference.ReferenceId
				}, false);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
