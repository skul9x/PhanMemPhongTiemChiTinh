using System;

// Token: 0x02000007 RID: 7
internal static class a
{
	// Token: 0x06000490 RID: 1168 RVA: 0x0002663B File Offset: 0x0002483B
	private a()
	{
	}

	// Token: 0x06000491 RID: 1169 RVA: 0x00026644 File Offset: 0x00024844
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
