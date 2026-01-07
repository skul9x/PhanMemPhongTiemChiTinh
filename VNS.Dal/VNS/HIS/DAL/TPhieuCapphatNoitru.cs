using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001CC RID: 460
	[Serializable]
	public class TPhieuCapphatNoitru : ActiveRecord<TPhieuCapphatNoitru>, IActiveRecord, IRecordBase
	{
		// Token: 0x060035B0 RID: 13744 RVA: 0x000D0C4C File Offset: 0x000CEE4C
		public TPhieuCapphatNoitru()
		{
			TPhieuCapphatNoitru.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060035B1 RID: 13745 RVA: 0x000D0C6B File Offset: 0x000CEE6B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060035B2 RID: 13746 RVA: 0x000D0C78 File Offset: 0x000CEE78
		public TPhieuCapphatNoitru(bool useDatabaseDefaults)
		{
			TPhieuCapphatNoitru.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060035B3 RID: 13747 RVA: 0x000D0CAA File Offset: 0x000CEEAA
		public TPhieuCapphatNoitru(object keyID)
		{
			TPhieuCapphatNoitru.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060035B4 RID: 13748 RVA: 0x000D0CCA File Offset: 0x000CEECA
		public TPhieuCapphatNoitru(string columnName, object columnValue)
		{
			TPhieuCapphatNoitru.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060035B5 RID: 13749 RVA: 0x000D0CEB File Offset: 0x000CEEEB
		protected static void SetSQLProps()
		{
			TPhieuCapphatNoitru.GetTableSchema();
		}

		// Token: 0x060035B6 RID: 13750 RVA: 0x000D0CF4 File Offset: 0x000CEEF4
		public static Query CreateQuery()
		{
			return new Query(TPhieuCapphatNoitru.Schema);
		}

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x060035B7 RID: 13751 RVA: 0x000D0D10 File Offset: 0x000CEF10
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieuCapphatNoitru>.BaseSchema == null)
				{
					TPhieuCapphatNoitru.SetSQLProps();
				}
				return RecordBase<TPhieuCapphatNoitru>.BaseSchema;
			}
		}

		// Token: 0x060035B8 RID: 13752 RVA: 0x000D0D3C File Offset: 0x000CEF3C
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieuCapphatNoitru>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieu_capphat_noitru", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_capphat";
				tableColumn.DataType = DbType.Int32;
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
				tableColumn2.ColumnName = "tu_ngay";
				tableColumn2.DataType = DbType.DateTime;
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
				tableColumn3.ColumnName = "den_ngay";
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
				tableColumn4.ColumnName = "id_khoa_linh";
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
				tableColumn5.ColumnName = "id_kho_xuat";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "id_nhanvien";
				tableColumn6.DataType = DbType.Int32;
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
				tableColumn7.ColumnName = "id_nhanviencapphat";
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
				tableColumn8.ColumnName = "ngay_nhap";
				tableColumn8.DataType = DbType.DateTime;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "loai_phieu";
				tableColumn9.DataType = DbType.Byte;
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
				tableColumn10.ColumnName = "kieu_thuoc_vt";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 5;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "so_phieu";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 15;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ngay_xacnhan";
				tableColumn12.DataType = DbType.DateTime;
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
				tableColumn13.ColumnName = "nguoi_xacnhan";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 30;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ngay_tao";
				tableColumn14.DataType = DbType.DateTime;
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
				tableColumn15.ColumnName = "nguoi_tao";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 30;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ngay_sua";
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
				tableColumn17.ColumnName = "nguoi_sua";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 30;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "trang_thai";
				tableColumn18.DataType = DbType.Int16;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = false;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "((0))";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "mota_them";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 255;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "id_chot";
				tableColumn20.DataType = DbType.Int32;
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
				tableColumn21.ColumnName = "ngay_chot";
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
				tableColumn22.ColumnName = "nguoi_chot";
				tableColumn22.DataType = DbType.Int32;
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
				tableColumn23.ColumnName = "trangthai_chot";
				tableColumn23.DataType = DbType.Byte;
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
				tableColumn24.ColumnName = "nguoi_huychot";
				tableColumn24.DataType = DbType.Int32;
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
				tableColumn25.ColumnName = "ngay_huychot";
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
				tableColumn26.ColumnName = "lydo_huychot";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 255;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				RecordBase<TPhieuCapphatNoitru>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieu_capphat_noitru", table);
			}
		}

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x060035B9 RID: 13753 RVA: 0x000D1A3C File Offset: 0x000CFC3C
		// (set) Token: 0x060035BA RID: 13754 RVA: 0x000D1A59 File Offset: 0x000CFC59
		[XmlAttribute("IdCapphat")]
		[Bindable(true)]
		public int IdCapphat
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatNoitru.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdCapphat, value);
			}
		}

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x060035BB RID: 13755 RVA: 0x000D1A70 File Offset: 0x000CFC70
		// (set) Token: 0x060035BC RID: 13756 RVA: 0x000D1A8D File Offset: 0x000CFC8D
		[Bindable(true)]
		[XmlAttribute("TuNgay")]
		public DateTime TuNgay
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuCapphatNoitru.Columns.TuNgay);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.TuNgay, value);
			}
		}

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x060035BD RID: 13757 RVA: 0x000D1AA4 File Offset: 0x000CFCA4
		// (set) Token: 0x060035BE RID: 13758 RVA: 0x000D1AC1 File Offset: 0x000CFCC1
		[XmlAttribute("DenNgay")]
		[Bindable(true)]
		public DateTime DenNgay
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuCapphatNoitru.Columns.DenNgay);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.DenNgay, value);
			}
		}

		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x060035BF RID: 13759 RVA: 0x000D1AD8 File Offset: 0x000CFCD8
		// (set) Token: 0x060035C0 RID: 13760 RVA: 0x000D1AF5 File Offset: 0x000CFCF5
		[XmlAttribute("IdKhoaLinh")]
		[Bindable(true)]
		public int IdKhoaLinh
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatNoitru.Columns.IdKhoaLinh);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdKhoaLinh, value);
			}
		}

		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x060035C1 RID: 13761 RVA: 0x000D1B0C File Offset: 0x000CFD0C
		// (set) Token: 0x060035C2 RID: 13762 RVA: 0x000D1B29 File Offset: 0x000CFD29
		[XmlAttribute("IdKhoXuat")]
		[Bindable(true)]
		public int IdKhoXuat
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatNoitru.Columns.IdKhoXuat);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdKhoXuat, value);
			}
		}

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x060035C3 RID: 13763 RVA: 0x000D1B40 File Offset: 0x000CFD40
		// (set) Token: 0x060035C4 RID: 13764 RVA: 0x000D1B5D File Offset: 0x000CFD5D
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public int IdNhanvien
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatNoitru.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x060035C5 RID: 13765 RVA: 0x000D1B74 File Offset: 0x000CFD74
		// (set) Token: 0x060035C6 RID: 13766 RVA: 0x000D1B91 File Offset: 0x000CFD91
		[Bindable(true)]
		[XmlAttribute("IdNhanviencapphat")]
		public int? IdNhanviencapphat
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuCapphatNoitru.Columns.IdNhanviencapphat);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdNhanviencapphat, value);
			}
		}

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x060035C7 RID: 13767 RVA: 0x000D1BA8 File Offset: 0x000CFDA8
		// (set) Token: 0x060035C8 RID: 13768 RVA: 0x000D1BC5 File Offset: 0x000CFDC5
		[XmlAttribute("NgayNhap")]
		[Bindable(true)]
		public DateTime NgayNhap
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuCapphatNoitru.Columns.NgayNhap);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgayNhap, value);
			}
		}

		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x060035C9 RID: 13769 RVA: 0x000D1BDC File Offset: 0x000CFDDC
		// (set) Token: 0x060035CA RID: 13770 RVA: 0x000D1BF9 File Offset: 0x000CFDF9
		[Bindable(true)]
		[XmlAttribute("LoaiPhieu")]
		public byte? LoaiPhieu
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuCapphatNoitru.Columns.LoaiPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.LoaiPhieu, value);
			}
		}

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x060035CB RID: 13771 RVA: 0x000D1C10 File Offset: 0x000CFE10
		// (set) Token: 0x060035CC RID: 13772 RVA: 0x000D1C2D File Offset: 0x000CFE2D
		[Bindable(true)]
		[XmlAttribute("KieuThuocVt")]
		public string KieuThuocVt
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.KieuThuocVt);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.KieuThuocVt, value);
			}
		}

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x060035CD RID: 13773 RVA: 0x000D1C40 File Offset: 0x000CFE40
		// (set) Token: 0x060035CE RID: 13774 RVA: 0x000D1C5D File Offset: 0x000CFE5D
		[XmlAttribute("SoPhieu")]
		[Bindable(true)]
		public string SoPhieu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.SoPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.SoPhieu, value);
			}
		}

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x060035CF RID: 13775 RVA: 0x000D1C70 File Offset: 0x000CFE70
		// (set) Token: 0x060035D0 RID: 13776 RVA: 0x000D1C8D File Offset: 0x000CFE8D
		[XmlAttribute("NgayXacnhan")]
		[Bindable(true)]
		public DateTime? NgayXacnhan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatNoitru.Columns.NgayXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgayXacnhan, value);
			}
		}

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x060035D1 RID: 13777 RVA: 0x000D1CA4 File Offset: 0x000CFEA4
		// (set) Token: 0x060035D2 RID: 13778 RVA: 0x000D1CC1 File Offset: 0x000CFEC1
		[Bindable(true)]
		[XmlAttribute("NguoiXacnhan")]
		public string NguoiXacnhan
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.NguoiXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NguoiXacnhan, value);
			}
		}

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x060035D3 RID: 13779 RVA: 0x000D1CD4 File Offset: 0x000CFED4
		// (set) Token: 0x060035D4 RID: 13780 RVA: 0x000D1CF1 File Offset: 0x000CFEF1
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuCapphatNoitru.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x060035D5 RID: 13781 RVA: 0x000D1D08 File Offset: 0x000CFF08
		// (set) Token: 0x060035D6 RID: 13782 RVA: 0x000D1D25 File Offset: 0x000CFF25
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x060035D7 RID: 13783 RVA: 0x000D1D38 File Offset: 0x000CFF38
		// (set) Token: 0x060035D8 RID: 13784 RVA: 0x000D1D55 File Offset: 0x000CFF55
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatNoitru.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgaySua, value);
			}
		}

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x060035D9 RID: 13785 RVA: 0x000D1D6C File Offset: 0x000CFF6C
		// (set) Token: 0x060035DA RID: 13786 RVA: 0x000D1D89 File Offset: 0x000CFF89
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NguoiSua, value);
			}
		}

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x060035DB RID: 13787 RVA: 0x000D1D9C File Offset: 0x000CFF9C
		// (set) Token: 0x060035DC RID: 13788 RVA: 0x000D1DB9 File Offset: 0x000CFFB9
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public short TrangThai
		{
			get
			{
				return base.GetColumnValue<short>(TPhieuCapphatNoitru.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x060035DD RID: 13789 RVA: 0x000D1DD0 File Offset: 0x000CFFD0
		// (set) Token: 0x060035DE RID: 13790 RVA: 0x000D1DED File Offset: 0x000CFFED
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.MotaThem, value);
			}
		}

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x060035DF RID: 13791 RVA: 0x000D1E00 File Offset: 0x000D0000
		// (set) Token: 0x060035E0 RID: 13792 RVA: 0x000D1E1D File Offset: 0x000D001D
		[XmlAttribute("IdChot")]
		[Bindable(true)]
		public int? IdChot
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuCapphatNoitru.Columns.IdChot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdChot, value);
			}
		}

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x060035E1 RID: 13793 RVA: 0x000D1E34 File Offset: 0x000D0034
		// (set) Token: 0x060035E2 RID: 13794 RVA: 0x000D1E51 File Offset: 0x000D0051
		[Bindable(true)]
		[XmlAttribute("NgayChot")]
		public DateTime? NgayChot
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatNoitru.Columns.NgayChot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgayChot, value);
			}
		}

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x060035E3 RID: 13795 RVA: 0x000D1E68 File Offset: 0x000D0068
		// (set) Token: 0x060035E4 RID: 13796 RVA: 0x000D1E85 File Offset: 0x000D0085
		[XmlAttribute("NguoiChot")]
		[Bindable(true)]
		public int? NguoiChot
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuCapphatNoitru.Columns.NguoiChot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NguoiChot, value);
			}
		}

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x060035E5 RID: 13797 RVA: 0x000D1E9C File Offset: 0x000D009C
		// (set) Token: 0x060035E6 RID: 13798 RVA: 0x000D1EB9 File Offset: 0x000D00B9
		[XmlAttribute("TrangthaiChot")]
		[Bindable(true)]
		public byte? TrangthaiChot
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuCapphatNoitru.Columns.TrangthaiChot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.TrangthaiChot, value);
			}
		}

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x060035E7 RID: 13799 RVA: 0x000D1ED0 File Offset: 0x000D00D0
		// (set) Token: 0x060035E8 RID: 13800 RVA: 0x000D1EED File Offset: 0x000D00ED
		[Bindable(true)]
		[XmlAttribute("NguoiHuychot")]
		public int? NguoiHuychot
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuCapphatNoitru.Columns.NguoiHuychot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NguoiHuychot, value);
			}
		}

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x060035E9 RID: 13801 RVA: 0x000D1F04 File Offset: 0x000D0104
		// (set) Token: 0x060035EA RID: 13802 RVA: 0x000D1F21 File Offset: 0x000D0121
		[Bindable(true)]
		[XmlAttribute("NgayHuychot")]
		public DateTime? NgayHuychot
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatNoitru.Columns.NgayHuychot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgayHuychot, value);
			}
		}

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x060035EB RID: 13803 RVA: 0x000D1F38 File Offset: 0x000D0138
		// (set) Token: 0x060035EC RID: 13804 RVA: 0x000D1F55 File Offset: 0x000D0155
		[Bindable(true)]
		[XmlAttribute("LydoHuychot")]
		public string LydoHuychot
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.LydoHuychot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.LydoHuychot, value);
			}
		}

		// Token: 0x060035ED RID: 13805 RVA: 0x000D1F68 File Offset: 0x000D0168
		public static void Insert(DateTime varTuNgay, DateTime varDenNgay, int varIdKhoaLinh, int varIdKhoXuat, int varIdNhanvien, int? varIdNhanviencapphat, DateTime varNgayNhap, byte? varLoaiPhieu, string varKieuThuocVt, string varSoPhieu, DateTime? varNgayXacnhan, string varNguoiXacnhan, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, short varTrangThai, string varMotaThem, int? varIdChot, DateTime? varNgayChot, int? varNguoiChot, byte? varTrangthaiChot, int? varNguoiHuychot, DateTime? varNgayHuychot, string varLydoHuychot)
		{
			TPhieuCapphatNoitru tphieuCapphatNoitru = new TPhieuCapphatNoitru();
			tphieuCapphatNoitru.TuNgay = varTuNgay;
			tphieuCapphatNoitru.DenNgay = varDenNgay;
			tphieuCapphatNoitru.IdKhoaLinh = varIdKhoaLinh;
			tphieuCapphatNoitru.IdKhoXuat = varIdKhoXuat;
			tphieuCapphatNoitru.IdNhanvien = varIdNhanvien;
			tphieuCapphatNoitru.IdNhanviencapphat = varIdNhanviencapphat;
			tphieuCapphatNoitru.NgayNhap = varNgayNhap;
			tphieuCapphatNoitru.LoaiPhieu = varLoaiPhieu;
			tphieuCapphatNoitru.KieuThuocVt = varKieuThuocVt;
			tphieuCapphatNoitru.SoPhieu = varSoPhieu;
			tphieuCapphatNoitru.NgayXacnhan = varNgayXacnhan;
			tphieuCapphatNoitru.NguoiXacnhan = varNguoiXacnhan;
			tphieuCapphatNoitru.NgayTao = varNgayTao;
			tphieuCapphatNoitru.NguoiTao = varNguoiTao;
			tphieuCapphatNoitru.NgaySua = varNgaySua;
			tphieuCapphatNoitru.NguoiSua = varNguoiSua;
			tphieuCapphatNoitru.TrangThai = varTrangThai;
			tphieuCapphatNoitru.MotaThem = varMotaThem;
			tphieuCapphatNoitru.IdChot = varIdChot;
			tphieuCapphatNoitru.NgayChot = varNgayChot;
			tphieuCapphatNoitru.NguoiChot = varNguoiChot;
			tphieuCapphatNoitru.TrangthaiChot = varTrangthaiChot;
			tphieuCapphatNoitru.NguoiHuychot = varNguoiHuychot;
			tphieuCapphatNoitru.NgayHuychot = varNgayHuychot;
			tphieuCapphatNoitru.LydoHuychot = varLydoHuychot;
			if (HttpContext.Current != null)
			{
				tphieuCapphatNoitru.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuCapphatNoitru.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060035EE RID: 13806 RVA: 0x000D2098 File Offset: 0x000D0298
		public static void Update(int varIdCapphat, DateTime varTuNgay, DateTime varDenNgay, int varIdKhoaLinh, int varIdKhoXuat, int varIdNhanvien, int? varIdNhanviencapphat, DateTime varNgayNhap, byte? varLoaiPhieu, string varKieuThuocVt, string varSoPhieu, DateTime? varNgayXacnhan, string varNguoiXacnhan, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, short varTrangThai, string varMotaThem, int? varIdChot, DateTime? varNgayChot, int? varNguoiChot, byte? varTrangthaiChot, int? varNguoiHuychot, DateTime? varNgayHuychot, string varLydoHuychot)
		{
			TPhieuCapphatNoitru tphieuCapphatNoitru = new TPhieuCapphatNoitru();
			tphieuCapphatNoitru.IdCapphat = varIdCapphat;
			tphieuCapphatNoitru.TuNgay = varTuNgay;
			tphieuCapphatNoitru.DenNgay = varDenNgay;
			tphieuCapphatNoitru.IdKhoaLinh = varIdKhoaLinh;
			tphieuCapphatNoitru.IdKhoXuat = varIdKhoXuat;
			tphieuCapphatNoitru.IdNhanvien = varIdNhanvien;
			tphieuCapphatNoitru.IdNhanviencapphat = varIdNhanviencapphat;
			tphieuCapphatNoitru.NgayNhap = varNgayNhap;
			tphieuCapphatNoitru.LoaiPhieu = varLoaiPhieu;
			tphieuCapphatNoitru.KieuThuocVt = varKieuThuocVt;
			tphieuCapphatNoitru.SoPhieu = varSoPhieu;
			tphieuCapphatNoitru.NgayXacnhan = varNgayXacnhan;
			tphieuCapphatNoitru.NguoiXacnhan = varNguoiXacnhan;
			tphieuCapphatNoitru.NgayTao = varNgayTao;
			tphieuCapphatNoitru.NguoiTao = varNguoiTao;
			tphieuCapphatNoitru.NgaySua = varNgaySua;
			tphieuCapphatNoitru.NguoiSua = varNguoiSua;
			tphieuCapphatNoitru.TrangThai = varTrangThai;
			tphieuCapphatNoitru.MotaThem = varMotaThem;
			tphieuCapphatNoitru.IdChot = varIdChot;
			tphieuCapphatNoitru.NgayChot = varNgayChot;
			tphieuCapphatNoitru.NguoiChot = varNguoiChot;
			tphieuCapphatNoitru.TrangthaiChot = varTrangthaiChot;
			tphieuCapphatNoitru.NguoiHuychot = varNguoiHuychot;
			tphieuCapphatNoitru.NgayHuychot = varNgayHuychot;
			tphieuCapphatNoitru.LydoHuychot = varLydoHuychot;
			tphieuCapphatNoitru.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieuCapphatNoitru.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuCapphatNoitru.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x060035EF RID: 13807 RVA: 0x000D21DC File Offset: 0x000D03DC
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[0];
			}
		}

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x060035F0 RID: 13808 RVA: 0x000D2200 File Offset: 0x000D0400
		public static TableSchema.TableColumn TuNgayColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[1];
			}
		}

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x060035F1 RID: 13809 RVA: 0x000D2224 File Offset: 0x000D0424
		public static TableSchema.TableColumn DenNgayColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[2];
			}
		}

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x060035F2 RID: 13810 RVA: 0x000D2248 File Offset: 0x000D0448
		public static TableSchema.TableColumn IdKhoaLinhColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[3];
			}
		}

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x060035F3 RID: 13811 RVA: 0x000D226C File Offset: 0x000D046C
		public static TableSchema.TableColumn IdKhoXuatColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[4];
			}
		}

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x060035F4 RID: 13812 RVA: 0x000D2290 File Offset: 0x000D0490
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[5];
			}
		}

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x060035F5 RID: 13813 RVA: 0x000D22B4 File Offset: 0x000D04B4
		public static TableSchema.TableColumn IdNhanviencapphatColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[6];
			}
		}

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x060035F6 RID: 13814 RVA: 0x000D22D8 File Offset: 0x000D04D8
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[7];
			}
		}

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x060035F7 RID: 13815 RVA: 0x000D22FC File Offset: 0x000D04FC
		public static TableSchema.TableColumn LoaiPhieuColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[8];
			}
		}

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x060035F8 RID: 13816 RVA: 0x000D2320 File Offset: 0x000D0520
		public static TableSchema.TableColumn KieuThuocVtColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[9];
			}
		}

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x060035F9 RID: 13817 RVA: 0x000D2344 File Offset: 0x000D0544
		public static TableSchema.TableColumn SoPhieuColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[10];
			}
		}

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x060035FA RID: 13818 RVA: 0x000D2368 File Offset: 0x000D0568
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[11];
			}
		}

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x060035FB RID: 13819 RVA: 0x000D238C File Offset: 0x000D058C
		public static TableSchema.TableColumn NguoiXacnhanColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[12];
			}
		}

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x060035FC RID: 13820 RVA: 0x000D23B0 File Offset: 0x000D05B0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[13];
			}
		}

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x060035FD RID: 13821 RVA: 0x000D23D4 File Offset: 0x000D05D4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[14];
			}
		}

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x060035FE RID: 13822 RVA: 0x000D23F8 File Offset: 0x000D05F8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[15];
			}
		}

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x060035FF RID: 13823 RVA: 0x000D241C File Offset: 0x000D061C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[16];
			}
		}

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x06003600 RID: 13824 RVA: 0x000D2440 File Offset: 0x000D0640
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[17];
			}
		}

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06003601 RID: 13825 RVA: 0x000D2464 File Offset: 0x000D0664
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[18];
			}
		}

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06003602 RID: 13826 RVA: 0x000D2488 File Offset: 0x000D0688
		public static TableSchema.TableColumn IdChotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[19];
			}
		}

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06003603 RID: 13827 RVA: 0x000D24AC File Offset: 0x000D06AC
		public static TableSchema.TableColumn NgayChotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[20];
			}
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06003604 RID: 13828 RVA: 0x000D24D0 File Offset: 0x000D06D0
		public static TableSchema.TableColumn NguoiChotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[21];
			}
		}

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06003605 RID: 13829 RVA: 0x000D24F4 File Offset: 0x000D06F4
		public static TableSchema.TableColumn TrangthaiChotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[22];
			}
		}

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06003606 RID: 13830 RVA: 0x000D2518 File Offset: 0x000D0718
		public static TableSchema.TableColumn NguoiHuychotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[23];
			}
		}

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06003607 RID: 13831 RVA: 0x000D253C File Offset: 0x000D073C
		public static TableSchema.TableColumn NgayHuychotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[24];
			}
		}

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06003608 RID: 13832 RVA: 0x000D2560 File Offset: 0x000D0760
		public static TableSchema.TableColumn LydoHuychotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[25];
			}
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x000D2584 File Offset: 0x000D0784
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x000D259C File Offset: 0x000D079C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x000D25B4 File Offset: 0x000D07B4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x000D25BC File Offset: 0x000D07BC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x000D25C5 File Offset: 0x000D07C5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x000D25CE File Offset: 0x000D07CE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x000D25D8 File Offset: 0x000D07D8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x000D25F0 File Offset: 0x000D07F0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003611 RID: 13841 RVA: 0x000D2608 File Offset: 0x000D0808
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003612 RID: 13842 RVA: 0x000D2620 File Offset: 0x000D0820
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003613 RID: 13843 RVA: 0x000D2638 File Offset: 0x000D0838
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x000D2650 File Offset: 0x000D0850
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x000D2667 File Offset: 0x000D0867
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x000D266F File Offset: 0x000D086F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003617 RID: 13847 RVA: 0x000D2677 File Offset: 0x000D0877
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003618 RID: 13848 RVA: 0x000D2680 File Offset: 0x000D0880
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x000D2698 File Offset: 0x000D0898
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x000D26B0 File Offset: 0x000D08B0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x000D26C8 File Offset: 0x000D08C8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600361C RID: 13852 RVA: 0x000D26DF File Offset: 0x000D08DF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600361D RID: 13853 RVA: 0x000D26EC File Offset: 0x000D08EC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x000D2704 File Offset: 0x000D0904
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x000D271C File Offset: 0x000D091C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x000D2734 File Offset: 0x000D0934
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x000D274C File Offset: 0x000D094C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x000D2764 File Offset: 0x000D0964
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x000D2770 File Offset: 0x000D0970
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x000D2787 File Offset: 0x000D0987
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x000D2790 File Offset: 0x000D0990
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x000D279C File Offset: 0x000D099C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x000D27B3 File Offset: 0x000D09B3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x000D27BB File Offset: 0x000D09BB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x000D27C3 File Offset: 0x000D09C3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x000D27CC File Offset: 0x000D09CC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x000D27E3 File Offset: 0x000D09E3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x000D27EC File Offset: 0x000D09EC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x000D2803 File Offset: 0x000D0A03
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x000D280C File Offset: 0x000D0A0C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x000D2824 File Offset: 0x000D0A24
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x000D283C File Offset: 0x000D0A3C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001CD RID: 461
		public struct Columns
		{
			// Token: 0x0400096F RID: 2415
			public static string IdCapphat = "id_capphat";

			// Token: 0x04000970 RID: 2416
			public static string TuNgay = "tu_ngay";

			// Token: 0x04000971 RID: 2417
			public static string DenNgay = "den_ngay";

			// Token: 0x04000972 RID: 2418
			public static string IdKhoaLinh = "id_khoa_linh";

			// Token: 0x04000973 RID: 2419
			public static string IdKhoXuat = "id_kho_xuat";

			// Token: 0x04000974 RID: 2420
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000975 RID: 2421
			public static string IdNhanviencapphat = "id_nhanviencapphat";

			// Token: 0x04000976 RID: 2422
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04000977 RID: 2423
			public static string LoaiPhieu = "loai_phieu";

			// Token: 0x04000978 RID: 2424
			public static string KieuThuocVt = "kieu_thuoc_vt";

			// Token: 0x04000979 RID: 2425
			public static string SoPhieu = "so_phieu";

			// Token: 0x0400097A RID: 2426
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x0400097B RID: 2427
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x0400097C RID: 2428
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400097D RID: 2429
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400097E RID: 2430
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400097F RID: 2431
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000980 RID: 2432
			public static string TrangThai = "trang_thai";

			// Token: 0x04000981 RID: 2433
			public static string MotaThem = "mota_them";

			// Token: 0x04000982 RID: 2434
			public static string IdChot = "id_chot";

			// Token: 0x04000983 RID: 2435
			public static string NgayChot = "ngay_chot";

			// Token: 0x04000984 RID: 2436
			public static string NguoiChot = "nguoi_chot";

			// Token: 0x04000985 RID: 2437
			public static string TrangthaiChot = "trangthai_chot";

			// Token: 0x04000986 RID: 2438
			public static string NguoiHuychot = "nguoi_huychot";

			// Token: 0x04000987 RID: 2439
			public static string NgayHuychot = "ngay_huychot";

			// Token: 0x04000988 RID: 2440
			public static string LydoHuychot = "lydo_huychot";
		}
	}
}
