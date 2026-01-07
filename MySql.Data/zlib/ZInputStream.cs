using System;
using System.IO;

namespace zlib
{
	// Token: 0x02000003 RID: 3
	internal class ZInputStream : BinaryReader
	{
		// Token: 0x0600000A RID: 10 RVA: 0x0000236C File Offset: 0x0000136C
		private void InitBlock()
		{
			this.flush = 0;
			this.buf = new byte[this.bufsize];
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002386 File Offset: 0x00001386
		// (set) Token: 0x0600000C RID: 12 RVA: 0x0000238E File Offset: 0x0000138E
		public virtual int FlushMode
		{
			get
			{
				return this.flush;
			}
			set
			{
				this.flush = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002397 File Offset: 0x00001397
		public virtual long TotalIn
		{
			get
			{
				return this.z.total_in;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000023A4 File Offset: 0x000013A4
		public virtual long TotalOut
		{
			get
			{
				return this.z.total_out;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000023B4 File Offset: 0x000013B4
		public ZInputStream(Stream in_Renamed) : base(in_Renamed)
		{
			this.InitBlock();
			this.in_Renamed = in_Renamed;
			this.z.inflateInit();
			this.compress = false;
			this.z.next_in = this.buf;
			this.z.next_in_index = 0;
			this.z.avail_in = 0;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002434 File Offset: 0x00001434
		public ZInputStream(Stream in_Renamed, int level) : base(in_Renamed)
		{
			this.InitBlock();
			this.in_Renamed = in_Renamed;
			this.z.deflateInit(level);
			this.compress = true;
			this.z.next_in = this.buf;
			this.z.next_in_index = 0;
			this.z.avail_in = 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000024B4 File Offset: 0x000014B4
		public override int Read()
		{
			if (this.read(this.buf1, 0, 1) == -1)
			{
				return -1;
			}
			return (int)(this.buf1[0] & byte.MaxValue);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000024D8 File Offset: 0x000014D8
		public int read(byte[] b, int off, int len)
		{
			if (len == 0)
			{
				return 0;
			}
			this.z.next_out = b;
			this.z.next_out_index = off;
			this.z.avail_out = len;
			for (;;)
			{
				if (this.z.avail_in == 0 && !this.nomoreinput)
				{
					this.z.next_in_index = 0;
					int count = this.bufsize;
					if (this.maxInput > 0L)
					{
						if (this.TotalIn < this.maxInput)
						{
							count = (int)Math.Min(this.maxInput - this.TotalIn, (long)this.bufsize);
						}
						else
						{
							this.z.avail_in = -1;
						}
					}
					if (this.z.avail_in != -1)
					{
						this.z.avail_in = SupportClass.ReadInput(this.in_Renamed, this.buf, 0, count);
					}
					if (this.z.avail_in == -1)
					{
						this.z.avail_in = 0;
						this.nomoreinput = true;
					}
				}
				int num;
				if (this.compress)
				{
					num = this.z.deflate(this.flush);
				}
				else
				{
					num = this.z.inflate(this.flush);
				}
				if (this.nomoreinput && num == -5)
				{
					break;
				}
				if (num != 0 && num != 1)
				{
					goto Block_12;
				}
				if (this.nomoreinput && this.z.avail_out == len)
				{
					return -1;
				}
				if (this.z.avail_out <= 0 || num != 0)
				{
					goto IL_184;
				}
			}
			return -1;
			Block_12:
			throw new ZStreamException((this.compress ? "de" : "in") + "flating: " + this.z.msg);
			IL_184:
			return len - this.z.avail_out;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002678 File Offset: 0x00001678
		public long skip(long n)
		{
			int num = 512;
			if (n < (long)num)
			{
				num = (int)n;
			}
			byte[] array = new byte[num];
			return (long)SupportClass.ReadInput(this.BaseStream, array, 0, array.Length);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000026AB File Offset: 0x000016AB
		public override void Close()
		{
			this.in_Renamed.Close();
		}

		// Token: 0x04000009 RID: 9
		public long maxInput;

		// Token: 0x0400000A RID: 10
		protected internal ZStream z = new ZStream();

		// Token: 0x0400000B RID: 11
		protected internal int bufsize = 512;

		// Token: 0x0400000C RID: 12
		protected internal int flush;

		// Token: 0x0400000D RID: 13
		protected internal byte[] buf;

		// Token: 0x0400000E RID: 14
		protected internal byte[] buf1 = new byte[1];

		// Token: 0x0400000F RID: 15
		protected internal bool compress;

		// Token: 0x04000010 RID: 16
		private Stream in_Renamed;

		// Token: 0x04000011 RID: 17
		private bool nomoreinput;
	}
}
