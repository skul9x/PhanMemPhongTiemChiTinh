using System;
using System.Collections;
using System.IO;
using System.Xml.XPath;

namespace Aspose.Words.NS051
{
	// Token: 0x02000429 RID: 1065
	internal class c0003d3 : IXPathNavigable
	{
		// Token: 0x06002628 RID: 9768 RVA: 0x000D1B58 File Offset: 0x000CFD58
		static c0003d3()
		{
			c0003d3.f0014d3.Add("script", enum0003d0.f0014c7);
			c0003d3.f0014d3.Add("style", enum0003d0.f0014c7);
			c0003d3.f0014d3.Add("noxhtml", enum0003d0.f0014c7);
			c0003d3.f0014d3.Add("base", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("link", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("meta", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("isindex", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("hr", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("col", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("img", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("param", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("embed", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("frame", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("wbr", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("bgsound", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("spacer", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("keygen", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("area", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("input", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("basefont", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("option", enum0003d0.f0014c8);
			c0003d3.f0014d3.Add("br", enum0003d0.f0014c8 | enum0003d0.f0014c9);
			c0003d3.f0014d3.Add("p", enum0003d0.f0014c8 | enum0003d0.f0014c9);
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x000D1D70 File Offset: 0x000CFF70
		internal c0003d3(enum0003d1 type, c0003d4 ownerdocument, int index)
		{
			this.f0014d4 = type;
			this.f0014d8 = ownerdocument;
			this.f0014e0 = index;
			switch (type)
			{
			case enum0003d1.f000ade:
				this.f0014e5 = c0003d3.f0014d1;
				this.f0014e7 = this;
				break;
			case enum0003d1.f00008f:
				this.f0014e5 = c0003d3.f0014d0;
				this.f0014e7 = this;
				break;
			case enum0003d1.f000aba:
				this.f0014e5 = c0003d3.f0014d2;
				this.f0014e7 = this;
				break;
			}
			if (this.f0014d8.f0014ee != null && !this.p000265 && -1 != index)
			{
				this.f0014d8.f0014ee.Add(index, this);
			}
			if (-1 == index && type != enum0003d1.f00008f && type != enum0003d1.f000aba)
			{
				this.f0014e9 = true;
				this.f0014e8 = true;
			}
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x000D1E38 File Offset: 0x000D0038
		internal static bool m000b79(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			object obj = c0003d3.f0014d3[p0.ToLower()];
			return obj != null && ((enum0003d0)obj & enum0003d0.f0014c9) != (enum0003d0)0;
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x000D1E78 File Offset: 0x000D0078
		internal static bool m000b7a(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			object obj = c0003d3.f0014d3[p0.ToLower()];
			return obj != null && ((enum0003d0)obj & enum0003d0.f0014ca) != (enum0003d0)0;
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x000D1EB8 File Offset: 0x000D00B8
		internal static bool m000b7b(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("text");
			}
			if (p0.Length <= 4)
			{
				return false;
			}
			if (p0[0] != '<' || p0[p0.Length - 1] != '>' || p0[1] != '/')
			{
				return false;
			}
			string p = p0.Substring(2, p0.Length - 3);
			return c0003d3.m000b7a(p);
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x000D1F20 File Offset: 0x000D0120
		internal static bool m000b7c(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			object obj = c0003d3.f0014d3[p0.ToLower()];
			return obj != null && ((enum0003d0)obj & enum0003d0.f0014c7) != (enum0003d0)0;
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x000D1F60 File Offset: 0x000D0160
		internal static bool m000b7d(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			if (p0.Length == 0)
			{
				return true;
			}
			if ('!' == p0[0])
			{
				return true;
			}
			if ('?' == p0[0])
			{
				return true;
			}
			object obj = c0003d3.f0014d3[p0.ToLower()];
			return obj != null && ((enum0003d0)obj & enum0003d0.f0014c8) != (enum0003d0)0;
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x000D1FC4 File Offset: 0x000D01C4
		internal static c0003d3 m000b7e(string p0)
		{
			c0003d4 c0003d = new c0003d4();
			c0003d.m000b96(p0);
			return c0003d.p0002b8.p0002a9;
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x000D1FEC File Offset: 0x000D01EC
		internal void m000b7f(c0003d3 p0)
		{
			this.m000b7f(p0, true);
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x000D1FF8 File Offset: 0x000D01F8
		internal void m000b7f(c0003d3 p0, bool p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("node");
			}
			this.p0002b2.m000b85();
			if (p0.p0002af)
			{
				foreach (object obj in p0.p0002b2)
				{
					c0003da c0003da = (c0003da)obj;
					this.m000b90(c0003da.p0000a1, c0003da.p000158);
				}
			}
			if (!p1)
			{
				this.m000b86();
				if (p0.p0002b1)
				{
					foreach (object obj2 in p0.p0002ae)
					{
						c0003d3 c0003d = (c0003d3)obj2;
						this.m000b8d(c0003d.m000b84(true));
					}
				}
			}
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x000D20E4 File Offset: 0x000D02E4
		internal void m000b80(c0003d3 p0)
		{
			if (!this.f0014d8.f001509 && this.f0014d9 != null)
			{
				foreach (object obj in this.f0014d9)
				{
					c0003d3 c0003d = (c0003d3)obj;
					if (!c0003d.p000265)
					{
						c0003d3 c0003d2 = new c0003d3(this.p0002ab, this.f0014d8, -1);
						c0003d2.f0014e7 = c0003d2;
						c0003d.m000b80(c0003d2);
					}
				}
			}
			if (!this.p000265)
			{
				this.f0014e7 = p0;
				if (this.f0014d8.f0014ee != null)
				{
					this.f0014d8.f0014ee.Remove(this.f0014e0);
				}
				c0003d3 c0003d3 = this.f0014d8.f0014ef[this.p0000a1] as c0003d3;
				if (c0003d3 == this)
				{
					this.f0014d8.f0014ef.Remove(this.p0000a1);
					this.f0014d8.m000baf();
				}
				if (p0 == this)
				{
					return;
				}
				this.f0014de = this.f0014e0 + this.f0014e1;
				this.f0014df = p0.f0014e0 - this.f0014de;
				this.f0014e1 = p0.f0014e0 + p0.f0014e1 - this.f0014e0;
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06002633 RID: 9779 RVA: 0x000D2238 File Offset: 0x000D0438
		internal c0003d3 p0002a1
		{
			get
			{
				return this.f0014e7;
			}
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x000D2240 File Offset: 0x000D0440
		internal string m000b81()
		{
			c0003da c0003da = this.p0002b2.get_p000013("id");
			if (c0003da == null)
			{
				return null;
			}
			return c0003da.p000158;
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x000D226C File Offset: 0x000D046C
		internal void m0006c5(string p0)
		{
			c0003da c0003da = this.p0002b2.get_p000013("id");
			if (c0003da == null)
			{
				c0003da = this.f0014d8.m000b9d("id");
			}
			c0003da.p000158 = p0;
			this.f0014d8.m000b98(this, c0003da.p000158);
			this.f0014e9 = true;
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x000D22C0 File Offset: 0x000D04C0
		public XPathNavigator CreateNavigator()
		{
			return new c0003dc(this.f0014d8, this);
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x000D22D0 File Offset: 0x000D04D0
		internal c0003d3 m000b82(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("xpath");
			}
			c0003dc c0003dc = new c0003dc(this.f0014d8, this);
			XPathNodeIterator xpathNodeIterator = c0003dc.Select(p0);
			if (!xpathNodeIterator.MoveNext())
			{
				return null;
			}
			c0003dc c0003dc2 = (c0003dc)xpathNodeIterator.Current;
			return c0003dc2.p00018a;
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x000D231C File Offset: 0x000D051C
		internal c0003df m000b83(string p0)
		{
			c0003df c0003df = new c0003df(null);
			c0003dc c0003dc = new c0003dc(this.f0014d8, this);
			XPathNodeIterator xpathNodeIterator = c0003dc.Select(p0);
			while (xpathNodeIterator.MoveNext())
			{
				XPathNavigator xpathNavigator = xpathNodeIterator.Current;
				c0003dc c0003dc2 = (c0003dc)xpathNavigator;
				c0003df.m000063(c0003dc2.p00018a);
			}
			if (c0003df.p000006 == 0)
			{
				return null;
			}
			return c0003df;
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06002639 RID: 9785 RVA: 0x000D2374 File Offset: 0x000D0574
		// (set) Token: 0x0600263A RID: 9786 RVA: 0x000D2394 File Offset: 0x000D0594
		internal string p0000a6
		{
			get
			{
				if (this.f0014d8.f0014f0 == null)
				{
					throw new Exception(c0003d4.f0014ed);
				}
				return this.m000b81();
			}
			set
			{
				if (this.f0014d8.f0014f0 == null)
				{
					throw new Exception(c0003d4.f0014ed);
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m0006c5(value);
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x0600263B RID: 9787 RVA: 0x000D23C4 File Offset: 0x000D05C4
		internal int p00022d
		{
			get
			{
				return this.f0014db;
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x0600263C RID: 9788 RVA: 0x000D23CC File Offset: 0x000D05CC
		internal int p0002a2
		{
			get
			{
				return this.f0014dc;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x0600263D RID: 9789 RVA: 0x000D23D4 File Offset: 0x000D05D4
		internal int p0002a3
		{
			get
			{
				return this.f0014dd;
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x0600263E RID: 9790 RVA: 0x000D23DC File Offset: 0x000D05DC
		internal bool p000265
		{
			get
			{
				return this.f0014e7 != null;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x0600263F RID: 9791 RVA: 0x000D23EC File Offset: 0x000D05EC
		// (set) Token: 0x06002640 RID: 9792 RVA: 0x000D2424 File Offset: 0x000D0624
		internal string p0000a1
		{
			get
			{
				if (this.f0014e5 == null)
				{
					this.f0014e5 = this.f0014d8.f0014f2.Substring(this.f0014e2, this.f0014e3).ToLower();
				}
				return this.f0014e5;
			}
			set
			{
				this.f0014e5 = value;
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06002641 RID: 9793 RVA: 0x000D2430 File Offset: 0x000D0630
		internal virtual string p0002a4
		{
			get
			{
				if (this.f0014d4 == enum0003d1.f000aba)
				{
					return ((c0003db)this).p00007c;
				}
				if (this.f0014d4 == enum0003d1.f00008f)
				{
					return ((c0003de)this).p0002c2;
				}
				if (!this.p0002b1)
				{
					return string.Empty;
				}
				string text = null;
				foreach (object obj in this.p0002ae)
				{
					c0003d3 c0003d = (c0003d3)obj;
					text += c0003d.p0002a4;
				}
				return text;
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06002642 RID: 9794 RVA: 0x000D24CC File Offset: 0x000D06CC
		// (set) Token: 0x06002643 RID: 9795 RVA: 0x000D2538 File Offset: 0x000D0738
		internal virtual string p0002a5
		{
			get
			{
				if (this.f0014e8)
				{
					this.f0014ea = this.m000b93();
					this.f0014e8 = false;
					return this.f0014ea;
				}
				if (this.f0014ea != null)
				{
					return this.f0014ea;
				}
				if (this.f0014de < 0)
				{
					return string.Empty;
				}
				return this.f0014d8.f0014f2.Substring(this.f0014de, this.f0014df);
			}
			set
			{
				c0003d4 c0003d = new c0003d4();
				c0003d.m000b96(value);
				this.m000b86();
				this.m000b8e(c0003d.p0002b8.p0002ae);
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06002644 RID: 9796 RVA: 0x000D256C File Offset: 0x000D076C
		internal virtual string p0002a6
		{
			get
			{
				if (this.f0014e9)
				{
					this.f0014eb = this.m000b92();
					this.f0014e9 = false;
					return this.f0014eb;
				}
				if (this.f0014eb != null)
				{
					return this.f0014eb;
				}
				if (this.f0014e0 < 0)
				{
					return string.Empty;
				}
				return this.f0014d8.f0014f2.Substring(this.f0014e0, this.f0014e1);
			}
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x000D25D8 File Offset: 0x000D07D8
		internal c0003d3 m0000f3()
		{
			return this.m000b84(true);
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x000D25E4 File Offset: 0x000D07E4
		internal c0003d3 m000b84(string p0)
		{
			return this.m000b84(p0, true);
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x000D25F0 File Offset: 0x000D07F0
		internal c0003d3 m000b84(string p0, bool p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("newName");
			}
			c0003d3 c0003d = this.m000b84(p1);
			c0003d.f0014e5 = p0;
			return c0003d;
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x000D261C File Offset: 0x000D081C
		internal c0003d3 m000b84(bool p0)
		{
			c0003d3 c0003d = this.f0014d8.m000b7e(this.f0014d4);
			c0003d.f0014e5 = this.p0000a1;
			switch (this.f0014d4)
			{
			case enum0003d1.f00008f:
				((c0003de)c0003d).p0002c2 = ((c0003de)this).p0002c2;
				return c0003d;
			case enum0003d1.f000aba:
				((c0003db)c0003d).p00007c = ((c0003db)this).p00007c;
				return c0003d;
			default:
				if (this.p0002af)
				{
					foreach (object obj in this.f0014da)
					{
						c0003da c0003da = (c0003da)obj;
						c0003da p = c0003da.m0000f3();
						c0003d.p0002b2.m0001d8(p);
					}
				}
				if (this.p0002b0)
				{
					c0003d.f0014e7 = this.f0014e7.m000b84(false);
					foreach (object obj2 in this.f0014e7.f0014da)
					{
						c0003da c0003da2 = (c0003da)obj2;
						c0003da p2 = c0003da2.m0000f3();
						c0003d.f0014e7.f0014da.m0001d8(p2);
					}
				}
				if (!p0)
				{
					return c0003d;
				}
				if (!this.p0002b1)
				{
					return c0003d;
				}
				foreach (object obj3 in this.f0014d9)
				{
					c0003d3 c0003d2 = (c0003d3)obj3;
					c0003d3 p3 = c0003d2.m0000f3();
					c0003d.m000b8d(p3);
				}
				return c0003d;
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06002649 RID: 9801 RVA: 0x000D27E8 File Offset: 0x000D09E8
		internal c0003d3 p0002a7
		{
			get
			{
				return this.f0014d5;
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x0600264A RID: 9802 RVA: 0x000D27F0 File Offset: 0x000D09F0
		internal c0003d3 p0002a8
		{
			get
			{
				return this.f0014d6;
			}
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x000D27F8 File Offset: 0x000D09F8
		internal void m000b85()
		{
			this.m000b86();
			if (this.p0002af)
			{
				this.f0014da.m000064();
			}
			if (this.f0014e7 != null && this.f0014e7 != this && this.f0014e7.f0014da != null)
			{
				this.f0014e7.f0014da.m000064();
			}
			this.f0014e9 = true;
			this.f0014e8 = true;
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x000D285C File Offset: 0x000D0A5C
		internal void m000b86()
		{
			if (!this.p0002b1)
			{
				return;
			}
			if (this.f0014d8.f001502)
			{
				foreach (object obj in this.f0014d9)
				{
					c0003d3 c0003d = (c0003d3)obj;
					this.f0014d8.m000b98(null, c0003d.m000b81());
				}
			}
			this.f0014d9.m000064();
			this.f0014e9 = true;
			this.f0014e8 = true;
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x000D28F0 File Offset: 0x000D0AF0
		internal c0003d3 m000b87(c0003d3 p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("oldChild");
			}
			int num = -1;
			if (this.f0014d9 != null)
			{
				num = this.f0014d9.get_p000013(p0);
			}
			if (num == -1)
			{
				throw new ArgumentException(c0003d4.f0014ec);
			}
			this.f0014d9.m000071(num);
			this.f0014d8.m000b98(null, p0.m000b81());
			this.f0014e9 = true;
			this.f0014e8 = true;
			return p0;
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x000D2960 File Offset: 0x000D0B60
		internal c0003d3 m000b87(c0003d3 p0, bool p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("oldChild");
			}
			if (p0.f0014d9 != null && p1)
			{
				c0003d3 p0002a = p0.p0002a8;
				foreach (object obj in p0.f0014d9)
				{
					c0003d3 p2 = (c0003d3)obj;
					this.m000b8a(p2, p0002a);
				}
			}
			this.m000b87(p0);
			this.f0014e9 = true;
			this.f0014e8 = true;
			return p0;
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x000D29F4 File Offset: 0x000D0BF4
		internal c0003d3 m000b88(c0003d3 p0, c0003d3 p1)
		{
			if (p0 == null)
			{
				return this.m000b87(p1);
			}
			if (p1 == null)
			{
				return this.m000b8d(p0);
			}
			int num = -1;
			if (this.f0014d9 != null)
			{
				num = this.f0014d9.get_p000013(p1);
			}
			if (num == -1)
			{
				throw new ArgumentException(c0003d4.f0014ec);
			}
			this.f0014d9.m000060(num, p0);
			this.f0014d8.m000b98(null, p1.m000b81());
			this.f0014d8.m000b98(p0, p0.m000b81());
			this.f0014e9 = true;
			this.f0014e8 = true;
			return p0;
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x000D2A80 File Offset: 0x000D0C80
		internal c0003d3 m000b89(c0003d3 p0, c0003d3 p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("newChild");
			}
			if (p1 == null)
			{
				return this.m000b8d(p0);
			}
			if (p0 == p1)
			{
				return p0;
			}
			int num = -1;
			if (this.f0014d9 != null)
			{
				num = this.f0014d9.get_p000013(p1);
			}
			if (num == -1)
			{
				throw new ArgumentException(c0003d4.f0014ec);
			}
			this.f0014d9.m00006f(num, p0);
			this.f0014d8.m000b98(p0, p0.m000b81());
			this.f0014e9 = true;
			this.f0014e8 = true;
			return p0;
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x000D2B00 File Offset: 0x000D0D00
		internal c0003d3 m000b8a(c0003d3 p0, c0003d3 p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("newChild");
			}
			if (p1 == null)
			{
				return this.m000b8b(p0);
			}
			if (p0 == p1)
			{
				return p0;
			}
			int num = -1;
			if (this.f0014d9 != null)
			{
				num = this.f0014d9.get_p000013(p1);
			}
			if (num == -1)
			{
				throw new ArgumentException(c0003d4.f0014ec);
			}
			this.f0014d9.m00006f(num + 1, p0);
			this.f0014d8.m000b98(p0, p0.m000b81());
			this.f0014e9 = true;
			this.f0014e8 = true;
			return p0;
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x000D2B84 File Offset: 0x000D0D84
		internal c0003d3 p0002a9
		{
			get
			{
				if (!this.p0002b1)
				{
					return null;
				}
				return this.f0014d9.get_p000013(0);
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06002653 RID: 9811 RVA: 0x000D2B9C File Offset: 0x000D0D9C
		internal c0003d3 p0002aa
		{
			get
			{
				if (!this.p0002b1)
				{
					return null;
				}
				return this.f0014d9.get_p000013(this.f0014d9.p000006 - 1);
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06002654 RID: 9812 RVA: 0x000D2BC0 File Offset: 0x000D0DC0
		internal enum0003d1 p0002ab
		{
			get
			{
				return this.f0014d4;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06002655 RID: 9813 RVA: 0x000D2BC8 File Offset: 0x000D0DC8
		internal c0003d3 p0002ac
		{
			get
			{
				return this.f0014d7;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06002656 RID: 9814 RVA: 0x000D2BD0 File Offset: 0x000D0DD0
		internal c0003d4 p0002ad
		{
			get
			{
				return this.f0014d8;
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06002657 RID: 9815 RVA: 0x000D2BD8 File Offset: 0x000D0DD8
		internal c0003df p0002ae
		{
			get
			{
				if (this.f0014d9 == null)
				{
					this.f0014d9 = new c0003df(this);
				}
				return this.f0014d9;
			}
		}

		// Token: 0x06002658 RID: 9816 RVA: 0x000D2BF4 File Offset: 0x000D0DF4
		internal c0003d3 m000b8b(c0003d3 p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("newChild");
			}
			this.p0002ae.m000bb6(p0);
			this.f0014d8.m000b98(p0, p0.m000b81());
			this.f0014e9 = true;
			this.f0014e8 = true;
			return p0;
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x000D2C34 File Offset: 0x000D0E34
		internal void m000b8c(c0003df p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("newChildren");
			}
			foreach (object obj in p0)
			{
				c0003d3 p = (c0003d3)obj;
				this.m000b8b(p);
			}
		}

		// Token: 0x0600265A RID: 9818 RVA: 0x000D2C98 File Offset: 0x000D0E98
		internal c0003d3 m000b8d(c0003d3 p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("newChild");
			}
			this.p0002ae.m0001d8(p0);
			this.f0014d8.m000b98(p0, p0.m000b81());
			this.f0014e9 = true;
			this.f0014e8 = true;
			return p0;
		}

		// Token: 0x0600265B RID: 9819 RVA: 0x000D2CD8 File Offset: 0x000D0ED8
		internal void m000b8e(c0003df p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("newChildrend");
			}
			foreach (object obj in p0)
			{
				c0003d3 p = (c0003d3)obj;
				this.m000b8d(p);
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x0600265C RID: 9820 RVA: 0x000D2D3C File Offset: 0x000D0F3C
		internal bool p0002af
		{
			get
			{
				return this.f0014da != null && this.f0014da.p000006 > 0;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x0600265D RID: 9821 RVA: 0x000D2D5C File Offset: 0x000D0F5C
		internal bool p0002b0
		{
			get
			{
				return this.f0014e7 != null && this.f0014e7 != this && this.f0014e7.f0014da != null && this.f0014e7.f0014da.p000006 > 0;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x0600265E RID: 9822 RVA: 0x000D2D98 File Offset: 0x000D0F98
		internal bool p0002b1
		{
			get
			{
				return this.f0014d9 != null && this.f0014d9.p000006 > 0;
			}
		}

		// Token: 0x0600265F RID: 9823 RVA: 0x000D2DB8 File Offset: 0x000D0FB8
		internal string m000b8f(string p0, string p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			if (!this.p0002af)
			{
				return p1;
			}
			c0003da c0003da = this.p0002b2.get_p000013(p0);
			if (c0003da == null)
			{
				return p1;
			}
			return c0003da.p000158;
		}

		// Token: 0x06002660 RID: 9824 RVA: 0x000D2DF8 File Offset: 0x000D0FF8
		internal int m000b8f(string p0, int p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			if (!this.p0002af)
			{
				return p1;
			}
			c0003da c0003da = this.p0002b2.get_p000013(p0);
			if (c0003da == null)
			{
				return p1;
			}
			int result;
			try
			{
				result = Convert.ToInt32(c0003da.p000158);
			}
			catch
			{
				result = p1;
			}
			return result;
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x000D2E54 File Offset: 0x000D1054
		internal bool m000b8f(string p0, bool p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			if (!this.p0002af)
			{
				return p1;
			}
			c0003da c0003da = this.p0002b2.get_p000013(p0);
			if (c0003da == null)
			{
				return p1;
			}
			bool result;
			try
			{
				result = Convert.ToBoolean(c0003da.p000158);
			}
			catch
			{
				result = p1;
			}
			return result;
		}

		// Token: 0x06002662 RID: 9826 RVA: 0x000D2EB0 File Offset: 0x000D10B0
		internal c0003da m000b90(string p0, string p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			c0003da c0003da = this.p0002b2.get_p000013(p0);
			if (c0003da == null)
			{
				return this.p0002b2.m0001d8(this.f0014d8.m000b9d(p0, p1));
			}
			c0003da.p000158 = p1;
			return c0003da;
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06002663 RID: 9827 RVA: 0x000D2EFC File Offset: 0x000D10FC
		internal c0003e1 p0002b2
		{
			get
			{
				if (!this.p0002af)
				{
					this.f0014da = new c0003e1(this);
				}
				return this.f0014da;
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06002664 RID: 9828 RVA: 0x000D2F18 File Offset: 0x000D1118
		internal c0003e1 p0002b3
		{
			get
			{
				if (!this.p0002b0)
				{
					return new c0003e1(this);
				}
				return this.f0014e7.p0002b2;
			}
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x000D2F34 File Offset: 0x000D1134
		internal void m000a3a(TextWriter p0, c0003da p1)
		{
			string text;
			if (this.f0014d8.f001504)
			{
				if (this.f0014d8.f001505)
				{
					text = p1.p0002be.ToUpper();
				}
				else
				{
					text = p1.p0002be;
				}
				p0.Write(string.Concat(new string[]
				{
					" ",
					text,
					"=\"",
					c0003d4.m000b95(p1.p0002bf),
					"\""
				}));
				return;
			}
			if (this.f0014d8.f001505)
			{
				text = p1.p0000a1.ToUpper();
			}
			else
			{
				text = p1.p0000a1;
			}
			if (p1.p0000a1.Length >= 4 && p1.p0000a1[0] == '<' && p1.p0000a1[1] == '%' && p1.p0000a1[p1.p0000a1.Length - 1] == '>' && p1.p0000a1[p1.p0000a1.Length - 2] == '%')
			{
				p0.Write(" " + text);
				return;
			}
			if (!this.f0014d8.f001506)
			{
				p0.Write(string.Concat(new string[]
				{
					" ",
					text,
					"=\"",
					p1.p000158,
					"\""
				}));
				return;
			}
			if (p1.p000158.IndexOfAny(new char[]
			{
				'\n',
				'\r',
				'\t',
				' '
			}) < 0)
			{
				p0.Write(" " + text + "=" + p1.p000158);
				return;
			}
			p0.Write(string.Concat(new string[]
			{
				" ",
				text,
				"=\"",
				p1.p000158,
				"\""
			}));
		}

		// Token: 0x06002666 RID: 9830 RVA: 0x000D3104 File Offset: 0x000D1304
		internal void m000132(TextWriter p0, bool p1)
		{
			if (!this.f0014d8.f001504)
			{
				if (!p1)
				{
					if (this.f0014da != null)
					{
						foreach (object obj in this.f0014da)
						{
							c0003da p2 = (c0003da)obj;
							this.m000a3a(p0, p2);
						}
					}
					if (!this.f0014d8.f001507)
					{
						return;
					}
					this.m000a3a(p0, this.f0014d8.m000b9d("_closed", this.p000265.ToString()));
					this.m000a3a(p0, this.f0014d8.m000b9d("_children", this.p0002ae.p000006.ToString()));
					int num = 0;
					using (IEnumerator enumerator2 = this.p0002ae.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							c0003d3 c0003d = (c0003d3)obj2;
							this.m000a3a(p0, this.f0014d8.m000b9d("_child_" + num, c0003d.p0000a1));
							num++;
						}
						return;
					}
				}
				if (this.f0014e7 == null)
				{
					return;
				}
				if (this.f0014e7.f0014da == null)
				{
					return;
				}
				if (this.f0014e7 == this)
				{
					return;
				}
				foreach (object obj3 in this.f0014e7.f0014da)
				{
					c0003da p3 = (c0003da)obj3;
					this.m000a3a(p0, p3);
				}
				if (this.f0014d8.f001507)
				{
					this.m000a3a(p0, this.f0014d8.m000b9d("_closed", this.p000265.ToString()));
					this.m000a3a(p0, this.f0014d8.m000b9d("_children", this.p0002ae.p000006.ToString()));
				}
				return;
			}
			if (this.f0014da == null)
			{
				return;
			}
			foreach (object obj4 in this.f0014da.f00152b.Values)
			{
				c0003da p4 = (c0003da)obj4;
				this.m000a3a(p0, p4);
			}
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x000D3394 File Offset: 0x000D1594
		internal static string m000b91(c0003de p0)
		{
			string p0002c = p0.p0002c2;
			return p0002c.Substring(4, p0002c.Length - 7).Replace("--", " - -");
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x000D33C8 File Offset: 0x000D15C8
		internal void m000b92(TextWriter p0)
		{
			switch (this.f0014d4)
			{
			case enum0003d1.f000ade:
				if (this.f0014d8.f001504)
				{
					p0.Write("<?xml version=\"1.0\" encoding=\"" + this.f0014d8.p0002b7.BodyName + "\"?>");
					if (this.f0014d8.p0002b8.p0002b1)
					{
						int num = this.f0014d8.p0002b8.f0014d9.p000006;
						if (num > 0)
						{
							c0003d3 c0003d = this.f0014d8.m000b94();
							if (c0003d != null)
							{
								num--;
							}
							if (num > 1)
							{
								if (this.f0014d8.f001505)
								{
									p0.Write("<SPAN>");
									this.m000b93(p0);
									p0.Write("</SPAN>");
									return;
								}
								p0.Write("<span>");
								this.m000b93(p0);
								p0.Write("</span>");
								return;
							}
						}
					}
				}
				this.m000b93(p0);
				return;
			case enum0003d1.f000a4b:
			{
				string text;
				if (this.f0014d8.f001505)
				{
					text = this.p0000a1.ToUpper();
				}
				else
				{
					text = this.p0000a1;
				}
				if (this.f0014d8.f001504)
				{
					if (text.Length <= 0)
					{
						return;
					}
					if (text[0] == '?')
					{
						return;
					}
					if (text.Trim().Length == 0)
					{
						return;
					}
					text = c0003d4.m000b97(text);
				}
				p0.Write("<" + text);
				this.m000132(p0, false);
				if (!this.p0002b1)
				{
					if (!c0003d3.m000b7d(this.p0000a1))
					{
						p0.Write("></" + text + ">");
						return;
					}
					if (this.f0014d8.f001503 || this.f0014d8.f001504)
					{
						p0.Write(" />");
						return;
					}
					if (this.p0000a1.Length > 0 && this.p0000a1[0] == '?')
					{
						p0.Write("?");
					}
					p0.Write(">");
					return;
				}
				else
				{
					p0.Write(">");
					bool flag = false;
					if (this.f0014d8.f001504 && c0003d3.m000b7c(this.p0000a1))
					{
						flag = true;
						p0.Write("\r\n//<![CDATA[\r\n");
					}
					if (flag)
					{
						if (this.p0002b1)
						{
							this.p0002ae.get_p000013(0).m000b92(p0);
						}
						p0.Write("\r\n//]]>//\r\n");
					}
					else
					{
						this.m000b93(p0);
					}
					p0.Write("</" + text);
					if (!this.f0014d8.f001504)
					{
						this.m000132(p0, true);
					}
					p0.Write(">");
				}
				return;
			}
			case enum0003d1.f00008f:
			{
				string text2 = ((c0003de)this).p0002c2;
				if (this.f0014d8.f001504)
				{
					p0.Write("<!--" + c0003d3.m000b91((c0003de)this) + " -->");
					return;
				}
				p0.Write(text2);
				return;
			}
			case enum0003d1.f000aba:
			{
				string text2 = ((c0003db)this).p00007c;
				if (this.f0014d8.f001504)
				{
					p0.Write(c0003d4.m000b95(text2));
					return;
				}
				p0.Write(text2);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06002669 RID: 9833 RVA: 0x000D36D4 File Offset: 0x000D18D4
		internal void m000b93(TextWriter p0)
		{
			if (this.f0014d9 == null)
			{
				return;
			}
			foreach (object obj in this.f0014d9)
			{
				c0003d3 c0003d = (c0003d3)obj;
				c0003d.m000b92(p0);
			}
		}

		// Token: 0x0600266A RID: 9834 RVA: 0x000D3738 File Offset: 0x000D1938
		internal string m000b92()
		{
			StringWriter stringWriter = new StringWriter();
			this.m000b92(stringWriter);
			stringWriter.Flush();
			return stringWriter.ToString();
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x000D3760 File Offset: 0x000D1960
		internal string m000b93()
		{
			StringWriter stringWriter = new StringWriter();
			this.m000b93(stringWriter);
			stringWriter.Flush();
			return stringWriter.ToString();
		}

		// Token: 0x04001FBE RID: 8126
		internal static readonly string f0014d0 = "#comment";

		// Token: 0x04001FBF RID: 8127
		internal static readonly string f0014d1 = "#document";

		// Token: 0x04001FC0 RID: 8128
		internal static readonly string f0014d2 = "#text";

		// Token: 0x04001FC1 RID: 8129
		internal static Hashtable f0014d3 = new Hashtable();

		// Token: 0x04001FC2 RID: 8130
		internal enum0003d1 f0014d4;

		// Token: 0x04001FC3 RID: 8131
		internal c0003d3 f0014d5;

		// Token: 0x04001FC4 RID: 8132
		internal c0003d3 f0014d6;

		// Token: 0x04001FC5 RID: 8133
		internal c0003d3 f0014d7;

		// Token: 0x04001FC6 RID: 8134
		internal c0003d4 f0014d8;

		// Token: 0x04001FC7 RID: 8135
		internal c0003df f0014d9;

		// Token: 0x04001FC8 RID: 8136
		internal c0003e1 f0014da;

		// Token: 0x04001FC9 RID: 8137
		internal int f0014db;

		// Token: 0x04001FCA RID: 8138
		internal int f0014dc;

		// Token: 0x04001FCB RID: 8139
		internal int f0014dd;

		// Token: 0x04001FCC RID: 8140
		internal int f0014de;

		// Token: 0x04001FCD RID: 8141
		internal int f0014df;

		// Token: 0x04001FCE RID: 8142
		internal int f0014e0;

		// Token: 0x04001FCF RID: 8143
		internal int f0014e1;

		// Token: 0x04001FD0 RID: 8144
		internal int f0014e2;

		// Token: 0x04001FD1 RID: 8145
		internal int f0014e3;

		// Token: 0x04001FD2 RID: 8146
		internal bool f0014e4;

		// Token: 0x04001FD3 RID: 8147
		internal string f0014e5;

		// Token: 0x04001FD4 RID: 8148
		internal c0003d3 f0014e6;

		// Token: 0x04001FD5 RID: 8149
		internal c0003d3 f0014e7;

		// Token: 0x04001FD6 RID: 8150
		internal bool f0014e8;

		// Token: 0x04001FD7 RID: 8151
		internal bool f0014e9;

		// Token: 0x04001FD8 RID: 8152
		internal string f0014ea;

		// Token: 0x04001FD9 RID: 8153
		internal string f0014eb;
	}
}
