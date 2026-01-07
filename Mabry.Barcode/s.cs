using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000025 RID: 37
internal class s : ak
{
	// Token: 0x060000AD RID: 173 RVA: 0x00009DA0 File Offset: 0x00008DA0
	public s()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.AlternateMOD10;
		this.h = "MSI Code";
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00009EA8 File Offset: 0x00008EA8
	public override string a(string A_0)
	{
		return base.a(short.MaxValue, ak.a.b) + base.a(A_0) + base.a(32766, ak.a.b);
	}

	// Token: 0x04000093 RID: 147
	public new p[] a = new p[]
	{
		new p('0', "12121212", 0),
		new p('1', "12121221", 1),
		new p('2', "12122112", 2),
		new p('3', "12122121", 3),
		new p('4', "12211212", 4),
		new p('5', "12211221", 5),
		new p('6', "12212112", 6),
		new p('7', "12212121", 7),
		new p('8', "21121212", 8),
		new p('9', "21121221", 9),
		new p(short.MaxValue, "21"),
		new p(32766, "121")
	};
}
