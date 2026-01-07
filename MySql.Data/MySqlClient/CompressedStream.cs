using System;
using System.IO;
using MySql.Data.MySqlClient.Properties;
using zlib;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000036 RID: 54
	internal class CompressedStream : Stream
	{
		// Token: 0x060002CE RID: 718 RVA: 0x00012FAD File Offset: 0x00011FAD
		public CompressedStream(Stream baseStream)
		{
			this.baseStream = baseStream;
			this.localByte = new byte[1];
			this.cache = new MemoryStream();
			this.inBufferRef = new WeakReference(this.inBuffer, false);
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00012FE5 File Offset: 0x00011FE5
		public override bool CanRead
		{
			get
			{
				return this.baseStream.CanRead;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00012FF2 File Offset: 0x00011FF2
		public override bool CanWrite
		{
			get
			{
				return this.baseStream.CanWrite;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00012FFF File Offset: 0x00011FFF
		public override bool CanSeek
		{
			get
			{
				return this.baseStream.CanSeek;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0001300C File Offset: 0x0001200C
		public override long Length
		{
			get
			{
				return this.baseStream.Length;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x00013019 File Offset: 0x00012019
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x00013026 File Offset: 0x00012026
		public override long Position
		{
			get
			{
				return this.baseStream.Position;
			}
			set
			{
				this.baseStream.Position = value;
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00013034 File Offset: 0x00012034
		public override void Close()
		{
			this.baseStream.Close();
			base.Close();
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00013047 File Offset: 0x00012047
		public override void SetLength(long value)
		{
			throw new NotSupportedException(Resources.CSNoSetLength);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00013053 File Offset: 0x00012053
		public override int ReadByte()
		{
			this.Read(this.localByte, 0, 1);
			return (int)this.localByte[0];
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0001306C File Offset: 0x0001206C
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Resources.BufferCannotBeNull);
			}
			if (offset < 0 || offset >= buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset", Resources.OffsetMustBeValid);
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentException(Resources.BufferNotLargeEnough, "buffer");
			}
			if (this.inPos == this.maxInPos)
			{
				this.PrepareNextPacket();
			}
			int num = Math.Min(count, this.maxInPos - this.inPos);
			int num2;
			if (this.zInStream != null)
			{
				num2 = this.zInStream.read(buffer, offset, num);
			}
			else
			{
				num2 = this.baseStream.Read(buffer, offset, num);
			}
			this.inPos += num2;
			if (this.inPos == this.maxInPos)
			{
				this.zInStream = null;
				this.inBufferRef.Target = this.inBuffer;
				this.inBuffer = null;
			}
			return num2;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0001314C File Offset: 0x0001214C
		private void PrepareNextPacket()
		{
			byte b = (byte)this.baseStream.ReadByte();
			byte b2 = (byte)this.baseStream.ReadByte();
			byte b3 = (byte)this.baseStream.ReadByte();
			int num = (int)b + ((int)b2 << 8) + ((int)b3 << 16);
			this.baseStream.ReadByte();
			int num2 = this.baseStream.ReadByte() + (this.baseStream.ReadByte() << 8) + (this.baseStream.ReadByte() << 16);
			if (num2 == 0)
			{
				num2 = num;
				this.zInStream = null;
			}
			else
			{
				this.ReadNextPacket(num);
				MemoryStream in_Renamed = new MemoryStream(this.inBuffer);
				this.zInStream = new ZInputStream(in_Renamed);
				this.zInStream.maxInput = (long)num;
			}
			this.inPos = 0;
			this.maxInPos = num2;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00013210 File Offset: 0x00012210
		private void ReadNextPacket(int len)
		{
			this.inBuffer = (byte[])this.inBufferRef.Target;
			if (this.inBuffer == null || this.inBuffer.Length < len)
			{
				this.inBuffer = new byte[len];
			}
			int num = 0;
			int num2;
			for (int i = len; i > 0; i -= num2)
			{
				num2 = this.baseStream.Read(this.inBuffer, num, i);
				num += num2;
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00013278 File Offset: 0x00012278
		private MemoryStream CompressCache()
		{
			if (this.cache.Length < 50L)
			{
				return null;
			}
			byte[] buffer = this.cache.GetBuffer();
			MemoryStream memoryStream = new MemoryStream();
			ZOutputStream zoutputStream = new ZOutputStream(memoryStream, -1);
			zoutputStream.Write(buffer, 0, (int)this.cache.Length);
			zoutputStream.finish();
			if (memoryStream.Length >= this.cache.Length)
			{
				return null;
			}
			return memoryStream;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000132E4 File Offset: 0x000122E4
		private void CompressAndSendCache()
		{
			byte[] buffer = this.cache.GetBuffer();
			byte value = buffer[3];
			buffer[3] = 0;
			MemoryStream memoryStream = this.CompressCache();
			long length;
			long num;
			if (memoryStream == null)
			{
				length = this.cache.Length;
				num = 0L;
			}
			else
			{
				length = memoryStream.Length;
				num = this.cache.Length;
			}
			this.baseStream.WriteByte((byte)(length & 255L));
			this.baseStream.WriteByte((byte)(length >> 8 & 255L));
			this.baseStream.WriteByte((byte)(length >> 16 & 255L));
			this.baseStream.WriteByte(value);
			this.baseStream.WriteByte((byte)(num & 255L));
			this.baseStream.WriteByte((byte)(num >> 8 & 255L));
			this.baseStream.WriteByte((byte)(num >> 16 & 255L));
			if (memoryStream == null)
			{
				this.baseStream.Write(buffer, 0, (int)this.cache.Length);
			}
			else
			{
				byte[] buffer2 = memoryStream.GetBuffer();
				this.baseStream.Write(buffer2, 0, (int)memoryStream.Length);
			}
			this.baseStream.Flush();
			this.cache.SetLength(0L);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0001341A File Offset: 0x0001241A
		public override void Flush()
		{
			if (!this.InputDone())
			{
				return;
			}
			this.CompressAndSendCache();
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0001342C File Offset: 0x0001242C
		private bool InputDone()
		{
			if (this.cache.Length < 4L)
			{
				return false;
			}
			byte[] buffer = this.cache.GetBuffer();
			int num = (int)buffer[0] + ((int)buffer[1] << 8) + ((int)buffer[2] << 16);
			return this.cache.Length >= (long)(num + 4);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0001347B File Offset: 0x0001247B
		public override void WriteByte(byte value)
		{
			this.cache.WriteByte(value);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00013489 File Offset: 0x00012489
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.cache.Write(buffer, offset, count);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00013499 File Offset: 0x00012499
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.baseStream.Seek(offset, origin);
		}

		// Token: 0x04000227 RID: 551
		private Stream baseStream;

		// Token: 0x04000228 RID: 552
		private MemoryStream cache;

		// Token: 0x04000229 RID: 553
		private byte[] localByte;

		// Token: 0x0400022A RID: 554
		private byte[] inBuffer;

		// Token: 0x0400022B RID: 555
		private WeakReference inBufferRef;

		// Token: 0x0400022C RID: 556
		private int inPos;

		// Token: 0x0400022D RID: 557
		private int maxInPos;

		// Token: 0x0400022E RID: 558
		private ZInputStream zInStream;
	}
}
