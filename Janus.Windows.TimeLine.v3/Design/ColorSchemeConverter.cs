using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000D2 RID: 210
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ColorSchemeConverter : TypeConverter
	{
		// Token: 0x06000C5A RID: 3162 RVA: 0x0004A0CF File Offset: 0x000482CF
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x0004A0E8 File Offset: 0x000482E8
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
