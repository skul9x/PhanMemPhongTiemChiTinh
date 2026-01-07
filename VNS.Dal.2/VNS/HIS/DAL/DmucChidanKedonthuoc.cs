using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class DmucChidanKedonthuoc : ActiveRecord<DmucChidanKedonthuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000283 RID: 643 RVA: 0x00008FCC File Offset: 0x000071CC
		public DmucChidanKedonthuoc()
		{
			DmucChidanKedonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00008FEB File Offset: 0x000071EB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00008FF8 File Offset: 0x000071F8
		public DmucChidanKedonthuoc(bool useDatabaseDefaults)
		{
			DmucChidanKedonthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000902A File Offset: 0x0000722A
		public DmucChidanKedonthuoc(object keyID)
		{
			DmucChidanKedonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000904A File Offset: 0x0000724A
		public DmucChidanKedonthuoc(string columnName, object columnValue)
		{
			DmucChidanKedonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000906B File Offset: 0x0000726B
		protected static void SetSQLProps()
		{
			DmucChidanKedonthuoc.GetTableSchema();
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00009074 File Offset: 0x00007274
		public static Query CreateQuery()
		{
			return new Query(DmucChidanKedonthuoc.Schema);
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00009090 File Offset: 0x00007290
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

		// Token: 0x0600028B RID: 651 RVA: 0x000090BC File Offset: 0x000072BC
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

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600028C RID: 652 RVA: 0x000094F8 File Offset: 0x000076F8
		// (set) Token: 0x0600028D RID: 653 RVA: 0x00009515 File Offset: 0x00007715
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

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0000952C File Offset: 0x0000772C
		// (set) Token: 0x0600028F RID: 655 RVA: 0x00009549 File Offset: 0x00007749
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

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00009560 File Offset: 0x00007760
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0000957D File Offset: 0x0000777D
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

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000292 RID: 658 RVA: 0x00009594 File Offset: 0x00007794
		// (set) Token: 0x06000293 RID: 659 RVA: 0x000095B1 File Offset: 0x000077B1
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

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000294 RID: 660 RVA: 0x000095C8 File Offset: 0x000077C8
		// (set) Token: 0x06000295 RID: 661 RVA: 0x000095E5 File Offset: 0x000077E5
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

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000296 RID: 662 RVA: 0x000095F8 File Offset: 0x000077F8
		// (set) Token: 0x06000297 RID: 663 RVA: 0x00009615 File Offset: 0x00007815
		[XmlAttribute("SolanDung")]
		[Bindable(true)]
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

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00009628 File Offset: 0x00007828
		// (set) Token: 0x06000299 RID: 665 RVA: 0x00009645 File Offset: 0x00007845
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

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00009658 File Offset: 0x00007858
		// (set) Token: 0x0600029B RID: 667 RVA: 0x00009675 File Offset: 0x00007875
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

		// Token: 0x0600029C RID: 668 RVA: 0x00009688 File Offset: 0x00007888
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

		// Token: 0x0600029D RID: 669 RVA: 0x00009718 File Offset: 0x00007918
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

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600029E RID: 670 RVA: 0x000097B8 File Offset: 0x000079B8
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[0];
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600029F RID: 671 RVA: 0x000097DC File Offset: 0x000079DC
		public static TableSchema.TableColumn IdBacsiColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[1];
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00009800 File Offset: 0x00007A00
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[2];
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00009824 File Offset: 0x00007A24
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[3];
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00009848 File Offset: 0x00007A48
		public static TableSchema.TableColumn SoluongDungColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[4];
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000986C File Offset: 0x00007A6C
		public static TableSchema.TableColumn SolanDungColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[5];
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x00009890 File Offset: 0x00007A90
		public static TableSchema.TableColumn CachDungColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[6];
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x000098B4 File Offset: 0x00007AB4
		public static TableSchema.TableColumn ChidanThemColumn
		{
			get
			{
				return DmucChidanKedonthuoc.Schema.Columns[7];
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x000098D8 File Offset: 0x00007AD8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000098F0 File Offset: 0x00007AF0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00009908 File Offset: 0x00007B08
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00009910 File Offset: 0x00007B10
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00009919 File Offset: 0x00007B19
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00009922 File Offset: 0x00007B22
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000992C File Offset: 0x00007B2C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00009944 File Offset: 0x00007B44
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000995C File Offset: 0x00007B5C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00009974 File Offset: 0x00007B74
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000998C File Offset: 0x00007B8C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000099A4 File Offset: 0x00007BA4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x000099BB File Offset: 0x00007BBB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x000099C3 File Offset: 0x00007BC3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x000099CB File Offset: 0x00007BCB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x000099D4 File Offset: 0x00007BD4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x000099EC File Offset: 0x00007BEC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00009A04 File Offset: 0x00007C04
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00009A1C File Offset: 0x00007C1C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00009A33 File Offset: 0x00007C33
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00009A40 File Offset: 0x00007C40
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00009A58 File Offset: 0x00007C58
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00009A70 File Offset: 0x00007C70
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00009A88 File Offset: 0x00007C88
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00009AA0 File Offset: 0x00007CA0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00009AB8 File Offset: 0x00007CB8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00009AC4 File Offset: 0x00007CC4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00009ADB File Offset: 0x00007CDB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00009AE4 File Offset: 0x00007CE4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00009AF0 File Offset: 0x00007CF0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00009B07 File Offset: 0x00007D07
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00009B0F File Offset: 0x00007D0F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00009B17 File Offset: 0x00007D17
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00009B20 File Offset: 0x00007D20
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00009B37 File Offset: 0x00007D37
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00009B40 File Offset: 0x00007D40
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00009B57 File Offset: 0x00007D57
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00009B60 File Offset: 0x00007D60
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00009B78 File Offset: 0x00007D78
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00009B90 File Offset: 0x00007D90
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000020 RID: 32
		public struct Columns
		{
			// Token: 0x04000110 RID: 272
			public static string Id = "Id";

			// Token: 0x04000111 RID: 273
			public static string IdBacsi = "id_bacsi";

			// Token: 0x04000112 RID: 274
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000113 RID: 275
			public static string SoLuong = "so_luong";

			// Token: 0x04000114 RID: 276
			public static string SoluongDung = "soluong_dung";

			// Token: 0x04000115 RID: 277
			public static string SolanDung = "solan_dung";

			// Token: 0x04000116 RID: 278
			public static string CachDung = "cach_dung";

			// Token: 0x04000117 RID: 279
			public static string ChidanThem = "chidan_them";
		}
	}
}
