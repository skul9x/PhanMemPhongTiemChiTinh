using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000170 RID: 368
	[CLSCompliant(true)]
	public class InvalidGroupException : EngineException
	{
		// Token: 0x0600062F RID: 1583 RVA: 0x000183DE File Offset: 0x000173DE
		public InvalidGroupException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000183EC File Offset: 0x000173EC
		public InvalidGroupException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
