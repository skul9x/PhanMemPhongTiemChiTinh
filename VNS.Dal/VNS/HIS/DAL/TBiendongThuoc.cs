using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A8 RID: 424
	[Serializable]
	public class TBiendongThuoc : ActiveRecord<TBiendongThuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003209 RID: 12809 RVA: 0x000C4E94 File Offset: 0x000C3094
		public TBiendongThuoc()
		{
			TBiendongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600320A RID: 12810 RVA: 0x000C4EB3 File Offset: 0x000C30B3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600320B RID: 12811 RVA: 0x000C4EC0 File Offset: 0x000C30C0
		public TBiendongThuoc(bool useDatabaseDefaults)
		{
			TBiendongThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600320C RID: 12812 RVA: 0x000C4EF2 File Offset: 0x000C30F2
		public TBiendongThuoc(object keyID)
		{
			TBiendongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600320D RID: 12813 RVA: 0x000C4F12 File Offset: 0x000C3112
		public TBiendongThuoc(string columnName, object columnValue)
		{
			TBiendongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600320E RID: 12814 RVA: 0x000C4F33 File Offset: 0x000C3133
		protected static void SetSQLProps()
		{
			TBiendongThuoc.GetTableSchema();
		}

		// Token: 0x0600320F RID: 12815 RVA: 0x000C4F3C File Offset: 0x000C313C
		public static Query CreateQuery()
		{
			return new Query(TBiendongThuoc.Schema);
		}

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x06003210 RID: 12816 RVA: 0x000C4F58 File Offset: 0x000C3158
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

		// Token: 0x06003211 RID: 12817 RVA: 0x000C4F84 File Offset: 0x000C3184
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
				tableColumn6.DataType = DbType.Int32;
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

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x06003212 RID: 12818 RVA: 0x000C6644 File Offset: 0x000C4844
		// (set) Token: 0x06003213 RID: 12819 RVA: 0x000C6661 File Offset: 0x000C4861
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

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x06003214 RID: 12820 RVA: 0x000C6678 File Offset: 0x000C4878
		// (set) Token: 0x06003215 RID: 12821 RVA: 0x000C6695 File Offset: 0x000C4895
		[XmlAttribute("MaPhieu")]
		[Bindable(true)]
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

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x06003216 RID: 12822 RVA: 0x000C66A8 File Offset: 0x000C48A8
		// (set) Token: 0x06003217 RID: 12823 RVA: 0x000C66C5 File Offset: 0x000C48C5
		[Bindable(true)]
		[XmlAttribute("IdKho")]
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

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x06003218 RID: 12824 RVA: 0x000C66DC File Offset: 0x000C48DC
		// (set) Token: 0x06003219 RID: 12825 RVA: 0x000C66F9 File Offset: 0x000C48F9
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

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x0600321A RID: 12826 RVA: 0x000C6710 File Offset: 0x000C4910
		// (set) Token: 0x0600321B RID: 12827 RVA: 0x000C672D File Offset: 0x000C492D
		[Bindable(true)]
		[XmlAttribute("NgayHethan")]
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

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x0600321C RID: 12828 RVA: 0x000C6744 File Offset: 0x000C4944
		// (set) Token: 0x0600321D RID: 12829 RVA: 0x000C6761 File Offset: 0x000C4961
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int? SoLuong
		{
			get
			{
				return base.GetColumnValue<int?>(TBiendongThuoc.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.SoLuong, value);
			}
		}

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x0600321E RID: 12830 RVA: 0x000C6778 File Offset: 0x000C4978
		// (set) Token: 0x0600321F RID: 12831 RVA: 0x000C6795 File Offset: 0x000C4995
		[XmlAttribute("SluongChia")]
		[Bindable(true)]
		public int? SluongChia
		{
			get
			{
				return base.GetColumnValue<int?>(TBiendongThuoc.Columns.SluongChia);
			}
			set
			{
				base.SetColumnValue(TBiendongThuoc.Columns.SluongChia, value);
			}
		}

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06003220 RID: 12832 RVA: 0x000C67AC File Offset: 0x000C49AC
		// (set) Token: 0x06003221 RID: 12833 RVA: 0x000C67C9 File Offset: 0x000C49C9
		[Bindable(true)]
		[XmlAttribute("DonGia")]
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

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x06003222 RID: 12834 RVA: 0x000C67E0 File Offset: 0x000C49E0
		// (set) Token: 0x06003223 RID: 12835 RVA: 0x000C67FD File Offset: 0x000C49FD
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

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x06003224 RID: 12836 RVA: 0x000C6814 File Offset: 0x000C4A14
		// (set) Token: 0x06003225 RID: 12837 RVA: 0x000C6831 File Offset: 0x000C4A31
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

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x06003226 RID: 12838 RVA: 0x000C6848 File Offset: 0x000C4A48
		// (set) Token: 0x06003227 RID: 12839 RVA: 0x000C6865 File Offset: 0x000C4A65
		[Bindable(true)]
		[XmlAttribute("IdPhieuChitiet")]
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

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x06003228 RID: 12840 RVA: 0x000C687C File Offset: 0x000C4A7C
		// (set) Token: 0x06003229 RID: 12841 RVA: 0x000C6899 File Offset: 0x000C4A99
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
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

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x0600322A RID: 12842 RVA: 0x000C68B0 File Offset: 0x000C4AB0
		// (set) Token: 0x0600322B RID: 12843 RVA: 0x000C68CD File Offset: 0x000C4ACD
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

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x0600322C RID: 12844 RVA: 0x000C68E4 File Offset: 0x000C4AE4
		// (set) Token: 0x0600322D RID: 12845 RVA: 0x000C6901 File Offset: 0x000C4B01
		[Bindable(true)]
		[XmlAttribute("SoHoadon")]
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

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x0600322E RID: 12846 RVA: 0x000C6914 File Offset: 0x000C4B14
		// (set) Token: 0x0600322F RID: 12847 RVA: 0x000C6931 File Offset: 0x000C4B31
		[Bindable(true)]
		[XmlAttribute("MaNhacungcap")]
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

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06003230 RID: 12848 RVA: 0x000C6944 File Offset: 0x000C4B44
		// (set) Token: 0x06003231 RID: 12849 RVA: 0x000C6961 File Offset: 0x000C4B61
		[XmlAttribute("MaLoaiphieu")]
		[Bindable(true)]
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

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06003232 RID: 12850 RVA: 0x000C6978 File Offset: 0x000C4B78
		// (set) Token: 0x06003233 RID: 12851 RVA: 0x000C6995 File Offset: 0x000C4B95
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

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x06003234 RID: 12852 RVA: 0x000C69A8 File Offset: 0x000C4BA8
		// (set) Token: 0x06003235 RID: 12853 RVA: 0x000C69C5 File Offset: 0x000C4BC5
		[XmlAttribute("NgayHoadon")]
		[Bindable(true)]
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

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x06003236 RID: 12854 RVA: 0x000C69DC File Offset: 0x000C4BDC
		// (set) Token: 0x06003237 RID: 12855 RVA: 0x000C69F9 File Offset: 0x000C4BF9
		[XmlAttribute("NgayBiendong")]
		[Bindable(true)]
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

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x06003238 RID: 12856 RVA: 0x000C6A10 File Offset: 0x000C4C10
		// (set) Token: 0x06003239 RID: 12857 RVA: 0x000C6A2D File Offset: 0x000C4C2D
		[Bindable(true)]
		[XmlAttribute("IdNhanvien")]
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

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x0600323A RID: 12858 RVA: 0x000C6A44 File Offset: 0x000C4C44
		// (set) Token: 0x0600323B RID: 12859 RVA: 0x000C6A61 File Offset: 0x000C4C61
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

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x0600323C RID: 12860 RVA: 0x000C6A74 File Offset: 0x000C4C74
		// (set) Token: 0x0600323D RID: 12861 RVA: 0x000C6A91 File Offset: 0x000C4C91
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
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

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x0600323E RID: 12862 RVA: 0x000C6AA8 File Offset: 0x000C4CA8
		// (set) Token: 0x0600323F RID: 12863 RVA: 0x000C6AC5 File Offset: 0x000C4CC5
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

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06003240 RID: 12864 RVA: 0x000C6ADC File Offset: 0x000C4CDC
		// (set) Token: 0x06003241 RID: 12865 RVA: 0x000C6AF9 File Offset: 0x000C4CF9
		[Bindable(true)]
		[XmlAttribute("GiaBan")]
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

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x06003242 RID: 12866 RVA: 0x000C6B10 File Offset: 0x000C4D10
		// (set) Token: 0x06003243 RID: 12867 RVA: 0x000C6B2D File Offset: 0x000C4D2D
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

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x06003244 RID: 12868 RVA: 0x000C6B44 File Offset: 0x000C4D44
		// (set) Token: 0x06003245 RID: 12869 RVA: 0x000C6B61 File Offset: 0x000C4D61
		[Bindable(true)]
		[XmlAttribute("SoLo")]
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

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x06003246 RID: 12870 RVA: 0x000C6B74 File Offset: 0x000C4D74
		// (set) Token: 0x06003247 RID: 12871 RVA: 0x000C6B91 File Offset: 0x000C4D91
		[Bindable(true)]
		[XmlAttribute("IdThuockho")]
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

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x06003248 RID: 12872 RVA: 0x000C6BA8 File Offset: 0x000C4DA8
		// (set) Token: 0x06003249 RID: 12873 RVA: 0x000C6BC5 File Offset: 0x000C4DC5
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

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x000C6BDC File Offset: 0x000C4DDC
		// (set) Token: 0x0600324B RID: 12875 RVA: 0x000C6BF9 File Offset: 0x000C4DF9
		[Bindable(true)]
		[XmlAttribute("KieuThuocvattu")]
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

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x0600324C RID: 12876 RVA: 0x000C6C0C File Offset: 0x000C4E0C
		// (set) Token: 0x0600324D RID: 12877 RVA: 0x000C6C29 File Offset: 0x000C4E29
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

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x0600324E RID: 12878 RVA: 0x000C6C3C File Offset: 0x000C4E3C
		// (set) Token: 0x0600324F RID: 12879 RVA: 0x000C6C59 File Offset: 0x000C4E59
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

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x06003250 RID: 12880 RVA: 0x000C6C6C File Offset: 0x000C4E6C
		// (set) Token: 0x06003251 RID: 12881 RVA: 0x000C6C89 File Offset: 0x000C4E89
		[Bindable(true)]
		[XmlAttribute("Noitru")]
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

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x06003252 RID: 12882 RVA: 0x000C6CA0 File Offset: 0x000C4EA0
		// (set) Token: 0x06003253 RID: 12883 RVA: 0x000C6CBD File Offset: 0x000C4EBD
		[XmlAttribute("QuayThuoc")]
		[Bindable(true)]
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

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06003254 RID: 12884 RVA: 0x000C6CD4 File Offset: 0x000C4ED4
		// (set) Token: 0x06003255 RID: 12885 RVA: 0x000C6CF1 File Offset: 0x000C4EF1
		[Bindable(true)]
		[XmlAttribute("GiaBhyt")]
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

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06003256 RID: 12886 RVA: 0x000C6D08 File Offset: 0x000C4F08
		// (set) Token: 0x06003257 RID: 12887 RVA: 0x000C6D25 File Offset: 0x000C4F25
		[Bindable(true)]
		[XmlAttribute("GiaBhytCu")]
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

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06003258 RID: 12888 RVA: 0x000C6D3C File Offset: 0x000C4F3C
		// (set) Token: 0x06003259 RID: 12889 RVA: 0x000C6D59 File Offset: 0x000C4F59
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

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x0600325A RID: 12890 RVA: 0x000C6D70 File Offset: 0x000C4F70
		// (set) Token: 0x0600325B RID: 12891 RVA: 0x000C6D8D File Offset: 0x000C4F8D
		[Bindable(true)]
		[XmlAttribute("GiaPhuthuTraituyen")]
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

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x0600325C RID: 12892 RVA: 0x000C6DA4 File Offset: 0x000C4FA4
		// (set) Token: 0x0600325D RID: 12893 RVA: 0x000C6DC1 File Offset: 0x000C4FC1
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

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x0600325E RID: 12894 RVA: 0x000C6DD8 File Offset: 0x000C4FD8
		// (set) Token: 0x0600325F RID: 12895 RVA: 0x000C6DF5 File Offset: 0x000C4FF5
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

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x06003260 RID: 12896 RVA: 0x000C6E0C File Offset: 0x000C500C
		// (set) Token: 0x06003261 RID: 12897 RVA: 0x000C6E29 File Offset: 0x000C5029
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

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x06003262 RID: 12898 RVA: 0x000C6E3C File Offset: 0x000C503C
		// (set) Token: 0x06003263 RID: 12899 RVA: 0x000C6E59 File Offset: 0x000C5059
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

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x06003264 RID: 12900 RVA: 0x000C6E70 File Offset: 0x000C5070
		// (set) Token: 0x06003265 RID: 12901 RVA: 0x000C6E8D File Offset: 0x000C508D
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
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

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x06003266 RID: 12902 RVA: 0x000C6EA4 File Offset: 0x000C50A4
		// (set) Token: 0x06003267 RID: 12903 RVA: 0x000C6EC1 File Offset: 0x000C50C1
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

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x000C6ED8 File Offset: 0x000C50D8
		// (set) Token: 0x06003269 RID: 12905 RVA: 0x000C6EF5 File Offset: 0x000C50F5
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

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x0600326A RID: 12906 RVA: 0x000C6F08 File Offset: 0x000C5108
		// (set) Token: 0x0600326B RID: 12907 RVA: 0x000C6F25 File Offset: 0x000C5125
		[Bindable(true)]
		[XmlAttribute("SoDky")]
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

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x0600326C RID: 12908 RVA: 0x000C6F38 File Offset: 0x000C5138
		// (set) Token: 0x0600326D RID: 12909 RVA: 0x000C6F55 File Offset: 0x000C5155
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

		// Token: 0x0600326E RID: 12910 RVA: 0x000C6F68 File Offset: 0x000C5168
		public static void Insert(string varMaPhieu, short? varIdKho, int varIdThuoc, DateTime? varNgayHethan, int? varSoLuong, int? varSluongChia, decimal? varDonGia, decimal? varThanhTien, decimal? varPhuThu, int? varIdPhieuChitiet, int? varIdPhieu, int? varVat, string varSoHoadon, string varMaNhacungcap, byte? varMaLoaiphieu, string varTenLoaiphieu, DateTime? varNgayHoadon, DateTime? varNgayBiendong, short? varIdNhanvien, string varNguoiTao, DateTime? varNgayTao, short? varIdKhoaLinh, decimal? varGiaBan, decimal? varGiaNhap, string varSoLo, long? varIdThuockho, long? varIdChuyen, string varKieuThuocvattu, string varMotaThem, string varSoChungtuKemtheo, byte? varNoitru, byte? varQuayThuoc, decimal? varGiaBhyt, decimal? varGiaBhytCu, decimal? varGiaPhuthuDungtuyen, decimal? varGiaPhuthuTraituyen, byte? varDuTru, DateTime? varNgayNhap, string varKieuBiendong, byte? varThuocVay, long? varIdBenhnhan, short? varIdDoituongKcb, string varMaLuotkham, string varSoDky, string varSoQdinhthau)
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

		// Token: 0x0600326F RID: 12911 RVA: 0x000C714C File Offset: 0x000C534C
		public static void Update(long varIdBiendong, string varMaPhieu, short? varIdKho, int varIdThuoc, DateTime? varNgayHethan, int? varSoLuong, int? varSluongChia, decimal? varDonGia, decimal? varThanhTien, decimal? varPhuThu, int? varIdPhieuChitiet, int? varIdPhieu, int? varVat, string varSoHoadon, string varMaNhacungcap, byte? varMaLoaiphieu, string varTenLoaiphieu, DateTime? varNgayHoadon, DateTime? varNgayBiendong, short? varIdNhanvien, string varNguoiTao, DateTime? varNgayTao, short? varIdKhoaLinh, decimal? varGiaBan, decimal? varGiaNhap, string varSoLo, long? varIdThuockho, long? varIdChuyen, string varKieuThuocvattu, string varMotaThem, string varSoChungtuKemtheo, byte? varNoitru, byte? varQuayThuoc, decimal? varGiaBhyt, decimal? varGiaBhytCu, decimal? varGiaPhuthuDungtuyen, decimal? varGiaPhuthuTraituyen, byte? varDuTru, DateTime? varNgayNhap, string varKieuBiendong, byte? varThuocVay, long? varIdBenhnhan, short? varIdDoituongKcb, string varMaLuotkham, string varSoDky, string varSoQdinhthau)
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

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x06003270 RID: 12912 RVA: 0x000C7344 File Offset: 0x000C5544
		public static TableSchema.TableColumn IdBiendongColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[0];
			}
		}

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06003271 RID: 12913 RVA: 0x000C7368 File Offset: 0x000C5568
		public static TableSchema.TableColumn MaPhieuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[1];
			}
		}

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06003272 RID: 12914 RVA: 0x000C738C File Offset: 0x000C558C
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[2];
			}
		}

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x06003273 RID: 12915 RVA: 0x000C73B0 File Offset: 0x000C55B0
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[3];
			}
		}

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06003274 RID: 12916 RVA: 0x000C73D4 File Offset: 0x000C55D4
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[4];
			}
		}

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06003275 RID: 12917 RVA: 0x000C73F8 File Offset: 0x000C55F8
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[5];
			}
		}

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06003276 RID: 12918 RVA: 0x000C741C File Offset: 0x000C561C
		public static TableSchema.TableColumn SluongChiaColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[6];
			}
		}

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x06003277 RID: 12919 RVA: 0x000C7440 File Offset: 0x000C5640
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[7];
			}
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x06003278 RID: 12920 RVA: 0x000C7464 File Offset: 0x000C5664
		public static TableSchema.TableColumn ThanhTienColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[8];
			}
		}

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x06003279 RID: 12921 RVA: 0x000C7488 File Offset: 0x000C5688
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[9];
			}
		}

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x0600327A RID: 12922 RVA: 0x000C74AC File Offset: 0x000C56AC
		public static TableSchema.TableColumn IdPhieuChitietColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[10];
			}
		}

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x0600327B RID: 12923 RVA: 0x000C74D0 File Offset: 0x000C56D0
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[11];
			}
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x0600327C RID: 12924 RVA: 0x000C74F4 File Offset: 0x000C56F4
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[12];
			}
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x0600327D RID: 12925 RVA: 0x000C7518 File Offset: 0x000C5718
		public static TableSchema.TableColumn SoHoadonColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[13];
			}
		}

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x0600327E RID: 12926 RVA: 0x000C753C File Offset: 0x000C573C
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[14];
			}
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x0600327F RID: 12927 RVA: 0x000C7560 File Offset: 0x000C5760
		public static TableSchema.TableColumn MaLoaiphieuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[15];
			}
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06003280 RID: 12928 RVA: 0x000C7584 File Offset: 0x000C5784
		public static TableSchema.TableColumn TenLoaiphieuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[16];
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06003281 RID: 12929 RVA: 0x000C75A8 File Offset: 0x000C57A8
		public static TableSchema.TableColumn NgayHoadonColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[17];
			}
		}

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x06003282 RID: 12930 RVA: 0x000C75CC File Offset: 0x000C57CC
		public static TableSchema.TableColumn NgayBiendongColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[18];
			}
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06003283 RID: 12931 RVA: 0x000C75F0 File Offset: 0x000C57F0
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[19];
			}
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06003284 RID: 12932 RVA: 0x000C7614 File Offset: 0x000C5814
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[20];
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06003285 RID: 12933 RVA: 0x000C7638 File Offset: 0x000C5838
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[21];
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06003286 RID: 12934 RVA: 0x000C765C File Offset: 0x000C585C
		public static TableSchema.TableColumn IdKhoaLinhColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[22];
			}
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06003287 RID: 12935 RVA: 0x000C7680 File Offset: 0x000C5880
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[23];
			}
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06003288 RID: 12936 RVA: 0x000C76A4 File Offset: 0x000C58A4
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[24];
			}
		}

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06003289 RID: 12937 RVA: 0x000C76C8 File Offset: 0x000C58C8
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[25];
			}
		}

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x0600328A RID: 12938 RVA: 0x000C76EC File Offset: 0x000C58EC
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[26];
			}
		}

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x0600328B RID: 12939 RVA: 0x000C7710 File Offset: 0x000C5910
		public static TableSchema.TableColumn IdChuyenColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[27];
			}
		}

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x0600328C RID: 12940 RVA: 0x000C7734 File Offset: 0x000C5934
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[28];
			}
		}

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x0600328D RID: 12941 RVA: 0x000C7758 File Offset: 0x000C5958
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[29];
			}
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x0600328E RID: 12942 RVA: 0x000C777C File Offset: 0x000C597C
		public static TableSchema.TableColumn SoChungtuKemtheoColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[30];
			}
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x0600328F RID: 12943 RVA: 0x000C77A0 File Offset: 0x000C59A0
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[31];
			}
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x06003290 RID: 12944 RVA: 0x000C77C4 File Offset: 0x000C59C4
		public static TableSchema.TableColumn QuayThuocColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[32];
			}
		}

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06003291 RID: 12945 RVA: 0x000C77E8 File Offset: 0x000C59E8
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[33];
			}
		}

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x06003292 RID: 12946 RVA: 0x000C780C File Offset: 0x000C5A0C
		public static TableSchema.TableColumn GiaBhytCuColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[34];
			}
		}

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x06003293 RID: 12947 RVA: 0x000C7830 File Offset: 0x000C5A30
		public static TableSchema.TableColumn GiaPhuthuDungtuyenColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[35];
			}
		}

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06003294 RID: 12948 RVA: 0x000C7854 File Offset: 0x000C5A54
		public static TableSchema.TableColumn GiaPhuthuTraituyenColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[36];
			}
		}

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x06003295 RID: 12949 RVA: 0x000C7878 File Offset: 0x000C5A78
		public static TableSchema.TableColumn DuTruColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[37];
			}
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x06003296 RID: 12950 RVA: 0x000C789C File Offset: 0x000C5A9C
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[38];
			}
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x06003297 RID: 12951 RVA: 0x000C78C0 File Offset: 0x000C5AC0
		public static TableSchema.TableColumn KieuBiendongColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[39];
			}
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06003298 RID: 12952 RVA: 0x000C78E4 File Offset: 0x000C5AE4
		public static TableSchema.TableColumn ThuocVayColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[40];
			}
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06003299 RID: 12953 RVA: 0x000C7908 File Offset: 0x000C5B08
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[41];
			}
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x0600329A RID: 12954 RVA: 0x000C792C File Offset: 0x000C5B2C
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[42];
			}
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x0600329B RID: 12955 RVA: 0x000C7950 File Offset: 0x000C5B50
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[43];
			}
		}

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x0600329C RID: 12956 RVA: 0x000C7974 File Offset: 0x000C5B74
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[44];
			}
		}

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x0600329D RID: 12957 RVA: 0x000C7998 File Offset: 0x000C5B98
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return TBiendongThuoc.Schema.Columns[45];
			}
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x000C79BC File Offset: 0x000C5BBC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x000C79D4 File Offset: 0x000C5BD4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060032A0 RID: 12960 RVA: 0x000C79EC File Offset: 0x000C5BEC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060032A1 RID: 12961 RVA: 0x000C79F4 File Offset: 0x000C5BF4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060032A2 RID: 12962 RVA: 0x000C79FD File Offset: 0x000C5BFD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060032A3 RID: 12963 RVA: 0x000C7A06 File Offset: 0x000C5C06
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060032A4 RID: 12964 RVA: 0x000C7A10 File Offset: 0x000C5C10
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060032A5 RID: 12965 RVA: 0x000C7A28 File Offset: 0x000C5C28
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060032A6 RID: 12966 RVA: 0x000C7A40 File Offset: 0x000C5C40
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060032A7 RID: 12967 RVA: 0x000C7A58 File Offset: 0x000C5C58
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060032A8 RID: 12968 RVA: 0x000C7A70 File Offset: 0x000C5C70
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060032A9 RID: 12969 RVA: 0x000C7A88 File Offset: 0x000C5C88
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060032AA RID: 12970 RVA: 0x000C7A9F File Offset: 0x000C5C9F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060032AB RID: 12971 RVA: 0x000C7AA7 File Offset: 0x000C5CA7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060032AC RID: 12972 RVA: 0x000C7AAF File Offset: 0x000C5CAF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x000C7AB8 File Offset: 0x000C5CB8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060032AE RID: 12974 RVA: 0x000C7AD0 File Offset: 0x000C5CD0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x000C7AE8 File Offset: 0x000C5CE8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x000C7B00 File Offset: 0x000C5D00
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060032B1 RID: 12977 RVA: 0x000C7B17 File Offset: 0x000C5D17
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x000C7B24 File Offset: 0x000C5D24
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060032B3 RID: 12979 RVA: 0x000C7B3C File Offset: 0x000C5D3C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x000C7B54 File Offset: 0x000C5D54
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060032B5 RID: 12981 RVA: 0x000C7B6C File Offset: 0x000C5D6C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060032B6 RID: 12982 RVA: 0x000C7B84 File Offset: 0x000C5D84
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060032B7 RID: 12983 RVA: 0x000C7B9C File Offset: 0x000C5D9C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x000C7BA8 File Offset: 0x000C5DA8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x000C7BBF File Offset: 0x000C5DBF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x000C7BC8 File Offset: 0x000C5DC8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060032BB RID: 12987 RVA: 0x000C7BD4 File Offset: 0x000C5DD4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060032BC RID: 12988 RVA: 0x000C7BEB File Offset: 0x000C5DEB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x000C7BF3 File Offset: 0x000C5DF3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x000C7BFB File Offset: 0x000C5DFB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x000C7C04 File Offset: 0x000C5E04
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x000C7C1B File Offset: 0x000C5E1B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x000C7C24 File Offset: 0x000C5E24
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x000C7C3B File Offset: 0x000C5E3B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x000C7C44 File Offset: 0x000C5E44
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x000C7C5C File Offset: 0x000C5E5C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x000C7C74 File Offset: 0x000C5E74
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001A9 RID: 425
		public struct Columns
		{
			// Token: 0x040008E3 RID: 2275
			public static string IdBiendong = "id_biendong";

			// Token: 0x040008E4 RID: 2276
			public static string MaPhieu = "ma_phieu";

			// Token: 0x040008E5 RID: 2277
			public static string IdKho = "id_kho";

			// Token: 0x040008E6 RID: 2278
			public static string IdThuoc = "id_thuoc";

			// Token: 0x040008E7 RID: 2279
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x040008E8 RID: 2280
			public static string SoLuong = "so_luong";

			// Token: 0x040008E9 RID: 2281
			public static string SluongChia = "sluong_chia";

			// Token: 0x040008EA RID: 2282
			public static string DonGia = "don_gia";

			// Token: 0x040008EB RID: 2283
			public static string ThanhTien = "thanh_tien";

			// Token: 0x040008EC RID: 2284
			public static string PhuThu = "phu_thu";

			// Token: 0x040008ED RID: 2285
			public static string IdPhieuChitiet = "id_phieu_chitiet";

			// Token: 0x040008EE RID: 2286
			public static string IdPhieu = "id_phieu";

			// Token: 0x040008EF RID: 2287
			public static string Vat = "vat";

			// Token: 0x040008F0 RID: 2288
			public static string SoHoadon = "so_hoadon";

			// Token: 0x040008F1 RID: 2289
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x040008F2 RID: 2290
			public static string MaLoaiphieu = "ma_loaiphieu";

			// Token: 0x040008F3 RID: 2291
			public static string TenLoaiphieu = "ten_loaiphieu";

			// Token: 0x040008F4 RID: 2292
			public static string NgayHoadon = "ngay_hoadon";

			// Token: 0x040008F5 RID: 2293
			public static string NgayBiendong = "ngay_biendong";

			// Token: 0x040008F6 RID: 2294
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040008F7 RID: 2295
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040008F8 RID: 2296
			public static string NgayTao = "ngay_tao";

			// Token: 0x040008F9 RID: 2297
			public static string IdKhoaLinh = "id_khoa_linh";

			// Token: 0x040008FA RID: 2298
			public static string GiaBan = "gia_ban";

			// Token: 0x040008FB RID: 2299
			public static string GiaNhap = "gia_nhap";

			// Token: 0x040008FC RID: 2300
			public static string SoLo = "so_lo";

			// Token: 0x040008FD RID: 2301
			public static string IdThuockho = "id_thuockho";

			// Token: 0x040008FE RID: 2302
			public static string IdChuyen = "id_chuyen";

			// Token: 0x040008FF RID: 2303
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000900 RID: 2304
			public static string MotaThem = "mota_them";

			// Token: 0x04000901 RID: 2305
			public static string SoChungtuKemtheo = "so_chungtu_kemtheo";

			// Token: 0x04000902 RID: 2306
			public static string Noitru = "noitru";

			// Token: 0x04000903 RID: 2307
			public static string QuayThuoc = "quay_thuoc";

			// Token: 0x04000904 RID: 2308
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000905 RID: 2309
			public static string GiaBhytCu = "gia_bhyt_cu";

			// Token: 0x04000906 RID: 2310
			public static string GiaPhuthuDungtuyen = "gia_phuthu_dungtuyen";

			// Token: 0x04000907 RID: 2311
			public static string GiaPhuthuTraituyen = "gia_phuthu_traituyen";

			// Token: 0x04000908 RID: 2312
			public static string DuTru = "du_tru";

			// Token: 0x04000909 RID: 2313
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x0400090A RID: 2314
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x0400090B RID: 2315
			public static string ThuocVay = "thuoc_vay";

			// Token: 0x0400090C RID: 2316
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400090D RID: 2317
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400090E RID: 2318
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400090F RID: 2319
			public static string SoDky = "so_dky";

			// Token: 0x04000910 RID: 2320
			public static string SoQdinhthau = "so_qdinhthau";
		}
	}
}
