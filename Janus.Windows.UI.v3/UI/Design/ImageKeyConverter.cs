using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000106 RID: 262
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ImageKeyConverter : TypeConverter
	{
		// Token: 0x06001A6B RID: 6763 RVA: 0x000AB25F File Offset: 0x000A945F
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x000AB278 File Offset: 0x000A9478
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != typeof(string))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			if ((string)value == a.a(""))
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			return (string)value;
		}
	}
}
