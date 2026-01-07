using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS013
{
	// Token: 0x020001CE RID: 462
	[DefaultMember("Item")]
	internal class c00030a : IEnumerable
	{
		// Token: 0x06001188 RID: 4488 RVA: 0x00041278 File Offset: 0x0003F478
		internal c00030a() : this(1)
		{
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x00041284 File Offset: 0x0003F484
		internal c00030a(int intialCapacity)
		{
			this.f00001a = -1L;
			base..ctor();
			this.f001066 = new c00002f(intialCapacity);
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x000412A0 File Offset: 0x0003F4A0
		internal c00030a(c00030a baseCollection)
		{
			this.f00001a = -1L;
			base..ctor();
			this.f001066 = (baseCollection.f001066.Clone() as c00002f);
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x000412C8 File Offset: 0x0003F4C8
		public override int GetHashCode()
		{
			int num = 0;
			for (int i = 0; i < this.p000006; i++)
			{
				num += this.m00006c(i);
				num += num << 10;
				num ^= num >> 6;
				num += (int)this.m00006b(i);
				num += num << 10;
				num ^= num >> 6;
			}
			num += num << 3;
			num ^= num >> 11;
			return num + (num << 15);
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x00041330 File Offset: 0x0003F530
		public override bool Equals(object obj)
		{
			c00030a c00030a = obj as c00030a;
			if (c00030a == null)
			{
				return false;
			}
			if (c00030a.p000006 != this.p000006)
			{
				return false;
			}
			for (int i = 0; i < this.p000006; i++)
			{
				int num = this.m00006c(i);
				int num2 = c00030a.m00006c(i);
				if (num != num2)
				{
					return false;
				}
				object objA = this.m00006b(i);
				object objB = c00030a.m00006b(i);
				if (!object.Equals(objA, objB))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600118D RID: 4493 RVA: 0x000413A0 File Offset: 0x0003F5A0
		internal void m000072(int p0, object p1)
		{
			this.f001066.m000072(p0, p1);
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x000413B0 File Offset: 0x0003F5B0
		// (set) Token: 0x0600118F RID: 4495 RVA: 0x000413C0 File Offset: 0x0003F5C0
		internal object p000013
		{
			get
			{
				return this.f001066.get_p000013(p0);
			}
			set
			{
				if (value == null)
				{
					this.f001066.m000071(p0);
					return;
				}
				this.f001066.set_p000013(p0, value);
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x000413E0 File Offset: 0x0003F5E0
		internal int p000006
		{
			get
			{
				return this.f001066.p000006;
			}
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x000413F0 File Offset: 0x0003F5F0
		internal void m000064()
		{
			this.f001066.m000064();
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x00041400 File Offset: 0x0003F600
		public IEnumerator GetEnumerator()
		{
			return new c00030a.c00030b(this.f001066);
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x00041410 File Offset: 0x0003F610
		internal void m000071(int p0)
		{
			this.f001066.m000071(p0);
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x00041420 File Offset: 0x0003F620
		internal void m000070(int p0)
		{
			this.f001066.m000070(p0);
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x00041430 File Offset: 0x0003F630
		internal int m00006c(int p0)
		{
			return this.f001066.m00006c(p0);
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x00041440 File Offset: 0x0003F640
		internal object m00006b(int p0)
		{
			return this.f001066.m00006b(p0);
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00041450 File Offset: 0x0003F650
		internal void m000063(int p0, int p1)
		{
			this.f001066.m000063(p0, p1);
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x00041464 File Offset: 0x0003F664
		internal bool m0009c3(int p0)
		{
			return this.f001066.m000067(p0);
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x00041474 File Offset: 0x0003F674
		internal c00030a p000260
		{
			get
			{
				c00030a c00030a = new c00030a(this);
				for (int i = 0; i < c00030a.p000006; i++)
				{
					c00030a c00030a2 = c00030a.m00006b(i) as c00030a;
					if (c00030a2 != null)
					{
						c00030a.m000072(i, c00030a2.p000260);
					}
				}
				return c00030a;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x000414B8 File Offset: 0x0003F6B8
		// (set) Token: 0x0600119B RID: 4507 RVA: 0x000414C0 File Offset: 0x0003F6C0
		internal long p000261
		{
			get
			{
				return this.f00001a;
			}
			set
			{
				this.f00001a = value;
			}
		}

		// Token: 0x04000F63 RID: 3939
		private c00002f f001066;

		// Token: 0x04000F64 RID: 3940
		private long f00001a;

		// Token: 0x020001CF RID: 463
		private class c00030b : IEnumerator
		{
			// Token: 0x0600119C RID: 4508 RVA: 0x000414CC File Offset: 0x0003F6CC
			internal c00030b(c00002f list)
			{
				this.f000af5 = list;
			}

			// Token: 0x0600119D RID: 4509 RVA: 0x000414DC File Offset: 0x0003F6DC
			public void Reset()
			{
				this.f000f49 = 0;
			}

			// Token: 0x170004B8 RID: 1208
			// (get) Token: 0x0600119E RID: 4510 RVA: 0x000414E8 File Offset: 0x0003F6E8
			public object Current
			{
				get
				{
					return this.f000af5.m00006b(this.f000f49);
				}
			}

			// Token: 0x0600119F RID: 4511 RVA: 0x000414FC File Offset: 0x0003F6FC
			public bool MoveNext()
			{
				this.f000f49++;
				return this.f000f49 == this.f000af5.p000006;
			}

			// Token: 0x04000F65 RID: 3941
			private c00002f f000af5;

			// Token: 0x04000F66 RID: 3942
			private int f000f49;
		}
	}
}
