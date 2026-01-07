using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000DB RID: 219
	[Serializable]
	public class KcbKetquaCl : ActiveRecord<KcbKetquaCl>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001DD3 RID: 7635 RVA: 0x00072FEC File Offset: 0x000711EC
		public KcbKetquaCl()
		{
			KcbKetquaCl.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x0007300B File Offset: 0x0007120B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x00073018 File Offset: 0x00071218
		public KcbKetquaCl(bool useDatabaseDefaults)
		{
			KcbKetquaCl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x0007304A File Offset: 0x0007124A
		public KcbKetquaCl(object keyID)
		{
			KcbKetquaCl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x0007306A File Offset: 0x0007126A
		public KcbKetquaCl(string columnName, object columnValue)
		{
			KcbKetquaCl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x0007308B File Offset: 0x0007128B
		protected static void SetSQLProps()
		{
			KcbKetquaCl.GetTableSchema();
		}

		// Token: 0x06001DD9 RID: 7641 RVA: 0x00073094 File Offset: 0x00071294
		public static Query CreateQuery()
		{
			return new Query(KcbKetquaCl.Schema);
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x06001DDA RID: 7642 RVA: 0x000730B0 File Offset: 0x000712B0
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

		// Token: 0x06001DDB RID: 7643 RVA: 0x000730DC File Offset: 0x000712DC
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
				tableColumn18.MaxLength = 255;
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

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x06001DDC RID: 7644 RVA: 0x000741DC File Offset: 0x000723DC
		// (set) Token: 0x06001DDD RID: 7645 RVA: 0x000741F9 File Offset: 0x000723F9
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

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x06001DDE RID: 7646 RVA: 0x00074210 File Offset: 0x00072410
		// (set) Token: 0x06001DDF RID: 7647 RVA: 0x0007422D File Offset: 0x0007242D
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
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

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x06001DE0 RID: 7648 RVA: 0x00074244 File Offset: 0x00072444
		// (set) Token: 0x06001DE1 RID: 7649 RVA: 0x00074261 File Offset: 0x00072461
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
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

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x06001DE2 RID: 7650 RVA: 0x00074274 File Offset: 0x00072474
		// (set) Token: 0x06001DE3 RID: 7651 RVA: 0x00074291 File Offset: 0x00072491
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

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x06001DE4 RID: 7652 RVA: 0x000742A4 File Offset: 0x000724A4
		// (set) Token: 0x06001DE5 RID: 7653 RVA: 0x000742C1 File Offset: 0x000724C1
		[Bindable(true)]
		[XmlAttribute("MaBenhpham")]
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

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06001DE6 RID: 7654 RVA: 0x000742D4 File Offset: 0x000724D4
		// (set) Token: 0x06001DE7 RID: 7655 RVA: 0x000742F1 File Offset: 0x000724F1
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

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06001DE8 RID: 7656 RVA: 0x00074308 File Offset: 0x00072508
		// (set) Token: 0x06001DE9 RID: 7657 RVA: 0x00074325 File Offset: 0x00072525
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

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06001DEA RID: 7658 RVA: 0x0007433C File Offset: 0x0007253C
		// (set) Token: 0x06001DEB RID: 7659 RVA: 0x00074359 File Offset: 0x00072559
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

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x00074370 File Offset: 0x00072570
		// (set) Token: 0x06001DED RID: 7661 RVA: 0x0007438D File Offset: 0x0007258D
		[Bindable(true)]
		[XmlAttribute("IdDichvuchitiet")]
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

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x000743A4 File Offset: 0x000725A4
		// (set) Token: 0x06001DEF RID: 7663 RVA: 0x000743C1 File Offset: 0x000725C1
		[Bindable(true)]
		[XmlAttribute("IdLab")]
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

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x000743D8 File Offset: 0x000725D8
		// (set) Token: 0x06001DF1 RID: 7665 RVA: 0x000743F5 File Offset: 0x000725F5
		[Bindable(true)]
		[XmlAttribute("IdChitietLab")]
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

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06001DF2 RID: 7666 RVA: 0x0007440C File Offset: 0x0007260C
		// (set) Token: 0x06001DF3 RID: 7667 RVA: 0x00074429 File Offset: 0x00072629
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

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x0007443C File Offset: 0x0007263C
		// (set) Token: 0x06001DF5 RID: 7669 RVA: 0x00074459 File Offset: 0x00072659
		[XmlAttribute("SttIn")]
		[Bindable(true)]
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

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x00074470 File Offset: 0x00072670
		// (set) Token: 0x06001DF7 RID: 7671 RVA: 0x0007448D File Offset: 0x0007268D
		[Bindable(true)]
		[XmlAttribute("KetQua")]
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

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x000744A0 File Offset: 0x000726A0
		// (set) Token: 0x06001DF9 RID: 7673 RVA: 0x000744BD File Offset: 0x000726BD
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

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x000744D0 File Offset: 0x000726D0
		// (set) Token: 0x06001DFB RID: 7675 RVA: 0x000744ED File Offset: 0x000726ED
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

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x00074500 File Offset: 0x00072700
		// (set) Token: 0x06001DFD RID: 7677 RVA: 0x0007451D File Offset: 0x0007271D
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

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x06001DFE RID: 7678 RVA: 0x00074530 File Offset: 0x00072730
		// (set) Token: 0x06001DFF RID: 7679 RVA: 0x0007454D File Offset: 0x0007274D
		[XmlAttribute("TenThongso")]
		[Bindable(true)]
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

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x06001E00 RID: 7680 RVA: 0x00074560 File Offset: 0x00072760
		// (set) Token: 0x06001E01 RID: 7681 RVA: 0x0007457D File Offset: 0x0007277D
		[Bindable(true)]
		[XmlAttribute("TenKq")]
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

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06001E02 RID: 7682 RVA: 0x00074590 File Offset: 0x00072790
		// (set) Token: 0x06001E03 RID: 7683 RVA: 0x000745AD File Offset: 0x000727AD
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

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x000745C4 File Offset: 0x000727C4
		// (set) Token: 0x06001E05 RID: 7685 RVA: 0x000745E1 File Offset: 0x000727E1
		[XmlAttribute("ChophepHienthi")]
		[Bindable(true)]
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

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x000745F8 File Offset: 0x000727F8
		// (set) Token: 0x06001E07 RID: 7687 RVA: 0x00074615 File Offset: 0x00072815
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

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06001E08 RID: 7688 RVA: 0x0007462C File Offset: 0x0007282C
		// (set) Token: 0x06001E09 RID: 7689 RVA: 0x00074649 File Offset: 0x00072849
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

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06001E0A RID: 7690 RVA: 0x0007465C File Offset: 0x0007285C
		// (set) Token: 0x06001E0B RID: 7691 RVA: 0x00074679 File Offset: 0x00072879
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x0007468C File Offset: 0x0007288C
		// (set) Token: 0x06001E0D RID: 7693 RVA: 0x000746A9 File Offset: 0x000728A9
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

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06001E0E RID: 7694 RVA: 0x000746C0 File Offset: 0x000728C0
		// (set) Token: 0x06001E0F RID: 7695 RVA: 0x000746DD File Offset: 0x000728DD
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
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

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x06001E10 RID: 7696 RVA: 0x000746F0 File Offset: 0x000728F0
		// (set) Token: 0x06001E11 RID: 7697 RVA: 0x0007470D File Offset: 0x0007290D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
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

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06001E12 RID: 7698 RVA: 0x00074724 File Offset: 0x00072924
		// (set) Token: 0x06001E13 RID: 7699 RVA: 0x00074741 File Offset: 0x00072941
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

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06001E14 RID: 7700 RVA: 0x00074758 File Offset: 0x00072958
		// (set) Token: 0x06001E15 RID: 7701 RVA: 0x00074775 File Offset: 0x00072975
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

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06001E16 RID: 7702 RVA: 0x00074788 File Offset: 0x00072988
		// (set) Token: 0x06001E17 RID: 7703 RVA: 0x000747A5 File Offset: 0x000729A5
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

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06001E18 RID: 7704 RVA: 0x000747BC File Offset: 0x000729BC
		// (set) Token: 0x06001E19 RID: 7705 RVA: 0x000747D9 File Offset: 0x000729D9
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

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x000747EC File Offset: 0x000729EC
		// (set) Token: 0x06001E1B RID: 7707 RVA: 0x00074809 File Offset: 0x00072A09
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

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x0007481C File Offset: 0x00072A1C
		// (set) Token: 0x06001E1D RID: 7709 RVA: 0x00074839 File Offset: 0x00072A39
		[Bindable(true)]
		[XmlAttribute("TenMaytao")]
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

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x0007484C File Offset: 0x00072A4C
		// (set) Token: 0x06001E1F RID: 7711 RVA: 0x00074869 File Offset: 0x00072A69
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

		// Token: 0x06001E20 RID: 7712 RVA: 0x0007487C File Offset: 0x00072A7C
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

		// Token: 0x06001E21 RID: 7713 RVA: 0x000749F4 File Offset: 0x00072BF4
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

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x00074B80 File Offset: 0x00072D80
		public static TableSchema.TableColumn IdKqColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[0];
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x00074BA4 File Offset: 0x00072DA4
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[1];
			}
		}

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x00074BC8 File Offset: 0x00072DC8
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[2];
			}
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x00074BEC File Offset: 0x00072DEC
		public static TableSchema.TableColumn MaChidinhColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[3];
			}
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x00074C10 File Offset: 0x00072E10
		public static TableSchema.TableColumn MaBenhphamColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[4];
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x00074C34 File Offset: 0x00072E34
		public static TableSchema.TableColumn IdChidinhColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[5];
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x06001E28 RID: 7720 RVA: 0x00074C58 File Offset: 0x00072E58
		public static TableSchema.TableColumn IdChitietchidinhColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[6];
			}
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x06001E29 RID: 7721 RVA: 0x00074C7C File Offset: 0x00072E7C
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[7];
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x06001E2A RID: 7722 RVA: 0x00074CA0 File Offset: 0x00072EA0
		public static TableSchema.TableColumn IdDichvuchitietColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[8];
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06001E2B RID: 7723 RVA: 0x00074CC4 File Offset: 0x00072EC4
		public static TableSchema.TableColumn IdLabColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[9];
			}
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x00074CE8 File Offset: 0x00072EE8
		public static TableSchema.TableColumn IdChitietLabColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[10];
			}
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x00074D0C File Offset: 0x00072F0C
		public static TableSchema.TableColumn BarcodeColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[11];
			}
		}

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x00074D30 File Offset: 0x00072F30
		public static TableSchema.TableColumn SttInColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[12];
			}
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x00074D54 File Offset: 0x00072F54
		public static TableSchema.TableColumn KetQuaColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[13];
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06001E30 RID: 7728 RVA: 0x00074D78 File Offset: 0x00072F78
		public static TableSchema.TableColumn BtNuColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[14];
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06001E31 RID: 7729 RVA: 0x00074D9C File Offset: 0x00072F9C
		public static TableSchema.TableColumn BtNamColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[15];
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x00074DC0 File Offset: 0x00072FC0
		public static TableSchema.TableColumn TenDonvitinhColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[16];
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x00074DE4 File Offset: 0x00072FE4
		public static TableSchema.TableColumn TenThongsoColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[17];
			}
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x00074E08 File Offset: 0x00073008
		public static TableSchema.TableColumn TenKqColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[18];
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x00074E2C File Offset: 0x0007302C
		public static TableSchema.TableColumn LoaiKqColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[19];
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06001E36 RID: 7734 RVA: 0x00074E50 File Offset: 0x00073050
		public static TableSchema.TableColumn ChophepHienthiColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[20];
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06001E37 RID: 7735 RVA: 0x00074E74 File Offset: 0x00073074
		public static TableSchema.TableColumn ChophepInColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[21];
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x00074E98 File Offset: 0x00073098
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[22];
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x00074EBC File Offset: 0x000730BC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[23];
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x00074EE0 File Offset: 0x000730E0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[24];
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06001E3B RID: 7739 RVA: 0x00074F04 File Offset: 0x00073104
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[25];
			}
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x00074F28 File Offset: 0x00073128
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[26];
			}
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x00074F4C File Offset: 0x0007314C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[27];
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x00074F70 File Offset: 0x00073170
		public static TableSchema.TableColumn NguoiXacnhanColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[28];
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06001E3F RID: 7743 RVA: 0x00074F94 File Offset: 0x00073194
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[29];
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x00074FB8 File Offset: 0x000731B8
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[30];
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x00074FDC File Offset: 0x000731DC
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[31];
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x00075000 File Offset: 0x00073200
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[32];
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06001E43 RID: 7747 RVA: 0x00075024 File Offset: 0x00073224
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbKetquaCl.Schema.Columns[33];
			}
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x00075048 File Offset: 0x00073248
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x00075060 File Offset: 0x00073260
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x00075078 File Offset: 0x00073278
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x00075080 File Offset: 0x00073280
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x00075089 File Offset: 0x00073289
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x00075092 File Offset: 0x00073292
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x0007509C File Offset: 0x0007329C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x000750B4 File Offset: 0x000732B4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x000750CC File Offset: 0x000732CC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x000750E4 File Offset: 0x000732E4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x000750FC File Offset: 0x000732FC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x00075114 File Offset: 0x00073314
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x0007512B File Offset: 0x0007332B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x00075133 File Offset: 0x00073333
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x0007513B File Offset: 0x0007333B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x00075144 File Offset: 0x00073344
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x0007515C File Offset: 0x0007335C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x00075174 File Offset: 0x00073374
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x0007518C File Offset: 0x0007338C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x000751A3 File Offset: 0x000733A3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x000751B0 File Offset: 0x000733B0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x000751C8 File Offset: 0x000733C8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x000751E0 File Offset: 0x000733E0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x000751F8 File Offset: 0x000733F8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x00075210 File Offset: 0x00073410
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x00075228 File Offset: 0x00073428
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x00075234 File Offset: 0x00073434
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x0007524B File Offset: 0x0007344B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x00075254 File Offset: 0x00073454
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x00075260 File Offset: 0x00073460
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x00075277 File Offset: 0x00073477
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x0007527F File Offset: 0x0007347F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x00075287 File Offset: 0x00073487
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x00075290 File Offset: 0x00073490
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x000752A7 File Offset: 0x000734A7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x000752B0 File Offset: 0x000734B0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x000752C7 File Offset: 0x000734C7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x000752D0 File Offset: 0x000734D0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x000752E8 File Offset: 0x000734E8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x00075300 File Offset: 0x00073500
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000DC RID: 220
		public struct Columns
		{
			// Token: 0x040006AA RID: 1706
			public static string IdKq = "id_kq";

			// Token: 0x040006AB RID: 1707
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040006AC RID: 1708
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040006AD RID: 1709
			public static string MaChidinh = "ma_chidinh";

			// Token: 0x040006AE RID: 1710
			public static string MaBenhpham = "ma_benhpham";

			// Token: 0x040006AF RID: 1711
			public static string IdChidinh = "id_chidinh";

			// Token: 0x040006B0 RID: 1712
			public static string IdChitietchidinh = "id_chitietchidinh";

			// Token: 0x040006B1 RID: 1713
			public static string IdDichvu = "id_dichvu";

			// Token: 0x040006B2 RID: 1714
			public static string IdDichvuchitiet = "id_dichvuchitiet";

			// Token: 0x040006B3 RID: 1715
			public static string IdLab = "id_lab";

			// Token: 0x040006B4 RID: 1716
			public static string IdChitietLab = "id_chitiet_lab";

			// Token: 0x040006B5 RID: 1717
			public static string Barcode = "barcode";

			// Token: 0x040006B6 RID: 1718
			public static string SttIn = "stt_in";

			// Token: 0x040006B7 RID: 1719
			public static string KetQua = "ket_qua";

			// Token: 0x040006B8 RID: 1720
			public static string BtNu = "bt_nu";

			// Token: 0x040006B9 RID: 1721
			public static string BtNam = "bt_nam";

			// Token: 0x040006BA RID: 1722
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x040006BB RID: 1723
			public static string TenThongso = "ten_thongso";

			// Token: 0x040006BC RID: 1724
			public static string TenKq = "ten_kq";

			// Token: 0x040006BD RID: 1725
			public static string LoaiKq = "loai_kq";

			// Token: 0x040006BE RID: 1726
			public static string ChophepHienthi = "chophep_hienthi";

			// Token: 0x040006BF RID: 1727
			public static string ChophepIn = "chophep_in";

			// Token: 0x040006C0 RID: 1728
			public static string MotaThem = "mota_them";

			// Token: 0x040006C1 RID: 1729
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040006C2 RID: 1730
			public static string NgayTao = "ngay_tao";

			// Token: 0x040006C3 RID: 1731
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040006C4 RID: 1732
			public static string NgaySua = "ngay_sua";

			// Token: 0x040006C5 RID: 1733
			public static string TrangThai = "trang_thai";

			// Token: 0x040006C6 RID: 1734
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x040006C7 RID: 1735
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x040006C8 RID: 1736
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040006C9 RID: 1737
			public static string IpMaysua = "ip_maysua";

			// Token: 0x040006CA RID: 1738
			public static string TenMaytao = "ten_maytao";

			// Token: 0x040006CB RID: 1739
			public static string TenMaysua = "ten_maysua";
		}
	}
}
