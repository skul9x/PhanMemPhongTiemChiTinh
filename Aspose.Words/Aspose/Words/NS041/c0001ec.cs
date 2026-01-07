using System;
using System.IO;

namespace Aspose.Words.NS041
{
	// Token: 0x020003A7 RID: 935
	internal class c0001ec
	{
		// Token: 0x06002123 RID: 8483 RVA: 0x000AF820 File Offset: 0x000ADA20
		internal static long m0006b5(uint p0, bool p1)
		{
			if (p1)
			{
				return (long)((ulong)((p0 + 1U) * 512U));
			}
			return (long)((ulong)(p0 * 64U));
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x000AF838 File Offset: 0x000ADA38
		internal static uint m0006b6(long p0, bool p1)
		{
			if (p1)
			{
				return (uint)(p0 / 512L - 1L);
			}
			return (uint)(p0 / 64L);
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x000AF850 File Offset: 0x000ADA50
		internal static void m0006b7(BinaryWriter p0)
		{
			while (p0.BaseStream.Position % 512L != 0L)
			{
				p0.Write(uint.MaxValue);
			}
		}

		// Token: 0x04001CE9 RID: 7401
		internal const int f000a86 = 512;

		// Token: 0x04001CEA RID: 7402
		internal const int f000a87 = 64;

		// Token: 0x04001CEB RID: 7403
		internal const int f000a88 = 4;

		// Token: 0x04001CEC RID: 7404
		internal const int f000a89 = 128;

		// Token: 0x04001CED RID: 7405
		internal const int f000a8a = 127;
	}
}
