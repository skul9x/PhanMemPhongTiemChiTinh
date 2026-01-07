using System;
using System.Text;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000012 RID: 18
	public class ParameterConverter
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x0000545E File Offset: 0x0000445E
		private ParameterConverter()
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000546C File Offset: 0x0000446C
		public static string IntArrayToString(int[] intArray)
		{
			string result;
			if (intArray == null)
			{
				result = "";
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < intArray.Length; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(ParameterConverter.Separators.INTARRAY);
					}
					int value = intArray[i];
					stringBuilder.Append(value);
				}
				string text = stringBuilder.ToString();
				result = text;
			}
			return result;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000054E4 File Offset: 0x000044E4
		public static int[] StringToIntArray(string sIntArray)
		{
			string[] array = null;
			int num = sIntArray.IndexOf(ParameterConverter.Separators.INTARRAY);
			if (num < 0)
			{
				if (sIntArray.Equals(string.Empty))
				{
					return new int[0];
				}
				array = new string[]
				{
					sIntArray
				};
			}
			else
			{
				char[] separator = new char[]
				{
					ParameterConverter.Separators.INTARRAY
				};
				array = sIntArray.Split(separator);
			}
			int[] array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string s = array[i];
				try
				{
					int num2 = int.Parse(s);
					array2[i] = num2;
				}
				catch
				{
					array2[i] = 0;
				}
			}
			return array2;
		}

		// Token: 0x02000013 RID: 19
		public class Separators
		{
			// Token: 0x0400003D RID: 61
			public static readonly char INTARRAY = '-';
		}
	}
}
