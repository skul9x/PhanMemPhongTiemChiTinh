using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.CalendarCombo.Design
{
	// Token: 0x02000040 RID: 64
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class DateTimeConverter : TypeConverter
	{
		// Token: 0x060003CC RID: 972 RVA: 0x00015348 File Offset: 0x00013548
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(DateTime) || base.CanConvertTo(type);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00015360 File Offset: 0x00013560
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value.GetType() == typeof(DateTime))
			{
				return ((DateTime)value).ToShortDateString();
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
