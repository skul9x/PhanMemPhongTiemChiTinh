using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using MySql.Data.MySqlClient;

namespace MySql.Data.Common
{
	// Token: 0x0200001A RID: 26
	internal class SharedMemoryStream : Stream
	{
		// Token: 0x06000116 RID: 278 RVA: 0x00009FE2 File Offset: 0x00008FE2
		public SharedMemoryStream(string memName)
		{
			this.memoryName = memName;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00009FF1 File Offset: 0x00008FF1
		public void Open(uint timeOut)
		{
			this.GetConnectNumber(timeOut);
			this.SetupEvents();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000A000 File Offset: 0x00009000
		public override void Close()
		{
			SharedMemoryStream.UnmapViewOfFile(this.dataView);
			SharedMemoryStream.CloseHandle(this.dataMap);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000A01C File Offset: 0x0000901C
		private void GetConnectNumber(uint timeOut)
		{
			AutoResetEvent autoResetEvent = new AutoResetEvent(false);
			IntPtr existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, this.memoryName + "_CONNECT_REQUEST");
			autoResetEvent.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			AutoResetEvent autoResetEvent2 = new AutoResetEvent(false);
			existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, this.memoryName + "_CONNECT_ANSWER");
			autoResetEvent2.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			IntPtr hFileMappingObject = SharedMemoryStream.OpenFileMapping(2U, false, this.memoryName + "_CONNECT_DATA");
			IntPtr ptr = SharedMemoryStream.MapViewOfFile(hFileMappingObject, 2U, 0U, 0U, (IntPtr)4);
			if (!autoResetEvent.Set())
			{
				throw new MySqlException("Failed to open shared memory connection");
			}
			autoResetEvent2.WaitOne((int)(timeOut * 1000U), false);
			this.connectNumber = Marshal.ReadInt32(ptr);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000A0E4 File Offset: 0x000090E4
		private void SetupEvents()
		{
			string str = this.memoryName + "_" + this.connectNumber;
			this.dataMap = SharedMemoryStream.OpenFileMapping(2U, false, str + "_DATA");
			this.dataView = SharedMemoryStream.MapViewOfFile(this.dataMap, 2U, 0U, 0U, (IntPtr)16004);
			this.serverWrote = new AutoResetEvent(false);
			IntPtr existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, str + "_SERVER_WROTE");
			this.serverWrote.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			this.serverRead = new AutoResetEvent(false);
			existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, str + "_SERVER_READ");
			this.serverRead.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			this.clientWrote = new AutoResetEvent(false);
			existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, str + "_CLIENT_WROTE");
			this.clientWrote.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			this.clientRead = new AutoResetEvent(false);
			existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, str + "_CLIENT_READ");
			this.clientRead.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			this.serverRead.Set();
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600011B RID: 283 RVA: 0x0000A223 File Offset: 0x00009223
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600011C RID: 284 RVA: 0x0000A226 File Offset: 0x00009226
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600011D RID: 285 RVA: 0x0000A229 File Offset: 0x00009229
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600011E RID: 286 RVA: 0x0000A22C File Offset: 0x0000922C
		public override long Length
		{
			get
			{
				throw new NotSupportedException("SharedMemoryStream does not support seeking - length");
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0000A238 File Offset: 0x00009238
		// (set) Token: 0x06000120 RID: 288 RVA: 0x0000A244 File Offset: 0x00009244
		public override long Position
		{
			get
			{
				throw new NotSupportedException("SharedMemoryStream does not support seeking - postition");
			}
			set
			{
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000A246 File Offset: 0x00009246
		public override void Flush()
		{
			SharedMemoryStream.FlushViewOfFile(this.dataView, 0U);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000A258 File Offset: 0x00009258
		public bool IsClosed()
		{
			bool result;
			try
			{
				this.dataView = SharedMemoryStream.MapViewOfFile(this.dataMap, 2U, 0U, 0U, (IntPtr)16004);
				if (this.dataView == IntPtr.Zero)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000A2B4 File Offset: 0x000092B4
		public override int Read(byte[] buffer, int offset, int count)
		{
			while (this.bytesLeft == 0)
			{
				while (!this.serverWrote.WaitOne(500, false))
				{
					if (this.IsClosed())
					{
						return 0;
					}
				}
				this.bytesLeft = Marshal.ReadInt32(this.dataView);
				this.position = 4;
			}
			int num = Math.Min(count, this.bytesLeft);
			long num2 = this.dataView.ToInt64() + (long)this.position;
			int i = 0;
			while (i < num)
			{
				buffer[offset + i] = Marshal.ReadByte((IntPtr)(num2 + (long)i));
				i++;
				this.position++;
			}
			this.bytesLeft -= num;
			if (this.bytesLeft == 0)
			{
				this.clientRead.Set();
			}
			return num;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000A371 File Offset: 0x00009371
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException("SharedMemoryStream does not support seeking");
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000A380 File Offset: 0x00009380
		public override void Write(byte[] buffer, int offset, int count)
		{
			int i = count;
			int num = offset;
			while (i > 0)
			{
				if (!this.serverRead.WaitOne())
				{
					throw new MySqlException("Writing to shared memory failed");
				}
				int num2 = Math.Min(i, 16004);
				long num3 = this.dataView.ToInt64() + 4L;
				Marshal.WriteInt32(this.dataView, num2);
				int j = 0;
				while (j < num2)
				{
					Marshal.WriteByte((IntPtr)(num3 + (long)j), buffer[num]);
					j++;
					num++;
				}
				i -= num2;
				if (!this.clientWrote.Set())
				{
					throw new MySqlException("Writing to shared memory failed");
				}
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000A41E File Offset: 0x0000941E
		public override void SetLength(long value)
		{
			throw new NotSupportedException("SharedMemoryStream does not support seeking");
		}

		// Token: 0x06000127 RID: 295
		[DllImport("kernel32.dll")]
		private static extern IntPtr OpenEvent(uint dwDesiredAccess, bool bInheritHandle, string lpName);

		// Token: 0x06000128 RID: 296
		[DllImport("kernel32.dll")]
		private static extern IntPtr OpenFileMapping(uint dwDesiredAccess, bool bInheritHandle, string lpName);

		// Token: 0x06000129 RID: 297
		[DllImport("kernel32.dll")]
		private static extern IntPtr MapViewOfFile(IntPtr hFileMappingObject, uint dwDesiredAccess, uint dwFileOffsetHigh, uint dwFileOffsetLow, IntPtr dwNumberOfBytesToMap);

		// Token: 0x0600012A RID: 298
		[DllImport("kernel32.dll")]
		private static extern bool UnmapViewOfFile(IntPtr lpBaseAddress);

		// Token: 0x0600012B RID: 299
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern int CloseHandle(IntPtr hObject);

		// Token: 0x0600012C RID: 300
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern int FlushViewOfFile(IntPtr address, uint numBytes);

		// Token: 0x040000FB RID: 251
		private const uint SYNCHRONIZE = 1048576U;

		// Token: 0x040000FC RID: 252
		private const uint EVENT_MODIFY_STATE = 2U;

		// Token: 0x040000FD RID: 253
		private const uint FILE_MAP_WRITE = 2U;

		// Token: 0x040000FE RID: 254
		private const int BUFFERLENGTH = 16004;

		// Token: 0x040000FF RID: 255
		private string memoryName;

		// Token: 0x04000100 RID: 256
		private AutoResetEvent serverRead;

		// Token: 0x04000101 RID: 257
		private AutoResetEvent serverWrote;

		// Token: 0x04000102 RID: 258
		private AutoResetEvent clientRead;

		// Token: 0x04000103 RID: 259
		private AutoResetEvent clientWrote;

		// Token: 0x04000104 RID: 260
		private IntPtr dataMap;

		// Token: 0x04000105 RID: 261
		private IntPtr dataView;

		// Token: 0x04000106 RID: 262
		private int bytesLeft;

		// Token: 0x04000107 RID: 263
		private int position;

		// Token: 0x04000108 RID: 264
		private int connectNumber;
	}
}
