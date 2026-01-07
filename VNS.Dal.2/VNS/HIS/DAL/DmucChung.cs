using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public class DmucChung : ActiveRecord<DmucChung>, IActiveRecord, IRecordBase
	{
		// Token: 0x060002DA RID: 730 RVA: 0x00009F34 File Offset: 0x00008134
		public DmucChung()
		{
			DmucChung.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00009F53 File Offset: 0x00008153
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00009F60 File Offset: 0x00008160
		public DmucChung(bool useDatabaseDefaults)
		{
			DmucChung.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00009F92 File Offset: 0x00008192
		public DmucChung(object keyID)
		{
			DmucChung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00009FB2 File Offset: 0x000081B2
		public DmucChung(string columnName, object columnValue)
		{
			DmucChung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00009FD3 File Offset: 0x000081D3
		protected static void SetSQLProps()
		{
			DmucChung.GetTableSchema();
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00009FDC File Offset: 0x000081DC
		public static Query CreateQuery()
		{
			return new Query(DmucChung.Schema);
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x00009FF8 File Offset: 0x000081F8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucChung>.BaseSchema == null)
				{
					DmucChung.SetSQLProps();
				}
				return RecordBase<DmucChung>.BaseSchema;
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000A024 File Offset: 0x00008224
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucChung>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_chung", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "MA";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 50;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "LOAI";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "TEN";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 1000;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "STT_HTHI";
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
				tableColumn5.ColumnName = "TRANG_THAI";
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
				tableColumn6.ColumnName = "TRANGTHAI_MACDINH";
				tableColumn6.DataType = DbType.Byte;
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
				tableColumn7.ColumnName = "VIET_TAT";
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
				tableColumn8.ColumnName = "MOTA_THEM";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 255;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "NGUOI_TAO";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 30;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "NGAY_TAO";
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
				tableColumn11.ColumnName = "NGUOI_SUA";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 30;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "NGAY_SUA";
				tableColumn12.DataType = DbType.DateTime;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				RecordBase<DmucChung>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_chung", table);
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000A654 File Offset: 0x00008854
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000A671 File Offset: 0x00008871
		[Bindable(true)]
		[XmlAttribute("Ma")]
		public string Ma
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.Ma);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.Ma, value);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000A684 File Offset: 0x00008884
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000A6A1 File Offset: 0x000088A1
		[Bindable(true)]
		[XmlAttribute("Loai")]
		public string Loai
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.Loai);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.Loai, value);
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000A6B4 File Offset: 0x000088B4
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000A6D1 File Offset: 0x000088D1
		[Bindable(true)]
		[XmlAttribute("Ten")]
		public string Ten
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.Ten);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.Ten, value);
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000A6E4 File Offset: 0x000088E4
		// (set) Token: 0x060002EA RID: 746 RVA: 0x0000A701 File Offset: 0x00008901
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public int SttHthi
		{
			get
			{
				return base.GetColumnValue<int>(DmucChung.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.SttHthi, value);
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0000A718 File Offset: 0x00008918
		// (set) Token: 0x060002EC RID: 748 RVA: 0x0000A735 File Offset: 0x00008935
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public int TrangThai
		{
			get
			{
				return base.GetColumnValue<int>(DmucChung.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000A74C File Offset: 0x0000894C
		// (set) Token: 0x060002EE RID: 750 RVA: 0x0000A769 File Offset: 0x00008969
		[Bindable(true)]
		[XmlAttribute("TrangthaiMacdinh")]
		public byte? TrangthaiMacdinh
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucChung.Columns.TrangthaiMacdinh);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.TrangthaiMacdinh, value);
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0000A780 File Offset: 0x00008980
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000A79D File Offset: 0x0000899D
		[XmlAttribute("VietTat")]
		[Bindable(true)]
		public string VietTat
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.VietTat);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.VietTat, value);
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000A7B0 File Offset: 0x000089B0
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x0000A7CD File Offset: 0x000089CD
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000A7E0 File Offset: 0x000089E0
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000A7FD File Offset: 0x000089FD
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000A810 File Offset: 0x00008A10
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000A82D File Offset: 0x00008A2D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucChung.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000A844 File Offset: 0x00008A44
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000A861 File Offset: 0x00008A61
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000A874 File Offset: 0x00008A74
		// (set) Token: 0x060002FA RID: 762 RVA: 0x0000A891 File Offset: 0x00008A91
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucChung.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.NgaySua, value);
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000A8A8 File Offset: 0x00008AA8
		public static void Insert(string varMa, string varLoai, string varTen, int varSttHthi, int varTrangThai, byte? varTrangthaiMacdinh, string varVietTat, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucChung dmucChung = new DmucChung();
			dmucChung.Ma = varMa;
			dmucChung.Loai = varLoai;
			dmucChung.Ten = varTen;
			dmucChung.SttHthi = varSttHthi;
			dmucChung.TrangThai = varTrangThai;
			dmucChung.TrangthaiMacdinh = varTrangthaiMacdinh;
			dmucChung.VietTat = varVietTat;
			dmucChung.MotaThem = varMotaThem;
			dmucChung.NguoiTao = varNguoiTao;
			dmucChung.NgayTao = varNgayTao;
			dmucChung.NguoiSua = varNguoiSua;
			dmucChung.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				dmucChung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucChung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000A964 File Offset: 0x00008B64
		public static void Update(string varMa, string varLoai, string varTen, int varSttHthi, int varTrangThai, byte? varTrangthaiMacdinh, string varVietTat, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucChung dmucChung = new DmucChung();
			dmucChung.Ma = varMa;
			dmucChung.Loai = varLoai;
			dmucChung.Ten = varTen;
			dmucChung.SttHthi = varSttHthi;
			dmucChung.TrangThai = varTrangThai;
			dmucChung.TrangthaiMacdinh = varTrangthaiMacdinh;
			dmucChung.VietTat = varVietTat;
			dmucChung.MotaThem = varMotaThem;
			dmucChung.NguoiTao = varNguoiTao;
			dmucChung.NgayTao = varNgayTao;
			dmucChung.NguoiSua = varNguoiSua;
			dmucChung.NgaySua = varNgaySua;
			dmucChung.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucChung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucChung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000AA28 File Offset: 0x00008C28
		public static TableSchema.TableColumn MaColumn
		{
			get
			{
				return DmucChung.Schema.Columns[0];
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000AA4C File Offset: 0x00008C4C
		public static TableSchema.TableColumn LoaiColumn
		{
			get
			{
				return DmucChung.Schema.Columns[1];
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000AA70 File Offset: 0x00008C70
		public static TableSchema.TableColumn TenColumn
		{
			get
			{
				return DmucChung.Schema.Columns[2];
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000AA94 File Offset: 0x00008C94
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucChung.Schema.Columns[3];
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000AAB8 File Offset: 0x00008CB8
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucChung.Schema.Columns[4];
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000302 RID: 770 RVA: 0x0000AADC File Offset: 0x00008CDC
		public static TableSchema.TableColumn TrangthaiMacdinhColumn
		{
			get
			{
				return DmucChung.Schema.Columns[5];
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000AB00 File Offset: 0x00008D00
		public static TableSchema.TableColumn VietTatColumn
		{
			get
			{
				return DmucChung.Schema.Columns[6];
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0000AB24 File Offset: 0x00008D24
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucChung.Schema.Columns[7];
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000AB48 File Offset: 0x00008D48
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucChung.Schema.Columns[8];
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000AB6C File Offset: 0x00008D6C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucChung.Schema.Columns[9];
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000AB90 File Offset: 0x00008D90
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucChung.Schema.Columns[10];
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000ABB4 File Offset: 0x00008DB4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucChung.Schema.Columns[11];
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000ABD8 File Offset: 0x00008DD8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000ABF0 File Offset: 0x00008DF0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000AC08 File Offset: 0x00008E08
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000AC10 File Offset: 0x00008E10
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000AC19 File Offset: 0x00008E19
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000AC22 File Offset: 0x00008E22
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000AC2C File Offset: 0x00008E2C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000AC44 File Offset: 0x00008E44
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000AC5C File Offset: 0x00008E5C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000AC74 File Offset: 0x00008E74
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000AC8C File Offset: 0x00008E8C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000ACA4 File Offset: 0x00008EA4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000ACBB File Offset: 0x00008EBB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000ACC3 File Offset: 0x00008EC3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000ACCB File Offset: 0x00008ECB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000ACD4 File Offset: 0x00008ED4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000ACEC File Offset: 0x00008EEC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000AD04 File Offset: 0x00008F04
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000AD1C File Offset: 0x00008F1C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000AD33 File Offset: 0x00008F33
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000AD40 File Offset: 0x00008F40
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000AD58 File Offset: 0x00008F58
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000AD70 File Offset: 0x00008F70
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000AD88 File Offset: 0x00008F88
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000ADA0 File Offset: 0x00008FA0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000ADB8 File Offset: 0x00008FB8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000ADC4 File Offset: 0x00008FC4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000ADDB File Offset: 0x00008FDB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000ADE4 File Offset: 0x00008FE4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000ADF0 File Offset: 0x00008FF0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000AE07 File Offset: 0x00009007
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000AE0F File Offset: 0x0000900F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000AE17 File Offset: 0x00009017
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000AE20 File Offset: 0x00009020
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000AE37 File Offset: 0x00009037
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000AE40 File Offset: 0x00009040
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000AE57 File Offset: 0x00009057
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000AE60 File Offset: 0x00009060
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000AE78 File Offset: 0x00009078
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000AE90 File Offset: 0x00009090
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000024 RID: 36
		public struct Columns
		{
			// Token: 0x0400011A RID: 282
			public static string Ma = "MA";

			// Token: 0x0400011B RID: 283
			public static string Loai = "LOAI";

			// Token: 0x0400011C RID: 284
			public static string Ten = "TEN";

			// Token: 0x0400011D RID: 285
			public static string SttHthi = "STT_HTHI";

			// Token: 0x0400011E RID: 286
			public static string TrangThai = "TRANG_THAI";

			// Token: 0x0400011F RID: 287
			public static string TrangthaiMacdinh = "TRANGTHAI_MACDINH";

			// Token: 0x04000120 RID: 288
			public static string VietTat = "VIET_TAT";

			// Token: 0x04000121 RID: 289
			public static string MotaThem = "MOTA_THEM";

			// Token: 0x04000122 RID: 290
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x04000123 RID: 291
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x04000124 RID: 292
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x04000125 RID: 293
			public static string NgaySua = "NGAY_SUA";
		}
	}
}
