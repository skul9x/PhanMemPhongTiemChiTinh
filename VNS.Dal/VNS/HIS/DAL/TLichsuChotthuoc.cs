using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B8 RID: 440
	[Serializable]
	public class TLichsuChotthuoc : ActiveRecord<TLichsuChotthuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x060033F9 RID: 13305 RVA: 0x000CBDF8 File Offset: 0x000C9FF8
		public TLichsuChotthuoc()
		{
			TLichsuChotthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x000CBE17 File Offset: 0x000CA017
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x000CBE24 File Offset: 0x000CA024
		public TLichsuChotthuoc(bool useDatabaseDefaults)
		{
			TLichsuChotthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x000CBE56 File Offset: 0x000CA056
		public TLichsuChotthuoc(object keyID)
		{
			TLichsuChotthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x000CBE76 File Offset: 0x000CA076
		public TLichsuChotthuoc(string columnName, object columnValue)
		{
			TLichsuChotthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x000CBE97 File Offset: 0x000CA097
		protected static void SetSQLProps()
		{
			TLichsuChotthuoc.GetTableSchema();
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x000CBEA0 File Offset: 0x000CA0A0
		public static Query CreateQuery()
		{
			return new Query(TLichsuChotthuoc.Schema);
		}

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06003400 RID: 13312 RVA: 0x000CBEBC File Offset: 0x000CA0BC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TLichsuChotthuoc>.BaseSchema == null)
				{
					TLichsuChotthuoc.SetSQLProps();
				}
				return RecordBase<TLichsuChotthuoc>.BaseSchema;
			}
		}

		// Token: 0x06003401 RID: 13313 RVA: 0x000CBEE8 File Offset: 0x000CA0E8
		private static void GetTableSchema()
		{
			if (!RecordBase<TLichsuChotthuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_lichsu_chotthuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chot";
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
				tableColumn2.ColumnName = "ngay_chot";
				tableColumn2.DataType = DbType.DateTime;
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
				tableColumn3.ColumnName = "nguoi_chot";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "noitru";
				tableColumn4.DataType = DbType.Byte;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<TLichsuChotthuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_lichsu_chotthuoc", table);
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06003402 RID: 13314 RVA: 0x000CC128 File Offset: 0x000CA328
		// (set) Token: 0x06003403 RID: 13315 RVA: 0x000CC145 File Offset: 0x000CA345
		[XmlAttribute("IdChot")]
		[Bindable(true)]
		public int IdChot
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuChotthuoc.Columns.IdChot);
			}
			set
			{
				base.SetColumnValue(TLichsuChotthuoc.Columns.IdChot, value);
			}
		}

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x06003404 RID: 13316 RVA: 0x000CC15C File Offset: 0x000CA35C
		// (set) Token: 0x06003405 RID: 13317 RVA: 0x000CC179 File Offset: 0x000CA379
		[XmlAttribute("NgayChot")]
		[Bindable(true)]
		public DateTime NgayChot
		{
			get
			{
				return base.GetColumnValue<DateTime>(TLichsuChotthuoc.Columns.NgayChot);
			}
			set
			{
				base.SetColumnValue(TLichsuChotthuoc.Columns.NgayChot, value);
			}
		}

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x06003406 RID: 13318 RVA: 0x000CC190 File Offset: 0x000CA390
		// (set) Token: 0x06003407 RID: 13319 RVA: 0x000CC1AD File Offset: 0x000CA3AD
		[XmlAttribute("NguoiChot")]
		[Bindable(true)]
		public string NguoiChot
		{
			get
			{
				return base.GetColumnValue<string>(TLichsuChotthuoc.Columns.NguoiChot);
			}
			set
			{
				base.SetColumnValue(TLichsuChotthuoc.Columns.NguoiChot, value);
			}
		}

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x06003408 RID: 13320 RVA: 0x000CC1C0 File Offset: 0x000CA3C0
		// (set) Token: 0x06003409 RID: 13321 RVA: 0x000CC1DD File Offset: 0x000CA3DD
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(TLichsuChotthuoc.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(TLichsuChotthuoc.Columns.Noitru, value);
			}
		}

		// Token: 0x0600340A RID: 13322 RVA: 0x000CC1F4 File Offset: 0x000CA3F4
		public static void Insert(DateTime varNgayChot, string varNguoiChot, byte? varNoitru)
		{
			TLichsuChotthuoc tlichsuChotthuoc = new TLichsuChotthuoc();
			tlichsuChotthuoc.NgayChot = varNgayChot;
			tlichsuChotthuoc.NguoiChot = varNguoiChot;
			tlichsuChotthuoc.Noitru = varNoitru;
			if (HttpContext.Current != null)
			{
				tlichsuChotthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuChotthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600340B RID: 13323 RVA: 0x000CC260 File Offset: 0x000CA460
		public static void Update(int varIdChot, DateTime varNgayChot, string varNguoiChot, byte? varNoitru)
		{
			TLichsuChotthuoc tlichsuChotthuoc = new TLichsuChotthuoc();
			tlichsuChotthuoc.IdChot = varIdChot;
			tlichsuChotthuoc.NgayChot = varNgayChot;
			tlichsuChotthuoc.NguoiChot = varNguoiChot;
			tlichsuChotthuoc.Noitru = varNoitru;
			tlichsuChotthuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				tlichsuChotthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuChotthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x0600340C RID: 13324 RVA: 0x000CC2DC File Offset: 0x000CA4DC
		public static TableSchema.TableColumn IdChotColumn
		{
			get
			{
				return TLichsuChotthuoc.Schema.Columns[0];
			}
		}

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x0600340D RID: 13325 RVA: 0x000CC300 File Offset: 0x000CA500
		public static TableSchema.TableColumn NgayChotColumn
		{
			get
			{
				return TLichsuChotthuoc.Schema.Columns[1];
			}
		}

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x0600340E RID: 13326 RVA: 0x000CC324 File Offset: 0x000CA524
		public static TableSchema.TableColumn NguoiChotColumn
		{
			get
			{
				return TLichsuChotthuoc.Schema.Columns[2];
			}
		}

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x0600340F RID: 13327 RVA: 0x000CC348 File Offset: 0x000CA548
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return TLichsuChotthuoc.Schema.Columns[3];
			}
		}

		// Token: 0x06003410 RID: 13328 RVA: 0x000CC36C File Offset: 0x000CA56C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x000CC384 File Offset: 0x000CA584
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003412 RID: 13330 RVA: 0x000CC39C File Offset: 0x000CA59C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003413 RID: 13331 RVA: 0x000CC3A4 File Offset: 0x000CA5A4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003414 RID: 13332 RVA: 0x000CC3AD File Offset: 0x000CA5AD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x000CC3B6 File Offset: 0x000CA5B6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003416 RID: 13334 RVA: 0x000CC3C0 File Offset: 0x000CA5C0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003417 RID: 13335 RVA: 0x000CC3D8 File Offset: 0x000CA5D8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003418 RID: 13336 RVA: 0x000CC3F0 File Offset: 0x000CA5F0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x000CC408 File Offset: 0x000CA608
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x000CC420 File Offset: 0x000CA620
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x000CC438 File Offset: 0x000CA638
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x000CC44F File Offset: 0x000CA64F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600341D RID: 13341 RVA: 0x000CC457 File Offset: 0x000CA657
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600341E RID: 13342 RVA: 0x000CC45F File Offset: 0x000CA65F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600341F RID: 13343 RVA: 0x000CC468 File Offset: 0x000CA668
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x000CC480 File Offset: 0x000CA680
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x000CC498 File Offset: 0x000CA698
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x000CC4B0 File Offset: 0x000CA6B0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x000CC4C7 File Offset: 0x000CA6C7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x000CC4D4 File Offset: 0x000CA6D4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003425 RID: 13349 RVA: 0x000CC4EC File Offset: 0x000CA6EC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003426 RID: 13350 RVA: 0x000CC504 File Offset: 0x000CA704
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x000CC51C File Offset: 0x000CA71C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003428 RID: 13352 RVA: 0x000CC534 File Offset: 0x000CA734
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003429 RID: 13353 RVA: 0x000CC54C File Offset: 0x000CA74C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600342A RID: 13354 RVA: 0x000CC558 File Offset: 0x000CA758
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600342B RID: 13355 RVA: 0x000CC56F File Offset: 0x000CA76F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600342C RID: 13356 RVA: 0x000CC578 File Offset: 0x000CA778
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600342D RID: 13357 RVA: 0x000CC584 File Offset: 0x000CA784
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600342E RID: 13358 RVA: 0x000CC59B File Offset: 0x000CA79B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600342F RID: 13359 RVA: 0x000CC5A3 File Offset: 0x000CA7A3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003430 RID: 13360 RVA: 0x000CC5AB File Offset: 0x000CA7AB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003431 RID: 13361 RVA: 0x000CC5B4 File Offset: 0x000CA7B4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003432 RID: 13362 RVA: 0x000CC5CB File Offset: 0x000CA7CB
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003433 RID: 13363 RVA: 0x000CC5D4 File Offset: 0x000CA7D4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003434 RID: 13364 RVA: 0x000CC5EB File Offset: 0x000CA7EB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003435 RID: 13365 RVA: 0x000CC5F4 File Offset: 0x000CA7F4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003436 RID: 13366 RVA: 0x000CC60C File Offset: 0x000CA80C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003437 RID: 13367 RVA: 0x000CC624 File Offset: 0x000CA824
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001B9 RID: 441
		public struct Columns
		{
			// Token: 0x0400093C RID: 2364
			public static string IdChot = "id_chot";

			// Token: 0x0400093D RID: 2365
			public static string NgayChot = "ngay_chot";

			// Token: 0x0400093E RID: 2366
			public static string NguoiChot = "nguoi_chot";

			// Token: 0x0400093F RID: 2367
			public static string Noitru = "noitru";
		}
	}
}
