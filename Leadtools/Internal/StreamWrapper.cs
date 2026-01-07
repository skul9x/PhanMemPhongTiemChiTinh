using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Leadtools.Internal
{
	// Token: 0x02000333 RID: 819
	internal class StreamWrapper : IDisposable
	{
		// Token: 0x06000D76 RID: 3446 RVA: 0x0001F960 File Offset: 0x0001ED60
		public StreamWrapper(IntPtr hfile, FileAccess access)
		{
			SafeFileHandle handle = new SafeFileHandle(hfile, false);
			this.a = handle;
			this.a = new FileStream(handle, access);
			this.a = hfile;
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0001F998 File Offset: 0x0001ED98
		public unsafe void Close()
		{
			Stream stream = this.a;
			if (stream != null)
			{
				_LARGE_INTEGER position = stream.Position;
				_LARGE_INTEGER large_INTEGER = 0L;
				<Module>.SetFilePointerEx(this.a.ToPointer(), position, &large_INTEGER, 0);
				this.a.Close();
				this.a = null;
			}
			SafeFileHandle safeFileHandle = this.a;
			if (safeFileHandle != null)
			{
				safeFileHandle.Close();
				this.a = null;
			}
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0001F9FC File Offset: 0x0001EDFC
		private void b()
		{
			this.Close();
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00003E84 File Offset: 0x00003284
		private void a()
		{
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x0001F8DC File Offset: 0x0001ECDC
		public Stream Stream
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0001FA10 File Offset: 0x0001EE10
		private unsafe void a(long A_1)
		{
			_LARGE_INTEGER large_INTEGER = A_1;
			_LARGE_INTEGER large_INTEGER2 = 0L;
			<Module>.SetFilePointerEx(this.a.ToPointer(), large_INTEGER, &large_INTEGER2, 0);
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0001F90C File Offset: 0x0001ED0C
		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_1)
		{
			if (A_1)
			{
				this.Close();
			}
			else
			{
				try
				{
				}
				finally
				{
					base.Finalize();
				}
			}
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0001F8F0 File Offset: 0x0001ECF0
		public sealed void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0001F94C File Offset: 0x0001ED4C
		protected override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x04000B95 RID: 2965
		private Stream a;

		// Token: 0x04000B96 RID: 2966
		private SafeFileHandle a;

		// Token: 0x04000B97 RID: 2967
		private IntPtr a;
	}
}
