using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using NLog.Common;
using NLog.Config;
using NLog.Internal;
using NLog.Internal.FileAppenders;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Writes log messages to one or more files.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/File_target">Documentation on NLog Wiki</seealso>
	// Token: 0x0200010C RID: 268
	[Target("File")]
	public class FileTarget : TargetWithLayoutHeaderAndFooter, ICreateFileParameters
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.FileTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000872 RID: 2162 RVA: 0x00017098 File Offset: 0x00015298
		public FileTarget()
		{
			this.ArchiveNumbering = ArchiveNumberingMode.Sequence;
			this.MaxArchiveFiles = 9;
			this.ConcurrentWriteAttemptDelay = 1;
			this.ArchiveEvery = FileArchivePeriod.None;
			this.ArchiveAboveSize = -1L;
			this.ConcurrentWriteAttempts = 10;
			this.ConcurrentWrites = true;
			this.Encoding = Encoding.Default;
			this.BufferSize = 32768;
			this.AutoFlush = true;
			this.FileAttributes = Win32FileAttributes.Normal;
			this.NewLineChars = EnvironmentHelper.NewLine;
			this.EnableFileDelete = true;
			this.OpenFileCacheTimeout = -1;
			this.OpenFileCacheSize = 5;
			this.CreateDirs = true;
		}

		/// <summary>
		/// Gets or sets the name of the file to write to.
		/// </summary>
		/// <remarks>
		/// This FileName string is a layout which may include instances of layout renderers.
		/// This lets you use a single target to write to multiple files.
		/// </remarks>
		/// <example>
		/// The following value makes NLog write logging events to files based on the log level in the directory where
		/// the application runs.
		/// <code>${basedir}/${level}.log</code>
		/// All <c>Debug</c> messages will go to <c>Debug.log</c>, all <c>Info</c> messages will go to <c>Info.log</c> and so on.
		/// You can combine as many of the layout renderers as you want to produce an arbitrary log file name.
		/// </example>
		/// <docgen category="Output Options" order="1" />
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00017139 File Offset: 0x00015339
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x00017141 File Offset: 0x00015341
		[RequiredParameter]
		public Layout FileName { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to create directories if they don't exist.
		/// </summary>
		/// <remarks>
		/// Setting this to false may improve performance a bit, but you'll receive an error
		/// when attempting to write to a directory that's not present.
		/// </remarks>
		/// <docgen category="Output Options" order="10" />
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x0001714A File Offset: 0x0001534A
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x00017152 File Offset: 0x00015352
		[DefaultValue(true)]
		[Advanced]
		public bool CreateDirs { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to delete old log file on startup.
		/// </summary>
		/// <remarks>
		/// This option works only when the "FileName" parameter denotes a single file.
		/// </remarks>
		/// <docgen category="Output Options" order="10" />
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x0001715B File Offset: 0x0001535B
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x00017163 File Offset: 0x00015363
		[DefaultValue(false)]
		public bool DeleteOldFileOnStartup { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to replace file contents on each write instead of appending log message at the end.
		/// </summary>
		/// <docgen category="Output Options" order="10" />
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x0001716C File Offset: 0x0001536C
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x00017174 File Offset: 0x00015374
		[Advanced]
		[DefaultValue(false)]
		public bool ReplaceFileContentsOnEachWrite { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to keep log file open instead of opening and closing it on each logging event.
		/// </summary>
		/// <remarks>
		/// Setting this property to <c>True</c> helps improve performance.
		/// </remarks>
		/// <docgen category="Performance Tuning Options" order="10" />
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x0001717D File Offset: 0x0001537D
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x00017185 File Offset: 0x00015385
		[DefaultValue(false)]
		public bool KeepFileOpen { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to enable log file(s) to be deleted.
		/// </summary>
		/// <docgen category="Output Options" order="10" />
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x0001718E File Offset: 0x0001538E
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x00017196 File Offset: 0x00015396
		[DefaultValue(true)]
		public bool EnableFileDelete { get; set; }

		/// <summary>
		/// Gets or sets the file attributes (Windows only).
		/// </summary>
		/// <docgen category="Output Options" order="10" />
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x0001719F File Offset: 0x0001539F
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x000171A7 File Offset: 0x000153A7
		[Advanced]
		public Win32FileAttributes FileAttributes { get; set; }

		/// <summary>
		/// Gets or sets the line ending mode.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x000171B0 File Offset: 0x000153B0
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x000171B8 File Offset: 0x000153B8
		[Advanced]
		public LineEndingMode LineEnding
		{
			get
			{
				return this.lineEndingMode;
			}
			set
			{
				this.lineEndingMode = value;
				switch (value)
				{
				case LineEndingMode.Default:
					this.NewLineChars = EnvironmentHelper.NewLine;
					return;
				case LineEndingMode.CRLF:
					this.NewLineChars = "\r\n";
					return;
				case LineEndingMode.CR:
					this.NewLineChars = "\r";
					return;
				case LineEndingMode.LF:
					this.NewLineChars = "\n";
					return;
				case LineEndingMode.None:
					this.NewLineChars = string.Empty;
					return;
				default:
					return;
				}
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to automatically flush the file buffers after each log message.
		/// </summary>
		/// <docgen category="Performance Tuning Options" order="10" />
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x00017224 File Offset: 0x00015424
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x0001722C File Offset: 0x0001542C
		[DefaultValue(true)]
		public bool AutoFlush { get; set; }

		/// <summary>
		/// Gets or sets the number of files to be kept open. Setting this to a higher value may improve performance
		/// in a situation where a single File target is writing to many files
		/// (such as splitting by level or by logger).
		/// </summary>
		/// <remarks>
		/// The files are managed on a LRU (least recently used) basis, which flushes
		/// the files that have not been used for the longest period of time should the
		/// cache become full. As a rule of thumb, you shouldn't set this parameter to 
		/// a very high value. A number like 10-15 shouldn't be exceeded, because you'd
		/// be keeping a large number of files open which consumes system resources.
		/// </remarks>
		/// <docgen category="Performance Tuning Options" order="10" />
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x00017235 File Offset: 0x00015435
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x0001723D File Offset: 0x0001543D
		[DefaultValue(5)]
		[Advanced]
		public int OpenFileCacheSize { get; set; }

		/// <summary>
		/// Gets or sets the maximum number of seconds that files are kept open. If this number is negative the files are 
		/// not automatically closed after a period of inactivity.
		/// </summary>
		/// <docgen category="Performance Tuning Options" order="10" />
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x00017246 File Offset: 0x00015446
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x0001724E File Offset: 0x0001544E
		[Advanced]
		[DefaultValue(-1)]
		public int OpenFileCacheTimeout { get; set; }

		/// <summary>
		/// Gets or sets the log file buffer size in bytes.
		/// </summary>
		/// <docgen category="Performance Tuning Options" order="10" />
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00017257 File Offset: 0x00015457
		// (set) Token: 0x0600088A RID: 2186 RVA: 0x0001725F File Offset: 0x0001545F
		[DefaultValue(32768)]
		public int BufferSize { get; set; }

		/// <summary>
		/// Gets or sets the file encoding.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x00017268 File Offset: 0x00015468
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x00017270 File Offset: 0x00015470
		public Encoding Encoding { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether concurrent writes to the log file by multiple processes on the same host.
		/// </summary>
		/// <remarks>
		/// This makes multi-process logging possible. NLog uses a special technique
		/// that lets it keep the files open for writing.
		/// </remarks>
		/// <docgen category="Performance Tuning Options" order="10" />
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x00017279 File Offset: 0x00015479
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x00017281 File Offset: 0x00015481
		[DefaultValue(true)]
		public bool ConcurrentWrites { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether concurrent writes to the log file by multiple processes on different network hosts.
		/// </summary>
		/// <remarks>
		/// This effectively prevents files from being kept open.
		/// </remarks>
		/// <docgen category="Performance Tuning Options" order="10" />
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x0001728A File Offset: 0x0001548A
		// (set) Token: 0x06000890 RID: 2192 RVA: 0x00017292 File Offset: 0x00015492
		[DefaultValue(false)]
		public bool NetworkWrites { get; set; }

		/// <summary>
		/// Gets or sets the number of times the write is appended on the file before NLog
		/// discards the log message.
		/// </summary>
		/// <docgen category="Performance Tuning Options" order="10" />
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x0001729B File Offset: 0x0001549B
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x000172A3 File Offset: 0x000154A3
		[Advanced]
		[DefaultValue(10)]
		public int ConcurrentWriteAttempts { get; set; }

		/// <summary>
		/// Gets or sets the delay in milliseconds to wait before attempting to write to the file again.
		/// </summary>
		/// <remarks>
		/// The actual delay is a random value between 0 and the value specified
		/// in this parameter. On each failed attempt the delay base is doubled
		/// up to <see cref="P:NLog.Targets.FileTarget.ConcurrentWriteAttempts" /> times.
		/// </remarks>
		/// <example>
		/// Assuming that ConcurrentWriteAttemptDelay is 10 the time to wait will be:<p />
		/// a random value between 0 and 10 milliseconds - 1st attempt<br />
		/// a random value between 0 and 20 milliseconds - 2nd attempt<br />
		/// a random value between 0 and 40 milliseconds - 3rd attempt<br />
		/// a random value between 0 and 80 milliseconds - 4th attempt<br />
		/// ...<p />
		/// and so on.
		/// </example>
		/// <docgen category="Performance Tuning Options" order="10" />
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x000172AC File Offset: 0x000154AC
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x000172B4 File Offset: 0x000154B4
		[DefaultValue(1)]
		[Advanced]
		public int ConcurrentWriteAttemptDelay { get; set; }

		/// <summary>
		/// Gets or sets the size in bytes above which log files will be automatically archived.
		/// </summary>
		/// <remarks>
		/// Caution: Enabling this option can considerably slow down your file 
		/// logging in multi-process scenarios. If only one process is going to
		/// be writing to the file, consider setting <c>ConcurrentWrites</c>
		/// to <c>false</c> for maximum performance.
		/// </remarks>
		/// <docgen category="Archival Options" order="10" />
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x000172BD File Offset: 0x000154BD
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x000172C5 File Offset: 0x000154C5
		public long ArchiveAboveSize { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to automatically archive log files every time the specified time passes.
		/// </summary>
		/// <remarks>
		/// Files are moved to the archive as part of the write operation if the current period of time changes. For example
		/// if the current <c>hour</c> changes from 10 to 11, the first write that will occur
		/// on or after 11:00 will trigger the archiving.
		/// <p>
		/// Caution: Enabling this option can considerably slow down your file 
		/// logging in multi-process scenarios. If only one process is going to
		/// be writing to the file, consider setting <c>ConcurrentWrites</c>
		/// to <c>false</c> for maximum performance.
		/// </p>
		/// </remarks>
		/// <docgen category="Archival Options" order="10" />
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x000172CE File Offset: 0x000154CE
		// (set) Token: 0x06000898 RID: 2200 RVA: 0x000172D6 File Offset: 0x000154D6
		public FileArchivePeriod ArchiveEvery { get; set; }

		/// <summary>
		/// Gets or sets the name of the file to be used for an archive.
		/// </summary>
		/// <remarks>
		/// It may contain a special placeholder {#####}
		/// that will be replaced with a sequence of numbers depending on 
		/// the archiving strategy. The number of hash characters used determines
		/// the number of numerical digits to be used for numbering files.
		/// </remarks>
		/// <docgen category="Archival Options" order="10" />
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x000172DF File Offset: 0x000154DF
		// (set) Token: 0x0600089A RID: 2202 RVA: 0x000172E7 File Offset: 0x000154E7
		public Layout ArchiveFileName { get; set; }

		/// <summary>
		/// Gets or sets the maximum number of archive files that should be kept.
		/// </summary>
		/// <docgen category="Archival Options" order="10" />
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x000172F0 File Offset: 0x000154F0
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x000172F8 File Offset: 0x000154F8
		[DefaultValue(9)]
		public int MaxArchiveFiles { get; set; }

		/// <summary>
		/// Gets or sets the way file archives are numbered. 
		/// </summary>
		/// <docgen category="Archival Options" order="10" />
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x00017301 File Offset: 0x00015501
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x00017309 File Offset: 0x00015509
		public ArchiveNumberingMode ArchiveNumbering { get; set; }

		/// <summary>
		/// Gets the characters that are appended after each line.
		/// </summary>
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x00017312 File Offset: 0x00015512
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x0001731A File Offset: 0x0001551A
		protected internal string NewLineChars { get; private set; }

		/// <summary>
		/// Removes records of initialized files that have not been 
		/// accessed in the last two days.
		/// </summary>
		/// <remarks>
		/// Files are marked 'initialized' for the purpose of writing footers when the logging finishes.
		/// </remarks>
		// Token: 0x060008A1 RID: 2209 RVA: 0x00017324 File Offset: 0x00015524
		public void CleanupInitializedFiles()
		{
			this.CleanupInitializedFiles(DateTime.Now.AddDays(-2.0));
		}

		/// <summary>
		/// Removes records of initialized files that have not been
		/// accessed after the specified date.
		/// </summary>
		/// <param name="cleanupThreshold">The cleanup threshold.</param>
		/// <remarks>
		/// Files are marked 'initialized' for the purpose of writing footers when the logging finishes.
		/// </remarks>
		// Token: 0x060008A2 RID: 2210 RVA: 0x00017350 File Offset: 0x00015550
		public void CleanupInitializedFiles(DateTime cleanupThreshold)
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, DateTime> keyValuePair in this.initializedFiles)
			{
				string key = keyValuePair.Key;
				DateTime value = keyValuePair.Value;
				if (value < cleanupThreshold)
				{
					list.Add(key);
				}
			}
			foreach (string fileName in list)
			{
				this.WriteFooterAndUninitialize(fileName);
			}
		}

		/// <summary>
		/// Flushes all pending file operations.
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <remarks>
		/// The timeout parameter is ignored, because file APIs don't provide
		/// the needed functionality.
		/// </remarks>
		// Token: 0x060008A3 RID: 2211 RVA: 0x00017404 File Offset: 0x00015604
		protected override void FlushAsync(AsyncContinuation asyncContinuation)
		{
			try
			{
				int num = 0;
				while (num < this.recentAppenders.Length && this.recentAppenders[num] != null)
				{
					this.recentAppenders[num].Flush();
					num++;
				}
				asyncContinuation(null);
			}
			catch (Exception exception)
			{
				if (exception.MustBeRethrown())
				{
					throw;
				}
				asyncContinuation(exception);
			}
		}

		/// <summary>
		/// Initializes file logging by creating data structures that
		/// enable efficient multi-file logging.
		/// </summary>
		// Token: 0x060008A4 RID: 2212 RVA: 0x00017468 File Offset: 0x00015668
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			if (!this.KeepFileOpen)
			{
				this.appenderFactory = RetryingMultiProcessFileAppender.TheFactory;
			}
			else if (this.ArchiveAboveSize != -1L || this.ArchiveEvery != FileArchivePeriod.None)
			{
				if (this.NetworkWrites)
				{
					this.appenderFactory = RetryingMultiProcessFileAppender.TheFactory;
				}
				else if (this.ConcurrentWrites)
				{
					this.appenderFactory = MutexMultiProcessFileAppender.TheFactory;
				}
				else
				{
					this.appenderFactory = CountingSingleProcessFileAppender.TheFactory;
				}
			}
			else if (this.NetworkWrites)
			{
				this.appenderFactory = RetryingMultiProcessFileAppender.TheFactory;
			}
			else if (this.ConcurrentWrites)
			{
				this.appenderFactory = MutexMultiProcessFileAppender.TheFactory;
			}
			else
			{
				this.appenderFactory = SingleProcessFileAppender.TheFactory;
			}
			this.recentAppenders = new BaseFileAppender[this.OpenFileCacheSize];
			if ((this.OpenFileCacheSize > 0 || this.EnableFileDelete) && this.OpenFileCacheTimeout > 0)
			{
				this.autoClosingTimer = new Timer(new TimerCallback(this.AutoClosingTimerCallback), null, this.OpenFileCacheTimeout * 1000, this.OpenFileCacheTimeout * 1000);
			}
		}

		/// <summary>
		/// Closes the file(s) opened for writing.
		/// </summary>
		// Token: 0x060008A5 RID: 2213 RVA: 0x0001756C File Offset: 0x0001576C
		protected override void CloseTarget()
		{
			base.CloseTarget();
			foreach (string fileName in new List<string>(this.initializedFiles.Keys))
			{
				this.WriteFooterAndUninitialize(fileName);
			}
			if (this.autoClosingTimer != null)
			{
				this.autoClosingTimer.Change(-1, -1);
				this.autoClosingTimer.Dispose();
				this.autoClosingTimer = null;
			}
			for (int i = 0; i < this.recentAppenders.Length; i++)
			{
				if (this.recentAppenders[i] == null)
				{
					return;
				}
				this.recentAppenders[i].Close();
				this.recentAppenders[i] = null;
			}
		}

		/// <summary>
		/// Writes the specified logging event to a file specified in the FileName 
		/// parameter.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x060008A6 RID: 2214 RVA: 0x0001762C File Offset: 0x0001582C
		protected override void Write(LogEventInfo logEvent)
		{
			string fileName = this.FileName.Render(logEvent);
			byte[] bytesToWrite = this.GetBytesToWrite(logEvent);
			if (this.ShouldAutoArchive(fileName, logEvent, bytesToWrite.Length))
			{
				this.InvalidateCacheItem(fileName);
				this.DoAutoArchive(fileName, logEvent);
			}
			this.WriteToFile(fileName, bytesToWrite, false);
		}

		/// <summary>
		/// Writes the specified array of logging events to a file specified in the FileName
		/// parameter.
		/// </summary>
		/// <param name="logEvents">An array of <see cref="T:NLog.LogEventInfo" /> objects.</param>
		/// <remarks>
		/// This function makes use of the fact that the events are batched by sorting
		/// the requests by filename. This optimizes the number of open/close calls
		/// and can help improve performance.
		/// </remarks>
		// Token: 0x060008A7 RID: 2215 RVA: 0x00017688 File Offset: 0x00015888
		protected override void Write(AsyncLogEventInfo[] logEvents)
		{
			Dictionary<string, List<AsyncLogEventInfo>> dictionary = logEvents.BucketSort((AsyncLogEventInfo c) => this.FileName.Render(c.LogEvent));
			using (MemoryStream memoryStream = new MemoryStream())
			{
				List<AsyncContinuation> list = new List<AsyncContinuation>();
				foreach (KeyValuePair<string, List<AsyncLogEventInfo>> keyValuePair in dictionary)
				{
					string key = keyValuePair.Key;
					memoryStream.SetLength(0L);
					memoryStream.Position = 0L;
					LogEventInfo logEventInfo = null;
					foreach (AsyncLogEventInfo asyncLogEventInfo in keyValuePair.Value)
					{
						if (logEventInfo == null)
						{
							logEventInfo = asyncLogEventInfo.LogEvent;
						}
						byte[] bytesToWrite = this.GetBytesToWrite(asyncLogEventInfo.LogEvent);
						memoryStream.Write(bytesToWrite, 0, bytesToWrite.Length);
						list.Add(asyncLogEventInfo.Continuation);
					}
					this.FlushCurrentFileWrites(key, logEventInfo, memoryStream, list);
				}
			}
		}

		/// <summary>
		/// Formats the log event for write.
		/// </summary>
		/// <param name="logEvent">The log event to be formatted.</param>
		/// <returns>A string representation of the log event.</returns>
		// Token: 0x060008A8 RID: 2216 RVA: 0x000177AC File Offset: 0x000159AC
		protected virtual string GetFormattedMessage(LogEventInfo logEvent)
		{
			return this.Layout.Render(logEvent);
		}

		/// <summary>
		/// Gets the bytes to be written to the file.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>Array of bytes that are ready to be written.</returns>
		// Token: 0x060008A9 RID: 2217 RVA: 0x000177BC File Offset: 0x000159BC
		protected virtual byte[] GetBytesToWrite(LogEventInfo logEvent)
		{
			string s = this.GetFormattedMessage(logEvent) + this.NewLineChars;
			return this.TransformBytes(this.Encoding.GetBytes(s));
		}

		/// <summary>
		/// Modifies the specified byte array before it gets sent to a file.
		/// </summary>
		/// <param name="value">The byte array.</param>
		/// <returns>The modified byte array. The function can do the modification in-place.</returns>
		// Token: 0x060008AA RID: 2218 RVA: 0x000177EE File Offset: 0x000159EE
		protected virtual byte[] TransformBytes(byte[] value)
		{
			return value;
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x000177F4 File Offset: 0x000159F4
		private static string ReplaceNumber(string pattern, int value)
		{
			int num = pattern.IndexOf("{#", StringComparison.Ordinal);
			int num2 = pattern.IndexOf("#}", StringComparison.Ordinal) + 2;
			int totalWidth = num2 - num - 2;
			return pattern.Substring(0, num) + Convert.ToString(value, 10).PadLeft(totalWidth, '0') + pattern.Substring(num2);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00017848 File Offset: 0x00015A48
		private void FlushCurrentFileWrites(string currentFileName, LogEventInfo firstLogEvent, MemoryStream ms, List<AsyncContinuation> pendingContinuations)
		{
			Exception exception = null;
			try
			{
				if (currentFileName != null)
				{
					if (this.ShouldAutoArchive(currentFileName, firstLogEvent, (int)ms.Length))
					{
						this.WriteFooterAndUninitialize(currentFileName);
						this.InvalidateCacheItem(currentFileName);
						this.DoAutoArchive(currentFileName, firstLogEvent);
					}
					this.WriteToFile(currentFileName, ms.ToArray(), false);
				}
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				exception = ex;
			}
			foreach (AsyncContinuation asyncContinuation in pendingContinuations)
			{
				asyncContinuation(exception);
			}
			pendingContinuations.Clear();
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x000178F8 File Offset: 0x00015AF8
		private void RecursiveRollingRename(string fileName, string pattern, int archiveNumber)
		{
			if (archiveNumber >= this.MaxArchiveFiles)
			{
				File.Delete(fileName);
				return;
			}
			if (!File.Exists(fileName))
			{
				return;
			}
			string text = FileTarget.ReplaceNumber(pattern, archiveNumber);
			if (File.Exists(fileName))
			{
				this.RecursiveRollingRename(text, pattern, archiveNumber + 1);
			}
			InternalLogger.Trace("Renaming {0} to {1}", new object[]
			{
				fileName,
				text
			});
			try
			{
				File.Move(fileName, text);
			}
			catch (IOException)
			{
				string directoryName = Path.GetDirectoryName(text);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.Move(fileName, text);
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0001798C File Offset: 0x00015B8C
		private void SequentialArchive(string fileName, string pattern)
		{
			string fileName2 = Path.GetFileName(pattern);
			int num = fileName2.IndexOf("{#", StringComparison.Ordinal);
			int num2 = fileName2.IndexOf("#}", StringComparison.Ordinal) + 2;
			int num3 = fileName2.Length - num2;
			string searchPattern = fileName2.Substring(0, num) + "*" + fileName2.Substring(num2);
			string directoryName = Path.GetDirectoryName(Path.GetFullPath(pattern));
			int num4 = -1;
			int num5 = -1;
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			try
			{
				string[] files = Directory.GetFiles(directoryName, searchPattern);
				int i = 0;
				while (i < files.Length)
				{
					string text = files[i];
					string fileName3 = Path.GetFileName(text);
					string value = fileName3.Substring(num, fileName3.Length - num3 - num);
					int num6;
					try
					{
						num6 = Convert.ToInt32(value, CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
						goto IL_D5;
					}
					goto IL_A9;
					IL_D5:
					i++;
					continue;
					IL_A9:
					num4 = Math.Max(num4, num6);
					if (num5 != -1)
					{
						num5 = Math.Min(num5, num6);
					}
					else
					{
						num5 = num6;
					}
					dictionary[num6] = text;
					goto IL_D5;
				}
				num4++;
			}
			catch (DirectoryNotFoundException)
			{
				Directory.CreateDirectory(directoryName);
				num4 = 0;
			}
			if (num5 != -1)
			{
				int num7 = num4 - this.MaxArchiveFiles + 1;
				for (int j = num5; j < num7; j++)
				{
					string path;
					if (dictionary.TryGetValue(j, out path))
					{
						File.Delete(path);
					}
				}
			}
			string destFileName = FileTarget.ReplaceNumber(pattern, num4);
			File.Move(fileName, destFileName);
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00017AF8 File Offset: 0x00015CF8
		private void DoAutoArchive(string fileName, LogEventInfo ev)
		{
			FileInfo fileInfo = new FileInfo(fileName);
			if (!fileInfo.Exists)
			{
				return;
			}
			string pattern;
			if (this.ArchiveFileName == null)
			{
				string extension = Path.GetExtension(fileName);
				pattern = Path.ChangeExtension(fileInfo.FullName, ".{#}" + extension);
			}
			else
			{
				pattern = this.ArchiveFileName.Render(ev);
			}
			switch (this.ArchiveNumbering)
			{
			case ArchiveNumberingMode.Sequence:
				this.SequentialArchive(fileInfo.FullName, pattern);
				return;
			case ArchiveNumberingMode.Rolling:
				this.RecursiveRollingRename(fileInfo.FullName, pattern, 0);
				return;
			default:
				return;
			}
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00017B7C File Offset: 0x00015D7C
		private bool ShouldAutoArchive(string fileName, LogEventInfo ev, int upcomingWriteSize)
		{
			if (this.ArchiveAboveSize == -1L && this.ArchiveEvery == FileArchivePeriod.None)
			{
				return false;
			}
			DateTime dateTime;
			long num;
			if (!this.GetFileInfo(fileName, out dateTime, out num))
			{
				return false;
			}
			if (this.ArchiveAboveSize != -1L && num + (long)upcomingWriteSize > this.ArchiveAboveSize)
			{
				return true;
			}
			if (this.ArchiveEvery != FileArchivePeriod.None)
			{
				string format;
				switch (this.ArchiveEvery)
				{
				case FileArchivePeriod.Year:
					format = "yyyy";
					goto IL_90;
				case FileArchivePeriod.Month:
					format = "yyyyMM";
					goto IL_90;
				case FileArchivePeriod.Hour:
					format = "yyyyMMddHH";
					goto IL_90;
				case FileArchivePeriod.Minute:
					format = "yyyyMMddHHmm";
					goto IL_90;
				}
				format = "yyyyMMdd";
				IL_90:
				string a = dateTime.ToString(format, CultureInfo.InvariantCulture);
				string b = ev.TimeStamp.ToString(format, CultureInfo.InvariantCulture);
				if (a != b)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00017C4C File Offset: 0x00015E4C
		private void AutoClosingTimerCallback(object state)
		{
			lock (base.SyncRoot)
			{
				if (base.IsInitialized)
				{
					try
					{
						DateTime t = DateTime.Now.AddSeconds((double)(-(double)this.OpenFileCacheTimeout));
						int num = 0;
						while (num < this.recentAppenders.Length && this.recentAppenders[num] != null)
						{
							if (this.recentAppenders[num].OpenTime < t)
							{
								for (int i = num; i < this.recentAppenders.Length; i++)
								{
									if (this.recentAppenders[i] == null)
									{
										break;
									}
									this.recentAppenders[i].Close();
									this.recentAppenders[i] = null;
								}
								break;
							}
							num++;
						}
					}
					catch (Exception ex)
					{
						if (ex.MustBeRethrown())
						{
							throw;
						}
						InternalLogger.Warn("Exception in AutoClosingTimerCallback: {0}", new object[]
						{
							ex
						});
					}
				}
			}
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00017D40 File Offset: 0x00015F40
		private void WriteToFile(string fileName, byte[] bytes, bool justData)
		{
			if (this.ReplaceFileContentsOnEachWrite)
			{
				using (FileStream fileStream = File.Create(fileName))
				{
					byte[] headerBytes = this.GetHeaderBytes();
					byte[] footerBytes = this.GetFooterBytes();
					if (headerBytes != null)
					{
						fileStream.Write(headerBytes, 0, headerBytes.Length);
					}
					fileStream.Write(bytes, 0, bytes.Length);
					if (footerBytes != null)
					{
						fileStream.Write(footerBytes, 0, footerBytes.Length);
					}
				}
				return;
			}
			bool flag = false;
			if (!justData)
			{
				if (!this.initializedFiles.ContainsKey(fileName))
				{
					if (this.DeleteOldFileOnStartup)
					{
						try
						{
							File.Delete(fileName);
						}
						catch (Exception ex)
						{
							if (ex.MustBeRethrown())
							{
								throw;
							}
							InternalLogger.Warn("Unable to delete old log file '{0}': {1}", new object[]
							{
								fileName,
								ex
							});
						}
					}
					this.initializedFiles[fileName] = DateTime.Now;
					this.initializedFilesCounter++;
					flag = true;
					if (this.initializedFilesCounter >= 100)
					{
						this.initializedFilesCounter = 0;
						this.CleanupInitializedFiles();
					}
				}
				this.initializedFiles[fileName] = DateTime.Now;
			}
			BaseFileAppender baseFileAppender = null;
			int num = this.recentAppenders.Length - 1;
			for (int i = 0; i < this.recentAppenders.Length; i++)
			{
				if (this.recentAppenders[i] == null)
				{
					num = i;
					break;
				}
				if (this.recentAppenders[i].FileName == fileName)
				{
					BaseFileAppender baseFileAppender2 = this.recentAppenders[i];
					for (int j = i; j > 0; j--)
					{
						this.recentAppenders[j] = this.recentAppenders[j - 1];
					}
					this.recentAppenders[0] = baseFileAppender2;
					baseFileAppender = baseFileAppender2;
					break;
				}
			}
			if (baseFileAppender == null)
			{
				BaseFileAppender baseFileAppender3 = this.appenderFactory.Open(fileName, this);
				if (this.recentAppenders[num] != null)
				{
					this.recentAppenders[num].Close();
					this.recentAppenders[num] = null;
				}
				for (int k = num; k > 0; k--)
				{
					this.recentAppenders[k] = this.recentAppenders[k - 1];
				}
				this.recentAppenders[0] = baseFileAppender3;
				baseFileAppender = baseFileAppender3;
			}
			if (flag && !justData)
			{
				byte[] headerBytes2 = this.GetHeaderBytes();
				if (headerBytes2 != null)
				{
					baseFileAppender.Write(headerBytes2);
				}
			}
			baseFileAppender.Write(bytes);
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00017F70 File Offset: 0x00016170
		private byte[] GetHeaderBytes()
		{
			if (base.Header == null)
			{
				return null;
			}
			string s = base.Header.Render(LogEventInfo.CreateNullEvent()) + this.NewLineChars;
			return this.TransformBytes(this.Encoding.GetBytes(s));
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00017FB8 File Offset: 0x000161B8
		private byte[] GetFooterBytes()
		{
			if (base.Footer == null)
			{
				return null;
			}
			string s = base.Footer.Render(LogEventInfo.CreateNullEvent()) + this.NewLineChars;
			return this.TransformBytes(this.Encoding.GetBytes(s));
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00018000 File Offset: 0x00016200
		private void WriteFooterAndUninitialize(string fileName)
		{
			byte[] footerBytes = this.GetFooterBytes();
			if (footerBytes != null && File.Exists(fileName))
			{
				this.WriteToFile(fileName, footerBytes, true);
			}
			this.initializedFiles.Remove(fileName);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00018038 File Offset: 0x00016238
		private bool GetFileInfo(string fileName, out DateTime lastWriteTime, out long fileLength)
		{
			int num = 0;
			while (num < this.recentAppenders.Length && this.recentAppenders[num] != null)
			{
				if (this.recentAppenders[num].FileName == fileName)
				{
					this.recentAppenders[num].GetFileInfo(out lastWriteTime, out fileLength);
					return true;
				}
				num++;
			}
			FileInfo fileInfo = new FileInfo(fileName);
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

		// Token: 0x060008B7 RID: 2231 RVA: 0x000180C0 File Offset: 0x000162C0
		private void InvalidateCacheItem(string fileName)
		{
			for (int i = 0; i < this.recentAppenders.Length; i++)
			{
				if (this.recentAppenders[i] == null)
				{
					return;
				}
				if (this.recentAppenders[i].FileName == fileName)
				{
					this.recentAppenders[i].Close();
					for (int j = i; j < this.recentAppenders.Length - 1; j++)
					{
						this.recentAppenders[j] = this.recentAppenders[j + 1];
					}
					this.recentAppenders[this.recentAppenders.Length - 1] = null;
					return;
				}
			}
		}

		// Token: 0x04000290 RID: 656
		private readonly Dictionary<string, DateTime> initializedFiles = new Dictionary<string, DateTime>();

		// Token: 0x04000291 RID: 657
		private LineEndingMode lineEndingMode;

		// Token: 0x04000292 RID: 658
		private IFileAppenderFactory appenderFactory;

		// Token: 0x04000293 RID: 659
		private BaseFileAppender[] recentAppenders;

		// Token: 0x04000294 RID: 660
		private Timer autoClosingTimer;

		// Token: 0x04000295 RID: 661
		private int initializedFilesCounter;
	}
}
