using System;
using System.Collections;
using System.ComponentModel;
using System.Data;

namespace SubSonic
{
	/// <summary>
	/// A Class for handling SQL Constraint generation
	/// </summary>
	// Token: 0x0200006F RID: 111
	public class Constraint
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Constraint" /> class.
		/// </summary>
		/// <param name="condition">The condition.</param>
		/// <param name="constraintColumnName">Name of the constraint column.</param>
		// Token: 0x0600060D RID: 1549 RVA: 0x0001D6EF File Offset: 0x0001B8EF
		public Constraint(ConstraintType condition, string constraintColumnName)
		{
			this.Condition = condition;
			this.ColumnName = constraintColumnName;
			this.QualifiedColumnName = constraintColumnName;
			this.ConstructionFragment = constraintColumnName;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Constraint" /> class.
		/// </summary>
		/// <param name="condition">The condition.</param>
		/// <param name="constraintColumnName">Name of the constraint column.</param>
		/// <param name="constraintQualifiedColumnName">Name of the constraint qualified column.</param>
		// Token: 0x0600060E RID: 1550 RVA: 0x0001D713 File Offset: 0x0001B913
		public Constraint(ConstraintType condition, string constraintColumnName, string constraintQualifiedColumnName)
		{
			this.Condition = condition;
			this.ColumnName = constraintColumnName;
			this.QualifiedColumnName = constraintQualifiedColumnName;
			this.ConstructionFragment = constraintColumnName;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Constraint" /> class.
		/// </summary>
		/// <param name="condition">The condition.</param>
		/// <param name="constraintColumnName">Name of the constraint column.</param>
		/// <param name="constraintQualifiedColumnName">Name of the constraint qualified column.</param>
		/// <param name="constraintConstructionFragment">The constraint construction fragment.</param>
		// Token: 0x0600060F RID: 1551 RVA: 0x0001D737 File Offset: 0x0001B937
		public Constraint(ConstraintType condition, string constraintColumnName, string constraintQualifiedColumnName, string constraintConstructionFragment)
		{
			this.Condition = condition;
			this.ColumnName = constraintColumnName;
			this.QualifiedColumnName = constraintQualifiedColumnName;
			this.ConstructionFragment = constraintConstructionFragment;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Constraint" /> class.
		/// </summary>
		/// <param name="condition">The condition.</param>
		/// <param name="constraintColumnName">Name of the constraint column.</param>
		/// <param name="sqlQuery">The SQL query.</param>
		// Token: 0x06000610 RID: 1552 RVA: 0x0001D75C File Offset: 0x0001B95C
		public Constraint(ConstraintType condition, string constraintColumnName, SqlQuery sqlQuery)
		{
			this.Condition = condition;
			this.ColumnName = constraintColumnName;
			this.QualifiedColumnName = constraintColumnName;
			this.ConstructionFragment = constraintColumnName;
			this.query = sqlQuery;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Constraint" /> class.
		/// </summary>
		/// <param name="condition">The condition.</param>
		/// <param name="constraintColumnName">Name of the constraint column.</param>
		/// <param name="constraintQualifiedColumnName">Name of the constraint qualified column.</param>
		/// <param name="constraintConstructionFragment">The constraint construction fragment.</param>
		/// <param name="sqlQuery">The SQL query.</param>
		// Token: 0x06000611 RID: 1553 RVA: 0x0001D787 File Offset: 0x0001B987
		public Constraint(ConstraintType condition, string constraintColumnName, string constraintQualifiedColumnName, string constraintConstructionFragment, SqlQuery sqlQuery)
		{
			this.Condition = condition;
			this.ColumnName = constraintColumnName;
			this.QualifiedColumnName = constraintQualifiedColumnName;
			this.ConstructionFragment = constraintConstructionFragment;
			this.query = sqlQuery;
		}

		/// <summary>
		/// Wheres the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000612 RID: 1554 RVA: 0x0001D7B4 File Offset: 0x0001B9B4
		public static Constraint Where(string columnName)
		{
			return new Constraint(ConstraintType.Where, columnName);
		}

		/// <summary>
		/// Ands the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000613 RID: 1555 RVA: 0x0001D7BD File Offset: 0x0001B9BD
		public static Constraint And(string columnName)
		{
			return new Constraint(ConstraintType.And, columnName);
		}

		/// <summary>
		/// Ors the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000614 RID: 1556 RVA: 0x0001D7C6 File Offset: 0x0001B9C6
		public static Constraint Or(string columnName)
		{
			return new Constraint(ConstraintType.Or, columnName);
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0001D7CF File Offset: 0x0001B9CF
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x0001D7D7 File Offset: 0x0001B9D7
		public TableSchema.TableColumn Column
		{
			get
			{
				return this._column;
			}
			set
			{
				this._column = value;
			}
		}

		/// <summary>
		/// Gets or sets the condition.
		/// </summary>
		/// <value>The condition.</value>
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001D7E0 File Offset: 0x0001B9E0
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0001D7E8 File Offset: 0x0001B9E8
		public ConstraintType Condition
		{
			get
			{
				return this.condition;
			}
			set
			{
				this.condition = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the table.
		/// </summary>
		/// <value>The name of the table.</value>
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0001D7F1 File Offset: 0x0001B9F1
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x0001D7F9 File Offset: 0x0001B9F9
		public string TableName
		{
			get
			{
				return this.tableName;
			}
			set
			{
				this.tableName = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the column.
		/// </summary>
		/// <value>The name of the column.</value>
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0001D802 File Offset: 0x0001BA02
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x0001D80A File Offset: 0x0001BA0A
		public string ColumnName
		{
			get
			{
				return this.columnName;
			}
			set
			{
				this.columnName = value;
			}
		}

		/// <summary>
		/// Gets or sets the fully qualified name of the column.
		/// </summary>
		/// <value>The name of the column.</value>
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001D813 File Offset: 0x0001BA13
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x0001D81B File Offset: 0x0001BA1B
		public string QualifiedColumnName
		{
			get
			{
				return this.qualifiedColumnName;
			}
			set
			{
				this.qualifiedColumnName = value;
			}
		}

		/// <summary>
		/// Gets or sets the string fragment used when assembling the text of query.
		/// </summary>
		/// <value>The construction fragment.</value>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0001D824 File Offset: 0x0001BA24
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x0001D82C File Offset: 0x0001BA2C
		public string ConstructionFragment
		{
			get
			{
				return this.constructionFragment;
			}
			set
			{
				this.constructionFragment = value;
			}
		}

		/// <summary>
		/// Gets or sets the comparison.
		/// </summary>
		/// <value>The comparison.</value>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x0001D835 File Offset: 0x0001BA35
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x0001D83D File Offset: 0x0001BA3D
		public Comparison Comparison
		{
			get
			{
				return this.comp;
			}
			set
			{
				this.comp = value;
			}
		}

		/// <summary>
		/// Gets or sets the parameter value.
		/// </summary>
		/// <value>The parameter value.</value>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0001D846 File Offset: 0x0001BA46
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x0001D84E File Offset: 0x0001BA4E
		public object ParameterValue
		{
			get
			{
				return this.paramValue;
			}
			set
			{
				this.paramValue = value;
			}
		}

		/// <summary>
		/// Gets or sets the start value.
		/// </summary>
		/// <value>The start value.</value>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0001D857 File Offset: 0x0001BA57
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x0001D85F File Offset: 0x0001BA5F
		public object StartValue
		{
			get
			{
				return this._startValue;
			}
			set
			{
				this._startValue = value;
			}
		}

		/// <summary>
		/// Gets or sets the end value.
		/// </summary>
		/// <value>The end value.</value>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x0001D868 File Offset: 0x0001BA68
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x0001D870 File Offset: 0x0001BA70
		public object EndValue
		{
			get
			{
				return this._endValue;
			}
			set
			{
				this._endValue = value;
			}
		}

		/// <summary>
		/// Gets or sets the in values.
		/// </summary>
		/// <value>The in values.</value>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0001D879 File Offset: 0x0001BA79
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0001D881 File Offset: 0x0001BA81
		public IEnumerable InValues
		{
			get
			{
				return this._inValues;
			}
			set
			{
				this._inValues = value;
			}
		}

		/// <summary>
		/// Gets or sets the in select.
		/// </summary>
		/// <value>The in select.</value>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0001D88A File Offset: 0x0001BA8A
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x0001D892 File Offset: 0x0001BA92
		public Select InSelect
		{
			get
			{
				return this._inSelect;
			}
			set
			{
				this._inSelect = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the parameter.
		/// </summary>
		/// <value>The name of the parameter.</value>
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0001D89B File Offset: 0x0001BA9B
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x0001D8AD File Offset: 0x0001BAAD
		public string ParameterName
		{
			get
			{
				return this.parameterName ?? this.ColumnName;
			}
			set
			{
				this.parameterName = value;
			}
		}

		/// <summary>
		/// Gets or sets the type of the db.
		/// </summary>
		/// <value>The type of the db.</value>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0001D8B6 File Offset: 0x0001BAB6
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x0001D8BE File Offset: 0x0001BABE
		public DbType DbType
		{
			get
			{
				return this.dbType;
			}
			set
			{
				this.dbType = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this constraint is an Aggregate.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this instance is aggregate; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0001D8C7 File Offset: 0x0001BAC7
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x0001D8CF File Offset: 0x0001BACF
		public bool IsAggregate
		{
			get
			{
				return this.isAggregateValue;
			}
			set
			{
				this.isAggregateValue = value;
			}
		}

		/// <summary>
		/// Gets the comparison operator.
		/// </summary>
		/// <param name="comp">The comp.</param>
		/// <returns></returns>
		// Token: 0x06000633 RID: 1587 RVA: 0x0001D8D8 File Offset: 0x0001BAD8
		public static string GetComparisonOperator(Comparison comp)
		{
			string result;
			switch (comp)
			{
			case Comparison.NotEquals:
				result = " <> ";
				break;
			case Comparison.Like:
				result = " LIKE ";
				break;
			case Comparison.NotLike:
				result = " NOT LIKE ";
				break;
			case Comparison.GreaterThan:
				result = " > ";
				break;
			case Comparison.GreaterOrEquals:
				result = " >= ";
				break;
			case Comparison.LessThan:
				result = " < ";
				break;
			case Comparison.LessOrEquals:
				result = " <= ";
				break;
			case Comparison.Blank:
				result = " ";
				break;
			case Comparison.Is:
				result = " IS ";
				break;
			case Comparison.IsNot:
				result = " IS NOT ";
				break;
			case Comparison.In:
				result = " IN ";
				break;
			case Comparison.NotIn:
				result = " NOT IN ";
				break;
			case Comparison.OpenParentheses:
				result = "(";
				break;
			case Comparison.CloseParentheses:
				result = ")";
				break;
			default:
				result = " = ";
				break;
			}
			return result;
		}

		/// <summary>
		/// Determines whether the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Object" />.
		/// </summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with the current <see cref="T:System.Object" />.</param>
		/// <returns>
		/// true if the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Object" />; otherwise, false.
		/// </returns>
		/// <exception cref="T:System.NullReferenceException">The <paramref name="obj" /> parameter is null.</exception>
		// Token: 0x06000634 RID: 1588 RVA: 0x0001D9A0 File Offset: 0x0001BBA0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <summary>
		/// Serves as a hash function for a particular type.
		/// </summary>
		/// <returns>
		/// A hash code for the current <see cref="T:System.Object" />.
		/// </returns>
		// Token: 0x06000635 RID: 1589 RVA: 0x0001D9A9 File Offset: 0x0001BBA9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Creates a LIKE statement.
		/// </summary>
		/// <param name="val">The val.</param>
		/// <returns></returns>
		// Token: 0x06000636 RID: 1590 RVA: 0x0001D9B4 File Offset: 0x0001BBB4
		public SqlQuery Like(string val)
		{
			this.Comparison = Comparison.Like;
			this.ParameterValue = val;
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Creates a LIKE statement and appends a wildcard to the end of the passed-in value.
		/// </summary>
		/// <param name="val">The val.</param>
		/// <returns></returns>
		// Token: 0x06000637 RID: 1591 RVA: 0x0001DA04 File Offset: 0x0001BC04
		public SqlQuery StartsWith(string val)
		{
			this.Comparison = Comparison.Like;
			this.ParameterValue = string.Format("{0}{1}", val, this.query.Provider.GetWildCard());
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Creates a LIKE statement and appends a wildcard to the end of the passed-in value.
		/// </summary>
		/// <param name="val">The val.</param>
		/// <returns></returns>
		// Token: 0x06000638 RID: 1592 RVA: 0x0001DA70 File Offset: 0x0001BC70
		public SqlQuery EndsWith(string val)
		{
			this.Comparison = Comparison.Like;
			this.ParameterValue = string.Format("{0}{1}", this.query.Provider.GetWildCard(), val);
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Creates a LIKE statement and appends a wildcard to the end of the passed-in value.
		/// </summary>
		/// <param name="val">The val.</param>
		/// <returns></returns>
		// Token: 0x06000639 RID: 1593 RVA: 0x0001DADC File Offset: 0x0001BCDC
		public SqlQuery ContainsString(string val)
		{
			this.Comparison = Comparison.Like;
			this.ParameterValue = string.Format("{0}{1}{2}", this.query.Provider.GetWildCard(), val, this.query.Provider.GetWildCard());
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Creates a NOT LIKE statement
		/// </summary>
		/// <param name="val">The val.</param>
		/// <returns></returns>
		// Token: 0x0600063A RID: 1594 RVA: 0x0001DB58 File Offset: 0x0001BD58
		public SqlQuery NotLike(string val)
		{
			this.Comparison = Comparison.NotLike;
			this.ParameterValue = val;
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Determines whether [is greater than] [the specified val].
		/// </summary>
		/// <param name="val">The val.</param>
		/// <returns></returns>
		// Token: 0x0600063B RID: 1595 RVA: 0x0001DBA8 File Offset: 0x0001BDA8
		public SqlQuery IsGreaterThan(object val)
		{
			this.Comparison = Comparison.GreaterThan;
			this.ParameterValue = val;
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Determines whether [is greater than] [the specified val].
		/// </summary>
		/// <param name="val">The val.</param>
		/// <returns></returns>
		// Token: 0x0600063C RID: 1596 RVA: 0x0001DBF8 File Offset: 0x0001BDF8
		public SqlQuery IsGreaterThanOrEqualTo(object val)
		{
			this.Comparison = Comparison.GreaterOrEquals;
			this.ParameterValue = val;
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Specifies a SQL IN statement using a nested Select statement
		/// </summary>
		/// <param name="selectQuery">The select query.</param>
		/// <returns></returns>
		// Token: 0x0600063D RID: 1597 RVA: 0x0001DC48 File Offset: 0x0001BE48
		public SqlQuery In(Select selectQuery)
		{
			if (selectQuery.SelectColumnList.Length + selectQuery.Aggregates.Count != 1)
			{
				throw new SqlQueryException("You must specify exactly one column to return for the IN to be valid. Use Select(\"column\") to do this");
			}
			this.InSelect = selectQuery;
			this.Comparison = Comparison.In;
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Specifies a SQL IN statement
		/// </summary>
		/// <param name="vals">Value array</param>
		/// <returns></returns>
		// Token: 0x0600063E RID: 1598 RVA: 0x0001DCA0 File Offset: 0x0001BEA0
		public SqlQuery In(IEnumerable vals)
		{
			if (vals == null)
			{
				vals = new ArrayList();
			}
			int num = 0;
			IEnumerator enumerator = vals.GetEnumerator();
			while (enumerator.MoveNext())
			{
				num++;
			}
			if (num == 0)
			{
				vals = new ArrayList();
				((ArrayList)vals).Add("NULL");
			}
			this.InValues = vals;
			this.Comparison = Comparison.In;
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Specifies a SQL IN statement
		/// </summary>
		/// <param name="vals">Value array</param>
		/// <returns></returns>
		// Token: 0x0600063F RID: 1599 RVA: 0x0001DD10 File Offset: 0x0001BF10
		public SqlQuery In(params object[] vals)
		{
			if (vals != null && vals.Length > 0)
			{
				if (vals[0].ToString().StartsWith("SELECT"))
				{
					Select selectQuery = (Select)vals[0];
					this.query = this.In(selectQuery);
				}
				else
				{
					this.InValues = vals;
					this.Comparison = Comparison.In;
					this.query.Constraints.Add(this);
				}
			}
			else
			{
				this.InValues = new ArrayList
				{
					"NULL"
				};
				this.Comparison = Comparison.In;
				this.query.Constraints.Add(this);
			}
			return this.query;
		}

		/// <summary>
		/// Specifies a SQL IN statement using a nested Select statement
		/// </summary>
		/// <param name="selectQuery">The select query.</param>
		/// <returns></returns>
		// Token: 0x06000640 RID: 1600 RVA: 0x0001DDAC File Offset: 0x0001BFAC
		public SqlQuery NotIn(Select selectQuery)
		{
			if (selectQuery.SelectColumnList.Length + selectQuery.Aggregates.Count != 1)
			{
				throw new SqlQueryException("You must specify exactly one column to return for the NOT IN to be valid. Use Select(\"column\") to do this");
			}
			this.InSelect = selectQuery;
			this.Comparison = Comparison.NotIn;
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Specifies a SQL Not IN statement
		/// </summary>
		/// <param name="vals">Value array</param>
		/// <returns></returns>
		// Token: 0x06000641 RID: 1601 RVA: 0x0001DE04 File Offset: 0x0001C004
		public SqlQuery NotIn(IEnumerable vals)
		{
			if (vals == null)
			{
				vals = new ArrayList();
			}
			int num = 0;
			IEnumerator enumerator = vals.GetEnumerator();
			while (enumerator.MoveNext())
			{
				num++;
			}
			if (num == 0)
			{
				vals = new ArrayList();
				((ArrayList)vals).Add("NULL");
			}
			this.InValues = vals;
			this.Comparison = Comparison.NotIn;
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Specifies a SQL NOT IN statement
		/// </summary>
		/// <param name="vals">Value array</param>
		/// <returns></returns>
		// Token: 0x06000642 RID: 1602 RVA: 0x0001DE74 File Offset: 0x0001C074
		public SqlQuery NotIn(params object[] vals)
		{
			if (vals != null && vals.Length > 0)
			{
				if (vals[0].ToString().StartsWith("SELECT"))
				{
					Select selectQuery = (Select)vals[0];
					this.query = this.NotIn(selectQuery);
				}
				else
				{
					this.InValues = vals;
					this.Comparison = Comparison.NotIn;
					this.query.Constraints.Add(this);
				}
			}
			else
			{
				this.InValues = new ArrayList
				{
					"NULL"
				};
				this.Comparison = Comparison.NotIn;
				this.query.Constraints.Add(this);
			}
			return this.query;
		}

		/// <summary>
		/// Determines whether [is less than] [the specified val].
		/// </summary>
		/// <param name="val">The val.</param>
		/// <returns></returns>
		// Token: 0x06000643 RID: 1603 RVA: 0x0001DF10 File Offset: 0x0001C110
		public SqlQuery IsLessThan(object val)
		{
			this.Comparison = Comparison.LessThan;
			this.paramValue = val;
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Determines whether [is less than] [the specified val].
		/// </summary>
		/// <param name="val">The val.</param>
		/// <returns></returns>
		// Token: 0x06000644 RID: 1604 RVA: 0x0001DF60 File Offset: 0x0001C160
		public SqlQuery IsLessThanOrEqualTo(object val)
		{
			this.Comparison = Comparison.LessOrEquals;
			this.paramValue = val;
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Determines whether [is not null] [the specified val].
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000645 RID: 1605 RVA: 0x0001DFB0 File Offset: 0x0001C1B0
		public SqlQuery IsNotNull()
		{
			this.Comparison = Comparison.IsNot;
			this.paramValue = DBNull.Value;
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Determines whether the specified val is null.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000646 RID: 1606 RVA: 0x0001DFDC File Offset: 0x0001C1DC
		public SqlQuery IsNull()
		{
			this.Comparison = Comparison.Is;
			this.paramValue = DBNull.Value;
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Determines whether [is between and] [the specified val1].
		/// </summary>
		/// <param name="val1">The val1.</param>
		/// <param name="val2">The val2.</param>
		/// <returns></returns>
		// Token: 0x06000647 RID: 1607 RVA: 0x0001E008 File Offset: 0x0001C208
		public SqlQuery IsBetweenAnd(object val1, object val2)
		{
			this.Comparison = Comparison.BetweenAnd;
			this.StartValue = val1;
			this.EndValue = val2;
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val1);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Determines whether [is equal to] [the specified val].
		/// </summary>
		/// <param name="val">The val.</param>
		/// <returns></returns>
		// Token: 0x06000648 RID: 1608 RVA: 0x0001E060 File Offset: 0x0001C260
		public SqlQuery IsEqualTo(object val)
		{
			this.Comparison = Comparison.Equals;
			this.ParameterValue = val;
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// Determines whether [is not equal to] [the specified val].
		/// </summary>
		/// <param name="val">The val.</param>
		/// <returns></returns>
		// Token: 0x06000649 RID: 1609 RVA: 0x0001E0B0 File Offset: 0x0001C2B0
		public SqlQuery IsNotEqualTo(object val)
		{
			this.Comparison = Comparison.NotEquals;
			this.ParameterValue = val;
			this.DbType = this.query.GetConstraintDbType(this.TableName, this.ColumnName, val);
			this.query.Constraints.Add(this);
			return this.query;
		}

		/// <summary>
		/// The query that this constraint is operating on
		/// </summary>
		// Token: 0x040002DF RID: 735
		public SqlQuery query;

		// Token: 0x040002E0 RID: 736
		private TableSchema.TableColumn _column;

		// Token: 0x040002E1 RID: 737
		private object _endValue;

		// Token: 0x040002E2 RID: 738
		private Select _inSelect;

		// Token: 0x040002E3 RID: 739
		private IEnumerable _inValues;

		// Token: 0x040002E4 RID: 740
		private object _startValue;

		// Token: 0x040002E5 RID: 741
		private string columnName;

		// Token: 0x040002E6 RID: 742
		private Comparison comp;

		// Token: 0x040002E7 RID: 743
		private ConstraintType condition;

		// Token: 0x040002E8 RID: 744
		private string constructionFragment;

		// Token: 0x040002E9 RID: 745
		private DbType dbType;

		// Token: 0x040002EA RID: 746
		private bool isAggregateValue;

		// Token: 0x040002EB RID: 747
		private string parameterName;

		// Token: 0x040002EC RID: 748
		private object paramValue;

		// Token: 0x040002ED RID: 749
		private string qualifiedColumnName;

		// Token: 0x040002EE RID: 750
		private string tableName;
	}
}
