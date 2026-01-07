using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000E0 RID: 224
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ImageIndexConverter : TypeConverter
	{
		// Token: 0x06000F4F RID: 3919 RVA: 0x0006786E File Offset: 0x00065A6E
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00067888 File Offset: 0x00065A88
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
