using System;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Data.OleDb
{
	/// <summary>Represents a set of data commands and a database connection that are used to fill the <see cref="T:System.Data.DataSet" /> and update the data source.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200024A RID: 586
	[Designer("Microsoft.VSDesigner.Data.VS.OleDbDataAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem("Microsoft.VSDesigner.Data.VS.OleDbDataAdapterToolboxItem, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("RowUpdated")]
	public sealed class OleDbDataAdapter : DbDataAdapter, IDbDataAdapter, IDataAdapter, ICloneable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbDataAdapter" /> class.</summary>
		// Token: 0x06002500 RID: 9472 RVA: 0x000FC5D0 File Offset: 0x000FB9D0
		public OleDbDataAdapter()
		{
			GC.SuppressFinalize(this);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbDataAdapter" /> class with the specified <see cref="T:System.Data.OleDb.OleDbCommand" /> as the <see cref="P:System.Data.OleDb.OleDbDataAdapter.SelectCommand" /> property.</summary>
		/// <param name="selectCommand">An <see cref="T:System.Data.OleDb.OleDbCommand" /> that is a SELECT statement or stored procedure, and is set as the <see cref="P:System.Data.OleDb.OleDbDataAdapter.SelectCommand" /> property of the <see cref="T:System.Data.OleDb.OleDbDataAdapter" />.</param>
		// Token: 0x06002501 RID: 9473 RVA: 0x000FC5EC File Offset: 0x000FB9EC
		public OleDbDataAdapter(OleDbCommand selectCommand) : this()
		{
			this.SelectCommand = selectCommand;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbDataAdapter" /> class with a <see cref="P:System.Data.OleDb.OleDbDataAdapter.SelectCommand" />.</summary>
		/// <param name="selectCommandText">A string that is an SQL SELECT statement or stored procedure to be used by the <see cref="P:System.Data.OleDb.OleDbDataAdapter.SelectCommand" /> property of the <see cref="T:System.Data.OleDb.OleDbDataAdapter" />. </param>
		/// <param name="selectConnectionString">The connection string. </param>
		// Token: 0x06002502 RID: 9474 RVA: 0x000FC608 File Offset: 0x000FBA08
		public OleDbDataAdapter(string selectCommandText, string selectConnectionString) : this()
		{
			OleDbConnection connection = new OleDbConnection(selectConnectionString);
			this.SelectCommand = new OleDbCommand(selectCommandText, connection);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbDataAdapter" /> class with a <see cref="P:System.Data.OleDb.OleDbDataAdapter.SelectCommand" />.</summary>
		/// <param name="selectCommandText">A string that is an SQL SELECT statement or stored procedure to be used by the <see cref="P:System.Data.OleDb.OleDbDataAdapter.SelectCommand" /> property of the <see cref="T:System.Data.OleDb.OleDbDataAdapter" />. </param>
		/// <param name="selectConnection">An <see cref="T:System.Data.OleDb.OleDbConnection" /> that represents the connection. </param>
		// Token: 0x06002503 RID: 9475 RVA: 0x000FC630 File Offset: 0x000FBA30
		public OleDbDataAdapter(string selectCommandText, OleDbConnection selectConnection) : this()
		{
			this.SelectCommand = new OleDbCommand(selectCommandText, selectConnection);
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x000FC650 File Offset: 0x000FBA50
		private OleDbDataAdapter(OleDbDataAdapter from) : base(from)
		{
			GC.SuppressFinalize(this);
		}

		/// <summary>Gets or sets an SQL statement or stored procedure for deleting records from the data set.</summary>
		/// <returns>An <see cref="T:System.Data.OleDb.OleDbCommand" /> used during <see cref="M:System.Data.Common.DbDataAdapter.Update(System.Data.DataSet)" /> to delete records in the data source that correspond to deleted rows in the <see cref="T:System.Data.DataSet" />.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06002505 RID: 9477 RVA: 0x000FC66C File Offset: 0x000FBA6C
		// (set) Token: 0x06002506 RID: 9478 RVA: 0x000FC680 File Offset: 0x000FBA80
		[ResCategory("DataCategory_Update")]
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ResDescription("DbDataAdapter_DeleteCommand")]
		[DefaultValue(null)]
		public new OleDbCommand DeleteCommand
		{
			get
			{
				return this._deleteCommand;
			}
			set
			{
				this._deleteCommand = value;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Data.IDbDataAdapter.DeleteCommand" />.</summary>
		/// <returns>An <see cref="T:System.Data.IDbCommand" /> used during an update to delete records in the data source for deleted rows in the data set.</returns>
		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06002507 RID: 9479 RVA: 0x000FC694 File Offset: 0x000FBA94
		// (set) Token: 0x06002508 RID: 9480 RVA: 0x000FC6A8 File Offset: 0x000FBAA8
		IDbCommand IDbDataAdapter.DeleteCommand
		{
			get
			{
				return this._deleteCommand;
			}
			set
			{
				this._deleteCommand = (OleDbCommand)value;
			}
		}

		/// <summary>Gets or sets an SQL statement or stored procedure used to insert new records into the data source.</summary>
		/// <returns>An <see cref="T:System.Data.OleDb.OleDbCommand" /> used during <see cref="M:System.Data.Common.DbDataAdapter.Update(System.Data.DataSet)" /> to insert records in the data source that correspond to new rows in the <see cref="T:System.Data.DataSet" />.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06002509 RID: 9481 RVA: 0x000FC6C4 File Offset: 0x000FBAC4
		// (set) Token: 0x0600250A RID: 9482 RVA: 0x000FC6D8 File Offset: 0x000FBAD8
		[ResCategory("DataCategory_Update")]
		[ResDescription("DbDataAdapter_InsertCommand")]
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DefaultValue(null)]
		public new OleDbCommand InsertCommand
		{
			get
			{
				return this._insertCommand;
			}
			set
			{
				this._insertCommand = value;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Data.IDbDataAdapter.InsertCommand" />.</summary>
		/// <returns>An <see cref="T:System.Data.IDbCommand" /> that is used during an update to insert records from a data source for placement in the data set.</returns>
		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x0600250B RID: 9483 RVA: 0x000FC6EC File Offset: 0x000FBAEC
		// (set) Token: 0x0600250C RID: 9484 RVA: 0x000FC700 File Offset: 0x000FBB00
		IDbCommand IDbDataAdapter.InsertCommand
		{
			get
			{
				return this._insertCommand;
			}
			set
			{
				this._insertCommand = (OleDbCommand)value;
			}
		}

		/// <summary>Gets or sets an SQL statement or stored procedure used to select records in the data source.</summary>
		/// <returns>An <see cref="T:System.Data.OleDb.OleDbCommand" /> that is used during <see cref="M:System.Data.Common.DbDataAdapter.Fill(System.Data.DataSet)" /> to select records from data source for placement in the <see cref="T:System.Data.DataSet" />.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x0600250D RID: 9485 RVA: 0x000FC71C File Offset: 0x000FBB1C
		// (set) Token: 0x0600250E RID: 9486 RVA: 0x000FC730 File Offset: 0x000FBB30
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ResCategory("DataCategory_Fill")]
		[ResDescription("DbDataAdapter_SelectCommand")]
		[DefaultValue(null)]
		public new OleDbCommand SelectCommand
		{
			get
			{
				return this._selectCommand;
			}
			set
			{
				this._selectCommand = value;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Data.IDbDataAdapter.SelectCommand" />.</summary>
		/// <returns>An <see cref="T:System.Data.IDbCommand" /> that is used during an update to select records from a data source for placement in the data set.</returns>
		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x0600250F RID: 9487 RVA: 0x000FC744 File Offset: 0x000FBB44
		// (set) Token: 0x06002510 RID: 9488 RVA: 0x000FC758 File Offset: 0x000FBB58
		IDbCommand IDbDataAdapter.SelectCommand
		{
			get
			{
				return this._selectCommand;
			}
			set
			{
				this._selectCommand = (OleDbCommand)value;
			}
		}

		/// <summary>Gets or sets an SQL statement or stored procedure used to update records in the data source.</summary>
		/// <returns>An <see cref="T:System.Data.OleDb.OleDbCommand" /> used during <see cref="M:System.Data.Common.DbDataAdapter.Update(System.Data.DataSet)" /> to update records in the data source that correspond to modified rows in the <see cref="T:System.Data.DataSet" />.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06002511 RID: 9489 RVA: 0x000FC774 File Offset: 0x000FBB74
		// (set) Token: 0x06002512 RID: 9490 RVA: 0x000FC788 File Offset: 0x000FBB88
		[DefaultValue(null)]
		[ResCategory("DataCategory_Update")]
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ResDescription("DbDataAdapter_UpdateCommand")]
		public new OleDbCommand UpdateCommand
		{
			get
			{
				return this._updateCommand;
			}
			set
			{
				this._updateCommand = value;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Data.IDbDataAdapter.UpdateCommand" />.</summary>
		/// <returns>An <see cref="T:System.Data.IDbCommand" /> used during an update to update records in the data source for modified rows in the data set.</returns>
		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06002513 RID: 9491 RVA: 0x000FC79C File Offset: 0x000FBB9C
		// (set) Token: 0x06002514 RID: 9492 RVA: 0x000FC7B0 File Offset: 0x000FBBB0
		IDbCommand IDbDataAdapter.UpdateCommand
		{
			get
			{
				return this._updateCommand;
			}
			set
			{
				this._updateCommand = (OleDbCommand)value;
			}
		}

		/// <summary>Occurs during <see cref="M:System.Data.Common.DbDataAdapter.Update(System.Data.DataSet)" /> after a command is executed against the data source. The attempt to update is made. Therefore, the event occurs.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06002515 RID: 9493 RVA: 0x000FC7CC File Offset: 0x000FBBCC
		// (remove) Token: 0x06002516 RID: 9494 RVA: 0x000FC7EC File Offset: 0x000FBBEC
		[ResDescription("DbDataAdapter_RowUpdated")]
		[ResCategory("DataCategory_Update")]
		public event OleDbRowUpdatedEventHandler RowUpdated
		{
			add
			{
				base.Events.AddHandler(OleDbDataAdapter.EventRowUpdated, value);
			}
			remove
			{
				base.Events.RemoveHandler(OleDbDataAdapter.EventRowUpdated, value);
			}
		}

		/// <summary>Occurs during <see cref="M:System.Data.Common.DbDataAdapter.Update(System.Data.DataSet)" /> before a command is executed against the data source. The attempt to update is made. Therefore, the event occurs.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06002517 RID: 9495 RVA: 0x000FC80C File Offset: 0x000FBC0C
		// (remove) Token: 0x06002518 RID: 9496 RVA: 0x000FC870 File Offset: 0x000FBC70
		[ResDescription("DbDataAdapter_RowUpdating")]
		[ResCategory("DataCategory_Update")]
		public event OleDbRowUpdatingEventHandler RowUpdating
		{
			add
			{
				OleDbRowUpdatingEventHandler oleDbRowUpdatingEventHandler = (OleDbRowUpdatingEventHandler)base.Events[OleDbDataAdapter.EventRowUpdating];
				if (oleDbRowUpdatingEventHandler != null && value.Target is DbCommandBuilder)
				{
					OleDbRowUpdatingEventHandler oleDbRowUpdatingEventHandler2 = (OleDbRowUpdatingEventHandler)ADP.FindBuilder(oleDbRowUpdatingEventHandler);
					if (oleDbRowUpdatingEventHandler2 != null)
					{
						base.Events.RemoveHandler(OleDbDataAdapter.EventRowUpdating, oleDbRowUpdatingEventHandler2);
					}
				}
				base.Events.AddHandler(OleDbDataAdapter.EventRowUpdating, value);
			}
			remove
			{
				base.Events.RemoveHandler(OleDbDataAdapter.EventRowUpdating, value);
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.ICloneable.Clone" />.</summary>
		/// <returns>A new <see cref="T:System.Object" /> that is a copy of this instance.</returns>
		// Token: 0x06002519 RID: 9497 RVA: 0x000FC890 File Offset: 0x000FBC90
		object ICloneable.Clone()
		{
			return new OleDbDataAdapter(this);
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x000FC8A4 File Offset: 0x000FBCA4
		protected override RowUpdatedEventArgs CreateRowUpdatedEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			return new OleDbRowUpdatedEventArgs(dataRow, command, statementType, tableMapping);
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x000FC8BC File Offset: 0x000FBCBC
		protected override RowUpdatingEventArgs CreateRowUpdatingEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			return new OleDbRowUpdatingEventArgs(dataRow, command, statementType, tableMapping);
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x000FC8D4 File Offset: 0x000FBCD4
		internal static void FillDataTable(OleDbDataReader dataReader, params DataTable[] dataTables)
		{
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
			oleDbDataAdapter.Fill(dataTables, dataReader, 0, 0);
		}

		/// <summary>Adds or refreshes rows in a <see cref="T:System.Data.DataTable" /> to match those in an ADO Recordset or Record object using the specified <see cref="T:System.Data.DataTable" /> and ADO objects.</summary>
		/// <returns>The number of rows successfully refreshed to the <see cref="T:System.Data.DataTable" />. This does not include rows affected by statements that do not return rows.</returns>
		/// <param name="dataTable">A <see cref="T:System.Data.DataTable" /> to fill with records and, if it is required, schema. </param>
		/// <param name="ADODBRecordSet">An ADO Recordset or Record object. </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600251D RID: 9501 RVA: 0x000FC8F4 File Offset: 0x000FBCF4
		public int Fill(DataTable dataTable, object ADODBRecordSet)
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			permissionSet.AddPermission(OleDbConnection.ExecutePermission);
			permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.UnmanagedCode));
			permissionSet.Demand();
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<oledb.OleDbDataAdapter.Fill|API> %d#, dataTable, ADODBRecordSet\n", base.ObjectID);
			int result;
			try
			{
				if (dataTable == null)
				{
					throw ADP.ArgumentNull("dataTable");
				}
				if (ADODBRecordSet == null)
				{
					throw ADP.ArgumentNull("adodb");
				}
				result = this.FillFromADODB(dataTable, ADODBRecordSet, null, false);
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return result;
		}

		/// <summary>Adds or refreshes rows in the <see cref="T:System.Data.DataSet" /> to match those in an ADO Recordset or Record object using the specified <see cref="T:System.Data.DataSet" />, ADO object, and source table name.</summary>
		/// <returns>The number of rows successfully added to or refreshed in the <see cref="T:System.Data.DataSet" />. This does not include rows affected by statements that do not return rows.</returns>
		/// <param name="dataSet">A <see cref="T:System.Data.DataSet" /> to fill with records and, if it is required, schema. </param>
		/// <param name="ADODBRecordSet">An ADO Recordset or Record object. </param>
		/// <param name="srcTable">The source table used for the table mappings. </param>
		/// <exception cref="T:System.SystemException">The source table is invalid. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600251E RID: 9502 RVA: 0x000FC988 File Offset: 0x000FBD88
		public int Fill(DataSet dataSet, object ADODBRecordSet, string srcTable)
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			permissionSet.AddPermission(OleDbConnection.ExecutePermission);
			permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.UnmanagedCode));
			permissionSet.Demand();
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<oledb.OleDbDataAdapter.Fill|API> %d#, dataSet, ADODBRecordSet, srcTable='%ls'\n", base.ObjectID, srcTable);
			int result;
			try
			{
				if (dataSet == null)
				{
					throw ADP.ArgumentNull("dataSet");
				}
				if (ADODBRecordSet == null)
				{
					throw ADP.ArgumentNull("adodb");
				}
				if (ADP.IsEmpty(srcTable))
				{
					throw ADP.FillRequiresSourceTableName("srcTable");
				}
				result = this.FillFromADODB(dataSet, ADODBRecordSet, srcTable, true);
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return result;
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x000FCA30 File Offset: 0x000FBE30
		private int FillFromADODB(object data, object adodb, string srcTable, bool multipleResults)
		{
			bool flag = multipleResults;
			Bid.Trace("<oledb.IUnknown.QueryInterface|API|OLEDB|ADODB> ADORecordsetConstruction\n");
			UnsafeNativeMethods.ADORecordsetConstruction adorecordsetConstruction = adodb as UnsafeNativeMethods.ADORecordsetConstruction;
			UnsafeNativeMethods.ADORecordConstruction adorecordConstruction = null;
			if (adorecordsetConstruction != null)
			{
				if (multipleResults)
				{
					Bid.Trace("<oledb.Recordset15.get_ActiveConnection|API|ADODB>\n");
					if (((UnsafeNativeMethods.Recordset15)adodb).get_ActiveConnection() == null)
					{
						multipleResults = false;
					}
				}
			}
			else
			{
				Bid.Trace("<oledb.IUnknown.QueryInterface|API|OLEDB|ADODB> ADORecordConstruction\n");
				adorecordConstruction = (adodb as UnsafeNativeMethods.ADORecordConstruction);
				if (adorecordConstruction != null)
				{
					multipleResults = false;
				}
			}
			int num = 0;
			if (adorecordsetConstruction != null)
			{
				int num2 = 0;
				object[] array = new object[1];
				OleDbHResult oleDbHResult;
				for (;;)
				{
					string srcTable2 = null;
					if (data is DataSet)
					{
						srcTable2 = OleDbDataAdapter.GetSourceTableName(srcTable, num2);
					}
					bool flag2;
					num += this.FillFromRecordset(data, adorecordsetConstruction, srcTable2, out flag2);
					if (!multipleResults)
					{
						goto IL_121;
					}
					array[0] = DBNull.Value;
					Bid.Trace("<oledb.Recordset15.NextRecordset|API|ADODB>\n");
					object obj;
					object obj2;
					oleDbHResult = ((UnsafeNativeMethods.Recordset15)adodb).NextRecordset(out obj, out obj2);
					Bid.Trace("<oledb.Recordset15.NextRecordset|API|ADODB|RET> %08X{HRESULT}\n", oleDbHResult);
					if (OleDbHResult.S_OK > oleDbHResult)
					{
						break;
					}
					adodb = obj2;
					if (adodb == null)
					{
						goto IL_121;
					}
					Bid.Trace("<oledb.IUnknown.QueryInterface|API|OLEDB|ADODB> ADORecordsetConstruction\n");
					adorecordsetConstruction = (UnsafeNativeMethods.ADORecordsetConstruction)adodb;
					if (flag2)
					{
						num2++;
					}
					if (adorecordsetConstruction == null)
					{
						goto IL_121;
					}
				}
				if ((OleDbHResult)(-2146825037) != oleDbHResult)
				{
					UnsafeNativeMethods.IErrorInfo errorInfo = null;
					UnsafeNativeMethods.GetErrorInfo(0, out errorInfo);
					string empty = string.Empty;
					if (errorInfo != null)
					{
						OleDbHResult errorDescription = ODB.GetErrorDescription(errorInfo, oleDbHResult, out empty);
					}
					throw new COMException(empty, (int)oleDbHResult);
				}
				IL_121:
				if (adorecordsetConstruction != null && (flag || adodb == null))
				{
					this.FillClose(true, adorecordsetConstruction);
				}
			}
			else
			{
				if (adorecordConstruction == null)
				{
					throw ODB.Fill_NotADODB("adodb");
				}
				num = this.FillFromRecord(data, adorecordConstruction, srcTable);
				if (flag)
				{
					this.FillClose(false, adorecordConstruction);
				}
			}
			return num;
		}

		// Token: 0x06002520 RID: 9504 RVA: 0x000FCB9C File Offset: 0x000FBF9C
		private int FillFromRecordset(object data, UnsafeNativeMethods.ADORecordsetConstruction recordset, string srcTable, out bool incrementResultCount)
		{
			incrementResultCount = false;
			object obj = null;
			IntPtr chapter;
			try
			{
				Bid.Trace("<oledb.ADORecordsetConstruction.get_Rowset|API|ADODB>\n");
				obj = recordset.get_Rowset();
				Bid.Trace("<oledb.ADORecordsetConstruction.get_Rowset|API|ADODB|RET> %08X{HRESULT}\n", 0);
				Bid.Trace("<oledb.ADORecordsetConstruction.get_Chapter|API|ADODB>\n");
				chapter = recordset.get_Chapter();
				Bid.Trace("<oledb.ADORecordsetConstruction.get_Chapter|API|ADODB|RET> %08X{HRESULT}\n", 0);
			}
			catch (Exception ex)
			{
				if (!ADP.IsCatchableExceptionType(ex))
				{
					throw;
				}
				throw ODB.Fill_EmptyRecordSet("ADODBRecordSet", ex);
			}
			if (obj != null)
			{
				CommandBehavior commandBehavior = (MissingSchemaAction.AddWithKey != base.MissingSchemaAction) ? CommandBehavior.Default : CommandBehavior.KeyInfo;
				commandBehavior |= CommandBehavior.SequentialAccess;
				OleDbDataReader oleDbDataReader = null;
				try
				{
					ChapterHandle chapterHandle = ChapterHandle.CreateChapterHandle(chapter);
					oleDbDataReader = new OleDbDataReader(null, null, 0, commandBehavior);
					oleDbDataReader.InitializeIRowset(obj, chapterHandle, ADP.RecordsUnaffected);
					oleDbDataReader.BuildMetaInfo();
					incrementResultCount = (0 < oleDbDataReader.FieldCount);
					if (incrementResultCount)
					{
						if (data is DataTable)
						{
							return base.Fill((DataTable)data, oleDbDataReader);
						}
						return base.Fill((DataSet)data, srcTable, oleDbDataReader, 0, 0);
					}
				}
				finally
				{
					if (oleDbDataReader != null)
					{
						oleDbDataReader.Close();
					}
				}
				return 0;
			}
			return 0;
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x000FCCC8 File Offset: 0x000FC0C8
		private int FillFromRecord(object data, UnsafeNativeMethods.ADORecordConstruction record, string srcTable)
		{
			object obj = null;
			try
			{
				Bid.Trace("<oledb.ADORecordConstruction.get_Row|API|ADODB>\n");
				obj = record.get_Row();
				Bid.Trace("<oledb.ADORecordConstruction.get_Row|API|ADODB|RET> %08X{HRESULT}\n", 0);
			}
			catch (Exception ex)
			{
				if (!ADP.IsCatchableExceptionType(ex))
				{
					throw;
				}
				throw ODB.Fill_EmptyRecord("adodb", ex);
			}
			if (obj != null)
			{
				CommandBehavior commandBehavior = (MissingSchemaAction.AddWithKey != base.MissingSchemaAction) ? CommandBehavior.Default : CommandBehavior.KeyInfo;
				commandBehavior |= (CommandBehavior.SingleRow | CommandBehavior.SequentialAccess);
				OleDbDataReader oleDbDataReader = null;
				try
				{
					oleDbDataReader = new OleDbDataReader(null, null, 0, commandBehavior);
					oleDbDataReader.InitializeIRow(obj, ADP.RecordsUnaffected);
					oleDbDataReader.BuildMetaInfo();
					if (data is DataTable)
					{
						return base.Fill((DataTable)data, oleDbDataReader);
					}
					return base.Fill((DataSet)data, srcTable, oleDbDataReader, 0, 0);
				}
				finally
				{
					if (oleDbDataReader != null)
					{
						oleDbDataReader.Close();
					}
				}
				return 0;
			}
			return 0;
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x000FCDB4 File Offset: 0x000FC1B4
		private void FillClose(bool isrecordset, object value)
		{
			OleDbHResult oleDbHResult;
			if (isrecordset)
			{
				Bid.Trace("<oledb.Recordset15.Close|API|ADODB>\n");
				oleDbHResult = ((UnsafeNativeMethods.Recordset15)value).Close();
				Bid.Trace("<oledb.Recordset15.Close|API|ADODB|RET> %08X{HRESULT}\n", oleDbHResult);
			}
			else
			{
				Bid.Trace("<oledb._ADORecord.Close|API|ADODB>\n");
				oleDbHResult = ((UnsafeNativeMethods._ADORecord)value).Close();
				Bid.Trace("<oledb._ADORecord.Close|API|ADODB|RET> %08X{HRESULT}\n", oleDbHResult);
			}
			if (OleDbHResult.S_OK < oleDbHResult && (OleDbHResult)(-2146824584) != oleDbHResult)
			{
				UnsafeNativeMethods.IErrorInfo errorInfo = null;
				UnsafeNativeMethods.GetErrorInfo(0, out errorInfo);
				string empty = string.Empty;
				if (errorInfo != null)
				{
					OleDbHResult errorDescription = ODB.GetErrorDescription(errorInfo, oleDbHResult, out empty);
				}
				throw new COMException(empty, (int)oleDbHResult);
			}
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x000FCE3C File Offset: 0x000FC23C
		protected override void OnRowUpdated(RowUpdatedEventArgs value)
		{
			OleDbRowUpdatedEventHandler oleDbRowUpdatedEventHandler = (OleDbRowUpdatedEventHandler)base.Events[OleDbDataAdapter.EventRowUpdated];
			if (oleDbRowUpdatedEventHandler != null && value is OleDbRowUpdatedEventArgs)
			{
				oleDbRowUpdatedEventHandler(this, (OleDbRowUpdatedEventArgs)value);
			}
			base.OnRowUpdated(value);
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x000FCE80 File Offset: 0x000FC280
		protected override void OnRowUpdating(RowUpdatingEventArgs value)
		{
			OleDbRowUpdatingEventHandler oleDbRowUpdatingEventHandler = (OleDbRowUpdatingEventHandler)base.Events[OleDbDataAdapter.EventRowUpdating];
			if (oleDbRowUpdatingEventHandler != null && value is OleDbRowUpdatingEventArgs)
			{
				oleDbRowUpdatingEventHandler(this, (OleDbRowUpdatingEventArgs)value);
			}
			base.OnRowUpdating(value);
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x000FCEC4 File Offset: 0x000FC2C4
		private static string GetSourceTableName(string srcTable, int index)
		{
			if (index == 0)
			{
				return srcTable;
			}
			return srcTable + index.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x040015C2 RID: 5570
		private static readonly object EventRowUpdated = new object();

		// Token: 0x040015C3 RID: 5571
		private static readonly object EventRowUpdating = new object();

		// Token: 0x040015C4 RID: 5572
		private OleDbCommand _deleteCommand;

		// Token: 0x040015C5 RID: 5573
		private OleDbCommand _insertCommand;

		// Token: 0x040015C6 RID: 5574
		private OleDbCommand _selectCommand;

		// Token: 0x040015C7 RID: 5575
		private OleDbCommand _updateCommand;
	}
}
