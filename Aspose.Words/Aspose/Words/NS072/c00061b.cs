using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005A4 RID: 1444
	internal class c00061b
	{
		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x060037BD RID: 14269 RVA: 0x0012F254 File Offset: 0x0012D454
		// (set) Token: 0x060037BE RID: 14270 RVA: 0x0012F25C File Offset: 0x0012D45C
		public int p0004d2
		{
			get
			{
				return this.f001b9f;
			}
			set
			{
				this.f001b9f = value;
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x060037BF RID: 14271 RVA: 0x0012F268 File Offset: 0x0012D468
		// (set) Token: 0x060037C0 RID: 14272 RVA: 0x0012F270 File Offset: 0x0012D470
		public int p0004d3
		{
			get
			{
				return this.f001610;
			}
			set
			{
				this.f001610 = value;
			}
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x060037C1 RID: 14273 RVA: 0x0012F27C File Offset: 0x0012D47C
		// (set) Token: 0x060037C2 RID: 14274 RVA: 0x0012F284 File Offset: 0x0012D484
		public int p0004d4
		{
			get
			{
				return this.f001611;
			}
			set
			{
				this.f001611 = value;
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x060037C3 RID: 14275 RVA: 0x0012F290 File Offset: 0x0012D490
		// (set) Token: 0x060037C4 RID: 14276 RVA: 0x0012F298 File Offset: 0x0012D498
		public enum00061c p0004d5
		{
			get
			{
				return this.f001612;
			}
			set
			{
				this.f001612 = value;
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x060037C5 RID: 14277 RVA: 0x0012F2A4 File Offset: 0x0012D4A4
		// (set) Token: 0x060037C6 RID: 14278 RVA: 0x0012F2AC File Offset: 0x0012D4AC
		public enum00061d p0004d6
		{
			get
			{
				return this.f001ba0;
			}
			set
			{
				this.f001ba0 = value;
			}
		}

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x060037C7 RID: 14279 RVA: 0x0012F2B8 File Offset: 0x0012D4B8
		// (set) Token: 0x060037C8 RID: 14280 RVA: 0x0012F2C0 File Offset: 0x0012D4C0
		public int p0004d7
		{
			get
			{
				return this.f001606;
			}
			set
			{
				if (value < 0 || value > 100)
				{
					throw new ArgumentException("value");
				}
				this.f001606 = value;
			}
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x060037C9 RID: 14281 RVA: 0x0012F2E0 File Offset: 0x0012D4E0
		// (set) Token: 0x060037CA RID: 14282 RVA: 0x0012F2E8 File Offset: 0x0012D4E8
		public bool p0004d8
		{
			get
			{
				return this.f001613;
			}
			set
			{
				this.f001613 = value;
			}
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x060037CB RID: 14283 RVA: 0x0012F2F4 File Offset: 0x0012D4F4
		// (set) Token: 0x060037CC RID: 14284 RVA: 0x0012F2FC File Offset: 0x0012D4FC
		public bool p0004d9
		{
			get
			{
				return this.f001ba1;
			}
			set
			{
				this.f001ba1 = value;
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x060037CD RID: 14285 RVA: 0x0012F308 File Offset: 0x0012D508
		// (set) Token: 0x060037CE RID: 14286 RVA: 0x0012F310 File Offset: 0x0012D510
		public enum00061e p0004da
		{
			get
			{
				return this.f001614;
			}
			set
			{
				this.f001614 = value;
			}
		}

		// Token: 0x04002863 RID: 10339
		private int f001b9f;

		// Token: 0x04002864 RID: 10340
		private int f001610;

		// Token: 0x04002865 RID: 10341
		private int f001611;

		// Token: 0x04002866 RID: 10342
		private enum00061c f001612 = enum00061c.f001ba2;

		// Token: 0x04002867 RID: 10343
		private enum00061d f001ba0;

		// Token: 0x04002868 RID: 10344
		private int f001606 = 50;

		// Token: 0x04002869 RID: 10345
		private bool f001613 = true;

		// Token: 0x0400286A RID: 10346
		private bool f001ba1;

		// Token: 0x0400286B RID: 10347
		private enum00061e f001614;
	}
}
