using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000029 RID: 41
internal class ai : ak
{
	// Token: 0x060000B7 RID: 183 RVA: 0x0000A344 File Offset: 0x00009344
	public ai()
	{
		this.l = new f
		{
			a = 0.09f,
			b = 0.09f,
			c = 0.025f,
			d = 0.023f,
			e = 0.023f
		};
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.Standard;
		this.h = "Royal Mail 4-State Code";
		this.u = 1f;
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x0000A670 File Offset: 0x00009670
	public override string a(string A_0)
	{
		return base.b(short.MaxValue) + base.a(A_0) + base.b(32766);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x0000A6A0 File Offset: 0x000096A0
	public override string a(string A_0, Barcode.ChecksumStyles A_1)
	{
		int num = 0;
		int num2 = 0;
		if (A_0 != null)
		{
			foreach (char a_ in A_0)
			{
				int num3 = (int)base.b(a_);
				if (num3 != -1)
				{
					num += num3 % 6;
					num2 += num3 / 6;
				}
			}
		}
		num %= 6;
		num2 %= 6;
		return A_0 + base.b(num2 * 6 + num);
	}

	// Token: 0x04000097 RID: 151
	public new p[] a = new p[]
	{
		new p('0', "TTBB", 7),
		new p('1', "TDAB", 8),
		new p('2', "TDBA", 9),
		new p('3', "DTAB", 10),
		new p('4', "DTBA", 11),
		new p('5', "DDAA", 6),
		new p('6', "TADB", 13),
		new p('7', "TBTB", 14),
		new p('8', "TBDA", 15),
		new p('9', "DATB", 16),
		new p('A', "DADA", 17),
		new p('B', "DBTA", 12),
		new p('C', "TABD", 19),
		new p('D', "TBAD", 20),
		new p('E', "TBBT", 21),
		new p('F', "DAAD", 22),
		new p('G', "DABT", 23),
		new p('H', "DBAT", 18),
		new p('I', "ATDB", 25),
		new p('J', "ADTB", 26),
		new p('K', "ADDA", 27),
		new p('L', "BTTB", 28),
		new p('M', "BTDA", 29),
		new p('N', "BDTA", 24),
		new p('O', "ATBD", 31),
		new p('P', "ADAD", 32),
		new p('Q', "ADBT", 33),
		new p('R', "BTAD", 34),
		new p('S', "BTBT", 35),
		new p('T', "BDAT", 30),
		new p('U', "AADD", 1),
		new p('V', "ABTD", 2),
		new p('W', "ABDT", 3),
		new p('X', "BATD", 4),
		new p('Y', "BADT", 5),
		new p('Z', "BBTT", 0),
		new p(short.MaxValue, "A"),
		new p(32766, "B")
	};
}
