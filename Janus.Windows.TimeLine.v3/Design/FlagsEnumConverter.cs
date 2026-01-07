using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000097 RID: 151
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class FlagsEnumConverter : TypeConverter
	{
		// Token: 0x06000B20 RID: 2848 RVA: 0x000448B7 File Offset: 0x00042AB7
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x000448D0 File Offset: 0x00042AD0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("");
			}
			Type type = value.GetType();
			string text = a.a("");
			Array values = Enum.GetValues(type);
			if (type == typeof(DayOfWeek))
			{
				for (int i = 0; i < values.Length; i++)
				{
					if ((DayOfWeek)value == (DayOfWeek)values.GetValue(i))
					{
						text = values.GetValue(i).ToString();
						break;
					}
				}
				if (text == a.a(""))
				{
					for (int j = 0; j < values.Length; j++)
					{
						if (((DayOfWeek)value & (DayOfWeek)values.GetValue(j)) == (DayOfWeek)values.GetValue(j) && (int)values.GetValue(j) != 0)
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
			else if (type == typeof(ThemedArea))
			{
				for (int k = 0; k < values.Length; k++)
				{
					if ((ThemedArea)value == (ThemedArea)values.GetValue(k))
					{
						text = values.GetValue(k).ToString();
						break;
					}
				}
				if (text == a.a(""))
				{
					for (int l = 0; l < values.Length; l++)
					{
						if (((ThemedArea)value & (ThemedArea)values.GetValue(l)) == (ThemedArea)values.GetValue(l) && (int)values.GetValue(l) != 0)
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
			else if (type == typeof(OwnerDrawnArea))
			{
				for (int m = 0; m < values.Length; m++)
				{
					if ((OwnerDrawnArea)value == (OwnerDrawnArea)values.GetValue(m))
					{
						text = values.GetValue(m).ToString();
						break;
					}
				}
				if (text == a.a(""))
				{
					for (int n = 0; n < values.Length; n++)
					{
						if (((OwnerDrawnArea)value & (OwnerDrawnArea)values.GetValue(n)) == (OwnerDrawnArea)values.GetValue(n) && (int)values.GetValue(n) != 0)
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
			else if (type == typeof(AllowItemDrag))
			{
				for (int num = 0; num < values.Length; num++)
				{
					if ((AllowItemDrag)value == (AllowItemDrag)values.GetValue(num))
					{
						text = values.GetValue(num).ToString();
						break;
					}
				}
				if (text == a.a(""))
				{
					for (int num2 = 0; num2 < values.Length; num2++)
					{
						if (((AllowItemDrag)value & (AllowItemDrag)values.GetValue(num2)) == (AllowItemDrag)values.GetValue(num2) && (int)values.GetValue(num2) != 0)
						{
							if (text.Length > 0)
							{
								text += a.a("ᒕᒉ");
							}
							text += values.GetValue(num2).ToString();
						}
					}
				}
			}
			return text;
		}
	}
}
