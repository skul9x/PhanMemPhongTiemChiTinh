using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000B3 RID: 179
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class TableFilterConverter : TypeConverter
	{
		// Token: 0x06000DE4 RID: 3556 RVA: 0x00067A54 File Offset: 0x00065C54
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x00067A6C File Offset: 0x00065C6C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value is ScheduleFilterCondition)
			{
				return ((ScheduleFilterCondition)value).ToString();
			}
			if (value is ScheduleStoredFilter)
			{
				ScheduleStoredFilter scheduleStoredFilter = (ScheduleStoredFilter)value;
				return string.Concat(new object[]
				{
					a.a("ᓄ"),
					scheduleStoredFilter.a().IndexOf(scheduleStoredFilter),
					a.a("ᓆᒉᒖᒉᒐ"),
					scheduleStoredFilter.Key,
					a.a("ᒐ")
				});
			}
			return a.a("ᒑᓗᓘᓗᓎᒒ");
		}
	}
}
