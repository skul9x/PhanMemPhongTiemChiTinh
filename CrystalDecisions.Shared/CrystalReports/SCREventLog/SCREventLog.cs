using System;
using System.IO;
using System.Text;

namespace CrystalDecisions.CrystalReports.SCREventLog
{
	// Token: 0x02000152 RID: 338
	[CLSCompliant(true)]
	public class SCREventLog : SCREventLogBase
	{
		// Token: 0x06000557 RID: 1367 RVA: 0x00015780 File Offset: 0x00014780
		public SCREventLog()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Environment.GetEnvironmentVariable("TEMP"));
			stringBuilder.Append("\\CREngineEventLog.txt");
			this.logPathFile = stringBuilder.ToString();
			this.columnHeadings = "Type,Date,Time,Source,Category,Event ID, User,Computer,Description,EventData";
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00015808 File Offset: 0x00014808
		public SCREventLog(string source_) : base(source_)
		{
			this.m_reportName = "";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Environment.GetEnvironmentVariable("TEMP"));
			stringBuilder.Append("\\CREngineEventLog.txt");
			this.logPathFile = stringBuilder.ToString();
			this.columnHeadings = "Type,Date,Time,Source,Category,Event ID, User,Computer,Description,EventData";
			if ((this.dest & SCREventLogDestination.SCR_ELD_EVENTLOG) == SCREventLogDestination.SCR_ELD_EVENTLOG)
			{
				if (Environment.OSVersion.Platform != PlatformID.Win32NT)
				{
					this.dest = SCREventLogDestination.SCR_ELD_FILE;
				}
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x000158CC File Offset: 0x000148CC
		protected override void Finalize()
		{
			try
			{
				if (this.logDataStream != null)
				{
					this.logDataStream.Flush();
					this.logDataStream.Close();
				}
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
			}
			catch
			{
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00015954 File Offset: 0x00014954
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x0001596C File Offset: 0x0001496C
		public SCRJobStatus JobStatus
		{
			get
			{
				return this.m_jobStatus;
			}
			set
			{
				this.m_jobStatus = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00015978 File Offset: 0x00014978
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x00015990 File Offset: 0x00014990
		public int JobID
		{
			get
			{
				return this.m_jobID;
			}
			set
			{
				this.m_jobID = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x0001599C File Offset: 0x0001499C
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x000159B4 File Offset: 0x000149B4
		public string ReportName
		{
			get
			{
				return this.m_reportName;
			}
			set
			{
				this.m_reportName = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x000159C0 File Offset: 0x000149C0
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x000159D8 File Offset: 0x000149D8
		public SCREventLogDestination LogDestination
		{
			get
			{
				return this.dest;
			}
			set
			{
				this.dest = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x000159E4 File Offset: 0x000149E4
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x000159FC File Offset: 0x000149FC
		public string LogPathFile
		{
			get
			{
				return this.logPathFile;
			}
			set
			{
				this.logPathFile = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x00015A08 File Offset: 0x00014A08
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x00015A20 File Offset: 0x00014A20
		public SCRSepStyle SeparatorStyle
		{
			get
			{
				return this.sepStyle;
			}
			set
			{
				this.sepStyle = value;
			}
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00015A2C File Offset: 0x00014A2C
		[CLSCompliant(false)]
		public bool writeEvent()
		{
			try
			{
				if (this.dest == SCREventLogDestination.SCR_ELD_NONE)
				{
					return false;
				}
				if ((this.dest & SCREventLogDestination.SCR_ELD_EVENTLOG) == SCREventLogDestination.SCR_ELD_EVENTLOG)
				{
					return this.logto_EventLog();
				}
				if ((this.dest & SCREventLogDestination.SCR_ELD_FILE) == SCREventLogDestination.SCR_ELD_FILE)
				{
					return this.logto_Diskfile();
				}
				if ((this.dest & SCREventLogDestination.SCR_ELD_REMOTE) == SCREventLogDestination.SCR_ELD_REMOTE)
				{
					return this.logto_Remote();
				}
				if ((this.dest & SCREventLogDestination.SCR_ELD_EXCEPT) == SCREventLogDestination.SCR_ELD_EXCEPT)
				{
					return this.logto_Except();
				}
				if ((this.dest & SCREventLogDestination.SCR_ELD_UI) == SCREventLogDestination.SCR_ELD_UI)
				{
					return this.logto_UI();
				}
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00015B1C File Offset: 0x00014B1C
		public override bool writeLogEntry()
		{
			return false;
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00015B30 File Offset: 0x00014B30
		public override bool writeLogEntry(StreamWriter logDataStream, string sepChar)
		{
			try
			{
				if (!base.writeLogEntry(logDataStream, sepChar))
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
			}
			catch
			{
			}
			return true;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00015B90 File Offset: 0x00014B90
		private bool logto_EventLog()
		{
			bool result;
			try
			{
				result = this.writeLogEntry();
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
				result = false;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00015BE0 File Offset: 0x00014BE0
		private bool logto_Diskfile()
		{
			try
			{
				if (this.logPathFile.Length < 0)
				{
					return false;
				}
				if (this.logDataStream == null)
				{
					FileStream stream = this.openLogFile();
					this.logDataStream = new StreamWriter(stream);
					this.logDataStream.WriteLine(this.columnHeadings);
					this.logDataStream.Flush();
				}
				if (this.logDataStream != null)
				{
					string sepChar = "\t";
					if (this.sepStyle == SCRSepStyle.SCR_SS_CSV)
					{
						sepChar = ",";
					}
					this.logDataStream.BaseStream.Seek(0L, SeekOrigin.End);
					this.writeLogEntry(this.logDataStream, sepChar);
					this.logDataStream.WriteLine();
					this.logDataStream.Flush();
					return true;
				}
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
				return false;
			}
			catch
			{
				return false;
			}
			return false;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00015D04 File Offset: 0x00014D04
		private bool logto_Remote()
		{
			return false;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00015D18 File Offset: 0x00014D18
		private bool logto_Except()
		{
			return false;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00015D2C File Offset: 0x00014D2C
		private bool logto_UI()
		{
			return false;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00015D40 File Offset: 0x00014D40
		private FileStream openLogFile()
		{
			FileStream result = null;
			try
			{
				result = new FileStream(this.logPathFile, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite);
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x04000E86 RID: 3718
		protected SCRJobStatus m_jobStatus = SCRJobStatus.SCR_JS_JOBNOTSTARTED;

		// Token: 0x04000E87 RID: 3719
		protected int m_jobID = -1;

		// Token: 0x04000E88 RID: 3720
		protected string m_reportName = null;

		// Token: 0x04000E89 RID: 3721
		private SCREventLogDestination dest = SCREventLogDestination.SCR_ELD_EVENTLOG;

		// Token: 0x04000E8A RID: 3722
		private string logPathFile = null;

		// Token: 0x04000E8B RID: 3723
		private SCRSepStyle sepStyle = SCRSepStyle.SCR_SS_CSV;

		// Token: 0x04000E8C RID: 3724
		private StreamWriter logDataStream = null;

		// Token: 0x04000E8D RID: 3725
		private string columnHeadings = null;
	}
}
