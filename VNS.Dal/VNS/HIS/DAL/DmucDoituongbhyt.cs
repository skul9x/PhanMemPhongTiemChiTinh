using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000033 RID: 51
	[Serializable]
	public class DmucDoituongbhyt : ActiveRecord<DmucDoituongbhyt>, IActiveRecord, IRecordBase
	{
		// Token: 0x060004CD RID: 1229 RVA: 0x00011854 File Offset: 0x0000FA54
		public DmucDoituongbhyt()
		{
			DmucDoituongbhyt.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00011873 File Offset: 0x0000FA73
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00011880 File Offset: 0x0000FA80
		public DmucDoituongbhyt(bool useDatabaseDefaults)
		{
			DmucDoituongbhyt.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x000118B2 File Offset: 0x0000FAB2
		public DmucDoituongbhyt(object keyID)
		{
			DmucDoituongbhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000118D2 File Offset: 0x0000FAD2
		public DmucDoituongbhyt(string columnName, object columnValue)
		{
			DmucDoituongbhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x000118F3 File Offset: 0x0000FAF3
		protected static void SetSQLProps()
		{
			DmucDoituongbhyt.GetTableSchema();
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000118FC File Offset: 0x0000FAFC
		public static Query CreateQuery()
		{
			return new Query(DmucDoituongbhyt.Schema);
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00011918 File Offset: 0x0000FB18
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucDoituongbhyt>.BaseSchema == null)
				{
					DmucDoituongbhyt.SetSQLProps();
				}
				return RecordBase<DmucDoituongbhyt>.BaseSchema;
			}
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00011944 File Offset: 0x0000FB44
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucDoituongbhyt>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_doituongbhyt", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_doituongbhyt";
				tableColumn.DataType = DbType.Int16;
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
				tableColumn2.ColumnName = "ma_doituongbhyt";
				tableColumn2.DataType = DbType.AnsiString;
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
				tableColumn3.ColumnName = "ten_doituongbhyt";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_nhombhyt";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_doituong_kcb";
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
				tableColumn6.ColumnName = "phantram_bhyt";
				tableColumn6.DataType = DbType.Decimal;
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
				tableColumn7.ColumnName = "laygia_chung";
				tableColumn7.DataType = DbType.Byte;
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
				tableColumn8.ColumnName = "stt_hthi";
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
				tableColumn9.ColumnName = "mota_them";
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
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "danhsach_quyenloi";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 100;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				RecordBase<DmucDoituongbhyt>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_doituongbhyt", table);
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00011E78 File Offset: 0x00010078
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00011E95 File Offset: 0x00010095
		[XmlAttribute("IdDoituongbhyt")]
		[Bindable(true)]
		public short IdDoituongbhyt
		{
			get
			{
				return base.GetColumnValue<short>(DmucDoituongbhyt.Columns.IdDoituongbhyt);
			}
			set
			{
				base.SetColumnValue(DmucDoituongbhyt.Columns.IdDoituongbhyt, value);
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00011EAC File Offset: 0x000100AC
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00011EC9 File Offset: 0x000100C9
		[Bindable(true)]
		[XmlAttribute("MaDoituongbhyt")]
		public string MaDoituongbhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDoituongbhyt.Columns.MaDoituongbhyt);
			}
			set
			{
				base.SetColumnValue(DmucDoituongbhyt.Columns.MaDoituongbhyt, value);
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00011EDC File Offset: 0x000100DC
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x00011EF9 File Offset: 0x000100F9
		[XmlAttribute("TenDoituongbhyt")]
		[Bindable(true)]
		public string TenDoituongbhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDoituongbhyt.Columns.TenDoituongbhyt);
			}
			set
			{
				base.SetColumnValue(DmucDoituongbhyt.Columns.TenDoituongbhyt, value);
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00011F0C File Offset: 0x0001010C
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x00011F29 File Offset: 0x00010129
		[XmlAttribute("MaNhombhyt")]
		[Bindable(true)]
		public string MaNhombhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDoituongbhyt.Columns.MaNhombhyt);
			}
			set
			{
				base.SetColumnValue(DmucDoituongbhyt.Columns.MaNhombhyt, value);
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00011F3C File Offset: 0x0001013C
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x00011F59 File Offset: 0x00010159
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short? IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDoituongbhyt.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(DmucDoituongbhyt.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00011F70 File Offset: 0x00010170
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00011F8D File Offset: 0x0001018D
		[XmlAttribute("PhantramBhyt")]
		[Bindable(true)]
		public decimal? PhantramBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDoituongbhyt.Columns.PhantramBhyt);
			}
			set
			{
				base.SetColumnValue(DmucDoituongbhyt.Columns.PhantramBhyt, value);
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00011FA4 File Offset: 0x000101A4
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00011FC1 File Offset: 0x000101C1
		[Bindable(true)]
		[XmlAttribute("LaygiaChung")]
		public byte? LaygiaChung
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDoituongbhyt.Columns.LaygiaChung);
			}
			set
			{
				base.SetColumnValue(DmucDoituongbhyt.Columns.LaygiaChung, value);
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00011FD8 File Offset: 0x000101D8
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00011FF5 File Offset: 0x000101F5
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short SttHthi
		{
			get
			{
				return base.GetColumnValue<short>(DmucDoituongbhyt.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucDoituongbhyt.Columns.SttHthi, value);
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x0001200C File Offset: 0x0001020C
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00012029 File Offset: 0x00010229
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucDoituongbhyt.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucDoituongbhyt.Columns.MotaThem, value);
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x0001203C File Offset: 0x0001023C
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00012059 File Offset: 0x00010259
		[Bindable(true)]
		[XmlAttribute("DanhsachQuyenloi")]
		public string DanhsachQuyenloi
		{
			get
			{
				return base.GetColumnValue<string>(DmucDoituongbhyt.Columns.DanhsachQuyenloi);
			}
			set
			{
				base.SetColumnValue(DmucDoituongbhyt.Columns.DanhsachQuyenloi, value);
			}
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001206C File Offset: 0x0001026C
		public static void Insert(string varMaDoituongbhyt, string varTenDoituongbhyt, string varMaNhombhyt, short? varIdDoituongKcb, decimal? varPhantramBhyt, byte? varLaygiaChung, short varSttHthi, string varMotaThem, string varDanhsachQuyenloi)
		{
			DmucDoituongbhyt dmucDoituongbhyt = new DmucDoituongbhyt();
			dmucDoituongbhyt.MaDoituongbhyt = varMaDoituongbhyt;
			dmucDoituongbhyt.TenDoituongbhyt = varTenDoituongbhyt;
			dmucDoituongbhyt.MaNhombhyt = varMaNhombhyt;
			dmucDoituongbhyt.IdDoituongKcb = varIdDoituongKcb;
			dmucDoituongbhyt.PhantramBhyt = varPhantramBhyt;
			dmucDoituongbhyt.LaygiaChung = varLaygiaChung;
			dmucDoituongbhyt.SttHthi = varSttHthi;
			dmucDoituongbhyt.MotaThem = varMotaThem;
			dmucDoituongbhyt.DanhsachQuyenloi = varDanhsachQuyenloi;
			if (HttpContext.Current != null)
			{
				dmucDoituongbhyt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDoituongbhyt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001210C File Offset: 0x0001030C
		public static void Update(short varIdDoituongbhyt, string varMaDoituongbhyt, string varTenDoituongbhyt, string varMaNhombhyt, short? varIdDoituongKcb, decimal? varPhantramBhyt, byte? varLaygiaChung, short varSttHthi, string varMotaThem, string varDanhsachQuyenloi)
		{
			DmucDoituongbhyt dmucDoituongbhyt = new DmucDoituongbhyt();
			dmucDoituongbhyt.IdDoituongbhyt = varIdDoituongbhyt;
			dmucDoituongbhyt.MaDoituongbhyt = varMaDoituongbhyt;
			dmucDoituongbhyt.TenDoituongbhyt = varTenDoituongbhyt;
			dmucDoituongbhyt.MaNhombhyt = varMaNhombhyt;
			dmucDoituongbhyt.IdDoituongKcb = varIdDoituongKcb;
			dmucDoituongbhyt.PhantramBhyt = varPhantramBhyt;
			dmucDoituongbhyt.LaygiaChung = varLaygiaChung;
			dmucDoituongbhyt.SttHthi = varSttHthi;
			dmucDoituongbhyt.MotaThem = varMotaThem;
			dmucDoituongbhyt.DanhsachQuyenloi = varDanhsachQuyenloi;
			dmucDoituongbhyt.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucDoituongbhyt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDoituongbhyt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x000121C0 File Offset: 0x000103C0
		public static TableSchema.TableColumn IdDoituongbhytColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[0];
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x000121E4 File Offset: 0x000103E4
		public static TableSchema.TableColumn MaDoituongbhytColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[1];
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00012208 File Offset: 0x00010408
		public static TableSchema.TableColumn TenDoituongbhytColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[2];
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0001222C File Offset: 0x0001042C
		public static TableSchema.TableColumn MaNhombhytColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[3];
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00012250 File Offset: 0x00010450
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[4];
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00012274 File Offset: 0x00010474
		public static TableSchema.TableColumn PhantramBhytColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[5];
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00012298 File Offset: 0x00010498
		public static TableSchema.TableColumn LaygiaChungColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[6];
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x000122BC File Offset: 0x000104BC
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[7];
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x000122E0 File Offset: 0x000104E0
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[8];
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00012304 File Offset: 0x00010504
		public static TableSchema.TableColumn DanhsachQuyenloiColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[9];
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00012328 File Offset: 0x00010528
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00012340 File Offset: 0x00010540
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00012358 File Offset: 0x00010558
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00012360 File Offset: 0x00010560
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00012369 File Offset: 0x00010569
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00012372 File Offset: 0x00010572
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0001237C File Offset: 0x0001057C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00012394 File Offset: 0x00010594
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000123AC File Offset: 0x000105AC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x000123C4 File Offset: 0x000105C4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x000123DC File Offset: 0x000105DC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000123F4 File Offset: 0x000105F4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001240B File Offset: 0x0001060B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00012413 File Offset: 0x00010613
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001241B File Offset: 0x0001061B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00012424 File Offset: 0x00010624
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001243C File Offset: 0x0001063C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00012454 File Offset: 0x00010654
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0001246C File Offset: 0x0001066C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00012483 File Offset: 0x00010683
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00012490 File Offset: 0x00010690
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000124A8 File Offset: 0x000106A8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x000124C0 File Offset: 0x000106C0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x000124D8 File Offset: 0x000106D8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000124F0 File Offset: 0x000106F0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00012508 File Offset: 0x00010708
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00012514 File Offset: 0x00010714
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001252B File Offset: 0x0001072B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00012534 File Offset: 0x00010734
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00012540 File Offset: 0x00010740
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00012557 File Offset: 0x00010757
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001255F File Offset: 0x0001075F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00012567 File Offset: 0x00010767
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00012570 File Offset: 0x00010770
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00012587 File Offset: 0x00010787
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00012590 File Offset: 0x00010790
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x000125A7 File Offset: 0x000107A7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x000125B0 File Offset: 0x000107B0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x000125C8 File Offset: 0x000107C8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x000125E0 File Offset: 0x000107E0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000034 RID: 52
		public struct Columns
		{
			// Token: 0x0400014E RID: 334
			public static string IdDoituongbhyt = "id_doituongbhyt";

			// Token: 0x0400014F RID: 335
			public static string MaDoituongbhyt = "ma_doituongbhyt";

			// Token: 0x04000150 RID: 336
			public static string TenDoituongbhyt = "ten_doituongbhyt";

			// Token: 0x04000151 RID: 337
			public static string MaNhombhyt = "ma_nhombhyt";

			// Token: 0x04000152 RID: 338
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000153 RID: 339
			public static string PhantramBhyt = "phantram_bhyt";

			// Token: 0x04000154 RID: 340
			public static string LaygiaChung = "laygia_chung";

			// Token: 0x04000155 RID: 341
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000156 RID: 342
			public static string MotaThem = "mota_them";

			// Token: 0x04000157 RID: 343
			public static string DanhsachQuyenloi = "danhsach_quyenloi";
		}
	}
}
