using System;
using System.IO;
using System.Text;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x0200009C RID: 156
	public class FileAppender : TextWriterAppender
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x0000D317 File Offset: 0x0000C317
		public FileAppender()
		{
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000D33C File Offset: 0x0000C33C
		[Obsolete("Instead use the default constructor and set the Layout, File & AppendToFile properties")]
		public FileAppender(ILayout layout, string filename, bool append)
		{
			this.Layout = layout;
			this.File = filename;
			this.AppendToFile = append;
			this.ActivateOptions();
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000D37C File Offset: 0x0000C37C
		[Obsolete("Instead use the default constructor and set the Layout & File properties")]
		public FileAppender(ILayout layout, string filename) : this(layout, filename, true)
		{
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x0000D387 File Offset: 0x0000C387
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x0000D38F File Offset: 0x0000C38F
		public virtual string File
		{
			get
			{
				return this.m_fileName;
			}
			set
			{
				this.m_fileName = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x0000D398 File Offset: 0x0000C398
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x0000D3A0 File Offset: 0x0000C3A0
		public bool AppendToFile
		{
			get
			{
				return this.m_appendToFile;
			}
			set
			{
				this.m_appendToFile = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0000D3A9 File Offset: 0x0000C3A9
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x0000D3B1 File Offset: 0x0000C3B1
		public Encoding Encoding
		{
			get
			{
				return this.m_encoding;
			}
			set
			{
				this.m_encoding = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0000D3BA File Offset: 0x0000C3BA
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x0000D3C2 File Offset: 0x0000C3C2
		public SecurityContext SecurityContext
		{
			get
			{
				return this.m_securityContext;
			}
			set
			{
				this.m_securityContext = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0000D3CB File Offset: 0x0000C3CB
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x0000D3D3 File Offset: 0x0000C3D3
		public FileAppender.LockingModelBase LockingModel
		{
			get
			{
				return this.m_lockingModel;
			}
			set
			{
				this.m_lockingModel = value;
			}
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000D3DC File Offset: 0x0000C3DC
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.m_securityContext == null)
			{
				this.m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
			if (this.m_lockingModel == null)
			{
				this.m_lockingModel = new FileAppender.ExclusiveLock();
			}
			this.m_lockingModel.CurrentAppender = this;
			using (this.SecurityContext.Impersonate(this))
			{
				this.m_fileName = FileAppender.ConvertToFullPath(this.m_fileName.Trim());
			}
			if (this.m_fileName != null)
			{
				this.SafeOpenFile(this.m_fileName, this.m_appendToFile);
				return;
			}
			LogLog.Warn("FileAppender: File option not set for appender [" + base.Name + "].");
			LogLog.Warn("FileAppender: Are you using FileAppender instead of ConsoleAppender?");
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000D4A8 File Offset: 0x0000C4A8
		protected override void Reset()
		{
			base.Reset();
			this.m_fileName = null;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000D4B7 File Offset: 0x0000C4B7
		protected override void PrepareWriter()
		{
			this.SafeOpenFile(this.m_fileName, this.m_appendToFile);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000D4CC File Offset: 0x0000C4CC
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_stream.AcquireLock())
			{
				try
				{
					base.Append(loggingEvent);
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000D50C File Offset: 0x0000C50C
		protected override void Append(LoggingEvent[] loggingEvents)
		{
			if (this.m_stream.AcquireLock())
			{
				try
				{
					base.Append(loggingEvents);
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0000D54C File Offset: 0x0000C54C
		protected override void WriteFooter()
		{
			if (this.m_stream != null)
			{
				this.m_stream.AcquireLock();
				try
				{
					base.WriteFooter();
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0000D594 File Offset: 0x0000C594
		protected override void WriteHeader()
		{
			if (this.m_stream != null && this.m_stream.AcquireLock())
			{
				try
				{
					base.WriteHeader();
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000D5DC File Offset: 0x0000C5DC
		protected override void CloseWriter()
		{
			if (this.m_stream != null)
			{
				this.m_stream.AcquireLock();
				try
				{
					base.CloseWriter();
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000D624 File Offset: 0x0000C624
		protected void CloseFile()
		{
			this.WriteFooterAndCloseWriter();
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000D62C File Offset: 0x0000C62C
		protected virtual void SafeOpenFile(string fileName, bool append)
		{
			try
			{
				this.OpenFile(fileName, append);
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error(string.Concat(new object[]
				{
					"OpenFile(",
					fileName,
					",",
					append,
					") call failed."
				}), e, ErrorCode.FileOpenFailure);
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000D698 File Offset: 0x0000C698
		protected virtual void OpenFile(string fileName, bool append)
		{
			if (LogLog.IsErrorEnabled)
			{
				bool flag = false;
				using (this.SecurityContext.Impersonate(this))
				{
					flag = Path.IsPathRooted(fileName);
				}
				if (!flag)
				{
					LogLog.Error("FileAppender: INTERNAL ERROR. OpenFile(" + fileName + "): File name is not fully qualified.");
				}
			}
			lock (this)
			{
				this.Reset();
				LogLog.Debug(string.Concat(new object[]
				{
					"FileAppender: Opening file for writing [",
					fileName,
					"] append [",
					append,
					"]"
				}));
				this.m_fileName = fileName;
				this.m_appendToFile = append;
				this.LockingModel.CurrentAppender = this;
				this.LockingModel.OpenFile(fileName, append, this.m_encoding);
				this.m_stream = new FileAppender.LockingStream(this.LockingModel);
				if (this.m_stream != null)
				{
					this.m_stream.AcquireLock();
					try
					{
						this.SetQWForFiles(new StreamWriter(this.m_stream, this.m_encoding));
					}
					finally
					{
						this.m_stream.ReleaseLock();
					}
				}
				this.WriteHeader();
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000D7DC File Offset: 0x0000C7DC
		protected virtual void SetQWForFiles(Stream fileStream)
		{
			this.SetQWForFiles(new StreamWriter(fileStream, this.m_encoding));
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000D7F0 File Offset: 0x0000C7F0
		protected virtual void SetQWForFiles(TextWriter writer)
		{
			base.QuietWriter = new QuietTextWriter(writer, this.ErrorHandler);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000D804 File Offset: 0x0000C804
		protected static string ConvertToFullPath(string path)
		{
			return SystemInfo.ConvertToFullPath(path);
		}

		// Token: 0x0400017C RID: 380
		private bool m_appendToFile = true;

		// Token: 0x0400017D RID: 381
		private string m_fileName;

		// Token: 0x0400017E RID: 382
		private Encoding m_encoding = Encoding.Default;

		// Token: 0x0400017F RID: 383
		private SecurityContext m_securityContext;

		// Token: 0x04000180 RID: 384
		private FileAppender.LockingStream m_stream;

		// Token: 0x04000181 RID: 385
		private FileAppender.LockingModelBase m_lockingModel = new FileAppender.ExclusiveLock();

		// Token: 0x0200009D RID: 157
		private sealed class LockingStream : Stream, IDisposable
		{
			// Token: 0x0600043C RID: 1084 RVA: 0x0000D80C File Offset: 0x0000C80C
			public LockingStream(FileAppender.LockingModelBase locking)
			{
				if (locking == null)
				{
					throw new ArgumentException("Locking model may not be null", "locking");
				}
				this.m_lockingModel = locking;
			}

			// Token: 0x0600043D RID: 1085 RVA: 0x0000D838 File Offset: 0x0000C838
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				this.AssertLocked();
				IAsyncResult asyncResult = this.m_realStream.BeginRead(buffer, offset, count, callback, state);
				this.m_readTotal = this.EndRead(asyncResult);
				return asyncResult;
			}

			// Token: 0x0600043E RID: 1086 RVA: 0x0000D86C File Offset: 0x0000C86C
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				this.AssertLocked();
				IAsyncResult asyncResult = this.m_realStream.BeginWrite(buffer, offset, count, callback, state);
				this.EndWrite(asyncResult);
				return asyncResult;
			}

			// Token: 0x0600043F RID: 1087 RVA: 0x0000D89A File Offset: 0x0000C89A
			public override void Close()
			{
				this.m_lockingModel.CloseFile();
			}

			// Token: 0x06000440 RID: 1088 RVA: 0x0000D8A7 File Offset: 0x0000C8A7
			public override int EndRead(IAsyncResult asyncResult)
			{
				this.AssertLocked();
				return this.m_readTotal;
			}

			// Token: 0x06000441 RID: 1089 RVA: 0x0000D8B5 File Offset: 0x0000C8B5
			public override void EndWrite(IAsyncResult asyncResult)
			{
			}

			// Token: 0x06000442 RID: 1090 RVA: 0x0000D8B7 File Offset: 0x0000C8B7
			public override void Flush()
			{
				this.AssertLocked();
				this.m_realStream.Flush();
			}

			// Token: 0x06000443 RID: 1091 RVA: 0x0000D8CA File Offset: 0x0000C8CA
			public override int Read(byte[] buffer, int offset, int count)
			{
				return this.m_realStream.Read(buffer, offset, count);
			}

			// Token: 0x06000444 RID: 1092 RVA: 0x0000D8DA File Offset: 0x0000C8DA
			public override int ReadByte()
			{
				return this.m_realStream.ReadByte();
			}

			// Token: 0x06000445 RID: 1093 RVA: 0x0000D8E7 File Offset: 0x0000C8E7
			public override long Seek(long offset, SeekOrigin origin)
			{
				this.AssertLocked();
				return this.m_realStream.Seek(offset, origin);
			}

			// Token: 0x06000446 RID: 1094 RVA: 0x0000D8FC File Offset: 0x0000C8FC
			public override void SetLength(long value)
			{
				this.AssertLocked();
				this.m_realStream.SetLength(value);
			}

			// Token: 0x06000447 RID: 1095 RVA: 0x0000D910 File Offset: 0x0000C910
			void IDisposable.Dispose()
			{
				this.Close();
			}

			// Token: 0x06000448 RID: 1096 RVA: 0x0000D918 File Offset: 0x0000C918
			public override void Write(byte[] buffer, int offset, int count)
			{
				this.AssertLocked();
				this.m_realStream.Write(buffer, offset, count);
			}

			// Token: 0x06000449 RID: 1097 RVA: 0x0000D92E File Offset: 0x0000C92E
			public override void WriteByte(byte value)
			{
				this.AssertLocked();
				this.m_realStream.WriteByte(value);
			}

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x0600044A RID: 1098 RVA: 0x0000D942 File Offset: 0x0000C942
			public override bool CanRead
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x0600044B RID: 1099 RVA: 0x0000D945 File Offset: 0x0000C945
			public override bool CanSeek
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.CanSeek;
				}
			}

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x0600044C RID: 1100 RVA: 0x0000D958 File Offset: 0x0000C958
			public override bool CanWrite
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.CanWrite;
				}
			}

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x0600044D RID: 1101 RVA: 0x0000D96B File Offset: 0x0000C96B
			public override long Length
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.Length;
				}
			}

			// Token: 0x170000FA RID: 250
			// (get) Token: 0x0600044E RID: 1102 RVA: 0x0000D97E File Offset: 0x0000C97E
			// (set) Token: 0x0600044F RID: 1103 RVA: 0x0000D991 File Offset: 0x0000C991
			public override long Position
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.Position;
				}
				set
				{
					this.AssertLocked();
					this.m_realStream.Position = value;
				}
			}

			// Token: 0x06000450 RID: 1104 RVA: 0x0000D9A5 File Offset: 0x0000C9A5
			private void AssertLocked()
			{
				if (this.m_realStream == null)
				{
					throw new FileAppender.LockingStream.LockStateException("The file is not currently locked");
				}
			}

			// Token: 0x06000451 RID: 1105 RVA: 0x0000D9BC File Offset: 0x0000C9BC
			public bool AcquireLock()
			{
				bool result = false;
				lock (this)
				{
					if (this.m_lockLevel == 0)
					{
						this.m_realStream = this.m_lockingModel.AcquireLock();
					}
					if (this.m_realStream != null)
					{
						this.m_lockLevel++;
						result = true;
					}
				}
				return result;
			}

			// Token: 0x06000452 RID: 1106 RVA: 0x0000DA20 File Offset: 0x0000CA20
			public void ReleaseLock()
			{
				lock (this)
				{
					this.m_lockLevel--;
					if (this.m_lockLevel == 0)
					{
						this.m_lockingModel.ReleaseLock();
						this.m_realStream = null;
					}
				}
			}

			// Token: 0x04000182 RID: 386
			private Stream m_realStream;

			// Token: 0x04000183 RID: 387
			private FileAppender.LockingModelBase m_lockingModel;

			// Token: 0x04000184 RID: 388
			private int m_readTotal = -1;

			// Token: 0x04000185 RID: 389
			private int m_lockLevel;

			// Token: 0x0200009E RID: 158
			public sealed class LockStateException : LogException
			{
				// Token: 0x06000453 RID: 1107 RVA: 0x0000DA78 File Offset: 0x0000CA78
				public LockStateException(string message) : base(message)
				{
				}
			}
		}

		// Token: 0x0200009F RID: 159
		public abstract class LockingModelBase
		{
			// Token: 0x06000454 RID: 1108
			public abstract void OpenFile(string filename, bool append, Encoding encoding);

			// Token: 0x06000455 RID: 1109
			public abstract void CloseFile();

			// Token: 0x06000456 RID: 1110
			public abstract Stream AcquireLock();

			// Token: 0x06000457 RID: 1111
			public abstract void ReleaseLock();

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x06000458 RID: 1112 RVA: 0x0000DA81 File Offset: 0x0000CA81
			// (set) Token: 0x06000459 RID: 1113 RVA: 0x0000DA89 File Offset: 0x0000CA89
			public FileAppender CurrentAppender
			{
				get
				{
					return this.m_appender;
				}
				set
				{
					this.m_appender = value;
				}
			}

			// Token: 0x04000186 RID: 390
			private FileAppender m_appender;
		}

		// Token: 0x020000A0 RID: 160
		public class ExclusiveLock : FileAppender.LockingModelBase
		{
			// Token: 0x0600045B RID: 1115 RVA: 0x0000DA9C File Offset: 0x0000CA9C
			public override void OpenFile(string filename, bool append, Encoding encoding)
			{
				try
				{
					using (base.CurrentAppender.SecurityContext.Impersonate(this))
					{
						string directoryName = Path.GetDirectoryName(filename);
						if (!Directory.Exists(directoryName))
						{
							Directory.CreateDirectory(directoryName);
						}
						FileMode mode = append ? FileMode.Append : FileMode.Create;
						this.m_stream = new FileStream(filename, mode, FileAccess.Write, FileShare.Read);
					}
				}
				catch (Exception ex)
				{
					base.CurrentAppender.ErrorHandler.Error("Unable to acquire lock on file " + filename + ". " + ex.Message);
				}
			}

			// Token: 0x0600045C RID: 1116 RVA: 0x0000DB3C File Offset: 0x0000CB3C
			public override void CloseFile()
			{
				using (base.CurrentAppender.SecurityContext.Impersonate(this))
				{
					this.m_stream.Close();
				}
			}

			// Token: 0x0600045D RID: 1117 RVA: 0x0000DB84 File Offset: 0x0000CB84
			public override Stream AcquireLock()
			{
				return this.m_stream;
			}

			// Token: 0x0600045E RID: 1118 RVA: 0x0000DB8C File Offset: 0x0000CB8C
			public override void ReleaseLock()
			{
			}

			// Token: 0x04000187 RID: 391
			private Stream m_stream;
		}

		// Token: 0x020000A1 RID: 161
		public class MinimalLock : FileAppender.LockingModelBase
		{
			// Token: 0x06000460 RID: 1120 RVA: 0x0000DB96 File Offset: 0x0000CB96
			public override void OpenFile(string filename, bool append, Encoding encoding)
			{
				this.m_filename = filename;
				this.m_append = append;
			}

			// Token: 0x06000461 RID: 1121 RVA: 0x0000DBA6 File Offset: 0x0000CBA6
			public override void CloseFile()
			{
			}

			// Token: 0x06000462 RID: 1122 RVA: 0x0000DBA8 File Offset: 0x0000CBA8
			public override Stream AcquireLock()
			{
				if (this.m_stream == null)
				{
					try
					{
						using (base.CurrentAppender.SecurityContext.Impersonate(this))
						{
							string directoryName = Path.GetDirectoryName(this.m_filename);
							if (!Directory.Exists(directoryName))
							{
								Directory.CreateDirectory(directoryName);
							}
							FileMode mode = this.m_append ? FileMode.Append : FileMode.Create;
							this.m_stream = new FileStream(this.m_filename, mode, FileAccess.Write, FileShare.Read);
							this.m_append = true;
						}
					}
					catch (Exception ex)
					{
						base.CurrentAppender.ErrorHandler.Error("Unable to acquire lock on file " + this.m_filename + ". " + ex.Message);
					}
				}
				return this.m_stream;
			}

			// Token: 0x06000463 RID: 1123 RVA: 0x0000DC74 File Offset: 0x0000CC74
			public override void ReleaseLock()
			{
				using (base.CurrentAppender.SecurityContext.Impersonate(this))
				{
					this.m_stream.Close();
					this.m_stream = null;
				}
			}

			// Token: 0x04000188 RID: 392
			private string m_filename;

			// Token: 0x04000189 RID: 393
			private bool m_append;

			// Token: 0x0400018A RID: 394
			private Stream m_stream;
		}
	}
}
