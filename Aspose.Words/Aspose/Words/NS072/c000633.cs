using System;
using System.IO;

namespace Aspose.Words.NS072
{
	// Token: 0x020005B8 RID: 1464
	internal abstract class c000633 : Stream
	{
		// Token: 0x060038D4 RID: 14548 RVA: 0x00131D7C File Offset: 0x0012FF7C
		protected c000633(Stream outputStream)
		{
			this.f001bdf = outputStream;
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x00131D8C File Offset: 0x0012FF8C
		public override void Flush()
		{
			this.f001bdf.Flush();
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x00131D9C File Offset: 0x0012FF9C
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.f001bdf.Seek(offset, origin);
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x00131DAC File Offset: 0x0012FFAC
		public override void SetLength(long value)
		{
			this.f001bdf.SetLength(value);
		}

		// Token: 0x060038D8 RID: 14552 RVA: 0x00131DBC File Offset: 0x0012FFBC
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.f001bdf.Read(buffer, offset, count);
		}

		// Token: 0x060038D9 RID: 14553 RVA: 0x00131DCC File Offset: 0x0012FFCC
		public override void Write(byte[] srcBuffer, int srcOffset, int srcCount)
		{
			this.f001bdf.Write(srcBuffer, srcOffset, srcCount);
		}

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x060038DA RID: 14554 RVA: 0x00131DDC File Offset: 0x0012FFDC
		public override bool CanRead
		{
			get
			{
				return this.f001bdf.CanRead;
			}
		}

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x060038DB RID: 14555 RVA: 0x00131DEC File Offset: 0x0012FFEC
		public override bool CanSeek
		{
			get
			{
				return this.f001bdf.CanSeek;
			}
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x060038DC RID: 14556 RVA: 0x00131DFC File Offset: 0x0012FFFC
		public override bool CanWrite
		{
			get
			{
				return this.f001bdf.CanWrite;
			}
		}

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x060038DD RID: 14557 RVA: 0x00131E0C File Offset: 0x0013000C
		public override long Length
		{
			get
			{
				return this.f001bdf.Length;
			}
		}

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x060038DE RID: 14558 RVA: 0x00131E1C File Offset: 0x0013001C
		// (set) Token: 0x060038DF RID: 14559 RVA: 0x00131E2C File Offset: 0x0013002C
		public override long Position
		{
			get
			{
				return this.f001bdf.Position;
			}
			set
			{
				this.f001bdf.Position = value;
			}
		}

		// Token: 0x040028B2 RID: 10418
		protected Stream f001bdf;
	}
}
