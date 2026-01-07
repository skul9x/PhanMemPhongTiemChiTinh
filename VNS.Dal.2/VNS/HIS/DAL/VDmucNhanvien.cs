using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002B5 RID: 693
	[Serializable]
	public class VDmucNhanvien : ReadOnlyRecord<VDmucNhanvien>, IReadOnlyRecord
	{
		// Token: 0x060054D2 RID: 21714 RVA: 0x001519B8 File Offset: 0x0014FBB8
		protected static void SetSQLProps()
		{
			VDmucNhanvien.GetTableSchema();
		}

		// Token: 0x17001CF0 RID: 7408
		// (get) Token: 0x060054D3 RID: 21715 RVA: 0x001519C4 File Offset: 0x0014FBC4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VDmucNhanvien>.BaseSchema == null)
				{
					VDmucNhanvien.SetSQLProps();
				}
				return RecordBase<VDmucNhanvien>.BaseSchema;
			}
		}

		// Token: 0x060054D4 RID: 21716 RVA: 0x001519F4 File Offset: 0x0014FBF4
		private static void GetTableSchema()
		{
			if (!RecordBase<VDmucNhanvien>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_dmuc_nhanvien", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_nhanvien";
				tableColumn.DataType = DbType.Int16;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_nhanvien";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_nhanvien";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_phong";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_khoa";
				tableColumn5.DataType = DbType.Int32;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ma_loainhanvien";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 20;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "user_name";
				tableColumn7.DataType = DbType.AnsiString;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "trang_thai";
				tableColumn8.DataType = DbType.Byte;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "mota_them";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 255;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "nguoi_tao";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 50;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ngay_tao";
				tableColumn11.DataType = DbType.DateTime;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nguoi_sua";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 50;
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
				tableColumn14.ColumnName = "stt_hthi";
				tableColumn14.DataType = DbType.Int32;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ma_chungchi";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 50;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "CHON";
				tableColumn16.DataType = DbType.Int32;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ten_loainhanvien";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 255;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = false;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ten_khoa";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 100;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ten_phong";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 100;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				RecordBase<VDmucNhanvien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_nhanvien", table);
			}
		}

		// Token: 0x060054D5 RID: 21717 RVA: 0x001521AC File Offset: 0x001503AC
		public static Query CreateQuery()
		{
			return new Query(VDmucNhanvien.Schema);
		}

		// Token: 0x060054D6 RID: 21718 RVA: 0x001521C8 File Offset: 0x001503C8
		public VDmucNhanvien()
		{
			VDmucNhanvien.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x060054D7 RID: 21719 RVA: 0x001521E8 File Offset: 0x001503E8
		public VDmucNhanvien(bool useDatabaseDefaults)
		{
			VDmucNhanvien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060054D8 RID: 21720 RVA: 0x0015221C File Offset: 0x0015041C
		public VDmucNhanvien(object keyID)
		{
			VDmucNhanvien.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x060054D9 RID: 21721 RVA: 0x00152235 File Offset: 0x00150435
		public VDmucNhanvien(string columnName, object columnValue)
		{
			VDmucNhanvien.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001CF1 RID: 7409
		// (get) Token: 0x060054DA RID: 21722 RVA: 0x00152250 File Offset: 0x00150450
		// (set) Token: 0x060054DB RID: 21723 RVA: 0x0015226D File Offset: 0x0015046D
		[Bindable(true)]
		[XmlAttribute("IdNhanvien")]
		public short IdNhanvien
		{
			get
			{
				return this.GetColumnValue<short>("id_nhanvien");
			}
			set
			{
				base.SetColumnValue("id_nhanvien", value);
			}
		}

		// Token: 0x17001CF2 RID: 7410
		// (get) Token: 0x060054DC RID: 21724 RVA: 0x00152284 File Offset: 0x00150484
		// (set) Token: 0x060054DD RID: 21725 RVA: 0x001522A1 File Offset: 0x001504A1
		[XmlAttribute("MaNhanvien")]
		[Bindable(true)]
		public string MaNhanvien
		{
			get
			{
				return this.GetColumnValue<string>("ma_nhanvien");
			}
			set
			{
				base.SetColumnValue("ma_nhanvien", value);
			}
		}

		// Token: 0x17001CF3 RID: 7411
		// (get) Token: 0x060054DE RID: 21726 RVA: 0x001522B4 File Offset: 0x001504B4
		// (set) Token: 0x060054DF RID: 21727 RVA: 0x001522D1 File Offset: 0x001504D1
		[Bindable(true)]
		[XmlAttribute("TenNhanvien")]
		public string TenNhanvien
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhanvien");
			}
			set
			{
				base.SetColumnValue("ten_nhanvien", value);
			}
		}

		// Token: 0x17001CF4 RID: 7412
		// (get) Token: 0x060054E0 RID: 21728 RVA: 0x001522E4 File Offset: 0x001504E4
		// (set) Token: 0x060054E1 RID: 21729 RVA: 0x00152301 File Offset: 0x00150501
		[XmlAttribute("IdPhong")]
		[Bindable(true)]
		public short IdPhong
		{
			get
			{
				return this.GetColumnValue<short>("id_phong");
			}
			set
			{
				base.SetColumnValue("id_phong", value);
			}
		}

		// Token: 0x17001CF5 RID: 7413
		// (get) Token: 0x060054E2 RID: 21730 RVA: 0x00152318 File Offset: 0x00150518
		// (set) Token: 0x060054E3 RID: 21731 RVA: 0x00152335 File Offset: 0x00150535
		[XmlAttribute("IdKhoa")]
		[Bindable(true)]
		public int? IdKhoa
		{
			get
			{
				return this.GetColumnValue<int?>("id_khoa");
			}
			set
			{
				base.SetColumnValue("id_khoa", value);
			}
		}

		// Token: 0x17001CF6 RID: 7414
		// (get) Token: 0x060054E4 RID: 21732 RVA: 0x0015234C File Offset: 0x0015054C
		// (set) Token: 0x060054E5 RID: 21733 RVA: 0x00152369 File Offset: 0x00150569
		[XmlAttribute("MaLoainhanvien")]
		[Bindable(true)]
		public string MaLoainhanvien
		{
			get
			{
				return this.GetColumnValue<string>("ma_loainhanvien");
			}
			set
			{
				base.SetColumnValue("ma_loainhanvien", value);
			}
		}

		// Token: 0x17001CF7 RID: 7415
		// (get) Token: 0x060054E6 RID: 21734 RVA: 0x0015237C File Offset: 0x0015057C
		// (set) Token: 0x060054E7 RID: 21735 RVA: 0x00152399 File Offset: 0x00150599
		[Bindable(true)]
		[XmlAttribute("UserName")]
		public string UserName
		{
			get
			{
				return this.GetColumnValue<string>("user_name");
			}
			set
			{
				base.SetColumnValue("user_name", value);
			}
		}

		// Token: 0x17001CF8 RID: 7416
		// (get) Token: 0x060054E8 RID: 21736 RVA: 0x001523AC File Offset: 0x001505AC
		// (set) Token: 0x060054E9 RID: 21737 RVA: 0x001523C9 File Offset: 0x001505C9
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

		// Token: 0x17001CF9 RID: 7417
		// (get) Token: 0x060054EA RID: 21738 RVA: 0x001523E0 File Offset: 0x001505E0
		// (set) Token: 0x060054EB RID: 21739 RVA: 0x001523FD File Offset: 0x001505FD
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

		// Token: 0x17001CFA RID: 7418
		// (get) Token: 0x060054EC RID: 21740 RVA: 0x00152410 File Offset: 0x00150610
		// (set) Token: 0x060054ED RID: 21741 RVA: 0x0015242D File Offset: 0x0015062D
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

		// Token: 0x17001CFB RID: 7419
		// (get) Token: 0x060054EE RID: 21742 RVA: 0x00152440 File Offset: 0x00150640
		// (set) Token: 0x060054EF RID: 21743 RVA: 0x0015245D File Offset: 0x0015065D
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

		// Token: 0x17001CFC RID: 7420
		// (get) Token: 0x060054F0 RID: 21744 RVA: 0x00152474 File Offset: 0x00150674
		// (set) Token: 0x060054F1 RID: 21745 RVA: 0x00152491 File Offset: 0x00150691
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

		// Token: 0x17001CFD RID: 7421
		// (get) Token: 0x060054F2 RID: 21746 RVA: 0x001524A4 File Offset: 0x001506A4
		// (set) Token: 0x060054F3 RID: 21747 RVA: 0x001524C1 File Offset: 0x001506C1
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

		// Token: 0x17001CFE RID: 7422
		// (get) Token: 0x060054F4 RID: 21748 RVA: 0x001524D8 File Offset: 0x001506D8
		// (set) Token: 0x060054F5 RID: 21749 RVA: 0x001524F5 File Offset: 0x001506F5
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public int? SttHthi
		{
			get
			{
				return this.GetColumnValue<int?>("stt_hthi");
			}
			set
			{
				base.SetColumnValue("stt_hthi", value);
			}
		}

		// Token: 0x17001CFF RID: 7423
		// (get) Token: 0x060054F6 RID: 21750 RVA: 0x0015250C File Offset: 0x0015070C
		// (set) Token: 0x060054F7 RID: 21751 RVA: 0x00152529 File Offset: 0x00150729
		[Bindable(true)]
		[XmlAttribute("MaChungchi")]
		public string MaChungchi
		{
			get
			{
				return this.GetColumnValue<string>("ma_chungchi");
			}
			set
			{
				base.SetColumnValue("ma_chungchi", value);
			}
		}

		// Token: 0x17001D00 RID: 7424
		// (get) Token: 0x060054F8 RID: 21752 RVA: 0x0015253C File Offset: 0x0015073C
		// (set) Token: 0x060054F9 RID: 21753 RVA: 0x00152559 File Offset: 0x00150759
		[XmlAttribute("Chon")]
		[Bindable(true)]
		public int Chon
		{
			get
			{
				return this.GetColumnValue<int>("CHON");
			}
			set
			{
				base.SetColumnValue("CHON", value);
			}
		}

		// Token: 0x17001D01 RID: 7425
		// (get) Token: 0x060054FA RID: 21754 RVA: 0x00152570 File Offset: 0x00150770
		// (set) Token: 0x060054FB RID: 21755 RVA: 0x0015258D File Offset: 0x0015078D
		[Bindable(true)]
		[XmlAttribute("TenLoainhanvien")]
		public string TenLoainhanvien
		{
			get
			{
				return this.GetColumnValue<string>("ten_loainhanvien");
			}
			set
			{
				base.SetColumnValue("ten_loainhanvien", value);
			}
		}

		// Token: 0x17001D02 RID: 7426
		// (get) Token: 0x060054FC RID: 21756 RVA: 0x001525A0 File Offset: 0x001507A0
		// (set) Token: 0x060054FD RID: 21757 RVA: 0x001525BD File Offset: 0x001507BD
		[XmlAttribute("TenKhoa")]
		[Bindable(true)]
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

		// Token: 0x17001D03 RID: 7427
		// (get) Token: 0x060054FE RID: 21758 RVA: 0x001525D0 File Offset: 0x001507D0
		// (set) Token: 0x060054FF RID: 21759 RVA: 0x001525ED File Offset: 0x001507ED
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

		// Token: 0x06005500 RID: 21760 RVA: 0x00152600 File Offset: 0x00150800
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06005501 RID: 21761 RVA: 0x0015261C File Offset: 0x0015081C
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002B6 RID: 694
		public struct Columns
		{
			// Token: 0x04001002 RID: 4098
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04001003 RID: 4099
			public static string MaNhanvien = "ma_nhanvien";

			// Token: 0x04001004 RID: 4100
			public static string TenNhanvien = "ten_nhanvien";

			// Token: 0x04001005 RID: 4101
			public static string IdPhong = "id_phong";

			// Token: 0x04001006 RID: 4102
			public static string IdKhoa = "id_khoa";

			// Token: 0x04001007 RID: 4103
			public static string MaLoainhanvien = "ma_loainhanvien";

			// Token: 0x04001008 RID: 4104
			public static string UserName = "user_name";

			// Token: 0x04001009 RID: 4105
			public static string TrangThai = "trang_thai";

			// Token: 0x0400100A RID: 4106
			public static string MotaThem = "mota_them";

			// Token: 0x0400100B RID: 4107
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400100C RID: 4108
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400100D RID: 4109
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400100E RID: 4110
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400100F RID: 4111
			public static string SttHthi = "stt_hthi";

			// Token: 0x04001010 RID: 4112
			public static string MaChungchi = "ma_chungchi";

			// Token: 0x04001011 RID: 4113
			public static string Chon = "CHON";

			// Token: 0x04001012 RID: 4114
			public static string TenLoainhanvien = "ten_loainhanvien";

			// Token: 0x04001013 RID: 4115
			public static string TenKhoa = "ten_khoa";

			// Token: 0x04001014 RID: 4116
			public static string TenPhong = "ten_phong";
		}
	}
}
