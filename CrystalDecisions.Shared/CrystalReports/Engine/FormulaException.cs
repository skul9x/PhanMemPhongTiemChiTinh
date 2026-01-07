using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200016D RID: 365
	[CLSCompliant(true)]
	public class FormulaException : EngineException
	{
		// Token: 0x06000628 RID: 1576 RVA: 0x0001836D File Offset: 0x0001736D
		public FormulaException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001837B File Offset: 0x0001737B
		public FormulaException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
