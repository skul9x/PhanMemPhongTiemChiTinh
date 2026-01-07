using System;
using System.IO;

namespace Aspose.Words.NS057
{
	// Token: 0x02000497 RID: 1175
	internal class c000510 : c000505
	{
		// Token: 0x06002A5B RID: 10843 RVA: 0x000EDD44 File Offset: 0x000EBF44
		public c000510(Stream baseInputStream) : base(baseInputStream, new c000517(true))
		{
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06002A5C RID: 10844 RVA: 0x000EDD60 File Offset: 0x000EBF60
		// (set) Token: 0x06002A5D RID: 10845 RVA: 0x000EDD68 File Offset: 0x000EBF68
		public string p0003a8
		{
			get
			{
				return this.f001842;
			}
			set
			{
				this.f001842 = value;
			}
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x000EDD74 File Offset: 0x000EBF74
		private void m000d60()
		{
			this.f001841 = (long)(this.f0017b1 = this.f0017b3.Read(this.f0017ad, 0, this.f0017ad.Length));
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x000EDDAC File Offset: 0x000EBFAC
		private int m000d61(byte[] p0, int p1, int p2)
		{
			if (this.f001841 <= 0L)
			{
				this.m000d60();
				if (this.f001841 <= 0L)
				{
					return 0;
				}
			}
			if ((long)p2 > this.f001841)
			{
				p2 = (int)this.f001841;
			}
			Array.Copy(this.f0017ad, this.f0017b1 - (int)this.f001841, p0, p1, p2);
			this.f001841 -= (long)p2;
			return p2;
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x000EDE14 File Offset: 0x000EC014
		private void m000d62(byte[] p0)
		{
			int num = 0;
			int num2;
			for (int i = p0.Length; i > 0; i -= num2)
			{
				num2 = this.m000d61(p0, num, i);
				if (num2 == -1)
				{
					throw new InvalidOperationException();
				}
				num += num2;
			}
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x000EDE4C File Offset: 0x000EC04C
		private int m000d63()
		{
			if (this.f001841 <= 0L)
			{
				this.m000d60();
				if (this.f001841 <= 0L)
				{
					throw new c00050e("EOF in header");
				}
			}
			byte[] f0017ad = this.f0017ad;
			long num = (long)this.f0017b1;
			long num2;
			this.f001841 = (num2 = this.f001841) - 1L;
			return f0017ad[(int)(checked((IntPtr)(unchecked(num - num2))))] & 255;
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x000EDEA8 File Offset: 0x000EC0A8
		private int m000d64()
		{
			return this.m000d63() | this.m000d63() << 8;
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x000EDEBC File Offset: 0x000EC0BC
		private int m000d65()
		{
			return this.m000d64() | this.m000d64() << 16;
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x000EDED0 File Offset: 0x000EC0D0
		private long m000d66()
		{
			return (long)(this.m000d65() | this.m000d65());
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x000EDEE0 File Offset: 0x000EC0E0
		public c00050d m000d67()
		{
			if (this.f001837 == null)
			{
				throw new InvalidOperationException("Closed.");
			}
			if (this.f001840 != null)
			{
				this.m000d69();
			}
			if (this.f0017b5 != null)
			{
				if (this.f001841 == 0L && this.f0017b0.p0003aa != 0)
				{
					this.f001841 = (long)(this.f0017b0.p0003aa - 16);
					this.f0017b0.m0000c3();
				}
				this.f0017b3.Position -= (long)this.f0017b1;
				this.f0017b3.Read(this.f0017ad, 0, this.f0017b1);
			}
			int num = this.m000d65();
			if (num == 33639248 || num == 101010256 || num == 84233040 || num == 101075792)
			{
				return null;
			}
			if (num == 808471376 || num == 134695760)
			{
				num = this.m000d65();
			}
			if (num != 67324752)
			{
				throw new c00050e(string.Intern("Wrong Local header signature: 0x") + string.Format("{0:X}", num));
			}
			short num2 = (short)this.m000d64();
			this.f00183f = this.m000d64();
			this.f00183a = this.m000d64();
			uint num3 = (uint)this.m000d65();
			int num4 = this.m000d65();
			this.f0017b4 = (long)this.m000d65();
			this.f000b7c = (long)this.m000d65();
			int num5 = this.m000d64();
			int num6 = this.m000d64();
			bool flag = (this.f00183f & 1) == 1;
			if (this.f00183a == 0 && ((!flag && this.f0017b4 != this.f000b7c) || (flag && this.f0017b4 - 12L != this.f000b7c)))
			{
				throw new c00050e(string.Intern("Stored, but compressed != uncompressed"));
			}
			byte[] p = new byte[num5];
			this.m000d62(p);
			string name = c00050b.m000d5e(p);
			this.f001840 = new c00050d(name);
			this.f001840.p0003a7 = flag;
			this.f001840.p000019 = (int)((ushort)num2);
			if (this.f00183a != 0 && this.f00183a != 8)
			{
				throw new c00050e(string.Intern("unknown compression method ") + this.f00183a);
			}
			this.f001840.p0003a4 = (enum00050a)this.f00183a;
			if ((this.f00183f & 8) == 0)
			{
				this.f001840.p0003a3 = ((long)num4 & (long)((ulong)-1));
				this.f001840.p00013c = (this.f000b7c & (long)((ulong)-1));
				this.f001840.p0003a2 = (this.f0017b4 & (long)((ulong)-1));
			}
			this.f001840.p0003a0 = (long)((ulong)num3);
			if (num6 > 0)
			{
				byte[] array = new byte[num6];
				this.m000d62(array);
				this.f001840.p0003a5 = array;
			}
			if (flag)
			{
				if (this.f001842 == null)
				{
					throw new c00050e(string.Intern("No password set."));
				}
				base.m000d4e(this.f001842);
				this.f0017b5 = new byte[12];
				this.m000d62(this.f0017b5);
				base.m000d4d(this.f0017b5, 0, this.f0017b5.Length);
				if ((this.f00183f & 8) == 0)
				{
					this.f0017b4 -= 12L;
				}
			}
			else
			{
				this.f0017b5 = null;
			}
			if (this.f00183a == 8 && this.f001841 > 0L)
			{
				Array.Copy(this.f0017ad, this.f0017b1 - (int)this.f001841, this.f0017ad, 0, (int)this.f001841);
				this.f0017b1 = (int)this.f001841;
				this.f001841 = 0L;
				if (flag)
				{
					base.m000d4d(this.f0017ad, 0, Math.Min((int)this.f0017b4, this.f0017b1));
				}
				this.f0017b0.m000d5a(this.f0017ad, 0, this.f0017b1);
			}
			return this.f001840;
		}

		// Token: 0x06002A66 RID: 10854 RVA: 0x000EE2A0 File Offset: 0x000EC4A0
		private void m000d68()
		{
			if (this.m000d65() != 134695760)
			{
				throw new c00050e(string.Intern("Data descriptor signature not found"));
			}
			this.f001840.p0003a3 = ((long)this.m000d65() & (long)((ulong)-1));
			this.f0017b4 = (long)this.m000d65();
			this.f000b7c = (long)this.m000d65();
			this.f001840.p00013c = (this.f000b7c & (long)((ulong)-1));
			this.f001840.p0003a2 = (this.f0017b4 & (long)((ulong)-1));
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x000EE324 File Offset: 0x000EC524
		public void m000d69()
		{
			if (this.f001837 == null)
			{
				throw new InvalidOperationException("Closed.");
			}
			if (this.f001840 == null)
			{
				return;
			}
			if (this.f00183a == 8)
			{
				if ((this.f00183f & 8) != 0)
				{
					byte[] array = new byte[2048];
					while (this.Read(array, 0, array.Length) > 0)
					{
					}
					return;
				}
				this.f0017b4 -= (long)this.f0017b0.p000399;
				this.f001841 = (long)this.f0017b0.p0003aa;
			}
			if (this.f001841 > this.f0017b4 && this.f0017b4 >= 0L)
			{
				this.f001841 -= this.f0017b4;
			}
			else
			{
				this.f0017b4 -= this.f001841;
				this.f001841 = 0L;
				while (this.f0017b4 != 0L)
				{
					int num = (int)base.m000d4b(this.f0017b4 & (long)((ulong)-1));
					if (num <= 0)
					{
						throw new c00050e(string.Intern("zip archive ends early."));
					}
					this.f0017b4 -= (long)num;
				}
			}
			this.f000b7c = 0L;
			this.f001837.m0000c3();
			if (this.f00183a == 8)
			{
				this.f0017b0.m0000c3();
			}
			this.f001840 = null;
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06002A68 RID: 10856 RVA: 0x000EE460 File Offset: 0x000EC660
		public override int Available
		{
			get
			{
				if (this.f001840 == null)
				{
					return 0;
				}
				return 1;
			}
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x000EE470 File Offset: 0x000EC670
		public override int ReadByte()
		{
			byte[] array = new byte[1];
			if (this.Read(array, 0, 1) <= 0)
			{
				return -1;
			}
			return (int)(array[0] & byte.MaxValue);
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x000EE49C File Offset: 0x000EC69C
		public override int Read(byte[] b, int off, int len)
		{
			if (this.f001837 == null)
			{
				throw new InvalidOperationException("Closed.");
			}
			if (this.f001840 == null)
			{
				return 0;
			}
			bool flag = false;
			int num = this.f00183a;
			if (num != 0)
			{
				if (num == 8)
				{
					len = base.Read(b, off, len);
					if (len <= 0)
					{
						if (!this.f0017b0.p00039c)
						{
							throw new c00050e(string.Intern("Inflater not finished!?"));
						}
						this.f001841 = (long)this.f0017b0.p0003aa;
						if ((this.f00183f & 8) == 0 && ((long)this.f0017b0.p000399 != this.f0017b4 || (long)this.f0017b0.p00039b != this.f000b7c))
						{
							throw new c00050e(string.Concat(new object[]
							{
								string.Intern("size mismatch: "),
								this.f0017b4,
								";",
								this.f000b7c,
								" <-> ",
								this.f0017b0.p000399,
								";",
								this.f0017b0.p00039b
							}));
						}
						this.f0017b0.m0000c3();
						flag = true;
					}
				}
			}
			else
			{
				if ((long)len > this.f0017b4 && this.f0017b4 >= 0L)
				{
					len = (int)this.f0017b4;
				}
				len = this.m000d61(b, off, len);
				if (len > 0)
				{
					this.f0017b4 -= (long)len;
					this.f000b7c -= (long)len;
				}
				if (this.f0017b4 == 0L)
				{
					flag = true;
				}
				else if (len < 0)
				{
					throw new c00050e("EOF in stored block");
				}
				if (this.f0017b5 != null)
				{
					base.m000d4d(b, off, len);
				}
			}
			if (len > 0)
			{
				this.f001837.m000024(b, off, len);
			}
			if (flag)
			{
				if ((this.f00183f & 8) != 0)
				{
					this.m000d68();
				}
				if ((this.f001837.p000158 & (long)((ulong)-1)) != this.f001840.p0003a3 && this.f001840.p0003a3 != -1L)
				{
					throw new c00050e(string.Intern("CRC mismatch"));
				}
				this.f001837.m0000c3();
				this.f001840 = null;
			}
			return len;
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x000EE6D4 File Offset: 0x000EC8D4
		public override void Close()
		{
			base.Close();
			this.f001837 = null;
			this.f001840 = null;
		}

		// Token: 0x04002228 RID: 8744
		private c00050f f001837 = new c00050f();

		// Token: 0x04002229 RID: 8745
		private c00050d f001840;

		// Token: 0x0400222A RID: 8746
		private long f000b7c;

		// Token: 0x0400222B RID: 8747
		private int f00183a;

		// Token: 0x0400222C RID: 8748
		private int f00183f;

		// Token: 0x0400222D RID: 8749
		private long f001841;

		// Token: 0x0400222E RID: 8750
		private string f001842;
	}
}
