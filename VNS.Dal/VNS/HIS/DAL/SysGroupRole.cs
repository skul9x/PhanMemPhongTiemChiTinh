using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000160 RID: 352
	[Serializable]
	public class SysGroupRole : ActiveRecord<SysGroupRole>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002BCA RID: 11210 RVA: 0x000B2E18 File Offset: 0x000B1018
		public SysGroupRole()
		{
			SysGroupRole.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x000B2E37 File Offset: 0x000B1037
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002BCC RID: 11212 RVA: 0x000B2E44 File Offset: 0x000B1044
		public SysGroupRole(bool useDatabaseDefaults)
		{
			SysGroupRole.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002BCD RID: 11213 RVA: 0x000B2E76 File Offset: 0x000B1076
		public SysGroupRole(object keyID)
		{
			SysGroupRole.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x000B2E96 File Offset: 0x000B1096
		public SysGroupRole(string columnName, object columnValue)
		{
			SysGroupRole.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x000B2EB7 File Offset: 0x000B10B7
		protected static void SetSQLProps()
		{
			SysGroupRole.GetTableSchema();
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x000B2EC0 File Offset: 0x000B10C0
		public static Query CreateQuery()
		{
			return new Query(SysGroupRole.Schema);
		}

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06002BD1 RID: 11217 RVA: 0x000B2EDC File Offset: 0x000B10DC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysGroupRole>.BaseSchema == null)
				{
					SysGroupRole.SetSQLProps();
				}
				return RecordBase<SysGroupRole>.BaseSchema;
			}
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x000B2F08 File Offset: 0x000B1108
		private static void GetTableSchema()
		{
			if (!RecordBase<SysGroupRole>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_GroupRoles", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "BranchID";
				tableColumn.DataType = DbType.AnsiString;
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
				tableColumn2.ColumnName = "GroupID";
				tableColumn2.DataType = DbType.Int32;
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
				tableColumn3.ColumnName = "RoleID";
				tableColumn3.DataType = DbType.Int32;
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
				tableColumn4.ColumnName = "ParentRoleID";
				tableColumn4.DataType = DbType.Int32;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = true;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<SysGroupRole>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_GroupRoles", table);
			}
		}

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06002BD3 RID: 11219 RVA: 0x000B3148 File Offset: 0x000B1348
		// (set) Token: 0x06002BD4 RID: 11220 RVA: 0x000B3165 File Offset: 0x000B1365
		[Bindable(true)]
		[XmlAttribute("BranchID")]
		public string BranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysGroupRole.Columns.BranchID);
			}
			set
			{
				base.SetColumnValue(SysGroupRole.Columns.BranchID, value);
			}
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06002BD5 RID: 11221 RVA: 0x000B3178 File Offset: 0x000B1378
		// (set) Token: 0x06002BD6 RID: 11222 RVA: 0x000B3195 File Offset: 0x000B1395
		[XmlAttribute("GroupID")]
		[Bindable(true)]
		public int GroupID
		{
			get
			{
				return base.GetColumnValue<int>(SysGroupRole.Columns.GroupID);
			}
			set
			{
				base.SetColumnValue(SysGroupRole.Columns.GroupID, value);
			}
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06002BD7 RID: 11223 RVA: 0x000B31AC File Offset: 0x000B13AC
		// (set) Token: 0x06002BD8 RID: 11224 RVA: 0x000B31C9 File Offset: 0x000B13C9
		[Bindable(true)]
		[XmlAttribute("RoleID")]
		public int RoleID
		{
			get
			{
				return base.GetColumnValue<int>(SysGroupRole.Columns.RoleID);
			}
			set
			{
				base.SetColumnValue(SysGroupRole.Columns.RoleID, value);
			}
		}

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06002BD9 RID: 11225 RVA: 0x000B31E0 File Offset: 0x000B13E0
		// (set) Token: 0x06002BDA RID: 11226 RVA: 0x000B31FD File Offset: 0x000B13FD
		[XmlAttribute("ParentRoleID")]
		[Bindable(true)]
		public int ParentRoleID
		{
			get
			{
				return base.GetColumnValue<int>(SysGroupRole.Columns.ParentRoleID);
			}
			set
			{
				base.SetColumnValue(SysGroupRole.Columns.ParentRoleID, value);
			}
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x000B3214 File Offset: 0x000B1414
		public static void Insert(string varBranchID, int varGroupID, int varRoleID, int varParentRoleID)
		{
			SysGroupRole sysGroupRole = new SysGroupRole();
			sysGroupRole.BranchID = varBranchID;
			sysGroupRole.GroupID = varGroupID;
			sysGroupRole.RoleID = varRoleID;
			sysGroupRole.ParentRoleID = varParentRoleID;
			if (HttpContext.Current != null)
			{
				sysGroupRole.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysGroupRole.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000B3288 File Offset: 0x000B1488
		public static void Update(string varBranchID, int varGroupID, int varRoleID, int varParentRoleID)
		{
			SysGroupRole sysGroupRole = new SysGroupRole();
			sysGroupRole.BranchID = varBranchID;
			sysGroupRole.GroupID = varGroupID;
			sysGroupRole.RoleID = varRoleID;
			sysGroupRole.ParentRoleID = varParentRoleID;
			sysGroupRole.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysGroupRole.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysGroupRole.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06002BDD RID: 11229 RVA: 0x000B3304 File Offset: 0x000B1504
		public static TableSchema.TableColumn BranchIDColumn
		{
			get
			{
				return SysGroupRole.Schema.Columns[0];
			}
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06002BDE RID: 11230 RVA: 0x000B3328 File Offset: 0x000B1528
		public static TableSchema.TableColumn GroupIDColumn
		{
			get
			{
				return SysGroupRole.Schema.Columns[1];
			}
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06002BDF RID: 11231 RVA: 0x000B334C File Offset: 0x000B154C
		public static TableSchema.TableColumn RoleIDColumn
		{
			get
			{
				return SysGroupRole.Schema.Columns[2];
			}
		}

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06002BE0 RID: 11232 RVA: 0x000B3370 File Offset: 0x000B1570
		public static TableSchema.TableColumn ParentRoleIDColumn
		{
			get
			{
				return SysGroupRole.Schema.Columns[3];
			}
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x000B3394 File Offset: 0x000B1594
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x000B33AC File Offset: 0x000B15AC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x000B33C4 File Offset: 0x000B15C4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x000B33CC File Offset: 0x000B15CC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x000B33D5 File Offset: 0x000B15D5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x000B33DE File Offset: 0x000B15DE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x000B33E8 File Offset: 0x000B15E8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x000B3400 File Offset: 0x000B1600
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x000B3418 File Offset: 0x000B1618
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x000B3430 File Offset: 0x000B1630
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x000B3448 File Offset: 0x000B1648
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x000B3460 File Offset: 0x000B1660
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x000B3477 File Offset: 0x000B1677
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x000B347F File Offset: 0x000B167F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x000B3487 File Offset: 0x000B1687
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x000B3490 File Offset: 0x000B1690
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000B34A8 File Offset: 0x000B16A8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x000B34C0 File Offset: 0x000B16C0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x000B34D8 File Offset: 0x000B16D8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000B34EF File Offset: 0x000B16EF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x000B34FC File Offset: 0x000B16FC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x000B3514 File Offset: 0x000B1714
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x000B352C File Offset: 0x000B172C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x000B3544 File Offset: 0x000B1744
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x000B355C File Offset: 0x000B175C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x000B3574 File Offset: 0x000B1774
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002BFB RID: 11259 RVA: 0x000B3580 File Offset: 0x000B1780
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x000B3597 File Offset: 0x000B1797
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002BFD RID: 11261 RVA: 0x000B35A0 File Offset: 0x000B17A0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002BFE RID: 11262 RVA: 0x000B35AC File Offset: 0x000B17AC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x000B35C3 File Offset: 0x000B17C3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x000B35CB File Offset: 0x000B17CB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x000B35D3 File Offset: 0x000B17D3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002C02 RID: 11266 RVA: 0x000B35DC File Offset: 0x000B17DC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x000B35F3 File Offset: 0x000B17F3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x000B35FC File Offset: 0x000B17FC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x000B3613 File Offset: 0x000B1813
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x000B361C File Offset: 0x000B181C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002C07 RID: 11271 RVA: 0x000B3634 File Offset: 0x000B1834
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x000B364C File Offset: 0x000B184C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000161 RID: 353
		public struct Columns
		{
			// Token: 0x04000826 RID: 2086
			public static string BranchID = "BranchID";

			// Token: 0x04000827 RID: 2087
			public static string GroupID = "GroupID";

			// Token: 0x04000828 RID: 2088
			public static string RoleID = "RoleID";

			// Token: 0x04000829 RID: 2089
			public static string ParentRoleID = "ParentRoleID";
		}
	}
}
