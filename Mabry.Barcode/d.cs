using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000022 RID: 34
internal class d : n
{
	// Token: 0x060000A6 RID: 166 RVA: 0x000096D8 File Offset: 0x000086D8
	public d()
	{
		this.d = this.a;
		this.g = Barcode.ChecksumStyles.UPC;
		this.h = "JAN-13";
		this.u = 2f;
		this.v = 12;
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x0000971C File Offset: 0x0000871C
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
				return "49" + A_0;
			}
		}
		return "49" + A_0;
	}
}
