using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class DmucBhytChitraDacbiet : ActiveRecord<DmucBhytChitraDacbiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600014D RID: 333 RVA: 0x000059E0 File Offset: 0x00003BE0
		public DmucBhytChitraDacbiet()
		{
			DmucBhytChitraDacbiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000059FF File Offset: 0x00003BFF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00005A0C File Offset: 0x00003C0C
		public DmucBhytChitraDacbiet(bool useDatabaseDefaults)
		{
			DmucBhytChitraDacbiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00005A3E File Offset: 0x00003C3E
		public DmucBhytChitraDacbiet(object keyID)
		{
			DmucBhytChitraDacbiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00005A5E File Offset: 0x00003C5E
		public DmucBhytChitraDacbiet(string columnName, object columnValue)
		{
			DmucBhytChitraDacbiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00005A7F File Offset: 0x00003C7F
		protected static void SetSQLProps()
		{
			DmucBhytChitraDacbiet.GetTableSchema();
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00005A88 File Offset: 0x00003C88
		public static Query CreateQuery()
		{
			return new Query(DmucBhytChitraDacbiet.Schema);
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00005AA4 File Offset: 0x00003CA4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucBhytChitraDacbiet>.BaseSchema == null)
				{
					DmucBhytChitraDacbiet.SetSQLProps();
				}
				return RecordBase<DmucBhytChitraDacbiet>.BaseSchema;
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00005AD0 File Offset: 0x00003CD0
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucBhytChitraDacbiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_bhyt_chitra_dacbiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_doituong_kcb";
				tableColumn.DataType = DbType.AnsiString;
				tableColumn.MaxLength = 30;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_dichvu";
				tableColumn2.DataType = DbType.Int32;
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
				tableColumn3.ColumnName = "id_dichvu_chitiet";
				tableColumn3.DataType = DbType.Int32;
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
				tableColumn4.ColumnName = "tile_giam";
				tableColumn4.DataType = DbType.Decimal;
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
				tableColumn5.ColumnName = "dungtuyen_traituyen";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 2;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = true;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ma_loaithanhtoan";
				tableColumn6.DataType = DbType.Int32;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = true;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				RecordBase<DmucBhytChitraDacbiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_bhyt_chitra_dacbiet", table);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00005E08 File Offset: 0x00004008
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00005E25 File Offset: 0x00004025
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(DmucBhytChitraDacbiet.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00005E38 File Offset: 0x00004038
		// (set) Token: 0x06000159 RID: 345 RVA: 0x00005E55 File Offset: 0x00004055
		[Bindable(true)]
		[XmlAttribute("IdDichvu")]
		public int IdDichvu
		{
			get
			{
				return base.GetColumnValue<int>(DmucBhytChitraDacbiet.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.IdDichvu, value);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00005E6C File Offset: 0x0000406C
		// (set) Token: 0x0600015B RID: 347 RVA: 0x00005E89 File Offset: 0x00004089
		[XmlAttribute("IdDichvuChitiet")]
		[Bindable(true)]
		public int IdDichvuChitiet
		{
			get
			{
				return base.GetColumnValue<int>(DmucBhytChitraDacbiet.Columns.IdDichvuChitiet);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.IdDichvuChitiet, value);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00005EA0 File Offset: 0x000040A0
		// (set) Token: 0x0600015D RID: 349 RVA: 0x00005EBD File Offset: 0x000040BD
		[XmlAttribute("TileGiam")]
		[Bindable(true)]
		public decimal TileGiam
		{
			get
			{
				return base.GetColumnValue<decimal>(DmucBhytChitraDacbiet.Columns.TileGiam);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.TileGiam, value);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00005ED4 File Offset: 0x000040D4
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00005EF1 File Offset: 0x000040F1
		[XmlAttribute("DungtuyenTraituyen")]
		[Bindable(true)]
		public string DungtuyenTraituyen
		{
			get
			{
				return base.GetColumnValue<string>(DmucBhytChitraDacbiet.Columns.DungtuyenTraituyen);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.DungtuyenTraituyen, value);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00005F04 File Offset: 0x00004104
		// (set) Token: 0x06000161 RID: 353 RVA: 0x00005F21 File Offset: 0x00004121
		[Bindable(true)]
		[XmlAttribute("MaLoaithanhtoan")]
		public int MaLoaithanhtoan
		{
			get
			{
				return base.GetColumnValue<int>(DmucBhytChitraDacbiet.Columns.MaLoaithanhtoan);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.MaLoaithanhtoan, value);
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00005F38 File Offset: 0x00004138
		public static void Insert(string varMaDoituongKcb, int varIdDichvu, int varIdDichvuChitiet, decimal varTileGiam, string varDungtuyenTraituyen, int varMaLoaithanhtoan)
		{
			DmucBhytChitraDacbiet dmucBhytChitraDacbiet = new DmucBhytChitraDacbiet();
			dmucBhytChitraDacbiet.MaDoituongKcb = varMaDoituongKcb;
			dmucBhytChitraDacbiet.IdDichvu = varIdDichvu;
			dmucBhytChitraDacbiet.IdDichvuChitiet = varIdDichvuChitiet;
			dmucBhytChitraDacbiet.TileGiam = varTileGiam;
			dmucBhytChitraDacbiet.DungtuyenTraituyen = varDungtuyenTraituyen;
			dmucBhytChitraDacbiet.MaLoaithanhtoan = varMaLoaithanhtoan;
			if (HttpContext.Current != null)
			{
				dmucBhytChitraDacbiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBhytChitraDacbiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00005FC0 File Offset: 0x000041C0
		public static void Update(string varMaDoituongKcb, int varIdDichvu, int varIdDichvuChitiet, decimal varTileGiam, string varDungtuyenTraituyen, int varMaLoaithanhtoan)
		{
			DmucBhytChitraDacbiet dmucBhytChitraDacbiet = new DmucBhytChitraDacbiet();
			dmucBhytChitraDacbiet.MaDoituongKcb = varMaDoituongKcb;
			dmucBhytChitraDacbiet.IdDichvu = varIdDichvu;
			dmucBhytChitraDacbiet.IdDichvuChitiet = varIdDichvuChitiet;
			dmucBhytChitraDacbiet.TileGiam = varTileGiam;
			dmucBhytChitraDacbiet.DungtuyenTraituyen = varDungtuyenTraituyen;
			dmucBhytChitraDacbiet.MaLoaithanhtoan = varMaLoaithanhtoan;
			dmucBhytChitraDacbiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucBhytChitraDacbiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBhytChitraDacbiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00006050 File Offset: 0x00004250
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[0];
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00006074 File Offset: 0x00004274
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[1];
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00006098 File Offset: 0x00004298
		public static TableSchema.TableColumn IdDichvuChitietColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[2];
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000167 RID: 359 RVA: 0x000060BC File Offset: 0x000042BC
		public static TableSchema.TableColumn TileGiamColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[3];
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000168 RID: 360 RVA: 0x000060E0 File Offset: 0x000042E0
		public static TableSchema.TableColumn DungtuyenTraituyenColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[4];
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00006104 File Offset: 0x00004304
		public static TableSchema.TableColumn MaLoaithanhtoanColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[5];
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00006128 File Offset: 0x00004328
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00006140 File Offset: 0x00004340
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00006158 File Offset: 0x00004358
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00006160 File Offset: 0x00004360
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00006169 File Offset: 0x00004369
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00006172 File Offset: 0x00004372
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000617C File Offset: 0x0000437C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00006194 File Offset: 0x00004394
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000061AC File Offset: 0x000043AC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000061C4 File Offset: 0x000043C4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000061DC File Offset: 0x000043DC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000061F4 File Offset: 0x000043F4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000620B File Offset: 0x0000440B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00006213 File Offset: 0x00004413
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000621B File Offset: 0x0000441B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00006224 File Offset: 0x00004424
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000623C File Offset: 0x0000443C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00006254 File Offset: 0x00004454
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000626C File Offset: 0x0000446C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00006283 File Offset: 0x00004483
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00006290 File Offset: 0x00004490
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000062A8 File Offset: 0x000044A8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000062C0 File Offset: 0x000044C0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000062D8 File Offset: 0x000044D8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000062F0 File Offset: 0x000044F0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00006308 File Offset: 0x00004508
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006314 File Offset: 0x00004514
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000632B File Offset: 0x0000452B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006334 File Offset: 0x00004534
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006340 File Offset: 0x00004540
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00006357 File Offset: 0x00004557
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000635F File Offset: 0x0000455F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00006367 File Offset: 0x00004567
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00006370 File Offset: 0x00004570
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00006387 File Offset: 0x00004587
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00006390 File Offset: 0x00004590
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000063A7 File Offset: 0x000045A7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000063B0 File Offset: 0x000045B0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x000063C8 File Offset: 0x000045C8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000063E0 File Offset: 0x000045E0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000014 RID: 20
		public struct Columns
		{
			// Token: 0x040000BC RID: 188
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x040000BD RID: 189
			public static string IdDichvu = "id_dichvu";

			// Token: 0x040000BE RID: 190
			public static string IdDichvuChitiet = "id_dichvu_chitiet";

			// Token: 0x040000BF RID: 191
			public static string TileGiam = "tile_giam";

			// Token: 0x040000C0 RID: 192
			public static string DungtuyenTraituyen = "dungtuyen_traituyen";

			// Token: 0x040000C1 RID: 193
			public static string MaLoaithanhtoan = "ma_loaithanhtoan";
		}
	}
}
