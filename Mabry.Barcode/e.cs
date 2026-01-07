using System;
using System.Drawing;
using Mabry.Windows.Forms.Barcode;

// Token: 0x0200001C RID: 28
internal class e : ad
{
	// Token: 0x06000096 RID: 150 RVA: 0x00008450 File Offset: 0x00007450
	public e()
	{
		this.g = Barcode.ChecksumStyles.UPC;
		this.h = "DUN-14";
		this.u = 2f;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00008480 File Offset: 0x00007480
	public override string b(string A_0)
	{
		if (A_0 == null)
		{
			return "";
		}
		if (A_0.Length >= 13)
		{
			if (A_0.Length <= 14)
			{
				return A_0;
			}
		}
		return "";
	}

	// Token: 0x06000098 RID: 152 RVA: 0x000084C0 File Offset: 0x000074C0
	public override void a(Graphics A_0, Rectangle A_1, Rectangle A_2, Brush A_3, float A_4)
	{
		base.a(A_0, A_2, A_3, Convert.ToInt32(A_4 * 8f));
	}

	// Token: 0x06000099 RID: 153 RVA: 0x000084E4 File Offset: 0x000074E4
	public override string a(string A_0)
	{
		return "0609" + base.a(A_0) + "9060";
	}
}
