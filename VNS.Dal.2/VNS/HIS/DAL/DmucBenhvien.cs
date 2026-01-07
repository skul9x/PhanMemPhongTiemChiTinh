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
	public class DmucBenhvien : ActiveRecord<DmucBenhvien>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000189 RID: 393 RVA: 0x00006520 File Offset: 0x00004720
		public DmucBenhvien()
		{
			DmucBenhvien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000653F File Offset: 0x0000473F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000654C File Offset: 0x0000474C
		public DmucBenhvien(bool useDatabaseDefaults)
		{
			DmucBenhvien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000657E File Offset: 0x0000477E
		public DmucBenhvien(object keyID)
		{
			DmucBenhvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000659E File Offset: 0x0000479E
		public DmucBenhvien(string columnName, object columnValue)
		{
			DmucBenhvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000065BF File Offset: 0x000047BF
		protected static void SetSQLProps()
		{
			DmucBenhvien.GetTableSchema();
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000065C8 File Offset: 0x000047C8
		public static Query CreateQuery()
		{
			return new Query(DmucBenhvien.Schema);
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000190 RID: 400 RVA: 0x000065E4 File Offset: 0x000047E4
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

		// Token: 0x06000191 RID: 401 RVA: 0x00006610 File Offset: 0x00004810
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
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "trangthai";
				tableColumn8.DataType = DbType.Boolean;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<DmucBenhvien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_benhvien", table);
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00006A4C File Offset: 0x00004C4C
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00006A69 File Offset: 0x00004C69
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

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00006A80 File Offset: 0x00004C80
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00006A9D File Offset: 0x00004C9D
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

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00006AB0 File Offset: 0x00004CB0
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00006ACD File Offset: 0x00004CCD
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

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00006AE0 File Offset: 0x00004CE0
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00006AFD File Offset: 0x00004CFD
		[XmlAttribute("MaThanhpho")]
		[Bindable(true)]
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

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00006B10 File Offset: 0x00004D10
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00006B2D File Offset: 0x00004D2D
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

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00006B44 File Offset: 0x00004D44
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00006B61 File Offset: 0x00004D61
		[Bindable(true)]
		[XmlAttribute("Tuyen")]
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

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00006B74 File Offset: 0x00004D74
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00006B91 File Offset: 0x00004D91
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

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00006BA4 File Offset: 0x00004DA4
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00006BC1 File Offset: 0x00004DC1
		[Bindable(true)]
		[XmlAttribute("Trangthai")]
		public bool? Trangthai
		{
			get
			{
				return base.GetColumnValue<bool?>(DmucBenhvien.Columns.Trangthai);
			}
			set
			{
				base.SetColumnValue(DmucBenhvien.Columns.Trangthai, value);
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00006BD8 File Offset: 0x00004DD8
		public static void Insert(string varMaBenhvien, string varTenBenhvien, string varMaThanhpho, short? varSttHthi, string varTuyen, string varGhichu, bool? varTrangthai)
		{
			DmucBenhvien dmucBenhvien = new DmucBenhvien();
			dmucBenhvien.MaBenhvien = varMaBenhvien;
			dmucBenhvien.TenBenhvien = varTenBenhvien;
			dmucBenhvien.MaThanhpho = varMaThanhpho;
			dmucBenhvien.SttHthi = varSttHthi;
			dmucBenhvien.Tuyen = varTuyen;
			dmucBenhvien.Ghichu = varGhichu;
			dmucBenhvien.Trangthai = varTrangthai;
			if (HttpContext.Current != null)
			{
				dmucBenhvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBenhvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00006C68 File Offset: 0x00004E68
		public static void Update(int varIdBenhvien, string varMaBenhvien, string varTenBenhvien, string varMaThanhpho, short? varSttHthi, string varTuyen, string varGhichu, bool? varTrangthai)
		{
			DmucBenhvien dmucBenhvien = new DmucBenhvien();
			dmucBenhvien.IdBenhvien = varIdBenhvien;
			dmucBenhvien.MaBenhvien = varMaBenhvien;
			dmucBenhvien.TenBenhvien = varTenBenhvien;
			dmucBenhvien.MaThanhpho = varMaThanhpho;
			dmucBenhvien.SttHthi = varSttHthi;
			dmucBenhvien.Tuyen = varTuyen;
			dmucBenhvien.Ghichu = varGhichu;
			dmucBenhvien.Trangthai = varTrangthai;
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

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00006D08 File Offset: 0x00004F08
		public static TableSchema.TableColumn IdBenhvienColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[0];
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00006D2C File Offset: 0x00004F2C
		public static TableSchema.TableColumn MaBenhvienColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[1];
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00006D50 File Offset: 0x00004F50
		public static TableSchema.TableColumn TenBenhvienColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[2];
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00006D74 File Offset: 0x00004F74
		public static TableSchema.TableColumn MaThanhphoColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[3];
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00006D98 File Offset: 0x00004F98
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[4];
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00006DBC File Offset: 0x00004FBC
		public static TableSchema.TableColumn TuyenColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[5];
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00006DE0 File Offset: 0x00004FE0
		public static TableSchema.TableColumn GhichuColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[6];
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00006E04 File Offset: 0x00005004
		public static TableSchema.TableColumn TrangthaiColumn
		{
			get
			{
				return DmucBenhvien.Schema.Columns[7];
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00006E28 File Offset: 0x00005028
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00006E40 File Offset: 0x00005040
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00006E58 File Offset: 0x00005058
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00006E60 File Offset: 0x00005060
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00006E69 File Offset: 0x00005069
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00006E72 File Offset: 0x00005072
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00006E7C File Offset: 0x0000507C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00006E94 File Offset: 0x00005094
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00006EAC File Offset: 0x000050AC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00006EC4 File Offset: 0x000050C4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00006EDC File Offset: 0x000050DC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00006EF4 File Offset: 0x000050F4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00006F0B File Offset: 0x0000510B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00006F13 File Offset: 0x00005113
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00006F1B File Offset: 0x0000511B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00006F24 File Offset: 0x00005124
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00006F3C File Offset: 0x0000513C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00006F54 File Offset: 0x00005154
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00006F6C File Offset: 0x0000516C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00006F83 File Offset: 0x00005183
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00006F90 File Offset: 0x00005190
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00006FA8 File Offset: 0x000051A8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00006FC0 File Offset: 0x000051C0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00006FD8 File Offset: 0x000051D8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00006FF0 File Offset: 0x000051F0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00007008 File Offset: 0x00005208
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00007014 File Offset: 0x00005214
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000702B File Offset: 0x0000522B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00007034 File Offset: 0x00005234
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00007040 File Offset: 0x00005240
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00007057 File Offset: 0x00005257
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000705F File Offset: 0x0000525F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00007067 File Offset: 0x00005267
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00007070 File Offset: 0x00005270
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00007087 File Offset: 0x00005287
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00007090 File Offset: 0x00005290
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000070A7 File Offset: 0x000052A7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x000070B0 File Offset: 0x000052B0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000070C8 File Offset: 0x000052C8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000070E0 File Offset: 0x000052E0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000014 RID: 20
		public struct Columns
		{
			// Token: 0x040000F6 RID: 246
			public static string IdBenhvien = "id_benhvien";

			// Token: 0x040000F7 RID: 247
			public static string MaBenhvien = "ma_benhvien";

			// Token: 0x040000F8 RID: 248
			public static string TenBenhvien = "ten_benhvien";

			// Token: 0x040000F9 RID: 249
			public static string MaThanhpho = "ma_thanhpho";

			// Token: 0x040000FA RID: 250
			public static string SttHthi = "stt_hthi";

			// Token: 0x040000FB RID: 251
			public static string Tuyen = "tuyen";

			// Token: 0x040000FC RID: 252
			public static string Ghichu = "ghichu";

			// Token: 0x040000FD RID: 253
			public static string Trangthai = "trangthai";
		}
	}
}
