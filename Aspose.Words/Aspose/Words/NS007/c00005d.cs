using System;
using System.IO;
using Aspose.Words.NS003;
using Aspose.Words.NS012;
using Aspose.Words.NS019;

namespace Aspose.Words.NS007
{
	// Token: 0x020000D8 RID: 216
	internal class c00005d : i0001af
	{
		// Token: 0x0600091D RID: 2333 RVA: 0x00023DD4 File Offset: 0x00021FD4
		internal c00005d(BinaryReader dataReader, c000051 revisionAuthors, bool isIgnoreCantSplitOld)
		{
			this.f001e17 = new c00005b(this, dataReader);
			this.f000b86 = new c000059(dataReader, revisionAuthors);
			this.f001e22 = new c000056(dataReader, revisionAuthors, isIgnoreCantSplitOld);
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00023E04 File Offset: 0x00022004
		internal void m00001a(c0000a3 p0, byte[] p1)
		{
			this.f000ada = new c00028a();
			this.f001e23 = new c000055();
			this.f0006c2 = null;
			this.f000b86.m001267(this.f000ada, this.f001e23);
			this.f000ada.SetAttr(1000, p0.p0002ee);
			this.f001e17.m00001a(p0.p00005d);
			this.f001e17.m00001a(p1);
			if (this.f0006c2 != null)
			{
				this.f001e22.m001268();
			}
			this.f000b86.m001268();
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x00023E9C File Offset: 0x0002209C
		internal c00028a p00017d
		{
			get
			{
				return this.f000ada;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x00023EA4 File Offset: 0x000220A4
		internal c000055 p000562
		{
			get
			{
				return this.f001e23;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x00023EAC File Offset: 0x000220AC
		internal c000066 p0000ba
		{
			get
			{
				return this.f0006c2;
			}
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00023EB4 File Offset: 0x000220B4
		bool i0001af.m0005dc(enum000097 p0, enum000053 p1, int p2, BinaryReader p3)
		{
			if (p1 == enum000053.f0000c4)
			{
				return this.f000b86.m0005dc(p0, p1, p2, p3);
			}
			if (p1 != enum000053.f0000c8)
			{
				return true;
			}
			if (this.f0006c2 == null)
			{
				this.f0006c2 = new c000066();
				this.f001e22.m001267(this.f0006c2);
			}
			return this.f001e22.m0005dc(p0, p1, p2, p3);
		}

		// Token: 0x040007F9 RID: 2041
		private c00005b f001e17;

		// Token: 0x040007FA RID: 2042
		private c000059 f000b86;

		// Token: 0x040007FB RID: 2043
		private c000056 f001e22;

		// Token: 0x040007FC RID: 2044
		private c00028a f000ada;

		// Token: 0x040007FD RID: 2045
		private c000055 f001e23;

		// Token: 0x040007FE RID: 2046
		private c000066 f0006c2;
	}
}
