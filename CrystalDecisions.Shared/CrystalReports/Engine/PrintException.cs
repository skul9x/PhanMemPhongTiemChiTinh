using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000165 RID: 357
	[CLSCompliant(true)]
	public class PrintException : EngineException
	{
		// Token: 0x06000618 RID: 1560 RVA: 0x0001828D File Offset: 0x0001728D
		public PrintException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001829B File Offset: 0x0001729B
		public PrintException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
