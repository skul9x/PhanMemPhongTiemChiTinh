using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000241 RID: 577
	[Serializable]
	public class VTimkiemThongtinTiepdon : ReadOnlyRecord<VTimkiemThongtinTiepdon>, IReadOnlyRecord
	{
		// Token: 0x06004616 RID: 17942 RVA: 0x00115E56 File Offset: 0x00114056
		protected static void SetSQLProps()
		{
			VTimkiemThongtinTiepdon.GetTableSchema();
		}

		// Token: 0x17001802 RID: 6146
		// (get) Token: 0x06004617 RID: 17943 RVA: 0x00115E60 File Offset: 0x00114060
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VTimkiemThongtinTiepdon>.BaseSchema == null)
				{
					VTimkiemThongtinTiepdon.SetSQLProps();
				}
				return RecordBase<VTimkiemThongtinTiepdon>.BaseSchema;
			}
		}

		// Token: 0x06004618 RID: 17944 RVA: 0x00115E90 File Offset: 0x00114090
		private static void GetTableSchema()
		{
			if (!RecordBase<VTimkiemThongtinTiepdon>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("V_TIMKIEM_THONGTIN_TIEPDON", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "CHON";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "gioi_tinh";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 5;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_gioitinh";
				tableColumn3.DataType = DbType.Byte;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_benhnhan";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "dia_chi";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 200;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "diachi_bhyt";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 500;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ma_tinh_thanhpho";
				tableColumn7.DataType = DbType.AnsiString;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ma_quanhuyen";
				tableColumn8.DataType = DbType.AnsiString;
				tableColumn8.MaxLength = 50;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ngay_sinh";
				tableColumn9.DataType = DbType.DateTime;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "nam_sinh";
				tableColumn10.DataType = DbType.Int16;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "nghe_nghiep";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 100;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "co_quan";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 100;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "CMT";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 30;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ma_quocgia";
				tableColumn14.DataType = DbType.Int16;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "dien_thoai";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 50;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "email";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "Dan_Toc";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ten_diachinh";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 100;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "id_benhnhan";
				tableColumn19.DataType = DbType.Int64;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = false;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "ma_luotkham";
				tableColumn20.DataType = DbType.AnsiString;
				tableColumn20.MaxLength = 20;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = false;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "id_doituong_kcb";
				tableColumn21.DataType = DbType.Int16;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = false;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "tthai_chuyenden";
				tableColumn22.DataType = DbType.Byte;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "tthai_chuyendi";
				tableColumn23.DataType = DbType.Byte;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "id_benhvien_den";
				tableColumn24.DataType = DbType.Int16;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "id_benhvien_di";
				tableColumn25.DataType = DbType.Int16;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ten_noichuyenden";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 200;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = false;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ten_noichuyendi";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 200;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = false;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "nguoi_lienhe";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 100;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "dienthoai_lienhe";
				tableColumn29.DataType = DbType.AnsiString;
				tableColumn29.MaxLength = 20;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "diachi_lienhe";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 255;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "mathe_bhyt";
				tableColumn31.DataType = DbType.AnsiString;
				tableColumn31.MaxLength = 30;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "ngaybatdau_bhyt";
				tableColumn32.DataType = DbType.DateTime;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "ngayketthuc_bhyt";
				tableColumn33.DataType = DbType.DateTime;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "noicap_bhyt";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 100;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "ma_kcbbd";
				tableColumn35.DataType = DbType.AnsiString;
				tableColumn35.MaxLength = 5;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "ma_doituong_bhyt";
				tableColumn36.DataType = DbType.AnsiString;
				tableColumn36.MaxLength = 20;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "ngay_thanhtoan";
				tableColumn37.DataType = DbType.DateTime;
				tableColumn37.MaxLength = 0;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "ma_quyenloi";
				tableColumn38.DataType = DbType.Int32;
				tableColumn38.MaxLength = 0;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "ma_noicap_bhyt";
				tableColumn39.DataType = DbType.AnsiString;
				tableColumn39.MaxLength = 20;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "ngay_tiepdon";
				tableColumn40.DataType = DbType.DateTime;
				tableColumn40.MaxLength = 0;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = false;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "trangthai_noitru";
				tableColumn41.DataType = DbType.Byte;
				tableColumn41.MaxLength = 0;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = false;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "trangthai_ngoaitru";
				tableColumn42.DataType = DbType.Byte;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ptram_bhyt";
				tableColumn43.DataType = DbType.Decimal;
				tableColumn43.MaxLength = 0;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "mathe_bhyt_full";
				tableColumn44.DataType = DbType.AnsiString;
				tableColumn44.MaxLength = 55;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "Locked";
				tableColumn45.DataType = DbType.Byte;
				tableColumn45.MaxLength = 0;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = false;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "ngay_ketthuc";
				tableColumn46.DataType = DbType.DateTime;
				tableColumn46.MaxLength = 0;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "id_khoatiepnhan";
				tableColumn47.DataType = DbType.Int16;
				tableColumn47.MaxLength = 0;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "luong_coban";
				tableColumn48.DataType = DbType.Currency;
				tableColumn48.MaxLength = 0;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "nguoi_tao";
				tableColumn49.DataType = DbType.String;
				tableColumn49.MaxLength = 30;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = false;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "ngay_tao";
				tableColumn50.DataType = DbType.DateTime;
				tableColumn50.MaxLength = 0;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = false;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "nguoi_sua";
				tableColumn51.DataType = DbType.String;
				tableColumn51.MaxLength = 30;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "ngay_sua";
				tableColumn52.DataType = DbType.DateTime;
				tableColumn52.MaxLength = 0;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "trangthai_capcuu";
				tableColumn53.DataType = DbType.Int32;
				tableColumn53.MaxLength = 0;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "trieu_chung";
				tableColumn54.DataType = DbType.String;
				tableColumn54.MaxLength = 255;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "dung_tuyen";
				tableColumn55.DataType = DbType.Byte;
				tableColumn55.MaxLength = 0;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "mabenh_chinh";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 10;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "mabenh_phu";
				tableColumn57.DataType = DbType.String;
				tableColumn57.MaxLength = 50;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "hienthi_baocao";
				tableColumn58.DataType = DbType.Byte;
				tableColumn58.MaxLength = 0;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = false;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "so_benh_an";
				tableColumn59.DataType = DbType.String;
				tableColumn59.MaxLength = 50;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "songay_dieutri";
				tableColumn60.DataType = DbType.Int32;
				tableColumn60.MaxLength = 0;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "ptram_bhyt_goc";
				tableColumn61.DataType = DbType.Decimal;
				tableColumn61.MaxLength = 0;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = true;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "giay_bhyt";
				tableColumn62.DataType = DbType.Byte;
				tableColumn62.MaxLength = 0;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "madtuong_sinhsong";
				tableColumn63.DataType = DbType.String;
				tableColumn63.MaxLength = 10;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "ma_doituong_kcb";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 10;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "noitru";
				tableColumn65.DataType = DbType.Byte;
				tableColumn65.MaxLength = 0;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = true;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "KHOA_TIEPNHAN";
				tableColumn66.DataType = DbType.String;
				tableColumn66.MaxLength = 100;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "sngay_tiepdon";
				tableColumn67.DataType = DbType.String;
				tableColumn67.MaxLength = 10;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "Tuoi";
				tableColumn68.DataType = DbType.Int32;
				tableColumn68.MaxLength = 0;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "ma_khoa_thuchien";
				tableColumn69.DataType = DbType.String;
				tableColumn69.MaxLength = 10;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "ten_doituong_kcb";
				tableColumn70.DataType = DbType.String;
				tableColumn70.MaxLength = 100;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "Noicap_KCBBD";
				tableColumn71.DataType = DbType.AnsiString;
				tableColumn71.MaxLength = 25;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = true;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "id_loaidoituong_kcb";
				tableColumn72.DataType = DbType.Byte;
				tableColumn72.MaxLength = 0;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = true;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "BHYT";
				tableColumn73.DataType = DbType.String;
				tableColumn73.MaxLength = 50;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "ten_kcbbd";
				tableColumn74.DataType = DbType.String;
				tableColumn74.MaxLength = 100;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "chan_doan";
				tableColumn75.DataType = DbType.String;
				tableColumn75.MaxLength = 500;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "STT";
				tableColumn76.DataType = DbType.Int64;
				tableColumn76.MaxLength = 0;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				table.Columns.Add(tableColumn76);
				RecordBase<VTimkiemThongtinTiepdon>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("V_TIMKIEM_THONGTIN_TIEPDON", table);
			}
		}

		// Token: 0x06004619 RID: 17945 RVA: 0x00117C60 File Offset: 0x00115E60
		public static Query CreateQuery()
		{
			return new Query(VTimkiemThongtinTiepdon.Schema);
		}

		// Token: 0x0600461A RID: 17946 RVA: 0x00117C7C File Offset: 0x00115E7C
		public VTimkiemThongtinTiepdon()
		{
			VTimkiemThongtinTiepdon.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600461B RID: 17947 RVA: 0x00117C9C File Offset: 0x00115E9C
		public VTimkiemThongtinTiepdon(bool useDatabaseDefaults)
		{
			VTimkiemThongtinTiepdon.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600461C RID: 17948 RVA: 0x00117CD0 File Offset: 0x00115ED0
		public VTimkiemThongtinTiepdon(object keyID)
		{
			VTimkiemThongtinTiepdon.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600461D RID: 17949 RVA: 0x00117CE9 File Offset: 0x00115EE9
		public VTimkiemThongtinTiepdon(string columnName, object columnValue)
		{
			VTimkiemThongtinTiepdon.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001803 RID: 6147
		// (get) Token: 0x0600461E RID: 17950 RVA: 0x00117D04 File Offset: 0x00115F04
		// (set) Token: 0x0600461F RID: 17951 RVA: 0x00117D21 File Offset: 0x00115F21
		[Bindable(true)]
		[XmlAttribute("Chon")]
		public int Chon
		{
			get
			{
				return this.GetColumnValue<int>("CHON");
			}
			set
			{
				base.SetColumnValue("CHON", value);
			}
		}

		// Token: 0x17001804 RID: 6148
		// (get) Token: 0x06004620 RID: 17952 RVA: 0x00117D38 File Offset: 0x00115F38
		// (set) Token: 0x06004621 RID: 17953 RVA: 0x00117D55 File Offset: 0x00115F55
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

		// Token: 0x17001805 RID: 6149
		// (get) Token: 0x06004622 RID: 17954 RVA: 0x00117D68 File Offset: 0x00115F68
		// (set) Token: 0x06004623 RID: 17955 RVA: 0x00117D85 File Offset: 0x00115F85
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

		// Token: 0x17001806 RID: 6150
		// (get) Token: 0x06004624 RID: 17956 RVA: 0x00117D9C File Offset: 0x00115F9C
		// (set) Token: 0x06004625 RID: 17957 RVA: 0x00117DB9 File Offset: 0x00115FB9
		[XmlAttribute("TenBenhnhan")]
		[Bindable(true)]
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

		// Token: 0x17001807 RID: 6151
		// (get) Token: 0x06004626 RID: 17958 RVA: 0x00117DCC File Offset: 0x00115FCC
		// (set) Token: 0x06004627 RID: 17959 RVA: 0x00117DE9 File Offset: 0x00115FE9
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

		// Token: 0x17001808 RID: 6152
		// (get) Token: 0x06004628 RID: 17960 RVA: 0x00117DFC File Offset: 0x00115FFC
		// (set) Token: 0x06004629 RID: 17961 RVA: 0x00117E19 File Offset: 0x00116019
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

		// Token: 0x17001809 RID: 6153
		// (get) Token: 0x0600462A RID: 17962 RVA: 0x00117E2C File Offset: 0x0011602C
		// (set) Token: 0x0600462B RID: 17963 RVA: 0x00117E49 File Offset: 0x00116049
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

		// Token: 0x1700180A RID: 6154
		// (get) Token: 0x0600462C RID: 17964 RVA: 0x00117E5C File Offset: 0x0011605C
		// (set) Token: 0x0600462D RID: 17965 RVA: 0x00117E79 File Offset: 0x00116079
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

		// Token: 0x1700180B RID: 6155
		// (get) Token: 0x0600462E RID: 17966 RVA: 0x00117E8C File Offset: 0x0011608C
		// (set) Token: 0x0600462F RID: 17967 RVA: 0x00117EA9 File Offset: 0x001160A9
		[Bindable(true)]
		[XmlAttribute("NgaySinh")]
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

		// Token: 0x1700180C RID: 6156
		// (get) Token: 0x06004630 RID: 17968 RVA: 0x00117EC0 File Offset: 0x001160C0
		// (set) Token: 0x06004631 RID: 17969 RVA: 0x00117EDD File Offset: 0x001160DD
		[XmlAttribute("NamSinh")]
		[Bindable(true)]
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

		// Token: 0x1700180D RID: 6157
		// (get) Token: 0x06004632 RID: 17970 RVA: 0x00117EF4 File Offset: 0x001160F4
		// (set) Token: 0x06004633 RID: 17971 RVA: 0x00117F11 File Offset: 0x00116111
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

		// Token: 0x1700180E RID: 6158
		// (get) Token: 0x06004634 RID: 17972 RVA: 0x00117F24 File Offset: 0x00116124
		// (set) Token: 0x06004635 RID: 17973 RVA: 0x00117F41 File Offset: 0x00116141
		[Bindable(true)]
		[XmlAttribute("CoQuan")]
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

		// Token: 0x1700180F RID: 6159
		// (get) Token: 0x06004636 RID: 17974 RVA: 0x00117F54 File Offset: 0x00116154
		// (set) Token: 0x06004637 RID: 17975 RVA: 0x00117F71 File Offset: 0x00116171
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

		// Token: 0x17001810 RID: 6160
		// (get) Token: 0x06004638 RID: 17976 RVA: 0x00117F84 File Offset: 0x00116184
		// (set) Token: 0x06004639 RID: 17977 RVA: 0x00117FA1 File Offset: 0x001161A1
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

		// Token: 0x17001811 RID: 6161
		// (get) Token: 0x0600463A RID: 17978 RVA: 0x00117FB8 File Offset: 0x001161B8
		// (set) Token: 0x0600463B RID: 17979 RVA: 0x00117FD5 File Offset: 0x001161D5
		[Bindable(true)]
		[XmlAttribute("DienThoai")]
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

		// Token: 0x17001812 RID: 6162
		// (get) Token: 0x0600463C RID: 17980 RVA: 0x00117FE8 File Offset: 0x001161E8
		// (set) Token: 0x0600463D RID: 17981 RVA: 0x00118005 File Offset: 0x00116205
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

		// Token: 0x17001813 RID: 6163
		// (get) Token: 0x0600463E RID: 17982 RVA: 0x00118018 File Offset: 0x00116218
		// (set) Token: 0x0600463F RID: 17983 RVA: 0x00118035 File Offset: 0x00116235
		[Bindable(true)]
		[XmlAttribute("DanToc")]
		public string DanToc
		{
			get
			{
				return this.GetColumnValue<string>("Dan_Toc");
			}
			set
			{
				base.SetColumnValue("Dan_Toc", value);
			}
		}

		// Token: 0x17001814 RID: 6164
		// (get) Token: 0x06004640 RID: 17984 RVA: 0x00118048 File Offset: 0x00116248
		// (set) Token: 0x06004641 RID: 17985 RVA: 0x00118065 File Offset: 0x00116265
		[XmlAttribute("TenDiachinh")]
		[Bindable(true)]
		public string TenDiachinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_diachinh");
			}
			set
			{
				base.SetColumnValue("ten_diachinh", value);
			}
		}

		// Token: 0x17001815 RID: 6165
		// (get) Token: 0x06004642 RID: 17986 RVA: 0x00118078 File Offset: 0x00116278
		// (set) Token: 0x06004643 RID: 17987 RVA: 0x00118095 File Offset: 0x00116295
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return this.GetColumnValue<long>("id_benhnhan");
			}
			set
			{
				base.SetColumnValue("id_benhnhan", value);
			}
		}

		// Token: 0x17001816 RID: 6166
		// (get) Token: 0x06004644 RID: 17988 RVA: 0x001180AC File Offset: 0x001162AC
		// (set) Token: 0x06004645 RID: 17989 RVA: 0x001180C9 File Offset: 0x001162C9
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

		// Token: 0x17001817 RID: 6167
		// (get) Token: 0x06004646 RID: 17990 RVA: 0x001180DC File Offset: 0x001162DC
		// (set) Token: 0x06004647 RID: 17991 RVA: 0x001180F9 File Offset: 0x001162F9
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short IdDoituongKcb
		{
			get
			{
				return this.GetColumnValue<short>("id_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_doituong_kcb", value);
			}
		}

		// Token: 0x17001818 RID: 6168
		// (get) Token: 0x06004648 RID: 17992 RVA: 0x00118110 File Offset: 0x00116310
		// (set) Token: 0x06004649 RID: 17993 RVA: 0x0011812D File Offset: 0x0011632D
		[XmlAttribute("TthaiChuyenden")]
		[Bindable(true)]
		public byte? TthaiChuyenden
		{
			get
			{
				return this.GetColumnValue<byte?>("tthai_chuyenden");
			}
			set
			{
				base.SetColumnValue("tthai_chuyenden", value);
			}
		}

		// Token: 0x17001819 RID: 6169
		// (get) Token: 0x0600464A RID: 17994 RVA: 0x00118144 File Offset: 0x00116344
		// (set) Token: 0x0600464B RID: 17995 RVA: 0x00118161 File Offset: 0x00116361
		[XmlAttribute("TthaiChuyendi")]
		[Bindable(true)]
		public byte? TthaiChuyendi
		{
			get
			{
				return this.GetColumnValue<byte?>("tthai_chuyendi");
			}
			set
			{
				base.SetColumnValue("tthai_chuyendi", value);
			}
		}

		// Token: 0x1700181A RID: 6170
		// (get) Token: 0x0600464C RID: 17996 RVA: 0x00118178 File Offset: 0x00116378
		// (set) Token: 0x0600464D RID: 17997 RVA: 0x00118195 File Offset: 0x00116395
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

		// Token: 0x1700181B RID: 6171
		// (get) Token: 0x0600464E RID: 17998 RVA: 0x001181AC File Offset: 0x001163AC
		// (set) Token: 0x0600464F RID: 17999 RVA: 0x001181C9 File Offset: 0x001163C9
		[Bindable(true)]
		[XmlAttribute("IdBenhvienDi")]
		public short? IdBenhvienDi
		{
			get
			{
				return this.GetColumnValue<short?>("id_benhvien_di");
			}
			set
			{
				base.SetColumnValue("id_benhvien_di", value);
			}
		}

		// Token: 0x1700181C RID: 6172
		// (get) Token: 0x06004650 RID: 18000 RVA: 0x001181E0 File Offset: 0x001163E0
		// (set) Token: 0x06004651 RID: 18001 RVA: 0x001181FD File Offset: 0x001163FD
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

		// Token: 0x1700181D RID: 6173
		// (get) Token: 0x06004652 RID: 18002 RVA: 0x00118210 File Offset: 0x00116410
		// (set) Token: 0x06004653 RID: 18003 RVA: 0x0011822D File Offset: 0x0011642D
		[Bindable(true)]
		[XmlAttribute("TenNoichuyendi")]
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

		// Token: 0x1700181E RID: 6174
		// (get) Token: 0x06004654 RID: 18004 RVA: 0x00118240 File Offset: 0x00116440
		// (set) Token: 0x06004655 RID: 18005 RVA: 0x0011825D File Offset: 0x0011645D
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

		// Token: 0x1700181F RID: 6175
		// (get) Token: 0x06004656 RID: 18006 RVA: 0x00118270 File Offset: 0x00116470
		// (set) Token: 0x06004657 RID: 18007 RVA: 0x0011828D File Offset: 0x0011648D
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

		// Token: 0x17001820 RID: 6176
		// (get) Token: 0x06004658 RID: 18008 RVA: 0x001182A0 File Offset: 0x001164A0
		// (set) Token: 0x06004659 RID: 18009 RVA: 0x001182BD File Offset: 0x001164BD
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

		// Token: 0x17001821 RID: 6177
		// (get) Token: 0x0600465A RID: 18010 RVA: 0x001182D0 File Offset: 0x001164D0
		// (set) Token: 0x0600465B RID: 18011 RVA: 0x001182ED File Offset: 0x001164ED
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

		// Token: 0x17001822 RID: 6178
		// (get) Token: 0x0600465C RID: 18012 RVA: 0x00118300 File Offset: 0x00116500
		// (set) Token: 0x0600465D RID: 18013 RVA: 0x0011831D File Offset: 0x0011651D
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

		// Token: 0x17001823 RID: 6179
		// (get) Token: 0x0600465E RID: 18014 RVA: 0x00118334 File Offset: 0x00116534
		// (set) Token: 0x0600465F RID: 18015 RVA: 0x00118351 File Offset: 0x00116551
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

		// Token: 0x17001824 RID: 6180
		// (get) Token: 0x06004660 RID: 18016 RVA: 0x00118368 File Offset: 0x00116568
		// (set) Token: 0x06004661 RID: 18017 RVA: 0x00118385 File Offset: 0x00116585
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

		// Token: 0x17001825 RID: 6181
		// (get) Token: 0x06004662 RID: 18018 RVA: 0x00118398 File Offset: 0x00116598
		// (set) Token: 0x06004663 RID: 18019 RVA: 0x001183B5 File Offset: 0x001165B5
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

		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x06004664 RID: 18020 RVA: 0x001183C8 File Offset: 0x001165C8
		// (set) Token: 0x06004665 RID: 18021 RVA: 0x001183E5 File Offset: 0x001165E5
		[XmlAttribute("MaDoituongBhyt")]
		[Bindable(true)]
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

		// Token: 0x17001827 RID: 6183
		// (get) Token: 0x06004666 RID: 18022 RVA: 0x001183F8 File Offset: 0x001165F8
		// (set) Token: 0x06004667 RID: 18023 RVA: 0x00118415 File Offset: 0x00116615
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_thanhtoan");
			}
			set
			{
				base.SetColumnValue("ngay_thanhtoan", value);
			}
		}

		// Token: 0x17001828 RID: 6184
		// (get) Token: 0x06004668 RID: 18024 RVA: 0x0011842C File Offset: 0x0011662C
		// (set) Token: 0x06004669 RID: 18025 RVA: 0x00118449 File Offset: 0x00116649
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

		// Token: 0x17001829 RID: 6185
		// (get) Token: 0x0600466A RID: 18026 RVA: 0x00118460 File Offset: 0x00116660
		// (set) Token: 0x0600466B RID: 18027 RVA: 0x0011847D File Offset: 0x0011667D
		[Bindable(true)]
		[XmlAttribute("MaNoicapBhyt")]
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

		// Token: 0x1700182A RID: 6186
		// (get) Token: 0x0600466C RID: 18028 RVA: 0x00118490 File Offset: 0x00116690
		// (set) Token: 0x0600466D RID: 18029 RVA: 0x001184AD File Offset: 0x001166AD
		[XmlAttribute("NgayTiepdon")]
		[Bindable(true)]
		public DateTime NgayTiepdon
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_tiepdon");
			}
			set
			{
				base.SetColumnValue("ngay_tiepdon", value);
			}
		}

		// Token: 0x1700182B RID: 6187
		// (get) Token: 0x0600466E RID: 18030 RVA: 0x001184C4 File Offset: 0x001166C4
		// (set) Token: 0x0600466F RID: 18031 RVA: 0x001184E1 File Offset: 0x001166E1
		[Bindable(true)]
		[XmlAttribute("TrangthaiNoitru")]
		public byte TrangthaiNoitru
		{
			get
			{
				return this.GetColumnValue<byte>("trangthai_noitru");
			}
			set
			{
				base.SetColumnValue("trangthai_noitru", value);
			}
		}

		// Token: 0x1700182C RID: 6188
		// (get) Token: 0x06004670 RID: 18032 RVA: 0x001184F8 File Offset: 0x001166F8
		// (set) Token: 0x06004671 RID: 18033 RVA: 0x00118515 File Offset: 0x00116715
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

		// Token: 0x1700182D RID: 6189
		// (get) Token: 0x06004672 RID: 18034 RVA: 0x0011852C File Offset: 0x0011672C
		// (set) Token: 0x06004673 RID: 18035 RVA: 0x00118549 File Offset: 0x00116749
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

		// Token: 0x1700182E RID: 6190
		// (get) Token: 0x06004674 RID: 18036 RVA: 0x00118560 File Offset: 0x00116760
		// (set) Token: 0x06004675 RID: 18037 RVA: 0x0011857D File Offset: 0x0011677D
		[Bindable(true)]
		[XmlAttribute("MatheBhytFull")]
		public string MatheBhytFull
		{
			get
			{
				return this.GetColumnValue<string>("mathe_bhyt_full");
			}
			set
			{
				base.SetColumnValue("mathe_bhyt_full", value);
			}
		}

		// Token: 0x1700182F RID: 6191
		// (get) Token: 0x06004676 RID: 18038 RVA: 0x00118590 File Offset: 0x00116790
		// (set) Token: 0x06004677 RID: 18039 RVA: 0x001185AD File Offset: 0x001167AD
		[Bindable(true)]
		[XmlAttribute("Locked")]
		public byte Locked
		{
			get
			{
				return this.GetColumnValue<byte>("Locked");
			}
			set
			{
				base.SetColumnValue("Locked", value);
			}
		}

		// Token: 0x17001830 RID: 6192
		// (get) Token: 0x06004678 RID: 18040 RVA: 0x001185C4 File Offset: 0x001167C4
		// (set) Token: 0x06004679 RID: 18041 RVA: 0x001185E1 File Offset: 0x001167E1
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

		// Token: 0x17001831 RID: 6193
		// (get) Token: 0x0600467A RID: 18042 RVA: 0x001185F8 File Offset: 0x001167F8
		// (set) Token: 0x0600467B RID: 18043 RVA: 0x00118615 File Offset: 0x00116815
		[XmlAttribute("IdKhoatiepnhan")]
		[Bindable(true)]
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

		// Token: 0x17001832 RID: 6194
		// (get) Token: 0x0600467C RID: 18044 RVA: 0x0011862C File Offset: 0x0011682C
		// (set) Token: 0x0600467D RID: 18045 RVA: 0x00118649 File Offset: 0x00116849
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

		// Token: 0x17001833 RID: 6195
		// (get) Token: 0x0600467E RID: 18046 RVA: 0x00118660 File Offset: 0x00116860
		// (set) Token: 0x0600467F RID: 18047 RVA: 0x0011867D File Offset: 0x0011687D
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

		// Token: 0x17001834 RID: 6196
		// (get) Token: 0x06004680 RID: 18048 RVA: 0x00118690 File Offset: 0x00116890
		// (set) Token: 0x06004681 RID: 18049 RVA: 0x001186AD File Offset: 0x001168AD
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_tao");
			}
			set
			{
				base.SetColumnValue("ngay_tao", value);
			}
		}

		// Token: 0x17001835 RID: 6197
		// (get) Token: 0x06004682 RID: 18050 RVA: 0x001186C4 File Offset: 0x001168C4
		// (set) Token: 0x06004683 RID: 18051 RVA: 0x001186E1 File Offset: 0x001168E1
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

		// Token: 0x17001836 RID: 6198
		// (get) Token: 0x06004684 RID: 18052 RVA: 0x001186F4 File Offset: 0x001168F4
		// (set) Token: 0x06004685 RID: 18053 RVA: 0x00118711 File Offset: 0x00116911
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

		// Token: 0x17001837 RID: 6199
		// (get) Token: 0x06004686 RID: 18054 RVA: 0x00118728 File Offset: 0x00116928
		// (set) Token: 0x06004687 RID: 18055 RVA: 0x00118745 File Offset: 0x00116945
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

		// Token: 0x17001838 RID: 6200
		// (get) Token: 0x06004688 RID: 18056 RVA: 0x0011875C File Offset: 0x0011695C
		// (set) Token: 0x06004689 RID: 18057 RVA: 0x00118779 File Offset: 0x00116979
		[Bindable(true)]
		[XmlAttribute("TrieuChung")]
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

		// Token: 0x17001839 RID: 6201
		// (get) Token: 0x0600468A RID: 18058 RVA: 0x0011878C File Offset: 0x0011698C
		// (set) Token: 0x0600468B RID: 18059 RVA: 0x001187A9 File Offset: 0x001169A9
		[Bindable(true)]
		[XmlAttribute("DungTuyen")]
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

		// Token: 0x1700183A RID: 6202
		// (get) Token: 0x0600468C RID: 18060 RVA: 0x001187C0 File Offset: 0x001169C0
		// (set) Token: 0x0600468D RID: 18061 RVA: 0x001187DD File Offset: 0x001169DD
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

		// Token: 0x1700183B RID: 6203
		// (get) Token: 0x0600468E RID: 18062 RVA: 0x001187F0 File Offset: 0x001169F0
		// (set) Token: 0x0600468F RID: 18063 RVA: 0x0011880D File Offset: 0x00116A0D
		[Bindable(true)]
		[XmlAttribute("MabenhPhu")]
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

		// Token: 0x1700183C RID: 6204
		// (get) Token: 0x06004690 RID: 18064 RVA: 0x00118820 File Offset: 0x00116A20
		// (set) Token: 0x06004691 RID: 18065 RVA: 0x0011883D File Offset: 0x00116A3D
		[XmlAttribute("HienthiBaocao")]
		[Bindable(true)]
		public byte HienthiBaocao
		{
			get
			{
				return this.GetColumnValue<byte>("hienthi_baocao");
			}
			set
			{
				base.SetColumnValue("hienthi_baocao", value);
			}
		}

		// Token: 0x1700183D RID: 6205
		// (get) Token: 0x06004692 RID: 18066 RVA: 0x00118854 File Offset: 0x00116A54
		// (set) Token: 0x06004693 RID: 18067 RVA: 0x00118871 File Offset: 0x00116A71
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

		// Token: 0x1700183E RID: 6206
		// (get) Token: 0x06004694 RID: 18068 RVA: 0x00118884 File Offset: 0x00116A84
		// (set) Token: 0x06004695 RID: 18069 RVA: 0x001188A1 File Offset: 0x00116AA1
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

		// Token: 0x1700183F RID: 6207
		// (get) Token: 0x06004696 RID: 18070 RVA: 0x001188B8 File Offset: 0x00116AB8
		// (set) Token: 0x06004697 RID: 18071 RVA: 0x001188D5 File Offset: 0x00116AD5
		[XmlAttribute("PtramBhytGoc")]
		[Bindable(true)]
		public decimal? PtramBhytGoc
		{
			get
			{
				return this.GetColumnValue<decimal?>("ptram_bhyt_goc");
			}
			set
			{
				base.SetColumnValue("ptram_bhyt_goc", value);
			}
		}

		// Token: 0x17001840 RID: 6208
		// (get) Token: 0x06004698 RID: 18072 RVA: 0x001188EC File Offset: 0x00116AEC
		// (set) Token: 0x06004699 RID: 18073 RVA: 0x00118909 File Offset: 0x00116B09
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

		// Token: 0x17001841 RID: 6209
		// (get) Token: 0x0600469A RID: 18074 RVA: 0x00118920 File Offset: 0x00116B20
		// (set) Token: 0x0600469B RID: 18075 RVA: 0x0011893D File Offset: 0x00116B3D
		[XmlAttribute("MadtuongSinhsong")]
		[Bindable(true)]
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

		// Token: 0x17001842 RID: 6210
		// (get) Token: 0x0600469C RID: 18076 RVA: 0x00118950 File Offset: 0x00116B50
		// (set) Token: 0x0600469D RID: 18077 RVA: 0x0011896D File Offset: 0x00116B6D
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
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

		// Token: 0x17001843 RID: 6211
		// (get) Token: 0x0600469E RID: 18078 RVA: 0x00118980 File Offset: 0x00116B80
		// (set) Token: 0x0600469F RID: 18079 RVA: 0x0011899D File Offset: 0x00116B9D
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

		// Token: 0x17001844 RID: 6212
		// (get) Token: 0x060046A0 RID: 18080 RVA: 0x001189B4 File Offset: 0x00116BB4
		// (set) Token: 0x060046A1 RID: 18081 RVA: 0x001189D1 File Offset: 0x00116BD1
		[XmlAttribute("KhoaTiepnhan")]
		[Bindable(true)]
		public string KhoaTiepnhan
		{
			get
			{
				return this.GetColumnValue<string>("KHOA_TIEPNHAN");
			}
			set
			{
				base.SetColumnValue("KHOA_TIEPNHAN", value);
			}
		}

		// Token: 0x17001845 RID: 6213
		// (get) Token: 0x060046A2 RID: 18082 RVA: 0x001189E4 File Offset: 0x00116BE4
		// (set) Token: 0x060046A3 RID: 18083 RVA: 0x00118A01 File Offset: 0x00116C01
		[XmlAttribute("SngayTiepdon")]
		[Bindable(true)]
		public string SngayTiepdon
		{
			get
			{
				return this.GetColumnValue<string>("sngay_tiepdon");
			}
			set
			{
				base.SetColumnValue("sngay_tiepdon", value);
			}
		}

		// Token: 0x17001846 RID: 6214
		// (get) Token: 0x060046A4 RID: 18084 RVA: 0x00118A14 File Offset: 0x00116C14
		// (set) Token: 0x060046A5 RID: 18085 RVA: 0x00118A31 File Offset: 0x00116C31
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

		// Token: 0x17001847 RID: 6215
		// (get) Token: 0x060046A6 RID: 18086 RVA: 0x00118A48 File Offset: 0x00116C48
		// (set) Token: 0x060046A7 RID: 18087 RVA: 0x00118A65 File Offset: 0x00116C65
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

		// Token: 0x17001848 RID: 6216
		// (get) Token: 0x060046A8 RID: 18088 RVA: 0x00118A78 File Offset: 0x00116C78
		// (set) Token: 0x060046A9 RID: 18089 RVA: 0x00118A95 File Offset: 0x00116C95
		[Bindable(true)]
		[XmlAttribute("TenDoituongKcb")]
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

		// Token: 0x17001849 RID: 6217
		// (get) Token: 0x060046AA RID: 18090 RVA: 0x00118AA8 File Offset: 0x00116CA8
		// (set) Token: 0x060046AB RID: 18091 RVA: 0x00118AC5 File Offset: 0x00116CC5
		[XmlAttribute("NoicapKcbbd")]
		[Bindable(true)]
		public string NoicapKcbbd
		{
			get
			{
				return this.GetColumnValue<string>("Noicap_KCBBD");
			}
			set
			{
				base.SetColumnValue("Noicap_KCBBD", value);
			}
		}

		// Token: 0x1700184A RID: 6218
		// (get) Token: 0x060046AC RID: 18092 RVA: 0x00118AD8 File Offset: 0x00116CD8
		// (set) Token: 0x060046AD RID: 18093 RVA: 0x00118AF5 File Offset: 0x00116CF5
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
		public byte? IdLoaidoituongKcb
		{
			get
			{
				return this.GetColumnValue<byte?>("id_loaidoituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_loaidoituong_kcb", value);
			}
		}

		// Token: 0x1700184B RID: 6219
		// (get) Token: 0x060046AE RID: 18094 RVA: 0x00118B0C File Offset: 0x00116D0C
		// (set) Token: 0x060046AF RID: 18095 RVA: 0x00118B29 File Offset: 0x00116D29
		[XmlAttribute("Bhyt")]
		[Bindable(true)]
		public string Bhyt
		{
			get
			{
				return this.GetColumnValue<string>("BHYT");
			}
			set
			{
				base.SetColumnValue("BHYT", value);
			}
		}

		// Token: 0x1700184C RID: 6220
		// (get) Token: 0x060046B0 RID: 18096 RVA: 0x00118B3C File Offset: 0x00116D3C
		// (set) Token: 0x060046B1 RID: 18097 RVA: 0x00118B59 File Offset: 0x00116D59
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

		// Token: 0x1700184D RID: 6221
		// (get) Token: 0x060046B2 RID: 18098 RVA: 0x00118B6C File Offset: 0x00116D6C
		// (set) Token: 0x060046B3 RID: 18099 RVA: 0x00118B89 File Offset: 0x00116D89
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

		// Token: 0x1700184E RID: 6222
		// (get) Token: 0x060046B4 RID: 18100 RVA: 0x00118B9C File Offset: 0x00116D9C
		// (set) Token: 0x060046B5 RID: 18101 RVA: 0x00118BB9 File Offset: 0x00116DB9
		[Bindable(true)]
		[XmlAttribute("Stt")]
		public long? Stt
		{
			get
			{
				return this.GetColumnValue<long?>("STT");
			}
			set
			{
				base.SetColumnValue("STT", value);
			}
		}

		// Token: 0x060046B6 RID: 18102 RVA: 0x00118BD0 File Offset: 0x00116DD0
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x060046B7 RID: 18103 RVA: 0x00118BEC File Offset: 0x00116DEC
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000242 RID: 578
		public struct Columns
		{
			// Token: 0x04000EC8 RID: 3784
			public static string Chon = "CHON";

			// Token: 0x04000EC9 RID: 3785
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x04000ECA RID: 3786
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x04000ECB RID: 3787
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04000ECC RID: 3788
			public static string DiaChi = "dia_chi";

			// Token: 0x04000ECD RID: 3789
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x04000ECE RID: 3790
			public static string MaTinhThanhpho = "ma_tinh_thanhpho";

			// Token: 0x04000ECF RID: 3791
			public static string MaQuanhuyen = "ma_quanhuyen";

			// Token: 0x04000ED0 RID: 3792
			public static string NgaySinh = "ngay_sinh";

			// Token: 0x04000ED1 RID: 3793
			public static string NamSinh = "nam_sinh";

			// Token: 0x04000ED2 RID: 3794
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x04000ED3 RID: 3795
			public static string CoQuan = "co_quan";

			// Token: 0x04000ED4 RID: 3796
			public static string Cmt = "CMT";

			// Token: 0x04000ED5 RID: 3797
			public static string MaQuocgia = "ma_quocgia";

			// Token: 0x04000ED6 RID: 3798
			public static string DienThoai = "dien_thoai";

			// Token: 0x04000ED7 RID: 3799
			public static string Email = "email";

			// Token: 0x04000ED8 RID: 3800
			public static string DanToc = "Dan_Toc";

			// Token: 0x04000ED9 RID: 3801
			public static string TenDiachinh = "ten_diachinh";

			// Token: 0x04000EDA RID: 3802
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000EDB RID: 3803
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000EDC RID: 3804
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000EDD RID: 3805
			public static string TthaiChuyenden = "tthai_chuyenden";

			// Token: 0x04000EDE RID: 3806
			public static string TthaiChuyendi = "tthai_chuyendi";

			// Token: 0x04000EDF RID: 3807
			public static string IdBenhvienDen = "id_benhvien_den";

			// Token: 0x04000EE0 RID: 3808
			public static string IdBenhvienDi = "id_benhvien_di";

			// Token: 0x04000EE1 RID: 3809
			public static string TenNoichuyenden = "ten_noichuyenden";

			// Token: 0x04000EE2 RID: 3810
			public static string TenNoichuyendi = "ten_noichuyendi";

			// Token: 0x04000EE3 RID: 3811
			public static string NguoiLienhe = "nguoi_lienhe";

			// Token: 0x04000EE4 RID: 3812
			public static string DienthoaiLienhe = "dienthoai_lienhe";

			// Token: 0x04000EE5 RID: 3813
			public static string DiachiLienhe = "diachi_lienhe";

			// Token: 0x04000EE6 RID: 3814
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000EE7 RID: 3815
			public static string NgaybatdauBhyt = "ngaybatdau_bhyt";

			// Token: 0x04000EE8 RID: 3816
			public static string NgayketthucBhyt = "ngayketthuc_bhyt";

			// Token: 0x04000EE9 RID: 3817
			public static string NoicapBhyt = "noicap_bhyt";

			// Token: 0x04000EEA RID: 3818
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x04000EEB RID: 3819
			public static string MaDoituongBhyt = "ma_doituong_bhyt";

			// Token: 0x04000EEC RID: 3820
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000EED RID: 3821
			public static string MaQuyenloi = "ma_quyenloi";

			// Token: 0x04000EEE RID: 3822
			public static string MaNoicapBhyt = "ma_noicap_bhyt";

			// Token: 0x04000EEF RID: 3823
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x04000EF0 RID: 3824
			public static string TrangthaiNoitru = "trangthai_noitru";

			// Token: 0x04000EF1 RID: 3825
			public static string TrangthaiNgoaitru = "trangthai_ngoaitru";

			// Token: 0x04000EF2 RID: 3826
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000EF3 RID: 3827
			public static string MatheBhytFull = "mathe_bhyt_full";

			// Token: 0x04000EF4 RID: 3828
			public static string Locked = "Locked";

			// Token: 0x04000EF5 RID: 3829
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000EF6 RID: 3830
			public static string IdKhoatiepnhan = "id_khoatiepnhan";

			// Token: 0x04000EF7 RID: 3831
			public static string LuongCoban = "luong_coban";

			// Token: 0x04000EF8 RID: 3832
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000EF9 RID: 3833
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000EFA RID: 3834
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000EFB RID: 3835
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000EFC RID: 3836
			public static string TrangthaiCapcuu = "trangthai_capcuu";

			// Token: 0x04000EFD RID: 3837
			public static string TrieuChung = "trieu_chung";

			// Token: 0x04000EFE RID: 3838
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x04000EFF RID: 3839
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x04000F00 RID: 3840
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x04000F01 RID: 3841
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x04000F02 RID: 3842
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x04000F03 RID: 3843
			public static string SongayDieutri = "songay_dieutri";

			// Token: 0x04000F04 RID: 3844
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04000F05 RID: 3845
			public static string GiayBhyt = "giay_bhyt";

			// Token: 0x04000F06 RID: 3846
			public static string MadtuongSinhsong = "madtuong_sinhsong";

			// Token: 0x04000F07 RID: 3847
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000F08 RID: 3848
			public static string Noitru = "noitru";

			// Token: 0x04000F09 RID: 3849
			public static string KhoaTiepnhan = "KHOA_TIEPNHAN";

			// Token: 0x04000F0A RID: 3850
			public static string SngayTiepdon = "sngay_tiepdon";

			// Token: 0x04000F0B RID: 3851
			public static string Tuoi = "Tuoi";

			// Token: 0x04000F0C RID: 3852
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000F0D RID: 3853
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04000F0E RID: 3854
			public static string NoicapKcbbd = "Noicap_KCBBD";

			// Token: 0x04000F0F RID: 3855
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000F10 RID: 3856
			public static string Bhyt = "BHYT";

			// Token: 0x04000F11 RID: 3857
			public static string TenKcbbd = "ten_kcbbd";

			// Token: 0x04000F12 RID: 3858
			public static string ChanDoan = "chan_doan";

			// Token: 0x04000F13 RID: 3859
			public static string Stt = "STT";
		}
	}
}
