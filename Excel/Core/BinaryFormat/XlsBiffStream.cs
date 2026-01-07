using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000024 RID: 36
	internal class XlsBiffStream : XlsStream
	{
		// Token: 0x06000079 RID: 121 RVA: 0x000033E4 File Offset: 0x000015E4
		public XlsBiffStream(XlsHeader hdr, uint streamStart, bool isMini, XlsRootDirectory rootDir, ExcelBinaryReader reader) : base(hdr, streamStart, isMini, rootDir)
		{
			this.reader = reader;
			this.bytes = base.ReadStream();
			this.m_size = this.bytes.Length;
			this.m_offset = 0;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600007A RID: 122 RVA: 0x0000341A File Offset: 0x0000161A
		public int Size
		{
			get
			{
				return this.m_size;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00003422 File Offset: 0x00001622
		public int Position
		{
			get
			{
				return this.m_offset;
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000342A File Offset: 0x0000162A
		[Obsolete("Use BIFF-specific methods for this stream")]
		public new byte[] ReadStream()
		{
			return this.bytes;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003434 File Offset: 0x00001634
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void Seek(int offset, SeekOrigin origin)
		{
			switch (origin)
			{
			case SeekOrigin.Begin:
				this.m_offset = offset;
				break;
			case SeekOrigin.Current:
				this.m_offset += offset;
				break;
			case SeekOrigin.End:
				this.m_offset = this.m_size - offset;
				break;
			}
			if (this.m_offset < 0)
			{
				throw new ArgumentOutOfRangeException(string.Format("{0} On offset={1}", "BIFF Stream error: Moving before stream start.", offset));
			}
			if (this.m_offset > this.m_size)
			{
				throw new ArgumentOutOfRangeException(string.Format("{0} On offset={1}", "BIFF Stream error: Moving after stream end.", offset));
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000034CC File Offset: 0x000016CC
		[MethodImpl(MethodImplOptions.Synchronized)]
		public XlsBiffRecord Read()
		{
			if ((ulong)this.m_offset >= (ulong)((long)this.bytes.Length))
			{
				return null;
			}
			XlsBiffRecord record = XlsBiffRecord.GetRecord(this.bytes, (uint)this.m_offset, this.reader);
			this.m_offset += record.Size;
			if (this.m_offset > this.m_size)
			{
				return null;
			}
			return record;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000352C File Offset: 0x0000172C
		public XlsBiffRecord ReadAt(int offset)
		{
			if ((ulong)offset >= (ulong)((long)this.bytes.Length))
			{
				return null;
			}
			XlsBiffRecord record = XlsBiffRecord.GetRecord(this.bytes, (uint)offset, this.reader);
			if (this.reader.ReadOption == ReadOption.Strict && this.m_offset + record.Size > this.m_size)
			{
				return null;
			}
			return record;
		}

		// Token: 0x040000BF RID: 191
		private readonly ExcelBinaryReader reader;

		// Token: 0x040000C0 RID: 192
		private readonly byte[] bytes;

		// Token: 0x040000C1 RID: 193
		private readonly int m_size;

		// Token: 0x040000C2 RID: 194
		private int m_offset;
	}
}
