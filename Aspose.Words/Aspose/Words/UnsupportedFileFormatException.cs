using System;

namespace Aspose.Words
{
	// Token: 0x02000678 RID: 1656
	[Serializable]
	public class UnsupportedFileFormatException : Exception
	{
		// Token: 0x06004022 RID: 16418 RVA: 0x001483DC File Offset: 0x001465DC
		internal UnsupportedFileFormatException(string message) : base(message)
		{
		}

		// Token: 0x06004023 RID: 16419 RVA: 0x001483E8 File Offset: 0x001465E8
		internal UnsupportedFileFormatException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
