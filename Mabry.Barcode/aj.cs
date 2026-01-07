using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000017 RID: 23
internal class aj : ak
{
	// Token: 0x0600008A RID: 138 RVA: 0x00007688 File Offset: 0x00006688
	public aj()
	{
		this.d = this.a.d;
		this.e = this.b;
		this.g = Barcode.ChecksumStyles.MOD43;
		this.h = "Trioptic Code 39";
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00007708 File Offset: 0x00006708
	public override string a(string A_0)
	{
		if (A_0 == null)
		{
			return base.a(short.MaxValue, ak.a.b) + base.a(32766, ak.a.b);
		}
		return base.a(short.MaxValue, ak.a.b) + base.a(A_0.ToUpper()) + base.a(32766, ak.a.b);
	}

	// Token: 0x04000081 RID: 129
	private new w a = new w();

	// Token: 0x04000082 RID: 130
	private new h[] b = new h[]
	{
		new h(short.MaxValue, "$"),
		new h(32766, "$")
	};
}
