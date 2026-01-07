using System;
using System.IO;
using System.Text;

namespace Castle.Core.Logging
{
	// Token: 0x02000035 RID: 53
	[Serializable]
	public class StreamLogger : LevelFilteredLogger, IDisposable
	{
		// Token: 0x0600015C RID: 348 RVA: 0x000034C1 File Offset: 0x000024C1
		public StreamLogger(string name, Stream stream) : this(name, new StreamWriter(stream))
		{
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000034D0 File Offset: 0x000024D0
		public StreamLogger(string name, Stream stream, Encoding encoding) : this(name, new StreamWriter(stream, encoding))
		{
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000034E0 File Offset: 0x000024E0
		public StreamLogger(string name, Stream stream, Encoding encoding, int bufferSize) : this(name, new StreamWriter(stream, encoding, bufferSize))
		{
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000034F4 File Offset: 0x000024F4
		~StreamLogger()
		{
			this.Close(false);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00003524 File Offset: 0x00002524
		public void Dispose()
		{
			this.Close(true);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000352D File Offset: 0x0000252D
		public void Close()
		{
			this.Close(true);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00003536 File Offset: 0x00002536
		protected void Close(bool supressFinalize)
		{
			if (supressFinalize)
			{
				GC.SuppressFinalize(this);
			}
			if (this.writer != null)
			{
				this.writer.Close();
			}
			this.writer = null;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000355B File Offset: 0x0000255B
		protected StreamLogger(string name, StreamWriter writer) : base(name, LoggerLevel.Debug)
		{
			this.writer = writer;
			writer.AutoFlush = true;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00003574 File Offset: 0x00002574
		protected override void Log(LoggerLevel level, string name, string message, Exception exception)
		{
			if (this.writer == null)
			{
				return;
			}
			this.writer.WriteLine("[{0}] '{1}' {2}", level.ToString(), name, message);
			if (exception != null)
			{
				this.writer.WriteLine("[{0}] '{1}' {2}: {3} {4}", new object[]
				{
					level.ToString(),
					name,
					exception.GetType().FullName,
					exception.Message,
					exception.StackTrace
				});
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000035F8 File Offset: 0x000025F8
		public override ILogger CreateChildLogger(string name)
		{
			throw new NotSupportedException("A streamlogger does not support child loggers");
		}

		// Token: 0x04000028 RID: 40
		private StreamWriter writer;
	}
}
