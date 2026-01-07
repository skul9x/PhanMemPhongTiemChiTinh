using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000CE RID: 206
	[Serializable]
	public class KcbPhieuhenTiemchungChitiet : ActiveRecord<KcbPhieuhenTiemchungChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001B2A RID: 6954 RVA: 0x000680EC File Offset: 0x000662EC
		public KcbPhieuhenTiemchungChitiet()
		{
			KcbPhieuhenTiemchungChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x0006810B File Offset: 0x0006630B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x00068118 File Offset: 0x00066318
		public KcbPhieuhenTiemchungChitiet(bool useDatabaseDefaults)
		{
			KcbPhieuhenTiemchungChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x0006814A File Offset: 0x0006634A
		public KcbPhieuhenTiemchungChitiet(object keyID)
		{
			KcbPhieuhenTiemchungChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x0006816A File Offset: 0x0006636A
		public KcbPhieuhenTiemchungChitiet(string columnName, object columnValue)
		{
			KcbPhieuhenTiemchungChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x0006818B File Offset: 0x0006638B
		protected static void SetSQLProps()
		{
			KcbPhieuhenTiemchungChitiet.GetTableSchema();
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x00068194 File Offset: 0x00066394
		public static Query CreateQuery()
		{
			return new Query(KcbPhieuhenTiemchungChitiet.Schema);
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06001B31 RID: 6961 RVA: 0x000681B0 File Offset: 0x000663B0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbPhieuhenTiemchungChitiet>.BaseSchema == null)
				{
					KcbPhieuhenTiemchungChitiet.SetSQLProps();
				}
				return RecordBase<KcbPhieuhenTiemchungChitiet>.BaseSchema;
			}
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x000681DC File Offset: 0x000663DC
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbPhieuhenTiemchungChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_phieuhen_tiemchung_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitiet";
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
				tableColumn2.ColumnName = "id";
				tableColumn2.DataType = DbType.Int64;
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
				tableColumn3.ColumnName = "mui_thu";
				tableColumn3.DataType = DbType.Byte;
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
				tableColumn4.ColumnName = "ngay_hen";
				tableColumn4.DataType = DbType.DateTime;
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
				tableColumn5.ColumnName = "nguoi_tiem";
				tableColumn5.DataType = DbType.Int16;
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
				tableColumn6.ColumnName = "ngay_tiem";
				tableColumn6.DataType = DbType.DateTime;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "trang_thai";
				tableColumn7.DataType = DbType.Byte;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ghi_chu";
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
				RecordBase<KcbPhieuhenTiemchungChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_phieuhen_tiemchung_chitiet", table);
			}
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x00068610 File Offset: 0x00066810
		// (set) Token: 0x06001B34 RID: 6964 RVA: 0x0006862D File Offset: 0x0006682D
		[Bindable(true)]
		[XmlAttribute("IdChitiet")]
		public long IdChitiet
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuhenTiemchungChitiet.Columns.IdChitiet);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.IdChitiet, value);
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x00068644 File Offset: 0x00066844
		// (set) Token: 0x06001B36 RID: 6966 RVA: 0x00068661 File Offset: 0x00066861
		[XmlAttribute("Id")]
		[Bindable(true)]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuhenTiemchungChitiet.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.Id, value);
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06001B37 RID: 6967 RVA: 0x00068678 File Offset: 0x00066878
		// (set) Token: 0x06001B38 RID: 6968 RVA: 0x00068695 File Offset: 0x00066895
		[XmlAttribute("MuiThu")]
		[Bindable(true)]
		public byte MuiThu
		{
			get
			{
				return base.GetColumnValue<byte>(KcbPhieuhenTiemchungChitiet.Columns.MuiThu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.MuiThu, value);
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06001B39 RID: 6969 RVA: 0x000686AC File Offset: 0x000668AC
		// (set) Token: 0x06001B3A RID: 6970 RVA: 0x000686C9 File Offset: 0x000668C9
		[XmlAttribute("NgayHen")]
		[Bindable(true)]
		public DateTime NgayHen
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuhenTiemchungChitiet.Columns.NgayHen);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.NgayHen, value);
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06001B3B RID: 6971 RVA: 0x000686E0 File Offset: 0x000668E0
		// (set) Token: 0x06001B3C RID: 6972 RVA: 0x000686FD File Offset: 0x000668FD
		[XmlAttribute("NguoiTiem")]
		[Bindable(true)]
		public short? NguoiTiem
		{
			get
			{
				return base.GetColumnValue<short?>(KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem, value);
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06001B3D RID: 6973 RVA: 0x00068714 File Offset: 0x00066914
		// (set) Token: 0x06001B3E RID: 6974 RVA: 0x00068731 File Offset: 0x00066931
		[Bindable(true)]
		[XmlAttribute("NgayTiem")]
		public DateTime? NgayTiem
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuhenTiemchungChitiet.Columns.NgayTiem);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.NgayTiem, value);
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06001B3F RID: 6975 RVA: 0x00068748 File Offset: 0x00066948
		// (set) Token: 0x06001B40 RID: 6976 RVA: 0x00068765 File Offset: 0x00066965
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(KcbPhieuhenTiemchungChitiet.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06001B41 RID: 6977 RVA: 0x0006877C File Offset: 0x0006697C
		// (set) Token: 0x06001B42 RID: 6978 RVA: 0x00068799 File Offset: 0x00066999
		[Bindable(true)]
		[XmlAttribute("GhiChu")]
		public string GhiChu
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuhenTiemchungChitiet.Columns.GhiChu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.GhiChu, value);
			}
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x000687AC File Offset: 0x000669AC
		public static void Insert(long varId, byte varMuiThu, DateTime varNgayHen, short? varNguoiTiem, DateTime? varNgayTiem, byte varTrangThai, string varGhiChu)
		{
			KcbPhieuhenTiemchungChitiet kcbPhieuhenTiemchungChitiet = new KcbPhieuhenTiemchungChitiet();
			kcbPhieuhenTiemchungChitiet.Id = varId;
			kcbPhieuhenTiemchungChitiet.MuiThu = varMuiThu;
			kcbPhieuhenTiemchungChitiet.NgayHen = varNgayHen;
			kcbPhieuhenTiemchungChitiet.NguoiTiem = varNguoiTiem;
			kcbPhieuhenTiemchungChitiet.NgayTiem = varNgayTiem;
			kcbPhieuhenTiemchungChitiet.TrangThai = varTrangThai;
			kcbPhieuhenTiemchungChitiet.GhiChu = varGhiChu;
			if (HttpContext.Current != null)
			{
				kcbPhieuhenTiemchungChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuhenTiemchungChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x0006883C File Offset: 0x00066A3C
		public static void Update(long varIdChitiet, long varId, byte varMuiThu, DateTime varNgayHen, short? varNguoiTiem, DateTime? varNgayTiem, byte varTrangThai, string varGhiChu)
		{
			KcbPhieuhenTiemchungChitiet kcbPhieuhenTiemchungChitiet = new KcbPhieuhenTiemchungChitiet();
			kcbPhieuhenTiemchungChitiet.IdChitiet = varIdChitiet;
			kcbPhieuhenTiemchungChitiet.Id = varId;
			kcbPhieuhenTiemchungChitiet.MuiThu = varMuiThu;
			kcbPhieuhenTiemchungChitiet.NgayHen = varNgayHen;
			kcbPhieuhenTiemchungChitiet.NguoiTiem = varNguoiTiem;
			kcbPhieuhenTiemchungChitiet.NgayTiem = varNgayTiem;
			kcbPhieuhenTiemchungChitiet.TrangThai = varTrangThai;
			kcbPhieuhenTiemchungChitiet.GhiChu = varGhiChu;
			kcbPhieuhenTiemchungChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbPhieuhenTiemchungChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuhenTiemchungChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06001B45 RID: 6981 RVA: 0x000688DC File Offset: 0x00066ADC
		public static TableSchema.TableColumn IdChitietColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06001B46 RID: 6982 RVA: 0x00068900 File Offset: 0x00066B00
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06001B47 RID: 6983 RVA: 0x00068924 File Offset: 0x00066B24
		public static TableSchema.TableColumn MuiThuColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06001B48 RID: 6984 RVA: 0x00068948 File Offset: 0x00066B48
		public static TableSchema.TableColumn NgayHenColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06001B49 RID: 6985 RVA: 0x0006896C File Offset: 0x00066B6C
		public static TableSchema.TableColumn NguoiTiemColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06001B4A RID: 6986 RVA: 0x00068990 File Offset: 0x00066B90
		public static TableSchema.TableColumn NgayTiemColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06001B4B RID: 6987 RVA: 0x000689B4 File Offset: 0x00066BB4
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06001B4C RID: 6988 RVA: 0x000689D8 File Offset: 0x00066BD8
		public static TableSchema.TableColumn GhiChuColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x000689FC File Offset: 0x00066BFC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x00068A14 File Offset: 0x00066C14
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x00068A2C File Offset: 0x00066C2C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x00068A34 File Offset: 0x00066C34
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x00068A3D File Offset: 0x00066C3D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x00068A46 File Offset: 0x00066C46
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x00068A50 File Offset: 0x00066C50
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x00068A68 File Offset: 0x00066C68
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x00068A80 File Offset: 0x00066C80
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x00068A98 File Offset: 0x00066C98
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x00068AB0 File Offset: 0x00066CB0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x00068AC8 File Offset: 0x00066CC8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x00068ADF File Offset: 0x00066CDF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x00068AE7 File Offset: 0x00066CE7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x00068AEF File Offset: 0x00066CEF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x00068AF8 File Offset: 0x00066CF8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x00068B10 File Offset: 0x00066D10
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x00068B28 File Offset: 0x00066D28
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x00068B40 File Offset: 0x00066D40
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x00068B57 File Offset: 0x00066D57
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x00068B64 File Offset: 0x00066D64
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x00068B7C File Offset: 0x00066D7C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x00068B94 File Offset: 0x00066D94
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x00068BAC File Offset: 0x00066DAC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x00068BC4 File Offset: 0x00066DC4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x00068BDC File Offset: 0x00066DDC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x00068BE8 File Offset: 0x00066DE8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x00068BFF File Offset: 0x00066DFF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x00068C08 File Offset: 0x00066E08
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x00068C14 File Offset: 0x00066E14
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x00068C2B File Offset: 0x00066E2B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x00068C33 File Offset: 0x00066E33
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x00068C3B File Offset: 0x00066E3B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x00068C44 File Offset: 0x00066E44
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x00068C5B File Offset: 0x00066E5B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x00068C64 File Offset: 0x00066E64
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x00068C7B File Offset: 0x00066E7B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x00068C84 File Offset: 0x00066E84
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x00068C9C File Offset: 0x00066E9C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x00068CB4 File Offset: 0x00066EB4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000CF RID: 207
		public struct Columns
		{
			// Token: 0x040005DD RID: 1501
			public static string IdChitiet = "id_chitiet";

			// Token: 0x040005DE RID: 1502
			public static string Id = "id";

			// Token: 0x040005DF RID: 1503
			public static string MuiThu = "mui_thu";

			// Token: 0x040005E0 RID: 1504
			public static string NgayHen = "ngay_hen";

			// Token: 0x040005E1 RID: 1505
			public static string NguoiTiem = "nguoi_tiem";

			// Token: 0x040005E2 RID: 1506
			public static string NgayTiem = "ngay_tiem";

			// Token: 0x040005E3 RID: 1507
			public static string TrangThai = "trang_thai";

			// Token: 0x040005E4 RID: 1508
			public static string GhiChu = "ghi_chu";
		}
	}
}
