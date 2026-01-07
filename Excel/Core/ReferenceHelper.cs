using System;
using System.Text.RegularExpressions;

namespace Excel.Core
{
	// Token: 0x02000038 RID: 56
	public static class ReferenceHelper
	{
		// Token: 0x06000121 RID: 289 RVA: 0x000048E4 File Offset: 0x00002AE4
		public static int[] ReferenceToColumnAndRow(string reference)
		{
			Regex regex = new Regex("([a-zA-Z]*)([0-9]*)");
			string text = regex.Match(reference).Groups[1].Value.ToUpper();
			string value = regex.Match(reference).Groups[2].Value;
			int num = 0;
			int num2 = 1;
			for (int i = text.Length - 1; i >= 0; i--)
			{
				int num3 = (int)(text[i] - 'A' + '\u0001');
				num += num2 * num3;
				num2 *= 26;
			}
			return new int[]
			{
				int.Parse(value),
				num
			};
		}
	}
}
