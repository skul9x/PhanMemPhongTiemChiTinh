using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002A6 RID: 678
	[Serializable]
	public class VDmucDichvucl : ReadOnlyRecord<VDmucDichvucl>, IReadOnlyRecord
	{
		// Token: 0x06005306 RID: 21254 RVA: 0x0014959C File Offset: 0x0014779C
		protected static void SetSQLProps()
		{
			VDmucDichvucl.GetTableSchema();
		}

		// Token: 0x17001C23 RID: 7203
		// (get) Token: 0x06005307 RID: 21255 RVA: 0x001495A8 File Offset: 0x001477A8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VDmucDichvucl>.BaseSchema == null)
				{
					VDmucDichvucl.SetSQLProps();
				}
				return RecordBase<VDmucDichvucl>.BaseSchema;
			}
		}

		// Token: 0x06005308 RID: 21256 RVA: 0x001495D8 File Offset: 0x001477D8
		private static void GetTableSchema()
		{
			if (!RecordBase<VDmucDichvucl>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_dmuc_dichvucls", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_dichvu";
				tableColumn.DataType = DbType.Int16;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_loaidichvu";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_dichvu";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_dichvu";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "don_gia";
				tableColumn5.DataType = DbType.Decimal;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "trang_thai";
				tableColumn6.DataType = DbType.Byte;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "dichvu_ktc";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "stt_hthi";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "hienthi_chitiet";
				tableColumn9.DataType = DbType.Byte;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "id_khoa_thuchien";
				tableColumn10.DataType = DbType.Int16;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "id_phong_thuchien";
				tableColumn11.DataType = DbType.Int16;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "chi_dan";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 255;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "nhom_baocao";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 20;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nhom_in_cls";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 20;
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
				tableColumn16.ColumnName = "nguoi_tao";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ngay_tao";
				tableColumn17.DataType = DbType.DateTime;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "nguoi_sua";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 50;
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
				tableColumn20.ColumnName = "id_vungkhaosat";
				tableColumn20.DataType = DbType.Int32;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "thetich_toithieu";
				tableColumn21.DataType = DbType.Int32;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "tinhthetich_theochitieu";
				tableColumn22.DataType = DbType.Byte;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ma_donvichitieu";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 20;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "co_sosanh";
				tableColumn24.DataType = DbType.Byte;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ma_quychuan_sosanh";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 20;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "songay_traketqua";
				tableColumn26.DataType = DbType.Byte;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ma_bhyt";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 20;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "ten_bhyt";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 100;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "nhom_inphoiBHYT";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 20;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "la_dvu_kiemnghiem";
				tableColumn30.DataType = DbType.Byte;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "CHON";
				tableColumn31.DataType = DbType.Int32;
				tableColumn31.MaxLength = 0;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = false;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "ma_loaidichvu";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 50;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "NHOM_CLS";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 255;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ten_nhombaocao_dichvu";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 255;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = false;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "ten_vungkhaosat";
				tableColumn35.DataType = DbType.AnsiString;
				tableColumn35.MaxLength = 1;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = false;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "ten_nhominphieucls";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 255;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = false;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "ten_donvichitieu";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 255;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = false;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "ten_quychuan_sosanh";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 255;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = false;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "stt_hthi_nhominphieucls";
				tableColumn39.DataType = DbType.Int32;
				tableColumn39.MaxLength = 0;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = false;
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
				tableColumn41.ColumnName = "mota_them_loaidvu";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 255;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "stt_hthi_loaidvu";
				tableColumn42.DataType = DbType.Int32;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ten_khoa_thuchien";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 100;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "ma_khoa_thuchien";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 20;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "ten_phong_thuchien";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 100;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "ma_phong_thuchien";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 20;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				table.Columns.Add(tableColumn46);
				RecordBase<VDmucDichvucl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_dichvucls", table);
			}
		}

		// Token: 0x06005309 RID: 21257 RVA: 0x0014A820 File Offset: 0x00148A20
		public static Query CreateQuery()
		{
			return new Query(VDmucDichvucl.Schema);
		}

		// Token: 0x0600530A RID: 21258 RVA: 0x0014A83C File Offset: 0x00148A3C
		public VDmucDichvucl()
		{
			VDmucDichvucl.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600530B RID: 21259 RVA: 0x0014A85C File Offset: 0x00148A5C
		public VDmucDichvucl(bool useDatabaseDefaults)
		{
			VDmucDichvucl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600530C RID: 21260 RVA: 0x0014A890 File Offset: 0x00148A90
		public VDmucDichvucl(object keyID)
		{
			VDmucDichvucl.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600530D RID: 21261 RVA: 0x0014A8A9 File Offset: 0x00148AA9
		public VDmucDichvucl(string columnName, object columnValue)
		{
			VDmucDichvucl.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001C24 RID: 7204
		// (get) Token: 0x0600530E RID: 21262 RVA: 0x0014A8C4 File Offset: 0x00148AC4
		// (set) Token: 0x0600530F RID: 21263 RVA: 0x0014A8E1 File Offset: 0x00148AE1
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

		// Token: 0x17001C25 RID: 7205
		// (get) Token: 0x06005310 RID: 21264 RVA: 0x0014A8F8 File Offset: 0x00148AF8
		// (set) Token: 0x06005311 RID: 21265 RVA: 0x0014A915 File Offset: 0x00148B15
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

		// Token: 0x17001C26 RID: 7206
		// (get) Token: 0x06005312 RID: 21266 RVA: 0x0014A928 File Offset: 0x00148B28
		// (set) Token: 0x06005313 RID: 21267 RVA: 0x0014A945 File Offset: 0x00148B45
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

		// Token: 0x17001C27 RID: 7207
		// (get) Token: 0x06005314 RID: 21268 RVA: 0x0014A958 File Offset: 0x00148B58
		// (set) Token: 0x06005315 RID: 21269 RVA: 0x0014A975 File Offset: 0x00148B75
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

		// Token: 0x17001C28 RID: 7208
		// (get) Token: 0x06005316 RID: 21270 RVA: 0x0014A988 File Offset: 0x00148B88
		// (set) Token: 0x06005317 RID: 21271 RVA: 0x0014A9A5 File Offset: 0x00148BA5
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

		// Token: 0x17001C29 RID: 7209
		// (get) Token: 0x06005318 RID: 21272 RVA: 0x0014A9BC File Offset: 0x00148BBC
		// (set) Token: 0x06005319 RID: 21273 RVA: 0x0014A9D9 File Offset: 0x00148BD9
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

		// Token: 0x17001C2A RID: 7210
		// (get) Token: 0x0600531A RID: 21274 RVA: 0x0014A9F0 File Offset: 0x00148BF0
		// (set) Token: 0x0600531B RID: 21275 RVA: 0x0014AA0D File Offset: 0x00148C0D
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

		// Token: 0x17001C2B RID: 7211
		// (get) Token: 0x0600531C RID: 21276 RVA: 0x0014AA24 File Offset: 0x00148C24
		// (set) Token: 0x0600531D RID: 21277 RVA: 0x0014AA41 File Offset: 0x00148C41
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

		// Token: 0x17001C2C RID: 7212
		// (get) Token: 0x0600531E RID: 21278 RVA: 0x0014AA58 File Offset: 0x00148C58
		// (set) Token: 0x0600531F RID: 21279 RVA: 0x0014AA75 File Offset: 0x00148C75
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

		// Token: 0x17001C2D RID: 7213
		// (get) Token: 0x06005320 RID: 21280 RVA: 0x0014AA8C File Offset: 0x00148C8C
		// (set) Token: 0x06005321 RID: 21281 RVA: 0x0014AAA9 File Offset: 0x00148CA9
		[Bindable(true)]
		[XmlAttribute("IdKhoaThuchien")]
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

		// Token: 0x17001C2E RID: 7214
		// (get) Token: 0x06005322 RID: 21282 RVA: 0x0014AAC0 File Offset: 0x00148CC0
		// (set) Token: 0x06005323 RID: 21283 RVA: 0x0014AADD File Offset: 0x00148CDD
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

		// Token: 0x17001C2F RID: 7215
		// (get) Token: 0x06005324 RID: 21284 RVA: 0x0014AAF4 File Offset: 0x00148CF4
		// (set) Token: 0x06005325 RID: 21285 RVA: 0x0014AB11 File Offset: 0x00148D11
		[Bindable(true)]
		[XmlAttribute("ChiDan")]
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

		// Token: 0x17001C30 RID: 7216
		// (get) Token: 0x06005326 RID: 21286 RVA: 0x0014AB24 File Offset: 0x00148D24
		// (set) Token: 0x06005327 RID: 21287 RVA: 0x0014AB41 File Offset: 0x00148D41
		[XmlAttribute("NhomBaocao")]
		[Bindable(true)]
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

		// Token: 0x17001C31 RID: 7217
		// (get) Token: 0x06005328 RID: 21288 RVA: 0x0014AB54 File Offset: 0x00148D54
		// (set) Token: 0x06005329 RID: 21289 RVA: 0x0014AB71 File Offset: 0x00148D71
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

		// Token: 0x17001C32 RID: 7218
		// (get) Token: 0x0600532A RID: 21290 RVA: 0x0014AB84 File Offset: 0x00148D84
		// (set) Token: 0x0600532B RID: 21291 RVA: 0x0014ABA1 File Offset: 0x00148DA1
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

		// Token: 0x17001C33 RID: 7219
		// (get) Token: 0x0600532C RID: 21292 RVA: 0x0014ABB4 File Offset: 0x00148DB4
		// (set) Token: 0x0600532D RID: 21293 RVA: 0x0014ABD1 File Offset: 0x00148DD1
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

		// Token: 0x17001C34 RID: 7220
		// (get) Token: 0x0600532E RID: 21294 RVA: 0x0014ABE4 File Offset: 0x00148DE4
		// (set) Token: 0x0600532F RID: 21295 RVA: 0x0014AC01 File Offset: 0x00148E01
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

		// Token: 0x17001C35 RID: 7221
		// (get) Token: 0x06005330 RID: 21296 RVA: 0x0014AC18 File Offset: 0x00148E18
		// (set) Token: 0x06005331 RID: 21297 RVA: 0x0014AC35 File Offset: 0x00148E35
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

		// Token: 0x17001C36 RID: 7222
		// (get) Token: 0x06005332 RID: 21298 RVA: 0x0014AC48 File Offset: 0x00148E48
		// (set) Token: 0x06005333 RID: 21299 RVA: 0x0014AC65 File Offset: 0x00148E65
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

		// Token: 0x17001C37 RID: 7223
		// (get) Token: 0x06005334 RID: 21300 RVA: 0x0014AC7C File Offset: 0x00148E7C
		// (set) Token: 0x06005335 RID: 21301 RVA: 0x0014AC99 File Offset: 0x00148E99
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

		// Token: 0x17001C38 RID: 7224
		// (get) Token: 0x06005336 RID: 21302 RVA: 0x0014ACB0 File Offset: 0x00148EB0
		// (set) Token: 0x06005337 RID: 21303 RVA: 0x0014ACCD File Offset: 0x00148ECD
		[Bindable(true)]
		[XmlAttribute("ThetichToithieu")]
		public int? ThetichToithieu
		{
			get
			{
				return this.GetColumnValue<int?>("thetich_toithieu");
			}
			set
			{
				base.SetColumnValue("thetich_toithieu", value);
			}
		}

		// Token: 0x17001C39 RID: 7225
		// (get) Token: 0x06005338 RID: 21304 RVA: 0x0014ACE4 File Offset: 0x00148EE4
		// (set) Token: 0x06005339 RID: 21305 RVA: 0x0014AD01 File Offset: 0x00148F01
		[XmlAttribute("TinhthetichTheochitieu")]
		[Bindable(true)]
		public byte? TinhthetichTheochitieu
		{
			get
			{
				return this.GetColumnValue<byte?>("tinhthetich_theochitieu");
			}
			set
			{
				base.SetColumnValue("tinhthetich_theochitieu", value);
			}
		}

		// Token: 0x17001C3A RID: 7226
		// (get) Token: 0x0600533A RID: 21306 RVA: 0x0014AD18 File Offset: 0x00148F18
		// (set) Token: 0x0600533B RID: 21307 RVA: 0x0014AD35 File Offset: 0x00148F35
		[Bindable(true)]
		[XmlAttribute("MaDonvichitieu")]
		public string MaDonvichitieu
		{
			get
			{
				return this.GetColumnValue<string>("ma_donvichitieu");
			}
			set
			{
				base.SetColumnValue("ma_donvichitieu", value);
			}
		}

		// Token: 0x17001C3B RID: 7227
		// (get) Token: 0x0600533C RID: 21308 RVA: 0x0014AD48 File Offset: 0x00148F48
		// (set) Token: 0x0600533D RID: 21309 RVA: 0x0014AD65 File Offset: 0x00148F65
		[XmlAttribute("CoSosanh")]
		[Bindable(true)]
		public byte? CoSosanh
		{
			get
			{
				return this.GetColumnValue<byte?>("co_sosanh");
			}
			set
			{
				base.SetColumnValue("co_sosanh", value);
			}
		}

		// Token: 0x17001C3C RID: 7228
		// (get) Token: 0x0600533E RID: 21310 RVA: 0x0014AD7C File Offset: 0x00148F7C
		// (set) Token: 0x0600533F RID: 21311 RVA: 0x0014AD99 File Offset: 0x00148F99
		[Bindable(true)]
		[XmlAttribute("MaQuychuanSosanh")]
		public string MaQuychuanSosanh
		{
			get
			{
				return this.GetColumnValue<string>("ma_quychuan_sosanh");
			}
			set
			{
				base.SetColumnValue("ma_quychuan_sosanh", value);
			}
		}

		// Token: 0x17001C3D RID: 7229
		// (get) Token: 0x06005340 RID: 21312 RVA: 0x0014ADAC File Offset: 0x00148FAC
		// (set) Token: 0x06005341 RID: 21313 RVA: 0x0014ADC9 File Offset: 0x00148FC9
		[XmlAttribute("SongayTraketqua")]
		[Bindable(true)]
		public byte? SongayTraketqua
		{
			get
			{
				return this.GetColumnValue<byte?>("songay_traketqua");
			}
			set
			{
				base.SetColumnValue("songay_traketqua", value);
			}
		}

		// Token: 0x17001C3E RID: 7230
		// (get) Token: 0x06005342 RID: 21314 RVA: 0x0014ADE0 File Offset: 0x00148FE0
		// (set) Token: 0x06005343 RID: 21315 RVA: 0x0014ADFD File Offset: 0x00148FFD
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

		// Token: 0x17001C3F RID: 7231
		// (get) Token: 0x06005344 RID: 21316 RVA: 0x0014AE10 File Offset: 0x00149010
		// (set) Token: 0x06005345 RID: 21317 RVA: 0x0014AE2D File Offset: 0x0014902D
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

		// Token: 0x17001C40 RID: 7232
		// (get) Token: 0x06005346 RID: 21318 RVA: 0x0014AE40 File Offset: 0x00149040
		// (set) Token: 0x06005347 RID: 21319 RVA: 0x0014AE5D File Offset: 0x0014905D
		[Bindable(true)]
		[XmlAttribute("NhomInphoiBHYT")]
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

		// Token: 0x17001C41 RID: 7233
		// (get) Token: 0x06005348 RID: 21320 RVA: 0x0014AE70 File Offset: 0x00149070
		// (set) Token: 0x06005349 RID: 21321 RVA: 0x0014AE8D File Offset: 0x0014908D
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

		// Token: 0x17001C42 RID: 7234
		// (get) Token: 0x0600534A RID: 21322 RVA: 0x0014AEA4 File Offset: 0x001490A4
		// (set) Token: 0x0600534B RID: 21323 RVA: 0x0014AEC1 File Offset: 0x001490C1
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

		// Token: 0x17001C43 RID: 7235
		// (get) Token: 0x0600534C RID: 21324 RVA: 0x0014AED8 File Offset: 0x001490D8
		// (set) Token: 0x0600534D RID: 21325 RVA: 0x0014AEF5 File Offset: 0x001490F5
		[XmlAttribute("MaLoaidichvu")]
		[Bindable(true)]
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

		// Token: 0x17001C44 RID: 7236
		// (get) Token: 0x0600534E RID: 21326 RVA: 0x0014AF08 File Offset: 0x00149108
		// (set) Token: 0x0600534F RID: 21327 RVA: 0x0014AF25 File Offset: 0x00149125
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

		// Token: 0x17001C45 RID: 7237
		// (get) Token: 0x06005350 RID: 21328 RVA: 0x0014AF38 File Offset: 0x00149138
		// (set) Token: 0x06005351 RID: 21329 RVA: 0x0014AF55 File Offset: 0x00149155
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

		// Token: 0x17001C46 RID: 7238
		// (get) Token: 0x06005352 RID: 21330 RVA: 0x0014AF68 File Offset: 0x00149168
		// (set) Token: 0x06005353 RID: 21331 RVA: 0x0014AF85 File Offset: 0x00149185
		[Bindable(true)]
		[XmlAttribute("TenVungkhaosat")]
		public string TenVungkhaosat
		{
			get
			{
				return this.GetColumnValue<string>("ten_vungkhaosat");
			}
			set
			{
				base.SetColumnValue("ten_vungkhaosat", value);
			}
		}

		// Token: 0x17001C47 RID: 7239
		// (get) Token: 0x06005354 RID: 21332 RVA: 0x0014AF98 File Offset: 0x00149198
		// (set) Token: 0x06005355 RID: 21333 RVA: 0x0014AFB5 File Offset: 0x001491B5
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

		// Token: 0x17001C48 RID: 7240
		// (get) Token: 0x06005356 RID: 21334 RVA: 0x0014AFC8 File Offset: 0x001491C8
		// (set) Token: 0x06005357 RID: 21335 RVA: 0x0014AFE5 File Offset: 0x001491E5
		[Bindable(true)]
		[XmlAttribute("TenDonvichitieu")]
		public string TenDonvichitieu
		{
			get
			{
				return this.GetColumnValue<string>("ten_donvichitieu");
			}
			set
			{
				base.SetColumnValue("ten_donvichitieu", value);
			}
		}

		// Token: 0x17001C49 RID: 7241
		// (get) Token: 0x06005358 RID: 21336 RVA: 0x0014AFF8 File Offset: 0x001491F8
		// (set) Token: 0x06005359 RID: 21337 RVA: 0x0014B015 File Offset: 0x00149215
		[XmlAttribute("TenQuychuanSosanh")]
		[Bindable(true)]
		public string TenQuychuanSosanh
		{
			get
			{
				return this.GetColumnValue<string>("ten_quychuan_sosanh");
			}
			set
			{
				base.SetColumnValue("ten_quychuan_sosanh", value);
			}
		}

		// Token: 0x17001C4A RID: 7242
		// (get) Token: 0x0600535A RID: 21338 RVA: 0x0014B028 File Offset: 0x00149228
		// (set) Token: 0x0600535B RID: 21339 RVA: 0x0014B045 File Offset: 0x00149245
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

		// Token: 0x17001C4B RID: 7243
		// (get) Token: 0x0600535C RID: 21340 RVA: 0x0014B05C File Offset: 0x0014925C
		// (set) Token: 0x0600535D RID: 21341 RVA: 0x0014B079 File Offset: 0x00149279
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

		// Token: 0x17001C4C RID: 7244
		// (get) Token: 0x0600535E RID: 21342 RVA: 0x0014B08C File Offset: 0x0014928C
		// (set) Token: 0x0600535F RID: 21343 RVA: 0x0014B0A9 File Offset: 0x001492A9
		[Bindable(true)]
		[XmlAttribute("MotaThemLoaidvu")]
		public string MotaThemLoaidvu
		{
			get
			{
				return this.GetColumnValue<string>("mota_them_loaidvu");
			}
			set
			{
				base.SetColumnValue("mota_them_loaidvu", value);
			}
		}

		// Token: 0x17001C4D RID: 7245
		// (get) Token: 0x06005360 RID: 21344 RVA: 0x0014B0BC File Offset: 0x001492BC
		// (set) Token: 0x06005361 RID: 21345 RVA: 0x0014B0D9 File Offset: 0x001492D9
		[XmlAttribute("SttHthiLoaidvu")]
		[Bindable(true)]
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

		// Token: 0x17001C4E RID: 7246
		// (get) Token: 0x06005362 RID: 21346 RVA: 0x0014B0F0 File Offset: 0x001492F0
		// (set) Token: 0x06005363 RID: 21347 RVA: 0x0014B10D File Offset: 0x0014930D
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

		// Token: 0x17001C4F RID: 7247
		// (get) Token: 0x06005364 RID: 21348 RVA: 0x0014B120 File Offset: 0x00149320
		// (set) Token: 0x06005365 RID: 21349 RVA: 0x0014B13D File Offset: 0x0014933D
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

		// Token: 0x17001C50 RID: 7248
		// (get) Token: 0x06005366 RID: 21350 RVA: 0x0014B150 File Offset: 0x00149350
		// (set) Token: 0x06005367 RID: 21351 RVA: 0x0014B16D File Offset: 0x0014936D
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

		// Token: 0x17001C51 RID: 7249
		// (get) Token: 0x06005368 RID: 21352 RVA: 0x0014B180 File Offset: 0x00149380
		// (set) Token: 0x06005369 RID: 21353 RVA: 0x0014B19D File Offset: 0x0014939D
		[XmlAttribute("MaPhongThuchien")]
		[Bindable(true)]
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

		// Token: 0x0600536A RID: 21354 RVA: 0x0014B1B0 File Offset: 0x001493B0
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x0600536B RID: 21355 RVA: 0x0014B1CC File Offset: 0x001493CC
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002A7 RID: 679
		public struct Columns
		{
			// Token: 0x04000F3A RID: 3898
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000F3B RID: 3899
			public static string IdLoaidichvu = "id_loaidichvu";

			// Token: 0x04000F3C RID: 3900
			public static string MaDichvu = "ma_dichvu";

			// Token: 0x04000F3D RID: 3901
			public static string TenDichvu = "ten_dichvu";

			// Token: 0x04000F3E RID: 3902
			public static string DonGia = "don_gia";

			// Token: 0x04000F3F RID: 3903
			public static string TrangThai = "trang_thai";

			// Token: 0x04000F40 RID: 3904
			public static string DichvuKtc = "dichvu_ktc";

			// Token: 0x04000F41 RID: 3905
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000F42 RID: 3906
			public static string HienthiChitiet = "hienthi_chitiet";

			// Token: 0x04000F43 RID: 3907
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x04000F44 RID: 3908
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x04000F45 RID: 3909
			public static string ChiDan = "chi_dan";

			// Token: 0x04000F46 RID: 3910
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x04000F47 RID: 3911
			public static string NhomInCls = "nhom_in_cls";

			// Token: 0x04000F48 RID: 3912
			public static string MotaThem = "mota_them";

			// Token: 0x04000F49 RID: 3913
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000F4A RID: 3914
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000F4B RID: 3915
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000F4C RID: 3916
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000F4D RID: 3917
			public static string IdVungkhaosat = "id_vungkhaosat";

			// Token: 0x04000F4E RID: 3918
			public static string ThetichToithieu = "thetich_toithieu";

			// Token: 0x04000F4F RID: 3919
			public static string TinhthetichTheochitieu = "tinhthetich_theochitieu";

			// Token: 0x04000F50 RID: 3920
			public static string MaDonvichitieu = "ma_donvichitieu";

			// Token: 0x04000F51 RID: 3921
			public static string CoSosanh = "co_sosanh";

			// Token: 0x04000F52 RID: 3922
			public static string MaQuychuanSosanh = "ma_quychuan_sosanh";

			// Token: 0x04000F53 RID: 3923
			public static string SongayTraketqua = "songay_traketqua";

			// Token: 0x04000F54 RID: 3924
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x04000F55 RID: 3925
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04000F56 RID: 3926
			public static string NhomInphoiBHYT = "nhom_inphoiBHYT";

			// Token: 0x04000F57 RID: 3927
			public static string LaDvuKiemnghiem = "la_dvu_kiemnghiem";

			// Token: 0x04000F58 RID: 3928
			public static string Chon = "CHON";

			// Token: 0x04000F59 RID: 3929
			public static string MaLoaidichvu = "ma_loaidichvu";

			// Token: 0x04000F5A RID: 3930
			public static string NhomCls = "NHOM_CLS";

			// Token: 0x04000F5B RID: 3931
			public static string TenNhombaocaoDichvu = "ten_nhombaocao_dichvu";

			// Token: 0x04000F5C RID: 3932
			public static string TenVungkhaosat = "ten_vungkhaosat";

			// Token: 0x04000F5D RID: 3933
			public static string TenNhominphieucls = "ten_nhominphieucls";

			// Token: 0x04000F5E RID: 3934
			public static string TenDonvichitieu = "ten_donvichitieu";

			// Token: 0x04000F5F RID: 3935
			public static string TenQuychuanSosanh = "ten_quychuan_sosanh";

			// Token: 0x04000F60 RID: 3936
			public static string SttHthiNhominphieucls = "stt_hthi_nhominphieucls";

			// Token: 0x04000F61 RID: 3937
			public static string TenLoaidichvu = "ten_loaidichvu";

			// Token: 0x04000F62 RID: 3938
			public static string MotaThemLoaidvu = "mota_them_loaidvu";

			// Token: 0x04000F63 RID: 3939
			public static string SttHthiLoaidvu = "stt_hthi_loaidvu";

			// Token: 0x04000F64 RID: 3940
			public static string TenKhoaThuchien = "ten_khoa_thuchien";

			// Token: 0x04000F65 RID: 3941
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000F66 RID: 3942
			public static string TenPhongThuchien = "ten_phong_thuchien";

			// Token: 0x04000F67 RID: 3943
			public static string MaPhongThuchien = "ma_phong_thuchien";
		}
	}
}
