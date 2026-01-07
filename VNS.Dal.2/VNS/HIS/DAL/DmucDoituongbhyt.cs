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
	public class DmucDoituongbhyt : ActiveRecord<DmucDoituongbhyt>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600058A RID: 1418 RVA: 0x000140FC File Offset: 0x000122FC
		public DmucDoituongbhyt()
		{
			DmucDoituongbhyt.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0001411B File Offset: 0x0001231B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00014128 File Offset: 0x00012328
		public DmucDoituongbhyt(bool useDatabaseDefaults)
		{
			DmucDoituongbhyt.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001415A File Offset: 0x0001235A
		public DmucDoituongbhyt(object keyID)
		{
			DmucDoituongbhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0001417A File Offset: 0x0001237A
		public DmucDoituongbhyt(string columnName, object columnValue)
		{
			DmucDoituongbhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0001419B File Offset: 0x0001239B
		protected static void SetSQLProps()
		{
			DmucDoituongbhyt.GetTableSchema();
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x000141A4 File Offset: 0x000123A4
		public static Query CreateQuery()
		{
			return new Query(DmucDoituongbhyt.Schema);
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x000141C0 File Offset: 0x000123C0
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

		// Token: 0x06000592 RID: 1426 RVA: 0x000141EC File Offset: 0x000123EC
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

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00014720 File Offset: 0x00012920
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x0001473D File Offset: 0x0001293D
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

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00014754 File Offset: 0x00012954
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x00014771 File Offset: 0x00012971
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

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00014784 File Offset: 0x00012984
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x000147A1 File Offset: 0x000129A1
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

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x000147B4 File Offset: 0x000129B4
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x000147D1 File Offset: 0x000129D1
		[Bindable(true)]
		[XmlAttribute("MaNhombhyt")]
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

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x000147E4 File Offset: 0x000129E4
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x00014801 File Offset: 0x00012A01
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00014818 File Offset: 0x00012A18
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00014835 File Offset: 0x00012A35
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

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001484C File Offset: 0x00012A4C
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00014869 File Offset: 0x00012A69
		[XmlAttribute("LaygiaChung")]
		[Bindable(true)]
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

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00014880 File Offset: 0x00012A80
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x0001489D File Offset: 0x00012A9D
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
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

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x000148B4 File Offset: 0x00012AB4
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x000148D1 File Offset: 0x00012AD1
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

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x000148E4 File Offset: 0x00012AE4
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00014901 File Offset: 0x00012B01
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

		// Token: 0x060005A7 RID: 1447 RVA: 0x00014914 File Offset: 0x00012B14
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

		// Token: 0x060005A8 RID: 1448 RVA: 0x000149B4 File Offset: 0x00012BB4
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

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00014A68 File Offset: 0x00012C68
		public static TableSchema.TableColumn IdDoituongbhytColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[0];
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x00014A8C File Offset: 0x00012C8C
		public static TableSchema.TableColumn MaDoituongbhytColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[1];
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00014AB0 File Offset: 0x00012CB0
		public static TableSchema.TableColumn TenDoituongbhytColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[2];
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x00014AD4 File Offset: 0x00012CD4
		public static TableSchema.TableColumn MaNhombhytColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[3];
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00014AF8 File Offset: 0x00012CF8
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[4];
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x00014B1C File Offset: 0x00012D1C
		public static TableSchema.TableColumn PhantramBhytColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[5];
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00014B40 File Offset: 0x00012D40
		public static TableSchema.TableColumn LaygiaChungColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[6];
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00014B64 File Offset: 0x00012D64
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[7];
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00014B88 File Offset: 0x00012D88
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[8];
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x00014BAC File Offset: 0x00012DAC
		public static TableSchema.TableColumn DanhsachQuyenloiColumn
		{
			get
			{
				return DmucDoituongbhyt.Schema.Columns[9];
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00014BD0 File Offset: 0x00012DD0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00014BE8 File Offset: 0x00012DE8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00014C00 File Offset: 0x00012E00
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00014C08 File Offset: 0x00012E08
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00014C11 File Offset: 0x00012E11
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00014C1A File Offset: 0x00012E1A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00014C24 File Offset: 0x00012E24
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00014C3C File Offset: 0x00012E3C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00014C54 File Offset: 0x00012E54
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00014C6C File Offset: 0x00012E6C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00014C84 File Offset: 0x00012E84
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00014C9C File Offset: 0x00012E9C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00014CB3 File Offset: 0x00012EB3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00014CBB File Offset: 0x00012EBB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00014CC3 File Offset: 0x00012EC3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00014CCC File Offset: 0x00012ECC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00014CE4 File Offset: 0x00012EE4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00014CFC File Offset: 0x00012EFC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00014D14 File Offset: 0x00012F14
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00014D2B File Offset: 0x00012F2B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00014D38 File Offset: 0x00012F38
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00014D50 File Offset: 0x00012F50
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00014D68 File Offset: 0x00012F68
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00014D80 File Offset: 0x00012F80
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00014D98 File Offset: 0x00012F98
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00014DB0 File Offset: 0x00012FB0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00014DBC File Offset: 0x00012FBC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00014DD3 File Offset: 0x00012FD3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00014DDC File Offset: 0x00012FDC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00014DE8 File Offset: 0x00012FE8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00014DFF File Offset: 0x00012FFF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00014E07 File Offset: 0x00013007
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00014E0F File Offset: 0x0001300F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00014E18 File Offset: 0x00013018
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00014E2F File Offset: 0x0001302F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00014E38 File Offset: 0x00013038
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00014E4F File Offset: 0x0001304F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00014E58 File Offset: 0x00013058
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00014E70 File Offset: 0x00013070
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00014E88 File Offset: 0x00013088
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000038 RID: 56
		public struct Columns
		{
			// Token: 0x040001A0 RID: 416
			public static string IdDoituongbhyt = "id_doituongbhyt";

			// Token: 0x040001A1 RID: 417
			public static string MaDoituongbhyt = "ma_doituongbhyt";

			// Token: 0x040001A2 RID: 418
			public static string TenDoituongbhyt = "ten_doituongbhyt";

			// Token: 0x040001A3 RID: 419
			public static string MaNhombhyt = "ma_nhombhyt";

			// Token: 0x040001A4 RID: 420
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x040001A5 RID: 421
			public static string PhantramBhyt = "phantram_bhyt";

			// Token: 0x040001A6 RID: 422
			public static string LaygiaChung = "laygia_chung";

			// Token: 0x040001A7 RID: 423
			public static string SttHthi = "stt_hthi";

			// Token: 0x040001A8 RID: 424
			public static string MotaThem = "mota_them";

			// Token: 0x040001A9 RID: 425
			public static string DanhsachQuyenloi = "danhsach_quyenloi";
		}
	}
}
