using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000162 RID: 354
	[CLSCompliant(true)]
	public class LoadSaveReportException : EngineException
	{
		// Token: 0x06000612 RID: 1554 RVA: 0x00018239 File Offset: 0x00017239
		public LoadSaveReportException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00018247 File Offset: 0x00017247
		public LoadSaveReportException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
