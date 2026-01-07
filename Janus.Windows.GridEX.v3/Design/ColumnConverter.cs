using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001A5 RID: 421
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ColumnConverter : TypeConverter
	{
		// Token: 0x06001C0E RID: 7182 RVA: 0x000A8933 File Offset: 0x000A6B33
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x000A894C File Offset: 0x000A6B4C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			GridEXColumn gridEXColumn = (GridEXColumn)value;
			return string.Concat(new object[]
			{
				a.a("ᓄ"),
				gridEXColumn.Index,
				a.a("ᓆᒉᒖᒉᒐ"),
				gridEXColumn.Key,
				a.a("ᒐ")
			});
		}
	}
}
