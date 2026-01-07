using System;
using System.IO;
using System.Runtime.CompilerServices;
using ComponentAce.Compression.Archiver;

// Token: 0x02000060 RID: 96
internal class z : ICloneable
{
	// Token: 0x060003A8 RID: 936 RVA: 0x00014CC0 File Offset: 0x00013CC0
	public static int b()
	{
		return 46;
	}

	// Token: 0x060003A9 RID: 937 RVA: 0x00014CC4 File Offset: 0x00013CC4
	public static int a()
	{
		return 30;
	}

	// Token: 0x060003AA RID: 938 RVA: 0x00014CC8 File Offset: 0x00013CC8
	public z()
	{
		this.r = "";
		this.s = "";
		this.d("");
		this.c("");
		this.a("");
	}

	// Token: 0x060003AB RID: 939 RVA: 0x00014D1D File Offset: 0x00013D1D
	public z(string A_0) : this()
	{
		this.r = A_0;
	}

	// Token: 0x060003AC RID: 940 RVA: 0x00014D2C File Offset: 0x00013D2C
	public string ae()
	{
		return this.s;
	}

	// Token: 0x060003AD RID: 941 RVA: 0x00014D34 File Offset: 0x00013D34
	public void j()
	{
		this.ab = 0L;
		this.t = "";
		this.q = 0;
		this.e = 0;
		this.ae = 0;
		this.i = 0U;
		this.h = 0U;
		this.ah = null;
		this.k = 0;
		this.w = EncryptionAlgorithm.None;
		this.m = FileAttributes.Normal;
		this.c = 0;
		this.ag.b();
		this.o = 0;
		this.d = 0;
		this.l = 0;
		this.u = false;
		this.v = false;
		this.ac = false;
		this.b("");
		this.g = 0;
		this.f = 0;
		this.p = 0;
		this.z = false;
		this.x = "";
		this.s = "";
		this.n = 0U;
		this.ad = "";
		this.y = null;
		this.aa = 0;
		this.j = 0U;
		this.b = 0;
	}

	// Token: 0x060003AE RID: 942 RVA: 0x00014E40 File Offset: 0x00013E40
	public object ak()
	{
		z z = new z();
		z.a = this.a;
		z.b = this.b;
		z.c = this.c;
		z.d = this.d;
		z.e = this.e;
		z.f = this.f;
		z.g = this.g;
		z.h = this.h;
		z.i = this.i;
		z.j = this.j;
		z.k = this.k;
		z.l = this.l;
		z.m = this.m;
		z.n = this.n;
		z.r = this.r;
		z.s = this.s;
		z.d(this.ao());
		z.ag = (b3)this.ag.c();
		z.u = this.u;
		z.v = this.v;
		z.x = this.x;
		z.w = this.w;
		z.y = this.y;
		z.z = this.z;
		z.aa = this.aa;
		z.ab = this.ab;
		z.ac = this.ac;
		z.a(this.g());
		z.a(this.c());
		z.a(this.k());
		if (this.ah != null)
		{
			z.ah = (bf)this.ah.c();
		}
		return z;
	}

