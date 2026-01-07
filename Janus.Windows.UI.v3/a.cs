using System;

// Token: 0x02000004 RID: 4
internal static class a
{
	// Token: 0x060001A6 RID: 422 RVA: 0x0000AC17 File Offset: 0x00008E17
	private a()
	{
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0000AC20 File Offset: 0x00008E20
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
