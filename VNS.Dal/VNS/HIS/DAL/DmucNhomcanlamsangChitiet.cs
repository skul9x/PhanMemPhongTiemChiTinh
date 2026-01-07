using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200005A RID: 90
	[Serializable]
	public class DmucNhomcanlamsangChitiet : ActiveRecord<DmucNhomcanlamsangChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600089F RID: 2207 RVA: 0x0001D718 File Offset: 0x0001B918
		public DmucNhomcanlamsangChitiet()
		{
			DmucNhomcanlamsangChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0001D737 File Offset: 0x0001B937
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0001D744 File Offset: 0x0001B944
		public DmucNhomcanlamsangChitiet(bool useDatabaseDefaults)
		{
			DmucNhomcanlamsangChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0001D776 File Offset: 0x0001B976
		public DmucNhomcanlamsangChitiet(object keyID)
		{
			DmucNhomcanlamsangChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0001D796 File Offset: 0x0001B996
		public DmucNhomcanlamsangChitiet(string columnName, object columnValue)
		{
			DmucNhomcanlamsangChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0001D7B7 File Offset: 0x0001B9B7
		protected static void SetSQLProps()
		{
			DmucNhomcanlamsangChitiet.GetTableSchema();
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0001D7C0 File Offset: 0x0001B9C0
		public static Query CreateQuery()
		{
			return new Query(DmucNhomcanlamsangChitiet.Schema);
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x0001D7DC File Offset: 0x0001B9DC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucNhomcanlamsangChitiet>.BaseSchema == null)
				{
					DmucNhomcanlamsangChitiet.SetSQLProps();
				}
				return RecordBase<DmucNhomcanlamsangChitiet>.BaseSchema;
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0001D808 File Offset: 0x0001BA08
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucNhomcanlamsangChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_nhomcanlamsang_chitiet", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "id_nhom";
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
				tableColumn5.DefaultSetting = "((1))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "nguoi_tao";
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
				tableColumn7.ColumnName = "ngay_tao";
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
				RecordBase<DmucNhomcanlamsangChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_nhomcanlamsang_chitiet", table);
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x0001DBC0 File Offset: 0x0001BDC0
		// (set) Token: 0x060008A9 RID: 2217 RVA: 0x0001DBDD File Offset: 0x0001BDDD
		[Bindable(true)]
		[XmlAttribute("IdChitiet")]
		public int IdChitiet
		{
			get
			{
				return base.GetColumnValue<int>(DmucNhomcanlamsangChitiet.Columns.IdChitiet);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.IdChitiet, value);
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x0001DBF4 File Offset: 0x0001BDF4
		// (set) Token: 0x060008AB RID: 2219 RVA: 0x0001DC11 File Offset: 0x0001BE11
		[Bindable(true)]
		[XmlAttribute("IdNhom")]
		public short IdNhom
		{
			get
			{
				return base.GetColumnValue<short>(DmucNhomcanlamsangChitiet.Columns.IdNhom);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.IdNhom, value);
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x0001DC28 File Offset: 0x0001BE28
		// (set) Token: 0x060008AD RID: 2221 RVA: 0x0001DC45 File Offset: 0x0001BE45
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public int IdDichvu
		{
			get
			{
				return base.GetColumnValue<int>(DmucNhomcanlamsangChitiet.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.IdDichvu, value);
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x0001DC5C File Offset: 0x0001BE5C
		// (set) Token: 0x060008AF RID: 2223 RVA: 0x0001DC79 File Offset: 0x0001BE79
		[Bindable(true)]
		[XmlAttribute("IdChitietdichvu")]
		public int IdChitietdichvu
		{
			get
			{
				return base.GetColumnValue<int>(DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu, value);
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x0001DC90 File Offset: 0x0001BE90
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x0001DCAD File Offset: 0x0001BEAD
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(DmucNhomcanlamsangChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x0001DCC4 File Offset: 0x0001BEC4
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x0001DCE1 File Offset: 0x0001BEE1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhomcanlamsangChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x0001DCF4 File Offset: 0x0001BEF4
		// (set) Token: 0x060008B5 RID: 2229 RVA: 0x0001DD11 File Offset: 0x0001BF11
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(DmucNhomcanlamsangChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0001DD28 File Offset: 0x0001BF28
		public static void Insert(short varIdNhom, int varIdDichvu, int varIdChitietdichvu, int varSoLuong, string varNguoiTao, DateTime varNgayTao)
		{
			DmucNhomcanlamsangChitiet dmucNhomcanlamsangChitiet = new DmucNhomcanlamsangChitiet();
			dmucNhomcanlamsangChitiet.IdNhom = varIdNhom;
			dmucNhomcanlamsangChitiet.IdDichvu = varIdDichvu;
			dmucNhomcanlamsangChitiet.IdChitietdichvu = varIdChitietdichvu;
			dmucNhomcanlamsangChitiet.SoLuong = varSoLuong;
			dmucNhomcanlamsangChitiet.NguoiTao = varNguoiTao;
			dmucNhomcanlamsangChitiet.NgayTao = varNgayTao;
			if (HttpContext.Current != null)
			{
				dmucNhomcanlamsangChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNhomcanlamsangChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0001DDB0 File Offset: 0x0001BFB0
		public static void Update(int varIdChitiet, short varIdNhom, int varIdDichvu, int varIdChitietdichvu, int varSoLuong, string varNguoiTao, DateTime varNgayTao)
		{
			DmucNhomcanlamsangChitiet dmucNhomcanlamsangChitiet = new DmucNhomcanlamsangChitiet();
			dmucNhomcanlamsangChitiet.IdChitiet = varIdChitiet;
			dmucNhomcanlamsangChitiet.IdNhom = varIdNhom;
			dmucNhomcanlamsangChitiet.IdDichvu = varIdDichvu;
			dmucNhomcanlamsangChitiet.IdChitietdichvu = varIdChitietdichvu;
			dmucNhomcanlamsangChitiet.SoLuong = varSoLuong;
			dmucNhomcanlamsangChitiet.NguoiTao = varNguoiTao;
			dmucNhomcanlamsangChitiet.NgayTao = varNgayTao;
			dmucNhomcanlamsangChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucNhomcanlamsangChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNhomcanlamsangChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x0001DE48 File Offset: 0x0001C048
		public static TableSchema.TableColumn IdChitietColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x0001DE6C File Offset: 0x0001C06C
		public static TableSchema.TableColumn IdNhomColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x0001DE90 File Offset: 0x0001C090
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x0001DEB4 File Offset: 0x0001C0B4
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x0001DED8 File Offset: 0x0001C0D8
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0001DEFC File Offset: 0x0001C0FC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x0001DF20 File Offset: 0x0001C120
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0001DF44 File Offset: 0x0001C144
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0001DF5C File Offset: 0x0001C15C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0001DF74 File Offset: 0x0001C174
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0001DF7C File Offset: 0x0001C17C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0001DF85 File Offset: 0x0001C185
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0001DF8E File Offset: 0x0001C18E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0001DF98 File Offset: 0x0001C198
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0001DFB0 File Offset: 0x0001C1B0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0001DFC8 File Offset: 0x0001C1C8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x0001DFE0 File Offset: 0x0001C1E0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0001DFF8 File Offset: 0x0001C1F8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0001E010 File Offset: 0x0001C210
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0001E027 File Offset: 0x0001C227
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0001E02F File Offset: 0x0001C22F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0001E037 File Offset: 0x0001C237
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0001E040 File Offset: 0x0001C240
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0001E058 File Offset: 0x0001C258
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0001E070 File Offset: 0x0001C270
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0001E088 File Offset: 0x0001C288
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0001E09F File Offset: 0x0001C29F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0001E0AC File Offset: 0x0001C2AC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0001E0C4 File Offset: 0x0001C2C4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0001E0DC File Offset: 0x0001C2DC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0001E0F4 File Offset: 0x0001C2F4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0001E10C File Offset: 0x0001C30C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0001E124 File Offset: 0x0001C324
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0001E130 File Offset: 0x0001C330
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0001E147 File Offset: 0x0001C347
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0001E150 File Offset: 0x0001C350
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0001E15C File Offset: 0x0001C35C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0001E173 File Offset: 0x0001C373
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0001E17B File Offset: 0x0001C37B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0001E183 File Offset: 0x0001C383
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0001E18C File Offset: 0x0001C38C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0001E1A3 File Offset: 0x0001C3A3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0001E1AC File Offset: 0x0001C3AC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0001E1C3 File Offset: 0x0001C3C3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0001E1CC File Offset: 0x0001C3CC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0001E1E4 File Offset: 0x0001C3E4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0001E1FC File Offset: 0x0001C3FC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200005B RID: 91
		public struct Columns
		{
			// Token: 0x040001D7 RID: 471
			public static string IdChitiet = "id_chitiet";

			// Token: 0x040001D8 RID: 472
			public static string IdNhom = "id_nhom";

			// Token: 0x040001D9 RID: 473
			public static string IdDichvu = "id_dichvu";

			// Token: 0x040001DA RID: 474
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x040001DB RID: 475
			public static string SoLuong = "so_luong";

			// Token: 0x040001DC RID: 476
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040001DD RID: 477
			public static string NgayTao = "ngay_tao";
		}
	}
}
