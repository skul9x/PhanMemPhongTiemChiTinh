using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002D0 RID: 720
	[Serializable]
	public class VQm : ReadOnlyRecord<VQm>, IReadOnlyRecord
	{
		// Token: 0x06005A5E RID: 23134 RVA: 0x0016C02C File Offset: 0x0016A22C
		protected static void SetSQLProps()
		{
			VQm.GetTableSchema();
		}

		// Token: 0x17001F89 RID: 8073
		// (get) Token: 0x06005A5F RID: 23135 RVA: 0x0016C038 File Offset: 0x0016A238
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

		// Token: 0x06005A60 RID: 23136 RVA: 0x0016C068 File Offset: 0x0016A268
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

		// Token: 0x06005A61 RID: 23137 RVA: 0x0016CE38 File Offset: 0x0016B038
		public static Query CreateQuery()
		{
			return new Query(VQm.Schema);
		}

		// Token: 0x06005A62 RID: 23138 RVA: 0x0016CE54 File Offset: 0x0016B054
		public VQm()
		{
			VQm.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005A63 RID: 23139 RVA: 0x0016CE74 File Offset: 0x0016B074
		public VQm(bool useDatabaseDefaults)
		{
			VQm.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005A64 RID: 23140 RVA: 0x0016CEA8 File Offset: 0x0016B0A8
		public VQm(object keyID)
		{
			VQm.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005A65 RID: 23141 RVA: 0x0016CEC1 File Offset: 0x0016B0C1
		public VQm(string columnName, object columnValue)
		{
			VQm.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001F8A RID: 8074
		// (get) Token: 0x06005A66 RID: 23142 RVA: 0x0016CEDC File Offset: 0x0016B0DC
		// (set) Token: 0x06005A67 RID: 23143 RVA: 0x0016CEF9 File Offset: 0x0016B0F9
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

		// Token: 0x17001F8B RID: 8075
		// (get) Token: 0x06005A68 RID: 23144 RVA: 0x0016CF10 File Offset: 0x0016B110
		// (set) Token: 0x06005A69 RID: 23145 RVA: 0x0016CF2D File Offset: 0x0016B12D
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

		// Token: 0x17001F8C RID: 8076
		// (get) Token: 0x06005A6A RID: 23146 RVA: 0x0016CF44 File Offset: 0x0016B144
		// (set) Token: 0x06005A6B RID: 23147 RVA: 0x0016CF61 File Offset: 0x0016B161
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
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

		// Token: 0x17001F8D RID: 8077
		// (get) Token: 0x06005A6C RID: 23148 RVA: 0x0016CF74 File Offset: 0x0016B174
		// (set) Token: 0x06005A6D RID: 23149 RVA: 0x0016CF91 File Offset: 0x0016B191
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

		// Token: 0x17001F8E RID: 8078
		// (get) Token: 0x06005A6E RID: 23150 RVA: 0x0016CFA8 File Offset: 0x0016B1A8
		// (set) Token: 0x06005A6F RID: 23151 RVA: 0x0016CFC5 File Offset: 0x0016B1C5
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

		// Token: 0x17001F8F RID: 8079
		// (get) Token: 0x06005A70 RID: 23152 RVA: 0x0016CFDC File Offset: 0x0016B1DC
		// (set) Token: 0x06005A71 RID: 23153 RVA: 0x0016CFF9 File Offset: 0x0016B1F9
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

		// Token: 0x17001F90 RID: 8080
		// (get) Token: 0x06005A72 RID: 23154 RVA: 0x0016D010 File Offset: 0x0016B210
		// (set) Token: 0x06005A73 RID: 23155 RVA: 0x0016D02D File Offset: 0x0016B22D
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

		// Token: 0x17001F91 RID: 8081
		// (get) Token: 0x06005A74 RID: 23156 RVA: 0x0016D044 File Offset: 0x0016B244
		// (set) Token: 0x06005A75 RID: 23157 RVA: 0x0016D061 File Offset: 0x0016B261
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

		// Token: 0x17001F92 RID: 8082
		// (get) Token: 0x06005A76 RID: 23158 RVA: 0x0016D074 File Offset: 0x0016B274
		// (set) Token: 0x06005A77 RID: 23159 RVA: 0x0016D091 File Offset: 0x0016B291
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

		// Token: 0x17001F93 RID: 8083
		// (get) Token: 0x06005A78 RID: 23160 RVA: 0x0016D0A8 File Offset: 0x0016B2A8
		// (set) Token: 0x06005A79 RID: 23161 RVA: 0x0016D0C5 File Offset: 0x0016B2C5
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

		// Token: 0x17001F94 RID: 8084
		// (get) Token: 0x06005A7A RID: 23162 RVA: 0x0016D0DC File Offset: 0x0016B2DC
		// (set) Token: 0x06005A7B RID: 23163 RVA: 0x0016D0F9 File Offset: 0x0016B2F9
		[XmlAttribute("IdBacsikham")]
		[Bindable(true)]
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

		// Token: 0x17001F95 RID: 8085
		// (get) Token: 0x06005A7C RID: 23164 RVA: 0x0016D110 File Offset: 0x0016B310
		// (set) Token: 0x06005A7D RID: 23165 RVA: 0x0016D12D File Offset: 0x0016B32D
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

		// Token: 0x17001F96 RID: 8086
		// (get) Token: 0x06005A7E RID: 23166 RVA: 0x0016D144 File Offset: 0x0016B344
		// (set) Token: 0x06005A7F RID: 23167 RVA: 0x0016D161 File Offset: 0x0016B361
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

		// Token: 0x17001F97 RID: 8087
		// (get) Token: 0x06005A80 RID: 23168 RVA: 0x0016D178 File Offset: 0x0016B378
		// (set) Token: 0x06005A81 RID: 23169 RVA: 0x0016D195 File Offset: 0x0016B395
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

		// Token: 0x17001F98 RID: 8088
		// (get) Token: 0x06005A82 RID: 23170 RVA: 0x0016D1A8 File Offset: 0x0016B3A8
		// (set) Token: 0x06005A83 RID: 23171 RVA: 0x0016D1C5 File Offset: 0x0016B3C5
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

		// Token: 0x17001F99 RID: 8089
		// (get) Token: 0x06005A84 RID: 23172 RVA: 0x0016D1DC File Offset: 0x0016B3DC
		// (set) Token: 0x06005A85 RID: 23173 RVA: 0x0016D1F9 File Offset: 0x0016B3F9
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

		// Token: 0x17001F9A RID: 8090
		// (get) Token: 0x06005A86 RID: 23174 RVA: 0x0016D210 File Offset: 0x0016B410
		// (set) Token: 0x06005A87 RID: 23175 RVA: 0x0016D22D File Offset: 0x0016B42D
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

		// Token: 0x17001F9B RID: 8091
		// (get) Token: 0x06005A88 RID: 23176 RVA: 0x0016D244 File Offset: 0x0016B444
		// (set) Token: 0x06005A89 RID: 23177 RVA: 0x0016D261 File Offset: 0x0016B461
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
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

		// Token: 0x17001F9C RID: 8092
		// (get) Token: 0x06005A8A RID: 23178 RVA: 0x0016D278 File Offset: 0x0016B478
		// (set) Token: 0x06005A8B RID: 23179 RVA: 0x0016D295 File Offset: 0x0016B495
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

		// Token: 0x17001F9D RID: 8093
		// (get) Token: 0x06005A8C RID: 23180 RVA: 0x0016D2AC File Offset: 0x0016B4AC
		// (set) Token: 0x06005A8D RID: 23181 RVA: 0x0016D2C9 File Offset: 0x0016B4C9
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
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

		// Token: 0x17001F9E RID: 8094
		// (get) Token: 0x06005A8E RID: 23182 RVA: 0x0016D2E0 File Offset: 0x0016B4E0
		// (set) Token: 0x06005A8F RID: 23183 RVA: 0x0016D2FD File Offset: 0x0016B4FD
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

		// Token: 0x17001F9F RID: 8095
		// (get) Token: 0x06005A90 RID: 23184 RVA: 0x0016D314 File Offset: 0x0016B514
		// (set) Token: 0x06005A91 RID: 23185 RVA: 0x0016D331 File Offset: 0x0016B531
		[XmlAttribute("TenDichvuKcb")]
		[Bindable(true)]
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

		// Token: 0x17001FA0 RID: 8096
		// (get) Token: 0x06005A92 RID: 23186 RVA: 0x0016D344 File Offset: 0x0016B544
		// (set) Token: 0x06005A93 RID: 23187 RVA: 0x0016D361 File Offset: 0x0016B561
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

		// Token: 0x17001FA1 RID: 8097
		// (get) Token: 0x06005A94 RID: 23188 RVA: 0x0016D378 File Offset: 0x0016B578
		// (set) Token: 0x06005A95 RID: 23189 RVA: 0x0016D395 File Offset: 0x0016B595
		[XmlAttribute("IdThanhtoan")]
		[Bindable(true)]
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

		// Token: 0x17001FA2 RID: 8098
		// (get) Token: 0x06005A96 RID: 23190 RVA: 0x0016D3AC File Offset: 0x0016B5AC
		// (set) Token: 0x06005A97 RID: 23191 RVA: 0x0016D3C9 File Offset: 0x0016B5C9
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

		// Token: 0x17001FA3 RID: 8099
		// (get) Token: 0x06005A98 RID: 23192 RVA: 0x0016D3DC File Offset: 0x0016B5DC
		// (set) Token: 0x06005A99 RID: 23193 RVA: 0x0016D3F9 File Offset: 0x0016B5F9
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

		// Token: 0x17001FA4 RID: 8100
		// (get) Token: 0x06005A9A RID: 23194 RVA: 0x0016D410 File Offset: 0x0016B610
		// (set) Token: 0x06005A9B RID: 23195 RVA: 0x0016D42D File Offset: 0x0016B62D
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

		// Token: 0x17001FA5 RID: 8101
		// (get) Token: 0x06005A9C RID: 23196 RVA: 0x0016D444 File Offset: 0x0016B644
		// (set) Token: 0x06005A9D RID: 23197 RVA: 0x0016D461 File Offset: 0x0016B661
		[XmlAttribute("MaPhongStt")]
		[Bindable(true)]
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

		// Token: 0x17001FA6 RID: 8102
		// (get) Token: 0x06005A9E RID: 23198 RVA: 0x0016D474 File Offset: 0x0016B674
		// (set) Token: 0x06005A9F RID: 23199 RVA: 0x0016D491 File Offset: 0x0016B691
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

		// Token: 0x17001FA7 RID: 8103
		// (get) Token: 0x06005AA0 RID: 23200 RVA: 0x0016D4A8 File Offset: 0x0016B6A8
		// (set) Token: 0x06005AA1 RID: 23201 RVA: 0x0016D4C5 File Offset: 0x0016B6C5
		[Bindable(true)]
		[XmlAttribute("MaDoituongkcb")]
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

		// Token: 0x17001FA8 RID: 8104
		// (get) Token: 0x06005AA2 RID: 23202 RVA: 0x0016D4D8 File Offset: 0x0016B6D8
		// (set) Token: 0x06005AA3 RID: 23203 RVA: 0x0016D4F5 File Offset: 0x0016B6F5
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

		// Token: 0x17001FA9 RID: 8105
		// (get) Token: 0x06005AA4 RID: 23204 RVA: 0x0016D50C File Offset: 0x0016B70C
		// (set) Token: 0x06005AA5 RID: 23205 RVA: 0x0016D529 File Offset: 0x0016B729
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongkcb")]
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

		// Token: 0x17001FAA RID: 8106
		// (get) Token: 0x06005AA6 RID: 23206 RVA: 0x0016D540 File Offset: 0x0016B740
		// (set) Token: 0x06005AA7 RID: 23207 RVA: 0x0016D55D File Offset: 0x0016B75D
		[Bindable(true)]
		[XmlAttribute("IdKhoakcb")]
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

		// Token: 0x17001FAB RID: 8107
		// (get) Token: 0x06005AA8 RID: 23208 RVA: 0x0016D574 File Offset: 0x0016B774
		// (set) Token: 0x06005AA9 RID: 23209 RVA: 0x0016D591 File Offset: 0x0016B791
		[XmlAttribute("DachidinhCls")]
		[Bindable(true)]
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

		// Token: 0x17001FAC RID: 8108
		// (get) Token: 0x06005AAA RID: 23210 RVA: 0x0016D5A8 File Offset: 0x0016B7A8
		// (set) Token: 0x06005AAB RID: 23211 RVA: 0x0016D5C5 File Offset: 0x0016B7C5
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

		// Token: 0x06005AAC RID: 23212 RVA: 0x0016D5DC File Offset: 0x0016B7DC
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06005AAD RID: 23213 RVA: 0x0016D5F8 File Offset: 0x0016B7F8
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002D1 RID: 721
		public struct Columns
		{
			// Token: 0x04001292 RID: 4754
			public static string IdKham = "id_kham";

			// Token: 0x04001293 RID: 4755
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04001294 RID: 4756
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04001295 RID: 4757
			public static string DonGia = "don_gia";

			// Token: 0x04001296 RID: 4758
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04001297 RID: 4759
			public static string NgayDangky = "ngay_dangky";

			// Token: 0x04001298 RID: 4760
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x04001299 RID: 4761
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400129A RID: 4762
			public static string PhuThu = "phu_thu";

			// Token: 0x0400129B RID: 4763
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x0400129C RID: 4764
			public static string IdBacsikham = "id_bacsikham";

			// Token: 0x0400129D RID: 4765
			public static string TrangthaiIn = "trangthai_in";

			// Token: 0x0400129E RID: 4766
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400129F RID: 4767
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040012A0 RID: 4768
			public static string TrangThai = "trang_thai";

			// Token: 0x040012A1 RID: 4769
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x040012A2 RID: 4770
			public static string SttKham = "stt_kham";

			// Token: 0x040012A3 RID: 4771
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x040012A4 RID: 4772
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x040012A5 RID: 4773
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x040012A6 RID: 4774
			public static string IdDichvuKcb = "id_dichvu_kcb";

			// Token: 0x040012A7 RID: 4775
			public static string TenDichvuKcb = "ten_dichvu_kcb";

			// Token: 0x040012A8 RID: 4776
			public static string Noitru = "noitru";

			// Token: 0x040012A9 RID: 4777
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040012AA RID: 4778
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x040012AB RID: 4779
			public static string TuTuc = "tu_tuc";

			// Token: 0x040012AC RID: 4780
			public static string KhamNgoaigio = "kham_ngoaigio";

			// Token: 0x040012AD RID: 4781
			public static string MaPhongStt = "ma_phong_stt";

			// Token: 0x040012AE RID: 4782
			public static string LaPhidichvukemtheo = "la_phidichvukemtheo";

			// Token: 0x040012AF RID: 4783
			public static string MaDoituongkcb = "ma_doituongkcb";

			// Token: 0x040012B0 RID: 4784
			public static string IdDoituongkcb = "id_doituongkcb";

			// Token: 0x040012B1 RID: 4785
			public static string IdLoaidoituongkcb = "id_loaidoituongkcb";

			// Token: 0x040012B2 RID: 4786
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x040012B3 RID: 4787
			public static string DachidinhCls = "dachidinh_cls";

			// Token: 0x040012B4 RID: 4788
			public static string DakeDonthuoc = "dake_donthuoc";
		}
	}
}
