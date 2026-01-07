using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000232 RID: 562
	[Serializable]
	public class VQheDoituongDichvucl : ReadOnlyRecord<VQheDoituongDichvucl>, IReadOnlyRecord
	{
		// Token: 0x06004462 RID: 17506 RVA: 0x0010E1B0 File Offset: 0x0010C3B0
		protected static void SetSQLProps()
		{
			VQheDoituongDichvucl.GetTableSchema();
		}

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x06004463 RID: 17507 RVA: 0x0010E1BC File Offset: 0x0010C3BC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VQheDoituongDichvucl>.BaseSchema == null)
				{
					VQheDoituongDichvucl.SetSQLProps();
				}
				return RecordBase<VQheDoituongDichvucl>.BaseSchema;
			}
		}

		// Token: 0x06004464 RID: 17508 RVA: 0x0010E1EC File Offset: 0x0010C3EC
		private static void GetTableSchema()
		{
			if (!RecordBase<VQheDoituongDichvucl>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_qhe_doituong_dichvucls", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_quanhe";
				tableColumn.DataType = DbType.Int16;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_doituong_kcb";
				tableColumn2.DataType = DbType.Int16;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_dichvu";
				tableColumn3.DataType = DbType.Int16;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_chitietdichvu";
				tableColumn4.DataType = DbType.Int32;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "tyle_giam";
				tableColumn5.DataType = DbType.Decimal;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "kieu_giamgia";
				tableColumn6.DataType = DbType.Byte;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "mota_them";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 255;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "don_gia";
				tableColumn8.DataType = DbType.Currency;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "phuthu_dungtuyen";
				tableColumn9.DataType = DbType.Currency;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "id_loaidoituong_kcb";
				tableColumn10.DataType = DbType.Int32;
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
				tableColumn12.ColumnName = "ma_doituong_kcb";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 50;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngay_tao";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nguoi_tao";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 50;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ngay_sua";
				tableColumn15.DataType = DbType.DateTime;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "nguoi_sua";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ma_khoa_thuchien";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 10;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ten_doituong_kcb";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 100;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = false;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "stt_hthi";
				tableColumn19.DataType = DbType.Int16;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = false;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				RecordBase<VQheDoituongDichvucl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_qhe_doituong_dichvucls", table);
			}
		}

		// Token: 0x06004465 RID: 17509 RVA: 0x0010E998 File Offset: 0x0010CB98
		public static Query CreateQuery()
		{
			return new Query(VQheDoituongDichvucl.Schema);
		}

		// Token: 0x06004466 RID: 17510 RVA: 0x0010E9B4 File Offset: 0x0010CBB4
		public VQheDoituongDichvucl()
		{
			VQheDoituongDichvucl.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004467 RID: 17511 RVA: 0x0010E9D4 File Offset: 0x0010CBD4
		public VQheDoituongDichvucl(bool useDatabaseDefaults)
		{
			VQheDoituongDichvucl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004468 RID: 17512 RVA: 0x0010EA08 File Offset: 0x0010CC08
		public VQheDoituongDichvucl(object keyID)
		{
			VQheDoituongDichvucl.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004469 RID: 17513 RVA: 0x0010EA21 File Offset: 0x0010CC21
		public VQheDoituongDichvucl(string columnName, object columnValue)
		{
			VQheDoituongDichvucl.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x0600446A RID: 17514 RVA: 0x0010EA3C File Offset: 0x0010CC3C
		// (set) Token: 0x0600446B RID: 17515 RVA: 0x0010EA59 File Offset: 0x0010CC59
		[XmlAttribute("IdQuanhe")]
		[Bindable(true)]
		public short IdQuanhe
		{
			get
			{
				return this.GetColumnValue<short>("id_quanhe");
			}
			set
			{
				base.SetColumnValue("id_quanhe", value);
			}
		}

		// Token: 0x17001743 RID: 5955
		// (get) Token: 0x0600446C RID: 17516 RVA: 0x0010EA70 File Offset: 0x0010CC70
		// (set) Token: 0x0600446D RID: 17517 RVA: 0x0010EA8D File Offset: 0x0010CC8D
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

		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x0600446E RID: 17518 RVA: 0x0010EAA4 File Offset: 0x0010CCA4
		// (set) Token: 0x0600446F RID: 17519 RVA: 0x0010EAC1 File Offset: 0x0010CCC1
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public short IdDichvu
		{
			get
			{
				return this.GetColumnValue<short>("id_dichvu");
			}
			set
			{
				base.SetColumnValue("id_dichvu", value);
			}
		}

		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x06004470 RID: 17520 RVA: 0x0010EAD8 File Offset: 0x0010CCD8
		// (set) Token: 0x06004471 RID: 17521 RVA: 0x0010EAF5 File Offset: 0x0010CCF5
		[Bindable(true)]
		[XmlAttribute("IdChitietdichvu")]
		public int? IdChitietdichvu
		{
			get
			{
				return this.GetColumnValue<int?>("id_chitietdichvu");
			}
			set
			{
				base.SetColumnValue("id_chitietdichvu", value);
			}
		}

		// Token: 0x17001746 RID: 5958
		// (get) Token: 0x06004472 RID: 17522 RVA: 0x0010EB0C File Offset: 0x0010CD0C
		// (set) Token: 0x06004473 RID: 17523 RVA: 0x0010EB29 File Offset: 0x0010CD29
		[Bindable(true)]
		[XmlAttribute("TyleGiam")]
		public decimal? TyleGiam
		{
			get
			{
				return this.GetColumnValue<decimal?>("tyle_giam");
			}
			set
			{
				base.SetColumnValue("tyle_giam", value);
			}
		}

		// Token: 0x17001747 RID: 5959
		// (get) Token: 0x06004474 RID: 17524 RVA: 0x0010EB40 File Offset: 0x0010CD40
		// (set) Token: 0x06004475 RID: 17525 RVA: 0x0010EB5D File Offset: 0x0010CD5D
		[XmlAttribute("KieuGiamgia")]
		[Bindable(true)]
		public byte KieuGiamgia
		{
			get
			{
				return this.GetColumnValue<byte>("kieu_giamgia");
			}
			set
			{
				base.SetColumnValue("kieu_giamgia", value);
			}
		}

		// Token: 0x17001748 RID: 5960
		// (get) Token: 0x06004476 RID: 17526 RVA: 0x0010EB74 File Offset: 0x0010CD74
		// (set) Token: 0x06004477 RID: 17527 RVA: 0x0010EB91 File Offset: 0x0010CD91
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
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

		// Token: 0x17001749 RID: 5961
		// (get) Token: 0x06004478 RID: 17528 RVA: 0x0010EBA4 File Offset: 0x0010CDA4
		// (set) Token: 0x06004479 RID: 17529 RVA: 0x0010EBC1 File Offset: 0x0010CDC1
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal? DonGia
		{
			get
			{
				return this.GetColumnValue<decimal?>("don_gia");
			}
			set
			{
				base.SetColumnValue("don_gia", value);
			}
		}

		// Token: 0x1700174A RID: 5962
		// (get) Token: 0x0600447A RID: 17530 RVA: 0x0010EBD8 File Offset: 0x0010CDD8
		// (set) Token: 0x0600447B RID: 17531 RVA: 0x0010EBF5 File Offset: 0x0010CDF5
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

		// Token: 0x1700174B RID: 5963
		// (get) Token: 0x0600447C RID: 17532 RVA: 0x0010EC0C File Offset: 0x0010CE0C
		// (set) Token: 0x0600447D RID: 17533 RVA: 0x0010EC29 File Offset: 0x0010CE29
		[XmlAttribute("IdLoaidoituongKcb")]
		[Bindable(true)]
		public int? IdLoaidoituongKcb
		{
			get
			{
				return this.GetColumnValue<int?>("id_loaidoituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_loaidoituong_kcb", value);
			}
		}

		// Token: 0x1700174C RID: 5964
		// (get) Token: 0x0600447E RID: 17534 RVA: 0x0010EC40 File Offset: 0x0010CE40
		// (set) Token: 0x0600447F RID: 17535 RVA: 0x0010EC5D File Offset: 0x0010CE5D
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

		// Token: 0x1700174D RID: 5965
		// (get) Token: 0x06004480 RID: 17536 RVA: 0x0010EC74 File Offset: 0x0010CE74
		// (set) Token: 0x06004481 RID: 17537 RVA: 0x0010EC91 File Offset: 0x0010CE91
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

		// Token: 0x1700174E RID: 5966
		// (get) Token: 0x06004482 RID: 17538 RVA: 0x0010ECA4 File Offset: 0x0010CEA4
		// (set) Token: 0x06004483 RID: 17539 RVA: 0x0010ECC1 File Offset: 0x0010CEC1
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_tao");
			}
			set
			{
				base.SetColumnValue("ngay_tao", value);
			}
		}

		// Token: 0x1700174F RID: 5967
		// (get) Token: 0x06004484 RID: 17540 RVA: 0x0010ECD8 File Offset: 0x0010CED8
		// (set) Token: 0x06004485 RID: 17541 RVA: 0x0010ECF5 File Offset: 0x0010CEF5
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_tao");
			}
			set
			{
				base.SetColumnValue("nguoi_tao", value);
			}
		}

		// Token: 0x17001750 RID: 5968
		// (get) Token: 0x06004486 RID: 17542 RVA: 0x0010ED08 File Offset: 0x0010CF08
		// (set) Token: 0x06004487 RID: 17543 RVA: 0x0010ED25 File Offset: 0x0010CF25
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_sua");
			}
			set
			{
				base.SetColumnValue("ngay_sua", value);
			}
		}

		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x06004488 RID: 17544 RVA: 0x0010ED3C File Offset: 0x0010CF3C
		// (set) Token: 0x06004489 RID: 17545 RVA: 0x0010ED59 File Offset: 0x0010CF59
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_sua");
			}
			set
			{
				base.SetColumnValue("nguoi_sua", value);
			}
		}

		// Token: 0x17001752 RID: 5970
		// (get) Token: 0x0600448A RID: 17546 RVA: 0x0010ED6C File Offset: 0x0010CF6C
		// (set) Token: 0x0600448B RID: 17547 RVA: 0x0010ED89 File Offset: 0x0010CF89
		[XmlAttribute("MaKhoaThuchien")]
		[Bindable(true)]
		public string MaKhoaThuchien
		{
			get
			{
				return this.GetColumnValue<string>("ma_khoa_thuchien");
			}
			set
			{
				base.SetColumnValue("ma_khoa_thuchien", value);
			}
		}

		// Token: 0x17001753 RID: 5971
		// (get) Token: 0x0600448C RID: 17548 RVA: 0x0010ED9C File Offset: 0x0010CF9C
		// (set) Token: 0x0600448D RID: 17549 RVA: 0x0010EDB9 File Offset: 0x0010CFB9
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

		// Token: 0x17001754 RID: 5972
		// (get) Token: 0x0600448E RID: 17550 RVA: 0x0010EDCC File Offset: 0x0010CFCC
		// (set) Token: 0x0600448F RID: 17551 RVA: 0x0010EDE9 File Offset: 0x0010CFE9
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short SttHthi
		{
			get
			{
				return this.GetColumnValue<short>("stt_hthi");
			}
			set
			{
				base.SetColumnValue("stt_hthi", value);
			}
		}

		// Token: 0x06004490 RID: 17552 RVA: 0x0010EE00 File Offset: 0x0010D000
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06004491 RID: 17553 RVA: 0x0010EE1C File Offset: 0x0010D01C
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000233 RID: 563
		public struct Columns
		{
			// Token: 0x04000E0C RID: 3596
			public static string IdQuanhe = "id_quanhe";

			// Token: 0x04000E0D RID: 3597
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000E0E RID: 3598
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000E0F RID: 3599
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04000E10 RID: 3600
			public static string TyleGiam = "tyle_giam";

			// Token: 0x04000E11 RID: 3601
			public static string KieuGiamgia = "kieu_giamgia";

			// Token: 0x04000E12 RID: 3602
			public static string MotaThem = "mota_them";

			// Token: 0x04000E13 RID: 3603
			public static string DonGia = "don_gia";

			// Token: 0x04000E14 RID: 3604
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000E15 RID: 3605
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000E16 RID: 3606
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000E17 RID: 3607
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000E18 RID: 3608
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000E19 RID: 3609
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000E1A RID: 3610
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000E1B RID: 3611
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000E1C RID: 3612
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000E1D RID: 3613
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04000E1E RID: 3614
			public static string SttHthi = "stt_hthi";
		}
	}
}
