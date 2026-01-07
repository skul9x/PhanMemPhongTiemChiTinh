using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000087 RID: 135
	[Serializable]
	public class DynamicFieldUserCustomSize : ActiveRecord<DynamicFieldUserCustomSize>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000D44 RID: 3396 RVA: 0x0002C480 File Offset: 0x0002A680
		public DynamicFieldUserCustomSize()
		{
			DynamicFieldUserCustomSize.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0002C49F File Offset: 0x0002A69F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0002C4AC File Offset: 0x0002A6AC
		public DynamicFieldUserCustomSize(bool useDatabaseDefaults)
		{
			DynamicFieldUserCustomSize.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0002C4DE File Offset: 0x0002A6DE
		public DynamicFieldUserCustomSize(object keyID)
		{
			DynamicFieldUserCustomSize.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0002C4FE File Offset: 0x0002A6FE
		public DynamicFieldUserCustomSize(string columnName, object columnValue)
		{
			DynamicFieldUserCustomSize.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0002C51F File Offset: 0x0002A71F
		protected static void SetSQLProps()
		{
			DynamicFieldUserCustomSize.GetTableSchema();
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x0002C528 File Offset: 0x0002A728
		public static Query CreateQuery()
		{
			return new Query(DynamicFieldUserCustomSize.Schema);
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x0002C544 File Offset: 0x0002A744
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DynamicFieldUserCustomSize>.BaseSchema == null)
				{
					DynamicFieldUserCustomSize.SetSQLProps();
				}
				return RecordBase<DynamicFieldUserCustomSize>.BaseSchema;
			}
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0002C570 File Offset: 0x0002A770
		private static void GetTableSchema()
		{
			if (!RecordBase<DynamicFieldUserCustomSize>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("DynamicFieldUserCustomSize", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "UID";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 30;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "txtW";
				tableColumn3.DataType = DbType.Int16;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "txtH";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "lblW";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "lblH";
				tableColumn6.DataType = DbType.Int16;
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
				tableColumn7.ColumnName = "W";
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
				tableColumn8.ColumnName = "H";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<DynamicFieldUserCustomSize>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("DynamicFieldUserCustomSize", table);
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0002C9A4 File Offset: 0x0002ABA4
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x0002C9C1 File Offset: 0x0002ABC1
		[Bindable(true)]
		[XmlAttribute("Id")]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(DynamicFieldUserCustomSize.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.Id, value);
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0002C9D8 File Offset: 0x0002ABD8
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x0002C9F5 File Offset: 0x0002ABF5
		[Bindable(true)]
		[XmlAttribute("Uid")]
		public string Uid
		{
			get
			{
				return base.GetColumnValue<string>(DynamicFieldUserCustomSize.Columns.Uid);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.Uid, value);
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x0002CA08 File Offset: 0x0002AC08
		// (set) Token: 0x06000D52 RID: 3410 RVA: 0x0002CA25 File Offset: 0x0002AC25
		[XmlAttribute("TxtW")]
		[Bindable(true)]
		public short? TxtW
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.TxtW);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.TxtW, value);
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x0002CA3C File Offset: 0x0002AC3C
		// (set) Token: 0x06000D54 RID: 3412 RVA: 0x0002CA59 File Offset: 0x0002AC59
		[Bindable(true)]
		[XmlAttribute("TxtH")]
		public short? TxtH
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.TxtH);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.TxtH, value);
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0002CA70 File Offset: 0x0002AC70
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x0002CA8D File Offset: 0x0002AC8D
		[XmlAttribute("LblW")]
		[Bindable(true)]
		public short? LblW
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.LblW);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.LblW, value);
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x0002CAA4 File Offset: 0x0002ACA4
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x0002CAC1 File Offset: 0x0002ACC1
		[Bindable(true)]
		[XmlAttribute("LblH")]
		public short? LblH
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.LblH);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.LblH, value);
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x0002CAD8 File Offset: 0x0002ACD8
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x0002CAF5 File Offset: 0x0002ACF5
		[XmlAttribute("W")]
		[Bindable(true)]
		public short? W
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.W);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.W, value);
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x0002CB0C File Offset: 0x0002AD0C
		// (set) Token: 0x06000D5C RID: 3420 RVA: 0x0002CB29 File Offset: 0x0002AD29
		[XmlAttribute("H")]
		[Bindable(true)]
		public short? H
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.H);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.H, value);
			}
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0002CB40 File Offset: 0x0002AD40
		public static void Insert(int varId, string varUid, short? varTxtW, short? varTxtH, short? varLblW, short? varLblH, short? varW, short? varH)
		{
			DynamicFieldUserCustomSize dynamicFieldUserCustomSize = new DynamicFieldUserCustomSize();
			dynamicFieldUserCustomSize.Id = varId;
			dynamicFieldUserCustomSize.Uid = varUid;
			dynamicFieldUserCustomSize.TxtW = varTxtW;
			dynamicFieldUserCustomSize.TxtH = varTxtH;
			dynamicFieldUserCustomSize.LblW = varLblW;
			dynamicFieldUserCustomSize.LblH = varLblH;
			dynamicFieldUserCustomSize.W = varW;
			dynamicFieldUserCustomSize.H = varH;
			if (HttpContext.Current != null)
			{
				dynamicFieldUserCustomSize.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicFieldUserCustomSize.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0002CBD8 File Offset: 0x0002ADD8
		public static void Update(int varId, string varUid, short? varTxtW, short? varTxtH, short? varLblW, short? varLblH, short? varW, short? varH)
		{
			DynamicFieldUserCustomSize dynamicFieldUserCustomSize = new DynamicFieldUserCustomSize();
			dynamicFieldUserCustomSize.Id = varId;
			dynamicFieldUserCustomSize.Uid = varUid;
			dynamicFieldUserCustomSize.TxtW = varTxtW;
			dynamicFieldUserCustomSize.TxtH = varTxtH;
			dynamicFieldUserCustomSize.LblW = varLblW;
			dynamicFieldUserCustomSize.LblH = varLblH;
			dynamicFieldUserCustomSize.W = varW;
			dynamicFieldUserCustomSize.H = varH;
			dynamicFieldUserCustomSize.IsNew = false;
			if (HttpContext.Current != null)
			{
				dynamicFieldUserCustomSize.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicFieldUserCustomSize.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0002CC78 File Offset: 0x0002AE78
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[0];
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x0002CC9C File Offset: 0x0002AE9C
		public static TableSchema.TableColumn UidColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[1];
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000D61 RID: 3425 RVA: 0x0002CCC0 File Offset: 0x0002AEC0
		public static TableSchema.TableColumn TxtWColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[2];
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x0002CCE4 File Offset: 0x0002AEE4
		public static TableSchema.TableColumn TxtHColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[3];
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0002CD08 File Offset: 0x0002AF08
		public static TableSchema.TableColumn LblWColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[4];
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x0002CD2C File Offset: 0x0002AF2C
		public static TableSchema.TableColumn LblHColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[5];
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x0002CD50 File Offset: 0x0002AF50
		public static TableSchema.TableColumn WColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[6];
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x0002CD74 File Offset: 0x0002AF74
		public static TableSchema.TableColumn HColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[7];
			}
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0002CD98 File Offset: 0x0002AF98
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0002CDB0 File Offset: 0x0002AFB0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0002CDC8 File Offset: 0x0002AFC8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0002CDD0 File Offset: 0x0002AFD0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0002CDD9 File Offset: 0x0002AFD9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0002CDE2 File Offset: 0x0002AFE2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0002CDEC File Offset: 0x0002AFEC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0002CE04 File Offset: 0x0002B004
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0002CE1C File Offset: 0x0002B01C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0002CE34 File Offset: 0x0002B034
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0002CE4C File Offset: 0x0002B04C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0002CE64 File Offset: 0x0002B064
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0002CE7B File Offset: 0x0002B07B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0002CE83 File Offset: 0x0002B083
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0002CE8B File Offset: 0x0002B08B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0002CE94 File Offset: 0x0002B094
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0002CEAC File Offset: 0x0002B0AC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0002CEC4 File Offset: 0x0002B0C4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0002CEDC File Offset: 0x0002B0DC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0002CEF3 File Offset: 0x0002B0F3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0002CF00 File Offset: 0x0002B100
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0002CF18 File Offset: 0x0002B118
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0002CF30 File Offset: 0x0002B130
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0002CF48 File Offset: 0x0002B148
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0002CF60 File Offset: 0x0002B160
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0002CF78 File Offset: 0x0002B178
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0002CF84 File Offset: 0x0002B184
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0002CF9B File Offset: 0x0002B19B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0002CFA4 File Offset: 0x0002B1A4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0002CFB0 File Offset: 0x0002B1B0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x0002CFC7 File Offset: 0x0002B1C7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x0002CFCF File Offset: 0x0002B1CF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x0002CFD7 File Offset: 0x0002B1D7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0002CFE0 File Offset: 0x0002B1E0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0002CFF7 File Offset: 0x0002B1F7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0002D000 File Offset: 0x0002B200
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0002D017 File Offset: 0x0002B217
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0002D020 File Offset: 0x0002B220
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0002D038 File Offset: 0x0002B238
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0002D050 File Offset: 0x0002B250
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000088 RID: 136
		public struct Columns
		{
			// Token: 0x040002B7 RID: 695
			public static string Id = "Id";

			// Token: 0x040002B8 RID: 696
			public static string Uid = "UID";

			// Token: 0x040002B9 RID: 697
			public static string TxtW = "txtW";

			// Token: 0x040002BA RID: 698
			public static string TxtH = "txtH";

			// Token: 0x040002BB RID: 699
			public static string LblW = "lblW";

			// Token: 0x040002BC RID: 700
			public static string LblH = "lblH";

			// Token: 0x040002BD RID: 701
			public static string W = "W";

			// Token: 0x040002BE RID: 702
			public static string H = "H";
		}
	}
}
