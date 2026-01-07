using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000009 RID: 9
	public class CrystalReportsException : ApplicationException
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00003B02 File Offset: 0x00002B02
		public CrystalReportsException()
		{
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003B0D File Offset: 0x00002B0D
		public CrystalReportsException(string message) : base(message, null)
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003B1A File Offset: 0x00002B1A
		public CrystalReportsException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
