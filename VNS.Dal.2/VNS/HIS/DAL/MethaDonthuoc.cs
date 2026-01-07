using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000153 RID: 339
	[Serializable]
	public class MethaDonthuoc : ActiveRecord<MethaDonthuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002DBC RID: 11708 RVA: 0x000AE7E8 File Offset: 0x000AC9E8
		public MethaDonthuoc()
		{
			MethaDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x000AE807 File Offset: 0x000ACA07
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x000AE814 File Offset: 0x000ACA14
		public MethaDonthuoc(bool useDatabaseDefaults)
		{
			MethaDonthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x000AE846 File Offset: 0x000ACA46
		public MethaDonthuoc(object keyID)
		{
			MethaDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x000AE866 File Offset: 0x000ACA66
		public MethaDonthuoc(string columnName, object columnValue)
		{
			MethaDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x000AE887 File Offset: 0x000ACA87
		protected static void SetSQLProps()
		{
			MethaDonthuoc.GetTableSchema();
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x000AE890 File Offset: 0x000ACA90
		public static Query CreateQuery()
		{
			return new Query(MethaDonthuoc.Schema);
		}

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x06002DC3 RID: 11715 RVA: 0x000AE8AC File Offset: 0x000ACAAC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<MethaDonthuoc>.BaseSchema == null)
				{
					MethaDonthuoc.SetSQLProps();
				}
				return RecordBase<MethaDonthuoc>.BaseSchema;
			}
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x000AE8D8 File Offset: 0x000ACAD8
		private static void GetTableSchema()
		{
			if (!RecordBase<MethaDonthuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("metha_donthuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_donthuoc";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_kham";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "((-1))";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_dieutri";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_benhnhan";
				tableColumn4.DataType = DbType.Int64;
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
				tableColumn5.ColumnName = "ma_loaikham";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 20;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ma_donthuoc";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 20;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_bacsy_kedon";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((-1))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "id_phongkham";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((-1))";
				tableColumn8.ForeignKeyTableName = "";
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
				tableColumn9.DefaultSetting = "((0))";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngaykedon";
				tableColumn10.DataType = DbType.DateTime;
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
				tableColumn11.ColumnName = "da_dung";
				tableColumn11.DataType = DbType.Byte;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "((0))";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ngay_dung";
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
				tableColumn13.ColumnName = "ngay_capphat";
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
				tableColumn14.ColumnName = "nguoi_capphat";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 20;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "nguoi_chot";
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
				tableColumn16.ColumnName = "ngay_chot";
				tableColumn16.DataType = DbType.DateTime;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "huy_donthuoc";
				tableColumn17.DataType = DbType.Byte;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "((0))";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ngay_huydon";
				tableColumn18.DataType = DbType.DateTime;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "nguoi_huydon";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 20;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "lydo_huydon";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 100;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "trangthai_tong";
				tableColumn21.DataType = DbType.Byte;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "((0))";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "id_hoadon";
				tableColumn22.DataType = DbType.Int64;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "((-1))";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "id_goi";
				tableColumn23.DataType = DbType.Int32;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "((-1))";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "trong_goi";
				tableColumn24.DataType = DbType.Byte;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "((0))";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "id_doituong";
				tableColumn25.DataType = DbType.Int16;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "((-1))";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "id_the";
				tableColumn26.DataType = DbType.Int64;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "((-1))";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "coso_dtri";
				tableColumn27.DataType = DbType.Int32;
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
				tableColumn28.ColumnName = "loidan_bacsy";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 255;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "mota_them";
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
				tableColumn30.ColumnName = "nguoi_tao";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 20;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "ngay_tao";
				tableColumn31.DataType = DbType.DateTime;
				tableColumn31.MaxLength = 0;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "nguoi_sua";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 20;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "ngay_sua";
				tableColumn33.DataType = DbType.DateTime;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ip_mac_sua";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 20;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "ip_mac_tao";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 20;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "last_action";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 20;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				RecordBase<MethaDonthuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("metha_donthuoc", table);
			}
		}

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x06002DC5 RID: 11717 RVA: 0x000AFAC0 File Offset: 0x000ADCC0
		// (set) Token: 0x06002DC6 RID: 11718 RVA: 0x000AFADD File Offset: 0x000ADCDD
		[Bindable(true)]
		[XmlAttribute("IdDonthuoc")]
		public long IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(MethaDonthuoc.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x06002DC7 RID: 11719 RVA: 0x000AFAF4 File Offset: 0x000ADCF4
		// (set) Token: 0x06002DC8 RID: 11720 RVA: 0x000AFB11 File Offset: 0x000ADD11
		[Bindable(true)]
		[XmlAttribute("IdKham")]
		public long? IdKham
		{
			get
			{
				return base.GetColumnValue<long?>(MethaDonthuoc.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.IdKham, value);
			}
		}

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x06002DC9 RID: 11721 RVA: 0x000AFB28 File Offset: 0x000ADD28
		// (set) Token: 0x06002DCA RID: 11722 RVA: 0x000AFB45 File Offset: 0x000ADD45
		[Bindable(true)]
		[XmlAttribute("MaDieutri")]
		public string MaDieutri
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.MaDieutri);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.MaDieutri, value);
			}
		}

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x06002DCB RID: 11723 RVA: 0x000AFB58 File Offset: 0x000ADD58
		// (set) Token: 0x06002DCC RID: 11724 RVA: 0x000AFB75 File Offset: 0x000ADD75
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(MethaDonthuoc.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x06002DCD RID: 11725 RVA: 0x000AFB8C File Offset: 0x000ADD8C
		// (set) Token: 0x06002DCE RID: 11726 RVA: 0x000AFBA9 File Offset: 0x000ADDA9
		[XmlAttribute("MaLoaikham")]
		[Bindable(true)]
		public string MaLoaikham
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.MaLoaikham);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.MaLoaikham, value);
			}
		}

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x06002DCF RID: 11727 RVA: 0x000AFBBC File Offset: 0x000ADDBC
		// (set) Token: 0x06002DD0 RID: 11728 RVA: 0x000AFBD9 File Offset: 0x000ADDD9
		[Bindable(true)]
		[XmlAttribute("MaDonthuoc")]
		public string MaDonthuoc
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.MaDonthuoc);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.MaDonthuoc, value);
			}
		}

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x000AFBEC File Offset: 0x000ADDEC
		// (set) Token: 0x06002DD2 RID: 11730 RVA: 0x000AFC09 File Offset: 0x000ADE09
		[XmlAttribute("IdBacsyKedon")]
		[Bindable(true)]
		public short? IdBacsyKedon
		{
			get
			{
				return base.GetColumnValue<short?>(MethaDonthuoc.Columns.IdBacsyKedon);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.IdBacsyKedon, value);
			}
		}

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06002DD3 RID: 11731 RVA: 0x000AFC20 File Offset: 0x000ADE20
		// (set) Token: 0x06002DD4 RID: 11732 RVA: 0x000AFC3D File Offset: 0x000ADE3D
		[Bindable(true)]
		[XmlAttribute("IdPhongkham")]
		public short? IdPhongkham
		{
			get
			{
				return base.GetColumnValue<short?>(MethaDonthuoc.Columns.IdPhongkham);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.IdPhongkham, value);
			}
		}

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x06002DD5 RID: 11733 RVA: 0x000AFC54 File Offset: 0x000ADE54
		// (set) Token: 0x06002DD6 RID: 11734 RVA: 0x000AFC71 File Offset: 0x000ADE71
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaDonthuoc.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.TrangThai, value);
			}
		}

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06002DD7 RID: 11735 RVA: 0x000AFC88 File Offset: 0x000ADE88
		// (set) Token: 0x06002DD8 RID: 11736 RVA: 0x000AFCA5 File Offset: 0x000ADEA5
		[Bindable(true)]
		[XmlAttribute("Ngaykedon")]
		public DateTime? Ngaykedon
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuoc.Columns.Ngaykedon);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.Ngaykedon, value);
			}
		}

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06002DD9 RID: 11737 RVA: 0x000AFCBC File Offset: 0x000ADEBC
		// (set) Token: 0x06002DDA RID: 11738 RVA: 0x000AFCD9 File Offset: 0x000ADED9
		[Bindable(true)]
		[XmlAttribute("DaDung")]
		public byte? DaDung
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaDonthuoc.Columns.DaDung);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.DaDung, value);
			}
		}

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06002DDB RID: 11739 RVA: 0x000AFCF0 File Offset: 0x000ADEF0
		// (set) Token: 0x06002DDC RID: 11740 RVA: 0x000AFD0D File Offset: 0x000ADF0D
		[Bindable(true)]
		[XmlAttribute("NgayDung")]
		public DateTime? NgayDung
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuoc.Columns.NgayDung);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.NgayDung, value);
			}
		}

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06002DDD RID: 11741 RVA: 0x000AFD24 File Offset: 0x000ADF24
		// (set) Token: 0x06002DDE RID: 11742 RVA: 0x000AFD41 File Offset: 0x000ADF41
		[XmlAttribute("NgayCapphat")]
		[Bindable(true)]
		public DateTime? NgayCapphat
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuoc.Columns.NgayCapphat);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.NgayCapphat, value);
			}
		}

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06002DDF RID: 11743 RVA: 0x000AFD58 File Offset: 0x000ADF58
		// (set) Token: 0x06002DE0 RID: 11744 RVA: 0x000AFD75 File Offset: 0x000ADF75
		[Bindable(true)]
		[XmlAttribute("NguoiCapphat")]
		public string NguoiCapphat
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.NguoiCapphat);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.NguoiCapphat, value);
			}
		}

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06002DE1 RID: 11745 RVA: 0x000AFD88 File Offset: 0x000ADF88
		// (set) Token: 0x06002DE2 RID: 11746 RVA: 0x000AFDA5 File Offset: 0x000ADFA5
		[XmlAttribute("NguoiChot")]
		[Bindable(true)]
		public string NguoiChot
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.NguoiChot);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.NguoiChot, value);
			}
		}

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06002DE3 RID: 11747 RVA: 0x000AFDB8 File Offset: 0x000ADFB8
		// (set) Token: 0x06002DE4 RID: 11748 RVA: 0x000AFDD5 File Offset: 0x000ADFD5
		[XmlAttribute("NgayChot")]
		[Bindable(true)]
		public DateTime? NgayChot
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuoc.Columns.NgayChot);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.NgayChot, value);
			}
		}

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06002DE5 RID: 11749 RVA: 0x000AFDEC File Offset: 0x000ADFEC
		// (set) Token: 0x06002DE6 RID: 11750 RVA: 0x000AFE09 File Offset: 0x000AE009
		[Bindable(true)]
		[XmlAttribute("HuyDonthuoc")]
		public byte? HuyDonthuoc
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaDonthuoc.Columns.HuyDonthuoc);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.HuyDonthuoc, value);
			}
		}

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06002DE7 RID: 11751 RVA: 0x000AFE20 File Offset: 0x000AE020
		// (set) Token: 0x06002DE8 RID: 11752 RVA: 0x000AFE3D File Offset: 0x000AE03D
		[Bindable(true)]
		[XmlAttribute("NgayHuydon")]
		public DateTime? NgayHuydon
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuoc.Columns.NgayHuydon);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.NgayHuydon, value);
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06002DE9 RID: 11753 RVA: 0x000AFE54 File Offset: 0x000AE054
		// (set) Token: 0x06002DEA RID: 11754 RVA: 0x000AFE71 File Offset: 0x000AE071
		[XmlAttribute("NguoiHuydon")]
		[Bindable(true)]
		public string NguoiHuydon
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.NguoiHuydon);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.NguoiHuydon, value);
			}
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x06002DEB RID: 11755 RVA: 0x000AFE84 File Offset: 0x000AE084
		// (set) Token: 0x06002DEC RID: 11756 RVA: 0x000AFEA1 File Offset: 0x000AE0A1
		[XmlAttribute("LydoHuydon")]
		[Bindable(true)]
		public string LydoHuydon
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.LydoHuydon);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.LydoHuydon, value);
			}
		}

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x000AFEB4 File Offset: 0x000AE0B4
		// (set) Token: 0x06002DEE RID: 11758 RVA: 0x000AFED1 File Offset: 0x000AE0D1
		[XmlAttribute("TrangthaiTong")]
		[Bindable(true)]
		public byte? TrangthaiTong
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaDonthuoc.Columns.TrangthaiTong);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.TrangthaiTong, value);
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06002DEF RID: 11759 RVA: 0x000AFEE8 File Offset: 0x000AE0E8
		// (set) Token: 0x06002DF0 RID: 11760 RVA: 0x000AFF05 File Offset: 0x000AE105
		[Bindable(true)]
		[XmlAttribute("IdHoadon")]
		public long? IdHoadon
		{
			get
			{
				return base.GetColumnValue<long?>(MethaDonthuoc.Columns.IdHoadon);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.IdHoadon, value);
			}
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06002DF1 RID: 11761 RVA: 0x000AFF1C File Offset: 0x000AE11C
		// (set) Token: 0x06002DF2 RID: 11762 RVA: 0x000AFF39 File Offset: 0x000AE139
		[Bindable(true)]
		[XmlAttribute("IdGoi")]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(MethaDonthuoc.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.IdGoi, value);
			}
		}

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x06002DF3 RID: 11763 RVA: 0x000AFF50 File Offset: 0x000AE150
		// (set) Token: 0x06002DF4 RID: 11764 RVA: 0x000AFF6D File Offset: 0x000AE16D
		[Bindable(true)]
		[XmlAttribute("TrongGoi")]
		public byte? TrongGoi
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaDonthuoc.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.TrongGoi, value);
			}
		}

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x06002DF5 RID: 11765 RVA: 0x000AFF84 File Offset: 0x000AE184
		// (set) Token: 0x06002DF6 RID: 11766 RVA: 0x000AFFA1 File Offset: 0x000AE1A1
		[Bindable(true)]
		[XmlAttribute("IdDoituong")]
		public short? IdDoituong
		{
			get
			{
				return base.GetColumnValue<short?>(MethaDonthuoc.Columns.IdDoituong);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.IdDoituong, value);
			}
		}

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06002DF7 RID: 11767 RVA: 0x000AFFB8 File Offset: 0x000AE1B8
		// (set) Token: 0x06002DF8 RID: 11768 RVA: 0x000AFFD5 File Offset: 0x000AE1D5
		[XmlAttribute("IdThe")]
		[Bindable(true)]
		public long? IdThe
		{
			get
			{
				return base.GetColumnValue<long?>(MethaDonthuoc.Columns.IdThe);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.IdThe, value);
			}
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x000AFFEC File Offset: 0x000AE1EC
		// (set) Token: 0x06002DFA RID: 11770 RVA: 0x000B0009 File Offset: 0x000AE209
		[XmlAttribute("CosoDtri")]
		[Bindable(true)]
		public int? CosoDtri
		{
			get
			{
				return base.GetColumnValue<int?>(MethaDonthuoc.Columns.CosoDtri);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.CosoDtri, value);
			}
		}

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06002DFB RID: 11771 RVA: 0x000B0020 File Offset: 0x000AE220
		// (set) Token: 0x06002DFC RID: 11772 RVA: 0x000B003D File Offset: 0x000AE23D
		[Bindable(true)]
		[XmlAttribute("LoidanBacsy")]
		public string LoidanBacsy
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.LoidanBacsy);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.LoidanBacsy, value);
			}
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06002DFD RID: 11773 RVA: 0x000B0050 File Offset: 0x000AE250
		// (set) Token: 0x06002DFE RID: 11774 RVA: 0x000B006D File Offset: 0x000AE26D
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.MotaThem, value);
			}
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06002DFF RID: 11775 RVA: 0x000B0080 File Offset: 0x000AE280
		// (set) Token: 0x06002E00 RID: 11776 RVA: 0x000B009D File Offset: 0x000AE29D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x06002E01 RID: 11777 RVA: 0x000B00B0 File Offset: 0x000AE2B0
		// (set) Token: 0x06002E02 RID: 11778 RVA: 0x000B00CD File Offset: 0x000AE2CD
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuoc.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.NgayTao, value);
			}
		}

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x06002E03 RID: 11779 RVA: 0x000B00E4 File Offset: 0x000AE2E4
		// (set) Token: 0x06002E04 RID: 11780 RVA: 0x000B0101 File Offset: 0x000AE301
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x06002E05 RID: 11781 RVA: 0x000B0114 File Offset: 0x000AE314
		// (set) Token: 0x06002E06 RID: 11782 RVA: 0x000B0131 File Offset: 0x000AE331
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuoc.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.NgaySua, value);
			}
		}

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x06002E07 RID: 11783 RVA: 0x000B0148 File Offset: 0x000AE348
		// (set) Token: 0x06002E08 RID: 11784 RVA: 0x000B0165 File Offset: 0x000AE365
		[Bindable(true)]
		[XmlAttribute("IpMacSua")]
		public string IpMacSua
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.IpMacSua);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.IpMacSua, value);
			}
		}

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x06002E09 RID: 11785 RVA: 0x000B0178 File Offset: 0x000AE378
		// (set) Token: 0x06002E0A RID: 11786 RVA: 0x000B0195 File Offset: 0x000AE395
		[XmlAttribute("IpMacTao")]
		[Bindable(true)]
		public string IpMacTao
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.IpMacTao);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.IpMacTao, value);
			}
		}

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x06002E0B RID: 11787 RVA: 0x000B01A8 File Offset: 0x000AE3A8
		// (set) Token: 0x06002E0C RID: 11788 RVA: 0x000B01C5 File Offset: 0x000AE3C5
		[Bindable(true)]
		[XmlAttribute("LastAction")]
		public string LastAction
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuoc.Columns.LastAction);
			}
			set
			{
				base.SetColumnValue(MethaDonthuoc.Columns.LastAction, value);
			}
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x000B01D8 File Offset: 0x000AE3D8
		public static void Insert(long varIdDonthuoc, long? varIdKham, string varMaDieutri, long varIdBenhnhan, string varMaLoaikham, string varMaDonthuoc, short? varIdBacsyKedon, short? varIdPhongkham, byte? varTrangThai, DateTime? varNgaykedon, byte? varDaDung, DateTime? varNgayDung, DateTime? varNgayCapphat, string varNguoiCapphat, string varNguoiChot, DateTime? varNgayChot, byte? varHuyDonthuoc, DateTime? varNgayHuydon, string varNguoiHuydon, string varLydoHuydon, byte? varTrangthaiTong, long? varIdHoadon, int? varIdGoi, byte? varTrongGoi, short? varIdDoituong, long? varIdThe, int? varCosoDtri, string varLoidanBacsy, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMacSua, string varIpMacTao, string varLastAction)
		{
			MethaDonthuoc methaDonthuoc = new MethaDonthuoc();
			methaDonthuoc.IdDonthuoc = varIdDonthuoc;
			methaDonthuoc.IdKham = varIdKham;
			methaDonthuoc.MaDieutri = varMaDieutri;
			methaDonthuoc.IdBenhnhan = varIdBenhnhan;
			methaDonthuoc.MaLoaikham = varMaLoaikham;
			methaDonthuoc.MaDonthuoc = varMaDonthuoc;
			methaDonthuoc.IdBacsyKedon = varIdBacsyKedon;
			methaDonthuoc.IdPhongkham = varIdPhongkham;
			methaDonthuoc.TrangThai = varTrangThai;
			methaDonthuoc.Ngaykedon = varNgaykedon;
			methaDonthuoc.DaDung = varDaDung;
			methaDonthuoc.NgayDung = varNgayDung;
			methaDonthuoc.NgayCapphat = varNgayCapphat;
			methaDonthuoc.NguoiCapphat = varNguoiCapphat;
			methaDonthuoc.NguoiChot = varNguoiChot;
			methaDonthuoc.NgayChot = varNgayChot;
			methaDonthuoc.HuyDonthuoc = varHuyDonthuoc;
			methaDonthuoc.NgayHuydon = varNgayHuydon;
			methaDonthuoc.NguoiHuydon = varNguoiHuydon;
			methaDonthuoc.LydoHuydon = varLydoHuydon;
			methaDonthuoc.TrangthaiTong = varTrangthaiTong;
			methaDonthuoc.IdHoadon = varIdHoadon;
			methaDonthuoc.IdGoi = varIdGoi;
			methaDonthuoc.TrongGoi = varTrongGoi;
			methaDonthuoc.IdDoituong = varIdDoituong;
			methaDonthuoc.IdThe = varIdThe;
			methaDonthuoc.CosoDtri = varCosoDtri;
			methaDonthuoc.LoidanBacsy = varLoidanBacsy;
			methaDonthuoc.MotaThem = varMotaThem;
			methaDonthuoc.NguoiTao = varNguoiTao;
			methaDonthuoc.NgayTao = varNgayTao;
			methaDonthuoc.NguoiSua = varNguoiSua;
			methaDonthuoc.NgaySua = varNgaySua;
			methaDonthuoc.IpMacSua = varIpMacSua;
			methaDonthuoc.IpMacTao = varIpMacTao;
			methaDonthuoc.LastAction = varLastAction;
			if (HttpContext.Current != null)
			{
				methaDonthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				methaDonthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x000B036C File Offset: 0x000AE56C
		public static void Update(long varIdDonthuoc, long? varIdKham, string varMaDieutri, long varIdBenhnhan, string varMaLoaikham, string varMaDonthuoc, short? varIdBacsyKedon, short? varIdPhongkham, byte? varTrangThai, DateTime? varNgaykedon, byte? varDaDung, DateTime? varNgayDung, DateTime? varNgayCapphat, string varNguoiCapphat, string varNguoiChot, DateTime? varNgayChot, byte? varHuyDonthuoc, DateTime? varNgayHuydon, string varNguoiHuydon, string varLydoHuydon, byte? varTrangthaiTong, long? varIdHoadon, int? varIdGoi, byte? varTrongGoi, short? varIdDoituong, long? varIdThe, int? varCosoDtri, string varLoidanBacsy, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMacSua, string varIpMacTao, string varLastAction)
		{
			MethaDonthuoc methaDonthuoc = new MethaDonthuoc();
			methaDonthuoc.IdDonthuoc = varIdDonthuoc;
			methaDonthuoc.IdKham = varIdKham;
			methaDonthuoc.MaDieutri = varMaDieutri;
			methaDonthuoc.IdBenhnhan = varIdBenhnhan;
			methaDonthuoc.MaLoaikham = varMaLoaikham;
			methaDonthuoc.MaDonthuoc = varMaDonthuoc;
			methaDonthuoc.IdBacsyKedon = varIdBacsyKedon;
			methaDonthuoc.IdPhongkham = varIdPhongkham;
			methaDonthuoc.TrangThai = varTrangThai;
			methaDonthuoc.Ngaykedon = varNgaykedon;
			methaDonthuoc.DaDung = varDaDung;
			methaDonthuoc.NgayDung = varNgayDung;
			methaDonthuoc.NgayCapphat = varNgayCapphat;
			methaDonthuoc.NguoiCapphat = varNguoiCapphat;
			methaDonthuoc.NguoiChot = varNguoiChot;
			methaDonthuoc.NgayChot = varNgayChot;
			methaDonthuoc.HuyDonthuoc = varHuyDonthuoc;
			methaDonthuoc.NgayHuydon = varNgayHuydon;
			methaDonthuoc.NguoiHuydon = varNguoiHuydon;
			methaDonthuoc.LydoHuydon = varLydoHuydon;
			methaDonthuoc.TrangthaiTong = varTrangthaiTong;
			methaDonthuoc.IdHoadon = varIdHoadon;
			methaDonthuoc.IdGoi = varIdGoi;
			methaDonthuoc.TrongGoi = varTrongGoi;
			methaDonthuoc.IdDoituong = varIdDoituong;
			methaDonthuoc.IdThe = varIdThe;
			methaDonthuoc.CosoDtri = varCosoDtri;
			methaDonthuoc.LoidanBacsy = varLoidanBacsy;
			methaDonthuoc.MotaThem = varMotaThem;
			methaDonthuoc.NguoiTao = varNguoiTao;
			methaDonthuoc.NgayTao = varNgayTao;
			methaDonthuoc.NguoiSua = varNguoiSua;
			methaDonthuoc.NgaySua = varNgaySua;
			methaDonthuoc.IpMacSua = varIpMacSua;
			methaDonthuoc.IpMacTao = varIpMacTao;
			methaDonthuoc.LastAction = varLastAction;
			methaDonthuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				methaDonthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				methaDonthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x06002E0F RID: 11791 RVA: 0x000B0508 File Offset: 0x000AE708
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[0];
			}
		}

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x06002E10 RID: 11792 RVA: 0x000B052C File Offset: 0x000AE72C
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[1];
			}
		}

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x06002E11 RID: 11793 RVA: 0x000B0550 File Offset: 0x000AE750
		public static TableSchema.TableColumn MaDieutriColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[2];
			}
		}

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x06002E12 RID: 11794 RVA: 0x000B0574 File Offset: 0x000AE774
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[3];
			}
		}

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x06002E13 RID: 11795 RVA: 0x000B0598 File Offset: 0x000AE798
		public static TableSchema.TableColumn MaLoaikhamColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[4];
			}
		}

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x06002E14 RID: 11796 RVA: 0x000B05BC File Offset: 0x000AE7BC
		public static TableSchema.TableColumn MaDonthuocColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[5];
			}
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x06002E15 RID: 11797 RVA: 0x000B05E0 File Offset: 0x000AE7E0
		public static TableSchema.TableColumn IdBacsyKedonColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[6];
			}
		}

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06002E16 RID: 11798 RVA: 0x000B0604 File Offset: 0x000AE804
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[7];
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x06002E17 RID: 11799 RVA: 0x000B0628 File Offset: 0x000AE828
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[8];
			}
		}

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06002E18 RID: 11800 RVA: 0x000B064C File Offset: 0x000AE84C
		public static TableSchema.TableColumn NgaykedonColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[9];
			}
		}

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06002E19 RID: 11801 RVA: 0x000B0670 File Offset: 0x000AE870
		public static TableSchema.TableColumn DaDungColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[10];
			}
		}

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x000B0694 File Offset: 0x000AE894
		public static TableSchema.TableColumn NgayDungColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[11];
			}
		}

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x06002E1B RID: 11803 RVA: 0x000B06B8 File Offset: 0x000AE8B8
		public static TableSchema.TableColumn NgayCapphatColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[12];
			}
		}

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06002E1C RID: 11804 RVA: 0x000B06DC File Offset: 0x000AE8DC
		public static TableSchema.TableColumn NguoiCapphatColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[13];
			}
		}

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06002E1D RID: 11805 RVA: 0x000B0700 File Offset: 0x000AE900
		public static TableSchema.TableColumn NguoiChotColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[14];
			}
		}

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x06002E1E RID: 11806 RVA: 0x000B0724 File Offset: 0x000AE924
		public static TableSchema.TableColumn NgayChotColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[15];
			}
		}

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x06002E1F RID: 11807 RVA: 0x000B0748 File Offset: 0x000AE948
		public static TableSchema.TableColumn HuyDonthuocColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[16];
			}
		}

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x06002E20 RID: 11808 RVA: 0x000B076C File Offset: 0x000AE96C
		public static TableSchema.TableColumn NgayHuydonColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[17];
			}
		}

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x06002E21 RID: 11809 RVA: 0x000B0790 File Offset: 0x000AE990
		public static TableSchema.TableColumn NguoiHuydonColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[18];
			}
		}

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x06002E22 RID: 11810 RVA: 0x000B07B4 File Offset: 0x000AE9B4
		public static TableSchema.TableColumn LydoHuydonColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[19];
			}
		}

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x06002E23 RID: 11811 RVA: 0x000B07D8 File Offset: 0x000AE9D8
		public static TableSchema.TableColumn TrangthaiTongColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[20];
			}
		}

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x000B07FC File Offset: 0x000AE9FC
		public static TableSchema.TableColumn IdHoadonColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[21];
			}
		}

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x06002E25 RID: 11813 RVA: 0x000B0820 File Offset: 0x000AEA20
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[22];
			}
		}

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x06002E26 RID: 11814 RVA: 0x000B0844 File Offset: 0x000AEA44
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[23];
			}
		}

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x06002E27 RID: 11815 RVA: 0x000B0868 File Offset: 0x000AEA68
		public static TableSchema.TableColumn IdDoituongColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[24];
			}
		}

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x06002E28 RID: 11816 RVA: 0x000B088C File Offset: 0x000AEA8C
		public static TableSchema.TableColumn IdTheColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[25];
			}
		}

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x06002E29 RID: 11817 RVA: 0x000B08B0 File Offset: 0x000AEAB0
		public static TableSchema.TableColumn CosoDtriColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[26];
			}
		}

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x06002E2A RID: 11818 RVA: 0x000B08D4 File Offset: 0x000AEAD4
		public static TableSchema.TableColumn LoidanBacsyColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[27];
			}
		}

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x06002E2B RID: 11819 RVA: 0x000B08F8 File Offset: 0x000AEAF8
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[28];
			}
		}

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x06002E2C RID: 11820 RVA: 0x000B091C File Offset: 0x000AEB1C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[29];
			}
		}

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x06002E2D RID: 11821 RVA: 0x000B0940 File Offset: 0x000AEB40
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[30];
			}
		}

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x06002E2E RID: 11822 RVA: 0x000B0964 File Offset: 0x000AEB64
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[31];
			}
		}

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x06002E2F RID: 11823 RVA: 0x000B0988 File Offset: 0x000AEB88
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[32];
			}
		}

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x06002E30 RID: 11824 RVA: 0x000B09AC File Offset: 0x000AEBAC
		public static TableSchema.TableColumn IpMacSuaColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[33];
			}
		}

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x06002E31 RID: 11825 RVA: 0x000B09D0 File Offset: 0x000AEBD0
		public static TableSchema.TableColumn IpMacTaoColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[34];
			}
		}

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x06002E32 RID: 11826 RVA: 0x000B09F4 File Offset: 0x000AEBF4
		public static TableSchema.TableColumn LastActionColumn
		{
			get
			{
				return MethaDonthuoc.Schema.Columns[35];
			}
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x000B0A18 File Offset: 0x000AEC18
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x000B0A30 File Offset: 0x000AEC30
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002E35 RID: 11829 RVA: 0x000B0A48 File Offset: 0x000AEC48
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002E36 RID: 11830 RVA: 0x000B0A50 File Offset: 0x000AEC50
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002E37 RID: 11831 RVA: 0x000B0A59 File Offset: 0x000AEC59
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x000B0A62 File Offset: 0x000AEC62
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002E39 RID: 11833 RVA: 0x000B0A6C File Offset: 0x000AEC6C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002E3A RID: 11834 RVA: 0x000B0A84 File Offset: 0x000AEC84
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002E3B RID: 11835 RVA: 0x000B0A9C File Offset: 0x000AEC9C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002E3C RID: 11836 RVA: 0x000B0AB4 File Offset: 0x000AECB4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x000B0ACC File Offset: 0x000AECCC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002E3E RID: 11838 RVA: 0x000B0AE4 File Offset: 0x000AECE4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002E3F RID: 11839 RVA: 0x000B0AFB File Offset: 0x000AECFB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002E40 RID: 11840 RVA: 0x000B0B03 File Offset: 0x000AED03
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002E41 RID: 11841 RVA: 0x000B0B0B File Offset: 0x000AED0B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002E42 RID: 11842 RVA: 0x000B0B14 File Offset: 0x000AED14
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002E43 RID: 11843 RVA: 0x000B0B2C File Offset: 0x000AED2C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002E44 RID: 11844 RVA: 0x000B0B44 File Offset: 0x000AED44
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x000B0B5C File Offset: 0x000AED5C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x000B0B73 File Offset: 0x000AED73
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002E47 RID: 11847 RVA: 0x000B0B80 File Offset: 0x000AED80
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x000B0B98 File Offset: 0x000AED98
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x000B0BB0 File Offset: 0x000AEDB0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002E4A RID: 11850 RVA: 0x000B0BC8 File Offset: 0x000AEDC8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x000B0BE0 File Offset: 0x000AEDE0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002E4C RID: 11852 RVA: 0x000B0BF8 File Offset: 0x000AEDF8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002E4D RID: 11853 RVA: 0x000B0C04 File Offset: 0x000AEE04
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x000B0C1B File Offset: 0x000AEE1B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002E4F RID: 11855 RVA: 0x000B0C24 File Offset: 0x000AEE24
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x000B0C30 File Offset: 0x000AEE30
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x000B0C47 File Offset: 0x000AEE47
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002E52 RID: 11858 RVA: 0x000B0C4F File Offset: 0x000AEE4F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002E53 RID: 11859 RVA: 0x000B0C57 File Offset: 0x000AEE57
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x000B0C60 File Offset: 0x000AEE60
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x000B0C77 File Offset: 0x000AEE77
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x000B0C80 File Offset: 0x000AEE80
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x000B0C97 File Offset: 0x000AEE97
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x000B0CA0 File Offset: 0x000AEEA0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x000B0CB8 File Offset: 0x000AEEB8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002E5A RID: 11866 RVA: 0x000B0CD0 File Offset: 0x000AEED0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000154 RID: 340
		public struct Columns
		{
			// Token: 0x040009BD RID: 2493
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x040009BE RID: 2494
			public static string IdKham = "id_kham";

			// Token: 0x040009BF RID: 2495
			public static string MaDieutri = "ma_dieutri";

			// Token: 0x040009C0 RID: 2496
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040009C1 RID: 2497
			public static string MaLoaikham = "ma_loaikham";

			// Token: 0x040009C2 RID: 2498
			public static string MaDonthuoc = "ma_donthuoc";

			// Token: 0x040009C3 RID: 2499
			public static string IdBacsyKedon = "id_bacsy_kedon";

			// Token: 0x040009C4 RID: 2500
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x040009C5 RID: 2501
			public static string TrangThai = "trang_thai";

			// Token: 0x040009C6 RID: 2502
			public static string Ngaykedon = "ngaykedon";

			// Token: 0x040009C7 RID: 2503
			public static string DaDung = "da_dung";

			// Token: 0x040009C8 RID: 2504
			public static string NgayDung = "ngay_dung";

			// Token: 0x040009C9 RID: 2505
			public static string NgayCapphat = "ngay_capphat";

			// Token: 0x040009CA RID: 2506
			public static string NguoiCapphat = "nguoi_capphat";

			// Token: 0x040009CB RID: 2507
			public static string NguoiChot = "nguoi_chot";

			// Token: 0x040009CC RID: 2508
			public static string NgayChot = "ngay_chot";

			// Token: 0x040009CD RID: 2509
			public static string HuyDonthuoc = "huy_donthuoc";

			// Token: 0x040009CE RID: 2510
			public static string NgayHuydon = "ngay_huydon";

			// Token: 0x040009CF RID: 2511
			public static string NguoiHuydon = "nguoi_huydon";

			// Token: 0x040009D0 RID: 2512
			public static string LydoHuydon = "lydo_huydon";

			// Token: 0x040009D1 RID: 2513
			public static string TrangthaiTong = "trangthai_tong";

			// Token: 0x040009D2 RID: 2514
			public static string IdHoadon = "id_hoadon";

			// Token: 0x040009D3 RID: 2515
			public static string IdGoi = "id_goi";

			// Token: 0x040009D4 RID: 2516
			public static string TrongGoi = "trong_goi";

			// Token: 0x040009D5 RID: 2517
			public static string IdDoituong = "id_doituong";

			// Token: 0x040009D6 RID: 2518
			public static string IdThe = "id_the";

			// Token: 0x040009D7 RID: 2519
			public static string CosoDtri = "coso_dtri";

			// Token: 0x040009D8 RID: 2520
			public static string LoidanBacsy = "loidan_bacsy";

			// Token: 0x040009D9 RID: 2521
			public static string MotaThem = "mota_them";

			// Token: 0x040009DA RID: 2522
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040009DB RID: 2523
			public static string NgayTao = "ngay_tao";

			// Token: 0x040009DC RID: 2524
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040009DD RID: 2525
			public static string NgaySua = "ngay_sua";

			// Token: 0x040009DE RID: 2526
			public static string IpMacSua = "ip_mac_sua";

			// Token: 0x040009DF RID: 2527
			public static string IpMacTao = "ip_mac_tao";

			// Token: 0x040009E0 RID: 2528
			public static string LastAction = "last_action";
		}
	}
}
