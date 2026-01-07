using System;
using System.Linq;
using System.Xml.Serialization;
using DbLinq.Vendor;

namespace DbMetal.Schema
{
	// Token: 0x02000021 RID: 33
	[XmlRoot("Database", Namespace = "http://schemas.microsoft.com/linqtosql/dbml/2007", IsNullable = false)]
	public class DbmlRename : INameAliases
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0000BD1C File Offset: 0x00009F1C
		// (set) Token: 0x06000149 RID: 329 RVA: 0x0000BD33 File Offset: 0x00009F33
		[XmlNamespaceDeclarations]
		public XmlSerializerNamespaces XmlNamespaceDeclarations { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600014A RID: 330 RVA: 0x0000BD3C File Offset: 0x00009F3C
		// (set) Token: 0x0600014B RID: 331 RVA: 0x0000BD53 File Offset: 0x00009F53
		[XmlAttribute("Name")]
		public string Name { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000BD5C File Offset: 0x00009F5C
		// (set) Token: 0x0600014D RID: 333 RVA: 0x0000BD73 File Offset: 0x00009F73
		[XmlAttribute("Class")]
		public string Class { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000BD7C File Offset: 0x00009F7C
		// (set) Token: 0x0600014F RID: 335 RVA: 0x0000BD93 File Offset: 0x00009F93
		[XmlElement("Table")]
		public DbmlRename.Table[] Tables { get; set; }

		// Token: 0x06000150 RID: 336 RVA: 0x0000BDC8 File Offset: 0x00009FC8
		protected DbmlRename.Table GetTable(string table, string schema)
		{
			string qualifiedName;
			if (!string.IsNullOrEmpty(schema))
			{
				qualifiedName = string.Format("{0}.{1}", schema, table);
			}
			else
			{
				qualifiedName = table;
			}
			return (from t in this.Tables
			where t.Name == qualifiedName
			select t).SingleOrDefault<DbmlRename.Table>();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000BE50 File Offset: 0x0000A050
		protected DbmlRename.Column GetColumn(string column, string table, string schema)
		{
			DbmlRename.Table table2 = this.GetTable(table, schema);
			DbmlRename.Column result;
			if (table2 == null || table2.Type == null || table2.Type.Columns == null)
			{
				result = null;
			}
			else
			{
				result = (from c in table2.Type.Columns
				where c.Name == column
				select c).SingleOrDefault<DbmlRename.Column>();
			}
			return result;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000BEC0 File Offset: 0x0000A0C0
		public string GetTableTypeAlias(string table, string schema)
		{
			DbmlRename.Table table2 = this.GetTable(table, schema);
			string result;
			if (table2 == null || table2.Type == null)
			{
				result = null;
			}
			else
			{
				result = table2.Type.Name;
			}
			return result;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000BF00 File Offset: 0x0000A100
		public string GetTableMemberAlias(string table, string schema)
		{
			DbmlRename.Table table2 = this.GetTable(table, schema);
			string result;
			if (table2 == null)
			{
				result = null;
			}
			else
			{
				result = table2.Member;
			}
			return result;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000BF30 File Offset: 0x0000A130
		public string GetColumnMemberAlias(string column, string table, string schema)
		{
			DbmlRename.Column column2 = this.GetColumn(column, table, schema);
			string result;
			if (column2 == null)
			{
				result = null;
			}
			else
			{
				result = column2.Member;
			}
			return result;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000BF64 File Offset: 0x0000A164
		public string GetColumnForcedType(string column, string table, string schema)
		{
			DbmlRename.Column column2 = this.GetColumn(column, table, schema);
			string result;
			if (column2 == null)
			{
				result = null;
			}
			else
			{
				result = column2.Type;
			}
			return result;
		}

		// Token: 0x02000022 RID: 34
		public class Table
		{
			// Token: 0x17000047 RID: 71
			// (get) Token: 0x06000157 RID: 343 RVA: 0x0000BFA0 File Offset: 0x0000A1A0
			// (set) Token: 0x06000158 RID: 344 RVA: 0x0000BFB7 File Offset: 0x0000A1B7
			[XmlAttribute("Name")]
			public string Name { get; set; }

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x06000159 RID: 345 RVA: 0x0000BFC0 File Offset: 0x0000A1C0
			// (set) Token: 0x0600015A RID: 346 RVA: 0x0000BFD7 File Offset: 0x0000A1D7
			[XmlAttribute("Member")]
			public string Member { get; set; }

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x0600015B RID: 347 RVA: 0x0000BFE0 File Offset: 0x0000A1E0
			// (set) Token: 0x0600015C RID: 348 RVA: 0x0000BFF7 File Offset: 0x0000A1F7
			[XmlElement("Type")]
			public DbmlRename.Type Type { get; set; }
		}

		// Token: 0x02000023 RID: 35
		public class Type
		{
			// Token: 0x1700004A RID: 74
			// (get) Token: 0x0600015E RID: 350 RVA: 0x0000C008 File Offset: 0x0000A208
			// (set) Token: 0x0600015F RID: 351 RVA: 0x0000C01F File Offset: 0x0000A21F
			[XmlAttribute("Name")]
			public string Name { get; set; }

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x06000160 RID: 352 RVA: 0x0000C028 File Offset: 0x0000A228
			// (set) Token: 0x06000161 RID: 353 RVA: 0x0000C03F File Offset: 0x0000A23F
			[XmlElement("Column")]
			public DbmlRename.Column[] Columns { get; set; }
		}

		// Token: 0x02000024 RID: 36
		public class Column
		{
			// Token: 0x1700004C RID: 76
			// (get) Token: 0x06000163 RID: 355 RVA: 0x0000C050 File Offset: 0x0000A250
			// (set) Token: 0x06000164 RID: 356 RVA: 0x0000C067 File Offset: 0x0000A267
			[XmlAttribute("Name")]
			public string Name { get; set; }

			// Token: 0x1700004D RID: 77
			// (get) Token: 0x06000165 RID: 357 RVA: 0x0000C070 File Offset: 0x0000A270
			// (set) Token: 0x06000166 RID: 358 RVA: 0x0000C087 File Offset: 0x0000A287
			[XmlAttribute("Member")]
			public string Member { get; set; }

			// Token: 0x1700004E RID: 78
			// (get) Token: 0x06000167 RID: 359 RVA: 0x0000C090 File Offset: 0x0000A290
			// (set) Token: 0x06000168 RID: 360 RVA: 0x0000C0A7 File Offset: 0x0000A2A7
			[XmlAttribute("Storage")]
			public string Storage { get; set; }

			// Token: 0x1700004F RID: 79
			// (get) Token: 0x06000169 RID: 361 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
			// (set) Token: 0x0600016A RID: 362 RVA: 0x0000C0C7 File Offset: 0x0000A2C7
			[XmlAttribute("Type")]
			public string Type { get; set; }
		}
	}
}
