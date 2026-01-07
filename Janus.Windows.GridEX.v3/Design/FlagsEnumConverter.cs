using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001C1 RID: 449
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class FlagsEnumConverter : TypeConverter
	{
		// Token: 0x06001C8A RID: 7306 RVA: 0x000AA4E3 File Offset: 0x000A86E3
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x000AA4FC File Offset: 0x000A86FC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("");
			}
			Type type = value.GetType();
			string text = a.a("");
			Array values = Enum.GetValues(type);
			if (type == typeof(ColumnOwnerDrawnMode))
			{
				for (int i = 0; i < values.Length; i++)
				{
					if ((ColumnOwnerDrawnMode)value == (ColumnOwnerDrawnMode)values.GetValue(i))
					{
						text = values.GetValue(i).ToString();
						break;
					}
				}
				if (text == a.a(""))
				{
					for (int j = 0; j < values.Length; j++)
					{
						if (((ColumnOwnerDrawnMode)value & (ColumnOwnerDrawnMode)values.GetValue(j)) == (ColumnOwnerDrawnMode)values.GetValue(j) && (int)values.GetValue(j) != 0)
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
			else if (type == typeof(GridEXOwnerDrawnArea))
			{
				for (int k = 0; k < values.Length; k++)
				{
					if ((GridEXOwnerDrawnArea)value == (GridEXOwnerDrawnArea)values.GetValue(k))
					{
						text = values.GetValue(k).ToString();
						break;
					}
				}
				if (text == a.a(""))
				{
					for (int l = 0; l < values.Length; l++)
					{
						if (((GridEXOwnerDrawnArea)value & (GridEXOwnerDrawnArea)values.GetValue(l)) == (GridEXOwnerDrawnArea)values.GetValue(l) && (int)values.GetValue(l) != 0)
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
			else if (type == typeof(ThemedArea))
			{
				for (int m = 0; m < values.Length; m++)
				{
					if ((ThemedArea)value == (ThemedArea)values.GetValue(m))
					{
						text = values.GetValue(m).ToString();
						break;
					}
				}
				if (text == a.a(""))
				{
					for (int n = 0; n < values.Length; n++)
					{
						if (((ThemedArea)value & (ThemedArea)values.GetValue(n)) == (ThemedArea)values.GetValue(n) && (int)values.GetValue(n) != 0)
						{
							if (text.Length > 0)
							{
								text += a.a("ᒕᒉ");
							}
							text += values.GetValue(n).ToString();
						}
					}
				}
			}
			return text;
		}
	}
}
