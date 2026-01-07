using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200023C RID: 572
	[Serializable]
	public class TBiendongThuoc : ActiveRecord<TBiendongThuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004718 RID: 18200 RVA: 0x0011F3A0 File Offset: 0x0011D5A0
		public TBiendongThuoc()
		{
			TBiendongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004719 RID: 18201 RVA: 0x0011F3BF File Offset: 0x0011D5BF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600471A RID: 18202 RVA: 0x0011F3CC File Offset: 0x0011D5CC
		public TBiendongThuoc(bool useDatabaseDefaults)
		{
			TBiendongThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600471B RID: 18203 RVA: 0x0011F3FE File Offset: 0x0011D5FE
		public TBiendongThuoc(object keyID)
		{
			TBiendongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600471C RID: 18204 RVA: 0x0011F41E File Offset: 0x0011D61E
		public TBiendongThuoc(string columnName, object columnValue)
		{
			TBiendongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600471D RID: 18205 RVA: 0x0011F43F File Offset: 0x0011D63F
		protected static void SetSQLProps()
		{
			TBiendongThuoc.GetTableSchema();
		}

		// Token: 0x0600471E RID: 18206 RVA: 0x0011F448 File Offset: 0x0011D648
		public static Query CreateQuery()
		{
			return new Query(TBiendongThuoc.Schema);
		}

		// Token: 0x1700182C RID: 6188
		// (get) Token: 0x0600471F RID: 18207 RVA: 0x0011F464 File Offset: 0x0011D664
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TBiendongThuoc>.BaseSchema == null)
				{
					TBiendongThuoc.SetSQLProps();
				}
				return RecordBase<TBiendongThuoc>.BaseSchema;
			}
		}

		// Token: 0x06004720 RID: 18208 RVA: 0x0011F490 File Offset: 0x0011D690
		private static void GetTableSchema()
		{
			if (!RecordBase<TBiendongThuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_biendong_thuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_biendong";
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
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_kho";
				tableColumn3.DataType = DbType.Int16;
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
				tableColumn5.ColumnName = "ngay_hethan";
				tableColumn5.DataType = DbType.DateTime;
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
				tableColumn6.ColumnName = "so_luong";
				tableColumn6.DataType = DbType.Decimal;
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
				tableColumn7.ColumnName = "sluong_chia";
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
				tableColumn8.ColumnName = "don_gia";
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
				tableColumn9.ColumnName = "thanh_tien";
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
				tableColumn10.ColumnName = "phu_thu";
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
				tableColumn11.ColumnName = "id_phieu_chitiet";
				tableColumn11.DataType = DbType.Int32;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "id_phieu";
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
				tableColumn13.ColumnName = "vat";
				tableColumn13.DataType = DbType.Int32;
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
				tableColumn14.ColumnName = "so_hoadon";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 50;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ma_nhacungcap";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 20;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ma_loaiphieu";
				tableColumn16.DataType = DbType.Byte;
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
				tableColumn17.ColumnName = "ten_loaiphieu";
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
				tableColumn18.ColumnName = "ngay_hoadon";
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
				tableColumn19.ColumnName = "ngay_biendong";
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
				tableColumn20.ColumnName = "id_nhanvien";
				tableColumn20.DataType = DbType.Int16;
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
				tableColumn21.ColumnName = "nguoi_tao";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 50;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ngay_tao";
				tableColumn22.DataType = DbType.DateTime;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "(getdate())";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "id_khoa_linh";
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
				tableColumn24.ColumnName = "gia_ban";
				tableColumn24.DataType = DbType.Decimal;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "((0))";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "gia_nhap";
				tableColumn25.DataType = DbType.Decimal;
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
				tableColumn26.ColumnName = "so_lo";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 20;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "id_thuockho";
				tableColumn27.DataType = DbType.Int64;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "id_chuyen";
				tableColumn28.DataType = DbType.Int64;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "kieu_thuocvattu";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 10;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "mota_them";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 255;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "so_chungtu_kemtheo";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 10;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "noitru";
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
				tableColumn33.ColumnName = "quay_thuoc";
				tableColumn33.DataType = DbType.Byte;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "gia_bhyt";
				tableColumn34.DataType = DbType.Decimal;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "gia_bhyt_cu";
				tableColumn35.DataType = DbType.Decimal;
				tableColumn35.MaxLength = 0;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "gia_phuthu_dungtuyen";
				tableColumn36.DataType = DbType.Decimal;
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
				tableColumn37.ColumnName = "gia_phuthu_traituyen";
				tableColumn37.DataType = DbType.Decimal;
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
				tableColumn38.ColumnName = "du_tru";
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
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "ngay_nhap";
				tableColumn39.DataType = DbType.DateTime;
				tableColumn39.MaxLength = 0;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "kieu_biendong";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 30;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "thuoc_vay";
				tableColumn41.DataType = DbType.Byte;
				tableColumn41.MaxLength = 0;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "id_benhnhan";
				tableColumn42.DataType = DbType.Int64;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "id_doituong_kcb";
				tableColumn43.DataType = DbType.Int16;
				tableColumn43.MaxLength = 0;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "ma_luotkham";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 10;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "so_dky";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 30;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "so_qdinhthau";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 30;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				RecordBase<TBiendongThuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_biendong_thuoc", table);
			}
		}

		// Token: 0x1700182D RID: 6189
		// (get) Token: 0x06004721 RID: 18209 RVA: 0x00120B4C File Offset: 0x0011ED4C
		// (set) Token: 0x06004722 RID: 18210 RVA: 0x00120B69 File Offset: 0x0011ED69
		[XmlAttribute("IdBiendong")]
		[Bindable(true)]
		public long IdBiendong
		{
			get
			{
				return base.GetColumnValue<long>(TBiendongThuoc.Columns.IdBiendong);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.IdBiendong, value);
			}
		}

		// Token: 0x1700182E RID: 6190
		// (get) Token: 0x06004723 RID: 18211 RVA: 0x00120B80 File Offset: 0x0011ED80
		// (set) Token: 0x06004724 RID: 18212 RVA: 0x00120B9D File Offset: 0x0011ED9D
		[Bindable(true)]
		[XmlAttribute("MaPhieu")]
		public string MaPhieu
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.MaPhieu);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.MaPhieu, value);
			}
		}

		// Token: 0x1700182F RID: 6191
		// (get) Token: 0x06004725 RID: 18213 RVA: 0x00120BB0 File Offset: 0x0011EDB0
		// (set) Token: 0x06004726 RID: 18214 RVA: 0x00120BCD File Offset: 0x0011EDCD
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public short? IdKho
		{
			get
			{
				return base.GetColumnValue<short?>(TBiendongThuoc.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.IdKho, value);
			}
		}

		// Token: 0x17001830 RID: 6192
		// (get) Token: 0x06004727 RID: 18215 RVA: 0x00120BE4 File Offset: 0x0011EDE4
		// (set) Token: 0x06004728 RID: 18216 RVA: 0x00120C01 File Offset: 0x0011EE01
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TBiendongThuoc.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001831 RID: 6193
		// (get) Token: 0x06004729 RID: 18217 RVA: 0x00120C18 File Offset: 0x0011EE18
		// (set) Token: 0x0600472A RID: 18218 RVA: 0x00120C35 File Offset: 0x0011EE35
		[XmlAttribute("NgayHethan")]
		[Bindable(true)]
		public DateTime? NgayHethan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TBiendongThuoc.Columns.NgayHethan);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.NgayHethan, value);
			}
		}

		// Token: 0x17001832 RID: 6194
		// (get) Token: 0x0600472B RID: 18219 RVA: 0x00120C4C File Offset: 0x0011EE4C
		// (set) Token: 0x0600472C RID: 18220 RVA: 0x00120C69 File Offset: 0x0011EE69
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public decimal? SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal?>(TBiendongThuoc.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.SoLuong, value);
			}
		}

		// Token: 0x17001833 RID: 6195
		// (get) Token: 0x0600472D RID: 18221 RVA: 0x00120C80 File Offset: 0x0011EE80
		// (set) Token: 0x0600472E RID: 18222 RVA: 0x00120C9D File Offset: 0x0011EE9D
		[XmlAttribute("SluongChia")]
		[Bindable(true)]
		public decimal? SluongChia
		{
			get
			{
				return base.GetColumnValue<decimal?>(TBiendongThuoc.Columns.SluongChia);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.SluongChia, value);
			}
		}

		// Token: 0x17001834 RID: 6196
		// (get) Token: 0x0600472F RID: 18223 RVA: 0x00120CB4 File Offset: 0x0011EEB4
		// (set) Token: 0x06004730 RID: 18224 RVA: 0x00120CD1 File Offset: 0x0011EED1
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(TBiendongThuoc.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.DonGia, value);
			}
		}

		// Token: 0x17001835 RID: 6197
		// (get) Token: 0x06004731 RID: 18225 RVA: 0x00120CE8 File Offset: 0x0011EEE8
		// (set) Token: 0x06004732 RID: 18226 RVA: 0x00120D05 File Offset: 0x0011EF05
		[XmlAttribute("ThanhTien")]
		[Bindable(true)]
		public decimal? ThanhTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(TBiendongThuoc.Columns.ThanhTien);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.ThanhTien, value);
			}
		}

		// Token: 0x17001836 RID: 6198
		// (get) Token: 0x06004733 RID: 18227 RVA: 0x00120D1C File Offset: 0x0011EF1C
		// (set) Token: 0x06004734 RID: 18228 RVA: 0x00120D39 File Offset: 0x0011EF39
		[Bindable(true)]
		[XmlAttribute("PhuThu")]
		public decimal? PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal?>(TBiendongThuoc.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.PhuThu, value);
			}
		}

		// Token: 0x17001837 RID: 6199
		// (get) Token: 0x06004735 RID: 18229 RVA: 0x00120D50 File Offset: 0x0011EF50
		// (set) Token: 0x06004736 RID: 18230 RVA: 0x00120D6D File Offset: 0x0011EF6D
		[XmlAttribute("IdPhieuChitiet")]
		[Bindable(true)]
		public int? IdPhieuChitiet
		{
			get
			{
				return base.GetColumnValue<int?>(TBiendongThuoc.Columns.IdPhieuChitiet);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.IdPhieuChitiet, value);
			}
		}

		// Token: 0x17001838 RID: 6200
		// (get) Token: 0x06004737 RID: 18231 RVA: 0x00120D84 File Offset: 0x0011EF84
		// (set) Token: 0x06004738 RID: 18232 RVA: 0x00120DA1 File Offset: 0x0011EFA1
		[Bindable(true)]
		[XmlAttribute("IdPhieu")]
		public int? IdPhieu
		{
			get
			{
				return base.GetColumnValue<int?>(TBiendongThuoc.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.IdPhieu, value);
			}
		}

		// Token: 0x17001839 RID: 6201
		// (get) Token: 0x06004739 RID: 18233 RVA: 0x00120DB8 File Offset: 0x0011EFB8
		// (set) Token: 0x0600473A RID: 18234 RVA: 0x00120DD5 File Offset: 0x0011EFD5
		[XmlAttribute("Vat")]
		[Bindable(true)]
		public int? Vat
		{
			get
			{
				return base.GetColumnValue<int?>(TBiendongThuoc.Columns.Vat);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.Vat, value);
			}
		}

		// Token: 0x1700183A RID: 6202
		// (get) Token: 0x0600473B RID: 18235 RVA: 0x00120DEC File Offset: 0x0011EFEC
		// (set) Token: 0x0600473C RID: 18236 RVA: 0x00120E09 File Offset: 0x0011F009
		[XmlAttribute("SoHoadon")]
		[Bindable(true)]
		public string SoHoadon
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.SoHoadon);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.SoHoadon, value);
			}
		}

		// Token: 0x1700183B RID: 6203
		// (get) Token: 0x0600473D RID: 18237 RVA: 0x00120E1C File Offset: 0x0011F01C
		// (set) Token: 0x0600473E RID: 18238 RVA: 0x00120E39 File Offset: 0x0011F039
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.MaNhacungcap);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.MaNhacungcap, value);
			}
		}

		// Token: 0x1700183C RID: 6204
		// (get) Token: 0x0600473F RID: 18239 RVA: 0x00120E4C File Offset: 0x0011F04C
		// (set) Token: 0x06004740 RID: 18240 RVA: 0x00120E69 File Offset: 0x0011F069
		[Bindable(true)]
		[XmlAttribute("MaLoaiphieu")]
		public byte? MaLoaiphieu
		{
			get
			{
				return base.GetColumnValue<byte?>(TBiendongThuoc.Columns.MaLoaiphieu);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.MaLoaiphieu, value);
			}
		}

		// Token: 0x1700183D RID: 6205
		// (get) Token: 0x06004741 RID: 18241 RVA: 0x00120E80 File Offset: 0x0011F080
		// (set) Token: 0x06004742 RID: 18242 RVA: 0x00120E9D File Offset: 0x0011F09D
		[XmlAttribute("TenLoaiphieu")]
		[Bindable(true)]
		public string TenLoaiphieu
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.TenLoaiphieu);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.TenLoaiphieu, value);
			}
		}

		// Token: 0x1700183E RID: 6206
		// (get) Token: 0x06004743 RID: 18243 RVA: 0x00120EB0 File Offset: 0x0011F0B0
		// (set) Token: 0x06004744 RID: 18244 RVA: 0x00120ECD File Offset: 0x0011F0CD
		[Bindable(true)]
		[XmlAttribute("NgayHoadon")]
		public DateTime? NgayHoadon
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TBiendongThuoc.Columns.NgayHoadon);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.NgayHoadon, value);
			}
		}

		// Token: 0x1700183F RID: 6207
		// (get) Token: 0x06004745 RID: 18245 RVA: 0x00120EE4 File Offset: 0x0011F0E4
		// (set) Token: 0x06004746 RID: 18246 RVA: 0x00120F01 File Offset: 0x0011F101
		[Bindable(true)]
		[XmlAttribute("NgayBiendong")]
		public DateTime? NgayBiendong
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TBiendongThuoc.Columns.NgayBiendong);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.NgayBiendong, value);
			}
		}

		// Token: 0x17001840 RID: 6208
		// (get) Token: 0x06004747 RID: 18247 RVA: 0x00120F18 File Offset: 0x0011F118
		// (set) Token: 0x06004748 RID: 18248 RVA: 0x00120F35 File Offset: 0x0011F135
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public short? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short?>(TBiendongThuoc.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17001841 RID: 6209
		// (get) Token: 0x06004749 RID: 18249 RVA: 0x00120F4C File Offset: 0x0011F14C
		// (set) Token: 0x0600474A RID: 18250 RVA: 0x00120F69 File Offset: 0x0011F169
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001842 RID: 6210
		// (get) Token: 0x0600474B RID: 18251 RVA: 0x00120F7C File Offset: 0x0011F17C
		// (set) Token: 0x0600474C RID: 18252 RVA: 0x00120F99 File Offset: 0x0011F199
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TBiendongThuoc.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001843 RID: 6211
		// (get) Token: 0x0600474D RID: 18253 RVA: 0x00120FB0 File Offset: 0x0011F1B0
		// (set) Token: 0x0600474E RID: 18254 RVA: 0x00120FCD File Offset: 0x0011F1CD
		[XmlAttribute("IdKhoaLinh")]
		[Bindable(true)]
		public short? IdKhoaLinh
		{
			get
			{
				return base.GetColumnValue<short?>(TBiendongThuoc.Columns.IdKhoaLinh);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.IdKhoaLinh, value);
			}
		}

		// Token: 0x17001844 RID: 6212
		// (get) Token: 0x0600474F RID: 18255 RVA: 0x00120FE4 File Offset: 0x0011F1E4
		// (set) Token: 0x06004750 RID: 18256 RVA: 0x00121001 File Offset: 0x0011F201
		[XmlAttribute("GiaBan")]
		[Bindable(true)]
		public decimal? GiaBan
		{
			get
			{
				return base.GetColumnValue<decimal?>(TBiendongThuoc.Columns.GiaBan);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.GiaBan, value);
			}
		}

		// Token: 0x17001845 RID: 6213
		// (get) Token: 0x06004751 RID: 18257 RVA: 0x00121018 File Offset: 0x0011F218
		// (set) Token: 0x06004752 RID: 18258 RVA: 0x00121035 File Offset: 0x0011F235
		[Bindable(true)]
		[XmlAttribute("GiaNhap")]
		public decimal? GiaNhap
		{
			get
			{
				return base.GetColumnValue<decimal?>(TBiendongThuoc.Columns.GiaNhap);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.GiaNhap, value);
			}
		}

		// Token: 0x17001846 RID: 6214
		// (get) Token: 0x06004753 RID: 18259 RVA: 0x0012104C File Offset: 0x0011F24C
		// (set) Token: 0x06004754 RID: 18260 RVA: 0x00121069 File Offset: 0x0011F269
		[XmlAttribute("SoLo")]
		[Bindable(true)]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.SoLo, value);
			}
		}

		// Token: 0x17001847 RID: 6215
		// (get) Token: 0x06004755 RID: 18261 RVA: 0x0012107C File Offset: 0x0011F27C
		// (set) Token: 0x06004756 RID: 18262 RVA: 0x00121099 File Offset: 0x0011F299
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
		public long? IdThuockho
		{
			get
			{
				return base.GetColumnValue<long?>(TBiendongThuoc.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.IdThuockho, value);
			}
		}

		// Token: 0x17001848 RID: 6216
		// (get) Token: 0x06004757 RID: 18263 RVA: 0x001210B0 File Offset: 0x0011F2B0
		// (set) Token: 0x06004758 RID: 18264 RVA: 0x001210CD File Offset: 0x0011F2CD
		[XmlAttribute("IdChuyen")]
		[Bindable(true)]
		public long? IdChuyen
		{
			get
			{
				return base.GetColumnValue<long?>(TBiendongThuoc.Columns.IdChuyen);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.IdChuyen, value);
			}
		}

		// Token: 0x17001849 RID: 6217
		// (get) Token: 0x06004759 RID: 18265 RVA: 0x001210E4 File Offset: 0x0011F2E4
		// (set) Token: 0x0600475A RID: 18266 RVA: 0x00121101 File Offset: 0x0011F301
		[XmlAttribute("KieuThuocvattu")]
		[Bindable(true)]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x1700184A RID: 6218
		// (get) Token: 0x0600475B RID: 18267 RVA: 0x00121114 File Offset: 0x0011F314
		// (set) Token: 0x0600475C RID: 18268 RVA: 0x00121131 File Offset: 0x0011F331
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.MotaThem, value);
			}
		}

		// Token: 0x1700184B RID: 6219
		// (get) Token: 0x0600475D RID: 18269 RVA: 0x00121144 File Offset: 0x0011F344
		// (set) Token: 0x0600475E RID: 18270 RVA: 0x00121161 File Offset: 0x0011F361
		[XmlAttribute("SoChungtuKemtheo")]
		[Bindable(true)]
		public string SoChungtuKemtheo
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.SoChungtuKemtheo);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.SoChungtuKemtheo, value);
			}
		}

		// Token: 0x1700184C RID: 6220
		// (get) Token: 0x0600475F RID: 18271 RVA: 0x00121174 File Offset: 0x0011F374
		// (set) Token: 0x06004760 RID: 18272 RVA: 0x00121191 File Offset: 0x0011F391
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(TBiendongThuoc.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.Noitru, value);
			}
		}

		// Token: 0x1700184D RID: 6221
		// (get) Token: 0x06004761 RID: 18273 RVA: 0x001211A8 File Offset: 0x0011F3A8
		// (set) Token: 0x06004762 RID: 18274 RVA: 0x001211C5 File Offset: 0x0011F3C5
		[Bindable(true)]
		[XmlAttribute("QuayThuoc")]
		public byte? QuayThuoc
		{
			get
			{
				return base.GetColumnValue<byte?>(TBiendongThuoc.Columns.QuayThuoc);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.QuayThuoc, value);
			}
		}

		// Token: 0x1700184E RID: 6222
		// (get) Token: 0x06004763 RID: 18275 RVA: 0x001211DC File Offset: 0x0011F3DC
		// (set) Token: 0x06004764 RID: 18276 RVA: 0x001211F9 File Offset: 0x0011F3F9
		[XmlAttribute("GiaBhyt")]
		[Bindable(true)]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(TBiendongThuoc.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x1700184F RID: 6223
		// (get) Token: 0x06004765 RID: 18277 RVA: 0x00121210 File Offset: 0x0011F410
		// (set) Token: 0x06004766 RID: 18278 RVA: 0x0012122D File Offset: 0x0011F42D
		[XmlAttribute("GiaBhytCu")]
		[Bindable(true)]
		public decimal? GiaBhytCu
		{
			get
			{
				return base.GetColumnValue<decimal?>(TBiendongThuoc.Columns.GiaBhytCu);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.GiaBhytCu, value);
			}
		}

		// Token: 0x17001850 RID: 6224
		// (get) Token: 0x06004767 RID: 18279 RVA: 0x00121244 File Offset: 0x0011F444
		// (set) Token: 0x06004768 RID: 18280 RVA: 0x00121261 File Offset: 0x0011F461
		[XmlAttribute("GiaPhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? GiaPhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TBiendongThuoc.Columns.GiaPhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.GiaPhuthuDungtuyen, value);
			}
		}

		// Token: 0x17001851 RID: 6225
		// (get) Token: 0x06004769 RID: 18281 RVA: 0x00121278 File Offset: 0x0011F478
		// (set) Token: 0x0600476A RID: 18282 RVA: 0x00121295 File Offset: 0x0011F495
		[XmlAttribute("GiaPhuthuTraituyen")]
		[Bindable(true)]
		public decimal? GiaPhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TBiendongThuoc.Columns.GiaPhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.GiaPhuthuTraituyen, value);
			}
		}

		// Token: 0x17001852 RID: 6226
		// (get) Token: 0x0600476B RID: 18283 RVA: 0x001212AC File Offset: 0x0011F4AC
		// (set) Token: 0x0600476C RID: 18284 RVA: 0x001212C9 File Offset: 0x0011F4C9
		[XmlAttribute("DuTru")]
		[Bindable(true)]
		public byte? DuTru
		{
			get
			{
				return base.GetColumnValue<byte?>(TBiendongThuoc.Columns.DuTru);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.DuTru, value);
			}
		}

		// Token: 0x17001853 RID: 6227
		// (get) Token: 0x0600476D RID: 18285 RVA: 0x001212E0 File Offset: 0x0011F4E0
		// (set) Token: 0x0600476E RID: 18286 RVA: 0x001212FD File Offset: 0x0011F4FD
		[XmlAttribute("NgayNhap")]
		[Bindable(true)]
		public DateTime? NgayNhap
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TBiendongThuoc.Columns.NgayNhap);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.NgayNhap, value);
			}
		}

		// Token: 0x17001854 RID: 6228
		// (get) Token: 0x0600476F RID: 18287 RVA: 0x00121314 File Offset: 0x0011F514
		// (set) Token: 0x06004770 RID: 18288 RVA: 0x00121331 File Offset: 0x0011F531
		[XmlAttribute("KieuBiendong")]
		[Bindable(true)]
		public string KieuBiendong
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.KieuBiendong);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.KieuBiendong, value);
			}
		}

		// Token: 0x17001855 RID: 6229
		// (get) Token: 0x06004771 RID: 18289 RVA: 0x00121344 File Offset: 0x0011F544
		// (set) Token: 0x06004772 RID: 18290 RVA: 0x00121361 File Offset: 0x0011F561
		[XmlAttribute("ThuocVay")]
		[Bindable(true)]
		public byte? ThuocVay
		{
			get
			{
				return base.GetColumnValue<byte?>(TBiendongThuoc.Columns.ThuocVay);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.ThuocVay, value);
			}
		}

		// Token: 0x17001856 RID: 6230
		// (get) Token: 0x06004773 RID: 18291 RVA: 0x00121378 File Offset: 0x0011F578
		// (set) Token: 0x06004774 RID: 18292 RVA: 0x00121395 File Offset: 0x0011F595
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(TBiendongThuoc.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17001857 RID: 6231
		// (get) Token: 0x06004775 RID: 18293 RVA: 0x001213AC File Offset: 0x0011F5AC
		// (set) Token: 0x06004776 RID: 18294 RVA: 0x001213C9 File Offset: 0x0011F5C9
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
		public short? IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short?>(TBiendongThuoc.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x17001858 RID: 6232
		// (get) Token: 0x06004777 RID: 18295 RVA: 0x001213E0 File Offset: 0x0011F5E0
		// (set) Token: 0x06004778 RID: 18296 RVA: 0x001213FD File Offset: 0x0011F5FD
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17001859 RID: 6233
		// (get) Token: 0x06004779 RID: 18297 RVA: 0x00121410 File Offset: 0x0011F610
		// (set) Token: 0x0600477A RID: 18298 RVA: 0x0012142D File Offset: 0x0011F62D
		[XmlAttribute("SoDky")]
		[Bindable(true)]
		public string SoDky
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.SoDky);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.SoDky, value);
			}
		}

		// Token: 0x1700185A RID: 6234
		// (get) Token: 0x0600477B RID: 18299 RVA: 0x00121440 File Offset: 0x0011F640
		// (set) Token: 0x0600477C RID: 18300 RVA: 0x0012145D File Offset: 0x0011F65D
		[XmlAttribute("SoQdinhthau")]
		[Bindable(true)]
		public string SoQdinhthau
		{
			get
			{
				return base.GetColumnValue<string>(TBiendongThuoc.Columns.SoQdinhthau);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.SoQdinhthau, value);
			}
		}

		// Token: 0x0600477D RID: 18301 RVA: 0x00121470 File Offset: 0x0011F670
		public static void Insert(string varMaPhieu, short? varIdKho, int varIdThuoc, DateTime? varNgayHethan, decimal? varSoLuong, decimal? varSluongChia, decimal? varDonGia, decimal? varThanhTien, decimal? varPhuThu, int? varIdPhieuChitiet, int? varIdPhieu, int? varVat, string varSoHoadon, string varMaNhacungcap, byte? varMaLoaiphieu, string varTenLoaiphieu, DateTime? varNgayHoadon, DateTime? varNgayBiendong, short? varIdNhanvien, string varNguoiTao, DateTime? varNgayTao, short? varIdKhoaLinh, decimal? varGiaBan, decimal? varGiaNhap, string varSoLo, long? varIdThuockho, long? varIdChuyen, string varKieuThuocvattu, string varMotaThem, string varSoChungtuKemtheo, byte? varNoitru, byte? varQuayThuoc, decimal? varGiaBhyt, decimal? varGiaBhytCu, decimal? varGiaPhuthuDungtuyen, decimal? varGiaPhuthuTraituyen, byte? varDuTru, DateTime? varNgayNhap, string varKieuBiendong, byte? varThuocVay, long? varIdBenhnhan, short? varIdDoituongKcb, string varMaLuotkham, string varSoDky, string varSoQdinhthau)
		{
			TBiendongThuoc tbiendongThuoc = new TBiendongThuoc();
			tbiendongThuoc.MaPhieu = varMaPhieu;
			tbiendongThuoc.IdKho = varIdKho;
			tbiendongThuoc.IdThuoc = varIdThuoc;
			tbiendongThuoc.NgayHethan = varNgayHethan;
			tbiendongThuoc.SoLuong = varSoLuong;
			tbiendongThuoc.SluongChia = varSluongChia;
			tbiendongThuoc.DonGia = varDonGia;
			tbiendongThuoc.ThanhTien = varThanhTien;
			tbiendongThuoc.PhuThu = varPhuThu;
			tbiendongThuoc.IdPhieuChitiet = varIdPhieuChitiet;
			tbiendongThuoc.IdPhieu = varIdPhieu;
			tbiendongThuoc.Vat = varVat;
			tbiendongThuoc.SoHoadon = varSoHoadon;
			tbiendongThuoc.MaNhacungcap = varMaNhacungcap;
			tbiendongThuoc.MaLoaiphieu = varMaLoaiphieu;
			tbiendongThuoc.TenLoaiphieu = varTenLoaiphieu;
			tbiendongThuoc.NgayHoadon = varNgayHoadon;
			tbiendongThuoc.NgayBiendong = varNgayBiendong;
			tbiendongThuoc.IdNhanvien = varIdNhanvien;
			tbiendongThuoc.NguoiTao = varNguoiTao;
			tbiendongThuoc.NgayTao = varNgayTao;
			tbiendongThuoc.IdKhoaLinh = varIdKhoaLinh;
			tbiendongThuoc.GiaBan = varGiaBan;
			tbiendongThuoc.GiaNhap = varGiaNhap;
			tbiendongThuoc.SoLo = varSoLo;
			tbiendongThuoc.IdThuockho = varIdThuockho;
			tbiendongThuoc.IdChuyen = varIdChuyen;
			tbiendongThuoc.KieuThuocvattu = varKieuThuocvattu;
			tbiendongThuoc.MotaThem = varMotaThem;
			tbiendongThuoc.SoChungtuKemtheo = varSoChungtuKemtheo;
			tbiendongThuoc.Noitru = varNoitru;
			tbiendongThuoc.QuayThuoc = varQuayThuoc;
			tbiendongThuoc.GiaBhyt = varGiaBhyt;
			tbiendongThuoc.GiaBhytCu = varGiaBhytCu;
			tbiendongThuoc.GiaPhuthuDungtuyen = varGiaPhuthuDungtuyen;
			tbiendongThuoc.GiaPhuthuTraituyen = varGiaPhuthuTraituyen;
			tbiendongThuoc.DuTru = varDuTru;
			tbiendongThuoc.NgayNhap = varNgayNhap;
			tbiendongThuoc.KieuBiendong = varKieuBiendong;
			tbiendongThuoc.ThuocVay = varThuocVay;
			tbiendongThuoc.IdBenhnhan = varIdBenhnhan;
			tbiendongThuoc.IdDoituongKcb = varIdDoituongKcb;
			tbiendongThuoc.MaLuotkham = varMaLuotkham;
			tbiendongThuoc.SoDky = varSoDky;
			tbiendongThuoc.SoQdinhthau = varSoQdinhthau;
			if (HttpContext.Current != null)
			{
				tbiendongThuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tbiendongThuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600477E RID: 18302 RVA: 0x00121654 File Offset: 0x0011F854
		public static void Update(long varIdBiendong, string varMaPhieu, short? varIdKho, int varIdThuoc, DateTime? varNgayHethan, decimal? varSoLuong, decimal? varSluongChia, decimal? varDonGia, decimal? varThanhTien, decimal? varPhuThu, int? varIdPhieuChitiet, int? varIdPhieu, int? varVat, string varSoHoadon, string varMaNhacungcap, byte? varMaLoaiphieu, string varTenLoaiphieu, DateTime? varNgayHoadon, DateTime? varNgayBiendong, short? varIdNhanvien, string varNguoiTao, DateTime? varNgayTao, short? varIdKhoaLinh, decimal? varGiaBan, decimal? varGiaNhap, string varSoLo, long? varIdThuockho, long? varIdChuyen, string varKieuThuocvattu, string varMotaThem, string varSoChungtuKemtheo, byte? varNoitru, byte? varQuayThuoc, decimal? varGiaBhyt, decimal? varGiaBhytCu, decimal? varGiaPhuthuDungtuyen, decimal? varGiaPhuthuTraituyen, byte? varDuTru, DateTime? varNgayNhap, string varKieuBiendong, byte? varThuocVay, long? varIdBenhnhan, short? varIdDoituongKcb, string varMaLuotkham, string varSoDky, string varSoQdinhthau)
		{
			TBiendongThuoc tbiendongThuoc = new TBiendongThuoc();
			tbiendongThuoc.IdBiendong = varIdBiendong;
			tbiendongThuoc.MaPhieu = varMaPhieu;
			tbiendongThuoc.IdKho = varIdKho;
			tbiendongThuoc.IdThuoc = varIdThuoc;
			tbiendongThuoc.NgayHethan = varNgayHethan;
			tbiendongThuoc.SoLuong = varSoLuong;
			tbiendongThuoc.SluongChia = varSluongChia;
			tbiendongThuoc.DonGia = varDonGia;
			tbiendongThuoc.ThanhTien = varThanhTien;
			tbiendongThuoc.PhuThu = varPhuThu;
			tbiendongThuoc.IdPhieuChitiet = varIdPhieuChitiet;
			tbiendongThuoc.IdPhieu = varIdPhieu;
			tbiendongThuoc.Vat = varVat;
			tbiendongThuoc.SoHoadon = varSoHoadon;
			tbiendongThuoc.MaNhacungcap = varMaNhacungcap;
			tbiendongThuoc.MaLoaiphieu = varMaLoaiphieu;
			tbiendongThuoc.TenLoaiphieu = varTenLoaiphieu;
			tbiendongThuoc.NgayHoadon = varNgayHoadon;
			tbiendongThuoc.NgayBiendong = varNgayBiendong;
			tbiendongThuoc.IdNhanvien = varIdNhanvien;
			tbiendongThuoc.NguoiTao = varNguoiTao;
			tbiendongThuoc.NgayTao = varNgayTao;
			tbiendongThuoc.IdKhoaLinh = varIdKhoaLinh;
			tbiendongThuoc.GiaBan = varGiaBan;
			tbiendongThuoc.GiaNhap = varGiaNhap;
			tbiendongThuoc.SoLo = varSoLo;
			tbiendongThuoc.IdThuockho = varIdThuockho;
			tbiendongThuoc.IdChuyen = varIdChuyen;
			tbiendongThuoc.KieuThuocvattu = varKieuThuocvattu;
			tbiendongThuoc.MotaThem = varMotaThem;
			tbiendongThuoc.SoChungtuKemtheo = varSoChungtuKemtheo;
			tbiendongThuoc.Noitru = varNoitru;
			tbiendongThuoc.QuayThuoc = varQuayThuoc;
			tbiendongThuoc.GiaBhyt = varGiaBhyt;
			tbiendongThuoc.GiaBhytCu = varGiaBhytCu;
			tbiendongThuoc.GiaPhuthuDungtuyen = varGiaPhuthuDungtuyen;
			tbiendongThuoc.GiaPhuthuTraituyen = varGiaPhuthuTraituyen;
			tbiendongThuoc.DuTru = varDuTru;
			tbiendongThuoc.NgayNhap = varNgayNhap;
			tbiendongThuoc.KieuBiendong = varKieuBiendong;
			tbiendongThuoc.ThuocVay = varThuocVay;
			tbiendongThuoc.IdBenhnhan = varIdBenhnhan;
			tbiendongThuoc.IdDoituongKcb = varIdDoituongKcb;
			tbiendongThuoc.MaLuotkham = varMaLuotkham;
			tbiendongThuoc.SoDky = varSoDky;
			tbiendongThuoc.SoQdinhthau = varSoQdinhthau;
			tbiendongThuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				tbiendongThuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tbiendongThuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700185B RID: 6235
		// (get) Token: 0x0600477F RID: 18303 RVA: 0x0012184C File Offset: 0x0011FA4C
		public static TableSchema.TableColumn IdBiendongColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[0];
			}
		}

		// Token: 0x1700185C RID: 6236
		// (get) Token: 0x06004780 RID: 18304 RVA: 0x00121870 File Offset: 0x0011FA70
		public static TableSchema.TableColumn MaPhieuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[1];
			}
		}

		// Token: 0x1700185D RID: 6237
		// (get) Token: 0x06004781 RID: 18305 RVA: 0x00121894 File Offset: 0x0011FA94
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[2];
			}
		}

		// Token: 0x1700185E RID: 6238
		// (get) Token: 0x06004782 RID: 18306 RVA: 0x001218B8 File Offset: 0x0011FAB8
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[3];
			}
		}

		// Token: 0x1700185F RID: 6239
		// (get) Token: 0x06004783 RID: 18307 RVA: 0x001218DC File Offset: 0x0011FADC
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[4];
			}
		}

		// Token: 0x17001860 RID: 6240
		// (get) Token: 0x06004784 RID: 18308 RVA: 0x00121900 File Offset: 0x0011FB00
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[5];
			}
		}

		// Token: 0x17001861 RID: 6241
		// (get) Token: 0x06004785 RID: 18309 RVA: 0x00121924 File Offset: 0x0011FB24
		public static TableSchema.TableColumn SluongChiaColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[6];
			}
		}

		// Token: 0x17001862 RID: 6242
		// (get) Token: 0x06004786 RID: 18310 RVA: 0x00121948 File Offset: 0x0011FB48
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[7];
			}
		}

		// Token: 0x17001863 RID: 6243
		// (get) Token: 0x06004787 RID: 18311 RVA: 0x0012196C File Offset: 0x0011FB6C
		public static TableSchema.TableColumn ThanhTienColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[8];
			}
		}

		// Token: 0x17001864 RID: 6244
		// (get) Token: 0x06004788 RID: 18312 RVA: 0x00121990 File Offset: 0x0011FB90
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[9];
			}
		}

		// Token: 0x17001865 RID: 6245
		// (get) Token: 0x06004789 RID: 18313 RVA: 0x001219B4 File Offset: 0x0011FBB4
		public static TableSchema.TableColumn IdPhieuChitietColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[10];
			}
		}

		// Token: 0x17001866 RID: 6246
		// (get) Token: 0x0600478A RID: 18314 RVA: 0x001219D8 File Offset: 0x0011FBD8
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[11];
			}
		}

		// Token: 0x17001867 RID: 6247
		// (get) Token: 0x0600478B RID: 18315 RVA: 0x001219FC File Offset: 0x0011FBFC
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[12];
			}
		}

		// Token: 0x17001868 RID: 6248
		// (get) Token: 0x0600478C RID: 18316 RVA: 0x00121A20 File Offset: 0x0011FC20
		public static TableSchema.TableColumn SoHoadonColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[13];
			}
		}

		// Token: 0x17001869 RID: 6249
		// (get) Token: 0x0600478D RID: 18317 RVA: 0x00121A44 File Offset: 0x0011FC44
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[14];
			}
		}

		// Token: 0x1700186A RID: 6250
		// (get) Token: 0x0600478E RID: 18318 RVA: 0x00121A68 File Offset: 0x0011FC68
		public static TableSchema.TableColumn MaLoaiphieuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[15];
			}
		}

		// Token: 0x1700186B RID: 6251
		// (get) Token: 0x0600478F RID: 18319 RVA: 0x00121A8C File Offset: 0x0011FC8C
		public static TableSchema.TableColumn TenLoaiphieuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[16];
			}
		}

		// Token: 0x1700186C RID: 6252
		// (get) Token: 0x06004790 RID: 18320 RVA: 0x00121AB0 File Offset: 0x0011FCB0
		public static TableSchema.TableColumn NgayHoadonColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[17];
			}
		}

		// Token: 0x1700186D RID: 6253
		// (get) Token: 0x06004791 RID: 18321 RVA: 0x00121AD4 File Offset: 0x0011FCD4
		public static TableSchema.TableColumn NgayBiendongColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[18];
			}
		}

		// Token: 0x1700186E RID: 6254
		// (get) Token: 0x06004792 RID: 18322 RVA: 0x00121AF8 File Offset: 0x0011FCF8
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[19];
			}
		}

		// Token: 0x1700186F RID: 6255
		// (get) Token: 0x06004793 RID: 18323 RVA: 0x00121B1C File Offset: 0x0011FD1C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[20];
			}
		}

		// Token: 0x17001870 RID: 6256
		// (get) Token: 0x06004794 RID: 18324 RVA: 0x00121B40 File Offset: 0x0011FD40
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[21];
			}
		}

		// Token: 0x17001871 RID: 6257
		// (get) Token: 0x06004795 RID: 18325 RVA: 0x00121B64 File Offset: 0x0011FD64
		public static TableSchema.TableColumn IdKhoaLinhColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[22];
			}
		}

		// Token: 0x17001872 RID: 6258
		// (get) Token: 0x06004796 RID: 18326 RVA: 0x00121B88 File Offset: 0x0011FD88
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[23];
			}
		}

		// Token: 0x17001873 RID: 6259
		// (get) Token: 0x06004797 RID: 18327 RVA: 0x00121BAC File Offset: 0x0011FDAC
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[24];
			}
		}

		// Token: 0x17001874 RID: 6260
		// (get) Token: 0x06004798 RID: 18328 RVA: 0x00121BD0 File Offset: 0x0011FDD0
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[25];
			}
		}

		// Token: 0x17001875 RID: 6261
		// (get) Token: 0x06004799 RID: 18329 RVA: 0x00121BF4 File Offset: 0x0011FDF4
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[26];
			}
		}

		// Token: 0x17001876 RID: 6262
		// (get) Token: 0x0600479A RID: 18330 RVA: 0x00121C18 File Offset: 0x0011FE18
		public static TableSchema.TableColumn IdChuyenColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[27];
			}
		}

		// Token: 0x17001877 RID: 6263
		// (get) Token: 0x0600479B RID: 18331 RVA: 0x00121C3C File Offset: 0x0011FE3C
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[28];
			}
		}

		// Token: 0x17001878 RID: 6264
		// (get) Token: 0x0600479C RID: 18332 RVA: 0x00121C60 File Offset: 0x0011FE60
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[29];
			}
		}

		// Token: 0x17001879 RID: 6265
		// (get) Token: 0x0600479D RID: 18333 RVA: 0x00121C84 File Offset: 0x0011FE84
		public static TableSchema.TableColumn SoChungtuKemtheoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[30];
			}
		}

		// Token: 0x1700187A RID: 6266
		// (get) Token: 0x0600479E RID: 18334 RVA: 0x00121CA8 File Offset: 0x0011FEA8
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[31];
			}
		}

		// Token: 0x1700187B RID: 6267
		// (get) Token: 0x0600479F RID: 18335 RVA: 0x00121CCC File Offset: 0x0011FECC
		public static TableSchema.TableColumn QuayThuocColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[32];
			}
		}

		// Token: 0x1700187C RID: 6268
		// (get) Token: 0x060047A0 RID: 18336 RVA: 0x00121CF0 File Offset: 0x0011FEF0
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[33];
			}
		}

		// Token: 0x1700187D RID: 6269
		// (get) Token: 0x060047A1 RID: 18337 RVA: 0x00121D14 File Offset: 0x0011FF14
		public static TableSchema.TableColumn GiaBhytCuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[34];
			}
		}

		// Token: 0x1700187E RID: 6270
		// (get) Token: 0x060047A2 RID: 18338 RVA: 0x00121D38 File Offset: 0x0011FF38
		public static TableSchema.TableColumn GiaPhuthuDungtuyenColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[35];
			}
		}

		// Token: 0x1700187F RID: 6271
		// (get) Token: 0x060047A3 RID: 18339 RVA: 0x00121D5C File Offset: 0x0011FF5C
		public static TableSchema.TableColumn GiaPhuthuTraituyenColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[36];
			}
		}

		// Token: 0x17001880 RID: 6272
		// (get) Token: 0x060047A4 RID: 18340 RVA: 0x00121D80 File Offset: 0x0011FF80
		public static TableSchema.TableColumn DuTruColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[37];
			}
		}

		// Token: 0x17001881 RID: 6273
		// (get) Token: 0x060047A5 RID: 18341 RVA: 0x00121DA4 File Offset: 0x0011FFA4
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[38];
			}
		}

		// Token: 0x17001882 RID: 6274
		// (get) Token: 0x060047A6 RID: 18342 RVA: 0x00121DC8 File Offset: 0x0011FFC8
		public static TableSchema.TableColumn KieuBiendongColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[39];
			}
		}

		// Token: 0x17001883 RID: 6275
		// (get) Token: 0x060047A7 RID: 18343 RVA: 0x00121DEC File Offset: 0x0011FFEC
		public static TableSchema.TableColumn ThuocVayColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[40];
			}
		}

		// Token: 0x17001884 RID: 6276
		// (get) Token: 0x060047A8 RID: 18344 RVA: 0x00121E10 File Offset: 0x00120010
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[41];
			}
		}

		// Token: 0x17001885 RID: 6277
		// (get) Token: 0x060047A9 RID: 18345 RVA: 0x00121E34 File Offset: 0x00120034
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[42];
			}
		}

		// Token: 0x17001886 RID: 6278
		// (get) Token: 0x060047AA RID: 18346 RVA: 0x00121E58 File Offset: 0x00120058
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[43];
			}
		}

		// Token: 0x17001887 RID: 6279
		// (get) Token: 0x060047AB RID: 18347 RVA: 0x00121E7C File Offset: 0x0012007C
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[44];
			}
		}

		// Token: 0x17001888 RID: 6280
		// (get) Token: 0x060047AC RID: 18348 RVA: 0x00121EA0 File Offset: 0x001200A0
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[45];
			}
		}

		// Token: 0x060047AD RID: 18349 RVA: 0x00121EC4 File Offset: 0x001200C4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060047AE RID: 18350 RVA: 0x00121EDC File Offset: 0x001200DC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060047AF RID: 18351 RVA: 0x00121EF4 File Offset: 0x001200F4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060047B0 RID: 18352 RVA: 0x00121EFC File Offset: 0x001200FC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060047B1 RID: 18353 RVA: 0x00121F05 File Offset: 0x00120105
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060047B2 RID: 18354 RVA: 0x00121F0E File Offset: 0x0012010E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060047B3 RID: 18355 RVA: 0x00121F18 File Offset: 0x00120118
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060047B4 RID: 18356 RVA: 0x00121F30 File Offset: 0x00120130
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060047B5 RID: 18357 RVA: 0x00121F48 File Offset: 0x00120148
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060047B6 RID: 18358 RVA: 0x00121F60 File Offset: 0x00120160
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060047B7 RID: 18359 RVA: 0x00121F78 File Offset: 0x00120178
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060047B8 RID: 18360 RVA: 0x00121F90 File Offset: 0x00120190
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060047B9 RID: 18361 RVA: 0x00121FA7 File Offset: 0x001201A7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060047BA RID: 18362 RVA: 0x00121FAF File Offset: 0x001201AF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060047BB RID: 18363 RVA: 0x00121FB7 File Offset: 0x001201B7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060047BC RID: 18364 RVA: 0x00121FC0 File Offset: 0x001201C0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060047BD RID: 18365 RVA: 0x00121FD8 File Offset: 0x001201D8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060047BE RID: 18366 RVA: 0x00121FF0 File Offset: 0x001201F0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060047BF RID: 18367 RVA: 0x00122008 File Offset: 0x00120208
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060047C0 RID: 18368 RVA: 0x0012201F File Offset: 0x0012021F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060047C1 RID: 18369 RVA: 0x0012202C File Offset: 0x0012022C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060047C2 RID: 18370 RVA: 0x00122044 File Offset: 0x00120244
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060047C3 RID: 18371 RVA: 0x0012205C File Offset: 0x0012025C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060047C4 RID: 18372 RVA: 0x00122074 File Offset: 0x00120274
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060047C5 RID: 18373 RVA: 0x0012208C File Offset: 0x0012028C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060047C6 RID: 18374 RVA: 0x001220A4 File Offset: 0x001202A4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060047C7 RID: 18375 RVA: 0x001220B0 File Offset: 0x001202B0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060047C8 RID: 18376 RVA: 0x001220C7 File Offset: 0x001202C7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060047C9 RID: 18377 RVA: 0x001220D0 File Offset: 0x001202D0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060047CA RID: 18378 RVA: 0x001220DC File Offset: 0x001202DC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060047CB RID: 18379 RVA: 0x001220F3 File Offset: 0x001202F3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060047CC RID: 18380 RVA: 0x001220FB File Offset: 0x001202FB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060047CD RID: 18381 RVA: 0x00122103 File Offset: 0x00120303
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060047CE RID: 18382 RVA: 0x0012210C File Offset: 0x0012030C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060047CF RID: 18383 RVA: 0x00122123 File Offset: 0x00120323
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060047D0 RID: 18384 RVA: 0x0012212C File Offset: 0x0012032C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060047D1 RID: 18385 RVA: 0x00122143 File Offset: 0x00120343
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060047D2 RID: 18386 RVA: 0x0012214C File Offset: 0x0012034C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060047D3 RID: 18387 RVA: 0x00122164 File Offset: 0x00120364
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060047D4 RID: 18388 RVA: 0x0012217C File Offset: 0x0012037C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200023D RID: 573
		public struct Columns
		{
			// Token: 0x04000D1F RID: 3359
			public static string IdBiendong = "id_biendong";

			// Token: 0x04000D20 RID: 3360
			public static string MaPhieu = "ma_phieu";

			// Token: 0x04000D21 RID: 3361
			public static string IdKho = "id_kho";

			// Token: 0x04000D22 RID: 3362
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000D23 RID: 3363
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000D24 RID: 3364
			public static string SoLuong = "so_luong";

			// Token: 0x04000D25 RID: 3365
			public static string SluongChia = "sluong_chia";

			// Token: 0x04000D26 RID: 3366
			public static string DonGia = "don_gia";

			// Token: 0x04000D27 RID: 3367
			public static string ThanhTien = "thanh_tien";

			// Token: 0x04000D28 RID: 3368
			public static string PhuThu = "phu_thu";

			// Token: 0x04000D29 RID: 3369
			public static string IdPhieuChitiet = "id_phieu_chitiet";

			// Token: 0x04000D2A RID: 3370
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000D2B RID: 3371
			public static string Vat = "vat";

			// Token: 0x04000D2C RID: 3372
			public static string SoHoadon = "so_hoadon";

			// Token: 0x04000D2D RID: 3373
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04000D2E RID: 3374
			public static string MaLoaiphieu = "ma_loaiphieu";

			// Token: 0x04000D2F RID: 3375
			public static string TenLoaiphieu = "ten_loaiphieu";

			// Token: 0x04000D30 RID: 3376
			public static string NgayHoadon = "ngay_hoadon";

			// Token: 0x04000D31 RID: 3377
			public static string NgayBiendong = "ngay_biendong";

			// Token: 0x04000D32 RID: 3378
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000D33 RID: 3379
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000D34 RID: 3380
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000D35 RID: 3381
			public static string IdKhoaLinh = "id_khoa_linh";

			// Token: 0x04000D36 RID: 3382
			public static string GiaBan = "gia_ban";

			// Token: 0x04000D37 RID: 3383
			public static string GiaNhap = "gia_nhap";

			// Token: 0x04000D38 RID: 3384
			public static string SoLo = "so_lo";

			// Token: 0x04000D39 RID: 3385
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000D3A RID: 3386
			public static string IdChuyen = "id_chuyen";

			// Token: 0x04000D3B RID: 3387
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000D3C RID: 3388
			public static string MotaThem = "mota_them";

			// Token: 0x04000D3D RID: 3389
			public static string SoChungtuKemtheo = "so_chungtu_kemtheo";

			// Token: 0x04000D3E RID: 3390
			public static string Noitru = "noitru";

			// Token: 0x04000D3F RID: 3391
			public static string QuayThuoc = "quay_thuoc";

			// Token: 0x04000D40 RID: 3392
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000D41 RID: 3393
			public static string GiaBhytCu = "gia_bhyt_cu";

			// Token: 0x04000D42 RID: 3394
			public static string GiaPhuthuDungtuyen = "gia_phuthu_dungtuyen";

			// Token: 0x04000D43 RID: 3395
			public static string GiaPhuthuTraituyen = "gia_phuthu_traituyen";

			// Token: 0x04000D44 RID: 3396
			public static string DuTru = "du_tru";

			// Token: 0x04000D45 RID: 3397
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04000D46 RID: 3398
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x04000D47 RID: 3399
			public static string ThuocVay = "thuoc_vay";

			// Token: 0x04000D48 RID: 3400
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000D49 RID: 3401
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000D4A RID: 3402
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000D4B RID: 3403
			public static string SoDky = "so_dky";

			// Token: 0x04000D4C RID: 3404
			public static string SoQdinhthau = "so_qdinhthau";
		}
	}
}
