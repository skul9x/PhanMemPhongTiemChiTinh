using System;

// Token: 0x02000004 RID: 4
internal static class a
{
	// Token: 0x0600005C RID: 92 RVA: 0x00003159 File Offset: 0x00002159
	private a()
	{
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00003164 File Offset: 0x00002164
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
