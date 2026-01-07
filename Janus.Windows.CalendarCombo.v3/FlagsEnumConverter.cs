using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x0200003E RID: 62
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class FlagsEnumConverter : TypeConverter
	{
		// Token: 0x060003C4 RID: 964 RVA: 0x00014F64 File Offset: 0x00013164
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00014F7C File Offset: 0x0001317C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("");
			}
			Type type = value.GetType();
			string text = a.a("");
			Array values = Enum.GetValues(type);
			if (type == typeof(ThemedArea))
			{
				for (int i = 0; i < values.Length; i++)
				{
					if ((ThemedArea)value == (ThemedArea)values.GetValue(i))
					{
						text = values.GetValue(i).ToString();
						break;
					}
				}
				if (text == a.a(""))
				{
					for (int j = 0; j < values.Length; j++)
					{
						if (((ThemedArea)value & (ThemedArea)values.GetValue(j)) == (ThemedArea)values.GetValue(j) && (int)values.GetValue(j) != 0)
						{
							if (text.Length > 0)
							{
								text += a.a("ᒕᒉ");
							}
							text += values.GetValue(j).ToString();
						}
					}
				}
			}
			return text;
		}
	}
}
