using System;
using System.Text;

// Token: 0x02000043 RID: 67
internal class dz
{
	// Token: 0x06000265 RID: 613 RVA: 0x00013064 File Offset: 0x00012064
	internal static string a(byte[] A_0)
	{
		int num = 96;
		StringBuilder stringBuilder = new StringBuilder(num * 2);
		if (num * 2 > A_0.Length)
		{
			for (int i = 0; i < A_0.Length; i++)
			{
				if (i != 0 && i % 16 == 0)
				{
					stringBuilder.Append("\n");
				}
				stringBuilder.Append(string.Format("{0:X2} ", A_0[i]));
			}
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				if (i != 0 && i % 16 == 0)
				{
					stringBuilder.Append("\n");
				}
				stringBuilder.Append(string.Format("{0:X2} ", A_0[i]));
			}
			if (A_0.Length > num * 2)
			{
				stringBuilder.Append(string.Format("\n   ...({0} other bytes here)....\n", A_0.Length - num * 2));
			}
			for (int i = 0; i < num; i++)
			{
				if (i != 0 && i % 16 == 0)
				{
					stringBuilder.Append("\n");
				}
				stringBuilder.Append(string.Format("{0:X2} ", A_0[A_0.Length - num + i]));
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000266 RID: 614 RVA: 0x00013170 File Offset: 0x00012170
	internal static string a(byte[] A_0, int A_1)
	{
		byte[] array = new byte[A_1];
		Array.Copy(A_0, 0, array, 0, A_1);
		return dz.a(array);
	}
}
