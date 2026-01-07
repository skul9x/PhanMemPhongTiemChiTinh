using System;
using System.Collections;
using System.Globalization;

namespace Aspose.Words.NS013
{
	// Token: 0x020001C0 RID: 448
	internal class c00028e : IComparer
	{
		// Token: 0x06001082 RID: 4226 RVA: 0x0003E338 File Offset: 0x0003C538
		private c00028e()
		{
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x0003E34C File Offset: 0x0003C54C
		public int Compare(object a, object b)
		{
			if (a == b)
			{
				return 0;
			}
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			string text = (string)a;
			string text2 = (string)b;
			int length = text.Length;
			int length2 = text2.Length;
			int num = 0;
			int num2 = 0;
			while (num < length && num2 < length2)
			{
				int num3 = (int)text[num];
				int num4 = (int)text2[num2];
				if ((num3 | num4) <= 127)
				{
					if (num3 >= 97 && num3 <= 122)
					{
						num3 ^= 32;
					}
					if (num4 >= 97 && num4 <= 122)
					{
						num4 ^= 32;
					}
					if (num3 != num4)
					{
						return num3 - num4;
					}
				}
				else if (num3 != num4)
				{
					num3 = (int)char.ToUpper((char)num3, CultureInfo.InvariantCulture);
					num4 = (int)char.ToUpper((char)num4, CultureInfo.InvariantCulture);
					if (num3 != num4)
					{
						num3 = (int)char.ToLower((char)num3, CultureInfo.InvariantCulture);
						num4 = (int)char.ToLower((char)num4, CultureInfo.InvariantCulture);
						if (num3 != num4)
						{
							return num3 - num4;
						}
					}
				}
				num++;
				num2++;
			}
			return length - length2;
		}

		// Token: 0x04000EFF RID: 3839
		public static readonly IComparer f00059c = new c00028e();
	}
}
