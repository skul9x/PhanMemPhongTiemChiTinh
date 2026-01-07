using System;

namespace Aspose.Words.NS013
{
	// Token: 0x020001C7 RID: 455
	internal class c0002cb
	{
		// Token: 0x06001100 RID: 4352 RVA: 0x0003F968 File Offset: 0x0003DB68
		internal c0002cb(c0002cc bbtCollection)
		{
			this.f000f48 = bbtCollection;
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x0003F980 File Offset: 0x0003DB80
		internal c0002cb m00006f(object p0, int p1)
		{
			if (!this.p00020c)
			{
				throw new InvalidOperationException(string.Intern("Operation is valid for leaf nodes only."));
			}
			c0002cb c0002cb = new c0002cb(this.f000f48);
			c0002cb.f000087 = this.f000087;
			c0002cb c0002cb2 = new c0002cb(this.f000f48);
			c0002cb2.f000087 = p1;
			c0002cb2.f000f4e = c0002cb;
			c0002cb.f000f4d = c0002cb2;
			this.m00090a(this, c0002cb);
			c0002cb2.p0001fd = p0;
			if (this.f000f4d != null)
			{
				this.f000f4d.f000f4e = c0002cb2;
				c0002cb2.f000f4d = this.f000f4d;
				this.f000f4d = null;
			}
			if (this.f000f4e != null)
			{
				this.f000f4e.f000f4d = c0002cb;
				c0002cb.f000f4e = this.f000f4e;
				this.f000f4e = null;
			}
			this.p00020d = c0002cb2;
			this.p00020e = c0002cb;
			this.f000f4f = 2;
			this.m000024();
			this.f000f48.p00016e = this.f000f48.p00016e.p00016e;
			return c0002cb;
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x0003FA74 File Offset: 0x0003DC74
		internal c0002cb m0001d8(object p0, int p1)
		{
			if (!this.p00020c)
			{
				throw new InvalidOperationException(string.Intern("Operation is valid for leaf nodes only."));
			}
			c0002cb c0002cb = new c0002cb(this.f000f48);
			c0002cb.f000087 = p1;
			c0002cb c0002cb2 = new c0002cb(this.f000f48);
			c0002cb2.f000087 = this.f000087;
			c0002cb2.f000f4e = c0002cb;
			c0002cb.f000f4d = c0002cb2;
			this.m00090a(this, c0002cb2);
			c0002cb.p0001fd = p0;
			if (this.f000f4d != null)
			{
				this.f000f4d.f000f4e = c0002cb2;
				c0002cb2.f000f4d = this.f000f4d;
				this.f000f4d = null;
			}
			if (this.f000f4e != null)
			{
				this.f000f4e.f000f4d = c0002cb;
				c0002cb.f000f4e = this.f000f4e;
				this.f000f4e = null;
			}
			this.p00020d = c0002cb2;
			this.p00020e = c0002cb;
			this.f000f4f = 2;
			this.m000024();
			this.f000f48.p00016e = this.f000f48.p00016e.p00016e;
			return c0002cb2;
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x0003FB68 File Offset: 0x0003DD68
		internal void m000634(int p0)
		{
			if (!this.p00020c)
			{
				throw new InvalidOperationException(string.Intern("Operation is valid for leaf nodes only."));
			}
			if (p0 == 0 || p0 == this.p00001b)
			{
				return;
			}
			c0002cb c0002cb = new c0002cb(this.f000f48);
			c0002cb.f000087 = this.f000087 - p0;
			c0002cb c0002cb2 = new c0002cb(this.f000f48);
			c0002cb2.f000087 = p0;
			c0002cb2.f000f4e = c0002cb;
			c0002cb.f000f4d = c0002cb2;
			if (this.f000f4d != null)
			{
				this.f000f4d.f000f4e = c0002cb2;
				c0002cb2.f000f4d = this.f000f4d;
				this.f000f4d = null;
			}
			if (this.f000f4e != null)
			{
				this.f000f4e.f000f4d = c0002cb;
				c0002cb.f000f4e = this.f000f4e;
				this.f000f4e = null;
			}
			this.p00020d = c0002cb2;
			this.p00020e = c0002cb;
			this.f000f4f = 2;
			this.m000024();
			this.f000f48.p00016e = this.f000f48.p00016e.p00016e;
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x0003FC5C File Offset: 0x0003DE5C
		internal void m000024()
		{
			this.m00090b();
			c0002cb c0002cb = null;
			if (this.p00020c)
			{
				this.f0006b6 = 0;
			}
			for (c0002cb c0002cb2 = this.p00020c ? this.p000212 : this; c0002cb2 != null; c0002cb2 = c0002cb2.p000212)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				if (c0002cb2.f000f4b != null)
				{
					num = c0002cb2.f000f4b.f0006b6;
					num2 = c0002cb2.f000f4b.f000087;
					num3 = c0002cb2.f000f4b.f000f4f;
				}
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				if (c0002cb2.f000f4c != null)
				{
					num4 = c0002cb2.f000f4c.f0006b6;
					num5 = c0002cb2.f000f4c.f000087;
					num6 = c0002cb2.f000f4c.f000f4f;
				}
				c0002cb2.f0006b6 = ((num > num4) ? num : num4);
				c0002cb2.f0006b6++;
				if (c0002cb == null)
				{
					int p00020f = c0002cb2.p00020f;
					if (p00020f < -1 || p00020f > 1)
					{
						c0002cb = c0002cb2;
					}
				}
				c0002cb2.f000087 = num2 + num5;
				c0002cb2.f000f4f = num3 + num6;
			}
			if (c0002cb != null)
			{
				c0002cb.m000905();
			}
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x0003FD64 File Offset: 0x0003DF64
		private void m000905()
		{
			int p00020f = this.p00020f;
			if (p00020f == 0)
			{
				return;
			}
			if (p00020f < 0)
			{
				this.m000906();
				return;
			}
			this.m00002c();
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x0003FD90 File Offset: 0x0003DF90
		internal void m000906()
		{
			c0002cb p00016e = this.f000f4b;
			if (p00016e == null)
			{
				return;
			}
			if (p00016e.p00020f > 0)
			{
				p00016e.p000212 = null;
				p00016e.m00002c();
				p00016e = p00016e.p00016e;
				this.p00020d = p00016e;
			}
			if (this.p000212 != null)
			{
				if (this.p000212.f000f4b == this)
				{
					this.p000212.p00020d = p00016e;
				}
				else
				{
					this.p000212.p00020e = p00016e;
				}
			}
			p00016e.p000212 = this.p000212;
			this.p00020d = p00016e.f000f4c;
			p00016e.p00020e = this;
			this.m000024();
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x0003FE24 File Offset: 0x0003E024
		internal void m00002c()
		{
			c0002cb p00016e = this.f000f4c;
			if (p00016e == null)
			{
				return;
			}
			if (p00016e.p00020f < 0)
			{
				p00016e.p000212 = null;
				p00016e.m000906();
				p00016e = p00016e.p00016e;
				this.p00020e = p00016e;
			}
			if (this.p000212 != null)
			{
				if (this.p000212.f000f4b == this)
				{
					this.p000212.p00020d = p00016e;
				}
				else
				{
					this.p000212.p00020e = p00016e;
				}
			}
			p00016e.p000212 = this.p000212;
			this.p00020e = p00016e.f000f4b;
			p00016e.p00020d = this;
			this.m000024();
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x0003FEB8 File Offset: 0x0003E0B8
		internal c0002cb m000907(int p0)
		{
			if (!this.p00020c)
			{
				throw new InvalidOperationException(string.Intern("Operation is valid for leaf nodes only."));
			}
			if (p0 < 0 || p0 > this.f000087)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.m00090b();
			if (this.f000087 == p0)
			{
				return this.m00085f();
			}
			this.f000087 -= p0;
			if (this.p000212 != null)
			{
				this.p000212.m000908();
			}
			return this.f000f4e;
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x0003FF30 File Offset: 0x0003E130
		internal c0002cb m00085f()
		{
			this.m00090b();
			this.f000f50 = true;
			if (this.p000212 == null)
			{
				this.f000087 = -1;
				this.f000f51 = null;
				return null;
			}
			c0002cb p;
			if (this.p000212.f000f4c == this)
			{
				this.m00090a(this.f000f4d, this.p000212);
				if (this.p000212.p00020f < 0)
				{
					this.p000212.m000906();
				}
				p = this.f000f4e;
			}
			else
			{
				this.m00090a(this.f000f4e, this.p000212);
				if (this.p000212.p00020f > 0)
				{
					this.p000212.m00002c();
				}
				p = this.p000212;
			}
			this.p000212.f000f4d = this.p000212.f000f4b.f000f4d;
			this.p000212.f000f4e = this.p000212.f000f4c.f000f4e;
			if (this.p000212.f000f4d != null)
			{
				this.p000212.f000f4d.f000f4e = this.p000212;
			}
			if (this.p000212.f000f4e != null)
			{
				this.p000212.f000f4e.f000f4d = this.p000212;
			}
			this.p000212.f000f4b = null;
			this.p000212.f000f4c = null;
			this.p000212.f000087 -= this.f000087;
			this.p000212.f000f4f--;
			this.f000087 = -1;
			this.p000212.m000024();
			this.f000f48.p00016e = this.f000f48.p00016e.p00016e;
			this.p000212 = null;
			this.f000f51 = null;
			this.f000f4d = null;
			this.f000f4e = null;
			this.f000f50 = true;
			return p;
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x000400E8 File Offset: 0x0003E2E8
		private void m000908()
		{
			for (c0002cb c0002cb = this.p00020c ? this.p000212 : this; c0002cb != null; c0002cb = c0002cb.p000212)
			{
				int num = 0;
				if (c0002cb.f000f4b != null)
				{
					num = c0002cb.f000f4b.f000087;
				}
				int num2 = 0;
				if (c0002cb.f000f4c != null)
				{
					num2 = c0002cb.f000f4c.f000087;
				}
				c0002cb.f000087 = num + num2;
			}
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x00040148 File Offset: 0x0003E348
		internal void m000909()
		{
			if (!this.p00020c)
			{
				throw new InvalidOperationException(string.Intern("Only leaves may be merged."));
			}
			if (this.f000f4d == null)
			{
				return;
			}
			if (this.p000212.f000f4c == this)
			{
				if (this.p000212.p00020f < 0)
				{
					this.p000212.m000906();
				}
				this.p000212.f000f4d = this.f000f4d.f000f4d;
				this.p000212.f000f4e = this.f000f4e;
				if (this.p000212.f000f4d != null)
				{
					this.p000212.f000f4d.f000f4e = this.p000212;
				}
				if (this.p000212.f000f4e != null)
				{
					this.p000212.f000f4e.f000f4d = this.p000212;
				}
				this.p000212.f000f4b = null;
				this.p000212.f000f4c = null;
				this.p000212.m000024();
				this.f000f48.p00016e = this.f000f48.p00016e.p00016e;
				return;
			}
			if (this.p000212.f000f4b == this)
			{
				if (this.p000212.p00020f > 0)
				{
					this.p000212.m00002c();
				}
				this.f000f4d.f000087 += this.f000087;
				this.p000212.f000f4d = this.f000f4d;
				this.p000212.f000f4e = this.f000f4e.f000f4e;
				if (this.p000212.f000f4d != null)
				{
					this.p000212.f000f4d.f000f4e = this.p000212;
				}
				if (this.p000212.f000f4e != null)
				{
					this.p000212.f000f4e.f000f4d = this.p000212;
				}
				this.p000212.f000087 -= this.f000087;
				this.p000212.f000f4b = null;
				this.p000212.f000f4c = null;
				this.f000f4d.m000024();
				this.p000212.m000024();
				this.p000212.m000909();
				this.f000f48.p00016e = this.f000f48.p00016e.p00016e;
				return;
			}
			throw new InvalidOperationException(string.Intern("Parent node has incorrect children references."));
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x0004037C File Offset: 0x0003E57C
		internal int p00001b
		{
			get
			{
				return this.f000087;
			}
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x00040384 File Offset: 0x0003E584
		internal void m0008a7(int p0)
		{
			if (!this.p00020c)
			{
				throw new InvalidOperationException(string.Intern("Operation is valid for leaf nodes only."));
			}
			this.m00090b();
			if (p0 < 0)
			{
				this.m00085f();
				return;
			}
			this.f000087 = p0;
			if (this.p000212 != null)
			{
				this.p000212.m000908();
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x000403D8 File Offset: 0x0003E5D8
		internal int p000006
		{
			get
			{
				return this.f000f4f;
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x000403E0 File Offset: 0x0003E5E0
		internal int p000193
		{
			get
			{
				int num = 0;
				c0002cb c0002cb = this;
				for (c0002cb p = this.p000212; p != null; p = c0002cb.p000212)
				{
					if (c0002cb == p.f000f4c)
					{
						num += p.f000f4b.f000087;
					}
					c0002cb = p;
				}
				return num;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x00040420 File Offset: 0x0003E620
		internal bool p00020c
		{
			get
			{
				return this.f000f4b == null;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001111 RID: 4369 RVA: 0x0004042C File Offset: 0x0003E62C
		// (set) Token: 0x06001112 RID: 4370 RVA: 0x00040434 File Offset: 0x0003E634
		internal c0002cb p00020d
		{
			get
			{
				return this.f000f4b;
			}
			set
			{
				if (value != null)
				{
					value.p000212 = this;
				}
				this.f000f4b = value;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x00040448 File Offset: 0x0003E648
		// (set) Token: 0x06001114 RID: 4372 RVA: 0x00040450 File Offset: 0x0003E650
		internal c0002cb p00020e
		{
			get
			{
				return this.f000f4c;
			}
			set
			{
				if (value != null)
				{
					value.p000212 = this;
				}
				this.f000f4c = value;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x00040464 File Offset: 0x0003E664
		internal c0002cb p00016e
		{
			get
			{
				c0002cb c0002cb = this;
				while (c0002cb.p000212 != null)
				{
					c0002cb = c0002cb.p000212;
				}
				return c0002cb;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x00040488 File Offset: 0x0003E688
		internal int p00020f
		{
			get
			{
				int num = 0;
				if (this.f000f4b != null)
				{
					num -= this.f000f4b.f0006b6;
				}
				if (this.f000f4c != null)
				{
					num += this.f000f4c.f0006b6;
				}
				return num;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x000404C4 File Offset: 0x0003E6C4
		internal int p0000b3
		{
			get
			{
				return this.f0006b6;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x000404CC File Offset: 0x0003E6CC
		internal c0002cb p000210
		{
			get
			{
				return this.f000f4e;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06001119 RID: 4377 RVA: 0x000404D4 File Offset: 0x0003E6D4
		internal c0002cb p000211
		{
			get
			{
				return this.f000f4d;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x000404DC File Offset: 0x0003E6DC
		// (set) Token: 0x0600111B RID: 4379 RVA: 0x000404E4 File Offset: 0x0003E6E4
		internal c0002cb p000212
		{
			get
			{
				return this.f000a4c;
			}
			set
			{
				this.m00090b();
				this.f000a4c = value;
			}
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000404F4 File Offset: 0x0003E6F4
		internal void m00090a(c0002cb p0, c0002cb p1)
		{
			this.f000f48.m000903(p0);
			p1.p0001fd = p0.p0001fd;
			this.f000f48.m000902(p1);
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x0600111D RID: 4381 RVA: 0x0004051C File Offset: 0x0003E71C
		internal bool p00003f
		{
			get
			{
				return this.p00020c && null == this.f000f51;
			}
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x00040534 File Offset: 0x0003E734
		internal void m00090b()
		{
			this.f000f48.m00090b();
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x0600111F RID: 4383 RVA: 0x00040544 File Offset: 0x0003E744
		internal bool p0001ba
		{
			get
			{
				return this.f000f50;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x0004054C File Offset: 0x0003E74C
		// (set) Token: 0x06001121 RID: 4385 RVA: 0x00040554 File Offset: 0x0003E754
		internal object p0001fd
		{
			get
			{
				return this.f000f51;
			}
			set
			{
				this.f000f50 = false;
				this.f000f51 = value;
			}
		}

		// Token: 0x04000F39 RID: 3897
		private c0002cb f000a4c;

		// Token: 0x04000F3A RID: 3898
		private c0002cb f000f4b;

		// Token: 0x04000F3B RID: 3899
		private c0002cb f000f4c;

		// Token: 0x04000F3C RID: 3900
		private c0002cb f000f4d;

		// Token: 0x04000F3D RID: 3901
		private c0002cb f000f4e;

		// Token: 0x04000F3E RID: 3902
		private int f000087;

		// Token: 0x04000F3F RID: 3903
		private int f000f4f = 1;

		// Token: 0x04000F40 RID: 3904
		private int f0006b6;

		// Token: 0x04000F41 RID: 3905
		private readonly c0002cc f000f48;

		// Token: 0x04000F42 RID: 3906
		private bool f000f50;

		// Token: 0x04000F43 RID: 3907
		private object f000f51;
	}
}
