using System;
using System.Diagnostics;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000061 RID: 97
	internal class PerformanceMonitor
	{
		// Token: 0x060004A7 RID: 1191 RVA: 0x0001C75C File Offset: 0x0001B75C
		public PerformanceMonitor(MySqlConnection connection)
		{
			this.connection = connection;
			string perfMonCategoryName = Resources.PerfMonCategoryName;
			if (connection.Settings.UsePerformanceMonitor && PerformanceMonitor.procedureHardQueries == null)
			{
				try
				{
					PerformanceMonitor.procedureHardQueries = new PerformanceCounter(perfMonCategoryName, "HardProcedureQueries", false);
					PerformanceMonitor.procedureSoftQueries = new PerformanceCounter(perfMonCategoryName, "SoftProcedureQueries", false);
				}
				catch (Exception ex)
				{
					Logger.LogException(ex);
				}
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001C7D0 File Offset: 0x0001B7D0
		public void AddHardProcedureQuery()
		{
			if (!this.connection.Settings.UsePerformanceMonitor || PerformanceMonitor.procedureHardQueries == null)
			{
				return;
			}
			PerformanceMonitor.procedureHardQueries.Increment();
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001C7F7 File Offset: 0x0001B7F7
		public void AddSoftProcedureQuery()
		{
			if (!this.connection.Settings.UsePerformanceMonitor || PerformanceMonitor.procedureSoftQueries == null)
			{
				return;
			}
			PerformanceMonitor.procedureSoftQueries.Increment();
		}

		// Token: 0x04000309 RID: 777
		private MySqlConnection connection;

		// Token: 0x0400030A RID: 778
		private static PerformanceCounter procedureHardQueries;

		// Token: 0x0400030B RID: 779
		private static PerformanceCounter procedureSoftQueries;
	}
}
