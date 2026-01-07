using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E4 RID: 484
	[Serializable]
	public class SysGroup : ActiveRecord<SysGroup>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003F93 RID: 16275 RVA: 0x00109D28 File Offset: 0x00107F28
		public SysGroup()
		{
			SysGroup.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003F94 RID: 16276 RVA: 0x00109D47 File Offset: 0x00107F47
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003F95 RID: 16277 RVA: 0x00109D54 File Offset: 0x00107F54
		public SysGroup(bool useDatabaseDefaults)
		{
			SysGroup.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003F96 RID: 16278 RVA: 0x00109D86 File Offset: 0x00107F86
		public SysGroup(object keyID)
		{
			SysGroup.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003F97 RID: 16279 RVA: 0x00109DA6 File Offset: 0x00107FA6
		public SysGroup(string columnName, object columnValue)
		{
			SysGroup.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003F98 RID: 16280 RVA: 0x00109DC7 File Offset: 0x00107FC7
		protected static void SetSQLProps()
		{
			SysGroup.GetTableSchema();
		}

		// Token: 0x06003F99 RID: 16281 RVA: 0x00109DD0 File Offset: 0x00107FD0
		public static Query CreateQuery()
		{
			return new Query(SysGroup.Schema);
		}

		// Token: 0x1700169E RID: 5790
		// (get) Token: 0x06003F9A RID: 16282 RVA: 0x00109DEC File Offset: 0x00107FEC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysGroup>.BaseSchema == null)
				{
					SysGroup.SetSQLProps();
				}
				return RecordBase<SysGroup>.BaseSchema;
			}
		}

		// Token: 0x06003F9B RID: 16283 RVA: 0x00109E18 File Offset: 0x00108018
		private static void GetTableSchema()
		{
			if (!RecordBase<SysGroup>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Groups", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.AutoIncrement = true;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "GroupName";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "IsAdmin";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "((0))";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "Desc";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 255;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "(' ')";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				RecordBase<SysGroup>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Groups", table);
			}
		}

		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x06003F9C RID: 16284 RVA: 0x0010A0D8 File Offset: 0x001082D8
		// (set) Token: 0x06003F9D RID: 16285 RVA: 0x0010A0F5 File Offset: 0x001082F5
		[XmlAttribute("BranchID")]
		[Bindable(true)]
		public string BranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysGroup.Columns.BranchID);
			}
			set
			{
				base.SetColumnValue(SysGroup.Columns.BranchID, value);
			}
		}

		// Token: 0x170016A0 RID: 5792
		// (get) Token: 0x06003F9E RID: 16286 RVA: 0x0010A108 File Offset: 0x00108308
		// (set) Token: 0x06003F9F RID: 16287 RVA: 0x0010A125 File Offset: 0x00108325
		[XmlAttribute("GroupID")]
		[Bindable(true)]
		public int GroupID
		{
			get
			{
				return base.GetColumnValue<int>(SysGroup.Columns.GroupID);
			}
			set
			{
				base.SetColumnValue(SysGroup.Columns.GroupID, value);
			}
		}

		// Token: 0x170016A1 RID: 5793
		// (get) Token: 0x06003FA0 RID: 16288 RVA: 0x0010A13C File Offset: 0x0010833C
		// (set) Token: 0x06003FA1 RID: 16289 RVA: 0x0010A159 File Offset: 0x00108359
		[XmlAttribute("GroupName")]
		[Bindable(true)]
		public string GroupName
		{
			get
			{
				return base.GetColumnValue<string>(SysGroup.Columns.GroupName);
			}
			set
			{
				base.SetColumnValue(SysGroup.Columns.GroupName, value);
			}
		}

		// Token: 0x170016A2 RID: 5794
		// (get) Token: 0x06003FA2 RID: 16290 RVA: 0x0010A16C File Offset: 0x0010836C
		// (set) Token: 0x06003FA3 RID: 16291 RVA: 0x0010A189 File Offset: 0x00108389
		[Bindable(true)]
		[XmlAttribute("IsAdmin")]
		public short IsAdmin
		{
			get
			{
				return base.GetColumnValue<short>(SysGroup.Columns.IsAdmin);
			}
			set
			{
				base.SetColumnValue(SysGroup.Columns.IsAdmin, value);
			}
		}

		// Token: 0x170016A3 RID: 5795
		// (get) Token: 0x06003FA4 RID: 16292 RVA: 0x0010A1A0 File Offset: 0x001083A0
		// (set) Token: 0x06003FA5 RID: 16293 RVA: 0x0010A1BD File Offset: 0x001083BD
		[XmlAttribute("Desc")]
		[Bindable(true)]
		public string Desc
		{
			get
			{
				return base.GetColumnValue<string>(SysGroup.Columns.Desc);
			}
			set
			{
				base.SetColumnValue(SysGroup.Columns.Desc, value);
			}
		}

		// Token: 0x06003FA6 RID: 16294 RVA: 0x0010A1D0 File Offset: 0x001083D0
		public static void Insert(string varBranchID, string varGroupName, short varIsAdmin, string varDesc)
		{
			SysGroup sysGroup = new SysGroup();
			sysGroup.BranchID = varBranchID;
			sysGroup.GroupName = varGroupName;
			sysGroup.IsAdmin = varIsAdmin;
			sysGroup.Desc = varDesc;
			if (HttpContext.Current != null)
			{
				sysGroup.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysGroup.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003FA7 RID: 16295 RVA: 0x0010A244 File Offset: 0x00108444
		public static void Update(string varBranchID, int varGroupID, string varGroupName, short varIsAdmin, string varDesc)
		{
			SysGroup sysGroup = new SysGroup();
			sysGroup.BranchID = varBranchID;
			sysGroup.GroupID = varGroupID;
			sysGroup.GroupName = varGroupName;
			sysGroup.IsAdmin = varIsAdmin;
			sysGroup.Desc = varDesc;
			sysGroup.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysGroup.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysGroup.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170016A4 RID: 5796
		// (get) Token: 0x06003FA8 RID: 16296 RVA: 0x0010A2C8 File Offset: 0x001084C8
		public static TableSchema.TableColumn BranchIDColumn
		{
			get
			{
				return SysGroup.Schema.Columns[0];
			}
		}

		// Token: 0x170016A5 RID: 5797
		// (get) Token: 0x06003FA9 RID: 16297 RVA: 0x0010A2EC File Offset: 0x001084EC
		public static TableSchema.TableColumn GroupIDColumn
		{
			get
			{
				return SysGroup.Schema.Columns[1];
			}
		}

		// Token: 0x170016A6 RID: 5798
		// (get) Token: 0x06003FAA RID: 16298 RVA: 0x0010A310 File Offset: 0x00108510
		public static TableSchema.TableColumn GroupNameColumn
		{
			get
			{
				return SysGroup.Schema.Columns[2];
			}
		}

		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x06003FAB RID: 16299 RVA: 0x0010A334 File Offset: 0x00108534
		public static TableSchema.TableColumn IsAdminColumn
		{
			get
			{
				return SysGroup.Schema.Columns[3];
			}
		}

		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x06003FAC RID: 16300 RVA: 0x0010A358 File Offset: 0x00108558
		public static TableSchema.TableColumn DescColumn
		{
			get
			{
				return SysGroup.Schema.Columns[4];
			}
		}

		// Token: 0x06003FAD RID: 16301 RVA: 0x0010A37C File Offset: 0x0010857C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003FAE RID: 16302 RVA: 0x0010A394 File Offset: 0x00108594
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003FAF RID: 16303 RVA: 0x0010A3AC File Offset: 0x001085AC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003FB0 RID: 16304 RVA: 0x0010A3B4 File Offset: 0x001085B4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003FB1 RID: 16305 RVA: 0x0010A3BD File Offset: 0x001085BD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003FB2 RID: 16306 RVA: 0x0010A3C6 File Offset: 0x001085C6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003FB3 RID: 16307 RVA: 0x0010A3D0 File Offset: 0x001085D0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003FB4 RID: 16308 RVA: 0x0010A3E8 File Offset: 0x001085E8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003FB5 RID: 16309 RVA: 0x0010A400 File Offset: 0x00108600
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x0010A418 File Offset: 0x00108618
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003FB7 RID: 16311 RVA: 0x0010A430 File Offset: 0x00108630
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003FB8 RID: 16312 RVA: 0x0010A448 File Offset: 0x00108648
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003FB9 RID: 16313 RVA: 0x0010A45F File Offset: 0x0010865F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003FBA RID: 16314 RVA: 0x0010A467 File Offset: 0x00108667
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003FBB RID: 16315 RVA: 0x0010A46F File Offset: 0x0010866F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003FBC RID: 16316 RVA: 0x0010A478 File Offset: 0x00108678
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x0010A490 File Offset: 0x00108690
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x0010A4A8 File Offset: 0x001086A8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003FBF RID: 16319 RVA: 0x0010A4C0 File Offset: 0x001086C0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003FC0 RID: 16320 RVA: 0x0010A4D7 File Offset: 0x001086D7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003FC1 RID: 16321 RVA: 0x0010A4E4 File Offset: 0x001086E4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003FC2 RID: 16322 RVA: 0x0010A4FC File Offset: 0x001086FC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003FC3 RID: 16323 RVA: 0x0010A514 File Offset: 0x00108714
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x0010A52C File Offset: 0x0010872C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003FC5 RID: 16325 RVA: 0x0010A544 File Offset: 0x00108744
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x0010A55C File Offset: 0x0010875C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003FC7 RID: 16327 RVA: 0x0010A568 File Offset: 0x00108768
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003FC8 RID: 16328 RVA: 0x0010A57F File Offset: 0x0010877F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003FC9 RID: 16329 RVA: 0x0010A588 File Offset: 0x00108788
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x0010A594 File Offset: 0x00108794
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003FCB RID: 16331 RVA: 0x0010A5AB File Offset: 0x001087AB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003FCC RID: 16332 RVA: 0x0010A5B3 File Offset: 0x001087B3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003FCD RID: 16333 RVA: 0x0010A5BB File Offset: 0x001087BB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003FCE RID: 16334 RVA: 0x0010A5C4 File Offset: 0x001087C4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003FCF RID: 16335 RVA: 0x0010A5DB File Offset: 0x001087DB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003FD0 RID: 16336 RVA: 0x0010A5E4 File Offset: 0x001087E4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003FD1 RID: 16337 RVA: 0x0010A5FB File Offset: 0x001087FB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003FD2 RID: 16338 RVA: 0x0010A604 File Offset: 0x00108804
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003FD3 RID: 16339 RVA: 0x0010A61C File Offset: 0x0010881C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003FD4 RID: 16340 RVA: 0x0010A634 File Offset: 0x00108834
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001E5 RID: 485
		public struct Columns
		{
			// Token: 0x04000C42 RID: 3138
			public static string BranchID = "BranchID";

			// Token: 0x04000C43 RID: 3139
			public static string GroupID = "GroupID";

			// Token: 0x04000C44 RID: 3140
			public static string GroupName = "GroupName";

			// Token: 0x04000C45 RID: 3141
			public static string IsAdmin = "IsAdmin";

			// Token: 0x04000C46 RID: 3142
			public static string Desc = "Desc";
		}
	}
}
