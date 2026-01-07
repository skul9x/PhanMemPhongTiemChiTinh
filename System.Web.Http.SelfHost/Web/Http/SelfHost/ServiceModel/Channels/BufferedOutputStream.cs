using System;
using System.IO;
using System.ServiceModel.Channels;
using System.Web.Http.SelfHost.Properties;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x02000027 RID: 39
	internal class BufferedOutputStream : Stream
	{
		// Token: 0x060001AF RID: 431 RVA: 0x0000757B File Offset: 0x0000577B
		public BufferedOutputStream()
		{
			this._chunks = new byte[4][];
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000758F File Offset: 0x0000578F
		public BufferedOutputStream(int initialSize, int maxSize, BufferManager bufferManager) : this()
		{
			this.Reinitialize(initialSize, maxSize, bufferManager);
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x000075A0 File Offset: 0x000057A0
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x000075A3 File Offset: 0x000057A3
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x000075A6 File Offset: 0x000057A6
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x000075A9 File Offset: 0x000057A9
		public override long Length
		{
			get
			{
				return (long)this._totalSize;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x000075B2 File Offset: 0x000057B2
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x000075C4 File Offset: 0x000057C4
		public override long Position
		{
			get
			{
				throw Error.NotSupported(SRResources.SeekNotSupported, new object[0]);
			}
			set
			{
				throw Error.NotSupported(SRResources.SeekNotSupported, new object[0]);
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000075D6 File Offset: 0x000057D6
		public void Reinitialize(int initialSize, int maxSizeQuota, BufferManager bufferManager)
		{
			this.Reinitialize(initialSize, maxSizeQuota, maxSizeQuota, bufferManager);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x000075E4 File Offset: 0x000057E4
		public void Reinitialize(int initialSize, int maxSizeQuota, int effectiveMaxSize, BufferManager bufferManager)
		{
			if (bufferManager == null)
			{
				throw Error.ArgumentNull("bufferManager");
			}
			this._theMaxSizeQuota = maxSizeQuota;
			this._maxSize = effectiveMaxSize;
			this._bufferManager = bufferManager;
			this._currentChunk = bufferManager.TakeBuffer(initialSize);
			this._currentChunkSize = 0;
			this._totalSize = 0;
			this._chunkCount = 1;
			this._chunks[0] = this._currentChunk;
			this._initialized = true;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000764E File Offset: 0x0000584E
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw Error.NotSupported(SRResources.ReadNotSupported, new object[0]);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00007660 File Offset: 0x00005860
		public override int EndRead(IAsyncResult asyncResult)
		{
			throw Error.NotSupported(SRResources.ReadNotSupported, new object[0]);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00007672 File Offset: 0x00005872
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			this.Write(buffer, offset, count);
			return new CompletedAsyncResult(callback, state);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00007686 File Offset: 0x00005886
		public override void EndWrite(IAsyncResult asyncResult)
		{
			CompletedAsyncResult.End(asyncResult);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00007690 File Offset: 0x00005890
		public void Clear()
		{
			if (!this._callerReturnsBuffer)
			{
				for (int i = 0; i < this._chunkCount; i++)
				{
					this._bufferManager.ReturnBuffer(this._chunks[i]);
					this._chunks[i] = null;
				}
			}
			this._callerReturnsBuffer = false;
			this._initialized = false;
			this._bufferReturned = false;
			this._chunkCount = 0;
			this._currentChunk = null;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000076F5 File Offset: 0x000058F5
		public override void Close()
		{
			this.Clear();
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000076FD File Offset: 0x000058FD
		public override void Flush()
		{
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000076FF File Offset: 0x000058FF
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw Error.NotSupported(SRResources.ReadNotSupported, new object[0]);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00007711 File Offset: 0x00005911
		public override int ReadByte()
		{
			throw Error.NotSupported(SRResources.ReadNotSupported, new object[0]);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00007723 File Offset: 0x00005923
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw Error.NotSupported(SRResources.SeekNotSupported, new object[0]);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00007735 File Offset: 0x00005935
		public override void SetLength(long value)
		{
			throw Error.NotSupported(SRResources.SeekNotSupported, new object[0]);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00007748 File Offset: 0x00005948
		public MemoryStream ToMemoryStream()
		{
			int count;
			byte[] buffer = this.ToArray(out count);
			return new MemoryStream(buffer, 0, count);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00007768 File Offset: 0x00005968
		public byte[] ToArray(out int bufferSize)
		{
			byte[] array;
			if (this._chunkCount == 1)
			{
				array = this._currentChunk;
				bufferSize = this._currentChunkSize;
				this._callerReturnsBuffer = true;
			}
			else
			{
				array = this._bufferManager.TakeBuffer(this._totalSize);
				int num = 0;
				int num2 = this._chunkCount - 1;
				for (int i = 0; i < num2; i++)
				{
					byte[] array2 = this._chunks[i];
					Buffer.BlockCopy(array2, 0, array, num, array2.Length);
					num += array2.Length;
				}
				Buffer.BlockCopy(this._currentChunk, 0, array, num, this._currentChunkSize);
				bufferSize = this._totalSize;
			}
			this._bufferReturned = true;
			return array;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00007802 File Offset: 0x00005A02
		public void Skip(int size)
		{
			this.WriteCore(null, 0, size);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000780D File Offset: 0x00005A0D
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.WriteCore(buffer, offset, count);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00007818 File Offset: 0x00005A18
		public override void WriteByte(byte value)
		{
			if (this._totalSize == this._maxSize)
			{
				throw this.CreateQuotaExceededException(this._maxSize);
			}
			if (this._currentChunkSize == this._currentChunk.Length)
			{
				this.AllocNextChunk(1);
			}
			this._currentChunk[this._currentChunkSize++] = value;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00007870 File Offset: 0x00005A70
		protected virtual Exception CreateQuotaExceededException(int maxSizeQuota)
		{
			return new InvalidOperationException(Error.Format(SRResources.BufferedOutputStreamQuotaExceeded, new object[]
			{
				maxSizeQuota
			}));
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000078A0 File Offset: 0x00005AA0
		private void WriteCore(byte[] buffer, int offset, int size)
		{
			if (size < 0)
			{
				throw Error.ArgumentOutOfRange("size", size, SRResources.ValueMustBeNonNegative, new object[0]);
			}
			if (2147483647 - size < this._totalSize)
			{
				throw this.CreateQuotaExceededException(this._theMaxSizeQuota);
			}
			int num = this._totalSize + size;
			if (num > this._maxSize)
			{
				throw this.CreateQuotaExceededException(this._theMaxSizeQuota);
			}
			int num2 = this._currentChunk.Length - this._currentChunkSize;
			if (size > num2)
			{
				if (num2 > 0)
				{
					if (buffer != null)
					{
						Buffer.BlockCopy(buffer, offset, this._currentChunk, this._currentChunkSize, num2);
					}
					this._currentChunkSize = this._currentChunk.Length;
					offset += num2;
					size -= num2;
				}
				this.AllocNextChunk(size);
			}
			if (buffer != null)
			{
				Buffer.BlockCopy(buffer, offset, this._currentChunk, this._currentChunkSize, size);
			}
			this._totalSize = num;
			this._currentChunkSize += size;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00007984 File Offset: 0x00005B84
		private void AllocNextChunk(int minimumChunkSize)
		{
			int num;
			if (this._currentChunk.Length > 1073741823)
			{
				num = int.MaxValue;
			}
			else
			{
				num = this._currentChunk.Length * 2;
			}
			if (minimumChunkSize > num)
			{
				num = minimumChunkSize;
			}
			byte[] array = this._bufferManager.TakeBuffer(num);
			if (this._chunkCount == this._chunks.Length)
			{
				byte[][] array2 = new byte[this._chunks.Length * 2][];
				Array.Copy(this._chunks, array2, this._chunks.Length);
				this._chunks = array2;
			}
			this._chunks[this._chunkCount++] = array;
			this._currentChunk = array;
			this._currentChunkSize = 0;
		}

		// Token: 0x04000080 RID: 128
		private BufferManager _bufferManager;

		// Token: 0x04000081 RID: 129
		private byte[][] _chunks;

		// Token: 0x04000082 RID: 130
		private int _chunkCount;

		// Token: 0x04000083 RID: 131
		private byte[] _currentChunk;

		// Token: 0x04000084 RID: 132
		private int _currentChunkSize;

		// Token: 0x04000085 RID: 133
		private int _maxSize;

		// Token: 0x04000086 RID: 134
		private int _theMaxSizeQuota;

		// Token: 0x04000087 RID: 135
		private int _totalSize;

		// Token: 0x04000088 RID: 136
		private bool _callerReturnsBuffer;

		// Token: 0x04000089 RID: 137
		private bool _bufferReturned;

		// Token: 0x0400008A RID: 138
		private bool _initialized;
	}
}
