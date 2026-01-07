using System;

namespace Excel.Exceptions
{
	// Token: 0x0200003A RID: 58
	public class BiffRecordException : Exception
	{
		// Token: 0x06000135 RID: 309 RVA: 0x00004E28 File Offset: 0x00003028
		public BiffRecordException()
		{
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00004E30 File Offset: 0x00003030
		public BiffRecordException(string message) : base(message)
		{
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00004E39 File Offset: 0x00003039
		public BiffRecordException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
