using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200008F RID: 143
	[Serializable]
	public class HoadonCapphat : ActiveRecord<HoadonCapphat>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000DF0 RID: 3568 RVA: 0x0002E2AC File Offset: 0x0002C4AC
		public HoadonCapphat()
		{
			HoadonCapphat.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0002E2CB File Offset: 0x0002C4CB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0002E2D8 File Offset: 0x0002C4D8
		public HoadonCapphat(bool useDatabaseDefaults)
		{
			HoadonCapphat.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0002E30A File Offset: 0x0002C50A
		public HoadonCapphat(object keyID)
		{
			HoadonCapphat.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x0002E32A File Offset: 0x0002C52A
		public HoadonCapphat(string columnName, object columnValue)
		{
			HoadonCapphat.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0002E34B File Offset: 0x0002C54B
		protected static void SetSQLProps()
		{
			HoadonCapphat.GetTableSchema();
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0002E354 File Offset: 0x0002C554
		public static Query CreateQuery()
		{
			return new Query(HoadonCapphat.Schema);
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0002E370 File Offset: 0x0002C570
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<HoadonCapphat>.BaseSchema == null)
				{
					HoadonCapphat.SetSQLProps();
				}
				return RecordBase<HoadonCapphat>.BaseSchema;
			}
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0002E39C File Offset: 0x0002C59C
		private static void GetTableSchema()
		{
			if (!RecordBase<HoadonCapphat>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("hoadon_capphat", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_capphat";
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
				tableColumn2.ColumnName = "id_hoadon_mau";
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
				tableColumn3.ColumnName = "ma_nhanvien";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 30;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "mau_hoadon";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 15;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ki_hieu";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ma_quyen";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 15;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "serie_dau";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 10;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "serie_cuoi";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 10;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "serie_hientai";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 10;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngay_capphat";
				tableColumn10.DataType = DbType.DateTime;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "trang_thai";
				tableColumn11.DataType = DbType.Int16;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				RecordBase<HoadonCapphat>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("hoadon_capphat", table);
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0002E94C File Offset: 0x0002CB4C
		// (set) Token: 0x06000DFA RID: 3578 RVA: 0x0002E969 File Offset: 0x0002CB69
		[XmlAttribute("IdCapphat")]
		[Bindable(true)]
		public int IdCapphat
		{
			get
			{
				return base.GetColumnValue<int>(HoadonCapphat.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(HoadonCapphat.Columns.IdCapphat, value);
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x0002E980 File Offset: 0x0002CB80
		// (set) Token: 0x06000DFC RID: 3580 RVA: 0x0002E99D File Offset: 0x0002CB9D
		[Bindable(true)]
		[XmlAttribute("IdHoadonMau")]
		public long IdHoadonMau
		{
			get
			{
				return base.GetColumnValue<long>(HoadonCapphat.Columns.IdHoadonMau);
			}
			set
			{
				base.SetColumnValue(HoadonCapphat.Columns.IdHoadonMau, value);
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x0002E9B4 File Offset: 0x0002CBB4
		// (set) Token: 0x06000DFE RID: 3582 RVA: 0x0002E9D1 File Offset: 0x0002CBD1
		[XmlAttribute("MaNhanvien")]
		[Bindable(true)]
		public string MaNhanvien
		{
			get
			{
				return base.GetColumnValue<string>(HoadonCapphat.Columns.MaNhanvien);
			}
			set
			{
				base.SetColumnValue(HoadonCapphat.Columns.MaNhanvien, value);
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0002E9E4 File Offset: 0x0002CBE4
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x0002EA01 File Offset: 0x0002CC01
		[XmlAttribute("MauHoadon")]
		[Bindable(true)]
		public string MauHoadon
		{
			get
			{
				return base.GetColumnValue<string>(HoadonCapphat.Columns.MauHoadon);
			}
			set
			{
				base.SetColumnValue(HoadonCapphat.Columns.MauHoadon, value);
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0002EA14 File Offset: 0x0002CC14
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x0002EA31 File Offset: 0x0002CC31
		[XmlAttribute("KiHieu")]
		[Bindable(true)]
		public string KiHieu
		{
			get
			{
				return base.GetColumnValue<string>(HoadonCapphat.Columns.KiHieu);
			}
			set
			{
				base.SetColumnValue(HoadonCapphat.Columns.KiHieu, value);
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x0002EA44 File Offset: 0x0002CC44
		// (set) Token: 0x06000E04 RID: 3588 RVA: 0x0002EA61 File Offset: 0x0002CC61
		[Bindable(true)]
		[XmlAttribute("MaQuyen")]
		public string MaQuyen
		{
			get
			{
				return base.GetColumnValue<string>(HoadonCapphat.Columns.MaQuyen);
			}
			set
			{
				base.SetColumnValue(HoadonCapphat.Columns.MaQuyen, value);
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0002EA74 File Offset: 0x0002CC74
		// (set) Token: 0x06000E06 RID: 3590 RVA: 0x0002EA91 File Offset: 0x0002CC91
		[Bindable(true)]
		[XmlAttribute("SerieDau")]
		public string SerieDau
		{
			get
			{
				return base.GetColumnValue<string>(HoadonCapphat.Columns.SerieDau);
			}
			set
			{
				base.SetColumnValue(HoadonCapphat.Columns.SerieDau, value);
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x0002EAA4 File Offset: 0x0002CCA4
		// (set) Token: 0x06000E08 RID: 3592 RVA: 0x0002EAC1 File Offset: 0x0002CCC1
		[XmlAttribute("SerieCuoi")]
		[Bindable(true)]
		public string SerieCuoi
		{
			get
			{
				return base.GetColumnValue<string>(HoadonCapphat.Columns.SerieCuoi);
			}
			set
			{
				base.SetColumnValue(HoadonCapphat.Columns.SerieCuoi, value);
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x0002EAD4 File Offset: 0x0002CCD4
		// (set) Token: 0x06000E0A RID: 3594 RVA: 0x0002EAF1 File Offset: 0x0002CCF1
		[Bindable(true)]
		[XmlAttribute("SerieHientai")]
		public string SerieHientai
		{
			get
			{
				return base.GetColumnValue<string>(HoadonCapphat.Columns.SerieHientai);
			}
			set
			{
				base.SetColumnValue(HoadonCapphat.Columns.SerieHientai, value);
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x0002EB04 File Offset: 0x0002CD04
		// (set) Token: 0x06000E0C RID: 3596 RVA: 0x0002EB21 File Offset: 0x0002CD21
		[XmlAttribute("NgayCapphat")]
		[Bindable(true)]
		public DateTime NgayCapphat
		{
			get
			{
				return base.GetColumnValue<DateTime>(HoadonCapphat.Columns.NgayCapphat);
			}
			set
			{
				base.SetColumnValue(HoadonCapphat.Columns.NgayCapphat, value);
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x0002EB38 File Offset: 0x0002CD38
		// (set) Token: 0x06000E0E RID: 3598 RVA: 0x0002EB55 File Offset: 0x0002CD55
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public short TrangThai
		{
			get
			{
				return base.GetColumnValue<short>(HoadonCapphat.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(HoadonCapphat.Columns.TrangThai, value);
			}
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0002EB6C File Offset: 0x0002CD6C
		public static void Insert(long varIdHoadonMau, string varMaNhanvien, string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerieDau, string varSerieCuoi, string varSerieHientai, DateTime varNgayCapphat, short varTrangThai)
		{
			HoadonCapphat hoadonCapphat = new HoadonCapphat();
			hoadonCapphat.IdHoadonMau = varIdHoadonMau;
			hoadonCapphat.MaNhanvien = varMaNhanvien;
			hoadonCapphat.MauHoadon = varMauHoadon;
			hoadonCapphat.KiHieu = varKiHieu;
			hoadonCapphat.MaQuyen = varMaQuyen;
			hoadonCapphat.SerieDau = varSerieDau;
			hoadonCapphat.SerieCuoi = varSerieCuoi;
			hoadonCapphat.SerieHientai = varSerieHientai;
			hoadonCapphat.NgayCapphat = varNgayCapphat;
			hoadonCapphat.TrangThai = varTrangThai;
			if (HttpContext.Current != null)
			{
				hoadonCapphat.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				hoadonCapphat.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x0002EC18 File Offset: 0x0002CE18
		public static void Update(int varIdCapphat, long varIdHoadonMau, string varMaNhanvien, string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerieDau, string varSerieCuoi, string varSerieHientai, DateTime varNgayCapphat, short varTrangThai)
		{
			HoadonCapphat hoadonCapphat = new HoadonCapphat();
			hoadonCapphat.IdCapphat = varIdCapphat;
			hoadonCapphat.IdHoadonMau = varIdHoadonMau;
			hoadonCapphat.MaNhanvien = varMaNhanvien;
			hoadonCapphat.MauHoadon = varMauHoadon;
			hoadonCapphat.KiHieu = varKiHieu;
			hoadonCapphat.MaQuyen = varMaQuyen;
			hoadonCapphat.SerieDau = varSerieDau;
			hoadonCapphat.SerieCuoi = varSerieCuoi;
			hoadonCapphat.SerieHientai = varSerieHientai;
			hoadonCapphat.NgayCapphat = varNgayCapphat;
			hoadonCapphat.TrangThai = varTrangThai;
			hoadonCapphat.IsNew = false;
			if (HttpContext.Current != null)
			{
				hoadonCapphat.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				hoadonCapphat.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x0002ECD4 File Offset: 0x0002CED4
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[0];
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0002ECF8 File Offset: 0x0002CEF8
		public static TableSchema.TableColumn IdHoadonMauColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[1];
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0002ED1C File Offset: 0x0002CF1C
		public static TableSchema.TableColumn MaNhanvienColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[2];
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x0002ED40 File Offset: 0x0002CF40
		public static TableSchema.TableColumn MauHoadonColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[3];
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x0002ED64 File Offset: 0x0002CF64
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[4];
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x0002ED88 File Offset: 0x0002CF88
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[5];
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x0002EDAC File Offset: 0x0002CFAC
		public static TableSchema.TableColumn SerieDauColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[6];
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x0002EDD0 File Offset: 0x0002CFD0
		public static TableSchema.TableColumn SerieCuoiColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[7];
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x0002EDF4 File Offset: 0x0002CFF4
		public static TableSchema.TableColumn SerieHientaiColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[8];
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x0002EE18 File Offset: 0x0002D018
		public static TableSchema.TableColumn NgayCapphatColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[9];
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x0002EE3C File Offset: 0x0002D03C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[10];
			}
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0002EE60 File Offset: 0x0002D060
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0002EE78 File Offset: 0x0002D078
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0002EE90 File Offset: 0x0002D090
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0002EE98 File Offset: 0x0002D098
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0002EEA1 File Offset: 0x0002D0A1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0002EEAA File Offset: 0x0002D0AA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0002EEB4 File Offset: 0x0002D0B4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0002EECC File Offset: 0x0002D0CC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0002EEE4 File Offset: 0x0002D0E4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0002EEFC File Offset: 0x0002D0FC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x0002EF14 File Offset: 0x0002D114
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0002EF2C File Offset: 0x0002D12C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0002EF43 File Offset: 0x0002D143
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0002EF4B File Offset: 0x0002D14B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0002EF53 File Offset: 0x0002D153
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0002EF5C File Offset: 0x0002D15C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0002EF74 File Offset: 0x0002D174
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0002EF8C File Offset: 0x0002D18C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0002EFA4 File Offset: 0x0002D1A4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0002EFBB File Offset: 0x0002D1BB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x0002EFC8 File Offset: 0x0002D1C8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x0002EFE0 File Offset: 0x0002D1E0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0002EFF8 File Offset: 0x0002D1F8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0002F010 File Offset: 0x0002D210
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0002F028 File Offset: 0x0002D228
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x0002F040 File Offset: 0x0002D240
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x0002F04C File Offset: 0x0002D24C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x0002F063 File Offset: 0x0002D263
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x0002F06C File Offset: 0x0002D26C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0002F078 File Offset: 0x0002D278
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0002F08F File Offset: 0x0002D28F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x0002F097 File Offset: 0x0002D297
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x0002F09F File Offset: 0x0002D29F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x0002F0A8 File Offset: 0x0002D2A8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0002F0BF File Offset: 0x0002D2BF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x0002F0C8 File Offset: 0x0002D2C8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x0002F0DF File Offset: 0x0002D2DF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x0002F0E8 File Offset: 0x0002D2E8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x0002F100 File Offset: 0x0002D300
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x0002F118 File Offset: 0x0002D318
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000090 RID: 144
		public struct Columns
		{
			// Token: 0x040002CA RID: 714
			public static string IdCapphat = "id_capphat";

			// Token: 0x040002CB RID: 715
			public static string IdHoadonMau = "id_hoadon_mau";

			// Token: 0x040002CC RID: 716
			public static string MaNhanvien = "ma_nhanvien";

			// Token: 0x040002CD RID: 717
			public static string MauHoadon = "mau_hoadon";

			// Token: 0x040002CE RID: 718
			public static string KiHieu = "ki_hieu";

			// Token: 0x040002CF RID: 719
			public static string MaQuyen = "ma_quyen";

			// Token: 0x040002D0 RID: 720
			public static string SerieDau = "serie_dau";

			// Token: 0x040002D1 RID: 721
			public static string SerieCuoi = "serie_cuoi";

			// Token: 0x040002D2 RID: 722
			public static string SerieHientai = "serie_hientai";

			// Token: 0x040002D3 RID: 723
			public static string NgayCapphat = "ngay_capphat";

			// Token: 0x040002D4 RID: 724
			public static string TrangThai = "trang_thai";
		}
	}
}
