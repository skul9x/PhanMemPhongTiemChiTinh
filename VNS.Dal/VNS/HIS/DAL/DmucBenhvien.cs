using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class DmucBenhvien : ActiveRecord<DmucBenhvien>, IActiveRecord, IRecordBase
	{
		// Token: 0x060000F9 RID: 249 RVA: 0x00004B80 File Offset: 0x00002D80
		public DmucBenhvien()
		{
			DmucBenhvien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00004B9F File Offset: 0x00002D9F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00004BAC File Offset: 0x00002DAC
		public DmucBenhvien(bool useDatabaseDefaults)
		{
			DmucBenhvien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00004BDE File Offset: 0x00002DDE
		public DmucBenhvien(object keyID)
		{
			DmucBenhvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00004BFE File Offset: 0x00002DFE
		public DmucBenhvien(string columnName, object columnValue)
		{
			DmucBenhvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00004C1F File Offset: 0x00002E1F
		protected static void SetSQLProps()
		{
			DmucBenhvien.GetTableSchema();
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00004C28 File Offset: 0x00002E28
		public static Query CreateQuery()
		{
			return new Query(DmucBenhvien.Schema);
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00004C44 File Offset: 0x00002E44
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucBenhvien>.BaseSchema == null)
				{
					DmucBenhvien.SetSQLProps();
				}
				return RecordBase<DmucBenhvien>.BaseSchema;
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00004C70 File Offset: 0x00002E70
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucBenhvien>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_benhvien", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_benhvien";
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
				tableColumn2.ColumnName = "ma_benhvien";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_benhvien";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 200;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_thanhpho";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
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
				tableColumn6.ColumnName = "tuyen";
				tableColumn6.DataType = DbType.AnsiString;
				tableColumn6.MaxLength = 10;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ghichu";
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
				RecordBase<DmucBenhvien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_benhvien", table);
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00005030 File Offset: 0x00003230
		// (set) Token: 0x06000103 RID: 259 RVA: 0x0000504D File Offset: 0x0000324D
		[XmlAttribute("IdBenhvien")]
		[Bindable(true)]
		public int IdBenhvien
		{
			get
			{
				return base.GetColumnValue<int>(DmucBenhvien.Columns.IdBenhvien);
			}
			set
			{
				base.SetColumnValue(DmucBenhvien.Columns.IdBenhvien, value);
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00005064 File Offset: 0x00003264
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00005081 File Offset: 0x00003281
		[XmlAttribute("MaBenhvien")]
		[Bindable(true)]
		public string MaBenhvien
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenhvien.Columns.MaBenhvien);
			}
			set
			{
				base.SetColumnValue(DmucBenhvien.Columns.MaBenhvien, value);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00005094 File Offset: 0x00003294
		// (set) Token: 0x06000107 RID: 263 RVA: 0x000050B1 File Offset: 0x000032B1
		[XmlAttribute("TenBenhvien")]
		[Bindable(true)]
		public string TenBenhvien
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenhvien.Columns.TenBenhvien);
			}
			set
			{
				base.SetColumnValue(DmucBenhvien.Columns.TenBenhvien, value);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000050C4 File Offset: 0x000032C4
		// (set) Token: 0x06000109 RID: 265 RVA: 0x000050E1 File Offset: 0x000032E1
		[Bindable(true)]
		[XmlAttribute("MaThanhpho")]
		public string MaThanhpho
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenhvien.Columns.MaThanhpho);
			}
			set
			{
				base.SetColumnValue(DmucBenhvien.Columns.MaThanhpho, value);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600010A RID: 266 RVA: 0x000050F4 File Offset: 0x000032F4
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00005111 File Offset: 0x00003311
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short? SttHthi
		{
			get
			{
				return base.GetColumnValue<short?>(DmucBenhvien.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucBenhvien.Columns.SttHthi, value);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00005128 File Offset: 0x00003328
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00005145 File Offset: 0x00003345
		[XmlAttribute("Tuyen")]
		[Bindable(true)]
		public string Tuyen
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenhvien.Columns.Tuyen);
			}
			set
			{
				base.SetColumnValue(DmucBenhvien.Columns.Tuyen, value);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00005158 File Offset: 0x00003358
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00005175 File Offset: 0x00003375
		[XmlAttribute("Ghichu")]
		[Bindable(true)]
		public string Ghichu
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenhvien.Columns.Ghichu);
			}
			set
			{
				base.SetColumnValue(DmucBenhvien.Columns.Ghichu, value);
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00005188 File Offset: 0x00003388
		public static void Insert(string varMaBenhvien, string varTenBenhvien, string varMaThanhpho, short? varSttHthi, string varTuyen, string varGhichu)
		{
			DmucBenhvien dmucBenhvien = new DmucBenhvien();
			dmucBenhvien.MaBenhvien = varMaBenhvien;
			dmucBenhvien.TenBenhvien = varTenBenhvien;
			dmucBenhvien.MaThanhpho = varMaThanhpho;
			dmucBenhvien.SttHthi = varSttHthi;
			dmucBenhvien.Tuyen = varTuyen;
			dmucBenhvien.Ghichu = varGhichu;
			if (HttpContext.Current != null)
			{
				dmucBenhvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBenhvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00005210 File Offset: 0x00003410
		public static void Update(int varIdBenhvien, string varMaBenhvien, string varTenBenhvien, string varMaThanhpho, short? varSttHthi, string varTuyen, string varGhichu)
		{
			DmucBenhvien dmucBenhvien = new DmucBenhvien();
			dmucBenhvien.IdBenhvien = varIdBenhvien;
			dmucBenhvien.MaBenhvien = varMaBenhvien;
			dmucBenhvien.TenBenhvien = varTenBenhvien;
			dmucBenhvien.MaThanhpho = varMaThanhpho;
			dmucBenhvien.SttHthi = varSttHthi;
			dmucBenhvien.Tuyen = varTuyen;
			dmucBenhvien.Ghichu = varGhichu;
			dmucBenhvien.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucBenhvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBenhvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000112 RID: 274 RVA: 0x000052A8 File Offset: 0x000034A8
		public static TableSchema.TableColumn IdBenhvienColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[0];
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000052CC File Offset: 0x000034CC
		public static TableSchema.TableColumn MaBenhvienColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[1];
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000114 RID: 276 RVA: 0x000052F0 File Offset: 0x000034F0
		public static TableSchema.TableColumn TenBenhvienColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[2];
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00005314 File Offset: 0x00003514
		public static TableSchema.TableColumn MaThanhphoColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[3];
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00005338 File Offset: 0x00003538
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[4];
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000117 RID: 279 RVA: 0x0000535C File Offset: 0x0000355C
		public static TableSchema.TableColumn TuyenColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[5];
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00005380 File Offset: 0x00003580
		public static TableSchema.TableColumn GhichuColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[6];
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000053A4 File Offset: 0x000035A4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000053BC File Offset: 0x000035BC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000053D4 File Offset: 0x000035D4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000053DC File Offset: 0x000035DC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000053E5 File Offset: 0x000035E5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000053EE File Offset: 0x000035EE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000053F8 File Offset: 0x000035F8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00005410 File Offset: 0x00003610
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00005428 File Offset: 0x00003628
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005440 File Offset: 0x00003640
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005458 File Offset: 0x00003658
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005470 File Offset: 0x00003670
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005487 File Offset: 0x00003687
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000548F File Offset: 0x0000368F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00005497 File Offset: 0x00003697
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000054A0 File Offset: 0x000036A0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000054B8 File Offset: 0x000036B8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000054D0 File Offset: 0x000036D0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000054E8 File Offset: 0x000036E8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000054FF File Offset: 0x000036FF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000550C File Offset: 0x0000370C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00005524 File Offset: 0x00003724
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000553C File Offset: 0x0000373C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00005554 File Offset: 0x00003754
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000556C File Offset: 0x0000376C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00005584 File Offset: 0x00003784
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00005590 File Offset: 0x00003790
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000055A7 File Offset: 0x000037A7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000055B0 File Offset: 0x000037B0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000055BC File Offset: 0x000037BC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000055D3 File Offset: 0x000037D3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000055DB File Offset: 0x000037DB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000055E3 File Offset: 0x000037E3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000055EC File Offset: 0x000037EC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00005603 File Offset: 0x00003803
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000560C File Offset: 0x0000380C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00005623 File Offset: 0x00003823
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000562C File Offset: 0x0000382C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00005644 File Offset: 0x00003844
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000565C File Offset: 0x0000385C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000010 RID: 16
		public struct Columns
		{
			// Token: 0x040000B3 RID: 179
			public static string IdBenhvien = "id_benhvien";

			// Token: 0x040000B4 RID: 180
			public static string MaBenhvien = "ma_benhvien";

			// Token: 0x040000B5 RID: 181
			public static string TenBenhvien = "ten_benhvien";

			// Token: 0x040000B6 RID: 182
			public static string MaThanhpho = "ma_thanhpho";

			// Token: 0x040000B7 RID: 183
			public static string SttHthi = "stt_hthi";

			// Token: 0x040000B8 RID: 184
			public static string Tuyen = "tuyen";

			// Token: 0x040000B9 RID: 185
			public static string Ghichu = "ghichu";
		}
	}
}
