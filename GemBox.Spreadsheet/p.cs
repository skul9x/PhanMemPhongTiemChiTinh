using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

// Token: 0x0200001F RID: 31
internal class p
{
	// Token: 0x0600012A RID: 298 RVA: 0x00008767 File Offset: 0x00007767
	internal p()
	{
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00008799 File Offset: 0x00007799
	public DateTime aa()
	{
		return this.g;
	}

	// Token: 0x0600012C RID: 300 RVA: 0x000087A1 File Offset: 0x000077A1
	public bool y()
	{
		return this.i;
	}

	// Token: 0x0600012D RID: 301 RVA: 0x000087A9 File Offset: 0x000077A9
	public void a(bool A_0)
	{
		if (A_0 == this.i)
		{
			return;
		}
		if (this.an == fq.c && this.z)
		{
			throw new InvalidOperationException("Cannot change compression method on encrypted entries read from archives.");
		}
		this.i = A_0;
	}

	// Token: 0x0600012E RID: 302 RVA: 0x000087D8 File Offset: 0x000077D8
	public string t()
	{
		return this.j;
	}

	// Token: 0x0600012F RID: 303 RVA: 0x000087E0 File Offset: 0x000077E0
	public string ae()
	{
		return this.k;
	}

	// Token: 0x06000130 RID: 304 RVA: 0x000087E8 File Offset: 0x000077E8
	public string o()
	{
		return this.o;
	}

	// Token: 0x06000131 RID: 305 RVA: 0x000087F0 File Offset: 0x000077F0
	public bool? r()
	{
		return this.aw;
	}

	// Token: 0x06000132 RID: 306 RVA: 0x000087F8 File Offset: 0x000077F8
	public short z()
	{
		return this.n;
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00008800 File Offset: 0x00007800
	public void b(short A_0)
	{
		if (A_0 == this.n)
		{
			return;
		}
		if (A_0 != 0 && A_0 != 8)
		{
			throw new InvalidOperationException("Unsupported compression method. Specify 8 or 0.");
		}
		if (this.an == fq.c && this.z)
		{
			throw new InvalidOperationException("Cannot change compression method on encrypted entries read from archives.");
		}
		this.n = A_0;
		this.i = (this.n == 0);
		this.y = true;
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00008862 File Offset: 0x00007862
	public long l()
	{
		return this.r;
	}

	// Token: 0x06000135 RID: 309 RVA: 0x0000886A File Offset: 0x0000786A
	public long w()
	{
		return this.t;
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00008872 File Offset: 0x00007872
	public bool s()
	{
		return this.p;
	}

	// Token: 0x06000137 RID: 311 RVA: 0x0000887A File Offset: 0x0000787A
	public bool ad()
	{
		return this.n() != b8.a;
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00008888 File Offset: 0x00007888
	public b8 n()
	{
		return this.ao;
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00008890 File Offset: 0x00007890
	public void b(b8 A_0)
	{
		if (A_0 == this.ao)
		{
			return;
		}
		this.ao = A_0;
		if (this.an == fq.c && this.z)
		{
			throw new InvalidOperationException("You cannot change the encryption method on encrypted entries read from archives.");
		}
		this.y = true;
		if (A_0 == b8.d)
		{
			this.e = 256;
			return;
		}
		if (A_0 == b8.c)
		{
			this.e = 128;
		}
	}

	// Token: 0x0600013A RID: 314 RVA: 0x000088F0 File Offset: 0x000078F0
	public void e(string A_0)
	{
		this.am = A_0;
		if (this.am == null)
		{
			this.ao = b8.a;
			return;
		}
		if (this.an == fq.c && !this.z)
		{
			this.y = true;
		}
		if (this.n() == b8.a)
		{
			this.ao = b8.b;
		}
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00008930 File Offset: 0x00007930
	public bool p()
	{
		return false;
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00008933 File Offset: 0x00007933
	[CompilerGenerated]
	public bg v()
	{
		return this.a4;
	}

	// Token: 0x0600013D RID: 317 RVA: 0x0000893B File Offset: 0x0000793B
	[CompilerGenerated]
	public void a(bg A_0)
	{
		this.a4 = A_0;
	}

	// Token: 0x0600013E RID: 318 RVA: 0x00008944 File Offset: 0x00007944
	[CompilerGenerated]
	public e ac()
	{
		return this.a5;
	}

	// Token: 0x0600013F RID: 319 RVA: 0x0000894C File Offset: 0x0000794C
	[CompilerGenerated]
	public void a(e A_0)
	{
		this.a5 = A_0;
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00008955 File Offset: 0x00007955
	public void a(Encoding A_0)
	{
		this.ac = A_0;
	}

	// Token: 0x06000141 RID: 321 RVA: 0x0000895E File Offset: 0x0000795E
	public Encoding u()
	{
		return this.ad;
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00008968 File Offset: 0x00007968
	private static bool a(p A_0, Encoding A_1)
	{
		int num = 0;
		A_0.ah = (long)((int)A_0.q().Position);
		int num2 = global::ak.b(A_0.q());
		num += 4;
		if (global::p.d(num2))
		{
			A_0.q().Seek(-4L, SeekOrigin.Current);
			if (global::p.a(num2) && (long)num2 != 101010256L)
			{
				throw new dx(string.Format("  ZipEntry::ReadHeader(): Bad signature (0x{0:X8}) at position  0x{1:X8}", num2, A_0.q().Position));
			}
			return false;
		}
		else
		{
			byte[] array = new byte[26];
			int num3 = A_0.q().Read(array, 0, array.Length);
			if (num3 != array.Length)
			{
				return false;
			}
			num += num3;
			int num4 = 0;
			A_0.l = (short)((int)array[num4++] + (int)array[num4++] * 256);
			A_0.m = (short)((int)array[num4++] + (int)array[num4++] * 256);
			A_0.n = (short)((int)array[num4++] + (int)array[num4++] * 256);
			A_0.u = (int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256;
			A_0.g = global::ak.b(A_0.u);
			A_0.w = (int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256;
			A_0.r = (long)((ulong)((int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256));
			A_0.t = (long)((ulong)((int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256));
			if ((uint)A_0.r == 4294967295U || (uint)A_0.t == 4294967295U)
			{
				A_0.al = true;
			}
			short num5 = (short)((int)array[num4++] + (int)array[num4++] * 256);
			short a_ = (short)((int)array[num4++] + (int)array[num4++] * 256);
			array = new byte[(int)num5];
			num3 = A_0.q().Read(array, 0, array.Length);
			num += num3;
			A_0.ad = (((A_0.m & 2048) == 2048) ? Encoding.UTF8 : A_1);
			A_0.k = A_0.ad.GetString(array, 0, array.Length);
			A_0.j = A_0.k;
			if (A_0.j.EndsWith("/"))
			{
				A_0.ab();
			}
			num += A_0.a(a_);
			A_0.ak = 0;
			if (!A_0.j.EndsWith("/") && (A_0.m & 8) == 8)
			{
				long position = A_0.q().Position;
				bool flag = true;
				long num6 = 0L;
				int num7 = 0;
				while (flag)
				{
					num7++;
					A_0.ae.b(A_0);
					long num8 = global::ak.a(A_0.q(), 134695760);
					if (num8 == -1L)
					{
						return false;
					}
					num6 += num8;
					if (A_0.al)
					{
						array = new byte[20];
						num3 = A_0.q().Read(array, 0, array.Length);
						if (num3 != 20)
						{
							return false;
						}
						num4 = 0;
						A_0.w = (int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256;
						A_0.r = BitConverter.ToInt64(array, num4);
						num4 += 8;
						A_0.t = BitConverter.ToInt64(array, num4);
						num4 += 8;
						A_0.ak += 24;
					}
					else
					{
						array = new byte[12];
						num3 = A_0.q().Read(array, 0, array.Length);
						if (num3 != 12)
						{
							return false;
						}
						num4 = 0;
						A_0.w = (int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256;
						A_0.r = (long)((ulong)((int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256));
						A_0.t = (long)((ulong)((int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256));
						A_0.ak += 16;
					}
					flag = (num6 != A_0.r);
					if (flag)
					{
						A_0.q().Seek(-12L, SeekOrigin.Current);
						num6 += 4L;
					}
				}
				A_0.q().Seek(position, SeekOrigin.Begin);
			}
			A_0.s = A_0.r;
			if ((A_0.m & 1) == 1)
			{
				if (A_0.n() == b8.c || A_0.n() == b8.d)
				{
					A_0.d = global::ad.a(null, (int)A_0.e, A_0.q());
					num += A_0.d.c() - 10;
					A_0.s = A_0.l() - (long)A_0.d.c();
					A_0.ak += 10;
				}
				else
				{
					A_0.ap = new byte[12];
					num += global::p.a(A_0.aq, A_0.ap);
					A_0.s -= 12L;
				}
			}
			A_0.aj = num;
			A_0.ai = (long)A_0.aj + A_0.r + (long)A_0.ak;
			return true;
		}
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00009010 File Offset: 0x00008010
	internal static int a(Stream A_0, byte[] A_1)
	{
		int num = A_0.Read(A_1, 0, 12);
		if (num != 12)
		{
			throw new ey(string.Format("Unexpected end of data at position 0x{0:X8}", A_0.Position));
		}
		return num;
	}

	// Token: 0x06000144 RID: 324 RVA: 0x00009049 File Offset: 0x00008049
	private static bool d(int A_0)
	{
		return A_0 != 67324752;
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00009058 File Offset: 0x00008058
	internal static p a(an A_0, bool A_1)
	{
		Stream stream = A_0.s();
		Encoding a_ = A_0.p();
		p p = new p();
		p.an = fq.c;
		p.ae = A_0;
		p.aq = stream;
		A_0.a(true, null);
		if (A_1)
		{
			global::p.f(stream);
		}
		if (!global::p.a(p, a_))
		{
			return null;
		}
		p.af = p.q().Position;
		stream.Seek(p.s, SeekOrigin.Current);
		if ((p.m & 8) == 8 && !p.ae().EndsWith("/"))
		{
			int num = p.al ? 24 : 16;
			stream.Seek((long)num, SeekOrigin.Current);
		}
		global::p.a(p);
		A_0.b(p);
		A_0.a(false, p);
		return p;
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00009118 File Offset: 0x00008118
	internal static void f(Stream A_0)
	{
		uint num = (uint)global::ak.a(A_0);
		if (num != 808471376U)
		{
			A_0.Seek(-4L, SeekOrigin.Current);
		}
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00009140 File Offset: 0x00008140
	private static void a(p A_0)
	{
		Stream stream = A_0.q();
		uint num = (uint)global::ak.a(stream);
		if ((ulong)num != (ulong)((long)A_0.w))
		{
			stream.Seek(-4L, SeekOrigin.Current);
			return;
		}
		int num2 = global::ak.a(stream);
		if ((long)num2 != A_0.r)
		{
			stream.Seek(-8L, SeekOrigin.Current);
			return;
		}
		num2 = global::ak.a(stream);
		if ((long)num2 == A_0.t)
		{
			return;
		}
		stream.Seek(-12L, SeekOrigin.Current);
	}

	// Token: 0x06000148 RID: 328 RVA: 0x000091AC File Offset: 0x000081AC
	internal static string a(string A_0, string A_1)
	{
		string a_;
		if (A_1 == null)
		{
			a_ = A_0;
		}
		else if (string.IsNullOrEmpty(A_1))
		{
			a_ = Path.GetFileName(A_0);
		}
		else
		{
			a_ = Path.Combine(A_1, Path.GetFileName(A_0));
		}
		return global::ak.b(a_);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x000091E8 File Offset: 0x000081E8
	internal static p a(string A_0, string A_1, Stream A_2)
	{
		if (string.IsNullOrEmpty(A_0))
		{
			throw new ey("The entry name must be non-null and non-empty.");
		}
		p p = new p();
		if (A_2 != null)
		{
			p.ar = A_2;
			p.g = DateTime.Now;
		}
		else
		{
			p.g = ((File.Exists(A_0) || Directory.Exists(A_0)) ? global::ak.b(File.GetLastWriteTime(A_0)) : DateTime.Now);
			if (!p.g.IsDaylightSavingTime() && DateTime.Now.IsDaylightSavingTime())
			{
				p.g += new TimeSpan(1, 0, 0);
			}
			if (p.g.IsDaylightSavingTime() && !DateTime.Now.IsDaylightSavingTime())
			{
				p.g -= new TimeSpan(1, 0, 0);
			}
		}
		p.j = A_0;
		p.k = A_1.Replace('\\', '/');
		return p;
	}

	// Token: 0x0600014A RID: 330 RVA: 0x000092D2 File Offset: 0x000082D2
	public void g(Stream A_0)
	{
		this.a(null, A_0, null);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x000092DD File Offset: 0x000082DD
	internal Stream q()
	{
		if (this.aq == null && this.ae != null)
		{
			this.ae.o();
			this.aq = this.ae.s();
		}
		return this.aq;
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00009311 File Offset: 0x00008311
	private void b(long A_0, long A_1)
	{
		this.at = this.ae.a(this, A_0, A_1);
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00009327 File Offset: 0x00008327
	private void d(string A_0)
	{
		if (!this.ae.x)
		{
			this.at = this.ae.a(this, A_0, true, this.p());
		}
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00009350 File Offset: 0x00008350
	private void c(string A_0)
	{
		if (!this.ae.x)
		{
			this.ae.a(this, A_0, false, this.p());
		}
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00009374 File Offset: 0x00008374
	private void a(long A_0, long A_1)
	{
		this.at = this.ae.b(this, A_0, A_1);
	}

	// Token: 0x06000150 RID: 336 RVA: 0x0000938C File Offset: 0x0000838C
	private void a(string A_0, Stream A_1, string A_2)
	{
		this.d(A_0);
		this.at = false;
		string text = null;
		Stream stream = null;
		bool flag = false;
		try
		{
			this.i();
			this.j();
			if (this.a(A_0, A_1, out text))
			{
				this.c(A_0);
			}
			else
			{
				if (A_2 == null)
				{
					A_2 = this.am;
				}
				this.b(A_2);
				if (text != null)
				{
					if (!Directory.Exists(Path.GetDirectoryName(text)))
					{
						Directory.CreateDirectory(Path.GetDirectoryName(text));
					}
					if (File.Exists(text))
					{
						flag = true;
						if (!this.p())
						{
							throw new ey("The file already exists.");
						}
						File.Delete(text);
					}
					stream = new FileStream(text, FileMode.CreateNew);
				}
				else
				{
					stream = A_1;
				}
				if (this.at && text != null)
				{
					if (stream != null)
					{
						stream.Close();
					}
					if (File.Exists(text))
					{
						File.Delete(text);
					}
				}
				int num = this.e(stream);
				if (this.at && text != null)
				{
					if (stream != null)
					{
						stream.Close();
					}
					if (File.Exists(text))
					{
						File.Delete(text);
					}
				}
				if (num != this.w && ((this.n() != b8.c && this.n() != b8.d) || this.f != 2))
				{
					throw new a("CRC error: the file being extracted appears to be corrupted. " + string.Format("Expected 0x{0:X8}, Actual 0x{1:X8}", this.w, num));
				}
				if (this.n() == b8.c || this.n() == b8.d)
				{
					this.d.a(this.q());
				}
				if (text != null)
				{
					stream.Close();
					stream = null;
					DateTime lastWriteTime = this.aa();
					if (DateTime.Now.IsDaylightSavingTime() && !this.aa().IsDaylightSavingTime())
					{
						lastWriteTime = this.aa() - new TimeSpan(1, 0, 0);
					}
					File.SetLastWriteTime(text, lastWriteTime);
				}
				this.c(A_0);
			}
		}
		catch
		{
			if (text != null)
			{
				if (stream != null)
				{
					stream.Close();
				}
				if (File.Exists(text) && (!flag || this.p()))
				{
					File.Delete(text);
				}
			}
			throw;
		}
	}

	// Token: 0x06000151 RID: 337 RVA: 0x0000958C File Offset: 0x0000858C
	private void j()
	{
		if (this.n() != b8.b && this.n() != b8.c && this.n() != b8.d && this.n() != b8.a)
		{
			throw new ArgumentException(string.Format("Unsupported Encryption algorithm ({0:X2})", this.n()));
		}
	}

	// Token: 0x06000152 RID: 338 RVA: 0x000095CC File Offset: 0x000085CC
	private void i()
	{
		if (this.z() != 0 && this.z() != 8)
		{
			throw new ArgumentException(string.Format("Unsupported Compression method (0x{0:X2})", this.z()));
		}
	}

	// Token: 0x06000153 RID: 339 RVA: 0x000095FC File Offset: 0x000085FC
	private void b(string A_0)
	{
		if (A_0 == null)
		{
			return;
		}
		if (this.n() == b8.b)
		{
			this.q().Seek(this.k() - 12L, SeekOrigin.Begin);
			this.c = e3.a(A_0, this);
			return;
		}
		if (this.n() == b8.c || this.n() == b8.d)
		{
			if (this.d != null)
			{
				this.d.a(A_0);
				return;
			}
			int num = (int)(this.e / 8 / 2 + 2);
			this.q().Seek(this.k() - (long)num, SeekOrigin.Begin);
			this.d = global::ad.a(A_0, (int)this.e, this.q());
		}
	}

	// Token: 0x06000154 RID: 340 RVA: 0x000096A0 File Offset: 0x000086A0
	private bool a(string A_0, Stream A_1, out string A_2)
	{
		if (A_0 != null)
		{
			A_2 = (this.ae().StartsWith("/") ? Path.Combine(A_0, this.ae().Substring(1)) : Path.Combine(A_0, this.ae()));
			if (this.s() || this.ae().EndsWith("/"))
			{
				if (!Directory.Exists(A_2))
				{
					Directory.CreateDirectory(A_2);
				}
				return true;
			}
			return false;
		}
		else
		{
			if (A_1 != null)
			{
				A_2 = null;
				return this.s() || this.ae().EndsWith("/");
			}
			throw new ey("Cannot extract.", new ArgumentException("Invalid input.", "outstream | basedir"));
		}
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00009750 File Offset: 0x00008750
	private void c(int A_0)
	{
		if (A_0 == 0)
		{
			throw new dx(string.Format("bad read of entry {0} from compressed archive.", this.ae()));
		}
	}

	// Token: 0x06000156 RID: 342 RVA: 0x0000976C File Offset: 0x0000876C
	private int e(Stream A_0)
	{
		Stream stream = this.q();
		stream.Seek(this.k(), SeekOrigin.Begin);
		int result = 0;
		byte[] array = new byte[17408];
		long num = (this.z() == 8) ? this.w() : this.s;
		Stream stream2;
		if (this.n() == b8.b)
		{
			stream2 = new cg(stream, this.c, ef.b);
		}
		else if (this.n() == b8.c || this.n() == b8.d)
		{
			stream2 = new az(stream, this.d, this.s, ef.b);
		}
		else
		{
			stream2 = new bh(stream, this.s);
		}
		Stream a_ = (this.z() == 8) ? new ek(stream2, d9.b, true) : stream2;
		long num2 = 0L;
		using (bh bh = new bh(a_))
		{
			while (num > 0L)
			{
				int count = (num > (long)array.Length) ? array.Length : ((int)num);
				int num3 = bh.Read(array, 0, count);
				this.c(num3);
				A_0.Write(array, 0, num3);
				num -= (long)num3;
				num2 += (long)num3;
				this.b(num2, this.w());
				if (this.at)
				{
					break;
				}
			}
			result = bh.d();
			if (this.n() == b8.c || this.n() == b8.d)
			{
				az az = stream2 as az;
				this.d.m = az.f();
			}
		}
		return result;
	}

	// Token: 0x06000157 RID: 343 RVA: 0x000098DC File Offset: 0x000088DC
	internal void ab()
	{
		this.p = true;
		if (!this.k.EndsWith("/"))
		{
			this.k += "/";
		}
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00009910 File Offset: 0x00008910
	internal void i(Stream A_0)
	{
		byte[] array = new byte[4096];
		int num = 0;
		array[num++] = 80;
		array[num++] = 75;
		array[num++] = 1;
		array[num++] = 2;
		array[num++] = (byte)(this.ax & 255);
		array[num++] = (byte)(((int)this.ax & 65280) >> 8);
		short num2 = this.aw.Value ? 45 : 20;
		array[num++] = (byte)(num2 & 255);
		array[num++] = (byte)(((int)num2 & 65280) >> 8);
		array[num++] = (byte)(this.m & 255);
		array[num++] = (byte)(((int)this.m & 65280) >> 8);
		array[num++] = (byte)(this.z() & 255);
		array[num++] = (byte)(((int)this.z() & 65280) >> 8);
		if (this.n() == b8.c || this.n() == b8.d)
		{
			num -= 2;
			array[num++] = 99;
			array[num++] = 0;
		}
		array[num++] = (byte)(this.u & 255);
		array[num++] = (byte)((this.u & 65280) >> 8);
		array[num++] = (byte)((this.u & 16711680) >> 16);
		array[num++] = (byte)(((long)this.u & (long)((ulong)-16777216)) >> 24);
		array[num++] = (byte)(this.w & 255);
		array[num++] = (byte)((this.w & 65280) >> 8);
		array[num++] = (byte)((this.w & 16711680) >> 16);
		array[num++] = (byte)(((long)this.w & (long)((ulong)-16777216)) >> 24);
		int i;
		if (this.aw.Value)
		{
			for (i = 0; i < 8; i++)
			{
				array[num++] = byte.MaxValue;
			}
		}
		else
		{
			array[num++] = (byte)(this.r & 255L);
			array[num++] = (byte)((this.r & 65280L) >> 8);
			array[num++] = (byte)((this.r & 16711680L) >> 16);
			array[num++] = (byte)((this.r & (long)((ulong)-16777216)) >> 24);
			array[num++] = (byte)(this.t & 255L);
			array[num++] = (byte)((this.t & 65280L) >> 8);
			array[num++] = (byte)((this.t & 16711680L) >> 16);
			array[num++] = (byte)((this.t & (long)((ulong)-16777216)) >> 24);
		}
		byte[] array2 = this.f();
		short num3 = (short)array2.Length;
		array[num++] = (byte)(num3 & 255);
		array[num++] = (byte)(((int)num3 & 65280) >> 8);
		this.au = this.aw.Value;
		this.x = this.h();
		short num4 = (short)((this.x == null) ? 0 : this.x.Length);
		array[num++] = (byte)(num4 & 255);
		array[num++] = (byte)(((int)num4 & 65280) >> 8);
		int num5 = (this.q == null) ? 0 : this.q.Length;
		if (num5 + num > array.Length)
		{
			num5 = array.Length - num;
		}
		array[num++] = (byte)(num5 & 255);
		array[num++] = (byte)((num5 & 65280) >> 8);
		array[num++] = 0;
		array[num++] = 0;
		array[num++] = 0;
		array[num++] = 0;
		array[num++] = (this.s() ? 16 : 32);
		array[num++] = 0;
		array[num++] = 182;
		array[num++] = 129;
		if (this.aw.Value)
		{
			for (i = 0; i < 4; i++)
			{
				array[num++] = byte.MaxValue;
			}
		}
		else
		{
			array[num++] = (byte)(this.ah & 255L);
			array[num++] = (byte)((this.ah & 65280L) >> 8);
			array[num++] = (byte)((this.ah & 16711680L) >> 16);
			array[num++] = (byte)((this.ah & (long)((ulong)-16777216)) >> 24);
		}
		for (i = 0; i < (int)num3; i++)
		{
			array[num + i] = array2[i];
		}
		num += i;
		if (this.x != null)
		{
			for (i = 0; i < (int)num4; i++)
			{
				array[num + i] = this.x[i];
			}
			num += i;
		}
		if (num5 != 0)
		{
			i = 0;
			while (i < num5 && num + i < array.Length)
			{
				array[num + i] = this.q[i];
				i++;
			}
			num += i;
		}
		A_0.Write(array, 0, num);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00009DD8 File Offset: 0x00008DD8
	private byte[] h()
	{
		byte[] array = null;
		byte[] array2 = null;
		if (this.ae.z != ca.a)
		{
			array = new byte[32];
			int num = 0;
			if (this.au)
			{
				array[num++] = 1;
				array[num++] = 0;
			}
			else
			{
				array[num++] = 153;
				array[num++] = 153;
			}
			array[num++] = 28;
			array[num++] = 0;
			Array.Copy(BitConverter.GetBytes(this.t), 0, array, num, 8);
			num += 8;
			Array.Copy(BitConverter.GetBytes(this.r), 0, array, num, 8);
			num += 8;
			Array.Copy(BitConverter.GetBytes(this.ah), 0, array, num, 8);
			num += 8;
			Array.Copy(BitConverter.GetBytes(0), 0, array, num, 4);
		}
		if (this.n() == b8.c || this.n() == b8.d)
		{
			array2 = new byte[11];
			int num2 = 0;
			array2[num2++] = 1;
			array2[num2++] = 153;
			array2[num2++] = 7;
			array2[num2++] = 0;
			array2[num2++] = 1;
			array2[num2++] = 0;
			array2[num2++] = 65;
			array2[num2++] = 69;
			array2[num2] = byte.MaxValue;
			if (this.e == 128)
			{
				array2[num2] = 1;
			}
			if (this.e == 256)
			{
				array2[num2] = 3;
			}
			num2++;
			array2[num2++] = (byte)(this.n & 255);
			array2[num2++] = (byte)((int)this.n & 65280);
		}
		byte[] array3 = null;
		int num3 = 0;
		if (array != null)
		{
			num3 += array.Length;
		}
		if (array2 != null)
		{
			num3 += array2.Length;
		}
		if (num3 > 0)
		{
			array3 = new byte[num3];
			int num4 = 0;
			if (array != null)
			{
				Array.Copy(array, 0, array3, num4, array.Length);
				num4 += array.Length;
			}
			if (array2 != null)
			{
				Array.Copy(array2, 0, array3, num4, array2.Length);
				num4 += array2.Length;
			}
		}
		return array3;
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00009FBC File Offset: 0x00008FBC
	private Encoding g()
	{
		this.q = global::p.ab.GetBytes(this.o);
		string @string = global::p.ab.GetString(this.q, 0, this.q.Length);
		if (@string == this.o)
		{
			return global::p.ab;
		}
		this.q = this.ac.GetBytes(this.o);
		return this.ac;
	}

	// Token: 0x0600015B RID: 347 RVA: 0x0000A02C File Offset: 0x0000902C
	private byte[] f()
	{
		string text = this.ae().Replace("\\", "/");
		string text2;
		if (this.h && this.ae().Length >= 3 && this.ae()[1] == ':' && text[2] == '/')
		{
			text2 = text.Substring(3);
		}
		else if (this.ae().Length >= 4 && text[0] == '/' && text[1] == '/')
		{
			int num = text.IndexOf('/', 2);
			if (num == -1)
			{
				throw new ArgumentException("The path for that entry appears to be badly formatted");
			}
			text2 = text.Substring(num + 1);
		}
		else if (this.ae().Length >= 3 && text[0] == '.' && text[1] == '/')
		{
			text2 = text.Substring(2);
		}
		else
		{
			text2 = text;
		}
		byte[] bytes = global::p.ab.GetBytes(text2);
		string @string = global::p.ab.GetString(bytes, 0, bytes.Length);
		this.q = null;
		if (!(@string == text2))
		{
			bytes = this.ac.GetBytes(text2);
			if (this.o != null && this.o.Length != 0)
			{
				this.q = this.ac.GetBytes(this.o);
			}
			this.ad = this.ac;
			return bytes;
		}
		if (this.o == null || this.o.Length == 0)
		{
			this.ad = global::p.ab;
			return bytes;
		}
		Encoding encoding = this.g();
		if (encoding.CodePage == 437)
		{
			this.ad = global::p.ab;
			return bytes;
		}
		this.ad = encoding;
		return encoding.GetBytes(text2);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x0000A1D4 File Offset: 0x000091D4
	private bool e()
	{
		return this.n != 0 && this.r >= this.t && !this.y() && (this.v() == null || this.v()(this.t, this.r, this.ae()));
	}

	// Token: 0x0600015D RID: 349 RVA: 0x0000A22C File Offset: 0x0000922C
	private bool a(string A_0)
	{
		string pattern = "(?i)^(.+)\\.(mp3|png|docx|xlsx|jpg|zip)$";
		return !Regex.IsMatch(A_0, pattern);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x0000A24B File Offset: 0x0000924B
	private bool d()
	{
		if (this.j != null)
		{
			return this.a(this.j);
		}
		return this.k == null || this.a(this.k);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x0000A278 File Offset: 0x00009278
	private void b(int A_0)
	{
		if (A_0 > 1)
		{
			this.n = 0;
			return;
		}
		if (this.s())
		{
			this.n = 0;
			return;
		}
		if (this.af != -1L)
		{
			return;
		}
		long length;
		if (this.ar != null)
		{
			length = this.ar.Length;
		}
		else
		{
			FileInfo fileInfo = new FileInfo(this.t());
			length = fileInfo.Length;
		}
		if (length == 0L)
		{
			this.n = 0;
			return;
		}
		if (this.i)
		{
			this.n = 0;
			return;
		}
		if (this.ac() != null)
		{
			this.n = (this.ac()(this.t(), this.k) ? 8 : 0);
			return;
		}
		this.n = (this.d() ? 8 : 0);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x0000A338 File Offset: 0x00009338
	private void a(Stream A_0, int A_1)
	{
		c3 c = A_0 as c3;
		this.ah = ((c != null) ? c.d() : A_0.Position);
		byte[] array = new byte[512];
		int num = 0;
		array[num++] = 80;
		array[num++] = 75;
		array[num++] = 3;
		array[num++] = 4;
		if (this.ae.z == ca.a && (uint)this.ah >= 4294967295U)
		{
			throw new ey("Offset within the zip archive exceeds 0xFFFFFFFF. Consider setting the UseZip64WhenSaving property on the ZipFile instance.");
		}
		this.au = (this.ae.z == ca.d || (this.ae.z == ca.c && !A_0.CanSeek));
		short num2 = this.au ? 45 : 20;
		array[num++] = (byte)(num2 & 255);
		array[num++] = (byte)(((int)num2 & 65280) >> 8);
		byte[] array2 = this.f();
		short num3 = (short)array2.Length;
		this.m = (this.ad() ? 1 : 0);
		if (this.ad() && global::p.a(this.n()))
		{
			this.m |= 32;
		}
		if (this.u().CodePage == Encoding.UTF8.CodePage)
		{
			this.m |= 2048;
		}
		if (!A_0.CanSeek || this.au)
		{
			this.m |= 8;
		}
		array[num++] = (byte)(this.m & 255);
		array[num++] = (byte)(((int)this.m & 65280) >> 8);
		if (this.af == -1L)
		{
			this.t = 0L;
			this.r = 0L;
			this.w = 0;
			this.v = false;
		}
		this.b(A_1);
		array[num++] = (byte)(this.z() & 255);
		array[num++] = (byte)(((int)this.z() & 65280) >> 8);
		if (this.n() == b8.c || this.n() == b8.d)
		{
			num -= 2;
			array[num++] = 99;
			array[num++] = 0;
		}
		this.u = global::ak.a(this.aa());
		array[num++] = (byte)(this.u & 255);
		array[num++] = (byte)((this.u & 65280) >> 8);
		array[num++] = (byte)((this.u & 16711680) >> 16);
		array[num++] = (byte)(((long)this.u & (long)((ulong)-16777216)) >> 24);
		array[num++] = (byte)(this.w & 255);
		array[num++] = (byte)((this.w & 65280) >> 8);
		array[num++] = (byte)((this.w & 16711680) >> 16);
		array[num++] = (byte)(((long)this.w & (long)((ulong)-16777216)) >> 24);
		int i;
		if (this.au)
		{
			for (i = 0; i < 8; i++)
			{
				array[num++] = byte.MaxValue;
			}
		}
		else
		{
			array[num++] = (byte)(this.r & 255L);
			array[num++] = (byte)((this.r & 65280L) >> 8);
			array[num++] = (byte)((this.r & 16711680L) >> 16);
			array[num++] = (byte)((this.r & (long)((ulong)-16777216)) >> 24);
			array[num++] = (byte)(this.t & 255L);
			array[num++] = (byte)((this.t & 65280L) >> 8);
			array[num++] = (byte)((this.t & 16711680L) >> 16);
			array[num++] = (byte)((this.t & (long)((ulong)-16777216)) >> 24);
		}
		array[num++] = (byte)(num3 & 255);
		array[num++] = (byte)(((int)num3 & 65280) >> 8);
		this.x = this.h();
		short num4 = (short)((this.x == null) ? 0 : this.x.Length);
		array[num++] = (byte)(num4 & 255);
		array[num++] = (byte)(((int)num4 & 65280) >> 8);
		i = 0;
		while (i < array2.Length && num + i < array.Length)
		{
			array[num + i] = array2[i];
			i++;
		}
		num += i;
		if (this.x != null)
		{
			for (i = 0; i < this.x.Length; i++)
			{
				array[num + i] = this.x[i];
			}
			num += i;
		}
		this.aj = num;
		A_0.Write(array, 0, num);
		this.ag = new byte[num];
		for (i = 0; i < num; i++)
		{
			this.ag[i] = array[i];
		}
	}

	// Token: 0x06000161 RID: 353 RVA: 0x0000A7E0 File Offset: 0x000097E0
	private int c()
	{
		if (!this.v)
		{
			Stream stream;
			if (this.ar != null)
			{
				this.ar.Position = 0L;
				stream = this.ar;
			}
			else
			{
				stream = File.Open(this.t(), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			}
			c5 c = new c5();
			this.w = c.a(stream);
			if (this.ar == null)
			{
				stream.Close();
				stream.Dispose();
			}
			this.v = true;
		}
		return this.w;
	}

	// Token: 0x06000162 RID: 354 RVA: 0x0000A858 File Offset: 0x00009858
	internal void b(p A_0)
	{
		this.af = A_0.af;
		this.b(A_0.z());
		this.s = A_0.s;
		this.t = A_0.t;
		this.m = A_0.m;
		this.g = A_0.g;
	}

	// Token: 0x06000163 RID: 355 RVA: 0x0000A8B0 File Offset: 0x000098B0
	private void d(Stream A_0)
	{
		Stream stream = null;
		bh bh = null;
		c3 c = null;
		try
		{
			this.af = A_0.Position;
		}
		catch
		{
		}
		try
		{
			if (this.ar != null)
			{
				this.ar.Position = 0L;
				stream = this.ar;
			}
			else
			{
				FileShare fileShare = FileShare.ReadWrite;
				fileShare |= FileShare.Delete;
				stream = File.Open(this.t(), FileMode.Open, FileAccess.Read, fileShare);
			}
			long a_ = 0L;
			if (this.ar == null)
			{
				FileInfo fileInfo = new FileInfo(this.t());
				a_ = fileInfo.Length;
			}
			bh = new bh(stream);
			c = new c3(A_0);
			Stream stream2 = c;
			if (this.n() == b8.b)
			{
				stream2 = new cg(c, this.c, ef.a);
			}
			else if (this.n() == b8.c || this.n() == b8.d)
			{
				stream2 = new az(c, this.d, ef.a);
			}
			bool flag = false;
			Stream stream3;
			if (this.z() == 8)
			{
				stream3 = new ek(stream2, d9.a, this.ae.ac(), true);
				flag = true;
			}
			else
			{
				stream3 = stream2;
			}
			byte[] buffer = new byte[17408];
			for (int i = bh.Read(buffer, 0, 17408); i > 0; i = bh.Read(buffer, 0, 17408))
			{
				stream3.Write(buffer, 0, i);
				this.a(bh.f(), a_);
				if (this.at)
				{
					break;
				}
			}
			if (flag)
			{
				stream3.Close();
			}
			stream2.Flush();
			stream2.Close();
			this.ak = 0;
			az az = stream2 as az;
			if (az != null)
			{
				A_0.Write(az.f(), 0, 10);
				this.ak += 10;
			}
		}
		finally
		{
			if (this.ar == null && stream != null)
			{
				stream.Close();
				stream.Dispose();
			}
		}
		if (this.at)
		{
			return;
		}
		this.t = bh.f();
		this.r = c.d();
		this.w = bh.d();
		if (this.am != null)
		{
			if (this.n() == b8.b)
			{
				this.r += 12L;
			}
			else if (this.n() == b8.c || this.n() == b8.d)
			{
				this.r += (long)this.d.c();
			}
		}
		int num = 8;
		this.ag[num++] = (byte)(this.z() & 255);
		this.ag[num++] = (byte)(((int)this.z() & 65280) >> 8);
		num = 14;
		this.ag[num++] = (byte)(this.w & 255);
		this.ag[num++] = (byte)((this.w & 65280) >> 8);
		this.ag[num++] = (byte)((this.w & 16711680) >> 16);
		this.ag[num++] = (byte)(((long)this.w & (long)((ulong)-16777216)) >> 24);
		this.av = new bool?(this.r >= (long)((ulong)-1) || this.t >= (long)((ulong)-1) || this.ah >= (long)((ulong)-1));
		if (this.ae.z == ca.a && this.av.Value)
		{
			throw new ey("Compressed or Uncompressed size, or offset exceeds the maximum value. Consider setting the UseZip64WhenSaving property on the ZipFile instance.");
		}
		this.aw = new bool?(this.ae.z == ca.d || this.av.Value);
		short num2 = (short)((int)this.ag[26] + (int)this.ag[27] * 256);
		short num3 = (short)((int)this.ag[28] + (int)this.ag[29] * 256);
		if (this.aw.Value)
		{
			this.ag[4] = 45;
			this.ag[5] = 0;
			for (int j = 0; j < 8; j++)
			{
				this.ag[num++] = byte.MaxValue;
			}
			num = (int)(30 + num2);
			this.ag[num++] = 1;
			this.ag[num++] = 0;
			num += 2;
			Array.Copy(BitConverter.GetBytes(this.t), 0, this.ag, num, 8);
			num += 8;
			Array.Copy(BitConverter.GetBytes(this.r), 0, this.ag, num, 8);
			num += 8;
			Array.Copy(BitConverter.GetBytes(this.ah), 0, this.ag, num, 8);
		}
		else
		{
			this.ag[4] = 20;
			this.ag[5] = 0;
			num = 18;
			this.ag[num++] = (byte)(this.r & 255L);
			this.ag[num++] = (byte)((this.r & 65280L) >> 8);
			this.ag[num++] = (byte)((this.r & 16711680L) >> 16);
			this.ag[num++] = (byte)((this.r & (long)((ulong)-16777216)) >> 24);
			this.ag[num++] = (byte)(this.t & 255L);
			this.ag[num++] = (byte)((this.t & 65280L) >> 8);
			this.ag[num++] = (byte)((this.t & 16711680L) >> 16);
			this.ag[num++] = (byte)((this.t & (long)((ulong)-16777216)) >> 24);
			if (num3 != 0)
			{
				num = (int)(30 + num2);
				short num4 = (short)((int)this.ag[num + 2] + (int)this.ag[num + 3] * 256);
				if (num4 == 28)
				{
					this.ag[num++] = 153;
					this.ag[num++] = 153;
				}
			}
		}
		if (this.n() == b8.c || this.n() == b8.d)
		{
			num = 8;
			this.ag[num++] = 99;
			this.ag[num++] = 0;
			num = (int)(30 + num2);
			do
			{
				ushort num5 = (ushort)((int)this.ag[num] + (int)this.ag[num + 1] * 256);
				short num6 = (short)((int)this.ag[num + 2] + (int)this.ag[num + 3] * 256);
				if (num5 != 39169)
				{
					num += (int)(num6 + 4);
				}
				else
				{
					num += 9;
					this.ag[num++] = (byte)(this.n & 255);
					this.ag[num++] = (byte)((int)this.n & 65280);
				}
			}
			while (num < (int)(num3 - 30 - num2));
		}
		if ((this.m & 8) != 8)
		{
			A_0.Seek(this.ah, SeekOrigin.Begin);
			A_0.Write(this.ag, 0, this.ag.Length);
			c3 c2 = A_0 as c3;
			if (c2 != null)
			{
				c2.c((long)this.ag.Length);
			}
			A_0.Seek(this.r, SeekOrigin.Current);
			return;
		}
		byte[] array;
		if (this.ae.z == ca.d || this.ae.z == ca.c)
		{
			array = new byte[24];
			num = 0;
			Array.Copy(BitConverter.GetBytes(134695760), 0, array, num, 4);
			num += 4;
			Array.Copy(BitConverter.GetBytes(this.w), 0, array, num, 4);
			num += 4;
			Array.Copy(BitConverter.GetBytes(this.r), 0, array, num, 8);
			num += 8;
			Array.Copy(BitConverter.GetBytes(this.t), 0, array, num, 8);
			num += 8;
		}
		else
		{
			array = new byte[16];
			num = 0;
			int num7 = 134695760;
			array[num++] = (byte)(num7 & 255);
			array[num++] = (byte)((num7 & 65280) >> 8);
			array[num++] = (byte)((num7 & 16711680) >> 16);
			array[num++] = (byte)(((long)num7 & (long)((ulong)-16777216)) >> 24);
			array[num++] = (byte)(this.w & 255);
			array[num++] = (byte)((this.w & 65280) >> 8);
			array[num++] = (byte)((this.w & 16711680) >> 16);
			array[num++] = (byte)(((long)this.w & (long)((ulong)-16777216)) >> 24);
			array[num++] = (byte)(this.r & 255L);
			array[num++] = (byte)((this.r & 65280L) >> 8);
			array[num++] = (byte)((this.r & 16711680L) >> 16);
			array[num++] = (byte)((this.r & (long)((ulong)-16777216)) >> 24);
			array[num++] = (byte)(this.t & 255L);
			array[num++] = (byte)((this.t & 65280L) >> 8);
			array[num++] = (byte)((this.t & 16711680L) >> 16);
			array[num++] = (byte)((this.t & (long)((ulong)-16777216)) >> 24);
		}
		A_0.Write(array, 0, array.Length);
		this.ak += array.Length;
	}

	// Token: 0x06000164 RID: 356 RVA: 0x0000B238 File Offset: 0x0000A238
	internal void h(Stream A_0)
	{
		if (this.an == fq.c && !this.y)
		{
			this.a(A_0);
			return;
		}
		bool flag = true;
		int num = 0;
		for (;;)
		{
			num++;
			this.a(A_0, num);
			if (this.s())
			{
				break;
			}
			this.c(A_0);
			if (flag)
			{
				flag = (num <= 1 && A_0.CanSeek && (this.d == null || this.l() - (long)this.d.c() > this.w()) && (this.c == null || this.l() - 12L > this.w()) && this.e());
			}
			if (flag)
			{
				A_0.Seek(this.ah, SeekOrigin.Begin);
				A_0.SetLength(A_0.Position);
				c3 c = A_0 as c3;
				if (c != null)
				{
					c.c(this.ai);
				}
			}
			if (!flag)
			{
				return;
			}
		}
		this.av = new bool?(this.ah >= (long)((ulong)-1));
		this.aw = new bool?(this.ae.z == ca.d || this.av.Value);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x0000B359 File Offset: 0x0000A359
	private void c(Stream A_0)
	{
		this.b(A_0);
		this.d(A_0);
		this.ai = (long)this.aj + this.r + (long)this.ak;
	}

	// Token: 0x06000166 RID: 358 RVA: 0x0000B388 File Offset: 0x0000A388
	private void b(Stream A_0)
	{
		if (this.am == null)
		{
			return;
		}
		if (this.n() == b8.b)
		{
			this.c = e3.a(this.am);
			Random random = new Random();
			byte[] array = new byte[12];
			random.NextBytes(array);
			this.c();
			array[11] = (byte)(this.w >> 24 & 255);
			byte[] array2 = this.c.b(array, array.Length);
			A_0.Write(array2, 0, array2.Length);
			return;
		}
		if (this.n() == b8.c || this.n() == b8.d)
		{
			this.d = global::ad.a(this.am, (int)this.e);
			A_0.Write(this.d.d(), 0, this.d.a.Length);
			A_0.Write(this.d.g(), 0, this.d.g().Length);
		}
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0000B46C File Offset: 0x0000A46C
	private void a(Stream A_0)
	{
		byte[] array = new byte[17408];
		Stream stream = this.q();
		if ((this.al && this.ae.y() == ca.a) || (!this.al && this.ae.y() == ca.d))
		{
			long num = this.ah;
			if (this.a() == 0)
			{
				throw new ey("Bad header length.");
			}
			int num2 = this.a();
			this.a(A_0, 0);
			if (!this.ae().EndsWith("/"))
			{
				stream.Seek(num + (long)num2, SeekOrigin.Begin);
				int num4;
				for (long num3 = this.r; num3 > 0L; num3 -= (long)num4)
				{
					int count = (num3 > (long)array.Length) ? array.Length : ((int)num3);
					num4 = stream.Read(array, 0, count);
					this.c(num4);
					A_0.Write(array, 0, num4);
				}
				this.ak = 0;
				if (this.n() == b8.c || this.n() == b8.d)
				{
					byte[] buffer = new byte[10];
					stream.Read(buffer, 0, 10);
					A_0.Write(buffer, 0, 10);
					this.ak += 10;
				}
				if ((this.m & 8) == 8)
				{
					int num5 = 16;
					if (this.al)
					{
						num5 += 8;
					}
					byte[] buffer2 = new byte[num5];
					stream.Read(buffer2, 0, num5);
					if (this.al && this.ae.y() == ca.a)
					{
						A_0.Write(buffer2, 0, 8);
						A_0.Write(buffer2, 8, 4);
						A_0.Write(buffer2, 16, 4);
						this.ak += 16;
					}
					else if (!this.al && this.ae.y() == ca.d)
					{
						byte[] buffer3 = new byte[4];
						A_0.Write(buffer2, 0, 8);
						A_0.Write(buffer2, 8, 4);
						A_0.Write(buffer3, 0, 4);
						A_0.Write(buffer2, 12, 4);
						A_0.Write(buffer3, 0, 4);
						this.ak += 24;
					}
					else
					{
						A_0.Write(buffer2, 0, num5);
						this.ak += num5;
					}
				}
			}
			this.ai = (long)this.aj + this.r + (long)this.ak;
		}
		else
		{
			if (this.a() == 0)
			{
				throw new ey("Bad header length.");
			}
			stream.Seek(this.ah, SeekOrigin.Begin);
			if (this.ai == 0L)
			{
				this.ai = (long)this.aj + this.r + (long)this.ak;
			}
			c3 c = A_0 as c3;
			this.ah = (long)((int)((c != null) ? c.d() : A_0.Position));
			int num4;
			for (long num6 = this.ai; num6 > 0L; num6 -= (long)num4)
			{
				int count2 = (num6 > (long)array.Length) ? array.Length : ((int)num6);
				num4 = stream.Read(array, 0, count2);
				this.c(num4);
				A_0.Write(array, 0, num4);
			}
		}
		this.av = new bool?(this.r >= (long)((ulong)-1) || this.t >= (long)((ulong)-1) || this.ah >= (long)((ulong)-1));
		this.aw = new bool?(this.ae.z == ca.d || this.av.Value);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x0000B7AF File Offset: 0x0000A7AF
	internal static bool a(b8 A_0)
	{
		return A_0 != b8.a && A_0 != b8.b;
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0000B7C0 File Offset: 0x0000A7C0
	internal int a(short A_0)
	{
		int num = 0;
		Stream stream = this.q();
		if (A_0 > 0)
		{
			byte[] array = this.x = new byte[(int)A_0];
			num = stream.Read(array, 0, array.Length);
			int num2;
			short num4;
			for (int i = 0; i < array.Length; i = num2 + (int)num4 + 4)
			{
				num2 = i;
				ushort num3 = (ushort)((int)array[i] + (int)array[i + 1] * 256);
				num4 = (short)((int)array[i + 2] + (int)array[i + 3] * 256);
				i += 4;
				ushort num5 = num3;
				if (num5 != 1)
				{
					if (num5 == 39169)
					{
						if (this.n == 99)
						{
							if ((this.m & 1) != 1)
							{
								throw new dx(string.Format("  Inconsistent metadata at position 0x{0:X16}", stream.Position - (long)num));
							}
							this.z = true;
							if (num4 != 7)
							{
								throw new dx(string.Format("  Inconsistent WinZip AES datasize (0x{0:X4}) at position 0x{1:X16}", num4, stream.Position - (long)num));
							}
							this.f = BitConverter.ToInt16(array, i);
							i += 2;
							if (this.f != 1 && this.f != 2)
							{
								throw new dx(string.Format("  Unexpected vendor version number (0x{0:X4}) for WinZip AES metadata at position 0x{1:X16}", this.f, stream.Position - (long)num));
							}
							short num6 = BitConverter.ToInt16(array, i);
							i += 2;
							if (num6 != 17729)
							{
								throw new dx(string.Format("  Unexpected vendor ID (0x{0:X4}) for WinZip AES metadata at position 0x{1:X16}", num6, stream.Position - (long)num));
							}
							this.e = -1;
							if (array[i] == 1)
							{
								this.e = 128;
							}
							if (array[i] == 3)
							{
								this.e = 256;
							}
							if (this.e < 0)
							{
								throw new Exception(string.Format("Invalid key strength ({0})", this.e));
							}
							this.b((this.e == 128) ? b8.c : b8.d);
							i++;
							this.n = BitConverter.ToInt16(array, i);
							i += 2;
						}
					}
				}
				else
				{
					this.al = true;
					if (num4 > 28)
					{
						throw new dx(string.Format("  Inconsistent datasize (0x{0:X4}) for ZIP64 extra field at position 0x{1:X16}", num4, stream.Position - (long)num));
					}
					if (this.t == (long)((ulong)-1))
					{
						this.t = BitConverter.ToInt64(array, i);
						i += 8;
					}
					if (this.r == (long)((ulong)-1))
					{
						this.r = BitConverter.ToInt64(array, i);
						i += 8;
					}
					if (this.ah == (long)((ulong)-1))
					{
						this.ah = BitConverter.ToInt64(array, i);
						i += 8;
					}
				}
			}
		}
		return num;
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0000BA50 File Offset: 0x0000AA50
	private void b()
	{
		long position = this.q().Position;
		this.q().Seek(this.ah, SeekOrigin.Begin);
		byte[] array = new byte[30];
		this.q().Read(array, 0, array.Length);
		short num = (short)((int)array[26] + (int)array[27] * 256);
		short num2 = (short)((int)array[28] + (int)array[29] * 256);
		this.q().Seek((long)(num + num2), SeekOrigin.Current);
		this.aj = (int)(30 + num2 + num);
		this.af = this.ah + 30L + (long)num + (long)num2;
		if (this.ao == b8.b)
		{
			this.af += 12L;
		}
		else if (this.n() == b8.c || this.n() == b8.d)
		{
			this.af += (long)(this.e / 8 / 2 + 2);
		}
		this.q().Seek(position, SeekOrigin.Begin);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x0000BB3F File Offset: 0x0000AB3F
	internal long k()
	{
		if (this.af == -1L)
		{
			this.b();
		}
		return this.af;
	}

	// Token: 0x0600016C RID: 364 RVA: 0x0000BB57 File Offset: 0x0000AB57
	private int a()
	{
		if (this.aj == 0)
		{
			this.b();
		}
		return this.aj;
	}

	// Token: 0x0600016D RID: 365 RVA: 0x0000BB6D File Offset: 0x0000AB6D
	internal bool x()
	{
		return this.ay == 0 && (this.az & 16) == 16;
	}

	// Token: 0x0600016E RID: 366 RVA: 0x0000BB86 File Offset: 0x0000AB86
	internal void m()
	{
		this.af = -1L;
		this.aj = 0;
	}

	// Token: 0x0600016F RID: 367 RVA: 0x0000BB98 File Offset: 0x0000AB98
	public static p a(Stream A_0, Encoding A_1)
	{
		long position = A_0.Position;
		int num = global::ak.b(A_0);
		if (global::p.a(num))
		{
			A_0.Seek(-4L, SeekOrigin.Current);
			if ((long)num != 101010256L && (long)num != 101075792L)
			{
				throw new dx(string.Format("  ZipEntry::ReadDirEntry(): Bad signature (0x{0:X8}) at position 0x{1:X8}", num, A_0.Position));
			}
			return null;
		}
		else
		{
			int num2 = 46;
			byte[] array = new byte[42];
			int num3 = A_0.Read(array, 0, array.Length);
			if (num3 != array.Length)
			{
				return null;
			}
			int num4 = 0;
			p p = new p();
			p.aq = A_0;
			p.aa = position;
			p.ax = (short)((int)array[num4++] + (int)array[num4++] * 256);
			p.l = (short)((int)array[num4++] + (int)array[num4++] * 256);
			p.m = (short)((int)array[num4++] + (int)array[num4++] * 256);
			p.n = (short)((int)array[num4++] + (int)array[num4++] * 256);
			p.u = (int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256;
			p.g = global::ak.b(p.u);
			p.w = (int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256;
			p.r = (long)((ulong)((int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256));
			p.t = (long)((ulong)((int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256));
			p.a1 = (short)((int)array[num4++] + (int)array[num4++] * 256);
			p.a2 = (short)((int)array[num4++] + (int)array[num4++] * 256);
			p.a3 = (short)((int)array[num4++] + (int)array[num4++] * 256);
			num4 += 2;
			p.ay = (short)((int)array[num4++] + (int)array[num4++] * 256);
			p.az = (int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256;
			p.ah = (long)((ulong)((int)array[num4++] + (int)array[num4++] * 256 + (int)array[num4++] * 256 * 256 + (int)array[num4++] * 256 * 256 * 256));
			array = new byte[(int)p.a1];
			num3 = A_0.Read(array, 0, array.Length);
			num2 += num3;
			if ((p.m & 2048) == 2048)
			{
				p.j = global::ak.a(array, array.Length);
			}
			else
			{
				p.j = global::ak.a(array, array.Length, A_1);
			}
			p.k = p.j;
			if (p.x())
			{
				p.ab();
			}
			if (p.j.EndsWith("/"))
			{
				p.ab();
			}
			p.s = p.r;
			if ((p.m & 1) == 1)
			{
				p.ao = b8.b;
				p.z = true;
			}
			if (p.a2 > 0)
			{
				p.al = ((uint)p.r == uint.MaxValue || (uint)p.t == uint.MaxValue || (uint)p.ah == uint.MaxValue);
				num2 += p.a(p.a2);
				p.s = p.r;
			}
			if (p.ao == b8.b)
			{
				p.s -= 12L;
			}
			else if (p.n() == b8.c || p.n() == b8.d)
			{
				p.s = p.l() - (long)(p.e / 8 / 2 + 10 + 2);
				p.ak = 10;
			}
			if (p.a3 > 0)
			{
				array = new byte[(int)p.a3];
				num3 = A_0.Read(array, 0, array.Length);
				num2 += num3;
				if ((p.m & 2048) == 2048)
				{
					p.o = global::ak.a(array, array.Length);
				}
				else
				{
					p.o = global::ak.a(array, array.Length, A_1);
				}
			}
			p.a0 = num2;
			return p;
		}
	}

	// Token: 0x06000170 RID: 368 RVA: 0x0000C118 File Offset: 0x0000B118
	internal static bool a(int A_0)
	{
		return A_0 != 33639248;
	}

	// Token: 0x040000B5 RID: 181
	private const int a = 17408;

	// Token: 0x040000B6 RID: 182
	private const int b = 1000;

	// Token: 0x040000B7 RID: 183
	internal e3 c;

	// Token: 0x040000B8 RID: 184
	internal ad d;

	// Token: 0x040000B9 RID: 185
	internal short e;

	// Token: 0x040000BA RID: 186
	private short f;

	// Token: 0x040000BB RID: 187
	internal DateTime g;

	// Token: 0x040000BC RID: 188
	private bool h = true;

	// Token: 0x040000BD RID: 189
	private bool i;

	// Token: 0x040000BE RID: 190
	internal string j;

	// Token: 0x040000BF RID: 191
	private string k;

	// Token: 0x040000C0 RID: 192
	internal short l;

	// Token: 0x040000C1 RID: 193
	internal short m;

	// Token: 0x040000C2 RID: 194
	internal short n;

	// Token: 0x040000C3 RID: 195
	internal string o;

	// Token: 0x040000C4 RID: 196
	private bool p;

	// Token: 0x040000C5 RID: 197
	private byte[] q;

	// Token: 0x040000C6 RID: 198
	internal long r;

	// Token: 0x040000C7 RID: 199
	internal long s;

	// Token: 0x040000C8 RID: 200
	internal long t;

	// Token: 0x040000C9 RID: 201
	internal int u;

	// Token: 0x040000CA RID: 202
	private bool v;

	// Token: 0x040000CB RID: 203
	internal int w;

	// Token: 0x040000CC RID: 204
	internal byte[] x;

	// Token: 0x040000CD RID: 205
	private bool y;

	// Token: 0x040000CE RID: 206
	private bool z;

	// Token: 0x040000CF RID: 207
	private long aa;

	// Token: 0x040000D0 RID: 208
	private static Encoding ab = Encoding.GetEncoding("IBM437");

	// Token: 0x040000D1 RID: 209
	private Encoding ac = Encoding.GetEncoding("IBM437");

	// Token: 0x040000D2 RID: 210
	private Encoding ad;

	// Token: 0x040000D3 RID: 211
	internal an ae;

	// Token: 0x040000D4 RID: 212
	internal long af = -1L;

	// Token: 0x040000D5 RID: 213
	private byte[] ag;

	// Token: 0x040000D6 RID: 214
	internal long ah;

	// Token: 0x040000D7 RID: 215
	private long ai;

	// Token: 0x040000D8 RID: 216
	internal int aj;

	// Token: 0x040000D9 RID: 217
	internal int ak;

	// Token: 0x040000DA RID: 218
	private bool al;

	// Token: 0x040000DB RID: 219
	internal string am;

	// Token: 0x040000DC RID: 220
	internal fq an;

	// Token: 0x040000DD RID: 221
	internal b8 ao;

	// Token: 0x040000DE RID: 222
	internal byte[] ap;

	// Token: 0x040000DF RID: 223
	internal Stream aq;

	// Token: 0x040000E0 RID: 224
	private Stream ar;

	// Token: 0x040000E1 RID: 225
	private object @as = new object();

	// Token: 0x040000E2 RID: 226
	private bool at;

	// Token: 0x040000E3 RID: 227
	private bool au;

	// Token: 0x040000E4 RID: 228
	private bool? av;

	// Token: 0x040000E5 RID: 229
	private bool? aw;

	// Token: 0x040000E6 RID: 230
	private short ax;

	// Token: 0x040000E7 RID: 231
	private short ay;

	// Token: 0x040000E8 RID: 232
	private int az;

	// Token: 0x040000E9 RID: 233
	private int a0;

	// Token: 0x040000EA RID: 234
	private short a1;

	// Token: 0x040000EB RID: 235
	private short a2;

	// Token: 0x040000EC RID: 236
	private short a3;

	// Token: 0x040000ED RID: 237
	[CompilerGenerated]
	private bg a4;

	// Token: 0x040000EE RID: 238
	[CompilerGenerated]
	private e a5;
}
