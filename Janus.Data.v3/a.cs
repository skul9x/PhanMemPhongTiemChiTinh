using System;

// Token: 0x02000005 RID: 5
internal static class a
{
	// Token: 0x0600002B RID: 43 RVA: 0x00002641 File Offset: 0x00001641
	private a()
	{
	}

	// Token: 0x0600002C RID: 44 RVA: 0x0000264C File Offset: 0x0000164C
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
