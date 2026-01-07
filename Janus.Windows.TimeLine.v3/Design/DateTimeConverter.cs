using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000058 RID: 88
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class DateTimeConverter : TypeConverter
	{
		// Token: 0x0600089B RID: 2203 RVA: 0x0003202A File Offset: 0x0003022A
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(DateTime) || type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00032050 File Offset: 0x00030250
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
