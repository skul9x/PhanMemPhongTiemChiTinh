using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS048;

namespace Aspose.Words.NS056
{
	// Token: 0x02000479 RID: 1145
	internal class c0004f0
	{
		// Token: 0x06002921 RID: 10529 RVA: 0x000E5864 File Offset: 0x000E3A64
		internal c0004f0(c000216 saveInfo, c0004f1 writer, c0004ee target)
		{
			this.f001788 = saveInfo;
			this.f0000c2 = writer;
			this.f00012d = new c0004e6(target, this.p00001f.SaveOptions.ExportPrettyFormat);
			this.f001789 = new c0004f2(this);
			this.f00178a = new c0004eb(this);
			this.f00178b = new c0003bc(true);
			this.f00178c = new c0003be(true);
			this.f00149e = new c0003c6();
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x000E58DC File Offset: 0x000E3ADC
		internal int m000d0a(string p0)
		{
			return this.f001788.f000ade.FontInfos.m000c0e(p0);
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x000E58F4 File Offset: 0x000E3AF4
		internal int m000b2b(Color p0)
		{
			return this.p00038c.m000b2b(p0);
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06002924 RID: 10532 RVA: 0x000E5904 File Offset: 0x000E3B04
		internal Document p00001f
		{
			get
			{
				return this.f001788.f000ade;
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06002925 RID: 10533 RVA: 0x000E5914 File Offset: 0x000E3B14
		internal c0003bc p00038c
		{
			get
			{
				return this.f00178b;
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06002926 RID: 10534 RVA: 0x000E591C File Offset: 0x000E3B1C
		internal c0003be p00038d
		{
			get
			{
				return this.f00178c;
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06002927 RID: 10535 RVA: 0x000E5924 File Offset: 0x000E3B24
		internal c0003c6 p00038e
		{
			get
			{
				return this.f00149e;
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06002928 RID: 10536 RVA: 0x000E592C File Offset: 0x000E3B2C
		internal c000216 p00012c
		{
			get
			{
				return this.f001788;
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06002929 RID: 10537 RVA: 0x000E5934 File Offset: 0x000E3B34
		internal c0004e6 p000277
		{
			get
			{
				return this.f00012d;
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x0600292A RID: 10538 RVA: 0x000E593C File Offset: 0x000E3B3C
		internal c0004f1 p00038f
		{
			get
			{
				return this.f0000c2;
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x0600292B RID: 10539 RVA: 0x000E5944 File Offset: 0x000E3B44
		internal c0004f2 p000390
		{
			get
			{
				return this.f001789;
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x0600292C RID: 10540 RVA: 0x000E594C File Offset: 0x000E3B4C
		internal c0004eb p000391
		{
			get
			{
				return this.f00178a;
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x0600292D RID: 10541 RVA: 0x000E5954 File Offset: 0x000E3B54
		// (set) Token: 0x0600292E RID: 10542 RVA: 0x000E595C File Offset: 0x000E3B5C
		internal bool p00012b
		{
			get
			{
				return this.f00178d;
			}
			set
			{
				this.f00178d = value;
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x0600292F RID: 10543 RVA: 0x000E5968 File Offset: 0x000E3B68
		// (set) Token: 0x06002930 RID: 10544 RVA: 0x000E5970 File Offset: 0x000E3B70
		internal int p000392
		{
			get
			{
				return this.f00178e;
			}
			set
			{
				this.f00178e = value;
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06002931 RID: 10545 RVA: 0x000E597C File Offset: 0x000E3B7C
		// (set) Token: 0x06002932 RID: 10546 RVA: 0x000E5984 File Offset: 0x000E3B84
		internal int p000393
		{
			get
			{
				return this.f00178f;
			}
			set
			{
				this.f00178f = value;
			}
		}

		// Token: 0x04002142 RID: 8514
		private readonly c000216 f001788;

		// Token: 0x04002143 RID: 8515
		private readonly c0004e6 f00012d;

		// Token: 0x04002144 RID: 8516
		private readonly c0004f1 f0000c2;

		// Token: 0x04002145 RID: 8517
		private readonly c0004f2 f001789;

		// Token: 0x04002146 RID: 8518
		private readonly c0004eb f00178a;

		// Token: 0x04002147 RID: 8519
		private readonly c0003bc f00178b;

		// Token: 0x04002148 RID: 8520
		private readonly c0003be f00178c;

		// Token: 0x04002149 RID: 8521
		private readonly c0003c6 f00149e;

		// Token: 0x0400214A RID: 8522
		private bool f00178d;

		// Token: 0x0400214B RID: 8523
		private int f00178e;

		// Token: 0x0400214C RID: 8524
		private int f00178f;
	}
}
