using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

// Token: 0x0200001E RID: 30
[DefaultMember("Item")]
internal class an : IEnumerable<p>, IDisposable
{
	// Token: 0x060000E3 RID: 227 RVA: 0x00006ABE File Offset: 0x00005ABE
	public string k()
	{
		return this.k;
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00006AC6 File Offset: 0x00005AC6
	[CompilerGenerated]
	public am ac()
	{
		return this.aa;
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00006ACE File Offset: 0x00005ACE
	[CompilerGenerated]
	public void a(am A_0)
	{
		this.aa = A_0;
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00006AD7 File Offset: 0x00005AD7
	public string n()
	{
		return this.l;
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00006ADF File Offset: 0x00005ADF
	public void a(string A_0)
	{
		this.l = A_0;
		this.o = true;
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00006AEF File Offset: 0x00005AEF
	private bool j()
	{
		return this.f != null;
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00006AFD File Offset: 0x00005AFD
	public bool ab()
	{
		return false;
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00006B00 File Offset: 0x00005B00
	public ca y()
	{
		return this.z;
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00006B08 File Offset: 0x00005B08
	public Encoding p()
	{
		return this.y;
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00006B10 File Offset: 0x00005B10
	public void a(Encoding A_0)
	{
		this.y = A_0;
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00006B19 File Offset: 0x00005B19
	public TextWriter m()
	{
		return this.f;
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00006B21 File Offset: 0x00005B21
	public bool w()
	{
		return false;
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00006B24 File Offset: 0x00005B24
	public string r()
	{
		if (this.p == null)
		{
			this.p = Path.GetTempPath();
			if (this.p == null)
			{
				this.p = ".";
			}
		}
		return this.p;
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00006B52 File Offset: 0x00005B52
	[CompilerGenerated]
	public b8 l()
	{
		return this.ab;
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00006B5A File Offset: 0x00005B5A
	[CompilerGenerated]
	public void a(b8 A_0)
	{
		this.ab = A_0;
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00006B63 File Offset: 0x00005B63
	[CompilerGenerated]
	public bg u()
	{
		return this.ac;
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00006B6B File Offset: 0x00005B6B
	[CompilerGenerated]
	public void a(bg A_0)
	{
		this.ac = A_0;
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00006B74 File Offset: 0x00005B74
	[CompilerGenerated]
	public e aa()
	{
		return this.ad;
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00006B7C File Offset: 0x00005B7C
	[CompilerGenerated]
	public void a(e A_0)
	{
		this.ad = A_0;
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00006B88 File Offset: 0x00005B88
	internal Stream s()
	{
		if (this.g == null && this.k != null)
		{
			try
			{
				this.g = File.OpenRead(this.k);
				this.q = true;
			}
			catch (IOException a_)
			{
				throw new ey("Error opening the file", a_);
			}
		}
		return this.g;
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00006BE4 File Offset: 0x00005BE4
	internal void o()
	{
		if (this.u)
		{
			an an = new an();
			an.k = this.k;
			an.a(this.p());
			an.e(an);
			using (IEnumerator<p> enumerator = an.q())
			{
				while (enumerator.MoveNext())
				{
					p p = enumerator.Current;
					using (IEnumerator<p> enumerator2 = this.q())
					{
						while (enumerator2.MoveNext())
						{
							p p2 = enumerator2.Current;
							if (p.ae() == p2.ae())
							{
								p2.b(p);
							}
						}
					}
				}
			}
			this.u = false;
		}
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00006CAC File Offset: 0x00005CAC
	public an()
	{
		this.a(null, null);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00006CE8 File Offset: 0x00005CE8
	private void a(string A_0, TextWriter A_1)
	{
		this.k = A_0;
		this.f = A_1;
		this.o = true;
		this.a(am.i);
		if (File.Exists(this.k))
		{
			an.e(this);
			this.m = true;
			return;
		}
		this.j = new List<p>();
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00006D38 File Offset: 0x00005D38
	public p a(string A_0, string A_1, Stream A_2)
	{
		string a_ = global::p.a(A_0, A_1);
		p p = global::p.a(A_0, a_, A_2);
		p.a(this.w());
		p.a(this.u());
		p.a(this.aa());
		p.a(this.p());
		p.an = fq.d;
		p.ae = this;
		p.b(this.l());
		p.e(null);
		if (this.j())
		{
			this.m().WriteLine("adding {0}...", A_0);
		}
		this.a(p);
		this.j.Add(p);
		this.o = true;
		return p;
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00006DDC File Offset: 0x00005DDC
	private void a(p A_0)
	{
		foreach (p p in this.j)
		{
			if (ak.b(A_0.ae()) == p.ae())
			{
				throw new ArgumentException(string.Format("The entry '{0}' already exists in the zip archive.", A_0.ae()));
			}
		}
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00006E58 File Offset: 0x00005E58
	public void t()
	{
		try
		{
			bool flag = false;
			this.s = false;
			this.f();
			if (this.a() == null)
			{
				throw new dq("You haven't specified where to save the zip.");
			}
			if (this.o)
			{
				if (this.j())
				{
					this.m().WriteLine("Saving....");
				}
				if (this.j.Count >= 65535 && this.z == ca.a)
				{
					throw new ey("The number of entries is 0xFFFF or greater. Consider setting the UseZip64WhenSaving property on the ZipFile instance.");
				}
				int num = 0;
				foreach (p p in this.j)
				{
					this.a(num, p, true);
					p.h(this.a());
					p.ae = this;
					num++;
					this.a(num, p, false);
					if (this.s)
					{
						break;
					}
					flag |= p.r().Value;
				}
				if (!this.s)
				{
					this.e(this.a());
					this.a(e7.j);
					this.o = false;
					flag |= this.v;
					this.w = new bool?(flag);
					if (this.n != null && this.k != null)
					{
						this.a().Close();
						this.a().Dispose();
						this.a(null);
						if (this.s)
						{
							return;
						}
						if (this.m && this.g != null)
						{
							this.g.Close();
							this.g = null;
						}
						if (this.m)
						{
							File.Delete(this.k);
							this.a(e7.k);
							File.Move(this.n, this.k);
							this.a(e7.l);
						}
						else
						{
							File.Move(this.n, this.k);
						}
						this.m = true;
					}
					this.e();
					this.u = true;
				}
			}
		}
		finally
		{
			this.h();
		}
	}

	// Token: 0x060000FD RID: 253 RVA: 0x0000707C File Offset: 0x0000607C
	private void i()
	{
		try
		{
			if (File.Exists(this.n))
			{
				File.Delete(this.n);
			}
		}
		catch (Exception ex)
		{
			this.m().WriteLine("ZipFile::Save: could not delete temp file: {0}.", ex.Message);
		}
	}

	// Token: 0x060000FE RID: 254 RVA: 0x000070CC File Offset: 0x000060CC
	private void h()
	{
		if (this.n != null && this.k != null)
		{
			if (this.h != null)
			{
				try
				{
					this.h.Close();
				}
				catch
				{
				}
				try
				{
					this.h.Dispose();
				}
				catch
				{
				}
			}
			this.h = null;
			this.i();
		}
	}

	// Token: 0x060000FF RID: 255 RVA: 0x0000713C File Offset: 0x0000613C
	public void f(Stream A_0)
	{
		if (!A_0.CanWrite)
		{
			throw new ArgumentException("The outputStream must be a writable stream.");
		}
		this.k = null;
		this.h = new c3(A_0);
		this.o = true;
		this.m = false;
		this.t();
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00007178 File Offset: 0x00006178
	private void e(Stream A_0)
	{
		c3 c = A_0 as c3;
		long num = (c != null) ? c.d() : A_0.Position;
		foreach (p p in this.j)
		{
			p.i(A_0);
		}
		long num2 = (c != null) ? c.d() : A_0.Position;
		long num3 = num2 - num;
		this.v = (this.z == ca.d || this.j.Count >= 65535 || num3 > (long)((ulong)-1) || num > (long)((ulong)-1));
		if (this.v)
		{
			if (this.z == ca.a)
			{
				throw new ey("The archive requires a ZIP64 Central Directory. Consider setting the UseZip64WhenSaving property.");
			}
			this.b(A_0, num, num2);
		}
		this.a(A_0, num, num2);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00007258 File Offset: 0x00006258
	private void b(Stream A_0, long A_1, long A_2)
	{
		int num = 76;
		byte[] array = new byte[num];
		int num2 = 0;
		array[num2++] = 80;
		array[num2++] = 75;
		array[num2++] = 6;
		array[num2++] = 6;
		long value = 44L;
		Array.Copy(BitConverter.GetBytes(value), 0, array, num2, 8);
		num2 += 8;
		array[num2++] = 45;
		array[num2++] = 0;
		array[num2++] = 45;
		array[num2++] = 0;
		for (int i = 0; i < 8; i++)
		{
			array[num2++] = 0;
		}
		long value2 = (long)this.j.Count;
		Array.Copy(BitConverter.GetBytes(value2), 0, array, num2, 8);
		num2 += 8;
		Array.Copy(BitConverter.GetBytes(value2), 0, array, num2, 8);
		num2 += 8;
		long value3 = A_2 - A_1;
		Array.Copy(BitConverter.GetBytes(value3), 0, array, num2, 8);
		num2 += 8;
		Array.Copy(BitConverter.GetBytes(A_1), 0, array, num2, 8);
		num2 += 8;
		array[num2++] = 80;
		array[num2++] = 75;
		array[num2++] = 6;
		array[num2++] = 7;
		array[num2++] = 0;
		array[num2++] = 0;
		array[num2++] = 0;
		array[num2++] = 0;
		Array.Copy(BitConverter.GetBytes(A_2), 0, array, num2, 8);
		num2 += 8;
		array[num2++] = 1;
		array[num2++] = 0;
		array[num2++] = 0;
		array[num2++] = 0;
		A_0.Write(array, 0, num2);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x000073C4 File Offset: 0x000063C4
	private void a(Stream A_0, long A_1, long A_2)
	{
		int num = 24;
		byte[] array = null;
		short num2 = 0;
		if (this.n() != null && this.n().Length != 0)
		{
			array = this.p().GetBytes(this.n());
			num2 = (short)array.Length;
		}
		num += (int)num2;
		byte[] array2 = new byte[num];
		int num3 = 0;
		array2[num3++] = 80;
		array2[num3++] = 75;
		array2[num3++] = 5;
		array2[num3++] = 6;
		array2[num3++] = 0;
		array2[num3++] = 0;
		array2[num3++] = 0;
		array2[num3++] = 0;
		if (this.j.Count >= 65535 || this.z == ca.d)
		{
			for (int i = 0; i < 4; i++)
			{
				array2[num3++] = byte.MaxValue;
			}
		}
		else
		{
			array2[num3++] = (byte)(this.j.Count & 255);
			array2[num3++] = (byte)((this.j.Count & 65280) >> 8);
			array2[num3++] = (byte)(this.j.Count & 255);
			array2[num3++] = (byte)((this.j.Count & 65280) >> 8);
		}
		long num4 = A_2 - A_1;
		if (num4 >= (long)((ulong)-1) || A_1 >= (long)((ulong)-1))
		{
			for (int i = 0; i < 8; i++)
			{
				array2[num3++] = byte.MaxValue;
			}
		}
		else
		{
			array2[num3++] = (byte)(num4 & 255L);
			array2[num3++] = (byte)((num4 & 65280L) >> 8);
			array2[num3++] = (byte)((num4 & 16711680L) >> 16);
			array2[num3++] = (byte)((num4 & (long)((ulong)-16777216)) >> 24);
			array2[num3++] = (byte)(A_1 & 255L);
			array2[num3++] = (byte)((A_1 & 65280L) >> 8);
			array2[num3++] = (byte)((A_1 & 16711680L) >> 16);
			array2[num3++] = (byte)((A_1 & (long)((ulong)-16777216)) >> 24);
		}
		if (this.n() == null || this.n().Length == 0)
		{
			array2[num3++] = 0;
			array2[num3++] = 0;
		}
		else
		{
			if ((int)num2 + num3 + 2 > array2.Length)
			{
				num2 = (short)(array2.Length - num3 - 2);
			}
			array2[num3++] = (byte)(num2 & 255);
			array2[num3++] = (byte)(((int)num2 & 65280) >> 8);
			if (num2 != 0)
			{
				int i = 0;
				while (i < (int)num2 && num3 + i < array2.Length)
				{
					array2[num3 + i] = array[i];
					i++;
				}
				num3 += i;
			}
		}
		A_0.Write(array2, 0, num3);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00007695 File Offset: 0x00006695
	private string g()
	{
		if (this.k == null)
		{
			return "(stream)";
		}
		return this.k;
	}

	// Token: 0x06000104 RID: 260 RVA: 0x000076AC File Offset: 0x000066AC
	public void b(EventHandler<b9> A_0)
	{
		EventHandler<b9> eventHandler = this.b;
		EventHandler<b9> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<b9> value = (EventHandler<b9>)Delegate.Combine(eventHandler2, A_0);
			eventHandler = Interlocked.CompareExchange<EventHandler<b9>>(ref this.b, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x000076E4 File Offset: 0x000066E4
	public void a(EventHandler<b9> A_0)
	{
		EventHandler<b9> eventHandler = this.b;
		EventHandler<b9> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<b9> value = (EventHandler<b9>)Delegate.Remove(eventHandler2, A_0);
			eventHandler = Interlocked.CompareExchange<EventHandler<b9>>(ref this.b, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x0000771C File Offset: 0x0000671C
	internal bool b(p A_0, long A_1, long A_2)
	{
		if (this.b != null)
		{
			lock (this.r)
			{
				b9 b = b9.a(this.g(), A_0, A_1, A_2);
				this.b(this, b);
				if (b.a())
				{
					this.s = true;
				}
			}
		}
		return this.s;
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00007788 File Offset: 0x00006788
	private void a(int A_0, p A_1, bool A_2)
	{
		if (this.b != null)
		{
			lock (this.r)
			{
				b9 b = new b9(this.g(), A_2, this.j.Count, A_0, A_1);
				this.b(this, b);
				if (b.a())
				{
					this.s = true;
				}
			}
		}
	}

	// Token: 0x06000108 RID: 264 RVA: 0x000077FC File Offset: 0x000067FC
	private void a(e7 A_0)
	{
		if (this.b != null)
		{
			lock (this.r)
			{
				b9 b = new b9(this.g(), A_0);
				this.b(this, b);
				if (b.a())
				{
					this.s = true;
				}
			}
		}
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00007860 File Offset: 0x00006860
	private void f()
	{
		if (this.b != null)
		{
			lock (this.r)
			{
				b9 b = b9.b(this.g());
				this.b(this, b);
			}
		}
	}

	// Token: 0x0600010A RID: 266 RVA: 0x000078B4 File Offset: 0x000068B4
	private void e()
	{
		if (this.b != null)
		{
			lock (this.r)
			{
				b9 b = b9.a(this.g());
				this.b(this, b);
			}
		}
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00007908 File Offset: 0x00006908
	public void a(EventHandler<h> A_0)
	{
		EventHandler<h> eventHandler = this.c;
		EventHandler<h> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<h> value = (EventHandler<h>)Delegate.Combine(eventHandler2, A_0);
			eventHandler = Interlocked.CompareExchange<EventHandler<h>>(ref this.c, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00007940 File Offset: 0x00006940
	public void b(EventHandler<h> A_0)
	{
		EventHandler<h> eventHandler = this.c;
		EventHandler<h> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<h> value = (EventHandler<h>)Delegate.Remove(eventHandler2, A_0);
			eventHandler = Interlocked.CompareExchange<EventHandler<h>>(ref this.c, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00007978 File Offset: 0x00006978
	private void d()
	{
		if (this.c != null)
		{
			lock (this.r)
			{
				h h = global::h.b(this.g());
				this.c(this, h);
			}
		}
	}

	// Token: 0x0600010E RID: 270 RVA: 0x000079CC File Offset: 0x000069CC
	private void c()
	{
		if (this.c != null)
		{
			lock (this.r)
			{
				h h = global::h.a(this.g());
				this.c(this, h);
			}
		}
	}

	// Token: 0x0600010F RID: 271 RVA: 0x00007A20 File Offset: 0x00006A20
	internal void b(p A_0)
	{
		if (this.c != null)
		{
			lock (this.r)
			{
				h h = global::h.a(this.g(), A_0, this.s().Position, this.b());
				this.c(this, h);
			}
		}
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00007A88 File Offset: 0x00006A88
	internal void a(bool A_0, p A_1)
	{
		if (this.c != null)
		{
			lock (this.r)
			{
				h h = A_0 ? global::h.a(this.g(), this.j.Count) : global::h.a(this.g(), A_1, this.j.Count);
				this.c(this, h);
			}
		}
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00007B04 File Offset: 0x00006B04
	private long b()
	{
		if (this.d == -99L)
		{
			if (this.q)
			{
				FileInfo fileInfo = new FileInfo(this.k);
				this.d = fileInfo.Length;
			}
			else
			{
				this.d = -1L;
			}
		}
		return this.d;
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00007B4C File Offset: 0x00006B4C
	public void a(EventHandler<ei> A_0)
	{
		EventHandler<ei> eventHandler = this.e;
		EventHandler<ei> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<ei> value = (EventHandler<ei>)Delegate.Combine(eventHandler2, A_0);
			eventHandler = Interlocked.CompareExchange<EventHandler<ei>>(ref this.e, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00007B84 File Offset: 0x00006B84
	public void b(EventHandler<ei> A_0)
	{
		EventHandler<ei> eventHandler = this.e;
		EventHandler<ei> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<ei> value = (EventHandler<ei>)Delegate.Remove(eventHandler2, A_0);
			eventHandler = Interlocked.CompareExchange<EventHandler<ei>>(ref this.e, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00007BBC File Offset: 0x00006BBC
	internal bool a(p A_0, long A_1, long A_2)
	{
		if (this.e != null)
		{
			lock (this.r)
			{
				ei ei = ei.a(this.g(), A_0, A_1, A_2);
				this.e(this, ei);
				if (ei.a())
				{
					this.t = true;
				}
			}
		}
		return this.t;
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00007C28 File Offset: 0x00006C28
	internal bool a(p A_0, string A_1, bool A_2, bool A_3)
	{
		if (this.e != null)
		{
			lock (this.r)
			{
				ei ei = A_2 ? ei.b(this.g(), A_0, A_1, A_3) : ei.a(this.g(), A_0, A_1, A_3);
				this.e(this, ei);
				if (ei.a())
				{
					this.t = true;
				}
			}
		}
		return this.t;
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00007CAC File Offset: 0x00006CAC
	public static an d(Stream A_0)
	{
		return an.a(A_0, null, an.a);
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00007CBA File Offset: 0x00006CBA
	public static an a(Stream A_0, TextWriter A_1, Encoding A_2)
	{
		return an.a(A_0, A_1, A_2, null);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00007CC8 File Offset: 0x00006CC8
	public static an a(Stream A_0, TextWriter A_1, Encoding A_2, EventHandler<h> A_3)
	{
		if (A_0 == null)
		{
			throw new ey("Cannot read.", new ArgumentException("The stream must be non-null", "zipStream"));
		}
		an an = new an();
		an.y = A_2;
		if (A_3 != null)
		{
			an.a(A_3);
		}
		an.f = A_1;
		an.g = A_0;
		an.q = false;
		an.e(an);
		return an;
	}

	// Token: 0x06000119 RID: 281 RVA: 0x00007D28 File Offset: 0x00006D28
	private static void e(an A_0)
	{
		Stream stream = A_0.s();
		try
		{
			if (!stream.CanSeek)
			{
				an.c(A_0);
				return;
			}
			long position = stream.Position;
			uint num = an.b(stream);
			if (num == 101010256U)
			{
				return;
			}
			int num2 = 0;
			bool flag = false;
			long num3 = stream.Length - 64L;
			long num4 = Math.Max(stream.Length - 16384L, 10L);
			do
			{
				stream.Seek(num3, SeekOrigin.Begin);
				long num5 = ak.a(stream, 101010256);
				if (num5 != -1L)
				{
					flag = true;
				}
				else
				{
					num2++;
					num3 -= (long)(32 * (num2 + 1) * num2);
					if (num3 < 0L)
					{
						num3 = 0L;
					}
				}
			}
			while (!flag && num3 > num4);
			if (flag)
			{
				byte[] array = new byte[16];
				A_0.s().Read(array, 0, array.Length);
				int num6 = 12;
				uint num7 = (uint)array[num6++] + (uint)array[num6++] * 256U + (uint)array[num6++] * 256U * 256U + (uint)array[num6++] * 256U * 256U * 256U;
				if (num7 == 4294967295U)
				{
					an.c(stream);
				}
				else
				{
					stream.Seek((long)((ulong)num7), SeekOrigin.Begin);
				}
				an.d(A_0);
			}
			else
			{
				stream.Seek(position, SeekOrigin.Begin);
				an.c(A_0);
			}
		}
		catch
		{
			if (A_0.q && A_0.g != null)
			{
				A_0.g.Close();
				A_0.g.Dispose();
				A_0.g = null;
			}
			throw;
		}
		A_0.o = false;
	}

	// Token: 0x0600011A RID: 282 RVA: 0x00007ED8 File Offset: 0x00006ED8
	private static void c(Stream A_0)
	{
		byte[] array = new byte[16];
		A_0.Seek(-40L, SeekOrigin.Current);
		A_0.Read(array, 0, 16);
		long offset = BitConverter.ToInt64(array, 8);
		A_0.Seek(offset, SeekOrigin.Begin);
		uint num = (uint)ak.a(A_0);
		if (num != 101075792U)
		{
			throw new dx(string.Format("  ZipFile::Read(): Bad signature (0x{0:X8}) looking for ZIP64 EoCD Record at position 0x{1:X8}", num, A_0.Position));
		}
		A_0.Read(array, 0, 8);
		long num2 = BitConverter.ToInt64(array, 0);
		array = new byte[num2];
		A_0.Read(array, 0, array.Length);
		offset = BitConverter.ToInt64(array, 36);
		A_0.Seek(offset, SeekOrigin.Begin);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00007F7C File Offset: 0x00006F7C
	private static uint b(Stream A_0)
	{
		uint num = (uint)ak.a(A_0);
		if (num != 808471376U && num != 67324752U && num != 101010256U && (num & 65535U) != 23117U)
		{
			throw new dx(string.Format("  ZipFile::Read(): Bad signature (0x{0:X8}) at start of file at position 0x{1:X8}", num, A_0.Position));
		}
		return num;
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00007FD8 File Offset: 0x00006FD8
	private static void d(an A_0)
	{
		A_0.j = new List<p>();
		p p;
		while ((p = global::p.a(A_0.s(), A_0.p())) != null)
		{
			p.m();
			p.ae = A_0;
			p.an = fq.c;
			p.aq = A_0.s();
			A_0.a(true, null);
			if (A_0.j())
			{
				A_0.m().WriteLine("  {0}", p.ae());
			}
			A_0.j.Add(p);
		}
		an.b(A_0);
		if (A_0.j() && !string.IsNullOrEmpty(A_0.n()))
		{
			A_0.m().WriteLine("Zip file Comment: {0}", A_0.n());
		}
		A_0.c();
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00008090 File Offset: 0x00007090
	private static void c(an A_0)
	{
		A_0.d();
		A_0.j = new List<p>();
		if (A_0.j())
		{
			if (A_0.k() == null)
			{
				A_0.m().WriteLine("Reading zip from stream...");
			}
			else
			{
				A_0.m().WriteLine("Reading zip {0}...", A_0.k());
			}
		}
		bool a_ = true;
		p p;
		while ((p = global::p.a(A_0, a_)) != null)
		{
			if (A_0.j())
			{
				A_0.m().WriteLine("  {0}", p.ae());
			}
			A_0.j.Add(p);
			a_ = false;
		}
		p p2;
		while ((p2 = global::p.a(A_0.s(), A_0.p())) != null)
		{
			foreach (p p3 in A_0.j)
			{
				if (p3.ae() == p2.ae())
				{
					p3.o = p2.o();
					if (p2.x())
					{
						p3.ab();
						break;
					}
					break;
				}
			}
		}
		an.b(A_0);
		if (A_0.j() && !string.IsNullOrEmpty(A_0.n()))
		{
			A_0.m().WriteLine("Zip file Comment: {0}", A_0.n());
		}
		A_0.c();
	}

	// Token: 0x0600011E RID: 286 RVA: 0x000081E0 File Offset: 0x000071E0
	private static void b(an A_0)
	{
		Stream stream = A_0.s();
		int num = ak.b(stream);
		byte[] array;
		if ((long)num == 101075792L)
		{
			array = new byte[52];
			stream.Read(array, 0, array.Length);
			long num2 = BitConverter.ToInt64(array, 0);
			if (num2 < 44L)
			{
				throw new ey("Bad DataSize in the ZIP64 Central Directory.");
			}
			int num3 = 8;
			num3 += 2;
			num3 += 2;
			num3 += 4;
			num3 += 4;
			num3 += 8;
			num3 += 8;
			num3 += 8;
			num3 += 8;
			array = new byte[num2 - 44L];
			stream.Read(array, 0, array.Length);
			num = ak.b(stream);
			if ((long)num != 117853008L)
			{
				throw new ey("Inconsistent metadata in the ZIP64 Central Directory.");
			}
			array = new byte[16];
			stream.Read(array, 0, array.Length);
			num = ak.b(stream);
		}
		if ((long)num != 101010256L)
		{
			stream.Seek(-4L, SeekOrigin.Current);
			throw new dx(string.Format("  ZipFile::Read(): Bad signature ({0:X8}) at position 0x{1:X8}", num, stream.Position));
		}
		array = new byte[16];
		A_0.s().Read(array, 0, array.Length);
		an.a(A_0);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00008304 File Offset: 0x00007304
	private static void a(an A_0)
	{
		byte[] array = new byte[2];
		A_0.s().Read(array, 0, array.Length);
		short num = (short)((int)array[0] + (int)array[1] * 256);
		if (num > 0)
		{
			array = new byte[(int)num];
			A_0.s().Read(array, 0, array.Length);
			string @string = an.a.GetString(array, 0, array.Length);
			byte[] bytes = an.a.GetBytes(@string);
			if (an.a(array, bytes))
			{
				A_0.a(@string);
				return;
			}
			Encoding encoding = (A_0.y.CodePage == 437) ? Encoding.UTF8 : A_0.y;
			A_0.a(encoding.GetString(array, 0, array.Length));
		}
	}

	// Token: 0x06000120 RID: 288 RVA: 0x000083B4 File Offset: 0x000073B4
	private static bool a(byte[] A_0, byte[] A_1)
	{
		if (A_0.Length != A_1.Length)
		{
			return false;
		}
		for (int i = 0; i < A_0.Length; i++)
		{
			if (A_0[i] != A_1[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000121 RID: 289 RVA: 0x000083E4 File Offset: 0x000073E4
	public IEnumerator<p> q()
	{
		an.a a = new an.a(0);
		a.c = this;
		return a;
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00008400 File Offset: 0x00007400
	IEnumerator IEnumerable.v()
	{
		return this.q();
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00008408 File Offset: 0x00007408
	public p b(string A_0)
	{
		foreach (p p in this.j)
		{
			if (this.ab())
			{
				if (p.ae() == A_0)
				{
					return p;
				}
				if (A_0.Replace("\\", "/") == p.ae())
				{
					return p;
				}
				if (p.ae().Replace("\\", "/") == A_0)
				{
					return p;
				}
				if (p.ae().EndsWith("/"))
				{
					string text = p.ae().Trim("/".ToCharArray());
					if (text == A_0)
					{
						return p;
					}
					if (A_0.Replace("\\", "/") == text)
					{
						return p;
					}
					if (text.Replace("\\", "/") == A_0)
					{
						return p;
					}
				}
			}
			else
			{
				if (string.Compare(p.ae(), A_0, StringComparison.CurrentCultureIgnoreCase) == 0)
				{
					return p;
				}
				if (string.Compare(A_0.Replace("\\", "/"), p.ae(), StringComparison.CurrentCultureIgnoreCase) == 0)
				{
					return p;
				}
				if (string.Compare(p.ae().Replace("\\", "/"), A_0, StringComparison.CurrentCultureIgnoreCase) == 0)
				{
					return p;
				}
				if (p.ae().EndsWith("/"))
				{
					string text2 = p.ae().Trim("/".ToCharArray());
					if (string.Compare(text2, A_0, StringComparison.CurrentCultureIgnoreCase) == 0)
					{
						return p;
					}
					if (string.Compare(A_0.Replace("\\", "/"), text2, StringComparison.CurrentCultureIgnoreCase) == 0)
					{
						return p;
					}
					if (string.Compare(text2.Replace("\\", "/"), A_0, StringComparison.CurrentCultureIgnoreCase) == 0)
					{
						return p;
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00008620 File Offset: 0x00007620
	protected virtual void x()
	{
		try
		{
			this.a(false);
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00008650 File Offset: 0x00007650
	public void z()
	{
		this.a(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00008660 File Offset: 0x00007660
	protected virtual void a(bool A_0)
	{
		if (!this.i)
		{
			if (A_0)
			{
				if (this.q && this.g != null)
				{
					this.g.Dispose();
					this.g = null;
				}
				if (this.n != null && this.k != null && this.h != null)
				{
					this.h.Dispose();
					this.h = null;
				}
			}
			this.i = true;
		}
	}

	// Token: 0x06000127 RID: 295 RVA: 0x000086CC File Offset: 0x000076CC
	private Stream a()
	{
		if (this.h == null && this.k != null)
		{
			this.n = ((this.r() != ".") ? Path.Combine(this.r(), ak.a()) : ak.a());
			this.h = new FileStream(this.n, FileMode.CreateNew);
		}
		return this.h;
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00008730 File Offset: 0x00007730
	private void a(Stream A_0)
	{
		if (A_0 != null)
		{
			throw new ey("Whoa!", new ArgumentException("Cannot set the stream to a non-null value.", "value"));
		}
		this.h = null;
	}

	// Token: 0x04000097 RID: 151
	public static readonly Encoding a = Encoding.GetEncoding("IBM437");

	// Token: 0x04000098 RID: 152
	private EventHandler<b9> b;

	// Token: 0x04000099 RID: 153
	private EventHandler<h> c;

	// Token: 0x0400009A RID: 154
	private long d = -99L;

	// Token: 0x0400009B RID: 155
	private EventHandler<ei> e;

	// Token: 0x0400009C RID: 156
	private TextWriter f;

	// Token: 0x0400009D RID: 157
	private Stream g;

	// Token: 0x0400009E RID: 158
	private Stream h;

	// Token: 0x0400009F RID: 159
	private bool i;

	// Token: 0x040000A0 RID: 160
	private List<p> j;

	// Token: 0x040000A1 RID: 161
	private string k;

	// Token: 0x040000A2 RID: 162
	private string l;

	// Token: 0x040000A3 RID: 163
	private bool m;

	// Token: 0x040000A4 RID: 164
	private string n;

	// Token: 0x040000A5 RID: 165
	private bool o;

	// Token: 0x040000A6 RID: 166
	private string p;

	// Token: 0x040000A7 RID: 167
	private bool q = true;

	// Token: 0x040000A8 RID: 168
	private object r = new object();

	// Token: 0x040000A9 RID: 169
	private bool s;

	// Token: 0x040000AA RID: 170
	private bool t;

	// Token: 0x040000AB RID: 171
	private bool u;

	// Token: 0x040000AC RID: 172
	private bool v;

	// Token: 0x040000AD RID: 173
	private bool? w;

	// Token: 0x040000AE RID: 174
	internal bool x;

	// Token: 0x040000AF RID: 175
	private Encoding y = Encoding.GetEncoding("IBM437");

	// Token: 0x040000B0 RID: 176
	internal ca z;

	// Token: 0x040000B1 RID: 177
	[CompilerGenerated]
	private am aa;

	// Token: 0x040000B2 RID: 178
	[CompilerGenerated]
	private b8 ab;

	// Token: 0x040000B3 RID: 179
	[CompilerGenerated]
	private bg ac;

	// Token: 0x040000B4 RID: 180
	[CompilerGenerated]
	private e ad;

	// Token: 0x02000020 RID: 32
	[CompilerGenerated]
	private sealed class a : IEnumerator<p>
	{
		// Token: 0x06000172 RID: 370 RVA: 0x0000C138 File Offset: 0x0000B138
		bool IEnumerator.e()
		{
			bool result;
			try
			{
				switch (this.b)
				{
				case 0:
					this.b = -1;
					this.e = this.c.j.GetEnumerator();
					this.b = 1;
					break;
				case 1:
					goto IL_83;
				case 2:
					this.b = 1;
					break;
				default:
					goto IL_83;
				}
				if (this.e.MoveNext())
				{
					this.d = this.e.Current;
					this.a = this.d;
					this.b = 2;
					return true;
				}
				this.a();
				IL_83:
				result = false;
			}
			catch
			{
				this.f();
				throw;
			}
			return result;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000C1E4 File Offset: 0x0000B1E4
		[DebuggerHidden]
		p IEnumerator<p>.b()
		{
			return this.a;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000C1EC File Offset: 0x0000B1EC
		[DebuggerHidden]
		void IEnumerator.d()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000C1F4 File Offset: 0x0000B1F4
		void IDisposable.f()
		{
			switch (this.b)
			{
			case 1:
			case 2:
				try
				{
				}
				finally
				{
					this.a();
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000C234 File Offset: 0x0000B234
		[DebuggerHidden]
		object IEnumerator.c()
		{
			return this.a;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000C23C File Offset: 0x0000B23C
		[DebuggerHidden]
		public a(int A_0)
		{
			this.b = A_0;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000C24B File Offset: 0x0000B24B
		private void a()
		{
			this.b = -1;
			((IDisposable)this.e).Dispose();
		}

		// Token: 0x040000EF RID: 239
		private p a;

		// Token: 0x040000F0 RID: 240
		private int b;

		// Token: 0x040000F1 RID: 241
		public an c;

		// Token: 0x040000F2 RID: 242
		public p d;

		// Token: 0x040000F3 RID: 243
		public List<p>.Enumerator e;
	}
}
