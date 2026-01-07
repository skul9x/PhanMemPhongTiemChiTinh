using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D3 RID: 467
	[Serializable]
	public class TPhieuNhapxuatthuocChitiet : ActiveRecord<TPhieuNhapxuatthuocChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x060036E5 RID: 14053 RVA: 0x000D5724 File Offset: 0x000D3924
		public TPhieuNhapxuatthuocChitiet()
		{
			TPhieuNhapxuatthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060036E6 RID: 14054 RVA: 0x000D5743 File Offset: 0x000D3943
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x000D5750 File Offset: 0x000D3950
		public TPhieuNhapxuatthuocChitiet(bool useDatabaseDefaults)
		{
			TPhieuNhapxuatthuocChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x000D5782 File Offset: 0x000D3982
		public TPhieuNhapxuatthuocChitiet(object keyID)
		{
			TPhieuNhapxuatthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060036E9 RID: 14057 RVA: 0x000D57A2 File Offset: 0x000D39A2
		public TPhieuNhapxuatthuocChitiet(string columnName, object columnValue)
		{
			TPhieuNhapxuatthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060036EA RID: 14058 RVA: 0x000D57C3 File Offset: 0x000D39C3
		protected static void SetSQLProps()
		{
			TPhieuNhapxuatthuocChitiet.GetTableSchema();
		}

		// Token: 0x060036EB RID: 14059 RVA: 0x000D57CC File Offset: 0x000D39CC
		public static Query CreateQuery()
		{
			return new Query(TPhieuNhapxuatthuocChitiet.Schema);
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x060036EC RID: 14060 RVA: 0x000D57E8 File Offset: 0x000D39E8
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

		// Token: 0x060036ED RID: 14061 RVA: 0x000D5814 File Offset: 0x000D3A14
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
				tableColumn9.DataType = DbType.Int32;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "sluong_chia";
				tableColumn10.DataType = DbType.Int32;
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

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x060036EE RID: 14062 RVA: 0x000D658C File Offset: 0x000D478C
		// (set) Token: 0x060036EF RID: 14063 RVA: 0x000D65A9 File Offset: 0x000D47A9
		[Bindable(true)]
		[XmlAttribute("IdPhieuchitiet")]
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

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x060036F0 RID: 14064 RVA: 0x000D65C0 File Offset: 0x000D47C0
		// (set) Token: 0x060036F1 RID: 14065 RVA: 0x000D65DD File Offset: 0x000D47DD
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

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x060036F2 RID: 14066 RVA: 0x000D65F4 File Offset: 0x000D47F4
		// (set) Token: 0x060036F3 RID: 14067 RVA: 0x000D6611 File Offset: 0x000D4811
		[Bindable(true)]
		[XmlAttribute("NgayHethan")]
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

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x060036F4 RID: 14068 RVA: 0x000D6628 File Offset: 0x000D4828
		// (set) Token: 0x060036F5 RID: 14069 RVA: 0x000D6645 File Offset: 0x000D4845
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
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

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x060036F6 RID: 14070 RVA: 0x000D665C File Offset: 0x000D485C
		// (set) Token: 0x060036F7 RID: 14071 RVA: 0x000D6679 File Offset: 0x000D4879
		[Bindable(true)]
		[XmlAttribute("GiaNhap")]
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

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x060036F8 RID: 14072 RVA: 0x000D6690 File Offset: 0x000D4890
		// (set) Token: 0x060036F9 RID: 14073 RVA: 0x000D66AD File Offset: 0x000D48AD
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

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x060036FA RID: 14074 RVA: 0x000D66C4 File Offset: 0x000D48C4
		// (set) Token: 0x060036FB RID: 14075 RVA: 0x000D66E1 File Offset: 0x000D48E1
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

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x060036FC RID: 14076 RVA: 0x000D66F8 File Offset: 0x000D48F8
		// (set) Token: 0x060036FD RID: 14077 RVA: 0x000D6715 File Offset: 0x000D4915
		[Bindable(true)]
		[XmlAttribute("ThangDu")]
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

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x060036FE RID: 14078 RVA: 0x000D672C File Offset: 0x000D492C
		// (set) Token: 0x060036FF RID: 14079 RVA: 0x000D6749 File Offset: 0x000D4949
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuNhapxuatthuocChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x06003700 RID: 14080 RVA: 0x000D6760 File Offset: 0x000D4960
		// (set) Token: 0x06003701 RID: 14081 RVA: 0x000D677D File Offset: 0x000D497D
		[XmlAttribute("SluongChia")]
		[Bindable(true)]
		public int? SluongChia
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuNhapxuatthuocChitiet.Columns.SluongChia);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuocChitiet.Columns.SluongChia, value);
			}
		}

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x06003702 RID: 14082 RVA: 0x000D6794 File Offset: 0x000D4994
		// (set) Token: 0x06003703 RID: 14083 RVA: 0x000D67B1 File Offset: 0x000D49B1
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

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x06003704 RID: 14084 RVA: 0x000D67C4 File Offset: 0x000D49C4
		// (set) Token: 0x06003705 RID: 14085 RVA: 0x000D67E1 File Offset: 0x000D49E1
		[Bindable(true)]
		[XmlAttribute("ChietKhau")]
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

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x06003706 RID: 14086 RVA: 0x000D67F8 File Offset: 0x000D49F8
		// (set) Token: 0x06003707 RID: 14087 RVA: 0x000D6815 File Offset: 0x000D4A15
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

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x06003708 RID: 14088 RVA: 0x000D682C File Offset: 0x000D4A2C
		// (set) Token: 0x06003709 RID: 14089 RVA: 0x000D6849 File Offset: 0x000D4A49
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

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x0600370A RID: 14090 RVA: 0x000D6860 File Offset: 0x000D4A60
		// (set) Token: 0x0600370B RID: 14091 RVA: 0x000D687D File Offset: 0x000D4A7D
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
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

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x0600370C RID: 14092 RVA: 0x000D6894 File Offset: 0x000D4A94
		// (set) Token: 0x0600370D RID: 14093 RVA: 0x000D68B1 File Offset: 0x000D4AB1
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

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x0600370E RID: 14094 RVA: 0x000D68C8 File Offset: 0x000D4AC8
		// (set) Token: 0x0600370F RID: 14095 RVA: 0x000D68E5 File Offset: 0x000D4AE5
		[Bindable(true)]
		[XmlAttribute("MaNhacungcap")]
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

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x06003710 RID: 14096 RVA: 0x000D68F8 File Offset: 0x000D4AF8
		// (set) Token: 0x06003711 RID: 14097 RVA: 0x000D6915 File Offset: 0x000D4B15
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

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x06003712 RID: 14098 RVA: 0x000D6928 File Offset: 0x000D4B28
		// (set) Token: 0x06003713 RID: 14099 RVA: 0x000D6945 File Offset: 0x000D4B45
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

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x06003714 RID: 14100 RVA: 0x000D6958 File Offset: 0x000D4B58
		// (set) Token: 0x06003715 RID: 14101 RVA: 0x000D6975 File Offset: 0x000D4B75
		[Bindable(true)]
		[XmlAttribute("CoBhyt")]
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

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x06003716 RID: 14102 RVA: 0x000D698C File Offset: 0x000D4B8C
		// (set) Token: 0x06003717 RID: 14103 RVA: 0x000D69A9 File Offset: 0x000D4BA9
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

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x06003718 RID: 14104 RVA: 0x000D69C0 File Offset: 0x000D4BC0
		// (set) Token: 0x06003719 RID: 14105 RVA: 0x000D69DD File Offset: 0x000D4BDD
		[Bindable(true)]
		[XmlAttribute("GiaBhytCu")]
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

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x0600371A RID: 14106 RVA: 0x000D69F4 File Offset: 0x000D4BF4
		// (set) Token: 0x0600371B RID: 14107 RVA: 0x000D6A11 File Offset: 0x000D4C11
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

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x0600371C RID: 14108 RVA: 0x000D6A28 File Offset: 0x000D4C28
		// (set) Token: 0x0600371D RID: 14109 RVA: 0x000D6A45 File Offset: 0x000D4C45
		[Bindable(true)]
		[XmlAttribute("GiaPhuthuTraituyen")]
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

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x0600371E RID: 14110 RVA: 0x000D6A5C File Offset: 0x000D4C5C
		// (set) Token: 0x0600371F RID: 14111 RVA: 0x000D6A79 File Offset: 0x000D4C79
		[XmlAttribute("NgayNhap")]
		[Bindable(true)]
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

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x06003720 RID: 14112 RVA: 0x000D6A90 File Offset: 0x000D4C90
		// (set) Token: 0x06003721 RID: 14113 RVA: 0x000D6AAD File Offset: 0x000D4CAD
		[XmlAttribute("SoDky")]
		[Bindable(true)]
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

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x06003722 RID: 14114 RVA: 0x000D6AC0 File Offset: 0x000D4CC0
		// (set) Token: 0x06003723 RID: 14115 RVA: 0x000D6ADD File Offset: 0x000D4CDD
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

		// Token: 0x06003724 RID: 14116 RVA: 0x000D6AF0 File Offset: 0x000D4CF0
		public static void Insert(long varIdPhieu, DateTime varNgayHethan, int varIdThuoc, decimal varGiaNhap, decimal varGiaBan, decimal? varDonGia, short varThangDu, int varSoLuong, int? varSluongChia, string varSoLo, decimal? varChietKhau, decimal? varThanhTien, decimal? varVat, long? varIdThuockho, long? varIdChuyen, string varMaNhacungcap, string varMotaThem, string varKieuThuocvattu, byte? varCoBhyt, decimal? varGiaBhyt, decimal? varGiaBhytCu, decimal? varGiaPhuthuDungtuyen, decimal? varGiaPhuthuTraituyen, DateTime? varNgayNhap, string varSoDky, string varSoQdinhthau)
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

		// Token: 0x06003725 RID: 14117 RVA: 0x000D6C2C File Offset: 0x000D4E2C
		public static void Update(long varIdPhieuchitiet, long varIdPhieu, DateTime varNgayHethan, int varIdThuoc, decimal varGiaNhap, decimal varGiaBan, decimal? varDonGia, short varThangDu, int varSoLuong, int? varSluongChia, string varSoLo, decimal? varChietKhau, decimal? varThanhTien, decimal? varVat, long? varIdThuockho, long? varIdChuyen, string varMaNhacungcap, string varMotaThem, string varKieuThuocvattu, byte? varCoBhyt, decimal? varGiaBhyt, decimal? varGiaBhytCu, decimal? varGiaPhuthuDungtuyen, decimal? varGiaPhuthuTraituyen, DateTime? varNgayNhap, string varSoDky, string varSoQdinhthau)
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

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x06003726 RID: 14118 RVA: 0x000D6D78 File Offset: 0x000D4F78
		public static TableSchema.TableColumn IdPhieuchitietColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x06003727 RID: 14119 RVA: 0x000D6D9C File Offset: 0x000D4F9C
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x06003728 RID: 14120 RVA: 0x000D6DC0 File Offset: 0x000D4FC0
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x06003729 RID: 14121 RVA: 0x000D6DE4 File Offset: 0x000D4FE4
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x0600372A RID: 14122 RVA: 0x000D6E08 File Offset: 0x000D5008
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x0600372B RID: 14123 RVA: 0x000D6E2C File Offset: 0x000D502C
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x0600372C RID: 14124 RVA: 0x000D6E50 File Offset: 0x000D5050
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x0600372D RID: 14125 RVA: 0x000D6E74 File Offset: 0x000D5074
		public static TableSchema.TableColumn ThangDuColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x0600372E RID: 14126 RVA: 0x000D6E98 File Offset: 0x000D5098
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x0600372F RID: 14127 RVA: 0x000D6EBC File Offset: 0x000D50BC
		public static TableSchema.TableColumn SluongChiaColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x06003730 RID: 14128 RVA: 0x000D6EE0 File Offset: 0x000D50E0
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06003731 RID: 14129 RVA: 0x000D6F04 File Offset: 0x000D5104
		public static TableSchema.TableColumn ChietKhauColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06003732 RID: 14130 RVA: 0x000D6F28 File Offset: 0x000D5128
		public static TableSchema.TableColumn ThanhTienColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06003733 RID: 14131 RVA: 0x000D6F4C File Offset: 0x000D514C
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06003734 RID: 14132 RVA: 0x000D6F70 File Offset: 0x000D5170
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06003735 RID: 14133 RVA: 0x000D6F94 File Offset: 0x000D5194
		public static TableSchema.TableColumn IdChuyenColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06003736 RID: 14134 RVA: 0x000D6FB8 File Offset: 0x000D51B8
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06003737 RID: 14135 RVA: 0x000D6FDC File Offset: 0x000D51DC
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06003738 RID: 14136 RVA: 0x000D7000 File Offset: 0x000D5200
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06003739 RID: 14137 RVA: 0x000D7024 File Offset: 0x000D5224
		public static TableSchema.TableColumn CoBhytColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x0600373A RID: 14138 RVA: 0x000D7048 File Offset: 0x000D5248
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x0600373B RID: 14139 RVA: 0x000D706C File Offset: 0x000D526C
		public static TableSchema.TableColumn GiaBhytCuColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x0600373C RID: 14140 RVA: 0x000D7090 File Offset: 0x000D5290
		public static TableSchema.TableColumn GiaPhuthuDungtuyenColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x0600373D RID: 14141 RVA: 0x000D70B4 File Offset: 0x000D52B4
		public static TableSchema.TableColumn GiaPhuthuTraituyenColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x0600373E RID: 14142 RVA: 0x000D70D8 File Offset: 0x000D52D8
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x0600373F RID: 14143 RVA: 0x000D70FC File Offset: 0x000D52FC
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x06003740 RID: 14144 RVA: 0x000D7120 File Offset: 0x000D5320
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return TPhieuNhapxuatthuocChitiet.Schema.Columns[26];
			}
		}

		// Token: 0x06003741 RID: 14145 RVA: 0x000D7144 File Offset: 0x000D5344
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003742 RID: 14146 RVA: 0x000D715C File Offset: 0x000D535C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003743 RID: 14147 RVA: 0x000D7174 File Offset: 0x000D5374
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003744 RID: 14148 RVA: 0x000D717C File Offset: 0x000D537C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003745 RID: 14149 RVA: 0x000D7185 File Offset: 0x000D5385
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003746 RID: 14150 RVA: 0x000D718E File Offset: 0x000D538E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003747 RID: 14151 RVA: 0x000D7198 File Offset: 0x000D5398
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003748 RID: 14152 RVA: 0x000D71B0 File Offset: 0x000D53B0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003749 RID: 14153 RVA: 0x000D71C8 File Offset: 0x000D53C8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600374A RID: 14154 RVA: 0x000D71E0 File Offset: 0x000D53E0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600374B RID: 14155 RVA: 0x000D71F8 File Offset: 0x000D53F8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600374C RID: 14156 RVA: 0x000D7210 File Offset: 0x000D5410
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x000D7227 File Offset: 0x000D5427
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x000D722F File Offset: 0x000D542F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x000D7237 File Offset: 0x000D5437
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003750 RID: 14160 RVA: 0x000D7240 File Offset: 0x000D5440
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003751 RID: 14161 RVA: 0x000D7258 File Offset: 0x000D5458
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003752 RID: 14162 RVA: 0x000D7270 File Offset: 0x000D5470
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003753 RID: 14163 RVA: 0x000D7288 File Offset: 0x000D5488
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003754 RID: 14164 RVA: 0x000D729F File Offset: 0x000D549F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003755 RID: 14165 RVA: 0x000D72AC File Offset: 0x000D54AC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003756 RID: 14166 RVA: 0x000D72C4 File Offset: 0x000D54C4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x000D72DC File Offset: 0x000D54DC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x000D72F4 File Offset: 0x000D54F4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003759 RID: 14169 RVA: 0x000D730C File Offset: 0x000D550C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x000D7324 File Offset: 0x000D5524
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600375B RID: 14171 RVA: 0x000D7330 File Offset: 0x000D5530
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600375C RID: 14172 RVA: 0x000D7347 File Offset: 0x000D5547
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600375D RID: 14173 RVA: 0x000D7350 File Offset: 0x000D5550
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x000D735C File Offset: 0x000D555C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x000D7373 File Offset: 0x000D5573
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x000D737B File Offset: 0x000D557B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x000D7383 File Offset: 0x000D5583
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x000D738C File Offset: 0x000D558C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x000D73A3 File Offset: 0x000D55A3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x000D73AC File Offset: 0x000D55AC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x000D73C3 File Offset: 0x000D55C3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003766 RID: 14182 RVA: 0x000D73CC File Offset: 0x000D55CC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003767 RID: 14183 RVA: 0x000D73E4 File Offset: 0x000D55E4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x000D73FC File Offset: 0x000D55FC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001D4 RID: 468
		public struct Columns
		{
			// Token: 0x040009B1 RID: 2481
			public static string IdPhieuchitiet = "id_phieuchitiet";

			// Token: 0x040009B2 RID: 2482
			public static string IdPhieu = "id_phieu";

			// Token: 0x040009B3 RID: 2483
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x040009B4 RID: 2484
			public static string IdThuoc = "id_thuoc";

			// Token: 0x040009B5 RID: 2485
			public static string GiaNhap = "gia_nhap";

			// Token: 0x040009B6 RID: 2486
			public static string GiaBan = "gia_ban";

			// Token: 0x040009B7 RID: 2487
			public static string DonGia = "don_gia";

			// Token: 0x040009B8 RID: 2488
			public static string ThangDu = "thang_du";

			// Token: 0x040009B9 RID: 2489
			public static string SoLuong = "so_luong";

			// Token: 0x040009BA RID: 2490
			public static string SluongChia = "sluong_chia";

			// Token: 0x040009BB RID: 2491
			public static string SoLo = "so_lo";

			// Token: 0x040009BC RID: 2492
			public static string ChietKhau = "chiet_khau";

			// Token: 0x040009BD RID: 2493
			public static string ThanhTien = "thanh_tien";

			// Token: 0x040009BE RID: 2494
			public static string Vat = "vat";

			// Token: 0x040009BF RID: 2495
			public static string IdThuockho = "id_thuockho";

			// Token: 0x040009C0 RID: 2496
			public static string IdChuyen = "id_chuyen";

			// Token: 0x040009C1 RID: 2497
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x040009C2 RID: 2498
			public static string MotaThem = "mota_them";

			// Token: 0x040009C3 RID: 2499
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x040009C4 RID: 2500
			public static string CoBhyt = "co_BHYT";

			// Token: 0x040009C5 RID: 2501
			public static string GiaBhyt = "gia_BHYT";

			// Token: 0x040009C6 RID: 2502
			public static string GiaBhytCu = "gia_BHYT_cu";

			// Token: 0x040009C7 RID: 2503
			public static string GiaPhuthuDungtuyen = "gia_phuthu_dungtuyen";

			// Token: 0x040009C8 RID: 2504
			public static string GiaPhuthuTraituyen = "gia_phuthu_traituyen";

			// Token: 0x040009C9 RID: 2505
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x040009CA RID: 2506
			public static string SoDky = "so_dky";

			// Token: 0x040009CB RID: 2507
			public static string SoQdinhthau = "so_qdinhthau";
		}
	}
}
