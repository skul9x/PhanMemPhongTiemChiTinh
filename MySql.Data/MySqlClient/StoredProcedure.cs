using System;
using System.Data;
using System.Globalization;
using System.Text;
using MySql.Data.MySqlClient.Properties;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000060 RID: 96
	internal class StoredProcedure : PreparableStatement
	{
		// Token: 0x060004A0 RID: 1184 RVA: 0x0001BF60 File Offset: 0x0001AF60
		public StoredProcedure(MySqlCommand cmd, string text) : base(cmd, text)
		{
			cmd.parameterHash = ((uint)DateTime.Now.GetHashCode()).ToString();
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001BF98 File Offset: 0x0001AF98
		private string GetReturnParameter()
		{
			if (base.Parameters != null)
			{
				foreach (object obj in base.Parameters)
				{
					MySqlParameter mySqlParameter = (MySqlParameter)obj;
					if (mySqlParameter.Direction == ParameterDirection.ReturnValue)
					{
						string str = mySqlParameter.ParameterName.Substring(1);
						return this.command.parameterHash + str;
					}
				}
			}
			return null;
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0001C024 File Offset: 0x0001B024
		public override string ResolvedCommandText
		{
			get
			{
				return this.resolvedCommandText;
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001C02C File Offset: 0x0001B02C
		private DataSet GetParameters(string procName)
		{
			if (base.Connection.Settings.UseProcedureBodies)
			{
				return base.Connection.ProcedureCache.GetProcedure(base.Connection, procName);
			}
			DataSet dataSet = new DataSet();
			string[] array = new string[4];
			int num = procName.IndexOf('.');
			array[1] = procName.Substring(0, num++);
			array[2] = procName.Substring(num, procName.Length - num);
			dataSet.Tables.Add(base.Connection.GetSchema("procedures", array));
			DataTable routines = new DataTable();
			ISSchemaProvider isschemaProvider = new ISSchemaProvider(base.Connection);
			DataTable procedureParameters = isschemaProvider.GetProcedureParameters(null, routines);
			procedureParameters.TableName = "procedure parameters";
			dataSet.Tables.Add(procedureParameters);
			int num2 = 1;
			foreach (object obj in this.command.Parameters)
			{
				MySqlParameter mySqlParameter = (MySqlParameter)obj;
				if (!mySqlParameter.TypeHasBeenSet)
				{
					throw new InvalidOperationException(Resources.NoBodiesAndTypeNotSet);
				}
				DataRow dataRow = procedureParameters.NewRow();
				dataRow["PARAMETER_NAME"] = mySqlParameter.ParameterName;
				dataRow["PARAMETER_MODE"] = "IN";
				if (mySqlParameter.Direction == ParameterDirection.InputOutput)
				{
					dataRow["PARAMETER_MODE"] = "INOUT";
				}
				else if (mySqlParameter.Direction == ParameterDirection.Output)
				{
					dataRow["PARAMETER_MODE"] = "OUT";
				}
				else if (mySqlParameter.Direction == ParameterDirection.ReturnValue)
				{
					dataRow["PARAMETER_MODE"] = "OUT";
					dataRow["ORDINAL_POSITION"] = 0;
				}
				else
				{
					dataRow["ORDINAL_POSITION"] = num2++;
				}
				procedureParameters.Rows.Add(dataRow);
			}
			return dataSet;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001C21C File Offset: 0x0001B21C
		public static string GetFlags(string dtd)
		{
			int num = dtd.Length - 1;
			while (num > 0 && (char.IsLetterOrDigit(dtd[num]) || dtd[num] == ' '))
			{
				num--;
			}
			return dtd.Substring(num).ToUpper(CultureInfo.InvariantCulture);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0001C268 File Offset: 0x0001B268
		public override void Resolve()
		{
			string text = this.commandText;
			string parameterHash = this.command.parameterHash;
			if (text.IndexOf(".") == -1)
			{
				text = base.Connection.Database + "." + text;
			}
			DataSet parameters = this.GetParameters(text);
			DataTable dataTable = parameters.Tables["procedures"];
			this.parametersTable = parameters.Tables["procedure parameters"];
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			this.outSelect = string.Empty;
			string text2 = this.GetReturnParameter();
			foreach (object obj in this.parametersTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (!dataRow["ORDINAL_POSITION"].Equals(0))
				{
					string a = (string)dataRow["PARAMETER_MODE"];
					string text3 = (string)dataRow["PARAMETER_NAME"];
					MySqlParameter parameterFlexible = this.command.Parameters.GetParameterFlexible(text3, true);
					if (!parameterFlexible.TypeHasBeenSet)
					{
						string typeName = (string)dataRow["DATA_TYPE"];
						bool unsigned = StoredProcedure.GetFlags(dataRow["DTD_IDENTIFIER"].ToString()).IndexOf("UNSIGNED") != -1;
						bool realAsFloat = dataTable.Rows[0]["SQL_MODE"].ToString().IndexOf("REAL_AS_FLOAT") != -1;
						parameterFlexible.MySqlDbType = MetaData.NameToType(typeName, unsigned, realAsFloat, base.Connection);
					}
					string arg = text3;
					if (text3.StartsWith("@") || text3.StartsWith("?"))
					{
						arg = text3.Substring(1);
					}
					string text4 = string.Format("@{0}{1}", parameterHash, arg);
					text3 = parameterFlexible.ParameterName;
					if (!text3.StartsWith("@") && !text3.StartsWith("?"))
					{
						text3 = "@" + text3;
					}
					if (a == "OUT" || a == "INOUT")
					{
						this.outSelect = this.outSelect + text4 + ", ";
						stringBuilder.Append(text4);
						stringBuilder.Append(", ");
					}
					else
					{
						stringBuilder.Append(text3);
						stringBuilder.Append(", ");
					}
					if (a == "INOUT")
					{
						stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "SET {0}={1};", new object[]
						{
							text4,
							text3
						});
						this.outSelect = this.outSelect + text4 + ", ";
					}
				}
			}
			string text5 = stringBuilder.ToString().TrimEnd(new char[]
			{
				' ',
				','
			});
			this.outSelect = this.outSelect.TrimEnd(new char[]
			{
				' ',
				','
			});
			if (dataTable.Rows[0]["ROUTINE_TYPE"].Equals("PROCEDURE"))
			{
				text5 = string.Format("call {0} ({1})", this.commandText, text5);
			}
			else
			{
				if (text2 == null)
				{
					text2 = parameterHash + "dummy";
				}
				else
				{
					this.outSelect = string.Format("@{0}", text2);
				}
				text5 = string.Format("SET @{0}={1}({2})", text2, this.commandText, text5);
			}
			if (stringBuilder2.Length > 0)
			{
				text5 = stringBuilder2 + text5;
			}
			this.resolvedCommandText = text5;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0001C640 File Offset: 0x0001B640
		public override void Close()
		{
			base.Close();
			if (this.outSelect.Length == 0)
			{
				return;
			}
			MySqlCommand mySqlCommand = new MySqlCommand("SELECT " + this.outSelect, base.Connection);
			string parameterHash = this.command.parameterHash;
			mySqlCommand.parameterHash = parameterHash;
			using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
			{
				for (int i = 0; i < mySqlDataReader.FieldCount; i++)
				{
					string text = mySqlDataReader.GetName(i);
					text = text.Remove(0, parameterHash.Length + 1);
					MySqlParameter parameterFlexible = base.Parameters.GetParameterFlexible(text, true);
					mySqlDataReader.values[i] = MySqlField.GetIMySqlValue(parameterFlexible.MySqlDbType);
				}
				if (mySqlDataReader.Read())
				{
					for (int j = 0; j < mySqlDataReader.FieldCount; j++)
					{
						string text2 = mySqlDataReader.GetName(j);
						text2 = text2.Remove(0, parameterHash.Length + 1);
						MySqlParameter parameterFlexible2 = base.Parameters.GetParameterFlexible(text2, true);
						parameterFlexible2.Value = mySqlDataReader.GetValue(j);
					}
				}
			}
		}

		// Token: 0x04000306 RID: 774
		private string outSelect;

		// Token: 0x04000307 RID: 775
		private DataTable parametersTable;

		// Token: 0x04000308 RID: 776
		private string resolvedCommandText;
	}
}
