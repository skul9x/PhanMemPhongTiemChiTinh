using System;
using System.IO;
using System.Reflection;
using System.Text;

// Token: 0x020000AD RID: 173
internal class fp : da
{
	// Token: 0x060005CB RID: 1483 RVA: 0x00028BAD File Offset: 0x00027BAD
	public fp(e0 A_0) : base(A_0)
	{
		base.c();
	}

	// Token: 0x060005CC RID: 1484 RVA: 0x00028BBC File Offset: 0x00027BBC
	protected override void a()
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		foreach (string text in executingAssembly.GetManifestResourceNames())
		{
			if (text.StartsWith("GemBox.Spreadsheet.OpenXml.Template"))
			{
				string key = fp.c(text);
				if (key != this.a.b())
				{
					this.a.Add(key, null);
				}
			}
		}
	}

	// Token: 0x060005CD RID: 1485 RVA: 0x00028C24 File Offset: 0x00027C24
	public override Stream a(string A_0)
	{
		string name = fp.b(A_0);
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		return executingAssembly.GetManifestResourceStream(name);
	}

	// Token: 0x060005CE RID: 1486 RVA: 0x00028C48 File Offset: 0x00027C48
	private static string c(string A_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = A_0.Split(new char[]
		{
			'.'
		});
		int i;
		for (i = 4; i < array.Length - 1; i++)
		{
			stringBuilder.Append("/" + array[i]);
		}
		stringBuilder.Append("." + array[i]);
		stringBuilder.Replace('!', '.');
		stringBuilder.Replace("/@.", "/.");
		return stringBuilder.ToString();
	}

	// Token: 0x060005CF RID: 1487 RVA: 0x00028CCC File Offset: 0x00027CCC
	private static string b(string A_0)
	{
		A_0 = A_0.Replace("/.", "/@.");
		char[] array = A_0.ToCharArray();
		int num = 0;
		int num2 = array.Length - 1;
		while (num2 >= 0 && array[num2] != '/')
		{
			if (array[num2] == '.')
			{
				num++;
				if (num == 2)
				{
					array[num2] = '!';
					break;
				}
			}
			num2--;
		}
		A_0 = new string(array);
		return "GemBox.Spreadsheet.OpenXml.Template" + A_0.Replace('/', '.');
	}

	// Token: 0x060005D0 RID: 1488 RVA: 0x00028D3D File Offset: 0x00027D3D
	protected override Stream a(string A_0, string A_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060005D1 RID: 1489 RVA: 0x00028D44 File Offset: 0x00027D44
	protected override void b()
	{
	}

	// Token: 0x040003F7 RID: 1015
	private new const string a = "GemBox.Spreadsheet.OpenXml.Template";
}
