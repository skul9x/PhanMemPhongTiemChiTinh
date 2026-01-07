using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000041 RID: 65
	public class MySqlScriptEventArgs : EventArgs
	{
		// Token: 0x170000D3 RID: 211
		// (set) Token: 0x06000342 RID: 834 RVA: 0x00014A38 File Offset: 0x00013A38
		internal ScriptStatement Statement
		{
			set
			{
				this.statement = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000343 RID: 835 RVA: 0x00014A41 File Offset: 0x00013A41
		public string StatementText
		{
			get
			{
				return this.statement.text;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00014A4E File Offset: 0x00013A4E
		public int Line
		{
			get
			{
				return this.statement.line;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000345 RID: 837 RVA: 0x00014A5B File Offset: 0x00013A5B
		public int Position
		{
			get
			{
				return this.statement.position;
			}
		}

		// Token: 0x0400025F RID: 607
		private ScriptStatement statement;
	}
}
