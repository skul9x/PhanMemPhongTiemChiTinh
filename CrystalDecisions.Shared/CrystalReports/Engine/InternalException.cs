using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200016F RID: 367
	[CLSCompliant(true)]
	public class InternalException : EngineException
	{
		// Token: 0x0600062D RID: 1581 RVA: 0x000183C2 File Offset: 0x000173C2
		public InternalException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x000183D0 File Offset: 0x000173D0
		public InternalException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
