using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200016C RID: 364
	[Serializable]
	public class SysLockObject : ActiveRecord<SysLockObject>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002CAA RID: 11434 RVA: 0x000B4FF4 File Offset: 0x000B31F4
		public SysLockObject()
		{
			SysLockObject.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x000B5013 File Offset: 0x000B3213
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x000B5020 File Offset: 0x000B3220
		public SysLockObject(bool useDatabaseDefaults)
		{
			SysLockObject.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x000B5052 File Offset: 0x000B3252
		public SysLockObject(object keyID)
		{
			SysLockObject.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x000B5072 File Offset: 0x000B3272
		public SysLockObject(string columnName, object columnValue)
		{
			SysLockObject.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x000B5093 File Offset: 0x000B3293
		protected static void SetSQLProps()
		{
			SysLockObject.GetTableSchema();
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x000B509C File Offset: 0x000B329C
		public static Query CreateQuery()
		{
			return new Query(SysLockObject.Schema);
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06002CB1 RID: 11441 RVA: 0x000B50B8 File Offset: 0x000B32B8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysLockObject>.BaseSchema == null)
				{
					SysLockObject.SetSQLProps();
				}
				return RecordBase<SysLockObject>.BaseSchema;
			}
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x000B50E4 File Offset: 0x000B32E4
		private static void GetTableSchema()
		{
			if (!RecordBase<SysLockObject>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_LockObject", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_luotkham";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 10;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "locked_fullname";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 255;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "locked_by";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 30;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "locked_time";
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
				tableColumn5.ColumnName = "function_code";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "function_name";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 255;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "sDesc";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 255;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				RecordBase<SysLockObject>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_LockObject", table);
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06002CB3 RID: 11443 RVA: 0x000B54A8 File Offset: 0x000B36A8
		// (set) Token: 0x06002CB4 RID: 11444 RVA: 0x000B54C5 File Offset: 0x000B36C5
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06002CB5 RID: 11445 RVA: 0x000B54D8 File Offset: 0x000B36D8
		// (set) Token: 0x06002CB6 RID: 11446 RVA: 0x000B54F5 File Offset: 0x000B36F5
		[Bindable(true)]
		[XmlAttribute("LockedFullname")]
		public string LockedFullname
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.LockedFullname);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.LockedFullname, value);
			}
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06002CB7 RID: 11447 RVA: 0x000B5508 File Offset: 0x000B3708
		// (set) Token: 0x06002CB8 RID: 11448 RVA: 0x000B5525 File Offset: 0x000B3725
		[Bindable(true)]
		[XmlAttribute("LockedBy")]
		public string LockedBy
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.LockedBy);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.LockedBy, value);
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06002CB9 RID: 11449 RVA: 0x000B5538 File Offset: 0x000B3738
		// (set) Token: 0x06002CBA RID: 11450 RVA: 0x000B5555 File Offset: 0x000B3755
		[Bindable(true)]
		[XmlAttribute("LockedTime")]
		public DateTime LockedTime
		{
			get
			{
				return base.GetColumnValue<DateTime>(SysLockObject.Columns.LockedTime);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.LockedTime, value);
			}
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x06002CBB RID: 11451 RVA: 0x000B556C File Offset: 0x000B376C
		// (set) Token: 0x06002CBC RID: 11452 RVA: 0x000B5589 File Offset: 0x000B3789
		[XmlAttribute("FunctionCode")]
		[Bindable(true)]
		public string FunctionCode
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.FunctionCode);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.FunctionCode, value);
			}
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x06002CBD RID: 11453 RVA: 0x000B559C File Offset: 0x000B379C
		// (set) Token: 0x06002CBE RID: 11454 RVA: 0x000B55B9 File Offset: 0x000B37B9
		[XmlAttribute("FunctionName")]
		[Bindable(true)]
		public string FunctionName
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.FunctionName);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.FunctionName, value);
			}
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06002CBF RID: 11455 RVA: 0x000B55CC File Offset: 0x000B37CC
		// (set) Token: 0x06002CC0 RID: 11456 RVA: 0x000B55E9 File Offset: 0x000B37E9
		[Bindable(true)]
		[XmlAttribute("SDesc")]
		public string SDesc
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.SDesc);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.SDesc, value);
			}
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x000B55FC File Offset: 0x000B37FC
		public static void Insert(string varMaLuotkham, string varLockedFullname, string varLockedBy, DateTime varLockedTime, string varFunctionCode, string varFunctionName, string varSDesc)
		{
			SysLockObject sysLockObject = new SysLockObject();
			sysLockObject.MaLuotkham = varMaLuotkham;
			sysLockObject.LockedFullname = varLockedFullname;
			sysLockObject.LockedBy = varLockedBy;
			sysLockObject.LockedTime = varLockedTime;
			sysLockObject.FunctionCode = varFunctionCode;
			sysLockObject.FunctionName = varFunctionName;
			sysLockObject.SDesc = varSDesc;
			if (HttpContext.Current != null)
			{
				sysLockObject.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysLockObject.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x000B568C File Offset: 0x000B388C
		public static void Update(string varMaLuotkham, string varLockedFullname, string varLockedBy, DateTime varLockedTime, string varFunctionCode, string varFunctionName, string varSDesc)
		{
			SysLockObject sysLockObject = new SysLockObject();
			sysLockObject.MaLuotkham = varMaLuotkham;
			sysLockObject.LockedFullname = varLockedFullname;
			sysLockObject.LockedBy = varLockedBy;
			sysLockObject.LockedTime = varLockedTime;
			sysLockObject.FunctionCode = varFunctionCode;
			sysLockObject.FunctionName = varFunctionName;
			sysLockObject.SDesc = varSDesc;
			sysLockObject.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysLockObject.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysLockObject.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06002CC3 RID: 11459 RVA: 0x000B5724 File Offset: 0x000B3924
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[0];
			}
		}

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06002CC4 RID: 11460 RVA: 0x000B5748 File Offset: 0x000B3948
		public static TableSchema.TableColumn LockedFullnameColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[1];
			}
		}

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06002CC5 RID: 11461 RVA: 0x000B576C File Offset: 0x000B396C
		public static TableSchema.TableColumn LockedByColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[2];
			}
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06002CC6 RID: 11462 RVA: 0x000B5790 File Offset: 0x000B3990
		public static TableSchema.TableColumn LockedTimeColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[3];
			}
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06002CC7 RID: 11463 RVA: 0x000B57B4 File Offset: 0x000B39B4
		public static TableSchema.TableColumn FunctionCodeColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[4];
			}
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06002CC8 RID: 11464 RVA: 0x000B57D8 File Offset: 0x000B39D8
		public static TableSchema.TableColumn FunctionNameColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[5];
			}
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06002CC9 RID: 11465 RVA: 0x000B57FC File Offset: 0x000B39FC
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[6];
			}
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x000B5820 File Offset: 0x000B3A20
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x000B5838 File Offset: 0x000B3A38
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x000B5850 File Offset: 0x000B3A50
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x000B5858 File Offset: 0x000B3A58
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x000B5861 File Offset: 0x000B3A61
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x000B586A File Offset: 0x000B3A6A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000B5874 File Offset: 0x000B3A74
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000B588C File Offset: 0x000B3A8C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000B58A4 File Offset: 0x000B3AA4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000B58BC File Offset: 0x000B3ABC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x000B58D4 File Offset: 0x000B3AD4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x000B58EC File Offset: 0x000B3AEC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000B5903 File Offset: 0x000B3B03
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x000B590B File Offset: 0x000B3B0B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x000B5913 File Offset: 0x000B3B13
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x000B591C File Offset: 0x000B3B1C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x000B5934 File Offset: 0x000B3B34
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x000B594C File Offset: 0x000B3B4C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x000B5964 File Offset: 0x000B3B64
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x000B597B File Offset: 0x000B3B7B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x000B5988 File Offset: 0x000B3B88
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x000B59A0 File Offset: 0x000B3BA0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002CE0 RID: 11488 RVA: 0x000B59B8 File Offset: 0x000B3BB8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002CE1 RID: 11489 RVA: 0x000B59D0 File Offset: 0x000B3BD0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x000B59E8 File Offset: 0x000B3BE8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x000B5A00 File Offset: 0x000B3C00
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x000B5A0C File Offset: 0x000B3C0C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000B5A23 File Offset: 0x000B3C23
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x000B5A2C File Offset: 0x000B3C2C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x000B5A38 File Offset: 0x000B3C38
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x000B5A4F File Offset: 0x000B3C4F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000B5A57 File Offset: 0x000B3C57
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x000B5A5F File Offset: 0x000B3C5F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x000B5A68 File Offset: 0x000B3C68
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x000B5A7F File Offset: 0x000B3C7F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x000B5A88 File Offset: 0x000B3C88
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x000B5A9F File Offset: 0x000B3C9F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x000B5AA8 File Offset: 0x000B3CA8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x000B5AC0 File Offset: 0x000B3CC0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x000B5AD8 File Offset: 0x000B3CD8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200016D RID: 365
		public struct Columns
		{
			// Token: 0x04000837 RID: 2103
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000838 RID: 2104
			public static string LockedFullname = "locked_fullname";

			// Token: 0x04000839 RID: 2105
			public static string LockedBy = "locked_by";

			// Token: 0x0400083A RID: 2106
			public static string LockedTime = "locked_time";

			// Token: 0x0400083B RID: 2107
			public static string FunctionCode = "function_code";

			// Token: 0x0400083C RID: 2108
			public static string FunctionName = "function_name";

			// Token: 0x0400083D RID: 2109
			public static string SDesc = "sDesc";
		}
	}
}
