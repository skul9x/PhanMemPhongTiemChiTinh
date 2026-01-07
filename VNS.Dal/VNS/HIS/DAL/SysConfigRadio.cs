using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000150 RID: 336
	[Serializable]
	public class SysConfigRadio : ActiveRecord<SysConfigRadio>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002A8A RID: 10890 RVA: 0x000AFA3C File Offset: 0x000ADC3C
		public SysConfigRadio()
		{
			SysConfigRadio.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x000AFA5B File Offset: 0x000ADC5B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x000AFA68 File Offset: 0x000ADC68
		public SysConfigRadio(bool useDatabaseDefaults)
		{
			SysConfigRadio.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x000AFA9A File Offset: 0x000ADC9A
		public SysConfigRadio(object keyID)
		{
			SysConfigRadio.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x000AFABA File Offset: 0x000ADCBA
		public SysConfigRadio(string columnName, object columnValue)
		{
			SysConfigRadio.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x000AFADB File Offset: 0x000ADCDB
		protected static void SetSQLProps()
		{
			SysConfigRadio.GetTableSchema();
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x000AFAE4 File Offset: 0x000ADCE4
		public static Query CreateQuery()
		{
			return new Query(SysConfigRadio.Schema);
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x000AFB00 File Offset: 0x000ADD00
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

		// Token: 0x06002A92 RID: 10898 RVA: 0x000AFB2C File Offset: 0x000ADD2C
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

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06002A93 RID: 10899 RVA: 0x000AFDF0 File Offset: 0x000ADFF0
		// (set) Token: 0x06002A94 RID: 10900 RVA: 0x000AFE0D File Offset: 0x000AE00D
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

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06002A95 RID: 10901 RVA: 0x000AFE24 File Offset: 0x000AE024
		// (set) Token: 0x06002A96 RID: 10902 RVA: 0x000AFE41 File Offset: 0x000AE041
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

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06002A97 RID: 10903 RVA: 0x000AFE54 File Offset: 0x000AE054
		// (set) Token: 0x06002A98 RID: 10904 RVA: 0x000AFE71 File Offset: 0x000AE071
		[Bindable(true)]
		[XmlAttribute("PassWord")]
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

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06002A99 RID: 10905 RVA: 0x000AFE84 File Offset: 0x000AE084
		// (set) Token: 0x06002A9A RID: 10906 RVA: 0x000AFEA1 File Offset: 0x000AE0A1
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

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06002A9B RID: 10907 RVA: 0x000AFEB4 File Offset: 0x000AE0B4
		// (set) Token: 0x06002A9C RID: 10908 RVA: 0x000AFED1 File Offset: 0x000AE0D1
		[Bindable(true)]
		[XmlAttribute("PathUNC")]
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

		// Token: 0x06002A9D RID: 10909 RVA: 0x000AFEE4 File Offset: 0x000AE0E4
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

		// Token: 0x06002A9E RID: 10910 RVA: 0x000AFF58 File Offset: 0x000AE158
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

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06002A9F RID: 10911 RVA: 0x000AFFDC File Offset: 0x000AE1DC
		public static TableSchema.TableColumn SysIdColumn
		{
			get
			{
				return SysConfigRadio.Schema.Columns[0];
			}
		}

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06002AA0 RID: 10912 RVA: 0x000B0000 File Offset: 0x000AE200
		public static TableSchema.TableColumn UserNameColumn
		{
			get
			{
				return SysConfigRadio.Schema.Columns[1];
			}
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06002AA1 RID: 10913 RVA: 0x000B0024 File Offset: 0x000AE224
		public static TableSchema.TableColumn PassWordColumn
		{
			get
			{
				return SysConfigRadio.Schema.Columns[2];
			}
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06002AA2 RID: 10914 RVA: 0x000B0048 File Offset: 0x000AE248
		public static TableSchema.TableColumn DomainColumn
		{
			get
			{
				return SysConfigRadio.Schema.Columns[3];
			}
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06002AA3 RID: 10915 RVA: 0x000B006C File Offset: 0x000AE26C
		public static TableSchema.TableColumn PathUNCColumn
		{
			get
			{
				return SysConfigRadio.Schema.Columns[4];
			}
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x000B0090 File Offset: 0x000AE290
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x000B00A8 File Offset: 0x000AE2A8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x000B00C0 File Offset: 0x000AE2C0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x000B00C8 File Offset: 0x000AE2C8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x000B00D1 File Offset: 0x000AE2D1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x000B00DA File Offset: 0x000AE2DA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x000B00E4 File Offset: 0x000AE2E4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x000B00FC File Offset: 0x000AE2FC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x000B0114 File Offset: 0x000AE314
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x000B012C File Offset: 0x000AE32C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x000B0144 File Offset: 0x000AE344
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x000B015C File Offset: 0x000AE35C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x000B0173 File Offset: 0x000AE373
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x000B017B File Offset: 0x000AE37B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x000B0183 File Offset: 0x000AE383
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x000B018C File Offset: 0x000AE38C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x000B01A4 File Offset: 0x000AE3A4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x000B01BC File Offset: 0x000AE3BC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x000B01D4 File Offset: 0x000AE3D4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x000B01EB File Offset: 0x000AE3EB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x000B01F8 File Offset: 0x000AE3F8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x000B0210 File Offset: 0x000AE410
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x000B0228 File Offset: 0x000AE428
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x000B0240 File Offset: 0x000AE440
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x000B0258 File Offset: 0x000AE458
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x000B0270 File Offset: 0x000AE470
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x000B027C File Offset: 0x000AE47C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x000B0293 File Offset: 0x000AE493
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x000B029C File Offset: 0x000AE49C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000B02A8 File Offset: 0x000AE4A8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x000B02BF File Offset: 0x000AE4BF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x000B02C7 File Offset: 0x000AE4C7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x000B02CF File Offset: 0x000AE4CF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x000B02D8 File Offset: 0x000AE4D8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x000B02EF File Offset: 0x000AE4EF
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x000B02F8 File Offset: 0x000AE4F8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x000B030F File Offset: 0x000AE50F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x000B0318 File Offset: 0x000AE518
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x000B0330 File Offset: 0x000AE530
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x000B0348 File Offset: 0x000AE548
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000151 RID: 337
		public struct Columns
		{
			// Token: 0x04000808 RID: 2056
			public static string SysId = "Sys_ID";

			// Token: 0x04000809 RID: 2057
			public static string UserName = "User_Name";

			// Token: 0x0400080A RID: 2058
			public static string PassWord = "PassWord";

			// Token: 0x0400080B RID: 2059
			public static string Domain = "Domain";

			// Token: 0x0400080C RID: 2060
			public static string PathUNC = "PathUNC";
		}
	}
}
