using System;
using System.Security.Cryptography;

namespace Aspose.Words.NS058
{
	// Token: 0x020004AE RID: 1198
	internal abstract class c000526 : HashAlgorithm
	{
		// Token: 0x06002B28 RID: 11048 RVA: 0x000F3D08 File Offset: 0x000F1F08
		protected c000526()
		{
			this.HashSizeValue = 128;
		}

		// Token: 0x06002B29 RID: 11049 RVA: 0x000F3D1C File Offset: 0x000F1F1C
		public new static c000526 Create()
		{
			return c000526.Create("MD4");
		}

		// Token: 0x06002B2A RID: 11050 RVA: 0x000F3D28 File Offset: 0x000F1F28
		public new static c000526 Create(string hashName)
		{
			object obj = CryptoConfig.CreateFromName(hashName);
			if (obj == null)
			{
				obj = new c000521();
			}
			return (c000526)obj;
		}
	}
}
