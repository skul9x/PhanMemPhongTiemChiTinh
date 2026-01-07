using System;

namespace Aspose.Words.NS012
{
	// Token: 0x02000160 RID: 352
	internal class c00021d
	{
		// Token: 0x06000D9F RID: 3487 RVA: 0x00036D18 File Offset: 0x00034F18
		internal string m000715(int p0, NumberStyle p1, string p2)
		{
			this.f000aee.p000186 = p0;
			switch (p1)
			{
			case NumberStyle.Arabic:
				return this.f000aee.m0012ec();
			case NumberStyle.UppercaseRoman:
				return this.f000aee.m0012f2();
			case NumberStyle.LowercaseRoman:
				return this.f000aee.m0012f1();
			case NumberStyle.UppercaseLetter:
				return this.f000aee.m0012ef();
			case NumberStyle.LowercaseLetter:
				return this.f000aee.m0012ee();
			case NumberStyle.Ordinal:
				return this.f000aee.m0012f3();
			case NumberStyle.Number:
				return this.f000aee.m0012f4();
			case NumberStyle.OrdinalText:
				return this.f000aee.m0012f5();
			default:
				switch (p1)
				{
				case NumberStyle.LeadingZero:
					return p0.ToString("0#");
				case NumberStyle.Bullet:
					return ((byte)p2[0]).ToString();
				default:
					if (p1 != NumberStyle.None)
					{
						return this.f000aee.m0012ec();
					}
					return "";
				}
				break;
			}
		}

		// Token: 0x04000B12 RID: 2834
		private readonly c00021e f000aee = new c00021e();
	}
}
