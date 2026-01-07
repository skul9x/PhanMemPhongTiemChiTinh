using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001C8 RID: 456
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class CustomGroupConverter : TypeConverter
	{
		// Token: 0x06001CA1 RID: 7329 RVA: 0x000AAEA4 File Offset: 0x000A90A4
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x000AAEBC File Offset: 0x000A90BC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			GridEXCustomGroup gridEXCustomGroup = (GridEXCustomGroup)value;
			return string.Concat(new object[]
			{
				a.a("ᓄ"),
				gridEXCustomGroup.Index,
				a.a("ᓆᒉᒖᒉᒐ"),
				gridEXCustomGroup.Key,
				a.a("ᒐ")
			});
		}
	}
}
