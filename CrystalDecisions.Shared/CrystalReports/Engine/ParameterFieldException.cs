using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000168 RID: 360
	[CLSCompliant(true)]
	public class ParameterFieldException : InvalidArgumentException
	{
		// Token: 0x0600061E RID: 1566 RVA: 0x000182E1 File Offset: 0x000172E1
		public ParameterFieldException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x000182EF File Offset: 0x000172EF
		public ParameterFieldException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
