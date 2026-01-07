using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D0 RID: 464
	[Serializable]
	public class TPhieuNhapxuatthuoc : ActiveRecord<TPhieuNhapxuatthuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600363D RID: 13885 RVA: 0x000D2DD8 File Offset: 0x000D0FD8
		public TPhieuNhapxuatthuoc()
		{
			TPhieuNhapxuatthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x000D2DF7 File Offset: 0x000D0FF7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x000D2E04 File Offset: 0x000D1004
		public TPhieuNhapxuatthuoc(bool useDatabaseDefaults)
		{
			TPhieuNhapxuatthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x000D2E36 File Offset: 0x000D1036
		public TPhieuNhapxuatthuoc(object keyID)
		{
			TPhieuNhapxuatthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x000D2E56 File Offset: 0x000D1056
		public TPhieuNhapxuatthuoc(string columnName, object columnValue)
		{
			TPhieuNhapxuatthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x000D2E77 File Offset: 0x000D1077
		protected static void SetSQLProps()
		{
			TPhieuNhapxuatthuoc.GetTableSchema();
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x000D2E80 File Offset: 0x000D1080
		public static Query CreateQuery()
		{
			return new Query(TPhieuNhapxuatthuoc.Schema);
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x06003644 RID: 13892 RVA: 0x000D2E9C File Offset: 0x000D109C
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

		// Token: 0x06003645 RID: 13893 RVA: 0x000D2EC8 File Offset: 0x000D10C8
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

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x06003646 RID: 13894 RVA: 0x000D41B0 File Offset: 0x000D23B0
		// (set) Token: 0x06003647 RID: 13895 RVA: 0x000D41CD File Offset: 0x000D23CD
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

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06003648 RID: 13896 RVA: 0x000D41E4 File Offset: 0x000D23E4
		// (set) Token: 0x06003649 RID: 13897 RVA: 0x000D4201 File Offset: 0x000D2401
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

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x0600364A RID: 13898 RVA: 0x000D4214 File Offset: 0x000D2414
		// (set) Token: 0x0600364B RID: 13899 RVA: 0x000D4231 File Offset: 0x000D2431
		[Bindable(true)]
		[XmlAttribute("SoHoadon")]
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

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x0600364C RID: 13900 RVA: 0x000D4244 File Offset: 0x000D2444
		// (set) Token: 0x0600364D RID: 13901 RVA: 0x000D4261 File Offset: 0x000D2461
		[XmlAttribute("NgayHoadon")]
		[Bindable(true)]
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

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x0600364E RID: 13902 RVA: 0x000D4278 File Offset: 0x000D2478
		// (set) Token: 0x0600364F RID: 13903 RVA: 0x000D4295 File Offset: 0x000D2495
		[Bindable(true)]
		[XmlAttribute("IdKhonhap")]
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

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x06003650 RID: 13904 RVA: 0x000D42AC File Offset: 0x000D24AC
		// (set) Token: 0x06003651 RID: 13905 RVA: 0x000D42C9 File Offset: 0x000D24C9
		[Bindable(true)]
		[XmlAttribute("IdKhoxuat")]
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

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x06003652 RID: 13906 RVA: 0x000D42E0 File Offset: 0x000D24E0
		// (set) Token: 0x06003653 RID: 13907 RVA: 0x000D42FD File Offset: 0x000D24FD
		[Bindable(true)]
		[XmlAttribute("Vat")]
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

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x06003654 RID: 13908 RVA: 0x000D4314 File Offset: 0x000D2514
		// (set) Token: 0x06003655 RID: 13909 RVA: 0x000D4331 File Offset: 0x000D2531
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

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x06003656 RID: 13910 RVA: 0x000D4344 File Offset: 0x000D2544
		// (set) Token: 0x06003657 RID: 13911 RVA: 0x000D4361 File Offset: 0x000D2561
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

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x06003658 RID: 13912 RVA: 0x000D4374 File Offset: 0x000D2574
		// (set) Token: 0x06003659 RID: 13913 RVA: 0x000D4391 File Offset: 0x000D2591
		[Bindable(true)]
		[XmlAttribute("NguoiGiao")]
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

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x0600365A RID: 13914 RVA: 0x000D43A4 File Offset: 0x000D25A4
		// (set) Token: 0x0600365B RID: 13915 RVA: 0x000D43C1 File Offset: 0x000D25C1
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

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x0600365C RID: 13916 RVA: 0x000D43D4 File Offset: 0x000D25D4
		// (set) Token: 0x0600365D RID: 13917 RVA: 0x000D43F1 File Offset: 0x000D25F1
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

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x0600365E RID: 13918 RVA: 0x000D4404 File Offset: 0x000D2604
		// (set) Token: 0x0600365F RID: 13919 RVA: 0x000D4421 File Offset: 0x000D2621
		[Bindable(true)]
		[XmlAttribute("IdNhanvien")]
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

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x06003660 RID: 13920 RVA: 0x000D4438 File Offset: 0x000D2638
		// (set) Token: 0x06003661 RID: 13921 RVA: 0x000D4455 File Offset: 0x000D2655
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

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x06003662 RID: 13922 RVA: 0x000D446C File Offset: 0x000D266C
		// (set) Token: 0x06003663 RID: 13923 RVA: 0x000D4489 File Offset: 0x000D2689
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

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x06003664 RID: 13924 RVA: 0x000D44A0 File Offset: 0x000D26A0
		// (set) Token: 0x06003665 RID: 13925 RVA: 0x000D44BD File Offset: 0x000D26BD
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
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

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x06003666 RID: 13926 RVA: 0x000D44D4 File Offset: 0x000D26D4
		// (set) Token: 0x06003667 RID: 13927 RVA: 0x000D44F1 File Offset: 0x000D26F1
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

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x06003668 RID: 13928 RVA: 0x000D4504 File Offset: 0x000D2704
		// (set) Token: 0x06003669 RID: 13929 RVA: 0x000D4521 File Offset: 0x000D2721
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

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x0600366A RID: 13930 RVA: 0x000D4534 File Offset: 0x000D2734
		// (set) Token: 0x0600366B RID: 13931 RVA: 0x000D4551 File Offset: 0x000D2751
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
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

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x0600366C RID: 13932 RVA: 0x000D4568 File Offset: 0x000D2768
		// (set) Token: 0x0600366D RID: 13933 RVA: 0x000D4585 File Offset: 0x000D2785
		[Bindable(true)]
		[XmlAttribute("TongTien")]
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

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x0600366E RID: 13934 RVA: 0x000D459C File Offset: 0x000D279C
		// (set) Token: 0x0600366F RID: 13935 RVA: 0x000D45B9 File Offset: 0x000D27B9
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

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06003670 RID: 13936 RVA: 0x000D45D0 File Offset: 0x000D27D0
		// (set) Token: 0x06003671 RID: 13937 RVA: 0x000D45ED File Offset: 0x000D27ED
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

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06003672 RID: 13938 RVA: 0x000D4600 File Offset: 0x000D2800
		// (set) Token: 0x06003673 RID: 13939 RVA: 0x000D461D File Offset: 0x000D281D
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

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x06003674 RID: 13940 RVA: 0x000D4634 File Offset: 0x000D2834
		// (set) Token: 0x06003675 RID: 13941 RVA: 0x000D4651 File Offset: 0x000D2851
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

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x06003676 RID: 13942 RVA: 0x000D4664 File Offset: 0x000D2864
		// (set) Token: 0x06003677 RID: 13943 RVA: 0x000D4681 File Offset: 0x000D2881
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

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06003678 RID: 13944 RVA: 0x000D4698 File Offset: 0x000D2898
		// (set) Token: 0x06003679 RID: 13945 RVA: 0x000D46B5 File Offset: 0x000D28B5
		[Bindable(true)]
		[XmlAttribute("IdKhoalinh")]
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

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x0600367A RID: 13946 RVA: 0x000D46CC File Offset: 0x000D28CC
		// (set) Token: 0x0600367B RID: 13947 RVA: 0x000D46E9 File Offset: 0x000D28E9
		[XmlAttribute("KieuThuocvattu")]
		[Bindable(true)]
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

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x0600367C RID: 13948 RVA: 0x000D46FC File Offset: 0x000D28FC
		// (set) Token: 0x0600367D RID: 13949 RVA: 0x000D4719 File Offset: 0x000D2919
		[Bindable(true)]
		[XmlAttribute("SoChungtuKemtheo")]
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

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x0600367E RID: 13950 RVA: 0x000D472C File Offset: 0x000D292C
		// (set) Token: 0x0600367F RID: 13951 RVA: 0x000D4749 File Offset: 0x000D2949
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

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06003680 RID: 13952 RVA: 0x000D4760 File Offset: 0x000D2960
		// (set) Token: 0x06003681 RID: 13953 RVA: 0x000D477D File Offset: 0x000D297D
		[Bindable(true)]
		[XmlAttribute("TkNo")]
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

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x06003682 RID: 13954 RVA: 0x000D4790 File Offset: 0x000D2990
		// (set) Token: 0x06003683 RID: 13955 RVA: 0x000D47AD File Offset: 0x000D29AD
		[Bindable(true)]
		[XmlAttribute("TkCo")]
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

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x06003684 RID: 13956 RVA: 0x000D47C0 File Offset: 0x000D29C0
		// (set) Token: 0x06003685 RID: 13957 RVA: 0x000D47DD File Offset: 0x000D29DD
		[Bindable(true)]
		[XmlAttribute("DuTru")]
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

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x06003686 RID: 13958 RVA: 0x000D47F4 File Offset: 0x000D29F4
		// (set) Token: 0x06003687 RID: 13959 RVA: 0x000D4811 File Offset: 0x000D2A11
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

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x06003688 RID: 13960 RVA: 0x000D4824 File Offset: 0x000D2A24
		// (set) Token: 0x06003689 RID: 13961 RVA: 0x000D4841 File Offset: 0x000D2A41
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

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x0600368A RID: 13962 RVA: 0x000D4854 File Offset: 0x000D2A54
		// (set) Token: 0x0600368B RID: 13963 RVA: 0x000D4871 File Offset: 0x000D2A71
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

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x0600368C RID: 13964 RVA: 0x000D4884 File Offset: 0x000D2A84
		// (set) Token: 0x0600368D RID: 13965 RVA: 0x000D48A1 File Offset: 0x000D2AA1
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

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x0600368E RID: 13966 RVA: 0x000D48B8 File Offset: 0x000D2AB8
		// (set) Token: 0x0600368F RID: 13967 RVA: 0x000D48D5 File Offset: 0x000D2AD5
		[Bindable(true)]
		[XmlAttribute("ThoigianThanhlyDen")]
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

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x06003690 RID: 13968 RVA: 0x000D48EC File Offset: 0x000D2AEC
		// (set) Token: 0x06003691 RID: 13969 RVA: 0x000D4909 File Offset: 0x000D2B09
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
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

		// Token: 0x06003692 RID: 13970 RVA: 0x000D4920 File Offset: 0x000D2B20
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

		// Token: 0x06003693 RID: 13971 RVA: 0x000D4ABC File Offset: 0x000D2CBC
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

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06003694 RID: 13972 RVA: 0x000D4C6C File Offset: 0x000D2E6C
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[0];
			}
		}

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06003695 RID: 13973 RVA: 0x000D4C90 File Offset: 0x000D2E90
		public static TableSchema.TableColumn MaPhieuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[1];
			}
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06003696 RID: 13974 RVA: 0x000D4CB4 File Offset: 0x000D2EB4
		public static TableSchema.TableColumn SoHoadonColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[2];
			}
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06003697 RID: 13975 RVA: 0x000D4CD8 File Offset: 0x000D2ED8
		public static TableSchema.TableColumn NgayHoadonColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[3];
			}
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x06003698 RID: 13976 RVA: 0x000D4CFC File Offset: 0x000D2EFC
		public static TableSchema.TableColumn IdKhonhapColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[4];
			}
		}

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x06003699 RID: 13977 RVA: 0x000D4D20 File Offset: 0x000D2F20
		public static TableSchema.TableColumn IdKhoxuatColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[5];
			}
		}

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x0600369A RID: 13978 RVA: 0x000D4D44 File Offset: 0x000D2F44
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[6];
			}
		}

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x0600369B RID: 13979 RVA: 0x000D4D68 File Offset: 0x000D2F68
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[7];
			}
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x0600369C RID: 13980 RVA: 0x000D4D8C File Offset: 0x000D2F8C
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[8];
			}
		}

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x0600369D RID: 13981 RVA: 0x000D4DB0 File Offset: 0x000D2FB0
		public static TableSchema.TableColumn NguoiGiaoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[9];
			}
		}

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x0600369E RID: 13982 RVA: 0x000D4DD4 File Offset: 0x000D2FD4
		public static TableSchema.TableColumn NguoiNhanColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[10];
			}
		}

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x0600369F RID: 13983 RVA: 0x000D4DF8 File Offset: 0x000D2FF8
		public static TableSchema.TableColumn NguoiHuyColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[11];
			}
		}

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x060036A0 RID: 13984 RVA: 0x000D4E1C File Offset: 0x000D301C
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[12];
			}
		}

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x060036A1 RID: 13985 RVA: 0x000D4E40 File Offset: 0x000D3040
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[13];
			}
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x060036A2 RID: 13986 RVA: 0x000D4E64 File Offset: 0x000D3064
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[14];
			}
		}

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x060036A3 RID: 13987 RVA: 0x000D4E88 File Offset: 0x000D3088
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[15];
			}
		}

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x060036A4 RID: 13988 RVA: 0x000D4EAC File Offset: 0x000D30AC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[16];
			}
		}

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x060036A5 RID: 13989 RVA: 0x000D4ED0 File Offset: 0x000D30D0
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[17];
			}
		}

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x060036A6 RID: 13990 RVA: 0x000D4EF4 File Offset: 0x000D30F4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[18];
			}
		}

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x060036A7 RID: 13991 RVA: 0x000D4F18 File Offset: 0x000D3118
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[19];
			}
		}

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x060036A8 RID: 13992 RVA: 0x000D4F3C File Offset: 0x000D313C
		public static TableSchema.TableColumn LoaiPhieuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[20];
			}
		}

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x060036A9 RID: 13993 RVA: 0x000D4F60 File Offset: 0x000D3160
		public static TableSchema.TableColumn TenLoaiphieuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[21];
			}
		}

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x060036AA RID: 13994 RVA: 0x000D4F84 File Offset: 0x000D3184
		public static TableSchema.TableColumn IdNhanvienXacnhanColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[22];
			}
		}

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x060036AB RID: 13995 RVA: 0x000D4FA8 File Offset: 0x000D31A8
		public static TableSchema.TableColumn NguoiXacnhanColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[23];
			}
		}

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x060036AC RID: 13996 RVA: 0x000D4FCC File Offset: 0x000D31CC
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[24];
			}
		}

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x060036AD RID: 13997 RVA: 0x000D4FF0 File Offset: 0x000D31F0
		public static TableSchema.TableColumn IdKhoalinhColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[25];
			}
		}

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x060036AE RID: 13998 RVA: 0x000D5014 File Offset: 0x000D3214
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[26];
			}
		}

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x060036AF RID: 13999 RVA: 0x000D5038 File Offset: 0x000D3238
		public static TableSchema.TableColumn SoChungtuKemtheoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[27];
			}
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x060036B0 RID: 14000 RVA: 0x000D505C File Offset: 0x000D325C
		public static TableSchema.TableColumn PhieuVayColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[28];
			}
		}

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x060036B1 RID: 14001 RVA: 0x000D5080 File Offset: 0x000D3280
		public static TableSchema.TableColumn TkNoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[29];
			}
		}

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x060036B2 RID: 14002 RVA: 0x000D50A4 File Offset: 0x000D32A4
		public static TableSchema.TableColumn TkCoColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[30];
			}
		}

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x060036B3 RID: 14003 RVA: 0x000D50C8 File Offset: 0x000D32C8
		public static TableSchema.TableColumn DuTruColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[31];
			}
		}

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x060036B4 RID: 14004 RVA: 0x000D50EC File Offset: 0x000D32EC
		public static TableSchema.TableColumn HoidongThanhlyColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[32];
			}
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x060036B5 RID: 14005 RVA: 0x000D5110 File Offset: 0x000D3310
		public static TableSchema.TableColumn DiadiemThanhlyColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[33];
			}
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x060036B6 RID: 14006 RVA: 0x000D5134 File Offset: 0x000D3334
		public static TableSchema.TableColumn YkienDexuatColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[34];
			}
		}

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x060036B7 RID: 14007 RVA: 0x000D5158 File Offset: 0x000D3358
		public static TableSchema.TableColumn ThoigianThanhlyTuColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[35];
			}
		}

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x060036B8 RID: 14008 RVA: 0x000D517C File Offset: 0x000D337C
		public static TableSchema.TableColumn ThoigianThanhlyDenColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[36];
			}
		}

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x060036B9 RID: 14009 RVA: 0x000D51A0 File Offset: 0x000D33A0
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return TPhieuNhapxuatthuoc.Schema.Columns[37];
			}
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x000D51C4 File Offset: 0x000D33C4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060036BB RID: 14011 RVA: 0x000D51DC File Offset: 0x000D33DC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060036BC RID: 14012 RVA: 0x000D51F4 File Offset: 0x000D33F4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060036BD RID: 14013 RVA: 0x000D51FC File Offset: 0x000D33FC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060036BE RID: 14014 RVA: 0x000D5205 File Offset: 0x000D3405
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x000D520E File Offset: 0x000D340E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x000D5218 File Offset: 0x000D3418
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x000D5230 File Offset: 0x000D3430
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x000D5248 File Offset: 0x000D3448
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x000D5260 File Offset: 0x000D3460
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060036C4 RID: 14020 RVA: 0x000D5278 File Offset: 0x000D3478
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x000D5290 File Offset: 0x000D3490
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x000D52A7 File Offset: 0x000D34A7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060036C7 RID: 14023 RVA: 0x000D52AF File Offset: 0x000D34AF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x000D52B7 File Offset: 0x000D34B7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x000D52C0 File Offset: 0x000D34C0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x000D52D8 File Offset: 0x000D34D8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x000D52F0 File Offset: 0x000D34F0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x000D5308 File Offset: 0x000D3508
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x000D531F File Offset: 0x000D351F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060036CE RID: 14030 RVA: 0x000D532C File Offset: 0x000D352C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060036CF RID: 14031 RVA: 0x000D5344 File Offset: 0x000D3544
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x000D535C File Offset: 0x000D355C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060036D1 RID: 14033 RVA: 0x000D5374 File Offset: 0x000D3574
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060036D2 RID: 14034 RVA: 0x000D538C File Offset: 0x000D358C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060036D3 RID: 14035 RVA: 0x000D53A4 File Offset: 0x000D35A4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x000D53B0 File Offset: 0x000D35B0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060036D5 RID: 14037 RVA: 0x000D53C7 File Offset: 0x000D35C7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060036D6 RID: 14038 RVA: 0x000D53D0 File Offset: 0x000D35D0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060036D7 RID: 14039 RVA: 0x000D53DC File Offset: 0x000D35DC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060036D8 RID: 14040 RVA: 0x000D53F3 File Offset: 0x000D35F3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060036D9 RID: 14041 RVA: 0x000D53FB File Offset: 0x000D35FB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060036DA RID: 14042 RVA: 0x000D5403 File Offset: 0x000D3603
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060036DB RID: 14043 RVA: 0x000D540C File Offset: 0x000D360C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060036DC RID: 14044 RVA: 0x000D5423 File Offset: 0x000D3623
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x000D542C File Offset: 0x000D362C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x000D5443 File Offset: 0x000D3643
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x000D544C File Offset: 0x000D364C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x000D5464 File Offset: 0x000D3664
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060036E1 RID: 14049 RVA: 0x000D547C File Offset: 0x000D367C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001D1 RID: 465
		public struct Columns
		{
			// Token: 0x0400098B RID: 2443
			public static string IdPhieu = "id_phieu";

			// Token: 0x0400098C RID: 2444
			public static string MaPhieu = "ma_phieu";

			// Token: 0x0400098D RID: 2445
			public static string SoHoadon = "so_hoadon";

			// Token: 0x0400098E RID: 2446
			public static string NgayHoadon = "ngay_hoadon";

			// Token: 0x0400098F RID: 2447
			public static string IdKhonhap = "id_khonhap";

			// Token: 0x04000990 RID: 2448
			public static string IdKhoxuat = "id_khoxuat";

			// Token: 0x04000991 RID: 2449
			public static string Vat = "vat";

			// Token: 0x04000992 RID: 2450
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04000993 RID: 2451
			public static string MotaThem = "mota_them";

			// Token: 0x04000994 RID: 2452
			public static string NguoiGiao = "nguoi_giao";

			// Token: 0x04000995 RID: 2453
			public static string NguoiNhan = "nguoi_nhan";

			// Token: 0x04000996 RID: 2454
			public static string NguoiHuy = "nguoi_huy";

			// Token: 0x04000997 RID: 2455
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000998 RID: 2456
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000999 RID: 2457
			public static string TrangThai = "trang_thai";

			// Token: 0x0400099A RID: 2458
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400099B RID: 2459
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400099C RID: 2460
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400099D RID: 2461
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400099E RID: 2462
			public static string TongTien = "tong_tien";

			// Token: 0x0400099F RID: 2463
			public static string LoaiPhieu = "loai_phieu";

			// Token: 0x040009A0 RID: 2464
			public static string TenLoaiphieu = "ten_loaiphieu";

			// Token: 0x040009A1 RID: 2465
			public static string IdNhanvienXacnhan = "id_nhanvien_xacnhan";

			// Token: 0x040009A2 RID: 2466
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x040009A3 RID: 2467
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x040009A4 RID: 2468
			public static string IdKhoalinh = "id_khoalinh";

			// Token: 0x040009A5 RID: 2469
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x040009A6 RID: 2470
			public static string SoChungtuKemtheo = "so_chungtu_kemtheo";

			// Token: 0x040009A7 RID: 2471
			public static string PhieuVay = "phieu_vay";

			// Token: 0x040009A8 RID: 2472
			public static string TkNo = "tk_no";

			// Token: 0x040009A9 RID: 2473
			public static string TkCo = "tk_co";

			// Token: 0x040009AA RID: 2474
			public static string DuTru = "du_tru";

			// Token: 0x040009AB RID: 2475
			public static string HoidongThanhly = "hoidong_thanhly";

			// Token: 0x040009AC RID: 2476
			public static string DiadiemThanhly = "diadiem_thanhly";

			// Token: 0x040009AD RID: 2477
			public static string YkienDexuat = "ykien_dexuat";

			// Token: 0x040009AE RID: 2478
			public static string ThoigianThanhlyTu = "thoigian_thanhly_tu";

			// Token: 0x040009AF RID: 2479
			public static string ThoigianThanhlyDen = "thoigian_thanhly_den";

			// Token: 0x040009B0 RID: 2480
			public static string NoiTru = "noi_tru";
		}
	}
}
