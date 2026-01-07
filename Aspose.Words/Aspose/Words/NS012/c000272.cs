using System;

namespace Aspose.Words.NS012
{
	// Token: 0x02000169 RID: 361
	internal class c000272
	{
		// Token: 0x06000E19 RID: 3609 RVA: 0x00038DA8 File Offset: 0x00036FA8
		private c000272()
		{
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x00038DB0 File Offset: 0x00036FB0
		internal static enum000165 m000815(enum000165 p0)
		{
			switch (p0)
			{
			case enum000165.f000723:
				return enum000165.f000724;
			case enum000165.f000724:
				return enum000165.f000723;
			default:
				throw new InvalidOperationException(string.Intern("Not expected other boolex values here."));
			}
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x00038DE4 File Offset: 0x00036FE4
		internal static enum000165 m000816(bool p0)
		{
			if (!p0)
			{
				return enum000165.f000723;
			}
			return enum000165.f000724;
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x00038DEC File Offset: 0x00036FEC
		internal static bool m000817(enum000165 p0)
		{
			switch (p0)
			{
			case enum000165.f000723:
				return false;
			case enum000165.f000724:
				return true;
			default:
				throw new InvalidOperationException(string.Intern("Not expected other boolex values here."));
			}
		}
	}
}
