using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000B3 RID: 179
	[Serializable]
	public class KcbLichsuDoituongKcb : ActiveRecord<KcbLichsuDoituongKcb>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001728 RID: 5928 RVA: 0x00058850 File Offset: 0x00056A50
		public KcbLichsuDoituongKcb()
		{
			KcbLichsuDoituongKcb.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x0005886F File Offset: 0x00056A6F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x0005887C File Offset: 0x00056A7C
		public KcbLichsuDoituongKcb(bool useDatabaseDefaults)
		{
			KcbLichsuDoituongKcb.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x000588AE File Offset: 0x00056AAE
		public KcbLichsuDoituongKcb(object keyID)
		{
			KcbLichsuDoituongKcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x000588CE File Offset: 0x00056ACE
		public KcbLichsuDoituongKcb(string columnName, object columnValue)
		{
			KcbLichsuDoituongKcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x000588EF File Offset: 0x00056AEF
		protected static void SetSQLProps()
		{
			KcbLichsuDoituongKcb.GetTableSchema();
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x000588F8 File Offset: 0x00056AF8
		public static Query CreateQuery()
		{
			return new Query(KcbLichsuDoituongKcb.Schema);
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x00058914 File Offset: 0x00056B14
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbLichsuDoituongKcb>.BaseSchema == null)
				{
					KcbLichsuDoituongKcb.SetSQLProps();
				}
				return RecordBase<KcbLichsuDoituongKcb>.BaseSchema;
			}
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x00058940 File Offset: 0x00056B40
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbLichsuDoituongKcb>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_lichsu_doituong_kcb", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_lichsu_doituong_Kcb";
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
				tableColumn4.ColumnName = "ngay_hieuluc";
				tableColumn4.DataType = DbType.DateTime;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ngay_hethieuluc";
				tableColumn5.DataType = DbType.DateTime;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_doituong_kcb";
				tableColumn6.DataType = DbType.Int16;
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
				tableColumn7.ColumnName = "ma_doituong_kcb";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 10;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "id_loaidoituong_kcb";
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
				tableColumn9.ColumnName = "mathe_bhyt";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 30;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ptram_bhyt";
				tableColumn10.DataType = DbType.Decimal;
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
				tableColumn11.ColumnName = "ptram_bhyt_goc";
				tableColumn11.DataType = DbType.Decimal;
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
				tableColumn12.ColumnName = "ngaybatdau_bhyt";
				tableColumn12.DataType = DbType.DateTime;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngayketthuc_bhyt";
				tableColumn13.DataType = DbType.DateTime;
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
				tableColumn14.ColumnName = "noicap_bhyt";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 100;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ma_noicap_bhyt";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 20;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ma_doituong_bhyt";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 20;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ma_quyenloi";
				tableColumn17.DataType = DbType.Int32;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "noi_dongtruso_kcbbd";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 5;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ma_kcbbd";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 5;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "trangthai_noitru";
				tableColumn20.DataType = DbType.Byte;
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
				tableColumn21.ColumnName = "dung_tuyen";
				tableColumn21.DataType = DbType.Byte;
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
				tableColumn22.ColumnName = "CMT";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 30;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "id_ravien";
				tableColumn23.DataType = DbType.Int64;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "id_buong";
				tableColumn24.DataType = DbType.Int16;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "id_giuong";
				tableColumn25.DataType = DbType.Int16;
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
				tableColumn26.ColumnName = "id_khoanoitru";
				tableColumn26.DataType = DbType.Int16;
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
				tableColumn27.ColumnName = "giay_bhyt";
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
				tableColumn28.ColumnName = "madtuong_sinhsong";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 10;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "diachi_bhyt";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 255;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "trangthai_capcuu";
				tableColumn30.DataType = DbType.Byte;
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
				tableColumn31.ColumnName = "nguoi_tao";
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
				tableColumn32.ColumnName = "ngay_tao";
				tableColumn32.DataType = DbType.DateTime;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "nguoi_sua";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 30;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ngay_sua";
				tableColumn34.DataType = DbType.DateTime;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				RecordBase<KcbLichsuDoituongKcb>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_lichsu_doituong_kcb", table);
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06001731 RID: 5937 RVA: 0x00059A28 File Offset: 0x00057C28
		// (set) Token: 0x06001732 RID: 5938 RVA: 0x00059A45 File Offset: 0x00057C45
		[XmlAttribute("IdLichsuDoituongKcb")]
		[Bindable(true)]
		public long IdLichsuDoituongKcb
		{
			get
			{
				return base.GetColumnValue<long>(KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb, value);
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06001733 RID: 5939 RVA: 0x00059A5C File Offset: 0x00057C5C
		// (set) Token: 0x06001734 RID: 5940 RVA: 0x00059A79 File Offset: 0x00057C79
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbLichsuDoituongKcb.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06001735 RID: 5941 RVA: 0x00059A90 File Offset: 0x00057C90
		// (set) Token: 0x06001736 RID: 5942 RVA: 0x00059AAD File Offset: 0x00057CAD
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06001737 RID: 5943 RVA: 0x00059AC0 File Offset: 0x00057CC0
		// (set) Token: 0x06001738 RID: 5944 RVA: 0x00059ADD File Offset: 0x00057CDD
		[Bindable(true)]
		[XmlAttribute("NgayHieuluc")]
		public DateTime NgayHieuluc
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbLichsuDoituongKcb.Columns.NgayHieuluc);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgayHieuluc, value);
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06001739 RID: 5945 RVA: 0x00059AF4 File Offset: 0x00057CF4
		// (set) Token: 0x0600173A RID: 5946 RVA: 0x00059B11 File Offset: 0x00057D11
		[XmlAttribute("NgayHethieuluc")]
		[Bindable(true)]
		public DateTime? NgayHethieuluc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichsuDoituongKcb.Columns.NgayHethieuluc);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgayHethieuluc, value);
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x0600173B RID: 5947 RVA: 0x00059B28 File Offset: 0x00057D28
		// (set) Token: 0x0600173C RID: 5948 RVA: 0x00059B45 File Offset: 0x00057D45
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short? IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLichsuDoituongKcb.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x00059B5C File Offset: 0x00057D5C
		// (set) Token: 0x0600173E RID: 5950 RVA: 0x00059B79 File Offset: 0x00057D79
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x0600173F RID: 5951 RVA: 0x00059B8C File Offset: 0x00057D8C
		// (set) Token: 0x06001740 RID: 5952 RVA: 0x00059BA9 File Offset: 0x00057DA9
		[XmlAttribute("IdLoaidoituongKcb")]
		[Bindable(true)]
		public byte? IdLoaidoituongKcb
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLichsuDoituongKcb.Columns.IdLoaidoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdLoaidoituongKcb, value);
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06001741 RID: 5953 RVA: 0x00059BC0 File Offset: 0x00057DC0
		// (set) Token: 0x06001742 RID: 5954 RVA: 0x00059BDD File Offset: 0x00057DDD
		[Bindable(true)]
		[XmlAttribute("MatheBhyt")]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06001743 RID: 5955 RVA: 0x00059BF0 File Offset: 0x00057DF0
		// (set) Token: 0x06001744 RID: 5956 RVA: 0x00059C0D File Offset: 0x00057E0D
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
		public decimal? PtramBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbLichsuDoituongKcb.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06001745 RID: 5957 RVA: 0x00059C24 File Offset: 0x00057E24
		// (set) Token: 0x06001746 RID: 5958 RVA: 0x00059C41 File Offset: 0x00057E41
		[XmlAttribute("PtramBhytGoc")]
		[Bindable(true)]
		public decimal? PtramBhytGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbLichsuDoituongKcb.Columns.PtramBhytGoc);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.PtramBhytGoc, value);
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06001747 RID: 5959 RVA: 0x00059C58 File Offset: 0x00057E58
		// (set) Token: 0x06001748 RID: 5960 RVA: 0x00059C75 File Offset: 0x00057E75
		[XmlAttribute("NgaybatdauBhyt")]
		[Bindable(true)]
		public DateTime? NgaybatdauBhyt
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichsuDoituongKcb.Columns.NgaybatdauBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgaybatdauBhyt, value);
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06001749 RID: 5961 RVA: 0x00059C8C File Offset: 0x00057E8C
		// (set) Token: 0x0600174A RID: 5962 RVA: 0x00059CA9 File Offset: 0x00057EA9
		[XmlAttribute("NgayketthucBhyt")]
		[Bindable(true)]
		public DateTime? NgayketthucBhyt
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichsuDoituongKcb.Columns.NgayketthucBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgayketthucBhyt, value);
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x0600174B RID: 5963 RVA: 0x00059CC0 File Offset: 0x00057EC0
		// (set) Token: 0x0600174C RID: 5964 RVA: 0x00059CDD File Offset: 0x00057EDD
		[Bindable(true)]
		[XmlAttribute("NoicapBhyt")]
		public string NoicapBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.NoicapBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NoicapBhyt, value);
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x0600174D RID: 5965 RVA: 0x00059CF0 File Offset: 0x00057EF0
		// (set) Token: 0x0600174E RID: 5966 RVA: 0x00059D0D File Offset: 0x00057F0D
		[Bindable(true)]
		[XmlAttribute("MaNoicapBhyt")]
		public string MaNoicapBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MaNoicapBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaNoicapBhyt, value);
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x0600174F RID: 5967 RVA: 0x00059D20 File Offset: 0x00057F20
		// (set) Token: 0x06001750 RID: 5968 RVA: 0x00059D3D File Offset: 0x00057F3D
		[Bindable(true)]
		[XmlAttribute("MaDoituongBhyt")]
		public string MaDoituongBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MaDoituongBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaDoituongBhyt, value);
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06001751 RID: 5969 RVA: 0x00059D50 File Offset: 0x00057F50
		// (set) Token: 0x06001752 RID: 5970 RVA: 0x00059D6D File Offset: 0x00057F6D
		[Bindable(true)]
		[XmlAttribute("MaQuyenloi")]
		public int? MaQuyenloi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbLichsuDoituongKcb.Columns.MaQuyenloi);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaQuyenloi, value);
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06001753 RID: 5971 RVA: 0x00059D84 File Offset: 0x00057F84
		// (set) Token: 0x06001754 RID: 5972 RVA: 0x00059DA1 File Offset: 0x00057FA1
		[Bindable(true)]
		[XmlAttribute("NoiDongtrusoKcbbd")]
		public string NoiDongtrusoKcbbd
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.NoiDongtrusoKcbbd);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NoiDongtrusoKcbbd, value);
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06001755 RID: 5973 RVA: 0x00059DB4 File Offset: 0x00057FB4
		// (set) Token: 0x06001756 RID: 5974 RVA: 0x00059DD1 File Offset: 0x00057FD1
		[XmlAttribute("MaKcbbd")]
		[Bindable(true)]
		public string MaKcbbd
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MaKcbbd);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaKcbbd, value);
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06001757 RID: 5975 RVA: 0x00059DE4 File Offset: 0x00057FE4
		// (set) Token: 0x06001758 RID: 5976 RVA: 0x00059E01 File Offset: 0x00058001
		[XmlAttribute("TrangthaiNoitru")]
		[Bindable(true)]
		public byte? TrangthaiNoitru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLichsuDoituongKcb.Columns.TrangthaiNoitru);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.TrangthaiNoitru, value);
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06001759 RID: 5977 RVA: 0x00059E18 File Offset: 0x00058018
		// (set) Token: 0x0600175A RID: 5978 RVA: 0x00059E35 File Offset: 0x00058035
		[Bindable(true)]
		[XmlAttribute("DungTuyen")]
		public byte? DungTuyen
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLichsuDoituongKcb.Columns.DungTuyen);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.DungTuyen, value);
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x0600175B RID: 5979 RVA: 0x00059E4C File Offset: 0x0005804C
		// (set) Token: 0x0600175C RID: 5980 RVA: 0x00059E69 File Offset: 0x00058069
		[XmlAttribute("Cmt")]
		[Bindable(true)]
		public string Cmt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.Cmt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.Cmt, value);
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x0600175D RID: 5981 RVA: 0x00059E7C File Offset: 0x0005807C
		// (set) Token: 0x0600175E RID: 5982 RVA: 0x00059E99 File Offset: 0x00058099
		[Bindable(true)]
		[XmlAttribute("IdRavien")]
		public long? IdRavien
		{
			get
			{
				return base.GetColumnValue<long?>(KcbLichsuDoituongKcb.Columns.IdRavien);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdRavien, value);
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x0600175F RID: 5983 RVA: 0x00059EB0 File Offset: 0x000580B0
		// (set) Token: 0x06001760 RID: 5984 RVA: 0x00059ECD File Offset: 0x000580CD
		[XmlAttribute("IdBuong")]
		[Bindable(true)]
		public short? IdBuong
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLichsuDoituongKcb.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdBuong, value);
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06001761 RID: 5985 RVA: 0x00059EE4 File Offset: 0x000580E4
		// (set) Token: 0x06001762 RID: 5986 RVA: 0x00059F01 File Offset: 0x00058101
		[Bindable(true)]
		[XmlAttribute("IdGiuong")]
		public short? IdGiuong
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLichsuDoituongKcb.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdGiuong, value);
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06001763 RID: 5987 RVA: 0x00059F18 File Offset: 0x00058118
		// (set) Token: 0x06001764 RID: 5988 RVA: 0x00059F35 File Offset: 0x00058135
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
		public short? IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLichsuDoituongKcb.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06001765 RID: 5989 RVA: 0x00059F4C File Offset: 0x0005814C
		// (set) Token: 0x06001766 RID: 5990 RVA: 0x00059F69 File Offset: 0x00058169
		[Bindable(true)]
		[XmlAttribute("GiayBhyt")]
		public byte? GiayBhyt
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLichsuDoituongKcb.Columns.GiayBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.GiayBhyt, value);
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x00059F80 File Offset: 0x00058180
		// (set) Token: 0x06001768 RID: 5992 RVA: 0x00059F9D File Offset: 0x0005819D
		[XmlAttribute("MadtuongSinhsong")]
		[Bindable(true)]
		public string MadtuongSinhsong
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MadtuongSinhsong);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MadtuongSinhsong, value);
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06001769 RID: 5993 RVA: 0x00059FB0 File Offset: 0x000581B0
		// (set) Token: 0x0600176A RID: 5994 RVA: 0x00059FCD File Offset: 0x000581CD
		[Bindable(true)]
		[XmlAttribute("DiachiBhyt")]
		public string DiachiBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.DiachiBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.DiachiBhyt, value);
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x0600176B RID: 5995 RVA: 0x00059FE0 File Offset: 0x000581E0
		// (set) Token: 0x0600176C RID: 5996 RVA: 0x00059FFD File Offset: 0x000581FD
		[Bindable(true)]
		[XmlAttribute("TrangthaiCapcuu")]
		public byte? TrangthaiCapcuu
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLichsuDoituongKcb.Columns.TrangthaiCapcuu);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.TrangthaiCapcuu, value);
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x0600176D RID: 5997 RVA: 0x0005A014 File Offset: 0x00058214
		// (set) Token: 0x0600176E RID: 5998 RVA: 0x0005A031 File Offset: 0x00058231
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x0600176F RID: 5999 RVA: 0x0005A044 File Offset: 0x00058244
		// (set) Token: 0x06001770 RID: 6000 RVA: 0x0005A061 File Offset: 0x00058261
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichsuDoituongKcb.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06001771 RID: 6001 RVA: 0x0005A078 File Offset: 0x00058278
		// (set) Token: 0x06001772 RID: 6002 RVA: 0x0005A095 File Offset: 0x00058295
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06001773 RID: 6003 RVA: 0x0005A0A8 File Offset: 0x000582A8
		// (set) Token: 0x06001774 RID: 6004 RVA: 0x0005A0C5 File Offset: 0x000582C5
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichsuDoituongKcb.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgaySua, value);
			}
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x0005A0DC File Offset: 0x000582DC
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, DateTime varNgayHieuluc, DateTime? varNgayHethieuluc, short? varIdDoituongKcb, string varMaDoituongKcb, byte? varIdLoaidoituongKcb, string varMatheBhyt, decimal? varPtramBhyt, decimal? varPtramBhytGoc, DateTime? varNgaybatdauBhyt, DateTime? varNgayketthucBhyt, string varNoicapBhyt, string varMaNoicapBhyt, string varMaDoituongBhyt, int? varMaQuyenloi, string varNoiDongtrusoKcbbd, string varMaKcbbd, byte? varTrangthaiNoitru, byte? varDungTuyen, string varCmt, long? varIdRavien, short? varIdBuong, short? varIdGiuong, short? varIdKhoanoitru, byte? varGiayBhyt, string varMadtuongSinhsong, string varDiachiBhyt, byte? varTrangthaiCapcuu, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbLichsuDoituongKcb kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
			kcbLichsuDoituongKcb.IdBenhnhan = varIdBenhnhan;
			kcbLichsuDoituongKcb.MaLuotkham = varMaLuotkham;
			kcbLichsuDoituongKcb.NgayHieuluc = varNgayHieuluc;
			kcbLichsuDoituongKcb.NgayHethieuluc = varNgayHethieuluc;
			kcbLichsuDoituongKcb.IdDoituongKcb = varIdDoituongKcb;
			kcbLichsuDoituongKcb.MaDoituongKcb = varMaDoituongKcb;
			kcbLichsuDoituongKcb.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			kcbLichsuDoituongKcb.MatheBhyt = varMatheBhyt;
			kcbLichsuDoituongKcb.PtramBhyt = varPtramBhyt;
			kcbLichsuDoituongKcb.PtramBhytGoc = varPtramBhytGoc;
			kcbLichsuDoituongKcb.NgaybatdauBhyt = varNgaybatdauBhyt;
			kcbLichsuDoituongKcb.NgayketthucBhyt = varNgayketthucBhyt;
			kcbLichsuDoituongKcb.NoicapBhyt = varNoicapBhyt;
			kcbLichsuDoituongKcb.MaNoicapBhyt = varMaNoicapBhyt;
			kcbLichsuDoituongKcb.MaDoituongBhyt = varMaDoituongBhyt;
			kcbLichsuDoituongKcb.MaQuyenloi = varMaQuyenloi;
			kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = varNoiDongtrusoKcbbd;
			kcbLichsuDoituongKcb.MaKcbbd = varMaKcbbd;
			kcbLichsuDoituongKcb.TrangthaiNoitru = varTrangthaiNoitru;
			kcbLichsuDoituongKcb.DungTuyen = varDungTuyen;
			kcbLichsuDoituongKcb.Cmt = varCmt;
			kcbLichsuDoituongKcb.IdRavien = varIdRavien;
			kcbLichsuDoituongKcb.IdBuong = varIdBuong;
			kcbLichsuDoituongKcb.IdGiuong = varIdGiuong;
			kcbLichsuDoituongKcb.IdKhoanoitru = varIdKhoanoitru;
			kcbLichsuDoituongKcb.GiayBhyt = varGiayBhyt;
			kcbLichsuDoituongKcb.MadtuongSinhsong = varMadtuongSinhsong;
			kcbLichsuDoituongKcb.DiachiBhyt = varDiachiBhyt;
			kcbLichsuDoituongKcb.TrangthaiCapcuu = varTrangthaiCapcuu;
			kcbLichsuDoituongKcb.NguoiTao = varNguoiTao;
			kcbLichsuDoituongKcb.NgayTao = varNgayTao;
			kcbLichsuDoituongKcb.NguoiSua = varNguoiSua;
			kcbLichsuDoituongKcb.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				kcbLichsuDoituongKcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLichsuDoituongKcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x0005A254 File Offset: 0x00058454
		public static void Update(long varIdLichsuDoituongKcb, long varIdBenhnhan, string varMaLuotkham, DateTime varNgayHieuluc, DateTime? varNgayHethieuluc, short? varIdDoituongKcb, string varMaDoituongKcb, byte? varIdLoaidoituongKcb, string varMatheBhyt, decimal? varPtramBhyt, decimal? varPtramBhytGoc, DateTime? varNgaybatdauBhyt, DateTime? varNgayketthucBhyt, string varNoicapBhyt, string varMaNoicapBhyt, string varMaDoituongBhyt, int? varMaQuyenloi, string varNoiDongtrusoKcbbd, string varMaKcbbd, byte? varTrangthaiNoitru, byte? varDungTuyen, string varCmt, long? varIdRavien, short? varIdBuong, short? varIdGiuong, short? varIdKhoanoitru, byte? varGiayBhyt, string varMadtuongSinhsong, string varDiachiBhyt, byte? varTrangthaiCapcuu, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbLichsuDoituongKcb kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
			kcbLichsuDoituongKcb.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbLichsuDoituongKcb.IdBenhnhan = varIdBenhnhan;
			kcbLichsuDoituongKcb.MaLuotkham = varMaLuotkham;
			kcbLichsuDoituongKcb.NgayHieuluc = varNgayHieuluc;
			kcbLichsuDoituongKcb.NgayHethieuluc = varNgayHethieuluc;
			kcbLichsuDoituongKcb.IdDoituongKcb = varIdDoituongKcb;
			kcbLichsuDoituongKcb.MaDoituongKcb = varMaDoituongKcb;
			kcbLichsuDoituongKcb.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			kcbLichsuDoituongKcb.MatheBhyt = varMatheBhyt;
			kcbLichsuDoituongKcb.PtramBhyt = varPtramBhyt;
			kcbLichsuDoituongKcb.PtramBhytGoc = varPtramBhytGoc;
			kcbLichsuDoituongKcb.NgaybatdauBhyt = varNgaybatdauBhyt;
			kcbLichsuDoituongKcb.NgayketthucBhyt = varNgayketthucBhyt;
			kcbLichsuDoituongKcb.NoicapBhyt = varNoicapBhyt;
			kcbLichsuDoituongKcb.MaNoicapBhyt = varMaNoicapBhyt;
			kcbLichsuDoituongKcb.MaDoituongBhyt = varMaDoituongBhyt;
			kcbLichsuDoituongKcb.MaQuyenloi = varMaQuyenloi;
			kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = varNoiDongtrusoKcbbd;
			kcbLichsuDoituongKcb.MaKcbbd = varMaKcbbd;
			kcbLichsuDoituongKcb.TrangthaiNoitru = varTrangthaiNoitru;
			kcbLichsuDoituongKcb.DungTuyen = varDungTuyen;
			kcbLichsuDoituongKcb.Cmt = varCmt;
			kcbLichsuDoituongKcb.IdRavien = varIdRavien;
			kcbLichsuDoituongKcb.IdBuong = varIdBuong;
			kcbLichsuDoituongKcb.IdGiuong = varIdGiuong;
			kcbLichsuDoituongKcb.IdKhoanoitru = varIdKhoanoitru;
			kcbLichsuDoituongKcb.GiayBhyt = varGiayBhyt;
			kcbLichsuDoituongKcb.MadtuongSinhsong = varMadtuongSinhsong;
			kcbLichsuDoituongKcb.DiachiBhyt = varDiachiBhyt;
			kcbLichsuDoituongKcb.TrangthaiCapcuu = varTrangthaiCapcuu;
			kcbLichsuDoituongKcb.NguoiTao = varNguoiTao;
			kcbLichsuDoituongKcb.NgayTao = varNgayTao;
			kcbLichsuDoituongKcb.NguoiSua = varNguoiSua;
			kcbLichsuDoituongKcb.NgaySua = varNgaySua;
			kcbLichsuDoituongKcb.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbLichsuDoituongKcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLichsuDoituongKcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06001777 RID: 6007 RVA: 0x0005A3E0 File Offset: 0x000585E0
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[0];
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06001778 RID: 6008 RVA: 0x0005A404 File Offset: 0x00058604
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[1];
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06001779 RID: 6009 RVA: 0x0005A428 File Offset: 0x00058628
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[2];
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x0600177A RID: 6010 RVA: 0x0005A44C File Offset: 0x0005864C
		public static TableSchema.TableColumn NgayHieulucColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[3];
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x0600177B RID: 6011 RVA: 0x0005A470 File Offset: 0x00058670
		public static TableSchema.TableColumn NgayHethieulucColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[4];
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x0600177C RID: 6012 RVA: 0x0005A494 File Offset: 0x00058694
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[5];
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x0600177D RID: 6013 RVA: 0x0005A4B8 File Offset: 0x000586B8
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[6];
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x0600177E RID: 6014 RVA: 0x0005A4DC File Offset: 0x000586DC
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[7];
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x0600177F RID: 6015 RVA: 0x0005A500 File Offset: 0x00058700
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[8];
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06001780 RID: 6016 RVA: 0x0005A524 File Offset: 0x00058724
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[9];
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x0005A548 File Offset: 0x00058748
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[10];
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06001782 RID: 6018 RVA: 0x0005A56C File Offset: 0x0005876C
		public static TableSchema.TableColumn NgaybatdauBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[11];
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06001783 RID: 6019 RVA: 0x0005A590 File Offset: 0x00058790
		public static TableSchema.TableColumn NgayketthucBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[12];
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06001784 RID: 6020 RVA: 0x0005A5B4 File Offset: 0x000587B4
		public static TableSchema.TableColumn NoicapBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[13];
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06001785 RID: 6021 RVA: 0x0005A5D8 File Offset: 0x000587D8
		public static TableSchema.TableColumn MaNoicapBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[14];
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06001786 RID: 6022 RVA: 0x0005A5FC File Offset: 0x000587FC
		public static TableSchema.TableColumn MaDoituongBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[15];
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06001787 RID: 6023 RVA: 0x0005A620 File Offset: 0x00058820
		public static TableSchema.TableColumn MaQuyenloiColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[16];
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06001788 RID: 6024 RVA: 0x0005A644 File Offset: 0x00058844
		public static TableSchema.TableColumn NoiDongtrusoKcbbdColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[17];
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06001789 RID: 6025 RVA: 0x0005A668 File Offset: 0x00058868
		public static TableSchema.TableColumn MaKcbbdColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[18];
			}
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x0600178A RID: 6026 RVA: 0x0005A68C File Offset: 0x0005888C
		public static TableSchema.TableColumn TrangthaiNoitruColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[19];
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x0600178B RID: 6027 RVA: 0x0005A6B0 File Offset: 0x000588B0
		public static TableSchema.TableColumn DungTuyenColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[20];
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x0600178C RID: 6028 RVA: 0x0005A6D4 File Offset: 0x000588D4
		public static TableSchema.TableColumn CmtColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[21];
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x0600178D RID: 6029 RVA: 0x0005A6F8 File Offset: 0x000588F8
		public static TableSchema.TableColumn IdRavienColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[22];
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x0600178E RID: 6030 RVA: 0x0005A71C File Offset: 0x0005891C
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[23];
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x0600178F RID: 6031 RVA: 0x0005A740 File Offset: 0x00058940
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[24];
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06001790 RID: 6032 RVA: 0x0005A764 File Offset: 0x00058964
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[25];
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06001791 RID: 6033 RVA: 0x0005A788 File Offset: 0x00058988
		public static TableSchema.TableColumn GiayBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[26];
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06001792 RID: 6034 RVA: 0x0005A7AC File Offset: 0x000589AC
		public static TableSchema.TableColumn MadtuongSinhsongColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[27];
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06001793 RID: 6035 RVA: 0x0005A7D0 File Offset: 0x000589D0
		public static TableSchema.TableColumn DiachiBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[28];
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06001794 RID: 6036 RVA: 0x0005A7F4 File Offset: 0x000589F4
		public static TableSchema.TableColumn TrangthaiCapcuuColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[29];
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06001795 RID: 6037 RVA: 0x0005A818 File Offset: 0x00058A18
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[30];
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06001796 RID: 6038 RVA: 0x0005A83C File Offset: 0x00058A3C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[31];
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06001797 RID: 6039 RVA: 0x0005A860 File Offset: 0x00058A60
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[32];
			}
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06001798 RID: 6040 RVA: 0x0005A884 File Offset: 0x00058A84
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[33];
			}
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x0005A8A8 File Offset: 0x00058AA8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x0005A8C0 File Offset: 0x00058AC0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x0005A8D8 File Offset: 0x00058AD8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x0005A8E0 File Offset: 0x00058AE0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x0005A8E9 File Offset: 0x00058AE9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x0005A8F2 File Offset: 0x00058AF2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x0005A8FC File Offset: 0x00058AFC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x0005A914 File Offset: 0x00058B14
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x0005A92C File Offset: 0x00058B2C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x0005A944 File Offset: 0x00058B44
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x0005A95C File Offset: 0x00058B5C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x0005A974 File Offset: 0x00058B74
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x0005A98B File Offset: 0x00058B8B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x0005A993 File Offset: 0x00058B93
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x0005A99B File Offset: 0x00058B9B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x0005A9A4 File Offset: 0x00058BA4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x0005A9BC File Offset: 0x00058BBC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x0005A9D4 File Offset: 0x00058BD4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x0005A9EC File Offset: 0x00058BEC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x0005AA03 File Offset: 0x00058C03
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x0005AA10 File Offset: 0x00058C10
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x0005AA28 File Offset: 0x00058C28
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x0005AA40 File Offset: 0x00058C40
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x0005AA58 File Offset: 0x00058C58
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x0005AA70 File Offset: 0x00058C70
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x0005AA88 File Offset: 0x00058C88
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x0005AA94 File Offset: 0x00058C94
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x0005AAAB File Offset: 0x00058CAB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x0005AAB4 File Offset: 0x00058CB4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x0005AAC0 File Offset: 0x00058CC0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x0005AAD7 File Offset: 0x00058CD7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x0005AADF File Offset: 0x00058CDF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x0005AAE7 File Offset: 0x00058CE7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x0005AAF0 File Offset: 0x00058CF0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x0005AB07 File Offset: 0x00058D07
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x0005AB10 File Offset: 0x00058D10
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x0005AB27 File Offset: 0x00058D27
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x0005AB30 File Offset: 0x00058D30
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x0005AB48 File Offset: 0x00058D48
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x0005AB60 File Offset: 0x00058D60
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000B4 RID: 180
		public struct Columns
		{
			// Token: 0x0400050B RID: 1291
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x0400050C RID: 1292
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400050D RID: 1293
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400050E RID: 1294
			public static string NgayHieuluc = "ngay_hieuluc";

			// Token: 0x0400050F RID: 1295
			public static string NgayHethieuluc = "ngay_hethieuluc";

			// Token: 0x04000510 RID: 1296
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000511 RID: 1297
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000512 RID: 1298
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000513 RID: 1299
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000514 RID: 1300
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000515 RID: 1301
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04000516 RID: 1302
			public static string NgaybatdauBhyt = "ngaybatdau_bhyt";

			// Token: 0x04000517 RID: 1303
			public static string NgayketthucBhyt = "ngayketthuc_bhyt";

			// Token: 0x04000518 RID: 1304
			public static string NoicapBhyt = "noicap_bhyt";

			// Token: 0x04000519 RID: 1305
			public static string MaNoicapBhyt = "ma_noicap_bhyt";

			// Token: 0x0400051A RID: 1306
			public static string MaDoituongBhyt = "ma_doituong_bhyt";

			// Token: 0x0400051B RID: 1307
			public static string MaQuyenloi = "ma_quyenloi";

			// Token: 0x0400051C RID: 1308
			public static string NoiDongtrusoKcbbd = "noi_dongtruso_kcbbd";

			// Token: 0x0400051D RID: 1309
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x0400051E RID: 1310
			public static string TrangthaiNoitru = "trangthai_noitru";

			// Token: 0x0400051F RID: 1311
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x04000520 RID: 1312
			public static string Cmt = "CMT";

			// Token: 0x04000521 RID: 1313
			public static string IdRavien = "id_ravien";

			// Token: 0x04000522 RID: 1314
			public static string IdBuong = "id_buong";

			// Token: 0x04000523 RID: 1315
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000524 RID: 1316
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000525 RID: 1317
			public static string GiayBhyt = "giay_bhyt";

			// Token: 0x04000526 RID: 1318
			public static string MadtuongSinhsong = "madtuong_sinhsong";

			// Token: 0x04000527 RID: 1319
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x04000528 RID: 1320
			public static string TrangthaiCapcuu = "trangthai_capcuu";

			// Token: 0x04000529 RID: 1321
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400052A RID: 1322
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400052B RID: 1323
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400052C RID: 1324
			public static string NgaySua = "ngay_sua";
		}
	}
}
