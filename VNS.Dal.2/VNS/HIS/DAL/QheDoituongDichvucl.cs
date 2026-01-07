using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001AF RID: 431
	[Serializable]
	public class QheDoituongDichvucl : ActiveRecord<QheDoituongDichvucl>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003916 RID: 14614 RVA: 0x000D79F4 File Offset: 0x000D5BF4
		public QheDoituongDichvucl()
		{
			QheDoituongDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003917 RID: 14615 RVA: 0x000D7A13 File Offset: 0x000D5C13
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003918 RID: 14616 RVA: 0x000D7A20 File Offset: 0x000D5C20
		public QheDoituongDichvucl(bool useDatabaseDefaults)
		{
			QheDoituongDichvucl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003919 RID: 14617 RVA: 0x000D7A52 File Offset: 0x000D5C52
		public QheDoituongDichvucl(object keyID)
		{
			QheDoituongDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600391A RID: 14618 RVA: 0x000D7A72 File Offset: 0x000D5C72
		public QheDoituongDichvucl(string columnName, object columnValue)
		{
			QheDoituongDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600391B RID: 14619 RVA: 0x000D7A93 File Offset: 0x000D5C93
		protected static void SetSQLProps()
		{
			QheDoituongDichvucl.GetTableSchema();
		}

		// Token: 0x0600391C RID: 14620 RVA: 0x000D7A9C File Offset: 0x000D5C9C
		public static Query CreateQuery()
		{
			return new Query(QheDoituongDichvucl.Schema);
		}

		// Token: 0x170015D2 RID: 5586
		// (get) Token: 0x0600391D RID: 14621 RVA: 0x000D7AB8 File Offset: 0x000D5CB8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheDoituongDichvucl>.BaseSchema == null)
				{
					QheDoituongDichvucl.SetSQLProps();
				}
				return RecordBase<QheDoituongDichvucl>.BaseSchema;
			}
		}

		// Token: 0x0600391E RID: 14622 RVA: 0x000D7AE4 File Offset: 0x000D5CE4
		private static void GetTableSchema()
		{
			if (!RecordBase<QheDoituongDichvucl>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_doituong_dichvucls", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_quanhe";
				tableColumn.DataType = DbType.Int16;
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
				tableColumn2.ColumnName = "id_doituong_kcb";
				tableColumn2.DataType = DbType.Int16;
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
				tableColumn3.ColumnName = "id_dichvu";
				tableColumn3.DataType = DbType.Int16;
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
				tableColumn4.ColumnName = "id_chitietdichvu";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "tyle_giam";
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
				tableColumn6.ColumnName = "kieu_giamgia";
				tableColumn6.DataType = DbType.Byte;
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
				tableColumn7.ColumnName = "mota_them";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 255;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "don_gia";
				tableColumn8.DataType = DbType.Currency;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "phuthu_dungtuyen";
				tableColumn9.DataType = DbType.Currency;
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
				tableColumn10.ColumnName = "id_loaidoituong_kcb";
				tableColumn10.DataType = DbType.Int32;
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
				tableColumn11.ColumnName = "phuthu_traituyen";
				tableColumn11.DataType = DbType.Decimal;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ma_doituong_kcb";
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
				tableColumn13.ColumnName = "ngay_tao";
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
				tableColumn14.ColumnName = "nguoi_tao";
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
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "nguoi_sua";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "(N'KKB')";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ma_khoa_thuchien";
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
				tableColumn18.ColumnName = "tyle_tt";
				tableColumn18.DataType = DbType.Decimal;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "((100))";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				RecordBase<QheDoituongDichvucl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_doituong_dichvucls", table);
			}
		}

		// Token: 0x170015D3 RID: 5587
		// (get) Token: 0x0600391F RID: 14623 RVA: 0x000D83F8 File Offset: 0x000D65F8
		// (set) Token: 0x06003920 RID: 14624 RVA: 0x000D8415 File Offset: 0x000D6615
		[XmlAttribute("IdQuanhe")]
		[Bindable(true)]
		public short IdQuanhe
		{
			get
			{
				return base.GetColumnValue<short>(QheDoituongDichvucl.Columns.IdQuanhe);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.IdQuanhe, value);
			}
		}

		// Token: 0x170015D4 RID: 5588
		// (get) Token: 0x06003921 RID: 14625 RVA: 0x000D842C File Offset: 0x000D662C
		// (set) Token: 0x06003922 RID: 14626 RVA: 0x000D8449 File Offset: 0x000D6649
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short>(QheDoituongDichvucl.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x170015D5 RID: 5589
		// (get) Token: 0x06003923 RID: 14627 RVA: 0x000D8460 File Offset: 0x000D6660
		// (set) Token: 0x06003924 RID: 14628 RVA: 0x000D847D File Offset: 0x000D667D
		[Bindable(true)]
		[XmlAttribute("IdDichvu")]
		public short IdDichvu
		{
			get
			{
				return base.GetColumnValue<short>(QheDoituongDichvucl.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.IdDichvu, value);
			}
		}

		// Token: 0x170015D6 RID: 5590
		// (get) Token: 0x06003925 RID: 14629 RVA: 0x000D8494 File Offset: 0x000D6694
		// (set) Token: 0x06003926 RID: 14630 RVA: 0x000D84B1 File Offset: 0x000D66B1
		[Bindable(true)]
		[XmlAttribute("IdChitietdichvu")]
		public int? IdChitietdichvu
		{
			get
			{
				return base.GetColumnValue<int?>(QheDoituongDichvucl.Columns.IdChitietdichvu);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.IdChitietdichvu, value);
			}
		}

		// Token: 0x170015D7 RID: 5591
		// (get) Token: 0x06003927 RID: 14631 RVA: 0x000D84C8 File Offset: 0x000D66C8
		// (set) Token: 0x06003928 RID: 14632 RVA: 0x000D84E5 File Offset: 0x000D66E5
		[XmlAttribute("TyleGiam")]
		[Bindable(true)]
		public decimal? TyleGiam
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongDichvucl.Columns.TyleGiam);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.TyleGiam, value);
			}
		}

		// Token: 0x170015D8 RID: 5592
		// (get) Token: 0x06003929 RID: 14633 RVA: 0x000D84FC File Offset: 0x000D66FC
		// (set) Token: 0x0600392A RID: 14634 RVA: 0x000D8519 File Offset: 0x000D6719
		[Bindable(true)]
		[XmlAttribute("KieuGiamgia")]
		public byte KieuGiamgia
		{
			get
			{
				return base.GetColumnValue<byte>(QheDoituongDichvucl.Columns.KieuGiamgia);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.KieuGiamgia, value);
			}
		}

		// Token: 0x170015D9 RID: 5593
		// (get) Token: 0x0600392B RID: 14635 RVA: 0x000D8530 File Offset: 0x000D6730
		// (set) Token: 0x0600392C RID: 14636 RVA: 0x000D854D File Offset: 0x000D674D
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongDichvucl.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.MotaThem, value);
			}
		}

		// Token: 0x170015DA RID: 5594
		// (get) Token: 0x0600392D RID: 14637 RVA: 0x000D8560 File Offset: 0x000D6760
		// (set) Token: 0x0600392E RID: 14638 RVA: 0x000D857D File Offset: 0x000D677D
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongDichvucl.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.DonGia, value);
			}
		}

		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x0600392F RID: 14639 RVA: 0x000D8594 File Offset: 0x000D6794
		// (set) Token: 0x06003930 RID: 14640 RVA: 0x000D85B1 File Offset: 0x000D67B1
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongDichvucl.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x06003931 RID: 14641 RVA: 0x000D85C8 File Offset: 0x000D67C8
		// (set) Token: 0x06003932 RID: 14642 RVA: 0x000D85E5 File Offset: 0x000D67E5
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
		public int? IdLoaidoituongKcb
		{
			get
			{
				return base.GetColumnValue<int?>(QheDoituongDichvucl.Columns.IdLoaidoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.IdLoaidoituongKcb, value);
			}
		}

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x06003933 RID: 14643 RVA: 0x000D85FC File Offset: 0x000D67FC
		// (set) Token: 0x06003934 RID: 14644 RVA: 0x000D8619 File Offset: 0x000D6819
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongDichvucl.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x06003935 RID: 14645 RVA: 0x000D8630 File Offset: 0x000D6830
		// (set) Token: 0x06003936 RID: 14646 RVA: 0x000D864D File Offset: 0x000D684D
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongDichvucl.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06003937 RID: 14647 RVA: 0x000D8660 File Offset: 0x000D6860
		// (set) Token: 0x06003938 RID: 14648 RVA: 0x000D867D File Offset: 0x000D687D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(QheDoituongDichvucl.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.NgayTao, value);
			}
		}

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x06003939 RID: 14649 RVA: 0x000D8694 File Offset: 0x000D6894
		// (set) Token: 0x0600393A RID: 14650 RVA: 0x000D86B1 File Offset: 0x000D68B1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongDichvucl.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x0600393B RID: 14651 RVA: 0x000D86C4 File Offset: 0x000D68C4
		// (set) Token: 0x0600393C RID: 14652 RVA: 0x000D86E1 File Offset: 0x000D68E1
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(QheDoituongDichvucl.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.NgaySua, value);
			}
		}

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x0600393D RID: 14653 RVA: 0x000D86F8 File Offset: 0x000D68F8
		// (set) Token: 0x0600393E RID: 14654 RVA: 0x000D8715 File Offset: 0x000D6915
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongDichvucl.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x0600393F RID: 14655 RVA: 0x000D8728 File Offset: 0x000D6928
		// (set) Token: 0x06003940 RID: 14656 RVA: 0x000D8745 File Offset: 0x000D6945
		[Bindable(true)]
		[XmlAttribute("MaKhoaThuchien")]
		public string MaKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongDichvucl.Columns.MaKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.MaKhoaThuchien, value);
			}
		}

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x06003941 RID: 14657 RVA: 0x000D8758 File Offset: 0x000D6958
		// (set) Token: 0x06003942 RID: 14658 RVA: 0x000D8775 File Offset: 0x000D6975
		[XmlAttribute("TyleTt")]
		[Bindable(true)]
		public decimal? TyleTt
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongDichvucl.Columns.TyleTt);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.TyleTt, value);
			}
		}

		// Token: 0x06003943 RID: 14659 RVA: 0x000D878C File Offset: 0x000D698C
		public static void Insert(short varIdDoituongKcb, short varIdDichvu, int? varIdChitietdichvu, decimal? varTyleGiam, byte varKieuGiamgia, string varMotaThem, decimal? varDonGia, decimal? varPhuthuDungtuyen, int? varIdLoaidoituongKcb, decimal? varPhuthuTraituyen, string varMaDoituongKcb, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varMaKhoaThuchien, decimal? varTyleTt)
		{
			QheDoituongDichvucl qheDoituongDichvucl = new QheDoituongDichvucl();
			qheDoituongDichvucl.IdDoituongKcb = varIdDoituongKcb;
			qheDoituongDichvucl.IdDichvu = varIdDichvu;
			qheDoituongDichvucl.IdChitietdichvu = varIdChitietdichvu;
			qheDoituongDichvucl.TyleGiam = varTyleGiam;
			qheDoituongDichvucl.KieuGiamgia = varKieuGiamgia;
			qheDoituongDichvucl.MotaThem = varMotaThem;
			qheDoituongDichvucl.DonGia = varDonGia;
			qheDoituongDichvucl.PhuthuDungtuyen = varPhuthuDungtuyen;
			qheDoituongDichvucl.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			qheDoituongDichvucl.PhuthuTraituyen = varPhuthuTraituyen;
			qheDoituongDichvucl.MaDoituongKcb = varMaDoituongKcb;
			qheDoituongDichvucl.NgayTao = varNgayTao;
			qheDoituongDichvucl.NguoiTao = varNguoiTao;
			qheDoituongDichvucl.NgaySua = varNgaySua;
			qheDoituongDichvucl.NguoiSua = varNguoiSua;
			qheDoituongDichvucl.MaKhoaThuchien = varMaKhoaThuchien;
			qheDoituongDichvucl.TyleTt = varTyleTt;
			if (HttpContext.Current != null)
			{
				qheDoituongDichvucl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDoituongDichvucl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003944 RID: 14660 RVA: 0x000D8874 File Offset: 0x000D6A74
		public static void Update(short varIdQuanhe, short varIdDoituongKcb, short varIdDichvu, int? varIdChitietdichvu, decimal? varTyleGiam, byte varKieuGiamgia, string varMotaThem, decimal? varDonGia, decimal? varPhuthuDungtuyen, int? varIdLoaidoituongKcb, decimal? varPhuthuTraituyen, string varMaDoituongKcb, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varMaKhoaThuchien, decimal? varTyleTt)
		{
			QheDoituongDichvucl qheDoituongDichvucl = new QheDoituongDichvucl();
			qheDoituongDichvucl.IdQuanhe = varIdQuanhe;
			qheDoituongDichvucl.IdDoituongKcb = varIdDoituongKcb;
			qheDoituongDichvucl.IdDichvu = varIdDichvu;
			qheDoituongDichvucl.IdChitietdichvu = varIdChitietdichvu;
			qheDoituongDichvucl.TyleGiam = varTyleGiam;
			qheDoituongDichvucl.KieuGiamgia = varKieuGiamgia;
			qheDoituongDichvucl.MotaThem = varMotaThem;
			qheDoituongDichvucl.DonGia = varDonGia;
			qheDoituongDichvucl.PhuthuDungtuyen = varPhuthuDungtuyen;
			qheDoituongDichvucl.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			qheDoituongDichvucl.PhuthuTraituyen = varPhuthuTraituyen;
			qheDoituongDichvucl.MaDoituongKcb = varMaDoituongKcb;
			qheDoituongDichvucl.NgayTao = varNgayTao;
			qheDoituongDichvucl.NguoiTao = varNguoiTao;
			qheDoituongDichvucl.NgaySua = varNgaySua;
			qheDoituongDichvucl.NguoiSua = varNguoiSua;
			qheDoituongDichvucl.MaKhoaThuchien = varMaKhoaThuchien;
			qheDoituongDichvucl.TyleTt = varTyleTt;
			qheDoituongDichvucl.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheDoituongDichvucl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDoituongDichvucl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x06003945 RID: 14661 RVA: 0x000D8970 File Offset: 0x000D6B70
		public static TableSchema.TableColumn IdQuanheColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[0];
			}
		}

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x06003946 RID: 14662 RVA: 0x000D8994 File Offset: 0x000D6B94
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[1];
			}
		}

		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x06003947 RID: 14663 RVA: 0x000D89B8 File Offset: 0x000D6BB8
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[2];
			}
		}

		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x06003948 RID: 14664 RVA: 0x000D89DC File Offset: 0x000D6BDC
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[3];
			}
		}

		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x06003949 RID: 14665 RVA: 0x000D8A00 File Offset: 0x000D6C00
		public static TableSchema.TableColumn TyleGiamColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[4];
			}
		}

		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x0600394A RID: 14666 RVA: 0x000D8A24 File Offset: 0x000D6C24
		public static TableSchema.TableColumn KieuGiamgiaColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[5];
			}
		}

		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x0600394B RID: 14667 RVA: 0x000D8A48 File Offset: 0x000D6C48
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[6];
			}
		}

		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x0600394C RID: 14668 RVA: 0x000D8A6C File Offset: 0x000D6C6C
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[7];
			}
		}

		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x0600394D RID: 14669 RVA: 0x000D8A90 File Offset: 0x000D6C90
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[8];
			}
		}

		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x0600394E RID: 14670 RVA: 0x000D8AB4 File Offset: 0x000D6CB4
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[9];
			}
		}

		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x0600394F RID: 14671 RVA: 0x000D8AD8 File Offset: 0x000D6CD8
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[10];
			}
		}

		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x06003950 RID: 14672 RVA: 0x000D8AFC File Offset: 0x000D6CFC
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[11];
			}
		}

		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x06003951 RID: 14673 RVA: 0x000D8B20 File Offset: 0x000D6D20
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[12];
			}
		}

		// Token: 0x170015F2 RID: 5618
		// (get) Token: 0x06003952 RID: 14674 RVA: 0x000D8B44 File Offset: 0x000D6D44
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[13];
			}
		}

		// Token: 0x170015F3 RID: 5619
		// (get) Token: 0x06003953 RID: 14675 RVA: 0x000D8B68 File Offset: 0x000D6D68
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[14];
			}
		}

		// Token: 0x170015F4 RID: 5620
		// (get) Token: 0x06003954 RID: 14676 RVA: 0x000D8B8C File Offset: 0x000D6D8C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[15];
			}
		}

		// Token: 0x170015F5 RID: 5621
		// (get) Token: 0x06003955 RID: 14677 RVA: 0x000D8BB0 File Offset: 0x000D6DB0
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[16];
			}
		}

		// Token: 0x170015F6 RID: 5622
		// (get) Token: 0x06003956 RID: 14678 RVA: 0x000D8BD4 File Offset: 0x000D6DD4
		public static TableSchema.TableColumn TyleTtColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[17];
			}
		}

		// Token: 0x06003957 RID: 14679 RVA: 0x000D8BF8 File Offset: 0x000D6DF8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003958 RID: 14680 RVA: 0x000D8C10 File Offset: 0x000D6E10
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x000D8C28 File Offset: 0x000D6E28
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600395A RID: 14682 RVA: 0x000D8C30 File Offset: 0x000D6E30
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600395B RID: 14683 RVA: 0x000D8C39 File Offset: 0x000D6E39
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600395C RID: 14684 RVA: 0x000D8C42 File Offset: 0x000D6E42
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x000D8C4C File Offset: 0x000D6E4C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x000D8C64 File Offset: 0x000D6E64
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600395F RID: 14687 RVA: 0x000D8C7C File Offset: 0x000D6E7C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x000D8C94 File Offset: 0x000D6E94
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003961 RID: 14689 RVA: 0x000D8CAC File Offset: 0x000D6EAC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x000D8CC4 File Offset: 0x000D6EC4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x000D8CDB File Offset: 0x000D6EDB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x000D8CE3 File Offset: 0x000D6EE3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003965 RID: 14693 RVA: 0x000D8CEB File Offset: 0x000D6EEB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003966 RID: 14694 RVA: 0x000D8CF4 File Offset: 0x000D6EF4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x000D8D0C File Offset: 0x000D6F0C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x000D8D24 File Offset: 0x000D6F24
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003969 RID: 14697 RVA: 0x000D8D3C File Offset: 0x000D6F3C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600396A RID: 14698 RVA: 0x000D8D53 File Offset: 0x000D6F53
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x000D8D60 File Offset: 0x000D6F60
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x000D8D78 File Offset: 0x000D6F78
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600396D RID: 14701 RVA: 0x000D8D90 File Offset: 0x000D6F90
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600396E RID: 14702 RVA: 0x000D8DA8 File Offset: 0x000D6FA8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600396F RID: 14703 RVA: 0x000D8DC0 File Offset: 0x000D6FC0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003970 RID: 14704 RVA: 0x000D8DD8 File Offset: 0x000D6FD8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003971 RID: 14705 RVA: 0x000D8DE4 File Offset: 0x000D6FE4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003972 RID: 14706 RVA: 0x000D8DFB File Offset: 0x000D6FFB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003973 RID: 14707 RVA: 0x000D8E04 File Offset: 0x000D7004
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003974 RID: 14708 RVA: 0x000D8E10 File Offset: 0x000D7010
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003975 RID: 14709 RVA: 0x000D8E27 File Offset: 0x000D7027
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003976 RID: 14710 RVA: 0x000D8E2F File Offset: 0x000D702F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x000D8E37 File Offset: 0x000D7037
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003978 RID: 14712 RVA: 0x000D8E40 File Offset: 0x000D7040
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003979 RID: 14713 RVA: 0x000D8E57 File Offset: 0x000D7057
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x000D8E60 File Offset: 0x000D7060
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x000D8E77 File Offset: 0x000D7077
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x000D8E80 File Offset: 0x000D7080
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x000D8E98 File Offset: 0x000D7098
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x000D8EB0 File Offset: 0x000D70B0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001B0 RID: 432
		public struct Columns
		{
			// Token: 0x04000BCF RID: 3023
			public static string IdQuanhe = "id_quanhe";

			// Token: 0x04000BD0 RID: 3024
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000BD1 RID: 3025
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000BD2 RID: 3026
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04000BD3 RID: 3027
			public static string TyleGiam = "tyle_giam";

			// Token: 0x04000BD4 RID: 3028
			public static string KieuGiamgia = "kieu_giamgia";

			// Token: 0x04000BD5 RID: 3029
			public static string MotaThem = "mota_them";

			// Token: 0x04000BD6 RID: 3030
			public static string DonGia = "don_gia";

			// Token: 0x04000BD7 RID: 3031
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000BD8 RID: 3032
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000BD9 RID: 3033
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000BDA RID: 3034
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000BDB RID: 3035
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000BDC RID: 3036
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000BDD RID: 3037
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000BDE RID: 3038
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000BDF RID: 3039
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000BE0 RID: 3040
			public static string TyleTt = "tyle_tt";
		}
	}
}
