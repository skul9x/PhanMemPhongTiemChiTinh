using System;

namespace Aspose.Words.NS022
{
	// Token: 0x020002A2 RID: 674
	internal class c00008b
	{
		// Token: 0x0600172A RID: 5930 RVA: 0x00064C3C File Offset: 0x00062E3C
		internal c00008b(c00008c comparator2)
		{
			this.f0001dc = comparator2;
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x00064C4C File Offset: 0x00062E4C
		internal int[] m000184(uint p0, uint p1)
		{
			int[] array = new int[this.f0001dc.p000052.Length];
			array[0] = (int)(p0 + p1);
			if (this.f0001dc.p000052.Length > 0L && this.f0001dc.p000052.CanRead)
			{
				int num = (int)this.f0001dc.p000052.Length / 2 + 1;
				byte[] array2 = this.f0001dc.p000052.ToArray();
				for (int i = 0; i < num; i++)
				{
					if (array2[i] != (byte)this.f0001dc.p000056.p000050[i])
					{
						c000088.p00004a = 150;
					}
					array[i] = (int)array2[i];
				}
				c000088.p00004c = false;
			}
			return array;
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x0600172C RID: 5932 RVA: 0x00064D00 File Offset: 0x00062F00
		// (set) Token: 0x0600172D RID: 5933 RVA: 0x00064D08 File Offset: 0x00062F08
		internal c00008c p000051
		{
			get
			{
				return this.f0001dc;
			}
			set
			{
				this.f0001dc = value;
			}
		}

		// Token: 0x04001629 RID: 5673
		private c00008c f0001dc;
	}
}
