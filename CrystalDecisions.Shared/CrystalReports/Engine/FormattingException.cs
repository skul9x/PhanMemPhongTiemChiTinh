using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000164 RID: 356
	[CLSCompliant(true)]
	public class FormattingException : EngineException
	{
		// Token: 0x06000616 RID: 1558 RVA: 0x00018271 File Offset: 0x00017271
		public FormattingException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0001827F File Offset: 0x0001727F
		public FormattingException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
