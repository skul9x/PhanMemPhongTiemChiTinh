using System;

namespace Aspose.Words.NS087
{
	// Token: 0x0200062A RID: 1578
	internal class c0006a1
	{
		// Token: 0x06003BE8 RID: 15336 RVA: 0x0013FFCC File Offset: 0x0013E1CC
		public static string m001249(string p0, int p1)
		{
			ushort num = (ushort)p1;
			char[] array = new char[p0.Length / 4];
			for (int i = 0; i < p0.Length / 4; i++)
			{
				ushort num2 = (ushort)(p0[4 * i] - 'a' + (p0[4 * i + 1] - 'a' << 4) + (p0[4 * i + 2] - 'a' << 8) + (p0[4 * i + 3] - 'a' << 12));
				num2 -= num;
				array[i] = (char)num2;
				num += 1789;
			}
			return new string(array);
		}
	}
}
