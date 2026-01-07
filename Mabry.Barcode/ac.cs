using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000028 RID: 40
internal class ac : ak
{
	// Token: 0x060000B4 RID: 180 RVA: 0x0000A260 File Offset: 0x00009260
	public ac()
	{
		this.a = new w();
		this.d = this.a.d;
		this.e = this.a.e;
		this.g = Barcode.ChecksumStyles.MOD11;
		this.h = "PZN";
		this.u = 3f;
		this.v = 6;
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x0000A2C4 File Offset: 0x000092C4
	public override string b(string A_0)
	{
		string text = "0000000" + base.c(A_0);
		if (text.Length > 7)
		{
			text = text.Substring(text.Length - 7);
		}
		return text;
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x0000A308 File Offset: 0x00009308
	public override string a(string A_0)
	{
		return base.b(short.MaxValue) + base.a("PZN-" + A_0) + base.b(32766);
	}

	// Token: 0x04000096 RID: 150
	private new w a;
}
