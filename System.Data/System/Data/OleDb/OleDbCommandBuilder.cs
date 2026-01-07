using System;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;

namespace System.Data.OleDb
{
	/// <summary>Automatically generates single-table commands that are used to reconcile changes made to a <see cref="T:System.Data.DataSet" /> with the associated database. This class cannot be inherited.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000242 RID: 578
	public sealed class OleDbCommandBuilder : DbCommandBuilder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbCommandBuilder" /> class.</summary>
		// Token: 0x06002427 RID: 9255 RVA: 0x000F7F60 File Offset: 0x000F7360
		public OleDbCommandBuilder()
		{
			GC.SuppressFinalize(this);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbCommandBuilder" /> class with the associated <see cref="T:System.Data.OleDb.OleDbDataAdapter" /> object.</summary>
		/// <param name="adapter">An <see cref="T:System.Data.OleDb.OleDbDataAdapter" />. </param>
		// Token: 0x06002428 RID: 9256 RVA: 0x000F7F7C File Offset: 0x000F737C
		public OleDbCommandBuilder(OleDbDataAdapter adapter) : this()
		{
			this.DataAdapter = adapter;
		}

		/// <summary>Gets or sets an <see cref="T:System.Data.OleDb.OleDbDataAdapter" /> object for which SQL statements are automatically generated.</summary>
		/// <returns>An <see cref="T:System.Data.OleDb.OleDbDataAdapter" /> object.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06002429 RID: 9257 RVA: 0x000F7F98 File Offset: 0x000F7398
		// (set) Token: 0x0600242A RID: 9258 RVA: 0x000F7FB0 File Offset: 0x000F73B0
		[ResDescription("OleDbCommandBuilder_DataAdapter")]
		[DefaultValue(null)]
		[ResCategory("DataCategory_Update")]
		public new OleDbDataAdapter DataAdapter
		{
			get
			{
				return base.DataAdapter as OleDbDataAdapter;
			}
			set
			{
				base.DataAdapter = value;
			}
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x000F7FC4 File Offset: 0x000F73C4
		private void OleDbRowUpdatingHandler(object sender, OleDbRowUpdatingEventArgs ruevent)
		{
			base.RowUpdatingHandler(ruevent);
		}

		/// <summary>Gets the automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform insertions at the data source.</summary>
		/// <returns>The automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform insertions.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600242C RID: 9260 RVA: 0x000F7FD8 File Offset: 0x000F73D8
		public new OleDbCommand GetInsertCommand()
		{
			return (OleDbCommand)base.GetInsertCommand();
		}

		/// <summary>Gets the automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform insertions at the data source.</summary>
		/// <returns>The automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform insertions.</returns>
		/// <param name="useColumnsForParameterNames">If true, generate parameter names matching column names, if it is possible. If false, generate @p1, @p2, and so on.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600242D RID: 9261 RVA: 0x000F7FF0 File Offset: 0x000F73F0
		public new OleDbCommand GetInsertCommand(bool useColumnsForParameterNames)
		{
			return (OleDbCommand)base.GetInsertCommand(useColumnsForParameterNames);
		}

		/// <summary>Gets the automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform updates at the data source.</summary>
		/// <returns>The automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform updates.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600242E RID: 9262 RVA: 0x000F800C File Offset: 0x000F740C
		public new OleDbCommand GetUpdateCommand()
		{
			return (OleDbCommand)base.GetUpdateCommand();
		}

		/// <summary>Gets the automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform updates at the data source, optionally using columns for parameter names.</summary>
		/// <returns>The automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform updates.</returns>
		/// <param name="useColumnsForParameterNames">If true, generate parameter names matching column names, if it is possible. If false, generate @p1, @p2, and so on.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600242F RID: 9263 RVA: 0x000F8024 File Offset: 0x000F7424
		public new OleDbCommand GetUpdateCommand(bool useColumnsForParameterNames)
		{
			return (OleDbCommand)base.GetUpdateCommand(useColumnsForParameterNames);
		}

		/// <summary>Gets the automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform deletions at the data source.</summary>
		/// <returns>The automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform deletions.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06002430 RID: 9264 RVA: 0x000F8040 File Offset: 0x000F7440
		public new OleDbCommand GetDeleteCommand()
		{
			return (OleDbCommand)base.GetDeleteCommand();
		}

		/// <summary>Gets the automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform deletions at the data source.</summary>
		/// <returns>The automatically generated <see cref="T:System.Data.OleDb.OleDbCommand" /> object required to perform deletions.</returns>
		/// <param name="useColumnsForParameterNames">If true, generate parameter names matching column names, if it is possible. If false, generate @p1, @p2, and so on.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002431 RID: 9265 RVA: 0x000F8058 File Offset: 0x000F7458
		public new OleDbCommand GetDeleteCommand(bool useColumnsForParameterNames)
		{
			return (OleDbCommand)base.GetDeleteCommand(useColumnsForParameterNames);
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x000F8074 File Offset: 0x000F7474
		protected override string GetParameterName(int parameterOrdinal)
		{
			return "p" + parameterOrdinal.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x000F8098 File Offset: 0x000F7498
		protected override string GetParameterName(string parameterName)
		{
			return parameterName;
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x000F80A8 File Offset: 0x000F74A8
		protected override string GetParameterPlaceholder(int parameterOrdinal)
		{
			return "?";
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x000F80BC File Offset: 0x000F74BC
		protected override void ApplyParameterInfo(DbParameter parameter, DataRow datarow, StatementType statementType, bool whereClause)
		{
			OleDbParameter oleDbParameter = (OleDbParameter)parameter;
			object obj = datarow[SchemaTableColumn.ProviderType];
			oleDbParameter.OleDbType = (OleDbType)obj;
			object obj2 = datarow[SchemaTableColumn.NumericPrecision];
			if (DBNull.Value != obj2)
			{
				byte b = (byte)((short)obj2);
				oleDbParameter.PrecisionInternal = ((byte.MaxValue != b) ? b : 0);
			}
			obj2 = datarow[SchemaTableColumn.NumericScale];
			if (DBNull.Value != obj2)
			{
				byte b2 = (byte)((short)obj2);
				oleDbParameter.ScaleInternal = ((byte.MaxValue != b2) ? b2 : 0);
			}
		}

		/// <summary>Retrieves parameter information from the stored procedure specified in the <see cref="T:System.Data.OleDb.OleDbCommand" /> and populates the <see cref="P:System.Data.OleDb.OleDbCommand.Parameters" /> collection of the specified <see cref="T:System.Data.OleDb.OleDbCommand" /> object.</summary>
		/// <param name="command">The <see cref="T:System.Data.OleDb.OleDbCommand" /> referencing the stored procedure from which the parameter information is to be derived. The derived parameters are added to the <see cref="P:System.Data.OleDb.OleDbCommand.Parameters" /> collection of the <see cref="T:System.Data.OleDb.OleDbCommand" />. </param>
		/// <exception cref="T:System.InvalidOperationException">The underlying OLE DB provider does not support returning stored procedure parameter information, the command text is not a valid stored procedure name, or the <see cref="P:System.Data.OleDb.OleDbCommand.CommandType" /> specified was not StoredProcedure.</exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06002436 RID: 9270 RVA: 0x000F8148 File Offset: 0x000F7548
		public static void DeriveParameters(OleDbCommand command)
		{
			OleDbConnection.ExecutePermission.Demand();
			if (command == null)
			{
				throw ADP.ArgumentNull("command");
			}
			CommandType commandType = command.CommandType;
			if (commandType == CommandType.Text)
			{
				throw ADP.DeriveParametersNotSupported(command);
			}
			if (commandType != CommandType.StoredProcedure)
			{
				if (commandType != CommandType.TableDirect)
				{
					throw ADP.InvalidCommandType(command.CommandType);
				}
				throw ADP.DeriveParametersNotSupported(command);
			}
			else
			{
				if (ADP.IsEmpty(command.CommandText))
				{
					throw ADP.CommandTextRequired("DeriveParameters");
				}
				OleDbConnection connection = command.Connection;
				if (connection == null)
				{
					throw ADP.ConnectionRequired("DeriveParameters");
				}
				ConnectionState state = connection.State;
				if (ConnectionState.Open != state)
				{
					throw ADP.OpenConnectionRequired("DeriveParameters", state);
				}
				OleDbParameter[] array = OleDbCommandBuilder.DeriveParametersFromStoredProcedure(connection, command);
				OleDbParameterCollection parameters = command.Parameters;
				parameters.Clear();
				for (int i = 0; i < array.Length; i++)
				{
					parameters.Add(array[i]);
				}
				return;
			}
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x000F8218 File Offset: 0x000F7618
		private static OleDbParameter[] DeriveParametersFromStoredProcedure(OleDbConnection connection, OleDbCommand command)
		{
			OleDbParameter[] array = new OleDbParameter[0];
			if (connection.SupportSchemaRowset(OleDbSchemaGuid.Procedure_Parameters))
			{
				string leftQuote;
				string rightQuote;
				connection.GetLiteralQuotes("DeriveParameters", out leftQuote, out rightQuote);
				object[] array2 = MultipartIdentifier.ParseMultipartIdentifier(command.CommandText, leftQuote, rightQuote, '.', 4, true, "OLEDB_OLEDBCommandText", false);
				object[] array3 = array2;
				if (array3[3] == null)
				{
					throw ADP.NoStoredProcedureExists(command.CommandText);
				}
				object[] array4 = new object[4];
				Array.Copy(array3, 1, array4, 0, 3);
				DataTable schemaRowset = connection.GetSchemaRowset(OleDbSchemaGuid.Procedure_Parameters, array4);
				if (schemaRowset != null)
				{
					DataColumnCollection columns = schemaRowset.Columns;
					DataColumn dataColumn = null;
					DataColumn dataColumn2 = null;
					DataColumn dataColumn3 = null;
					DataColumn dataColumn4 = null;
					DataColumn dataColumn5 = null;
					DataColumn dataColumn6 = null;
					DataColumn column = null;
					int i = columns.IndexOf("PARAMETER_NAME");
					if (-1 != i)
					{
						dataColumn = columns[i];
					}
					i = columns.IndexOf("PARAMETER_TYPE");
					if (-1 != i)
					{
						dataColumn2 = columns[i];
					}
					i = columns.IndexOf("DATA_TYPE");
					if (-1 != i)
					{
						dataColumn3 = columns[i];
					}
					i = columns.IndexOf("CHARACTER_MAXIMUM_LENGTH");
					if (-1 != i)
					{
						dataColumn4 = columns[i];
					}
					i = columns.IndexOf("NUMERIC_PRECISION");
					if (-1 != i)
					{
						dataColumn5 = columns[i];
					}
					i = columns.IndexOf("NUMERIC_SCALE");
					if (-1 != i)
					{
						dataColumn6 = columns[i];
					}
					i = columns.IndexOf("TYPE_NAME");
					if (-1 != i)
					{
						column = columns[i];
					}
					DataRow[] array5 = schemaRowset.Select(null, "ORDINAL_POSITION ASC", DataViewRowState.CurrentRows);
					array = new OleDbParameter[array5.Length];
					i = 0;
					while (i < array5.Length)
					{
						DataRow dataRow = array5[i];
						OleDbParameter oleDbParameter = new OleDbParameter();
						if (dataColumn != null && !dataRow.IsNull(dataColumn, DataRowVersion.Default))
						{
							oleDbParameter.ParameterName = Convert.ToString(dataRow[dataColumn, DataRowVersion.Default], CultureInfo.InvariantCulture).TrimStart(new char[]
							{
								'@',
								' ',
								':'
							});
						}
						if (dataColumn2 != null && !dataRow.IsNull(dataColumn2, DataRowVersion.Default))
						{
							short value = Convert.ToInt16(dataRow[dataColumn2, DataRowVersion.Default], CultureInfo.InvariantCulture);
							oleDbParameter.Direction = OleDbCommandBuilder.ConvertToParameterDirection((int)value);
						}
						if (dataColumn3 != null && !dataRow.IsNull(dataColumn3, DataRowVersion.Default))
						{
							short dbType = Convert.ToInt16(dataRow[dataColumn3, DataRowVersion.Default], CultureInfo.InvariantCulture);
							oleDbParameter.OleDbType = NativeDBType.FromDBType(dbType, false, false).enumOleDbType;
						}
						if (dataColumn4 != null && !dataRow.IsNull(dataColumn4, DataRowVersion.Default))
						{
							oleDbParameter.Size = Convert.ToInt32(dataRow[dataColumn4, DataRowVersion.Default], CultureInfo.InvariantCulture);
						}
						OleDbType oleDbType = oleDbParameter.OleDbType;
						if (oleDbType <= OleDbType.Numeric)
						{
							if (oleDbType == OleDbType.Decimal || oleDbType == OleDbType.Numeric)
							{
								goto IL_2BF;
							}
						}
						else
						{
							if (oleDbType == OleDbType.VarNumeric)
							{
								goto IL_2BF;
							}
							switch (oleDbType)
							{
							case OleDbType.VarChar:
							case OleDbType.VarWChar:
							case OleDbType.VarBinary:
							{
								object obj = dataRow[column, DataRowVersion.Default];
								if (obj is string)
								{
									string a = ((string)obj).ToLower(CultureInfo.InvariantCulture);
									if (!(a == "binary"))
									{
										if (!(a == "image"))
										{
											if (!(a == "char"))
											{
												if (!(a == "text"))
												{
													if (!(a == "nchar"))
													{
														if (a == "ntext")
														{
															oleDbParameter.OleDbType = OleDbType.LongVarWChar;
														}
													}
													else
													{
														oleDbParameter.OleDbType = OleDbType.WChar;
													}
												}
												else
												{
													oleDbParameter.OleDbType = OleDbType.LongVarChar;
												}
											}
											else
											{
												oleDbParameter.OleDbType = OleDbType.Char;
											}
										}
										else
										{
											oleDbParameter.OleDbType = OleDbType.LongVarBinary;
										}
									}
									else
									{
										oleDbParameter.OleDbType = OleDbType.Binary;
									}
								}
								break;
							}
							}
						}
						IL_3F2:
						array[i] = oleDbParameter;
						i++;
						continue;
						IL_2BF:
						if (dataColumn5 != null && !dataRow.IsNull(dataColumn5, DataRowVersion.Default))
						{
							oleDbParameter.PrecisionInternal = (byte)Convert.ToInt16(dataRow[dataColumn5], CultureInfo.InvariantCulture);
						}
						if (dataColumn6 != null && !dataRow.IsNull(dataColumn6, DataRowVersion.Default))
						{
							oleDbParameter.ScaleInternal = (byte)Convert.ToInt16(dataRow[dataColumn6], CultureInfo.InvariantCulture);
							goto IL_3F2;
						}
						goto IL_3F2;
					}
				}
				if (array.Length == 0 && connection.SupportSchemaRowset(OleDbSchemaGuid.Procedures))
				{
					object[] array6 = new object[4];
					array6[2] = command.CommandText;
					array4 = array6;
					schemaRowset = connection.GetSchemaRowset(OleDbSchemaGuid.Procedures, array4);
					if (schemaRowset.Rows.Count == 0)
					{
						throw ADP.NoStoredProcedureExists(command.CommandText);
					}
				}
				return array;
			}
			else
			{
				if (!connection.SupportSchemaRowset(OleDbSchemaGuid.Procedures))
				{
					throw ODB.NoProviderSupportForSProcResetParameters(connection.Provider);
				}
				object[] array7 = new object[4];
				array7[2] = command.CommandText;
				object[] restrictions = array7;
				DataTable schemaRowset2 = connection.GetSchemaRowset(OleDbSchemaGuid.Procedures, restrictions);
				if (schemaRowset2.Rows.Count == 0)
				{
					throw ADP.NoStoredProcedureExists(command.CommandText);
				}
				throw ODB.NoProviderSupportForSProcResetParameters(connection.Provider);
			}
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x000F86E0 File Offset: 0x000F7AE0
		private static ParameterDirection ConvertToParameterDirection(int value)
		{
			switch (value)
			{
			case 1:
				return ParameterDirection.Input;
			case 2:
				return ParameterDirection.InputOutput;
			case 3:
				return ParameterDirection.Output;
			case 4:
				return ParameterDirection.ReturnValue;
			default:
				return ParameterDirection.Input;
			}
		}

		/// <summary>Given an unquoted identifier in the correct catalog case, returns the correct quoted form of that identifier. This includes correctly escaping any embedded quotes in the identifier.</summary>
		/// <returns>The quoted version of the identifier. Embedded quotes within the identifier are correctly escaped.</returns>
		/// <param name="unquotedIdentifier">The original unquoted identifier.</param>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x06002439 RID: 9273 RVA: 0x000F8710 File Offset: 0x000F7B10
		public override string QuoteIdentifier(string unquotedIdentifier)
		{
			return this.QuoteIdentifier(unquotedIdentifier, null);
		}

		/// <summary>Given an unquoted identifier in the correct catalog case, returns the correct quoted form of that identifier. This includes correctly escaping any embedded quotes in the identifier.</summary>
		/// <returns>The quoted version of the identifier. Embedded quotes within the identifier are correctly escaped.</returns>
		/// <param name="unquotedIdentifier">The unquoted identifier to be returned in quoted format.</param>
		/// <param name="connection">The <see cref="T:System.Data.OleDb.OleDbConnection" />.</param>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x0600243A RID: 9274 RVA: 0x000F8728 File Offset: 0x000F7B28
		public string QuoteIdentifier(string unquotedIdentifier, OleDbConnection connection)
		{
			ADP.CheckArgumentNull(unquotedIdentifier, "unquotedIdentifier");
			string quotePrefix = this.QuotePrefix;
			string text = this.QuoteSuffix;
			if (ADP.IsEmpty(quotePrefix))
			{
				if (connection == null)
				{
					connection = (base.GetConnection() as OleDbConnection);
					if (connection == null)
					{
						throw ADP.QuotePrefixNotSet("QuoteIdentifier");
					}
				}
				connection.GetLiteralQuotes("QuoteIdentifier", out quotePrefix, out text);
				if (text == null)
				{
					text = quotePrefix;
				}
			}
			return ADP.BuildQuotedString(quotePrefix, text, unquotedIdentifier);
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x000F8790 File Offset: 0x000F7B90
		protected override void SetRowUpdatingHandler(DbDataAdapter adapter)
		{
			if (adapter == base.DataAdapter)
			{
				((OleDbDataAdapter)adapter).RowUpdating -= this.OleDbRowUpdatingHandler;
				return;
			}
			((OleDbDataAdapter)adapter).RowUpdating += this.OleDbRowUpdatingHandler;
		}

		/// <summary>Given a quoted identifier, returns the correct unquoted form of that identifier. This includes correctly un-escaping any embedded quotes in the identifier.</summary>
		/// <returns>The unquoted identifier, with embedded quotes correctly un-escaped.</returns>
		/// <param name="quotedIdentifier">The identifier that will have its embedded quotes removed.</param>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x0600243C RID: 9276 RVA: 0x000F87D8 File Offset: 0x000F7BD8
		public override string UnquoteIdentifier(string quotedIdentifier)
		{
			return this.UnquoteIdentifier(quotedIdentifier, null);
		}

		/// <summary>Given a quoted identifier, returns the correct unquoted form of that identifier. This includes correctly un-escaping any embedded quotes in the identifier.</summary>
		/// <returns>The unquoted identifier, with embedded quotes correctly un-escaped.</returns>
		/// <param name="quotedIdentifier">The identifier that will have its embedded quotes removed.</param>
		/// <param name="connection">The <see cref="T:System.Data.OleDb.OleDbConnection" />.</param>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x0600243D RID: 9277 RVA: 0x000F87F0 File Offset: 0x000F7BF0
		public string UnquoteIdentifier(string quotedIdentifier, OleDbConnection connection)
		{
			ADP.CheckArgumentNull(quotedIdentifier, "quotedIdentifier");
			string quotePrefix = this.QuotePrefix;
			string text = this.QuoteSuffix;
			if (ADP.IsEmpty(quotePrefix))
			{
				if (connection == null)
				{
					connection = (base.GetConnection() as OleDbConnection);
					if (connection == null)
					{
						throw ADP.QuotePrefixNotSet("UnquoteIdentifier");
					}
				}
				connection.GetLiteralQuotes("UnquoteIdentifier", out quotePrefix, out text);
				if (text == null)
				{
					text = quotePrefix;
				}
			}
			string result;
			ADP.RemoveStringQuotes(quotePrefix, text, quotedIdentifier, out result);
			return result;
		}
	}
}
