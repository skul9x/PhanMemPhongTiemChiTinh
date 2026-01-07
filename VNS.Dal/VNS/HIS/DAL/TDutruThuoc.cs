using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B4 RID: 436
	[Serializable]
	public class TDutruThuoc : ActiveRecord<TDutruThuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x060033A7 RID: 13223 RVA: 0x000CB02C File Offset: 0x000C922C
		public TDutruThuoc()
		{
			TDutruThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060033A8 RID: 13224 RVA: 0x000CB04B File Offset: 0x000C924B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060033A9 RID: 13225 RVA: 0x000CB058 File Offset: 0x000C9258
		public TDutruThuoc(bool useDatabaseDefaults)
		{
			TDutruThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060033AA RID: 13226 RVA: 0x000CB08A File Offset: 0x000C928A
		public TDutruThuoc(object keyID)
		{
			TDutruThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060033AB RID: 13227 RVA: 0x000CB0AA File Offset: 0x000C92AA
		public TDutruThuoc(string columnName, object columnValue)
		{
			TDutruThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060033AC RID: 13228 RVA: 0x000CB0CB File Offset: 0x000C92CB
		protected static void SetSQLProps()
		{
			TDutruThuoc.GetTableSchema();
		}

		// Token: 0x060033AD RID: 13229 RVA: 0x000CB0D4 File Offset: 0x000C92D4
		public static Query CreateQuery()
		{
			return new Query(TDutruThuoc.Schema);
		}

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x060033AE RID: 13230 RVA: 0x000CB0F0 File Offset: 0x000C92F0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TDutruThuoc>.BaseSchema == null)
				{
					TDutruThuoc.SetSQLProps();
				}
				return RecordBase<TDutruThuoc>.BaseSchema;
			}
		}

		// Token: 0x060033AF RID: 13231 RVA: 0x000CB11C File Offset: 0x000C931C
		private static void GetTableSchema()
		{
			if (!RecordBase<TDutruThuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_dutru_thuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_thuoc";
				tableColumn.DataType = DbType.Int32;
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
				tableColumn3.ColumnName = "kieu_thuoc_vt";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "soluong_dutru";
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
				tableColumn5.ColumnName = "id_khonhan";
				tableColumn5.DataType = DbType.Int16;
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
				tableColumn6.ColumnName = "id_thuockho";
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
				RecordBase<TDutruThuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_dutru_thuoc", table);
			}
		}

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x060033B0 RID: 13232 RVA: 0x000CB458 File Offset: 0x000C9658
		// (set) Token: 0x060033B1 RID: 13233 RVA: 0x000CB475 File Offset: 0x000C9675
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TDutruThuoc.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.IdThuoc, value);
			}
		}

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x060033B2 RID: 13234 RVA: 0x000CB48C File Offset: 0x000C968C
		// (set) Token: 0x060033B3 RID: 13235 RVA: 0x000CB4A9 File Offset: 0x000C96A9
		[Bindable(true)]
		[XmlAttribute("IdKho")]
		public short IdKho
		{
			get
			{
				return base.GetColumnValue<short>(TDutruThuoc.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.IdKho, value);
			}
		}

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x060033B4 RID: 13236 RVA: 0x000CB4C0 File Offset: 0x000C96C0
		// (set) Token: 0x060033B5 RID: 13237 RVA: 0x000CB4DD File Offset: 0x000C96DD
		[XmlAttribute("KieuThuocVt")]
		[Bindable(true)]
		public string KieuThuocVt
		{
			get
			{
				return base.GetColumnValue<string>(TDutruThuoc.Columns.KieuThuocVt);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.KieuThuocVt, value);
			}
		}

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x060033B6 RID: 13238 RVA: 0x000CB4F0 File Offset: 0x000C96F0
		// (set) Token: 0x060033B7 RID: 13239 RVA: 0x000CB50D File Offset: 0x000C970D
		[XmlAttribute("SoluongDutru")]
		[Bindable(true)]
		public int? SoluongDutru
		{
			get
			{
				return base.GetColumnValue<int?>(TDutruThuoc.Columns.SoluongDutru);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.SoluongDutru, value);
			}
		}

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x060033B8 RID: 13240 RVA: 0x000CB524 File Offset: 0x000C9724
		// (set) Token: 0x060033B9 RID: 13241 RVA: 0x000CB541 File Offset: 0x000C9741
		[XmlAttribute("IdKhonhan")]
		[Bindable(true)]
		public short IdKhonhan
		{
			get
			{
				return base.GetColumnValue<short>(TDutruThuoc.Columns.IdKhonhan);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.IdKhonhan, value);
			}
		}

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x060033BA RID: 13242 RVA: 0x000CB558 File Offset: 0x000C9758
		// (set) Token: 0x060033BB RID: 13243 RVA: 0x000CB575 File Offset: 0x000C9775
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
		public int IdThuockho
		{
			get
			{
				return base.GetColumnValue<int>(TDutruThuoc.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.IdThuockho, value);
			}
		}

		// Token: 0x060033BC RID: 13244 RVA: 0x000CB58C File Offset: 0x000C978C
		public static void Insert(int varIdThuoc, short varIdKho, string varKieuThuocVt, int? varSoluongDutru, short varIdKhonhan, int varIdThuockho)
		{
			TDutruThuoc tdutruThuoc = new TDutruThuoc();
			tdutruThuoc.IdThuoc = varIdThuoc;
			tdutruThuoc.IdKho = varIdKho;
			tdutruThuoc.KieuThuocVt = varKieuThuocVt;
			tdutruThuoc.SoluongDutru = varSoluongDutru;
			tdutruThuoc.IdKhonhan = varIdKhonhan;
			tdutruThuoc.IdThuockho = varIdThuockho;
			if (HttpContext.Current != null)
			{
				tdutruThuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tdutruThuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060033BD RID: 13245 RVA: 0x000CB614 File Offset: 0x000C9814
		public static void Update(int varIdThuoc, short varIdKho, string varKieuThuocVt, int? varSoluongDutru, short varIdKhonhan, int varIdThuockho)
		{
			TDutruThuoc tdutruThuoc = new TDutruThuoc();
			tdutruThuoc.IdThuoc = varIdThuoc;
			tdutruThuoc.IdKho = varIdKho;
			tdutruThuoc.KieuThuocVt = varKieuThuocVt;
			tdutruThuoc.SoluongDutru = varSoluongDutru;
			tdutruThuoc.IdKhonhan = varIdKhonhan;
			tdutruThuoc.IdThuockho = varIdThuockho;
			tdutruThuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				tdutruThuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tdutruThuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x060033BE RID: 13246 RVA: 0x000CB6A4 File Offset: 0x000C98A4
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[0];
			}
		}

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x060033BF RID: 13247 RVA: 0x000CB6C8 File Offset: 0x000C98C8
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[1];
			}
		}

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x060033C0 RID: 13248 RVA: 0x000CB6EC File Offset: 0x000C98EC
		public static TableSchema.TableColumn KieuThuocVtColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[2];
			}
		}

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x060033C1 RID: 13249 RVA: 0x000CB710 File Offset: 0x000C9910
		public static TableSchema.TableColumn SoluongDutruColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[3];
			}
		}

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x060033C2 RID: 13250 RVA: 0x000CB734 File Offset: 0x000C9934
		public static TableSchema.TableColumn IdKhonhanColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[4];
			}
		}

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x060033C3 RID: 13251 RVA: 0x000CB758 File Offset: 0x000C9958
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[5];
			}
		}

		// Token: 0x060033C4 RID: 13252 RVA: 0x000CB77C File Offset: 0x000C997C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x000CB794 File Offset: 0x000C9994
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060033C6 RID: 13254 RVA: 0x000CB7AC File Offset: 0x000C99AC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x000CB7B4 File Offset: 0x000C99B4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x000CB7BD File Offset: 0x000C99BD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060033C9 RID: 13257 RVA: 0x000CB7C6 File Offset: 0x000C99C6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x000CB7D0 File Offset: 0x000C99D0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060033CB RID: 13259 RVA: 0x000CB7E8 File Offset: 0x000C99E8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060033CC RID: 13260 RVA: 0x000CB800 File Offset: 0x000C9A00
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x000CB818 File Offset: 0x000C9A18
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x000CB830 File Offset: 0x000C9A30
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x000CB848 File Offset: 0x000C9A48
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060033D0 RID: 13264 RVA: 0x000CB85F File Offset: 0x000C9A5F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060033D1 RID: 13265 RVA: 0x000CB867 File Offset: 0x000C9A67
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060033D2 RID: 13266 RVA: 0x000CB86F File Offset: 0x000C9A6F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060033D3 RID: 13267 RVA: 0x000CB878 File Offset: 0x000C9A78
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060033D4 RID: 13268 RVA: 0x000CB890 File Offset: 0x000C9A90
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060033D5 RID: 13269 RVA: 0x000CB8A8 File Offset: 0x000C9AA8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060033D6 RID: 13270 RVA: 0x000CB8C0 File Offset: 0x000C9AC0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060033D7 RID: 13271 RVA: 0x000CB8D7 File Offset: 0x000C9AD7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060033D8 RID: 13272 RVA: 0x000CB8E4 File Offset: 0x000C9AE4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060033D9 RID: 13273 RVA: 0x000CB8FC File Offset: 0x000C9AFC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060033DA RID: 13274 RVA: 0x000CB914 File Offset: 0x000C9B14
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060033DB RID: 13275 RVA: 0x000CB92C File Offset: 0x000C9B2C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x000CB944 File Offset: 0x000C9B44
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x000CB95C File Offset: 0x000C9B5C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x000CB968 File Offset: 0x000C9B68
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x000CB97F File Offset: 0x000C9B7F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x000CB988 File Offset: 0x000C9B88
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x000CB994 File Offset: 0x000C9B94
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x000CB9AB File Offset: 0x000C9BAB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x000CB9B3 File Offset: 0x000C9BB3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x000CB9BB File Offset: 0x000C9BBB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x000CB9C4 File Offset: 0x000C9BC4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x000CB9DB File Offset: 0x000C9BDB
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x000CB9E4 File Offset: 0x000C9BE4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x000CB9FB File Offset: 0x000C9BFB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x000CBA04 File Offset: 0x000C9C04
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x000CBA1C File Offset: 0x000C9C1C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x000CBA34 File Offset: 0x000C9C34
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001B5 RID: 437
		public struct Columns
		{
			// Token: 0x04000934 RID: 2356
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000935 RID: 2357
			public static string IdKho = "id_kho";

			// Token: 0x04000936 RID: 2358
			public static string KieuThuocVt = "kieu_thuoc_vt";

			// Token: 0x04000937 RID: 2359
			public static string SoluongDutru = "soluong_dutru";

			// Token: 0x04000938 RID: 2360
			public static string IdKhonhan = "id_khonhan";

			// Token: 0x04000939 RID: 2361
			public static string IdThuockho = "id_thuockho";
		}
	}
}
