using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200016C RID: 364
	[CLSCompliant(true)]
	public class SubreportException : EngineException
	{
		// Token: 0x06000626 RID: 1574 RVA: 0x00018351 File Offset: 0x00017351
		public SubreportException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001835F File Offset: 0x0001735F
		public SubreportException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
