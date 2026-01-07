using System;

namespace zlib
{
	// Token: 0x02000027 RID: 39
	internal sealed class ZStream
	{
		// Token: 0x060001E7 RID: 487 RVA: 0x0000E1C4 File Offset: 0x0000D1C4
		public int inflateInit()
		{
			return this.inflateInit(ZStream.DEF_WBITS);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000E1D1 File Offset: 0x0000D1D1
		public int inflateInit(int w)
		{
			this.istate = new Inflate();
			return this.istate.inflateInit(this, w);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000E1EB File Offset: 0x0000D1EB
		public int inflate(int f)
		{
			if (this.istate == null)
			{
				return -2;
			}
			return this.istate.inflate(this, f);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000E208 File Offset: 0x0000D208
		public int inflateEnd()
		{
			if (this.istate == null)
			{
				return -2;
			}
			int result = this.istate.inflateEnd(this);
			this.istate = null;
			return result;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000E235 File Offset: 0x0000D235
		public int inflateSync()
		{
			if (this.istate == null)
			{
				return -2;
			}
			return this.istate.inflateSync(this);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000E24E File Offset: 0x0000D24E
		public int inflateSetDictionary(byte[] dictionary, int dictLength)
		{
			if (this.istate == null)
			{
				return -2;
			}
			return this.istate.inflateSetDictionary(this, dictionary, dictLength);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000E269 File Offset: 0x0000D269
		public int deflateInit(int level)
		{
			return this.deflateInit(level, 15);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000E274 File Offset: 0x0000D274
		public int deflateInit(int level, int bits)
		{
			this.dstate = new Deflate();
			return this.dstate.deflateInit(this, level, bits);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000E28F File Offset: 0x0000D28F
		public int deflate(int flush)
		{
			if (this.dstate == null)
			{
				return -2;
			}
			return this.dstate.deflate(this, flush);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000E2AC File Offset: 0x0000D2AC
		public int deflateEnd()
		{
			if (this.dstate == null)
			{
				return -2;
			}
			int result = this.dstate.deflateEnd();
			this.dstate = null;
			return result;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000E2D8 File Offset: 0x0000D2D8
		public int deflateParams(int level, int strategy)
		{
			if (this.dstate == null)
			{
				return -2;
			}
			return this.dstate.deflateParams(this, level, strategy);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000E2F3 File Offset: 0x0000D2F3
		public int deflateSetDictionary(byte[] dictionary, int dictLength)
		{
			if (this.dstate == null)
			{
				return -2;
			}
			return this.dstate.deflateSetDictionary(this, dictionary, dictLength);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000E310 File Offset: 0x0000D310
		internal void flush_pending()
		{
			int pending = this.dstate.pending;
			if (pending > this.avail_out)
			{
				pending = this.avail_out;
			}
			if (pending == 0)
			{
				return;
			}
			if (this.dstate.pending_buf.Length <= this.dstate.pending_out || this.next_out.Length <= this.next_out_index || this.dstate.pending_buf.Length < this.dstate.pending_out + pending || this.next_out.Length < this.next_out_index + pending)
			{
				Console.Out.WriteLine(string.Concat(new object[]
				{
					this.dstate.pending_buf.Length,
					", ",
					this.dstate.pending_out,
					", ",
					this.next_out.Length,
					", ",
					this.next_out_index,
					", ",
					pending
				}));
				Console.Out.WriteLine("avail_out=" + this.avail_out);
			}
			Array.Copy(this.dstate.pending_buf, this.dstate.pending_out, this.next_out, this.next_out_index, pending);
			this.next_out_index += pending;
			this.dstate.pending_out += pending;
			this.total_out += (long)pending;
			this.avail_out -= pending;
			this.dstate.pending -= pending;
			if (this.dstate.pending == 0)
			{
				this.dstate.pending_out = 0;
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000E4D0 File Offset: 0x0000D4D0
		internal int read_buf(byte[] buf, int start, int size)
		{
			int num = this.avail_in;
			if (num > size)
			{
				num = size;
			}
			if (num == 0)
			{
				return 0;
			}
			this.avail_in -= num;
			if (this.dstate.noheader == 0)
			{
				this.adler = this._adler.adler32(this.adler, this.next_in, this.next_in_index, num);
			}
			Array.Copy(this.next_in, this.next_in_index, buf, start, num);
			this.next_in_index += num;
			this.total_in += (long)num;
			return num;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000E560 File Offset: 0x0000D560
		public void free()
		{
			this.next_in = null;
			this.next_out = null;
			this.msg = null;
			this._adler = null;
		}

		// Token: 0x040001A6 RID: 422
		private const int MAX_WBITS = 15;

		// Token: 0x040001A7 RID: 423
		private const int Z_NO_FLUSH = 0;

		// Token: 0x040001A8 RID: 424
		private const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x040001A9 RID: 425
		private const int Z_SYNC_FLUSH = 2;

		// Token: 0x040001AA RID: 426
		private const int Z_FULL_FLUSH = 3;

		// Token: 0x040001AB RID: 427
		private const int Z_FINISH = 4;

		// Token: 0x040001AC RID: 428
		private const int MAX_MEM_LEVEL = 9;

		// Token: 0x040001AD RID: 429
		private const int Z_OK = 0;

		// Token: 0x040001AE RID: 430
		private const int Z_STREAM_END = 1;

		// Token: 0x040001AF RID: 431
		private const int Z_NEED_DICT = 2;

		// Token: 0x040001B0 RID: 432
		private const int Z_ERRNO = -1;

		// Token: 0x040001B1 RID: 433
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x040001B2 RID: 434
		private const int Z_DATA_ERROR = -3;

		// Token: 0x040001B3 RID: 435
		private const int Z_MEM_ERROR = -4;

		// Token: 0x040001B4 RID: 436
		private const int Z_BUF_ERROR = -5;

		// Token: 0x040001B5 RID: 437
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x040001B6 RID: 438
		private static readonly int DEF_WBITS = 15;

		// Token: 0x040001B7 RID: 439
		public byte[] next_in;

		// Token: 0x040001B8 RID: 440
		public int next_in_index;

		// Token: 0x040001B9 RID: 441
		public int avail_in;

		// Token: 0x040001BA RID: 442
		public long total_in;

		// Token: 0x040001BB RID: 443
		public byte[] next_out;

		// Token: 0x040001BC RID: 444
		public int next_out_index;

		// Token: 0x040001BD RID: 445
		public int avail_out;

		// Token: 0x040001BE RID: 446
		public long total_out;

		// Token: 0x040001BF RID: 447
		public string msg;

		// Token: 0x040001C0 RID: 448
		internal Deflate dstate;

		// Token: 0x040001C1 RID: 449
		internal Inflate istate;

		// Token: 0x040001C2 RID: 450
		internal int data_type;

		// Token: 0x040001C3 RID: 451
		public long adler;

		// Token: 0x040001C4 RID: 452
		internal Adler32 _adler = new Adler32();
	}
}
