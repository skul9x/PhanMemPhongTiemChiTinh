using System;
using System.Text;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000041 RID: 65
	public class Select : SqlQuery
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Select" /> class.
		/// </summary>
		/// <param name="provider">The provider.</param>
		/// <param name="columns">The columns.</param>
		// Token: 0x06000327 RID: 807 RVA: 0x0000D401 File Offset: 0x0000B601
		public Select(DataProvider provider, params string[] columns)
		{
			base.Provider = provider;
			this.ProviderName = provider.Name;
			base.SelectColumnList = columns;
			base.SQLCommand = "SELECT ";
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Select" /> class.
		/// </summary>
		// Token: 0x06000328 RID: 808 RVA: 0x0000D42E File Offset: 0x0000B62E
		public Select()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Select" /> class.
		/// </summary>
		/// <param name="aggregates">The aggregates.</param>
		// Token: 0x06000329 RID: 809 RVA: 0x0000D438 File Offset: 0x0000B638
		public Select(params Aggregate[] aggregates)
		{
			foreach (Aggregate item in aggregates)
			{
				this.Aggregates.Add(item);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Select" /> class.
		/// </summary>
		/// <param name="provider">The provider.</param>
		/// <param name="aggregates">The aggregates.</param>
		// Token: 0x0600032A RID: 810 RVA: 0x0000D46C File Offset: 0x0000B66C
		public Select(DataProvider provider, params Aggregate[] aggregates)
		{
			base.Provider = provider;
			this.ProviderName = provider.Name;
			foreach (Aggregate item in aggregates)
			{
				this.Aggregates.Add(item);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Select" /> class.
		/// </summary>
		/// <param name="columns">The columns.</param>
		// Token: 0x0600032B RID: 811 RVA: 0x0000D4B4 File Offset: 0x0000B6B4
		public Select(params TableSchema.TableColumn[] columns)
		{
			if (columns.Length > 0)
			{
				base.Provider = columns[0].Table.Provider;
				this.ProviderName = columns[0].Table.Provider.Name;
				base.SQLCommand = "SELECT ";
				StringBuilder stringBuilder = new StringBuilder();
				foreach (TableSchema.TableColumn tableColumn in columns)
				{
					stringBuilder.AppendFormat("{0}|", tableColumn.QualifiedName);
				}
				base.SelectColumnList = stringBuilder.ToString().Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Select" /> class.
		/// WARNING: This overload should only be used with applications that use a single provider!
		/// </summary>
		/// <param name="columns">The columns.</param>
		// Token: 0x0600032C RID: 812 RVA: 0x0000D554 File Offset: 0x0000B754
		public Select(params string[] columns)
		{
			base.SQLCommand = "SELECT ";
			if (columns.Length == 1 && columns[0].Contains(","))
			{
				base.SelectColumnList = columns[0].Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				return;
			}
			base.SelectColumnList = columns;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Select" /> class.
		/// </summary>
		/// <param name="provider">The provider.</param>
		// Token: 0x0600032D RID: 813 RVA: 0x0000D5AB File Offset: 0x0000B7AB
		public Select(DataProvider provider)
		{
			base.Provider = provider;
			this.ProviderName = provider.Name;
			base.SQLCommand = "SELECT ";
		}

		/// <summary>
		/// Alls the columns from.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x0600032E RID: 814 RVA: 0x0000D5D4 File Offset: 0x0000B7D4
		public static Select AllColumnsFrom<T>() where T : RecordBase<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			TableSchema.Table schema = t.GetSchema();
			return new Select(schema.Provider)
			{
				FromTables = 
				{
					schema
				}
			};
		}

		/// <summary>
		/// Expressions the specified SQL expression.
		/// </summary>
		/// <param name="sqlExpression">The SQL expression.</param>
		/// <returns></returns>
		// Token: 0x0600032F RID: 815 RVA: 0x0000D60E File Offset: 0x0000B80E
		public Select Expression(string sqlExpression)
		{
			base.Expressions.Add(sqlExpression);
			return this;
		}

		/// <summary>
		/// Tops the specified top.
		/// </summary>
		/// <param name="top">The top.</param>
		/// <returns></returns>
		// Token: 0x06000330 RID: 816 RVA: 0x0000D61D File Offset: 0x0000B81D
		public Select Top(string top)
		{
			if (!top.ToLower().Trim().Contains("top"))
			{
				top = " TOP " + top + " ";
			}
			base.TopSpec = top;
			return this;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000D650 File Offset: 0x0000B850
		public new Select Distinct()
		{
			base.DistinctSpec = " DISTINCT ";
			base.IsDistinct = true;
			return this;
		}
	}
}
