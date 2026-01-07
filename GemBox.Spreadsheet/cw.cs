using System;
using System.Collections;
using System.IO;

// Token: 0x02000062 RID: 98
internal class cw : dv
{
	// Token: 0x0600039C RID: 924 RVA: 0x0002327C File Offset: 0x0002227C
	public cw(fr A_0, Stream A_1)
	{
		this.b = A_0;
		this.c = A_1;
		BinaryReader a_ = new BinaryReader(A_1);
		ArrayList a_2;
		this.a(a_, out a_2);
		this.b(a_, a_2);
		this.a(a_, a_2);
		this.d(a_);
		this.c(a_);
		this.b(a_);
	}

	// Token: 0x0600039D RID: 925 RVA: 0x000232D4 File Offset: 0x000222D4
	private new void a(BinaryReader A_0, out ArrayList A_1)
	{
		byte[] array = A_0.ReadBytes(8);
		for (int i = 0; i < 8; i++)
		{
			if (array[i] != dv.a[i])
			{
				throw new u("Reading error: file is not a valid OLE2 Compound File.");
			}
		}
		this.b.b(A_0.ReadBytes(16));
		this.b.d = A_0.ReadUInt16();
		this.b.e = A_0.ReadUInt16();
		A_0.ReadUInt16();
		this.b = 1 << (int)A_0.ReadUInt16();
		this.c = 1 << (int)A_0.ReadUInt16();
		this.b.c(A_0.ReadBytes(10));
		this.n = A_0.ReadInt32();
		this.j = A_0.ReadInt32();
		this.b.a(A_0.ReadBytes(4));
		this.d = A_0.ReadInt32();
		this.k = A_0.ReadInt32();
		this.l = A_0.ReadInt32();
		this.o = A_0.ReadInt32();
		this.p = A_0.ReadInt32();
		A_1 = new ArrayList();
		for (int j = 0; j < 109; j++)
		{
			A_1.Add(A_0.ReadInt32());
		}
	}

	// Token: 0x0600039E RID: 926 RVA: 0x0002340C File Offset: 0x0002240C
	private new void b(BinaryReader A_0, ArrayList A_1)
	{
		int num = this.b / 4 - 1;
		for (int i = this.o; i >= 0; i = A_0.ReadInt32())
		{
			this.a(A_0.BaseStream, i, false);
			for (int j = 0; j < num; j++)
			{
				A_1.Add(A_0.ReadInt32());
			}
		}
	}

