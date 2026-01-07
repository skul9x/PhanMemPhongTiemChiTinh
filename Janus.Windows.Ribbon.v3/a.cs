using System;

// Token: 0x02000008 RID: 8
internal static class a
{
	// Token: 0x0600021F RID: 543 RVA: 0x0000D123 File Offset: 0x0000B323
	private a()
	{
	}

	// Token: 0x06000220 RID: 544 RVA: 0x0000D12C File Offset: 0x0000B32C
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
