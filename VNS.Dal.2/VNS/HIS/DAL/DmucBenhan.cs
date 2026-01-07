using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class DmucBenhan : ActiveRecord<DmucBenhan>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000129 RID: 297 RVA: 0x000053BC File Offset: 0x000035BC
		public DmucBenhan()
		{
			DmucBenhan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000053DB File Offset: 0x000035DB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000053E8 File Offset: 0x000035E8
		public DmucBenhan(bool useDatabaseDefaults)
		{
			DmucBenhan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000541A File Offset: 0x0000361A
		public DmucBenhan(object keyID)
		{
			DmucBenhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000543A File Offset: 0x0000363A
		public DmucBenhan(string columnName, object columnValue)
		{
			DmucBenhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000545B File Offset: 0x0000365B
		protected static void SetSQLProps()
		{
			DmucBenhan.GetTableSchema();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00005464 File Offset: 0x00003664
		public static Query CreateQuery()
		{
			return new Query(DmucBenhan.Schema);
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00005480 File Offset: 0x00003680
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucBenhan>.BaseSchema == null)
				{
					DmucBenhan.SetSQLProps();
				}
				return RecordBase<DmucBenhan>.BaseSchema;
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000054AC File Offset: 0x000036AC
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucBenhan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_benhan", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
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
				tableColumn2.ColumnName = "nhom_ba";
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
				tableColumn3.ColumnName = "ma_benhan";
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
				tableColumn4.ColumnName = "ten_benhan";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_gioitinh";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "((2))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "stt_hienthi";
				tableColumn6.DataType = DbType.Int16;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "trangthai";
				tableColumn7.DataType = DbType.Byte;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ngay_tao";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 10;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<DmucBenhan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_benhan", table);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000132 RID: 306 RVA: 0x000058E4 File Offset: 0x00003AE4
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00005901 File Offset: 0x00003B01
		[Bindable(true)]
		[XmlAttribute("Id")]
		public short Id
		{
			get
			{
				return base.GetColumnValue<short>(DmucBenhan.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DmucBenhan.Columns.Id, value);
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00005918 File Offset: 0x00003B18
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00005935 File Offset: 0x00003B35
		[Bindable(true)]
		[XmlAttribute("NhomBa")]
		public string NhomBa
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenhan.Columns.NhomBa);
			}
			set
			{
				base.SetColumnValue(DmucBenhan.Columns.NhomBa, value);
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00005948 File Offset: 0x00003B48
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00005965 File Offset: 0x00003B65
		[XmlAttribute("MaBenhan")]
		[Bindable(true)]
		public string MaBenhan
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenhan.Columns.MaBenhan);
			}
			set
			{
				base.SetColumnValue(DmucBenhan.Columns.MaBenhan, value);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00005978 File Offset: 0x00003B78
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00005995 File Offset: 0x00003B95
		[Bindable(true)]
		[XmlAttribute("TenBenhan")]
		public string TenBenhan
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenhan.Columns.TenBenhan);
			}
			set
			{
				base.SetColumnValue(DmucBenhan.Columns.TenBenhan, value);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000059A8 File Offset: 0x00003BA8
		// (set) Token: 0x0600013B RID: 315 RVA: 0x000059C5 File Offset: 0x00003BC5
		[XmlAttribute("IdGioitinh")]
		[Bindable(true)]
		public short? IdGioitinh
		{
			get
			{
				return base.GetColumnValue<short?>(DmucBenhan.Columns.IdGioitinh);
			}
			set
			{
				base.SetColumnValue(DmucBenhan.Columns.IdGioitinh, value);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600013C RID: 316 RVA: 0x000059DC File Offset: 0x00003BDC
		// (set) Token: 0x0600013D RID: 317 RVA: 0x000059F9 File Offset: 0x00003BF9
		[XmlAttribute("SttHienthi")]
		[Bindable(true)]
		public short? SttHienthi
		{
			get
			{
				return base.GetColumnValue<short?>(DmucBenhan.Columns.SttHienthi);
			}
			set
			{
				base.SetColumnValue(DmucBenhan.Columns.SttHienthi, value);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00005A10 File Offset: 0x00003C10
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00005A2D File Offset: 0x00003C2D
		[XmlAttribute("Trangthai")]
		[Bindable(true)]
		public byte? Trangthai
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucBenhan.Columns.Trangthai);
			}
			set
			{
				base.SetColumnValue(DmucBenhan.Columns.Trangthai, value);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00005A44 File Offset: 0x00003C44
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00005A61 File Offset: 0x00003C61
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public string NgayTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenhan.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucBenhan.Columns.NgayTao, value);
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00005A74 File Offset: 0x00003C74
		public static void Insert(string varNhomBa, string varMaBenhan, string varTenBenhan, short? varIdGioitinh, short? varSttHienthi, byte? varTrangthai, string varNgayTao)
		{
			DmucBenhan dmucBenhan = new DmucBenhan();
			dmucBenhan.NhomBa = varNhomBa;
			dmucBenhan.MaBenhan = varMaBenhan;
			dmucBenhan.TenBenhan = varTenBenhan;
			dmucBenhan.IdGioitinh = varIdGioitinh;
			dmucBenhan.SttHienthi = varSttHienthi;
			dmucBenhan.Trangthai = varTrangthai;
			dmucBenhan.NgayTao = varNgayTao;
			if (HttpContext.Current != null)
			{
				dmucBenhan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBenhan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00005B04 File Offset: 0x00003D04
		public static void Update(short varId, string varNhomBa, string varMaBenhan, string varTenBenhan, short? varIdGioitinh, short? varSttHienthi, byte? varTrangthai, string varNgayTao)
		{
			DmucBenhan dmucBenhan = new DmucBenhan();
			dmucBenhan.Id = varId;
			dmucBenhan.NhomBa = varNhomBa;
			dmucBenhan.MaBenhan = varMaBenhan;
			dmucBenhan.TenBenhan = varTenBenhan;
			dmucBenhan.IdGioitinh = varIdGioitinh;
			dmucBenhan.SttHienthi = varSttHienthi;
			dmucBenhan.Trangthai = varTrangthai;
			dmucBenhan.NgayTao = varNgayTao;
			dmucBenhan.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucBenhan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBenhan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00005BA4 File Offset: 0x00003DA4
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DmucBenhan.Schema.Columns[0];
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00005BC8 File Offset: 0x00003DC8
		public static TableSchema.TableColumn NhomBaColumn
		{
			get
			{
				return DmucBenhan.Schema.Columns[1];
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00005BEC File Offset: 0x00003DEC
		public static TableSchema.TableColumn MaBenhanColumn
		{
			get
			{
				return DmucBenhan.Schema.Columns[2];
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00005C10 File Offset: 0x00003E10
		public static TableSchema.TableColumn TenBenhanColumn
		{
			get
			{
				return DmucBenhan.Schema.Columns[3];
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00005C34 File Offset: 0x00003E34
		public static TableSchema.TableColumn IdGioitinhColumn
		{
			get
			{
				return DmucBenhan.Schema.Columns[4];
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00005C58 File Offset: 0x00003E58
		public static TableSchema.TableColumn SttHienthiColumn
		{
			get
			{
				return DmucBenhan.Schema.Columns[5];
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00005C7C File Offset: 0x00003E7C
		public static TableSchema.TableColumn TrangthaiColumn
		{
			get
			{
				return DmucBenhan.Schema.Columns[6];
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00005CA0 File Offset: 0x00003EA0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucBenhan.Schema.Columns[7];
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00005CC4 File Offset: 0x00003EC4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00005CDC File Offset: 0x00003EDC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00005CF4 File Offset: 0x00003EF4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00005CFC File Offset: 0x00003EFC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00005D05 File Offset: 0x00003F05
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00005D0E File Offset: 0x00003F0E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00005D18 File Offset: 0x00003F18
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00005D30 File Offset: 0x00003F30
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00005D48 File Offset: 0x00003F48
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00005D60 File Offset: 0x00003F60
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00005D78 File Offset: 0x00003F78
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00005D90 File Offset: 0x00003F90
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00005DA7 File Offset: 0x00003FA7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00005DAF File Offset: 0x00003FAF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00005DB7 File Offset: 0x00003FB7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00005DC0 File Offset: 0x00003FC0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00005DD8 File Offset: 0x00003FD8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00005DF0 File Offset: 0x00003FF0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00005E08 File Offset: 0x00004008
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00005E1F File Offset: 0x0000401F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00005E2C File Offset: 0x0000402C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00005E44 File Offset: 0x00004044
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00005E5C File Offset: 0x0000405C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00005E74 File Offset: 0x00004074
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00005E8C File Offset: 0x0000408C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00005EA4 File Offset: 0x000040A4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00005EB0 File Offset: 0x000040B0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00005EC7 File Offset: 0x000040C7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00005ED0 File Offset: 0x000040D0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00005EDC File Offset: 0x000040DC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00005EF3 File Offset: 0x000040F3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00005EFB File Offset: 0x000040FB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00005F03 File Offset: 0x00004103
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00005F0C File Offset: 0x0000410C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00005F23 File Offset: 0x00004123
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00005F2C File Offset: 0x0000412C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00005F43 File Offset: 0x00004143
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00005F4C File Offset: 0x0000414C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00005F64 File Offset: 0x00004164
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00005F7C File Offset: 0x0000417C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200000F RID: 15
		public struct Columns
		{
			// Token: 0x040000EA RID: 234
			public static string Id = "id";

			// Token: 0x040000EB RID: 235
			public static string NhomBa = "nhom_ba";

			// Token: 0x040000EC RID: 236
			public static string MaBenhan = "ma_benhan";

			// Token: 0x040000ED RID: 237
			public static string TenBenhan = "ten_benhan";

			// Token: 0x040000EE RID: 238
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x040000EF RID: 239
			public static string SttHienthi = "stt_hienthi";

			// Token: 0x040000F0 RID: 240
			public static string Trangthai = "trangthai";

			// Token: 0x040000F1 RID: 241
			public static string NgayTao = "ngay_tao";
		}
	}
}