	// Token: 0x0600039F RID: 927 RVA: 0x00023464 File Offset: 0x00022464
	private new void a(Stream A_0, int A_1, bool A_2)
	{
		A_0.Seek(this.a(A_1, A_2), SeekOrigin.Begin);
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x00023476 File Offset: 0x00022476
	private new long a(int A_0, bool A_1)
	{
		if (A_1)
		{
			return (long)(A_0 * this.c);
		}
		return (long)(512 + A_0 * this.b);
	}

	// Token: 0x060003A1 RID: 929 RVA: 0x00023494 File Offset: 0x00022494
	private new void a(BinaryReader A_0, ArrayList A_1)
	{
		int num = this.b / 4;
		this.e = new ArrayList();
		foreach (object obj in A_1)
		{
			int num2 = (int)obj;
			if (num2 < 0)
			{
				break;
			}
			this.a(A_0.BaseStream, num2, false);
			for (int i = 0; i < num; i++)
			{
				this.e.Add(A_0.ReadInt32());
			}
		}
	}

	// Token: 0x060003A2 RID: 930 RVA: 0x00023530 File Offset: 0x00022530
	private new static int[] a(IList A_0, int A_1)
	{
		ArrayList arrayList = new ArrayList();
		while (A_1 >= 0)
		{
			arrayList.Add(A_1);
			A_1 = (int)A_0[A_1];
		}
		return (int[])arrayList.ToArray(typeof(int));
	}

	// Token: 0x060003A3 RID: 931 RVA: 0x0002357C File Offset: 0x0002257C
	private new void d(BinaryReader A_0)
	{
		int num = this.b / 128;
		ArrayList arrayList = new ArrayList();
		foreach (int a_ in cw.a(this.e, this.j))
		{
			this.a(A_0.BaseStream, a_, false);
			for (int j = 0; j < num; j++)
			{
				arrayList.Add(this.a(A_0));
			}
		}
		foreach (object obj in arrayList)
		{
			dv.b b = (dv.b)obj;
			if (b != null && b.a != null && b.d != -1)
			{
				cw.a((bq)b.a, arrayList, b.d);
			}
		}
	}

	// Token: 0x060003A4 RID: 932 RVA: 0x00023668 File Offset: 0x00022668
	private new void c(BinaryReader A_0)
	{
		int num = this.b / 4;
		this.h = new ArrayList();
		foreach (int a_ in cw.a(this.e, this.k))
		{
			this.a(A_0.BaseStream, a_, false);
			for (int j = 0; j < num; j++)
			{
				this.h.Add(A_0.ReadInt32());
			}
		}
	}

	// Token: 0x060003A5 RID: 933 RVA: 0x000236E3 File Offset: 0x000226E3
	private new void b(BinaryReader A_0)
	{
		this.i = new MemoryStream(this.a(this.f, this.g, false, this.b, A_0.BaseStream, this.e));
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x00023718 File Offset: 0x00022718
	private new static void a(bq A_0, ArrayList A_1, int A_2)
	{
		dv.b b = (dv.b)A_1[A_2];
		if (b.b != -1)
		{
			cw.a(A_0, A_1, b.b);
		}
		A_0.a(b.a);
		if (b.c != -1)
		{
			cw.a(A_0, A_1, b.c);
		}
	}

	// Token: 0x060003A7 RID: 935 RVA: 0x0002376C File Offset: 0x0002276C
	private new dv.b a(BinaryReader A_0)
	{
		dv.b b = null;
		char[] array = new char[32];
		int i;
		for (i = 0; i < 32; i++)
		{
			array[i] = (char)A_0.ReadUInt16();
		}
		i = 0;
		while (i < 32 && array[i] != '\0')
		{
			i++;
		}
		string a_ = new string(array, 0, i);
		A_0.ReadUInt16();
		dv.c c = (dv.c)A_0.ReadByte();
		A_0.ReadByte();
		int num = A_0.ReadInt32();
		int num2 = A_0.ReadInt32();
		int num3 = A_0.ReadInt32();
		byte[] a_2 = A_0.ReadBytes(16);
		byte[] a_3 = A_0.ReadBytes(4);
		byte[] a_4 = A_0.ReadBytes(8);
		byte[] a_5 = A_0.ReadBytes(8);
		int num4 = A_0.ReadInt32();
		int num5 = A_0.ReadInt32();
		byte[] a_6 = A_0.ReadBytes(4);
		if (c != dv.c.a)
		{
			b = new dv.b();
			b.b = num;
			b.c = num2;
			b.d = num3;
			ct ct;
			switch (c)
			{
			case dv.c.b:
				ct = new bq(a_);
				goto IL_13B;
			case dv.c.c:
				ct = new b3(a_, num5, num4, this);
				goto IL_13B;
			case dv.c.f:
				this.f = num5;
				this.g = num4;
				this.b.c = new bq(a_);
				ct = this.b.c;
				goto IL_13B;
			}
			ct = null;
			IL_13B:
			ct.d(a_2);
			ct.f(a_3);
			ct.c(a_4);
			ct.g(a_5);
			ct.e(a_6);
			b.a = ct;
		}
		return b;
	}

	// Token: 0x060003A8 RID: 936 RVA: 0x000238EC File Offset: 0x000228EC
	internal new byte[] a(b3 A_0)
	{
		if (A_0.b() < this.d)
		{
			return this.a(A_0.b(), A_0.d, true, this.c, this.i, this.h);
		}
		return this.a(A_0.b(), A_0.d, false, this.b, this.c, this.e);
	}

	// Token: 0x060003A9 RID: 937 RVA: 0x00023954 File Offset: 0x00022954
	private new byte[] a(int A_0, int A_1, bool A_2, int A_3, Stream A_4, ArrayList A_5)
	{
		byte[] array = new byte[A_0];
		int num = 0;
		foreach (int a_ in cw.a(A_5, A_1))
		{
			this.a(A_4, a_, A_2);
			int num2;
			if (num + A_3 > A_0)
			{
				num2 = A_0 - num;
			}
			else
			{
				num2 = A_3;
			}
			A_4.Read(array, num, num2);
			num += num2;
		}
		return array;
	}

	// Token: 0x040002A9 RID: 681
	internal new const string a = "Reading error: file is not a valid OLE2 Compound File.";

	// Token: 0x040002AA RID: 682
	private new fr b;

	// Token: 0x040002AB RID: 683
	internal new Stream c;

	// Token: 0x040002AC RID: 684
	internal new bool d;
}
