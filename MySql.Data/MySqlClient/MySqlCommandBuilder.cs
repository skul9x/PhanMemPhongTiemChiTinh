using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Text;
using MySql.Data.MySqlClient.Properties;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200001E RID: 30
	[ToolboxItem(false)]
	[DesignerCategory("Code")]
	public sealed class MySqlCommandBuilder : DbCommandBuilder
	{
		// Token: 0x06000144 RID: 324 RVA: 0x0000A6F8 File Offset: 0x000096F8
		public MySqlCommandBuilder()
		{
			this.QuotePrefix = (this.QuoteSuffix = "`");
			this.ReturnGeneratedIdentifiers = true;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000A726 File Offset: 0x00009726
		public MySqlCommandBuilder(MySqlDataAdapter adapter) : this()
		{
			this.DataAdapter = adapter;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000146 RID: 326 RVA: 0x0000A735 File Offset: 0x00009735
		// (set) Token: 0x06000147 RID: 327 RVA: 0x0000A742 File Offset: 0x00009742
		public new MySqlDataAdapter DataAdapter
		{
			get
			{
				return (MySqlDataAdapter)base.DataAdapter;
			}
			set
			{
				base.DataAdapter = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0000A74B File Offset: 0x0000974B
		// (set) Token: 0x06000149 RID: 329 RVA: 0x0000A753 File Offset: 0x00009753
		public bool ReturnGeneratedIdentifiers
		{
			get
			{
				return this.returnGeneratedIds;
			}
			set
			{
				this.returnGeneratedIds = value;
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000A75C File Offset: 0x0000975C
		public static void DeriveParameters(MySqlCommand command)
		{
			if (!command.Connection.driver.Version.isAtLeast(5, 0, 0))
			{
				throw new MySqlException("DeriveParameters is not supported on MySQL versions prior to 5.0");
			}
			string text = command.CommandText;
			if (text.IndexOf(".") == -1)
			{
				text = command.Connection.Database + "." + text;
			}
			DataSet procedure = command.Connection.ProcedureCache.GetProcedure(command.Connection, text);
			DataTable dataTable = procedure.Tables["Procedure Parameters"];
			DataTable dataTable2 = procedure.Tables["Procedures"];
			command.Parameters.Clear();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				MySqlParameter mySqlParameter = new MySqlParameter();
				mySqlParameter.ParameterName = string.Format("@{0}", dataRow["PARAMETER_NAME"]);
				mySqlParameter.Direction = MySqlCommandBuilder.GetDirection(dataRow);
				bool unsigned = StoredProcedure.GetFlags(dataRow["DTD_IDENTIFIER"].ToString()).IndexOf("UNSIGNED") != -1;
				bool realAsFloat = dataTable2.Rows[0]["SQL_MODE"].ToString().IndexOf("REAL_AS_FLOAT") != -1;
				mySqlParameter.MySqlDbType = MetaData.NameToType(dataRow["DATA_TYPE"].ToString(), unsigned, realAsFloat, command.Connection);
				if (!dataRow["CHARACTER_MAXIMUM_LENGTH"].Equals(DBNull.Value))
				{
					mySqlParameter.Size = (int)dataRow["CHARACTER_MAXIMUM_LENGTH"];
				}
				if (!dataRow["NUMERIC_PRECISION"].Equals(DBNull.Value))
				{
					mySqlParameter.Precision = (byte)dataRow["NUMERIC_PRECISION"];
				}
				if (!dataRow["NUMERIC_SCALE"].Equals(DBNull.Value))
				{
					mySqlParameter.Scale = (byte)((int)dataRow["NUMERIC_SCALE"]);
				}
				command.Parameters.Add(mySqlParameter);
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000A9B0 File Offset: 0x000099B0
		private static ParameterDirection GetDirection(DataRow row)
		{
			string a = row["PARAMETER_MODE"].ToString();
			if (Convert.ToInt32(row["ORDINAL_POSITION"]) == 0)
			{
				return ParameterDirection.ReturnValue;
			}
			if (a == "IN")
			{
				return ParameterDirection.Input;
			}
			if (a == "OUT")
			{
				return ParameterDirection.Output;
			}
			return ParameterDirection.InputOutput;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000AA03 File Offset: 0x00009A03
		public new MySqlCommand GetDeleteCommand()
		{
			return (MySqlCommand)base.GetDeleteCommand();
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000AA10 File Offset: 0x00009A10
		public new MySqlCommand GetUpdateCommand()
		{
			return (MySqlCommand)base.GetUpdateCommand();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000AA1D File Offset: 0x00009A1D
		public new MySqlCommand GetInsertCommand()
		{
			return (MySqlCommand)base.GetInsertCommand(false);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000AA2B File Offset: 0x00009A2B
		public override void RefreshSchema()
		{
			base.RefreshSchema();
			this.finalSelect = null;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000AA3C File Offset: 0x00009A3C
		public override string QuoteIdentifier(string unquotedIdentifier)
		{
			if (unquotedIdentifier == null)
			{
				throw new ArgumentNullException("unquotedIdentifier");
			}
			if (unquotedIdentifier.StartsWith(this.QuotePrefix) && unquotedIdentifier.EndsWith(this.QuoteSuffix))
			{
				return unquotedIdentifier;
			}
			unquotedIdentifier = unquotedIdentifier.Replace(this.QuotePrefix, this.QuotePrefix + this.QuotePrefix);
			return string.Format("{0}{1}{2}", this.QuotePrefix, unquotedIdentifier, this.QuoteSuffix);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000AAAC File Offset: 0x00009AAC
		public override string UnquoteIdentifier(string quotedIdentifier)
		{
			if (quotedIdentifier == null)
			{
				throw new ArgumentNullException("quotedIdentifier");
			}
			if (!quotedIdentifier.StartsWith(this.QuotePrefix) || !quotedIdentifier.EndsWith(this.QuoteSuffix))
			{
				return quotedIdentifier;
			}
			if (quotedIdentifier.StartsWith(this.QuotePrefix))
			{
				quotedIdentifier = quotedIdentifier.Substring(1);
			}
			if (quotedIdentifier.EndsWith(this.QuoteSuffix))
			{
				quotedIdentifier = quotedIdentifier.Substring(0, quotedIdentifier.Length - 1);
			}
			quotedIdentifier = quotedIdentifier.Replace(this.QuotePrefix + this.QuotePrefix, this.QuotePrefix);
			return quotedIdentifier;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000AB3C File Offset: 0x00009B3C
		protected override string GetParameterName(string parameterName)
		{
			StringBuilder stringBuilder = new StringBuilder(parameterName);
			stringBuilder.Replace(" ", "");
			stringBuilder.Replace("/", "_per_");
			stringBuilder.Replace("-", "_");
			stringBuilder.Replace(")", "_cb_");
			stringBuilder.Replace("(", "_ob_");
			stringBuilder.Replace("%", "_pct_");
			stringBuilder.Replace("<", "_lt_");
			stringBuilder.Replace(">", "_gt_");
			stringBuilder.Replace(".", "_pt_");
			return string.Format("@{0}", stringBuilder.ToString());
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000ABF9 File Offset: 0x00009BF9
		protected override DbCommand InitializeCommand(DbCommand command)
		{
			return base.InitializeCommand(command);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000AC02 File Offset: 0x00009C02
		protected override void ApplyParameterInfo(DbParameter parameter, DataRow row, StatementType statementType, bool whereClause)
		{
			((MySqlParameter)parameter).MySqlDbType = (MySqlDbType)row["ProviderType"];
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000AC1F File Offset: 0x00009C1F
		protected override string GetParameterName(int parameterOrdinal)
		{
			return string.Format("@p{0}", parameterOrdinal.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000AC37 File Offset: 0x00009C37
		protected override string GetParameterPlaceholder(int parameterOrdinal)
		{
			return string.Format("@p{0}", parameterOrdinal.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000AC4F File Offset: 0x00009C4F
		protected override void SetRowUpdatingHandler(DbDataAdapter adapter)
		{
			if (adapter != base.DataAdapter)
			{
				((MySqlDataAdapter)adapter).RowUpdating += this.RowUpdating;
				return;
			}
			((MySqlDataAdapter)adapter).RowUpdating -= this.RowUpdating;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000AC8C File Offset: 0x00009C8C
		private void RowUpdating(object sender, MySqlRowUpdatingEventArgs args)
		{
			base.RowUpdatingHandler(args);
			if (args.StatementType != StatementType.Insert)
			{
				return;
			}
			if (this.ReturnGeneratedIdentifiers)
			{
				if (args.Command.UpdatedRowSource != UpdateRowSource.None)
				{
					throw new InvalidOperationException(Resources.MixingUpdatedRowSource);
				}
				args.Command.UpdatedRowSource = UpdateRowSource.FirstReturnedRecord;
				if (this.finalSelect == null)
				{
					this.CreateFinalSelect();
				}
			}
			if (this.finalSelect != null && this.finalSelect.Length > 0)
			{
				MySqlCommand command = args.Command;
				command.CommandText += this.finalSelect;
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000AD18 File Offset: 0x00009D18
		private void CreateFinalSelect()
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable schemaTable = this.GetSchemaTable(this.DataAdapter.SelectCommand);
			foreach (object obj in schemaTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if ((bool)dataRow["IsAutoIncrement"])
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "; SELECT last_insert_id() AS `{0}`", new object[]
					{
						dataRow["ColumnName"]
					});
					break;
				}
			}
			this.finalSelect = stringBuilder.ToString();
		}

		// Token: 0x04000114 RID: 276
		private string finalSelect;

		// Token: 0x04000115 RID: 277
		private bool returnGeneratedIds;
	}
}
