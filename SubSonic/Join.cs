using System;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000062 RID: 98
	public class Join
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Join" /> class.
		/// </summary>
		/// <param name="from">From.</param>
		/// <param name="to">To.</param>
		/// <param name="joinType">Type of the join.</param>
		// Token: 0x0600052B RID: 1323 RVA: 0x00019A6D File Offset: 0x00017C6D
		public Join(TableSchema.TableColumn from, TableSchema.TableColumn to, Join.JoinType joinType)
		{
			this.FromColumn = from;
			this.ToColumn = to;
			this.Type = joinType;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Join" /> class.
		/// </summary>
		/// <param name="from">From.</param>
		/// <param name="to">To.</param>
		/// <param name="joinType">Type of the join.</param>
		// Token: 0x0600052C RID: 1324 RVA: 0x00019A8C File Offset: 0x00017C8C
		public Join(TableSchema.Table from, TableSchema.Table to, Join.JoinType joinType)
		{
			TableSchema.TableColumn tableColumn = null;
			TableSchema.TableColumn tableColumn2 = null;
			foreach (TableSchema.TableColumn tableColumn3 in from.Columns)
			{
				if (tableColumn3.IsForeignKey && !string.IsNullOrEmpty(tableColumn3.ForeignKeyTableName))
				{
					TableSchema.Table tableSchema = tableColumn3.Table.Provider.GetTableSchema(tableColumn3.ForeignKeyTableName, tableColumn3.Table.TableType);
					if (Utility.IsMatch(tableSchema.Name, to.Name))
					{
						tableColumn = tableColumn3;
						tableColumn2 = tableSchema.PrimaryKey;
						break;
					}
				}
			}
			if (tableColumn == null || tableColumn2 == null)
			{
				foreach (TableSchema.TableColumn tableColumn4 in to.Columns)
				{
					if (tableColumn4.IsForeignKey && !string.IsNullOrEmpty(tableColumn4.ForeignKeyTableName))
					{
						TableSchema.Table tableSchema2 = tableColumn4.Table.Provider.GetTableSchema(tableColumn4.ForeignKeyTableName, tableColumn4.Table.TableType);
						if (Utility.IsMatch(tableSchema2.Name, from.Name))
						{
							tableColumn2 = tableColumn4;
							tableColumn = tableSchema2.PrimaryKey;
							break;
						}
					}
				}
			}
			if (tableColumn == null || tableColumn2 == null)
			{
				if (to.Columns.Contains(from.PrimaryKey.ColumnName))
				{
					this.FromColumn = from.PrimaryKey;
					this.ToColumn = to.GetColumn(from.PrimaryKey.ColumnName);
				}
				else if (from.Columns.Contains(to.PrimaryKey.ColumnName))
				{
					this.FromColumn = from.GetColumn(to.PrimaryKey.ColumnName);
					this.ToColumn = to.PrimaryKey;
				}
			}
			if (tableColumn == null || tableColumn2 == null)
			{
				foreach (TableSchema.TableColumn tableColumn5 in from.Columns)
				{
					if (to.Columns.Contains(tableColumn5.ColumnName))
					{
						tableColumn2 = to.GetColumn(tableColumn5.ColumnName);
						tableColumn = tableColumn5;
						break;
					}
				}
			}
			if (tableColumn == null || tableColumn2 == null)
			{
				foreach (TableSchema.TableColumn tableColumn6 in to.Columns)
				{
					if (from.Columns.Contains(tableColumn6.ColumnName))
					{
						tableColumn = from.GetColumn(tableColumn6.ColumnName);
						tableColumn2 = tableColumn6;
						break;
					}
				}
			}
			if (tableColumn == null || tableColumn2 == null)
			{
				throw new SqlQueryException(string.Concat(new string[]
				{
					"Can't create a join for ",
					from.TableName,
					" to ",
					to.TableName,
					" - can't determine the columns to link on. Try specifying the columns (using their schema) or specifying the table/column pair"
				}));
			}
			this.FromColumn = tableColumn;
			this.ToColumn = tableColumn2;
			this._joinType = joinType;
		}

		/// <summary>
		/// Gets or sets the type.
		/// </summary>
		/// <value>The type.</value>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00019D90 File Offset: 0x00017F90
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00019D98 File Offset: 0x00017F98
		public Join.JoinType Type
		{
			get
			{
				return this._joinType;
			}
			set
			{
				this._joinType = value;
			}
		}

		/// <summary>
		/// Gets or sets from column.
		/// </summary>
		/// <value>From column.</value>
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00019DA1 File Offset: 0x00017FA1
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x00019DA9 File Offset: 0x00017FA9
		public TableSchema.TableColumn FromColumn
		{
			get
			{
				return this._fromColumn;
			}
			set
			{
				this._fromColumn = value;
			}
		}

		/// <summary>
		/// Gets or sets to column.
		/// </summary>
		/// <value>To column.</value>
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00019DB2 File Offset: 0x00017FB2
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x00019DBA File Offset: 0x00017FBA
		public TableSchema.TableColumn ToColumn
		{
			get
			{
				return this._toColumn;
			}
			set
			{
				this._toColumn = value;
			}
		}

		/// <summary>
		/// Gets the join type value.
		/// </summary>
		/// <param name="j">The j.</param>
		/// <returns></returns>
		// Token: 0x06000533 RID: 1331 RVA: 0x00019DC4 File Offset: 0x00017FC4
		public static string GetJoinTypeValue(Join.JoinType j)
		{
			string result = " INNER JOIN ";
			switch (j)
			{
			case Join.JoinType.Outer:
				result = " OUTER JOIN ";
				break;
			case Join.JoinType.LeftInner:
				result = " LEFT INNER JOIN ";
				break;
			case Join.JoinType.LeftOuter:
				result = " LEFT OUTER JOIN ";
				break;
			case Join.JoinType.RightInner:
				result = " RIGHT INNER JOIN ";
				break;
			case Join.JoinType.RightOuter:
				result = " RIGHT OUTER JOIN ";
				break;
			case Join.JoinType.Cross:
				result = " CROSS JOIN ";
				break;
			case Join.JoinType.NotEqual:
				result = " JOIN ";
				break;
			}
			return result;
		}

		// Token: 0x040002BE RID: 702
		private TableSchema.TableColumn _fromColumn;

		// Token: 0x040002BF RID: 703
		private Join.JoinType _joinType;

		// Token: 0x040002C0 RID: 704
		private TableSchema.TableColumn _toColumn;

		/// <summary>
		///
		/// </summary>
		// Token: 0x02000063 RID: 99
		public enum JoinType
		{
			/// <summary>
			///
			/// </summary>
			// Token: 0x040002C2 RID: 706
			Inner,
			/// <summary>
			///
			/// </summary>
			// Token: 0x040002C3 RID: 707
			Outer,
			/// <summary>
			///
			/// </summary>
			// Token: 0x040002C4 RID: 708
			LeftInner,
			/// <summary>
			///
			/// </summary>
			// Token: 0x040002C5 RID: 709
			LeftOuter,
			/// <summary>
			///
			/// </summary>
			// Token: 0x040002C6 RID: 710
			RightInner,
			/// <summary>
			///
			/// </summary>
			// Token: 0x040002C7 RID: 711
			RightOuter,
			/// <summary>
			///
			/// </summary>
			// Token: 0x040002C8 RID: 712
			Cross,
			/// <summary>
			///
			/// </summary>
			// Token: 0x040002C9 RID: 713
			NotEqual
		}
	}
}
