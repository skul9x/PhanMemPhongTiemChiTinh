using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000167 RID: 359
	[CLSCompliant(true)]
	public class InvalidArgumentException : EngineException
	{
		// Token: 0x0600061C RID: 1564 RVA: 0x000182C5 File Offset: 0x000172C5
		public InvalidArgumentException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x000182D3 File Offset: 0x000172D3
		public InvalidArgumentException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
