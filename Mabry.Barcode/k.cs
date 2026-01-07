using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x0200002E RID: 46
internal class k : g
{
	// Token: 0x060000C0 RID: 192 RVA: 0x0000B1A4 File Offset: 0x0000A1A4
	public k()
	{
		this.g = Barcode.ChecksumStyles.Standard;
		this.h = "UCC/EAN-128";
		this.u = 2f;
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x0000B1D4 File Offset: 0x0000A1D4
	public override string b(string A_0)
	{
		string text = "";
		foreach (char c in A_0)
		{
			if (c != '\u0081' && c != '\u0082' && c != '\u0083')
			{
				text += c;
			}
		}
		return text;
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x0000B248 File Offset: 0x0000A248
	public override string a(string A_0)
	{
		return base.a(A_0, true);
	}
}
