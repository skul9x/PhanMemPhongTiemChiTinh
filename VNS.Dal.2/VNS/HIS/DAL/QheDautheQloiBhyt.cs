using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A7 RID: 423
	[Serializable]
	public class QheDautheQloiBhyt : ActiveRecord<QheDautheQloiBhyt>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003884 RID: 14468 RVA: 0x000D6498 File Offset: 0x000D4698
		public QheDautheQloiBhyt()
		{
			QheDautheQloiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003885 RID: 14469 RVA: 0x000D64B7 File Offset: 0x000D46B7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003886 RID: 14470 RVA: 0x000D64C4 File Offset: 0x000D46C4
		public QheDautheQloiBhyt(bool useDatabaseDefaults)
		{
			QheDautheQloiBhyt.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003887 RID: 14471 RVA: 0x000D64F6 File Offset: 0x000D46F6
		public QheDautheQloiBhyt(object keyID)
		{
			QheDautheQloiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003888 RID: 14472 RVA: 0x000D6516 File Offset: 0x000D4716
		public QheDautheQloiBhyt(string columnName, object columnValue)
		{
			QheDautheQloiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003889 RID: 14473 RVA: 0x000D6537 File Offset: 0x000D4737
		protected static void SetSQLProps()
		{
			QheDautheQloiBhyt.GetTableSchema();
		}

		// Token: 0x0600388A RID: 14474 RVA: 0x000D6540 File Offset: 0x000D4740
		public static Query CreateQuery()
		{
			return new Query(QheDautheQloiBhyt.Schema);
		}

		// Token: 0x170015C2 RID: 5570
		// (get) Token: 0x0600388B RID: 14475 RVA: 0x000D655C File Offset: 0x000D475C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheDautheQloiBhyt>.BaseSchema == null)
				{
					QheDautheQloiBhyt.SetSQLProps();
				}
				return RecordBase<QheDautheQloiBhyt>.BaseSchema;
			}
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x000D6588 File Offset: 0x000D4788
		private static void GetTableSchema()
		{
			if (!RecordBase<QheDautheQloiBhyt>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_dauthe_qloi_bhyt", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_doituongbhyt";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 5;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_qloi";
				tableColumn2.DataType = DbType.Byte;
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
				tableColumn3.ColumnName = "phantram_bhyt";
				tableColumn3.DataType = DbType.Int16;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<QheDautheQloiBhyt>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_dauthe_qloi_bhyt", table);
			}
		}

		// Token: 0x170015C3 RID: 5571
		// (get) Token: 0x0600388D RID: 14477 RVA: 0x000D6748 File Offset: 0x000D4948
		// (set) Token: 0x0600388E RID: 14478 RVA: 0x000D6765 File Offset: 0x000D4965
		[Bindable(true)]
		[XmlAttribute("MaDoituongbhyt")]
		public string MaDoituongbhyt
		{
			get
			{
				return base.GetColumnValue<string>(QheDautheQloiBhyt.Columns.MaDoituongbhyt);
			}
			set
			{
				base.SetColumnValue(QheDautheQloiBhyt.Columns.MaDoituongbhyt, value);
			}
		}

		// Token: 0x170015C4 RID: 5572
		// (get) Token: 0x0600388F RID: 14479 RVA: 0x000D6778 File Offset: 0x000D4978
		// (set) Token: 0x06003890 RID: 14480 RVA: 0x000D6795 File Offset: 0x000D4995
		[Bindable(true)]
		[XmlAttribute("MaQloi")]
		public byte MaQloi
		{
			get
			{
				return base.GetColumnValue<byte>(QheDautheQloiBhyt.Columns.MaQloi);
			}
			set
			{
				base.SetColumnValue(QheDautheQloiBhyt.Columns.MaQloi, value);
			}
		}

		// Token: 0x170015C5 RID: 5573
		// (get) Token: 0x06003891 RID: 14481 RVA: 0x000D67AC File Offset: 0x000D49AC
		// (set) Token: 0x06003892 RID: 14482 RVA: 0x000D67C9 File Offset: 0x000D49C9
		[Bindable(true)]
		[XmlAttribute("PhantramBhyt")]
		public short PhantramBhyt
		{
			get
			{
				return base.GetColumnValue<short>(QheDautheQloiBhyt.Columns.PhantramBhyt);
			}
			set
			{
				base.SetColumnValue(QheDautheQloiBhyt.Columns.PhantramBhyt, value);
			}
		}

		// Token: 0x06003893 RID: 14483 RVA: 0x000D67E0 File Offset: 0x000D49E0
		public static void Insert(string varMaDoituongbhyt, byte varMaQloi, short varPhantramBhyt)
		{
			QheDautheQloiBhyt qheDautheQloiBhyt = new QheDautheQloiBhyt();
			qheDautheQloiBhyt.MaDoituongbhyt = varMaDoituongbhyt;
			qheDautheQloiBhyt.MaQloi = varMaQloi;
			qheDautheQloiBhyt.PhantramBhyt = varPhantramBhyt;
			if (HttpContext.Current != null)
			{
				qheDautheQloiBhyt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDautheQloiBhyt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x000D684C File Offset: 0x000D4A4C
		public static void Update(string varMaDoituongbhyt, byte varMaQloi, short varPhantramBhyt)
		{
			QheDautheQloiBhyt qheDautheQloiBhyt = new QheDautheQloiBhyt();
			qheDautheQloiBhyt.MaDoituongbhyt = varMaDoituongbhyt;
			qheDautheQloiBhyt.MaQloi = varMaQloi;
			qheDautheQloiBhyt.PhantramBhyt = varPhantramBhyt;
			qheDautheQloiBhyt.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheDautheQloiBhyt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDautheQloiBhyt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170015C6 RID: 5574
		// (get) Token: 0x06003895 RID: 14485 RVA: 0x000D68C0 File Offset: 0x000D4AC0
		public static TableSchema.TableColumn MaDoituongbhytColumn
		{
			get
			{
				return QheDautheQloiBhyt.Schema.Columns[0];
			}
		}

		// Token: 0x170015C7 RID: 5575
		// (get) Token: 0x06003896 RID: 14486 RVA: 0x000D68E4 File Offset: 0x000D4AE4
		public static TableSchema.TableColumn MaQloiColumn
		{
			get
			{
				return QheDautheQloiBhyt.Schema.Columns[1];
			}
		}

		// Token: 0x170015C8 RID: 5576
		// (get) Token: 0x06003897 RID: 14487 RVA: 0x000D6908 File Offset: 0x000D4B08
		public static TableSchema.TableColumn PhantramBhytColumn
		{
			get
			{
				return QheDautheQloiBhyt.Schema.Columns[2];
			}
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x000D692C File Offset: 0x000D4B2C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003899 RID: 14489 RVA: 0x000D6944 File Offset: 0x000D4B44
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x000D695C File Offset: 0x000D4B5C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x000D6964 File Offset: 0x000D4B64
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x000D696D File Offset: 0x000D4B6D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x000D6976 File Offset: 0x000D4B76
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600389E RID: 14494 RVA: 0x000D6980 File Offset: 0x000D4B80
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x000D6998 File Offset: 0x000D4B98
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x000D69B0 File Offset: 0x000D4BB0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x000D69C8 File Offset: 0x000D4BC8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x000D69E0 File Offset: 0x000D4BE0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x000D69F8 File Offset: 0x000D4BF8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x000D6A0F File Offset: 0x000D4C0F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x000D6A17 File Offset: 0x000D4C17
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x000D6A1F File Offset: 0x000D4C1F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x000D6A28 File Offset: 0x000D4C28
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x000D6A40 File Offset: 0x000D4C40
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x000D6A58 File Offset: 0x000D4C58
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x000D6A70 File Offset: 0x000D4C70
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x000D6A87 File Offset: 0x000D4C87
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x000D6A94 File Offset: 0x000D4C94
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x000D6AAC File Offset: 0x000D4CAC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x000D6AC4 File Offset: 0x000D4CC4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x000D6ADC File Offset: 0x000D4CDC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x000D6AF4 File Offset: 0x000D4CF4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x000D6B0C File Offset: 0x000D4D0C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x000D6B18 File Offset: 0x000D4D18
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x000D6B2F File Offset: 0x000D4D2F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060038B4 RID: 14516 RVA: 0x000D6B38 File Offset: 0x000D4D38
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060038B5 RID: 14517 RVA: 0x000D6B44 File Offset: 0x000D4D44
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x000D6B5B File Offset: 0x000D4D5B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x000D6B63 File Offset: 0x000D4D63
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x000D6B6B File Offset: 0x000D4D6B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x000D6B74 File Offset: 0x000D4D74
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x000D6B8B File Offset: 0x000D4D8B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x000D6B94 File Offset: 0x000D4D94
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x000D6BAB File Offset: 0x000D4DAB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x000D6BB4 File Offset: 0x000D4DB4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x000D6BCC File Offset: 0x000D4DCC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x000D6BE4 File Offset: 0x000D4DE4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001A8 RID: 424
		public struct Columns
		{
			// Token: 0x04000BC5 RID: 3013
			public static string MaDoituongbhyt = "ma_doituongbhyt";

			// Token: 0x04000BC6 RID: 3014
			public static string MaQloi = "ma_qloi";

			// Token: 0x04000BC7 RID: 3015
			public static string PhantramBhyt = "phantram_bhyt";
		}
	}
}
