using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x0200006D RID: 109
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class DataSourceFieldsConverter : TypeConverter
	{
		// Token: 0x06001044 RID: 4164 RVA: 0x0006A424 File Offset: 0x00068624
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0006A43D File Offset: 0x0006863D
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
