using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000C7 RID: 199
	[Serializable]
	public class KcbPhieuDct : ActiveRecord<KcbPhieuDct>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001A64 RID: 6756 RVA: 0x00065934 File Offset: 0x00063B34
		public KcbPhieuDct()
		{
			KcbPhieuDct.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x00065953 File Offset: 0x00063B53
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x00065960 File Offset: 0x00063B60
		public KcbPhieuDct(bool useDatabaseDefaults)
		{
			KcbPhieuDct.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x00065992 File Offset: 0x00063B92
		public KcbPhieuDct(object keyID)
		{
			KcbPhieuDct.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x000659B2 File Offset: 0x00063BB2
		public KcbPhieuDct(string columnName, object columnValue)
		{
			KcbPhieuDct.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x000659D3 File Offset: 0x00063BD3
		protected static void SetSQLProps()
		{
			KcbPhieuDct.GetTableSchema();
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x000659DC File Offset: 0x00063BDC
		public static Query CreateQuery()
		{
			return new Query(KcbPhieuDct.Schema);
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x000659F8 File Offset: 0x00063BF8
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

		// Token: 0x06001A6C RID: 6764 RVA: 0x00065A24 File Offset: 0x00063C24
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

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x000664B4 File Offset: 0x000646B4
		// (set) Token: 0x06001A6E RID: 6766 RVA: 0x000664D1 File Offset: 0x000646D1
		[Bindable(true)]
		[XmlAttribute("IdPhieuDct")]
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

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x000664E8 File Offset: 0x000646E8
		// (set) Token: 0x06001A70 RID: 6768 RVA: 0x00066505 File Offset: 0x00064705
		[XmlAttribute("MaPhieuDct")]
		[Bindable(true)]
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

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x00066518 File Offset: 0x00064718
		// (set) Token: 0x06001A72 RID: 6770 RVA: 0x00066535 File Offset: 0x00064735
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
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

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x00066548 File Offset: 0x00064748
		// (set) Token: 0x06001A74 RID: 6772 RVA: 0x00066565 File Offset: 0x00064765
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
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

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06001A75 RID: 6773 RVA: 0x0006657C File Offset: 0x0006477C
		// (set) Token: 0x06001A76 RID: 6774 RVA: 0x00066599 File Offset: 0x00064799
		[XmlAttribute("TongTien")]
		[Bindable(true)]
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

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x000665B0 File Offset: 0x000647B0
		// (set) Token: 0x06001A78 RID: 6776 RVA: 0x000665CD File Offset: 0x000647CD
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

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06001A79 RID: 6777 RVA: 0x000665E4 File Offset: 0x000647E4
		// (set) Token: 0x06001A7A RID: 6778 RVA: 0x00066601 File Offset: 0x00064801
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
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

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06001A7B RID: 6779 RVA: 0x00066618 File Offset: 0x00064818
		// (set) Token: 0x06001A7C RID: 6780 RVA: 0x00066635 File Offset: 0x00064835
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

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06001A7D RID: 6781 RVA: 0x00066648 File Offset: 0x00064848
		// (set) Token: 0x06001A7E RID: 6782 RVA: 0x00066665 File Offset: 0x00064865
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

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06001A7F RID: 6783 RVA: 0x0006667C File Offset: 0x0006487C
		// (set) Token: 0x06001A80 RID: 6784 RVA: 0x00066699 File Offset: 0x00064899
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

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06001A81 RID: 6785 RVA: 0x000666B0 File Offset: 0x000648B0
		// (set) Token: 0x06001A82 RID: 6786 RVA: 0x000666CD File Offset: 0x000648CD
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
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

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06001A83 RID: 6787 RVA: 0x000666E0 File Offset: 0x000648E0
		// (set) Token: 0x06001A84 RID: 6788 RVA: 0x000666FD File Offset: 0x000648FD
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

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06001A85 RID: 6789 RVA: 0x00066714 File Offset: 0x00064914
		// (set) Token: 0x06001A86 RID: 6790 RVA: 0x00066731 File Offset: 0x00064931
		[XmlAttribute("MaKhoaThuchien")]
		[Bindable(true)]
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

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06001A87 RID: 6791 RVA: 0x00066744 File Offset: 0x00064944
		// (set) Token: 0x06001A88 RID: 6792 RVA: 0x00066761 File Offset: 0x00064961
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

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06001A89 RID: 6793 RVA: 0x00066774 File Offset: 0x00064974
		// (set) Token: 0x06001A8A RID: 6794 RVA: 0x00066791 File Offset: 0x00064991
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

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x000667A8 File Offset: 0x000649A8
		// (set) Token: 0x06001A8C RID: 6796 RVA: 0x000667C5 File Offset: 0x000649C5
		[Bindable(true)]
		[XmlAttribute("MatheBhyt")]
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

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06001A8D RID: 6797 RVA: 0x000667D8 File Offset: 0x000649D8
		// (set) Token: 0x06001A8E RID: 6798 RVA: 0x000667F5 File Offset: 0x000649F5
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

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06001A8F RID: 6799 RVA: 0x00066808 File Offset: 0x00064A08
		// (set) Token: 0x06001A90 RID: 6800 RVA: 0x00066825 File Offset: 0x00064A25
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

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06001A91 RID: 6801 RVA: 0x00066838 File Offset: 0x00064A38
		// (set) Token: 0x06001A92 RID: 6802 RVA: 0x00066855 File Offset: 0x00064A55
		[Bindable(true)]
		[XmlAttribute("TenMaytao")]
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

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06001A93 RID: 6803 RVA: 0x00066868 File Offset: 0x00064A68
		// (set) Token: 0x06001A94 RID: 6804 RVA: 0x00066885 File Offset: 0x00064A85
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

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x00066898 File Offset: 0x00064A98
		// (set) Token: 0x06001A96 RID: 6806 RVA: 0x000668B5 File Offset: 0x00064AB5
		[Bindable(true)]
		[XmlAttribute("TrangthaiXml")]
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

		// Token: 0x06001A97 RID: 6807 RVA: 0x000668CC File Offset: 0x00064ACC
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

		// Token: 0x06001A98 RID: 6808 RVA: 0x000669D0 File Offset: 0x00064BD0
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

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06001A99 RID: 6809 RVA: 0x00066AE4 File Offset: 0x00064CE4
		public static TableSchema.TableColumn IdPhieuDctColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[0];
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06001A9A RID: 6810 RVA: 0x00066B08 File Offset: 0x00064D08
		public static TableSchema.TableColumn MaPhieuDctColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[1];
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x00066B2C File Offset: 0x00064D2C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[2];
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06001A9C RID: 6812 RVA: 0x00066B50 File Offset: 0x00064D50
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[3];
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x00066B74 File Offset: 0x00064D74
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[4];
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06001A9E RID: 6814 RVA: 0x00066B98 File Offset: 0x00064D98
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[5];
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x00066BBC File Offset: 0x00064DBC
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[6];
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x00066BE0 File Offset: 0x00064DE0
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[7];
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x00066C04 File Offset: 0x00064E04
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[8];
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06001AA2 RID: 6818 RVA: 0x00066C28 File Offset: 0x00064E28
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[9];
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x00066C4C File Offset: 0x00064E4C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[10];
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06001AA4 RID: 6820 RVA: 0x00066C70 File Offset: 0x00064E70
		public static TableSchema.TableColumn LoaiThanhtoanColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[11];
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x00066C94 File Offset: 0x00064E94
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[12];
			}
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06001AA6 RID: 6822 RVA: 0x00066CB8 File Offset: 0x00064EB8
		public static TableSchema.TableColumn TenLoaithanhtoanColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[13];
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x00066CDC File Offset: 0x00064EDC
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[14];
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x00066D00 File Offset: 0x00064F00
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[15];
			}
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06001AA9 RID: 6825 RVA: 0x00066D24 File Offset: 0x00064F24
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[16];
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06001AAA RID: 6826 RVA: 0x00066D48 File Offset: 0x00064F48
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[17];
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06001AAB RID: 6827 RVA: 0x00066D6C File Offset: 0x00064F6C
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[18];
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06001AAC RID: 6828 RVA: 0x00066D90 File Offset: 0x00064F90
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[19];
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06001AAD RID: 6829 RVA: 0x00066DB4 File Offset: 0x00064FB4
		public static TableSchema.TableColumn TrangthaiXmlColumn
		{
			get
			{
				return KcbPhieuDct.Schema.Columns[20];
			}
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x00066DD8 File Offset: 0x00064FD8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x00066DF0 File Offset: 0x00064FF0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x00066E08 File Offset: 0x00065008
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x00066E10 File Offset: 0x00065010
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00066E19 File Offset: 0x00065019
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x00066E22 File Offset: 0x00065022
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x00066E2C File Offset: 0x0006502C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x00066E44 File Offset: 0x00065044
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x00066E5C File Offset: 0x0006505C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x00066E74 File Offset: 0x00065074
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x00066E8C File Offset: 0x0006508C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00066EA4 File Offset: 0x000650A4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x00066EBB File Offset: 0x000650BB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x00066EC3 File Offset: 0x000650C3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x00066ECB File Offset: 0x000650CB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x00066ED4 File Offset: 0x000650D4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x00066EEC File Offset: 0x000650EC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x00066F04 File Offset: 0x00065104
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x00066F1C File Offset: 0x0006511C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x00066F33 File Offset: 0x00065133
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x00066F40 File Offset: 0x00065140
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x00066F58 File Offset: 0x00065158
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x00066F70 File Offset: 0x00065170
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x00066F88 File Offset: 0x00065188
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x00066FA0 File Offset: 0x000651A0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x00066FB8 File Offset: 0x000651B8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x00066FC4 File Offset: 0x000651C4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x00066FDB File Offset: 0x000651DB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x00066FE4 File Offset: 0x000651E4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x00066FF0 File Offset: 0x000651F0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x00067007 File Offset: 0x00065207
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x0006700F File Offset: 0x0006520F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x00067017 File Offset: 0x00065217
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x00067020 File Offset: 0x00065220
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x00067037 File Offset: 0x00065237
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x00067040 File Offset: 0x00065240
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x00067057 File Offset: 0x00065257
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x00067060 File Offset: 0x00065260
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x00067078 File Offset: 0x00065278
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x00067090 File Offset: 0x00065290
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000C8 RID: 200
		public struct Columns
		{
			// Token: 0x040005C0 RID: 1472
			public static string IdPhieuDct = "id_phieu_dct";

			// Token: 0x040005C1 RID: 1473
			public static string MaPhieuDct = "ma_phieu_dct";

			// Token: 0x040005C2 RID: 1474
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040005C3 RID: 1475
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040005C4 RID: 1476
			public static string TongTien = "tong_tien";

			// Token: 0x040005C5 RID: 1477
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x040005C6 RID: 1478
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x040005C7 RID: 1479
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040005C8 RID: 1480
			public static string NgayTao = "ngay_tao";

			// Token: 0x040005C9 RID: 1481
			public static string NgaySua = "ngay_sua";

			// Token: 0x040005CA RID: 1482
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040005CB RID: 1483
			public static string LoaiThanhtoan = "loai_thanhtoan";

			// Token: 0x040005CC RID: 1484
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x040005CD RID: 1485
			public static string TenLoaithanhtoan = "ten_loaithanhtoan";

			// Token: 0x040005CE RID: 1486
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x040005CF RID: 1487
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x040005D0 RID: 1488
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040005D1 RID: 1489
			public static string IpMaysua = "ip_maysua";

			// Token: 0x040005D2 RID: 1490
			public static string TenMaytao = "ten_maytao";

			// Token: 0x040005D3 RID: 1491
			public static string TenMaysua = "ten_maysua";

			// Token: 0x040005D4 RID: 1492
			public static string TrangthaiXml = "trangthai_xml";
		}
	}
}
