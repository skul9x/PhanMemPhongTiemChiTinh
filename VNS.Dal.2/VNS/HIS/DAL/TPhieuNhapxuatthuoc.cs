using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000264 RID: 612
	[Serializable]
	public class TPhieuNhapxuatthuoc : ActiveRecord<TPhieuNhapxuatthuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004B52 RID: 19282 RVA: 0x0012D4E4 File Offset: 0x0012B6E4
		public TPhieuNhapxuatthuoc()
		{
			TPhieuNhapxuatthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004B53 RID: 19283 RVA: 0x0012D503 File Offset: 0x0012B703
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004B54 RID: 19284 RVA: 0x0012D510 File Offset: 0x0012B710
		public TPhieuNhapxuatthuoc(bool useDatabaseDefaults)
		{
			TPhieuNhapxuatthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004B55 RID: 19285 RVA: 0x0012D542 File Offset: 0x0012B742
		public TPhieuNhapxuatthuoc(object keyID)
		{
			TPhieuNhapxuatthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004B56 RID: 19286 RVA: 0x0012D562 File Offset: 0x0012B762
		public TPhieuNhapxuatthuoc(string columnName, object columnValue)
		{
			TPhieuNhapxuatthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004B57 RID: 19287 RVA: 0x0012D583 File Offset: 0x0012B783
		protected static void SetSQLProps()
		{
			TPhieuNhapxuatthuoc.GetTableSchema();
		}

		// Token: 0x06004B58 RID: 19288 RVA: 0x0012D58C File Offset: 0x0012B78C
		public static Query CreateQuery()
		{
			return new Query(TPhieuNhapxuatthuoc.Schema);
		}

		// Token: 0x1700196C RID: 6508
		// (get) Token: 0x06004B59 RID: 19289 RVA: 0x0012D5A8 File Offset: 0x0012B7A8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieuNhapxuatthuoc>.BaseSchema == null)
				{
					TPhieuNhapxuatthuoc.SetSQLProps();
				}
				return RecordBase<TPhieuNhapxuatthuoc>.BaseSchema;
			}
		}

		// Token: 0x06004B5A RID: 19290 RVA: 0x0012D5D4 File Offset: 0x0012B7D4
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieuNhapxuatthuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieu_nhapxuatthuoc", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn3.ColumnName = "so_hoadon";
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
				tableColumn4.ColumnName = "ngay_hoadon";
				tableColumn4.DataType = DbType.DateTime;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "(getdate())";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_khonhap";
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
				tableColumn6.ColumnName = "id_khoxuat";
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
				tableColumn7.ColumnName = "vat";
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
				tableColumn8.ColumnName = "ma_nhacungcap";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 20;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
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
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "nguoi_giao";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 100;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "nguoi_nhan";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 100;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nguoi_huy";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 100;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "id_nhanvien";
				tableColumn13.DataType = DbType.Int16;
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
				tableColumn14.ColumnName = "stt_hthi";
				tableColumn14.DataType = DbType.Byte;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "((1))";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "trang_thai";
				tableColumn15.DataType = DbType.Byte;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "((0))";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ngay_tao";
				tableColumn16.DataType = DbType.DateTime;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "(getdate())";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nguoi_tao";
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
				tableColumn18.ColumnName = "nguoi_sua";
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
				tableColumn19.ColumnName = "ngay_sua";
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
				tableColumn20.ColumnName = "tong_tien";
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
				tableColumn21.ColumnName = "loai_phieu";
				tableColumn21.DataType = DbType.Byte;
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
				tableColumn22.ColumnName = "ten_loaiphieu";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 50;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "id_nhanvien_xacnhan";
				tableColumn23.DataType = DbType.Int16;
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
				tableColumn24.ColumnName = "nguoi_xacnhan";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 50;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ngay_xacnhan";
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
				tableColumn26.ColumnName = "id_khoalinh";
				tableColumn26.DataType = DbType.Int16;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "kieu_thuocvattu";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 10;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "so_chungtu_kemtheo";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 30;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "phieu_vay";
				tableColumn29.DataType = DbType.Byte;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "tk_no";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 20;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "tk_co";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 20;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "du_tru";
				tableColumn32.DataType = DbType.Byte;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "hoidong_thanhly";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 1073741823;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "diadiem_thanhly";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 255;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "ykien_dexuat";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 255;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "thoigian_thanhly_tu";
				tableColumn36.DataType = DbType.DateTime;
				tableColumn36.MaxLength = 0;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "thoigian_thanhly_den";
				tableColumn37.DataType = DbType.DateTime;
				tableColumn37.MaxLength = 0;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "noi_tru";
				tableColumn38.DataType = DbType.Byte;
				tableColumn38.MaxLength = 0;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				RecordBase<TPhieuNhapxuatthuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieu_nhapxuatthuoc", table);
			}
		}

		// Token: 0x1700196D RID: 6509
		// (get) Token: 0x06004B5B RID: 19291 RVA: 0x0012E8BC File Offset: 0x0012CABC
		// (set) Token: 0x06004B5C RID: 19292 RVA: 0x0012E8D9 File Offset: 0x0012CAD9
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public long IdPhieu
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuNhapxuatthuoc.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.IdPhieu, value);
			}
		}

		// Token: 0x1700196E RID: 6510
		// (get) Token: 0x06004B5D RID: 19293 RVA: 0x0012E8F0 File Offset: 0x0012CAF0
		// (set) Token: 0x06004B5E RID: 19294 RVA: 0x0012E90D File Offset: 0x0012CB0D
		[XmlAttribute("MaPhieu")]
		[Bindable(true)]
		public string MaPhieu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.MaPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.MaPhieu, value);
			}
		}

		// Token: 0x1700196F RID: 6511
		// (get) Token: 0x06004B5F RID: 19295 RVA: 0x0012E920 File Offset: 0x0012CB20
		// (set) Token: 0x06004B60 RID: 19296 RVA: 0x0012E93D File Offset: 0x0012CB3D
		[XmlAttribute("SoHoadon")]
		[Bindable(true)]
		public string SoHoadon
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.SoHoadon);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.SoHoadon, value);
			}
		}

		// Token: 0x17001970 RID: 6512
		// (get) Token: 0x06004B61 RID: 19297 RVA: 0x0012E950 File Offset: 0x0012CB50
		// (set) Token: 0x06004B62 RID: 19298 RVA: 0x0012E96D File Offset: 0x0012CB6D
		[Bindable(true)]
		[XmlAttribute("NgayHoadon")]
		public DateTime NgayHoadon
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuNhapxuatthuoc.Columns.NgayHoadon);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.NgayHoadon, value);
			}
		}

		// Token: 0x17001971 RID: 6513
		// (get) Token: 0x06004B63 RID: 19299 RVA: 0x0012E984 File Offset: 0x0012CB84
		// (set) Token: 0x06004B64 RID: 19300 RVA: 0x0012E9A1 File Offset: 0x0012CBA1
		[XmlAttribute("IdKhonhap")]
		[Bindable(true)]
		public short? IdKhonhap
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuNhapxuatthuoc.Columns.IdKhonhap);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.IdKhonhap, value);
			}
		}

		// Token: 0x17001972 RID: 6514
		// (get) Token: 0x06004B65 RID: 19301 RVA: 0x0012E9B8 File Offset: 0x0012CBB8
		// (set) Token: 0x06004B66 RID: 19302 RVA: 0x0012E9D5 File Offset: 0x0012CBD5
		[XmlAttribute("IdKhoxuat")]
		[Bindable(true)]
		public short? IdKhoxuat
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuNhapxuatthuoc.Columns.IdKhoxuat);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.IdKhoxuat, value);
			}
		}

		// Token: 0x17001973 RID: 6515
		// (get) Token: 0x06004B67 RID: 19303 RVA: 0x0012E9EC File Offset: 0x0012CBEC
		// (set) Token: 0x06004B68 RID: 19304 RVA: 0x0012EA09 File Offset: 0x0012CC09
		[XmlAttribute("Vat")]
		[Bindable(true)]
		public decimal? Vat
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuoc.Columns.Vat);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.Vat, value);
			}
		}

		// Token: 0x17001974 RID: 6516
		// (get) Token: 0x06004B69 RID: 19305 RVA: 0x0012EA20 File Offset: 0x0012CC20
		// (set) Token: 0x06004B6A RID: 19306 RVA: 0x0012EA3D File Offset: 0x0012CC3D
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.MaNhacungcap);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.MaNhacungcap, value);
			}
		}

		// Token: 0x17001975 RID: 6517
		// (get) Token: 0x06004B6B RID: 19307 RVA: 0x0012EA50 File Offset: 0x0012CC50
		// (set) Token: 0x06004B6C RID: 19308 RVA: 0x0012EA6D File Offset: 0x0012CC6D
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.MotaThem, value);
			}
		}

		// Token: 0x17001976 RID: 6518
		// (get) Token: 0x06004B6D RID: 19309 RVA: 0x0012EA80 File Offset: 0x0012CC80
		// (set) Token: 0x06004B6E RID: 19310 RVA: 0x0012EA9D File Offset: 0x0012CC9D
		[XmlAttribute("NguoiGiao")]
		[Bindable(true)]
		public string NguoiGiao
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.NguoiGiao);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.NguoiGiao, value);
			}
		}

		// Token: 0x17001977 RID: 6519
		// (get) Token: 0x06004B6F RID: 19311 RVA: 0x0012EAB0 File Offset: 0x0012CCB0
		// (set) Token: 0x06004B70 RID: 19312 RVA: 0x0012EACD File Offset: 0x0012CCCD
		[XmlAttribute("NguoiNhan")]
		[Bindable(true)]
		public string NguoiNhan
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.NguoiNhan);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.NguoiNhan, value);
			}
		}

		// Token: 0x17001978 RID: 6520
		// (get) Token: 0x06004B71 RID: 19313 RVA: 0x0012EAE0 File Offset: 0x0012CCE0
		// (set) Token: 0x06004B72 RID: 19314 RVA: 0x0012EAFD File Offset: 0x0012CCFD
		[XmlAttribute("NguoiHuy")]
		[Bindable(true)]
		public string NguoiHuy
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.NguoiHuy);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.NguoiHuy, value);
			}
		}

		// Token: 0x17001979 RID: 6521
		// (get) Token: 0x06004B73 RID: 19315 RVA: 0x0012EB10 File Offset: 0x0012CD10
		// (set) Token: 0x06004B74 RID: 19316 RVA: 0x0012EB2D File Offset: 0x0012CD2D
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public short? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuNhapxuatthuoc.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x1700197A RID: 6522
		// (get) Token: 0x06004B75 RID: 19317 RVA: 0x0012EB44 File Offset: 0x0012CD44
		// (set) Token: 0x06004B76 RID: 19318 RVA: 0x0012EB61 File Offset: 0x0012CD61
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public byte? SttHthi
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuNhapxuatthuoc.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.SttHthi, value);
			}
		}

		// Token: 0x1700197B RID: 6523
		// (get) Token: 0x06004B77 RID: 19319 RVA: 0x0012EB78 File Offset: 0x0012CD78
		// (set) Token: 0x06004B78 RID: 19320 RVA: 0x0012EB95 File Offset: 0x0012CD95
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuNhapxuatthuoc.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700197C RID: 6524
		// (get) Token: 0x06004B79 RID: 19321 RVA: 0x0012EBAC File Offset: 0x0012CDAC
		// (set) Token: 0x06004B7A RID: 19322 RVA: 0x0012EBC9 File Offset: 0x0012CDC9
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuNhapxuatthuoc.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700197D RID: 6525
		// (get) Token: 0x06004B7B RID: 19323 RVA: 0x0012EBE0 File Offset: 0x0012CDE0
		// (set) Token: 0x06004B7C RID: 19324 RVA: 0x0012EBFD File Offset: 0x0012CDFD
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700197E RID: 6526
		// (get) Token: 0x06004B7D RID: 19325 RVA: 0x0012EC10 File Offset: 0x0012CE10
		// (set) Token: 0x06004B7E RID: 19326 RVA: 0x0012EC2D File Offset: 0x0012CE2D
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.NguoiSua, value);
			}
		}

		// Token: 0x1700197F RID: 6527
		// (get) Token: 0x06004B7F RID: 19327 RVA: 0x0012EC40 File Offset: 0x0012CE40
		// (set) Token: 0x06004B80 RID: 19328 RVA: 0x0012EC5D File Offset: 0x0012CE5D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuNhapxuatthuoc.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001980 RID: 6528
		// (get) Token: 0x06004B81 RID: 19329 RVA: 0x0012EC74 File Offset: 0x0012CE74
		// (set) Token: 0x06004B82 RID: 19330 RVA: 0x0012EC91 File Offset: 0x0012CE91
		[XmlAttribute("TongTien")]
		[Bindable(true)]
		public decimal? TongTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuNhapxuatthuoc.Columns.TongTien);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.TongTien, value);
			}
		}

		// Token: 0x17001981 RID: 6529
		// (get) Token: 0x06004B83 RID: 19331 RVA: 0x0012ECA8 File Offset: 0x0012CEA8
		// (set) Token: 0x06004B84 RID: 19332 RVA: 0x0012ECC5 File Offset: 0x0012CEC5
		[Bindable(true)]
		[XmlAttribute("LoaiPhieu")]
		public byte? LoaiPhieu
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuNhapxuatthuoc.Columns.LoaiPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.LoaiPhieu, value);
			}
		}

		// Token: 0x17001982 RID: 6530
		// (get) Token: 0x06004B85 RID: 19333 RVA: 0x0012ECDC File Offset: 0x0012CEDC
		// (set) Token: 0x06004B86 RID: 19334 RVA: 0x0012ECF9 File Offset: 0x0012CEF9
		[XmlAttribute("TenLoaiphieu")]
		[Bindable(true)]
		public string TenLoaiphieu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.TenLoaiphieu);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.TenLoaiphieu, value);
			}
		}

		// Token: 0x17001983 RID: 6531
		// (get) Token: 0x06004B87 RID: 19335 RVA: 0x0012ED0C File Offset: 0x0012CF0C
		// (set) Token: 0x06004B88 RID: 19336 RVA: 0x0012ED29 File Offset: 0x0012CF29
		[Bindable(true)]
		[XmlAttribute("IdNhanvienXacnhan")]
		public short? IdNhanvienXacnhan
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuNhapxuatthuoc.Columns.IdNhanvienXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.IdNhanvienXacnhan, value);
			}
		}

		// Token: 0x17001984 RID: 6532
		// (get) Token: 0x06004B89 RID: 19337 RVA: 0x0012ED40 File Offset: 0x0012CF40
		// (set) Token: 0x06004B8A RID: 19338 RVA: 0x0012ED5D File Offset: 0x0012CF5D
		[XmlAttribute("NguoiXacnhan")]
		[Bindable(true)]
		public string NguoiXacnhan
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan, value);
			}
		}

		// Token: 0x17001985 RID: 6533
		// (get) Token: 0x06004B8B RID: 19339 RVA: 0x0012ED70 File Offset: 0x0012CF70
		// (set) Token: 0x06004B8C RID: 19340 RVA: 0x0012ED8D File Offset: 0x0012CF8D
		[XmlAttribute("NgayXacnhan")]
		[Bindable(true)]
		public DateTime? NgayXacnhan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuNhapxuatthuoc.Columns.NgayXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.NgayXacnhan, value);
			}
		}

		// Token: 0x17001986 RID: 6534
		// (get) Token: 0x06004B8D RID: 19341 RVA: 0x0012EDA4 File Offset: 0x0012CFA4
		// (set) Token: 0x06004B8E RID: 19342 RVA: 0x0012EDC1 File Offset: 0x0012CFC1
		[XmlAttribute("IdKhoalinh")]
		[Bindable(true)]
		public short? IdKhoalinh
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuNhapxuatthuoc.Columns.IdKhoalinh);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.IdKhoalinh, value);
			}
		}

		// Token: 0x17001987 RID: 6535
		// (get) Token: 0x06004B8F RID: 19343 RVA: 0x0012EDD8 File Offset: 0x0012CFD8
		// (set) Token: 0x06004B90 RID: 19344 RVA: 0x0012EDF5 File Offset: 0x0012CFF5
		[Bindable(true)]
		[XmlAttribute("KieuThuocvattu")]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x17001988 RID: 6536
		// (get) Token: 0x06004B91 RID: 19345 RVA: 0x0012EE08 File Offset: 0x0012D008
		// (set) Token: 0x06004B92 RID: 19346 RVA: 0x0012EE25 File Offset: 0x0012D025
		[XmlAttribute("SoChungtuKemtheo")]
		[Bindable(true)]
		public string SoChungtuKemtheo
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.SoChungtuKemtheo);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.SoChungtuKemtheo, value);
			}
		}

		// Token: 0x17001989 RID: 6537
		// (get) Token: 0x06004B93 RID: 19347 RVA: 0x0012EE38 File Offset: 0x0012D038
		// (set) Token: 0x06004B94 RID: 19348 RVA: 0x0012EE55 File Offset: 0x0012D055
		[XmlAttribute("PhieuVay")]
		[Bindable(true)]
		public byte? PhieuVay
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuNhapxuatthuoc.Columns.PhieuVay);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.PhieuVay, value);
			}
		}

		// Token: 0x1700198A RID: 6538
		// (get) Token: 0x06004B95 RID: 19349 RVA: 0x0012EE6C File Offset: 0x0012D06C
		// (set) Token: 0x06004B96 RID: 19350 RVA: 0x0012EE89 File Offset: 0x0012D089
		[XmlAttribute("TkNo")]
		[Bindable(true)]
		public string TkNo
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.TkNo);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.TkNo, value);
			}
		}

		// Token: 0x1700198B RID: 6539
		// (get) Token: 0x06004B97 RID: 19351 RVA: 0x0012EE9C File Offset: 0x0012D09C
		// (set) Token: 0x06004B98 RID: 19352 RVA: 0x0012EEB9 File Offset: 0x0012D0B9
		[XmlAttribute("TkCo")]
		[Bindable(true)]
		public string TkCo
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.TkCo);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.TkCo, value);
			}
		}

		// Token: 0x1700198C RID: 6540
		// (get) Token: 0x06004B99 RID: 19353 RVA: 0x0012EECC File Offset: 0x0012D0CC
		// (set) Token: 0x06004B9A RID: 19354 RVA: 0x0012EEE9 File Offset: 0x0012D0E9
		[XmlAttribute("DuTru")]
		[Bindable(true)]
		public byte? DuTru
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuNhapxuatthuoc.Columns.DuTru);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.DuTru, value);
			}
		}

		// Token: 0x1700198D RID: 6541
		// (get) Token: 0x06004B9B RID: 19355 RVA: 0x0012EF00 File Offset: 0x0012D100
		// (set) Token: 0x06004B9C RID: 19356 RVA: 0x0012EF1D File Offset: 0x0012D11D
		[XmlAttribute("HoidongThanhly")]
		[Bindable(true)]
		public string HoidongThanhly
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.HoidongThanhly);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.HoidongThanhly, value);
			}
		}

		// Token: 0x1700198E RID: 6542
		// (get) Token: 0x06004B9D RID: 19357 RVA: 0x0012EF30 File Offset: 0x0012D130
		// (set) Token: 0x06004B9E RID: 19358 RVA: 0x0012EF4D File Offset: 0x0012D14D
		[XmlAttribute("DiadiemThanhly")]
		[Bindable(true)]
		public string DiadiemThanhly
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.DiadiemThanhly);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.DiadiemThanhly, value);
			}
		}

		// Token: 0x1700198F RID: 6543
		// (get) Token: 0x06004B9F RID: 19359 RVA: 0x0012EF60 File Offset: 0x0012D160
		// (set) Token: 0x06004BA0 RID: 19360 RVA: 0x0012EF7D File Offset: 0x0012D17D
		[Bindable(true)]
		[XmlAttribute("YkienDexuat")]
		public string YkienDexuat
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuNhapxuatthuoc.Columns.YkienDexuat);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.YkienDexuat, value);
			}
		}

		// Token: 0x17001990 RID: 6544
		// (get) Token: 0x06004BA1 RID: 19361 RVA: 0x0012EF90 File Offset: 0x0012D190
		// (set) Token: 0x06004BA2 RID: 19362 RVA: 0x0012EFAD File Offset: 0x0012D1AD
		[XmlAttribute("ThoigianThanhlyTu")]
		[Bindable(true)]
		public DateTime? ThoigianThanhlyTu
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuNhapxuatthuoc.Columns.ThoigianThanhlyTu);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.ThoigianThanhlyTu, value);
			}
		}

		// Token: 0x17001991 RID: 6545
		// (get) Token: 0x06004BA3 RID: 19363 RVA: 0x0012EFC4 File Offset: 0x0012D1C4
		// (set) Token: 0x06004BA4 RID: 19364 RVA: 0x0012EFE1 File Offset: 0x0012D1E1
		[XmlAttribute("ThoigianThanhlyDen")]
		[Bindable(true)]
		public DateTime? ThoigianThanhlyDen
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuNhapxuatthuoc.Columns.ThoigianThanhlyDen);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.ThoigianThanhlyDen, value);
			}
		}

		// Token: 0x17001992 RID: 6546
		// (get) Token: 0x06004BA5 RID: 19365 RVA: 0x0012EFF8 File Offset: 0x0012D1F8
		// (set) Token: 0x06004BA6 RID: 19366 RVA: 0x0012F015 File Offset: 0x0012D215
		[XmlAttribute("NoiTru")]
		[Bindable(true)]
		public byte? NoiTru
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuNhapxuatthuoc.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(TPhieuNhapxuatthuoc.Columns.NoiTru, value);
			}
		}

		// Token: 0x06004BA7 RID: 19367 RVA: 0x0012F02C File Offset: 0x0012D22C
		public static void Insert(string varMaPhieu, string varSoHoadon, DateTime varNgayHoadon, short? varIdKhonhap, short? varIdKhoxuat, decimal? varVat, string varMaNhacungcap, string varMotaThem, string varNguoiGiao, string varNguoiNhan, string varNguoiHuy, short? varIdNhanvien, byte? varSttHthi, byte? varTrangThai, DateTime? varNgayTao, string varNguoiTao, string varNguoiSua, DateTime? varNgaySua, decimal? varTongTien, byte? varLoaiPhieu, string varTenLoaiphieu, short? varIdNhanvienXacnhan, string varNguoiXacnhan, DateTime? varNgayXacnhan, short? varIdKhoalinh, string varKieuThuocvattu, string varSoChungtuKemtheo, byte? varPhieuVay, string varTkNo, string varTkCo, byte? varDuTru, string varHoidongThanhly, string varDiadiemThanhly, string varYkienDexuat, DateTime? varThoigianThanhlyTu, DateTime? varThoigianThanhlyDen, byte? varNoiTru)
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = new TPhieuNhapxuatthuoc();
			tphieuNhapxuatthuoc.MaPhieu = varMaPhieu;
			tphieuNhapxuatthuoc.SoHoadon = varSoHoadon;
			tphieuNhapxuatthuoc.NgayHoadon = varNgayHoadon;
			tphieuNhapxuatthuoc.IdKhonhap = varIdKhonhap;
			tphieuNhapxuatthuoc.IdKhoxuat = varIdKhoxuat;
			tphieuNhapxuatthuoc.Vat = varVat;
			tphieuNhapxuatthuoc.MaNhacungcap = varMaNhacungcap;
			tphieuNhapxuatthuoc.MotaThem = varMotaThem;
			tphieuNhapxuatthuoc.NguoiGiao = varNguoiGiao;
			tphieuNhapxuatthuoc.NguoiNhan = varNguoiNhan;
			tphieuNhapxuatthuoc.NguoiHuy = varNguoiHuy;
			tphieuNhapxuatthuoc.IdNhanvien = varIdNhanvien;
			tphieuNhapxuatthuoc.SttHthi = varSttHthi;
			tphieuNhapxuatthuoc.TrangThai = varTrangThai;
			tphieuNhapxuatthuoc.NgayTao = varNgayTao;
			tphieuNhapxuatthuoc.NguoiTao = varNguoiTao;
			tphieuNhapxuatthuoc.NguoiSua = varNguoiSua;
			tphieuNhapxuatthuoc.NgaySua = varNgaySua;
			tphieuNhapxuatthuoc.TongTien = varTongTien;
			tphieuNhapxuatthuoc.LoaiPhieu = varLoaiPhieu;
			tphieuNhapxuatthuoc.TenLoaiphieu = varTenLoaiphieu;
			tphieuNhapxuatthuoc.IdNhanvienXacnhan = varIdNhanvienXacnhan;
			tphieuNhapxuatthuoc.NguoiXacnhan = varNguoiXacnhan;
			tphieuNhapxuatthuoc.NgayXacnhan = varNgayXacnhan;
			tphieuNhapxuatthuoc.IdKhoalinh = varIdKhoalinh;
			tphieuNhapxuatthuoc.KieuThuocvattu = varKieuThuocvattu;
			tphieuNhapxuatthuoc.SoChungtuKemtheo = varSoChungtuKemtheo;
			tphieuNhapxuatthuoc.PhieuVay = varPhieuVay;
			tphieuNhapxuatthuoc.TkNo = varTkNo;
			tphieuNhapxuatthuoc.TkCo = varTkCo;
			tphieuNhapxuatthuoc.DuTru = varDuTru;
			tphieuNhapxuatthuoc.HoidongThanhly = varHoidongThanhly;
			tphieuNhapxuatthuoc.DiadiemThanhly = varDiadiemThanhly;
			tphieuNhapxuatthuoc.YkienDexuat = varYkienDexuat;
			tphieuNhapxuatthuoc.ThoigianThanhlyTu = varThoigianThanhlyTu;
			tphieuNhapxuatthuoc.ThoigianThanhlyDen = varThoigianThanhlyDen;
			tphieuNhapxuatthuoc.NoiTru = varNoiTru;
			if (HttpContext.Current != null)
			{
				tphieuNhapxuatthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuNhapxuatthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004BA8 RID: 19368 RVA: 0x0012F1C8 File Offset: 0x0012D3C8
		public static void Update(long varIdPhieu, string varMaPhieu, string varSoHoadon, DateTime varNgayHoadon, short? varIdKhonhap, short? varIdKhoxuat, decimal? varVat, string varMaNhacungcap, string varMotaThem, string varNguoiGiao, string varNguoiNhan, string varNguoiHuy, short? varIdNhanvien, byte? varSttHthi, byte? varTrangThai, DateTime? varNgayTao, string varNguoiTao, string varNguoiSua, DateTime? varNgaySua, decimal? varTongTien, byte? varLoaiPhieu, string varTenLoaiphieu, short? varIdNhanvienXacnhan, string varNguoiXacnhan, DateTime? varNgayXacnhan, short? varIdKhoalinh, string varKieuThuocvattu, string varSoChungtuKemtheo, byte? varPhieuVay, string varTkNo, string varTkCo, byte? varDuTru, string varHoidongThanhly, string varDiadiemThanhly, string varYkienDexuat, DateTime? varThoigianThanhlyTu, DateTime? varThoigianThanhlyDen, byte? varNoiTru)
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = new TPhieuNhapxuatthuoc();
			tphieuNhapxuatthuoc.IdPhieu = varIdPhieu;
			tphieuNhapxuatthuoc.MaPhieu = varMaPhieu;
			tphieuNhapxuatthuoc.SoHoadon = varSoHoadon;
			tphieuNhapxuatthuoc.NgayHoadon = varNgayHoadon;
			tphieuNhapxuatthuoc.IdKhonhap = varIdKhonhap;
			tphieuNhapxuatthuoc.IdKhoxuat = varIdKhoxuat;
			tphieuNhapxuatthuoc.Vat = varVat;
			tphieuNhapxuatthuoc.MaNhacungcap = varMaNhacungcap;
			tphieuNhapxuatthuoc.MotaThem = varMotaThem;
			tphieuNhapxuatthuoc.NguoiGiao = varNguoiGiao;
			tphieuNhapxuatthuoc.NguoiNhan = varNguoiNhan;
			tphieuNhapxuatthuoc.NguoiHuy = varNguoiHuy;
			tphieuNhapxuatthuoc.IdNhanvien = varIdNhanvien;
			tphieuNhapxuatthuoc.SttHthi = varSttHthi;
			tphieuNhapxuatthuoc.TrangThai = varTrangThai;
			tphieuNhapxuatthuoc.NgayTao = varNgayTao;
			tphieuNhapxuatthuoc.NguoiTao = varNguoiTao;
			tphieuNhapxuatthuoc.NguoiSua = varNguoiSua;
			tphieuNhapxuatthuoc.NgaySua = varNgaySua;
			tphieuNhapxuatthuoc.TongTien = varTongTien;
			tphieuNhapxuatthuoc.LoaiPhieu = varLoaiPhieu;
			tphieuNhapxuatthuoc.TenLoaiphieu = varTenLoaiphieu;
			tphieuNhapxuatthuoc.IdNhanvienXacnhan = varIdNhanvienXacnhan;
			tphieuNhapxuatthuoc.NguoiXacnhan = varNguoiXacnhan;
			tphieuNhapxuatthuoc.NgayXacnhan = varNgayXacnhan;
			tphieuNhapxuatthuoc.IdKhoalinh = varIdKhoalinh;
			tphieuNhapxuatthuoc.KieuThuocvattu = varKieuThuocvattu;
			tphieuNhapxuatthuoc.SoChungtuKemtheo = varSoChungtuKemtheo;
			tphieuNhapxuatthuoc.PhieuVay = varPhieuVay;
			tphieuNhapxuatthuoc.TkNo = varTkNo;
			tphieuNhapxuatthuoc.TkCo = varTkCo;
			tphieuNhapxuatthuoc.DuTru = varDuTru;
			tphieuNhapxuatthuoc.HoidongThanhly = varHoidongThanhly;
			tphieuNhapxuatthuoc.DiadiemThanhly = varDiadiemThanhly;
			tphieuNhapxuatthuoc.YkienDexuat = varYkienDexuat;
			tphieuNhapxuatthuoc.ThoigianThanhlyTu = varThoigianThanhlyTu;
			tphieuNhapxuatthuoc.ThoigianThanhlyDen = varThoigianThanhlyDen;
			tphieuNhapxuatthuoc.NoiTru = varNoiTru;
			tphieuNhapxuatthuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieuNhapxuatthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuNhapxuatthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001993 RID: 6547
		// (get) Token: 0x06004BA9 RID: 19369 RVA: 0x0012F378 File Offset: 0x0012D578
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[0];
			}
		}

		// Token: 0x17001994 RID: 6548
		// (get) Token: 0x06004BAA RID: 19370 RVA: 0x0012F39C File Offset: 0x0012D59C
		public static TableSchema.TableColumn MaPhieuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[1];
			}
		}

		// Token: 0x17001995 RID: 6549
		// (get) Token: 0x06004BAB RID: 19371 RVA: 0x0012F3C0 File Offset: 0x0012D5C0
		public static TableSchema.TableColumn SoHoadonColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[2];
			}
		}

		// Token: 0x17001996 RID: 6550
		// (get) Token: 0x06004BAC RID: 19372 RVA: 0x0012F3E4 File Offset: 0x0012D5E4
		public static TableSchema.TableColumn NgayHoadonColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[3];
			}
		}

		// Token: 0x17001997 RID: 6551
		// (get) Token: 0x06004BAD RID: 19373 RVA: 0x0012F408 File Offset: 0x0012D608
		public static TableSchema.TableColumn IdKhonhapColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[4];
			}
		}

		// Token: 0x17001998 RID: 6552
		// (get) Token: 0x06004BAE RID: 19374 RVA: 0x0012F42C File Offset: 0x0012D62C
		public static TableSchema.TableColumn IdKhoxuatColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[5];
			}
		}

		// Token: 0x17001999 RID: 6553
		// (get) Token: 0x06004BAF RID: 19375 RVA: 0x0012F450 File Offset: 0x0012D650
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[6];
			}
		}

		// Token: 0x1700199A RID: 6554
		// (get) Token: 0x06004BB0 RID: 19376 RVA: 0x0012F474 File Offset: 0x0012D674
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[7];
			}
		}

		// Token: 0x1700199B RID: 6555
		// (get) Token: 0x06004BB1 RID: 19377 RVA: 0x0012F498 File Offset: 0x0012D698
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[8];
			}
		}

		// Token: 0x1700199C RID: 6556
		// (get) Token: 0x06004BB2 RID: 19378 RVA: 0x0012F4BC File Offset: 0x0012D6BC
		public static TableSchema.TableColumn NguoiGiaoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[9];
			}
		}

		// Token: 0x1700199D RID: 6557
		// (get) Token: 0x06004BB3 RID: 19379 RVA: 0x0012F4E0 File Offset: 0x0012D6E0
		public static TableSchema.TableColumn NguoiNhanColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[10];
			}
		}

		// Token: 0x1700199E RID: 6558
		// (get) Token: 0x06004BB4 RID: 19380 RVA: 0x0012F504 File Offset: 0x0012D704
		public static TableSchema.TableColumn NguoiHuyColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[11];
			}
		}

		// Token: 0x1700199F RID: 6559
		// (get) Token: 0x06004BB5 RID: 19381 RVA: 0x0012F528 File Offset: 0x0012D728
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[12];
			}
		}

		// Token: 0x170019A0 RID: 6560
		// (get) Token: 0x06004BB6 RID: 19382 RVA: 0x0012F54C File Offset: 0x0012D74C
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[13];
			}
		}

		// Token: 0x170019A1 RID: 6561
		// (get) Token: 0x06004BB7 RID: 19383 RVA: 0x0012F570 File Offset: 0x0012D770
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[14];
			}
		}

		// Token: 0x170019A2 RID: 6562
		// (get) Token: 0x06004BB8 RID: 19384 RVA: 0x0012F594 File Offset: 0x0012D794
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[15];
			}
		}

		// Token: 0x170019A3 RID: 6563
		// (get) Token: 0x06004BB9 RID: 19385 RVA: 0x0012F5B8 File Offset: 0x0012D7B8
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[16];
			}
		}

		// Token: 0x170019A4 RID: 6564
		// (get) Token: 0x06004BBA RID: 19386 RVA: 0x0012F5DC File Offset: 0x0012D7DC
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[17];
			}
		}

		// Token: 0x170019A5 RID: 6565
		// (get) Token: 0x06004BBB RID: 19387 RVA: 0x0012F600 File Offset: 0x0012D800
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[18];
			}
		}

		// Token: 0x170019A6 RID: 6566
		// (get) Token: 0x06004BBC RID: 19388 RVA: 0x0012F624 File Offset: 0x0012D824
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[19];
			}
		}

		// Token: 0x170019A7 RID: 6567
		// (get) Token: 0x06004BBD RID: 19389 RVA: 0x0012F648 File Offset: 0x0012D848
		public static TableSchema.TableColumn LoaiPhieuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[20];
			}
		}

		// Token: 0x170019A8 RID: 6568
		// (get) Token: 0x06004BBE RID: 19390 RVA: 0x0012F66C File Offset: 0x0012D86C
		public static TableSchema.TableColumn TenLoaiphieuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[21];
			}
		}

		// Token: 0x170019A9 RID: 6569
		// (get) Token: 0x06004BBF RID: 19391 RVA: 0x0012F690 File Offset: 0x0012D890
		public static TableSchema.TableColumn IdNhanvienXacnhanColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[22];
			}
		}

		// Token: 0x170019AA RID: 6570
		// (get) Token: 0x06004BC0 RID: 19392 RVA: 0x0012F6B4 File Offset: 0x0012D8B4
		public static TableSchema.TableColumn NguoiXacnhanColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[23];
			}
		}

		// Token: 0x170019AB RID: 6571
		// (get) Token: 0x06004BC1 RID: 19393 RVA: 0x0012F6D8 File Offset: 0x0012D8D8
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[24];
			}
		}

		// Token: 0x170019AC RID: 6572
		// (get) Token: 0x06004BC2 RID: 19394 RVA: 0x0012F6FC File Offset: 0x0012D8FC
		public static TableSchema.TableColumn IdKhoalinhColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[25];
			}
		}

		// Token: 0x170019AD RID: 6573
		// (get) Token: 0x06004BC3 RID: 19395 RVA: 0x0012F720 File Offset: 0x0012D920
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[26];
			}
		}

		// Token: 0x170019AE RID: 6574
		// (get) Token: 0x06004BC4 RID: 19396 RVA: 0x0012F744 File Offset: 0x0012D944
		public static TableSchema.TableColumn SoChungtuKemtheoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[27];
			}
		}

		// Token: 0x170019AF RID: 6575
		// (get) Token: 0x06004BC5 RID: 19397 RVA: 0x0012F768 File Offset: 0x0012D968
		public static TableSchema.TableColumn PhieuVayColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[28];
			}
		}

		// Token: 0x170019B0 RID: 6576
		// (get) Token: 0x06004BC6 RID: 19398 RVA: 0x0012F78C File Offset: 0x0012D98C
		public static TableSchema.TableColumn TkNoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[29];
			}
		}

		// Token: 0x170019B1 RID: 6577
		// (get) Token: 0x06004BC7 RID: 19399 RVA: 0x0012F7B0 File Offset: 0x0012D9B0
		public static TableSchema.TableColumn TkCoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[30];
			}
		}

		// Token: 0x170019B2 RID: 6578
		// (get) Token: 0x06004BC8 RID: 19400 RVA: 0x0012F7D4 File Offset: 0x0012D9D4
		public static TableSchema.TableColumn DuTruColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[31];
			}
		}

		// Token: 0x170019B3 RID: 6579
		// (get) Token: 0x06004BC9 RID: 19401 RVA: 0x0012F7F8 File Offset: 0x0012D9F8
		public static TableSchema.TableColumn HoidongThanhlyColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[32];
			}
		}

		// Token: 0x170019B4 RID: 6580
		// (get) Token: 0x06004BCA RID: 19402 RVA: 0x0012F81C File Offset: 0x0012DA1C
		public static TableSchema.TableColumn DiadiemThanhlyColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[33];
			}
		}

		// Token: 0x170019B5 RID: 6581
		// (get) Token: 0x06004BCB RID: 19403 RVA: 0x0012F840 File Offset: 0x0012DA40
		public static TableSchema.TableColumn YkienDexuatColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[34];
			}
		}

		// Token: 0x170019B6 RID: 6582
		// (get) Token: 0x06004BCC RID: 19404 RVA: 0x0012F864 File Offset: 0x0012DA64
		public static TableSchema.TableColumn ThoigianThanhlyTuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[35];
			}
		}

		// Token: 0x170019B7 RID: 6583
		// (get) Token: 0x06004BCD RID: 19405 RVA: 0x0012F888 File Offset: 0x0012DA88
		public static TableSchema.TableColumn ThoigianThanhlyDenColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[36];
			}
		}

		// Token: 0x170019B8 RID: 6584
		// (get) Token: 0x06004BCE RID: 19406 RVA: 0x0012F8AC File Offset: 0x0012DAAC
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[37];
			}
		}

		// Token: 0x06004BCF RID: 19407 RVA: 0x0012F8D0 File Offset: 0x0012DAD0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004BD0 RID: 19408 RVA: 0x0012F8E8 File Offset: 0x0012DAE8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004BD1 RID: 19409 RVA: 0x0012F900 File Offset: 0x0012DB00
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004BD2 RID: 19410 RVA: 0x0012F908 File Offset: 0x0012DB08
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004BD3 RID: 19411 RVA: 0x0012F911 File Offset: 0x0012DB11
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004BD4 RID: 19412 RVA: 0x0012F91A File Offset: 0x0012DB1A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004BD5 RID: 19413 RVA: 0x0012F924 File Offset: 0x0012DB24
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004BD6 RID: 19414 RVA: 0x0012F93C File Offset: 0x0012DB3C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004BD7 RID: 19415 RVA: 0x0012F954 File Offset: 0x0012DB54
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004BD8 RID: 19416 RVA: 0x0012F96C File Offset: 0x0012DB6C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004BD9 RID: 19417 RVA: 0x0012F984 File Offset: 0x0012DB84
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004BDA RID: 19418 RVA: 0x0012F99C File Offset: 0x0012DB9C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004BDB RID: 19419 RVA: 0x0012F9B3 File Offset: 0x0012DBB3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004BDC RID: 19420 RVA: 0x0012F9BB File Offset: 0x0012DBBB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004BDD RID: 19421 RVA: 0x0012F9C3 File Offset: 0x0012DBC3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004BDE RID: 19422 RVA: 0x0012F9CC File Offset: 0x0012DBCC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004BDF RID: 19423 RVA: 0x0012F9E4 File Offset: 0x0012DBE4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004BE0 RID: 19424 RVA: 0x0012F9FC File Offset: 0x0012DBFC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004BE1 RID: 19425 RVA: 0x0012FA14 File Offset: 0x0012DC14
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004BE2 RID: 19426 RVA: 0x0012FA2B File Offset: 0x0012DC2B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004BE3 RID: 19427 RVA: 0x0012FA38 File Offset: 0x0012DC38
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004BE4 RID: 19428 RVA: 0x0012FA50 File Offset: 0x0012DC50
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004BE5 RID: 19429 RVA: 0x0012FA68 File Offset: 0x0012DC68
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004BE6 RID: 19430 RVA: 0x0012FA80 File Offset: 0x0012DC80
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004BE7 RID: 19431 RVA: 0x0012FA98 File Offset: 0x0012DC98
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004BE8 RID: 19432 RVA: 0x0012FAB0 File Offset: 0x0012DCB0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004BE9 RID: 19433 RVA: 0x0012FABC File Offset: 0x0012DCBC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004BEA RID: 19434 RVA: 0x0012FAD3 File Offset: 0x0012DCD3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004BEB RID: 19435 RVA: 0x0012FADC File Offset: 0x0012DCDC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004BEC RID: 19436 RVA: 0x0012FAE8 File Offset: 0x0012DCE8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004BED RID: 19437 RVA: 0x0012FAFF File Offset: 0x0012DCFF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004BEE RID: 19438 RVA: 0x0012FB07 File Offset: 0x0012DD07
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004BEF RID: 19439 RVA: 0x0012FB0F File Offset: 0x0012DD0F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004BF0 RID: 19440 RVA: 0x0012FB18 File Offset: 0x0012DD18
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004BF1 RID: 19441 RVA: 0x0012FB2F File Offset: 0x0012DD2F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004BF2 RID: 19442 RVA: 0x0012FB38 File Offset: 0x0012DD38
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004BF3 RID: 19443 RVA: 0x0012FB4F File Offset: 0x0012DD4F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004BF4 RID: 19444 RVA: 0x0012FB58 File Offset: 0x0012DD58
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004BF5 RID: 19445 RVA: 0x0012FB70 File Offset: 0x0012DD70
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004BF6 RID: 19446 RVA: 0x0012FB88 File Offset: 0x0012DD88
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000265 RID: 613
		public struct Columns
		{
			// Token: 0x04000DC9 RID: 3529
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000DCA RID: 3530
			public static string MaPhieu = "ma_phieu";

			// Token: 0x04000DCB RID: 3531
			public static string SoHoadon = "so_hoadon";

			// Token: 0x04000DCC RID: 3532
			public static string NgayHoadon = "ngay_hoadon";

			// Token: 0x04000DCD RID: 3533
			public static string IdKhonhap = "id_khonhap";

			// Token: 0x04000DCE RID: 3534
			public static string IdKhoxuat = "id_khoxuat";

			// Token: 0x04000DCF RID: 3535
			public static string Vat = "vat";

			// Token: 0x04000DD0 RID: 3536
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04000DD1 RID: 3537
			public static string MotaThem = "mota_them";

			// Token: 0x04000DD2 RID: 3538
			public static string NguoiGiao = "nguoi_giao";

			// Token: 0x04000DD3 RID: 3539
			public static string NguoiNhan = "nguoi_nhan";

			// Token: 0x04000DD4 RID: 3540
			public static string NguoiHuy = "nguoi_huy";

			// Token: 0x04000DD5 RID: 3541
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000DD6 RID: 3542
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000DD7 RID: 3543
			public static string TrangThai = "trang_thai";

			// Token: 0x04000DD8 RID: 3544
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000DD9 RID: 3545
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000DDA RID: 3546
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000DDB RID: 3547
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000DDC RID: 3548
			public static string TongTien = "tong_tien";

			// Token: 0x04000DDD RID: 3549
			public static string LoaiPhieu = "loai_phieu";

			// Token: 0x04000DDE RID: 3550
			public static string TenLoaiphieu = "ten_loaiphieu";

			// Token: 0x04000DDF RID: 3551
			public static string IdNhanvienXacnhan = "id_nhanvien_xacnhan";

			// Token: 0x04000DE0 RID: 3552
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x04000DE1 RID: 3553
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x04000DE2 RID: 3554
			public static string IdKhoalinh = "id_khoalinh";

			// Token: 0x04000DE3 RID: 3555
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000DE4 RID: 3556
			public static string SoChungtuKemtheo = "so_chungtu_kemtheo";

			// Token: 0x04000DE5 RID: 3557
			public static string PhieuVay = "phieu_vay";

			// Token: 0x04000DE6 RID: 3558
			public static string TkNo = "tk_no";

			// Token: 0x04000DE7 RID: 3559
			public static string TkCo = "tk_co";

			// Token: 0x04000DE8 RID: 3560
			public static string DuTru = "du_tru";

			// Token: 0x04000DE9 RID: 3561
			public static string HoidongThanhly = "hoidong_thanhly";

			// Token: 0x04000DEA RID: 3562
			public static string DiadiemThanhly = "diadiem_thanhly";

			// Token: 0x04000DEB RID: 3563
			public static string YkienDexuat = "ykien_dexuat";

			// Token: 0x04000DEC RID: 3564
			public static string ThoigianThanhlyTu = "thoigian_thanhly_tu";

			// Token: 0x04000DED RID: 3565
			public static string ThoigianThanhlyDen = "thoigian_thanhly_den";

			// Token: 0x04000DEE RID: 3566
			public static string NoiTru = "noi_tru";
		}
	}
}
