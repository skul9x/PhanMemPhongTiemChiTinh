using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A3 RID: 163
	[Serializable]
	public class KcbDmucLuotkham : ActiveRecord<KcbDmucLuotkham>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001424 RID: 5156 RVA: 0x0004BC6C File Offset: 0x00049E6C
		public KcbDmucLuotkham()
		{
			KcbDmucLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x0004BC8B File Offset: 0x00049E8B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x0004BC98 File Offset: 0x00049E98
		public KcbDmucLuotkham(bool useDatabaseDefaults)
		{
			KcbDmucLuotkham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x0004BCCA File Offset: 0x00049ECA
		public KcbDmucLuotkham(object keyID)
		{
			KcbDmucLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x0004BCEA File Offset: 0x00049EEA
		public KcbDmucLuotkham(string columnName, object columnValue)
		{
			KcbDmucLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x0004BD0B File Offset: 0x00049F0B
		protected static void SetSQLProps()
		{
			KcbDmucLuotkham.GetTableSchema();
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x0004BD14 File Offset: 0x00049F14
		public static Query CreateQuery()
		{
			return new Query(KcbDmucLuotkham.Schema);
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x0004BD30 File Offset: 0x00049F30
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbDmucLuotkham>.BaseSchema == null)
				{
					KcbDmucLuotkham.SetSQLProps();
				}
				return RecordBase<KcbDmucLuotkham>.BaseSchema;
			}
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x0004BD5C File Offset: 0x00049F5C
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbDmucLuotkham>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_dmuc_luotkham", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "ma_luotkham";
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
				RecordBase<KcbDmucLuotkham>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_dmuc_luotkham", table);
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x0600142D RID: 5165 RVA: 0x0004C288 File Offset: 0x0004A488
		// (set) Token: 0x0600142E RID: 5166 RVA: 0x0004C2A5 File Offset: 0x0004A4A5
		[Bindable(true)]
		[XmlAttribute("Stt")]
		public int Stt
		{
			get
			{
				return base.GetColumnValue<int>(KcbDmucLuotkham.Columns.Stt);
			}
			set
			{
				base.SetColumnValue(KcbDmucLuotkham.Columns.Stt, value);
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x0600142F RID: 5167 RVA: 0x0004C2BC File Offset: 0x0004A4BC
		// (set) Token: 0x06001430 RID: 5168 RVA: 0x0004C2D9 File Offset: 0x0004A4D9
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbDmucLuotkham.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbDmucLuotkham.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001431 RID: 5169 RVA: 0x0004C2EC File Offset: 0x0004A4EC
		// (set) Token: 0x06001432 RID: 5170 RVA: 0x0004C309 File Offset: 0x0004A509
		[Bindable(true)]
		[XmlAttribute("Nam")]
		public short Nam
		{
			get
			{
				return base.GetColumnValue<short>(KcbDmucLuotkham.Columns.Nam);
			}
			set
			{
				base.SetColumnValue(KcbDmucLuotkham.Columns.Nam, value);
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001433 RID: 5171 RVA: 0x0004C320 File Offset: 0x0004A520
		// (set) Token: 0x06001434 RID: 5172 RVA: 0x0004C33D File Offset: 0x0004A53D
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(KcbDmucLuotkham.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbDmucLuotkham.Columns.TrangThai, value);
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001435 RID: 5173 RVA: 0x0004C354 File Offset: 0x0004A554
		// (set) Token: 0x06001436 RID: 5174 RVA: 0x0004C371 File Offset: 0x0004A571
		[XmlAttribute("Loai")]
		[Bindable(true)]
		public byte Loai
		{
			get
			{
				return base.GetColumnValue<byte>(KcbDmucLuotkham.Columns.Loai);
			}
			set
			{
				base.SetColumnValue(KcbDmucLuotkham.Columns.Loai, value);
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001437 RID: 5175 RVA: 0x0004C388 File Offset: 0x0004A588
		// (set) Token: 0x06001438 RID: 5176 RVA: 0x0004C3A5 File Offset: 0x0004A5A5
		[XmlAttribute("UsedBy")]
		[Bindable(true)]
		public string UsedBy
		{
			get
			{
				return base.GetColumnValue<string>(KcbDmucLuotkham.Columns.UsedBy);
			}
			set
			{
				base.SetColumnValue(KcbDmucLuotkham.Columns.UsedBy, value);
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x0004C3B8 File Offset: 0x0004A5B8
		// (set) Token: 0x0600143A RID: 5178 RVA: 0x0004C3D5 File Offset: 0x0004A5D5
		[Bindable(true)]
		[XmlAttribute("StartTime")]
		public DateTime? StartTime
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDmucLuotkham.Columns.StartTime);
			}
			set
			{
				base.SetColumnValue(KcbDmucLuotkham.Columns.StartTime, value);
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x0004C3EC File Offset: 0x0004A5EC
		// (set) Token: 0x0600143C RID: 5180 RVA: 0x0004C409 File Offset: 0x0004A609
		[XmlAttribute("EndTime")]
		[Bindable(true)]
		public DateTime? EndTime
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDmucLuotkham.Columns.EndTime);
			}
			set
			{
				base.SetColumnValue(KcbDmucLuotkham.Columns.EndTime, value);
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x0004C420 File Offset: 0x0004A620
		// (set) Token: 0x0600143E RID: 5182 RVA: 0x0004C43D File Offset: 0x0004A63D
		[XmlAttribute("UnlockBy")]
		[Bindable(true)]
		public string UnlockBy
		{
			get
			{
				return base.GetColumnValue<string>(KcbDmucLuotkham.Columns.UnlockBy);
			}
			set
			{
				base.SetColumnValue(KcbDmucLuotkham.Columns.UnlockBy, value);
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x0004C450 File Offset: 0x0004A650
		// (set) Token: 0x06001440 RID: 5184 RVA: 0x0004C46D File Offset: 0x0004A66D
		[Bindable(true)]
		[XmlAttribute("UnlockTime")]
		public DateTime? UnlockTime
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDmucLuotkham.Columns.UnlockTime);
			}
			set
			{
				base.SetColumnValue(KcbDmucLuotkham.Columns.UnlockTime, value);
			}
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x0004C484 File Offset: 0x0004A684
		public static void Insert(int varStt, string varMaLuotkham, short varNam, byte varTrangThai, byte varLoai, string varUsedBy, DateTime? varStartTime, DateTime? varEndTime, string varUnlockBy, DateTime? varUnlockTime)
		{
			KcbDmucLuotkham kcbDmucLuotkham = new KcbDmucLuotkham();
			kcbDmucLuotkham.Stt = varStt;
			kcbDmucLuotkham.MaLuotkham = varMaLuotkham;
			kcbDmucLuotkham.Nam = varNam;
			kcbDmucLuotkham.TrangThai = varTrangThai;
			kcbDmucLuotkham.Loai = varLoai;
			kcbDmucLuotkham.UsedBy = varUsedBy;
			kcbDmucLuotkham.StartTime = varStartTime;
			kcbDmucLuotkham.EndTime = varEndTime;
			kcbDmucLuotkham.UnlockBy = varUnlockBy;
			kcbDmucLuotkham.UnlockTime = varUnlockTime;
			if (HttpContext.Current != null)
			{
				kcbDmucLuotkham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDmucLuotkham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x0004C530 File Offset: 0x0004A730
		public static void Update(int varStt, string varMaLuotkham, short varNam, byte varTrangThai, byte varLoai, string varUsedBy, DateTime? varStartTime, DateTime? varEndTime, string varUnlockBy, DateTime? varUnlockTime)
		{
			KcbDmucLuotkham kcbDmucLuotkham = new KcbDmucLuotkham();
			kcbDmucLuotkham.Stt = varStt;
			kcbDmucLuotkham.MaLuotkham = varMaLuotkham;
			kcbDmucLuotkham.Nam = varNam;
			kcbDmucLuotkham.TrangThai = varTrangThai;
			kcbDmucLuotkham.Loai = varLoai;
			kcbDmucLuotkham.UsedBy = varUsedBy;
			kcbDmucLuotkham.StartTime = varStartTime;
			kcbDmucLuotkham.EndTime = varEndTime;
			kcbDmucLuotkham.UnlockBy = varUnlockBy;
			kcbDmucLuotkham.UnlockTime = varUnlockTime;
			kcbDmucLuotkham.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbDmucLuotkham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDmucLuotkham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001443 RID: 5187 RVA: 0x0004C5E4 File Offset: 0x0004A7E4
		public static TableSchema.TableColumn SttColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[0];
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x0004C608 File Offset: 0x0004A808
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[1];
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001445 RID: 5189 RVA: 0x0004C62C File Offset: 0x0004A82C
		public static TableSchema.TableColumn NamColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[2];
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001446 RID: 5190 RVA: 0x0004C650 File Offset: 0x0004A850
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[3];
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001447 RID: 5191 RVA: 0x0004C674 File Offset: 0x0004A874
		public static TableSchema.TableColumn LoaiColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[4];
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x0004C698 File Offset: 0x0004A898
		public static TableSchema.TableColumn UsedByColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[5];
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001449 RID: 5193 RVA: 0x0004C6BC File Offset: 0x0004A8BC
		public static TableSchema.TableColumn StartTimeColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[6];
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x0600144A RID: 5194 RVA: 0x0004C6E0 File Offset: 0x0004A8E0
		public static TableSchema.TableColumn EndTimeColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[7];
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x0600144B RID: 5195 RVA: 0x0004C704 File Offset: 0x0004A904
		public static TableSchema.TableColumn UnlockByColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[8];
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x0004C728 File Offset: 0x0004A928
		public static TableSchema.TableColumn UnlockTimeColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[9];
			}
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x0004C74C File Offset: 0x0004A94C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x0004C764 File Offset: 0x0004A964
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x0004C77C File Offset: 0x0004A97C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x0004C784 File Offset: 0x0004A984
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x0004C78D File Offset: 0x0004A98D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x0004C796 File Offset: 0x0004A996
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x0004C7A0 File Offset: 0x0004A9A0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x0004C7B8 File Offset: 0x0004A9B8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x0004C7D0 File Offset: 0x0004A9D0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x0004C7E8 File Offset: 0x0004A9E8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x0004C800 File Offset: 0x0004AA00
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x0004C818 File Offset: 0x0004AA18
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x0004C82F File Offset: 0x0004AA2F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x0004C837 File Offset: 0x0004AA37
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x0004C83F File Offset: 0x0004AA3F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x0004C848 File Offset: 0x0004AA48
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x0004C860 File Offset: 0x0004AA60
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x0004C878 File Offset: 0x0004AA78
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0004C890 File Offset: 0x0004AA90
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x0004C8A7 File Offset: 0x0004AAA7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x0004C8B4 File Offset: 0x0004AAB4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x0004C8CC File Offset: 0x0004AACC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x0004C8E4 File Offset: 0x0004AAE4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x0004C8FC File Offset: 0x0004AAFC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x0004C914 File Offset: 0x0004AB14
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x0004C92C File Offset: 0x0004AB2C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x0004C938 File Offset: 0x0004AB38
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x0004C94F File Offset: 0x0004AB4F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0004C958 File Offset: 0x0004AB58
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x0004C964 File Offset: 0x0004AB64
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x0004C97B File Offset: 0x0004AB7B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x0004C983 File Offset: 0x0004AB83
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x0004C98B File Offset: 0x0004AB8B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x0004C994 File Offset: 0x0004AB94
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x0004C9AB File Offset: 0x0004ABAB
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x0004C9B4 File Offset: 0x0004ABB4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x0004C9CB File Offset: 0x0004ABCB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x0004C9D4 File Offset: 0x0004ABD4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x0004C9EC File Offset: 0x0004ABEC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x0004CA04 File Offset: 0x0004AC04
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000A4 RID: 164
		public struct Columns
		{
			// Token: 0x04000456 RID: 1110
			public static string Stt = "STT";

			// Token: 0x04000457 RID: 1111
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000458 RID: 1112
			public static string Nam = "nam";

			// Token: 0x04000459 RID: 1113
			public static string TrangThai = "trang_thai";

			// Token: 0x0400045A RID: 1114
			public static string Loai = "loai";

			// Token: 0x0400045B RID: 1115
			public static string UsedBy = "used_by";

			// Token: 0x0400045C RID: 1116
			public static string StartTime = "start_time";

			// Token: 0x0400045D RID: 1117
			public static string EndTime = "end_time";

			// Token: 0x0400045E RID: 1118
			public static string UnlockBy = "unlock_by";

			// Token: 0x0400045F RID: 1119
			public static string UnlockTime = "unlock_time";
		}
	}
}
