using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002D9 RID: 729
	[Serializable]
	public class VTimkiemThongtinTiepdon : ReadOnlyRecord<VTimkiemThongtinTiepdon>, IReadOnlyRecord
	{
		// Token: 0x06005B62 RID: 23394 RVA: 0x00170A62 File Offset: 0x0016EC62
		protected static void SetSQLProps()
		{
			VTimkiemThongtinTiepdon.GetTableSchema();
		}

		// Token: 0x17001FFC RID: 8188
		// (get) Token: 0x06005B63 RID: 23395 RVA: 0x00170A6C File Offset: 0x0016EC6C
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

		// Token: 0x06005B64 RID: 23396 RVA: 0x00170A9C File Offset: 0x0016EC9C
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

		// Token: 0x06005B65 RID: 23397 RVA: 0x0017286C File Offset: 0x00170A6C
		public static Query CreateQuery()
		{
			return new Query(VTimkiemThongtinTiepdon.Schema);
		}

		// Token: 0x06005B66 RID: 23398 RVA: 0x00172888 File Offset: 0x00170A88
		public VTimkiemThongtinTiepdon()
		{
			VTimkiemThongtinTiepdon.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005B67 RID: 23399 RVA: 0x001728A8 File Offset: 0x00170AA8
		public VTimkiemThongtinTiepdon(bool useDatabaseDefaults)
		{
			VTimkiemThongtinTiepdon.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005B68 RID: 23400 RVA: 0x001728DC File Offset: 0x00170ADC
		public VTimkiemThongtinTiepdon(object keyID)
		{
			VTimkiemThongtinTiepdon.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005B69 RID: 23401 RVA: 0x001728F5 File Offset: 0x00170AF5
		public VTimkiemThongtinTiepdon(string columnName, object columnValue)
		{
			VTimkiemThongtinTiepdon.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001FFD RID: 8189
		// (get) Token: 0x06005B6A RID: 23402 RVA: 0x00172910 File Offset: 0x00170B10
		// (set) Token: 0x06005B6B RID: 23403 RVA: 0x0017292D File Offset: 0x00170B2D
		[XmlAttribute("Chon")]
		[Bindable(true)]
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

		// Token: 0x17001FFE RID: 8190
		// (get) Token: 0x06005B6C RID: 23404 RVA: 0x00172944 File Offset: 0x00170B44
		// (set) Token: 0x06005B6D RID: 23405 RVA: 0x00172961 File Offset: 0x00170B61
		[Bindable(true)]
		[XmlAttribute("GioiTinh")]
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

		// Token: 0x17001FFF RID: 8191
		// (get) Token: 0x06005B6E RID: 23406 RVA: 0x00172974 File Offset: 0x00170B74
		// (set) Token: 0x06005B6F RID: 23407 RVA: 0x00172991 File Offset: 0x00170B91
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

		// Token: 0x17002000 RID: 8192
		// (get) Token: 0x06005B70 RID: 23408 RVA: 0x001729A8 File Offset: 0x00170BA8
		// (set) Token: 0x06005B71 RID: 23409 RVA: 0x001729C5 File Offset: 0x00170BC5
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

		// Token: 0x17002001 RID: 8193
		// (get) Token: 0x06005B72 RID: 23410 RVA: 0x001729D8 File Offset: 0x00170BD8
		// (set) Token: 0x06005B73 RID: 23411 RVA: 0x001729F5 File Offset: 0x00170BF5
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

		// Token: 0x17002002 RID: 8194
		// (get) Token: 0x06005B74 RID: 23412 RVA: 0x00172A08 File Offset: 0x00170C08
		// (set) Token: 0x06005B75 RID: 23413 RVA: 0x00172A25 File Offset: 0x00170C25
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

		// Token: 0x17002003 RID: 8195
		// (get) Token: 0x06005B76 RID: 23414 RVA: 0x00172A38 File Offset: 0x00170C38
		// (set) Token: 0x06005B77 RID: 23415 RVA: 0x00172A55 File Offset: 0x00170C55
		[Bindable(true)]
		[XmlAttribute("MaTinhThanhpho")]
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

		// Token: 0x17002004 RID: 8196
		// (get) Token: 0x06005B78 RID: 23416 RVA: 0x00172A68 File Offset: 0x00170C68
		// (set) Token: 0x06005B79 RID: 23417 RVA: 0x00172A85 File Offset: 0x00170C85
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

		// Token: 0x17002005 RID: 8197
		// (get) Token: 0x06005B7A RID: 23418 RVA: 0x00172A98 File Offset: 0x00170C98
		// (set) Token: 0x06005B7B RID: 23419 RVA: 0x00172AB5 File Offset: 0x00170CB5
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

		// Token: 0x17002006 RID: 8198
		// (get) Token: 0x06005B7C RID: 23420 RVA: 0x00172ACC File Offset: 0x00170CCC
		// (set) Token: 0x06005B7D RID: 23421 RVA: 0x00172AE9 File Offset: 0x00170CE9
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

		// Token: 0x17002007 RID: 8199
		// (get) Token: 0x06005B7E RID: 23422 RVA: 0x00172B00 File Offset: 0x00170D00
		// (set) Token: 0x06005B7F RID: 23423 RVA: 0x00172B1D File Offset: 0x00170D1D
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

		// Token: 0x17002008 RID: 8200
		// (get) Token: 0x06005B80 RID: 23424 RVA: 0x00172B30 File Offset: 0x00170D30
		// (set) Token: 0x06005B81 RID: 23425 RVA: 0x00172B4D File Offset: 0x00170D4D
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

		// Token: 0x17002009 RID: 8201
		// (get) Token: 0x06005B82 RID: 23426 RVA: 0x00172B60 File Offset: 0x00170D60
		// (set) Token: 0x06005B83 RID: 23427 RVA: 0x00172B7D File Offset: 0x00170D7D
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

		// Token: 0x1700200A RID: 8202
		// (get) Token: 0x06005B84 RID: 23428 RVA: 0x00172B90 File Offset: 0x00170D90
		// (set) Token: 0x06005B85 RID: 23429 RVA: 0x00172BAD File Offset: 0x00170DAD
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

		// Token: 0x1700200B RID: 8203
		// (get) Token: 0x06005B86 RID: 23430 RVA: 0x00172BC4 File Offset: 0x00170DC4
		// (set) Token: 0x06005B87 RID: 23431 RVA: 0x00172BE1 File Offset: 0x00170DE1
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

		// Token: 0x1700200C RID: 8204
		// (get) Token: 0x06005B88 RID: 23432 RVA: 0x00172BF4 File Offset: 0x00170DF4
		// (set) Token: 0x06005B89 RID: 23433 RVA: 0x00172C11 File Offset: 0x00170E11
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

		// Token: 0x1700200D RID: 8205
		// (get) Token: 0x06005B8A RID: 23434 RVA: 0x00172C24 File Offset: 0x00170E24
		// (set) Token: 0x06005B8B RID: 23435 RVA: 0x00172C41 File Offset: 0x00170E41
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

		// Token: 0x1700200E RID: 8206
		// (get) Token: 0x06005B8C RID: 23436 RVA: 0x00172C54 File Offset: 0x00170E54
		// (set) Token: 0x06005B8D RID: 23437 RVA: 0x00172C71 File Offset: 0x00170E71
		[Bindable(true)]
		[XmlAttribute("TenDiachinh")]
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

		// Token: 0x1700200F RID: 8207
		// (get) Token: 0x06005B8E RID: 23438 RVA: 0x00172C84 File Offset: 0x00170E84
		// (set) Token: 0x06005B8F RID: 23439 RVA: 0x00172CA1 File Offset: 0x00170EA1
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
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

		// Token: 0x17002010 RID: 8208
		// (get) Token: 0x06005B90 RID: 23440 RVA: 0x00172CB8 File Offset: 0x00170EB8
		// (set) Token: 0x06005B91 RID: 23441 RVA: 0x00172CD5 File Offset: 0x00170ED5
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

		// Token: 0x17002011 RID: 8209
		// (get) Token: 0x06005B92 RID: 23442 RVA: 0x00172CE8 File Offset: 0x00170EE8
		// (set) Token: 0x06005B93 RID: 23443 RVA: 0x00172D05 File Offset: 0x00170F05
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x17002012 RID: 8210
		// (get) Token: 0x06005B94 RID: 23444 RVA: 0x00172D1C File Offset: 0x00170F1C
		// (set) Token: 0x06005B95 RID: 23445 RVA: 0x00172D39 File Offset: 0x00170F39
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

		// Token: 0x17002013 RID: 8211
		// (get) Token: 0x06005B96 RID: 23446 RVA: 0x00172D50 File Offset: 0x00170F50
		// (set) Token: 0x06005B97 RID: 23447 RVA: 0x00172D6D File Offset: 0x00170F6D
		[Bindable(true)]
		[XmlAttribute("TthaiChuyendi")]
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

		// Token: 0x17002014 RID: 8212
		// (get) Token: 0x06005B98 RID: 23448 RVA: 0x00172D84 File Offset: 0x00170F84
		// (set) Token: 0x06005B99 RID: 23449 RVA: 0x00172DA1 File Offset: 0x00170FA1
		[XmlAttribute("IdBenhvienDen")]
		[Bindable(true)]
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

		// Token: 0x17002015 RID: 8213
		// (get) Token: 0x06005B9A RID: 23450 RVA: 0x00172DB8 File Offset: 0x00170FB8
		// (set) Token: 0x06005B9B RID: 23451 RVA: 0x00172DD5 File Offset: 0x00170FD5
		[XmlAttribute("IdBenhvienDi")]
		[Bindable(true)]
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

		// Token: 0x17002016 RID: 8214
		// (get) Token: 0x06005B9C RID: 23452 RVA: 0x00172DEC File Offset: 0x00170FEC
		// (set) Token: 0x06005B9D RID: 23453 RVA: 0x00172E09 File Offset: 0x00171009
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

		// Token: 0x17002017 RID: 8215
		// (get) Token: 0x06005B9E RID: 23454 RVA: 0x00172E1C File Offset: 0x0017101C
		// (set) Token: 0x06005B9F RID: 23455 RVA: 0x00172E39 File Offset: 0x00171039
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

		// Token: 0x17002018 RID: 8216
		// (get) Token: 0x06005BA0 RID: 23456 RVA: 0x00172E4C File Offset: 0x0017104C
		// (set) Token: 0x06005BA1 RID: 23457 RVA: 0x00172E69 File Offset: 0x00171069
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

		// Token: 0x17002019 RID: 8217
		// (get) Token: 0x06005BA2 RID: 23458 RVA: 0x00172E7C File Offset: 0x0017107C
		// (set) Token: 0x06005BA3 RID: 23459 RVA: 0x00172E99 File Offset: 0x00171099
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

		// Token: 0x1700201A RID: 8218
		// (get) Token: 0x06005BA4 RID: 23460 RVA: 0x00172EAC File Offset: 0x001710AC
		// (set) Token: 0x06005BA5 RID: 23461 RVA: 0x00172EC9 File Offset: 0x001710C9
		[Bindable(true)]
		[XmlAttribute("DiachiLienhe")]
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

		// Token: 0x1700201B RID: 8219
		// (get) Token: 0x06005BA6 RID: 23462 RVA: 0x00172EDC File Offset: 0x001710DC
		// (set) Token: 0x06005BA7 RID: 23463 RVA: 0x00172EF9 File Offset: 0x001710F9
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

		// Token: 0x1700201C RID: 8220
		// (get) Token: 0x06005BA8 RID: 23464 RVA: 0x00172F0C File Offset: 0x0017110C
		// (set) Token: 0x06005BA9 RID: 23465 RVA: 0x00172F29 File Offset: 0x00171129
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

		// Token: 0x1700201D RID: 8221
		// (get) Token: 0x06005BAA RID: 23466 RVA: 0x00172F40 File Offset: 0x00171140
		// (set) Token: 0x06005BAB RID: 23467 RVA: 0x00172F5D File Offset: 0x0017115D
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

		// Token: 0x1700201E RID: 8222
		// (get) Token: 0x06005BAC RID: 23468 RVA: 0x00172F74 File Offset: 0x00171174
		// (set) Token: 0x06005BAD RID: 23469 RVA: 0x00172F91 File Offset: 0x00171191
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

		// Token: 0x1700201F RID: 8223
		// (get) Token: 0x06005BAE RID: 23470 RVA: 0x00172FA4 File Offset: 0x001711A4
		// (set) Token: 0x06005BAF RID: 23471 RVA: 0x00172FC1 File Offset: 0x001711C1
		[XmlAttribute("MaKcbbd")]
		[Bindable(true)]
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

		// Token: 0x17002020 RID: 8224
		// (get) Token: 0x06005BB0 RID: 23472 RVA: 0x00172FD4 File Offset: 0x001711D4
		// (set) Token: 0x06005BB1 RID: 23473 RVA: 0x00172FF1 File Offset: 0x001711F1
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

		// Token: 0x17002021 RID: 8225
		// (get) Token: 0x06005BB2 RID: 23474 RVA: 0x00173004 File Offset: 0x00171204
		// (set) Token: 0x06005BB3 RID: 23475 RVA: 0x00173021 File Offset: 0x00171221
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

		// Token: 0x17002022 RID: 8226
		// (get) Token: 0x06005BB4 RID: 23476 RVA: 0x00173038 File Offset: 0x00171238
		// (set) Token: 0x06005BB5 RID: 23477 RVA: 0x00173055 File Offset: 0x00171255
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

		// Token: 0x17002023 RID: 8227
		// (get) Token: 0x06005BB6 RID: 23478 RVA: 0x0017306C File Offset: 0x0017126C
		// (set) Token: 0x06005BB7 RID: 23479 RVA: 0x00173089 File Offset: 0x00171289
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

		// Token: 0x17002024 RID: 8228
		// (get) Token: 0x06005BB8 RID: 23480 RVA: 0x0017309C File Offset: 0x0017129C
		// (set) Token: 0x06005BB9 RID: 23481 RVA: 0x001730B9 File Offset: 0x001712B9
		[Bindable(true)]
		[XmlAttribute("NgayTiepdon")]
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

		// Token: 0x17002025 RID: 8229
		// (get) Token: 0x06005BBA RID: 23482 RVA: 0x001730D0 File Offset: 0x001712D0
		// (set) Token: 0x06005BBB RID: 23483 RVA: 0x001730ED File Offset: 0x001712ED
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

		// Token: 0x17002026 RID: 8230
		// (get) Token: 0x06005BBC RID: 23484 RVA: 0x00173104 File Offset: 0x00171304
		// (set) Token: 0x06005BBD RID: 23485 RVA: 0x00173121 File Offset: 0x00171321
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

		// Token: 0x17002027 RID: 8231
		// (get) Token: 0x06005BBE RID: 23486 RVA: 0x00173138 File Offset: 0x00171338
		// (set) Token: 0x06005BBF RID: 23487 RVA: 0x00173155 File Offset: 0x00171355
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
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

		// Token: 0x17002028 RID: 8232
		// (get) Token: 0x06005BC0 RID: 23488 RVA: 0x0017316C File Offset: 0x0017136C
		// (set) Token: 0x06005BC1 RID: 23489 RVA: 0x00173189 File Offset: 0x00171389
		[XmlAttribute("MatheBhytFull")]
		[Bindable(true)]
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

		// Token: 0x17002029 RID: 8233
		// (get) Token: 0x06005BC2 RID: 23490 RVA: 0x0017319C File Offset: 0x0017139C
		// (set) Token: 0x06005BC3 RID: 23491 RVA: 0x001731B9 File Offset: 0x001713B9
		[XmlAttribute("Locked")]
		[Bindable(true)]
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

		// Token: 0x1700202A RID: 8234
		// (get) Token: 0x06005BC4 RID: 23492 RVA: 0x001731D0 File Offset: 0x001713D0
		// (set) Token: 0x06005BC5 RID: 23493 RVA: 0x001731ED File Offset: 0x001713ED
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

		// Token: 0x1700202B RID: 8235
		// (get) Token: 0x06005BC6 RID: 23494 RVA: 0x00173204 File Offset: 0x00171404
		// (set) Token: 0x06005BC7 RID: 23495 RVA: 0x00173221 File Offset: 0x00171421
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

		// Token: 0x1700202C RID: 8236
		// (get) Token: 0x06005BC8 RID: 23496 RVA: 0x00173238 File Offset: 0x00171438
		// (set) Token: 0x06005BC9 RID: 23497 RVA: 0x00173255 File Offset: 0x00171455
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

		// Token: 0x1700202D RID: 8237
		// (get) Token: 0x06005BCA RID: 23498 RVA: 0x0017326C File Offset: 0x0017146C
		// (set) Token: 0x06005BCB RID: 23499 RVA: 0x00173289 File Offset: 0x00171489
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

		// Token: 0x1700202E RID: 8238
		// (get) Token: 0x06005BCC RID: 23500 RVA: 0x0017329C File Offset: 0x0017149C
		// (set) Token: 0x06005BCD RID: 23501 RVA: 0x001732B9 File Offset: 0x001714B9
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

		// Token: 0x1700202F RID: 8239
		// (get) Token: 0x06005BCE RID: 23502 RVA: 0x001732D0 File Offset: 0x001714D0
		// (set) Token: 0x06005BCF RID: 23503 RVA: 0x001732ED File Offset: 0x001714ED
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

		// Token: 0x17002030 RID: 8240
		// (get) Token: 0x06005BD0 RID: 23504 RVA: 0x00173300 File Offset: 0x00171500
		// (set) Token: 0x06005BD1 RID: 23505 RVA: 0x0017331D File Offset: 0x0017151D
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

		// Token: 0x17002031 RID: 8241
		// (get) Token: 0x06005BD2 RID: 23506 RVA: 0x00173334 File Offset: 0x00171534
		// (set) Token: 0x06005BD3 RID: 23507 RVA: 0x00173351 File Offset: 0x00171551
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

		// Token: 0x17002032 RID: 8242
		// (get) Token: 0x06005BD4 RID: 23508 RVA: 0x00173368 File Offset: 0x00171568
		// (set) Token: 0x06005BD5 RID: 23509 RVA: 0x00173385 File Offset: 0x00171585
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

		// Token: 0x17002033 RID: 8243
		// (get) Token: 0x06005BD6 RID: 23510 RVA: 0x00173398 File Offset: 0x00171598
		// (set) Token: 0x06005BD7 RID: 23511 RVA: 0x001733B5 File Offset: 0x001715B5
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

		// Token: 0x17002034 RID: 8244
		// (get) Token: 0x06005BD8 RID: 23512 RVA: 0x001733CC File Offset: 0x001715CC
		// (set) Token: 0x06005BD9 RID: 23513 RVA: 0x001733E9 File Offset: 0x001715E9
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

		// Token: 0x17002035 RID: 8245
		// (get) Token: 0x06005BDA RID: 23514 RVA: 0x001733FC File Offset: 0x001715FC
		// (set) Token: 0x06005BDB RID: 23515 RVA: 0x00173419 File Offset: 0x00171619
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

		// Token: 0x17002036 RID: 8246
		// (get) Token: 0x06005BDC RID: 23516 RVA: 0x0017342C File Offset: 0x0017162C
		// (set) Token: 0x06005BDD RID: 23517 RVA: 0x00173449 File Offset: 0x00171649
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

		// Token: 0x17002037 RID: 8247
		// (get) Token: 0x06005BDE RID: 23518 RVA: 0x00173460 File Offset: 0x00171660
		// (set) Token: 0x06005BDF RID: 23519 RVA: 0x0017347D File Offset: 0x0017167D
		[Bindable(true)]
		[XmlAttribute("SoBenhAn")]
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

		// Token: 0x17002038 RID: 8248
		// (get) Token: 0x06005BE0 RID: 23520 RVA: 0x00173490 File Offset: 0x00171690
		// (set) Token: 0x06005BE1 RID: 23521 RVA: 0x001734AD File Offset: 0x001716AD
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

		// Token: 0x17002039 RID: 8249
		// (get) Token: 0x06005BE2 RID: 23522 RVA: 0x001734C4 File Offset: 0x001716C4
		// (set) Token: 0x06005BE3 RID: 23523 RVA: 0x001734E1 File Offset: 0x001716E1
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

		// Token: 0x1700203A RID: 8250
		// (get) Token: 0x06005BE4 RID: 23524 RVA: 0x001734F8 File Offset: 0x001716F8
		// (set) Token: 0x06005BE5 RID: 23525 RVA: 0x00173515 File Offset: 0x00171715
		[XmlAttribute("GiayBhyt")]
		[Bindable(true)]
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

		// Token: 0x1700203B RID: 8251
		// (get) Token: 0x06005BE6 RID: 23526 RVA: 0x0017352C File Offset: 0x0017172C
		// (set) Token: 0x06005BE7 RID: 23527 RVA: 0x00173549 File Offset: 0x00171749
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

		// Token: 0x1700203C RID: 8252
		// (get) Token: 0x06005BE8 RID: 23528 RVA: 0x0017355C File Offset: 0x0017175C
		// (set) Token: 0x06005BE9 RID: 23529 RVA: 0x00173579 File Offset: 0x00171779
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

		// Token: 0x1700203D RID: 8253
		// (get) Token: 0x06005BEA RID: 23530 RVA: 0x0017358C File Offset: 0x0017178C
		// (set) Token: 0x06005BEB RID: 23531 RVA: 0x001735A9 File Offset: 0x001717A9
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

		// Token: 0x1700203E RID: 8254
		// (get) Token: 0x06005BEC RID: 23532 RVA: 0x001735C0 File Offset: 0x001717C0
		// (set) Token: 0x06005BED RID: 23533 RVA: 0x001735DD File Offset: 0x001717DD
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

		// Token: 0x1700203F RID: 8255
		// (get) Token: 0x06005BEE RID: 23534 RVA: 0x001735F0 File Offset: 0x001717F0
		// (set) Token: 0x06005BEF RID: 23535 RVA: 0x0017360D File Offset: 0x0017180D
		[Bindable(true)]
		[XmlAttribute("SngayTiepdon")]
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

		// Token: 0x17002040 RID: 8256
		// (get) Token: 0x06005BF0 RID: 23536 RVA: 0x00173620 File Offset: 0x00171820
		// (set) Token: 0x06005BF1 RID: 23537 RVA: 0x0017363D File Offset: 0x0017183D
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

		// Token: 0x17002041 RID: 8257
		// (get) Token: 0x06005BF2 RID: 23538 RVA: 0x00173654 File Offset: 0x00171854
		// (set) Token: 0x06005BF3 RID: 23539 RVA: 0x00173671 File Offset: 0x00171871
		[Bindable(true)]
		[XmlAttribute("MaKhoaThuchien")]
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

		// Token: 0x17002042 RID: 8258
		// (get) Token: 0x06005BF4 RID: 23540 RVA: 0x00173684 File Offset: 0x00171884
		// (set) Token: 0x06005BF5 RID: 23541 RVA: 0x001736A1 File Offset: 0x001718A1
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

		// Token: 0x17002043 RID: 8259
		// (get) Token: 0x06005BF6 RID: 23542 RVA: 0x001736B4 File Offset: 0x001718B4
		// (set) Token: 0x06005BF7 RID: 23543 RVA: 0x001736D1 File Offset: 0x001718D1
		[Bindable(true)]
		[XmlAttribute("NoicapKcbbd")]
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

		// Token: 0x17002044 RID: 8260
		// (get) Token: 0x06005BF8 RID: 23544 RVA: 0x001736E4 File Offset: 0x001718E4
		// (set) Token: 0x06005BF9 RID: 23545 RVA: 0x00173701 File Offset: 0x00171901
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

		// Token: 0x17002045 RID: 8261
		// (get) Token: 0x06005BFA RID: 23546 RVA: 0x00173718 File Offset: 0x00171918
		// (set) Token: 0x06005BFB RID: 23547 RVA: 0x00173735 File Offset: 0x00171935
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

		// Token: 0x17002046 RID: 8262
		// (get) Token: 0x06005BFC RID: 23548 RVA: 0x00173748 File Offset: 0x00171948
		// (set) Token: 0x06005BFD RID: 23549 RVA: 0x00173765 File Offset: 0x00171965
		[Bindable(true)]
		[XmlAttribute("TenKcbbd")]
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

		// Token: 0x17002047 RID: 8263
		// (get) Token: 0x06005BFE RID: 23550 RVA: 0x00173778 File Offset: 0x00171978
		// (set) Token: 0x06005BFF RID: 23551 RVA: 0x00173795 File Offset: 0x00171995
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

		// Token: 0x17002048 RID: 8264
		// (get) Token: 0x06005C00 RID: 23552 RVA: 0x001737A8 File Offset: 0x001719A8
		// (set) Token: 0x06005C01 RID: 23553 RVA: 0x001737C5 File Offset: 0x001719C5
		[XmlAttribute("Stt")]
		[Bindable(true)]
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

		// Token: 0x06005C02 RID: 23554 RVA: 0x001737DC File Offset: 0x001719DC
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06005C03 RID: 23555 RVA: 0x001737F8 File Offset: 0x001719F8
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002DA RID: 730
		public struct Columns
		{
			// Token: 0x04001302 RID: 4866
			public static string Chon = "CHON";

			// Token: 0x04001303 RID: 4867
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x04001304 RID: 4868
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x04001305 RID: 4869
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04001306 RID: 4870
			public static string DiaChi = "dia_chi";

			// Token: 0x04001307 RID: 4871
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x04001308 RID: 4872
			public static string MaTinhThanhpho = "ma_tinh_thanhpho";

			// Token: 0x04001309 RID: 4873
			public static string MaQuanhuyen = "ma_quanhuyen";

			// Token: 0x0400130A RID: 4874
			public static string NgaySinh = "ngay_sinh";

			// Token: 0x0400130B RID: 4875
			public static string NamSinh = "nam_sinh";

			// Token: 0x0400130C RID: 4876
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x0400130D RID: 4877
			public static string CoQuan = "co_quan";

			// Token: 0x0400130E RID: 4878
			public static string Cmt = "CMT";

			// Token: 0x0400130F RID: 4879
			public static string MaQuocgia = "ma_quocgia";

			// Token: 0x04001310 RID: 4880
			public static string DienThoai = "dien_thoai";

			// Token: 0x04001311 RID: 4881
			public static string Email = "email";

			// Token: 0x04001312 RID: 4882
			public static string DanToc = "Dan_Toc";

			// Token: 0x04001313 RID: 4883
			public static string TenDiachinh = "ten_diachinh";

			// Token: 0x04001314 RID: 4884
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04001315 RID: 4885
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04001316 RID: 4886
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04001317 RID: 4887
			public static string TthaiChuyenden = "tthai_chuyenden";

			// Token: 0x04001318 RID: 4888
			public static string TthaiChuyendi = "tthai_chuyendi";

			// Token: 0x04001319 RID: 4889
			public static string IdBenhvienDen = "id_benhvien_den";

			// Token: 0x0400131A RID: 4890
			public static string IdBenhvienDi = "id_benhvien_di";

			// Token: 0x0400131B RID: 4891
			public static string TenNoichuyenden = "ten_noichuyenden";

			// Token: 0x0400131C RID: 4892
			public static string TenNoichuyendi = "ten_noichuyendi";

			// Token: 0x0400131D RID: 4893
			public static string NguoiLienhe = "nguoi_lienhe";

			// Token: 0x0400131E RID: 4894
			public static string DienthoaiLienhe = "dienthoai_lienhe";

			// Token: 0x0400131F RID: 4895
			public static string DiachiLienhe = "diachi_lienhe";

			// Token: 0x04001320 RID: 4896
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04001321 RID: 4897
			public static string NgaybatdauBhyt = "ngaybatdau_bhyt";

			// Token: 0x04001322 RID: 4898
			public static string NgayketthucBhyt = "ngayketthuc_bhyt";

			// Token: 0x04001323 RID: 4899
			public static string NoicapBhyt = "noicap_bhyt";

			// Token: 0x04001324 RID: 4900
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x04001325 RID: 4901
			public static string MaDoituongBhyt = "ma_doituong_bhyt";

			// Token: 0x04001326 RID: 4902
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04001327 RID: 4903
			public static string MaQuyenloi = "ma_quyenloi";

			// Token: 0x04001328 RID: 4904
			public static string MaNoicapBhyt = "ma_noicap_bhyt";

			// Token: 0x04001329 RID: 4905
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x0400132A RID: 4906
			public static string TrangthaiNoitru = "trangthai_noitru";

			// Token: 0x0400132B RID: 4907
			public static string TrangthaiNgoaitru = "trangthai_ngoaitru";

			// Token: 0x0400132C RID: 4908
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x0400132D RID: 4909
			public static string MatheBhytFull = "mathe_bhyt_full";

			// Token: 0x0400132E RID: 4910
			public static string Locked = "Locked";

			// Token: 0x0400132F RID: 4911
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04001330 RID: 4912
			public static string IdKhoatiepnhan = "id_khoatiepnhan";

			// Token: 0x04001331 RID: 4913
			public static string LuongCoban = "luong_coban";

			// Token: 0x04001332 RID: 4914
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04001333 RID: 4915
			public static string NgayTao = "ngay_tao";

			// Token: 0x04001334 RID: 4916
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04001335 RID: 4917
			public static string NgaySua = "ngay_sua";

			// Token: 0x04001336 RID: 4918
			public static string TrangthaiCapcuu = "trangthai_capcuu";

			// Token: 0x04001337 RID: 4919
			public static string TrieuChung = "trieu_chung";

			// Token: 0x04001338 RID: 4920
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x04001339 RID: 4921
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x0400133A RID: 4922
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x0400133B RID: 4923
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x0400133C RID: 4924
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x0400133D RID: 4925
			public static string SongayDieutri = "songay_dieutri";

			// Token: 0x0400133E RID: 4926
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x0400133F RID: 4927
			public static string GiayBhyt = "giay_bhyt";

			// Token: 0x04001340 RID: 4928
			public static string MadtuongSinhsong = "madtuong_sinhsong";

			// Token: 0x04001341 RID: 4929
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04001342 RID: 4930
			public static string Noitru = "noitru";

			// Token: 0x04001343 RID: 4931
			public static string KhoaTiepnhan = "KHOA_TIEPNHAN";

			// Token: 0x04001344 RID: 4932
			public static string SngayTiepdon = "sngay_tiepdon";

			// Token: 0x04001345 RID: 4933
			public static string Tuoi = "Tuoi";

			// Token: 0x04001346 RID: 4934
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04001347 RID: 4935
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04001348 RID: 4936
			public static string NoicapKcbbd = "Noicap_KCBBD";

			// Token: 0x04001349 RID: 4937
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x0400134A RID: 4938
			public static string Bhyt = "BHYT";

			// Token: 0x0400134B RID: 4939
			public static string TenKcbbd = "ten_kcbbd";

			// Token: 0x0400134C RID: 4940
			public static string ChanDoan = "chan_doan";

			// Token: 0x0400134D RID: 4941
			public static string Stt = "STT";
		}
	}
}
