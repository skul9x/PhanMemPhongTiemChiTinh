using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200016B RID: 363
	[CLSCompliant(true)]
	public class LogOnException : DataSourceException
	{
		// Token: 0x06000624 RID: 1572 RVA: 0x00018335 File Offset: 0x00017335
		public LogOnException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00018343 File Offset: 0x00017343
		public LogOnException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
