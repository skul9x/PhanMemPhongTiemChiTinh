using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000105 RID: 261
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ImageIndexConverter : TypeConverter
	{
		// Token: 0x06001A68 RID: 6760 RVA: 0x000AB1DC File Offset: 0x000A93DC
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x000AB1F8 File Offset: 0x000A93F8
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
