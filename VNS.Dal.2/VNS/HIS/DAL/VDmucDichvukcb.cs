using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002AC RID: 684
	[Serializable]
	public class VDmucDichvukcb : ReadOnlyRecord<VDmucDichvukcb>, IReadOnlyRecord
	{
		// Token: 0x0600542A RID: 21546 RVA: 0x0014EC1C File Offset: 0x0014CE1C
		protected static void SetSQLProps()
		{
			VDmucDichvukcb.GetTableSchema();
		}

		// Token: 0x17001CAB RID: 7339
		// (get) Token: 0x0600542B RID: 21547 RVA: 0x0014EC28 File Offset: 0x0014CE28
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VDmucDichvukcb>.BaseSchema == null)
				{
					VDmucDichvukcb.SetSQLProps();
				}
				return RecordBase<VDmucDichvukcb>.BaseSchema;
			}
		}

		// Token: 0x0600542C RID: 21548 RVA: 0x0014EC58 File Offset: 0x0014CE58
		private static void GetTableSchema()
		{
			if (!RecordBase<VDmucDichvukcb>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_dmuc_dichvukcb", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_dichvukcb";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_dichvukcb";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_dichvukcb";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_kieukham";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_khoaphong";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_bacsy";
				tableColumn6.DataType = DbType.Int16;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_doituong_kcb";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "id_phongkham";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "don_gia";
				tableColumn9.DataType = DbType.Decimal;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "phuthu_dungtuyen";
				tableColumn10.DataType = DbType.Decimal;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "phuthu_traituyen";
				tableColumn11.DataType = DbType.Decimal;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "dongia_ngoaigio";
				tableColumn12.DataType = DbType.Decimal;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "phuthu_ngoaigio";
				tableColumn13.DataType = DbType.Decimal;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ma_doituong_kcb";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 50;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "id_phikemtheo";
				tableColumn15.DataType = DbType.Int32;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "id_phikemtheongoaigio";
				tableColumn16.DataType = DbType.Int32;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nhom_baocao";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 20;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "tu_tuc";
				tableColumn18.DataType = DbType.Byte;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "stt_hthi";
				tableColumn19.DataType = DbType.Int16;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "mota_them";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 255;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ma_bhyt";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 50;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "hoat_dong";
				tableColumn22.DataType = DbType.Boolean;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ma_gia";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 50;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "ten_bacsi";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 100;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ten_khoa";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 100;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = false;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ten_phong";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 100;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = false;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ten_kieukham";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 100;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = false;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "ten_doituong_kcb";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 100;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = false;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				RecordBase<VDmucDichvukcb>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_dichvukcb", table);
			}
		}

		// Token: 0x0600542D RID: 21549 RVA: 0x0014F784 File Offset: 0x0014D984
		public static Query CreateQuery()
		{
			return new Query(VDmucDichvukcb.Schema);
		}

		// Token: 0x0600542E RID: 21550 RVA: 0x0014F7A0 File Offset: 0x0014D9A0
		public VDmucDichvukcb()
		{
			VDmucDichvukcb.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600542F RID: 21551 RVA: 0x0014F7C0 File Offset: 0x0014D9C0
		public VDmucDichvukcb(bool useDatabaseDefaults)
		{
			VDmucDichvukcb.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005430 RID: 21552 RVA: 0x0014F7F4 File Offset: 0x0014D9F4
		public VDmucDichvukcb(object keyID)
		{
			VDmucDichvukcb.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005431 RID: 21553 RVA: 0x0014F80D File Offset: 0x0014DA0D
		public VDmucDichvukcb(string columnName, object columnValue)
		{
			VDmucDichvukcb.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001CAC RID: 7340
		// (get) Token: 0x06005432 RID: 21554 RVA: 0x0014F828 File Offset: 0x0014DA28
		// (set) Token: 0x06005433 RID: 21555 RVA: 0x0014F845 File Offset: 0x0014DA45
		[XmlAttribute("IdDichvukcb")]
		[Bindable(true)]
		public int IdDichvukcb
		{
			get
			{
				return this.GetColumnValue<int>("id_dichvukcb");
			}
			set
			{
				base.SetColumnValue("id_dichvukcb", value);
			}
		}

		// Token: 0x17001CAD RID: 7341
		// (get) Token: 0x06005434 RID: 21556 RVA: 0x0014F85C File Offset: 0x0014DA5C
		// (set) Token: 0x06005435 RID: 21557 RVA: 0x0014F879 File Offset: 0x0014DA79
		[Bindable(true)]
		[XmlAttribute("MaDichvukcb")]
		public string MaDichvukcb
		{
			get
			{
				return this.GetColumnValue<string>("ma_dichvukcb");
			}
			set
			{
				base.SetColumnValue("ma_dichvukcb", value);
			}
		}

		// Token: 0x17001CAE RID: 7342
		// (get) Token: 0x06005436 RID: 21558 RVA: 0x0014F88C File Offset: 0x0014DA8C
		// (set) Token: 0x06005437 RID: 21559 RVA: 0x0014F8A9 File Offset: 0x0014DAA9
		[XmlAttribute("TenDichvukcb")]
		[Bindable(true)]
		public string TenDichvukcb
		{
			get
			{
				return this.GetColumnValue<string>("ten_dichvukcb");
			}
			set
			{
				base.SetColumnValue("ten_dichvukcb", value);
			}
		}

		// Token: 0x17001CAF RID: 7343
		// (get) Token: 0x06005438 RID: 21560 RVA: 0x0014F8BC File Offset: 0x0014DABC
		// (set) Token: 0x06005439 RID: 21561 RVA: 0x0014F8D9 File Offset: 0x0014DAD9
		[Bindable(true)]
		[XmlAttribute("IdKieukham")]
		public short IdKieukham
		{
			get
			{
				return this.GetColumnValue<short>("id_kieukham");
			}
			set
			{
				base.SetColumnValue("id_kieukham", value);
			}
		}

		// Token: 0x17001CB0 RID: 7344
		// (get) Token: 0x0600543A RID: 21562 RVA: 0x0014F8F0 File Offset: 0x0014DAF0
		// (set) Token: 0x0600543B RID: 21563 RVA: 0x0014F90D File Offset: 0x0014DB0D
		[XmlAttribute("IdKhoaphong")]
		[Bindable(true)]
		public short IdKhoaphong
		{
			get
			{
				return this.GetColumnValue<short>("id_khoaphong");
			}
			set
			{
				base.SetColumnValue("id_khoaphong", value);
			}
		}

		// Token: 0x17001CB1 RID: 7345
		// (get) Token: 0x0600543C RID: 21564 RVA: 0x0014F924 File Offset: 0x0014DB24
		// (set) Token: 0x0600543D RID: 21565 RVA: 0x0014F941 File Offset: 0x0014DB41
		[XmlAttribute("IdBacsy")]
		[Bindable(true)]
		public short IdBacsy
		{
			get
			{
				return this.GetColumnValue<short>("id_bacsy");
			}
			set
			{
				base.SetColumnValue("id_bacsy", value);
			}
		}

		// Token: 0x17001CB2 RID: 7346
		// (get) Token: 0x0600543E RID: 21566 RVA: 0x0014F958 File Offset: 0x0014DB58
		// (set) Token: 0x0600543F RID: 21567 RVA: 0x0014F975 File Offset: 0x0014DB75
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
		public short IdDoituongKcb
		{
			get
			{
				return this.GetColumnValue<short>("id_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_doituong_kcb", value);
			}
		}

		// Token: 0x17001CB3 RID: 7347
		// (get) Token: 0x06005440 RID: 21568 RVA: 0x0014F98C File Offset: 0x0014DB8C
		// (set) Token: 0x06005441 RID: 21569 RVA: 0x0014F9A9 File Offset: 0x0014DBA9
		[XmlAttribute("IdPhongkham")]
		[Bindable(true)]
		public short IdPhongkham
		{
			get
			{
				return this.GetColumnValue<short>("id_phongkham");
			}
			set
			{
				base.SetColumnValue("id_phongkham", value);
			}
		}

		// Token: 0x17001CB4 RID: 7348
		// (get) Token: 0x06005442 RID: 21570 RVA: 0x0014F9C0 File Offset: 0x0014DBC0
		// (set) Token: 0x06005443 RID: 21571 RVA: 0x0014F9DD File Offset: 0x0014DBDD
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return this.GetColumnValue<decimal>("don_gia");
			}
			set
			{
				base.SetColumnValue("don_gia", value);
			}
		}

		// Token: 0x17001CB5 RID: 7349
		// (get) Token: 0x06005444 RID: 21572 RVA: 0x0014F9F4 File Offset: 0x0014DBF4
		// (set) Token: 0x06005445 RID: 21573 RVA: 0x0014FA11 File Offset: 0x0014DC11
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_dungtuyen");
			}
			set
			{
				base.SetColumnValue("phuthu_dungtuyen", value);
			}
		}

		// Token: 0x17001CB6 RID: 7350
		// (get) Token: 0x06005446 RID: 21574 RVA: 0x0014FA28 File Offset: 0x0014DC28
		// (set) Token: 0x06005447 RID: 21575 RVA: 0x0014FA45 File Offset: 0x0014DC45
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_traituyen");
			}
			set
			{
				base.SetColumnValue("phuthu_traituyen", value);
			}
		}

		// Token: 0x17001CB7 RID: 7351
		// (get) Token: 0x06005448 RID: 21576 RVA: 0x0014FA5C File Offset: 0x0014DC5C
		// (set) Token: 0x06005449 RID: 21577 RVA: 0x0014FA79 File Offset: 0x0014DC79
		[XmlAttribute("DongiaNgoaigio")]
		[Bindable(true)]
		public decimal? DongiaNgoaigio
		{
			get
			{
				return this.GetColumnValue<decimal?>("dongia_ngoaigio");
			}
			set
			{
				base.SetColumnValue("dongia_ngoaigio", value);
			}
		}

		// Token: 0x17001CB8 RID: 7352
		// (get) Token: 0x0600544A RID: 21578 RVA: 0x0014FA90 File Offset: 0x0014DC90
		// (set) Token: 0x0600544B RID: 21579 RVA: 0x0014FAAD File Offset: 0x0014DCAD
		[XmlAttribute("PhuthuNgoaigio")]
		[Bindable(true)]
		public decimal? PhuthuNgoaigio
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_ngoaigio");
			}
			set
			{
				base.SetColumnValue("phuthu_ngoaigio", value);
			}
		}

		// Token: 0x17001CB9 RID: 7353
		// (get) Token: 0x0600544C RID: 21580 RVA: 0x0014FAC4 File Offset: 0x0014DCC4
		// (set) Token: 0x0600544D RID: 21581 RVA: 0x0014FAE1 File Offset: 0x0014DCE1
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ma_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ma_doituong_kcb", value);
			}
		}

		// Token: 0x17001CBA RID: 7354
		// (get) Token: 0x0600544E RID: 21582 RVA: 0x0014FAF4 File Offset: 0x0014DCF4
		// (set) Token: 0x0600544F RID: 21583 RVA: 0x0014FB11 File Offset: 0x0014DD11
		[Bindable(true)]
		[XmlAttribute("IdPhikemtheo")]
		public int? IdPhikemtheo
		{
			get
			{
				return this.GetColumnValue<int?>("id_phikemtheo");
			}
			set
			{
				base.SetColumnValue("id_phikemtheo", value);
			}
		}

		// Token: 0x17001CBB RID: 7355
		// (get) Token: 0x06005450 RID: 21584 RVA: 0x0014FB28 File Offset: 0x0014DD28
		// (set) Token: 0x06005451 RID: 21585 RVA: 0x0014FB45 File Offset: 0x0014DD45
		[Bindable(true)]
		[XmlAttribute("IdPhikemtheongoaigio")]
		public int? IdPhikemtheongoaigio
		{
			get
			{
				return this.GetColumnValue<int?>("id_phikemtheongoaigio");
			}
			set
			{
				base.SetColumnValue("id_phikemtheongoaigio", value);
			}
		}

		// Token: 0x17001CBC RID: 7356
		// (get) Token: 0x06005452 RID: 21586 RVA: 0x0014FB5C File Offset: 0x0014DD5C
		// (set) Token: 0x06005453 RID: 21587 RVA: 0x0014FB79 File Offset: 0x0014DD79
		[XmlAttribute("NhomBaocao")]
		[Bindable(true)]
		public string NhomBaocao
		{
			get
			{
				return this.GetColumnValue<string>("nhom_baocao");
			}
			set
			{
				base.SetColumnValue("nhom_baocao", value);
			}
		}

		// Token: 0x17001CBD RID: 7357
		// (get) Token: 0x06005454 RID: 21588 RVA: 0x0014FB8C File Offset: 0x0014DD8C
		// (set) Token: 0x06005455 RID: 21589 RVA: 0x0014FBA9 File Offset: 0x0014DDA9
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
		public byte? TuTuc
		{
			get
			{
				return this.GetColumnValue<byte?>("tu_tuc");
			}
			set
			{
				base.SetColumnValue("tu_tuc", value);
			}
		}

		// Token: 0x17001CBE RID: 7358
		// (get) Token: 0x06005456 RID: 21590 RVA: 0x0014FBC0 File Offset: 0x0014DDC0
		// (set) Token: 0x06005457 RID: 21591 RVA: 0x0014FBDD File Offset: 0x0014DDDD
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short? SttHthi
		{
			get
			{
				return this.GetColumnValue<short?>("stt_hthi");
			}
			set
			{
				base.SetColumnValue("stt_hthi", value);
			}
		}

		// Token: 0x17001CBF RID: 7359
		// (get) Token: 0x06005458 RID: 21592 RVA: 0x0014FBF4 File Offset: 0x0014DDF4
		// (set) Token: 0x06005459 RID: 21593 RVA: 0x0014FC11 File Offset: 0x0014DE11
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return this.GetColumnValue<string>("mota_them");
			}
			set
			{
				base.SetColumnValue("mota_them", value);
			}
		}

		// Token: 0x17001CC0 RID: 7360
		// (get) Token: 0x0600545A RID: 21594 RVA: 0x0014FC24 File Offset: 0x0014DE24
		// (set) Token: 0x0600545B RID: 21595 RVA: 0x0014FC41 File Offset: 0x0014DE41
		[XmlAttribute("MaBhyt")]
		[Bindable(true)]
		public string MaBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_bhyt");
			}
			set
			{
				base.SetColumnValue("ma_bhyt", value);
			}
		}

		// Token: 0x17001CC1 RID: 7361
		// (get) Token: 0x0600545C RID: 21596 RVA: 0x0014FC54 File Offset: 0x0014DE54
		// (set) Token: 0x0600545D RID: 21597 RVA: 0x0014FC71 File Offset: 0x0014DE71
		[XmlAttribute("HoatDong")]
		[Bindable(true)]
		public bool? HoatDong
		{
			get
			{
				return this.GetColumnValue<bool?>("hoat_dong");
			}
			set
			{
				base.SetColumnValue("hoat_dong", value);
			}
		}

		// Token: 0x17001CC2 RID: 7362
		// (get) Token: 0x0600545E RID: 21598 RVA: 0x0014FC88 File Offset: 0x0014DE88
		// (set) Token: 0x0600545F RID: 21599 RVA: 0x0014FCA5 File Offset: 0x0014DEA5
		[Bindable(true)]
		[XmlAttribute("MaGia")]
		public string MaGia
		{
			get
			{
				return this.GetColumnValue<string>("ma_gia");
			}
			set
			{
				base.SetColumnValue("ma_gia", value);
			}
		}

		// Token: 0x17001CC3 RID: 7363
		// (get) Token: 0x06005460 RID: 21600 RVA: 0x0014FCB8 File Offset: 0x0014DEB8
		// (set) Token: 0x06005461 RID: 21601 RVA: 0x0014FCD5 File Offset: 0x0014DED5
		[XmlAttribute("TenBacsi")]
		[Bindable(true)]
		public string TenBacsi
		{
			get
			{
				return this.GetColumnValue<string>("ten_bacsi");
			}
			set
			{
				base.SetColumnValue("ten_bacsi", value);
			}
		}

		// Token: 0x17001CC4 RID: 7364
		// (get) Token: 0x06005462 RID: 21602 RVA: 0x0014FCE8 File Offset: 0x0014DEE8
		// (set) Token: 0x06005463 RID: 21603 RVA: 0x0014FD05 File Offset: 0x0014DF05
		[Bindable(true)]
		[XmlAttribute("TenKhoa")]
		public string TenKhoa
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoa");
			}
			set
			{
				base.SetColumnValue("ten_khoa", value);
			}
		}

		// Token: 0x17001CC5 RID: 7365
		// (get) Token: 0x06005464 RID: 21604 RVA: 0x0014FD18 File Offset: 0x0014DF18
		// (set) Token: 0x06005465 RID: 21605 RVA: 0x0014FD35 File Offset: 0x0014DF35
		[XmlAttribute("TenPhong")]
		[Bindable(true)]
		public string TenPhong
		{
			get
			{
				return this.GetColumnValue<string>("ten_phong");
			}
			set
			{
				base.SetColumnValue("ten_phong", value);
			}
		}

		// Token: 0x17001CC6 RID: 7366
		// (get) Token: 0x06005466 RID: 21606 RVA: 0x0014FD48 File Offset: 0x0014DF48
		// (set) Token: 0x06005467 RID: 21607 RVA: 0x0014FD65 File Offset: 0x0014DF65
		[XmlAttribute("TenKieukham")]
		[Bindable(true)]
		public string TenKieukham
		{
			get
			{
				return this.GetColumnValue<string>("ten_kieukham");
			}
			set
			{
				base.SetColumnValue("ten_kieukham", value);
			}
		}

		// Token: 0x17001CC7 RID: 7367
		// (get) Token: 0x06005468 RID: 21608 RVA: 0x0014FD78 File Offset: 0x0014DF78
		// (set) Token: 0x06005469 RID: 21609 RVA: 0x0014FD95 File Offset: 0x0014DF95
		[XmlAttribute("TenDoituongKcb")]
		[Bindable(true)]
		public string TenDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ten_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ten_doituong_kcb", value);
			}
		}

		// Token: 0x0600546A RID: 21610 RVA: 0x0014FDA8 File Offset: 0x0014DFA8
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x0600546B RID: 21611 RVA: 0x0014FDC4 File Offset: 0x0014DFC4
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002AD RID: 685
		public struct Columns
		{
			// Token: 0x04000FC0 RID: 4032
			public static string IdDichvukcb = "id_dichvukcb";

			// Token: 0x04000FC1 RID: 4033
			public static string MaDichvukcb = "ma_dichvukcb";

			// Token: 0x04000FC2 RID: 4034
			public static string TenDichvukcb = "ten_dichvukcb";

			// Token: 0x04000FC3 RID: 4035
			public static string IdKieukham = "id_kieukham";

			// Token: 0x04000FC4 RID: 4036
			public static string IdKhoaphong = "id_khoaphong";

			// Token: 0x04000FC5 RID: 4037
			public static string IdBacsy = "id_bacsy";

			// Token: 0x04000FC6 RID: 4038
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000FC7 RID: 4039
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x04000FC8 RID: 4040
			public static string DonGia = "don_gia";

			// Token: 0x04000FC9 RID: 4041
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000FCA RID: 4042
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000FCB RID: 4043
			public static string DongiaNgoaigio = "dongia_ngoaigio";

			// Token: 0x04000FCC RID: 4044
			public static string PhuthuNgoaigio = "phuthu_ngoaigio";

			// Token: 0x04000FCD RID: 4045
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000FCE RID: 4046
			public static string IdPhikemtheo = "id_phikemtheo";

			// Token: 0x04000FCF RID: 4047
			public static string IdPhikemtheongoaigio = "id_phikemtheongoaigio";

			// Token: 0x04000FD0 RID: 4048
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x04000FD1 RID: 4049
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000FD2 RID: 4050
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000FD3 RID: 4051
			public static string MotaThem = "mota_them";

			// Token: 0x04000FD4 RID: 4052
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x04000FD5 RID: 4053
			public static string HoatDong = "hoat_dong";

			// Token: 0x04000FD6 RID: 4054
			public static string MaGia = "ma_gia";

			// Token: 0x04000FD7 RID: 4055
			public static string TenBacsi = "ten_bacsi";

			// Token: 0x04000FD8 RID: 4056
			public static string TenKhoa = "ten_khoa";

			// Token: 0x04000FD9 RID: 4057
			public static string TenPhong = "ten_phong";

			// Token: 0x04000FDA RID: 4058
			public static string TenKieukham = "ten_kieukham";

			// Token: 0x04000FDB RID: 4059
			public static string TenDoituongKcb = "ten_doituong_kcb";
		}
	}
}
