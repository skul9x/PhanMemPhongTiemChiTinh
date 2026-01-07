using System;
using System.Collections;
using System.Data;
using System.Data.SqlTypes;
using System.Globalization;
using System.Text;
using MySql.Data.Common;
using MySql.Data.MySqlClient.Properties;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000049 RID: 73
	internal class ISSchemaProvider : SchemaProvider
	{
		// Token: 0x0600037A RID: 890 RVA: 0x00015110 File Offset: 0x00014110
		public ISSchemaProvider(MySqlConnection connection) : base(connection)
		{
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0001511C File Offset: 0x0001411C
		protected override DataTable GetCollections()
		{
			DataTable collections = base.GetCollections();
			object[][] data = new object[][]
			{
				new object[]
				{
					"Views",
					2,
					3
				},
				new object[]
				{
					"ViewColumns",
					3,
					4
				},
				new object[]
				{
					"Procedure Parameters",
					5,
					1
				},
				new object[]
				{
					"Procedures",
					4,
					3
				},
				new object[]
				{
					"Triggers",
					2,
					4
				}
			};
			SchemaProvider.FillTable(collections, data);
			return collections;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00015210 File Offset: 0x00014210
		protected override DataTable GetRestrictions()
		{
			DataTable restrictions = base.GetRestrictions();
			object[][] data = new object[][]
			{
				new object[]
				{
					"Procedure Parameters",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Procedure Parameters",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Procedure Parameters",
					"Name",
					"",
					2
				},
				new object[]
				{
					"Procedure Parameters",
					"Type",
					"",
					3
				},
				new object[]
				{
					"Procedure Parameters",
					"Parameter",
					"",
					4
				},
				new object[]
				{
					"Procedures",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Procedures",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Procedures",
					"Name",
					"",
					2
				},
				new object[]
				{
					"Procedures",
					"Type",
					"",
					3
				},
				new object[]
				{
					"Views",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Views",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Views",
					"Table",
					"",
					2
				},
				new object[]
				{
					"ViewColumns",
					"Database",
					"",
					0
				},
				new object[]
				{
					"ViewColumns",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"ViewColumns",
					"Table",
					"",
					2
				},
				new object[]
				{
					"ViewColumns",
					"Column",
					"",
					3
				},
				new object[]
				{
					"Triggers",
					"Database",
					"",
					0
				},
				new object[]
				{
					"Triggers",
					"Schema",
					"",
					1
				},
				new object[]
				{
					"Triggers",
					"Name",
					"",
					2
				},
				new object[]
				{
					"Triggers",
					"EventObjectTable",
					"",
					3
				}
			};
			SchemaProvider.FillTable(restrictions, data);
			return restrictions;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00015624 File Offset: 0x00014624
		public override DataTable GetDatabases(string[] restrictions)
		{
			DataTable dataTable = this.Query("SCHEMATA", "", new string[]
			{
				"SCHEMA_NAME"
			}, restrictions);
			dataTable.Columns[1].ColumnName = "database_name";
			dataTable.TableName = "Databases";
			return dataTable;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00015678 File Offset: 0x00014678
		public override DataTable GetTables(string[] restrictions)
		{
			DataTable dataTable = this.Query("TABLES", "TABLE_TYPE != 'VIEW'", new string[]
			{
				"TABLE_CATALOG",
				"TABLE_SCHEMA",
				"TABLE_NAME",
				"TABLE_TYPE"
			}, restrictions);
			dataTable.TableName = "Tables";
			return dataTable;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x000156CC File Offset: 0x000146CC
		public override DataTable GetColumns(string[] restrictions)
		{
			DataTable dataTable = this.Query("COLUMNS", null, new string[]
			{
				"TABLE_CATALOG",
				"TABLE_SCHEMA",
				"TABLE_NAME",
				"COLUMN_NAME"
			}, restrictions);
			dataTable.Columns.Remove("CHARACTER_OCTET_LENGTH");
			dataTable.TableName = "Columns";
			return dataTable;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0001572C File Offset: 0x0001472C
		private DataTable GetViews(string[] restrictions)
		{
			DataTable dataTable = this.Query("VIEWS", null, new string[]
			{
				"TABLE_CATALOG",
				"TABLE_SCHEMA",
				"TABLE_NAME"
			}, restrictions);
			dataTable.TableName = "Views";
			return dataTable;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00015774 File Offset: 0x00014774
		private DataTable GetViewColumns(string[] restrictions)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder("SELECT C.* FROM information_schema.columns C");
			stringBuilder2.Append(" JOIN information_schema.views V ");
			stringBuilder2.Append("ON C.table_schema=V.table_schema AND C.table_name=V.table_name ");
			if (restrictions != null && restrictions.Length >= 2 && restrictions[1] != null)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "C.table_schema='{0}' ", new object[]
				{
					restrictions[1]
				});
			}
			if (restrictions != null && restrictions.Length >= 3 && restrictions[2] != null)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("AND ");
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "C.table_name='{0}' ", new object[]
				{
					restrictions[2]
				});
			}
			if (restrictions != null && restrictions.Length == 4 && restrictions[3] != null)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("AND ");
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "C.column_name='{0}' ", new object[]
				{
					restrictions[3]
				});
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, " WHERE {0}", new object[]
				{
					stringBuilder
				});
			}
			DataTable table = this.GetTable(stringBuilder2.ToString());
			table.TableName = "ViewColumns";
			table.Columns[0].ColumnName = "VIEW_CATALOG";
			table.Columns[1].ColumnName = "VIEW_SCHEMA";
			table.Columns[2].ColumnName = "VIEW_NAME";
			return table;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000158E8 File Offset: 0x000148E8
		private DataTable GetTriggers(string[] restrictions)
		{
			DataTable dataTable = this.Query("TRIGGERS", null, new string[]
			{
				"TRIGGER_CATALOG",
				"TRIGGER_SCHEMA",
				"EVENT_OBJECT_TABLE",
				"TRIGGER_NAME"
			}, restrictions);
			dataTable.TableName = "Triggers";
			return dataTable;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00015938 File Offset: 0x00014938
		public override DataTable GetProcedures(string[] restrictions)
		{
			if (this.connection.Settings.UseProcedureBodies)
			{
				return base.GetProcedures(restrictions);
			}
			DataTable dataTable = this.Query("ROUTINES", null, new string[]
			{
				"ROUTINE_CATALOG",
				"ROUTINE_SCHEMA",
				"ROUTINE_NAME",
				"ROUTINE_TYPE"
			}, restrictions);
			dataTable.TableName = "Procedures";
			return dataTable;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x000159A4 File Offset: 0x000149A4
		private DataTable GetProceduresWithParameters(string[] restrictions)
		{
			DataTable procedures = this.GetProcedures(restrictions);
			procedures.Columns.Add("ParameterList", typeof(string));
			foreach (object obj in procedures.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["ParameterList"] = this.GetProcedureParameterLine(dataRow);
			}
			return procedures;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00015A2C File Offset: 0x00014A2C
		private string GetProcedureParameterLine(DataRow isRow)
		{
			string text = "SHOW CREATE {0} `{1}`.`{2}`";
			text = string.Format(text, isRow["ROUTINE_TYPE"], isRow["ROUTINE_SCHEMA"], isRow["ROUTINE_NAME"]);
			MySqlCommand mySqlCommand = new MySqlCommand(text, this.connection);
			string result;
			using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
			{
				mySqlDataReader.Read();
				if (mySqlDataReader.IsDBNull(2))
				{
					result = null;
				}
				else
				{
					string @string = mySqlDataReader.GetString(1);
					string string2 = mySqlDataReader.GetString(2);
					SqlTokenizer sqlTokenizer = new SqlTokenizer(string2);
					sqlTokenizer.AnsiQuotes = (@string.IndexOf("ANSI_QUOTES") != -1);
					sqlTokenizer.BackslashEscapes = (@string.IndexOf("NO_BACKSLASH_ESCAPES") == -1);
					string a = sqlTokenizer.NextToken();
					while (a != "(")
					{
						a = sqlTokenizer.NextToken();
					}
					int num = sqlTokenizer.Index + 1;
					a = sqlTokenizer.NextToken();
					while (a != ")" || sqlTokenizer.Quoted)
					{
						a = sqlTokenizer.NextToken();
						if (a == "(" && !sqlTokenizer.Quoted)
						{
							while (a != ")" || sqlTokenizer.Quoted)
							{
								a = sqlTokenizer.NextToken();
							}
							a = sqlTokenizer.NextToken();
						}
					}
					result = string2.Substring(num, sqlTokenizer.Index - num);
				}
			}
			return result;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00015BB4 File Offset: 0x00014BB4
		private DataTable GetParametersFromIS(string[] restrictions)
		{
			StringBuilder stringBuilder = new StringBuilder("SELECT r.ROUTINE_TYPE, p.* FROM \r\n                INFORMATION_SCHEMA.ROUTINES r, INFORMATION_SCHEMA.PARAMETERS p");
			if (restrictions == null || restrictions.Length < 4 || restrictions[3] == null)
			{
				stringBuilder = new StringBuilder("SELECT * FROM INFORMATION_SCHEMA.PARAMETERS");
			}
			string whereClause = this.GetWhereClause(null, new string[]
			{
				"SPECIFIC_CATALOG",
				"SPECIFIC_SCHEMA",
				"SPECIFIC_NAME",
				"ROUTINE_TYPE",
				"PARAMETER_NAME"
			}, restrictions);
			if (!string.IsNullOrEmpty(whereClause))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " WHERE {0}", new object[]
				{
					whereClause
				});
			}
			DataTable table = this.GetTable(stringBuilder.ToString());
			table.TableName = "Procedure Parameters";
			return table;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00015C60 File Offset: 0x00014C60
		public virtual DataTable GetProcedureParameters(string[] restrictions, DataTable routines)
		{
			if (this.connection.driver.Version.isAtLeast(6, 0, 0))
			{
				return this.GetParametersFromIS(restrictions);
			}
			DataTable dataTable = new DataTable("Procedure Parameters");
			dataTable.Columns.Add("SPECIFIC_CATALOG", typeof(string));
			dataTable.Columns.Add("SPECIFIC_SCHEMA", typeof(string));
			dataTable.Columns.Add("SPECIFIC_NAME", typeof(string));
			dataTable.Columns.Add("ORDINAL_POSITION", typeof(int));
			dataTable.Columns.Add("PARAMETER_MODE", typeof(string));
			dataTable.Columns.Add("PARAMETER_NAME", typeof(string));
			dataTable.Columns.Add("DATA_TYPE", typeof(string));
			dataTable.Columns.Add("CHARACTER_MAXIMUM_LENGTH", typeof(int));
			dataTable.Columns.Add("CHARACTER_OCTET_LENGTH", typeof(int));
			dataTable.Columns.Add("NUMERIC_PRECISION", typeof(byte));
			dataTable.Columns.Add("NUMERIC_SCALE", typeof(int));
			dataTable.Columns.Add("CHARACTER_SET_NAME", typeof(string));
			dataTable.Columns.Add("COLLATION_NAME", typeof(string));
			dataTable.Columns.Add("DTD_IDENTIFIER", typeof(string));
			this.GetParametersFromShowCreate(dataTable, restrictions, routines);
			return dataTable;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00015E24 File Offset: 0x00014E24
		protected override DataTable GetSchemaInternal(string collection, string[] restrictions)
		{
			DataTable schemaInternal = base.GetSchemaInternal(collection, restrictions);
			if (schemaInternal != null)
			{
				return schemaInternal;
			}
			if (collection != null)
			{
				if (collection == "views")
				{
					return this.GetViews(restrictions);
				}
				if (collection == "procedures")
				{
					return this.GetProcedures(restrictions);
				}
				if (collection == "procedures with parameters")
				{
					return this.GetProceduresWithParameters(restrictions);
				}
				if (collection == "procedure parameters")
				{
					return this.GetProcedureParameters(restrictions, null);
				}
				if (collection == "triggers")
				{
					return this.GetTriggers(restrictions);
				}
				if (collection == "viewcolumns")
				{
					return this.GetViewColumns(restrictions);
				}
			}
			return null;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00015ECC File Offset: 0x00014ECC
		private string GetWhereClause(string initial_where, string[] keys, string[] values)
		{
			StringBuilder stringBuilder = new StringBuilder(initial_where);
			if (values != null)
			{
				int num = 0;
				while (num < keys.Length && num < values.Length)
				{
					if (values[num] != null && !(values[num] == string.Empty))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(" AND ");
						}
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} LIKE '{1}'", new object[]
						{
							keys[num],
							values[num]
						});
					}
					num++;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00015F4C File Offset: 0x00014F4C
		private DataTable Query(string table_name, string initial_where, string[] keys, string[] values)
		{
			StringBuilder stringBuilder = new StringBuilder("SELECT * FROM INFORMATION_SCHEMA.");
			stringBuilder.Append(table_name);
			string whereClause = this.GetWhereClause(initial_where, keys, values);
			if (whereClause.Length > 0)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " WHERE {0}", new object[]
				{
					whereClause
				});
			}
			return this.GetTable(stringBuilder.ToString());
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00015FAC File Offset: 0x00014FAC
		private DataTable GetTable(string sql)
		{
			DataTable dataTable = new DataTable();
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(sql, this.connection);
			mySqlDataAdapter.Fill(dataTable);
			return dataTable;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00015FD8 File Offset: 0x00014FD8
		internal void GetParametersFromShowCreate(DataTable parametersTable, string[] restrictions, DataTable routines)
		{
			if (routines == null)
			{
				routines = this.GetSchema("procedures", restrictions);
			}
			MySqlCommand mySqlCommand = this.connection.CreateCommand();
			foreach (object obj in routines.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string commandText = string.Format("SHOW CREATE {0} `{1}`.`{2}`", dataRow["ROUTINE_TYPE"], dataRow["ROUTINE_SCHEMA"], dataRow["ROUTINE_NAME"]);
				mySqlCommand.CommandText = commandText;
				try
				{
					string nameToRestrict = null;
					if (restrictions != null && restrictions.Length == 5 && restrictions[4] != null)
					{
						nameToRestrict = restrictions[4];
					}
					using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
					{
						mySqlDataReader.Read();
						string @string = mySqlDataReader.GetString(2);
						mySqlDataReader.Close();
						this.ParseProcedureBody(parametersTable, @string, dataRow, nameToRestrict);
					}
				}
				catch (SqlNullValueException innerException)
				{
					throw new InvalidOperationException(Resources.UnableToRetrieveSProcData, innerException);
				}
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00016100 File Offset: 0x00015100
		private void ParseProcedureBody(DataTable parametersTable, string body, DataRow row, string nameToRestrict)
		{
			ArrayList arrayList = new ArrayList(new string[]
			{
				"IN",
				"OUT",
				"INOUT"
			});
			string text = row["SQL_MODE"].ToString();
			int num = 1;
			SqlTokenizer sqlTokenizer = new SqlTokenizer(body);
			sqlTokenizer.AnsiQuotes = (text.IndexOf("ANSI_QUOTES") != -1);
			sqlTokenizer.BackslashEscapes = (text.IndexOf("NO_BACKSLASH_ESCAPES") == -1);
			string text2 = sqlTokenizer.NextToken();
			while (text2 != "(")
			{
				if (string.Compare(text2, "FUNCTION", true) == 0 && nameToRestrict == null)
				{
					parametersTable.Rows.Add(parametersTable.NewRow());
					ISSchemaProvider.InitParameterRow(row, parametersTable.Rows[0]);
				}
				text2 = sqlTokenizer.NextToken();
			}
			text2 = sqlTokenizer.NextToken();
			while (text2 != ")")
			{
				DataRow dataRow = parametersTable.NewRow();
				ISSchemaProvider.InitParameterRow(row, dataRow);
				dataRow["ORDINAL_POSITION"] = num++;
				string text3 = text2.ToUpper(CultureInfo.InvariantCulture);
				if (!sqlTokenizer.Quoted && arrayList.Contains(text3))
				{
					dataRow["PARAMETER_MODE"] = text3;
					text2 = sqlTokenizer.NextToken();
				}
				dataRow["PARAMETER_NAME"] = text2;
				text2 = this.ParseDataType(dataRow, sqlTokenizer);
				if (text2 == ",")
				{
					text2 = sqlTokenizer.NextToken();
				}
				if (nameToRestrict == null || string.Compare(dataRow["PARAMETER_NAME"].ToString(), nameToRestrict, true) == 0)
				{
					parametersTable.Rows.Add(dataRow);
				}
			}
			text2 = sqlTokenizer.NextToken().ToLower(CultureInfo.InvariantCulture);
			if (string.Compare(text2, "returns", true) == 0)
			{
				DataRow dataRow2 = parametersTable.Rows[0];
				dataRow2["PARAMETER_NAME"] = "RETURN_VALUE";
				this.ParseDataType(dataRow2, sqlTokenizer);
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000162F4 File Offset: 0x000152F4
		private static void InitParameterRow(DataRow procedure, DataRow parameter)
		{
			parameter["SPECIFIC_CATALOG"] = null;
			parameter["SPECIFIC_SCHEMA"] = procedure["ROUTINE_SCHEMA"];
			parameter["SPECIFIC_NAME"] = procedure["ROUTINE_NAME"];
			parameter["PARAMETER_MODE"] = "IN";
			parameter["ORDINAL_POSITION"] = 0;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0001635C File Offset: 0x0001535C
		private string ParseDataType(DataRow row, SqlTokenizer tokenizer)
		{
			StringBuilder stringBuilder = new StringBuilder(tokenizer.NextToken().ToUpper(CultureInfo.InvariantCulture));
			row["DATA_TYPE"] = stringBuilder.ToString();
			string text = row["DATA_TYPE"].ToString();
			string text2 = tokenizer.NextToken();
			if (tokenizer.IsSize)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "({0})", new object[]
				{
					text2
				});
				if (text != "ENUM" && text != "SET")
				{
					ISSchemaProvider.ParseDataTypeSize(row, text2);
				}
				text2 = tokenizer.NextToken();
			}
			else
			{
				stringBuilder.Append(ISSchemaProvider.GetDataTypeDefaults(text, row));
			}
			while (text2 != ")" && text2 != "," && string.Compare(text2, "begin", true) != 0)
			{
				if (string.Compare(text2, "CHARACTER", true) != 0 && string.Compare(text2, "BINARY", true) != 0)
				{
					if (string.Compare(text2, "SET", true) == 0 || string.Compare(text2, "CHARSET", true) == 0)
					{
						row["CHARACTER_SET_NAME"] = tokenizer.NextToken();
					}
					else if (string.Compare(text2, "ASCII", true) == 0)
					{
						row["CHARACTER_SET_NAME"] = "latin1";
					}
					else if (string.Compare(text2, "UNICODE", true) == 0)
					{
						row["CHARACTER_SET_NAME"] = "ucs2";
					}
					else if (string.Compare(text2, "COLLATE", true) == 0)
					{
						row["COLLATION_NAME"] = tokenizer.NextToken();
					}
					else
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " {0}", new object[]
						{
							text2
						});
					}
				}
				text2 = tokenizer.NextToken();
			}
			if (stringBuilder.Length > 0)
			{
				row["DTD_IDENTIFIER"] = stringBuilder.ToString();
			}
			if (row["COLLATION_NAME"].ToString().Length == 0)
			{
				row["COLLATION_NAME"] = CharSetMap.GetDefaultCollation(row["CHARACTER_SET_NAME"].ToString(), this.connection);
			}
			if (row["CHARACTER_MAXIMUM_LENGTH"] != DBNull.Value)
			{
				row["CHARACTER_OCTET_LENGTH"] = CharSetMap.GetMaxLength(row["CHARACTER_SET_NAME"].ToString(), this.connection) * (int)row["CHARACTER_MAXIMUM_LENGTH"];
			}
			return text2;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x000165BC File Offset: 0x000155BC
		private static string GetDataTypeDefaults(string type, DataRow row)
		{
			string format = "({0},{1})";
			if (MetaData.IsNumericType(type) && row["NUMERIC_PRECISION"].ToString().Length == 0)
			{
				row["NUMERIC_PRECISION"] = 10;
				row["NUMERIC_SCALE"] = 0;
				if (!MetaData.SupportScale(type))
				{
					format = "({0})";
				}
				return string.Format(format, row["NUMERIC_PRECISION"], row["NUMERIC_SCALE"]);
			}
			return string.Empty;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00016644 File Offset: 0x00015644
		private static void ParseDataTypeSize(DataRow row, string size)
		{
			size = size.Trim(new char[]
			{
				'(',
				')'
			});
			string[] array = size.Split(new char[]
			{
				','
			});
			if (!MetaData.IsNumericType(row["DATA_TYPE"].ToString()))
			{
				row["CHARACTER_MAXIMUM_LENGTH"] = int.Parse(array[0]);
				return;
			}
			row["NUMERIC_PRECISION"] = int.Parse(array[0]);
			if (array.Length == 2)
			{
				row["NUMERIC_SCALE"] = int.Parse(array[1]);
			}
		}
	}
}
