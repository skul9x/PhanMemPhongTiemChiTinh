using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x0200000E RID: 14
internal class b : ak
{
	// Token: 0x0600006C RID: 108 RVA: 0x00003DAC File Offset: 0x00002DAC
	public b()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.None;
		this.h = "Codabar";
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00003F44 File Offset: 0x00002F44
	private new char a(int A_0)
	{
		switch (A_0)
		{
		case 1:
			return 'A';
		case 2:
			return 'B';
		case 3:
			return 'C';
		case 4:
			return 'D';
		default:
			return 'A';
		}
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00003F80 File Offset: 0x00002F80
	public override string a(string A_0)
	{
		return base.h(this.a(this.r)) + base.a(A_0) + base.h(this.a(this.s));
	}

	// Token: 0x04000067 RID: 103
	private new p[] a = new p[]
	{
		new p('0', "11111221", 0),
		new p('1', "11112211", 1),
		new p('2', "11121121", 2),
		new p('3', "22111111", 3),
		new p('4', "11211211", 4),
		new p('5', "21111211", 5),
		new p('6', "12111121", 6),
		new p('7', "12112111", 7),
		new p('8', "12211111", 8),
		new p('9', "21121111", 9),
		new p('-', "11122111", 10),
		new p('$', "11221111", 11),
		new p(':', "21112121", 12),
		new p('/', "21211121", 13),
		new p('.', "21212111", 14),
		new p('+', "11212121", 15),
		new p('A', "11221211", 16),
		new p('B', "12121121", 17),
		new p('C', "11121221", 18),
		new p('D', "11122211", 19)
	};
}
