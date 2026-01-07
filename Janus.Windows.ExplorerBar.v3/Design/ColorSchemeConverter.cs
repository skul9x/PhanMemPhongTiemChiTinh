using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x02000054 RID: 84
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ColorSchemeConverter : TypeConverter
	{
		// Token: 0x0600056C RID: 1388 RVA: 0x00022AB3 File Offset: 0x00020CB3
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00022ACC File Offset: 0x00020CCC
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
