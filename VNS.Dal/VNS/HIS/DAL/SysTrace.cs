using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000194 RID: 404
	[Serializable]
	public class SysTrace : ActiveRecord<SysTrace>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600303F RID: 12351 RVA: 0x000BF9CC File Offset: 0x000BDBCC
		public SysTrace()
		{
			SysTrace.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003040 RID: 12352 RVA: 0x000BF9EB File Offset: 0x000BDBEB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003041 RID: 12353 RVA: 0x000BF9F8 File Offset: 0x000BDBF8
		public SysTrace(bool useDatabaseDefaults)
		{
			SysTrace.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003042 RID: 12354 RVA: 0x000BFA2A File Offset: 0x000BDC2A
		public SysTrace(object keyID)
		{
			SysTrace.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003043 RID: 12355 RVA: 0x000BFA4A File Offset: 0x000BDC4A
		public SysTrace(string columnName, object columnValue)
		{
			SysTrace.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003044 RID: 12356 RVA: 0x000BFA6B File Offset: 0x000BDC6B
		protected static void SetSQLProps()
		{
			SysTrace.GetTableSchema();
		}

		// Token: 0x06003045 RID: 12357 RVA: 0x000BFA74 File Offset: 0x000BDC74
		public static Query CreateQuery()
		{
			return new Query(SysTrace.Schema);
		}

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06003046 RID: 12358 RVA: 0x000BFA90 File Offset: 0x000BDC90
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysTrace>.BaseSchema == null)
				{
					SysTrace.SetSQLProps();
				}
				return RecordBase<SysTrace>.BaseSchema;
			}
		}

		// Token: 0x06003047 RID: 12359 RVA: 0x000BFABC File Offset: 0x000BDCBC
		private static void GetTableSchema()
		{
			if (!RecordBase<SysTrace>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Trace", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ID";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = true;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "BranchID";
				tableColumn2.DataType = DbType.AnsiString;
				tableColumn2.MaxLength = 9;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "UserName";
				tableColumn3.DataType = DbType.AnsiString;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "CreatedDate";
				tableColumn4.DataType = DbType.DateTime;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "IpAddress";
				tableColumn5.DataType = DbType.AnsiString;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ComputerName";
				tableColumn6.DataType = DbType.AnsiString;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "AccountName";
				tableColumn7.DataType = DbType.AnsiString;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "DLLName";
				tableColumn8.DataType = DbType.AnsiString;
				tableColumn8.MaxLength = 50;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "SubSystemName";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 255;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "FunctionID";
				tableColumn10.DataType = DbType.Int32;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "FunctionName";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 255;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "TableName";
				tableColumn12.DataType = DbType.AnsiString;
				tableColumn12.MaxLength = 50;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = false;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "Desc";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 255;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = false;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "LOT";
				tableColumn14.DataType = DbType.Int16;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = false;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "((0))";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				RecordBase<SysTrace>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Trace", table);
			}
		}

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06003048 RID: 12360 RVA: 0x000C01E8 File Offset: 0x000BE3E8
		// (set) Token: 0x06003049 RID: 12361 RVA: 0x000C0205 File Offset: 0x000BE405
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(SysTrace.Columns.Id);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.Id, value);
			}
		}

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x0600304A RID: 12362 RVA: 0x000C021C File Offset: 0x000BE41C
		// (set) Token: 0x0600304B RID: 12363 RVA: 0x000C0239 File Offset: 0x000BE439
		[Bindable(true)]
		[XmlAttribute("BranchID")]
		public string BranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysTrace.Columns.BranchID);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.BranchID, value);
			}
		}

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x0600304C RID: 12364 RVA: 0x000C024C File Offset: 0x000BE44C
		// (set) Token: 0x0600304D RID: 12365 RVA: 0x000C0269 File Offset: 0x000BE469
		[Bindable(true)]
		[XmlAttribute("UserName")]
		public string UserName
		{
			get
			{
				return base.GetColumnValue<string>(SysTrace.Columns.UserName);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.UserName, value);
			}
		}

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x0600304E RID: 12366 RVA: 0x000C027C File Offset: 0x000BE47C
		// (set) Token: 0x0600304F RID: 12367 RVA: 0x000C0299 File Offset: 0x000BE499
		[XmlAttribute("CreatedDate")]
		[Bindable(true)]
		public DateTime CreatedDate
		{
			get
			{
				return base.GetColumnValue<DateTime>(SysTrace.Columns.CreatedDate);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.CreatedDate, value);
			}
		}

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06003050 RID: 12368 RVA: 0x000C02B0 File Offset: 0x000BE4B0
		// (set) Token: 0x06003051 RID: 12369 RVA: 0x000C02CD File Offset: 0x000BE4CD
		[XmlAttribute("IpAddress")]
		[Bindable(true)]
		public string IpAddress
		{
			get
			{
				return base.GetColumnValue<string>(SysTrace.Columns.IpAddress);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.IpAddress, value);
			}
		}

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06003052 RID: 12370 RVA: 0x000C02E0 File Offset: 0x000BE4E0
		// (set) Token: 0x06003053 RID: 12371 RVA: 0x000C02FD File Offset: 0x000BE4FD
		[Bindable(true)]
		[XmlAttribute("ComputerName")]
		public string ComputerName
		{
			get
			{
				return base.GetColumnValue<string>(SysTrace.Columns.ComputerName);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.ComputerName, value);
			}
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06003054 RID: 12372 RVA: 0x000C0310 File Offset: 0x000BE510
		// (set) Token: 0x06003055 RID: 12373 RVA: 0x000C032D File Offset: 0x000BE52D
		[XmlAttribute("AccountName")]
		[Bindable(true)]
		public string AccountName
		{
			get
			{
				return base.GetColumnValue<string>(SysTrace.Columns.AccountName);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.AccountName, value);
			}
		}

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06003056 RID: 12374 RVA: 0x000C0340 File Offset: 0x000BE540
		// (set) Token: 0x06003057 RID: 12375 RVA: 0x000C035D File Offset: 0x000BE55D
		[Bindable(true)]
		[XmlAttribute("DLLName")]
		public string DLLName
		{
			get
			{
				return base.GetColumnValue<string>(SysTrace.Columns.DLLName);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.DLLName, value);
			}
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06003058 RID: 12376 RVA: 0x000C0370 File Offset: 0x000BE570
		// (set) Token: 0x06003059 RID: 12377 RVA: 0x000C038D File Offset: 0x000BE58D
		[Bindable(true)]
		[XmlAttribute("SubSystemName")]
		public string SubSystemName
		{
			get
			{
				return base.GetColumnValue<string>(SysTrace.Columns.SubSystemName);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.SubSystemName, value);
			}
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x0600305A RID: 12378 RVA: 0x000C03A0 File Offset: 0x000BE5A0
		// (set) Token: 0x0600305B RID: 12379 RVA: 0x000C03BD File Offset: 0x000BE5BD
		[Bindable(true)]
		[XmlAttribute("FunctionID")]
		public int FunctionID
		{
			get
			{
				return base.GetColumnValue<int>(SysTrace.Columns.FunctionID);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.FunctionID, value);
			}
		}

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x0600305C RID: 12380 RVA: 0x000C03D4 File Offset: 0x000BE5D4
		// (set) Token: 0x0600305D RID: 12381 RVA: 0x000C03F1 File Offset: 0x000BE5F1
		[XmlAttribute("FunctionName")]
		[Bindable(true)]
		public string FunctionName
		{
			get
			{
				return base.GetColumnValue<string>(SysTrace.Columns.FunctionName);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.FunctionName, value);
			}
		}

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x0600305E RID: 12382 RVA: 0x000C0404 File Offset: 0x000BE604
		// (set) Token: 0x0600305F RID: 12383 RVA: 0x000C0421 File Offset: 0x000BE621
		[XmlAttribute("TableName")]
		[Bindable(true)]
		public new string TableName
		{
			get
			{
				return base.GetColumnValue<string>(SysTrace.Columns.TableName);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.TableName, value);
			}
		}

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06003060 RID: 12384 RVA: 0x000C0434 File Offset: 0x000BE634
		// (set) Token: 0x06003061 RID: 12385 RVA: 0x000C0451 File Offset: 0x000BE651
		[Bindable(true)]
		[XmlAttribute("Desc")]
		public string Desc
		{
			get
			{
				return base.GetColumnValue<string>(SysTrace.Columns.Desc);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.Desc, value);
			}
		}

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x06003062 RID: 12386 RVA: 0x000C0464 File Offset: 0x000BE664
		// (set) Token: 0x06003063 RID: 12387 RVA: 0x000C0481 File Offset: 0x000BE681
		[XmlAttribute("Lot")]
		[Bindable(true)]
		public short Lot
		{
			get
			{
				return base.GetColumnValue<short>(SysTrace.Columns.Lot);
			}
			set
			{
				base.SetColumnValue(SysTrace.Columns.Lot, value);
			}
		}

		// Token: 0x06003064 RID: 12388 RVA: 0x000C0498 File Offset: 0x000BE698
		public static void Insert(string varBranchID, string varUserName, DateTime varCreatedDate, string varIpAddress, string varComputerName, string varAccountName, string varDLLName, string varSubSystemName, int varFunctionID, string varFunctionName, string varTableName, string varDesc, short varLot)
		{
			SysTrace sysTrace = new SysTrace();
			sysTrace.BranchID = varBranchID;
			sysTrace.UserName = varUserName;
			sysTrace.CreatedDate = varCreatedDate;
			sysTrace.IpAddress = varIpAddress;
			sysTrace.ComputerName = varComputerName;
			sysTrace.AccountName = varAccountName;
			sysTrace.DLLName = varDLLName;
			sysTrace.SubSystemName = varSubSystemName;
			sysTrace.FunctionID = varFunctionID;
			sysTrace.FunctionName = varFunctionName;
			sysTrace.TableName = varTableName;
			sysTrace.Desc = varDesc;
			sysTrace.Lot = varLot;
			if (HttpContext.Current != null)
			{
				sysTrace.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysTrace.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003065 RID: 12389 RVA: 0x000C055C File Offset: 0x000BE75C
		public static void Update(long varId, string varBranchID, string varUserName, DateTime varCreatedDate, string varIpAddress, string varComputerName, string varAccountName, string varDLLName, string varSubSystemName, int varFunctionID, string varFunctionName, string varTableName, string varDesc, short varLot)
		{
			SysTrace sysTrace = new SysTrace();
			sysTrace.Id = varId;
			sysTrace.BranchID = varBranchID;
			sysTrace.UserName = varUserName;
			sysTrace.CreatedDate = varCreatedDate;
			sysTrace.IpAddress = varIpAddress;
			sysTrace.ComputerName = varComputerName;
			sysTrace.AccountName = varAccountName;
			sysTrace.DLLName = varDLLName;
			sysTrace.SubSystemName = varSubSystemName;
			sysTrace.FunctionID = varFunctionID;
			sysTrace.FunctionName = varFunctionName;
			sysTrace.TableName = varTableName;
			sysTrace.Desc = varDesc;
			sysTrace.Lot = varLot;
			sysTrace.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysTrace.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysTrace.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x06003066 RID: 12390 RVA: 0x000C0634 File Offset: 0x000BE834
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysTrace.Schema.Columns[0];
			}
		}

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06003067 RID: 12391 RVA: 0x000C0658 File Offset: 0x000BE858
		public static TableSchema.TableColumn BranchIDColumn
		{
			get
			{
				return SysTrace.Schema.Columns[1];
			}
		}

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06003068 RID: 12392 RVA: 0x000C067C File Offset: 0x000BE87C
		public static TableSchema.TableColumn UserNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[2];
			}
		}

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06003069 RID: 12393 RVA: 0x000C06A0 File Offset: 0x000BE8A0
		public static TableSchema.TableColumn CreatedDateColumn
		{
			get
			{
				return SysTrace.Schema.Columns[3];
			}
		}

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x0600306A RID: 12394 RVA: 0x000C06C4 File Offset: 0x000BE8C4
		public static TableSchema.TableColumn IpAddressColumn
		{
			get
			{
				return SysTrace.Schema.Columns[4];
			}
		}

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x0600306B RID: 12395 RVA: 0x000C06E8 File Offset: 0x000BE8E8
		public static TableSchema.TableColumn ComputerNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[5];
			}
		}

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x0600306C RID: 12396 RVA: 0x000C070C File Offset: 0x000BE90C
		public static TableSchema.TableColumn AccountNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[6];
			}
		}

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x0600306D RID: 12397 RVA: 0x000C0730 File Offset: 0x000BE930
		public static TableSchema.TableColumn DLLNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[7];
			}
		}

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x0600306E RID: 12398 RVA: 0x000C0754 File Offset: 0x000BE954
		public static TableSchema.TableColumn SubSystemNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[8];
			}
		}

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x0600306F RID: 12399 RVA: 0x000C0778 File Offset: 0x000BE978
		public static TableSchema.TableColumn FunctionIDColumn
		{
			get
			{
				return SysTrace.Schema.Columns[9];
			}
		}

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x06003070 RID: 12400 RVA: 0x000C079C File Offset: 0x000BE99C
		public static TableSchema.TableColumn FunctionNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[10];
			}
		}

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06003071 RID: 12401 RVA: 0x000C07C0 File Offset: 0x000BE9C0
		public static TableSchema.TableColumn TableNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[11];
			}
		}

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06003072 RID: 12402 RVA: 0x000C07E4 File Offset: 0x000BE9E4
		public static TableSchema.TableColumn DescColumn
		{
			get
			{
				return SysTrace.Schema.Columns[12];
			}
		}

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x06003073 RID: 12403 RVA: 0x000C0808 File Offset: 0x000BEA08
		public static TableSchema.TableColumn LotColumn
		{
			get
			{
				return SysTrace.Schema.Columns[13];
			}
		}

		// Token: 0x06003074 RID: 12404 RVA: 0x000C082C File Offset: 0x000BEA2C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003075 RID: 12405 RVA: 0x000C0844 File Offset: 0x000BEA44
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003076 RID: 12406 RVA: 0x000C085C File Offset: 0x000BEA5C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003077 RID: 12407 RVA: 0x000C0864 File Offset: 0x000BEA64
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003078 RID: 12408 RVA: 0x000C086D File Offset: 0x000BEA6D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003079 RID: 12409 RVA: 0x000C0876 File Offset: 0x000BEA76
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600307A RID: 12410 RVA: 0x000C0880 File Offset: 0x000BEA80
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600307B RID: 12411 RVA: 0x000C0898 File Offset: 0x000BEA98
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600307C RID: 12412 RVA: 0x000C08B0 File Offset: 0x000BEAB0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600307D RID: 12413 RVA: 0x000C08C8 File Offset: 0x000BEAC8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600307E RID: 12414 RVA: 0x000C08E0 File Offset: 0x000BEAE0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600307F RID: 12415 RVA: 0x000C08F8 File Offset: 0x000BEAF8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003080 RID: 12416 RVA: 0x000C090F File Offset: 0x000BEB0F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003081 RID: 12417 RVA: 0x000C0917 File Offset: 0x000BEB17
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x000C091F File Offset: 0x000BEB1F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x000C0928 File Offset: 0x000BEB28
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x000C0940 File Offset: 0x000BEB40
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003085 RID: 12421 RVA: 0x000C0958 File Offset: 0x000BEB58
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003086 RID: 12422 RVA: 0x000C0970 File Offset: 0x000BEB70
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003087 RID: 12423 RVA: 0x000C0987 File Offset: 0x000BEB87
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x000C0994 File Offset: 0x000BEB94
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x000C09AC File Offset: 0x000BEBAC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600308A RID: 12426 RVA: 0x000C09C4 File Offset: 0x000BEBC4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600308B RID: 12427 RVA: 0x000C09DC File Offset: 0x000BEBDC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600308C RID: 12428 RVA: 0x000C09F4 File Offset: 0x000BEBF4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600308D RID: 12429 RVA: 0x000C0A0C File Offset: 0x000BEC0C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x000C0A18 File Offset: 0x000BEC18
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x000C0A2F File Offset: 0x000BEC2F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x000C0A38 File Offset: 0x000BEC38
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x000C0A44 File Offset: 0x000BEC44
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x000C0A5B File Offset: 0x000BEC5B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x000C0A63 File Offset: 0x000BEC63
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x000C0A6B File Offset: 0x000BEC6B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003095 RID: 12437 RVA: 0x000C0A74 File Offset: 0x000BEC74
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003096 RID: 12438 RVA: 0x000C0A8B File Offset: 0x000BEC8B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x000C0A94 File Offset: 0x000BEC94
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003098 RID: 12440 RVA: 0x000C0AAB File Offset: 0x000BECAB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x000C0AB4 File Offset: 0x000BECB4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x000C0ACC File Offset: 0x000BECCC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000195 RID: 405
		public struct Columns
		{
			// Token: 0x040008AA RID: 2218
			public static string Id = "ID";

			// Token: 0x040008AB RID: 2219
			public static string BranchID = "BranchID";

			// Token: 0x040008AC RID: 2220
			public static string UserName = "UserName";

			// Token: 0x040008AD RID: 2221
			public static string CreatedDate = "CreatedDate";

			// Token: 0x040008AE RID: 2222
			public static string IpAddress = "IpAddress";

			// Token: 0x040008AF RID: 2223
			public static string ComputerName = "ComputerName";

			// Token: 0x040008B0 RID: 2224
			public static string AccountName = "AccountName";

			// Token: 0x040008B1 RID: 2225
			public static string DLLName = "DLLName";

			// Token: 0x040008B2 RID: 2226
			public static string SubSystemName = "SubSystemName";

			// Token: 0x040008B3 RID: 2227
			public static string FunctionID = "FunctionID";

			// Token: 0x040008B4 RID: 2228
			public static string FunctionName = "FunctionName";

			// Token: 0x040008B5 RID: 2229
			public static string TableName = "TableName";

			// Token: 0x040008B6 RID: 2230
			public static string Desc = "Desc";

			// Token: 0x040008B7 RID: 2231
			public static string Lot = "LOT";
		}
	}
}
