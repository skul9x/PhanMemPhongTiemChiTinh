using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002CA RID: 714
	[Serializable]
	public class VQheDoituongDichvucl : ReadOnlyRecord<VQheDoituongDichvucl>, IReadOnlyRecord
	{
		// Token: 0x060059FA RID: 23034 RVA: 0x0016A570 File Offset: 0x00168770
		protected static void SetSQLProps()
		{
			VQheDoituongDichvucl.GetTableSchema();
		}

		// Token: 0x17001F61 RID: 8033
		// (get) Token: 0x060059FB RID: 23035 RVA: 0x0016A57C File Offset: 0x0016877C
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

		// Token: 0x060059FC RID: 23036 RVA: 0x0016A5AC File Offset: 0x001687AC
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
				tableColumn18.ColumnName = "tyle_tt";
				tableColumn18.DataType = DbType.Decimal;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ten_doituong_kcb";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 100;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = false;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "stt_hthi";
				tableColumn20.DataType = DbType.Int16;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = false;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				RecordBase<VQheDoituongDichvucl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_qhe_doituong_dichvucls", table);
			}
		}

		// Token: 0x060059FD RID: 23037 RVA: 0x0016ADBC File Offset: 0x00168FBC
		public static Query CreateQuery()
		{
			return new Query(VQheDoituongDichvucl.Schema);
		}

		// Token: 0x060059FE RID: 23038 RVA: 0x0016ADD8 File Offset: 0x00168FD8
		public VQheDoituongDichvucl()
		{
			VQheDoituongDichvucl.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x060059FF RID: 23039 RVA: 0x0016ADF8 File Offset: 0x00168FF8
		public VQheDoituongDichvucl(bool useDatabaseDefaults)
		{
			VQheDoituongDichvucl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005A00 RID: 23040 RVA: 0x0016AE2C File Offset: 0x0016902C
		public VQheDoituongDichvucl(object keyID)
		{
			VQheDoituongDichvucl.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005A01 RID: 23041 RVA: 0x0016AE45 File Offset: 0x00169045
		public VQheDoituongDichvucl(string columnName, object columnValue)
		{
			VQheDoituongDichvucl.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001F62 RID: 8034
		// (get) Token: 0x06005A02 RID: 23042 RVA: 0x0016AE60 File Offset: 0x00169060
		// (set) Token: 0x06005A03 RID: 23043 RVA: 0x0016AE7D File Offset: 0x0016907D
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

		// Token: 0x17001F63 RID: 8035
		// (get) Token: 0x06005A04 RID: 23044 RVA: 0x0016AE94 File Offset: 0x00169094
		// (set) Token: 0x06005A05 RID: 23045 RVA: 0x0016AEB1 File Offset: 0x001690B1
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

		// Token: 0x17001F64 RID: 8036
		// (get) Token: 0x06005A06 RID: 23046 RVA: 0x0016AEC8 File Offset: 0x001690C8
		// (set) Token: 0x06005A07 RID: 23047 RVA: 0x0016AEE5 File Offset: 0x001690E5
		[Bindable(true)]
		[XmlAttribute("IdDichvu")]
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

		// Token: 0x17001F65 RID: 8037
		// (get) Token: 0x06005A08 RID: 23048 RVA: 0x0016AEFC File Offset: 0x001690FC
		// (set) Token: 0x06005A09 RID: 23049 RVA: 0x0016AF19 File Offset: 0x00169119
		[XmlAttribute("IdChitietdichvu")]
		[Bindable(true)]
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

		// Token: 0x17001F66 RID: 8038
		// (get) Token: 0x06005A0A RID: 23050 RVA: 0x0016AF30 File Offset: 0x00169130
		// (set) Token: 0x06005A0B RID: 23051 RVA: 0x0016AF4D File Offset: 0x0016914D
		[XmlAttribute("TyleGiam")]
		[Bindable(true)]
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

		// Token: 0x17001F67 RID: 8039
		// (get) Token: 0x06005A0C RID: 23052 RVA: 0x0016AF64 File Offset: 0x00169164
		// (set) Token: 0x06005A0D RID: 23053 RVA: 0x0016AF81 File Offset: 0x00169181
		[Bindable(true)]
		[XmlAttribute("KieuGiamgia")]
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

		// Token: 0x17001F68 RID: 8040
		// (get) Token: 0x06005A0E RID: 23054 RVA: 0x0016AF98 File Offset: 0x00169198
		// (set) Token: 0x06005A0F RID: 23055 RVA: 0x0016AFB5 File Offset: 0x001691B5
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

		// Token: 0x17001F69 RID: 8041
		// (get) Token: 0x06005A10 RID: 23056 RVA: 0x0016AFC8 File Offset: 0x001691C8
		// (set) Token: 0x06005A11 RID: 23057 RVA: 0x0016AFE5 File Offset: 0x001691E5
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

		// Token: 0x17001F6A RID: 8042
		// (get) Token: 0x06005A12 RID: 23058 RVA: 0x0016AFFC File Offset: 0x001691FC
		// (set) Token: 0x06005A13 RID: 23059 RVA: 0x0016B019 File Offset: 0x00169219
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

		// Token: 0x17001F6B RID: 8043
		// (get) Token: 0x06005A14 RID: 23060 RVA: 0x0016B030 File Offset: 0x00169230
		// (set) Token: 0x06005A15 RID: 23061 RVA: 0x0016B04D File Offset: 0x0016924D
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

		// Token: 0x17001F6C RID: 8044
		// (get) Token: 0x06005A16 RID: 23062 RVA: 0x0016B064 File Offset: 0x00169264
		// (set) Token: 0x06005A17 RID: 23063 RVA: 0x0016B081 File Offset: 0x00169281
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

		// Token: 0x17001F6D RID: 8045
		// (get) Token: 0x06005A18 RID: 23064 RVA: 0x0016B098 File Offset: 0x00169298
		// (set) Token: 0x06005A19 RID: 23065 RVA: 0x0016B0B5 File Offset: 0x001692B5
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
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

		// Token: 0x17001F6E RID: 8046
		// (get) Token: 0x06005A1A RID: 23066 RVA: 0x0016B0C8 File Offset: 0x001692C8
		// (set) Token: 0x06005A1B RID: 23067 RVA: 0x0016B0E5 File Offset: 0x001692E5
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

		// Token: 0x17001F6F RID: 8047
		// (get) Token: 0x06005A1C RID: 23068 RVA: 0x0016B0FC File Offset: 0x001692FC
		// (set) Token: 0x06005A1D RID: 23069 RVA: 0x0016B119 File Offset: 0x00169319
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

		// Token: 0x17001F70 RID: 8048
		// (get) Token: 0x06005A1E RID: 23070 RVA: 0x0016B12C File Offset: 0x0016932C
		// (set) Token: 0x06005A1F RID: 23071 RVA: 0x0016B149 File Offset: 0x00169349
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

		// Token: 0x17001F71 RID: 8049
		// (get) Token: 0x06005A20 RID: 23072 RVA: 0x0016B160 File Offset: 0x00169360
		// (set) Token: 0x06005A21 RID: 23073 RVA: 0x0016B17D File Offset: 0x0016937D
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

		// Token: 0x17001F72 RID: 8050
		// (get) Token: 0x06005A22 RID: 23074 RVA: 0x0016B190 File Offset: 0x00169390
		// (set) Token: 0x06005A23 RID: 23075 RVA: 0x0016B1AD File Offset: 0x001693AD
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

		// Token: 0x17001F73 RID: 8051
		// (get) Token: 0x06005A24 RID: 23076 RVA: 0x0016B1C0 File Offset: 0x001693C0
		// (set) Token: 0x06005A25 RID: 23077 RVA: 0x0016B1DD File Offset: 0x001693DD
		[Bindable(true)]
		[XmlAttribute("TyleTt")]
		public decimal? TyleTt
		{
			get
			{
				return this.GetColumnValue<decimal?>("tyle_tt");
			}
			set
			{
				base.SetColumnValue("tyle_tt", value);
			}
		}

		// Token: 0x17001F74 RID: 8052
		// (get) Token: 0x06005A26 RID: 23078 RVA: 0x0016B1F4 File Offset: 0x001693F4
		// (set) Token: 0x06005A27 RID: 23079 RVA: 0x0016B211 File Offset: 0x00169411
		[Bindable(true)]
		[XmlAttribute("TenDoituongKcb")]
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

		// Token: 0x17001F75 RID: 8053
		// (get) Token: 0x06005A28 RID: 23080 RVA: 0x0016B224 File Offset: 0x00169424
		// (set) Token: 0x06005A29 RID: 23081 RVA: 0x0016B241 File Offset: 0x00169441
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

		// Token: 0x06005A2A RID: 23082 RVA: 0x0016B258 File Offset: 0x00169458
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06005A2B RID: 23083 RVA: 0x0016B274 File Offset: 0x00169474
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002CB RID: 715
		public struct Columns
		{
			// Token: 0x0400126C RID: 4716
			public static string IdQuanhe = "id_quanhe";

			// Token: 0x0400126D RID: 4717
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400126E RID: 4718
			public static string IdDichvu = "id_dichvu";

			// Token: 0x0400126F RID: 4719
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04001270 RID: 4720
			public static string TyleGiam = "tyle_giam";

			// Token: 0x04001271 RID: 4721
			public static string KieuGiamgia = "kieu_giamgia";

			// Token: 0x04001272 RID: 4722
			public static string MotaThem = "mota_them";

			// Token: 0x04001273 RID: 4723
			public static string DonGia = "don_gia";

			// Token: 0x04001274 RID: 4724
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04001275 RID: 4725
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04001276 RID: 4726
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04001277 RID: 4727
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04001278 RID: 4728
			public static string NgayTao = "ngay_tao";

			// Token: 0x04001279 RID: 4729
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400127A RID: 4730
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400127B RID: 4731
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400127C RID: 4732
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x0400127D RID: 4733
			public static string TyleTt = "tyle_tt";

			// Token: 0x0400127E RID: 4734
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x0400127F RID: 4735
			public static string SttHthi = "stt_hthi";
		}
	}
}
