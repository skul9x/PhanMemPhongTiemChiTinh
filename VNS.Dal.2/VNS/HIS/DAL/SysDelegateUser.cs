using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001DC RID: 476
	[Serializable]
	public class SysDelegateUser : ActiveRecord<SysDelegateUser>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003EF0 RID: 16112 RVA: 0x00108228 File Offset: 0x00106428
		public SysDelegateUser()
		{
			SysDelegateUser.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003EF1 RID: 16113 RVA: 0x00108247 File Offset: 0x00106447
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003EF2 RID: 16114 RVA: 0x00108254 File Offset: 0x00106454
		public SysDelegateUser(bool useDatabaseDefaults)
		{
			SysDelegateUser.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003EF3 RID: 16115 RVA: 0x00108286 File Offset: 0x00106486
		public SysDelegateUser(object keyID)
		{
			SysDelegateUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003EF4 RID: 16116 RVA: 0x001082A6 File Offset: 0x001064A6
		public SysDelegateUser(string columnName, object columnValue)
		{
			SysDelegateUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003EF5 RID: 16117 RVA: 0x001082C7 File Offset: 0x001064C7
		protected static void SetSQLProps()
		{
			SysDelegateUser.GetTableSchema();
		}

		// Token: 0x06003EF6 RID: 16118 RVA: 0x001082D0 File Offset: 0x001064D0
		public static Query CreateQuery()
		{
			return new Query(SysDelegateUser.Schema);
		}

		// Token: 0x17001682 RID: 5762
		// (get) Token: 0x06003EF7 RID: 16119 RVA: 0x001082EC File Offset: 0x001064EC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysDelegateUser>.BaseSchema == null)
				{
					SysDelegateUser.SetSQLProps();
				}
				return RecordBase<SysDelegateUser>.BaseSchema;
			}
		}

		// Token: 0x06003EF8 RID: 16120 RVA: 0x00108318 File Offset: 0x00106518
		private static void GetTableSchema()
		{
			if (!RecordBase<SysDelegateUser>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_DelegateUser", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "BranchID";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "MainUser";
				tableColumn3.DataType = DbType.String;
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
				tableColumn4.ColumnName = "DelegateUser";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<SysDelegateUser>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_DelegateUser", table);
			}
		}

		// Token: 0x17001683 RID: 5763
		// (get) Token: 0x06003EF9 RID: 16121 RVA: 0x0010855C File Offset: 0x0010675C
		// (set) Token: 0x06003EFA RID: 16122 RVA: 0x00108579 File Offset: 0x00106779
		[Bindable(true)]
		[XmlAttribute("Id")]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(SysDelegateUser.Columns.Id);
			}
			set
			{
				base.SetColumnValue(SysDelegateUser.Columns.Id, value);
			}
		}

		// Token: 0x17001684 RID: 5764
		// (get) Token: 0x06003EFB RID: 16123 RVA: 0x00108590 File Offset: 0x00106790
		// (set) Token: 0x06003EFC RID: 16124 RVA: 0x001085AD File Offset: 0x001067AD
		[Bindable(true)]
		[XmlAttribute("BranchID")]
		public string BranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysDelegateUser.Columns.BranchID);
			}
			set
			{
				base.SetColumnValue(SysDelegateUser.Columns.BranchID, value);
			}
		}

		// Token: 0x17001685 RID: 5765
		// (get) Token: 0x06003EFD RID: 16125 RVA: 0x001085C0 File Offset: 0x001067C0
		// (set) Token: 0x06003EFE RID: 16126 RVA: 0x001085DD File Offset: 0x001067DD
		[XmlAttribute("MainUser")]
		[Bindable(true)]
		public string MainUser
		{
			get
			{
				return base.GetColumnValue<string>(SysDelegateUser.Columns.MainUser);
			}
			set
			{
				base.SetColumnValue(SysDelegateUser.Columns.MainUser, value);
			}
		}

		// Token: 0x17001686 RID: 5766
		// (get) Token: 0x06003EFF RID: 16127 RVA: 0x001085F0 File Offset: 0x001067F0
		// (set) Token: 0x06003F00 RID: 16128 RVA: 0x0010860D File Offset: 0x0010680D
		[XmlAttribute("DelegateUser")]
		[Bindable(true)]
		public string DelegateUser
		{
			get
			{
				return base.GetColumnValue<string>(SysDelegateUser.Columns.DelegateUser);
			}
			set
			{
				base.SetColumnValue(SysDelegateUser.Columns.DelegateUser, value);
			}
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x00108620 File Offset: 0x00106820
		public static void Insert(string varBranchID, string varMainUser, string varDelegateUser)
		{
			SysDelegateUser sysDelegateUser = new SysDelegateUser();
			sysDelegateUser.BranchID = varBranchID;
			sysDelegateUser.MainUser = varMainUser;
			sysDelegateUser.DelegateUser = varDelegateUser;
			if (HttpContext.Current != null)
			{
				sysDelegateUser.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysDelegateUser.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x0010868C File Offset: 0x0010688C
		public static void Update(int varId, string varBranchID, string varMainUser, string varDelegateUser)
		{
			SysDelegateUser sysDelegateUser = new SysDelegateUser();
			sysDelegateUser.Id = varId;
			sysDelegateUser.BranchID = varBranchID;
			sysDelegateUser.MainUser = varMainUser;
			sysDelegateUser.DelegateUser = varDelegateUser;
			sysDelegateUser.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysDelegateUser.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysDelegateUser.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001687 RID: 5767
		// (get) Token: 0x06003F03 RID: 16131 RVA: 0x00108708 File Offset: 0x00106908
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysDelegateUser.Schema.Columns[0];
			}
		}

		// Token: 0x17001688 RID: 5768
		// (get) Token: 0x06003F04 RID: 16132 RVA: 0x0010872C File Offset: 0x0010692C
		public static TableSchema.TableColumn BranchIDColumn
		{
			get
			{
				return SysDelegateUser.Schema.Columns[1];
			}
		}

		// Token: 0x17001689 RID: 5769
		// (get) Token: 0x06003F05 RID: 16133 RVA: 0x00108750 File Offset: 0x00106950
		public static TableSchema.TableColumn MainUserColumn
		{
			get
			{
				return SysDelegateUser.Schema.Columns[2];
			}
		}

		// Token: 0x1700168A RID: 5770
		// (get) Token: 0x06003F06 RID: 16134 RVA: 0x00108774 File Offset: 0x00106974
		public static TableSchema.TableColumn DelegateUserColumn
		{
			get
			{
				return SysDelegateUser.Schema.Columns[3];
			}
		}

		// Token: 0x06003F07 RID: 16135 RVA: 0x00108798 File Offset: 0x00106998
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003F08 RID: 16136 RVA: 0x001087B0 File Offset: 0x001069B0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003F09 RID: 16137 RVA: 0x001087C8 File Offset: 0x001069C8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003F0A RID: 16138 RVA: 0x001087D0 File Offset: 0x001069D0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003F0B RID: 16139 RVA: 0x001087D9 File Offset: 0x001069D9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003F0C RID: 16140 RVA: 0x001087E2 File Offset: 0x001069E2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003F0D RID: 16141 RVA: 0x001087EC File Offset: 0x001069EC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003F0E RID: 16142 RVA: 0x00108804 File Offset: 0x00106A04
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003F0F RID: 16143 RVA: 0x0010881C File Offset: 0x00106A1C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003F10 RID: 16144 RVA: 0x00108834 File Offset: 0x00106A34
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003F11 RID: 16145 RVA: 0x0010884C File Offset: 0x00106A4C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003F12 RID: 16146 RVA: 0x00108864 File Offset: 0x00106A64
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003F13 RID: 16147 RVA: 0x0010887B File Offset: 0x00106A7B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003F14 RID: 16148 RVA: 0x00108883 File Offset: 0x00106A83
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003F15 RID: 16149 RVA: 0x0010888B File Offset: 0x00106A8B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003F16 RID: 16150 RVA: 0x00108894 File Offset: 0x00106A94
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003F17 RID: 16151 RVA: 0x001088AC File Offset: 0x00106AAC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003F18 RID: 16152 RVA: 0x001088C4 File Offset: 0x00106AC4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003F19 RID: 16153 RVA: 0x001088DC File Offset: 0x00106ADC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003F1A RID: 16154 RVA: 0x001088F3 File Offset: 0x00106AF3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003F1B RID: 16155 RVA: 0x00108900 File Offset: 0x00106B00
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003F1C RID: 16156 RVA: 0x00108918 File Offset: 0x00106B18
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003F1D RID: 16157 RVA: 0x00108930 File Offset: 0x00106B30
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003F1E RID: 16158 RVA: 0x00108948 File Offset: 0x00106B48
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003F1F RID: 16159 RVA: 0x00108960 File Offset: 0x00106B60
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003F20 RID: 16160 RVA: 0x00108978 File Offset: 0x00106B78
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003F21 RID: 16161 RVA: 0x00108984 File Offset: 0x00106B84
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003F22 RID: 16162 RVA: 0x0010899B File Offset: 0x00106B9B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003F23 RID: 16163 RVA: 0x001089A4 File Offset: 0x00106BA4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003F24 RID: 16164 RVA: 0x001089B0 File Offset: 0x00106BB0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003F25 RID: 16165 RVA: 0x001089C7 File Offset: 0x00106BC7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003F26 RID: 16166 RVA: 0x001089CF File Offset: 0x00106BCF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003F27 RID: 16167 RVA: 0x001089D7 File Offset: 0x00106BD7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003F28 RID: 16168 RVA: 0x001089E0 File Offset: 0x00106BE0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003F29 RID: 16169 RVA: 0x001089F7 File Offset: 0x00106BF7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003F2A RID: 16170 RVA: 0x00108A00 File Offset: 0x00106C00
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003F2B RID: 16171 RVA: 0x00108A17 File Offset: 0x00106C17
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003F2C RID: 16172 RVA: 0x00108A20 File Offset: 0x00106C20
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003F2D RID: 16173 RVA: 0x00108A38 File Offset: 0x00106C38
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003F2E RID: 16174 RVA: 0x00108A50 File Offset: 0x00106C50
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001DD RID: 477
		public struct Columns
		{
			// Token: 0x04000C32 RID: 3122
			public static string Id = "ID";

			// Token: 0x04000C33 RID: 3123
			public static string BranchID = "BranchID";

			// Token: 0x04000C34 RID: 3124
			public static string MainUser = "MainUser";

			// Token: 0x04000C35 RID: 3125
			public static string DelegateUser = "DelegateUser";
		}
	}
}
