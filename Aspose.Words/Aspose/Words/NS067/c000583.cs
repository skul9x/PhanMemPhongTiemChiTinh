using System;
using System.Collections;

namespace Aspose.Words.NS067
{
	// Token: 0x0200050A RID: 1290
	internal abstract class c000583 : c000581
	{
		// Token: 0x06002FF2 RID: 12274 RVA: 0x001111D0 File Offset: 0x0010F3D0
		internal virtual void m000f4d(c000581 p0, c000581 p1, c000581 p2)
		{
			if (p1 == null && p0 == null && this.f001a3d != null)
			{
				p1 = this.f001a3d;
			}
			if (p1 != null)
			{
				p2.f001a3b = p1.f001a3b;
				p2.f001725 = p1;
			}
			else if (p0 != null)
			{
				p2.f001a3b = p0;
				p2.f001725 = p0.f001725;
			}
			if (p2.f001725 != null)
			{
				p2.f001725.f001a3b = p2;
			}
			if (p2.f001a3b != null)
			{
				p2.f001a3b.f001725 = p2;
			}
			if (this.f001a3d == null || this.f001a3d.f001a3b == p2)
			{
				this.f001a3d = p2;
			}
			if (this.f001a3e == null || this.f001a3e.f001725 == p2)
			{
				this.f001a3e = p2;
			}
			p2.f000a35 = this;
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x0011128C File Offset: 0x0010F48C
		internal virtual void m000f4e(c000581 p0)
		{
			if (this.f001a3d == p0)
			{
				this.f001a3d = this.f001a3d.f001725;
			}
			if (this.f001a3e == p0)
			{
				this.f001a3e = this.f001a3e.f001a3b;
			}
			if (p0.f001a3b != null)
			{
				p0.f001a3b.f001725 = p0.f001725;
			}
			if (p0.f001725 != null)
			{
				p0.f001725.f001a3b = p0.f001a3b;
			}
			p0.f001a3b = null;
			p0.f001725 = null;
			p0.f000a35 = null;
			if (this.f001a3d == null)
			{
				this.m000071();
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06002FF4 RID: 12276 RVA: 0x00111324 File Offset: 0x0010F524
		internal bool p0003fe
		{
			get
			{
				return null == this.f001a3d;
			}
		}

		// Token: 0x06002FF5 RID: 12277 RVA: 0x00111330 File Offset: 0x0010F530
		internal c000581[] m000f4f(c000581 p0, c000581 p1)
		{
			if (p0 == null)
			{
				p0 = this.f001a3d;
			}
			ArrayList arrayList = new ArrayList();
			while (p0 != null && p1 != p0)
			{
				arrayList.Add(p0);
				p0 = p0.f001725;
			}
			return arrayList.ToArray(typeof(c000581)) as c000581[];
		}

		// Token: 0x06002FF6 RID: 12278 RVA: 0x0011137C File Offset: 0x0010F57C
		internal virtual void m000634(c000581 p0)
		{
			this.f000a35.m000f4d(this, null, this.m0000f3());
			if (p0.f001725 != null)
			{
				c000581[] array = this.m000f4f(p0.f001725, null);
				for (int i = array.Length - 1; i >= 0; i--)
				{
					array[i].m000152(null);
				}
			}
		}

		// Token: 0x06002FF7 RID: 12279 RVA: 0x001113CC File Offset: 0x0010F5CC
		internal override void m000909()
		{
			if (this.f001725 == null)
			{
				return;
			}
			base.p00022b = this.f001725.p00022b;
			c000581[] array = (this.f001725 as c000583).m000f4f(null, null);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].m000f3d(null);
			}
		}

		// Token: 0x06002FF8 RID: 12280 RVA: 0x00111420 File Offset: 0x0010F620
		internal override void m000f48()
		{
			for (c000581 f001a3b = this.f001a3e; f001a3b != null; f001a3b = f001a3b.f001a3b)
			{
				f001a3b.m000f49();
			}
			for (c000581 f001a3b = this.f001a3e; f001a3b != null; f001a3b = f001a3b.f001a3b)
			{
				f001a3b.m000f4a();
			}
		}

		// Token: 0x06002FF9 RID: 12281 RVA: 0x00111460 File Offset: 0x0010F660
		internal override void m000f47(out int p0, out int p1)
		{
			this.f001a3d.m000f47(out p0, out p1);
			if (!this.f001a3d.p0003ec)
			{
				int num;
				this.f001a3e.m000f47(out num, out p1);
			}
		}

		// Token: 0x04002589 RID: 9609
		internal c000581 f001a3d;

		// Token: 0x0400258A RID: 9610
		internal c000581 f001a3e;
	}
}
