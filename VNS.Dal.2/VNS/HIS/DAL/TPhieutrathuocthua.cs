using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000274 RID: 628
	[Serializable]
	public class TPhieutrathuocthua : ActiveRecord<TPhieutrathuocthua>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004D92 RID: 19858 RVA: 0x00135EEC File Offset: 0x001340EC
		public TPhieutrathuocthua()
		{
			TPhieutrathuocthua.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004D93 RID: 19859 RVA: 0x00135F0B File Offset: 0x0013410B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004D94 RID: 19860 RVA: 0x00135F18 File Offset: 0x00134118
		public TPhieutrathuocthua(bool useDatabaseDefaults)
		{
			TPhieutrathuocthua.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004D95 RID: 19861 RVA: 0x00135F4A File Offset: 0x0013414A
		public TPhieutrathuocthua(object keyID)
		{
			TPhieutrathuocthua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004D96 RID: 19862 RVA: 0x00135F6A File Offset: 0x0013416A
		public TPhieutrathuocthua(string columnName, object columnValue)
		{
			TPhieutrathuocthua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004D97 RID: 19863 RVA: 0x00135F8B File Offset: 0x0013418B
		protected static void SetSQLProps()
		{
			TPhieutrathuocthua.GetTableSchema();
		}

		// Token: 0x06004D98 RID: 19864 RVA: 0x00135F94 File Offset: 0x00134194
		public static Query CreateQuery()
		{
			return new Query(TPhieutrathuocthua.Schema);
		}

		// Token: 0x17001A4C RID: 6732
		// (get) Token: 0x06004D99 RID: 19865 RVA: 0x00135FB0 File Offset: 0x001341B0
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

		// Token: 0x06004D9A RID: 19866 RVA: 0x00135FDC File Offset: 0x001341DC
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

		// Token: 0x17001A4D RID: 6733
		// (get) Token: 0x06004D9B RID: 19867 RVA: 0x00136778 File Offset: 0x00134978
		// (set) Token: 0x06004D9C RID: 19868 RVA: 0x00136795 File Offset: 0x00134995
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

		// Token: 0x17001A4E RID: 6734
		// (get) Token: 0x06004D9D RID: 19869 RVA: 0x001367AC File Offset: 0x001349AC
		// (set) Token: 0x06004D9E RID: 19870 RVA: 0x001367C9 File Offset: 0x001349C9
		[Bindable(true)]
		[XmlAttribute("MaPhieu")]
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

		// Token: 0x17001A4F RID: 6735
		// (get) Token: 0x06004D9F RID: 19871 RVA: 0x001367DC File Offset: 0x001349DC
		// (set) Token: 0x06004DA0 RID: 19872 RVA: 0x001367F9 File Offset: 0x001349F9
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

		// Token: 0x17001A50 RID: 6736
		// (get) Token: 0x06004DA1 RID: 19873 RVA: 0x00136810 File Offset: 0x00134A10
		// (set) Token: 0x06004DA2 RID: 19874 RVA: 0x0013682D File Offset: 0x00134A2D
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

		// Token: 0x17001A51 RID: 6737
		// (get) Token: 0x06004DA3 RID: 19875 RVA: 0x00136844 File Offset: 0x00134A44
		// (set) Token: 0x06004DA4 RID: 19876 RVA: 0x00136861 File Offset: 0x00134A61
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

		// Token: 0x17001A52 RID: 6738
		// (get) Token: 0x06004DA5 RID: 19877 RVA: 0x00136878 File Offset: 0x00134A78
		// (set) Token: 0x06004DA6 RID: 19878 RVA: 0x00136895 File Offset: 0x00134A95
		[XmlAttribute("NguoiTra")]
		[Bindable(true)]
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

		// Token: 0x17001A53 RID: 6739
		// (get) Token: 0x06004DA7 RID: 19879 RVA: 0x001368AC File Offset: 0x00134AAC
		// (set) Token: 0x06004DA8 RID: 19880 RVA: 0x001368C9 File Offset: 0x00134AC9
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

		// Token: 0x17001A54 RID: 6740
		// (get) Token: 0x06004DA9 RID: 19881 RVA: 0x001368E0 File Offset: 0x00134AE0
		// (set) Token: 0x06004DAA RID: 19882 RVA: 0x001368FD File Offset: 0x00134AFD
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

		// Token: 0x17001A55 RID: 6741
		// (get) Token: 0x06004DAB RID: 19883 RVA: 0x00136914 File Offset: 0x00134B14
		// (set) Token: 0x06004DAC RID: 19884 RVA: 0x00136931 File Offset: 0x00134B31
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

		// Token: 0x17001A56 RID: 6742
		// (get) Token: 0x06004DAD RID: 19885 RVA: 0x00136948 File Offset: 0x00134B48
		// (set) Token: 0x06004DAE RID: 19886 RVA: 0x00136965 File Offset: 0x00134B65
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

		// Token: 0x17001A57 RID: 6743
		// (get) Token: 0x06004DAF RID: 19887 RVA: 0x00136978 File Offset: 0x00134B78
		// (set) Token: 0x06004DB0 RID: 19888 RVA: 0x00136995 File Offset: 0x00134B95
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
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

		// Token: 0x17001A58 RID: 6744
		// (get) Token: 0x06004DB1 RID: 19889 RVA: 0x001369AC File Offset: 0x00134BAC
		// (set) Token: 0x06004DB2 RID: 19890 RVA: 0x001369C9 File Offset: 0x00134BC9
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

		// Token: 0x17001A59 RID: 6745
		// (get) Token: 0x06004DB3 RID: 19891 RVA: 0x001369DC File Offset: 0x00134BDC
		// (set) Token: 0x06004DB4 RID: 19892 RVA: 0x001369F9 File Offset: 0x00134BF9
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

		// Token: 0x17001A5A RID: 6746
		// (get) Token: 0x06004DB5 RID: 19893 RVA: 0x00136A10 File Offset: 0x00134C10
		// (set) Token: 0x06004DB6 RID: 19894 RVA: 0x00136A2D File Offset: 0x00134C2D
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

		// Token: 0x17001A5B RID: 6747
		// (get) Token: 0x06004DB7 RID: 19895 RVA: 0x00136A40 File Offset: 0x00134C40
		// (set) Token: 0x06004DB8 RID: 19896 RVA: 0x00136A5D File Offset: 0x00134C5D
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

		// Token: 0x06004DB9 RID: 19897 RVA: 0x00136A74 File Offset: 0x00134C74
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

		// Token: 0x06004DBA RID: 19898 RVA: 0x00136B44 File Offset: 0x00134D44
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

		// Token: 0x17001A5C RID: 6748
		// (get) Token: 0x06004DBB RID: 19899 RVA: 0x00136C24 File Offset: 0x00134E24
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[0];
			}
		}

		// Token: 0x17001A5D RID: 6749
		// (get) Token: 0x06004DBC RID: 19900 RVA: 0x00136C48 File Offset: 0x00134E48
		public static TableSchema.TableColumn MaPhieuColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[1];
			}
		}

		// Token: 0x17001A5E RID: 6750
		// (get) Token: 0x06004DBD RID: 19901 RVA: 0x00136C6C File Offset: 0x00134E6C
		public static TableSchema.TableColumn NgayLapphieuColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[2];
			}
		}

		// Token: 0x17001A5F RID: 6751
		// (get) Token: 0x06004DBE RID: 19902 RVA: 0x00136C90 File Offset: 0x00134E90
		public static TableSchema.TableColumn NguoiLapphieuColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[3];
			}
		}

		// Token: 0x17001A60 RID: 6752
		// (get) Token: 0x06004DBF RID: 19903 RVA: 0x00136CB4 File Offset: 0x00134EB4
		public static TableSchema.TableColumn NgayTraColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[4];
			}
		}

		// Token: 0x17001A61 RID: 6753
		// (get) Token: 0x06004DC0 RID: 19904 RVA: 0x00136CD8 File Offset: 0x00134ED8
		public static TableSchema.TableColumn NguoiTraColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[5];
			}
		}

		// Token: 0x17001A62 RID: 6754
		// (get) Token: 0x06004DC1 RID: 19905 RVA: 0x00136CFC File Offset: 0x00134EFC
		public static TableSchema.TableColumn NguoiNhanColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[6];
			}
		}

		// Token: 0x17001A63 RID: 6755
		// (get) Token: 0x06004DC2 RID: 19906 RVA: 0x00136D20 File Offset: 0x00134F20
		public static TableSchema.TableColumn IdKhoatraColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[7];
			}
		}

		// Token: 0x17001A64 RID: 6756
		// (get) Token: 0x06004DC3 RID: 19907 RVA: 0x00136D44 File Offset: 0x00134F44
		public static TableSchema.TableColumn IdKhonhanColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[8];
			}
		}

		// Token: 0x17001A65 RID: 6757
		// (get) Token: 0x06004DC4 RID: 19908 RVA: 0x00136D68 File Offset: 0x00134F68
		public static TableSchema.TableColumn KieuThuocVtColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[9];
			}
		}

		// Token: 0x17001A66 RID: 6758
		// (get) Token: 0x06004DC5 RID: 19909 RVA: 0x00136D8C File Offset: 0x00134F8C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[10];
			}
		}

		// Token: 0x17001A67 RID: 6759
		// (get) Token: 0x06004DC6 RID: 19910 RVA: 0x00136DB0 File Offset: 0x00134FB0
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[11];
			}
		}

		// Token: 0x17001A68 RID: 6760
		// (get) Token: 0x06004DC7 RID: 19911 RVA: 0x00136DD4 File Offset: 0x00134FD4
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[12];
			}
		}

		// Token: 0x17001A69 RID: 6761
		// (get) Token: 0x06004DC8 RID: 19912 RVA: 0x00136DF8 File Offset: 0x00134FF8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[13];
			}
		}

		// Token: 0x17001A6A RID: 6762
		// (get) Token: 0x06004DC9 RID: 19913 RVA: 0x00136E1C File Offset: 0x0013501C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TPhieutrathuocthua.Schema.Columns[14];
			}
		}

		// Token: 0x06004DCA RID: 19914 RVA: 0x00136E40 File Offset: 0x00135040
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004DCB RID: 19915 RVA: 0x00136E58 File Offset: 0x00135058
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004DCC RID: 19916 RVA: 0x00136E70 File Offset: 0x00135070
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004DCD RID: 19917 RVA: 0x00136E78 File Offset: 0x00135078
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004DCE RID: 19918 RVA: 0x00136E81 File Offset: 0x00135081
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004DCF RID: 19919 RVA: 0x00136E8A File Offset: 0x0013508A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004DD0 RID: 19920 RVA: 0x00136E94 File Offset: 0x00135094
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004DD1 RID: 19921 RVA: 0x00136EAC File Offset: 0x001350AC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x00136EC4 File Offset: 0x001350C4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004DD3 RID: 19923 RVA: 0x00136EDC File Offset: 0x001350DC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004DD4 RID: 19924 RVA: 0x00136EF4 File Offset: 0x001350F4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004DD5 RID: 19925 RVA: 0x00136F0C File Offset: 0x0013510C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004DD6 RID: 19926 RVA: 0x00136F23 File Offset: 0x00135123
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004DD7 RID: 19927 RVA: 0x00136F2B File Offset: 0x0013512B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004DD8 RID: 19928 RVA: 0x00136F33 File Offset: 0x00135133
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004DD9 RID: 19929 RVA: 0x00136F3C File Offset: 0x0013513C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004DDA RID: 19930 RVA: 0x00136F54 File Offset: 0x00135154
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004DDB RID: 19931 RVA: 0x00136F6C File Offset: 0x0013516C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004DDC RID: 19932 RVA: 0x00136F84 File Offset: 0x00135184
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004DDD RID: 19933 RVA: 0x00136F9B File Offset: 0x0013519B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004DDE RID: 19934 RVA: 0x00136FA8 File Offset: 0x001351A8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004DDF RID: 19935 RVA: 0x00136FC0 File Offset: 0x001351C0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004DE0 RID: 19936 RVA: 0x00136FD8 File Offset: 0x001351D8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004DE1 RID: 19937 RVA: 0x00136FF0 File Offset: 0x001351F0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004DE2 RID: 19938 RVA: 0x00137008 File Offset: 0x00135208
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004DE3 RID: 19939 RVA: 0x00137020 File Offset: 0x00135220
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004DE4 RID: 19940 RVA: 0x0013702C File Offset: 0x0013522C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004DE5 RID: 19941 RVA: 0x00137043 File Offset: 0x00135243
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004DE6 RID: 19942 RVA: 0x0013704C File Offset: 0x0013524C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004DE7 RID: 19943 RVA: 0x00137058 File Offset: 0x00135258
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004DE8 RID: 19944 RVA: 0x0013706F File Offset: 0x0013526F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004DE9 RID: 19945 RVA: 0x00137077 File Offset: 0x00135277
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004DEA RID: 19946 RVA: 0x0013707F File Offset: 0x0013527F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004DEB RID: 19947 RVA: 0x00137088 File Offset: 0x00135288
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004DEC RID: 19948 RVA: 0x0013709F File Offset: 0x0013529F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004DED RID: 19949 RVA: 0x001370A8 File Offset: 0x001352A8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004DEE RID: 19950 RVA: 0x001370BF File Offset: 0x001352BF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004DEF RID: 19951 RVA: 0x001370C8 File Offset: 0x001352C8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004DF0 RID: 19952 RVA: 0x001370E0 File Offset: 0x001352E0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004DF1 RID: 19953 RVA: 0x001370F8 File Offset: 0x001352F8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000275 RID: 629
		public struct Columns
		{
			// Token: 0x04000E3D RID: 3645
			public static string Id = "Id";

			// Token: 0x04000E3E RID: 3646
			public static string MaPhieu = "ma_phieu";

			// Token: 0x04000E3F RID: 3647
			public static string NgayLapphieu = "ngay_lapphieu";

			// Token: 0x04000E40 RID: 3648
			public static string NguoiLapphieu = "nguoi_lapphieu";

			// Token: 0x04000E41 RID: 3649
			public static string NgayTra = "ngay_tra";

			// Token: 0x04000E42 RID: 3650
			public static string NguoiTra = "nguoi_tra";

			// Token: 0x04000E43 RID: 3651
			public static string NguoiNhan = "nguoi_nhan";

			// Token: 0x04000E44 RID: 3652
			public static string IdKhoatra = "id_khoatra";

			// Token: 0x04000E45 RID: 3653
			public static string IdKhonhan = "id_khonhan";

			// Token: 0x04000E46 RID: 3654
			public static string KieuThuocVt = "kieu_thuoc_vt";

			// Token: 0x04000E47 RID: 3655
			public static string TrangThai = "trang_thai";

			// Token: 0x04000E48 RID: 3656
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000E49 RID: 3657
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000E4A RID: 3658
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000E4B RID: 3659
			public static string NgaySua = "ngay_sua";
		}
	}
}
