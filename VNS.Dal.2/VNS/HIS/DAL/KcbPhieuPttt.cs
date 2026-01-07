using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000107 RID: 263
	[Serializable]
	public class KcbPhieuPttt : ActiveRecord<KcbPhieuPttt>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002385 RID: 9093 RVA: 0x00088134 File Offset: 0x00086334
		public KcbPhieuPttt()
		{
			KcbPhieuPttt.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002386 RID: 9094 RVA: 0x00088153 File Offset: 0x00086353
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002387 RID: 9095 RVA: 0x00088160 File Offset: 0x00086360
		public KcbPhieuPttt(bool useDatabaseDefaults)
		{
			KcbPhieuPttt.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002388 RID: 9096 RVA: 0x00088192 File Offset: 0x00086392
		public KcbPhieuPttt(object keyID)
		{
			KcbPhieuPttt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002389 RID: 9097 RVA: 0x000881B2 File Offset: 0x000863B2
		public KcbPhieuPttt(string columnName, object columnValue)
		{
			KcbPhieuPttt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600238A RID: 9098 RVA: 0x000881D3 File Offset: 0x000863D3
		protected static void SetSQLProps()
		{
			KcbPhieuPttt.GetTableSchema();
		}

		// Token: 0x0600238B RID: 9099 RVA: 0x000881DC File Offset: 0x000863DC
		public static Query CreateQuery()
		{
			return new Query(KcbPhieuPttt.Schema);
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x0600238C RID: 9100 RVA: 0x000881F8 File Offset: 0x000863F8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbPhieuPttt>.BaseSchema == null)
				{
					KcbPhieuPttt.SetSQLProps();
				}
				return RecordBase<KcbPhieuPttt>.BaseSchema;
			}
		}

		// Token: 0x0600238D RID: 9101 RVA: 0x00088224 File Offset: 0x00086424
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbPhieuPttt>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_phieu_pttt", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "Id_chidinh_chitiet";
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
				tableColumn3.ColumnName = "Id_chitiet_dichvu";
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
				tableColumn4.ColumnName = "ma_luotkham";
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
				tableColumn5.ColumnName = "ngay_phauthuat";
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
				tableColumn6.ColumnName = "chandoan_truocpt";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 250;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "chandoan_saupt";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 250;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "phuongphap_pt";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 250;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "loai_pt";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 250;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "pp_vocam";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 250;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "bacsy_pt";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 50;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "yta_1";
				tableColumn12.DataType = DbType.String;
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
				tableColumn13.ColumnName = "yta_2";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 50;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "yta_3";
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
				tableColumn15.ColumnName = "yta_4";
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
				tableColumn16.ColumnName = "bacsy_gayme";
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
				tableColumn17.ColumnName = "luocdo_danluu";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 250;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "luocdo_bac";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 250;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "luocdo_ngayrut";
				tableColumn19.DataType = DbType.DateTime;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "luocdo_ngaycatchi";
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
				tableColumn21.ColumnName = "luocdo_khac";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 250;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ngaytao";
				tableColumn22.DataType = DbType.DateTime;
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
				tableColumn23.ColumnName = "nguoitao";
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
				tableColumn24.ColumnName = "ip_maytao";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 50;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "nguoisua";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 50;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ngaysua";
				tableColumn26.DataType = DbType.DateTime;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				RecordBase<KcbPhieuPttt>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_phieu_pttt", table);
			}
		}

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x0600238E RID: 9102 RVA: 0x00088F48 File Offset: 0x00087148
		// (set) Token: 0x0600238F RID: 9103 RVA: 0x00088F65 File Offset: 0x00087165
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuPttt.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.Id, value);
			}
		}

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06002390 RID: 9104 RVA: 0x00088F7C File Offset: 0x0008717C
		// (set) Token: 0x06002391 RID: 9105 RVA: 0x00088F99 File Offset: 0x00087199
		[XmlAttribute("IdChidinhChitiet")]
		[Bindable(true)]
		public long IdChidinhChitiet
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuPttt.Columns.IdChidinhChitiet);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.IdChidinhChitiet, value);
			}
		}

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06002392 RID: 9106 RVA: 0x00088FB0 File Offset: 0x000871B0
		// (set) Token: 0x06002393 RID: 9107 RVA: 0x00088FCD File Offset: 0x000871CD
		[Bindable(true)]
		[XmlAttribute("IdChitietDichvu")]
		public long IdChitietDichvu
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuPttt.Columns.IdChitietDichvu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.IdChitietDichvu, value);
			}
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06002394 RID: 9108 RVA: 0x00088FE4 File Offset: 0x000871E4
		// (set) Token: 0x06002395 RID: 9109 RVA: 0x00089001 File Offset: 0x00087201
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06002396 RID: 9110 RVA: 0x00089014 File Offset: 0x00087214
		// (set) Token: 0x06002397 RID: 9111 RVA: 0x00089031 File Offset: 0x00087231
		[Bindable(true)]
		[XmlAttribute("NgayPhauthuat")]
		public DateTime? NgayPhauthuat
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuPttt.Columns.NgayPhauthuat);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.NgayPhauthuat, value);
			}
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06002398 RID: 9112 RVA: 0x00089048 File Offset: 0x00087248
		// (set) Token: 0x06002399 RID: 9113 RVA: 0x00089065 File Offset: 0x00087265
		[Bindable(true)]
		[XmlAttribute("ChandoanTruocpt")]
		public string ChandoanTruocpt
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.ChandoanTruocpt);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.ChandoanTruocpt, value);
			}
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x0600239A RID: 9114 RVA: 0x00089078 File Offset: 0x00087278
		// (set) Token: 0x0600239B RID: 9115 RVA: 0x00089095 File Offset: 0x00087295
		[Bindable(true)]
		[XmlAttribute("ChandoanSaupt")]
		public string ChandoanSaupt
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.ChandoanSaupt);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.ChandoanSaupt, value);
			}
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x0600239C RID: 9116 RVA: 0x000890A8 File Offset: 0x000872A8
		// (set) Token: 0x0600239D RID: 9117 RVA: 0x000890C5 File Offset: 0x000872C5
		[Bindable(true)]
		[XmlAttribute("PhuongphapPt")]
		public string PhuongphapPt
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.PhuongphapPt);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.PhuongphapPt, value);
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x0600239E RID: 9118 RVA: 0x000890D8 File Offset: 0x000872D8
		// (set) Token: 0x0600239F RID: 9119 RVA: 0x000890F5 File Offset: 0x000872F5
		[Bindable(true)]
		[XmlAttribute("LoaiPt")]
		public string LoaiPt
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.LoaiPt);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.LoaiPt, value);
			}
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x060023A0 RID: 9120 RVA: 0x00089108 File Offset: 0x00087308
		// (set) Token: 0x060023A1 RID: 9121 RVA: 0x00089125 File Offset: 0x00087325
		[XmlAttribute("PpVocam")]
		[Bindable(true)]
		public string PpVocam
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.PpVocam);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.PpVocam, value);
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x060023A2 RID: 9122 RVA: 0x00089138 File Offset: 0x00087338
		// (set) Token: 0x060023A3 RID: 9123 RVA: 0x00089155 File Offset: 0x00087355
		[Bindable(true)]
		[XmlAttribute("BacsyPt")]
		public string BacsyPt
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.BacsyPt);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.BacsyPt, value);
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x00089168 File Offset: 0x00087368
		// (set) Token: 0x060023A5 RID: 9125 RVA: 0x00089185 File Offset: 0x00087385
		[XmlAttribute("Yta1")]
		[Bindable(true)]
		public string Yta1
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.Yta1);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.Yta1, value);
			}
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x060023A6 RID: 9126 RVA: 0x00089198 File Offset: 0x00087398
		// (set) Token: 0x060023A7 RID: 9127 RVA: 0x000891B5 File Offset: 0x000873B5
		[Bindable(true)]
		[XmlAttribute("Yta2")]
		public string Yta2
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.Yta2);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.Yta2, value);
			}
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x060023A8 RID: 9128 RVA: 0x000891C8 File Offset: 0x000873C8
		// (set) Token: 0x060023A9 RID: 9129 RVA: 0x000891E5 File Offset: 0x000873E5
		[Bindable(true)]
		[XmlAttribute("Yta3")]
		public string Yta3
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.Yta3);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.Yta3, value);
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x060023AA RID: 9130 RVA: 0x000891F8 File Offset: 0x000873F8
		// (set) Token: 0x060023AB RID: 9131 RVA: 0x00089215 File Offset: 0x00087415
		[XmlAttribute("Yta4")]
		[Bindable(true)]
		public string Yta4
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.Yta4);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.Yta4, value);
			}
		}

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x060023AC RID: 9132 RVA: 0x00089228 File Offset: 0x00087428
		// (set) Token: 0x060023AD RID: 9133 RVA: 0x00089245 File Offset: 0x00087445
		[XmlAttribute("BacsyGayme")]
		[Bindable(true)]
		public string BacsyGayme
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.BacsyGayme);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.BacsyGayme, value);
			}
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x060023AE RID: 9134 RVA: 0x00089258 File Offset: 0x00087458
		// (set) Token: 0x060023AF RID: 9135 RVA: 0x00089275 File Offset: 0x00087475
		[XmlAttribute("LuocdoDanluu")]
		[Bindable(true)]
		public string LuocdoDanluu
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.LuocdoDanluu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.LuocdoDanluu, value);
			}
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x060023B0 RID: 9136 RVA: 0x00089288 File Offset: 0x00087488
		// (set) Token: 0x060023B1 RID: 9137 RVA: 0x000892A5 File Offset: 0x000874A5
		[Bindable(true)]
		[XmlAttribute("LuocdoBac")]
		public string LuocdoBac
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.LuocdoBac);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.LuocdoBac, value);
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x060023B2 RID: 9138 RVA: 0x000892B8 File Offset: 0x000874B8
		// (set) Token: 0x060023B3 RID: 9139 RVA: 0x000892D5 File Offset: 0x000874D5
		[XmlAttribute("LuocdoNgayrut")]
		[Bindable(true)]
		public DateTime? LuocdoNgayrut
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuPttt.Columns.LuocdoNgayrut);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.LuocdoNgayrut, value);
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x060023B4 RID: 9140 RVA: 0x000892EC File Offset: 0x000874EC
		// (set) Token: 0x060023B5 RID: 9141 RVA: 0x00089309 File Offset: 0x00087509
		[Bindable(true)]
		[XmlAttribute("LuocdoNgaycatchi")]
		public DateTime? LuocdoNgaycatchi
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuPttt.Columns.LuocdoNgaycatchi);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.LuocdoNgaycatchi, value);
			}
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x060023B6 RID: 9142 RVA: 0x00089320 File Offset: 0x00087520
		// (set) Token: 0x060023B7 RID: 9143 RVA: 0x0008933D File Offset: 0x0008753D
		[Bindable(true)]
		[XmlAttribute("LuocdoKhac")]
		public string LuocdoKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.LuocdoKhac);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.LuocdoKhac, value);
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x060023B8 RID: 9144 RVA: 0x00089350 File Offset: 0x00087550
		// (set) Token: 0x060023B9 RID: 9145 RVA: 0x0008936D File Offset: 0x0008756D
		[XmlAttribute("Ngaytao")]
		[Bindable(true)]
		public DateTime? Ngaytao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuPttt.Columns.Ngaytao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.Ngaytao, value);
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x060023BA RID: 9146 RVA: 0x00089384 File Offset: 0x00087584
		// (set) Token: 0x060023BB RID: 9147 RVA: 0x000893A1 File Offset: 0x000875A1
		[XmlAttribute("Nguoitao")]
		[Bindable(true)]
		public string Nguoitao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.Nguoitao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.Nguoitao, value);
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x060023BC RID: 9148 RVA: 0x000893B4 File Offset: 0x000875B4
		// (set) Token: 0x060023BD RID: 9149 RVA: 0x000893D1 File Offset: 0x000875D1
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x060023BE RID: 9150 RVA: 0x000893E4 File Offset: 0x000875E4
		// (set) Token: 0x060023BF RID: 9151 RVA: 0x00089401 File Offset: 0x00087601
		[Bindable(true)]
		[XmlAttribute("Nguoisua")]
		public string Nguoisua
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuPttt.Columns.Nguoisua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.Nguoisua, value);
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x060023C0 RID: 9152 RVA: 0x00089414 File Offset: 0x00087614
		// (set) Token: 0x060023C1 RID: 9153 RVA: 0x00089431 File Offset: 0x00087631
		[Bindable(true)]
		[XmlAttribute("Ngaysua")]
		public DateTime? Ngaysua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuPttt.Columns.Ngaysua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuPttt.Columns.Ngaysua, value);
			}
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x00089448 File Offset: 0x00087648
		public static void Insert(long varIdChidinhChitiet, long varIdChitietDichvu, string varMaLuotkham, DateTime? varNgayPhauthuat, string varChandoanTruocpt, string varChandoanSaupt, string varPhuongphapPt, string varLoaiPt, string varPpVocam, string varBacsyPt, string varYta1, string varYta2, string varYta3, string varYta4, string varBacsyGayme, string varLuocdoDanluu, string varLuocdoBac, DateTime? varLuocdoNgayrut, DateTime? varLuocdoNgaycatchi, string varLuocdoKhac, DateTime? varNgaytao, string varNguoitao, string varIpMaytao, string varNguoisua, DateTime? varNgaysua)
		{
			KcbPhieuPttt kcbPhieuPttt = new KcbPhieuPttt();
			kcbPhieuPttt.IdChidinhChitiet = varIdChidinhChitiet;
			kcbPhieuPttt.IdChitietDichvu = varIdChitietDichvu;
			kcbPhieuPttt.MaLuotkham = varMaLuotkham;
			kcbPhieuPttt.NgayPhauthuat = varNgayPhauthuat;
			kcbPhieuPttt.ChandoanTruocpt = varChandoanTruocpt;
			kcbPhieuPttt.ChandoanSaupt = varChandoanSaupt;
			kcbPhieuPttt.PhuongphapPt = varPhuongphapPt;
			kcbPhieuPttt.LoaiPt = varLoaiPt;
			kcbPhieuPttt.PpVocam = varPpVocam;
			kcbPhieuPttt.BacsyPt = varBacsyPt;
			kcbPhieuPttt.Yta1 = varYta1;
			kcbPhieuPttt.Yta2 = varYta2;
			kcbPhieuPttt.Yta3 = varYta3;
			kcbPhieuPttt.Yta4 = varYta4;
			kcbPhieuPttt.BacsyGayme = varBacsyGayme;
			kcbPhieuPttt.LuocdoDanluu = varLuocdoDanluu;
			kcbPhieuPttt.LuocdoBac = varLuocdoBac;
			kcbPhieuPttt.LuocdoNgayrut = varLuocdoNgayrut;
			kcbPhieuPttt.LuocdoNgaycatchi = varLuocdoNgaycatchi;
			kcbPhieuPttt.LuocdoKhac = varLuocdoKhac;
			kcbPhieuPttt.Ngaytao = varNgaytao;
			kcbPhieuPttt.Nguoitao = varNguoitao;
			kcbPhieuPttt.IpMaytao = varIpMaytao;
			kcbPhieuPttt.Nguoisua = varNguoisua;
			kcbPhieuPttt.Ngaysua = varNgaysua;
			if (HttpContext.Current != null)
			{
				kcbPhieuPttt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuPttt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x00089578 File Offset: 0x00087778
		public static void Update(long varId, long varIdChidinhChitiet, long varIdChitietDichvu, string varMaLuotkham, DateTime? varNgayPhauthuat, string varChandoanTruocpt, string varChandoanSaupt, string varPhuongphapPt, string varLoaiPt, string varPpVocam, string varBacsyPt, string varYta1, string varYta2, string varYta3, string varYta4, string varBacsyGayme, string varLuocdoDanluu, string varLuocdoBac, DateTime? varLuocdoNgayrut, DateTime? varLuocdoNgaycatchi, string varLuocdoKhac, DateTime? varNgaytao, string varNguoitao, string varIpMaytao, string varNguoisua, DateTime? varNgaysua)
		{
			KcbPhieuPttt kcbPhieuPttt = new KcbPhieuPttt();
			kcbPhieuPttt.Id = varId;
			kcbPhieuPttt.IdChidinhChitiet = varIdChidinhChitiet;
			kcbPhieuPttt.IdChitietDichvu = varIdChitietDichvu;
			kcbPhieuPttt.MaLuotkham = varMaLuotkham;
			kcbPhieuPttt.NgayPhauthuat = varNgayPhauthuat;
			kcbPhieuPttt.ChandoanTruocpt = varChandoanTruocpt;
			kcbPhieuPttt.ChandoanSaupt = varChandoanSaupt;
			kcbPhieuPttt.PhuongphapPt = varPhuongphapPt;
			kcbPhieuPttt.LoaiPt = varLoaiPt;
			kcbPhieuPttt.PpVocam = varPpVocam;
			kcbPhieuPttt.BacsyPt = varBacsyPt;
			kcbPhieuPttt.Yta1 = varYta1;
			kcbPhieuPttt.Yta2 = varYta2;
			kcbPhieuPttt.Yta3 = varYta3;
			kcbPhieuPttt.Yta4 = varYta4;
			kcbPhieuPttt.BacsyGayme = varBacsyGayme;
			kcbPhieuPttt.LuocdoDanluu = varLuocdoDanluu;
			kcbPhieuPttt.LuocdoBac = varLuocdoBac;
			kcbPhieuPttt.LuocdoNgayrut = varLuocdoNgayrut;
			kcbPhieuPttt.LuocdoNgaycatchi = varLuocdoNgaycatchi;
			kcbPhieuPttt.LuocdoKhac = varLuocdoKhac;
			kcbPhieuPttt.Ngaytao = varNgaytao;
			kcbPhieuPttt.Nguoitao = varNguoitao;
			kcbPhieuPttt.IpMaytao = varIpMaytao;
			kcbPhieuPttt.Nguoisua = varNguoisua;
			kcbPhieuPttt.Ngaysua = varNgaysua;
			kcbPhieuPttt.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbPhieuPttt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuPttt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x060023C4 RID: 9156 RVA: 0x000896BC File Offset: 0x000878BC
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[0];
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x060023C5 RID: 9157 RVA: 0x000896E0 File Offset: 0x000878E0
		public static TableSchema.TableColumn IdChidinhChitietColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[1];
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x060023C6 RID: 9158 RVA: 0x00089704 File Offset: 0x00087904
		public static TableSchema.TableColumn IdChitietDichvuColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[2];
			}
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x060023C7 RID: 9159 RVA: 0x00089728 File Offset: 0x00087928
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[3];
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x060023C8 RID: 9160 RVA: 0x0008974C File Offset: 0x0008794C
		public static TableSchema.TableColumn NgayPhauthuatColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[4];
			}
		}

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x060023C9 RID: 9161 RVA: 0x00089770 File Offset: 0x00087970
		public static TableSchema.TableColumn ChandoanTruocptColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[5];
			}
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x060023CA RID: 9162 RVA: 0x00089794 File Offset: 0x00087994
		public static TableSchema.TableColumn ChandoanSauptColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[6];
			}
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x060023CB RID: 9163 RVA: 0x000897B8 File Offset: 0x000879B8
		public static TableSchema.TableColumn PhuongphapPtColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[7];
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x060023CC RID: 9164 RVA: 0x000897DC File Offset: 0x000879DC
		public static TableSchema.TableColumn LoaiPtColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[8];
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x060023CD RID: 9165 RVA: 0x00089800 File Offset: 0x00087A00
		public static TableSchema.TableColumn PpVocamColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[9];
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x060023CE RID: 9166 RVA: 0x00089824 File Offset: 0x00087A24
		public static TableSchema.TableColumn BacsyPtColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[10];
			}
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x060023CF RID: 9167 RVA: 0x00089848 File Offset: 0x00087A48
		public static TableSchema.TableColumn Yta1Column
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[11];
			}
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x060023D0 RID: 9168 RVA: 0x0008986C File Offset: 0x00087A6C
		public static TableSchema.TableColumn Yta2Column
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[12];
			}
		}

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x060023D1 RID: 9169 RVA: 0x00089890 File Offset: 0x00087A90
		public static TableSchema.TableColumn Yta3Column
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[13];
			}
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x060023D2 RID: 9170 RVA: 0x000898B4 File Offset: 0x00087AB4
		public static TableSchema.TableColumn Yta4Column
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[14];
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x060023D3 RID: 9171 RVA: 0x000898D8 File Offset: 0x00087AD8
		public static TableSchema.TableColumn BacsyGaymeColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[15];
			}
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x060023D4 RID: 9172 RVA: 0x000898FC File Offset: 0x00087AFC
		public static TableSchema.TableColumn LuocdoDanluuColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[16];
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x060023D5 RID: 9173 RVA: 0x00089920 File Offset: 0x00087B20
		public static TableSchema.TableColumn LuocdoBacColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[17];
			}
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x060023D6 RID: 9174 RVA: 0x00089944 File Offset: 0x00087B44
		public static TableSchema.TableColumn LuocdoNgayrutColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[18];
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x060023D7 RID: 9175 RVA: 0x00089968 File Offset: 0x00087B68
		public static TableSchema.TableColumn LuocdoNgaycatchiColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[19];
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x060023D8 RID: 9176 RVA: 0x0008998C File Offset: 0x00087B8C
		public static TableSchema.TableColumn LuocdoKhacColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[20];
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x060023D9 RID: 9177 RVA: 0x000899B0 File Offset: 0x00087BB0
		public static TableSchema.TableColumn NgaytaoColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[21];
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x060023DA RID: 9178 RVA: 0x000899D4 File Offset: 0x00087BD4
		public static TableSchema.TableColumn NguoitaoColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[22];
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x060023DB RID: 9179 RVA: 0x000899F8 File Offset: 0x00087BF8
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[23];
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x060023DC RID: 9180 RVA: 0x00089A1C File Offset: 0x00087C1C
		public static TableSchema.TableColumn NguoisuaColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[24];
			}
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x060023DD RID: 9181 RVA: 0x00089A40 File Offset: 0x00087C40
		public static TableSchema.TableColumn NgaysuaColumn
		{
			get
			{
				return KcbPhieuPttt.Schema.Columns[25];
			}
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x00089A64 File Offset: 0x00087C64
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x00089A7C File Offset: 0x00087C7C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x00089A94 File Offset: 0x00087C94
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x00089A9C File Offset: 0x00087C9C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x00089AA5 File Offset: 0x00087CA5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x00089AAE File Offset: 0x00087CAE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x00089AB8 File Offset: 0x00087CB8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x00089AD0 File Offset: 0x00087CD0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x00089AE8 File Offset: 0x00087CE8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x00089B00 File Offset: 0x00087D00
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x00089B18 File Offset: 0x00087D18
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x00089B30 File Offset: 0x00087D30
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x00089B47 File Offset: 0x00087D47
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x00089B4F File Offset: 0x00087D4F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x00089B57 File Offset: 0x00087D57
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x00089B60 File Offset: 0x00087D60
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x00089B78 File Offset: 0x00087D78
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x00089B90 File Offset: 0x00087D90
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x00089BA8 File Offset: 0x00087DA8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x00089BBF File Offset: 0x00087DBF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x00089BCC File Offset: 0x00087DCC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x00089BE4 File Offset: 0x00087DE4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x00089BFC File Offset: 0x00087DFC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x00089C14 File Offset: 0x00087E14
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x00089C2C File Offset: 0x00087E2C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x00089C44 File Offset: 0x00087E44
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060023F8 RID: 9208 RVA: 0x00089C50 File Offset: 0x00087E50
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x00089C67 File Offset: 0x00087E67
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x00089C70 File Offset: 0x00087E70
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x00089C7C File Offset: 0x00087E7C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060023FC RID: 9212 RVA: 0x00089C93 File Offset: 0x00087E93
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x00089C9B File Offset: 0x00087E9B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x00089CA3 File Offset: 0x00087EA3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060023FF RID: 9215 RVA: 0x00089CAC File Offset: 0x00087EAC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002400 RID: 9216 RVA: 0x00089CC3 File Offset: 0x00087EC3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002401 RID: 9217 RVA: 0x00089CCC File Offset: 0x00087ECC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x00089CE3 File Offset: 0x00087EE3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x00089CEC File Offset: 0x00087EEC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x00089D04 File Offset: 0x00087F04
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x00089D1C File Offset: 0x00087F1C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000108 RID: 264
		public struct Columns
		{
			// Token: 0x040007BF RID: 1983
			public static string Id = "Id";

			// Token: 0x040007C0 RID: 1984
			public static string IdChidinhChitiet = "Id_chidinh_chitiet";

			// Token: 0x040007C1 RID: 1985
			public static string IdChitietDichvu = "Id_chitiet_dichvu";

			// Token: 0x040007C2 RID: 1986
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040007C3 RID: 1987
			public static string NgayPhauthuat = "ngay_phauthuat";

			// Token: 0x040007C4 RID: 1988
			public static string ChandoanTruocpt = "chandoan_truocpt";

			// Token: 0x040007C5 RID: 1989
			public static string ChandoanSaupt = "chandoan_saupt";

			// Token: 0x040007C6 RID: 1990
			public static string PhuongphapPt = "phuongphap_pt";

			// Token: 0x040007C7 RID: 1991
			public static string LoaiPt = "loai_pt";

			// Token: 0x040007C8 RID: 1992
			public static string PpVocam = "pp_vocam";

			// Token: 0x040007C9 RID: 1993
			public static string BacsyPt = "bacsy_pt";

			// Token: 0x040007CA RID: 1994
			public static string Yta1 = "yta_1";

			// Token: 0x040007CB RID: 1995
			public static string Yta2 = "yta_2";

			// Token: 0x040007CC RID: 1996
			public static string Yta3 = "yta_3";

			// Token: 0x040007CD RID: 1997
			public static string Yta4 = "yta_4";

			// Token: 0x040007CE RID: 1998
			public static string BacsyGayme = "bacsy_gayme";

			// Token: 0x040007CF RID: 1999
			public static string LuocdoDanluu = "luocdo_danluu";

			// Token: 0x040007D0 RID: 2000
			public static string LuocdoBac = "luocdo_bac";

			// Token: 0x040007D1 RID: 2001
			public static string LuocdoNgayrut = "luocdo_ngayrut";

			// Token: 0x040007D2 RID: 2002
			public static string LuocdoNgaycatchi = "luocdo_ngaycatchi";

			// Token: 0x040007D3 RID: 2003
			public static string LuocdoKhac = "luocdo_khac";

			// Token: 0x040007D4 RID: 2004
			public static string Ngaytao = "ngaytao";

			// Token: 0x040007D5 RID: 2005
			public static string Nguoitao = "nguoitao";

			// Token: 0x040007D6 RID: 2006
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040007D7 RID: 2007
			public static string Nguoisua = "nguoisua";

			// Token: 0x040007D8 RID: 2008
			public static string Ngaysua = "ngaysua";
		}
	}
}
