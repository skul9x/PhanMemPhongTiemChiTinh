using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000AF RID: 175
	[Serializable]
	public class KcbKetquaCl : ActiveRecord<KcbKetquaCl>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001683 RID: 5763 RVA: 0x00055EC4 File Offset: 0x000540C4
		public KcbKetquaCl()
		{
			KcbKetquaCl.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x00055EE3 File Offset: 0x000540E3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x00055EF0 File Offset: 0x000540F0
		public KcbKetquaCl(bool useDatabaseDefaults)
		{
			KcbKetquaCl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x00055F22 File Offset: 0x00054122
		public KcbKetquaCl(object keyID)
		{
			KcbKetquaCl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x00055F42 File Offset: 0x00054142
		public KcbKetquaCl(string columnName, object columnValue)
		{
			KcbKetquaCl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x00055F63 File Offset: 0x00054163
		protected static void SetSQLProps()
		{
			KcbKetquaCl.GetTableSchema();
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x00055F6C File Offset: 0x0005416C
		public static Query CreateQuery()
		{
			return new Query(KcbKetquaCl.Schema);
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x0600168A RID: 5770 RVA: 0x00055F88 File Offset: 0x00054188
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbKetquaCl>.BaseSchema == null)
				{
					KcbKetquaCl.SetSQLProps();
				}
				return RecordBase<KcbKetquaCl>.BaseSchema;
			}
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x00055FB4 File Offset: 0x000541B4
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbKetquaCl>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_ketqua_cls", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kq";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = true;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_benhnhan";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_luotkham";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_chidinh";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ma_benhpham";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 30;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_chidinh";
				tableColumn6.DataType = DbType.Int64;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_chitietchidinh";
				tableColumn7.DataType = DbType.Int64;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "id_dichvu";
				tableColumn8.DataType = DbType.Int32;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "id_dichvuchitiet";
				tableColumn9.DataType = DbType.Int32;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "id_lab";
				tableColumn10.DataType = DbType.Int64;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "id_chitiet_lab";
				tableColumn11.DataType = DbType.Int64;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "barcode";
				tableColumn12.DataType = DbType.AnsiString;
				tableColumn12.MaxLength = 50;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "stt_in";
				tableColumn13.DataType = DbType.Int32;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ket_qua";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 200;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "bt_nu";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 200;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "bt_nam";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 200;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ten_donvitinh";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ten_thongso";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 50;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ten_kq";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 50;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "loai_kq";
				tableColumn20.DataType = DbType.Int32;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "chophep_hienthi";
				tableColumn21.DataType = DbType.Int32;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "chophep_in";
				tableColumn22.DataType = DbType.Int32;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "mota_them";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 100;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "nguoi_tao";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 30;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ngay_tao";
				tableColumn25.DataType = DbType.DateTime;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "nguoi_sua";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 30;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ngay_sua";
				tableColumn27.DataType = DbType.DateTime;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "trang_thai";
				tableColumn28.DataType = DbType.Byte;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "nguoi_xacnhan";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 30;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "ngay_xacnhan";
				tableColumn30.DataType = DbType.DateTime;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "ip_maytao";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 30;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "ip_maysua";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 30;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "ten_maytao";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 100;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ten_maysua";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 100;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				RecordBase<KcbKetquaCl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_ketqua_cls", table);
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x0600168C RID: 5772 RVA: 0x000570B0 File Offset: 0x000552B0
		// (set) Token: 0x0600168D RID: 5773 RVA: 0x000570CD File Offset: 0x000552CD
		[XmlAttribute("IdKq")]
		[Bindable(true)]
		public long IdKq
		{
			get
			{
				return base.GetColumnValue<long>(KcbKetquaCl.Columns.IdKq);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.IdKq, value);
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x0600168E RID: 5774 RVA: 0x000570E4 File Offset: 0x000552E4
		// (set) Token: 0x0600168F RID: 5775 RVA: 0x00057101 File Offset: 0x00055301
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbKetquaCl.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001690 RID: 5776 RVA: 0x00057118 File Offset: 0x00055318
		// (set) Token: 0x06001691 RID: 5777 RVA: 0x00057135 File Offset: 0x00055335
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001692 RID: 5778 RVA: 0x00057148 File Offset: 0x00055348
		// (set) Token: 0x06001693 RID: 5779 RVA: 0x00057165 File Offset: 0x00055365
		[XmlAttribute("MaChidinh")]
		[Bindable(true)]
		public string MaChidinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.MaChidinh);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.MaChidinh, value);
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001694 RID: 5780 RVA: 0x00057178 File Offset: 0x00055378
		// (set) Token: 0x06001695 RID: 5781 RVA: 0x00057195 File Offset: 0x00055395
		[XmlAttribute("MaBenhpham")]
		[Bindable(true)]
		public string MaBenhpham
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.MaBenhpham);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.MaBenhpham, value);
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06001696 RID: 5782 RVA: 0x000571A8 File Offset: 0x000553A8
		// (set) Token: 0x06001697 RID: 5783 RVA: 0x000571C5 File Offset: 0x000553C5
		[Bindable(true)]
		[XmlAttribute("IdChidinh")]
		public long IdChidinh
		{
			get
			{
				return base.GetColumnValue<long>(KcbKetquaCl.Columns.IdChidinh);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.IdChidinh, value);
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06001698 RID: 5784 RVA: 0x000571DC File Offset: 0x000553DC
		// (set) Token: 0x06001699 RID: 5785 RVA: 0x000571F9 File Offset: 0x000553F9
		[XmlAttribute("IdChitietchidinh")]
		[Bindable(true)]
		public long IdChitietchidinh
		{
			get
			{
				return base.GetColumnValue<long>(KcbKetquaCl.Columns.IdChitietchidinh);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.IdChitietchidinh, value);
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x0600169A RID: 5786 RVA: 0x00057210 File Offset: 0x00055410
		// (set) Token: 0x0600169B RID: 5787 RVA: 0x0005722D File Offset: 0x0005542D
		[Bindable(true)]
		[XmlAttribute("IdDichvu")]
		public int IdDichvu
		{
			get
			{
				return base.GetColumnValue<int>(KcbKetquaCl.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.IdDichvu, value);
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x0600169C RID: 5788 RVA: 0x00057244 File Offset: 0x00055444
		// (set) Token: 0x0600169D RID: 5789 RVA: 0x00057261 File Offset: 0x00055461
		[XmlAttribute("IdDichvuchitiet")]
		[Bindable(true)]
		public int IdDichvuchitiet
		{
			get
			{
				return base.GetColumnValue<int>(KcbKetquaCl.Columns.IdDichvuchitiet);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.IdDichvuchitiet, value);
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x0600169E RID: 5790 RVA: 0x00057278 File Offset: 0x00055478
		// (set) Token: 0x0600169F RID: 5791 RVA: 0x00057295 File Offset: 0x00055495
		[XmlAttribute("IdLab")]
		[Bindable(true)]
		public long? IdLab
		{
			get
			{
				return base.GetColumnValue<long?>(KcbKetquaCl.Columns.IdLab);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.IdLab, value);
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x060016A0 RID: 5792 RVA: 0x000572AC File Offset: 0x000554AC
		// (set) Token: 0x060016A1 RID: 5793 RVA: 0x000572C9 File Offset: 0x000554C9
		[XmlAttribute("IdChitietLab")]
		[Bindable(true)]
		public long? IdChitietLab
		{
			get
			{
				return base.GetColumnValue<long?>(KcbKetquaCl.Columns.IdChitietLab);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.IdChitietLab, value);
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x060016A2 RID: 5794 RVA: 0x000572E0 File Offset: 0x000554E0
		// (set) Token: 0x060016A3 RID: 5795 RVA: 0x000572FD File Offset: 0x000554FD
		[Bindable(true)]
		[XmlAttribute("Barcode")]
		public string Barcode
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.Barcode);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.Barcode, value);
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x060016A4 RID: 5796 RVA: 0x00057310 File Offset: 0x00055510
		// (set) Token: 0x060016A5 RID: 5797 RVA: 0x0005732D File Offset: 0x0005552D
		[Bindable(true)]
		[XmlAttribute("SttIn")]
		public int? SttIn
		{
			get
			{
				return base.GetColumnValue<int?>(KcbKetquaCl.Columns.SttIn);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.SttIn, value);
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x060016A6 RID: 5798 RVA: 0x00057344 File Offset: 0x00055544
		// (set) Token: 0x060016A7 RID: 5799 RVA: 0x00057361 File Offset: 0x00055561
		[XmlAttribute("KetQua")]
		[Bindable(true)]
		public string KetQua
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.KetQua);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.KetQua, value);
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x060016A8 RID: 5800 RVA: 0x00057374 File Offset: 0x00055574
		// (set) Token: 0x060016A9 RID: 5801 RVA: 0x00057391 File Offset: 0x00055591
		[Bindable(true)]
		[XmlAttribute("BtNu")]
		public string BtNu
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.BtNu);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.BtNu, value);
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x060016AA RID: 5802 RVA: 0x000573A4 File Offset: 0x000555A4
		// (set) Token: 0x060016AB RID: 5803 RVA: 0x000573C1 File Offset: 0x000555C1
		[XmlAttribute("BtNam")]
		[Bindable(true)]
		public string BtNam
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.BtNam);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.BtNam, value);
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x060016AC RID: 5804 RVA: 0x000573D4 File Offset: 0x000555D4
		// (set) Token: 0x060016AD RID: 5805 RVA: 0x000573F1 File Offset: 0x000555F1
		[Bindable(true)]
		[XmlAttribute("TenDonvitinh")]
		public string TenDonvitinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.TenDonvitinh);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.TenDonvitinh, value);
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x060016AE RID: 5806 RVA: 0x00057404 File Offset: 0x00055604
		// (set) Token: 0x060016AF RID: 5807 RVA: 0x00057421 File Offset: 0x00055621
		[Bindable(true)]
		[XmlAttribute("TenThongso")]
		public string TenThongso
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.TenThongso);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.TenThongso, value);
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x060016B0 RID: 5808 RVA: 0x00057434 File Offset: 0x00055634
		// (set) Token: 0x060016B1 RID: 5809 RVA: 0x00057451 File Offset: 0x00055651
		[XmlAttribute("TenKq")]
		[Bindable(true)]
		public string TenKq
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.TenKq);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.TenKq, value);
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x060016B2 RID: 5810 RVA: 0x00057464 File Offset: 0x00055664
		// (set) Token: 0x060016B3 RID: 5811 RVA: 0x00057481 File Offset: 0x00055681
		[XmlAttribute("LoaiKq")]
		[Bindable(true)]
		public int? LoaiKq
		{
			get
			{
				return base.GetColumnValue<int?>(KcbKetquaCl.Columns.LoaiKq);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.LoaiKq, value);
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x060016B4 RID: 5812 RVA: 0x00057498 File Offset: 0x00055698
		// (set) Token: 0x060016B5 RID: 5813 RVA: 0x000574B5 File Offset: 0x000556B5
		[Bindable(true)]
		[XmlAttribute("ChophepHienthi")]
		public int? ChophepHienthi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbKetquaCl.Columns.ChophepHienthi);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.ChophepHienthi, value);
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x060016B6 RID: 5814 RVA: 0x000574CC File Offset: 0x000556CC
		// (set) Token: 0x060016B7 RID: 5815 RVA: 0x000574E9 File Offset: 0x000556E9
		[Bindable(true)]
		[XmlAttribute("ChophepIn")]
		public int? ChophepIn
		{
			get
			{
				return base.GetColumnValue<int?>(KcbKetquaCl.Columns.ChophepIn);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.ChophepIn, value);
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x060016B8 RID: 5816 RVA: 0x00057500 File Offset: 0x00055700
		// (set) Token: 0x060016B9 RID: 5817 RVA: 0x0005751D File Offset: 0x0005571D
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.MotaThem, value);
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x00057530 File Offset: 0x00055730
		// (set) Token: 0x060016BB RID: 5819 RVA: 0x0005754D File Offset: 0x0005574D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x060016BC RID: 5820 RVA: 0x00057560 File Offset: 0x00055760
		// (set) Token: 0x060016BD RID: 5821 RVA: 0x0005757D File Offset: 0x0005577D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbKetquaCl.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.NgayTao, value);
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x060016BE RID: 5822 RVA: 0x00057594 File Offset: 0x00055794
		// (set) Token: 0x060016BF RID: 5823 RVA: 0x000575B1 File Offset: 0x000557B1
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x060016C0 RID: 5824 RVA: 0x000575C4 File Offset: 0x000557C4
		// (set) Token: 0x060016C1 RID: 5825 RVA: 0x000575E1 File Offset: 0x000557E1
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbKetquaCl.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.NgaySua, value);
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x060016C2 RID: 5826 RVA: 0x000575F8 File Offset: 0x000557F8
		// (set) Token: 0x060016C3 RID: 5827 RVA: 0x00057615 File Offset: 0x00055815
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbKetquaCl.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.TrangThai, value);
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x060016C4 RID: 5828 RVA: 0x0005762C File Offset: 0x0005582C
		// (set) Token: 0x060016C5 RID: 5829 RVA: 0x00057649 File Offset: 0x00055849
		[XmlAttribute("NguoiXacnhan")]
		[Bindable(true)]
		public string NguoiXacnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.NguoiXacnhan);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.NguoiXacnhan, value);
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x060016C6 RID: 5830 RVA: 0x0005765C File Offset: 0x0005585C
		// (set) Token: 0x060016C7 RID: 5831 RVA: 0x00057679 File Offset: 0x00055879
		[XmlAttribute("NgayXacnhan")]
		[Bindable(true)]
		public DateTime? NgayXacnhan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbKetquaCl.Columns.NgayXacnhan);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.NgayXacnhan, value);
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x060016C8 RID: 5832 RVA: 0x00057690 File Offset: 0x00055890
		// (set) Token: 0x060016C9 RID: 5833 RVA: 0x000576AD File Offset: 0x000558AD
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.IpMaytao, value);
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x060016CA RID: 5834 RVA: 0x000576C0 File Offset: 0x000558C0
		// (set) Token: 0x060016CB RID: 5835 RVA: 0x000576DD File Offset: 0x000558DD
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.IpMaysua, value);
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x060016CC RID: 5836 RVA: 0x000576F0 File Offset: 0x000558F0
		// (set) Token: 0x060016CD RID: 5837 RVA: 0x0005770D File Offset: 0x0005590D
		[XmlAttribute("TenMaytao")]
		[Bindable(true)]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.TenMaytao, value);
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x00057720 File Offset: 0x00055920
		// (set) Token: 0x060016CF RID: 5839 RVA: 0x0005773D File Offset: 0x0005593D
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaCl.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbKetquaCl.Columns.TenMaysua, value);
			}
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x00057750 File Offset: 0x00055950
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, string varMaChidinh, string varMaBenhpham, long varIdChidinh, long varIdChitietchidinh, int varIdDichvu, int varIdDichvuchitiet, long? varIdLab, long? varIdChitietLab, string varBarcode, int? varSttIn, string varKetQua, string varBtNu, string varBtNam, string varTenDonvitinh, string varTenThongso, string varTenKq, int? varLoaiKq, int? varChophepHienthi, int? varChophepIn, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, byte? varTrangThai, string varNguoiXacnhan, DateTime? varNgayXacnhan, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua)
		{
			KcbKetquaCl kcbKetquaCl = new KcbKetquaCl();
			kcbKetquaCl.IdBenhnhan = varIdBenhnhan;
			kcbKetquaCl.MaLuotkham = varMaLuotkham;
			kcbKetquaCl.MaChidinh = varMaChidinh;
			kcbKetquaCl.MaBenhpham = varMaBenhpham;
			kcbKetquaCl.IdChidinh = varIdChidinh;
			kcbKetquaCl.IdChitietchidinh = varIdChitietchidinh;
			kcbKetquaCl.IdDichvu = varIdDichvu;
			kcbKetquaCl.IdDichvuchitiet = varIdDichvuchitiet;
			kcbKetquaCl.IdLab = varIdLab;
			kcbKetquaCl.IdChitietLab = varIdChitietLab;
			kcbKetquaCl.Barcode = varBarcode;
			kcbKetquaCl.SttIn = varSttIn;
			kcbKetquaCl.KetQua = varKetQua;
			kcbKetquaCl.BtNu = varBtNu;
			kcbKetquaCl.BtNam = varBtNam;
			kcbKetquaCl.TenDonvitinh = varTenDonvitinh;
			kcbKetquaCl.TenThongso = varTenThongso;
			kcbKetquaCl.TenKq = varTenKq;
			kcbKetquaCl.LoaiKq = varLoaiKq;
			kcbKetquaCl.ChophepHienthi = varChophepHienthi;
			kcbKetquaCl.ChophepIn = varChophepIn;
			kcbKetquaCl.MotaThem = varMotaThem;
			kcbKetquaCl.NguoiTao = varNguoiTao;
			kcbKetquaCl.NgayTao = varNgayTao;
			kcbKetquaCl.NguoiSua = varNguoiSua;
			kcbKetquaCl.NgaySua = varNgaySua;
			kcbKetquaCl.TrangThai = varTrangThai;
			kcbKetquaCl.NguoiXacnhan = varNguoiXacnhan;
			kcbKetquaCl.NgayXacnhan = varNgayXacnhan;
			kcbKetquaCl.IpMaytao = varIpMaytao;
			kcbKetquaCl.IpMaysua = varIpMaysua;
			kcbKetquaCl.TenMaytao = varTenMaytao;
			kcbKetquaCl.TenMaysua = varTenMaysua;
			if (HttpContext.Current != null)
			{
				kcbKetquaCl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbKetquaCl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x000578C8 File Offset: 0x00055AC8
		public static void Update(long varIdKq, long varIdBenhnhan, string varMaLuotkham, string varMaChidinh, string varMaBenhpham, long varIdChidinh, long varIdChitietchidinh, int varIdDichvu, int varIdDichvuchitiet, long? varIdLab, long? varIdChitietLab, string varBarcode, int? varSttIn, string varKetQua, string varBtNu, string varBtNam, string varTenDonvitinh, string varTenThongso, string varTenKq, int? varLoaiKq, int? varChophepHienthi, int? varChophepIn, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, byte? varTrangThai, string varNguoiXacnhan, DateTime? varNgayXacnhan, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua)
		{
			KcbKetquaCl kcbKetquaCl = new KcbKetquaCl();
			kcbKetquaCl.IdKq = varIdKq;
			kcbKetquaCl.IdBenhnhan = varIdBenhnhan;
			kcbKetquaCl.MaLuotkham = varMaLuotkham;
			kcbKetquaCl.MaChidinh = varMaChidinh;
			kcbKetquaCl.MaBenhpham = varMaBenhpham;
			kcbKetquaCl.IdChidinh = varIdChidinh;
			kcbKetquaCl.IdChitietchidinh = varIdChitietchidinh;
			kcbKetquaCl.IdDichvu = varIdDichvu;
			kcbKetquaCl.IdDichvuchitiet = varIdDichvuchitiet;
			kcbKetquaCl.IdLab = varIdLab;
			kcbKetquaCl.IdChitietLab = varIdChitietLab;
			kcbKetquaCl.Barcode = varBarcode;
			kcbKetquaCl.SttIn = varSttIn;
			kcbKetquaCl.KetQua = varKetQua;
			kcbKetquaCl.BtNu = varBtNu;
			kcbKetquaCl.BtNam = varBtNam;
			kcbKetquaCl.TenDonvitinh = varTenDonvitinh;
			kcbKetquaCl.TenThongso = varTenThongso;
			kcbKetquaCl.TenKq = varTenKq;
			kcbKetquaCl.LoaiKq = varLoaiKq;
			kcbKetquaCl.ChophepHienthi = varChophepHienthi;
			kcbKetquaCl.ChophepIn = varChophepIn;
			kcbKetquaCl.MotaThem = varMotaThem;
			kcbKetquaCl.NguoiTao = varNguoiTao;
			kcbKetquaCl.NgayTao = varNgayTao;
			kcbKetquaCl.NguoiSua = varNguoiSua;
			kcbKetquaCl.NgaySua = varNgaySua;
			kcbKetquaCl.TrangThai = varTrangThai;
			kcbKetquaCl.NguoiXacnhan = varNguoiXacnhan;
			kcbKetquaCl.NgayXacnhan = varNgayXacnhan;
			kcbKetquaCl.IpMaytao = varIpMaytao;
			kcbKetquaCl.IpMaysua = varIpMaysua;
			kcbKetquaCl.TenMaytao = varTenMaytao;
			kcbKetquaCl.TenMaysua = varTenMaysua;
			kcbKetquaCl.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbKetquaCl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbKetquaCl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x060016D2 RID: 5842 RVA: 0x00057A54 File Offset: 0x00055C54
		public static TableSchema.TableColumn IdKqColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[0];
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x00057A78 File Offset: 0x00055C78
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[1];
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x060016D4 RID: 5844 RVA: 0x00057A9C File Offset: 0x00055C9C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[2];
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x00057AC0 File Offset: 0x00055CC0
		public static TableSchema.TableColumn MaChidinhColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[3];
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x060016D6 RID: 5846 RVA: 0x00057AE4 File Offset: 0x00055CE4
		public static TableSchema.TableColumn MaBenhphamColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[4];
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x060016D7 RID: 5847 RVA: 0x00057B08 File Offset: 0x00055D08
		public static TableSchema.TableColumn IdChidinhColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[5];
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x060016D8 RID: 5848 RVA: 0x00057B2C File Offset: 0x00055D2C
		public static TableSchema.TableColumn IdChitietchidinhColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[6];
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x060016D9 RID: 5849 RVA: 0x00057B50 File Offset: 0x00055D50
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[7];
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x060016DA RID: 5850 RVA: 0x00057B74 File Offset: 0x00055D74
		public static TableSchema.TableColumn IdDichvuchitietColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[8];
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x060016DB RID: 5851 RVA: 0x00057B98 File Offset: 0x00055D98
		public static TableSchema.TableColumn IdLabColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[9];
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x060016DC RID: 5852 RVA: 0x00057BBC File Offset: 0x00055DBC
		public static TableSchema.TableColumn IdChitietLabColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[10];
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x00057BE0 File Offset: 0x00055DE0
		public static TableSchema.TableColumn BarcodeColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[11];
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x060016DE RID: 5854 RVA: 0x00057C04 File Offset: 0x00055E04
		public static TableSchema.TableColumn SttInColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[12];
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x060016DF RID: 5855 RVA: 0x00057C28 File Offset: 0x00055E28
		public static TableSchema.TableColumn KetQuaColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[13];
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x060016E0 RID: 5856 RVA: 0x00057C4C File Offset: 0x00055E4C
		public static TableSchema.TableColumn BtNuColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[14];
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x060016E1 RID: 5857 RVA: 0x00057C70 File Offset: 0x00055E70
		public static TableSchema.TableColumn BtNamColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[15];
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x060016E2 RID: 5858 RVA: 0x00057C94 File Offset: 0x00055E94
		public static TableSchema.TableColumn TenDonvitinhColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[16];
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x060016E3 RID: 5859 RVA: 0x00057CB8 File Offset: 0x00055EB8
		public static TableSchema.TableColumn TenThongsoColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[17];
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x060016E4 RID: 5860 RVA: 0x00057CDC File Offset: 0x00055EDC
		public static TableSchema.TableColumn TenKqColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[18];
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x060016E5 RID: 5861 RVA: 0x00057D00 File Offset: 0x00055F00
		public static TableSchema.TableColumn LoaiKqColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[19];
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x060016E6 RID: 5862 RVA: 0x00057D24 File Offset: 0x00055F24
		public static TableSchema.TableColumn ChophepHienthiColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[20];
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x060016E7 RID: 5863 RVA: 0x00057D48 File Offset: 0x00055F48
		public static TableSchema.TableColumn ChophepInColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[21];
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x060016E8 RID: 5864 RVA: 0x00057D6C File Offset: 0x00055F6C
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[22];
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x060016E9 RID: 5865 RVA: 0x00057D90 File Offset: 0x00055F90
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[23];
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x060016EA RID: 5866 RVA: 0x00057DB4 File Offset: 0x00055FB4
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[24];
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x060016EB RID: 5867 RVA: 0x00057DD8 File Offset: 0x00055FD8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[25];
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x060016EC RID: 5868 RVA: 0x00057DFC File Offset: 0x00055FFC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[26];
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x060016ED RID: 5869 RVA: 0x00057E20 File Offset: 0x00056020
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[27];
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x060016EE RID: 5870 RVA: 0x00057E44 File Offset: 0x00056044
		public static TableSchema.TableColumn NguoiXacnhanColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[28];
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x060016EF RID: 5871 RVA: 0x00057E68 File Offset: 0x00056068
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[29];
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x060016F0 RID: 5872 RVA: 0x00057E8C File Offset: 0x0005608C
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[30];
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x060016F1 RID: 5873 RVA: 0x00057EB0 File Offset: 0x000560B0
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[31];
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x060016F2 RID: 5874 RVA: 0x00057ED4 File Offset: 0x000560D4
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[32];
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x00057EF8 File Offset: 0x000560F8
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[33];
			}
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x00057F1C File Offset: 0x0005611C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x00057F34 File Offset: 0x00056134
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x00057F4C File Offset: 0x0005614C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x00057F54 File Offset: 0x00056154
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x00057F5D File Offset: 0x0005615D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x00057F66 File Offset: 0x00056166
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x00057F70 File Offset: 0x00056170
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x00057F88 File Offset: 0x00056188
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x00057FA0 File Offset: 0x000561A0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x00057FB8 File Offset: 0x000561B8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x00057FD0 File Offset: 0x000561D0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x00057FE8 File Offset: 0x000561E8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x00057FFF File Offset: 0x000561FF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x00058007 File Offset: 0x00056207
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x0005800F File Offset: 0x0005620F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x00058018 File Offset: 0x00056218
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x00058030 File Offset: 0x00056230
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x00058048 File Offset: 0x00056248
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x00058060 File Offset: 0x00056260
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x00058077 File Offset: 0x00056277
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x00058084 File Offset: 0x00056284
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x0005809C File Offset: 0x0005629C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x000580B4 File Offset: 0x000562B4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x000580CC File Offset: 0x000562CC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x000580E4 File Offset: 0x000562E4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x000580FC File Offset: 0x000562FC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x00058108 File Offset: 0x00056308
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x0005811F File Offset: 0x0005631F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x00058128 File Offset: 0x00056328
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x00058134 File Offset: 0x00056334
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x0005814B File Offset: 0x0005634B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x00058153 File Offset: 0x00056353
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x0005815B File Offset: 0x0005635B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x00058164 File Offset: 0x00056364
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x0005817B File Offset: 0x0005637B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x00058184 File Offset: 0x00056384
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x0005819B File Offset: 0x0005639B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x000581A4 File Offset: 0x000563A4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x000581BC File Offset: 0x000563BC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x000581D4 File Offset: 0x000563D4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000B0 RID: 176
		public struct Columns
		{
			// Token: 0x040004E7 RID: 1255
			public static string IdKq = "id_kq";

			// Token: 0x040004E8 RID: 1256
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040004E9 RID: 1257
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040004EA RID: 1258
			public static string MaChidinh = "ma_chidinh";

			// Token: 0x040004EB RID: 1259
			public static string MaBenhpham = "ma_benhpham";

			// Token: 0x040004EC RID: 1260
			public static string IdChidinh = "id_chidinh";

			// Token: 0x040004ED RID: 1261
			public static string IdChitietchidinh = "id_chitietchidinh";

			// Token: 0x040004EE RID: 1262
			public static string IdDichvu = "id_dichvu";

			// Token: 0x040004EF RID: 1263
			public static string IdDichvuchitiet = "id_dichvuchitiet";

			// Token: 0x040004F0 RID: 1264
			public static string IdLab = "id_lab";

			// Token: 0x040004F1 RID: 1265
			public static string IdChitietLab = "id_chitiet_lab";

			// Token: 0x040004F2 RID: 1266
			public static string Barcode = "barcode";

			// Token: 0x040004F3 RID: 1267
			public static string SttIn = "stt_in";

			// Token: 0x040004F4 RID: 1268
			public static string KetQua = "ket_qua";

			// Token: 0x040004F5 RID: 1269
			public static string BtNu = "bt_nu";

			// Token: 0x040004F6 RID: 1270
			public static string BtNam = "bt_nam";

			// Token: 0x040004F7 RID: 1271
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x040004F8 RID: 1272
			public static string TenThongso = "ten_thongso";

			// Token: 0x040004F9 RID: 1273
			public static string TenKq = "ten_kq";

			// Token: 0x040004FA RID: 1274
			public static string LoaiKq = "loai_kq";

			// Token: 0x040004FB RID: 1275
			public static string ChophepHienthi = "chophep_hienthi";

			// Token: 0x040004FC RID: 1276
			public static string ChophepIn = "chophep_in";

			// Token: 0x040004FD RID: 1277
			public static string MotaThem = "mota_them";

			// Token: 0x040004FE RID: 1278
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040004FF RID: 1279
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000500 RID: 1280
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000501 RID: 1281
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000502 RID: 1282
			public static string TrangThai = "trang_thai";

			// Token: 0x04000503 RID: 1283
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x04000504 RID: 1284
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x04000505 RID: 1285
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000506 RID: 1286
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000507 RID: 1287
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000508 RID: 1288
			public static string TenMaysua = "ten_maysua";
		}
	}
}
