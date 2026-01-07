using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000057 RID: 87
	[Serializable]
	public class DmucKieudmuc : ActiveRecord<DmucKieudmuc>, IActiveRecord, IRecordBase
	{
		// Token: 0x060008A8 RID: 2216 RVA: 0x0001DE40 File Offset: 0x0001C040
		public DmucKieudmuc()
		{
			DmucKieudmuc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0001DE5F File Offset: 0x0001C05F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0001DE6C File Offset: 0x0001C06C
		public DmucKieudmuc(bool useDatabaseDefaults)
		{
			DmucKieudmuc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0001DE9E File Offset: 0x0001C09E
		public DmucKieudmuc(object keyID)
		{
			DmucKieudmuc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0001DEBE File Offset: 0x0001C0BE
		public DmucKieudmuc(string columnName, object columnValue)
		{
			DmucKieudmuc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0001DEDF File Offset: 0x0001C0DF
		protected static void SetSQLProps()
		{
			DmucKieudmuc.GetTableSchema();
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0001DEE8 File Offset: 0x0001C0E8
		public static Query CreateQuery()
		{
			return new Query(DmucKieudmuc.Schema);
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0001DF04 File Offset: 0x0001C104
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

		// Token: 0x060008B0 RID: 2224 RVA: 0x0001DF30 File Offset: 0x0001C130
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
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "dung_chung";
				tableColumn10.DataType = DbType.Byte;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "((1))";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				RecordBase<DmucKieudmuc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_kieudmuc", table);
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x0001E464 File Offset: 0x0001C664
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x0001E481 File Offset: 0x0001C681
		[Bindable(true)]
		[XmlAttribute("Id")]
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

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x0001E498 File Offset: 0x0001C698
		// (set) Token: 0x060008B4 RID: 2228 RVA: 0x0001E4B5 File Offset: 0x0001C6B5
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

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x0001E4C8 File Offset: 0x0001C6C8
		// (set) Token: 0x060008B6 RID: 2230 RVA: 0x0001E4E5 File Offset: 0x0001C6E5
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

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x0001E4F8 File Offset: 0x0001C6F8
		// (set) Token: 0x060008B8 RID: 2232 RVA: 0x0001E515 File Offset: 0x0001C715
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

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x0001E52C File Offset: 0x0001C72C
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x0001E549 File Offset: 0x0001C749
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

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x0001E55C File Offset: 0x0001C75C
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x0001E579 File Offset: 0x0001C779
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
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

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0001E58C File Offset: 0x0001C78C
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x0001E5A9 File Offset: 0x0001C7A9
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x0001E5C0 File Offset: 0x0001C7C0
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x0001E5DD File Offset: 0x0001C7DD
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

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0001E5F0 File Offset: 0x0001C7F0
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x0001E60D File Offset: 0x0001C80D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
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

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x0001E624 File Offset: 0x0001C824
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x0001E641 File Offset: 0x0001C841
		[Bindable(true)]
		[XmlAttribute("DungChung")]
		public byte? DungChung
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucKieudmuc.Columns.DungChung);
			}
			set
			{
				base.SetColumnValue(DmucKieudmuc.Columns.DungChung, value);
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0001E658 File Offset: 0x0001C858
		public static void Insert(string varMaLoai, string varTenLoai, byte varTrangThai, string varMotaThem, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, byte? varDungChung)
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
			dmucKieudmuc.DungChung = varDungChung;
			if (HttpContext.Current != null)
			{
				dmucKieudmuc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucKieudmuc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0001E6F8 File Offset: 0x0001C8F8
		public static void Update(int varId, string varMaLoai, string varTenLoai, byte varTrangThai, string varMotaThem, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, byte? varDungChung)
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
			dmucKieudmuc.DungChung = varDungChung;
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

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0001E7AC File Offset: 0x0001C9AC
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[0];
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x0001E7D0 File Offset: 0x0001C9D0
		public static TableSchema.TableColumn MaLoaiColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[1];
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x0001E7F4 File Offset: 0x0001C9F4
		public static TableSchema.TableColumn TenLoaiColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[2];
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x0001E818 File Offset: 0x0001CA18
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[3];
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x0001E83C File Offset: 0x0001CA3C
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[4];
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x0001E860 File Offset: 0x0001CA60
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[5];
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x0001E884 File Offset: 0x0001CA84
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[6];
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x0001E8A8 File Offset: 0x0001CAA8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[7];
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0001E8CC File Offset: 0x0001CACC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[8];
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x0001E8F0 File Offset: 0x0001CAF0
		public static TableSchema.TableColumn DungChungColumn
		{
			get
			{
				return DmucKieudmuc.Schema.Columns[9];
			}
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0001E914 File Offset: 0x0001CB14
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0001E92C File Offset: 0x0001CB2C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0001E944 File Offset: 0x0001CB44
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0001E94C File Offset: 0x0001CB4C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0001E955 File Offset: 0x0001CB55
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0001E95E File Offset: 0x0001CB5E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0001E968 File Offset: 0x0001CB68
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0001E980 File Offset: 0x0001CB80
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0001E998 File Offset: 0x0001CB98
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0001E9B0 File Offset: 0x0001CBB0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0001E9C8 File Offset: 0x0001CBC8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0001E9E0 File Offset: 0x0001CBE0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0001E9F7 File Offset: 0x0001CBF7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0001E9FF File Offset: 0x0001CBFF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0001EA07 File Offset: 0x0001CC07
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0001EA10 File Offset: 0x0001CC10
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0001EA28 File Offset: 0x0001CC28
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0001EA40 File Offset: 0x0001CC40
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0001EA58 File Offset: 0x0001CC58
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0001EA6F File Offset: 0x0001CC6F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0001EA7C File Offset: 0x0001CC7C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0001EA94 File Offset: 0x0001CC94
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0001EAAC File Offset: 0x0001CCAC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0001EAC4 File Offset: 0x0001CCC4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0001EADC File Offset: 0x0001CCDC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0001EAF4 File Offset: 0x0001CCF4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0001EB00 File Offset: 0x0001CD00
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0001EB17 File Offset: 0x0001CD17
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0001EB20 File Offset: 0x0001CD20
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0001EB2C File Offset: 0x0001CD2C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0001EB43 File Offset: 0x0001CD43
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0001EB4B File Offset: 0x0001CD4B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0001EB53 File Offset: 0x0001CD53
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0001EB5C File Offset: 0x0001CD5C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0001EB73 File Offset: 0x0001CD73
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0001EB7C File Offset: 0x0001CD7C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0001EB93 File Offset: 0x0001CD93
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0001EB9C File Offset: 0x0001CD9C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0001EBB4 File Offset: 0x0001CDB4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0001EBCC File Offset: 0x0001CDCC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000058 RID: 88
		public struct Columns
		{
			// Token: 0x04000212 RID: 530
			public static string Id = "ID";

			// Token: 0x04000213 RID: 531
			public static string MaLoai = "MA_LOAI";

			// Token: 0x04000214 RID: 532
			public static string TenLoai = "TEN_LOAI";

			// Token: 0x04000215 RID: 533
			public static string TrangThai = "TRANG_THAI";

			// Token: 0x04000216 RID: 534
			public static string MotaThem = "MOTA_THEM";

			// Token: 0x04000217 RID: 535
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x04000218 RID: 536
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x04000219 RID: 537
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x0400021A RID: 538
			public static string NgaySua = "NGAY_SUA";

			// Token: 0x0400021B RID: 539
			public static string DungChung = "dung_chung";
		}
	}
}
