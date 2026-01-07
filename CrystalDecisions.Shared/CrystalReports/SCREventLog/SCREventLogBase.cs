using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;

namespace CrystalDecisions.CrystalReports.SCREventLog
{
	// Token: 0x02000151 RID: 337
	[CLSCompliant(true)]
	public class SCREventLogBase : EventLog
	{
		// Token: 0x06000544 RID: 1348 RVA: 0x00015386 File Offset: 0x00014386
		protected SCREventLogBase()
		{
			Console.WriteLine("Protected c'tor");
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x000153C8 File Offset: 0x000143C8
		public virtual bool writeLogEntry()
		{
			return false;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x000153DC File Offset: 0x000143DC
		public SCREventLogBase(string source_)
		{
			base.Source = source_;
			this.m_userName = "TODO: UserName";
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00015430 File Offset: 0x00014430
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x00015448 File Offset: 0x00014448
		public string Category
		{
			get
			{
				return this.m_category;
			}
			set
			{
				this.m_category = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00015454 File Offset: 0x00014454
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x0001546C File Offset: 0x0001446C
		public SCREventSeverity EventSeverity
		{
			get
			{
				return this.m_eventSeverity;
			}
			set
			{
				this.m_eventSeverity = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00015478 File Offset: 0x00014478
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x00015490 File Offset: 0x00014490
		public int EventID
		{
			get
			{
				return this.m_eventID;
			}
			set
			{
				this.m_eventID = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0001549C File Offset: 0x0001449C
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x000154B4 File Offset: 0x000144B4
		public string UserName
		{
			get
			{
				return this.m_userName;
			}
			set
			{
				this.m_userName = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x000154C0 File Offset: 0x000144C0
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x000154D8 File Offset: 0x000144D8
		public string EventDescription
		{
			get
			{
				return this.eventDesc;
			}
			set
			{
				this.eventDesc = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x000154E4 File Offset: 0x000144E4
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x000154FC File Offset: 0x000144FC
		public string EventData
		{
			get
			{
				return this.m_eventData;
			}
			set
			{
				this.m_eventData = value;
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00015508 File Offset: 0x00014508
		public new static string MachineName()
		{
			string result;
			try
			{
				result = Dns.GetHostName();
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00015558 File Offset: 0x00014558
		public static string CallerName()
		{
			string result;
			try
			{
				result = AppDomain.CurrentDomain.FriendlyName.ToString();
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x000155B0 File Offset: 0x000145B0
		public static string CallerModule()
		{
			string result;
			try
			{
				result = Assembly.GetExecutingAssembly().ToString();
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00015604 File Offset: 0x00014604
		public virtual bool writeLogEntry(StreamWriter logDataStream, string sepChar)
		{
			bool result;
			try
			{
				string value;
				if (this.m_eventSeverity == SCREventSeverity.SCR_ES_ERROR)
				{
					value = "Error";
				}
				else if (this.m_eventSeverity == SCREventSeverity.SCR_ES_WARNING)
				{
					value = "Warning";
				}
				else if (this.m_eventSeverity == SCREventSeverity.SCR_ES_INFORMATION)
				{
					value = "Information";
				}
				else
				{
					value = "ProgrammingError";
				}
				logDataStream.Write(value);
				logDataStream.Write(sepChar);
				DateTime now = DateTime.Now;
				logDataStream.Write(now.Date.ToString());
				logDataStream.Write(sepChar);
				logDataStream.Write(now.TimeOfDay.ToString());
				logDataStream.Write(sepChar);
				logDataStream.Write(sepChar);
				logDataStream.Write(this.m_category);
				logDataStream.Write(sepChar);
				logDataStream.Write(this.m_eventID.ToString());
				logDataStream.Write(sepChar);
				logDataStream.Write(this.m_userName);
				logDataStream.Write(sepChar);
				logDataStream.Write(this.eventDesc);
				logDataStream.Write(sepChar);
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

		// Token: 0x04000E80 RID: 3712
		protected SCREventSeverity m_eventSeverity = SCREventSeverity.SCR_ES_ERROR;

		// Token: 0x04000E81 RID: 3713
		protected string m_category = null;

		// Token: 0x04000E82 RID: 3714
		protected int m_eventID = -1;

		// Token: 0x04000E83 RID: 3715
		protected string m_userName = null;

		// Token: 0x04000E84 RID: 3716
		protected string eventDesc = null;

		// Token: 0x04000E85 RID: 3717
		protected string m_eventData = null;
	}
}
