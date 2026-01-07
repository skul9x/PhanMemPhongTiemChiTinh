using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.Common.Design
{
	// Token: 0x02000024 RID: 36
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ColorSchemeConverter : TypeConverter
	{
		// Token: 0x0600023E RID: 574 RVA: 0x0001A869 File Offset: 0x00019869
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0001A884 File Offset: 0x00019884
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
