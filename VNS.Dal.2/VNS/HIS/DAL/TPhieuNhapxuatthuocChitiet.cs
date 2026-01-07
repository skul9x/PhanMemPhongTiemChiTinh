using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000267 RID: 615
	[Serializable]
	public class TPhieuNhapxuatthuocChitiet : ActiveRecord<TPhieuNhapxuatthuocChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004BFA RID: 19450 RVA: 0x0012FE30 File Offset: 0x0012E030
		public TPhieuNhapxuatthuocChitiet()
		{
			TPhieuNhapxuatthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004BFB RID: 19451 RVA: 0x0012FE4F File Offset: 0x0012E04F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004BFC RID: 19452 RVA: 0x0012FE5C File Offset: 0x0012E05C
		public TPhieuNhapxuatthuocChitiet(bool useDatabaseDefaults)
		{
			TPhieuNhapxuatthuocChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004BFD RID: 19453 RVA: 0x0012FE8E File Offset: 0x0012E08E
		public TPhieuNhapxuatthuocChitiet(object keyID)
		{
			TPhieuNhapxuatthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004BFE RID: 19454 RVA: 0x0012FEAE File Offset: 0x0012E0AE
		public TPhieuNhapxuatthuocChitiet(string columnName, object columnValue)
		{
			TPhieuNhapxuatthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004BFF RID: 19455 RVA: 0x0012FECF File Offset: 0x0012E0CF
		protected static void SetSQLProps()
		{
			TPhieuNhapxuatthuocChitiet.GetTableSchema();
		}

		// Token: 0x06004C00 RID: 19456 RVA: 0x0012FED8 File Offset: 0x0012E0D8
		public static Query CreateQuery()
		{
			return new Query(TPhieuNhapxuatthuocChitiet.Schema);
		}

		// Token: 0x170019B9 RID: 6585
		// (get) Token: 0x06004C01 RID: 19457 RVA: 0x0012FEF4 File Offset: 0x0012E0F4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieuNhapxuatthuocChitiet>.BaseSchema == null)
				{
					TPhieuNhapxuatthuocChitiet.SetSQLProps();
				}
				return RecordBase<TPhieuNhapxuatthuocChitiet>.BaseSchema;
			}
		}

		// Token: 0x06004C02 RID: 19458 RVA: 0x0012FF20 File Offset: 0x0012E120
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieuNhapxuatthuocChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieu_nhapxuatthuoc_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieuchitiet";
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
				tableColumn6.DefaultSetting = "((0))";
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
				tableColumn8.ColumnName = "thang_du";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((0))";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "so_luong";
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
				tableColumn10.ColumnName = "sluong_chia";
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
				tableColumn11.ColumnName = "so_lo";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 50;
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
				tableColumn13.ColumnName = "thanh_tien";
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
				tableColumn14.ColumnName = "vat";
				tableColumn14.DataType = DbType.Decimal;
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
				tableColumn17.MaxLength = 20;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "mota_them";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 200;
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
				tableColumn20.ColumnName = "co_BHYT";
				tableColumn20.DataType = DbType.Byte;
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
				tableColumn21.ColumnName = "gia_BHYT";
				tableColumn21.DataType = DbType.Decimal;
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
				tableColumn22.ColumnName = "gia_BHYT_cu";
				tableColumn22.DataType = DbType.Decimal;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "gia_phuthu_dungtuyen";
				tableColumn23.DataType = DbType.Decimal;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "gia_phuthu_traituyen";
				tableColumn24.DataType = DbType.Decimal;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ngay_nhap";
				tableColumn25.DataType = DbType.DateTime;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "so_dky";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 30;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "so_qdinhthau";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 30;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				RecordBase<TPhieuNhapxuatthuocChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieu_nhapxuatthuoc_chitiet", table);
			}
		}

		// Token: 0x170019BA RID: 6586
		// (get) Token: 0x06004C03 RID: 19459 RVA: 0x00130C94 File Offset: 0x0012EE94
		// (set) Token: 0x06004C04 RID: 19460 RVA: 0x00130CB1 File Offset: 0x0012EEB1
		[XmlAttribute("IdPhieuchitiet")]
		[Bindable(true)]
		public long IdPhieuchitiet
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet, value);
			}
		}

		// Token: 0x170019BB RID: 6587
		// (get) Token: 0x06004C05 RID: 19461 RVA: 0x00130CC8 File Offset: 0x0012EEC8
		// (set) Token: 0x06004C06 RID: 19462 RVA: 0x00130CE5 File Offset: 0x0012EEE5
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public long IdPhieu
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu, value);
			}
		}

		// Token: 0x170019BC RID: 6588
		// (get) Token: 0x06004C07 RID: 19463 RVA: 0x00130CFC File Offset: 0x0012EEFC
		// (set) Token: 0x06004C08 RID: 19464 RVA: 0x00130D19 File Offset: 0x0012EF19
		[XmlAttribute("NgayHethan")]
		[Bindable(true)]
		public DateTime NgayHethan
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuNhapxuatthuocChitiet.Columns.NgayHethan);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.NgayHethan, value);
			}
		}

		// Token: 0x170019BD RID: 6589
		// (get) Token: 0x06004C09 RID: 19465 RVA: 0x00130D30 File Offset: 0x0012EF30
		// (set) Token: 0x06004C0A RID: 19466 RVA: 0x00130D4D File Offset: 0x0012EF4D
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuNhapxuatthuocChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x170019BE RID: 6590
		// (get) Token: 0x06004C0B RID: 19467 RVA: 0x00130D64 File Offset: 0x0012EF64
		// (set) Token: 0x06004C0C RID: 19468 RVA: 0x00130D81 File Offset: 0x0012EF81
		[XmlAttribute("GiaNhap")]
		[Bindable(true)]
		public decimal GiaNhap
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieuNhapxuatthuocChitiet.Columns.GiaNhap);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.GiaNhap, value);
			}
		}

		// Token: 0x170019BF RID: 6591
		// (get) Token: 0x06004C0D RID: 19469 RVA: 0x00130D98 File Offset: 0x0012EF98
		// (set) Token: 0x06004C0E RID: 19470 RVA: 0x00130DB5 File Offset: 0x0012EFB5
		[XmlAttribute("GiaBan")]
		[Bindable(true)]
		public decimal GiaBan
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieuNhapxuatthuocChitiet.Columns.GiaBan);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.GiaBan, value);
			}
		}

		// Token: 0x170019C0 RID: 6592
		// (get) Token: 0x06004C0F RID: 19471 RVA: 0x00130DCC File Offset: 0x0012EFCC
		// (set) Token: 0x06004C10 RID: 19472 RVA: 0x00130DE9 File Offset: 0x0012EFE9
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuocChitiet.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.DonGia, value);
			}
		}

		// Token: 0x170019C1 RID: 6593
		// (get) Token: 0x06004C11 RID: 19473 RVA: 0x00130E00 File Offset: 0x0012F000
		// (set) Token: 0x06004C12 RID: 19474 RVA: 0x00130E1D File Offset: 0x0012F01D
		[XmlAttribute("ThangDu")]
		[Bindable(true)]
		public short ThangDu
		{
			get
			{
				return base.GetColumnValue<short>(TPhieuNhapxuatthuocChitiet.Columns.ThangDu);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.ThangDu, value);
			}
		}

		// Token: 0x170019C2 RID: 6594
		// (get) Token: 0x06004C13 RID: 19475 RVA: 0x00130E34 File Offset: 0x0012F034
		// (set) Token: 0x06004C14 RID: 19476 RVA: 0x00130E51 File Offset: 0x0012F051
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public decimal? SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuocChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x170019C3 RID: 6595
		// (get) Token: 0x06004C15 RID: 19477 RVA: 0x00130E68 File Offset: 0x0012F068
		// (set) Token: 0x06004C16 RID: 19478 RVA: 0x00130E85 File Offset: 0x0012F085
		[XmlAttribute("SluongChia")]
		[Bindable(true)]
		public decimal? SluongChia
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuocChitiet.Columns.SluongChia);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.SluongChia, value);
			}
		}

		// Token: 0x170019C4 RID: 6596
		// (get) Token: 0x06004C17 RID: 19479 RVA: 0x00130E9C File Offset: 0x0012F09C
		// (set) Token: 0x06004C18 RID: 19480 RVA: 0x00130EB9 File Offset: 0x0012F0B9
		[XmlAttribute("SoLo")]
		[Bindable(true)]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuocChitiet.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.SoLo, value);
			}
		}

		// Token: 0x170019C5 RID: 6597
		// (get) Token: 0x06004C19 RID: 19481 RVA: 0x00130ECC File Offset: 0x0012F0CC
		// (set) Token: 0x06004C1A RID: 19482 RVA: 0x00130EE9 File Offset: 0x0012F0E9
		[XmlAttribute("ChietKhau")]
		[Bindable(true)]
		public decimal? ChietKhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuocChitiet.Columns.ChietKhau);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.ChietKhau, value);
			}
		}

		// Token: 0x170019C6 RID: 6598
		// (get) Token: 0x06004C1B RID: 19483 RVA: 0x00130F00 File Offset: 0x0012F100
		// (set) Token: 0x06004C1C RID: 19484 RVA: 0x00130F1D File Offset: 0x0012F11D
		[XmlAttribute("ThanhTien")]
		[Bindable(true)]
		public decimal? ThanhTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuocChitiet.Columns.ThanhTien);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.ThanhTien, value);
			}
		}

		// Token: 0x170019C7 RID: 6599
		// (get) Token: 0x06004C1D RID: 19485 RVA: 0x00130F34 File Offset: 0x0012F134
		// (set) Token: 0x06004C1E RID: 19486 RVA: 0x00130F51 File Offset: 0x0012F151
		[Bindable(true)]
		[XmlAttribute("Vat")]
		public decimal? Vat
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuocChitiet.Columns.Vat);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.Vat, value);
			}
		}

		// Token: 0x170019C8 RID: 6600
		// (get) Token: 0x06004C1F RID: 19487 RVA: 0x00130F68 File Offset: 0x0012F168
		// (set) Token: 0x06004C20 RID: 19488 RVA: 0x00130F85 File Offset: 0x0012F185
		[Bindable(true)]
		[XmlAttribute("IdThuockho")]
		public long? IdThuockho
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho, value);
			}
		}

		// Token: 0x170019C9 RID: 6601
		// (get) Token: 0x06004C21 RID: 19489 RVA: 0x00130F9C File Offset: 0x0012F19C
		// (set) Token: 0x06004C22 RID: 19490 RVA: 0x00130FB9 File Offset: 0x0012F1B9
		[Bindable(true)]
		[XmlAttribute("IdChuyen")]
		public long? IdChuyen
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuNhapxuatthuocChitiet.Columns.IdChuyen);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.IdChuyen, value);
			}
		}

		// Token: 0x170019CA RID: 6602
		// (get) Token: 0x06004C23 RID: 19491 RVA: 0x00130FD0 File Offset: 0x0012F1D0
		// (set) Token: 0x06004C24 RID: 19492 RVA: 0x00130FED File Offset: 0x0012F1ED
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap, value);
			}
		}

		// Token: 0x170019CB RID: 6603
		// (get) Token: 0x06004C25 RID: 19493 RVA: 0x00131000 File Offset: 0x0012F200
		// (set) Token: 0x06004C26 RID: 19494 RVA: 0x0013101D File Offset: 0x0012F21D
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuocChitiet.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.MotaThem, value);
			}
		}

		// Token: 0x170019CC RID: 6604
		// (get) Token: 0x06004C27 RID: 19495 RVA: 0x00131030 File Offset: 0x0012F230
		// (set) Token: 0x06004C28 RID: 19496 RVA: 0x0013104D File Offset: 0x0012F24D
		[XmlAttribute("KieuThuocvattu")]
		[Bindable(true)]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuocChitiet.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x170019CD RID: 6605
		// (get) Token: 0x06004C29 RID: 19497 RVA: 0x00131060 File Offset: 0x0012F260
		// (set) Token: 0x06004C2A RID: 19498 RVA: 0x0013107D File Offset: 0x0012F27D
		[XmlAttribute("CoBhyt")]
		[Bindable(true)]
		public byte? CoBhyt
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuNhapxuatthuocChitiet.Columns.CoBhyt);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.CoBhyt, value);
			}
		}

		// Token: 0x170019CE RID: 6606
		// (get) Token: 0x06004C2B RID: 19499 RVA: 0x00131094 File Offset: 0x0012F294
		// (set) Token: 0x06004C2C RID: 19500 RVA: 0x001310B1 File Offset: 0x0012F2B1
		[Bindable(true)]
		[XmlAttribute("GiaBhyt")]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x170019CF RID: 6607
		// (get) Token: 0x06004C2D RID: 19501 RVA: 0x001310C8 File Offset: 0x0012F2C8
		// (set) Token: 0x06004C2E RID: 19502 RVA: 0x001310E5 File Offset: 0x0012F2E5
		[XmlAttribute("GiaBhytCu")]
		[Bindable(true)]
		public decimal? GiaBhytCu
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuocChitiet.Columns.GiaBhytCu);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.GiaBhytCu, value);
			}
		}

		// Token: 0x170019D0 RID: 6608
		// (get) Token: 0x06004C2F RID: 19503 RVA: 0x001310FC File Offset: 0x0012F2FC
		// (set) Token: 0x06004C30 RID: 19504 RVA: 0x00131119 File Offset: 0x0012F319
		[Bindable(true)]
		[XmlAttribute("GiaPhuthuDungtuyen")]
		public decimal? GiaPhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen, value);
			}
		}

		// Token: 0x170019D1 RID: 6609
		// (get) Token: 0x06004C31 RID: 19505 RVA: 0x00131130 File Offset: 0x0012F330
		// (set) Token: 0x06004C32 RID: 19506 RVA: 0x0013114D File Offset: 0x0012F34D
		[XmlAttribute("GiaPhuthuTraituyen")]
		[Bindable(true)]
		public decimal? GiaPhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen, value);
			}
		}

		// Token: 0x170019D2 RID: 6610
		// (get) Token: 0x06004C33 RID: 19507 RVA: 0x00131164 File Offset: 0x0012F364
		// (set) Token: 0x06004C34 RID: 19508 RVA: 0x00131181 File Offset: 0x0012F381
		[Bindable(true)]
		[XmlAttribute("NgayNhap")]
		public DateTime? NgayNhap
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuNhapxuatthuocChitiet.Columns.NgayNhap);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.NgayNhap, value);
			}
		}

		// Token: 0x170019D3 RID: 6611
		// (get) Token: 0x06004C35 RID: 19509 RVA: 0x00131198 File Offset: 0x0012F398
		// (set) Token: 0x06004C36 RID: 19510 RVA: 0x001311B5 File Offset: 0x0012F3B5
		[Bindable(true)]
		[XmlAttribute("SoDky")]
		public string SoDky
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuocChitiet.Columns.SoDky);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.SoDky, value);
			}
		}

		// Token: 0x170019D4 RID: 6612
		// (get) Token: 0x06004C37 RID: 19511 RVA: 0x001311C8 File Offset: 0x0012F3C8
		// (set) Token: 0x06004C38 RID: 19512 RVA: 0x001311E5 File Offset: 0x0012F3E5
		[Bindable(true)]
		[XmlAttribute("SoQdinhthau")]
		public string SoQdinhthau
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau, value);
			}
		}

		// Token: 0x06004C39 RID: 19513 RVA: 0x001311F8 File Offset: 0x0012F3F8
		public static void Insert(long varIdPhieu, DateTime varNgayHethan, int varIdThuoc, decimal varGiaNhap, decimal varGiaBan, decimal? varDonGia, short varThangDu, decimal? varSoLuong, decimal? varSluongChia, string varSoLo, decimal? varChietKhau, decimal? varThanhTien, decimal? varVat, long? varIdThuockho, long? varIdChuyen, string varMaNhacungcap, string varMotaThem, string varKieuThuocvattu, byte? varCoBhyt, decimal? varGiaBhyt, decimal? varGiaBhytCu, decimal? varGiaPhuthuDungtuyen, decimal? varGiaPhuthuTraituyen, DateTime? varNgayNhap, string varSoDky, string varSoQdinhthau)
		{
			TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet = new TPhieuNhapxuatthuocChitiet();
			tphieuNhapxuatthuocChitiet.IdPhieu = varIdPhieu;
			tphieuNhapxuatthuocChitiet.NgayHethan = varNgayHethan;
			tphieuNhapxuatthuocChitiet.IdThuoc = varIdThuoc;
			tphieuNhapxuatthuocChitiet.GiaNhap = varGiaNhap;
			tphieuNhapxuatthuocChitiet.GiaBan = varGiaBan;
			tphieuNhapxuatthuocChitiet.DonGia = varDonGia;
			tphieuNhapxuatthuocChitiet.ThangDu = varThangDu;
			tphieuNhapxuatthuocChitiet.SoLuong = varSoLuong;
			tphieuNhapxuatthuocChitiet.SluongChia = varSluongChia;
			tphieuNhapxuatthuocChitiet.SoLo = varSoLo;
			tphieuNhapxuatthuocChitiet.ChietKhau = varChietKhau;
			tphieuNhapxuatthuocChitiet.ThanhTien = varThanhTien;
			tphieuNhapxuatthuocChitiet.Vat = varVat;
			tphieuNhapxuatthuocChitiet.IdThuockho = varIdThuockho;
			tphieuNhapxuatthuocChitiet.IdChuyen = varIdChuyen;
			tphieuNhapxuatthuocChitiet.MaNhacungcap = varMaNhacungcap;
			tphieuNhapxuatthuocChitiet.MotaThem = varMotaThem;
			tphieuNhapxuatthuocChitiet.KieuThuocvattu = varKieuThuocvattu;
			tphieuNhapxuatthuocChitiet.CoBhyt = varCoBhyt;
			tphieuNhapxuatthuocChitiet.GiaBhyt = varGiaBhyt;
			tphieuNhapxuatthuocChitiet.GiaBhytCu = varGiaBhytCu;
			tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen = varGiaPhuthuDungtuyen;
			tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen = varGiaPhuthuTraituyen;
			tphieuNhapxuatthuocChitiet.NgayNhap = varNgayNhap;
			tphieuNhapxuatthuocChitiet.SoDky = varSoDky;
			tphieuNhapxuatthuocChitiet.SoQdinhthau = varSoQdinhthau;
			if (HttpContext.Current != null)
			{
				tphieuNhapxuatthuocChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuNhapxuatthuocChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004C3A RID: 19514 RVA: 0x00131334 File Offset: 0x0012F534
		public static void Update(long varIdPhieuchitiet, long varIdPhieu, DateTime varNgayHethan, int varIdThuoc, decimal varGiaNhap, decimal varGiaBan, decimal? varDonGia, short varThangDu, decimal? varSoLuong, decimal? varSluongChia, string varSoLo, decimal? varChietKhau, decimal? varThanhTien, decimal? varVat, long? varIdThuockho, long? varIdChuyen, string varMaNhacungcap, string varMotaThem, string varKieuThuocvattu, byte? varCoBhyt, decimal? varGiaBhyt, decimal? varGiaBhytCu, decimal? varGiaPhuthuDungtuyen, decimal? varGiaPhuthuTraituyen, DateTime? varNgayNhap, string varSoDky, string varSoQdinhthau)
		{
			TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet = new TPhieuNhapxuatthuocChitiet();
			tphieuNhapxuatthuocChitiet.IdPhieuchitiet = varIdPhieuchitiet;
			tphieuNhapxuatthuocChitiet.IdPhieu = varIdPhieu;
			tphieuNhapxuatthuocChitiet.NgayHethan = varNgayHethan;
			tphieuNhapxuatthuocChitiet.IdThuoc = varIdThuoc;
			tphieuNhapxuatthuocChitiet.GiaNhap = varGiaNhap;
			tphieuNhapxuatthuocChitiet.GiaBan = varGiaBan;
			tphieuNhapxuatthuocChitiet.DonGia = varDonGia;
			tphieuNhapxuatthuocChitiet.ThangDu = varThangDu;
			tphieuNhapxuatthuocChitiet.SoLuong = varSoLuong;
			tphieuNhapxuatthuocChitiet.SluongChia = varSluongChia;
			tphieuNhapxuatthuocChitiet.SoLo = varSoLo;
			tphieuNhapxuatthuocChitiet.ChietKhau = varChietKhau;
			tphieuNhapxuatthuocChitiet.ThanhTien = varThanhTien;
			tphieuNhapxuatthuocChitiet.Vat = varVat;
			tphieuNhapxuatthuocChitiet.IdThuockho = varIdThuockho;
			tphieuNhapxuatthuocChitiet.IdChuyen = varIdChuyen;
			tphieuNhapxuatthuocChitiet.MaNhacungcap = varMaNhacungcap;
			tphieuNhapxuatthuocChitiet.MotaThem = varMotaThem;
			tphieuNhapxuatthuocChitiet.KieuThuocvattu = varKieuThuocvattu;
			tphieuNhapxuatthuocChitiet.CoBhyt = varCoBhyt;
			tphieuNhapxuatthuocChitiet.GiaBhyt = varGiaBhyt;
			tphieuNhapxuatthuocChitiet.GiaBhytCu = varGiaBhytCu;
			tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen = varGiaPhuthuDungtuyen;
			tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen = varGiaPhuthuTraituyen;
			tphieuNhapxuatthuocChitiet.NgayNhap = varNgayNhap;
			tphieuNhapxuatthuocChitiet.SoDky = varSoDky;
			tphieuNhapxuatthuocChitiet.SoQdinhthau = varSoQdinhthau;
			tphieuNhapxuatthuocChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieuNhapxuatthuocChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuNhapxuatthuocChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170019D5 RID: 6613
		// (get) Token: 0x06004C3B RID: 19515 RVA: 0x00131480 File Offset: 0x0012F680
		public static TableSchema.TableColumn IdPhieuchitietColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x170019D6 RID: 6614
		// (get) Token: 0x06004C3C RID: 19516 RVA: 0x001314A4 File Offset: 0x0012F6A4
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x170019D7 RID: 6615
		// (get) Token: 0x06004C3D RID: 19517 RVA: 0x001314C8 File Offset: 0x0012F6C8
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x170019D8 RID: 6616
		// (get) Token: 0x06004C3E RID: 19518 RVA: 0x001314EC File Offset: 0x0012F6EC
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x170019D9 RID: 6617
		// (get) Token: 0x06004C3F RID: 19519 RVA: 0x00131510 File Offset: 0x0012F710
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x170019DA RID: 6618
		// (get) Token: 0x06004C40 RID: 19520 RVA: 0x00131534 File Offset: 0x0012F734
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x170019DB RID: 6619
		// (get) Token: 0x06004C41 RID: 19521 RVA: 0x00131558 File Offset: 0x0012F758
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x170019DC RID: 6620
		// (get) Token: 0x06004C42 RID: 19522 RVA: 0x0013157C File Offset: 0x0012F77C
		public static TableSchema.TableColumn ThangDuColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x170019DD RID: 6621
		// (get) Token: 0x06004C43 RID: 19523 RVA: 0x001315A0 File Offset: 0x0012F7A0
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x170019DE RID: 6622
		// (get) Token: 0x06004C44 RID: 19524 RVA: 0x001315C4 File Offset: 0x0012F7C4
		public static TableSchema.TableColumn SluongChiaColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x170019DF RID: 6623
		// (get) Token: 0x06004C45 RID: 19525 RVA: 0x001315E8 File Offset: 0x0012F7E8
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x170019E0 RID: 6624
		// (get) Token: 0x06004C46 RID: 19526 RVA: 0x0013160C File Offset: 0x0012F80C
		public static TableSchema.TableColumn ChietKhauColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x170019E1 RID: 6625
		// (get) Token: 0x06004C47 RID: 19527 RVA: 0x00131630 File Offset: 0x0012F830
		public static TableSchema.TableColumn ThanhTienColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x170019E2 RID: 6626
		// (get) Token: 0x06004C48 RID: 19528 RVA: 0x00131654 File Offset: 0x0012F854
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x170019E3 RID: 6627
		// (get) Token: 0x06004C49 RID: 19529 RVA: 0x00131678 File Offset: 0x0012F878
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x170019E4 RID: 6628
		// (get) Token: 0x06004C4A RID: 19530 RVA: 0x0013169C File Offset: 0x0012F89C
		public static TableSchema.TableColumn IdChuyenColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x170019E5 RID: 6629
		// (get) Token: 0x06004C4B RID: 19531 RVA: 0x001316C0 File Offset: 0x0012F8C0
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x170019E6 RID: 6630
		// (get) Token: 0x06004C4C RID: 19532 RVA: 0x001316E4 File Offset: 0x0012F8E4
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x170019E7 RID: 6631
		// (get) Token: 0x06004C4D RID: 19533 RVA: 0x00131708 File Offset: 0x0012F908
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x170019E8 RID: 6632
		// (get) Token: 0x06004C4E RID: 19534 RVA: 0x0013172C File Offset: 0x0012F92C
		public static TableSchema.TableColumn CoBhytColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x170019E9 RID: 6633
		// (get) Token: 0x06004C4F RID: 19535 RVA: 0x00131750 File Offset: 0x0012F950
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x170019EA RID: 6634
		// (get) Token: 0x06004C50 RID: 19536 RVA: 0x00131774 File Offset: 0x0012F974
		public static TableSchema.TableColumn GiaBhytCuColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x170019EB RID: 6635
		// (get) Token: 0x06004C51 RID: 19537 RVA: 0x00131798 File Offset: 0x0012F998
		public static TableSchema.TableColumn GiaPhuthuDungtuyenColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x170019EC RID: 6636
		// (get) Token: 0x06004C52 RID: 19538 RVA: 0x001317BC File Offset: 0x0012F9BC
		public static TableSchema.TableColumn GiaPhuthuTraituyenColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x170019ED RID: 6637
		// (get) Token: 0x06004C53 RID: 19539 RVA: 0x001317E0 File Offset: 0x0012F9E0
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x170019EE RID: 6638
		// (get) Token: 0x06004C54 RID: 19540 RVA: 0x00131804 File Offset: 0x0012FA04
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x170019EF RID: 6639
		// (get) Token: 0x06004C55 RID: 19541 RVA: 0x00131828 File Offset: 0x0012FA28
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[26];
			}
		}

		// Token: 0x06004C56 RID: 19542 RVA: 0x0013184C File Offset: 0x0012FA4C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004C57 RID: 19543 RVA: 0x00131864 File Offset: 0x0012FA64
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004C58 RID: 19544 RVA: 0x0013187C File Offset: 0x0012FA7C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004C59 RID: 19545 RVA: 0x00131884 File Offset: 0x0012FA84
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004C5A RID: 19546 RVA: 0x0013188D File Offset: 0x0012FA8D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004C5B RID: 19547 RVA: 0x00131896 File Offset: 0x0012FA96
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004C5C RID: 19548 RVA: 0x001318A0 File Offset: 0x0012FAA0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004C5D RID: 19549 RVA: 0x001318B8 File Offset: 0x0012FAB8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004C5E RID: 19550 RVA: 0x001318D0 File Offset: 0x0012FAD0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004C5F RID: 19551 RVA: 0x001318E8 File Offset: 0x0012FAE8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004C60 RID: 19552 RVA: 0x00131900 File Offset: 0x0012FB00
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004C61 RID: 19553 RVA: 0x00131918 File Offset: 0x0012FB18
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004C62 RID: 19554 RVA: 0x0013192F File Offset: 0x0012FB2F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004C63 RID: 19555 RVA: 0x00131937 File Offset: 0x0012FB37
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004C64 RID: 19556 RVA: 0x0013193F File Offset: 0x0012FB3F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004C65 RID: 19557 RVA: 0x00131948 File Offset: 0x0012FB48
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004C66 RID: 19558 RVA: 0x00131960 File Offset: 0x0012FB60
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004C67 RID: 19559 RVA: 0x00131978 File Offset: 0x0012FB78
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004C68 RID: 19560 RVA: 0x00131990 File Offset: 0x0012FB90
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004C69 RID: 19561 RVA: 0x001319A7 File Offset: 0x0012FBA7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004C6A RID: 19562 RVA: 0x001319B4 File Offset: 0x0012FBB4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004C6B RID: 19563 RVA: 0x001319CC File Offset: 0x0012FBCC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004C6C RID: 19564 RVA: 0x001319E4 File Offset: 0x0012FBE4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004C6D RID: 19565 RVA: 0x001319FC File Offset: 0x0012FBFC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004C6E RID: 19566 RVA: 0x00131A14 File Offset: 0x0012FC14
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004C6F RID: 19567 RVA: 0x00131A2C File Offset: 0x0012FC2C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004C70 RID: 19568 RVA: 0x00131A38 File Offset: 0x0012FC38
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004C71 RID: 19569 RVA: 0x00131A4F File Offset: 0x0012FC4F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004C72 RID: 19570 RVA: 0x00131A58 File Offset: 0x0012FC58
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004C73 RID: 19571 RVA: 0x00131A64 File Offset: 0x0012FC64
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004C74 RID: 19572 RVA: 0x00131A7B File Offset: 0x0012FC7B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004C75 RID: 19573 RVA: 0x00131A83 File Offset: 0x0012FC83
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004C76 RID: 19574 RVA: 0x00131A8B File Offset: 0x0012FC8B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004C77 RID: 19575 RVA: 0x00131A94 File Offset: 0x0012FC94
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004C78 RID: 19576 RVA: 0x00131AAB File Offset: 0x0012FCAB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004C79 RID: 19577 RVA: 0x00131AB4 File Offset: 0x0012FCB4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004C7A RID: 19578 RVA: 0x00131ACB File Offset: 0x0012FCCB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004C7B RID: 19579 RVA: 0x00131AD4 File Offset: 0x0012FCD4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004C7C RID: 19580 RVA: 0x00131AEC File Offset: 0x0012FCEC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004C7D RID: 19581 RVA: 0x00131B04 File Offset: 0x0012FD04
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000268 RID: 616
		public struct Columns
		{
			// Token: 0x04000DEF RID: 3567
			public static string IdPhieuchitiet = "id_phieuchitiet";

			// Token: 0x04000DF0 RID: 3568
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000DF1 RID: 3569
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000DF2 RID: 3570
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000DF3 RID: 3571
			public static string GiaNhap = "gia_nhap";

			// Token: 0x04000DF4 RID: 3572
			public static string GiaBan = "gia_ban";

			// Token: 0x04000DF5 RID: 3573
			public static string DonGia = "don_gia";

			// Token: 0x04000DF6 RID: 3574
			public static string ThangDu = "thang_du";

			// Token: 0x04000DF7 RID: 3575
			public static string SoLuong = "so_luong";

			// Token: 0x04000DF8 RID: 3576
			public static string SluongChia = "sluong_chia";

			// Token: 0x04000DF9 RID: 3577
			public static string SoLo = "so_lo";

			// Token: 0x04000DFA RID: 3578
			public static string ChietKhau = "chiet_khau";

			// Token: 0x04000DFB RID: 3579
			public static string ThanhTien = "thanh_tien";

			// Token: 0x04000DFC RID: 3580
			public static string Vat = "vat";

			// Token: 0x04000DFD RID: 3581
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000DFE RID: 3582
			public static string IdChuyen = "id_chuyen";

			// Token: 0x04000DFF RID: 3583
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04000E00 RID: 3584
			public static string MotaThem = "mota_them";

			// Token: 0x04000E01 RID: 3585
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000E02 RID: 3586
			public static string CoBhyt = "co_BHYT";

			// Token: 0x04000E03 RID: 3587
			public static string GiaBhyt = "gia_BHYT";

			// Token: 0x04000E04 RID: 3588
			public static string GiaBhytCu = "gia_BHYT_cu";

			// Token: 0x04000E05 RID: 3589
			public static string GiaPhuthuDungtuyen = "gia_phuthu_dungtuyen";

			// Token: 0x04000E06 RID: 3590
			public static string GiaPhuthuTraituyen = "gia_phuthu_traituyen";

			// Token: 0x04000E07 RID: 3591
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04000E08 RID: 3592
			public static string SoDky = "so_dky";

			// Token: 0x04000E09 RID: 3593
			public static string SoQdinhthau = "so_qdinhthau";
		}
	}
}
