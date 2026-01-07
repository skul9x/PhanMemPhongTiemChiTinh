using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000130 RID: 304
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class AssociatedCommandConverter : TypeConverter
	{
		// Token: 0x06001C96 RID: 7318 RVA: 0x000B5BB7 File Offset: 0x000B3DB7
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x000B5BD0 File Offset: 0x000B3DD0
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
