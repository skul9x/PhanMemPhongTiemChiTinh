using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200012F RID: 303
	[Serializable]
	public class KnDmucMadangky : ActiveRecord<KnDmucMadangky>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600293E RID: 10558 RVA: 0x0009E288 File Offset: 0x0009C488
		public KnDmucMadangky()
		{
			KnDmucMadangky.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x0009E2A7 File Offset: 0x0009C4A7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x0009E2B4 File Offset: 0x0009C4B4
		public KnDmucMadangky(bool useDatabaseDefaults)
		{
			KnDmucMadangky.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x0009E2E6 File Offset: 0x0009C4E6
		public KnDmucMadangky(object keyID)
		{
			KnDmucMadangky.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x0009E306 File Offset: 0x0009C506
		public KnDmucMadangky(string columnName, object columnValue)
		{
			KnDmucMadangky.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x0009E327 File Offset: 0x0009C527
		protected static void SetSQLProps()
		{
			KnDmucMadangky.GetTableSchema();
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x0009E330 File Offset: 0x0009C530
		public static Query CreateQuery()
		{
			return new Query(KnDmucMadangky.Schema);
		}

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06002945 RID: 10565 RVA: 0x0009E34C File Offset: 0x0009C54C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KnDmucMadangky>.BaseSchema == null)
				{
					KnDmucMadangky.SetSQLProps();
				}
				return RecordBase<KnDmucMadangky>.BaseSchema;
			}
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x0009E378 File Offset: 0x0009C578
		private static void GetTableSchema()
		{
			if (!RecordBase<KnDmucMadangky>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kn_dmuc_madangky", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "STT";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_dangky";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "nam";
				tableColumn3.DataType = DbType.Int16;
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
				tableColumn4.ColumnName = "trang_thai";
				tableColumn4.DataType = DbType.Byte;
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
				tableColumn5.ColumnName = "loai";
				tableColumn5.DataType = DbType.Byte;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = true;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "used_by";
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
				tableColumn7.ColumnName = "start_time";
				tableColumn7.DataType = DbType.DateTime;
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
				tableColumn8.ColumnName = "end_time";
				tableColumn8.DataType = DbType.DateTime;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "unlock_by";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 30;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "unlock_time";
				tableColumn10.DataType = DbType.DateTime;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				RecordBase<KnDmucMadangky>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kn_dmuc_madangky", table);
			}
		}

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06002947 RID: 10567 RVA: 0x0009E8A4 File Offset: 0x0009CAA4
		// (set) Token: 0x06002948 RID: 10568 RVA: 0x0009E8C1 File Offset: 0x0009CAC1
		[Bindable(true)]
		[XmlAttribute("Stt")]
		public int Stt
		{
			get
			{
				return base.GetColumnValue<int>(KnDmucMadangky.Columns.Stt);
			}
			set
			{
				base.SetColumnValue(KnDmucMadangky.Columns.Stt, value);
			}
		}

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x06002949 RID: 10569 RVA: 0x0009E8D8 File Offset: 0x0009CAD8
		// (set) Token: 0x0600294A RID: 10570 RVA: 0x0009E8F5 File Offset: 0x0009CAF5
		[XmlAttribute("MaDangky")]
		[Bindable(true)]
		public string MaDangky
		{
			get
			{
				return base.GetColumnValue<string>(KnDmucMadangky.Columns.MaDangky);
			}
			set
			{
				base.SetColumnValue(KnDmucMadangky.Columns.MaDangky, value);
			}
		}

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x0600294B RID: 10571 RVA: 0x0009E908 File Offset: 0x0009CB08
		// (set) Token: 0x0600294C RID: 10572 RVA: 0x0009E925 File Offset: 0x0009CB25
		[Bindable(true)]
		[XmlAttribute("Nam")]
		public short Nam
		{
			get
			{
				return base.GetColumnValue<short>(KnDmucMadangky.Columns.Nam);
			}
			set
			{
				base.SetColumnValue(KnDmucMadangky.Columns.Nam, value);
			}
		}

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x0600294D RID: 10573 RVA: 0x0009E93C File Offset: 0x0009CB3C
		// (set) Token: 0x0600294E RID: 10574 RVA: 0x0009E959 File Offset: 0x0009CB59
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(KnDmucMadangky.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KnDmucMadangky.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x0600294F RID: 10575 RVA: 0x0009E970 File Offset: 0x0009CB70
		// (set) Token: 0x06002950 RID: 10576 RVA: 0x0009E98D File Offset: 0x0009CB8D
		[XmlAttribute("Loai")]
		[Bindable(true)]
		public byte Loai
		{
			get
			{
				return base.GetColumnValue<byte>(KnDmucMadangky.Columns.Loai);
			}
			set
			{
				base.SetColumnValue(KnDmucMadangky.Columns.Loai, value);
			}
		}

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x06002951 RID: 10577 RVA: 0x0009E9A4 File Offset: 0x0009CBA4
		// (set) Token: 0x06002952 RID: 10578 RVA: 0x0009E9C1 File Offset: 0x0009CBC1
		[Bindable(true)]
		[XmlAttribute("UsedBy")]
		public string UsedBy
		{
			get
			{
				return base.GetColumnValue<string>(KnDmucMadangky.Columns.UsedBy);
			}
			set
			{
				base.SetColumnValue(KnDmucMadangky.Columns.UsedBy, value);
			}
		}

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x06002953 RID: 10579 RVA: 0x0009E9D4 File Offset: 0x0009CBD4
		// (set) Token: 0x06002954 RID: 10580 RVA: 0x0009E9F1 File Offset: 0x0009CBF1
		[XmlAttribute("StartTime")]
		[Bindable(true)]
		public DateTime? StartTime
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnDmucMadangky.Columns.StartTime);
			}
			set
			{
				base.SetColumnValue(KnDmucMadangky.Columns.StartTime, value);
			}
		}

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06002955 RID: 10581 RVA: 0x0009EA08 File Offset: 0x0009CC08
		// (set) Token: 0x06002956 RID: 10582 RVA: 0x0009EA25 File Offset: 0x0009CC25
		[Bindable(true)]
		[XmlAttribute("EndTime")]
		public DateTime? EndTime
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnDmucMadangky.Columns.EndTime);
			}
			set
			{
				base.SetColumnValue(KnDmucMadangky.Columns.EndTime, value);
			}
		}

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x06002957 RID: 10583 RVA: 0x0009EA3C File Offset: 0x0009CC3C
		// (set) Token: 0x06002958 RID: 10584 RVA: 0x0009EA59 File Offset: 0x0009CC59
		[XmlAttribute("UnlockBy")]
		[Bindable(true)]
		public string UnlockBy
		{
			get
			{
				return base.GetColumnValue<string>(KnDmucMadangky.Columns.UnlockBy);
			}
			set
			{
				base.SetColumnValue(KnDmucMadangky.Columns.UnlockBy, value);
			}
		}

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x06002959 RID: 10585 RVA: 0x0009EA6C File Offset: 0x0009CC6C
		// (set) Token: 0x0600295A RID: 10586 RVA: 0x0009EA89 File Offset: 0x0009CC89
		[Bindable(true)]
		[XmlAttribute("UnlockTime")]
		public DateTime? UnlockTime
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnDmucMadangky.Columns.UnlockTime);
			}
			set
			{
				base.SetColumnValue(KnDmucMadangky.Columns.UnlockTime, value);
			}
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x0009EAA0 File Offset: 0x0009CCA0
		public static void Insert(int varStt, string varMaDangky, short varNam, byte varTrangThai, byte varLoai, string varUsedBy, DateTime? varStartTime, DateTime? varEndTime, string varUnlockBy, DateTime? varUnlockTime)
		{
			KnDmucMadangky knDmucMadangky = new KnDmucMadangky();
			knDmucMadangky.Stt = varStt;
			knDmucMadangky.MaDangky = varMaDangky;
			knDmucMadangky.Nam = varNam;
			knDmucMadangky.TrangThai = varTrangThai;
			knDmucMadangky.Loai = varLoai;
			knDmucMadangky.UsedBy = varUsedBy;
			knDmucMadangky.StartTime = varStartTime;
			knDmucMadangky.EndTime = varEndTime;
			knDmucMadangky.UnlockBy = varUnlockBy;
			knDmucMadangky.UnlockTime = varUnlockTime;
			if (HttpContext.Current != null)
			{
				knDmucMadangky.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				knDmucMadangky.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600295C RID: 10588 RVA: 0x0009EB4C File Offset: 0x0009CD4C
		public static void Update(int varStt, string varMaDangky, short varNam, byte varTrangThai, byte varLoai, string varUsedBy, DateTime? varStartTime, DateTime? varEndTime, string varUnlockBy, DateTime? varUnlockTime)
		{
			KnDmucMadangky knDmucMadangky = new KnDmucMadangky();
			knDmucMadangky.Stt = varStt;
			knDmucMadangky.MaDangky = varMaDangky;
			knDmucMadangky.Nam = varNam;
			knDmucMadangky.TrangThai = varTrangThai;
			knDmucMadangky.Loai = varLoai;
			knDmucMadangky.UsedBy = varUsedBy;
			knDmucMadangky.StartTime = varStartTime;
			knDmucMadangky.EndTime = varEndTime;
			knDmucMadangky.UnlockBy = varUnlockBy;
			knDmucMadangky.UnlockTime = varUnlockTime;
			knDmucMadangky.IsNew = false;
			if (HttpContext.Current != null)
			{
				knDmucMadangky.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				knDmucMadangky.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x0600295D RID: 10589 RVA: 0x0009EC00 File Offset: 0x0009CE00
		public static TableSchema.TableColumn SttColumn
		{
			get
			{
				return KnDmucMadangky.Schema.Columns[0];
			}
		}

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x0600295E RID: 10590 RVA: 0x0009EC24 File Offset: 0x0009CE24
		public static TableSchema.TableColumn MaDangkyColumn
		{
			get
			{
				return KnDmucMadangky.Schema.Columns[1];
			}
		}

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x0600295F RID: 10591 RVA: 0x0009EC48 File Offset: 0x0009CE48
		public static TableSchema.TableColumn NamColumn
		{
			get
			{
				return KnDmucMadangky.Schema.Columns[2];
			}
		}

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06002960 RID: 10592 RVA: 0x0009EC6C File Offset: 0x0009CE6C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KnDmucMadangky.Schema.Columns[3];
			}
		}

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06002961 RID: 10593 RVA: 0x0009EC90 File Offset: 0x0009CE90
		public static TableSchema.TableColumn LoaiColumn
		{
			get
			{
				return KnDmucMadangky.Schema.Columns[4];
			}
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x06002962 RID: 10594 RVA: 0x0009ECB4 File Offset: 0x0009CEB4
		public static TableSchema.TableColumn UsedByColumn
		{
			get
			{
				return KnDmucMadangky.Schema.Columns[5];
			}
		}

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x06002963 RID: 10595 RVA: 0x0009ECD8 File Offset: 0x0009CED8
		public static TableSchema.TableColumn StartTimeColumn
		{
			get
			{
				return KnDmucMadangky.Schema.Columns[6];
			}
		}

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06002964 RID: 10596 RVA: 0x0009ECFC File Offset: 0x0009CEFC
		public static TableSchema.TableColumn EndTimeColumn
		{
			get
			{
				return KnDmucMadangky.Schema.Columns[7];
			}
		}

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06002965 RID: 10597 RVA: 0x0009ED20 File Offset: 0x0009CF20
		public static TableSchema.TableColumn UnlockByColumn
		{
			get
			{
				return KnDmucMadangky.Schema.Columns[8];
			}
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06002966 RID: 10598 RVA: 0x0009ED44 File Offset: 0x0009CF44
		public static TableSchema.TableColumn UnlockTimeColumn
		{
			get
			{
				return KnDmucMadangky.Schema.Columns[9];
			}
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x0009ED68 File Offset: 0x0009CF68
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x0009ED80 File Offset: 0x0009CF80
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x0009ED98 File Offset: 0x0009CF98
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x0009EDA0 File Offset: 0x0009CFA0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x0009EDA9 File Offset: 0x0009CFA9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x0009EDB2 File Offset: 0x0009CFB2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x0009EDBC File Offset: 0x0009CFBC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x0009EDD4 File Offset: 0x0009CFD4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x0009EDEC File Offset: 0x0009CFEC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x0009EE04 File Offset: 0x0009D004
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x0009EE1C File Offset: 0x0009D01C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x0009EE34 File Offset: 0x0009D034
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x0009EE4B File Offset: 0x0009D04B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x0009EE53 File Offset: 0x0009D053
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002975 RID: 10613 RVA: 0x0009EE5B File Offset: 0x0009D05B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x0009EE64 File Offset: 0x0009D064
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x0009EE7C File Offset: 0x0009D07C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x0009EE94 File Offset: 0x0009D094
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x0009EEAC File Offset: 0x0009D0AC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x0009EEC3 File Offset: 0x0009D0C3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600297B RID: 10619 RVA: 0x0009EED0 File Offset: 0x0009D0D0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600297C RID: 10620 RVA: 0x0009EEE8 File Offset: 0x0009D0E8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x0009EF00 File Offset: 0x0009D100
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x0009EF18 File Offset: 0x0009D118
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x0009EF30 File Offset: 0x0009D130
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002980 RID: 10624 RVA: 0x0009EF48 File Offset: 0x0009D148
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002981 RID: 10625 RVA: 0x0009EF54 File Offset: 0x0009D154
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x0009EF6B File Offset: 0x0009D16B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x0009EF74 File Offset: 0x0009D174
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x0009EF80 File Offset: 0x0009D180
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x0009EF97 File Offset: 0x0009D197
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x0009EF9F File Offset: 0x0009D19F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x0009EFA7 File Offset: 0x0009D1A7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x0009EFB0 File Offset: 0x0009D1B0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x0009EFC7 File Offset: 0x0009D1C7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600298A RID: 10634 RVA: 0x0009EFD0 File Offset: 0x0009D1D0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x0009EFE7 File Offset: 0x0009D1E7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x0009EFF0 File Offset: 0x0009D1F0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x0009F008 File Offset: 0x0009D208
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x0009F020 File Offset: 0x0009D220
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000130 RID: 304
		public struct Columns
		{
			// Token: 0x040008E9 RID: 2281
			public static string Stt = "STT";

			// Token: 0x040008EA RID: 2282
			public static string MaDangky = "ma_dangky";

			// Token: 0x040008EB RID: 2283
			public static string Nam = "nam";

			// Token: 0x040008EC RID: 2284
			public static string TrangThai = "trang_thai";

			// Token: 0x040008ED RID: 2285
			public static string Loai = "loai";

			// Token: 0x040008EE RID: 2286
			public static string UsedBy = "used_by";

			// Token: 0x040008EF RID: 2287
			public static string StartTime = "start_time";

			// Token: 0x040008F0 RID: 2288
			public static string EndTime = "end_time";

			// Token: 0x040008F1 RID: 2289
			public static string UnlockBy = "unlock_by";

			// Token: 0x040008F2 RID: 2290
			public static string UnlockTime = "unlock_time";
		}
	}
}
