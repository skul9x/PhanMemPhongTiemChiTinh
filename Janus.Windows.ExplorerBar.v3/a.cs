using System;

// Token: 0x02000020 RID: 32
internal static class a
{
	// Token: 0x060003DA RID: 986 RVA: 0x0001819E File Offset: 0x0001639E
	private a()
	{
	}

	// Token: 0x060003DB RID: 987 RVA: 0x000181A8 File Offset: 0x000163A8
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