	// Token: 0x060003AF RID: 943 RVA: 0x00014FE4 File Offset: 0x00013FE4
	public bool a(uint A_0, bb A_1)
	{
		if (A_1 == null)
		{
			return this.al() != A_0;
		}
		return A_1.a(this, A_0);
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x00014FFE File Offset: 0x00013FFE
	public bool am()
	{
		return (this.z() & FileAttributes.Directory) != (FileAttributes)0 || (this.e() == 0L && this.o().EndsWith("/"));
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x0001502C File Offset: 0x0001402C
	public void a(ref ArchiveItem A_0)
	{
		string text = this.o();
		text = text.Replace('/', '\\');
		if (text[text.Length - 1] == '\\')
		{
			text = text.Substring(0, text.Length - 1);
			A_0.FileName = "";
			A_0.StoredPath = text;
		}
		else
		{
			A_0.FileName = Path.GetFileName(text);
			A_0.StoredPath = Path.GetDirectoryName(text);
		}
		A_0.SrcFileName = this.ad;
		A_0.CompressedSize = this.aa();
		A_0.UncompressedSize = this.e();
		if (A_0.UncompressedSize > 0L)
		{
			A_0.CompressionRate = (double)(1f - (float)A_0.CompressedSize / (float)A_0.UncompressedSize) * 100.0;
		}
		else
		{
			A_0.CompressionRate = 100.0;
		}
		if (A_0.CompressionRate < 0.0)
		{
			A_0.CompressionRate = 0.0;
		}
		A_0.Encrypted = this.b(0);
		A_0.b = this.ag();
		A_0.c = this.at();
		uint a_ = (uint)((int)this.ag() << 16 | (int)this.at());
		A_0.FileModificationDateTime = global::n.a(a_);
		az az = this.ai().a(10) as az;
		if (az != null)
		{
			A_0.FileCreationDateTime = DateTime.FromFileTime(az.h());
			A_0.FileLastAccessDateTime = DateTime.FromFileTime(az.f());
			A_0.FileModificationDateTime = DateTime.FromFileTime(az.e());
		}
		else
		{
			A_0.FileLastAccessDateTime = A_0.FileModificationDateTime;
			A_0.FileCreationDateTime = A_0.FileModificationDateTime;
		}
		A_0.CRC = this.al();
		A_0.ExternalFileAttributes = this.z();
		A_0.Comment = this.ao();
		A_0.EncryptionAlgorithm = this.ap();
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x00015210 File Offset: 0x00014210
	public void a(ArchiveItem A_0, bool A_1)
	{
		this.b(A_0.FullName);
		this.a(A_0.SrcFileName);
		this.b(A_0.b);
		this.i(A_0.c);
		if (A_1)
		{
			az az = this.ai().a(10) as az;
			if (az != null)
			{
				az.b(A_0.FileCreationDateTime.ToFileTime());
				az.a(A_0.FileLastAccessDateTime.ToFileTime());
				az.c(A_0.FileModificationDateTime.ToFileTime());
			}
			else
			{
				this.ai().a(new az(A_0.FileModificationDateTime.ToFileTime(), A_0.FileLastAccessDateTime.ToFileTime(), A_0.FileCreationDateTime.ToFileTime()), this);
			}
		}
		this.a(A_0.ExternalFileAttributes);
		this.d(A_0.Comment);
		this.c(true);
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x00015304 File Offset: 0x00014304
	public bd ab()
	{
		return new bd
		{
			a = 67324752U,
			b = this.u(),
			c = this.af(),
			d = this.n(),
			e = this.at(),
			f = this.ag(),
			g = this.al(),
			h = this.i,
			i = this.j,
			j = this.y(),
			k = this.ai().b(bj.a)
		};
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x000153AE File Offset: 0x000143AE
	public int @as()
	{
		return bd.a();
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x000153B8 File Offset: 0x000143B8
	public void a(Stream A_0, int A_1)
	{
		A_0.Write(this.ab().c(), A_1, bd.a());
	}

	// Token: 0x060003B6 RID: 950 RVA: 0x000153E0 File Offset: 0x000143E0
	public bool a(bd A_0, string A_1)
	{
		return A_1.Length == (int)A_0.j && A_0.a == 67324752U && A_0.g == this.al() && A_0.b == this.u() && A_0.c == this.af() && A_0.d == this.n() && A_0.e == this.at() && A_0.f == this.ag() && A_0.h == this.i && A_0.i == this.j;
	}

	// Token: 0x060003B7 RID: 951 RVA: 0x00015488 File Offset: 0x00014488
	public void a(Stream A_0, long A_1)
	{
		this.ah = bf.a(A_0, A_1, this.ai().a() != null);
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x000154A8 File Offset: 0x000144A8
	public void b(Stream A_0, long A_1)
	{
		if (this.ah != null)
		{
			this.ah.a(A_0, A_1);
		}
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x000154C0 File Offset: 0x000144C0
	public b3 ai()
	{
		if (this.ag.a() != null && this.ah != null)
		{
			this.ah.a(true);
			this.ah.a(this.aa());
			this.ah.b(this.e());
		}
		return this.ag;
	}

	// Token: 0x060003BA RID: 954 RVA: 0x00015518 File Offset: 0x00014518
	public void a(Stream A_0, long A_1, ushort A_2)
	{
		this.ag = b3.a(A_0, A_1, A_2, this);
		if (this.ai().a() != null && this.ah != null)
		{
			this.ah.a(true);
			this.ah.a(this.aa());
			this.ah.b(this.e());
		}
	}

	// Token: 0x060003BB RID: 955 RVA: 0x00015577 File Offset: 0x00014577
	public void b(Stream A_0, long A_1, ushort A_2)
	{
		this.ag.b(A_0, A_1, A_2, this);
	}

	// Token: 0x060003BC RID: 956 RVA: 0x00015588 File Offset: 0x00014588
	public string o()
	{
		cq cq = (cq)this.ai().a(21838);
		if (cq != null)
		{
			return cq.e();
		}
		return this.r;
	}

	// Token: 0x060003BD RID: 957 RVA: 0x000155BC File Offset: 0x000145BC
	public void b(string A_0)
	{
		if (this.r != A_0)
		{
			cq cq = (cq)this.ai().a(21838);
			if (cq != null)
			{
				cq.a(A_0);
			}
			this.s = this.r;
			this.r = A_0;
			if (this.ai != null)
			{
				this.ai(this, null);
			}
		}
	}

	// Token: 0x060003BE RID: 958 RVA: 0x0001561F File Offset: 0x0001461F
	public long l()
	{
		return this.ab;
	}

	// Token: 0x060003BF RID: 959 RVA: 0x00015627 File Offset: 0x00014627
	public void a(long A_0)
	{
		this.ab = A_0;
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x00015630 File Offset: 0x00014630
	public int ah()
	{
		return bd.a() + (int)this.y() + (int)this.ai().b(bj.a);
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x0001564B File Offset: 0x0001464B
	public bool r()
	{
		return this.z;
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x00015653 File Offset: 0x00014653
	public void b(bool A_0)
	{
		this.z = A_0;
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x0001565C File Offset: 0x0001465C
	public int w()
	{
		return this.aa;
	}

	// Token: 0x060003C4 RID: 964 RVA: 0x00015664 File Offset: 0x00014664
	public void a(int A_0)
	{
		this.aa = A_0;
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x0001566D File Offset: 0x0001466D
	public string g()
	{
		return this.ad;
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x00015675 File Offset: 0x00014675
	public void a(string A_0)
	{
		this.ad = A_0;
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x0001567E File Offset: 0x0001467E
	public string t()
	{
		return this.x;
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x00015686 File Offset: 0x00014686
	public void c(string A_0)
	{
		this.x = A_0;
	}

	// Token: 0x060003C9 RID: 969 RVA: 0x0001568F File Offset: 0x0001468F
	public byte c()
	{
		return this.ae;
	}

	// Token: 0x060003CA RID: 970 RVA: 0x00015697 File Offset: 0x00014697
	public void a(byte A_0)
	{
		this.ae = A_0;
	}

	// Token: 0x060003CB RID: 971 RVA: 0x000156A0 File Offset: 0x000146A0
	public bool h()
	{
		return this.ac;
	}

	// Token: 0x060003CC RID: 972 RVA: 0x000156A8 File Offset: 0x000146A8
	public void d(bool A_0)
	{
		this.ac = A_0;
	}

	// Token: 0x060003CD RID: 973 RVA: 0x000156B1 File Offset: 0x000146B1
	public ProcessOperation k()
	{
		return this.af;
	}

	// Token: 0x060003CE RID: 974 RVA: 0x000156B9 File Offset: 0x000146B9
	public void a(ProcessOperation A_0)
	{
		this.af = A_0;
	}

	// Token: 0x060003CF RID: 975 RVA: 0x000156C2 File Offset: 0x000146C2
	public Stream f()
	{
		return this.y;
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x000156CA File Offset: 0x000146CA
	public void a(Stream A_0)
	{
		this.y = A_0;
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x000156D3 File Offset: 0x000146D3
	public bool p()
	{
		return this.v;
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x000156DB File Offset: 0x000146DB
	public void c(bool A_0)
	{
		this.v = A_0;
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x000156E4 File Offset: 0x000146E4
	public bool s()
	{
		return this.u;
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x000156EC File Offset: 0x000146EC
	public void a(bool A_0)
	{
		this.u = A_0;
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x000156F5 File Offset: 0x000146F5
	public string ao()
	{
		return this.t;
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x000156FD File Offset: 0x000146FD
	public void d(string A_0)
	{
		this.t = A_0;
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x00015706 File Offset: 0x00014706
	internal EncryptionAlgorithm ap()
	{
		return this.w;
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x00015710 File Offset: 0x00014710
	internal void a(EncryptionAlgorithm A_0)
	{
		if (b5.a(this.w) && !b5.a(A_0) && this.ag.a(39169) != null)
		{
			bu bu = (bu)this.ai().a(39169);
			this.e = bu.g();
			this.ag.a(bu);
		}
		if (!b5.a(this.w) && this.ag.a(39169) == null && b5.a(A_0))
		{
			byte a_ = 0;
			switch (A_0)
			{
			case EncryptionAlgorithm.Aes128:
				a_ = 1;
				break;
			case EncryptionAlgorithm.Aes192:
				a_ = 2;
				break;
			case EncryptionAlgorithm.Aes256:
				a_ = 3;
				break;
			}
			this.ai().a(new bu(2, a_, this.n()), this);
			this.g(99);
		}
		this.w = A_0;
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x000157EC File Offset: 0x000147EC
	public void a(byte[] A_0, uint A_1)
	{
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(A_0)
		{
			Position = (long)((ulong)A_1)
		});
		this.a = binaryReader.ReadUInt32();
		this.b = binaryReader.ReadUInt16();
		this.c = binaryReader.ReadUInt16();
		this.d = binaryReader.ReadUInt16();
		this.e = binaryReader.ReadUInt16();
		this.f = binaryReader.ReadUInt16();
		this.g = binaryReader.ReadUInt16();
		this.h = binaryReader.ReadUInt32();
		this.i = binaryReader.ReadUInt32();
		this.j = binaryReader.ReadUInt32();
		this.p = binaryReader.ReadUInt16();
		this.o = binaryReader.ReadUInt16();
		this.q = binaryReader.ReadUInt16();
		this.k = binaryReader.ReadUInt16();
		this.l = binaryReader.ReadUInt16();
		this.m = (FileAttributes)binaryReader.ReadUInt32();
		this.n = binaryReader.ReadUInt32();
		if (this.b(3))
		{
			this.ah = new bf(this.al(), this.aa(), this.e(), false, true);
		}
	}

	// Token: 0x060003DA RID: 986 RVA: 0x00015904 File Offset: 0x00014904
	public void b(byte[] A_0, uint A_1)
	{
		bd bd = default(bd);
		bd.a(A_0, A_1);
		this.a(bd.a);
		this.e(bd.b);
		this.d(bd.b);
		this.f(bd.c);
		this.g(bd.d);
		this.i(bd.e);
		this.b(bd.f);
		this.b(bd.g);
		this.c((long)((ulong)bd.h));
		this.d((long)((ulong)bd.i));
		this.p = bd.j;
		this.o = bd.k;
	}

	// Token: 0x060003DB RID: 987 RVA: 0x000159C0 File Offset: 0x000149C0
	public void b(Stream A_0, int A_1)
	{
		byte[] array = new byte[bd.a()];
		A_0.Read(array, A_1, bd.a());
		this.b(array, 0U);
	}

	// Token: 0x060003DC RID: 988 RVA: 0x000159F0 File Offset: 0x000149F0
	public byte[] x()
	{
		byte[] array = new byte[global::z.b()];
		BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream(array));
		binaryWriter.Write(this.a);
		binaryWriter.Write(this.b);
		binaryWriter.Write(this.c);
		binaryWriter.Write(this.d);
		binaryWriter.Write(this.e);
		binaryWriter.Write(this.f);
		binaryWriter.Write(this.g);
		binaryWriter.Write(this.h);
		binaryWriter.Write(this.i);
		binaryWriter.Write(this.j);
		binaryWriter.Write(this.y());
		binaryWriter.Write(this.ai().b(bj.b));
		binaryWriter.Write(this.an());
		binaryWriter.Write(this.k);
		binaryWriter.Write(this.l);
		binaryWriter.Write((uint)this.m);
		binaryWriter.Write(this.n);
		return array;
	}

	// Token: 0x060003DD RID: 989 RVA: 0x00015AE7 File Offset: 0x00014AE7
	public uint ad()
	{
		return this.a;
	}

	// Token: 0x060003DE RID: 990 RVA: 0x00015AEF File Offset: 0x00014AEF
	public void a(uint A_0)
	{
		this.a = A_0;
	}

	// Token: 0x060003DF RID: 991 RVA: 0x00015AF8 File Offset: 0x00014AF8
	public ushort v()
	{
		return this.b;
	}

	// Token: 0x060003E0 RID: 992 RVA: 0x00015B00 File Offset: 0x00014B00
	public void e(ushort A_0)
	{
		this.b = A_0;
	}

	// Token: 0x060003E1 RID: 993 RVA: 0x00015B09 File Offset: 0x00014B09
	public ushort u()
	{
		return this.c;
	}

	// Token: 0x060003E2 RID: 994 RVA: 0x00015B11 File Offset: 0x00014B11
	public void d(ushort A_0)
	{
		this.c = A_0;
	}

	// Token: 0x060003E3 RID: 995 RVA: 0x00015B1A File Offset: 0x00014B1A
	public ushort af()
	{
		return this.d;
	}

	// Token: 0x060003E4 RID: 996 RVA: 0x00015B24 File Offset: 0x00014B24
	public void f(ushort A_0)
	{
		this.d = A_0;
		if (this.b(3))
		{
			if (this.ai().a() != null)
			{
				this.ah = new bf(this.al(), this.aa(), this.e());
				return;
			}
			this.ah = new bf(this.al(), (int)this.aa(), (int)this.e());
		}
	}

	// Token: 0x060003E5 RID: 997 RVA: 0x00015B8B File Offset: 0x00014B8B
	public bool b(int A_0)
	{
		if (A_0 < 0 || A_0 > 15)
		{
			throw b2.a(1);
		}
		return (this.af() & (ushort)(1 << A_0)) != 0;
	}

	// Token: 0x060003E6 RID: 998 RVA: 0x00015BB1 File Offset: 0x00014BB1
	public void c(int A_0)
	{
		if (A_0 < 0 || A_0 > 15)
		{
			throw b2.a(1);
		}
		this.f(this.af() | (ushort)(1 << A_0));
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x00015BD8 File Offset: 0x00014BD8
	public ushort i()
	{
		if (b5.a(this.ap()))
		{
			return (this.ai().a(39169) as bu).g();
		}
		return this.n();
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x00015C08 File Offset: 0x00014C08
	public void j(ushort A_0)
	{
		if (!b5.a(this.ap()))
		{
			this.g(A_0);
			return;
		}
		bu bu = this.ai().a(39169) as bu;
		if (bu != null)
		{
			bu.a(A_0);
			return;
		}
		this.g(A_0);
	}

	// Token: 0x060003E9 RID: 1001 RVA: 0x00015C52 File Offset: 0x00014C52
	public ushort n()
	{
		return this.e;
	}

	// Token: 0x060003EA RID: 1002 RVA: 0x00015C5A File Offset: 0x00014C5A
	public void g(ushort A_0)
	{
		this.e = A_0;
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x00015C63 File Offset: 0x00014C63
	public ushort at()
	{
		return this.f;
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x00015C6B File Offset: 0x00014C6B
	public void i(ushort A_0)
	{
		this.f = A_0;
	}

	// Token: 0x060003ED RID: 1005 RVA: 0x00015C74 File Offset: 0x00014C74
	public ushort ag()
	{
		return this.g;
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x00015C7C File Offset: 0x00014C7C
	public void b(ushort A_0)
	{
		this.g = A_0;
	}

	// Token: 0x060003EF RID: 1007 RVA: 0x00015C85 File Offset: 0x00014C85
	public uint al()
	{
		return this.h;
	}

	// Token: 0x060003F0 RID: 1008 RVA: 0x00015C8D File Offset: 0x00014C8D
	public void b(uint A_0)
	{
		this.h = A_0;
		if (this.ah != null)
		{
			this.ah.a(A_0);
		}
	}

	// Token: 0x060003F1 RID: 1009 RVA: 0x00015CAA File Offset: 0x00014CAA
	public long aa()
	{
		if (this.ag.a() != null)
		{
			return this.ag.a().e();
		}
		return (long)((ulong)this.i);
	}

	// Token: 0x060003F2 RID: 1010 RVA: 0x00015CD4 File Offset: 0x00014CD4
	public void c(long A_0)
	{
		if (A_0 < (long)((ulong)-1) && this.ag.a() == null)
		{
			this.i = (uint)A_0;
			if (this.ah != null)
			{
				this.ah.a((long)((int)A_0));
				return;
			}
		}
		else
		{
			if (this.ag.a() == null)
			{
				this.ag.a(new b6(), this);
			}
			this.i = uint.MaxValue;
			this.ag.a().c(A_0);
			if (this.ah != null)
			{
				this.ah.a(A_0);
			}
		}
	}

	// Token: 0x060003F3 RID: 1011 RVA: 0x00015D5C File Offset: 0x00014D5C
	public long e()
	{
		if (this.ag.a() != null)
		{
			return this.ag.a().f();
		}
		return (long)((ulong)this.j);
	}

	// Token: 0x060003F4 RID: 1012 RVA: 0x00015D84 File Offset: 0x00014D84
	public void d(long A_0)
	{
		if (A_0 < (long)((ulong)-1) && this.ag.a() == null)
		{
			this.j = (uint)A_0;
			if (this.ah != null)
			{
				this.ah.b((long)((int)A_0));
				return;
			}
		}
		else
		{
			this.u = true;
			if (this.ag.a() == null)
			{
				this.ag.a(new b6(), this);
			}
			this.j = uint.MaxValue;
			this.ag.a().b(A_0);
			if (this.ah != null)
			{
				this.ah.b(A_0);
			}
		}
	}

	// Token: 0x060003F5 RID: 1013 RVA: 0x00015E13 File Offset: 0x00014E13
	public ushort y()
	{
		return (ushort)this.o().Length;
	}

	// Token: 0x060003F6 RID: 1014 RVA: 0x00015E21 File Offset: 0x00014E21
	public bf ac()
	{
		return this.ah;
	}

	// Token: 0x060003F7 RID: 1015 RVA: 0x00015E29 File Offset: 0x00014E29
	public void a(bf A_0)
	{
		this.ah = A_0;
		this.c(3);
	}

	// Token: 0x060003F8 RID: 1016 RVA: 0x00015E39 File Offset: 0x00014E39
	public ushort a(bj A_0)
	{
		return this.ai().b(A_0);
	}

	// Token: 0x060003F9 RID: 1017 RVA: 0x00015E47 File Offset: 0x00014E47
	public ushort q()
	{
		return this.o;
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x00015E4F File Offset: 0x00014E4F
	public void c(ushort A_0)
	{
		this.o = A_0;
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x00015E58 File Offset: 0x00014E58
	public ushort aq()
	{
		return this.q;
	}

	// Token: 0x060003FC RID: 1020 RVA: 0x00015E60 File Offset: 0x00014E60
	public void k(ushort A_0)
	{
		this.q = A_0;
	}

	// Token: 0x060003FD RID: 1021 RVA: 0x00015E69 File Offset: 0x00014E69
	public ushort aj()
	{
		return this.p;
	}

	// Token: 0x060003FE RID: 1022 RVA: 0x00015E71 File Offset: 0x00014E71
	public void h(ushort A_0)
	{
		this.p = A_0;
	}

	// Token: 0x060003FF RID: 1023 RVA: 0x00015E7A File Offset: 0x00014E7A
	public ushort an()
	{
		return (ushort)this.t.Length;
	}

	// Token: 0x06000400 RID: 1024 RVA: 0x00015E88 File Offset: 0x00014E88
	public uint d()
	{
		if (this.ag.a() != null)
		{
			return this.ag.a().d();
		}
		return (uint)this.k;
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x00015EB0 File Offset: 0x00014EB0
	public void c(uint A_0)
	{
		if (A_0 < 65535U && this.ag.a() == null)
		{
			this.k = (ushort)A_0;
			return;
		}
		if (this.ag.a() == null)
		{
			this.ag.a(new b6(), this);
		}
		this.k = ushort.MaxValue;
		this.ag.a().a(A_0);
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x00015F15 File Offset: 0x00014F15
	public ushort ar()
	{
		return this.l;
	}

	// Token: 0x06000403 RID: 1027 RVA: 0x00015F1D File Offset: 0x00014F1D
	public void a(ushort A_0)
	{
		this.l = A_0;
	}

	// Token: 0x06000404 RID: 1028 RVA: 0x00015F26 File Offset: 0x00014F26
	public FileAttributes z()
	{
		return this.m;
	}

	// Token: 0x06000405 RID: 1029 RVA: 0x00015F2E File Offset: 0x00014F2E
	public void a(FileAttributes A_0)
	{
		this.m = A_0;
	}

	// Token: 0x06000406 RID: 1030 RVA: 0x00015F37 File Offset: 0x00014F37
	public long m()
	{
		if (this.ag.a() != null)
		{
			return this.ag.a().c();
		}
		return (long)((ulong)this.n);
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x00015F60 File Offset: 0x00014F60
	public void b(long A_0)
	{
		if (A_0 < (long)((ulong)-1) && this.ag.a() == null)
		{
			this.n = (uint)A_0;
			return;
		}
		if (this.ag.a() == null)
		{
			this.ag.a(new b6(), this);
		}
		this.ag.a().a(A_0);
		this.n = uint.MaxValue;
	}

	// Token: 0x06000408 RID: 1032 RVA: 0x00015FBE File Offset: 0x00014FBE
	[MethodImpl(MethodImplOptions.Synchronized)]
	public void b(EventHandler A_0)
	{
		this.ai = (EventHandler)Delegate.Combine(this.ai, A_0);
	}

	// Token: 0x06000409 RID: 1033 RVA: 0x00015FD7 File Offset: 0x00014FD7
	[MethodImpl(MethodImplOptions.Synchronized)]
	public void a(EventHandler A_0)
	{
		this.ai = (EventHandler)Delegate.Remove(this.ai, A_0);
	}

	// Token: 0x040002E2 RID: 738
	private uint a;

	// Token: 0x040002E3 RID: 739
	private ushort b;

	// Token: 0x040002E4 RID: 740
	private ushort c;

	// Token: 0x040002E5 RID: 741
	private ushort d;

	// Token: 0x040002E6 RID: 742
	private ushort e;

	// Token: 0x040002E7 RID: 743
	private ushort f;

	// Token: 0x040002E8 RID: 744
	private ushort g;

	// Token: 0x040002E9 RID: 745
	private uint h;

	// Token: 0x040002EA RID: 746
	private uint i;

	// Token: 0x040002EB RID: 747
	private uint j;

	// Token: 0x040002EC RID: 748
	private ushort k;

	// Token: 0x040002ED RID: 749
	private ushort l;

	// Token: 0x040002EE RID: 750
	private FileAttributes m;

	// Token: 0x040002EF RID: 751
	private uint n;

	// Token: 0x040002F0 RID: 752
	private ushort o;

	// Token: 0x040002F1 RID: 753
	private ushort p;

	// Token: 0x040002F2 RID: 754
	private ushort q;

	// Token: 0x040002F3 RID: 755
	private string r;

	// Token: 0x040002F4 RID: 756
	private string s;

	// Token: 0x040002F5 RID: 757
	private string t;

	// Token: 0x040002F6 RID: 758
	private bool u;

	// Token: 0x040002F7 RID: 759
	private bool v;

	// Token: 0x040002F8 RID: 760
	private EncryptionAlgorithm w;

	// Token: 0x040002F9 RID: 761
	private string x;

	// Token: 0x040002FA RID: 762
	private Stream y;

	// Token: 0x040002FB RID: 763
	private bool z;

	// Token: 0x040002FC RID: 764
	private int aa;

	// Token: 0x040002FD RID: 765
	private long ab;

	// Token: 0x040002FE RID: 766
	private bool ac;

	// Token: 0x040002FF RID: 767
	private string ad;

	// Token: 0x04000300 RID: 768
	private byte ae;

	// Token: 0x04000301 RID: 769
	private ProcessOperation af;

	// Token: 0x04000302 RID: 770
	private b3 ag = new b3();

	// Token: 0x04000303 RID: 771
	private bf ah;

	// Token: 0x04000304 RID: 772
	private EventHandler ai;
}
