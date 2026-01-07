using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using NLog.Common;

namespace NLog.Internal.FileAppenders
{
	/// <summary>
	/// Base class for optimized file appenders.
	/// </summary>
	// Token: 0x0200005A RID: 90
	internal abstract class BaseFileAppender : IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.FileAppenders.BaseFileAppender" /> class.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="createParameters">The create parameters.</param>
		// Token: 0x06000246 RID: 582 RVA: 0x00008056 File Offset: 0x00006256
		public BaseFileAppender(string fileName, ICreateFileParameters createParameters)
		{
			this.CreateFileParameters = createParameters;
			this.FileName = fileName;
			this.OpenTime = CurrentTimeGetter.Now;
			this.LastWriteTime = DateTime.MinValue;
		}

		/// <summary>
		/// Gets the name of the file.
		/// </summary>
		/// <value>The name of the file.</value>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000808D File Offset: 0x0000628D
		// (set) Token: 0x06000248 RID: 584 RVA: 0x00008095 File Offset: 0x00006295
		public string FileName { get; private set; }

		/// <summary>
		/// Gets the last write time.
		/// </summary>
		/// <value>The last write time.</value>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000809E File Offset: 0x0000629E
		// (set) Token: 0x0600024A RID: 586 RVA: 0x000080A6 File Offset: 0x000062A6
		public DateTime LastWriteTime { get; private set; }

		/// <summary>
		/// Gets the open time of the file.
		/// </summary>
		/// <value>The open time.</value>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600024B RID: 587 RVA: 0x000080AF File Offset: 0x000062AF
		// (set) Token: 0x0600024C RID: 588 RVA: 0x000080B7 File Offset: 0x000062B7
		public DateTime OpenTime { get; private set; }

		/// <summary>
		/// Gets the file creation parameters.
		/// </summary>
		/// <value>The file creation parameters.</value>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600024D RID: 589 RVA: 0x000080C0 File Offset: 0x000062C0
		// (set) Token: 0x0600024E RID: 590 RVA: 0x000080C8 File Offset: 0x000062C8
		public ICreateFileParameters CreateFileParameters { get; private set; }

		/// <summary>
		/// Writes the specified bytes.
		/// </summary>
		/// <param name="bytes">The bytes.</param>
		// Token: 0x0600024F RID: 591
		public abstract void Write(byte[] bytes);

		/// <summary>
		/// Flushes this instance.
		/// </summary>
		// Token: 0x06000250 RID: 592
		public abstract void Flush();

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x06000251 RID: 593
		public abstract void Close();

		/// <summary>
		/// Gets the file info.
		/// </summary>
		/// <param name="lastWriteTime">The last write time.</param>
		/// <param name="fileLength">Length of the file.</param>
		/// <returns>True if the operation succeeded, false otherwise.</returns>
		// Token: 0x06000252 RID: 594
		public abstract bool GetFileInfo(out DateTime lastWriteTime, out long fileLength);

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x06000253 RID: 595 RVA: 0x000080D1 File Offset: 0x000062D1
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources.
		/// </summary>
		/// <param name="disposing">True to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x06000254 RID: 596 RVA: 0x000080E0 File Offset: 0x000062E0
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Close();
			}
		}

		/// <summary>
		/// Records the last write time for a file.
		/// </summary>
		// Token: 0x06000255 RID: 597 RVA: 0x000080EB File Offset: 0x000062EB
		protected void FileTouched()
		{
			this.LastWriteTime = CurrentTimeGetter.Now;
		}

		/// <summary>
		/// Records the last write time for a file to be specific date.
		/// </summary>
		/// <param name="dateTime">Date and time when the last write occurred.</param>
		// Token: 0x06000256 RID: 598 RVA: 0x000080F8 File Offset: 0x000062F8
		protected void FileTouched(DateTime dateTime)
		{
			this.LastWriteTime = dateTime;
		}

		/// <summary>
		/// Creates the file stream.
		/// </summary>
		/// <param name="allowConcurrentWrite">If set to <c>true</c> allow concurrent writes.</param>
		/// <returns>A <see cref="T:System.IO.FileStream" /> object which can be used to write to the file.</returns>
		// Token: 0x06000257 RID: 599 RVA: 0x00008104 File Offset: 0x00006304
		protected FileStream CreateFileStream(bool allowConcurrentWrite)
		{
			int num = this.CreateFileParameters.ConcurrentWriteAttemptDelay;
			InternalLogger.Trace("Opening {0} with concurrentWrite={1}", new object[]
			{
				this.FileName,
				allowConcurrentWrite
			});
			for (int i = 0; i < this.CreateFileParameters.ConcurrentWriteAttempts; i++)
			{
				try
				{
					try
					{
						return this.TryCreateFileStream(allowConcurrentWrite);
					}
					catch (DirectoryNotFoundException)
					{
						if (!this.CreateFileParameters.CreateDirs)
						{
							throw;
						}
						Directory.CreateDirectory(Path.GetDirectoryName(this.FileName));
						return this.TryCreateFileStream(allowConcurrentWrite);
					}
				}
				catch (IOException)
				{
					if (!this.CreateFileParameters.ConcurrentWrites || !allowConcurrentWrite || i + 1 == this.CreateFileParameters.ConcurrentWriteAttempts)
					{
						throw;
					}
					int num2 = this.random.Next(num);
					InternalLogger.Warn("Attempt #{0} to open {1} failed. Sleeping for {2}ms", new object[]
					{
						i,
						this.FileName,
						num2
					});
					num *= 2;
					Thread.Sleep(num2);
				}
			}
			throw new InvalidOperationException("Should not be reached.");
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00008234 File Offset: 0x00006434
		private FileStream WindowsCreateFile(string fileName, bool allowConcurrentWrite)
		{
			int num = 1;
			if (allowConcurrentWrite)
			{
				num |= 2;
			}
			if (this.CreateFileParameters.EnableFileDelete && PlatformDetector.CurrentOS != RuntimeOS.Windows)
			{
				num |= 4;
			}
			IntPtr preexistingHandle = Win32FileNativeMethods.CreateFile(fileName, Win32FileNativeMethods.FileAccess.GenericWrite, num, IntPtr.Zero, Win32FileNativeMethods.CreationDisposition.OpenAlways, this.CreateFileParameters.FileAttributes, IntPtr.Zero);
			if (preexistingHandle.ToInt32() == -1)
			{
				Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
			}
			SafeFileHandle handle = new SafeFileHandle(preexistingHandle, true);
			FileStream fileStream = new FileStream(handle, FileAccess.Write, this.CreateFileParameters.BufferSize);
			fileStream.Seek(0L, SeekOrigin.End);
			return fileStream;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x000082C0 File Offset: 0x000064C0
		private FileStream TryCreateFileStream(bool allowConcurrentWrite)
		{
			FileShare fileShare = FileShare.Read;
			if (allowConcurrentWrite)
			{
				fileShare = FileShare.ReadWrite;
			}
			if (this.CreateFileParameters.EnableFileDelete && PlatformDetector.CurrentOS != RuntimeOS.Windows)
			{
				fileShare |= FileShare.Delete;
			}
			if (PlatformDetector.IsDesktopWin32)
			{
				return this.WindowsCreateFile(this.FileName, allowConcurrentWrite);
			}
			return new FileStream(this.FileName, FileMode.Append, FileAccess.Write, fileShare, this.CreateFileParameters.BufferSize);
		}

		// Token: 0x040000A5 RID: 165
		private readonly Random random = new Random();
	}
}
