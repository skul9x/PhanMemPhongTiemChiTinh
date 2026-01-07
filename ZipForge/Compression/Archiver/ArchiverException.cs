using System;

namespace ComponentAce.Compression.Archiver
{
	// Token: 0x0200001F RID: 31
	public class ArchiverException : Exception
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000091FF File Offset: 0x000081FF
		// (set) Token: 0x0600016B RID: 363 RVA: 0x00009207 File Offset: 0x00008207
		public object[] Args
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00009210 File Offset: 0x00008210
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00009218 File Offset: 0x00008218
		public int ErrorCode
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00009221 File Offset: 0x00008221
		public ArchiverException(string message, int errorCode, object[] Args, Exception innerException) : base(message, innerException)
		{
			this.Args = Args;
			this.a = errorCode;
		}

		// Token: 0x040000D8 RID: 216
		private int a;

		// Token: 0x040000D9 RID: 217
		private object[] b;
	}
}
