using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000014 RID: 20
internal class u : ak
{
	// Token: 0x06000084 RID: 132 RVA: 0x00006B2C File Offset: 0x00005B2C
	public u()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.UPC;
		this.h = "Code 2 of 5";
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00006C34 File Offset: 0x00005C34
	public override string a(string A_0)
	{
		if (A_0 == null)
		{
			return base.a(short.MaxValue, ak.a.b) + base.a(32766, ak.a.b);
		}
		return base.a(short.MaxValue, ak.a.b) + base.a(A_0.ToUpper()) + base.a(32766, ak.a.b);
	}

	// Token: 0x0400007C RID: 124
	public new p[] a = new p[]
	{
		new p('0', "1111212111", 0),
		new p('1', "2111111121", 1),
		new p('2', "1121111121", 2),
		new p('3', "2121111111", 3),
		new p('4', "1111211121", 4),
		new p('5', "2111211111", 5),
		new p('6', "1121211111", 6),
		new p('7', "1111112121", 7),
		new p('8', "2111112111", 8),
		new p('9', "1121112111", 9),
		new p(short.MaxValue, "212111"),
		new p(32766, "21112")
	};
}
