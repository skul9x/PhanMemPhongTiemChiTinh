using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000023 RID: 35
internal class al : am
{
	// Token: 0x060000A8 RID: 168 RVA: 0x000097A8 File Offset: 0x000087A8
	public al()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.UPC;
		this.h = "JAN-8";
		this.u = 2f;
		this.v = 8;
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x000097EC File Offset: 0x000087EC
	public override string b(string A_0)
	{
		if (A_0 == null)
		{
			return "";
		}
		if (A_0.Length != 5)
		{
			if (A_0.Length != 6)
			{
				if (A_0.Length != 7)
				{
					if (A_0.Length != 8)
					{
						return A_0;
					}
				}
				if (A_0.Substring(0, 2) == "99")
				{
					return A_0;
				}
				return "49" + A_0;
			}
		}
		return "49" + A_0;
	}
}
