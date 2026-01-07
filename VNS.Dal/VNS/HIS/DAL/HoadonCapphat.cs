using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000077 RID: 119
	[Serializable]
	public class HoadonCapphat : ActiveRecord<HoadonCapphat>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000B5C RID: 2908 RVA: 0x00026114 File Offset: 0x00024314
		public HoadonCapphat()
		{
			HoadonCapphat.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00026133 File Offset: 0x00024333
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00026140 File Offset: 0x00024340
		public HoadonCapphat(bool useDatabaseDefaults)
		{
			HoadonCapphat.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00026172 File Offset: 0x00024372
		public HoadonCapphat(object keyID)
		{
			HoadonCapphat.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00026192 File Offset: 0x00024392
		public HoadonCapphat(string columnName, object columnValue)
		{
			HoadonCapphat.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x000261B3 File Offset: 0x000243B3
		protected static void SetSQLProps()
		{
			HoadonCapphat.GetTableSchema();
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x000261BC File Offset: 0x000243BC
		public static Query CreateQuery()
		{
			return new Query(HoadonCapphat.Schema);
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x000261D8 File Offset: 0x000243D8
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

		// Token: 0x06000B64 RID: 2916 RVA: 0x00026204 File Offset: 0x00024404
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

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x000267B4 File Offset: 0x000249B4
		// (set) Token: 0x06000B66 RID: 2918 RVA: 0x000267D1 File Offset: 0x000249D1
		[Bindable(true)]
		[XmlAttribute("IdCapphat")]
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

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x000267E8 File Offset: 0x000249E8
		// (set) Token: 0x06000B68 RID: 2920 RVA: 0x00026805 File Offset: 0x00024A05
		[XmlAttribute("IdHoadonMau")]
		[Bindable(true)]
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

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x0002681C File Offset: 0x00024A1C
		// (set) Token: 0x06000B6A RID: 2922 RVA: 0x00026839 File Offset: 0x00024A39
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

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0002684C File Offset: 0x00024A4C
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x00026869 File Offset: 0x00024A69
		[Bindable(true)]
		[XmlAttribute("MauHoadon")]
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

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0002687C File Offset: 0x00024A7C
		// (set) Token: 0x06000B6E RID: 2926 RVA: 0x00026899 File Offset: 0x00024A99
		[Bindable(true)]
		[XmlAttribute("KiHieu")]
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

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x000268AC File Offset: 0x00024AAC
		// (set) Token: 0x06000B70 RID: 2928 RVA: 0x000268C9 File Offset: 0x00024AC9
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

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x000268DC File Offset: 0x00024ADC
		// (set) Token: 0x06000B72 RID: 2930 RVA: 0x000268F9 File Offset: 0x00024AF9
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

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0002690C File Offset: 0x00024B0C
		// (set) Token: 0x06000B74 RID: 2932 RVA: 0x00026929 File Offset: 0x00024B29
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

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0002693C File Offset: 0x00024B3C
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x00026959 File Offset: 0x00024B59
		[XmlAttribute("SerieHientai")]
		[Bindable(true)]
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

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0002696C File Offset: 0x00024B6C
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x00026989 File Offset: 0x00024B89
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

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x000269A0 File Offset: 0x00024BA0
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x000269BD File Offset: 0x00024BBD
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

		// Token: 0x06000B7B RID: 2939 RVA: 0x000269D4 File Offset: 0x00024BD4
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

		// Token: 0x06000B7C RID: 2940 RVA: 0x00026A80 File Offset: 0x00024C80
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

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x00026B3C File Offset: 0x00024D3C
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[0];
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x00026B60 File Offset: 0x00024D60
		public static TableSchema.TableColumn IdHoadonMauColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[1];
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00026B84 File Offset: 0x00024D84
		public static TableSchema.TableColumn MaNhanvienColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[2];
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x00026BA8 File Offset: 0x00024DA8
		public static TableSchema.TableColumn MauHoadonColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[3];
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x00026BCC File Offset: 0x00024DCC
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[4];
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x00026BF0 File Offset: 0x00024DF0
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[5];
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x00026C14 File Offset: 0x00024E14
		public static TableSchema.TableColumn SerieDauColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[6];
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00026C38 File Offset: 0x00024E38
		public static TableSchema.TableColumn SerieCuoiColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[7];
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00026C5C File Offset: 0x00024E5C
		public static TableSchema.TableColumn SerieHientaiColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[8];
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00026C80 File Offset: 0x00024E80
		public static TableSchema.TableColumn NgayCapphatColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[9];
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00026CA4 File Offset: 0x00024EA4
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return HoadonCapphat.Schema.Columns[10];
			}
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x00026CC8 File Offset: 0x00024EC8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00026CE0 File Offset: 0x00024EE0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x00026CF8 File Offset: 0x00024EF8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x00026D00 File Offset: 0x00024F00
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00026D09 File Offset: 0x00024F09
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x00026D12 File Offset: 0x00024F12
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x00026D1C File Offset: 0x00024F1C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x00026D34 File Offset: 0x00024F34
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00026D4C File Offset: 0x00024F4C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00026D64 File Offset: 0x00024F64
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00026D7C File Offset: 0x00024F7C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00026D94 File Offset: 0x00024F94
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00026DAB File Offset: 0x00024FAB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00026DB3 File Offset: 0x00024FB3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00026DBB File Offset: 0x00024FBB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00026DC4 File Offset: 0x00024FC4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00026DDC File Offset: 0x00024FDC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00026DF4 File Offset: 0x00024FF4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00026E0C File Offset: 0x0002500C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x00026E23 File Offset: 0x00025023
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x00026E30 File Offset: 0x00025030
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00026E48 File Offset: 0x00025048
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00026E60 File Offset: 0x00025060
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00026E78 File Offset: 0x00025078
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00026E90 File Offset: 0x00025090
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00026EA8 File Offset: 0x000250A8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00026EB4 File Offset: 0x000250B4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00026ECB File Offset: 0x000250CB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00026ED4 File Offset: 0x000250D4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00026EE0 File Offset: 0x000250E0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00026EF7 File Offset: 0x000250F7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00026EFF File Offset: 0x000250FF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00026F07 File Offset: 0x00025107
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00026F10 File Offset: 0x00025110
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00026F27 File Offset: 0x00025127
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x00026F30 File Offset: 0x00025130
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00026F47 File Offset: 0x00025147
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00026F50 File Offset: 0x00025150
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00026F68 File Offset: 0x00025168
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00026F80 File Offset: 0x00025180
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000078 RID: 120
		public struct Columns
		{
			// Token: 0x0400023A RID: 570
			public static string IdCapphat = "id_capphat";

			// Token: 0x0400023B RID: 571
			public static string IdHoadonMau = "id_hoadon_mau";

			// Token: 0x0400023C RID: 572
			public static string MaNhanvien = "ma_nhanvien";

			// Token: 0x0400023D RID: 573
			public static string MauHoadon = "mau_hoadon";

			// Token: 0x0400023E RID: 574
			public static string KiHieu = "ki_hieu";

			// Token: 0x0400023F RID: 575
			public static string MaQuyen = "ma_quyen";

			// Token: 0x04000240 RID: 576
			public static string SerieDau = "serie_dau";

			// Token: 0x04000241 RID: 577
			public static string SerieCuoi = "serie_cuoi";

			// Token: 0x04000242 RID: 578
			public static string SerieHientai = "serie_hientai";

			// Token: 0x04000243 RID: 579
			public static string NgayCapphat = "ngay_capphat";

			// Token: 0x04000244 RID: 580
			public static string TrangThai = "trang_thai";
		}
	}
}
