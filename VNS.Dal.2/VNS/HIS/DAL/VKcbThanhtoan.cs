using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002C7 RID: 711
	[Serializable]
	public class VKcbThanhtoan : ReadOnlyRecord<VKcbThanhtoan>, IReadOnlyRecord
	{
		// Token: 0x060058C6 RID: 22726 RVA: 0x001647B6 File Offset: 0x001629B6
		protected static void SetSQLProps()
		{
			VKcbThanhtoan.GetTableSchema();
		}

		// Token: 0x17001ECC RID: 7884
		// (get) Token: 0x060058C7 RID: 22727 RVA: 0x001647C0 File Offset: 0x001629C0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VKcbThanhtoan>.BaseSchema == null)
				{
					VKcbThanhtoan.SetSQLProps();
				}
				return RecordBase<VKcbThanhtoan>.BaseSchema;
			}
		}

		// Token: 0x060058C8 RID: 22728 RVA: 0x001647F0 File Offset: 0x001629F0
		private static void GetTableSchema()
		{
			if (!RecordBase<VKcbThanhtoan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_kcb_thanhtoan", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitiet";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_thanhtoan";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "so_luong";
				tableColumn3.DataType = DbType.Decimal;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "don_gia";
				tableColumn4.DataType = DbType.Decimal;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "bnhan_chitra";
				tableColumn5.DataType = DbType.Decimal;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "bhyt_chitra";
				tableColumn6.DataType = DbType.Decimal;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "phu_thu";
				tableColumn7.DataType = DbType.Decimal;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "tu_tuc";
				tableColumn8.DataType = DbType.Byte;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "id_phieu";
				tableColumn9.DataType = DbType.Int32;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "id_phieu_chitiet";
				tableColumn10.DataType = DbType.Int32;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "id_dichvu";
				tableColumn11.DataType = DbType.Int32;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "id_chitietdichvu";
				tableColumn12.DataType = DbType.Int32;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = false;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ma_chitietdichvu";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 20;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ma_chitietdichvu_bhyt";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 20;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ten_chitietdichvu";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 200;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ten_chitietdichvu_bhyt";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 458;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ten_dichvu";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 200;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ten_bhyt";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 200;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "donvi_tinh";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 20;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = false;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "stt_in";
				tableColumn20.DataType = DbType.Int32;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "id_khoakcb";
				tableColumn21.DataType = DbType.Int32;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "id_phongkham";
				tableColumn22.DataType = DbType.Int16;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "id_bacsi_chidinh";
				tableColumn23.DataType = DbType.Int16;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "id_loaithanhtoan";
				tableColumn24.DataType = DbType.Byte;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ten_loaithanhtoan";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 50;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = false;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "kieu_chietkhau";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 3;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "tile_chietkhau";
				tableColumn27.DataType = DbType.Decimal;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "tien_chietkhau";
				tableColumn28.DataType = DbType.Decimal;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = false;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "nguoi_huy";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 50;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = false;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "mathe_bhyt_lichsu";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 30;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "id_lichsu_doituong_Kcb";
				tableColumn31.DataType = DbType.Int64;
				tableColumn31.MaxLength = 0;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "ngay_huy";
				tableColumn32.DataType = DbType.DateTime;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = false;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "trangthai_huy";
				tableColumn33.DataType = DbType.Byte;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "trangthai_bhyt";
				tableColumn34.DataType = DbType.Byte;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "trangthai_chuyen";
				tableColumn35.DataType = DbType.Byte;
				tableColumn35.MaxLength = 0;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "noi_tru";
				tableColumn36.DataType = DbType.Byte;
				tableColumn36.MaxLength = 0;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = false;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "id_loaidoituong_kcb";
				tableColumn37.DataType = DbType.Int16;
				tableColumn37.MaxLength = 0;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "tinh_chiphi";
				tableColumn38.DataType = DbType.Byte;
				tableColumn38.MaxLength = 0;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = false;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "id_loaidichvu";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 20;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "ten_loaidichvu";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 1000;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "ma_dichvu";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 20;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "ma_bhyt";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 20;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "stt_hthi_dichvu";
				tableColumn43.DataType = DbType.Int16;
				tableColumn43.MaxLength = 0;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "stt_hthi_chitiet";
				tableColumn44.DataType = DbType.Int32;
				tableColumn44.MaxLength = 0;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "nhom_baocao_dichvu";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 50;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "nhom_baocao_chitiet";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 50;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "TT";
				tableColumn47.DataType = DbType.Decimal;
				tableColumn47.MaxLength = 0;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "TT_BN";
				tableColumn48.DataType = DbType.Decimal;
				tableColumn48.MaxLength = 0;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "TT_BN_TUTUC";
				tableColumn49.DataType = DbType.Decimal;
				tableColumn49.MaxLength = 0;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "TT_BN_KHONGTUTUC";
				tableColumn50.DataType = DbType.Decimal;
				tableColumn50.MaxLength = 0;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "TT_BN_KHONG_PHUTHU";
				tableColumn51.DataType = DbType.Decimal;
				tableColumn51.MaxLength = 0;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "TT_BHYT";
				tableColumn52.DataType = DbType.Decimal;
				tableColumn52.MaxLength = 0;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "TT_KHONG_PHUTHU";
				tableColumn53.DataType = DbType.Decimal;
				tableColumn53.MaxLength = 0;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "TT_PHUTHU";
				tableColumn54.DataType = DbType.Decimal;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "TT_PHUTHU_TUTUC";
				tableColumn55.DataType = DbType.Decimal;
				tableColumn55.MaxLength = 0;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "ma_thanhtoan";
				tableColumn56.DataType = DbType.AnsiString;
				tableColumn56.MaxLength = 50;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = false;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "tyle_tt";
				tableColumn57.DataType = DbType.Decimal;
				tableColumn57.MaxLength = 0;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "kieu_thanhtoan";
				tableColumn58.DataType = DbType.Byte;
				tableColumn58.MaxLength = 0;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = false;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "ngay_thanhtoan";
				tableColumn59.DataType = DbType.DateTime;
				tableColumn59.MaxLength = 0;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = false;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "id_nhanvien_thanhtoan";
				tableColumn60.DataType = DbType.Int32;
				tableColumn60.MaxLength = 0;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = false;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "ngay_chot";
				tableColumn61.DataType = DbType.DateTime;
				tableColumn61.MaxLength = 0;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = true;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "tongtien_chietkhau";
				tableColumn62.DataType = DbType.Decimal;
				tableColumn62.MaxLength = 0;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = false;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "tongtien_chietkhau_chitiet";
				tableColumn63.DataType = DbType.Decimal;
				tableColumn63.MaxLength = 0;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = false;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "tongtien_chietkhau_hoadon";
				tableColumn64.DataType = DbType.Decimal;
				tableColumn64.MaxLength = 0;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = false;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "nguoi_thanhtoan";
				tableColumn65.DataType = DbType.String;
				tableColumn65.MaxLength = 50;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = false;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "id_benhnhan";
				tableColumn66.DataType = DbType.Int64;
				tableColumn66.MaxLength = 0;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "ten_benhnhan";
				tableColumn67.DataType = DbType.String;
				tableColumn67.MaxLength = 100;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "ma_tinh_thanhpho";
				tableColumn68.DataType = DbType.AnsiString;
				tableColumn68.MaxLength = 50;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "ma_quanhuyen";
				tableColumn69.DataType = DbType.AnsiString;
				tableColumn69.MaxLength = 50;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "ngay_sinh";
				tableColumn70.DataType = DbType.DateTime;
				tableColumn70.MaxLength = 0;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "nam_sinh";
				tableColumn71.DataType = DbType.Int16;
				tableColumn71.MaxLength = 0;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = true;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "Tuoi";
				tableColumn72.DataType = DbType.Int32;
				tableColumn72.MaxLength = 0;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = true;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "gioi_tinh";
				tableColumn73.DataType = DbType.String;
				tableColumn73.MaxLength = 5;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "id_gioitinh";
				tableColumn74.DataType = DbType.Byte;
				tableColumn74.MaxLength = 0;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "nghe_nghiep";
				tableColumn75.DataType = DbType.String;
				tableColumn75.MaxLength = 100;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "co_quan";
				tableColumn76.DataType = DbType.String;
				tableColumn76.MaxLength = 100;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "ma_quocgia";
				tableColumn77.DataType = DbType.Int16;
				tableColumn77.MaxLength = 0;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = true;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "dien_thoai";
				tableColumn78.DataType = DbType.String;
				tableColumn78.MaxLength = 50;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = true;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "email";
				tableColumn79.DataType = DbType.String;
				tableColumn79.MaxLength = 50;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "ngay_tiepdon_landau";
				tableColumn80.DataType = DbType.DateTime;
				tableColumn80.MaxLength = 0;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = true;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "nguoi_tiepdon_landau";
				tableColumn81.DataType = DbType.AnsiString;
				tableColumn81.MaxLength = 50;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "dan_toc";
				tableColumn82.DataType = DbType.String;
				tableColumn82.MaxLength = 50;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "ton_giao";
				tableColumn83.DataType = DbType.String;
				tableColumn83.MaxLength = 50;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = true;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "ngay_sua";
				tableColumn84.DataType = DbType.DateTime;
				tableColumn84.MaxLength = 0;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = true;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "ngay_tao";
				tableColumn85.DataType = DbType.DateTime;
				tableColumn85.MaxLength = 0;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = true;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "nguoi_sua";
				tableColumn86.DataType = DbType.String;
				tableColumn86.MaxLength = 50;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = true;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "nguoi_tao";
				tableColumn87.DataType = DbType.String;
				tableColumn87.MaxLength = 50;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = true;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "ma_luotkham";
				tableColumn88.DataType = DbType.String;
				tableColumn88.MaxLength = 10;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = true;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				table.Columns.Add(tableColumn88);
				TableSchema.TableColumn tableColumn89 = new TableSchema.TableColumn(table);
				tableColumn89.ColumnName = "id_doituong_kcb";
				tableColumn89.DataType = DbType.Int16;
				tableColumn89.MaxLength = 0;
				tableColumn89.AutoIncrement = false;
				tableColumn89.IsNullable = true;
				tableColumn89.IsPrimaryKey = false;
				tableColumn89.IsForeignKey = false;
				tableColumn89.IsReadOnly = false;
				table.Columns.Add(tableColumn89);
				TableSchema.TableColumn tableColumn90 = new TableSchema.TableColumn(table);
				tableColumn90.ColumnName = "id_benhvien_den";
				tableColumn90.DataType = DbType.Int16;
				tableColumn90.MaxLength = 0;
				tableColumn90.AutoIncrement = false;
				tableColumn90.IsNullable = true;
				tableColumn90.IsPrimaryKey = false;
				tableColumn90.IsForeignKey = false;
				tableColumn90.IsReadOnly = false;
				table.Columns.Add(tableColumn90);
				TableSchema.TableColumn tableColumn91 = new TableSchema.TableColumn(table);
				tableColumn91.ColumnName = "nguoi_lienhe";
				tableColumn91.DataType = DbType.String;
				tableColumn91.MaxLength = 100;
				tableColumn91.AutoIncrement = false;
				tableColumn91.IsNullable = true;
				tableColumn91.IsPrimaryKey = false;
				tableColumn91.IsForeignKey = false;
				tableColumn91.IsReadOnly = false;
				table.Columns.Add(tableColumn91);
				TableSchema.TableColumn tableColumn92 = new TableSchema.TableColumn(table);
				tableColumn92.ColumnName = "dienthoai_lienhe";
				tableColumn92.DataType = DbType.AnsiString;
				tableColumn92.MaxLength = 20;
				tableColumn92.AutoIncrement = false;
				tableColumn92.IsNullable = true;
				tableColumn92.IsPrimaryKey = false;
				tableColumn92.IsForeignKey = false;
				tableColumn92.IsReadOnly = false;
				table.Columns.Add(tableColumn92);
				TableSchema.TableColumn tableColumn93 = new TableSchema.TableColumn(table);
				tableColumn93.ColumnName = "diachi_lienhe";
				tableColumn93.DataType = DbType.String;
				tableColumn93.MaxLength = 255;
				tableColumn93.AutoIncrement = false;
				tableColumn93.IsNullable = true;
				tableColumn93.IsPrimaryKey = false;
				tableColumn93.IsForeignKey = false;
				tableColumn93.IsReadOnly = false;
				table.Columns.Add(tableColumn93);
				TableSchema.TableColumn tableColumn94 = new TableSchema.TableColumn(table);
				tableColumn94.ColumnName = "mathe_bhyt";
				tableColumn94.DataType = DbType.String;
				tableColumn94.MaxLength = 30;
				tableColumn94.AutoIncrement = false;
				tableColumn94.IsNullable = true;
				tableColumn94.IsPrimaryKey = false;
				tableColumn94.IsForeignKey = false;
				tableColumn94.IsReadOnly = false;
				table.Columns.Add(tableColumn94);
				TableSchema.TableColumn tableColumn95 = new TableSchema.TableColumn(table);
				tableColumn95.ColumnName = "ngaybatdau_bhyt";
				tableColumn95.DataType = DbType.DateTime;
				tableColumn95.MaxLength = 0;
				tableColumn95.AutoIncrement = false;
				tableColumn95.IsNullable = true;
				tableColumn95.IsPrimaryKey = false;
				tableColumn95.IsForeignKey = false;
				tableColumn95.IsReadOnly = false;
				table.Columns.Add(tableColumn95);
				TableSchema.TableColumn tableColumn96 = new TableSchema.TableColumn(table);
				tableColumn96.ColumnName = "ngayketthuc_bhyt";
				tableColumn96.DataType = DbType.DateTime;
				tableColumn96.MaxLength = 0;
				tableColumn96.AutoIncrement = false;
				tableColumn96.IsNullable = true;
				tableColumn96.IsPrimaryKey = false;
				tableColumn96.IsForeignKey = false;
				tableColumn96.IsReadOnly = false;
				table.Columns.Add(tableColumn96);
				TableSchema.TableColumn tableColumn97 = new TableSchema.TableColumn(table);
				tableColumn97.ColumnName = "noicap_bhyt";
				tableColumn97.DataType = DbType.String;
				tableColumn97.MaxLength = 100;
				tableColumn97.AutoIncrement = false;
				tableColumn97.IsNullable = true;
				tableColumn97.IsPrimaryKey = false;
				tableColumn97.IsForeignKey = false;
				tableColumn97.IsReadOnly = false;
				table.Columns.Add(tableColumn97);
				TableSchema.TableColumn tableColumn98 = new TableSchema.TableColumn(table);
				tableColumn98.ColumnName = "ma_noicap_bhyt";
				tableColumn98.DataType = DbType.AnsiString;
				tableColumn98.MaxLength = 20;
				tableColumn98.AutoIncrement = false;
				tableColumn98.IsNullable = true;
				tableColumn98.IsPrimaryKey = false;
				tableColumn98.IsForeignKey = false;
				tableColumn98.IsReadOnly = false;
				table.Columns.Add(tableColumn98);
				TableSchema.TableColumn tableColumn99 = new TableSchema.TableColumn(table);
				tableColumn99.ColumnName = "ma_doituong_bhyt";
				tableColumn99.DataType = DbType.AnsiString;
				tableColumn99.MaxLength = 20;
				tableColumn99.AutoIncrement = false;
				tableColumn99.IsNullable = true;
				tableColumn99.IsPrimaryKey = false;
				tableColumn99.IsForeignKey = false;
				tableColumn99.IsReadOnly = false;
				table.Columns.Add(tableColumn99);
				TableSchema.TableColumn tableColumn100 = new TableSchema.TableColumn(table);
				tableColumn100.ColumnName = "ma_nhombhyt";
				tableColumn100.DataType = DbType.String;
				tableColumn100.MaxLength = 20;
				tableColumn100.AutoIncrement = false;
				tableColumn100.IsNullable = true;
				tableColumn100.IsPrimaryKey = false;
				tableColumn100.IsForeignKey = false;
				tableColumn100.IsReadOnly = false;
				table.Columns.Add(tableColumn100);
				TableSchema.TableColumn tableColumn101 = new TableSchema.TableColumn(table);
				tableColumn101.ColumnName = "ma_quyenloi";
				tableColumn101.DataType = DbType.Int32;
				tableColumn101.MaxLength = 0;
				tableColumn101.AutoIncrement = false;
				tableColumn101.IsNullable = true;
				tableColumn101.IsPrimaryKey = false;
				tableColumn101.IsForeignKey = false;
				tableColumn101.IsReadOnly = false;
				table.Columns.Add(tableColumn101);
				TableSchema.TableColumn tableColumn102 = new TableSchema.TableColumn(table);
				tableColumn102.ColumnName = "noi_dongtruso_kcbbd";
				tableColumn102.DataType = DbType.String;
				tableColumn102.MaxLength = 5;
				tableColumn102.AutoIncrement = false;
				tableColumn102.IsNullable = true;
				tableColumn102.IsPrimaryKey = false;
				tableColumn102.IsForeignKey = false;
				tableColumn102.IsReadOnly = false;
				table.Columns.Add(tableColumn102);
				TableSchema.TableColumn tableColumn103 = new TableSchema.TableColumn(table);
				tableColumn103.ColumnName = "ma_kcbbd";
				tableColumn103.DataType = DbType.AnsiString;
				tableColumn103.MaxLength = 5;
				tableColumn103.AutoIncrement = false;
				tableColumn103.IsNullable = true;
				tableColumn103.IsPrimaryKey = false;
				tableColumn103.IsForeignKey = false;
				tableColumn103.IsReadOnly = false;
				table.Columns.Add(tableColumn103);
				TableSchema.TableColumn tableColumn104 = new TableSchema.TableColumn(table);
				tableColumn104.ColumnName = "ten_kcbbd";
				tableColumn104.DataType = DbType.String;
				tableColumn104.MaxLength = 254;
				tableColumn104.AutoIncrement = false;
				tableColumn104.IsNullable = true;
				tableColumn104.IsPrimaryKey = false;
				tableColumn104.IsForeignKey = false;
				tableColumn104.IsReadOnly = false;
				table.Columns.Add(tableColumn104);
				TableSchema.TableColumn tableColumn105 = new TableSchema.TableColumn(table);
				tableColumn105.ColumnName = "ngay_tiepdon";
				tableColumn105.DataType = DbType.DateTime;
				tableColumn105.MaxLength = 0;
				tableColumn105.AutoIncrement = false;
				tableColumn105.IsNullable = true;
				tableColumn105.IsPrimaryKey = false;
				tableColumn105.IsForeignKey = false;
				tableColumn105.IsReadOnly = false;
				table.Columns.Add(tableColumn105);
				TableSchema.TableColumn tableColumn106 = new TableSchema.TableColumn(table);
				tableColumn106.ColumnName = "sngay_tiepdon";
				tableColumn106.DataType = DbType.DateTime;
				tableColumn106.MaxLength = 0;
				tableColumn106.AutoIncrement = false;
				tableColumn106.IsNullable = true;
				tableColumn106.IsPrimaryKey = false;
				tableColumn106.IsForeignKey = false;
				tableColumn106.IsReadOnly = false;
				table.Columns.Add(tableColumn106);
				TableSchema.TableColumn tableColumn107 = new TableSchema.TableColumn(table);
				tableColumn107.ColumnName = "nguoi_tiepdon";
				tableColumn107.DataType = DbType.AnsiString;
				tableColumn107.MaxLength = 50;
				tableColumn107.AutoIncrement = false;
				tableColumn107.IsNullable = true;
				tableColumn107.IsPrimaryKey = false;
				tableColumn107.IsForeignKey = false;
				tableColumn107.IsReadOnly = false;
				table.Columns.Add(tableColumn107);
				TableSchema.TableColumn tableColumn108 = new TableSchema.TableColumn(table);
				tableColumn108.ColumnName = "trangthai_noitru";
				tableColumn108.DataType = DbType.Byte;
				tableColumn108.MaxLength = 0;
				tableColumn108.AutoIncrement = false;
				tableColumn108.IsNullable = true;
				tableColumn108.IsPrimaryKey = false;
				tableColumn108.IsForeignKey = false;
				tableColumn108.IsReadOnly = false;
				table.Columns.Add(tableColumn108);
				TableSchema.TableColumn tableColumn109 = new TableSchema.TableColumn(table);
				tableColumn109.ColumnName = "ptram_bhyt";
				tableColumn109.DataType = DbType.Decimal;
				tableColumn109.MaxLength = 0;
				tableColumn109.AutoIncrement = false;
				tableColumn109.IsNullable = true;
				tableColumn109.IsPrimaryKey = false;
				tableColumn109.IsForeignKey = false;
				tableColumn109.IsReadOnly = false;
				table.Columns.Add(tableColumn109);
				TableSchema.TableColumn tableColumn110 = new TableSchema.TableColumn(table);
				tableColumn110.ColumnName = "Locked";
				tableColumn110.DataType = DbType.Byte;
				tableColumn110.MaxLength = 0;
				tableColumn110.AutoIncrement = false;
				tableColumn110.IsNullable = true;
				tableColumn110.IsPrimaryKey = false;
				tableColumn110.IsForeignKey = false;
				tableColumn110.IsReadOnly = false;
				table.Columns.Add(tableColumn110);
				TableSchema.TableColumn tableColumn111 = new TableSchema.TableColumn(table);
				tableColumn111.ColumnName = "CMT";
				tableColumn111.DataType = DbType.String;
				tableColumn111.MaxLength = 30;
				tableColumn111.AutoIncrement = false;
				tableColumn111.IsNullable = true;
				tableColumn111.IsPrimaryKey = false;
				tableColumn111.IsForeignKey = false;
				tableColumn111.IsReadOnly = false;
				table.Columns.Add(tableColumn111);
				TableSchema.TableColumn tableColumn112 = new TableSchema.TableColumn(table);
				tableColumn112.ColumnName = "luong_coban";
				tableColumn112.DataType = DbType.Currency;
				tableColumn112.MaxLength = 0;
				tableColumn112.AutoIncrement = false;
				tableColumn112.IsNullable = true;
				tableColumn112.IsPrimaryKey = false;
				tableColumn112.IsForeignKey = false;
				tableColumn112.IsReadOnly = false;
				table.Columns.Add(tableColumn112);
				TableSchema.TableColumn tableColumn113 = new TableSchema.TableColumn(table);
				tableColumn113.ColumnName = "trangthai_capcuu";
				tableColumn113.DataType = DbType.Int32;
				tableColumn113.MaxLength = 0;
				tableColumn113.AutoIncrement = false;
				tableColumn113.IsNullable = true;
				tableColumn113.IsPrimaryKey = false;
				tableColumn113.IsForeignKey = false;
				tableColumn113.IsReadOnly = false;
				table.Columns.Add(tableColumn113);
				TableSchema.TableColumn tableColumn114 = new TableSchema.TableColumn(table);
				tableColumn114.ColumnName = "trieu_chung";
				tableColumn114.DataType = DbType.String;
				tableColumn114.MaxLength = 255;
				tableColumn114.AutoIncrement = false;
				tableColumn114.IsNullable = true;
				tableColumn114.IsPrimaryKey = false;
				tableColumn114.IsForeignKey = false;
				tableColumn114.IsReadOnly = false;
				table.Columns.Add(tableColumn114);
				TableSchema.TableColumn tableColumn115 = new TableSchema.TableColumn(table);
				tableColumn115.ColumnName = "dung_tuyen";
				tableColumn115.DataType = DbType.Byte;
				tableColumn115.MaxLength = 0;
				tableColumn115.AutoIncrement = false;
				tableColumn115.IsNullable = true;
				tableColumn115.IsPrimaryKey = false;
				tableColumn115.IsForeignKey = false;
				tableColumn115.IsReadOnly = false;
				table.Columns.Add(tableColumn115);
				TableSchema.TableColumn tableColumn116 = new TableSchema.TableColumn(table);
				tableColumn116.ColumnName = "chan_doan";
				tableColumn116.DataType = DbType.String;
				tableColumn116.MaxLength = 802;
				tableColumn116.AutoIncrement = false;
				tableColumn116.IsNullable = true;
				tableColumn116.IsPrimaryKey = false;
				tableColumn116.IsForeignKey = false;
				tableColumn116.IsReadOnly = false;
				table.Columns.Add(tableColumn116);
				TableSchema.TableColumn tableColumn117 = new TableSchema.TableColumn(table);
				tableColumn117.ColumnName = "ket_luan";
				tableColumn117.DataType = DbType.String;
				tableColumn117.MaxLength = 500;
				tableColumn117.AutoIncrement = false;
				tableColumn117.IsNullable = true;
				tableColumn117.IsPrimaryKey = false;
				tableColumn117.IsForeignKey = false;
				tableColumn117.IsReadOnly = false;
				table.Columns.Add(tableColumn117);
				TableSchema.TableColumn tableColumn118 = new TableSchema.TableColumn(table);
				tableColumn118.ColumnName = "huong_dieutri";
				tableColumn118.DataType = DbType.String;
				tableColumn118.MaxLength = 500;
				tableColumn118.AutoIncrement = false;
				tableColumn118.IsNullable = true;
				tableColumn118.IsPrimaryKey = false;
				tableColumn118.IsForeignKey = false;
				tableColumn118.IsReadOnly = false;
				table.Columns.Add(tableColumn118);
				TableSchema.TableColumn tableColumn119 = new TableSchema.TableColumn(table);
				tableColumn119.ColumnName = "mabenh_chinh";
				tableColumn119.DataType = DbType.String;
				tableColumn119.MaxLength = 10;
				tableColumn119.AutoIncrement = false;
				tableColumn119.IsNullable = true;
				tableColumn119.IsPrimaryKey = false;
				tableColumn119.IsForeignKey = false;
				tableColumn119.IsReadOnly = false;
				table.Columns.Add(tableColumn119);
				TableSchema.TableColumn tableColumn120 = new TableSchema.TableColumn(table);
				tableColumn120.ColumnName = "mabenh_phu";
				tableColumn120.DataType = DbType.String;
				tableColumn120.MaxLength = 255;
				tableColumn120.AutoIncrement = false;
				tableColumn120.IsNullable = true;
				tableColumn120.IsPrimaryKey = false;
				tableColumn120.IsForeignKey = false;
				tableColumn120.IsReadOnly = false;
				table.Columns.Add(tableColumn120);
				TableSchema.TableColumn tableColumn121 = new TableSchema.TableColumn(table);
				tableColumn121.ColumnName = "hienthi_baocao";
				tableColumn121.DataType = DbType.Byte;
				tableColumn121.MaxLength = 0;
				tableColumn121.AutoIncrement = false;
				tableColumn121.IsNullable = true;
				tableColumn121.IsPrimaryKey = false;
				tableColumn121.IsForeignKey = false;
				tableColumn121.IsReadOnly = false;
				table.Columns.Add(tableColumn121);
				TableSchema.TableColumn tableColumn122 = new TableSchema.TableColumn(table);
				tableColumn122.ColumnName = "so_benh_an";
				tableColumn122.DataType = DbType.String;
				tableColumn122.MaxLength = 50;
				tableColumn122.AutoIncrement = false;
				tableColumn122.IsNullable = true;
				tableColumn122.IsPrimaryKey = false;
				tableColumn122.IsForeignKey = false;
				tableColumn122.IsReadOnly = false;
				table.Columns.Add(tableColumn122);
				TableSchema.TableColumn tableColumn123 = new TableSchema.TableColumn(table);
				tableColumn123.ColumnName = "songay_dieutri";
				tableColumn123.DataType = DbType.Int32;
				tableColumn123.MaxLength = 0;
				tableColumn123.AutoIncrement = false;
				tableColumn123.IsNullable = true;
				tableColumn123.IsPrimaryKey = false;
				tableColumn123.IsForeignKey = false;
				tableColumn123.IsReadOnly = false;
				table.Columns.Add(tableColumn123);
				TableSchema.TableColumn tableColumn124 = new TableSchema.TableColumn(table);
				tableColumn124.ColumnName = "ma_doituong_kcb";
				tableColumn124.DataType = DbType.String;
				tableColumn124.MaxLength = 10;
				tableColumn124.AutoIncrement = false;
				tableColumn124.IsNullable = true;
				tableColumn124.IsPrimaryKey = false;
				tableColumn124.IsForeignKey = false;
				tableColumn124.IsReadOnly = false;
				table.Columns.Add(tableColumn124);
				TableSchema.TableColumn tableColumn125 = new TableSchema.TableColumn(table);
				tableColumn125.ColumnName = "id_khoatiepnhan";
				tableColumn125.DataType = DbType.Int16;
				tableColumn125.MaxLength = 0;
				tableColumn125.AutoIncrement = false;
				tableColumn125.IsNullable = true;
				tableColumn125.IsPrimaryKey = false;
				tableColumn125.IsForeignKey = false;
				tableColumn125.IsReadOnly = false;
				table.Columns.Add(tableColumn125);
				TableSchema.TableColumn tableColumn126 = new TableSchema.TableColumn(table);
				tableColumn126.ColumnName = "solan_kham";
				tableColumn126.DataType = DbType.Int16;
				tableColumn126.MaxLength = 0;
				tableColumn126.AutoIncrement = false;
				tableColumn126.IsNullable = true;
				tableColumn126.IsPrimaryKey = false;
				tableColumn126.IsForeignKey = false;
				tableColumn126.IsReadOnly = false;
				table.Columns.Add(tableColumn126);
				TableSchema.TableColumn tableColumn127 = new TableSchema.TableColumn(table);
				tableColumn127.ColumnName = "noitru";
				tableColumn127.DataType = DbType.Byte;
				tableColumn127.MaxLength = 0;
				tableColumn127.AutoIncrement = false;
				tableColumn127.IsNullable = true;
				tableColumn127.IsPrimaryKey = false;
				tableColumn127.IsForeignKey = false;
				tableColumn127.IsReadOnly = false;
				table.Columns.Add(tableColumn127);
				TableSchema.TableColumn tableColumn128 = new TableSchema.TableColumn(table);
				tableColumn128.ColumnName = "ma_khoa_thuchien";
				tableColumn128.DataType = DbType.String;
				tableColumn128.MaxLength = 10;
				tableColumn128.AutoIncrement = false;
				tableColumn128.IsNullable = true;
				tableColumn128.IsPrimaryKey = false;
				tableColumn128.IsForeignKey = false;
				tableColumn128.IsReadOnly = false;
				table.Columns.Add(tableColumn128);
				TableSchema.TableColumn tableColumn129 = new TableSchema.TableColumn(table);
				tableColumn129.ColumnName = "chandoan_kemtheo";
				tableColumn129.DataType = DbType.String;
				tableColumn129.MaxLength = 255;
				tableColumn129.AutoIncrement = false;
				tableColumn129.IsNullable = true;
				tableColumn129.IsPrimaryKey = false;
				tableColumn129.IsForeignKey = false;
				tableColumn129.IsReadOnly = false;
				table.Columns.Add(tableColumn129);
				TableSchema.TableColumn tableColumn130 = new TableSchema.TableColumn(table);
				tableColumn130.ColumnName = "nguoi_ketthuc";
				tableColumn130.DataType = DbType.String;
				tableColumn130.MaxLength = 30;
				tableColumn130.AutoIncrement = false;
				tableColumn130.IsNullable = true;
				tableColumn130.IsPrimaryKey = false;
				tableColumn130.IsForeignKey = false;
				tableColumn130.IsReadOnly = false;
				table.Columns.Add(tableColumn130);
				TableSchema.TableColumn tableColumn131 = new TableSchema.TableColumn(table);
				tableColumn131.ColumnName = "ngay_ketthuc";
				tableColumn131.DataType = DbType.DateTime;
				tableColumn131.MaxLength = 0;
				tableColumn131.AutoIncrement = false;
				tableColumn131.IsNullable = true;
				tableColumn131.IsPrimaryKey = false;
				tableColumn131.IsForeignKey = false;
				tableColumn131.IsReadOnly = false;
				table.Columns.Add(tableColumn131);
				TableSchema.TableColumn tableColumn132 = new TableSchema.TableColumn(table);
				tableColumn132.ColumnName = "Lydo_ketthuc";
				tableColumn132.DataType = DbType.String;
				tableColumn132.MaxLength = 50;
				tableColumn132.AutoIncrement = false;
				tableColumn132.IsNullable = true;
				tableColumn132.IsPrimaryKey = false;
				tableColumn132.IsForeignKey = false;
				tableColumn132.IsReadOnly = false;
				table.Columns.Add(tableColumn132);
				TableSchema.TableColumn tableColumn133 = new TableSchema.TableColumn(table);
				tableColumn133.ColumnName = "trangthai_ngoaitru";
				tableColumn133.DataType = DbType.Byte;
				tableColumn133.MaxLength = 0;
				tableColumn133.AutoIncrement = false;
				tableColumn133.IsNullable = true;
				tableColumn133.IsPrimaryKey = false;
				tableColumn133.IsForeignKey = false;
				tableColumn133.IsReadOnly = false;
				table.Columns.Add(tableColumn133);
				TableSchema.TableColumn tableColumn134 = new TableSchema.TableColumn(table);
				tableColumn134.ColumnName = "dia_chi";
				tableColumn134.DataType = DbType.String;
				tableColumn134.MaxLength = 255;
				tableColumn134.AutoIncrement = false;
				tableColumn134.IsNullable = true;
				tableColumn134.IsPrimaryKey = false;
				tableColumn134.IsForeignKey = false;
				tableColumn134.IsReadOnly = false;
				table.Columns.Add(tableColumn134);
				TableSchema.TableColumn tableColumn135 = new TableSchema.TableColumn(table);
				tableColumn135.ColumnName = "diachi_bhyt";
				tableColumn135.DataType = DbType.String;
				tableColumn135.MaxLength = 255;
				tableColumn135.AutoIncrement = false;
				tableColumn135.IsNullable = true;
				tableColumn135.IsPrimaryKey = false;
				tableColumn135.IsForeignKey = false;
				tableColumn135.IsReadOnly = false;
				table.Columns.Add(tableColumn135);
				TableSchema.TableColumn tableColumn136 = new TableSchema.TableColumn(table);
				tableColumn136.ColumnName = "ngaytao_luotkham";
				tableColumn136.DataType = DbType.DateTime;
				tableColumn136.MaxLength = 0;
				tableColumn136.AutoIncrement = false;
				tableColumn136.IsNullable = true;
				tableColumn136.IsPrimaryKey = false;
				tableColumn136.IsForeignKey = false;
				tableColumn136.IsReadOnly = false;
				table.Columns.Add(tableColumn136);
				TableSchema.TableColumn tableColumn137 = new TableSchema.TableColumn(table);
				tableColumn137.ColumnName = "nguoitao_luotkham";
				tableColumn137.DataType = DbType.String;
				tableColumn137.MaxLength = 50;
				tableColumn137.AutoIncrement = false;
				tableColumn137.IsNullable = true;
				tableColumn137.IsPrimaryKey = false;
				tableColumn137.IsForeignKey = false;
				tableColumn137.IsReadOnly = false;
				table.Columns.Add(tableColumn137);
				TableSchema.TableColumn tableColumn138 = new TableSchema.TableColumn(table);
				tableColumn138.ColumnName = "ngaysua_luotkham";
				tableColumn138.DataType = DbType.DateTime;
				tableColumn138.MaxLength = 0;
				tableColumn138.AutoIncrement = false;
				tableColumn138.IsNullable = true;
				tableColumn138.IsPrimaryKey = false;
				tableColumn138.IsForeignKey = false;
				tableColumn138.IsReadOnly = false;
				table.Columns.Add(tableColumn138);
				TableSchema.TableColumn tableColumn139 = new TableSchema.TableColumn(table);
				tableColumn139.ColumnName = "nguoisua_luotkham";
				tableColumn139.DataType = DbType.String;
				tableColumn139.MaxLength = 50;
				tableColumn139.AutoIncrement = false;
				tableColumn139.IsNullable = true;
				tableColumn139.IsPrimaryKey = false;
				tableColumn139.IsForeignKey = false;
				tableColumn139.IsReadOnly = false;
				table.Columns.Add(tableColumn139);
				TableSchema.TableColumn tableColumn140 = new TableSchema.TableColumn(table);
				tableColumn140.ColumnName = "ten_doituong_kcb";
				tableColumn140.DataType = DbType.String;
				tableColumn140.MaxLength = 100;
				tableColumn140.AutoIncrement = false;
				tableColumn140.IsNullable = true;
				tableColumn140.IsPrimaryKey = false;
				tableColumn140.IsForeignKey = false;
				tableColumn140.IsReadOnly = false;
				table.Columns.Add(tableColumn140);
				TableSchema.TableColumn tableColumn141 = new TableSchema.TableColumn(table);
				tableColumn141.ColumnName = "id_thanhtoanhuy";
				tableColumn141.DataType = DbType.Int64;
				tableColumn141.MaxLength = 0;
				tableColumn141.AutoIncrement = false;
				tableColumn141.IsNullable = true;
				tableColumn141.IsPrimaryKey = false;
				tableColumn141.IsForeignKey = false;
				tableColumn141.IsReadOnly = false;
				table.Columns.Add(tableColumn141);
				TableSchema.TableColumn tableColumn142 = new TableSchema.TableColumn(table);
				tableColumn142.ColumnName = "ma_lydo_huy";
				tableColumn142.DataType = DbType.String;
				tableColumn142.MaxLength = 20;
				tableColumn142.AutoIncrement = false;
				tableColumn142.IsNullable = true;
				tableColumn142.IsPrimaryKey = false;
				tableColumn142.IsForeignKey = false;
				tableColumn142.IsReadOnly = false;
				table.Columns.Add(tableColumn142);
				TableSchema.TableColumn tableColumn143 = new TableSchema.TableColumn(table);
				tableColumn143.ColumnName = "ten_lydo_huy";
				tableColumn143.DataType = DbType.String;
				tableColumn143.MaxLength = 1000;
				tableColumn143.AutoIncrement = false;
				tableColumn143.IsNullable = true;
				tableColumn143.IsPrimaryKey = false;
				tableColumn143.IsForeignKey = false;
				tableColumn143.IsReadOnly = false;
				table.Columns.Add(tableColumn143);
				TableSchema.TableColumn tableColumn144 = new TableSchema.TableColumn(table);
				tableColumn144.ColumnName = "ten_noichuyenden";
				tableColumn144.DataType = DbType.String;
				tableColumn144.MaxLength = 200;
				tableColumn144.AutoIncrement = false;
				tableColumn144.IsNullable = true;
				tableColumn144.IsPrimaryKey = false;
				tableColumn144.IsForeignKey = false;
				tableColumn144.IsReadOnly = false;
				table.Columns.Add(tableColumn144);
				TableSchema.TableColumn tableColumn145 = new TableSchema.TableColumn(table);
				tableColumn145.ColumnName = "ten_noichuyendi";
				tableColumn145.DataType = DbType.String;
				tableColumn145.MaxLength = 200;
				tableColumn145.AutoIncrement = false;
				tableColumn145.IsNullable = true;
				tableColumn145.IsPrimaryKey = false;
				tableColumn145.IsForeignKey = false;
				tableColumn145.IsReadOnly = false;
				table.Columns.Add(tableColumn145);
				TableSchema.TableColumn tableColumn146 = new TableSchema.TableColumn(table);
				tableColumn146.ColumnName = "madtuong_sinhsong";
				tableColumn146.DataType = DbType.String;
				tableColumn146.MaxLength = 10;
				tableColumn146.AutoIncrement = false;
				tableColumn146.IsNullable = true;
				tableColumn146.IsPrimaryKey = false;
				tableColumn146.IsForeignKey = false;
				tableColumn146.IsReadOnly = false;
				table.Columns.Add(tableColumn146);
				TableSchema.TableColumn tableColumn147 = new TableSchema.TableColumn(table);
				tableColumn147.ColumnName = "ngay_du5nam";
				tableColumn147.DataType = DbType.DateTime;
				tableColumn147.MaxLength = 0;
				tableColumn147.AutoIncrement = false;
				tableColumn147.IsNullable = true;
				tableColumn147.IsPrimaryKey = false;
				tableColumn147.IsForeignKey = false;
				tableColumn147.IsReadOnly = false;
				table.Columns.Add(tableColumn147);
				TableSchema.TableColumn tableColumn148 = new TableSchema.TableColumn(table);
				tableColumn148.ColumnName = "giay_bhyt";
				tableColumn148.DataType = DbType.Byte;
				tableColumn148.MaxLength = 0;
				tableColumn148.AutoIncrement = false;
				tableColumn148.IsNullable = true;
				tableColumn148.IsPrimaryKey = false;
				tableColumn148.IsForeignKey = false;
				tableColumn148.IsReadOnly = false;
				table.Columns.Add(tableColumn148);
				RecordBase<VKcbThanhtoan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_kcb_thanhtoan", table);
			}
		}

		// Token: 0x060058C9 RID: 22729 RVA: 0x001681B4 File Offset: 0x001663B4
		public static Query CreateQuery()
		{
			return new Query(VKcbThanhtoan.Schema);
		}

		// Token: 0x060058CA RID: 22730 RVA: 0x001681D0 File Offset: 0x001663D0
		public VKcbThanhtoan()
		{
			VKcbThanhtoan.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x060058CB RID: 22731 RVA: 0x001681F0 File Offset: 0x001663F0
		public VKcbThanhtoan(bool useDatabaseDefaults)
		{
			VKcbThanhtoan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060058CC RID: 22732 RVA: 0x00168224 File Offset: 0x00166424
		public VKcbThanhtoan(object keyID)
		{
			VKcbThanhtoan.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x060058CD RID: 22733 RVA: 0x0016823D File Offset: 0x0016643D
		public VKcbThanhtoan(string columnName, object columnValue)
		{
			VKcbThanhtoan.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001ECD RID: 7885
		// (get) Token: 0x060058CE RID: 22734 RVA: 0x00168258 File Offset: 0x00166458
		// (set) Token: 0x060058CF RID: 22735 RVA: 0x00168275 File Offset: 0x00166475
		[XmlAttribute("IdChitiet")]
		[Bindable(true)]
		public long IdChitiet
		{
			get
			{
				return this.GetColumnValue<long>("id_chitiet");
			}
			set
			{
				base.SetColumnValue("id_chitiet", value);
			}
		}

		// Token: 0x17001ECE RID: 7886
		// (get) Token: 0x060058D0 RID: 22736 RVA: 0x0016828C File Offset: 0x0016648C
		// (set) Token: 0x060058D1 RID: 22737 RVA: 0x001682A9 File Offset: 0x001664A9
		[Bindable(true)]
		[XmlAttribute("IdThanhtoan")]
		public long IdThanhtoan
		{
			get
			{
				return this.GetColumnValue<long>("id_thanhtoan");
			}
			set
			{
				base.SetColumnValue("id_thanhtoan", value);
			}
		}

		// Token: 0x17001ECF RID: 7887
		// (get) Token: 0x060058D2 RID: 22738 RVA: 0x001682C0 File Offset: 0x001664C0
		// (set) Token: 0x060058D3 RID: 22739 RVA: 0x001682DD File Offset: 0x001664DD
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public decimal? SoLuong
		{
			get
			{
				return this.GetColumnValue<decimal?>("so_luong");
			}
			set
			{
				base.SetColumnValue("so_luong", value);
			}
		}

		// Token: 0x17001ED0 RID: 7888
		// (get) Token: 0x060058D4 RID: 22740 RVA: 0x001682F4 File Offset: 0x001664F4
		// (set) Token: 0x060058D5 RID: 22741 RVA: 0x00168311 File Offset: 0x00166511
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return this.GetColumnValue<decimal>("don_gia");
			}
			set
			{
				base.SetColumnValue("don_gia", value);
			}
		}

		// Token: 0x17001ED1 RID: 7889
		// (get) Token: 0x060058D6 RID: 22742 RVA: 0x00168328 File Offset: 0x00166528
		// (set) Token: 0x060058D7 RID: 22743 RVA: 0x00168345 File Offset: 0x00166545
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
		public decimal BnhanChitra
		{
			get
			{
				return this.GetColumnValue<decimal>("bnhan_chitra");
			}
			set
			{
				base.SetColumnValue("bnhan_chitra", value);
			}
		}

		// Token: 0x17001ED2 RID: 7890
		// (get) Token: 0x060058D8 RID: 22744 RVA: 0x0016835C File Offset: 0x0016655C
		// (set) Token: 0x060058D9 RID: 22745 RVA: 0x00168379 File Offset: 0x00166579
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
		public decimal BhytChitra
		{
			get
			{
				return this.GetColumnValue<decimal>("bhyt_chitra");
			}
			set
			{
				base.SetColumnValue("bhyt_chitra", value);
			}
		}

		// Token: 0x17001ED3 RID: 7891
		// (get) Token: 0x060058DA RID: 22746 RVA: 0x00168390 File Offset: 0x00166590
		// (set) Token: 0x060058DB RID: 22747 RVA: 0x001683AD File Offset: 0x001665AD
		[Bindable(true)]
		[XmlAttribute("PhuThu")]
		public decimal PhuThu
		{
			get
			{
				return this.GetColumnValue<decimal>("phu_thu");
			}
			set
			{
				base.SetColumnValue("phu_thu", value);
			}
		}

		// Token: 0x17001ED4 RID: 7892
		// (get) Token: 0x060058DC RID: 22748 RVA: 0x001683C4 File Offset: 0x001665C4
		// (set) Token: 0x060058DD RID: 22749 RVA: 0x001683E1 File Offset: 0x001665E1
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte TuTuc
		{
			get
			{
				return this.GetColumnValue<byte>("tu_tuc");
			}
			set
			{
				base.SetColumnValue("tu_tuc", value);
			}
		}

		// Token: 0x17001ED5 RID: 7893
		// (get) Token: 0x060058DE RID: 22750 RVA: 0x001683F8 File Offset: 0x001665F8
		// (set) Token: 0x060058DF RID: 22751 RVA: 0x00168415 File Offset: 0x00166615
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public int IdPhieu
		{
			get
			{
				return this.GetColumnValue<int>("id_phieu");
			}
			set
			{
				base.SetColumnValue("id_phieu", value);
			}
		}

		// Token: 0x17001ED6 RID: 7894
		// (get) Token: 0x060058E0 RID: 22752 RVA: 0x0016842C File Offset: 0x0016662C
		// (set) Token: 0x060058E1 RID: 22753 RVA: 0x00168449 File Offset: 0x00166649
		[XmlAttribute("IdPhieuChitiet")]
		[Bindable(true)]
		public int IdPhieuChitiet
		{
			get
			{
				return this.GetColumnValue<int>("id_phieu_chitiet");
			}
			set
			{
				base.SetColumnValue("id_phieu_chitiet", value);
			}
		}

		// Token: 0x17001ED7 RID: 7895
		// (get) Token: 0x060058E2 RID: 22754 RVA: 0x00168460 File Offset: 0x00166660
		// (set) Token: 0x060058E3 RID: 22755 RVA: 0x0016847D File Offset: 0x0016667D
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public int IdDichvu
		{
			get
			{
				return this.GetColumnValue<int>("id_dichvu");
			}
			set
			{
				base.SetColumnValue("id_dichvu", value);
			}
		}

		// Token: 0x17001ED8 RID: 7896
		// (get) Token: 0x060058E4 RID: 22756 RVA: 0x00168494 File Offset: 0x00166694
		// (set) Token: 0x060058E5 RID: 22757 RVA: 0x001684B1 File Offset: 0x001666B1
		[Bindable(true)]
		[XmlAttribute("IdChitietdichvu")]
		public int IdChitietdichvu
		{
			get
			{
				return this.GetColumnValue<int>("id_chitietdichvu");
			}
			set
			{
				base.SetColumnValue("id_chitietdichvu", value);
			}
		}

		// Token: 0x17001ED9 RID: 7897
		// (get) Token: 0x060058E6 RID: 22758 RVA: 0x001684C8 File Offset: 0x001666C8
		// (set) Token: 0x060058E7 RID: 22759 RVA: 0x001684E5 File Offset: 0x001666E5
		[XmlAttribute("MaChitietdichvu")]
		[Bindable(true)]
		public string MaChitietdichvu
		{
			get
			{
				return this.GetColumnValue<string>("ma_chitietdichvu");
			}
			set
			{
				base.SetColumnValue("ma_chitietdichvu", value);
			}
		}

		// Token: 0x17001EDA RID: 7898
		// (get) Token: 0x060058E8 RID: 22760 RVA: 0x001684F8 File Offset: 0x001666F8
		// (set) Token: 0x060058E9 RID: 22761 RVA: 0x00168515 File Offset: 0x00166715
		[XmlAttribute("MaChitietdichvuBhyt")]
		[Bindable(true)]
		public string MaChitietdichvuBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_chitietdichvu_bhyt");
			}
			set
			{
				base.SetColumnValue("ma_chitietdichvu_bhyt", value);
			}
		}

		// Token: 0x17001EDB RID: 7899
		// (get) Token: 0x060058EA RID: 22762 RVA: 0x00168528 File Offset: 0x00166728
		// (set) Token: 0x060058EB RID: 22763 RVA: 0x00168545 File Offset: 0x00166745
		[Bindable(true)]
		[XmlAttribute("TenChitietdichvu")]
		public string TenChitietdichvu
		{
			get
			{
				return this.GetColumnValue<string>("ten_chitietdichvu");
			}
			set
			{
				base.SetColumnValue("ten_chitietdichvu", value);
			}
		}

		// Token: 0x17001EDC RID: 7900
		// (get) Token: 0x060058EC RID: 22764 RVA: 0x00168558 File Offset: 0x00166758
		// (set) Token: 0x060058ED RID: 22765 RVA: 0x00168575 File Offset: 0x00166775
		[XmlAttribute("TenChitietdichvuBhyt")]
		[Bindable(true)]
		public string TenChitietdichvuBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ten_chitietdichvu_bhyt");
			}
			set
			{
				base.SetColumnValue("ten_chitietdichvu_bhyt", value);
			}
		}

		// Token: 0x17001EDD RID: 7901
		// (get) Token: 0x060058EE RID: 22766 RVA: 0x00168588 File Offset: 0x00166788
		// (set) Token: 0x060058EF RID: 22767 RVA: 0x001685A5 File Offset: 0x001667A5
		[XmlAttribute("TenDichvu")]
		[Bindable(true)]
		public string TenDichvu
		{
			get
			{
				return this.GetColumnValue<string>("ten_dichvu");
			}
			set
			{
				base.SetColumnValue("ten_dichvu", value);
			}
		}

		// Token: 0x17001EDE RID: 7902
		// (get) Token: 0x060058F0 RID: 22768 RVA: 0x001685B8 File Offset: 0x001667B8
		// (set) Token: 0x060058F1 RID: 22769 RVA: 0x001685D5 File Offset: 0x001667D5
		[Bindable(true)]
		[XmlAttribute("TenBhyt")]
		public string TenBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ten_bhyt");
			}
			set
			{
				base.SetColumnValue("ten_bhyt", value);
			}
		}

		// Token: 0x17001EDF RID: 7903
		// (get) Token: 0x060058F2 RID: 22770 RVA: 0x001685E8 File Offset: 0x001667E8
		// (set) Token: 0x060058F3 RID: 22771 RVA: 0x00168605 File Offset: 0x00166805
		[Bindable(true)]
		[XmlAttribute("DonviTinh")]
		public string DonviTinh
		{
			get
			{
				return this.GetColumnValue<string>("donvi_tinh");
			}
			set
			{
				base.SetColumnValue("donvi_tinh", value);
			}
		}

		// Token: 0x17001EE0 RID: 7904
		// (get) Token: 0x060058F4 RID: 22772 RVA: 0x00168618 File Offset: 0x00166818
		// (set) Token: 0x060058F5 RID: 22773 RVA: 0x00168635 File Offset: 0x00166835
		[XmlAttribute("SttIn")]
		[Bindable(true)]
		public int? SttIn
		{
			get
			{
				return this.GetColumnValue<int?>("stt_in");
			}
			set
			{
				base.SetColumnValue("stt_in", value);
			}
		}

		// Token: 0x17001EE1 RID: 7905
		// (get) Token: 0x060058F6 RID: 22774 RVA: 0x0016864C File Offset: 0x0016684C
		// (set) Token: 0x060058F7 RID: 22775 RVA: 0x00168669 File Offset: 0x00166869
		[XmlAttribute("IdKhoakcb")]
		[Bindable(true)]
		public int? IdKhoakcb
		{
			get
			{
				return this.GetColumnValue<int?>("id_khoakcb");
			}
			set
			{
				base.SetColumnValue("id_khoakcb", value);
			}
		}

		// Token: 0x17001EE2 RID: 7906
		// (get) Token: 0x060058F8 RID: 22776 RVA: 0x00168680 File Offset: 0x00166880
		// (set) Token: 0x060058F9 RID: 22777 RVA: 0x0016869D File Offset: 0x0016689D
		[XmlAttribute("IdPhongkham")]
		[Bindable(true)]
		public short? IdPhongkham
		{
			get
			{
				return this.GetColumnValue<short?>("id_phongkham");
			}
			set
			{
				base.SetColumnValue("id_phongkham", value);
			}
		}

		// Token: 0x17001EE3 RID: 7907
		// (get) Token: 0x060058FA RID: 22778 RVA: 0x001686B4 File Offset: 0x001668B4
		// (set) Token: 0x060058FB RID: 22779 RVA: 0x001686D1 File Offset: 0x001668D1
		[Bindable(true)]
		[XmlAttribute("IdBacsiChidinh")]
		public short? IdBacsiChidinh
		{
			get
			{
				return this.GetColumnValue<short?>("id_bacsi_chidinh");
			}
			set
			{
				base.SetColumnValue("id_bacsi_chidinh", value);
			}
		}

		// Token: 0x17001EE4 RID: 7908
		// (get) Token: 0x060058FC RID: 22780 RVA: 0x001686E8 File Offset: 0x001668E8
		// (set) Token: 0x060058FD RID: 22781 RVA: 0x00168705 File Offset: 0x00166905
		[XmlAttribute("IdLoaithanhtoan")]
		[Bindable(true)]
		public byte IdLoaithanhtoan
		{
			get
			{
				return this.GetColumnValue<byte>("id_loaithanhtoan");
			}
			set
			{
				base.SetColumnValue("id_loaithanhtoan", value);
			}
		}

		// Token: 0x17001EE5 RID: 7909
		// (get) Token: 0x060058FE RID: 22782 RVA: 0x0016871C File Offset: 0x0016691C
		// (set) Token: 0x060058FF RID: 22783 RVA: 0x00168739 File Offset: 0x00166939
		[Bindable(true)]
		[XmlAttribute("TenLoaithanhtoan")]
		public string TenLoaithanhtoan
		{
			get
			{
				return this.GetColumnValue<string>("ten_loaithanhtoan");
			}
			set
			{
				base.SetColumnValue("ten_loaithanhtoan", value);
			}
		}

		// Token: 0x17001EE6 RID: 7910
		// (get) Token: 0x06005900 RID: 22784 RVA: 0x0016874C File Offset: 0x0016694C
		// (set) Token: 0x06005901 RID: 22785 RVA: 0x00168769 File Offset: 0x00166969
		[XmlAttribute("KieuChietkhau")]
		[Bindable(true)]
		public string KieuChietkhau
		{
			get
			{
				return this.GetColumnValue<string>("kieu_chietkhau");
			}
			set
			{
				base.SetColumnValue("kieu_chietkhau", value);
			}
		}

		// Token: 0x17001EE7 RID: 7911
		// (get) Token: 0x06005902 RID: 22786 RVA: 0x0016877C File Offset: 0x0016697C
		// (set) Token: 0x06005903 RID: 22787 RVA: 0x00168799 File Offset: 0x00166999
		[Bindable(true)]
		[XmlAttribute("TileChietkhau")]
		public decimal? TileChietkhau
		{
			get
			{
				return this.GetColumnValue<decimal?>("tile_chietkhau");
			}
			set
			{
				base.SetColumnValue("tile_chietkhau", value);
			}
		}

		// Token: 0x17001EE8 RID: 7912
		// (get) Token: 0x06005904 RID: 22788 RVA: 0x001687B0 File Offset: 0x001669B0
		// (set) Token: 0x06005905 RID: 22789 RVA: 0x001687CD File Offset: 0x001669CD
		[XmlAttribute("TienChietkhau")]
		[Bindable(true)]
		public decimal TienChietkhau
		{
			get
			{
				return this.GetColumnValue<decimal>("tien_chietkhau");
			}
			set
			{
				base.SetColumnValue("tien_chietkhau", value);
			}
		}

		// Token: 0x17001EE9 RID: 7913
		// (get) Token: 0x06005906 RID: 22790 RVA: 0x001687E4 File Offset: 0x001669E4
		// (set) Token: 0x06005907 RID: 22791 RVA: 0x00168801 File Offset: 0x00166A01
		[Bindable(true)]
		[XmlAttribute("NguoiHuy")]
		public string NguoiHuy
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_huy");
			}
			set
			{
				base.SetColumnValue("nguoi_huy", value);
			}
		}

		// Token: 0x17001EEA RID: 7914
		// (get) Token: 0x06005908 RID: 22792 RVA: 0x00168814 File Offset: 0x00166A14
		// (set) Token: 0x06005909 RID: 22793 RVA: 0x00168831 File Offset: 0x00166A31
		[XmlAttribute("MatheBhytLichsu")]
		[Bindable(true)]
		public string MatheBhytLichsu
		{
			get
			{
				return this.GetColumnValue<string>("mathe_bhyt_lichsu");
			}
			set
			{
				base.SetColumnValue("mathe_bhyt_lichsu", value);
			}
		}

		// Token: 0x17001EEB RID: 7915
		// (get) Token: 0x0600590A RID: 22794 RVA: 0x00168844 File Offset: 0x00166A44
		// (set) Token: 0x0600590B RID: 22795 RVA: 0x00168861 File Offset: 0x00166A61
		[XmlAttribute("IdLichsuDoituongKcb")]
		[Bindable(true)]
		public long? IdLichsuDoituongKcb
		{
			get
			{
				return this.GetColumnValue<long?>("id_lichsu_doituong_Kcb");
			}
			set
			{
				base.SetColumnValue("id_lichsu_doituong_Kcb", value);
			}
		}

		// Token: 0x17001EEC RID: 7916
		// (get) Token: 0x0600590C RID: 22796 RVA: 0x00168878 File Offset: 0x00166A78
		// (set) Token: 0x0600590D RID: 22797 RVA: 0x00168895 File Offset: 0x00166A95
		[Bindable(true)]
		[XmlAttribute("NgayHuy")]
		public DateTime NgayHuy
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_huy");
			}
			set
			{
				base.SetColumnValue("ngay_huy", value);
			}
		}

		// Token: 0x17001EED RID: 7917
		// (get) Token: 0x0600590E RID: 22798 RVA: 0x001688AC File Offset: 0x00166AAC
		// (set) Token: 0x0600590F RID: 22799 RVA: 0x001688C9 File Offset: 0x00166AC9
		[XmlAttribute("TrangthaiHuy")]
		[Bindable(true)]
		public byte? TrangthaiHuy
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_huy");
			}
			set
			{
				base.SetColumnValue("trangthai_huy", value);
			}
		}

		// Token: 0x17001EEE RID: 7918
		// (get) Token: 0x06005910 RID: 22800 RVA: 0x001688E0 File Offset: 0x00166AE0
		// (set) Token: 0x06005911 RID: 22801 RVA: 0x001688FD File Offset: 0x00166AFD
		[XmlAttribute("TrangthaiBhyt")]
		[Bindable(true)]
		public byte? TrangthaiBhyt
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_bhyt");
			}
			set
			{
				base.SetColumnValue("trangthai_bhyt", value);
			}
		}

		// Token: 0x17001EEF RID: 7919
		// (get) Token: 0x06005912 RID: 22802 RVA: 0x00168914 File Offset: 0x00166B14
		// (set) Token: 0x06005913 RID: 22803 RVA: 0x00168931 File Offset: 0x00166B31
		[Bindable(true)]
		[XmlAttribute("TrangthaiChuyen")]
		public byte? TrangthaiChuyen
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_chuyen");
			}
			set
			{
				base.SetColumnValue("trangthai_chuyen", value);
			}
		}

		// Token: 0x17001EF0 RID: 7920
		// (get) Token: 0x06005914 RID: 22804 RVA: 0x00168948 File Offset: 0x00166B48
		// (set) Token: 0x06005915 RID: 22805 RVA: 0x00168965 File Offset: 0x00166B65
		[XmlAttribute("NoiTru")]
		[Bindable(true)]
		public byte NoiTru
		{
			get
			{
				return this.GetColumnValue<byte>("noi_tru");
			}
			set
			{
				base.SetColumnValue("noi_tru", value);
			}
		}

		// Token: 0x17001EF1 RID: 7921
		// (get) Token: 0x06005916 RID: 22806 RVA: 0x0016897C File Offset: 0x00166B7C
		// (set) Token: 0x06005917 RID: 22807 RVA: 0x00168999 File Offset: 0x00166B99
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
		public short? IdLoaidoituongKcb
		{
			get
			{
				return this.GetColumnValue<short?>("id_loaidoituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_loaidoituong_kcb", value);
			}
		}

		// Token: 0x17001EF2 RID: 7922
		// (get) Token: 0x06005918 RID: 22808 RVA: 0x001689B0 File Offset: 0x00166BB0
		// (set) Token: 0x06005919 RID: 22809 RVA: 0x001689CD File Offset: 0x00166BCD
		[XmlAttribute("TinhChiphi")]
		[Bindable(true)]
		public byte TinhChiphi
		{
			get
			{
				return this.GetColumnValue<byte>("tinh_chiphi");
			}
			set
			{
				base.SetColumnValue("tinh_chiphi", value);
			}
		}

		// Token: 0x17001EF3 RID: 7923
		// (get) Token: 0x0600591A RID: 22810 RVA: 0x001689E4 File Offset: 0x00166BE4
		// (set) Token: 0x0600591B RID: 22811 RVA: 0x00168A01 File Offset: 0x00166C01
		[Bindable(true)]
		[XmlAttribute("IdLoaidichvu")]
		public string IdLoaidichvu
		{
			get
			{
				return this.GetColumnValue<string>("id_loaidichvu");
			}
			set
			{
				base.SetColumnValue("id_loaidichvu", value);
			}
		}

		// Token: 0x17001EF4 RID: 7924
		// (get) Token: 0x0600591C RID: 22812 RVA: 0x00168A14 File Offset: 0x00166C14
		// (set) Token: 0x0600591D RID: 22813 RVA: 0x00168A31 File Offset: 0x00166C31
		[XmlAttribute("TenLoaidichvu")]
		[Bindable(true)]
		public string TenLoaidichvu
		{
			get
			{
				return this.GetColumnValue<string>("ten_loaidichvu");
			}
			set
			{
				base.SetColumnValue("ten_loaidichvu", value);
			}
		}

		// Token: 0x17001EF5 RID: 7925
		// (get) Token: 0x0600591E RID: 22814 RVA: 0x00168A44 File Offset: 0x00166C44
		// (set) Token: 0x0600591F RID: 22815 RVA: 0x00168A61 File Offset: 0x00166C61
		[XmlAttribute("MaDichvu")]
		[Bindable(true)]
		public string MaDichvu
		{
			get
			{
				return this.GetColumnValue<string>("ma_dichvu");
			}
			set
			{
				base.SetColumnValue("ma_dichvu", value);
			}
		}

		// Token: 0x17001EF6 RID: 7926
		// (get) Token: 0x06005920 RID: 22816 RVA: 0x00168A74 File Offset: 0x00166C74
		// (set) Token: 0x06005921 RID: 22817 RVA: 0x00168A91 File Offset: 0x00166C91
		[Bindable(true)]
		[XmlAttribute("MaBhyt")]
		public string MaBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_bhyt");
			}
			set
			{
				base.SetColumnValue("ma_bhyt", value);
			}
		}

		// Token: 0x17001EF7 RID: 7927
		// (get) Token: 0x06005922 RID: 22818 RVA: 0x00168AA4 File Offset: 0x00166CA4
		// (set) Token: 0x06005923 RID: 22819 RVA: 0x00168AC1 File Offset: 0x00166CC1
		[Bindable(true)]
		[XmlAttribute("SttHthiDichvu")]
		public short? SttHthiDichvu
		{
			get
			{
				return this.GetColumnValue<short?>("stt_hthi_dichvu");
			}
			set
			{
				base.SetColumnValue("stt_hthi_dichvu", value);
			}
		}

		// Token: 0x17001EF8 RID: 7928
		// (get) Token: 0x06005924 RID: 22820 RVA: 0x00168AD8 File Offset: 0x00166CD8
		// (set) Token: 0x06005925 RID: 22821 RVA: 0x00168AF5 File Offset: 0x00166CF5
		[XmlAttribute("SttHthiChitiet")]
		[Bindable(true)]
		public int? SttHthiChitiet
		{
			get
			{
				return this.GetColumnValue<int?>("stt_hthi_chitiet");
			}
			set
			{
				base.SetColumnValue("stt_hthi_chitiet", value);
			}
		}

		// Token: 0x17001EF9 RID: 7929
		// (get) Token: 0x06005926 RID: 22822 RVA: 0x00168B0C File Offset: 0x00166D0C
		// (set) Token: 0x06005927 RID: 22823 RVA: 0x00168B29 File Offset: 0x00166D29
		[XmlAttribute("NhomBaocaoDichvu")]
		[Bindable(true)]
		public string NhomBaocaoDichvu
		{
			get
			{
				return this.GetColumnValue<string>("nhom_baocao_dichvu");
			}
			set
			{
				base.SetColumnValue("nhom_baocao_dichvu", value);
			}
		}

		// Token: 0x17001EFA RID: 7930
		// (get) Token: 0x06005928 RID: 22824 RVA: 0x00168B3C File Offset: 0x00166D3C
		// (set) Token: 0x06005929 RID: 22825 RVA: 0x00168B59 File Offset: 0x00166D59
		[XmlAttribute("NhomBaocaoChitiet")]
		[Bindable(true)]
		public string NhomBaocaoChitiet
		{
			get
			{
				return this.GetColumnValue<string>("nhom_baocao_chitiet");
			}
			set
			{
				base.SetColumnValue("nhom_baocao_chitiet", value);
			}
		}

		// Token: 0x17001EFB RID: 7931
		// (get) Token: 0x0600592A RID: 22826 RVA: 0x00168B6C File Offset: 0x00166D6C
		// (set) Token: 0x0600592B RID: 22827 RVA: 0x00168B89 File Offset: 0x00166D89
		[Bindable(true)]
		[XmlAttribute("Tt")]
		public decimal? Tt
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT");
			}
			set
			{
				base.SetColumnValue("TT", value);
			}
		}

		// Token: 0x17001EFC RID: 7932
		// (get) Token: 0x0600592C RID: 22828 RVA: 0x00168BA0 File Offset: 0x00166DA0
		// (set) Token: 0x0600592D RID: 22829 RVA: 0x00168BBD File Offset: 0x00166DBD
		[Bindable(true)]
		[XmlAttribute("TtBn")]
		public decimal? TtBn
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_BN");
			}
			set
			{
				base.SetColumnValue("TT_BN", value);
			}
		}

		// Token: 0x17001EFD RID: 7933
		// (get) Token: 0x0600592E RID: 22830 RVA: 0x00168BD4 File Offset: 0x00166DD4
		// (set) Token: 0x0600592F RID: 22831 RVA: 0x00168BF1 File Offset: 0x00166DF1
		[XmlAttribute("TtBnTutuc")]
		[Bindable(true)]
		public decimal? TtBnTutuc
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_BN_TUTUC");
			}
			set
			{
				base.SetColumnValue("TT_BN_TUTUC", value);
			}
		}

		// Token: 0x17001EFE RID: 7934
		// (get) Token: 0x06005930 RID: 22832 RVA: 0x00168C08 File Offset: 0x00166E08
		// (set) Token: 0x06005931 RID: 22833 RVA: 0x00168C25 File Offset: 0x00166E25
		[XmlAttribute("TtBnKhongtutuc")]
		[Bindable(true)]
		public decimal? TtBnKhongtutuc
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_BN_KHONGTUTUC");
			}
			set
			{
				base.SetColumnValue("TT_BN_KHONGTUTUC", value);
			}
		}

		// Token: 0x17001EFF RID: 7935
		// (get) Token: 0x06005932 RID: 22834 RVA: 0x00168C3C File Offset: 0x00166E3C
		// (set) Token: 0x06005933 RID: 22835 RVA: 0x00168C59 File Offset: 0x00166E59
		[XmlAttribute("TtBnKhongPhuthu")]
		[Bindable(true)]
		public decimal? TtBnKhongPhuthu
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_BN_KHONG_PHUTHU");
			}
			set
			{
				base.SetColumnValue("TT_BN_KHONG_PHUTHU", value);
			}
		}

		// Token: 0x17001F00 RID: 7936
		// (get) Token: 0x06005934 RID: 22836 RVA: 0x00168C70 File Offset: 0x00166E70
		// (set) Token: 0x06005935 RID: 22837 RVA: 0x00168C8D File Offset: 0x00166E8D
		[XmlAttribute("TtBhyt")]
		[Bindable(true)]
		public decimal? TtBhyt
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_BHYT");
			}
			set
			{
				base.SetColumnValue("TT_BHYT", value);
			}
		}

		// Token: 0x17001F01 RID: 7937
		// (get) Token: 0x06005936 RID: 22838 RVA: 0x00168CA4 File Offset: 0x00166EA4
		// (set) Token: 0x06005937 RID: 22839 RVA: 0x00168CC1 File Offset: 0x00166EC1
		[XmlAttribute("TtKhongPhuthu")]
		[Bindable(true)]
		public decimal? TtKhongPhuthu
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_KHONG_PHUTHU");
			}
			set
			{
				base.SetColumnValue("TT_KHONG_PHUTHU", value);
			}
		}

		// Token: 0x17001F02 RID: 7938
		// (get) Token: 0x06005938 RID: 22840 RVA: 0x00168CD8 File Offset: 0x00166ED8
		// (set) Token: 0x06005939 RID: 22841 RVA: 0x00168CF5 File Offset: 0x00166EF5
		[XmlAttribute("TtPhuthu")]
		[Bindable(true)]
		public decimal? TtPhuthu
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_PHUTHU");
			}
			set
			{
				base.SetColumnValue("TT_PHUTHU", value);
			}
		}

		// Token: 0x17001F03 RID: 7939
		// (get) Token: 0x0600593A RID: 22842 RVA: 0x00168D0C File Offset: 0x00166F0C
		// (set) Token: 0x0600593B RID: 22843 RVA: 0x00168D29 File Offset: 0x00166F29
		[XmlAttribute("TtPhuthuTutuc")]
		[Bindable(true)]
		public decimal? TtPhuthuTutuc
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_PHUTHU_TUTUC");
			}
			set
			{
				base.SetColumnValue("TT_PHUTHU_TUTUC", value);
			}
		}

		// Token: 0x17001F04 RID: 7940
		// (get) Token: 0x0600593C RID: 22844 RVA: 0x00168D40 File Offset: 0x00166F40
		// (set) Token: 0x0600593D RID: 22845 RVA: 0x00168D5D File Offset: 0x00166F5D
		[XmlAttribute("MaThanhtoan")]
		[Bindable(true)]
		public string MaThanhtoan
		{
			get
			{
				return this.GetColumnValue<string>("ma_thanhtoan");
			}
			set
			{
				base.SetColumnValue("ma_thanhtoan", value);
			}
		}

		// Token: 0x17001F05 RID: 7941
		// (get) Token: 0x0600593E RID: 22846 RVA: 0x00168D70 File Offset: 0x00166F70
		// (set) Token: 0x0600593F RID: 22847 RVA: 0x00168D8D File Offset: 0x00166F8D
		[Bindable(true)]
		[XmlAttribute("TyleTt")]
		public decimal? TyleTt
		{
			get
			{
				return this.GetColumnValue<decimal?>("tyle_tt");
			}
			set
			{
				base.SetColumnValue("tyle_tt", value);
			}
		}

		// Token: 0x17001F06 RID: 7942
		// (get) Token: 0x06005940 RID: 22848 RVA: 0x00168DA4 File Offset: 0x00166FA4
		// (set) Token: 0x06005941 RID: 22849 RVA: 0x00168DC1 File Offset: 0x00166FC1
		[XmlAttribute("KieuThanhtoan")]
		[Bindable(true)]
		public byte KieuThanhtoan
		{
			get
			{
				return this.GetColumnValue<byte>("kieu_thanhtoan");
			}
			set
			{
				base.SetColumnValue("kieu_thanhtoan", value);
			}
		}

		// Token: 0x17001F07 RID: 7943
		// (get) Token: 0x06005942 RID: 22850 RVA: 0x00168DD8 File Offset: 0x00166FD8
		// (set) Token: 0x06005943 RID: 22851 RVA: 0x00168DF5 File Offset: 0x00166FF5
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
		public DateTime NgayThanhtoan
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_thanhtoan");
			}
			set
			{
				base.SetColumnValue("ngay_thanhtoan", value);
			}
		}

		// Token: 0x17001F08 RID: 7944
		// (get) Token: 0x06005944 RID: 22852 RVA: 0x00168E0C File Offset: 0x0016700C
		// (set) Token: 0x06005945 RID: 22853 RVA: 0x00168E29 File Offset: 0x00167029
		[XmlAttribute("IdNhanvienThanhtoan")]
		[Bindable(true)]
		public int IdNhanvienThanhtoan
		{
			get
			{
				return this.GetColumnValue<int>("id_nhanvien_thanhtoan");
			}
			set
			{
				base.SetColumnValue("id_nhanvien_thanhtoan", value);
			}
		}

		// Token: 0x17001F09 RID: 7945
		// (get) Token: 0x06005946 RID: 22854 RVA: 0x00168E40 File Offset: 0x00167040
		// (set) Token: 0x06005947 RID: 22855 RVA: 0x00168E5D File Offset: 0x0016705D
		[Bindable(true)]
		[XmlAttribute("NgayChot")]
		public DateTime? NgayChot
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_chot");
			}
			set
			{
				base.SetColumnValue("ngay_chot", value);
			}
		}

		// Token: 0x17001F0A RID: 7946
		// (get) Token: 0x06005948 RID: 22856 RVA: 0x00168E74 File Offset: 0x00167074
		// (set) Token: 0x06005949 RID: 22857 RVA: 0x00168E91 File Offset: 0x00167091
		[XmlAttribute("TongtienChietkhau")]
		[Bindable(true)]
		public decimal TongtienChietkhau
		{
			get
			{
				return this.GetColumnValue<decimal>("tongtien_chietkhau");
			}
			set
			{
				base.SetColumnValue("tongtien_chietkhau", value);
			}
		}

		// Token: 0x17001F0B RID: 7947
		// (get) Token: 0x0600594A RID: 22858 RVA: 0x00168EA8 File Offset: 0x001670A8
		// (set) Token: 0x0600594B RID: 22859 RVA: 0x00168EC5 File Offset: 0x001670C5
		[XmlAttribute("TongtienChietkhauChitiet")]
		[Bindable(true)]
		public decimal TongtienChietkhauChitiet
		{
			get
			{
				return this.GetColumnValue<decimal>("tongtien_chietkhau_chitiet");
			}
			set
			{
				base.SetColumnValue("tongtien_chietkhau_chitiet", value);
			}
		}

		// Token: 0x17001F0C RID: 7948
		// (get) Token: 0x0600594C RID: 22860 RVA: 0x00168EDC File Offset: 0x001670DC
		// (set) Token: 0x0600594D RID: 22861 RVA: 0x00168EF9 File Offset: 0x001670F9
		[Bindable(true)]
		[XmlAttribute("TongtienChietkhauHoadon")]
		public decimal TongtienChietkhauHoadon
		{
			get
			{
				return this.GetColumnValue<decimal>("tongtien_chietkhau_hoadon");
			}
			set
			{
				base.SetColumnValue("tongtien_chietkhau_hoadon", value);
			}
		}

		// Token: 0x17001F0D RID: 7949
		// (get) Token: 0x0600594E RID: 22862 RVA: 0x00168F10 File Offset: 0x00167110
		// (set) Token: 0x0600594F RID: 22863 RVA: 0x00168F2D File Offset: 0x0016712D
		[Bindable(true)]
		[XmlAttribute("NguoiThanhtoan")]
		public string NguoiThanhtoan
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_thanhtoan");
			}
			set
			{
				base.SetColumnValue("nguoi_thanhtoan", value);
			}
		}

		// Token: 0x17001F0E RID: 7950
		// (get) Token: 0x06005950 RID: 22864 RVA: 0x00168F40 File Offset: 0x00167140
		// (set) Token: 0x06005951 RID: 22865 RVA: 0x00168F5D File Offset: 0x0016715D
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long? IdBenhnhan
		{
			get
			{
				return this.GetColumnValue<long?>("id_benhnhan");
			}
			set
			{
				base.SetColumnValue("id_benhnhan", value);
			}
		}

		// Token: 0x17001F0F RID: 7951
		// (get) Token: 0x06005952 RID: 22866 RVA: 0x00168F74 File Offset: 0x00167174
		// (set) Token: 0x06005953 RID: 22867 RVA: 0x00168F91 File Offset: 0x00167191
		[Bindable(true)]
		[XmlAttribute("TenBenhnhan")]
		public string TenBenhnhan
		{
			get
			{
				return this.GetColumnValue<string>("ten_benhnhan");
			}
			set
			{
				base.SetColumnValue("ten_benhnhan", value);
			}
		}

		// Token: 0x17001F10 RID: 7952
		// (get) Token: 0x06005954 RID: 22868 RVA: 0x00168FA4 File Offset: 0x001671A4
		// (set) Token: 0x06005955 RID: 22869 RVA: 0x00168FC1 File Offset: 0x001671C1
		[XmlAttribute("MaTinhThanhpho")]
		[Bindable(true)]
		public string MaTinhThanhpho
		{
			get
			{
				return this.GetColumnValue<string>("ma_tinh_thanhpho");
			}
			set
			{
				base.SetColumnValue("ma_tinh_thanhpho", value);
			}
		}

		// Token: 0x17001F11 RID: 7953
		// (get) Token: 0x06005956 RID: 22870 RVA: 0x00168FD4 File Offset: 0x001671D4
		// (set) Token: 0x06005957 RID: 22871 RVA: 0x00168FF1 File Offset: 0x001671F1
		[Bindable(true)]
		[XmlAttribute("MaQuanhuyen")]
		public string MaQuanhuyen
		{
			get
			{
				return this.GetColumnValue<string>("ma_quanhuyen");
			}
			set
			{
				base.SetColumnValue("ma_quanhuyen", value);
			}
		}

		// Token: 0x17001F12 RID: 7954
		// (get) Token: 0x06005958 RID: 22872 RVA: 0x00169004 File Offset: 0x00167204
		// (set) Token: 0x06005959 RID: 22873 RVA: 0x00169021 File Offset: 0x00167221
		[XmlAttribute("NgaySinh")]
		[Bindable(true)]
		public DateTime? NgaySinh
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_sinh");
			}
			set
			{
				base.SetColumnValue("ngay_sinh", value);
			}
		}

		// Token: 0x17001F13 RID: 7955
		// (get) Token: 0x0600595A RID: 22874 RVA: 0x00169038 File Offset: 0x00167238
		// (set) Token: 0x0600595B RID: 22875 RVA: 0x00169055 File Offset: 0x00167255
		[Bindable(true)]
		[XmlAttribute("NamSinh")]
		public short? NamSinh
		{
			get
			{
				return this.GetColumnValue<short?>("nam_sinh");
			}
			set
			{
				base.SetColumnValue("nam_sinh", value);
			}
		}

		// Token: 0x17001F14 RID: 7956
		// (get) Token: 0x0600595C RID: 22876 RVA: 0x0016906C File Offset: 0x0016726C
		// (set) Token: 0x0600595D RID: 22877 RVA: 0x00169089 File Offset: 0x00167289
		[Bindable(true)]
		[XmlAttribute("Tuoi")]
		public int? Tuoi
		{
			get
			{
				return this.GetColumnValue<int?>("Tuoi");
			}
			set
			{
				base.SetColumnValue("Tuoi", value);
			}
		}

		// Token: 0x17001F15 RID: 7957
		// (get) Token: 0x0600595E RID: 22878 RVA: 0x001690A0 File Offset: 0x001672A0
		// (set) Token: 0x0600595F RID: 22879 RVA: 0x001690BD File Offset: 0x001672BD
		[XmlAttribute("GioiTinh")]
		[Bindable(true)]
		public string GioiTinh
		{
			get
			{
				return this.GetColumnValue<string>("gioi_tinh");
			}
			set
			{
				base.SetColumnValue("gioi_tinh", value);
			}
		}

		// Token: 0x17001F16 RID: 7958
		// (get) Token: 0x06005960 RID: 22880 RVA: 0x001690D0 File Offset: 0x001672D0
		// (set) Token: 0x06005961 RID: 22881 RVA: 0x001690ED File Offset: 0x001672ED
		[XmlAttribute("IdGioitinh")]
		[Bindable(true)]
		public byte? IdGioitinh
		{
			get
			{
				return this.GetColumnValue<byte?>("id_gioitinh");
			}
			set
			{
				base.SetColumnValue("id_gioitinh", value);
			}
		}

		// Token: 0x17001F17 RID: 7959
		// (get) Token: 0x06005962 RID: 22882 RVA: 0x00169104 File Offset: 0x00167304
		// (set) Token: 0x06005963 RID: 22883 RVA: 0x00169121 File Offset: 0x00167321
		[XmlAttribute("NgheNghiep")]
		[Bindable(true)]
		public string NgheNghiep
		{
			get
			{
				return this.GetColumnValue<string>("nghe_nghiep");
			}
			set
			{
				base.SetColumnValue("nghe_nghiep", value);
			}
		}

		// Token: 0x17001F18 RID: 7960
		// (get) Token: 0x06005964 RID: 22884 RVA: 0x00169134 File Offset: 0x00167334
		// (set) Token: 0x06005965 RID: 22885 RVA: 0x00169151 File Offset: 0x00167351
		[XmlAttribute("CoQuan")]
		[Bindable(true)]
		public string CoQuan
		{
			get
			{
				return this.GetColumnValue<string>("co_quan");
			}
			set
			{
				base.SetColumnValue("co_quan", value);
			}
		}

		// Token: 0x17001F19 RID: 7961
		// (get) Token: 0x06005966 RID: 22886 RVA: 0x00169164 File Offset: 0x00167364
		// (set) Token: 0x06005967 RID: 22887 RVA: 0x00169181 File Offset: 0x00167381
		[Bindable(true)]
		[XmlAttribute("MaQuocgia")]
		public short? MaQuocgia
		{
			get
			{
				return this.GetColumnValue<short?>("ma_quocgia");
			}
			set
			{
				base.SetColumnValue("ma_quocgia", value);
			}
		}

		// Token: 0x17001F1A RID: 7962
		// (get) Token: 0x06005968 RID: 22888 RVA: 0x00169198 File Offset: 0x00167398
		// (set) Token: 0x06005969 RID: 22889 RVA: 0x001691B5 File Offset: 0x001673B5
		[XmlAttribute("DienThoai")]
		[Bindable(true)]
		public string DienThoai
		{
			get
			{
				return this.GetColumnValue<string>("dien_thoai");
			}
			set
			{
				base.SetColumnValue("dien_thoai", value);
			}
		}

		// Token: 0x17001F1B RID: 7963
		// (get) Token: 0x0600596A RID: 22890 RVA: 0x001691C8 File Offset: 0x001673C8
		// (set) Token: 0x0600596B RID: 22891 RVA: 0x001691E5 File Offset: 0x001673E5
		[XmlAttribute("Email")]
		[Bindable(true)]
		public string Email
		{
			get
			{
				return this.GetColumnValue<string>("email");
			}
			set
			{
				base.SetColumnValue("email", value);
			}
		}

		// Token: 0x17001F1C RID: 7964
		// (get) Token: 0x0600596C RID: 22892 RVA: 0x001691F8 File Offset: 0x001673F8
		// (set) Token: 0x0600596D RID: 22893 RVA: 0x00169215 File Offset: 0x00167415
		[Bindable(true)]
		[XmlAttribute("NgayTiepdonLandau")]
		public DateTime? NgayTiepdonLandau
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_tiepdon_landau");
			}
			set
			{
				base.SetColumnValue("ngay_tiepdon_landau", value);
			}
		}

		// Token: 0x17001F1D RID: 7965
		// (get) Token: 0x0600596E RID: 22894 RVA: 0x0016922C File Offset: 0x0016742C
		// (set) Token: 0x0600596F RID: 22895 RVA: 0x00169249 File Offset: 0x00167449
		[Bindable(true)]
		[XmlAttribute("NguoiTiepdonLandau")]
		public string NguoiTiepdonLandau
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_tiepdon_landau");
			}
			set
			{
				base.SetColumnValue("nguoi_tiepdon_landau", value);
			}
		}

		// Token: 0x17001F1E RID: 7966
		// (get) Token: 0x06005970 RID: 22896 RVA: 0x0016925C File Offset: 0x0016745C
		// (set) Token: 0x06005971 RID: 22897 RVA: 0x00169279 File Offset: 0x00167479
		[Bindable(true)]
		[XmlAttribute("DanToc")]
		public string DanToc
		{
			get
			{
				return this.GetColumnValue<string>("dan_toc");
			}
			set
			{
				base.SetColumnValue("dan_toc", value);
			}
		}

		// Token: 0x17001F1F RID: 7967
		// (get) Token: 0x06005972 RID: 22898 RVA: 0x0016928C File Offset: 0x0016748C
		// (set) Token: 0x06005973 RID: 22899 RVA: 0x001692A9 File Offset: 0x001674A9
		[XmlAttribute("TonGiao")]
		[Bindable(true)]
		public string TonGiao
		{
			get
			{
				return this.GetColumnValue<string>("ton_giao");
			}
			set
			{
				base.SetColumnValue("ton_giao", value);
			}
		}

		// Token: 0x17001F20 RID: 7968
		// (get) Token: 0x06005974 RID: 22900 RVA: 0x001692BC File Offset: 0x001674BC
		// (set) Token: 0x06005975 RID: 22901 RVA: 0x001692D9 File Offset: 0x001674D9
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_sua");
			}
			set
			{
				base.SetColumnValue("ngay_sua", value);
			}
		}

		// Token: 0x17001F21 RID: 7969
		// (get) Token: 0x06005976 RID: 22902 RVA: 0x001692F0 File Offset: 0x001674F0
		// (set) Token: 0x06005977 RID: 22903 RVA: 0x0016930D File Offset: 0x0016750D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_tao");
			}
			set
			{
				base.SetColumnValue("ngay_tao", value);
			}
		}

		// Token: 0x17001F22 RID: 7970
		// (get) Token: 0x06005978 RID: 22904 RVA: 0x00169324 File Offset: 0x00167524
		// (set) Token: 0x06005979 RID: 22905 RVA: 0x00169341 File Offset: 0x00167541
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_sua");
			}
			set
			{
				base.SetColumnValue("nguoi_sua", value);
			}
		}

		// Token: 0x17001F23 RID: 7971
		// (get) Token: 0x0600597A RID: 22906 RVA: 0x00169354 File Offset: 0x00167554
		// (set) Token: 0x0600597B RID: 22907 RVA: 0x00169371 File Offset: 0x00167571
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_tao");
			}
			set
			{
				base.SetColumnValue("nguoi_tao", value);
			}
		}

		// Token: 0x17001F24 RID: 7972
		// (get) Token: 0x0600597C RID: 22908 RVA: 0x00169384 File Offset: 0x00167584
		// (set) Token: 0x0600597D RID: 22909 RVA: 0x001693A1 File Offset: 0x001675A1
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return this.GetColumnValue<string>("ma_luotkham");
			}
			set
			{
				base.SetColumnValue("ma_luotkham", value);
			}
		}

		// Token: 0x17001F25 RID: 7973
		// (get) Token: 0x0600597E RID: 22910 RVA: 0x001693B4 File Offset: 0x001675B4
		// (set) Token: 0x0600597F RID: 22911 RVA: 0x001693D1 File Offset: 0x001675D1
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short? IdDoituongKcb
		{
			get
			{
				return this.GetColumnValue<short?>("id_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_doituong_kcb", value);
			}
		}

		// Token: 0x17001F26 RID: 7974
		// (get) Token: 0x06005980 RID: 22912 RVA: 0x001693E8 File Offset: 0x001675E8
		// (set) Token: 0x06005981 RID: 22913 RVA: 0x00169405 File Offset: 0x00167605
		[Bindable(true)]
		[XmlAttribute("IdBenhvienDen")]
		public short? IdBenhvienDen
		{
			get
			{
				return this.GetColumnValue<short?>("id_benhvien_den");
			}
			set
			{
				base.SetColumnValue("id_benhvien_den", value);
			}
		}

		// Token: 0x17001F27 RID: 7975
		// (get) Token: 0x06005982 RID: 22914 RVA: 0x0016941C File Offset: 0x0016761C
		// (set) Token: 0x06005983 RID: 22915 RVA: 0x00169439 File Offset: 0x00167639
		[Bindable(true)]
		[XmlAttribute("NguoiLienhe")]
		public string NguoiLienhe
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_lienhe");
			}
			set
			{
				base.SetColumnValue("nguoi_lienhe", value);
			}
		}

		// Token: 0x17001F28 RID: 7976
		// (get) Token: 0x06005984 RID: 22916 RVA: 0x0016944C File Offset: 0x0016764C
		// (set) Token: 0x06005985 RID: 22917 RVA: 0x00169469 File Offset: 0x00167669
		[Bindable(true)]
		[XmlAttribute("DienthoaiLienhe")]
		public string DienthoaiLienhe
		{
			get
			{
				return this.GetColumnValue<string>("dienthoai_lienhe");
			}
			set
			{
				base.SetColumnValue("dienthoai_lienhe", value);
			}
		}

		// Token: 0x17001F29 RID: 7977
		// (get) Token: 0x06005986 RID: 22918 RVA: 0x0016947C File Offset: 0x0016767C
		// (set) Token: 0x06005987 RID: 22919 RVA: 0x00169499 File Offset: 0x00167699
		[XmlAttribute("DiachiLienhe")]
		[Bindable(true)]
		public string DiachiLienhe
		{
			get
			{
				return this.GetColumnValue<string>("diachi_lienhe");
			}
			set
			{
				base.SetColumnValue("diachi_lienhe", value);
			}
		}

		// Token: 0x17001F2A RID: 7978
		// (get) Token: 0x06005988 RID: 22920 RVA: 0x001694AC File Offset: 0x001676AC
		// (set) Token: 0x06005989 RID: 22921 RVA: 0x001694C9 File Offset: 0x001676C9
		[Bindable(true)]
		[XmlAttribute("MatheBhyt")]
		public string MatheBhyt
		{
			get
			{
				return this.GetColumnValue<string>("mathe_bhyt");
			}
			set
			{
				base.SetColumnValue("mathe_bhyt", value);
			}
		}

		// Token: 0x17001F2B RID: 7979
		// (get) Token: 0x0600598A RID: 22922 RVA: 0x001694DC File Offset: 0x001676DC
		// (set) Token: 0x0600598B RID: 22923 RVA: 0x001694F9 File Offset: 0x001676F9
		[XmlAttribute("NgaybatdauBhyt")]
		[Bindable(true)]
		public DateTime? NgaybatdauBhyt
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngaybatdau_bhyt");
			}
			set
			{
				base.SetColumnValue("ngaybatdau_bhyt", value);
			}
		}

		// Token: 0x17001F2C RID: 7980
		// (get) Token: 0x0600598C RID: 22924 RVA: 0x00169510 File Offset: 0x00167710
		// (set) Token: 0x0600598D RID: 22925 RVA: 0x0016952D File Offset: 0x0016772D
		[XmlAttribute("NgayketthucBhyt")]
		[Bindable(true)]
		public DateTime? NgayketthucBhyt
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngayketthuc_bhyt");
			}
			set
			{
				base.SetColumnValue("ngayketthuc_bhyt", value);
			}
		}

		// Token: 0x17001F2D RID: 7981
		// (get) Token: 0x0600598E RID: 22926 RVA: 0x00169544 File Offset: 0x00167744
		// (set) Token: 0x0600598F RID: 22927 RVA: 0x00169561 File Offset: 0x00167761
		[Bindable(true)]
		[XmlAttribute("NoicapBhyt")]
		public string NoicapBhyt
		{
			get
			{
				return this.GetColumnValue<string>("noicap_bhyt");
			}
			set
			{
				base.SetColumnValue("noicap_bhyt", value);
			}
		}

		// Token: 0x17001F2E RID: 7982
		// (get) Token: 0x06005990 RID: 22928 RVA: 0x00169574 File Offset: 0x00167774
		// (set) Token: 0x06005991 RID: 22929 RVA: 0x00169591 File Offset: 0x00167791
		[XmlAttribute("MaNoicapBhyt")]
		[Bindable(true)]
		public string MaNoicapBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_noicap_bhyt");
			}
			set
			{
				base.SetColumnValue("ma_noicap_bhyt", value);
			}
		}

		// Token: 0x17001F2F RID: 7983
		// (get) Token: 0x06005992 RID: 22930 RVA: 0x001695A4 File Offset: 0x001677A4
		// (set) Token: 0x06005993 RID: 22931 RVA: 0x001695C1 File Offset: 0x001677C1
		[Bindable(true)]
		[XmlAttribute("MaDoituongBhyt")]
		public string MaDoituongBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_doituong_bhyt");
			}
			set
			{
				base.SetColumnValue("ma_doituong_bhyt", value);
			}
		}

		// Token: 0x17001F30 RID: 7984
		// (get) Token: 0x06005994 RID: 22932 RVA: 0x001695D4 File Offset: 0x001677D4
		// (set) Token: 0x06005995 RID: 22933 RVA: 0x001695F1 File Offset: 0x001677F1
		[XmlAttribute("MaNhombhyt")]
		[Bindable(true)]
		public string MaNhombhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_nhombhyt");
			}
			set
			{
				base.SetColumnValue("ma_nhombhyt", value);
			}
		}

		// Token: 0x17001F31 RID: 7985
		// (get) Token: 0x06005996 RID: 22934 RVA: 0x00169604 File Offset: 0x00167804
		// (set) Token: 0x06005997 RID: 22935 RVA: 0x00169621 File Offset: 0x00167821
		[XmlAttribute("MaQuyenloi")]
		[Bindable(true)]
		public int? MaQuyenloi
		{
			get
			{
				return this.GetColumnValue<int?>("ma_quyenloi");
			}
			set
			{
				base.SetColumnValue("ma_quyenloi", value);
			}
		}

		// Token: 0x17001F32 RID: 7986
		// (get) Token: 0x06005998 RID: 22936 RVA: 0x00169638 File Offset: 0x00167838
		// (set) Token: 0x06005999 RID: 22937 RVA: 0x00169655 File Offset: 0x00167855
		[XmlAttribute("NoiDongtrusoKcbbd")]
		[Bindable(true)]
		public string NoiDongtrusoKcbbd
		{
			get
			{
				return this.GetColumnValue<string>("noi_dongtruso_kcbbd");
			}
			set
			{
				base.SetColumnValue("noi_dongtruso_kcbbd", value);
			}
		}

		// Token: 0x17001F33 RID: 7987
		// (get) Token: 0x0600599A RID: 22938 RVA: 0x00169668 File Offset: 0x00167868
		// (set) Token: 0x0600599B RID: 22939 RVA: 0x00169685 File Offset: 0x00167885
		[Bindable(true)]
		[XmlAttribute("MaKcbbd")]
		public string MaKcbbd
		{
			get
			{
				return this.GetColumnValue<string>("ma_kcbbd");
			}
			set
			{
				base.SetColumnValue("ma_kcbbd", value);
			}
		}

		// Token: 0x17001F34 RID: 7988
		// (get) Token: 0x0600599C RID: 22940 RVA: 0x00169698 File Offset: 0x00167898
		// (set) Token: 0x0600599D RID: 22941 RVA: 0x001696B5 File Offset: 0x001678B5
		[XmlAttribute("TenKcbbd")]
		[Bindable(true)]
		public string TenKcbbd
		{
			get
			{
				return this.GetColumnValue<string>("ten_kcbbd");
			}
			set
			{
				base.SetColumnValue("ten_kcbbd", value);
			}
		}

		// Token: 0x17001F35 RID: 7989
		// (get) Token: 0x0600599E RID: 22942 RVA: 0x001696C8 File Offset: 0x001678C8
		// (set) Token: 0x0600599F RID: 22943 RVA: 0x001696E5 File Offset: 0x001678E5
		[Bindable(true)]
		[XmlAttribute("NgayTiepdon")]
		public DateTime? NgayTiepdon
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_tiepdon");
			}
			set
			{
				base.SetColumnValue("ngay_tiepdon", value);
			}
		}

		// Token: 0x17001F36 RID: 7990
		// (get) Token: 0x060059A0 RID: 22944 RVA: 0x001696FC File Offset: 0x001678FC
		// (set) Token: 0x060059A1 RID: 22945 RVA: 0x00169719 File Offset: 0x00167919
		[XmlAttribute("SngayTiepdon")]
		[Bindable(true)]
		public DateTime? SngayTiepdon
		{
			get
			{
				return this.GetColumnValue<DateTime?>("sngay_tiepdon");
			}
			set
			{
				base.SetColumnValue("sngay_tiepdon", value);
			}
		}

		// Token: 0x17001F37 RID: 7991
		// (get) Token: 0x060059A2 RID: 22946 RVA: 0x00169730 File Offset: 0x00167930
		// (set) Token: 0x060059A3 RID: 22947 RVA: 0x0016974D File Offset: 0x0016794D
		[Bindable(true)]
		[XmlAttribute("NguoiTiepdon")]
		public string NguoiTiepdon
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_tiepdon");
			}
			set
			{
				base.SetColumnValue("nguoi_tiepdon", value);
			}
		}

		// Token: 0x17001F38 RID: 7992
		// (get) Token: 0x060059A4 RID: 22948 RVA: 0x00169760 File Offset: 0x00167960
		// (set) Token: 0x060059A5 RID: 22949 RVA: 0x0016977D File Offset: 0x0016797D
		[Bindable(true)]
		[XmlAttribute("TrangthaiNoitru")]
		public byte? TrangthaiNoitru
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_noitru");
			}
			set
			{
				base.SetColumnValue("trangthai_noitru", value);
			}
		}

		// Token: 0x17001F39 RID: 7993
		// (get) Token: 0x060059A6 RID: 22950 RVA: 0x00169794 File Offset: 0x00167994
		// (set) Token: 0x060059A7 RID: 22951 RVA: 0x001697B1 File Offset: 0x001679B1
		[XmlAttribute("PtramBhyt")]
		[Bindable(true)]
		public decimal? PtramBhyt
		{
			get
			{
				return this.GetColumnValue<decimal?>("ptram_bhyt");
			}
			set
			{
				base.SetColumnValue("ptram_bhyt", value);
			}
		}

		// Token: 0x17001F3A RID: 7994
		// (get) Token: 0x060059A8 RID: 22952 RVA: 0x001697C8 File Offset: 0x001679C8
		// (set) Token: 0x060059A9 RID: 22953 RVA: 0x001697E5 File Offset: 0x001679E5
		[XmlAttribute("Locked")]
		[Bindable(true)]
		public byte? Locked
		{
			get
			{
				return this.GetColumnValue<byte?>("Locked");
			}
			set
			{
				base.SetColumnValue("Locked", value);
			}
		}

		// Token: 0x17001F3B RID: 7995
		// (get) Token: 0x060059AA RID: 22954 RVA: 0x001697FC File Offset: 0x001679FC
		// (set) Token: 0x060059AB RID: 22955 RVA: 0x00169819 File Offset: 0x00167A19
		[XmlAttribute("Cmt")]
		[Bindable(true)]
		public string Cmt
		{
			get
			{
				return this.GetColumnValue<string>("CMT");
			}
			set
			{
				base.SetColumnValue("CMT", value);
			}
		}

		// Token: 0x17001F3C RID: 7996
		// (get) Token: 0x060059AC RID: 22956 RVA: 0x0016982C File Offset: 0x00167A2C
		// (set) Token: 0x060059AD RID: 22957 RVA: 0x00169849 File Offset: 0x00167A49
		[XmlAttribute("LuongCoban")]
		[Bindable(true)]
		public decimal? LuongCoban
		{
			get
			{
				return this.GetColumnValue<decimal?>("luong_coban");
			}
			set
			{
				base.SetColumnValue("luong_coban", value);
			}
		}

		// Token: 0x17001F3D RID: 7997
		// (get) Token: 0x060059AE RID: 22958 RVA: 0x00169860 File Offset: 0x00167A60
		// (set) Token: 0x060059AF RID: 22959 RVA: 0x0016987D File Offset: 0x00167A7D
		[Bindable(true)]
		[XmlAttribute("TrangthaiCapcuu")]
		public int? TrangthaiCapcuu
		{
			get
			{
				return this.GetColumnValue<int?>("trangthai_capcuu");
			}
			set
			{
				base.SetColumnValue("trangthai_capcuu", value);
			}
		}

		// Token: 0x17001F3E RID: 7998
		// (get) Token: 0x060059B0 RID: 22960 RVA: 0x00169894 File Offset: 0x00167A94
		// (set) Token: 0x060059B1 RID: 22961 RVA: 0x001698B1 File Offset: 0x00167AB1
		[XmlAttribute("TrieuChung")]
		[Bindable(true)]
		public string TrieuChung
		{
			get
			{
				return this.GetColumnValue<string>("trieu_chung");
			}
			set
			{
				base.SetColumnValue("trieu_chung", value);
			}
		}

		// Token: 0x17001F3F RID: 7999
		// (get) Token: 0x060059B2 RID: 22962 RVA: 0x001698C4 File Offset: 0x00167AC4
		// (set) Token: 0x060059B3 RID: 22963 RVA: 0x001698E1 File Offset: 0x00167AE1
		[XmlAttribute("DungTuyen")]
		[Bindable(true)]
		public byte? DungTuyen
		{
			get
			{
				return this.GetColumnValue<byte?>("dung_tuyen");
			}
			set
			{
				base.SetColumnValue("dung_tuyen", value);
			}
		}

		// Token: 0x17001F40 RID: 8000
		// (get) Token: 0x060059B4 RID: 22964 RVA: 0x001698F8 File Offset: 0x00167AF8
		// (set) Token: 0x060059B5 RID: 22965 RVA: 0x00169915 File Offset: 0x00167B15
		[Bindable(true)]
		[XmlAttribute("ChanDoan")]
		public string ChanDoan
		{
			get
			{
				return this.GetColumnValue<string>("chan_doan");
			}
			set
			{
				base.SetColumnValue("chan_doan", value);
			}
		}

		// Token: 0x17001F41 RID: 8001
		// (get) Token: 0x060059B6 RID: 22966 RVA: 0x00169928 File Offset: 0x00167B28
		// (set) Token: 0x060059B7 RID: 22967 RVA: 0x00169945 File Offset: 0x00167B45
		[Bindable(true)]
		[XmlAttribute("KetLuan")]
		public string KetLuan
		{
			get
			{
				return this.GetColumnValue<string>("ket_luan");
			}
			set
			{
				base.SetColumnValue("ket_luan", value);
			}
		}

		// Token: 0x17001F42 RID: 8002
		// (get) Token: 0x060059B8 RID: 22968 RVA: 0x00169958 File Offset: 0x00167B58
		// (set) Token: 0x060059B9 RID: 22969 RVA: 0x00169975 File Offset: 0x00167B75
		[XmlAttribute("HuongDieutri")]
		[Bindable(true)]
		public string HuongDieutri
		{
			get
			{
				return this.GetColumnValue<string>("huong_dieutri");
			}
			set
			{
				base.SetColumnValue("huong_dieutri", value);
			}
		}

		// Token: 0x17001F43 RID: 8003
		// (get) Token: 0x060059BA RID: 22970 RVA: 0x00169988 File Offset: 0x00167B88
		// (set) Token: 0x060059BB RID: 22971 RVA: 0x001699A5 File Offset: 0x00167BA5
		[XmlAttribute("MabenhChinh")]
		[Bindable(true)]
		public string MabenhChinh
		{
			get
			{
				return this.GetColumnValue<string>("mabenh_chinh");
			}
			set
			{
				base.SetColumnValue("mabenh_chinh", value);
			}
		}

		// Token: 0x17001F44 RID: 8004
		// (get) Token: 0x060059BC RID: 22972 RVA: 0x001699B8 File Offset: 0x00167BB8
		// (set) Token: 0x060059BD RID: 22973 RVA: 0x001699D5 File Offset: 0x00167BD5
		[XmlAttribute("MabenhPhu")]
		[Bindable(true)]
		public string MabenhPhu
		{
			get
			{
				return this.GetColumnValue<string>("mabenh_phu");
			}
			set
			{
				base.SetColumnValue("mabenh_phu", value);
			}
		}

		// Token: 0x17001F45 RID: 8005
		// (get) Token: 0x060059BE RID: 22974 RVA: 0x001699E8 File Offset: 0x00167BE8
		// (set) Token: 0x060059BF RID: 22975 RVA: 0x00169A05 File Offset: 0x00167C05
		[XmlAttribute("HienthiBaocao")]
		[Bindable(true)]
		public byte? HienthiBaocao
		{
			get
			{
				return this.GetColumnValue<byte?>("hienthi_baocao");
			}
			set
			{
				base.SetColumnValue("hienthi_baocao", value);
			}
		}

		// Token: 0x17001F46 RID: 8006
		// (get) Token: 0x060059C0 RID: 22976 RVA: 0x00169A1C File Offset: 0x00167C1C
		// (set) Token: 0x060059C1 RID: 22977 RVA: 0x00169A39 File Offset: 0x00167C39
		[XmlAttribute("SoBenhAn")]
		[Bindable(true)]
		public string SoBenhAn
		{
			get
			{
				return this.GetColumnValue<string>("so_benh_an");
			}
			set
			{
				base.SetColumnValue("so_benh_an", value);
			}
		}

		// Token: 0x17001F47 RID: 8007
		// (get) Token: 0x060059C2 RID: 22978 RVA: 0x00169A4C File Offset: 0x00167C4C
		// (set) Token: 0x060059C3 RID: 22979 RVA: 0x00169A69 File Offset: 0x00167C69
		[XmlAttribute("SongayDieutri")]
		[Bindable(true)]
		public int? SongayDieutri
		{
			get
			{
				return this.GetColumnValue<int?>("songay_dieutri");
			}
			set
			{
				base.SetColumnValue("songay_dieutri", value);
			}
		}

		// Token: 0x17001F48 RID: 8008
		// (get) Token: 0x060059C4 RID: 22980 RVA: 0x00169A80 File Offset: 0x00167C80
		// (set) Token: 0x060059C5 RID: 22981 RVA: 0x00169A9D File Offset: 0x00167C9D
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ma_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ma_doituong_kcb", value);
			}
		}

		// Token: 0x17001F49 RID: 8009
		// (get) Token: 0x060059C6 RID: 22982 RVA: 0x00169AB0 File Offset: 0x00167CB0
		// (set) Token: 0x060059C7 RID: 22983 RVA: 0x00169ACD File Offset: 0x00167CCD
		[Bindable(true)]
		[XmlAttribute("IdKhoatiepnhan")]
		public short? IdKhoatiepnhan
		{
			get
			{
				return this.GetColumnValue<short?>("id_khoatiepnhan");
			}
			set
			{
				base.SetColumnValue("id_khoatiepnhan", value);
			}
		}

		// Token: 0x17001F4A RID: 8010
		// (get) Token: 0x060059C8 RID: 22984 RVA: 0x00169AE4 File Offset: 0x00167CE4
		// (set) Token: 0x060059C9 RID: 22985 RVA: 0x00169B01 File Offset: 0x00167D01
		[XmlAttribute("SolanKham")]
		[Bindable(true)]
		public short? SolanKham
		{
			get
			{
				return this.GetColumnValue<short?>("solan_kham");
			}
			set
			{
				base.SetColumnValue("solan_kham", value);
			}
		}

		// Token: 0x17001F4B RID: 8011
		// (get) Token: 0x060059CA RID: 22986 RVA: 0x00169B18 File Offset: 0x00167D18
		// (set) Token: 0x060059CB RID: 22987 RVA: 0x00169B35 File Offset: 0x00167D35
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte? Noitru
		{
			get
			{
				return this.GetColumnValue<byte?>("noitru");
			}
			set
			{
				base.SetColumnValue("noitru", value);
			}
		}

		// Token: 0x17001F4C RID: 8012
		// (get) Token: 0x060059CC RID: 22988 RVA: 0x00169B4C File Offset: 0x00167D4C
		// (set) Token: 0x060059CD RID: 22989 RVA: 0x00169B69 File Offset: 0x00167D69
		[XmlAttribute("MaKhoaThuchien")]
		[Bindable(true)]
		public string MaKhoaThuchien
		{
			get
			{
				return this.GetColumnValue<string>("ma_khoa_thuchien");
			}
			set
			{
				base.SetColumnValue("ma_khoa_thuchien", value);
			}
		}

		// Token: 0x17001F4D RID: 8013
		// (get) Token: 0x060059CE RID: 22990 RVA: 0x00169B7C File Offset: 0x00167D7C
		// (set) Token: 0x060059CF RID: 22991 RVA: 0x00169B99 File Offset: 0x00167D99
		[Bindable(true)]
		[XmlAttribute("ChandoanKemtheo")]
		public string ChandoanKemtheo
		{
			get
			{
				return this.GetColumnValue<string>("chandoan_kemtheo");
			}
			set
			{
				base.SetColumnValue("chandoan_kemtheo", value);
			}
		}

		// Token: 0x17001F4E RID: 8014
		// (get) Token: 0x060059D0 RID: 22992 RVA: 0x00169BAC File Offset: 0x00167DAC
		// (set) Token: 0x060059D1 RID: 22993 RVA: 0x00169BC9 File Offset: 0x00167DC9
		[XmlAttribute("NguoiKetthuc")]
		[Bindable(true)]
		public string NguoiKetthuc
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_ketthuc");
			}
			set
			{
				base.SetColumnValue("nguoi_ketthuc", value);
			}
		}

		// Token: 0x17001F4F RID: 8015
		// (get) Token: 0x060059D2 RID: 22994 RVA: 0x00169BDC File Offset: 0x00167DDC
		// (set) Token: 0x060059D3 RID: 22995 RVA: 0x00169BF9 File Offset: 0x00167DF9
		[Bindable(true)]
		[XmlAttribute("NgayKetthuc")]
		public DateTime? NgayKetthuc
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_ketthuc");
			}
			set
			{
				base.SetColumnValue("ngay_ketthuc", value);
			}
		}

		// Token: 0x17001F50 RID: 8016
		// (get) Token: 0x060059D4 RID: 22996 RVA: 0x00169C10 File Offset: 0x00167E10
		// (set) Token: 0x060059D5 RID: 22997 RVA: 0x00169C2D File Offset: 0x00167E2D
		[Bindable(true)]
		[XmlAttribute("LydoKetthuc")]
		public string LydoKetthuc
		{
			get
			{
				return this.GetColumnValue<string>("Lydo_ketthuc");
			}
			set
			{
				base.SetColumnValue("Lydo_ketthuc", value);
			}
		}

		// Token: 0x17001F51 RID: 8017
		// (get) Token: 0x060059D6 RID: 22998 RVA: 0x00169C40 File Offset: 0x00167E40
		// (set) Token: 0x060059D7 RID: 22999 RVA: 0x00169C5D File Offset: 0x00167E5D
		[XmlAttribute("TrangthaiNgoaitru")]
		[Bindable(true)]
		public byte? TrangthaiNgoaitru
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_ngoaitru");
			}
			set
			{
				base.SetColumnValue("trangthai_ngoaitru", value);
			}
		}

		// Token: 0x17001F52 RID: 8018
		// (get) Token: 0x060059D8 RID: 23000 RVA: 0x00169C74 File Offset: 0x00167E74
		// (set) Token: 0x060059D9 RID: 23001 RVA: 0x00169C91 File Offset: 0x00167E91
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return this.GetColumnValue<string>("dia_chi");
			}
			set
			{
				base.SetColumnValue("dia_chi", value);
			}
		}

		// Token: 0x17001F53 RID: 8019
		// (get) Token: 0x060059DA RID: 23002 RVA: 0x00169CA4 File Offset: 0x00167EA4
		// (set) Token: 0x060059DB RID: 23003 RVA: 0x00169CC1 File Offset: 0x00167EC1
		[XmlAttribute("DiachiBhyt")]
		[Bindable(true)]
		public string DiachiBhyt
		{
			get
			{
				return this.GetColumnValue<string>("diachi_bhyt");
			}
			set
			{
				base.SetColumnValue("diachi_bhyt", value);
			}
		}

		// Token: 0x17001F54 RID: 8020
		// (get) Token: 0x060059DC RID: 23004 RVA: 0x00169CD4 File Offset: 0x00167ED4
		// (set) Token: 0x060059DD RID: 23005 RVA: 0x00169CF1 File Offset: 0x00167EF1
		[XmlAttribute("NgaytaoLuotkham")]
		[Bindable(true)]
		public DateTime? NgaytaoLuotkham
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngaytao_luotkham");
			}
			set
			{
				base.SetColumnValue("ngaytao_luotkham", value);
			}
		}

		// Token: 0x17001F55 RID: 8021
		// (get) Token: 0x060059DE RID: 23006 RVA: 0x00169D08 File Offset: 0x00167F08
		// (set) Token: 0x060059DF RID: 23007 RVA: 0x00169D25 File Offset: 0x00167F25
		[Bindable(true)]
		[XmlAttribute("NguoitaoLuotkham")]
		public string NguoitaoLuotkham
		{
			get
			{
				return this.GetColumnValue<string>("nguoitao_luotkham");
			}
			set
			{
				base.SetColumnValue("nguoitao_luotkham", value);
			}
		}

		// Token: 0x17001F56 RID: 8022
		// (get) Token: 0x060059E0 RID: 23008 RVA: 0x00169D38 File Offset: 0x00167F38
		// (set) Token: 0x060059E1 RID: 23009 RVA: 0x00169D55 File Offset: 0x00167F55
		[Bindable(true)]
		[XmlAttribute("NgaysuaLuotkham")]
		public DateTime? NgaysuaLuotkham
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngaysua_luotkham");
			}
			set
			{
				base.SetColumnValue("ngaysua_luotkham", value);
			}
		}

		// Token: 0x17001F57 RID: 8023
		// (get) Token: 0x060059E2 RID: 23010 RVA: 0x00169D6C File Offset: 0x00167F6C
		// (set) Token: 0x060059E3 RID: 23011 RVA: 0x00169D89 File Offset: 0x00167F89
		[XmlAttribute("NguoisuaLuotkham")]
		[Bindable(true)]
		public string NguoisuaLuotkham
		{
			get
			{
				return this.GetColumnValue<string>("nguoisua_luotkham");
			}
			set
			{
				base.SetColumnValue("nguoisua_luotkham", value);
			}
		}

		// Token: 0x17001F58 RID: 8024
		// (get) Token: 0x060059E4 RID: 23012 RVA: 0x00169D9C File Offset: 0x00167F9C
		// (set) Token: 0x060059E5 RID: 23013 RVA: 0x00169DB9 File Offset: 0x00167FB9
		[XmlAttribute("TenDoituongKcb")]
		[Bindable(true)]
		public string TenDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ten_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ten_doituong_kcb", value);
			}
		}

		// Token: 0x17001F59 RID: 8025
		// (get) Token: 0x060059E6 RID: 23014 RVA: 0x00169DCC File Offset: 0x00167FCC
		// (set) Token: 0x060059E7 RID: 23015 RVA: 0x00169DE9 File Offset: 0x00167FE9
		[XmlAttribute("IdThanhtoanhuy")]
		[Bindable(true)]
		public long? IdThanhtoanhuy
		{
			get
			{
				return this.GetColumnValue<long?>("id_thanhtoanhuy");
			}
			set
			{
				base.SetColumnValue("id_thanhtoanhuy", value);
			}
		}

		// Token: 0x17001F5A RID: 8026
		// (get) Token: 0x060059E8 RID: 23016 RVA: 0x00169E00 File Offset: 0x00168000
		// (set) Token: 0x060059E9 RID: 23017 RVA: 0x00169E1D File Offset: 0x0016801D
		[Bindable(true)]
		[XmlAttribute("MaLydoHuy")]
		public string MaLydoHuy
		{
			get
			{
				return this.GetColumnValue<string>("ma_lydo_huy");
			}
			set
			{
				base.SetColumnValue("ma_lydo_huy", value);
			}
		}

		// Token: 0x17001F5B RID: 8027
		// (get) Token: 0x060059EA RID: 23018 RVA: 0x00169E30 File Offset: 0x00168030
		// (set) Token: 0x060059EB RID: 23019 RVA: 0x00169E4D File Offset: 0x0016804D
		[XmlAttribute("TenLydoHuy")]
		[Bindable(true)]
		public string TenLydoHuy
		{
			get
			{
				return this.GetColumnValue<string>("ten_lydo_huy");
			}
			set
			{
				base.SetColumnValue("ten_lydo_huy", value);
			}
		}

		// Token: 0x17001F5C RID: 8028
		// (get) Token: 0x060059EC RID: 23020 RVA: 0x00169E60 File Offset: 0x00168060
		// (set) Token: 0x060059ED RID: 23021 RVA: 0x00169E7D File Offset: 0x0016807D
		[Bindable(true)]
		[XmlAttribute("TenNoichuyenden")]
		public string TenNoichuyenden
		{
			get
			{
				return this.GetColumnValue<string>("ten_noichuyenden");
			}
			set
			{
				base.SetColumnValue("ten_noichuyenden", value);
			}
		}

		// Token: 0x17001F5D RID: 8029
		// (get) Token: 0x060059EE RID: 23022 RVA: 0x00169E90 File Offset: 0x00168090
		// (set) Token: 0x060059EF RID: 23023 RVA: 0x00169EAD File Offset: 0x001680AD
		[XmlAttribute("TenNoichuyendi")]
		[Bindable(true)]
		public string TenNoichuyendi
		{
			get
			{
				return this.GetColumnValue<string>("ten_noichuyendi");
			}
			set
			{
				base.SetColumnValue("ten_noichuyendi", value);
			}
		}

		// Token: 0x17001F5E RID: 8030
		// (get) Token: 0x060059F0 RID: 23024 RVA: 0x00169EC0 File Offset: 0x001680C0
		// (set) Token: 0x060059F1 RID: 23025 RVA: 0x00169EDD File Offset: 0x001680DD
		[Bindable(true)]
		[XmlAttribute("MadtuongSinhsong")]
		public string MadtuongSinhsong
		{
			get
			{
				return this.GetColumnValue<string>("madtuong_sinhsong");
			}
			set
			{
				base.SetColumnValue("madtuong_sinhsong", value);
			}
		}

		// Token: 0x17001F5F RID: 8031
		// (get) Token: 0x060059F2 RID: 23026 RVA: 0x00169EF0 File Offset: 0x001680F0
		// (set) Token: 0x060059F3 RID: 23027 RVA: 0x00169F0D File Offset: 0x0016810D
		[XmlAttribute("NgayDu5nam")]
		[Bindable(true)]
		public DateTime? NgayDu5nam
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_du5nam");
			}
			set
			{
				base.SetColumnValue("ngay_du5nam", value);
			}
		}

		// Token: 0x17001F60 RID: 8032
		// (get) Token: 0x060059F4 RID: 23028 RVA: 0x00169F24 File Offset: 0x00168124
		// (set) Token: 0x060059F5 RID: 23029 RVA: 0x00169F41 File Offset: 0x00168141
		[Bindable(true)]
		[XmlAttribute("GiayBhyt")]
		public byte? GiayBhyt
		{
			get
			{
				return this.GetColumnValue<byte?>("giay_bhyt");
			}
			set
			{
				base.SetColumnValue("giay_bhyt", value);
			}
		}

		// Token: 0x060059F6 RID: 23030 RVA: 0x00169F58 File Offset: 0x00168158
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x060059F7 RID: 23031 RVA: 0x00169F74 File Offset: 0x00168174
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002C8 RID: 712
		public struct Columns
		{
			// Token: 0x040011D8 RID: 4568
			public static string IdChitiet = "id_chitiet";

			// Token: 0x040011D9 RID: 4569
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040011DA RID: 4570
			public static string SoLuong = "so_luong";

			// Token: 0x040011DB RID: 4571
			public static string DonGia = "don_gia";

			// Token: 0x040011DC RID: 4572
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x040011DD RID: 4573
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x040011DE RID: 4574
			public static string PhuThu = "phu_thu";

			// Token: 0x040011DF RID: 4575
			public static string TuTuc = "tu_tuc";

			// Token: 0x040011E0 RID: 4576
			public static string IdPhieu = "id_phieu";

			// Token: 0x040011E1 RID: 4577
			public static string IdPhieuChitiet = "id_phieu_chitiet";

			// Token: 0x040011E2 RID: 4578
			public static string IdDichvu = "id_dichvu";

			// Token: 0x040011E3 RID: 4579
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x040011E4 RID: 4580
			public static string MaChitietdichvu = "ma_chitietdichvu";

			// Token: 0x040011E5 RID: 4581
			public static string MaChitietdichvuBhyt = "ma_chitietdichvu_bhyt";

			// Token: 0x040011E6 RID: 4582
			public static string TenChitietdichvu = "ten_chitietdichvu";

			// Token: 0x040011E7 RID: 4583
			public static string TenChitietdichvuBhyt = "ten_chitietdichvu_bhyt";

			// Token: 0x040011E8 RID: 4584
			public static string TenDichvu = "ten_dichvu";

			// Token: 0x040011E9 RID: 4585
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x040011EA RID: 4586
			public static string DonviTinh = "donvi_tinh";

			// Token: 0x040011EB RID: 4587
			public static string SttIn = "stt_in";

			// Token: 0x040011EC RID: 4588
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x040011ED RID: 4589
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x040011EE RID: 4590
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x040011EF RID: 4591
			public static string IdLoaithanhtoan = "id_loaithanhtoan";

			// Token: 0x040011F0 RID: 4592
			public static string TenLoaithanhtoan = "ten_loaithanhtoan";

			// Token: 0x040011F1 RID: 4593
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x040011F2 RID: 4594
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x040011F3 RID: 4595
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x040011F4 RID: 4596
			public static string NguoiHuy = "nguoi_huy";

			// Token: 0x040011F5 RID: 4597
			public static string MatheBhytLichsu = "mathe_bhyt_lichsu";

			// Token: 0x040011F6 RID: 4598
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x040011F7 RID: 4599
			public static string NgayHuy = "ngay_huy";

			// Token: 0x040011F8 RID: 4600
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x040011F9 RID: 4601
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x040011FA RID: 4602
			public static string TrangthaiChuyen = "trangthai_chuyen";

			// Token: 0x040011FB RID: 4603
			public static string NoiTru = "noi_tru";

			// Token: 0x040011FC RID: 4604
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x040011FD RID: 4605
			public static string TinhChiphi = "tinh_chiphi";

			// Token: 0x040011FE RID: 4606
			public static string IdLoaidichvu = "id_loaidichvu";

			// Token: 0x040011FF RID: 4607
			public static string TenLoaidichvu = "ten_loaidichvu";

			// Token: 0x04001200 RID: 4608
			public static string MaDichvu = "ma_dichvu";

			// Token: 0x04001201 RID: 4609
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x04001202 RID: 4610
			public static string SttHthiDichvu = "stt_hthi_dichvu";

			// Token: 0x04001203 RID: 4611
			public static string SttHthiChitiet = "stt_hthi_chitiet";

			// Token: 0x04001204 RID: 4612
			public static string NhomBaocaoDichvu = "nhom_baocao_dichvu";

			// Token: 0x04001205 RID: 4613
			public static string NhomBaocaoChitiet = "nhom_baocao_chitiet";

			// Token: 0x04001206 RID: 4614
			public static string Tt = "TT";

			// Token: 0x04001207 RID: 4615
			public static string TtBn = "TT_BN";

			// Token: 0x04001208 RID: 4616
			public static string TtBnTutuc = "TT_BN_TUTUC";

			// Token: 0x04001209 RID: 4617
			public static string TtBnKhongtutuc = "TT_BN_KHONGTUTUC";

			// Token: 0x0400120A RID: 4618
			public static string TtBnKhongPhuthu = "TT_BN_KHONG_PHUTHU";

			// Token: 0x0400120B RID: 4619
			public static string TtBhyt = "TT_BHYT";

			// Token: 0x0400120C RID: 4620
			public static string TtKhongPhuthu = "TT_KHONG_PHUTHU";

			// Token: 0x0400120D RID: 4621
			public static string TtPhuthu = "TT_PHUTHU";

			// Token: 0x0400120E RID: 4622
			public static string TtPhuthuTutuc = "TT_PHUTHU_TUTUC";

			// Token: 0x0400120F RID: 4623
			public static string MaThanhtoan = "ma_thanhtoan";

			// Token: 0x04001210 RID: 4624
			public static string TyleTt = "tyle_tt";

			// Token: 0x04001211 RID: 4625
			public static string KieuThanhtoan = "kieu_thanhtoan";

			// Token: 0x04001212 RID: 4626
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04001213 RID: 4627
			public static string IdNhanvienThanhtoan = "id_nhanvien_thanhtoan";

			// Token: 0x04001214 RID: 4628
			public static string NgayChot = "ngay_chot";

			// Token: 0x04001215 RID: 4629
			public static string TongtienChietkhau = "tongtien_chietkhau";

			// Token: 0x04001216 RID: 4630
			public static string TongtienChietkhauChitiet = "tongtien_chietkhau_chitiet";

			// Token: 0x04001217 RID: 4631
			public static string TongtienChietkhauHoadon = "tongtien_chietkhau_hoadon";

			// Token: 0x04001218 RID: 4632
			public static string NguoiThanhtoan = "nguoi_thanhtoan";

			// Token: 0x04001219 RID: 4633
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400121A RID: 4634
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x0400121B RID: 4635
			public static string MaTinhThanhpho = "ma_tinh_thanhpho";

			// Token: 0x0400121C RID: 4636
			public static string MaQuanhuyen = "ma_quanhuyen";

			// Token: 0x0400121D RID: 4637
			public static string NgaySinh = "ngay_sinh";

			// Token: 0x0400121E RID: 4638
			public static string NamSinh = "nam_sinh";

			// Token: 0x0400121F RID: 4639
			public static string Tuoi = "Tuoi";

			// Token: 0x04001220 RID: 4640
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x04001221 RID: 4641
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x04001222 RID: 4642
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x04001223 RID: 4643
			public static string CoQuan = "co_quan";

			// Token: 0x04001224 RID: 4644
			public static string MaQuocgia = "ma_quocgia";

			// Token: 0x04001225 RID: 4645
			public static string DienThoai = "dien_thoai";

			// Token: 0x04001226 RID: 4646
			public static string Email = "email";

			// Token: 0x04001227 RID: 4647
			public static string NgayTiepdonLandau = "ngay_tiepdon_landau";

			// Token: 0x04001228 RID: 4648
			public static string NguoiTiepdonLandau = "nguoi_tiepdon_landau";

			// Token: 0x04001229 RID: 4649
			public static string DanToc = "dan_toc";

			// Token: 0x0400122A RID: 4650
			public static string TonGiao = "ton_giao";

			// Token: 0x0400122B RID: 4651
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400122C RID: 4652
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400122D RID: 4653
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400122E RID: 4654
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400122F RID: 4655
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04001230 RID: 4656
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04001231 RID: 4657
			public static string IdBenhvienDen = "id_benhvien_den";

			// Token: 0x04001232 RID: 4658
			public static string NguoiLienhe = "nguoi_lienhe";

			// Token: 0x04001233 RID: 4659
			public static string DienthoaiLienhe = "dienthoai_lienhe";

			// Token: 0x04001234 RID: 4660
			public static string DiachiLienhe = "diachi_lienhe";

			// Token: 0x04001235 RID: 4661
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04001236 RID: 4662
			public static string NgaybatdauBhyt = "ngaybatdau_bhyt";

			// Token: 0x04001237 RID: 4663
			public static string NgayketthucBhyt = "ngayketthuc_bhyt";

			// Token: 0x04001238 RID: 4664
			public static string NoicapBhyt = "noicap_bhyt";

			// Token: 0x04001239 RID: 4665
			public static string MaNoicapBhyt = "ma_noicap_bhyt";

			// Token: 0x0400123A RID: 4666
			public static string MaDoituongBhyt = "ma_doituong_bhyt";

			// Token: 0x0400123B RID: 4667
			public static string MaNhombhyt = "ma_nhombhyt";

			// Token: 0x0400123C RID: 4668
			public static string MaQuyenloi = "ma_quyenloi";

			// Token: 0x0400123D RID: 4669
			public static string NoiDongtrusoKcbbd = "noi_dongtruso_kcbbd";

			// Token: 0x0400123E RID: 4670
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x0400123F RID: 4671
			public static string TenKcbbd = "ten_kcbbd";

			// Token: 0x04001240 RID: 4672
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x04001241 RID: 4673
			public static string SngayTiepdon = "sngay_tiepdon";

			// Token: 0x04001242 RID: 4674
			public static string NguoiTiepdon = "nguoi_tiepdon";

			// Token: 0x04001243 RID: 4675
			public static string TrangthaiNoitru = "trangthai_noitru";

			// Token: 0x04001244 RID: 4676
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04001245 RID: 4677
			public static string Locked = "Locked";

			// Token: 0x04001246 RID: 4678
			public static string Cmt = "CMT";

			// Token: 0x04001247 RID: 4679
			public static string LuongCoban = "luong_coban";

			// Token: 0x04001248 RID: 4680
			public static string TrangthaiCapcuu = "trangthai_capcuu";

			// Token: 0x04001249 RID: 4681
			public static string TrieuChung = "trieu_chung";

			// Token: 0x0400124A RID: 4682
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x0400124B RID: 4683
			public static string ChanDoan = "chan_doan";

			// Token: 0x0400124C RID: 4684
			public static string KetLuan = "ket_luan";

			// Token: 0x0400124D RID: 4685
			public static string HuongDieutri = "huong_dieutri";

			// Token: 0x0400124E RID: 4686
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x0400124F RID: 4687
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x04001250 RID: 4688
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x04001251 RID: 4689
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x04001252 RID: 4690
			public static string SongayDieutri = "songay_dieutri";

			// Token: 0x04001253 RID: 4691
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04001254 RID: 4692
			public static string IdKhoatiepnhan = "id_khoatiepnhan";

			// Token: 0x04001255 RID: 4693
			public static string SolanKham = "solan_kham";

			// Token: 0x04001256 RID: 4694
			public static string Noitru = "noitru";

			// Token: 0x04001257 RID: 4695
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04001258 RID: 4696
			public static string ChandoanKemtheo = "chandoan_kemtheo";

			// Token: 0x04001259 RID: 4697
			public static string NguoiKetthuc = "nguoi_ketthuc";

			// Token: 0x0400125A RID: 4698
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x0400125B RID: 4699
			public static string LydoKetthuc = "Lydo_ketthuc";

			// Token: 0x0400125C RID: 4700
			public static string TrangthaiNgoaitru = "trangthai_ngoaitru";

			// Token: 0x0400125D RID: 4701
			public static string DiaChi = "dia_chi";

			// Token: 0x0400125E RID: 4702
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x0400125F RID: 4703
			public static string NgaytaoLuotkham = "ngaytao_luotkham";

			// Token: 0x04001260 RID: 4704
			public static string NguoitaoLuotkham = "nguoitao_luotkham";

			// Token: 0x04001261 RID: 4705
			public static string NgaysuaLuotkham = "ngaysua_luotkham";

			// Token: 0x04001262 RID: 4706
			public static string NguoisuaLuotkham = "nguoisua_luotkham";

			// Token: 0x04001263 RID: 4707
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04001264 RID: 4708
			public static string IdThanhtoanhuy = "id_thanhtoanhuy";

			// Token: 0x04001265 RID: 4709
			public static string MaLydoHuy = "ma_lydo_huy";

			// Token: 0x04001266 RID: 4710
			public static string TenLydoHuy = "ten_lydo_huy";

			// Token: 0x04001267 RID: 4711
			public static string TenNoichuyenden = "ten_noichuyenden";

			// Token: 0x04001268 RID: 4712
			public static string TenNoichuyendi = "ten_noichuyendi";

			// Token: 0x04001269 RID: 4713
			public static string MadtuongSinhsong = "madtuong_sinhsong";

			// Token: 0x0400126A RID: 4714
			public static string NgayDu5nam = "ngay_du5nam";

			// Token: 0x0400126B RID: 4715
			public static string GiayBhyt = "giay_bhyt";
		}
	}
}
