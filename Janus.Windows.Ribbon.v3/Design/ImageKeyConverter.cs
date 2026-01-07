using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000E1 RID: 225
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ImageKeyConverter : TypeConverter
	{
		// Token: 0x06000F52 RID: 3922 RVA: 0x000678EF File Offset: 0x00065AEF
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x00067908 File Offset: 0x00065B08
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != typeof(string))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			if ((string)value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			return (string)value;
		}
	}
}
