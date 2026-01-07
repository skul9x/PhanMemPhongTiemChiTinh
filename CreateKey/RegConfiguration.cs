using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VBITJSC
{
	// Token: 0x0200000E RID: 14
	public class RegConfiguration
	{
		// Token: 0x0600005D RID: 93 RVA: 0x000027E8 File Offset: 0x000017E8
		public static void SaveSettings(string Key1, string Key2, string Key3, string Value)
		{
			Interaction.SaveSetting(Key1, Key2, Key3, Value);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000027F4 File Offset: 0x000017F4
		public static string GetSettings(string Key1, string Key2, string Key3)
		{
			return Interaction.GetSetting(Key1, Key2, Key3, "");
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002810 File Offset: 0x00001810
		public static void DeleteSettings(string Key1, string Key2, string Key3)
		{
			Interaction.DeleteSetting(Key1, Key2, Key3);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000281C File Offset: 0x0000181C
		public static int ToInt(bool value)
		{
			if (value)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002830 File Offset: 0x00001830
		public static bool ToBool(int value)
		{
			return value == 1;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002844 File Offset: 0x00001844
		public static bool ToBool(string value)
		{
			return Operators.CompareString(value, "1", false) == 0;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002864 File Offset: 0x00001864
		public static int ToInt(string value, bool isColor = false)
		{
			if (!Versioned.IsNumeric(value))
			{
				return 0;
			}
			return Conversions.ToInteger(value);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002884 File Offset: 0x00001884
		public static int intDbnull(string value, bool isColor = false)
		{
			if (isColor)
			{
				if (Versioned.IsNumeric(value))
				{
					if (!Information.IsDBNull(value))
					{
						if (!Information.IsNothing(value))
						{
							return Conversions.ToInteger(value);
						}
					}
				}
				return Color.Black.ToArgb();
			}
			if (Versioned.IsNumeric(value))
			{
				if (!Information.IsDBNull(value))
				{
					if (!Information.IsNothing(value))
					{
						return Conversions.ToInteger(value);
					}
				}
			}
			return 0;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000028E8 File Offset: 0x000018E8
		public static int intDbnull(object value, int Reval = 0)
		{
			if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(value)))
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
				{
					if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(value)))
					{
						return Conversions.ToInteger(value);
					}
				}
			}
			return Reval;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002928 File Offset: 0x00001928
		public static string sDbnull(object value, string Reval = "")
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)) || Information.IsNothing(RuntimeHelpers.GetObjectValue(value)))
			{
				return Reval;
			}
			return value.ToString();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002958 File Offset: 0x00001958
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
