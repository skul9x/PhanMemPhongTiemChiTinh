using System;
using System.Drawing;
using Mabry.Windows.Forms.Barcode;

// Token: 0x0200000B RID: 11
internal abstract class y
{
	// Token: 0x0600002C RID: 44 RVA: 0x00002A7C File Offset: 0x00001A7C
	public virtual Bitmap a(int A_0, int A_1)
	{
		Bitmap bitmap;
		Graphics graphics;
		try
		{
			bitmap = new Bitmap(A_0, A_1);
			graphics = Graphics.FromImage(bitmap);
		}
		catch
		{
			return null;
		}
		this.a(graphics, A_0, A_1);
		graphics.Dispose();
		return bitmap;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00002AC4 File Offset: 0x00001AC4
	public virtual void a(Graphics A_0, int A_1, int A_2)
	{
		this.a(A_0, 0, 0, A_1, A_2);
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00002ADC File Offset: 0x00001ADC
	public virtual void a(Graphics A_0, int A_1, int A_2, int A_3, int A_4)
	{
	}

	// Token: 0x0400004A RID: 74
	public ak a;

	// Token: 0x0400004B RID: 75
	public Barcode b;
}
