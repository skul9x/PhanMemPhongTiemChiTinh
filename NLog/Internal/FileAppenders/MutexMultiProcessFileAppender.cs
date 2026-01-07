using System;
using System.Globalization;
using System.IO;
using System.Threading;
using NLog.Common;

namespace NLog.Internal.FileAppenders
{
	/// <summary>
	/// Provides a multiprocess-safe atomic file appends while
	/// keeping the files open.
	/// </summary>
	/// <remarks>
	/// On Unix you can get all the appends to be atomic, even when multiple 
	/// processes are trying to write to the same file, because setting the file
	/// pointer to the end of the file and appending can be made one operation.
	/// On Win32 we need to maintain some synchronization between processes
	/// (global named mutex is used for this)
	/// </remarks>
	// Token: 0x0200005F RID: 95
	internal class MutexMultiProcessFileAppender : BaseFileAppender
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.FileAppenders.MutexMultiProcessFileAppender" /> class.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="parameters">The parameters.</param>
		// Token: 0x0600026A RID: 618 RVA: 0x00008414 File Offset: 0x00006614
		public MutexMultiProcessFileAppender(string fileName, ICreateFileParameters parameters) : base(fileName, parameters)
		{
			try
			{
				this.mutex = new Mutex(false, MutexMultiProcessFileAppender.GetMutexName(fileName));
				this.file = base.CreateFileStream(true);
			}
			catch
			{
				if (this.mutex != null)
				{
					this.mutex.Close();
					this.mutex = null;
				}
				if (this.file != null)
				{
					this.file.Close();
					this.file = null;
				}
				throw;
			}
		}

		/// <summary>
		/// Writes the specified bytes.
		/// </summary>
		/// <param name="bytes">The bytes to be written.</param>
		// Token: 0x0600026B RID: 619 RVA: 0x00008494 File Offset: 0x00006694
		public override void Write(byte[] bytes)
		{
			if (this.mutex == null)
			{
				return;
			}
			this.mutex.WaitOne();
			try
			{
				this.file.Seek(0L, SeekOrigin.End);
				this.file.Write(bytes, 0, bytes.Length);
				this.file.Flush();
				base.FileTouched();
			}
			finally
			{
				this.mutex.ReleaseMutex();
			}
		}

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x0600026C RID: 620 RVA: 0x00008504 File Offset: 0x00006704
		public override void Close()
		{
			InternalLogger.Trace("Closing '{0}'", new object[]
			{
				base.FileName
			});
			if (this.mutex != null)
			{
				this.mutex.Close();
			}
			if (this.file != null)
			{
				this.file.Close();
			}
			this.mutex = null;
			this.file = null;
			base.FileTouched();
		}

		/// <summary>
		/// Flushes this instance.
		/// </summary>
		// Token: 0x0600026D RID: 621 RVA: 0x00008566 File Offset: 0x00006766
		public override void Flush()
		{
		}

		/// <summary>
		/// Gets the file info.
		/// </summary>
		/// <param name="lastWriteTime">The last write time.</param>
		/// <param name="fileLength">Length of the file.</param>
		/// <returns>
		/// True if the operation succeeded, false otherwise.
		/// </returns>
		// Token: 0x0600026E RID: 622 RVA: 0x00008568 File Offset: 0x00006768
		public override bool GetFileInfo(out DateTime lastWriteTime, out long fileLength)
		{
			return FileInfoHelper.Helper.GetFileInfo(base.FileName, this.file.SafeFileHandle.DangerousGetHandle(), out lastWriteTime, out fileLength);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000858C File Offset: 0x0000678C
		private static string GetMutexName(string fileName)
		{
			string text = Path.GetFullPath(fileName).ToUpper(CultureInfo.InvariantCulture);
			text = text.Replace('\\', '_');
			text = text.Replace('/', '_');
			text = text.Replace(':', '_');
			return "filelock-mutex-" + text;
		}

		// Token: 0x040000AD RID: 173
		public static readonly IFileAppenderFactory TheFactory = new MutexMultiProcessFileAppender.Factory();

		// Token: 0x040000AE RID: 174
		private FileStream file;

		// Token: 0x040000AF RID: 175
		private Mutex mutex;

		/// <summary>
		/// Factory class.
		/// </summary>
		// Token: 0x02000060 RID: 96
		private class Factory : IFileAppenderFactory
		{
			/// <summary>
			/// Opens the appender for given file name and parameters.
			/// </summary>
			/// <param name="fileName">Name of the file.</param>
			/// <param name="parameters">Creation parameters.</param>
			/// <returns>
			/// Instance of <see cref="T:NLog.Internal.FileAppenders.BaseFileAppender" /> which can be used to write to the file.
			/// </returns>
			// Token: 0x06000271 RID: 625 RVA: 0x000085E2 File Offset: 0x000067E2
			BaseFileAppender IFileAppenderFactory.Open(string fileName, ICreateFileParameters parameters)
			{
				return new MutexMultiProcessFileAppender(fileName, parameters);
			}
		}
	}
}
