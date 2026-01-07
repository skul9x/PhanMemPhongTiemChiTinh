using System;
using System.Collections;
using System.IO;

namespace Aspose.Words.NS057
{
	// Token: 0x02000493 RID: 1171
	internal class c00050c : c000511
	{
		// Token: 0x06002A21 RID: 10785 RVA: 0x000ECBA8 File Offset: 0x000EADA8
		public c00050c(Stream baseOutputStream) : base(baseOutputStream, new c000509(c000509.f0017ed, true))
		{
		}

		// Token: 0x06002A22 RID: 10786 RVA: 0x000ECBF8 File Offset: 0x000EADF8
		public void m0013ae(string p0)
		{
			byte[] array = c00050b.m000d5f(p0);
			if (array.Length > 65535)
			{
				throw new ArgumentException("Comment too long.");
			}
			this.f001f25 = array;
		}

		// Token: 0x06002A23 RID: 10787 RVA: 0x000ECC28 File Offset: 0x000EAE28
		public void m0013af(int p0)
		{
			if (p0 != 0 && p0 != 8)
			{
				throw new ArgumentException(string.Intern("Method not supported."));
			}
			this.f001f26 = p0;
		}

		// Token: 0x06002A24 RID: 10788 RVA: 0x000ECC4C File Offset: 0x000EAE4C
		public void m000963(int p0)
		{
			this.f001843.m000963(p0);
		}

