using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200020E RID: 526
	[Serializable]
	public class VDmucDichvucl : ReadOnlyRecord<VDmucDichvucl>, IReadOnlyRecord
	{
		// Token: 0x06003DA6 RID: 15782 RVA: 0x000EE340 File Offset: 0x000EC540
		protected static void SetSQLProps()
		{
			VDmucDichvucl.GetTableSchema();
		}

		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x06003DA7 RID: 15783 RVA: 0x000EE34C File Offset: 0x000EC54C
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

		// Token: 0x06003DA8 RID: 15784 RVA: 0x000EE37C File Offset: 0x000EC57C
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

		// Token: 0x06003DA9 RID: 15785 RVA: 0x000EF5C4 File Offset: 0x000ED7C4
		public static Query CreateQuery()
		{
			return new Query(VDmucDichvucl.Schema);
		}

		// Token: 0x06003DAA RID: 15786 RVA: 0x000EF5E0 File Offset: 0x000ED7E0
		public VDmucDichvucl()
		{
			VDmucDichvucl.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003DAB RID: 15787 RVA: 0x000EF600 File Offset: 0x000ED800
		public VDmucDichvucl(bool useDatabaseDefaults)
		{
			VDmucDichvucl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003DAC RID: 15788 RVA: 0x000EF634 File Offset: 0x000ED834
		public VDmucDichvucl(object keyID)
		{
			VDmucDichvucl.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003DAD RID: 15789 RVA: 0x000EF64D File Offset: 0x000ED84D
		public VDmucDichvucl(string columnName, object columnValue)
		{
			VDmucDichvucl.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x06003DAE RID: 15790 RVA: 0x000EF668 File Offset: 0x000ED868
		// (set) Token: 0x06003DAF RID: 15791 RVA: 0x000EF685 File Offset: 0x000ED885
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

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x06003DB0 RID: 15792 RVA: 0x000EF69C File Offset: 0x000ED89C
		// (set) Token: 0x06003DB1 RID: 15793 RVA: 0x000EF6B9 File Offset: 0x000ED8B9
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

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x06003DB2 RID: 15794 RVA: 0x000EF6CC File Offset: 0x000ED8CC
		// (set) Token: 0x06003DB3 RID: 15795 RVA: 0x000EF6E9 File Offset: 0x000ED8E9
		[Bindable(true)]
		[XmlAttribute("MaDichvu")]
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

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x06003DB4 RID: 15796 RVA: 0x000EF6FC File Offset: 0x000ED8FC
		// (set) Token: 0x06003DB5 RID: 15797 RVA: 0x000EF719 File Offset: 0x000ED919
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

		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x06003DB6 RID: 15798 RVA: 0x000EF72C File Offset: 0x000ED92C
		// (set) Token: 0x06003DB7 RID: 15799 RVA: 0x000EF749 File Offset: 0x000ED949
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

		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x06003DB8 RID: 15800 RVA: 0x000EF760 File Offset: 0x000ED960
		// (set) Token: 0x06003DB9 RID: 15801 RVA: 0x000EF77D File Offset: 0x000ED97D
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

		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x06003DBA RID: 15802 RVA: 0x000EF794 File Offset: 0x000ED994
		// (set) Token: 0x06003DBB RID: 15803 RVA: 0x000EF7B1 File Offset: 0x000ED9B1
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

		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x06003DBC RID: 15804 RVA: 0x000EF7C8 File Offset: 0x000ED9C8
		// (set) Token: 0x06003DBD RID: 15805 RVA: 0x000EF7E5 File Offset: 0x000ED9E5
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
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

		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x06003DBE RID: 15806 RVA: 0x000EF7FC File Offset: 0x000ED9FC
		// (set) Token: 0x06003DBF RID: 15807 RVA: 0x000EF819 File Offset: 0x000EDA19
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

		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x06003DC0 RID: 15808 RVA: 0x000EF830 File Offset: 0x000EDA30
		// (set) Token: 0x06003DC1 RID: 15809 RVA: 0x000EF84D File Offset: 0x000EDA4D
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

		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x06003DC2 RID: 15810 RVA: 0x000EF864 File Offset: 0x000EDA64
		// (set) Token: 0x06003DC3 RID: 15811 RVA: 0x000EF881 File Offset: 0x000EDA81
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

		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x06003DC4 RID: 15812 RVA: 0x000EF898 File Offset: 0x000EDA98
		// (set) Token: 0x06003DC5 RID: 15813 RVA: 0x000EF8B5 File Offset: 0x000EDAB5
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

		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x06003DC6 RID: 15814 RVA: 0x000EF8C8 File Offset: 0x000EDAC8
		// (set) Token: 0x06003DC7 RID: 15815 RVA: 0x000EF8E5 File Offset: 0x000EDAE5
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

		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x06003DC8 RID: 15816 RVA: 0x000EF8F8 File Offset: 0x000EDAF8
		// (set) Token: 0x06003DC9 RID: 15817 RVA: 0x000EF915 File Offset: 0x000EDB15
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

		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x06003DCA RID: 15818 RVA: 0x000EF928 File Offset: 0x000EDB28
		// (set) Token: 0x06003DCB RID: 15819 RVA: 0x000EF945 File Offset: 0x000EDB45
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

		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x06003DCC RID: 15820 RVA: 0x000EF958 File Offset: 0x000EDB58
		// (set) Token: 0x06003DCD RID: 15821 RVA: 0x000EF975 File Offset: 0x000EDB75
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

		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x06003DCE RID: 15822 RVA: 0x000EF988 File Offset: 0x000EDB88
		// (set) Token: 0x06003DCF RID: 15823 RVA: 0x000EF9A5 File Offset: 0x000EDBA5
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

		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x06003DD0 RID: 15824 RVA: 0x000EF9BC File Offset: 0x000EDBBC
		// (set) Token: 0x06003DD1 RID: 15825 RVA: 0x000EF9D9 File Offset: 0x000EDBD9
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

		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x06003DD2 RID: 15826 RVA: 0x000EF9EC File Offset: 0x000EDBEC
		// (set) Token: 0x06003DD3 RID: 15827 RVA: 0x000EFA09 File Offset: 0x000EDC09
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

		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x06003DD4 RID: 15828 RVA: 0x000EFA20 File Offset: 0x000EDC20
		// (set) Token: 0x06003DD5 RID: 15829 RVA: 0x000EFA3D File Offset: 0x000EDC3D
		[Bindable(true)]
		[XmlAttribute("IdVungkhaosat")]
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

		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x06003DD6 RID: 15830 RVA: 0x000EFA54 File Offset: 0x000EDC54
		// (set) Token: 0x06003DD7 RID: 15831 RVA: 0x000EFA71 File Offset: 0x000EDC71
		[XmlAttribute("ThetichToithieu")]
		[Bindable(true)]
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

		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x06003DD8 RID: 15832 RVA: 0x000EFA88 File Offset: 0x000EDC88
		// (set) Token: 0x06003DD9 RID: 15833 RVA: 0x000EFAA5 File Offset: 0x000EDCA5
		[Bindable(true)]
		[XmlAttribute("TinhthetichTheochitieu")]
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

		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x06003DDA RID: 15834 RVA: 0x000EFABC File Offset: 0x000EDCBC
		// (set) Token: 0x06003DDB RID: 15835 RVA: 0x000EFAD9 File Offset: 0x000EDCD9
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

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x06003DDC RID: 15836 RVA: 0x000EFAEC File Offset: 0x000EDCEC
		// (set) Token: 0x06003DDD RID: 15837 RVA: 0x000EFB09 File Offset: 0x000EDD09
		[Bindable(true)]
		[XmlAttribute("CoSosanh")]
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

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x06003DDE RID: 15838 RVA: 0x000EFB20 File Offset: 0x000EDD20
		// (set) Token: 0x06003DDF RID: 15839 RVA: 0x000EFB3D File Offset: 0x000EDD3D
		[XmlAttribute("MaQuychuanSosanh")]
		[Bindable(true)]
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

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x06003DE0 RID: 15840 RVA: 0x000EFB50 File Offset: 0x000EDD50
		// (set) Token: 0x06003DE1 RID: 15841 RVA: 0x000EFB6D File Offset: 0x000EDD6D
		[Bindable(true)]
		[XmlAttribute("SongayTraketqua")]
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

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x06003DE2 RID: 15842 RVA: 0x000EFB84 File Offset: 0x000EDD84
		// (set) Token: 0x06003DE3 RID: 15843 RVA: 0x000EFBA1 File Offset: 0x000EDDA1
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

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x06003DE4 RID: 15844 RVA: 0x000EFBB4 File Offset: 0x000EDDB4
		// (set) Token: 0x06003DE5 RID: 15845 RVA: 0x000EFBD1 File Offset: 0x000EDDD1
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

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x06003DE6 RID: 15846 RVA: 0x000EFBE4 File Offset: 0x000EDDE4
		// (set) Token: 0x06003DE7 RID: 15847 RVA: 0x000EFC01 File Offset: 0x000EDE01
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

		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x06003DE8 RID: 15848 RVA: 0x000EFC14 File Offset: 0x000EDE14
		// (set) Token: 0x06003DE9 RID: 15849 RVA: 0x000EFC31 File Offset: 0x000EDE31
		[Bindable(true)]
		[XmlAttribute("LaDvuKiemnghiem")]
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

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x06003DEA RID: 15850 RVA: 0x000EFC48 File Offset: 0x000EDE48
		// (set) Token: 0x06003DEB RID: 15851 RVA: 0x000EFC65 File Offset: 0x000EDE65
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

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x06003DEC RID: 15852 RVA: 0x000EFC7C File Offset: 0x000EDE7C
		// (set) Token: 0x06003DED RID: 15853 RVA: 0x000EFC99 File Offset: 0x000EDE99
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

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x06003DEE RID: 15854 RVA: 0x000EFCAC File Offset: 0x000EDEAC
		// (set) Token: 0x06003DEF RID: 15855 RVA: 0x000EFCC9 File Offset: 0x000EDEC9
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

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x06003DF0 RID: 15856 RVA: 0x000EFCDC File Offset: 0x000EDEDC
		// (set) Token: 0x06003DF1 RID: 15857 RVA: 0x000EFCF9 File Offset: 0x000EDEF9
		[XmlAttribute("TenNhombaocaoDichvu")]
		[Bindable(true)]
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

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x06003DF2 RID: 15858 RVA: 0x000EFD0C File Offset: 0x000EDF0C
		// (set) Token: 0x06003DF3 RID: 15859 RVA: 0x000EFD29 File Offset: 0x000EDF29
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

		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x06003DF4 RID: 15860 RVA: 0x000EFD3C File Offset: 0x000EDF3C
		// (set) Token: 0x06003DF5 RID: 15861 RVA: 0x000EFD59 File Offset: 0x000EDF59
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

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x06003DF6 RID: 15862 RVA: 0x000EFD6C File Offset: 0x000EDF6C
		// (set) Token: 0x06003DF7 RID: 15863 RVA: 0x000EFD89 File Offset: 0x000EDF89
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

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x06003DF8 RID: 15864 RVA: 0x000EFD9C File Offset: 0x000EDF9C
		// (set) Token: 0x06003DF9 RID: 15865 RVA: 0x000EFDB9 File Offset: 0x000EDFB9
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

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x06003DFA RID: 15866 RVA: 0x000EFDCC File Offset: 0x000EDFCC
		// (set) Token: 0x06003DFB RID: 15867 RVA: 0x000EFDE9 File Offset: 0x000EDFE9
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

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x06003DFC RID: 15868 RVA: 0x000EFE00 File Offset: 0x000EE000
		// (set) Token: 0x06003DFD RID: 15869 RVA: 0x000EFE1D File Offset: 0x000EE01D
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

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x06003DFE RID: 15870 RVA: 0x000EFE30 File Offset: 0x000EE030
		// (set) Token: 0x06003DFF RID: 15871 RVA: 0x000EFE4D File Offset: 0x000EE04D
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

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x06003E00 RID: 15872 RVA: 0x000EFE60 File Offset: 0x000EE060
		// (set) Token: 0x06003E01 RID: 15873 RVA: 0x000EFE7D File Offset: 0x000EE07D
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

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x06003E02 RID: 15874 RVA: 0x000EFE94 File Offset: 0x000EE094
		// (set) Token: 0x06003E03 RID: 15875 RVA: 0x000EFEB1 File Offset: 0x000EE0B1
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

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x06003E04 RID: 15876 RVA: 0x000EFEC4 File Offset: 0x000EE0C4
		// (set) Token: 0x06003E05 RID: 15877 RVA: 0x000EFEE1 File Offset: 0x000EE0E1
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

		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x06003E06 RID: 15878 RVA: 0x000EFEF4 File Offset: 0x000EE0F4
		// (set) Token: 0x06003E07 RID: 15879 RVA: 0x000EFF11 File Offset: 0x000EE111
		[Bindable(true)]
		[XmlAttribute("TenPhongThuchien")]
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

		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x06003E08 RID: 15880 RVA: 0x000EFF24 File Offset: 0x000EE124
		// (set) Token: 0x06003E09 RID: 15881 RVA: 0x000EFF41 File Offset: 0x000EE141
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

		// Token: 0x06003E0A RID: 15882 RVA: 0x000EFF54 File Offset: 0x000EE154
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06003E0B RID: 15883 RVA: 0x000EFF70 File Offset: 0x000EE170
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x0200020F RID: 527
		public struct Columns
		{
			// Token: 0x04000AF6 RID: 2806
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000AF7 RID: 2807
			public static string IdLoaidichvu = "id_loaidichvu";

			// Token: 0x04000AF8 RID: 2808
			public static string MaDichvu = "ma_dichvu";

			// Token: 0x04000AF9 RID: 2809
			public static string TenDichvu = "ten_dichvu";

			// Token: 0x04000AFA RID: 2810
			public static string DonGia = "don_gia";

			// Token: 0x04000AFB RID: 2811
			public static string TrangThai = "trang_thai";

			// Token: 0x04000AFC RID: 2812
			public static string DichvuKtc = "dichvu_ktc";

			// Token: 0x04000AFD RID: 2813
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000AFE RID: 2814
			public static string HienthiChitiet = "hienthi_chitiet";

			// Token: 0x04000AFF RID: 2815
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x04000B00 RID: 2816
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x04000B01 RID: 2817
			public static string ChiDan = "chi_dan";

			// Token: 0x04000B02 RID: 2818
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x04000B03 RID: 2819
			public static string NhomInCls = "nhom_in_cls";

			// Token: 0x04000B04 RID: 2820
			public static string MotaThem = "mota_them";

			// Token: 0x04000B05 RID: 2821
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000B06 RID: 2822
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000B07 RID: 2823
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000B08 RID: 2824
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000B09 RID: 2825
			public static string IdVungkhaosat = "id_vungkhaosat";

			// Token: 0x04000B0A RID: 2826
			public static string ThetichToithieu = "thetich_toithieu";

			// Token: 0x04000B0B RID: 2827
			public static string TinhthetichTheochitieu = "tinhthetich_theochitieu";

			// Token: 0x04000B0C RID: 2828
			public static string MaDonvichitieu = "ma_donvichitieu";

			// Token: 0x04000B0D RID: 2829
			public static string CoSosanh = "co_sosanh";

			// Token: 0x04000B0E RID: 2830
			public static string MaQuychuanSosanh = "ma_quychuan_sosanh";

			// Token: 0x04000B0F RID: 2831
			public static string SongayTraketqua = "songay_traketqua";

			// Token: 0x04000B10 RID: 2832
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x04000B11 RID: 2833
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04000B12 RID: 2834
			public static string NhomInphoiBHYT = "nhom_inphoiBHYT";

			// Token: 0x04000B13 RID: 2835
			public static string LaDvuKiemnghiem = "la_dvu_kiemnghiem";

			// Token: 0x04000B14 RID: 2836
			public static string Chon = "CHON";

			// Token: 0x04000B15 RID: 2837
			public static string MaLoaidichvu = "ma_loaidichvu";

			// Token: 0x04000B16 RID: 2838
			public static string NhomCls = "NHOM_CLS";

			// Token: 0x04000B17 RID: 2839
			public static string TenNhombaocaoDichvu = "ten_nhombaocao_dichvu";

			// Token: 0x04000B18 RID: 2840
			public static string TenVungkhaosat = "ten_vungkhaosat";

			// Token: 0x04000B19 RID: 2841
			public static string TenNhominphieucls = "ten_nhominphieucls";

			// Token: 0x04000B1A RID: 2842
			public static string TenDonvichitieu = "ten_donvichitieu";

			// Token: 0x04000B1B RID: 2843
			public static string TenQuychuanSosanh = "ten_quychuan_sosanh";

			// Token: 0x04000B1C RID: 2844
			public static string SttHthiNhominphieucls = "stt_hthi_nhominphieucls";

			// Token: 0x04000B1D RID: 2845
			public static string TenLoaidichvu = "ten_loaidichvu";

			// Token: 0x04000B1E RID: 2846
			public static string MotaThemLoaidvu = "mota_them_loaidvu";

			// Token: 0x04000B1F RID: 2847
			public static string SttHthiLoaidvu = "stt_hthi_loaidvu";

			// Token: 0x04000B20 RID: 2848
			public static string TenKhoaThuchien = "ten_khoa_thuchien";

			// Token: 0x04000B21 RID: 2849
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000B22 RID: 2850
			public static string TenPhongThuchien = "ten_phong_thuchien";

			// Token: 0x04000B23 RID: 2851
			public static string MaPhongThuchien = "ma_phong_thuchien";
		}
	}
}
