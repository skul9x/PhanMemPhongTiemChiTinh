using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000D7 RID: 215
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ImageIndexConverter : TypeConverter
	{
		// Token: 0x06000EAE RID: 3758 RVA: 0x0006B85F File Offset: 0x00069A5F
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x0006B878 File Offset: 0x00069A78
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if ((int)value == -1)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			if ((int)value != -2)
			{
				return a.a("ᒲᓖᓊᓐᓎᓄ") + (int)value + a.a("ᓆ");
			}
			if (context.PropertyDescriptor.Name == a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"))
			{
				return a.a("ᒑᒭᓎᓏᓊᓞᓕᓝᒒ");
			}
			if (context.PropertyDescriptor.Name == a.a("ᒻᓎᓖᓒᓗᓍᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"))
			{
				return a.a("ᒑᒭᓎᓏᓊᓞᓕᓝᒒ");
			}
			if (context.PropertyDescriptor.Name == a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓡᓌᓎᓙᓝᓒᓘᓗᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"))
			{
				return a.a("ᒑᒭᓎᓏᓊᓞᓕᓝᒒ");
			}
			return a.a("");
		}
	}
}
