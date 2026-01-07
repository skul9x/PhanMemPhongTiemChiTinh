using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200005F RID: 95
	[Serializable]
	public class DmucNoiKCBBD : ActiveRecord<DmucNoiKCBBD>, IActiveRecord, IRecordBase
	{
		// Token: 0x060008FC RID: 2300 RVA: 0x0001E7C8 File Offset: 0x0001C9C8
		public DmucNoiKCBBD()
		{
			DmucNoiKCBBD.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0001E7E7 File Offset: 0x0001C9E7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0001E7F4 File Offset: 0x0001C9F4
		public DmucNoiKCBBD(bool useDatabaseDefaults)
		{
			DmucNoiKCBBD.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0001E826 File Offset: 0x0001CA26
		public DmucNoiKCBBD(object keyID)
		{
			DmucNoiKCBBD.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0001E846 File Offset: 0x0001CA46
		public DmucNoiKCBBD(string columnName, object columnValue)
		{
			DmucNoiKCBBD.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0001E867 File Offset: 0x0001CA67
		protected static void SetSQLProps()
		{
			DmucNoiKCBBD.GetTableSchema();
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0001E870 File Offset: 0x0001CA70
		public static Query CreateQuery()
		{
			return new Query(DmucNoiKCBBD.Schema);
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x0001E88C File Offset: 0x0001CA8C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucNoiKCBBD>.BaseSchema == null)
				{
					DmucNoiKCBBD.SetSQLProps();
				}
				return RecordBase<DmucNoiKCBBD>.BaseSchema;
			}
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0001E8B8 File Offset: 0x0001CAB8
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucNoiKCBBD>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_noiKCBBD", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kcbbd";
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
				tableColumn2.ColumnName = "ma_diachinh";
				tableColumn2.DataType = DbType.AnsiString;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_kcbbd";
				tableColumn3.DataType = DbType.AnsiString;
				tableColumn3.MaxLength = 5;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_kcbbd";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "stt_hthi";
				tableColumn5.DataType = DbType.Int16;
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
				tableColumn6.ColumnName = "mota_them";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 200;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "dia_chi";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 200;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				RecordBase<DmucNoiKCBBD>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_noiKCBBD", table);
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x0001EC78 File Offset: 0x0001CE78
		// (set) Token: 0x06000906 RID: 2310 RVA: 0x0001EC95 File Offset: 0x0001CE95
		[Bindable(true)]
		[XmlAttribute("IdKcbbd")]
		public int IdKcbbd
		{
			get
			{
				return base.GetColumnValue<int>(DmucNoiKCBBD.Columns.IdKcbbd);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.IdKcbbd, value);
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x0001ECAC File Offset: 0x0001CEAC
		// (set) Token: 0x06000908 RID: 2312 RVA: 0x0001ECC9 File Offset: 0x0001CEC9
		[XmlAttribute("MaDiachinh")]
		[Bindable(true)]
		public string MaDiachinh
		{
			get
			{
				return base.GetColumnValue<string>(DmucNoiKCBBD.Columns.MaDiachinh);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.MaDiachinh, value);
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x0001ECDC File Offset: 0x0001CEDC
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x0001ECF9 File Offset: 0x0001CEF9
		[Bindable(true)]
		[XmlAttribute("MaKcbbd")]
		public string MaKcbbd
		{
			get
			{
				return base.GetColumnValue<string>(DmucNoiKCBBD.Columns.MaKcbbd);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.MaKcbbd, value);
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x0001ED0C File Offset: 0x0001CF0C
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x0001ED29 File Offset: 0x0001CF29
		[Bindable(true)]
		[XmlAttribute("TenKcbbd")]
		public string TenKcbbd
		{
			get
			{
				return base.GetColumnValue<string>(DmucNoiKCBBD.Columns.TenKcbbd);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.TenKcbbd, value);
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0001ED3C File Offset: 0x0001CF3C
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x0001ED59 File Offset: 0x0001CF59
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short? SttHthi
		{
			get
			{
				return base.GetColumnValue<short?>(DmucNoiKCBBD.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.SttHthi, value);
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0001ED70 File Offset: 0x0001CF70
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x0001ED8D File Offset: 0x0001CF8D
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucNoiKCBBD.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.MotaThem, value);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x0001EDA0 File Offset: 0x0001CFA0
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x0001EDBD File Offset: 0x0001CFBD
		[XmlAttribute("DiaChi")]
		[Bindable(true)]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(DmucNoiKCBBD.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.DiaChi, value);
			}
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x0001EDD0 File Offset: 0x0001CFD0
		public static void Insert(string varMaDiachinh, string varMaKcbbd, string varTenKcbbd, short? varSttHthi, string varMotaThem, string varDiaChi)
		{
			DmucNoiKCBBD dmucNoiKCBBD = new DmucNoiKCBBD();
			dmucNoiKCBBD.MaDiachinh = varMaDiachinh;
			dmucNoiKCBBD.MaKcbbd = varMaKcbbd;
			dmucNoiKCBBD.TenKcbbd = varTenKcbbd;
			dmucNoiKCBBD.SttHthi = varSttHthi;
			dmucNoiKCBBD.MotaThem = varMotaThem;
			dmucNoiKCBBD.DiaChi = varDiaChi;
			if (HttpContext.Current != null)
			{
				dmucNoiKCBBD.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNoiKCBBD.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0001EE58 File Offset: 0x0001D058
		public static void Update(int varIdKcbbd, string varMaDiachinh, string varMaKcbbd, string varTenKcbbd, short? varSttHthi, string varMotaThem, string varDiaChi)
		{
			DmucNoiKCBBD dmucNoiKCBBD = new DmucNoiKCBBD();
			dmucNoiKCBBD.IdKcbbd = varIdKcbbd;
			dmucNoiKCBBD.MaDiachinh = varMaDiachinh;
			dmucNoiKCBBD.MaKcbbd = varMaKcbbd;
			dmucNoiKCBBD.TenKcbbd = varTenKcbbd;
			dmucNoiKCBBD.SttHthi = varSttHthi;
			dmucNoiKCBBD.MotaThem = varMotaThem;
			dmucNoiKCBBD.DiaChi = varDiaChi;
			dmucNoiKCBBD.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucNoiKCBBD.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNoiKCBBD.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x0001EEF0 File Offset: 0x0001D0F0
		public static TableSchema.TableColumn IdKcbbdColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[0];
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0001EF14 File Offset: 0x0001D114
		public static TableSchema.TableColumn MaDiachinhColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[1];
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x0001EF38 File Offset: 0x0001D138
		public static TableSchema.TableColumn MaKcbbdColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[2];
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0001EF5C File Offset: 0x0001D15C
		public static TableSchema.TableColumn TenKcbbdColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[3];
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0001EF80 File Offset: 0x0001D180
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[4];
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x0001EFA4 File Offset: 0x0001D1A4
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[5];
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0001EFC8 File Offset: 0x0001D1C8
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[6];
			}
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0001EFEC File Offset: 0x0001D1EC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0001F004 File Offset: 0x0001D204
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0001F01C File Offset: 0x0001D21C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0001F024 File Offset: 0x0001D224
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0001F02D File Offset: 0x0001D22D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0001F036 File Offset: 0x0001D236
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0001F040 File Offset: 0x0001D240
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0001F058 File Offset: 0x0001D258
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0001F070 File Offset: 0x0001D270
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0001F088 File Offset: 0x0001D288
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0001F0A0 File Offset: 0x0001D2A0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0001F0B8 File Offset: 0x0001D2B8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0001F0CF File Offset: 0x0001D2CF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0001F0D7 File Offset: 0x0001D2D7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0001F0DF File Offset: 0x0001D2DF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0001F0E8 File Offset: 0x0001D2E8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0001F100 File Offset: 0x0001D300
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0001F118 File Offset: 0x0001D318
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0001F130 File Offset: 0x0001D330
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0001F147 File Offset: 0x0001D347
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0001F154 File Offset: 0x0001D354
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0001F16C File Offset: 0x0001D36C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0001F184 File Offset: 0x0001D384
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0001F19C File Offset: 0x0001D39C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0001F1B4 File Offset: 0x0001D3B4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0001F1CC File Offset: 0x0001D3CC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0001F1D8 File Offset: 0x0001D3D8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0001F1EF File Offset: 0x0001D3EF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0001F1F8 File Offset: 0x0001D3F8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0001F204 File Offset: 0x0001D404
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0001F21B File Offset: 0x0001D41B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0001F223 File Offset: 0x0001D423
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0001F22B File Offset: 0x0001D42B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0001F234 File Offset: 0x0001D434
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0001F24B File Offset: 0x0001D44B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0001F254 File Offset: 0x0001D454
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0001F26B File Offset: 0x0001D46B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0001F274 File Offset: 0x0001D474
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0001F28C File Offset: 0x0001D48C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0001F2A4 File Offset: 0x0001D4A4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000060 RID: 96
		public struct Columns
		{
			// Token: 0x040001E2 RID: 482
			public static string IdKcbbd = "id_kcbbd";

			// Token: 0x040001E3 RID: 483
			public static string MaDiachinh = "ma_diachinh";

			// Token: 0x040001E4 RID: 484
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x040001E5 RID: 485
			public static string TenKcbbd = "ten_kcbbd";

			// Token: 0x040001E6 RID: 486
			public static string SttHthi = "stt_hthi";

			// Token: 0x040001E7 RID: 487
			public static string MotaThem = "mota_them";

			// Token: 0x040001E8 RID: 488
			public static string DiaChi = "dia_chi";
		}
	}
}
