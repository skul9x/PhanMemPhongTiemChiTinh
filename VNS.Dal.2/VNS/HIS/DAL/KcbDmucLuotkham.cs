using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000CF RID: 207
	[Serializable]
	public class KcbDmucLuotkham : ActiveRecord<KcbDmucLuotkham>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001B71 RID: 7025 RVA: 0x00068C94 File Offset: 0x00066E94
		public KcbDmucLuotkham()
		{
			KcbDmucLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x00068CB3 File Offset: 0x00066EB3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x00068CC0 File Offset: 0x00066EC0
		public KcbDmucLuotkham(bool useDatabaseDefaults)
		{
			KcbDmucLuotkham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x00068CF2 File Offset: 0x00066EF2
		public KcbDmucLuotkham(object keyID)
		{
			KcbDmucLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x00068D12 File Offset: 0x00066F12
		public KcbDmucLuotkham(string columnName, object columnValue)
		{
			KcbDmucLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x00068D33 File Offset: 0x00066F33
		protected static void SetSQLProps()
		{
			KcbDmucLuotkham.GetTableSchema();
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x00068D3C File Offset: 0x00066F3C
		public static Query CreateQuery()
		{
			return new Query(KcbDmucLuotkham.Schema);
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06001B78 RID: 7032 RVA: 0x00068D58 File Offset: 0x00066F58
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

		// Token: 0x06001B79 RID: 7033 RVA: 0x00068D84 File Offset: 0x00066F84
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

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06001B7A RID: 7034 RVA: 0x000692B0 File Offset: 0x000674B0
		// (set) Token: 0x06001B7B RID: 7035 RVA: 0x000692CD File Offset: 0x000674CD
		[XmlAttribute("Stt")]
		[Bindable(true)]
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

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06001B7C RID: 7036 RVA: 0x000692E4 File Offset: 0x000674E4
		// (set) Token: 0x06001B7D RID: 7037 RVA: 0x00069301 File Offset: 0x00067501
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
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

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06001B7E RID: 7038 RVA: 0x00069314 File Offset: 0x00067514
		// (set) Token: 0x06001B7F RID: 7039 RVA: 0x00069331 File Offset: 0x00067531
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

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06001B80 RID: 7040 RVA: 0x00069348 File Offset: 0x00067548
		// (set) Token: 0x06001B81 RID: 7041 RVA: 0x00069365 File Offset: 0x00067565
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

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06001B82 RID: 7042 RVA: 0x0006937C File Offset: 0x0006757C
		// (set) Token: 0x06001B83 RID: 7043 RVA: 0x00069399 File Offset: 0x00067599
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

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06001B84 RID: 7044 RVA: 0x000693B0 File Offset: 0x000675B0
		// (set) Token: 0x06001B85 RID: 7045 RVA: 0x000693CD File Offset: 0x000675CD
		[Bindable(true)]
		[XmlAttribute("UsedBy")]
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

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06001B86 RID: 7046 RVA: 0x000693E0 File Offset: 0x000675E0
		// (set) Token: 0x06001B87 RID: 7047 RVA: 0x000693FD File Offset: 0x000675FD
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

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06001B88 RID: 7048 RVA: 0x00069414 File Offset: 0x00067614
		// (set) Token: 0x06001B89 RID: 7049 RVA: 0x00069431 File Offset: 0x00067631
		[Bindable(true)]
		[XmlAttribute("EndTime")]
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

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06001B8A RID: 7050 RVA: 0x00069448 File Offset: 0x00067648
		// (set) Token: 0x06001B8B RID: 7051 RVA: 0x00069465 File Offset: 0x00067665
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

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06001B8C RID: 7052 RVA: 0x00069478 File Offset: 0x00067678
		// (set) Token: 0x06001B8D RID: 7053 RVA: 0x00069495 File Offset: 0x00067695
		[XmlAttribute("UnlockTime")]
		[Bindable(true)]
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

		// Token: 0x06001B8E RID: 7054 RVA: 0x000694AC File Offset: 0x000676AC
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

		// Token: 0x06001B8F RID: 7055 RVA: 0x00069558 File Offset: 0x00067758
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

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x0006960C File Offset: 0x0006780C
		public static TableSchema.TableColumn SttColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[0];
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x00069630 File Offset: 0x00067830
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[1];
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06001B92 RID: 7058 RVA: 0x00069654 File Offset: 0x00067854
		public static TableSchema.TableColumn NamColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[2];
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x00069678 File Offset: 0x00067878
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[3];
			}
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06001B94 RID: 7060 RVA: 0x0006969C File Offset: 0x0006789C
		public static TableSchema.TableColumn LoaiColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[4];
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06001B95 RID: 7061 RVA: 0x000696C0 File Offset: 0x000678C0
		public static TableSchema.TableColumn UsedByColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[5];
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06001B96 RID: 7062 RVA: 0x000696E4 File Offset: 0x000678E4
		public static TableSchema.TableColumn StartTimeColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[6];
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06001B97 RID: 7063 RVA: 0x00069708 File Offset: 0x00067908
		public static TableSchema.TableColumn EndTimeColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[7];
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06001B98 RID: 7064 RVA: 0x0006972C File Offset: 0x0006792C
		public static TableSchema.TableColumn UnlockByColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[8];
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06001B99 RID: 7065 RVA: 0x00069750 File Offset: 0x00067950
		public static TableSchema.TableColumn UnlockTimeColumn
		{
			get
			{
				return KcbDmucLuotkham.Schema.Columns[9];
			}
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x00069774 File Offset: 0x00067974
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x0006978C File Offset: 0x0006798C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x000697A4 File Offset: 0x000679A4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x000697AC File Offset: 0x000679AC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x000697B5 File Offset: 0x000679B5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x000697BE File Offset: 0x000679BE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x000697C8 File Offset: 0x000679C8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x000697E0 File Offset: 0x000679E0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x000697F8 File Offset: 0x000679F8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x00069810 File Offset: 0x00067A10
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x00069828 File Offset: 0x00067A28
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x00069840 File Offset: 0x00067A40
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x00069857 File Offset: 0x00067A57
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x0006985F File Offset: 0x00067A5F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x00069867 File Offset: 0x00067A67
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x00069870 File Offset: 0x00067A70
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x00069888 File Offset: 0x00067A88
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x000698A0 File Offset: 0x00067AA0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x000698B8 File Offset: 0x00067AB8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x000698CF File Offset: 0x00067ACF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x000698DC File Offset: 0x00067ADC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x000698F4 File Offset: 0x00067AF4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x0006990C File Offset: 0x00067B0C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x00069924 File Offset: 0x00067B24
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x0006993C File Offset: 0x00067B3C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x00069954 File Offset: 0x00067B54
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x00069960 File Offset: 0x00067B60
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x00069977 File Offset: 0x00067B77
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x00069980 File Offset: 0x00067B80
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x0006998C File Offset: 0x00067B8C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x000699A3 File Offset: 0x00067BA3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x000699AB File Offset: 0x00067BAB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x000699B3 File Offset: 0x00067BB3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x000699BC File Offset: 0x00067BBC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x000699D3 File Offset: 0x00067BD3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x000699DC File Offset: 0x00067BDC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001BBE RID: 7102 RVA: 0x000699F3 File Offset: 0x00067BF3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x000699FC File Offset: 0x00067BFC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x00069A14 File Offset: 0x00067C14
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x00069A2C File Offset: 0x00067C2C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000D0 RID: 208
		public struct Columns
		{
			// Token: 0x04000618 RID: 1560
			public static string Stt = "STT";

			// Token: 0x04000619 RID: 1561
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400061A RID: 1562
			public static string Nam = "nam";

			// Token: 0x0400061B RID: 1563
			public static string TrangThai = "trang_thai";

			// Token: 0x0400061C RID: 1564
			public static string Loai = "loai";

			// Token: 0x0400061D RID: 1565
			public static string UsedBy = "used_by";

			// Token: 0x0400061E RID: 1566
			public static string StartTime = "start_time";

			// Token: 0x0400061F RID: 1567
			public static string EndTime = "end_time";

			// Token: 0x04000620 RID: 1568
			public static string UnlockBy = "unlock_by";

			// Token: 0x04000621 RID: 1569
			public static string UnlockTime = "unlock_time";
		}
	}
}
