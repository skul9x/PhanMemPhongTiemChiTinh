using System;
using System.Collections;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x020000FA RID: 250
internal class cm : MsoBaseRecord
{
	// Token: 0x0600087F RID: 2175 RVA: 0x0003C7A1 File Offset: 0x0003B7A1
	public cm() : base(cm.a, a4.c)
	{
		base.b(null);
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x0003C7C5 File Offset: 0x0003B7C5
	public cm(BinaryReader A_0) : base(cm.a, A_0, a4.c)
	{
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x0003C7E4 File Offset: 0x0003B7E4
	public new void a(ExcelWorksheetCollection A_0)
	{
		uint num = 0U;
		foreach (ExcelWorksheet excelWorksheet in A_0)
		{
			this.c += excelWorksheet.Shapes.e();
			num += 1U;
			this.d += 1U;
			this.a(num, excelWorksheet.Shapes.e());
		}
	}

	// Token: 0x06000882 RID: 2178 RVA: 0x0003C864 File Offset: 0x0003B864
	public override int a(BinaryReader A_0)
	{
		int result = base.a(A_0);
		A_0.ReadUInt32();
		this.b = A_0.ReadUInt32();
		this.c = A_0.ReadUInt32();
		this.d = A_0.ReadUInt32();
		int num = 0;
		while ((long)num < (long)((ulong)(this.b - 1U)))
		{
			this.e.Add(new aq(A_0));
			num++;
		}
		return result;
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x0003C8CC File Offset: 0x0003B8CC
	protected override byte[] a(b4 A_0)
	{
		dl dl = new dl();
		dl.a(1024U, 0);
		dl.a(this.b, 4);
		dl.a(this.c, 8);
		dl.a(this.d, 12);
		int num = 12;
		for (int i = 0; i < this.e.Count; i++)
		{
			aq aq = (aq)this.e[i];
			byte[] array = aq.a();
			dl.a(array, num, 0, array.Length);
			num += array.Length;
		}
		return dl.b();
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x0003C964 File Offset: 0x0003B964
	private new void a(uint A_0, uint A_1)
	{
		aq value = new aq(A_0, A_1);
		this.e.Add(value);
		this.b = (uint)(this.e.Count + 1);
		this.d = (uint)this.e.Count;
	}

	// Token: 0x04000595 RID: 1429
	private new static a6 a = eq.a("MSOFBTDGG");

	// Token: 0x04000596 RID: 1430
	private new uint b;

	// Token: 0x04000597 RID: 1431
	private new uint c;

	// Token: 0x04000598 RID: 1432
	private new uint d;

	// Token: 0x04000599 RID: 1433
	private new ArrayList e = new ArrayList();
}
