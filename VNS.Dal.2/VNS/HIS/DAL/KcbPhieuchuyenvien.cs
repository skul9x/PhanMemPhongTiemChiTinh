using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000F7 RID: 247
	[Serializable]
	public class KcbPhieuchuyenvien : ActiveRecord<KcbPhieuchuyenvien>, IActiveRecord, IRecordBase
	{
		// Token: 0x060021CF RID: 8655 RVA: 0x00082584 File Offset: 0x00080784
		public KcbPhieuchuyenvien()
		{
			KcbPhieuchuyenvien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060021D0 RID: 8656 RVA: 0x000825A3 File Offset: 0x000807A3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x000825B0 File Offset: 0x000807B0
		public KcbPhieuchuyenvien(bool useDatabaseDefaults)
		{
			KcbPhieuchuyenvien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x000825E2 File Offset: 0x000807E2
		public KcbPhieuchuyenvien(object keyID)
		{
			KcbPhieuchuyenvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x00082602 File Offset: 0x00080802
		public KcbPhieuchuyenvien(string columnName, object columnValue)
		{
			KcbPhieuchuyenvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x00082623 File Offset: 0x00080823
		protected static void SetSQLProps()
		{
			KcbPhieuchuyenvien.GetTableSchema();
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x0008262C File Offset: 0x0008082C
		public static Query CreateQuery()
		{
			return new Query(KcbPhieuchuyenvien.Schema);
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x060021D6 RID: 8662 RVA: 0x00082648 File Offset: 0x00080848
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbPhieuchuyenvien>.BaseSchema == null)
				{
					KcbPhieuchuyenvien.SetSQLProps();
				}
				return RecordBase<KcbPhieuchuyenvien>.BaseSchema;
			}
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x00082674 File Offset: 0x00080874
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbPhieuchuyenvien>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_phieuchuyenvien", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieu";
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
				tableColumn2.ColumnName = "so_chuyentuyen";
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
				tableColumn3.ColumnName = "id_benhnhan";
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
				tableColumn4.MaxLength = 10;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ngay_chuyenvien";
				tableColumn5.DataType = DbType.DateTime;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_benhvien_chuyenden";
				tableColumn6.DataType = DbType.Int16;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "dauhieu_cls";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 500;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ketqua_xn_cls";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 500;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "mabenh";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 10;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "chan_doan";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 500;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "thuoc_sudung";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 500;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "trangthai_benhnhan";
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
				tableColumn13.ColumnName = "lydo_chuyen";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 255;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "huong_dieutri";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 255;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "phuongtien_chuyen";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 100;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ten_nguoichuyen";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 100;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "id_khoanoitru";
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
				tableColumn18.ColumnName = "id_buong";
				tableColumn18.DataType = DbType.Int32;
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
				tableColumn19.ColumnName = "id_giuong";
				tableColumn19.DataType = DbType.Int32;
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
				tableColumn20.ColumnName = "id_ravien";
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
				tableColumn21.ColumnName = "noi_tru";
				tableColumn21.DataType = DbType.Byte;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = false;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "id_bacsi_chuyenvien";
				tableColumn22.DataType = DbType.Int16;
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
				tableColumn23.ColumnName = "ngay_tao";
				tableColumn23.DataType = DbType.DateTime;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = false;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "nguoi_tao";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 30;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ip_maytao";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 30;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "nguoi_sua";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 30;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ngay_sua";
				tableColumn27.DataType = DbType.DateTime;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				RecordBase<KcbPhieuchuyenvien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_phieuchuyenvien", table);
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x060021D8 RID: 8664 RVA: 0x0008340C File Offset: 0x0008160C
		// (set) Token: 0x060021D9 RID: 8665 RVA: 0x00083429 File Offset: 0x00081629
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public long IdPhieu
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuchuyenvien.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdPhieu, value);
			}
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x060021DA RID: 8666 RVA: 0x00083440 File Offset: 0x00081640
		// (set) Token: 0x060021DB RID: 8667 RVA: 0x0008345D File Offset: 0x0008165D
		[Bindable(true)]
		[XmlAttribute("SoChuyentuyen")]
		public long SoChuyentuyen
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuchuyenvien.Columns.SoChuyentuyen);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.SoChuyentuyen, value);
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x00083474 File Offset: 0x00081674
		// (set) Token: 0x060021DD RID: 8669 RVA: 0x00083491 File Offset: 0x00081691
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuchuyenvien.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x060021DE RID: 8670 RVA: 0x000834A8 File Offset: 0x000816A8
		// (set) Token: 0x060021DF RID: 8671 RVA: 0x000834C5 File Offset: 0x000816C5
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x000834D8 File Offset: 0x000816D8
		// (set) Token: 0x060021E1 RID: 8673 RVA: 0x000834F5 File Offset: 0x000816F5
		[XmlAttribute("NgayChuyenvien")]
		[Bindable(true)]
		public DateTime NgayChuyenvien
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuchuyenvien.Columns.NgayChuyenvien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NgayChuyenvien, value);
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x060021E2 RID: 8674 RVA: 0x0008350C File Offset: 0x0008170C
		// (set) Token: 0x060021E3 RID: 8675 RVA: 0x00083529 File Offset: 0x00081729
		[Bindable(true)]
		[XmlAttribute("IdBenhvienChuyenden")]
		public short IdBenhvienChuyenden
		{
			get
			{
				return base.GetColumnValue<short>(KcbPhieuchuyenvien.Columns.IdBenhvienChuyenden);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdBenhvienChuyenden, value);
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x060021E4 RID: 8676 RVA: 0x00083540 File Offset: 0x00081740
		// (set) Token: 0x060021E5 RID: 8677 RVA: 0x0008355D File Offset: 0x0008175D
		[Bindable(true)]
		[XmlAttribute("DauhieuCls")]
		public string DauhieuCls
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.DauhieuCls);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.DauhieuCls, value);
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x060021E6 RID: 8678 RVA: 0x00083570 File Offset: 0x00081770
		// (set) Token: 0x060021E7 RID: 8679 RVA: 0x0008358D File Offset: 0x0008178D
		[Bindable(true)]
		[XmlAttribute("KetquaXnCls")]
		public string KetquaXnCls
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.KetquaXnCls);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.KetquaXnCls, value);
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x060021E8 RID: 8680 RVA: 0x000835A0 File Offset: 0x000817A0
		// (set) Token: 0x060021E9 RID: 8681 RVA: 0x000835BD File Offset: 0x000817BD
		[XmlAttribute("Mabenh")]
		[Bindable(true)]
		public string Mabenh
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.Mabenh);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.Mabenh, value);
			}
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x060021EA RID: 8682 RVA: 0x000835D0 File Offset: 0x000817D0
		// (set) Token: 0x060021EB RID: 8683 RVA: 0x000835ED File Offset: 0x000817ED
		[Bindable(true)]
		[XmlAttribute("ChanDoan")]
		public string ChanDoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.ChanDoan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.ChanDoan, value);
			}
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x00083600 File Offset: 0x00081800
		// (set) Token: 0x060021ED RID: 8685 RVA: 0x0008361D File Offset: 0x0008181D
		[Bindable(true)]
		[XmlAttribute("ThuocSudung")]
		public string ThuocSudung
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.ThuocSudung);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.ThuocSudung, value);
			}
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x060021EE RID: 8686 RVA: 0x00083630 File Offset: 0x00081830
		// (set) Token: 0x060021EF RID: 8687 RVA: 0x0008364D File Offset: 0x0008184D
		[Bindable(true)]
		[XmlAttribute("TrangthaiBenhnhan")]
		public string TrangthaiBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.TrangthaiBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.TrangthaiBenhnhan, value);
			}
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x00083660 File Offset: 0x00081860
		// (set) Token: 0x060021F1 RID: 8689 RVA: 0x0008367D File Offset: 0x0008187D
		[Bindable(true)]
		[XmlAttribute("LydoChuyen")]
		public string LydoChuyen
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.LydoChuyen);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.LydoChuyen, value);
			}
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x060021F2 RID: 8690 RVA: 0x00083690 File Offset: 0x00081890
		// (set) Token: 0x060021F3 RID: 8691 RVA: 0x000836AD File Offset: 0x000818AD
		[Bindable(true)]
		[XmlAttribute("HuongDieutri")]
		public string HuongDieutri
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.HuongDieutri);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.HuongDieutri, value);
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x060021F4 RID: 8692 RVA: 0x000836C0 File Offset: 0x000818C0
		// (set) Token: 0x060021F5 RID: 8693 RVA: 0x000836DD File Offset: 0x000818DD
		[XmlAttribute("PhuongtienChuyen")]
		[Bindable(true)]
		public string PhuongtienChuyen
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.PhuongtienChuyen);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.PhuongtienChuyen, value);
			}
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x060021F6 RID: 8694 RVA: 0x000836F0 File Offset: 0x000818F0
		// (set) Token: 0x060021F7 RID: 8695 RVA: 0x0008370D File Offset: 0x0008190D
		[XmlAttribute("TenNguoichuyen")]
		[Bindable(true)]
		public string TenNguoichuyen
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.TenNguoichuyen);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.TenNguoichuyen, value);
			}
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x060021F8 RID: 8696 RVA: 0x00083720 File Offset: 0x00081920
		// (set) Token: 0x060021F9 RID: 8697 RVA: 0x0008373D File Offset: 0x0008193D
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
		public int? IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<int?>(KcbPhieuchuyenvien.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x060021FA RID: 8698 RVA: 0x00083754 File Offset: 0x00081954
		// (set) Token: 0x060021FB RID: 8699 RVA: 0x00083771 File Offset: 0x00081971
		[Bindable(true)]
		[XmlAttribute("IdBuong")]
		public int? IdBuong
		{
			get
			{
				return base.GetColumnValue<int?>(KcbPhieuchuyenvien.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdBuong, value);
			}
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x060021FC RID: 8700 RVA: 0x00083788 File Offset: 0x00081988
		// (set) Token: 0x060021FD RID: 8701 RVA: 0x000837A5 File Offset: 0x000819A5
		[Bindable(true)]
		[XmlAttribute("IdGiuong")]
		public int? IdGiuong
		{
			get
			{
				return base.GetColumnValue<int?>(KcbPhieuchuyenvien.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdGiuong, value);
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x000837BC File Offset: 0x000819BC
		// (set) Token: 0x060021FF RID: 8703 RVA: 0x000837D9 File Offset: 0x000819D9
		[XmlAttribute("IdRavien")]
		[Bindable(true)]
		public int? IdRavien
		{
			get
			{
				return base.GetColumnValue<int?>(KcbPhieuchuyenvien.Columns.IdRavien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdRavien, value);
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000837F0 File Offset: 0x000819F0
		// (set) Token: 0x06002201 RID: 8705 RVA: 0x0008380D File Offset: 0x00081A0D
		[XmlAttribute("NoiTru")]
		[Bindable(true)]
		public byte NoiTru
		{
			get
			{
				return base.GetColumnValue<byte>(KcbPhieuchuyenvien.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NoiTru, value);
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06002202 RID: 8706 RVA: 0x00083824 File Offset: 0x00081A24
		// (set) Token: 0x06002203 RID: 8707 RVA: 0x00083841 File Offset: 0x00081A41
		[XmlAttribute("IdBacsiChuyenvien")]
		[Bindable(true)]
		public short? IdBacsiChuyenvien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbPhieuchuyenvien.Columns.IdBacsiChuyenvien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdBacsiChuyenvien, value);
			}
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06002204 RID: 8708 RVA: 0x00083858 File Offset: 0x00081A58
		// (set) Token: 0x06002205 RID: 8709 RVA: 0x00083875 File Offset: 0x00081A75
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuchuyenvien.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06002206 RID: 8710 RVA: 0x0008388C File Offset: 0x00081A8C
		// (set) Token: 0x06002207 RID: 8711 RVA: 0x000838A9 File Offset: 0x00081AA9
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06002208 RID: 8712 RVA: 0x000838BC File Offset: 0x00081ABC
		// (set) Token: 0x06002209 RID: 8713 RVA: 0x000838D9 File Offset: 0x00081AD9
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x0600220A RID: 8714 RVA: 0x000838EC File Offset: 0x00081AEC
		// (set) Token: 0x0600220B RID: 8715 RVA: 0x00083909 File Offset: 0x00081B09
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x0600220C RID: 8716 RVA: 0x0008391C File Offset: 0x00081B1C
		// (set) Token: 0x0600220D RID: 8717 RVA: 0x00083939 File Offset: 0x00081B39
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuchuyenvien.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NgaySua, value);
			}
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x00083950 File Offset: 0x00081B50
		public static void Insert(long varSoChuyentuyen, long varIdBenhnhan, string varMaLuotkham, DateTime varNgayChuyenvien, short varIdBenhvienChuyenden, string varDauhieuCls, string varKetquaXnCls, string varMabenh, string varChanDoan, string varThuocSudung, string varTrangthaiBenhnhan, string varLydoChuyen, string varHuongDieutri, string varPhuongtienChuyen, string varTenNguoichuyen, int? varIdKhoanoitru, int? varIdBuong, int? varIdGiuong, int? varIdRavien, byte varNoiTru, short? varIdBacsiChuyenvien, DateTime varNgayTao, string varNguoiTao, string varIpMaytao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbPhieuchuyenvien kcbPhieuchuyenvien = new KcbPhieuchuyenvien();
			kcbPhieuchuyenvien.SoChuyentuyen = varSoChuyentuyen;
			kcbPhieuchuyenvien.IdBenhnhan = varIdBenhnhan;
			kcbPhieuchuyenvien.MaLuotkham = varMaLuotkham;
			kcbPhieuchuyenvien.NgayChuyenvien = varNgayChuyenvien;
			kcbPhieuchuyenvien.IdBenhvienChuyenden = varIdBenhvienChuyenden;
			kcbPhieuchuyenvien.DauhieuCls = varDauhieuCls;
			kcbPhieuchuyenvien.KetquaXnCls = varKetquaXnCls;
			kcbPhieuchuyenvien.Mabenh = varMabenh;
			kcbPhieuchuyenvien.ChanDoan = varChanDoan;
			kcbPhieuchuyenvien.ThuocSudung = varThuocSudung;
			kcbPhieuchuyenvien.TrangthaiBenhnhan = varTrangthaiBenhnhan;
			kcbPhieuchuyenvien.LydoChuyen = varLydoChuyen;
			kcbPhieuchuyenvien.HuongDieutri = varHuongDieutri;
			kcbPhieuchuyenvien.PhuongtienChuyen = varPhuongtienChuyen;
			kcbPhieuchuyenvien.TenNguoichuyen = varTenNguoichuyen;
			kcbPhieuchuyenvien.IdKhoanoitru = varIdKhoanoitru;
			kcbPhieuchuyenvien.IdBuong = varIdBuong;
			kcbPhieuchuyenvien.IdGiuong = varIdGiuong;
			kcbPhieuchuyenvien.IdRavien = varIdRavien;
			kcbPhieuchuyenvien.NoiTru = varNoiTru;
			kcbPhieuchuyenvien.IdBacsiChuyenvien = varIdBacsiChuyenvien;
			kcbPhieuchuyenvien.NgayTao = varNgayTao;
			kcbPhieuchuyenvien.NguoiTao = varNguoiTao;
			kcbPhieuchuyenvien.IpMaytao = varIpMaytao;
			kcbPhieuchuyenvien.NguoiSua = varNguoiSua;
			kcbPhieuchuyenvien.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				kcbPhieuchuyenvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuchuyenvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600220F RID: 8719 RVA: 0x00083A8C File Offset: 0x00081C8C
		public static void Update(long varIdPhieu, long varSoChuyentuyen, long varIdBenhnhan, string varMaLuotkham, DateTime varNgayChuyenvien, short varIdBenhvienChuyenden, string varDauhieuCls, string varKetquaXnCls, string varMabenh, string varChanDoan, string varThuocSudung, string varTrangthaiBenhnhan, string varLydoChuyen, string varHuongDieutri, string varPhuongtienChuyen, string varTenNguoichuyen, int? varIdKhoanoitru, int? varIdBuong, int? varIdGiuong, int? varIdRavien, byte varNoiTru, short? varIdBacsiChuyenvien, DateTime varNgayTao, string varNguoiTao, string varIpMaytao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbPhieuchuyenvien kcbPhieuchuyenvien = new KcbPhieuchuyenvien();
			kcbPhieuchuyenvien.IdPhieu = varIdPhieu;
			kcbPhieuchuyenvien.SoChuyentuyen = varSoChuyentuyen;
			kcbPhieuchuyenvien.IdBenhnhan = varIdBenhnhan;
			kcbPhieuchuyenvien.MaLuotkham = varMaLuotkham;
			kcbPhieuchuyenvien.NgayChuyenvien = varNgayChuyenvien;
			kcbPhieuchuyenvien.IdBenhvienChuyenden = varIdBenhvienChuyenden;
			kcbPhieuchuyenvien.DauhieuCls = varDauhieuCls;
			kcbPhieuchuyenvien.KetquaXnCls = varKetquaXnCls;
			kcbPhieuchuyenvien.Mabenh = varMabenh;
			kcbPhieuchuyenvien.ChanDoan = varChanDoan;
			kcbPhieuchuyenvien.ThuocSudung = varThuocSudung;
			kcbPhieuchuyenvien.TrangthaiBenhnhan = varTrangthaiBenhnhan;
			kcbPhieuchuyenvien.LydoChuyen = varLydoChuyen;
			kcbPhieuchuyenvien.HuongDieutri = varHuongDieutri;
			kcbPhieuchuyenvien.PhuongtienChuyen = varPhuongtienChuyen;
			kcbPhieuchuyenvien.TenNguoichuyen = varTenNguoichuyen;
			kcbPhieuchuyenvien.IdKhoanoitru = varIdKhoanoitru;
			kcbPhieuchuyenvien.IdBuong = varIdBuong;
			kcbPhieuchuyenvien.IdGiuong = varIdGiuong;
			kcbPhieuchuyenvien.IdRavien = varIdRavien;
			kcbPhieuchuyenvien.NoiTru = varNoiTru;
			kcbPhieuchuyenvien.IdBacsiChuyenvien = varIdBacsiChuyenvien;
			kcbPhieuchuyenvien.NgayTao = varNgayTao;
			kcbPhieuchuyenvien.NguoiTao = varNguoiTao;
			kcbPhieuchuyenvien.IpMaytao = varIpMaytao;
			kcbPhieuchuyenvien.NguoiSua = varNguoiSua;
			kcbPhieuchuyenvien.NgaySua = varNgaySua;
			kcbPhieuchuyenvien.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbPhieuchuyenvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuchuyenvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06002210 RID: 8720 RVA: 0x00083BD8 File Offset: 0x00081DD8
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[0];
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06002211 RID: 8721 RVA: 0x00083BFC File Offset: 0x00081DFC
		public static TableSchema.TableColumn SoChuyentuyenColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[1];
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06002212 RID: 8722 RVA: 0x00083C20 File Offset: 0x00081E20
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[2];
			}
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06002213 RID: 8723 RVA: 0x00083C44 File Offset: 0x00081E44
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[3];
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06002214 RID: 8724 RVA: 0x00083C68 File Offset: 0x00081E68
		public static TableSchema.TableColumn NgayChuyenvienColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[4];
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06002215 RID: 8725 RVA: 0x00083C8C File Offset: 0x00081E8C
		public static TableSchema.TableColumn IdBenhvienChuyendenColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[5];
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06002216 RID: 8726 RVA: 0x00083CB0 File Offset: 0x00081EB0
		public static TableSchema.TableColumn DauhieuClsColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[6];
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06002217 RID: 8727 RVA: 0x00083CD4 File Offset: 0x00081ED4
		public static TableSchema.TableColumn KetquaXnClsColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[7];
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x00083CF8 File Offset: 0x00081EF8
		public static TableSchema.TableColumn MabenhColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[8];
			}
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06002219 RID: 8729 RVA: 0x00083D1C File Offset: 0x00081F1C
		public static TableSchema.TableColumn ChanDoanColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[9];
			}
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x00083D40 File Offset: 0x00081F40
		public static TableSchema.TableColumn ThuocSudungColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[10];
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x0600221B RID: 8731 RVA: 0x00083D64 File Offset: 0x00081F64
		public static TableSchema.TableColumn TrangthaiBenhnhanColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[11];
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x00083D88 File Offset: 0x00081F88
		public static TableSchema.TableColumn LydoChuyenColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[12];
			}
		}

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x0600221D RID: 8733 RVA: 0x00083DAC File Offset: 0x00081FAC
		public static TableSchema.TableColumn HuongDieutriColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[13];
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x0600221E RID: 8734 RVA: 0x00083DD0 File Offset: 0x00081FD0
		public static TableSchema.TableColumn PhuongtienChuyenColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[14];
			}
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x0600221F RID: 8735 RVA: 0x00083DF4 File Offset: 0x00081FF4
		public static TableSchema.TableColumn TenNguoichuyenColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[15];
			}
		}

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06002220 RID: 8736 RVA: 0x00083E18 File Offset: 0x00082018
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[16];
			}
		}

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06002221 RID: 8737 RVA: 0x00083E3C File Offset: 0x0008203C
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[17];
			}
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06002222 RID: 8738 RVA: 0x00083E60 File Offset: 0x00082060
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[18];
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06002223 RID: 8739 RVA: 0x00083E84 File Offset: 0x00082084
		public static TableSchema.TableColumn IdRavienColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[19];
			}
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06002224 RID: 8740 RVA: 0x00083EA8 File Offset: 0x000820A8
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[20];
			}
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06002225 RID: 8741 RVA: 0x00083ECC File Offset: 0x000820CC
		public static TableSchema.TableColumn IdBacsiChuyenvienColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[21];
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06002226 RID: 8742 RVA: 0x00083EF0 File Offset: 0x000820F0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[22];
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06002227 RID: 8743 RVA: 0x00083F14 File Offset: 0x00082114
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[23];
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06002228 RID: 8744 RVA: 0x00083F38 File Offset: 0x00082138
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[24];
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06002229 RID: 8745 RVA: 0x00083F5C File Offset: 0x0008215C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[25];
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x0600222A RID: 8746 RVA: 0x00083F80 File Offset: 0x00082180
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[26];
			}
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x00083FA4 File Offset: 0x000821A4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x00083FBC File Offset: 0x000821BC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x00083FD4 File Offset: 0x000821D4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x00083FDC File Offset: 0x000821DC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x00083FE5 File Offset: 0x000821E5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x00083FEE File Offset: 0x000821EE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x00083FF8 File Offset: 0x000821F8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x00084010 File Offset: 0x00082210
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x00084028 File Offset: 0x00082228
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x00084040 File Offset: 0x00082240
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x00084058 File Offset: 0x00082258
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x00084070 File Offset: 0x00082270
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x00084087 File Offset: 0x00082287
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x0008408F File Offset: 0x0008228F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x00084097 File Offset: 0x00082297
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x000840A0 File Offset: 0x000822A0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x000840B8 File Offset: 0x000822B8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x000840D0 File Offset: 0x000822D0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x000840E8 File Offset: 0x000822E8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x000840FF File Offset: 0x000822FF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x0008410C File Offset: 0x0008230C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x00084124 File Offset: 0x00082324
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x0008413C File Offset: 0x0008233C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x00084154 File Offset: 0x00082354
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x0008416C File Offset: 0x0008236C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x00084184 File Offset: 0x00082384
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x00084190 File Offset: 0x00082390
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x000841A7 File Offset: 0x000823A7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x000841B0 File Offset: 0x000823B0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x000841BC File Offset: 0x000823BC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x000841D3 File Offset: 0x000823D3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x000841DB File Offset: 0x000823DB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x000841E3 File Offset: 0x000823E3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x000841EC File Offset: 0x000823EC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x00084203 File Offset: 0x00082403
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x0008420C File Offset: 0x0008240C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x00084223 File Offset: 0x00082423
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x0008422C File Offset: 0x0008242C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x00084244 File Offset: 0x00082444
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x0008425C File Offset: 0x0008245C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000F8 RID: 248
		public struct Columns
		{
			// Token: 0x04000779 RID: 1913
			public static string IdPhieu = "id_phieu";

			// Token: 0x0400077A RID: 1914
			public static string SoChuyentuyen = "so_chuyentuyen";

			// Token: 0x0400077B RID: 1915
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400077C RID: 1916
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400077D RID: 1917
			public static string NgayChuyenvien = "ngay_chuyenvien";

			// Token: 0x0400077E RID: 1918
			public static string IdBenhvienChuyenden = "id_benhvien_chuyenden";

			// Token: 0x0400077F RID: 1919
			public static string DauhieuCls = "dauhieu_cls";

			// Token: 0x04000780 RID: 1920
			public static string KetquaXnCls = "ketqua_xn_cls";

			// Token: 0x04000781 RID: 1921
			public static string Mabenh = "mabenh";

			// Token: 0x04000782 RID: 1922
			public static string ChanDoan = "chan_doan";

			// Token: 0x04000783 RID: 1923
			public static string ThuocSudung = "thuoc_sudung";

			// Token: 0x04000784 RID: 1924
			public static string TrangthaiBenhnhan = "trangthai_benhnhan";

			// Token: 0x04000785 RID: 1925
			public static string LydoChuyen = "lydo_chuyen";

			// Token: 0x04000786 RID: 1926
			public static string HuongDieutri = "huong_dieutri";

			// Token: 0x04000787 RID: 1927
			public static string PhuongtienChuyen = "phuongtien_chuyen";

			// Token: 0x04000788 RID: 1928
			public static string TenNguoichuyen = "ten_nguoichuyen";

			// Token: 0x04000789 RID: 1929
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x0400078A RID: 1930
			public static string IdBuong = "id_buong";

			// Token: 0x0400078B RID: 1931
			public static string IdGiuong = "id_giuong";

			// Token: 0x0400078C RID: 1932
			public static string IdRavien = "id_ravien";

			// Token: 0x0400078D RID: 1933
			public static string NoiTru = "noi_tru";

			// Token: 0x0400078E RID: 1934
			public static string IdBacsiChuyenvien = "id_bacsi_chuyenvien";

			// Token: 0x0400078F RID: 1935
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000790 RID: 1936
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000791 RID: 1937
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000792 RID: 1938
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000793 RID: 1939
			public static string NgaySua = "ngay_sua";
		}
	}
}
