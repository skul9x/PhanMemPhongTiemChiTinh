using System;
using System.Collections;
using System.IO;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x02000064 RID: 100
internal class dk : a8
{
	// Token: 0x060003C9 RID: 969 RVA: 0x00023BBA File Offset: 0x00022BBA
	public dk(at A_0) : base(A_0)
	{
	}

	// Token: 0x060003CA RID: 970 RVA: 0x00023BD9 File Offset: 0x00022BD9
	public dk()
	{
	}

	// Token: 0x060003CB RID: 971 RVA: 0x00023BF8 File Offset: 0x00022BF8
	public dk(dk A_0) : base(A_0.j)
	{
		this.a(A_0.h());
		this.a(A_0.e());
		this.b(A_0.g());
	}

	// Token: 0x060003CC RID: 972 RVA: 0x00023C4B File Offset: 0x00022C4B
	internal int f()
	{
		return this.h;
	}

	// Token: 0x060003CD RID: 973 RVA: 0x00023C53 File Offset: 0x00022C53
	internal void c(int A_0)
	{
		this.h = A_0;
	}

	// Token: 0x060003CE RID: 974 RVA: 0x00023C5C File Offset: 0x00022C5C
	internal int i()
	{
		return this.i;
	}

	// Token: 0x060003CF RID: 975 RVA: 0x00023C64 File Offset: 0x00022C64
	internal void d(int A_0)
	{
		this.i = A_0;
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x00023C6D File Offset: 0x00022C6D
	public string e()
	{
		return this.e;
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x00023C75 File Offset: 0x00022C75
	public void a(string A_0)
	{
		this.e = A_0;
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x00023C7E File Offset: 0x00022C7E
	public string g()
	{
		return this.f;
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x00023C86 File Offset: 0x00022C86
	public void b(string A_0)
	{
		this.f = A_0;
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x00023C8F File Offset: 0x00022C8F
	public bool h()
	{
		return this.g;
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x00023C97 File Offset: 0x00022C97
	public void a(bool A_0)
	{
		this.g = A_0;
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x00023CA0 File Offset: 0x00022CA0
	public override void a(ev A_0, uint A_1)
	{
		ev ev = fj.a(a4.o);
		j j = new j();
		j.Parent = A_0;
		bw bw = new bw();
		bw.Parent = ev;
		bt bt = new bt();
		ac ac = new ac();
		bt.a(ac);
		bw.a(bt);
		ac.a((ushort)A_1);
		j.Version = 2;
		j.Instance = 202;
		ev.a(j);
		ap ap = new ap();
		ap.Parent = ev;
		this.a(ap);
		ev.a(ap);
		base.i((this.i + 1) * 64);
		base.l(this.h * 17);
		base.m(base.j() + 100);
		base.f(base.r() + 100);
		ev.a(base.m());
		ev.a(bw);
		ev.a(this.a(ev));
		A_0.a(ev);
		this.a(ac.b());
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x00023DA2 File Offset: 0x00022DA2
	public override int a()
	{
		return this.i * 17;
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x00023DAD File Offset: 0x00022DAD
	public override void a(int A_0)
	{
		this.i = (int)((ushort)(A_0 / 17));
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x00023DBA File Offset: 0x00022DBA
	public override int b()
	{
		return this.h * 64;
	}

	// Token: 0x060003DA RID: 986 RVA: 0x00023DC5 File Offset: 0x00022DC5
	public override void b(int A_0)
	{
		this.h = (int)((ushort)(A_0 / 64));
	}

	// Token: 0x060003DB RID: 987 RVA: 0x00023DD4 File Offset: 0x00022DD4
	protected void a(ap A_0)
	{
		b5 b = new b5();
		b.a((bu)959);
		b.a(131074U);
		b.a(false);
		b.b(false);
		A_0.b(b);
	}

	// Token: 0x060003DC RID: 988 RVA: 0x00023E14 File Offset: 0x00022E14
	private void a(ushort A_0)
	{
		ba ba = new ba();
		ba.c((ushort)this.f());
		ba.a((ushort)this.i());
		ba.a(this.h());
		ba.b(A_0);
		this.j.a(ba);
	}

	// Token: 0x060003DD RID: 989 RVA: 0x00023E60 File Offset: 0x00022E60
	private cv a(MsoBaseRecord A_0)
	{
		cv cv = new cv();
		cv.Parent = A_0;
		c1 c = new c1();
		c.b((ushort)this.e.Length);
		c.a(16);
		cv.a(c);
		return this.a(cv, c);
	}

	// Token: 0x060003DE RID: 990 RVA: 0x00023EAC File Offset: 0x00022EAC
	private cv a(cv A_0, c1 A_1)
	{
		if (this.e.Length == 0)
		{
			return A_0;
		}
		A_0.b(this.c());
		byte[] array = this.b(this.d());
		A_0.a(this.a(array));
		A_1.a((ushort)array.Length);
		return A_0;
	}

	// Token: 0x060003DF RID: 991 RVA: 0x00023EFC File Offset: 0x00022EFC
	private byte[] b(byte[] A_0)
	{
		if (A_0 == null)
		{
			return null;
		}
		int num = A_0.Length / 4;
		byte[] array = new byte[num * 8];
		for (int i = 0; i < num; i++)
		{
			Array.Copy(A_0, i * 4, array, i * 8, 4);
		}
		return array;
	}

	// Token: 0x060003E0 RID: 992 RVA: 0x00023F38 File Offset: 0x00022F38
	private byte[] d()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.AddRange(BitConverter.GetBytes(0));
		arrayList.AddRange(BitConverter.GetBytes(0));
		arrayList.AddRange(BitConverter.GetBytes((ushort)this.e.Length));
		arrayList.AddRange(BitConverter.GetBytes(0));
		return (byte[])arrayList.ToArray(typeof(byte));
	}

	// Token: 0x060003E1 RID: 993 RVA: 0x00023F9C File Offset: 0x00022F9C
	private d3 a(byte[] A_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(A_0, 0, A_0.Length);
		memoryStream.Position = 0L;
		BinaryReader a_ = new BinaryReader(memoryStream);
		d3 result = new d3(60, A_0.Length, a_);
		memoryStream.Close();
		return result;
	}

	// Token: 0x060003E2 RID: 994 RVA: 0x00023FDC File Offset: 0x00022FDC
	private d3 c()
	{
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(new byte[]
		{
			1
		}, 0, 1);
		byte[] bytes = Encoding.Unicode.GetBytes(this.e);
		memoryStream.Write(bytes, 0, bytes.Length);
		memoryStream.Position = 0L;
		BinaryReader a_ = new BinaryReader(memoryStream);
		d3 result = new d3(60, this.e.Length * 2 + 1, a_);
		memoryStream.Close();
		return result;
	}

	// Token: 0x040002B7 RID: 695
	private new const int a = 202;

	// Token: 0x040002B8 RID: 696
	private const int b = 2;

	// Token: 0x040002B9 RID: 697
	private const int c = 4;

	// Token: 0x040002BA RID: 698
	private const int d = 8;

	// Token: 0x040002BB RID: 699
	private string e = string.Empty;

	// Token: 0x040002BC RID: 700
	private string f = "Author";

	// Token: 0x040002BD RID: 701
	private bool g;

	// Token: 0x040002BE RID: 702
	private int h;

	// Token: 0x040002BF RID: 703
	private int i;

	// Token: 0x040002C0 RID: 704
	internal new bool j;
}
