using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200026F RID: 623
	[Serializable]
	public class TPhieutrathuocKholeVekhochanChitiet : ActiveRecord<TPhieutrathuocKholeVekhochanChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004D05 RID: 19717 RVA: 0x00133D70 File Offset: 0x00131F70
		public TPhieutrathuocKholeVekhochanChitiet()
		{
			TPhieutrathuocKholeVekhochanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004D06 RID: 19718 RVA: 0x00133D8F File Offset: 0x00131F8F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004D07 RID: 19719 RVA: 0x00133D9C File Offset: 0x00131F9C
		public TPhieutrathuocKholeVekhochanChitiet(bool useDatabaseDefaults)
		{
			TPhieutrathuocKholeVekhochanChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004D08 RID: 19720 RVA: 0x00133DCE File Offset: 0x00131FCE
		public TPhieutrathuocKholeVekhochanChitiet(object keyID)
		{
			TPhieutrathuocKholeVekhochanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004D09 RID: 19721 RVA: 0x00133DEE File Offset: 0x00131FEE
		public TPhieutrathuocKholeVekhochanChitiet(string columnName, object columnValue)
		{
			TPhieutrathuocKholeVekhochanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004D0A RID: 19722 RVA: 0x00133E0F File Offset: 0x0013200F
		protected static void SetSQLProps()
		{
			TPhieutrathuocKholeVekhochanChitiet.GetTableSchema();
		}

		// Token: 0x06004D0B RID: 19723 RVA: 0x00133E18 File Offset: 0x00132018
		public static Query CreateQuery()
		{
			return new Query(TPhieutrathuocKholeVekhochanChitiet.Schema);
		}

		// Token: 0x17001A1B RID: 6683
		// (get) Token: 0x06004D0C RID: 19724 RVA: 0x00133E34 File Offset: 0x00132034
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

		// Token: 0x06004D0D RID: 19725 RVA: 0x00133E60 File Offset: 0x00132060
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

		// Token: 0x17001A1C RID: 6684
		// (get) Token: 0x06004D0E RID: 19726 RVA: 0x001349E0 File Offset: 0x00132BE0
		// (set) Token: 0x06004D0F RID: 19727 RVA: 0x001349FD File Offset: 0x00132BFD
		[Bindable(true)]
		[XmlAttribute("IdPhieuChitiet")]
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

		// Token: 0x17001A1D RID: 6685
		// (get) Token: 0x06004D10 RID: 19728 RVA: 0x00134A14 File Offset: 0x00132C14
		// (set) Token: 0x06004D11 RID: 19729 RVA: 0x00134A31 File Offset: 0x00132C31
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

		// Token: 0x17001A1E RID: 6686
		// (get) Token: 0x06004D12 RID: 19730 RVA: 0x00134A48 File Offset: 0x00132C48
		// (set) Token: 0x06004D13 RID: 19731 RVA: 0x00134A65 File Offset: 0x00132C65
		[XmlAttribute("NgayHethan")]
		[Bindable(true)]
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

		// Token: 0x17001A1F RID: 6687
		// (get) Token: 0x06004D14 RID: 19732 RVA: 0x00134A7C File Offset: 0x00132C7C
		// (set) Token: 0x06004D15 RID: 19733 RVA: 0x00134A99 File Offset: 0x00132C99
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

		// Token: 0x17001A20 RID: 6688
		// (get) Token: 0x06004D16 RID: 19734 RVA: 0x00134AB0 File Offset: 0x00132CB0
		// (set) Token: 0x06004D17 RID: 19735 RVA: 0x00134ACD File Offset: 0x00132CCD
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

		// Token: 0x17001A21 RID: 6689
		// (get) Token: 0x06004D18 RID: 19736 RVA: 0x00134AE4 File Offset: 0x00132CE4
		// (set) Token: 0x06004D19 RID: 19737 RVA: 0x00134B01 File Offset: 0x00132D01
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

		// Token: 0x17001A22 RID: 6690
		// (get) Token: 0x06004D1A RID: 19738 RVA: 0x00134B18 File Offset: 0x00132D18
		// (set) Token: 0x06004D1B RID: 19739 RVA: 0x00134B35 File Offset: 0x00132D35
		[XmlAttribute("DonGia")]
		[Bindable(true)]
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

		// Token: 0x17001A23 RID: 6691
		// (get) Token: 0x06004D1C RID: 19740 RVA: 0x00134B4C File Offset: 0x00132D4C
		// (set) Token: 0x06004D1D RID: 19741 RVA: 0x00134B69 File Offset: 0x00132D69
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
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

		// Token: 0x17001A24 RID: 6692
		// (get) Token: 0x06004D1E RID: 19742 RVA: 0x00134B80 File Offset: 0x00132D80
		// (set) Token: 0x06004D1F RID: 19743 RVA: 0x00134B9D File Offset: 0x00132D9D
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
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

		// Token: 0x17001A25 RID: 6693
		// (get) Token: 0x06004D20 RID: 19744 RVA: 0x00134BB4 File Offset: 0x00132DB4
		// (set) Token: 0x06004D21 RID: 19745 RVA: 0x00134BD1 File Offset: 0x00132DD1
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

		// Token: 0x17001A26 RID: 6694
		// (get) Token: 0x06004D22 RID: 19746 RVA: 0x00134BE8 File Offset: 0x00132DE8
		// (set) Token: 0x06004D23 RID: 19747 RVA: 0x00134C05 File Offset: 0x00132E05
		[XmlAttribute("SoLo")]
		[Bindable(true)]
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

		// Token: 0x17001A27 RID: 6695
		// (get) Token: 0x06004D24 RID: 19748 RVA: 0x00134C18 File Offset: 0x00132E18
		// (set) Token: 0x06004D25 RID: 19749 RVA: 0x00134C35 File Offset: 0x00132E35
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

		// Token: 0x17001A28 RID: 6696
		// (get) Token: 0x06004D26 RID: 19750 RVA: 0x00134C4C File Offset: 0x00132E4C
		// (set) Token: 0x06004D27 RID: 19751 RVA: 0x00134C69 File Offset: 0x00132E69
		[XmlAttribute("ThanhTien")]
		[Bindable(true)]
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

		// Token: 0x17001A29 RID: 6697
		// (get) Token: 0x06004D28 RID: 19752 RVA: 0x00134C80 File Offset: 0x00132E80
		// (set) Token: 0x06004D29 RID: 19753 RVA: 0x00134C9D File Offset: 0x00132E9D
		[Bindable(true)]
		[XmlAttribute("Vat")]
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

		// Token: 0x17001A2A RID: 6698
		// (get) Token: 0x06004D2A RID: 19754 RVA: 0x00134CB4 File Offset: 0x00132EB4
		// (set) Token: 0x06004D2B RID: 19755 RVA: 0x00134CD1 File Offset: 0x00132ED1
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

		// Token: 0x17001A2B RID: 6699
		// (get) Token: 0x06004D2C RID: 19756 RVA: 0x00134CE8 File Offset: 0x00132EE8
		// (set) Token: 0x06004D2D RID: 19757 RVA: 0x00134D05 File Offset: 0x00132F05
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

		// Token: 0x17001A2C RID: 6700
		// (get) Token: 0x06004D2E RID: 19758 RVA: 0x00134D1C File Offset: 0x00132F1C
		// (set) Token: 0x06004D2F RID: 19759 RVA: 0x00134D39 File Offset: 0x00132F39
		[Bindable(true)]
		[XmlAttribute("MaNhacungcap")]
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

		// Token: 0x17001A2D RID: 6701
		// (get) Token: 0x06004D30 RID: 19760 RVA: 0x00134D4C File Offset: 0x00132F4C
		// (set) Token: 0x06004D31 RID: 19761 RVA: 0x00134D69 File Offset: 0x00132F69
		[XmlAttribute("KieuThuocvattu")]
		[Bindable(true)]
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

		// Token: 0x17001A2E RID: 6702
		// (get) Token: 0x06004D32 RID: 19762 RVA: 0x00134D7C File Offset: 0x00132F7C
		// (set) Token: 0x06004D33 RID: 19763 RVA: 0x00134D99 File Offset: 0x00132F99
		[Bindable(true)]
		[XmlAttribute("ThangDu")]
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

		// Token: 0x17001A2F RID: 6703
		// (get) Token: 0x06004D34 RID: 19764 RVA: 0x00134DB0 File Offset: 0x00132FB0
		// (set) Token: 0x06004D35 RID: 19765 RVA: 0x00134DCD File Offset: 0x00132FCD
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

		// Token: 0x17001A30 RID: 6704
		// (get) Token: 0x06004D36 RID: 19766 RVA: 0x00134DE4 File Offset: 0x00132FE4
		// (set) Token: 0x06004D37 RID: 19767 RVA: 0x00134E01 File Offset: 0x00133001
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

		// Token: 0x17001A31 RID: 6705
		// (get) Token: 0x06004D38 RID: 19768 RVA: 0x00134E18 File Offset: 0x00133018
		// (set) Token: 0x06004D39 RID: 19769 RVA: 0x00134E35 File Offset: 0x00133035
		[XmlAttribute("SoDky")]
		[Bindable(true)]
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

		// Token: 0x17001A32 RID: 6706
		// (get) Token: 0x06004D3A RID: 19770 RVA: 0x00134E48 File Offset: 0x00133048
		// (set) Token: 0x06004D3B RID: 19771 RVA: 0x00134E65 File Offset: 0x00133065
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

		// Token: 0x06004D3C RID: 19772 RVA: 0x00134E78 File Offset: 0x00133078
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

		// Token: 0x06004D3D RID: 19773 RVA: 0x00134F90 File Offset: 0x00133190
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

		// Token: 0x17001A33 RID: 6707
		// (get) Token: 0x06004D3E RID: 19774 RVA: 0x001350B8 File Offset: 0x001332B8
		public static TableSchema.TableColumn IdPhieuChitietColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17001A34 RID: 6708
		// (get) Token: 0x06004D3F RID: 19775 RVA: 0x001350DC File Offset: 0x001332DC
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17001A35 RID: 6709
		// (get) Token: 0x06004D40 RID: 19776 RVA: 0x00135100 File Offset: 0x00133300
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17001A36 RID: 6710
		// (get) Token: 0x06004D41 RID: 19777 RVA: 0x00135124 File Offset: 0x00133324
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17001A37 RID: 6711
		// (get) Token: 0x06004D42 RID: 19778 RVA: 0x00135148 File Offset: 0x00133348
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17001A38 RID: 6712
		// (get) Token: 0x06004D43 RID: 19779 RVA: 0x0013516C File Offset: 0x0013336C
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17001A39 RID: 6713
		// (get) Token: 0x06004D44 RID: 19780 RVA: 0x00135190 File Offset: 0x00133390
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17001A3A RID: 6714
		// (get) Token: 0x06004D45 RID: 19781 RVA: 0x001351B4 File Offset: 0x001333B4
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17001A3B RID: 6715
		// (get) Token: 0x06004D46 RID: 19782 RVA: 0x001351D8 File Offset: 0x001333D8
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17001A3C RID: 6716
		// (get) Token: 0x06004D47 RID: 19783 RVA: 0x001351FC File Offset: 0x001333FC
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x17001A3D RID: 6717
		// (get) Token: 0x06004D48 RID: 19784 RVA: 0x00135220 File Offset: 0x00133420
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x17001A3E RID: 6718
		// (get) Token: 0x06004D49 RID: 19785 RVA: 0x00135244 File Offset: 0x00133444
		public static TableSchema.TableColumn ChietKhauColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x17001A3F RID: 6719
		// (get) Token: 0x06004D4A RID: 19786 RVA: 0x00135268 File Offset: 0x00133468
		public static TableSchema.TableColumn ThanhTienColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x17001A40 RID: 6720
		// (get) Token: 0x06004D4B RID: 19787 RVA: 0x0013528C File Offset: 0x0013348C
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x17001A41 RID: 6721
		// (get) Token: 0x06004D4C RID: 19788 RVA: 0x001352B0 File Offset: 0x001334B0
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17001A42 RID: 6722
		// (get) Token: 0x06004D4D RID: 19789 RVA: 0x001352D4 File Offset: 0x001334D4
		public static TableSchema.TableColumn IdChuyenColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17001A43 RID: 6723
		// (get) Token: 0x06004D4E RID: 19790 RVA: 0x001352F8 File Offset: 0x001334F8
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x17001A44 RID: 6724
		// (get) Token: 0x06004D4F RID: 19791 RVA: 0x0013531C File Offset: 0x0013351C
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x17001A45 RID: 6725
		// (get) Token: 0x06004D50 RID: 19792 RVA: 0x00135340 File Offset: 0x00133540
		public static TableSchema.TableColumn ThangDuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x17001A46 RID: 6726
		// (get) Token: 0x06004D51 RID: 19793 RVA: 0x00135364 File Offset: 0x00133564
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x17001A47 RID: 6727
		// (get) Token: 0x06004D52 RID: 19794 RVA: 0x00135388 File Offset: 0x00133588
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x17001A48 RID: 6728
		// (get) Token: 0x06004D53 RID: 19795 RVA: 0x001353AC File Offset: 0x001335AC
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x17001A49 RID: 6729
		// (get) Token: 0x06004D54 RID: 19796 RVA: 0x001353D0 File Offset: 0x001335D0
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochanChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x06004D55 RID: 19797 RVA: 0x001353F4 File Offset: 0x001335F4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004D56 RID: 19798 RVA: 0x0013540C File Offset: 0x0013360C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004D57 RID: 19799 RVA: 0x00135424 File Offset: 0x00133624
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004D58 RID: 19800 RVA: 0x0013542C File Offset: 0x0013362C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004D59 RID: 19801 RVA: 0x00135435 File Offset: 0x00133635
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004D5A RID: 19802 RVA: 0x0013543E File Offset: 0x0013363E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004D5B RID: 19803 RVA: 0x00135448 File Offset: 0x00133648
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004D5C RID: 19804 RVA: 0x00135460 File Offset: 0x00133660
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004D5D RID: 19805 RVA: 0x00135478 File Offset: 0x00133678
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004D5E RID: 19806 RVA: 0x00135490 File Offset: 0x00133690
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004D5F RID: 19807 RVA: 0x001354A8 File Offset: 0x001336A8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004D60 RID: 19808 RVA: 0x001354C0 File Offset: 0x001336C0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004D61 RID: 19809 RVA: 0x001354D7 File Offset: 0x001336D7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004D62 RID: 19810 RVA: 0x001354DF File Offset: 0x001336DF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004D63 RID: 19811 RVA: 0x001354E7 File Offset: 0x001336E7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004D64 RID: 19812 RVA: 0x001354F0 File Offset: 0x001336F0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004D65 RID: 19813 RVA: 0x00135508 File Offset: 0x00133708
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004D66 RID: 19814 RVA: 0x00135520 File Offset: 0x00133720
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004D67 RID: 19815 RVA: 0x00135538 File Offset: 0x00133738
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004D68 RID: 19816 RVA: 0x0013554F File Offset: 0x0013374F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004D69 RID: 19817 RVA: 0x0013555C File Offset: 0x0013375C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004D6A RID: 19818 RVA: 0x00135574 File Offset: 0x00133774
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004D6B RID: 19819 RVA: 0x0013558C File Offset: 0x0013378C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004D6C RID: 19820 RVA: 0x001355A4 File Offset: 0x001337A4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004D6D RID: 19821 RVA: 0x001355BC File Offset: 0x001337BC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004D6E RID: 19822 RVA: 0x001355D4 File Offset: 0x001337D4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004D6F RID: 19823 RVA: 0x001355E0 File Offset: 0x001337E0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004D70 RID: 19824 RVA: 0x001355F7 File Offset: 0x001337F7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004D71 RID: 19825 RVA: 0x00135600 File Offset: 0x00133800
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004D72 RID: 19826 RVA: 0x0013560C File Offset: 0x0013380C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004D73 RID: 19827 RVA: 0x00135623 File Offset: 0x00133823
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004D74 RID: 19828 RVA: 0x0013562B File Offset: 0x0013382B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004D75 RID: 19829 RVA: 0x00135633 File Offset: 0x00133833
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004D76 RID: 19830 RVA: 0x0013563C File Offset: 0x0013383C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004D77 RID: 19831 RVA: 0x00135653 File Offset: 0x00133853
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004D78 RID: 19832 RVA: 0x0013565C File Offset: 0x0013385C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004D79 RID: 19833 RVA: 0x00135673 File Offset: 0x00133873
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004D7A RID: 19834 RVA: 0x0013567C File Offset: 0x0013387C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004D7B RID: 19835 RVA: 0x00135694 File Offset: 0x00133894
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004D7C RID: 19836 RVA: 0x001356AC File Offset: 0x001338AC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000270 RID: 624
		public struct Columns
		{
			// Token: 0x04000E22 RID: 3618
			public static string IdPhieuChitiet = "id_phieu_chitiet";

			// Token: 0x04000E23 RID: 3619
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000E24 RID: 3620
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000E25 RID: 3621
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000E26 RID: 3622
			public static string GiaNhap = "gia_nhap";

			// Token: 0x04000E27 RID: 3623
			public static string GiaBan = "gia_ban";

			// Token: 0x04000E28 RID: 3624
			public static string DonGia = "don_gia";

			// Token: 0x04000E29 RID: 3625
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000E2A RID: 3626
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000E2B RID: 3627
			public static string SoLuong = "so_luong";

			// Token: 0x04000E2C RID: 3628
			public static string SoLo = "so_lo";

			// Token: 0x04000E2D RID: 3629
			public static string ChietKhau = "chiet_khau";

			// Token: 0x04000E2E RID: 3630
			public static string ThanhTien = "thanh_tien";

			// Token: 0x04000E2F RID: 3631
			public static string Vat = "vat";

			// Token: 0x04000E30 RID: 3632
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000E31 RID: 3633
			public static string IdChuyen = "id_chuyen";

			// Token: 0x04000E32 RID: 3634
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04000E33 RID: 3635
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000E34 RID: 3636
			public static string ThangDu = "thang_du";

			// Token: 0x04000E35 RID: 3637
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000E36 RID: 3638
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04000E37 RID: 3639
			public static string SoDky = "so_dky";

			// Token: 0x04000E38 RID: 3640
			public static string SoQdinhthau = "so_qdinhthau";
		}
	}
}
