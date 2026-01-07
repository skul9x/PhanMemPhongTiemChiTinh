using System;
using System.Data;
using System.Data.Common;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000035 RID: 53
	public sealed class MySqlRowUpdatedEventArgs : RowUpdatedEventArgs
	{
		// Token: 0x060002CC RID: 716 RVA: 0x00012F93 File Offset: 0x00011F93
		public MySqlRowUpdatedEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping) : base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00012FA0 File Offset: 0x00011FA0
		public new MySqlCommand Command
		{
			get
			{
				return (MySqlCommand)base.Command;
			}
		}
	}
}
