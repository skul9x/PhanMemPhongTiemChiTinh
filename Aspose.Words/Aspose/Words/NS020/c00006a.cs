using System;

namespace Aspose.Words.NS020
{
	// Token: 0x02000288 RID: 648
	internal class c00006a
	{
		// Token: 0x06001612 RID: 5650 RVA: 0x0005F634 File Offset: 0x0005D834
		internal void m000063(double p0)
		{
			this.f000134 += p0;
			this.f000135 += p0;
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x0005F654 File Offset: 0x0005D854
		internal void m000024(c00006a p0)
		{
			this.f000134 = Math.Max(this.f000134, p0.p000023);
			this.f000135 = Math.Max(this.f000135, p0.p000024);
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x0005F684 File Offset: 0x0005D884
		internal c00006a m0000f3()
		{
			return new c00006a
			{
				p000023 = this.f000134,
				p000024 = this.f000135
			};
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x0005F6B0 File Offset: 0x0005D8B0
		// (set) Token: 0x06001616 RID: 5654 RVA: 0x0005F6B8 File Offset: 0x0005D8B8
		internal double p000023
		{
			get
			{
				return this.f000134;
			}
			set
			{
				this.f000134 = value;
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x0005F6C4 File Offset: 0x0005D8C4
		// (set) Token: 0x06001618 RID: 5656 RVA: 0x0005F6CC File Offset: 0x0005D8CC
		internal double p000024
		{
			get
			{
				return this.f000135;
			}
			set
			{
				this.f000135 = value;
			}
		}

		// Token: 0x040015B2 RID: 5554
		private double f000134;

		// Token: 0x040015B3 RID: 5555
		private double f000135;
	}
}
