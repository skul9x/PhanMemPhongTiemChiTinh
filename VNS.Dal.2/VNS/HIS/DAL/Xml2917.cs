using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002E0 RID: 736
	[Serializable]
	public class Xml2917 : ActiveRecord<Xml2917>, IActiveRecord, IRecordBase
	{
		// Token: 0x06005CC4 RID: 23748 RVA: 0x00176DC0 File Offset: 0x00174FC0
		public Xml2917()
		{
			Xml2917.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005CC5 RID: 23749 RVA: 0x00176DDF File Offset: 0x00174FDF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06005CC6 RID: 23750 RVA: 0x00176DEC File Offset: 0x00174FEC
		public Xml2917(bool useDatabaseDefaults)
		{
			Xml2917.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005CC7 RID: 23751 RVA: 0x00176E1E File Offset: 0x0017501E
		public Xml2917(object keyID)
		{
			Xml2917.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005CC8 RID: 23752 RVA: 0x00176E3E File Offset: 0x0017503E
		public Xml2917(string columnName, object columnValue)
		{
			Xml2917.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06005CC9 RID: 23753 RVA: 0x00176E5F File Offset: 0x0017505F
		protected static void SetSQLProps()
		{
			Xml2917.GetTableSchema();
		}

		// Token: 0x06005CCA RID: 23754 RVA: 0x00176E68 File Offset: 0x00175068
		public static Query CreateQuery()
		{
			return new Query(Xml2917.Schema);
		}

		// Token: 0x1700209F RID: 8351
		// (get) Token: 0x06005CCB RID: 23755 RVA: 0x00176E84 File Offset: 0x00175084
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<Xml2917>.BaseSchema == null)
				{
					Xml2917.SetSQLProps();
				}
				return RecordBase<Xml2917>.BaseSchema;
			}
		}

		// Token: 0x06005CCC RID: 23756 RVA: 0x00176EB0 File Offset: 0x001750B0
		private static void GetTableSchema()
		{
			if (!RecordBase<Xml2917>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("XML_2_917", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ID_XML2";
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
				tableColumn2.ColumnName = "MA_LK";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "STT";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "MA_THUOC";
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
				tableColumn5.ColumnName = "MA_NHOM";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 20;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "TEN_THUOC";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 1024;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "DON_VI_TINH";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "HAM_LUONG";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 1024;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "DUONG_DUNG";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 4;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "LIEU_DUNG";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 255;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "SO_DANG_KY";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 255;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "SO_LUONG";
				tableColumn12.DataType = DbType.Double;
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
				tableColumn13.ColumnName = "DON_GIA";
				tableColumn13.DataType = DbType.Decimal;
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
				tableColumn14.ColumnName = "TYLE_TT";
				tableColumn14.DataType = DbType.Int32;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "THANH_TIEN";
				tableColumn15.DataType = DbType.Decimal;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "MA_KHOA";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "MA_BAC_SI";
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
				tableColumn18.ColumnName = "MA_BENH";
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
				tableColumn19.ColumnName = "NGAY_YL";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 12;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "MA_PTTT";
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
				tableColumn21.ColumnName = "TT_THAU";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 25;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "PHAM_VI";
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
				tableColumn23.ColumnName = "MUC_HUONG";
				tableColumn23.DataType = DbType.Decimal;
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
				tableColumn24.ColumnName = "T_NGUONKHAC";
				tableColumn24.DataType = DbType.Decimal;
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
				tableColumn25.ColumnName = "T_BNTT";
				tableColumn25.DataType = DbType.Decimal;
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
				tableColumn26.ColumnName = "T_BHTT";
				tableColumn26.DataType = DbType.Decimal;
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
				tableColumn27.ColumnName = "T_BNCCT";
				tableColumn27.DataType = DbType.Decimal;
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
				tableColumn28.ColumnName = "T_NGOAIDS";
				tableColumn28.DataType = DbType.Decimal;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				RecordBase<Xml2917>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("XML_2_917", table);
			}
		}

		// Token: 0x170020A0 RID: 8352
		// (get) Token: 0x06005CCD RID: 23757 RVA: 0x00177CBC File Offset: 0x00175EBC
		// (set) Token: 0x06005CCE RID: 23758 RVA: 0x00177CD9 File Offset: 0x00175ED9
		[XmlAttribute("IdXML2")]
		[Bindable(true)]
		public long IdXML2
		{
			get
			{
				return base.GetColumnValue<long>(Xml2917.Columns.IdXML2);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.IdXML2, value);
			}
		}

		// Token: 0x170020A1 RID: 8353
		// (get) Token: 0x06005CCF RID: 23759 RVA: 0x00177CF0 File Offset: 0x00175EF0
		// (set) Token: 0x06005CD0 RID: 23760 RVA: 0x00177D0D File Offset: 0x00175F0D
		[Bindable(true)]
		[XmlAttribute("MaLk")]
		public string MaLk
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.MaLk);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.MaLk, value);
			}
		}

		// Token: 0x170020A2 RID: 8354
		// (get) Token: 0x06005CD1 RID: 23761 RVA: 0x00177D20 File Offset: 0x00175F20
		// (set) Token: 0x06005CD2 RID: 23762 RVA: 0x00177D3D File Offset: 0x00175F3D
		[XmlAttribute("Stt")]
		[Bindable(true)]
		public int? Stt
		{
			get
			{
				return base.GetColumnValue<int?>(Xml2917.Columns.Stt);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.Stt, value);
			}
		}

		// Token: 0x170020A3 RID: 8355
		// (get) Token: 0x06005CD3 RID: 23763 RVA: 0x00177D54 File Offset: 0x00175F54
		// (set) Token: 0x06005CD4 RID: 23764 RVA: 0x00177D71 File Offset: 0x00175F71
		[XmlAttribute("MaThuoc")]
		[Bindable(true)]
		public string MaThuoc
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.MaThuoc);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.MaThuoc, value);
			}
		}

		// Token: 0x170020A4 RID: 8356
		// (get) Token: 0x06005CD5 RID: 23765 RVA: 0x00177D84 File Offset: 0x00175F84
		// (set) Token: 0x06005CD6 RID: 23766 RVA: 0x00177DA1 File Offset: 0x00175FA1
		[Bindable(true)]
		[XmlAttribute("MaNhom")]
		public string MaNhom
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.MaNhom);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.MaNhom, value);
			}
		}

		// Token: 0x170020A5 RID: 8357
		// (get) Token: 0x06005CD7 RID: 23767 RVA: 0x00177DB4 File Offset: 0x00175FB4
		// (set) Token: 0x06005CD8 RID: 23768 RVA: 0x00177DD1 File Offset: 0x00175FD1
		[XmlAttribute("TenThuoc")]
		[Bindable(true)]
		public string TenThuoc
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.TenThuoc);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.TenThuoc, value);
			}
		}

		// Token: 0x170020A6 RID: 8358
		// (get) Token: 0x06005CD9 RID: 23769 RVA: 0x00177DE4 File Offset: 0x00175FE4
		// (set) Token: 0x06005CDA RID: 23770 RVA: 0x00177E01 File Offset: 0x00176001
		[XmlAttribute("DonViTinh")]
		[Bindable(true)]
		public string DonViTinh
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.DonViTinh);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.DonViTinh, value);
			}
		}

		// Token: 0x170020A7 RID: 8359
		// (get) Token: 0x06005CDB RID: 23771 RVA: 0x00177E14 File Offset: 0x00176014
		// (set) Token: 0x06005CDC RID: 23772 RVA: 0x00177E31 File Offset: 0x00176031
		[Bindable(true)]
		[XmlAttribute("HamLuong")]
		public string HamLuong
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.HamLuong);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.HamLuong, value);
			}
		}

		// Token: 0x170020A8 RID: 8360
		// (get) Token: 0x06005CDD RID: 23773 RVA: 0x00177E44 File Offset: 0x00176044
		// (set) Token: 0x06005CDE RID: 23774 RVA: 0x00177E61 File Offset: 0x00176061
		[Bindable(true)]
		[XmlAttribute("DuongDung")]
		public string DuongDung
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.DuongDung);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.DuongDung, value);
			}
		}

		// Token: 0x170020A9 RID: 8361
		// (get) Token: 0x06005CDF RID: 23775 RVA: 0x00177E74 File Offset: 0x00176074
		// (set) Token: 0x06005CE0 RID: 23776 RVA: 0x00177E91 File Offset: 0x00176091
		[XmlAttribute("LieuDung")]
		[Bindable(true)]
		public string LieuDung
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.LieuDung);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.LieuDung, value);
			}
		}

		// Token: 0x170020AA RID: 8362
		// (get) Token: 0x06005CE1 RID: 23777 RVA: 0x00177EA4 File Offset: 0x001760A4
		// (set) Token: 0x06005CE2 RID: 23778 RVA: 0x00177EC1 File Offset: 0x001760C1
		[XmlAttribute("SoDangKy")]
		[Bindable(true)]
		public string SoDangKy
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.SoDangKy);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.SoDangKy, value);
			}
		}

		// Token: 0x170020AB RID: 8363
		// (get) Token: 0x06005CE3 RID: 23779 RVA: 0x00177ED4 File Offset: 0x001760D4
		// (set) Token: 0x06005CE4 RID: 23780 RVA: 0x00177EF1 File Offset: 0x001760F1
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public double? SoLuong
		{
			get
			{
				return base.GetColumnValue<double?>(Xml2917.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.SoLuong, value);
			}
		}

		// Token: 0x170020AC RID: 8364
		// (get) Token: 0x06005CE5 RID: 23781 RVA: 0x00177F08 File Offset: 0x00176108
		// (set) Token: 0x06005CE6 RID: 23782 RVA: 0x00177F25 File Offset: 0x00176125
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml2917.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.DonGia, value);
			}
		}

		// Token: 0x170020AD RID: 8365
		// (get) Token: 0x06005CE7 RID: 23783 RVA: 0x00177F3C File Offset: 0x0017613C
		// (set) Token: 0x06005CE8 RID: 23784 RVA: 0x00177F59 File Offset: 0x00176159
		[Bindable(true)]
		[XmlAttribute("TyleTt")]
		public int? TyleTt
		{
			get
			{
				return base.GetColumnValue<int?>(Xml2917.Columns.TyleTt);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.TyleTt, value);
			}
		}

		// Token: 0x170020AE RID: 8366
		// (get) Token: 0x06005CE9 RID: 23785 RVA: 0x00177F70 File Offset: 0x00176170
		// (set) Token: 0x06005CEA RID: 23786 RVA: 0x00177F8D File Offset: 0x0017618D
		[XmlAttribute("ThanhTien")]
		[Bindable(true)]
		public decimal? ThanhTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml2917.Columns.ThanhTien);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.ThanhTien, value);
			}
		}

		// Token: 0x170020AF RID: 8367
		// (get) Token: 0x06005CEB RID: 23787 RVA: 0x00177FA4 File Offset: 0x001761A4
		// (set) Token: 0x06005CEC RID: 23788 RVA: 0x00177FC1 File Offset: 0x001761C1
		[XmlAttribute("MaKhoa")]
		[Bindable(true)]
		public string MaKhoa
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.MaKhoa);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.MaKhoa, value);
			}
		}

		// Token: 0x170020B0 RID: 8368
		// (get) Token: 0x06005CED RID: 23789 RVA: 0x00177FD4 File Offset: 0x001761D4
		// (set) Token: 0x06005CEE RID: 23790 RVA: 0x00177FF1 File Offset: 0x001761F1
		[XmlAttribute("MaBacSi")]
		[Bindable(true)]
		public string MaBacSi
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.MaBacSi);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.MaBacSi, value);
			}
		}

		// Token: 0x170020B1 RID: 8369
		// (get) Token: 0x06005CEF RID: 23791 RVA: 0x00178004 File Offset: 0x00176204
		// (set) Token: 0x06005CF0 RID: 23792 RVA: 0x00178021 File Offset: 0x00176221
		[Bindable(true)]
		[XmlAttribute("MaBenh")]
		public string MaBenh
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.MaBenh);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.MaBenh, value);
			}
		}

		// Token: 0x170020B2 RID: 8370
		// (get) Token: 0x06005CF1 RID: 23793 RVA: 0x00178034 File Offset: 0x00176234
		// (set) Token: 0x06005CF2 RID: 23794 RVA: 0x00178051 File Offset: 0x00176251
		[XmlAttribute("NgayYl")]
		[Bindable(true)]
		public string NgayYl
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.NgayYl);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.NgayYl, value);
			}
		}

		// Token: 0x170020B3 RID: 8371
		// (get) Token: 0x06005CF3 RID: 23795 RVA: 0x00178064 File Offset: 0x00176264
		// (set) Token: 0x06005CF4 RID: 23796 RVA: 0x00178081 File Offset: 0x00176281
		[Bindable(true)]
		[XmlAttribute("MaPttt")]
		public int? MaPttt
		{
			get
			{
				return base.GetColumnValue<int?>(Xml2917.Columns.MaPttt);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.MaPttt, value);
			}
		}

		// Token: 0x170020B4 RID: 8372
		// (get) Token: 0x06005CF5 RID: 23797 RVA: 0x00178098 File Offset: 0x00176298
		// (set) Token: 0x06005CF6 RID: 23798 RVA: 0x001780B5 File Offset: 0x001762B5
		[Bindable(true)]
		[XmlAttribute("TtThau")]
		public string TtThau
		{
			get
			{
				return base.GetColumnValue<string>(Xml2917.Columns.TtThau);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.TtThau, value);
			}
		}

		// Token: 0x170020B5 RID: 8373
		// (get) Token: 0x06005CF7 RID: 23799 RVA: 0x001780C8 File Offset: 0x001762C8
		// (set) Token: 0x06005CF8 RID: 23800 RVA: 0x001780E5 File Offset: 0x001762E5
		[XmlAttribute("PhamVi")]
		[Bindable(true)]
		public int? PhamVi
		{
			get
			{
				return base.GetColumnValue<int?>(Xml2917.Columns.PhamVi);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.PhamVi, value);
			}
		}

		// Token: 0x170020B6 RID: 8374
		// (get) Token: 0x06005CF9 RID: 23801 RVA: 0x001780FC File Offset: 0x001762FC
		// (set) Token: 0x06005CFA RID: 23802 RVA: 0x00178119 File Offset: 0x00176319
		[Bindable(true)]
		[XmlAttribute("MucHuong")]
		public decimal? MucHuong
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml2917.Columns.MucHuong);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.MucHuong, value);
			}
		}

		// Token: 0x170020B7 RID: 8375
		// (get) Token: 0x06005CFB RID: 23803 RVA: 0x00178130 File Offset: 0x00176330
		// (set) Token: 0x06005CFC RID: 23804 RVA: 0x0017814D File Offset: 0x0017634D
		[XmlAttribute("TNguonkhac")]
		[Bindable(true)]
		public decimal? TNguonkhac
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml2917.Columns.TNguonkhac);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.TNguonkhac, value);
			}
		}

		// Token: 0x170020B8 RID: 8376
		// (get) Token: 0x06005CFD RID: 23805 RVA: 0x00178164 File Offset: 0x00176364
		// (set) Token: 0x06005CFE RID: 23806 RVA: 0x00178181 File Offset: 0x00176381
		[XmlAttribute("TBntt")]
		[Bindable(true)]
		public decimal? TBntt
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml2917.Columns.TBntt);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.TBntt, value);
			}
		}

		// Token: 0x170020B9 RID: 8377
		// (get) Token: 0x06005CFF RID: 23807 RVA: 0x00178198 File Offset: 0x00176398
		// (set) Token: 0x06005D00 RID: 23808 RVA: 0x001781B5 File Offset: 0x001763B5
		[Bindable(true)]
		[XmlAttribute("TBhtt")]
		public decimal? TBhtt
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml2917.Columns.TBhtt);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.TBhtt, value);
			}
		}

		// Token: 0x170020BA RID: 8378
		// (get) Token: 0x06005D01 RID: 23809 RVA: 0x001781CC File Offset: 0x001763CC
		// (set) Token: 0x06005D02 RID: 23810 RVA: 0x001781E9 File Offset: 0x001763E9
		[Bindable(true)]
		[XmlAttribute("TBncct")]
		public decimal? TBncct
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml2917.Columns.TBncct);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.TBncct, value);
			}
		}

		// Token: 0x170020BB RID: 8379
		// (get) Token: 0x06005D03 RID: 23811 RVA: 0x00178200 File Offset: 0x00176400
		// (set) Token: 0x06005D04 RID: 23812 RVA: 0x0017821D File Offset: 0x0017641D
		[XmlAttribute("TNgoaids")]
		[Bindable(true)]
		public decimal? TNgoaids
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml2917.Columns.TNgoaids);
			}
			set
			{
				base.SetColumnValue(Xml2917.Columns.TNgoaids, value);
			}
		}

		// Token: 0x06005D05 RID: 23813 RVA: 0x00178234 File Offset: 0x00176434
		public static void Insert(string varMaLk, int? varStt, string varMaThuoc, string varMaNhom, string varTenThuoc, string varDonViTinh, string varHamLuong, string varDuongDung, string varLieuDung, string varSoDangKy, double? varSoLuong, decimal? varDonGia, int? varTyleTt, decimal? varThanhTien, string varMaKhoa, string varMaBacSi, string varMaBenh, string varNgayYl, int? varMaPttt, string varTtThau, int? varPhamVi, decimal? varMucHuong, decimal? varTNguonkhac, decimal? varTBntt, decimal? varTBhtt, decimal? varTBncct, decimal? varTNgoaids)
		{
			Xml2917 xml = new Xml2917();
			xml.MaLk = varMaLk;
			xml.Stt = varStt;
			xml.MaThuoc = varMaThuoc;
			xml.MaNhom = varMaNhom;
			xml.TenThuoc = varTenThuoc;
			xml.DonViTinh = varDonViTinh;
			xml.HamLuong = varHamLuong;
			xml.DuongDung = varDuongDung;
			xml.LieuDung = varLieuDung;
			xml.SoDangKy = varSoDangKy;
			xml.SoLuong = varSoLuong;
			xml.DonGia = varDonGia;
			xml.TyleTt = varTyleTt;
			xml.ThanhTien = varThanhTien;
			xml.MaKhoa = varMaKhoa;
			xml.MaBacSi = varMaBacSi;
			xml.MaBenh = varMaBenh;
			xml.NgayYl = varNgayYl;
			xml.MaPttt = varMaPttt;
			xml.TtThau = varTtThau;
			xml.PhamVi = varPhamVi;
			xml.MucHuong = varMucHuong;
			xml.TNguonkhac = varTNguonkhac;
			xml.TBntt = varTBntt;
			xml.TBhtt = varTBhtt;
			xml.TBncct = varTBncct;
			xml.TNgoaids = varTNgoaids;
			if (HttpContext.Current != null)
			{
				xml.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				xml.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06005D06 RID: 23814 RVA: 0x00178378 File Offset: 0x00176578
		public static void Update(long varIdXML2, string varMaLk, int? varStt, string varMaThuoc, string varMaNhom, string varTenThuoc, string varDonViTinh, string varHamLuong, string varDuongDung, string varLieuDung, string varSoDangKy, double? varSoLuong, decimal? varDonGia, int? varTyleTt, decimal? varThanhTien, string varMaKhoa, string varMaBacSi, string varMaBenh, string varNgayYl, int? varMaPttt, string varTtThau, int? varPhamVi, decimal? varMucHuong, decimal? varTNguonkhac, decimal? varTBntt, decimal? varTBhtt, decimal? varTBncct, decimal? varTNgoaids)
		{
			Xml2917 xml = new Xml2917();
			xml.IdXML2 = varIdXML2;
			xml.MaLk = varMaLk;
			xml.Stt = varStt;
			xml.MaThuoc = varMaThuoc;
			xml.MaNhom = varMaNhom;
			xml.TenThuoc = varTenThuoc;
			xml.DonViTinh = varDonViTinh;
			xml.HamLuong = varHamLuong;
			xml.DuongDung = varDuongDung;
			xml.LieuDung = varLieuDung;
			xml.SoDangKy = varSoDangKy;
			xml.SoLuong = varSoLuong;
			xml.DonGia = varDonGia;
			xml.TyleTt = varTyleTt;
			xml.ThanhTien = varThanhTien;
			xml.MaKhoa = varMaKhoa;
			xml.MaBacSi = varMaBacSi;
			xml.MaBenh = varMaBenh;
			xml.NgayYl = varNgayYl;
			xml.MaPttt = varMaPttt;
			xml.TtThau = varTtThau;
			xml.PhamVi = varPhamVi;
			xml.MucHuong = varMucHuong;
			xml.TNguonkhac = varTNguonkhac;
			xml.TBntt = varTBntt;
			xml.TBhtt = varTBhtt;
			xml.TBncct = varTBncct;
			xml.TNgoaids = varTNgoaids;
			xml.IsNew = false;
			if (HttpContext.Current != null)
			{
				xml.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				xml.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170020BC RID: 8380
		// (get) Token: 0x06005D07 RID: 23815 RVA: 0x001784CC File Offset: 0x001766CC
		public static TableSchema.TableColumn IdXML2Column
		{
			get
			{
				return Xml2917.Schema.Columns[0];
			}
		}

		// Token: 0x170020BD RID: 8381
		// (get) Token: 0x06005D08 RID: 23816 RVA: 0x001784F0 File Offset: 0x001766F0
		public static TableSchema.TableColumn MaLkColumn
		{
			get
			{
				return Xml2917.Schema.Columns[1];
			}
		}

		// Token: 0x170020BE RID: 8382
		// (get) Token: 0x06005D09 RID: 23817 RVA: 0x00178514 File Offset: 0x00176714
		public static TableSchema.TableColumn SttColumn
		{
			get
			{
				return Xml2917.Schema.Columns[2];
			}
		}

		// Token: 0x170020BF RID: 8383
		// (get) Token: 0x06005D0A RID: 23818 RVA: 0x00178538 File Offset: 0x00176738
		public static TableSchema.TableColumn MaThuocColumn
		{
			get
			{
				return Xml2917.Schema.Columns[3];
			}
		}

		// Token: 0x170020C0 RID: 8384
		// (get) Token: 0x06005D0B RID: 23819 RVA: 0x0017855C File Offset: 0x0017675C
		public static TableSchema.TableColumn MaNhomColumn
		{
			get
			{
				return Xml2917.Schema.Columns[4];
			}
		}

		// Token: 0x170020C1 RID: 8385
		// (get) Token: 0x06005D0C RID: 23820 RVA: 0x00178580 File Offset: 0x00176780
		public static TableSchema.TableColumn TenThuocColumn
		{
			get
			{
				return Xml2917.Schema.Columns[5];
			}
		}

		// Token: 0x170020C2 RID: 8386
		// (get) Token: 0x06005D0D RID: 23821 RVA: 0x001785A4 File Offset: 0x001767A4
		public static TableSchema.TableColumn DonViTinhColumn
		{
			get
			{
				return Xml2917.Schema.Columns[6];
			}
		}

		// Token: 0x170020C3 RID: 8387
		// (get) Token: 0x06005D0E RID: 23822 RVA: 0x001785C8 File Offset: 0x001767C8
		public static TableSchema.TableColumn HamLuongColumn
		{
			get
			{
				return Xml2917.Schema.Columns[7];
			}
		}

		// Token: 0x170020C4 RID: 8388
		// (get) Token: 0x06005D0F RID: 23823 RVA: 0x001785EC File Offset: 0x001767EC
		public static TableSchema.TableColumn DuongDungColumn
		{
			get
			{
				return Xml2917.Schema.Columns[8];
			}
		}

		// Token: 0x170020C5 RID: 8389
		// (get) Token: 0x06005D10 RID: 23824 RVA: 0x00178610 File Offset: 0x00176810
		public static TableSchema.TableColumn LieuDungColumn
		{
			get
			{
				return Xml2917.Schema.Columns[9];
			}
		}

		// Token: 0x170020C6 RID: 8390
		// (get) Token: 0x06005D11 RID: 23825 RVA: 0x00178634 File Offset: 0x00176834
		public static TableSchema.TableColumn SoDangKyColumn
		{
			get
			{
				return Xml2917.Schema.Columns[10];
			}
		}

		// Token: 0x170020C7 RID: 8391
		// (get) Token: 0x06005D12 RID: 23826 RVA: 0x00178658 File Offset: 0x00176858
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return Xml2917.Schema.Columns[11];
			}
		}

		// Token: 0x170020C8 RID: 8392
		// (get) Token: 0x06005D13 RID: 23827 RVA: 0x0017867C File Offset: 0x0017687C
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return Xml2917.Schema.Columns[12];
			}
		}

		// Token: 0x170020C9 RID: 8393
		// (get) Token: 0x06005D14 RID: 23828 RVA: 0x001786A0 File Offset: 0x001768A0
		public static TableSchema.TableColumn TyleTtColumn
		{
			get
			{
				return Xml2917.Schema.Columns[13];
			}
		}

		// Token: 0x170020CA RID: 8394
		// (get) Token: 0x06005D15 RID: 23829 RVA: 0x001786C4 File Offset: 0x001768C4
		public static TableSchema.TableColumn ThanhTienColumn
		{
			get
			{
				return Xml2917.Schema.Columns[14];
			}
		}

		// Token: 0x170020CB RID: 8395
		// (get) Token: 0x06005D16 RID: 23830 RVA: 0x001786E8 File Offset: 0x001768E8
		public static TableSchema.TableColumn MaKhoaColumn
		{
			get
			{
				return Xml2917.Schema.Columns[15];
			}
		}

		// Token: 0x170020CC RID: 8396
		// (get) Token: 0x06005D17 RID: 23831 RVA: 0x0017870C File Offset: 0x0017690C
		public static TableSchema.TableColumn MaBacSiColumn
		{
			get
			{
				return Xml2917.Schema.Columns[16];
			}
		}

		// Token: 0x170020CD RID: 8397
		// (get) Token: 0x06005D18 RID: 23832 RVA: 0x00178730 File Offset: 0x00176930
		public static TableSchema.TableColumn MaBenhColumn
		{
			get
			{
				return Xml2917.Schema.Columns[17];
			}
		}

		// Token: 0x170020CE RID: 8398
		// (get) Token: 0x06005D19 RID: 23833 RVA: 0x00178754 File Offset: 0x00176954
		public static TableSchema.TableColumn NgayYlColumn
		{
			get
			{
				return Xml2917.Schema.Columns[18];
			}
		}

		// Token: 0x170020CF RID: 8399
		// (get) Token: 0x06005D1A RID: 23834 RVA: 0x00178778 File Offset: 0x00176978
		public static TableSchema.TableColumn MaPtttColumn
		{
			get
			{
				return Xml2917.Schema.Columns[19];
			}
		}

		// Token: 0x170020D0 RID: 8400
		// (get) Token: 0x06005D1B RID: 23835 RVA: 0x0017879C File Offset: 0x0017699C
		public static TableSchema.TableColumn TtThauColumn
		{
			get
			{
				return Xml2917.Schema.Columns[20];
			}
		}

		// Token: 0x170020D1 RID: 8401
		// (get) Token: 0x06005D1C RID: 23836 RVA: 0x001787C0 File Offset: 0x001769C0
		public static TableSchema.TableColumn PhamViColumn
		{
			get
			{
				return Xml2917.Schema.Columns[21];
			}
		}

		// Token: 0x170020D2 RID: 8402
		// (get) Token: 0x06005D1D RID: 23837 RVA: 0x001787E4 File Offset: 0x001769E4
		public static TableSchema.TableColumn MucHuongColumn
		{
			get
			{
				return Xml2917.Schema.Columns[22];
			}
		}

		// Token: 0x170020D3 RID: 8403
		// (get) Token: 0x06005D1E RID: 23838 RVA: 0x00178808 File Offset: 0x00176A08
		public static TableSchema.TableColumn TNguonkhacColumn
		{
			get
			{
				return Xml2917.Schema.Columns[23];
			}
		}

		// Token: 0x170020D4 RID: 8404
		// (get) Token: 0x06005D1F RID: 23839 RVA: 0x0017882C File Offset: 0x00176A2C
		public static TableSchema.TableColumn TBnttColumn
		{
			get
			{
				return Xml2917.Schema.Columns[24];
			}
		}

		// Token: 0x170020D5 RID: 8405
		// (get) Token: 0x06005D20 RID: 23840 RVA: 0x00178850 File Offset: 0x00176A50
		public static TableSchema.TableColumn TBhttColumn
		{
			get
			{
				return Xml2917.Schema.Columns[25];
			}
		}

		// Token: 0x170020D6 RID: 8406
		// (get) Token: 0x06005D21 RID: 23841 RVA: 0x00178874 File Offset: 0x00176A74
		public static TableSchema.TableColumn TBncctColumn
		{
			get
			{
				return Xml2917.Schema.Columns[26];
			}
		}

		// Token: 0x170020D7 RID: 8407
		// (get) Token: 0x06005D22 RID: 23842 RVA: 0x00178898 File Offset: 0x00176A98
		public static TableSchema.TableColumn TNgoaidsColumn
		{
			get
			{
				return Xml2917.Schema.Columns[27];
			}
		}

		// Token: 0x06005D23 RID: 23843 RVA: 0x001788BC File Offset: 0x00176ABC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06005D24 RID: 23844 RVA: 0x001788D4 File Offset: 0x00176AD4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06005D25 RID: 23845 RVA: 0x001788EC File Offset: 0x00176AEC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06005D26 RID: 23846 RVA: 0x001788F4 File Offset: 0x00176AF4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005D27 RID: 23847 RVA: 0x001788FD File Offset: 0x00176AFD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005D28 RID: 23848 RVA: 0x00178906 File Offset: 0x00176B06
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005D29 RID: 23849 RVA: 0x00178910 File Offset: 0x00176B10
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06005D2A RID: 23850 RVA: 0x00178928 File Offset: 0x00176B28
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06005D2B RID: 23851 RVA: 0x00178940 File Offset: 0x00176B40
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06005D2C RID: 23852 RVA: 0x00178958 File Offset: 0x00176B58
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06005D2D RID: 23853 RVA: 0x00178970 File Offset: 0x00176B70
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06005D2E RID: 23854 RVA: 0x00178988 File Offset: 0x00176B88
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06005D2F RID: 23855 RVA: 0x0017899F File Offset: 0x00176B9F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06005D30 RID: 23856 RVA: 0x001789A7 File Offset: 0x00176BA7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06005D31 RID: 23857 RVA: 0x001789AF File Offset: 0x00176BAF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06005D32 RID: 23858 RVA: 0x001789B8 File Offset: 0x00176BB8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06005D33 RID: 23859 RVA: 0x001789D0 File Offset: 0x00176BD0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06005D34 RID: 23860 RVA: 0x001789E8 File Offset: 0x00176BE8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06005D35 RID: 23861 RVA: 0x00178A00 File Offset: 0x00176C00
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06005D36 RID: 23862 RVA: 0x00178A17 File Offset: 0x00176C17
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06005D37 RID: 23863 RVA: 0x00178A24 File Offset: 0x00176C24
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06005D38 RID: 23864 RVA: 0x00178A3C File Offset: 0x00176C3C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06005D39 RID: 23865 RVA: 0x00178A54 File Offset: 0x00176C54
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06005D3A RID: 23866 RVA: 0x00178A6C File Offset: 0x00176C6C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06005D3B RID: 23867 RVA: 0x00178A84 File Offset: 0x00176C84
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06005D3C RID: 23868 RVA: 0x00178A9C File Offset: 0x00176C9C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06005D3D RID: 23869 RVA: 0x00178AA8 File Offset: 0x00176CA8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06005D3E RID: 23870 RVA: 0x00178ABF File Offset: 0x00176CBF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06005D3F RID: 23871 RVA: 0x00178AC8 File Offset: 0x00176CC8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06005D40 RID: 23872 RVA: 0x00178AD4 File Offset: 0x00176CD4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06005D41 RID: 23873 RVA: 0x00178AEB File Offset: 0x00176CEB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06005D42 RID: 23874 RVA: 0x00178AF3 File Offset: 0x00176CF3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06005D43 RID: 23875 RVA: 0x00178AFB File Offset: 0x00176CFB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06005D44 RID: 23876 RVA: 0x00178B04 File Offset: 0x00176D04
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06005D45 RID: 23877 RVA: 0x00178B1B File Offset: 0x00176D1B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06005D46 RID: 23878 RVA: 0x00178B24 File Offset: 0x00176D24
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06005D47 RID: 23879 RVA: 0x00178B3B File Offset: 0x00176D3B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06005D48 RID: 23880 RVA: 0x00178B44 File Offset: 0x00176D44
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06005D49 RID: 23881 RVA: 0x00178B5C File Offset: 0x00176D5C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06005D4A RID: 23882 RVA: 0x00178B74 File Offset: 0x00176D74
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020002E1 RID: 737
		public struct Columns
		{
			// Token: 0x0400137A RID: 4986
			public static string IdXML2 = "ID_XML2";

			// Token: 0x0400137B RID: 4987
			public static string MaLk = "MA_LK";

			// Token: 0x0400137C RID: 4988
			public static string Stt = "STT";

			// Token: 0x0400137D RID: 4989
			public static string MaThuoc = "MA_THUOC";

			// Token: 0x0400137E RID: 4990
			public static string MaNhom = "MA_NHOM";

			// Token: 0x0400137F RID: 4991
			public static string TenThuoc = "TEN_THUOC";

			// Token: 0x04001380 RID: 4992
			public static string DonViTinh = "DON_VI_TINH";

			// Token: 0x04001381 RID: 4993
			public static string HamLuong = "HAM_LUONG";

			// Token: 0x04001382 RID: 4994
			public static string DuongDung = "DUONG_DUNG";

			// Token: 0x04001383 RID: 4995
			public static string LieuDung = "LIEU_DUNG";

			// Token: 0x04001384 RID: 4996
			public static string SoDangKy = "SO_DANG_KY";

			// Token: 0x04001385 RID: 4997
			public static string SoLuong = "SO_LUONG";

			// Token: 0x04001386 RID: 4998
			public static string DonGia = "DON_GIA";

			// Token: 0x04001387 RID: 4999
			public static string TyleTt = "TYLE_TT";

			// Token: 0x04001388 RID: 5000
			public static string ThanhTien = "THANH_TIEN";

			// Token: 0x04001389 RID: 5001
			public static string MaKhoa = "MA_KHOA";

			// Token: 0x0400138A RID: 5002
			public static string MaBacSi = "MA_BAC_SI";

			// Token: 0x0400138B RID: 5003
			public static string MaBenh = "MA_BENH";

			// Token: 0x0400138C RID: 5004
			public static string NgayYl = "NGAY_YL";

			// Token: 0x0400138D RID: 5005
			public static string MaPttt = "MA_PTTT";

			// Token: 0x0400138E RID: 5006
			public static string TtThau = "TT_THAU";

			// Token: 0x0400138F RID: 5007
			public static string PhamVi = "PHAM_VI";

			// Token: 0x04001390 RID: 5008
			public static string MucHuong = "MUC_HUONG";

			// Token: 0x04001391 RID: 5009
			public static string TNguonkhac = "T_NGUONKHAC";

			// Token: 0x04001392 RID: 5010
			public static string TBntt = "T_BNTT";

			// Token: 0x04001393 RID: 5011
			public static string TBhtt = "T_BHTT";

			// Token: 0x04001394 RID: 5012
			public static string TBncct = "T_BNCCT";

			// Token: 0x04001395 RID: 5013
			public static string TNgoaids = "T_NGOAIDS";
		}
	}
}
