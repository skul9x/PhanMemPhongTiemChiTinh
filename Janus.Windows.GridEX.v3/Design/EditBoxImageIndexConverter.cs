using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000181 RID: 385
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class EditBoxImageIndexConverter : TypeConverter
	{
		// Token: 0x06001B2C RID: 6956 RVA: 0x000A18BC File Offset: 0x0009FABC
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x000A18D4 File Offset: 0x0009FAD4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (context.PropertyDescriptor.PropertyType != typeof(int))
			{
				return value.ToString();
			}
			if ((int)value == -1)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			return a.a("ᒲᓖᓊᓐᓎᓄ") + (int)value + a.a("ᓆ");
		}
	}
}
