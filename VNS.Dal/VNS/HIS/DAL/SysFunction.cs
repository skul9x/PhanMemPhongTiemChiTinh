using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000158 RID: 344
	[Serializable]
	public class SysFunction : ActiveRecord<SysFunction>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002B23 RID: 11043 RVA: 0x000B11D0 File Offset: 0x000AF3D0
		public SysFunction()
		{
			SysFunction.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x000B11EF File Offset: 0x000AF3EF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x000B11FC File Offset: 0x000AF3FC
		public SysFunction(bool useDatabaseDefaults)
		{
			SysFunction.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002B26 RID: 11046 RVA: 0x000B122E File Offset: 0x000AF42E
		public SysFunction(object keyID)
		{
			SysFunction.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x000B124E File Offset: 0x000AF44E
		public SysFunction(string columnName, object columnValue)
		{
			SysFunction.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x000B126F File Offset: 0x000AF46F
		protected static void SetSQLProps()
		{
			SysFunction.GetTableSchema();
		}

		// Token: 0x06002B29 RID: 11049 RVA: 0x000B1278 File Offset: 0x000AF478
		public static Query CreateQuery()
		{
			return new Query(SysFunction.Schema);
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06002B2A RID: 11050 RVA: 0x000B1294 File Offset: 0x000AF494
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysFunction>.BaseSchema == null)
				{
					SysFunction.SetSQLProps();
				}
				return RecordBase<SysFunction>.BaseSchema;
			}
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x000B12C0 File Offset: 0x000AF4C0
		private static void GetTableSchema()
		{
			if (!RecordBase<SysFunction>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Functions", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "PK_iID";
				tableColumn.DataType = DbType.Int64;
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
				tableColumn3.ColumnName = "sFunctionName";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 150;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "sDLLname";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "sFormName";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 100;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "sAssemblyName";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 100;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "bEnable";
				tableColumn7.DataType = DbType.Boolean;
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
				tableColumn8.MaxLength = 1000;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<SysFunction>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Functions", table);
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06002B2C RID: 11052 RVA: 0x000B1700 File Offset: 0x000AF900
		// (set) Token: 0x06002B2D RID: 11053 RVA: 0x000B171D File Offset: 0x000AF91D
		[Bindable(true)]
		[XmlAttribute("PkIid")]
		public long PkIid
		{
			get
			{
				return base.GetColumnValue<long>(SysFunction.Columns.PkIid);
			}
			set
			{
				base.SetColumnValue(SysFunction.Columns.PkIid, value);
			}
		}

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06002B2E RID: 11054 RVA: 0x000B1734 File Offset: 0x000AF934
		// (set) Token: 0x06002B2F RID: 11055 RVA: 0x000B1751 File Offset: 0x000AF951
		[XmlAttribute("FpSBranchID")]
		[Bindable(true)]
		public string FpSBranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysFunction.Columns.FpSBranchID);
			}
			set
			{
				base.SetColumnValue(SysFunction.Columns.FpSBranchID, value);
			}
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06002B30 RID: 11056 RVA: 0x000B1764 File Offset: 0x000AF964
		// (set) Token: 0x06002B31 RID: 11057 RVA: 0x000B1781 File Offset: 0x000AF981
		[Bindable(true)]
		[XmlAttribute("SFunctionName")]
		public string SFunctionName
		{
			get
			{
				return base.GetColumnValue<string>(SysFunction.Columns.SFunctionName);
			}
			set
			{
				base.SetColumnValue(SysFunction.Columns.SFunctionName, value);
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06002B32 RID: 11058 RVA: 0x000B1794 File Offset: 0x000AF994
		// (set) Token: 0x06002B33 RID: 11059 RVA: 0x000B17B1 File Offset: 0x000AF9B1
		[Bindable(true)]
		[XmlAttribute("SDLLname")]
		public string SDLLname
		{
			get
			{
				return base.GetColumnValue<string>(SysFunction.Columns.SDLLname);
			}
			set
			{
				base.SetColumnValue(SysFunction.Columns.SDLLname, value);
			}
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06002B34 RID: 11060 RVA: 0x000B17C4 File Offset: 0x000AF9C4
		// (set) Token: 0x06002B35 RID: 11061 RVA: 0x000B17E1 File Offset: 0x000AF9E1
		[Bindable(true)]
		[XmlAttribute("SFormName")]
		public string SFormName
		{
			get
			{
				return base.GetColumnValue<string>(SysFunction.Columns.SFormName);
			}
			set
			{
				base.SetColumnValue(SysFunction.Columns.SFormName, value);
			}
		}

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06002B36 RID: 11062 RVA: 0x000B17F4 File Offset: 0x000AF9F4
		// (set) Token: 0x06002B37 RID: 11063 RVA: 0x000B1811 File Offset: 0x000AFA11
		[XmlAttribute("SAssemblyName")]
		[Bindable(true)]
		public string SAssemblyName
		{
			get
			{
				return base.GetColumnValue<string>(SysFunction.Columns.SAssemblyName);
			}
			set
			{
				base.SetColumnValue(SysFunction.Columns.SAssemblyName, value);
			}
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06002B38 RID: 11064 RVA: 0x000B1824 File Offset: 0x000AFA24
		// (set) Token: 0x06002B39 RID: 11065 RVA: 0x000B1841 File Offset: 0x000AFA41
		[Bindable(true)]
		[XmlAttribute("BEnable")]
		public bool? BEnable
		{
			get
			{
				return base.GetColumnValue<bool?>(SysFunction.Columns.BEnable);
			}
			set
			{
				base.SetColumnValue(SysFunction.Columns.BEnable, value);
			}
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06002B3A RID: 11066 RVA: 0x000B1858 File Offset: 0x000AFA58
		// (set) Token: 0x06002B3B RID: 11067 RVA: 0x000B1875 File Offset: 0x000AFA75
		[XmlAttribute("SDesc")]
		[Bindable(true)]
		public string SDesc
		{
			get
			{
				return base.GetColumnValue<string>(SysFunction.Columns.SDesc);
			}
			set
			{
				base.SetColumnValue(SysFunction.Columns.SDesc, value);
			}
		}

		// Token: 0x06002B3C RID: 11068 RVA: 0x000B1888 File Offset: 0x000AFA88
		public static void Insert(string varFpSBranchID, string varSFunctionName, string varSDLLname, string varSFormName, string varSAssemblyName, bool? varBEnable, string varSDesc)
		{
			SysFunction sysFunction = new SysFunction();
			sysFunction.FpSBranchID = varFpSBranchID;
			sysFunction.SFunctionName = varSFunctionName;
			sysFunction.SDLLname = varSDLLname;
			sysFunction.SFormName = varSFormName;
			sysFunction.SAssemblyName = varSAssemblyName;
			sysFunction.BEnable = varBEnable;
			sysFunction.SDesc = varSDesc;
			if (HttpContext.Current != null)
			{
				sysFunction.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysFunction.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002B3D RID: 11069 RVA: 0x000B1918 File Offset: 0x000AFB18
		public static void Update(long varPkIid, string varFpSBranchID, string varSFunctionName, string varSDLLname, string varSFormName, string varSAssemblyName, bool? varBEnable, string varSDesc)
		{
			SysFunction sysFunction = new SysFunction();
			sysFunction.PkIid = varPkIid;
			sysFunction.FpSBranchID = varFpSBranchID;
			sysFunction.SFunctionName = varSFunctionName;
			sysFunction.SDLLname = varSDLLname;
			sysFunction.SFormName = varSFormName;
			sysFunction.SAssemblyName = varSAssemblyName;
			sysFunction.BEnable = varBEnable;
			sysFunction.SDesc = varSDesc;
			sysFunction.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysFunction.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysFunction.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06002B3E RID: 11070 RVA: 0x000B19B8 File Offset: 0x000AFBB8
		public static TableSchema.TableColumn PkIidColumn
		{
			get
			{
				return SysFunction.Schema.Columns[0];
			}
		}

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06002B3F RID: 11071 RVA: 0x000B19DC File Offset: 0x000AFBDC
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysFunction.Schema.Columns[1];
			}
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06002B40 RID: 11072 RVA: 0x000B1A00 File Offset: 0x000AFC00
		public static TableSchema.TableColumn SFunctionNameColumn
		{
			get
			{
				return SysFunction.Schema.Columns[2];
			}
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06002B41 RID: 11073 RVA: 0x000B1A24 File Offset: 0x000AFC24
		public static TableSchema.TableColumn SDLLnameColumn
		{
			get
			{
				return SysFunction.Schema.Columns[3];
			}
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06002B42 RID: 11074 RVA: 0x000B1A48 File Offset: 0x000AFC48
		public static TableSchema.TableColumn SFormNameColumn
		{
			get
			{
				return SysFunction.Schema.Columns[4];
			}
		}

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06002B43 RID: 11075 RVA: 0x000B1A6C File Offset: 0x000AFC6C
		public static TableSchema.TableColumn SAssemblyNameColumn
		{
			get
			{
				return SysFunction.Schema.Columns[5];
			}
		}

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06002B44 RID: 11076 RVA: 0x000B1A90 File Offset: 0x000AFC90
		public static TableSchema.TableColumn BEnableColumn
		{
			get
			{
				return SysFunction.Schema.Columns[6];
			}
		}

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06002B45 RID: 11077 RVA: 0x000B1AB4 File Offset: 0x000AFCB4
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysFunction.Schema.Columns[7];
			}
		}

		// Token: 0x06002B46 RID: 11078 RVA: 0x000B1AD8 File Offset: 0x000AFCD8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x000B1AF0 File Offset: 0x000AFCF0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x000B1B08 File Offset: 0x000AFD08
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x000B1B10 File Offset: 0x000AFD10
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x000B1B19 File Offset: 0x000AFD19
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x000B1B22 File Offset: 0x000AFD22
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x000B1B2C File Offset: 0x000AFD2C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002B4D RID: 11085 RVA: 0x000B1B44 File Offset: 0x000AFD44
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x000B1B5C File Offset: 0x000AFD5C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x000B1B74 File Offset: 0x000AFD74
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002B50 RID: 11088 RVA: 0x000B1B8C File Offset: 0x000AFD8C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x000B1BA4 File Offset: 0x000AFDA4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002B52 RID: 11090 RVA: 0x000B1BBB File Offset: 0x000AFDBB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x000B1BC3 File Offset: 0x000AFDC3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002B54 RID: 11092 RVA: 0x000B1BCB File Offset: 0x000AFDCB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x000B1BD4 File Offset: 0x000AFDD4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x000B1BEC File Offset: 0x000AFDEC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x000B1C04 File Offset: 0x000AFE04
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x000B1C1C File Offset: 0x000AFE1C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x000B1C33 File Offset: 0x000AFE33
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002B5A RID: 11098 RVA: 0x000B1C40 File Offset: 0x000AFE40
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002B5B RID: 11099 RVA: 0x000B1C58 File Offset: 0x000AFE58
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002B5C RID: 11100 RVA: 0x000B1C70 File Offset: 0x000AFE70
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002B5D RID: 11101 RVA: 0x000B1C88 File Offset: 0x000AFE88
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002B5E RID: 11102 RVA: 0x000B1CA0 File Offset: 0x000AFEA0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002B5F RID: 11103 RVA: 0x000B1CB8 File Offset: 0x000AFEB8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002B60 RID: 11104 RVA: 0x000B1CC4 File Offset: 0x000AFEC4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002B61 RID: 11105 RVA: 0x000B1CDB File Offset: 0x000AFEDB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002B62 RID: 11106 RVA: 0x000B1CE4 File Offset: 0x000AFEE4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002B63 RID: 11107 RVA: 0x000B1CF0 File Offset: 0x000AFEF0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002B64 RID: 11108 RVA: 0x000B1D07 File Offset: 0x000AFF07
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002B65 RID: 11109 RVA: 0x000B1D0F File Offset: 0x000AFF0F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x000B1D17 File Offset: 0x000AFF17
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x000B1D20 File Offset: 0x000AFF20
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x000B1D37 File Offset: 0x000AFF37
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x000B1D40 File Offset: 0x000AFF40
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x000B1D57 File Offset: 0x000AFF57
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x000B1D60 File Offset: 0x000AFF60
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x000B1D78 File Offset: 0x000AFF78
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002B6D RID: 11117 RVA: 0x000B1D90 File Offset: 0x000AFF90
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000159 RID: 345
		public struct Columns
		{
			// Token: 0x04000815 RID: 2069
			public static string PkIid = "PK_iID";

			// Token: 0x04000816 RID: 2070
			public static string FpSBranchID = "FP_sBranchID";

			// Token: 0x04000817 RID: 2071
			public static string SFunctionName = "sFunctionName";

			// Token: 0x04000818 RID: 2072
			public static string SDLLname = "sDLLname";

			// Token: 0x04000819 RID: 2073
			public static string SFormName = "sFormName";

			// Token: 0x0400081A RID: 2074
			public static string SAssemblyName = "sAssemblyName";

			// Token: 0x0400081B RID: 2075
			public static string BEnable = "bEnable";

			// Token: 0x0400081C RID: 2076
			public static string SDesc = "sDesc";
		}
	}
}
