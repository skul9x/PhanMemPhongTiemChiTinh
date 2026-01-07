using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000AB RID: 171
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class DataSourceFieldsConverter : TypeConverter
	{
		// Token: 0x06000DCC RID: 3532 RVA: 0x000676A0 File Offset: 0x000658A0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x000676B8 File Offset: 0x000658B8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			if (value.GetType() == typeof(string))
			{
				return (string)value;
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
