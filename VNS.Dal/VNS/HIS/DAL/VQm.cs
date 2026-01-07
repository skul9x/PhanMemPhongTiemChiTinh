using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000238 RID: 568
	[Serializable]
	public class VQm : ReadOnlyRecord<VQm>, IReadOnlyRecord
	{
		// Token: 0x060044C4 RID: 17604 RVA: 0x0010FBC8 File Offset: 0x0010DDC8
		protected static void SetSQLProps()
		{
			VQm.GetTableSchema();
		}

		// Token: 0x17001768 RID: 5992
		// (get) Token: 0x060044C5 RID: 17605 RVA: 0x0010FBD4 File Offset: 0x0010DDD4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VQm>.BaseSchema == null)
				{
					VQm.SetSQLProps();
				}
				return RecordBase<VQm>.BaseSchema;
			}
		}

		// Token: 0x060044C6 RID: 17606 RVA: 0x0010FC04 File Offset: 0x0010DE04
		private static void GetTableSchema()
		{
			if (!RecordBase<VQm>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_QMS", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kham";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_benhnhan";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_luotkham";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "don_gia";
				tableColumn4.DataType = DbType.Currency;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "trangthai_thanhtoan";
				tableColumn5.DataType = DbType.Byte;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_dangky";
				tableColumn6.DataType = DbType.DateTime;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ngay_tiepdon";
				tableColumn7.DataType = DbType.DateTime;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "nguoi_tao";
				tableColumn8.DataType = DbType.AnsiString;
				tableColumn8.MaxLength = 50;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "phu_thu";
				tableColumn9.DataType = DbType.Currency;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "id_phongkham";
				tableColumn10.DataType = DbType.Int16;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "id_bacsikham";
				tableColumn11.DataType = DbType.Int16;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "trangthai_in";
				tableColumn12.DataType = DbType.Byte;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngay_sua";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nguoi_sua";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 50;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "trang_thai";
				tableColumn15.DataType = DbType.Byte;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "trangthai_huy";
				tableColumn16.DataType = DbType.Byte;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "stt_kham";
				tableColumn17.DataType = DbType.Int16;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "bhyt_chitra";
				tableColumn18.DataType = DbType.Decimal;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "bnhan_chitra";
				tableColumn19.DataType = DbType.Decimal;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "ngay_thanhtoan";
				tableColumn20.DataType = DbType.DateTime;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "id_dichvu_kcb";
				tableColumn21.DataType = DbType.Int16;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ten_dichvu_kcb";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 200;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "noitru";
				tableColumn23.DataType = DbType.Byte;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "id_thanhtoan";
				tableColumn24.DataType = DbType.Int64;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ma_khoa_thuchien";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 10;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "tu_tuc";
				tableColumn26.DataType = DbType.Byte;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "kham_ngoaigio";
				tableColumn27.DataType = DbType.Byte;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "ma_phong_stt";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 20;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "la_phidichvukemtheo";
				tableColumn29.DataType = DbType.Byte;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "ma_doituongkcb";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 10;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "id_doituongkcb";
				tableColumn31.DataType = DbType.Int16;
				tableColumn31.MaxLength = 0;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "id_loaidoituongkcb";
				tableColumn32.DataType = DbType.Byte;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "id_khoakcb";
				tableColumn33.DataType = DbType.Int16;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "dachidinh_cls";
				tableColumn34.DataType = DbType.Byte;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "dake_donthuoc";
				tableColumn35.DataType = DbType.Byte;
				tableColumn35.MaxLength = 0;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				table.Columns.Add(tableColumn35);
				RecordBase<VQm>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_QMS", table);
			}
		}

		// Token: 0x060044C7 RID: 17607 RVA: 0x001109D4 File Offset: 0x0010EBD4
		public static Query CreateQuery()
		{
			return new Query(VQm.Schema);
		}

		// Token: 0x060044C8 RID: 17608 RVA: 0x001109F0 File Offset: 0x0010EBF0
		public VQm()
		{
			VQm.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x060044C9 RID: 17609 RVA: 0x00110A10 File Offset: 0x0010EC10
		public VQm(bool useDatabaseDefaults)
		{
			VQm.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060044CA RID: 17610 RVA: 0x00110A44 File Offset: 0x0010EC44
		public VQm(object keyID)
		{
			VQm.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x060044CB RID: 17611 RVA: 0x00110A5D File Offset: 0x0010EC5D
		public VQm(string columnName, object columnValue)
		{
			VQm.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001769 RID: 5993
		// (get) Token: 0x060044CC RID: 17612 RVA: 0x00110A78 File Offset: 0x0010EC78
		// (set) Token: 0x060044CD RID: 17613 RVA: 0x00110A95 File Offset: 0x0010EC95
		[XmlAttribute("IdKham")]
		[Bindable(true)]
		public long IdKham
		{
			get
			{
				return this.GetColumnValue<long>("id_kham");
			}
			set
			{
				base.SetColumnValue("id_kham", value);
			}
		}

		// Token: 0x1700176A RID: 5994
		// (get) Token: 0x060044CE RID: 17614 RVA: 0x00110AAC File Offset: 0x0010ECAC
		// (set) Token: 0x060044CF RID: 17615 RVA: 0x00110AC9 File Offset: 0x0010ECC9
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return this.GetColumnValue<long>("id_benhnhan");
			}
			set
			{
				base.SetColumnValue("id_benhnhan", value);
			}
		}

		// Token: 0x1700176B RID: 5995
		// (get) Token: 0x060044D0 RID: 17616 RVA: 0x00110AE0 File Offset: 0x0010ECE0
		// (set) Token: 0x060044D1 RID: 17617 RVA: 0x00110AFD File Offset: 0x0010ECFD
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return this.GetColumnValue<string>("ma_luotkham");
			}
			set
			{
				base.SetColumnValue("ma_luotkham", value);
			}
		}

		// Token: 0x1700176C RID: 5996
		// (get) Token: 0x060044D2 RID: 17618 RVA: 0x00110B10 File Offset: 0x0010ED10
		// (set) Token: 0x060044D3 RID: 17619 RVA: 0x00110B2D File Offset: 0x0010ED2D
		[XmlAttribute("DonGia")]
		[Bindable(true)]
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

		// Token: 0x1700176D RID: 5997
		// (get) Token: 0x060044D4 RID: 17620 RVA: 0x00110B44 File Offset: 0x0010ED44
		// (set) Token: 0x060044D5 RID: 17621 RVA: 0x00110B61 File Offset: 0x0010ED61
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
		public byte TrangthaiThanhtoan
		{
			get
			{
				return this.GetColumnValue<byte>("trangthai_thanhtoan");
			}
			set
			{
				base.SetColumnValue("trangthai_thanhtoan", value);
			}
		}

		// Token: 0x1700176E RID: 5998
		// (get) Token: 0x060044D6 RID: 17622 RVA: 0x00110B78 File Offset: 0x0010ED78
		// (set) Token: 0x060044D7 RID: 17623 RVA: 0x00110B95 File Offset: 0x0010ED95
		[XmlAttribute("NgayDangky")]
		[Bindable(true)]
		public DateTime? NgayDangky
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_dangky");
			}
			set
			{
				base.SetColumnValue("ngay_dangky", value);
			}
		}

		// Token: 0x1700176F RID: 5999
		// (get) Token: 0x060044D8 RID: 17624 RVA: 0x00110BAC File Offset: 0x0010EDAC
		// (set) Token: 0x060044D9 RID: 17625 RVA: 0x00110BC9 File Offset: 0x0010EDC9
		[XmlAttribute("NgayTiepdon")]
		[Bindable(true)]
		public DateTime? NgayTiepdon
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_tiepdon");
			}
			set
			{
				base.SetColumnValue("ngay_tiepdon", value);
			}
		}

		// Token: 0x17001770 RID: 6000
		// (get) Token: 0x060044DA RID: 17626 RVA: 0x00110BE0 File Offset: 0x0010EDE0
		// (set) Token: 0x060044DB RID: 17627 RVA: 0x00110BFD File Offset: 0x0010EDFD
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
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

		// Token: 0x17001771 RID: 6001
		// (get) Token: 0x060044DC RID: 17628 RVA: 0x00110C10 File Offset: 0x0010EE10
		// (set) Token: 0x060044DD RID: 17629 RVA: 0x00110C2D File Offset: 0x0010EE2D
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
		public decimal? PhuThu
		{
			get
			{
				return this.GetColumnValue<decimal?>("phu_thu");
			}
			set
			{
				base.SetColumnValue("phu_thu", value);
			}
		}

		// Token: 0x17001772 RID: 6002
		// (get) Token: 0x060044DE RID: 17630 RVA: 0x00110C44 File Offset: 0x0010EE44
		// (set) Token: 0x060044DF RID: 17631 RVA: 0x00110C61 File Offset: 0x0010EE61
		[XmlAttribute("IdPhongkham")]
		[Bindable(true)]
		public short? IdPhongkham
		{
			get
			{
				return this.GetColumnValue<short?>("id_phongkham");
			}
			set
			{
				base.SetColumnValue("id_phongkham", value);
			}
		}

		// Token: 0x17001773 RID: 6003
		// (get) Token: 0x060044E0 RID: 17632 RVA: 0x00110C78 File Offset: 0x0010EE78
		// (set) Token: 0x060044E1 RID: 17633 RVA: 0x00110C95 File Offset: 0x0010EE95
		[Bindable(true)]
		[XmlAttribute("IdBacsikham")]
		public short? IdBacsikham
		{
			get
			{
				return this.GetColumnValue<short?>("id_bacsikham");
			}
			set
			{
				base.SetColumnValue("id_bacsikham", value);
			}
		}

		// Token: 0x17001774 RID: 6004
		// (get) Token: 0x060044E2 RID: 17634 RVA: 0x00110CAC File Offset: 0x0010EEAC
		// (set) Token: 0x060044E3 RID: 17635 RVA: 0x00110CC9 File Offset: 0x0010EEC9
		[Bindable(true)]
		[XmlAttribute("TrangthaiIn")]
		public byte? TrangthaiIn
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_in");
			}
			set
			{
				base.SetColumnValue("trangthai_in", value);
			}
		}

		// Token: 0x17001775 RID: 6005
		// (get) Token: 0x060044E4 RID: 17636 RVA: 0x00110CE0 File Offset: 0x0010EEE0
		// (set) Token: 0x060044E5 RID: 17637 RVA: 0x00110CFD File Offset: 0x0010EEFD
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

		// Token: 0x17001776 RID: 6006
		// (get) Token: 0x060044E6 RID: 17638 RVA: 0x00110D14 File Offset: 0x0010EF14
		// (set) Token: 0x060044E7 RID: 17639 RVA: 0x00110D31 File Offset: 0x0010EF31
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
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

		// Token: 0x17001777 RID: 6007
		// (get) Token: 0x060044E8 RID: 17640 RVA: 0x00110D44 File Offset: 0x0010EF44
		// (set) Token: 0x060044E9 RID: 17641 RVA: 0x00110D61 File Offset: 0x0010EF61
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return this.GetColumnValue<byte?>("trang_thai");
			}
			set
			{
				base.SetColumnValue("trang_thai", value);
			}
		}

		// Token: 0x17001778 RID: 6008
		// (get) Token: 0x060044EA RID: 17642 RVA: 0x00110D78 File Offset: 0x0010EF78
		// (set) Token: 0x060044EB RID: 17643 RVA: 0x00110D95 File Offset: 0x0010EF95
		[XmlAttribute("TrangthaiHuy")]
		[Bindable(true)]
		public byte? TrangthaiHuy
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_huy");
			}
			set
			{
				base.SetColumnValue("trangthai_huy", value);
			}
		}

		// Token: 0x17001779 RID: 6009
		// (get) Token: 0x060044EC RID: 17644 RVA: 0x00110DAC File Offset: 0x0010EFAC
		// (set) Token: 0x060044ED RID: 17645 RVA: 0x00110DC9 File Offset: 0x0010EFC9
		[Bindable(true)]
		[XmlAttribute("SttKham")]
		public short? SttKham
		{
			get
			{
				return this.GetColumnValue<short?>("stt_kham");
			}
			set
			{
				base.SetColumnValue("stt_kham", value);
			}
		}

		// Token: 0x1700177A RID: 6010
		// (get) Token: 0x060044EE RID: 17646 RVA: 0x00110DE0 File Offset: 0x0010EFE0
		// (set) Token: 0x060044EF RID: 17647 RVA: 0x00110DFD File Offset: 0x0010EFFD
		[XmlAttribute("BhytChitra")]
		[Bindable(true)]
		public decimal? BhytChitra
		{
			get
			{
				return this.GetColumnValue<decimal?>("bhyt_chitra");
			}
			set
			{
				base.SetColumnValue("bhyt_chitra", value);
			}
		}

		// Token: 0x1700177B RID: 6011
		// (get) Token: 0x060044F0 RID: 17648 RVA: 0x00110E14 File Offset: 0x0010F014
		// (set) Token: 0x060044F1 RID: 17649 RVA: 0x00110E31 File Offset: 0x0010F031
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
		public decimal? BnhanChitra
		{
			get
			{
				return this.GetColumnValue<decimal?>("bnhan_chitra");
			}
			set
			{
				base.SetColumnValue("bnhan_chitra", value);
			}
		}

		// Token: 0x1700177C RID: 6012
		// (get) Token: 0x060044F2 RID: 17650 RVA: 0x00110E48 File Offset: 0x0010F048
		// (set) Token: 0x060044F3 RID: 17651 RVA: 0x00110E65 File Offset: 0x0010F065
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_thanhtoan");
			}
			set
			{
				base.SetColumnValue("ngay_thanhtoan", value);
			}
		}

		// Token: 0x1700177D RID: 6013
		// (get) Token: 0x060044F4 RID: 17652 RVA: 0x00110E7C File Offset: 0x0010F07C
		// (set) Token: 0x060044F5 RID: 17653 RVA: 0x00110E99 File Offset: 0x0010F099
		[XmlAttribute("IdDichvuKcb")]
		[Bindable(true)]
		public short? IdDichvuKcb
		{
			get
			{
				return this.GetColumnValue<short?>("id_dichvu_kcb");
			}
			set
			{
				base.SetColumnValue("id_dichvu_kcb", value);
			}
		}

		// Token: 0x1700177E RID: 6014
		// (get) Token: 0x060044F6 RID: 17654 RVA: 0x00110EB0 File Offset: 0x0010F0B0
		// (set) Token: 0x060044F7 RID: 17655 RVA: 0x00110ECD File Offset: 0x0010F0CD
		[Bindable(true)]
		[XmlAttribute("TenDichvuKcb")]
		public string TenDichvuKcb
		{
			get
			{
				return this.GetColumnValue<string>("ten_dichvu_kcb");
			}
			set
			{
				base.SetColumnValue("ten_dichvu_kcb", value);
			}
		}

		// Token: 0x1700177F RID: 6015
		// (get) Token: 0x060044F8 RID: 17656 RVA: 0x00110EE0 File Offset: 0x0010F0E0
		// (set) Token: 0x060044F9 RID: 17657 RVA: 0x00110EFD File Offset: 0x0010F0FD
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte? Noitru
		{
			get
			{
				return this.GetColumnValue<byte?>("noitru");
			}
			set
			{
				base.SetColumnValue("noitru", value);
			}
		}

		// Token: 0x17001780 RID: 6016
		// (get) Token: 0x060044FA RID: 17658 RVA: 0x00110F14 File Offset: 0x0010F114
		// (set) Token: 0x060044FB RID: 17659 RVA: 0x00110F31 File Offset: 0x0010F131
		[Bindable(true)]
		[XmlAttribute("IdThanhtoan")]
		public long? IdThanhtoan
		{
			get
			{
				return this.GetColumnValue<long?>("id_thanhtoan");
			}
			set
			{
				base.SetColumnValue("id_thanhtoan", value);
			}
		}

		// Token: 0x17001781 RID: 6017
		// (get) Token: 0x060044FC RID: 17660 RVA: 0x00110F48 File Offset: 0x0010F148
		// (set) Token: 0x060044FD RID: 17661 RVA: 0x00110F65 File Offset: 0x0010F165
		[Bindable(true)]
		[XmlAttribute("MaKhoaThuchien")]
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

		// Token: 0x17001782 RID: 6018
		// (get) Token: 0x060044FE RID: 17662 RVA: 0x00110F78 File Offset: 0x0010F178
		// (set) Token: 0x060044FF RID: 17663 RVA: 0x00110F95 File Offset: 0x0010F195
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

		// Token: 0x17001783 RID: 6019
		// (get) Token: 0x06004500 RID: 17664 RVA: 0x00110FAC File Offset: 0x0010F1AC
		// (set) Token: 0x06004501 RID: 17665 RVA: 0x00110FC9 File Offset: 0x0010F1C9
		[XmlAttribute("KhamNgoaigio")]
		[Bindable(true)]
		public byte? KhamNgoaigio
		{
			get
			{
				return this.GetColumnValue<byte?>("kham_ngoaigio");
			}
			set
			{
				base.SetColumnValue("kham_ngoaigio", value);
			}
		}

		// Token: 0x17001784 RID: 6020
		// (get) Token: 0x06004502 RID: 17666 RVA: 0x00110FE0 File Offset: 0x0010F1E0
		// (set) Token: 0x06004503 RID: 17667 RVA: 0x00110FFD File Offset: 0x0010F1FD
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

		// Token: 0x17001785 RID: 6021
		// (get) Token: 0x06004504 RID: 17668 RVA: 0x00111010 File Offset: 0x0010F210
		// (set) Token: 0x06004505 RID: 17669 RVA: 0x0011102D File Offset: 0x0010F22D
		[XmlAttribute("LaPhidichvukemtheo")]
		[Bindable(true)]
		public byte? LaPhidichvukemtheo
		{
			get
			{
				return this.GetColumnValue<byte?>("la_phidichvukemtheo");
			}
			set
			{
				base.SetColumnValue("la_phidichvukemtheo", value);
			}
		}

		// Token: 0x17001786 RID: 6022
		// (get) Token: 0x06004506 RID: 17670 RVA: 0x00111044 File Offset: 0x0010F244
		// (set) Token: 0x06004507 RID: 17671 RVA: 0x00111061 File Offset: 0x0010F261
		[XmlAttribute("MaDoituongkcb")]
		[Bindable(true)]
		public string MaDoituongkcb
		{
			get
			{
				return this.GetColumnValue<string>("ma_doituongkcb");
			}
			set
			{
				base.SetColumnValue("ma_doituongkcb", value);
			}
		}

		// Token: 0x17001787 RID: 6023
		// (get) Token: 0x06004508 RID: 17672 RVA: 0x00111074 File Offset: 0x0010F274
		// (set) Token: 0x06004509 RID: 17673 RVA: 0x00111091 File Offset: 0x0010F291
		[XmlAttribute("IdDoituongkcb")]
		[Bindable(true)]
		public short? IdDoituongkcb
		{
			get
			{
				return this.GetColumnValue<short?>("id_doituongkcb");
			}
			set
			{
				base.SetColumnValue("id_doituongkcb", value);
			}
		}

		// Token: 0x17001788 RID: 6024
		// (get) Token: 0x0600450A RID: 17674 RVA: 0x001110A8 File Offset: 0x0010F2A8
		// (set) Token: 0x0600450B RID: 17675 RVA: 0x001110C5 File Offset: 0x0010F2C5
		[XmlAttribute("IdLoaidoituongkcb")]
		[Bindable(true)]
		public byte? IdLoaidoituongkcb
		{
			get
			{
				return this.GetColumnValue<byte?>("id_loaidoituongkcb");
			}
			set
			{
				base.SetColumnValue("id_loaidoituongkcb", value);
			}
		}

		// Token: 0x17001789 RID: 6025
		// (get) Token: 0x0600450C RID: 17676 RVA: 0x001110DC File Offset: 0x0010F2DC
		// (set) Token: 0x0600450D RID: 17677 RVA: 0x001110F9 File Offset: 0x0010F2F9
		[XmlAttribute("IdKhoakcb")]
		[Bindable(true)]
		public short? IdKhoakcb
		{
			get
			{
				return this.GetColumnValue<short?>("id_khoakcb");
			}
			set
			{
				base.SetColumnValue("id_khoakcb", value);
			}
		}

		// Token: 0x1700178A RID: 6026
		// (get) Token: 0x0600450E RID: 17678 RVA: 0x00111110 File Offset: 0x0010F310
		// (set) Token: 0x0600450F RID: 17679 RVA: 0x0011112D File Offset: 0x0010F32D
		[Bindable(true)]
		[XmlAttribute("DachidinhCls")]
		public byte? DachidinhCls
		{
			get
			{
				return this.GetColumnValue<byte?>("dachidinh_cls");
			}
			set
			{
				base.SetColumnValue("dachidinh_cls", value);
			}
		}

		// Token: 0x1700178B RID: 6027
		// (get) Token: 0x06004510 RID: 17680 RVA: 0x00111144 File Offset: 0x0010F344
		// (set) Token: 0x06004511 RID: 17681 RVA: 0x00111161 File Offset: 0x0010F361
		[Bindable(true)]
		[XmlAttribute("DakeDonthuoc")]
		public byte? DakeDonthuoc
		{
			get
			{
				return this.GetColumnValue<byte?>("dake_donthuoc");
			}
			set
			{
				base.SetColumnValue("dake_donthuoc", value);
			}
		}

		// Token: 0x06004512 RID: 17682 RVA: 0x00111178 File Offset: 0x0010F378
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06004513 RID: 17683 RVA: 0x00111194 File Offset: 0x0010F394
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000239 RID: 569
		public struct Columns
		{
			// Token: 0x04000E31 RID: 3633
			public static string IdKham = "id_kham";

			// Token: 0x04000E32 RID: 3634
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000E33 RID: 3635
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000E34 RID: 3636
			public static string DonGia = "don_gia";

			// Token: 0x04000E35 RID: 3637
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000E36 RID: 3638
			public static string NgayDangky = "ngay_dangky";

			// Token: 0x04000E37 RID: 3639
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x04000E38 RID: 3640
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000E39 RID: 3641
			public static string PhuThu = "phu_thu";

			// Token: 0x04000E3A RID: 3642
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x04000E3B RID: 3643
			public static string IdBacsikham = "id_bacsikham";

			// Token: 0x04000E3C RID: 3644
			public static string TrangthaiIn = "trangthai_in";

			// Token: 0x04000E3D RID: 3645
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000E3E RID: 3646
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000E3F RID: 3647
			public static string TrangThai = "trang_thai";

			// Token: 0x04000E40 RID: 3648
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04000E41 RID: 3649
			public static string SttKham = "stt_kham";

			// Token: 0x04000E42 RID: 3650
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000E43 RID: 3651
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000E44 RID: 3652
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000E45 RID: 3653
			public static string IdDichvuKcb = "id_dichvu_kcb";

			// Token: 0x04000E46 RID: 3654
			public static string TenDichvuKcb = "ten_dichvu_kcb";

			// Token: 0x04000E47 RID: 3655
			public static string Noitru = "noitru";

			// Token: 0x04000E48 RID: 3656
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04000E49 RID: 3657
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000E4A RID: 3658
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000E4B RID: 3659
			public static string KhamNgoaigio = "kham_ngoaigio";

			// Token: 0x04000E4C RID: 3660
			public static string MaPhongStt = "ma_phong_stt";

			// Token: 0x04000E4D RID: 3661
			public static string LaPhidichvukemtheo = "la_phidichvukemtheo";

			// Token: 0x04000E4E RID: 3662
			public static string MaDoituongkcb = "ma_doituongkcb";

			// Token: 0x04000E4F RID: 3663
			public static string IdDoituongkcb = "id_doituongkcb";

			// Token: 0x04000E50 RID: 3664
			public static string IdLoaidoituongkcb = "id_loaidoituongkcb";

			// Token: 0x04000E51 RID: 3665
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x04000E52 RID: 3666
			public static string DachidinhCls = "dachidinh_cls";

			// Token: 0x04000E53 RID: 3667
			public static string DakeDonthuoc = "dake_donthuoc";
		}
	}
}
