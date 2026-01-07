using System;

namespace NLog.Internal
{
	/// <summary>
	/// Optimized routines to get the size and last write time of the specified file.
	/// </summary>
	// Token: 0x02000065 RID: 101
	internal abstract class FileInfoHelper
	{
		/// <summary>
		/// Initializes static members of the FileInfoHelper class.
		/// </summary>
		// Token: 0x06000283 RID: 643 RVA: 0x00008767 File Offset: 0x00006967
		static FileInfoHelper()
		{
			if (PlatformDetector.IsDesktopWin32)
			{
				FileInfoHelper.Helper = new Win32FileInfoHelper();
				return;
			}
			FileInfoHelper.Helper = new PortableFileInfoHelper();
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00008785 File Offset: 0x00006985
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000878C File Offset: 0x0000698C
		internal static FileInfoHelper Helper { get; private set; }

		/// <summary>
		/// Gets the information about a file.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="fileHandle">The file handle.</param>
		/// <param name="lastWriteTime">The last write time of the file.</param>
		/// <param name="fileLength">Length of the file.</param>
		/// <returns>A value of <c>true</c> if file information was retrieved successfully, <c>false</c> otherwise.</returns>
		// Token: 0x06000286 RID: 646
		public abstract bool GetFileInfo(string fileName, IntPtr fileHandle, out DateTime lastWriteTime, out long fileLength);
	}
}
