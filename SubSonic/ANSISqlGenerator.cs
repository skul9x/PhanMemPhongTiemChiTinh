using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using SubSonic.Sugar;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000008 RID: 8
	public class ANSISqlGenerator : ISqlGenerator
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.ANSISqlGenerator" /> class.
		/// </summary>
		/// <param name="q">The q.</param>
		// Token: 0x060000F0 RID: 240 RVA: 0x00006021 File Offset: 0x00004221
		public ANSISqlGenerator(SqlQuery q)
		{
			this.query = q;
		}

		/// <summary>
		/// Sets the insert query.
		/// </summary>
		/// <param name="q">The q.</param>
		// Token: 0x060000F1 RID: 241 RVA: 0x0000603B File Offset: 0x0000423B
		public void SetInsertQuery(Insert q)
		{
			this.insert = q;
		}

		/// <summary>
		/// Finds the column.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x060000F2 RID: 242 RVA: 0x00006044 File Offset: 0x00004244
		public TableSchema.TableColumn FindColumn(string columnName)
		{
			TableSchema.TableColumn tableColumn = null;
			foreach (TableSchema.Table table in this.query.FromTables)
			{
				foreach (TableSchema.TableColumn tableColumn2 in table.Columns)
				{
					if (Utility.IsMatch(tableColumn2.ColumnName, columnName) || Utility.IsMatch(tableColumn2.QualifiedName, columnName))
					{
						tableColumn = tableColumn2;
						break;
					}
				}
			}
			if (tableColumn == null)
			{
				foreach (Join join in this.query.Joins)
				{
					foreach (TableSchema.TableColumn tableColumn3 in join.FromColumn.Table.Columns)
					{
						if (Utility.IsMatch(tableColumn3.ColumnName, columnName) || Utility.IsMatch(tableColumn3.QualifiedName, columnName))
						{
							tableColumn = tableColumn3;
							break;
						}
					}
				}
			}
			return tableColumn;
		}

		/// <summary>
		/// Generates the group by.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000F3 RID: 243 RVA: 0x000061A8 File Offset: 0x000043A8
		public virtual string GenerateGroupBy()
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (Aggregate aggregate in this.query.Aggregates)
			{
				if (aggregate.AggregateType == AggregateFunction.GroupBy)
				{
					if (!flag)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(aggregate.ColumnName);
					flag = false;
				}
			}
			string result = string.Empty;
			if (stringBuilder.Length > 0)
			{
				result = " GROUP BY " + stringBuilder;
			}
			return result;
		}

		/// <summary>
		/// Generates the command line.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000F4 RID: 244 RVA: 0x00006248 File Offset: 0x00004448
		public virtual string GenerateCommandLine()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.query.SQLCommand);
			string value;
			if (this.query.Aggregates.Count > 0)
			{
				value = this.BuildAggregateCommands();
			}
			else
			{
				if (this.query.IsDistinct)
				{
					stringBuilder.Append("DISTINCT ");
				}
				stringBuilder.Append(this.query.TopSpec);
				stringBuilder.Append(this.query.DistinctSpec);
				if (this.query.SelectColumnList.Length == 0)
				{
					value = this.GenerateSelectColumnList();
				}
				else
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					bool flag = true;
					foreach (string text in this.query.SelectColumnList)
					{
						if (!flag)
						{
							stringBuilder2.Append(", ");
						}
						flag = false;
						TableSchema.TableColumn tableColumn = this.FindColumn(text);
						if (tableColumn != null)
						{
							stringBuilder2.Append(tableColumn.QualifiedName);
						}
						else
						{
							stringBuilder2.Append(text);
						}
					}
					value = stringBuilder2.ToString();
				}
			}
			stringBuilder.Append(value);
			if (this.query.Expressions.Count > 0)
			{
				foreach (string value2 in this.query.Expressions)
				{
					stringBuilder.Append(",");
					stringBuilder.Append(value2);
				}
			}
			stringBuilder.AppendLine();
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Generates the joins.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000F5 RID: 245 RVA: 0x000063D8 File Offset: 0x000045D8
		public virtual string GenerateJoins()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.query.Joins.Count > 0)
			{
				foreach (Join join in this.query.Joins)
				{
					string joinTypeValue = Join.GetJoinTypeValue(join.Type);
					string value = " = ";
					if (join.Type == Join.JoinType.NotEqual)
					{
						value = " <> ";
					}
					stringBuilder.Append(joinTypeValue);
					stringBuilder.Append(join.FromColumn.Table.QualifiedName);
					if (join.Type != Join.JoinType.Cross)
					{
						stringBuilder.Append(" ON ");
						stringBuilder.Append(join.ToColumn.QualifiedName);
						stringBuilder.Append(value);
						stringBuilder.Append(join.FromColumn.QualifiedName);
					}
					stringBuilder.AppendLine(string.Empty);
				}
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Generates from list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000F6 RID: 246 RVA: 0x000064E4 File Offset: 0x000046E4
		public virtual string GenerateFromList()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" FROM ");
			bool flag = true;
			foreach (TableSchema.Table table in this.query.FromTables)
			{
				if (!flag)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(table.QualifiedName);
				flag = false;
			}
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000657C File Offset: 0x0000477C
		private void BuildConstraintSQL(ref string constraintOperator, StringBuilder sb, bool isFirst, ref bool expressionIsOpen, Constraint c)
		{
			string text = string.Empty;
			bool flag = false;
			if (c.ConstructionFragment == c.ColumnName && c.ConstructionFragment != "##")
			{
				TableSchema.TableColumn tableColumn = this.FindColumn(c.ColumnName);
				if (c.Column != null && tableColumn != null)
				{
					text = c.Column.QualifiedName;
					flag = true;
					c.ParameterName = tableColumn.ParameterName + this.query.Constraints.IndexOf(c);
				}
				else if (tableColumn != null)
				{
					text = tableColumn.QualifiedName;
					c.DbType = tableColumn.DataType;
					flag = true;
					c.ParameterName = tableColumn.ParameterName + this.query.Constraints.IndexOf(c);
				}
			}
			if (!flag && c.ConstructionFragment != "##")
			{
				bool flag2 = false;
				string parameter = c.ConstructionFragment;
				if (c.ConstructionFragment.StartsWith("("))
				{
					parameter = c.ConstructionFragment.Replace("(", string.Empty);
					expressionIsOpen = true;
				}
				else if (c.IsAggregate || (c.ConstructionFragment.Contains("(") && c.ConstructionFragment.Contains(")")))
				{
					parameter = c.ConstructionFragment.Replace("(", string.Empty).Replace(")", string.Empty);
					flag2 = true;
				}
				TableSchema.TableColumn tableColumn2 = this.FindColumn(c.ColumnName);
				if (!flag2 && tableColumn2 != null)
				{
					if (c.ConstructionFragment.Contains(tableColumn2.QualifiedName))
					{
						text = c.ConstructionFragment;
					}
					else
					{
						text = Utility.FastReplace(c.ConstructionFragment, tableColumn2.ColumnName, tableColumn2.QualifiedName, StringComparison.InvariantCultureIgnoreCase);
					}
					c.ParameterName = tableColumn2.ParameterName + this.query.Constraints.IndexOf(c);
					c.DbType = tableColumn2.DataType;
				}
				else
				{
					c.ParameterName = Utility.PrefixParameter(parameter, this.query.Provider) + this.query.Constraints.IndexOf(c);
					text = c.ConstructionFragment;
				}
			}
			if (!isFirst)
			{
				constraintOperator = Enum.GetName(typeof(ConstraintType), c.Condition);
				constraintOperator = " " + constraintOperator.ToUpper() + " ";
			}
			if (c.Comparison != Comparison.OpenParentheses && c.Comparison != Comparison.CloseParentheses)
			{
				sb.Append(constraintOperator);
			}
			if (c.Comparison == Comparison.BetweenAnd)
			{
				sb.Append(text);
				sb.Append(" BETWEEN ");
				sb.Append(c.ParameterName + "_start");
				sb.Append(" AND ");
				sb.Append(c.ParameterName + "_end");
			}
			else if (c.Comparison == Comparison.In || c.Comparison == Comparison.NotIn)
			{
				sb.Append(text);
				if (c.Comparison == Comparison.In)
				{
					sb.Append(" IN ");
				}
				else
				{
					sb.Append(" NOT IN ");
				}
				sb.Append("(");
				if (c.InSelect != null)
				{
					string value = c.InSelect.BuildSqlStatement();
					sb.Append(value);
				}
				else
				{
					IEnumerator enumerator = c.InValues.GetEnumerator();
					StringBuilder stringBuilder = new StringBuilder();
					int num = 1;
					while (enumerator.MoveNext())
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							c.ParameterName,
							"In",
							num,
							","
						}));
						num++;
					}
					string text2 = stringBuilder.ToString();
					text2 = Strings.Chop(text2);
					sb.Append(text2);
				}
				sb.Append(")");
			}
			else if (c.Comparison == Comparison.OpenParentheses)
			{
				expressionIsOpen = true;
				sb.Append("(");
			}
			else if (c.Comparison == Comparison.CloseParentheses)
			{
				expressionIsOpen = false;
				sb.Append(")");
			}
			else
			{
				if (text.StartsWith("("))
				{
					expressionIsOpen = true;
				}
				if (c.ConstructionFragment != "##")
				{
					sb.Append(text);
					sb.Append(Constraint.GetComparisonOperator(c.Comparison));
					if (c.Comparison == Comparison.Is || c.Comparison == Comparison.IsNot)
					{
						if (c.ParameterValue == null || c.ParameterValue == DBNull.Value)
						{
							sb.Append("NULL");
						}
					}
					else
					{
						sb.Append(c.ParameterName);
					}
				}
			}
			sb.AppendLine(string.Empty);
		}

		/// <summary>
		/// Generates (Where) constraints.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000F8 RID: 248 RVA: 0x00006A70 File Offset: 0x00004C70
		public virtual string GenerateWhere()
		{
			string text = " WHERE ";
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			bool flag2 = false;
			List<Constraint> list = this.query.Constraints.FindAll((Constraint cs) => !cs.IsAggregate);
			foreach (Constraint c in list)
			{
				this.BuildConstraintSQL(ref text, stringBuilder, flag, ref flag2, c);
				flag = false;
			}
			string text2 = stringBuilder.ToString();
			if (flag2 & !text2.EndsWith(")"))
			{
				text2 += ")";
			}
			if (this.query.LogicalDeleteColumns.Count > 0)
			{
				flag = true;
				foreach (TableSchema.TableColumn tableColumn in this.query.LogicalDeleteColumns)
				{
					string arg = " WHERE ";
					if (this.query.Constraints.Count > 0 || !flag)
					{
						arg = " AND ";
					}
					flag = false;
					string str = string.Format("\r\n{0}({1} IS NULL OR {1} = 0)", arg, tableColumn.QualifiedName);
					text2 += str;
				}
			}
			return text2;
		}

		/// <summary>
		/// Generates (Having) constraints  
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000F9 RID: 249 RVA: 0x00006BDC File Offset: 0x00004DDC
		public virtual string GenerateHaving()
		{
			string text = " HAVING ";
			StringBuilder stringBuilder = new StringBuilder();
			bool isFirst = true;
			bool flag = false;
			List<Constraint> list = this.query.Constraints.FindAll((Constraint cs) => cs.IsAggregate);
			foreach (Constraint c in list)
			{
				this.BuildConstraintSQL(ref text, stringBuilder, isFirst, ref flag, c);
				isFirst = false;
			}
			string text2 = stringBuilder.ToString();
			if (flag & !text2.EndsWith(")"))
			{
				text2 += ")";
			}
			return text2;
		}

		/// <summary>
		/// Generates the order by.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000FA RID: 250 RVA: 0x00006CA0 File Offset: 0x00004EA0
		public virtual string GenerateOrderBy()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.query.OrderBys.Count > 0)
			{
				stringBuilder.Append(" ORDER BY ");
				bool flag = true;
				foreach (string value in this.query.OrderBys)
				{
					if (!flag)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(value);
					flag = false;
				}
				stringBuilder.AppendLine();
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Gets the select columns.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000FB RID: 251 RVA: 0x00006D40 File Offset: 0x00004F40
		public virtual List<string> GetSelectColumns()
		{
			List<string> list = new List<string>();
			if (this.query.SelectColumnList.Length == 0)
			{
				string text = this.GenerateSelectColumnList();
				string[] array = text.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string item in array)
				{
					list.Add(item);
				}
			}
			else
			{
				foreach (string item2 in this.query.SelectColumnList)
				{
					list.Add(item2);
				}
			}
			return list;
		}

		/// <summary>
		/// Gets the count select.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000FC RID: 252 RVA: 0x00006DD8 File Offset: 0x00004FD8
		public virtual string GetCountSelect()
		{
			string text = this.GetSelectColumns()[0];
			string result;
			if (this.query.Aggregates.Count > 0 || this.query.IsDistinct)
			{
				result = string.Format("SELECT COUNT(*) FROM ({0}) AS CountOfRecords", this.BuildSelectStatement());
			}
			else
			{
				result = this.query.SQLCommand + Aggregate.Count("*", "CountOfRecords") + this.GenerateFromList() + this.GenerateJoins() + this.GenerateWhere();
			}
			return result;
		}

		/// <summary>
		/// Gets the paging SQL wrapper.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000FD RID: 253 RVA: 0x00006E5D File Offset: 0x0000505D
		public virtual string GetPagingSqlWrapper()
		{
			return "\t\t\t\t\t\r\n\t\t\t\t\tDECLARE @Page int\r\n\t\t\t\t\tDECLARE @PageSize int\r\n\r\n\t\t\t\t\tSET @Page = {4}\r\n\t\t\t\t\tSET @PageSize = {5}\r\n\r\n\t\t\t\t\tSET NOCOUNT ON\r\n\r\n\t\t\t\t\t-- create a temp table to hold order ids\r\n\t\t\t\t\tDECLARE @TempTable TABLE (IndexId int identity, _keyID {6})\r\n\r\n\t\t\t\t\t-- insert the table ids and row numbers into the memory table\r\n\t\t\t\t\tINSERT INTO @TempTable\r\n\t\t\t\t\t(\r\n\t\t\t\t\t  _keyID\r\n\t\t\t\t\t)\r\n\t\t\t\t\tSELECT \r\n\t\t\t\t\t\t{0}\r\n\t\t\t\t\t    {1}\r\n                        {2}\r\n\t\t\t\t\t-- select only those rows belonging to the proper page\r\n\t\t\t\t\t    {3}\r\n\t\t\t\t\tINNER JOIN @TempTable t ON {0} = t._keyID\r\n\t\t\t\t\tWHERE t.IndexId BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)\r\n                    \r\n                    ";
		}

		/// <summary>
		/// Builds the paged select statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000FE RID: 254 RVA: 0x00006E64 File Offset: 0x00005064
		public virtual string BuildPagedSelectStatement()
		{
			string text = this.GetSelectColumns()[0];
			TableSchema.TableColumn tableColumn = this.FindColumn(text);
			string text2;
			if (tableColumn != null)
			{
				string str = string.Empty;
				if (Utility.IsString(tableColumn))
				{
					str = "(" + tableColumn.MaxLength + ")";
				}
				text2 = Enum.GetName(typeof(SqlDbType), Utility.GetSqlDBType(tableColumn.DataType));
				text2 += str;
			}
			else
			{
				text2 = Enum.GetName(typeof(SqlDbType), SqlDbType.Int);
			}
			string str2 = this.GenerateCommandLine();
			string text3 = this.GenerateFromList();
			string text4 = this.GenerateJoins();
			string text5 = this.GenerateWhere();
			string str3 = string.Empty;
			string str4 = text5.Replace("WHERE", "AND");
			string str5 = this.GenerateOrderBy();
			if (this.query.Aggregates.Count > 0)
			{
				text4 += this.GenerateGroupBy();
				str3 = this.GenerateHaving();
			}
			return string.Format("\t\t\t\t\t\r\n\t\t\t\t\tDECLARE @Page int\r\n\t\t\t\t\tDECLARE @PageSize int\r\n\r\n\t\t\t\t\tSET @Page = {4}\r\n\t\t\t\t\tSET @PageSize = {5}\r\n\r\n\t\t\t\t\tSET NOCOUNT ON\r\n\r\n\t\t\t\t\t-- create a temp table to hold order ids\r\n\t\t\t\t\tDECLARE @TempTable TABLE (IndexId int identity, _keyID {6})\r\n\r\n\t\t\t\t\t-- insert the table ids and row numbers into the memory table\r\n\t\t\t\t\tINSERT INTO @TempTable\r\n\t\t\t\t\t(\r\n\t\t\t\t\t  _keyID\r\n\t\t\t\t\t)\r\n\t\t\t\t\tSELECT \r\n\t\t\t\t\t\t{0}\r\n\t\t\t\t\t    {1}\r\n                        {2}\r\n\t\t\t\t\t-- select only those rows belonging to the proper page\r\n\t\t\t\t\t    {3}\r\n\t\t\t\t\tINNER JOIN @TempTable t ON {0} = t._keyID\r\n\t\t\t\t\tWHERE t.IndexId BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)\r\n                    \r\n                    ", new object[]
			{
				text,
				text3 + text4 + text5,
				str4 + str5 + str3,
				str2 + text3 + text4,
				this.query.CurrentPage,
				this.query.PageSize,
				text2
			});
		}

		/// <summary>
		/// Builds the select statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000FF RID: 255 RVA: 0x00006FD8 File Offset: 0x000051D8
		public virtual string BuildSelectStatement()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.query.PageSize > 0)
			{
				stringBuilder.Append(this.BuildPagedSelectStatement());
			}
			else
			{
				stringBuilder.Append(this.GenerateCommandLine());
				stringBuilder.Append(this.GenerateFromList());
				stringBuilder.Append(this.GenerateJoins());
				stringBuilder.Append(this.GenerateWhere());
				if (this.query.Aggregates.Count > 0)
				{
					stringBuilder.Append(this.GenerateGroupBy());
					stringBuilder.Append(Environment.NewLine);
					stringBuilder.Append(this.GenerateHaving());
				}
				stringBuilder.Append(this.GenerateOrderBy());
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Builds the update statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000100 RID: 256 RVA: 0x00007088 File Offset: 0x00005288
		public virtual string BuildUpdateStatement()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Update update = (Update)this.query;
			stringBuilder.Append("UPDATE ");
			stringBuilder.Append(update.FromTables[0].QualifiedName);
			for (int i = 0; i < update.SetStatements.Count; i++)
			{
				if (i == 0)
				{
					stringBuilder.Append(" SET ");
				}
				if (!string.IsNullOrEmpty(update.ProviderName))
				{
					stringBuilder.Append(DataService.GetInstance(update.ProviderName).DelimitDbName(update.SetStatements[i].ColumnName));
				}
				else
				{
					stringBuilder.Append(update.SetStatements[i].ColumnName);
				}
				stringBuilder.Append("=");
				if (!update.SetStatements[i].IsExpression)
				{
					stringBuilder.Append(update.SetStatements[i].ParameterName);
				}
				else
				{
					stringBuilder.Append(update.SetStatements[i].Value.ToString());
				}
				if (i + 1 < update.SetStatements.Count)
				{
					stringBuilder.AppendLine(",");
				}
				else
				{
					stringBuilder.AppendLine();
				}
			}
			stringBuilder.Append(this.GenerateWhere());
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Builds the insert statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000101 RID: 257 RVA: 0x000071D4 File Offset: 0x000053D4
		public string BuildInsertStatement()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Insert insert = this.insert;
			stringBuilder.Append("INSERT INTO ");
			stringBuilder.Append(insert.Table.QualifiedName);
			stringBuilder.Append("(");
			stringBuilder.Append(insert.SelectColumns);
			stringBuilder.AppendLine(")");
			if (insert.Inserts.Count > 0)
			{
				stringBuilder.Append(" VALUES (");
				bool flag = true;
				foreach (InsertSetting insertSetting in insert.Inserts)
				{
					if (!flag)
					{
						stringBuilder.Append(",");
					}
					if (!insertSetting.IsExpression)
					{
						stringBuilder.Append(insertSetting.ParameterName);
					}
					else
					{
						stringBuilder.Append(insertSetting.Value);
					}
					flag = false;
				}
				stringBuilder.AppendLine(")");
			}
			else
			{
				if (insert.SelectValues == null)
				{
					throw new SqlQueryException("Need to specify Values or a Select query to insert - can't go on!");
				}
				string value = insert.SelectValues.BuildSqlStatement();
				stringBuilder.AppendLine(value);
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Builds the delete statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000102 RID: 258 RVA: 0x00007304 File Offset: 0x00005504
		public string BuildDeleteStatement()
		{
			StringBuilder stringBuilder = new StringBuilder();
			TableSchema.Table table = this.query.FromTables[0];
			if (table.Columns.Contains("Deleted") && this.query.GetType().Name != "Destroy")
			{
				TableSchema.TableColumn column = table.GetColumn("deleted");
				stringBuilder.Append("UPDATE ");
				stringBuilder.Append(table.QualifiedName);
				stringBuilder.Append(" SET ");
				stringBuilder.Append(column.QualifiedName);
				stringBuilder.Append(" = 1");
			}
			else
			{
				stringBuilder.Append("DELETE FROM ");
				stringBuilder.Append(this.query.FromTables[0].QualifiedName);
			}
			stringBuilder.Append(this.GenerateWhere());
			return stringBuilder.ToString();
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000073E0 File Offset: 0x000055E0
		public virtual string BuildForeignKeyStatement(TableSchema.TableColumn oneTable, TableSchema.TableColumn manyTable)
		{
			if (oneTable == null)
			{
				throw new InvalidOperationException("From column cannot be null");
			}
			if (manyTable == null)
			{
				throw new InvalidOperationException("To column cannot be null");
			}
			string text = string.Format("fk_{0}_{1}_{2}", oneTable.Table.Name, oneTable.ColumnName, manyTable.ColumnName);
			return string.Format("ALTER TABLE {0} ADD CONSTRAINT {1} FOREIGN KEY({2}) REFERENCES {3}({4})", new object[]
			{
				manyTable.Table.QualifiedName,
				text,
				manyTable.ColumnName,
				oneTable.Table.QualifiedName,
				oneTable.ColumnName
			});
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00007474 File Offset: 0x00005674
		public virtual string BuildForeignKeyDropStatement(TableSchema.TableColumn oneTable, TableSchema.TableColumn manyTable)
		{
			if (oneTable == null)
			{
				throw new InvalidOperationException("From column cannot be null");
			}
			if (manyTable == null)
			{
				throw new InvalidOperationException("To column cannot be null");
			}
			string arg = string.Format("fk_{0}_{1}_{2}", oneTable.Table.Name, oneTable.ColumnName, manyTable.ColumnName);
			return string.Format("ALTER TABLE {0} DROP CONSTRAINT {1}", manyTable.Table.QualifiedName, arg);
		}

		/// <summary>
		/// Builds a CREATE TABLE statement.
		/// </summary>
		/// <param name="table"></param>
		/// <returns></returns>
		// Token: 0x06000105 RID: 261 RVA: 0x000074D8 File Offset: 0x000056D8
		public virtual string BuildCreateTableStatement(TableSchema.Table table)
		{
			string arg = this.GenerateColumns(table);
			return string.Format("CREATE TABLE {0} ({1} \r\n)", table.QualifiedName, arg);
		}

		/// <summary>
		/// Builds a DROP TABLE statement.
		/// </summary>
		/// <param name="table"></param>
		/// <returns></returns>
		// Token: 0x06000106 RID: 262 RVA: 0x000074FE File Offset: 0x000056FE
		public virtual string BuildDropTableStatement(TableSchema.Table table)
		{
			return string.Format("DROP TABLE {0}", table.QualifiedName);
		}

		/// <summary>
		/// Adds the column.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <param name="column">The column.</param>
		// Token: 0x06000107 RID: 263 RVA: 0x00007510 File Offset: 0x00005710
		public virtual string BuildAddColumnStatement(TableSchema.Table table, TableSchema.TableColumn column)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("ALTER TABLE {0} ADD {1}{2}", table.QualifiedName, column.DelimitedName, this.GenerateColumnAttributes(column));
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Alters the column.
		/// </summary>
		/// <param name="column">The column.</param>
		// Token: 0x06000108 RID: 264 RVA: 0x00007548 File Offset: 0x00005748
		public virtual string BuildAlterColumnStatement(TableSchema.TableColumn column)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("ALTER TABLE {0} ALTER COLUMN {1}{2}", column.Table.QualifiedName, column.DelimitedName, this.GenerateColumnAttributes(column));
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Removes the column.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <param name="column">The column.</param>
		/// <returns></returns>
		// Token: 0x06000109 RID: 265 RVA: 0x00007588 File Offset: 0x00005788
		public virtual string BuildDropColumnStatement(TableSchema.Table table, TableSchema.TableColumn column)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(column.DefaultSetting))
			{
				stringBuilder.AppendFormat("ALTER TABLE {0} DROP CONSTRAINT DF_{0}_{1}", table.Name, column.ColumnName);
				stringBuilder.Append(";\r\n");
			}
			stringBuilder.AppendFormat("ALTER TABLE {0} DROP COLUMN {1}", table.QualifiedName, column.DelimitedName);
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Gets the type of the native.
		/// </summary>
		/// <param name="dbType">Type of the db.</param>
		/// <returns></returns>
		// Token: 0x0600010A RID: 266 RVA: 0x000075EC File Offset: 0x000057EC
		protected virtual string GetNativeType(DbType dbType)
		{
			switch (dbType)
			{
			case DbType.AnsiString:
			case DbType.Object:
				return "varchar";
			case DbType.Binary:
			case DbType.Byte:
			case DbType.SByte:
				return "tinyint";
			case DbType.Boolean:
				return "bit";
			case DbType.Currency:
				return "money";
			case DbType.Date:
			case DbType.DateTime:
			case DbType.Time:
				return "datetime";
			case DbType.Decimal:
				return "decimal";
			case DbType.Double:
				return "float";
			case DbType.Guid:
				return "uniqueidentifier";
			case DbType.Int16:
			case DbType.Int32:
			case DbType.UInt16:
			case DbType.UInt32:
				return "int";
			case DbType.Int64:
			case DbType.UInt64:
				return "bigint";
			case DbType.Single:
				return "real";
			case DbType.String:
				return "nvarchar";
			case DbType.VarNumeric:
				return "numeric";
			case DbType.AnsiStringFixedLength:
				return "char";
			case DbType.StringFixedLength:
				return "nchar";
			case DbType.Xml:
				return "xml";
			}
			return "nvarchar";
		}

		/// <summary>
		/// Generates SQL for all the columns in table
		/// </summary>
		/// <param name="tableSchema">The table schema.</param>
		/// <returns>
		/// SQL fragment representing the supplied columns.
		/// </returns>
		// Token: 0x0600010B RID: 267 RVA: 0x000076D0 File Offset: 0x000058D0
		protected virtual string GenerateColumns(TableSchema.Table tableSchema)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (TableSchema.TableColumn tableColumn in tableSchema.Columns)
			{
				stringBuilder.AppendFormat("\r\n  {0}{1},", tableSchema.Provider.DelimitDbName(tableColumn.ColumnName), this.GenerateColumnAttributes(tableColumn));
			}
			string sourceString = stringBuilder.ToString();
			return Strings.Chop(sourceString, ",");
		}

		/// <summary>
		/// Sets the column attributes.
		/// </summary>
		/// <param name="column">The column.</param>
		/// <returns></returns>
		// Token: 0x0600010C RID: 268 RVA: 0x00007758 File Offset: 0x00005958
		protected virtual string GenerateColumnAttributes(TableSchema.TableColumn column)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (column.DataType == DbType.String && column.MaxLength >= 4000)
			{
				stringBuilder.Append(" nvarchar(MAX)");
			}
			else
			{
				stringBuilder.Append(" " + this.GetNativeType(column.DataType));
			}
			if (column.IsPrimaryKey)
			{
				if (column.MaxLength > 0)
				{
					stringBuilder.AppendFormat("({0}) ", column.MaxLength.ToString());
				}
				stringBuilder.Append(" NOT NULL PRIMARY KEY");
				if (column.IsNumeric)
				{
					stringBuilder.Append(" IDENTITY(1,1)");
				}
			}
			else
			{
				if (column.DataType == DbType.Decimal)
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"(",
						column.NumberPrecision,
						",",
						column.NumberScale,
						")"
					}));
				}
				else if (column.MaxLength > 0 && column.MaxLength < 8000)
				{
					stringBuilder.Append("(" + column.MaxLength + ")");
				}
				if (!column.IsNullable)
				{
					stringBuilder.Append(" NOT NULL");
				}
				else
				{
					stringBuilder.Append(" NULL");
				}
				if (!string.IsNullOrEmpty(column.DefaultSetting))
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						" CONSTRAINT DF_",
						column.Table.Name,
						"_",
						column.ColumnName,
						" DEFAULT (",
						column.DefaultSetting,
						")"
					}));
				}
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Qualifies the name of the table.
		/// </summary>
		/// <param name="tableSchema">The table schema.</param>
		/// <returns></returns>
		// Token: 0x0600010D RID: 269 RVA: 0x00007913 File Offset: 0x00005B13
		public virtual string QualifyTableName(TableSchema.Table tableSchema)
		{
			return tableSchema.QualifiedName;
		}

		/// <summary>
		/// Gets the qualified select.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <returns></returns>
		// Token: 0x0600010E RID: 270 RVA: 0x0000791C File Offset: 0x00005B1C
		public string GetQualifiedSelect(TableSchema.Table table)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (TableSchema.TableColumn tableColumn in table.Columns)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(tableColumn.QualifiedName);
				flag = false;
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Generates the select column list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600010F RID: 271 RVA: 0x00007998 File Offset: 0x00005B98
		public virtual string GenerateSelectColumnList()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (TableSchema.Table table in this.query.FromTables)
			{
				string qualifiedSelect = this.GetQualifiedSelect(table);
				stringBuilder.AppendLine(qualifiedSelect);
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Builds the aggregate commands.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000110 RID: 272 RVA: 0x00007A08 File Offset: 0x00005C08
		protected virtual string BuildAggregateCommands()
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (Aggregate aggregate in this.query.Aggregates)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(this.GenerateAggregateSelect(aggregate));
				flag = false;
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Generates the 'SELECT' part of an <see cref="T:SubSonic.Aggregate" />
		/// </summary>
		/// <param name="aggregate">The aggregate to include in the SELECT clause</param>
		/// <returns>The portion of the SELECT clause represented by this <see cref="T:SubSonic.Aggregate" /></returns>
		/// <remarks>
		/// The ToString() logic moved from <see cref="M:SubSonic.Aggregate.ToString" />, rather than
		/// including it in the Aggregate class itself...
		/// </remarks>
		// Token: 0x06000111 RID: 273 RVA: 0x00007A88 File Offset: 0x00005C88
		protected virtual string GenerateAggregateSelect(Aggregate aggregate)
		{
			bool flag = !string.IsNullOrEmpty(aggregate.Alias);
			if (aggregate.AggregateType == AggregateFunction.GroupBy && flag)
			{
				return string.Format("{0} AS '{1}'", aggregate.ColumnName, aggregate.Alias);
			}
			if (aggregate.AggregateType == AggregateFunction.GroupBy)
			{
				return aggregate.ColumnName;
			}
			if (flag)
			{
				return string.Format("{0}({1}) AS '{2}'", Aggregate.GetFunctionType(aggregate).ToUpperInvariant(), aggregate.ColumnName, aggregate.Alias);
			}
			return string.Format("{0}({1})", Aggregate.GetFunctionType(aggregate).ToUpperInvariant(), aggregate.ColumnName);
		}

		// Token: 0x04000049 RID: 73
		protected const string ADD_COLUMN = "ALTER TABLE {0} ADD {1}{2}";

		// Token: 0x0400004A RID: 74
		protected const string ALTER_COLUMN = "ALTER TABLE {0} ALTER COLUMN {1}{2}";

		// Token: 0x0400004B RID: 75
		protected const string CREATE_TABLE = "CREATE TABLE {0} ({1} \r\n)";

		// Token: 0x0400004C RID: 76
		protected const string DROP_COLUMN = "ALTER TABLE {0} DROP COLUMN {1}";

		// Token: 0x0400004D RID: 77
		protected const string DROP_TABLE = "DROP TABLE {0}";

		// Token: 0x0400004E RID: 78
		private const string PAGING_SQL = "\t\t\t\t\t\r\n\t\t\t\t\tDECLARE @Page int\r\n\t\t\t\t\tDECLARE @PageSize int\r\n\r\n\t\t\t\t\tSET @Page = {4}\r\n\t\t\t\t\tSET @PageSize = {5}\r\n\r\n\t\t\t\t\tSET NOCOUNT ON\r\n\r\n\t\t\t\t\t-- create a temp table to hold order ids\r\n\t\t\t\t\tDECLARE @TempTable TABLE (IndexId int identity, _keyID {6})\r\n\r\n\t\t\t\t\t-- insert the table ids and row numbers into the memory table\r\n\t\t\t\t\tINSERT INTO @TempTable\r\n\t\t\t\t\t(\r\n\t\t\t\t\t  _keyID\r\n\t\t\t\t\t)\r\n\t\t\t\t\tSELECT \r\n\t\t\t\t\t\t{0}\r\n\t\t\t\t\t    {1}\r\n                        {2}\r\n\t\t\t\t\t-- select only those rows belonging to the proper page\r\n\t\t\t\t\t    {3}\r\n\t\t\t\t\tINNER JOIN @TempTable t ON {0} = t._keyID\r\n\t\t\t\t\tWHERE t.IndexId BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)\r\n                    \r\n                    ";

		// Token: 0x0400004F RID: 79
		internal Insert insert;

		// Token: 0x04000050 RID: 80
		protected SqlQuery query;

		// Token: 0x04000051 RID: 81
		private List<string> createdKeys = new List<string>();
	}
}
