using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001DB RID: 475
	[Serializable]
	public class TPhieutrathuocKholeVekhochanChitiet : ActiveRecord<TPhieutrathuocKholeVekhochanChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x060037F0 RID: 14320 RVA: 0x000D9668 File Offset: 0x000D7868
		public TPhieutrathuocKholeVekhochanChitiet()
		{
			TPhieutrathuocKholeVekhochanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060037F1 RID: 14321 RVA: 0x000D9687 File Offset: 0x000D7887
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060037F2 RID: 14322 RVA: 0x000D9694 File Offset: 0x000D7894
		public TPhieutrathuocKholeVekhochanChitiet(bool useDatabaseDefaults)
		{
			TPhieutrathuocKholeVekhochanChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060037F3 RID: 14323 RVA: 0x000D96C6 File Offset: 0x000D78C6
		public TPhieutrathuocKholeVekhochanChitiet(object keyID)
		{
			TPhieutrathuocKholeVekhochanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060037F4 RID: 14324 RVA: 0x000D96E6 File Offset: 0x000D78E6
		public TPhieutrathuocKholeVekhochanChitiet(string columnName, object columnValue)
		{
			TPhieutrathuocKholeVekhochanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060037F5 RID: 14325 RVA: 0x000D9707 File Offset: 0x000D7907
		protected static void SetSQLProps()
		{
			TPhieutrathuocKholeVekhochanChitiet.GetTableSchema();
		}

		// Token: 0x060037F6 RID: 14326 RVA: 0x000D9710 File Offset: 0x000D7910
		public static Query CreateQuery()
		{
			return new Query(TPhieutrathuocKholeVekhochanChitiet.Schema);
		}

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x060037F7 RID: 14327 RVA: 0x000D972C File Offset: 0x000D792C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieutrathuocKholeVekhochanChitiet>.BaseSchema == null)
				{
					TPhieutrathuocKholeVekhochanChitiet.SetSQLProps();
				}
				return RecordBase<TPhieutrathuocKholeVekhochanChitiet>.BaseSchema;
			}
		}

		// Token: 0x060037F8 RID: 14328 RVA: 0x000D9758 File Offset: 0x000D7958
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieutrathuocKholeVekhochanChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieutrathuoc_khole_vekhochan_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieu_chitiet";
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
				tableColumn2.ColumnName = "id_phieu";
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
				tableColumn3.ColumnName = "ngay_hethan";
				tableColumn3.DataType = DbType.DateTime;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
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
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "gia_nhap";
				tableColumn5.DataType = DbType.Decimal;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "gia_ban";
				tableColumn6.DataType = DbType.Decimal;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "don_gia";
				tableColumn7.DataType = DbType.Decimal;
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
				tableColumn8.ColumnName = "phuthu_dungtuyen";
				tableColumn8.DataType = DbType.Decimal;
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
				tableColumn9.ColumnName = "phuthu_traituyen";
				tableColumn9.DataType = DbType.Decimal;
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
				tableColumn10.ColumnName = "so_luong";
				tableColumn10.DataType = DbType.Int32;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "so_lo";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 30;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "chiet_khau";
				tableColumn12.DataType = DbType.Int32;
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
				tableColumn13.ColumnName = "thanh_tien";
				tableColumn13.DataType = DbType.Decimal;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = false;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "vat";
				tableColumn14.DataType = DbType.Decimal;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = false;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "id_thuockho";
				tableColumn15.DataType = DbType.Int64;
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
				tableColumn16.ColumnName = "id_chuyen";
				tableColumn16.DataType = DbType.Int64;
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
				tableColumn17.ColumnName = "ma_nhacungcap";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 10;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "kieu_thuocvattu";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 10;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "thang_du";
				tableColumn19.DataType = DbType.Int16;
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
				tableColumn20.ColumnName = "gia_bhyt";
				tableColumn20.DataType = DbType.Decimal;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ngay_nhap";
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
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "so_dky";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 30;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "so_qdinhthau";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 30;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				RecordBase<TPhieutrathuocKholeVekhochanChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieutrathuoc_khole_vekhochan_chitiet", table);
			}
		}

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x060037F9 RID: 14329 RVA: 0x000DA2D8 File Offset: 0x000D84D8
		// (set) Token: 0x060037FA RID: 14330 RVA: 0x000DA2F5 File Offset: 0x000D84F5
		[XmlAttribute("IdPhieuChitiet")]
		[Bindable(true)]
		public long IdPhieuChitiet
		{
			get
			{
				return base.GetColumnValue<long>(TPhieutrathuocKholeVekhochanChitiet.Columns.IdPhieuChitiet);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.IdPhieuChitiet, value);
			}
		}

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x060037FB RID: 14331 RVA: 0x000DA30C File Offset: 0x000D850C
		// (set) Token: 0x060037FC RID: 14332 RVA: 0x000DA329 File Offset: 0x000D8529
		[Bindable(true)]
		[XmlAttribute("IdPhieu")]
		public long IdPhieu
		{
			get
			{
				return base.GetColumnValue<long>(TPhieutrathuocKholeVekhochanChitiet.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.IdPhieu, value);
			}
		}

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x060037FD RID: 14333 RVA: 0x000DA340 File Offset: 0x000D8540
		// (set) Token: 0x060037FE RID: 14334 RVA: 0x000DA35D File Offset: 0x000D855D
		[Bindable(true)]
		[XmlAttribute("NgayHethan")]
		public DateTime NgayHethan
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieutrathuocKholeVekhochanChitiet.Columns.NgayHethan);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.NgayHethan, value);
			}
		}

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x060037FF RID: 14335 RVA: 0x000DA374 File Offset: 0x000D8574
		// (set) Token: 0x06003800 RID: 14336 RVA: 0x000DA391 File Offset: 0x000D8591
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TPhieutrathuocKholeVekhochanChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x06003801 RID: 14337 RVA: 0x000DA3A8 File Offset: 0x000D85A8
		// (set) Token: 0x06003802 RID: 14338 RVA: 0x000DA3C5 File Offset: 0x000D85C5
		[XmlAttribute("GiaNhap")]
		[Bindable(true)]
		public decimal GiaNhap
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieutrathuocKholeVekhochanChitiet.Columns.GiaNhap);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.GiaNhap, value);
			}
		}

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x06003803 RID: 14339 RVA: 0x000DA3DC File Offset: 0x000D85DC
		// (set) Token: 0x06003804 RID: 14340 RVA: 0x000DA3F9 File Offset: 0x000D85F9
		[XmlAttribute("GiaBan")]
		[Bindable(true)]
		public decimal GiaBan
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieutrathuocKholeVekhochanChitiet.Columns.GiaBan);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.GiaBan, value);
			}
		}

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x06003805 RID: 14341 RVA: 0x000DA410 File Offset: 0x000D8610
		// (set) Token: 0x06003806 RID: 14342 RVA: 0x000DA42D File Offset: 0x000D862D
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieutrathuocKholeVekhochanChitiet.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.DonGia, value);
			}
		}

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x06003807 RID: 14343 RVA: 0x000DA444 File Offset: 0x000D8644
		// (set) Token: 0x06003808 RID: 14344 RVA: 0x000DA461 File Offset: 0x000D8661
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieutrathuocKholeVekhochanChitiet.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x06003809 RID: 14345 RVA: 0x000DA478 File Offset: 0x000D8678
		// (set) Token: 0x0600380A RID: 14346 RVA: 0x000DA495 File Offset: 0x000D8695
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieutrathuocKholeVekhochanChitiet.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x0600380B RID: 14347 RVA: 0x000DA4AC File Offset: 0x000D86AC
		// (set) Token: 0x0600380C RID: 14348 RVA: 0x000DA4C9 File Offset: 0x000D86C9
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(TPhieutrathuocKholeVekhochanChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x0600380D RID: 14349 RVA: 0x000DA4E0 File Offset: 0x000D86E0
		// (set) Token: 0x0600380E RID: 14350 RVA: 0x000DA4FD File Offset: 0x000D86FD
		[Bindable(true)]
		[XmlAttribute("SoLo")]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochanChitiet.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.SoLo, value);
			}
		}

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x0600380F RID: 14351 RVA: 0x000DA510 File Offset: 0x000D8710
		// (set) Token: 0x06003810 RID: 14352 RVA: 0x000DA52D File Offset: 0x000D872D
		[Bindable(true)]
		[XmlAttribute("ChietKhau")]
		public int? ChietKhau
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieutrathuocKholeVekhochanChitiet.Columns.ChietKhau);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.ChietKhau, value);
			}
		}

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06003811 RID: 14353 RVA: 0x000DA544 File Offset: 0x000D8744
		// (set) Token: 0x06003812 RID: 14354 RVA: 0x000DA561 File Offset: 0x000D8761
		[Bindable(true)]
		[XmlAttribute("ThanhTien")]
		public decimal ThanhTien
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieutrathuocKholeVekhochanChitiet.Columns.ThanhTien);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.ThanhTien, value);
			}
		}

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x06003813 RID: 14355 RVA: 0x000DA578 File Offset: 0x000D8778
		// (set) Token: 0x06003814 RID: 14356 RVA: 0x000DA595 File Offset: 0x000D8795
		[XmlAttribute("Vat")]
		[Bindable(true)]
		public decimal Vat
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieutrathuocKholeVekhochanChitiet.Columns.Vat);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.Vat, value);
			}
		}

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06003815 RID: 14357 RVA: 0x000DA5AC File Offset: 0x000D87AC
		// (set) Token: 0x06003816 RID: 14358 RVA: 0x000DA5C9 File Offset: 0x000D87C9
		[Bindable(true)]
		[XmlAttribute("IdThuockho")]
		public long? IdThuockho
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieutrathuocKholeVekhochanChitiet.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.IdThuockho, value);
			}
		}

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x06003817 RID: 14359 RVA: 0x000DA5E0 File Offset: 0x000D87E0
		// (set) Token: 0x06003818 RID: 14360 RVA: 0x000DA5FD File Offset: 0x000D87FD
		[XmlAttribute("IdChuyen")]
		[Bindable(true)]
		public long? IdChuyen
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieutrathuocKholeVekhochanChitiet.Columns.IdChuyen);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.IdChuyen, value);
			}
		}

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x06003819 RID: 14361 RVA: 0x000DA614 File Offset: 0x000D8814
		// (set) Token: 0x0600381A RID: 14362 RVA: 0x000DA631 File Offset: 0x000D8831
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochanChitiet.Columns.MaNhacungcap);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.MaNhacungcap, value);
			}
		}

		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x0600381B RID: 14363 RVA: 0x000DA644 File Offset: 0x000D8844
		// (set) Token: 0x0600381C RID: 14364 RVA: 0x000DA661 File Offset: 0x000D8861
		[Bindable(true)]
		[XmlAttribute("KieuThuocvattu")]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochanChitiet.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x0600381D RID: 14365 RVA: 0x000DA674 File Offset: 0x000D8874
		// (set) Token: 0x0600381E RID: 14366 RVA: 0x000DA691 File Offset: 0x000D8891
		[XmlAttribute("ThangDu")]
		[Bindable(true)]
		public short? ThangDu
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocKholeVekhochanChitiet.Columns.ThangDu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.ThangDu, value);
			}
		}

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x0600381F RID: 14367 RVA: 0x000DA6A8 File Offset: 0x000D88A8
		// (set) Token: 0x06003820 RID: 14368 RVA: 0x000DA6C5 File Offset: 0x000D88C5
		[Bindable(true)]
		[XmlAttribute("GiaBhyt")]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieutrathuocKholeVekhochanChitiet.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x06003821 RID: 14369 RVA: 0x000DA6DC File Offset: 0x000D88DC
		// (set) Token: 0x06003822 RID: 14370 RVA: 0x000DA6F9 File Offset: 0x000D88F9
		[XmlAttribute("NgayNhap")]
		[Bindable(true)]
		public DateTime? NgayNhap
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieutrathuocKholeVekhochanChitiet.Columns.NgayNhap);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.NgayNhap, value);
			}
		}

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x06003823 RID: 14371 RVA: 0x000DA710 File Offset: 0x000D8910
		// (set) Token: 0x06003824 RID: 14372 RVA: 0x000DA72D File Offset: 0x000D892D
		[Bindable(true)]
		[XmlAttribute("SoDky")]
		public string SoDky
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochanChitiet.Columns.SoDky);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.SoDky, value);
			}
		}

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x06003825 RID: 14373 RVA: 0x000DA740 File Offset: 0x000D8940
		// (set) Token: 0x06003826 RID: 14374 RVA: 0x000DA75D File Offset: 0x000D895D
		[Bindable(true)]
		[XmlAttribute("SoQdinhthau")]
		public string SoQdinhthau
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochanChitiet.Columns.SoQdinhthau);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochanChitiet.Columns.SoQdinhthau, value);
			}
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x000DA770 File Offset: 0x000D8970
		public static void Insert(long varIdPhieu, DateTime varNgayHethan, int varIdThuoc, decimal varGiaNhap, decimal varGiaBan, decimal? varDonGia, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, int varSoLuong, string varSoLo, int? varChietKhau, decimal varThanhTien, decimal varVat, long? varIdThuockho, long? varIdChuyen, string varMaNhacungcap, string varKieuThuocvattu, short? varThangDu, decimal? varGiaBhyt, DateTime? varNgayNhap, string varSoDky, string varSoQdinhthau)
		{
			TPhieutrathuocKholeVekhochanChitiet tphieutrathuocKholeVekhochanChitiet = new TPhieutrathuocKholeVekhochanChitiet();
			tphieutrathuocKholeVekhochanChitiet.IdPhieu = varIdPhieu;
			tphieutrathuocKholeVekhochanChitiet.NgayHethan = varNgayHethan;
			tphieutrathuocKholeVekhochanChitiet.IdThuoc = varIdThuoc;
			tphieutrathuocKholeVekhochanChitiet.GiaNhap = varGiaNhap;
			tphieutrathuocKholeVekhochanChitiet.GiaBan = varGiaBan;
			tphieutrathuocKholeVekhochanChitiet.DonGia = varDonGia;
			tphieutrathuocKholeVekhochanChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			tphieutrathuocKholeVekhochanChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			tphieutrathuocKholeVekhochanChitiet.SoLuong = varSoLuong;
			tphieutrathuocKholeVekhochanChitiet.SoLo = varSoLo;
			tphieutrathuocKholeVekhochanChitiet.ChietKhau = varChietKhau;
			tphieutrathuocKholeVekhochanChitiet.ThanhTien = varThanhTien;
			tphieutrathuocKholeVekhochanChitiet.Vat = varVat;
			tphieutrathuocKholeVekhochanChitiet.IdThuockho = varIdThuockho;
			tphieutrathuocKholeVekhochanChitiet.IdChuyen = varIdChuyen;
			tphieutrathuocKholeVekhochanChitiet.MaNhacungcap = varMaNhacungcap;
			tphieutrathuocKholeVekhochanChitiet.KieuThuocvattu = varKieuThuocvattu;
			tphieutrathuocKholeVekhochanChitiet.ThangDu = varThangDu;
			tphieutrathuocKholeVekhochanChitiet.GiaBhyt = varGiaBhyt;
			tphieutrathuocKholeVekhochanChitiet.NgayNhap = varNgayNhap;
			tphieutrathuocKholeVekhochanChitiet.SoDky = varSoDky;
			tphieutrathuocKholeVekhochanChitiet.SoQdinhthau = varSoQdinhthau;
			if (HttpContext.Current != null)
			{
				tphieutrathuocKholeVekhochanChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieutrathuocKholeVekhochanChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x000DA888 File Offset: 0x000D8A88
		public static void Update(long varIdPhieuChitiet, long varIdPhieu, DateTime varNgayHethan, int varIdThuoc, decimal varGiaNhap, decimal varGiaBan, decimal? varDonGia, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, int varSoLuong, string varSoLo, int? varChietKhau, decimal varThanhTien, decimal varVat, long? varIdThuockho, long? varIdChuyen, string varMaNhacungcap, string varKieuThuocvattu, short? varThangDu, decimal? varGiaBhyt, DateTime? varNgayNhap, string varSoDky, string varSoQdinhthau)
		{
			TPhieutrathuocKholeVekhochanChitiet tphieutrathuocKholeVekhochanChitiet = new TPhieutrathuocKholeVekhochanChitiet();
			tphieutrathuocKholeVekhochanChitiet.IdPhieuChitiet = varIdPhieuChitiet;
			tphieutrathuocKholeVekhochanChitiet.IdPhieu = varIdPhieu;
			tphieutrathuocKholeVekhochanChitiet.NgayHethan = varNgayHethan;
			tphieutrathuocKholeVekhochanChitiet.IdThuoc = varIdThuoc;
			tphieutrathuocKholeVekhochanChitiet.GiaNhap = varGiaNhap;
			tphieutrathuocKholeVekhochanChitiet.GiaBan = varGiaBan;
			tphieutrathuocKholeVekhochanChitiet.DonGia = varDonGia;
			tphieutrathuocKholeVekhochanChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			tphieutrathuocKholeVekhochanChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			tphieutrathuocKholeVekhochanChitiet.SoLuong = varSoLuong;
			tphieutrathuocKholeVekhochanChitiet.SoLo = varSoLo;
			tphieutrathuocKholeVekhochanChitiet.ChietKhau = varChietKhau;
			tphieutrathuocKholeVekhochanChitiet.ThanhTien = varThanhTien;
			tphieutrathuocKholeVekhochanChitiet.Vat = varVat;
			tphieutrathuocKholeVekhochanChitiet.IdThuockho = varIdThuockho;
			tphieutrathuocKholeVekhochanChitiet.IdChuyen = varIdChuyen;
			tphieutrathuocKholeVekhochanChitiet.MaNhacungcap = varMaNhacungcap;
			tphieutrathuocKholeVekhochanChitiet.KieuThuocvattu = varKieuThuocvattu;
			tphieutrathuocKholeVekhochanChitiet.ThangDu = varThangDu;
			tphieutrathuocKholeVekhochanChitiet.GiaBhyt = varGiaBhyt;
			tphieutrathuocKholeVekhochanChitiet.NgayNhap = varNgayNhap;
			tphieutrathuocKholeVekhochanChitiet.SoDky = varSoDky;
			tphieutrathuocKholeVekhochanChitiet.SoQdinhthau = varSoQdinhthau;
			tphieutrathuocKholeVekhochanChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieutrathuocKholeVekhochanChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieutrathuocKholeVekhochanChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06003829 RID: 14377 RVA: 0x000DA9B0 File Offset: 0x000D8BB0
		public static TableSchema.TableColumn IdPhieuChitietColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x0600382A RID: 14378 RVA: 0x000DA9D4 File Offset: 0x000D8BD4
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x0600382B RID: 14379 RVA: 0x000DA9F8 File Offset: 0x000D8BF8
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x0600382C RID: 14380 RVA: 0x000DAA1C File Offset: 0x000D8C1C
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x0600382D RID: 14381 RVA: 0x000DAA40 File Offset: 0x000D8C40
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x0600382E RID: 14382 RVA: 0x000DAA64 File Offset: 0x000D8C64
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x0600382F RID: 14383 RVA: 0x000DAA88 File Offset: 0x000D8C88
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x06003830 RID: 14384 RVA: 0x000DAAAC File Offset: 0x000D8CAC
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x06003831 RID: 14385 RVA: 0x000DAAD0 File Offset: 0x000D8CD0
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x06003832 RID: 14386 RVA: 0x000DAAF4 File Offset: 0x000D8CF4
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x06003833 RID: 14387 RVA: 0x000DAB18 File Offset: 0x000D8D18
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x06003834 RID: 14388 RVA: 0x000DAB3C File Offset: 0x000D8D3C
		public static TableSchema.TableColumn ChietKhauColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x06003835 RID: 14389 RVA: 0x000DAB60 File Offset: 0x000D8D60
		public static TableSchema.TableColumn ThanhTienColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x06003836 RID: 14390 RVA: 0x000DAB84 File Offset: 0x000D8D84
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x06003837 RID: 14391 RVA: 0x000DABA8 File Offset: 0x000D8DA8
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x06003838 RID: 14392 RVA: 0x000DABCC File Offset: 0x000D8DCC
		public static TableSchema.TableColumn IdChuyenColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x06003839 RID: 14393 RVA: 0x000DABF0 File Offset: 0x000D8DF0
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x0600383A RID: 14394 RVA: 0x000DAC14 File Offset: 0x000D8E14
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x0600383B RID: 14395 RVA: 0x000DAC38 File Offset: 0x000D8E38
		public static TableSchema.TableColumn ThangDuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x0600383C RID: 14396 RVA: 0x000DAC5C File Offset: 0x000D8E5C
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x0600383D RID: 14397 RVA: 0x000DAC80 File Offset: 0x000D8E80
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x0600383E RID: 14398 RVA: 0x000DACA4 File Offset: 0x000D8EA4
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x0600383F RID: 14399 RVA: 0x000DACC8 File Offset: 0x000D8EC8
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x000DACEC File Offset: 0x000D8EEC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x000DAD04 File Offset: 0x000D8F04
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x000DAD1C File Offset: 0x000D8F1C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x000DAD24 File Offset: 0x000D8F24
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003844 RID: 14404 RVA: 0x000DAD2D File Offset: 0x000D8F2D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003845 RID: 14405 RVA: 0x000DAD36 File Offset: 0x000D8F36
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x000DAD40 File Offset: 0x000D8F40
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003847 RID: 14407 RVA: 0x000DAD58 File Offset: 0x000D8F58
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003848 RID: 14408 RVA: 0x000DAD70 File Offset: 0x000D8F70
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003849 RID: 14409 RVA: 0x000DAD88 File Offset: 0x000D8F88
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600384A RID: 14410 RVA: 0x000DADA0 File Offset: 0x000D8FA0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x000DADB8 File Offset: 0x000D8FB8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600384C RID: 14412 RVA: 0x000DADCF File Offset: 0x000D8FCF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600384D RID: 14413 RVA: 0x000DADD7 File Offset: 0x000D8FD7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600384E RID: 14414 RVA: 0x000DADDF File Offset: 0x000D8FDF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600384F RID: 14415 RVA: 0x000DADE8 File Offset: 0x000D8FE8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x000DAE00 File Offset: 0x000D9000
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x000DAE18 File Offset: 0x000D9018
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x000DAE30 File Offset: 0x000D9030
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x000DAE47 File Offset: 0x000D9047
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x000DAE54 File Offset: 0x000D9054
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x000DAE6C File Offset: 0x000D906C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003856 RID: 14422 RVA: 0x000DAE84 File Offset: 0x000D9084
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x000DAE9C File Offset: 0x000D909C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003858 RID: 14424 RVA: 0x000DAEB4 File Offset: 0x000D90B4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x000DAECC File Offset: 0x000D90CC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x000DAED8 File Offset: 0x000D90D8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x000DAEEF File Offset: 0x000D90EF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x000DAEF8 File Offset: 0x000D90F8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600385D RID: 14429 RVA: 0x000DAF04 File Offset: 0x000D9104
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600385E RID: 14430 RVA: 0x000DAF1B File Offset: 0x000D911B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600385F RID: 14431 RVA: 0x000DAF23 File Offset: 0x000D9123
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x000DAF2B File Offset: 0x000D912B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x000DAF34 File Offset: 0x000D9134
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x000DAF4B File Offset: 0x000D914B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x000DAF54 File Offset: 0x000D9154
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x000DAF6B File Offset: 0x000D916B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x000DAF74 File Offset: 0x000D9174
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x000DAF8C File Offset: 0x000D918C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x000DAFA4 File Offset: 0x000D91A4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001DC RID: 476
		public struct Columns
		{
			// Token: 0x040009E4 RID: 2532
			public static string IdPhieuChitiet = "id_phieu_chitiet";

			// Token: 0x040009E5 RID: 2533
			public static string IdPhieu = "id_phieu";

			// Token: 0x040009E6 RID: 2534
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x040009E7 RID: 2535
			public static string IdThuoc = "id_thuoc";

			// Token: 0x040009E8 RID: 2536
			public static string GiaNhap = "gia_nhap";

			// Token: 0x040009E9 RID: 2537
			public static string GiaBan = "gia_ban";

			// Token: 0x040009EA RID: 2538
			public static string DonGia = "don_gia";

			// Token: 0x040009EB RID: 2539
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x040009EC RID: 2540
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x040009ED RID: 2541
			public static string SoLuong = "so_luong";

			// Token: 0x040009EE RID: 2542
			public static string SoLo = "so_lo";

			// Token: 0x040009EF RID: 2543
			public static string ChietKhau = "chiet_khau";

			// Token: 0x040009F0 RID: 2544
			public static string ThanhTien = "thanh_tien";

			// Token: 0x040009F1 RID: 2545
			public static string Vat = "vat";

			// Token: 0x040009F2 RID: 2546
			public static string IdThuockho = "id_thuockho";

			// Token: 0x040009F3 RID: 2547
			public static string IdChuyen = "id_chuyen";

			// Token: 0x040009F4 RID: 2548
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x040009F5 RID: 2549
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x040009F6 RID: 2550
			public static string ThangDu = "thang_du";

			// Token: 0x040009F7 RID: 2551
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x040009F8 RID: 2552
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x040009F9 RID: 2553
			public static string SoDky = "so_dky";

			// Token: 0x040009FA RID: 2554
			public static string SoQdinhthau = "so_qdinhthau";
		}
	}
}
