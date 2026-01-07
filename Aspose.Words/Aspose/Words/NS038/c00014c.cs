using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace Aspose.Words.NS038
{
	// Token: 0x02000357 RID: 855
	internal struct c00014c
	{
		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06001E55 RID: 7765 RVA: 0x000A45D0 File Offset: 0x000A27D0
		// (set) Token: 0x06001E56 RID: 7766 RVA: 0x000A45D8 File Offset: 0x000A27D8
		public Image p0000bd
		{
			get
			{
				return this.f0006c6;
			}
			set
			{
				this.f0006c6 = value;
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001E57 RID: 7767 RVA: 0x000A45E4 File Offset: 0x000A27E4
		// (set) Token: 0x06001E58 RID: 7768 RVA: 0x000A45EC File Offset: 0x000A27EC
		public enum00014d p0000be
		{
			get
			{
				return this.f0006c7;
			}
			set
			{
				this.f0006c7 = value;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06001E59 RID: 7769 RVA: 0x000A45F8 File Offset: 0x000A27F8
		// (set) Token: 0x06001E5A RID: 7770 RVA: 0x000A4600 File Offset: 0x000A2800
		public EncoderParameters p0000bf
		{
			get
			{
				return this.f0006c8;
			}
			set
			{
				this.f0006c8 = value;
			}
		}

		// Token: 0x040019BF RID: 6591
		private Image f0006c6;

		// Token: 0x040019C0 RID: 6592
		private enum00014d f0006c7;

		// Token: 0x040019C1 RID: 6593
		private EncoderParameters f0006c8;
	}
}
