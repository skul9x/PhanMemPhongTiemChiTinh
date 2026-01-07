using System;
using System.Collections;
using Aspose.Words.Fonts;

namespace Aspose.Words.NS046
{
	// Token: 0x020003FA RID: 1018
	internal class c0003a4
	{
		// Token: 0x06002486 RID: 9350 RVA: 0x000C6748 File Offset: 0x000C4948
		internal c0003a4(int defaultFontCode)
		{
			this.f001451 = defaultFontCode;
		}

		// Token: 0x06002488 RID: 9352 RVA: 0x000C6778 File Offset: 0x000C4978
		internal void m000063(int p0, FontInfo p1)
		{
			this.f0001e8[p0] = p1;
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x000C678C File Offset: 0x000C498C
		internal FontInfo m000aca(int p0)
		{
			FontInfo fontInfo = (FontInfo)this.f0001e8[p0];
			if (fontInfo != null)
			{
				return fontInfo;
			}
			fontInfo = (FontInfo)this.f0001e8[this.f001451];
			if (fontInfo == null)
			{
				return c0003a4.f001456;
			}
			return fontInfo;
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x000C67DC File Offset: 0x000C49DC
		internal string m000acb(int p0)
		{
			FontInfo fontInfo = this.m000aca(p0);
			return fontInfo.Name;
		}

		// Token: 0x04001E72 RID: 7794
		private readonly Hashtable f0001e8 = new Hashtable();

		// Token: 0x04001E73 RID: 7795
		private readonly int f001451;

		// Token: 0x04001E74 RID: 7796
		private static readonly FontInfo f001456 = new FontInfo("Times New Roman");
	}
}
