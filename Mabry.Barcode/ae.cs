using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000018 RID: 24
internal class ae : ak
{
	// Token: 0x0600008C RID: 140 RVA: 0x00007764 File Offset: 0x00006764
	public ae()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.MOD43;
		this.h = "Code 93";
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00007B14 File Offset: 0x00006B14
	public override string a(string A_0)
	{
		if (A_0 == null)
		{
			return base.a(short.MaxValue, ak.a.b) + base.a(32766, ak.a.b);
		}
		return base.a(short.MaxValue, ak.a.b) + base.a(A_0.ToUpper()) + base.a(32766, ak.a.b);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00007B70 File Offset: 0x00006B70
	public override string a(string A_0, Barcode.ChecksumStyles A_1)
	{
		string text;
		if (A_0 == null)
		{
			text = "";
		}
		else
		{
			text = this.e(A_0.ToUpper());
		}
		long num = 0L;
		for (int i = 0; i < text.Length; i++)
		{
			int num2 = (int)base.b(text[text.Length - i - 1]);
			if (num2 != -1)
			{
				num += (long)((i % 20 + 1) * num2);
			}
		}
		text += base.b((int)((short)(num % 47L)));
		num = 0L;
		for (int i = 0; i < text.Length; i++)
		{
			int num2 = (int)base.b(text[text.Length - i - 1]);
			if (num2 != -1)
			{
				num += (long)((i % 15 + 1) * num2);
			}
		}
		return text + base.b((int)((short)(num % 47L)));
	}

	// Token: 0x04000083 RID: 131
	private new p[] a = new p[]
	{
		new p('0', "131112", 0),
		new p('1', "131112", 1),
		new p('2', "111213", 2),
		new p('3', "111411", 3),
		new p('4', "111222", 4),
		new p('5', "121212", 5),
		new p('6', "121311", 6),
		new p('7', "111114", 7),
		new p('8', "131211", 8),
		new p('9', "141111", 9),
		new p('A', "211113", 10),
		new p('B', "211212", 11),
		new p('C', "211311", 12),
		new p('D', "221112", 13),
		new p('E', "221211", 14),
		new p('F', "231111", 15),
		new p('G', "112113", 16),
		new p('H', "112212", 17),
		new p('I', "112311", 18),
		new p('J', "122112", 19),
		new p('K', "132111", 20),
		new p('L', "111123", 21),
		new p('M', "111222", 22),
		new p('N', "111321", 23),
		new p('O', "121122", 24),
		new p('P', "131121", 25),
		new p('Q', "212112", 26),
		new p('R', "212211", 27),
		new p('S', "211122", 28),
		new p('T', "211221", 29),
		new p('U', "221121", 30),
		new p('V', "222111", 31),
		new p('W', "112122", 32),
		new p('X', "112221", 33),
		new p('Y', "122121", 34),
		new p('Z', "123111", 35),
		new p('-', "121131", 36),
		new p('.', "311112", 37),
		new p(' ', "311211", 38),
		new p('$', "321111", 39),
		new p('/', "112131", 40),
		new p('+', "113121", 41),
		new p('%', "211131", 42),
		new p(218, "121221", 43),
		new p(219, "312111", 44),
		new p(220, "311121", 45),
		new p(221, "111141", 46),
		new p(short.MaxValue, "111141"),
		new p(32766, "1111411")
	};
}
