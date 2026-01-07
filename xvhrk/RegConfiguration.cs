using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace xvhrk
{
	// Token: 0x02000017 RID: 23
	public class RegConfiguration
	{
		// Token: 0x06000122 RID: 290 RVA: 0x00012F4C File Offset: 0x0001134C
		public static void SaveSettings(string Key1, string Key2, string Key3, string Value)
		{
			Interaction.SaveSetting(Key1, Key2, Key3, Value);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00012F5C File Offset: 0x0001135C
		public static string GetSettings(string Key1, string Key2, string Key3)
		{
			return Interaction.GetSetting(Key1, Key2, Key3, "");
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00012F7C File Offset: 0x0001137C
		public static void DeleteSettings(string Key1, string Key2, string Key3)
		{
			Interaction.DeleteSetting(Key1, Key2, Key3);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00012F8C File Offset: 0x0001138C
		public static int ToInt(bool value)
		{
			int result;
			if (value)
			{
				result = 1;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00012FAC File Offset: 0x000113AC
		public static bool ToBool(int value)
		{
			return value == 1;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00012FD0 File Offset: 0x000113D0
		public static bool ToBool(string value)
		{
			return Operators.CompareString(value, "1", false) == 0;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00013000 File Offset: 0x00011400
		public static int ToInt(string value, bool isColor = false)
		{
			bool flag = !Versioned.IsNumeric(value);
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				result = Conversions.ToInteger(value);
			}
			return result;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0001302C File Offset: 0x0001142C
		public static int intDbnull(string value, bool isColor = false)
		{
			int result;
			if (isColor)
			{
				bool flag;
				if (Versioned.IsNumeric(value) && !Information.IsDBNull(value))
				{
					if (!Information.IsNothing(value))
					{
						flag = false;
						goto IL_24;
					}
				}
				flag = true;
				IL_24:
				bool flag2 = flag;
				if (flag2)
				{
					result = Color.Black.ToArgb();
				}
				else
				{
					result = Conversions.ToInteger(value);
				}
			}
			else
			{
				bool flag3;
				if (Versioned.IsNumeric(value) && !Information.IsDBNull(value))
				{
					if (!Information.IsNothing(value))
					{
						flag3 = false;
						goto IL_63;
					}
				}
				flag3 = true;
				IL_63:
				bool flag2 = flag3;
				if (flag2)
				{
					result = 0;
				}
				else
				{
					result = Conversions.ToInteger(value);
				}
			}
			return result;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000130B0 File Offset: 0x000114B0
		public static int intDbnull(object value, int Reval = 0)
		{
			bool flag;
			if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(value)) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
			{
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(value)))
				{
					flag = false;
					goto IL_2E;
				}
			}
			flag = true;
			IL_2E:
			bool flag2 = flag;
			int result;
			if (flag2)
			{
				result = Reval;
			}
			else
			{
				result = Conversions.ToInteger(value);
			}
			return result;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00013104 File Offset: 0x00011504
		public static string sDbnull(object value, string Reval = "")
		{
			bool flag = Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)) || Information.IsNothing(RuntimeHelpers.GetObjectValue(value));
			string result;
			if (flag)
			{
				result = Reval;
			}
			else
			{
				result = value.ToString();
			}
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00013148 File Offset: 0x00011548
		public static Color ColorFromRGB(int RGB)
		{
			Color result;
			try
			{
				result = Color.FromArgb(RGB);
			}
			catch (Exception ex)
			{
				result = Color.Black;
			}
			return result;
		}
	}
}
