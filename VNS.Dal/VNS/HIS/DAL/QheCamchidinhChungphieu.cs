using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200011B RID: 283
	[Serializable]
	public class QheCamchidinhChungphieu : ActiveRecord<QheCamchidinhChungphieu>, IActiveRecord, IRecordBase
	{
		// Token: 0x060024AD RID: 9389 RVA: 0x0008AB18 File Offset: 0x00088D18
		public QheCamchidinhChungphieu()
		{
			QheCamchidinhChungphieu.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x0008AB37 File Offset: 0x00088D37
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x0008AB44 File Offset: 0x00088D44
		public QheCamchidinhChungphieu(bool useDatabaseDefaults)
		{
			QheCamchidinhChungphieu.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x0008AB76 File Offset: 0x00088D76
		public QheCamchidinhChungphieu(object keyID)
		{
			QheCamchidinhChungphieu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x0008AB96 File Offset: 0x00088D96
		public QheCamchidinhChungphieu(string columnName, object columnValue)
		{
			QheCamchidinhChungphieu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x0008ABB7 File Offset: 0x00088DB7
		protected static void SetSQLProps()
		{
			QheCamchidinhChungphieu.GetTableSchema();
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x0008ABC0 File Offset: 0x00088DC0
		public static Query CreateQuery()
		{
			return new Query(QheCamchidinhChungphieu.Schema);
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x060024B4 RID: 9396 RVA: 0x0008ABDC File Offset: 0x00088DDC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheCamchidinhChungphieu>.BaseSchema == null)
				{
					QheCamchidinhChungphieu.SetSQLProps();
				}
				return RecordBase<QheCamchidinhChungphieu>.BaseSchema;
			}
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x0008AC08 File Offset: 0x00088E08
		private static void GetTableSchema()
		{
			if (!RecordBase<QheCamchidinhChungphieu>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_camchidinh_chungphieu", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_dichvu";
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
				tableColumn2.ColumnName = "id_dichvu_camchidinhchung";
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
				tableColumn3.ColumnName = "Loai";
				tableColumn3.DataType = DbType.Byte;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<QheCamchidinhChungphieu>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_camchidinh_chungphieu", table);
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x060024B6 RID: 9398 RVA: 0x0008ADC8 File Offset: 0x00088FC8
		// (set) Token: 0x060024B7 RID: 9399 RVA: 0x0008ADE5 File Offset: 0x00088FE5
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public int IdDichvu
		{
			get
			{
				return base.GetColumnValue<int>(QheCamchidinhChungphieu.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(QheCamchidinhChungphieu.Columns.IdDichvu, value);
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x060024B8 RID: 9400 RVA: 0x0008ADFC File Offset: 0x00088FFC
		// (set) Token: 0x060024B9 RID: 9401 RVA: 0x0008AE19 File Offset: 0x00089019
		[Bindable(true)]
		[XmlAttribute("IdDichvuCamchidinhchung")]
		public int IdDichvuCamchidinhchung
		{
			get
			{
				return base.GetColumnValue<int>(QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung);
			}
			set
			{
				base.SetColumnValue(QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung, value);
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x060024BA RID: 9402 RVA: 0x0008AE30 File Offset: 0x00089030
		// (set) Token: 0x060024BB RID: 9403 RVA: 0x0008AE4D File Offset: 0x0008904D
		[XmlAttribute("Loai")]
		[Bindable(true)]
		public byte Loai
		{
			get
			{
				return base.GetColumnValue<byte>(QheCamchidinhChungphieu.Columns.Loai);
			}
			set
			{
				base.SetColumnValue(QheCamchidinhChungphieu.Columns.Loai, value);
			}
		}

		// Token: 0x060024BC RID: 9404 RVA: 0x0008AE64 File Offset: 0x00089064
		public static void Insert(int varIdDichvu, int varIdDichvuCamchidinhchung, byte varLoai)
		{
			QheCamchidinhChungphieu qheCamchidinhChungphieu = new QheCamchidinhChungphieu();
			qheCamchidinhChungphieu.IdDichvu = varIdDichvu;
			qheCamchidinhChungphieu.IdDichvuCamchidinhchung = varIdDichvuCamchidinhchung;
			qheCamchidinhChungphieu.Loai = varLoai;
			if (HttpContext.Current != null)
			{
				qheCamchidinhChungphieu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheCamchidinhChungphieu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x0008AED0 File Offset: 0x000890D0
		public static void Update(int varIdDichvu, int varIdDichvuCamchidinhchung, byte varLoai)
		{
			QheCamchidinhChungphieu qheCamchidinhChungphieu = new QheCamchidinhChungphieu();
			qheCamchidinhChungphieu.IdDichvu = varIdDichvu;
			qheCamchidinhChungphieu.IdDichvuCamchidinhchung = varIdDichvuCamchidinhchung;
			qheCamchidinhChungphieu.Loai = varLoai;
			qheCamchidinhChungphieu.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheCamchidinhChungphieu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheCamchidinhChungphieu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x060024BE RID: 9406 RVA: 0x0008AF44 File Offset: 0x00089144
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return QheCamchidinhChungphieu.Schema.Columns[0];
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x060024BF RID: 9407 RVA: 0x0008AF68 File Offset: 0x00089168
		public static TableSchema.TableColumn IdDichvuCamchidinhchungColumn
		{
			get
			{
				return QheCamchidinhChungphieu.Schema.Columns[1];
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x060024C0 RID: 9408 RVA: 0x0008AF8C File Offset: 0x0008918C
		public static TableSchema.TableColumn LoaiColumn
		{
			get
			{
				return QheCamchidinhChungphieu.Schema.Columns[2];
			}
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x0008AFB0 File Offset: 0x000891B0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x0008AFC8 File Offset: 0x000891C8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x0008AFE0 File Offset: 0x000891E0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x0008AFE8 File Offset: 0x000891E8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x0008AFF1 File Offset: 0x000891F1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x0008AFFA File Offset: 0x000891FA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x0008B004 File Offset: 0x00089204
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x0008B01C File Offset: 0x0008921C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x0008B034 File Offset: 0x00089234
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x0008B04C File Offset: 0x0008924C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x0008B064 File Offset: 0x00089264
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x0008B07C File Offset: 0x0008927C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x0008B093 File Offset: 0x00089293
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x0008B09B File Offset: 0x0008929B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x0008B0A3 File Offset: 0x000892A3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060024D0 RID: 9424 RVA: 0x0008B0AC File Offset: 0x000892AC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x0008B0C4 File Offset: 0x000892C4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x0008B0DC File Offset: 0x000892DC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x0008B0F4 File Offset: 0x000892F4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x0008B10B File Offset: 0x0008930B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x0008B118 File Offset: 0x00089318
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x0008B130 File Offset: 0x00089330
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x0008B148 File Offset: 0x00089348
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x0008B160 File Offset: 0x00089360
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x0008B178 File Offset: 0x00089378
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x0008B190 File Offset: 0x00089390
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x0008B19C File Offset: 0x0008939C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x0008B1B3 File Offset: 0x000893B3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x0008B1BC File Offset: 0x000893BC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x0008B1C8 File Offset: 0x000893C8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x0008B1DF File Offset: 0x000893DF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x0008B1E7 File Offset: 0x000893E7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x0008B1EF File Offset: 0x000893EF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x0008B1F8 File Offset: 0x000893F8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x0008B20F File Offset: 0x0008940F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x0008B218 File Offset: 0x00089418
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x0008B22F File Offset: 0x0008942F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x0008B238 File Offset: 0x00089438
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x0008B250 File Offset: 0x00089450
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x0008B268 File Offset: 0x00089468
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200011C RID: 284
		public struct Columns
		{
			// Token: 0x0400079E RID: 1950
			public static string IdDichvu = "id_dichvu";

			// Token: 0x0400079F RID: 1951
			public static string IdDichvuCamchidinhchung = "id_dichvu_camchidinhchung";

			// Token: 0x040007A0 RID: 1952
			public static string Loai = "Loai";
		}
	}
}
