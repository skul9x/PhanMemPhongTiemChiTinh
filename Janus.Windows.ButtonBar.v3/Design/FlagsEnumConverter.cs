using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x0200004B RID: 75
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class FlagsEnumConverter : TypeConverter
	{
		// Token: 0x06000475 RID: 1141 RVA: 0x00020B8D File Offset: 0x0001ED8D
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00020BA8 File Offset: 0x0001EDA8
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
				else if (type == typeof(OwnerDrawnArea))
				{
					for (int k = 0; k < values.Length; k++)
					{
						if ((OwnerDrawnArea)value == (OwnerDrawnArea)values.GetValue(k))
						{
							text = values.GetValue(k).ToString();
							break;
						}
					}
					if (text == a.a(""))
					{
						for (int l = 0; l < values.Length; l++)
						{
							if (((OwnerDrawnArea)value & (OwnerDrawnArea)values.GetValue(l)) == (OwnerDrawnArea)values.GetValue(l) && (int)values.GetValue(l) != 0)
							{
								if (text.Length > 0)
								{
									text += a.a("ᒕᒉ");
								}
								text += values.GetValue(l).ToString();
							}
						}
					}
				}
			}
			return text;
		}
	}
}
