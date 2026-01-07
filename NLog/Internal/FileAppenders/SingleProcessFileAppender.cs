using System;
using System.IO;
using NLog.Common;

namespace NLog.Internal.FileAppenders
{
	/// <summary>
	/// Optimized single-process file appender which keeps the file open for exclusive write.
	/// </summary>
	// Token: 0x02000063 RID: 99
	internal class SingleProcessFileAppender : BaseFileAppender
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.FileAppenders.SingleProcessFileAppender" /> class.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="parameters">The parameters.</param>
		// Token: 0x0600027B RID: 635 RVA: 0x000086AC File Offset: 0x000068AC
		public SingleProcessFileAppender(string fileName, ICreateFileParameters parameters) : base(fileName, parameters)
		{
			this.file = base.CreateFileStream(false);
		}

		/// <summary>
		/// Writes the specified bytes.
		/// </summary>
		/// <param name="bytes">The bytes.</param>
		// Token: 0x0600027C RID: 636 RVA: 0x000086C3 File Offset: 0x000068C3
		public override void Write(byte[] bytes)
		{
			if (this.file == null)
			{
				return;
			}
			this.file.Write(bytes, 0, bytes.Length);
			base.FileTouched();
		}

		/// <summary>
		/// Flushes this instance.
		/// </summary>
		// Token: 0x0600027D RID: 637 RVA: 0x000086E4 File Offset: 0x000068E4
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
		/// Closes this instance.
		/// </summary>
		// Token: 0x0600027E RID: 638 RVA: 0x00008700 File Offset: 0x00006900
		public override void Close()
		{
			if (this.file == null)
			{
				return;
			}
			InternalLogger.Trace("Closing '{0}'", new object[]
			{
				base.FileName
			});
			this.file.Close();
			this.file = null;
		}

		/// <summary>
		/// Gets the file info.
		/// </summary>
		/// <param name="lastWriteTime">The last write time.</param>
		/// <param name="fileLength">Length of the file.</param>
		/// <returns>
		/// True if the operation succeeded, false otherwise.
		/// </returns>
		// Token: 0x0600027F RID: 639 RVA: 0x00008743 File Offset: 0x00006943
		public override bool GetFileInfo(out DateTime lastWriteTime, out long fileLength)
		{
			throw new NotSupportedException();
		}

		// Token: 0x040000B1 RID: 177
		public static readonly IFileAppenderFactory TheFactory = new SingleProcessFileAppender.Factory();

		// Token: 0x040000B2 RID: 178
		private FileStream file;

		/// <summary>
		/// Factory class.
		/// </summary>
		// Token: 0x02000064 RID: 100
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
			// Token: 0x06000281 RID: 641 RVA: 0x00008756 File Offset: 0x00006956
			BaseFileAppender IFileAppenderFactory.Open(string fileName, ICreateFileParameters parameters)
			{
				return new SingleProcessFileAppender(fileName, parameters);
			}
		}
	}
}
