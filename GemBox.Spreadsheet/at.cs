using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using GemBox.Spreadsheet;

// Token: 0x02000054 RID: 84
[DefaultMember("Item")]
internal class at : IEnumerable
{
	// Token: 0x06000340 RID: 832 RVA: 0x0001FF3D File Offset: 0x0001EF3D
	public a8 b(int A_0)
	{
		return this.d[A_0] as a8;
	}

	// Token: 0x06000341 RID: 833 RVA: 0x0001FF50 File Offset: 0x0001EF50
	public ExcelWorksheet b()
	{
		return this.b;
	}

	// Token: 0x06000342 RID: 834 RVA: 0x0001FF58 File Offset: 0x0001EF58
	public int c()
	{
		return this.d.Count;
	}

	// Token: 0x06000343 RID: 835 RVA: 0x0001FF65 File Offset: 0x0001EF65
	public uint e()
	{
		if (this.c() <= 0)
		{
			return 0U;
		}
		return (uint)(this.c() + 1);
	}

	// Token: 0x06000344 RID: 836 RVA: 0x0001FF7A File Offset: 0x0001EF7A
	internal at(ExcelWorksheet A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000345 RID: 837 RVA: 0x0001FFA0 File Offset: 0x0001EFA0
	internal at(ExcelWorksheet A_0, at A_1) : this(A_0)
	{
		for (int i = 0; i < A_1.c(); i++)
		{
			es es = A_1.b(i) as es;
			if (es != null)
			{
				Rectangle a_ = new Rectangle(es.j(), es.r(), es.n() - es.j(), es.s() - es.r());
				this.a(es.c(), a_);
			}
		}
	}

	// Token: 0x06000346 RID: 838 RVA: 0x00020010 File Offset: 0x0001F010
	public void b(bx A_0)
	{
		if (this.c() == 0)
		{
			return;
		}
		ev ev = fj.a(a4.j);
		au au = new au();
		au.Parent = ev;
		ev ev2 = fj.a(a4.n);
		ev2.Parent = ev;
		ev ev3 = fj.a(a4.o);
		ev3.Parent = ev2;
		ab ab = new ab();
		ab.Parent = ev3;
		uint num = this.a();
		j j = new j();
		j.Parent = ab;
		j.a(num);
		j.a(true);
		ev.a(au);
		ev.a(ev2);
		ev2.a(ev3);
		ev3.a(ab);
		ev3.a(j);
		ev3.Parent = ev2;
		num = this.a(ev2, num);
		au.a((uint)(this.b().Shapes.c() + 1));
		au.b(num);
		this.a(A_0, ev);
		this.a(A_0);
	}

	// Token: 0x06000347 RID: 839 RVA: 0x00020100 File Offset: 0x0001F100
	public es a(Image A_0)
	{
		es es = this.a(A_0, at.a(A_0.RawFormat));
		es.d().b().a(false);
		return es;
	}

	// Token: 0x06000348 RID: 840 RVA: 0x00020132 File Offset: 0x0001F132
	public es a(Image A_0, a2 A_1)
	{
		return this.a(A_0, A_1, false);
	}

	// Token: 0x06000349 RID: 841 RVA: 0x00020140 File Offset: 0x0001F140
	public es a(Image A_0, a2 A_1, bool A_2)
	{
		fc fc = new fc();
		fc.a(A_1);
		fc.Version = 2;
		fc.a(6);
		fc.a(new k());
		fc.b().a(A_2);
		fc.b().Parent = fc;
		fc.b().a(A_0);
		this.b().Parent.Pictures.Add(fc);
		es es = new es(this, A_0);
		es.a(fc);
		es.m(A_0.Width);
		es.f(A_0.Height);
		es.e(this.b().Parent.Pictures.Count);
		this.d.Add(es);
		return es;
	}

	// Token: 0x0600034A RID: 842 RVA: 0x00020200 File Offset: 0x0001F200
	public es a(Image A_0, Rectangle A_1)
	{
		es es = this.a(A_0, A_1, at.a(A_0.RawFormat));
		es.d().b().a(false);
		return es;
	}

	// Token: 0x0600034B RID: 843 RVA: 0x00020234 File Offset: 0x0001F234
	public es a(Image A_0, Rectangle A_1, a2 A_2)
	{
		es es = this.a(A_0, A_2, true);
		es.i(A_1.Left);
		es.l(A_1.Top);
		es.m(A_1.Right);
		es.f(A_1.Bottom);
		return es;
	}

	// Token: 0x0600034C RID: 844 RVA: 0x00020280 File Offset: 0x0001F280
	public dk a(ExcelComment A_0)
	{
		dk dk = new dk(this);
		A_0.Shape = dk;
		this.d.Add(dk);
		return dk;
	}

	// Token: 0x0600034D RID: 845 RVA: 0x000202A9 File Offset: 0x0001F2A9
	public dk a(ExcelComment A_0, dk A_1)
	{
		A_0.Shape = A_1;
		this.d.Add(A_1);
		return A_1;
	}

	// Token: 0x0600034E RID: 846 RVA: 0x000202C0 File Offset: 0x0001F2C0
	public IEnumerator d()
	{
		return this.d.GetEnumerator();
	}

	// Token: 0x0600034F RID: 847 RVA: 0x000202D0 File Offset: 0x0001F2D0
	private void a(bx A_0, ev A_1)
	{
		b4 b = new b4();
		b.a(8);
		byte[] array = A_1.b(b);
		array[0] = 15;
		int num = 0;
		d3 d;
		if (b.a().Count > 0)
		{
			int i = 0;
			int count = b.a().Count;
			while (i < count)
			{
				int num2 = (int)b.a()[i];
				ArrayList arrayList = (ArrayList)b.c()[i];
				int num3 = num2 - num;
				byte[] array2 = new byte[num3];
				Array.Copy(array, num, array2, 0, num3);
				new dl();
				if (num2 > 8224)
				{
					MemoryStream memoryStream = new MemoryStream();
					memoryStream.Write(BitConverter.GetBytes((ushort)num3), 0, 2);
					memoryStream.Write(array2, 0, array2.Length);
					memoryStream.Position = 0L;
					d = new d3(60, array2.Length + 2, new BinaryReader(memoryStream));
					memoryStream.Close();
				}
				else
				{
					d = new s();
					(d as s).a(array2);
				}
				num = num2;
				A_0.a(d);
				for (int j = 0; j < arrayList.Count; j++)
				{
					d3 a_ = (d3)arrayList[j];
					A_0.a(a_);
				}
				i++;
			}
			return;
		}
		d = new s();
		(d as s).a(array);
		A_0.a(d);
	}

	// Token: 0x06000350 RID: 848 RVA: 0x00020438 File Offset: 0x0001F438
	private void a(bx A_0)
	{
		for (int i = 0; i < this.c.Count; i++)
		{
			ba a_ = (ba)this.c[i];
			A_0.a(a_);
		}
	}

	// Token: 0x06000351 RID: 849 RVA: 0x00020478 File Offset: 0x0001F478
	private uint a(ev A_0, uint A_1)
	{
		foreach (object obj in this.d)
		{
			a8 a = (a8)obj;
			if (a is es)
			{
				a.a(A_0, A_1);
				A_1 = this.a();
			}
		}
		foreach (object obj2 in this.d)
		{
			a8 a2 = (a8)obj2;
			if (a2 is dk)
			{
				a2.a(A_0, A_1);
				A_1 = this.a();
			}
		}
		return A_1;
	}

	// Token: 0x06000352 RID: 850 RVA: 0x00020544 File Offset: 0x0001F544
	private uint a()
	{
		this.a += 1U;
		return this.a;
	}

	// Token: 0x06000353 RID: 851 RVA: 0x0002055A File Offset: 0x0001F55A
	internal void a(ba A_0)
	{
		this.c.Add(A_0);
	}

	// Token: 0x06000354 RID: 852 RVA: 0x00020569 File Offset: 0x0001F569
	internal void a(int A_0)
	{
		this.d.RemoveAt(A_0);
	}

	// Token: 0x06000355 RID: 853 RVA: 0x00020577 File Offset: 0x0001F577
	internal void a(a8 A_0)
	{
		this.d.Remove(A_0);
	}

	// Token: 0x06000356 RID: 854 RVA: 0x00020585 File Offset: 0x0001F585
	private static a2 a(ImageFormat A_0)
	{
		if (A_0 == ImageFormat.Wmf)
		{
			return a2.d;
		}
		if (A_0 == ImageFormat.Emf)
		{
			return a2.c;
		}
		return a2.g;
	}

	// Token: 0x0400026F RID: 623
	private uint a;

	// Token: 0x04000270 RID: 624
	private ExcelWorksheet b;

	// Token: 0x04000271 RID: 625
	private ArrayList c = new ArrayList();

	// Token: 0x04000272 RID: 626
	internal ArrayList d = new ArrayList();
}
