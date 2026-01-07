using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000037 RID: 55
	[Serializable]
	public class DmucDoituongkcb : ActiveRecord<DmucDoituongkcb>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600052A RID: 1322 RVA: 0x000129BC File Offset: 0x00010BBC
		public DmucDoituongkcb()
		{
			DmucDoituongkcb.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x000129DB File Offset: 0x00010BDB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x000129E8 File Offset: 0x00010BE8
		public DmucDoituongkcb(bool useDatabaseDefaults)
		{
			DmucDoituongkcb.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00012A1A File Offset: 0x00010C1A
		public DmucDoituongkcb(object keyID)
		{
			DmucDoituongkcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00012A3A File Offset: 0x00010C3A
		public DmucDoituongkcb(string columnName, object columnValue)
		{
			DmucDoituongkcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00012A5B File Offset: 0x00010C5B
		protected static void SetSQLProps()
		{
			DmucDoituongkcb.GetTableSchema();
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00012A64 File Offset: 0x00010C64
		public static Query CreateQuery()
		{
			return new Query(DmucDoituongkcb.Schema);
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00012A80 File Offset: 0x00010C80
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucDoituongkcb>.BaseSchema == null)
				{
					DmucDoituongkcb.SetSQLProps();
				}
				return RecordBase<DmucDoituongkcb>.BaseSchema;
			}
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00012AAC File Offset: 0x00010CAC
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucDoituongkcb>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_doituongkcb", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_doituong_kcb";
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
				tableColumn2.ColumnName = "ten_doituong_kcb";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 100;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "stt_hthi";
				tableColumn3.DataType = DbType.Int16;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "phantram_dungtuyen";
				tableColumn4.DataType = DbType.Decimal;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "phantram_traituyen";
				tableColumn5.DataType = DbType.Decimal;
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
				tableColumn6.ColumnName = "id_loaidoituong_kcb";
				tableColumn6.DataType = DbType.Byte;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "((0))";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ma_doituong_kcb";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 20;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "giathuoc_quanhe";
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
				tableColumn9.ColumnName = "thanhtoan_truockhikham";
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
				tableColumn10.ColumnName = "mota_them";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 255;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "tudong_thanhtoan";
				tableColumn11.DataType = DbType.Byte;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				RecordBase<DmucDoituongkcb>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_doituongkcb", table);
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x00013058 File Offset: 0x00011258
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x00013075 File Offset: 0x00011275
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short>(DmucDoituongkcb.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(DmucDoituongkcb.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0001308C File Offset: 0x0001128C
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x000130A9 File Offset: 0x000112A9
		[XmlAttribute("TenDoituongKcb")]
		[Bindable(true)]
		public string TenDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(DmucDoituongkcb.Columns.TenDoituongKcb);
			}
			set
			{
				base.SetColumnValue(DmucDoituongkcb.Columns.TenDoituongKcb, value);
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x000130BC File Offset: 0x000112BC
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x000130D9 File Offset: 0x000112D9
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short SttHthi
		{
			get
			{
				return base.GetColumnValue<short>(DmucDoituongkcb.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucDoituongkcb.Columns.SttHthi, value);
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x000130F0 File Offset: 0x000112F0
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x0001310D File Offset: 0x0001130D
		[XmlAttribute("PhantramDungtuyen")]
		[Bindable(true)]
		public decimal PhantramDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal>(DmucDoituongkcb.Columns.PhantramDungtuyen);
			}
			set
			{
				base.SetColumnValue(DmucDoituongkcb.Columns.PhantramDungtuyen, value);
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00013124 File Offset: 0x00011324
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x00013141 File Offset: 0x00011341
		[XmlAttribute("PhantramTraituyen")]
		[Bindable(true)]
		public decimal? PhantramTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDoituongkcb.Columns.PhantramTraituyen);
			}
			set
			{
				base.SetColumnValue(DmucDoituongkcb.Columns.PhantramTraituyen, value);
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00013158 File Offset: 0x00011358
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00013175 File Offset: 0x00011375
		[XmlAttribute("IdLoaidoituongKcb")]
		[Bindable(true)]
		public byte IdLoaidoituongKcb
		{
			get
			{
				return base.GetColumnValue<byte>(DmucDoituongkcb.Columns.IdLoaidoituongKcb);
			}
			set
			{
				base.SetColumnValue(DmucDoituongkcb.Columns.IdLoaidoituongKcb, value);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0001318C File Offset: 0x0001138C
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x000131A9 File Offset: 0x000113A9
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(DmucDoituongkcb.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(DmucDoituongkcb.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x000131BC File Offset: 0x000113BC
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x000131D9 File Offset: 0x000113D9
		[XmlAttribute("GiathuocQuanhe")]
		[Bindable(true)]
		public byte? GiathuocQuanhe
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDoituongkcb.Columns.GiathuocQuanhe);
			}
			set
			{
				base.SetColumnValue(DmucDoituongkcb.Columns.GiathuocQuanhe, value);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x000131F0 File Offset: 0x000113F0
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x0001320D File Offset: 0x0001140D
		[XmlAttribute("ThanhtoanTruockhikham")]
		[Bindable(true)]
		public byte? ThanhtoanTruockhikham
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDoituongkcb.Columns.ThanhtoanTruockhikham);
			}
			set
			{
				base.SetColumnValue(DmucDoituongkcb.Columns.ThanhtoanTruockhikham, value);
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00013224 File Offset: 0x00011424
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x00013241 File Offset: 0x00011441
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucDoituongkcb.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucDoituongkcb.Columns.MotaThem, value);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00013254 File Offset: 0x00011454
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x00013271 File Offset: 0x00011471
		[XmlAttribute("TudongThanhtoan")]
		[Bindable(true)]
		public byte? TudongThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDoituongkcb.Columns.TudongThanhtoan);
			}
			set
			{
				base.SetColumnValue(DmucDoituongkcb.Columns.TudongThanhtoan, value);
			}
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00013288 File Offset: 0x00011488
		public static void Insert(string varTenDoituongKcb, short varSttHthi, decimal varPhantramDungtuyen, decimal? varPhantramTraituyen, byte varIdLoaidoituongKcb, string varMaDoituongKcb, byte? varGiathuocQuanhe, byte? varThanhtoanTruockhikham, string varMotaThem, byte? varTudongThanhtoan)
		{
			DmucDoituongkcb dmucDoituongkcb = new DmucDoituongkcb();
			dmucDoituongkcb.TenDoituongKcb = varTenDoituongKcb;
			dmucDoituongkcb.SttHthi = varSttHthi;
			dmucDoituongkcb.PhantramDungtuyen = varPhantramDungtuyen;
			dmucDoituongkcb.PhantramTraituyen = varPhantramTraituyen;
			dmucDoituongkcb.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			dmucDoituongkcb.MaDoituongKcb = varMaDoituongKcb;
			dmucDoituongkcb.GiathuocQuanhe = varGiathuocQuanhe;
			dmucDoituongkcb.ThanhtoanTruockhikham = varThanhtoanTruockhikham;
			dmucDoituongkcb.MotaThem = varMotaThem;
			dmucDoituongkcb.TudongThanhtoan = varTudongThanhtoan;
			if (HttpContext.Current != null)
			{
				dmucDoituongkcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDoituongkcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00013334 File Offset: 0x00011534
		public static void Update(short varIdDoituongKcb, string varTenDoituongKcb, short varSttHthi, decimal varPhantramDungtuyen, decimal? varPhantramTraituyen, byte varIdLoaidoituongKcb, string varMaDoituongKcb, byte? varGiathuocQuanhe, byte? varThanhtoanTruockhikham, string varMotaThem, byte? varTudongThanhtoan)
		{
			DmucDoituongkcb dmucDoituongkcb = new DmucDoituongkcb();
			dmucDoituongkcb.IdDoituongKcb = varIdDoituongKcb;
			dmucDoituongkcb.TenDoituongKcb = varTenDoituongKcb;
			dmucDoituongkcb.SttHthi = varSttHthi;
			dmucDoituongkcb.PhantramDungtuyen = varPhantramDungtuyen;
			dmucDoituongkcb.PhantramTraituyen = varPhantramTraituyen;
			dmucDoituongkcb.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			dmucDoituongkcb.MaDoituongKcb = varMaDoituongKcb;
			dmucDoituongkcb.GiathuocQuanhe = varGiathuocQuanhe;
			dmucDoituongkcb.ThanhtoanTruockhikham = varThanhtoanTruockhikham;
			dmucDoituongkcb.MotaThem = varMotaThem;
			dmucDoituongkcb.TudongThanhtoan = varTudongThanhtoan;
			dmucDoituongkcb.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucDoituongkcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDoituongkcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x000133F0 File Offset: 0x000115F0
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[0];
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x00013414 File Offset: 0x00011614
		public static TableSchema.TableColumn TenDoituongKcbColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[1];
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00013438 File Offset: 0x00011638
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[2];
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0001345C File Offset: 0x0001165C
		public static TableSchema.TableColumn PhantramDungtuyenColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[3];
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00013480 File Offset: 0x00011680
		public static TableSchema.TableColumn PhantramTraituyenColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[4];
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x000134A4 File Offset: 0x000116A4
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[5];
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x000134C8 File Offset: 0x000116C8
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[6];
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x000134EC File Offset: 0x000116EC
		public static TableSchema.TableColumn GiathuocQuanheColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[7];
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00013510 File Offset: 0x00011710
		public static TableSchema.TableColumn ThanhtoanTruockhikhamColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[8];
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00013534 File Offset: 0x00011734
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[9];
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x00013558 File Offset: 0x00011758
		public static TableSchema.TableColumn TudongThanhtoanColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[10];
			}
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001357C File Offset: 0x0001177C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00013594 File Offset: 0x00011794
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x000135AC File Offset: 0x000117AC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x000135B4 File Offset: 0x000117B4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x000135BD File Offset: 0x000117BD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000135C6 File Offset: 0x000117C6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x000135D0 File Offset: 0x000117D0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x000135E8 File Offset: 0x000117E8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00013600 File Offset: 0x00011800
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00013618 File Offset: 0x00011818
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00013630 File Offset: 0x00011830
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00013648 File Offset: 0x00011848
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0001365F File Offset: 0x0001185F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00013667 File Offset: 0x00011867
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0001366F File Offset: 0x0001186F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00013678 File Offset: 0x00011878
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00013690 File Offset: 0x00011890
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x000136A8 File Offset: 0x000118A8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x000136C0 File Offset: 0x000118C0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x000136D7 File Offset: 0x000118D7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000136E4 File Offset: 0x000118E4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x000136FC File Offset: 0x000118FC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00013714 File Offset: 0x00011914
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001372C File Offset: 0x0001192C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00013744 File Offset: 0x00011944
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001375C File Offset: 0x0001195C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00013768 File Offset: 0x00011968
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001377F File Offset: 0x0001197F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00013788 File Offset: 0x00011988
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00013794 File Offset: 0x00011994
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x000137AB File Offset: 0x000119AB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000137B3 File Offset: 0x000119B3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x000137BB File Offset: 0x000119BB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x000137C4 File Offset: 0x000119C4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x000137DB File Offset: 0x000119DB
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x000137E4 File Offset: 0x000119E4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x000137FB File Offset: 0x000119FB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00013804 File Offset: 0x00011A04
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001381C File Offset: 0x00011A1C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00013834 File Offset: 0x00011A34
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000038 RID: 56
		public struct Columns
		{
			// Token: 0x0400015A RID: 346
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400015B RID: 347
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x0400015C RID: 348
			public static string SttHthi = "stt_hthi";

			// Token: 0x0400015D RID: 349
			public static string PhantramDungtuyen = "phantram_dungtuyen";

			// Token: 0x0400015E RID: 350
			public static string PhantramTraituyen = "phantram_traituyen";

			// Token: 0x0400015F RID: 351
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000160 RID: 352
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000161 RID: 353
			public static string GiathuocQuanhe = "giathuoc_quanhe";

			// Token: 0x04000162 RID: 354
			public static string ThanhtoanTruockhikham = "thanhtoan_truockhikham";

			// Token: 0x04000163 RID: 355
			public static string MotaThem = "mota_them";

			// Token: 0x04000164 RID: 356
			public static string TudongThanhtoan = "tudong_thanhtoan";
		}
	}
}
