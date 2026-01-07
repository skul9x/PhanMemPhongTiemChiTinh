using System;

namespace SubSonic
{
	/// <summary>
	/// Summary for the DeleteQuery class
	/// </summary>
	// Token: 0x02000088 RID: 136
	public class DeleteQuery : Query
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.DeleteQuery" /> class.
		/// </summary>
		/// <param name="tableName">The name of the table that the database will be queried for.</param>
		// Token: 0x060007A2 RID: 1954 RVA: 0x00024DF1 File Offset: 0x00022FF1
		public DeleteQuery(string tableName) : base(tableName)
		{
			base.QueryType = QueryType.Delete;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.DeleteQuery" /> class.
		/// </summary>
		/// <param name="table">The table.</param>
		// Token: 0x060007A3 RID: 1955 RVA: 0x00024E01 File Offset: 0x00023001
		public DeleteQuery(TableSchema.Table table) : base(table)
		{
			base.QueryType = QueryType.Delete;
		}
	}
}
