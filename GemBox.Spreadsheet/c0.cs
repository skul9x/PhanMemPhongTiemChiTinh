using System;
using System.Collections;
using GemBox.Spreadsheet;

// Token: 0x020000B9 RID: 185
internal class c0
{
	// Token: 0x06000682 RID: 1666 RVA: 0x0002D896 File Offset: 0x0002C896
	public c0(ExcelWorksheet A_0)
	{
		this.f = A_0;
	}

	// Token: 0x06000683 RID: 1667 RVA: 0x0002D8B0 File Offset: 0x0002C8B0
	public c8[] t(string A_0)
	{
		this.c(A_0);
		this.t();
		return (c8[])this.c.ToArray(typeof(c8));
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x0002D8D9 File Offset: 0x0002C8D9
	public void a(c8 A_0)
	{
		this.c.Add(A_0);
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x0002D8E8 File Offset: 0x0002C8E8
	public void a(bo A_0)
	{
		this.c.Add(cp.a(this.f, A_0));
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x0002D904 File Offset: 0x0002C904
	public void a(bo A_0, object A_1)
	{
		this.a(A_0, new object[]
		{
			A_1
		});
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x0002D924 File Offset: 0x0002C924
	public void a(bo A_0, object[] A_1)
	{
		c8 c = cp.a(this.f, A_0);
		this.c.Add(c);
		c.a(A_1);
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x0002D952 File Offset: 0x0002C952
	private void t()
	{
		this.b('=');
		if (this.c('{'))
		{
			this.b("We don't support array formula.");
		}
		else
		{
			this.s();
		}
		if (!this.b.f())
		{
			this.a("Operand for primary expression.");
		}
	}

	// Token: 0x06000689 RID: 1673 RVA: 0x0002D994 File Offset: 0x0002C994
	private void s()
	{
		if (this.c('('))
		{
			this.r();
			this.b(')');
			this.a(bo.e);
			while (this.b.e() != ',')
			{
				bo bo = this.a();
				if (bo == bo.a)
				{
					return;
				}
				this.g();
				this.s();
				this.r("Operand for binary operator.");
				this.a(bo);
			}
			return;
		}
		this.r();
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x0002DA04 File Offset: 0x0002CA04
	private void r()
	{
		this.q();
		for (;;)
		{
			if (this.b.e() == '=')
			{
				this.b.a();
				this.g();
				this.q();
				this.r("Operand for binary operator.");
				this.a(bo.n);
			}
			else if (this.b.e() == '<')
			{
				char c = '<';
				this.b.a();
				if (this.b.e() == '>' || this.b.e() == '>' || this.b.e() == '=')
				{
					c = this.b.e();
					this.b.a();
				}
				this.g();
				this.q();
				this.r("Operand for binary operator.");
				if (c == '=')
				{
					this.a(bo.m);
				}
				else if (c == '>')
				{
					this.a(bo.q);
				}
				else
				{
					this.a(bo.l);
				}
			}
			else
			{
				if (this.b.e() != '>')
				{
					break;
				}
				char c2 = '>';
				this.b.a();
				if (this.b.e() == '=')
				{
					c2 = '=';
					this.b.a();
				}
				this.g();
				this.q();
				this.r("Operand for binary operator.");
				if (c2 == '=')
				{
					this.a(bo.o);
				}
				else
				{
					this.a(bo.p);
				}
			}
		}
	}

	// Token: 0x0600068B RID: 1675 RVA: 0x0002DB73 File Offset: 0x0002CB73
	private void q()
	{
		this.p();
		while (this.c('&'))
		{
			this.g();
			this.p();
			this.r("Operand for binary operator.");
			this.a(bo.k);
		}
	}

	// Token: 0x0600068C RID: 1676 RVA: 0x0002DBA8 File Offset: 0x0002CBA8
	private void p()
	{
		this.o();
		while (this.b.e() == '+' || this.b.e() == '-')
		{
			char c = this.b.e();
			this.b.a();
			this.g();
			this.o();
			this.r("Operand for binary operator.");
			if (c == '+')
			{
				this.a(bo.f);
			}
			else
			{
				this.a(bo.g);
			}
		}
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x0002DC20 File Offset: 0x0002CC20
	private void o()
	{
		this.n();
		while (this.b.e() == '*' || this.b.e() == '/')
		{
			char c = this.b.e();
			this.b.a();
			this.g();
			this.n();
			this.r("Operand for binary operator.");
			if (c == '*')
			{
				this.a(bo.h);
			}
			else
			{
				this.a(bo.i);
			}
		}
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x0002DC97 File Offset: 0x0002CC97
	private void n()
	{
		this.m();
		while (this.c('^'))
		{
			this.g();
			this.m();
			this.r("Operand for binary operator.");
			this.a(bo.j);
		}
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x0002DCC9 File Offset: 0x0002CCC9
	private void m()
	{
		this.l();
		while (this.c('%'))
		{
			this.h = true;
			this.a(bo.d);
			this.l();
			this.h = false;
		}
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x0002DCFC File Offset: 0x0002CCFC
	private void l()
	{
		if (this.b.f())
		{
			return;
		}
		ArrayList arrayList = new ArrayList();
		while (this.a(arrayList))
		{
		}
		this.g();
		this.k();
		if (arrayList.Count > 0)
		{
			this.r("Operand for unary operator.");
		}
		arrayList.Reverse();
		for (int i = 0; i < arrayList.Count; i++)
		{
			char c = (char)arrayList[i];
			if (c == '+')
			{
				this.a(bo.b);
			}
			else
			{
				this.a(bo.c);
			}
		}
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x0002DD84 File Offset: 0x0002CD84
	private bool a(ArrayList A_0)
	{
		bool result = false;
		if (this.c('+'))
		{
			A_0.Add('+');
			result = true;
		}
		else if (this.c('-'))
		{
			A_0.Add('-');
			result = true;
		}
		return result;
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x0002DDCC File Offset: 0x0002CDCC
	private void k()
	{
		this.j();
		while (global::t.a(this.b()) && !this.d && this.c(','))
		{
			this.g();
			this.j();
			this.r("Operand for union operator.");
			this.a(bo.s);
		}
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x0002DE20 File Offset: 0x0002CE20
	private void j()
	{
		this.i();
		while (global::t.a(this.b()) && !this.d && this.b(' ', false))
		{
			this.g();
			this.i();
			this.r("Operand for intersect operator.");
			this.a(bo.r);
		}
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x0002DE74 File Offset: 0x0002CE74
	private void i()
	{
		if (this.b.f())
		{
			return;
		}
		char c = this.b.e();
		if (c == '{')
		{
			this.b("We don't support const array.");
			return;
		}
		if (this.c('('))
		{
			this.c();
			return;
		}
		string text = this.b.a(false);
		bool flag = c0.a.Contains(text.ToUpper());
		if (this.m(text))
		{
			this.h(text);
			return;
		}
		if (this.f(text))
		{
			this.g(text);
			return;
		}
		if (flag)
		{
			this.i(text);
			return;
		}
		if (this.l(text))
		{
			this.j(text);
			return;
		}
		if (this.k(text))
		{
			this.n(text);
			return;
		}
		if (c0.o(text))
		{
			this.q(text);
			return;
		}
		if (this.d())
		{
			this.e();
			return;
		}
		if (this.f())
		{
			this.p(text);
			return;
		}
		this.s(text);
	}

	// Token: 0x06000695 RID: 1685 RVA: 0x0002DF60 File Offset: 0x0002CF60
	private byte h()
	{
		byte b = 0;
		bool flag;
		do
		{
			flag = false;
			this.b.c();
			int num = this.b.b();
			if (this.c(','))
			{
				this.a(bo.aa);
				b += 1;
				flag = true;
			}
			else
			{
				this.s();
				if (this.b.b() > num)
				{
					b += 1;
				}
			}
		}
		while (flag || this.c(','));
		return b;
	}

	// Token: 0x06000696 RID: 1686 RVA: 0x0002DFCC File Offset: 0x0002CFCC
	private void s(string A_0)
	{
		if ((this.d && A_0.Length == 0 && this.b.e() == ')') || this.h)
		{
			return;
		}
		if (this.b.e() == '(')
		{
			this.b("Unsupported function: " + A_0 + ".For list of supported functions consult GemBox.Spreadsheet documentation.");
			return;
		}
		if (this.b.e() == '@')
		{
			this.b("Not expected end of file");
			return;
		}
		if (A_0.Length > 0)
		{
			this.b("Not expected: " + A_0);
			return;
		}
		this.b("Not expected: " + this.b.e());
	}

	// Token: 0x06000697 RID: 1687 RVA: 0x0002E07D File Offset: 0x0002D07D
	private void g()
	{
		this.b.c();
		this.g = this.b.b();
	}

	// Token: 0x06000698 RID: 1688 RVA: 0x0002E09B File Offset: 0x0002D09B
	private void r(string A_0)
	{
		if (this.b.b() == this.g)
		{
			this.a(A_0);
		}
	}

	// Token: 0x06000699 RID: 1689 RVA: 0x0002E0B8 File Offset: 0x0002D0B8
	private void q(string A_0)
	{
		if (A_0.Length == 0)
		{
			return;
		}
		double num = bp.a(A_0);
		if (bp.a(num))
		{
			this.a(bo.ae, (ushort)num);
			return;
		}
		this.a(bo.af, num);
	}

	// Token: 0x0600069A RID: 1690 RVA: 0x0002E0FC File Offset: 0x0002D0FC
	private void p(string A_0)
	{
		A_0 = '#' + this.b.a(new char[]
		{
			'!',
			'?'
		}) + this.b.a();
		if (!dn.c.Contains(A_0.ToUpper()))
		{
			this.a("Error");
		}
		this.a(bo.ac, A_0);
	}

	// Token: 0x0600069B RID: 1691 RVA: 0x0002E16A File Offset: 0x0002D16A
	private bool f()
	{
		return this.c('#');
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x0002E174 File Offset: 0x0002D174
	private void e()
	{
		this.a(bo.ab, this.b.a('"'));
		this.b('"');
	}

	// Token: 0x0600069D RID: 1693 RVA: 0x0002E193 File Offset: 0x0002D193
	private bool d()
	{
		return this.c('"');
	}

	// Token: 0x0600069E RID: 1694 RVA: 0x0002E19D File Offset: 0x0002D19D
	private static bool o(string A_0)
	{
		return A_0.Length > 0 && (char.IsDigit(A_0[0]) || A_0[0] == '.');
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x0002E1C8 File Offset: 0x0002D1C8
	private void n(string A_0)
	{
		if (this.b.e() == dp.f)
		{
			A_0 = this.e(A_0);
		}
		if (!this.c(':'))
		{
			bo a_ = bo.ak;
			this.a(a_, A_0);
			return;
		}
		string text = this.e(null);
		if (dp.d(text))
		{
			this.d(A_0 + ":" + text);
			return;
		}
		this.a("Area.");
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x0002E234 File Offset: 0x0002D234
	private bool m(string A_0)
	{
		return cj.a(this.f.NamedRanges.Names, A_0);
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x0002E24C File Offset: 0x0002D24C
	private bool l(string A_0)
	{
		if (A_0 == null || A_0.Length == 0)
		{
			return false;
		}
		bool flag = bz.a().a(A_0);
		if (flag)
		{
			this.a('(', false);
		}
		return flag;
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x0002E27F File Offset: 0x0002D27F
	private bool k(string A_0)
	{
		return this.b.e() == dp.f || dp.d(A_0);
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x0002E29C File Offset: 0x0002D29C
	private void j(string A_0)
	{
		this.d = true;
		this.e = bz.a().b(A_0);
		byte b = this.h();
		this.d = false;
		this.c(')');
		cc cc = bz.a().b(A_0);
		byte b2 = cc.a();
		if (b2 != 255)
		{
			string text = (b2 == 1) ? " argument." : " arguments.";
			if (b != b2)
			{
				this.b(string.Concat(new object[]
				{
					"Function: ",
					bz.a().a(cc.e()).d(),
					" expects ",
					b2,
					text
				}));
			}
		}
		this.a(cp.a(A_0, this.e.c(), b));
	}

	// Token: 0x060006A4 RID: 1700 RVA: 0x0002E36F File Offset: 0x0002D36F
	private void i(string A_0)
	{
		if (this.c('('))
		{
			this.b(')');
			this.a(cp.a(A_0, x.a, 0));
			return;
		}
		this.a(bo.ad, bool.Parse(A_0));
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x0002E3A8 File Offset: 0x0002D3A8
	private void h(string A_0)
	{
		if (this.d)
		{
			this.a(bo.@as, new object[]
			{
				A_0,
				this.f
			});
			return;
		}
		this.a(bo.at, new object[]
		{
			A_0,
			this.f
		});
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x0002E3F8 File Offset: 0x0002D3F8
	private void g(string A_0)
	{
		string str = this.e(null);
		if (str == string.Empty)
		{
			this.a("3d sheet cell reference.");
		}
		A_0 = A_0 + "!" + str;
		if (!this.c(':'))
		{
			bo a_ = this.d ? bo.ay : bo.az;
			this.a(a_, new object[]
			{
				A_0,
				this.f.Parent
			});
			return;
		}
		string text = this.e(null);
		if (dp.d(text))
		{
			bo a_2 = this.d ? bo.a1 : bo.a2;
			this.a(a_2, new object[]
			{
				A_0 + ":" + text,
				this.f.Parent
			});
			return;
		}
		this.a("3d area reference.");
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x0002E4CD File Offset: 0x0002D4CD
	private bool f(string A_0)
	{
		return cj.a(this.f.Parent.SheetNames, A_0) && this.c('!');
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x0002E4F1 File Offset: 0x0002D4F1
	private void c()
	{
		this.r();
		this.b(')');
		this.a(bo.e);
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x0002E50C File Offset: 0x0002D50C
	private string e(string A_0)
	{
		if (string.IsNullOrEmpty(A_0))
		{
			if (this.c(dp.f))
			{
				A_0 = dp.f + this.b.a(false);
			}
			else
			{
				A_0 = this.b.a(false);
			}
		}
		if (this.b(dp.f, false))
		{
			A_0 = A_0 + dp.f + this.b.a(false);
		}
		if (!dp.d(A_0))
		{
			this.a("Cell.");
		}
		return A_0;
	}

	// Token: 0x060006AA RID: 1706 RVA: 0x0002E59B File Offset: 0x0002D59B
	private ushort b()
	{
		if (this.c.Count != 0)
		{
			return (ushort)(this.c[this.c.Count - 1] as c8).o();
		}
		return 0;
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x0002E5CE File Offset: 0x0002D5CE
	private void d(string A_0)
	{
		this.a(bo.ap, A_0);
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x0002E5DC File Offset: 0x0002D5DC
	private bo a()
	{
		if (this.b.a(1) == '@')
		{
			return bo.a;
		}
		char c = this.b.e();
		if (global::b.c.Contains(c.ToString()))
		{
			bo result = (bo)global::b.b[c.ToString()];
			this.b.a();
			return result;
		}
		if (this.b.a(1) == '@')
		{
			return bo.a;
		}
		char c2 = this.b.a(1);
		if (global::b.c.Contains(((int)(c + c2)).ToString()))
		{
			bo result2 = (bo)global::b.b[((int)(c + c2)).ToString()];
			this.b.a();
			this.b.a();
			return result2;
		}
		return bo.a;
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x0002E6AD File Offset: 0x0002D6AD
	private bool c(char A_0)
	{
		return this.b(A_0, true);
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x0002E6B7 File Offset: 0x0002D6B7
	private bool b(char A_0, bool A_1)
	{
		return this.b.a(A_0, A_1) != '@';
	}

	// Token: 0x060006AF RID: 1711 RVA: 0x0002E6CD File Offset: 0x0002D6CD
	private void b(char A_0)
	{
		this.a(A_0, true);
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x0002E6D7 File Offset: 0x0002D6D7
	private void a(char A_0, bool A_1)
	{
		if (A_1)
		{
			this.b.c();
		}
		if (this.b.e() != A_0)
		{
			this.a(A_0);
			return;
		}
		this.b.a();
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x0002E709 File Offset: 0x0002D709
	private void c(string A_0)
	{
		this.b = new dh(A_0);
		this.b.c();
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x0002E722 File Offset: 0x0002D722
	private void b(string A_0)
	{
		throw new ArgumentException("Failed to parse: " + this.b.d() + ". Error: " + A_0);
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x0002E744 File Offset: 0x0002D744
	private void a(char A_0)
	{
		this.a(A_0.ToString());
	}

	// Token: 0x060006B4 RID: 1716 RVA: 0x0002E753 File Offset: 0x0002D753
	private void a(string A_0)
	{
		this.b("Expected: " + A_0);
	}

	// Token: 0x0400042B RID: 1067
	private static readonly ArrayList a = new ArrayList(new string[]
	{
		"TRUE",
		"FALSE"
	});

	// Token: 0x0400042C RID: 1068
	private dh b;

	// Token: 0x0400042D RID: 1069
	private ArrayList c = new ArrayList();

	// Token: 0x0400042E RID: 1070
	private bool d;

	// Token: 0x0400042F RID: 1071
	private cc e;

	// Token: 0x04000430 RID: 1072
	private ExcelWorksheet f;

	// Token: 0x04000431 RID: 1073
	private int g;

	// Token: 0x04000432 RID: 1074
	private bool h;
}
