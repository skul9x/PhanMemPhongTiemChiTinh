using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200016A RID: 362
	[CLSCompliant(true)]
	public class DataSourceException : EngineException
	{
		// Token: 0x06000622 RID: 1570 RVA: 0x00018319 File Offset: 0x00017319
		public DataSourceException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00018327 File Offset: 0x00017327
		public DataSourceException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
