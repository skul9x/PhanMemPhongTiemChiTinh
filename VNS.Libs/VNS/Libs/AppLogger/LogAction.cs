using System;
using System.IO;
using System.Windows.Forms;

namespace VNS.Libs.AppLogger
{
	// Token: 0x0200004D RID: 77
	public class LogAction
	{
		// Token: 0x06000245 RID: 581 RVA: 0x00015CA4 File Offset: 0x00013EA4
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

		// Token: 0x06000246 RID: 582 RVA: 0x00015D20 File Offset: 0x00013F20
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

		// Token: 0x06000247 RID: 583 RVA: 0x00015DCC File Offset: 0x00013FCC
		public static string getApplicationStartupPath()
		{
			string text = AppDomain.CurrentDomain.BaseDirectory.Trim();
			if (text.EndsWith("\\"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00015E14 File Offset: 0x00014014
		public static string getApplicationStartupPathEndedWithDirectorySeparatorChar()
		{
			string text = AppDomain.CurrentDomain.BaseDirectory.Trim();
			if (text.EndsWith("\\"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text + "\\";
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00015E64 File Offset: 0x00014064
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

		// Token: 0x0600024A RID: 586 RVA: 0x00015F10 File Offset: 0x00014110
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

		// Token: 0x0600024B RID: 587 RVA: 0x00015FBC File Offset: 0x000141BC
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

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x0600024E RID: 590
		private delegate void AddLog(ListBox lstAct, string content);
	}
}
