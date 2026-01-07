using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000180 RID: 384
	[Serializable]
	public class SysRolesForUser : ActiveRecord<SysRolesForUser>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002EB8 RID: 11960 RVA: 0x000BBB88 File Offset: 0x000B9D88
		public SysRolesForUser()
		{
			SysRolesForUser.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x000BBBA7 File Offset: 0x000B9DA7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x000BBBB4 File Offset: 0x000B9DB4
		public SysRolesForUser(bool useDatabaseDefaults)
		{
			SysRolesForUser.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x000BBBE6 File Offset: 0x000B9DE6
		public SysRolesForUser(object keyID)
		{
			SysRolesForUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x000BBC06 File Offset: 0x000B9E06
		public SysRolesForUser(string columnName, object columnValue)
		{
			SysRolesForUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x000BBC27 File Offset: 0x000B9E27
		protected static void SetSQLProps()
		{
			SysRolesForUser.GetTableSchema();
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x000BBC30 File Offset: 0x000B9E30
		public static Query CreateQuery()
		{
			return new Query(SysRolesForUser.Schema);
		}

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06002EBF RID: 11967 RVA: 0x000BBC4C File Offset: 0x000B9E4C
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

		// Token: 0x06002EC0 RID: 11968 RVA: 0x000BBC78 File Offset: 0x000B9E78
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

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06002EC1 RID: 11969 RVA: 0x000BBEB8 File Offset: 0x000BA0B8
		// (set) Token: 0x06002EC2 RID: 11970 RVA: 0x000BBED5 File Offset: 0x000BA0D5
		[Bindable(true)]
		[XmlAttribute("SUID")]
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

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06002EC3 RID: 11971 RVA: 0x000BBEE8 File Offset: 0x000BA0E8
		// (set) Token: 0x06002EC4 RID: 11972 RVA: 0x000BBF05 File Offset: 0x000BA105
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

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06002EC5 RID: 11973 RVA: 0x000BBF1C File Offset: 0x000BA11C
		// (set) Token: 0x06002EC6 RID: 11974 RVA: 0x000BBF39 File Offset: 0x000BA139
		[Bindable(true)]
		[XmlAttribute("IParentRoleID")]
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

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06002EC7 RID: 11975 RVA: 0x000BBF50 File Offset: 0x000BA150
		// (set) Token: 0x06002EC8 RID: 11976 RVA: 0x000BBF6D File Offset: 0x000BA16D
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

		// Token: 0x06002EC9 RID: 11977 RVA: 0x000BBF80 File Offset: 0x000BA180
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

		// Token: 0x06002ECA RID: 11978 RVA: 0x000BBFF4 File Offset: 0x000BA1F4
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

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06002ECB RID: 11979 RVA: 0x000BC070 File Offset: 0x000BA270
		public static TableSchema.TableColumn SUIDColumn
		{
			get
			{
				return SysRolesForUser.Schema.Columns[0];
			}
		}

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06002ECC RID: 11980 RVA: 0x000BC094 File Offset: 0x000BA294
		public static TableSchema.TableColumn IRoleIDColumn
		{
			get
			{
				return SysRolesForUser.Schema.Columns[1];
			}
		}

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06002ECD RID: 11981 RVA: 0x000BC0B8 File Offset: 0x000BA2B8
		public static TableSchema.TableColumn IParentRoleIDColumn
		{
			get
			{
				return SysRolesForUser.Schema.Columns[2];
			}
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06002ECE RID: 11982 RVA: 0x000BC0DC File Offset: 0x000BA2DC
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysRolesForUser.Schema.Columns[3];
			}
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x000BC100 File Offset: 0x000BA300
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002ED0 RID: 11984 RVA: 0x000BC118 File Offset: 0x000BA318
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x000BC130 File Offset: 0x000BA330
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x000BC138 File Offset: 0x000BA338
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x000BC141 File Offset: 0x000BA341
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002ED4 RID: 11988 RVA: 0x000BC14A File Offset: 0x000BA34A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002ED5 RID: 11989 RVA: 0x000BC154 File Offset: 0x000BA354
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002ED6 RID: 11990 RVA: 0x000BC16C File Offset: 0x000BA36C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002ED7 RID: 11991 RVA: 0x000BC184 File Offset: 0x000BA384
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002ED8 RID: 11992 RVA: 0x000BC19C File Offset: 0x000BA39C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002ED9 RID: 11993 RVA: 0x000BC1B4 File Offset: 0x000BA3B4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x000BC1CC File Offset: 0x000BA3CC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x000BC1E3 File Offset: 0x000BA3E3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x000BC1EB File Offset: 0x000BA3EB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002EDD RID: 11997 RVA: 0x000BC1F3 File Offset: 0x000BA3F3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x000BC1FC File Offset: 0x000BA3FC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x000BC214 File Offset: 0x000BA414
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x000BC22C File Offset: 0x000BA42C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x000BC244 File Offset: 0x000BA444
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x000BC25B File Offset: 0x000BA45B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x000BC268 File Offset: 0x000BA468
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x000BC280 File Offset: 0x000BA480
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x000BC298 File Offset: 0x000BA498
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002EE6 RID: 12006 RVA: 0x000BC2B0 File Offset: 0x000BA4B0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x000BC2C8 File Offset: 0x000BA4C8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x000BC2E0 File Offset: 0x000BA4E0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x000BC2EC File Offset: 0x000BA4EC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x000BC303 File Offset: 0x000BA503
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x000BC30C File Offset: 0x000BA50C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x000BC318 File Offset: 0x000BA518
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x000BC32F File Offset: 0x000BA52F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x000BC337 File Offset: 0x000BA537
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x000BC33F File Offset: 0x000BA53F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x000BC348 File Offset: 0x000BA548
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x000BC35F File Offset: 0x000BA55F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x000BC368 File Offset: 0x000BA568
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x000BC37F File Offset: 0x000BA57F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x000BC388 File Offset: 0x000BA588
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x000BC3A0 File Offset: 0x000BA5A0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002EF6 RID: 12022 RVA: 0x000BC3B8 File Offset: 0x000BA5B8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000181 RID: 385
		public struct Columns
		{
			// Token: 0x04000887 RID: 2183
			public static string SUID = "sUID";

			// Token: 0x04000888 RID: 2184
			public static string IRoleID = "iRoleID";

			// Token: 0x04000889 RID: 2185
			public static string IParentRoleID = "iParentRoleID";

			// Token: 0x0400088A RID: 2186
			public static string FpSBranchID = "FP_sBranchID";
		}
	}
}
