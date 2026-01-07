using System;
using System.Drawing;

namespace Aspose.Words.NS027
{
	// Token: 0x020002D4 RID: 724
	internal class c0002d2
	{
		// Token: 0x06001982 RID: 6530 RVA: 0x000766A4 File Offset: 0x000748A4
		internal c0002d2(BorderCollection borders)
		{
			this.f000f61 = borders;
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001983 RID: 6531 RVA: 0x000766B4 File Offset: 0x000748B4
		internal Border p00021d
		{
			get
			{
				return this.f000f61.Left;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001984 RID: 6532 RVA: 0x000766C4 File Offset: 0x000748C4
		internal Border p00021e
		{
			get
			{
				return this.f000f61.Right;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001985 RID: 6533 RVA: 0x000766D4 File Offset: 0x000748D4
		internal Border p00021f
		{
			get
			{
				return this.f000f61.Top;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001986 RID: 6534 RVA: 0x000766E4 File Offset: 0x000748E4
		internal Border p000220
		{
			get
			{
				return this.f000f61.Bottom;
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001987 RID: 6535 RVA: 0x000766F4 File Offset: 0x000748F4
		// (set) Token: 0x06001988 RID: 6536 RVA: 0x000766FC File Offset: 0x000748FC
		internal RectangleF p000221
		{
			get
			{
				return this.f000f62;
			}
			set
			{
				this.f000f62 = value;
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x00076708 File Offset: 0x00074908
		// (set) Token: 0x0600198A RID: 6538 RVA: 0x00076710 File Offset: 0x00074910
		internal bool p000234
		{
			get
			{
				return this.f000f63;
			}
			set
			{
				this.f000f63 = value;
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x0600198B RID: 6539 RVA: 0x0007671C File Offset: 0x0007491C
		internal bool p000235
		{
			get
			{
				return this.f000f61.p000235;
			}
		}

		// Token: 0x040017C7 RID: 6087
		private readonly BorderCollection f000f61;

		// Token: 0x040017C8 RID: 6088
		private RectangleF f000f62;

		// Token: 0x040017C9 RID: 6089
		private bool f000f63;
	}
}
