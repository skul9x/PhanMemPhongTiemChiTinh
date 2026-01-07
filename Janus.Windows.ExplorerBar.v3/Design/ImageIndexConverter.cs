using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x02000047 RID: 71
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ImageIndexConverter : TypeConverter
	{
		// Token: 0x060004F0 RID: 1264 RVA: 0x0001C6C0 File Offset: 0x0001A8C0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001C6D8 File Offset: 0x0001A8D8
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
