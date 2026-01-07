using System;

namespace NLog.Targets
{
	/// <summary>
	/// Win32 file attributes.
	/// </summary>
	/// <remarks>
	/// For more information see <a href="http://msdn.microsoft.com/library/default.asp?url=/library/en-us/fileio/fs/createfile.asp">http://msdn.microsoft.com/library/default.asp?url=/library/en-us/fileio/fs/createfile.asp</a>.
	/// </remarks>
	// Token: 0x02000126 RID: 294
	[Flags]
	public enum Win32FileAttributes
	{
		/// <summary>
		/// Read-only file.
		/// </summary>
		// Token: 0x04000316 RID: 790
		ReadOnly = 1,
		/// <summary>
		/// Hidden file.
		/// </summary>
		// Token: 0x04000317 RID: 791
		Hidden = 2,
		/// <summary>
		/// System file.
		/// </summary>
		// Token: 0x04000318 RID: 792
		System = 4,
		/// <summary>
		/// File should be archived.
		/// </summary>
		// Token: 0x04000319 RID: 793
		Archive = 32,
		/// <summary>
		/// Device file.
		/// </summary>
		// Token: 0x0400031A RID: 794
		Device = 64,
		/// <summary>
		/// Normal file.
		/// </summary>
		// Token: 0x0400031B RID: 795
		Normal = 128,
		/// <summary>
		/// File is temporary (should be kept in cache and not 
		/// written to disk if possible).
		/// </summary>
		// Token: 0x0400031C RID: 796
		Temporary = 256,
		/// <summary>
		/// Sparse file.
		/// </summary>
		// Token: 0x0400031D RID: 797
		SparseFile = 512,
		/// <summary>
		/// Reparse point.
		/// </summary>
		// Token: 0x0400031E RID: 798
		ReparsePoint = 1024,
		/// <summary>
		/// Compress file contents.
		/// </summary>
		// Token: 0x0400031F RID: 799
		Compressed = 2048,
		/// <summary>
		/// File should not be indexed by the content indexing service. 
		/// </summary>
		// Token: 0x04000320 RID: 800
		NotContentIndexed = 8192,
		/// <summary>
		/// Encrypted file.
		/// </summary>
		// Token: 0x04000321 RID: 801
		Encrypted = 16384,
		/// <summary>
		/// The system writes through any intermediate cache and goes directly to disk. 
		/// </summary>
		// Token: 0x04000322 RID: 802
		WriteThrough = -2147483648,
		/// <summary>
		/// The system opens a file with no system caching.
		/// </summary>
		// Token: 0x04000323 RID: 803
		NoBuffering = 536870912,
		/// <summary>
		/// Delete file after it is closed.
		/// </summary>
		// Token: 0x04000324 RID: 804
		DeleteOnClose = 67108864,
		/// <summary>
		/// A file is accessed according to POSIX rules.
		/// </summary>
		// Token: 0x04000325 RID: 805
		PosixSemantics = 16777216
	}
}
