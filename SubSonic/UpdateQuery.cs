using System;

namespace SubSonic
{
	/// <summary>
	/// Summary for the UpdateQuery class
	/// </summary>
	// Token: 0x02000087 RID: 135
	public class UpdateQuery : Query
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.UpdateQuery" /> class.
		/// </summary>
		/// <param name="tableName">The name of the table that the database will be queried for.</param>
		// Token: 0x060007A0 RID: 1952 RVA: 0x00024DD1 File Offset: 0x00022FD1
		public UpdateQuery(string tableName) : base(tableName)
		{
			base.QueryType = QueryType.Update;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.UpdateQuery" /> class.
		/// </summary>
		/// <param name="table">The table.</param>
		// Token: 0x060007A1 RID: 1953 RVA: 0x00024DE1 File Offset: 0x00022FE1
		public UpdateQuery(TableSchema.Table table) : base(table)
		{
			base.QueryType = QueryType.Update;
		}
	}
}
