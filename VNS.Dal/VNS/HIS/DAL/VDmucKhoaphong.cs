using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200021A RID: 538
	[Serializable]
	public class VDmucKhoaphong : ReadOnlyRecord<VDmucKhoaphong>, IReadOnlyRecord
	{
		// Token: 0x06003F1A RID: 16154 RVA: 0x000F4E3C File Offset: 0x000F303C
		protected static void SetSQLProps()
		{
			VDmucKhoaphong.GetTableSchema();
		}

		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x06003F1B RID: 16155 RVA: 0x000F4E48 File Offset: 0x000F3048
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

		// Token: 0x06003F1C RID: 16156 RVA: 0x000F4E78 File Offset: 0x000F3078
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

		// Token: 0x06003F1D RID: 16157 RVA: 0x000F5820 File Offset: 0x000F3A20
		public static Query CreateQuery()
		{
			return new Query(VDmucKhoaphong.Schema);
		}

		// Token: 0x06003F1E RID: 16158 RVA: 0x000F583C File Offset: 0x000F3A3C
		public VDmucKhoaphong()
		{
			VDmucKhoaphong.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003F1F RID: 16159 RVA: 0x000F585C File Offset: 0x000F3A5C
		public VDmucKhoaphong(bool useDatabaseDefaults)
		{
			VDmucKhoaphong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003F20 RID: 16160 RVA: 0x000F5890 File Offset: 0x000F3A90
		public VDmucKhoaphong(object keyID)
		{
			VDmucKhoaphong.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003F21 RID: 16161 RVA: 0x000F58A9 File Offset: 0x000F3AA9
		public VDmucKhoaphong(string columnName, object columnValue)
		{
			VDmucKhoaphong.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x06003F22 RID: 16162 RVA: 0x000F58C4 File Offset: 0x000F3AC4
		// (set) Token: 0x06003F23 RID: 16163 RVA: 0x000F58E1 File Offset: 0x000F3AE1
		[Bindable(true)]
		[XmlAttribute("Chon")]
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

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x06003F24 RID: 16164 RVA: 0x000F58F8 File Offset: 0x000F3AF8
		// (set) Token: 0x06003F25 RID: 16165 RVA: 0x000F5915 File Offset: 0x000F3B15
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

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x06003F26 RID: 16166 RVA: 0x000F592C File Offset: 0x000F3B2C
		// (set) Token: 0x06003F27 RID: 16167 RVA: 0x000F5949 File Offset: 0x000F3B49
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

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x06003F28 RID: 16168 RVA: 0x000F595C File Offset: 0x000F3B5C
		// (set) Token: 0x06003F29 RID: 16169 RVA: 0x000F5979 File Offset: 0x000F3B79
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

		// Token: 0x170014CA RID: 5322
		// (get) Token: 0x06003F2A RID: 16170 RVA: 0x000F598C File Offset: 0x000F3B8C
		// (set) Token: 0x06003F2B RID: 16171 RVA: 0x000F59A9 File Offset: 0x000F3BA9
		[Bindable(true)]
		[XmlAttribute("MaCha")]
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

		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x06003F2C RID: 16172 RVA: 0x000F59C0 File Offset: 0x000F3BC0
		// (set) Token: 0x06003F2D RID: 16173 RVA: 0x000F59DD File Offset: 0x000F3BDD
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

		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x06003F2E RID: 16174 RVA: 0x000F59F4 File Offset: 0x000F3BF4
		// (set) Token: 0x06003F2F RID: 16175 RVA: 0x000F5A11 File Offset: 0x000F3C11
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

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x06003F30 RID: 16176 RVA: 0x000F5A24 File Offset: 0x000F3C24
		// (set) Token: 0x06003F31 RID: 16177 RVA: 0x000F5A41 File Offset: 0x000F3C41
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

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x06003F32 RID: 16178 RVA: 0x000F5A58 File Offset: 0x000F3C58
		// (set) Token: 0x06003F33 RID: 16179 RVA: 0x000F5A75 File Offset: 0x000F3C75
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

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x06003F34 RID: 16180 RVA: 0x000F5A8C File Offset: 0x000F3C8C
		// (set) Token: 0x06003F35 RID: 16181 RVA: 0x000F5AA9 File Offset: 0x000F3CA9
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

		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x06003F36 RID: 16182 RVA: 0x000F5ABC File Offset: 0x000F3CBC
		// (set) Token: 0x06003F37 RID: 16183 RVA: 0x000F5AD9 File Offset: 0x000F3CD9
		[XmlAttribute("LaKhoacapcuu")]
		[Bindable(true)]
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

		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x06003F38 RID: 16184 RVA: 0x000F5AF0 File Offset: 0x000F3CF0
		// (set) Token: 0x06003F39 RID: 16185 RVA: 0x000F5B0D File Offset: 0x000F3D0D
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

		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x06003F3A RID: 16186 RVA: 0x000F5B20 File Offset: 0x000F3D20
		// (set) Token: 0x06003F3B RID: 16187 RVA: 0x000F5B3D File Offset: 0x000F3D3D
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

		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x06003F3C RID: 16188 RVA: 0x000F5B54 File Offset: 0x000F3D54
		// (set) Token: 0x06003F3D RID: 16189 RVA: 0x000F5B71 File Offset: 0x000F3D71
		[Bindable(true)]
		[XmlAttribute("MaDonvitinh")]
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

		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x06003F3E RID: 16190 RVA: 0x000F5B84 File Offset: 0x000F3D84
		// (set) Token: 0x06003F3F RID: 16191 RVA: 0x000F5BA1 File Offset: 0x000F3DA1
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

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x06003F40 RID: 16192 RVA: 0x000F5BB4 File Offset: 0x000F3DB4
		// (set) Token: 0x06003F41 RID: 16193 RVA: 0x000F5BD1 File Offset: 0x000F3DD1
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

		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x06003F42 RID: 16194 RVA: 0x000F5BE8 File Offset: 0x000F3DE8
		// (set) Token: 0x06003F43 RID: 16195 RVA: 0x000F5C05 File Offset: 0x000F3E05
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

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x06003F44 RID: 16196 RVA: 0x000F5C18 File Offset: 0x000F3E18
		// (set) Token: 0x06003F45 RID: 16197 RVA: 0x000F5C35 File Offset: 0x000F3E35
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

		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x06003F46 RID: 16198 RVA: 0x000F5C4C File Offset: 0x000F3E4C
		// (set) Token: 0x06003F47 RID: 16199 RVA: 0x000F5C69 File Offset: 0x000F3E69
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

		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x06003F48 RID: 16200 RVA: 0x000F5C7C File Offset: 0x000F3E7C
		// (set) Token: 0x06003F49 RID: 16201 RVA: 0x000F5C99 File Offset: 0x000F3E99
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

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x06003F4A RID: 16202 RVA: 0x000F5CAC File Offset: 0x000F3EAC
		// (set) Token: 0x06003F4B RID: 16203 RVA: 0x000F5CC9 File Offset: 0x000F3EC9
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

		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x06003F4C RID: 16204 RVA: 0x000F5CDC File Offset: 0x000F3EDC
		// (set) Token: 0x06003F4D RID: 16205 RVA: 0x000F5CF9 File Offset: 0x000F3EF9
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

		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x06003F4E RID: 16206 RVA: 0x000F5D0C File Offset: 0x000F3F0C
		// (set) Token: 0x06003F4F RID: 16207 RVA: 0x000F5D29 File Offset: 0x000F3F29
		[Bindable(true)]
		[XmlAttribute("TenLoaikhoaphong")]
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

		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x06003F50 RID: 16208 RVA: 0x000F5D3C File Offset: 0x000F3F3C
		// (set) Token: 0x06003F51 RID: 16209 RVA: 0x000F5D59 File Offset: 0x000F3F59
		[Bindable(true)]
		[XmlAttribute("TenKieukhoaphong")]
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

		// Token: 0x06003F52 RID: 16210 RVA: 0x000F5D6C File Offset: 0x000F3F6C
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06003F53 RID: 16211 RVA: 0x000F5D88 File Offset: 0x000F3F88
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x0200021B RID: 539
		public struct Columns
		{
			// Token: 0x04000B98 RID: 2968
			public static string Chon = "chon";

			// Token: 0x04000B99 RID: 2969
			public static string IdKhoaphong = "id_khoaphong";

			// Token: 0x04000B9A RID: 2970
			public static string MaKhoaphong = "ma_khoaphong";

			// Token: 0x04000B9B RID: 2971
			public static string TenKhoaphong = "ten_khoaphong";

			// Token: 0x04000B9C RID: 2972
			public static string MaCha = "ma_cha";

			// Token: 0x04000B9D RID: 2973
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000B9E RID: 2974
			public static string MotaThem = "mota_them";

			// Token: 0x04000B9F RID: 2975
			public static string DonGia = "don_gia";

			// Token: 0x04000BA0 RID: 2976
			public static string TamUng = "tam_ung";

			// Token: 0x04000BA1 RID: 2977
			public static string NoitruNgoaitru = "noitru_ngoaitru";

			// Token: 0x04000BA2 RID: 2978
			public static string LaKhoacapcuu = "la_khoacapcuu";

			// Token: 0x04000BA3 RID: 2979
			public static string KieuKhoaphong = "kieu_khoaphong";

			// Token: 0x04000BA4 RID: 2980
			public static string PhongChucnang = "phong_chucnang";

			// Token: 0x04000BA5 RID: 2981
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04000BA6 RID: 2982
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000BA7 RID: 2983
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000BA8 RID: 2984
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000BA9 RID: 2985
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000BAA RID: 2986
			public static string ChiDan = "chi_dan";

			// Token: 0x04000BAB RID: 2987
			public static string MaPhongStt = "ma_phong_stt";

			// Token: 0x04000BAC RID: 2988
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x04000BAD RID: 2989
			public static string TenKhoaphongCaptren = "ten_khoaphong_captren";

			// Token: 0x04000BAE RID: 2990
			public static string TenLoaikhoaphong = "ten_loaikhoaphong";

			// Token: 0x04000BAF RID: 2991
			public static string TenKieukhoaphong = "ten_kieukhoaphong";
		}
	}
}
