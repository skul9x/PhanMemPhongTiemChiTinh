using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000224 RID: 548
	[Serializable]
	public class SysTrace : ActiveRecord<SysTrace>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004505 RID: 17669 RVA: 0x00119434 File Offset: 0x00117634
		public SysTrace()
		{
			SysTrace.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004506 RID: 17670 RVA: 0x00119453 File Offset: 0x00117653
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004507 RID: 17671 RVA: 0x00119460 File Offset: 0x00117660
		public SysTrace(bool useDatabaseDefaults)
		{
			SysTrace.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004508 RID: 17672 RVA: 0x00119492 File Offset: 0x00117692
		public SysTrace(object keyID)
		{
			SysTrace.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004509 RID: 17673 RVA: 0x001194B2 File Offset: 0x001176B2
		public SysTrace(string columnName, object columnValue)
		{
			SysTrace.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600450A RID: 17674 RVA: 0x001194D3 File Offset: 0x001176D3
		protected static void SetSQLProps()
		{
			SysTrace.GetTableSchema();
		}

		// Token: 0x0600450B RID: 17675 RVA: 0x001194DC File Offset: 0x001176DC
		public static Query CreateQuery()
		{
			return new Query(SysTrace.Schema);
		}

		// Token: 0x170017BC RID: 6076
		// (get) Token: 0x0600450C RID: 17676 RVA: 0x001194F8 File Offset: 0x001176F8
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

		// Token: 0x0600450D RID: 17677 RVA: 0x00119524 File Offset: 0x00117724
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

		// Token: 0x170017BD RID: 6077
		// (get) Token: 0x0600450E RID: 17678 RVA: 0x00119C50 File Offset: 0x00117E50
		// (set) Token: 0x0600450F RID: 17679 RVA: 0x00119C6D File Offset: 0x00117E6D
		[XmlAttribute("Id")]
		[Bindable(true)]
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

		// Token: 0x170017BE RID: 6078
		// (get) Token: 0x06004510 RID: 17680 RVA: 0x00119C84 File Offset: 0x00117E84
		// (set) Token: 0x06004511 RID: 17681 RVA: 0x00119CA1 File Offset: 0x00117EA1
		[XmlAttribute("BranchID")]
		[Bindable(true)]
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

		// Token: 0x170017BF RID: 6079
		// (get) Token: 0x06004512 RID: 17682 RVA: 0x00119CB4 File Offset: 0x00117EB4
		// (set) Token: 0x06004513 RID: 17683 RVA: 0x00119CD1 File Offset: 0x00117ED1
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

		// Token: 0x170017C0 RID: 6080
		// (get) Token: 0x06004514 RID: 17684 RVA: 0x00119CE4 File Offset: 0x00117EE4
		// (set) Token: 0x06004515 RID: 17685 RVA: 0x00119D01 File Offset: 0x00117F01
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

		// Token: 0x170017C1 RID: 6081
		// (get) Token: 0x06004516 RID: 17686 RVA: 0x00119D18 File Offset: 0x00117F18
		// (set) Token: 0x06004517 RID: 17687 RVA: 0x00119D35 File Offset: 0x00117F35
		[Bindable(true)]
		[XmlAttribute("IpAddress")]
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

		// Token: 0x170017C2 RID: 6082
		// (get) Token: 0x06004518 RID: 17688 RVA: 0x00119D48 File Offset: 0x00117F48
		// (set) Token: 0x06004519 RID: 17689 RVA: 0x00119D65 File Offset: 0x00117F65
		[XmlAttribute("ComputerName")]
		[Bindable(true)]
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

		// Token: 0x170017C3 RID: 6083
		// (get) Token: 0x0600451A RID: 17690 RVA: 0x00119D78 File Offset: 0x00117F78
		// (set) Token: 0x0600451B RID: 17691 RVA: 0x00119D95 File Offset: 0x00117F95
		[Bindable(true)]
		[XmlAttribute("AccountName")]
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

		// Token: 0x170017C4 RID: 6084
		// (get) Token: 0x0600451C RID: 17692 RVA: 0x00119DA8 File Offset: 0x00117FA8
		// (set) Token: 0x0600451D RID: 17693 RVA: 0x00119DC5 File Offset: 0x00117FC5
		[XmlAttribute("DLLName")]
		[Bindable(true)]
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

		// Token: 0x170017C5 RID: 6085
		// (get) Token: 0x0600451E RID: 17694 RVA: 0x00119DD8 File Offset: 0x00117FD8
		// (set) Token: 0x0600451F RID: 17695 RVA: 0x00119DF5 File Offset: 0x00117FF5
		[XmlAttribute("SubSystemName")]
		[Bindable(true)]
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

		// Token: 0x170017C6 RID: 6086
		// (get) Token: 0x06004520 RID: 17696 RVA: 0x00119E08 File Offset: 0x00118008
		// (set) Token: 0x06004521 RID: 17697 RVA: 0x00119E25 File Offset: 0x00118025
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

		// Token: 0x170017C7 RID: 6087
		// (get) Token: 0x06004522 RID: 17698 RVA: 0x00119E3C File Offset: 0x0011803C
		// (set) Token: 0x06004523 RID: 17699 RVA: 0x00119E59 File Offset: 0x00118059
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

		// Token: 0x170017C8 RID: 6088
		// (get) Token: 0x06004524 RID: 17700 RVA: 0x00119E6C File Offset: 0x0011806C
		// (set) Token: 0x06004525 RID: 17701 RVA: 0x00119E89 File Offset: 0x00118089
		[Bindable(true)]
		[XmlAttribute("TableName")]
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

		// Token: 0x170017C9 RID: 6089
		// (get) Token: 0x06004526 RID: 17702 RVA: 0x00119E9C File Offset: 0x0011809C
		// (set) Token: 0x06004527 RID: 17703 RVA: 0x00119EB9 File Offset: 0x001180B9
		[XmlAttribute("Desc")]
		[Bindable(true)]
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

		// Token: 0x170017CA RID: 6090
		// (get) Token: 0x06004528 RID: 17704 RVA: 0x00119ECC File Offset: 0x001180CC
		// (set) Token: 0x06004529 RID: 17705 RVA: 0x00119EE9 File Offset: 0x001180E9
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

		// Token: 0x0600452A RID: 17706 RVA: 0x00119F00 File Offset: 0x00118100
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

		// Token: 0x0600452B RID: 17707 RVA: 0x00119FC4 File Offset: 0x001181C4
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

		// Token: 0x170017CB RID: 6091
		// (get) Token: 0x0600452C RID: 17708 RVA: 0x0011A09C File Offset: 0x0011829C
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysTrace.Schema.Columns[0];
			}
		}

		// Token: 0x170017CC RID: 6092
		// (get) Token: 0x0600452D RID: 17709 RVA: 0x0011A0C0 File Offset: 0x001182C0
		public static TableSchema.TableColumn BranchIDColumn
		{
			get
			{
				return SysTrace.Schema.Columns[1];
			}
		}

		// Token: 0x170017CD RID: 6093
		// (get) Token: 0x0600452E RID: 17710 RVA: 0x0011A0E4 File Offset: 0x001182E4
		public static TableSchema.TableColumn UserNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[2];
			}
		}

		// Token: 0x170017CE RID: 6094
		// (get) Token: 0x0600452F RID: 17711 RVA: 0x0011A108 File Offset: 0x00118308
		public static TableSchema.TableColumn CreatedDateColumn
		{
			get
			{
				return SysTrace.Schema.Columns[3];
			}
		}

		// Token: 0x170017CF RID: 6095
		// (get) Token: 0x06004530 RID: 17712 RVA: 0x0011A12C File Offset: 0x0011832C
		public static TableSchema.TableColumn IpAddressColumn
		{
			get
			{
				return SysTrace.Schema.Columns[4];
			}
		}

		// Token: 0x170017D0 RID: 6096
		// (get) Token: 0x06004531 RID: 17713 RVA: 0x0011A150 File Offset: 0x00118350
		public static TableSchema.TableColumn ComputerNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[5];
			}
		}

		// Token: 0x170017D1 RID: 6097
		// (get) Token: 0x06004532 RID: 17714 RVA: 0x0011A174 File Offset: 0x00118374
		public static TableSchema.TableColumn AccountNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[6];
			}
		}

		// Token: 0x170017D2 RID: 6098
		// (get) Token: 0x06004533 RID: 17715 RVA: 0x0011A198 File Offset: 0x00118398
		public static TableSchema.TableColumn DLLNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[7];
			}
		}

		// Token: 0x170017D3 RID: 6099
		// (get) Token: 0x06004534 RID: 17716 RVA: 0x0011A1BC File Offset: 0x001183BC
		public static TableSchema.TableColumn SubSystemNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[8];
			}
		}

		// Token: 0x170017D4 RID: 6100
		// (get) Token: 0x06004535 RID: 17717 RVA: 0x0011A1E0 File Offset: 0x001183E0
		public static TableSchema.TableColumn FunctionIDColumn
		{
			get
			{
				return SysTrace.Schema.Columns[9];
			}
		}

		// Token: 0x170017D5 RID: 6101
		// (get) Token: 0x06004536 RID: 17718 RVA: 0x0011A204 File Offset: 0x00118404
		public static TableSchema.TableColumn FunctionNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[10];
			}
		}

		// Token: 0x170017D6 RID: 6102
		// (get) Token: 0x06004537 RID: 17719 RVA: 0x0011A228 File Offset: 0x00118428
		public static TableSchema.TableColumn TableNameColumn
		{
			get
			{
				return SysTrace.Schema.Columns[11];
			}
		}

		// Token: 0x170017D7 RID: 6103
		// (get) Token: 0x06004538 RID: 17720 RVA: 0x0011A24C File Offset: 0x0011844C
		public static TableSchema.TableColumn DescColumn
		{
			get
			{
				return SysTrace.Schema.Columns[12];
			}
		}

		// Token: 0x170017D8 RID: 6104
		// (get) Token: 0x06004539 RID: 17721 RVA: 0x0011A270 File Offset: 0x00118470
		public static TableSchema.TableColumn LotColumn
		{
			get
			{
				return SysTrace.Schema.Columns[13];
			}
		}

		// Token: 0x0600453A RID: 17722 RVA: 0x0011A294 File Offset: 0x00118494
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600453B RID: 17723 RVA: 0x0011A2AC File Offset: 0x001184AC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600453C RID: 17724 RVA: 0x0011A2C4 File Offset: 0x001184C4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600453D RID: 17725 RVA: 0x0011A2CC File Offset: 0x001184CC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600453E RID: 17726 RVA: 0x0011A2D5 File Offset: 0x001184D5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600453F RID: 17727 RVA: 0x0011A2DE File Offset: 0x001184DE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004540 RID: 17728 RVA: 0x0011A2E8 File Offset: 0x001184E8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004541 RID: 17729 RVA: 0x0011A300 File Offset: 0x00118500
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004542 RID: 17730 RVA: 0x0011A318 File Offset: 0x00118518
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004543 RID: 17731 RVA: 0x0011A330 File Offset: 0x00118530
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004544 RID: 17732 RVA: 0x0011A348 File Offset: 0x00118548
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004545 RID: 17733 RVA: 0x0011A360 File Offset: 0x00118560
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004546 RID: 17734 RVA: 0x0011A377 File Offset: 0x00118577
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004547 RID: 17735 RVA: 0x0011A37F File Offset: 0x0011857F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004548 RID: 17736 RVA: 0x0011A387 File Offset: 0x00118587
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004549 RID: 17737 RVA: 0x0011A390 File Offset: 0x00118590
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600454A RID: 17738 RVA: 0x0011A3A8 File Offset: 0x001185A8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600454B RID: 17739 RVA: 0x0011A3C0 File Offset: 0x001185C0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600454C RID: 17740 RVA: 0x0011A3D8 File Offset: 0x001185D8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600454D RID: 17741 RVA: 0x0011A3EF File Offset: 0x001185EF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600454E RID: 17742 RVA: 0x0011A3FC File Offset: 0x001185FC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600454F RID: 17743 RVA: 0x0011A414 File Offset: 0x00118614
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004550 RID: 17744 RVA: 0x0011A42C File Offset: 0x0011862C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004551 RID: 17745 RVA: 0x0011A444 File Offset: 0x00118644
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004552 RID: 17746 RVA: 0x0011A45C File Offset: 0x0011865C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004553 RID: 17747 RVA: 0x0011A474 File Offset: 0x00118674
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004554 RID: 17748 RVA: 0x0011A480 File Offset: 0x00118680
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004555 RID: 17749 RVA: 0x0011A497 File Offset: 0x00118697
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004556 RID: 17750 RVA: 0x0011A4A0 File Offset: 0x001186A0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004557 RID: 17751 RVA: 0x0011A4AC File Offset: 0x001186AC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004558 RID: 17752 RVA: 0x0011A4C3 File Offset: 0x001186C3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004559 RID: 17753 RVA: 0x0011A4CB File Offset: 0x001186CB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600455A RID: 17754 RVA: 0x0011A4D3 File Offset: 0x001186D3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600455B RID: 17755 RVA: 0x0011A4DC File Offset: 0x001186DC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600455C RID: 17756 RVA: 0x0011A4F3 File Offset: 0x001186F3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600455D RID: 17757 RVA: 0x0011A4FC File Offset: 0x001186FC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600455E RID: 17758 RVA: 0x0011A513 File Offset: 0x00118713
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600455F RID: 17759 RVA: 0x0011A51C File Offset: 0x0011871C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004560 RID: 17760 RVA: 0x0011A534 File Offset: 0x00118734
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000225 RID: 549
		public struct Columns
		{
			// Token: 0x04000CE1 RID: 3297
			public static string Id = "ID";

			// Token: 0x04000CE2 RID: 3298
			public static string BranchID = "BranchID";

			// Token: 0x04000CE3 RID: 3299
			public static string UserName = "UserName";

			// Token: 0x04000CE4 RID: 3300
			public static string CreatedDate = "CreatedDate";

			// Token: 0x04000CE5 RID: 3301
			public static string IpAddress = "IpAddress";

			// Token: 0x04000CE6 RID: 3302
			public static string ComputerName = "ComputerName";

			// Token: 0x04000CE7 RID: 3303
			public static string AccountName = "AccountName";

			// Token: 0x04000CE8 RID: 3304
			public static string DLLName = "DLLName";

			// Token: 0x04000CE9 RID: 3305
			public static string SubSystemName = "SubSystemName";

			// Token: 0x04000CEA RID: 3306
			public static string FunctionID = "FunctionID";

			// Token: 0x04000CEB RID: 3307
			public static string FunctionName = "FunctionName";

			// Token: 0x04000CEC RID: 3308
			public static string TableName = "TableName";

			// Token: 0x04000CED RID: 3309
			public static string Desc = "Desc";

			// Token: 0x04000CEE RID: 3310
			public static string Lot = "LOT";
		}
	}
}
