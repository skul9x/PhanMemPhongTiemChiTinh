using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000210 RID: 528
	[Serializable]
	public class SysRolesForUser : ActiveRecord<SysRolesForUser>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600437E RID: 17278 RVA: 0x001155F0 File Offset: 0x001137F0
		public SysRolesForUser()
		{
			SysRolesForUser.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600437F RID: 17279 RVA: 0x0011560F File Offset: 0x0011380F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004380 RID: 17280 RVA: 0x0011561C File Offset: 0x0011381C
		public SysRolesForUser(bool useDatabaseDefaults)
		{
			SysRolesForUser.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004381 RID: 17281 RVA: 0x0011564E File Offset: 0x0011384E
		public SysRolesForUser(object keyID)
		{
			SysRolesForUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004382 RID: 17282 RVA: 0x0011566E File Offset: 0x0011386E
		public SysRolesForUser(string columnName, object columnValue)
		{
			SysRolesForUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004383 RID: 17283 RVA: 0x0011568F File Offset: 0x0011388F
		protected static void SetSQLProps()
		{
			SysRolesForUser.GetTableSchema();
		}

		// Token: 0x06004384 RID: 17284 RVA: 0x00115698 File Offset: 0x00113898
		public static Query CreateQuery()
		{
			return new Query(SysRolesForUser.Schema);
		}

		// Token: 0x17001780 RID: 6016
		// (get) Token: 0x06004385 RID: 17285 RVA: 0x001156B4 File Offset: 0x001138B4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysRolesForUser>.BaseSchema == null)
				{
					SysRolesForUser.SetSQLProps();
				}
				return RecordBase<SysRolesForUser>.BaseSchema;
			}
		}

		// Token: 0x06004386 RID: 17286 RVA: 0x001156E0 File Offset: 0x001138E0
		private static void GetTableSchema()
		{
			if (!RecordBase<SysRolesForUser>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_RolesForUsers", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "sUID";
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
				tableColumn2.ColumnName = "iRoleID";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "iParentRoleID";
				tableColumn3.DataType = DbType.Int64;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "FP_sBranchID";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 10;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = true;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<SysRolesForUser>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_RolesForUsers", table);
			}
		}

		// Token: 0x17001781 RID: 6017
		// (get) Token: 0x06004387 RID: 17287 RVA: 0x00115920 File Offset: 0x00113B20
		// (set) Token: 0x06004388 RID: 17288 RVA: 0x0011593D File Offset: 0x00113B3D
		[XmlAttribute("SUID")]
		[Bindable(true)]
		public string SUID
		{
			get
			{
				return base.GetColumnValue<string>(SysRolesForUser.Columns.SUID);
			}
			set
			{
				base.SetColumnValue(SysRolesForUser.Columns.SUID, value);
			}
		}

		// Token: 0x17001782 RID: 6018
		// (get) Token: 0x06004389 RID: 17289 RVA: 0x00115950 File Offset: 0x00113B50
		// (set) Token: 0x0600438A RID: 17290 RVA: 0x0011596D File Offset: 0x00113B6D
		[Bindable(true)]
		[XmlAttribute("IRoleID")]
		public long IRoleID
		{
			get
			{
				return base.GetColumnValue<long>(SysRolesForUser.Columns.IRoleID);
			}
			set
			{
				base.SetColumnValue(SysRolesForUser.Columns.IRoleID, value);
			}
		}

		// Token: 0x17001783 RID: 6019
		// (get) Token: 0x0600438B RID: 17291 RVA: 0x00115984 File Offset: 0x00113B84
		// (set) Token: 0x0600438C RID: 17292 RVA: 0x001159A1 File Offset: 0x00113BA1
		[XmlAttribute("IParentRoleID")]
		[Bindable(true)]
		public long IParentRoleID
		{
			get
			{
				return base.GetColumnValue<long>(SysRolesForUser.Columns.IParentRoleID);
			}
			set
			{
				base.SetColumnValue(SysRolesForUser.Columns.IParentRoleID, value);
			}
		}

		// Token: 0x17001784 RID: 6020
		// (get) Token: 0x0600438D RID: 17293 RVA: 0x001159B8 File Offset: 0x00113BB8
		// (set) Token: 0x0600438E RID: 17294 RVA: 0x001159D5 File Offset: 0x00113BD5
		[XmlAttribute("FpSBranchID")]
		[Bindable(true)]
		public string FpSBranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysRolesForUser.Columns.FpSBranchID);
			}
			set
			{
				base.SetColumnValue(SysRolesForUser.Columns.FpSBranchID, value);
			}
		}

		// Token: 0x0600438F RID: 17295 RVA: 0x001159E8 File Offset: 0x00113BE8
		public static void Insert(string varSUID, long varIRoleID, long varIParentRoleID, string varFpSBranchID)
		{
			SysRolesForUser sysRolesForUser = new SysRolesForUser();
			sysRolesForUser.SUID = varSUID;
			sysRolesForUser.IRoleID = varIRoleID;
			sysRolesForUser.IParentRoleID = varIParentRoleID;
			sysRolesForUser.FpSBranchID = varFpSBranchID;
			if (HttpContext.Current != null)
			{
				sysRolesForUser.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysRolesForUser.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004390 RID: 17296 RVA: 0x00115A5C File Offset: 0x00113C5C
		public static void Update(string varSUID, long varIRoleID, long varIParentRoleID, string varFpSBranchID)
		{
			SysRolesForUser sysRolesForUser = new SysRolesForUser();
			sysRolesForUser.SUID = varSUID;
			sysRolesForUser.IRoleID = varIRoleID;
			sysRolesForUser.IParentRoleID = varIParentRoleID;
			sysRolesForUser.FpSBranchID = varFpSBranchID;
			sysRolesForUser.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysRolesForUser.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysRolesForUser.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001785 RID: 6021
		// (get) Token: 0x06004391 RID: 17297 RVA: 0x00115AD8 File Offset: 0x00113CD8
		public static TableSchema.TableColumn SUIDColumn
		{
			get
			{
				return SysRolesForUser.Schema.Columns[0];
			}
		}

		// Token: 0x17001786 RID: 6022
		// (get) Token: 0x06004392 RID: 17298 RVA: 0x00115AFC File Offset: 0x00113CFC
		public static TableSchema.TableColumn IRoleIDColumn
		{
			get
			{
				return SysRolesForUser.Schema.Columns[1];
			}
		}

		// Token: 0x17001787 RID: 6023
		// (get) Token: 0x06004393 RID: 17299 RVA: 0x00115B20 File Offset: 0x00113D20
		public static TableSchema.TableColumn IParentRoleIDColumn
		{
			get
			{
				return SysRolesForUser.Schema.Columns[2];
			}
		}

		// Token: 0x17001788 RID: 6024
		// (get) Token: 0x06004394 RID: 17300 RVA: 0x00115B44 File Offset: 0x00113D44
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysRolesForUser.Schema.Columns[3];
			}
		}

		// Token: 0x06004395 RID: 17301 RVA: 0x00115B68 File Offset: 0x00113D68
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004396 RID: 17302 RVA: 0x00115B80 File Offset: 0x00113D80
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004397 RID: 17303 RVA: 0x00115B98 File Offset: 0x00113D98
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004398 RID: 17304 RVA: 0x00115BA0 File Offset: 0x00113DA0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004399 RID: 17305 RVA: 0x00115BA9 File Offset: 0x00113DA9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600439A RID: 17306 RVA: 0x00115BB2 File Offset: 0x00113DB2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600439B RID: 17307 RVA: 0x00115BBC File Offset: 0x00113DBC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600439C RID: 17308 RVA: 0x00115BD4 File Offset: 0x00113DD4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600439D RID: 17309 RVA: 0x00115BEC File Offset: 0x00113DEC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600439E RID: 17310 RVA: 0x00115C04 File Offset: 0x00113E04
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600439F RID: 17311 RVA: 0x00115C1C File Offset: 0x00113E1C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060043A0 RID: 17312 RVA: 0x00115C34 File Offset: 0x00113E34
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060043A1 RID: 17313 RVA: 0x00115C4B File Offset: 0x00113E4B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060043A2 RID: 17314 RVA: 0x00115C53 File Offset: 0x00113E53
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060043A3 RID: 17315 RVA: 0x00115C5B File Offset: 0x00113E5B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060043A4 RID: 17316 RVA: 0x00115C64 File Offset: 0x00113E64
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060043A5 RID: 17317 RVA: 0x00115C7C File Offset: 0x00113E7C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060043A6 RID: 17318 RVA: 0x00115C94 File Offset: 0x00113E94
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060043A7 RID: 17319 RVA: 0x00115CAC File Offset: 0x00113EAC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060043A8 RID: 17320 RVA: 0x00115CC3 File Offset: 0x00113EC3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060043A9 RID: 17321 RVA: 0x00115CD0 File Offset: 0x00113ED0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060043AA RID: 17322 RVA: 0x00115CE8 File Offset: 0x00113EE8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060043AB RID: 17323 RVA: 0x00115D00 File Offset: 0x00113F00
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060043AC RID: 17324 RVA: 0x00115D18 File Offset: 0x00113F18
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060043AD RID: 17325 RVA: 0x00115D30 File Offset: 0x00113F30
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060043AE RID: 17326 RVA: 0x00115D48 File Offset: 0x00113F48
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060043AF RID: 17327 RVA: 0x00115D54 File Offset: 0x00113F54
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060043B0 RID: 17328 RVA: 0x00115D6B File Offset: 0x00113F6B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060043B1 RID: 17329 RVA: 0x00115D74 File Offset: 0x00113F74
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060043B2 RID: 17330 RVA: 0x00115D80 File Offset: 0x00113F80
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060043B3 RID: 17331 RVA: 0x00115D97 File Offset: 0x00113F97
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060043B4 RID: 17332 RVA: 0x00115D9F File Offset: 0x00113F9F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060043B5 RID: 17333 RVA: 0x00115DA7 File Offset: 0x00113FA7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060043B6 RID: 17334 RVA: 0x00115DB0 File Offset: 0x00113FB0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060043B7 RID: 17335 RVA: 0x00115DC7 File Offset: 0x00113FC7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060043B8 RID: 17336 RVA: 0x00115DD0 File Offset: 0x00113FD0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060043B9 RID: 17337 RVA: 0x00115DE7 File Offset: 0x00113FE7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060043BA RID: 17338 RVA: 0x00115DF0 File Offset: 0x00113FF0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060043BB RID: 17339 RVA: 0x00115E08 File Offset: 0x00114008
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060043BC RID: 17340 RVA: 0x00115E20 File Offset: 0x00114020
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000211 RID: 529
		public struct Columns
		{
			// Token: 0x04000CBE RID: 3262
			public static string SUID = "sUID";

			// Token: 0x04000CBF RID: 3263
			public static string IRoleID = "iRoleID";

			// Token: 0x04000CC0 RID: 3264
			public static string IParentRoleID = "iParentRoleID";

			// Token: 0x04000CC1 RID: 3265
			public static string FpSBranchID = "FP_sBranchID";
		}
	}
}
