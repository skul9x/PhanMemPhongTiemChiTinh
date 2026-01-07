using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000197 RID: 407
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class CompositeColumnConverter : TypeConverter
	{
		// Token: 0x06001BDD RID: 7133 RVA: 0x000A6E1F File Offset: 0x000A501F
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x000A6E38 File Offset: 0x000A5038
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			string text = a.a("");
			GridEXColumn[] array = value as GridEXColumn[];
			for (int i = 0; i < array.Length; i++)
			{
				if (i > 0)
				{
					text += a.a("ᒉᒖᒉ");
				}
				text += JNSCY.a(array[i].Index, array[i]);
			}
			return text;
		}
	}
}
