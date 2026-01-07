using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000169 RID: 361
	[CLSCompliant(true)]
	public class ParameterFieldCurrentValueException : ParameterFieldException
	{
		// Token: 0x06000620 RID: 1568 RVA: 0x000182FD File Offset: 0x000172FD
		public ParameterFieldCurrentValueException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001830B File Offset: 0x0001730B
		public ParameterFieldCurrentValueException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
