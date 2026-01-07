using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200021D RID: 541
	[Serializable]
	public class VDmucNhanvien : ReadOnlyRecord<VDmucNhanvien>, IReadOnlyRecord
	{
		// Token: 0x06003F56 RID: 16214 RVA: 0x000F5EAC File Offset: 0x000F40AC
		protected static void SetSQLProps()
		{
			VDmucNhanvien.GetTableSchema();
		}

		// Token: 0x170014DE RID: 5342
		// (get) Token: 0x06003F57 RID: 16215 RVA: 0x000F5EB8 File Offset: 0x000F40B8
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

		// Token: 0x06003F58 RID: 16216 RVA: 0x000F5EE8 File Offset: 0x000F40E8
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
				tableColumn15.ColumnName = "CHON";
				tableColumn15.DataType = DbType.Int32;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ten_loainhanvien";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 255;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ten_khoa";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 100;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ten_phong";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 100;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				RecordBase<VDmucNhanvien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_nhanvien", table);
			}
		}

		// Token: 0x06003F59 RID: 16217 RVA: 0x000F663C File Offset: 0x000F483C
		public static Query CreateQuery()
		{
			return new Query(VDmucNhanvien.Schema);
		}

		// Token: 0x06003F5A RID: 16218 RVA: 0x000F6658 File Offset: 0x000F4858
		public VDmucNhanvien()
		{
			VDmucNhanvien.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003F5B RID: 16219 RVA: 0x000F6678 File Offset: 0x000F4878
		public VDmucNhanvien(bool useDatabaseDefaults)
		{
			VDmucNhanvien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003F5C RID: 16220 RVA: 0x000F66AC File Offset: 0x000F48AC
		public VDmucNhanvien(object keyID)
		{
			VDmucNhanvien.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003F5D RID: 16221 RVA: 0x000F66C5 File Offset: 0x000F48C5
		public VDmucNhanvien(string columnName, object columnValue)
		{
			VDmucNhanvien.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x170014DF RID: 5343
		// (get) Token: 0x06003F5E RID: 16222 RVA: 0x000F66E0 File Offset: 0x000F48E0
		// (set) Token: 0x06003F5F RID: 16223 RVA: 0x000F66FD File Offset: 0x000F48FD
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

		// Token: 0x170014E0 RID: 5344
		// (get) Token: 0x06003F60 RID: 16224 RVA: 0x000F6714 File Offset: 0x000F4914
		// (set) Token: 0x06003F61 RID: 16225 RVA: 0x000F6731 File Offset: 0x000F4931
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

		// Token: 0x170014E1 RID: 5345
		// (get) Token: 0x06003F62 RID: 16226 RVA: 0x000F6744 File Offset: 0x000F4944
		// (set) Token: 0x06003F63 RID: 16227 RVA: 0x000F6761 File Offset: 0x000F4961
		[XmlAttribute("TenNhanvien")]
		[Bindable(true)]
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

		// Token: 0x170014E2 RID: 5346
		// (get) Token: 0x06003F64 RID: 16228 RVA: 0x000F6774 File Offset: 0x000F4974
		// (set) Token: 0x06003F65 RID: 16229 RVA: 0x000F6791 File Offset: 0x000F4991
		[Bindable(true)]
		[XmlAttribute("IdPhong")]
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

		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x06003F66 RID: 16230 RVA: 0x000F67A8 File Offset: 0x000F49A8
		// (set) Token: 0x06003F67 RID: 16231 RVA: 0x000F67C5 File Offset: 0x000F49C5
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

		// Token: 0x170014E4 RID: 5348
		// (get) Token: 0x06003F68 RID: 16232 RVA: 0x000F67DC File Offset: 0x000F49DC
		// (set) Token: 0x06003F69 RID: 16233 RVA: 0x000F67F9 File Offset: 0x000F49F9
		[Bindable(true)]
		[XmlAttribute("MaLoainhanvien")]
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

		// Token: 0x170014E5 RID: 5349
		// (get) Token: 0x06003F6A RID: 16234 RVA: 0x000F680C File Offset: 0x000F4A0C
		// (set) Token: 0x06003F6B RID: 16235 RVA: 0x000F6829 File Offset: 0x000F4A29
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

		// Token: 0x170014E6 RID: 5350
		// (get) Token: 0x06003F6C RID: 16236 RVA: 0x000F683C File Offset: 0x000F4A3C
		// (set) Token: 0x06003F6D RID: 16237 RVA: 0x000F6859 File Offset: 0x000F4A59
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

		// Token: 0x170014E7 RID: 5351
		// (get) Token: 0x06003F6E RID: 16238 RVA: 0x000F6870 File Offset: 0x000F4A70
		// (set) Token: 0x06003F6F RID: 16239 RVA: 0x000F688D File Offset: 0x000F4A8D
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

		// Token: 0x170014E8 RID: 5352
		// (get) Token: 0x06003F70 RID: 16240 RVA: 0x000F68A0 File Offset: 0x000F4AA0
		// (set) Token: 0x06003F71 RID: 16241 RVA: 0x000F68BD File Offset: 0x000F4ABD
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

		// Token: 0x170014E9 RID: 5353
		// (get) Token: 0x06003F72 RID: 16242 RVA: 0x000F68D0 File Offset: 0x000F4AD0
		// (set) Token: 0x06003F73 RID: 16243 RVA: 0x000F68ED File Offset: 0x000F4AED
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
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

		// Token: 0x170014EA RID: 5354
		// (get) Token: 0x06003F74 RID: 16244 RVA: 0x000F6904 File Offset: 0x000F4B04
		// (set) Token: 0x06003F75 RID: 16245 RVA: 0x000F6921 File Offset: 0x000F4B21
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

		// Token: 0x170014EB RID: 5355
		// (get) Token: 0x06003F76 RID: 16246 RVA: 0x000F6934 File Offset: 0x000F4B34
		// (set) Token: 0x06003F77 RID: 16247 RVA: 0x000F6951 File Offset: 0x000F4B51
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

		// Token: 0x170014EC RID: 5356
		// (get) Token: 0x06003F78 RID: 16248 RVA: 0x000F6968 File Offset: 0x000F4B68
		// (set) Token: 0x06003F79 RID: 16249 RVA: 0x000F6985 File Offset: 0x000F4B85
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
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

		// Token: 0x170014ED RID: 5357
		// (get) Token: 0x06003F7A RID: 16250 RVA: 0x000F699C File Offset: 0x000F4B9C
		// (set) Token: 0x06003F7B RID: 16251 RVA: 0x000F69B9 File Offset: 0x000F4BB9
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

		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x06003F7C RID: 16252 RVA: 0x000F69D0 File Offset: 0x000F4BD0
		// (set) Token: 0x06003F7D RID: 16253 RVA: 0x000F69ED File Offset: 0x000F4BED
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

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x06003F7E RID: 16254 RVA: 0x000F6A00 File Offset: 0x000F4C00
		// (set) Token: 0x06003F7F RID: 16255 RVA: 0x000F6A1D File Offset: 0x000F4C1D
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

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x06003F80 RID: 16256 RVA: 0x000F6A30 File Offset: 0x000F4C30
		// (set) Token: 0x06003F81 RID: 16257 RVA: 0x000F6A4D File Offset: 0x000F4C4D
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

		// Token: 0x06003F82 RID: 16258 RVA: 0x000F6A60 File Offset: 0x000F4C60
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06003F83 RID: 16259 RVA: 0x000F6A7C File Offset: 0x000F4C7C
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x0200021E RID: 542
		public struct Columns
		{
			// Token: 0x04000BB0 RID: 2992
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000BB1 RID: 2993
			public static string MaNhanvien = "ma_nhanvien";

			// Token: 0x04000BB2 RID: 2994
			public static string TenNhanvien = "ten_nhanvien";

			// Token: 0x04000BB3 RID: 2995
			public static string IdPhong = "id_phong";

			// Token: 0x04000BB4 RID: 2996
			public static string IdKhoa = "id_khoa";

			// Token: 0x04000BB5 RID: 2997
			public static string MaLoainhanvien = "ma_loainhanvien";

			// Token: 0x04000BB6 RID: 2998
			public static string UserName = "user_name";

			// Token: 0x04000BB7 RID: 2999
			public static string TrangThai = "trang_thai";

			// Token: 0x04000BB8 RID: 3000
			public static string MotaThem = "mota_them";

			// Token: 0x04000BB9 RID: 3001
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000BBA RID: 3002
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000BBB RID: 3003
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000BBC RID: 3004
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000BBD RID: 3005
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000BBE RID: 3006
			public static string Chon = "CHON";

			// Token: 0x04000BBF RID: 3007
			public static string TenLoainhanvien = "ten_loainhanvien";

			// Token: 0x04000BC0 RID: 3008
			public static string TenKhoa = "ten_khoa";

			// Token: 0x04000BC1 RID: 3009
			public static string TenPhong = "ten_phong";
		}
	}
}
