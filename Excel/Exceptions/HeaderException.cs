using System;

namespace Excel.Exceptions
{
	// Token: 0x0200003B RID: 59
	public class HeaderException : Exception
	{
		// Token: 0x06000138 RID: 312 RVA: 0x00004E43 File Offset: 0x00003043
		public HeaderException()
		{
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00004E4B File Offset: 0x0000304B
		public HeaderException(string message) : base(message)
		{
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00004E54 File Offset: 0x00003054
		public HeaderException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
