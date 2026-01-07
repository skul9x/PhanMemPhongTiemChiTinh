using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using DbLinq.Vendor;

namespace DbMetal.Schema
{
	// Token: 0x0200000D RID: 13
	public class TableAlias
	{
		// Token: 0x0600008C RID: 140 RVA: 0x000089FC File Offset: 0x00006BFC
		public static TableAlias.Renamings Load(string fileName)
		{
			TableAlias.Renamings result;
			using (FileStream fileStream = File.OpenRead(fileName))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(TableAlias.Renamings));
				TableAlias.Renamings renamings = (TableAlias.Renamings)xmlSerializer.Deserialize(fileStream);
				result = renamings;
			}
			return result;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00008A58 File Offset: 0x00006C58
		public static IDictionary<string, string> Load(string fileName, Parameters parameters)
		{
			if (!File.Exists(fileName))
			{
				throw new ArgumentException("Renames file missing:" + parameters.Aliases);
			}
			Console.WriteLine("Loading renames file: " + fileName);
			TableAlias.Renamings renamings = TableAlias.Load(parameters.Aliases);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (TableAlias.Renaming renaming in renamings.Arr)
			{
				dictionary[renaming.old] = renaming.@new;
			}
			return dictionary;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00008B0C File Offset: 0x00006D0C
		public static IDictionary<string, string> Load(Parameters parameters)
		{
			IDictionary<string, string> result;
			if (parameters.Aliases == null)
			{
				result = new Dictionary<string, string>();
			}
			else
			{
				result = TableAlias.Load(parameters.Aliases, parameters);
			}
			return result;
		}

		// Token: 0x0200000E RID: 14
		public class Renamings : INameAliases
		{
			// Token: 0x06000090 RID: 144 RVA: 0x00008B90 File Offset: 0x00006D90
			protected string GetAlias(string name)
			{
				return (from r in this.Arr
				where r.old == name
				select r.@new).SingleOrDefault<string>();
			}

			// Token: 0x06000091 RID: 145 RVA: 0x00008BF0 File Offset: 0x00006DF0
			public string GetTableTypeAlias(string table, string schema)
			{
				return this.GetAlias(table);
			}

			// Token: 0x06000092 RID: 146 RVA: 0x00008C0C File Offset: 0x00006E0C
			public string GetTableMemberAlias(string table, string schema)
			{
				return null;
			}

			// Token: 0x06000093 RID: 147 RVA: 0x00008C20 File Offset: 0x00006E20
			public string GetColumnMemberAlias(string column, string table, string schema)
			{
				return this.GetAlias(column);
			}

			// Token: 0x06000094 RID: 148 RVA: 0x00008C3C File Offset: 0x00006E3C
			public string GetColumnForcedType(string column, string table, string schema)
			{
				return this.GetAlias(column);
			}

			// Token: 0x0400001D RID: 29
			[XmlElement("Renaming")]
			public readonly List<TableAlias.Renaming> Arr = new List<TableAlias.Renaming>();
		}

		// Token: 0x0200000F RID: 15
		public class Renaming
		{
			// Token: 0x0400001F RID: 31
			[XmlAttribute]
			public string old;

			// Token: 0x04000020 RID: 32
			[XmlAttribute]
			public string @new;
		}
	}
}
