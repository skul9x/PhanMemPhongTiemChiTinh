using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.CalendarCombo.Design
{
	// Token: 0x02000004 RID: 4
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ColorSchemeConverter : TypeConverter
	{
		// Token: 0x06000009 RID: 9 RVA: 0x000023BE File Offset: 0x000005BE
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000023D8 File Offset: 0x000005D8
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
