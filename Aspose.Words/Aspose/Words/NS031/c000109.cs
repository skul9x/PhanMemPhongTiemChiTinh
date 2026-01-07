using System;
using Aspose.Words.NS013;
using Aspose.Words.NS030;
using Aspose.Words.NS040;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x0200032E RID: 814
	internal class c000109 : c0004c6
	{
		// Token: 0x06001C84 RID: 7300 RVA: 0x00093B34 File Offset: 0x00091D34
		internal c000109(c0001f2 part) : base(part.p0000a4)
		{
			this.f000f20 = part;
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x00093B4C File Offset: 0x00091D4C
		internal string m0004a6(string p0)
		{
			c0001c9 c0001c = this.m0012b6(p0);
			string text = c0001c.p000138;
			if (c0001c.p000139)
			{
				if (text.StartsWith("file:///"))
				{
					text = c0001c4.m000679(text);
					text = text.Replace("file:///", "");
				}
			}
			else if (!c0001c4.m000675(text))
			{
				text = c0001c8.m00068f(this.f000f20.p0000a1, text);
			}
			return text;
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x00093BB4 File Offset: 0x00091DB4
		internal c0001c9 m0012b6(string p0)
		{
			return this.f000f20.p000137.m000691(p0);
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x00093BC8 File Offset: 0x00091DC8
		protected internal override LineStyle ReadLineStyle()
		{
			return c0000f3.m0002f1(base.p000158);
		}

		// Token: 0x04001914 RID: 6420
		private readonly c0001f2 f000f20;
	}
}
