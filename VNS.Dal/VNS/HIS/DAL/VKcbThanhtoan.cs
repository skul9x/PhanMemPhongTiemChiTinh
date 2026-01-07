using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200022F RID: 559
	[Serializable]
	public class VKcbThanhtoan : ReadOnlyRecord<VKcbThanhtoan>, IReadOnlyRecord
	{
		// Token: 0x0600433A RID: 17210 RVA: 0x001087BC File Offset: 0x001069BC
		protected static void SetSQLProps()
		{
			VKcbThanhtoan.GetTableSchema();
		}

		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x0600433B RID: 17211 RVA: 0x001087C8 File Offset: 0x001069C8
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

		// Token: 0x0600433C RID: 17212 RVA: 0x001087F8 File Offset: 0x001069F8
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
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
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
				tableColumn16.MaxLength = 300;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ten_dichvu";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 100;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ten_bhyt";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 100;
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
				tableColumn40.MaxLength = 255;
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
				tableColumn57.ColumnName = "kieu_thanhtoan";
				tableColumn57.DataType = DbType.Byte;
				tableColumn57.MaxLength = 0;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = false;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "ngay_thanhtoan";
				tableColumn58.DataType = DbType.DateTime;
				tableColumn58.MaxLength = 0;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = false;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "id_nhanvien_thanhtoan";
				tableColumn59.DataType = DbType.Int32;
				tableColumn59.MaxLength = 0;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = false;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "ngay_chot";
				tableColumn60.DataType = DbType.DateTime;
				tableColumn60.MaxLength = 0;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "tongtien_chietkhau";
				tableColumn61.DataType = DbType.Decimal;
				tableColumn61.MaxLength = 0;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = false;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "tongtien_chietkhau_chitiet";
				tableColumn62.DataType = DbType.Decimal;
				tableColumn62.MaxLength = 0;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = false;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "tongtien_chietkhau_hoadon";
				tableColumn63.DataType = DbType.Decimal;
				tableColumn63.MaxLength = 0;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = false;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "nguoi_thanhtoan";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 50;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = false;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "id_benhnhan";
				tableColumn65.DataType = DbType.Int64;
				tableColumn65.MaxLength = 0;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = true;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "ten_benhnhan";
				tableColumn66.DataType = DbType.String;
				tableColumn66.MaxLength = 100;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "ma_tinh_thanhpho";
				tableColumn67.DataType = DbType.AnsiString;
				tableColumn67.MaxLength = 50;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "ma_quanhuyen";
				tableColumn68.DataType = DbType.AnsiString;
				tableColumn68.MaxLength = 50;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "ngay_sinh";
				tableColumn69.DataType = DbType.DateTime;
				tableColumn69.MaxLength = 0;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "nam_sinh";
				tableColumn70.DataType = DbType.Int16;
				tableColumn70.MaxLength = 0;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "Tuoi";
				tableColumn71.DataType = DbType.Int32;
				tableColumn71.MaxLength = 0;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = true;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "gioi_tinh";
				tableColumn72.DataType = DbType.String;
				tableColumn72.MaxLength = 5;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = true;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "id_gioitinh";
				tableColumn73.DataType = DbType.Byte;
				tableColumn73.MaxLength = 0;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "nghe_nghiep";
				tableColumn74.DataType = DbType.String;
				tableColumn74.MaxLength = 100;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "co_quan";
				tableColumn75.DataType = DbType.String;
				tableColumn75.MaxLength = 100;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "ma_quocgia";
				tableColumn76.DataType = DbType.Int16;
				tableColumn76.MaxLength = 0;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "dien_thoai";
				tableColumn77.DataType = DbType.String;
				tableColumn77.MaxLength = 50;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = true;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "email";
				tableColumn78.DataType = DbType.String;
				tableColumn78.MaxLength = 50;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = true;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "ngay_tiepdon_landau";
				tableColumn79.DataType = DbType.DateTime;
				tableColumn79.MaxLength = 0;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "nguoi_tiepdon_landau";
				tableColumn80.DataType = DbType.AnsiString;
				tableColumn80.MaxLength = 50;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = true;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "dan_toc";
				tableColumn81.DataType = DbType.String;
				tableColumn81.MaxLength = 50;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "ton_giao";
				tableColumn82.DataType = DbType.String;
				tableColumn82.MaxLength = 50;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "ngay_sua";
				tableColumn83.DataType = DbType.DateTime;
				tableColumn83.MaxLength = 0;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = true;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "ngay_tao";
				tableColumn84.DataType = DbType.DateTime;
				tableColumn84.MaxLength = 0;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = true;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "nguoi_sua";
				tableColumn85.DataType = DbType.String;
				tableColumn85.MaxLength = 50;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = true;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "nguoi_tao";
				tableColumn86.DataType = DbType.String;
				tableColumn86.MaxLength = 50;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = true;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "ma_luotkham";
				tableColumn87.DataType = DbType.String;
				tableColumn87.MaxLength = 10;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = true;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "id_doituong_kcb";
				tableColumn88.DataType = DbType.Int16;
				tableColumn88.MaxLength = 0;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = true;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				table.Columns.Add(tableColumn88);
				TableSchema.TableColumn tableColumn89 = new TableSchema.TableColumn(table);
				tableColumn89.ColumnName = "id_benhvien_den";
				tableColumn89.DataType = DbType.Int16;
				tableColumn89.MaxLength = 0;
				tableColumn89.AutoIncrement = false;
				tableColumn89.IsNullable = true;
				tableColumn89.IsPrimaryKey = false;
				tableColumn89.IsForeignKey = false;
				tableColumn89.IsReadOnly = false;
				table.Columns.Add(tableColumn89);
				TableSchema.TableColumn tableColumn90 = new TableSchema.TableColumn(table);
				tableColumn90.ColumnName = "nguoi_lienhe";
				tableColumn90.DataType = DbType.String;
				tableColumn90.MaxLength = 100;
				tableColumn90.AutoIncrement = false;
				tableColumn90.IsNullable = true;
				tableColumn90.IsPrimaryKey = false;
				tableColumn90.IsForeignKey = false;
				tableColumn90.IsReadOnly = false;
				table.Columns.Add(tableColumn90);
				TableSchema.TableColumn tableColumn91 = new TableSchema.TableColumn(table);
				tableColumn91.ColumnName = "dienthoai_lienhe";
				tableColumn91.DataType = DbType.AnsiString;
				tableColumn91.MaxLength = 20;
				tableColumn91.AutoIncrement = false;
				tableColumn91.IsNullable = true;
				tableColumn91.IsPrimaryKey = false;
				tableColumn91.IsForeignKey = false;
				tableColumn91.IsReadOnly = false;
				table.Columns.Add(tableColumn91);
				TableSchema.TableColumn tableColumn92 = new TableSchema.TableColumn(table);
				tableColumn92.ColumnName = "diachi_lienhe";
				tableColumn92.DataType = DbType.String;
				tableColumn92.MaxLength = 255;
				tableColumn92.AutoIncrement = false;
				tableColumn92.IsNullable = true;
				tableColumn92.IsPrimaryKey = false;
				tableColumn92.IsForeignKey = false;
				tableColumn92.IsReadOnly = false;
				table.Columns.Add(tableColumn92);
				TableSchema.TableColumn tableColumn93 = new TableSchema.TableColumn(table);
				tableColumn93.ColumnName = "mathe_bhyt";
				tableColumn93.DataType = DbType.String;
				tableColumn93.MaxLength = 30;
				tableColumn93.AutoIncrement = false;
				tableColumn93.IsNullable = true;
				tableColumn93.IsPrimaryKey = false;
				tableColumn93.IsForeignKey = false;
				tableColumn93.IsReadOnly = false;
				table.Columns.Add(tableColumn93);
				TableSchema.TableColumn tableColumn94 = new TableSchema.TableColumn(table);
				tableColumn94.ColumnName = "ngaybatdau_bhyt";
				tableColumn94.DataType = DbType.DateTime;
				tableColumn94.MaxLength = 0;
				tableColumn94.AutoIncrement = false;
				tableColumn94.IsNullable = true;
				tableColumn94.IsPrimaryKey = false;
				tableColumn94.IsForeignKey = false;
				tableColumn94.IsReadOnly = false;
				table.Columns.Add(tableColumn94);
				TableSchema.TableColumn tableColumn95 = new TableSchema.TableColumn(table);
				tableColumn95.ColumnName = "ngayketthuc_bhyt";
				tableColumn95.DataType = DbType.DateTime;
				tableColumn95.MaxLength = 0;
				tableColumn95.AutoIncrement = false;
				tableColumn95.IsNullable = true;
				tableColumn95.IsPrimaryKey = false;
				tableColumn95.IsForeignKey = false;
				tableColumn95.IsReadOnly = false;
				table.Columns.Add(tableColumn95);
				TableSchema.TableColumn tableColumn96 = new TableSchema.TableColumn(table);
				tableColumn96.ColumnName = "noicap_bhyt";
				tableColumn96.DataType = DbType.String;
				tableColumn96.MaxLength = 100;
				tableColumn96.AutoIncrement = false;
				tableColumn96.IsNullable = true;
				tableColumn96.IsPrimaryKey = false;
				tableColumn96.IsForeignKey = false;
				tableColumn96.IsReadOnly = false;
				table.Columns.Add(tableColumn96);
				TableSchema.TableColumn tableColumn97 = new TableSchema.TableColumn(table);
				tableColumn97.ColumnName = "ma_noicap_bhyt";
				tableColumn97.DataType = DbType.AnsiString;
				tableColumn97.MaxLength = 20;
				tableColumn97.AutoIncrement = false;
				tableColumn97.IsNullable = true;
				tableColumn97.IsPrimaryKey = false;
				tableColumn97.IsForeignKey = false;
				tableColumn97.IsReadOnly = false;
				table.Columns.Add(tableColumn97);
				TableSchema.TableColumn tableColumn98 = new TableSchema.TableColumn(table);
				tableColumn98.ColumnName = "ma_doituong_bhyt";
				tableColumn98.DataType = DbType.AnsiString;
				tableColumn98.MaxLength = 20;
				tableColumn98.AutoIncrement = false;
				tableColumn98.IsNullable = true;
				tableColumn98.IsPrimaryKey = false;
				tableColumn98.IsForeignKey = false;
				tableColumn98.IsReadOnly = false;
				table.Columns.Add(tableColumn98);
				TableSchema.TableColumn tableColumn99 = new TableSchema.TableColumn(table);
				tableColumn99.ColumnName = "ma_nhombhyt";
				tableColumn99.DataType = DbType.String;
				tableColumn99.MaxLength = 20;
				tableColumn99.AutoIncrement = false;
				tableColumn99.IsNullable = true;
				tableColumn99.IsPrimaryKey = false;
				tableColumn99.IsForeignKey = false;
				tableColumn99.IsReadOnly = false;
				table.Columns.Add(tableColumn99);
				TableSchema.TableColumn tableColumn100 = new TableSchema.TableColumn(table);
				tableColumn100.ColumnName = "ma_quyenloi";
				tableColumn100.DataType = DbType.Int32;
				tableColumn100.MaxLength = 0;
				tableColumn100.AutoIncrement = false;
				tableColumn100.IsNullable = true;
				tableColumn100.IsPrimaryKey = false;
				tableColumn100.IsForeignKey = false;
				tableColumn100.IsReadOnly = false;
				table.Columns.Add(tableColumn100);
				TableSchema.TableColumn tableColumn101 = new TableSchema.TableColumn(table);
				tableColumn101.ColumnName = "noi_dongtruso_kcbbd";
				tableColumn101.DataType = DbType.String;
				tableColumn101.MaxLength = 5;
				tableColumn101.AutoIncrement = false;
				tableColumn101.IsNullable = true;
				tableColumn101.IsPrimaryKey = false;
				tableColumn101.IsForeignKey = false;
				tableColumn101.IsReadOnly = false;
				table.Columns.Add(tableColumn101);
				TableSchema.TableColumn tableColumn102 = new TableSchema.TableColumn(table);
				tableColumn102.ColumnName = "ma_kcbbd";
				tableColumn102.DataType = DbType.AnsiString;
				tableColumn102.MaxLength = 5;
				tableColumn102.AutoIncrement = false;
				tableColumn102.IsNullable = true;
				tableColumn102.IsPrimaryKey = false;
				tableColumn102.IsForeignKey = false;
				tableColumn102.IsReadOnly = false;
				table.Columns.Add(tableColumn102);
				TableSchema.TableColumn tableColumn103 = new TableSchema.TableColumn(table);
				tableColumn103.ColumnName = "ten_kcbbd";
				tableColumn103.DataType = DbType.String;
				tableColumn103.MaxLength = 100;
				tableColumn103.AutoIncrement = false;
				tableColumn103.IsNullable = true;
				tableColumn103.IsPrimaryKey = false;
				tableColumn103.IsForeignKey = false;
				tableColumn103.IsReadOnly = false;
				table.Columns.Add(tableColumn103);
				TableSchema.TableColumn tableColumn104 = new TableSchema.TableColumn(table);
				tableColumn104.ColumnName = "ngay_tiepdon";
				tableColumn104.DataType = DbType.DateTime;
				tableColumn104.MaxLength = 0;
				tableColumn104.AutoIncrement = false;
				tableColumn104.IsNullable = true;
				tableColumn104.IsPrimaryKey = false;
				tableColumn104.IsForeignKey = false;
				tableColumn104.IsReadOnly = false;
				table.Columns.Add(tableColumn104);
				TableSchema.TableColumn tableColumn105 = new TableSchema.TableColumn(table);
				tableColumn105.ColumnName = "sngay_tiepdon";
				tableColumn105.DataType = DbType.DateTime;
				tableColumn105.MaxLength = 0;
				tableColumn105.AutoIncrement = false;
				tableColumn105.IsNullable = true;
				tableColumn105.IsPrimaryKey = false;
				tableColumn105.IsForeignKey = false;
				tableColumn105.IsReadOnly = false;
				table.Columns.Add(tableColumn105);
				TableSchema.TableColumn tableColumn106 = new TableSchema.TableColumn(table);
				tableColumn106.ColumnName = "nguoi_tiepdon";
				tableColumn106.DataType = DbType.AnsiString;
				tableColumn106.MaxLength = 50;
				tableColumn106.AutoIncrement = false;
				tableColumn106.IsNullable = true;
				tableColumn106.IsPrimaryKey = false;
				tableColumn106.IsForeignKey = false;
				tableColumn106.IsReadOnly = false;
				table.Columns.Add(tableColumn106);
				TableSchema.TableColumn tableColumn107 = new TableSchema.TableColumn(table);
				tableColumn107.ColumnName = "trangthai_noitru";
				tableColumn107.DataType = DbType.Byte;
				tableColumn107.MaxLength = 0;
				tableColumn107.AutoIncrement = false;
				tableColumn107.IsNullable = true;
				tableColumn107.IsPrimaryKey = false;
				tableColumn107.IsForeignKey = false;
				tableColumn107.IsReadOnly = false;
				table.Columns.Add(tableColumn107);
				TableSchema.TableColumn tableColumn108 = new TableSchema.TableColumn(table);
				tableColumn108.ColumnName = "ptram_bhyt";
				tableColumn108.DataType = DbType.Decimal;
				tableColumn108.MaxLength = 0;
				tableColumn108.AutoIncrement = false;
				tableColumn108.IsNullable = true;
				tableColumn108.IsPrimaryKey = false;
				tableColumn108.IsForeignKey = false;
				tableColumn108.IsReadOnly = false;
				table.Columns.Add(tableColumn108);
				TableSchema.TableColumn tableColumn109 = new TableSchema.TableColumn(table);
				tableColumn109.ColumnName = "Locked";
				tableColumn109.DataType = DbType.Byte;
				tableColumn109.MaxLength = 0;
				tableColumn109.AutoIncrement = false;
				tableColumn109.IsNullable = true;
				tableColumn109.IsPrimaryKey = false;
				tableColumn109.IsForeignKey = false;
				tableColumn109.IsReadOnly = false;
				table.Columns.Add(tableColumn109);
				TableSchema.TableColumn tableColumn110 = new TableSchema.TableColumn(table);
				tableColumn110.ColumnName = "CMT";
				tableColumn110.DataType = DbType.String;
				tableColumn110.MaxLength = 30;
				tableColumn110.AutoIncrement = false;
				tableColumn110.IsNullable = true;
				tableColumn110.IsPrimaryKey = false;
				tableColumn110.IsForeignKey = false;
				tableColumn110.IsReadOnly = false;
				table.Columns.Add(tableColumn110);
				TableSchema.TableColumn tableColumn111 = new TableSchema.TableColumn(table);
				tableColumn111.ColumnName = "luong_coban";
				tableColumn111.DataType = DbType.Currency;
				tableColumn111.MaxLength = 0;
				tableColumn111.AutoIncrement = false;
				tableColumn111.IsNullable = true;
				tableColumn111.IsPrimaryKey = false;
				tableColumn111.IsForeignKey = false;
				tableColumn111.IsReadOnly = false;
				table.Columns.Add(tableColumn111);
				TableSchema.TableColumn tableColumn112 = new TableSchema.TableColumn(table);
				tableColumn112.ColumnName = "trangthai_capcuu";
				tableColumn112.DataType = DbType.Int32;
				tableColumn112.MaxLength = 0;
				tableColumn112.AutoIncrement = false;
				tableColumn112.IsNullable = true;
				tableColumn112.IsPrimaryKey = false;
				tableColumn112.IsForeignKey = false;
				tableColumn112.IsReadOnly = false;
				table.Columns.Add(tableColumn112);
				TableSchema.TableColumn tableColumn113 = new TableSchema.TableColumn(table);
				tableColumn113.ColumnName = "trieu_chung";
				tableColumn113.DataType = DbType.String;
				tableColumn113.MaxLength = 255;
				tableColumn113.AutoIncrement = false;
				tableColumn113.IsNullable = true;
				tableColumn113.IsPrimaryKey = false;
				tableColumn113.IsForeignKey = false;
				tableColumn113.IsReadOnly = false;
				table.Columns.Add(tableColumn113);
				TableSchema.TableColumn tableColumn114 = new TableSchema.TableColumn(table);
				tableColumn114.ColumnName = "dung_tuyen";
				tableColumn114.DataType = DbType.Byte;
				tableColumn114.MaxLength = 0;
				tableColumn114.AutoIncrement = false;
				tableColumn114.IsNullable = true;
				tableColumn114.IsPrimaryKey = false;
				tableColumn114.IsForeignKey = false;
				tableColumn114.IsReadOnly = false;
				table.Columns.Add(tableColumn114);
				TableSchema.TableColumn tableColumn115 = new TableSchema.TableColumn(table);
				tableColumn115.ColumnName = "chan_doan";
				tableColumn115.DataType = DbType.String;
				tableColumn115.MaxLength = 802;
				tableColumn115.AutoIncrement = false;
				tableColumn115.IsNullable = true;
				tableColumn115.IsPrimaryKey = false;
				tableColumn115.IsForeignKey = false;
				tableColumn115.IsReadOnly = false;
				table.Columns.Add(tableColumn115);
				TableSchema.TableColumn tableColumn116 = new TableSchema.TableColumn(table);
				tableColumn116.ColumnName = "ket_luan";
				tableColumn116.DataType = DbType.String;
				tableColumn116.MaxLength = 500;
				tableColumn116.AutoIncrement = false;
				tableColumn116.IsNullable = true;
				tableColumn116.IsPrimaryKey = false;
				tableColumn116.IsForeignKey = false;
				tableColumn116.IsReadOnly = false;
				table.Columns.Add(tableColumn116);
				TableSchema.TableColumn tableColumn117 = new TableSchema.TableColumn(table);
				tableColumn117.ColumnName = "huong_dieutri";
				tableColumn117.DataType = DbType.String;
				tableColumn117.MaxLength = 500;
				tableColumn117.AutoIncrement = false;
				tableColumn117.IsNullable = true;
				tableColumn117.IsPrimaryKey = false;
				tableColumn117.IsForeignKey = false;
				tableColumn117.IsReadOnly = false;
				table.Columns.Add(tableColumn117);
				TableSchema.TableColumn tableColumn118 = new TableSchema.TableColumn(table);
				tableColumn118.ColumnName = "mabenh_chinh";
				tableColumn118.DataType = DbType.String;
				tableColumn118.MaxLength = 10;
				tableColumn118.AutoIncrement = false;
				tableColumn118.IsNullable = true;
				tableColumn118.IsPrimaryKey = false;
				tableColumn118.IsForeignKey = false;
				tableColumn118.IsReadOnly = false;
				table.Columns.Add(tableColumn118);
				TableSchema.TableColumn tableColumn119 = new TableSchema.TableColumn(table);
				tableColumn119.ColumnName = "mabenh_phu";
				tableColumn119.DataType = DbType.String;
				tableColumn119.MaxLength = 50;
				tableColumn119.AutoIncrement = false;
				tableColumn119.IsNullable = true;
				tableColumn119.IsPrimaryKey = false;
				tableColumn119.IsForeignKey = false;
				tableColumn119.IsReadOnly = false;
				table.Columns.Add(tableColumn119);
				TableSchema.TableColumn tableColumn120 = new TableSchema.TableColumn(table);
				tableColumn120.ColumnName = "hienthi_baocao";
				tableColumn120.DataType = DbType.Byte;
				tableColumn120.MaxLength = 0;
				tableColumn120.AutoIncrement = false;
				tableColumn120.IsNullable = true;
				tableColumn120.IsPrimaryKey = false;
				tableColumn120.IsForeignKey = false;
				tableColumn120.IsReadOnly = false;
				table.Columns.Add(tableColumn120);
				TableSchema.TableColumn tableColumn121 = new TableSchema.TableColumn(table);
				tableColumn121.ColumnName = "so_benh_an";
				tableColumn121.DataType = DbType.String;
				tableColumn121.MaxLength = 50;
				tableColumn121.AutoIncrement = false;
				tableColumn121.IsNullable = true;
				tableColumn121.IsPrimaryKey = false;
				tableColumn121.IsForeignKey = false;
				tableColumn121.IsReadOnly = false;
				table.Columns.Add(tableColumn121);
				TableSchema.TableColumn tableColumn122 = new TableSchema.TableColumn(table);
				tableColumn122.ColumnName = "songay_dieutri";
				tableColumn122.DataType = DbType.Int32;
				tableColumn122.MaxLength = 0;
				tableColumn122.AutoIncrement = false;
				tableColumn122.IsNullable = true;
				tableColumn122.IsPrimaryKey = false;
				tableColumn122.IsForeignKey = false;
				tableColumn122.IsReadOnly = false;
				table.Columns.Add(tableColumn122);
				TableSchema.TableColumn tableColumn123 = new TableSchema.TableColumn(table);
				tableColumn123.ColumnName = "ma_doituong_kcb";
				tableColumn123.DataType = DbType.String;
				tableColumn123.MaxLength = 10;
				tableColumn123.AutoIncrement = false;
				tableColumn123.IsNullable = true;
				tableColumn123.IsPrimaryKey = false;
				tableColumn123.IsForeignKey = false;
				tableColumn123.IsReadOnly = false;
				table.Columns.Add(tableColumn123);
				TableSchema.TableColumn tableColumn124 = new TableSchema.TableColumn(table);
				tableColumn124.ColumnName = "id_khoatiepnhan";
				tableColumn124.DataType = DbType.Int16;
				tableColumn124.MaxLength = 0;
				tableColumn124.AutoIncrement = false;
				tableColumn124.IsNullable = true;
				tableColumn124.IsPrimaryKey = false;
				tableColumn124.IsForeignKey = false;
				tableColumn124.IsReadOnly = false;
				table.Columns.Add(tableColumn124);
				TableSchema.TableColumn tableColumn125 = new TableSchema.TableColumn(table);
				tableColumn125.ColumnName = "solan_kham";
				tableColumn125.DataType = DbType.Int16;
				tableColumn125.MaxLength = 0;
				tableColumn125.AutoIncrement = false;
				tableColumn125.IsNullable = true;
				tableColumn125.IsPrimaryKey = false;
				tableColumn125.IsForeignKey = false;
				tableColumn125.IsReadOnly = false;
				table.Columns.Add(tableColumn125);
				TableSchema.TableColumn tableColumn126 = new TableSchema.TableColumn(table);
				tableColumn126.ColumnName = "noitru";
				tableColumn126.DataType = DbType.Byte;
				tableColumn126.MaxLength = 0;
				tableColumn126.AutoIncrement = false;
				tableColumn126.IsNullable = true;
				tableColumn126.IsPrimaryKey = false;
				tableColumn126.IsForeignKey = false;
				tableColumn126.IsReadOnly = false;
				table.Columns.Add(tableColumn126);
				TableSchema.TableColumn tableColumn127 = new TableSchema.TableColumn(table);
				tableColumn127.ColumnName = "ma_khoa_thuchien";
				tableColumn127.DataType = DbType.String;
				tableColumn127.MaxLength = 10;
				tableColumn127.AutoIncrement = false;
				tableColumn127.IsNullable = true;
				tableColumn127.IsPrimaryKey = false;
				tableColumn127.IsForeignKey = false;
				tableColumn127.IsReadOnly = false;
				table.Columns.Add(tableColumn127);
				TableSchema.TableColumn tableColumn128 = new TableSchema.TableColumn(table);
				tableColumn128.ColumnName = "chandoan_kemtheo";
				tableColumn128.DataType = DbType.String;
				tableColumn128.MaxLength = 255;
				tableColumn128.AutoIncrement = false;
				tableColumn128.IsNullable = true;
				tableColumn128.IsPrimaryKey = false;
				tableColumn128.IsForeignKey = false;
				tableColumn128.IsReadOnly = false;
				table.Columns.Add(tableColumn128);
				TableSchema.TableColumn tableColumn129 = new TableSchema.TableColumn(table);
				tableColumn129.ColumnName = "nguoi_ketthuc";
				tableColumn129.DataType = DbType.String;
				tableColumn129.MaxLength = 30;
				tableColumn129.AutoIncrement = false;
				tableColumn129.IsNullable = true;
				tableColumn129.IsPrimaryKey = false;
				tableColumn129.IsForeignKey = false;
				tableColumn129.IsReadOnly = false;
				table.Columns.Add(tableColumn129);
				TableSchema.TableColumn tableColumn130 = new TableSchema.TableColumn(table);
				tableColumn130.ColumnName = "ngay_ketthuc";
				tableColumn130.DataType = DbType.DateTime;
				tableColumn130.MaxLength = 0;
				tableColumn130.AutoIncrement = false;
				tableColumn130.IsNullable = true;
				tableColumn130.IsPrimaryKey = false;
				tableColumn130.IsForeignKey = false;
				tableColumn130.IsReadOnly = false;
				table.Columns.Add(tableColumn130);
				TableSchema.TableColumn tableColumn131 = new TableSchema.TableColumn(table);
				tableColumn131.ColumnName = "Lydo_ketthuc";
				tableColumn131.DataType = DbType.String;
				tableColumn131.MaxLength = 50;
				tableColumn131.AutoIncrement = false;
				tableColumn131.IsNullable = true;
				tableColumn131.IsPrimaryKey = false;
				tableColumn131.IsForeignKey = false;
				tableColumn131.IsReadOnly = false;
				table.Columns.Add(tableColumn131);
				TableSchema.TableColumn tableColumn132 = new TableSchema.TableColumn(table);
				tableColumn132.ColumnName = "trangthai_ngoaitru";
				tableColumn132.DataType = DbType.Byte;
				tableColumn132.MaxLength = 0;
				tableColumn132.AutoIncrement = false;
				tableColumn132.IsNullable = true;
				tableColumn132.IsPrimaryKey = false;
				tableColumn132.IsForeignKey = false;
				tableColumn132.IsReadOnly = false;
				table.Columns.Add(tableColumn132);
				TableSchema.TableColumn tableColumn133 = new TableSchema.TableColumn(table);
				tableColumn133.ColumnName = "dia_chi";
				tableColumn133.DataType = DbType.String;
				tableColumn133.MaxLength = 255;
				tableColumn133.AutoIncrement = false;
				tableColumn133.IsNullable = true;
				tableColumn133.IsPrimaryKey = false;
				tableColumn133.IsForeignKey = false;
				tableColumn133.IsReadOnly = false;
				table.Columns.Add(tableColumn133);
				TableSchema.TableColumn tableColumn134 = new TableSchema.TableColumn(table);
				tableColumn134.ColumnName = "diachi_bhyt";
				tableColumn134.DataType = DbType.String;
				tableColumn134.MaxLength = 255;
				tableColumn134.AutoIncrement = false;
				tableColumn134.IsNullable = true;
				tableColumn134.IsPrimaryKey = false;
				tableColumn134.IsForeignKey = false;
				tableColumn134.IsReadOnly = false;
				table.Columns.Add(tableColumn134);
				TableSchema.TableColumn tableColumn135 = new TableSchema.TableColumn(table);
				tableColumn135.ColumnName = "ngaytao_luotkham";
				tableColumn135.DataType = DbType.DateTime;
				tableColumn135.MaxLength = 0;
				tableColumn135.AutoIncrement = false;
				tableColumn135.IsNullable = true;
				tableColumn135.IsPrimaryKey = false;
				tableColumn135.IsForeignKey = false;
				tableColumn135.IsReadOnly = false;
				table.Columns.Add(tableColumn135);
				TableSchema.TableColumn tableColumn136 = new TableSchema.TableColumn(table);
				tableColumn136.ColumnName = "nguoitao_luotkham";
				tableColumn136.DataType = DbType.String;
				tableColumn136.MaxLength = 50;
				tableColumn136.AutoIncrement = false;
				tableColumn136.IsNullable = true;
				tableColumn136.IsPrimaryKey = false;
				tableColumn136.IsForeignKey = false;
				tableColumn136.IsReadOnly = false;
				table.Columns.Add(tableColumn136);
				TableSchema.TableColumn tableColumn137 = new TableSchema.TableColumn(table);
				tableColumn137.ColumnName = "ngaysua_luotkham";
				tableColumn137.DataType = DbType.DateTime;
				tableColumn137.MaxLength = 0;
				tableColumn137.AutoIncrement = false;
				tableColumn137.IsNullable = true;
				tableColumn137.IsPrimaryKey = false;
				tableColumn137.IsForeignKey = false;
				tableColumn137.IsReadOnly = false;
				table.Columns.Add(tableColumn137);
				TableSchema.TableColumn tableColumn138 = new TableSchema.TableColumn(table);
				tableColumn138.ColumnName = "nguoisua_luotkham";
				tableColumn138.DataType = DbType.String;
				tableColumn138.MaxLength = 50;
				tableColumn138.AutoIncrement = false;
				tableColumn138.IsNullable = true;
				tableColumn138.IsPrimaryKey = false;
				tableColumn138.IsForeignKey = false;
				tableColumn138.IsReadOnly = false;
				table.Columns.Add(tableColumn138);
				TableSchema.TableColumn tableColumn139 = new TableSchema.TableColumn(table);
				tableColumn139.ColumnName = "ten_doituong_kcb";
				tableColumn139.DataType = DbType.String;
				tableColumn139.MaxLength = 100;
				tableColumn139.AutoIncrement = false;
				tableColumn139.IsNullable = true;
				tableColumn139.IsPrimaryKey = false;
				tableColumn139.IsForeignKey = false;
				tableColumn139.IsReadOnly = false;
				table.Columns.Add(tableColumn139);
				TableSchema.TableColumn tableColumn140 = new TableSchema.TableColumn(table);
				tableColumn140.ColumnName = "id_thanhtoanhuy";
				tableColumn140.DataType = DbType.Int64;
				tableColumn140.MaxLength = 0;
				tableColumn140.AutoIncrement = false;
				tableColumn140.IsNullable = true;
				tableColumn140.IsPrimaryKey = false;
				tableColumn140.IsForeignKey = false;
				tableColumn140.IsReadOnly = false;
				table.Columns.Add(tableColumn140);
				TableSchema.TableColumn tableColumn141 = new TableSchema.TableColumn(table);
				tableColumn141.ColumnName = "ma_lydo_huy";
				tableColumn141.DataType = DbType.String;
				tableColumn141.MaxLength = 20;
				tableColumn141.AutoIncrement = false;
				tableColumn141.IsNullable = true;
				tableColumn141.IsPrimaryKey = false;
				tableColumn141.IsForeignKey = false;
				tableColumn141.IsReadOnly = false;
				table.Columns.Add(tableColumn141);
				TableSchema.TableColumn tableColumn142 = new TableSchema.TableColumn(table);
				tableColumn142.ColumnName = "ten_lydo_huy";
				tableColumn142.DataType = DbType.String;
				tableColumn142.MaxLength = 255;
				tableColumn142.AutoIncrement = false;
				tableColumn142.IsNullable = true;
				tableColumn142.IsPrimaryKey = false;
				tableColumn142.IsForeignKey = false;
				tableColumn142.IsReadOnly = false;
				table.Columns.Add(tableColumn142);
				RecordBase<VKcbThanhtoan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_kcb_thanhtoan", table);
			}
		}

		// Token: 0x0600433D RID: 17213 RVA: 0x0010BF5C File Offset: 0x0010A15C
		public static Query CreateQuery()
		{
			return new Query(VKcbThanhtoan.Schema);
		}

		// Token: 0x0600433E RID: 17214 RVA: 0x0010BF78 File Offset: 0x0010A178
		public VKcbThanhtoan()
		{
			VKcbThanhtoan.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600433F RID: 17215 RVA: 0x0010BF98 File Offset: 0x0010A198
		public VKcbThanhtoan(bool useDatabaseDefaults)
		{
			VKcbThanhtoan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004340 RID: 17216 RVA: 0x0010BFCC File Offset: 0x0010A1CC
		public VKcbThanhtoan(object keyID)
		{
			VKcbThanhtoan.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004341 RID: 17217 RVA: 0x0010BFE5 File Offset: 0x0010A1E5
		public VKcbThanhtoan(string columnName, object columnValue)
		{
			VKcbThanhtoan.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x06004342 RID: 17218 RVA: 0x0010C000 File Offset: 0x0010A200
		// (set) Token: 0x06004343 RID: 17219 RVA: 0x0010C01D File Offset: 0x0010A21D
		[Bindable(true)]
		[XmlAttribute("IdChitiet")]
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

		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x06004344 RID: 17220 RVA: 0x0010C034 File Offset: 0x0010A234
		// (set) Token: 0x06004345 RID: 17221 RVA: 0x0010C051 File Offset: 0x0010A251
		[XmlAttribute("IdThanhtoan")]
		[Bindable(true)]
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

		// Token: 0x170016B5 RID: 5813
		// (get) Token: 0x06004346 RID: 17222 RVA: 0x0010C068 File Offset: 0x0010A268
		// (set) Token: 0x06004347 RID: 17223 RVA: 0x0010C085 File Offset: 0x0010A285
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int SoLuong
		{
			get
			{
				return this.GetColumnValue<int>("so_luong");
			}
			set
			{
				base.SetColumnValue("so_luong", value);
			}
		}

		// Token: 0x170016B6 RID: 5814
		// (get) Token: 0x06004348 RID: 17224 RVA: 0x0010C09C File Offset: 0x0010A29C
		// (set) Token: 0x06004349 RID: 17225 RVA: 0x0010C0B9 File Offset: 0x0010A2B9
		[XmlAttribute("DonGia")]
		[Bindable(true)]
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

		// Token: 0x170016B7 RID: 5815
		// (get) Token: 0x0600434A RID: 17226 RVA: 0x0010C0D0 File Offset: 0x0010A2D0
		// (set) Token: 0x0600434B RID: 17227 RVA: 0x0010C0ED File Offset: 0x0010A2ED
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

		// Token: 0x170016B8 RID: 5816
		// (get) Token: 0x0600434C RID: 17228 RVA: 0x0010C104 File Offset: 0x0010A304
		// (set) Token: 0x0600434D RID: 17229 RVA: 0x0010C121 File Offset: 0x0010A321
		[XmlAttribute("BhytChitra")]
		[Bindable(true)]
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

		// Token: 0x170016B9 RID: 5817
		// (get) Token: 0x0600434E RID: 17230 RVA: 0x0010C138 File Offset: 0x0010A338
		// (set) Token: 0x0600434F RID: 17231 RVA: 0x0010C155 File Offset: 0x0010A355
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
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

		// Token: 0x170016BA RID: 5818
		// (get) Token: 0x06004350 RID: 17232 RVA: 0x0010C16C File Offset: 0x0010A36C
		// (set) Token: 0x06004351 RID: 17233 RVA: 0x0010C189 File Offset: 0x0010A389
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

		// Token: 0x170016BB RID: 5819
		// (get) Token: 0x06004352 RID: 17234 RVA: 0x0010C1A0 File Offset: 0x0010A3A0
		// (set) Token: 0x06004353 RID: 17235 RVA: 0x0010C1BD File Offset: 0x0010A3BD
		[Bindable(true)]
		[XmlAttribute("IdPhieu")]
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

		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x06004354 RID: 17236 RVA: 0x0010C1D4 File Offset: 0x0010A3D4
		// (set) Token: 0x06004355 RID: 17237 RVA: 0x0010C1F1 File Offset: 0x0010A3F1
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

		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x06004356 RID: 17238 RVA: 0x0010C208 File Offset: 0x0010A408
		// (set) Token: 0x06004357 RID: 17239 RVA: 0x0010C225 File Offset: 0x0010A425
		[Bindable(true)]
		[XmlAttribute("IdDichvu")]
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

		// Token: 0x170016BE RID: 5822
		// (get) Token: 0x06004358 RID: 17240 RVA: 0x0010C23C File Offset: 0x0010A43C
		// (set) Token: 0x06004359 RID: 17241 RVA: 0x0010C259 File Offset: 0x0010A459
		[XmlAttribute("IdChitietdichvu")]
		[Bindable(true)]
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

		// Token: 0x170016BF RID: 5823
		// (get) Token: 0x0600435A RID: 17242 RVA: 0x0010C270 File Offset: 0x0010A470
		// (set) Token: 0x0600435B RID: 17243 RVA: 0x0010C28D File Offset: 0x0010A48D
		[Bindable(true)]
		[XmlAttribute("MaChitietdichvu")]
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

		// Token: 0x170016C0 RID: 5824
		// (get) Token: 0x0600435C RID: 17244 RVA: 0x0010C2A0 File Offset: 0x0010A4A0
		// (set) Token: 0x0600435D RID: 17245 RVA: 0x0010C2BD File Offset: 0x0010A4BD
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

		// Token: 0x170016C1 RID: 5825
		// (get) Token: 0x0600435E RID: 17246 RVA: 0x0010C2D0 File Offset: 0x0010A4D0
		// (set) Token: 0x0600435F RID: 17247 RVA: 0x0010C2ED File Offset: 0x0010A4ED
		[XmlAttribute("TenChitietdichvu")]
		[Bindable(true)]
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

		// Token: 0x170016C2 RID: 5826
		// (get) Token: 0x06004360 RID: 17248 RVA: 0x0010C300 File Offset: 0x0010A500
		// (set) Token: 0x06004361 RID: 17249 RVA: 0x0010C31D File Offset: 0x0010A51D
		[Bindable(true)]
		[XmlAttribute("TenChitietdichvuBhyt")]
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

		// Token: 0x170016C3 RID: 5827
		// (get) Token: 0x06004362 RID: 17250 RVA: 0x0010C330 File Offset: 0x0010A530
		// (set) Token: 0x06004363 RID: 17251 RVA: 0x0010C34D File Offset: 0x0010A54D
		[Bindable(true)]
		[XmlAttribute("TenDichvu")]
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

		// Token: 0x170016C4 RID: 5828
		// (get) Token: 0x06004364 RID: 17252 RVA: 0x0010C360 File Offset: 0x0010A560
		// (set) Token: 0x06004365 RID: 17253 RVA: 0x0010C37D File Offset: 0x0010A57D
		[XmlAttribute("TenBhyt")]
		[Bindable(true)]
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

		// Token: 0x170016C5 RID: 5829
		// (get) Token: 0x06004366 RID: 17254 RVA: 0x0010C390 File Offset: 0x0010A590
		// (set) Token: 0x06004367 RID: 17255 RVA: 0x0010C3AD File Offset: 0x0010A5AD
		[XmlAttribute("DonviTinh")]
		[Bindable(true)]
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

		// Token: 0x170016C6 RID: 5830
		// (get) Token: 0x06004368 RID: 17256 RVA: 0x0010C3C0 File Offset: 0x0010A5C0
		// (set) Token: 0x06004369 RID: 17257 RVA: 0x0010C3DD File Offset: 0x0010A5DD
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

		// Token: 0x170016C7 RID: 5831
		// (get) Token: 0x0600436A RID: 17258 RVA: 0x0010C3F4 File Offset: 0x0010A5F4
		// (set) Token: 0x0600436B RID: 17259 RVA: 0x0010C411 File Offset: 0x0010A611
		[Bindable(true)]
		[XmlAttribute("IdKhoakcb")]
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

		// Token: 0x170016C8 RID: 5832
		// (get) Token: 0x0600436C RID: 17260 RVA: 0x0010C428 File Offset: 0x0010A628
		// (set) Token: 0x0600436D RID: 17261 RVA: 0x0010C445 File Offset: 0x0010A645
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

		// Token: 0x170016C9 RID: 5833
		// (get) Token: 0x0600436E RID: 17262 RVA: 0x0010C45C File Offset: 0x0010A65C
		// (set) Token: 0x0600436F RID: 17263 RVA: 0x0010C479 File Offset: 0x0010A679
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

		// Token: 0x170016CA RID: 5834
		// (get) Token: 0x06004370 RID: 17264 RVA: 0x0010C490 File Offset: 0x0010A690
		// (set) Token: 0x06004371 RID: 17265 RVA: 0x0010C4AD File Offset: 0x0010A6AD
		[Bindable(true)]
		[XmlAttribute("IdLoaithanhtoan")]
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

		// Token: 0x170016CB RID: 5835
		// (get) Token: 0x06004372 RID: 17266 RVA: 0x0010C4C4 File Offset: 0x0010A6C4
		// (set) Token: 0x06004373 RID: 17267 RVA: 0x0010C4E1 File Offset: 0x0010A6E1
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

		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x06004374 RID: 17268 RVA: 0x0010C4F4 File Offset: 0x0010A6F4
		// (set) Token: 0x06004375 RID: 17269 RVA: 0x0010C511 File Offset: 0x0010A711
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

		// Token: 0x170016CD RID: 5837
		// (get) Token: 0x06004376 RID: 17270 RVA: 0x0010C524 File Offset: 0x0010A724
		// (set) Token: 0x06004377 RID: 17271 RVA: 0x0010C541 File Offset: 0x0010A741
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

		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x06004378 RID: 17272 RVA: 0x0010C558 File Offset: 0x0010A758
		// (set) Token: 0x06004379 RID: 17273 RVA: 0x0010C575 File Offset: 0x0010A775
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

		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x0600437A RID: 17274 RVA: 0x0010C58C File Offset: 0x0010A78C
		// (set) Token: 0x0600437B RID: 17275 RVA: 0x0010C5A9 File Offset: 0x0010A7A9
		[XmlAttribute("NguoiHuy")]
		[Bindable(true)]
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

		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x0600437C RID: 17276 RVA: 0x0010C5BC File Offset: 0x0010A7BC
		// (set) Token: 0x0600437D RID: 17277 RVA: 0x0010C5D9 File Offset: 0x0010A7D9
		[Bindable(true)]
		[XmlAttribute("MatheBhytLichsu")]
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

		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x0600437E RID: 17278 RVA: 0x0010C5EC File Offset: 0x0010A7EC
		// (set) Token: 0x0600437F RID: 17279 RVA: 0x0010C609 File Offset: 0x0010A809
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

		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x06004380 RID: 17280 RVA: 0x0010C620 File Offset: 0x0010A820
		// (set) Token: 0x06004381 RID: 17281 RVA: 0x0010C63D File Offset: 0x0010A83D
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

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x06004382 RID: 17282 RVA: 0x0010C654 File Offset: 0x0010A854
		// (set) Token: 0x06004383 RID: 17283 RVA: 0x0010C671 File Offset: 0x0010A871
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

		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x06004384 RID: 17284 RVA: 0x0010C688 File Offset: 0x0010A888
		// (set) Token: 0x06004385 RID: 17285 RVA: 0x0010C6A5 File Offset: 0x0010A8A5
		[Bindable(true)]
		[XmlAttribute("TrangthaiBhyt")]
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

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x06004386 RID: 17286 RVA: 0x0010C6BC File Offset: 0x0010A8BC
		// (set) Token: 0x06004387 RID: 17287 RVA: 0x0010C6D9 File Offset: 0x0010A8D9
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

		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x06004388 RID: 17288 RVA: 0x0010C6F0 File Offset: 0x0010A8F0
		// (set) Token: 0x06004389 RID: 17289 RVA: 0x0010C70D File Offset: 0x0010A90D
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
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

		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x0600438A RID: 17290 RVA: 0x0010C724 File Offset: 0x0010A924
		// (set) Token: 0x0600438B RID: 17291 RVA: 0x0010C741 File Offset: 0x0010A941
		[XmlAttribute("IdLoaidoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x0600438C RID: 17292 RVA: 0x0010C758 File Offset: 0x0010A958
		// (set) Token: 0x0600438D RID: 17293 RVA: 0x0010C775 File Offset: 0x0010A975
		[Bindable(true)]
		[XmlAttribute("TinhChiphi")]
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

		// Token: 0x170016D9 RID: 5849
		// (get) Token: 0x0600438E RID: 17294 RVA: 0x0010C78C File Offset: 0x0010A98C
		// (set) Token: 0x0600438F RID: 17295 RVA: 0x0010C7A9 File Offset: 0x0010A9A9
		[XmlAttribute("IdLoaidichvu")]
		[Bindable(true)]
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

		// Token: 0x170016DA RID: 5850
		// (get) Token: 0x06004390 RID: 17296 RVA: 0x0010C7BC File Offset: 0x0010A9BC
		// (set) Token: 0x06004391 RID: 17297 RVA: 0x0010C7D9 File Offset: 0x0010A9D9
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

		// Token: 0x170016DB RID: 5851
		// (get) Token: 0x06004392 RID: 17298 RVA: 0x0010C7EC File Offset: 0x0010A9EC
		// (set) Token: 0x06004393 RID: 17299 RVA: 0x0010C809 File Offset: 0x0010AA09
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

		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x06004394 RID: 17300 RVA: 0x0010C81C File Offset: 0x0010AA1C
		// (set) Token: 0x06004395 RID: 17301 RVA: 0x0010C839 File Offset: 0x0010AA39
		[XmlAttribute("MaBhyt")]
		[Bindable(true)]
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

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x06004396 RID: 17302 RVA: 0x0010C84C File Offset: 0x0010AA4C
		// (set) Token: 0x06004397 RID: 17303 RVA: 0x0010C869 File Offset: 0x0010AA69
		[XmlAttribute("SttHthiDichvu")]
		[Bindable(true)]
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

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x06004398 RID: 17304 RVA: 0x0010C880 File Offset: 0x0010AA80
		// (set) Token: 0x06004399 RID: 17305 RVA: 0x0010C89D File Offset: 0x0010AA9D
		[Bindable(true)]
		[XmlAttribute("SttHthiChitiet")]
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

		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x0600439A RID: 17306 RVA: 0x0010C8B4 File Offset: 0x0010AAB4
		// (set) Token: 0x0600439B RID: 17307 RVA: 0x0010C8D1 File Offset: 0x0010AAD1
		[Bindable(true)]
		[XmlAttribute("NhomBaocaoDichvu")]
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

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x0600439C RID: 17308 RVA: 0x0010C8E4 File Offset: 0x0010AAE4
		// (set) Token: 0x0600439D RID: 17309 RVA: 0x0010C901 File Offset: 0x0010AB01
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

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x0600439E RID: 17310 RVA: 0x0010C914 File Offset: 0x0010AB14
		// (set) Token: 0x0600439F RID: 17311 RVA: 0x0010C931 File Offset: 0x0010AB31
		[XmlAttribute("Tt")]
		[Bindable(true)]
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

		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x060043A0 RID: 17312 RVA: 0x0010C948 File Offset: 0x0010AB48
		// (set) Token: 0x060043A1 RID: 17313 RVA: 0x0010C965 File Offset: 0x0010AB65
		[XmlAttribute("TtBn")]
		[Bindable(true)]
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

		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x060043A2 RID: 17314 RVA: 0x0010C97C File Offset: 0x0010AB7C
		// (set) Token: 0x060043A3 RID: 17315 RVA: 0x0010C999 File Offset: 0x0010AB99
		[Bindable(true)]
		[XmlAttribute("TtBnTutuc")]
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

		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x060043A4 RID: 17316 RVA: 0x0010C9B0 File Offset: 0x0010ABB0
		// (set) Token: 0x060043A5 RID: 17317 RVA: 0x0010C9CD File Offset: 0x0010ABCD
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

		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x060043A6 RID: 17318 RVA: 0x0010C9E4 File Offset: 0x0010ABE4
		// (set) Token: 0x060043A7 RID: 17319 RVA: 0x0010CA01 File Offset: 0x0010AC01
		[Bindable(true)]
		[XmlAttribute("TtBnKhongPhuthu")]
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

		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x060043A8 RID: 17320 RVA: 0x0010CA18 File Offset: 0x0010AC18
		// (set) Token: 0x060043A9 RID: 17321 RVA: 0x0010CA35 File Offset: 0x0010AC35
		[Bindable(true)]
		[XmlAttribute("TtBhyt")]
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

		// Token: 0x170016E7 RID: 5863
		// (get) Token: 0x060043AA RID: 17322 RVA: 0x0010CA4C File Offset: 0x0010AC4C
		// (set) Token: 0x060043AB RID: 17323 RVA: 0x0010CA69 File Offset: 0x0010AC69
		[Bindable(true)]
		[XmlAttribute("TtKhongPhuthu")]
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

		// Token: 0x170016E8 RID: 5864
		// (get) Token: 0x060043AC RID: 17324 RVA: 0x0010CA80 File Offset: 0x0010AC80
		// (set) Token: 0x060043AD RID: 17325 RVA: 0x0010CA9D File Offset: 0x0010AC9D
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

		// Token: 0x170016E9 RID: 5865
		// (get) Token: 0x060043AE RID: 17326 RVA: 0x0010CAB4 File Offset: 0x0010ACB4
		// (set) Token: 0x060043AF RID: 17327 RVA: 0x0010CAD1 File Offset: 0x0010ACD1
		[Bindable(true)]
		[XmlAttribute("TtPhuthuTutuc")]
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

		// Token: 0x170016EA RID: 5866
		// (get) Token: 0x060043B0 RID: 17328 RVA: 0x0010CAE8 File Offset: 0x0010ACE8
		// (set) Token: 0x060043B1 RID: 17329 RVA: 0x0010CB05 File Offset: 0x0010AD05
		[Bindable(true)]
		[XmlAttribute("MaThanhtoan")]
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

		// Token: 0x170016EB RID: 5867
		// (get) Token: 0x060043B2 RID: 17330 RVA: 0x0010CB18 File Offset: 0x0010AD18
		// (set) Token: 0x060043B3 RID: 17331 RVA: 0x0010CB35 File Offset: 0x0010AD35
		[Bindable(true)]
		[XmlAttribute("KieuThanhtoan")]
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

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x060043B4 RID: 17332 RVA: 0x0010CB4C File Offset: 0x0010AD4C
		// (set) Token: 0x060043B5 RID: 17333 RVA: 0x0010CB69 File Offset: 0x0010AD69
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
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

		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x060043B6 RID: 17334 RVA: 0x0010CB80 File Offset: 0x0010AD80
		// (set) Token: 0x060043B7 RID: 17335 RVA: 0x0010CB9D File Offset: 0x0010AD9D
		[Bindable(true)]
		[XmlAttribute("IdNhanvienThanhtoan")]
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

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x060043B8 RID: 17336 RVA: 0x0010CBB4 File Offset: 0x0010ADB4
		// (set) Token: 0x060043B9 RID: 17337 RVA: 0x0010CBD1 File Offset: 0x0010ADD1
		[XmlAttribute("NgayChot")]
		[Bindable(true)]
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

		// Token: 0x170016EF RID: 5871
		// (get) Token: 0x060043BA RID: 17338 RVA: 0x0010CBE8 File Offset: 0x0010ADE8
		// (set) Token: 0x060043BB RID: 17339 RVA: 0x0010CC05 File Offset: 0x0010AE05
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

		// Token: 0x170016F0 RID: 5872
		// (get) Token: 0x060043BC RID: 17340 RVA: 0x0010CC1C File Offset: 0x0010AE1C
		// (set) Token: 0x060043BD RID: 17341 RVA: 0x0010CC39 File Offset: 0x0010AE39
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

		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x060043BE RID: 17342 RVA: 0x0010CC50 File Offset: 0x0010AE50
		// (set) Token: 0x060043BF RID: 17343 RVA: 0x0010CC6D File Offset: 0x0010AE6D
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

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x060043C0 RID: 17344 RVA: 0x0010CC84 File Offset: 0x0010AE84
		// (set) Token: 0x060043C1 RID: 17345 RVA: 0x0010CCA1 File Offset: 0x0010AEA1
		[XmlAttribute("NguoiThanhtoan")]
		[Bindable(true)]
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

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x060043C2 RID: 17346 RVA: 0x0010CCB4 File Offset: 0x0010AEB4
		// (set) Token: 0x060043C3 RID: 17347 RVA: 0x0010CCD1 File Offset: 0x0010AED1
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

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x060043C4 RID: 17348 RVA: 0x0010CCE8 File Offset: 0x0010AEE8
		// (set) Token: 0x060043C5 RID: 17349 RVA: 0x0010CD05 File Offset: 0x0010AF05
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

		// Token: 0x170016F5 RID: 5877
		// (get) Token: 0x060043C6 RID: 17350 RVA: 0x0010CD18 File Offset: 0x0010AF18
		// (set) Token: 0x060043C7 RID: 17351 RVA: 0x0010CD35 File Offset: 0x0010AF35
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

		// Token: 0x170016F6 RID: 5878
		// (get) Token: 0x060043C8 RID: 17352 RVA: 0x0010CD48 File Offset: 0x0010AF48
		// (set) Token: 0x060043C9 RID: 17353 RVA: 0x0010CD65 File Offset: 0x0010AF65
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

		// Token: 0x170016F7 RID: 5879
		// (get) Token: 0x060043CA RID: 17354 RVA: 0x0010CD78 File Offset: 0x0010AF78
		// (set) Token: 0x060043CB RID: 17355 RVA: 0x0010CD95 File Offset: 0x0010AF95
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

		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x060043CC RID: 17356 RVA: 0x0010CDAC File Offset: 0x0010AFAC
		// (set) Token: 0x060043CD RID: 17357 RVA: 0x0010CDC9 File Offset: 0x0010AFC9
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

		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x060043CE RID: 17358 RVA: 0x0010CDE0 File Offset: 0x0010AFE0
		// (set) Token: 0x060043CF RID: 17359 RVA: 0x0010CDFD File Offset: 0x0010AFFD
		[XmlAttribute("Tuoi")]
		[Bindable(true)]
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

		// Token: 0x170016FA RID: 5882
		// (get) Token: 0x060043D0 RID: 17360 RVA: 0x0010CE14 File Offset: 0x0010B014
		// (set) Token: 0x060043D1 RID: 17361 RVA: 0x0010CE31 File Offset: 0x0010B031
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

		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x060043D2 RID: 17362 RVA: 0x0010CE44 File Offset: 0x0010B044
		// (set) Token: 0x060043D3 RID: 17363 RVA: 0x0010CE61 File Offset: 0x0010B061
		[Bindable(true)]
		[XmlAttribute("IdGioitinh")]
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

		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x060043D4 RID: 17364 RVA: 0x0010CE78 File Offset: 0x0010B078
		// (set) Token: 0x060043D5 RID: 17365 RVA: 0x0010CE95 File Offset: 0x0010B095
		[Bindable(true)]
		[XmlAttribute("NgheNghiep")]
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

		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x060043D6 RID: 17366 RVA: 0x0010CEA8 File Offset: 0x0010B0A8
		// (set) Token: 0x060043D7 RID: 17367 RVA: 0x0010CEC5 File Offset: 0x0010B0C5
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

		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x060043D8 RID: 17368 RVA: 0x0010CED8 File Offset: 0x0010B0D8
		// (set) Token: 0x060043D9 RID: 17369 RVA: 0x0010CEF5 File Offset: 0x0010B0F5
		[XmlAttribute("MaQuocgia")]
		[Bindable(true)]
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

		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x060043DA RID: 17370 RVA: 0x0010CF0C File Offset: 0x0010B10C
		// (set) Token: 0x060043DB RID: 17371 RVA: 0x0010CF29 File Offset: 0x0010B129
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

		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x060043DC RID: 17372 RVA: 0x0010CF3C File Offset: 0x0010B13C
		// (set) Token: 0x060043DD RID: 17373 RVA: 0x0010CF59 File Offset: 0x0010B159
		[Bindable(true)]
		[XmlAttribute("Email")]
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

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x060043DE RID: 17374 RVA: 0x0010CF6C File Offset: 0x0010B16C
		// (set) Token: 0x060043DF RID: 17375 RVA: 0x0010CF89 File Offset: 0x0010B189
		[XmlAttribute("NgayTiepdonLandau")]
		[Bindable(true)]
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

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x060043E0 RID: 17376 RVA: 0x0010CFA0 File Offset: 0x0010B1A0
		// (set) Token: 0x060043E1 RID: 17377 RVA: 0x0010CFBD File Offset: 0x0010B1BD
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

		// Token: 0x17001703 RID: 5891
		// (get) Token: 0x060043E2 RID: 17378 RVA: 0x0010CFD0 File Offset: 0x0010B1D0
		// (set) Token: 0x060043E3 RID: 17379 RVA: 0x0010CFED File Offset: 0x0010B1ED
		[XmlAttribute("DanToc")]
		[Bindable(true)]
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

		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x060043E4 RID: 17380 RVA: 0x0010D000 File Offset: 0x0010B200
		// (set) Token: 0x060043E5 RID: 17381 RVA: 0x0010D01D File Offset: 0x0010B21D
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

		// Token: 0x17001705 RID: 5893
		// (get) Token: 0x060043E6 RID: 17382 RVA: 0x0010D030 File Offset: 0x0010B230
		// (set) Token: 0x060043E7 RID: 17383 RVA: 0x0010D04D File Offset: 0x0010B24D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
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

		// Token: 0x17001706 RID: 5894
		// (get) Token: 0x060043E8 RID: 17384 RVA: 0x0010D064 File Offset: 0x0010B264
		// (set) Token: 0x060043E9 RID: 17385 RVA: 0x0010D081 File Offset: 0x0010B281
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

		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x060043EA RID: 17386 RVA: 0x0010D098 File Offset: 0x0010B298
		// (set) Token: 0x060043EB RID: 17387 RVA: 0x0010D0B5 File Offset: 0x0010B2B5
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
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

		// Token: 0x17001708 RID: 5896
		// (get) Token: 0x060043EC RID: 17388 RVA: 0x0010D0C8 File Offset: 0x0010B2C8
		// (set) Token: 0x060043ED RID: 17389 RVA: 0x0010D0E5 File Offset: 0x0010B2E5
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

		// Token: 0x17001709 RID: 5897
		// (get) Token: 0x060043EE RID: 17390 RVA: 0x0010D0F8 File Offset: 0x0010B2F8
		// (set) Token: 0x060043EF RID: 17391 RVA: 0x0010D115 File Offset: 0x0010B315
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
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

		// Token: 0x1700170A RID: 5898
		// (get) Token: 0x060043F0 RID: 17392 RVA: 0x0010D128 File Offset: 0x0010B328
		// (set) Token: 0x060043F1 RID: 17393 RVA: 0x0010D145 File Offset: 0x0010B345
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x1700170B RID: 5899
		// (get) Token: 0x060043F2 RID: 17394 RVA: 0x0010D15C File Offset: 0x0010B35C
		// (set) Token: 0x060043F3 RID: 17395 RVA: 0x0010D179 File Offset: 0x0010B379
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

		// Token: 0x1700170C RID: 5900
		// (get) Token: 0x060043F4 RID: 17396 RVA: 0x0010D190 File Offset: 0x0010B390
		// (set) Token: 0x060043F5 RID: 17397 RVA: 0x0010D1AD File Offset: 0x0010B3AD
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

		// Token: 0x1700170D RID: 5901
		// (get) Token: 0x060043F6 RID: 17398 RVA: 0x0010D1C0 File Offset: 0x0010B3C0
		// (set) Token: 0x060043F7 RID: 17399 RVA: 0x0010D1DD File Offset: 0x0010B3DD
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

		// Token: 0x1700170E RID: 5902
		// (get) Token: 0x060043F8 RID: 17400 RVA: 0x0010D1F0 File Offset: 0x0010B3F0
		// (set) Token: 0x060043F9 RID: 17401 RVA: 0x0010D20D File Offset: 0x0010B40D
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

		// Token: 0x1700170F RID: 5903
		// (get) Token: 0x060043FA RID: 17402 RVA: 0x0010D220 File Offset: 0x0010B420
		// (set) Token: 0x060043FB RID: 17403 RVA: 0x0010D23D File Offset: 0x0010B43D
		[XmlAttribute("MatheBhyt")]
		[Bindable(true)]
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

		// Token: 0x17001710 RID: 5904
		// (get) Token: 0x060043FC RID: 17404 RVA: 0x0010D250 File Offset: 0x0010B450
		// (set) Token: 0x060043FD RID: 17405 RVA: 0x0010D26D File Offset: 0x0010B46D
		[Bindable(true)]
		[XmlAttribute("NgaybatdauBhyt")]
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

		// Token: 0x17001711 RID: 5905
		// (get) Token: 0x060043FE RID: 17406 RVA: 0x0010D284 File Offset: 0x0010B484
		// (set) Token: 0x060043FF RID: 17407 RVA: 0x0010D2A1 File Offset: 0x0010B4A1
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

		// Token: 0x17001712 RID: 5906
		// (get) Token: 0x06004400 RID: 17408 RVA: 0x0010D2B8 File Offset: 0x0010B4B8
		// (set) Token: 0x06004401 RID: 17409 RVA: 0x0010D2D5 File Offset: 0x0010B4D5
		[XmlAttribute("NoicapBhyt")]
		[Bindable(true)]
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

		// Token: 0x17001713 RID: 5907
		// (get) Token: 0x06004402 RID: 17410 RVA: 0x0010D2E8 File Offset: 0x0010B4E8
		// (set) Token: 0x06004403 RID: 17411 RVA: 0x0010D305 File Offset: 0x0010B505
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

		// Token: 0x17001714 RID: 5908
		// (get) Token: 0x06004404 RID: 17412 RVA: 0x0010D318 File Offset: 0x0010B518
		// (set) Token: 0x06004405 RID: 17413 RVA: 0x0010D335 File Offset: 0x0010B535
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

		// Token: 0x17001715 RID: 5909
		// (get) Token: 0x06004406 RID: 17414 RVA: 0x0010D348 File Offset: 0x0010B548
		// (set) Token: 0x06004407 RID: 17415 RVA: 0x0010D365 File Offset: 0x0010B565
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

		// Token: 0x17001716 RID: 5910
		// (get) Token: 0x06004408 RID: 17416 RVA: 0x0010D378 File Offset: 0x0010B578
		// (set) Token: 0x06004409 RID: 17417 RVA: 0x0010D395 File Offset: 0x0010B595
		[Bindable(true)]
		[XmlAttribute("MaQuyenloi")]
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

		// Token: 0x17001717 RID: 5911
		// (get) Token: 0x0600440A RID: 17418 RVA: 0x0010D3AC File Offset: 0x0010B5AC
		// (set) Token: 0x0600440B RID: 17419 RVA: 0x0010D3C9 File Offset: 0x0010B5C9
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

		// Token: 0x17001718 RID: 5912
		// (get) Token: 0x0600440C RID: 17420 RVA: 0x0010D3DC File Offset: 0x0010B5DC
		// (set) Token: 0x0600440D RID: 17421 RVA: 0x0010D3F9 File Offset: 0x0010B5F9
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

		// Token: 0x17001719 RID: 5913
		// (get) Token: 0x0600440E RID: 17422 RVA: 0x0010D40C File Offset: 0x0010B60C
		// (set) Token: 0x0600440F RID: 17423 RVA: 0x0010D429 File Offset: 0x0010B629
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

		// Token: 0x1700171A RID: 5914
		// (get) Token: 0x06004410 RID: 17424 RVA: 0x0010D43C File Offset: 0x0010B63C
		// (set) Token: 0x06004411 RID: 17425 RVA: 0x0010D459 File Offset: 0x0010B659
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

		// Token: 0x1700171B RID: 5915
		// (get) Token: 0x06004412 RID: 17426 RVA: 0x0010D470 File Offset: 0x0010B670
		// (set) Token: 0x06004413 RID: 17427 RVA: 0x0010D48D File Offset: 0x0010B68D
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

		// Token: 0x1700171C RID: 5916
		// (get) Token: 0x06004414 RID: 17428 RVA: 0x0010D4A4 File Offset: 0x0010B6A4
		// (set) Token: 0x06004415 RID: 17429 RVA: 0x0010D4C1 File Offset: 0x0010B6C1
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

		// Token: 0x1700171D RID: 5917
		// (get) Token: 0x06004416 RID: 17430 RVA: 0x0010D4D4 File Offset: 0x0010B6D4
		// (set) Token: 0x06004417 RID: 17431 RVA: 0x0010D4F1 File Offset: 0x0010B6F1
		[XmlAttribute("TrangthaiNoitru")]
		[Bindable(true)]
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

		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x06004418 RID: 17432 RVA: 0x0010D508 File Offset: 0x0010B708
		// (set) Token: 0x06004419 RID: 17433 RVA: 0x0010D525 File Offset: 0x0010B725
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

		// Token: 0x1700171F RID: 5919
		// (get) Token: 0x0600441A RID: 17434 RVA: 0x0010D53C File Offset: 0x0010B73C
		// (set) Token: 0x0600441B RID: 17435 RVA: 0x0010D559 File Offset: 0x0010B759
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

		// Token: 0x17001720 RID: 5920
		// (get) Token: 0x0600441C RID: 17436 RVA: 0x0010D570 File Offset: 0x0010B770
		// (set) Token: 0x0600441D RID: 17437 RVA: 0x0010D58D File Offset: 0x0010B78D
		[Bindable(true)]
		[XmlAttribute("Cmt")]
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

		// Token: 0x17001721 RID: 5921
		// (get) Token: 0x0600441E RID: 17438 RVA: 0x0010D5A0 File Offset: 0x0010B7A0
		// (set) Token: 0x0600441F RID: 17439 RVA: 0x0010D5BD File Offset: 0x0010B7BD
		[Bindable(true)]
		[XmlAttribute("LuongCoban")]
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

		// Token: 0x17001722 RID: 5922
		// (get) Token: 0x06004420 RID: 17440 RVA: 0x0010D5D4 File Offset: 0x0010B7D4
		// (set) Token: 0x06004421 RID: 17441 RVA: 0x0010D5F1 File Offset: 0x0010B7F1
		[XmlAttribute("TrangthaiCapcuu")]
		[Bindable(true)]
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

		// Token: 0x17001723 RID: 5923
		// (get) Token: 0x06004422 RID: 17442 RVA: 0x0010D608 File Offset: 0x0010B808
		// (set) Token: 0x06004423 RID: 17443 RVA: 0x0010D625 File Offset: 0x0010B825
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

		// Token: 0x17001724 RID: 5924
		// (get) Token: 0x06004424 RID: 17444 RVA: 0x0010D638 File Offset: 0x0010B838
		// (set) Token: 0x06004425 RID: 17445 RVA: 0x0010D655 File Offset: 0x0010B855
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

		// Token: 0x17001725 RID: 5925
		// (get) Token: 0x06004426 RID: 17446 RVA: 0x0010D66C File Offset: 0x0010B86C
		// (set) Token: 0x06004427 RID: 17447 RVA: 0x0010D689 File Offset: 0x0010B889
		[XmlAttribute("ChanDoan")]
		[Bindable(true)]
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

		// Token: 0x17001726 RID: 5926
		// (get) Token: 0x06004428 RID: 17448 RVA: 0x0010D69C File Offset: 0x0010B89C
		// (set) Token: 0x06004429 RID: 17449 RVA: 0x0010D6B9 File Offset: 0x0010B8B9
		[XmlAttribute("KetLuan")]
		[Bindable(true)]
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

		// Token: 0x17001727 RID: 5927
		// (get) Token: 0x0600442A RID: 17450 RVA: 0x0010D6CC File Offset: 0x0010B8CC
		// (set) Token: 0x0600442B RID: 17451 RVA: 0x0010D6E9 File Offset: 0x0010B8E9
		[Bindable(true)]
		[XmlAttribute("HuongDieutri")]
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

		// Token: 0x17001728 RID: 5928
		// (get) Token: 0x0600442C RID: 17452 RVA: 0x0010D6FC File Offset: 0x0010B8FC
		// (set) Token: 0x0600442D RID: 17453 RVA: 0x0010D719 File Offset: 0x0010B919
		[Bindable(true)]
		[XmlAttribute("MabenhChinh")]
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

		// Token: 0x17001729 RID: 5929
		// (get) Token: 0x0600442E RID: 17454 RVA: 0x0010D72C File Offset: 0x0010B92C
		// (set) Token: 0x0600442F RID: 17455 RVA: 0x0010D749 File Offset: 0x0010B949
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

		// Token: 0x1700172A RID: 5930
		// (get) Token: 0x06004430 RID: 17456 RVA: 0x0010D75C File Offset: 0x0010B95C
		// (set) Token: 0x06004431 RID: 17457 RVA: 0x0010D779 File Offset: 0x0010B979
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

		// Token: 0x1700172B RID: 5931
		// (get) Token: 0x06004432 RID: 17458 RVA: 0x0010D790 File Offset: 0x0010B990
		// (set) Token: 0x06004433 RID: 17459 RVA: 0x0010D7AD File Offset: 0x0010B9AD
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

		// Token: 0x1700172C RID: 5932
		// (get) Token: 0x06004434 RID: 17460 RVA: 0x0010D7C0 File Offset: 0x0010B9C0
		// (set) Token: 0x06004435 RID: 17461 RVA: 0x0010D7DD File Offset: 0x0010B9DD
		[Bindable(true)]
		[XmlAttribute("SongayDieutri")]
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

		// Token: 0x1700172D RID: 5933
		// (get) Token: 0x06004436 RID: 17462 RVA: 0x0010D7F4 File Offset: 0x0010B9F4
		// (set) Token: 0x06004437 RID: 17463 RVA: 0x0010D811 File Offset: 0x0010BA11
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

		// Token: 0x1700172E RID: 5934
		// (get) Token: 0x06004438 RID: 17464 RVA: 0x0010D824 File Offset: 0x0010BA24
		// (set) Token: 0x06004439 RID: 17465 RVA: 0x0010D841 File Offset: 0x0010BA41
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

		// Token: 0x1700172F RID: 5935
		// (get) Token: 0x0600443A RID: 17466 RVA: 0x0010D858 File Offset: 0x0010BA58
		// (set) Token: 0x0600443B RID: 17467 RVA: 0x0010D875 File Offset: 0x0010BA75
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

		// Token: 0x17001730 RID: 5936
		// (get) Token: 0x0600443C RID: 17468 RVA: 0x0010D88C File Offset: 0x0010BA8C
		// (set) Token: 0x0600443D RID: 17469 RVA: 0x0010D8A9 File Offset: 0x0010BAA9
		[Bindable(true)]
		[XmlAttribute("Noitru")]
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

		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x0600443E RID: 17470 RVA: 0x0010D8C0 File Offset: 0x0010BAC0
		// (set) Token: 0x0600443F RID: 17471 RVA: 0x0010D8DD File Offset: 0x0010BADD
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

		// Token: 0x17001732 RID: 5938
		// (get) Token: 0x06004440 RID: 17472 RVA: 0x0010D8F0 File Offset: 0x0010BAF0
		// (set) Token: 0x06004441 RID: 17473 RVA: 0x0010D90D File Offset: 0x0010BB0D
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

		// Token: 0x17001733 RID: 5939
		// (get) Token: 0x06004442 RID: 17474 RVA: 0x0010D920 File Offset: 0x0010BB20
		// (set) Token: 0x06004443 RID: 17475 RVA: 0x0010D93D File Offset: 0x0010BB3D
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

		// Token: 0x17001734 RID: 5940
		// (get) Token: 0x06004444 RID: 17476 RVA: 0x0010D950 File Offset: 0x0010BB50
		// (set) Token: 0x06004445 RID: 17477 RVA: 0x0010D96D File Offset: 0x0010BB6D
		[XmlAttribute("NgayKetthuc")]
		[Bindable(true)]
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

		// Token: 0x17001735 RID: 5941
		// (get) Token: 0x06004446 RID: 17478 RVA: 0x0010D984 File Offset: 0x0010BB84
		// (set) Token: 0x06004447 RID: 17479 RVA: 0x0010D9A1 File Offset: 0x0010BBA1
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

		// Token: 0x17001736 RID: 5942
		// (get) Token: 0x06004448 RID: 17480 RVA: 0x0010D9B4 File Offset: 0x0010BBB4
		// (set) Token: 0x06004449 RID: 17481 RVA: 0x0010D9D1 File Offset: 0x0010BBD1
		[Bindable(true)]
		[XmlAttribute("TrangthaiNgoaitru")]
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

		// Token: 0x17001737 RID: 5943
		// (get) Token: 0x0600444A RID: 17482 RVA: 0x0010D9E8 File Offset: 0x0010BBE8
		// (set) Token: 0x0600444B RID: 17483 RVA: 0x0010DA05 File Offset: 0x0010BC05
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

		// Token: 0x17001738 RID: 5944
		// (get) Token: 0x0600444C RID: 17484 RVA: 0x0010DA18 File Offset: 0x0010BC18
		// (set) Token: 0x0600444D RID: 17485 RVA: 0x0010DA35 File Offset: 0x0010BC35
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

		// Token: 0x17001739 RID: 5945
		// (get) Token: 0x0600444E RID: 17486 RVA: 0x0010DA48 File Offset: 0x0010BC48
		// (set) Token: 0x0600444F RID: 17487 RVA: 0x0010DA65 File Offset: 0x0010BC65
		[Bindable(true)]
		[XmlAttribute("NgaytaoLuotkham")]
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

		// Token: 0x1700173A RID: 5946
		// (get) Token: 0x06004450 RID: 17488 RVA: 0x0010DA7C File Offset: 0x0010BC7C
		// (set) Token: 0x06004451 RID: 17489 RVA: 0x0010DA99 File Offset: 0x0010BC99
		[XmlAttribute("NguoitaoLuotkham")]
		[Bindable(true)]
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

		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x06004452 RID: 17490 RVA: 0x0010DAAC File Offset: 0x0010BCAC
		// (set) Token: 0x06004453 RID: 17491 RVA: 0x0010DAC9 File Offset: 0x0010BCC9
		[XmlAttribute("NgaysuaLuotkham")]
		[Bindable(true)]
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

		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x06004454 RID: 17492 RVA: 0x0010DAE0 File Offset: 0x0010BCE0
		// (set) Token: 0x06004455 RID: 17493 RVA: 0x0010DAFD File Offset: 0x0010BCFD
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

		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x06004456 RID: 17494 RVA: 0x0010DB10 File Offset: 0x0010BD10
		// (set) Token: 0x06004457 RID: 17495 RVA: 0x0010DB2D File Offset: 0x0010BD2D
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

		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x06004458 RID: 17496 RVA: 0x0010DB40 File Offset: 0x0010BD40
		// (set) Token: 0x06004459 RID: 17497 RVA: 0x0010DB5D File Offset: 0x0010BD5D
		[Bindable(true)]
		[XmlAttribute("IdThanhtoanhuy")]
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

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x0600445A RID: 17498 RVA: 0x0010DB74 File Offset: 0x0010BD74
		// (set) Token: 0x0600445B RID: 17499 RVA: 0x0010DB91 File Offset: 0x0010BD91
		[XmlAttribute("MaLydoHuy")]
		[Bindable(true)]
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

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x0600445C RID: 17500 RVA: 0x0010DBA4 File Offset: 0x0010BDA4
		// (set) Token: 0x0600445D RID: 17501 RVA: 0x0010DBC1 File Offset: 0x0010BDC1
		[Bindable(true)]
		[XmlAttribute("TenLydoHuy")]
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

		// Token: 0x0600445E RID: 17502 RVA: 0x0010DBD4 File Offset: 0x0010BDD4
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x0600445F RID: 17503 RVA: 0x0010DBF0 File Offset: 0x0010BDF0
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000230 RID: 560
		public struct Columns
		{
			// Token: 0x04000D7E RID: 3454
			public static string IdChitiet = "id_chitiet";

			// Token: 0x04000D7F RID: 3455
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04000D80 RID: 3456
			public static string SoLuong = "so_luong";

			// Token: 0x04000D81 RID: 3457
			public static string DonGia = "don_gia";

			// Token: 0x04000D82 RID: 3458
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000D83 RID: 3459
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000D84 RID: 3460
			public static string PhuThu = "phu_thu";

			// Token: 0x04000D85 RID: 3461
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000D86 RID: 3462
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000D87 RID: 3463
			public static string IdPhieuChitiet = "id_phieu_chitiet";

			// Token: 0x04000D88 RID: 3464
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000D89 RID: 3465
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04000D8A RID: 3466
			public static string MaChitietdichvu = "ma_chitietdichvu";

			// Token: 0x04000D8B RID: 3467
			public static string MaChitietdichvuBhyt = "ma_chitietdichvu_bhyt";

			// Token: 0x04000D8C RID: 3468
			public static string TenChitietdichvu = "ten_chitietdichvu";

			// Token: 0x04000D8D RID: 3469
			public static string TenChitietdichvuBhyt = "ten_chitietdichvu_bhyt";

			// Token: 0x04000D8E RID: 3470
			public static string TenDichvu = "ten_dichvu";

			// Token: 0x04000D8F RID: 3471
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04000D90 RID: 3472
			public static string DonviTinh = "donvi_tinh";

			// Token: 0x04000D91 RID: 3473
			public static string SttIn = "stt_in";

			// Token: 0x04000D92 RID: 3474
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x04000D93 RID: 3475
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x04000D94 RID: 3476
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x04000D95 RID: 3477
			public static string IdLoaithanhtoan = "id_loaithanhtoan";

			// Token: 0x04000D96 RID: 3478
			public static string TenLoaithanhtoan = "ten_loaithanhtoan";

			// Token: 0x04000D97 RID: 3479
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x04000D98 RID: 3480
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x04000D99 RID: 3481
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x04000D9A RID: 3482
			public static string NguoiHuy = "nguoi_huy";

			// Token: 0x04000D9B RID: 3483
			public static string MatheBhytLichsu = "mathe_bhyt_lichsu";

			// Token: 0x04000D9C RID: 3484
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000D9D RID: 3485
			public static string NgayHuy = "ngay_huy";

			// Token: 0x04000D9E RID: 3486
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04000D9F RID: 3487
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x04000DA0 RID: 3488
			public static string TrangthaiChuyen = "trangthai_chuyen";

			// Token: 0x04000DA1 RID: 3489
			public static string NoiTru = "noi_tru";

			// Token: 0x04000DA2 RID: 3490
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000DA3 RID: 3491
			public static string TinhChiphi = "tinh_chiphi";

			// Token: 0x04000DA4 RID: 3492
			public static string IdLoaidichvu = "id_loaidichvu";

			// Token: 0x04000DA5 RID: 3493
			public static string TenLoaidichvu = "ten_loaidichvu";

			// Token: 0x04000DA6 RID: 3494
			public static string MaDichvu = "ma_dichvu";

			// Token: 0x04000DA7 RID: 3495
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x04000DA8 RID: 3496
			public static string SttHthiDichvu = "stt_hthi_dichvu";

			// Token: 0x04000DA9 RID: 3497
			public static string SttHthiChitiet = "stt_hthi_chitiet";

			// Token: 0x04000DAA RID: 3498
			public static string NhomBaocaoDichvu = "nhom_baocao_dichvu";

			// Token: 0x04000DAB RID: 3499
			public static string NhomBaocaoChitiet = "nhom_baocao_chitiet";

			// Token: 0x04000DAC RID: 3500
			public static string Tt = "TT";

			// Token: 0x04000DAD RID: 3501
			public static string TtBn = "TT_BN";

			// Token: 0x04000DAE RID: 3502
			public static string TtBnTutuc = "TT_BN_TUTUC";

			// Token: 0x04000DAF RID: 3503
			public static string TtBnKhongtutuc = "TT_BN_KHONGTUTUC";

			// Token: 0x04000DB0 RID: 3504
			public static string TtBnKhongPhuthu = "TT_BN_KHONG_PHUTHU";

			// Token: 0x04000DB1 RID: 3505
			public static string TtBhyt = "TT_BHYT";

			// Token: 0x04000DB2 RID: 3506
			public static string TtKhongPhuthu = "TT_KHONG_PHUTHU";

			// Token: 0x04000DB3 RID: 3507
			public static string TtPhuthu = "TT_PHUTHU";

			// Token: 0x04000DB4 RID: 3508
			public static string TtPhuthuTutuc = "TT_PHUTHU_TUTUC";

			// Token: 0x04000DB5 RID: 3509
			public static string MaThanhtoan = "ma_thanhtoan";

			// Token: 0x04000DB6 RID: 3510
			public static string KieuThanhtoan = "kieu_thanhtoan";

			// Token: 0x04000DB7 RID: 3511
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000DB8 RID: 3512
			public static string IdNhanvienThanhtoan = "id_nhanvien_thanhtoan";

			// Token: 0x04000DB9 RID: 3513
			public static string NgayChot = "ngay_chot";

			// Token: 0x04000DBA RID: 3514
			public static string TongtienChietkhau = "tongtien_chietkhau";

			// Token: 0x04000DBB RID: 3515
			public static string TongtienChietkhauChitiet = "tongtien_chietkhau_chitiet";

			// Token: 0x04000DBC RID: 3516
			public static string TongtienChietkhauHoadon = "tongtien_chietkhau_hoadon";

			// Token: 0x04000DBD RID: 3517
			public static string NguoiThanhtoan = "nguoi_thanhtoan";

			// Token: 0x04000DBE RID: 3518
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000DBF RID: 3519
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04000DC0 RID: 3520
			public static string MaTinhThanhpho = "ma_tinh_thanhpho";

			// Token: 0x04000DC1 RID: 3521
			public static string MaQuanhuyen = "ma_quanhuyen";

			// Token: 0x04000DC2 RID: 3522
			public static string NgaySinh = "ngay_sinh";

			// Token: 0x04000DC3 RID: 3523
			public static string NamSinh = "nam_sinh";

			// Token: 0x04000DC4 RID: 3524
			public static string Tuoi = "Tuoi";

			// Token: 0x04000DC5 RID: 3525
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x04000DC6 RID: 3526
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x04000DC7 RID: 3527
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x04000DC8 RID: 3528
			public static string CoQuan = "co_quan";

			// Token: 0x04000DC9 RID: 3529
			public static string MaQuocgia = "ma_quocgia";

			// Token: 0x04000DCA RID: 3530
			public static string DienThoai = "dien_thoai";

			// Token: 0x04000DCB RID: 3531
			public static string Email = "email";

			// Token: 0x04000DCC RID: 3532
			public static string NgayTiepdonLandau = "ngay_tiepdon_landau";

			// Token: 0x04000DCD RID: 3533
			public static string NguoiTiepdonLandau = "nguoi_tiepdon_landau";

			// Token: 0x04000DCE RID: 3534
			public static string DanToc = "dan_toc";

			// Token: 0x04000DCF RID: 3535
			public static string TonGiao = "ton_giao";

			// Token: 0x04000DD0 RID: 3536
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000DD1 RID: 3537
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000DD2 RID: 3538
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000DD3 RID: 3539
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000DD4 RID: 3540
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000DD5 RID: 3541
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000DD6 RID: 3542
			public static string IdBenhvienDen = "id_benhvien_den";

			// Token: 0x04000DD7 RID: 3543
			public static string NguoiLienhe = "nguoi_lienhe";

			// Token: 0x04000DD8 RID: 3544
			public static string DienthoaiLienhe = "dienthoai_lienhe";

			// Token: 0x04000DD9 RID: 3545
			public static string DiachiLienhe = "diachi_lienhe";

			// Token: 0x04000DDA RID: 3546
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000DDB RID: 3547
			public static string NgaybatdauBhyt = "ngaybatdau_bhyt";

			// Token: 0x04000DDC RID: 3548
			public static string NgayketthucBhyt = "ngayketthuc_bhyt";

			// Token: 0x04000DDD RID: 3549
			public static string NoicapBhyt = "noicap_bhyt";

			// Token: 0x04000DDE RID: 3550
			public static string MaNoicapBhyt = "ma_noicap_bhyt";

			// Token: 0x04000DDF RID: 3551
			public static string MaDoituongBhyt = "ma_doituong_bhyt";

			// Token: 0x04000DE0 RID: 3552
			public static string MaNhombhyt = "ma_nhombhyt";

			// Token: 0x04000DE1 RID: 3553
			public static string MaQuyenloi = "ma_quyenloi";

			// Token: 0x04000DE2 RID: 3554
			public static string NoiDongtrusoKcbbd = "noi_dongtruso_kcbbd";

			// Token: 0x04000DE3 RID: 3555
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x04000DE4 RID: 3556
			public static string TenKcbbd = "ten_kcbbd";

			// Token: 0x04000DE5 RID: 3557
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x04000DE6 RID: 3558
			public static string SngayTiepdon = "sngay_tiepdon";

			// Token: 0x04000DE7 RID: 3559
			public static string NguoiTiepdon = "nguoi_tiepdon";

			// Token: 0x04000DE8 RID: 3560
			public static string TrangthaiNoitru = "trangthai_noitru";

			// Token: 0x04000DE9 RID: 3561
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000DEA RID: 3562
			public static string Locked = "Locked";

			// Token: 0x04000DEB RID: 3563
			public static string Cmt = "CMT";

			// Token: 0x04000DEC RID: 3564
			public static string LuongCoban = "luong_coban";

			// Token: 0x04000DED RID: 3565
			public static string TrangthaiCapcuu = "trangthai_capcuu";

			// Token: 0x04000DEE RID: 3566
			public static string TrieuChung = "trieu_chung";

			// Token: 0x04000DEF RID: 3567
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x04000DF0 RID: 3568
			public static string ChanDoan = "chan_doan";

			// Token: 0x04000DF1 RID: 3569
			public static string KetLuan = "ket_luan";

			// Token: 0x04000DF2 RID: 3570
			public static string HuongDieutri = "huong_dieutri";

			// Token: 0x04000DF3 RID: 3571
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x04000DF4 RID: 3572
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x04000DF5 RID: 3573
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x04000DF6 RID: 3574
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x04000DF7 RID: 3575
			public static string SongayDieutri = "songay_dieutri";

			// Token: 0x04000DF8 RID: 3576
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000DF9 RID: 3577
			public static string IdKhoatiepnhan = "id_khoatiepnhan";

			// Token: 0x04000DFA RID: 3578
			public static string SolanKham = "solan_kham";

			// Token: 0x04000DFB RID: 3579
			public static string Noitru = "noitru";

			// Token: 0x04000DFC RID: 3580
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000DFD RID: 3581
			public static string ChandoanKemtheo = "chandoan_kemtheo";

			// Token: 0x04000DFE RID: 3582
			public static string NguoiKetthuc = "nguoi_ketthuc";

			// Token: 0x04000DFF RID: 3583
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000E00 RID: 3584
			public static string LydoKetthuc = "Lydo_ketthuc";

			// Token: 0x04000E01 RID: 3585
			public static string TrangthaiNgoaitru = "trangthai_ngoaitru";

			// Token: 0x04000E02 RID: 3586
			public static string DiaChi = "dia_chi";

			// Token: 0x04000E03 RID: 3587
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x04000E04 RID: 3588
			public static string NgaytaoLuotkham = "ngaytao_luotkham";

			// Token: 0x04000E05 RID: 3589
			public static string NguoitaoLuotkham = "nguoitao_luotkham";

			// Token: 0x04000E06 RID: 3590
			public static string NgaysuaLuotkham = "ngaysua_luotkham";

			// Token: 0x04000E07 RID: 3591
			public static string NguoisuaLuotkham = "nguoisua_luotkham";

			// Token: 0x04000E08 RID: 3592
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04000E09 RID: 3593
			public static string IdThanhtoanhuy = "id_thanhtoanhuy";

			// Token: 0x04000E0A RID: 3594
			public static string MaLydoHuy = "ma_lydo_huy";

			// Token: 0x04000E0B RID: 3595
			public static string TenLydoHuy = "ten_lydo_huy";
		}
	}
}
