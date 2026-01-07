using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002CD RID: 717
	[Serializable]
	public class VQheDoituongThuoc : ReadOnlyRecord<VQheDoituongThuoc>, IReadOnlyRecord
	{
		// Token: 0x06005A2E RID: 23086 RVA: 0x0016B370 File Offset: 0x00169570
		protected static void SetSQLProps()
		{
			VQheDoituongThuoc.GetTableSchema();
		}

		// Token: 0x17001F76 RID: 8054
		// (get) Token: 0x06005A2F RID: 23087 RVA: 0x0016B37C File Offset: 0x0016957C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VQheDoituongThuoc>.BaseSchema == null)
				{
					VQheDoituongThuoc.SetSQLProps();
				}
				return RecordBase<VQheDoituongThuoc>.BaseSchema;
			}
		}

		// Token: 0x06005A30 RID: 23088 RVA: 0x0016B3AC File Offset: 0x001695AC
		private static void GetTableSchema()
		{
			if (!RecordBase<VQheDoituongThuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_qhe_doituong_thuoc", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_quanhe";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_doituong_kcb";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_loaithuoc";
				tableColumn3.DataType = DbType.Int16;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_thuoc";
				tableColumn4.DataType = DbType.Int32;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "tyle_giamgia";
				tableColumn5.DataType = DbType.Currency;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "kieu_giamgia";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "don_gia";
				tableColumn7.DataType = DbType.Decimal;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "phuthu_dungtuyen";
				tableColumn8.DataType = DbType.Decimal;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "id_loaidoituong_kcb";
				tableColumn9.DataType = DbType.Int32;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "phuthu_traituyen";
				tableColumn10.DataType = DbType.Decimal;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ma_doituong_kcb";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 20;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nguoi_tao";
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
				tableColumn16.ColumnName = "ma_khoa_thuchien";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ten_doituong_kcb";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 100;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = false;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "stt_hthi";
				tableColumn18.DataType = DbType.Int16;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = false;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				RecordBase<VQheDoituongThuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_qhe_doituong_thuoc", table);
			}
		}

		// Token: 0x06005A31 RID: 23089 RVA: 0x0016BAF4 File Offset: 0x00169CF4
		public static Query CreateQuery()
		{
			return new Query(VQheDoituongThuoc.Schema);
		}

		// Token: 0x06005A32 RID: 23090 RVA: 0x0016BB10 File Offset: 0x00169D10
		public VQheDoituongThuoc()
		{
			VQheDoituongThuoc.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005A33 RID: 23091 RVA: 0x0016BB30 File Offset: 0x00169D30
		public VQheDoituongThuoc(bool useDatabaseDefaults)
		{
			VQheDoituongThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005A34 RID: 23092 RVA: 0x0016BB64 File Offset: 0x00169D64
		public VQheDoituongThuoc(object keyID)
		{
			VQheDoituongThuoc.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005A35 RID: 23093 RVA: 0x0016BB7D File Offset: 0x00169D7D
		public VQheDoituongThuoc(string columnName, object columnValue)
		{
			VQheDoituongThuoc.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001F77 RID: 8055
		// (get) Token: 0x06005A36 RID: 23094 RVA: 0x0016BB98 File Offset: 0x00169D98
		// (set) Token: 0x06005A37 RID: 23095 RVA: 0x0016BBB5 File Offset: 0x00169DB5
		[Bindable(true)]
		[XmlAttribute("IdQuanhe")]
		public int IdQuanhe
		{
			get
			{
				return this.GetColumnValue<int>("id_quanhe");
			}
			set
			{
				base.SetColumnValue("id_quanhe", value);
			}
		}

		// Token: 0x17001F78 RID: 8056
		// (get) Token: 0x06005A38 RID: 23096 RVA: 0x0016BBCC File Offset: 0x00169DCC
		// (set) Token: 0x06005A39 RID: 23097 RVA: 0x0016BBE9 File Offset: 0x00169DE9
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
		public int? IdDoituongKcb
		{
			get
			{
				return this.GetColumnValue<int?>("id_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_doituong_kcb", value);
			}
		}

		// Token: 0x17001F79 RID: 8057
		// (get) Token: 0x06005A3A RID: 23098 RVA: 0x0016BC00 File Offset: 0x00169E00
		// (set) Token: 0x06005A3B RID: 23099 RVA: 0x0016BC1D File Offset: 0x00169E1D
		[XmlAttribute("IdLoaithuoc")]
		[Bindable(true)]
		public short? IdLoaithuoc
		{
			get
			{
				return this.GetColumnValue<short?>("id_loaithuoc");
			}
			set
			{
				base.SetColumnValue("id_loaithuoc", value);
			}
		}

		// Token: 0x17001F7A RID: 8058
		// (get) Token: 0x06005A3C RID: 23100 RVA: 0x0016BC34 File Offset: 0x00169E34
		// (set) Token: 0x06005A3D RID: 23101 RVA: 0x0016BC51 File Offset: 0x00169E51
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return this.GetColumnValue<int>("id_thuoc");
			}
			set
			{
				base.SetColumnValue("id_thuoc", value);
			}
		}

		// Token: 0x17001F7B RID: 8059
		// (get) Token: 0x06005A3E RID: 23102 RVA: 0x0016BC68 File Offset: 0x00169E68
		// (set) Token: 0x06005A3F RID: 23103 RVA: 0x0016BC85 File Offset: 0x00169E85
		[XmlAttribute("TyleGiamgia")]
		[Bindable(true)]
		public decimal TyleGiamgia
		{
			get
			{
				return this.GetColumnValue<decimal>("tyle_giamgia");
			}
			set
			{
				base.SetColumnValue("tyle_giamgia", value);
			}
		}

		// Token: 0x17001F7C RID: 8060
		// (get) Token: 0x06005A40 RID: 23104 RVA: 0x0016BC9C File Offset: 0x00169E9C
		// (set) Token: 0x06005A41 RID: 23105 RVA: 0x0016BCB9 File Offset: 0x00169EB9
		[Bindable(true)]
		[XmlAttribute("KieuGiamgia")]
		public string KieuGiamgia
		{
			get
			{
				return this.GetColumnValue<string>("kieu_giamgia");
			}
			set
			{
				base.SetColumnValue("kieu_giamgia", value);
			}
		}

		// Token: 0x17001F7D RID: 8061
		// (get) Token: 0x06005A42 RID: 23106 RVA: 0x0016BCCC File Offset: 0x00169ECC
		// (set) Token: 0x06005A43 RID: 23107 RVA: 0x0016BCE9 File Offset: 0x00169EE9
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

		// Token: 0x17001F7E RID: 8062
		// (get) Token: 0x06005A44 RID: 23108 RVA: 0x0016BD00 File Offset: 0x00169F00
		// (set) Token: 0x06005A45 RID: 23109 RVA: 0x0016BD1D File Offset: 0x00169F1D
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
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

		// Token: 0x17001F7F RID: 8063
		// (get) Token: 0x06005A46 RID: 23110 RVA: 0x0016BD34 File Offset: 0x00169F34
		// (set) Token: 0x06005A47 RID: 23111 RVA: 0x0016BD51 File Offset: 0x00169F51
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
		public int IdLoaidoituongKcb
		{
			get
			{
				return this.GetColumnValue<int>("id_loaidoituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_loaidoituong_kcb", value);
			}
		}

		// Token: 0x17001F80 RID: 8064
		// (get) Token: 0x06005A48 RID: 23112 RVA: 0x0016BD68 File Offset: 0x00169F68
		// (set) Token: 0x06005A49 RID: 23113 RVA: 0x0016BD85 File Offset: 0x00169F85
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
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

		// Token: 0x17001F81 RID: 8065
		// (get) Token: 0x06005A4A RID: 23114 RVA: 0x0016BD9C File Offset: 0x00169F9C
		// (set) Token: 0x06005A4B RID: 23115 RVA: 0x0016BDB9 File Offset: 0x00169FB9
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

		// Token: 0x17001F82 RID: 8066
		// (get) Token: 0x06005A4C RID: 23116 RVA: 0x0016BDCC File Offset: 0x00169FCC
		// (set) Token: 0x06005A4D RID: 23117 RVA: 0x0016BDE9 File Offset: 0x00169FE9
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

		// Token: 0x17001F83 RID: 8067
		// (get) Token: 0x06005A4E RID: 23118 RVA: 0x0016BDFC File Offset: 0x00169FFC
		// (set) Token: 0x06005A4F RID: 23119 RVA: 0x0016BE19 File Offset: 0x0016A019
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

		// Token: 0x17001F84 RID: 8068
		// (get) Token: 0x06005A50 RID: 23120 RVA: 0x0016BE30 File Offset: 0x0016A030
		// (set) Token: 0x06005A51 RID: 23121 RVA: 0x0016BE4D File Offset: 0x0016A04D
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

		// Token: 0x17001F85 RID: 8069
		// (get) Token: 0x06005A52 RID: 23122 RVA: 0x0016BE60 File Offset: 0x0016A060
		// (set) Token: 0x06005A53 RID: 23123 RVA: 0x0016BE7D File Offset: 0x0016A07D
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

		// Token: 0x17001F86 RID: 8070
		// (get) Token: 0x06005A54 RID: 23124 RVA: 0x0016BE94 File Offset: 0x0016A094
		// (set) Token: 0x06005A55 RID: 23125 RVA: 0x0016BEB1 File Offset: 0x0016A0B1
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

		// Token: 0x17001F87 RID: 8071
		// (get) Token: 0x06005A56 RID: 23126 RVA: 0x0016BEC4 File Offset: 0x0016A0C4
		// (set) Token: 0x06005A57 RID: 23127 RVA: 0x0016BEE1 File Offset: 0x0016A0E1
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

		// Token: 0x17001F88 RID: 8072
		// (get) Token: 0x06005A58 RID: 23128 RVA: 0x0016BEF4 File Offset: 0x0016A0F4
		// (set) Token: 0x06005A59 RID: 23129 RVA: 0x0016BF11 File Offset: 0x0016A111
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

		// Token: 0x06005A5A RID: 23130 RVA: 0x0016BF28 File Offset: 0x0016A128
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06005A5B RID: 23131 RVA: 0x0016BF44 File Offset: 0x0016A144
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002CE RID: 718
		public struct Columns
		{
			// Token: 0x04001280 RID: 4736
			public static string IdQuanhe = "id_quanhe";

			// Token: 0x04001281 RID: 4737
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04001282 RID: 4738
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x04001283 RID: 4739
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04001284 RID: 4740
			public static string TyleGiamgia = "tyle_giamgia";

			// Token: 0x04001285 RID: 4741
			public static string KieuGiamgia = "kieu_giamgia";

			// Token: 0x04001286 RID: 4742
			public static string DonGia = "don_gia";

			// Token: 0x04001287 RID: 4743
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04001288 RID: 4744
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04001289 RID: 4745
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x0400128A RID: 4746
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x0400128B RID: 4747
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400128C RID: 4748
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400128D RID: 4749
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400128E RID: 4750
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400128F RID: 4751
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04001290 RID: 4752
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04001291 RID: 4753
			public static string SttHthi = "stt_hthi";
		}
	}
}
