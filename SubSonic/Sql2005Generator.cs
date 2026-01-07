using System;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000090 RID: 144
	public class Sql2005Generator : ANSISqlGenerator
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Sql2005Generator" /> class.
		/// </summary>
		/// <param name="query">The query.</param>
		// Token: 0x060007E0 RID: 2016 RVA: 0x000255DF File Offset: 0x000237DF
		public Sql2005Generator(SqlQuery query) : base(query)
		{
		}

		/// <summary>
		/// Builds the paged select statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060007E1 RID: 2017 RVA: 0x000255E8 File Offset: 0x000237E8
		public override string BuildPagedSelectStatement()
		{
			SqlQuery query = this.query;
			string text = "*";
			string str = this.GetSelectColumns()[0];
			string text2 = this.GenerateCommandLine();
			string text3 = text2.Replace("SELECT", string.Empty);
			string text4 = this.GenerateFromList();
			string text5 = this.GenerateJoins();
			string text6 = this.GenerateWhere();
			string text7 = this.GenerateOrderBy();
			if (string.IsNullOrEmpty(text7.Trim()))
			{
				text7 = " ORDER BY " + str;
			}
			if (query.Aggregates.Count > 0)
			{
				text5 += this.GenerateGroupBy();
			}
			if (!string.IsNullOrEmpty(query.TopSpec))
			{
				text3 = text3.Replace(query.TopSpec, string.Empty).Trim();
				text = string.Concat(new string[]
				{
					string.Format("{0} {1}", query.TopSpec, text)
				});
			}
			int num = (query.CurrentPage - 1) * query.PageSize + 1;
			int num2 = query.CurrentPage * query.PageSize;
			return string.Format("\r\nSELECT {7}\r\nFROM     (SELECT ROW_NUMBER() OVER ({1}) AS Row, \r\n{0} \r\n{2}\r\n{3}\r\n{4}\r\n)\r\n            AS PagedResults\r\nWHERE  Row >= {5} AND Row <= {6}", new object[]
			{
				text3,
				text7,
				text4,
				text5,
				text6,
				num,
				num2,
				text
			});
		}

		// Token: 0x04000373 RID: 883
		private const string PAGING_SQL = "\r\nSELECT {7}\r\nFROM     (SELECT ROW_NUMBER() OVER ({1}) AS Row, \r\n{0} \r\n{2}\r\n{3}\r\n{4}\r\n)\r\n            AS PagedResults\r\nWHERE  Row >= {5} AND Row <= {6}";
	}
}
