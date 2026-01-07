using System;
using System.Collections;
using System.IO;
using System.Xml;
using GemBox.Spreadsheet;

// Token: 0x020000AC RID: 172
internal class ai : da
{
	// Token: 0x060005C4 RID: 1476 RVA: 0x000289A0 File Offset: 0x000279A0
	public ai(string A_0, FileAccess A_1, e0 A_2) : base(A_2)
	{
		if (!Directory.Exists(A_0))
		{
			throw new SpreadsheetException("Directory \"" + A_0 + "\" does not exist.");
		}
		A_0 = A_0.Replace('\\', '/');
		if (A_0[A_0.Length - 1] == '/')
		{
			this.a = A_0.Substring(0, A_0.Length - 1);
		}
		else
		{
			this.a = A_0;
		}
		if (A_1 == FileAccess.Read)
		{
			base.c();
			return;
		}
		if (A_1 == FileAccess.Write)
		{
			this.b = true;
			return;
		}
		throw new NotImplementedException();
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x00028A2A File Offset: 0x00027A2A
	private string c(string A_0)
	{
		return this.a + A_0;
	}

	// Token: 0x060005C6 RID: 1478 RVA: 0x00028A38 File Offset: 0x00027A38
	protected override void a()
	{
		ArrayList arrayList = new ArrayList();
		cj.a(arrayList, this.a);
		foreach (object obj in arrayList)
		{
			string text = (string)obj;
			string key = text.Substring(this.a.Length).Replace('\\', '/');
			if (key != this.a.b())
			{
				this.a.Add(key, null);
			}
		}
	}

	// Token: 0x060005C7 RID: 1479 RVA: 0x00028AD8 File Offset: 0x00027AD8
	public override Stream a(string A_0)
	{
		string text = this.c(A_0);
		if (!File.Exists(text))
		{
			throw new SpreadsheetException("Input file \"" + text + "\" does not exist.");
		}
		return new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x00028B14 File Offset: 0x00027B14
	protected override Stream a(string A_0, string A_1)
	{
		this.a[A_0] = A_1;
		return this.b(A_0);
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x00028B2C File Offset: 0x00027B2C
	private Stream b(string A_0)
	{
		string path = this.c(A_0);
		string directoryName = Path.GetDirectoryName(path);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		return new FileStream(path, FileMode.Create);
	}

	// Token: 0x060005CA RID: 1482 RVA: 0x00028B60 File Offset: 0x00027B60
	protected override void b()
	{
		if (!this.c)
		{
			XmlTextWriter xmlTextWriter = null;
			if (this.b)
			{
				xmlTextWriter = base.a(this.a, this.b(this.a.b()));
			}
			if (xmlTextWriter != null)
			{
				xmlTextWriter.Close();
			}
			this.c = true;
		}
	}

	// Token: 0x040003F4 RID: 1012
	private new string a;

	// Token: 0x040003F5 RID: 1013
	private new bool b;

	// Token: 0x040003F6 RID: 1014
	private new bool c;
}
