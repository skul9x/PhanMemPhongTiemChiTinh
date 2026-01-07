using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E0 RID: 480
	[Serializable]
	public class SysFunction : ActiveRecord<SysFunction>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003F3B RID: 16187 RVA: 0x00108D78 File Offset: 0x00106F78
		public SysFunction()
		{
			SysFunction.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003F3C RID: 16188 RVA: 0x00108D97 File Offset: 0x00106F97
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003F3D RID: 16189 RVA: 0x00108DA4 File Offset: 0x00106FA4
		public SysFunction(bool useDatabaseDefaults)
		{
			SysFunction.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003F3E RID: 16190 RVA: 0x00108DD6 File Offset: 0x00106FD6
		public SysFunction(object keyID)
		{
			SysFunction.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003F3F RID: 16191 RVA: 0x00108DF6 File Offset: 0x00106FF6
		public SysFunction(string columnName, object columnValue)
		{
			SysFunction.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003F40 RID: 16192 RVA: 0x00108E17 File Offset: 0x00107017
		protected static void SetSQLProps()
		{
			SysFunction.GetTableSchema();
		}

		// Token: 0x06003F41 RID: 16193 RVA: 0x00108E20 File Offset: 0x00107020
		public static Query CreateQuery()
		{
			return new Query(SysFunction.Schema);
		}

		// Token: 0x1700168C RID: 5772
		// (get) Token: 0x06003F42 RID: 16194 RVA: 0x00108E3C File Offset: 0x0010703C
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

		// Token: 0x06003F43 RID: 16195 RVA: 0x00108E68 File Offset: 0x00107068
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

		// Token: 0x1700168D RID: 5773
		// (get) Token: 0x06003F44 RID: 16196 RVA: 0x001092A8 File Offset: 0x001074A8
		// (set) Token: 0x06003F45 RID: 16197 RVA: 0x001092C5 File Offset: 0x001074C5
		[XmlAttribute("PkIid")]
		[Bindable(true)]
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

		// Token: 0x1700168E RID: 5774
		// (get) Token: 0x06003F46 RID: 16198 RVA: 0x001092DC File Offset: 0x001074DC
		// (set) Token: 0x06003F47 RID: 16199 RVA: 0x001092F9 File Offset: 0x001074F9
		[Bindable(true)]
		[XmlAttribute("FpSBranchID")]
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

		// Token: 0x1700168F RID: 5775
		// (get) Token: 0x06003F48 RID: 16200 RVA: 0x0010930C File Offset: 0x0010750C
		// (set) Token: 0x06003F49 RID: 16201 RVA: 0x00109329 File Offset: 0x00107529
		[XmlAttribute("SFunctionName")]
		[Bindable(true)]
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

		// Token: 0x17001690 RID: 5776
		// (get) Token: 0x06003F4A RID: 16202 RVA: 0x0010933C File Offset: 0x0010753C
		// (set) Token: 0x06003F4B RID: 16203 RVA: 0x00109359 File Offset: 0x00107559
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

		// Token: 0x17001691 RID: 5777
		// (get) Token: 0x06003F4C RID: 16204 RVA: 0x0010936C File Offset: 0x0010756C
		// (set) Token: 0x06003F4D RID: 16205 RVA: 0x00109389 File Offset: 0x00107589
		[XmlAttribute("SFormName")]
		[Bindable(true)]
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

		// Token: 0x17001692 RID: 5778
		// (get) Token: 0x06003F4E RID: 16206 RVA: 0x0010939C File Offset: 0x0010759C
		// (set) Token: 0x06003F4F RID: 16207 RVA: 0x001093B9 File Offset: 0x001075B9
		[Bindable(true)]
		[XmlAttribute("SAssemblyName")]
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

		// Token: 0x17001693 RID: 5779
		// (get) Token: 0x06003F50 RID: 16208 RVA: 0x001093CC File Offset: 0x001075CC
		// (set) Token: 0x06003F51 RID: 16209 RVA: 0x001093E9 File Offset: 0x001075E9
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

		// Token: 0x17001694 RID: 5780
		// (get) Token: 0x06003F52 RID: 16210 RVA: 0x00109400 File Offset: 0x00107600
		// (set) Token: 0x06003F53 RID: 16211 RVA: 0x0010941D File Offset: 0x0010761D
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

		// Token: 0x06003F54 RID: 16212 RVA: 0x00109430 File Offset: 0x00107630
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

		// Token: 0x06003F55 RID: 16213 RVA: 0x001094C0 File Offset: 0x001076C0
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

		// Token: 0x17001695 RID: 5781
		// (get) Token: 0x06003F56 RID: 16214 RVA: 0x00109560 File Offset: 0x00107760
		public static TableSchema.TableColumn PkIidColumn
		{
			get
			{
				return SysFunction.Schema.Columns[0];
			}
		}

		// Token: 0x17001696 RID: 5782
		// (get) Token: 0x06003F57 RID: 16215 RVA: 0x00109584 File Offset: 0x00107784
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysFunction.Schema.Columns[1];
			}
		}

		// Token: 0x17001697 RID: 5783
		// (get) Token: 0x06003F58 RID: 16216 RVA: 0x001095A8 File Offset: 0x001077A8
		public static TableSchema.TableColumn SFunctionNameColumn
		{
			get
			{
				return SysFunction.Schema.Columns[2];
			}
		}

		// Token: 0x17001698 RID: 5784
		// (get) Token: 0x06003F59 RID: 16217 RVA: 0x001095CC File Offset: 0x001077CC
		public static TableSchema.TableColumn SDLLnameColumn
		{
			get
			{
				return SysFunction.Schema.Columns[3];
			}
		}

		// Token: 0x17001699 RID: 5785
		// (get) Token: 0x06003F5A RID: 16218 RVA: 0x001095F0 File Offset: 0x001077F0
		public static TableSchema.TableColumn SFormNameColumn
		{
			get
			{
				return SysFunction.Schema.Columns[4];
			}
		}

		// Token: 0x1700169A RID: 5786
		// (get) Token: 0x06003F5B RID: 16219 RVA: 0x00109614 File Offset: 0x00107814
		public static TableSchema.TableColumn SAssemblyNameColumn
		{
			get
			{
				return SysFunction.Schema.Columns[5];
			}
		}

		// Token: 0x1700169B RID: 5787
		// (get) Token: 0x06003F5C RID: 16220 RVA: 0x00109638 File Offset: 0x00107838
		public static TableSchema.TableColumn BEnableColumn
		{
			get
			{
				return SysFunction.Schema.Columns[6];
			}
		}

		// Token: 0x1700169C RID: 5788
		// (get) Token: 0x06003F5D RID: 16221 RVA: 0x0010965C File Offset: 0x0010785C
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysFunction.Schema.Columns[7];
			}
		}

		// Token: 0x06003F5E RID: 16222 RVA: 0x00109680 File Offset: 0x00107880
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003F5F RID: 16223 RVA: 0x00109698 File Offset: 0x00107898
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003F60 RID: 16224 RVA: 0x001096B0 File Offset: 0x001078B0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003F61 RID: 16225 RVA: 0x001096B8 File Offset: 0x001078B8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003F62 RID: 16226 RVA: 0x001096C1 File Offset: 0x001078C1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003F63 RID: 16227 RVA: 0x001096CA File Offset: 0x001078CA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003F64 RID: 16228 RVA: 0x001096D4 File Offset: 0x001078D4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003F65 RID: 16229 RVA: 0x001096EC File Offset: 0x001078EC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003F66 RID: 16230 RVA: 0x00109704 File Offset: 0x00107904
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003F67 RID: 16231 RVA: 0x0010971C File Offset: 0x0010791C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003F68 RID: 16232 RVA: 0x00109734 File Offset: 0x00107934
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003F69 RID: 16233 RVA: 0x0010974C File Offset: 0x0010794C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003F6A RID: 16234 RVA: 0x00109763 File Offset: 0x00107963
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003F6B RID: 16235 RVA: 0x0010976B File Offset: 0x0010796B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003F6C RID: 16236 RVA: 0x00109773 File Offset: 0x00107973
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003F6D RID: 16237 RVA: 0x0010977C File Offset: 0x0010797C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003F6E RID: 16238 RVA: 0x00109794 File Offset: 0x00107994
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003F6F RID: 16239 RVA: 0x001097AC File Offset: 0x001079AC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003F70 RID: 16240 RVA: 0x001097C4 File Offset: 0x001079C4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003F71 RID: 16241 RVA: 0x001097DB File Offset: 0x001079DB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003F72 RID: 16242 RVA: 0x001097E8 File Offset: 0x001079E8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003F73 RID: 16243 RVA: 0x00109800 File Offset: 0x00107A00
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003F74 RID: 16244 RVA: 0x00109818 File Offset: 0x00107A18
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003F75 RID: 16245 RVA: 0x00109830 File Offset: 0x00107A30
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003F76 RID: 16246 RVA: 0x00109848 File Offset: 0x00107A48
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003F77 RID: 16247 RVA: 0x00109860 File Offset: 0x00107A60
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003F78 RID: 16248 RVA: 0x0010986C File Offset: 0x00107A6C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003F79 RID: 16249 RVA: 0x00109883 File Offset: 0x00107A83
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003F7A RID: 16250 RVA: 0x0010988C File Offset: 0x00107A8C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003F7B RID: 16251 RVA: 0x00109898 File Offset: 0x00107A98
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003F7C RID: 16252 RVA: 0x001098AF File Offset: 0x00107AAF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003F7D RID: 16253 RVA: 0x001098B7 File Offset: 0x00107AB7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003F7E RID: 16254 RVA: 0x001098BF File Offset: 0x00107ABF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003F7F RID: 16255 RVA: 0x001098C8 File Offset: 0x00107AC8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003F80 RID: 16256 RVA: 0x001098DF File Offset: 0x00107ADF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003F81 RID: 16257 RVA: 0x001098E8 File Offset: 0x00107AE8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003F82 RID: 16258 RVA: 0x001098FF File Offset: 0x00107AFF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003F83 RID: 16259 RVA: 0x00109908 File Offset: 0x00107B08
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003F84 RID: 16260 RVA: 0x00109920 File Offset: 0x00107B20
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003F85 RID: 16261 RVA: 0x00109938 File Offset: 0x00107B38
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001E1 RID: 481
		public struct Columns
		{
			// Token: 0x04000C38 RID: 3128
			public static string PkIid = "PK_iID";

			// Token: 0x04000C39 RID: 3129
			public static string FpSBranchID = "FP_sBranchID";

			// Token: 0x04000C3A RID: 3130
			public static string SFunctionName = "sFunctionName";

			// Token: 0x04000C3B RID: 3131
			public static string SDLLname = "sDLLname";

			// Token: 0x04000C3C RID: 3132
			public static string SFormName = "sFormName";

			// Token: 0x04000C3D RID: 3133
			public static string SAssemblyName = "sAssemblyName";

			// Token: 0x04000C3E RID: 3134
			public static string BEnable = "bEnable";

			// Token: 0x04000C3F RID: 3135
			public static string SDesc = "sDesc";
		}
	}
}
