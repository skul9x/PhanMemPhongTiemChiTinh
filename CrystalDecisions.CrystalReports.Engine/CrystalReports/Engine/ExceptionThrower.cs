using System;
using System.Reflection;
using System.Security;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.SCREventLog;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000028 RID: 40
	internal class ExceptionThrower
	{
		// Token: 0x06000120 RID: 288 RVA: 0x000052FC File Offset: 0x000042FC
		public static void ThrowEngineException(string messageID, EngineExceptionErrorID id)
		{
			string @string = CREngineRes.GetString(messageID);
			try
			{
				EngineExceptionUtils.DoThrowException(@string, id);
			}
			catch (Exception e)
			{
				if (ReportDocument.IsEventLogEnabled(EventLogLevel.LogEngineErrors))
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(Assembly.GetExecutingAssembly().ToString());
					stringBuilder.Append(":\n");
					ExceptionThrower.LogSCRException(stringBuilder.ToString(), (int)id, e);
				}
				throw;
			}
			catch
			{
				if (ReportDocument.IsEventLogEnabled(EventLogLevel.LogEngineErrors))
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(Assembly.GetExecutingAssembly().ToString());
					stringBuilder.Append(":\n");
					ExceptionThrower.LogSCRException(stringBuilder.ToString(), (int)id, new CrystalReportsException("Non-CLS Exception"));
				}
				throw;
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000053D0 File Offset: 0x000043D0
		private ExceptionThrower()
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000053DC File Offset: 0x000043DC
		private static SCRPrintEngineEventLog getEventLog(string strModule, string strDomain)
		{
			if (strModule == null)
			{
				strModule = SCREventLogBase.CallerModule();
			}
			if (strDomain == null)
			{
				strDomain = SCREventLogBase.CallerName();
			}
			return new SCRPrintEngineEventLog(strModule, strDomain);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005424 File Offset: 0x00004424
		private static void LogSCRException(string message, int errorCode, Exception e)
		{
			try
			{
				string strDomain = SCREventLogBase.CallerName();
				string @string = CREngineRes.GetString("IDS_EVENTLOG_SOURCE");
				SCRPrintEngineEventLog eventLog = ExceptionThrower.getEventLog(@string, strDomain);
				eventLog.Category = "CREngine";
				eventLog.EventDescription = message;
				eventLog.EventID = errorCode;
				eventLog.UserName = SystemInformation.UserName;
				eventLog.UserInfo = ExceptionFormatter.GetFormattedStackTrace(e);
				eventLog.ThreadID = Thread.CurrentThread.ManagedThreadId;
				eventLog.writeEvent();
			}
			catch (SecurityException)
			{
			}
		}
	}
}
