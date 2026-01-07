using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000174 RID: 372
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ColorSchemeConverter : TypeConverter
	{
		// Token: 0x06001E66 RID: 7782 RVA: 0x000BE3B3 File Offset: 0x000BC5B3
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x000BE3CC File Offset: 0x000BC5CC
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
