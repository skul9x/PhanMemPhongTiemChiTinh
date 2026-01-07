using System;
using System.Collections;
using System.Diagnostics;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x0200050B RID: 1291
	internal abstract class c000584 : c00057e
	{
		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06002FFC RID: 12284 RVA: 0x001114BC File Offset: 0x0010F6BC
		// (set) Token: 0x06002FFD RID: 12285 RVA: 0x001114CC File Offset: 0x0010F6CC
		internal new c000584 p0003e8
		{
			get
			{
				return base.p0003e8 as c000584;
			}
			set
			{
				base.p0003e8 = value;
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06002FFE RID: 12286 RVA: 0x001114D8 File Offset: 0x0010F6D8
		// (set) Token: 0x06002FFF RID: 12287 RVA: 0x001114E8 File Offset: 0x0010F6E8
		internal new c000584 p00020b
		{
			get
			{
				return base.p00020b as c000584;
			}
			set
			{
				base.p00020b = value;
			}
		}

		// Token: 0x06003000 RID: 12288 RVA: 0x001114F4 File Offset: 0x0010F6F4
		internal virtual void m000f41(c00057e p0)
		{
			p0.m000f2e(this);
			p0.f001a2f = this;
			if (this.f001a40 == null || p0.m000f2a() == this.f001a40)
			{
				this.f001a40 = p0;
			}
			if (this.f001a3f == null || p0.m000f29() == this.f001a3f)
			{
				this.f001a3f = p0;
			}
		}

		// Token: 0x06003001 RID: 12289 RVA: 0x0011154C File Offset: 0x0010F74C
		internal virtual void m000f3e(c00057e p0)
		{
			p0.m000f2f(this);
			if (this.f001a3f == p0)
			{
				this.f001a3f = p0.m000f29();
			}
			if (this.f001a40 == p0)
			{
				this.f001a40 = p0.m000f2a();
			}
			p0.f001a2f = null;
			if (this.p00003f)
			{
				this.m000071();
			}
		}

		// Token: 0x06003002 RID: 12290 RVA: 0x001115A0 File Offset: 0x0010F7A0
		internal override bool m000909()
		{
			c00057e[] array = this.p0003e8.m0008dc(null, null);
			for (int i = 0; i < array.Length; i++)
			{
				this.p0003e8.m000f3e(array[i]);
				this.m000f41(array[i]);
			}
			return true;
		}

		// Token: 0x06003003 RID: 12291 RVA: 0x001115E4 File Offset: 0x0010F7E4
		internal virtual c000584 m000634(c00057e p0)
		{
			c000584 c = this.m0000f3() as c000584;
			this.f000a35.m000f41(this, null, c, true);
			c00057e c00057e = p0.m000f29();
			if (c00057e != null)
			{
				c00057e[] array = this.m0008dc(c00057e, null);
				for (int i = array.Length - 1; i >= 0; i--)
				{
					this.m000f3e(array[i]);
				}
				for (int j = 0; j < array.Length; j++)
				{
					c.m000f41(array[j]);
				}
			}
			return c;
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06003004 RID: 12292 RVA: 0x00111658 File Offset: 0x0010F858
		internal virtual bool p00003f
		{
			get
			{
				return null == this.f001a3f;
			}
		}

		// Token: 0x06003005 RID: 12293 RVA: 0x00111664 File Offset: 0x0010F864
		internal virtual c00057e[] m0008dc(c00057e p0, c00057e p1)
		{
			if (p0 == null)
			{
				p0 = this.f001a3f;
			}
			ArrayList arrayList = new ArrayList();
			while (p0 != null && p1 != p0 && this == p0.f001a2f)
			{
				arrayList.Add(p0);
				p0 = p0.m000f29();
			}
			return arrayList.ToArray(typeof(c00057e)) as c00057e[];
		}

		// Token: 0x06003006 RID: 12294 RVA: 0x001116BC File Offset: 0x0010F8BC
		internal override c00057e m0000f3()
		{
			c000584 c = base.m0000f3() as c000584;
			c.f001a3f = null;
			c.f001a40 = null;
			return c;
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06003007 RID: 12295 RVA: 0x001116E4 File Offset: 0x0010F8E4
		// (set) Token: 0x06003008 RID: 12296 RVA: 0x001116E8 File Offset: 0x0010F8E8
		internal virtual int p0003ff
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06003009 RID: 12297 RVA: 0x001116EC File Offset: 0x0010F8EC
		// (set) Token: 0x0600300A RID: 12298 RVA: 0x001116F0 File Offset: 0x0010F8F0
		internal virtual int p000400
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x0600300B RID: 12299 RVA: 0x001116F4 File Offset: 0x0010F8F4
		// (set) Token: 0x0600300C RID: 12300 RVA: 0x001116F8 File Offset: 0x0010F8F8
		internal virtual int p000401
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x0600300D RID: 12301 RVA: 0x001116FC File Offset: 0x0010F8FC
		// (set) Token: 0x0600300E RID: 12302 RVA: 0x00111704 File Offset: 0x0010F904
		internal override bool p0003f7
		{
			get
			{
				return this.f001a43;
			}
			set
			{
				this.f001a43 = value;
			}
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x00111710 File Offset: 0x0010F910
		internal void m000f50()
		{
			this.f001a42 = true;
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x0011171C File Offset: 0x0010F91C
		internal void m000f51()
		{
			this.f001a42 = false;
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06003011 RID: 12305 RVA: 0x00111728 File Offset: 0x0010F928
		internal bool p000402
		{
			get
			{
				return this.f001a42;
			}
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x00111730 File Offset: 0x0010F930
		internal override void m000f36()
		{
			if (this.p0003f7)
			{
				return;
			}
			this.p0003f6 = null;
			if (this.p000402)
			{
				return;
			}
			this.p0003f7 = true;
			this.m000f35(c00057e.enum00057f.f001a34);
			if (this.f001a2f != null)
			{
				this.f001a2f.m000f36();
			}
			if (this.f000a35 != null)
			{
				this.f000a35.m000f45();
			}
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x0011178C File Offset: 0x0010F98C
		internal virtual void m000f52(int p0)
		{
			if (!this.p0003f7)
			{
				return;
			}
			for (int i = 0; i < 3; i++)
			{
				c000584 c = this.f001a3f as c000584;
				int num = 0;
				bool flag = true;
				while (c != null)
				{
					if (c.p0003f7)
					{
						c.m000f52(p0);
						flag = true;
						num++;
					}
					else if (c.p0003f3)
					{
						flag = true;
					}
					else if (flag)
					{
						int p = c.p000174;
						c.m000f35(c00057e.enum00057f.f001a36);
						flag = (p != c.p000174);
					}
					c = (c.m000f29() as c000584);
				}
				if (0 >= num)
				{
					break;
				}
			}
			this.p0003f7 = false;
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x00111824 File Offset: 0x0010FA24
		internal virtual void m000f53(c00057e p0, c000584 p1)
		{
			this.m000f3e(p0);
			p1.m000f41(p0);
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06003015 RID: 12309 RVA: 0x00111834 File Offset: 0x0010FA34
		internal override int p000193
		{
			get
			{
				return this.f001a3f.p000193;
			}
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x00111844 File Offset: 0x0010FA44
		[Conditional("DEBUG")]
		internal static void m000f54(c000584 p0)
		{
			for (p0 = p0.p00020b; p0 != null; p0 = p0.p00020b)
			{
			}
		}

		// Token: 0x0400258B RID: 9611
		internal c00057e f001a3f;

		// Token: 0x0400258C RID: 9612
		internal c00057e f001a40;

		// Token: 0x0400258D RID: 9613
		internal static int f001a41 = c000603.m00109a(1584f);

		// Token: 0x0400258E RID: 9614
		private bool f001a42;

		// Token: 0x0400258F RID: 9615
		private bool f001a43 = true;
	}
}
