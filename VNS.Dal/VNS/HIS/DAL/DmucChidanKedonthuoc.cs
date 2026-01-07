using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class DmucChidanKedonthuoc : ActiveRecord<DmucChidanKedonthuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x00007528 File Offset: 0x00005728
		public DmucChidanKedonthuoc()
		{
			DmucChidanKedonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00007547 File Offset: 0x00005747
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00007554 File Offset: 0x00005754
		public DmucChidanKedonthuoc(bool useDatabaseDefaults)
		{
			DmucChidanKedonthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00007586 File Offset: 0x00005786
		public DmucChidanKedonthuoc(object keyID)
		{
			DmucChidanKedonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000075A6 File Offset: 0x000057A6
		public DmucChidanKedonthuoc(string columnName, object columnValue)
		{
			DmucChidanKedonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000075C7 File Offset: 0x000057C7
		protected static void SetSQLProps()
		{
			DmucChidanKedonthuoc.GetTableSchema();
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000075D0 File Offset: 0x000057D0
		public static Query CreateQuery()
		{
			return new Query(DmucChidanKedonthuoc.Schema);
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x000075EC File Offset: 0x000057EC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucChidanKedonthuoc>.BaseSchema == null)
				{
					DmucChidanKedonthuoc.SetSQLProps();
				}
				return RecordBase<DmucChidanKedonthuoc>.BaseSchema;
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00007618 File Offset: 0x00005818
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucChidanKedonthuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_chidan_kedonthuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "id_bacsi";
				tableColumn2.DataType = DbType.Int16;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_thuoc";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "so_luong";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "soluong_dung";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 30;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "solan_dung";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 30;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "cach_dung";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 255;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "chidan_them";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 255;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<DmucChidanKedonthuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_chidan_kedonthuoc", table);
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00007A54 File Offset: 0x00005C54
		// (set) Token: 0x060001FA RID: 506 RVA: 0x00007A71 File Offset: 0x00005C71
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(DmucChidanKedonthuoc.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DmucChidanKedonthuoc.Columns.Id, value);
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00007A88 File Offset: 0x00005C88
		// (set) Token: 0x060001FC RID: 508 RVA: 0x00007AA5 File Offset: 0x00005CA5
		[XmlAttribute("IdBacsi")]
		[Bindable(true)]
		public short IdBacsi
		{
			get
			{
				return base.GetColumnValue<short>(DmucChidanKedonthuoc.Columns.IdBacsi);
			}
			set
			{
				base.SetColumnValue(DmucChidanKedonthuoc.Columns.IdBacsi, value);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00007ABC File Offset: 0x00005CBC
		// (set) Token: 0x060001FE RID: 510 RVA: 0x00007AD9 File Offset: 0x00005CD9
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(DmucChidanKedonthuoc.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(DmucChidanKedonthuoc.Columns.IdThuoc, value);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00007AF0 File Offset: 0x00005CF0
		// (set) Token: 0x06000200 RID: 512 RVA: 0x00007B0D File Offset: 0x00005D0D
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(DmucChidanKedonthuoc.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(DmucChidanKedonthuoc.Columns.SoLuong, value);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00007B24 File Offset: 0x00005D24
		// (set) Token: 0x06000202 RID: 514 RVA: 0x00007B41 File Offset: 0x00005D41
		[Bindable(true)]
		[XmlAttribute("SoluongDung")]
		public string SoluongDung
		{
			get
			{
				return base.GetColumnValue<string>(DmucChidanKedonthuoc.Columns.SoluongDung);
			}
			set
			{
				base.SetColumnValue(DmucChidanKedonthuoc.Columns.SoluongDung, value);
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00007B54 File Offset: 0x00005D54
		// (set) Token: 0x06000204 RID: 516 RVA: 0x00007B71 File Offset: 0x00005D71
		[Bindable(true)]
		[XmlAttribute("SolanDung")]
		public string SolanDung
		{
			get
			{
				return base.GetColumnValue<string>(DmucChidanKedonthuoc.Columns.SolanDung);
			}
			set
			{
				base.SetColumnValue(DmucChidanKedonthuoc.Columns.SolanDung, value);
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00007B84 File Offset: 0x00005D84
		// (set) Token: 0x06000206 RID: 518 RVA: 0x00007BA1 File Offset: 0x00005DA1
		[XmlAttribute("CachDung")]
		[Bindable(true)]
		public string CachDung
		{
			get
			{
				return base.GetColumnValue<string>(DmucChidanKedonthuoc.Columns.CachDung);
			}
			set
			{
				base.SetColumnValue(DmucChidanKedonthuoc.Columns.CachDung, value);
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000207 RID: 519 RVA: 0x00007BB4 File Offset: 0x00005DB4
		// (set) Token: 0x06000208 RID: 520 RVA: 0x00007BD1 File Offset: 0x00005DD1
		[XmlAttribute("ChidanThem")]
		[Bindable(true)]
		public string ChidanThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucChidanKedonthuoc.Columns.ChidanThem);
			}
			set
			{
				base.SetColumnValue(DmucChidanKedonthuoc.Columns.ChidanThem, value);
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00007BE4 File Offset: 0x00005DE4
		public static void Insert(short varIdBacsi, int varIdThuoc, int varSoLuong, string varSoluongDung, string varSolanDung, string varCachDung, string varChidanThem)
		{
			DmucChidanKedonthuoc dmucChidanKedonthuoc = new DmucChidanKedonthuoc();
			dmucChidanKedonthuoc.IdBacsi = varIdBacsi;
			dmucChidanKedonthuoc.IdThuoc = varIdThuoc;
			dmucChidanKedonthuoc.SoLuong = varSoLuong;
			dmucChidanKedonthuoc.SoluongDung = varSoluongDung;
			dmucChidanKedonthuoc.SolanDung = varSolanDung;
			dmucChidanKedonthuoc.CachDung = varCachDung;
			dmucChidanKedonthuoc.ChidanThem = varChidanThem;
			if (HttpContext.Current != null)
			{
				dmucChidanKedonthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucChidanKedonthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00007C74 File Offset: 0x00005E74
		public static void Update(long varId, short varIdBacsi, int varIdThuoc, int varSoLuong, string varSoluongDung, string varSolanDung, string varCachDung, string varChidanThem)
		{
			DmucChidanKedonthuoc dmucChidanKedonthuoc = new DmucChidanKedonthuoc();
			dmucChidanKedonthuoc.Id = varId;
			dmucChidanKedonthuoc.IdBacsi = varIdBacsi;
			dmucChidanKedonthuoc.IdThuoc = varIdThuoc;
			dmucChidanKedonthuoc.SoLuong = varSoLuong;
			dmucChidanKedonthuoc.SoluongDung = varSoluongDung;
			dmucChidanKedonthuoc.SolanDung = varSolanDung;
			dmucChidanKedonthuoc.CachDung = varCachDung;
			dmucChidanKedonthuoc.ChidanThem = varChidanThem;
			dmucChidanKedonthuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucChidanKedonthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucChidanKedonthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00007D14 File Offset: 0x00005F14
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[0];
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00007D38 File Offset: 0x00005F38
		public static TableSchema.TableColumn IdBacsiColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[1];
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00007D5C File Offset: 0x00005F5C
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[2];
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00007D80 File Offset: 0x00005F80
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[3];
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00007DA4 File Offset: 0x00005FA4
		public static TableSchema.TableColumn SoluongDungColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[4];
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00007DC8 File Offset: 0x00005FC8
		public static TableSchema.TableColumn SolanDungColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[5];
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000211 RID: 529 RVA: 0x00007DEC File Offset: 0x00005FEC
		public static TableSchema.TableColumn CachDungColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[6];
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00007E10 File Offset: 0x00006010
		public static TableSchema.TableColumn ChidanThemColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[7];
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00007E34 File Offset: 0x00006034
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00007E4C File Offset: 0x0000604C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00007E64 File Offset: 0x00006064
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00007E6C File Offset: 0x0000606C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00007E75 File Offset: 0x00006075
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00007E7E File Offset: 0x0000607E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00007E88 File Offset: 0x00006088
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00007EA0 File Offset: 0x000060A0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00007EB8 File Offset: 0x000060B8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00007ED0 File Offset: 0x000060D0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00007EE8 File Offset: 0x000060E8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00007F00 File Offset: 0x00006100
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00007F17 File Offset: 0x00006117
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00007F1F File Offset: 0x0000611F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00007F27 File Offset: 0x00006127
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00007F30 File Offset: 0x00006130
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00007F48 File Offset: 0x00006148
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00007F60 File Offset: 0x00006160
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00007F78 File Offset: 0x00006178
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00007F8F File Offset: 0x0000618F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00007F9C File Offset: 0x0000619C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00007FB4 File Offset: 0x000061B4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00007FCC File Offset: 0x000061CC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00007FE4 File Offset: 0x000061E4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00007FFC File Offset: 0x000061FC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00008014 File Offset: 0x00006214
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00008020 File Offset: 0x00006220
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00008037 File Offset: 0x00006237
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00008040 File Offset: 0x00006240
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000804C File Offset: 0x0000624C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00008063 File Offset: 0x00006263
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000806B File Offset: 0x0000626B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00008073 File Offset: 0x00006273
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000807C File Offset: 0x0000627C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00008093 File Offset: 0x00006293
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000809C File Offset: 0x0000629C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000080B3 File Offset: 0x000062B3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000080BC File Offset: 0x000062BC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000080D4 File Offset: 0x000062D4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x000080EC File Offset: 0x000062EC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200001C RID: 28
		public struct Columns
		{
			// Token: 0x040000CC RID: 204
			public static string Id = "Id";

			// Token: 0x040000CD RID: 205
			public static string IdBacsi = "id_bacsi";

			// Token: 0x040000CE RID: 206
			public static string IdThuoc = "id_thuoc";

			// Token: 0x040000CF RID: 207
			public static string SoLuong = "so_luong";

			// Token: 0x040000D0 RID: 208
			public static string SoluongDung = "soluong_dung";

			// Token: 0x040000D1 RID: 209
			public static string SolanDung = "solan_dung";

			// Token: 0x040000D2 RID: 210
			public static string CachDung = "cach_dung";

			// Token: 0x040000D3 RID: 211
			public static string ChidanThem = "chidan_them";
		}
	}
}
