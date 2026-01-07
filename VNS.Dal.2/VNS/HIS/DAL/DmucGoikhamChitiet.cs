using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public class DmucGoikhamChitiet : ActiveRecord<DmucGoikhamChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000767 RID: 1895 RVA: 0x00019C7C File Offset: 0x00017E7C
		public DmucGoikhamChitiet()
		{
			DmucGoikhamChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00019C9B File Offset: 0x00017E9B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00019CA8 File Offset: 0x00017EA8
		public DmucGoikhamChitiet(bool useDatabaseDefaults)
		{
			DmucGoikhamChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00019CDA File Offset: 0x00017EDA
		public DmucGoikhamChitiet(object keyID)
		{
			DmucGoikhamChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00019CFA File Offset: 0x00017EFA
		public DmucGoikhamChitiet(string columnName, object columnValue)
		{
			DmucGoikhamChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00019D1B File Offset: 0x00017F1B
		protected static void SetSQLProps()
		{
			DmucGoikhamChitiet.GetTableSchema();
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00019D24 File Offset: 0x00017F24
		public static Query CreateQuery()
		{
			return new Query(DmucGoikhamChitiet.Schema);
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00019D40 File Offset: 0x00017F40
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucGoikhamChitiet>.BaseSchema == null)
				{
					DmucGoikhamChitiet.SetSQLProps();
				}
				return RecordBase<DmucGoikhamChitiet>.BaseSchema;
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00019D6C File Offset: 0x00017F6C
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucGoikhamChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_goikham_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitiet";
				tableColumn.DataType = DbType.Int32;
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
				tableColumn2.ColumnName = "id_goi";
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
				tableColumn3.ColumnName = "id_dichvu";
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
				tableColumn4.ColumnName = "id_chitietdichvu";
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
				tableColumn5.ColumnName = "so_luong";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "kieu_chitiet";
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
				tableColumn7.ColumnName = "tu_tuc";
				tableColumn7.DataType = DbType.Byte;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "nguoi_tao";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 30;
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
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "nguoi_sua";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 30;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ngay_sua";
				tableColumn11.DataType = DbType.DateTime;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				RecordBase<DmucGoikhamChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_goikham_chitiet", table);
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x0001A314 File Offset: 0x00018514
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x0001A331 File Offset: 0x00018531
		[XmlAttribute("IdChitiet")]
		[Bindable(true)]
		public int IdChitiet
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikhamChitiet.Columns.IdChitiet);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.IdChitiet, value);
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x0001A348 File Offset: 0x00018548
		// (set) Token: 0x06000773 RID: 1907 RVA: 0x0001A365 File Offset: 0x00018565
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
		public int IdGoi
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikhamChitiet.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.IdGoi, value);
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x0001A37C File Offset: 0x0001857C
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x0001A399 File Offset: 0x00018599
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public int IdDichvu
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikhamChitiet.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.IdDichvu, value);
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x0001A3B0 File Offset: 0x000185B0
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x0001A3CD File Offset: 0x000185CD
		[Bindable(true)]
		[XmlAttribute("IdChitietdichvu")]
		public int IdChitietdichvu
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikhamChitiet.Columns.IdChitietdichvu);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.IdChitietdichvu, value);
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x0001A3E4 File Offset: 0x000185E4
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x0001A401 File Offset: 0x00018601
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikhamChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x0001A418 File Offset: 0x00018618
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x0001A435 File Offset: 0x00018635
		[XmlAttribute("KieuChitiet")]
		[Bindable(true)]
		public byte KieuChitiet
		{
			get
			{
				return base.GetColumnValue<byte>(DmucGoikhamChitiet.Columns.KieuChitiet);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.KieuChitiet, value);
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x0001A44C File Offset: 0x0001864C
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x0001A469 File Offset: 0x00018669
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte TuTuc
		{
			get
			{
				return base.GetColumnValue<byte>(DmucGoikhamChitiet.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.TuTuc, value);
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x0001A480 File Offset: 0x00018680
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x0001A49D File Offset: 0x0001869D
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikhamChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x0001A4B0 File Offset: 0x000186B0
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x0001A4CD File Offset: 0x000186CD
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(DmucGoikhamChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x0001A4E4 File Offset: 0x000186E4
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x0001A501 File Offset: 0x00018701
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikhamChitiet.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x0001A514 File Offset: 0x00018714
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x0001A531 File Offset: 0x00018731
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucGoikhamChitiet.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.NgaySua, value);
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0001A548 File Offset: 0x00018748
		public static void Insert(int varIdGoi, int varIdDichvu, int varIdChitietdichvu, int varSoLuong, byte varKieuChitiet, byte varTuTuc, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucGoikhamChitiet dmucGoikhamChitiet = new DmucGoikhamChitiet();
			dmucGoikhamChitiet.IdGoi = varIdGoi;
			dmucGoikhamChitiet.IdDichvu = varIdDichvu;
			dmucGoikhamChitiet.IdChitietdichvu = varIdChitietdichvu;
			dmucGoikhamChitiet.SoLuong = varSoLuong;
			dmucGoikhamChitiet.KieuChitiet = varKieuChitiet;
			dmucGoikhamChitiet.TuTuc = varTuTuc;
			dmucGoikhamChitiet.NguoiTao = varNguoiTao;
			dmucGoikhamChitiet.NgayTao = varNgayTao;
			dmucGoikhamChitiet.NguoiSua = varNguoiSua;
			dmucGoikhamChitiet.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				dmucGoikhamChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucGoikhamChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x0001A5F4 File Offset: 0x000187F4
		public static void Update(int varIdChitiet, int varIdGoi, int varIdDichvu, int varIdChitietdichvu, int varSoLuong, byte varKieuChitiet, byte varTuTuc, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucGoikhamChitiet dmucGoikhamChitiet = new DmucGoikhamChitiet();
			dmucGoikhamChitiet.IdChitiet = varIdChitiet;
			dmucGoikhamChitiet.IdGoi = varIdGoi;
			dmucGoikhamChitiet.IdDichvu = varIdDichvu;
			dmucGoikhamChitiet.IdChitietdichvu = varIdChitietdichvu;
			dmucGoikhamChitiet.SoLuong = varSoLuong;
			dmucGoikhamChitiet.KieuChitiet = varKieuChitiet;
			dmucGoikhamChitiet.TuTuc = varTuTuc;
			dmucGoikhamChitiet.NguoiTao = varNguoiTao;
			dmucGoikhamChitiet.NgayTao = varNgayTao;
			dmucGoikhamChitiet.NguoiSua = varNguoiSua;
			dmucGoikhamChitiet.NgaySua = varNgaySua;
			dmucGoikhamChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucGoikhamChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucGoikhamChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x0001A6B0 File Offset: 0x000188B0
		public static TableSchema.TableColumn IdChitietColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x0001A6D4 File Offset: 0x000188D4
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x0001A6F8 File Offset: 0x000188F8
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x0001A71C File Offset: 0x0001891C
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x0001A740 File Offset: 0x00018940
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x0001A764 File Offset: 0x00018964
		public static TableSchema.TableColumn KieuChitietColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x0001A788 File Offset: 0x00018988
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x0001A7AC File Offset: 0x000189AC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0001A7D0 File Offset: 0x000189D0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x0001A7F4 File Offset: 0x000189F4
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x0001A818 File Offset: 0x00018A18
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0001A83C File Offset: 0x00018A3C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0001A854 File Offset: 0x00018A54
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x0001A86C File Offset: 0x00018A6C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0001A874 File Offset: 0x00018A74
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0001A87D File Offset: 0x00018A7D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0001A886 File Offset: 0x00018A86
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0001A890 File Offset: 0x00018A90
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0001A8A8 File Offset: 0x00018AA8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0001A8C0 File Offset: 0x00018AC0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0001A8D8 File Offset: 0x00018AD8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0001A8F0 File Offset: 0x00018AF0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0001A908 File Offset: 0x00018B08
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0001A91F File Offset: 0x00018B1F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0001A927 File Offset: 0x00018B27
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0001A92F File Offset: 0x00018B2F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0001A938 File Offset: 0x00018B38
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0001A950 File Offset: 0x00018B50
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0001A968 File Offset: 0x00018B68
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0001A980 File Offset: 0x00018B80
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0001A997 File Offset: 0x00018B97
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0001A9A4 File Offset: 0x00018BA4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0001A9BC File Offset: 0x00018BBC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0001A9D4 File Offset: 0x00018BD4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0001A9EC File Offset: 0x00018BEC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0001AA04 File Offset: 0x00018C04
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0001AA1C File Offset: 0x00018C1C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x0001AA28 File Offset: 0x00018C28
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0001AA3F File Offset: 0x00018C3F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0001AA48 File Offset: 0x00018C48
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0001AA54 File Offset: 0x00018C54
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0001AA6B File Offset: 0x00018C6B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0001AA73 File Offset: 0x00018C73
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x0001AA7B File Offset: 0x00018C7B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x0001AA84 File Offset: 0x00018C84
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0001AA9B File Offset: 0x00018C9B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0001AAA4 File Offset: 0x00018CA4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0001AABB File Offset: 0x00018CBB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x0001AAC4 File Offset: 0x00018CC4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0001AADC File Offset: 0x00018CDC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0001AAF4 File Offset: 0x00018CF4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200004B RID: 75
		public struct Columns
		{
			// Token: 0x040001E1 RID: 481
			public static string IdChitiet = "id_chitiet";

			// Token: 0x040001E2 RID: 482
			public static string IdGoi = "id_goi";

			// Token: 0x040001E3 RID: 483
			public static string IdDichvu = "id_dichvu";

			// Token: 0x040001E4 RID: 484
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x040001E5 RID: 485
			public static string SoLuong = "so_luong";

			// Token: 0x040001E6 RID: 486
			public static string KieuChitiet = "kieu_chitiet";

			// Token: 0x040001E7 RID: 487
			public static string TuTuc = "tu_tuc";

			// Token: 0x040001E8 RID: 488
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040001E9 RID: 489
			public static string NgayTao = "ngay_tao";

			// Token: 0x040001EA RID: 490
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040001EB RID: 491
			public static string NgaySua = "ngay_sua";
		}
	}
}
