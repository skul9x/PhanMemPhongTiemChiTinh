using System;
using System.IO;

namespace Aspose.Words.NS057
{
	// Token: 0x0200048E RID: 1166
	internal class c000505 : Stream
	{
		// Token: 0x060029D9 RID: 10713 RVA: 0x000EB344 File Offset: 0x000E9544
		public c000505(Stream baseInputStream) : this(baseInputStream, new c000517(), 4096)
		{
		}

		// Token: 0x060029DA RID: 10714 RVA: 0x000EB358 File Offset: 0x000E9558
		public c000505(Stream baseInputStream, c000517 inf) : this(baseInputStream, inf, 4096)
		{
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x000EB368 File Offset: 0x000E9568
		public c000505(Stream baseInputStream, c000517 inf, int size)
		{
			this.f0017b3 = baseInputStream;
			this.f0017b0 = inf;
			try
			{
				this.f0017b1 = (int)baseInputStream.Length;
			}
			catch (Exception)
			{
				this.f0017b1 = 0;
			}
			if (size <= 0)
			{
				throw new ArgumentOutOfRangeException("size <= 0");
			}
			this.f0017ad = new byte[size];
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x060029DC RID: 10716 RVA: 0x000EB3DC File Offset: 0x000E95DC
		public override bool CanRead
		{
			get
			{
				return this.f0017b3.CanRead;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x060029DD RID: 10717 RVA: 0x000EB3EC File Offset: 0x000E95EC
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x060029DE RID: 10718 RVA: 0x000EB3F0 File Offset: 0x000E95F0
		public override bool CanWrite
		{
			get
			{
				return this.f0017b3.CanWrite;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x060029DF RID: 10719 RVA: 0x000EB400 File Offset: 0x000E9600
		public override long Length
		{
			get
			{
				return (long)this.f0017b1;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x060029E0 RID: 10720 RVA: 0x000EB40C File Offset: 0x000E960C
		// (set) Token: 0x060029E1 RID: 10721 RVA: 0x000EB41C File Offset: 0x000E961C
		public override long Position
		{
			get
			{
				return this.f0017b3.Position;
			}
			set
			{
				this.f0017b3.Position = value;
			}
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x000EB42C File Offset: 0x000E962C
		public override void Flush()
		{
			this.f0017b3.Flush();
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x000EB43C File Offset: 0x000E963C
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(string.Intern("Seek not supported"));
		}

		// Token: 0x060029E4 RID: 10724 RVA: 0x000EB450 File Offset: 0x000E9650
		public override void SetLength(long val)
		{
			this.f0017b3.SetLength(val);
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x000EB460 File Offset: 0x000E9660
		public override void Write(byte[] array, int offset, int count)
		{
			this.f0017b3.Write(array, offset, count);
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x000EB470 File Offset: 0x000E9670
		public override void WriteByte(byte val)
		{
			this.f0017b3.WriteByte(val);
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x000EB480 File Offset: 0x000E9680
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException(string.Intern("Asynch write not currently supported"));
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x060029E8 RID: 10728 RVA: 0x000EB494 File Offset: 0x000E9694
		public virtual int Available
		{
			get
			{
				if (!this.f0017b0.p00039c)
				{
					return 1;
				}
				return 0;
			}
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x000EB4A8 File Offset: 0x000E96A8
		public override void Close()
		{
			this.f0017b3.Close();
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x000EB4B8 File Offset: 0x000E96B8
		protected void m0008ab()
		{
			this.f0017b1 = this.f0017b3.Read(this.f0017ad, 0, this.f0017ad.Length);
			if (this.f0017b5 != null)
			{
				this.m000d4d(this.f0017ad, 0, Math.Min((int)(this.f0017b4 - (long)this.f0017b0.p000399), this.f0017ad.Length));
			}
			if (this.f0017b1 <= 0)
			{
				throw new InvalidOperationException(string.Intern("Deflated stream ends early."));
			}
			this.f0017b0.m000d5a(this.f0017ad, 0, this.f0017b1);
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x000EB550 File Offset: 0x000E9750
		public override int ReadByte()
		{
			int num = this.Read(this.f0017b2, 0, 1);
			if (num > 0)
			{
				return (int)(this.f0017b2[0] & byte.MaxValue);
			}
			return -1;
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x000EB580 File Offset: 0x000E9780
		public override int Read(byte[] b, int off, int len)
		{
			int num;
			for (;;)
			{
				try
				{
					num = this.f0017b0.m0008c6(b, off, len);
				}
				catch (Exception ex)
				{
					throw new c00050e(ex.ToString());
				}
				if (num > 0)
				{
					break;
				}
				if (this.f0017b0.p0003a9)
				{
					goto Block_2;
				}
				if (this.f0017b0.p00039c)
				{
					return 0;
				}
				if (!this.f0017b0.p00039d)
				{
					goto IL_6A;
				}
				this.m0008ab();
			}
			return num;
			Block_2:
			throw new c00050e(string.Intern("Need a dictionary"));
			IL_6A:
			throw new InvalidOperationException(string.Intern("Don't know what to do"));
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x000EB618 File Offset: 0x000E9818
		public long m000d4b(long p0)
		{
			if (p0 < 0L)
			{
				throw new ArgumentOutOfRangeException("n");
			}
			int num = 2048;
			if (p0 < (long)num)
			{
				num = (int)p0;
			}
			byte[] array = new byte[num];
			return (long)this.f0017b3.Read(array, 0, array.Length);
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x000EB65C File Offset: 0x000E985C
		protected byte m000d4c()
		{
			uint num = (this.f000050[2] & 65535U) | 2U;
			return (byte)(num * (num ^ 1U) >> 8);
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x000EB684 File Offset: 0x000E9884
		protected void m000d4d(byte[] p0, int p1, int p2)
		{
			for (int i = p1; i < p1 + p2; i++)
			{
				int num = i;
				p0[num] ^= this.m000d4c();
				this.m000d4f(p0[i]);
			}
		}

		// Token: 0x060029F0 RID: 10736 RVA: 0x000EB6BC File Offset: 0x000E98BC
		protected void m000d4e(string p0)
		{
			this.f000050 = new uint[]
			{
				305419896U,
				591751049U,
				878082192U
			};
			for (int i = 0; i < p0.Length; i++)
			{
				this.m000d4f((byte)p0[i]);
			}
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x000EB700 File Offset: 0x000E9900
		protected void m000d4f(byte p0)
		{
			this.f000050[0] = c00050f.m0013b4(this.f000050[0], p0);
			this.f000050[1] = this.f000050[1] + (uint)((byte)this.f000050[0]);
			this.f000050[1] = this.f000050[1] * 134775813U + 1U;
			this.f000050[2] = c00050f.m0013b4(this.f000050[2], (byte)(this.f000050[1] >> 24));
		}

		// Token: 0x04002186 RID: 8582
		protected c000517 f0017b0;

		// Token: 0x04002187 RID: 8583
		protected byte[] f0017ad;

		// Token: 0x04002188 RID: 8584
		protected int f0017b1;

		// Token: 0x04002189 RID: 8585
		private byte[] f0017b2 = new byte[1];

		// Token: 0x0400218A RID: 8586
		protected Stream f0017b3;

		// Token: 0x0400218B RID: 8587
		protected long f0017b4;

		// Token: 0x0400218C RID: 8588
		protected byte[] f0017b5;

		// Token: 0x0400218D RID: 8589
		private uint[] f000050;
	}
}
