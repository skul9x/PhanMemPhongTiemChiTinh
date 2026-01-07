using System;
using System.Collections;

namespace Aspose.Words.NS013
{
	// Token: 0x020001D1 RID: 465
	internal class c00032a
	{
		// Token: 0x060011A7 RID: 4519 RVA: 0x00041638 File Offset: 0x0003F838
		internal c00032a m0000f3()
		{
			c00032a c00032a = new c00032a();
			for (int i = 0; i < this.f0011c0.Count; i++)
			{
				c00030a value = new c00030a(this.f0011c0[i] as c00030a);
				c00032a.f0011c0.Add(value);
			}
			foreach (object obj in this.f0011c1.Keys)
			{
				int num = (int)obj;
				c00030c src = this.f0011c1[num] as c00030c;
				c00030c value2 = new c00030c(src);
				c00032a.f0011c1[num] = value2;
			}
			return c00032a;
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x0004170C File Offset: 0x0003F90C
		internal int m0009c6(c00030a p0)
		{
			bool flag = false;
			for (int i = 0; i < p0.p000006; i++)
			{
				int p = p0.m00006c(i);
				object obj = p0.m00006b(i);
				c00030a c00030a = obj as c00030a;
				if (c00030a != null)
				{
					obj = this.m0009c6(c00030a);
				}
				if (obj != null)
				{
					obj = this.m0009c7(p, obj, out flag);
				}
				p0.m000072(i, obj);
			}
			if (!flag)
			{
				object obj2 = this.f0011c2[p0];
				if (obj2 != null)
				{
					return (int)obj2;
				}
			}
			this.f0011c0.Add(p0);
			int num = this.f0011c0.Count - 1;
			this.f0011c2[p0] = num;
			return num;
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x000417C0 File Offset: 0x0003F9C0
		private int m0009c7(int p0, object p1, out bool p2)
		{
			p2 = false;
			c00030c c00030c = this.m0009cd(p0);
			if (c00030c == null)
			{
				c00030c = this.m0009ce(p0);
				p2 = true;
			}
			int num = c00030c.m00006e(p1);
			if (num == -1)
			{
				num = c00030c.m0009c4(p1);
				p2 = true;
			}
			return num;
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x00041804 File Offset: 0x0003FA04
		internal int m0009c8(int p0, int p1, object p2)
		{
			if (p2 == null)
			{
				return this.m0009c9(p0, p1);
			}
			bool flag = false;
			int num = this.m0009c7(p1, p2, out flag);
			c00030a c00030a;
			if (p0 >= this.f0011c0.Count || p0 < 0)
			{
				c00030a = new c00030a();
			}
			else
			{
				c00030a c00030a2 = this.f0011c0[p0] as c00030a;
				if (object.Equals(num, c00030a2.get_p000013(p1)))
				{
					return p0;
				}
				c00030a = new c00030a(c00030a2);
			}
			c00030a.set_p000013(p1, num);
			if (!flag)
			{
				object obj = this.f0011c2[c00030a];
				if (obj != null)
				{
					return (int)obj;
				}
			}
			this.f0011c0.Add(c00030a);
			int num2 = this.f0011c0.Count - 1;
			this.f0011c2[c00030a] = num2;
			return num2;
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x000418D4 File Offset: 0x0003FAD4
		private int m0009c9(int p0, int p1)
		{
			if (p0 == -1)
			{
				return -1;
			}
			c00030a c00030a = this.f0011c0[p0] as c00030a;
			if (c00030a.get_p000013(p1) == null)
			{
				return p0;
			}
			if (c00030a.p000006 == 1)
			{
				return -1;
			}
			c00030a c00030a2 = new c00030a(c00030a);
			c00030a2.m000071(p1);
			object obj = this.f0011c2[c00030a2];
			if (obj != null)
			{
				return (int)obj;
			}
			this.f0011c0.Add(c00030a2);
			int num = this.f0011c0.Count - 1;
			this.f0011c2[c00030a2] = num;
			return num;
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x00041964 File Offset: 0x0003FB64
		internal object m0009ca(int p0, int p1)
		{
			if (p0 >= this.f0011c0.Count || p0 < 0)
			{
				return null;
			}
			c00030a c00030a = this.f0011c0[p0] as c00030a;
			if (c00030a == null)
			{
				return null;
			}
			return this.m0009ca(c00030a, p1);
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x000419A4 File Offset: 0x0003FBA4
		internal int m0009cb(int p0, int p1, int p2)
		{
			object p3 = this.m0009ca(p0, p2);
			return this.m0009c8(p1, p2, p3);
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x000419C4 File Offset: 0x0003FBC4
		internal void m0009cc(int p0, c00030a p1)
		{
			if (p0 >= this.f0011c0.Count || p0 < 0)
			{
				throw new ArgumentOutOfRangeException("srcCollection", string.Intern("Specified collection doesn't exist."));
			}
			c00030a c00030a = this.f0011c0[p0] as c00030a;
			if (c00030a == null)
			{
				throw new ArgumentOutOfRangeException("srcCollection", string.Intern("Specified collection doesn't exist."));
			}
			p1.m000064();
			for (int i = 0; i < c00030a.p000006; i++)
			{
				int p2 = c00030a.m00006c(i);
				object p3 = this.m0009d3(c00030a, i);
				p1.set_p000013(p2, p3);
			}
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x00041A58 File Offset: 0x0003FC58
		internal object m0009ca(c00030a p0, int p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("collection");
			}
			c00030c c00030c = this.m0009cd(p1);
			if (c00030c == null)
			{
				return null;
			}
			object obj = p0.get_p000013(p1);
			if (obj == null)
			{
				return null;
			}
			return c00030c.m00075e((int)obj);
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x00041A9C File Offset: 0x0003FC9C
		internal int p000262
		{
			get
			{
				return this.f0011c0.Count;
			}
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x00041AAC File Offset: 0x0003FCAC
		private c00030c m0009cd(int p0)
		{
			return this.f0011c1[p0] as c00030c;
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x00041AC4 File Offset: 0x0003FCC4
		private c00030c m0009ce(int p0)
		{
			c00030c c00030c = new c00030c();
			this.f0011c1[p0] = c00030c;
			return c00030c;
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x00041AEC File Offset: 0x0003FCEC
		internal int m0009cf(int p0, int p1, int p2)
		{
			return this.m0009c8(p0, p1, p2);
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x00041AFC File Offset: 0x0003FCFC
		internal int m0009d0(int p0, int p1)
		{
			object obj = this.m0009ca(p0, p1);
			if (obj == null)
			{
				return -1;
			}
			return (int)obj;
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x00041B20 File Offset: 0x0003FD20
		internal int m0009d1(int p0)
		{
			if (p0 == -1)
			{
				return 0;
			}
			c00030a c00030a = this.f0011c0[p0] as c00030a;
			if (c00030a == null)
			{
				throw new ArgumentException("collection");
			}
			return c00030a.p000006;
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x00041B5C File Offset: 0x0003FD5C
		internal int m0009d2(int p0, int p1)
		{
			c00030a c00030a = this.f0011c0[p0] as c00030a;
			if (c00030a == null)
			{
				throw new ArgumentException("collection");
			}
			return c00030a.m00006c(p1);
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x00041B90 File Offset: 0x0003FD90
		internal object m0009d3(int p0, int p1)
		{
			if (p0 >= this.f0011c0.Count || p0 < 0)
			{
				return null;
			}
			c00030a c00030a = this.f0011c0[p0] as c00030a;
			if (c00030a == null)
			{
				return null;
			}
			c00030c c00030c = this.m0009cd(c00030a.m00006c(p1));
			if (c00030c == null)
			{
				return null;
			}
			object obj = c00030a.m00006b(p1);
			if (obj == null)
			{
				return null;
			}
			return c00030c.m00075e((int)obj);
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x00041BF4 File Offset: 0x0003FDF4
		internal object m0009d3(c00030a p0, int p1)
		{
			if (p0 == null)
			{
				return null;
			}
			c00030c c00030c = this.m0009cd(p0.m00006c(p1));
			if (c00030c == null)
			{
				return null;
			}
			object obj = p0.m00006b(p1);
			if (obj == null)
			{
				return null;
			}
			return c00030c.m00075e((int)obj);
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x00041C34 File Offset: 0x0003FE34
		internal void m0009d4()
		{
			for (int i = 0; i < this.f0011c0.Count; i++)
			{
				c00030a c00030a = this.f0011c0[i] as c00030a;
				for (int j = 0; j < c00030a.p000006; j++)
				{
				}
			}
			foreach (object obj in this.f0011c1.Keys)
			{
				int p = (int)obj;
				c00030c c00030c = this.m0009cd(p);
				for (int k = 0; k < c00030c.p000006; k++)
				{
				}
			}
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x00041CE8 File Offset: 0x0003FEE8
		internal void m0009d5()
		{
			for (int i = 0; i < this.f0011c0.Count; i++)
			{
				c00030a c00030a = this.f0011c0[i] as c00030a;
				for (int j = 0; j < this.f0011c0.Count; j++)
				{
					if (j != i)
					{
						c00030a c00030a2 = this.f0011c0[j] as c00030a;
						bool flag = true;
						if (c00030a.p000006 == c00030a2.p000006)
						{
							int num = 0;
							while (num < c00030a.p000006 && flag)
							{
								int p = c00030a.m00006c(num);
								object obj = c00030a.get_p000013(p);
								object obj2 = c00030a2.get_p000013(p);
								if (!obj.Equals(obj2))
								{
									flag = false;
								}
								num++;
							}
							if (flag)
							{
								throw new InvalidOperationException(string.Format(string.Intern("Found duplicate collections {0} and {1}"), i, j));
							}
						}
					}
				}
			}
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x00041DD8 File Offset: 0x0003FFD8
		internal c00030a m0009d6(int p0)
		{
			if (p0 >= this.f0011c0.Count || p0 < 0)
			{
				throw new ArgumentOutOfRangeException("collection");
			}
			return new c00030a(this.f0011c0[p0] as c00030a);
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x00041E10 File Offset: 0x00040010
		internal void m0009d7(int p0, int p1)
		{
			if (p0 == p1)
			{
				return;
			}
			c00030a objA = this.f0011c0[p0] as c00030a;
			c00030a objB = this.f0011c0[p1] as c00030a;
			if (object.Equals(objA, objB))
			{
				throw new InvalidOperationException(string.Format(string.Intern("Found duplicate collections {0} and {1}"), p0, p1));
			}
		}

		// Token: 0x04000F69 RID: 3945
		private ArrayList f0011c0 = new ArrayList();

		// Token: 0x04000F6A RID: 3946
		private Hashtable f0011c1 = new Hashtable();

		// Token: 0x04000F6B RID: 3947
		private Hashtable f0011c2 = new Hashtable();
	}
}
