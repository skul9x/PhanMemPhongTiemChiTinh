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
	public class DmucLoaibenh : ActiveRecord<DmucLoaibenh>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600096E RID: 2414 RVA: 0x00020510 File Offset: 0x0001E710
		public DmucLoaibenh()
		{
			DmucLoaibenh.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0002052F File Offset: 0x0001E72F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0002053C File Offset: 0x0001E73C
		public DmucLoaibenh(bool useDatabaseDefaults)
		{
			DmucLoaibenh.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0002056E File Offset: 0x0001E76E
		public DmucLoaibenh(object keyID)
		{
			DmucLoaibenh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0002058E File Offset: 0x0001E78E
		public DmucLoaibenh(string columnName, object columnValue)
		{
			DmucLoaibenh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x000205AF File Offset: 0x0001E7AF
		protected static void SetSQLProps()
		{
			DmucLoaibenh.GetTableSchema();
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x000205B8 File Offset: 0x0001E7B8
		public static Query CreateQuery()
		{
			return new Query(DmucLoaibenh.Schema);
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x000205D4 File Offset: 0x0001E7D4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucLoaibenh>.BaseSchema == null)
				{
					DmucLoaibenh.SetSQLProps();
				}
				return RecordBase<DmucLoaibenh>.BaseSchema;
			}
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00020600 File Offset: 0x0001E800
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucLoaibenh>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_loaibenh", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "ma_loaibenh";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_loaibenh";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 500;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_tienganh";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 500;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "stt_hienthi";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.MaxLength = 500;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				RecordBase<DmucLoaibenh>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_loaibenh", table);
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x00020948 File Offset: 0x0001EB48
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x00020965 File Offset: 0x0001EB65
		[XmlAttribute("Id")]
		[Bindable(true)]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(DmucLoaibenh.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DmucLoaibenh.Columns.Id, value);
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x0002097C File Offset: 0x0001EB7C
		// (set) Token: 0x0600097A RID: 2426 RVA: 0x00020999 File Offset: 0x0001EB99
		[Bindable(true)]
		[XmlAttribute("MaLoaibenh")]
		public string MaLoaibenh
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaibenh.Columns.MaLoaibenh);
			}
			set
			{
				base.SetColumnValue(DmucLoaibenh.Columns.MaLoaibenh, value);
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x000209AC File Offset: 0x0001EBAC
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x000209C9 File Offset: 0x0001EBC9
		[XmlAttribute("TenLoaibenh")]
		[Bindable(true)]
		public string TenLoaibenh
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaibenh.Columns.TenLoaibenh);
			}
			set
			{
				base.SetColumnValue(DmucLoaibenh.Columns.TenLoaibenh, value);
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x000209DC File Offset: 0x0001EBDC
		// (set) Token: 0x0600097E RID: 2430 RVA: 0x000209F9 File Offset: 0x0001EBF9
		[XmlAttribute("TenTienganh")]
		[Bindable(true)]
		public string TenTienganh
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaibenh.Columns.TenTienganh);
			}
			set
			{
				base.SetColumnValue(DmucLoaibenh.Columns.TenTienganh, value);
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x00020A0C File Offset: 0x0001EC0C
		// (set) Token: 0x06000980 RID: 2432 RVA: 0x00020A29 File Offset: 0x0001EC29
		[Bindable(true)]
		[XmlAttribute("SttHienthi")]
		public int? SttHienthi
		{
			get
			{
				return base.GetColumnValue<int?>(DmucLoaibenh.Columns.SttHienthi);
			}
			set
			{
				base.SetColumnValue(DmucLoaibenh.Columns.SttHienthi, value);
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x00020A40 File Offset: 0x0001EC40
		// (set) Token: 0x06000982 RID: 2434 RVA: 0x00020A5D File Offset: 0x0001EC5D
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaibenh.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucLoaibenh.Columns.MotaThem, value);
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00020A70 File Offset: 0x0001EC70
		public static void Insert(string varMaLoaibenh, string varTenLoaibenh, string varTenTienganh, int? varSttHienthi, string varMotaThem)
		{
			DmucLoaibenh dmucLoaibenh = new DmucLoaibenh();
			dmucLoaibenh.MaLoaibenh = varMaLoaibenh;
			dmucLoaibenh.TenLoaibenh = varTenLoaibenh;
			dmucLoaibenh.TenTienganh = varTenTienganh;
			dmucLoaibenh.SttHienthi = varSttHienthi;
			dmucLoaibenh.MotaThem = varMotaThem;
			if (HttpContext.Current != null)
			{
				dmucLoaibenh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucLoaibenh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00020AEC File Offset: 0x0001ECEC
		public static void Update(int varId, string varMaLoaibenh, string varTenLoaibenh, string varTenTienganh, int? varSttHienthi, string varMotaThem)
		{
			DmucLoaibenh dmucLoaibenh = new DmucLoaibenh();
			dmucLoaibenh.Id = varId;
			dmucLoaibenh.MaLoaibenh = varMaLoaibenh;
			dmucLoaibenh.TenLoaibenh = varTenLoaibenh;
			dmucLoaibenh.TenTienganh = varTenTienganh;
			dmucLoaibenh.SttHienthi = varSttHienthi;
			dmucLoaibenh.MotaThem = varMotaThem;
			dmucLoaibenh.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucLoaibenh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucLoaibenh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x00020B7C File Offset: 0x0001ED7C
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DmucLoaibenh.Schema.Columns[0];
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x00020BA0 File Offset: 0x0001EDA0
		public static TableSchema.TableColumn MaLoaibenhColumn
		{
			get
			{
				return DmucLoaibenh.Schema.Columns[1];
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x00020BC4 File Offset: 0x0001EDC4
		public static TableSchema.TableColumn TenLoaibenhColumn
		{
			get
			{
				return DmucLoaibenh.Schema.Columns[2];
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x00020BE8 File Offset: 0x0001EDE8
		public static TableSchema.TableColumn TenTienganhColumn
		{
			get
			{
				return DmucLoaibenh.Schema.Columns[3];
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x00020C0C File Offset: 0x0001EE0C
		public static TableSchema.TableColumn SttHienthiColumn
		{
			get
			{
				return DmucLoaibenh.Schema.Columns[4];
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x00020C30 File Offset: 0x0001EE30
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucLoaibenh.Schema.Columns[5];
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00020C54 File Offset: 0x0001EE54
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00020C6C File Offset: 0x0001EE6C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00020C84 File Offset: 0x0001EE84
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00020C8C File Offset: 0x0001EE8C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00020C95 File Offset: 0x0001EE95
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x00020C9E File Offset: 0x0001EE9E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00020CA8 File Offset: 0x0001EEA8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00020CC0 File Offset: 0x0001EEC0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00020CD8 File Offset: 0x0001EED8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x00020CF0 File Offset: 0x0001EEF0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00020D08 File Offset: 0x0001EF08
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00020D20 File Offset: 0x0001EF20
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00020D37 File Offset: 0x0001EF37
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00020D3F File Offset: 0x0001EF3F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00020D47 File Offset: 0x0001EF47
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00020D50 File Offset: 0x0001EF50
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00020D68 File Offset: 0x0001EF68
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00020D80 File Offset: 0x0001EF80
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00020D98 File Offset: 0x0001EF98
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00020DAF File Offset: 0x0001EFAF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00020DBC File Offset: 0x0001EFBC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00020DD4 File Offset: 0x0001EFD4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00020DEC File Offset: 0x0001EFEC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00020E04 File Offset: 0x0001F004
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00020E1C File Offset: 0x0001F01C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00020E34 File Offset: 0x0001F034
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00020E40 File Offset: 0x0001F040
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00020E57 File Offset: 0x0001F057
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00020E60 File Offset: 0x0001F060
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00020E6C File Offset: 0x0001F06C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00020E83 File Offset: 0x0001F083
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00020E8B File Offset: 0x0001F08B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00020E93 File Offset: 0x0001F093
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00020E9C File Offset: 0x0001F09C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00020EB3 File Offset: 0x0001F0B3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x00020EBC File Offset: 0x0001F0BC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00020ED3 File Offset: 0x0001F0D3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00020EDC File Offset: 0x0001F0DC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00020EF4 File Offset: 0x0001F0F4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00020F0C File Offset: 0x0001F10C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000060 RID: 96
		public struct Columns
		{
			// Token: 0x0400022E RID: 558
			public static string Id = "Id";

			// Token: 0x0400022F RID: 559
			public static string MaLoaibenh = "ma_loaibenh";

			// Token: 0x04000230 RID: 560
			public static string TenLoaibenh = "ten_loaibenh";

			// Token: 0x04000231 RID: 561
			public static string TenTienganh = "ten_tienganh";

			// Token: 0x04000232 RID: 562
			public static string SttHienthi = "stt_hienthi";

			// Token: 0x04000233 RID: 563
			public static string MotaThem = "mota_them";
		}
	}
}
