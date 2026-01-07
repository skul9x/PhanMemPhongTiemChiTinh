using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000027 RID: 39
internal class v : ak
{
	// Token: 0x060000B1 RID: 177 RVA: 0x0000A084 File Offset: 0x00009084
	public v()
	{
		this.l = new f
		{
			a = 0.075f,
			c = 0.025f,
			d = 0.02f,
			e = 0.026f
		};
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.Standard;
		this.h = "PostNet";
		this.u = 1f;
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x0000A1D0 File Offset: 0x000091D0
	public override string a(string A_0)
	{
		return base.a(short.MaxValue, ak.a.b) + base.a(A_0) + base.a(32766, ak.a.b);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x0000A204 File Offset: 0x00009204
	public override string a(string A_0, Barcode.ChecksumStyles A_1)
	{
		int num = 0;
		if (A_0 != null)
		{
			foreach (char a_ in A_0)
			{
				num += (int)base.b(a_);
			}
		}
		return A_0 + base.b((10 - num % 10) % 10);
	}

	// Token: 0x04000095 RID: 149
	public new p[] a = new p[]
	{
		new p('0', "AATTT", 0),
		new p('1', "TTTAA", 1),
		new p('2', "TTATA", 2),
		new p('3', "TTAAT", 3),
		new p('4', "TATTA", 4),
		new p('5', "TATAT", 5),
		new p('6', "TAATT", 6),
		new p('7', "ATTTA", 7),
		new p('8', "ATTAT", 8),
		new p('9', "ATATT", 9),
		new p(short.MaxValue, "A"),
		new p(32766, "A")
	};
}
