using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000083 RID: 131
	[Serializable]
	public class DynamicField : ActiveRecord<DynamicField>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000CE7 RID: 3303 RVA: 0x0002B314 File Offset: 0x00029514
		public DynamicField()
		{
			DynamicField.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0002B333 File Offset: 0x00029533
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0002B340 File Offset: 0x00029540
		public DynamicField(bool useDatabaseDefaults)
		{
			DynamicField.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0002B372 File Offset: 0x00029572
		public DynamicField(object keyID)
		{
			DynamicField.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0002B392 File Offset: 0x00029592
		public DynamicField(string columnName, object columnValue)
		{
			DynamicField.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0002B3B3 File Offset: 0x000295B3
		protected static void SetSQLProps()
		{
			DynamicField.GetTableSchema();
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0002B3BC File Offset: 0x000295BC
		public static Query CreateQuery()
		{
			return new Query(DynamicField.Schema);
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x0002B3D8 File Offset: 0x000295D8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DynamicField>.BaseSchema == null)
				{
					DynamicField.SetSQLProps();
				}
				return RecordBase<DynamicField>.BaseSchema;
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0002B404 File Offset: 0x00029604
		private static void GetTableSchema()
		{
			if (!RecordBase<DynamicField>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("DynamicFields", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "Ma";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 150;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "mota";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 150;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "stt";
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
				tableColumn5.ColumnName = "id_dichvuchitiet";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "bodypart";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "viewposition";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "Rtxt";
				tableColumn8.DataType = DbType.Byte;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "topLabel";
				tableColumn9.DataType = DbType.Byte;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ma_doc";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 20;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				RecordBase<DynamicField>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("DynamicFields", table);
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x0002B93C File Offset: 0x00029B3C
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x0002B959 File Offset: 0x00029B59
		[Bindable(true)]
		[XmlAttribute("Id")]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(DynamicField.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Id, value);
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x0002B970 File Offset: 0x00029B70
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x0002B98D File Offset: 0x00029B8D
		[XmlAttribute("Ma")]
		[Bindable(true)]
		public string Ma
		{
			get
			{
				return base.GetColumnValue<string>(DynamicField.Columns.Ma);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Ma, value);
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x0002B9A0 File Offset: 0x00029BA0
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x0002B9BD File Offset: 0x00029BBD
		[Bindable(true)]
		[XmlAttribute("Mota")]
		public string Mota
		{
			get
			{
				return base.GetColumnValue<string>(DynamicField.Columns.Mota);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Mota, value);
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x0002B9D0 File Offset: 0x00029BD0
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x0002B9ED File Offset: 0x00029BED
		[XmlAttribute("Stt")]
		[Bindable(true)]
		public short? Stt
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicField.Columns.Stt);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Stt, value);
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x0002BA04 File Offset: 0x00029C04
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x0002BA21 File Offset: 0x00029C21
		[XmlAttribute("IdDichvuchitiet")]
		[Bindable(true)]
		public int? IdDichvuchitiet
		{
			get
			{
				return base.GetColumnValue<int?>(DynamicField.Columns.IdDichvuchitiet);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.IdDichvuchitiet, value);
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x0002BA38 File Offset: 0x00029C38
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x0002BA55 File Offset: 0x00029C55
		[XmlAttribute("Bodypart")]
		[Bindable(true)]
		public string Bodypart
		{
			get
			{
				return base.GetColumnValue<string>(DynamicField.Columns.Bodypart);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Bodypart, value);
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x0002BA68 File Offset: 0x00029C68
		// (set) Token: 0x06000CFD RID: 3325 RVA: 0x0002BA85 File Offset: 0x00029C85
		[XmlAttribute("Viewposition")]
		[Bindable(true)]
		public string Viewposition
		{
			get
			{
				return base.GetColumnValue<string>(DynamicField.Columns.Viewposition);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Viewposition, value);
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0002BA98 File Offset: 0x00029C98
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x0002BAB5 File Offset: 0x00029CB5
		[Bindable(true)]
		[XmlAttribute("Rtxt")]
		public byte? Rtxt
		{
			get
			{
				return base.GetColumnValue<byte?>(DynamicField.Columns.Rtxt);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Rtxt, value);
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x0002BACC File Offset: 0x00029CCC
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x0002BAE9 File Offset: 0x00029CE9
		[XmlAttribute("TopLabel")]
		[Bindable(true)]
		public byte? TopLabel
		{
			get
			{
				return base.GetColumnValue<byte?>(DynamicField.Columns.TopLabel);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.TopLabel, value);
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x0002BB00 File Offset: 0x00029D00
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x0002BB1D File Offset: 0x00029D1D
		[XmlAttribute("MaDoc")]
		[Bindable(true)]
		public string MaDoc
		{
			get
			{
				return base.GetColumnValue<string>(DynamicField.Columns.MaDoc);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.MaDoc, value);
			}
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0002BB30 File Offset: 0x00029D30
		public static void Insert(string varMa, string varMota, short? varStt, int? varIdDichvuchitiet, string varBodypart, string varViewposition, byte? varRtxt, byte? varTopLabel, string varMaDoc)
		{
			DynamicField dynamicField = new DynamicField();
			dynamicField.Ma = varMa;
			dynamicField.Mota = varMota;
			dynamicField.Stt = varStt;
			dynamicField.IdDichvuchitiet = varIdDichvuchitiet;
			dynamicField.Bodypart = varBodypart;
			dynamicField.Viewposition = varViewposition;
			dynamicField.Rtxt = varRtxt;
			dynamicField.TopLabel = varTopLabel;
			dynamicField.MaDoc = varMaDoc;
			if (HttpContext.Current != null)
			{
				dynamicField.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicField.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0002BBD0 File Offset: 0x00029DD0
		public static void Update(int varId, string varMa, string varMota, short? varStt, int? varIdDichvuchitiet, string varBodypart, string varViewposition, byte? varRtxt, byte? varTopLabel, string varMaDoc)
		{
			DynamicField dynamicField = new DynamicField();
			dynamicField.Id = varId;
			dynamicField.Ma = varMa;
			dynamicField.Mota = varMota;
			dynamicField.Stt = varStt;
			dynamicField.IdDichvuchitiet = varIdDichvuchitiet;
			dynamicField.Bodypart = varBodypart;
			dynamicField.Viewposition = varViewposition;
			dynamicField.Rtxt = varRtxt;
			dynamicField.TopLabel = varTopLabel;
			dynamicField.MaDoc = varMaDoc;
			dynamicField.IsNew = false;
			if (HttpContext.Current != null)
			{
				dynamicField.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicField.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x0002BC84 File Offset: 0x00029E84
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DynamicField.Schema.Columns[0];
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x0002BCA8 File Offset: 0x00029EA8
		public static TableSchema.TableColumn MaColumn
		{
			get
			{
				return DynamicField.Schema.Columns[1];
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x0002BCCC File Offset: 0x00029ECC
		public static TableSchema.TableColumn MotaColumn
		{
			get
			{
				return DynamicField.Schema.Columns[2];
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x0002BCF0 File Offset: 0x00029EF0
		public static TableSchema.TableColumn SttColumn
		{
			get
			{
				return DynamicField.Schema.Columns[3];
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x0002BD14 File Offset: 0x00029F14
		public static TableSchema.TableColumn IdDichvuchitietColumn
		{
			get
			{
				return DynamicField.Schema.Columns[4];
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x0002BD38 File Offset: 0x00029F38
		public static TableSchema.TableColumn BodypartColumn
		{
			get
			{
				return DynamicField.Schema.Columns[5];
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x0002BD5C File Offset: 0x00029F5C
		public static TableSchema.TableColumn ViewpositionColumn
		{
			get
			{
				return DynamicField.Schema.Columns[6];
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x0002BD80 File Offset: 0x00029F80
		public static TableSchema.TableColumn RtxtColumn
		{
			get
			{
				return DynamicField.Schema.Columns[7];
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x0002BDA4 File Offset: 0x00029FA4
		public static TableSchema.TableColumn TopLabelColumn
		{
			get
			{
				return DynamicField.Schema.Columns[8];
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x0002BDC8 File Offset: 0x00029FC8
		public static TableSchema.TableColumn MaDocColumn
		{
			get
			{
				return DynamicField.Schema.Columns[9];
			}
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0002BDEC File Offset: 0x00029FEC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0002BE04 File Offset: 0x0002A004
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0002BE1C File Offset: 0x0002A01C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0002BE24 File Offset: 0x0002A024
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0002BE2D File Offset: 0x0002A02D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0002BE36 File Offset: 0x0002A036
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0002BE40 File Offset: 0x0002A040
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0002BE58 File Offset: 0x0002A058
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0002BE70 File Offset: 0x0002A070
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0002BE88 File Offset: 0x0002A088
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0002BEA0 File Offset: 0x0002A0A0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0002BEB8 File Offset: 0x0002A0B8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0002BECF File Offset: 0x0002A0CF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0002BED7 File Offset: 0x0002A0D7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0002BEDF File Offset: 0x0002A0DF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0002BEE8 File Offset: 0x0002A0E8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0002BF00 File Offset: 0x0002A100
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0002BF18 File Offset: 0x0002A118
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0002BF30 File Offset: 0x0002A130
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0002BF47 File Offset: 0x0002A147
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x0002BF54 File Offset: 0x0002A154
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0002BF6C File Offset: 0x0002A16C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x0002BF84 File Offset: 0x0002A184
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0002BF9C File Offset: 0x0002A19C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0002BFB4 File Offset: 0x0002A1B4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x0002BFCC File Offset: 0x0002A1CC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x0002BFD8 File Offset: 0x0002A1D8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x0002BFEF File Offset: 0x0002A1EF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x0002BFF8 File Offset: 0x0002A1F8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x0002C004 File Offset: 0x0002A204
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0002C01B File Offset: 0x0002A21B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x0002C023 File Offset: 0x0002A223
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x0002C02B File Offset: 0x0002A22B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x0002C034 File Offset: 0x0002A234
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x0002C04B File Offset: 0x0002A24B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0002C054 File Offset: 0x0002A254
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0002C06B File Offset: 0x0002A26B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0002C074 File Offset: 0x0002A274
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0002C08C File Offset: 0x0002A28C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0002C0A4 File Offset: 0x0002A2A4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000084 RID: 132
		public struct Columns
		{
			// Token: 0x040002AB RID: 683
			public static string Id = "Id";

			// Token: 0x040002AC RID: 684
			public static string Ma = "Ma";

			// Token: 0x040002AD RID: 685
			public static string Mota = "mota";

			// Token: 0x040002AE RID: 686
			public static string Stt = "stt";

			// Token: 0x040002AF RID: 687
			public static string IdDichvuchitiet = "id_dichvuchitiet";

			// Token: 0x040002B0 RID: 688
			public static string Bodypart = "bodypart";

			// Token: 0x040002B1 RID: 689
			public static string Viewposition = "viewposition";

			// Token: 0x040002B2 RID: 690
			public static string Rtxt = "Rtxt";

			// Token: 0x040002B3 RID: 691
			public static string TopLabel = "topLabel";

			// Token: 0x040002B4 RID: 692
			public static string MaDoc = "ma_doc";
		}
	}
}
