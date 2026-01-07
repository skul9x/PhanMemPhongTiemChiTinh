using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000211 RID: 529
	[Serializable]
	public class VDmucDichvuclsChitiet : ReadOnlyRecord<VDmucDichvuclsChitiet>, IReadOnlyRecord
	{
		// Token: 0x06003E0E RID: 15886 RVA: 0x000F0170 File Offset: 0x000EE370
		protected static void SetSQLProps()
		{
			VDmucDichvuclsChitiet.GetTableSchema();
		}

		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x06003E0F RID: 15887 RVA: 0x000F017C File Offset: 0x000EE37C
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

		// Token: 0x06003E10 RID: 15888 RVA: 0x000F01AC File Offset: 0x000EE3AC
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
				tableColumn3.ColumnName = "ten_chitietdichvu";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 300;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_chitietdichvu_bhyt";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 300;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_dichvu";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ma_donvitinh";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 20;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "binhthuong_nam";
				tableColumn7.DataType = DbType.AnsiString;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "binhthuong_nu";
				tableColumn8.DataType = DbType.AnsiString;
				tableColumn8.MaxLength = 50;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "trang_thai";
				tableColumn9.DataType = DbType.Byte;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "hien_thi";
				tableColumn10.DataType = DbType.Byte;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "don_gia";
				tableColumn11.DataType = DbType.Decimal;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "mota_them";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 255;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "stt_hthi";
				tableColumn13.DataType = DbType.Int32;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "id_khoa_thuchien";
				tableColumn14.DataType = DbType.Int16;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "id_phong_thuchien";
				tableColumn15.DataType = DbType.Int16;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "chi_dan";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 255;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nhom_baocao";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 20;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ngay_tao";
				tableColumn18.DataType = DbType.DateTime;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "nguoi_tao";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 50;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "ngay_sua";
				tableColumn20.DataType = DbType.DateTime;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "nguoi_sua";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 50;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ma_khoathuchien";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 10;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "tu_tuc";
				tableColumn23.DataType = DbType.Byte;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "gia_bhyt";
				tableColumn24.DataType = DbType.Decimal;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "phuthu_dungtuyen";
				tableColumn25.DataType = DbType.Decimal;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "phuthu_traituyen";
				tableColumn26.DataType = DbType.Decimal;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "co_chitiet";
				tableColumn27.DataType = DbType.Byte;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "id_cha";
				tableColumn28.DataType = DbType.Int32;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "id_vungkhaosat";
				tableColumn29.DataType = DbType.Int32;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "Bodypart";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 50;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "ViewPosition";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 50;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "mau_chuan";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 200;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "mau_canhan";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 200;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "la_chiphithem";
				tableColumn34.DataType = DbType.Byte;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "soluong_chitieu";
				tableColumn35.DataType = DbType.Int32;
				tableColumn35.MaxLength = 0;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "ma_phuongphapthu";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 100;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "kihieu_dinhtinh_dat";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 30;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "id_camchidinhchungphieu";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 1000;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "single_service";
				tableColumn39.DataType = DbType.Byte;
				tableColumn39.MaxLength = 0;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "ma_chitietdichvu_bhyt";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 20;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "nhom_inphoiBHYT";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 20;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "la_dvu_kiemnghiem";
				tableColumn42.DataType = DbType.Byte;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "CHON";
				tableColumn43.DataType = DbType.Int32;
				tableColumn43.MaxLength = 0;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = false;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "ma_dichvu";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 20;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "ma_bhyt";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 20;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "ten_dichvu";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 100;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = false;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "ten_bhyt";
				tableColumn47.DataType = DbType.String;
				tableColumn47.MaxLength = 100;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "dichvu_ktc";
				tableColumn48.DataType = DbType.Int16;
				tableColumn48.MaxLength = 0;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "stt_hthi_chitiet";
				tableColumn49.DataType = DbType.Int32;
				tableColumn49.MaxLength = 0;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "idvungkhaosat";
				tableColumn50.DataType = DbType.Int32;
				tableColumn50.MaxLength = 0;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "tenvungkhaosat";
				tableColumn51.DataType = DbType.AnsiString;
				tableColumn51.MaxLength = 1;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = false;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "hienthi_chitiet";
				tableColumn52.DataType = DbType.Byte;
				tableColumn52.MaxLength = 0;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "id_khoa_thuchien_dichvu";
				tableColumn53.DataType = DbType.Int16;
				tableColumn53.MaxLength = 0;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "chidan_dichvu";
				tableColumn54.DataType = DbType.String;
				tableColumn54.MaxLength = 255;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = false;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "ma_loaidichvu";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 50;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "ten_loaidichvu";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 255;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "stt_hthi_dichvu";
				tableColumn57.DataType = DbType.Int16;
				tableColumn57.MaxLength = 0;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = false;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "stt_hthi_loaidvu";
				tableColumn58.DataType = DbType.Int32;
				tableColumn58.MaxLength = 0;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "NHOM_CLS";
				tableColumn59.DataType = DbType.String;
				tableColumn59.MaxLength = 255;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "ten_khoa_thuchien_chitiet";
				tableColumn60.DataType = DbType.String;
				tableColumn60.MaxLength = 100;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = false;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "ma_khoa_thuchien_chitiet";
				tableColumn61.DataType = DbType.String;
				tableColumn61.MaxLength = 20;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = false;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "ten_khoa_thuchien";
				tableColumn62.DataType = DbType.String;
				tableColumn62.MaxLength = 100;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = false;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "ma_khoa_thuchien";
				tableColumn63.DataType = DbType.String;
				tableColumn63.MaxLength = 20;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = false;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "ten_phong_thuchien_chitiet";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 100;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = false;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "ma_phong_thuchien_chitiet";
				tableColumn65.DataType = DbType.String;
				tableColumn65.MaxLength = 20;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = false;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "ten_phong_thuchien";
				tableColumn66.DataType = DbType.String;
				tableColumn66.MaxLength = 100;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = false;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "ma_phong_thuchien";
				tableColumn67.DataType = DbType.String;
				tableColumn67.MaxLength = 20;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = false;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "ten_donvitinh";
				tableColumn68.DataType = DbType.String;
				tableColumn68.MaxLength = 255;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "ten_phuongphapthu";
				tableColumn69.DataType = DbType.String;
				tableColumn69.MaxLength = 255;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "ten_nhombaocao_chitiet";
				tableColumn70.DataType = DbType.String;
				tableColumn70.MaxLength = 255;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "ten_vungkhaosat_chitiet";
				tableColumn71.DataType = DbType.AnsiString;
				tableColumn71.MaxLength = 1;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = false;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "ten_nhombaocao_dichvu";
				tableColumn72.DataType = DbType.String;
				tableColumn72.MaxLength = 255;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = false;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "ten_nhominphieucls";
				tableColumn73.DataType = DbType.String;
				tableColumn73.MaxLength = 255;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = false;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "nhom_in_cls";
				tableColumn74.DataType = DbType.String;
				tableColumn74.MaxLength = 20;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "nhom_baocao_dichvu";
				tableColumn75.DataType = DbType.String;
				tableColumn75.MaxLength = 20;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "stt_hthi_nhominphieucls";
				tableColumn76.DataType = DbType.Int32;
				tableColumn76.MaxLength = 0;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = false;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "co_qhe";
				tableColumn77.DataType = DbType.Int32;
				tableColumn77.MaxLength = 0;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = false;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				table.Columns.Add(tableColumn77);
				RecordBase<VDmucDichvuclsChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_dichvucls_chitiet", table);
			}
		}

		// Token: 0x06003E11 RID: 15889 RVA: 0x000F200C File Offset: 0x000F020C
		public static Query CreateQuery()
		{
			return new Query(VDmucDichvuclsChitiet.Schema);
		}

		// Token: 0x06003E12 RID: 15890 RVA: 0x000F2028 File Offset: 0x000F0228
		public VDmucDichvuclsChitiet()
		{
			VDmucDichvuclsChitiet.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003E13 RID: 15891 RVA: 0x000F2048 File Offset: 0x000F0248
		public VDmucDichvuclsChitiet(bool useDatabaseDefaults)
		{
			VDmucDichvuclsChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003E14 RID: 15892 RVA: 0x000F207C File Offset: 0x000F027C
		public VDmucDichvuclsChitiet(object keyID)
		{
			VDmucDichvuclsChitiet.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003E15 RID: 15893 RVA: 0x000F2095 File Offset: 0x000F0295
		public VDmucDichvuclsChitiet(string columnName, object columnValue)
		{
			VDmucDichvuclsChitiet.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x06003E16 RID: 15894 RVA: 0x000F20B0 File Offset: 0x000F02B0
		// (set) Token: 0x06003E17 RID: 15895 RVA: 0x000F20CD File Offset: 0x000F02CD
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

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x06003E18 RID: 15896 RVA: 0x000F20E4 File Offset: 0x000F02E4
		// (set) Token: 0x06003E19 RID: 15897 RVA: 0x000F2101 File Offset: 0x000F0301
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

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x06003E1A RID: 15898 RVA: 0x000F2114 File Offset: 0x000F0314
		// (set) Token: 0x06003E1B RID: 15899 RVA: 0x000F2131 File Offset: 0x000F0331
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

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x06003E1C RID: 15900 RVA: 0x000F2144 File Offset: 0x000F0344
		// (set) Token: 0x06003E1D RID: 15901 RVA: 0x000F2161 File Offset: 0x000F0361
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

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x06003E1E RID: 15902 RVA: 0x000F2174 File Offset: 0x000F0374
		// (set) Token: 0x06003E1F RID: 15903 RVA: 0x000F2191 File Offset: 0x000F0391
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

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x06003E20 RID: 15904 RVA: 0x000F21A8 File Offset: 0x000F03A8
		// (set) Token: 0x06003E21 RID: 15905 RVA: 0x000F21C5 File Offset: 0x000F03C5
		[XmlAttribute("MaDonvitinh")]
		[Bindable(true)]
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

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x06003E22 RID: 15906 RVA: 0x000F21D8 File Offset: 0x000F03D8
		// (set) Token: 0x06003E23 RID: 15907 RVA: 0x000F21F5 File Offset: 0x000F03F5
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

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x06003E24 RID: 15908 RVA: 0x000F2208 File Offset: 0x000F0408
		// (set) Token: 0x06003E25 RID: 15909 RVA: 0x000F2225 File Offset: 0x000F0425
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

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x06003E26 RID: 15910 RVA: 0x000F2238 File Offset: 0x000F0438
		// (set) Token: 0x06003E27 RID: 15911 RVA: 0x000F2255 File Offset: 0x000F0455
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

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x06003E28 RID: 15912 RVA: 0x000F226C File Offset: 0x000F046C
		// (set) Token: 0x06003E29 RID: 15913 RVA: 0x000F2289 File Offset: 0x000F0489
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

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x06003E2A RID: 15914 RVA: 0x000F22A0 File Offset: 0x000F04A0
		// (set) Token: 0x06003E2B RID: 15915 RVA: 0x000F22BD File Offset: 0x000F04BD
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

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x06003E2C RID: 15916 RVA: 0x000F22D4 File Offset: 0x000F04D4
		// (set) Token: 0x06003E2D RID: 15917 RVA: 0x000F22F1 File Offset: 0x000F04F1
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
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

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x06003E2E RID: 15918 RVA: 0x000F2304 File Offset: 0x000F0504
		// (set) Token: 0x06003E2F RID: 15919 RVA: 0x000F2321 File Offset: 0x000F0521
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

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x06003E30 RID: 15920 RVA: 0x000F2338 File Offset: 0x000F0538
		// (set) Token: 0x06003E31 RID: 15921 RVA: 0x000F2355 File Offset: 0x000F0555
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

		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x06003E32 RID: 15922 RVA: 0x000F236C File Offset: 0x000F056C
		// (set) Token: 0x06003E33 RID: 15923 RVA: 0x000F2389 File Offset: 0x000F0589
		[XmlAttribute("IdPhongThuchien")]
		[Bindable(true)]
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

		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x06003E34 RID: 15924 RVA: 0x000F23A0 File Offset: 0x000F05A0
		// (set) Token: 0x06003E35 RID: 15925 RVA: 0x000F23BD File Offset: 0x000F05BD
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

		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x06003E36 RID: 15926 RVA: 0x000F23D0 File Offset: 0x000F05D0
		// (set) Token: 0x06003E37 RID: 15927 RVA: 0x000F23ED File Offset: 0x000F05ED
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

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x06003E38 RID: 15928 RVA: 0x000F2400 File Offset: 0x000F0600
		// (set) Token: 0x06003E39 RID: 15929 RVA: 0x000F241D File Offset: 0x000F061D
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

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x06003E3A RID: 15930 RVA: 0x000F2434 File Offset: 0x000F0634
		// (set) Token: 0x06003E3B RID: 15931 RVA: 0x000F2451 File Offset: 0x000F0651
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

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x06003E3C RID: 15932 RVA: 0x000F2464 File Offset: 0x000F0664
		// (set) Token: 0x06003E3D RID: 15933 RVA: 0x000F2481 File Offset: 0x000F0681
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

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x06003E3E RID: 15934 RVA: 0x000F2498 File Offset: 0x000F0698
		// (set) Token: 0x06003E3F RID: 15935 RVA: 0x000F24B5 File Offset: 0x000F06B5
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

		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x06003E40 RID: 15936 RVA: 0x000F24C8 File Offset: 0x000F06C8
		// (set) Token: 0x06003E41 RID: 15937 RVA: 0x000F24E5 File Offset: 0x000F06E5
		[Bindable(true)]
		[XmlAttribute("MaKhoathuchien")]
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

		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x06003E42 RID: 15938 RVA: 0x000F24F8 File Offset: 0x000F06F8
		// (set) Token: 0x06003E43 RID: 15939 RVA: 0x000F2515 File Offset: 0x000F0715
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

		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x06003E44 RID: 15940 RVA: 0x000F252C File Offset: 0x000F072C
		// (set) Token: 0x06003E45 RID: 15941 RVA: 0x000F2549 File Offset: 0x000F0749
		[XmlAttribute("GiaBhyt")]
		[Bindable(true)]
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

		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x06003E46 RID: 15942 RVA: 0x000F2560 File Offset: 0x000F0760
		// (set) Token: 0x06003E47 RID: 15943 RVA: 0x000F257D File Offset: 0x000F077D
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

		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x06003E48 RID: 15944 RVA: 0x000F2594 File Offset: 0x000F0794
		// (set) Token: 0x06003E49 RID: 15945 RVA: 0x000F25B1 File Offset: 0x000F07B1
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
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

		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x06003E4A RID: 15946 RVA: 0x000F25C8 File Offset: 0x000F07C8
		// (set) Token: 0x06003E4B RID: 15947 RVA: 0x000F25E5 File Offset: 0x000F07E5
		[Bindable(true)]
		[XmlAttribute("CoChitiet")]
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

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x06003E4C RID: 15948 RVA: 0x000F25FC File Offset: 0x000F07FC
		// (set) Token: 0x06003E4D RID: 15949 RVA: 0x000F2619 File Offset: 0x000F0819
		[XmlAttribute("IdCha")]
		[Bindable(true)]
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

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x06003E4E RID: 15950 RVA: 0x000F2630 File Offset: 0x000F0830
		// (set) Token: 0x06003E4F RID: 15951 RVA: 0x000F264D File Offset: 0x000F084D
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

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x06003E50 RID: 15952 RVA: 0x000F2664 File Offset: 0x000F0864
		// (set) Token: 0x06003E51 RID: 15953 RVA: 0x000F2681 File Offset: 0x000F0881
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

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x06003E52 RID: 15954 RVA: 0x000F2694 File Offset: 0x000F0894
		// (set) Token: 0x06003E53 RID: 15955 RVA: 0x000F26B1 File Offset: 0x000F08B1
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

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x06003E54 RID: 15956 RVA: 0x000F26C4 File Offset: 0x000F08C4
		// (set) Token: 0x06003E55 RID: 15957 RVA: 0x000F26E1 File Offset: 0x000F08E1
		[XmlAttribute("MauChuan")]
		[Bindable(true)]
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

		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x06003E56 RID: 15958 RVA: 0x000F26F4 File Offset: 0x000F08F4
		// (set) Token: 0x06003E57 RID: 15959 RVA: 0x000F2711 File Offset: 0x000F0911
		[Bindable(true)]
		[XmlAttribute("MauCanhan")]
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

		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x06003E58 RID: 15960 RVA: 0x000F2724 File Offset: 0x000F0924
		// (set) Token: 0x06003E59 RID: 15961 RVA: 0x000F2741 File Offset: 0x000F0941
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

		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x06003E5A RID: 15962 RVA: 0x000F2758 File Offset: 0x000F0958
		// (set) Token: 0x06003E5B RID: 15963 RVA: 0x000F2775 File Offset: 0x000F0975
		[XmlAttribute("SoluongChitieu")]
		[Bindable(true)]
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

		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x06003E5C RID: 15964 RVA: 0x000F278C File Offset: 0x000F098C
		// (set) Token: 0x06003E5D RID: 15965 RVA: 0x000F27A9 File Offset: 0x000F09A9
		[XmlAttribute("MaPhuongphapthu")]
		[Bindable(true)]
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

		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x06003E5E RID: 15966 RVA: 0x000F27BC File Offset: 0x000F09BC
		// (set) Token: 0x06003E5F RID: 15967 RVA: 0x000F27D9 File Offset: 0x000F09D9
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

		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x06003E60 RID: 15968 RVA: 0x000F27EC File Offset: 0x000F09EC
		// (set) Token: 0x06003E61 RID: 15969 RVA: 0x000F2809 File Offset: 0x000F0A09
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

		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x06003E62 RID: 15970 RVA: 0x000F281C File Offset: 0x000F0A1C
		// (set) Token: 0x06003E63 RID: 15971 RVA: 0x000F2839 File Offset: 0x000F0A39
		[Bindable(true)]
		[XmlAttribute("SingleService")]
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

		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x06003E64 RID: 15972 RVA: 0x000F2850 File Offset: 0x000F0A50
		// (set) Token: 0x06003E65 RID: 15973 RVA: 0x000F286D File Offset: 0x000F0A6D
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

		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x06003E66 RID: 15974 RVA: 0x000F2880 File Offset: 0x000F0A80
		// (set) Token: 0x06003E67 RID: 15975 RVA: 0x000F289D File Offset: 0x000F0A9D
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

		// Token: 0x17001478 RID: 5240
		// (get) Token: 0x06003E68 RID: 15976 RVA: 0x000F28B0 File Offset: 0x000F0AB0
		// (set) Token: 0x06003E69 RID: 15977 RVA: 0x000F28CD File Offset: 0x000F0ACD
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

		// Token: 0x17001479 RID: 5241
		// (get) Token: 0x06003E6A RID: 15978 RVA: 0x000F28E4 File Offset: 0x000F0AE4
		// (set) Token: 0x06003E6B RID: 15979 RVA: 0x000F2901 File Offset: 0x000F0B01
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

		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x06003E6C RID: 15980 RVA: 0x000F2918 File Offset: 0x000F0B18
		// (set) Token: 0x06003E6D RID: 15981 RVA: 0x000F2935 File Offset: 0x000F0B35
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

		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x06003E6E RID: 15982 RVA: 0x000F2948 File Offset: 0x000F0B48
		// (set) Token: 0x06003E6F RID: 15983 RVA: 0x000F2965 File Offset: 0x000F0B65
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

		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x06003E70 RID: 15984 RVA: 0x000F2978 File Offset: 0x000F0B78
		// (set) Token: 0x06003E71 RID: 15985 RVA: 0x000F2995 File Offset: 0x000F0B95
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

		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x06003E72 RID: 15986 RVA: 0x000F29A8 File Offset: 0x000F0BA8
		// (set) Token: 0x06003E73 RID: 15987 RVA: 0x000F29C5 File Offset: 0x000F0BC5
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

		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x06003E74 RID: 15988 RVA: 0x000F29D8 File Offset: 0x000F0BD8
		// (set) Token: 0x06003E75 RID: 15989 RVA: 0x000F29F5 File Offset: 0x000F0BF5
		[Bindable(true)]
		[XmlAttribute("DichvuKtc")]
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

		// Token: 0x1700147F RID: 5247
		// (get) Token: 0x06003E76 RID: 15990 RVA: 0x000F2A0C File Offset: 0x000F0C0C
		// (set) Token: 0x06003E77 RID: 15991 RVA: 0x000F2A29 File Offset: 0x000F0C29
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

		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x06003E78 RID: 15992 RVA: 0x000F2A40 File Offset: 0x000F0C40
		// (set) Token: 0x06003E79 RID: 15993 RVA: 0x000F2A5D File Offset: 0x000F0C5D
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

		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x06003E7A RID: 15994 RVA: 0x000F2A74 File Offset: 0x000F0C74
		// (set) Token: 0x06003E7B RID: 15995 RVA: 0x000F2A91 File Offset: 0x000F0C91
		[XmlAttribute("Tenvungkhaosat")]
		[Bindable(true)]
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

		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x06003E7C RID: 15996 RVA: 0x000F2AA4 File Offset: 0x000F0CA4
		// (set) Token: 0x06003E7D RID: 15997 RVA: 0x000F2AC1 File Offset: 0x000F0CC1
		[Bindable(true)]
		[XmlAttribute("HienthiChitiet")]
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

		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x06003E7E RID: 15998 RVA: 0x000F2AD8 File Offset: 0x000F0CD8
		// (set) Token: 0x06003E7F RID: 15999 RVA: 0x000F2AF5 File Offset: 0x000F0CF5
		[XmlAttribute("IdKhoaThuchienDichvu")]
		[Bindable(true)]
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

		// Token: 0x17001484 RID: 5252
		// (get) Token: 0x06003E80 RID: 16000 RVA: 0x000F2B0C File Offset: 0x000F0D0C
		// (set) Token: 0x06003E81 RID: 16001 RVA: 0x000F2B29 File Offset: 0x000F0D29
		[Bindable(true)]
		[XmlAttribute("ChidanDichvu")]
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

		// Token: 0x17001485 RID: 5253
		// (get) Token: 0x06003E82 RID: 16002 RVA: 0x000F2B3C File Offset: 0x000F0D3C
		// (set) Token: 0x06003E83 RID: 16003 RVA: 0x000F2B59 File Offset: 0x000F0D59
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

		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x06003E84 RID: 16004 RVA: 0x000F2B6C File Offset: 0x000F0D6C
		// (set) Token: 0x06003E85 RID: 16005 RVA: 0x000F2B89 File Offset: 0x000F0D89
		[Bindable(true)]
		[XmlAttribute("TenLoaidichvu")]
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

		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x06003E86 RID: 16006 RVA: 0x000F2B9C File Offset: 0x000F0D9C
		// (set) Token: 0x06003E87 RID: 16007 RVA: 0x000F2BB9 File Offset: 0x000F0DB9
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

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x06003E88 RID: 16008 RVA: 0x000F2BD0 File Offset: 0x000F0DD0
		// (set) Token: 0x06003E89 RID: 16009 RVA: 0x000F2BED File Offset: 0x000F0DED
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

		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x06003E8A RID: 16010 RVA: 0x000F2C04 File Offset: 0x000F0E04
		// (set) Token: 0x06003E8B RID: 16011 RVA: 0x000F2C21 File Offset: 0x000F0E21
		[XmlAttribute("NhomCls")]
		[Bindable(true)]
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

		// Token: 0x1700148A RID: 5258
		// (get) Token: 0x06003E8C RID: 16012 RVA: 0x000F2C34 File Offset: 0x000F0E34
		// (set) Token: 0x06003E8D RID: 16013 RVA: 0x000F2C51 File Offset: 0x000F0E51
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

		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x06003E8E RID: 16014 RVA: 0x000F2C64 File Offset: 0x000F0E64
		// (set) Token: 0x06003E8F RID: 16015 RVA: 0x000F2C81 File Offset: 0x000F0E81
		[Bindable(true)]
		[XmlAttribute("MaKhoaThuchienChitiet")]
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

		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x06003E90 RID: 16016 RVA: 0x000F2C94 File Offset: 0x000F0E94
		// (set) Token: 0x06003E91 RID: 16017 RVA: 0x000F2CB1 File Offset: 0x000F0EB1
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

		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x06003E92 RID: 16018 RVA: 0x000F2CC4 File Offset: 0x000F0EC4
		// (set) Token: 0x06003E93 RID: 16019 RVA: 0x000F2CE1 File Offset: 0x000F0EE1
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

		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x06003E94 RID: 16020 RVA: 0x000F2CF4 File Offset: 0x000F0EF4
		// (set) Token: 0x06003E95 RID: 16021 RVA: 0x000F2D11 File Offset: 0x000F0F11
		[XmlAttribute("TenPhongThuchienChitiet")]
		[Bindable(true)]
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

		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x06003E96 RID: 16022 RVA: 0x000F2D24 File Offset: 0x000F0F24
		// (set) Token: 0x06003E97 RID: 16023 RVA: 0x000F2D41 File Offset: 0x000F0F41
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

		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x06003E98 RID: 16024 RVA: 0x000F2D54 File Offset: 0x000F0F54
		// (set) Token: 0x06003E99 RID: 16025 RVA: 0x000F2D71 File Offset: 0x000F0F71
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

		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x06003E9A RID: 16026 RVA: 0x000F2D84 File Offset: 0x000F0F84
		// (set) Token: 0x06003E9B RID: 16027 RVA: 0x000F2DA1 File Offset: 0x000F0FA1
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

		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x06003E9C RID: 16028 RVA: 0x000F2DB4 File Offset: 0x000F0FB4
		// (set) Token: 0x06003E9D RID: 16029 RVA: 0x000F2DD1 File Offset: 0x000F0FD1
		[Bindable(true)]
		[XmlAttribute("TenDonvitinh")]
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

		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x06003E9E RID: 16030 RVA: 0x000F2DE4 File Offset: 0x000F0FE4
		// (set) Token: 0x06003E9F RID: 16031 RVA: 0x000F2E01 File Offset: 0x000F1001
		[Bindable(true)]
		[XmlAttribute("TenPhuongphapthu")]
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

		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x06003EA0 RID: 16032 RVA: 0x000F2E14 File Offset: 0x000F1014
		// (set) Token: 0x06003EA1 RID: 16033 RVA: 0x000F2E31 File Offset: 0x000F1031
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

		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x06003EA2 RID: 16034 RVA: 0x000F2E44 File Offset: 0x000F1044
		// (set) Token: 0x06003EA3 RID: 16035 RVA: 0x000F2E61 File Offset: 0x000F1061
		[Bindable(true)]
		[XmlAttribute("TenVungkhaosatChitiet")]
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

		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x06003EA4 RID: 16036 RVA: 0x000F2E74 File Offset: 0x000F1074
		// (set) Token: 0x06003EA5 RID: 16037 RVA: 0x000F2E91 File Offset: 0x000F1091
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

		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x06003EA6 RID: 16038 RVA: 0x000F2EA4 File Offset: 0x000F10A4
		// (set) Token: 0x06003EA7 RID: 16039 RVA: 0x000F2EC1 File Offset: 0x000F10C1
		[Bindable(true)]
		[XmlAttribute("TenNhominphieucls")]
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

		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x06003EA8 RID: 16040 RVA: 0x000F2ED4 File Offset: 0x000F10D4
		// (set) Token: 0x06003EA9 RID: 16041 RVA: 0x000F2EF1 File Offset: 0x000F10F1
		[XmlAttribute("NhomInCls")]
		[Bindable(true)]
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

		// Token: 0x17001499 RID: 5273
		// (get) Token: 0x06003EAA RID: 16042 RVA: 0x000F2F04 File Offset: 0x000F1104
		// (set) Token: 0x06003EAB RID: 16043 RVA: 0x000F2F21 File Offset: 0x000F1121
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

		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x06003EAC RID: 16044 RVA: 0x000F2F34 File Offset: 0x000F1134
		// (set) Token: 0x06003EAD RID: 16045 RVA: 0x000F2F51 File Offset: 0x000F1151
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

		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x06003EAE RID: 16046 RVA: 0x000F2F68 File Offset: 0x000F1168
		// (set) Token: 0x06003EAF RID: 16047 RVA: 0x000F2F85 File Offset: 0x000F1185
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

		// Token: 0x06003EB0 RID: 16048 RVA: 0x000F2F9C File Offset: 0x000F119C
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06003EB1 RID: 16049 RVA: 0x000F2FB8 File Offset: 0x000F11B8
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000212 RID: 530
		public struct Columns
		{
			// Token: 0x04000B24 RID: 2852
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04000B25 RID: 2853
			public static string MaChitietdichvu = "ma_chitietdichvu";

			// Token: 0x04000B26 RID: 2854
			public static string TenChitietdichvu = "ten_chitietdichvu";

			// Token: 0x04000B27 RID: 2855
			public static string TenChitietdichvuBhyt = "ten_chitietdichvu_bhyt";

			// Token: 0x04000B28 RID: 2856
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000B29 RID: 2857
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04000B2A RID: 2858
			public static string BinhthuongNam = "binhthuong_nam";

			// Token: 0x04000B2B RID: 2859
			public static string BinhthuongNu = "binhthuong_nu";

			// Token: 0x04000B2C RID: 2860
			public static string TrangThai = "trang_thai";

			// Token: 0x04000B2D RID: 2861
			public static string HienThi = "hien_thi";

			// Token: 0x04000B2E RID: 2862
			public static string DonGia = "don_gia";

			// Token: 0x04000B2F RID: 2863
			public static string MotaThem = "mota_them";

			// Token: 0x04000B30 RID: 2864
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000B31 RID: 2865
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x04000B32 RID: 2866
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x04000B33 RID: 2867
			public static string ChiDan = "chi_dan";

			// Token: 0x04000B34 RID: 2868
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x04000B35 RID: 2869
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000B36 RID: 2870
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000B37 RID: 2871
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000B38 RID: 2872
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000B39 RID: 2873
			public static string MaKhoathuchien = "ma_khoathuchien";

			// Token: 0x04000B3A RID: 2874
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000B3B RID: 2875
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000B3C RID: 2876
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000B3D RID: 2877
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000B3E RID: 2878
			public static string CoChitiet = "co_chitiet";

			// Token: 0x04000B3F RID: 2879
			public static string IdCha = "id_cha";

			// Token: 0x04000B40 RID: 2880
			public static string IdVungkhaosat = "id_vungkhaosat";

			// Token: 0x04000B41 RID: 2881
			public static string Bodypart = "Bodypart";

			// Token: 0x04000B42 RID: 2882
			public static string ViewPosition = "ViewPosition";

			// Token: 0x04000B43 RID: 2883
			public static string MauChuan = "mau_chuan";

			// Token: 0x04000B44 RID: 2884
			public static string MauCanhan = "mau_canhan";

			// Token: 0x04000B45 RID: 2885
			public static string LaChiphithem = "la_chiphithem";

			// Token: 0x04000B46 RID: 2886
			public static string SoluongChitieu = "soluong_chitieu";

			// Token: 0x04000B47 RID: 2887
			public static string MaPhuongphapthu = "ma_phuongphapthu";

			// Token: 0x04000B48 RID: 2888
			public static string KihieuDinhtinhDat = "kihieu_dinhtinh_dat";

			// Token: 0x04000B49 RID: 2889
			public static string IdCamchidinhchungphieu = "id_camchidinhchungphieu";

			// Token: 0x04000B4A RID: 2890
			public static string SingleService = "single_service";

			// Token: 0x04000B4B RID: 2891
			public static string MaChitietdichvuBhyt = "ma_chitietdichvu_bhyt";

			// Token: 0x04000B4C RID: 2892
			public static string NhomInphoiBHYT = "nhom_inphoiBHYT";

			// Token: 0x04000B4D RID: 2893
			public static string LaDvuKiemnghiem = "la_dvu_kiemnghiem";

			// Token: 0x04000B4E RID: 2894
			public static string Chon = "CHON";

			// Token: 0x04000B4F RID: 2895
			public static string MaDichvu = "ma_dichvu";

			// Token: 0x04000B50 RID: 2896
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x04000B51 RID: 2897
			public static string TenDichvu = "ten_dichvu";

			// Token: 0x04000B52 RID: 2898
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04000B53 RID: 2899
			public static string DichvuKtc = "dichvu_ktc";

			// Token: 0x04000B54 RID: 2900
			public static string SttHthiChitiet = "stt_hthi_chitiet";

			// Token: 0x04000B55 RID: 2901
			public static string Idvungkhaosat = "idvungkhaosat";

			// Token: 0x04000B56 RID: 2902
			public static string Tenvungkhaosat = "tenvungkhaosat";

			// Token: 0x04000B57 RID: 2903
			public static string HienthiChitiet = "hienthi_chitiet";

			// Token: 0x04000B58 RID: 2904
			public static string IdKhoaThuchienDichvu = "id_khoa_thuchien_dichvu";

			// Token: 0x04000B59 RID: 2905
			public static string ChidanDichvu = "chidan_dichvu";

			// Token: 0x04000B5A RID: 2906
			public static string MaLoaidichvu = "ma_loaidichvu";

			// Token: 0x04000B5B RID: 2907
			public static string TenLoaidichvu = "ten_loaidichvu";

			// Token: 0x04000B5C RID: 2908
			public static string SttHthiDichvu = "stt_hthi_dichvu";

			// Token: 0x04000B5D RID: 2909
			public static string SttHthiLoaidvu = "stt_hthi_loaidvu";

			// Token: 0x04000B5E RID: 2910
			public static string NhomCls = "NHOM_CLS";

			// Token: 0x04000B5F RID: 2911
			public static string TenKhoaThuchienChitiet = "ten_khoa_thuchien_chitiet";

			// Token: 0x04000B60 RID: 2912
			public static string MaKhoaThuchienChitiet = "ma_khoa_thuchien_chitiet";

			// Token: 0x04000B61 RID: 2913
			public static string TenKhoaThuchien = "ten_khoa_thuchien";

			// Token: 0x04000B62 RID: 2914
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000B63 RID: 2915
			public static string TenPhongThuchienChitiet = "ten_phong_thuchien_chitiet";

			// Token: 0x04000B64 RID: 2916
			public static string MaPhongThuchienChitiet = "ma_phong_thuchien_chitiet";

			// Token: 0x04000B65 RID: 2917
			public static string TenPhongThuchien = "ten_phong_thuchien";

			// Token: 0x04000B66 RID: 2918
			public static string MaPhongThuchien = "ma_phong_thuchien";

			// Token: 0x04000B67 RID: 2919
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x04000B68 RID: 2920
			public static string TenPhuongphapthu = "ten_phuongphapthu";

			// Token: 0x04000B69 RID: 2921
			public static string TenNhombaocaoChitiet = "ten_nhombaocao_chitiet";

			// Token: 0x04000B6A RID: 2922
			public static string TenVungkhaosatChitiet = "ten_vungkhaosat_chitiet";

			// Token: 0x04000B6B RID: 2923
			public static string TenNhombaocaoDichvu = "ten_nhombaocao_dichvu";

			// Token: 0x04000B6C RID: 2924
			public static string TenNhominphieucls = "ten_nhominphieucls";

			// Token: 0x04000B6D RID: 2925
			public static string NhomInCls = "nhom_in_cls";

			// Token: 0x04000B6E RID: 2926
			public static string NhomBaocaoDichvu = "nhom_baocao_dichvu";

			// Token: 0x04000B6F RID: 2927
			public static string SttHthiNhominphieucls = "stt_hthi_nhominphieucls";

			// Token: 0x04000B70 RID: 2928
			public static string CoQhe = "co_qhe";
		}
	}
}
