using System;
using GemBox.Spreadsheet;

// Token: 0x020000A4 RID: 164
internal class av : c8
{
	// Token: 0x060005A1 RID: 1441 RVA: 0x0002833D File Offset: 0x0002733D
	public av(bo A_0, ExcelWorksheet A_1) : base(A_0, 5, e8.d)
	{
		this.b = A_1;
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x00028350 File Offset: 0x00027350
	public override void a(object[] A_0)
	{
		string value = A_0[0] as string;
		ExcelWorksheet excelWorksheet = A_0[1] as ExcelWorksheet;
		this.a = (ushort)(Array.IndexOf<string>(excelWorksheet.NamedRanges.Names, value) + 1);
	}

	// Token: 0x060005A3 RID: 1443 RVA: 0x00028389 File Offset: 0x00027389
	public override void a(byte[] A_0, int A_1)
	{
		this.a = BitConverter.ToUInt16(A_0, A_1) - 1;
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x0002839C File Offset: 0x0002739C
	public override byte[] b()
	{
		byte[] array = base.b();
		BitConverter.GetBytes(this.a).CopyTo(array, 1);
		return array;
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x000283C3 File Offset: 0x000273C3
	public override string a()
	{
		return this.b.Parent.f[(int)this.a];
	}

	// Token: 0x040003E5 RID: 997
	private new ushort a;

	// Token: 0x040003E6 RID: 998
	private new ExcelWorksheet b;
}
