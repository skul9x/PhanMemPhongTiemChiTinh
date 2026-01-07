using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000099 RID: 153
	public class LavaBlastManyManyList : ManyManyList
	{
		/// <summary>
		/// Gets or sets the name of the primary key.
		/// </summary>
		/// <value>The name of the primary key.</value>
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x000287A6 File Offset: 0x000269A6
		// (set) Token: 0x06000881 RID: 2177 RVA: 0x000287AE File Offset: 0x000269AE
		public string PrimaryKeyName
		{
			get
			{
				return this._primaryKeyName;
			}
			set
			{
				this._primaryKeyName = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the foreign value column.
		/// </summary>
		/// <value>The name of the foreign value column.</value>
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x000287B7 File Offset: 0x000269B7
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x000287BF File Offset: 0x000269BF
		public string ForeignValueColumnName
		{
			get
			{
				return this._foreignValueColumnName;
			}
			set
			{
				this._foreignValueColumnName = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the foreign text column.
		/// </summary>
		/// <value>The name of the foreign text column.</value>
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x000287C8 File Offset: 0x000269C8
		// (set) Token: 0x06000885 RID: 2181 RVA: 0x000287D0 File Offset: 0x000269D0
		public string ForeignTextColumnName
		{
			get
			{
				return this._foreignTextColumnName;
			}
			set
			{
				this._foreignTextColumnName = value;
			}
		}

		/// <summary>
		/// Gets or sets the foreign order by.
		/// </summary>
		/// <value>The foreign order by.</value>
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x000287D9 File Offset: 0x000269D9
		// (set) Token: 0x06000887 RID: 2183 RVA: 0x000287E1 File Offset: 0x000269E1
		public string ForeignOrderBy
		{
			get
			{
				return this._foreignOrderBy;
			}
			set
			{
				this._foreignOrderBy = value;
			}
		}

		/// <summary>
		/// Gets or sets the foreign where.
		/// </summary>
		/// <value>The foreign where.</value>
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x000287EA File Offset: 0x000269EA
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x000287F2 File Offset: 0x000269F2
		public string ForeignWhere
		{
			get
			{
				return this._foreignWhere;
			}
			set
			{
				this._foreignWhere = value;
			}
		}

		/// <summary>
		/// Gets or sets the map table fk to primary table.
		/// </summary>
		/// <value>The map table fk to primary table.</value>
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x000287FB File Offset: 0x000269FB
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x00028803 File Offset: 0x00026A03
		public string MapTableFkToPrimaryTable
		{
			get
			{
				return this._mapTableFkToPrimaryTable;
			}
			set
			{
				this._mapTableFkToPrimaryTable = value;
			}
		}

		/// <summary>
		/// Gets or sets the map table fk to foreign table.
		/// </summary>
		/// <value>The map table fk to foreign table.</value>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x0002880C File Offset: 0x00026A0C
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x00028814 File Offset: 0x00026A14
		public string MapTableFkToForeignTable
		{
			get
			{
				return this._mapTableFkToForeignTable;
			}
			set
			{
				this._mapTableFkToForeignTable = value;
			}
		}

		/// <summary>
		/// If the user does not specify any column names, they are inferred from the schema. 
		///
		/// </summary>
		// Token: 0x0600088E RID: 2190 RVA: 0x00028820 File Offset: 0x00026A20
		protected virtual void LoadColumnNames()
		{
			if (string.IsNullOrEmpty(this.PrimaryKeyName))
			{
				TableSchema.Table schema = DataService.GetSchema(base.PrimaryTableName, base.ProviderName);
				this.PrimaryKeyName = ((schema.PrimaryKey == null) ? schema.Columns[0].ColumnName : schema.PrimaryKey.ColumnName);
			}
			if (string.IsNullOrEmpty(this.ForeignValueColumnName) || string.IsNullOrEmpty(this.ForeignTextColumnName))
			{
				TableSchema.Table schema2 = DataService.GetSchema(base.ForeignTableName, base.ProviderName);
				if (string.IsNullOrEmpty(this.ForeignValueColumnName))
				{
					this.ForeignValueColumnName = ((schema2.PrimaryKey == null) ? schema2.Columns[0].ColumnName : schema2.PrimaryKey.ColumnName);
				}
				if (string.IsNullOrEmpty(this.ForeignTextColumnName))
				{
					this.ForeignTextColumnName = schema2.Columns[(schema2.Columns.Count >= 1) ? 1 : 0].ColumnName;
				}
			}
			if (string.IsNullOrEmpty(this._mapTableFkToPrimaryTable) || string.IsNullOrEmpty(this._mapTableFkToForeignTable))
			{
				TableSchema.Table schema3 = DataService.GetSchema(base.MapTableName, base.ProviderName);
				foreach (TableSchema.ForeignKeyTable foreignKeyTable in schema3.ForeignKeys)
				{
					if (string.IsNullOrEmpty(this._mapTableFkToPrimaryTable) && foreignKeyTable.TableName.ToLower() == base.PrimaryTableName.ToLower())
					{
						this._mapTableFkToPrimaryTable = foreignKeyTable.ColumnName;
					}
					else if (string.IsNullOrEmpty(this._mapTableFkToForeignTable) && foreignKeyTable.TableName.ToLower() == base.ForeignTableName.ToLower())
					{
						this._mapTableFkToForeignTable = foreignKeyTable.ColumnName;
					}
				}
			}
		}

		/// <summary>
		/// Selects the elements from the mapped table which are also in the filtered foreign query
		///
		/// </summary>
		/// <param name="provider">the provider</param>
		/// <param name="cmd">The command to which the select from the mapped table will be appended</param>
		// Token: 0x0600088F RID: 2191 RVA: 0x000289F4 File Offset: 0x00026BF4
		protected virtual void BuildMappedElementCommand(DataProvider provider, QueryCommand cmd)
		{
			string text = string.Empty;
			string text2 = Utility.PrefixParameter("id", provider);
			if (!string.IsNullOrEmpty(this.ForeignWhere))
			{
				text += string.Format("INNER JOIN {0} ON {0}.{1}={2}.{1} WHERE {2}.{3}={4} AND {5}", new object[]
				{
					base.ForeignTableName,
					this.ForeignValueColumnName,
					base.MapTableName,
					this.MapTableFkToPrimaryTable,
					text2,
					this.ForeignWhere
				});
			}
			else
			{
				text += string.Format("WHERE {0}={1}", this.MapTableFkToPrimaryTable, text2);
			}
			cmd.CommandSql += string.Format("SELECT {1}.{0} FROM {1} {2}", this.MapTableFkToForeignTable, base.MapTableName, text);
			cmd.Parameters.Add(text2, base.PrimaryKeyValue, DataService.GetSchema(base.PrimaryTableName, base.ProviderName).PrimaryKey.DataType);
		}

		/// <summary>
		/// Builds a filtered and sorted list of elements to be put in the checkboxlist
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000890 RID: 2192 RVA: 0x00028ADC File Offset: 0x00026CDC
		protected virtual QueryCommand BuildForeignQueryCommand()
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(this.ForeignWhere))
			{
				text = text + " WHERE " + this.ForeignWhere;
			}
			if (!string.IsNullOrEmpty(this.ForeignOrderBy))
			{
				text = text + " ORDER BY " + this.ForeignOrderBy;
			}
			return new QueryCommand(string.Format("SELECT {0},{1} FROM {2} {3};", new object[]
			{
				this.ForeignValueColumnName,
				this.ForeignTextColumnName,
				base.ForeignTableName,
				text
			}), base.ProviderName);
		}

		/// <summary>
		/// Called by the ASP.NET page framework to notify server controls that use composition-based implementation to create any child controls they contain in preparation for posting back or rendering.
		/// </summary>
		// Token: 0x06000891 RID: 2193 RVA: 0x00028B6C File Offset: 0x00026D6C
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			this.Items.Clear();
			if (string.IsNullOrEmpty(base.PrimaryKeyValue) || string.IsNullOrEmpty(base.PrimaryTableName) || string.IsNullOrEmpty(base.ProviderName) || string.IsNullOrEmpty(base.MapTableName))
			{
				throw new Exception("Missing a setting. Please be sure to set the PrimaryKeyValue (e.g. 'ProductID', PrimaryTableName (e.g. 'Products'), ProviderName (e.g. 'Northwind'), and MapTableName (e.g. Product_Category_Map)");
			}
			DataProvider instance = DataService.GetInstance(base.ProviderName);
			this.LoadColumnNames();
			QueryCommand cmd = this.BuildForeignQueryCommand();
			this.BuildMappedElementCommand(instance, cmd);
			using (IDataReader reader = DataService.GetReader(cmd))
			{
				while (reader.Read())
				{
					ListItem item = new ListItem(reader[this.ForeignTextColumnName].ToString(), reader[this.ForeignValueColumnName].ToString());
					this.Items.Add(item);
				}
				reader.NextResult();
				while (reader.Read())
				{
					string b = reader[this.MapTableFkToForeignTable].ToString().ToLower();
					foreach (object obj in this.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Value.ToLower() == b)
						{
							listItem.Selected = true;
						}
					}
				}
				reader.Close();
			}
		}

		/// <summary>
		/// Saves this instance.
		/// </summary>
		// Token: 0x06000892 RID: 2194 RVA: 0x00028CE0 File Offset: 0x00026EE0
		public new virtual void Save()
		{
			DataProvider instance = DataService.GetInstance(base.ProviderName);
			this.LoadColumnNames();
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			foreach (object obj in this.Items)
			{
				ListItem listItem = (ListItem)obj;
				dictionary.Add(listItem.Value, listItem.Selected);
			}
			List<string> list = new List<string>();
			QueryCommand cmd = new QueryCommand(string.Empty, base.ProviderName);
			this.BuildMappedElementCommand(instance, cmd);
			using (IDataReader reader = DataService.GetReader(cmd))
			{
				while (reader.Read())
				{
					list.Add(reader[this.MapTableFkToForeignTable].ToString());
				}
				reader.Close();
			}
			QueryCommandCollection queryCommandCollection = new QueryCommandCollection();
			string text = Utility.PrefixParameter("fkID", instance);
			string text2 = Utility.PrefixParameter("pkID", instance);
			foreach (KeyValuePair<string, bool> keyValuePair in dictionary)
			{
				string sql;
				if (keyValuePair.Value && !list.Contains(keyValuePair.Key))
				{
					sql = string.Format("INSERT INTO {0} ({1},{2}) VALUES ({3},{4})", new object[]
					{
						base.MapTableName,
						this.MapTableFkToForeignTable,
						this.MapTableFkToPrimaryTable,
						text,
						text2
					});
				}
				else
				{
					if (keyValuePair.Value || !list.Contains(keyValuePair.Key))
					{
						continue;
					}
					sql = string.Format("DELETE FROM {0} WHERE {1} = {2} AND {3} = {4}", new object[]
					{
						base.MapTableName,
						this.MapTableFkToPrimaryTable,
						text2,
						this.MapTableFkToForeignTable,
						text
					});
				}
				queryCommandCollection.Add(new QueryCommand(sql, base.ProviderName)
				{
					Parameters = 
					{
						{
							text,
							keyValuePair.Key,
							DataService.GetSchema(base.ForeignTableName, base.ProviderName).PrimaryKey.DataType
						},
						{
							text2,
							base.PrimaryKeyValue,
							DataService.GetSchema(base.PrimaryTableName, base.ProviderName).PrimaryKey.DataType
						}
					}
				});
			}
			if (queryCommandCollection.Count > 0)
			{
				DataService.ExecuteTransaction(queryCommandCollection);
			}
		}

		// Token: 0x040003A6 RID: 934
		private string _foreignOrderBy = string.Empty;

		// Token: 0x040003A7 RID: 935
		private string _foreignTextColumnName = string.Empty;

		// Token: 0x040003A8 RID: 936
		private string _foreignValueColumnName = string.Empty;

		// Token: 0x040003A9 RID: 937
		private string _foreignWhere = string.Empty;

		// Token: 0x040003AA RID: 938
		private string _mapTableFkToForeignTable = string.Empty;

		// Token: 0x040003AB RID: 939
		private string _mapTableFkToPrimaryTable = string.Empty;

		// Token: 0x040003AC RID: 940
		private string _primaryKeyName = string.Empty;
	}
}
