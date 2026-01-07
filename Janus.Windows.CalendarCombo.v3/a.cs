using System;

// Token: 0x02000003 RID: 3
internal static class a
{
	// Token: 0x06000006 RID: 6 RVA: 0x00002373 File Offset: 0x00000573
	private a()
	{
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0000237C File Offset: 0x0000057C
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
