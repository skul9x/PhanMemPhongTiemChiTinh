using System;
using System.IO;
using System.Text;
using ComponentAce.Compression.Archiver;

// Token: 0x02000062 RID: 98
internal class co
{
	// Token: 0x06000422 RID: 1058 RVA: 0x0001649C File Offset: 0x0001549C
	internal bool a(a6 A_0, long A_1)
	{
		bool result = false;
		long position = this.d.Position;
		this.d.Position = A_1;
		if (this.d.Length - this.d.Position >= (long)a6.a())
		{
			byte[] array = new byte[a6.a()];
			this.d.Read(array, 0, a6.a());
			A_0.a(array, 0U);
			result = ((ulong)A_0.b() <= (ulong)(this.d.Length - this.d.Position));
		}
		this.d.Position = position;
		return result;
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x00016540 File Offset: 0x00015540
	internal bool a(ref a6 A_0, ref long A_1)
	{
		A_1 = -1L;
		A_0.k();
		byte[] bytes = BitConverter.GetBytes(this.g.GetCentralDirEndSignature());
		long num = Math.Min(65600L, this.d.Length);
		int num2 = (int)num;
		if (num2 == 0)
		{
			return false;
		}
		if (this.d.Length < (long)num2)
		{
			return false;
		}
		byte[] array = new byte[num2];
		this.d.Seek(this.d.Length - (long)num2, SeekOrigin.Begin);
		this.d.Read(array, 0, num2);
		long num3 = (long)(num2 - 1);
		long num4 = -1L;
		while (num3 >= 0L)
		{
			if (array[(int)(checked((IntPtr)num3))] == bytes[3])
			{
				long num5 = 2L;
				while (num5 >= 0L && num3 - (3L - num5) >= 0L && checked(array[(int)((IntPtr)(unchecked(num3 - (3L - num5))))] == bytes[(int)((IntPtr)num5)]))
				{
					num5 -= 1L;
					if (num5 < 0L)
					{
						num4 = num3 - 3L;
					}
				}
				if (num5 < 0L && this.a(A_0, this.d.Length - (long)num2 + num4))
				{
					A_1 = this.d.Length - (long)num2 + num4;
					break;
				}
			}
			num3 -= 1L;
		}
		if (num4 < 0L || A_1 < 0L || this.d.Length - num4 < (long)a6.a())
		{
			return false;
		}
		A_0.a(array, (uint)num4);
		if (A_0.b() > 0)
		{
			this.d.Position = A_1 + (long)global::n.y;
			byte[] array2 = new byte[(int)A_0.b()];
			try
			{
				this.d.Read(array2, 0, (int)A_0.b());
				Encoding ascii = Encoding.ASCII;
				this.j = ascii.GetString(array2, 0, array2.Length);
			}
			finally
			{
			}
		}
		return true;
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x0001670C File Offset: 0x0001570C
	private bool a(z A_0, ref string A_1, long A_2)
	{
		bd a_ = default(bd);
		bool result = false;
		long position = this.d.Position;
		this.d.Position = A_2;
		if (this.d.Length - this.d.Position >= (long)z.a())
		{
			byte[] array = new byte[z.a()];
			this.d.Read(array, 0, z.a());
			a_.a(array, 0U);
			byte[] array2 = new byte[(int)a_.j];
			this.d.Read(array2, 0, (int)a_.j);
			A_1 = global::n.a(array2, this.c);
			result = A_0.a(a_, A_1);
		}
		this.d.Position = position;
		return result;
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x000167CC File Offset: 0x000157CC
	internal void c(long A_0)
	{
		string text = "";
		if (this.m.f() == 0)
		{
			this.n = (int)A_0;
			return;
		}
		byte[] bytes = BitConverter.GetBytes(this.g.GetFileHeaderSignature());
		this.i.c(0).o();
		byte[] array = new byte[65535];
		long num = this.i.c(0).m();
		this.d.Position = num;
		while (this.d.Position < this.d.Length)
		{
			long position = this.d.Position;
			long num2 = Math.Min(65535L, this.d.Length - this.d.Position);
			if ((long)this.d.Read(array, 0, (int)num2) < num2)
			{
				break;
			}
			int num3 = 0;
			long num4 = -1L;
			while ((long)num3 < num2)
			{
				num4 = -1L;
				if (array[num3] == bytes[0])
				{
					long num5 = 1L;
					while (num5 <= 3L && (long)num3 + num5 < num2 && checked(array[(int)((IntPtr)(unchecked((long)num3 + num5)))] == bytes[(int)((IntPtr)num5)]))
					{
						num5 += 1L;
						if (num5 > 3L)
						{
							num4 = (long)num3;
						}
					}
					if (num4 >= 0L)
					{
						if (this.a(this.i.c(0), ref text, position + num4))
						{
							break;
						}
						num4 = -1L;
					}
				}
				num3++;
			}
			if (num4 >= 0L)
			{
				this.n = (int)(num4 + position - num);
				break;
			}
			this.d.Position = position + num2 - 4L;
			if (this.d.Position <= position)
			{
				break;
			}
		}
		this.d.Position = num;
	}

	// Token: 0x06000426 RID: 1062 RVA: 0x00016968 File Offset: 0x00015968
	public co(Stream A_0, bool A_1, BaseArchiver A_2)
	{
		this.p = false;
		this.e = A_1;
		this.g = A_2;
		this.i = new bx();
		this.h = new bx();
		this.d = A_0;
		this.f = (this.d != this.g.compressedStream);
		this.o = false;
		this.n = 0;
		this.j = "";
		this.i();
		if (!A_1)
		{
			return;
		}
		this.g.v = 0;
		if (this.g.SFXStub != null && this.g.SFXStub != "")
		{
			this.a();
		}
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x00016A22 File Offset: 0x00015A22
	public bool f()
	{
		return this.i.f() > 0 && this.i.c(0).b(0);
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x00016A48 File Offset: 0x00015A48
	internal void a()
	{
		FileStream fileStream = new FileStream(this.g.SFXStub, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		try
		{
			if (this.g.SpanningMode != SpanningMode.None && this.g.SpanningOptions.a(0) != -1L && fileStream.Length > this.g.SpanningOptions.a(0))
			{
				throw b2.a(26);
			}
			global::n.a(fileStream, this.d, fileStream.Length);
			this.n = (int)fileStream.Length;
		}
		finally
		{
			fileStream.Close();
		}
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x00016AE4 File Offset: 0x00015AE4
	internal void i()
	{
		this.m.a(this.g.GetCentralDirEndSignature());
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x00016AFC File Offset: 0x00015AFC
	internal long b(long A_0)
	{
		byte[] array = new byte[4];
		long num = -1L;
		long position = this.d.Position;
		this.d.Position = A_0;
		array = BitConverter.GetBytes(this.g.GetFileHeaderSignature());
		byte[] array2 = new byte[65535];
		while (this.d.Position < this.d.Length)
		{
			long position2 = this.d.Position;
			long num2 = Math.Min(65535L, this.d.Length - this.d.Position);
			this.d.Read(array2, 0, (int)num2);
			int num3 = 0;
			long num4 = -1L;
			while ((long)num3 < num2)
			{
				num4 = -1L;
				if (array2[num3] == array[0])
				{
					long num5 = 1L;
					while (num5 <= 3L && (long)num3 + num5 < num2 && checked(array2[(int)((IntPtr)(unchecked((long)num3 + num5)))] == array[(int)((IntPtr)num5)]))
					{
						num5 += 1L;
						if (num5 > 3L)
						{
							num4 = (long)num3;
						}
					}
					if (num4 >= 0L)
					{
						break;
					}
				}
				num3++;
			}
			if (num4 >= 0L)
			{
				num = num4 + position2;
				break;
			}
			this.d.Position = position2 + num2 - 4L;
			if (this.d.Position <= position2)
			{
				break;
			}
		}
		if (num >= 0L && this.d.Length - num < (long)z.a())
		{
			num = -1L;
		}
		this.d.Position = position;
		return num;
	}

	// Token: 0x0600042B RID: 1067 RVA: 0x00016C68 File Offset: 0x00015C68
	internal bool g()
	{
		for (int i = 0; i < this.i.f(); i++)
		{
			if (this.i.c(i).aa() > 0L)
			{
				return this.i.c(i).m() >= (long)this.n;
			}
		}
		return true;
	}

	// Token: 0x0600042C RID: 1068 RVA: 0x00016CC0 File Offset: 0x00015CC0
	private void a(ref byte[] A_0)
	{
		long num = this.b(0L);
		if (num < 0L)
		{
			throw b2.a(18);
		}
		while (num >= 0L)
		{
			this.d.Position = num;
			byte[] array = new byte[z.a()];
			this.d.Read(array, 0, z.a());
			z z = new z();
			z.b(array, 0U);
			z.c(0U);
			z.a(0);
			if (z.e() == 0L)
			{
				z.a(FileAttributes.Directory);
			}
			else
			{
				z.a(FileAttributes.Archive);
			}
			z.b((long)((ulong)((uint)num)));
			ushort num2 = z.aj();
			if (num2 > 0 && this.d.Length - this.d.Position >= (long)((ulong)num2))
			{
				array = new byte[(int)num2];
				this.d.Read(array, 0, (int)num2);
				Array.Copy(array, 0, A_0, 0, array.Length);
				if (this.g.IsFlexCompress() && (this.m.c() == this.g.GetCentralDirEndSignature() || z.u() == 16660) && z.b(0))
				{
					this.g.FXCDecryptFilename(ref A_0, (int)num2, this.g.GetCentralDirEndSignature().ToString());
				}
				z.b(global::n.a(array, this.c));
			}
			else
			{
				z.b("");
			}
			z.o().Replace('\\', '/');
			num2 = z.q();
			z.a(b5.a(z));
			if (num2 > 0)
			{
				this.d.Seek((long)((ulong)num2), SeekOrigin.Current);
			}
			num = this.b(num + 4L);
			this.i.b(z);
		}
	}

	// Token: 0x0600042D RID: 1069 RVA: 0x00016E74 File Offset: 0x00015E74
	private bool b(ref long A_0)
	{
		bool result = false;
		if (A_0 > (long)global::n.aa)
		{
			this.d.Position = A_0 - (long)global::n.aa;
			byte[] array = new byte[global::n.aa];
			this.d.Read(array, 0, global::n.aa);
			this.k.a(array, 0U);
			if (this.k.b() == global::n.ac)
			{
				result = true;
				A_0 -= (long)global::n.aa;
			}
		}
		return result;
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x00016EEC File Offset: 0x00015EEC
	private bool a(ref long A_0)
	{
		bool result = false;
		if (A_0 > (long)global::n.z)
		{
			this.d.Position = this.k.e();
			byte[] array = new byte[global::n.z];
			this.d.Read(array, 0, global::n.z);
			this.l.a(array, 0U);
			long num = (long)((ulong)global::n.ab);
			if (num == (long)((ulong)this.l.c()))
			{
				result = true;
				A_0 -= (long)global::n.z;
			}
		}
		return result;
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x00016F6C File Offset: 0x00015F6C
	public void e()
	{
		a6 a = default(a6);
		long num = 0L;
		byte[] array = new byte[257];
		this.i();
		this.n = 0;
		if (!this.a(ref a, ref num))
		{
			if (this.g.SpanningMode == SpanningMode.None)
			{
				this.a(ref array);
				return;
			}
			throw b2.a(24);
		}
		else
		{
			this.m = a;
			this.o = this.b(ref num);
			if (this.o && !this.a(ref num))
			{
				throw b2.a(22);
			}
			uint num2;
			uint a_;
			if (this.o)
			{
				num2 = this.l.g();
				a_ = this.k.f() - 1U;
			}
			else
			{
				num2 = (uint)this.m.g();
				a_ = (uint)this.m.d();
			}
			if (this.g.SpanningMode != SpanningMode.None)
			{
				this.a(false, false, (int)num2, (int)a_);
			}
			int num3;
			if (this.o)
			{
				if (this.g.SpanningMode == SpanningMode.None)
				{
					this.d.Position = num - this.l.e();
				}
				else
				{
					this.d.Position = this.l.l();
				}
				num3 = (int)this.l.f();
			}
			else
			{
				if (this.g.SpanningMode == SpanningMode.None)
				{
					this.d.Position = num - (long)a.e();
				}
				else
				{
					this.d.Position = (long)((ulong)a.j());
				}
				this.i.d();
				num3 = (int)a.f();
			}
			z z = new z();
			for (int i = 0; i < num3; i++)
			{
				z z2 = new z();
				if (this.d.Length - this.d.Position < (long)z.b() && this.g.SpanningMode != SpanningMode.None)
				{
					num2 += 1U;
					this.a(false, false, (int)num2, (int)a_);
				}
				z2.a(this.d.Position);
				byte[] array2 = new byte[z.b()];
				this.d.Read(array2, 0, z.b());
				z2.a(array2, 0U);
				long num4 = (long)((ulong)z2.aj());
				if (num4 > 0L)
				{
					array2 = new byte[num4];
					this.d.Read(array2, 0, (int)num4);
					if (this.g.IsFlexCompress() && (a.c() == this.g.GetCentralDirEndSignature() || z2.u() == 16660) && z2.b(0))
					{
						this.g.FXCDecryptFilename(ref array2, array2.Length, this.g.GetCentralDirEndSignature().ToString());
					}
					z2.b(Encoding.GetEncoding(this.c).GetString(array2, 0, array2.Length));
					z2.a(z2.o());
				}
				else
				{
					z2.b("");
				}
				this.i.b(z2);
				num4 = (long)((ulong)this.i.c(i).q());
				this.i.c(i).a(this.d, 0L, (ushort)num4);
				num4 = (long)((ulong)this.i.c(i).aq());
				if (num4 > 0L)
				{
					array2 = new byte[num4];
					this.d.Read(array2, 0, (int)num4);
					this.i.c(i).d(Encoding.GetEncoding(this.c).GetString(array2, 0, array2.Length));
				}
				else
				{
					this.i.c(i).d("");
				}
				this.i.c(i).a(b5.a(this.i.c(i)));
				if (i > 0)
				{
					long position = this.d.Position;
					this.d.Position = this.i.c(i - 1).m();
					byte[] array3 = new byte[z.a()];
					this.d.Read(array3, 0, z.a());
					z.b(array3, 0U);
					this.d.Seek((long)((ulong)z.aj()), SeekOrigin.Current);
					this.i.c(i - 1).b(this.d, 0L, z.q());
					this.d.Position = position;
				}
			}
			if (this.i.f() > 0)
			{
				long position2 = this.d.Position;
				this.d.Position = this.i.c(this.i.f() - 1).m();
				byte[] array4 = new byte[z.a()];
				this.d.Read(array4, 0, z.a());
				z.b(array4, 0U);
				this.d.Seek((long)((ulong)z.aj()), SeekOrigin.Current);
				this.i.c(this.i.f() - 1).b(this.d, 0L, z.q());
				this.d.Position = position2;
				long num5 = this.i.c(0).l() - this.i.c(this.i.f() - 1).m() - (long)z.a();
				num5 = num5 - (long)((ulong)z.a(bj.a)) - (long)((ulong)z.aj()) - ((!this.i.c(this.i.f() - 1).b(3)) ? 0L : 16L);
				if (num5 < this.i.c(this.i.f() - 1).aa())
				{
					this.i.c(this.i.f() - 1).c(num5);
				}
				this.d.Position = position2;
			}
			this.c(num);
			if (!this.g())
			{
				this.c();
			}
			return;
		}
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x00017564 File Offset: 0x00016564
	internal void a(bool A_0, bool A_1, int A_2)
	{
		this.a(A_0, A_1, A_2, -1);
	}

	// Token: 0x06000431 RID: 1073 RVA: 0x00017570 File Offset: 0x00016570
	internal void a(bool A_0, bool A_1, int A_2, int A_3)
	{
		if (!this.f)
		{
			this.g.OpenVolume(A_0, A_1, A_2, A_3);
			this.d = this.g.compressedStream;
		}
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x0001759B File Offset: 0x0001659B
	public void a(bool A_0)
	{
		this.a(A_0, null);
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x000175A8 File Offset: 0x000165A8
	internal void a(long A_0)
	{
		this.k.a(this.d.Position);
		this.l.c(global::n.ab);
		this.l.b((long)(global::n.z - 12));
		this.l.a(45);
		this.l.b(45);
		this.l.b(0U);
		this.l.a(0U);
		this.l.a((long)this.i.f());
		this.l.d((long)this.i.f());
		this.l.e(this.d.Position - A_0);
		this.l.c(A_0);
		this.d.Write(this.l.k(), 0, global::n.z);
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x00017690 File Offset: 0x00016690
	internal void d()
	{
		this.k.b(global::n.ac);
		this.k.a(0U);
		this.k.c(1U);
		this.d.Write(this.k.c(), 0, global::n.aa);
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x000176E4 File Offset: 0x000166E4
	internal ushort b(int A_0)
	{
		ushort num = 0;
		if (this.i.c(A_0).e() == (long)((ulong)-1))
		{
			num += 8;
		}
		if (this.i.c(A_0).aa() == (long)((ulong)-1))
		{
			num += 8;
		}
		if (this.i.c(A_0).m() == (long)((ulong)-1))
		{
			num += 8;
		}
		if (this.i.c(A_0).d() == 65535U)
		{
			num += 4;
		}
		if (num > 0)
		{
			num += 4;
		}
		return num;
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x00017768 File Offset: 0x00016768
	internal ushort a(int A_0)
	{
		return this.i.c(A_0).ai().b(bj.b);
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x00017781 File Offset: 0x00016781
	internal void c(int A_0)
	{
		this.i.c(A_0).ai().a(this.d, 0L, bj.b);
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x000177A4 File Offset: 0x000167A4
	public void a(bool A_0, Stream A_1)
	{
		long num = 0L;
		a6 a = default(a6);
		byte[] buffer = new byte[257];
		if (A_1 != null)
		{
			this.d = A_1;
		}
		string text = this.j;
		bool flag = false;
		if (!A_0)
		{
			flag = this.a(ref a, ref num);
		}
		if (!flag)
		{
			this.d.Position = this.d.Length;
		}
		else
		{
			this.d.Position = num - (long)((ulong)this.m.e());
		}
		this.j = text;
		this.d.SetLength(this.d.Position);
		num = this.d.Position;
		if (this.g.v < 65535)
		{
			this.m.a((ushort)this.g.v);
		}
		else
		{
			this.m.a(ushort.MaxValue);
			this.l.a((uint)this.g.v);
		}
		for (int i = 0; i < this.i.f(); i++)
		{
			z z = this.i.c(i);
			int v = this.g.v;
			z.a(this.d.Position);
			this.g.WriteBufferToStream(z.x(), (long)z.b(), ref this.d, ref v, (int)z.a(bj.b) + z.o().Length);
			this.g.v = v;
			buffer = global::n.a(z.o(), this.c);
			if (this.g.IsFlexCompress() && (this.m.c() == this.g.GetCentralDirEndSignature() || z.u() == 16660) && z.b(0))
			{
				this.g.FXCEncryptFilename(ref buffer, z.o().Length, this.g.GetCentralDirEndSignature().ToString());
			}
			this.g.WriteBufferToStream(buffer, (long)z.o().Length, ref this.d, ref v);
			this.g.v = v;
			this.c(i);
			if (z.ao() != "")
			{
				Encoding ascii = Encoding.ASCII;
				byte[] bytes = ascii.GetBytes(this.i.c(i).ao());
				this.g.WriteBufferToStream(bytes, (long)bytes.Length, ref this.d, ref v);
				this.g.v = v;
			}
		}
		long num2 = this.d.Position - num;
		if (this.i.f() < 65535)
		{
			this.m.d((ushort)this.i.f());
		}
		else
		{
			this.m.d(ushort.MaxValue);
		}
		if (this.i.f() < 65535)
		{
			this.m.e((ushort)this.i.f());
		}
		else
		{
			this.m.e(ushort.MaxValue);
		}
		if (num2 < (long)((ulong)-1))
		{
			this.m.c((uint)num2);
		}
		else
		{
			this.m.c(uint.MaxValue);
		}
		if (num < (long)((ulong)-1))
		{
			this.m.b((uint)num);
		}
		else
		{
			this.m.b(uint.MaxValue);
		}
		if (this.j != null)
		{
			this.m.c((ushort)this.j.Length);
		}
		else
		{
			this.m.c(0);
		}
		if (this.g.v < 65535)
		{
			this.m.b((ushort)this.g.v);
		}
		else
		{
			this.m.b(ushort.MaxValue);
			this.l.b((uint)this.g.v);
		}
		if (this.d.Position >= (long)((ulong)-1))
		{
			this.a(num);
			this.d();
		}
		this.m.i();
		this.d.Write(this.m.i(), 0, global::n.y);
		if (this.j != "")
		{
			byte[] array = new byte[(int)this.m.b()];
			try
			{
				Array.Copy(global::n.a(this.j, this.c), 0, array, 0, this.j.Length);
				this.d.Write(array, 0, (int)this.m.b());
			}
			finally
			{
			}
		}
		if (this.g.SpanningMode != SpanningMode.None && this.g.u != this.g.FileName)
		{
			this.d.Close();
			string fileName = this.g.FileName;
			this.g.MakeDefaultVolumeName(ref fileName, -1);
			File.Delete(fileName);
			File.Move(this.g.u, fileName);
			this.g.compressedStream = new FileStream(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
			this.d = this.g.compressedStream;
		}
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x00017CCC File Offset: 0x00016CCC
	public void c()
	{
		for (int i = 0; i < this.i.f(); i++)
		{
			if ((this.i.c(i).z() & FileAttributes.Directory) == (FileAttributes)0)
			{
				z z = this.i.c(i);
				z.b(z.m() + (long)((ulong)this.n));
			}
		}
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x00017D24 File Offset: 0x00016D24
	public bool h()
	{
		long num = 0L;
		if (!this.g.ar)
		{
			return this.a(ref this.m, ref num);
		}
		this.a(ref this.m, ref num);
		return true;
	}

	// Token: 0x0600043B RID: 1083 RVA: 0x00017D60 File Offset: 0x00016D60
	public bool b()
	{
		return this.i.f() > 0 && this.i.c(0).m() > 0L;
	}

	// Token: 0x04000307 RID: 775
	public const ushort a = 1;

	// Token: 0x04000308 RID: 776
	public const ushort b = 21838;

	// Token: 0x04000309 RID: 777
	public int c;

	// Token: 0x0400030A RID: 778
	internal Stream d;

	// Token: 0x0400030B RID: 779
	internal bool e;

	// Token: 0x0400030C RID: 780
	internal bool f;

	// Token: 0x0400030D RID: 781
	internal BaseArchiver g;

	// Token: 0x0400030E RID: 782
	public bx h;

	// Token: 0x0400030F RID: 783
	public bx i;

	// Token: 0x04000310 RID: 784
	public string j;

	// Token: 0x04000311 RID: 785
	public k k;

	// Token: 0x04000312 RID: 786
	public a l;

	// Token: 0x04000313 RID: 787
	public a6 m;

	// Token: 0x04000314 RID: 788
	public int n;

	// Token: 0x04000315 RID: 789
	public bool o;

	// Token: 0x04000316 RID: 790
	public bool p;
}
