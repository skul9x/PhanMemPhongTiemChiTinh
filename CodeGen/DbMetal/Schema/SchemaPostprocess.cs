using System;
using System.Collections.Generic;
using DbLinq.Schema.Dbml;

namespace DbMetal.Schema
{
	// Token: 0x02000027 RID: 39
	public class SchemaPostprocess
	{
		// Token: 0x06000174 RID: 372 RVA: 0x0000C35C File Offset: 0x0000A55C
		public static void PostProcess_DB(Database schema)
		{
			if (schema != null)
			{
				foreach (Table table in schema.Tables)
				{
					SchemaPostprocess.PostProcess_Table(table);
				}
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000C3C4 File Offset: 0x0000A5C4
		public static void PostProcess_Table(Table table)
		{
			foreach (Column column in table.Type.Columns)
			{
				if (column.Member == table.Type.Name)
				{
					column.Member = "Contents";
				}
			}
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			foreach (Association association in table.Type.Associations)
			{
				if (association.Member == table.Type.Name)
				{
					string str = association.ThisKey ?? "_TODO_L35";
					association.Member = str + association.Member;
				}
				if (dictionary.ContainsKey(association.Member))
				{
					Association association2 = association;
					association2.Member = association2.Member + "_" + association.Name;
				}
				dictionary[association.Member] = true;
			}
		}
	}
}
