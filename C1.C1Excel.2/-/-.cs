using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using \u0017\u0004\u0002;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000037 RID: 55
	internal class \u0082\u008F\u0004 : IDisposable
	{
		// Token: 0x06000278 RID: 632 RVA: 0x0001235C File Offset: 0x0000EB5C
		private \u0082\u008F\u0004(\u0087\u008F\u0004 stg)
		{
			this.\u0016 = stg;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0001236C File Offset: 0x0000EB6C
		internal static \u0082\u008F\u0004 \u0005\u0093\u0002(string fileName)
		{
			int grfMode = 262144;
			\u0087\u008F\u0004 u0087_u008F_u = null;
			if (\u0082\u008F\u0004.\u008A\u009A\u0004(fileName, IntPtr.Zero, grfMode, IntPtr.Zero, 0, out u0087_u008F_u) != 0 || u0087_u008F_u == null)
			{
				throw new IOException(\u0019\u0004\u0002.\u0086\u0005\u0002("Failed to open storage file."));
			}
			return new \u0082\u008F\u0004(u0087_u008F_u);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x000123B4 File Offset: 0x0000EBB4
		internal static \u0082\u008F\u0004 \u0002\u001B(string fileName)
		{
			int grfMode = 4114;
			\u0087\u008F\u0004 u0087_u008F_u = null;
			if (\u0082\u008F\u0004.\u0089\u009A\u0004(fileName, grfMode, 0, out u0087_u008F_u) != 0 || u0087_u008F_u == null)
			{
				throw new IOException(\u0019\u0004\u0002.\u0086\u0005\u0002("Failed to create storage file."));
			}
			return new \u0082\u008F\u0004(u0087_u008F_u);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x000123F0 File Offset: 0x0000EBF0
		internal static \u0082\u008F\u0004 \u0005\u0093\u0002(Stream stream)
		{
			int grfMode = 262144;
			\u0087\u008F\u0004 u0087_u008F_u = null;
			\u0084\u008F\u0004 plkbyt = new \u0086\u008F\u0004(stream);
			if (\u0082\u008F\u0004.\u0088\u009A\u0004(plkbyt, null, grfMode, IntPtr.Zero, 0, out u0087_u008F_u) != 0 || u0087_u008F_u == null)
			{
				throw new IOException(\u0019\u0004\u0002.\u0086\u0005\u0002("Failed to open storage file."));
			}
			return new \u0082\u008F\u0004(u0087_u008F_u);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0001243C File Offset: 0x0000EC3C
		internal static \u0082\u008F\u0004 \u0002\u001B(Stream stream)
		{
			int grfMode = 4114;
			\u0087\u008F\u0004 u0087_u008F_u = null;
			\u0084\u008F\u0004 plkbyt = new \u0086\u008F\u0004(stream);
			if (\u0082\u008F\u0004.\u0092\u001D\u0004(plkbyt, grfMode, 0, out u0087_u008F_u) != 0 || u0087_u008F_u == null)
			{
				throw new IOException(\u0019\u0004\u0002.\u0086\u0005\u0002("Failed to create storage stream."));
			}
			return new \u0082\u008F\u0004(u0087_u008F_u);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00012480 File Offset: 0x0000EC80
		public void Dispose()
		{
			try
			{
				this.\u0016.\u009A\u009A\u0004(0);
			}
			catch (Exception)
			{
			}
			Marshal.FinalReleaseComObject(this.\u0016);
			this.\u0016 = null;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x000124C4 File Offset: 0x0000ECC4
		internal \u0083\u008F\u0004 \u0086\u009A\u0004(string streamName)
		{
			int grfMode = 4114;
			IStream stream = null;
			if (this.\u0016.\u0086\u009A\u0004(streamName, grfMode, 0, 0, out stream) != 0 || stream == null)
			{
				string message = string.Format("{0} ({1}).", \u0019\u0004\u0002.\u0086\u0005\u0002("Failed to create stream."), streamName);
				throw new ArgumentException(message);
			}
			return new \u0083\u008F\u0004(stream);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00012514 File Offset: 0x0000ED14
		internal \u0083\u008F\u0004 \u0087\u009A\u0004(string streamName)
		{
			IStream stream = null;
			if (this.\u0016.\u0087\u009A\u0004(streamName, IntPtr.Zero, 16, 0, out stream) != 0 || stream == null)
			{
				string message = string.Format("{0} ({1}).", \u0019\u0004\u0002.\u0086\u0005\u0002("Failed to open stream."), streamName);
				throw new ArgumentException(message);
			}
			return new \u0083\u008F\u0004(stream);
		}

		// Token: 0x06000280 RID: 640
		[DllImport("OLE32.DLL", EntryPoint = "StgCreateDocfileOnILockBytes")]
		private static extern int \u0092\u001D\u0004(\u0084\u008F\u0004 plkbyt, int grfMode, int reserved, out \u0087\u008F\u0004 storage);

		// Token: 0x06000281 RID: 641
		[DllImport("OLE32.DLL", EntryPoint = "StgOpenStorageOnILockBytes")]
		private static extern int \u0088\u009A\u0004(\u0084\u008F\u0004 plkbyt, \u0087\u008F\u0004 pStgPriority, int grfMode, IntPtr snbExclude, int reserved, out \u0087\u008F\u0004 storage);

		// Token: 0x06000282 RID: 642
		[DllImport("OLE32.DLL", EntryPoint = "StgCreateDocfile")]
		private static extern int \u0089\u009A\u0004([MarshalAs(UnmanagedType.LPWStr)] string wcsName, int grfMode, int reserved, out \u0087\u008F\u0004 storage);

		// Token: 0x06000283 RID: 643
		[DllImport("OLE32.DLL", EntryPoint = "StgOpenStorage")]
		private static extern int \u008A\u009A\u0004([MarshalAs(UnmanagedType.LPWStr)] string wcsName, IntPtr pstgPriority, int grfMode, IntPtr snbExclude, int reserved, out \u0087\u008F\u0004 storage);

		// Token: 0x040002BA RID: 698
		internal const int \u0001 = 0;

		// Token: 0x040002BB RID: 699
		internal const int \u0002 = 65536;

		// Token: 0x040002BC RID: 700
		internal const int \u0003 = 134217728;

		// Token: 0x040002BD RID: 701
		internal const int \u0004 = 0;

		// Token: 0x040002BE RID: 702
		internal const int \u0005 = 1;

		// Token: 0x040002BF RID: 703
		internal const int \u0006 = 2;

		// Token: 0x040002C0 RID: 704
		internal const int \u0007 = 64;

		// Token: 0x040002C1 RID: 705
		internal const int \u0008 = 48;

		// Token: 0x040002C2 RID: 706
		internal const int \u000E = 32;

		// Token: 0x040002C3 RID: 707
		internal const int \u000F = 16;

		// Token: 0x040002C4 RID: 708
		internal const int \u0010 = 262144;

		// Token: 0x040002C5 RID: 709
		internal const int \u0011 = 67108864;

		// Token: 0x040002C6 RID: 710
		internal const int \u0012 = 4096;

		// Token: 0x040002C7 RID: 711
		internal const int \u0013 = 131072;

		// Token: 0x040002C8 RID: 712
		internal const int \u0014 = 0;

		// Token: 0x040002C9 RID: 713
		internal const int \u0015 = 2097152;

		// Token: 0x040002CA RID: 714
		private \u0087\u008F\u0004 \u0016;
	}
}
