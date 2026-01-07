using System;
using System.Collections;
using System.Diagnostics;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x020000BA RID: 186
internal class a1
{
	// Token: 0x060006B6 RID: 1718 RVA: 0x0002E797 File Offset: 0x0002D797
	internal object f()
	{
		return this.c();
	}

	// Token: 0x060006B7 RID: 1719 RVA: 0x0002E79F File Offset: 0x0002D79F
	internal void b(object A_0)
	{
		this.a(A_0);
	}

	// Token: 0x060006B8 RID: 1720 RVA: 0x0002E7A8 File Offset: 0x0002D7A8
	internal string e()
	{
		if (this.b == null)
		{
			this.b = "=" + this.b(null);
		}
		return this.b;
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x0002E7CF File Offset: 0x0002D7CF
	internal a1(ExcelWorksheet A_0, object[] A_1, fo A_2, object[] A_3)
	{
		this.c = A_0;
		this.f = A_1;
		this.e = A_2;
		this.h = A_3;
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x0002E7F4 File Offset: 0x0002D7F4
	internal a1(string A_0, ExcelWorksheet A_1)
	{
		this.b = A_0;
		this.c = A_1;
		if (A_1.ParentExcelFile.DelayFormulaParse)
		{
			this.j = true;
		}
		else
		{
			this.a(A_0, A_1);
		}
		this.b();
	}

	// Token: 0x060006BB RID: 1723 RVA: 0x0002E82E File Offset: 0x0002D82E
	internal void g()
	{
		if (this.j)
		{
			this.a(this.b, this.c);
		}
		if (this.g != null)
		{
			this.h = this.a(this.g);
		}
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x0002E864 File Offset: 0x0002D864
	private void a(object A_0)
	{
		if (A_0 is int && (int)A_0 != 0)
		{
			A_0 = Convert.ToDouble(A_0);
		}
		if (A_0 is double)
		{
			BitConverter.GetBytes((double)A_0).CopyTo(this.f, 0);
			return;
		}
		if (A_0 is bool)
		{
			this.f[0] = 1;
			this.f[2] = (((bool)A_0) ? 1 : 0);
			this.f[6] = byte.MaxValue;
			this.f[7] = byte.MaxValue;
			return;
		}
		if (A_0 is string)
		{
			bool flag = dn.c.IndexOf(A_0) != -1;
			if (flag)
			{
				this.f[0] = 2;
				this.f[2] = (byte)dn.b[A_0];
			}
			else
			{
				this.f[0] = 0;
				this.i = (string)A_0;
				d3 value = new d3("STRING", new object[]
				{
					new ExcelLongString(this.i)
				});
				this.d = new ArrayList();
				this.d.Add(value);
			}
			this.f[6] = byte.MaxValue;
			this.f[7] = byte.MaxValue;
		}
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x0002E9C8 File Offset: 0x0002D9C8
	internal void d()
	{
		if (this.d == null)
		{
			return;
		}
		foreach (object obj in this.d)
		{
			d3 d = (d3)obj;
			if (d.h() == "STRING")
			{
				object[] array = d.y();
				this.i = ((ExcelLongString)array[0]).a;
				this.f[0] = 0;
				this.f[6] = byte.MaxValue;
				this.f[7] = byte.MaxValue;
			}
		}
	}

	// Token: 0x060006BE RID: 1726 RVA: 0x0002EA84 File Offset: 0x0002DA84
	private object c()
	{
		if ((byte)this.f[6] == 255 && (byte)this.f[7] == 255)
		{
			switch ((byte)this.f[0])
			{
			case 0:
				return this.i;
			case 1:
				return a1.a((byte)this.f[2]);
			case 2:
				return a1.b((byte)this.f[2]);
			case 3:
				return null;
			}
		}
		return this.a();
	}

	// Token: 0x060006BF RID: 1727 RVA: 0x0002EB20 File Offset: 0x0002DB20
	private string b(c8[] A_0)
	{
		Stack stack = new Stack();
		bool flag = false;
		if (A_0 != null)
		{
			this.a(stack, A_0);
		}
		else
		{
			flag = this.a(stack);
		}
		Trace.Assert(flag || stack.Count == 1, "In operands stack must be 1 string: human representation of rpn tokens.");
		Trace.Assert(flag || stack.Peek().GetType() == typeof(string), "In operands stack must be 1 string: human representation of rpn tokens.");
		if (stack.Count != 0)
		{
			return stack.Peek().ToString();
		}
		return string.Empty;
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x0002EBA4 File Offset: 0x0002DBA4
	private void a(Stack A_0, c8[] A_1)
	{
		foreach (c8 a_ in A_1)
		{
			a1.f(a_, A_0);
		}
	}

	// Token: 0x060006C1 RID: 1729 RVA: 0x0002EBCC File Offset: 0x0002DBCC
	private bool a(Stack A_0)
	{
		byte[] array = new byte[this.h.Length];
		Array.Copy(this.h, 0, array, 0, this.h.Length);
		int i = 0;
		bool flag = false;
		bool flag2 = false;
		while (i < this.h.Length)
		{
			c8 c = cp.a(this.c, array, i);
			if (c.n().a())
			{
				flag2 = true;
			}
			else
			{
				flag = true;
			}
			a1.f(c, A_0);
			i += c.e();
		}
		return !flag && flag2;
	}

	// Token: 0x060006C2 RID: 1730 RVA: 0x0002EC4C File Offset: 0x0002DC4C
	private static void f(c8 A_0, Stack A_1)
	{
		if (A_0.n().b())
		{
			a1.d(A_0, A_1);
			return;
		}
		if (A_0.n().d())
		{
			a1.c(A_0, A_1);
			return;
		}
		if (A_0.n().e())
		{
			a1.a(A_0, A_1);
			return;
		}
		if (A_0.n().c())
		{
			a1.b(A_0, A_1);
			return;
		}
		if (A_0.n().a())
		{
			a1.e(A_0, A_1);
			return;
		}
		if (!A_0.n().a())
		{
			throw new ArgumentException("Invalid RPN token code.");
		}
	}

	// Token: 0x060006C3 RID: 1731 RVA: 0x0002ECDC File Offset: 0x0002DCDC
	private static void e(c8 A_0, Stack A_1)
	{
		string value = A_0.ToString();
		if (value != string.Empty)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(value);
			stringBuilder.Append("(");
			stringBuilder.Append(A_1.Pop() as string);
			stringBuilder.Append(")");
			A_1.Push(stringBuilder.ToString());
		}
	}

	// Token: 0x060006C4 RID: 1732 RVA: 0x0002ED44 File Offset: 0x0002DD44
	private void a(string A_0, ExcelWorksheet A_1)
	{
		c0 c = new c0(A_1);
		this.g = c.t(A_0);
	}

	// Token: 0x060006C5 RID: 1733 RVA: 0x0002ED68 File Offset: 0x0002DD68
	private object[] a(c8[] A_0)
	{
		ArrayList arrayList = new ArrayList();
		int num = 0;
		for (int i = 0; i < A_0.Length; i++)
		{
			byte[] array = A_0[i].b();
			arrayList.Add(array);
			num += array.Length;
		}
		object[] array2 = new object[num];
		int num2 = 0;
		for (int j = 0; j < arrayList.Count; j++)
		{
			byte[] array3 = arrayList[j] as byte[];
			Array.Copy(array3, 0, array2, num2, array3.Length);
			num2 += array3.Length;
		}
		return array2;
	}

	// Token: 0x060006C6 RID: 1734 RVA: 0x0002EDEC File Offset: 0x0002DDEC
	private void b()
	{
		this.b(0);
		byte b = 0;
		this.f = new object[]
		{
			b,
			b,
			b,
			b,
			b,
			b,
			b,
			b
		};
		this.e = fo.b;
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x0002EE64 File Offset: 0x0002DE64
	private static void d(c8 A_0, Stack A_1)
	{
		string text = A_1.Pop() as string;
		if (A_0.o() == 20)
		{
			A_1.Push(text + A_0.ToString());
			return;
		}
		if (A_0.o() == 21)
		{
			A_1.Push("(" + text + ")");
			return;
		}
		A_1.Push(A_0.ToString() + text);
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x0002EED0 File Offset: 0x0002DED0
	private static void c(c8 A_0, Stack A_1)
	{
		string str = A_1.Pop() as string;
		string str2 = A_1.Pop() as string;
		A_1.Push(str2 + A_0.ToString() + str);
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x0002EF08 File Offset: 0x0002DF08
	private static void b(c8 A_0, Stack A_1)
	{
		byte b = (A_0 is cf) ? (A_0 as cf).c() : (A_0 as cq).c();
		if (!(A_0 is cf))
		{
			(A_0 as cq).d().e();
		}
		else
		{
			(A_0 as cf).d().e();
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A_0.ToString());
		stringBuilder.Append("(");
		string[] array = new string[(int)b];
		for (byte b2 = 0; b2 < b; b2 += 1)
		{
			array[(int)b2] = (A_1.Pop() as string);
		}
		for (byte b3 = b; b3 > 0; b3 -= 1)
		{
			string value = array[(int)(b3 - 1)];
			stringBuilder.Append(value);
			if (b3 != 1)
			{
				stringBuilder.Append(",");
			}
		}
		stringBuilder.Append(")");
		A_1.Push(stringBuilder.ToString());
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x0002EFEE File Offset: 0x0002DFEE
	private static void a(c8 A_0, Stack A_1)
	{
		A_1.Push(A_0.ToString());
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x0002EFFC File Offset: 0x0002DFFC
	private double a()
	{
		byte[] array = new byte[8];
		Array.Copy(this.f, 0, array, 0, 8);
		return BitConverter.ToDouble(array, 0);
	}

	// Token: 0x060006CC RID: 1740 RVA: 0x0002F028 File Offset: 0x0002E028
	internal static string b(byte A_0)
	{
		if (A_0 <= 15)
		{
			if (A_0 == 0)
			{
				return "#NULL!";
			}
			if (A_0 == 7)
			{
				return "#DIV/0!";
			}
			if (A_0 == 15)
			{
				return "#VALUE!";
			}
		}
		else if (A_0 <= 29)
		{
			if (A_0 == 23)
			{
				return "#REF!";
			}
			if (A_0 == 29)
			{
				return "#NAME?";
			}
		}
		else
		{
			if (A_0 == 36)
			{
				return "#NUM!";
			}
			if (A_0 == 42)
			{
				return "#N/A!";
			}
		}
		return "#ERROR!";
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x0002F097 File Offset: 0x0002E097
	internal static bool a(byte A_0)
	{
		return A_0 == 1;
	}

	// Token: 0x04000433 RID: 1075
	private const int a = 16;

	// Token: 0x04000434 RID: 1076
	private string b;

	// Token: 0x04000435 RID: 1077
	private ExcelWorksheet c;

	// Token: 0x04000436 RID: 1078
	internal ArrayList d;

	// Token: 0x04000437 RID: 1079
	internal fo e;

	// Token: 0x04000438 RID: 1080
	internal object[] f;

	// Token: 0x04000439 RID: 1081
	private c8[] g;

	// Token: 0x0400043A RID: 1082
	internal object[] h;

	// Token: 0x0400043B RID: 1083
	private string i;

	// Token: 0x0400043C RID: 1084
	private bool j;
}
