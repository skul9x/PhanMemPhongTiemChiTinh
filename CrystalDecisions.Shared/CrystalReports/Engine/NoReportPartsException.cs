using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200016E RID: 366
	[CLSCompliant(true)]
	public class NoReportPartsException : EngineException
	{
		// Token: 0x0600062A RID: 1578 RVA: 0x00018389 File Offset: 0x00017389
		public NoReportPartsException() : this(string.Empty, null)
		{
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001839A File Offset: 0x0001739A
		public NoReportPartsException(Exception e) : base(string.Empty, EngineExceptionErrorID.NoReportPartsError, e)
		{
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x000183B0 File Offset: 0x000173B0
		public NoReportPartsException(string message, Exception e) : base(message, EngineExceptionErrorID.NoReportPartsError, e)
		{
		}
	}
}
