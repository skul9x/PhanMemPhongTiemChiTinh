using System;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000080 RID: 128
	public class EnterpriseException : ApplicationException
	{
		// Token: 0x06000515 RID: 1301 RVA: 0x0001AE3B File Offset: 0x00019E3B
		public EnterpriseException(string message) : base(message, null)
		{
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0001AE48 File Offset: 0x00019E48
		public EnterpriseException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
