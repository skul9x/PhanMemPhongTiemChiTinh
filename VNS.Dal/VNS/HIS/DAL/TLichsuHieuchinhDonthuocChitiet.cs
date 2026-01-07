using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001BF RID: 447
	[Serializable]
	public class TLichsuHieuchinhDonthuocChitiet : ActiveRecord<TLichsuHieuchinhDonthuocChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003483 RID: 13443 RVA: 0x000CD1D4 File Offset: 0x000CB3D4
		public TLichsuHieuchinhDonthuocChitiet()
		{
			TLichsuHieuchinhDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003484 RID: 13444 RVA: 0x000CD1F3 File Offset: 0x000CB3F3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x000CD200 File Offset: 0x000CB400
		public TLichsuHieuchinhDonthuocChitiet(bool useDatabaseDefaults)
		{
			TLichsuHieuchinhDonthuocChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003486 RID: 13446 RVA: 0x000CD232 File Offset: 0x000CB432
		public TLichsuHieuchinhDonthuocChitiet(object keyID)
		{
			TLichsuHieuchinhDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003487 RID: 13447 RVA: 0x000CD252 File Offset: 0x000CB452
		public TLichsuHieuchinhDonthuocChitiet(string columnName, object columnValue)
		{
			TLichsuHieuchinhDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x000CD273 File Offset: 0x000CB473
		protected static void SetSQLProps()
		{
			TLichsuHieuchinhDonthuocChitiet.GetTableSchema();
		}

		// Token: 0x06003489 RID: 13449 RVA: 0x000CD27C File Offset: 0x000CB47C
		public static Query CreateQuery()
		{
			return new Query(TLichsuHieuchinhDonthuocChitiet.Schema);
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x0600348A RID: 13450 RVA: 0x000CD298 File Offset: 0x000CB498
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TLichsuHieuchinhDonthuocChitiet>.BaseSchema == null)
				{
					TLichsuHieuchinhDonthuocChitiet.SetSQLProps();
				}
				return RecordBase<TLichsuHieuchinhDonthuocChitiet>.BaseSchema;
			}
		}

		// Token: 0x0600348B RID: 13451 RVA: 0x000CD2C4 File Offset: 0x000CB4C4
		private static void GetTableSchema()
		{
			if (!RecordBase<TLichsuHieuchinhDonthuocChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_lichsu_hieuchinh_donthuoc_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_hieuchinh";
				tableColumn.DataType = DbType.Int64;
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
				tableColumn2.ColumnName = "id_donthuoc";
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
				tableColumn3.ColumnName = "id_chitiet_donthuoc";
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
				tableColumn4.ColumnName = "id_thuoc";
				tableColumn4.DataType = DbType.Int32;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "((0))";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "soluong_cu";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "soluong_moi";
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
				RecordBase<TLichsuHieuchinhDonthuocChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_lichsu_hieuchinh_donthuoc_chitiet", table);
			}
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x0600348C RID: 13452 RVA: 0x000CD5FC File Offset: 0x000CB7FC
		// (set) Token: 0x0600348D RID: 13453 RVA: 0x000CD619 File Offset: 0x000CB819
		[Bindable(true)]
		[XmlAttribute("IdHieuchinh")]
		public long IdHieuchinh
		{
			get
			{
				return base.GetColumnValue<long>(TLichsuHieuchinhDonthuocChitiet.Columns.IdHieuchinh);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.IdHieuchinh, value);
			}
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x0600348E RID: 13454 RVA: 0x000CD630 File Offset: 0x000CB830
		// (set) Token: 0x0600348F RID: 13455 RVA: 0x000CD64D File Offset: 0x000CB84D
		[Bindable(true)]
		[XmlAttribute("IdDonthuoc")]
		public int IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuHieuchinhDonthuocChitiet.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x06003490 RID: 13456 RVA: 0x000CD664 File Offset: 0x000CB864
		// (set) Token: 0x06003491 RID: 13457 RVA: 0x000CD681 File Offset: 0x000CB881
		[XmlAttribute("IdChitietDonthuoc")]
		[Bindable(true)]
		public int IdChitietDonthuoc
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuHieuchinhDonthuocChitiet.Columns.IdChitietDonthuoc);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.IdChitietDonthuoc, value);
			}
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x06003492 RID: 13458 RVA: 0x000CD698 File Offset: 0x000CB898
		// (set) Token: 0x06003493 RID: 13459 RVA: 0x000CD6B5 File Offset: 0x000CB8B5
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuHieuchinhDonthuocChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x06003494 RID: 13460 RVA: 0x000CD6CC File Offset: 0x000CB8CC
		// (set) Token: 0x06003495 RID: 13461 RVA: 0x000CD6E9 File Offset: 0x000CB8E9
		[Bindable(true)]
		[XmlAttribute("SoluongCu")]
		public int SoluongCu
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuHieuchinhDonthuocChitiet.Columns.SoluongCu);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.SoluongCu, value);
			}
		}

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x06003496 RID: 13462 RVA: 0x000CD700 File Offset: 0x000CB900
		// (set) Token: 0x06003497 RID: 13463 RVA: 0x000CD71D File Offset: 0x000CB91D
		[XmlAttribute("SoluongMoi")]
		[Bindable(true)]
		public int SoluongMoi
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuHieuchinhDonthuocChitiet.Columns.SoluongMoi);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.SoluongMoi, value);
			}
		}

		// Token: 0x06003498 RID: 13464 RVA: 0x000CD734 File Offset: 0x000CB934
		public static void Insert(long varIdHieuchinh, int varIdDonthuoc, int varIdChitietDonthuoc, int varIdThuoc, int varSoluongCu, int varSoluongMoi)
		{
			TLichsuHieuchinhDonthuocChitiet tlichsuHieuchinhDonthuocChitiet = new TLichsuHieuchinhDonthuocChitiet();
			tlichsuHieuchinhDonthuocChitiet.IdHieuchinh = varIdHieuchinh;
			tlichsuHieuchinhDonthuocChitiet.IdDonthuoc = varIdDonthuoc;
			tlichsuHieuchinhDonthuocChitiet.IdChitietDonthuoc = varIdChitietDonthuoc;
			tlichsuHieuchinhDonthuocChitiet.IdThuoc = varIdThuoc;
			tlichsuHieuchinhDonthuocChitiet.SoluongCu = varSoluongCu;
			tlichsuHieuchinhDonthuocChitiet.SoluongMoi = varSoluongMoi;
			if (HttpContext.Current != null)
			{
				tlichsuHieuchinhDonthuocChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuHieuchinhDonthuocChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x000CD7BC File Offset: 0x000CB9BC
		public static void Update(long varIdHieuchinh, int varIdDonthuoc, int varIdChitietDonthuoc, int varIdThuoc, int varSoluongCu, int varSoluongMoi)
		{
			TLichsuHieuchinhDonthuocChitiet tlichsuHieuchinhDonthuocChitiet = new TLichsuHieuchinhDonthuocChitiet();
			tlichsuHieuchinhDonthuocChitiet.IdHieuchinh = varIdHieuchinh;
			tlichsuHieuchinhDonthuocChitiet.IdDonthuoc = varIdDonthuoc;
			tlichsuHieuchinhDonthuocChitiet.IdChitietDonthuoc = varIdChitietDonthuoc;
			tlichsuHieuchinhDonthuocChitiet.IdThuoc = varIdThuoc;
			tlichsuHieuchinhDonthuocChitiet.SoluongCu = varSoluongCu;
			tlichsuHieuchinhDonthuocChitiet.SoluongMoi = varSoluongMoi;
			tlichsuHieuchinhDonthuocChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				tlichsuHieuchinhDonthuocChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuHieuchinhDonthuocChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x0600349A RID: 13466 RVA: 0x000CD84C File Offset: 0x000CBA4C
		public static TableSchema.TableColumn IdHieuchinhColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x0600349B RID: 13467 RVA: 0x000CD870 File Offset: 0x000CBA70
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x0600349C RID: 13468 RVA: 0x000CD894 File Offset: 0x000CBA94
		public static TableSchema.TableColumn IdChitietDonthuocColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x0600349D RID: 13469 RVA: 0x000CD8B8 File Offset: 0x000CBAB8
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x0600349E RID: 13470 RVA: 0x000CD8DC File Offset: 0x000CBADC
		public static TableSchema.TableColumn SoluongCuColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x0600349F RID: 13471 RVA: 0x000CD900 File Offset: 0x000CBB00
		public static TableSchema.TableColumn SoluongMoiColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x060034A0 RID: 13472 RVA: 0x000CD924 File Offset: 0x000CBB24
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060034A1 RID: 13473 RVA: 0x000CD93C File Offset: 0x000CBB3C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060034A2 RID: 13474 RVA: 0x000CD954 File Offset: 0x000CBB54
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060034A3 RID: 13475 RVA: 0x000CD95C File Offset: 0x000CBB5C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060034A4 RID: 13476 RVA: 0x000CD965 File Offset: 0x000CBB65
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060034A5 RID: 13477 RVA: 0x000CD96E File Offset: 0x000CBB6E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060034A6 RID: 13478 RVA: 0x000CD978 File Offset: 0x000CBB78
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060034A7 RID: 13479 RVA: 0x000CD990 File Offset: 0x000CBB90
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060034A8 RID: 13480 RVA: 0x000CD9A8 File Offset: 0x000CBBA8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x000CD9C0 File Offset: 0x000CBBC0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x000CD9D8 File Offset: 0x000CBBD8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x000CD9F0 File Offset: 0x000CBBF0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x000CDA07 File Offset: 0x000CBC07
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x000CDA0F File Offset: 0x000CBC0F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x000CDA17 File Offset: 0x000CBC17
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x000CDA20 File Offset: 0x000CBC20
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x000CDA38 File Offset: 0x000CBC38
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x000CDA50 File Offset: 0x000CBC50
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x000CDA68 File Offset: 0x000CBC68
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x000CDA7F File Offset: 0x000CBC7F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x000CDA8C File Offset: 0x000CBC8C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x000CDAA4 File Offset: 0x000CBCA4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060034B6 RID: 13494 RVA: 0x000CDABC File Offset: 0x000CBCBC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060034B7 RID: 13495 RVA: 0x000CDAD4 File Offset: 0x000CBCD4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x000CDAEC File Offset: 0x000CBCEC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060034B9 RID: 13497 RVA: 0x000CDB04 File Offset: 0x000CBD04
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060034BA RID: 13498 RVA: 0x000CDB10 File Offset: 0x000CBD10
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060034BB RID: 13499 RVA: 0x000CDB27 File Offset: 0x000CBD27
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060034BC RID: 13500 RVA: 0x000CDB30 File Offset: 0x000CBD30
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060034BD RID: 13501 RVA: 0x000CDB3C File Offset: 0x000CBD3C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x000CDB53 File Offset: 0x000CBD53
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060034BF RID: 13503 RVA: 0x000CDB5B File Offset: 0x000CBD5B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x000CDB63 File Offset: 0x000CBD63
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060034C1 RID: 13505 RVA: 0x000CDB6C File Offset: 0x000CBD6C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060034C2 RID: 13506 RVA: 0x000CDB83 File Offset: 0x000CBD83
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060034C3 RID: 13507 RVA: 0x000CDB8C File Offset: 0x000CBD8C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x000CDBA3 File Offset: 0x000CBDA3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x000CDBAC File Offset: 0x000CBDAC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x000CDBC4 File Offset: 0x000CBDC4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060034C7 RID: 13511 RVA: 0x000CDBDC File Offset: 0x000CBDDC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001C0 RID: 448
		public struct Columns
		{
			// Token: 0x04000945 RID: 2373
			public static string IdHieuchinh = "id_hieuchinh";

			// Token: 0x04000946 RID: 2374
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000947 RID: 2375
			public static string IdChitietDonthuoc = "id_chitiet_donthuoc";

			// Token: 0x04000948 RID: 2376
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000949 RID: 2377
			public static string SoluongCu = "soluong_cu";

			// Token: 0x0400094A RID: 2378
			public static string SoluongMoi = "soluong_moi";
		}
	}
}
