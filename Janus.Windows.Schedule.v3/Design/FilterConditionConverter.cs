using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000AA RID: 170
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class FilterConditionConverter : TypeConverter
	{
		// Token: 0x06000DC9 RID: 3529 RVA: 0x00067658 File Offset: 0x00065858
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x00067670 File Offset: 0x00065870
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)value;
			return scheduleFilterCondition.ToString();
		}
	}
}
