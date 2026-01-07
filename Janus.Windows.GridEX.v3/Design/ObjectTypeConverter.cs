using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000180 RID: 384
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ObjectTypeConverter : TypeConverter
	{
		// Token: 0x06001B29 RID: 6953 RVA: 0x000A1847 File Offset: 0x0009FA47
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x000A1860 File Offset: 0x0009FA60
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᓤᒷᓞᓕᓕᓦ");
			}
			if (value == DBNull.Value)
			{
				return a.a("ᒑᒭᒫᒷᓞᓕᓕᒒ");
			}
			if (value is string && ((string)value).Length == 0)
			{
				return a.a("ᓤᒮᓖᓙᓝᓢᒉᒼᓝᓛᓒᓗᓐᓦ");
			}
			return value.ToString();
		}
	}
}
