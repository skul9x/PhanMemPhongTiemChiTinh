using System;
using System.Data;
using System.Data.Common;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000034 RID: 52
	public sealed class MySqlRowUpdatingEventArgs : RowUpdatingEventArgs
	{
		// Token: 0x060002C9 RID: 713 RVA: 0x00012F70 File Offset: 0x00011F70
		public MySqlRowUpdatingEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping) : base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00012F7D File Offset: 0x00011F7D
		// (set) Token: 0x060002CB RID: 715 RVA: 0x00012F8A File Offset: 0x00011F8A
		public new MySqlCommand Command
		{
			get
			{
				return (MySqlCommand)base.Command;
			}
			set
			{
				base.Command = value;
			}
		}
	}
}
