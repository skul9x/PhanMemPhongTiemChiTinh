using System;
using System.Text.RegularExpressions;
using GemBox.Spreadsheet;

// Token: 0x02000055 RID: 85
internal class dp : c8
{
	// Token: 0x06000357 RID: 855 RVA: 0x0002059C File Offset: 0x0001F59C
	public ushort h()
	{
		return this.g;
	}

	// Token: 0x06000358 RID: 856 RVA: 0x000205A4 File Offset: 0x0001F5A4
	public byte d()
	{
		return this.h;
	}

	// Token: 0x06000359 RID: 857 RVA: 0x000205AC File Offset: 0x0001F5AC
	public bool g()
	{
		return cj.a((ushort)this.i, 128);
	}

	// Token: 0x0600035A RID: 858 RVA: 0x000205BE File Offset: 0x0001F5BE
	public void a(bool A_0)
	{
		this.i = cj.a(this.i, 128, A_0);
	}

	// Token: 0x0600035B RID: 859 RVA: 0x000205D7 File Offset: 0x0001F5D7
	public bool f()
	{
		return cj.a((ushort)this.i, 64);
	}

	// Token: 0x0600035C RID: 860 RVA: 0x000205E6 File Offset: 0x0001F5E6
	public void b(bool A_0)
	{
		this.i = cj.a(this.i, 64, A_0);
	}

	// Token: 0x0600035D RID: 861 RVA: 0x000205FC File Offset: 0x0001F5FC
	protected dp(bo A_0, int A_1) : base(A_0, A_1, e8.d)
	{
	}

	// Token: 0x0600035E RID: 862 RVA: 0x00020607 File Offset: 0x0001F607
	public dp(bo A_0) : base(A_0, 5, e8.d)
	{
	}

	// Token: 0x0600035F RID: 863 RVA: 0x00020614 File Offset: 0x0001F614
	public static bool d(string A_0)
	{
		bool result = false;
		Match match = dp.e.Match(A_0);
		if (match.Success && match.Value == A_0)
		{
			result = dp.a(match);
		}
		return result;
	}

	// Token: 0x06000360 RID: 864 RVA: 0x00020650 File Offset: 0x0001F650
	private static bool a(Match A_0)
	{
		string text = A_0.Groups["Row"].Value;
		if (text[0] == dp.f)
		{
			text = text.Remove(0, 1);
		}
		string text2 = A_0.Groups["Column"].Value;
		if (text2[0] == dp.f)
		{
			text2 = text2.Remove(0, 1);
		}
		return dp.a(ExcelColumnCollection.ColumnNameToIndex(text2)) && dp.b(ExcelRowCollection.RowNameToIndex(text));
	}

	// Token: 0x06000361 RID: 865 RVA: 0x000206D1 File Offset: 0x0001F6D1
	public static bool b(int A_0)
	{
		return A_0 >= 0 && A_0 <= 65536;
	}

	// Token: 0x06000362 RID: 866 RVA: 0x000206E4 File Offset: 0x0001F6E4
	public static bool a(int A_0)
	{
		return A_0 >= 0 && A_0 <= 255;
	}

	// Token: 0x06000363 RID: 867 RVA: 0x000206F7 File Offset: 0x0001F6F7
	public override void a(object[] A_0)
	{
		this.c(A_0[0] as string);
	}

	// Token: 0x06000364 RID: 868 RVA: 0x00020707 File Offset: 0x0001F707
	public override void a(byte[] A_0, int A_1)
	{
		this.g = BitConverter.ToUInt16(A_0, A_1);
		this.h = A_0[A_1 + 2];
		this.i = A_0[A_1 + 3];
	}

	// Token: 0x06000365 RID: 869 RVA: 0x0002072C File Offset: 0x0001F72C
	public override byte[] b()
	{
		byte[] array = base.b();
		byte[] bytes = BitConverter.GetBytes(this.g);
		bytes.CopyTo(array, 1);
		array[3] = this.h;
		array[4] = this.i;
		return array;
	}

	// Token: 0x06000366 RID: 870 RVA: 0x00020768 File Offset: 0x0001F768
	public override string a()
	{
		string str = this.g() ? ExcelRowCollection.RowIndexToName((int)this.g) : (dp.f + ExcelRowCollection.RowIndexToName((int)this.g));
		string str2 = this.f() ? ExcelColumnCollection.ColumnIndexToName((int)this.h) : (dp.f + ExcelColumnCollection.ColumnIndexToName((int)this.h));
		return str2 + str;
	}

	// Token: 0x06000367 RID: 871 RVA: 0x000207DC File Offset: 0x0001F7DC
	private void c(string A_0)
	{
		Match match = dp.e.Match(A_0);
		string value = match.Groups["Row"].Value;
		string value2 = match.Groups["Column"].Value;
		this.a(value, value2);
	}

	// Token: 0x06000368 RID: 872 RVA: 0x00020829 File Offset: 0x0001F829
	private void b(string A_0)
	{
		if (A_0[0] == dp.f)
		{
			this.a(false);
			A_0 = A_0.Substring(1);
		}
		else
		{
			this.a(true);
		}
		this.g = (ushort)ExcelRowCollection.RowNameToIndex(A_0);
	}

	// Token: 0x06000369 RID: 873 RVA: 0x0002085F File Offset: 0x0001F85F
	private void a(string A_0)
	{
		if (A_0[0] == dp.f)
		{
			this.b(false);
			A_0 = A_0.Substring(1);
		}
		else
		{
			this.b(true);
		}
		this.h = (byte)ExcelColumnCollection.ColumnNameToIndex(A_0);
	}

	// Token: 0x0600036A RID: 874 RVA: 0x00020895 File Offset: 0x0001F895
	protected void a(string A_0, string A_1)
	{
		this.b(A_0);
		this.a(A_1);
	}

	// Token: 0x04000273 RID: 627
	public new const byte a = 64;

	// Token: 0x04000274 RID: 628
	public new const byte b = 128;

	// Token: 0x04000275 RID: 629
	private static RegexOptions c = RegexOptions.Compiled;

	// Token: 0x04000276 RID: 630
	public static readonly Regex d = new Regex("(?<Column>[\\$]?[A-Z][A-Z]?)", dp.c);

	// Token: 0x04000277 RID: 631
	public static readonly Regex e = new Regex("(?<Column>[\\$]?[A-Z][A-Z]?)(?<Row>[\\$]?\\d+)", dp.c);

	// Token: 0x04000278 RID: 632
	public static readonly char f = '$';

	// Token: 0x04000279 RID: 633
	protected ushort g;

	// Token: 0x0400027A RID: 634
	protected byte h;

	// Token: 0x0400027B RID: 635
	protected byte i;
}
