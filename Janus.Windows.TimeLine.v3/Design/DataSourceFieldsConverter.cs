using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000D4 RID: 212
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class DataSourceFieldsConverter : TypeConverter
	{
		// Token: 0x06000C5E RID: 3166 RVA: 0x0004A14A File Offset: 0x0004834A
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0004A162 File Offset: 0x00048362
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
