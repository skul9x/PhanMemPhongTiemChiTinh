using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000B5 RID: 181
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class RecurrencePatternConverter : TypeConverter
	{
		// Token: 0x06000DEA RID: 3562 RVA: 0x00067B6C File Offset: 0x00065D6C
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x00067B84 File Offset: 0x00065D84
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(WorkingHourRecurrencePattern).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			if (value is WorkingHourRecurrencePattern)
			{
				return JNSW.a((WorkingHourRecurrencePattern)value);
			}
			return a.a("ᒑᓗᓘᓗᓎᒒ");
		}
	}
}
