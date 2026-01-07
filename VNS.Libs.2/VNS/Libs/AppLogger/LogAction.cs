using System;
using System.IO;
using System.Windows.Forms;

namespace VNS.Libs.AppLogger
{
	// Token: 0x02000082 RID: 130
	public class LogAction
	{
		// Token: 0x06000655 RID: 1621 RVA: 0x00021B28 File Offset: 0x0001FD28
		public static void AddLog2List(ListBox lstAct, string content)
		{
			try
			{
				if (lstAct.InvokeRequired)
				{
					lstAct.Invoke(new LogAction.AddLog(LogAction.AddLog2List), new object[]
					{
						lstAct,
						content
					});
				}
				else
				{
					lstAct.BeginUpdate();
					lstAct.Items.Add(content);
					lstAct.EndUpdate();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00021BA4 File Offset: 0x0001FDA4
		public static void LogActions(string _content)
		{
			try
			{
				string path = Application.StartupPath + "\\Logs\\AppLog_" + Utility.GetYYMMDD(DateTime.Now) + ".txt";
				string directoryName = Path.GetDirectoryName(path);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				bool append = File.Exists(path);
				using (StreamWriter streamWriter = new StreamWriter(path, append))
				{
					streamWriter.WriteLine(_content);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00021C50 File Offset: 0x0001FE50
		public static string getApplicationStartupPath()
		{
			string text = AppDomain.CurrentDomain.BaseDirectory.Trim();
			if (text.EndsWith("\\"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00021C98 File Offset: 0x0001FE98
		public static string getApplicationStartupPathEndedWithDirectorySeparatorChar()
		{
			string text = AppDomain.CurrentDomain.BaseDirectory.Trim();
			if (text.EndsWith("\\"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text + "\\";
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00021CE8 File Offset: 0x0001FEE8
		public static void LogSCPService(string _content)
		{
			try
			{
				string path = LogAction.getApplicationStartupPathEndedWithDirectorySeparatorChar() + "ServicesLogs\\AppLog_" + Utility.GetYYMMDD(DateTime.Now) + ".txt";
				string directoryName = Path.GetDirectoryName(path);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				bool append = File.Exists(path);
				using (StreamWriter streamWriter = new StreamWriter(path, append))
				{
					streamWriter.WriteLine(_content);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00021D94 File Offset: 0x0001FF94
		public static void LogWindowService(string _content)
		{
			try
			{
				string path = LogAction.getApplicationStartupPathEndedWithDirectorySeparatorChar() + "ServicesLogs\\AppLog_" + Utility.GetYYMMDD(DateTime.Now) + ".txt";
				string directoryName = Path.GetDirectoryName(path);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				bool append = File.Exists(path);
				using (StreamWriter streamWriter = new StreamWriter(path, append))
				{
					streamWriter.WriteLine(_content);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00021E40 File Offset: 0x00020040
		public static void LogActions(string ActionLogFile, string _content)
		{
			try
			{
				string directoryName = Path.GetDirectoryName(ActionLogFile);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				bool append = File.Exists(ActionLogFile);
				using (StreamWriter streamWriter = new StreamWriter(ActionLogFile, append))
				{
					streamWriter.WriteLine(_content);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x02000083 RID: 131
		// (Invoke) Token: 0x0600065E RID: 1630
		private delegate void AddLog(ListBox lstAct, string content);
	}
}
