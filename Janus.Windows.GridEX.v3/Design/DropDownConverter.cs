using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001A2 RID: 418
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class DropDownConverter : TypeConverter
	{
		// Token: 0x06001C00 RID: 7168 RVA: 0x000A8376 File Offset: 0x000A6576
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x000A838E File Offset: 0x000A658E
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			return ((GridEXDropDown)value).Key;
		}
	}
}
