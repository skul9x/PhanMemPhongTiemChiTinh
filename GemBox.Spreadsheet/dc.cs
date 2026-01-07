using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x0200009D RID: 157
internal class dc : MsoBaseRecord
{
	// Token: 0x06000566 RID: 1382 RVA: 0x000278A8 File Offset: 0x000268A8
	public dc(a4 A_0, BinaryReader A_1) : base(dc.a, A_1, A_0)
	{
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x000278C4 File Offset: 0x000268C4
	public override int a(BinaryReader A_0)
	{
		int result = base.a(A_0);
		a4 a = (a4)this.b;
		if (a == a4.g)
		{
			for (int i = 0; i < 4; i++)
			{
				this.b.b(A_0.ReadInt32(), this.c);
				this.c += 4;
			}
		}
		return result;
	}

	// Token: 0x06000568 RID: 1384 RVA: 0x0002791A File Offset: 0x0002691A
	protected override byte[] a(b4 A_0)
	{
		return this.b.b();
	}

	// Token: 0x040003CB RID: 971
	private new static a6 a = eq.a("MSODRAWINGGROUP");

	// Token: 0x040003CC RID: 972
	private new dl b = new dl();

	// Token: 0x040003CD RID: 973
	private new int c;
}
