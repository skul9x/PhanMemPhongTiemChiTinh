using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002B2 RID: 690
	[Serializable]
	public class VDmucKhoaphong : ReadOnlyRecord<VDmucKhoaphong>, IReadOnlyRecord
	{
		// Token: 0x06005496 RID: 21654 RVA: 0x00150948 File Offset: 0x0014EB48
		protected static void SetSQLProps()
		{
			VDmucKhoaphong.GetTableSchema();
		}

		// Token: 0x17001CD7 RID: 7383
		// (get) Token: 0x06005497 RID: 21655 RVA: 0x00150954 File Offset: 0x0014EB54
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VDmucKhoaphong>.BaseSchema == null)
				{
					VDmucKhoaphong.SetSQLProps();
				}
				return RecordBase<VDmucKhoaphong>.BaseSchema;
			}
		}

		// Token: 0x06005498 RID: 21656 RVA: 0x00150984 File Offset: 0x0014EB84
		private static void GetTableSchema()
		{
			if (!RecordBase<VDmucKhoaphong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_dmuc_khoaphong", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "chon";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_khoaphong";
				tableColumn2.DataType = DbType.Int16;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_khoaphong";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_khoaphong";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ma_cha";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "stt_hthi";
				tableColumn6.DataType = DbType.Int16;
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
				tableColumn9.ColumnName = "tam_ung";
				tableColumn9.DataType = DbType.Currency;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "noitru_ngoaitru";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 50;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "la_khoacapcuu";
				tableColumn11.DataType = DbType.Byte;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "kieu_khoaphong";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 50;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "phong_chucnang";
				tableColumn13.DataType = DbType.Byte;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ma_donvitinh";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 20;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "nguoi_tao";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 50;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ngay_tao";
				tableColumn16.DataType = DbType.DateTime;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nguoi_sua";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ngay_sua";
				tableColumn18.DataType = DbType.DateTime;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "chi_dan";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 255;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "ma_phong_stt";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 50;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ten_donvitinh";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 255;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = false;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ten_khoaphong_captren";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 100;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = false;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ten_loaikhoaphong";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 10;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = false;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "ten_kieukhoaphong";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 5;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				RecordBase<VDmucKhoaphong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_khoaphong", table);
			}
		}

		// Token: 0x06005499 RID: 21657 RVA: 0x0015132C File Offset: 0x0014F52C
		public static Query CreateQuery()
		{
			return new Query(VDmucKhoaphong.Schema);
		}

		// Token: 0x0600549A RID: 21658 RVA: 0x00151348 File Offset: 0x0014F548
		public VDmucKhoaphong()
		{
			VDmucKhoaphong.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600549B RID: 21659 RVA: 0x00151368 File Offset: 0x0014F568
		public VDmucKhoaphong(bool useDatabaseDefaults)
		{
			VDmucKhoaphong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600549C RID: 21660 RVA: 0x0015139C File Offset: 0x0014F59C
		public VDmucKhoaphong(object keyID)
		{
			VDmucKhoaphong.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600549D RID: 21661 RVA: 0x001513B5 File Offset: 0x0014F5B5
		public VDmucKhoaphong(string columnName, object columnValue)
		{
			VDmucKhoaphong.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001CD8 RID: 7384
		// (get) Token: 0x0600549E RID: 21662 RVA: 0x001513D0 File Offset: 0x0014F5D0
		// (set) Token: 0x0600549F RID: 21663 RVA: 0x001513ED File Offset: 0x0014F5ED
		[XmlAttribute("Chon")]
		[Bindable(true)]
		public int Chon
		{
			get
			{
				return this.GetColumnValue<int>("chon");
			}
			set
			{
				base.SetColumnValue("chon", value);
			}
		}

		// Token: 0x17001CD9 RID: 7385
		// (get) Token: 0x060054A0 RID: 21664 RVA: 0x00151404 File Offset: 0x0014F604
		// (set) Token: 0x060054A1 RID: 21665 RVA: 0x00151421 File Offset: 0x0014F621
		[Bindable(true)]
		[XmlAttribute("IdKhoaphong")]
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

		// Token: 0x17001CDA RID: 7386
		// (get) Token: 0x060054A2 RID: 21666 RVA: 0x00151438 File Offset: 0x0014F638
		// (set) Token: 0x060054A3 RID: 21667 RVA: 0x00151455 File Offset: 0x0014F655
		[Bindable(true)]
		[XmlAttribute("MaKhoaphong")]
		public string MaKhoaphong
		{
			get
			{
				return this.GetColumnValue<string>("ma_khoaphong");
			}
			set
			{
				base.SetColumnValue("ma_khoaphong", value);
			}
		}

		// Token: 0x17001CDB RID: 7387
		// (get) Token: 0x060054A4 RID: 21668 RVA: 0x00151468 File Offset: 0x0014F668
		// (set) Token: 0x060054A5 RID: 21669 RVA: 0x00151485 File Offset: 0x0014F685
		[Bindable(true)]
		[XmlAttribute("TenKhoaphong")]
		public string TenKhoaphong
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoaphong");
			}
			set
			{
				base.SetColumnValue("ten_khoaphong", value);
			}
		}

		// Token: 0x17001CDC RID: 7388
		// (get) Token: 0x060054A6 RID: 21670 RVA: 0x00151498 File Offset: 0x0014F698
		// (set) Token: 0x060054A7 RID: 21671 RVA: 0x001514B5 File Offset: 0x0014F6B5
		[XmlAttribute("MaCha")]
		[Bindable(true)]
		public short? MaCha
		{
			get
			{
				return this.GetColumnValue<short?>("ma_cha");
			}
			set
			{
				base.SetColumnValue("ma_cha", value);
			}
		}

		// Token: 0x17001CDD RID: 7389
		// (get) Token: 0x060054A8 RID: 21672 RVA: 0x001514CC File Offset: 0x0014F6CC
		// (set) Token: 0x060054A9 RID: 21673 RVA: 0x001514E9 File Offset: 0x0014F6E9
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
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

		// Token: 0x17001CDE RID: 7390
		// (get) Token: 0x060054AA RID: 21674 RVA: 0x00151500 File Offset: 0x0014F700
		// (set) Token: 0x060054AB RID: 21675 RVA: 0x0015151D File Offset: 0x0014F71D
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

		// Token: 0x17001CDF RID: 7391
		// (get) Token: 0x060054AC RID: 21676 RVA: 0x00151530 File Offset: 0x0014F730
		// (set) Token: 0x060054AD RID: 21677 RVA: 0x0015154D File Offset: 0x0014F74D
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

		// Token: 0x17001CE0 RID: 7392
		// (get) Token: 0x060054AE RID: 21678 RVA: 0x00151564 File Offset: 0x0014F764
		// (set) Token: 0x060054AF RID: 21679 RVA: 0x00151581 File Offset: 0x0014F781
		[XmlAttribute("TamUng")]
		[Bindable(true)]
		public decimal? TamUng
		{
			get
			{
				return this.GetColumnValue<decimal?>("tam_ung");
			}
			set
			{
				base.SetColumnValue("tam_ung", value);
			}
		}

		// Token: 0x17001CE1 RID: 7393
		// (get) Token: 0x060054B0 RID: 21680 RVA: 0x00151598 File Offset: 0x0014F798
		// (set) Token: 0x060054B1 RID: 21681 RVA: 0x001515B5 File Offset: 0x0014F7B5
		[XmlAttribute("NoitruNgoaitru")]
		[Bindable(true)]
		public string NoitruNgoaitru
		{
			get
			{
				return this.GetColumnValue<string>("noitru_ngoaitru");
			}
			set
			{
				base.SetColumnValue("noitru_ngoaitru", value);
			}
		}

		// Token: 0x17001CE2 RID: 7394
		// (get) Token: 0x060054B2 RID: 21682 RVA: 0x001515C8 File Offset: 0x0014F7C8
		// (set) Token: 0x060054B3 RID: 21683 RVA: 0x001515E5 File Offset: 0x0014F7E5
		[Bindable(true)]
		[XmlAttribute("LaKhoacapcuu")]
		public byte? LaKhoacapcuu
		{
			get
			{
				return this.GetColumnValue<byte?>("la_khoacapcuu");
			}
			set
			{
				base.SetColumnValue("la_khoacapcuu", value);
			}
		}

		// Token: 0x17001CE3 RID: 7395
		// (get) Token: 0x060054B4 RID: 21684 RVA: 0x001515FC File Offset: 0x0014F7FC
		// (set) Token: 0x060054B5 RID: 21685 RVA: 0x00151619 File Offset: 0x0014F819
		[XmlAttribute("KieuKhoaphong")]
		[Bindable(true)]
		public string KieuKhoaphong
		{
			get
			{
				return this.GetColumnValue<string>("kieu_khoaphong");
			}
			set
			{
				base.SetColumnValue("kieu_khoaphong", value);
			}
		}

		// Token: 0x17001CE4 RID: 7396
		// (get) Token: 0x060054B6 RID: 21686 RVA: 0x0015162C File Offset: 0x0014F82C
		// (set) Token: 0x060054B7 RID: 21687 RVA: 0x00151649 File Offset: 0x0014F849
		[Bindable(true)]
		[XmlAttribute("PhongChucnang")]
		public byte? PhongChucnang
		{
			get
			{
				return this.GetColumnValue<byte?>("phong_chucnang");
			}
			set
			{
				base.SetColumnValue("phong_chucnang", value);
			}
		}

		// Token: 0x17001CE5 RID: 7397
		// (get) Token: 0x060054B8 RID: 21688 RVA: 0x00151660 File Offset: 0x0014F860
		// (set) Token: 0x060054B9 RID: 21689 RVA: 0x0015167D File Offset: 0x0014F87D
		[XmlAttribute("MaDonvitinh")]
		[Bindable(true)]
		public string MaDonvitinh
		{
			get
			{
				return this.GetColumnValue<string>("ma_donvitinh");
			}
			set
			{
				base.SetColumnValue("ma_donvitinh", value);
			}
		}

		// Token: 0x17001CE6 RID: 7398
		// (get) Token: 0x060054BA RID: 21690 RVA: 0x00151690 File Offset: 0x0014F890
		// (set) Token: 0x060054BB RID: 21691 RVA: 0x001516AD File Offset: 0x0014F8AD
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

		// Token: 0x17001CE7 RID: 7399
		// (get) Token: 0x060054BC RID: 21692 RVA: 0x001516C0 File Offset: 0x0014F8C0
		// (set) Token: 0x060054BD RID: 21693 RVA: 0x001516DD File Offset: 0x0014F8DD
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

		// Token: 0x17001CE8 RID: 7400
		// (get) Token: 0x060054BE RID: 21694 RVA: 0x001516F4 File Offset: 0x0014F8F4
		// (set) Token: 0x060054BF RID: 21695 RVA: 0x00151711 File Offset: 0x0014F911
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

		// Token: 0x17001CE9 RID: 7401
		// (get) Token: 0x060054C0 RID: 21696 RVA: 0x00151724 File Offset: 0x0014F924
		// (set) Token: 0x060054C1 RID: 21697 RVA: 0x00151741 File Offset: 0x0014F941
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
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

		// Token: 0x17001CEA RID: 7402
		// (get) Token: 0x060054C2 RID: 21698 RVA: 0x00151758 File Offset: 0x0014F958
		// (set) Token: 0x060054C3 RID: 21699 RVA: 0x00151775 File Offset: 0x0014F975
		[XmlAttribute("ChiDan")]
		[Bindable(true)]
		public string ChiDan
		{
			get
			{
				return this.GetColumnValue<string>("chi_dan");
			}
			set
			{
				base.SetColumnValue("chi_dan", value);
			}
		}

		// Token: 0x17001CEB RID: 7403
		// (get) Token: 0x060054C4 RID: 21700 RVA: 0x00151788 File Offset: 0x0014F988
		// (set) Token: 0x060054C5 RID: 21701 RVA: 0x001517A5 File Offset: 0x0014F9A5
		[Bindable(true)]
		[XmlAttribute("MaPhongStt")]
		public string MaPhongStt
		{
			get
			{
				return this.GetColumnValue<string>("ma_phong_stt");
			}
			set
			{
				base.SetColumnValue("ma_phong_stt", value);
			}
		}

		// Token: 0x17001CEC RID: 7404
		// (get) Token: 0x060054C6 RID: 21702 RVA: 0x001517B8 File Offset: 0x0014F9B8
		// (set) Token: 0x060054C7 RID: 21703 RVA: 0x001517D5 File Offset: 0x0014F9D5
		[XmlAttribute("TenDonvitinh")]
		[Bindable(true)]
		public string TenDonvitinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_donvitinh");
			}
			set
			{
				base.SetColumnValue("ten_donvitinh", value);
			}
		}

		// Token: 0x17001CED RID: 7405
		// (get) Token: 0x060054C8 RID: 21704 RVA: 0x001517E8 File Offset: 0x0014F9E8
		// (set) Token: 0x060054C9 RID: 21705 RVA: 0x00151805 File Offset: 0x0014FA05
		[XmlAttribute("TenKhoaphongCaptren")]
		[Bindable(true)]
		public string TenKhoaphongCaptren
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoaphong_captren");
			}
			set
			{
				base.SetColumnValue("ten_khoaphong_captren", value);
			}
		}

		// Token: 0x17001CEE RID: 7406
		// (get) Token: 0x060054CA RID: 21706 RVA: 0x00151818 File Offset: 0x0014FA18
		// (set) Token: 0x060054CB RID: 21707 RVA: 0x00151835 File Offset: 0x0014FA35
		[XmlAttribute("TenLoaikhoaphong")]
		[Bindable(true)]
		public string TenLoaikhoaphong
		{
			get
			{
				return this.GetColumnValue<string>("ten_loaikhoaphong");
			}
			set
			{
				base.SetColumnValue("ten_loaikhoaphong", value);
			}
		}

		// Token: 0x17001CEF RID: 7407
		// (get) Token: 0x060054CC RID: 21708 RVA: 0x00151848 File Offset: 0x0014FA48
		// (set) Token: 0x060054CD RID: 21709 RVA: 0x00151865 File Offset: 0x0014FA65
		[XmlAttribute("TenKieukhoaphong")]
		[Bindable(true)]
		public string TenKieukhoaphong
		{
			get
			{
				return this.GetColumnValue<string>("ten_kieukhoaphong");
			}
			set
			{
				base.SetColumnValue("ten_kieukhoaphong", value);
			}
		}

		// Token: 0x060054CE RID: 21710 RVA: 0x00151878 File Offset: 0x0014FA78
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x060054CF RID: 21711 RVA: 0x00151894 File Offset: 0x0014FA94
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002B3 RID: 691
		public struct Columns
		{
			// Token: 0x04000FEA RID: 4074
			public static string Chon = "chon";

			// Token: 0x04000FEB RID: 4075
			public static string IdKhoaphong = "id_khoaphong";

			// Token: 0x04000FEC RID: 4076
			public static string MaKhoaphong = "ma_khoaphong";

			// Token: 0x04000FED RID: 4077
			public static string TenKhoaphong = "ten_khoaphong";

			// Token: 0x04000FEE RID: 4078
			public static string MaCha = "ma_cha";

			// Token: 0x04000FEF RID: 4079
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000FF0 RID: 4080
			public static string MotaThem = "mota_them";

			// Token: 0x04000FF1 RID: 4081
			public static string DonGia = "don_gia";

			// Token: 0x04000FF2 RID: 4082
			public static string TamUng = "tam_ung";

			// Token: 0x04000FF3 RID: 4083
			public static string NoitruNgoaitru = "noitru_ngoaitru";

			// Token: 0x04000FF4 RID: 4084
			public static string LaKhoacapcuu = "la_khoacapcuu";

			// Token: 0x04000FF5 RID: 4085
			public static string KieuKhoaphong = "kieu_khoaphong";

			// Token: 0x04000FF6 RID: 4086
			public static string PhongChucnang = "phong_chucnang";

			// Token: 0x04000FF7 RID: 4087
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04000FF8 RID: 4088
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000FF9 RID: 4089
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000FFA RID: 4090
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000FFB RID: 4091
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000FFC RID: 4092
			public static string ChiDan = "chi_dan";

			// Token: 0x04000FFD RID: 4093
			public static string MaPhongStt = "ma_phong_stt";

			// Token: 0x04000FFE RID: 4094
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x04000FFF RID: 4095
			public static string TenKhoaphongCaptren = "ten_khoaphong_captren";

			// Token: 0x04001000 RID: 4096
			public static string TenLoaikhoaphong = "ten_loaikhoaphong";

			// Token: 0x04001001 RID: 4097
			public static string TenKieukhoaphong = "ten_kieukhoaphong";
		}
	}
}
