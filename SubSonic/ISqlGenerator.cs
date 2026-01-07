using System;
using System.Collections.Generic;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000002 RID: 2
	public interface ISqlGenerator
	{
		/// <summary>
		/// Generates the command line.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000001 RID: 1
		string GenerateCommandLine();

		/// <summary>
		/// Generates the constraints.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000002 RID: 2
		string GenerateWhere();

		/// <summary>
		/// Generates from list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000003 RID: 3
		string GenerateFromList();

		/// <summary>
		/// Generates the order by.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000004 RID: 4
		string GenerateOrderBy();

		/// <summary>
		/// Generates the group by.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000005 RID: 5
		string GenerateGroupBy();

		/// <summary>
		/// Generates the joins.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000006 RID: 6
		string GenerateJoins();

		/// <summary>
		/// Gets the paging SQL wrapper.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000007 RID: 7
		string GetPagingSqlWrapper();

		/// <summary>
		/// Gets the select columns.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000008 RID: 8
		List<string> GetSelectColumns();

		/// <summary>
		/// Finds the column.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000009 RID: 9
		TableSchema.TableColumn FindColumn(string columnName);

		/// <summary>
		/// Builds the select statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600000A RID: 10
		string BuildSelectStatement();

		/// <summary>
		/// Builds a foreignkey statement
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600000B RID: 11
		string BuildForeignKeyStatement(TableSchema.TableColumn from, TableSchema.TableColumn to);

		/// <summary>
		/// Builds a foreignkey statement
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600000C RID: 12
		string BuildForeignKeyDropStatement(TableSchema.TableColumn from, TableSchema.TableColumn to);

		/// <summary>
		/// Builds the paged select statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600000D RID: 13
		string BuildPagedSelectStatement();

		/// <summary>
		/// Builds the update statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600000E RID: 14
		string BuildUpdateStatement();

		/// <summary>
		/// Builds the insert statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600000F RID: 15
		string BuildInsertStatement();

		/// <summary>
		/// Builds the delete statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000010 RID: 16
		string BuildDeleteStatement();

		/// <summary>
		/// Builds the create table statement.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <returns></returns>
		// Token: 0x06000011 RID: 17
		string BuildCreateTableStatement(TableSchema.Table table);

		/// <summary>
		/// Builds the drop table statement.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <returns></returns>
		// Token: 0x06000012 RID: 18
		string BuildDropTableStatement(TableSchema.Table table);

		/// <summary>
		/// Builds the add column statement.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <param name="column">The column.</param>
		/// <returns></returns>
		// Token: 0x06000013 RID: 19
		string BuildAddColumnStatement(TableSchema.Table table, TableSchema.TableColumn column);

		/// <summary>
		/// Builds the alter column statement.
		/// </summary>
		/// <param name="column">The column.</param>
		/// <returns></returns>
		// Token: 0x06000014 RID: 20
		string BuildAlterColumnStatement(TableSchema.TableColumn column);

		/// <summary>
		/// Builds the drop column statement.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <param name="column">The column.</param>
		/// <returns></returns>
		// Token: 0x06000015 RID: 21
		string BuildDropColumnStatement(TableSchema.Table table, TableSchema.TableColumn column);

		/// <summary>
		/// Sets the insert query.
		/// </summary>
		/// <param name="q">The q.</param>
		// Token: 0x06000016 RID: 22
		void SetInsertQuery(Insert q);

		/// <summary>
		/// Gets the count select.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000017 RID: 23
		string GetCountSelect();
	}
}
