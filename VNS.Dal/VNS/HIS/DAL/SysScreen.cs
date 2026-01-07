using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000184 RID: 388
	[Serializable]
	public class SysScreen : ActiveRecord<SysScreen>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002F04 RID: 12036 RVA: 0x000BC750 File Offset: 0x000BA950
		public SysScreen()
		{
			SysScreen.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002F05 RID: 12037 RVA: 0x000BC76F File Offset: 0x000BA96F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002F06 RID: 12038 RVA: 0x000BC77C File Offset: 0x000BA97C
		public SysScreen(bool useDatabaseDefaults)
		{
			SysScreen.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002F07 RID: 12039 RVA: 0x000BC7AE File Offset: 0x000BA9AE
		public SysScreen(object keyID)
		{
			SysScreen.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x000BC7CE File Offset: 0x000BA9CE
		public SysScreen(string columnName, object columnValue)
		{
			SysScreen.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x000BC7EF File Offset: 0x000BA9EF
		protected static void SetSQLProps()
		{
			SysScreen.GetTableSchema();
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x000BC7F8 File Offset: 0x000BA9F8
		public static Query CreateQuery()
		{
			return new Query(SysScreen.Schema);
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06002F0B RID: 12043 RVA: 0x000BC814 File Offset: 0x000BAA14
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysScreen>.BaseSchema == null)
				{
					SysScreen.SetSQLProps();
				}
				return RecordBase<SysScreen>.BaseSchema;
			}
		}

		// Token: 0x06002F0C RID: 12044 RVA: 0x000BC840 File Offset: 0x000BAA40
		private static void GetTableSchema()
		{
			if (!RecordBase<SysScreen>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Screen", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ID";
				tableColumn.DataType = DbType.Int32;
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
				tableColumn2.ColumnName = "Role_ID";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "User_ID";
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
				tableColumn4.ColumnName = "CreatedDate";
				tableColumn4.DataType = DbType.DateTime;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<SysScreen>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Screen", table);
			}
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06002F0D RID: 12045 RVA: 0x000BCA80 File Offset: 0x000BAC80
		// (set) Token: 0x06002F0E RID: 12046 RVA: 0x000BCA9D File Offset: 0x000BAC9D
		[XmlAttribute("Id")]
		[Bindable(true)]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(SysScreen.Columns.Id);
			}
			set
			{
				base.SetColumnValue(SysScreen.Columns.Id, value);
			}
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06002F0F RID: 12047 RVA: 0x000BCAB4 File Offset: 0x000BACB4
		// (set) Token: 0x06002F10 RID: 12048 RVA: 0x000BCAD1 File Offset: 0x000BACD1
		[Bindable(true)]
		[XmlAttribute("RoleId")]
		public int? RoleId
		{
			get
			{
				return base.GetColumnValue<int?>(SysScreen.Columns.RoleId);
			}
			set
			{
				base.SetColumnValue(SysScreen.Columns.RoleId, value);
			}
		}

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06002F11 RID: 12049 RVA: 0x000BCAE8 File Offset: 0x000BACE8
		// (set) Token: 0x06002F12 RID: 12050 RVA: 0x000BCB05 File Offset: 0x000BAD05
		[XmlAttribute("UserId")]
		[Bindable(true)]
		public string UserId
		{
			get
			{
				return base.GetColumnValue<string>(SysScreen.Columns.UserId);
			}
			set
			{
				base.SetColumnValue(SysScreen.Columns.UserId, value);
			}
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06002F13 RID: 12051 RVA: 0x000BCB18 File Offset: 0x000BAD18
		// (set) Token: 0x06002F14 RID: 12052 RVA: 0x000BCB35 File Offset: 0x000BAD35
		[Bindable(true)]
		[XmlAttribute("CreatedDate")]
		public DateTime? CreatedDate
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysScreen.Columns.CreatedDate);
			}
			set
			{
				base.SetColumnValue(SysScreen.Columns.CreatedDate, value);
			}
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x000BCB4C File Offset: 0x000BAD4C
		public static void Insert(int? varRoleId, string varUserId, DateTime? varCreatedDate)
		{
			SysScreen sysScreen = new SysScreen();
			sysScreen.RoleId = varRoleId;
			sysScreen.UserId = varUserId;
			sysScreen.CreatedDate = varCreatedDate;
			if (HttpContext.Current != null)
			{
				sysScreen.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysScreen.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x000BCBB8 File Offset: 0x000BADB8
		public static void Update(int varId, int? varRoleId, string varUserId, DateTime? varCreatedDate)
		{
			SysScreen sysScreen = new SysScreen();
			sysScreen.Id = varId;
			sysScreen.RoleId = varRoleId;
			sysScreen.UserId = varUserId;
			sysScreen.CreatedDate = varCreatedDate;
			sysScreen.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysScreen.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysScreen.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06002F17 RID: 12055 RVA: 0x000BCC34 File Offset: 0x000BAE34
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysScreen.Schema.Columns[0];
			}
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06002F18 RID: 12056 RVA: 0x000BCC58 File Offset: 0x000BAE58
		public static TableSchema.TableColumn RoleIdColumn
		{
			get
			{
				return SysScreen.Schema.Columns[1];
			}
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06002F19 RID: 12057 RVA: 0x000BCC7C File Offset: 0x000BAE7C
		public static TableSchema.TableColumn UserIdColumn
		{
			get
			{
				return SysScreen.Schema.Columns[2];
			}
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06002F1A RID: 12058 RVA: 0x000BCCA0 File Offset: 0x000BAEA0
		public static TableSchema.TableColumn CreatedDateColumn
		{
			get
			{
				return SysScreen.Schema.Columns[3];
			}
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x000BCCC4 File Offset: 0x000BAEC4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x000BCCDC File Offset: 0x000BAEDC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x000BCCF4 File Offset: 0x000BAEF4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x000BCCFC File Offset: 0x000BAEFC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x000BCD05 File Offset: 0x000BAF05
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002F20 RID: 12064 RVA: 0x000BCD0E File Offset: 0x000BAF0E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002F21 RID: 12065 RVA: 0x000BCD18 File Offset: 0x000BAF18
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002F22 RID: 12066 RVA: 0x000BCD30 File Offset: 0x000BAF30
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002F23 RID: 12067 RVA: 0x000BCD48 File Offset: 0x000BAF48
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x000BCD60 File Offset: 0x000BAF60
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x000BCD78 File Offset: 0x000BAF78
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x000BCD90 File Offset: 0x000BAF90
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x000BCDA7 File Offset: 0x000BAFA7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x000BCDAF File Offset: 0x000BAFAF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002F29 RID: 12073 RVA: 0x000BCDB7 File Offset: 0x000BAFB7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x000BCDC0 File Offset: 0x000BAFC0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x000BCDD8 File Offset: 0x000BAFD8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x000BCDF0 File Offset: 0x000BAFF0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002F2D RID: 12077 RVA: 0x000BCE08 File Offset: 0x000BB008
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002F2E RID: 12078 RVA: 0x000BCE1F File Offset: 0x000BB01F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002F2F RID: 12079 RVA: 0x000BCE2C File Offset: 0x000BB02C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x000BCE44 File Offset: 0x000BB044
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x000BCE5C File Offset: 0x000BB05C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x000BCE74 File Offset: 0x000BB074
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x000BCE8C File Offset: 0x000BB08C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x000BCEA4 File Offset: 0x000BB0A4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x000BCEB0 File Offset: 0x000BB0B0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x000BCEC7 File Offset: 0x000BB0C7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002F37 RID: 12087 RVA: 0x000BCED0 File Offset: 0x000BB0D0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002F38 RID: 12088 RVA: 0x000BCEDC File Offset: 0x000BB0DC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002F39 RID: 12089 RVA: 0x000BCEF3 File Offset: 0x000BB0F3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002F3A RID: 12090 RVA: 0x000BCEFB File Offset: 0x000BB0FB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002F3B RID: 12091 RVA: 0x000BCF03 File Offset: 0x000BB103
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x000BCF0C File Offset: 0x000BB10C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x000BCF23 File Offset: 0x000BB123
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x000BCF2C File Offset: 0x000BB12C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x000BCF43 File Offset: 0x000BB143
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x000BCF4C File Offset: 0x000BB14C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x000BCF64 File Offset: 0x000BB164
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x000BCF7C File Offset: 0x000BB17C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000185 RID: 389
		public struct Columns
		{
			// Token: 0x0400088D RID: 2189
			public static string Id = "ID";

			// Token: 0x0400088E RID: 2190
			public static string RoleId = "Role_ID";

			// Token: 0x0400088F RID: 2191
			public static string UserId = "User_ID";

			// Token: 0x04000890 RID: 2192
			public static string CreatedDate = "CreatedDate";
		}
	}
}
