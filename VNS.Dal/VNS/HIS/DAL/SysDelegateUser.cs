using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000154 RID: 340
	[Serializable]
	public class SysDelegateUser : ActiveRecord<SysDelegateUser>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002AD8 RID: 10968 RVA: 0x000B0680 File Offset: 0x000AE880
		public SysDelegateUser()
		{
			SysDelegateUser.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x000B069F File Offset: 0x000AE89F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002ADA RID: 10970 RVA: 0x000B06AC File Offset: 0x000AE8AC
		public SysDelegateUser(bool useDatabaseDefaults)
		{
			SysDelegateUser.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x000B06DE File Offset: 0x000AE8DE
		public SysDelegateUser(object keyID)
		{
			SysDelegateUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x000B06FE File Offset: 0x000AE8FE
		public SysDelegateUser(string columnName, object columnValue)
		{
			SysDelegateUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x000B071F File Offset: 0x000AE91F
		protected static void SetSQLProps()
		{
			SysDelegateUser.GetTableSchema();
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x000B0728 File Offset: 0x000AE928
		public static Query CreateQuery()
		{
			return new Query(SysDelegateUser.Schema);
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x000B0744 File Offset: 0x000AE944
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

		// Token: 0x06002AE0 RID: 10976 RVA: 0x000B0770 File Offset: 0x000AE970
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

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06002AE1 RID: 10977 RVA: 0x000B09B4 File Offset: 0x000AEBB4
		// (set) Token: 0x06002AE2 RID: 10978 RVA: 0x000B09D1 File Offset: 0x000AEBD1
		[XmlAttribute("Id")]
		[Bindable(true)]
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

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x000B09E8 File Offset: 0x000AEBE8
		// (set) Token: 0x06002AE4 RID: 10980 RVA: 0x000B0A05 File Offset: 0x000AEC05
		[XmlAttribute("BranchID")]
		[Bindable(true)]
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

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x000B0A18 File Offset: 0x000AEC18
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x000B0A35 File Offset: 0x000AEC35
		[Bindable(true)]
		[XmlAttribute("MainUser")]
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

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06002AE7 RID: 10983 RVA: 0x000B0A48 File Offset: 0x000AEC48
		// (set) Token: 0x06002AE8 RID: 10984 RVA: 0x000B0A65 File Offset: 0x000AEC65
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

		// Token: 0x06002AE9 RID: 10985 RVA: 0x000B0A78 File Offset: 0x000AEC78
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

		// Token: 0x06002AEA RID: 10986 RVA: 0x000B0AE4 File Offset: 0x000AECE4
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

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06002AEB RID: 10987 RVA: 0x000B0B60 File Offset: 0x000AED60
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysDelegateUser.Schema.Columns[0];
			}
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06002AEC RID: 10988 RVA: 0x000B0B84 File Offset: 0x000AED84
		public static TableSchema.TableColumn BranchIDColumn
		{
			get
			{
				return SysDelegateUser.Schema.Columns[1];
			}
		}

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06002AED RID: 10989 RVA: 0x000B0BA8 File Offset: 0x000AEDA8
		public static TableSchema.TableColumn MainUserColumn
		{
			get
			{
				return SysDelegateUser.Schema.Columns[2];
			}
		}

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06002AEE RID: 10990 RVA: 0x000B0BCC File Offset: 0x000AEDCC
		public static TableSchema.TableColumn DelegateUserColumn
		{
			get
			{
				return SysDelegateUser.Schema.Columns[3];
			}
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x000B0BF0 File Offset: 0x000AEDF0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x000B0C08 File Offset: 0x000AEE08
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x000B0C20 File Offset: 0x000AEE20
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x000B0C28 File Offset: 0x000AEE28
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x000B0C31 File Offset: 0x000AEE31
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x000B0C3A File Offset: 0x000AEE3A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002AF5 RID: 10997 RVA: 0x000B0C44 File Offset: 0x000AEE44
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002AF6 RID: 10998 RVA: 0x000B0C5C File Offset: 0x000AEE5C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x000B0C74 File Offset: 0x000AEE74
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x000B0C8C File Offset: 0x000AEE8C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x000B0CA4 File Offset: 0x000AEEA4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x000B0CBC File Offset: 0x000AEEBC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x000B0CD3 File Offset: 0x000AEED3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x000B0CDB File Offset: 0x000AEEDB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x000B0CE3 File Offset: 0x000AEEE3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x000B0CEC File Offset: 0x000AEEEC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002AFF RID: 11007 RVA: 0x000B0D04 File Offset: 0x000AEF04
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002B00 RID: 11008 RVA: 0x000B0D1C File Offset: 0x000AEF1C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x000B0D34 File Offset: 0x000AEF34
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002B02 RID: 11010 RVA: 0x000B0D4B File Offset: 0x000AEF4B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x000B0D58 File Offset: 0x000AEF58
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002B04 RID: 11012 RVA: 0x000B0D70 File Offset: 0x000AEF70
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002B05 RID: 11013 RVA: 0x000B0D88 File Offset: 0x000AEF88
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002B06 RID: 11014 RVA: 0x000B0DA0 File Offset: 0x000AEFA0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x000B0DB8 File Offset: 0x000AEFB8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x000B0DD0 File Offset: 0x000AEFD0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x000B0DDC File Offset: 0x000AEFDC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x000B0DF3 File Offset: 0x000AEFF3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x000B0DFC File Offset: 0x000AEFFC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x000B0E08 File Offset: 0x000AF008
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x000B0E1F File Offset: 0x000AF01F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x000B0E27 File Offset: 0x000AF027
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x000B0E2F File Offset: 0x000AF02F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x000B0E38 File Offset: 0x000AF038
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x000B0E4F File Offset: 0x000AF04F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x000B0E58 File Offset: 0x000AF058
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x000B0E6F File Offset: 0x000AF06F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x000B0E78 File Offset: 0x000AF078
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x000B0E90 File Offset: 0x000AF090
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x000B0EA8 File Offset: 0x000AF0A8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000155 RID: 341
		public struct Columns
		{
			// Token: 0x0400080F RID: 2063
			public static string Id = "ID";

			// Token: 0x04000810 RID: 2064
			public static string BranchID = "BranchID";

			// Token: 0x04000811 RID: 2065
			public static string MainUser = "MainUser";

			// Token: 0x04000812 RID: 2066
			public static string DelegateUser = "DelegateUser";
		}
	}
}
