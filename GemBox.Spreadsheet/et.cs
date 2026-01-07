using System;
using System.Collections;
using System.Globalization;
using System.IO;

// Token: 0x020000BC RID: 188
internal class et : dv
{
	// Token: 0x06000723 RID: 1827 RVA: 0x00033C40 File Offset: 0x00032C40
	public et(fr A_0, Stream A_1)
	{
		this.b = 512;
		this.c = 64;
		this.d = 4096;
		this.e = new ArrayList();
		this.h = new ArrayList();
		this.i = new MemoryStream();
		this.a = A_0;
		this.c = A_1;
		this.c();
		BinaryWriter a_ = new BinaryWriter(A_1);
		this.c(a_);
		this.a.e().a(new ch(this.a));
		if (this.f > 0)
		{
			this.a(a_, this.h);
			this.a();
		}
		this.b(a_);
		this.a(a_, this.e);
		this.a(a_);
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x00033D14 File Offset: 0x00032D14
	private new void c()
	{
		dv.b b = new dv.b();
		b.a = this.a.e();
		b.b = -1;
		b.c = -1;
		b.d = -1;
		this.b.Add(b);
		this.a.e().a(new ch(this.b), b);
		if (this.h.Count > 0)
		{
			this.k = et.a(this.h.Count * 4, this.e, this.b);
			this.l = this.e.Count - this.k;
			this.g = et.a((int)this.i.Length, this.e, this.b);
			this.f = (int)this.i.Length;
		}
		else
		{
			this.k = -2;
			this.l = 0;
			this.g = -2;
			this.f = 0;
		}
		this.j = et.a(this.b.Count * 128, this.e, this.b);
		this.b();
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x00033E44 File Offset: 0x00032E44
	private new void b()
	{
		int num = this.b / 4;
		int a_ = num - 1;
		int num2 = this.e.Count;
		int num3;
		do
		{
			num3 = num2;
			this.n = dv.b(num2, num);
			if (this.n > 109)
			{
				this.p = dv.b(this.n - 109, a_);
			}
			else
			{
				this.p = 0;
			}
			num2 = this.e.Count + this.n + this.p;
		}
		while (num2 > num3);
		this.m = this.a(this.n, dv.a.c);
		if (this.p > 0)
		{
			this.o = this.a(this.p, dv.a.d);
		}
		else
		{
			this.o = -2;
		}
		if (this.e.Count != num2)
		{
			throw new u("Internal error: wrong SAT / MAT calculation.");
		}
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x00033F14 File Offset: 0x00032F14
	private new void b(global::d A_0)
	{
		dv.b b = new dv.b();
		b.a = A_0.c();
		b.b = -1;
		b.c = -1;
		b.d = -1;
		int a_ = this.b.Add(b);
		b3 b2 = A_0.c() as b3;
		if (b2 != null)
		{
			if (b2.b() < this.d)
			{
				if (b2.b() == 0)
				{
					b2.e = -2;
				}
				else
				{
					b2.e = et.a(b2.b(), this.h, this.c);
					et.a(b2, this.i, this.c);
				}
			}
			else
			{
				b2.e = et.a(b2.b(), this.e, this.b);
			}
		}
		else
		{
			A_0.d()[A_0.b()] = b;
		}
		dv.b b3 = (dv.b)A_0.d()[A_0.b() - 1];
		this.a(ref b3.d, b.a.e(), a_);
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x00034018 File Offset: 0x00033018
	private new static int a(int A_0, ArrayList A_1, int A_2)
	{
		int count = A_1.Count;
		int num = dv.b(A_0, A_2);
		for (int i = 0; i < num - 1; i++)
		{
			A_1.Add(A_1.Count + 1);
		}
		A_1.Add(-2);
		return count;
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x00034068 File Offset: 0x00033068
	private new int a(int A_0, dv.a A_1)
	{
		int count = this.e.Count;
		for (int i = 0; i < A_0; i++)
		{
			this.e.Add(A_1);
		}
		return count;
	}

	// Token: 0x06000729 RID: 1833 RVA: 0x000340A0 File Offset: 0x000330A0
	private new void a(ref int A_0, string A_1, int A_2)
	{
		if (A_0 == -1)
		{
			A_0 = A_2;
			return;
		}
		dv.b b = (dv.b)this.b[A_0];
		if (et.a(A_1, b.a.e()))
		{
			this.a(ref b.b, A_1, A_2);
			return;
		}
		this.a(ref b.c, A_1, A_2);
	}

	// Token: 0x0600072A RID: 1834 RVA: 0x000340FC File Offset: 0x000330FC
	private new static bool a(string A_0, string A_1)
	{
		if (A_0.Length < A_1.Length)
		{
			return true;
		}
		if (A_0.Length > A_1.Length)
		{
			return false;
		}
		CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
		int num = compareInfo.Compare(A_0, A_1, CompareOptions.Ordinal);
		return num < 0;
	}

	// Token: 0x0600072B RID: 1835 RVA: 0x00034148 File Offset: 0x00033148
	private new void c(BinaryWriter A_0)
	{
		A_0.Write(dv.a);
		A_0.Write(this.a.a());
		A_0.Write(this.a.d);
		A_0.Write(this.a.e);
		A_0.Write(65534);
		this.b = 512;
		A_0.Write(9);
		this.c = 64;
		A_0.Write(6);
		A_0.Write(this.a.d());
		A_0.Write(this.n);
		A_0.Write(this.j);
		A_0.Write(this.a.f());
		A_0.Write(this.d);
		A_0.Write(this.k);
		A_0.Write(this.l);
		A_0.Write(this.o);
		A_0.Write(this.p);
		for (int i = 0; i < 109; i++)
		{
			if (i < this.n)
			{
				A_0.Write(this.m + i);
			}
			else
			{
				A_0.Write(-1);
			}
		}
	}

	// Token: 0x0600072C RID: 1836 RVA: 0x00034264 File Offset: 0x00033264
	private new void a(global::d A_0)
	{
		b3 b = A_0.c() as b3;
		if (b != null && b.b() >= this.d)
		{
			et.a(b, this.c, this.b);
		}
	}

	// Token: 0x0600072D RID: 1837 RVA: 0x000342A0 File Offset: 0x000332A0
	private new static void a(b3 A_0, Stream A_1, int A_2)
	{
		byte[] array = A_0.a();
		et.a(array, array.Length, A_1, A_2);
	}

	// Token: 0x0600072E RID: 1838 RVA: 0x000342C0 File Offset: 0x000332C0
	private new static void a(byte[] A_0, int A_1, Stream A_2, int A_3)
	{
		A_2.Write(A_0, 0, A_1);
		int num = dv.a(A_1, A_3);
		for (int i = 0; i < num; i++)
		{
			A_2.WriteByte(0);
		}
	}

	// Token: 0x0600072F RID: 1839 RVA: 0x000342F4 File Offset: 0x000332F4
	private new void a(BinaryWriter A_0, ArrayList A_1)
	{
		foreach (object obj in A_1)
		{
			int value = (int)obj;
			A_0.Write(value);
		}
		int a_ = A_1.Count * 4;
		int num = dv.a(a_, this.b) / 4;
		for (int i = 0; i < num; i++)
		{
			A_0.Write(-1);
		}
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x0003437C File Offset: 0x0003337C
	private new void a()
	{
		et.a(this.i.GetBuffer(), (int)this.i.Length, this.c, this.b);
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x000343A8 File Offset: 0x000333A8
	private new void b(BinaryWriter A_0)
	{
		foreach (object obj in this.b)
		{
			dv.b a_ = (dv.b)obj;
			this.a(A_0, a_);
		}
		int a_2 = this.b.Count * 128;
		int num = dv.a(a_2, this.b);
		for (int i = 0; i < num; i++)
		{
			A_0.Write(0);
		}
	}

	// Token: 0x06000732 RID: 1842 RVA: 0x0003443C File Offset: 0x0003343C
	private new void a(BinaryWriter A_0, dv.b A_1)
	{
		ct ct = A_1.a;
		dv.c value;
		int value2;
		int value3;
		if (ct == this.a.c)
		{
			value = dv.c.f;
			value2 = this.g;
			value3 = this.f;
		}
		else if (ct is bq)
		{
			value = dv.c.b;
			value2 = 0;
			value3 = 0;
		}
		else
		{
			if (!(ct is b3))
			{
				throw new u("Internal error: unrecognized entry type.");
			}
			b3 b = (b3)A_1.a;
			value = dv.c.c;
			value2 = b.e;
			value3 = b.b();
		}
		string text = ct.e();
		foreach (char value4 in text)
		{
			A_0.Write((ushort)value4);
		}
		int num = 32 - text.Length;
		for (int j = 0; j < num; j++)
		{
			A_0.Write(0);
		}
		A_0.Write((ushort)((text.Length + 1) * 2));
		A_0.Write((byte)value);
		A_0.Write(0);
		A_0.Write(A_1.b);
		A_0.Write(A_1.c);
		A_0.Write(A_1.d);
		A_0.Write(ct.d());
		A_0.Write(ct.g());
		A_0.Write(ct.f());
		A_0.Write(ct.i());
		A_0.Write(value2);
		A_0.Write(value3);
		A_0.Write(ct.h());
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x0003459C File Offset: 0x0003359C
	private new void a(BinaryWriter A_0)
	{
		int num = this.b / 4 - 1;
		int num2 = this.n - 109;
		int num3 = this.m + 109;
		for (int i = 0; i < this.p; i++)
		{
			for (int j = 0; j < num; j++)
			{
				if (num2 > 0)
				{
					A_0.Write(num3);
					num3++;
					num2--;
				}
				else
				{
					A_0.Write(-1);
				}
			}
			if (num2 > 0)
			{
				A_0.Write(this.o + i + 1);
			}
			else
			{
				A_0.Write(-2);
			}
		}
	}

	// Token: 0x0400044C RID: 1100
	private new fr a;

	// Token: 0x0400044D RID: 1101
	private new ArrayList b = new ArrayList();

	// Token: 0x0400044E RID: 1102
	private new Stream c;
}
