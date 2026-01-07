using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace CrystalDecisions.CrystalReports.SCREventLog
{
	// Token: 0x02000153 RID: 339
	[CLSCompliant(true)]
	public class SCRPrintEngineEventLog : SCREventLog
	{
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x00015D9C File Offset: 0x00014D9C
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x00015DB4 File Offset: 0x00014DB4
		public int ThreadID
		{
			get
			{
				return this.threadID;
			}
			set
			{
				this.threadID = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00015DC0 File Offset: 0x00014DC0
		public string AppName
		{
			get
			{
				return this.appName;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x00015DD8 File Offset: 0x00014DD8
		// (set) Token: 0x06000573 RID: 1395 RVA: 0x00015DF0 File Offset: 0x00014DF0
		public string UserInfo
		{
			get
			{
				return this.userInfo;
			}
			set
			{
				this.userInfo = value;
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00015DFC File Offset: 0x00014DFC
		public SCRPrintEngineEventLog(string source_, string appName_) : base(source_)
		{
			if (appName_ == null)
			{
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00015E35 File Offset: 0x00014E35
		private SCRPrintEngineEventLog()
		{
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00015E58 File Offset: 0x00014E58
		public override bool writeLogEntry()
		{
			bool result;
			try
			{
				byte[] rawData = null;
				short category = 0;
				try
				{
					EventLog.WriteEntry(base.Source, string.Format("{0}\n{1}", this.eventDesc, this.userInfo), (EventLogEntryType)this.m_eventSeverity, (int)((short)this.m_eventID), category, rawData);
				}
				catch
				{
				}
				result = true;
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

		// Token: 0x06000577 RID: 1399 RVA: 0x00015EF0 File Offset: 0x00014EF0
		public override bool writeLogEntry(StreamWriter logDataStream, string sepChar)
		{
			try
			{
				if (!base.writeLogEntry(logDataStream, sepChar))
				{
					return false;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Job Status = ");
				stringBuilder.Append(this.m_jobStatus);
				stringBuilder.Append(";");
				stringBuilder.Append("Job ID = ");
				stringBuilder.Append(base.JobID.ToString());
				stringBuilder.Append(";");
				stringBuilder.Append("Report Name = ");
				stringBuilder.Append(this.m_reportName);
				stringBuilder.Append(";");
				stringBuilder.Append("Thread ID = ");
				stringBuilder.Append(this.threadID.ToString());
				stringBuilder.Append(";");
				stringBuilder.Append("Application Name = ");
				stringBuilder.Append(this.appName);
				stringBuilder.Append(";");
				stringBuilder.Append("\r\n");
				stringBuilder.Append("UserInfo = ");
				stringBuilder.Append("\r\n");
				stringBuilder.Append(this.userInfo);
				logDataStream.Write(stringBuilder.ToString());
				logDataStream.WriteLine();
				logDataStream.Write(this.m_eventData);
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

		// Token: 0x04000E8E RID: 3726
		private int threadID = -1;

		// Token: 0x04000E8F RID: 3727
		private string appName = null;

		// Token: 0x04000E90 RID: 3728
		private string userInfo = null;
	}
}