		// Token: 0x06002A25 RID: 10789 RVA: 0x000ECC5C File Offset: 0x000EAE5C
		private void m0013b0(int p0)
		{
			this.f001844.WriteByte((byte)p0);
			this.f001844.WriteByte((byte)(p0 >> 8));
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x000ECC7C File Offset: 0x000EAE7C
		private void m0013b1(int p0)
		{
			this.m0013b0(p0);
			this.m0013b0(p0 >> 16);
		}

		// Token: 0x06002A27 RID: 10791 RVA: 0x000ECC90 File Offset: 0x000EAE90
		private void m0013b2(long p0)
		{
			this.m0013b1((int)p0);
			this.m0013b1((int)(p0 >> 32));
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06002A28 RID: 10792 RVA: 0x000ECCA8 File Offset: 0x000EAEA8
		public bool p000657
		{
			get
			{
				return this.f001844.CanSeek;
			}
		}

		// Token: 0x06002A29 RID: 10793 RVA: 0x000ECCB8 File Offset: 0x000EAEB8
		public void m0013b3(c00050d p0)
		{
			if (this.f0018a2 == null)
			{
				throw new InvalidOperationException(string.Intern("ZipOutputStream was finished"));
			}
			enum00050a p0003a = p0.p0003a4;
			int num = 0;
			p0.p0003a7 = (base.p0003a8 != null);
			enum00050a enum00050a = p0003a;
			if (enum00050a != enum00050a.f0017ff)
			{
				if (enum00050a == enum00050a.f001800)
				{
					if (p0.p0003a2 < 0L || p0.p00013c < 0L || p0.p0003a3 < 0L)
					{
						num |= 8;
					}
				}
			}
			else
			{
				if (p0.p0003a2 >= 0L)
				{
					if (p0.p00013c < 0L)
					{
						p0.p00013c = p0.p0003a2;
					}
					else if (p0.p00013c != p0.p0003a2)
					{
						throw new c00050e(string.Intern("Method STORED, but compressed size != size"));
					}
				}
				else
				{
					p0.p0003a2 = p0.p00013c;
				}
				if (p0.p0003a7)
				{
					p0.p0003a2 += 12L;
				}
				if (p0.p00013c < 0L)
				{
					throw new c00050e(string.Intern("Method STORED, but size not set"));
				}
				if (p0.p0003a3 < 0L)
				{
					throw new c00050e(string.Intern("Method STORED, but crc not set"));
				}
			}
			if (this.f001f23 != null)
			{
				this.m000d69();
			}
			if (p0.p0003a7)
			{
				num |= 1;
			}
			p0.p00010c = num;
			p0.p000193 = this.f000b1f;
			p0.p0003a4 = p0003a;
			this.f001f24 = p0003a;
			this.m0013b1(67324752);
			this.m0013b0((p0003a == enum00050a.f0017ff) ? 20 : 20);
			if ((num & 8) == 0)
			{
				this.m0013b0(num);
				this.m0013b0((int)((byte)p0003a));
				this.m0013b1((int)p0.p0003a0);
				this.m0013b1((int)p0.p0003a3);
				this.m0013b1((int)p0.p0003a2);
				this.m0013b1((int)p0.p00013c);
			}
			else
			{
				if (this.f001844.CanSeek)
				{
					this.f001f27 = true;
					this.m0013b0((int)((short)(num & -9)));
				}
				else
				{
					this.f001f27 = false;
					this.m0013b0(num);
				}
				this.m0013b0((int)((byte)p0003a));
				this.m0013b1((int)p0.p0003a0);
				if (this.f001844.CanSeek)
				{
					this.f001f28 = this.f001844.Position;
				}
				this.m0013b1(0);
				this.m0013b1(0);
				this.m0013b1(0);
			}
			byte[] array = c00050b.m000d5f(p0.p0000a1);
			if (array.Length > 65535)
			{
				throw new c00050e(string.Intern("Name too long."));
			}
			byte[] array2 = p0.p0003a5;
			if (array2 == null)
			{
				array2 = new byte[0];
			}
			if (array2.Length > 65535)
			{
				throw new c00050e(string.Intern("Extra data too long."));
			}
			this.m0013b0(array.Length);
			this.m0013b0(array2.Length);
			this.f001844.Write(array, 0, array.Length);
			this.f001844.Write(array2, 0, array2.Length);
			if (base.p0003a8 != null)
			{
				base.m000d4e(base.p0003a8);
				byte[] array3 = new byte[12];
				Random random = new Random();
				for (int i = 0; i < array3.Length; i++)
				{
					array3[i] = (byte)random.Next();
				}
				base.m000d6b(array3, 0, array3.Length);
				this.f001844.Write(array3, 0, array3.Length);
			}
			this.f000b1f += 30 + array.Length + array2.Length;
			this.f001f23 = p0;
			this.f001837.m0000c3();
			if (p0003a == enum00050a.f001800)
			{
				this.f001843.m0000c3();
			}
			this.f000b7c = 0;
		}

		// Token: 0x06002A2A RID: 10794 RVA: 0x000ED018 File Offset: 0x000EB218
		public void m000d69()
		{
			if (this.f001f23 == null)
			{
				throw new InvalidOperationException(string.Intern("No open entry"));
			}
			if (this.f001f24 == enum00050a.f001800)
			{
				base.Finish();
			}
			int num = (this.f001f24 == enum00050a.f001800) ? this.f001843.p00039b : this.f000b7c;
			if (this.f001f23.p00013c < 0L)
			{
				this.f001f23.p00013c = (long)this.f000b7c;
			}
			else if (this.f001f23.p00013c != (long)this.f000b7c)
			{
				throw new c00050e(string.Concat(new object[]
				{
					"size was ",
					this.f000b7c,
					string.Intern(", but I expected "),
					this.f001f23.p00013c
				}));
			}
			if (this.f001f23.p0003a7)
			{
				num += 12;
			}
			if (this.f001f23.p0003a2 < 0L)
			{
				this.f001f23.p0003a2 = (long)num;
			}
			else if (this.f001f23.p0003a2 != (long)num)
			{
				throw new c00050e(string.Concat(new object[]
				{
					string.Intern("compressed size was "),
					num,
					string.Intern(", but I expected "),
					this.f001f23.p0003a2
				}));
			}
			if (this.f001f23.p0003a3 < 0L)
			{
				this.f001f23.p0003a3 = this.f001837.p000158;
			}
			else if (this.f001f23.p0003a3 != this.f001837.p000158)
			{
				throw new c00050e(string.Concat(new object[]
				{
					string.Intern("crc was "),
					this.f001837.p000158,
					string.Intern(", but I expected "),
					this.f001f23.p0003a3
				}));
			}
			this.f000b1f += num;
			if (this.f001f24 == enum00050a.f001800 && (this.f001f23.p00010c & 8) != 0)
			{
				if (this.f001f27)
				{
					this.f001f23.p00010c &= -9;
					long position = this.f001844.Position;
					this.f001844.Seek(this.f001f28, SeekOrigin.Begin);
					this.m0013b1((int)this.f001f23.p0003a3);
					this.m0013b1((int)this.f001f23.p0003a2);
					this.m0013b1((int)this.f001f23.p00013c);
					this.f001844.Seek(position, SeekOrigin.Begin);
					this.f001f27 = false;
				}
				else
				{
					this.m0013b1(134695760);
					this.m0013b1((int)this.f001f23.p0003a3);
					this.m0013b1((int)this.f001f23.p0003a2);
					this.m0013b1((int)this.f001f23.p00013c);
					this.f000b1f += 16;
				}
			}
			this.f0018a2.Add(this.f001f23);
			this.f001f23 = null;
		}

		// Token: 0x06002A2B RID: 10795 RVA: 0x000ED334 File Offset: 0x000EB534
		public override void Write(byte[] b, int off, int len)
		{
			if (this.f001f23 == null)
			{
				throw new InvalidOperationException(string.Intern("No open entry."));
			}
			enum00050a enum00050a = this.f001f24;
			if (enum00050a != enum00050a.f0017ff)
			{
				if (enum00050a == enum00050a.f001800)
				{
					base.Write(b, off, len);
				}
			}
			else if (base.p0003a8 != null)
			{
				byte[] array = new byte[len];
				Array.Copy(b, off, array, 0, len);
				base.m000d6b(array, 0, len);
				this.f001844.Write(array, off, len);
			}
			else
			{
				this.f001844.Write(b, off, len);
			}
			this.f001837.m000024(b, off, len);
			this.f000b7c += len;
		}

		// Token: 0x06002A2C RID: 10796 RVA: 0x000ED3D4 File Offset: 0x000EB5D4
		public override void Finish()
		{
			if (this.f0018a2 == null)
			{
				return;
			}
			if (this.f001f23 != null)
			{
				this.m000d69();
			}
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.f0018a2)
			{
				c00050d c00050d = (c00050d)obj;
				enum00050a p0003a = c00050d.p0003a4;
				this.m0013b1(33639248);
				this.m0013b0((p0003a == enum00050a.f0017ff) ? 20 : 20);
				this.m0013b0((p0003a == enum00050a.f0017ff) ? 20 : 20);
				this.m0013b0(c00050d.p00010c);
				this.m0013b0((int)((short)p0003a));
				this.m0013b1((int)c00050d.p0003a0);
				this.m0013b1((int)c00050d.p0003a3);
				this.m0013b1((int)c00050d.p0003a2);
				this.m0013b1((int)c00050d.p00013c);
				byte[] array = c00050b.m000d5f(c00050d.p0000a1);
				if (array.Length > 65535)
				{
					throw new c00050e(string.Intern("Name too long."));
				}
				byte[] array2 = c00050d.p0003a5;
				if (array2 == null)
				{
					array2 = new byte[0];
				}
				string p0002c = c00050d.p0002c2;
				byte[] array3 = (p0002c != null) ? c00050b.m000d5f(p0002c) : new byte[0];
				if (array3.Length > 65535)
				{
					throw new c00050e("Comment too long.");
				}
				this.m0013b0(array.Length);
				this.m0013b0(array2.Length);
				this.m0013b0(array3.Length);
				this.m0013b0(0);
				this.m0013b0(0);
				if (c00050d.p0003a6)
				{
					this.m0013b1(16);
				}
				else
				{
					this.m0013b1(0);
				}
				this.m0013b1(c00050d.p000193);
				this.f001844.Write(array, 0, array.Length);
				this.f001844.Write(array2, 0, array2.Length);
				this.f001844.Write(array3, 0, array3.Length);
				num++;
				num2 += 46 + array.Length + array2.Length + array3.Length;
			}
			this.m0013b1(101010256);
			this.m0013b0(0);
			this.m0013b0(0);
			this.m0013b0(num);
			this.m0013b0(num);
			this.m0013b1(num2);
			this.m0013b1(this.f000b1f);
			this.m0013b0(this.f001f25.Length);
			this.f001844.Write(this.f001f25, 0, this.f001f25.Length);
			this.f001844.Flush();
			this.f0018a2 = null;
		}

		// Token: 0x04002205 RID: 8709
		private const int f001f20 = 20;

		// Token: 0x04002206 RID: 8710
		private const int f001f21 = 20;

		// Token: 0x04002207 RID: 8711
		public const int f001f22 = 0;

		// Token: 0x04002208 RID: 8712
		public const int f0017ef = 8;

		// Token: 0x04002209 RID: 8713
		private ArrayList f0018a2 = new ArrayList();

		// Token: 0x0400220A RID: 8714
		private c00050f f001837 = new c00050f();

		// Token: 0x0400220B RID: 8715
		private c00050d f001f23;

		// Token: 0x0400220C RID: 8716
		private enum00050a f001f24;

		// Token: 0x0400220D RID: 8717
		private int f000b7c;

		// Token: 0x0400220E RID: 8718
		private int f000b1f;

		// Token: 0x0400220F RID: 8719
		private byte[] f001f25 = new byte[0];

		// Token: 0x04002210 RID: 8720
		private int f001f26 = 8;

		// Token: 0x04002211 RID: 8721
		private bool f001f27;

		// Token: 0x04002212 RID: 8722
		private long f001f28 = -1L;
	}
}
