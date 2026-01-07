using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005A9 RID: 1449
	internal abstract class c000623
	{
		// Token: 0x0600382D RID: 14381 RVA: 0x001301A4 File Offset: 0x0012E3A4
		internal c000623(c000624 context)
		{
			this.f000129 = context;
			this.f0001ce = context.m00114a();
			if (this.p0004e5)
			{
				this.f001bae = this.m001149();
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x0600382E RID: 14382 RVA: 0x001301D4 File Offset: 0x0012E3D4
		internal int p0000a6
		{
			get
			{
				return this.f0001ce;
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x0600382F RID: 14383 RVA: 0x001301DC File Offset: 0x0012E3DC
		internal string p0004e4
		{
			get
			{
				return string.Format("{0} 0 R", this.f0001ce);
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x06003830 RID: 14384 RVA: 0x001301F4 File Offset: 0x0012E3F4
		internal bool p0004e5
		{
			get
			{
				return this.p0004e7 != enum000629.f0000e3;
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x06003831 RID: 14385 RVA: 0x00130204 File Offset: 0x0012E404
		internal string p0004e6
		{
			get
			{
				return this.f001bae;
			}
		}

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06003832 RID: 14386 RVA: 0x0013020C File Offset: 0x0012E40C
		internal virtual enum000629 p0004e7
		{
			get
			{
				return enum000629.f0000e3;
			}
		}

		// Token: 0x06003833 RID: 14387
		public abstract void WriteToPdf(c000621 writer);

		// Token: 0x06003834 RID: 14388 RVA: 0x00130210 File Offset: 0x0012E410
		internal virtual string m001149()
		{
			if (!this.p0004e5)
			{
				throw new InvalidOperationException(string.Intern("Tried to generate a resource name not being a resource."));
			}
			return string.Format("{0}{1}", c00062a.m001166(this.p0004e7), this.f000129.p0004df.m00115d(this.p0004e7) + 1);
		}

		// Token: 0x04002877 RID: 10359
		protected c000624 f000129;

		// Token: 0x04002878 RID: 10360
		protected string f001bae;

		// Token: 0x04002879 RID: 10361
		private readonly int f0001ce;
	}
}
