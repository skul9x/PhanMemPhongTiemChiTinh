using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000E7 RID: 231
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ColorSchemeConverter : TypeConverter
	{
		// Token: 0x06000F13 RID: 3859 RVA: 0x0006FEA3 File Offset: 0x0006E0A3
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x0006FEBC File Offset: 0x0006E0BC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != typeof(string))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			if (value == null || (string)value == a.a(""))
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			return (string)value;
		}
	}
}
