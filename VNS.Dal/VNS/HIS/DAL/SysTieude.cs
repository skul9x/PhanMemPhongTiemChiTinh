using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000190 RID: 400
	[Serializable]
	public class SysTieude : ActiveRecord<SysTieude>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002FEE RID: 12270 RVA: 0x000BEC64 File Offset: 0x000BCE64
		public SysTieude()
		{
			SysTieude.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x000BEC83 File Offset: 0x000BCE83
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002FF0 RID: 12272 RVA: 0x000BEC90 File Offset: 0x000BCE90
		public SysTieude(bool useDatabaseDefaults)
		{
			SysTieude.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x000BECC2 File Offset: 0x000BCEC2
		public SysTieude(object keyID)
		{
			SysTieude.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x000BECE2 File Offset: 0x000BCEE2
		public SysTieude(string columnName, object columnValue)
		{
			SysTieude.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x000BED03 File Offset: 0x000BCF03
		protected static void SetSQLProps()
		{
			SysTieude.GetTableSchema();
		}

		// Token: 0x06002FF4 RID: 12276 RVA: 0x000BED0C File Offset: 0x000BCF0C
		public static Query CreateQuery()
		{
			return new Query(SysTieude.Schema);
		}

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06002FF5 RID: 12277 RVA: 0x000BED28 File Offset: 0x000BCF28
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysTieude>.BaseSchema == null)
				{
					SysTieude.SetSQLProps();
				}
				return RecordBase<SysTieude>.BaseSchema;
			}
		}

		// Token: 0x06002FF6 RID: 12278 RVA: 0x000BED54 File Offset: 0x000BCF54
		private static void GetTableSchema()
		{
			if (!RecordBase<SysTieude>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("sys_Tieude", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_tieude";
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
				tableColumn2.ColumnName = "noi_dung";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 255;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "nguoi_tao";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 30;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ngay_tao";
				tableColumn4.DataType = DbType.DateTime;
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
				tableColumn5.ColumnName = "nguoi_sua";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 30;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_sua";
				tableColumn6.DataType = DbType.DateTime;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				RecordBase<SysTieude>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("sys_Tieude", table);
			}
		}

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x06002FF7 RID: 12279 RVA: 0x000BF094 File Offset: 0x000BD294
		// (set) Token: 0x06002FF8 RID: 12280 RVA: 0x000BF0B1 File Offset: 0x000BD2B1
		[XmlAttribute("MaTieude")]
		[Bindable(true)]
		public string MaTieude
		{
			get
			{
				return base.GetColumnValue<string>(SysTieude.Columns.MaTieude);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.MaTieude, value);
			}
		}

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06002FF9 RID: 12281 RVA: 0x000BF0C4 File Offset: 0x000BD2C4
		// (set) Token: 0x06002FFA RID: 12282 RVA: 0x000BF0E1 File Offset: 0x000BD2E1
		[Bindable(true)]
		[XmlAttribute("NoiDung")]
		public string NoiDung
		{
			get
			{
				return base.GetColumnValue<string>(SysTieude.Columns.NoiDung);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.NoiDung, value);
			}
		}

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06002FFB RID: 12283 RVA: 0x000BF0F4 File Offset: 0x000BD2F4
		// (set) Token: 0x06002FFC RID: 12284 RVA: 0x000BF111 File Offset: 0x000BD311
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(SysTieude.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06002FFD RID: 12285 RVA: 0x000BF124 File Offset: 0x000BD324
		// (set) Token: 0x06002FFE RID: 12286 RVA: 0x000BF141 File Offset: 0x000BD341
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysTieude.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x06002FFF RID: 12287 RVA: 0x000BF158 File Offset: 0x000BD358
		// (set) Token: 0x06003000 RID: 12288 RVA: 0x000BF175 File Offset: 0x000BD375
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(SysTieude.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x06003001 RID: 12289 RVA: 0x000BF188 File Offset: 0x000BD388
		// (set) Token: 0x06003002 RID: 12290 RVA: 0x000BF1A5 File Offset: 0x000BD3A5
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysTieude.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.NgaySua, value);
			}
		}

		// Token: 0x06003003 RID: 12291 RVA: 0x000BF1BC File Offset: 0x000BD3BC
		public static void Insert(string varMaTieude, string varNoiDung, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			SysTieude sysTieude = new SysTieude();
			sysTieude.MaTieude = varMaTieude;
			sysTieude.NoiDung = varNoiDung;
			sysTieude.NguoiTao = varNguoiTao;
			sysTieude.NgayTao = varNgayTao;
			sysTieude.NguoiSua = varNguoiSua;
			sysTieude.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				sysTieude.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysTieude.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003004 RID: 12292 RVA: 0x000BF244 File Offset: 0x000BD444
		public static void Update(string varMaTieude, string varNoiDung, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			SysTieude sysTieude = new SysTieude();
			sysTieude.MaTieude = varMaTieude;
			sysTieude.NoiDung = varNoiDung;
			sysTieude.NguoiTao = varNguoiTao;
			sysTieude.NgayTao = varNgayTao;
			sysTieude.NguoiSua = varNguoiSua;
			sysTieude.NgaySua = varNgaySua;
			sysTieude.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysTieude.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysTieude.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06003005 RID: 12293 RVA: 0x000BF2D4 File Offset: 0x000BD4D4
		public static TableSchema.TableColumn MaTieudeColumn
		{
			get
			{
				return SysTieude.Schema.Columns[0];
			}
		}

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x06003006 RID: 12294 RVA: 0x000BF2F8 File Offset: 0x000BD4F8
		public static TableSchema.TableColumn NoiDungColumn
		{
			get
			{
				return SysTieude.Schema.Columns[1];
			}
		}

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x06003007 RID: 12295 RVA: 0x000BF31C File Offset: 0x000BD51C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return SysTieude.Schema.Columns[2];
			}
		}

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06003008 RID: 12296 RVA: 0x000BF340 File Offset: 0x000BD540
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return SysTieude.Schema.Columns[3];
			}
		}

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x06003009 RID: 12297 RVA: 0x000BF364 File Offset: 0x000BD564
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return SysTieude.Schema.Columns[4];
			}
		}

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x0600300A RID: 12298 RVA: 0x000BF388 File Offset: 0x000BD588
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return SysTieude.Schema.Columns[5];
			}
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x000BF3AC File Offset: 0x000BD5AC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x000BF3C4 File Offset: 0x000BD5C4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600300D RID: 12301 RVA: 0x000BF3DC File Offset: 0x000BD5DC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x000BF3E4 File Offset: 0x000BD5E4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x000BF3ED File Offset: 0x000BD5ED
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x000BF3F6 File Offset: 0x000BD5F6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x000BF400 File Offset: 0x000BD600
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x000BF418 File Offset: 0x000BD618
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x000BF430 File Offset: 0x000BD630
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x000BF448 File Offset: 0x000BD648
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x000BF460 File Offset: 0x000BD660
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x000BF478 File Offset: 0x000BD678
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x000BF48F File Offset: 0x000BD68F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x000BF497 File Offset: 0x000BD697
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x000BF49F File Offset: 0x000BD69F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x000BF4A8 File Offset: 0x000BD6A8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x000BF4C0 File Offset: 0x000BD6C0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600301C RID: 12316 RVA: 0x000BF4D8 File Offset: 0x000BD6D8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x000BF4F0 File Offset: 0x000BD6F0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x000BF507 File Offset: 0x000BD707
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x000BF514 File Offset: 0x000BD714
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x000BF52C File Offset: 0x000BD72C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x000BF544 File Offset: 0x000BD744
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003022 RID: 12322 RVA: 0x000BF55C File Offset: 0x000BD75C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x000BF574 File Offset: 0x000BD774
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x000BF58C File Offset: 0x000BD78C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003025 RID: 12325 RVA: 0x000BF598 File Offset: 0x000BD798
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003026 RID: 12326 RVA: 0x000BF5AF File Offset: 0x000BD7AF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003027 RID: 12327 RVA: 0x000BF5B8 File Offset: 0x000BD7B8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x000BF5C4 File Offset: 0x000BD7C4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x000BF5DB File Offset: 0x000BD7DB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x000BF5E3 File Offset: 0x000BD7E3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x000BF5EB File Offset: 0x000BD7EB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600302C RID: 12332 RVA: 0x000BF5F4 File Offset: 0x000BD7F4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600302D RID: 12333 RVA: 0x000BF60B File Offset: 0x000BD80B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600302E RID: 12334 RVA: 0x000BF614 File Offset: 0x000BD814
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600302F RID: 12335 RVA: 0x000BF62B File Offset: 0x000BD82B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003030 RID: 12336 RVA: 0x000BF634 File Offset: 0x000BD834
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003031 RID: 12337 RVA: 0x000BF64C File Offset: 0x000BD84C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003032 RID: 12338 RVA: 0x000BF664 File Offset: 0x000BD864
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000191 RID: 401
		public struct Columns
		{
			// Token: 0x040008A2 RID: 2210
			public static string MaTieude = "ma_tieude";

			// Token: 0x040008A3 RID: 2211
			public static string NoiDung = "noi_dung";

			// Token: 0x040008A4 RID: 2212
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040008A5 RID: 2213
			public static string NgayTao = "ngay_tao";

			// Token: 0x040008A6 RID: 2214
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040008A7 RID: 2215
			public static string NgaySua = "ngay_sua";
		}
	}
}
