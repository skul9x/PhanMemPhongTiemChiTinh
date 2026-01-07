using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200023E RID: 574
	[Serializable]
	public class VTimkiembenhnhan : ReadOnlyRecord<VTimkiembenhnhan>, IReadOnlyRecord
	{
		// Token: 0x0600455C RID: 17756 RVA: 0x001126B6 File Offset: 0x001108B6
		protected static void SetSQLProps()
		{
			VTimkiembenhnhan.GetTableSchema();
		}

		// Token: 0x170017AA RID: 6058
		// (get) Token: 0x0600455D RID: 17757 RVA: 0x001126C0 File Offset: 0x001108C0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VTimkiembenhnhan>.BaseSchema == null)
				{
					VTimkiembenhnhan.SetSQLProps();
				}
				return RecordBase<VTimkiembenhnhan>.BaseSchema;
			}
		}

		// Token: 0x0600455E RID: 17758 RVA: 0x001126F0 File Offset: 0x001108F0
		private static void GetTableSchema()
		{
			if (!RecordBase<VTimkiembenhnhan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_timkiembenhnhan", TableType.View, DataService.GetInstance("ORM"));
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
				tableColumn17.ColumnName = "kieu_benhnhan";
				tableColumn17.DataType = DbType.Byte;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "Dan_Toc";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 50;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ten_diachinh";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 100;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "id_benhnhan";
				tableColumn20.DataType = DbType.Int64;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = false;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ma_luotkham";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 10;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = false;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "cach_tao";
				tableColumn22.DataType = DbType.Byte;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "id_doituong_kcb";
				tableColumn23.DataType = DbType.Int16;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = false;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "tthai_chuyenden";
				tableColumn24.DataType = DbType.Byte;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "tthai_chuyendi";
				tableColumn25.DataType = DbType.Byte;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "id_benhvien_den";
				tableColumn26.DataType = DbType.Int16;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "id_benhvien_di";
				tableColumn27.DataType = DbType.Int16;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "ten_noichuyenden";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 200;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = false;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ten_noichuyendi";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 200;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = false;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "nguoi_lienhe";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 100;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "dienthoai_lienhe";
				tableColumn31.DataType = DbType.AnsiString;
				tableColumn31.MaxLength = 20;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "diachi_lienhe";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 255;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "fax";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 30;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "mathe_bhyt";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 30;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "ngaybatdau_bhyt";
				tableColumn35.DataType = DbType.DateTime;
				tableColumn35.MaxLength = 0;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "ngayketthuc_bhyt";
				tableColumn36.DataType = DbType.DateTime;
				tableColumn36.MaxLength = 0;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "noicap_bhyt";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 100;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "ma_kcbbd";
				tableColumn38.DataType = DbType.AnsiString;
				tableColumn38.MaxLength = 5;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "ma_doituong_bhyt";
				tableColumn39.DataType = DbType.AnsiString;
				tableColumn39.MaxLength = 20;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "nguoi_tiepdon";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 100;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "ngay_thanhtoan";
				tableColumn41.DataType = DbType.DateTime;
				tableColumn41.MaxLength = 0;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "ma_quyenloi";
				tableColumn42.DataType = DbType.Int32;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ma_noicap_bhyt";
				tableColumn43.DataType = DbType.AnsiString;
				tableColumn43.MaxLength = 20;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "ngay_tiepdon";
				tableColumn44.DataType = DbType.DateTime;
				tableColumn44.MaxLength = 0;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = false;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "trangthai_noitru";
				tableColumn45.DataType = DbType.Byte;
				tableColumn45.MaxLength = 0;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = false;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "trangthai_ngoaitru";
				tableColumn46.DataType = DbType.Byte;
				tableColumn46.MaxLength = 0;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "ptram_bhyt";
				tableColumn47.DataType = DbType.Decimal;
				tableColumn47.MaxLength = 0;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "mathe_bhyt_full";
				tableColumn48.DataType = DbType.String;
				tableColumn48.MaxLength = 55;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "Locked";
				tableColumn49.DataType = DbType.Byte;
				tableColumn49.MaxLength = 0;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = false;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "ngay_ketthuc";
				tableColumn50.DataType = DbType.DateTime;
				tableColumn50.MaxLength = 0;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "id_khoatiepnhan";
				tableColumn51.DataType = DbType.Int16;
				tableColumn51.MaxLength = 0;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "luong_coban";
				tableColumn52.DataType = DbType.Currency;
				tableColumn52.MaxLength = 0;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "nguoi_tao";
				tableColumn53.DataType = DbType.String;
				tableColumn53.MaxLength = 30;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = false;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "ngay_tao";
				tableColumn54.DataType = DbType.DateTime;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = false;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "kieu_kham";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 20;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "nguoi_sua";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 30;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "ngay_sua";
				tableColumn57.DataType = DbType.DateTime;
				tableColumn57.MaxLength = 0;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "trangthai_capcuu";
				tableColumn58.DataType = DbType.Int32;
				tableColumn58.MaxLength = 0;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "trieu_chung";
				tableColumn59.DataType = DbType.String;
				tableColumn59.MaxLength = 255;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "dung_tuyen";
				tableColumn60.DataType = DbType.Byte;
				tableColumn60.MaxLength = 0;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "mabenh_chinh";
				tableColumn61.DataType = DbType.String;
				tableColumn61.MaxLength = 10;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = true;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "mabenh_phu";
				tableColumn62.DataType = DbType.String;
				tableColumn62.MaxLength = 50;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "hienthi_baocao";
				tableColumn63.DataType = DbType.Byte;
				tableColumn63.MaxLength = 0;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = false;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "so_benh_an";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 50;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "songay_dieutri";
				tableColumn65.DataType = DbType.Int32;
				tableColumn65.MaxLength = 0;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = true;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "ptram_bhyt_goc";
				tableColumn66.DataType = DbType.Decimal;
				tableColumn66.MaxLength = 0;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "giay_bhyt";
				tableColumn67.DataType = DbType.Byte;
				tableColumn67.MaxLength = 0;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "madtuong_sinhsong";
				tableColumn68.DataType = DbType.String;
				tableColumn68.MaxLength = 10;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "ma_doituong_kcb";
				tableColumn69.DataType = DbType.String;
				tableColumn69.MaxLength = 10;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "noitru";
				tableColumn70.DataType = DbType.Byte;
				tableColumn70.MaxLength = 0;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "KHOA_TIEPNHAN";
				tableColumn71.DataType = DbType.String;
				tableColumn71.MaxLength = 100;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = true;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "sngay_tiepdon";
				tableColumn72.DataType = DbType.String;
				tableColumn72.MaxLength = 10;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = true;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "Tuoi";
				tableColumn73.DataType = DbType.Int32;
				tableColumn73.MaxLength = 0;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "ma_khoa_thuchien";
				tableColumn74.DataType = DbType.String;
				tableColumn74.MaxLength = 10;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "ten_doituong_kcb";
				tableColumn75.DataType = DbType.String;
				tableColumn75.MaxLength = 100;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "Noicap_KCBBD";
				tableColumn76.DataType = DbType.AnsiString;
				tableColumn76.MaxLength = 25;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "id_loaidoituong_kcb";
				tableColumn77.DataType = DbType.Byte;
				tableColumn77.MaxLength = 0;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = true;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "BHYT";
				tableColumn78.DataType = DbType.String;
				tableColumn78.MaxLength = 50;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = true;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "ten_kcbbd";
				tableColumn79.DataType = DbType.String;
				tableColumn79.MaxLength = 100;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "chan_doan";
				tableColumn80.DataType = DbType.String;
				tableColumn80.MaxLength = 500;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = true;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "traKQ_Phongchuyenmon";
				tableColumn81.DataType = DbType.Byte;
				tableColumn81.MaxLength = 0;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "traKQ_Fax";
				tableColumn82.DataType = DbType.Byte;
				tableColumn82.MaxLength = 0;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "traKQ_Mail";
				tableColumn83.DataType = DbType.Byte;
				tableColumn83.MaxLength = 0;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = true;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "traKQ_Email";
				tableColumn84.DataType = DbType.Byte;
				tableColumn84.MaxLength = 0;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = true;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "sosanh_QCVN";
				tableColumn85.DataType = DbType.Byte;
				tableColumn85.MaxLength = 0;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = true;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "mota_them";
				tableColumn86.DataType = DbType.String;
				tableColumn86.MaxLength = 255;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = true;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "STT";
				tableColumn87.DataType = DbType.Int64;
				tableColumn87.MaxLength = 0;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = true;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				table.Columns.Add(tableColumn87);
				RecordBase<VTimkiembenhnhan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_timkiembenhnhan", table);
			}
		}

		// Token: 0x0600455F RID: 17759 RVA: 0x00114904 File Offset: 0x00112B04
		public static Query CreateQuery()
		{
			return new Query(VTimkiembenhnhan.Schema);
		}

		// Token: 0x06004560 RID: 17760 RVA: 0x00114920 File Offset: 0x00112B20
		public VTimkiembenhnhan()
		{
			VTimkiembenhnhan.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004561 RID: 17761 RVA: 0x00114940 File Offset: 0x00112B40
		public VTimkiembenhnhan(bool useDatabaseDefaults)
		{
			VTimkiembenhnhan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004562 RID: 17762 RVA: 0x00114974 File Offset: 0x00112B74
		public VTimkiembenhnhan(object keyID)
		{
			VTimkiembenhnhan.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004563 RID: 17763 RVA: 0x0011498D File Offset: 0x00112B8D
		public VTimkiembenhnhan(string columnName, object columnValue)
		{
			VTimkiembenhnhan.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x170017AB RID: 6059
		// (get) Token: 0x06004564 RID: 17764 RVA: 0x001149A8 File Offset: 0x00112BA8
		// (set) Token: 0x06004565 RID: 17765 RVA: 0x001149C5 File Offset: 0x00112BC5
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

		// Token: 0x170017AC RID: 6060
		// (get) Token: 0x06004566 RID: 17766 RVA: 0x001149DC File Offset: 0x00112BDC
		// (set) Token: 0x06004567 RID: 17767 RVA: 0x001149F9 File Offset: 0x00112BF9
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

		// Token: 0x170017AD RID: 6061
		// (get) Token: 0x06004568 RID: 17768 RVA: 0x00114A0C File Offset: 0x00112C0C
		// (set) Token: 0x06004569 RID: 17769 RVA: 0x00114A29 File Offset: 0x00112C29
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

		// Token: 0x170017AE RID: 6062
		// (get) Token: 0x0600456A RID: 17770 RVA: 0x00114A40 File Offset: 0x00112C40
		// (set) Token: 0x0600456B RID: 17771 RVA: 0x00114A5D File Offset: 0x00112C5D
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

		// Token: 0x170017AF RID: 6063
		// (get) Token: 0x0600456C RID: 17772 RVA: 0x00114A70 File Offset: 0x00112C70
		// (set) Token: 0x0600456D RID: 17773 RVA: 0x00114A8D File Offset: 0x00112C8D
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

		// Token: 0x170017B0 RID: 6064
		// (get) Token: 0x0600456E RID: 17774 RVA: 0x00114AA0 File Offset: 0x00112CA0
		// (set) Token: 0x0600456F RID: 17775 RVA: 0x00114ABD File Offset: 0x00112CBD
		[Bindable(true)]
		[XmlAttribute("DiachiBhyt")]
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

		// Token: 0x170017B1 RID: 6065
		// (get) Token: 0x06004570 RID: 17776 RVA: 0x00114AD0 File Offset: 0x00112CD0
		// (set) Token: 0x06004571 RID: 17777 RVA: 0x00114AED File Offset: 0x00112CED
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

		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x06004572 RID: 17778 RVA: 0x00114B00 File Offset: 0x00112D00
		// (set) Token: 0x06004573 RID: 17779 RVA: 0x00114B1D File Offset: 0x00112D1D
		[XmlAttribute("MaQuanhuyen")]
		[Bindable(true)]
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

		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x06004574 RID: 17780 RVA: 0x00114B30 File Offset: 0x00112D30
		// (set) Token: 0x06004575 RID: 17781 RVA: 0x00114B4D File Offset: 0x00112D4D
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

		// Token: 0x170017B4 RID: 6068
		// (get) Token: 0x06004576 RID: 17782 RVA: 0x00114B64 File Offset: 0x00112D64
		// (set) Token: 0x06004577 RID: 17783 RVA: 0x00114B81 File Offset: 0x00112D81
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

		// Token: 0x170017B5 RID: 6069
		// (get) Token: 0x06004578 RID: 17784 RVA: 0x00114B98 File Offset: 0x00112D98
		// (set) Token: 0x06004579 RID: 17785 RVA: 0x00114BB5 File Offset: 0x00112DB5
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

		// Token: 0x170017B6 RID: 6070
		// (get) Token: 0x0600457A RID: 17786 RVA: 0x00114BC8 File Offset: 0x00112DC8
		// (set) Token: 0x0600457B RID: 17787 RVA: 0x00114BE5 File Offset: 0x00112DE5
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

		// Token: 0x170017B7 RID: 6071
		// (get) Token: 0x0600457C RID: 17788 RVA: 0x00114BF8 File Offset: 0x00112DF8
		// (set) Token: 0x0600457D RID: 17789 RVA: 0x00114C15 File Offset: 0x00112E15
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

		// Token: 0x170017B8 RID: 6072
		// (get) Token: 0x0600457E RID: 17790 RVA: 0x00114C28 File Offset: 0x00112E28
		// (set) Token: 0x0600457F RID: 17791 RVA: 0x00114C45 File Offset: 0x00112E45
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

		// Token: 0x170017B9 RID: 6073
		// (get) Token: 0x06004580 RID: 17792 RVA: 0x00114C5C File Offset: 0x00112E5C
		// (set) Token: 0x06004581 RID: 17793 RVA: 0x00114C79 File Offset: 0x00112E79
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

		// Token: 0x170017BA RID: 6074
		// (get) Token: 0x06004582 RID: 17794 RVA: 0x00114C8C File Offset: 0x00112E8C
		// (set) Token: 0x06004583 RID: 17795 RVA: 0x00114CA9 File Offset: 0x00112EA9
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

		// Token: 0x170017BB RID: 6075
		// (get) Token: 0x06004584 RID: 17796 RVA: 0x00114CBC File Offset: 0x00112EBC
		// (set) Token: 0x06004585 RID: 17797 RVA: 0x00114CD9 File Offset: 0x00112ED9
		[Bindable(true)]
		[XmlAttribute("KieuBenhnhan")]
		public byte? KieuBenhnhan
		{
			get
			{
				return this.GetColumnValue<byte?>("kieu_benhnhan");
			}
			set
			{
				base.SetColumnValue("kieu_benhnhan", value);
			}
		}

		// Token: 0x170017BC RID: 6076
		// (get) Token: 0x06004586 RID: 17798 RVA: 0x00114CF0 File Offset: 0x00112EF0
		// (set) Token: 0x06004587 RID: 17799 RVA: 0x00114D0D File Offset: 0x00112F0D
		[XmlAttribute("DanToc")]
		[Bindable(true)]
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

		// Token: 0x170017BD RID: 6077
		// (get) Token: 0x06004588 RID: 17800 RVA: 0x00114D20 File Offset: 0x00112F20
		// (set) Token: 0x06004589 RID: 17801 RVA: 0x00114D3D File Offset: 0x00112F3D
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

		// Token: 0x170017BE RID: 6078
		// (get) Token: 0x0600458A RID: 17802 RVA: 0x00114D50 File Offset: 0x00112F50
		// (set) Token: 0x0600458B RID: 17803 RVA: 0x00114D6D File Offset: 0x00112F6D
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

		// Token: 0x170017BF RID: 6079
		// (get) Token: 0x0600458C RID: 17804 RVA: 0x00114D84 File Offset: 0x00112F84
		// (set) Token: 0x0600458D RID: 17805 RVA: 0x00114DA1 File Offset: 0x00112FA1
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

		// Token: 0x170017C0 RID: 6080
		// (get) Token: 0x0600458E RID: 17806 RVA: 0x00114DB4 File Offset: 0x00112FB4
		// (set) Token: 0x0600458F RID: 17807 RVA: 0x00114DD1 File Offset: 0x00112FD1
		[XmlAttribute("CachTao")]
		[Bindable(true)]
		public byte? CachTao
		{
			get
			{
				return this.GetColumnValue<byte?>("cach_tao");
			}
			set
			{
				base.SetColumnValue("cach_tao", value);
			}
		}

		// Token: 0x170017C1 RID: 6081
		// (get) Token: 0x06004590 RID: 17808 RVA: 0x00114DE8 File Offset: 0x00112FE8
		// (set) Token: 0x06004591 RID: 17809 RVA: 0x00114E05 File Offset: 0x00113005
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

		// Token: 0x170017C2 RID: 6082
		// (get) Token: 0x06004592 RID: 17810 RVA: 0x00114E1C File Offset: 0x0011301C
		// (set) Token: 0x06004593 RID: 17811 RVA: 0x00114E39 File Offset: 0x00113039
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

		// Token: 0x170017C3 RID: 6083
		// (get) Token: 0x06004594 RID: 17812 RVA: 0x00114E50 File Offset: 0x00113050
		// (set) Token: 0x06004595 RID: 17813 RVA: 0x00114E6D File Offset: 0x0011306D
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

		// Token: 0x170017C4 RID: 6084
		// (get) Token: 0x06004596 RID: 17814 RVA: 0x00114E84 File Offset: 0x00113084
		// (set) Token: 0x06004597 RID: 17815 RVA: 0x00114EA1 File Offset: 0x001130A1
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

		// Token: 0x170017C5 RID: 6085
		// (get) Token: 0x06004598 RID: 17816 RVA: 0x00114EB8 File Offset: 0x001130B8
		// (set) Token: 0x06004599 RID: 17817 RVA: 0x00114ED5 File Offset: 0x001130D5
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

		// Token: 0x170017C6 RID: 6086
		// (get) Token: 0x0600459A RID: 17818 RVA: 0x00114EEC File Offset: 0x001130EC
		// (set) Token: 0x0600459B RID: 17819 RVA: 0x00114F09 File Offset: 0x00113109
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

		// Token: 0x170017C7 RID: 6087
		// (get) Token: 0x0600459C RID: 17820 RVA: 0x00114F1C File Offset: 0x0011311C
		// (set) Token: 0x0600459D RID: 17821 RVA: 0x00114F39 File Offset: 0x00113139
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

		// Token: 0x170017C8 RID: 6088
		// (get) Token: 0x0600459E RID: 17822 RVA: 0x00114F4C File Offset: 0x0011314C
		// (set) Token: 0x0600459F RID: 17823 RVA: 0x00114F69 File Offset: 0x00113169
		[XmlAttribute("NguoiLienhe")]
		[Bindable(true)]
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

		// Token: 0x170017C9 RID: 6089
		// (get) Token: 0x060045A0 RID: 17824 RVA: 0x00114F7C File Offset: 0x0011317C
		// (set) Token: 0x060045A1 RID: 17825 RVA: 0x00114F99 File Offset: 0x00113199
		[XmlAttribute("DienthoaiLienhe")]
		[Bindable(true)]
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

		// Token: 0x170017CA RID: 6090
		// (get) Token: 0x060045A2 RID: 17826 RVA: 0x00114FAC File Offset: 0x001131AC
		// (set) Token: 0x060045A3 RID: 17827 RVA: 0x00114FC9 File Offset: 0x001131C9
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

		// Token: 0x170017CB RID: 6091
		// (get) Token: 0x060045A4 RID: 17828 RVA: 0x00114FDC File Offset: 0x001131DC
		// (set) Token: 0x060045A5 RID: 17829 RVA: 0x00114FF9 File Offset: 0x001131F9
		[XmlAttribute("Fax")]
		[Bindable(true)]
		public string Fax
		{
			get
			{
				return this.GetColumnValue<string>("fax");
			}
			set
			{
				base.SetColumnValue("fax", value);
			}
		}

		// Token: 0x170017CC RID: 6092
		// (get) Token: 0x060045A6 RID: 17830 RVA: 0x0011500C File Offset: 0x0011320C
		// (set) Token: 0x060045A7 RID: 17831 RVA: 0x00115029 File Offset: 0x00113229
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

		// Token: 0x170017CD RID: 6093
		// (get) Token: 0x060045A8 RID: 17832 RVA: 0x0011503C File Offset: 0x0011323C
		// (set) Token: 0x060045A9 RID: 17833 RVA: 0x00115059 File Offset: 0x00113259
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

		// Token: 0x170017CE RID: 6094
		// (get) Token: 0x060045AA RID: 17834 RVA: 0x00115070 File Offset: 0x00113270
		// (set) Token: 0x060045AB RID: 17835 RVA: 0x0011508D File Offset: 0x0011328D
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

		// Token: 0x170017CF RID: 6095
		// (get) Token: 0x060045AC RID: 17836 RVA: 0x001150A4 File Offset: 0x001132A4
		// (set) Token: 0x060045AD RID: 17837 RVA: 0x001150C1 File Offset: 0x001132C1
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

		// Token: 0x170017D0 RID: 6096
		// (get) Token: 0x060045AE RID: 17838 RVA: 0x001150D4 File Offset: 0x001132D4
		// (set) Token: 0x060045AF RID: 17839 RVA: 0x001150F1 File Offset: 0x001132F1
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

		// Token: 0x170017D1 RID: 6097
		// (get) Token: 0x060045B0 RID: 17840 RVA: 0x00115104 File Offset: 0x00113304
		// (set) Token: 0x060045B1 RID: 17841 RVA: 0x00115121 File Offset: 0x00113321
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

		// Token: 0x170017D2 RID: 6098
		// (get) Token: 0x060045B2 RID: 17842 RVA: 0x00115134 File Offset: 0x00113334
		// (set) Token: 0x060045B3 RID: 17843 RVA: 0x00115151 File Offset: 0x00113351
		[XmlAttribute("NguoiTiepdon")]
		[Bindable(true)]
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

		// Token: 0x170017D3 RID: 6099
		// (get) Token: 0x060045B4 RID: 17844 RVA: 0x00115164 File Offset: 0x00113364
		// (set) Token: 0x060045B5 RID: 17845 RVA: 0x00115181 File Offset: 0x00113381
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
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

		// Token: 0x170017D4 RID: 6100
		// (get) Token: 0x060045B6 RID: 17846 RVA: 0x00115198 File Offset: 0x00113398
		// (set) Token: 0x060045B7 RID: 17847 RVA: 0x001151B5 File Offset: 0x001133B5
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

		// Token: 0x170017D5 RID: 6101
		// (get) Token: 0x060045B8 RID: 17848 RVA: 0x001151CC File Offset: 0x001133CC
		// (set) Token: 0x060045B9 RID: 17849 RVA: 0x001151E9 File Offset: 0x001133E9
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

		// Token: 0x170017D6 RID: 6102
		// (get) Token: 0x060045BA RID: 17850 RVA: 0x001151FC File Offset: 0x001133FC
		// (set) Token: 0x060045BB RID: 17851 RVA: 0x00115219 File Offset: 0x00113419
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

		// Token: 0x170017D7 RID: 6103
		// (get) Token: 0x060045BC RID: 17852 RVA: 0x00115230 File Offset: 0x00113430
		// (set) Token: 0x060045BD RID: 17853 RVA: 0x0011524D File Offset: 0x0011344D
		[XmlAttribute("TrangthaiNoitru")]
		[Bindable(true)]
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

		// Token: 0x170017D8 RID: 6104
		// (get) Token: 0x060045BE RID: 17854 RVA: 0x00115264 File Offset: 0x00113464
		// (set) Token: 0x060045BF RID: 17855 RVA: 0x00115281 File Offset: 0x00113481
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

		// Token: 0x170017D9 RID: 6105
		// (get) Token: 0x060045C0 RID: 17856 RVA: 0x00115298 File Offset: 0x00113498
		// (set) Token: 0x060045C1 RID: 17857 RVA: 0x001152B5 File Offset: 0x001134B5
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

		// Token: 0x170017DA RID: 6106
		// (get) Token: 0x060045C2 RID: 17858 RVA: 0x001152CC File Offset: 0x001134CC
		// (set) Token: 0x060045C3 RID: 17859 RVA: 0x001152E9 File Offset: 0x001134E9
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

		// Token: 0x170017DB RID: 6107
		// (get) Token: 0x060045C4 RID: 17860 RVA: 0x001152FC File Offset: 0x001134FC
		// (set) Token: 0x060045C5 RID: 17861 RVA: 0x00115319 File Offset: 0x00113519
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

		// Token: 0x170017DC RID: 6108
		// (get) Token: 0x060045C6 RID: 17862 RVA: 0x00115330 File Offset: 0x00113530
		// (set) Token: 0x060045C7 RID: 17863 RVA: 0x0011534D File Offset: 0x0011354D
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

		// Token: 0x170017DD RID: 6109
		// (get) Token: 0x060045C8 RID: 17864 RVA: 0x00115364 File Offset: 0x00113564
		// (set) Token: 0x060045C9 RID: 17865 RVA: 0x00115381 File Offset: 0x00113581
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

		// Token: 0x170017DE RID: 6110
		// (get) Token: 0x060045CA RID: 17866 RVA: 0x00115398 File Offset: 0x00113598
		// (set) Token: 0x060045CB RID: 17867 RVA: 0x001153B5 File Offset: 0x001135B5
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

		// Token: 0x170017DF RID: 6111
		// (get) Token: 0x060045CC RID: 17868 RVA: 0x001153CC File Offset: 0x001135CC
		// (set) Token: 0x060045CD RID: 17869 RVA: 0x001153E9 File Offset: 0x001135E9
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

		// Token: 0x170017E0 RID: 6112
		// (get) Token: 0x060045CE RID: 17870 RVA: 0x001153FC File Offset: 0x001135FC
		// (set) Token: 0x060045CF RID: 17871 RVA: 0x00115419 File Offset: 0x00113619
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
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

		// Token: 0x170017E1 RID: 6113
		// (get) Token: 0x060045D0 RID: 17872 RVA: 0x00115430 File Offset: 0x00113630
		// (set) Token: 0x060045D1 RID: 17873 RVA: 0x0011544D File Offset: 0x0011364D
		[XmlAttribute("KieuKham")]
		[Bindable(true)]
		public string KieuKham
		{
			get
			{
				return this.GetColumnValue<string>("kieu_kham");
			}
			set
			{
				base.SetColumnValue("kieu_kham", value);
			}
		}

		// Token: 0x170017E2 RID: 6114
		// (get) Token: 0x060045D2 RID: 17874 RVA: 0x00115460 File Offset: 0x00113660
		// (set) Token: 0x060045D3 RID: 17875 RVA: 0x0011547D File Offset: 0x0011367D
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

		// Token: 0x170017E3 RID: 6115
		// (get) Token: 0x060045D4 RID: 17876 RVA: 0x00115490 File Offset: 0x00113690
		// (set) Token: 0x060045D5 RID: 17877 RVA: 0x001154AD File Offset: 0x001136AD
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

		// Token: 0x170017E4 RID: 6116
		// (get) Token: 0x060045D6 RID: 17878 RVA: 0x001154C4 File Offset: 0x001136C4
		// (set) Token: 0x060045D7 RID: 17879 RVA: 0x001154E1 File Offset: 0x001136E1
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

		// Token: 0x170017E5 RID: 6117
		// (get) Token: 0x060045D8 RID: 17880 RVA: 0x001154F8 File Offset: 0x001136F8
		// (set) Token: 0x060045D9 RID: 17881 RVA: 0x00115515 File Offset: 0x00113715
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

		// Token: 0x170017E6 RID: 6118
		// (get) Token: 0x060045DA RID: 17882 RVA: 0x00115528 File Offset: 0x00113728
		// (set) Token: 0x060045DB RID: 17883 RVA: 0x00115545 File Offset: 0x00113745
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

		// Token: 0x170017E7 RID: 6119
		// (get) Token: 0x060045DC RID: 17884 RVA: 0x0011555C File Offset: 0x0011375C
		// (set) Token: 0x060045DD RID: 17885 RVA: 0x00115579 File Offset: 0x00113779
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

		// Token: 0x170017E8 RID: 6120
		// (get) Token: 0x060045DE RID: 17886 RVA: 0x0011558C File Offset: 0x0011378C
		// (set) Token: 0x060045DF RID: 17887 RVA: 0x001155A9 File Offset: 0x001137A9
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

		// Token: 0x170017E9 RID: 6121
		// (get) Token: 0x060045E0 RID: 17888 RVA: 0x001155BC File Offset: 0x001137BC
		// (set) Token: 0x060045E1 RID: 17889 RVA: 0x001155D9 File Offset: 0x001137D9
		[Bindable(true)]
		[XmlAttribute("HienthiBaocao")]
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

		// Token: 0x170017EA RID: 6122
		// (get) Token: 0x060045E2 RID: 17890 RVA: 0x001155F0 File Offset: 0x001137F0
		// (set) Token: 0x060045E3 RID: 17891 RVA: 0x0011560D File Offset: 0x0011380D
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

		// Token: 0x170017EB RID: 6123
		// (get) Token: 0x060045E4 RID: 17892 RVA: 0x00115620 File Offset: 0x00113820
		// (set) Token: 0x060045E5 RID: 17893 RVA: 0x0011563D File Offset: 0x0011383D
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

		// Token: 0x170017EC RID: 6124
		// (get) Token: 0x060045E6 RID: 17894 RVA: 0x00115654 File Offset: 0x00113854
		// (set) Token: 0x060045E7 RID: 17895 RVA: 0x00115671 File Offset: 0x00113871
		[Bindable(true)]
		[XmlAttribute("PtramBhytGoc")]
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

		// Token: 0x170017ED RID: 6125
		// (get) Token: 0x060045E8 RID: 17896 RVA: 0x00115688 File Offset: 0x00113888
		// (set) Token: 0x060045E9 RID: 17897 RVA: 0x001156A5 File Offset: 0x001138A5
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

		// Token: 0x170017EE RID: 6126
		// (get) Token: 0x060045EA RID: 17898 RVA: 0x001156BC File Offset: 0x001138BC
		// (set) Token: 0x060045EB RID: 17899 RVA: 0x001156D9 File Offset: 0x001138D9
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

		// Token: 0x170017EF RID: 6127
		// (get) Token: 0x060045EC RID: 17900 RVA: 0x001156EC File Offset: 0x001138EC
		// (set) Token: 0x060045ED RID: 17901 RVA: 0x00115709 File Offset: 0x00113909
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

		// Token: 0x170017F0 RID: 6128
		// (get) Token: 0x060045EE RID: 17902 RVA: 0x0011571C File Offset: 0x0011391C
		// (set) Token: 0x060045EF RID: 17903 RVA: 0x00115739 File Offset: 0x00113939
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

		// Token: 0x170017F1 RID: 6129
		// (get) Token: 0x060045F0 RID: 17904 RVA: 0x00115750 File Offset: 0x00113950
		// (set) Token: 0x060045F1 RID: 17905 RVA: 0x0011576D File Offset: 0x0011396D
		[Bindable(true)]
		[XmlAttribute("KhoaTiepnhan")]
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

		// Token: 0x170017F2 RID: 6130
		// (get) Token: 0x060045F2 RID: 17906 RVA: 0x00115780 File Offset: 0x00113980
		// (set) Token: 0x060045F3 RID: 17907 RVA: 0x0011579D File Offset: 0x0011399D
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

		// Token: 0x170017F3 RID: 6131
		// (get) Token: 0x060045F4 RID: 17908 RVA: 0x001157B0 File Offset: 0x001139B0
		// (set) Token: 0x060045F5 RID: 17909 RVA: 0x001157CD File Offset: 0x001139CD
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

		// Token: 0x170017F4 RID: 6132
		// (get) Token: 0x060045F6 RID: 17910 RVA: 0x001157E4 File Offset: 0x001139E4
		// (set) Token: 0x060045F7 RID: 17911 RVA: 0x00115801 File Offset: 0x00113A01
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

		// Token: 0x170017F5 RID: 6133
		// (get) Token: 0x060045F8 RID: 17912 RVA: 0x00115814 File Offset: 0x00113A14
		// (set) Token: 0x060045F9 RID: 17913 RVA: 0x00115831 File Offset: 0x00113A31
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

		// Token: 0x170017F6 RID: 6134
		// (get) Token: 0x060045FA RID: 17914 RVA: 0x00115844 File Offset: 0x00113A44
		// (set) Token: 0x060045FB RID: 17915 RVA: 0x00115861 File Offset: 0x00113A61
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

		// Token: 0x170017F7 RID: 6135
		// (get) Token: 0x060045FC RID: 17916 RVA: 0x00115874 File Offset: 0x00113A74
		// (set) Token: 0x060045FD RID: 17917 RVA: 0x00115891 File Offset: 0x00113A91
		[XmlAttribute("IdLoaidoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x170017F8 RID: 6136
		// (get) Token: 0x060045FE RID: 17918 RVA: 0x001158A8 File Offset: 0x00113AA8
		// (set) Token: 0x060045FF RID: 17919 RVA: 0x001158C5 File Offset: 0x00113AC5
		[Bindable(true)]
		[XmlAttribute("Bhyt")]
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

		// Token: 0x170017F9 RID: 6137
		// (get) Token: 0x06004600 RID: 17920 RVA: 0x001158D8 File Offset: 0x00113AD8
		// (set) Token: 0x06004601 RID: 17921 RVA: 0x001158F5 File Offset: 0x00113AF5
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

		// Token: 0x170017FA RID: 6138
		// (get) Token: 0x06004602 RID: 17922 RVA: 0x00115908 File Offset: 0x00113B08
		// (set) Token: 0x06004603 RID: 17923 RVA: 0x00115925 File Offset: 0x00113B25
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

		// Token: 0x170017FB RID: 6139
		// (get) Token: 0x06004604 RID: 17924 RVA: 0x00115938 File Offset: 0x00113B38
		// (set) Token: 0x06004605 RID: 17925 RVA: 0x00115955 File Offset: 0x00113B55
		[Bindable(true)]
		[XmlAttribute("TraKQPhongchuyenmon")]
		public byte? TraKQPhongchuyenmon
		{
			get
			{
				return this.GetColumnValue<byte?>("traKQ_Phongchuyenmon");
			}
			set
			{
				base.SetColumnValue("traKQ_Phongchuyenmon", value);
			}
		}

		// Token: 0x170017FC RID: 6140
		// (get) Token: 0x06004606 RID: 17926 RVA: 0x0011596C File Offset: 0x00113B6C
		// (set) Token: 0x06004607 RID: 17927 RVA: 0x00115989 File Offset: 0x00113B89
		[XmlAttribute("TraKQFax")]
		[Bindable(true)]
		public byte? TraKQFax
		{
			get
			{
				return this.GetColumnValue<byte?>("traKQ_Fax");
			}
			set
			{
				base.SetColumnValue("traKQ_Fax", value);
			}
		}

		// Token: 0x170017FD RID: 6141
		// (get) Token: 0x06004608 RID: 17928 RVA: 0x001159A0 File Offset: 0x00113BA0
		// (set) Token: 0x06004609 RID: 17929 RVA: 0x001159BD File Offset: 0x00113BBD
		[Bindable(true)]
		[XmlAttribute("TraKQMail")]
		public byte? TraKQMail
		{
			get
			{
				return this.GetColumnValue<byte?>("traKQ_Mail");
			}
			set
			{
				base.SetColumnValue("traKQ_Mail", value);
			}
		}

		// Token: 0x170017FE RID: 6142
		// (get) Token: 0x0600460A RID: 17930 RVA: 0x001159D4 File Offset: 0x00113BD4
		// (set) Token: 0x0600460B RID: 17931 RVA: 0x001159F1 File Offset: 0x00113BF1
		[Bindable(true)]
		[XmlAttribute("TraKQEmail")]
		public byte? TraKQEmail
		{
			get
			{
				return this.GetColumnValue<byte?>("traKQ_Email");
			}
			set
			{
				base.SetColumnValue("traKQ_Email", value);
			}
		}

		// Token: 0x170017FF RID: 6143
		// (get) Token: 0x0600460C RID: 17932 RVA: 0x00115A08 File Offset: 0x00113C08
		// (set) Token: 0x0600460D RID: 17933 RVA: 0x00115A25 File Offset: 0x00113C25
		[XmlAttribute("SosanhQcvn")]
		[Bindable(true)]
		public byte? SosanhQcvn
		{
			get
			{
				return this.GetColumnValue<byte?>("sosanh_QCVN");
			}
			set
			{
				base.SetColumnValue("sosanh_QCVN", value);
			}
		}

		// Token: 0x17001800 RID: 6144
		// (get) Token: 0x0600460E RID: 17934 RVA: 0x00115A3C File Offset: 0x00113C3C
		// (set) Token: 0x0600460F RID: 17935 RVA: 0x00115A59 File Offset: 0x00113C59
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return this.GetColumnValue<string>("mota_them");
			}
			set
			{
				base.SetColumnValue("mota_them", value);
			}
		}

		// Token: 0x17001801 RID: 6145
		// (get) Token: 0x06004610 RID: 17936 RVA: 0x00115A6C File Offset: 0x00113C6C
		// (set) Token: 0x06004611 RID: 17937 RVA: 0x00115A89 File Offset: 0x00113C89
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

		// Token: 0x06004612 RID: 17938 RVA: 0x00115AA0 File Offset: 0x00113CA0
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06004613 RID: 17939 RVA: 0x00115ABC File Offset: 0x00113CBC
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x0200023F RID: 575
		public struct Columns
		{
			// Token: 0x04000E71 RID: 3697
			public static string Chon = "CHON";

			// Token: 0x04000E72 RID: 3698
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x04000E73 RID: 3699
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x04000E74 RID: 3700
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04000E75 RID: 3701
			public static string DiaChi = "dia_chi";

			// Token: 0x04000E76 RID: 3702
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x04000E77 RID: 3703
			public static string MaTinhThanhpho = "ma_tinh_thanhpho";

			// Token: 0x04000E78 RID: 3704
			public static string MaQuanhuyen = "ma_quanhuyen";

			// Token: 0x04000E79 RID: 3705
			public static string NgaySinh = "ngay_sinh";

			// Token: 0x04000E7A RID: 3706
			public static string NamSinh = "nam_sinh";

			// Token: 0x04000E7B RID: 3707
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x04000E7C RID: 3708
			public static string CoQuan = "co_quan";

			// Token: 0x04000E7D RID: 3709
			public static string Cmt = "CMT";

			// Token: 0x04000E7E RID: 3710
			public static string MaQuocgia = "ma_quocgia";

			// Token: 0x04000E7F RID: 3711
			public static string DienThoai = "dien_thoai";

			// Token: 0x04000E80 RID: 3712
			public static string Email = "email";

			// Token: 0x04000E81 RID: 3713
			public static string KieuBenhnhan = "kieu_benhnhan";

			// Token: 0x04000E82 RID: 3714
			public static string DanToc = "Dan_Toc";

			// Token: 0x04000E83 RID: 3715
			public static string TenDiachinh = "ten_diachinh";

			// Token: 0x04000E84 RID: 3716
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000E85 RID: 3717
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000E86 RID: 3718
			public static string CachTao = "cach_tao";

			// Token: 0x04000E87 RID: 3719
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000E88 RID: 3720
			public static string TthaiChuyenden = "tthai_chuyenden";

			// Token: 0x04000E89 RID: 3721
			public static string TthaiChuyendi = "tthai_chuyendi";

			// Token: 0x04000E8A RID: 3722
			public static string IdBenhvienDen = "id_benhvien_den";

			// Token: 0x04000E8B RID: 3723
			public static string IdBenhvienDi = "id_benhvien_di";

			// Token: 0x04000E8C RID: 3724
			public static string TenNoichuyenden = "ten_noichuyenden";

			// Token: 0x04000E8D RID: 3725
			public static string TenNoichuyendi = "ten_noichuyendi";

			// Token: 0x04000E8E RID: 3726
			public static string NguoiLienhe = "nguoi_lienhe";

			// Token: 0x04000E8F RID: 3727
			public static string DienthoaiLienhe = "dienthoai_lienhe";

			// Token: 0x04000E90 RID: 3728
			public static string DiachiLienhe = "diachi_lienhe";

			// Token: 0x04000E91 RID: 3729
			public static string Fax = "fax";

			// Token: 0x04000E92 RID: 3730
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000E93 RID: 3731
			public static string NgaybatdauBhyt = "ngaybatdau_bhyt";

			// Token: 0x04000E94 RID: 3732
			public static string NgayketthucBhyt = "ngayketthuc_bhyt";

			// Token: 0x04000E95 RID: 3733
			public static string NoicapBhyt = "noicap_bhyt";

			// Token: 0x04000E96 RID: 3734
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x04000E97 RID: 3735
			public static string MaDoituongBhyt = "ma_doituong_bhyt";

			// Token: 0x04000E98 RID: 3736
			public static string NguoiTiepdon = "nguoi_tiepdon";

			// Token: 0x04000E99 RID: 3737
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000E9A RID: 3738
			public static string MaQuyenloi = "ma_quyenloi";

			// Token: 0x04000E9B RID: 3739
			public static string MaNoicapBhyt = "ma_noicap_bhyt";

			// Token: 0x04000E9C RID: 3740
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x04000E9D RID: 3741
			public static string TrangthaiNoitru = "trangthai_noitru";

			// Token: 0x04000E9E RID: 3742
			public static string TrangthaiNgoaitru = "trangthai_ngoaitru";

			// Token: 0x04000E9F RID: 3743
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000EA0 RID: 3744
			public static string MatheBhytFull = "mathe_bhyt_full";

			// Token: 0x04000EA1 RID: 3745
			public static string Locked = "Locked";

			// Token: 0x04000EA2 RID: 3746
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000EA3 RID: 3747
			public static string IdKhoatiepnhan = "id_khoatiepnhan";

			// Token: 0x04000EA4 RID: 3748
			public static string LuongCoban = "luong_coban";

			// Token: 0x04000EA5 RID: 3749
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000EA6 RID: 3750
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000EA7 RID: 3751
			public static string KieuKham = "kieu_kham";

			// Token: 0x04000EA8 RID: 3752
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000EA9 RID: 3753
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000EAA RID: 3754
			public static string TrangthaiCapcuu = "trangthai_capcuu";

			// Token: 0x04000EAB RID: 3755
			public static string TrieuChung = "trieu_chung";

			// Token: 0x04000EAC RID: 3756
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x04000EAD RID: 3757
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x04000EAE RID: 3758
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x04000EAF RID: 3759
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x04000EB0 RID: 3760
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x04000EB1 RID: 3761
			public static string SongayDieutri = "songay_dieutri";

			// Token: 0x04000EB2 RID: 3762
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04000EB3 RID: 3763
			public static string GiayBhyt = "giay_bhyt";

			// Token: 0x04000EB4 RID: 3764
			public static string MadtuongSinhsong = "madtuong_sinhsong";

			// Token: 0x04000EB5 RID: 3765
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000EB6 RID: 3766
			public static string Noitru = "noitru";

			// Token: 0x04000EB7 RID: 3767
			public static string KhoaTiepnhan = "KHOA_TIEPNHAN";

			// Token: 0x04000EB8 RID: 3768
			public static string SngayTiepdon = "sngay_tiepdon";

			// Token: 0x04000EB9 RID: 3769
			public static string Tuoi = "Tuoi";

			// Token: 0x04000EBA RID: 3770
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000EBB RID: 3771
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04000EBC RID: 3772
			public static string NoicapKcbbd = "Noicap_KCBBD";

			// Token: 0x04000EBD RID: 3773
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000EBE RID: 3774
			public static string Bhyt = "BHYT";

			// Token: 0x04000EBF RID: 3775
			public static string TenKcbbd = "ten_kcbbd";

			// Token: 0x04000EC0 RID: 3776
			public static string ChanDoan = "chan_doan";

			// Token: 0x04000EC1 RID: 3777
			public static string TraKQPhongchuyenmon = "traKQ_Phongchuyenmon";

			// Token: 0x04000EC2 RID: 3778
			public static string TraKQFax = "traKQ_Fax";

			// Token: 0x04000EC3 RID: 3779
			public static string TraKQMail = "traKQ_Mail";

			// Token: 0x04000EC4 RID: 3780
			public static string TraKQEmail = "traKQ_Email";

			// Token: 0x04000EC5 RID: 3781
			public static string SosanhQcvn = "sosanh_QCVN";

			// Token: 0x04000EC6 RID: 3782
			public static string MotaThem = "mota_them";

			// Token: 0x04000EC7 RID: 3783
			public static string Stt = "STT";
		}
	}
}
