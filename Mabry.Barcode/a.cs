using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x0200001F RID: 31
internal class a : n
{
	// Token: 0x0600009F RID: 159 RVA: 0x00008F9C File Offset: 0x00007F9C
	public a()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.UPC;
		this.h = "EAN-99";
		this.u = 2f;
		this.v = 12;
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00008FE0 File Offset: 0x00007FE0
	public override string b(string A_0)
	{
		if (A_0 == null)
		{
			return "";
		}
		if (A_0.Length != 10)
		{
			if (A_0.Length != 11)
			{
				if (A_0.Length != 12)
				{
					if (A_0.Length != 13)
					{
						return A_0;
					}
				}
				if (A_0.Substring(0, 2) == "99")
				{
					return A_0;
				}
				return "99" + A_0;
			}
		}
		return "99" + A_0;
	}
}
