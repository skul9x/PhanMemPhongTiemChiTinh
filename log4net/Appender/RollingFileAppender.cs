using System;
using System.Collections;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x020000A2 RID: 162
	public class RollingFileAppender : FileAppender
	{
		// Token: 0x06000465 RID: 1125 RVA: 0x0000DCCC File Offset: 0x0000CCCC
		public RollingFileAppender()
		{
			this.m_dateTime = new RollingFileAppender.DefaultDateTime();
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0000DD2F File Offset: 0x0000CD2F
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x0000DD37 File Offset: 0x0000CD37
		public string DatePattern
		{
			get
			{
				return this.m_datePattern;
			}
			set
			{
				this.m_datePattern = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0000DD40 File Offset: 0x0000CD40
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x0000DD48 File Offset: 0x0000CD48
		public int MaxSizeRollBackups
		{
			get
			{
				return this.m_maxSizeRollBackups;
			}
			set
			{
				this.m_maxSizeRollBackups = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x0000DD51 File Offset: 0x0000CD51
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x0000DD59 File Offset: 0x0000CD59
		public long MaxFileSize
		{
			get
			{
				return this.m_maxFileSize;
			}
			set
			{
				this.m_maxFileSize = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x0000DD62 File Offset: 0x0000CD62
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x0000DD74 File Offset: 0x0000CD74
		public string MaximumFileSize
		{
			get
			{
				return this.m_maxFileSize.ToString(NumberFormatInfo.InvariantInfo);
			}
			set
			{
				this.m_maxFileSize = OptionConverter.ToFileSize(value, this.m_maxFileSize + 1L);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0000DD8B File Offset: 0x0000CD8B
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x0000DD93 File Offset: 0x0000CD93
		public int CountDirection
		{
			get
			{
				return this.m_countDirection;
			}
			set
			{
				this.m_countDirection = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0000DD9C File Offset: 0x0000CD9C
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x0000DDA4 File Offset: 0x0000CDA4
		public RollingFileAppender.RollingMode RollingStyle
		{
			get
			{
				return this.m_rollingStyle;
			}
			set
			{
				this.m_rollingStyle = value;
				switch (this.m_rollingStyle)
				{
				case RollingFileAppender.RollingMode.Once:
					this.m_rollDate = false;
					this.m_rollSize = false;
					base.AppendToFile = false;
					return;
				case RollingFileAppender.RollingMode.Size:
					this.m_rollDate = false;
					this.m_rollSize = true;
					return;
				case RollingFileAppender.RollingMode.Date:
					this.m_rollDate = true;
					this.m_rollSize = false;
					return;
				case RollingFileAppender.RollingMode.Composite:
					this.m_rollDate = true;
					this.m_rollSize = true;
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0000DE18 File Offset: 0x0000CE18
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x0000DE20 File Offset: 0x0000CE20
		public bool StaticLogFileName
		{
			get
			{
				return this.m_staticLogFileName;
			}
			set
			{
				this.m_staticLogFileName = value;
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0000DE29 File Offset: 0x0000CE29
		protected override void SetQWForFiles(TextWriter writer)
		{
			base.QuietWriter = new CountingQuietTextWriter(writer, this.ErrorHandler);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0000DE3D File Offset: 0x0000CE3D
		protected override void Append(LoggingEvent loggingEvent)
		{
			this.AdjustFileBeforeAppend();
			base.Append(loggingEvent);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0000DE4C File Offset: 0x0000CE4C
		protected override void Append(LoggingEvent[] loggingEvents)
		{
			this.AdjustFileBeforeAppend();
			base.Append(loggingEvents);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0000DE5C File Offset: 0x0000CE5C
		protected virtual void AdjustFileBeforeAppend()
		{
			if (this.m_rollDate)
			{
				DateTime now = this.m_dateTime.Now;
				if (now >= this.m_nextCheck)
				{
					this.m_now = now;
					this.m_nextCheck = this.NextCheckDate(this.m_now, this.m_rollPoint);
					this.RollOverTime(true);
				}
			}
			if (this.m_rollSize && this.File != null && ((CountingQuietTextWriter)base.QuietWriter).Count >= this.m_maxFileSize)
			{
				this.RollOverSize();
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0000DEE0 File Offset: 0x0000CEE0
		protected override void OpenFile(string fileName, bool append)
		{
			lock (this)
			{
				fileName = this.GetNextOutputFileName(fileName);
				long count = 0L;
				if (append)
				{
					using (base.SecurityContext.Impersonate(this))
					{
						if (System.IO.File.Exists(fileName))
						{
							count = new FileInfo(fileName).Length;
						}
						goto IL_71;
					}
				}
				if (LogLog.IsErrorEnabled && this.m_maxSizeRollBackups != 0 && this.FileExists(fileName))
				{
					LogLog.Error("RollingFileAppender: INTERNAL ERROR. Append is False but OutputFile [" + fileName + "] already exists.");
				}
				IL_71:
				if (!this.m_staticLogFileName)
				{
					this.m_scheduledFilename = fileName;
				}
				base.OpenFile(fileName, append);
				((CountingQuietTextWriter)base.QuietWriter).Count = count;
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0000DFAC File Offset: 0x0000CFAC
		protected string GetNextOutputFileName(string fileName)
		{
			if (!this.m_staticLogFileName)
			{
				fileName = fileName.Trim();
				if (this.m_rollDate)
				{
					fileName += this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo);
				}
				if (this.m_countDirection >= 0)
				{
					fileName = fileName + '.' + this.m_curSizeRollBackups;
				}
			}
			return fileName;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0000E014 File Offset: 0x0000D014
		private void DetermineCurSizeRollBackups()
		{
			this.m_curSizeRollBackups = 0;
			string text = null;
			string baseFile = null;
			using (base.SecurityContext.Impersonate(this))
			{
				text = Path.GetFullPath(this.m_baseFileName);
				baseFile = Path.GetFileName(text);
			}
			ArrayList existingFiles = this.GetExistingFiles(text);
			this.InitializeRollBackups(baseFile, existingFiles);
			LogLog.Debug("RollingFileAppender: curSizeRollBackups starts at [" + this.m_curSizeRollBackups + "]");
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0000E098 File Offset: 0x0000D098
		private static string GetWildcardPatternForFile(string baseFileName)
		{
			return baseFileName + '*';
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0000E0A8 File Offset: 0x0000D0A8
		private ArrayList GetExistingFiles(string baseFilePath)
		{
			ArrayList arrayList = new ArrayList();
			string text = null;
			using (base.SecurityContext.Impersonate(this))
			{
				string fullPath = Path.GetFullPath(baseFilePath);
				text = Path.GetDirectoryName(fullPath);
				if (Directory.Exists(text))
				{
					string fileName = Path.GetFileName(fullPath);
					string[] files = Directory.GetFiles(text, RollingFileAppender.GetWildcardPatternForFile(fileName));
					if (files != null)
					{
						for (int i = 0; i < files.Length; i++)
						{
							string fileName2 = Path.GetFileName(files[i]);
							if (fileName2.StartsWith(fileName))
							{
								arrayList.Add(fileName2);
							}
						}
					}
				}
			}
			LogLog.Debug("RollingFileAppender: Searched for existing files in [" + text + "]");
			return arrayList;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0000E160 File Offset: 0x0000D160
		private void RollOverIfDateBoundaryCrossing()
		{
			if (this.m_staticLogFileName && this.m_rollDate && this.FileExists(this.m_baseFileName))
			{
				DateTime lastWriteTime;
				using (base.SecurityContext.Impersonate(this))
				{
					lastWriteTime = System.IO.File.GetLastWriteTime(this.m_baseFileName);
				}
				LogLog.Debug(string.Concat(new string[]
				{
					"RollingFileAppender: [",
					lastWriteTime.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo),
					"] vs. [",
					this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo),
					"]"
				}));
				if (!lastWriteTime.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo).Equals(this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo)))
				{
					this.m_scheduledFilename = this.m_baseFileName + lastWriteTime.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo);
					LogLog.Debug("RollingFileAppender: Initial roll over to [" + this.m_scheduledFilename + "]");
					this.RollOverTime(false);
					LogLog.Debug("RollingFileAppender: curSizeRollBackups after rollOver at [" + this.m_curSizeRollBackups + "]");
				}
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000E2B4 File Offset: 0x0000D2B4
		protected void ExistingInit()
		{
			this.DetermineCurSizeRollBackups();
			this.RollOverIfDateBoundaryCrossing();
			if (!base.AppendToFile)
			{
				bool flag = false;
				string nextOutputFileName = this.GetNextOutputFileName(this.m_baseFileName);
				using (base.SecurityContext.Impersonate(this))
				{
					flag = System.IO.File.Exists(nextOutputFileName);
				}
				if (flag)
				{
					if (this.m_maxSizeRollBackups == 0)
					{
						LogLog.Debug("RollingFileAppender: Output file [" + nextOutputFileName + "] already exists. MaxSizeRollBackups is 0; cannot roll. Overwriting existing file.");
						return;
					}
					LogLog.Debug("RollingFileAppender: Output file [" + nextOutputFileName + "] already exists. Not appending to file. Rolling existing file out of the way.");
					this.RollOverRenameFiles(nextOutputFileName);
				}
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0000E354 File Offset: 0x0000D354
		private void InitializeFromOneFile(string baseFile, string curFileName)
		{
			if (!curFileName.StartsWith(baseFile))
			{
				return;
			}
			if (curFileName.Equals(baseFile))
			{
				return;
			}
			int num = curFileName.LastIndexOf(".");
			if (-1 == num)
			{
				return;
			}
			if (this.m_staticLogFileName)
			{
				int num2 = curFileName.Length - num;
				if (baseFile.Length + num2 != curFileName.Length)
				{
					return;
				}
			}
			if (this.m_rollDate && !this.m_staticLogFileName && !curFileName.StartsWith(baseFile + this.m_dateTime.Now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo)))
			{
				LogLog.Debug("RollingFileAppender: Ignoring file [" + curFileName + "] because it is from a different date period");
				return;
			}
			try
			{
				int num3;
				if (SystemInfo.TryParse(curFileName.Substring(num + 1), out num3) && num3 > this.m_curSizeRollBackups)
				{
					if (this.m_maxSizeRollBackups != 0)
					{
						if (-1 == this.m_maxSizeRollBackups)
						{
							this.m_curSizeRollBackups = num3;
						}
						else if (this.m_countDirection >= 0)
						{
							this.m_curSizeRollBackups = num3;
						}
						else if (num3 <= this.m_maxSizeRollBackups)
						{
							this.m_curSizeRollBackups = num3;
						}
					}
					LogLog.Debug(string.Concat(new object[]
					{
						"RollingFileAppender: File name [",
						curFileName,
						"] moves current count to [",
						this.m_curSizeRollBackups,
						"]"
					}));
				}
			}
			catch (FormatException)
			{
				LogLog.Debug("RollingFileAppender: Encountered a backup file not ending in .x [" + curFileName + "]");
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0000E4C4 File Offset: 0x0000D4C4
		private void InitializeRollBackups(string baseFile, ArrayList arrayFiles)
		{
			if (arrayFiles != null)
			{
				string baseFile2 = baseFile.ToLower(CultureInfo.InvariantCulture);
				foreach (object obj in arrayFiles)
				{
					string text = (string)obj;
					this.InitializeFromOneFile(baseFile2, text.ToLower(CultureInfo.InvariantCulture));
				}
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0000E534 File Offset: 0x0000D534
		private RollingFileAppender.RollPoint ComputeCheckPeriod(string datePattern)
		{
			string text = RollingFileAppender.s_date1970.ToString(datePattern, DateTimeFormatInfo.InvariantInfo);
			for (int i = 0; i <= 5; i++)
			{
				string text2 = this.NextCheckDate(RollingFileAppender.s_date1970, (RollingFileAppender.RollPoint)i).ToString(datePattern, DateTimeFormatInfo.InvariantInfo);
				LogLog.Debug(string.Concat(new object[]
				{
					"RollingFileAppender: Type = [",
					i,
					"], r0 = [",
					text,
					"], r1 = [",
					text2,
					"]"
				}));
				if (text != null && text2 != null && !text.Equals(text2))
				{
					return (RollingFileAppender.RollPoint)i;
				}
			}
			return RollingFileAppender.RollPoint.InvalidRollPoint;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0000E5E0 File Offset: 0x0000D5E0
		public override void ActivateOptions()
		{
			if (this.m_rollDate && this.m_datePattern != null)
			{
				this.m_now = this.m_dateTime.Now;
				this.m_rollPoint = this.ComputeCheckPeriod(this.m_datePattern);
				if (this.m_rollPoint == RollingFileAppender.RollPoint.InvalidRollPoint)
				{
					throw new ArgumentException("Invalid RollPoint, unable to parse [" + this.m_datePattern + "]");
				}
				this.m_nextCheck = this.NextCheckDate(this.m_now, this.m_rollPoint);
			}
			else if (this.m_rollDate)
			{
				this.ErrorHandler.Error("Either DatePattern or rollingStyle options are not set for [" + base.Name + "].");
			}
			if (base.SecurityContext == null)
			{
				base.SecurityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
			using (base.SecurityContext.Impersonate(this))
			{
				base.File = FileAppender.ConvertToFullPath(base.File.Trim());
				this.m_baseFileName = base.File;
			}
			if (this.m_rollDate && this.File != null && this.m_scheduledFilename == null)
			{
				this.m_scheduledFilename = this.File + this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo);
			}
			this.ExistingInit();
			base.ActivateOptions();
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0000E738 File Offset: 0x0000D738
		protected void RollOverTime(bool fileIsOpen)
		{
			if (this.m_staticLogFileName)
			{
				if (this.m_datePattern == null)
				{
					this.ErrorHandler.Error("Missing DatePattern option in rollOver().");
					return;
				}
				string text = this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo);
				if (this.m_scheduledFilename.Equals(this.File + text))
				{
					this.ErrorHandler.Error(string.Concat(new string[]
					{
						"Compare ",
						this.m_scheduledFilename,
						" : ",
						this.File,
						text
					}));
					return;
				}
				if (fileIsOpen)
				{
					base.CloseFile();
				}
				for (int i = 1; i <= this.m_curSizeRollBackups; i++)
				{
					string fromFile = this.File + '.' + i;
					string toFile = this.m_scheduledFilename + '.' + i;
					this.RollFile(fromFile, toFile);
				}
				this.RollFile(this.File, this.m_scheduledFilename);
			}
			this.m_curSizeRollBackups = 0;
			this.m_scheduledFilename = this.File + this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo);
			if (fileIsOpen)
			{
				this.SafeOpenFile(this.m_baseFileName, false);
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0000E884 File Offset: 0x0000D884
		protected void RollFile(string fromFile, string toFile)
		{
			if (this.FileExists(fromFile))
			{
				this.DeleteFile(toFile);
				try
				{
					LogLog.Debug(string.Concat(new string[]
					{
						"RollingFileAppender: Moving [",
						fromFile,
						"] -> [",
						toFile,
						"]"
					}));
					using (base.SecurityContext.Impersonate(this))
					{
						System.IO.File.Move(fromFile, toFile);
					}
					return;
				}
				catch (Exception e)
				{
					this.ErrorHandler.Error(string.Concat(new string[]
					{
						"Exception while rolling file [",
						fromFile,
						"] -> [",
						toFile,
						"]"
					}), e, ErrorCode.GenericFailure);
					return;
				}
			}
			LogLog.Warn(string.Concat(new string[]
			{
				"RollingFileAppender: Cannot RollFile [",
				fromFile,
				"] -> [",
				toFile,
				"]. Source does not exist"
			}));
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0000E98C File Offset: 0x0000D98C
		protected bool FileExists(string path)
		{
			bool result;
			using (base.SecurityContext.Impersonate(this))
			{
				result = System.IO.File.Exists(path);
			}
			return result;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0000E9CC File Offset: 0x0000D9CC
		protected void DeleteFile(string fileName)
		{
			if (this.FileExists(fileName))
			{
				string text = fileName;
				string text2 = string.Concat(new object[]
				{
					fileName,
					".",
					Environment.TickCount,
					".DeletePending"
				});
				try
				{
					using (base.SecurityContext.Impersonate(this))
					{
						System.IO.File.Move(fileName, text2);
					}
					text = text2;
				}
				catch (Exception exception)
				{
					LogLog.Debug(string.Concat(new string[]
					{
						"RollingFileAppender: Exception while moving file to be deleted [",
						fileName,
						"] -> [",
						text2,
						"]"
					}), exception);
				}
				try
				{
					using (base.SecurityContext.Impersonate(this))
					{
						System.IO.File.Delete(text);
					}
					LogLog.Debug("RollingFileAppender: Deleted file [" + fileName + "]");
				}
				catch (Exception ex)
				{
					if (text == fileName)
					{
						this.ErrorHandler.Error("Exception while deleting file [" + text + "]", ex, ErrorCode.GenericFailure);
					}
					else
					{
						LogLog.Debug("RollingFileAppender: Exception while deleting temp file [" + text + "]", ex);
					}
				}
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0000EB30 File Offset: 0x0000DB30
		protected void RollOverSize()
		{
			base.CloseFile();
			LogLog.Debug("RollingFileAppender: rolling over count [" + ((CountingQuietTextWriter)base.QuietWriter).Count + "]");
			LogLog.Debug("RollingFileAppender: maxSizeRollBackups [" + this.m_maxSizeRollBackups + "]");
			LogLog.Debug("RollingFileAppender: curSizeRollBackups [" + this.m_curSizeRollBackups + "]");
			LogLog.Debug("RollingFileAppender: countDirection [" + this.m_countDirection + "]");
			this.RollOverRenameFiles(this.File);
			if (!this.m_staticLogFileName && this.m_countDirection >= 0)
			{
				this.m_curSizeRollBackups++;
			}
			this.SafeOpenFile(this.m_baseFileName, false);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0000EC04 File Offset: 0x0000DC04
		protected void RollOverRenameFiles(string baseFileName)
		{
			if (this.m_maxSizeRollBackups != 0)
			{
				if (this.m_countDirection < 0)
				{
					if (this.m_curSizeRollBackups == this.m_maxSizeRollBackups)
					{
						this.DeleteFile(baseFileName + '.' + this.m_maxSizeRollBackups);
						this.m_curSizeRollBackups--;
					}
					for (int i = this.m_curSizeRollBackups; i >= 1; i--)
					{
						this.RollFile(baseFileName + "." + i, baseFileName + '.' + (i + 1));
					}
					this.m_curSizeRollBackups++;
					this.RollFile(baseFileName, baseFileName + ".1");
					return;
				}
				if (this.m_curSizeRollBackups >= this.m_maxSizeRollBackups && this.m_maxSizeRollBackups > 0)
				{
					int num = this.m_curSizeRollBackups - this.m_maxSizeRollBackups;
					if (this.m_staticLogFileName)
					{
						num++;
					}
					string text = baseFileName;
					if (!this.m_staticLogFileName)
					{
						int num2 = text.LastIndexOf(".");
						if (num2 >= 0)
						{
							text = text.Substring(0, num2);
						}
					}
					this.DeleteFile(text + '.' + num);
				}
				if (this.m_staticLogFileName)
				{
					this.m_curSizeRollBackups++;
					this.RollFile(baseFileName, baseFileName + '.' + this.m_curSizeRollBackups);
				}
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0000ED64 File Offset: 0x0000DD64
		protected DateTime NextCheckDate(DateTime currentDateTime, RollingFileAppender.RollPoint rollPoint)
		{
			DateTime result = currentDateTime;
			switch (rollPoint)
			{
			case RollingFileAppender.RollPoint.TopOfMinute:
				result = result.AddMilliseconds((double)(-(double)result.Millisecond));
				result = result.AddSeconds((double)(-(double)result.Second));
				result = result.AddMinutes(1.0);
				break;
			case RollingFileAppender.RollPoint.TopOfHour:
				result = result.AddMilliseconds((double)(-(double)result.Millisecond));
				result = result.AddSeconds((double)(-(double)result.Second));
				result = result.AddMinutes((double)(-(double)result.Minute));
				result = result.AddHours(1.0);
				break;
			case RollingFileAppender.RollPoint.HalfDay:
				result = result.AddMilliseconds((double)(-(double)result.Millisecond));
				result = result.AddSeconds((double)(-(double)result.Second));
				result = result.AddMinutes((double)(-(double)result.Minute));
				if (result.Hour < 12)
				{
					result = result.AddHours((double)(12 - result.Hour));
				}
				else
				{
					result = result.AddHours((double)(-(double)result.Hour));
					result = result.AddDays(1.0);
				}
				break;
			case RollingFileAppender.RollPoint.TopOfDay:
				result = result.AddMilliseconds((double)(-(double)result.Millisecond));
				result = result.AddSeconds((double)(-(double)result.Second));
				result = result.AddMinutes((double)(-(double)result.Minute));
				result = result.AddHours((double)(-(double)result.Hour));
				result = result.AddDays(1.0);
				break;
			case RollingFileAppender.RollPoint.TopOfWeek:
				result = result.AddMilliseconds((double)(-(double)result.Millisecond));
				result = result.AddSeconds((double)(-(double)result.Second));
				result = result.AddMinutes((double)(-(double)result.Minute));
				result = result.AddHours((double)(-(double)result.Hour));
				result = result.AddDays((double)((DayOfWeek)7 - result.DayOfWeek));
				break;
			case RollingFileAppender.RollPoint.TopOfMonth:
				result = result.AddMilliseconds((double)(-(double)result.Millisecond));
				result = result.AddSeconds((double)(-(double)result.Second));
				result = result.AddMinutes((double)(-(double)result.Minute));
				result = result.AddHours((double)(-(double)result.Hour));
				result = result.AddDays((double)(1 - result.Day));
				result = result.AddMonths(1);
				break;
			}
			return result;
		}

		// Token: 0x0400018B RID: 395
		private RollingFileAppender.IDateTime m_dateTime;

		// Token: 0x0400018C RID: 396
		private string m_datePattern = ".yyyy-MM-dd";

		// Token: 0x0400018D RID: 397
		private string m_scheduledFilename;

		// Token: 0x0400018E RID: 398
		private DateTime m_nextCheck = DateTime.MaxValue;

		// Token: 0x0400018F RID: 399
		private DateTime m_now;

		// Token: 0x04000190 RID: 400
		private RollingFileAppender.RollPoint m_rollPoint;

		// Token: 0x04000191 RID: 401
		private long m_maxFileSize = 10485760L;

		// Token: 0x04000192 RID: 402
		private int m_maxSizeRollBackups;

		// Token: 0x04000193 RID: 403
		private int m_curSizeRollBackups;

		// Token: 0x04000194 RID: 404
		private int m_countDirection = -1;

		// Token: 0x04000195 RID: 405
		private RollingFileAppender.RollingMode m_rollingStyle = RollingFileAppender.RollingMode.Composite;

		// Token: 0x04000196 RID: 406
		private bool m_rollDate = true;

		// Token: 0x04000197 RID: 407
		private bool m_rollSize = true;

		// Token: 0x04000198 RID: 408
		private bool m_staticLogFileName = true;

		// Token: 0x04000199 RID: 409
		private string m_baseFileName;

		// Token: 0x0400019A RID: 410
		private static readonly DateTime s_date1970 = new DateTime(1970, 1, 1);

		// Token: 0x020000A3 RID: 163
		public enum RollingMode
		{
			// Token: 0x0400019C RID: 412
			Once,
			// Token: 0x0400019D RID: 413
			Size,
			// Token: 0x0400019E RID: 414
			Date,
			// Token: 0x0400019F RID: 415
			Composite
		}

		// Token: 0x020000A4 RID: 164
		protected enum RollPoint
		{
			// Token: 0x040001A1 RID: 417
			InvalidRollPoint = -1,
			// Token: 0x040001A2 RID: 418
			TopOfMinute,
			// Token: 0x040001A3 RID: 419
			TopOfHour,
			// Token: 0x040001A4 RID: 420
			HalfDay,
			// Token: 0x040001A5 RID: 421
			TopOfDay,
			// Token: 0x040001A6 RID: 422
			TopOfWeek,
			// Token: 0x040001A7 RID: 423
			TopOfMonth
		}

		// Token: 0x020000A5 RID: 165
		public interface IDateTime
		{
			// Token: 0x17000103 RID: 259
			// (get) Token: 0x0600048B RID: 1163
			DateTime Now { get; }
		}

		// Token: 0x020000A6 RID: 166
		private class DefaultDateTime : RollingFileAppender.IDateTime
		{
			// Token: 0x17000104 RID: 260
			// (get) Token: 0x0600048C RID: 1164 RVA: 0x0000EFBB File Offset: 0x0000DFBB
			public DateTime Now
			{
				get
				{
					return DateTime.Now;
				}
			}
		}
	}
}
