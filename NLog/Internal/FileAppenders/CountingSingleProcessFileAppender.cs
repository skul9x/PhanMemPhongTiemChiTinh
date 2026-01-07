using System;
using System.IO;

namespace NLog.Internal.FileAppenders
{
	/// <summary>
	/// Implementation of <see cref="T:NLog.Internal.FileAppenders.BaseFileAppender" /> which caches 
	/// file information.
	/// </summary>
	// Token: 0x0200005B RID: 91
	internal class CountingSingleProcessFileAppender : BaseFileAppender
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.FileAppenders.CountingSingleProcessFileAppender" /> class.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="parameters">The parameters.</param>
		// Token: 0x0600025A RID: 602 RVA: 0x0000831C File Offset: 0x0000651C
		public CountingSingleProcessFileAppender(string fileName, ICreateFileParameters parameters) : base(fileName, parameters)
		{
			FileInfo fileInfo = new FileInfo(fileName);
			if (fileInfo.Exists)
			{
				base.FileTouched(fileInfo.LastWriteTime);
				this.currentFileLength = fileInfo.Length;
			}
			else
			{
				base.FileTouched();
				this.currentFileLength = 0L;
			}
			this.file = base.CreateFileStream(false);
		}

		/// <summary>
		/// Closes this instance of the appender.
		/// </summary>
		// Token: 0x0600025B RID: 603 RVA: 0x00008375 File Offset: 0x00006575
		public override void Close()
		{
			if (this.file != null)
			{
				this.file.Close();
				this.file = null;
			}
		}

		/// <summary>
		/// Flushes this current appender.
		/// </summary>
		// Token: 0x0600025C RID: 604 RVA: 0x00008391 File Offset: 0x00006591
		public override void Flush()
		{
			if (this.file == null)
			{
				return;
			}
			this.file.Flush();
			base.FileTouched();
		}

		/// <summary>
		/// Gets the file info.
		/// </summary>
		/// <param name="lastWriteTime">The last write time.</param>
		/// <param name="fileLength">Length of the file.</param>
		/// <returns>True if the operation succeeded, false otherwise.</returns>
		// Token: 0x0600025D RID: 605 RVA: 0x000083AD File Offset: 0x000065AD
		public override bool GetFileInfo(out DateTime lastWriteTime, out long fileLength)
		{
			lastWriteTime = base.LastWriteTime;
			fileLength = this.currentFileLength;
			return true;
		}

		/// <summary>
		/// Writes the specified bytes to a file.
		/// </summary>
		/// <param name="bytes">The bytes to be written.</param>
		// Token: 0x0600025E RID: 606 RVA: 0x000083C4 File Offset: 0x000065C4
		public override void Write(byte[] bytes)
		{
			if (this.file == null)
			{
				return;
			}
			this.currentFileLength += (long)bytes.Length;
			this.file.Write(bytes, 0, bytes.Length);
			base.FileTouched();
		}

		// Token: 0x040000AA RID: 170
		public static readonly IFileAppenderFactory TheFactory = new CountingSingleProcessFileAppender.Factory();

		// Token: 0x040000AB RID: 171
		private FileStream file;

		// Token: 0x040000AC RID: 172
		private long currentFileLength;

		/// <summary>
		/// Factory class which creates <see cref="T:NLog.Internal.FileAppenders.CountingSingleProcessFileAppender" /> objects.
		/// </summary>
		// Token: 0x0200005D RID: 93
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
			// Token: 0x06000261 RID: 609 RVA: 0x00008402 File Offset: 0x00006602
			BaseFileAppender IFileAppenderFactory.Open(string fileName, ICreateFileParameters parameters)
			{
				return new CountingSingleProcessFileAppender(fileName, parameters);
			}
		}
	}
}
