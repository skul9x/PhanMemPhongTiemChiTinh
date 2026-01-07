using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000143 RID: 323
	[Serializable]
	public class KskKhachhangDangky : ActiveRecord<KskKhachhangDangky>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002B46 RID: 11078 RVA: 0x000A4BF0 File Offset: 0x000A2DF0
		public KskKhachhangDangky()
		{
			KskKhachhangDangky.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x000A4C0F File Offset: 0x000A2E0F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x000A4C1C File Offset: 0x000A2E1C
		public KskKhachhangDangky(bool useDatabaseDefaults)
		{
			KskKhachhangDangky.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x000A4C4E File Offset: 0x000A2E4E
		public KskKhachhangDangky(object keyID)
		{
			KskKhachhangDangky.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x000A4C6E File Offset: 0x000A2E6E
		public KskKhachhangDangky(string columnName, object columnValue)
		{
			KskKhachhangDangky.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x000A4C8F File Offset: 0x000A2E8F
		protected static void SetSQLProps()
		{
			KskKhachhangDangky.GetTableSchema();
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x000A4C98 File Offset: 0x000A2E98
		public static Query CreateQuery()
		{
			return new Query(KskKhachhangDangky.Schema);
		}

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x06002B4D RID: 11085 RVA: 0x000A4CB4 File Offset: 0x000A2EB4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KskKhachhangDangky>.BaseSchema == null)
				{
					KskKhachhangDangky.SetSQLProps();
				}
				return RecordBase<KskKhachhangDangky>.BaseSchema;
			}
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x000A4CE0 File Offset: 0x000A2EE0
		private static void GetTableSchema()
		{
			if (!RecordBase<KskKhachhangDangky>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("ksk_khachhang_dangky", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "MaDangKy";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 50;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "IdKhachHang";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "SoLo";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "NgayDangKy";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "NguoiDangKy";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "SoHopDong";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "SoLuongMau";
				tableColumn7.DataType = DbType.Int32;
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
				tableColumn8.ColumnName = "TrangThai";
				tableColumn8.DataType = DbType.Byte;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((0))";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "NgayThanhToan";
				tableColumn9.DataType = DbType.DateTime;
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
				tableColumn10.ColumnName = "TongTien";
				tableColumn10.DataType = DbType.Decimal;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "TongGiamGia";
				tableColumn11.DataType = DbType.Decimal;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "SoTienTamUng";
				tableColumn12.DataType = DbType.Decimal;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "SoTienConLai";
				tableColumn13.DataType = DbType.Decimal;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "NguoiTiepDon";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 50;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "NgayHenTraKQ";
				tableColumn15.DataType = DbType.DateTime;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "NgayKetThucHD";
				tableColumn16.DataType = DbType.DateTime;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "Locked";
				tableColumn17.DataType = DbType.Byte;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "((0))";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "NguoiTao";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 50;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "NgayTao";
				tableColumn19.DataType = DbType.DateTime;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "NguoiSua";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 50;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "NgaySua";
				tableColumn21.DataType = DbType.DateTime;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				RecordBase<KskKhachhangDangky>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("ksk_khachhang_dangky", table);
			}
		}

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x06002B4F RID: 11087 RVA: 0x000A5768 File Offset: 0x000A3968
		// (set) Token: 0x06002B50 RID: 11088 RVA: 0x000A5785 File Offset: 0x000A3985
		[Bindable(true)]
		[XmlAttribute("MaDangKy")]
		public string MaDangKy
		{
			get
			{
				return base.GetColumnValue<string>(KskKhachhangDangky.Columns.MaDangKy);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.MaDangKy, value);
			}
		}

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x06002B51 RID: 11089 RVA: 0x000A5798 File Offset: 0x000A3998
		// (set) Token: 0x06002B52 RID: 11090 RVA: 0x000A57B5 File Offset: 0x000A39B5
		[Bindable(true)]
		[XmlAttribute("IdKhachHang")]
		public long IdKhachHang
		{
			get
			{
				return base.GetColumnValue<long>(KskKhachhangDangky.Columns.IdKhachHang);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.IdKhachHang, value);
			}
		}

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x06002B53 RID: 11091 RVA: 0x000A57CC File Offset: 0x000A39CC
		// (set) Token: 0x06002B54 RID: 11092 RVA: 0x000A57E9 File Offset: 0x000A39E9
		[Bindable(true)]
		[XmlAttribute("SoLo")]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(KskKhachhangDangky.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.SoLo, value);
			}
		}

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x06002B55 RID: 11093 RVA: 0x000A57FC File Offset: 0x000A39FC
		// (set) Token: 0x06002B56 RID: 11094 RVA: 0x000A5819 File Offset: 0x000A3A19
		[Bindable(true)]
		[XmlAttribute("NgayDangKy")]
		public string NgayDangKy
		{
			get
			{
				return base.GetColumnValue<string>(KskKhachhangDangky.Columns.NgayDangKy);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.NgayDangKy, value);
			}
		}

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x06002B57 RID: 11095 RVA: 0x000A582C File Offset: 0x000A3A2C
		// (set) Token: 0x06002B58 RID: 11096 RVA: 0x000A5849 File Offset: 0x000A3A49
		[Bindable(true)]
		[XmlAttribute("NguoiDangKy")]
		public string NguoiDangKy
		{
			get
			{
				return base.GetColumnValue<string>(KskKhachhangDangky.Columns.NguoiDangKy);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.NguoiDangKy, value);
			}
		}

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06002B59 RID: 11097 RVA: 0x000A585C File Offset: 0x000A3A5C
		// (set) Token: 0x06002B5A RID: 11098 RVA: 0x000A5879 File Offset: 0x000A3A79
		[XmlAttribute("SoHopDong")]
		[Bindable(true)]
		public string SoHopDong
		{
			get
			{
				return base.GetColumnValue<string>(KskKhachhangDangky.Columns.SoHopDong);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.SoHopDong, value);
			}
		}

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x06002B5B RID: 11099 RVA: 0x000A588C File Offset: 0x000A3A8C
		// (set) Token: 0x06002B5C RID: 11100 RVA: 0x000A58A9 File Offset: 0x000A3AA9
		[XmlAttribute("SoLuongMau")]
		[Bindable(true)]
		public int? SoLuongMau
		{
			get
			{
				return base.GetColumnValue<int?>(KskKhachhangDangky.Columns.SoLuongMau);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.SoLuongMau, value);
			}
		}

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06002B5D RID: 11101 RVA: 0x000A58C0 File Offset: 0x000A3AC0
		// (set) Token: 0x06002B5E RID: 11102 RVA: 0x000A58DD File Offset: 0x000A3ADD
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(KskKhachhangDangky.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.TrangThai, value);
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06002B5F RID: 11103 RVA: 0x000A58F4 File Offset: 0x000A3AF4
		// (set) Token: 0x06002B60 RID: 11104 RVA: 0x000A5911 File Offset: 0x000A3B11
		[Bindable(true)]
		[XmlAttribute("NgayThanhToan")]
		public DateTime? NgayThanhToan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskKhachhangDangky.Columns.NgayThanhToan);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.NgayThanhToan, value);
			}
		}

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x06002B61 RID: 11105 RVA: 0x000A5928 File Offset: 0x000A3B28
		// (set) Token: 0x06002B62 RID: 11106 RVA: 0x000A5945 File Offset: 0x000A3B45
		[Bindable(true)]
		[XmlAttribute("TongTien")]
		public decimal? TongTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(KskKhachhangDangky.Columns.TongTien);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.TongTien, value);
			}
		}

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x06002B63 RID: 11107 RVA: 0x000A595C File Offset: 0x000A3B5C
		// (set) Token: 0x06002B64 RID: 11108 RVA: 0x000A5979 File Offset: 0x000A3B79
		[Bindable(true)]
		[XmlAttribute("TongGiamGia")]
		public decimal? TongGiamGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(KskKhachhangDangky.Columns.TongGiamGia);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.TongGiamGia, value);
			}
		}

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x06002B65 RID: 11109 RVA: 0x000A5990 File Offset: 0x000A3B90
		// (set) Token: 0x06002B66 RID: 11110 RVA: 0x000A59AD File Offset: 0x000A3BAD
		[XmlAttribute("SoTienTamUng")]
		[Bindable(true)]
		public decimal? SoTienTamUng
		{
			get
			{
				return base.GetColumnValue<decimal?>(KskKhachhangDangky.Columns.SoTienTamUng);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.SoTienTamUng, value);
			}
		}

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x06002B67 RID: 11111 RVA: 0x000A59C4 File Offset: 0x000A3BC4
		// (set) Token: 0x06002B68 RID: 11112 RVA: 0x000A59E1 File Offset: 0x000A3BE1
		[Bindable(true)]
		[XmlAttribute("SoTienConLai")]
		public decimal? SoTienConLai
		{
			get
			{
				return base.GetColumnValue<decimal?>(KskKhachhangDangky.Columns.SoTienConLai);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.SoTienConLai, value);
			}
		}

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06002B69 RID: 11113 RVA: 0x000A59F8 File Offset: 0x000A3BF8
		// (set) Token: 0x06002B6A RID: 11114 RVA: 0x000A5A15 File Offset: 0x000A3C15
		[XmlAttribute("NguoiTiepDon")]
		[Bindable(true)]
		public string NguoiTiepDon
		{
			get
			{
				return base.GetColumnValue<string>(KskKhachhangDangky.Columns.NguoiTiepDon);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.NguoiTiepDon, value);
			}
		}

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x06002B6B RID: 11115 RVA: 0x000A5A28 File Offset: 0x000A3C28
		// (set) Token: 0x06002B6C RID: 11116 RVA: 0x000A5A45 File Offset: 0x000A3C45
		[Bindable(true)]
		[XmlAttribute("NgayHenTraKQ")]
		public DateTime? NgayHenTraKQ
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskKhachhangDangky.Columns.NgayHenTraKQ);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.NgayHenTraKQ, value);
			}
		}

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x06002B6D RID: 11117 RVA: 0x000A5A5C File Offset: 0x000A3C5C
		// (set) Token: 0x06002B6E RID: 11118 RVA: 0x000A5A79 File Offset: 0x000A3C79
		[XmlAttribute("NgayKetThucHD")]
		[Bindable(true)]
		public DateTime? NgayKetThucHD
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskKhachhangDangky.Columns.NgayKetThucHD);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.NgayKetThucHD, value);
			}
		}

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x06002B6F RID: 11119 RVA: 0x000A5A90 File Offset: 0x000A3C90
		// (set) Token: 0x06002B70 RID: 11120 RVA: 0x000A5AAD File Offset: 0x000A3CAD
		[Bindable(true)]
		[XmlAttribute("Locked")]
		public byte? Locked
		{
			get
			{
				return base.GetColumnValue<byte?>(KskKhachhangDangky.Columns.Locked);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.Locked, value);
			}
		}

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x06002B71 RID: 11121 RVA: 0x000A5AC4 File Offset: 0x000A3CC4
		// (set) Token: 0x06002B72 RID: 11122 RVA: 0x000A5AE1 File Offset: 0x000A3CE1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KskKhachhangDangky.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x06002B73 RID: 11123 RVA: 0x000A5AF4 File Offset: 0x000A3CF4
		// (set) Token: 0x06002B74 RID: 11124 RVA: 0x000A5B11 File Offset: 0x000A3D11
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskKhachhangDangky.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.NgayTao, value);
			}
		}

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x06002B75 RID: 11125 RVA: 0x000A5B28 File Offset: 0x000A3D28
		// (set) Token: 0x06002B76 RID: 11126 RVA: 0x000A5B45 File Offset: 0x000A3D45
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KskKhachhangDangky.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x06002B77 RID: 11127 RVA: 0x000A5B58 File Offset: 0x000A3D58
		// (set) Token: 0x06002B78 RID: 11128 RVA: 0x000A5B75 File Offset: 0x000A3D75
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskKhachhangDangky.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KskKhachhangDangky.Columns.NgaySua, value);
			}
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x000A5B8C File Offset: 0x000A3D8C
		public static void Insert(string varMaDangKy, long varIdKhachHang, string varSoLo, string varNgayDangKy, string varNguoiDangKy, string varSoHopDong, int? varSoLuongMau, byte? varTrangThai, DateTime? varNgayThanhToan, decimal? varTongTien, decimal? varTongGiamGia, decimal? varSoTienTamUng, decimal? varSoTienConLai, string varNguoiTiepDon, DateTime? varNgayHenTraKQ, DateTime? varNgayKetThucHD, byte? varLocked, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KskKhachhangDangky kskKhachhangDangky = new KskKhachhangDangky();
			kskKhachhangDangky.MaDangKy = varMaDangKy;
			kskKhachhangDangky.IdKhachHang = varIdKhachHang;
			kskKhachhangDangky.SoLo = varSoLo;
			kskKhachhangDangky.NgayDangKy = varNgayDangKy;
			kskKhachhangDangky.NguoiDangKy = varNguoiDangKy;
			kskKhachhangDangky.SoHopDong = varSoHopDong;
			kskKhachhangDangky.SoLuongMau = varSoLuongMau;
			kskKhachhangDangky.TrangThai = varTrangThai;
			kskKhachhangDangky.NgayThanhToan = varNgayThanhToan;
			kskKhachhangDangky.TongTien = varTongTien;
			kskKhachhangDangky.TongGiamGia = varTongGiamGia;
			kskKhachhangDangky.SoTienTamUng = varSoTienTamUng;
			kskKhachhangDangky.SoTienConLai = varSoTienConLai;
			kskKhachhangDangky.NguoiTiepDon = varNguoiTiepDon;
			kskKhachhangDangky.NgayHenTraKQ = varNgayHenTraKQ;
			kskKhachhangDangky.NgayKetThucHD = varNgayKetThucHD;
			kskKhachhangDangky.Locked = varLocked;
			kskKhachhangDangky.NguoiTao = varNguoiTao;
			kskKhachhangDangky.NgayTao = varNgayTao;
			kskKhachhangDangky.NguoiSua = varNguoiSua;
			kskKhachhangDangky.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				kskKhachhangDangky.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskKhachhangDangky.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x000A5C98 File Offset: 0x000A3E98
		public static void Update(string varMaDangKy, long varIdKhachHang, string varSoLo, string varNgayDangKy, string varNguoiDangKy, string varSoHopDong, int? varSoLuongMau, byte? varTrangThai, DateTime? varNgayThanhToan, decimal? varTongTien, decimal? varTongGiamGia, decimal? varSoTienTamUng, decimal? varSoTienConLai, string varNguoiTiepDon, DateTime? varNgayHenTraKQ, DateTime? varNgayKetThucHD, byte? varLocked, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KskKhachhangDangky kskKhachhangDangky = new KskKhachhangDangky();
			kskKhachhangDangky.MaDangKy = varMaDangKy;
			kskKhachhangDangky.IdKhachHang = varIdKhachHang;
			kskKhachhangDangky.SoLo = varSoLo;
			kskKhachhangDangky.NgayDangKy = varNgayDangKy;
			kskKhachhangDangky.NguoiDangKy = varNguoiDangKy;
			kskKhachhangDangky.SoHopDong = varSoHopDong;
			kskKhachhangDangky.SoLuongMau = varSoLuongMau;
			kskKhachhangDangky.TrangThai = varTrangThai;
			kskKhachhangDangky.NgayThanhToan = varNgayThanhToan;
			kskKhachhangDangky.TongTien = varTongTien;
			kskKhachhangDangky.TongGiamGia = varTongGiamGia;
			kskKhachhangDangky.SoTienTamUng = varSoTienTamUng;
			kskKhachhangDangky.SoTienConLai = varSoTienConLai;
			kskKhachhangDangky.NguoiTiepDon = varNguoiTiepDon;
			kskKhachhangDangky.NgayHenTraKQ = varNgayHenTraKQ;
			kskKhachhangDangky.NgayKetThucHD = varNgayKetThucHD;
			kskKhachhangDangky.Locked = varLocked;
			kskKhachhangDangky.NguoiTao = varNguoiTao;
			kskKhachhangDangky.NgayTao = varNgayTao;
			kskKhachhangDangky.NguoiSua = varNguoiSua;
			kskKhachhangDangky.NgaySua = varNgaySua;
			kskKhachhangDangky.IsNew = false;
			if (HttpContext.Current != null)
			{
				kskKhachhangDangky.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskKhachhangDangky.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x06002B7B RID: 11131 RVA: 0x000A5DAC File Offset: 0x000A3FAC
		public static TableSchema.TableColumn MaDangKyColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[0];
			}
		}

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x06002B7C RID: 11132 RVA: 0x000A5DD0 File Offset: 0x000A3FD0
		public static TableSchema.TableColumn IdKhachHangColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[1];
			}
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x06002B7D RID: 11133 RVA: 0x000A5DF4 File Offset: 0x000A3FF4
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[2];
			}
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x06002B7E RID: 11134 RVA: 0x000A5E18 File Offset: 0x000A4018
		public static TableSchema.TableColumn NgayDangKyColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[3];
			}
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x06002B7F RID: 11135 RVA: 0x000A5E3C File Offset: 0x000A403C
		public static TableSchema.TableColumn NguoiDangKyColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[4];
			}
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x06002B80 RID: 11136 RVA: 0x000A5E60 File Offset: 0x000A4060
		public static TableSchema.TableColumn SoHopDongColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[5];
			}
		}

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x06002B81 RID: 11137 RVA: 0x000A5E84 File Offset: 0x000A4084
		public static TableSchema.TableColumn SoLuongMauColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[6];
			}
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x06002B82 RID: 11138 RVA: 0x000A5EA8 File Offset: 0x000A40A8
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[7];
			}
		}

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x06002B83 RID: 11139 RVA: 0x000A5ECC File Offset: 0x000A40CC
		public static TableSchema.TableColumn NgayThanhToanColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[8];
			}
		}

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x06002B84 RID: 11140 RVA: 0x000A5EF0 File Offset: 0x000A40F0
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[9];
			}
		}

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x06002B85 RID: 11141 RVA: 0x000A5F14 File Offset: 0x000A4114
		public static TableSchema.TableColumn TongGiamGiaColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[10];
			}
		}

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x06002B86 RID: 11142 RVA: 0x000A5F38 File Offset: 0x000A4138
		public static TableSchema.TableColumn SoTienTamUngColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[11];
			}
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x06002B87 RID: 11143 RVA: 0x000A5F5C File Offset: 0x000A415C
		public static TableSchema.TableColumn SoTienConLaiColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[12];
			}
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x06002B88 RID: 11144 RVA: 0x000A5F80 File Offset: 0x000A4180
		public static TableSchema.TableColumn NguoiTiepDonColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[13];
			}
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x06002B89 RID: 11145 RVA: 0x000A5FA4 File Offset: 0x000A41A4
		public static TableSchema.TableColumn NgayHenTraKQColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[14];
			}
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x06002B8A RID: 11146 RVA: 0x000A5FC8 File Offset: 0x000A41C8
		public static TableSchema.TableColumn NgayKetThucHDColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[15];
			}
		}

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x06002B8B RID: 11147 RVA: 0x000A5FEC File Offset: 0x000A41EC
		public static TableSchema.TableColumn LockedColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[16];
			}
		}

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x06002B8C RID: 11148 RVA: 0x000A6010 File Offset: 0x000A4210
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[17];
			}
		}

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x06002B8D RID: 11149 RVA: 0x000A6034 File Offset: 0x000A4234
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[18];
			}
		}

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x06002B8E RID: 11150 RVA: 0x000A6058 File Offset: 0x000A4258
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[19];
			}
		}

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x06002B8F RID: 11151 RVA: 0x000A607C File Offset: 0x000A427C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KskKhachhangDangky.Schema.Columns[20];
			}
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x000A60A0 File Offset: 0x000A42A0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002B91 RID: 11153 RVA: 0x000A60B8 File Offset: 0x000A42B8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x000A60D0 File Offset: 0x000A42D0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002B93 RID: 11155 RVA: 0x000A60D8 File Offset: 0x000A42D8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B94 RID: 11156 RVA: 0x000A60E1 File Offset: 0x000A42E1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x000A60EA File Offset: 0x000A42EA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x000A60F4 File Offset: 0x000A42F4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x000A610C File Offset: 0x000A430C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x000A6124 File Offset: 0x000A4324
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x000A613C File Offset: 0x000A433C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x000A6154 File Offset: 0x000A4354
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x000A616C File Offset: 0x000A436C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x000A6183 File Offset: 0x000A4383
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x000A618B File Offset: 0x000A438B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002B9E RID: 11166 RVA: 0x000A6193 File Offset: 0x000A4393
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x000A619C File Offset: 0x000A439C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x000A61B4 File Offset: 0x000A43B4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x000A61CC File Offset: 0x000A43CC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x000A61E4 File Offset: 0x000A43E4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x000A61FB File Offset: 0x000A43FB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002BA4 RID: 11172 RVA: 0x000A6208 File Offset: 0x000A4408
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x000A6220 File Offset: 0x000A4420
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002BA6 RID: 11174 RVA: 0x000A6238 File Offset: 0x000A4438
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002BA7 RID: 11175 RVA: 0x000A6250 File Offset: 0x000A4450
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x000A6268 File Offset: 0x000A4468
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x000A6280 File Offset: 0x000A4480
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x000A628C File Offset: 0x000A448C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x000A62A3 File Offset: 0x000A44A3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x000A62AC File Offset: 0x000A44AC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x000A62B8 File Offset: 0x000A44B8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x000A62CF File Offset: 0x000A44CF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x000A62D7 File Offset: 0x000A44D7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x000A62DF File Offset: 0x000A44DF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x000A62E8 File Offset: 0x000A44E8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x000A62FF File Offset: 0x000A44FF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x000A6308 File Offset: 0x000A4508
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x000A631F File Offset: 0x000A451F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x000A6328 File Offset: 0x000A4528
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x000A6340 File Offset: 0x000A4540
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x000A6358 File Offset: 0x000A4558
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000144 RID: 324
		public struct Columns
		{
			// Token: 0x04000937 RID: 2359
			public static string MaDangKy = "MaDangKy";

			// Token: 0x04000938 RID: 2360
			public static string IdKhachHang = "IdKhachHang";

			// Token: 0x04000939 RID: 2361
			public static string SoLo = "SoLo";

			// Token: 0x0400093A RID: 2362
			public static string NgayDangKy = "NgayDangKy";

			// Token: 0x0400093B RID: 2363
			public static string NguoiDangKy = "NguoiDangKy";

			// Token: 0x0400093C RID: 2364
			public static string SoHopDong = "SoHopDong";

			// Token: 0x0400093D RID: 2365
			public static string SoLuongMau = "SoLuongMau";

			// Token: 0x0400093E RID: 2366
			public static string TrangThai = "TrangThai";

			// Token: 0x0400093F RID: 2367
			public static string NgayThanhToan = "NgayThanhToan";

			// Token: 0x04000940 RID: 2368
			public static string TongTien = "TongTien";

			// Token: 0x04000941 RID: 2369
			public static string TongGiamGia = "TongGiamGia";

			// Token: 0x04000942 RID: 2370
			public static string SoTienTamUng = "SoTienTamUng";

			// Token: 0x04000943 RID: 2371
			public static string SoTienConLai = "SoTienConLai";

			// Token: 0x04000944 RID: 2372
			public static string NguoiTiepDon = "NguoiTiepDon";

			// Token: 0x04000945 RID: 2373
			public static string NgayHenTraKQ = "NgayHenTraKQ";

			// Token: 0x04000946 RID: 2374
			public static string NgayKetThucHD = "NgayKetThucHD";

			// Token: 0x04000947 RID: 2375
			public static string Locked = "Locked";

			// Token: 0x04000948 RID: 2376
			public static string NguoiTao = "NguoiTao";

			// Token: 0x04000949 RID: 2377
			public static string NgayTao = "NgayTao";

			// Token: 0x0400094A RID: 2378
			public static string NguoiSua = "NguoiSua";

			// Token: 0x0400094B RID: 2379
			public static string NgaySua = "NgaySua";
		}
	}
}
