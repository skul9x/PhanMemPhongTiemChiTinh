using System;
using System.Data;
using System.Web.UI.WebControls;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the ManyManyList class
	/// </summary>
	// Token: 0x02000043 RID: 67
	public class ManyManyList : CheckBoxList
	{
		/// <summary>
		/// Gets or sets the name of the map table.
		/// </summary>
		/// <value>The name of the map table.</value>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0000DA0C File Offset: 0x0000BC0C
		// (set) Token: 0x06000339 RID: 825 RVA: 0x0000DA14 File Offset: 0x0000BC14
		public string MapTableName
		{
			get
			{
				return this.mapTableName;
			}
			set
			{
				this.mapTableName = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the primary table.
		/// </summary>
		/// <value>The name of the primary table.</value>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000DA1D File Offset: 0x0000BC1D
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0000DA25 File Offset: 0x0000BC25
		public string PrimaryTableName
		{
			get
			{
				return this.primaryTableName;
			}
			set
			{
				this.primaryTableName = value;
			}
		}

		/// <summary>
		/// Gets or sets the primary key value.
		/// </summary>
		/// <value>The primary key value.</value>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000DA2E File Offset: 0x0000BC2E
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0000DA36 File Offset: 0x0000BC36
		public string PrimaryKeyValue
		{
			get
			{
				return this.primaryKeyValue;
			}
			set
			{
				this.primaryKeyValue = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the foreign table.
		/// </summary>
		/// <value>The name of the foreign table.</value>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600033E RID: 830 RVA: 0x0000DA3F File Offset: 0x0000BC3F
		// (set) Token: 0x0600033F RID: 831 RVA: 0x0000DA47 File Offset: 0x0000BC47
		public string ForeignTableName
		{
			get
			{
				return this.foreignTableName;
			}
			set
			{
				this.foreignTableName = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the provider.
		/// </summary>
		/// <value>The name of the provider.</value>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000DA50 File Offset: 0x0000BC50
		// (set) Token: 0x06000341 RID: 833 RVA: 0x0000DA75 File Offset: 0x0000BC75
		public string ProviderName
		{
			get
			{
				if (string.IsNullOrEmpty(this.providerName))
				{
					this.providerName = DataService.Provider.Name;
				}
				return this.providerName;
			}
			set
			{
				this.providerName = value;
			}
		}

		/// <summary>
		/// Gets or sets the foreign text field.
		/// </summary>
		/// <value>The foreign text field.</value>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0000DA7E File Offset: 0x0000BC7E
		// (set) Token: 0x06000343 RID: 835 RVA: 0x0000DA86 File Offset: 0x0000BC86
		public string ForeignTextField
		{
			get
			{
				return this.foreignTextField;
			}
			set
			{
				this.foreignTextField = value;
			}
		}

		/// <summary>
		/// Called by the ASP.NET page framework to notify server controls that use composition-based implementation to create any child controls they contain in preparation for posting back or rendering.
		/// </summary>
		// Token: 0x06000344 RID: 836 RVA: 0x0000DA90 File Offset: 0x0000BC90
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			this.Items.Clear();
			if (string.IsNullOrEmpty(this.primaryKeyValue) || string.IsNullOrEmpty(this.primaryTableName) || string.IsNullOrEmpty(this.mapTableName))
			{
				throw new Exception("Missing a setting. Please be sure to set the PrimaryKeyValue (e.g. 'ProductID', PrimaryTableName (e.g. 'Products'), and MapTableName (e.g. Product_Category_Map)");
			}
			DataProvider instance = DataService.GetInstance(this.providerName);
			TableSchema.Table schema = DataService.GetSchema(this.foreignTableName, this.providerName, TableType.Table);
			TableSchema.Table schema2 = DataService.GetSchema(this.primaryTableName, this.providerName, TableType.Table);
			string columnName = schema.PrimaryKey.ColumnName;
			string columnName2 = schema.Columns[1].ColumnName;
			if (!string.IsNullOrEmpty(this.ForeignTextField))
			{
				if (!schema.Columns.Contains(this.ForeignTextField))
				{
					throw new Exception("Invalid ForeignTextField. Please be sure to set the value to a field name from " + this.foreignTableName);
				}
				columnName2 = this.ForeignTextField;
			}
			string text = Utility.PrefixParameter("id", instance);
			QueryCommand queryCommand = new QueryCommand(string.Concat(new string[]
			{
				"SELECT ",
				columnName,
				",",
				columnName2,
				" FROM ",
				this.foreignTableName,
				";"
			}), this.providerName);
			QueryCommand queryCommand2 = queryCommand;
			string commandSql = queryCommand2.CommandSql;
			queryCommand2.CommandSql = string.Concat(new string[]
			{
				commandSql,
				"SELECT ",
				columnName,
				" FROM ",
				this.mapTableName,
				" WHERE ",
				schema2.PrimaryKey.ColumnName,
				" = ",
				text
			});
			queryCommand.Parameters.Add(text, this.primaryKeyValue, schema2.PrimaryKey.DataType);
			using (IDataReader reader = DataService.GetReader(queryCommand))
			{
				while (reader.Read())
				{
					ListItem item = new ListItem(reader[1].ToString(), reader[0].ToString());
					this.Items.Add(item);
				}
				reader.NextResult();
				while (reader.Read())
				{
					string stringB = reader[columnName].ToString().ToLower();
					foreach (object obj in this.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (Utility.IsMatch(listItem.Value, stringB))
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
		// Token: 0x06000345 RID: 837 RVA: 0x0000DD4C File Offset: 0x0000BF4C
		public void Save()
		{
			QueryCommandCollection queryCommandCollection = new QueryCommandCollection();
			DataProvider instance = DataService.GetInstance(this.providerName);
			TableSchema.Table schema = DataService.GetSchema(this.foreignTableName, this.providerName, TableType.Table);
			TableSchema.Table schema2 = DataService.GetSchema(this.primaryTableName, this.providerName, TableType.Table);
			string columnName = schema.PrimaryKey.ColumnName;
			string columnName2 = schema2.PrimaryKey.ColumnName;
			string text = Utility.PrefixParameter("id", instance);
			QueryCommand queryCommand = new QueryCommand(string.Concat(new string[]
			{
				"DELETE FROM ",
				this.mapTableName,
				" WHERE ",
				columnName2,
				" = ",
				text
			}), this.providerName);
			queryCommand.AddParameter(text, this.primaryKeyValue, DbType.AnsiString);
			queryCommandCollection.Add(queryCommand);
			string text2 = Utility.PrefixParameter("fkID", instance);
			string text3 = Utility.PrefixParameter("pkID", instance);
			foreach (object obj in this.Items)
			{
				ListItem listItem = (ListItem)obj;
				if (listItem.Selected)
				{
					string sql = string.Concat(new string[]
					{
						"INSERT INTO ",
						this.mapTableName,
						" (",
						columnName,
						", ",
						columnName2,
						") VALUES (",
						text2,
						",",
						text3,
						")"
					});
					queryCommandCollection.Add(new QueryCommand(sql, this.providerName)
					{
						Parameters = 
						{
							{
								text2,
								listItem.Value,
								schema.PrimaryKey.DataType
							},
							{
								text3,
								this.primaryKeyValue,
								schema2.PrimaryKey.DataType
							}
						}
					});
				}
			}
			DataService.ExecuteTransaction(queryCommandCollection);
		}

		// Token: 0x040001EC RID: 492
		private string foreignTableName = string.Empty;

		// Token: 0x040001ED RID: 493
		private string foreignTextField = string.Empty;

		// Token: 0x040001EE RID: 494
		private string mapTableName = string.Empty;

		// Token: 0x040001EF RID: 495
		private string primaryKeyValue = "0";

		// Token: 0x040001F0 RID: 496
		private string primaryTableName = string.Empty;

		// Token: 0x040001F1 RID: 497
		private string providerName = string.Empty;
	}
}
