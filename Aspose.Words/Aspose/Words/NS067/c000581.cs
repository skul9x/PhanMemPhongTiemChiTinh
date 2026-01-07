using System;
using System.Collections;

namespace Aspose.Words.NS067
{
	// Token: 0x02000509 RID: 1289
	internal abstract class c000581
	{
		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06002FCC RID: 12236
		internal abstract enum000582 p0003fa { get; }

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06002FCD RID: 12237
		// (set) Token: 0x06002FCE RID: 12238
		internal abstract c00057e p0003fb { get; set; }

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06002FCF RID: 12239
		// (set) Token: 0x06002FD0 RID: 12240
		internal abstract c00057e p0003fc { get; set; }

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06002FD1 RID: 12241 RVA: 0x00110C4C File Offset: 0x0010EE4C
		// (set) Token: 0x06002FD2 RID: 12242 RVA: 0x00110C54 File Offset: 0x0010EE54
		internal object p00022b
		{
			get
			{
				return this.f0000c0;
			}
			set
			{
				if (this.f0000c0 == value)
				{
					return;
				}
				this.f0000c0 = value;
				this.m000f48();
			}
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x00110C70 File Offset: 0x0010EE70
		internal int m00097b()
		{
			c000581 c = this;
			int num = 0;
			while (c != null && !(c is c000585))
			{
				if (c is c0005c4)
				{
					num++;
				}
				c = c.f000a35;
			}
			return num;
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06002FD4 RID: 12244 RVA: 0x00110CA4 File Offset: 0x0010EEA4
		internal bool p0003ec
		{
			get
			{
				return null == this.f001725;
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06002FD5 RID: 12245 RVA: 0x00110CB0 File Offset: 0x0010EEB0
		internal bool p0003eb
		{
			get
			{
				return null == this.f001a3b;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06002FD6 RID: 12246 RVA: 0x00110CBC File Offset: 0x0010EEBC
		internal virtual bool p00003f
		{
			get
			{
				return null == this.p0003fb;
			}
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x00110CC8 File Offset: 0x0010EEC8
		internal virtual c000581 m0000f3()
		{
			throw new InvalidOperationException("Instance of " + base.GetType().Name + " cannot be cloned.");
		}

		// Token: 0x06002FD8 RID: 12248 RVA: 0x00110CEC File Offset: 0x0010EEEC
		internal virtual void m000152(c000583 p0)
		{
			if (p0 == null)
			{
				p0 = (this.f000a35.f001725 as c000583);
			}
			c00057e[] array = this.m0008dc(null, null);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].f001a2f.m000f3e(array[i]);
			}
			this.f000a35.m000f4e(this);
			p0.m000f4d(null, p0.f001a3d, this);
			for (int j = 0; j < array.Length; j++)
			{
				this.m000f32(array[j]).m000f41(array[j]);
			}
		}

		// Token: 0x06002FD9 RID: 12249 RVA: 0x00110D70 File Offset: 0x0010EF70
		internal virtual void m000f3d(c000583 p0)
		{
			if (p0 == null)
			{
				p0 = (this.f000a35.f001a3b as c000583);
			}
			c00057e[] array = this.m0008dc(null, null);
			for (int i = array.Length - 1; i >= 0; i--)
			{
				array[i].f001a2f.m000f3e(array[i]);
			}
			this.f000a35.m000f4e(this);
			p0.m000f4d(p0.f001a3e, null, this);
			for (int j = 0; j < array.Length; j++)
			{
				c000584 c = this.m000f32(array[j]);
				c.m000f41(array[j]);
			}
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x00110DF8 File Offset: 0x0010EFF8
		internal virtual void m000071()
		{
			if (this.f000a35 != null)
			{
				this.f000a35.m000f4e(this);
			}
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x00110E10 File Offset: 0x0010F010
		internal virtual void m000f3e(c00057e p0)
		{
			c00057e p0003fb = this.p0003fb;
			c00057e p0003fc = this.p0003fc;
			this.m000f3e(p0 as c000584, ref p0003fb, ref p0003fc);
			this.p0003fb = p0003fb;
			this.p0003fc = p0003fc;
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x00110E4C File Offset: 0x0010F04C
		internal virtual void m000f3e(c00057e p0, ref c00057e p1, ref c00057e p2)
		{
			if (p0.p0003e8 != null)
			{
				p0.p0003e8.p00020b = p0.p00020b;
			}
			if (p0.p00020b != null)
			{
				p0.p00020b.p0003e8 = p0.p0003e8;
			}
			if (p0 == p1)
			{
				p1 = p0.p0003e8;
			}
			if (p0 == p2)
			{
				p2 = p0.p00020b;
			}
			p0.f000a35 = null;
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x00110EAC File Offset: 0x0010F0AC
		internal virtual c00057e[] m0008dc(c00057e p0, c00057e p1)
		{
			if (p0 == null)
			{
				p0 = this.p0003fb;
			}
			ArrayList arrayList = new ArrayList();
			while (p0 != null)
			{
				if (this == p0.f000a35)
				{
					arrayList.Add(p0);
					if (p0 == p1)
					{
						break;
					}
				}
				else if (p0.f000a35 != null)
				{
					break;
				}
				p0 = p0.p0003e8;
			}
			return arrayList.ToArray(typeof(c00057e)) as c00057e[];
		}

		// Token: 0x06002FDE RID: 12254 RVA: 0x00110F0C File Offset: 0x0010F10C
		internal c000588 m000f3f()
		{
			return (c000588)this.m000f4c(enum000582.f000f2a);
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x00110F1C File Offset: 0x0010F11C
		internal c000581 m000f40(int p0, enum000582 p1)
		{
			c000581 c = this;
			for (;;)
			{
				if (c == null || p1 == c.p0003fa)
				{
					if (c == null)
					{
						break;
					}
					p0--;
					if (0 > p0)
					{
						break;
					}
					c = c.f000a35;
				}
				else
				{
					c = c.f000a35;
				}
			}
			return c;
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x00110F58 File Offset: 0x0010F158
		internal virtual void m000f41(c00057e p0, c00057e p1, c00057e p2, bool p3)
		{
			c00057e p0003fb = this.p0003fb;
			c00057e p0003fc = this.p0003fc;
			this.m000f42(p0 as c000584, p1 as c000584, p2 as c000584, ref p0003fb, ref p0003fc);
			this.p0003fb = p0003fb;
			this.p0003fc = p0003fc;
			c000584 c = this.m000f32(p2);
			if (p3)
			{
				c.m000f41(p2);
			}
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x00110FB0 File Offset: 0x0010F1B0
		internal void m000f42(c00057e p0, c00057e p1, c00057e p2, ref c00057e p3, ref c00057e p4)
		{
			if (p1 != null)
			{
				p2.p0003e8 = p1;
				p2.p00020b = p1.p00020b;
				p2.p0003e8.p00020b = p2;
				if (p2.p00020b != null)
				{
					p2.p00020b.p0003e8 = p2;
				}
			}
			else if (p0 != null)
			{
				p2.p00020b = p0;
				p2.p0003e8 = p0.p0003e8;
				p2.p00020b.p0003e8 = p2;
				if (p2.p0003e8 != null)
				{
					p2.p0003e8.p00020b = p2;
				}
			}
			if (p3 == null || p3.p00020b == p2)
			{
				p3 = p2;
			}
			if (p4 == null || p4.p0003e8 == p2)
			{
				p4 = p2;
			}
			p2.f000a35 = this;
		}

		// Token: 0x06002FE2 RID: 12258
		internal abstract c000584 m000f32(c00057e p0);

		// Token: 0x06002FE3 RID: 12259 RVA: 0x0011105C File Offset: 0x0010F25C
		internal c00057e m000f43(c00057e p0)
		{
			while (p0 != null && this == p0.f000a35)
			{
				if (p0.f001a2f != null)
				{
					return p0;
				}
				p0 = p0.p0003e8;
			}
			return null;
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x00111080 File Offset: 0x0010F280
		internal c00057e m000f44(c00057e p0)
		{
			while (p0 != null && this == p0.f000a35)
			{
				if (p0.f001a2f != null)
				{
					return p0;
				}
				p0 = p0.p00020b;
			}
			return null;
		}

		// Token: 0x06002FE5 RID: 12261
		internal abstract void m000909();

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x001110A4 File Offset: 0x0010F2A4
		// (set) Token: 0x06002FE7 RID: 12263 RVA: 0x001110AC File Offset: 0x0010F2AC
		internal bool p0003fd
		{
			get
			{
				return this.f001a3c;
			}
			set
			{
				this.f001a3c = value;
			}
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x001110B8 File Offset: 0x0010F2B8
		internal void m000f45()
		{
			if (this.p0003fd)
			{
				return;
			}
			this.f001a3c = true;
			if (this.f000a35 != null)
			{
				this.f000a35.m000f45();
			}
		}

		// Token: 0x06002FE9 RID: 12265 RVA: 0x001110E0 File Offset: 0x0010F2E0
		internal virtual bool m000f46()
		{
			return false;
		}

		// Token: 0x06002FEA RID: 12266
		internal abstract void m000f47(out int p0, out int p1);

		// Token: 0x06002FEB RID: 12267 RVA: 0x001110E4 File Offset: 0x0010F2E4
		internal virtual void m000f48()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x001110EC File Offset: 0x0010F2EC
		internal virtual void m000f49()
		{
			if (this.p0003fc == null || this.p0003fc.f001a2f == null)
			{
				return;
			}
			for (c000584 c = this.p0003fc as c000584; c != null; c = c.p00020b)
			{
				c.m000f36();
				c.f001a2f.m000f3e(c);
			}
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x0011113C File Offset: 0x0010F33C
		internal virtual void m000f4a()
		{
			for (c00057e c00057e = this.p0003fc; c00057e != null; c00057e = c00057e.p00020b)
			{
				this.m000f32(c00057e).m000f41(c00057e);
			}
		}

		// Token: 0x06002FEE RID: 12270 RVA: 0x0011116C File Offset: 0x0010F36C
		internal static bool m000f4b(c000581 p0, c00057e p1)
		{
			for (c000581 c = p1.f000a35; c != null; c = c.f000a35)
			{
				if (c == p0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x00111194 File Offset: 0x0010F394
		internal c000581 m000f4c(enum000582 p0)
		{
			if (this.p0003fa == p0)
			{
				return this;
			}
			if (this.f000a35 != null)
			{
				return this.f000a35.m000f4c(p0);
			}
			return null;
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06002FF0 RID: 12272 RVA: 0x001111B8 File Offset: 0x0010F3B8
		internal virtual c0005a4 p0003f9
		{
			get
			{
				return this.m000f4c(enum000582.f000f2a).p0003f9;
			}
		}

		// Token: 0x04002584 RID: 9604
		internal c000583 f000a35;

		// Token: 0x04002585 RID: 9605
		internal c000581 f001725;

		// Token: 0x04002586 RID: 9606
		internal c000581 f001a3b;

		// Token: 0x04002587 RID: 9607
		internal object f0000c0;

		// Token: 0x04002588 RID: 9608
		private bool f001a3c = true;
	}
}
