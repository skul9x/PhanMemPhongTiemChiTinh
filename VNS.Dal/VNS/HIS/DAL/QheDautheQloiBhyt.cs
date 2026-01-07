using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200011F RID: 287
	[Serializable]
	public class QheDautheQloiBhyt : ActiveRecord<QheDautheQloiBhyt>, IActiveRecord, IRecordBase
	{
		// Token: 0x060024F6 RID: 9462 RVA: 0x0008B5DC File Offset: 0x000897DC
		public QheDautheQloiBhyt()
		{
			QheDautheQloiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x0008B5FB File Offset: 0x000897FB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x0008B608 File Offset: 0x00089808
		public QheDautheQloiBhyt(bool useDatabaseDefaults)
		{
			QheDautheQloiBhyt.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x0008B63A File Offset: 0x0008983A
		public QheDautheQloiBhyt(object keyID)
		{
			QheDautheQloiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060024FA RID: 9466 RVA: 0x0008B65A File Offset: 0x0008985A
		public QheDautheQloiBhyt(string columnName, object columnValue)
		{
			QheDautheQloiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x0008B67B File Offset: 0x0008987B
		protected static void SetSQLProps()
		{
			QheDautheQloiBhyt.GetTableSchema();
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x0008B684 File Offset: 0x00089884
		public static Query CreateQuery()
		{
			return new Query(QheDautheQloiBhyt.Schema);
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x0008B6A0 File Offset: 0x000898A0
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

		// Token: 0x060024FE RID: 9470 RVA: 0x0008B6CC File Offset: 0x000898CC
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

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x060024FF RID: 9471 RVA: 0x0008B88C File Offset: 0x00089A8C
		// (set) Token: 0x06002500 RID: 9472 RVA: 0x0008B8A9 File Offset: 0x00089AA9
		[XmlAttribute("MaDoituongbhyt")]
		[Bindable(true)]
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

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06002501 RID: 9473 RVA: 0x0008B8BC File Offset: 0x00089ABC
		// (set) Token: 0x06002502 RID: 9474 RVA: 0x0008B8D9 File Offset: 0x00089AD9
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

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06002503 RID: 9475 RVA: 0x0008B8F0 File Offset: 0x00089AF0
		// (set) Token: 0x06002504 RID: 9476 RVA: 0x0008B90D File Offset: 0x00089B0D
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

		// Token: 0x06002505 RID: 9477 RVA: 0x0008B924 File Offset: 0x00089B24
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

		// Token: 0x06002506 RID: 9478 RVA: 0x0008B990 File Offset: 0x00089B90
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

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06002507 RID: 9479 RVA: 0x0008BA04 File Offset: 0x00089C04
		public static TableSchema.TableColumn MaDoituongbhytColumn
		{
			get
			{
				return QheDautheQloiBhyt.Schema.Columns[0];
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06002508 RID: 9480 RVA: 0x0008BA28 File Offset: 0x00089C28
		public static TableSchema.TableColumn MaQloiColumn
		{
			get
			{
				return QheDautheQloiBhyt.Schema.Columns[1];
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06002509 RID: 9481 RVA: 0x0008BA4C File Offset: 0x00089C4C
		public static TableSchema.TableColumn PhantramBhytColumn
		{
			get
			{
				return QheDautheQloiBhyt.Schema.Columns[2];
			}
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x0008BA70 File Offset: 0x00089C70
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x0008BA88 File Offset: 0x00089C88
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x0008BAA0 File Offset: 0x00089CA0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x0008BAA8 File Offset: 0x00089CA8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600250E RID: 9486 RVA: 0x0008BAB1 File Offset: 0x00089CB1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x0008BABA File Offset: 0x00089CBA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x0008BAC4 File Offset: 0x00089CC4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x0008BADC File Offset: 0x00089CDC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x0008BAF4 File Offset: 0x00089CF4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x0008BB0C File Offset: 0x00089D0C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x0008BB24 File Offset: 0x00089D24
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x0008BB3C File Offset: 0x00089D3C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x0008BB53 File Offset: 0x00089D53
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x0008BB5B File Offset: 0x00089D5B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002518 RID: 9496 RVA: 0x0008BB63 File Offset: 0x00089D63
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x0008BB6C File Offset: 0x00089D6C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x0008BB84 File Offset: 0x00089D84
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x0008BB9C File Offset: 0x00089D9C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x0008BBB4 File Offset: 0x00089DB4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x0008BBCB File Offset: 0x00089DCB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600251E RID: 9502 RVA: 0x0008BBD8 File Offset: 0x00089DD8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x0008BBF0 File Offset: 0x00089DF0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002520 RID: 9504 RVA: 0x0008BC08 File Offset: 0x00089E08
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x0008BC20 File Offset: 0x00089E20
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x0008BC38 File Offset: 0x00089E38
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x0008BC50 File Offset: 0x00089E50
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x0008BC5C File Offset: 0x00089E5C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x0008BC73 File Offset: 0x00089E73
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x0008BC7C File Offset: 0x00089E7C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002527 RID: 9511 RVA: 0x0008BC88 File Offset: 0x00089E88
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x0008BC9F File Offset: 0x00089E9F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x0008BCA7 File Offset: 0x00089EA7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x0008BCAF File Offset: 0x00089EAF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x0008BCB8 File Offset: 0x00089EB8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x0008BCCF File Offset: 0x00089ECF
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x0008BCD8 File Offset: 0x00089ED8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x0008BCEF File Offset: 0x00089EEF
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x0008BCF8 File Offset: 0x00089EF8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x0008BD10 File Offset: 0x00089F10
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x0008BD28 File Offset: 0x00089F28
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000120 RID: 288
		public struct Columns
		{
			// Token: 0x040007A3 RID: 1955
			public static string MaDoituongbhyt = "ma_doituongbhyt";

			// Token: 0x040007A4 RID: 1956
			public static string MaQloi = "ma_qloi";

			// Token: 0x040007A5 RID: 1957
			public static string PhantramBhyt = "phantram_bhyt";
		}
	}
}
