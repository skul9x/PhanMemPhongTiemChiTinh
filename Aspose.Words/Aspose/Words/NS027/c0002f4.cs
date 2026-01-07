using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS016;

namespace Aspose.Words.NS027
{
	// Token: 0x020002E6 RID: 742
	internal class c0002f4 : i000219
	{
		// Token: 0x06001A2A RID: 6698 RVA: 0x00079E48 File Offset: 0x00078048
		internal c0002f4(Inline node, string text, bool isSmallCapsLowerCase)
		{
			c000222 c = new c000222(this);
			c.m000720(text, node.Font);
			this.f000f46 = node;
			this.f000fa6 = isSmallCapsLowerCase;
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x00079E94 File Offset: 0x00078094
		public void m0006fb(Font p0, string p1, enum0001bd p2)
		{
			this.f0004ff.Add(p1);
			this.f000f68.Add(p2);
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x00079EB8 File Offset: 0x000780B8
		public void m0006fc(Font p0)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x00079EC0 File Offset: 0x000780C0
		public void m0006fd(Font p0)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x00079EC8 File Offset: 0x000780C8
		public void m0006fe(Font p0)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x00079ED0 File Offset: 0x000780D0
		public void m0006ff(Font p0)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x00079ED8 File Offset: 0x000780D8
		public void m000700(Font p0)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x00079EE0 File Offset: 0x000780E0
		public void m000701(Font p0)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x00079EE8 File Offset: 0x000780E8
		public void m000702(Font p0)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x00079EF0 File Offset: 0x000780F0
		public void m000703(Font p0)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001A34 RID: 6708 RVA: 0x00079EF8 File Offset: 0x000780F8
		public bool p00003f
		{
			get
			{
				return 0 >= this.f0004ff.Count;
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001A35 RID: 6709 RVA: 0x00079F0C File Offset: 0x0007810C
		public Inline p00020a
		{
			get
			{
				return this.f000f46;
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001A36 RID: 6710 RVA: 0x00079F14 File Offset: 0x00078114
		public bool p000254
		{
			get
			{
				return this.f000fa6;
			}
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x00079F1C File Offset: 0x0007811C
		public bool m000951(out string p0, out enum0001bd p1)
		{
			p0 = "";
			p1 = enum0001bd.f000930;
			if (this.p00003f)
			{
				return false;
			}
			p0 = (string)this.f0004ff[0];
			p1 = (enum0001bd)this.f000f68[0];
			this.f0004ff.RemoveAt(0);
			this.f000f68.RemoveAt(0);
			return true;
		}

		// Token: 0x040017F9 RID: 6137
		private readonly ArrayList f0004ff = new ArrayList();

		// Token: 0x040017FA RID: 6138
		private readonly ArrayList f000f68 = new ArrayList();

		// Token: 0x040017FB RID: 6139
		private readonly Inline f000f46;

		// Token: 0x040017FC RID: 6140
		private readonly bool f000fa6;
	}
}
