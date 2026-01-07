using System;

// Token: 0x02000006 RID: 6
internal sealed class ec
{
	// Token: 0x06000026 RID: 38 RVA: 0x00004C86 File Offset: 0x00003C86
	public int a(bool A_0)
	{
		return this.a(15, A_0);
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00004C91 File Offset: 0x00003C91
	public int a(int A_0, bool A_1)
	{
		if (this.j != null)
		{
			throw new bb("You may not call InitializeInflate() after calling InitializeDeflate().");
		}
		this.k = new d8(A_1);
		return this.k.b(this, A_0);
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00004CBF File Offset: 0x00003CBF
	public int a(int A_0)
	{
		if (this.k == null)
		{
			throw new bb("No Inflate State!");
		}
		return this.k.a(this, A_0);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00004CE4 File Offset: 0x00003CE4
	public int b()
	{
		if (this.k == null)
		{
			throw new bb("No Inflate State!");
		}
		int result = this.k.b(this);
		this.k = null;
		return result;
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00004D19 File Offset: 0x00003D19
	public int a(am A_0, bool A_1)
	{
		return this.a(A_0, 15, A_1);
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00004D25 File Offset: 0x00003D25
	public int a(am A_0, int A_1, bool A_2)
	{
		if (this.k != null)
		{
			throw new bb("You may not call InitializeDeflate() after calling InitializeInflate().");
		}
		this.j = new db();
		this.j.a(A_2);
		return this.j.a(this, A_0, A_1);
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00004D5F File Offset: 0x00003D5F
	public int b(int A_0)
	{
		if (this.j == null)
		{
			throw new bb("No Deflate State!");
		}
		return this.j.a(this, A_0);
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00004D84 File Offset: 0x00003D84
	public int a()
	{
		if (this.j == null)
		{
			throw new bb("No Deflate State!");
		}
		int result = this.j.e();
		this.j = null;
		return result;
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00004DB8 File Offset: 0x00003DB8
	internal void c()
	{
		int ap = this.j.ap;
		if (ap > this.g)
		{
			ap = this.g;
		}
		if (ap == 0)
		{
			return;
		}
		if (this.j.an.Length <= this.j.ao || this.e.Length <= this.f || this.j.an.Length < this.j.ao + ap || this.e.Length < this.f + ap)
		{
			throw new bb(string.Format("Invalid State. (pending.Length={0}, pendingCount={1})", this.j.an.Length, this.j.ap));
		}
		Array.Copy(this.j.an, this.j.ao, this.e, this.f, ap);
		this.f += ap;
		this.j.ao += ap;
		this.h += (long)ap;
		this.g -= ap;
		this.j.ap -= ap;
		if (this.j.ap == 0)
		{
			this.j.ao = 0;
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00004F04 File Offset: 0x00003F04
	internal int a(byte[] A_0, int A_1, int A_2)
	{
		int num = this.c;
		if (num > A_2)
		{
			num = A_2;
		}
		if (num == 0)
		{
			return 0;
		}
		this.c -= num;
		if (this.j.k())
		{
			this.l = m.a(this.l, this.a, this.b, num);
		}
		Array.Copy(this.a, this.b, A_0, A_1, num);
		this.b += num;
		this.d += (long)num;
		return num;
	}

	// Token: 0x0400000D RID: 13
	public byte[] a;

	// Token: 0x0400000E RID: 14
	public int b;

	// Token: 0x0400000F RID: 15
	public int c;

	// Token: 0x04000010 RID: 16
	public long d;

	// Token: 0x04000011 RID: 17
	public byte[] e;

	// Token: 0x04000012 RID: 18
	public int f;

	// Token: 0x04000013 RID: 19
	public int g;

	// Token: 0x04000014 RID: 20
	public long h;

	// Token: 0x04000015 RID: 21
	public string i;

	// Token: 0x04000016 RID: 22
	internal db j;

	// Token: 0x04000017 RID: 23
	internal d8 k;

	// Token: 0x04000018 RID: 24
	internal long l;
}
