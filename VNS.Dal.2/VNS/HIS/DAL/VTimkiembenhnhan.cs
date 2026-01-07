using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002D6 RID: 726
	[Serializable]
	public class VTimkiembenhnhan : ReadOnlyRecord<VTimkiembenhnhan>, IReadOnlyRecord
	{
		// Token: 0x06005AF8 RID: 23288 RVA: 0x0016EBB8 File Offset: 0x0016CDB8
		protected static void SetSQLProps()
		{
			VTimkiembenhnhan.GetTableSchema();
		}

		// Token: 0x17001FCC RID: 8140
		// (get) Token: 0x06005AF9 RID: 23289 RVA: 0x0016EBC4 File Offset: 0x0016CDC4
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

		// Token: 0x06005AFA RID: 23290 RVA: 0x0016EBF4 File Offset: 0x0016CDF4
		private static void GetTableSchema()
		{
			if (!RecordBase<VTimkiembenhnhan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_timkiembenhnhan", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Expr1";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ten_benhnhan";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 100;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "Expr2";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 200;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_tinh_thanhpho";
				tableColumn4.DataType = DbType.AnsiString;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ma_quanhuyen";
				tableColumn5.DataType = DbType.AnsiString;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_sinh";
				tableColumn6.DataType = DbType.DateTime;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "nam_sinh";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "id_gioitinh";
				tableColumn8.DataType = DbType.Byte;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "gioi_tinh";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 5;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "nghe_nghiep";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 100;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "co_quan";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 100;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "Expr3";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 30;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ma_quocgia";
				tableColumn13.DataType = DbType.Int16;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "dien_thoai";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 50;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "Expr4";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 50;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "Expr5";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "dan_toc";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ton_giao";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 50;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "Expr6";
				tableColumn19.DataType = DbType.DateTime;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = false;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "Expr7";
				tableColumn20.DataType = DbType.DateTime;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "Expr8";
				tableColumn21.DataType = DbType.DateTime;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "Expr9";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 50;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "Expr10";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 50;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "Expr11";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 500;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "kieu_benhnhan";
				tableColumn25.DataType = DbType.Byte;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "nguon_goc";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 10;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "mac_dinh";
				tableColumn27.DataType = DbType.Byte;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "Expr12";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 30;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "Expr13";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 30;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "Expr14";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 100;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "Expr15";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 100;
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
				tableColumn33.ColumnName = "dienthoai_lienhe";
				tableColumn33.DataType = DbType.AnsiString;
				tableColumn33.MaxLength = 20;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "fax";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 30;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "nguoi_lienhe";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 100;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "so_tiemchung_QG";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 30;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "Expr16";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 100;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "chuc_vu";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 100;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "ma_benhnhan";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 50;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "so_lo";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 50;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "Expr17";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 10;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = false;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "Expr18";
				tableColumn42.DataType = DbType.DateTime;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = false;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "Expr19";
				tableColumn43.DataType = DbType.AnsiString;
				tableColumn43.MaxLength = 50;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = false;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "id_benhnhan";
				tableColumn44.DataType = DbType.Int64;
				tableColumn44.MaxLength = 0;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = false;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "id_doituong_kcb";
				tableColumn45.DataType = DbType.Int16;
				tableColumn45.MaxLength = 0;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = false;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "ten_doituong_kcb";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 100;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = false;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "stt_hthi";
				tableColumn47.DataType = DbType.Int16;
				tableColumn47.MaxLength = 0;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = false;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				table.Columns.Add(tableColumn47);
				RecordBase<VTimkiembenhnhan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_timkiembenhnhan", table);
			}
		}

		// Token: 0x06005AFB RID: 23291 RVA: 0x0016FE90 File Offset: 0x0016E090
		public static Query CreateQuery()
		{
			return new Query(VTimkiembenhnhan.Schema);
		}

		// Token: 0x06005AFC RID: 23292 RVA: 0x0016FEAC File Offset: 0x0016E0AC
		public VTimkiembenhnhan()
		{
			VTimkiembenhnhan.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005AFD RID: 23293 RVA: 0x0016FECC File Offset: 0x0016E0CC
		public VTimkiembenhnhan(bool useDatabaseDefaults)
		{
			VTimkiembenhnhan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005AFE RID: 23294 RVA: 0x0016FF00 File Offset: 0x0016E100
		public VTimkiembenhnhan(object keyID)
		{
			VTimkiembenhnhan.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005AFF RID: 23295 RVA: 0x0016FF19 File Offset: 0x0016E119
		public VTimkiembenhnhan(string columnName, object columnValue)
		{
			VTimkiembenhnhan.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001FCD RID: 8141
		// (get) Token: 0x06005B00 RID: 23296 RVA: 0x0016FF34 File Offset: 0x0016E134
		// (set) Token: 0x06005B01 RID: 23297 RVA: 0x0016FF51 File Offset: 0x0016E151
		[Bindable(true)]
		[XmlAttribute("Expr1")]
		public long Expr1
		{
			get
			{
				return this.GetColumnValue<long>("Expr1");
			}
			set
			{
				base.SetColumnValue("Expr1", value);
			}
		}

		// Token: 0x17001FCE RID: 8142
		// (get) Token: 0x06005B02 RID: 23298 RVA: 0x0016FF68 File Offset: 0x0016E168
		// (set) Token: 0x06005B03 RID: 23299 RVA: 0x0016FF85 File Offset: 0x0016E185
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

		// Token: 0x17001FCF RID: 8143
		// (get) Token: 0x06005B04 RID: 23300 RVA: 0x0016FF98 File Offset: 0x0016E198
		// (set) Token: 0x06005B05 RID: 23301 RVA: 0x0016FFB5 File Offset: 0x0016E1B5
		[XmlAttribute("Expr2")]
		[Bindable(true)]
		public string Expr2
		{
			get
			{
				return this.GetColumnValue<string>("Expr2");
			}
			set
			{
				base.SetColumnValue("Expr2", value);
			}
		}

		// Token: 0x17001FD0 RID: 8144
		// (get) Token: 0x06005B06 RID: 23302 RVA: 0x0016FFC8 File Offset: 0x0016E1C8
		// (set) Token: 0x06005B07 RID: 23303 RVA: 0x0016FFE5 File Offset: 0x0016E1E5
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

		// Token: 0x17001FD1 RID: 8145
		// (get) Token: 0x06005B08 RID: 23304 RVA: 0x0016FFF8 File Offset: 0x0016E1F8
		// (set) Token: 0x06005B09 RID: 23305 RVA: 0x00170015 File Offset: 0x0016E215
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

		// Token: 0x17001FD2 RID: 8146
		// (get) Token: 0x06005B0A RID: 23306 RVA: 0x00170028 File Offset: 0x0016E228
		// (set) Token: 0x06005B0B RID: 23307 RVA: 0x00170045 File Offset: 0x0016E245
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

		// Token: 0x17001FD3 RID: 8147
		// (get) Token: 0x06005B0C RID: 23308 RVA: 0x0017005C File Offset: 0x0016E25C
		// (set) Token: 0x06005B0D RID: 23309 RVA: 0x00170079 File Offset: 0x0016E279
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

		// Token: 0x17001FD4 RID: 8148
		// (get) Token: 0x06005B0E RID: 23310 RVA: 0x00170090 File Offset: 0x0016E290
		// (set) Token: 0x06005B0F RID: 23311 RVA: 0x001700AD File Offset: 0x0016E2AD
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

		// Token: 0x17001FD5 RID: 8149
		// (get) Token: 0x06005B10 RID: 23312 RVA: 0x001700C4 File Offset: 0x0016E2C4
		// (set) Token: 0x06005B11 RID: 23313 RVA: 0x001700E1 File Offset: 0x0016E2E1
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

		// Token: 0x17001FD6 RID: 8150
		// (get) Token: 0x06005B12 RID: 23314 RVA: 0x001700F4 File Offset: 0x0016E2F4
		// (set) Token: 0x06005B13 RID: 23315 RVA: 0x00170111 File Offset: 0x0016E311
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

		// Token: 0x17001FD7 RID: 8151
		// (get) Token: 0x06005B14 RID: 23316 RVA: 0x00170124 File Offset: 0x0016E324
		// (set) Token: 0x06005B15 RID: 23317 RVA: 0x00170141 File Offset: 0x0016E341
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

		// Token: 0x17001FD8 RID: 8152
		// (get) Token: 0x06005B16 RID: 23318 RVA: 0x00170154 File Offset: 0x0016E354
		// (set) Token: 0x06005B17 RID: 23319 RVA: 0x00170171 File Offset: 0x0016E371
		[Bindable(true)]
		[XmlAttribute("Expr3")]
		public string Expr3
		{
			get
			{
				return this.GetColumnValue<string>("Expr3");
			}
			set
			{
				base.SetColumnValue("Expr3", value);
			}
		}

		// Token: 0x17001FD9 RID: 8153
		// (get) Token: 0x06005B18 RID: 23320 RVA: 0x00170184 File Offset: 0x0016E384
		// (set) Token: 0x06005B19 RID: 23321 RVA: 0x001701A1 File Offset: 0x0016E3A1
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

		// Token: 0x17001FDA RID: 8154
		// (get) Token: 0x06005B1A RID: 23322 RVA: 0x001701B8 File Offset: 0x0016E3B8
		// (set) Token: 0x06005B1B RID: 23323 RVA: 0x001701D5 File Offset: 0x0016E3D5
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

		// Token: 0x17001FDB RID: 8155
		// (get) Token: 0x06005B1C RID: 23324 RVA: 0x001701E8 File Offset: 0x0016E3E8
		// (set) Token: 0x06005B1D RID: 23325 RVA: 0x00170205 File Offset: 0x0016E405
		[Bindable(true)]
		[XmlAttribute("Expr4")]
		public string Expr4
		{
			get
			{
				return this.GetColumnValue<string>("Expr4");
			}
			set
			{
				base.SetColumnValue("Expr4", value);
			}
		}

		// Token: 0x17001FDC RID: 8156
		// (get) Token: 0x06005B1E RID: 23326 RVA: 0x00170218 File Offset: 0x0016E418
		// (set) Token: 0x06005B1F RID: 23327 RVA: 0x00170235 File Offset: 0x0016E435
		[XmlAttribute("Expr5")]
		[Bindable(true)]
		public string Expr5
		{
			get
			{
				return this.GetColumnValue<string>("Expr5");
			}
			set
			{
				base.SetColumnValue("Expr5", value);
			}
		}

		// Token: 0x17001FDD RID: 8157
		// (get) Token: 0x06005B20 RID: 23328 RVA: 0x00170248 File Offset: 0x0016E448
		// (set) Token: 0x06005B21 RID: 23329 RVA: 0x00170265 File Offset: 0x0016E465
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

		// Token: 0x17001FDE RID: 8158
		// (get) Token: 0x06005B22 RID: 23330 RVA: 0x00170278 File Offset: 0x0016E478
		// (set) Token: 0x06005B23 RID: 23331 RVA: 0x00170295 File Offset: 0x0016E495
		[Bindable(true)]
		[XmlAttribute("TonGiao")]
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

		// Token: 0x17001FDF RID: 8159
		// (get) Token: 0x06005B24 RID: 23332 RVA: 0x001702A8 File Offset: 0x0016E4A8
		// (set) Token: 0x06005B25 RID: 23333 RVA: 0x001702C5 File Offset: 0x0016E4C5
		[XmlAttribute("Expr6")]
		[Bindable(true)]
		public DateTime Expr6
		{
			get
			{
				return this.GetColumnValue<DateTime>("Expr6");
			}
			set
			{
				base.SetColumnValue("Expr6", value);
			}
		}

		// Token: 0x17001FE0 RID: 8160
		// (get) Token: 0x06005B26 RID: 23334 RVA: 0x001702DC File Offset: 0x0016E4DC
		// (set) Token: 0x06005B27 RID: 23335 RVA: 0x001702F9 File Offset: 0x0016E4F9
		[Bindable(true)]
		[XmlAttribute("Expr7")]
		public DateTime? Expr7
		{
			get
			{
				return this.GetColumnValue<DateTime?>("Expr7");
			}
			set
			{
				base.SetColumnValue("Expr7", value);
			}
		}

		// Token: 0x17001FE1 RID: 8161
		// (get) Token: 0x06005B28 RID: 23336 RVA: 0x00170310 File Offset: 0x0016E510
		// (set) Token: 0x06005B29 RID: 23337 RVA: 0x0017032D File Offset: 0x0016E52D
		[XmlAttribute("Expr8")]
		[Bindable(true)]
		public DateTime? Expr8
		{
			get
			{
				return this.GetColumnValue<DateTime?>("Expr8");
			}
			set
			{
				base.SetColumnValue("Expr8", value);
			}
		}

		// Token: 0x17001FE2 RID: 8162
		// (get) Token: 0x06005B2A RID: 23338 RVA: 0x00170344 File Offset: 0x0016E544
		// (set) Token: 0x06005B2B RID: 23339 RVA: 0x00170361 File Offset: 0x0016E561
		[XmlAttribute("Expr9")]
		[Bindable(true)]
		public string Expr9
		{
			get
			{
				return this.GetColumnValue<string>("Expr9");
			}
			set
			{
				base.SetColumnValue("Expr9", value);
			}
		}

		// Token: 0x17001FE3 RID: 8163
		// (get) Token: 0x06005B2C RID: 23340 RVA: 0x00170374 File Offset: 0x0016E574
		// (set) Token: 0x06005B2D RID: 23341 RVA: 0x00170391 File Offset: 0x0016E591
		[Bindable(true)]
		[XmlAttribute("Expr10")]
		public string Expr10
		{
			get
			{
				return this.GetColumnValue<string>("Expr10");
			}
			set
			{
				base.SetColumnValue("Expr10", value);
			}
		}

		// Token: 0x17001FE4 RID: 8164
		// (get) Token: 0x06005B2E RID: 23342 RVA: 0x001703A4 File Offset: 0x0016E5A4
		// (set) Token: 0x06005B2F RID: 23343 RVA: 0x001703C1 File Offset: 0x0016E5C1
		[Bindable(true)]
		[XmlAttribute("Expr11")]
		public string Expr11
		{
			get
			{
				return this.GetColumnValue<string>("Expr11");
			}
			set
			{
				base.SetColumnValue("Expr11", value);
			}
		}

		// Token: 0x17001FE5 RID: 8165
		// (get) Token: 0x06005B30 RID: 23344 RVA: 0x001703D4 File Offset: 0x0016E5D4
		// (set) Token: 0x06005B31 RID: 23345 RVA: 0x001703F1 File Offset: 0x0016E5F1
		[XmlAttribute("KieuBenhnhan")]
		[Bindable(true)]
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

		// Token: 0x17001FE6 RID: 8166
		// (get) Token: 0x06005B32 RID: 23346 RVA: 0x00170408 File Offset: 0x0016E608
		// (set) Token: 0x06005B33 RID: 23347 RVA: 0x00170425 File Offset: 0x0016E625
		[XmlAttribute("NguonGoc")]
		[Bindable(true)]
		public string NguonGoc
		{
			get
			{
				return this.GetColumnValue<string>("nguon_goc");
			}
			set
			{
				base.SetColumnValue("nguon_goc", value);
			}
		}

		// Token: 0x17001FE7 RID: 8167
		// (get) Token: 0x06005B34 RID: 23348 RVA: 0x00170438 File Offset: 0x0016E638
		// (set) Token: 0x06005B35 RID: 23349 RVA: 0x00170455 File Offset: 0x0016E655
		[XmlAttribute("MacDinh")]
		[Bindable(true)]
		public byte? MacDinh
		{
			get
			{
				return this.GetColumnValue<byte?>("mac_dinh");
			}
			set
			{
				base.SetColumnValue("mac_dinh", value);
			}
		}

		// Token: 0x17001FE8 RID: 8168
		// (get) Token: 0x06005B36 RID: 23350 RVA: 0x0017046C File Offset: 0x0016E66C
		// (set) Token: 0x06005B37 RID: 23351 RVA: 0x00170489 File Offset: 0x0016E689
		[Bindable(true)]
		[XmlAttribute("Expr12")]
		public string Expr12
		{
			get
			{
				return this.GetColumnValue<string>("Expr12");
			}
			set
			{
				base.SetColumnValue("Expr12", value);
			}
		}

		// Token: 0x17001FE9 RID: 8169
		// (get) Token: 0x06005B38 RID: 23352 RVA: 0x0017049C File Offset: 0x0016E69C
		// (set) Token: 0x06005B39 RID: 23353 RVA: 0x001704B9 File Offset: 0x0016E6B9
		[Bindable(true)]
		[XmlAttribute("Expr13")]
		public string Expr13
		{
			get
			{
				return this.GetColumnValue<string>("Expr13");
			}
			set
			{
				base.SetColumnValue("Expr13", value);
			}
		}

		// Token: 0x17001FEA RID: 8170
		// (get) Token: 0x06005B3A RID: 23354 RVA: 0x001704CC File Offset: 0x0016E6CC
		// (set) Token: 0x06005B3B RID: 23355 RVA: 0x001704E9 File Offset: 0x0016E6E9
		[XmlAttribute("Expr14")]
		[Bindable(true)]
		public string Expr14
		{
			get
			{
				return this.GetColumnValue<string>("Expr14");
			}
			set
			{
				base.SetColumnValue("Expr14", value);
			}
		}

		// Token: 0x17001FEB RID: 8171
		// (get) Token: 0x06005B3C RID: 23356 RVA: 0x001704FC File Offset: 0x0016E6FC
		// (set) Token: 0x06005B3D RID: 23357 RVA: 0x00170519 File Offset: 0x0016E719
		[XmlAttribute("Expr15")]
		[Bindable(true)]
		public string Expr15
		{
			get
			{
				return this.GetColumnValue<string>("Expr15");
			}
			set
			{
				base.SetColumnValue("Expr15", value);
			}
		}

		// Token: 0x17001FEC RID: 8172
		// (get) Token: 0x06005B3E RID: 23358 RVA: 0x0017052C File Offset: 0x0016E72C
		// (set) Token: 0x06005B3F RID: 23359 RVA: 0x00170549 File Offset: 0x0016E749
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

		// Token: 0x17001FED RID: 8173
		// (get) Token: 0x06005B40 RID: 23360 RVA: 0x0017055C File Offset: 0x0016E75C
		// (set) Token: 0x06005B41 RID: 23361 RVA: 0x00170579 File Offset: 0x0016E779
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

		// Token: 0x17001FEE RID: 8174
		// (get) Token: 0x06005B42 RID: 23362 RVA: 0x0017058C File Offset: 0x0016E78C
		// (set) Token: 0x06005B43 RID: 23363 RVA: 0x001705A9 File Offset: 0x0016E7A9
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

		// Token: 0x17001FEF RID: 8175
		// (get) Token: 0x06005B44 RID: 23364 RVA: 0x001705BC File Offset: 0x0016E7BC
		// (set) Token: 0x06005B45 RID: 23365 RVA: 0x001705D9 File Offset: 0x0016E7D9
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

		// Token: 0x17001FF0 RID: 8176
		// (get) Token: 0x06005B46 RID: 23366 RVA: 0x001705EC File Offset: 0x0016E7EC
		// (set) Token: 0x06005B47 RID: 23367 RVA: 0x00170609 File Offset: 0x0016E809
		[Bindable(true)]
		[XmlAttribute("SoTiemchungQg")]
		public string SoTiemchungQg
		{
			get
			{
				return this.GetColumnValue<string>("so_tiemchung_QG");
			}
			set
			{
				base.SetColumnValue("so_tiemchung_QG", value);
			}
		}

		// Token: 0x17001FF1 RID: 8177
		// (get) Token: 0x06005B48 RID: 23368 RVA: 0x0017061C File Offset: 0x0016E81C
		// (set) Token: 0x06005B49 RID: 23369 RVA: 0x00170639 File Offset: 0x0016E839
		[XmlAttribute("Expr16")]
		[Bindable(true)]
		public string Expr16
		{
			get
			{
				return this.GetColumnValue<string>("Expr16");
			}
			set
			{
				base.SetColumnValue("Expr16", value);
			}
		}

		// Token: 0x17001FF2 RID: 8178
		// (get) Token: 0x06005B4A RID: 23370 RVA: 0x0017064C File Offset: 0x0016E84C
		// (set) Token: 0x06005B4B RID: 23371 RVA: 0x00170669 File Offset: 0x0016E869
		[Bindable(true)]
		[XmlAttribute("ChucVu")]
		public string ChucVu
		{
			get
			{
				return this.GetColumnValue<string>("chuc_vu");
			}
			set
			{
				base.SetColumnValue("chuc_vu", value);
			}
		}

		// Token: 0x17001FF3 RID: 8179
		// (get) Token: 0x06005B4C RID: 23372 RVA: 0x0017067C File Offset: 0x0016E87C
		// (set) Token: 0x06005B4D RID: 23373 RVA: 0x00170699 File Offset: 0x0016E899
		[XmlAttribute("MaBenhnhan")]
		[Bindable(true)]
		public string MaBenhnhan
		{
			get
			{
				return this.GetColumnValue<string>("ma_benhnhan");
			}
			set
			{
				base.SetColumnValue("ma_benhnhan", value);
			}
		}

		// Token: 0x17001FF4 RID: 8180
		// (get) Token: 0x06005B4E RID: 23374 RVA: 0x001706AC File Offset: 0x0016E8AC
		// (set) Token: 0x06005B4F RID: 23375 RVA: 0x001706C9 File Offset: 0x0016E8C9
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

		// Token: 0x17001FF5 RID: 8181
		// (get) Token: 0x06005B50 RID: 23376 RVA: 0x001706DC File Offset: 0x0016E8DC
		// (set) Token: 0x06005B51 RID: 23377 RVA: 0x001706F9 File Offset: 0x0016E8F9
		[XmlAttribute("Expr17")]
		[Bindable(true)]
		public string Expr17
		{
			get
			{
				return this.GetColumnValue<string>("Expr17");
			}
			set
			{
				base.SetColumnValue("Expr17", value);
			}
		}

		// Token: 0x17001FF6 RID: 8182
		// (get) Token: 0x06005B52 RID: 23378 RVA: 0x0017070C File Offset: 0x0016E90C
		// (set) Token: 0x06005B53 RID: 23379 RVA: 0x00170729 File Offset: 0x0016E929
		[Bindable(true)]
		[XmlAttribute("Expr18")]
		public DateTime Expr18
		{
			get
			{
				return this.GetColumnValue<DateTime>("Expr18");
			}
			set
			{
				base.SetColumnValue("Expr18", value);
			}
		}

		// Token: 0x17001FF7 RID: 8183
		// (get) Token: 0x06005B54 RID: 23380 RVA: 0x00170740 File Offset: 0x0016E940
		// (set) Token: 0x06005B55 RID: 23381 RVA: 0x0017075D File Offset: 0x0016E95D
		[XmlAttribute("Expr19")]
		[Bindable(true)]
		public string Expr19
		{
			get
			{
				return this.GetColumnValue<string>("Expr19");
			}
			set
			{
				base.SetColumnValue("Expr19", value);
			}
		}

		// Token: 0x17001FF8 RID: 8184
		// (get) Token: 0x06005B56 RID: 23382 RVA: 0x00170770 File Offset: 0x0016E970
		// (set) Token: 0x06005B57 RID: 23383 RVA: 0x0017078D File Offset: 0x0016E98D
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

		// Token: 0x17001FF9 RID: 8185
		// (get) Token: 0x06005B58 RID: 23384 RVA: 0x001707A4 File Offset: 0x0016E9A4
		// (set) Token: 0x06005B59 RID: 23385 RVA: 0x001707C1 File Offset: 0x0016E9C1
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

		// Token: 0x17001FFA RID: 8186
		// (get) Token: 0x06005B5A RID: 23386 RVA: 0x001707D8 File Offset: 0x0016E9D8
		// (set) Token: 0x06005B5B RID: 23387 RVA: 0x001707F5 File Offset: 0x0016E9F5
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

		// Token: 0x17001FFB RID: 8187
		// (get) Token: 0x06005B5C RID: 23388 RVA: 0x00170808 File Offset: 0x0016EA08
		// (set) Token: 0x06005B5D RID: 23389 RVA: 0x00170825 File Offset: 0x0016EA25
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short SttHthi
		{
			get
			{
				return this.GetColumnValue<short>("stt_hthi");
			}
			set
			{
				base.SetColumnValue("stt_hthi", value);
			}
		}

		// Token: 0x06005B5E RID: 23390 RVA: 0x0017083C File Offset: 0x0016EA3C
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06005B5F RID: 23391 RVA: 0x00170858 File Offset: 0x0016EA58
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002D7 RID: 727
		public struct Columns
		{
			// Token: 0x040012D3 RID: 4819
			public static string Expr1 = "Expr1";

			// Token: 0x040012D4 RID: 4820
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x040012D5 RID: 4821
			public static string Expr2 = "Expr2";

			// Token: 0x040012D6 RID: 4822
			public static string MaTinhThanhpho = "ma_tinh_thanhpho";

			// Token: 0x040012D7 RID: 4823
			public static string MaQuanhuyen = "ma_quanhuyen";

			// Token: 0x040012D8 RID: 4824
			public static string NgaySinh = "ngay_sinh";

			// Token: 0x040012D9 RID: 4825
			public static string NamSinh = "nam_sinh";

			// Token: 0x040012DA RID: 4826
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x040012DB RID: 4827
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x040012DC RID: 4828
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x040012DD RID: 4829
			public static string CoQuan = "co_quan";

			// Token: 0x040012DE RID: 4830
			public static string Expr3 = "Expr3";

			// Token: 0x040012DF RID: 4831
			public static string MaQuocgia = "ma_quocgia";

			// Token: 0x040012E0 RID: 4832
			public static string DienThoai = "dien_thoai";

			// Token: 0x040012E1 RID: 4833
			public static string Expr4 = "Expr4";

			// Token: 0x040012E2 RID: 4834
			public static string Expr5 = "Expr5";

			// Token: 0x040012E3 RID: 4835
			public static string DanToc = "dan_toc";

			// Token: 0x040012E4 RID: 4836
			public static string TonGiao = "ton_giao";

			// Token: 0x040012E5 RID: 4837
			public static string Expr6 = "Expr6";

			// Token: 0x040012E6 RID: 4838
			public static string Expr7 = "Expr7";

			// Token: 0x040012E7 RID: 4839
			public static string Expr8 = "Expr8";

			// Token: 0x040012E8 RID: 4840
			public static string Expr9 = "Expr9";

			// Token: 0x040012E9 RID: 4841
			public static string Expr10 = "Expr10";

			// Token: 0x040012EA RID: 4842
			public static string Expr11 = "Expr11";

			// Token: 0x040012EB RID: 4843
			public static string KieuBenhnhan = "kieu_benhnhan";

			// Token: 0x040012EC RID: 4844
			public static string NguonGoc = "nguon_goc";

			// Token: 0x040012ED RID: 4845
			public static string MacDinh = "mac_dinh";

			// Token: 0x040012EE RID: 4846
			public static string Expr12 = "Expr12";

			// Token: 0x040012EF RID: 4847
			public static string Expr13 = "Expr13";

			// Token: 0x040012F0 RID: 4848
			public static string Expr14 = "Expr14";

			// Token: 0x040012F1 RID: 4849
			public static string Expr15 = "Expr15";

			// Token: 0x040012F2 RID: 4850
			public static string DiachiLienhe = "diachi_lienhe";

			// Token: 0x040012F3 RID: 4851
			public static string DienthoaiLienhe = "dienthoai_lienhe";

			// Token: 0x040012F4 RID: 4852
			public static string Fax = "fax";

			// Token: 0x040012F5 RID: 4853
			public static string NguoiLienhe = "nguoi_lienhe";

			// Token: 0x040012F6 RID: 4854
			public static string SoTiemchungQg = "so_tiemchung_QG";

			// Token: 0x040012F7 RID: 4855
			public static string Expr16 = "Expr16";

			// Token: 0x040012F8 RID: 4856
			public static string ChucVu = "chuc_vu";

			// Token: 0x040012F9 RID: 4857
			public static string MaBenhnhan = "ma_benhnhan";

			// Token: 0x040012FA RID: 4858
			public static string SoLo = "so_lo";

			// Token: 0x040012FB RID: 4859
			public static string Expr17 = "Expr17";

			// Token: 0x040012FC RID: 4860
			public static string Expr18 = "Expr18";

			// Token: 0x040012FD RID: 4861
			public static string Expr19 = "Expr19";

			// Token: 0x040012FE RID: 4862
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040012FF RID: 4863
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04001300 RID: 4864
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04001301 RID: 4865
			public static string SttHthi = "stt_hthi";
		}
	}
}
