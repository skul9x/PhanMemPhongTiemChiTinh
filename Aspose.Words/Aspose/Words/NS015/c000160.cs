using System;
using Aspose.Words.NS034;
using Aspose.Words.Tables;

namespace Aspose.Words.NS015
{
	// Token: 0x02000239 RID: 569
	internal class c000160 : c00015a
	{
		// Token: 0x06001388 RID: 5000 RVA: 0x0004F79C File Offset: 0x0004D99C
		internal c000160()
		{
			this.f0006b2 = new c00015d();
			this.f000722 = new c000161();
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001389 RID: 5001 RVA: 0x0004F7BC File Offset: 0x0004D9BC
		// (set) Token: 0x0600138A RID: 5002 RVA: 0x0004F7C4 File Offset: 0x0004D9C4
		internal RowAlignment p0000df
		{
			get
			{
				return this.f000721;
			}
			set
			{
				this.f000721 = value;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x0004F7D0 File Offset: 0x0004D9D0
		// (set) Token: 0x0600138C RID: 5004 RVA: 0x0004F7D8 File Offset: 0x0004D9D8
		internal c00015d p0000af
		{
			get
			{
				return this.f0006b2;
			}
			set
			{
				this.f0006b2 = value;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x0004F7E4 File Offset: 0x0004D9E4
		// (set) Token: 0x0600138E RID: 5006 RVA: 0x0004F7EC File Offset: 0x0004D9EC
		internal c000161 p0000e0
		{
			get
			{
				return this.f000722;
			}
			set
			{
				this.f000722 = value;
			}
		}

		// Token: 0x0400149A RID: 5274
		private c00015d f0006b2;

		// Token: 0x0400149B RID: 5275
		private RowAlignment f000721;

		// Token: 0x0400149C RID: 5276
		private c000161 f000722;
	}
}
