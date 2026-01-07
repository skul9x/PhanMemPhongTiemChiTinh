using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000052 RID: 82
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ImageKeyConverter : TypeConverter
	{
		// Token: 0x0600048E RID: 1166 RVA: 0x000212C3 File Offset: 0x0001F4C3
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x000212DC File Offset: 0x0001F4DC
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
