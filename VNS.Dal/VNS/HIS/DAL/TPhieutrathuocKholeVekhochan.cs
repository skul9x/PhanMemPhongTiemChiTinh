using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D8 RID: 472
	[Serializable]
	public class TPhieutrathuocKholeVekhochan : ActiveRecord<TPhieutrathuocKholeVekhochan>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600377E RID: 14206 RVA: 0x000D7DF0 File Offset: 0x000D5FF0
		public TPhieutrathuocKholeVekhochan()
		{
			TPhieutrathuocKholeVekhochan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x000D7E0F File Offset: 0x000D600F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003780 RID: 14208 RVA: 0x000D7E1C File Offset: 0x000D601C
		public TPhieutrathuocKholeVekhochan(bool useDatabaseDefaults)
		{
			TPhieutrathuocKholeVekhochan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x000D7E4E File Offset: 0x000D604E
		public TPhieutrathuocKholeVekhochan(object keyID)
		{
			TPhieutrathuocKholeVekhochan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x000D7E6E File Offset: 0x000D606E
		public TPhieutrathuocKholeVekhochan(string columnName, object columnValue)
		{
			TPhieutrathuocKholeVekhochan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x000D7E8F File Offset: 0x000D608F
		protected static void SetSQLProps()
		{
			TPhieutrathuocKholeVekhochan.GetTableSchema();
		}

		// Token: 0x06003784 RID: 14212 RVA: 0x000D7E98 File Offset: 0x000D6098
		public static Query CreateQuery()
		{
			return new Query(TPhieutrathuocKholeVekhochan.Schema);
		}

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06003785 RID: 14213 RVA: 0x000D7EB4 File Offset: 0x000D60B4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieutrathuocKholeVekhochan>.BaseSchema == null)
				{
					TPhieutrathuocKholeVekhochan.SetSQLProps();
				}
				return RecordBase<TPhieutrathuocKholeVekhochan>.BaseSchema;
			}
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x000D7EE0 File Offset: 0x000D60E0
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieutrathuocKholeVekhochan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieutrathuoc_khole_vekhochan", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieu";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = true;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_phieu";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ngay_tra";
				tableColumn3.DataType = DbType.DateTime;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_nhanvien";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_khotra";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_khoatra";
				tableColumn6.DataType = DbType.Int16;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_khonhan";
				tableColumn7.DataType = DbType.Int16;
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
				tableColumn8.ColumnName = "id_khoa_thuchien";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "nguoi_tao";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 50;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngay_tao";
				tableColumn10.DataType = DbType.DateTime;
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
				tableColumn11.ColumnName = "ma_nhacungcap";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 20;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "loai_phieu";
				tableColumn12.DataType = DbType.Byte;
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
				tableColumn13.ColumnName = "ten_loaiphieu";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 10;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "trang_thai";
				tableColumn14.DataType = DbType.Byte;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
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
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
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
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nguoi_xacnhan";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ngay_xacnhan";
				tableColumn18.DataType = DbType.DateTime;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "kieu_thuocvattu";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 10;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "mota_them";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 255;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				RecordBase<TPhieutrathuocKholeVekhochan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieutrathuoc_khole_vekhochan", table);
			}
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06003787 RID: 14215 RVA: 0x000D88F4 File Offset: 0x000D6AF4
		// (set) Token: 0x06003788 RID: 14216 RVA: 0x000D8911 File Offset: 0x000D6B11
		[Bindable(true)]
		[XmlAttribute("IdPhieu")]
		public long IdPhieu
		{
			get
			{
				return base.GetColumnValue<long>(TPhieutrathuocKholeVekhochan.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdPhieu, value);
			}
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06003789 RID: 14217 RVA: 0x000D8928 File Offset: 0x000D6B28
		// (set) Token: 0x0600378A RID: 14218 RVA: 0x000D8945 File Offset: 0x000D6B45
		[Bindable(true)]
		[XmlAttribute("MaPhieu")]
		public string MaPhieu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.MaPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.MaPhieu, value);
			}
		}

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x0600378B RID: 14219 RVA: 0x000D8958 File Offset: 0x000D6B58
		// (set) Token: 0x0600378C RID: 14220 RVA: 0x000D8975 File Offset: 0x000D6B75
		[Bindable(true)]
		[XmlAttribute("NgayTra")]
		public DateTime? NgayTra
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieutrathuocKholeVekhochan.Columns.NgayTra);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NgayTra, value);
			}
		}

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x0600378D RID: 14221 RVA: 0x000D898C File Offset: 0x000D6B8C
		// (set) Token: 0x0600378E RID: 14222 RVA: 0x000D89A9 File Offset: 0x000D6BA9
		[Bindable(true)]
		[XmlAttribute("IdNhanvien")]
		public short? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocKholeVekhochan.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x0600378F RID: 14223 RVA: 0x000D89C0 File Offset: 0x000D6BC0
		// (set) Token: 0x06003790 RID: 14224 RVA: 0x000D89DD File Offset: 0x000D6BDD
		[XmlAttribute("IdKhotra")]
		[Bindable(true)]
		public short? IdKhotra
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocKholeVekhochan.Columns.IdKhotra);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdKhotra, value);
			}
		}

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x06003791 RID: 14225 RVA: 0x000D89F4 File Offset: 0x000D6BF4
		// (set) Token: 0x06003792 RID: 14226 RVA: 0x000D8A11 File Offset: 0x000D6C11
		[Bindable(true)]
		[XmlAttribute("IdKhoatra")]
		public short? IdKhoatra
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocKholeVekhochan.Columns.IdKhoatra);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdKhoatra, value);
			}
		}

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x06003793 RID: 14227 RVA: 0x000D8A28 File Offset: 0x000D6C28
		// (set) Token: 0x06003794 RID: 14228 RVA: 0x000D8A45 File Offset: 0x000D6C45
		[Bindable(true)]
		[XmlAttribute("IdKhonhan")]
		public short? IdKhonhan
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocKholeVekhochan.Columns.IdKhonhan);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdKhonhan, value);
			}
		}

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x06003795 RID: 14229 RVA: 0x000D8A5C File Offset: 0x000D6C5C
		// (set) Token: 0x06003796 RID: 14230 RVA: 0x000D8A79 File Offset: 0x000D6C79
		[Bindable(true)]
		[XmlAttribute("IdKhoaThuchien")]
		public short? IdKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocKholeVekhochan.Columns.IdKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdKhoaThuchien, value);
			}
		}

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x06003797 RID: 14231 RVA: 0x000D8A90 File Offset: 0x000D6C90
		// (set) Token: 0x06003798 RID: 14232 RVA: 0x000D8AAD File Offset: 0x000D6CAD
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x06003799 RID: 14233 RVA: 0x000D8AC0 File Offset: 0x000D6CC0
		// (set) Token: 0x0600379A RID: 14234 RVA: 0x000D8ADD File Offset: 0x000D6CDD
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieutrathuocKholeVekhochan.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x0600379B RID: 14235 RVA: 0x000D8AF4 File Offset: 0x000D6CF4
		// (set) Token: 0x0600379C RID: 14236 RVA: 0x000D8B11 File Offset: 0x000D6D11
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.MaNhacungcap);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.MaNhacungcap, value);
			}
		}

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x0600379D RID: 14237 RVA: 0x000D8B24 File Offset: 0x000D6D24
		// (set) Token: 0x0600379E RID: 14238 RVA: 0x000D8B41 File Offset: 0x000D6D41
		[Bindable(true)]
		[XmlAttribute("LoaiPhieu")]
		public byte? LoaiPhieu
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieutrathuocKholeVekhochan.Columns.LoaiPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.LoaiPhieu, value);
			}
		}

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x0600379F RID: 14239 RVA: 0x000D8B58 File Offset: 0x000D6D58
		// (set) Token: 0x060037A0 RID: 14240 RVA: 0x000D8B75 File Offset: 0x000D6D75
		[XmlAttribute("TenLoaiphieu")]
		[Bindable(true)]
		public string TenLoaiphieu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.TenLoaiphieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.TenLoaiphieu, value);
			}
		}

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x060037A1 RID: 14241 RVA: 0x000D8B88 File Offset: 0x000D6D88
		// (set) Token: 0x060037A2 RID: 14242 RVA: 0x000D8BA5 File Offset: 0x000D6DA5
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieutrathuocKholeVekhochan.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.TrangThai, value);
			}
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x060037A3 RID: 14243 RVA: 0x000D8BBC File Offset: 0x000D6DBC
		// (set) Token: 0x060037A4 RID: 14244 RVA: 0x000D8BD9 File Offset: 0x000D6DD9
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieutrathuocKholeVekhochan.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x060037A5 RID: 14245 RVA: 0x000D8BF0 File Offset: 0x000D6DF0
		// (set) Token: 0x060037A6 RID: 14246 RVA: 0x000D8C0D File Offset: 0x000D6E0D
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x060037A7 RID: 14247 RVA: 0x000D8C20 File Offset: 0x000D6E20
		// (set) Token: 0x060037A8 RID: 14248 RVA: 0x000D8C3D File Offset: 0x000D6E3D
		[XmlAttribute("NguoiXacnhan")]
		[Bindable(true)]
		public string NguoiXacnhan
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.NguoiXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NguoiXacnhan, value);
			}
		}

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x060037A9 RID: 14249 RVA: 0x000D8C50 File Offset: 0x000D6E50
		// (set) Token: 0x060037AA RID: 14250 RVA: 0x000D8C6D File Offset: 0x000D6E6D
		[Bindable(true)]
		[XmlAttribute("NgayXacnhan")]
		public DateTime? NgayXacnhan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieutrathuocKholeVekhochan.Columns.NgayXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NgayXacnhan, value);
			}
		}

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x060037AB RID: 14251 RVA: 0x000D8C84 File Offset: 0x000D6E84
		// (set) Token: 0x060037AC RID: 14252 RVA: 0x000D8CA1 File Offset: 0x000D6EA1
		[Bindable(true)]
		[XmlAttribute("KieuThuocvattu")]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x060037AD RID: 14253 RVA: 0x000D8CB4 File Offset: 0x000D6EB4
		// (set) Token: 0x060037AE RID: 14254 RVA: 0x000D8CD1 File Offset: 0x000D6ED1
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.MotaThem, value);
			}
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x000D8CE4 File Offset: 0x000D6EE4
		public static void Insert(string varMaPhieu, DateTime? varNgayTra, short? varIdNhanvien, short? varIdKhotra, short? varIdKhoatra, short? varIdKhonhan, short? varIdKhoaThuchien, string varNguoiTao, DateTime? varNgayTao, string varMaNhacungcap, byte? varLoaiPhieu, string varTenLoaiphieu, byte? varTrangThai, DateTime? varNgaySua, string varNguoiSua, string varNguoiXacnhan, DateTime? varNgayXacnhan, string varKieuThuocvattu, string varMotaThem)
		{
			TPhieutrathuocKholeVekhochan tphieutrathuocKholeVekhochan = new TPhieutrathuocKholeVekhochan();
			tphieutrathuocKholeVekhochan.MaPhieu = varMaPhieu;
			tphieutrathuocKholeVekhochan.NgayTra = varNgayTra;
			tphieutrathuocKholeVekhochan.IdNhanvien = varIdNhanvien;
			tphieutrathuocKholeVekhochan.IdKhotra = varIdKhotra;
			tphieutrathuocKholeVekhochan.IdKhoatra = varIdKhoatra;
			tphieutrathuocKholeVekhochan.IdKhonhan = varIdKhonhan;
			tphieutrathuocKholeVekhochan.IdKhoaThuchien = varIdKhoaThuchien;
			tphieutrathuocKholeVekhochan.NguoiTao = varNguoiTao;
			tphieutrathuocKholeVekhochan.NgayTao = varNgayTao;
			tphieutrathuocKholeVekhochan.MaNhacungcap = varMaNhacungcap;
			tphieutrathuocKholeVekhochan.LoaiPhieu = varLoaiPhieu;
			tphieutrathuocKholeVekhochan.TenLoaiphieu = varTenLoaiphieu;
			tphieutrathuocKholeVekhochan.TrangThai = varTrangThai;
			tphieutrathuocKholeVekhochan.NgaySua = varNgaySua;
			tphieutrathuocKholeVekhochan.NguoiSua = varNguoiSua;
			tphieutrathuocKholeVekhochan.NguoiXacnhan = varNguoiXacnhan;
			tphieutrathuocKholeVekhochan.NgayXacnhan = varNgayXacnhan;
			tphieutrathuocKholeVekhochan.KieuThuocvattu = varKieuThuocvattu;
			tphieutrathuocKholeVekhochan.MotaThem = varMotaThem;
			if (HttpContext.Current != null)
			{
				tphieutrathuocKholeVekhochan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieutrathuocKholeVekhochan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x000D8DE0 File Offset: 0x000D6FE0
		public static void Update(long varIdPhieu, string varMaPhieu, DateTime? varNgayTra, short? varIdNhanvien, short? varIdKhotra, short? varIdKhoatra, short? varIdKhonhan, short? varIdKhoaThuchien, string varNguoiTao, DateTime? varNgayTao, string varMaNhacungcap, byte? varLoaiPhieu, string varTenLoaiphieu, byte? varTrangThai, DateTime? varNgaySua, string varNguoiSua, string varNguoiXacnhan, DateTime? varNgayXacnhan, string varKieuThuocvattu, string varMotaThem)
		{
			TPhieutrathuocKholeVekhochan tphieutrathuocKholeVekhochan = new TPhieutrathuocKholeVekhochan();
			tphieutrathuocKholeVekhochan.IdPhieu = varIdPhieu;
			tphieutrathuocKholeVekhochan.MaPhieu = varMaPhieu;
			tphieutrathuocKholeVekhochan.NgayTra = varNgayTra;
			tphieutrathuocKholeVekhochan.IdNhanvien = varIdNhanvien;
			tphieutrathuocKholeVekhochan.IdKhotra = varIdKhotra;
			tphieutrathuocKholeVekhochan.IdKhoatra = varIdKhoatra;
			tphieutrathuocKholeVekhochan.IdKhonhan = varIdKhonhan;
			tphieutrathuocKholeVekhochan.IdKhoaThuchien = varIdKhoaThuchien;
			tphieutrathuocKholeVekhochan.NguoiTao = varNguoiTao;
			tphieutrathuocKholeVekhochan.NgayTao = varNgayTao;
			tphieutrathuocKholeVekhochan.MaNhacungcap = varMaNhacungcap;
			tphieutrathuocKholeVekhochan.LoaiPhieu = varLoaiPhieu;
			tphieutrathuocKholeVekhochan.TenLoaiphieu = varTenLoaiphieu;
			tphieutrathuocKholeVekhochan.TrangThai = varTrangThai;
			tphieutrathuocKholeVekhochan.NgaySua = varNgaySua;
			tphieutrathuocKholeVekhochan.NguoiSua = varNguoiSua;
			tphieutrathuocKholeVekhochan.NguoiXacnhan = varNguoiXacnhan;
			tphieutrathuocKholeVekhochan.NgayXacnhan = varNgayXacnhan;
			tphieutrathuocKholeVekhochan.KieuThuocvattu = varKieuThuocvattu;
			tphieutrathuocKholeVekhochan.MotaThem = varMotaThem;
			tphieutrathuocKholeVekhochan.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieutrathuocKholeVekhochan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieutrathuocKholeVekhochan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x060037B1 RID: 14257 RVA: 0x000D8EEC File Offset: 0x000D70EC
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[0];
			}
		}

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x060037B2 RID: 14258 RVA: 0x000D8F10 File Offset: 0x000D7110
		public static TableSchema.TableColumn MaPhieuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[1];
			}
		}

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x060037B3 RID: 14259 RVA: 0x000D8F34 File Offset: 0x000D7134
		public static TableSchema.TableColumn NgayTraColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[2];
			}
		}

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x060037B4 RID: 14260 RVA: 0x000D8F58 File Offset: 0x000D7158
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[3];
			}
		}

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x060037B5 RID: 14261 RVA: 0x000D8F7C File Offset: 0x000D717C
		public static TableSchema.TableColumn IdKhotraColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[4];
			}
		}

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x060037B6 RID: 14262 RVA: 0x000D8FA0 File Offset: 0x000D71A0
		public static TableSchema.TableColumn IdKhoatraColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[5];
			}
		}

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x060037B7 RID: 14263 RVA: 0x000D8FC4 File Offset: 0x000D71C4
		public static TableSchema.TableColumn IdKhonhanColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[6];
			}
		}

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x060037B8 RID: 14264 RVA: 0x000D8FE8 File Offset: 0x000D71E8
		public static TableSchema.TableColumn IdKhoaThuchienColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[7];
			}
		}

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x060037B9 RID: 14265 RVA: 0x000D900C File Offset: 0x000D720C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[8];
			}
		}

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x060037BA RID: 14266 RVA: 0x000D9030 File Offset: 0x000D7230
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[9];
			}
		}

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x060037BB RID: 14267 RVA: 0x000D9054 File Offset: 0x000D7254
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[10];
			}
		}

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x060037BC RID: 14268 RVA: 0x000D9078 File Offset: 0x000D7278
		public static TableSchema.TableColumn LoaiPhieuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[11];
			}
		}

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x060037BD RID: 14269 RVA: 0x000D909C File Offset: 0x000D729C
		public static TableSchema.TableColumn TenLoaiphieuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[12];
			}
		}

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x060037BE RID: 14270 RVA: 0x000D90C0 File Offset: 0x000D72C0
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[13];
			}
		}

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x060037BF RID: 14271 RVA: 0x000D90E4 File Offset: 0x000D72E4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[14];
			}
		}

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x060037C0 RID: 14272 RVA: 0x000D9108 File Offset: 0x000D7308
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[15];
			}
		}

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x060037C1 RID: 14273 RVA: 0x000D912C File Offset: 0x000D732C
		public static TableSchema.TableColumn NguoiXacnhanColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[16];
			}
		}

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x060037C2 RID: 14274 RVA: 0x000D9150 File Offset: 0x000D7350
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[17];
			}
		}

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x060037C3 RID: 14275 RVA: 0x000D9174 File Offset: 0x000D7374
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[18];
			}
		}

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x060037C4 RID: 14276 RVA: 0x000D9198 File Offset: 0x000D7398
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[19];
			}
		}

		// Token: 0x060037C5 RID: 14277 RVA: 0x000D91BC File Offset: 0x000D73BC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060037C6 RID: 14278 RVA: 0x000D91D4 File Offset: 0x000D73D4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060037C7 RID: 14279 RVA: 0x000D91EC File Offset: 0x000D73EC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060037C8 RID: 14280 RVA: 0x000D91F4 File Offset: 0x000D73F4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060037C9 RID: 14281 RVA: 0x000D91FD File Offset: 0x000D73FD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060037CA RID: 14282 RVA: 0x000D9206 File Offset: 0x000D7406
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060037CB RID: 14283 RVA: 0x000D9210 File Offset: 0x000D7410
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060037CC RID: 14284 RVA: 0x000D9228 File Offset: 0x000D7428
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060037CD RID: 14285 RVA: 0x000D9240 File Offset: 0x000D7440
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060037CE RID: 14286 RVA: 0x000D9258 File Offset: 0x000D7458
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060037CF RID: 14287 RVA: 0x000D9270 File Offset: 0x000D7470
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x000D9288 File Offset: 0x000D7488
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x000D929F File Offset: 0x000D749F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060037D2 RID: 14290 RVA: 0x000D92A7 File Offset: 0x000D74A7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060037D3 RID: 14291 RVA: 0x000D92AF File Offset: 0x000D74AF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x000D92B8 File Offset: 0x000D74B8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x000D92D0 File Offset: 0x000D74D0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x000D92E8 File Offset: 0x000D74E8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x000D9300 File Offset: 0x000D7500
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x000D9317 File Offset: 0x000D7517
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x000D9324 File Offset: 0x000D7524
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060037DA RID: 14298 RVA: 0x000D933C File Offset: 0x000D753C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060037DB RID: 14299 RVA: 0x000D9354 File Offset: 0x000D7554
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060037DC RID: 14300 RVA: 0x000D936C File Offset: 0x000D756C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x000D9384 File Offset: 0x000D7584
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060037DE RID: 14302 RVA: 0x000D939C File Offset: 0x000D759C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060037DF RID: 14303 RVA: 0x000D93A8 File Offset: 0x000D75A8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060037E0 RID: 14304 RVA: 0x000D93BF File Offset: 0x000D75BF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x000D93C8 File Offset: 0x000D75C8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x000D93D4 File Offset: 0x000D75D4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060037E3 RID: 14307 RVA: 0x000D93EB File Offset: 0x000D75EB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060037E4 RID: 14308 RVA: 0x000D93F3 File Offset: 0x000D75F3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060037E5 RID: 14309 RVA: 0x000D93FB File Offset: 0x000D75FB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060037E6 RID: 14310 RVA: 0x000D9404 File Offset: 0x000D7604
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x000D941B File Offset: 0x000D761B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060037E8 RID: 14312 RVA: 0x000D9424 File Offset: 0x000D7624
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060037E9 RID: 14313 RVA: 0x000D943B File Offset: 0x000D763B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060037EA RID: 14314 RVA: 0x000D9444 File Offset: 0x000D7644
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x000D945C File Offset: 0x000D765C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060037EC RID: 14316 RVA: 0x000D9474 File Offset: 0x000D7674
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001D9 RID: 473
		public struct Columns
		{
			// Token: 0x040009D0 RID: 2512
			public static string IdPhieu = "id_phieu";

			// Token: 0x040009D1 RID: 2513
			public static string MaPhieu = "ma_phieu";

			// Token: 0x040009D2 RID: 2514
			public static string NgayTra = "ngay_tra";

			// Token: 0x040009D3 RID: 2515
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040009D4 RID: 2516
			public static string IdKhotra = "id_khotra";

			// Token: 0x040009D5 RID: 2517
			public static string IdKhoatra = "id_khoatra";

			// Token: 0x040009D6 RID: 2518
			public static string IdKhonhan = "id_khonhan";

			// Token: 0x040009D7 RID: 2519
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x040009D8 RID: 2520
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040009D9 RID: 2521
			public static string NgayTao = "ngay_tao";

			// Token: 0x040009DA RID: 2522
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x040009DB RID: 2523
			public static string LoaiPhieu = "loai_phieu";

			// Token: 0x040009DC RID: 2524
			public static string TenLoaiphieu = "ten_loaiphieu";

			// Token: 0x040009DD RID: 2525
			public static string TrangThai = "trang_thai";

			// Token: 0x040009DE RID: 2526
			public static string NgaySua = "ngay_sua";

			// Token: 0x040009DF RID: 2527
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040009E0 RID: 2528
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x040009E1 RID: 2529
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x040009E2 RID: 2530
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x040009E3 RID: 2531
			public static string MotaThem = "mota_them";
		}
	}
}
