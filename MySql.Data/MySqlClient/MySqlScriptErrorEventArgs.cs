using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000042 RID: 66
	public class MySqlScriptErrorEventArgs : MySqlScriptEventArgs
	{
		// Token: 0x06000347 RID: 839 RVA: 0x00014A70 File Offset: 0x00013A70
		public MySqlScriptErrorEventArgs(Exception exception)
		{
			this.exception = exception;
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00014A7F File Offset: 0x00013A7F
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000349 RID: 841 RVA: 0x00014A87 File Offset: 0x00013A87
		// (set) Token: 0x0600034A RID: 842 RVA: 0x00014A8F File Offset: 0x00013A8F
		public bool Ignore
		{
			get
			{
				return this.ignore;
			}
			set
			{
				this.ignore = value;
			}
		}

		// Token: 0x04000260 RID: 608
		private Exception exception;

		// Token: 0x04000261 RID: 609
		private bool ignore;
	}
}
