using System;
using System.IO;

namespace zlib
{
	// Token: 0x02000015 RID: 21
	internal class ZOutputStream : Stream
	{
		// Token: 0x060000AD RID: 173 RVA: 0x000060EF File Offset: 0x000050EF
		private void InitBlock()
		{
			this.flush_Renamed_Field = 0;
			this.buf = new byte[this.bufsize];
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00006109 File Offset: 0x00005109
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00006111 File Offset: 0x00005111
		public virtual int FlushMode
		{
			get
			{
				return this.flush_Renamed_Field;
			}
			set
			{
				this.flush_Renamed_Field = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000611A File Offset: 0x0000511A
		public virtual long TotalIn
		{
			get
			{
				return this.z.total_in;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00006127 File Offset: 0x00005127
		public virtual long TotalOut
		{
			get
			{
				return this.z.total_out;
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00006134 File Offset: 0x00005134
		public ZOutputStream(Stream out_Renamed)
		{
			this.InitBlock();
			this.out_Renamed = out_Renamed;
			this.z.inflateInit();
			this.compress = false;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000618C File Offset: 0x0000518C
		public ZOutputStream(Stream out_Renamed, int level)
		{
			this.InitBlock();
			this.out_Renamed = out_Renamed;
			this.z.deflateInit(level);
			this.compress = true;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000061E2 File Offset: 0x000051E2
		public void WriteByte(int b)
		{
			this.buf1[0] = (byte)b;
			this.Write(this.buf1, 0, 1);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000061FC File Offset: 0x000051FC
		public override void WriteByte(byte b)
		{
			this.WriteByte((int)b);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00006208 File Offset: 0x00005208
		public override void Write(byte[] b1, int off, int len)
		{
			if (len == 0)
			{
				return;
			}
			byte[] array = new byte[b1.Length];
			Array.Copy(b1, array, b1.Length);
			this.z.next_in = array;
			this.z.next_in_index = off;
			this.z.avail_in = len;
			for (;;)
			{
				this.z.next_out = this.buf;
				this.z.next_out_index = 0;
				this.z.avail_out = this.bufsize;
				int num;
				if (this.compress)
				{
					num = this.z.deflate(this.flush_Renamed_Field);
				}
				else
				{
					num = this.z.inflate(this.flush_Renamed_Field);
				}
				if (num != 0)
				{
					break;
				}
				this.out_Renamed.Write(this.buf, 0, this.bufsize - this.z.avail_out);
				if (this.z.avail_in <= 0 && this.z.avail_out != 0)
				{
					return;
				}
			}
			throw new ZStreamException((this.compress ? "de" : "in") + "flating: " + this.z.msg);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00006324 File Offset: 0x00005324
		public virtual void finish()
		{
			for (;;)
			{
				this.z.next_out = this.buf;
				this.z.next_out_index = 0;
				this.z.avail_out = this.bufsize;
				int num;
				if (this.compress)
				{
					num = this.z.deflate(4);
				}
				else
				{
					num = this.z.inflate(4);
				}
				if (num != 1 && num != 0)
				{
					break;
				}
				if (this.bufsize - this.z.avail_out > 0)
				{
					this.out_Renamed.Write(this.buf, 0, this.bufsize - this.z.avail_out);
				}
				if (this.z.avail_in <= 0 && this.z.avail_out != 0)
				{
					goto Block_6;
				}
			}
			throw new ZStreamException((this.compress ? "de" : "in") + "flating: " + this.z.msg);
			Block_6:
			try
			{
				this.Flush();
			}
			catch
			{
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00006430 File Offset: 0x00005430
		public virtual void end()
		{
			if (this.compress)
			{
				this.z.deflateEnd();
			}
			else
			{
				this.z.inflateEnd();
			}
			this.z.free();
			this.z = null;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00006468 File Offset: 0x00005468
		public override void Close()
		{
			try
			{
				this.finish();
			}
			catch
			{
			}
			finally
			{
				this.end();
				this.out_Renamed.Close();
				this.out_Renamed = null;
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000064B8 File Offset: 0x000054B8
		public override void Flush()
		{
			this.out_Renamed.Flush();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000064C5 File Offset: 0x000054C5
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000064C8 File Offset: 0x000054C8
		public override void SetLength(long value)
		{
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000064CA File Offset: 0x000054CA
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000064CE File Offset: 0x000054CE
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000064D1 File Offset: 0x000054D1
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000064D4 File Offset: 0x000054D4
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000064D7 File Offset: 0x000054D7
		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000064DB File Offset: 0x000054DB
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000064DF File Offset: 0x000054DF
		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		// Token: 0x040000E1 RID: 225
		protected internal ZStream z = new ZStream();

		// Token: 0x040000E2 RID: 226
		protected internal int bufsize = 512;

		// Token: 0x040000E3 RID: 227
		protected internal int flush_Renamed_Field;

		// Token: 0x040000E4 RID: 228
		protected internal byte[] buf;

		// Token: 0x040000E5 RID: 229
		protected internal byte[] buf1 = new byte[1];

		// Token: 0x040000E6 RID: 230
		protected internal bool compress;

		// Token: 0x040000E7 RID: 231
		private Stream out_Renamed;
	}
}
