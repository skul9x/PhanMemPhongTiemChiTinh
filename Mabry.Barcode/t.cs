using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000026 RID: 38
internal class t : ak
{
	// Token: 0x060000AF RID: 175 RVA: 0x00009EDC File Offset: 0x00008EDC
	public t()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.AlternateMOD10;
		this.h = "MSI Plessey";
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x0000A050 File Offset: 0x00009050
	public override string a(string A_0)
	{
		return base.a(short.MaxValue, ak.a.b) + base.a(A_0) + base.a(32766, ak.a.b);
	}

	// Token: 0x04000094 RID: 148
	private new p[] a = new p[]
	{
		new p('0', "12121212", 0),
		new p('1', "21121212", 1),
		new p('2', "12211212", 2),
		new p('3', "21211212", 3),
		new p('4', "12122112", 4),
		new p('5', "21122112", 5),
		new p('6', "12212112", 6),
		new p('7', "21212112", 7),
		new p('8', "12121221", 8),
		new p('9', "21121221", 9),
		new p('A', "12211221", 10),
		new p('B', "21211221", 11),
		new p('C', "12122121", 12),
		new p('D', "21122121", 13),
		new p('E', "12212121", 14),
		new p('F', "21212121", 15),
		new p(short.MaxValue, "21211221"),
		new p(32766, "2")
	};
}
