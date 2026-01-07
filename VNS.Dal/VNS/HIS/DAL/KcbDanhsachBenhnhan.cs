using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200009F RID: 159
	[Serializable]
	public class KcbDanhsachBenhnhan : ActiveRecord<KcbDanhsachBenhnhan>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001376 RID: 4982 RVA: 0x00049000 File Offset: 0x00047200
		public KcbDanhsachBenhnhan()
		{
			KcbDanhsachBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0004901F File Offset: 0x0004721F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x0004902C File Offset: 0x0004722C
		public KcbDanhsachBenhnhan(bool useDatabaseDefaults)
		{
			KcbDanhsachBenhnhan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x0004905E File Offset: 0x0004725E
		public KcbDanhsachBenhnhan(object keyID)
		{
			KcbDanhsachBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x0004907E File Offset: 0x0004727E
		public KcbDanhsachBenhnhan(string columnName, object columnValue)
		{
			KcbDanhsachBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0004909F File Offset: 0x0004729F
		protected static void SetSQLProps()
		{
			KcbDanhsachBenhnhan.GetTableSchema();
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x000490A8 File Offset: 0x000472A8
		public static Query CreateQuery()
		{
			return new Query(KcbDanhsachBenhnhan.Schema);
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x0600137D RID: 4989 RVA: 0x000490C4 File Offset: 0x000472C4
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

		// Token: 0x0600137E RID: 4990 RVA: 0x000490F0 File Offset: 0x000472F0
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
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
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
				RecordBase<KcbDanhsachBenhnhan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_danhsach_benhnhan", table);
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x0004A364 File Offset: 0x00048564
		// (set) Token: 0x06001380 RID: 4992 RVA: 0x0004A381 File Offset: 0x00048581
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

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x0004A398 File Offset: 0x00048598
		// (set) Token: 0x06001382 RID: 4994 RVA: 0x0004A3B5 File Offset: 0x000485B5
		[Bindable(true)]
		[XmlAttribute("TenBenhnhan")]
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

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x0004A3C8 File Offset: 0x000485C8
		// (set) Token: 0x06001384 RID: 4996 RVA: 0x0004A3E5 File Offset: 0x000485E5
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

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x0004A3F8 File Offset: 0x000485F8
		// (set) Token: 0x06001386 RID: 4998 RVA: 0x0004A415 File Offset: 0x00048615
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

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x0004A428 File Offset: 0x00048628
		// (set) Token: 0x06001388 RID: 5000 RVA: 0x0004A445 File Offset: 0x00048645
		[Bindable(true)]
		[XmlAttribute("MaQuanhuyen")]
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

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001389 RID: 5001 RVA: 0x0004A458 File Offset: 0x00048658
		// (set) Token: 0x0600138A RID: 5002 RVA: 0x0004A475 File Offset: 0x00048675
		[XmlAttribute("NgaySinh")]
		[Bindable(true)]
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

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x0004A48C File Offset: 0x0004868C
		// (set) Token: 0x0600138C RID: 5004 RVA: 0x0004A4A9 File Offset: 0x000486A9
		[XmlAttribute("NamSinh")]
		[Bindable(true)]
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

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x0004A4C0 File Offset: 0x000486C0
		// (set) Token: 0x0600138E RID: 5006 RVA: 0x0004A4DD File Offset: 0x000486DD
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

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x0600138F RID: 5007 RVA: 0x0004A4F4 File Offset: 0x000486F4
		// (set) Token: 0x06001390 RID: 5008 RVA: 0x0004A511 File Offset: 0x00048711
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

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06001391 RID: 5009 RVA: 0x0004A524 File Offset: 0x00048724
		// (set) Token: 0x06001392 RID: 5010 RVA: 0x0004A541 File Offset: 0x00048741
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

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x0004A554 File Offset: 0x00048754
		// (set) Token: 0x06001394 RID: 5012 RVA: 0x0004A571 File Offset: 0x00048771
		[Bindable(true)]
		[XmlAttribute("CoQuan")]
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

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x0004A584 File Offset: 0x00048784
		// (set) Token: 0x06001396 RID: 5014 RVA: 0x0004A5A1 File Offset: 0x000487A1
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

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x0004A5B4 File Offset: 0x000487B4
		// (set) Token: 0x06001398 RID: 5016 RVA: 0x0004A5D1 File Offset: 0x000487D1
		[Bindable(true)]
		[XmlAttribute("MaQuocgia")]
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

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06001399 RID: 5017 RVA: 0x0004A5E8 File Offset: 0x000487E8
		// (set) Token: 0x0600139A RID: 5018 RVA: 0x0004A605 File Offset: 0x00048805
		[Bindable(true)]
		[XmlAttribute("DienThoai")]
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

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x0600139B RID: 5019 RVA: 0x0004A618 File Offset: 0x00048818
		// (set) Token: 0x0600139C RID: 5020 RVA: 0x0004A635 File Offset: 0x00048835
		[XmlAttribute("Email")]
		[Bindable(true)]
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

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x0600139D RID: 5021 RVA: 0x0004A648 File Offset: 0x00048848
		// (set) Token: 0x0600139E RID: 5022 RVA: 0x0004A665 File Offset: 0x00048865
		[XmlAttribute("NgayTiepdon")]
		[Bindable(true)]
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

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x0600139F RID: 5023 RVA: 0x0004A67C File Offset: 0x0004887C
		// (set) Token: 0x060013A0 RID: 5024 RVA: 0x0004A699 File Offset: 0x00048899
		[XmlAttribute("NguoiTiepdon")]
		[Bindable(true)]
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

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x0004A6AC File Offset: 0x000488AC
		// (set) Token: 0x060013A2 RID: 5026 RVA: 0x0004A6C9 File Offset: 0x000488C9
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

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x060013A3 RID: 5027 RVA: 0x0004A6DC File Offset: 0x000488DC
		// (set) Token: 0x060013A4 RID: 5028 RVA: 0x0004A6F9 File Offset: 0x000488F9
		[Bindable(true)]
		[XmlAttribute("TonGiao")]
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

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x0004A70C File Offset: 0x0004890C
		// (set) Token: 0x060013A6 RID: 5030 RVA: 0x0004A729 File Offset: 0x00048929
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

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x0004A740 File Offset: 0x00048940
		// (set) Token: 0x060013A8 RID: 5032 RVA: 0x0004A75D File Offset: 0x0004895D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x0004A774 File Offset: 0x00048974
		// (set) Token: 0x060013AA RID: 5034 RVA: 0x0004A791 File Offset: 0x00048991
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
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

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x0004A7A4 File Offset: 0x000489A4
		// (set) Token: 0x060013AC RID: 5036 RVA: 0x0004A7C1 File Offset: 0x000489C1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060013AD RID: 5037 RVA: 0x0004A7D4 File Offset: 0x000489D4
		// (set) Token: 0x060013AE RID: 5038 RVA: 0x0004A7F1 File Offset: 0x000489F1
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

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060013AF RID: 5039 RVA: 0x0004A804 File Offset: 0x00048A04
		// (set) Token: 0x060013B0 RID: 5040 RVA: 0x0004A821 File Offset: 0x00048A21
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

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x060013B1 RID: 5041 RVA: 0x0004A834 File Offset: 0x00048A34
		// (set) Token: 0x060013B2 RID: 5042 RVA: 0x0004A851 File Offset: 0x00048A51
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

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x060013B3 RID: 5043 RVA: 0x0004A868 File Offset: 0x00048A68
		// (set) Token: 0x060013B4 RID: 5044 RVA: 0x0004A885 File Offset: 0x00048A85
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

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060013B5 RID: 5045 RVA: 0x0004A89C File Offset: 0x00048A9C
		// (set) Token: 0x060013B6 RID: 5046 RVA: 0x0004A8B9 File Offset: 0x00048AB9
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

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060013B7 RID: 5047 RVA: 0x0004A8CC File Offset: 0x00048ACC
		// (set) Token: 0x060013B8 RID: 5048 RVA: 0x0004A8E9 File Offset: 0x00048AE9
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

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x0004A8FC File Offset: 0x00048AFC
		// (set) Token: 0x060013BA RID: 5050 RVA: 0x0004A919 File Offset: 0x00048B19
		[Bindable(true)]
		[XmlAttribute("TenMaytao")]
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

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x0004A92C File Offset: 0x00048B2C
		// (set) Token: 0x060013BC RID: 5052 RVA: 0x0004A949 File Offset: 0x00048B49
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

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x0004A95C File Offset: 0x00048B5C
		// (set) Token: 0x060013BE RID: 5054 RVA: 0x0004A979 File Offset: 0x00048B79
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

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x0004A98C File Offset: 0x00048B8C
		// (set) Token: 0x060013C0 RID: 5056 RVA: 0x0004A9A9 File Offset: 0x00048BA9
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

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x0004A9BC File Offset: 0x00048BBC
		// (set) Token: 0x060013C2 RID: 5058 RVA: 0x0004A9D9 File Offset: 0x00048BD9
		[Bindable(true)]
		[XmlAttribute("Fax")]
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

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x0004A9EC File Offset: 0x00048BEC
		// (set) Token: 0x060013C4 RID: 5060 RVA: 0x0004AA09 File Offset: 0x00048C09
		[Bindable(true)]
		[XmlAttribute("NguoiLienhe")]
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

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060013C5 RID: 5061 RVA: 0x0004AA1C File Offset: 0x00048C1C
		// (set) Token: 0x060013C6 RID: 5062 RVA: 0x0004AA39 File Offset: 0x00048C39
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

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060013C7 RID: 5063 RVA: 0x0004AA4C File Offset: 0x00048C4C
		// (set) Token: 0x060013C8 RID: 5064 RVA: 0x0004AA69 File Offset: 0x00048C69
		[XmlAttribute("LastActionName")]
		[Bindable(true)]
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

		// Token: 0x060013C9 RID: 5065 RVA: 0x0004AA7C File Offset: 0x00048C7C
		public static void Insert(string varTenBenhnhan, string varDiaChi, string varMaTinhThanhpho, string varMaQuanhuyen, DateTime? varNgaySinh, short? varNamSinh, byte? varIdGioitinh, string varGioiTinh, string varNgheNghiep, string varCoQuan, string varCmt, short? varMaQuocgia, string varDienThoai, string varEmail, DateTime varNgayTiepdon, string varNguoiTiepdon, string varDanToc, string varTonGiao, DateTime? varNgaySua, DateTime? varNgayTao, string varNguoiSua, string varNguoiTao, string varDiachiBhyt, string varNguonGoc, byte? varKieuBenhnhan, byte? varMacDinh, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varDiachiLienhe, string varDienthoaiLienhe, string varFax, string varNguoiLienhe, string varSoTiemchungQg, string varLastActionName)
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
			if (HttpContext.Current != null)
			{
				kcbDanhsachBenhnhan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDanhsachBenhnhan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0004AC10 File Offset: 0x00048E10
		public static void Update(long varIdBenhnhan, string varTenBenhnhan, string varDiaChi, string varMaTinhThanhpho, string varMaQuanhuyen, DateTime? varNgaySinh, short? varNamSinh, byte? varIdGioitinh, string varGioiTinh, string varNgheNghiep, string varCoQuan, string varCmt, short? varMaQuocgia, string varDienThoai, string varEmail, DateTime varNgayTiepdon, string varNguoiTiepdon, string varDanToc, string varTonGiao, DateTime? varNgaySua, DateTime? varNgayTao, string varNguoiSua, string varNguoiTao, string varDiachiBhyt, string varNguonGoc, byte? varKieuBenhnhan, byte? varMacDinh, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varDiachiLienhe, string varDienthoaiLienhe, string varFax, string varNguoiLienhe, string varSoTiemchungQg, string varLastActionName)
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

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060013CB RID: 5067 RVA: 0x0004ADB4 File Offset: 0x00048FB4
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[0];
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060013CC RID: 5068 RVA: 0x0004ADD8 File Offset: 0x00048FD8
		public static TableSchema.TableColumn TenBenhnhanColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[1];
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060013CD RID: 5069 RVA: 0x0004ADFC File Offset: 0x00048FFC
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[2];
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060013CE RID: 5070 RVA: 0x0004AE20 File Offset: 0x00049020
		public static TableSchema.TableColumn MaTinhThanhphoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[3];
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060013CF RID: 5071 RVA: 0x0004AE44 File Offset: 0x00049044
		public static TableSchema.TableColumn MaQuanhuyenColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[4];
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x060013D0 RID: 5072 RVA: 0x0004AE68 File Offset: 0x00049068
		public static TableSchema.TableColumn NgaySinhColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[5];
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x060013D1 RID: 5073 RVA: 0x0004AE8C File Offset: 0x0004908C
		public static TableSchema.TableColumn NamSinhColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[6];
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x0004AEB0 File Offset: 0x000490B0
		public static TableSchema.TableColumn IdGioitinhColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[7];
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060013D3 RID: 5075 RVA: 0x0004AED4 File Offset: 0x000490D4
		public static TableSchema.TableColumn GioiTinhColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[8];
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x0004AEF8 File Offset: 0x000490F8
		public static TableSchema.TableColumn NgheNghiepColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[9];
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060013D5 RID: 5077 RVA: 0x0004AF1C File Offset: 0x0004911C
		public static TableSchema.TableColumn CoQuanColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[10];
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x0004AF40 File Offset: 0x00049140
		public static TableSchema.TableColumn CmtColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[11];
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060013D7 RID: 5079 RVA: 0x0004AF64 File Offset: 0x00049164
		public static TableSchema.TableColumn MaQuocgiaColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[12];
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060013D8 RID: 5080 RVA: 0x0004AF88 File Offset: 0x00049188
		public static TableSchema.TableColumn DienThoaiColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[13];
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060013D9 RID: 5081 RVA: 0x0004AFAC File Offset: 0x000491AC
		public static TableSchema.TableColumn EmailColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[14];
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060013DA RID: 5082 RVA: 0x0004AFD0 File Offset: 0x000491D0
		public static TableSchema.TableColumn NgayTiepdonColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[15];
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060013DB RID: 5083 RVA: 0x0004AFF4 File Offset: 0x000491F4
		public static TableSchema.TableColumn NguoiTiepdonColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[16];
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060013DC RID: 5084 RVA: 0x0004B018 File Offset: 0x00049218
		public static TableSchema.TableColumn DanTocColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[17];
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x060013DD RID: 5085 RVA: 0x0004B03C File Offset: 0x0004923C
		public static TableSchema.TableColumn TonGiaoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[18];
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x060013DE RID: 5086 RVA: 0x0004B060 File Offset: 0x00049260
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[19];
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x060013DF RID: 5087 RVA: 0x0004B084 File Offset: 0x00049284
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[20];
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x060013E0 RID: 5088 RVA: 0x0004B0A8 File Offset: 0x000492A8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[21];
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x0004B0CC File Offset: 0x000492CC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[22];
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x060013E2 RID: 5090 RVA: 0x0004B0F0 File Offset: 0x000492F0
		public static TableSchema.TableColumn DiachiBhytColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[23];
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x0004B114 File Offset: 0x00049314
		public static TableSchema.TableColumn NguonGocColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[24];
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x060013E4 RID: 5092 RVA: 0x0004B138 File Offset: 0x00049338
		public static TableSchema.TableColumn KieuBenhnhanColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[25];
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x0004B15C File Offset: 0x0004935C
		public static TableSchema.TableColumn MacDinhColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[26];
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x060013E6 RID: 5094 RVA: 0x0004B180 File Offset: 0x00049380
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[27];
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x060013E7 RID: 5095 RVA: 0x0004B1A4 File Offset: 0x000493A4
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[28];
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x060013E8 RID: 5096 RVA: 0x0004B1C8 File Offset: 0x000493C8
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[29];
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x060013E9 RID: 5097 RVA: 0x0004B1EC File Offset: 0x000493EC
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[30];
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x0004B210 File Offset: 0x00049410
		public static TableSchema.TableColumn DiachiLienheColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[31];
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x060013EB RID: 5099 RVA: 0x0004B234 File Offset: 0x00049434
		public static TableSchema.TableColumn DienthoaiLienheColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[32];
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x060013EC RID: 5100 RVA: 0x0004B258 File Offset: 0x00049458
		public static TableSchema.TableColumn FaxColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[33];
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x060013ED RID: 5101 RVA: 0x0004B27C File Offset: 0x0004947C
		public static TableSchema.TableColumn NguoiLienheColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[34];
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x060013EE RID: 5102 RVA: 0x0004B2A0 File Offset: 0x000494A0
		public static TableSchema.TableColumn SoTiemchungQgColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[35];
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x0004B2C4 File Offset: 0x000494C4
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return KcbDanhsachBenhnhan.Schema.Columns[36];
			}
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x0004B2E8 File Offset: 0x000494E8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x0004B300 File Offset: 0x00049500
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x0004B318 File Offset: 0x00049518
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x0004B320 File Offset: 0x00049520
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x0004B329 File Offset: 0x00049529
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x0004B332 File Offset: 0x00049532
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x0004B33C File Offset: 0x0004953C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x0004B354 File Offset: 0x00049554
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x0004B36C File Offset: 0x0004956C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x0004B384 File Offset: 0x00049584
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x0004B39C File Offset: 0x0004959C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x0004B3B4 File Offset: 0x000495B4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x0004B3CB File Offset: 0x000495CB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x0004B3D3 File Offset: 0x000495D3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x0004B3DB File Offset: 0x000495DB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x0004B3E4 File Offset: 0x000495E4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0004B3FC File Offset: 0x000495FC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x0004B414 File Offset: 0x00049614
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x0004B42C File Offset: 0x0004962C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x0004B443 File Offset: 0x00049643
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x0004B450 File Offset: 0x00049650
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x0004B468 File Offset: 0x00049668
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x0004B480 File Offset: 0x00049680
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x0004B498 File Offset: 0x00049698
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x0004B4B0 File Offset: 0x000496B0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x0004B4C8 File Offset: 0x000496C8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x0004B4D4 File Offset: 0x000496D4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x0004B4EB File Offset: 0x000496EB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x0004B4F4 File Offset: 0x000496F4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x0004B500 File Offset: 0x00049700
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x0004B517 File Offset: 0x00049717
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x0004B51F File Offset: 0x0004971F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x0004B527 File Offset: 0x00049727
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x0004B530 File Offset: 0x00049730
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x0004B547 File Offset: 0x00049747
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x0004B550 File Offset: 0x00049750
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x0004B567 File Offset: 0x00049767
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x0004B570 File Offset: 0x00049770
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x0004B588 File Offset: 0x00049788
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x0004B5A0 File Offset: 0x000497A0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000A0 RID: 160
		public struct Columns
		{
			// Token: 0x0400042F RID: 1071
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000430 RID: 1072
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04000431 RID: 1073
			public static string DiaChi = "dia_chi";

			// Token: 0x04000432 RID: 1074
			public static string MaTinhThanhpho = "ma_tinh_thanhpho";

			// Token: 0x04000433 RID: 1075
			public static string MaQuanhuyen = "ma_quanhuyen";

			// Token: 0x04000434 RID: 1076
			public static string NgaySinh = "ngay_sinh";

			// Token: 0x04000435 RID: 1077
			public static string NamSinh = "nam_sinh";

			// Token: 0x04000436 RID: 1078
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x04000437 RID: 1079
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x04000438 RID: 1080
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x04000439 RID: 1081
			public static string CoQuan = "co_quan";

			// Token: 0x0400043A RID: 1082
			public static string Cmt = "CMT";

			// Token: 0x0400043B RID: 1083
			public static string MaQuocgia = "ma_quocgia";

			// Token: 0x0400043C RID: 1084
			public static string DienThoai = "dien_thoai";

			// Token: 0x0400043D RID: 1085
			public static string Email = "email";

			// Token: 0x0400043E RID: 1086
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x0400043F RID: 1087
			public static string NguoiTiepdon = "nguoi_tiepdon";

			// Token: 0x04000440 RID: 1088
			public static string DanToc = "dan_toc";

			// Token: 0x04000441 RID: 1089
			public static string TonGiao = "ton_giao";

			// Token: 0x04000442 RID: 1090
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000443 RID: 1091
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000444 RID: 1092
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000445 RID: 1093
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000446 RID: 1094
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x04000447 RID: 1095
			public static string NguonGoc = "nguon_goc";

			// Token: 0x04000448 RID: 1096
			public static string KieuBenhnhan = "kieu_benhnhan";

			// Token: 0x04000449 RID: 1097
			public static string MacDinh = "mac_dinh";

			// Token: 0x0400044A RID: 1098
			public static string IpMaytao = "ip_maytao";

			// Token: 0x0400044B RID: 1099
			public static string IpMaysua = "ip_maysua";

			// Token: 0x0400044C RID: 1100
			public static string TenMaytao = "ten_maytao";

			// Token: 0x0400044D RID: 1101
			public static string TenMaysua = "ten_maysua";

			// Token: 0x0400044E RID: 1102
			public static string DiachiLienhe = "diachi_lienhe";

			// Token: 0x0400044F RID: 1103
			public static string DienthoaiLienhe = "dienthoai_lienhe";

			// Token: 0x04000450 RID: 1104
			public static string Fax = "fax";

			// Token: 0x04000451 RID: 1105
			public static string NguoiLienhe = "nguoi_lienhe";

			// Token: 0x04000452 RID: 1106
			public static string SoTiemchungQg = "so_tiemchung_QG";

			// Token: 0x04000453 RID: 1107
			public static string LastActionName = "LastActionName";
		}
	}
}
