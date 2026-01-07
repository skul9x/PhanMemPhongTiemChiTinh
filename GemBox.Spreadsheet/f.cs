using System;
using System.Text.RegularExpressions;
using GemBox.Spreadsheet;

// Token: 0x02000056 RID: 86
internal class f : dp
{
	// Token: 0x0600036C RID: 876 RVA: 0x000208DC File Offset: 0x0001F8DC
	internal ushort c()
	{
		return this.c;
	}

	// Token: 0x0600036D RID: 877 RVA: 0x000208E4 File Offset: 0x0001F8E4
	public f(ExcelWorksheet A_0, bo A_1) : base(A_1, 7)
	{
		this.f = A_0;
	}

	// Token: 0x0600036E RID: 878 RVA: 0x000208F8 File Offset: 0x0001F8F8
	public new static bool a(byte A_0)
	{
		return A_0 == 58 || A_0 == 90 || A_0 == 122;
	}

	// Token: 0x0600036F RID: 879 RVA: 0x00020918 File Offset: 0x0001F918
	public override void a(object[] A_0)
	{
		this.d = (A_0[1] as ExcelWorksheetCollection);
		this.b(A_0[0] as string);
	}

	// Token: 0x06000370 RID: 880 RVA: 0x00020936 File Offset: 0x0001F936
	public override void a(byte[] A_0, int A_1)
	{
		this.c = BitConverter.ToUInt16(A_0, A_1);
		this.g = BitConverter.ToUInt16(A_0, A_1 + 2);
		this.h = A_0[A_1 + 4];
		this.i = A_0[A_1 + 5];
	}

	// Token: 0x06000371 RID: 881 RVA: 0x0002096C File Offset: 0x0001F96C
	public override byte[] b()
	{
		byte[] array = new byte[this.e()];
		array[0] = base.o();
		this.a(this.e);
		BitConverter.GetBytes(this.c).CopyTo(array, 1);
		BitConverter.GetBytes(this.g).CopyTo(array, 3);
		array[5] = base.d();
		array[6] = this.i;
		return array;
	}

	// Token: 0x06000372 RID: 882 RVA: 0x000209D4 File Offset: 0x0001F9D4
	public override string a()
	{
		this.d = ((this.d == null) ? this.f.Parent : this.d);
		string name = this.e;
		ExcelWorksheetCollection excelWorksheetCollection = this.d;
		if (excelWorksheetCollection != null && excelWorksheetCollection.SheetIndexes != null && (int)this.c < excelWorksheetCollection.SheetIndexes.Count)
		{
			ushort? num = new ushort?(excelWorksheetCollection.SheetIndexes[(int)this.c]);
			if (num != null && (int)num < excelWorksheetCollection.Count)
			{
				name = excelWorksheetCollection[(int)num.Value].Name;
			}
		}
		return ((name == null) ? "#REF" : global::f.c(name)) + "!" + base.a();
	}

	// Token: 0x06000373 RID: 883 RVA: 0x00020AA4 File Offset: 0x0001FAA4
	private static string c(string A_0)
	{
		if (!A_0.StartsWith("'"))
		{
			foreach (char c in A_0)
			{
				if (!char.IsLetterOrDigit(c))
				{
					A_0 = "'" + A_0 + "'";
					break;
				}
			}
		}
		return A_0;
	}

	// Token: 0x06000374 RID: 884 RVA: 0x00020AF8 File Offset: 0x0001FAF8
	private new void b(string A_0)
	{
		Match match = global::f.b.Match(A_0);
		this.e = match.Groups["Sheet"].Value;
		string value = match.Groups["Row"].Value;
		string value2 = match.Groups["Column"].Value;
		base.a(value, value2);
		this.a(this.e);
	}

	// Token: 0x06000375 RID: 885 RVA: 0x00020B6C File Offset: 0x0001FB6C
	private new void a(string A_0)
	{
		this.c = this.d.b(A_0);
	}

	// Token: 0x0400027C RID: 636
	private new static RegexOptions a = RegexOptions.Compiled;

	// Token: 0x0400027D RID: 637
	public new static readonly Regex b = new Regex("(?<Sheet>[\\S ]+)[\\!](?<Column>[\\$]?[A-Z]+)(?<Row>[\\$]?\\d+)", global::f.a);

	// Token: 0x0400027E RID: 638
	private ushort c;

	// Token: 0x0400027F RID: 639
	private new ExcelWorksheetCollection d;

	// Token: 0x04000280 RID: 640
	private new string e;

	// Token: 0x04000281 RID: 641
	private new ExcelWorksheet f;
}
