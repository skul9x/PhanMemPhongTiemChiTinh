using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000051 RID: 81
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ImageIndexConverter : TypeConverter
	{
		// Token: 0x0600048B RID: 1163 RVA: 0x00021244 File Offset: 0x0001F444
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0002125C File Offset: 0x0001F45C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != typeof(string))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			if ((int)value == -1)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			return a.a("ᒲᓖᓊᓐᓎᓄ") + (int)value + a.a("ᓆ");
		}
	}
}
