using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D8 RID: 472
	[Serializable]
	public class SysConfigRadio : ActiveRecord<SysConfigRadio>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003EA2 RID: 16034 RVA: 0x001075E4 File Offset: 0x001057E4
		public SysConfigRadio()
		{
			SysConfigRadio.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003EA3 RID: 16035 RVA: 0x00107603 File Offset: 0x00105803
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003EA4 RID: 16036 RVA: 0x00107610 File Offset: 0x00105810
		public SysConfigRadio(bool useDatabaseDefaults)
		{
			SysConfigRadio.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003EA5 RID: 16037 RVA: 0x00107642 File Offset: 0x00105842
		public SysConfigRadio(object keyID)
		{
			SysConfigRadio.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003EA6 RID: 16038 RVA: 0x00107662 File Offset: 0x00105862
		public SysConfigRadio(string columnName, object columnValue)
		{
			SysConfigRadio.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003EA7 RID: 16039 RVA: 0x00107683 File Offset: 0x00105883
		protected static void SetSQLProps()
		{
			SysConfigRadio.GetTableSchema();
		}

		// Token: 0x06003EA8 RID: 16040 RVA: 0x0010768C File Offset: 0x0010588C
		public static Query CreateQuery()
		{
			return new Query(SysConfigRadio.Schema);
		}

		// Token: 0x17001676 RID: 5750
		// (get) Token: 0x06003EA9 RID: 16041 RVA: 0x001076A8 File Offset: 0x001058A8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysConfigRadio>.BaseSchema == null)
				{
					SysConfigRadio.SetSQLProps();
				}
				return RecordBase<SysConfigRadio>.BaseSchema;
			}
		}

		// Token: 0x06003EAA RID: 16042 RVA: 0x001076D4 File Offset: 0x001058D4
		private static void GetTableSchema()
		{
			if (!RecordBase<SysConfigRadio>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("SysConfigRadio", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Sys_ID";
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
				tableColumn2.ColumnName = "User_Name";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "PassWord";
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
				tableColumn4.ColumnName = "Domain";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "PathUNC";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 200;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				RecordBase<SysConfigRadio>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("SysConfigRadio", table);
			}
		}

		// Token: 0x17001677 RID: 5751
		// (get) Token: 0x06003EAB RID: 16043 RVA: 0x00107998 File Offset: 0x00105B98
		// (set) Token: 0x06003EAC RID: 16044 RVA: 0x001079B5 File Offset: 0x00105BB5
		[XmlAttribute("SysId")]
		[Bindable(true)]
		public int SysId
		{
			get
			{
				return base.GetColumnValue<int>(SysConfigRadio.Columns.SysId);
			}
			set
			{
				base.SetColumnValue(SysConfigRadio.Columns.SysId, value);
			}
		}

		// Token: 0x17001678 RID: 5752
		// (get) Token: 0x06003EAD RID: 16045 RVA: 0x001079CC File Offset: 0x00105BCC
		// (set) Token: 0x06003EAE RID: 16046 RVA: 0x001079E9 File Offset: 0x00105BE9
		[XmlAttribute("UserName")]
		[Bindable(true)]
		public string UserName
		{
			get
			{
				return base.GetColumnValue<string>(SysConfigRadio.Columns.UserName);
			}
			set
			{
				base.SetColumnValue(SysConfigRadio.Columns.UserName, value);
			}
		}

		// Token: 0x17001679 RID: 5753
		// (get) Token: 0x06003EAF RID: 16047 RVA: 0x001079FC File Offset: 0x00105BFC
		// (set) Token: 0x06003EB0 RID: 16048 RVA: 0x00107A19 File Offset: 0x00105C19
		[XmlAttribute("PassWord")]
		[Bindable(true)]
		public string PassWord
		{
			get
			{
				return base.GetColumnValue<string>(SysConfigRadio.Columns.PassWord);
			}
			set
			{
				base.SetColumnValue(SysConfigRadio.Columns.PassWord, value);
			}
		}

		// Token: 0x1700167A RID: 5754
		// (get) Token: 0x06003EB1 RID: 16049 RVA: 0x00107A2C File Offset: 0x00105C2C
		// (set) Token: 0x06003EB2 RID: 16050 RVA: 0x00107A49 File Offset: 0x00105C49
		[Bindable(true)]
		[XmlAttribute("Domain")]
		public string Domain
		{
			get
			{
				return base.GetColumnValue<string>(SysConfigRadio.Columns.Domain);
			}
			set
			{
				base.SetColumnValue(SysConfigRadio.Columns.Domain, value);
			}
		}

		// Token: 0x1700167B RID: 5755
		// (get) Token: 0x06003EB3 RID: 16051 RVA: 0x00107A5C File Offset: 0x00105C5C
		// (set) Token: 0x06003EB4 RID: 16052 RVA: 0x00107A79 File Offset: 0x00105C79
		[XmlAttribute("PathUNC")]
		[Bindable(true)]
		public string PathUNC
		{
			get
			{
				return base.GetColumnValue<string>(SysConfigRadio.Columns.PathUNC);
			}
			set
			{
				base.SetColumnValue(SysConfigRadio.Columns.PathUNC, value);
			}
		}

		// Token: 0x06003EB5 RID: 16053 RVA: 0x00107A8C File Offset: 0x00105C8C
		public static void Insert(string varUserName, string varPassWord, string varDomain, string varPathUNC)
		{
			SysConfigRadio sysConfigRadio = new SysConfigRadio();
			sysConfigRadio.UserName = varUserName;
			sysConfigRadio.PassWord = varPassWord;
			sysConfigRadio.Domain = varDomain;
			sysConfigRadio.PathUNC = varPathUNC;
			if (HttpContext.Current != null)
			{
				sysConfigRadio.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysConfigRadio.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003EB6 RID: 16054 RVA: 0x00107B00 File Offset: 0x00105D00
		public static void Update(int varSysId, string varUserName, string varPassWord, string varDomain, string varPathUNC)
		{
			SysConfigRadio sysConfigRadio = new SysConfigRadio();
			sysConfigRadio.SysId = varSysId;
			sysConfigRadio.UserName = varUserName;
			sysConfigRadio.PassWord = varPassWord;
			sysConfigRadio.Domain = varDomain;
			sysConfigRadio.PathUNC = varPathUNC;
			sysConfigRadio.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysConfigRadio.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysConfigRadio.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700167C RID: 5756
		// (get) Token: 0x06003EB7 RID: 16055 RVA: 0x00107B84 File Offset: 0x00105D84
		public static TableSchema.TableColumn SysIdColumn
		{
			get
			{
				return SysConfigRadio.Schema.Columns[0];
			}
		}

		// Token: 0x1700167D RID: 5757
		// (get) Token: 0x06003EB8 RID: 16056 RVA: 0x00107BA8 File Offset: 0x00105DA8
		public static TableSchema.TableColumn UserNameColumn
		{
			get
			{
				return SysConfigRadio.Schema.Columns[1];
			}
		}

		// Token: 0x1700167E RID: 5758
		// (get) Token: 0x06003EB9 RID: 16057 RVA: 0x00107BCC File Offset: 0x00105DCC
		public static TableSchema.TableColumn PassWordColumn
		{
			get
			{
				return SysConfigRadio.Schema.Columns[2];
			}
		}

		// Token: 0x1700167F RID: 5759
		// (get) Token: 0x06003EBA RID: 16058 RVA: 0x00107BF0 File Offset: 0x00105DF0
		public static TableSchema.TableColumn DomainColumn
		{
			get
			{
				return SysConfigRadio.Schema.Columns[3];
			}
		}

		// Token: 0x17001680 RID: 5760
		// (get) Token: 0x06003EBB RID: 16059 RVA: 0x00107C14 File Offset: 0x00105E14
		public static TableSchema.TableColumn PathUNCColumn
		{
			get
			{
				return SysConfigRadio.Schema.Columns[4];
			}
		}

		// Token: 0x06003EBC RID: 16060 RVA: 0x00107C38 File Offset: 0x00105E38
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003EBD RID: 16061 RVA: 0x00107C50 File Offset: 0x00105E50
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003EBE RID: 16062 RVA: 0x00107C68 File Offset: 0x00105E68
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003EBF RID: 16063 RVA: 0x00107C70 File Offset: 0x00105E70
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003EC0 RID: 16064 RVA: 0x00107C79 File Offset: 0x00105E79
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003EC1 RID: 16065 RVA: 0x00107C82 File Offset: 0x00105E82
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003EC2 RID: 16066 RVA: 0x00107C8C File Offset: 0x00105E8C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003EC3 RID: 16067 RVA: 0x00107CA4 File Offset: 0x00105EA4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003EC4 RID: 16068 RVA: 0x00107CBC File Offset: 0x00105EBC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003EC5 RID: 16069 RVA: 0x00107CD4 File Offset: 0x00105ED4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003EC6 RID: 16070 RVA: 0x00107CEC File Offset: 0x00105EEC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003EC7 RID: 16071 RVA: 0x00107D04 File Offset: 0x00105F04
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003EC8 RID: 16072 RVA: 0x00107D1B File Offset: 0x00105F1B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003EC9 RID: 16073 RVA: 0x00107D23 File Offset: 0x00105F23
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003ECA RID: 16074 RVA: 0x00107D2B File Offset: 0x00105F2B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003ECB RID: 16075 RVA: 0x00107D34 File Offset: 0x00105F34
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003ECC RID: 16076 RVA: 0x00107D4C File Offset: 0x00105F4C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003ECD RID: 16077 RVA: 0x00107D64 File Offset: 0x00105F64
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003ECE RID: 16078 RVA: 0x00107D7C File Offset: 0x00105F7C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003ECF RID: 16079 RVA: 0x00107D93 File Offset: 0x00105F93
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003ED0 RID: 16080 RVA: 0x00107DA0 File Offset: 0x00105FA0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003ED1 RID: 16081 RVA: 0x00107DB8 File Offset: 0x00105FB8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003ED2 RID: 16082 RVA: 0x00107DD0 File Offset: 0x00105FD0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003ED3 RID: 16083 RVA: 0x00107DE8 File Offset: 0x00105FE8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003ED4 RID: 16084 RVA: 0x00107E00 File Offset: 0x00106000
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003ED5 RID: 16085 RVA: 0x00107E18 File Offset: 0x00106018
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003ED6 RID: 16086 RVA: 0x00107E24 File Offset: 0x00106024
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003ED7 RID: 16087 RVA: 0x00107E3B File Offset: 0x0010603B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x00107E44 File Offset: 0x00106044
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003ED9 RID: 16089 RVA: 0x00107E50 File Offset: 0x00106050
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003EDA RID: 16090 RVA: 0x00107E67 File Offset: 0x00106067
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003EDB RID: 16091 RVA: 0x00107E6F File Offset: 0x0010606F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003EDC RID: 16092 RVA: 0x00107E77 File Offset: 0x00106077
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003EDD RID: 16093 RVA: 0x00107E80 File Offset: 0x00106080
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003EDE RID: 16094 RVA: 0x00107E97 File Offset: 0x00106097
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003EDF RID: 16095 RVA: 0x00107EA0 File Offset: 0x001060A0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003EE0 RID: 16096 RVA: 0x00107EB7 File Offset: 0x001060B7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003EE1 RID: 16097 RVA: 0x00107EC0 File Offset: 0x001060C0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003EE2 RID: 16098 RVA: 0x00107ED8 File Offset: 0x001060D8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003EE3 RID: 16099 RVA: 0x00107EF0 File Offset: 0x001060F0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001D9 RID: 473
		public struct Columns
		{
			// Token: 0x04000C2B RID: 3115
			public static string SysId = "Sys_ID";

			// Token: 0x04000C2C RID: 3116
			public static string UserName = "User_Name";

			// Token: 0x04000C2D RID: 3117
			public static string PassWord = "PassWord";

			// Token: 0x04000C2E RID: 3118
			public static string Domain = "Domain";

			// Token: 0x04000C2F RID: 3119
			public static string PathUNC = "PathUNC";
		}
	}
}
