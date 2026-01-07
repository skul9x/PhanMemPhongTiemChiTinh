using System;

namespace Aspose.Words.NS046
{
	// Token: 0x020003F5 RID: 1013
	internal class c00039e
	{
		// Token: 0x06002459 RID: 9305 RVA: 0x000C4948 File Offset: 0x000C2B48
		internal c00039e(string name, enum00039f type)
		{
			this.f00055e = name;
			this.f000041 = type;
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x0600245A RID: 9306 RVA: 0x000C4960 File Offset: 0x000C2B60
		internal string p0000a1
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x0600245B RID: 9307 RVA: 0x000C4968 File Offset: 0x000C2B68
		internal enum00039f p00000a
		{
			get
			{
				return this.f000041;
			}
		}

		// Token: 0x04001E5F RID: 7775
		private readonly string f00055e;

		// Token: 0x04001E60 RID: 7776
		private readonly enum00039f f000041;
	}
}
