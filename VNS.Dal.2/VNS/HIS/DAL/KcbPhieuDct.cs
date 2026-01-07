using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000FB RID: 251
	[Serializable]
	public class KcbPhieuDct : ActiveRecord<KcbPhieuDct>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600225F RID: 8799 RVA: 0x00084810 File Offset: 0x00082A10
		public KcbPhieuDct()
		{
			KcbPhieuDct.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x0008482F File Offset: 0x00082A2F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x0008483C File Offset: 0x00082A3C
		public KcbPhieuDct(bool useDatabaseDefaults)
		{
			KcbPhieuDct.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002262 RID: 8802 RVA: 0x0008486E File Offset: 0x00082A6E
		public KcbPhieuDct(object keyID)
		{
			KcbPhieuDct.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x0008488E File Offset: 0x00082A8E
		public KcbPhieuDct(string columnName, object columnValue)
		{
			KcbPhieuDct.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x000848AF File Offset: 0x00082AAF
		protected static void SetSQLProps()
		{
			KcbPhieuDct.GetTableSchema();
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x000848B8 File Offset: 0x00082AB8
		public static Query CreateQuery()
		{
			return new Query(KcbPhieuDct.Schema);
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06002266 RID: 8806 RVA: 0x000848D4 File Offset: 0x00082AD4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbPhieuDct>.BaseSchema == null)
				{
					KcbPhieuDct.SetSQLProps();
				}
				return RecordBase<KcbPhieuDct>.BaseSchema;
			}
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x00084900 File Offset: 0x00082B00
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbPhieuDct>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_phieu_dct", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieu_dct";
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
				tableColumn2.ColumnName = "ma_phieu_dct";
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
				tableColumn3.ColumnName = "ma_luotkham";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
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
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "tong_tien";
				tableColumn5.DataType = DbType.Decimal;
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
				tableColumn6.ColumnName = "bhyt_chitra";
				tableColumn6.DataType = DbType.Decimal;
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
				tableColumn7.ColumnName = "bnhan_chitra";
				tableColumn7.DataType = DbType.Decimal;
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
				tableColumn8.ColumnName = "nguoi_tao";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 20;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ngay_tao";
				tableColumn9.DataType = DbType.DateTime;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "(getdate())";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngay_sua";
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
				tableColumn11.ColumnName = "nguoi_sua";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 20;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "loai_thanhtoan";
				tableColumn12.DataType = DbType.Byte;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "((0))";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ma_khoa_thuchien";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 10;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ten_loaithanhtoan";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 30;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "id_lichsu_doituong_Kcb";
				tableColumn15.DataType = DbType.Int64;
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
				tableColumn16.ColumnName = "mathe_bhyt";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 30;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ip_maytao";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 30;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ip_maysua";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 30;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ten_maytao";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 100;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "ten_maysua";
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
				tableColumn21.ColumnName = "trangthai_xml";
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
				RecordBase<KcbPhieuDct>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_phieu_dct", table);
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06002268 RID: 8808 RVA: 0x00085390 File Offset: 0x00083590
		// (set) Token: 0x06002269 RID: 8809 RVA: 0x000853AD File Offset: 0x000835AD
		[XmlAttribute("IdPhieuDct")]
		[Bindable(true)]
		public long IdPhieuDct
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuDct.Columns.IdPhieuDct);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.IdPhieuDct, value);
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x0600226A RID: 8810 RVA: 0x000853C4 File Offset: 0x000835C4
		// (set) Token: 0x0600226B RID: 8811 RVA: 0x000853E1 File Offset: 0x000835E1
		[Bindable(true)]
		[XmlAttribute("MaPhieuDct")]
		public string MaPhieuDct
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuDct.Columns.MaPhieuDct);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.MaPhieuDct, value);
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x0600226C RID: 8812 RVA: 0x000853F4 File Offset: 0x000835F4
		// (set) Token: 0x0600226D RID: 8813 RVA: 0x00085411 File Offset: 0x00083611
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuDct.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x0600226E RID: 8814 RVA: 0x00085424 File Offset: 0x00083624
		// (set) Token: 0x0600226F RID: 8815 RVA: 0x00085441 File Offset: 0x00083641
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbPhieuDct.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06002270 RID: 8816 RVA: 0x00085458 File Offset: 0x00083658
		// (set) Token: 0x06002271 RID: 8817 RVA: 0x00085475 File Offset: 0x00083675
		[Bindable(true)]
		[XmlAttribute("TongTien")]
		public decimal? TongTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbPhieuDct.Columns.TongTien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.TongTien, value);
			}
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06002272 RID: 8818 RVA: 0x0008548C File Offset: 0x0008368C
		// (set) Token: 0x06002273 RID: 8819 RVA: 0x000854A9 File Offset: 0x000836A9
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
		public decimal? BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbPhieuDct.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.BhytChitra, value);
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06002274 RID: 8820 RVA: 0x000854C0 File Offset: 0x000836C0
		// (set) Token: 0x06002275 RID: 8821 RVA: 0x000854DD File Offset: 0x000836DD
		[Bindable(true)]
		[XmlAttribute("BnhanChitra")]
		public decimal? BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbPhieuDct.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06002276 RID: 8822 RVA: 0x000854F4 File Offset: 0x000836F4
		// (set) Token: 0x06002277 RID: 8823 RVA: 0x00085511 File Offset: 0x00083711
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuDct.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06002278 RID: 8824 RVA: 0x00085524 File Offset: 0x00083724
		// (set) Token: 0x06002279 RID: 8825 RVA: 0x00085541 File Offset: 0x00083741
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuDct.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x0600227A RID: 8826 RVA: 0x00085558 File Offset: 0x00083758
		// (set) Token: 0x0600227B RID: 8827 RVA: 0x00085575 File Offset: 0x00083775
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuDct.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x0600227C RID: 8828 RVA: 0x0008558C File Offset: 0x0008378C
		// (set) Token: 0x0600227D RID: 8829 RVA: 0x000855A9 File Offset: 0x000837A9
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuDct.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x0600227E RID: 8830 RVA: 0x000855BC File Offset: 0x000837BC
		// (set) Token: 0x0600227F RID: 8831 RVA: 0x000855D9 File Offset: 0x000837D9
		[XmlAttribute("LoaiThanhtoan")]
		[Bindable(true)]
		public byte? LoaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbPhieuDct.Columns.LoaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.LoaiThanhtoan, value);
			}
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06002280 RID: 8832 RVA: 0x000855F0 File Offset: 0x000837F0
		// (set) Token: 0x06002281 RID: 8833 RVA: 0x0008560D File Offset: 0x0008380D
		[Bindable(true)]
		[XmlAttribute("MaKhoaThuchien")]
		public string MaKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuDct.Columns.MaKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.MaKhoaThuchien, value);
			}
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06002282 RID: 8834 RVA: 0x00085620 File Offset: 0x00083820
		// (set) Token: 0x06002283 RID: 8835 RVA: 0x0008563D File Offset: 0x0008383D
		[XmlAttribute("TenLoaithanhtoan")]
		[Bindable(true)]
		public string TenLoaithanhtoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuDct.Columns.TenLoaithanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.TenLoaithanhtoan, value);
			}
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06002284 RID: 8836 RVA: 0x00085650 File Offset: 0x00083850
		// (set) Token: 0x06002285 RID: 8837 RVA: 0x0008566D File Offset: 0x0008386D
		[XmlAttribute("IdLichsuDoituongKcb")]
		[Bindable(true)]
		public long? IdLichsuDoituongKcb
		{
			get
			{
				return base.GetColumnValue<long?>(KcbPhieuDct.Columns.IdLichsuDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.IdLichsuDoituongKcb, value);
			}
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06002286 RID: 8838 RVA: 0x00085684 File Offset: 0x00083884
		// (set) Token: 0x06002287 RID: 8839 RVA: 0x000856A1 File Offset: 0x000838A1
		[XmlAttribute("MatheBhyt")]
		[Bindable(true)]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuDct.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06002288 RID: 8840 RVA: 0x000856B4 File Offset: 0x000838B4
		// (set) Token: 0x06002289 RID: 8841 RVA: 0x000856D1 File Offset: 0x000838D1
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuDct.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x0600228A RID: 8842 RVA: 0x000856E4 File Offset: 0x000838E4
		// (set) Token: 0x0600228B RID: 8843 RVA: 0x00085701 File Offset: 0x00083901
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuDct.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.IpMaysua, value);
			}
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x0600228C RID: 8844 RVA: 0x00085714 File Offset: 0x00083914
		// (set) Token: 0x0600228D RID: 8845 RVA: 0x00085731 File Offset: 0x00083931
		[XmlAttribute("TenMaytao")]
		[Bindable(true)]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuDct.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.TenMaytao, value);
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x0600228E RID: 8846 RVA: 0x00085744 File Offset: 0x00083944
		// (set) Token: 0x0600228F RID: 8847 RVA: 0x00085761 File Offset: 0x00083961
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuDct.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.TenMaysua, value);
			}
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06002290 RID: 8848 RVA: 0x00085774 File Offset: 0x00083974
		// (set) Token: 0x06002291 RID: 8849 RVA: 0x00085791 File Offset: 0x00083991
		[XmlAttribute("TrangthaiXml")]
		[Bindable(true)]
		public byte? TrangthaiXml
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbPhieuDct.Columns.TrangthaiXml);
			}
			set
			{
				base.SetColumnValue(KcbPhieuDct.Columns.TrangthaiXml, value);
			}
		}

		// Token: 0x06002292 RID: 8850 RVA: 0x000857A8 File Offset: 0x000839A8
		public static void Insert(string varMaPhieuDct, string varMaLuotkham, long? varIdBenhnhan, decimal? varTongTien, decimal? varBhytChitra, decimal? varBnhanChitra, string varNguoiTao, DateTime varNgayTao, DateTime? varNgaySua, string varNguoiSua, byte? varLoaiThanhtoan, string varMaKhoaThuchien, string varTenLoaithanhtoan, long? varIdLichsuDoituongKcb, string varMatheBhyt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, byte? varTrangthaiXml)
		{
			KcbPhieuDct kcbPhieuDct = new KcbPhieuDct();
			kcbPhieuDct.MaPhieuDct = varMaPhieuDct;
			kcbPhieuDct.MaLuotkham = varMaLuotkham;
			kcbPhieuDct.IdBenhnhan = varIdBenhnhan;
			kcbPhieuDct.TongTien = varTongTien;
			kcbPhieuDct.BhytChitra = varBhytChitra;
			kcbPhieuDct.BnhanChitra = varBnhanChitra;
			kcbPhieuDct.NguoiTao = varNguoiTao;
			kcbPhieuDct.NgayTao = varNgayTao;
			kcbPhieuDct.NgaySua = varNgaySua;
			kcbPhieuDct.NguoiSua = varNguoiSua;
			kcbPhieuDct.LoaiThanhtoan = varLoaiThanhtoan;
			kcbPhieuDct.MaKhoaThuchien = varMaKhoaThuchien;
			kcbPhieuDct.TenLoaithanhtoan = varTenLoaithanhtoan;
			kcbPhieuDct.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbPhieuDct.MatheBhyt = varMatheBhyt;
			kcbPhieuDct.IpMaytao = varIpMaytao;
			kcbPhieuDct.IpMaysua = varIpMaysua;
			kcbPhieuDct.TenMaytao = varTenMaytao;
			kcbPhieuDct.TenMaysua = varTenMaysua;
			kcbPhieuDct.TrangthaiXml = varTrangthaiXml;
			if (HttpContext.Current != null)
			{
				kcbPhieuDct.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuDct.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x000858AC File Offset: 0x00083AAC
		public static void Update(long varIdPhieuDct, string varMaPhieuDct, string varMaLuotkham, long? varIdBenhnhan, decimal? varTongTien, decimal? varBhytChitra, decimal? varBnhanChitra, string varNguoiTao, DateTime varNgayTao, DateTime? varNgaySua, string varNguoiSua, byte? varLoaiThanhtoan, string varMaKhoaThuchien, string varTenLoaithanhtoan, long? varIdLichsuDoituongKcb, string varMatheBhyt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, byte? varTrangthaiXml)
		{
			KcbPhieuDct kcbPhieuDct = new KcbPhieuDct();
			kcbPhieuDct.IdPhieuDct = varIdPhieuDct;
			kcbPhieuDct.MaPhieuDct = varMaPhieuDct;
			kcbPhieuDct.MaLuotkham = varMaLuotkham;
			kcbPhieuDct.IdBenhnhan = varIdBenhnhan;
			kcbPhieuDct.TongTien = varTongTien;
			kcbPhieuDct.BhytChitra = varBhytChitra;
			kcbPhieuDct.BnhanChitra = varBnhanChitra;
			kcbPhieuDct.NguoiTao = varNguoiTao;
			kcbPhieuDct.NgayTao = varNgayTao;
			kcbPhieuDct.NgaySua = varNgaySua;
			kcbPhieuDct.NguoiSua = varNguoiSua;
			kcbPhieuDct.LoaiThanhtoan = varLoaiThanhtoan;
			kcbPhieuDct.MaKhoaThuchien = varMaKhoaThuchien;
			kcbPhieuDct.TenLoaithanhtoan = varTenLoaithanhtoan;
			kcbPhieuDct.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbPhieuDct.MatheBhyt = varMatheBhyt;
			kcbPhieuDct.IpMaytao = varIpMaytao;
			kcbPhieuDct.IpMaysua = varIpMaysua;
			kcbPhieuDct.TenMaytao = varTenMaytao;
			kcbPhieuDct.TenMaysua = varTenMaysua;
			kcbPhieuDct.TrangthaiXml = varTrangthaiXml;
			kcbPhieuDct.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbPhieuDct.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuDct.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06002294 RID: 8852 RVA: 0x000859C0 File Offset: 0x00083BC0
		public static TableSchema.TableColumn IdPhieuDctColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[0];
			}
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06002295 RID: 8853 RVA: 0x000859E4 File Offset: 0x00083BE4
		public static TableSchema.TableColumn MaPhieuDctColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[1];
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06002296 RID: 8854 RVA: 0x00085A08 File Offset: 0x00083C08
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[2];
			}
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06002297 RID: 8855 RVA: 0x00085A2C File Offset: 0x00083C2C
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[3];
			}
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06002298 RID: 8856 RVA: 0x00085A50 File Offset: 0x00083C50
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[4];
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06002299 RID: 8857 RVA: 0x00085A74 File Offset: 0x00083C74
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[5];
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x0600229A RID: 8858 RVA: 0x00085A98 File Offset: 0x00083C98
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[6];
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x0600229B RID: 8859 RVA: 0x00085ABC File Offset: 0x00083CBC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[7];
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x0600229C RID: 8860 RVA: 0x00085AE0 File Offset: 0x00083CE0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[8];
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x0600229D RID: 8861 RVA: 0x00085B04 File Offset: 0x00083D04
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[9];
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x0600229E RID: 8862 RVA: 0x00085B28 File Offset: 0x00083D28
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[10];
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x0600229F RID: 8863 RVA: 0x00085B4C File Offset: 0x00083D4C
		public static TableSchema.TableColumn LoaiThanhtoanColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[11];
			}
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x060022A0 RID: 8864 RVA: 0x00085B70 File Offset: 0x00083D70
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[12];
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x060022A1 RID: 8865 RVA: 0x00085B94 File Offset: 0x00083D94
		public static TableSchema.TableColumn TenLoaithanhtoanColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[13];
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x060022A2 RID: 8866 RVA: 0x00085BB8 File Offset: 0x00083DB8
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[14];
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x060022A3 RID: 8867 RVA: 0x00085BDC File Offset: 0x00083DDC
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[15];
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x060022A4 RID: 8868 RVA: 0x00085C00 File Offset: 0x00083E00
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[16];
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x060022A5 RID: 8869 RVA: 0x00085C24 File Offset: 0x00083E24
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[17];
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x060022A6 RID: 8870 RVA: 0x00085C48 File Offset: 0x00083E48
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[18];
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x060022A7 RID: 8871 RVA: 0x00085C6C File Offset: 0x00083E6C
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[19];
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x060022A8 RID: 8872 RVA: 0x00085C90 File Offset: 0x00083E90
		public static TableSchema.TableColumn TrangthaiXmlColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[20];
			}
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x00085CB4 File Offset: 0x00083EB4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x00085CCC File Offset: 0x00083ECC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x00085CE4 File Offset: 0x00083EE4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x00085CEC File Offset: 0x00083EEC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x00085CF5 File Offset: 0x00083EF5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x00085CFE File Offset: 0x00083EFE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x00085D08 File Offset: 0x00083F08
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x00085D20 File Offset: 0x00083F20
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x00085D38 File Offset: 0x00083F38
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x00085D50 File Offset: 0x00083F50
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x00085D68 File Offset: 0x00083F68
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x00085D80 File Offset: 0x00083F80
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x00085D97 File Offset: 0x00083F97
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x00085D9F File Offset: 0x00083F9F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x00085DA7 File Offset: 0x00083FA7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x00085DB0 File Offset: 0x00083FB0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x00085DC8 File Offset: 0x00083FC8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060022BA RID: 8890 RVA: 0x00085DE0 File Offset: 0x00083FE0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060022BB RID: 8891 RVA: 0x00085DF8 File Offset: 0x00083FF8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x00085E0F File Offset: 0x0008400F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x00085E1C File Offset: 0x0008401C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x00085E34 File Offset: 0x00084034
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060022BF RID: 8895 RVA: 0x00085E4C File Offset: 0x0008404C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x00085E64 File Offset: 0x00084064
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x00085E7C File Offset: 0x0008407C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x00085E94 File Offset: 0x00084094
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x00085EA0 File Offset: 0x000840A0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x00085EB7 File Offset: 0x000840B7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x00085EC0 File Offset: 0x000840C0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x00085ECC File Offset: 0x000840CC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x00085EE3 File Offset: 0x000840E3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x00085EEB File Offset: 0x000840EB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x00085EF3 File Offset: 0x000840F3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x00085EFC File Offset: 0x000840FC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x00085F13 File Offset: 0x00084113
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x00085F1C File Offset: 0x0008411C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x00085F33 File Offset: 0x00084133
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x00085F3C File Offset: 0x0008413C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x00085F54 File Offset: 0x00084154
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x00085F6C File Offset: 0x0008416C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000FC RID: 252
		public struct Columns
		{
			// Token: 0x04000796 RID: 1942
			public static string IdPhieuDct = "id_phieu_dct";

			// Token: 0x04000797 RID: 1943
			public static string MaPhieuDct = "ma_phieu_dct";

			// Token: 0x04000798 RID: 1944
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000799 RID: 1945
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400079A RID: 1946
			public static string TongTien = "tong_tien";

			// Token: 0x0400079B RID: 1947
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x0400079C RID: 1948
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x0400079D RID: 1949
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400079E RID: 1950
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400079F RID: 1951
			public static string NgaySua = "ngay_sua";

			// Token: 0x040007A0 RID: 1952
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040007A1 RID: 1953
			public static string LoaiThanhtoan = "loai_thanhtoan";

			// Token: 0x040007A2 RID: 1954
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x040007A3 RID: 1955
			public static string TenLoaithanhtoan = "ten_loaithanhtoan";

			// Token: 0x040007A4 RID: 1956
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x040007A5 RID: 1957
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x040007A6 RID: 1958
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040007A7 RID: 1959
			public static string IpMaysua = "ip_maysua";

			// Token: 0x040007A8 RID: 1960
			public static string TenMaytao = "ten_maytao";

			// Token: 0x040007A9 RID: 1961
			public static string TenMaysua = "ten_maysua";

			// Token: 0x040007AA RID: 1962
			public static string TrangthaiXml = "trangthai_xml";
		}
	}
}
