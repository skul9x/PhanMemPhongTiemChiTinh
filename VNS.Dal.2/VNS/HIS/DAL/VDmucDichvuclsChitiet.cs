using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002A9 RID: 681
	[Serializable]
	public class VDmucDichvuclsChitiet : ReadOnlyRecord<VDmucDichvuclsChitiet>, IReadOnlyRecord
	{
		// Token: 0x0600536E RID: 21358 RVA: 0x0014B3CC File Offset: 0x001495CC
		protected static void SetSQLProps()
		{
			VDmucDichvuclsChitiet.GetTableSchema();
		}

		// Token: 0x17001C52 RID: 7250
		// (get) Token: 0x0600536F RID: 21359 RVA: 0x0014B3D8 File Offset: 0x001495D8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VDmucDichvuclsChitiet>.BaseSchema == null)
				{
					VDmucDichvuclsChitiet.SetSQLProps();
				}
				return RecordBase<VDmucDichvuclsChitiet>.BaseSchema;
			}
		}

		// Token: 0x06005370 RID: 21360 RVA: 0x0014B408 File Offset: 0x00149608
		private static void GetTableSchema()
		{
			if (!RecordBase<VDmucDichvuclsChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_dmuc_dichvucls_chitiet", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitietdichvu";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_chitietdichvu";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_chitietdichvu_bhyt";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_QD";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "stt_dmbhyt";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ten_chitietdichvu";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 300;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ten_chitietdichvu_bhyt";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 300;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "id_dichvu";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ma_donvitinh";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 20;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "binhthuong_nam";
				tableColumn10.DataType = DbType.AnsiString;
				tableColumn10.MaxLength = 50;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "binhthuong_nu";
				tableColumn11.DataType = DbType.AnsiString;
				tableColumn11.MaxLength = 50;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "trang_thai";
				tableColumn12.DataType = DbType.Byte;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "hien_thi";
				tableColumn13.DataType = DbType.Byte;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "don_gia";
				tableColumn14.DataType = DbType.Decimal;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "mota_them";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 255;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "stt_hthi";
				tableColumn16.DataType = DbType.Int32;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "id_khoa_thuchien";
				tableColumn17.DataType = DbType.Int16;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "id_phong_thuchien";
				tableColumn18.DataType = DbType.Int16;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "chi_dan";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 255;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "nhom_baocao";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 20;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ngay_tao";
				tableColumn21.DataType = DbType.DateTime;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "nguoi_tao";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 50;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ngay_sua";
				tableColumn23.DataType = DbType.DateTime;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "nguoi_sua";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 50;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ma_khoathuchien";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 10;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "tu_tuc";
				tableColumn26.DataType = DbType.Byte;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "gia_bhyt";
				tableColumn27.DataType = DbType.Decimal;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "phuthu_dungtuyen";
				tableColumn28.DataType = DbType.Decimal;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "phuthu_traituyen";
				tableColumn29.DataType = DbType.Decimal;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "co_chitiet";
				tableColumn30.DataType = DbType.Byte;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "id_cha";
				tableColumn31.DataType = DbType.Int32;
				tableColumn31.MaxLength = 0;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "id_vungkhaosat";
				tableColumn32.DataType = DbType.Int32;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "Bodypart";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 50;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ViewPosition";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 50;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "mau_chuan";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 200;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "mau_canhan";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 200;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "la_chiphithem";
				tableColumn37.DataType = DbType.Byte;
				tableColumn37.MaxLength = 0;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "soluong_chitieu";
				tableColumn38.DataType = DbType.Int32;
				tableColumn38.MaxLength = 0;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "ma_phuongphapthu";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 100;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "kihieu_dinhtinh_dat";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 30;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "id_camchidinhchungphieu";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 1000;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "single_service";
				tableColumn42.DataType = DbType.Byte;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "nhom_inphoiBHYT";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 20;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "la_dvu_kiemnghiem";
				tableColumn44.DataType = DbType.Byte;
				tableColumn44.MaxLength = 0;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "loai_pttt";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 50;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "pp_vocam";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 50;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "ngay_batdau";
				tableColumn47.DataType = DbType.DateTime;
				tableColumn47.MaxLength = 0;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "ngay_congbo";
				tableColumn48.DataType = DbType.DateTime;
				tableColumn48.MaxLength = 0;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "ngay_ketthuc";
				tableColumn49.DataType = DbType.DateTime;
				tableColumn49.MaxLength = 0;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "xml_madichvu";
				tableColumn50.DataType = DbType.String;
				tableColumn50.MaxLength = 20;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "xml_machiso";
				tableColumn51.DataType = DbType.String;
				tableColumn51.MaxLength = 50;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "xml_tenchiso";
				tableColumn52.DataType = DbType.String;
				tableColumn52.MaxLength = 255;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "xml_mamay";
				tableColumn53.DataType = DbType.String;
				tableColumn53.MaxLength = 50;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "CHON";
				tableColumn54.DataType = DbType.Int32;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = false;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "ma_dichvu";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 20;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "ma_bhyt";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 20;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "ten_dichvu";
				tableColumn57.DataType = DbType.String;
				tableColumn57.MaxLength = 100;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = false;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "ten_bhyt";
				tableColumn58.DataType = DbType.String;
				tableColumn58.MaxLength = 100;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "dichvu_ktc";
				tableColumn59.DataType = DbType.Int16;
				tableColumn59.MaxLength = 0;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "stt_hthi_chitiet";
				tableColumn60.DataType = DbType.Int32;
				tableColumn60.MaxLength = 0;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "idvungkhaosat";
				tableColumn61.DataType = DbType.Int32;
				tableColumn61.MaxLength = 0;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = true;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "tenvungkhaosat";
				tableColumn62.DataType = DbType.AnsiString;
				tableColumn62.MaxLength = 1;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = false;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "hienthi_chitiet";
				tableColumn63.DataType = DbType.Byte;
				tableColumn63.MaxLength = 0;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "id_khoa_thuchien_dichvu";
				tableColumn64.DataType = DbType.Int16;
				tableColumn64.MaxLength = 0;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "chidan_dichvu";
				tableColumn65.DataType = DbType.String;
				tableColumn65.MaxLength = 255;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = false;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "ma_loaidichvu";
				tableColumn66.DataType = DbType.String;
				tableColumn66.MaxLength = 50;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "ten_loaidichvu";
				tableColumn67.DataType = DbType.String;
				tableColumn67.MaxLength = 255;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "stt_hthi_dichvu";
				tableColumn68.DataType = DbType.Int16;
				tableColumn68.MaxLength = 0;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = false;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "stt_hthi_loaidvu";
				tableColumn69.DataType = DbType.Int32;
				tableColumn69.MaxLength = 0;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "NHOM_CLS";
				tableColumn70.DataType = DbType.String;
				tableColumn70.MaxLength = 255;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "ten_khoa_thuchien_chitiet";
				tableColumn71.DataType = DbType.String;
				tableColumn71.MaxLength = 100;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = false;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "ma_khoa_thuchien_chitiet";
				tableColumn72.DataType = DbType.String;
				tableColumn72.MaxLength = 20;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = false;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "ten_khoa_thuchien";
				tableColumn73.DataType = DbType.String;
				tableColumn73.MaxLength = 100;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = false;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "ma_khoa_thuchien";
				tableColumn74.DataType = DbType.String;
				tableColumn74.MaxLength = 20;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = false;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "ten_phong_thuchien_chitiet";
				tableColumn75.DataType = DbType.String;
				tableColumn75.MaxLength = 100;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = false;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "ma_phong_thuchien_chitiet";
				tableColumn76.DataType = DbType.String;
				tableColumn76.MaxLength = 20;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = false;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "ten_phong_thuchien";
				tableColumn77.DataType = DbType.String;
				tableColumn77.MaxLength = 100;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = false;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "ma_phong_thuchien";
				tableColumn78.DataType = DbType.String;
				tableColumn78.MaxLength = 20;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = false;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "ten_donvitinh";
				tableColumn79.DataType = DbType.String;
				tableColumn79.MaxLength = 255;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "ten_phuongphapthu";
				tableColumn80.DataType = DbType.String;
				tableColumn80.MaxLength = 255;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = true;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "ten_nhombaocao_chitiet";
				tableColumn81.DataType = DbType.String;
				tableColumn81.MaxLength = 255;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "ten_vungkhaosat_chitiet";
				tableColumn82.DataType = DbType.AnsiString;
				tableColumn82.MaxLength = 1;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = false;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "ten_nhombaocao_dichvu";
				tableColumn83.DataType = DbType.String;
				tableColumn83.MaxLength = 255;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = false;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "ten_nhominphieucls";
				tableColumn84.DataType = DbType.String;
				tableColumn84.MaxLength = 255;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = false;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "nhom_in_cls";
				tableColumn85.DataType = DbType.String;
				tableColumn85.MaxLength = 20;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = true;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "nhom_baocao_dichvu";
				tableColumn86.DataType = DbType.String;
				tableColumn86.MaxLength = 20;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = true;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "stt_hthi_nhominphieucls";
				tableColumn87.DataType = DbType.Int32;
				tableColumn87.MaxLength = 0;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = false;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "co_qhe";
				tableColumn88.DataType = DbType.Int32;
				tableColumn88.MaxLength = 0;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = false;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				table.Columns.Add(tableColumn88);
				RecordBase<VDmucDichvuclsChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_dichvucls_chitiet", table);
			}
		}

		// Token: 0x06005371 RID: 21361 RVA: 0x0014D6B0 File Offset: 0x0014B8B0
		public static Query CreateQuery()
		{
			return new Query(VDmucDichvuclsChitiet.Schema);
		}

		// Token: 0x06005372 RID: 21362 RVA: 0x0014D6CC File Offset: 0x0014B8CC
		public VDmucDichvuclsChitiet()
		{
			VDmucDichvuclsChitiet.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005373 RID: 21363 RVA: 0x0014D6EC File Offset: 0x0014B8EC
		public VDmucDichvuclsChitiet(bool useDatabaseDefaults)
		{
			VDmucDichvuclsChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005374 RID: 21364 RVA: 0x0014D720 File Offset: 0x0014B920
		public VDmucDichvuclsChitiet(object keyID)
		{
			VDmucDichvuclsChitiet.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005375 RID: 21365 RVA: 0x0014D739 File Offset: 0x0014B939
		public VDmucDichvuclsChitiet(string columnName, object columnValue)
		{
			VDmucDichvuclsChitiet.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001C53 RID: 7251
		// (get) Token: 0x06005376 RID: 21366 RVA: 0x0014D754 File Offset: 0x0014B954
		// (set) Token: 0x06005377 RID: 21367 RVA: 0x0014D771 File Offset: 0x0014B971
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

		// Token: 0x17001C54 RID: 7252
		// (get) Token: 0x06005378 RID: 21368 RVA: 0x0014D788 File Offset: 0x0014B988
		// (set) Token: 0x06005379 RID: 21369 RVA: 0x0014D7A5 File Offset: 0x0014B9A5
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

		// Token: 0x17001C55 RID: 7253
		// (get) Token: 0x0600537A RID: 21370 RVA: 0x0014D7B8 File Offset: 0x0014B9B8
		// (set) Token: 0x0600537B RID: 21371 RVA: 0x0014D7D5 File Offset: 0x0014B9D5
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

		// Token: 0x17001C56 RID: 7254
		// (get) Token: 0x0600537C RID: 21372 RVA: 0x0014D7E8 File Offset: 0x0014B9E8
		// (set) Token: 0x0600537D RID: 21373 RVA: 0x0014D805 File Offset: 0x0014BA05
		[XmlAttribute("MaQd")]
		[Bindable(true)]
		public string MaQd
		{
			get
			{
				return this.GetColumnValue<string>("ma_QD");
			}
			set
			{
				base.SetColumnValue("ma_QD", value);
			}
		}

		// Token: 0x17001C57 RID: 7255
		// (get) Token: 0x0600537E RID: 21374 RVA: 0x0014D818 File Offset: 0x0014BA18
		// (set) Token: 0x0600537F RID: 21375 RVA: 0x0014D835 File Offset: 0x0014BA35
		[Bindable(true)]
		[XmlAttribute("SttDmbhyt")]
		public string SttDmbhyt
		{
			get
			{
				return this.GetColumnValue<string>("stt_dmbhyt");
			}
			set
			{
				base.SetColumnValue("stt_dmbhyt", value);
			}
		}

		// Token: 0x17001C58 RID: 7256
		// (get) Token: 0x06005380 RID: 21376 RVA: 0x0014D848 File Offset: 0x0014BA48
		// (set) Token: 0x06005381 RID: 21377 RVA: 0x0014D865 File Offset: 0x0014BA65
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

		// Token: 0x17001C59 RID: 7257
		// (get) Token: 0x06005382 RID: 21378 RVA: 0x0014D878 File Offset: 0x0014BA78
		// (set) Token: 0x06005383 RID: 21379 RVA: 0x0014D895 File Offset: 0x0014BA95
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

		// Token: 0x17001C5A RID: 7258
		// (get) Token: 0x06005384 RID: 21380 RVA: 0x0014D8A8 File Offset: 0x0014BAA8
		// (set) Token: 0x06005385 RID: 21381 RVA: 0x0014D8C5 File Offset: 0x0014BAC5
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public short IdDichvu
		{
			get
			{
				return this.GetColumnValue<short>("id_dichvu");
			}
			set
			{
				base.SetColumnValue("id_dichvu", value);
			}
		}

		// Token: 0x17001C5B RID: 7259
		// (get) Token: 0x06005386 RID: 21382 RVA: 0x0014D8DC File Offset: 0x0014BADC
		// (set) Token: 0x06005387 RID: 21383 RVA: 0x0014D8F9 File Offset: 0x0014BAF9
		[Bindable(true)]
		[XmlAttribute("MaDonvitinh")]
		public string MaDonvitinh
		{
			get
			{
				return this.GetColumnValue<string>("ma_donvitinh");
			}
			set
			{
				base.SetColumnValue("ma_donvitinh", value);
			}
		}

		// Token: 0x17001C5C RID: 7260
		// (get) Token: 0x06005388 RID: 21384 RVA: 0x0014D90C File Offset: 0x0014BB0C
		// (set) Token: 0x06005389 RID: 21385 RVA: 0x0014D929 File Offset: 0x0014BB29
		[Bindable(true)]
		[XmlAttribute("BinhthuongNam")]
		public string BinhthuongNam
		{
			get
			{
				return this.GetColumnValue<string>("binhthuong_nam");
			}
			set
			{
				base.SetColumnValue("binhthuong_nam", value);
			}
		}

		// Token: 0x17001C5D RID: 7261
		// (get) Token: 0x0600538A RID: 21386 RVA: 0x0014D93C File Offset: 0x0014BB3C
		// (set) Token: 0x0600538B RID: 21387 RVA: 0x0014D959 File Offset: 0x0014BB59
		[XmlAttribute("BinhthuongNu")]
		[Bindable(true)]
		public string BinhthuongNu
		{
			get
			{
				return this.GetColumnValue<string>("binhthuong_nu");
			}
			set
			{
				base.SetColumnValue("binhthuong_nu", value);
			}
		}

		// Token: 0x17001C5E RID: 7262
		// (get) Token: 0x0600538C RID: 21388 RVA: 0x0014D96C File Offset: 0x0014BB6C
		// (set) Token: 0x0600538D RID: 21389 RVA: 0x0014D989 File Offset: 0x0014BB89
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return this.GetColumnValue<byte?>("trang_thai");
			}
			set
			{
				base.SetColumnValue("trang_thai", value);
			}
		}

		// Token: 0x17001C5F RID: 7263
		// (get) Token: 0x0600538E RID: 21390 RVA: 0x0014D9A0 File Offset: 0x0014BBA0
		// (set) Token: 0x0600538F RID: 21391 RVA: 0x0014D9BD File Offset: 0x0014BBBD
		[XmlAttribute("HienThi")]
		[Bindable(true)]
		public byte? HienThi
		{
			get
			{
				return this.GetColumnValue<byte?>("hien_thi");
			}
			set
			{
				base.SetColumnValue("hien_thi", value);
			}
		}

		// Token: 0x17001C60 RID: 7264
		// (get) Token: 0x06005390 RID: 21392 RVA: 0x0014D9D4 File Offset: 0x0014BBD4
		// (set) Token: 0x06005391 RID: 21393 RVA: 0x0014D9F1 File Offset: 0x0014BBF1
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal? DonGia
		{
			get
			{
				return this.GetColumnValue<decimal?>("don_gia");
			}
			set
			{
				base.SetColumnValue("don_gia", value);
			}
		}

		// Token: 0x17001C61 RID: 7265
		// (get) Token: 0x06005392 RID: 21394 RVA: 0x0014DA08 File Offset: 0x0014BC08
		// (set) Token: 0x06005393 RID: 21395 RVA: 0x0014DA25 File Offset: 0x0014BC25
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

		// Token: 0x17001C62 RID: 7266
		// (get) Token: 0x06005394 RID: 21396 RVA: 0x0014DA38 File Offset: 0x0014BC38
		// (set) Token: 0x06005395 RID: 21397 RVA: 0x0014DA55 File Offset: 0x0014BC55
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public int? SttHthi
		{
			get
			{
				return this.GetColumnValue<int?>("stt_hthi");
			}
			set
			{
				base.SetColumnValue("stt_hthi", value);
			}
		}

		// Token: 0x17001C63 RID: 7267
		// (get) Token: 0x06005396 RID: 21398 RVA: 0x0014DA6C File Offset: 0x0014BC6C
		// (set) Token: 0x06005397 RID: 21399 RVA: 0x0014DA89 File Offset: 0x0014BC89
		[XmlAttribute("IdKhoaThuchien")]
		[Bindable(true)]
		public short? IdKhoaThuchien
		{
			get
			{
				return this.GetColumnValue<short?>("id_khoa_thuchien");
			}
			set
			{
				base.SetColumnValue("id_khoa_thuchien", value);
			}
		}

		// Token: 0x17001C64 RID: 7268
		// (get) Token: 0x06005398 RID: 21400 RVA: 0x0014DAA0 File Offset: 0x0014BCA0
		// (set) Token: 0x06005399 RID: 21401 RVA: 0x0014DABD File Offset: 0x0014BCBD
		[Bindable(true)]
		[XmlAttribute("IdPhongThuchien")]
		public short? IdPhongThuchien
		{
			get
			{
				return this.GetColumnValue<short?>("id_phong_thuchien");
			}
			set
			{
				base.SetColumnValue("id_phong_thuchien", value);
			}
		}

		// Token: 0x17001C65 RID: 7269
		// (get) Token: 0x0600539A RID: 21402 RVA: 0x0014DAD4 File Offset: 0x0014BCD4
		// (set) Token: 0x0600539B RID: 21403 RVA: 0x0014DAF1 File Offset: 0x0014BCF1
		[XmlAttribute("ChiDan")]
		[Bindable(true)]
		public string ChiDan
		{
			get
			{
				return this.GetColumnValue<string>("chi_dan");
			}
			set
			{
				base.SetColumnValue("chi_dan", value);
			}
		}

		// Token: 0x17001C66 RID: 7270
		// (get) Token: 0x0600539C RID: 21404 RVA: 0x0014DB04 File Offset: 0x0014BD04
		// (set) Token: 0x0600539D RID: 21405 RVA: 0x0014DB21 File Offset: 0x0014BD21
		[Bindable(true)]
		[XmlAttribute("NhomBaocao")]
		public string NhomBaocao
		{
			get
			{
				return this.GetColumnValue<string>("nhom_baocao");
			}
			set
			{
				base.SetColumnValue("nhom_baocao", value);
			}
		}

		// Token: 0x17001C67 RID: 7271
		// (get) Token: 0x0600539E RID: 21406 RVA: 0x0014DB34 File Offset: 0x0014BD34
		// (set) Token: 0x0600539F RID: 21407 RVA: 0x0014DB51 File Offset: 0x0014BD51
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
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

		// Token: 0x17001C68 RID: 7272
		// (get) Token: 0x060053A0 RID: 21408 RVA: 0x0014DB68 File Offset: 0x0014BD68
		// (set) Token: 0x060053A1 RID: 21409 RVA: 0x0014DB85 File Offset: 0x0014BD85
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

		// Token: 0x17001C69 RID: 7273
		// (get) Token: 0x060053A2 RID: 21410 RVA: 0x0014DB98 File Offset: 0x0014BD98
		// (set) Token: 0x060053A3 RID: 21411 RVA: 0x0014DBB5 File Offset: 0x0014BDB5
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

		// Token: 0x17001C6A RID: 7274
		// (get) Token: 0x060053A4 RID: 21412 RVA: 0x0014DBCC File Offset: 0x0014BDCC
		// (set) Token: 0x060053A5 RID: 21413 RVA: 0x0014DBE9 File Offset: 0x0014BDE9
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

		// Token: 0x17001C6B RID: 7275
		// (get) Token: 0x060053A6 RID: 21414 RVA: 0x0014DBFC File Offset: 0x0014BDFC
		// (set) Token: 0x060053A7 RID: 21415 RVA: 0x0014DC19 File Offset: 0x0014BE19
		[XmlAttribute("MaKhoathuchien")]
		[Bindable(true)]
		public string MaKhoathuchien
		{
			get
			{
				return this.GetColumnValue<string>("ma_khoathuchien");
			}
			set
			{
				base.SetColumnValue("ma_khoathuchien", value);
			}
		}

		// Token: 0x17001C6C RID: 7276
		// (get) Token: 0x060053A8 RID: 21416 RVA: 0x0014DC2C File Offset: 0x0014BE2C
		// (set) Token: 0x060053A9 RID: 21417 RVA: 0x0014DC49 File Offset: 0x0014BE49
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte? TuTuc
		{
			get
			{
				return this.GetColumnValue<byte?>("tu_tuc");
			}
			set
			{
				base.SetColumnValue("tu_tuc", value);
			}
		}

		// Token: 0x17001C6D RID: 7277
		// (get) Token: 0x060053AA RID: 21418 RVA: 0x0014DC60 File Offset: 0x0014BE60
		// (set) Token: 0x060053AB RID: 21419 RVA: 0x0014DC7D File Offset: 0x0014BE7D
		[Bindable(true)]
		[XmlAttribute("GiaBhyt")]
		public decimal? GiaBhyt
		{
			get
			{
				return this.GetColumnValue<decimal?>("gia_bhyt");
			}
			set
			{
				base.SetColumnValue("gia_bhyt", value);
			}
		}

		// Token: 0x17001C6E RID: 7278
		// (get) Token: 0x060053AC RID: 21420 RVA: 0x0014DC94 File Offset: 0x0014BE94
		// (set) Token: 0x060053AD RID: 21421 RVA: 0x0014DCB1 File Offset: 0x0014BEB1
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_dungtuyen");
			}
			set
			{
				base.SetColumnValue("phuthu_dungtuyen", value);
			}
		}

		// Token: 0x17001C6F RID: 7279
		// (get) Token: 0x060053AE RID: 21422 RVA: 0x0014DCC8 File Offset: 0x0014BEC8
		// (set) Token: 0x060053AF RID: 21423 RVA: 0x0014DCE5 File Offset: 0x0014BEE5
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_traituyen");
			}
			set
			{
				base.SetColumnValue("phuthu_traituyen", value);
			}
		}

		// Token: 0x17001C70 RID: 7280
		// (get) Token: 0x060053B0 RID: 21424 RVA: 0x0014DCFC File Offset: 0x0014BEFC
		// (set) Token: 0x060053B1 RID: 21425 RVA: 0x0014DD19 File Offset: 0x0014BF19
		[XmlAttribute("CoChitiet")]
		[Bindable(true)]
		public byte? CoChitiet
		{
			get
			{
				return this.GetColumnValue<byte?>("co_chitiet");
			}
			set
			{
				base.SetColumnValue("co_chitiet", value);
			}
		}

		// Token: 0x17001C71 RID: 7281
		// (get) Token: 0x060053B2 RID: 21426 RVA: 0x0014DD30 File Offset: 0x0014BF30
		// (set) Token: 0x060053B3 RID: 21427 RVA: 0x0014DD4D File Offset: 0x0014BF4D
		[Bindable(true)]
		[XmlAttribute("IdCha")]
		public int? IdCha
		{
			get
			{
				return this.GetColumnValue<int?>("id_cha");
			}
			set
			{
				base.SetColumnValue("id_cha", value);
			}
		}

		// Token: 0x17001C72 RID: 7282
		// (get) Token: 0x060053B4 RID: 21428 RVA: 0x0014DD64 File Offset: 0x0014BF64
		// (set) Token: 0x060053B5 RID: 21429 RVA: 0x0014DD81 File Offset: 0x0014BF81
		[XmlAttribute("IdVungkhaosat")]
		[Bindable(true)]
		public int? IdVungkhaosat
		{
			get
			{
				return this.GetColumnValue<int?>("id_vungkhaosat");
			}
			set
			{
				base.SetColumnValue("id_vungkhaosat", value);
			}
		}

		// Token: 0x17001C73 RID: 7283
		// (get) Token: 0x060053B6 RID: 21430 RVA: 0x0014DD98 File Offset: 0x0014BF98
		// (set) Token: 0x060053B7 RID: 21431 RVA: 0x0014DDB5 File Offset: 0x0014BFB5
		[Bindable(true)]
		[XmlAttribute("Bodypart")]
		public string Bodypart
		{
			get
			{
				return this.GetColumnValue<string>("Bodypart");
			}
			set
			{
				base.SetColumnValue("Bodypart", value);
			}
		}

		// Token: 0x17001C74 RID: 7284
		// (get) Token: 0x060053B8 RID: 21432 RVA: 0x0014DDC8 File Offset: 0x0014BFC8
		// (set) Token: 0x060053B9 RID: 21433 RVA: 0x0014DDE5 File Offset: 0x0014BFE5
		[Bindable(true)]
		[XmlAttribute("ViewPosition")]
		public string ViewPosition
		{
			get
			{
				return this.GetColumnValue<string>("ViewPosition");
			}
			set
			{
				base.SetColumnValue("ViewPosition", value);
			}
		}

		// Token: 0x17001C75 RID: 7285
		// (get) Token: 0x060053BA RID: 21434 RVA: 0x0014DDF8 File Offset: 0x0014BFF8
		// (set) Token: 0x060053BB RID: 21435 RVA: 0x0014DE15 File Offset: 0x0014C015
		[Bindable(true)]
		[XmlAttribute("MauChuan")]
		public string MauChuan
		{
			get
			{
				return this.GetColumnValue<string>("mau_chuan");
			}
			set
			{
				base.SetColumnValue("mau_chuan", value);
			}
		}

		// Token: 0x17001C76 RID: 7286
		// (get) Token: 0x060053BC RID: 21436 RVA: 0x0014DE28 File Offset: 0x0014C028
		// (set) Token: 0x060053BD RID: 21437 RVA: 0x0014DE45 File Offset: 0x0014C045
		[XmlAttribute("MauCanhan")]
		[Bindable(true)]
		public string MauCanhan
		{
			get
			{
				return this.GetColumnValue<string>("mau_canhan");
			}
			set
			{
				base.SetColumnValue("mau_canhan", value);
			}
		}

		// Token: 0x17001C77 RID: 7287
		// (get) Token: 0x060053BE RID: 21438 RVA: 0x0014DE58 File Offset: 0x0014C058
		// (set) Token: 0x060053BF RID: 21439 RVA: 0x0014DE75 File Offset: 0x0014C075
		[Bindable(true)]
		[XmlAttribute("LaChiphithem")]
		public byte? LaChiphithem
		{
			get
			{
				return this.GetColumnValue<byte?>("la_chiphithem");
			}
			set
			{
				base.SetColumnValue("la_chiphithem", value);
			}
		}

		// Token: 0x17001C78 RID: 7288
		// (get) Token: 0x060053C0 RID: 21440 RVA: 0x0014DE8C File Offset: 0x0014C08C
		// (set) Token: 0x060053C1 RID: 21441 RVA: 0x0014DEA9 File Offset: 0x0014C0A9
		[Bindable(true)]
		[XmlAttribute("SoluongChitieu")]
		public int? SoluongChitieu
		{
			get
			{
				return this.GetColumnValue<int?>("soluong_chitieu");
			}
			set
			{
				base.SetColumnValue("soluong_chitieu", value);
			}
		}

		// Token: 0x17001C79 RID: 7289
		// (get) Token: 0x060053C2 RID: 21442 RVA: 0x0014DEC0 File Offset: 0x0014C0C0
		// (set) Token: 0x060053C3 RID: 21443 RVA: 0x0014DEDD File Offset: 0x0014C0DD
		[Bindable(true)]
		[XmlAttribute("MaPhuongphapthu")]
		public string MaPhuongphapthu
		{
			get
			{
				return this.GetColumnValue<string>("ma_phuongphapthu");
			}
			set
			{
				base.SetColumnValue("ma_phuongphapthu", value);
			}
		}

		// Token: 0x17001C7A RID: 7290
		// (get) Token: 0x060053C4 RID: 21444 RVA: 0x0014DEF0 File Offset: 0x0014C0F0
		// (set) Token: 0x060053C5 RID: 21445 RVA: 0x0014DF0D File Offset: 0x0014C10D
		[XmlAttribute("KihieuDinhtinhDat")]
		[Bindable(true)]
		public string KihieuDinhtinhDat
		{
			get
			{
				return this.GetColumnValue<string>("kihieu_dinhtinh_dat");
			}
			set
			{
				base.SetColumnValue("kihieu_dinhtinh_dat", value);
			}
		}

		// Token: 0x17001C7B RID: 7291
		// (get) Token: 0x060053C6 RID: 21446 RVA: 0x0014DF20 File Offset: 0x0014C120
		// (set) Token: 0x060053C7 RID: 21447 RVA: 0x0014DF3D File Offset: 0x0014C13D
		[Bindable(true)]
		[XmlAttribute("IdCamchidinhchungphieu")]
		public string IdCamchidinhchungphieu
		{
			get
			{
				return this.GetColumnValue<string>("id_camchidinhchungphieu");
			}
			set
			{
				base.SetColumnValue("id_camchidinhchungphieu", value);
			}
		}

		// Token: 0x17001C7C RID: 7292
		// (get) Token: 0x060053C8 RID: 21448 RVA: 0x0014DF50 File Offset: 0x0014C150
		// (set) Token: 0x060053C9 RID: 21449 RVA: 0x0014DF6D File Offset: 0x0014C16D
		[XmlAttribute("SingleService")]
		[Bindable(true)]
		public byte? SingleService
		{
			get
			{
				return this.GetColumnValue<byte?>("single_service");
			}
			set
			{
				base.SetColumnValue("single_service", value);
			}
		}

		// Token: 0x17001C7D RID: 7293
		// (get) Token: 0x060053CA RID: 21450 RVA: 0x0014DF84 File Offset: 0x0014C184
		// (set) Token: 0x060053CB RID: 21451 RVA: 0x0014DFA1 File Offset: 0x0014C1A1
		[XmlAttribute("NhomInphoiBHYT")]
		[Bindable(true)]
		public string NhomInphoiBHYT
		{
			get
			{
				return this.GetColumnValue<string>("nhom_inphoiBHYT");
			}
			set
			{
				base.SetColumnValue("nhom_inphoiBHYT", value);
			}
		}

		// Token: 0x17001C7E RID: 7294
		// (get) Token: 0x060053CC RID: 21452 RVA: 0x0014DFB4 File Offset: 0x0014C1B4
		// (set) Token: 0x060053CD RID: 21453 RVA: 0x0014DFD1 File Offset: 0x0014C1D1
		[XmlAttribute("LaDvuKiemnghiem")]
		[Bindable(true)]
		public byte? LaDvuKiemnghiem
		{
			get
			{
				return this.GetColumnValue<byte?>("la_dvu_kiemnghiem");
			}
			set
			{
				base.SetColumnValue("la_dvu_kiemnghiem", value);
			}
		}

		// Token: 0x17001C7F RID: 7295
		// (get) Token: 0x060053CE RID: 21454 RVA: 0x0014DFE8 File Offset: 0x0014C1E8
		// (set) Token: 0x060053CF RID: 21455 RVA: 0x0014E005 File Offset: 0x0014C205
		[Bindable(true)]
		[XmlAttribute("LoaiPttt")]
		public string LoaiPttt
		{
			get
			{
				return this.GetColumnValue<string>("loai_pttt");
			}
			set
			{
				base.SetColumnValue("loai_pttt", value);
			}
		}

		// Token: 0x17001C80 RID: 7296
		// (get) Token: 0x060053D0 RID: 21456 RVA: 0x0014E018 File Offset: 0x0014C218
		// (set) Token: 0x060053D1 RID: 21457 RVA: 0x0014E035 File Offset: 0x0014C235
		[Bindable(true)]
		[XmlAttribute("PpVocam")]
		public string PpVocam
		{
			get
			{
				return this.GetColumnValue<string>("pp_vocam");
			}
			set
			{
				base.SetColumnValue("pp_vocam", value);
			}
		}

		// Token: 0x17001C81 RID: 7297
		// (get) Token: 0x060053D2 RID: 21458 RVA: 0x0014E048 File Offset: 0x0014C248
		// (set) Token: 0x060053D3 RID: 21459 RVA: 0x0014E065 File Offset: 0x0014C265
		[Bindable(true)]
		[XmlAttribute("NgayBatdau")]
		public DateTime? NgayBatdau
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_batdau");
			}
			set
			{
				base.SetColumnValue("ngay_batdau", value);
			}
		}

		// Token: 0x17001C82 RID: 7298
		// (get) Token: 0x060053D4 RID: 21460 RVA: 0x0014E07C File Offset: 0x0014C27C
		// (set) Token: 0x060053D5 RID: 21461 RVA: 0x0014E099 File Offset: 0x0014C299
		[XmlAttribute("NgayCongbo")]
		[Bindable(true)]
		public DateTime? NgayCongbo
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_congbo");
			}
			set
			{
				base.SetColumnValue("ngay_congbo", value);
			}
		}

		// Token: 0x17001C83 RID: 7299
		// (get) Token: 0x060053D6 RID: 21462 RVA: 0x0014E0B0 File Offset: 0x0014C2B0
		// (set) Token: 0x060053D7 RID: 21463 RVA: 0x0014E0CD File Offset: 0x0014C2CD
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

		// Token: 0x17001C84 RID: 7300
		// (get) Token: 0x060053D8 RID: 21464 RVA: 0x0014E0E4 File Offset: 0x0014C2E4
		// (set) Token: 0x060053D9 RID: 21465 RVA: 0x0014E101 File Offset: 0x0014C301
		[XmlAttribute("XmlMadichvu")]
		[Bindable(true)]
		public string XmlMadichvu
		{
			get
			{
				return this.GetColumnValue<string>("xml_madichvu");
			}
			set
			{
				base.SetColumnValue("xml_madichvu", value);
			}
		}

		// Token: 0x17001C85 RID: 7301
		// (get) Token: 0x060053DA RID: 21466 RVA: 0x0014E114 File Offset: 0x0014C314
		// (set) Token: 0x060053DB RID: 21467 RVA: 0x0014E131 File Offset: 0x0014C331
		[XmlAttribute("XmlMachiso")]
		[Bindable(true)]
		public string XmlMachiso
		{
			get
			{
				return this.GetColumnValue<string>("xml_machiso");
			}
			set
			{
				base.SetColumnValue("xml_machiso", value);
			}
		}

		// Token: 0x17001C86 RID: 7302
		// (get) Token: 0x060053DC RID: 21468 RVA: 0x0014E144 File Offset: 0x0014C344
		// (set) Token: 0x060053DD RID: 21469 RVA: 0x0014E161 File Offset: 0x0014C361
		[XmlAttribute("XmlTenchiso")]
		[Bindable(true)]
		public string XmlTenchiso
		{
			get
			{
				return this.GetColumnValue<string>("xml_tenchiso");
			}
			set
			{
				base.SetColumnValue("xml_tenchiso", value);
			}
		}

		// Token: 0x17001C87 RID: 7303
		// (get) Token: 0x060053DE RID: 21470 RVA: 0x0014E174 File Offset: 0x0014C374
		// (set) Token: 0x060053DF RID: 21471 RVA: 0x0014E191 File Offset: 0x0014C391
		[XmlAttribute("XmlMamay")]
		[Bindable(true)]
		public string XmlMamay
		{
			get
			{
				return this.GetColumnValue<string>("xml_mamay");
			}
			set
			{
				base.SetColumnValue("xml_mamay", value);
			}
		}

		// Token: 0x17001C88 RID: 7304
		// (get) Token: 0x060053E0 RID: 21472 RVA: 0x0014E1A4 File Offset: 0x0014C3A4
		// (set) Token: 0x060053E1 RID: 21473 RVA: 0x0014E1C1 File Offset: 0x0014C3C1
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

		// Token: 0x17001C89 RID: 7305
		// (get) Token: 0x060053E2 RID: 21474 RVA: 0x0014E1D8 File Offset: 0x0014C3D8
		// (set) Token: 0x060053E3 RID: 21475 RVA: 0x0014E1F5 File Offset: 0x0014C3F5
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

		// Token: 0x17001C8A RID: 7306
		// (get) Token: 0x060053E4 RID: 21476 RVA: 0x0014E208 File Offset: 0x0014C408
		// (set) Token: 0x060053E5 RID: 21477 RVA: 0x0014E225 File Offset: 0x0014C425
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

		// Token: 0x17001C8B RID: 7307
		// (get) Token: 0x060053E6 RID: 21478 RVA: 0x0014E238 File Offset: 0x0014C438
		// (set) Token: 0x060053E7 RID: 21479 RVA: 0x0014E255 File Offset: 0x0014C455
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

		// Token: 0x17001C8C RID: 7308
		// (get) Token: 0x060053E8 RID: 21480 RVA: 0x0014E268 File Offset: 0x0014C468
		// (set) Token: 0x060053E9 RID: 21481 RVA: 0x0014E285 File Offset: 0x0014C485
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

		// Token: 0x17001C8D RID: 7309
		// (get) Token: 0x060053EA RID: 21482 RVA: 0x0014E298 File Offset: 0x0014C498
		// (set) Token: 0x060053EB RID: 21483 RVA: 0x0014E2B5 File Offset: 0x0014C4B5
		[XmlAttribute("DichvuKtc")]
		[Bindable(true)]
		public short? DichvuKtc
		{
			get
			{
				return this.GetColumnValue<short?>("dichvu_ktc");
			}
			set
			{
				base.SetColumnValue("dichvu_ktc", value);
			}
		}

		// Token: 0x17001C8E RID: 7310
		// (get) Token: 0x060053EC RID: 21484 RVA: 0x0014E2CC File Offset: 0x0014C4CC
		// (set) Token: 0x060053ED RID: 21485 RVA: 0x0014E2E9 File Offset: 0x0014C4E9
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

		// Token: 0x17001C8F RID: 7311
		// (get) Token: 0x060053EE RID: 21486 RVA: 0x0014E300 File Offset: 0x0014C500
		// (set) Token: 0x060053EF RID: 21487 RVA: 0x0014E31D File Offset: 0x0014C51D
		[XmlAttribute("Idvungkhaosat")]
		[Bindable(true)]
		public int? Idvungkhaosat
		{
			get
			{
				return this.GetColumnValue<int?>("idvungkhaosat");
			}
			set
			{
				base.SetColumnValue("idvungkhaosat", value);
			}
		}

		// Token: 0x17001C90 RID: 7312
		// (get) Token: 0x060053F0 RID: 21488 RVA: 0x0014E334 File Offset: 0x0014C534
		// (set) Token: 0x060053F1 RID: 21489 RVA: 0x0014E351 File Offset: 0x0014C551
		[Bindable(true)]
		[XmlAttribute("Tenvungkhaosat")]
		public string Tenvungkhaosat
		{
			get
			{
				return this.GetColumnValue<string>("tenvungkhaosat");
			}
			set
			{
				base.SetColumnValue("tenvungkhaosat", value);
			}
		}

		// Token: 0x17001C91 RID: 7313
		// (get) Token: 0x060053F2 RID: 21490 RVA: 0x0014E364 File Offset: 0x0014C564
		// (set) Token: 0x060053F3 RID: 21491 RVA: 0x0014E381 File Offset: 0x0014C581
		[XmlAttribute("HienthiChitiet")]
		[Bindable(true)]
		public byte? HienthiChitiet
		{
			get
			{
				return this.GetColumnValue<byte?>("hienthi_chitiet");
			}
			set
			{
				base.SetColumnValue("hienthi_chitiet", value);
			}
		}

		// Token: 0x17001C92 RID: 7314
		// (get) Token: 0x060053F4 RID: 21492 RVA: 0x0014E398 File Offset: 0x0014C598
		// (set) Token: 0x060053F5 RID: 21493 RVA: 0x0014E3B5 File Offset: 0x0014C5B5
		[Bindable(true)]
		[XmlAttribute("IdKhoaThuchienDichvu")]
		public short? IdKhoaThuchienDichvu
		{
			get
			{
				return this.GetColumnValue<short?>("id_khoa_thuchien_dichvu");
			}
			set
			{
				base.SetColumnValue("id_khoa_thuchien_dichvu", value);
			}
		}

		// Token: 0x17001C93 RID: 7315
		// (get) Token: 0x060053F6 RID: 21494 RVA: 0x0014E3CC File Offset: 0x0014C5CC
		// (set) Token: 0x060053F7 RID: 21495 RVA: 0x0014E3E9 File Offset: 0x0014C5E9
		[XmlAttribute("ChidanDichvu")]
		[Bindable(true)]
		public string ChidanDichvu
		{
			get
			{
				return this.GetColumnValue<string>("chidan_dichvu");
			}
			set
			{
				base.SetColumnValue("chidan_dichvu", value);
			}
		}

		// Token: 0x17001C94 RID: 7316
		// (get) Token: 0x060053F8 RID: 21496 RVA: 0x0014E3FC File Offset: 0x0014C5FC
		// (set) Token: 0x060053F9 RID: 21497 RVA: 0x0014E419 File Offset: 0x0014C619
		[Bindable(true)]
		[XmlAttribute("MaLoaidichvu")]
		public string MaLoaidichvu
		{
			get
			{
				return this.GetColumnValue<string>("ma_loaidichvu");
			}
			set
			{
				base.SetColumnValue("ma_loaidichvu", value);
			}
		}

		// Token: 0x17001C95 RID: 7317
		// (get) Token: 0x060053FA RID: 21498 RVA: 0x0014E42C File Offset: 0x0014C62C
		// (set) Token: 0x060053FB RID: 21499 RVA: 0x0014E449 File Offset: 0x0014C649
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

		// Token: 0x17001C96 RID: 7318
		// (get) Token: 0x060053FC RID: 21500 RVA: 0x0014E45C File Offset: 0x0014C65C
		// (set) Token: 0x060053FD RID: 21501 RVA: 0x0014E479 File Offset: 0x0014C679
		[XmlAttribute("SttHthiDichvu")]
		[Bindable(true)]
		public short SttHthiDichvu
		{
			get
			{
				return this.GetColumnValue<short>("stt_hthi_dichvu");
			}
			set
			{
				base.SetColumnValue("stt_hthi_dichvu", value);
			}
		}

		// Token: 0x17001C97 RID: 7319
		// (get) Token: 0x060053FE RID: 21502 RVA: 0x0014E490 File Offset: 0x0014C690
		// (set) Token: 0x060053FF RID: 21503 RVA: 0x0014E4AD File Offset: 0x0014C6AD
		[Bindable(true)]
		[XmlAttribute("SttHthiLoaidvu")]
		public int? SttHthiLoaidvu
		{
			get
			{
				return this.GetColumnValue<int?>("stt_hthi_loaidvu");
			}
			set
			{
				base.SetColumnValue("stt_hthi_loaidvu", value);
			}
		}

		// Token: 0x17001C98 RID: 7320
		// (get) Token: 0x06005400 RID: 21504 RVA: 0x0014E4C4 File Offset: 0x0014C6C4
		// (set) Token: 0x06005401 RID: 21505 RVA: 0x0014E4E1 File Offset: 0x0014C6E1
		[Bindable(true)]
		[XmlAttribute("NhomCls")]
		public string NhomCls
		{
			get
			{
				return this.GetColumnValue<string>("NHOM_CLS");
			}
			set
			{
				base.SetColumnValue("NHOM_CLS", value);
			}
		}

		// Token: 0x17001C99 RID: 7321
		// (get) Token: 0x06005402 RID: 21506 RVA: 0x0014E4F4 File Offset: 0x0014C6F4
		// (set) Token: 0x06005403 RID: 21507 RVA: 0x0014E511 File Offset: 0x0014C711
		[XmlAttribute("TenKhoaThuchienChitiet")]
		[Bindable(true)]
		public string TenKhoaThuchienChitiet
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoa_thuchien_chitiet");
			}
			set
			{
				base.SetColumnValue("ten_khoa_thuchien_chitiet", value);
			}
		}

		// Token: 0x17001C9A RID: 7322
		// (get) Token: 0x06005404 RID: 21508 RVA: 0x0014E524 File Offset: 0x0014C724
		// (set) Token: 0x06005405 RID: 21509 RVA: 0x0014E541 File Offset: 0x0014C741
		[XmlAttribute("MaKhoaThuchienChitiet")]
		[Bindable(true)]
		public string MaKhoaThuchienChitiet
		{
			get
			{
				return this.GetColumnValue<string>("ma_khoa_thuchien_chitiet");
			}
			set
			{
				base.SetColumnValue("ma_khoa_thuchien_chitiet", value);
			}
		}

		// Token: 0x17001C9B RID: 7323
		// (get) Token: 0x06005406 RID: 21510 RVA: 0x0014E554 File Offset: 0x0014C754
		// (set) Token: 0x06005407 RID: 21511 RVA: 0x0014E571 File Offset: 0x0014C771
		[XmlAttribute("TenKhoaThuchien")]
		[Bindable(true)]
		public string TenKhoaThuchien
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoa_thuchien");
			}
			set
			{
				base.SetColumnValue("ten_khoa_thuchien", value);
			}
		}

		// Token: 0x17001C9C RID: 7324
		// (get) Token: 0x06005408 RID: 21512 RVA: 0x0014E584 File Offset: 0x0014C784
		// (set) Token: 0x06005409 RID: 21513 RVA: 0x0014E5A1 File Offset: 0x0014C7A1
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

		// Token: 0x17001C9D RID: 7325
		// (get) Token: 0x0600540A RID: 21514 RVA: 0x0014E5B4 File Offset: 0x0014C7B4
		// (set) Token: 0x0600540B RID: 21515 RVA: 0x0014E5D1 File Offset: 0x0014C7D1
		[Bindable(true)]
		[XmlAttribute("TenPhongThuchienChitiet")]
		public string TenPhongThuchienChitiet
		{
			get
			{
				return this.GetColumnValue<string>("ten_phong_thuchien_chitiet");
			}
			set
			{
				base.SetColumnValue("ten_phong_thuchien_chitiet", value);
			}
		}

		// Token: 0x17001C9E RID: 7326
		// (get) Token: 0x0600540C RID: 21516 RVA: 0x0014E5E4 File Offset: 0x0014C7E4
		// (set) Token: 0x0600540D RID: 21517 RVA: 0x0014E601 File Offset: 0x0014C801
		[Bindable(true)]
		[XmlAttribute("MaPhongThuchienChitiet")]
		public string MaPhongThuchienChitiet
		{
			get
			{
				return this.GetColumnValue<string>("ma_phong_thuchien_chitiet");
			}
			set
			{
				base.SetColumnValue("ma_phong_thuchien_chitiet", value);
			}
		}

		// Token: 0x17001C9F RID: 7327
		// (get) Token: 0x0600540E RID: 21518 RVA: 0x0014E614 File Offset: 0x0014C814
		// (set) Token: 0x0600540F RID: 21519 RVA: 0x0014E631 File Offset: 0x0014C831
		[XmlAttribute("TenPhongThuchien")]
		[Bindable(true)]
		public string TenPhongThuchien
		{
			get
			{
				return this.GetColumnValue<string>("ten_phong_thuchien");
			}
			set
			{
				base.SetColumnValue("ten_phong_thuchien", value);
			}
		}

		// Token: 0x17001CA0 RID: 7328
		// (get) Token: 0x06005410 RID: 21520 RVA: 0x0014E644 File Offset: 0x0014C844
		// (set) Token: 0x06005411 RID: 21521 RVA: 0x0014E661 File Offset: 0x0014C861
		[Bindable(true)]
		[XmlAttribute("MaPhongThuchien")]
		public string MaPhongThuchien
		{
			get
			{
				return this.GetColumnValue<string>("ma_phong_thuchien");
			}
			set
			{
				base.SetColumnValue("ma_phong_thuchien", value);
			}
		}

		// Token: 0x17001CA1 RID: 7329
		// (get) Token: 0x06005412 RID: 21522 RVA: 0x0014E674 File Offset: 0x0014C874
		// (set) Token: 0x06005413 RID: 21523 RVA: 0x0014E691 File Offset: 0x0014C891
		[XmlAttribute("TenDonvitinh")]
		[Bindable(true)]
		public string TenDonvitinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_donvitinh");
			}
			set
			{
				base.SetColumnValue("ten_donvitinh", value);
			}
		}

		// Token: 0x17001CA2 RID: 7330
		// (get) Token: 0x06005414 RID: 21524 RVA: 0x0014E6A4 File Offset: 0x0014C8A4
		// (set) Token: 0x06005415 RID: 21525 RVA: 0x0014E6C1 File Offset: 0x0014C8C1
		[XmlAttribute("TenPhuongphapthu")]
		[Bindable(true)]
		public string TenPhuongphapthu
		{
			get
			{
				return this.GetColumnValue<string>("ten_phuongphapthu");
			}
			set
			{
				base.SetColumnValue("ten_phuongphapthu", value);
			}
		}

		// Token: 0x17001CA3 RID: 7331
		// (get) Token: 0x06005416 RID: 21526 RVA: 0x0014E6D4 File Offset: 0x0014C8D4
		// (set) Token: 0x06005417 RID: 21527 RVA: 0x0014E6F1 File Offset: 0x0014C8F1
		[XmlAttribute("TenNhombaocaoChitiet")]
		[Bindable(true)]
		public string TenNhombaocaoChitiet
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhombaocao_chitiet");
			}
			set
			{
				base.SetColumnValue("ten_nhombaocao_chitiet", value);
			}
		}

		// Token: 0x17001CA4 RID: 7332
		// (get) Token: 0x06005418 RID: 21528 RVA: 0x0014E704 File Offset: 0x0014C904
		// (set) Token: 0x06005419 RID: 21529 RVA: 0x0014E721 File Offset: 0x0014C921
		[XmlAttribute("TenVungkhaosatChitiet")]
		[Bindable(true)]
		public string TenVungkhaosatChitiet
		{
			get
			{
				return this.GetColumnValue<string>("ten_vungkhaosat_chitiet");
			}
			set
			{
				base.SetColumnValue("ten_vungkhaosat_chitiet", value);
			}
		}

		// Token: 0x17001CA5 RID: 7333
		// (get) Token: 0x0600541A RID: 21530 RVA: 0x0014E734 File Offset: 0x0014C934
		// (set) Token: 0x0600541B RID: 21531 RVA: 0x0014E751 File Offset: 0x0014C951
		[Bindable(true)]
		[XmlAttribute("TenNhombaocaoDichvu")]
		public string TenNhombaocaoDichvu
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhombaocao_dichvu");
			}
			set
			{
				base.SetColumnValue("ten_nhombaocao_dichvu", value);
			}
		}

		// Token: 0x17001CA6 RID: 7334
		// (get) Token: 0x0600541C RID: 21532 RVA: 0x0014E764 File Offset: 0x0014C964
		// (set) Token: 0x0600541D RID: 21533 RVA: 0x0014E781 File Offset: 0x0014C981
		[XmlAttribute("TenNhominphieucls")]
		[Bindable(true)]
		public string TenNhominphieucls
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhominphieucls");
			}
			set
			{
				base.SetColumnValue("ten_nhominphieucls", value);
			}
		}

		// Token: 0x17001CA7 RID: 7335
		// (get) Token: 0x0600541E RID: 21534 RVA: 0x0014E794 File Offset: 0x0014C994
		// (set) Token: 0x0600541F RID: 21535 RVA: 0x0014E7B1 File Offset: 0x0014C9B1
		[Bindable(true)]
		[XmlAttribute("NhomInCls")]
		public string NhomInCls
		{
			get
			{
				return this.GetColumnValue<string>("nhom_in_cls");
			}
			set
			{
				base.SetColumnValue("nhom_in_cls", value);
			}
		}

		// Token: 0x17001CA8 RID: 7336
		// (get) Token: 0x06005420 RID: 21536 RVA: 0x0014E7C4 File Offset: 0x0014C9C4
		// (set) Token: 0x06005421 RID: 21537 RVA: 0x0014E7E1 File Offset: 0x0014C9E1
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

		// Token: 0x17001CA9 RID: 7337
		// (get) Token: 0x06005422 RID: 21538 RVA: 0x0014E7F4 File Offset: 0x0014C9F4
		// (set) Token: 0x06005423 RID: 21539 RVA: 0x0014E811 File Offset: 0x0014CA11
		[XmlAttribute("SttHthiNhominphieucls")]
		[Bindable(true)]
		public int SttHthiNhominphieucls
		{
			get
			{
				return this.GetColumnValue<int>("stt_hthi_nhominphieucls");
			}
			set
			{
				base.SetColumnValue("stt_hthi_nhominphieucls", value);
			}
		}

		// Token: 0x17001CAA RID: 7338
		// (get) Token: 0x06005424 RID: 21540 RVA: 0x0014E828 File Offset: 0x0014CA28
		// (set) Token: 0x06005425 RID: 21541 RVA: 0x0014E845 File Offset: 0x0014CA45
		[XmlAttribute("CoQhe")]
		[Bindable(true)]
		public int CoQhe
		{
			get
			{
				return this.GetColumnValue<int>("co_qhe");
			}
			set
			{
				base.SetColumnValue("co_qhe", value);
			}
		}

		// Token: 0x06005426 RID: 21542 RVA: 0x0014E85C File Offset: 0x0014CA5C
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06005427 RID: 21543 RVA: 0x0014E878 File Offset: 0x0014CA78
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002AA RID: 682
		public struct Columns
		{
			// Token: 0x04000F68 RID: 3944
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04000F69 RID: 3945
			public static string MaChitietdichvu = "ma_chitietdichvu";

			// Token: 0x04000F6A RID: 3946
			public static string MaChitietdichvuBhyt = "ma_chitietdichvu_bhyt";

			// Token: 0x04000F6B RID: 3947
			public static string MaQd = "ma_QD";

			// Token: 0x04000F6C RID: 3948
			public static string SttDmbhyt = "stt_dmbhyt";

			// Token: 0x04000F6D RID: 3949
			public static string TenChitietdichvu = "ten_chitietdichvu";

			// Token: 0x04000F6E RID: 3950
			public static string TenChitietdichvuBhyt = "ten_chitietdichvu_bhyt";

			// Token: 0x04000F6F RID: 3951
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000F70 RID: 3952
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04000F71 RID: 3953
			public static string BinhthuongNam = "binhthuong_nam";

			// Token: 0x04000F72 RID: 3954
			public static string BinhthuongNu = "binhthuong_nu";

			// Token: 0x04000F73 RID: 3955
			public static string TrangThai = "trang_thai";

			// Token: 0x04000F74 RID: 3956
			public static string HienThi = "hien_thi";

			// Token: 0x04000F75 RID: 3957
			public static string DonGia = "don_gia";

			// Token: 0x04000F76 RID: 3958
			public static string MotaThem = "mota_them";

			// Token: 0x04000F77 RID: 3959
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000F78 RID: 3960
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x04000F79 RID: 3961
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x04000F7A RID: 3962
			public static string ChiDan = "chi_dan";

			// Token: 0x04000F7B RID: 3963
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x04000F7C RID: 3964
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000F7D RID: 3965
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000F7E RID: 3966
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000F7F RID: 3967
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000F80 RID: 3968
			public static string MaKhoathuchien = "ma_khoathuchien";

			// Token: 0x04000F81 RID: 3969
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000F82 RID: 3970
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000F83 RID: 3971
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000F84 RID: 3972
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000F85 RID: 3973
			public static string CoChitiet = "co_chitiet";

			// Token: 0x04000F86 RID: 3974
			public static string IdCha = "id_cha";

			// Token: 0x04000F87 RID: 3975
			public static string IdVungkhaosat = "id_vungkhaosat";

			// Token: 0x04000F88 RID: 3976
			public static string Bodypart = "Bodypart";

			// Token: 0x04000F89 RID: 3977
			public static string ViewPosition = "ViewPosition";

			// Token: 0x04000F8A RID: 3978
			public static string MauChuan = "mau_chuan";

			// Token: 0x04000F8B RID: 3979
			public static string MauCanhan = "mau_canhan";

			// Token: 0x04000F8C RID: 3980
			public static string LaChiphithem = "la_chiphithem";

			// Token: 0x04000F8D RID: 3981
			public static string SoluongChitieu = "soluong_chitieu";

			// Token: 0x04000F8E RID: 3982
			public static string MaPhuongphapthu = "ma_phuongphapthu";

			// Token: 0x04000F8F RID: 3983
			public static string KihieuDinhtinhDat = "kihieu_dinhtinh_dat";

			// Token: 0x04000F90 RID: 3984
			public static string IdCamchidinhchungphieu = "id_camchidinhchungphieu";

			// Token: 0x04000F91 RID: 3985
			public static string SingleService = "single_service";

			// Token: 0x04000F92 RID: 3986
			public static string NhomInphoiBHYT = "nhom_inphoiBHYT";

			// Token: 0x04000F93 RID: 3987
			public static string LaDvuKiemnghiem = "la_dvu_kiemnghiem";

			// Token: 0x04000F94 RID: 3988
			public static string LoaiPttt = "loai_pttt";

			// Token: 0x04000F95 RID: 3989
			public static string PpVocam = "pp_vocam";

			// Token: 0x04000F96 RID: 3990
			public static string NgayBatdau = "ngay_batdau";

			// Token: 0x04000F97 RID: 3991
			public static string NgayCongbo = "ngay_congbo";

			// Token: 0x04000F98 RID: 3992
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000F99 RID: 3993
			public static string XmlMadichvu = "xml_madichvu";

			// Token: 0x04000F9A RID: 3994
			public static string XmlMachiso = "xml_machiso";

			// Token: 0x04000F9B RID: 3995
			public static string XmlTenchiso = "xml_tenchiso";

			// Token: 0x04000F9C RID: 3996
			public static string XmlMamay = "xml_mamay";

			// Token: 0x04000F9D RID: 3997
			public static string Chon = "CHON";

			// Token: 0x04000F9E RID: 3998
			public static string MaDichvu = "ma_dichvu";

			// Token: 0x04000F9F RID: 3999
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x04000FA0 RID: 4000
			public static string TenDichvu = "ten_dichvu";

			// Token: 0x04000FA1 RID: 4001
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04000FA2 RID: 4002
			public static string DichvuKtc = "dichvu_ktc";

			// Token: 0x04000FA3 RID: 4003
			public static string SttHthiChitiet = "stt_hthi_chitiet";

			// Token: 0x04000FA4 RID: 4004
			public static string Idvungkhaosat = "idvungkhaosat";

			// Token: 0x04000FA5 RID: 4005
			public static string Tenvungkhaosat = "tenvungkhaosat";

			// Token: 0x04000FA6 RID: 4006
			public static string HienthiChitiet = "hienthi_chitiet";

			// Token: 0x04000FA7 RID: 4007
			public static string IdKhoaThuchienDichvu = "id_khoa_thuchien_dichvu";

			// Token: 0x04000FA8 RID: 4008
			public static string ChidanDichvu = "chidan_dichvu";

			// Token: 0x04000FA9 RID: 4009
			public static string MaLoaidichvu = "ma_loaidichvu";

			// Token: 0x04000FAA RID: 4010
			public static string TenLoaidichvu = "ten_loaidichvu";

			// Token: 0x04000FAB RID: 4011
			public static string SttHthiDichvu = "stt_hthi_dichvu";

			// Token: 0x04000FAC RID: 4012
			public static string SttHthiLoaidvu = "stt_hthi_loaidvu";

			// Token: 0x04000FAD RID: 4013
			public static string NhomCls = "NHOM_CLS";

			// Token: 0x04000FAE RID: 4014
			public static string TenKhoaThuchienChitiet = "ten_khoa_thuchien_chitiet";

			// Token: 0x04000FAF RID: 4015
			public static string MaKhoaThuchienChitiet = "ma_khoa_thuchien_chitiet";

			// Token: 0x04000FB0 RID: 4016
			public static string TenKhoaThuchien = "ten_khoa_thuchien";

			// Token: 0x04000FB1 RID: 4017
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000FB2 RID: 4018
			public static string TenPhongThuchienChitiet = "ten_phong_thuchien_chitiet";

			// Token: 0x04000FB3 RID: 4019
			public static string MaPhongThuchienChitiet = "ma_phong_thuchien_chitiet";

			// Token: 0x04000FB4 RID: 4020
			public static string TenPhongThuchien = "ten_phong_thuchien";

			// Token: 0x04000FB5 RID: 4021
			public static string MaPhongThuchien = "ma_phong_thuchien";

			// Token: 0x04000FB6 RID: 4022
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x04000FB7 RID: 4023
			public static string TenPhuongphapthu = "ten_phuongphapthu";

			// Token: 0x04000FB8 RID: 4024
			public static string TenNhombaocaoChitiet = "ten_nhombaocao_chitiet";

			// Token: 0x04000FB9 RID: 4025
			public static string TenVungkhaosatChitiet = "ten_vungkhaosat_chitiet";

			// Token: 0x04000FBA RID: 4026
			public static string TenNhombaocaoDichvu = "ten_nhombaocao_dichvu";

			// Token: 0x04000FBB RID: 4027
			public static string TenNhominphieucls = "ten_nhominphieucls";

			// Token: 0x04000FBC RID: 4028
			public static string NhomInCls = "nhom_in_cls";

			// Token: 0x04000FBD RID: 4029
			public static string NhomBaocaoDichvu = "nhom_baocao_dichvu";

			// Token: 0x04000FBE RID: 4030
			public static string SttHthiNhominphieucls = "stt_hthi_nhominphieucls";

			// Token: 0x04000FBF RID: 4031
			public static string CoQhe = "co_qhe";
		}
	}
}
