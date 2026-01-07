using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E3 RID: 227
	[Serializable]
	public class KcbLichhenTraketqua : ActiveRecord<KcbLichhenTraketqua>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001ECF RID: 7887 RVA: 0x000768DC File Offset: 0x00074ADC
		public KcbLichhenTraketqua()
		{
			KcbLichhenTraketqua.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x000768FB File Offset: 0x00074AFB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x00076908 File Offset: 0x00074B08
		public KcbLichhenTraketqua(bool useDatabaseDefaults)
		{
			KcbLichhenTraketqua.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x0007693A File Offset: 0x00074B3A
		public KcbLichhenTraketqua(object keyID)
		{
			KcbLichhenTraketqua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x0007695A File Offset: 0x00074B5A
		public KcbLichhenTraketqua(string columnName, object columnValue)
		{
			KcbLichhenTraketqua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x0007697B File Offset: 0x00074B7B
		protected static void SetSQLProps()
		{
			KcbLichhenTraketqua.GetTableSchema();
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x00076984 File Offset: 0x00074B84
		public static Query CreateQuery()
		{
			return new Query(KcbLichhenTraketqua.Schema);
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x000769A0 File Offset: 0x00074BA0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbLichhenTraketqua>.BaseSchema == null)
				{
					KcbLichhenTraketqua.SetSQLProps();
				}
				return RecordBase<KcbLichhenTraketqua>.BaseSchema;
			}
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x000769CC File Offset: 0x00074BCC
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbLichhenTraketqua>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_lichhen_traketqua", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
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
				tableColumn2.ColumnName = "ma_luotkham";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 30;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_benhnhan";
				tableColumn3.DataType = DbType.Int64;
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
				tableColumn4.ColumnName = "ngay_guimau";
				tableColumn4.DataType = DbType.DateTime;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ngay_hen";
				tableColumn5.DataType = DbType.DateTime;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "nguoi_hen";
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
				tableColumn7.ColumnName = "phuongthuc_tra";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 30;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "noidung";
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
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ghichu";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 255;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				RecordBase<KcbLichhenTraketqua>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_lichhen_traketqua", table);
			}
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06001ED8 RID: 7896 RVA: 0x00076E84 File Offset: 0x00075084
		// (set) Token: 0x06001ED9 RID: 7897 RVA: 0x00076EA1 File Offset: 0x000750A1
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbLichhenTraketqua.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbLichhenTraketqua.Columns.Id, value);
			}
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06001EDA RID: 7898 RVA: 0x00076EB8 File Offset: 0x000750B8
		// (set) Token: 0x06001EDB RID: 7899 RVA: 0x00076ED5 File Offset: 0x000750D5
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichhenTraketqua.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbLichhenTraketqua.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06001EDC RID: 7900 RVA: 0x00076EE8 File Offset: 0x000750E8
		// (set) Token: 0x06001EDD RID: 7901 RVA: 0x00076F05 File Offset: 0x00075105
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbLichhenTraketqua.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbLichhenTraketqua.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06001EDE RID: 7902 RVA: 0x00076F1C File Offset: 0x0007511C
		// (set) Token: 0x06001EDF RID: 7903 RVA: 0x00076F39 File Offset: 0x00075139
		[XmlAttribute("NgayGuimau")]
		[Bindable(true)]
		public DateTime? NgayGuimau
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichhenTraketqua.Columns.NgayGuimau);
			}
			set
			{
				base.SetColumnValue(KcbLichhenTraketqua.Columns.NgayGuimau, value);
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06001EE0 RID: 7904 RVA: 0x00076F50 File Offset: 0x00075150
		// (set) Token: 0x06001EE1 RID: 7905 RVA: 0x00076F6D File Offset: 0x0007516D
		[XmlAttribute("NgayHen")]
		[Bindable(true)]
		public DateTime? NgayHen
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichhenTraketqua.Columns.NgayHen);
			}
			set
			{
				base.SetColumnValue(KcbLichhenTraketqua.Columns.NgayHen, value);
			}
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06001EE2 RID: 7906 RVA: 0x00076F84 File Offset: 0x00075184
		// (set) Token: 0x06001EE3 RID: 7907 RVA: 0x00076FA1 File Offset: 0x000751A1
		[Bindable(true)]
		[XmlAttribute("NguoiHen")]
		public string NguoiHen
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichhenTraketqua.Columns.NguoiHen);
			}
			set
			{
				base.SetColumnValue(KcbLichhenTraketqua.Columns.NguoiHen, value);
			}
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06001EE4 RID: 7908 RVA: 0x00076FB4 File Offset: 0x000751B4
		// (set) Token: 0x06001EE5 RID: 7909 RVA: 0x00076FD1 File Offset: 0x000751D1
		[Bindable(true)]
		[XmlAttribute("PhuongthucTra")]
		public string PhuongthucTra
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichhenTraketqua.Columns.PhuongthucTra);
			}
			set
			{
				base.SetColumnValue(KcbLichhenTraketqua.Columns.PhuongthucTra, value);
			}
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06001EE6 RID: 7910 RVA: 0x00076FE4 File Offset: 0x000751E4
		// (set) Token: 0x06001EE7 RID: 7911 RVA: 0x00077001 File Offset: 0x00075201
		[Bindable(true)]
		[XmlAttribute("Noidung")]
		public string Noidung
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichhenTraketqua.Columns.Noidung);
			}
			set
			{
				base.SetColumnValue(KcbLichhenTraketqua.Columns.Noidung, value);
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06001EE8 RID: 7912 RVA: 0x00077014 File Offset: 0x00075214
		// (set) Token: 0x06001EE9 RID: 7913 RVA: 0x00077031 File Offset: 0x00075231
		[XmlAttribute("Ghichu")]
		[Bindable(true)]
		public string Ghichu
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichhenTraketqua.Columns.Ghichu);
			}
			set
			{
				base.SetColumnValue(KcbLichhenTraketqua.Columns.Ghichu, value);
			}
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x00077044 File Offset: 0x00075244
		public static void Insert(string varMaLuotkham, long varIdBenhnhan, DateTime? varNgayGuimau, DateTime? varNgayHen, string varNguoiHen, string varPhuongthucTra, string varNoidung, string varGhichu)
		{
			KcbLichhenTraketqua kcbLichhenTraketqua = new KcbLichhenTraketqua();
			kcbLichhenTraketqua.MaLuotkham = varMaLuotkham;
			kcbLichhenTraketqua.IdBenhnhan = varIdBenhnhan;
			kcbLichhenTraketqua.NgayGuimau = varNgayGuimau;
			kcbLichhenTraketqua.NgayHen = varNgayHen;
			kcbLichhenTraketqua.NguoiHen = varNguoiHen;
			kcbLichhenTraketqua.PhuongthucTra = varPhuongthucTra;
			kcbLichhenTraketqua.Noidung = varNoidung;
			kcbLichhenTraketqua.Ghichu = varGhichu;
			if (HttpContext.Current != null)
			{
				kcbLichhenTraketqua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLichhenTraketqua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x000770DC File Offset: 0x000752DC
		public static void Update(long varId, string varMaLuotkham, long varIdBenhnhan, DateTime? varNgayGuimau, DateTime? varNgayHen, string varNguoiHen, string varPhuongthucTra, string varNoidung, string varGhichu)
		{
			KcbLichhenTraketqua kcbLichhenTraketqua = new KcbLichhenTraketqua();
			kcbLichhenTraketqua.Id = varId;
			kcbLichhenTraketqua.MaLuotkham = varMaLuotkham;
			kcbLichhenTraketqua.IdBenhnhan = varIdBenhnhan;
			kcbLichhenTraketqua.NgayGuimau = varNgayGuimau;
			kcbLichhenTraketqua.NgayHen = varNgayHen;
			kcbLichhenTraketqua.NguoiHen = varNguoiHen;
			kcbLichhenTraketqua.PhuongthucTra = varPhuongthucTra;
			kcbLichhenTraketqua.Noidung = varNoidung;
			kcbLichhenTraketqua.Ghichu = varGhichu;
			kcbLichhenTraketqua.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbLichhenTraketqua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLichhenTraketqua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06001EEC RID: 7916 RVA: 0x00077184 File Offset: 0x00075384
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbLichhenTraketqua.Schema.Columns[0];
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06001EED RID: 7917 RVA: 0x000771A8 File Offset: 0x000753A8
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbLichhenTraketqua.Schema.Columns[1];
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06001EEE RID: 7918 RVA: 0x000771CC File Offset: 0x000753CC
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbLichhenTraketqua.Schema.Columns[2];
			}
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06001EEF RID: 7919 RVA: 0x000771F0 File Offset: 0x000753F0
		public static TableSchema.TableColumn NgayGuimauColumn
		{
			get
			{
				return KcbLichhenTraketqua.Schema.Columns[3];
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x00077214 File Offset: 0x00075414
		public static TableSchema.TableColumn NgayHenColumn
		{
			get
			{
				return KcbLichhenTraketqua.Schema.Columns[4];
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06001EF1 RID: 7921 RVA: 0x00077238 File Offset: 0x00075438
		public static TableSchema.TableColumn NguoiHenColumn
		{
			get
			{
				return KcbLichhenTraketqua.Schema.Columns[5];
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06001EF2 RID: 7922 RVA: 0x0007725C File Offset: 0x0007545C
		public static TableSchema.TableColumn PhuongthucTraColumn
		{
			get
			{
				return KcbLichhenTraketqua.Schema.Columns[6];
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06001EF3 RID: 7923 RVA: 0x00077280 File Offset: 0x00075480
		public static TableSchema.TableColumn NoidungColumn
		{
			get
			{
				return KcbLichhenTraketqua.Schema.Columns[7];
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06001EF4 RID: 7924 RVA: 0x000772A4 File Offset: 0x000754A4
		public static TableSchema.TableColumn GhichuColumn
		{
			get
			{
				return KcbLichhenTraketqua.Schema.Columns[8];
			}
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x000772C8 File Offset: 0x000754C8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x000772E0 File Offset: 0x000754E0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x000772F8 File Offset: 0x000754F8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x00077300 File Offset: 0x00075500
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x00077309 File Offset: 0x00075509
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x00077312 File Offset: 0x00075512
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x0007731C File Offset: 0x0007551C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x00077334 File Offset: 0x00075534
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x0007734C File Offset: 0x0007554C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x00077364 File Offset: 0x00075564
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x0007737C File Offset: 0x0007557C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x00077394 File Offset: 0x00075594
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x000773AB File Offset: 0x000755AB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x000773B3 File Offset: 0x000755B3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x000773BB File Offset: 0x000755BB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x000773C4 File Offset: 0x000755C4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x000773DC File Offset: 0x000755DC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x000773F4 File Offset: 0x000755F4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x0007740C File Offset: 0x0007560C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x00077423 File Offset: 0x00075623
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x00077430 File Offset: 0x00075630
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x00077448 File Offset: 0x00075648
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x00077460 File Offset: 0x00075660
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x00077478 File Offset: 0x00075678
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x00077490 File Offset: 0x00075690
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x000774A8 File Offset: 0x000756A8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x000774B4 File Offset: 0x000756B4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x000774CB File Offset: 0x000756CB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x000774D4 File Offset: 0x000756D4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x000774E0 File Offset: 0x000756E0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x000774F7 File Offset: 0x000756F7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x000774FF File Offset: 0x000756FF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x00077507 File Offset: 0x00075707
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x00077510 File Offset: 0x00075710
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x00077527 File Offset: 0x00075727
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x00077530 File Offset: 0x00075730
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x00077547 File Offset: 0x00075747
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x00077550 File Offset: 0x00075750
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x00077568 File Offset: 0x00075768
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x00077580 File Offset: 0x00075780
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000E4 RID: 228
		public struct Columns
		{
			// Token: 0x040006D8 RID: 1752
			public static string Id = "id";

			// Token: 0x040006D9 RID: 1753
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040006DA RID: 1754
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040006DB RID: 1755
			public static string NgayGuimau = "ngay_guimau";

			// Token: 0x040006DC RID: 1756
			public static string NgayHen = "ngay_hen";

			// Token: 0x040006DD RID: 1757
			public static string NguoiHen = "nguoi_hen";

			// Token: 0x040006DE RID: 1758
			public static string PhuongthucTra = "phuongthuc_tra";

			// Token: 0x040006DF RID: 1759
			public static string Noidung = "noidung";

			// Token: 0x040006E0 RID: 1760
			public static string Ghichu = "ghichu";
		}
	}
}
