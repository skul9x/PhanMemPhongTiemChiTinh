using System;
using System.IO;
using System.Windows.Forms;
using CmLibs;

namespace AppLogger
{
	// Token: 0x02000008 RID: 8
	public class LogAction
	{
		// Token: 0x06000011 RID: 17 RVA: 0x0000227C File Offset: 0x0000047C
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

		// Token: 0x06000012 RID: 18 RVA: 0x000022F8 File Offset: 0x000004F8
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

		// Token: 0x06000013 RID: 19 RVA: 0x000023A4 File Offset: 0x000005A4
		public static string getApplicationStartupPath()
		{
			string text = AppDomain.CurrentDomain.BaseDirectory.Trim();
			if (text.EndsWith("\\"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000023EC File Offset: 0x000005EC
		public static string getApplicationStartupPathEndedWithDirectorySeparatorChar()
		{
			string text = AppDomain.CurrentDomain.BaseDirectory.Trim();
			if (text.EndsWith("\\"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text + "\\";
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000243C File Offset: 0x0000063C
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

		// Token: 0x06000016 RID: 22 RVA: 0x000024E8 File Offset: 0x000006E8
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

		// Token: 0x06000017 RID: 23 RVA: 0x00002594 File Offset: 0x00000794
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

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x0600001A RID: 26
		private delegate void AddLog(ListBox lstAct, string content);
	}
}
