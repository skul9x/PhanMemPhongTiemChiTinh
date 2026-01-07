using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000166 RID: 358
	[CLSCompliant(true)]
	public class ExportException : EngineException
	{
		// Token: 0x0600061A RID: 1562 RVA: 0x000182A9 File Offset: 0x000172A9
		public ExportException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x000182B7 File Offset: 0x000172B7
		public ExportException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
