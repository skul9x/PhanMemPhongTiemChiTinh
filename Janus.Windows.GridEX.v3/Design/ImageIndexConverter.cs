using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001CD RID: 461
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ImageIndexConverter : TypeConverter
	{
		// Token: 0x06001CCA RID: 7370 RVA: 0x000AC6CD File Offset: 0x000AA8CD
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x000AC6E8 File Offset: 0x000AA8E8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value is int)
			{
				if ((int)value == -1)
				{
					return a.a("ᒑᓗᓘᓗᓎᒒ");
				}
				if ((int)value != -2)
				{
					return a.a("ᒲᓖᓊᓐᓎᓄ") + (int)value + a.a("ᓆ");
				}
				if (context.PropertyDescriptor.Name == a.a("ᒮᓛᓛᓘᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"))
				{
					return a.a("ᒑᒭᓎᓏᓊᓞᓕᓝᒒ");
				}
				return a.a("");
			}
			else
			{
				if (!(value is string))
				{
					return value.ToString();
				}
				if (((string)value).Length == 0)
				{
					return a.a("ᒑᓗᓘᓗᓎᒒ");
				}
				return value;
			}
		}
	}
}
