using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000015 RID: 21
internal class w : ak
{
	// Token: 0x06000086 RID: 134 RVA: 0x00006C90 File Offset: 0x00005C90
	public w()
	{
		this.d = this.a;
		this.e = this.b;
		this.g = Barcode.ChecksumStyles.MOD43;
		this.h = "Code 39";
		this.u = 3f;
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00007020 File Offset: 0x00006020
	public override string a(string A_0)
	{
		return base.a(short.MaxValue, this.e, ak.a.b) + base.a(A_0.ToUpper()) + base.a(32766, this.e, ak.a.b);
	}

	// Token: 0x0400007D RID: 125
	private new p[] a = new p[]
	{
		new p('0', "1112212111", 0),
		new p('1', "2112111121", 1),
		new p('2', "1122111121", 2),
		new p('3', "2122111111", 3),
		new p('4', "1112211121", 4),
		new p('5', "2112211111", 5),
		new p('6', "1122211111", 6),
		new p('7', "1112112121", 7),
		new p('8', "2112112111", 8),
		new p('9', "1122112111", 9),
		new p('A', "2111121121", 10),
		new p('B', "1121121121", 11),
		new p('C', "2121121111", 12),
		new p('D', "1111221121", 13),
		new p('E', "2111221111", 14),
		new p('F', "1121221111", 15),
		new p('G', "1111122121", 16),
		new p('H', "2111122111", 17),
		new p('I', "1121122111", 18),
		new p('J', "1111222111", 19),
		new p('K', "2111111221", 20),
		new p('L', "1121111221", 21),
		new p('M', "2121111211", 22),
		new p('N', "1111211221", 23),
		new p('O', "2111211211", 24),
		new p('P', "1121211211", 25),
		new p('Q', "1111112221", 26),
		new p('R', "2111112211", 27),
		new p('S', "1121112211", 28),
		new p('T', "1111212211", 29),
		new p('U', "2211111121", 30),
		new p('V', "1221111121", 31),
		new p('W', "2221111111", 32),
		new p('X', "1211211121", 33),
		new p('Y', "2211211111", 34),
		new p('Z', "1221211111", 35),
		new p('-', "1211112121", 36),
		new p('.', "2211112111", 37),
		new p(' ', "1221112111", 38),
		new p('$', "1212121111", 39),
		new p('/', "1212111211", 40),
		new p('+', "1211121211", 41),
		new p('%', "1112121211", 42),
		new p('*', "1211212111")
	};

	// Token: 0x0400007E RID: 126
	private new h[] b = new h[]
	{
		new h(short.MaxValue, "*"),
		new h(32766, "*")
	};
}
