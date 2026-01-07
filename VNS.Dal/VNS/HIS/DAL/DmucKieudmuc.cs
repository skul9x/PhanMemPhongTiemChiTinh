using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public class DmucKieudmuc : ActiveRecord<DmucKieudmuc>, IActiveRecord, IRecordBase
	{
		// Token: 0x060006C8 RID: 1736 RVA: 0x00017D68 File Offset: 0x00015F68
		public DmucKieudmuc()
		{
			DmucKieudmuc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00017D87 File Offset: 0x00015F87
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00017D94 File Offset: 0x00015F94
		public DmucKieudmuc(bool useDatabaseDefaults)
		{
			DmucKieudmuc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00017DC6 File Offset: 0x00015FC6
		public DmucKieudmuc(object keyID)
		{
			DmucKieudmuc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00017DE6 File Offset: 0x00015FE6
		public DmucKieudmuc(string columnName, object columnValue)
		{
			DmucKieudmuc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00017E07 File Offset: 0x00016007
		protected static void SetSQLProps()
		{
			DmucKieudmuc.GetTableSchema();
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00017E10 File Offset: 0x00016010
		public static Query CreateQuery()
		{
			return new Query(DmucKieudmuc.Schema);
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x00017E2C File Offset: 0x0001602C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucKieudmuc>.BaseSchema == null)
				{
					DmucKieudmuc.SetSQLProps();
				}
				return RecordBase<DmucKieudmuc>.BaseSchema;
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00017E58 File Offset: 0x00016058
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucKieudmuc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_kieudmuc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ID";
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
				tableColumn2.ColumnName = "MA_LOAI";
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
				tableColumn3.ColumnName = "TEN_LOAI";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 255;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "TRANG_THAI";
				tableColumn4.DataType = DbType.Byte;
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
				tableColumn5.ColumnName = "MOTA_THEM";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 255;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "NGUOI_TAO";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 30;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "NGAY_TAO";
				tableColumn7.DataType = DbType.DateTime;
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
				tableColumn8.ColumnName = "NGUOI_SUA";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 30;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "NGAY_SUA";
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
				RecordBase<DmucKieudmuc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_kieudmuc", table);
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00018310 File Offset: 0x00016510
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x0001832D File Offset: 0x0001652D
		[XmlAttribute("Id")]
		[Bindable(true)]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(DmucKieudmuc.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DmucKieudmuc.Columns.Id, value);
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00018344 File Offset: 0x00016544
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x00018361 File Offset: 0x00016561
		[Bindable(true)]
		[XmlAttribute("MaLoai")]
		public string MaLoai
		{
			get
			{
				return base.GetColumnValue<string>(DmucKieudmuc.Columns.MaLoai);
			}
			set
			{
				base.SetColumnValue(DmucKieudmuc.Columns.MaLoai, value);
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00018374 File Offset: 0x00016574
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00018391 File Offset: 0x00016591
		[XmlAttribute("TenLoai")]
		[Bindable(true)]
		public string TenLoai
		{
			get
			{
				return base.GetColumnValue<string>(DmucKieudmuc.Columns.TenLoai);
			}
			set
			{
				base.SetColumnValue(DmucKieudmuc.Columns.TenLoai, value);
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x000183A4 File Offset: 0x000165A4
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x000183C1 File Offset: 0x000165C1
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(DmucKieudmuc.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(DmucKieudmuc.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x000183D8 File Offset: 0x000165D8
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x000183F5 File Offset: 0x000165F5
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucKieudmuc.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucKieudmuc.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00018408 File Offset: 0x00016608
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x00018425 File Offset: 0x00016625
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucKieudmuc.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucKieudmuc.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00018438 File Offset: 0x00016638
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x00018455 File Offset: 0x00016655
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(DmucKieudmuc.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucKieudmuc.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x0001846C File Offset: 0x0001666C
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x00018489 File Offset: 0x00016689
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucKieudmuc.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucKieudmuc.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x0001849C File Offset: 0x0001669C
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x000184B9 File Offset: 0x000166B9
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucKieudmuc.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucKieudmuc.Columns.NgaySua, value);
			}
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x000184D0 File Offset: 0x000166D0
		public static void Insert(string varMaLoai, string varTenLoai, byte varTrangThai, string varMotaThem, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucKieudmuc dmucKieudmuc = new DmucKieudmuc();
			dmucKieudmuc.MaLoai = varMaLoai;
			dmucKieudmuc.TenLoai = varTenLoai;
			dmucKieudmuc.TrangThai = varTrangThai;
			dmucKieudmuc.MotaThem = varMotaThem;
			dmucKieudmuc.NguoiTao = varNguoiTao;
			dmucKieudmuc.NgayTao = varNgayTao;
			dmucKieudmuc.NguoiSua = varNguoiSua;
			dmucKieudmuc.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				dmucKieudmuc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucKieudmuc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00018568 File Offset: 0x00016768
		public static void Update(int varId, string varMaLoai, string varTenLoai, byte varTrangThai, string varMotaThem, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucKieudmuc dmucKieudmuc = new DmucKieudmuc();
			dmucKieudmuc.Id = varId;
			dmucKieudmuc.MaLoai = varMaLoai;
			dmucKieudmuc.TenLoai = varTenLoai;
			dmucKieudmuc.TrangThai = varTrangThai;
			dmucKieudmuc.MotaThem = varMotaThem;
			dmucKieudmuc.NguoiTao = varNguoiTao;
			dmucKieudmuc.NgayTao = varNgayTao;
			dmucKieudmuc.NguoiSua = varNguoiSua;
			dmucKieudmuc.NgaySua = varNgaySua;
			dmucKieudmuc.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucKieudmuc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucKieudmuc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00018610 File Offset: 0x00016810
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[0];
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00018634 File Offset: 0x00016834
		public static TableSchema.TableColumn MaLoaiColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[1];
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00018658 File Offset: 0x00016858
		public static TableSchema.TableColumn TenLoaiColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[2];
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x0001867C File Offset: 0x0001687C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[3];
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x000186A0 File Offset: 0x000168A0
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[4];
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x000186C4 File Offset: 0x000168C4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[5];
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x000186E8 File Offset: 0x000168E8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[6];
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x0001870C File Offset: 0x0001690C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[7];
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x00018730 File Offset: 0x00016930
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[8];
			}
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00018754 File Offset: 0x00016954
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0001876C File Offset: 0x0001696C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00018784 File Offset: 0x00016984
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0001878C File Offset: 0x0001698C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00018795 File Offset: 0x00016995
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0001879E File Offset: 0x0001699E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x000187A8 File Offset: 0x000169A8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x000187C0 File Offset: 0x000169C0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x000187D8 File Offset: 0x000169D8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x000187F0 File Offset: 0x000169F0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00018808 File Offset: 0x00016A08
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00018820 File Offset: 0x00016A20
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00018837 File Offset: 0x00016A37
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0001883F File Offset: 0x00016A3F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00018847 File Offset: 0x00016A47
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00018850 File Offset: 0x00016A50
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00018868 File Offset: 0x00016A68
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00018880 File Offset: 0x00016A80
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00018898 File Offset: 0x00016A98
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000188AF File Offset: 0x00016AAF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x000188BC File Offset: 0x00016ABC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x000188D4 File Offset: 0x00016AD4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x000188EC File Offset: 0x00016AEC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00018904 File Offset: 0x00016B04
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0001891C File Offset: 0x00016B1C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00018934 File Offset: 0x00016B34
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00018940 File Offset: 0x00016B40
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00018957 File Offset: 0x00016B57
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00018960 File Offset: 0x00016B60
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0001896C File Offset: 0x00016B6C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00018983 File Offset: 0x00016B83
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0001898B File Offset: 0x00016B8B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00018993 File Offset: 0x00016B93
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0001899C File Offset: 0x00016B9C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x000189B3 File Offset: 0x00016BB3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000189BC File Offset: 0x00016BBC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x000189D3 File Offset: 0x00016BD3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x000189DC File Offset: 0x00016BDC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000189F4 File Offset: 0x00016BF4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00018A0C File Offset: 0x00016C0C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000048 RID: 72
		public struct Columns
		{
			// Token: 0x04000198 RID: 408
			public static string Id = "ID";

			// Token: 0x04000199 RID: 409
			public static string MaLoai = "MA_LOAI";

			// Token: 0x0400019A RID: 410
			public static string TenLoai = "TEN_LOAI";

			// Token: 0x0400019B RID: 411
			public static string TrangThai = "TRANG_THAI";

			// Token: 0x0400019C RID: 412
			public static string MotaThem = "MOTA_THEM";

			// Token: 0x0400019D RID: 413
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x0400019E RID: 414
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x0400019F RID: 415
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x040001A0 RID: 416
			public static string NgaySua = "NGAY_SUA";
		}
	}
}
