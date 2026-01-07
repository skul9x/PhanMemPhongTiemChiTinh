using System;

namespace Aspose.Words.NS067
{
	// Token: 0x0200052B RID: 1323
	internal class c0005ab : c00057a
	{
		// Token: 0x060032A6 RID: 12966 RVA: 0x00119A54 File Offset: 0x00117C54
		internal c0005ab(c0005a4 layoutModel)
		{
			this.f001f69 = layoutModel;
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x060032A7 RID: 12967 RVA: 0x00119A64 File Offset: 0x00117C64
		internal override c00058a p000238
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x060032A8 RID: 12968 RVA: 0x00119A6C File Offset: 0x00117C6C
		internal override StoryType p000403
		{
			get
			{
				return StoryType.MainText;
			}
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x060032A9 RID: 12969 RVA: 0x00119A70 File Offset: 0x00117C70
		internal override c000588 p0003f8
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x060032AA RID: 12970 RVA: 0x00119A74 File Offset: 0x00117C74
		internal override c0005a4 p0003f9
		{
			get
			{
				return this.f001f69;
			}
		}

		// Token: 0x060032AB RID: 12971 RVA: 0x00119A7C File Offset: 0x00117C7C
		internal override c00057a m0013c4()
		{
			return base.m0013c5(new c0005ab(this.p0003f9));
		}

		// Token: 0x04002687 RID: 9863
		private readonly c0005a4 f001f69;
	}
}
