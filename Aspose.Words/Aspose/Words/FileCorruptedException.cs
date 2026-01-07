using System;

namespace Aspose.Words
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public class FileCorruptedException : Exception
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x0000C7C4 File Offset: 0x0000A9C4
		internal FileCorruptedException(string message) : base(message)
		{
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0000C7D0 File Offset: 0x0000A9D0
		internal FileCorruptedException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0000C7DC File Offset: 0x0000A9DC
		internal FileCorruptedException(Exception innerException) : this(string.Intern("The document appears to be corrupted and cannot be loaded."), innerException)
		{
		}
	}
}
