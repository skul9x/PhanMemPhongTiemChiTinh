using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000229 RID: 553
	[Serializable]
	public class VKcbDonthuoc : ReadOnlyRecord<VKcbDonthuoc>, IReadOnlyRecord
	{
		// Token: 0x0600411E RID: 16670 RVA: 0x000FE3E2 File Offset: 0x000FC5E2
		protected static void SetSQLProps()
		{
			VKcbDonthuoc.GetTableSchema();
		}

		// Token: 0x170015AE RID: 5550
		// (get) Token: 0x0600411F RID: 16671 RVA: 0x000FE3EC File Offset: 0x000FC5EC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VKcbDonthuoc>.BaseSchema == null)
				{
					VKcbDonthuoc.SetSQLProps();
				}
				return RecordBase<VKcbDonthuoc>.BaseSchema;
			}
		}

		// Token: 0x06004120 RID: 16672 RVA: 0x000FE41C File Offset: 0x000FC61C
		private static void GetTableSchema()
		{
			if (!RecordBase<VKcbDonthuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_kcb_donthuoc", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_donthuoc";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_phieudieutri";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_khoadieutri";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_donthuocthaythe";
				tableColumn4.DataType = DbType.Int64;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_kham";
				tableColumn5.DataType = DbType.Int64;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_benhnhan";
				tableColumn6.DataType = DbType.Int64;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ma_luotkham";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 10;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ngay_kedon";
				tableColumn8.DataType = DbType.DateTime;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "id_bacsi_chidinh";
				tableColumn9.DataType = DbType.Int16;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "trang_thai";
				tableColumn10.DataType = DbType.Byte;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "tthai_tonghop";
				tableColumn11.DataType = DbType.Byte;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "trangthai_thanhtoan";
				tableColumn12.DataType = DbType.Byte;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = false;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngay_thanhtoan";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "id_goi";
				tableColumn14.DataType = DbType.Int32;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "trong_goi";
				tableColumn15.DataType = DbType.Byte;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "nguoi_tao";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 20;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ngay_tao";
				tableColumn17.DataType = DbType.DateTime;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = false;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "nguoi_sua";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 20;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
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
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "mota_them";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 255;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ten_donthuoc";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 255;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ma_doituong_kcb";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 50;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "noitru";
				tableColumn23.DataType = DbType.Byte;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "kieu_donthuoc";
				tableColumn24.DataType = DbType.Byte;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "id_phongkham";
				tableColumn25.DataType = DbType.Int16;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "id_buong_giuong";
				tableColumn26.DataType = DbType.Int64;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "id_buong_noitru";
				tableColumn27.DataType = DbType.Int16;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "id_giuong_noitru";
				tableColumn28.DataType = DbType.Int16;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "loidan_bacsi";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 500;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "ngay_taikham";
				tableColumn30.DataType = DbType.DateTime;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "tai_kham";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 500;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "ma_khoa_thuchien";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 10;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "ngay_capphat";
				tableColumn33.DataType = DbType.DateTime;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "kieu_thuocvattu";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 10;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "ngay_chot";
				tableColumn35.DataType = DbType.DateTime;
				tableColumn35.MaxLength = 0;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "id_chot";
				tableColumn36.DataType = DbType.Int32;
				tableColumn36.MaxLength = 0;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "ngay_huychot";
				tableColumn37.DataType = DbType.DateTime;
				tableColumn37.MaxLength = 0;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "nguoi_huychot";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 30;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "lydo_huychot";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 255;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "ngay_huyxacnhan";
				tableColumn40.DataType = DbType.DateTime;
				tableColumn40.MaxLength = 0;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "nguoi_huyxacnhan";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 30;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "lydo_huyxacnhan";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 255;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ngay_xacnhan";
				tableColumn43.DataType = DbType.DateTime;
				tableColumn43.MaxLength = 0;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "nguoi_xacnhan";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 30;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "id_lichsu_doituong_Kcb";
				tableColumn45.DataType = DbType.Int64;
				tableColumn45.MaxLength = 0;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "mathe_bhyt";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 30;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "ip_maytao";
				tableColumn47.DataType = DbType.String;
				tableColumn47.MaxLength = 30;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "ip_maysua";
				tableColumn48.DataType = DbType.String;
				tableColumn48.MaxLength = 30;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "ten_maytao";
				tableColumn49.DataType = DbType.String;
				tableColumn49.MaxLength = 100;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "ten_maysua";
				tableColumn50.DataType = DbType.String;
				tableColumn50.MaxLength = 100;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "LastActionName";
				tableColumn51.DataType = DbType.String;
				tableColumn51.MaxLength = 100;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "CHON";
				tableColumn52.DataType = DbType.Int32;
				tableColumn52.MaxLength = 0;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = false;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "ten_nhanvien";
				tableColumn53.DataType = DbType.String;
				tableColumn53.MaxLength = 100;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "ptram_bhyt_noitru";
				tableColumn54.DataType = DbType.Decimal;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "TT";
				tableColumn55.DataType = DbType.Decimal;
				tableColumn55.MaxLength = 0;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "TT_BN";
				tableColumn56.DataType = DbType.Decimal;
				tableColumn56.MaxLength = 0;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "TT_BN_KHONG_PHUTHU";
				tableColumn57.DataType = DbType.Decimal;
				tableColumn57.MaxLength = 0;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "TT_BHYT";
				tableColumn58.DataType = DbType.Decimal;
				tableColumn58.MaxLength = 0;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "TT_KHONG_PHUTHU";
				tableColumn59.DataType = DbType.Decimal;
				tableColumn59.MaxLength = 0;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "TT_PHUTHU";
				tableColumn60.DataType = DbType.Decimal;
				tableColumn60.MaxLength = 0;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "ten_donvitinh";
				tableColumn61.DataType = DbType.String;
				tableColumn61.MaxLength = 255;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = false;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "ten_kho";
				tableColumn62.DataType = DbType.String;
				tableColumn62.MaxLength = 50;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "id_loaithuoc";
				tableColumn63.DataType = DbType.Int16;
				tableColumn63.MaxLength = 0;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "ten_phongchidinh";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 100;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "ten_khoachidinh";
				tableColumn65.DataType = DbType.String;
				tableColumn65.MaxLength = 100;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = true;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "ten_bacsi_chidinh";
				tableColumn66.DataType = DbType.String;
				tableColumn66.MaxLength = 100;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "ten_nguoitiem";
				tableColumn67.DataType = DbType.String;
				tableColumn67.MaxLength = 100;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "ten_doituong_kcb";
				tableColumn68.DataType = DbType.String;
				tableColumn68.MaxLength = 100;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "id_chitietdonthuoc";
				tableColumn69.DataType = DbType.Int64;
				tableColumn69.MaxLength = 0;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = false;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "id_kho";
				tableColumn70.DataType = DbType.Int32;
				tableColumn70.MaxLength = 0;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "id_thuoc";
				tableColumn71.DataType = DbType.Int32;
				tableColumn71.MaxLength = 0;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = false;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "ngay_hethan";
				tableColumn72.DataType = DbType.DateTime;
				tableColumn72.MaxLength = 0;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = false;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "ptram_bhyt";
				tableColumn73.DataType = DbType.Decimal;
				tableColumn73.MaxLength = 0;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "ptram_bhyt_goc";
				tableColumn74.DataType = DbType.Decimal;
				tableColumn74.MaxLength = 0;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "gia_ban";
				tableColumn75.DataType = DbType.Decimal;
				tableColumn75.MaxLength = 0;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "gia_nhap";
				tableColumn76.DataType = DbType.Decimal;
				tableColumn76.MaxLength = 0;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "don_gia";
				tableColumn77.DataType = DbType.Decimal;
				tableColumn77.MaxLength = 0;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = false;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "gia_bhyt";
				tableColumn78.DataType = DbType.Decimal;
				tableColumn78.MaxLength = 0;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = true;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "phu_thu";
				tableColumn79.DataType = DbType.Decimal;
				tableColumn79.MaxLength = 0;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "bhyt_chitra";
				tableColumn80.DataType = DbType.Decimal;
				tableColumn80.MaxLength = 0;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = true;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "bnhan_chitra";
				tableColumn81.DataType = DbType.Decimal;
				tableColumn81.MaxLength = 0;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "so_luong";
				tableColumn82.DataType = DbType.Int32;
				tableColumn82.MaxLength = 0;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = false;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "id_thuockho";
				tableColumn83.DataType = DbType.Int64;
				tableColumn83.MaxLength = 0;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = true;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "so_lo";
				tableColumn84.DataType = DbType.String;
				tableColumn84.MaxLength = 20;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = true;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "so_dky";
				tableColumn85.DataType = DbType.String;
				tableColumn85.MaxLength = 30;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = true;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "tu_tuc";
				tableColumn86.DataType = DbType.Byte;
				tableColumn86.MaxLength = 0;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = true;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "vat";
				tableColumn87.DataType = DbType.Decimal;
				tableColumn87.MaxLength = 0;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = true;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "ma_nhacungcap";
				tableColumn88.DataType = DbType.String;
				tableColumn88.MaxLength = 20;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = true;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				table.Columns.Add(tableColumn88);
				TableSchema.TableColumn tableColumn89 = new TableSchema.TableColumn(table);
				tableColumn89.ColumnName = "trangthai_bhyt";
				tableColumn89.DataType = DbType.Byte;
				tableColumn89.MaxLength = 0;
				tableColumn89.AutoIncrement = false;
				tableColumn89.IsNullable = true;
				tableColumn89.IsPrimaryKey = false;
				tableColumn89.IsForeignKey = false;
				tableColumn89.IsReadOnly = false;
				table.Columns.Add(tableColumn89);
				TableSchema.TableColumn tableColumn90 = new TableSchema.TableColumn(table);
				tableColumn90.ColumnName = "trangthai_chitiet";
				tableColumn90.DataType = DbType.Byte;
				tableColumn90.MaxLength = 0;
				tableColumn90.AutoIncrement = false;
				tableColumn90.IsNullable = true;
				tableColumn90.IsPrimaryKey = false;
				tableColumn90.IsForeignKey = false;
				tableColumn90.IsReadOnly = false;
				table.Columns.Add(tableColumn90);
				TableSchema.TableColumn tableColumn91 = new TableSchema.TableColumn(table);
				tableColumn91.ColumnName = "id_thanhtoan";
				tableColumn91.DataType = DbType.Int32;
				tableColumn91.MaxLength = 0;
				tableColumn91.AutoIncrement = false;
				tableColumn91.IsNullable = true;
				tableColumn91.IsPrimaryKey = false;
				tableColumn91.IsForeignKey = false;
				tableColumn91.IsReadOnly = false;
				table.Columns.Add(tableColumn91);
				TableSchema.TableColumn tableColumn92 = new TableSchema.TableColumn(table);
				tableColumn92.ColumnName = "ngay_thanhtoan_chitiet";
				tableColumn92.DataType = DbType.DateTime;
				tableColumn92.MaxLength = 0;
				tableColumn92.AutoIncrement = false;
				tableColumn92.IsNullable = true;
				tableColumn92.IsPrimaryKey = false;
				tableColumn92.IsForeignKey = false;
				tableColumn92.IsReadOnly = false;
				table.Columns.Add(tableColumn92);
				TableSchema.TableColumn tableColumn93 = new TableSchema.TableColumn(table);
				tableColumn93.ColumnName = "stt_in";
				tableColumn93.DataType = DbType.Int16;
				tableColumn93.MaxLength = 0;
				tableColumn93.AutoIncrement = false;
				tableColumn93.IsNullable = true;
				tableColumn93.IsPrimaryKey = false;
				tableColumn93.IsForeignKey = false;
				tableColumn93.IsReadOnly = false;
				table.Columns.Add(tableColumn93);
				TableSchema.TableColumn tableColumn94 = new TableSchema.TableColumn(table);
				tableColumn94.ColumnName = "trangthai_thanhtoan_chitiet";
				tableColumn94.DataType = DbType.Byte;
				tableColumn94.MaxLength = 0;
				tableColumn94.AutoIncrement = false;
				tableColumn94.IsNullable = true;
				tableColumn94.IsPrimaryKey = false;
				tableColumn94.IsForeignKey = false;
				tableColumn94.IsReadOnly = false;
				table.Columns.Add(tableColumn94);
				TableSchema.TableColumn tableColumn95 = new TableSchema.TableColumn(table);
				tableColumn95.ColumnName = "cach_dung";
				tableColumn95.DataType = DbType.String;
				tableColumn95.MaxLength = 255;
				tableColumn95.AutoIncrement = false;
				tableColumn95.IsNullable = true;
				tableColumn95.IsPrimaryKey = false;
				tableColumn95.IsForeignKey = false;
				tableColumn95.IsReadOnly = false;
				table.Columns.Add(tableColumn95);
				TableSchema.TableColumn tableColumn96 = new TableSchema.TableColumn(table);
				tableColumn96.ColumnName = "chidan_them";
				tableColumn96.DataType = DbType.String;
				tableColumn96.MaxLength = 255;
				tableColumn96.AutoIncrement = false;
				tableColumn96.IsNullable = true;
				tableColumn96.IsPrimaryKey = false;
				tableColumn96.IsForeignKey = false;
				tableColumn96.IsReadOnly = false;
				table.Columns.Add(tableColumn96);
				TableSchema.TableColumn tableColumn97 = new TableSchema.TableColumn(table);
				tableColumn97.ColumnName = "so_qdinhthau";
				tableColumn97.DataType = DbType.String;
				tableColumn97.MaxLength = 30;
				tableColumn97.AutoIncrement = false;
				tableColumn97.IsNullable = true;
				tableColumn97.IsPrimaryKey = false;
				tableColumn97.IsForeignKey = false;
				tableColumn97.IsReadOnly = false;
				table.Columns.Add(tableColumn97);
				TableSchema.TableColumn tableColumn98 = new TableSchema.TableColumn(table);
				tableColumn98.ColumnName = "donvi_tinh";
				tableColumn98.DataType = DbType.String;
				tableColumn98.MaxLength = 20;
				tableColumn98.AutoIncrement = false;
				tableColumn98.IsNullable = true;
				tableColumn98.IsPrimaryKey = false;
				tableColumn98.IsForeignKey = false;
				tableColumn98.IsReadOnly = false;
				table.Columns.Add(tableColumn98);
				TableSchema.TableColumn tableColumn99 = new TableSchema.TableColumn(table);
				tableColumn99.ColumnName = "solan_dung";
				tableColumn99.DataType = DbType.String;
				tableColumn99.MaxLength = 10;
				tableColumn99.AutoIncrement = false;
				tableColumn99.IsNullable = true;
				tableColumn99.IsPrimaryKey = false;
				tableColumn99.IsForeignKey = false;
				tableColumn99.IsReadOnly = false;
				table.Columns.Add(tableColumn99);
				TableSchema.TableColumn tableColumn100 = new TableSchema.TableColumn(table);
				tableColumn100.ColumnName = "soluong_dung";
				tableColumn100.DataType = DbType.String;
				tableColumn100.MaxLength = 10;
				tableColumn100.AutoIncrement = false;
				tableColumn100.IsNullable = true;
				tableColumn100.IsPrimaryKey = false;
				tableColumn100.IsForeignKey = false;
				tableColumn100.IsReadOnly = false;
				table.Columns.Add(tableColumn100);
				TableSchema.TableColumn tableColumn101 = new TableSchema.TableColumn(table);
				tableColumn101.ColumnName = "sluong_sua";
				tableColumn101.DataType = DbType.Int32;
				tableColumn101.MaxLength = 0;
				tableColumn101.AutoIncrement = false;
				tableColumn101.IsNullable = true;
				tableColumn101.IsPrimaryKey = false;
				tableColumn101.IsForeignKey = false;
				tableColumn101.IsReadOnly = false;
				table.Columns.Add(tableColumn101);
				TableSchema.TableColumn tableColumn102 = new TableSchema.TableColumn(table);
				tableColumn102.ColumnName = "sluong_linh";
				tableColumn102.DataType = DbType.Int32;
				tableColumn102.MaxLength = 0;
				tableColumn102.AutoIncrement = false;
				tableColumn102.IsNullable = true;
				tableColumn102.IsPrimaryKey = false;
				tableColumn102.IsForeignKey = false;
				tableColumn102.IsReadOnly = false;
				table.Columns.Add(tableColumn102);
				TableSchema.TableColumn tableColumn103 = new TableSchema.TableColumn(table);
				tableColumn103.ColumnName = "soluong_huy";
				tableColumn103.DataType = DbType.Int32;
				tableColumn103.MaxLength = 0;
				tableColumn103.AutoIncrement = false;
				tableColumn103.IsNullable = true;
				tableColumn103.IsPrimaryKey = false;
				tableColumn103.IsForeignKey = false;
				tableColumn103.IsReadOnly = false;
				table.Columns.Add(tableColumn103);
				TableSchema.TableColumn tableColumn104 = new TableSchema.TableColumn(table);
				tableColumn104.ColumnName = "phuthu_dungtuyen";
				tableColumn104.DataType = DbType.Decimal;
				tableColumn104.MaxLength = 0;
				tableColumn104.AutoIncrement = false;
				tableColumn104.IsNullable = true;
				tableColumn104.IsPrimaryKey = false;
				tableColumn104.IsForeignKey = false;
				tableColumn104.IsReadOnly = false;
				table.Columns.Add(tableColumn104);
				TableSchema.TableColumn tableColumn105 = new TableSchema.TableColumn(table);
				tableColumn105.ColumnName = "phuthu_traituyen";
				tableColumn105.DataType = DbType.Decimal;
				tableColumn105.MaxLength = 0;
				tableColumn105.AutoIncrement = false;
				tableColumn105.IsNullable = true;
				tableColumn105.IsPrimaryKey = false;
				tableColumn105.IsForeignKey = false;
				tableColumn105.IsReadOnly = false;
				table.Columns.Add(tableColumn105);
				TableSchema.TableColumn tableColumn106 = new TableSchema.TableColumn(table);
				tableColumn106.ColumnName = "ngay_nhap";
				tableColumn106.DataType = DbType.DateTime;
				tableColumn106.MaxLength = 0;
				tableColumn106.AutoIncrement = false;
				tableColumn106.IsNullable = true;
				tableColumn106.IsPrimaryKey = false;
				tableColumn106.IsForeignKey = false;
				tableColumn106.IsReadOnly = false;
				table.Columns.Add(tableColumn106);
				TableSchema.TableColumn tableColumn107 = new TableSchema.TableColumn(table);
				tableColumn107.ColumnName = "trangthai_huy";
				tableColumn107.DataType = DbType.Byte;
				tableColumn107.MaxLength = 0;
				tableColumn107.AutoIncrement = false;
				tableColumn107.IsNullable = true;
				tableColumn107.IsPrimaryKey = false;
				tableColumn107.IsForeignKey = false;
				tableColumn107.IsReadOnly = false;
				table.Columns.Add(tableColumn107);
				TableSchema.TableColumn tableColumn108 = new TableSchema.TableColumn(table);
				tableColumn108.ColumnName = "mota_them_chitiet";
				tableColumn108.DataType = DbType.String;
				tableColumn108.MaxLength = 500;
				tableColumn108.AutoIncrement = false;
				tableColumn108.IsNullable = true;
				tableColumn108.IsPrimaryKey = false;
				tableColumn108.IsForeignKey = false;
				tableColumn108.IsReadOnly = false;
				table.Columns.Add(tableColumn108);
				TableSchema.TableColumn tableColumn109 = new TableSchema.TableColumn(table);
				tableColumn109.ColumnName = "sngay_hethan";
				tableColumn109.DataType = DbType.String;
				tableColumn109.MaxLength = 10;
				tableColumn109.AutoIncrement = false;
				tableColumn109.IsNullable = true;
				tableColumn109.IsPrimaryKey = false;
				tableColumn109.IsForeignKey = false;
				tableColumn109.IsReadOnly = false;
				table.Columns.Add(tableColumn109);
				TableSchema.TableColumn tableColumn110 = new TableSchema.TableColumn(table);
				tableColumn110.ColumnName = "sngay_nhap";
				tableColumn110.DataType = DbType.String;
				tableColumn110.MaxLength = 10;
				tableColumn110.AutoIncrement = false;
				tableColumn110.IsNullable = true;
				tableColumn110.IsPrimaryKey = false;
				tableColumn110.IsForeignKey = false;
				tableColumn110.IsReadOnly = false;
				table.Columns.Add(tableColumn110);
				TableSchema.TableColumn tableColumn111 = new TableSchema.TableColumn(table);
				tableColumn111.ColumnName = "madoituong_gia";
				tableColumn111.DataType = DbType.String;
				tableColumn111.MaxLength = 5;
				tableColumn111.AutoIncrement = false;
				tableColumn111.IsNullable = true;
				tableColumn111.IsPrimaryKey = false;
				tableColumn111.IsForeignKey = false;
				tableColumn111.IsReadOnly = false;
				table.Columns.Add(tableColumn111);
				TableSchema.TableColumn tableColumn112 = new TableSchema.TableColumn(table);
				tableColumn112.ColumnName = "kieu_biendong";
				tableColumn112.DataType = DbType.String;
				tableColumn112.MaxLength = 30;
				tableColumn112.AutoIncrement = false;
				tableColumn112.IsNullable = true;
				tableColumn112.IsPrimaryKey = false;
				tableColumn112.IsForeignKey = false;
				tableColumn112.IsReadOnly = false;
				table.Columns.Add(tableColumn112);
				TableSchema.TableColumn tableColumn113 = new TableSchema.TableColumn(table);
				tableColumn113.ColumnName = "mui_thu";
				tableColumn113.DataType = DbType.Byte;
				tableColumn113.MaxLength = 0;
				tableColumn113.AutoIncrement = false;
				tableColumn113.IsNullable = true;
				tableColumn113.IsPrimaryKey = false;
				tableColumn113.IsForeignKey = false;
				tableColumn113.IsReadOnly = false;
				table.Columns.Add(tableColumn113);
				TableSchema.TableColumn tableColumn114 = new TableSchema.TableColumn(table);
				tableColumn114.ColumnName = "ngayhen_muiketiep";
				tableColumn114.DataType = DbType.DateTime;
				tableColumn114.MaxLength = 0;
				tableColumn114.AutoIncrement = false;
				tableColumn114.IsNullable = true;
				tableColumn114.IsPrimaryKey = false;
				tableColumn114.IsForeignKey = false;
				tableColumn114.IsReadOnly = false;
				table.Columns.Add(tableColumn114);
				TableSchema.TableColumn tableColumn115 = new TableSchema.TableColumn(table);
				tableColumn115.ColumnName = "da_dung";
				tableColumn115.DataType = DbType.Byte;
				tableColumn115.MaxLength = 0;
				tableColumn115.AutoIncrement = false;
				tableColumn115.IsNullable = false;
				tableColumn115.IsPrimaryKey = false;
				tableColumn115.IsForeignKey = false;
				tableColumn115.IsReadOnly = false;
				table.Columns.Add(tableColumn115);
				TableSchema.TableColumn tableColumn116 = new TableSchema.TableColumn(table);
				tableColumn116.ColumnName = "ngay_sudung";
				tableColumn116.DataType = DbType.DateTime;
				tableColumn116.MaxLength = 0;
				tableColumn116.AutoIncrement = false;
				tableColumn116.IsNullable = true;
				tableColumn116.IsPrimaryKey = false;
				tableColumn116.IsForeignKey = false;
				tableColumn116.IsReadOnly = false;
				table.Columns.Add(tableColumn116);
				TableSchema.TableColumn tableColumn117 = new TableSchema.TableColumn(table);
				tableColumn117.ColumnName = "lydo_tiemchung";
				tableColumn117.DataType = DbType.String;
				tableColumn117.MaxLength = 20;
				tableColumn117.AutoIncrement = false;
				tableColumn117.IsNullable = true;
				tableColumn117.IsPrimaryKey = false;
				tableColumn117.IsForeignKey = false;
				tableColumn117.IsReadOnly = false;
				table.Columns.Add(tableColumn117);
				TableSchema.TableColumn tableColumn118 = new TableSchema.TableColumn(table);
				tableColumn118.ColumnName = "nguoi_tiem";
				tableColumn118.DataType = DbType.Int16;
				tableColumn118.MaxLength = 0;
				tableColumn118.AutoIncrement = false;
				tableColumn118.IsNullable = true;
				tableColumn118.IsPrimaryKey = false;
				tableColumn118.IsForeignKey = false;
				tableColumn118.IsReadOnly = false;
				table.Columns.Add(tableColumn118);
				TableSchema.TableColumn tableColumn119 = new TableSchema.TableColumn(table);
				tableColumn119.ColumnName = "vitri_tiem";
				tableColumn119.DataType = DbType.String;
				tableColumn119.MaxLength = 20;
				tableColumn119.AutoIncrement = false;
				tableColumn119.IsNullable = true;
				tableColumn119.IsPrimaryKey = false;
				tableColumn119.IsForeignKey = false;
				tableColumn119.IsReadOnly = false;
				table.Columns.Add(tableColumn119);
				TableSchema.TableColumn tableColumn120 = new TableSchema.TableColumn(table);
				tableColumn120.ColumnName = "phanung_sautiem";
				tableColumn120.DataType = DbType.String;
				tableColumn120.MaxLength = 20;
				tableColumn120.AutoIncrement = false;
				tableColumn120.IsNullable = true;
				tableColumn120.IsPrimaryKey = false;
				tableColumn120.IsForeignKey = false;
				tableColumn120.IsReadOnly = false;
				table.Columns.Add(tableColumn120);
				TableSchema.TableColumn tableColumn121 = new TableSchema.TableColumn(table);
				tableColumn121.ColumnName = "xutri";
				tableColumn121.DataType = DbType.String;
				tableColumn121.MaxLength = 20;
				tableColumn121.AutoIncrement = false;
				tableColumn121.IsNullable = true;
				tableColumn121.IsPrimaryKey = false;
				tableColumn121.IsForeignKey = false;
				tableColumn121.IsReadOnly = false;
				table.Columns.Add(tableColumn121);
				TableSchema.TableColumn tableColumn122 = new TableSchema.TableColumn(table);
				tableColumn122.ColumnName = "ketluan_nguyennhan";
				tableColumn122.DataType = DbType.String;
				tableColumn122.MaxLength = 20;
				tableColumn122.AutoIncrement = false;
				tableColumn122.IsNullable = true;
				tableColumn122.IsPrimaryKey = false;
				tableColumn122.IsForeignKey = false;
				tableColumn122.IsReadOnly = false;
				table.Columns.Add(tableColumn122);
				TableSchema.TableColumn tableColumn123 = new TableSchema.TableColumn(table);
				tableColumn123.ColumnName = "ket_qua";
				tableColumn123.DataType = DbType.String;
				tableColumn123.MaxLength = 20;
				tableColumn123.AutoIncrement = false;
				tableColumn123.IsNullable = true;
				tableColumn123.IsPrimaryKey = false;
				tableColumn123.IsForeignKey = false;
				tableColumn123.IsReadOnly = false;
				table.Columns.Add(tableColumn123);
				TableSchema.TableColumn tableColumn124 = new TableSchema.TableColumn(table);
				tableColumn124.ColumnName = "ten_vitri_tiem";
				tableColumn124.DataType = DbType.String;
				tableColumn124.MaxLength = 255;
				tableColumn124.AutoIncrement = false;
				tableColumn124.IsNullable = false;
				tableColumn124.IsPrimaryKey = false;
				tableColumn124.IsForeignKey = false;
				tableColumn124.IsReadOnly = false;
				table.Columns.Add(tableColumn124);
				TableSchema.TableColumn tableColumn125 = new TableSchema.TableColumn(table);
				tableColumn125.ColumnName = "ten_xutri";
				tableColumn125.DataType = DbType.String;
				tableColumn125.MaxLength = 255;
				tableColumn125.AutoIncrement = false;
				tableColumn125.IsNullable = false;
				tableColumn125.IsPrimaryKey = false;
				tableColumn125.IsForeignKey = false;
				tableColumn125.IsReadOnly = false;
				table.Columns.Add(tableColumn125);
				TableSchema.TableColumn tableColumn126 = new TableSchema.TableColumn(table);
				tableColumn126.ColumnName = "ten_phanung_sautiem";
				tableColumn126.DataType = DbType.String;
				tableColumn126.MaxLength = 255;
				tableColumn126.AutoIncrement = false;
				tableColumn126.IsNullable = false;
				tableColumn126.IsPrimaryKey = false;
				tableColumn126.IsForeignKey = false;
				tableColumn126.IsReadOnly = false;
				table.Columns.Add(tableColumn126);
				TableSchema.TableColumn tableColumn127 = new TableSchema.TableColumn(table);
				tableColumn127.ColumnName = "ten_ket_qua";
				tableColumn127.DataType = DbType.String;
				tableColumn127.MaxLength = 255;
				tableColumn127.AutoIncrement = false;
				tableColumn127.IsNullable = false;
				tableColumn127.IsPrimaryKey = false;
				tableColumn127.IsForeignKey = false;
				tableColumn127.IsReadOnly = false;
				table.Columns.Add(tableColumn127);
				TableSchema.TableColumn tableColumn128 = new TableSchema.TableColumn(table);
				tableColumn128.ColumnName = "ten_ketluan_nguyennhan";
				tableColumn128.DataType = DbType.String;
				tableColumn128.MaxLength = 255;
				tableColumn128.AutoIncrement = false;
				tableColumn128.IsNullable = false;
				tableColumn128.IsPrimaryKey = false;
				tableColumn128.IsForeignKey = false;
				tableColumn128.IsReadOnly = false;
				table.Columns.Add(tableColumn128);
				TableSchema.TableColumn tableColumn129 = new TableSchema.TableColumn(table);
				tableColumn129.ColumnName = "hen_nhaclai";
				tableColumn129.DataType = DbType.String;
				tableColumn129.MaxLength = 10;
				tableColumn129.AutoIncrement = false;
				tableColumn129.IsNullable = true;
				tableColumn129.IsPrimaryKey = false;
				tableColumn129.IsForeignKey = false;
				tableColumn129.IsReadOnly = false;
				table.Columns.Add(tableColumn129);
				TableSchema.TableColumn tableColumn130 = new TableSchema.TableColumn(table);
				tableColumn130.ColumnName = "ten_thuoc";
				tableColumn130.DataType = DbType.String;
				tableColumn130.MaxLength = 200;
				tableColumn130.AutoIncrement = false;
				tableColumn130.IsNullable = false;
				tableColumn130.IsPrimaryKey = false;
				tableColumn130.IsForeignKey = false;
				tableColumn130.IsReadOnly = false;
				table.Columns.Add(tableColumn130);
				TableSchema.TableColumn tableColumn131 = new TableSchema.TableColumn(table);
				tableColumn131.ColumnName = "ten_bhyt";
				tableColumn131.DataType = DbType.String;
				tableColumn131.MaxLength = 200;
				tableColumn131.AutoIncrement = false;
				tableColumn131.IsNullable = true;
				tableColumn131.IsPrimaryKey = false;
				tableColumn131.IsForeignKey = false;
				tableColumn131.IsReadOnly = false;
				table.Columns.Add(tableColumn131);
				TableSchema.TableColumn tableColumn132 = new TableSchema.TableColumn(table);
				tableColumn132.ColumnName = "tinh_chat";
				tableColumn132.DataType = DbType.Byte;
				tableColumn132.MaxLength = 0;
				tableColumn132.AutoIncrement = false;
				tableColumn132.IsNullable = false;
				tableColumn132.IsPrimaryKey = false;
				tableColumn132.IsForeignKey = false;
				tableColumn132.IsReadOnly = false;
				table.Columns.Add(tableColumn132);
				TableSchema.TableColumn tableColumn133 = new TableSchema.TableColumn(table);
				tableColumn133.ColumnName = "hoat_chat";
				tableColumn133.DataType = DbType.String;
				tableColumn133.MaxLength = 255;
				tableColumn133.AutoIncrement = false;
				tableColumn133.IsNullable = true;
				tableColumn133.IsPrimaryKey = false;
				tableColumn133.IsForeignKey = false;
				tableColumn133.IsReadOnly = false;
				table.Columns.Add(tableColumn133);
				TableSchema.TableColumn tableColumn134 = new TableSchema.TableColumn(table);
				tableColumn134.ColumnName = "ham_luong";
				tableColumn134.DataType = DbType.String;
				tableColumn134.MaxLength = 255;
				tableColumn134.AutoIncrement = false;
				tableColumn134.IsNullable = true;
				tableColumn134.IsPrimaryKey = false;
				tableColumn134.IsForeignKey = false;
				tableColumn134.IsReadOnly = false;
				table.Columns.Add(tableColumn134);
				TableSchema.TableColumn tableColumn135 = new TableSchema.TableColumn(table);
				tableColumn135.ColumnName = "dang_baoche";
				tableColumn135.DataType = DbType.String;
				tableColumn135.MaxLength = 200;
				tableColumn135.AutoIncrement = false;
				tableColumn135.IsNullable = true;
				tableColumn135.IsPrimaryKey = false;
				tableColumn135.IsForeignKey = false;
				tableColumn135.IsReadOnly = false;
				table.Columns.Add(tableColumn135);
				TableSchema.TableColumn tableColumn136 = new TableSchema.TableColumn(table);
				tableColumn136.ColumnName = "ma_donvitinh";
				tableColumn136.DataType = DbType.String;
				tableColumn136.MaxLength = 20;
				tableColumn136.AutoIncrement = false;
				tableColumn136.IsNullable = false;
				tableColumn136.IsPrimaryKey = false;
				tableColumn136.IsForeignKey = false;
				tableColumn136.IsReadOnly = false;
				table.Columns.Add(tableColumn136);
				TableSchema.TableColumn tableColumn137 = new TableSchema.TableColumn(table);
				tableColumn137.ColumnName = "tenthuoc_bietduoc";
				tableColumn137.DataType = DbType.String;
				tableColumn137.MaxLength = 458;
				tableColumn137.AutoIncrement = false;
				tableColumn137.IsNullable = true;
				tableColumn137.IsPrimaryKey = false;
				tableColumn137.IsForeignKey = false;
				tableColumn137.IsReadOnly = false;
				table.Columns.Add(tableColumn137);
				TableSchema.TableColumn tableColumn138 = new TableSchema.TableColumn(table);
				tableColumn138.ColumnName = "ma_loaithuoc";
				tableColumn138.DataType = DbType.String;
				tableColumn138.MaxLength = 20;
				tableColumn138.AutoIncrement = false;
				tableColumn138.IsNullable = false;
				tableColumn138.IsPrimaryKey = false;
				tableColumn138.IsForeignKey = false;
				tableColumn138.IsReadOnly = false;
				table.Columns.Add(tableColumn138);
				RecordBase<VKcbDonthuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_kcb_donthuoc", table);
			}
		}

		// Token: 0x06004121 RID: 16673 RVA: 0x00101A18 File Offset: 0x000FFC18
		public static Query CreateQuery()
		{
			return new Query(VKcbDonthuoc.Schema);
		}

		// Token: 0x06004122 RID: 16674 RVA: 0x00101A34 File Offset: 0x000FFC34
		public VKcbDonthuoc()
		{
			VKcbDonthuoc.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004123 RID: 16675 RVA: 0x00101A54 File Offset: 0x000FFC54
		public VKcbDonthuoc(bool useDatabaseDefaults)
		{
			VKcbDonthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004124 RID: 16676 RVA: 0x00101A88 File Offset: 0x000FFC88
		public VKcbDonthuoc(object keyID)
		{
			VKcbDonthuoc.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004125 RID: 16677 RVA: 0x00101AA1 File Offset: 0x000FFCA1
		public VKcbDonthuoc(string columnName, object columnValue)
		{
			VKcbDonthuoc.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x170015AF RID: 5551
		// (get) Token: 0x06004126 RID: 16678 RVA: 0x00101ABC File Offset: 0x000FFCBC
		// (set) Token: 0x06004127 RID: 16679 RVA: 0x00101AD9 File Offset: 0x000FFCD9
		[XmlAttribute("IdDonthuoc")]
		[Bindable(true)]
		public long IdDonthuoc
		{
			get
			{
				return this.GetColumnValue<long>("id_donthuoc");
			}
			set
			{
				base.SetColumnValue("id_donthuoc", value);
			}
		}

		// Token: 0x170015B0 RID: 5552
		// (get) Token: 0x06004128 RID: 16680 RVA: 0x00101AF0 File Offset: 0x000FFCF0
		// (set) Token: 0x06004129 RID: 16681 RVA: 0x00101B0D File Offset: 0x000FFD0D
		[XmlAttribute("IdPhieudieutri")]
		[Bindable(true)]
		public long? IdPhieudieutri
		{
			get
			{
				return this.GetColumnValue<long?>("id_phieudieutri");
			}
			set
			{
				base.SetColumnValue("id_phieudieutri", value);
			}
		}

		// Token: 0x170015B1 RID: 5553
		// (get) Token: 0x0600412A RID: 16682 RVA: 0x00101B24 File Offset: 0x000FFD24
		// (set) Token: 0x0600412B RID: 16683 RVA: 0x00101B41 File Offset: 0x000FFD41
		[Bindable(true)]
		[XmlAttribute("IdKhoadieutri")]
		public int? IdKhoadieutri
		{
			get
			{
				return this.GetColumnValue<int?>("id_khoadieutri");
			}
			set
			{
				base.SetColumnValue("id_khoadieutri", value);
			}
		}

		// Token: 0x170015B2 RID: 5554
		// (get) Token: 0x0600412C RID: 16684 RVA: 0x00101B58 File Offset: 0x000FFD58
		// (set) Token: 0x0600412D RID: 16685 RVA: 0x00101B75 File Offset: 0x000FFD75
		[XmlAttribute("IdDonthuocthaythe")]
		[Bindable(true)]
		public long? IdDonthuocthaythe
		{
			get
			{
				return this.GetColumnValue<long?>("id_donthuocthaythe");
			}
			set
			{
				base.SetColumnValue("id_donthuocthaythe", value);
			}
		}

		// Token: 0x170015B3 RID: 5555
		// (get) Token: 0x0600412E RID: 16686 RVA: 0x00101B8C File Offset: 0x000FFD8C
		// (set) Token: 0x0600412F RID: 16687 RVA: 0x00101BA9 File Offset: 0x000FFDA9
		[Bindable(true)]
		[XmlAttribute("IdKham")]
		public long? IdKham
		{
			get
			{
				return this.GetColumnValue<long?>("id_kham");
			}
			set
			{
				base.SetColumnValue("id_kham", value);
			}
		}

		// Token: 0x170015B4 RID: 5556
		// (get) Token: 0x06004130 RID: 16688 RVA: 0x00101BC0 File Offset: 0x000FFDC0
		// (set) Token: 0x06004131 RID: 16689 RVA: 0x00101BDD File Offset: 0x000FFDDD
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

		// Token: 0x170015B5 RID: 5557
		// (get) Token: 0x06004132 RID: 16690 RVA: 0x00101BF4 File Offset: 0x000FFDF4
		// (set) Token: 0x06004133 RID: 16691 RVA: 0x00101C11 File Offset: 0x000FFE11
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

		// Token: 0x170015B6 RID: 5558
		// (get) Token: 0x06004134 RID: 16692 RVA: 0x00101C24 File Offset: 0x000FFE24
		// (set) Token: 0x06004135 RID: 16693 RVA: 0x00101C41 File Offset: 0x000FFE41
		[XmlAttribute("NgayKedon")]
		[Bindable(true)]
		public DateTime NgayKedon
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_kedon");
			}
			set
			{
				base.SetColumnValue("ngay_kedon", value);
			}
		}

		// Token: 0x170015B7 RID: 5559
		// (get) Token: 0x06004136 RID: 16694 RVA: 0x00101C58 File Offset: 0x000FFE58
		// (set) Token: 0x06004137 RID: 16695 RVA: 0x00101C75 File Offset: 0x000FFE75
		[XmlAttribute("IdBacsiChidinh")]
		[Bindable(true)]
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

		// Token: 0x170015B8 RID: 5560
		// (get) Token: 0x06004138 RID: 16696 RVA: 0x00101C8C File Offset: 0x000FFE8C
		// (set) Token: 0x06004139 RID: 16697 RVA: 0x00101CA9 File Offset: 0x000FFEA9
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte TrangThai
		{
			get
			{
				return this.GetColumnValue<byte>("trang_thai");
			}
			set
			{
				base.SetColumnValue("trang_thai", value);
			}
		}

		// Token: 0x170015B9 RID: 5561
		// (get) Token: 0x0600413A RID: 16698 RVA: 0x00101CC0 File Offset: 0x000FFEC0
		// (set) Token: 0x0600413B RID: 16699 RVA: 0x00101CDD File Offset: 0x000FFEDD
		[XmlAttribute("TthaiTonghop")]
		[Bindable(true)]
		public byte? TthaiTonghop
		{
			get
			{
				return this.GetColumnValue<byte?>("tthai_tonghop");
			}
			set
			{
				base.SetColumnValue("tthai_tonghop", value);
			}
		}

		// Token: 0x170015BA RID: 5562
		// (get) Token: 0x0600413C RID: 16700 RVA: 0x00101CF4 File Offset: 0x000FFEF4
		// (set) Token: 0x0600413D RID: 16701 RVA: 0x00101D11 File Offset: 0x000FFF11
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
		public byte TrangthaiThanhtoan
		{
			get
			{
				return this.GetColumnValue<byte>("trangthai_thanhtoan");
			}
			set
			{
				base.SetColumnValue("trangthai_thanhtoan", value);
			}
		}

		// Token: 0x170015BB RID: 5563
		// (get) Token: 0x0600413E RID: 16702 RVA: 0x00101D28 File Offset: 0x000FFF28
		// (set) Token: 0x0600413F RID: 16703 RVA: 0x00101D45 File Offset: 0x000FFF45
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

		// Token: 0x170015BC RID: 5564
		// (get) Token: 0x06004140 RID: 16704 RVA: 0x00101D5C File Offset: 0x000FFF5C
		// (set) Token: 0x06004141 RID: 16705 RVA: 0x00101D79 File Offset: 0x000FFF79
		[Bindable(true)]
		[XmlAttribute("IdGoi")]
		public int? IdGoi
		{
			get
			{
				return this.GetColumnValue<int?>("id_goi");
			}
			set
			{
				base.SetColumnValue("id_goi", value);
			}
		}

		// Token: 0x170015BD RID: 5565
		// (get) Token: 0x06004142 RID: 16706 RVA: 0x00101D90 File Offset: 0x000FFF90
		// (set) Token: 0x06004143 RID: 16707 RVA: 0x00101DAD File Offset: 0x000FFFAD
		[Bindable(true)]
		[XmlAttribute("TrongGoi")]
		public byte? TrongGoi
		{
			get
			{
				return this.GetColumnValue<byte?>("trong_goi");
			}
			set
			{
				base.SetColumnValue("trong_goi", value);
			}
		}

		// Token: 0x170015BE RID: 5566
		// (get) Token: 0x06004144 RID: 16708 RVA: 0x00101DC4 File Offset: 0x000FFFC4
		// (set) Token: 0x06004145 RID: 16709 RVA: 0x00101DE1 File Offset: 0x000FFFE1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x170015BF RID: 5567
		// (get) Token: 0x06004146 RID: 16710 RVA: 0x00101DF4 File Offset: 0x000FFFF4
		// (set) Token: 0x06004147 RID: 16711 RVA: 0x00101E11 File Offset: 0x00100011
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

		// Token: 0x170015C0 RID: 5568
		// (get) Token: 0x06004148 RID: 16712 RVA: 0x00101E28 File Offset: 0x00100028
		// (set) Token: 0x06004149 RID: 16713 RVA: 0x00101E45 File Offset: 0x00100045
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

		// Token: 0x170015C1 RID: 5569
		// (get) Token: 0x0600414A RID: 16714 RVA: 0x00101E58 File Offset: 0x00100058
		// (set) Token: 0x0600414B RID: 16715 RVA: 0x00101E75 File Offset: 0x00100075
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

		// Token: 0x170015C2 RID: 5570
		// (get) Token: 0x0600414C RID: 16716 RVA: 0x00101E8C File Offset: 0x0010008C
		// (set) Token: 0x0600414D RID: 16717 RVA: 0x00101EA9 File Offset: 0x001000A9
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

		// Token: 0x170015C3 RID: 5571
		// (get) Token: 0x0600414E RID: 16718 RVA: 0x00101EBC File Offset: 0x001000BC
		// (set) Token: 0x0600414F RID: 16719 RVA: 0x00101ED9 File Offset: 0x001000D9
		[Bindable(true)]
		[XmlAttribute("TenDonthuoc")]
		public string TenDonthuoc
		{
			get
			{
				return this.GetColumnValue<string>("ten_donthuoc");
			}
			set
			{
				base.SetColumnValue("ten_donthuoc", value);
			}
		}

		// Token: 0x170015C4 RID: 5572
		// (get) Token: 0x06004150 RID: 16720 RVA: 0x00101EEC File Offset: 0x001000EC
		// (set) Token: 0x06004151 RID: 16721 RVA: 0x00101F09 File Offset: 0x00100109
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

		// Token: 0x170015C5 RID: 5573
		// (get) Token: 0x06004152 RID: 16722 RVA: 0x00101F1C File Offset: 0x0010011C
		// (set) Token: 0x06004153 RID: 16723 RVA: 0x00101F39 File Offset: 0x00100139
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

		// Token: 0x170015C6 RID: 5574
		// (get) Token: 0x06004154 RID: 16724 RVA: 0x00101F50 File Offset: 0x00100150
		// (set) Token: 0x06004155 RID: 16725 RVA: 0x00101F6D File Offset: 0x0010016D
		[XmlAttribute("KieuDonthuoc")]
		[Bindable(true)]
		public byte? KieuDonthuoc
		{
			get
			{
				return this.GetColumnValue<byte?>("kieu_donthuoc");
			}
			set
			{
				base.SetColumnValue("kieu_donthuoc", value);
			}
		}

		// Token: 0x170015C7 RID: 5575
		// (get) Token: 0x06004156 RID: 16726 RVA: 0x00101F84 File Offset: 0x00100184
		// (set) Token: 0x06004157 RID: 16727 RVA: 0x00101FA1 File Offset: 0x001001A1
		[Bindable(true)]
		[XmlAttribute("IdPhongkham")]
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

		// Token: 0x170015C8 RID: 5576
		// (get) Token: 0x06004158 RID: 16728 RVA: 0x00101FB8 File Offset: 0x001001B8
		// (set) Token: 0x06004159 RID: 16729 RVA: 0x00101FD5 File Offset: 0x001001D5
		[XmlAttribute("IdBuongGiuong")]
		[Bindable(true)]
		public long? IdBuongGiuong
		{
			get
			{
				return this.GetColumnValue<long?>("id_buong_giuong");
			}
			set
			{
				base.SetColumnValue("id_buong_giuong", value);
			}
		}

		// Token: 0x170015C9 RID: 5577
		// (get) Token: 0x0600415A RID: 16730 RVA: 0x00101FEC File Offset: 0x001001EC
		// (set) Token: 0x0600415B RID: 16731 RVA: 0x00102009 File Offset: 0x00100209
		[Bindable(true)]
		[XmlAttribute("IdBuongNoitru")]
		public short? IdBuongNoitru
		{
			get
			{
				return this.GetColumnValue<short?>("id_buong_noitru");
			}
			set
			{
				base.SetColumnValue("id_buong_noitru", value);
			}
		}

		// Token: 0x170015CA RID: 5578
		// (get) Token: 0x0600415C RID: 16732 RVA: 0x00102020 File Offset: 0x00100220
		// (set) Token: 0x0600415D RID: 16733 RVA: 0x0010203D File Offset: 0x0010023D
		[Bindable(true)]
		[XmlAttribute("IdGiuongNoitru")]
		public short? IdGiuongNoitru
		{
			get
			{
				return this.GetColumnValue<short?>("id_giuong_noitru");
			}
			set
			{
				base.SetColumnValue("id_giuong_noitru", value);
			}
		}

		// Token: 0x170015CB RID: 5579
		// (get) Token: 0x0600415E RID: 16734 RVA: 0x00102054 File Offset: 0x00100254
		// (set) Token: 0x0600415F RID: 16735 RVA: 0x00102071 File Offset: 0x00100271
		[XmlAttribute("LoidanBacsi")]
		[Bindable(true)]
		public string LoidanBacsi
		{
			get
			{
				return this.GetColumnValue<string>("loidan_bacsi");
			}
			set
			{
				base.SetColumnValue("loidan_bacsi", value);
			}
		}

		// Token: 0x170015CC RID: 5580
		// (get) Token: 0x06004160 RID: 16736 RVA: 0x00102084 File Offset: 0x00100284
		// (set) Token: 0x06004161 RID: 16737 RVA: 0x001020A1 File Offset: 0x001002A1
		[Bindable(true)]
		[XmlAttribute("NgayTaikham")]
		public DateTime? NgayTaikham
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_taikham");
			}
			set
			{
				base.SetColumnValue("ngay_taikham", value);
			}
		}

		// Token: 0x170015CD RID: 5581
		// (get) Token: 0x06004162 RID: 16738 RVA: 0x001020B8 File Offset: 0x001002B8
		// (set) Token: 0x06004163 RID: 16739 RVA: 0x001020D5 File Offset: 0x001002D5
		[XmlAttribute("TaiKham")]
		[Bindable(true)]
		public string TaiKham
		{
			get
			{
				return this.GetColumnValue<string>("tai_kham");
			}
			set
			{
				base.SetColumnValue("tai_kham", value);
			}
		}

		// Token: 0x170015CE RID: 5582
		// (get) Token: 0x06004164 RID: 16740 RVA: 0x001020E8 File Offset: 0x001002E8
		// (set) Token: 0x06004165 RID: 16741 RVA: 0x00102105 File Offset: 0x00100305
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

		// Token: 0x170015CF RID: 5583
		// (get) Token: 0x06004166 RID: 16742 RVA: 0x00102118 File Offset: 0x00100318
		// (set) Token: 0x06004167 RID: 16743 RVA: 0x00102135 File Offset: 0x00100335
		[XmlAttribute("NgayCapphat")]
		[Bindable(true)]
		public DateTime? NgayCapphat
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_capphat");
			}
			set
			{
				base.SetColumnValue("ngay_capphat", value);
			}
		}

		// Token: 0x170015D0 RID: 5584
		// (get) Token: 0x06004168 RID: 16744 RVA: 0x0010214C File Offset: 0x0010034C
		// (set) Token: 0x06004169 RID: 16745 RVA: 0x00102169 File Offset: 0x00100369
		[Bindable(true)]
		[XmlAttribute("KieuThuocvattu")]
		public string KieuThuocvattu
		{
			get
			{
				return this.GetColumnValue<string>("kieu_thuocvattu");
			}
			set
			{
				base.SetColumnValue("kieu_thuocvattu", value);
			}
		}

		// Token: 0x170015D1 RID: 5585
		// (get) Token: 0x0600416A RID: 16746 RVA: 0x0010217C File Offset: 0x0010037C
		// (set) Token: 0x0600416B RID: 16747 RVA: 0x00102199 File Offset: 0x00100399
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

		// Token: 0x170015D2 RID: 5586
		// (get) Token: 0x0600416C RID: 16748 RVA: 0x001021B0 File Offset: 0x001003B0
		// (set) Token: 0x0600416D RID: 16749 RVA: 0x001021CD File Offset: 0x001003CD
		[Bindable(true)]
		[XmlAttribute("IdChot")]
		public int? IdChot
		{
			get
			{
				return this.GetColumnValue<int?>("id_chot");
			}
			set
			{
				base.SetColumnValue("id_chot", value);
			}
		}

		// Token: 0x170015D3 RID: 5587
		// (get) Token: 0x0600416E RID: 16750 RVA: 0x001021E4 File Offset: 0x001003E4
		// (set) Token: 0x0600416F RID: 16751 RVA: 0x00102201 File Offset: 0x00100401
		[XmlAttribute("NgayHuychot")]
		[Bindable(true)]
		public DateTime? NgayHuychot
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_huychot");
			}
			set
			{
				base.SetColumnValue("ngay_huychot", value);
			}
		}

		// Token: 0x170015D4 RID: 5588
		// (get) Token: 0x06004170 RID: 16752 RVA: 0x00102218 File Offset: 0x00100418
		// (set) Token: 0x06004171 RID: 16753 RVA: 0x00102235 File Offset: 0x00100435
		[XmlAttribute("NguoiHuychot")]
		[Bindable(true)]
		public string NguoiHuychot
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_huychot");
			}
			set
			{
				base.SetColumnValue("nguoi_huychot", value);
			}
		}

		// Token: 0x170015D5 RID: 5589
		// (get) Token: 0x06004172 RID: 16754 RVA: 0x00102248 File Offset: 0x00100448
		// (set) Token: 0x06004173 RID: 16755 RVA: 0x00102265 File Offset: 0x00100465
		[Bindable(true)]
		[XmlAttribute("LydoHuychot")]
		public string LydoHuychot
		{
			get
			{
				return this.GetColumnValue<string>("lydo_huychot");
			}
			set
			{
				base.SetColumnValue("lydo_huychot", value);
			}
		}

		// Token: 0x170015D6 RID: 5590
		// (get) Token: 0x06004174 RID: 16756 RVA: 0x00102278 File Offset: 0x00100478
		// (set) Token: 0x06004175 RID: 16757 RVA: 0x00102295 File Offset: 0x00100495
		[XmlAttribute("NgayHuyxacnhan")]
		[Bindable(true)]
		public DateTime? NgayHuyxacnhan
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_huyxacnhan");
			}
			set
			{
				base.SetColumnValue("ngay_huyxacnhan", value);
			}
		}

		// Token: 0x170015D7 RID: 5591
		// (get) Token: 0x06004176 RID: 16758 RVA: 0x001022AC File Offset: 0x001004AC
		// (set) Token: 0x06004177 RID: 16759 RVA: 0x001022C9 File Offset: 0x001004C9
		[Bindable(true)]
		[XmlAttribute("NguoiHuyxacnhan")]
		public string NguoiHuyxacnhan
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_huyxacnhan");
			}
			set
			{
				base.SetColumnValue("nguoi_huyxacnhan", value);
			}
		}

		// Token: 0x170015D8 RID: 5592
		// (get) Token: 0x06004178 RID: 16760 RVA: 0x001022DC File Offset: 0x001004DC
		// (set) Token: 0x06004179 RID: 16761 RVA: 0x001022F9 File Offset: 0x001004F9
		[Bindable(true)]
		[XmlAttribute("LydoHuyxacnhan")]
		public string LydoHuyxacnhan
		{
			get
			{
				return this.GetColumnValue<string>("lydo_huyxacnhan");
			}
			set
			{
				base.SetColumnValue("lydo_huyxacnhan", value);
			}
		}

		// Token: 0x170015D9 RID: 5593
		// (get) Token: 0x0600417A RID: 16762 RVA: 0x0010230C File Offset: 0x0010050C
		// (set) Token: 0x0600417B RID: 16763 RVA: 0x00102329 File Offset: 0x00100529
		[XmlAttribute("NgayXacnhan")]
		[Bindable(true)]
		public DateTime? NgayXacnhan
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_xacnhan");
			}
			set
			{
				base.SetColumnValue("ngay_xacnhan", value);
			}
		}

		// Token: 0x170015DA RID: 5594
		// (get) Token: 0x0600417C RID: 16764 RVA: 0x00102340 File Offset: 0x00100540
		// (set) Token: 0x0600417D RID: 16765 RVA: 0x0010235D File Offset: 0x0010055D
		[Bindable(true)]
		[XmlAttribute("NguoiXacnhan")]
		public string NguoiXacnhan
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_xacnhan");
			}
			set
			{
				base.SetColumnValue("nguoi_xacnhan", value);
			}
		}

		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x0600417E RID: 16766 RVA: 0x00102370 File Offset: 0x00100570
		// (set) Token: 0x0600417F RID: 16767 RVA: 0x0010238D File Offset: 0x0010058D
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

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x06004180 RID: 16768 RVA: 0x001023A4 File Offset: 0x001005A4
		// (set) Token: 0x06004181 RID: 16769 RVA: 0x001023C1 File Offset: 0x001005C1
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

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x06004182 RID: 16770 RVA: 0x001023D4 File Offset: 0x001005D4
		// (set) Token: 0x06004183 RID: 16771 RVA: 0x001023F1 File Offset: 0x001005F1
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
		public string IpMaytao
		{
			get
			{
				return this.GetColumnValue<string>("ip_maytao");
			}
			set
			{
				base.SetColumnValue("ip_maytao", value);
			}
		}

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x06004184 RID: 16772 RVA: 0x00102404 File Offset: 0x00100604
		// (set) Token: 0x06004185 RID: 16773 RVA: 0x00102421 File Offset: 0x00100621
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
		public string IpMaysua
		{
			get
			{
				return this.GetColumnValue<string>("ip_maysua");
			}
			set
			{
				base.SetColumnValue("ip_maysua", value);
			}
		}

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06004186 RID: 16774 RVA: 0x00102434 File Offset: 0x00100634
		// (set) Token: 0x06004187 RID: 16775 RVA: 0x00102451 File Offset: 0x00100651
		[Bindable(true)]
		[XmlAttribute("TenMaytao")]
		public string TenMaytao
		{
			get
			{
				return this.GetColumnValue<string>("ten_maytao");
			}
			set
			{
				base.SetColumnValue("ten_maytao", value);
			}
		}

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x06004188 RID: 16776 RVA: 0x00102464 File Offset: 0x00100664
		// (set) Token: 0x06004189 RID: 16777 RVA: 0x00102481 File Offset: 0x00100681
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
		public string TenMaysua
		{
			get
			{
				return this.GetColumnValue<string>("ten_maysua");
			}
			set
			{
				base.SetColumnValue("ten_maysua", value);
			}
		}

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x0600418A RID: 16778 RVA: 0x00102494 File Offset: 0x00100694
		// (set) Token: 0x0600418B RID: 16779 RVA: 0x001024B1 File Offset: 0x001006B1
		[Bindable(true)]
		[XmlAttribute("LastActionName")]
		public string LastActionName
		{
			get
			{
				return this.GetColumnValue<string>("LastActionName");
			}
			set
			{
				base.SetColumnValue("LastActionName", value);
			}
		}

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x0600418C RID: 16780 RVA: 0x001024C4 File Offset: 0x001006C4
		// (set) Token: 0x0600418D RID: 16781 RVA: 0x001024E1 File Offset: 0x001006E1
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

		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x0600418E RID: 16782 RVA: 0x001024F8 File Offset: 0x001006F8
		// (set) Token: 0x0600418F RID: 16783 RVA: 0x00102515 File Offset: 0x00100715
		[XmlAttribute("TenNhanvien")]
		[Bindable(true)]
		public string TenNhanvien
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhanvien");
			}
			set
			{
				base.SetColumnValue("ten_nhanvien", value);
			}
		}

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x06004190 RID: 16784 RVA: 0x00102528 File Offset: 0x00100728
		// (set) Token: 0x06004191 RID: 16785 RVA: 0x00102545 File Offset: 0x00100745
		[XmlAttribute("PtramBhytNoitru")]
		[Bindable(true)]
		public decimal? PtramBhytNoitru
		{
			get
			{
				return this.GetColumnValue<decimal?>("ptram_bhyt_noitru");
			}
			set
			{
				base.SetColumnValue("ptram_bhyt_noitru", value);
			}
		}

		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x06004192 RID: 16786 RVA: 0x0010255C File Offset: 0x0010075C
		// (set) Token: 0x06004193 RID: 16787 RVA: 0x00102579 File Offset: 0x00100779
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

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x06004194 RID: 16788 RVA: 0x00102590 File Offset: 0x00100790
		// (set) Token: 0x06004195 RID: 16789 RVA: 0x001025AD File Offset: 0x001007AD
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

		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x06004196 RID: 16790 RVA: 0x001025C4 File Offset: 0x001007C4
		// (set) Token: 0x06004197 RID: 16791 RVA: 0x001025E1 File Offset: 0x001007E1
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

		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x06004198 RID: 16792 RVA: 0x001025F8 File Offset: 0x001007F8
		// (set) Token: 0x06004199 RID: 16793 RVA: 0x00102615 File Offset: 0x00100815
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

		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x0600419A RID: 16794 RVA: 0x0010262C File Offset: 0x0010082C
		// (set) Token: 0x0600419B RID: 16795 RVA: 0x00102649 File Offset: 0x00100849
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

		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x0600419C RID: 16796 RVA: 0x00102660 File Offset: 0x00100860
		// (set) Token: 0x0600419D RID: 16797 RVA: 0x0010267D File Offset: 0x0010087D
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

		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x0600419E RID: 16798 RVA: 0x00102694 File Offset: 0x00100894
		// (set) Token: 0x0600419F RID: 16799 RVA: 0x001026B1 File Offset: 0x001008B1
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

		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x060041A0 RID: 16800 RVA: 0x001026C4 File Offset: 0x001008C4
		// (set) Token: 0x060041A1 RID: 16801 RVA: 0x001026E1 File Offset: 0x001008E1
		[Bindable(true)]
		[XmlAttribute("TenKho")]
		public string TenKho
		{
			get
			{
				return this.GetColumnValue<string>("ten_kho");
			}
			set
			{
				base.SetColumnValue("ten_kho", value);
			}
		}

		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x060041A2 RID: 16802 RVA: 0x001026F4 File Offset: 0x001008F4
		// (set) Token: 0x060041A3 RID: 16803 RVA: 0x00102711 File Offset: 0x00100911
		[Bindable(true)]
		[XmlAttribute("IdLoaithuoc")]
		public short? IdLoaithuoc
		{
			get
			{
				return this.GetColumnValue<short?>("id_loaithuoc");
			}
			set
			{
				base.SetColumnValue("id_loaithuoc", value);
			}
		}

		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x060041A4 RID: 16804 RVA: 0x00102728 File Offset: 0x00100928
		// (set) Token: 0x060041A5 RID: 16805 RVA: 0x00102745 File Offset: 0x00100945
		[Bindable(true)]
		[XmlAttribute("TenPhongchidinh")]
		public string TenPhongchidinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_phongchidinh");
			}
			set
			{
				base.SetColumnValue("ten_phongchidinh", value);
			}
		}

		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x060041A6 RID: 16806 RVA: 0x00102758 File Offset: 0x00100958
		// (set) Token: 0x060041A7 RID: 16807 RVA: 0x00102775 File Offset: 0x00100975
		[XmlAttribute("TenKhoachidinh")]
		[Bindable(true)]
		public string TenKhoachidinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoachidinh");
			}
			set
			{
				base.SetColumnValue("ten_khoachidinh", value);
			}
		}

		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x060041A8 RID: 16808 RVA: 0x00102788 File Offset: 0x00100988
		// (set) Token: 0x060041A9 RID: 16809 RVA: 0x001027A5 File Offset: 0x001009A5
		[XmlAttribute("TenBacsiChidinh")]
		[Bindable(true)]
		public string TenBacsiChidinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_bacsi_chidinh");
			}
			set
			{
				base.SetColumnValue("ten_bacsi_chidinh", value);
			}
		}

		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x060041AA RID: 16810 RVA: 0x001027B8 File Offset: 0x001009B8
		// (set) Token: 0x060041AB RID: 16811 RVA: 0x001027D5 File Offset: 0x001009D5
		[Bindable(true)]
		[XmlAttribute("TenNguoitiem")]
		public string TenNguoitiem
		{
			get
			{
				return this.GetColumnValue<string>("ten_nguoitiem");
			}
			set
			{
				base.SetColumnValue("ten_nguoitiem", value);
			}
		}

		// Token: 0x170015F2 RID: 5618
		// (get) Token: 0x060041AC RID: 16812 RVA: 0x001027E8 File Offset: 0x001009E8
		// (set) Token: 0x060041AD RID: 16813 RVA: 0x00102805 File Offset: 0x00100A05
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

		// Token: 0x170015F3 RID: 5619
		// (get) Token: 0x060041AE RID: 16814 RVA: 0x00102818 File Offset: 0x00100A18
		// (set) Token: 0x060041AF RID: 16815 RVA: 0x00102835 File Offset: 0x00100A35
		[Bindable(true)]
		[XmlAttribute("IdChitietdonthuoc")]
		public long IdChitietdonthuoc
		{
			get
			{
				return this.GetColumnValue<long>("id_chitietdonthuoc");
			}
			set
			{
				base.SetColumnValue("id_chitietdonthuoc", value);
			}
		}

		// Token: 0x170015F4 RID: 5620
		// (get) Token: 0x060041B0 RID: 16816 RVA: 0x0010284C File Offset: 0x00100A4C
		// (set) Token: 0x060041B1 RID: 16817 RVA: 0x00102869 File Offset: 0x00100A69
		[Bindable(true)]
		[XmlAttribute("IdKho")]
		public int? IdKho
		{
			get
			{
				return this.GetColumnValue<int?>("id_kho");
			}
			set
			{
				base.SetColumnValue("id_kho", value);
			}
		}

		// Token: 0x170015F5 RID: 5621
		// (get) Token: 0x060041B2 RID: 16818 RVA: 0x00102880 File Offset: 0x00100A80
		// (set) Token: 0x060041B3 RID: 16819 RVA: 0x0010289D File Offset: 0x00100A9D
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return this.GetColumnValue<int>("id_thuoc");
			}
			set
			{
				base.SetColumnValue("id_thuoc", value);
			}
		}

		// Token: 0x170015F6 RID: 5622
		// (get) Token: 0x060041B4 RID: 16820 RVA: 0x001028B4 File Offset: 0x00100AB4
		// (set) Token: 0x060041B5 RID: 16821 RVA: 0x001028D1 File Offset: 0x00100AD1
		[Bindable(true)]
		[XmlAttribute("NgayHethan")]
		public DateTime NgayHethan
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_hethan");
			}
			set
			{
				base.SetColumnValue("ngay_hethan", value);
			}
		}

		// Token: 0x170015F7 RID: 5623
		// (get) Token: 0x060041B6 RID: 16822 RVA: 0x001028E8 File Offset: 0x00100AE8
		// (set) Token: 0x060041B7 RID: 16823 RVA: 0x00102905 File Offset: 0x00100B05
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

		// Token: 0x170015F8 RID: 5624
		// (get) Token: 0x060041B8 RID: 16824 RVA: 0x0010291C File Offset: 0x00100B1C
		// (set) Token: 0x060041B9 RID: 16825 RVA: 0x00102939 File Offset: 0x00100B39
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

		// Token: 0x170015F9 RID: 5625
		// (get) Token: 0x060041BA RID: 16826 RVA: 0x00102950 File Offset: 0x00100B50
		// (set) Token: 0x060041BB RID: 16827 RVA: 0x0010296D File Offset: 0x00100B6D
		[XmlAttribute("GiaBan")]
		[Bindable(true)]
		public decimal? GiaBan
		{
			get
			{
				return this.GetColumnValue<decimal?>("gia_ban");
			}
			set
			{
				base.SetColumnValue("gia_ban", value);
			}
		}

		// Token: 0x170015FA RID: 5626
		// (get) Token: 0x060041BC RID: 16828 RVA: 0x00102984 File Offset: 0x00100B84
		// (set) Token: 0x060041BD RID: 16829 RVA: 0x001029A1 File Offset: 0x00100BA1
		[Bindable(true)]
		[XmlAttribute("GiaNhap")]
		public decimal? GiaNhap
		{
			get
			{
				return this.GetColumnValue<decimal?>("gia_nhap");
			}
			set
			{
				base.SetColumnValue("gia_nhap", value);
			}
		}

		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x060041BE RID: 16830 RVA: 0x001029B8 File Offset: 0x00100BB8
		// (set) Token: 0x060041BF RID: 16831 RVA: 0x001029D5 File Offset: 0x00100BD5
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

		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x060041C0 RID: 16832 RVA: 0x001029EC File Offset: 0x00100BEC
		// (set) Token: 0x060041C1 RID: 16833 RVA: 0x00102A09 File Offset: 0x00100C09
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

		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x060041C2 RID: 16834 RVA: 0x00102A20 File Offset: 0x00100C20
		// (set) Token: 0x060041C3 RID: 16835 RVA: 0x00102A3D File Offset: 0x00100C3D
		[Bindable(true)]
		[XmlAttribute("PhuThu")]
		public decimal? PhuThu
		{
			get
			{
				return this.GetColumnValue<decimal?>("phu_thu");
			}
			set
			{
				base.SetColumnValue("phu_thu", value);
			}
		}

		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x060041C4 RID: 16836 RVA: 0x00102A54 File Offset: 0x00100C54
		// (set) Token: 0x060041C5 RID: 16837 RVA: 0x00102A71 File Offset: 0x00100C71
		[XmlAttribute("BhytChitra")]
		[Bindable(true)]
		public decimal? BhytChitra
		{
			get
			{
				return this.GetColumnValue<decimal?>("bhyt_chitra");
			}
			set
			{
				base.SetColumnValue("bhyt_chitra", value);
			}
		}

		// Token: 0x170015FF RID: 5631
		// (get) Token: 0x060041C6 RID: 16838 RVA: 0x00102A88 File Offset: 0x00100C88
		// (set) Token: 0x060041C7 RID: 16839 RVA: 0x00102AA5 File Offset: 0x00100CA5
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
		public decimal? BnhanChitra
		{
			get
			{
				return this.GetColumnValue<decimal?>("bnhan_chitra");
			}
			set
			{
				base.SetColumnValue("bnhan_chitra", value);
			}
		}

		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x060041C8 RID: 16840 RVA: 0x00102ABC File Offset: 0x00100CBC
		// (set) Token: 0x060041C9 RID: 16841 RVA: 0x00102AD9 File Offset: 0x00100CD9
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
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

		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x060041CA RID: 16842 RVA: 0x00102AF0 File Offset: 0x00100CF0
		// (set) Token: 0x060041CB RID: 16843 RVA: 0x00102B0D File Offset: 0x00100D0D
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
		public long? IdThuockho
		{
			get
			{
				return this.GetColumnValue<long?>("id_thuockho");
			}
			set
			{
				base.SetColumnValue("id_thuockho", value);
			}
		}

		// Token: 0x17001602 RID: 5634
		// (get) Token: 0x060041CC RID: 16844 RVA: 0x00102B24 File Offset: 0x00100D24
		// (set) Token: 0x060041CD RID: 16845 RVA: 0x00102B41 File Offset: 0x00100D41
		[Bindable(true)]
		[XmlAttribute("SoLo")]
		public string SoLo
		{
			get
			{
				return this.GetColumnValue<string>("so_lo");
			}
			set
			{
				base.SetColumnValue("so_lo", value);
			}
		}

		// Token: 0x17001603 RID: 5635
		// (get) Token: 0x060041CE RID: 16846 RVA: 0x00102B54 File Offset: 0x00100D54
		// (set) Token: 0x060041CF RID: 16847 RVA: 0x00102B71 File Offset: 0x00100D71
		[XmlAttribute("SoDky")]
		[Bindable(true)]
		public string SoDky
		{
			get
			{
				return this.GetColumnValue<string>("so_dky");
			}
			set
			{
				base.SetColumnValue("so_dky", value);
			}
		}

		// Token: 0x17001604 RID: 5636
		// (get) Token: 0x060041D0 RID: 16848 RVA: 0x00102B84 File Offset: 0x00100D84
		// (set) Token: 0x060041D1 RID: 16849 RVA: 0x00102BA1 File Offset: 0x00100DA1
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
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

		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x060041D2 RID: 16850 RVA: 0x00102BB8 File Offset: 0x00100DB8
		// (set) Token: 0x060041D3 RID: 16851 RVA: 0x00102BD5 File Offset: 0x00100DD5
		[XmlAttribute("Vat")]
		[Bindable(true)]
		public decimal? Vat
		{
			get
			{
				return this.GetColumnValue<decimal?>("vat");
			}
			set
			{
				base.SetColumnValue("vat", value);
			}
		}

		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x060041D4 RID: 16852 RVA: 0x00102BEC File Offset: 0x00100DEC
		// (set) Token: 0x060041D5 RID: 16853 RVA: 0x00102C09 File Offset: 0x00100E09
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return this.GetColumnValue<string>("ma_nhacungcap");
			}
			set
			{
				base.SetColumnValue("ma_nhacungcap", value);
			}
		}

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x060041D6 RID: 16854 RVA: 0x00102C1C File Offset: 0x00100E1C
		// (set) Token: 0x060041D7 RID: 16855 RVA: 0x00102C39 File Offset: 0x00100E39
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

		// Token: 0x17001608 RID: 5640
		// (get) Token: 0x060041D8 RID: 16856 RVA: 0x00102C50 File Offset: 0x00100E50
		// (set) Token: 0x060041D9 RID: 16857 RVA: 0x00102C6D File Offset: 0x00100E6D
		[Bindable(true)]
		[XmlAttribute("TrangthaiChitiet")]
		public byte? TrangthaiChitiet
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_chitiet");
			}
			set
			{
				base.SetColumnValue("trangthai_chitiet", value);
			}
		}

		// Token: 0x17001609 RID: 5641
		// (get) Token: 0x060041DA RID: 16858 RVA: 0x00102C84 File Offset: 0x00100E84
		// (set) Token: 0x060041DB RID: 16859 RVA: 0x00102CA1 File Offset: 0x00100EA1
		[Bindable(true)]
		[XmlAttribute("IdThanhtoan")]
		public int? IdThanhtoan
		{
			get
			{
				return this.GetColumnValue<int?>("id_thanhtoan");
			}
			set
			{
				base.SetColumnValue("id_thanhtoan", value);
			}
		}

		// Token: 0x1700160A RID: 5642
		// (get) Token: 0x060041DC RID: 16860 RVA: 0x00102CB8 File Offset: 0x00100EB8
		// (set) Token: 0x060041DD RID: 16861 RVA: 0x00102CD5 File Offset: 0x00100ED5
		[XmlAttribute("NgayThanhtoanChitiet")]
		[Bindable(true)]
		public DateTime? NgayThanhtoanChitiet
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_thanhtoan_chitiet");
			}
			set
			{
				base.SetColumnValue("ngay_thanhtoan_chitiet", value);
			}
		}

		// Token: 0x1700160B RID: 5643
		// (get) Token: 0x060041DE RID: 16862 RVA: 0x00102CEC File Offset: 0x00100EEC
		// (set) Token: 0x060041DF RID: 16863 RVA: 0x00102D09 File Offset: 0x00100F09
		[Bindable(true)]
		[XmlAttribute("SttIn")]
		public short? SttIn
		{
			get
			{
				return this.GetColumnValue<short?>("stt_in");
			}
			set
			{
				base.SetColumnValue("stt_in", value);
			}
		}

		// Token: 0x1700160C RID: 5644
		// (get) Token: 0x060041E0 RID: 16864 RVA: 0x00102D20 File Offset: 0x00100F20
		// (set) Token: 0x060041E1 RID: 16865 RVA: 0x00102D3D File Offset: 0x00100F3D
		[XmlAttribute("TrangthaiThanhtoanChitiet")]
		[Bindable(true)]
		public byte? TrangthaiThanhtoanChitiet
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_thanhtoan_chitiet");
			}
			set
			{
				base.SetColumnValue("trangthai_thanhtoan_chitiet", value);
			}
		}

		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x060041E2 RID: 16866 RVA: 0x00102D54 File Offset: 0x00100F54
		// (set) Token: 0x060041E3 RID: 16867 RVA: 0x00102D71 File Offset: 0x00100F71
		[XmlAttribute("CachDung")]
		[Bindable(true)]
		public string CachDung
		{
			get
			{
				return this.GetColumnValue<string>("cach_dung");
			}
			set
			{
				base.SetColumnValue("cach_dung", value);
			}
		}

		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x060041E4 RID: 16868 RVA: 0x00102D84 File Offset: 0x00100F84
		// (set) Token: 0x060041E5 RID: 16869 RVA: 0x00102DA1 File Offset: 0x00100FA1
		[XmlAttribute("ChidanThem")]
		[Bindable(true)]
		public string ChidanThem
		{
			get
			{
				return this.GetColumnValue<string>("chidan_them");
			}
			set
			{
				base.SetColumnValue("chidan_them", value);
			}
		}

		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x060041E6 RID: 16870 RVA: 0x00102DB4 File Offset: 0x00100FB4
		// (set) Token: 0x060041E7 RID: 16871 RVA: 0x00102DD1 File Offset: 0x00100FD1
		[XmlAttribute("SoQdinhthau")]
		[Bindable(true)]
		public string SoQdinhthau
		{
			get
			{
				return this.GetColumnValue<string>("so_qdinhthau");
			}
			set
			{
				base.SetColumnValue("so_qdinhthau", value);
			}
		}

		// Token: 0x17001610 RID: 5648
		// (get) Token: 0x060041E8 RID: 16872 RVA: 0x00102DE4 File Offset: 0x00100FE4
		// (set) Token: 0x060041E9 RID: 16873 RVA: 0x00102E01 File Offset: 0x00101001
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

		// Token: 0x17001611 RID: 5649
		// (get) Token: 0x060041EA RID: 16874 RVA: 0x00102E14 File Offset: 0x00101014
		// (set) Token: 0x060041EB RID: 16875 RVA: 0x00102E31 File Offset: 0x00101031
		[XmlAttribute("SolanDung")]
		[Bindable(true)]
		public string SolanDung
		{
			get
			{
				return this.GetColumnValue<string>("solan_dung");
			}
			set
			{
				base.SetColumnValue("solan_dung", value);
			}
		}

		// Token: 0x17001612 RID: 5650
		// (get) Token: 0x060041EC RID: 16876 RVA: 0x00102E44 File Offset: 0x00101044
		// (set) Token: 0x060041ED RID: 16877 RVA: 0x00102E61 File Offset: 0x00101061
		[Bindable(true)]
		[XmlAttribute("SoluongDung")]
		public string SoluongDung
		{
			get
			{
				return this.GetColumnValue<string>("soluong_dung");
			}
			set
			{
				base.SetColumnValue("soluong_dung", value);
			}
		}

		// Token: 0x17001613 RID: 5651
		// (get) Token: 0x060041EE RID: 16878 RVA: 0x00102E74 File Offset: 0x00101074
		// (set) Token: 0x060041EF RID: 16879 RVA: 0x00102E91 File Offset: 0x00101091
		[XmlAttribute("SluongSua")]
		[Bindable(true)]
		public int? SluongSua
		{
			get
			{
				return this.GetColumnValue<int?>("sluong_sua");
			}
			set
			{
				base.SetColumnValue("sluong_sua", value);
			}
		}

		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x060041F0 RID: 16880 RVA: 0x00102EA8 File Offset: 0x001010A8
		// (set) Token: 0x060041F1 RID: 16881 RVA: 0x00102EC5 File Offset: 0x001010C5
		[XmlAttribute("SluongLinh")]
		[Bindable(true)]
		public int? SluongLinh
		{
			get
			{
				return this.GetColumnValue<int?>("sluong_linh");
			}
			set
			{
				base.SetColumnValue("sluong_linh", value);
			}
		}

		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x060041F2 RID: 16882 RVA: 0x00102EDC File Offset: 0x001010DC
		// (set) Token: 0x060041F3 RID: 16883 RVA: 0x00102EF9 File Offset: 0x001010F9
		[XmlAttribute("SoluongHuy")]
		[Bindable(true)]
		public int? SoluongHuy
		{
			get
			{
				return this.GetColumnValue<int?>("soluong_huy");
			}
			set
			{
				base.SetColumnValue("soluong_huy", value);
			}
		}

		// Token: 0x17001616 RID: 5654
		// (get) Token: 0x060041F4 RID: 16884 RVA: 0x00102F10 File Offset: 0x00101110
		// (set) Token: 0x060041F5 RID: 16885 RVA: 0x00102F2D File Offset: 0x0010112D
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

		// Token: 0x17001617 RID: 5655
		// (get) Token: 0x060041F6 RID: 16886 RVA: 0x00102F44 File Offset: 0x00101144
		// (set) Token: 0x060041F7 RID: 16887 RVA: 0x00102F61 File Offset: 0x00101161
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

		// Token: 0x17001618 RID: 5656
		// (get) Token: 0x060041F8 RID: 16888 RVA: 0x00102F78 File Offset: 0x00101178
		// (set) Token: 0x060041F9 RID: 16889 RVA: 0x00102F95 File Offset: 0x00101195
		[Bindable(true)]
		[XmlAttribute("NgayNhap")]
		public DateTime? NgayNhap
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_nhap");
			}
			set
			{
				base.SetColumnValue("ngay_nhap", value);
			}
		}

		// Token: 0x17001619 RID: 5657
		// (get) Token: 0x060041FA RID: 16890 RVA: 0x00102FAC File Offset: 0x001011AC
		// (set) Token: 0x060041FB RID: 16891 RVA: 0x00102FC9 File Offset: 0x001011C9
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

		// Token: 0x1700161A RID: 5658
		// (get) Token: 0x060041FC RID: 16892 RVA: 0x00102FE0 File Offset: 0x001011E0
		// (set) Token: 0x060041FD RID: 16893 RVA: 0x00102FFD File Offset: 0x001011FD
		[Bindable(true)]
		[XmlAttribute("MotaThemChitiet")]
		public string MotaThemChitiet
		{
			get
			{
				return this.GetColumnValue<string>("mota_them_chitiet");
			}
			set
			{
				base.SetColumnValue("mota_them_chitiet", value);
			}
		}

		// Token: 0x1700161B RID: 5659
		// (get) Token: 0x060041FE RID: 16894 RVA: 0x00103010 File Offset: 0x00101210
		// (set) Token: 0x060041FF RID: 16895 RVA: 0x0010302D File Offset: 0x0010122D
		[XmlAttribute("SngayHethan")]
		[Bindable(true)]
		public string SngayHethan
		{
			get
			{
				return this.GetColumnValue<string>("sngay_hethan");
			}
			set
			{
				base.SetColumnValue("sngay_hethan", value);
			}
		}

		// Token: 0x1700161C RID: 5660
		// (get) Token: 0x06004200 RID: 16896 RVA: 0x00103040 File Offset: 0x00101240
		// (set) Token: 0x06004201 RID: 16897 RVA: 0x0010305D File Offset: 0x0010125D
		[Bindable(true)]
		[XmlAttribute("SngayNhap")]
		public string SngayNhap
		{
			get
			{
				return this.GetColumnValue<string>("sngay_nhap");
			}
			set
			{
				base.SetColumnValue("sngay_nhap", value);
			}
		}

		// Token: 0x1700161D RID: 5661
		// (get) Token: 0x06004202 RID: 16898 RVA: 0x00103070 File Offset: 0x00101270
		// (set) Token: 0x06004203 RID: 16899 RVA: 0x0010308D File Offset: 0x0010128D
		[XmlAttribute("MadoituongGia")]
		[Bindable(true)]
		public string MadoituongGia
		{
			get
			{
				return this.GetColumnValue<string>("madoituong_gia");
			}
			set
			{
				base.SetColumnValue("madoituong_gia", value);
			}
		}

		// Token: 0x1700161E RID: 5662
		// (get) Token: 0x06004204 RID: 16900 RVA: 0x001030A0 File Offset: 0x001012A0
		// (set) Token: 0x06004205 RID: 16901 RVA: 0x001030BD File Offset: 0x001012BD
		[XmlAttribute("KieuBiendong")]
		[Bindable(true)]
		public string KieuBiendong
		{
			get
			{
				return this.GetColumnValue<string>("kieu_biendong");
			}
			set
			{
				base.SetColumnValue("kieu_biendong", value);
			}
		}

		// Token: 0x1700161F RID: 5663
		// (get) Token: 0x06004206 RID: 16902 RVA: 0x001030D0 File Offset: 0x001012D0
		// (set) Token: 0x06004207 RID: 16903 RVA: 0x001030ED File Offset: 0x001012ED
		[Bindable(true)]
		[XmlAttribute("MuiThu")]
		public byte? MuiThu
		{
			get
			{
				return this.GetColumnValue<byte?>("mui_thu");
			}
			set
			{
				base.SetColumnValue("mui_thu", value);
			}
		}

		// Token: 0x17001620 RID: 5664
		// (get) Token: 0x06004208 RID: 16904 RVA: 0x00103104 File Offset: 0x00101304
		// (set) Token: 0x06004209 RID: 16905 RVA: 0x00103121 File Offset: 0x00101321
		[Bindable(true)]
		[XmlAttribute("NgayhenMuiketiep")]
		public DateTime? NgayhenMuiketiep
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngayhen_muiketiep");
			}
			set
			{
				base.SetColumnValue("ngayhen_muiketiep", value);
			}
		}

		// Token: 0x17001621 RID: 5665
		// (get) Token: 0x0600420A RID: 16906 RVA: 0x00103138 File Offset: 0x00101338
		// (set) Token: 0x0600420B RID: 16907 RVA: 0x00103155 File Offset: 0x00101355
		[XmlAttribute("DaDung")]
		[Bindable(true)]
		public byte DaDung
		{
			get
			{
				return this.GetColumnValue<byte>("da_dung");
			}
			set
			{
				base.SetColumnValue("da_dung", value);
			}
		}

		// Token: 0x17001622 RID: 5666
		// (get) Token: 0x0600420C RID: 16908 RVA: 0x0010316C File Offset: 0x0010136C
		// (set) Token: 0x0600420D RID: 16909 RVA: 0x00103189 File Offset: 0x00101389
		[XmlAttribute("NgaySudung")]
		[Bindable(true)]
		public DateTime? NgaySudung
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_sudung");
			}
			set
			{
				base.SetColumnValue("ngay_sudung", value);
			}
		}

		// Token: 0x17001623 RID: 5667
		// (get) Token: 0x0600420E RID: 16910 RVA: 0x001031A0 File Offset: 0x001013A0
		// (set) Token: 0x0600420F RID: 16911 RVA: 0x001031BD File Offset: 0x001013BD
		[XmlAttribute("LydoTiemchung")]
		[Bindable(true)]
		public string LydoTiemchung
		{
			get
			{
				return this.GetColumnValue<string>("lydo_tiemchung");
			}
			set
			{
				base.SetColumnValue("lydo_tiemchung", value);
			}
		}

		// Token: 0x17001624 RID: 5668
		// (get) Token: 0x06004210 RID: 16912 RVA: 0x001031D0 File Offset: 0x001013D0
		// (set) Token: 0x06004211 RID: 16913 RVA: 0x001031ED File Offset: 0x001013ED
		[Bindable(true)]
		[XmlAttribute("NguoiTiem")]
		public short? NguoiTiem
		{
			get
			{
				return this.GetColumnValue<short?>("nguoi_tiem");
			}
			set
			{
				base.SetColumnValue("nguoi_tiem", value);
			}
		}

		// Token: 0x17001625 RID: 5669
		// (get) Token: 0x06004212 RID: 16914 RVA: 0x00103204 File Offset: 0x00101404
		// (set) Token: 0x06004213 RID: 16915 RVA: 0x00103221 File Offset: 0x00101421
		[XmlAttribute("VitriTiem")]
		[Bindable(true)]
		public string VitriTiem
		{
			get
			{
				return this.GetColumnValue<string>("vitri_tiem");
			}
			set
			{
				base.SetColumnValue("vitri_tiem", value);
			}
		}

		// Token: 0x17001626 RID: 5670
		// (get) Token: 0x06004214 RID: 16916 RVA: 0x00103234 File Offset: 0x00101434
		// (set) Token: 0x06004215 RID: 16917 RVA: 0x00103251 File Offset: 0x00101451
		[Bindable(true)]
		[XmlAttribute("PhanungSautiem")]
		public string PhanungSautiem
		{
			get
			{
				return this.GetColumnValue<string>("phanung_sautiem");
			}
			set
			{
				base.SetColumnValue("phanung_sautiem", value);
			}
		}

		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x06004216 RID: 16918 RVA: 0x00103264 File Offset: 0x00101464
		// (set) Token: 0x06004217 RID: 16919 RVA: 0x00103281 File Offset: 0x00101481
		[XmlAttribute("Xutri")]
		[Bindable(true)]
		public string Xutri
		{
			get
			{
				return this.GetColumnValue<string>("xutri");
			}
			set
			{
				base.SetColumnValue("xutri", value);
			}
		}

		// Token: 0x17001628 RID: 5672
		// (get) Token: 0x06004218 RID: 16920 RVA: 0x00103294 File Offset: 0x00101494
		// (set) Token: 0x06004219 RID: 16921 RVA: 0x001032B1 File Offset: 0x001014B1
		[XmlAttribute("KetluanNguyennhan")]
		[Bindable(true)]
		public string KetluanNguyennhan
		{
			get
			{
				return this.GetColumnValue<string>("ketluan_nguyennhan");
			}
			set
			{
				base.SetColumnValue("ketluan_nguyennhan", value);
			}
		}

		// Token: 0x17001629 RID: 5673
		// (get) Token: 0x0600421A RID: 16922 RVA: 0x001032C4 File Offset: 0x001014C4
		// (set) Token: 0x0600421B RID: 16923 RVA: 0x001032E1 File Offset: 0x001014E1
		[Bindable(true)]
		[XmlAttribute("KetQua")]
		public string KetQua
		{
			get
			{
				return this.GetColumnValue<string>("ket_qua");
			}
			set
			{
				base.SetColumnValue("ket_qua", value);
			}
		}

		// Token: 0x1700162A RID: 5674
		// (get) Token: 0x0600421C RID: 16924 RVA: 0x001032F4 File Offset: 0x001014F4
		// (set) Token: 0x0600421D RID: 16925 RVA: 0x00103311 File Offset: 0x00101511
		[XmlAttribute("TenVitriTiem")]
		[Bindable(true)]
		public string TenVitriTiem
		{
			get
			{
				return this.GetColumnValue<string>("ten_vitri_tiem");
			}
			set
			{
				base.SetColumnValue("ten_vitri_tiem", value);
			}
		}

		// Token: 0x1700162B RID: 5675
		// (get) Token: 0x0600421E RID: 16926 RVA: 0x00103324 File Offset: 0x00101524
		// (set) Token: 0x0600421F RID: 16927 RVA: 0x00103341 File Offset: 0x00101541
		[Bindable(true)]
		[XmlAttribute("TenXutri")]
		public string TenXutri
		{
			get
			{
				return this.GetColumnValue<string>("ten_xutri");
			}
			set
			{
				base.SetColumnValue("ten_xutri", value);
			}
		}

		// Token: 0x1700162C RID: 5676
		// (get) Token: 0x06004220 RID: 16928 RVA: 0x00103354 File Offset: 0x00101554
		// (set) Token: 0x06004221 RID: 16929 RVA: 0x00103371 File Offset: 0x00101571
		[Bindable(true)]
		[XmlAttribute("TenPhanungSautiem")]
		public string TenPhanungSautiem
		{
			get
			{
				return this.GetColumnValue<string>("ten_phanung_sautiem");
			}
			set
			{
				base.SetColumnValue("ten_phanung_sautiem", value);
			}
		}

		// Token: 0x1700162D RID: 5677
		// (get) Token: 0x06004222 RID: 16930 RVA: 0x00103384 File Offset: 0x00101584
		// (set) Token: 0x06004223 RID: 16931 RVA: 0x001033A1 File Offset: 0x001015A1
		[Bindable(true)]
		[XmlAttribute("TenKetQua")]
		public string TenKetQua
		{
			get
			{
				return this.GetColumnValue<string>("ten_ket_qua");
			}
			set
			{
				base.SetColumnValue("ten_ket_qua", value);
			}
		}

		// Token: 0x1700162E RID: 5678
		// (get) Token: 0x06004224 RID: 16932 RVA: 0x001033B4 File Offset: 0x001015B4
		// (set) Token: 0x06004225 RID: 16933 RVA: 0x001033D1 File Offset: 0x001015D1
		[XmlAttribute("TenKetluanNguyennhan")]
		[Bindable(true)]
		public string TenKetluanNguyennhan
		{
			get
			{
				return this.GetColumnValue<string>("ten_ketluan_nguyennhan");
			}
			set
			{
				base.SetColumnValue("ten_ketluan_nguyennhan", value);
			}
		}

		// Token: 0x1700162F RID: 5679
		// (get) Token: 0x06004226 RID: 16934 RVA: 0x001033E4 File Offset: 0x001015E4
		// (set) Token: 0x06004227 RID: 16935 RVA: 0x00103401 File Offset: 0x00101601
		[Bindable(true)]
		[XmlAttribute("HenNhaclai")]
		public string HenNhaclai
		{
			get
			{
				return this.GetColumnValue<string>("hen_nhaclai");
			}
			set
			{
				base.SetColumnValue("hen_nhaclai", value);
			}
		}

		// Token: 0x17001630 RID: 5680
		// (get) Token: 0x06004228 RID: 16936 RVA: 0x00103414 File Offset: 0x00101614
		// (set) Token: 0x06004229 RID: 16937 RVA: 0x00103431 File Offset: 0x00101631
		[XmlAttribute("TenThuoc")]
		[Bindable(true)]
		public string TenThuoc
		{
			get
			{
				return this.GetColumnValue<string>("ten_thuoc");
			}
			set
			{
				base.SetColumnValue("ten_thuoc", value);
			}
		}

		// Token: 0x17001631 RID: 5681
		// (get) Token: 0x0600422A RID: 16938 RVA: 0x00103444 File Offset: 0x00101644
		// (set) Token: 0x0600422B RID: 16939 RVA: 0x00103461 File Offset: 0x00101661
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

		// Token: 0x17001632 RID: 5682
		// (get) Token: 0x0600422C RID: 16940 RVA: 0x00103474 File Offset: 0x00101674
		// (set) Token: 0x0600422D RID: 16941 RVA: 0x00103491 File Offset: 0x00101691
		[XmlAttribute("TinhChat")]
		[Bindable(true)]
		public byte TinhChat
		{
			get
			{
				return this.GetColumnValue<byte>("tinh_chat");
			}
			set
			{
				base.SetColumnValue("tinh_chat", value);
			}
		}

		// Token: 0x17001633 RID: 5683
		// (get) Token: 0x0600422E RID: 16942 RVA: 0x001034A8 File Offset: 0x001016A8
		// (set) Token: 0x0600422F RID: 16943 RVA: 0x001034C5 File Offset: 0x001016C5
		[XmlAttribute("HoatChat")]
		[Bindable(true)]
		public string HoatChat
		{
			get
			{
				return this.GetColumnValue<string>("hoat_chat");
			}
			set
			{
				base.SetColumnValue("hoat_chat", value);
			}
		}

		// Token: 0x17001634 RID: 5684
		// (get) Token: 0x06004230 RID: 16944 RVA: 0x001034D8 File Offset: 0x001016D8
		// (set) Token: 0x06004231 RID: 16945 RVA: 0x001034F5 File Offset: 0x001016F5
		[Bindable(true)]
		[XmlAttribute("HamLuong")]
		public string HamLuong
		{
			get
			{
				return this.GetColumnValue<string>("ham_luong");
			}
			set
			{
				base.SetColumnValue("ham_luong", value);
			}
		}

		// Token: 0x17001635 RID: 5685
		// (get) Token: 0x06004232 RID: 16946 RVA: 0x00103508 File Offset: 0x00101708
		// (set) Token: 0x06004233 RID: 16947 RVA: 0x00103525 File Offset: 0x00101725
		[Bindable(true)]
		[XmlAttribute("DangBaoche")]
		public string DangBaoche
		{
			get
			{
				return this.GetColumnValue<string>("dang_baoche");
			}
			set
			{
				base.SetColumnValue("dang_baoche", value);
			}
		}

		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x06004234 RID: 16948 RVA: 0x00103538 File Offset: 0x00101738
		// (set) Token: 0x06004235 RID: 16949 RVA: 0x00103555 File Offset: 0x00101755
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

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x06004236 RID: 16950 RVA: 0x00103568 File Offset: 0x00101768
		// (set) Token: 0x06004237 RID: 16951 RVA: 0x00103585 File Offset: 0x00101785
		[XmlAttribute("TenthuocBietduoc")]
		[Bindable(true)]
		public string TenthuocBietduoc
		{
			get
			{
				return this.GetColumnValue<string>("tenthuoc_bietduoc");
			}
			set
			{
				base.SetColumnValue("tenthuoc_bietduoc", value);
			}
		}

		// Token: 0x17001638 RID: 5688
		// (get) Token: 0x06004238 RID: 16952 RVA: 0x00103598 File Offset: 0x00101798
		// (set) Token: 0x06004239 RID: 16953 RVA: 0x001035B5 File Offset: 0x001017B5
		[XmlAttribute("MaLoaithuoc")]
		[Bindable(true)]
		public string MaLoaithuoc
		{
			get
			{
				return this.GetColumnValue<string>("ma_loaithuoc");
			}
			set
			{
				base.SetColumnValue("ma_loaithuoc", value);
			}
		}

		// Token: 0x0600423A RID: 16954 RVA: 0x001035C8 File Offset: 0x001017C8
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x0600423B RID: 16955 RVA: 0x001035E4 File Offset: 0x001017E4
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x0200022A RID: 554
		public struct Columns
		{
			// Token: 0x04000C7C RID: 3196
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000C7D RID: 3197
			public static string IdPhieudieutri = "id_phieudieutri";

			// Token: 0x04000C7E RID: 3198
			public static string IdKhoadieutri = "id_khoadieutri";

			// Token: 0x04000C7F RID: 3199
			public static string IdDonthuocthaythe = "id_donthuocthaythe";

			// Token: 0x04000C80 RID: 3200
			public static string IdKham = "id_kham";

			// Token: 0x04000C81 RID: 3201
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000C82 RID: 3202
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000C83 RID: 3203
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x04000C84 RID: 3204
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x04000C85 RID: 3205
			public static string TrangThai = "trang_thai";

			// Token: 0x04000C86 RID: 3206
			public static string TthaiTonghop = "tthai_tonghop";

			// Token: 0x04000C87 RID: 3207
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000C88 RID: 3208
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000C89 RID: 3209
			public static string IdGoi = "id_goi";

			// Token: 0x04000C8A RID: 3210
			public static string TrongGoi = "trong_goi";

			// Token: 0x04000C8B RID: 3211
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000C8C RID: 3212
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000C8D RID: 3213
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000C8E RID: 3214
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000C8F RID: 3215
			public static string MotaThem = "mota_them";

			// Token: 0x04000C90 RID: 3216
			public static string TenDonthuoc = "ten_donthuoc";

			// Token: 0x04000C91 RID: 3217
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000C92 RID: 3218
			public static string Noitru = "noitru";

			// Token: 0x04000C93 RID: 3219
			public static string KieuDonthuoc = "kieu_donthuoc";

			// Token: 0x04000C94 RID: 3220
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x04000C95 RID: 3221
			public static string IdBuongGiuong = "id_buong_giuong";

			// Token: 0x04000C96 RID: 3222
			public static string IdBuongNoitru = "id_buong_noitru";

			// Token: 0x04000C97 RID: 3223
			public static string IdGiuongNoitru = "id_giuong_noitru";

			// Token: 0x04000C98 RID: 3224
			public static string LoidanBacsi = "loidan_bacsi";

			// Token: 0x04000C99 RID: 3225
			public static string NgayTaikham = "ngay_taikham";

			// Token: 0x04000C9A RID: 3226
			public static string TaiKham = "tai_kham";

			// Token: 0x04000C9B RID: 3227
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000C9C RID: 3228
			public static string NgayCapphat = "ngay_capphat";

			// Token: 0x04000C9D RID: 3229
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000C9E RID: 3230
			public static string NgayChot = "ngay_chot";

			// Token: 0x04000C9F RID: 3231
			public static string IdChot = "id_chot";

			// Token: 0x04000CA0 RID: 3232
			public static string NgayHuychot = "ngay_huychot";

			// Token: 0x04000CA1 RID: 3233
			public static string NguoiHuychot = "nguoi_huychot";

			// Token: 0x04000CA2 RID: 3234
			public static string LydoHuychot = "lydo_huychot";

			// Token: 0x04000CA3 RID: 3235
			public static string NgayHuyxacnhan = "ngay_huyxacnhan";

			// Token: 0x04000CA4 RID: 3236
			public static string NguoiHuyxacnhan = "nguoi_huyxacnhan";

			// Token: 0x04000CA5 RID: 3237
			public static string LydoHuyxacnhan = "lydo_huyxacnhan";

			// Token: 0x04000CA6 RID: 3238
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x04000CA7 RID: 3239
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x04000CA8 RID: 3240
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000CA9 RID: 3241
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000CAA RID: 3242
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000CAB RID: 3243
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000CAC RID: 3244
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000CAD RID: 3245
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000CAE RID: 3246
			public static string LastActionName = "LastActionName";

			// Token: 0x04000CAF RID: 3247
			public static string Chon = "CHON";

			// Token: 0x04000CB0 RID: 3248
			public static string TenNhanvien = "ten_nhanvien";

			// Token: 0x04000CB1 RID: 3249
			public static string PtramBhytNoitru = "ptram_bhyt_noitru";

			// Token: 0x04000CB2 RID: 3250
			public static string Tt = "TT";

			// Token: 0x04000CB3 RID: 3251
			public static string TtBn = "TT_BN";

			// Token: 0x04000CB4 RID: 3252
			public static string TtBnKhongPhuthu = "TT_BN_KHONG_PHUTHU";

			// Token: 0x04000CB5 RID: 3253
			public static string TtBhyt = "TT_BHYT";

			// Token: 0x04000CB6 RID: 3254
			public static string TtKhongPhuthu = "TT_KHONG_PHUTHU";

			// Token: 0x04000CB7 RID: 3255
			public static string TtPhuthu = "TT_PHUTHU";

			// Token: 0x04000CB8 RID: 3256
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x04000CB9 RID: 3257
			public static string TenKho = "ten_kho";

			// Token: 0x04000CBA RID: 3258
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x04000CBB RID: 3259
			public static string TenPhongchidinh = "ten_phongchidinh";

			// Token: 0x04000CBC RID: 3260
			public static string TenKhoachidinh = "ten_khoachidinh";

			// Token: 0x04000CBD RID: 3261
			public static string TenBacsiChidinh = "ten_bacsi_chidinh";

			// Token: 0x04000CBE RID: 3262
			public static string TenNguoitiem = "ten_nguoitiem";

			// Token: 0x04000CBF RID: 3263
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04000CC0 RID: 3264
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x04000CC1 RID: 3265
			public static string IdKho = "id_kho";

			// Token: 0x04000CC2 RID: 3266
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000CC3 RID: 3267
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000CC4 RID: 3268
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000CC5 RID: 3269
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04000CC6 RID: 3270
			public static string GiaBan = "gia_ban";

			// Token: 0x04000CC7 RID: 3271
			public static string GiaNhap = "gia_nhap";

			// Token: 0x04000CC8 RID: 3272
			public static string DonGia = "don_gia";

			// Token: 0x04000CC9 RID: 3273
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000CCA RID: 3274
			public static string PhuThu = "phu_thu";

			// Token: 0x04000CCB RID: 3275
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000CCC RID: 3276
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000CCD RID: 3277
			public static string SoLuong = "so_luong";

			// Token: 0x04000CCE RID: 3278
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000CCF RID: 3279
			public static string SoLo = "so_lo";

			// Token: 0x04000CD0 RID: 3280
			public static string SoDky = "so_dky";

			// Token: 0x04000CD1 RID: 3281
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000CD2 RID: 3282
			public static string Vat = "vat";

			// Token: 0x04000CD3 RID: 3283
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04000CD4 RID: 3284
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x04000CD5 RID: 3285
			public static string TrangthaiChitiet = "trangthai_chitiet";

			// Token: 0x04000CD6 RID: 3286
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04000CD7 RID: 3287
			public static string NgayThanhtoanChitiet = "ngay_thanhtoan_chitiet";

			// Token: 0x04000CD8 RID: 3288
			public static string SttIn = "stt_in";

			// Token: 0x04000CD9 RID: 3289
			public static string TrangthaiThanhtoanChitiet = "trangthai_thanhtoan_chitiet";

			// Token: 0x04000CDA RID: 3290
			public static string CachDung = "cach_dung";

			// Token: 0x04000CDB RID: 3291
			public static string ChidanThem = "chidan_them";

			// Token: 0x04000CDC RID: 3292
			public static string SoQdinhthau = "so_qdinhthau";

			// Token: 0x04000CDD RID: 3293
			public static string DonviTinh = "donvi_tinh";

			// Token: 0x04000CDE RID: 3294
			public static string SolanDung = "solan_dung";

			// Token: 0x04000CDF RID: 3295
			public static string SoluongDung = "soluong_dung";

			// Token: 0x04000CE0 RID: 3296
			public static string SluongSua = "sluong_sua";

			// Token: 0x04000CE1 RID: 3297
			public static string SluongLinh = "sluong_linh";

			// Token: 0x04000CE2 RID: 3298
			public static string SoluongHuy = "soluong_huy";

			// Token: 0x04000CE3 RID: 3299
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000CE4 RID: 3300
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000CE5 RID: 3301
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04000CE6 RID: 3302
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04000CE7 RID: 3303
			public static string MotaThemChitiet = "mota_them_chitiet";

			// Token: 0x04000CE8 RID: 3304
			public static string SngayHethan = "sngay_hethan";

			// Token: 0x04000CE9 RID: 3305
			public static string SngayNhap = "sngay_nhap";

			// Token: 0x04000CEA RID: 3306
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x04000CEB RID: 3307
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x04000CEC RID: 3308
			public static string MuiThu = "mui_thu";

			// Token: 0x04000CED RID: 3309
			public static string NgayhenMuiketiep = "ngayhen_muiketiep";

			// Token: 0x04000CEE RID: 3310
			public static string DaDung = "da_dung";

			// Token: 0x04000CEF RID: 3311
			public static string NgaySudung = "ngay_sudung";

			// Token: 0x04000CF0 RID: 3312
			public static string LydoTiemchung = "lydo_tiemchung";

			// Token: 0x04000CF1 RID: 3313
			public static string NguoiTiem = "nguoi_tiem";

			// Token: 0x04000CF2 RID: 3314
			public static string VitriTiem = "vitri_tiem";

			// Token: 0x04000CF3 RID: 3315
			public static string PhanungSautiem = "phanung_sautiem";

			// Token: 0x04000CF4 RID: 3316
			public static string Xutri = "xutri";

			// Token: 0x04000CF5 RID: 3317
			public static string KetluanNguyennhan = "ketluan_nguyennhan";

			// Token: 0x04000CF6 RID: 3318
			public static string KetQua = "ket_qua";

			// Token: 0x04000CF7 RID: 3319
			public static string TenVitriTiem = "ten_vitri_tiem";

			// Token: 0x04000CF8 RID: 3320
			public static string TenXutri = "ten_xutri";

			// Token: 0x04000CF9 RID: 3321
			public static string TenPhanungSautiem = "ten_phanung_sautiem";

			// Token: 0x04000CFA RID: 3322
			public static string TenKetQua = "ten_ket_qua";

			// Token: 0x04000CFB RID: 3323
			public static string TenKetluanNguyennhan = "ten_ketluan_nguyennhan";

			// Token: 0x04000CFC RID: 3324
			public static string HenNhaclai = "hen_nhaclai";

			// Token: 0x04000CFD RID: 3325
			public static string TenThuoc = "ten_thuoc";

			// Token: 0x04000CFE RID: 3326
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04000CFF RID: 3327
			public static string TinhChat = "tinh_chat";

			// Token: 0x04000D00 RID: 3328
			public static string HoatChat = "hoat_chat";

			// Token: 0x04000D01 RID: 3329
			public static string HamLuong = "ham_luong";

			// Token: 0x04000D02 RID: 3330
			public static string DangBaoche = "dang_baoche";

			// Token: 0x04000D03 RID: 3331
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04000D04 RID: 3332
			public static string TenthuocBietduoc = "tenthuoc_bietduoc";

			// Token: 0x04000D05 RID: 3333
			public static string MaLoaithuoc = "ma_loaithuoc";
		}
	}
}
