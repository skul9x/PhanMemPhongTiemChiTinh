using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000063 RID: 99
	[Serializable]
	public class DmucLoaithuoc : ActiveRecord<DmucLoaithuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x060009BF RID: 2495 RVA: 0x0002126C File Offset: 0x0001F46C
		public DmucLoaithuoc()
		{
			DmucLoaithuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0002128B File Offset: 0x0001F48B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00021298 File Offset: 0x0001F498
		public DmucLoaithuoc(bool useDatabaseDefaults)
		{
			DmucLoaithuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x000212CA File Offset: 0x0001F4CA
		public DmucLoaithuoc(object keyID)
		{
			DmucLoaithuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x000212EA File Offset: 0x0001F4EA
		public DmucLoaithuoc(string columnName, object columnValue)
		{
			DmucLoaithuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0002130B File Offset: 0x0001F50B
		protected static void SetSQLProps()
		{
			DmucLoaithuoc.GetTableSchema();
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00021314 File Offset: 0x0001F514
		public static Query CreateQuery()
		{
			return new Query(DmucLoaithuoc.Schema);
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00021330 File Offset: 0x0001F530
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucLoaithuoc>.BaseSchema == null)
				{
					DmucLoaithuoc.SetSQLProps();
				}
				return RecordBase<DmucLoaithuoc>.BaseSchema;
			}
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0002135C File Offset: 0x0001F55C
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucLoaithuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_loaithuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_loaithuoc";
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
				tableColumn2.ColumnName = "ma_loaithuoc";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "(N'THUOC')";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_loaithuoc";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 255;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "stt_hthi";
				tableColumn4.DataType = DbType.Int16;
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
				tableColumn5.ColumnName = "mota_them";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 255;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ma_nhomthuoc";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 20;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "in_rieng";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((0))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "kieu_thuocvattu";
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
				RecordBase<DmucLoaithuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_loaithuoc", table);
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x0002179C File Offset: 0x0001F99C
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x000217B9 File Offset: 0x0001F9B9
		[XmlAttribute("IdLoaithuoc")]
		[Bindable(true)]
		public short IdLoaithuoc
		{
			get
			{
				return base.GetColumnValue<short>(DmucLoaithuoc.Columns.IdLoaithuoc);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.IdLoaithuoc, value);
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x000217D0 File Offset: 0x0001F9D0
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x000217ED File Offset: 0x0001F9ED
		[Bindable(true)]
		[XmlAttribute("MaLoaithuoc")]
		public string MaLoaithuoc
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaithuoc.Columns.MaLoaithuoc);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.MaLoaithuoc, value);
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x00021800 File Offset: 0x0001FA00
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x0002181D File Offset: 0x0001FA1D
		[Bindable(true)]
		[XmlAttribute("TenLoaithuoc")]
		public string TenLoaithuoc
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaithuoc.Columns.TenLoaithuoc);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.TenLoaithuoc, value);
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x00021830 File Offset: 0x0001FA30
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x0002184D File Offset: 0x0001FA4D
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short SttHthi
		{
			get
			{
				return base.GetColumnValue<short>(DmucLoaithuoc.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.SttHthi, value);
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x00021864 File Offset: 0x0001FA64
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x00021881 File Offset: 0x0001FA81
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaithuoc.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.MotaThem, value);
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00021894 File Offset: 0x0001FA94
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x000218B1 File Offset: 0x0001FAB1
		[XmlAttribute("MaNhomthuoc")]
		[Bindable(true)]
		public string MaNhomthuoc
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaithuoc.Columns.MaNhomthuoc);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.MaNhomthuoc, value);
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x000218C4 File Offset: 0x0001FAC4
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x000218E1 File Offset: 0x0001FAE1
		[Bindable(true)]
		[XmlAttribute("InRieng")]
		public short? InRieng
		{
			get
			{
				return base.GetColumnValue<short?>(DmucLoaithuoc.Columns.InRieng);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.InRieng, value);
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x000218F8 File Offset: 0x0001FAF8
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x00021915 File Offset: 0x0001FB15
		[Bindable(true)]
		[XmlAttribute("KieuThuocvattu")]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaithuoc.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00021928 File Offset: 0x0001FB28
		public static void Insert(string varMaLoaithuoc, string varTenLoaithuoc, short varSttHthi, string varMotaThem, string varMaNhomthuoc, short? varInRieng, string varKieuThuocvattu)
		{
			DmucLoaithuoc dmucLoaithuoc = new DmucLoaithuoc();
			dmucLoaithuoc.MaLoaithuoc = varMaLoaithuoc;
			dmucLoaithuoc.TenLoaithuoc = varTenLoaithuoc;
			dmucLoaithuoc.SttHthi = varSttHthi;
			dmucLoaithuoc.MotaThem = varMotaThem;
			dmucLoaithuoc.MaNhomthuoc = varMaNhomthuoc;
			dmucLoaithuoc.InRieng = varInRieng;
			dmucLoaithuoc.KieuThuocvattu = varKieuThuocvattu;
			if (HttpContext.Current != null)
			{
				dmucLoaithuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucLoaithuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x000219B8 File Offset: 0x0001FBB8
		public static void Update(short varIdLoaithuoc, string varMaLoaithuoc, string varTenLoaithuoc, short varSttHthi, string varMotaThem, string varMaNhomthuoc, short? varInRieng, string varKieuThuocvattu)
		{
			DmucLoaithuoc dmucLoaithuoc = new DmucLoaithuoc();
			dmucLoaithuoc.IdLoaithuoc = varIdLoaithuoc;
			dmucLoaithuoc.MaLoaithuoc = varMaLoaithuoc;
			dmucLoaithuoc.TenLoaithuoc = varTenLoaithuoc;
			dmucLoaithuoc.SttHthi = varSttHthi;
			dmucLoaithuoc.MotaThem = varMotaThem;
			dmucLoaithuoc.MaNhomthuoc = varMaNhomthuoc;
			dmucLoaithuoc.InRieng = varInRieng;
			dmucLoaithuoc.KieuThuocvattu = varKieuThuocvattu;
			dmucLoaithuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucLoaithuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucLoaithuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x00021A58 File Offset: 0x0001FC58
		public static TableSchema.TableColumn IdLoaithuocColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[0];
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x00021A7C File Offset: 0x0001FC7C
		public static TableSchema.TableColumn MaLoaithuocColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[1];
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x00021AA0 File Offset: 0x0001FCA0
		public static TableSchema.TableColumn TenLoaithuocColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[2];
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x00021AC4 File Offset: 0x0001FCC4
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[3];
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x00021AE8 File Offset: 0x0001FCE8
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[4];
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x00021B0C File Offset: 0x0001FD0C
		public static TableSchema.TableColumn MaNhomthuocColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[5];
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060009E0 RID: 2528 RVA: 0x00021B30 File Offset: 0x0001FD30
		public static TableSchema.TableColumn InRiengColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[6];
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x00021B54 File Offset: 0x0001FD54
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[7];
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00021B78 File Offset: 0x0001FD78
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00021B90 File Offset: 0x0001FD90
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00021BA8 File Offset: 0x0001FDA8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00021BB0 File Offset: 0x0001FDB0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x00021BB9 File Offset: 0x0001FDB9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00021BC2 File Offset: 0x0001FDC2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x00021BCC File Offset: 0x0001FDCC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x00021BE4 File Offset: 0x0001FDE4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00021BFC File Offset: 0x0001FDFC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00021C14 File Offset: 0x0001FE14
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00021C2C File Offset: 0x0001FE2C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00021C44 File Offset: 0x0001FE44
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x00021C5B File Offset: 0x0001FE5B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00021C63 File Offset: 0x0001FE63
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00021C6B File Offset: 0x0001FE6B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00021C74 File Offset: 0x0001FE74
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00021C8C File Offset: 0x0001FE8C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00021CA4 File Offset: 0x0001FEA4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00021CBC File Offset: 0x0001FEBC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00021CD3 File Offset: 0x0001FED3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00021CE0 File Offset: 0x0001FEE0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00021CF8 File Offset: 0x0001FEF8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00021D10 File Offset: 0x0001FF10
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00021D28 File Offset: 0x0001FF28
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00021D40 File Offset: 0x0001FF40
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00021D58 File Offset: 0x0001FF58
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00021D64 File Offset: 0x0001FF64
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00021D7B File Offset: 0x0001FF7B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00021D84 File Offset: 0x0001FF84
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00021D90 File Offset: 0x0001FF90
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00021DA7 File Offset: 0x0001FFA7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00021DAF File Offset: 0x0001FFAF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00021DB7 File Offset: 0x0001FFB7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00021DC0 File Offset: 0x0001FFC0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00021DD7 File Offset: 0x0001FFD7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x00021DE0 File Offset: 0x0001FFE0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00021DF7 File Offset: 0x0001FFF7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00021E00 File Offset: 0x00020000
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00021E18 File Offset: 0x00020018
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00021E30 File Offset: 0x00020030
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000064 RID: 100
		public struct Columns
		{
			// Token: 0x04000236 RID: 566
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x04000237 RID: 567
			public static string MaLoaithuoc = "ma_loaithuoc";

			// Token: 0x04000238 RID: 568
			public static string TenLoaithuoc = "ten_loaithuoc";

			// Token: 0x04000239 RID: 569
			public static string SttHthi = "stt_hthi";

			// Token: 0x0400023A RID: 570
			public static string MotaThem = "mota_them";

			// Token: 0x0400023B RID: 571
			public static string MaNhomthuoc = "ma_nhomthuoc";

			// Token: 0x0400023C RID: 572
			public static string InRieng = "in_rieng";

			// Token: 0x0400023D RID: 573
			public static string KieuThuocvattu = "kieu_thuocvattu";
		}
	}
}
