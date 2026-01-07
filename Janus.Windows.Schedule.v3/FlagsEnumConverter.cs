using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000E4 RID: 228
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class FlagsEnumConverter : TypeConverter
	{
		// Token: 0x06000F06 RID: 3846 RVA: 0x0006F3FD File Offset: 0x0006D5FD
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0006F418 File Offset: 0x0006D618
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("");
			}
			Type type = value.GetType();
			string text = a.a("");
			Array values = Enum.GetValues(type);
			if (type == typeof(ScheduleDayOfWeek))
			{
				for (int i = 0; i < values.Length; i++)
				{
					if ((ScheduleDayOfWeek)value == (ScheduleDayOfWeek)values.GetValue(i))
					{
						text = values.GetValue(i).ToString();
						break;
					}
				}
				if (text == a.a(""))
				{
					for (int j = 0; j < values.Length; j++)
					{
						if (((ScheduleDayOfWeek)value & (ScheduleDayOfWeek)values.GetValue(j)) == (ScheduleDayOfWeek)values.GetValue(j) && (int)values.GetValue(j) != 0)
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
			else if (type == typeof(AllowAppointmentDrag))
			{
				for (int m = 0; m < values.Length; m++)
				{
					if ((AllowAppointmentDrag)value == (AllowAppointmentDrag)values.GetValue(m))
					{
						text = values.GetValue(m).ToString();
						break;
					}
				}
				if (text == a.a(""))
				{
					for (int n = 0; n < values.Length; n++)
					{
						if (((AllowAppointmentDrag)value & (AllowAppointmentDrag)values.GetValue(n)) == (AllowAppointmentDrag)values.GetValue(n) && (int)values.GetValue(n) != 0)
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
			else if (type == typeof(OwnerDrawnArea))
			{
				try
				{
					for (int num = 0; num < values.Length; num++)
					{
						if ((OwnerDrawnArea)value == (OwnerDrawnArea)values.GetValue(num))
						{
							text = values.GetValue(num).ToString();
							break;
						}
					}
					if (text == a.a(""))
					{
						for (int num2 = 0; num2 < values.Length; num2++)
						{
							if (((OwnerDrawnArea)value & (OwnerDrawnArea)values.GetValue(num2)) == (OwnerDrawnArea)values.GetValue(num2) && (int)values.GetValue(num2) != 0)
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
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
			}
			return text;
		}
	}
}
