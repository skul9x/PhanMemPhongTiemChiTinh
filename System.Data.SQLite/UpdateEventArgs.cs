using System;

namespace System.Data.SQLite
{
	// Token: 0x02000034 RID: 52
	public class UpdateEventArgs : EventArgs
	{
		// Token: 0x060002C4 RID: 708 RVA: 0x000B206D File Offset: 0x000AD46D
		internal UpdateEventArgs(string database, string table, UpdateEventType eventType, long rowid)
		{
			this.Database = database;
			this.Table = table;
			this.Event = eventType;
			this.RowId = rowid;
		}

		// Token: 0x040000D4 RID: 212
		public readonly string Database;

		// Token: 0x040000D5 RID: 213
		public readonly string Table;

		// Token: 0x040000D6 RID: 214
		public readonly UpdateEventType Event;

		// Token: 0x040000D7 RID: 215
		public readonly long RowId;
	}
}
