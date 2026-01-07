using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200022C RID: 556
	[Serializable]
	public class SysUser : ActiveRecord<SysUser>, IActiveRecord, IRecordBase
	{
		// Token: 0x060045B7 RID: 17847 RVA: 0x0011B46C File Offset: 0x0011966C
		public SysUser()
		{
			SysUser.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060045B8 RID: 17848 RVA: 0x0011B48B File Offset: 0x0011968B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060045B9 RID: 17849 RVA: 0x0011B498 File Offset: 0x00119698
		public SysUser(bool useDatabaseDefaults)
		{
			SysUser.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060045BA RID: 17850 RVA: 0x0011B4CA File Offset: 0x001196CA
		public SysUser(object keyID)
		{
			SysUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060045BB RID: 17851 RVA: 0x0011B4EA File Offset: 0x001196EA
		public SysUser(string columnName, object columnValue)
		{
			SysUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060045BC RID: 17852 RVA: 0x0011B50B File Offset: 0x0011970B
		protected static void SetSQLProps()
		{
			SysUser.GetTableSchema();
		}

		// Token: 0x060045BD RID: 17853 RVA: 0x0011B514 File Offset: 0x00119714
		public static Query CreateQuery()
		{
			return new Query(SysUser.Schema);
		}

		// Token: 0x170017E2 RID: 6114
		// (get) Token: 0x060045BE RID: 17854 RVA: 0x0011B530 File Offset: 0x00119730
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

		// Token: 0x060045BF RID: 17855 RVA: 0x0011B55C File Offset: 0x0011975C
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

		// Token: 0x170017E3 RID: 6115
		// (get) Token: 0x060045C0 RID: 17856 RVA: 0x0011BA14 File Offset: 0x00119C14
		// (set) Token: 0x060045C1 RID: 17857 RVA: 0x0011BA31 File Offset: 0x00119C31
		[XmlAttribute("PkSuid")]
		[Bindable(true)]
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

		// Token: 0x170017E4 RID: 6116
		// (get) Token: 0x060045C2 RID: 17858 RVA: 0x0011BA44 File Offset: 0x00119C44
		// (set) Token: 0x060045C3 RID: 17859 RVA: 0x0011BA61 File Offset: 0x00119C61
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

		// Token: 0x170017E5 RID: 6117
		// (get) Token: 0x060045C4 RID: 17860 RVA: 0x0011BA74 File Offset: 0x00119C74
		// (set) Token: 0x060045C5 RID: 17861 RVA: 0x0011BA91 File Offset: 0x00119C91
		[Bindable(true)]
		[XmlAttribute("SPwd")]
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

		// Token: 0x170017E6 RID: 6118
		// (get) Token: 0x060045C6 RID: 17862 RVA: 0x0011BAA4 File Offset: 0x00119CA4
		// (set) Token: 0x060045C7 RID: 17863 RVA: 0x0011BAC1 File Offset: 0x00119CC1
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

		// Token: 0x170017E7 RID: 6119
		// (get) Token: 0x060045C8 RID: 17864 RVA: 0x0011BAD4 File Offset: 0x00119CD4
		// (set) Token: 0x060045C9 RID: 17865 RVA: 0x0011BAF1 File Offset: 0x00119CF1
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

		// Token: 0x170017E8 RID: 6120
		// (get) Token: 0x060045CA RID: 17866 RVA: 0x0011BB04 File Offset: 0x00119D04
		// (set) Token: 0x060045CB RID: 17867 RVA: 0x0011BB21 File Offset: 0x00119D21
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

		// Token: 0x170017E9 RID: 6121
		// (get) Token: 0x060045CC RID: 17868 RVA: 0x0011BB38 File Offset: 0x00119D38
		// (set) Token: 0x060045CD RID: 17869 RVA: 0x0011BB55 File Offset: 0x00119D55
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

		// Token: 0x170017EA RID: 6122
		// (get) Token: 0x060045CE RID: 17870 RVA: 0x0011BB6C File Offset: 0x00119D6C
		// (set) Token: 0x060045CF RID: 17871 RVA: 0x0011BB89 File Offset: 0x00119D89
		[XmlAttribute("SDesc")]
		[Bindable(true)]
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

		// Token: 0x170017EB RID: 6123
		// (get) Token: 0x060045D0 RID: 17872 RVA: 0x0011BB9C File Offset: 0x00119D9C
		// (set) Token: 0x060045D1 RID: 17873 RVA: 0x0011BBB9 File Offset: 0x00119DB9
		[XmlAttribute("DelegateUser")]
		[Bindable(true)]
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

		// Token: 0x060045D2 RID: 17874 RVA: 0x0011BBCC File Offset: 0x00119DCC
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

		// Token: 0x060045D3 RID: 17875 RVA: 0x0011BC6C File Offset: 0x00119E6C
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

		// Token: 0x170017EC RID: 6124
		// (get) Token: 0x060045D4 RID: 17876 RVA: 0x0011BD14 File Offset: 0x00119F14
		public static TableSchema.TableColumn PkSuidColumn
		{
			get
			{
				return SysUser.Schema.Columns[0];
			}
		}

		// Token: 0x170017ED RID: 6125
		// (get) Token: 0x060045D5 RID: 17877 RVA: 0x0011BD38 File Offset: 0x00119F38
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysUser.Schema.Columns[1];
			}
		}

		// Token: 0x170017EE RID: 6126
		// (get) Token: 0x060045D6 RID: 17878 RVA: 0x0011BD5C File Offset: 0x00119F5C
		public static TableSchema.TableColumn SPwdColumn
		{
			get
			{
				return SysUser.Schema.Columns[2];
			}
		}

		// Token: 0x170017EF RID: 6127
		// (get) Token: 0x060045D7 RID: 17879 RVA: 0x0011BD80 File Offset: 0x00119F80
		public static TableSchema.TableColumn SFullNameColumn
		{
			get
			{
				return SysUser.Schema.Columns[3];
			}
		}

		// Token: 0x170017F0 RID: 6128
		// (get) Token: 0x060045D8 RID: 17880 RVA: 0x0011BDA4 File Offset: 0x00119FA4
		public static TableSchema.TableColumn SDepartColumn
		{
			get
			{
				return SysUser.Schema.Columns[4];
			}
		}

		// Token: 0x170017F1 RID: 6129
		// (get) Token: 0x060045D9 RID: 17881 RVA: 0x0011BDC8 File Offset: 0x00119FC8
		public static TableSchema.TableColumn TDateCreatedColumn
		{
			get
			{
				return SysUser.Schema.Columns[5];
			}
		}

		// Token: 0x170017F2 RID: 6130
		// (get) Token: 0x060045DA RID: 17882 RVA: 0x0011BDEC File Offset: 0x00119FEC
		public static TableSchema.TableColumn ISecurityLevelColumn
		{
			get
			{
				return SysUser.Schema.Columns[6];
			}
		}

		// Token: 0x170017F3 RID: 6131
		// (get) Token: 0x060045DB RID: 17883 RVA: 0x0011BE10 File Offset: 0x0011A010
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysUser.Schema.Columns[7];
			}
		}

		// Token: 0x170017F4 RID: 6132
		// (get) Token: 0x060045DC RID: 17884 RVA: 0x0011BE34 File Offset: 0x0011A034
		public static TableSchema.TableColumn DelegateUserColumn
		{
			get
			{
				return SysUser.Schema.Columns[8];
			}
		}

		// Token: 0x060045DD RID: 17885 RVA: 0x0011BE58 File Offset: 0x0011A058
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060045DE RID: 17886 RVA: 0x0011BE70 File Offset: 0x0011A070
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060045DF RID: 17887 RVA: 0x0011BE88 File Offset: 0x0011A088
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060045E0 RID: 17888 RVA: 0x0011BE90 File Offset: 0x0011A090
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060045E1 RID: 17889 RVA: 0x0011BE99 File Offset: 0x0011A099
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060045E2 RID: 17890 RVA: 0x0011BEA2 File Offset: 0x0011A0A2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060045E3 RID: 17891 RVA: 0x0011BEAC File Offset: 0x0011A0AC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060045E4 RID: 17892 RVA: 0x0011BEC4 File Offset: 0x0011A0C4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060045E5 RID: 17893 RVA: 0x0011BEDC File Offset: 0x0011A0DC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060045E6 RID: 17894 RVA: 0x0011BEF4 File Offset: 0x0011A0F4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060045E7 RID: 17895 RVA: 0x0011BF0C File Offset: 0x0011A10C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060045E8 RID: 17896 RVA: 0x0011BF24 File Offset: 0x0011A124
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060045E9 RID: 17897 RVA: 0x0011BF3B File Offset: 0x0011A13B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060045EA RID: 17898 RVA: 0x0011BF43 File Offset: 0x0011A143
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060045EB RID: 17899 RVA: 0x0011BF4B File Offset: 0x0011A14B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060045EC RID: 17900 RVA: 0x0011BF54 File Offset: 0x0011A154
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060045ED RID: 17901 RVA: 0x0011BF6C File Offset: 0x0011A16C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060045EE RID: 17902 RVA: 0x0011BF84 File Offset: 0x0011A184
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060045EF RID: 17903 RVA: 0x0011BF9C File Offset: 0x0011A19C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060045F0 RID: 17904 RVA: 0x0011BFB3 File Offset: 0x0011A1B3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060045F1 RID: 17905 RVA: 0x0011BFC0 File Offset: 0x0011A1C0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060045F2 RID: 17906 RVA: 0x0011BFD8 File Offset: 0x0011A1D8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060045F3 RID: 17907 RVA: 0x0011BFF0 File Offset: 0x0011A1F0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060045F4 RID: 17908 RVA: 0x0011C008 File Offset: 0x0011A208
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060045F5 RID: 17909 RVA: 0x0011C020 File Offset: 0x0011A220
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060045F6 RID: 17910 RVA: 0x0011C038 File Offset: 0x0011A238
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060045F7 RID: 17911 RVA: 0x0011C044 File Offset: 0x0011A244
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060045F8 RID: 17912 RVA: 0x0011C05B File Offset: 0x0011A25B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060045F9 RID: 17913 RVA: 0x0011C064 File Offset: 0x0011A264
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060045FA RID: 17914 RVA: 0x0011C070 File Offset: 0x0011A270
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060045FB RID: 17915 RVA: 0x0011C087 File Offset: 0x0011A287
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060045FC RID: 17916 RVA: 0x0011C08F File Offset: 0x0011A28F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060045FD RID: 17917 RVA: 0x0011C097 File Offset: 0x0011A297
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060045FE RID: 17918 RVA: 0x0011C0A0 File Offset: 0x0011A2A0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060045FF RID: 17919 RVA: 0x0011C0B7 File Offset: 0x0011A2B7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004600 RID: 17920 RVA: 0x0011C0C0 File Offset: 0x0011A2C0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004601 RID: 17921 RVA: 0x0011C0D7 File Offset: 0x0011A2D7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004602 RID: 17922 RVA: 0x0011C0E0 File Offset: 0x0011A2E0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004603 RID: 17923 RVA: 0x0011C0F8 File Offset: 0x0011A2F8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004604 RID: 17924 RVA: 0x0011C110 File Offset: 0x0011A310
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200022D RID: 557
		public struct Columns
		{
			// Token: 0x04000CF6 RID: 3318
			public static string PkSuid = "PK_sUID";

			// Token: 0x04000CF7 RID: 3319
			public static string FpSBranchID = "FP_sBranchID";

			// Token: 0x04000CF8 RID: 3320
			public static string SPwd = "sPwd";

			// Token: 0x04000CF9 RID: 3321
			public static string SFullName = "sFullName";

			// Token: 0x04000CFA RID: 3322
			public static string SDepart = "sDepart";

			// Token: 0x04000CFB RID: 3323
			public static string TDateCreated = "tDateCreated";

			// Token: 0x04000CFC RID: 3324
			public static string ISecurityLevel = "iSecurityLevel";

			// Token: 0x04000CFD RID: 3325
			public static string SDesc = "sDesc";

			// Token: 0x04000CFE RID: 3326
			public static string DelegateUser = "DelegateUser";
		}
	}
}
