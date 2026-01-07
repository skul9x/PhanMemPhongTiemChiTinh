using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000069 RID: 105
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class RecurrencePatternConverter : TypeConverter
	{
		// Token: 0x06000921 RID: 2337 RVA: 0x0003494C File Offset: 0x00032B4C
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00034964 File Offset: 0x00032B64
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(WorkingHourRecurrencePattern).GetConstructor(new Type[0]);
				return new InstanceDescriptor(constructor, new object[0], false);
			}
			if (value is WorkingHourRecurrencePattern)
			{
				return JNSAP.a((WorkingHourRecurrencePattern)value);
			}
			return a.a("ᒑᓗᓘᓗᓎᒒ");
		}
	}
}
