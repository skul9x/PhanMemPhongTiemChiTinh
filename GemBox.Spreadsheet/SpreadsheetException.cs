using System;
using System.Runtime.Serialization;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200015C RID: 348
	[Serializable]
	public class SpreadsheetException : Exception
	{
		// Token: 0x06000B4A RID: 2890 RVA: 0x00044279 File Offset: 0x00043279
		public SpreadsheetException()
		{
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00044281 File Offset: 0x00043281
		public SpreadsheetException(string msg) : base(msg)
		{
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0004428A File Offset: 0x0004328A
		public SpreadsheetException(string msg, Exception inner) : base(msg, inner)
		{
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00044294 File Offset: 0x00043294
		protected SpreadsheetException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
