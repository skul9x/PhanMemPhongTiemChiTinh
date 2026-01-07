using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001EC RID: 492
	[Serializable]
	public class TThethuoc : ActiveRecord<TThethuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003A15 RID: 14869 RVA: 0x000E1768 File Offset: 0x000DF968
		public TThethuoc()
		{
			TThethuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003A16 RID: 14870 RVA: 0x000E1787 File Offset: 0x000DF987
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003A17 RID: 14871 RVA: 0x000E1794 File Offset: 0x000DF994
		public TThethuoc(bool useDatabaseDefaults)
		{
			TThethuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003A18 RID: 14872 RVA: 0x000E17C6 File Offset: 0x000DF9C6
		public TThethuoc(object keyID)
		{
			TThethuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003A19 RID: 14873 RVA: 0x000E17E6 File Offset: 0x000DF9E6
		public TThethuoc(string columnName, object columnValue)
		{
			TThethuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003A1A RID: 14874 RVA: 0x000E1807 File Offset: 0x000DFA07
		protected static void SetSQLProps()
		{
			TThethuoc.GetTableSchema();
		}

		// Token: 0x06003A1B RID: 14875 RVA: 0x000E1810 File Offset: 0x000DFA10
		public static Query CreateQuery()
		{
			return new Query(TThethuoc.Schema);
		}

		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x06003A1C RID: 14876 RVA: 0x000E182C File Offset: 0x000DFA2C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TThethuoc>.BaseSchema == null)
				{
					TThethuoc.SetSQLProps();
				}
				return RecordBase<TThethuoc>.BaseSchema;
			}
		}

		// Token: 0x06003A1D RID: 14877 RVA: 0x000E1858 File Offset: 0x000DFA58
		private static void GetTableSchema()
		{
			if (!RecordBase<TThethuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_thethuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_thuoc";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_kho";
				tableColumn2.DataType = DbType.Int16;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ngay_hethan";
				tableColumn3.DataType = DbType.DateTime;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "don_gia";
				tableColumn4.DataType = DbType.Currency;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = true;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ngay";
				tableColumn5.DataType = DbType.DateTime;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = true;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ton_daungay";
				tableColumn6.DataType = DbType.Int32;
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
				tableColumn7.ColumnName = "nhap";
				tableColumn7.DataType = DbType.Int32;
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
				tableColumn8.ColumnName = "xuat";
				tableColumn8.DataType = DbType.Int32;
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
				tableColumn9.ColumnName = "nhapchot";
				tableColumn9.DataType = DbType.Int32;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "((0))";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "xuatchot";
				tableColumn10.DataType = DbType.Int32;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "((0))";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				RecordBase<TThethuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_thethuoc", table);
			}
		}

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x06003A1E RID: 14878 RVA: 0x000E1D84 File Offset: 0x000DFF84
		// (set) Token: 0x06003A1F RID: 14879 RVA: 0x000E1DA1 File Offset: 0x000DFFA1
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public long IdThuoc
		{
			get
			{
				return base.GetColumnValue<long>(TThethuoc.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.IdThuoc, value);
			}
		}

		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x06003A20 RID: 14880 RVA: 0x000E1DB8 File Offset: 0x000DFFB8
		// (set) Token: 0x06003A21 RID: 14881 RVA: 0x000E1DD5 File Offset: 0x000DFFD5
		[Bindable(true)]
		[XmlAttribute("IdKho")]
		public short IdKho
		{
			get
			{
				return base.GetColumnValue<short>(TThethuoc.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.IdKho, value);
			}
		}

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x06003A22 RID: 14882 RVA: 0x000E1DEC File Offset: 0x000DFFEC
		// (set) Token: 0x06003A23 RID: 14883 RVA: 0x000E1E09 File Offset: 0x000E0009
		[XmlAttribute("NgayHethan")]
		[Bindable(true)]
		public DateTime NgayHethan
		{
			get
			{
				return base.GetColumnValue<DateTime>(TThethuoc.Columns.NgayHethan);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.NgayHethan, value);
			}
		}

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x06003A24 RID: 14884 RVA: 0x000E1E20 File Offset: 0x000E0020
		// (set) Token: 0x06003A25 RID: 14885 RVA: 0x000E1E3D File Offset: 0x000E003D
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(TThethuoc.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.DonGia, value);
			}
		}

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x06003A26 RID: 14886 RVA: 0x000E1E54 File Offset: 0x000E0054
		// (set) Token: 0x06003A27 RID: 14887 RVA: 0x000E1E71 File Offset: 0x000E0071
		[XmlAttribute("Ngay")]
		[Bindable(true)]
		public DateTime Ngay
		{
			get
			{
				return base.GetColumnValue<DateTime>(TThethuoc.Columns.Ngay);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.Ngay, value);
			}
		}

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x06003A28 RID: 14888 RVA: 0x000E1E88 File Offset: 0x000E0088
		// (set) Token: 0x06003A29 RID: 14889 RVA: 0x000E1EA5 File Offset: 0x000E00A5
		[XmlAttribute("TonDaungay")]
		[Bindable(true)]
		public int TonDaungay
		{
			get
			{
				return base.GetColumnValue<int>(TThethuoc.Columns.TonDaungay);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.TonDaungay, value);
			}
		}

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x06003A2A RID: 14890 RVA: 0x000E1EBC File Offset: 0x000E00BC
		// (set) Token: 0x06003A2B RID: 14891 RVA: 0x000E1ED9 File Offset: 0x000E00D9
		[Bindable(true)]
		[XmlAttribute("Nhap")]
		public int Nhap
		{
			get
			{
				return base.GetColumnValue<int>(TThethuoc.Columns.Nhap);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.Nhap, value);
			}
		}

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x06003A2C RID: 14892 RVA: 0x000E1EF0 File Offset: 0x000E00F0
		// (set) Token: 0x06003A2D RID: 14893 RVA: 0x000E1F0D File Offset: 0x000E010D
		[XmlAttribute("Xuat")]
		[Bindable(true)]
		public int Xuat
		{
			get
			{
				return base.GetColumnValue<int>(TThethuoc.Columns.Xuat);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.Xuat, value);
			}
		}

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x06003A2E RID: 14894 RVA: 0x000E1F24 File Offset: 0x000E0124
		// (set) Token: 0x06003A2F RID: 14895 RVA: 0x000E1F41 File Offset: 0x000E0141
		[Bindable(true)]
		[XmlAttribute("Nhapchot")]
		public int? Nhapchot
		{
			get
			{
				return base.GetColumnValue<int?>(TThethuoc.Columns.Nhapchot);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.Nhapchot, value);
			}
		}

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x06003A30 RID: 14896 RVA: 0x000E1F58 File Offset: 0x000E0158
		// (set) Token: 0x06003A31 RID: 14897 RVA: 0x000E1F75 File Offset: 0x000E0175
		[Bindable(true)]
		[XmlAttribute("Xuatchot")]
		public int? Xuatchot
		{
			get
			{
				return base.GetColumnValue<int?>(TThethuoc.Columns.Xuatchot);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.Xuatchot, value);
			}
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x000E1F8C File Offset: 0x000E018C
		public static void Insert(long varIdThuoc, short varIdKho, DateTime varNgayHethan, decimal varDonGia, DateTime varNgay, int varTonDaungay, int varNhap, int varXuat, int? varNhapchot, int? varXuatchot)
		{
			TThethuoc tthethuoc = new TThethuoc();
			tthethuoc.IdThuoc = varIdThuoc;
			tthethuoc.IdKho = varIdKho;
			tthethuoc.NgayHethan = varNgayHethan;
			tthethuoc.DonGia = varDonGia;
			tthethuoc.Ngay = varNgay;
			tthethuoc.TonDaungay = varTonDaungay;
			tthethuoc.Nhap = varNhap;
			tthethuoc.Xuat = varXuat;
			tthethuoc.Nhapchot = varNhapchot;
			tthethuoc.Xuatchot = varXuatchot;
			if (HttpContext.Current != null)
			{
				tthethuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthethuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003A33 RID: 14899 RVA: 0x000E2038 File Offset: 0x000E0238
		public static void Update(long varIdThuoc, short varIdKho, DateTime varNgayHethan, decimal varDonGia, DateTime varNgay, int varTonDaungay, int varNhap, int varXuat, int? varNhapchot, int? varXuatchot)
		{
			TThethuoc tthethuoc = new TThethuoc();
			tthethuoc.IdThuoc = varIdThuoc;
			tthethuoc.IdKho = varIdKho;
			tthethuoc.NgayHethan = varNgayHethan;
			tthethuoc.DonGia = varDonGia;
			tthethuoc.Ngay = varNgay;
			tthethuoc.TonDaungay = varTonDaungay;
			tthethuoc.Nhap = varNhap;
			tthethuoc.Xuat = varXuat;
			tthethuoc.Nhapchot = varNhapchot;
			tthethuoc.Xuatchot = varXuatchot;
			tthethuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				tthethuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthethuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x06003A34 RID: 14900 RVA: 0x000E20EC File Offset: 0x000E02EC
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[0];
			}
		}

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x06003A35 RID: 14901 RVA: 0x000E2110 File Offset: 0x000E0310
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[1];
			}
		}

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x06003A36 RID: 14902 RVA: 0x000E2134 File Offset: 0x000E0334
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[2];
			}
		}

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x06003A37 RID: 14903 RVA: 0x000E2158 File Offset: 0x000E0358
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[3];
			}
		}

		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x06003A38 RID: 14904 RVA: 0x000E217C File Offset: 0x000E037C
		public static TableSchema.TableColumn NgayColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[4];
			}
		}

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x06003A39 RID: 14905 RVA: 0x000E21A0 File Offset: 0x000E03A0
		public static TableSchema.TableColumn TonDaungayColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[5];
			}
		}

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x06003A3A RID: 14906 RVA: 0x000E21C4 File Offset: 0x000E03C4
		public static TableSchema.TableColumn NhapColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[6];
			}
		}

		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x06003A3B RID: 14907 RVA: 0x000E21E8 File Offset: 0x000E03E8
		public static TableSchema.TableColumn XuatColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[7];
			}
		}

		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x06003A3C RID: 14908 RVA: 0x000E220C File Offset: 0x000E040C
		public static TableSchema.TableColumn NhapchotColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[8];
			}
		}

		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x06003A3D RID: 14909 RVA: 0x000E2230 File Offset: 0x000E0430
		public static TableSchema.TableColumn XuatchotColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[9];
			}
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x000E2254 File Offset: 0x000E0454
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003A3F RID: 14911 RVA: 0x000E226C File Offset: 0x000E046C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003A40 RID: 14912 RVA: 0x000E2284 File Offset: 0x000E0484
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003A41 RID: 14913 RVA: 0x000E228C File Offset: 0x000E048C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003A42 RID: 14914 RVA: 0x000E2295 File Offset: 0x000E0495
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003A43 RID: 14915 RVA: 0x000E229E File Offset: 0x000E049E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x000E22A8 File Offset: 0x000E04A8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x000E22C0 File Offset: 0x000E04C0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x000E22D8 File Offset: 0x000E04D8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x000E22F0 File Offset: 0x000E04F0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x000E2308 File Offset: 0x000E0508
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x000E2320 File Offset: 0x000E0520
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003A4A RID: 14922 RVA: 0x000E2337 File Offset: 0x000E0537
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003A4B RID: 14923 RVA: 0x000E233F File Offset: 0x000E053F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003A4C RID: 14924 RVA: 0x000E2347 File Offset: 0x000E0547
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003A4D RID: 14925 RVA: 0x000E2350 File Offset: 0x000E0550
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003A4E RID: 14926 RVA: 0x000E2368 File Offset: 0x000E0568
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003A4F RID: 14927 RVA: 0x000E2380 File Offset: 0x000E0580
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003A50 RID: 14928 RVA: 0x000E2398 File Offset: 0x000E0598
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003A51 RID: 14929 RVA: 0x000E23AF File Offset: 0x000E05AF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x000E23BC File Offset: 0x000E05BC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003A53 RID: 14931 RVA: 0x000E23D4 File Offset: 0x000E05D4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003A54 RID: 14932 RVA: 0x000E23EC File Offset: 0x000E05EC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003A55 RID: 14933 RVA: 0x000E2404 File Offset: 0x000E0604
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003A56 RID: 14934 RVA: 0x000E241C File Offset: 0x000E061C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003A57 RID: 14935 RVA: 0x000E2434 File Offset: 0x000E0634
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003A58 RID: 14936 RVA: 0x000E2440 File Offset: 0x000E0640
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003A59 RID: 14937 RVA: 0x000E2457 File Offset: 0x000E0657
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003A5A RID: 14938 RVA: 0x000E2460 File Offset: 0x000E0660
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003A5B RID: 14939 RVA: 0x000E246C File Offset: 0x000E066C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003A5C RID: 14940 RVA: 0x000E2483 File Offset: 0x000E0683
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x000E248B File Offset: 0x000E068B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003A5E RID: 14942 RVA: 0x000E2493 File Offset: 0x000E0693
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003A5F RID: 14943 RVA: 0x000E249C File Offset: 0x000E069C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003A60 RID: 14944 RVA: 0x000E24B3 File Offset: 0x000E06B3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003A61 RID: 14945 RVA: 0x000E24BC File Offset: 0x000E06BC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003A62 RID: 14946 RVA: 0x000E24D3 File Offset: 0x000E06D3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003A63 RID: 14947 RVA: 0x000E24DC File Offset: 0x000E06DC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003A64 RID: 14948 RVA: 0x000E24F4 File Offset: 0x000E06F4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003A65 RID: 14949 RVA: 0x000E250C File Offset: 0x000E070C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001ED RID: 493
		public struct Columns
		{
			// Token: 0x04000A4E RID: 2638
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000A4F RID: 2639
			public static string IdKho = "id_kho";

			// Token: 0x04000A50 RID: 2640
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000A51 RID: 2641
			public static string DonGia = "don_gia";

			// Token: 0x04000A52 RID: 2642
			public static string Ngay = "ngay";

			// Token: 0x04000A53 RID: 2643
			public static string TonDaungay = "ton_daungay";

			// Token: 0x04000A54 RID: 2644
			public static string Nhap = "nhap";

			// Token: 0x04000A55 RID: 2645
			public static string Xuat = "xuat";

			// Token: 0x04000A56 RID: 2646
			public static string Nhapchot = "nhapchot";

			// Token: 0x04000A57 RID: 2647
			public static string Xuatchot = "xuatchot";
		}
	}
}
