using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200018C RID: 396
	[Serializable]
	public class SysSystemParameter : ActiveRecord<SysSystemParameter>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002F94 RID: 12180 RVA: 0x000BDC04 File Offset: 0x000BBE04
		public SysSystemParameter()
		{
			SysSystemParameter.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x000BDC23 File Offset: 0x000BBE23
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x000BDC30 File Offset: 0x000BBE30
		public SysSystemParameter(bool useDatabaseDefaults)
		{
			SysSystemParameter.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x000BDC62 File Offset: 0x000BBE62
		public SysSystemParameter(object keyID)
		{
			SysSystemParameter.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x000BDC82 File Offset: 0x000BBE82
		public SysSystemParameter(string columnName, object columnValue)
		{
			SysSystemParameter.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x000BDCA3 File Offset: 0x000BBEA3
		protected static void SetSQLProps()
		{
			SysSystemParameter.GetTableSchema();
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x000BDCAC File Offset: 0x000BBEAC
		public static Query CreateQuery()
		{
			return new Query(SysSystemParameter.Schema);
		}

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x06002F9B RID: 12187 RVA: 0x000BDCC8 File Offset: 0x000BBEC8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysSystemParameter>.BaseSchema == null)
				{
					SysSystemParameter.SetSQLProps();
				}
				return RecordBase<SysSystemParameter>.BaseSchema;
			}
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x000BDCF4 File Offset: 0x000BBEF4
		private static void GetTableSchema()
		{
			if (!RecordBase<SysSystemParameter>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_SystemParameters", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ID";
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
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "sName";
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
				tableColumn4.ColumnName = "sDataType";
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
				tableColumn5.ColumnName = "sValue";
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
				tableColumn6.ColumnName = "iMonth";
				tableColumn6.DataType = DbType.Int32;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "iYear";
				tableColumn7.DataType = DbType.Int32;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "iStatus";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "sDesc";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 255;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				RecordBase<SysSystemParameter>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_SystemParameters", table);
			}
		}

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06002F9D RID: 12189 RVA: 0x000BE1AC File Offset: 0x000BC3AC
		// (set) Token: 0x06002F9E RID: 12190 RVA: 0x000BE1C9 File Offset: 0x000BC3C9
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(SysSystemParameter.Columns.Id);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.Id, value);
			}
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06002F9F RID: 12191 RVA: 0x000BE1E0 File Offset: 0x000BC3E0
		// (set) Token: 0x06002FA0 RID: 12192 RVA: 0x000BE1FD File Offset: 0x000BC3FD
		[Bindable(true)]
		[XmlAttribute("FpSBranchID")]
		public string FpSBranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysSystemParameter.Columns.FpSBranchID);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.FpSBranchID, value);
			}
		}

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06002FA1 RID: 12193 RVA: 0x000BE210 File Offset: 0x000BC410
		// (set) Token: 0x06002FA2 RID: 12194 RVA: 0x000BE22D File Offset: 0x000BC42D
		[XmlAttribute("SName")]
		[Bindable(true)]
		public string SName
		{
			get
			{
				return base.GetColumnValue<string>(SysSystemParameter.Columns.SName);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.SName, value);
			}
		}

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x000BE240 File Offset: 0x000BC440
		// (set) Token: 0x06002FA4 RID: 12196 RVA: 0x000BE25D File Offset: 0x000BC45D
		[Bindable(true)]
		[XmlAttribute("SDataType")]
		public string SDataType
		{
			get
			{
				return base.GetColumnValue<string>(SysSystemParameter.Columns.SDataType);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.SDataType, value);
			}
		}

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06002FA5 RID: 12197 RVA: 0x000BE270 File Offset: 0x000BC470
		// (set) Token: 0x06002FA6 RID: 12198 RVA: 0x000BE28D File Offset: 0x000BC48D
		[XmlAttribute("SValue")]
		[Bindable(true)]
		public string SValue
		{
			get
			{
				return base.GetColumnValue<string>(SysSystemParameter.Columns.SValue);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.SValue, value);
			}
		}

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x000BE2A0 File Offset: 0x000BC4A0
		// (set) Token: 0x06002FA8 RID: 12200 RVA: 0x000BE2BD File Offset: 0x000BC4BD
		[XmlAttribute("IMonth")]
		[Bindable(true)]
		public int IMonth
		{
			get
			{
				return base.GetColumnValue<int>(SysSystemParameter.Columns.IMonth);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.IMonth, value);
			}
		}

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06002FA9 RID: 12201 RVA: 0x000BE2D4 File Offset: 0x000BC4D4
		// (set) Token: 0x06002FAA RID: 12202 RVA: 0x000BE2F1 File Offset: 0x000BC4F1
		[Bindable(true)]
		[XmlAttribute("IYear")]
		public int IYear
		{
			get
			{
				return base.GetColumnValue<int>(SysSystemParameter.Columns.IYear);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.IYear, value);
			}
		}

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06002FAB RID: 12203 RVA: 0x000BE308 File Offset: 0x000BC508
		// (set) Token: 0x06002FAC RID: 12204 RVA: 0x000BE325 File Offset: 0x000BC525
		[XmlAttribute("IStatus")]
		[Bindable(true)]
		public short IStatus
		{
			get
			{
				return base.GetColumnValue<short>(SysSystemParameter.Columns.IStatus);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.IStatus, value);
			}
		}

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06002FAD RID: 12205 RVA: 0x000BE33C File Offset: 0x000BC53C
		// (set) Token: 0x06002FAE RID: 12206 RVA: 0x000BE359 File Offset: 0x000BC559
		[Bindable(true)]
		[XmlAttribute("SDesc")]
		public string SDesc
		{
			get
			{
				return base.GetColumnValue<string>(SysSystemParameter.Columns.SDesc);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.SDesc, value);
			}
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x000BE36C File Offset: 0x000BC56C
		public static void Insert(string varFpSBranchID, string varSName, string varSDataType, string varSValue, int varIMonth, int varIYear, short varIStatus, string varSDesc)
		{
			SysSystemParameter sysSystemParameter = new SysSystemParameter();
			sysSystemParameter.FpSBranchID = varFpSBranchID;
			sysSystemParameter.SName = varSName;
			sysSystemParameter.SDataType = varSDataType;
			sysSystemParameter.SValue = varSValue;
			sysSystemParameter.IMonth = varIMonth;
			sysSystemParameter.IYear = varIYear;
			sysSystemParameter.IStatus = varIStatus;
			sysSystemParameter.SDesc = varSDesc;
			if (HttpContext.Current != null)
			{
				sysSystemParameter.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysSystemParameter.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x000BE404 File Offset: 0x000BC604
		public static void Update(long varId, string varFpSBranchID, string varSName, string varSDataType, string varSValue, int varIMonth, int varIYear, short varIStatus, string varSDesc)
		{
			SysSystemParameter sysSystemParameter = new SysSystemParameter();
			sysSystemParameter.Id = varId;
			sysSystemParameter.FpSBranchID = varFpSBranchID;
			sysSystemParameter.SName = varSName;
			sysSystemParameter.SDataType = varSDataType;
			sysSystemParameter.SValue = varSValue;
			sysSystemParameter.IMonth = varIMonth;
			sysSystemParameter.IYear = varIYear;
			sysSystemParameter.IStatus = varIStatus;
			sysSystemParameter.SDesc = varSDesc;
			sysSystemParameter.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysSystemParameter.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysSystemParameter.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x000BE4AC File Offset: 0x000BC6AC
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[0];
			}
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06002FB2 RID: 12210 RVA: 0x000BE4D0 File Offset: 0x000BC6D0
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[1];
			}
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06002FB3 RID: 12211 RVA: 0x000BE4F4 File Offset: 0x000BC6F4
		public static TableSchema.TableColumn SNameColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[2];
			}
		}

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06002FB4 RID: 12212 RVA: 0x000BE518 File Offset: 0x000BC718
		public static TableSchema.TableColumn SDataTypeColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[3];
			}
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06002FB5 RID: 12213 RVA: 0x000BE53C File Offset: 0x000BC73C
		public static TableSchema.TableColumn SValueColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[4];
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06002FB6 RID: 12214 RVA: 0x000BE560 File Offset: 0x000BC760
		public static TableSchema.TableColumn IMonthColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[5];
			}
		}

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06002FB7 RID: 12215 RVA: 0x000BE584 File Offset: 0x000BC784
		public static TableSchema.TableColumn IYearColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[6];
			}
		}

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06002FB8 RID: 12216 RVA: 0x000BE5A8 File Offset: 0x000BC7A8
		public static TableSchema.TableColumn IStatusColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[7];
			}
		}

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x000BE5CC File Offset: 0x000BC7CC
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[8];
			}
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x000BE5F0 File Offset: 0x000BC7F0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x000BE608 File Offset: 0x000BC808
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x000BE620 File Offset: 0x000BC820
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x000BE628 File Offset: 0x000BC828
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x000BE631 File Offset: 0x000BC831
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x000BE63A File Offset: 0x000BC83A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x000BE644 File Offset: 0x000BC844
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x000BE65C File Offset: 0x000BC85C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x000BE674 File Offset: 0x000BC874
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x000BE68C File Offset: 0x000BC88C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x000BE6A4 File Offset: 0x000BC8A4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x000BE6BC File Offset: 0x000BC8BC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x000BE6D3 File Offset: 0x000BC8D3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002FC7 RID: 12231 RVA: 0x000BE6DB File Offset: 0x000BC8DB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x000BE6E3 File Offset: 0x000BC8E3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x000BE6EC File Offset: 0x000BC8EC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x000BE704 File Offset: 0x000BC904
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x000BE71C File Offset: 0x000BC91C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x000BE734 File Offset: 0x000BC934
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x000BE74B File Offset: 0x000BC94B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x000BE758 File Offset: 0x000BC958
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x000BE770 File Offset: 0x000BC970
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002FD0 RID: 12240 RVA: 0x000BE788 File Offset: 0x000BC988
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x000BE7A0 File Offset: 0x000BC9A0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x000BE7B8 File Offset: 0x000BC9B8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x000BE7D0 File Offset: 0x000BC9D0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002FD4 RID: 12244 RVA: 0x000BE7DC File Offset: 0x000BC9DC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x000BE7F3 File Offset: 0x000BC9F3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x000BE7FC File Offset: 0x000BC9FC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x000BE808 File Offset: 0x000BCA08
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002FD8 RID: 12248 RVA: 0x000BE81F File Offset: 0x000BCA1F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002FD9 RID: 12249 RVA: 0x000BE827 File Offset: 0x000BCA27
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x000BE82F File Offset: 0x000BCA2F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x000BE838 File Offset: 0x000BCA38
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x000BE84F File Offset: 0x000BCA4F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x000BE858 File Offset: 0x000BCA58
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002FDE RID: 12254 RVA: 0x000BE86F File Offset: 0x000BCA6F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x000BE878 File Offset: 0x000BCA78
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x000BE890 File Offset: 0x000BCA90
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x000BE8A8 File Offset: 0x000BCAA8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200018D RID: 397
		public struct Columns
		{
			// Token: 0x04000897 RID: 2199
			public static string Id = "ID";

			// Token: 0x04000898 RID: 2200
			public static string FpSBranchID = "FP_sBranchID";

			// Token: 0x04000899 RID: 2201
			public static string SName = "sName";

			// Token: 0x0400089A RID: 2202
			public static string SDataType = "sDataType";

			// Token: 0x0400089B RID: 2203
			public static string SValue = "sValue";

			// Token: 0x0400089C RID: 2204
			public static string IMonth = "iMonth";

			// Token: 0x0400089D RID: 2205
			public static string IYear = "iYear";

			// Token: 0x0400089E RID: 2206
			public static string IStatus = "iStatus";

			// Token: 0x0400089F RID: 2207
			public static string SDesc = "sDesc";
		}
	}
}
