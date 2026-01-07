using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200019C RID: 412
	[Serializable]
	public class SysUser : ActiveRecord<SysUser>, IActiveRecord, IRecordBase
	{
		// Token: 0x060030F1 RID: 12529 RVA: 0x000C1A04 File Offset: 0x000BFC04
		public SysUser()
		{
			SysUser.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x000C1A23 File Offset: 0x000BFC23
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x000C1A30 File Offset: 0x000BFC30
		public SysUser(bool useDatabaseDefaults)
		{
			SysUser.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x000C1A62 File Offset: 0x000BFC62
		public SysUser(object keyID)
		{
			SysUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x000C1A82 File Offset: 0x000BFC82
		public SysUser(string columnName, object columnValue)
		{
			SysUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x000C1AA3 File Offset: 0x000BFCA3
		protected static void SetSQLProps()
		{
			SysUser.GetTableSchema();
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x000C1AAC File Offset: 0x000BFCAC
		public static Query CreateQuery()
		{
			return new Query(SysUser.Schema);
		}

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x060030F8 RID: 12536 RVA: 0x000C1AC8 File Offset: 0x000BFCC8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysUser>.BaseSchema == null)
				{
					SysUser.SetSQLProps();
				}
				return RecordBase<SysUser>.BaseSchema;
			}
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x000C1AF4 File Offset: 0x000BFCF4
		private static void GetTableSchema()
		{
			if (!RecordBase<SysUser>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Users", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "PK_sUID";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 50;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "FP_sBranchID";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "sPwd";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "sFullName";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "sDepart";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 100;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "tDateCreated";
				tableColumn6.DataType = DbType.DateTime;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "iSecurityLevel";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "sDesc";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 255;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "DelegateUser";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 50;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				RecordBase<SysUser>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Users", table);
			}
		}

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x060030FA RID: 12538 RVA: 0x000C1FAC File Offset: 0x000C01AC
		// (set) Token: 0x060030FB RID: 12539 RVA: 0x000C1FC9 File Offset: 0x000C01C9
		[Bindable(true)]
		[XmlAttribute("PkSuid")]
		public string PkSuid
		{
			get
			{
				return base.GetColumnValue<string>(SysUser.Columns.PkSuid);
			}
			set
			{
				base.SetColumnValue(SysUser.Columns.PkSuid, value);
			}
		}

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x060030FC RID: 12540 RVA: 0x000C1FDC File Offset: 0x000C01DC
		// (set) Token: 0x060030FD RID: 12541 RVA: 0x000C1FF9 File Offset: 0x000C01F9
		[XmlAttribute("FpSBranchID")]
		[Bindable(true)]
		public string FpSBranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysUser.Columns.FpSBranchID);
			}
			set
			{
				base.SetColumnValue(SysUser.Columns.FpSBranchID, value);
			}
		}

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x060030FE RID: 12542 RVA: 0x000C200C File Offset: 0x000C020C
		// (set) Token: 0x060030FF RID: 12543 RVA: 0x000C2029 File Offset: 0x000C0229
		[XmlAttribute("SPwd")]
		[Bindable(true)]
		public string SPwd
		{
			get
			{
				return base.GetColumnValue<string>(SysUser.Columns.SPwd);
			}
			set
			{
				base.SetColumnValue(SysUser.Columns.SPwd, value);
			}
		}

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x06003100 RID: 12544 RVA: 0x000C203C File Offset: 0x000C023C
		// (set) Token: 0x06003101 RID: 12545 RVA: 0x000C2059 File Offset: 0x000C0259
		[XmlAttribute("SFullName")]
		[Bindable(true)]
		public string SFullName
		{
			get
			{
				return base.GetColumnValue<string>(SysUser.Columns.SFullName);
			}
			set
			{
				base.SetColumnValue(SysUser.Columns.SFullName, value);
			}
		}

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x06003102 RID: 12546 RVA: 0x000C206C File Offset: 0x000C026C
		// (set) Token: 0x06003103 RID: 12547 RVA: 0x000C2089 File Offset: 0x000C0289
		[Bindable(true)]
		[XmlAttribute("SDepart")]
		public string SDepart
		{
			get
			{
				return base.GetColumnValue<string>(SysUser.Columns.SDepart);
			}
			set
			{
				base.SetColumnValue(SysUser.Columns.SDepart, value);
			}
		}

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x06003104 RID: 12548 RVA: 0x000C209C File Offset: 0x000C029C
		// (set) Token: 0x06003105 RID: 12549 RVA: 0x000C20B9 File Offset: 0x000C02B9
		[Bindable(true)]
		[XmlAttribute("TDateCreated")]
		public DateTime? TDateCreated
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysUser.Columns.TDateCreated);
			}
			set
			{
				base.SetColumnValue(SysUser.Columns.TDateCreated, value);
			}
		}

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x06003106 RID: 12550 RVA: 0x000C20D0 File Offset: 0x000C02D0
		// (set) Token: 0x06003107 RID: 12551 RVA: 0x000C20ED File Offset: 0x000C02ED
		[Bindable(true)]
		[XmlAttribute("ISecurityLevel")]
		public short? ISecurityLevel
		{
			get
			{
				return base.GetColumnValue<short?>(SysUser.Columns.ISecurityLevel);
			}
			set
			{
				base.SetColumnValue(SysUser.Columns.ISecurityLevel, value);
			}
		}

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x06003108 RID: 12552 RVA: 0x000C2104 File Offset: 0x000C0304
		// (set) Token: 0x06003109 RID: 12553 RVA: 0x000C2121 File Offset: 0x000C0321
		[Bindable(true)]
		[XmlAttribute("SDesc")]
		public string SDesc
		{
			get
			{
				return base.GetColumnValue<string>(SysUser.Columns.SDesc);
			}
			set
			{
				base.SetColumnValue(SysUser.Columns.SDesc, value);
			}
		}

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x0600310A RID: 12554 RVA: 0x000C2134 File Offset: 0x000C0334
		// (set) Token: 0x0600310B RID: 12555 RVA: 0x000C2151 File Offset: 0x000C0351
		[Bindable(true)]
		[XmlAttribute("DelegateUser")]
		public string DelegateUser
		{
			get
			{
				return base.GetColumnValue<string>(SysUser.Columns.DelegateUser);
			}
			set
			{
				base.SetColumnValue(SysUser.Columns.DelegateUser, value);
			}
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x000C2164 File Offset: 0x000C0364
		public static void Insert(string varPkSuid, string varFpSBranchID, string varSPwd, string varSFullName, string varSDepart, DateTime? varTDateCreated, short? varISecurityLevel, string varSDesc, string varDelegateUser)
		{
			SysUser sysUser = new SysUser();
			sysUser.PkSuid = varPkSuid;
			sysUser.FpSBranchID = varFpSBranchID;
			sysUser.SPwd = varSPwd;
			sysUser.SFullName = varSFullName;
			sysUser.SDepart = varSDepart;
			sysUser.TDateCreated = varTDateCreated;
			sysUser.ISecurityLevel = varISecurityLevel;
			sysUser.SDesc = varSDesc;
			sysUser.DelegateUser = varDelegateUser;
			if (HttpContext.Current != null)
			{
				sysUser.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysUser.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600310D RID: 12557 RVA: 0x000C2204 File Offset: 0x000C0404
		public static void Update(string varPkSuid, string varFpSBranchID, string varSPwd, string varSFullName, string varSDepart, DateTime? varTDateCreated, short? varISecurityLevel, string varSDesc, string varDelegateUser)
		{
			SysUser sysUser = new SysUser();
			sysUser.PkSuid = varPkSuid;
			sysUser.FpSBranchID = varFpSBranchID;
			sysUser.SPwd = varSPwd;
			sysUser.SFullName = varSFullName;
			sysUser.SDepart = varSDepart;
			sysUser.TDateCreated = varTDateCreated;
			sysUser.ISecurityLevel = varISecurityLevel;
			sysUser.SDesc = varSDesc;
			sysUser.DelegateUser = varDelegateUser;
			sysUser.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysUser.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysUser.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x0600310E RID: 12558 RVA: 0x000C22AC File Offset: 0x000C04AC
		public static TableSchema.TableColumn PkSuidColumn
		{
			get
			{
				return SysUser.Schema.Columns[0];
			}
		}

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x0600310F RID: 12559 RVA: 0x000C22D0 File Offset: 0x000C04D0
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysUser.Schema.Columns[1];
			}
		}

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06003110 RID: 12560 RVA: 0x000C22F4 File Offset: 0x000C04F4
		public static TableSchema.TableColumn SPwdColumn
		{
			get
			{
				return SysUser.Schema.Columns[2];
			}
		}

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06003111 RID: 12561 RVA: 0x000C2318 File Offset: 0x000C0518
		public static TableSchema.TableColumn SFullNameColumn
		{
			get
			{
				return SysUser.Schema.Columns[3];
			}
		}

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x06003112 RID: 12562 RVA: 0x000C233C File Offset: 0x000C053C
		public static TableSchema.TableColumn SDepartColumn
		{
			get
			{
				return SysUser.Schema.Columns[4];
			}
		}

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x06003113 RID: 12563 RVA: 0x000C2360 File Offset: 0x000C0560
		public static TableSchema.TableColumn TDateCreatedColumn
		{
			get
			{
				return SysUser.Schema.Columns[5];
			}
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06003114 RID: 12564 RVA: 0x000C2384 File Offset: 0x000C0584
		public static TableSchema.TableColumn ISecurityLevelColumn
		{
			get
			{
				return SysUser.Schema.Columns[6];
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06003115 RID: 12565 RVA: 0x000C23A8 File Offset: 0x000C05A8
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysUser.Schema.Columns[7];
			}
		}

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06003116 RID: 12566 RVA: 0x000C23CC File Offset: 0x000C05CC
		public static TableSchema.TableColumn DelegateUserColumn
		{
			get
			{
				return SysUser.Schema.Columns[8];
			}
		}

		// Token: 0x06003117 RID: 12567 RVA: 0x000C23F0 File Offset: 0x000C05F0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003118 RID: 12568 RVA: 0x000C2408 File Offset: 0x000C0608
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003119 RID: 12569 RVA: 0x000C2420 File Offset: 0x000C0620
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600311A RID: 12570 RVA: 0x000C2428 File Offset: 0x000C0628
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x000C2431 File Offset: 0x000C0631
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x000C243A File Offset: 0x000C063A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x000C2444 File Offset: 0x000C0644
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x000C245C File Offset: 0x000C065C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600311F RID: 12575 RVA: 0x000C2474 File Offset: 0x000C0674
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x000C248C File Offset: 0x000C068C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x000C24A4 File Offset: 0x000C06A4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003122 RID: 12578 RVA: 0x000C24BC File Offset: 0x000C06BC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003123 RID: 12579 RVA: 0x000C24D3 File Offset: 0x000C06D3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003124 RID: 12580 RVA: 0x000C24DB File Offset: 0x000C06DB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003125 RID: 12581 RVA: 0x000C24E3 File Offset: 0x000C06E3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003126 RID: 12582 RVA: 0x000C24EC File Offset: 0x000C06EC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x000C2504 File Offset: 0x000C0704
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x000C251C File Offset: 0x000C071C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x000C2534 File Offset: 0x000C0734
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600312A RID: 12586 RVA: 0x000C254B File Offset: 0x000C074B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600312B RID: 12587 RVA: 0x000C2558 File Offset: 0x000C0758
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x000C2570 File Offset: 0x000C0770
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x000C2588 File Offset: 0x000C0788
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x000C25A0 File Offset: 0x000C07A0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x000C25B8 File Offset: 0x000C07B8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x000C25D0 File Offset: 0x000C07D0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003131 RID: 12593 RVA: 0x000C25DC File Offset: 0x000C07DC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003132 RID: 12594 RVA: 0x000C25F3 File Offset: 0x000C07F3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003133 RID: 12595 RVA: 0x000C25FC File Offset: 0x000C07FC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003134 RID: 12596 RVA: 0x000C2608 File Offset: 0x000C0808
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003135 RID: 12597 RVA: 0x000C261F File Offset: 0x000C081F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x000C2627 File Offset: 0x000C0827
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003137 RID: 12599 RVA: 0x000C262F File Offset: 0x000C082F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003138 RID: 12600 RVA: 0x000C2638 File Offset: 0x000C0838
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003139 RID: 12601 RVA: 0x000C264F File Offset: 0x000C084F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600313A RID: 12602 RVA: 0x000C2658 File Offset: 0x000C0858
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600313B RID: 12603 RVA: 0x000C266F File Offset: 0x000C086F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600313C RID: 12604 RVA: 0x000C2678 File Offset: 0x000C0878
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600313D RID: 12605 RVA: 0x000C2690 File Offset: 0x000C0890
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600313E RID: 12606 RVA: 0x000C26A8 File Offset: 0x000C08A8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200019D RID: 413
		public struct Columns
		{
			// Token: 0x040008BF RID: 2239
			public static string PkSuid = "PK_sUID";

			// Token: 0x040008C0 RID: 2240
			public static string FpSBranchID = "FP_sBranchID";

			// Token: 0x040008C1 RID: 2241
			public static string SPwd = "sPwd";

			// Token: 0x040008C2 RID: 2242
			public static string SFullName = "sFullName";

			// Token: 0x040008C3 RID: 2243
			public static string SDepart = "sDepart";

			// Token: 0x040008C4 RID: 2244
			public static string TDateCreated = "tDateCreated";

			// Token: 0x040008C5 RID: 2245
			public static string ISecurityLevel = "iSecurityLevel";

			// Token: 0x040008C6 RID: 2246
			public static string SDesc = "sDesc";

			// Token: 0x040008C7 RID: 2247
			public static string DelegateUser = "DelegateUser";
		}
	}
}
