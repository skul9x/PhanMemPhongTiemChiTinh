using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200015D RID: 349
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class DataSourceFieldsConverter : TypeConverter
	{
		// Token: 0x06001D6F RID: 7535 RVA: 0x000B8D80 File Offset: 0x000B6F80
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x000B8D99 File Offset: 0x000B6F99
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			if (value.GetType() == typeof(string))
			{
				return (string)value;
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
