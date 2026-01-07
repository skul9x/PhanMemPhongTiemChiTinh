using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E0 RID: 480
	[Serializable]
	public class TPhieutrathuocthua : ActiveRecord<TPhieutrathuocthua>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600387D RID: 14461 RVA: 0x000DB7E4 File Offset: 0x000D99E4
		public TPhieutrathuocthua()
		{
			TPhieutrathuocthua.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600387E RID: 14462 RVA: 0x000DB803 File Offset: 0x000D9A03
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x000DB810 File Offset: 0x000D9A10
		public TPhieutrathuocthua(bool useDatabaseDefaults)
		{
			TPhieutrathuocthua.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003880 RID: 14464 RVA: 0x000DB842 File Offset: 0x000D9A42
		public TPhieutrathuocthua(object keyID)
		{
			TPhieutrathuocthua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003881 RID: 14465 RVA: 0x000DB862 File Offset: 0x000D9A62
		public TPhieutrathuocthua(string columnName, object columnValue)
		{
			TPhieutrathuocthua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003882 RID: 14466 RVA: 0x000DB883 File Offset: 0x000D9A83
		protected static void SetSQLProps()
		{
			TPhieutrathuocthua.GetTableSchema();
		}

		// Token: 0x06003883 RID: 14467 RVA: 0x000DB88C File Offset: 0x000D9A8C
		public static Query CreateQuery()
		{
			return new Query(TPhieutrathuocthua.Schema);
		}

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x06003884 RID: 14468 RVA: 0x000DB8A8 File Offset: 0x000D9AA8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieutrathuocthua>.BaseSchema == null)
				{
					TPhieutrathuocthua.SetSQLProps();
				}
				return RecordBase<TPhieutrathuocthua>.BaseSchema;
			}
		}

		// Token: 0x06003885 RID: 14469 RVA: 0x000DB8D4 File Offset: 0x000D9AD4
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieutrathuocthua>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieutrathuocthua", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "ma_phieu";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ngay_lapphieu";
				tableColumn3.DataType = DbType.DateTime;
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
				tableColumn4.ColumnName = "nguoi_lapphieu";
				tableColumn4.DataType = DbType.Int16;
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
				tableColumn5.ColumnName = "ngay_tra";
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
				tableColumn6.ColumnName = "nguoi_tra";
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
				tableColumn7.ColumnName = "nguoi_nhan";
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
				tableColumn8.ColumnName = "id_khoatra";
				tableColumn8.DataType = DbType.Int16;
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
				tableColumn9.ColumnName = "id_khonhan";
				tableColumn9.DataType = DbType.Int16;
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
				tableColumn10.ColumnName = "kieu_thuoc_vt";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 10;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "trang_thai";
				tableColumn11.DataType = DbType.Byte;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nguoi_tao";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 30;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = false;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngay_tao";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = false;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nguoi_sua";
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
				tableColumn15.ColumnName = "ngay_sua";
				tableColumn15.DataType = DbType.DateTime;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				RecordBase<TPhieutrathuocthua>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieutrathuocthua", table);
			}
		}

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x06003886 RID: 14470 RVA: 0x000DC070 File Offset: 0x000DA270
		// (set) Token: 0x06003887 RID: 14471 RVA: 0x000DC08D File Offset: 0x000DA28D
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(TPhieutrathuocthua.Columns.Id);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.Id, value);
			}
		}

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x06003888 RID: 14472 RVA: 0x000DC0A4 File Offset: 0x000DA2A4
		// (set) Token: 0x06003889 RID: 14473 RVA: 0x000DC0C1 File Offset: 0x000DA2C1
		[XmlAttribute("MaPhieu")]
		[Bindable(true)]
		public string MaPhieu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocthua.Columns.MaPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.MaPhieu, value);
			}
		}

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x0600388A RID: 14474 RVA: 0x000DC0D4 File Offset: 0x000DA2D4
		// (set) Token: 0x0600388B RID: 14475 RVA: 0x000DC0F1 File Offset: 0x000DA2F1
		[XmlAttribute("NgayLapphieu")]
		[Bindable(true)]
		public DateTime NgayLapphieu
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieutrathuocthua.Columns.NgayLapphieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.NgayLapphieu, value);
			}
		}

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x0600388C RID: 14476 RVA: 0x000DC108 File Offset: 0x000DA308
		// (set) Token: 0x0600388D RID: 14477 RVA: 0x000DC125 File Offset: 0x000DA325
		[Bindable(true)]
		[XmlAttribute("NguoiLapphieu")]
		public short NguoiLapphieu
		{
			get
			{
				return base.GetColumnValue<short>(TPhieutrathuocthua.Columns.NguoiLapphieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.NguoiLapphieu, value);
			}
		}

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x0600388E RID: 14478 RVA: 0x000DC13C File Offset: 0x000DA33C
		// (set) Token: 0x0600388F RID: 14479 RVA: 0x000DC159 File Offset: 0x000DA359
		[XmlAttribute("NgayTra")]
		[Bindable(true)]
		public DateTime? NgayTra
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieutrathuocthua.Columns.NgayTra);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.NgayTra, value);
			}
		}

		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x06003890 RID: 14480 RVA: 0x000DC170 File Offset: 0x000DA370
		// (set) Token: 0x06003891 RID: 14481 RVA: 0x000DC18D File Offset: 0x000DA38D
		[Bindable(true)]
		[XmlAttribute("NguoiTra")]
		public short? NguoiTra
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocthua.Columns.NguoiTra);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.NguoiTra, value);
			}
		}

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x06003892 RID: 14482 RVA: 0x000DC1A4 File Offset: 0x000DA3A4
		// (set) Token: 0x06003893 RID: 14483 RVA: 0x000DC1C1 File Offset: 0x000DA3C1
		[Bindable(true)]
		[XmlAttribute("NguoiNhan")]
		public short? NguoiNhan
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocthua.Columns.NguoiNhan);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.NguoiNhan, value);
			}
		}

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x06003894 RID: 14484 RVA: 0x000DC1D8 File Offset: 0x000DA3D8
		// (set) Token: 0x06003895 RID: 14485 RVA: 0x000DC1F5 File Offset: 0x000DA3F5
		[XmlAttribute("IdKhoatra")]
		[Bindable(true)]
		public short IdKhoatra
		{
			get
			{
				return base.GetColumnValue<short>(TPhieutrathuocthua.Columns.IdKhoatra);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.IdKhoatra, value);
			}
		}

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x06003896 RID: 14486 RVA: 0x000DC20C File Offset: 0x000DA40C
		// (set) Token: 0x06003897 RID: 14487 RVA: 0x000DC229 File Offset: 0x000DA429
		[Bindable(true)]
		[XmlAttribute("IdKhonhan")]
		public short IdKhonhan
		{
			get
			{
				return base.GetColumnValue<short>(TPhieutrathuocthua.Columns.IdKhonhan);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.IdKhonhan, value);
			}
		}

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x06003898 RID: 14488 RVA: 0x000DC240 File Offset: 0x000DA440
		// (set) Token: 0x06003899 RID: 14489 RVA: 0x000DC25D File Offset: 0x000DA45D
		[XmlAttribute("KieuThuocVt")]
		[Bindable(true)]
		public string KieuThuocVt
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocthua.Columns.KieuThuocVt);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.KieuThuocVt, value);
			}
		}

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x0600389A RID: 14490 RVA: 0x000DC270 File Offset: 0x000DA470
		// (set) Token: 0x0600389B RID: 14491 RVA: 0x000DC28D File Offset: 0x000DA48D
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(TPhieutrathuocthua.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x0600389C RID: 14492 RVA: 0x000DC2A4 File Offset: 0x000DA4A4
		// (set) Token: 0x0600389D RID: 14493 RVA: 0x000DC2C1 File Offset: 0x000DA4C1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocthua.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x0600389E RID: 14494 RVA: 0x000DC2D4 File Offset: 0x000DA4D4
		// (set) Token: 0x0600389F RID: 14495 RVA: 0x000DC2F1 File Offset: 0x000DA4F1
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieutrathuocthua.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x060038A0 RID: 14496 RVA: 0x000DC308 File Offset: 0x000DA508
		// (set) Token: 0x060038A1 RID: 14497 RVA: 0x000DC325 File Offset: 0x000DA525
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocthua.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x060038A2 RID: 14498 RVA: 0x000DC338 File Offset: 0x000DA538
		// (set) Token: 0x060038A3 RID: 14499 RVA: 0x000DC355 File Offset: 0x000DA555
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieutrathuocthua.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocthua.Columns.NgaySua, value);
			}
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x000DC36C File Offset: 0x000DA56C
		public static void Insert(string varMaPhieu, DateTime varNgayLapphieu, short varNguoiLapphieu, DateTime? varNgayTra, short? varNguoiTra, short? varNguoiNhan, short varIdKhoatra, short varIdKhonhan, string varKieuThuocVt, byte varTrangThai, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			TPhieutrathuocthua tphieutrathuocthua = new TPhieutrathuocthua();
			tphieutrathuocthua.MaPhieu = varMaPhieu;
			tphieutrathuocthua.NgayLapphieu = varNgayLapphieu;
			tphieutrathuocthua.NguoiLapphieu = varNguoiLapphieu;
			tphieutrathuocthua.NgayTra = varNgayTra;
			tphieutrathuocthua.NguoiTra = varNguoiTra;
			tphieutrathuocthua.NguoiNhan = varNguoiNhan;
			tphieutrathuocthua.IdKhoatra = varIdKhoatra;
			tphieutrathuocthua.IdKhonhan = varIdKhonhan;
			tphieutrathuocthua.KieuThuocVt = varKieuThuocVt;
			tphieutrathuocthua.TrangThai = varTrangThai;
			tphieutrathuocthua.NguoiTao = varNguoiTao;
			tphieutrathuocthua.NgayTao = varNgayTao;
			tphieutrathuocthua.NguoiSua = varNguoiSua;
			tphieutrathuocthua.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				tphieutrathuocthua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieutrathuocthua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x000DC43C File Offset: 0x000DA63C
		public static void Update(long varId, string varMaPhieu, DateTime varNgayLapphieu, short varNguoiLapphieu, DateTime? varNgayTra, short? varNguoiTra, short? varNguoiNhan, short varIdKhoatra, short varIdKhonhan, string varKieuThuocVt, byte varTrangThai, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			TPhieutrathuocthua tphieutrathuocthua = new TPhieutrathuocthua();
			tphieutrathuocthua.Id = varId;
			tphieutrathuocthua.MaPhieu = varMaPhieu;
			tphieutrathuocthua.NgayLapphieu = varNgayLapphieu;
			tphieutrathuocthua.NguoiLapphieu = varNguoiLapphieu;
			tphieutrathuocthua.NgayTra = varNgayTra;
			tphieutrathuocthua.NguoiTra = varNguoiTra;
			tphieutrathuocthua.NguoiNhan = varNguoiNhan;
			tphieutrathuocthua.IdKhoatra = varIdKhoatra;
			tphieutrathuocthua.IdKhonhan = varIdKhonhan;
			tphieutrathuocthua.KieuThuocVt = varKieuThuocVt;
			tphieutrathuocthua.TrangThai = varTrangThai;
			tphieutrathuocthua.NguoiTao = varNguoiTao;
			tphieutrathuocthua.NgayTao = varNgayTao;
			tphieutrathuocthua.NguoiSua = varNguoiSua;
			tphieutrathuocthua.NgaySua = varNgaySua;
			tphieutrathuocthua.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieutrathuocthua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieutrathuocthua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x060038A6 RID: 14502 RVA: 0x000DC51C File Offset: 0x000DA71C
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[0];
			}
		}

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x060038A7 RID: 14503 RVA: 0x000DC540 File Offset: 0x000DA740
		public static TableSchema.TableColumn MaPhieuColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[1];
			}
		}

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x060038A8 RID: 14504 RVA: 0x000DC564 File Offset: 0x000DA764
		public static TableSchema.TableColumn NgayLapphieuColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[2];
			}
		}

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x060038A9 RID: 14505 RVA: 0x000DC588 File Offset: 0x000DA788
		public static TableSchema.TableColumn NguoiLapphieuColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[3];
			}
		}

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x060038AA RID: 14506 RVA: 0x000DC5AC File Offset: 0x000DA7AC
		public static TableSchema.TableColumn NgayTraColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[4];
			}
		}

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x060038AB RID: 14507 RVA: 0x000DC5D0 File Offset: 0x000DA7D0
		public static TableSchema.TableColumn NguoiTraColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[5];
			}
		}

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x060038AC RID: 14508 RVA: 0x000DC5F4 File Offset: 0x000DA7F4
		public static TableSchema.TableColumn NguoiNhanColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[6];
			}
		}

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x060038AD RID: 14509 RVA: 0x000DC618 File Offset: 0x000DA818
		public static TableSchema.TableColumn IdKhoatraColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[7];
			}
		}

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x060038AE RID: 14510 RVA: 0x000DC63C File Offset: 0x000DA83C
		public static TableSchema.TableColumn IdKhonhanColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[8];
			}
		}

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x060038AF RID: 14511 RVA: 0x000DC660 File Offset: 0x000DA860
		public static TableSchema.TableColumn KieuThuocVtColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[9];
			}
		}

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x060038B0 RID: 14512 RVA: 0x000DC684 File Offset: 0x000DA884
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[10];
			}
		}

		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x060038B1 RID: 14513 RVA: 0x000DC6A8 File Offset: 0x000DA8A8
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[11];
			}
		}

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x060038B2 RID: 14514 RVA: 0x000DC6CC File Offset: 0x000DA8CC
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[12];
			}
		}

		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x060038B3 RID: 14515 RVA: 0x000DC6F0 File Offset: 0x000DA8F0
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[13];
			}
		}

		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x060038B4 RID: 14516 RVA: 0x000DC714 File Offset: 0x000DA914
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[14];
			}
		}

		// Token: 0x060038B5 RID: 14517 RVA: 0x000DC738 File Offset: 0x000DA938
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x000DC750 File Offset: 0x000DA950
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x000DC768 File Offset: 0x000DA968
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x000DC770 File Offset: 0x000DA970
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x000DC779 File Offset: 0x000DA979
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x000DC782 File Offset: 0x000DA982
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x000DC78C File Offset: 0x000DA98C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x000DC7A4 File Offset: 0x000DA9A4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x000DC7BC File Offset: 0x000DA9BC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x000DC7D4 File Offset: 0x000DA9D4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x000DC7EC File Offset: 0x000DA9EC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x000DC804 File Offset: 0x000DAA04
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060038C1 RID: 14529 RVA: 0x000DC81B File Offset: 0x000DAA1B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x000DC823 File Offset: 0x000DAA23
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x000DC82B File Offset: 0x000DAA2B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x000DC834 File Offset: 0x000DAA34
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x000DC84C File Offset: 0x000DAA4C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x000DC864 File Offset: 0x000DAA64
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060038C7 RID: 14535 RVA: 0x000DC87C File Offset: 0x000DAA7C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x000DC893 File Offset: 0x000DAA93
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x000DC8A0 File Offset: 0x000DAAA0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060038CA RID: 14538 RVA: 0x000DC8B8 File Offset: 0x000DAAB8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x000DC8D0 File Offset: 0x000DAAD0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x000DC8E8 File Offset: 0x000DAAE8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060038CD RID: 14541 RVA: 0x000DC900 File Offset: 0x000DAB00
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060038CE RID: 14542 RVA: 0x000DC918 File Offset: 0x000DAB18
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060038CF RID: 14543 RVA: 0x000DC924 File Offset: 0x000DAB24
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x000DC93B File Offset: 0x000DAB3B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x000DC944 File Offset: 0x000DAB44
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x000DC950 File Offset: 0x000DAB50
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x000DC967 File Offset: 0x000DAB67
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x000DC96F File Offset: 0x000DAB6F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x000DC977 File Offset: 0x000DAB77
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x000DC980 File Offset: 0x000DAB80
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x000DC997 File Offset: 0x000DAB97
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060038D8 RID: 14552 RVA: 0x000DC9A0 File Offset: 0x000DABA0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060038D9 RID: 14553 RVA: 0x000DC9B7 File Offset: 0x000DABB7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x000DC9C0 File Offset: 0x000DABC0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060038DB RID: 14555 RVA: 0x000DC9D8 File Offset: 0x000DABD8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x000DC9F0 File Offset: 0x000DABF0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001E1 RID: 481
		public struct Columns
		{
			// Token: 0x040009FF RID: 2559
			public static string Id = "Id";

			// Token: 0x04000A00 RID: 2560
			public static string MaPhieu = "ma_phieu";

			// Token: 0x04000A01 RID: 2561
			public static string NgayLapphieu = "ngay_lapphieu";

			// Token: 0x04000A02 RID: 2562
			public static string NguoiLapphieu = "nguoi_lapphieu";

			// Token: 0x04000A03 RID: 2563
			public static string NgayTra = "ngay_tra";

			// Token: 0x04000A04 RID: 2564
			public static string NguoiTra = "nguoi_tra";

			// Token: 0x04000A05 RID: 2565
			public static string NguoiNhan = "nguoi_nhan";

			// Token: 0x04000A06 RID: 2566
			public static string IdKhoatra = "id_khoatra";

			// Token: 0x04000A07 RID: 2567
			public static string IdKhonhan = "id_khonhan";

			// Token: 0x04000A08 RID: 2568
			public static string KieuThuocVt = "kieu_thuoc_vt";

			// Token: 0x04000A09 RID: 2569
			public static string TrangThai = "trang_thai";

			// Token: 0x04000A0A RID: 2570
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000A0B RID: 2571
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000A0C RID: 2572
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000A0D RID: 2573
			public static string NgaySua = "ngay_sua";
		}
	}
}
