using System;
using System.Text.RegularExpressions;
using GemBox.Spreadsheet;

// Token: 0x020000A1 RID: 161
internal class aa : t
{
	// Token: 0x0600058B RID: 1419 RVA: 0x00027FA1 File Offset: 0x00026FA1
	internal new ushort c()
	{
		return this.c;
	}

	// Token: 0x0600058C RID: 1420 RVA: 0x00027FA9 File Offset: 0x00026FA9
	public aa(bo A_0, ExcelWorksheetCollection A_1) : base(A_0, 11)
	{
		this.d = A_1;
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x00027FBC File Offset: 0x00026FBC
	public static bool a(byte A_0)
	{
		return A_0 == 59 || A_0 == 91 || A_0 == 123;
	}

	// Token: 0x0600058E RID: 1422 RVA: 0x00027FDC File Offset: 0x00026FDC
	public override void a(object[] A_0)
	{
		this.d = (A_0[1] as ExcelWorksheetCollection);
		this.b(A_0[0] as string);
	}

	// Token: 0x0600058F RID: 1423 RVA: 0x00027FFC File Offset: 0x00026FFC
	public override void a(byte[] A_0, int A_1)
	{
		this.c = BitConverter.ToUInt16(A_0, A_1);
		this.c = BitConverter.ToUInt16(A_0, A_1 + 2);
		this.d = BitConverter.ToUInt16(A_0, A_1 + 4);
		this.e = A_0[A_1 + 6];
		this.g = A_0[A_1 + 7];
		this.f = A_0[A_1 + 8];
		this.h = A_0[A_1 + 9];
	}

	// Token: 0x06000590 RID: 1424 RVA: 0x00028064 File Offset: 0x00027064
	public override byte[] b()
	{
		byte[] array = base.b();
		byte[] array2 = new byte[this.e()];
		array2[0] = array[0];
		Array.Copy(array, 1, array2, 3, 8);
		if (this.e != null)
		{
			this.a(this.e);
		}
		BitConverter.GetBytes(this.c).CopyTo(array2, 1);
		return array2;
	}

	// Token: 0x06000591 RID: 1425 RVA: 0x000280BC File Offset: 0x000270BC
	public override string a()
	{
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
		return name + "!" + base.a();
	}

	// Token: 0x06000592 RID: 1426 RVA: 0x0002815C File Offset: 0x0002715C
	private new void b(string A_0)
	{
		Match match = aa.b.Match(A_0);
		this.e = match.Groups["Sheet"].Value;
		string value = match.Groups["Column1"].Value;
		string value2 = match.Groups["Row1"].Value;
		string value3 = match.Groups["Column2"].Value;
		string value4 = match.Groups["Row2"].Value;
		base.a(value2, value4, value, value3);
		this.a(this.e);
	}

	// Token: 0x06000593 RID: 1427 RVA: 0x00028200 File Offset: 0x00027200
	private void a(string A_0)
	{
		this.c = this.d.b(A_0);
	}

	// Token: 0x040003DA RID: 986
	private new static RegexOptions a = RegexOptions.Compiled;

	// Token: 0x040003DB RID: 987
	public new static readonly Regex b = new Regex("(?<Sheet>[\\S ]+)[\\!](?<Column1>[\\$]?[A-Z]+)(?<Row1>[\\$]?\\d+):(?<Column2>[\\$]?[A-Z]+)(?<Row2>[\\$]?\\d+)", aa.a);

	// Token: 0x040003DC RID: 988
	private new ushort c;

	// Token: 0x040003DD RID: 989
	private new ExcelWorksheetCollection d;

	// Token: 0x040003DE RID: 990
	private new string e;
}
