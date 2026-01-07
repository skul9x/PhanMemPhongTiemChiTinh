using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000AC RID: 172
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class DateTimeConverter : TypeConverter
	{
		// Token: 0x06000DCF RID: 3535 RVA: 0x000676F4 File Offset: 0x000658F4
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(DateTime) || type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0006771C File Offset: 0x0006591C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value.GetType() == typeof(DateTime))
			{
				return ((DateTime)value).ToShortDateString();
			}
			if (value.GetType() == typeof(string))
			{
				string s = (string)value;
				return DateTime.Parse(s, culture.DateTimeFormat);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
