using System;

// Token: 0x02000005 RID: 5
internal static class a
{
	// Token: 0x06000182 RID: 386 RVA: 0x00010748 File Offset: 0x0000E948
	private a()
	{
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00010750 File Offset: 0x0000E950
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
