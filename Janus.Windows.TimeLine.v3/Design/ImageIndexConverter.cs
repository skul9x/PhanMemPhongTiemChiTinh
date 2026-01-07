using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000B8 RID: 184
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ImageIndexConverter : TypeConverter
	{
		// Token: 0x06000BDE RID: 3038 RVA: 0x00047382 File Offset: 0x00045582
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0004739A File Offset: 0x0004559A
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if ((int)value == -1)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			return a.a("ᒲᓖᓊᓐᓎᓄ") + (int)value + a.a("ᓆ");
		}
	}
}
