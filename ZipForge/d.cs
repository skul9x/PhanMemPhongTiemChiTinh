using System;
using System.IO;
using System.Text;

// Token: 0x0200006D RID: 109
internal class d : bm
{
	// Token: 0x06000481 RID: 1153 RVA: 0x00019ED0 File Offset: 0x00018ED0
	public override void a(j A_0, byte A_1)
	{
		this.b = true;
		this.d = A_0;
		this.c = A_1;
		if (A_0 == j.a)
		{
			this.g = new MemoryStream();
			this.g.Write(Encoding.ASCII.GetBytes("BZ"), 0, 2);
			this.f = new ai(this.g, (int)(A_1 * 100));
			return;
		}
		this.h = new MemoryStream();
	}

	// Token: 0x06000482 RID: 1154 RVA: 0x00019F40 File Offset: 0x00018F40
	public override bool a(uint A_0, long A_1, bool A_2, byte[] A_3, ref long A_4, ref byte[] A_5)
	{
		if (!this.b || this.d != j.a)
		{
			throw b2.a(41);
		}
		MemoryStream a_ = new MemoryStream(A_3, 0, (int)A_1);
		this.a(a_, this.f);
		if (A_2)
		{
			this.f.Close();
			A_5 = this.g.ToArray();
			A_4 = (long)A_5.Length;
		}
		else
		{
			A_5 = this.g.ToArray();
			this.g.SetLength(0L);
			A_4 = (long)A_5.Length;
		}
		return true;
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x00019FCC File Offset: 0x00018FCC
	public override bool a(int A_0, bool A_1, byte[] A_2, out long A_3)
	{
		A_3 = 0L;
		if (!this.b || this.d != j.b)
		{
			throw b2.a(41);
		}
		if (this.e == null)
		{
			this.h.Write(A_2, 2, A_0 - 2);
			this.h.Seek(0L, SeekOrigin.Begin);
			this.e = new bc(this.h);
		}
		else
		{
			byte[] array = new byte[this.h.Length - this.h.Position];
			this.h.Read(array, 0, (int)(this.h.Length - this.h.Position));
			this.h.Seek(0L, SeekOrigin.Begin);
			this.h.SetLength(0L);
			this.h.Write(array, 0, array.Length);
			this.h.Write(A_2, 0, A_0);
			this.h.Seek(0L, SeekOrigin.Begin);
		}
		byte[] array2;
		if (!A_1)
		{
			MemoryStream memoryStream = new MemoryStream();
			this.a(this.e, memoryStream, (int)this.e.Length);
			array2 = memoryStream.ToArray();
			A_3 = (long)array2.Length;
		}
		else
		{
			MemoryStream memoryStream2 = new MemoryStream();
			this.a(this.e, memoryStream2);
			array2 = memoryStream2.ToArray();
			A_3 = (long)array2.Length;
		}
		bool flag;
		base.a(array2, array2.Length, out flag);
		return true;
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x0001A121 File Offset: 0x00019121
	public override void a()
	{
		this.b = false;
		this.e = null;
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x0001A134 File Offset: 0x00019134
	private new void a(Stream A_0, Stream A_1)
	{
		int count;
		while ((count = A_0.Read(this.i, 0, 2048)) > 0)
		{
			A_1.Write(this.i, 0, count);
		}
	}

	// Token: 0x06000486 RID: 1158 RVA: 0x0001A168 File Offset: 0x00019168
	private new void a(Stream A_0, Stream A_1, int A_2)
	{
		byte[] buffer;
		if (A_2 > 2048)
		{
			buffer = new byte[A_2];
		}
		else
		{
			buffer = this.i;
		}
		A_0.Read(buffer, 0, A_2);
		A_1.Write(buffer, 0, A_2);
	}

	// Token: 0x04000371 RID: 881
	private new const int a = 2048;

	// Token: 0x04000372 RID: 882
	private bool b;

	// Token: 0x04000373 RID: 883
	private byte c;

	// Token: 0x04000374 RID: 884
	private j d;

	// Token: 0x04000375 RID: 885
	private bc e;

	// Token: 0x04000376 RID: 886
	private ai f;

	// Token: 0x04000377 RID: 887
	private MemoryStream g;

	// Token: 0x04000378 RID: 888
	private MemoryStream h;

	// Token: 0x04000379 RID: 889
	private byte[] i = new byte[2048];
}
