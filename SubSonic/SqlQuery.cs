using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;
using System.Transactions;
using System.Xml;
using SubSonic.Parser;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x0200000A RID: 10
	public class SqlQuery
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.SqlQuery" /> class.
		/// </summary>
		// Token: 0x06000115 RID: 277 RVA: 0x00007B20 File Offset: 0x00005D20
		public SqlQuery() : this(DataService.Provider)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.SqlQuery" /> class.
		/// </summary>
		/// <param name="provider">The provider.</param>
		// Token: 0x06000116 RID: 278 RVA: 0x00007B30 File Offset: 0x00005D30
		public SqlQuery(DataProvider provider)
		{
			this.Provider = provider;
		}

		/// <summary>
		/// Validates the query.
		/// </summary>
		// Token: 0x06000117 RID: 279 RVA: 0x00007BEA File Offset: 0x00005DEA
		public virtual void ValidateQuery()
		{
			if (this.FromTables.Count == 0)
			{
				throw new SqlQueryException("Need to have at least one From table specified");
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00007C04 File Offset: 0x00005E04
		public bool HasWhere
		{
			get
			{
				foreach (Constraint constraint in this.Constraints)
				{
					if (constraint.Condition == ConstraintType.Where)
					{
						return true;
					}
				}
				return false;
			}
		}

		/// <summary>
		/// Wheres the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000119 RID: 281 RVA: 0x00007C60 File Offset: 0x00005E60
		public Constraint Where(string columnName)
		{
			return new Constraint(ConstraintType.Where, columnName, this);
		}

		/// <summary>
		/// Wheres the specified column.
		/// </summary>
		/// <param name="column">The column.</param>
		/// <returns></returns>
		// Token: 0x0600011A RID: 282 RVA: 0x00007C6C File Offset: 0x00005E6C
		public Constraint Where(TableSchema.TableColumn column)
		{
			return new Constraint(ConstraintType.Where, column.ColumnName, column.QualifiedName, column.ColumnName, this)
			{
				TableName = column.Table.TableName,
				DbType = column.DataType,
				Column = column
			};
		}

		/// <summary>
		/// Wheres the specified agg.
		/// </summary>
		/// <param name="aggregate">The aggregate.</param>
		/// <returns></returns>
		// Token: 0x0600011B RID: 283 RVA: 0x00007CB8 File Offset: 0x00005EB8
		public Constraint Where(Aggregate aggregate)
		{
			return new Constraint(ConstraintType.Where, aggregate.ColumnName, aggregate.ColumnName, aggregate.WithoutAlias(), this)
			{
				IsAggregate = true
			};
		}

		/// <summary>
		/// Wheres the expression.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x0600011C RID: 284 RVA: 0x00007CE7 File Offset: 0x00005EE7
		public Constraint WhereExpression(string columnName)
		{
			this.OpenParenCount++;
			return new Constraint(ConstraintType.Where, columnName, columnName, "(" + columnName, this);
		}

		/// <summary>
		/// Ors the expression.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x0600011D RID: 285 RVA: 0x00007D0C File Offset: 0x00005F0C
		public Constraint OrExpression(string columnName)
		{
			if (this.Constraints.Count > 0 && this.ClosedParenCount < this.OpenParenCount)
			{
				Constraint constraint = this.Constraints[this.Constraints.Count - 1];
				if (constraint.Comparison != Comparison.CloseParentheses)
				{
					this.CloseExpression();
				}
			}
			this.OpenParenCount++;
			return new Constraint(ConstraintType.Or, columnName, columnName, "(" + columnName, this);
		}

		/// <summary>
		/// Ors the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x0600011E RID: 286 RVA: 0x00007D81 File Offset: 0x00005F81
		public Constraint Or(string columnName)
		{
			return new Constraint(ConstraintType.Or, columnName, this);
		}

		/// <summary>
		/// Ors the specified column.
		/// </summary>
		/// <param name="column">The column.</param>
		/// <returns></returns>
		// Token: 0x0600011F RID: 287 RVA: 0x00007D8C File Offset: 0x00005F8C
		public Constraint Or(TableSchema.TableColumn column)
		{
			return new Constraint(ConstraintType.Or, column.ColumnName, column.QualifiedName, column.ColumnName, this)
			{
				TableName = column.Table.TableName,
				DbType = column.DataType,
				Column = column
			};
		}

		/// <summary>
		/// Ors the specified agg.
		/// </summary>
		/// <param name="aggregate">The aggregate.</param>
		/// <returns></returns>
		// Token: 0x06000120 RID: 288 RVA: 0x00007DD8 File Offset: 0x00005FD8
		public Constraint Or(Aggregate aggregate)
		{
			return new Constraint(ConstraintType.Or, aggregate.ColumnName, aggregate.ColumnName, aggregate.WithoutAlias(), this)
			{
				IsAggregate = true
			};
		}

		/// <summary>
		/// Ands the expression.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000121 RID: 289 RVA: 0x00007E08 File Offset: 0x00006008
		public Constraint AndExpression(string columnName)
		{
			if (this.Constraints.Count > 0 && this.ClosedParenCount < this.OpenParenCount)
			{
				Constraint constraint = this.Constraints[this.Constraints.Count - 1];
				if (constraint.Comparison != Comparison.CloseParentheses)
				{
					this.CloseExpression();
				}
			}
			this.OpenParenCount++;
			return new Constraint(ConstraintType.And, columnName, columnName, "(" + columnName, this);
		}

		/// <summary>
		/// Ands the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000122 RID: 290 RVA: 0x00007E7D File Offset: 0x0000607D
		public Constraint And(string columnName)
		{
			return new Constraint(ConstraintType.And, columnName, this);
		}

		/// <summary>
		/// Ands the specified column.
		/// </summary>
		/// <param name="column">The column.</param>
		/// <returns></returns>
		// Token: 0x06000123 RID: 291 RVA: 0x00007E88 File Offset: 0x00006088
		public Constraint And(TableSchema.TableColumn column)
		{
			return new Constraint(ConstraintType.And, column.ColumnName, column.QualifiedName, column.ColumnName, this)
			{
				TableName = column.Table.Name,
				DbType = column.DataType,
				Column = column
			};
		}

		/// <summary>
		/// Ands the specified agg.
		/// </summary>
		/// <param name="aggregate">The aggregate.</param>
		/// <returns></returns>
		// Token: 0x06000124 RID: 292 RVA: 0x00007ED4 File Offset: 0x000060D4
		public Constraint And(Aggregate aggregate)
		{
			return new Constraint(ConstraintType.And, aggregate.ColumnName, aggregate.ColumnName, aggregate.WithoutAlias(), this)
			{
				IsAggregate = true
			};
		}

		/// <summary>
		/// Opens the expression.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000125 RID: 293 RVA: 0x00007F04 File Offset: 0x00006104
		public SqlQuery OpenExpression()
		{
			Constraint constraint = new Constraint(ConstraintType.Where, "##", "##", "##", this);
			constraint.Comparison = Comparison.OpenParentheses;
			this.Constraints.Add(constraint);
			this.OpenParenCount++;
			return this;
		}

		/// <summary>
		/// Closes the expression.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000126 RID: 294 RVA: 0x00007F4C File Offset: 0x0000614C
		public SqlQuery CloseExpression()
		{
			Constraint constraint = new Constraint(ConstraintType.Where, "##", "##", "##", this);
			constraint.Comparison = Comparison.CloseParentheses;
			this.Constraints.Add(constraint);
			this.ClosedParenCount++;
			return this;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00007F94 File Offset: 0x00006194
		internal static SqlQueryException GenerateException(Exception fromException)
		{
			string message = fromException.Message;
			if (fromException.Message.ToLower().Contains("user instance"))
			{
				message = "You're trying to connect to a database in your App_Data directory, and your SQL Server installation does not support User Instances.";
			}
			else if (fromException.Message.Contains("use correlation names"))
			{
				message = "The joins on your query are not ordered properly - make sure you're not repeating a table in the first (or 'from') position on a join that's also specified in FROM. Also - a JOIN can't have two of the same table in the 'from' first position. Check the SQL output to see how to order this properly";
			}
			return new SqlQueryException(message, fromException);
		}

		/// <summary>
		/// Returns the currently set SQL statement for this query object
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000128 RID: 296 RVA: 0x00007FE6 File Offset: 0x000061E6
		public override string ToString()
		{
			return this.BuildSqlStatement();
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00007FEE File Offset: 0x000061EE
		internal ISqlGenerator GetGenerator()
		{
			if (this.Provider == null)
			{
				this.Provider = DataService.Providers[this.ProviderName];
			}
			return DataService.GetGenerator(this.provider, this);
		}

		/// <summary>
		/// Builds the SQL statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600012A RID: 298 RVA: 0x0000801C File Offset: 0x0000621C
		public virtual string BuildSqlStatement()
		{
			this.ValidateQuery();
			ISqlGenerator generator = this.GetGenerator();
			string result;
			switch (this.QueryCommandType)
			{
			case SqlQuery.QueryType.Update:
				result = generator.BuildUpdateStatement();
				break;
			case SqlQuery.QueryType.Insert:
				result = generator.BuildInsertStatement();
				break;
			case SqlQuery.QueryType.Delete:
				result = generator.BuildDeleteStatement();
				break;
			default:
				result = ((this.PageSize > 0) ? generator.BuildPagedSelectStatement() : generator.BuildSelectStatement());
				break;
			}
			return result;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00008088 File Offset: 0x00006288
		internal static void SetConstraintParams(SqlQuery qry, QueryCommand cmd)
		{
			foreach (Constraint constraint in qry.Constraints)
			{
				if (constraint.Comparison == Comparison.BetweenAnd)
				{
					cmd.Parameters.Add(constraint.ParameterName + "_start", constraint.StartValue, constraint.DbType);
					cmd.Parameters.Add(string.Concat(new string[]
					{
						constraint.ParameterName + "_end"
					}), constraint.EndValue, constraint.DbType);
				}
				else if (constraint.Comparison == Comparison.In || constraint.Comparison == Comparison.NotIn)
				{
					if (constraint.InSelect != null)
					{
						SqlQuery.SetConstraintParams(constraint.InSelect, cmd);
					}
					else
					{
						int num = 1;
						foreach (object value in constraint.InValues)
						{
							cmd.Parameters.Add(constraint.ParameterName + "In" + num, value, constraint.DbType);
							num++;
						}
					}
				}
				else if ((constraint.Comparison != Comparison.Is && constraint.Comparison != Comparison.IsNot) || constraint.ParameterValue != DBNull.Value)
				{
					cmd.Parameters.Add(constraint.ParameterName, constraint.ParameterValue, constraint.DbType);
				}
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000820C File Offset: 0x0000640C
		internal void SetConstraintParams(QueryCommand cmd)
		{
			SqlQuery.SetConstraintParams(this, cmd);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00008218 File Offset: 0x00006418
		internal QueryCommand BuildCommand()
		{
			QueryCommand queryCommand = new QueryCommand(this.BuildSqlStatement(), this.provider.Name);
			this.SetConstraintParams(queryCommand);
			return queryCommand;
		}

		/// <summary>
		/// Froms the specified TBL.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x0600012E RID: 302 RVA: 0x00008244 File Offset: 0x00006444
		public SqlQuery From(string tableName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, this.ProviderName);
			if (schema != null)
			{
				this.FromTables.Add(schema);
			}
			return this;
		}

		/// <summary>
		/// Froms the specified table schema.
		/// </summary>
		/// <param name="tableSchema">The table schema.</param>
		/// <returns></returns>
		// Token: 0x0600012F RID: 303 RVA: 0x0000826E File Offset: 0x0000646E
		public SqlQuery From(TableSchema.Table tableSchema)
		{
			this.FromTables.Add(tableSchema);
			this.Provider = tableSchema.Provider;
			return this;
		}

		/// <summary>
		/// Froms this instance.
		/// </summary>
		/// <typeparam name="TSchema">The type of the schema.</typeparam>
		/// <returns></returns>
		// Token: 0x06000130 RID: 304 RVA: 0x0000828C File Offset: 0x0000648C
		public SqlQuery From<TSchema>() where TSchema : RecordBase<TSchema>, new()
		{
			TSchema tschema = Activator.CreateInstance<TSchema>();
			TableSchema.Table schema = tschema.GetSchema();
			this.FromTables.Add(schema);
			return this;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000082BC File Offset: 0x000064BC
		private void CreateJoin(TableSchema.Table from, Join.JoinType type)
		{
			if (this.FromTables.Count == 0)
			{
				throw new InvalidOperationException("You must specify at least one FROM table so we know what to join on - use From()");
			}
			TableSchema.Table to = this.FromTables[0];
			Join item = new Join(from, to, type);
			this.Joins.Add(item);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00008304 File Offset: 0x00006504
		private void CreateJoin(TableSchema.TableColumn fromColumn, TableSchema.TableColumn toColumn, Join.JoinType type)
		{
			Join item = new Join(fromColumn, toColumn, type);
			this.Joins.Add(item);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00008328 File Offset: 0x00006528
		private void CreateJoin(string fromTable, string fromColumn, string toTable, string toColumn, Join.JoinType type)
		{
			TableSchema.Table schema = DataService.GetSchema(fromTable, this.provider.Name);
			TableSchema.Table schema2 = DataService.GetSchema(toTable, this.provider.Name);
			TableSchema.TableColumn column = schema.GetColumn(fromColumn);
			TableSchema.TableColumn column2 = schema2.GetColumn(toColumn);
			Join item = new Join(column, column2, type);
			this.Joins.Add(item);
		}

		/// <summary>
		/// Inners the join.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x06000134 RID: 308 RVA: 0x00008384 File Offset: 0x00006584
		public SqlQuery InnerJoin<T>() where T : RecordBase<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			this.CreateJoin(t.GetSchema(), Join.JoinType.Inner);
			return this;
		}

		/// <summary>
		/// Inners the join.
		/// </summary>
		/// <param name="from">From.</param>
		/// <returns></returns>
		// Token: 0x06000135 RID: 309 RVA: 0x000083AC File Offset: 0x000065AC
		public SqlQuery InnerJoin(TableSchema.Table from)
		{
			this.CreateJoin(from, Join.JoinType.Inner);
			return this;
		}

		/// <summary>
		/// Inners the join.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x06000136 RID: 310 RVA: 0x000083B8 File Offset: 0x000065B8
		public SqlQuery InnerJoin(string tableName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, this.provider.Name);
			return this.InnerJoin(schema);
		}

		/// <summary>
		/// Inners the join.
		/// </summary>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x06000137 RID: 311 RVA: 0x000083DE File Offset: 0x000065DE
		public SqlQuery InnerJoin(TableSchema.TableColumn fromColumn, TableSchema.TableColumn toColumn)
		{
			this.CreateJoin(fromColumn, toColumn, Join.JoinType.Inner);
			return this;
		}

		/// <summary>
		/// Inners the join.
		/// </summary>
		/// <param name="fromTable">From table.</param>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toTable">To table.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x06000138 RID: 312 RVA: 0x000083EA File Offset: 0x000065EA
		public SqlQuery InnerJoin(string fromTable, string fromColumn, string toTable, string toColumn)
		{
			this.CreateJoin(fromTable, fromColumn, toTable, toColumn, Join.JoinType.Inner);
			return this;
		}

		/// <summary>
		/// Outers the join.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x06000139 RID: 313 RVA: 0x000083FC File Offset: 0x000065FC
		public SqlQuery OuterJoin<T>() where T : RecordBase<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			this.CreateJoin(t.GetSchema(), Join.JoinType.Outer);
			return this;
		}

		/// <summary>
		/// Outers the join.
		/// </summary>
		/// <param name="from">From.</param>
		/// <returns></returns>
		// Token: 0x0600013A RID: 314 RVA: 0x00008424 File Offset: 0x00006624
		public SqlQuery OuterJoin(TableSchema.Table from)
		{
			this.CreateJoin(from, Join.JoinType.Outer);
			return this;
		}

		/// <summary>
		/// Outers the join.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x0600013B RID: 315 RVA: 0x00008430 File Offset: 0x00006630
		public SqlQuery OuterJoin(string tableName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, this.provider.Name);
			return this.OuterJoin(schema);
		}

		/// <summary>
		/// Outers the join.
		/// </summary>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x0600013C RID: 316 RVA: 0x00008456 File Offset: 0x00006656
		public SqlQuery OuterJoin(TableSchema.TableColumn fromColumn, TableSchema.TableColumn toColumn)
		{
			this.CreateJoin(fromColumn, toColumn, Join.JoinType.Outer);
			return this;
		}

		/// <summary>
		/// Outers the join.
		/// </summary>
		/// <param name="fromTable">From table.</param>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toTable">To table.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x0600013D RID: 317 RVA: 0x00008462 File Offset: 0x00006662
		public SqlQuery OuterJoin(string fromTable, string fromColumn, string toTable, string toColumn)
		{
			this.CreateJoin(fromTable, fromColumn, toTable, toColumn, Join.JoinType.Outer);
			return this;
		}

		/// <summary>
		/// Crosses the join.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x0600013E RID: 318 RVA: 0x00008474 File Offset: 0x00006674
		public SqlQuery CrossJoin<T>() where T : RecordBase<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			this.CreateJoin(t.GetSchema(), Join.JoinType.Cross);
			return this;
		}

		/// <summary>
		/// Crosses the join.
		/// </summary>
		/// <param name="from">From.</param>
		/// <returns></returns>
		// Token: 0x0600013F RID: 319 RVA: 0x0000849C File Offset: 0x0000669C
		public SqlQuery CrossJoin(TableSchema.Table from)
		{
			this.CreateJoin(from, Join.JoinType.Cross);
			return this;
		}

		/// <summary>
		/// Crosses the join.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x06000140 RID: 320 RVA: 0x000084A8 File Offset: 0x000066A8
		public SqlQuery CrossJoin(string tableName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, this.provider.Name);
			this.CreateJoin(schema, Join.JoinType.Cross);
			return this;
		}

		/// <summary>
		/// Crosses the join.
		/// </summary>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x06000141 RID: 321 RVA: 0x000084D0 File Offset: 0x000066D0
		public SqlQuery CrossJoin(TableSchema.TableColumn fromColumn, TableSchema.TableColumn toColumn)
		{
			this.CreateJoin(fromColumn, toColumn, Join.JoinType.Cross);
			return this;
		}

		/// <summary>
		/// Crosses the join.
		/// </summary>
		/// <param name="fromTable">From table.</param>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toTable">To table.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x06000142 RID: 322 RVA: 0x000084DC File Offset: 0x000066DC
		public SqlQuery CrossJoin(string fromTable, string fromColumn, string toTable, string toColumn)
		{
			this.CreateJoin(fromTable, fromColumn, toTable, toColumn, Join.JoinType.Cross);
			return this;
		}

		/// <summary>
		/// Lefts the inner join.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x06000143 RID: 323 RVA: 0x000084EC File Offset: 0x000066EC
		public SqlQuery LeftInnerJoin<T>() where T : RecordBase<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			this.CreateJoin(t.GetSchema(), Join.JoinType.LeftInner);
			return this;
		}

		/// <summary>
		/// Lefts the inner join.
		/// </summary>
		/// <param name="from">From.</param>
		/// <returns></returns>
		// Token: 0x06000144 RID: 324 RVA: 0x00008514 File Offset: 0x00006714
		public SqlQuery LeftInnerJoin(TableSchema.Table from)
		{
			this.CreateJoin(from, Join.JoinType.LeftInner);
			return this;
		}

		/// <summary>
		/// Lefts the inner join.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x06000145 RID: 325 RVA: 0x00008520 File Offset: 0x00006720
		public SqlQuery LeftInnerJoin(string tableName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, this.provider.Name);
			this.CreateJoin(schema, Join.JoinType.LeftInner);
			return this;
		}

		/// <summary>
		/// Lefts the inner join.
		/// </summary>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x06000146 RID: 326 RVA: 0x00008548 File Offset: 0x00006748
		public SqlQuery LeftInnerJoin(TableSchema.TableColumn fromColumn, TableSchema.TableColumn toColumn)
		{
			this.CreateJoin(fromColumn, toColumn, Join.JoinType.LeftInner);
			return this;
		}

		/// <summary>
		/// Lefts the inner join.
		/// </summary>
		/// <param name="fromTable">From table.</param>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toTable">To table.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x06000147 RID: 327 RVA: 0x00008554 File Offset: 0x00006754
		public SqlQuery LeftInnerJoin(string fromTable, string fromColumn, string toTable, string toColumn)
		{
			this.CreateJoin(fromTable, fromColumn, toTable, toColumn, Join.JoinType.LeftInner);
			return this;
		}

		/// <summary>
		/// Rights the inner join.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x06000148 RID: 328 RVA: 0x00008564 File Offset: 0x00006764
		public SqlQuery RightInnerJoin<T>() where T : RecordBase<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			this.CreateJoin(t.GetSchema(), Join.JoinType.RightInner);
			return this;
		}

		/// <summary>
		/// Rights the inner join.
		/// </summary>
		/// <param name="from">From.</param>
		/// <returns></returns>
		// Token: 0x06000149 RID: 329 RVA: 0x0000858C File Offset: 0x0000678C
		public SqlQuery RightInnerJoin(TableSchema.Table from)
		{
			this.CreateJoin(from, Join.JoinType.RightInner);
			return this;
		}

		/// <summary>
		/// Rights the inner join.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x0600014A RID: 330 RVA: 0x00008598 File Offset: 0x00006798
		public SqlQuery RightInnerJoin(string tableName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, this.provider.Name);
			this.CreateJoin(schema, Join.JoinType.RightInner);
			return this;
		}

		/// <summary>
		/// Rights the inner join.
		/// </summary>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x0600014B RID: 331 RVA: 0x000085C0 File Offset: 0x000067C0
		public SqlQuery RightInnerJoin(TableSchema.TableColumn fromColumn, TableSchema.TableColumn toColumn)
		{
			this.CreateJoin(fromColumn, toColumn, Join.JoinType.RightInner);
			return this;
		}

		/// <summary>
		/// Rights the inner join.
		/// </summary>
		/// <param name="fromTable">From table.</param>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toTable">To table.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x0600014C RID: 332 RVA: 0x000085CC File Offset: 0x000067CC
		public SqlQuery RightInnerJoin(string fromTable, string fromColumn, string toTable, string toColumn)
		{
			this.CreateJoin(fromTable, fromColumn, toTable, toColumn, Join.JoinType.RightInner);
			return this;
		}

		/// <summary>
		/// Lefts the outer join.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x0600014D RID: 333 RVA: 0x000085DC File Offset: 0x000067DC
		public SqlQuery LeftOuterJoin<T>() where T : RecordBase<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			this.CreateJoin(t.GetSchema(), Join.JoinType.LeftOuter);
			return this;
		}

		/// <summary>
		/// Lefts the outer join.
		/// </summary>
		/// <param name="from">From.</param>
		/// <returns></returns>
		// Token: 0x0600014E RID: 334 RVA: 0x00008604 File Offset: 0x00006804
		public SqlQuery LeftOuterJoin(TableSchema.Table from)
		{
			this.CreateJoin(from, Join.JoinType.LeftOuter);
			return this;
		}

		/// <summary>
		/// Lefts the outer join.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x0600014F RID: 335 RVA: 0x00008610 File Offset: 0x00006810
		public SqlQuery LeftOuterJoin(string tableName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, this.provider.Name);
			this.CreateJoin(schema, Join.JoinType.LeftOuter);
			return this;
		}

		/// <summary>
		/// Lefts the outer join.
		/// </summary>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x06000150 RID: 336 RVA: 0x00008638 File Offset: 0x00006838
		public SqlQuery LeftOuterJoin(TableSchema.TableColumn fromColumn, TableSchema.TableColumn toColumn)
		{
			this.CreateJoin(fromColumn, toColumn, Join.JoinType.LeftOuter);
			return this;
		}

		/// <summary>
		/// Lefts the outer join.
		/// </summary>
		/// <param name="fromTable">From table.</param>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toTable">To table.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x06000151 RID: 337 RVA: 0x00008644 File Offset: 0x00006844
		public SqlQuery LeftOuterJoin(string fromTable, string fromColumn, string toTable, string toColumn)
		{
			this.CreateJoin(fromTable, fromColumn, toTable, toColumn, Join.JoinType.LeftOuter);
			return this;
		}

		/// <summary>
		/// Rights the outer join.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x06000152 RID: 338 RVA: 0x00008654 File Offset: 0x00006854
		public SqlQuery RightOuterJoin<T>() where T : RecordBase<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			this.CreateJoin(t.GetSchema(), Join.JoinType.RightOuter);
			return this;
		}

		/// <summary>
		/// Rights the outer join.
		/// </summary>
		/// <param name="from">From.</param>
		/// <returns></returns>
		// Token: 0x06000153 RID: 339 RVA: 0x0000867C File Offset: 0x0000687C
		public SqlQuery RightOuterJoin(TableSchema.Table from)
		{
			this.CreateJoin(from, Join.JoinType.RightOuter);
			return this;
		}

		/// <summary>
		/// Rights the outer join.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x06000154 RID: 340 RVA: 0x00008688 File Offset: 0x00006888
		public SqlQuery RightOuterJoin(string tableName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, this.provider.Name);
			this.CreateJoin(schema, Join.JoinType.RightOuter);
			return this;
		}

		/// <summary>
		/// Rights the outer join.
		/// </summary>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x06000155 RID: 341 RVA: 0x000086B0 File Offset: 0x000068B0
		public SqlQuery RightOuterJoin(TableSchema.TableColumn fromColumn, TableSchema.TableColumn toColumn)
		{
			this.CreateJoin(fromColumn, toColumn, Join.JoinType.RightOuter);
			return this;
		}

		/// <summary>
		/// Rights the outer join.
		/// </summary>
		/// <param name="fromTable">From table.</param>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toTable">To table.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x06000156 RID: 342 RVA: 0x000086BC File Offset: 0x000068BC
		public SqlQuery RightOuterJoin(string fromTable, string fromColumn, string toTable, string toColumn)
		{
			this.CreateJoin(fromTable, fromColumn, toTable, toColumn, Join.JoinType.RightOuter);
			return this;
		}

		/// <summary>
		/// Nots the equal join.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x06000157 RID: 343 RVA: 0x000086CC File Offset: 0x000068CC
		public SqlQuery NotEqualJoin<T>() where T : RecordBase<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			this.CreateJoin(t.GetSchema(), Join.JoinType.NotEqual);
			return this;
		}

		/// <summary>
		/// Nots the equal join.
		/// </summary>
		/// <param name="from">From.</param>
		/// <returns></returns>
		// Token: 0x06000158 RID: 344 RVA: 0x000086F4 File Offset: 0x000068F4
		public SqlQuery NotEqualJoin(TableSchema.Table from)
		{
			this.CreateJoin(from, Join.JoinType.NotEqual);
			return this;
		}

		/// <summary>
		/// Nots the equal join.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x06000159 RID: 345 RVA: 0x00008700 File Offset: 0x00006900
		public SqlQuery NotEqualJoin(string tableName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, this.provider.Name);
			this.CreateJoin(schema, Join.JoinType.NotEqual);
			return this;
		}

		/// <summary>
		/// Nots the equal join.
		/// </summary>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x0600015A RID: 346 RVA: 0x00008728 File Offset: 0x00006928
		public SqlQuery NotEqualJoin(TableSchema.TableColumn fromColumn, TableSchema.TableColumn toColumn)
		{
			this.CreateJoin(fromColumn, toColumn, Join.JoinType.NotEqual);
			return this;
		}

		/// <summary>
		/// Nots the equal join.
		/// </summary>
		/// <param name="fromTable">From table.</param>
		/// <param name="fromColumn">From column.</param>
		/// <param name="toTable">To table.</param>
		/// <param name="toColumn">To column.</param>
		/// <returns></returns>
		// Token: 0x0600015B RID: 347 RVA: 0x00008734 File Offset: 0x00006934
		public SqlQuery NotEqualJoin(string fromTable, string fromColumn, string toTable, string toColumn)
		{
			this.CreateJoin(fromTable, fromColumn, toTable, toColumn, Join.JoinType.NotEqual);
			return this;
		}

		/// <summary>
		/// Orders the asc.
		/// </summary>
		/// <param name="columns">The columns.</param>
		/// <returns></returns>
		// Token: 0x0600015C RID: 348 RVA: 0x00008744 File Offset: 0x00006944
		public SqlQuery OrderAsc(params string[] columns)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (string value in columns)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(value);
				stringBuilder.Append(" ASC");
				flag = false;
			}
			this.OrderBys.Add(stringBuilder.ToString());
			return this;
		}

		/// <summary>
		/// Orders the desc.
		/// </summary>
		/// <param name="columns">The columns.</param>
		/// <returns></returns>
		// Token: 0x0600015D RID: 349 RVA: 0x000087AC File Offset: 0x000069AC
		public SqlQuery OrderDesc(params string[] columns)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (string value in columns)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(value);
				stringBuilder.Append(" DESC");
				flag = false;
			}
			this.OrderBys.Add(stringBuilder.ToString());
			return this;
		}

		/// <summary>
		/// Pageds the specified current page.
		/// </summary>
		/// <param name="currentPage">The current page.</param>
		/// <param name="pageSize">Size of the page.</param>
		/// <returns></returns>
		// Token: 0x0600015E RID: 350 RVA: 0x00008811 File Offset: 0x00006A11
		public SqlQuery Paged(int currentPage, int pageSize)
		{
			this.CurrentPage = currentPage;
			this.PageSize = pageSize;
			return this;
		}

		/// <summary>
		/// Pageds the specified current page.
		/// </summary>
		/// <param name="currentPage">The current page.</param>
		/// <param name="pageSize">Size of the page.</param>
		/// <param name="idColumn">The id column.</param>
		/// <returns></returns>
		// Token: 0x0600015F RID: 351 RVA: 0x00008822 File Offset: 0x00006A22
		public SqlQuery Paged(int currentPage, int pageSize, string idColumn)
		{
			this.CurrentPage = currentPage;
			this.PageSize = pageSize;
			this.IdColumn = idColumn;
			return this;
		}

		/// <summary>
		/// Executes this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000160 RID: 352 RVA: 0x0000883C File Offset: 0x00006A3C
		public virtual int Execute()
		{
			int result;
			try
			{
				result = DataService.ExecuteQuery(this.BuildCommand());
			}
			catch (Exception fromException)
			{
				SqlQueryException ex = SqlQuery.GenerateException(fromException);
				throw ex;
			}
			return result;
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000161 RID: 353 RVA: 0x00008874 File Offset: 0x00006A74
		public virtual object ExecuteScalar()
		{
			object result;
			try
			{
				result = DataService.ExecuteScalar(this.BuildCommand());
			}
			catch (Exception fromException)
			{
				SqlQueryException ex = SqlQuery.GenerateException(fromException);
				throw ex;
			}
			return result;
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <typeparam name="TResult">The type of the result.</typeparam>
		/// <returns></returns>
		// Token: 0x06000162 RID: 354 RVA: 0x000088AC File Offset: 0x00006AAC
		public virtual TResult ExecuteScalar<TResult>()
		{
			TResult result = default(TResult);
			try
			{
				object obj = DataService.ExecuteScalar(this.BuildCommand());
				if (obj != null && obj != DBNull.Value)
				{
					result = (TResult)((object)Utility.ChangeType(obj, typeof(TResult)));
				}
			}
			catch (Exception fromException)
			{
				SqlQueryException ex = SqlQuery.GenerateException(fromException);
				throw ex;
			}
			return result;
		}

		/// <summary>
		/// Gets the record count.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000163 RID: 355 RVA: 0x0000890C File Offset: 0x00006B0C
		public virtual int GetRecordCount()
		{
			int num = 0;
			try
			{
				if (this.PageSize > 0)
				{
					using (IDataReader dataReader = this.ExecuteReader())
					{
						while (dataReader.Read())
						{
							num++;
						}
						dataReader.Close();
						goto IL_66;
					}
				}
				QueryCommand cmd = new QueryCommand(this.GetGenerator().GetCountSelect(), this.provider.Name);
				SqlQuery.SetConstraintParams(this, cmd);
				object obj = DataService.ExecuteScalar(cmd);
				if (obj != null)
				{
					num = Convert.ToInt32(obj);
				}
				IL_66:;
			}
			catch (Exception fromException)
			{
				SqlQueryException ex = SqlQuery.GenerateException(fromException);
				throw ex;
			}
			return num;
		}

		/// <summary>
		/// Executes the reader.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000164 RID: 356 RVA: 0x000089AC File Offset: 0x00006BAC
		public virtual IDataReader ExecuteReader()
		{
			IDataReader reader;
			try
			{
				reader = DataService.GetReader(this.BuildCommand());
			}
			catch (Exception fromException)
			{
				SqlQueryException ex = SqlQuery.GenerateException(fromException);
				throw ex;
			}
			return reader;
		}

		/// <summary>
		/// Executes the query and returns the data as XML
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000165 RID: 357 RVA: 0x000089E4 File Offset: 0x00006BE4
		public string ExecuteXML()
		{
			return this.ExecuteXML("Query", "Item");
		}

		/// <summary>
		/// Executes the query and returns the data as XML, using the supplied names
		/// </summary>
		/// <param name="resultSetName">The name of the root element</param>
		/// <param name="itemName">The name of the item element</param>
		/// <returns></returns>
		// Token: 0x06000166 RID: 358 RVA: 0x000089F8 File Offset: 0x00006BF8
		public string ExecuteXML(string resultSetName, string itemName)
		{
			DataSet dataSet = this.ExecuteDataSet();
			string text = dataSet.GetXml();
			text = text.Replace("<NewDataSet>", "<" + resultSetName + ">").Replace("</NewDataSet>", "</" + resultSetName + ">");
			if (itemName != string.Empty)
			{
				text = text.Replace("<Table>", "<" + itemName + ">").Replace("</Table>", "</" + itemName + ">");
			}
			else
			{
				text = text.Replace("<Table>", "").Replace("</Table>", string.Empty);
			}
			return text;
		}

		/// <summary>
		/// Executes a query and returns the results as JSON
		/// </summary>
		/// <param name="resultSetName">The name of the Result set</param>
		/// <param name="itemName">Name of the item.</param>
		/// <returns></returns>
		// Token: 0x06000167 RID: 359 RVA: 0x00008AB0 File Offset: 0x00006CB0
		public string ExecuteJSON(string resultSetName, string itemName)
		{
			string xml = this.ExecuteXML(resultSetName, itemName);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			string text = XmlToJSONParser.XmlToJSON(xmlDocument);
			return text.Replace("\\", "\\\\");
		}

		/// <summary>
		/// Executes the data set.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000168 RID: 360 RVA: 0x00008AEC File Offset: 0x00006CEC
		public virtual DataSet ExecuteDataSet()
		{
			DataSet dataSet;
			try
			{
				dataSet = DataService.GetDataSet(this.BuildCommand());
			}
			catch (Exception fromException)
			{
				SqlQueryException ex = SqlQuery.GenerateException(fromException);
				throw ex;
			}
			return dataSet;
		}

		/// <summary>
		/// Returns a DataSet based on the passed-in command
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000169 RID: 361 RVA: 0x00008B24 File Offset: 0x00006D24
		public DataSet ExecuteJoinedDataSet()
		{
			return this.ExecuteJoinedDataSet<DataSet>();
		}

		/// <summary>
		/// Executes the joined data set.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x0600016A RID: 362 RVA: 0x00008B2C File Offset: 0x00006D2C
		public T ExecuteJoinedDataSet<T>() where T : DataSet, new()
		{
			if (this.FromTables.Count > 0)
			{
				TableSchema.Table table = this.FromTables[0];
				StringBuilder stringBuilder = new StringBuilder("SELECT ");
				string value = " FROM " + table.QualifiedName;
				StringBuilder stringBuilder2 = new StringBuilder();
				for (int i = 0; i < table.Columns.Count; i++)
				{
					string value2 = " INNER JOIN ";
					TableSchema.TableColumn tableColumn = table.Columns[i];
					if (tableColumn.IsNullable)
					{
						value2 = " LEFT JOIN ";
					}
					StringBuilder stringBuilder3;
					if (i == 0 && tableColumn.IsForeignKey && !string.IsNullOrEmpty(tableColumn.ForeignKeyTableName) && Utility.IsMappingTable(table))
					{
						stringBuilder3 = new StringBuilder(Utility.QualifyColumnName(table.Name, tableColumn.ColumnName, table.Provider));
						stringBuilder3.Append(" AS ");
						stringBuilder3.Append("PK" + tableColumn.ColumnName);
						if (i + 1 != table.Columns.Count)
						{
							stringBuilder3.Append(", ");
						}
						stringBuilder.Append(stringBuilder3);
					}
					if (tableColumn.IsForeignKey && !tableColumn.IsPrimaryKey && !string.IsNullOrEmpty(tableColumn.ForeignKeyTableName))
					{
						string text = "J" + i;
						TableSchema.Table schema = DataService.GetSchema(tableColumn.ForeignKeyTableName, this.ProviderName, TableType.Table);
						TableSchema.TableColumn displayTableColumn = Utility.GetDisplayTableColumn(schema);
						bool flag = Utility.GetEffectiveMaxLength(displayTableColumn) < 256;
						string columnName = displayTableColumn.ColumnName;
						string text2 = Utility.QualifyColumnName(text, columnName, table.Provider);
						stringBuilder3 = new StringBuilder(text2);
						stringBuilder2.Append(value2);
						stringBuilder2.Append(Utility.QualifyTableName(schema.SchemaName, schema.TableName, schema.Provider));
						stringBuilder2.Append(" ");
						stringBuilder2.Append(text);
						stringBuilder2.Append(" ON ");
						string qualifiedName = tableColumn.QualifiedName;
						stringBuilder2.Append(qualifiedName);
						stringBuilder2.Append(" = ");
						string value3 = Utility.QualifyColumnName(text, schema.PrimaryKey.ColumnName, table.Provider);
						stringBuilder2.Append(value3);
						if (flag && this.OrderBys.Count > 0)
						{
							for (int j = 0; j < this.OrderBys.Count; j++)
							{
								this.OrderBys[j] = this.OrderBys[j].Replace(qualifiedName, text2);
							}
						}
					}
					else
					{
						stringBuilder3 = new StringBuilder(Utility.QualifyColumnName(table.Name, tableColumn.ColumnName, table.Provider));
					}
					stringBuilder3.Append(" AS ");
					stringBuilder3.Append(tableColumn.Table.Provider.DelimitDbName(tableColumn.ColumnName));
					if (i + 1 != table.Columns.Count)
					{
						stringBuilder3.Append(", ");
					}
					stringBuilder.Append(stringBuilder3);
				}
				StringBuilder stringBuilder4 = new StringBuilder();
				stringBuilder4.Append(stringBuilder);
				stringBuilder4.Append(value);
				stringBuilder4.Append(stringBuilder2);
				ISqlGenerator generator = this.GetGenerator();
				stringBuilder4.Append(generator.GenerateWhere());
				stringBuilder4.Append(generator.GenerateOrderBy());
				QueryCommand queryCommand = new QueryCommand(stringBuilder4.ToString(), table.Provider.Name);
				this.SetConstraintParams(queryCommand);
				return DataService.GetDataSet<T>(queryCommand);
			}
			return default(T);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00008EB0 File Offset: 0x000070B0
		internal static List<T> BuildTypedResult<T>(IDataReader rdr) where T : new()
		{
			List<T> list = new List<T>();
			Type typeFromHandle = typeof(T);
			if (Utility.IsSubSonicType<T>())
			{
				while (rdr.Read())
				{
					T t = (default(T) == null) ? Activator.CreateInstance<T>() : default(T);
					IRecordBase recordBase = (IRecordBase)((object)t);
					recordBase.Load(rdr);
					list.Add(t);
				}
			}
			else if (typeFromHandle.IsValueType)
			{
				while (rdr.Read())
				{
					T item = (default(T) == null) ? Activator.CreateInstance<T>() : default(T);
					for (int i = 0; i < rdr.FieldCount; i++)
					{
						if (!DBNull.Value.Equals(rdr.GetValue(0)))
						{
							item = (T)((object)rdr.GetValue(0));
						}
					}
					list.Add(item);
				}
			}
			else
			{
				PropertyInfo[] array = new PropertyInfo[rdr.FieldCount];
				for (int j = 0; j < rdr.FieldCount; j++)
				{
					array[j] = typeFromHandle.GetProperty(rdr.GetName(j), BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
				}
				while (rdr.Read())
				{
					T t2 = (default(T) == null) ? Activator.CreateInstance<T>() : default(T);
					for (int k = 0; k < rdr.FieldCount; k++)
					{
						PropertyInfo propertyInfo = array[k];
						if (propertyInfo != null && !DBNull.Value.Equals(rdr.GetValue(k)))
						{
							propertyInfo.SetValue(t2, rdr.GetValue(k), null);
						}
					}
					list.Add(t2);
				}
			}
			return list;
		}

		/// <summary>
		/// Executes the typed list.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x0600016C RID: 364 RVA: 0x00009054 File Offset: 0x00007254
		public virtual List<T> ExecuteTypedList<T>() where T : new()
		{
			IDataReader dataReader = null;
			try
			{
				dataReader = this.ExecuteReader();
			}
			catch (Exception fromException)
			{
				if (dataReader != null && !dataReader.IsClosed)
				{
					dataReader.Close();
				}
				SqlQueryException ex = SqlQuery.GenerateException(fromException);
				throw ex;
			}
			List<T> result = SqlQuery.BuildTypedResult<T>(dataReader);
			if (dataReader != null && !dataReader.IsClosed)
			{
				dataReader.Close();
			}
			return result;
		}

		/// <summary>
		/// Executes as collection.
		/// </summary>
		/// <typeparam name="ListType">The type of the ist type.</typeparam>
		/// <returns></returns>
		// Token: 0x0600016D RID: 365 RVA: 0x000090B0 File Offset: 0x000072B0
		public virtual ListType ExecuteAsCollection<ListType>() where ListType : IAbstractList, new()
		{
			ListType result = (default(ListType) == null) ? Activator.CreateInstance<ListType>() : default(ListType);
			try
			{
				IDataReader dataReader = this.ExecuteReader();
				result.LoadAndCloseReader(dataReader);
			}
			catch (Exception fromException)
			{
				SqlQueryException ex = SqlQuery.GenerateException(fromException);
				throw ex;
			}
			return result;
		}

		/// <summary>
		/// Executes the query and returns the result as a single item of T
		/// </summary>
		/// <typeparam name="T">The type of item to return</typeparam>
		// Token: 0x0600016E RID: 366 RVA: 0x00009114 File Offset: 0x00007314
		public virtual T ExecuteSingle<T>() where T : new()
		{
			T result = default(T);
			using (IDataReader dataReader = this.ExecuteReader())
			{
				List<T> list = SqlQuery.BuildTypedResult<T>(dataReader);
				if (list.Count > 0)
				{
					result = list[0];
				}
				if (!dataReader.IsClosed)
				{
					dataReader.Close();
				}
			}
			return result;
		}

		/// <summary>
		/// Executes the transaction.
		/// </summary>
		/// <param name="queries">The queries.</param>
		// Token: 0x0600016F RID: 367 RVA: 0x00009174 File Offset: 0x00007374
		public static void ExecuteTransaction(List<Insert> queries)
		{
			using (new SharedDbConnectionScope())
			{
				using (new TransactionScope())
				{
					foreach (Insert insert in queries)
					{
						insert.Execute();
					}
				}
			}
		}

		/// <summary>
		/// Executes the transaction.
		/// </summary>
		/// <param name="queries">The queries.</param>
		/// <param name="provider">The provider.</param>
		// Token: 0x06000170 RID: 368 RVA: 0x00009200 File Offset: 0x00007400
		public static void ExecuteTransaction(List<Insert> queries, DataProvider provider)
		{
			using (new SharedDbConnectionScope(provider))
			{
				using (new TransactionScope())
				{
					foreach (Insert insert in queries)
					{
						insert.Execute();
					}
				}
			}
		}

		/// <summary>
		/// Executes the transaction.
		/// </summary>
		/// <param name="queries">The queries.</param>
		/// <param name="connectionString">The connection string.</param>
		// Token: 0x06000171 RID: 369 RVA: 0x0000928C File Offset: 0x0000748C
		public static void ExecuteTransaction(List<Insert> queries, string connectionString)
		{
			using (new SharedDbConnectionScope(connectionString))
			{
				using (new TransactionScope())
				{
					foreach (Insert insert in queries)
					{
						insert.Execute();
					}
				}
			}
		}

		/// <summary>
		/// Executes the transaction.
		/// </summary>
		/// <param name="queries">The queries.</param>
		// Token: 0x06000172 RID: 370 RVA: 0x00009318 File Offset: 0x00007518
		public static void ExecuteTransaction(List<SqlQuery> queries)
		{
			using (new SharedDbConnectionScope())
			{
				using (new TransactionScope())
				{
					foreach (SqlQuery sqlQuery in queries)
					{
						sqlQuery.Execute();
					}
				}
			}
		}

		/// <summary>
		/// Executes the transaction.
		/// </summary>
		/// <param name="queries">The queries.</param>
		/// <param name="provider">The provider.</param>
		// Token: 0x06000173 RID: 371 RVA: 0x000093A4 File Offset: 0x000075A4
		public static void ExecuteTransaction(List<SqlQuery> queries, DataProvider provider)
		{
			using (new SharedDbConnectionScope(provider))
			{
				using (new TransactionScope())
				{
					foreach (SqlQuery sqlQuery in queries)
					{
						sqlQuery.Execute();
					}
				}
			}
		}

		/// <summary>
		/// Executes the transaction.
		/// </summary>
		/// <param name="queries">The queries.</param>
		/// <param name="connectionString">The connection string.</param>
		// Token: 0x06000174 RID: 372 RVA: 0x00009430 File Offset: 0x00007630
		public static void ExecuteTransaction(List<SqlQuery> queries, string connectionString)
		{
			using (new SharedDbConnectionScope(connectionString))
			{
				using (new TransactionScope())
				{
					foreach (SqlQuery sqlQuery in queries)
					{
						sqlQuery.Execute();
					}
				}
			}
		}

		/// <summary>
		/// Executes the transaction.
		/// </summary>
		/// <param name="queries">The queries.</param>
		/// <param name="provider">The provider.</param>
		/// <param name="connectionString">The connection string.</param>
		// Token: 0x06000175 RID: 373 RVA: 0x000094BC File Offset: 0x000076BC
		public static void ExecuteTransaction(List<SqlQuery> queries, DataProvider provider, string connectionString)
		{
			using (new SharedDbConnectionScope(provider, connectionString))
			{
				using (new TransactionScope())
				{
					foreach (SqlQuery sqlQuery in queries)
					{
						sqlQuery.Execute();
					}
				}
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00009548 File Offset: 0x00007748
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00009550 File Offset: 0x00007750
		public string[] SelectColumnList
		{
			get
			{
				return this._selectColumnList;
			}
			internal set
			{
				this._selectColumnList = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00009559 File Offset: 0x00007759
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00009561 File Offset: 0x00007761
		public string SQLCommand
		{
			get
			{
				return this._sqlCommand;
			}
			internal set
			{
				this._sqlCommand = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000956A File Offset: 0x0000776A
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00009572 File Offset: 0x00007772
		public List<Constraint> Constraints
		{
			get
			{
				return this._constraints;
			}
			internal set
			{
				this._constraints = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000957B File Offset: 0x0000777B
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00009583 File Offset: 0x00007783
		public TableSchema.TableCollection FromTables
		{
			get
			{
				return this._fromTables;
			}
			internal set
			{
				this._fromTables = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000958C File Offset: 0x0000778C
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00009594 File Offset: 0x00007794
		public string DistinctSpec
		{
			get
			{
				return this._distinctspec;
			}
			set
			{
				this._distinctspec = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0000959D File Offset: 0x0000779D
		// (set) Token: 0x06000181 RID: 385 RVA: 0x000095A5 File Offset: 0x000077A5
		public string TopSpec
		{
			get
			{
				return this._topSpec;
			}
			internal set
			{
				this._topSpec = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000182 RID: 386 RVA: 0x000095AE File Offset: 0x000077AE
		// (set) Token: 0x06000183 RID: 387 RVA: 0x000095B6 File Offset: 0x000077B6
		public List<string> OrderBys
		{
			get
			{
				return this._orderBys;
			}
			internal set
			{
				this._orderBys = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000184 RID: 388 RVA: 0x000095BF File Offset: 0x000077BF
		// (set) Token: 0x06000185 RID: 389 RVA: 0x000095C7 File Offset: 0x000077C7
		public List<string> Expressions
		{
			get
			{
				return this._expressions;
			}
			internal set
			{
				this._expressions = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000186 RID: 390 RVA: 0x000095D0 File Offset: 0x000077D0
		// (set) Token: 0x06000187 RID: 391 RVA: 0x000095D8 File Offset: 0x000077D8
		public int PageSize
		{
			get
			{
				return this._pageSize;
			}
			internal set
			{
				this._pageSize = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000188 RID: 392 RVA: 0x000095E1 File Offset: 0x000077E1
		// (set) Token: 0x06000189 RID: 393 RVA: 0x000095E9 File Offset: 0x000077E9
		public int CurrentPage
		{
			get
			{
				return this._currentPage;
			}
			internal set
			{
				this._currentPage = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600018A RID: 394 RVA: 0x000095F2 File Offset: 0x000077F2
		// (set) Token: 0x0600018B RID: 395 RVA: 0x000095FA File Offset: 0x000077FA
		public int OpenParenCount
		{
			get
			{
				return this._openParenCount;
			}
			internal set
			{
				this._openParenCount = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00009603 File Offset: 0x00007803
		// (set) Token: 0x0600018D RID: 397 RVA: 0x0000960B File Offset: 0x0000780B
		public int ClosedParenCount
		{
			get
			{
				return this._closedParenCount;
			}
			internal set
			{
				this._closedParenCount = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00009614 File Offset: 0x00007814
		// (set) Token: 0x0600018F RID: 399 RVA: 0x0000961C File Offset: 0x0000781C
		public bool IsDistinct
		{
			get
			{
				return this._isDistinct;
			}
			set
			{
				this._isDistinct = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00009625 File Offset: 0x00007825
		// (set) Token: 0x06000191 RID: 401 RVA: 0x0000962D File Offset: 0x0000782D
		public DataProvider Provider
		{
			get
			{
				return this.provider;
			}
			internal set
			{
				this.provider = value;
				this.ProviderName = this.provider.Name;
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00009648 File Offset: 0x00007848
		internal DbType GetConstraintDbType(string tableName, string columnName, object constraintValue)
		{
			string text = null;
			string text2 = null;
			if (!string.IsNullOrEmpty(tableName))
			{
				text = tableName;
			}
			else if (this.FromTables.Count > 0)
			{
				text = this.FromTables[0].TableName;
			}
			if (!string.IsNullOrEmpty(columnName))
			{
				text2 = columnName;
			}
			if (!string.IsNullOrEmpty(this.ProviderName) && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				TableSchema.Table schema = DataService.GetSchema(text, this.ProviderName);
				if (schema != null)
				{
					TableSchema.TableColumn column = schema.GetColumn(text2);
					if (column != null)
					{
						return column.DataType;
					}
				}
			}
			return DbType.AnsiString;
		}

		/// <summary>
		/// Adjusts the where query if the affected table contains a logical delete column.
		/// </summary>
		// Token: 0x06000193 RID: 403 RVA: 0x000096D0 File Offset: 0x000078D0
		public void CheckLogicalDelete()
		{
			foreach (Constraint constraint in this.Constraints)
			{
				if (Utility.IsLogicalDeleteColumn(constraint.ColumnName))
				{
					return;
				}
			}
			foreach (TableSchema.Table table in this.FromTables)
			{
				foreach (TableSchema.TableColumn tableColumn in table.Columns)
				{
					if (Utility.IsLogicalDeleteColumn(tableColumn.ColumnName))
					{
						this.LogicalDeleteColumns.Add(tableColumn);
						break;
					}
				}
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x000097C4 File Offset: 0x000079C4
		public SqlQuery Distinct()
		{
			this.IsDistinct = true;
			return this;
		}

		// Token: 0x04000054 RID: 84
		private int _closedParenCount;

		// Token: 0x04000055 RID: 85
		private List<Constraint> _constraints = new List<Constraint>();

		// Token: 0x04000056 RID: 86
		private int _currentPage;

		// Token: 0x04000057 RID: 87
		private string _distinctspec = string.Empty;

		// Token: 0x04000058 RID: 88
		private List<string> _expressions = new List<string>();

		// Token: 0x04000059 RID: 89
		private TableSchema.TableCollection _fromTables = new TableSchema.TableCollection();

		// Token: 0x0400005A RID: 90
		private int _openParenCount;

		// Token: 0x0400005B RID: 91
		private List<string> _orderBys = new List<string>();

		// Token: 0x0400005C RID: 92
		private int _pageSize;

		// Token: 0x0400005D RID: 93
		private string[] _selectColumnList = new string[0];

		// Token: 0x0400005E RID: 94
		private string _sqlCommand = "SELECT ";

		// Token: 0x0400005F RID: 95
		private string _topSpec = string.Empty;

		// Token: 0x04000060 RID: 96
		public List<Aggregate> Aggregates = new List<Aggregate>();

		// Token: 0x04000061 RID: 97
		public string IdColumn = string.Empty;

		// Token: 0x04000062 RID: 98
		private bool _isDistinct;

		// Token: 0x04000063 RID: 99
		public List<Join> Joins = new List<Join>();

		// Token: 0x04000064 RID: 100
		internal TableSchema.TableColumnCollection LogicalDeleteColumns = new TableSchema.TableColumnCollection();

		// Token: 0x04000065 RID: 101
		private DataProvider provider;

		// Token: 0x04000066 RID: 102
		public string ProviderName = DataService.Provider.Name;

		// Token: 0x04000067 RID: 103
		public SqlQuery.QueryType QueryCommandType;

		// Token: 0x04000068 RID: 104
		internal TableSchema.TableColumnCollection SelectColumns = new TableSchema.TableColumnCollection();

		/// <summary>
		///
		/// </summary>
		// Token: 0x0200000B RID: 11
		public enum QueryType
		{
			/// <summary>
			///
			/// </summary>
			// Token: 0x0400006A RID: 106
			Select,
			/// <summary>
			///
			/// </summary>
			// Token: 0x0400006B RID: 107
			Update,
			/// <summary>
			///
			/// </summary>
			// Token: 0x0400006C RID: 108
			Insert,
			/// <summary>
			///
			/// </summary>
			// Token: 0x0400006D RID: 109
			Delete
		}
	}
}
