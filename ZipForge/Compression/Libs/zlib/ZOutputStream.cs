using System;
using System.IO;

namespace ComponentAce.Compression.Libs.zlib
{
	// Token: 0x0200008B RID: 139
	public class ZOutputStream : Stream
	{
		// Token: 0x060004FD RID: 1277 RVA: 0x0001E084 File Offset: 0x0001D084
		private void a()
		{
			this.flush_Renamed_Field = 0;
			this.buf = new byte[this.bufsize];
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x0001E09E File Offset: 0x0001D09E
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x0001E0A6 File Offset: 0x0001D0A6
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0001E0AF File Offset: 0x0001D0AF
		public virtual long TotalIn
		{
			get
			{
				return this.z.total_in;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0001E0BC File Offset: 0x0001D0BC
		public virtual long TotalOut
		{
			get
			{
				return this.z.total_out;
			}
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001E0CC File Offset: 0x0001D0CC
		public ZOutputStream(Stream out_Renamed)
		{
			this.a();
			this.a = out_Renamed;
			this.z.inflateInit();
			this.compress = false;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001E124 File Offset: 0x0001D124
		public ZOutputStream(Stream out_Renamed, int level)
		{
			this.a();
			this.a = out_Renamed;
			this.z.deflateInit(level);
			this.compress = true;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001E17A File Offset: 0x0001D17A
		public void WriteByte(int b)
		{
			this.buf1[0] = (byte)b;
			this.Write(this.buf1, 0, 1);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001E194 File Offset: 0x0001D194
		public override void WriteByte(byte b)
		{
			this.WriteByte((int)b);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001E1A0 File Offset: 0x0001D1A0
		public override void Write(byte[] b1, int off, int len)
		{
			if (len == 0)
			{
				return;
			}
			byte[] array = new byte[b1.Length];
			Array.Copy(b1, 0, array, 0, b1.Length);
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
				if (num != 0 && num != 1)
				{
					break;
				}
				this.a.Write(this.buf, 0, this.bufsize - this.z.avail_out);
				if (this.z.avail_in <= 0 && this.z.avail_out != 0)
				{
					return;
				}
			}
			throw new ZStreamException((this.compress ? "de" : "in") + "flating: " + this.z.msg);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001E2C4 File Offset: 0x0001D2C4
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
					this.a.Write(this.buf, 0, this.bufsize - this.z.avail_out);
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

		// Token: 0x06000508 RID: 1288 RVA: 0x0001E3D0 File Offset: 0x0001D3D0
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

		// Token: 0x06000509 RID: 1289 RVA: 0x0001E408 File Offset: 0x0001D408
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
				this.a.Close();
				this.a = null;
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001E458 File Offset: 0x0001D458
		public override void Flush()
		{
			this.a.Flush();
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001E465 File Offset: 0x0001D465
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001E468 File Offset: 0x0001D468
		public override void SetLength(long value)
		{
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001E46A File Offset: 0x0001D46A
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x0001E46E File Offset: 0x0001D46E
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0001E471 File Offset: 0x0001D471
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x0001E474 File Offset: 0x0001D474
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0001E477 File Offset: 0x0001D477
		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0001E47B File Offset: 0x0001D47B
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x0001E47F File Offset: 0x0001D47F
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

		// Token: 0x0400040B RID: 1035
		protected internal ZStream z = new ZStream();

		// Token: 0x0400040C RID: 1036
		protected internal int bufsize = 1048576;

		// Token: 0x0400040D RID: 1037
		protected internal int flush_Renamed_Field;

		// Token: 0x0400040E RID: 1038
		protected internal byte[] buf;

		// Token: 0x0400040F RID: 1039
		protected internal byte[] buf1 = new byte[1];

		// Token: 0x04000410 RID: 1040
		protected internal bool compress;

		// Token: 0x04000411 RID: 1041
		private Stream a;
	}
}
