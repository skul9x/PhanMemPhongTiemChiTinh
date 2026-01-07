using System;

// Token: 0x02000010 RID: 16
internal static class a
{
	// Token: 0x06000509 RID: 1289 RVA: 0x000319FB File Offset: 0x0002FBFB
	private a()
	{
	}

	// Token: 0x0600050A RID: 1290 RVA: 0x00031A04 File Offset: 0x0002FC04
	static string a(string A_0)
	{
		char[] array2;
		char[] array;
		char[] value;
		object obj = (value = (array = (array2 = A_0.ToCharArray()))).Length;
		for (;;)
		{
			object obj2 = obj;
			if (obj2 <= 0)
			{
				break;
			}
			int num;
			array[num = obj2 + -1] = array2[num] - 'ᑩ';
			array = (value = array2);
			obj = num;
		}
		return string.Intern(new string(value));
	}
}
