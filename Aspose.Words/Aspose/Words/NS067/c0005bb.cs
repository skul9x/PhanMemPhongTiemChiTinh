using System;
using System.Collections;
using Aspose.Words.NS013;

namespace Aspose.Words.NS067
{
	// Token: 0x0200053A RID: 1338
	internal class c0005bb
	{
		// Token: 0x06003314 RID: 13076 RVA: 0x0011A7C0 File Offset: 0x001189C0
		internal c0005bb(c000588 layout)
		{
			this.f001ac1 = layout;
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x0011A7D0 File Offset: 0x001189D0
		internal void m00006f(c00057a p0, c00057a p1)
		{
			p1.p0003f8 = this.f001ac1;
			if (p0 != null)
			{
				if (p0.p00065a == enum00058c.f000cde && p0.p00065b != null)
				{
					p1.p00065c = p0;
				}
				else
				{
					p1.p00065c = p0.p00065c;
				}
			}
			if (p0 == null)
			{
				this.p00045a.m0008f6();
				this.p00045a.Insert(p1, p1.p00001b);
				this.f001ac2 = p1;
				if (this.f001ac3 == null)
				{
					this.f001ac3 = p1;
				}
			}
			else
			{
				this.p00045a.m0008f8(p0);
				this.p00045a.m0001d8(p1, p1.p00001b);
				if (!this.p00045a.p000200)
				{
					this.p00045a.MoveNext();
				}
				if (this.f001ac3 == null)
				{
					this.f001ac3 = p1;
					this.f001ac2 = p1;
				}
				else if (p0 == this.f001ac3)
				{
					this.f001ac3 = p1;
				}
				else
				{
					if (c0005bb.m000fc6(this.f001ac3, p1))
					{
						this.f001ac3 = p1;
					}
					if (c0005bb.m000fc6(p1, this.f001ac2))
					{
						this.f001ac2 = p1;
					}
				}
			}
			this.m000fc5(p1);
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x0011A8E8 File Offset: 0x00118AE8
		private void m000fc5(c00057a p0)
		{
			if (p0.p00065a == enum00058c.f0000e3 || enum00058c.f001208 == p0.p00065a || p0.p00065b == null)
			{
				return;
			}
			c00057a c00057a = (p0.p00065a == enum00058c.f000794) ? p0 : p0.p00065b;
			c00057a c00057a2 = (p0.p00065a == enum00058c.f000cde) ? p0 : p0.p00065b;
			Hashtable hashtable = new Hashtable();
			this.p00045a.m0008f8(c00057a2);
			while (this.p00045a.MoveNext() && this.p00045a.Current != c00057a)
			{
				c00057a c00057a3 = (c00057a)this.p00045a.Current;
				if (c00057a3.p00065c == null || hashtable.Count == 0)
				{
					c00057a3.p00065c = c00057a2;
				}
				if (c00057a3.p00065b != null)
				{
					if (enum00058c.f000cde == c00057a3.p00065a)
					{
						hashtable.Add(c00057a3, c00057a3.p00065b);
					}
					else if (hashtable.ContainsKey(c00057a3.p00065b))
					{
						hashtable.Remove(c00057a3.p00065b);
					}
				}
			}
		}

		// Token: 0x06003317 RID: 13079 RVA: 0x0011A9CC File Offset: 0x00118BCC
		internal static bool m000fc6(c00057a p0, c00057a p1)
		{
			int num = p0.m000c31();
			int num2 = p1.m000c31();
			if (num != num2)
			{
				return num < num2;
			}
			c0002ca p2 = p0.p0003f8.p000407;
			p2.m0008f8(p0);
			bool flag = false;
			while (p2.MoveNext())
			{
				if (p2.Current == p1)
				{
					return true;
				}
				if (0 < ((c00057a)p2.Current).p00001b)
				{
					if (flag)
					{
						break;
					}
					flag = true;
				}
			}
			return false;
		}

		// Token: 0x06003318 RID: 13080 RVA: 0x0011AA34 File Offset: 0x00118C34
		internal void m000071(c00057a p0)
		{
			p0.m000071();
			this.p00045a.m0008f8(p0);
			bool p = this.p00045a.p000200;
			this.p00045a.Remove();
			c00057a c00057a = (c00057a)this.p00045a.Current;
			if (this.f001ac3 == null || p0 == this.f001ac3 || c0005bb.m000fc6(this.f001ac3, c00057a))
			{
				this.f001ac3 = c00057a;
			}
			if (this.p00045a.p0001ff || (this.f001ac2 == p0 && p))
			{
				this.f001ac2 = c00057a;
				return;
			}
			this.p00045a.m0008f5();
			c00057a = (c00057a)this.p00045a.Current;
			if (this.f001ac2 == null || p0 == this.f001ac2 || c0005bb.m000fc6(c00057a, this.f001ac2))
			{
				this.f001ac2 = c00057a;
			}
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x0011AB08 File Offset: 0x00118D08
		internal void m000f9e()
		{
			if (this.f001ac3 == null)
			{
				return;
			}
			this.p00045a.m0008f8(this.f001ac3);
			c00057a c00057a = (c00057a)this.p00045a.Current;
			c00059f c00059f;
			if (c00057a.p00065d)
			{
				c00059f = c00057a.p000212;
				if (!this.p00045a.p0001ff)
				{
					this.p00045a.m0008f5();
				}
			}
			else if (this.p00045a.p000200)
			{
				if (21639 != c00057a.p000238)
				{
					c00057a c00057a2 = new c0005bc(21639);
					c00057a2.p00028d = 0;
					c000590 c = new c000590(this.f001ac1.p0003f9.p000252, this.f001ac1.p0003f9.p000253);
					c.p0000a1 = "Times New Roman";
					c.p00013c = 0;
					c00057a2.p00022b = c000590.m000f62(c, c.f001f65);
					c00057a2.p000662 = c00058e.m000f62(new c00058e(this.f001ac1.p0003f9.p000252)
					{
						p0005d6 = LineSpacingRule.Multiple,
						p00013f = 1
					});
					this.m00006f((c00057a)this.p00045a.Current, c00057a2);
					this.m000f9e();
					return;
				}
				if (!this.f001ac1.p0003fe)
				{
					throw new NotImplementedException(string.Intern("Story break cannot be reinserted."));
				}
				c00059f = this.m000fc7(c00057a);
				c00057a = null;
			}
			else
			{
				this.p00045a.MoveNext();
				c00057a = (c00057a)this.p00045a.Current;
				c00059f = c00057a.p000212;
				this.p00045a.m0008f5();
			}
			c00057a c00057a3;
			do
			{
				c00057a3 = (c00057a)this.p00045a.Current;
				if (!c00057a3.p00065d)
				{
					c00059f.m000f6b(c00057a, c00057a3);
					c0005bb.m000fc8(this.f001ac1, true);
				}
				if (c00057a3 == this.f001ac2)
				{
					break;
				}
				if (this.p00045a.Current != c00057a3)
				{
					this.p00045a.m0008f8(c00057a3);
				}
				c00057a = c00057a3;
				c00059f = c00057a3.p000212;
			}
			while (this.p00045a.m0008f5());
			c0005bb.m000fc9(this.f001ac1);
			c00059f c00059f2 = c00059f;
			if (c00059f2.m000f76() != null)
			{
				c00059f2 = c00059f.m000f76();
			}
			this.p00045a.m0008f8(this.f001ac3);
			c00057a3 = (c00057a)this.p00045a.Current;
			for (c00059f = c00057a3.p000212; c00059f != null; c00059f = c00059f.m000f76())
			{
				c00059f.m000f75();
				if (c00059f == c00059f2)
				{
					break;
				}
			}
			this.f001ac2 = (this.f001ac3 = null);
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x0011AD8C File Offset: 0x00118F8C
		private c00059f m000fc7(c00057a p0)
		{
			c000587 c = c000587.m000f55(this.f001ac1.p000403);
			c00059f c00059f = new c00059f();
			if (this.f001ac1.p000406)
			{
				this.f001ac1.p00022b = p0.p000664;
				c.p00022b = p0.p000663;
			}
			this.f001ac1.m000f4d(null, null, c);
			c.m000f4d(null, null, c00059f);
			c00059f.p00022b = p0.p000662;
			return c00059f;
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x0600331B RID: 13083 RVA: 0x0011AE00 File Offset: 0x00119000
		private c0002ca p00045a
		{
			get
			{
				return this.f001ac1.p000407;
			}
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x0011AE10 File Offset: 0x00119010
		internal static void m000fc8(c000588 p0, bool p1)
		{
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x0011AE14 File Offset: 0x00119014
		internal static void m000fc9(c000588 p0)
		{
		}

		// Token: 0x0400269C RID: 9884
		internal readonly c000588 f001ac1;

		// Token: 0x0400269D RID: 9885
		internal c00057a f001ac2;

		// Token: 0x0400269E RID: 9886
		internal c00057a f001ac3;
	}
}
