using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005AD RID: 1453
	internal class c000627
	{
		// Token: 0x06003876 RID: 14454 RVA: 0x00130AFC File Offset: 0x0012ECFC
		private c000627()
		{
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x00130B04 File Offset: 0x0012ED04
		protected c000627(string fullName, string shortName)
		{
			this.f001bc4 = fullName;
			this.f001bc5 = shortName;
		}

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06003879 RID: 14457 RVA: 0x00130B90 File Offset: 0x0012ED90
		internal static c000627 p0004fc
		{
			get
			{
				return c000627.f001bc6;
			}
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x0600387A RID: 14458 RVA: 0x00130B98 File Offset: 0x0012ED98
		internal static c000627 p0004fd
		{
			get
			{
				return c000627.f001bc7;
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x0600387B RID: 14459 RVA: 0x00130BA0 File Offset: 0x0012EDA0
		internal static c000627 p0004fe
		{
			get
			{
				return c000627.f001bc8;
			}
		}

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x0600387C RID: 14460 RVA: 0x00130BA8 File Offset: 0x0012EDA8
		internal static c000627 p0004ff
		{
			get
			{
				return c000627.f001bc9;
			}
		}

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x0600387D RID: 14461 RVA: 0x00130BB0 File Offset: 0x0012EDB0
		internal static c000627 p00000e
		{
			get
			{
				return c000627.f001bca;
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x0600387E RID: 14462 RVA: 0x00130BB8 File Offset: 0x0012EDB8
		internal string p000500
		{
			get
			{
				return this.f001bc4;
			}
		}

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x0600387F RID: 14463 RVA: 0x00130BC0 File Offset: 0x0012EDC0
		internal string p000501
		{
			get
			{
				return this.f001bc5;
			}
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06003880 RID: 14464 RVA: 0x00130BC8 File Offset: 0x0012EDC8
		internal int p000502
		{
			get
			{
				int result = 0;
				if (this.f001bc5 == "G")
				{
					result = 1;
				}
				else if (this.f001bc5 == "RGB")
				{
					result = 3;
				}
				else if (this.f001bc5 == "CMYK")
				{
					result = 4;
				}
				else if (this.f001bc5 == "I")
				{
					result = 1;
				}
				return result;
			}
		}

		// Token: 0x04002893 RID: 10387
		private readonly string f001bc4;

		// Token: 0x04002894 RID: 10388
		private readonly string f001bc5;

		// Token: 0x04002895 RID: 10389
		private static readonly c000627 f001bc6 = new c000627("DeviceGray", "G");

		// Token: 0x04002896 RID: 10390
		private static readonly c000627 f001bc7 = new c000627("DeviceRGB", "RGB");

		// Token: 0x04002897 RID: 10391
		private static readonly c000627 f001bc8 = new c000627("DeviceCMYK", "CMYK");

		// Token: 0x04002898 RID: 10392
		private static readonly c000627 f001bc9 = new c000627("Indexed", "I");

		// Token: 0x04002899 RID: 10393
		private static readonly c000627 f001bca = new c000627("Pattern", string.Empty);
	}
}
