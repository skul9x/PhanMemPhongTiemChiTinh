using System;
using System.Text.RegularExpressions;
using GemBox.Spreadsheet;

// Token: 0x020000A0 RID: 160
internal class t : c8
{
	// Token: 0x06000571 RID: 1393 RVA: 0x00027B4E File Offset: 0x00026B4E
	public ushort f()
	{
		return this.c;
	}

	// Token: 0x06000572 RID: 1394 RVA: 0x00027B56 File Offset: 0x00026B56
	public bool g()
	{
		return cj.a((ushort)this.g, 128);
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x00027B68 File Offset: 0x00026B68
	public void a(bool A_0)
	{
		this.g = cj.a(this.g, 128, A_0);
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x00027B81 File Offset: 0x00026B81
	public ushort i()
	{
		return this.d;
	}

	// Token: 0x06000575 RID: 1397 RVA: 0x00027B89 File Offset: 0x00026B89
	public bool k()
	{
		return cj.a((ushort)this.h, 128);
	}

	// Token: 0x06000576 RID: 1398 RVA: 0x00027B9B File Offset: 0x00026B9B
	public void c(bool A_0)
	{
		this.h = cj.a(this.h, 128, A_0);
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x00027BB4 File Offset: 0x00026BB4
	public byte d()
	{
		return this.e;
	}

	// Token: 0x06000578 RID: 1400 RVA: 0x00027BBC File Offset: 0x00026BBC
	public bool h()
	{
		return cj.a((ushort)this.g, 64);
	}

	// Token: 0x06000579 RID: 1401 RVA: 0x00027BCB File Offset: 0x00026BCB
	public void d(bool A_0)
	{
		this.g = cj.a(this.g, 64, A_0);
	}

	// Token: 0x0600057A RID: 1402 RVA: 0x00027BE1 File Offset: 0x00026BE1
	public byte l()
	{
		return this.f;
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x00027BE9 File Offset: 0x00026BE9
	public bool j()
	{
		return cj.a((ushort)this.h, 64);
	}

	// Token: 0x0600057C RID: 1404 RVA: 0x00027BF8 File Offset: 0x00026BF8
	public void b(bool A_0)
	{
		this.h = cj.a(this.h, 64, A_0);
	}

	// Token: 0x0600057D RID: 1405 RVA: 0x00027C0E File Offset: 0x00026C0E
	protected t(bo A_0, int A_1) : base(A_0, A_1, e8.d)
	{
	}

	// Token: 0x0600057E RID: 1406 RVA: 0x00027C19 File Offset: 0x00026C19
	public t(bo A_0) : base(A_0, 9, e8.d)
	{
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x00027C28 File Offset: 0x00026C28
	public static bool a(ushort A_0)
	{
		bo bo = (bo)A_0;
		return bo == bo.ap || bo == bo.aq || bo == bo.ar;
	}

	// Token: 0x06000580 RID: 1408 RVA: 0x00027C49 File Offset: 0x00026C49
	public override void a(object[] A_0)
	{
		this.e(A_0[0] as string);
	}

	// Token: 0x06000581 RID: 1409 RVA: 0x00027C5C File Offset: 0x00026C5C
	public override void a(byte[] A_0, int A_1)
	{
		this.c = BitConverter.ToUInt16(A_0, A_1);
		this.d = BitConverter.ToUInt16(A_0, A_1 + 2);
		this.e = A_0[A_1 + 4];
		this.g = A_0[A_1 + 5];
		this.f = A_0[A_1 + 6];
		this.h = A_0[A_1 + 7];
	}

	// Token: 0x06000582 RID: 1410 RVA: 0x00027CB4 File Offset: 0x00026CB4
	public override byte[] b()
	{
		byte[] array = base.b();
		byte[] bytes = BitConverter.GetBytes(this.f());
		bytes.CopyTo(array, 1);
		byte[] bytes2 = BitConverter.GetBytes(this.d);
		bytes2.CopyTo(array, 3);
		array[5] = this.d();
		array[6] = this.g;
		array[7] = this.f;
		array[8] = this.h;
		return array;
	}

	// Token: 0x06000583 RID: 1411 RVA: 0x00027D18 File Offset: 0x00026D18
	public override string a()
	{
		string text = this.g() ? ExcelRowCollection.RowIndexToName((int)this.f()) : (dp.f + ExcelRowCollection.RowIndexToName((int)this.f()));
		string text2 = this.k() ? ExcelRowCollection.RowIndexToName((int)this.i()) : (dp.f + ExcelRowCollection.RowIndexToName((int)this.i()));
		string text3 = this.h() ? ExcelColumnCollection.ColumnIndexToName((int)this.d()) : (dp.f + ExcelColumnCollection.ColumnIndexToName((int)this.d()));
		string text4 = this.j() ? ExcelColumnCollection.ColumnIndexToName((int)this.l()) : (dp.f + ExcelColumnCollection.ColumnIndexToName((int)this.l()));
		return string.Concat(new string[]
		{
			text3,
			text,
			":",
			text4,
			text2
		});
	}

	// Token: 0x06000584 RID: 1412 RVA: 0x00027E11 File Offset: 0x00026E11
	protected void a(string A_0, string A_1, string A_2, string A_3)
	{
		this.d(A_0);
		this.c(A_1);
		this.b(A_2);
		this.a(A_3);
	}

	// Token: 0x06000585 RID: 1413 RVA: 0x00027E30 File Offset: 0x00026E30
	private void e(string A_0)
	{
		Match match = t.b.Match(A_0);
		string value = match.Groups["Row1"].Value;
		string value2 = match.Groups["Column1"].Value;
		string value3 = match.Groups["Row2"].Value;
		string value4 = match.Groups["Column2"].Value;
		this.a(value, value3, value2, value4);
	}

	// Token: 0x06000586 RID: 1414 RVA: 0x00027EAD File Offset: 0x00026EAD
	private void d(string A_0)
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
		this.c = (ushort)ExcelRowCollection.RowNameToIndex(A_0);
	}

	// Token: 0x06000587 RID: 1415 RVA: 0x00027EE3 File Offset: 0x00026EE3
	private void c(string A_0)
	{
		if (A_0[0] == dp.f)
		{
			this.c(false);
			A_0 = A_0.Substring(1);
		}
		else
		{
			this.c(true);
		}
		this.d = (ushort)ExcelRowCollection.RowNameToIndex(A_0);
	}

	// Token: 0x06000588 RID: 1416 RVA: 0x00027F19 File Offset: 0x00026F19
	private void b(string A_0)
	{
		if (A_0[0] == dp.f)
		{
			this.d(false);
			A_0 = A_0.Substring(1);
		}
		else
		{
			this.d(true);
		}
		this.e = (byte)ExcelColumnCollection.ColumnNameToIndex(A_0);
	}

	// Token: 0x06000589 RID: 1417 RVA: 0x00027F4F File Offset: 0x00026F4F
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
		this.f = (byte)ExcelColumnCollection.ColumnNameToIndex(A_0);
	}

	// Token: 0x040003D2 RID: 978
	private new static RegexOptions a = RegexOptions.Compiled;

	// Token: 0x040003D3 RID: 979
	public new static readonly Regex b = new Regex("(?<Column1>[\\$]?[A-Z][A-Z]?)(?<Row1>[\\$]?\\d+):(?<Column2>[\\$]?[A-Z][A-Z]?)(?<Row2>[\\$]?\\d+)", t.a);

	// Token: 0x040003D4 RID: 980
	protected ushort c;

	// Token: 0x040003D5 RID: 981
	protected ushort d;

	// Token: 0x040003D6 RID: 982
	protected byte e;

	// Token: 0x040003D7 RID: 983
	protected byte f;

	// Token: 0x040003D8 RID: 984
	protected byte g;

	// Token: 0x040003D9 RID: 985
	protected byte h;
}
