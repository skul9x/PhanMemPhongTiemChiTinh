using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class DmucBenh : ActiveRecord<DmucBenh>, IActiveRecord, IRecordBase
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x0000486C File Offset: 0x00002A6C
		public DmucBenh()
		{
			DmucBenh.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000488B File Offset: 0x00002A8B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00004898 File Offset: 0x00002A98
		public DmucBenh(bool useDatabaseDefaults)
		{
			DmucBenh.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000048CA File Offset: 0x00002ACA
		public DmucBenh(object keyID)
		{
			DmucBenh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000048EA File Offset: 0x00002AEA
		public DmucBenh(string columnName, object columnValue)
		{
			DmucBenh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000490B File Offset: 0x00002B0B
		protected static void SetSQLProps()
		{
			DmucBenh.GetTableSchema();
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00004914 File Offset: 0x00002B14
		public static Query CreateQuery()
		{
			return new Query(DmucBenh.Schema);
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00004930 File Offset: 0x00002B30
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucBenh>.BaseSchema == null)
				{
					DmucBenh.SetSQLProps();
				}
				return RecordBase<DmucBenh>.BaseSchema;
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000495C File Offset: 0x00002B5C
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucBenh>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_benh", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_benh";
				tableColumn.DataType = DbType.Int16;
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
				tableColumn2.ColumnName = "ma_benh";
				tableColumn2.DataType = DbType.AnsiString;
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
				tableColumn3.ColumnName = "ma_loaibenh";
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
				tableColumn4.ColumnName = "ten_benh";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 300;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "mota_them";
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
				tableColumn6.ColumnName = "viettat";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				RecordBase<DmucBenh>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_benh", table);
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00004CA0 File Offset: 0x00002EA0
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00004CBD File Offset: 0x00002EBD
		[XmlAttribute("IdBenh")]
		[Bindable(true)]
		public short IdBenh
		{
			get
			{
				return base.GetColumnValue<short>(DmucBenh.Columns.IdBenh);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.IdBenh, value);
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00004CD4 File Offset: 0x00002ED4
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00004CF1 File Offset: 0x00002EF1
		[XmlAttribute("MaBenh")]
		[Bindable(true)]
		public string MaBenh
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenh.Columns.MaBenh);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.MaBenh, value);
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00004D04 File Offset: 0x00002F04
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00004D21 File Offset: 0x00002F21
		[Bindable(true)]
		[XmlAttribute("MaLoaibenh")]
		public string MaLoaibenh
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenh.Columns.MaLoaibenh);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.MaLoaibenh, value);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00004D34 File Offset: 0x00002F34
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00004D51 File Offset: 0x00002F51
		[XmlAttribute("TenBenh")]
		[Bindable(true)]
		public string TenBenh
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenh.Columns.TenBenh);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.TenBenh, value);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00004D64 File Offset: 0x00002F64
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00004D81 File Offset: 0x00002F81
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenh.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.MotaThem, value);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00004D94 File Offset: 0x00002F94
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00004DB1 File Offset: 0x00002FB1
		[Bindable(true)]
		[XmlAttribute("Viettat")]
		public string Viettat
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenh.Columns.Viettat);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.Viettat, value);
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00004DC4 File Offset: 0x00002FC4
		public static void Insert(string varMaBenh, string varMaLoaibenh, string varTenBenh, string varMotaThem, string varViettat)
		{
			DmucBenh dmucBenh = new DmucBenh();
			dmucBenh.MaBenh = varMaBenh;
			dmucBenh.MaLoaibenh = varMaLoaibenh;
			dmucBenh.TenBenh = varTenBenh;
			dmucBenh.MotaThem = varMotaThem;
			dmucBenh.Viettat = varViettat;
			if (HttpContext.Current != null)
			{
				dmucBenh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBenh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00004E40 File Offset: 0x00003040
		public static void Update(short varIdBenh, string varMaBenh, string varMaLoaibenh, string varTenBenh, string varMotaThem, string varViettat)
		{
			DmucBenh dmucBenh = new DmucBenh();
			dmucBenh.IdBenh = varIdBenh;
			dmucBenh.MaBenh = varMaBenh;
			dmucBenh.MaLoaibenh = varMaLoaibenh;
			dmucBenh.TenBenh = varTenBenh;
			dmucBenh.MotaThem = varMotaThem;
			dmucBenh.Viettat = varViettat;
			dmucBenh.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucBenh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBenh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00004ED0 File Offset: 0x000030D0
		public static TableSchema.TableColumn IdBenhColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[0];
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00004EF4 File Offset: 0x000030F4
		public static TableSchema.TableColumn MaBenhColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[1];
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00004F18 File Offset: 0x00003118
		public static TableSchema.TableColumn MaLoaibenhColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[2];
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00004F3C File Offset: 0x0000313C
		public static TableSchema.TableColumn TenBenhColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[3];
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00004F60 File Offset: 0x00003160
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[4];
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00004F84 File Offset: 0x00003184
		public static TableSchema.TableColumn ViettatColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[5];
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00004FA8 File Offset: 0x000031A8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00004FC0 File Offset: 0x000031C0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00004FD8 File Offset: 0x000031D8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00004FE0 File Offset: 0x000031E0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00004FE9 File Offset: 0x000031E9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00004FF2 File Offset: 0x000031F2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00004FFC File Offset: 0x000031FC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00005014 File Offset: 0x00003214
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000502C File Offset: 0x0000322C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00005044 File Offset: 0x00003244
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000505C File Offset: 0x0000325C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00005074 File Offset: 0x00003274
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000508B File Offset: 0x0000328B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00005093 File Offset: 0x00003293
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000509B File Offset: 0x0000329B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000050A4 File Offset: 0x000032A4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000050BC File Offset: 0x000032BC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000050D4 File Offset: 0x000032D4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000050EC File Offset: 0x000032EC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00005103 File Offset: 0x00003303
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005110 File Offset: 0x00003310
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00005128 File Offset: 0x00003328
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005140 File Offset: 0x00003340
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005158 File Offset: 0x00003358
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00005170 File Offset: 0x00003370
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005188 File Offset: 0x00003388
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00005194 File Offset: 0x00003394
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000051AB File Offset: 0x000033AB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000051B4 File Offset: 0x000033B4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000051C0 File Offset: 0x000033C0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000051D7 File Offset: 0x000033D7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000051DF File Offset: 0x000033DF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000051E7 File Offset: 0x000033E7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000051F0 File Offset: 0x000033F0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00005207 File Offset: 0x00003407
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00005210 File Offset: 0x00003410
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005227 File Offset: 0x00003427
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005230 File Offset: 0x00003430
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005248 File Offset: 0x00003448
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005260 File Offset: 0x00003460
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200000C RID: 12
		public struct Columns
		{
			// Token: 0x040000E4 RID: 228
			public static string IdBenh = "id_benh";

			// Token: 0x040000E5 RID: 229
			public static string MaBenh = "ma_benh";

			// Token: 0x040000E6 RID: 230
			public static string MaLoaibenh = "ma_loaibenh";

			// Token: 0x040000E7 RID: 231
			public static string TenBenh = "ten_benh";

			// Token: 0x040000E8 RID: 232
			public static string MotaThem = "mota_them";

			// Token: 0x040000E9 RID: 233
			public static string Viettat = "viettat";
		}
	}
}
