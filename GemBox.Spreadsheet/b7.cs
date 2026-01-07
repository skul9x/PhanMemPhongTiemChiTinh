using System;
using System.IO;

// Token: 0x0200008E RID: 142
internal class b7 : Stream
{
	// Token: 0x060004DF RID: 1247 RVA: 0x00026098 File Offset: 0x00025098
	public b7(Stream A_0, d9 A_1, am A_2, bool A_3, bool A_4)
	{
		this.e = 0;
		this.g = new byte[this.b];
		this.j = A_0;
		this.f = A_4;
		if (A_1 == d9.b)
		{
			this.a.a(A_3);
			this.i = false;
			return;
		}
		this.a.a(A_2, A_3);
		this.i = true;
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x00026136 File Offset: 0x00025136
	public virtual void a(byte A_0)
	{
		this.h[0] = A_0;
		this.Write(this.h, 0, 1);
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x00026150 File Offset: 0x00025150
	public virtual void a(byte[] A_0, int A_1, int A_2)
	{
		if (this.d == b7.a.c)
		{
			this.d = b7.a.a;
		}
		if (this.d != b7.a.a)
		{
			throw new bb("Cannot Write after Reading.");
		}
		if (A_2 == 0)
		{
			return;
		}
		this.a.a = A_0;
		this.a.b = A_1;
		this.a.c = A_2;
		for (;;)
		{
			this.a.e = this.g;
			this.a.f = 0;
			this.a.g = this.g.Length;
			int num = this.i ? this.a.b(this.e) : this.a.a(this.e);
			if (num != 0 && num != 1)
			{
				break;
			}
			this.j.Write(this.g, 0, this.g.Length - this.a.g);
			if (this.a.c <= 0 && this.a.g != 0)
			{
				return;
			}
		}
		throw new bb((this.i ? "de" : "in") + "flating: " + this.a.i);
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x00026284 File Offset: 0x00025284
	private void b()
	{
		if (this.d == b7.a.a)
		{
			for (;;)
			{
				this.a.e = this.g;
				this.a.f = 0;
				this.a.g = this.g.Length;
				int num = this.i ? this.a.b(4) : this.a.a(4);
				if (num != 1 && num != 0)
				{
					break;
				}
				if (this.g.Length - this.a.g > 0)
				{
					this.j.Write(this.g, 0, this.g.Length - this.a.g);
				}
				if (this.a.c <= 0 && this.a.g != 0)
				{
					goto Block_7;
				}
			}
			throw new bb((this.i ? "de" : "in") + "flating: " + this.a.i);
			Block_7:
			this.Flush();
		}
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x00026389 File Offset: 0x00025389
	private void a()
	{
		if (this.a == null)
		{
			return;
		}
		if (this.i)
		{
			this.a.a();
		}
		else
		{
			this.a.b();
		}
		this.a = null;
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x000263C0 File Offset: 0x000253C0
	public virtual void f()
	{
		try
		{
			this.b();
		}
		catch (IOException)
		{
		}
		finally
		{
			this.a();
			if (!this.f)
			{
				this.j.Close();
			}
			this.j = null;
		}
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x00026418 File Offset: 0x00025418
	public virtual void g()
	{
		this.j.Flush();
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x00026425 File Offset: 0x00025425
	public virtual long a(long A_0, SeekOrigin A_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x0002642C File Offset: 0x0002542C
	public virtual void a(long A_0)
	{
		this.j.SetLength(A_0);
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x0002643C File Offset: 0x0002543C
	public virtual int b(byte[] A_0, int A_1, int A_2)
	{
		if (this.d == b7.a.c)
		{
			this.d = b7.a.b;
			this.a.c = 0;
		}
		if (this.d != b7.a.b)
		{
			throw new bb("Cannot Read after Writing.");
		}
		if (!this.j.CanRead)
		{
			throw new bb("The stream is not readable.");
		}
		if (A_2 == 0)
		{
			return 0;
		}
		this.a.e = A_0;
		this.a.f = A_1;
		this.a.g = A_2;
		this.a.a = this.g;
		for (;;)
		{
			if (this.a.c == 0 && !this.k)
			{
				this.a.b = 0;
				this.a.c = c9.a(this.j, this.g, 0, this.g.Length);
				if (this.a.c == -1)
				{
					this.a.c = 0;
					this.k = true;
				}
			}
			int num = this.i ? this.a.b(this.e) : this.a.a(this.e);
			if (this.k && num == -5)
			{
				break;
			}
			if (num != 0 && num != 1)
			{
				goto Block_12;
			}
			if ((this.k || num == 1) && this.a.g == A_2)
			{
				return -1;
			}
			if (this.a.g != A_2 || num != 0)
			{
				goto IL_18B;
			}
		}
		return -1;
		Block_12:
		throw new bb((this.i ? "de" : "in") + "flating: " + this.a.i);
		IL_18B:
		return A_2 - this.a.g;
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x000265E1 File Offset: 0x000255E1
	public virtual bool i()
	{
		return this.j.CanRead;
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x000265EE File Offset: 0x000255EE
	public virtual bool e()
	{
		return this.j.CanSeek;
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x000265FB File Offset: 0x000255FB
	public virtual bool d()
	{
		return this.j.CanWrite;
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x00026608 File Offset: 0x00025608
	public virtual long h()
	{
		return this.j.Length;
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x00026615 File Offset: 0x00025615
	public virtual long c()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x0002661C File Offset: 0x0002561C
	public virtual void b(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x04000396 RID: 918
	protected internal ec a = new ec();

	// Token: 0x04000397 RID: 919
	protected internal readonly int b = 16384;

	// Token: 0x04000398 RID: 920
	protected internal readonly int c = 128;

	// Token: 0x04000399 RID: 921
	protected internal b7.a d = b7.a.c;

	// Token: 0x0400039A RID: 922
	protected internal int e;

	// Token: 0x0400039B RID: 923
	protected internal bool f;

	// Token: 0x0400039C RID: 924
	protected internal byte[] g;

	// Token: 0x0400039D RID: 925
	protected internal byte[] h = new byte[1];

	// Token: 0x0400039E RID: 926
	protected internal bool i;

	// Token: 0x0400039F RID: 927
	protected internal Stream j;

	// Token: 0x040003A0 RID: 928
	private bool k;

	// Token: 0x0200008F RID: 143
	internal enum a
	{
		// Token: 0x040003A2 RID: 930
		a,
		// Token: 0x040003A3 RID: 931
		b,
		// Token: 0x040003A4 RID: 932
		c
	}
}
