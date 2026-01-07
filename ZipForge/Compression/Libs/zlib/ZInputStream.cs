using System;
using System.IO;

namespace ComponentAce.Compression.Libs.zlib
{
	// Token: 0x0200008C RID: 140
	public class ZInputStream : BinaryReader
	{
		// Token: 0x06000514 RID: 1300 RVA: 0x0001E481 File Offset: 0x0001D481
		internal void a()
		{
			this.flush = 0;
			this.buf = new byte[this.bufsize];
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0001E49B File Offset: 0x0001D49B
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x0001E4A3 File Offset: 0x0001D4A3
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0001E4AC File Offset: 0x0001D4AC
		public virtual long TotalIn
		{
			get
			{
				return this.z.total_in;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0001E4B9 File Offset: 0x0001D4B9
		public virtual long TotalOut
		{
			get
			{
				return this.z.total_out;
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001E4C8 File Offset: 0x0001D4C8
		public ZInputStream(Stream in_Renamed) : base(in_Renamed)
		{
			this.a();
			this.a = in_Renamed;
			this.z.inflateInit();
			this.compress = false;
			this.z.next_in = this.buf;
			this.z.next_in_index = 0;
			this.z.avail_in = 0;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0001E548 File Offset: 0x0001D548
		public ZInputStream(Stream in_Renamed, int level) : base(in_Renamed)
		{
			this.a();
			this.a = in_Renamed;
			this.z.deflateInit(level);
			this.compress = true;
			this.z.next_in = this.buf;
			this.z.next_in_index = 0;
			this.z.avail_in = 0;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0001E5C8 File Offset: 0x0001D5C8
		public override int Read()
		{
			if (this.read(this.buf1, 0, 1) == -1)
			{
				return -1;
			}
			return (int)(this.buf1[0] & byte.MaxValue);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001E5EC File Offset: 0x0001D5EC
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
				if (this.z.avail_in == 0 && !this.b)
				{
					this.z.next_in_index = 0;
					this.z.avail_in = SupportClass.ReadInput(this.a, this.buf, 0, this.bufsize);
					if (this.z.avail_in == -1)
					{
						this.z.avail_in = 0;
						this.b = true;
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
				if (this.b && num == -5)
				{
					break;
				}
				if (num != 0 && num != 1)
				{
					goto Block_9;
				}
				if (this.b && this.z.avail_out == len)
				{
					return -1;
				}
				if (this.z.avail_out != len || num != 0)
				{
					goto IL_12D;
				}
			}
			return -1;
			Block_9:
			throw new ZStreamException((this.compress ? "de" : "in") + "flating: " + this.z.msg);
			IL_12D:
			return len - this.z.avail_out;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001E734 File Offset: 0x0001D734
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

		// Token: 0x0600051E RID: 1310 RVA: 0x0001E767 File Offset: 0x0001D767
		public override void Close()
		{
			this.a.Close();
		}

		// Token: 0x04000412 RID: 1042
		protected ZStream z = new ZStream();

		// Token: 0x04000413 RID: 1043
		protected int bufsize = 512;

		// Token: 0x04000414 RID: 1044
		protected int flush;

		// Token: 0x04000415 RID: 1045
		protected byte[] buf;

		// Token: 0x04000416 RID: 1046
		protected byte[] buf1 = new byte[1];

		// Token: 0x04000417 RID: 1047
		protected bool compress;

		// Token: 0x04000418 RID: 1048
		internal Stream a;

		// Token: 0x04000419 RID: 1049
		internal bool b;
	}
}
