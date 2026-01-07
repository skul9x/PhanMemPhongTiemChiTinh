using System;
using System.IO;
using System.Windows.Forms;

namespace VMS.LIS.CommonLibrary.AppLogger
{
	// Token: 0x0200000E RID: 14
	public class LogAction
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002A80 File Offset: 0x00000C80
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

		// Token: 0x06000021 RID: 33 RVA: 0x00002AFC File Offset: 0x00000CFC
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

		// Token: 0x06000022 RID: 34 RVA: 0x00002BA8 File Offset: 0x00000DA8
		public static string getApplicationStartupPath()
		{
			string text = AppDomain.CurrentDomain.BaseDirectory.Trim();
			if (text.EndsWith("\\"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002BF0 File Offset: 0x00000DF0
		public static string getApplicationStartupPathEndedWithDirectorySeparatorChar()
		{
			string text = AppDomain.CurrentDomain.BaseDirectory.Trim();
			if (text.EndsWith("\\"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text + "\\";
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002C40 File Offset: 0x00000E40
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

		// Token: 0x06000025 RID: 37 RVA: 0x00002CEC File Offset: 0x00000EEC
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

		// Token: 0x06000026 RID: 38 RVA: 0x00002D98 File Offset: 0x00000F98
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

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x06000029 RID: 41
		private delegate void AddLog(ListBox lstAct, string content);
	}
}
