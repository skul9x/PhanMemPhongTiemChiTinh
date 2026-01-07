using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x0200006A RID: 106
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ColorSchemeConverter : TypeConverter
	{
		// Token: 0x06000531 RID: 1329 RVA: 0x000240F3 File Offset: 0x000222F3
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0002410C File Offset: 0x0002230C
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
