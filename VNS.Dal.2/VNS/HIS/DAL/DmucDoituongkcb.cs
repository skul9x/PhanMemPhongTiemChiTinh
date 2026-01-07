using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200003B RID: 59
	[Serializable]
	public class DmucDoituongkcb : ActiveRecord<DmucDoituongkcb>, IActiveRecord, IRecordBase
	{
		// Token: 0x060005E7 RID: 1511 RVA: 0x00015264 File Offset: 0x00013464
		public DmucDoituongkcb()
		{
			DmucDoituongkcb.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00015283 File Offset: 0x00013483
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00015290 File Offset: 0x00013490
		public DmucDoituongkcb(bool useDatabaseDefaults)
		{
			DmucDoituongkcb.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x000152C2 File Offset: 0x000134C2
		public DmucDoituongkcb(object keyID)
		{
			DmucDoituongkcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x000152E2 File Offset: 0x000134E2
		public DmucDoituongkcb(string columnName, object columnValue)
		{
			DmucDoituongkcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00015303 File Offset: 0x00013503
		protected static void SetSQLProps()
		{
			DmucDoituongkcb.GetTableSchema();
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001530C File Offset: 0x0001350C
		public static Query CreateQuery()
		{
			return new Query(DmucDoituongkcb.Schema);
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00015328 File Offset: 0x00013528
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

		// Token: 0x060005EF RID: 1519 RVA: 0x00015354 File Offset: 0x00013554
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

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x00015900 File Offset: 0x00013B00
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x0001591D File Offset: 0x00013B1D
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

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x00015934 File Offset: 0x00013B34
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x00015951 File Offset: 0x00013B51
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

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00015964 File Offset: 0x00013B64
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x00015981 File Offset: 0x00013B81
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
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

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00015998 File Offset: 0x00013B98
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x000159B5 File Offset: 0x00013BB5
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

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x000159CC File Offset: 0x00013BCC
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x000159E9 File Offset: 0x00013BE9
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

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00015A00 File Offset: 0x00013C00
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x00015A1D File Offset: 0x00013C1D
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

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00015A34 File Offset: 0x00013C34
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00015A51 File Offset: 0x00013C51
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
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

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00015A64 File Offset: 0x00013C64
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x00015A81 File Offset: 0x00013C81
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

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x00015A98 File Offset: 0x00013C98
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x00015AB5 File Offset: 0x00013CB5
		[Bindable(true)]
		[XmlAttribute("ThanhtoanTruockhikham")]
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

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00015ACC File Offset: 0x00013CCC
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x00015AE9 File Offset: 0x00013CE9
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

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x00015AFC File Offset: 0x00013CFC
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x00015B19 File Offset: 0x00013D19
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

		// Token: 0x06000606 RID: 1542 RVA: 0x00015B30 File Offset: 0x00013D30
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

		// Token: 0x06000607 RID: 1543 RVA: 0x00015BDC File Offset: 0x00013DDC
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

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x00015C98 File Offset: 0x00013E98
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[0];
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00015CBC File Offset: 0x00013EBC
		public static TableSchema.TableColumn TenDoituongKcbColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[1];
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x00015CE0 File Offset: 0x00013EE0
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[2];
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00015D04 File Offset: 0x00013F04
		public static TableSchema.TableColumn PhantramDungtuyenColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[3];
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x00015D28 File Offset: 0x00013F28
		public static TableSchema.TableColumn PhantramTraituyenColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[4];
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00015D4C File Offset: 0x00013F4C
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[5];
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00015D70 File Offset: 0x00013F70
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[6];
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00015D94 File Offset: 0x00013F94
		public static TableSchema.TableColumn GiathuocQuanheColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[7];
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00015DB8 File Offset: 0x00013FB8
		public static TableSchema.TableColumn ThanhtoanTruockhikhamColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[8];
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00015DDC File Offset: 0x00013FDC
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[9];
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x00015E00 File Offset: 0x00014000
		public static TableSchema.TableColumn TudongThanhtoanColumn
		{
			get
			{
				return DmucDoituongkcb.Schema.Columns[10];
			}
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00015E24 File Offset: 0x00014024
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00015E3C File Offset: 0x0001403C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00015E54 File Offset: 0x00014054
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00015E5C File Offset: 0x0001405C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00015E65 File Offset: 0x00014065
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00015E6E File Offset: 0x0001406E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00015E78 File Offset: 0x00014078
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00015E90 File Offset: 0x00014090
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00015EA8 File Offset: 0x000140A8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00015EC0 File Offset: 0x000140C0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00015ED8 File Offset: 0x000140D8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00015EF0 File Offset: 0x000140F0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00015F07 File Offset: 0x00014107
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00015F0F File Offset: 0x0001410F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00015F17 File Offset: 0x00014117
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00015F20 File Offset: 0x00014120
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00015F38 File Offset: 0x00014138
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00015F50 File Offset: 0x00014150
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00015F68 File Offset: 0x00014168
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00015F7F File Offset: 0x0001417F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00015F8C File Offset: 0x0001418C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00015FA4 File Offset: 0x000141A4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00015FBC File Offset: 0x000141BC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00015FD4 File Offset: 0x000141D4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00015FEC File Offset: 0x000141EC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00016004 File Offset: 0x00014204
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00016010 File Offset: 0x00014210
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00016027 File Offset: 0x00014227
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00016030 File Offset: 0x00014230
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001603C File Offset: 0x0001423C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00016053 File Offset: 0x00014253
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001605B File Offset: 0x0001425B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00016063 File Offset: 0x00014263
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001606C File Offset: 0x0001426C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00016083 File Offset: 0x00014283
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001608C File Offset: 0x0001428C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000160A3 File Offset: 0x000142A3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000160AC File Offset: 0x000142AC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x000160C4 File Offset: 0x000142C4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x000160DC File Offset: 0x000142DC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200003C RID: 60
		public struct Columns
		{
			// Token: 0x040001AC RID: 428
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x040001AD RID: 429
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x040001AE RID: 430
			public static string SttHthi = "stt_hthi";

			// Token: 0x040001AF RID: 431
			public static string PhantramDungtuyen = "phantram_dungtuyen";

			// Token: 0x040001B0 RID: 432
			public static string PhantramTraituyen = "phantram_traituyen";

			// Token: 0x040001B1 RID: 433
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x040001B2 RID: 434
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x040001B3 RID: 435
			public static string GiathuocQuanhe = "giathuoc_quanhe";

			// Token: 0x040001B4 RID: 436
			public static string ThanhtoanTruockhikham = "thanhtoan_truockhikham";

			// Token: 0x040001B5 RID: 437
			public static string MotaThem = "mota_them";

			// Token: 0x040001B6 RID: 438
			public static string TudongThanhtoan = "tudong_thanhtoan";
		}
	}
}
