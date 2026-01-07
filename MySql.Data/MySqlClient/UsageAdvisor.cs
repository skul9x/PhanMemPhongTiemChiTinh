using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000056 RID: 86
	internal class UsageAdvisor
	{
		// Token: 0x0600041F RID: 1055 RVA: 0x0001A0AD File Offset: 0x000190AD
		public UsageAdvisor(MySqlConnection conn)
		{
			this.conn = conn;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0001A0BC File Offset: 0x000190BC
		public void ReadPartialResultSet(string cmdText)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAWarning(cmdText, "Not all rows in resultset were read.");
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0001A0DD File Offset: 0x000190DD
		public void UsingNoIndex(string cmdText)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAWarning(cmdText, "Not using an index.");
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0001A0FE File Offset: 0x000190FE
		public void UsingBadIndex(string cmdText)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAWarning(cmdText, "Using a bad index.");
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0001A11F File Offset: 0x0001911F
		public void AbortingSequentialAccess(MySqlField[] fields, int startIndex)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAHeader(null);
			Logger.WriteLine("");
			Logger.WriteLine("A rowset that was being accessed using SequentialAccess had to load all of its remaining columns.  This can cause performance problems.  This is most likely due to calling Prepare() on a command before reading all the columns of a rowset that is being accessed with SequentialAccess");
			UsageAdvisor.LogUAFooter();
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0001A154 File Offset: 0x00019154
		public void ReadPartialRowSet(string cmdText, bool[] uaFieldsUsed, MySqlField[] fields)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAHeader(cmdText);
			Logger.WriteLine("Reason: Every column was not accessed.  Consider a more focused query.");
			Logger.Write("Fields not accessed: ");
			for (int i = 0; i < uaFieldsUsed.Length; i++)
			{
				if (!uaFieldsUsed[i])
				{
					Logger.Write(" " + fields[i].ColumnName);
				}
			}
			Logger.WriteLine(" ");
			UsageAdvisor.LogUAFooter();
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0001A1C8 File Offset: 0x000191C8
		public void Converting(string cmdText, string columnName, string fromType, string toType)
		{
			if (!this.conn.Settings.UseUsageAdvisor)
			{
				return;
			}
			this.LogUAHeader(cmdText);
			Logger.WriteLine("Reason: Performing unnecessary conversion on field " + columnName + ".");
			Logger.WriteLine("From: " + fromType + " to " + toType);
			UsageAdvisor.LogUAFooter();
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001A220 File Offset: 0x00019220
		private void LogUAWarning(string cmdText, string reason)
		{
			this.LogUAHeader(cmdText);
			Logger.WriteLine("Reason: " + reason);
			UsageAdvisor.LogUAFooter();
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0001A240 File Offset: 0x00019240
		private void LogUAHeader(string cmdText)
		{
			Logger.WriteLine("USAGE ADVISOR WARNING -------------");
			Logger.WriteLine("Host: " + this.conn.Settings.Server);
			if (cmdText != null && cmdText.Length > 0)
			{
				Logger.WriteLine("Command Text:  " + cmdText);
			}
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001A292 File Offset: 0x00019292
		private static void LogUAFooter()
		{
			Logger.WriteLine("-----------------------------------");
		}

		// Token: 0x040002E2 RID: 738
		private MySqlConnection conn;
	}
}
