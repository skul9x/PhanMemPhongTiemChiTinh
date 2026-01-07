using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001BC RID: 444
	[Serializable]
	public class TLichsuHieuchinhDonthuoc : ActiveRecord<TLichsuHieuchinhDonthuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003444 RID: 13380 RVA: 0x000CC94C File Offset: 0x000CAB4C
		public TLichsuHieuchinhDonthuoc()
		{
			TLichsuHieuchinhDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003445 RID: 13381 RVA: 0x000CC96B File Offset: 0x000CAB6B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003446 RID: 13382 RVA: 0x000CC978 File Offset: 0x000CAB78
		public TLichsuHieuchinhDonthuoc(bool useDatabaseDefaults)
		{
			TLichsuHieuchinhDonthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003447 RID: 13383 RVA: 0x000CC9AA File Offset: 0x000CABAA
		public TLichsuHieuchinhDonthuoc(object keyID)
		{
			TLichsuHieuchinhDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x000CC9CA File Offset: 0x000CABCA
		public TLichsuHieuchinhDonthuoc(string columnName, object columnValue)
		{
			TLichsuHieuchinhDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003449 RID: 13385 RVA: 0x000CC9EB File Offset: 0x000CABEB
		protected static void SetSQLProps()
		{
			TLichsuHieuchinhDonthuoc.GetTableSchema();
		}

		// Token: 0x0600344A RID: 13386 RVA: 0x000CC9F4 File Offset: 0x000CABF4
		public static Query CreateQuery()
		{
			return new Query(TLichsuHieuchinhDonthuoc.Schema);
		}

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x0600344B RID: 13387 RVA: 0x000CCA10 File Offset: 0x000CAC10
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TLichsuHieuchinhDonthuoc>.BaseSchema == null)
				{
					TLichsuHieuchinhDonthuoc.SetSQLProps();
				}
				return RecordBase<TLichsuHieuchinhDonthuoc>.BaseSchema;
			}
		}

		// Token: 0x0600344C RID: 13388 RVA: 0x000CCA3C File Offset: 0x000CAC3C
		private static void GetTableSchema()
		{
			if (!RecordBase<TLichsuHieuchinhDonthuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_lichsu_hieuchinh_donthuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_hieuchinh";
				tableColumn.DataType = DbType.Int64;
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
				tableColumn2.ColumnName = "nguoi_tao";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 30;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ngay_tao";
				tableColumn3.DataType = DbType.DateTime;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<TLichsuHieuchinhDonthuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_lichsu_hieuchinh_donthuoc", table);
			}
		}

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x0600344D RID: 13389 RVA: 0x000CCC00 File Offset: 0x000CAE00
		// (set) Token: 0x0600344E RID: 13390 RVA: 0x000CCC1D File Offset: 0x000CAE1D
		[XmlAttribute("IdHieuchinh")]
		[Bindable(true)]
		public long IdHieuchinh
		{
			get
			{
				return base.GetColumnValue<long>(TLichsuHieuchinhDonthuoc.Columns.IdHieuchinh);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuoc.Columns.IdHieuchinh, value);
			}
		}

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x0600344F RID: 13391 RVA: 0x000CCC34 File Offset: 0x000CAE34
		// (set) Token: 0x06003450 RID: 13392 RVA: 0x000CCC51 File Offset: 0x000CAE51
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TLichsuHieuchinhDonthuoc.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuoc.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x06003451 RID: 13393 RVA: 0x000CCC64 File Offset: 0x000CAE64
		// (set) Token: 0x06003452 RID: 13394 RVA: 0x000CCC81 File Offset: 0x000CAE81
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(TLichsuHieuchinhDonthuoc.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuoc.Columns.NgayTao, value);
			}
		}

		// Token: 0x06003453 RID: 13395 RVA: 0x000CCC98 File Offset: 0x000CAE98
		public static void Insert(string varNguoiTao, DateTime varNgayTao)
		{
			TLichsuHieuchinhDonthuoc tlichsuHieuchinhDonthuoc = new TLichsuHieuchinhDonthuoc();
			tlichsuHieuchinhDonthuoc.NguoiTao = varNguoiTao;
			tlichsuHieuchinhDonthuoc.NgayTao = varNgayTao;
			if (HttpContext.Current != null)
			{
				tlichsuHieuchinhDonthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuHieuchinhDonthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003454 RID: 13396 RVA: 0x000CCCFC File Offset: 0x000CAEFC
		public static void Update(long varIdHieuchinh, string varNguoiTao, DateTime varNgayTao)
		{
			TLichsuHieuchinhDonthuoc tlichsuHieuchinhDonthuoc = new TLichsuHieuchinhDonthuoc();
			tlichsuHieuchinhDonthuoc.IdHieuchinh = varIdHieuchinh;
			tlichsuHieuchinhDonthuoc.NguoiTao = varNguoiTao;
			tlichsuHieuchinhDonthuoc.NgayTao = varNgayTao;
			tlichsuHieuchinhDonthuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				tlichsuHieuchinhDonthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuHieuchinhDonthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x06003455 RID: 13397 RVA: 0x000CCD70 File Offset: 0x000CAF70
		public static TableSchema.TableColumn IdHieuchinhColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuoc.Schema.Columns[0];
			}
		}

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x06003456 RID: 13398 RVA: 0x000CCD94 File Offset: 0x000CAF94
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuoc.Schema.Columns[1];
			}
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x000CCDB8 File Offset: 0x000CAFB8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuoc.Schema.Columns[2];
			}
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x000CCDDC File Offset: 0x000CAFDC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x000CCDF4 File Offset: 0x000CAFF4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x000CCE0C File Offset: 0x000CB00C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x000CCE14 File Offset: 0x000CB014
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x000CCE1D File Offset: 0x000CB01D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x000CCE26 File Offset: 0x000CB026
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x000CCE30 File Offset: 0x000CB030
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x000CCE48 File Offset: 0x000CB048
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x000CCE60 File Offset: 0x000CB060
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000CCE78 File Offset: 0x000CB078
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x000CCE90 File Offset: 0x000CB090
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x000CCEA8 File Offset: 0x000CB0A8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x000CCEBF File Offset: 0x000CB0BF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x000CCEC7 File Offset: 0x000CB0C7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x000CCECF File Offset: 0x000CB0CF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x000CCED8 File Offset: 0x000CB0D8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x000CCEF0 File Offset: 0x000CB0F0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x000CCF08 File Offset: 0x000CB108
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x000CCF20 File Offset: 0x000CB120
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x000CCF37 File Offset: 0x000CB137
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x000CCF44 File Offset: 0x000CB144
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x000CCF5C File Offset: 0x000CB15C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x000CCF74 File Offset: 0x000CB174
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x000CCF8C File Offset: 0x000CB18C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003470 RID: 13424 RVA: 0x000CCFA4 File Offset: 0x000CB1A4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x000CCFBC File Offset: 0x000CB1BC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x000CCFC8 File Offset: 0x000CB1C8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x000CCFDF File Offset: 0x000CB1DF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003474 RID: 13428 RVA: 0x000CCFE8 File Offset: 0x000CB1E8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003475 RID: 13429 RVA: 0x000CCFF4 File Offset: 0x000CB1F4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003476 RID: 13430 RVA: 0x000CD00B File Offset: 0x000CB20B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003477 RID: 13431 RVA: 0x000CD013 File Offset: 0x000CB213
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003478 RID: 13432 RVA: 0x000CD01B File Offset: 0x000CB21B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003479 RID: 13433 RVA: 0x000CD024 File Offset: 0x000CB224
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600347A RID: 13434 RVA: 0x000CD03B File Offset: 0x000CB23B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600347B RID: 13435 RVA: 0x000CD044 File Offset: 0x000CB244
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600347C RID: 13436 RVA: 0x000CD05B File Offset: 0x000CB25B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600347D RID: 13437 RVA: 0x000CD064 File Offset: 0x000CB264
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600347E RID: 13438 RVA: 0x000CD07C File Offset: 0x000CB27C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600347F RID: 13439 RVA: 0x000CD094 File Offset: 0x000CB294
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001BD RID: 445
		public struct Columns
		{
			// Token: 0x04000942 RID: 2370
			public static string IdHieuchinh = "id_hieuchinh";

			// Token: 0x04000943 RID: 2371
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000944 RID: 2372
			public static string NgayTao = "ngay_tao";
		}
	}
}
