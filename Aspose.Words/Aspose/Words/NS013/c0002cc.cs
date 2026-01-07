using System;
using System.Collections;

namespace Aspose.Words.NS013
{
	// Token: 0x020001C8 RID: 456
	internal class c0002cc
	{
		// Token: 0x06001122 RID: 4386 RVA: 0x00040564 File Offset: 0x0003E764
		internal c0002cc(bool isEasy)
		{
			this.f000ab4 = new c0002cb(this);
			this.f000f53 = (isEasy ? null : new Hashtable());
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x00040598 File Offset: 0x0003E798
		// (set) Token: 0x06001125 RID: 4389 RVA: 0x000405A0 File Offset: 0x0003E7A0
		internal c0002cb p00016e
		{
			get
			{
				return this.f000ab4;
			}
			set
			{
				this.f000ab4 = value;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x000405AC File Offset: 0x0003E7AC
		internal bool p000213
		{
			get
			{
				return null == this.f000f53;
			}
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x000405B8 File Offset: 0x0003E7B8
		internal c0002cb m000901(object p0)
		{
			if (this.p000213)
			{
				return null;
			}
			if (p0 == null)
			{
				p0 = c0002cc.f000f52;
			}
			object obj = this.f000f53[p0];
			if (obj == null)
			{
				return null;
			}
			c0002cb c0002cb = obj as c0002cb;
			if (c0002cb != null)
			{
				return c0002cb;
			}
			ArrayList arrayList = obj as ArrayList;
			if (arrayList != null)
			{
				return arrayList[0] as c0002cb;
			}
			throw new InvalidOperationException(string.Intern("Object register is broken."));
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x00040620 File Offset: 0x0003E820
		internal void m000902(c0002cb p0)
		{
			if (this.p000213)
			{
				return;
			}
			object p0001fd = p0.p0001fd;
			if (p0001fd == null)
			{
				p0001fd = c0002cc.f000f52;
			}
			object obj = this.f000f53[p0001fd];
			if (obj == null)
			{
				this.f000f53.Add(p0001fd, p0);
				return;
			}
			if (obj is c0002cb)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(obj);
				arrayList.Add(p0);
				this.f000f53[p0001fd] = arrayList;
				return;
			}
			ArrayList arrayList2 = obj as ArrayList;
			if (arrayList2 == null)
			{
				throw new InvalidOperationException(string.Intern("Object register is broken."));
			}
			arrayList2.Add(p0);
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x000406B4 File Offset: 0x0003E8B4
		internal void m000903(c0002cb p0)
		{
			if (this.p000213)
			{
				return;
			}
			object p0001fd = p0.p0001fd;
			if (p0001fd == null)
			{
				p0001fd = c0002cc.f000f52;
			}
			object obj = this.f000f53[p0001fd];
			if (obj is c0002cb)
			{
				this.f000f53.Remove(p0001fd);
				return;
			}
			ArrayList arrayList = obj as ArrayList;
			if (arrayList == null)
			{
				throw new InvalidOperationException(string.Intern("Node register is broken."));
			}
			arrayList.Remove(p0);
			if (1 == arrayList.Count)
			{
				this.f000f53[p0001fd] = arrayList[0];
			}
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x0004073C File Offset: 0x0003E93C
		internal c0002cb m00090c(int p0, out int p1, out int p2)
		{
			c0002cb c0002cb = this.f000ab4;
			p1 = 0;
			p2 = 0;
			while (!c0002cb.p00020c)
			{
				if (c0002cb.p00020d.p00001b + p1 - 1 < p0)
				{
					p1 += c0002cb.p00020d.p00001b;
					p2 += c0002cb.p00020d.p000006;
					c0002cb = c0002cb.p00020e;
				}
				else
				{
					c0002cb = c0002cb.p00020d;
				}
			}
			return c0002cb;
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x000407A4 File Offset: 0x0003E9A4
		internal c0002cb m00090d(int p0, out int p1)
		{
			c0002cb c0002cb = this.f000ab4;
			int num = 0;
			int num2 = 0;
			while (!c0002cb.p00020c)
			{
				if (c0002cb.p00020d.p000006 + num - 1 < p0)
				{
					num += c0002cb.p00020d.p000006;
					num2 += c0002cb.p00020d.p00001b;
					c0002cb = c0002cb.p00020e;
				}
				else
				{
					c0002cb = c0002cb.p00020d;
				}
			}
			p1 = num2;
			return c0002cb;
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x00040808 File Offset: 0x0003EA08
		internal void m00090e(c0002cb p0, out int p1, out int p2)
		{
			p1 = 0;
			p2 = 0;
			c0002cb c0002cb = p0;
			while (c0002cb.p000212 != null)
			{
				if (c0002cb.p000212.p00020e == c0002cb)
				{
					p1 += c0002cb.p000212.p00020d.p00001b;
					p2 += c0002cb.p000212.p00020d.p000006;
				}
				c0002cb = c0002cb.p000212;
			}
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x00040868 File Offset: 0x0003EA68
		internal void m00090b()
		{
			this.f000f4a++;
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x00040878 File Offset: 0x0003EA78
		internal bool m0008fe(ref int p0)
		{
			if (p0 == this.f000f4a)
			{
				return false;
			}
			p0 = this.f000f4a;
			return true;
		}

		// Token: 0x04000F44 RID: 3908
		private static readonly object f000f52 = new object();

		// Token: 0x04000F45 RID: 3909
		private readonly Hashtable f000f53;

		// Token: 0x04000F46 RID: 3910
		private c0002cb f000ab4;

		// Token: 0x04000F47 RID: 3911
		private int f000f4a;
	}
}
