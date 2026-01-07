using System;
using System.Runtime.InteropServices;

namespace MySql.Data.Common
{
	// Token: 0x0200001B RID: 27
	internal class NativeMethods
	{
		// Token: 0x0600012D RID: 301 RVA: 0x0000A42A File Offset: 0x0000942A
		private NativeMethods()
		{
		}

		// Token: 0x0600012E RID: 302
		[DllImport("Kernel32")]
		public static extern int CreateFile(string fileName, uint desiredAccess, uint shareMode, NativeMethods.SecurityAttributes securityAttributes, uint creationDisposition, uint flagsAndAttributes, uint templateFile);

		// Token: 0x0600012F RID: 303
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool PeekNamedPipe(IntPtr handle, byte[] buffer, uint nBufferSize, ref uint bytesRead, ref uint bytesAvail, ref uint BytesLeftThisMessage);

		// Token: 0x06000130 RID: 304
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool ReadFile(IntPtr hFile, [Out] byte[] lpBuffer, uint nNumberOfBytesToRead, out uint lpNumberOfBytesRead, IntPtr lpOverlapped);

		// Token: 0x06000131 RID: 305
		[DllImport("Kernel32")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WriteFile(IntPtr hFile, [In] byte[] buffer, uint numberOfBytesToWrite, out uint numberOfBytesWritten, IntPtr lpOverlapped);

		// Token: 0x06000132 RID: 306
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool CloseHandle(IntPtr handle);

		// Token: 0x06000133 RID: 307
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool FlushFileBuffers(IntPtr handle);

		// Token: 0x06000134 RID: 308
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern IntPtr socket(int af, int type, int protocol);

		// Token: 0x06000135 RID: 309
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern int ioctlsocket(IntPtr socket, uint cmd, ref uint arg);

		// Token: 0x06000136 RID: 310
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern int WSAIoctl(IntPtr s, uint dwIoControlCode, byte[] inBuffer, uint cbInBuffer, byte[] outBuffer, uint cbOutBuffer, IntPtr lpcbBytesReturned, IntPtr lpOverlapped, IntPtr lpCompletionRoutine);

		// Token: 0x06000137 RID: 311
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern int WSAGetLastError();

		// Token: 0x06000138 RID: 312
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern int connect(IntPtr socket, byte[] addr, int addrlen);

		// Token: 0x06000139 RID: 313
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern int recv(IntPtr socket, byte[] buff, int len, int flags);

		// Token: 0x0600013A RID: 314
		[DllImport("ws2_32.Dll", SetLastError = true)]
		public static extern int send(IntPtr socket, byte[] buff, int len, int flags);

		// Token: 0x04000109 RID: 265
		public const uint GENERIC_READ = 2147483648U;

		// Token: 0x0400010A RID: 266
		public const uint GENERIC_WRITE = 1073741824U;

		// Token: 0x0400010B RID: 267
		public const int INVALIDpipeHandle_VALUE = -1;

		// Token: 0x0400010C RID: 268
		public const uint FILE_FLAG_OVERLAPPED = 1073741824U;

		// Token: 0x0400010D RID: 269
		public const uint FILE_FLAG_NO_BUFFERING = 536870912U;

		// Token: 0x0400010E RID: 270
		public const uint OPEN_EXISTING = 3U;

		// Token: 0x0200001C RID: 28
		[StructLayout(LayoutKind.Sequential)]
		public class SecurityAttributes
		{
			// Token: 0x0600013B RID: 315 RVA: 0x0000A432 File Offset: 0x00009432
			public SecurityAttributes()
			{
				this.Length = Marshal.SizeOf(typeof(NativeMethods.SecurityAttributes));
			}

			// Token: 0x0400010F RID: 271
			public int Length;

			// Token: 0x04000110 RID: 272
			public IntPtr securityDescriptor = IntPtr.Zero;

			// Token: 0x04000111 RID: 273
			public bool inheritHandle;
		}
	}
}
