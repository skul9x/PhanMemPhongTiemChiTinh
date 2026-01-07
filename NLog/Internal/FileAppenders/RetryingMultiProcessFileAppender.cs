using System;
using System.IO;

namespace NLog.Internal.FileAppenders
{
	/// <summary>
	/// Multi-process and multi-host file appender which attempts
	/// to get exclusive write access and retries if it's not available.
	/// </summary>
	// Token: 0x02000061 RID: 97
	internal class RetryingMultiProcessFileAppender : BaseFileAppender
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.FileAppenders.RetryingMultiProcessFileAppender" /> class.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="parameters">The parameters.</param>
		// Token: 0x06000273 RID: 627 RVA: 0x000085F3 File Offset: 0x000067F3
		public RetryingMultiProcessFileAppender(string fileName, ICreateFileParameters parameters) : base(fileName, parameters)
		{
		}

		/// <summary>
		/// Writes the specified bytes.
		/// </summary>
		/// <param name="bytes">The bytes.</param>
		// Token: 0x06000274 RID: 628 RVA: 0x00008600 File Offset: 0x00006800
		public override void Write(byte[] bytes)
		{
			using (FileStream fileStream = base.CreateFileStream(false))
			{
				fileStream.Write(bytes, 0, bytes.Length);
			}
			base.FileTouched();
		}

		/// <summary>
		/// Flushes this instance.
		/// </summary>
		// Token: 0x06000275 RID: 629 RVA: 0x00008644 File Offset: 0x00006844
		public override void Flush()
		{
		}

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x06000276 RID: 630 RVA: 0x00008646 File Offset: 0x00006846
		public override void Close()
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
		// Token: 0x06000277 RID: 631 RVA: 0x00008648 File Offset: 0x00006848
		public override bool GetFileInfo(out DateTime lastWriteTime, out long fileLength)
		{
			FileInfo fileInfo = new FileInfo(base.FileName);
			if (fileInfo.Exists)
			{
				fileLength = fileInfo.Length;
				lastWriteTime = fileInfo.LastWriteTime;
				return true;
			}
			fileLength = -1L;
			lastWriteTime = DateTime.MinValue;
			return false;
		}

		// Token: 0x040000B0 RID: 176
		public static readonly IFileAppenderFactory TheFactory = new RetryingMultiProcessFileAppender.Factory();

		/// <summary>
		/// Factory class.
		/// </summary>
		// Token: 0x02000062 RID: 98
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
			// Token: 0x06000279 RID: 633 RVA: 0x0000869B File Offset: 0x0000689B
			BaseFileAppender IFileAppenderFactory.Open(string fileName, ICreateFileParameters parameters)
			{
				return new RetryingMultiProcessFileAppender(fileName, parameters);
			}
		}
	}
}
