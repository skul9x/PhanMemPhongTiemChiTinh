using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200025C RID: 604
	[Serializable]
	public class TPhieuCapphatChitiet : ActiveRecord<TPhieuCapphatChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004A4D RID: 19021 RVA: 0x001298D4 File Offset: 0x00127AD4
		public TPhieuCapphatChitiet()
		{
			TPhieuCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004A4E RID: 19022 RVA: 0x001298F3 File Offset: 0x00127AF3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004A4F RID: 19023 RVA: 0x00129900 File Offset: 0x00127B00
		public TPhieuCapphatChitiet(bool useDatabaseDefaults)
		{
			TPhieuCapphatChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004A50 RID: 19024 RVA: 0x00129932 File Offset: 0x00127B32
		public TPhieuCapphatChitiet(object keyID)
		{
			TPhieuCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004A51 RID: 19025 RVA: 0x00129952 File Offset: 0x00127B52
		public TPhieuCapphatChitiet(string columnName, object columnValue)
		{
			TPhieuCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004A52 RID: 19026 RVA: 0x00129973 File Offset: 0x00127B73
		protected static void SetSQLProps()
		{
			TPhieuCapphatChitiet.GetTableSchema();
		}

		// Token: 0x06004A53 RID: 19027 RVA: 0x0012997C File Offset: 0x00127B7C
		public static Query CreateQuery()
		{
			return new Query(TPhieuCapphatChitiet.Schema);
		}

		// Token: 0x1700190E RID: 6414
		// (get) Token: 0x06004A54 RID: 19028 RVA: 0x00129998 File Offset: 0x00127B98
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieuCapphatChitiet>.BaseSchema == null)
				{
					TPhieuCapphatChitiet.SetSQLProps();
				}
				return RecordBase<TPhieuCapphatChitiet>.BaseSchema;
			}
		}

		// Token: 0x06004A55 RID: 19029 RVA: 0x001299C4 File Offset: 0x00127BC4
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieuCapphatChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieu_capphat_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitiet";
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
				tableColumn2.ColumnName = "id_capphat";
				tableColumn2.DataType = DbType.Int32;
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
				tableColumn3.ColumnName = "id_donthuoc";
				tableColumn3.DataType = DbType.Int32;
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
				tableColumn4.ColumnName = "id_chitietdonthuoc";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "ngay_kedon";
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
				tableColumn6.ColumnName = "id_benhnhan";
				tableColumn6.DataType = DbType.Int64;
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
				tableColumn7.ColumnName = "ma_luotkham";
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
				tableColumn8.ColumnName = "da_linh";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((0))";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "so_luong";
				tableColumn9.DataType = DbType.Decimal;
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
				tableColumn10.ColumnName = "thuc_linh";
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
				tableColumn11.ColumnName = "so_luongtralai";
				tableColumn11.DataType = DbType.Decimal;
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
				tableColumn12.ColumnName = "id_thuoc";
				tableColumn12.DataType = DbType.Int32;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = false;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "id_kho";
				tableColumn13.DataType = DbType.Int32;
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
				tableColumn14.ColumnName = "id_thuockho";
				tableColumn14.DataType = DbType.Int64;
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
				tableColumn15.ColumnName = "id_phieuxuatthuoc_benhnhan";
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
				tableColumn16.ColumnName = "nguoi_sua";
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
				tableColumn17.ColumnName = "ngay_sua";
				tableColumn17.DataType = DbType.DateTime;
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
				tableColumn18.ColumnName = "id_phieutralai";
				tableColumn18.DataType = DbType.Int64;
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
				tableColumn19.ColumnName = "trangthai_tralai";
				tableColumn19.DataType = DbType.Byte;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				RecordBase<TPhieuCapphatChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieu_capphat_chitiet", table);
			}
		}

		// Token: 0x1700190F RID: 6415
		// (get) Token: 0x06004A56 RID: 19030 RVA: 0x0012A354 File Offset: 0x00128554
		// (set) Token: 0x06004A57 RID: 19031 RVA: 0x0012A371 File Offset: 0x00128571
		[XmlAttribute("IdChitiet")]
		[Bindable(true)]
		public long IdChitiet
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuCapphatChitiet.Columns.IdChitiet);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdChitiet, value);
			}
		}

		// Token: 0x17001910 RID: 6416
		// (get) Token: 0x06004A58 RID: 19032 RVA: 0x0012A388 File Offset: 0x00128588
		// (set) Token: 0x06004A59 RID: 19033 RVA: 0x0012A3A5 File Offset: 0x001285A5
		[Bindable(true)]
		[XmlAttribute("IdCapphat")]
		public int IdCapphat
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatChitiet.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdCapphat, value);
			}
		}

		// Token: 0x17001911 RID: 6417
		// (get) Token: 0x06004A5A RID: 19034 RVA: 0x0012A3BC File Offset: 0x001285BC
		// (set) Token: 0x06004A5B RID: 19035 RVA: 0x0012A3D9 File Offset: 0x001285D9
		[XmlAttribute("IdDonthuoc")]
		[Bindable(true)]
		public int IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatChitiet.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x17001912 RID: 6418
		// (get) Token: 0x06004A5C RID: 19036 RVA: 0x0012A3F0 File Offset: 0x001285F0
		// (set) Token: 0x06004A5D RID: 19037 RVA: 0x0012A40D File Offset: 0x0012860D
		[Bindable(true)]
		[XmlAttribute("IdChitietdonthuoc")]
		public int IdChitietdonthuoc
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatChitiet.Columns.IdChitietdonthuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdChitietdonthuoc, value);
			}
		}

		// Token: 0x17001913 RID: 6419
		// (get) Token: 0x06004A5E RID: 19038 RVA: 0x0012A424 File Offset: 0x00128624
		// (set) Token: 0x06004A5F RID: 19039 RVA: 0x0012A441 File Offset: 0x00128641
		[Bindable(true)]
		[XmlAttribute("NgayKedon")]
		public DateTime? NgayKedon
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatChitiet.Columns.NgayKedon);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.NgayKedon, value);
			}
		}

		// Token: 0x17001914 RID: 6420
		// (get) Token: 0x06004A60 RID: 19040 RVA: 0x0012A458 File Offset: 0x00128658
		// (set) Token: 0x06004A61 RID: 19041 RVA: 0x0012A475 File Offset: 0x00128675
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuCapphatChitiet.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17001915 RID: 6421
		// (get) Token: 0x06004A62 RID: 19042 RVA: 0x0012A48C File Offset: 0x0012868C
		// (set) Token: 0x06004A63 RID: 19043 RVA: 0x0012A4A9 File Offset: 0x001286A9
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatChitiet.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17001916 RID: 6422
		// (get) Token: 0x06004A64 RID: 19044 RVA: 0x0012A4BC File Offset: 0x001286BC
		// (set) Token: 0x06004A65 RID: 19045 RVA: 0x0012A4D9 File Offset: 0x001286D9
		[Bindable(true)]
		[XmlAttribute("DaLinh")]
		public short? DaLinh
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuCapphatChitiet.Columns.DaLinh);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.DaLinh, value);
			}
		}

		// Token: 0x17001917 RID: 6423
		// (get) Token: 0x06004A66 RID: 19046 RVA: 0x0012A4F0 File Offset: 0x001286F0
		// (set) Token: 0x06004A67 RID: 19047 RVA: 0x0012A50D File Offset: 0x0012870D
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public decimal SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieuCapphatChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x17001918 RID: 6424
		// (get) Token: 0x06004A68 RID: 19048 RVA: 0x0012A524 File Offset: 0x00128724
		// (set) Token: 0x06004A69 RID: 19049 RVA: 0x0012A541 File Offset: 0x00128741
		[XmlAttribute("ThucLinh")]
		[Bindable(true)]
		public decimal? ThucLinh
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuCapphatChitiet.Columns.ThucLinh);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.ThucLinh, value);
			}
		}

		// Token: 0x17001919 RID: 6425
		// (get) Token: 0x06004A6A RID: 19050 RVA: 0x0012A558 File Offset: 0x00128758
		// (set) Token: 0x06004A6B RID: 19051 RVA: 0x0012A575 File Offset: 0x00128775
		[Bindable(true)]
		[XmlAttribute("SoLuongtralai")]
		public decimal? SoLuongtralai
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuCapphatChitiet.Columns.SoLuongtralai);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.SoLuongtralai, value);
			}
		}

		// Token: 0x1700191A RID: 6426
		// (get) Token: 0x06004A6C RID: 19052 RVA: 0x0012A58C File Offset: 0x0012878C
		// (set) Token: 0x06004A6D RID: 19053 RVA: 0x0012A5A9 File Offset: 0x001287A9
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x1700191B RID: 6427
		// (get) Token: 0x06004A6E RID: 19054 RVA: 0x0012A5C0 File Offset: 0x001287C0
		// (set) Token: 0x06004A6F RID: 19055 RVA: 0x0012A5DD File Offset: 0x001287DD
		[Bindable(true)]
		[XmlAttribute("IdKho")]
		public int IdKho
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatChitiet.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdKho, value);
			}
		}

		// Token: 0x1700191C RID: 6428
		// (get) Token: 0x06004A70 RID: 19056 RVA: 0x0012A5F4 File Offset: 0x001287F4
		// (set) Token: 0x06004A71 RID: 19057 RVA: 0x0012A611 File Offset: 0x00128811
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
		public long? IdThuockho
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuCapphatChitiet.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdThuockho, value);
			}
		}

		// Token: 0x1700191D RID: 6429
		// (get) Token: 0x06004A72 RID: 19058 RVA: 0x0012A628 File Offset: 0x00128828
		// (set) Token: 0x06004A73 RID: 19059 RVA: 0x0012A645 File Offset: 0x00128845
		[Bindable(true)]
		[XmlAttribute("IdPhieuxuatthuocBenhnhan")]
		public long? IdPhieuxuatthuocBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuCapphatChitiet.Columns.IdPhieuxuatthuocBenhnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdPhieuxuatthuocBenhnhan, value);
			}
		}

		// Token: 0x1700191E RID: 6430
		// (get) Token: 0x06004A74 RID: 19060 RVA: 0x0012A65C File Offset: 0x0012885C
		// (set) Token: 0x06004A75 RID: 19061 RVA: 0x0012A679 File Offset: 0x00128879
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatChitiet.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.NguoiSua, value);
			}
		}

		// Token: 0x1700191F RID: 6431
		// (get) Token: 0x06004A76 RID: 19062 RVA: 0x0012A68C File Offset: 0x0012888C
		// (set) Token: 0x06004A77 RID: 19063 RVA: 0x0012A6A9 File Offset: 0x001288A9
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatChitiet.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001920 RID: 6432
		// (get) Token: 0x06004A78 RID: 19064 RVA: 0x0012A6C0 File Offset: 0x001288C0
		// (set) Token: 0x06004A79 RID: 19065 RVA: 0x0012A6DD File Offset: 0x001288DD
		[XmlAttribute("IdPhieutralai")]
		[Bindable(true)]
		public long? IdPhieutralai
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuCapphatChitiet.Columns.IdPhieutralai);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdPhieutralai, value);
			}
		}

		// Token: 0x17001921 RID: 6433
		// (get) Token: 0x06004A7A RID: 19066 RVA: 0x0012A6F4 File Offset: 0x001288F4
		// (set) Token: 0x06004A7B RID: 19067 RVA: 0x0012A711 File Offset: 0x00128911
		[XmlAttribute("TrangthaiTralai")]
		[Bindable(true)]
		public byte? TrangthaiTralai
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuCapphatChitiet.Columns.TrangthaiTralai);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.TrangthaiTralai, value);
			}
		}

		// Token: 0x06004A7C RID: 19068 RVA: 0x0012A728 File Offset: 0x00128928
		public static void Insert(int varIdCapphat, int varIdDonthuoc, int varIdChitietdonthuoc, DateTime? varNgayKedon, long? varIdBenhnhan, string varMaLuotkham, short? varDaLinh, decimal varSoLuong, decimal? varThucLinh, decimal? varSoLuongtralai, int varIdThuoc, int varIdKho, long? varIdThuockho, long? varIdPhieuxuatthuocBenhnhan, string varNguoiSua, DateTime? varNgaySua, long? varIdPhieutralai, byte? varTrangthaiTralai)
		{
			TPhieuCapphatChitiet tphieuCapphatChitiet = new TPhieuCapphatChitiet();
			tphieuCapphatChitiet.IdCapphat = varIdCapphat;
			tphieuCapphatChitiet.IdDonthuoc = varIdDonthuoc;
			tphieuCapphatChitiet.IdChitietdonthuoc = varIdChitietdonthuoc;
			tphieuCapphatChitiet.NgayKedon = varNgayKedon;
			tphieuCapphatChitiet.IdBenhnhan = varIdBenhnhan;
			tphieuCapphatChitiet.MaLuotkham = varMaLuotkham;
			tphieuCapphatChitiet.DaLinh = varDaLinh;
			tphieuCapphatChitiet.SoLuong = varSoLuong;
			tphieuCapphatChitiet.ThucLinh = varThucLinh;
			tphieuCapphatChitiet.SoLuongtralai = varSoLuongtralai;
			tphieuCapphatChitiet.IdThuoc = varIdThuoc;
			tphieuCapphatChitiet.IdKho = varIdKho;
			tphieuCapphatChitiet.IdThuockho = varIdThuockho;
			tphieuCapphatChitiet.IdPhieuxuatthuocBenhnhan = varIdPhieuxuatthuocBenhnhan;
			tphieuCapphatChitiet.NguoiSua = varNguoiSua;
			tphieuCapphatChitiet.NgaySua = varNgaySua;
			tphieuCapphatChitiet.IdPhieutralai = varIdPhieutralai;
			tphieuCapphatChitiet.TrangthaiTralai = varTrangthaiTralai;
			if (HttpContext.Current != null)
			{
				tphieuCapphatChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuCapphatChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004A7D RID: 19069 RVA: 0x0012A81C File Offset: 0x00128A1C
		public static void Update(long varIdChitiet, int varIdCapphat, int varIdDonthuoc, int varIdChitietdonthuoc, DateTime? varNgayKedon, long? varIdBenhnhan, string varMaLuotkham, short? varDaLinh, decimal varSoLuong, decimal? varThucLinh, decimal? varSoLuongtralai, int varIdThuoc, int varIdKho, long? varIdThuockho, long? varIdPhieuxuatthuocBenhnhan, string varNguoiSua, DateTime? varNgaySua, long? varIdPhieutralai, byte? varTrangthaiTralai)
		{
			TPhieuCapphatChitiet tphieuCapphatChitiet = new TPhieuCapphatChitiet();
			tphieuCapphatChitiet.IdChitiet = varIdChitiet;
			tphieuCapphatChitiet.IdCapphat = varIdCapphat;
			tphieuCapphatChitiet.IdDonthuoc = varIdDonthuoc;
			tphieuCapphatChitiet.IdChitietdonthuoc = varIdChitietdonthuoc;
			tphieuCapphatChitiet.NgayKedon = varNgayKedon;
			tphieuCapphatChitiet.IdBenhnhan = varIdBenhnhan;
			tphieuCapphatChitiet.MaLuotkham = varMaLuotkham;
			tphieuCapphatChitiet.DaLinh = varDaLinh;
			tphieuCapphatChitiet.SoLuong = varSoLuong;
			tphieuCapphatChitiet.ThucLinh = varThucLinh;
			tphieuCapphatChitiet.SoLuongtralai = varSoLuongtralai;
			tphieuCapphatChitiet.IdThuoc = varIdThuoc;
			tphieuCapphatChitiet.IdKho = varIdKho;
			tphieuCapphatChitiet.IdThuockho = varIdThuockho;
			tphieuCapphatChitiet.IdPhieuxuatthuocBenhnhan = varIdPhieuxuatthuocBenhnhan;
			tphieuCapphatChitiet.NguoiSua = varNguoiSua;
			tphieuCapphatChitiet.NgaySua = varNgaySua;
			tphieuCapphatChitiet.IdPhieutralai = varIdPhieutralai;
			tphieuCapphatChitiet.TrangthaiTralai = varTrangthaiTralai;
			tphieuCapphatChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieuCapphatChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuCapphatChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001922 RID: 6434
		// (get) Token: 0x06004A7E RID: 19070 RVA: 0x0012A920 File Offset: 0x00128B20
		public static TableSchema.TableColumn IdChitietColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17001923 RID: 6435
		// (get) Token: 0x06004A7F RID: 19071 RVA: 0x0012A944 File Offset: 0x00128B44
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17001924 RID: 6436
		// (get) Token: 0x06004A80 RID: 19072 RVA: 0x0012A968 File Offset: 0x00128B68
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17001925 RID: 6437
		// (get) Token: 0x06004A81 RID: 19073 RVA: 0x0012A98C File Offset: 0x00128B8C
		public static TableSchema.TableColumn IdChitietdonthuocColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17001926 RID: 6438
		// (get) Token: 0x06004A82 RID: 19074 RVA: 0x0012A9B0 File Offset: 0x00128BB0
		public static TableSchema.TableColumn NgayKedonColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17001927 RID: 6439
		// (get) Token: 0x06004A83 RID: 19075 RVA: 0x0012A9D4 File Offset: 0x00128BD4
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17001928 RID: 6440
		// (get) Token: 0x06004A84 RID: 19076 RVA: 0x0012A9F8 File Offset: 0x00128BF8
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17001929 RID: 6441
		// (get) Token: 0x06004A85 RID: 19077 RVA: 0x0012AA1C File Offset: 0x00128C1C
		public static TableSchema.TableColumn DaLinhColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x1700192A RID: 6442
		// (get) Token: 0x06004A86 RID: 19078 RVA: 0x0012AA40 File Offset: 0x00128C40
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x1700192B RID: 6443
		// (get) Token: 0x06004A87 RID: 19079 RVA: 0x0012AA64 File Offset: 0x00128C64
		public static TableSchema.TableColumn ThucLinhColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x1700192C RID: 6444
		// (get) Token: 0x06004A88 RID: 19080 RVA: 0x0012AA88 File Offset: 0x00128C88
		public static TableSchema.TableColumn SoLuongtralaiColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x1700192D RID: 6445
		// (get) Token: 0x06004A89 RID: 19081 RVA: 0x0012AAAC File Offset: 0x00128CAC
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x1700192E RID: 6446
		// (get) Token: 0x06004A8A RID: 19082 RVA: 0x0012AAD0 File Offset: 0x00128CD0
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x1700192F RID: 6447
		// (get) Token: 0x06004A8B RID: 19083 RVA: 0x0012AAF4 File Offset: 0x00128CF4
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x17001930 RID: 6448
		// (get) Token: 0x06004A8C RID: 19084 RVA: 0x0012AB18 File Offset: 0x00128D18
		public static TableSchema.TableColumn IdPhieuxuatthuocBenhnhanColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17001931 RID: 6449
		// (get) Token: 0x06004A8D RID: 19085 RVA: 0x0012AB3C File Offset: 0x00128D3C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17001932 RID: 6450
		// (get) Token: 0x06004A8E RID: 19086 RVA: 0x0012AB60 File Offset: 0x00128D60
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x17001933 RID: 6451
		// (get) Token: 0x06004A8F RID: 19087 RVA: 0x0012AB84 File Offset: 0x00128D84
		public static TableSchema.TableColumn IdPhieutralaiColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x17001934 RID: 6452
		// (get) Token: 0x06004A90 RID: 19088 RVA: 0x0012ABA8 File Offset: 0x00128DA8
		public static TableSchema.TableColumn TrangthaiTralaiColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x06004A91 RID: 19089 RVA: 0x0012ABCC File Offset: 0x00128DCC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004A92 RID: 19090 RVA: 0x0012ABE4 File Offset: 0x00128DE4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004A93 RID: 19091 RVA: 0x0012ABFC File Offset: 0x00128DFC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004A94 RID: 19092 RVA: 0x0012AC04 File Offset: 0x00128E04
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004A95 RID: 19093 RVA: 0x0012AC0D File Offset: 0x00128E0D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004A96 RID: 19094 RVA: 0x0012AC16 File Offset: 0x00128E16
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004A97 RID: 19095 RVA: 0x0012AC20 File Offset: 0x00128E20
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004A98 RID: 19096 RVA: 0x0012AC38 File Offset: 0x00128E38
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004A99 RID: 19097 RVA: 0x0012AC50 File Offset: 0x00128E50
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004A9A RID: 19098 RVA: 0x0012AC68 File Offset: 0x00128E68
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004A9B RID: 19099 RVA: 0x0012AC80 File Offset: 0x00128E80
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004A9C RID: 19100 RVA: 0x0012AC98 File Offset: 0x00128E98
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004A9D RID: 19101 RVA: 0x0012ACAF File Offset: 0x00128EAF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004A9E RID: 19102 RVA: 0x0012ACB7 File Offset: 0x00128EB7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004A9F RID: 19103 RVA: 0x0012ACBF File Offset: 0x00128EBF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004AA0 RID: 19104 RVA: 0x0012ACC8 File Offset: 0x00128EC8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004AA1 RID: 19105 RVA: 0x0012ACE0 File Offset: 0x00128EE0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004AA2 RID: 19106 RVA: 0x0012ACF8 File Offset: 0x00128EF8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004AA3 RID: 19107 RVA: 0x0012AD10 File Offset: 0x00128F10
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004AA4 RID: 19108 RVA: 0x0012AD27 File Offset: 0x00128F27
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004AA5 RID: 19109 RVA: 0x0012AD34 File Offset: 0x00128F34
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004AA6 RID: 19110 RVA: 0x0012AD4C File Offset: 0x00128F4C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004AA7 RID: 19111 RVA: 0x0012AD64 File Offset: 0x00128F64
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004AA8 RID: 19112 RVA: 0x0012AD7C File Offset: 0x00128F7C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004AA9 RID: 19113 RVA: 0x0012AD94 File Offset: 0x00128F94
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004AAA RID: 19114 RVA: 0x0012ADAC File Offset: 0x00128FAC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004AAB RID: 19115 RVA: 0x0012ADB8 File Offset: 0x00128FB8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004AAC RID: 19116 RVA: 0x0012ADCF File Offset: 0x00128FCF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004AAD RID: 19117 RVA: 0x0012ADD8 File Offset: 0x00128FD8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004AAE RID: 19118 RVA: 0x0012ADE4 File Offset: 0x00128FE4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004AAF RID: 19119 RVA: 0x0012ADFB File Offset: 0x00128FFB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004AB0 RID: 19120 RVA: 0x0012AE03 File Offset: 0x00129003
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004AB1 RID: 19121 RVA: 0x0012AE0B File Offset: 0x0012900B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004AB2 RID: 19122 RVA: 0x0012AE14 File Offset: 0x00129014
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004AB3 RID: 19123 RVA: 0x0012AE2B File Offset: 0x0012902B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004AB4 RID: 19124 RVA: 0x0012AE34 File Offset: 0x00129034
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004AB5 RID: 19125 RVA: 0x0012AE4B File Offset: 0x0012904B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004AB6 RID: 19126 RVA: 0x0012AE54 File Offset: 0x00129054
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004AB7 RID: 19127 RVA: 0x0012AE6C File Offset: 0x0012906C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004AB8 RID: 19128 RVA: 0x0012AE84 File Offset: 0x00129084
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200025D RID: 605
		public struct Columns
		{
			// Token: 0x04000D98 RID: 3480
			public static string IdChitiet = "id_chitiet";

			// Token: 0x04000D99 RID: 3481
			public static string IdCapphat = "id_capphat";

			// Token: 0x04000D9A RID: 3482
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000D9B RID: 3483
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x04000D9C RID: 3484
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x04000D9D RID: 3485
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000D9E RID: 3486
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000D9F RID: 3487
			public static string DaLinh = "da_linh";

			// Token: 0x04000DA0 RID: 3488
			public static string SoLuong = "so_luong";

			// Token: 0x04000DA1 RID: 3489
			public static string ThucLinh = "thuc_linh";

			// Token: 0x04000DA2 RID: 3490
			public static string SoLuongtralai = "so_luongtralai";

			// Token: 0x04000DA3 RID: 3491
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000DA4 RID: 3492
			public static string IdKho = "id_kho";

			// Token: 0x04000DA5 RID: 3493
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000DA6 RID: 3494
			public static string IdPhieuxuatthuocBenhnhan = "id_phieuxuatthuoc_benhnhan";

			// Token: 0x04000DA7 RID: 3495
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000DA8 RID: 3496
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000DA9 RID: 3497
			public static string IdPhieutralai = "id_phieutralai";

			// Token: 0x04000DAA RID: 3498
			public static string TrangthaiTralai = "trangthai_tralai";
		}
	}
}
