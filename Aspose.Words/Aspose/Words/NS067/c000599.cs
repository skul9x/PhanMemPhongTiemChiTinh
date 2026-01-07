using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS067
{
	// Token: 0x0200051E RID: 1310
	[DefaultMember("Item")]
	internal class c000599 : c000592
	{
		// Token: 0x0600315B RID: 12635 RVA: 0x00114E64 File Offset: 0x00113064
		internal c000599(c000589 context) : base(context)
		{
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x0600315C RID: 12636 RVA: 0x00114E7C File Offset: 0x0011307C
		// (set) Token: 0x0600315D RID: 12637 RVA: 0x00114E88 File Offset: 0x00113088
		internal c000598 p000013
		{
			get
			{
				return this.f000f61[(int)p0];
			}
			set
			{
				base.m000f60();
				this.f000f61[(int)p0] = value;
			}
		}

		// Token: 0x0600315E RID: 12638 RVA: 0x00114E9C File Offset: 0x0011309C
		internal static c000599 m000f62(c000589 p0, params c000598[] p1)
		{
			c000599 c = new c000599(p0);
			for (int i = 0; i < p1.Length; i++)
			{
				c.set_p000013((BorderType)i, p1[i]);
			}
			return c000599.m000f62(c);
		}

		// Token: 0x0600315F RID: 12639 RVA: 0x00114ED0 File Offset: 0x001130D0
		internal static c000599 m000f62(c000599 p0)
		{
			if (p0 == null)
			{
				p0 = new c000599(null);
			}
			if (p0.f001a74 == null)
			{
				return p0;
			}
			if (!p0.p000412)
			{
				return p0;
			}
			c000599 c = p0.f001a74.f001a55[p0.Key] as c000599;
			if (c == null)
			{
				p0.f001a74.f001a55.Add(p0.Key, c = p0);
			}
			return c;
		}

		// Token: 0x06003160 RID: 12640 RVA: 0x00114F38 File Offset: 0x00113138
		internal static c000599 m000f67(c000599 p0)
		{
			c000599 c = new c000599(p0.f001a74);
			c.set_p000013(BorderType.Bottom, c000598.m000f67(p0.get_p000013(BorderType.Bottom)));
			c.set_p000013(BorderType.Left, c000598.m000f67(p0.get_p000013(BorderType.Left)));
			c.set_p000013(BorderType.Right, c000598.m000f67(p0.get_p000013(BorderType.Right)));
			c.set_p000013(BorderType.Top, c000598.m000f67(p0.get_p000013(BorderType.Top)));
			c.set_p000013(BorderType.Horizontal, c000598.m000f67(p0.get_p000013(BorderType.Horizontal)));
			c.set_p000013(BorderType.Vertical, c000598.m000f67(p0.get_p000013(BorderType.Vertical)));
			c.set_p000013(BorderType.DiagonalDown, c000598.m000f67(p0.get_p000013(BorderType.DiagonalDown)));
			c.set_p000013(BorderType.DiagonalUp, c000598.m000f67(p0.get_p000013(BorderType.DiagonalUp)));
			return c;
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06003161 RID: 12641 RVA: 0x00114FEC File Offset: 0x001131EC
		protected internal override c000593 Key
		{
			get
			{
				if (base.Key == null)
				{
					ArrayList arrayList = new ArrayList();
					for (int i = 0; i < this.f000f61.Length; i++)
					{
						arrayList.Add(this.f000f61[i] = c000598.m000f62(this.f000f61[i]));
					}
					base.Key = new c000593(arrayList);
				}
				return base.Key;
			}
		}

		// Token: 0x04002640 RID: 9792
		private readonly c000598[] f000f61 = new c000598[8];
	}
}
