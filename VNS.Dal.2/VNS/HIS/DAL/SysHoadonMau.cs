using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F0 RID: 496
	[Serializable]
	public class SysHoadonMau : ActiveRecord<SysHoadonMau>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004077 RID: 16503 RVA: 0x0010C048 File Offset: 0x0010A248
		public SysHoadonMau()
		{
			SysHoadonMau.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004078 RID: 16504 RVA: 0x0010C067 File Offset: 0x0010A267
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004079 RID: 16505 RVA: 0x0010C074 File Offset: 0x0010A274
		public SysHoadonMau(bool useDatabaseDefaults)
		{
			SysHoadonMau.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600407A RID: 16506 RVA: 0x0010C0A6 File Offset: 0x0010A2A6
		public SysHoadonMau(object keyID)
		{
			SysHoadonMau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600407B RID: 16507 RVA: 0x0010C0C6 File Offset: 0x0010A2C6
		public SysHoadonMau(string columnName, object columnValue)
		{
			SysHoadonMau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600407C RID: 16508 RVA: 0x0010C0E7 File Offset: 0x0010A2E7
		protected static void SetSQLProps()
		{
			SysHoadonMau.GetTableSchema();
		}

		// Token: 0x0600407D RID: 16509 RVA: 0x0010C0F0 File Offset: 0x0010A2F0
		public static Query CreateQuery()
		{
			return new Query(SysHoadonMau.Schema);
		}

		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x0600407E RID: 16510 RVA: 0x0010C10C File Offset: 0x0010A30C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysHoadonMau>.BaseSchema == null)
				{
					SysHoadonMau.SetSQLProps();
				}
				return RecordBase<SysHoadonMau>.BaseSchema;
			}
		}

		// Token: 0x0600407F RID: 16511 RVA: 0x0010C138 File Offset: 0x0010A338
		private static void GetTableSchema()
		{
			if (!RecordBase<SysHoadonMau>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("sys_hoadon_mau", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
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
				tableColumn2.ColumnName = "mau_hoadon";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 15;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ki_hieu";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_quyen";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 15;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "serie_hientai";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ma_coso";
				tableColumn6.DataType = DbType.String;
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
				tableColumn7.ColumnName = "khoa_lai";
				tableColumn7.DataType = DbType.Boolean;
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
				tableColumn8.ColumnName = "id_hoadon_mau";
				tableColumn8.DataType = DbType.Int64;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((0))";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<SysHoadonMau>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("sys_hoadon_mau", table);
			}
		}

		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x06004080 RID: 16512 RVA: 0x0010C570 File Offset: 0x0010A770
		// (set) Token: 0x06004081 RID: 16513 RVA: 0x0010C58D File Offset: 0x0010A78D
		[XmlAttribute("Id")]
		[Bindable(true)]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(SysHoadonMau.Columns.Id);
			}
			set
			{
				base.SetColumnValue(SysHoadonMau.Columns.Id, value);
			}
		}

		// Token: 0x170016BE RID: 5822
		// (get) Token: 0x06004082 RID: 16514 RVA: 0x0010C5A4 File Offset: 0x0010A7A4
		// (set) Token: 0x06004083 RID: 16515 RVA: 0x0010C5C1 File Offset: 0x0010A7C1
		[XmlAttribute("MauHoadon")]
		[Bindable(true)]
		public string MauHoadon
		{
			get
			{
				return base.GetColumnValue<string>(SysHoadonMau.Columns.MauHoadon);
			}
			set
			{
				base.SetColumnValue(SysHoadonMau.Columns.MauHoadon, value);
			}
		}

		// Token: 0x170016BF RID: 5823
		// (get) Token: 0x06004084 RID: 16516 RVA: 0x0010C5D4 File Offset: 0x0010A7D4
		// (set) Token: 0x06004085 RID: 16517 RVA: 0x0010C5F1 File Offset: 0x0010A7F1
		[XmlAttribute("KiHieu")]
		[Bindable(true)]
		public string KiHieu
		{
			get
			{
				return base.GetColumnValue<string>(SysHoadonMau.Columns.KiHieu);
			}
			set
			{
				base.SetColumnValue(SysHoadonMau.Columns.KiHieu, value);
			}
		}

		// Token: 0x170016C0 RID: 5824
		// (get) Token: 0x06004086 RID: 16518 RVA: 0x0010C604 File Offset: 0x0010A804
		// (set) Token: 0x06004087 RID: 16519 RVA: 0x0010C621 File Offset: 0x0010A821
		[Bindable(true)]
		[XmlAttribute("MaQuyen")]
		public string MaQuyen
		{
			get
			{
				return base.GetColumnValue<string>(SysHoadonMau.Columns.MaQuyen);
			}
			set
			{
				base.SetColumnValue(SysHoadonMau.Columns.MaQuyen, value);
			}
		}

		// Token: 0x170016C1 RID: 5825
		// (get) Token: 0x06004088 RID: 16520 RVA: 0x0010C634 File Offset: 0x0010A834
		// (set) Token: 0x06004089 RID: 16521 RVA: 0x0010C651 File Offset: 0x0010A851
		[XmlAttribute("SerieHientai")]
		[Bindable(true)]
		public string SerieHientai
		{
			get
			{
				return base.GetColumnValue<string>(SysHoadonMau.Columns.SerieHientai);
			}
			set
			{
				base.SetColumnValue(SysHoadonMau.Columns.SerieHientai, value);
			}
		}

		// Token: 0x170016C2 RID: 5826
		// (get) Token: 0x0600408A RID: 16522 RVA: 0x0010C664 File Offset: 0x0010A864
		// (set) Token: 0x0600408B RID: 16523 RVA: 0x0010C681 File Offset: 0x0010A881
		[XmlAttribute("MaCoso")]
		[Bindable(true)]
		public string MaCoso
		{
			get
			{
				return base.GetColumnValue<string>(SysHoadonMau.Columns.MaCoso);
			}
			set
			{
				base.SetColumnValue(SysHoadonMau.Columns.MaCoso, value);
			}
		}

		// Token: 0x170016C3 RID: 5827
		// (get) Token: 0x0600408C RID: 16524 RVA: 0x0010C694 File Offset: 0x0010A894
		// (set) Token: 0x0600408D RID: 16525 RVA: 0x0010C6B1 File Offset: 0x0010A8B1
		[XmlAttribute("KhoaLai")]
		[Bindable(true)]
		public bool? KhoaLai
		{
			get
			{
				return base.GetColumnValue<bool?>(SysHoadonMau.Columns.KhoaLai);
			}
			set
			{
				base.SetColumnValue(SysHoadonMau.Columns.KhoaLai, value);
			}
		}

		// Token: 0x170016C4 RID: 5828
		// (get) Token: 0x0600408E RID: 16526 RVA: 0x0010C6C8 File Offset: 0x0010A8C8
		// (set) Token: 0x0600408F RID: 16527 RVA: 0x0010C6E5 File Offset: 0x0010A8E5
		[Bindable(true)]
		[XmlAttribute("IdHoadonMau")]
		public long? IdHoadonMau
		{
			get
			{
				return base.GetColumnValue<long?>(SysHoadonMau.Columns.IdHoadonMau);
			}
			set
			{
				base.SetColumnValue(SysHoadonMau.Columns.IdHoadonMau, value);
			}
		}

		// Token: 0x06004090 RID: 16528 RVA: 0x0010C6FC File Offset: 0x0010A8FC
		public static void Insert(string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerieHientai, string varMaCoso, bool? varKhoaLai, long? varIdHoadonMau)
		{
			SysHoadonMau sysHoadonMau = new SysHoadonMau();
			sysHoadonMau.MauHoadon = varMauHoadon;
			sysHoadonMau.KiHieu = varKiHieu;
			sysHoadonMau.MaQuyen = varMaQuyen;
			sysHoadonMau.SerieHientai = varSerieHientai;
			sysHoadonMau.MaCoso = varMaCoso;
			sysHoadonMau.KhoaLai = varKhoaLai;
			sysHoadonMau.IdHoadonMau = varIdHoadonMau;
			if (HttpContext.Current != null)
			{
				sysHoadonMau.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysHoadonMau.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004091 RID: 16529 RVA: 0x0010C78C File Offset: 0x0010A98C
		public static void Update(int varId, string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerieHientai, string varMaCoso, bool? varKhoaLai, long? varIdHoadonMau)
		{
			SysHoadonMau sysHoadonMau = new SysHoadonMau();
			sysHoadonMau.Id = varId;
			sysHoadonMau.MauHoadon = varMauHoadon;
			sysHoadonMau.KiHieu = varKiHieu;
			sysHoadonMau.MaQuyen = varMaQuyen;
			sysHoadonMau.SerieHientai = varSerieHientai;
			sysHoadonMau.MaCoso = varMaCoso;
			sysHoadonMau.KhoaLai = varKhoaLai;
			sysHoadonMau.IdHoadonMau = varIdHoadonMau;
			sysHoadonMau.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysHoadonMau.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysHoadonMau.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170016C5 RID: 5829
		// (get) Token: 0x06004092 RID: 16530 RVA: 0x0010C82C File Offset: 0x0010AA2C
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysHoadonMau.Schema.Columns[0];
			}
		}

		// Token: 0x170016C6 RID: 5830
		// (get) Token: 0x06004093 RID: 16531 RVA: 0x0010C850 File Offset: 0x0010AA50
		public static TableSchema.TableColumn MauHoadonColumn
		{
			get
			{
				return SysHoadonMau.Schema.Columns[1];
			}
		}

		// Token: 0x170016C7 RID: 5831
		// (get) Token: 0x06004094 RID: 16532 RVA: 0x0010C874 File Offset: 0x0010AA74
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return SysHoadonMau.Schema.Columns[2];
			}
		}

		// Token: 0x170016C8 RID: 5832
		// (get) Token: 0x06004095 RID: 16533 RVA: 0x0010C898 File Offset: 0x0010AA98
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return SysHoadonMau.Schema.Columns[3];
			}
		}

		// Token: 0x170016C9 RID: 5833
		// (get) Token: 0x06004096 RID: 16534 RVA: 0x0010C8BC File Offset: 0x0010AABC
		public static TableSchema.TableColumn SerieHientaiColumn
		{
			get
			{
				return SysHoadonMau.Schema.Columns[4];
			}
		}

		// Token: 0x170016CA RID: 5834
		// (get) Token: 0x06004097 RID: 16535 RVA: 0x0010C8E0 File Offset: 0x0010AAE0
		public static TableSchema.TableColumn MaCosoColumn
		{
			get
			{
				return SysHoadonMau.Schema.Columns[5];
			}
		}

		// Token: 0x170016CB RID: 5835
		// (get) Token: 0x06004098 RID: 16536 RVA: 0x0010C904 File Offset: 0x0010AB04
		public static TableSchema.TableColumn KhoaLaiColumn
		{
			get
			{
				return SysHoadonMau.Schema.Columns[6];
			}
		}

		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x06004099 RID: 16537 RVA: 0x0010C928 File Offset: 0x0010AB28
		public static TableSchema.TableColumn IdHoadonMauColumn
		{
			get
			{
				return SysHoadonMau.Schema.Columns[7];
			}
		}

		// Token: 0x0600409A RID: 16538 RVA: 0x0010C94C File Offset: 0x0010AB4C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600409B RID: 16539 RVA: 0x0010C964 File Offset: 0x0010AB64
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600409C RID: 16540 RVA: 0x0010C97C File Offset: 0x0010AB7C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600409D RID: 16541 RVA: 0x0010C984 File Offset: 0x0010AB84
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600409E RID: 16542 RVA: 0x0010C98D File Offset: 0x0010AB8D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600409F RID: 16543 RVA: 0x0010C996 File Offset: 0x0010AB96
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060040A0 RID: 16544 RVA: 0x0010C9A0 File Offset: 0x0010ABA0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060040A1 RID: 16545 RVA: 0x0010C9B8 File Offset: 0x0010ABB8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060040A2 RID: 16546 RVA: 0x0010C9D0 File Offset: 0x0010ABD0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060040A3 RID: 16547 RVA: 0x0010C9E8 File Offset: 0x0010ABE8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060040A4 RID: 16548 RVA: 0x0010CA00 File Offset: 0x0010AC00
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060040A5 RID: 16549 RVA: 0x0010CA18 File Offset: 0x0010AC18
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060040A6 RID: 16550 RVA: 0x0010CA2F File Offset: 0x0010AC2F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060040A7 RID: 16551 RVA: 0x0010CA37 File Offset: 0x0010AC37
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060040A8 RID: 16552 RVA: 0x0010CA3F File Offset: 0x0010AC3F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060040A9 RID: 16553 RVA: 0x0010CA48 File Offset: 0x0010AC48
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060040AA RID: 16554 RVA: 0x0010CA60 File Offset: 0x0010AC60
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060040AB RID: 16555 RVA: 0x0010CA78 File Offset: 0x0010AC78
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060040AC RID: 16556 RVA: 0x0010CA90 File Offset: 0x0010AC90
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060040AD RID: 16557 RVA: 0x0010CAA7 File Offset: 0x0010ACA7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060040AE RID: 16558 RVA: 0x0010CAB4 File Offset: 0x0010ACB4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060040AF RID: 16559 RVA: 0x0010CACC File Offset: 0x0010ACCC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060040B0 RID: 16560 RVA: 0x0010CAE4 File Offset: 0x0010ACE4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060040B1 RID: 16561 RVA: 0x0010CAFC File Offset: 0x0010ACFC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060040B2 RID: 16562 RVA: 0x0010CB14 File Offset: 0x0010AD14
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060040B3 RID: 16563 RVA: 0x0010CB2C File Offset: 0x0010AD2C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060040B4 RID: 16564 RVA: 0x0010CB38 File Offset: 0x0010AD38
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060040B5 RID: 16565 RVA: 0x0010CB4F File Offset: 0x0010AD4F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060040B6 RID: 16566 RVA: 0x0010CB58 File Offset: 0x0010AD58
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060040B7 RID: 16567 RVA: 0x0010CB64 File Offset: 0x0010AD64
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060040B8 RID: 16568 RVA: 0x0010CB7B File Offset: 0x0010AD7B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060040B9 RID: 16569 RVA: 0x0010CB83 File Offset: 0x0010AD83
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060040BA RID: 16570 RVA: 0x0010CB8B File Offset: 0x0010AD8B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060040BB RID: 16571 RVA: 0x0010CB94 File Offset: 0x0010AD94
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060040BC RID: 16572 RVA: 0x0010CBAB File Offset: 0x0010ADAB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060040BD RID: 16573 RVA: 0x0010CBB4 File Offset: 0x0010ADB4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060040BE RID: 16574 RVA: 0x0010CBCB File Offset: 0x0010ADCB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060040BF RID: 16575 RVA: 0x0010CBD4 File Offset: 0x0010ADD4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060040C0 RID: 16576 RVA: 0x0010CBEC File Offset: 0x0010ADEC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060040C1 RID: 16577 RVA: 0x0010CC04 File Offset: 0x0010AE04
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001F1 RID: 497
		public struct Columns
		{
			// Token: 0x04000C54 RID: 3156
			public static string Id = "id";

			// Token: 0x04000C55 RID: 3157
			public static string MauHoadon = "mau_hoadon";

			// Token: 0x04000C56 RID: 3158
			public static string KiHieu = "ki_hieu";

			// Token: 0x04000C57 RID: 3159
			public static string MaQuyen = "ma_quyen";

			// Token: 0x04000C58 RID: 3160
			public static string SerieHientai = "serie_hientai";

			// Token: 0x04000C59 RID: 3161
			public static string MaCoso = "ma_coso";

			// Token: 0x04000C5A RID: 3162
			public static string KhoaLai = "khoa_lai";

			// Token: 0x04000C5B RID: 3163
			public static string IdHoadonMau = "id_hoadon_mau";
		}
	}
}
