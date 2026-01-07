using System;

// Token: 0x0200000A RID: 10
internal static class a
{
	// Token: 0x060000B6 RID: 182 RVA: 0x000054C8 File Offset: 0x000036C8
	private a()
	{
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x000054D0 File Offset: 0x000036D0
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
