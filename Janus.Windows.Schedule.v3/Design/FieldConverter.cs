using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000AD RID: 173
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class FieldConverter : TypeConverter
	{
		// Token: 0x06000DD2 RID: 3538 RVA: 0x00067788 File Offset: 0x00065988
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x000677A4 File Offset: 0x000659A4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			if (value.GetType() == typeof(ScheduleField))
			{
				ScheduleField scheduleField = (ScheduleField)value;
				return string.Concat(new object[]
				{
					a.a("ᓄ"),
					scheduleField.a,
					a.a("ᓆᒉᒖᒉᒐ"),
					scheduleField.Key,
					a.a("ᒐ")
				});
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
