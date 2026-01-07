using System;
using System.Collections;
using System.Reflection;
using Aspose.Words.NS019;

namespace Aspose.Words.NS015
{
	// Token: 0x02000230 RID: 560
	[DefaultMember("Item")]
	internal class c000147 : ArrayList
	{
		// Token: 0x0600133C RID: 4924 RVA: 0x0004F3E8 File Offset: 0x0004D5E8
		internal c000147()
		{
			this.f0006c2 = new c000066();
			this.f0006c3 = 1;
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x0004F404 File Offset: 0x0004D604
		// (set) Token: 0x0600133E RID: 4926 RVA: 0x0004F414 File Offset: 0x0004D614
		internal c000145 p000013
		{
			get
			{
				return base[p0] as c000145;
			}
			set
			{
				base[p0] = value;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x0004F420 File Offset: 0x0004D620
		// (set) Token: 0x06001340 RID: 4928 RVA: 0x0004F428 File Offset: 0x0004D628
		internal c000066 p0000ba
		{
			get
			{
				return this.f0006c2;
			}
			set
			{
				this.f0006c2 = value;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x0004F434 File Offset: 0x0004D634
		// (set) Token: 0x06001342 RID: 4930 RVA: 0x0004F43C File Offset: 0x0004D63C
		internal int p0000bb
		{
			get
			{
				return this.f0006c3;
			}
			set
			{
				this.f0006c3 = value;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x0004F448 File Offset: 0x0004D648
		// (set) Token: 0x06001344 RID: 4932 RVA: 0x0004F450 File Offset: 0x0004D650
		internal string p0000bc
		{
			get
			{
				return this.f0006c4;
			}
			set
			{
				this.f0006c4 = value;
			}
		}

		// Token: 0x0400147A RID: 5242
		private c000066 f0006c2;

		// Token: 0x0400147B RID: 5243
		private int f0006c3;

		// Token: 0x0400147C RID: 5244
		private string f0006c4;
	}
}
