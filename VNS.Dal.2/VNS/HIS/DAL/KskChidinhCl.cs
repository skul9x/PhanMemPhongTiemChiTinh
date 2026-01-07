using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000137 RID: 311
	[Serializable]
	public class KskChidinhCl : ActiveRecord<KskChidinhCl>, IActiveRecord, IRecordBase
	{
		// Token: 0x060029E1 RID: 10721 RVA: 0x0009FDC0 File Offset: 0x0009DFC0
		public KskChidinhCl()
		{
			KskChidinhCl.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x0009FDDF File Offset: 0x0009DFDF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x0009FDEC File Offset: 0x0009DFEC
		public KskChidinhCl(bool useDatabaseDefaults)
		{
			KskChidinhCl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060029E4 RID: 10724 RVA: 0x0009FE1E File Offset: 0x0009E01E
		public KskChidinhCl(object keyID)
		{
			KskChidinhCl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x0009FE3E File Offset: 0x0009E03E
		public KskChidinhCl(string columnName, object columnValue)
		{
			KskChidinhCl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x0009FE5F File Offset: 0x0009E05F
		protected static void SetSQLProps()
		{
			KskChidinhCl.GetTableSchema();
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x0009FE68 File Offset: 0x0009E068
		public static Query CreateQuery()
		{
			return new Query(KskChidinhCl.Schema);
		}

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x060029E8 RID: 10728 RVA: 0x0009FE84 File Offset: 0x0009E084
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KskChidinhCl>.BaseSchema == null)
				{
					KskChidinhCl.SetSQLProps();
				}
				return RecordBase<KskChidinhCl>.BaseSchema;
			}
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x0009FEB0 File Offset: 0x0009E0B0
		private static void GetTableSchema()
		{
			if (!RecordBase<KskChidinhCl>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("ksk_chidinh_cls", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "IdChiDinh";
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
				tableColumn2.ColumnName = "MaChiDinh";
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
				tableColumn3.ColumnName = "IdNhanVien";
				tableColumn3.DataType = DbType.Int64;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "MaLuotkham";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "SoLo";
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
				tableColumn6.ColumnName = "MaDangKy";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 20;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "TrangThai";
				tableColumn7.DataType = DbType.Byte;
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
				tableColumn8.ColumnName = "BarCode";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 20;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "NgayChiDinh";
				tableColumn9.DataType = DbType.DateTime;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "NgayTraKetQua";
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
				tableColumn11.ColumnName = "NguoiChiDinh";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 10;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "MoTaThem";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 500;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "GhiChu";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 500;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "NguoiTao";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 10;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "NgayTao";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 10;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "NguoiSua";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "NgaySua";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 10;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "IpMayTao";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 10;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "IpMaySua";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 10;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "MacMayTao";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 10;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "MacMaySua";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 10;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				RecordBase<KskChidinhCl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("ksk_chidinh_cls", table);
			}
		}

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x060029EA RID: 10730 RVA: 0x000A0950 File Offset: 0x0009EB50
		// (set) Token: 0x060029EB RID: 10731 RVA: 0x000A096D File Offset: 0x0009EB6D
		[XmlAttribute("IdChiDinh")]
		[Bindable(true)]
		public long IdChiDinh
		{
			get
			{
				return base.GetColumnValue<long>(KskChidinhCl.Columns.IdChiDinh);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.IdChiDinh, value);
			}
		}

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x060029EC RID: 10732 RVA: 0x000A0984 File Offset: 0x0009EB84
		// (set) Token: 0x060029ED RID: 10733 RVA: 0x000A09A1 File Offset: 0x0009EBA1
		[Bindable(true)]
		[XmlAttribute("MaChiDinh")]
		public string MaChiDinh
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.MaChiDinh);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.MaChiDinh, value);
			}
		}

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x060029EE RID: 10734 RVA: 0x000A09B4 File Offset: 0x0009EBB4
		// (set) Token: 0x060029EF RID: 10735 RVA: 0x000A09D1 File Offset: 0x0009EBD1
		[XmlAttribute("IdNhanVien")]
		[Bindable(true)]
		public long IdNhanVien
		{
			get
			{
				return base.GetColumnValue<long>(KskChidinhCl.Columns.IdNhanVien);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.IdNhanVien, value);
			}
		}

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x060029F0 RID: 10736 RVA: 0x000A09E8 File Offset: 0x0009EBE8
		// (set) Token: 0x060029F1 RID: 10737 RVA: 0x000A0A05 File Offset: 0x0009EC05
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x060029F2 RID: 10738 RVA: 0x000A0A18 File Offset: 0x0009EC18
		// (set) Token: 0x060029F3 RID: 10739 RVA: 0x000A0A35 File Offset: 0x0009EC35
		[XmlAttribute("SoLo")]
		[Bindable(true)]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.SoLo, value);
			}
		}

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x060029F4 RID: 10740 RVA: 0x000A0A48 File Offset: 0x0009EC48
		// (set) Token: 0x060029F5 RID: 10741 RVA: 0x000A0A65 File Offset: 0x0009EC65
		[Bindable(true)]
		[XmlAttribute("MaDangKy")]
		public string MaDangKy
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.MaDangKy);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.MaDangKy, value);
			}
		}

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x060029F6 RID: 10742 RVA: 0x000A0A78 File Offset: 0x0009EC78
		// (set) Token: 0x060029F7 RID: 10743 RVA: 0x000A0A95 File Offset: 0x0009EC95
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(KskChidinhCl.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x060029F8 RID: 10744 RVA: 0x000A0AAC File Offset: 0x0009ECAC
		// (set) Token: 0x060029F9 RID: 10745 RVA: 0x000A0AC9 File Offset: 0x0009ECC9
		[XmlAttribute("BarCode")]
		[Bindable(true)]
		public string BarCode
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.BarCode);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.BarCode, value);
			}
		}

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x060029FA RID: 10746 RVA: 0x000A0ADC File Offset: 0x0009ECDC
		// (set) Token: 0x060029FB RID: 10747 RVA: 0x000A0AF9 File Offset: 0x0009ECF9
		[XmlAttribute("NgayChiDinh")]
		[Bindable(true)]
		public DateTime? NgayChiDinh
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskChidinhCl.Columns.NgayChiDinh);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.NgayChiDinh, value);
			}
		}

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x060029FC RID: 10748 RVA: 0x000A0B10 File Offset: 0x0009ED10
		// (set) Token: 0x060029FD RID: 10749 RVA: 0x000A0B2D File Offset: 0x0009ED2D
		[Bindable(true)]
		[XmlAttribute("NgayTraKetQua")]
		public DateTime? NgayTraKetQua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskChidinhCl.Columns.NgayTraKetQua);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.NgayTraKetQua, value);
			}
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x060029FE RID: 10750 RVA: 0x000A0B44 File Offset: 0x0009ED44
		// (set) Token: 0x060029FF RID: 10751 RVA: 0x000A0B61 File Offset: 0x0009ED61
		[Bindable(true)]
		[XmlAttribute("NguoiChiDinh")]
		public string NguoiChiDinh
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.NguoiChiDinh);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.NguoiChiDinh, value);
			}
		}

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x06002A00 RID: 10752 RVA: 0x000A0B74 File Offset: 0x0009ED74
		// (set) Token: 0x06002A01 RID: 10753 RVA: 0x000A0B91 File Offset: 0x0009ED91
		[Bindable(true)]
		[XmlAttribute("MoTaThem")]
		public string MoTaThem
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.MoTaThem);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.MoTaThem, value);
			}
		}

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06002A02 RID: 10754 RVA: 0x000A0BA4 File Offset: 0x0009EDA4
		// (set) Token: 0x06002A03 RID: 10755 RVA: 0x000A0BC1 File Offset: 0x0009EDC1
		[XmlAttribute("GhiChu")]
		[Bindable(true)]
		public string GhiChu
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.GhiChu);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.GhiChu, value);
			}
		}

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x06002A04 RID: 10756 RVA: 0x000A0BD4 File Offset: 0x0009EDD4
		// (set) Token: 0x06002A05 RID: 10757 RVA: 0x000A0BF1 File Offset: 0x0009EDF1
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06002A06 RID: 10758 RVA: 0x000A0C04 File Offset: 0x0009EE04
		// (set) Token: 0x06002A07 RID: 10759 RVA: 0x000A0C21 File Offset: 0x0009EE21
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public string NgayTao
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06002A08 RID: 10760 RVA: 0x000A0C34 File Offset: 0x0009EE34
		// (set) Token: 0x06002A09 RID: 10761 RVA: 0x000A0C51 File Offset: 0x0009EE51
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06002A0A RID: 10762 RVA: 0x000A0C64 File Offset: 0x0009EE64
		// (set) Token: 0x06002A0B RID: 10763 RVA: 0x000A0C81 File Offset: 0x0009EE81
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public string NgaySua
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06002A0C RID: 10764 RVA: 0x000A0C94 File Offset: 0x0009EE94
		// (set) Token: 0x06002A0D RID: 10765 RVA: 0x000A0CB1 File Offset: 0x0009EEB1
		[XmlAttribute("IpMayTao")]
		[Bindable(true)]
		public string IpMayTao
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.IpMayTao);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.IpMayTao, value);
			}
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06002A0E RID: 10766 RVA: 0x000A0CC4 File Offset: 0x0009EEC4
		// (set) Token: 0x06002A0F RID: 10767 RVA: 0x000A0CE1 File Offset: 0x0009EEE1
		[Bindable(true)]
		[XmlAttribute("IpMaySua")]
		public string IpMaySua
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.IpMaySua);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.IpMaySua, value);
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06002A10 RID: 10768 RVA: 0x000A0CF4 File Offset: 0x0009EEF4
		// (set) Token: 0x06002A11 RID: 10769 RVA: 0x000A0D11 File Offset: 0x0009EF11
		[XmlAttribute("MacMayTao")]
		[Bindable(true)]
		public string MacMayTao
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.MacMayTao);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.MacMayTao, value);
			}
		}

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x06002A12 RID: 10770 RVA: 0x000A0D24 File Offset: 0x0009EF24
		// (set) Token: 0x06002A13 RID: 10771 RVA: 0x000A0D41 File Offset: 0x0009EF41
		[Bindable(true)]
		[XmlAttribute("MacMaySua")]
		public string MacMaySua
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhCl.Columns.MacMaySua);
			}
			set
			{
				base.SetColumnValue(KskChidinhCl.Columns.MacMaySua, value);
			}
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x000A0D54 File Offset: 0x0009EF54
		public static void Insert(string varMaChiDinh, long varIdNhanVien, string varMaLuotkham, string varSoLo, string varMaDangKy, byte? varTrangThai, string varBarCode, DateTime? varNgayChiDinh, DateTime? varNgayTraKetQua, string varNguoiChiDinh, string varMoTaThem, string varGhiChu, string varNguoiTao, string varNgayTao, string varNguoiSua, string varNgaySua, string varIpMayTao, string varIpMaySua, string varMacMayTao, string varMacMaySua)
		{
			KskChidinhCl kskChidinhCl = new KskChidinhCl();
			kskChidinhCl.MaChiDinh = varMaChiDinh;
			kskChidinhCl.IdNhanVien = varIdNhanVien;
			kskChidinhCl.MaLuotkham = varMaLuotkham;
			kskChidinhCl.SoLo = varSoLo;
			kskChidinhCl.MaDangKy = varMaDangKy;
			kskChidinhCl.TrangThai = varTrangThai;
			kskChidinhCl.BarCode = varBarCode;
			kskChidinhCl.NgayChiDinh = varNgayChiDinh;
			kskChidinhCl.NgayTraKetQua = varNgayTraKetQua;
			kskChidinhCl.NguoiChiDinh = varNguoiChiDinh;
			kskChidinhCl.MoTaThem = varMoTaThem;
			kskChidinhCl.GhiChu = varGhiChu;
			kskChidinhCl.NguoiTao = varNguoiTao;
			kskChidinhCl.NgayTao = varNgayTao;
			kskChidinhCl.NguoiSua = varNguoiSua;
			kskChidinhCl.NgaySua = varNgaySua;
			kskChidinhCl.IpMayTao = varIpMayTao;
			kskChidinhCl.IpMaySua = varIpMaySua;
			kskChidinhCl.MacMayTao = varMacMayTao;
			kskChidinhCl.MacMaySua = varMacMaySua;
			if (HttpContext.Current != null)
			{
				kskChidinhCl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskChidinhCl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x000A0E58 File Offset: 0x0009F058
		public static void Update(long varIdChiDinh, string varMaChiDinh, long varIdNhanVien, string varMaLuotkham, string varSoLo, string varMaDangKy, byte? varTrangThai, string varBarCode, DateTime? varNgayChiDinh, DateTime? varNgayTraKetQua, string varNguoiChiDinh, string varMoTaThem, string varGhiChu, string varNguoiTao, string varNgayTao, string varNguoiSua, string varNgaySua, string varIpMayTao, string varIpMaySua, string varMacMayTao, string varMacMaySua)
		{
			KskChidinhCl kskChidinhCl = new KskChidinhCl();
			kskChidinhCl.IdChiDinh = varIdChiDinh;
			kskChidinhCl.MaChiDinh = varMaChiDinh;
			kskChidinhCl.IdNhanVien = varIdNhanVien;
			kskChidinhCl.MaLuotkham = varMaLuotkham;
			kskChidinhCl.SoLo = varSoLo;
			kskChidinhCl.MaDangKy = varMaDangKy;
			kskChidinhCl.TrangThai = varTrangThai;
			kskChidinhCl.BarCode = varBarCode;
			kskChidinhCl.NgayChiDinh = varNgayChiDinh;
			kskChidinhCl.NgayTraKetQua = varNgayTraKetQua;
			kskChidinhCl.NguoiChiDinh = varNguoiChiDinh;
			kskChidinhCl.MoTaThem = varMoTaThem;
			kskChidinhCl.GhiChu = varGhiChu;
			kskChidinhCl.NguoiTao = varNguoiTao;
			kskChidinhCl.NgayTao = varNgayTao;
			kskChidinhCl.NguoiSua = varNguoiSua;
			kskChidinhCl.NgaySua = varNgaySua;
			kskChidinhCl.IpMayTao = varIpMayTao;
			kskChidinhCl.IpMaySua = varIpMaySua;
			kskChidinhCl.MacMayTao = varMacMayTao;
			kskChidinhCl.MacMaySua = varMacMaySua;
			kskChidinhCl.IsNew = false;
			if (HttpContext.Current != null)
			{
				kskChidinhCl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskChidinhCl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06002A16 RID: 10774 RVA: 0x000A0F6C File Offset: 0x0009F16C
		public static TableSchema.TableColumn IdChiDinhColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[0];
			}
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06002A17 RID: 10775 RVA: 0x000A0F90 File Offset: 0x0009F190
		public static TableSchema.TableColumn MaChiDinhColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[1];
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06002A18 RID: 10776 RVA: 0x000A0FB4 File Offset: 0x0009F1B4
		public static TableSchema.TableColumn IdNhanVienColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[2];
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06002A19 RID: 10777 RVA: 0x000A0FD8 File Offset: 0x0009F1D8
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[3];
			}
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06002A1A RID: 10778 RVA: 0x000A0FFC File Offset: 0x0009F1FC
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[4];
			}
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06002A1B RID: 10779 RVA: 0x000A1020 File Offset: 0x0009F220
		public static TableSchema.TableColumn MaDangKyColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[5];
			}
		}

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06002A1C RID: 10780 RVA: 0x000A1044 File Offset: 0x0009F244
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[6];
			}
		}

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06002A1D RID: 10781 RVA: 0x000A1068 File Offset: 0x0009F268
		public static TableSchema.TableColumn BarCodeColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[7];
			}
		}

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06002A1E RID: 10782 RVA: 0x000A108C File Offset: 0x0009F28C
		public static TableSchema.TableColumn NgayChiDinhColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[8];
			}
		}

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06002A1F RID: 10783 RVA: 0x000A10B0 File Offset: 0x0009F2B0
		public static TableSchema.TableColumn NgayTraKetQuaColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[9];
			}
		}

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06002A20 RID: 10784 RVA: 0x000A10D4 File Offset: 0x0009F2D4
		public static TableSchema.TableColumn NguoiChiDinhColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[10];
			}
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06002A21 RID: 10785 RVA: 0x000A10F8 File Offset: 0x0009F2F8
		public static TableSchema.TableColumn MoTaThemColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[11];
			}
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06002A22 RID: 10786 RVA: 0x000A111C File Offset: 0x0009F31C
		public static TableSchema.TableColumn GhiChuColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[12];
			}
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x06002A23 RID: 10787 RVA: 0x000A1140 File Offset: 0x0009F340
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[13];
			}
		}

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06002A24 RID: 10788 RVA: 0x000A1164 File Offset: 0x0009F364
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[14];
			}
		}

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x06002A25 RID: 10789 RVA: 0x000A1188 File Offset: 0x0009F388
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[15];
			}
		}

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x06002A26 RID: 10790 RVA: 0x000A11AC File Offset: 0x0009F3AC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[16];
			}
		}

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06002A27 RID: 10791 RVA: 0x000A11D0 File Offset: 0x0009F3D0
		public static TableSchema.TableColumn IpMayTaoColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[17];
			}
		}

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x06002A28 RID: 10792 RVA: 0x000A11F4 File Offset: 0x0009F3F4
		public static TableSchema.TableColumn IpMaySuaColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[18];
			}
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x06002A29 RID: 10793 RVA: 0x000A1218 File Offset: 0x0009F418
		public static TableSchema.TableColumn MacMayTaoColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[19];
			}
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x06002A2A RID: 10794 RVA: 0x000A123C File Offset: 0x0009F43C
		public static TableSchema.TableColumn MacMaySuaColumn
		{
			get
			{
				return KskChidinhCl.Schema.Columns[20];
			}
		}

		// Token: 0x06002A2B RID: 10795 RVA: 0x000A1260 File Offset: 0x0009F460
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002A2C RID: 10796 RVA: 0x000A1278 File Offset: 0x0009F478
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002A2D RID: 10797 RVA: 0x000A1290 File Offset: 0x0009F490
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x000A1298 File Offset: 0x0009F498
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x000A12A1 File Offset: 0x0009F4A1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002A30 RID: 10800 RVA: 0x000A12AA File Offset: 0x0009F4AA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x000A12B4 File Offset: 0x0009F4B4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002A32 RID: 10802 RVA: 0x000A12CC File Offset: 0x0009F4CC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002A33 RID: 10803 RVA: 0x000A12E4 File Offset: 0x0009F4E4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x000A12FC File Offset: 0x0009F4FC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x000A1314 File Offset: 0x0009F514
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002A36 RID: 10806 RVA: 0x000A132C File Offset: 0x0009F52C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002A37 RID: 10807 RVA: 0x000A1343 File Offset: 0x0009F543
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002A38 RID: 10808 RVA: 0x000A134B File Offset: 0x0009F54B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002A39 RID: 10809 RVA: 0x000A1353 File Offset: 0x0009F553
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002A3A RID: 10810 RVA: 0x000A135C File Offset: 0x0009F55C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002A3B RID: 10811 RVA: 0x000A1374 File Offset: 0x0009F574
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002A3C RID: 10812 RVA: 0x000A138C File Offset: 0x0009F58C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002A3D RID: 10813 RVA: 0x000A13A4 File Offset: 0x0009F5A4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002A3E RID: 10814 RVA: 0x000A13BB File Offset: 0x0009F5BB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002A3F RID: 10815 RVA: 0x000A13C8 File Offset: 0x0009F5C8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002A40 RID: 10816 RVA: 0x000A13E0 File Offset: 0x0009F5E0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002A41 RID: 10817 RVA: 0x000A13F8 File Offset: 0x0009F5F8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002A42 RID: 10818 RVA: 0x000A1410 File Offset: 0x0009F610
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002A43 RID: 10819 RVA: 0x000A1428 File Offset: 0x0009F628
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002A44 RID: 10820 RVA: 0x000A1440 File Offset: 0x0009F640
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002A45 RID: 10821 RVA: 0x000A144C File Offset: 0x0009F64C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002A46 RID: 10822 RVA: 0x000A1463 File Offset: 0x0009F663
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002A47 RID: 10823 RVA: 0x000A146C File Offset: 0x0009F66C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002A48 RID: 10824 RVA: 0x000A1478 File Offset: 0x0009F678
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002A49 RID: 10825 RVA: 0x000A148F File Offset: 0x0009F68F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002A4A RID: 10826 RVA: 0x000A1497 File Offset: 0x0009F697
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002A4B RID: 10827 RVA: 0x000A149F File Offset: 0x0009F69F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x000A14A8 File Offset: 0x0009F6A8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002A4D RID: 10829 RVA: 0x000A14BF File Offset: 0x0009F6BF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x000A14C8 File Offset: 0x0009F6C8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x000A14DF File Offset: 0x0009F6DF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x000A14E8 File Offset: 0x0009F6E8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x000A1500 File Offset: 0x0009F700
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x000A1518 File Offset: 0x0009F718
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000138 RID: 312
		public struct Columns
		{
			// Token: 0x040008F9 RID: 2297
			public static string IdChiDinh = "IdChiDinh";

			// Token: 0x040008FA RID: 2298
			public static string MaChiDinh = "MaChiDinh";

			// Token: 0x040008FB RID: 2299
			public static string IdNhanVien = "IdNhanVien";

			// Token: 0x040008FC RID: 2300
			public static string MaLuotkham = "MaLuotkham";

			// Token: 0x040008FD RID: 2301
			public static string SoLo = "SoLo";

			// Token: 0x040008FE RID: 2302
			public static string MaDangKy = "MaDangKy";

			// Token: 0x040008FF RID: 2303
			public static string TrangThai = "TrangThai";

			// Token: 0x04000900 RID: 2304
			public static string BarCode = "BarCode";

			// Token: 0x04000901 RID: 2305
			public static string NgayChiDinh = "NgayChiDinh";

			// Token: 0x04000902 RID: 2306
			public static string NgayTraKetQua = "NgayTraKetQua";

			// Token: 0x04000903 RID: 2307
			public static string NguoiChiDinh = "NguoiChiDinh";

			// Token: 0x04000904 RID: 2308
			public static string MoTaThem = "MoTaThem";

			// Token: 0x04000905 RID: 2309
			public static string GhiChu = "GhiChu";

			// Token: 0x04000906 RID: 2310
			public static string NguoiTao = "NguoiTao";

			// Token: 0x04000907 RID: 2311
			public static string NgayTao = "NgayTao";

			// Token: 0x04000908 RID: 2312
			public static string NguoiSua = "NguoiSua";

			// Token: 0x04000909 RID: 2313
			public static string NgaySua = "NgaySua";

			// Token: 0x0400090A RID: 2314
			public static string IpMayTao = "IpMayTao";

			// Token: 0x0400090B RID: 2315
			public static string IpMaySua = "IpMaySua";

			// Token: 0x0400090C RID: 2316
			public static string MacMayTao = "MacMayTao";

			// Token: 0x0400090D RID: 2317
			public static string MacMaySua = "MacMaySua";
		}
	}
}
