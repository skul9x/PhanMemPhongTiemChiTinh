using System;
using System.Diagnostics;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200002B RID: 43
	internal class Logger
	{
		// Token: 0x0600023B RID: 571 RVA: 0x000113B3 File Offset: 0x000103B3
		private Logger()
		{
		}

		// Token: 0x0600023C RID: 572 RVA: 0x000113BC File Offset: 0x000103BC
		public static void LogCommand(DBCmd cmd, string text)
		{
			string s = string.Format("Executing command {0} with text ='{1}'", cmd, text);
			Logger.WriteLine(s);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x000113E1 File Offset: 0x000103E1
		public static void LogInformation(string msg)
		{
			Trace.WriteLine(msg);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x000113EC File Offset: 0x000103EC
		public static void LogException(Exception ex)
		{
			string s = string.Format("EXCEPTION: " + ex.Message, new object[0]);
			Logger.WriteLine(s);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0001141B File Offset: 0x0001041B
		public static void LogWarning(string s)
		{
			Logger.WriteLine("WARNING:" + s);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0001142D File Offset: 0x0001042D
		public static void Write(string s)
		{
			Trace.Write(s);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00011435 File Offset: 0x00010435
		public static void WriteLine(string s)
		{
			Trace.WriteLine(string.Format("[{0}] - {1}", DateTime.Now, s));
		}
	}
}
