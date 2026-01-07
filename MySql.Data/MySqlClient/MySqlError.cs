using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000047 RID: 71
	public class MySqlError
	{
		// Token: 0x06000376 RID: 886 RVA: 0x000150DB File Offset: 0x000140DB
		public MySqlError(string level, int code, string message)
		{
			this.level = level;
			this.code = code;
			this.message = message;
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000377 RID: 887 RVA: 0x000150F8 File Offset: 0x000140F8
		public string Level
		{
			get
			{
				return this.level;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00015100 File Offset: 0x00014100
		public int Code
		{
			get
			{
				return this.code;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00015108 File Offset: 0x00014108
		public string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x04000269 RID: 617
		private string level;

		// Token: 0x0400026A RID: 618
		private int code;

		// Token: 0x0400026B RID: 619
		private string message;
	}
}
