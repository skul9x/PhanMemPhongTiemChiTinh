using System;
using System.IO;
using MySql.Data.MySqlClient;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.Common
{
	// Token: 0x02000038 RID: 56
	internal class NamedPipeStream : Stream
	{
		// Token: 0x060002E4 RID: 740 RVA: 0x000134E1 File Offset: 0x000124E1
		public NamedPipeStream(string host, FileAccess mode)
		{
			this.Open(host, mode);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000134F4 File Offset: 0x000124F4
		public void Open(string host, FileAccess mode)
		{
			this._mode = mode;
			uint num = 0U;
			if ((mode & FileAccess.Read) > (FileAccess)0)
			{
				num |= 2147483648U;
			}
			if ((mode & FileAccess.Write) > (FileAccess)0)
			{
				num |= 1073741824U;
			}
			this.pipeHandle = NativeMethods.CreateFile(host, num, 0U, null, 3U, 0U, 0U);
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00013538 File Offset: 0x00012538
		public override bool CanRead
		{
			get
			{
				return (this._mode & FileAccess.Read) > (FileAccess)0;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00013545 File Offset: 0x00012545
		public override bool CanWrite
		{
			get
			{
				return (this._mode & FileAccess.Write) > (FileAccess)0;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00013552 File Offset: 0x00012552
		public override bool CanSeek
		{
			get
			{
				throw new NotSupportedException(Resources.NamedPipeNoSeek);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0001355E File Offset: 0x0001255E
		public override long Length
		{
			get
			{
				throw new NotSupportedException(Resources.NamedPipeNoSeek);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0001356A File Offset: 0x0001256A
		// (set) Token: 0x060002EB RID: 747 RVA: 0x00013576 File Offset: 0x00012576
		public override long Position
		{
			get
			{
				throw new NotSupportedException(Resources.NamedPipeNoSeek);
			}
			set
			{
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00013578 File Offset: 0x00012578
		public override void Flush()
		{
			if (this.pipeHandle != 0)
			{
				NativeMethods.FlushFileBuffers((IntPtr)this.pipeHandle);
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00013594 File Offset: 0x00012594
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Resources.BufferCannotBeNull);
			}
			if (buffer.Length < offset + count)
			{
				throw new ArgumentException(Resources.BufferNotLargeEnough);
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", offset, Resources.OffsetCannotBeNegative);
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", count, Resources.CountCannotBeNegative);
			}
			if (!this.CanRead)
			{
				throw new NotSupportedException(Resources.StreamNoRead);
			}
			if (this.pipeHandle == 0)
			{
				throw new ObjectDisposedException("NamedPipeStream", Resources.StreamAlreadyClosed);
			}
			byte[] array = new byte[count];
			uint num;
			if (!NativeMethods.ReadFile((IntPtr)this.pipeHandle, array, (uint)count, out num, IntPtr.Zero))
			{
				this.Close();
				throw new MySqlException(Resources.ReadFromStreamFailed, true, null);
			}
			Array.Copy(array, 0, buffer, offset, (int)num);
			return (int)num;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00013668 File Offset: 0x00012668
		public override void Close()
		{
			if (this.pipeHandle != 0)
			{
				NativeMethods.CloseHandle((IntPtr)this.pipeHandle);
				this.pipeHandle = 0;
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0001368A File Offset: 0x0001268A
		public override void SetLength(long length)
		{
			throw new NotSupportedException(Resources.NamedPipeNoSetLength);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00013698 File Offset: 0x00012698
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Resources.BufferCannotBeNull);
			}
			if (buffer.Length < offset + count)
			{
				throw new ArgumentException(Resources.BufferNotLargeEnough, "buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", offset, Resources.OffsetCannotBeNegative);
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", count, Resources.CountCannotBeNegative);
			}
			if (!this.CanWrite)
			{
				throw new NotSupportedException(Resources.StreamNoWrite);
			}
			if (this.pipeHandle == 0)
			{
				throw new ObjectDisposedException("NamedPipeStream", Resources.StreamAlreadyClosed);
			}
			uint num = 0U;
			bool flag;
			if (offset == 0 && count <= 65535)
			{
				flag = NativeMethods.WriteFile((IntPtr)this.pipeHandle, buffer, (uint)count, out num, IntPtr.Zero);
			}
			else
			{
				byte[] array = new byte[65535];
				flag = true;
				while (count != 0 && flag)
				{
					int num2 = Math.Min(count, 65535);
					Array.Copy(buffer, offset, array, 0, num2);
					uint num3;
					flag = NativeMethods.WriteFile((IntPtr)this.pipeHandle, array, (uint)num2, out num3, IntPtr.Zero);
					num += num3;
					count -= num2;
					offset += num2;
				}
			}
			if (!flag)
			{
				this.Close();
				throw new MySqlException(Resources.WriteToStreamFailed, true, null);
			}
			if ((ulong)num < (ulong)((long)count))
			{
				throw new IOException("Unable to write entire buffer to stream");
			}
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x000137D7 File Offset: 0x000127D7
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(Resources.NamedPipeNoSeek);
		}

		// Token: 0x0400022F RID: 559
		private int pipeHandle;

		// Token: 0x04000230 RID: 560
		private FileAccess _mode;
	}
}
