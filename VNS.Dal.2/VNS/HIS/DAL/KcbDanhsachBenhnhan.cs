using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000CB RID: 203
	[Serializable]
	public class KcbDanhsachBenhnhan : ActiveRecord<KcbDanhsachBenhnhan>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001AB4 RID: 6836 RVA: 0x00065C98 File Offset: 0x00063E98
		public KcbDanhsachBenhnhan()
		{
			KcbDanhsachBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x00065CB7 File Offset: 0x00063EB7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x00065CC4 File Offset: 0x00063EC4
		public KcbDanhsachBenhnhan(bool useDatabaseDefaults)
		{
			KcbDanhsachBenhnhan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x00065CF6 File Offset: 0x00063EF6
		public KcbDanhsachBenhnhan(object keyID)
		{
			KcbDanhsachBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x00065D16 File Offset: 0x00063F16
		public KcbDanhsachBenhnhan(string columnName, object columnValue)
		{
			KcbDanhsachBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00065D37 File Offset: 0x00063F37
		protected static void SetSQLProps()
		{
			KcbDanhsachBenhnhan.GetTableSchema();
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x00065D40 File Offset: 0x00063F40
		public static Query CreateQuery()
		{
			return new Query(KcbDanhsachBenhnhan.Schema);
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06001ABB RID: 6843 RVA: 0x00065D5C File Offset: 0x00063F5C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbDanhsachBenhnhan>.BaseSchema == null)
				{
					KcbDanhsachBenhnhan.SetSQLProps();
				}
				return RecordBase<KcbDanhsachBenhnhan>.BaseSchema;
			}
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x00065D88 File Offset: 0x00063F88
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbDanhsachBenhnhan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_danhsach_benhnhan", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_benhnhan";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = true;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = true;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "kcb_danhsach_benhnhan";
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
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "dia_chi";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 200;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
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
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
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
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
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
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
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
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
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
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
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
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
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
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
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
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "CMT";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 30;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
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
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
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
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "email";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 50;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ngay_tiepdon";
				tableColumn16.DataType = DbType.DateTime;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "(getdate())";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nguoi_tiepdon";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = false;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "dan_toc";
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
				tableColumn19.ColumnName = "ton_giao";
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
				tableColumn20.ColumnName = "ngay_sua";
				tableColumn20.DataType = DbType.DateTime;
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
				tableColumn21.ColumnName = "ngay_tao";
				tableColumn21.DataType = DbType.DateTime;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "(getdate())";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "nguoi_sua";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 50;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "nguoi_tao";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 50;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "diachi_bhyt";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 500;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "nguon_goc";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 10;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "kieu_benhnhan";
				tableColumn26.DataType = DbType.Byte;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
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
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "ip_maytao";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 30;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ip_maysua";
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
				tableColumn30.ColumnName = "ten_maytao";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 100;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "ten_maysua";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 100;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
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
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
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
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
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
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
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
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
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
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "LastActionName";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 100;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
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
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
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
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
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
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				RecordBase<KcbDanhsachBenhnhan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_danhsach_benhnhan", table);
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x00067178 File Offset: 0x00065378
		// (set) Token: 0x06001ABE RID: 6846 RVA: 0x00067195 File Offset: 0x00065395
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbDanhsachBenhnhan.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06001ABF RID: 6847 RVA: 0x000671AC File Offset: 0x000653AC
		// (set) Token: 0x06001AC0 RID: 6848 RVA: 0x000671C9 File Offset: 0x000653C9
		[XmlAttribute("TenBenhnhan")]
		[Bindable(true)]
		public string TenBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.TenBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.TenBenhnhan, value);
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x000671DC File Offset: 0x000653DC
		// (set) Token: 0x06001AC2 RID: 6850 RVA: 0x000671F9 File Offset: 0x000653F9
		[XmlAttribute("DiaChi")]
		[Bindable(true)]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.DiaChi, value);
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x0006720C File Offset: 0x0006540C
		// (set) Token: 0x06001AC4 RID: 6852 RVA: 0x00067229 File Offset: 0x00065429
		[Bindable(true)]
		[XmlAttribute("MaTinhThanhpho")]
		public string MaTinhThanhpho
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.MaTinhThanhpho);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.MaTinhThanhpho, value);
			}
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x0006723C File Offset: 0x0006543C
		// (set) Token: 0x06001AC6 RID: 6854 RVA: 0x00067259 File Offset: 0x00065459
		[XmlAttribute("MaQuanhuyen")]
		[Bindable(true)]
		public string MaQuanhuyen
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.MaQuanhuyen);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.MaQuanhuyen, value);
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x0006726C File Offset: 0x0006546C
		// (set) Token: 0x06001AC8 RID: 6856 RVA: 0x00067289 File Offset: 0x00065489
		[Bindable(true)]
		[XmlAttribute("NgaySinh")]
		public DateTime? NgaySinh
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDanhsachBenhnhan.Columns.NgaySinh);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.NgaySinh, value);
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x000672A0 File Offset: 0x000654A0
		// (set) Token: 0x06001ACA RID: 6858 RVA: 0x000672BD File Offset: 0x000654BD
		[Bindable(true)]
		[XmlAttribute("NamSinh")]
		public short? NamSinh
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDanhsachBenhnhan.Columns.NamSinh);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.NamSinh, value);
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06001ACB RID: 6859 RVA: 0x000672D4 File Offset: 0x000654D4
		// (set) Token: 0x06001ACC RID: 6860 RVA: 0x000672F1 File Offset: 0x000654F1
		[Bindable(true)]
		[XmlAttribute("IdGioitinh")]
		public byte? IdGioitinh
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDanhsachBenhnhan.Columns.IdGioitinh);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.IdGioitinh, value);
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06001ACD RID: 6861 RVA: 0x00067308 File Offset: 0x00065508
		// (set) Token: 0x06001ACE RID: 6862 RVA: 0x00067325 File Offset: 0x00065525
		[Bindable(true)]
		[XmlAttribute("GioiTinh")]
		public string GioiTinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.GioiTinh);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.GioiTinh, value);
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x00067338 File Offset: 0x00065538
		// (set) Token: 0x06001AD0 RID: 6864 RVA: 0x00067355 File Offset: 0x00065555
		[XmlAttribute("NgheNghiep")]
		[Bindable(true)]
		public string NgheNghiep
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.NgheNghiep);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.NgheNghiep, value);
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x00067368 File Offset: 0x00065568
		// (set) Token: 0x06001AD2 RID: 6866 RVA: 0x00067385 File Offset: 0x00065585
		[XmlAttribute("CoQuan")]
		[Bindable(true)]
		public string CoQuan
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.CoQuan);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.CoQuan, value);
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06001AD3 RID: 6867 RVA: 0x00067398 File Offset: 0x00065598
		// (set) Token: 0x06001AD4 RID: 6868 RVA: 0x000673B5 File Offset: 0x000655B5
		[Bindable(true)]
		[XmlAttribute("Cmt")]
		public string Cmt
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.Cmt);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.Cmt, value);
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06001AD5 RID: 6869 RVA: 0x000673C8 File Offset: 0x000655C8
		// (set) Token: 0x06001AD6 RID: 6870 RVA: 0x000673E5 File Offset: 0x000655E5
		[XmlAttribute("MaQuocgia")]
		[Bindable(true)]
		public short? MaQuocgia
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDanhsachBenhnhan.Columns.MaQuocgia);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.MaQuocgia, value);
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x000673FC File Offset: 0x000655FC
		// (set) Token: 0x06001AD8 RID: 6872 RVA: 0x00067419 File Offset: 0x00065619
		[XmlAttribute("DienThoai")]
		[Bindable(true)]
		public string DienThoai
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.DienThoai);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.DienThoai, value);
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06001AD9 RID: 6873 RVA: 0x0006742C File Offset: 0x0006562C
		// (set) Token: 0x06001ADA RID: 6874 RVA: 0x00067449 File Offset: 0x00065649
		[Bindable(true)]
		[XmlAttribute("Email")]
		public string Email
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.Email);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.Email, value);
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06001ADB RID: 6875 RVA: 0x0006745C File Offset: 0x0006565C
		// (set) Token: 0x06001ADC RID: 6876 RVA: 0x00067479 File Offset: 0x00065679
		[Bindable(true)]
		[XmlAttribute("NgayTiepdon")]
		public DateTime NgayTiepdon
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbDanhsachBenhnhan.Columns.NgayTiepdon);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.NgayTiepdon, value);
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x00067490 File Offset: 0x00065690
		// (set) Token: 0x06001ADE RID: 6878 RVA: 0x000674AD File Offset: 0x000656AD
		[Bindable(true)]
		[XmlAttribute("NguoiTiepdon")]
		public string NguoiTiepdon
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.NguoiTiepdon);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.NguoiTiepdon, value);
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06001ADF RID: 6879 RVA: 0x000674C0 File Offset: 0x000656C0
		// (set) Token: 0x06001AE0 RID: 6880 RVA: 0x000674DD File Offset: 0x000656DD
		[Bindable(true)]
		[XmlAttribute("DanToc")]
		public string DanToc
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.DanToc);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.DanToc, value);
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06001AE1 RID: 6881 RVA: 0x000674F0 File Offset: 0x000656F0
		// (set) Token: 0x06001AE2 RID: 6882 RVA: 0x0006750D File Offset: 0x0006570D
		[XmlAttribute("TonGiao")]
		[Bindable(true)]
		public string TonGiao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.TonGiao);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.TonGiao, value);
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x00067520 File Offset: 0x00065720
		// (set) Token: 0x06001AE4 RID: 6884 RVA: 0x0006753D File Offset: 0x0006573D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDanhsachBenhnhan.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x00067554 File Offset: 0x00065754
		// (set) Token: 0x06001AE6 RID: 6886 RVA: 0x00067571 File Offset: 0x00065771
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDanhsachBenhnhan.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x00067588 File Offset: 0x00065788
		// (set) Token: 0x06001AE8 RID: 6888 RVA: 0x000675A5 File Offset: 0x000657A5
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x000675B8 File Offset: 0x000657B8
		// (set) Token: 0x06001AEA RID: 6890 RVA: 0x000675D5 File Offset: 0x000657D5
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x000675E8 File Offset: 0x000657E8
		// (set) Token: 0x06001AEC RID: 6892 RVA: 0x00067605 File Offset: 0x00065805
		[Bindable(true)]
		[XmlAttribute("DiachiBhyt")]
		public string DiachiBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.DiachiBhyt);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.DiachiBhyt, value);
			}
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x00067618 File Offset: 0x00065818
		// (set) Token: 0x06001AEE RID: 6894 RVA: 0x00067635 File Offset: 0x00065835
		[XmlAttribute("NguonGoc")]
		[Bindable(true)]
		public string NguonGoc
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.NguonGoc);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.NguonGoc, value);
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06001AEF RID: 6895 RVA: 0x00067648 File Offset: 0x00065848
		// (set) Token: 0x06001AF0 RID: 6896 RVA: 0x00067665 File Offset: 0x00065865
		[Bindable(true)]
		[XmlAttribute("KieuBenhnhan")]
		public byte? KieuBenhnhan
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDanhsachBenhnhan.Columns.KieuBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.KieuBenhnhan, value);
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x0006767C File Offset: 0x0006587C
		// (set) Token: 0x06001AF2 RID: 6898 RVA: 0x00067699 File Offset: 0x00065899
		[XmlAttribute("MacDinh")]
		[Bindable(true)]
		public byte? MacDinh
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDanhsachBenhnhan.Columns.MacDinh);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.MacDinh, value);
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x000676B0 File Offset: 0x000658B0
		// (set) Token: 0x06001AF4 RID: 6900 RVA: 0x000676CD File Offset: 0x000658CD
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x000676E0 File Offset: 0x000658E0
		// (set) Token: 0x06001AF6 RID: 6902 RVA: 0x000676FD File Offset: 0x000658FD
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.IpMaysua, value);
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x00067710 File Offset: 0x00065910
		// (set) Token: 0x06001AF8 RID: 6904 RVA: 0x0006772D File Offset: 0x0006592D
		[XmlAttribute("TenMaytao")]
		[Bindable(true)]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.TenMaytao, value);
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x00067740 File Offset: 0x00065940
		// (set) Token: 0x06001AFA RID: 6906 RVA: 0x0006775D File Offset: 0x0006595D
		[Bindable(true)]
		[XmlAttribute("TenMaysua")]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.TenMaysua, value);
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x00067770 File Offset: 0x00065970
		// (set) Token: 0x06001AFC RID: 6908 RVA: 0x0006778D File Offset: 0x0006598D
		[XmlAttribute("DiachiLienhe")]
		[Bindable(true)]
		public string DiachiLienhe
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.DiachiLienhe);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.DiachiLienhe, value);
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x000677A0 File Offset: 0x000659A0
		// (set) Token: 0x06001AFE RID: 6910 RVA: 0x000677BD File Offset: 0x000659BD
		[XmlAttribute("DienthoaiLienhe")]
		[Bindable(true)]
		public string DienthoaiLienhe
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.DienthoaiLienhe);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.DienthoaiLienhe, value);
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x000677D0 File Offset: 0x000659D0
		// (set) Token: 0x06001B00 RID: 6912 RVA: 0x000677ED File Offset: 0x000659ED
		[XmlAttribute("Fax")]
		[Bindable(true)]
		public string Fax
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.Fax);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.Fax, value);
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x00067800 File Offset: 0x00065A00
		// (set) Token: 0x06001B02 RID: 6914 RVA: 0x0006781D File Offset: 0x00065A1D
		[XmlAttribute("NguoiLienhe")]
		[Bindable(true)]
		public string NguoiLienhe
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.NguoiLienhe);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.NguoiLienhe, value);
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x00067830 File Offset: 0x00065A30
		// (set) Token: 0x06001B04 RID: 6916 RVA: 0x0006784D File Offset: 0x00065A4D
		[XmlAttribute("SoTiemchungQg")]
		[Bindable(true)]
		public string SoTiemchungQg
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.SoTiemchungQg);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.SoTiemchungQg, value);
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x00067860 File Offset: 0x00065A60
		// (set) Token: 0x06001B06 RID: 6918 RVA: 0x0006787D File Offset: 0x00065A7D
		[Bindable(true)]
		[XmlAttribute("LastActionName")]
		public string LastActionName
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.LastActionName);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.LastActionName, value);
			}
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06001B07 RID: 6919 RVA: 0x00067890 File Offset: 0x00065A90
		// (set) Token: 0x06001B08 RID: 6920 RVA: 0x000678AD File Offset: 0x00065AAD
		[Bindable(true)]
		[XmlAttribute("ChucVu")]
		public string ChucVu
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.ChucVu);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.ChucVu, value);
			}
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06001B09 RID: 6921 RVA: 0x000678C0 File Offset: 0x00065AC0
		// (set) Token: 0x06001B0A RID: 6922 RVA: 0x000678DD File Offset: 0x00065ADD
		[Bindable(true)]
		[XmlAttribute("MaBenhnhan")]
		public string MaBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.MaBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.MaBenhnhan, value);
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06001B0B RID: 6923 RVA: 0x000678F0 File Offset: 0x00065AF0
		// (set) Token: 0x06001B0C RID: 6924 RVA: 0x0006790D File Offset: 0x00065B0D
		[Bindable(true)]
		[XmlAttribute("SoLo")]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(KcbDanhsachBenhnhan.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(KcbDanhsachBenhnhan.Columns.SoLo, value);
			}
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x0006791D File Offset: 0x00065B1D
		protected override void SetPrimaryKey(object oValue)
		{
			base.SetPrimaryKey(oValue);
			this.SetPKValues();
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x00067930 File Offset: 0x00065B30
		public KcbDanhsachBenhnhanCollection ChildKcbDanhsachBenhnhanRecords()
		{
			return new KcbDanhsachBenhnhanCollection().Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan, this.IdBenhnhan).Load();
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x00067964 File Offset: 0x00065B64
		// (set) Token: 0x06001B10 RID: 6928 RVA: 0x00067981 File Offset: 0x00065B81
		public KcbDanhsachBenhnhan ParentKcbDanhsachBenhnhan
		{
			get
			{
				return ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue("id_benhnhan", value.IdBenhnhan);
			}
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x0006799C File Offset: 0x00065B9C
		public static void Insert(string varTenBenhnhan, string varDiaChi, string varMaTinhThanhpho, string varMaQuanhuyen, DateTime? varNgaySinh, short? varNamSinh, byte? varIdGioitinh, string varGioiTinh, string varNgheNghiep, string varCoQuan, string varCmt, short? varMaQuocgia, string varDienThoai, string varEmail, DateTime varNgayTiepdon, string varNguoiTiepdon, string varDanToc, string varTonGiao, DateTime? varNgaySua, DateTime? varNgayTao, string varNguoiSua, string varNguoiTao, string varDiachiBhyt, string varNguonGoc, byte? varKieuBenhnhan, byte? varMacDinh, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varDiachiLienhe, string varDienthoaiLienhe, string varFax, string varNguoiLienhe, string varSoTiemchungQg, string varLastActionName, string varChucVu, string varMaBenhnhan, string varSoLo)
		{
			KcbDanhsachBenhnhan kcbDanhsachBenhnhan = new KcbDanhsachBenhnhan();
			kcbDanhsachBenhnhan.TenBenhnhan = varTenBenhnhan;
			kcbDanhsachBenhnhan.DiaChi = varDiaChi;
			kcbDanhsachBenhnhan.MaTinhThanhpho = varMaTinhThanhpho;
			kcbDanhsachBenhnhan.MaQuanhuyen = varMaQuanhuyen;
			kcbDanhsachBenhnhan.NgaySinh = varNgaySinh;
			kcbDanhsachBenhnhan.NamSinh = varNamSinh;
			kcbDanhsachBenhnhan.IdGioitinh = varIdGioitinh;
			kcbDanhsachBenhnhan.GioiTinh = varGioiTinh;
			kcbDanhsachBenhnhan.NgheNghiep = varNgheNghiep;
			kcbDanhsachBenhnhan.CoQuan = varCoQuan;
			kcbDanhsachBenhnhan.Cmt = varCmt;
			kcbDanhsachBenhnhan.MaQuocgia = varMaQuocgia;
			kcbDanhsachBenhnhan.DienThoai = varDienThoai;
			kcbDanhsachBenhnhan.Email = varEmail;
			kcbDanhsachBenhnhan.NgayTiepdon = varNgayTiepdon;
			kcbDanhsachBenhnhan.NguoiTiepdon = varNguoiTiepdon;
			kcbDanhsachBenhnhan.DanToc = varDanToc;
			kcbDanhsachBenhnhan.TonGiao = varTonGiao;
			kcbDanhsachBenhnhan.NgaySua = varNgaySua;
			kcbDanhsachBenhnhan.NgayTao = varNgayTao;
			kcbDanhsachBenhnhan.NguoiSua = varNguoiSua;
			kcbDanhsachBenhnhan.NguoiTao = varNguoiTao;
			kcbDanhsachBenhnhan.DiachiBhyt = varDiachiBhyt;
			kcbDanhsachBenhnhan.NguonGoc = varNguonGoc;
			kcbDanhsachBenhnhan.KieuBenhnhan = varKieuBenhnhan;
			kcbDanhsachBenhnhan.MacDinh = varMacDinh;
			kcbDanhsachBenhnhan.IpMaytao = varIpMaytao;
			kcbDanhsachBenhnhan.IpMaysua = varIpMaysua;
			kcbDanhsachBenhnhan.TenMaytao = varTenMaytao;
			kcbDanhsachBenhnhan.TenMaysua = varTenMaysua;
			kcbDanhsachBenhnhan.DiachiLienhe = varDiachiLienhe;
			kcbDanhsachBenhnhan.DienthoaiLienhe = varDienthoaiLienhe;
			kcbDanhsachBenhnhan.Fax = varFax;
			kcbDanhsachBenhnhan.NguoiLienhe = varNguoiLienhe;
			kcbDanhsachBenhnhan.SoTiemchungQg = varSoTiemchungQg;
			kcbDanhsachBenhnhan.LastActionName = varLastActionName;
			kcbDanhsachBenhnhan.ChucVu = varChucVu;
			kcbDanhsachBenhnhan.MaBenhnhan = varMaBenhnhan;
			kcbDanhsachBenhnhan.SoLo = varSoLo;
			if (HttpContext.Current != null)
			{
				kcbDanhsachBenhnhan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDanhsachBenhnhan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x00067B4C File Offset: 0x00065D4C
		public static void Update(long varIdBenhnhan, string varTenBenhnhan, string varDiaChi, string varMaTinhThanhpho, string varMaQuanhuyen, DateTime? varNgaySinh, short? varNamSinh, byte? varIdGioitinh, string varGioiTinh, string varNgheNghiep, string varCoQuan, string varCmt, short? varMaQuocgia, string varDienThoai, string varEmail, DateTime varNgayTiepdon, string varNguoiTiepdon, string varDanToc, string varTonGiao, DateTime? varNgaySua, DateTime? varNgayTao, string varNguoiSua, string varNguoiTao, string varDiachiBhyt, string varNguonGoc, byte? varKieuBenhnhan, byte? varMacDinh, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varDiachiLienhe, string varDienthoaiLienhe, string varFax, string varNguoiLienhe, string varSoTiemchungQg, string varLastActionName, string varChucVu, string varMaBenhnhan, string varSoLo)
		{
			KcbDanhsachBenhnhan kcbDanhsachBenhnhan = new KcbDanhsachBenhnhan();
			kcbDanhsachBenhnhan.IdBenhnhan = varIdBenhnhan;
			kcbDanhsachBenhnhan.TenBenhnhan = varTenBenhnhan;
			kcbDanhsachBenhnhan.DiaChi = varDiaChi;
			kcbDanhsachBenhnhan.MaTinhThanhpho = varMaTinhThanhpho;
			kcbDanhsachBenhnhan.MaQuanhuyen = varMaQuanhuyen;
			kcbDanhsachBenhnhan.NgaySinh = varNgaySinh;
			kcbDanhsachBenhnhan.NamSinh = varNamSinh;
			kcbDanhsachBenhnhan.IdGioitinh = varIdGioitinh;
			kcbDanhsachBenhnhan.GioiTinh = varGioiTinh;
			kcbDanhsachBenhnhan.NgheNghiep = varNgheNghiep;
			kcbDanhsachBenhnhan.CoQuan = varCoQuan;
			kcbDanhsachBenhnhan.Cmt = varCmt;
			kcbDanhsachBenhnhan.MaQuocgia = varMaQuocgia;
			kcbDanhsachBenhnhan.DienThoai = varDienThoai;
			kcbDanhsachBenhnhan.Email = varEmail;
			kcbDanhsachBenhnhan.NgayTiepdon = varNgayTiepdon;
			kcbDanhsachBenhnhan.NguoiTiepdon = varNguoiTiepdon;
			kcbDanhsachBenhnhan.DanToc = varDanToc;
			kcbDanhsachBenhnhan.TonGiao = varTonGiao;
			kcbDanhsachBenhnhan.NgaySua = varNgaySua;
			kcbDanhsachBenhnhan.NgayTao = varNgayTao;
			kcbDanhsachBenhnhan.NguoiSua = varNguoiSua;
			kcbDanhsachBenhnhan.NguoiTao = varNguoiTao;
			kcbDanhsachBenhnhan.DiachiBhyt = varDiachiBhyt;
			kcbDanhsachBenhnhan.NguonGoc = varNguonGoc;
			kcbDanhsachBenhnhan.KieuBenhnhan = varKieuBenhnhan;
			kcbDanhsachBenhnhan.MacDinh = varMacDinh;
			kcbDanhsachBenhnhan.IpMaytao = varIpMaytao;
			kcbDanhsachBenhnhan.IpMaysua = varIpMaysua;
			kcbDanhsachBenhnhan.TenMaytao = varTenMaytao;
			kcbDanhsachBenhnhan.TenMaysua = varTenMaysua;
			kcbDanhsachBenhnhan.DiachiLienhe = varDiachiLienhe;
			kcbDanhsachBenhnhan.DienthoaiLienhe = varDienthoaiLienhe;
			kcbDanhsachBenhnhan.Fax = varFax;
			kcbDanhsachBenhnhan.NguoiLienhe = varNguoiLienhe;
			kcbDanhsachBenhnhan.SoTiemchungQg = varSoTiemchungQg;
			kcbDanhsachBenhnhan.LastActionName = varLastActionName;
			kcbDanhsachBenhnhan.ChucVu = varChucVu;
			kcbDanhsachBenhnhan.MaBenhnhan = varMaBenhnhan;
			kcbDanhsachBenhnhan.SoLo = varSoLo;
			kcbDanhsachBenhnhan.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbDanhsachBenhnhan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDanhsachBenhnhan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06001B13 RID: 6931 RVA: 0x00067D0C File Offset: 0x00065F0C
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[0];
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06001B14 RID: 6932 RVA: 0x00067D30 File Offset: 0x00065F30
		public static TableSchema.TableColumn TenBenhnhanColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[1];
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06001B15 RID: 6933 RVA: 0x00067D54 File Offset: 0x00065F54
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[2];
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x00067D78 File Offset: 0x00065F78
		public static TableSchema.TableColumn MaTinhThanhphoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[3];
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x00067D9C File Offset: 0x00065F9C
		public static TableSchema.TableColumn MaQuanhuyenColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[4];
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x00067DC0 File Offset: 0x00065FC0
		public static TableSchema.TableColumn NgaySinhColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[5];
			}
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x00067DE4 File Offset: 0x00065FE4
		public static TableSchema.TableColumn NamSinhColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[6];
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06001B1A RID: 6938 RVA: 0x00067E08 File Offset: 0x00066008
		public static TableSchema.TableColumn IdGioitinhColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[7];
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x00067E2C File Offset: 0x0006602C
		public static TableSchema.TableColumn GioiTinhColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[8];
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06001B1C RID: 6940 RVA: 0x00067E50 File Offset: 0x00066050
		public static TableSchema.TableColumn NgheNghiepColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[9];
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06001B1D RID: 6941 RVA: 0x00067E74 File Offset: 0x00066074
		public static TableSchema.TableColumn CoQuanColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[10];
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x00067E98 File Offset: 0x00066098
		public static TableSchema.TableColumn CmtColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[11];
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06001B1F RID: 6943 RVA: 0x00067EBC File Offset: 0x000660BC
		public static TableSchema.TableColumn MaQuocgiaColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[12];
			}
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x00067EE0 File Offset: 0x000660E0
		public static TableSchema.TableColumn DienThoaiColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[13];
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06001B21 RID: 6945 RVA: 0x00067F04 File Offset: 0x00066104
		public static TableSchema.TableColumn EmailColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[14];
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x00067F28 File Offset: 0x00066128
		public static TableSchema.TableColumn NgayTiepdonColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[15];
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06001B23 RID: 6947 RVA: 0x00067F4C File Offset: 0x0006614C
		public static TableSchema.TableColumn NguoiTiepdonColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[16];
			}
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06001B24 RID: 6948 RVA: 0x00067F70 File Offset: 0x00066170
		public static TableSchema.TableColumn DanTocColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[17];
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06001B25 RID: 6949 RVA: 0x00067F94 File Offset: 0x00066194
		public static TableSchema.TableColumn TonGiaoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[18];
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x00067FB8 File Offset: 0x000661B8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[19];
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06001B27 RID: 6951 RVA: 0x00067FDC File Offset: 0x000661DC
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[20];
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06001B28 RID: 6952 RVA: 0x00068000 File Offset: 0x00066200
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[21];
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06001B29 RID: 6953 RVA: 0x00068024 File Offset: 0x00066224
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[22];
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06001B2A RID: 6954 RVA: 0x00068048 File Offset: 0x00066248
		public static TableSchema.TableColumn DiachiBhytColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[23];
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06001B2B RID: 6955 RVA: 0x0006806C File Offset: 0x0006626C
		public static TableSchema.TableColumn NguonGocColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[24];
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06001B2C RID: 6956 RVA: 0x00068090 File Offset: 0x00066290
		public static TableSchema.TableColumn KieuBenhnhanColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[25];
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06001B2D RID: 6957 RVA: 0x000680B4 File Offset: 0x000662B4
		public static TableSchema.TableColumn MacDinhColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[26];
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06001B2E RID: 6958 RVA: 0x000680D8 File Offset: 0x000662D8
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[27];
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06001B2F RID: 6959 RVA: 0x000680FC File Offset: 0x000662FC
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[28];
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06001B30 RID: 6960 RVA: 0x00068120 File Offset: 0x00066320
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[29];
			}
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06001B31 RID: 6961 RVA: 0x00068144 File Offset: 0x00066344
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[30];
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06001B32 RID: 6962 RVA: 0x00068168 File Offset: 0x00066368
		public static TableSchema.TableColumn DiachiLienheColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[31];
			}
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x0006818C File Offset: 0x0006638C
		public static TableSchema.TableColumn DienthoaiLienheColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[32];
			}
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x000681B0 File Offset: 0x000663B0
		public static TableSchema.TableColumn FaxColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[33];
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x000681D4 File Offset: 0x000663D4
		public static TableSchema.TableColumn NguoiLienheColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[34];
			}
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06001B36 RID: 6966 RVA: 0x000681F8 File Offset: 0x000663F8
		public static TableSchema.TableColumn SoTiemchungQgColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[35];
			}
		}

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06001B37 RID: 6967 RVA: 0x0006821C File Offset: 0x0006641C
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[36];
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06001B38 RID: 6968 RVA: 0x00068240 File Offset: 0x00066440
		public static TableSchema.TableColumn ChucVuColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[37];
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06001B39 RID: 6969 RVA: 0x00068264 File Offset: 0x00066464
		public static TableSchema.TableColumn MaBenhnhanColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[38];
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06001B3A RID: 6970 RVA: 0x00068288 File Offset: 0x00066488
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[39];
			}
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x000682AB File Offset: 0x000664AB
		public void SetPKValues()
		{
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x000682AE File Offset: 0x000664AE
		public void DeepSave()
		{
			base.Save();
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x000682B8 File Offset: 0x000664B8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x000682D0 File Offset: 0x000664D0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x000682E8 File Offset: 0x000664E8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x000682F0 File Offset: 0x000664F0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x000682F9 File Offset: 0x000664F9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x00068302 File Offset: 0x00066502
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x0006830C File Offset: 0x0006650C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x00068324 File Offset: 0x00066524
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x0006833C File Offset: 0x0006653C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x00068354 File Offset: 0x00066554
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x0006836C File Offset: 0x0006656C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x00068384 File Offset: 0x00066584
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x0006839B File Offset: 0x0006659B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x000683A3 File Offset: 0x000665A3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x000683AB File Offset: 0x000665AB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x000683B4 File Offset: 0x000665B4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x000683CC File Offset: 0x000665CC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x000683E4 File Offset: 0x000665E4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x000683FC File Offset: 0x000665FC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x00068413 File Offset: 0x00066613
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x00068420 File Offset: 0x00066620
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x00068438 File Offset: 0x00066638
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x00068450 File Offset: 0x00066650
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x00068468 File Offset: 0x00066668
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x00068480 File Offset: 0x00066680
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x00068498 File Offset: 0x00066698
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x000684A4 File Offset: 0x000666A4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x000684BB File Offset: 0x000666BB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x000684C4 File Offset: 0x000666C4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x000684D0 File Offset: 0x000666D0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x000684E7 File Offset: 0x000666E7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x000684EF File Offset: 0x000666EF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x000684F7 File Offset: 0x000666F7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x00068500 File Offset: 0x00066700
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x00068517 File Offset: 0x00066717
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x00068520 File Offset: 0x00066720
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x00068537 File Offset: 0x00066737
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x00068540 File Offset: 0x00066740
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x00068558 File Offset: 0x00066758
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x00068570 File Offset: 0x00066770
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000CC RID: 204
		public struct Columns
		{
			// Token: 0x040005EE RID: 1518
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040005EF RID: 1519
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x040005F0 RID: 1520
			public static string DiaChi = "dia_chi";

			// Token: 0x040005F1 RID: 1521
			public static string MaTinhThanhpho = "ma_tinh_thanhpho";

			// Token: 0x040005F2 RID: 1522
			public static string MaQuanhuyen = "ma_quanhuyen";

			// Token: 0x040005F3 RID: 1523
			public static string NgaySinh = "ngay_sinh";

			// Token: 0x040005F4 RID: 1524
			public static string NamSinh = "nam_sinh";

			// Token: 0x040005F5 RID: 1525
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x040005F6 RID: 1526
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x040005F7 RID: 1527
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x040005F8 RID: 1528
			public static string CoQuan = "co_quan";

			// Token: 0x040005F9 RID: 1529
			public static string Cmt = "CMT";

			// Token: 0x040005FA RID: 1530
			public static string MaQuocgia = "ma_quocgia";

			// Token: 0x040005FB RID: 1531
			public static string DienThoai = "dien_thoai";

			// Token: 0x040005FC RID: 1532
			public static string Email = "email";

			// Token: 0x040005FD RID: 1533
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x040005FE RID: 1534
			public static string NguoiTiepdon = "nguoi_tiepdon";

			// Token: 0x040005FF RID: 1535
			public static string DanToc = "dan_toc";

			// Token: 0x04000600 RID: 1536
			public static string TonGiao = "ton_giao";

			// Token: 0x04000601 RID: 1537
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000602 RID: 1538
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000603 RID: 1539
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000604 RID: 1540
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000605 RID: 1541
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x04000606 RID: 1542
			public static string NguonGoc = "nguon_goc";

			// Token: 0x04000607 RID: 1543
			public static string KieuBenhnhan = "kieu_benhnhan";

			// Token: 0x04000608 RID: 1544
			public static string MacDinh = "mac_dinh";

			// Token: 0x04000609 RID: 1545
			public static string IpMaytao = "ip_maytao";

			// Token: 0x0400060A RID: 1546
			public static string IpMaysua = "ip_maysua";

			// Token: 0x0400060B RID: 1547
			public static string TenMaytao = "ten_maytao";

			// Token: 0x0400060C RID: 1548
			public static string TenMaysua = "ten_maysua";

			// Token: 0x0400060D RID: 1549
			public static string DiachiLienhe = "diachi_lienhe";

			// Token: 0x0400060E RID: 1550
			public static string DienthoaiLienhe = "dienthoai_lienhe";

			// Token: 0x0400060F RID: 1551
			public static string Fax = "fax";

			// Token: 0x04000610 RID: 1552
			public static string NguoiLienhe = "nguoi_lienhe";

			// Token: 0x04000611 RID: 1553
			public static string SoTiemchungQg = "so_tiemchung_QG";

			// Token: 0x04000612 RID: 1554
			public static string LastActionName = "LastActionName";

			// Token: 0x04000613 RID: 1555
			public static string ChucVu = "chuc_vu";

			// Token: 0x04000614 RID: 1556
			public static string MaBenhnhan = "ma_benhnhan";

			// Token: 0x04000615 RID: 1557
			public static string SoLo = "so_lo";
		}
	}
}
