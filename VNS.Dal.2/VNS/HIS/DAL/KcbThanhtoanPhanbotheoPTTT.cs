using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200011B RID: 283
	[Serializable]
	public class KcbThanhtoanPhanbotheoPTTT : ActiveRecord<KcbThanhtoanPhanbotheoPTTT>, IActiveRecord, IRecordBase
	{
		// Token: 0x060026A3 RID: 9891 RVA: 0x000947F0 File Offset: 0x000929F0
		public KcbThanhtoanPhanbotheoPTTT()
		{
			KcbThanhtoanPhanbotheoPTTT.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x0009480F File Offset: 0x00092A0F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x0009481C File Offset: 0x00092A1C
		public KcbThanhtoanPhanbotheoPTTT(bool useDatabaseDefaults)
		{
			KcbThanhtoanPhanbotheoPTTT.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x0009484E File Offset: 0x00092A4E
		public KcbThanhtoanPhanbotheoPTTT(object keyID)
		{
			KcbThanhtoanPhanbotheoPTTT.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x0009486E File Offset: 0x00092A6E
		public KcbThanhtoanPhanbotheoPTTT(string columnName, object columnValue)
		{
			KcbThanhtoanPhanbotheoPTTT.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x0009488F File Offset: 0x00092A8F
		protected static void SetSQLProps()
		{
			KcbThanhtoanPhanbotheoPTTT.GetTableSchema();
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x00094898 File Offset: 0x00092A98
		public static Query CreateQuery()
		{
			return new Query(KcbThanhtoanPhanbotheoPTTT.Schema);
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x060026AA RID: 9898 RVA: 0x000948B4 File Offset: 0x00092AB4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbThanhtoanPhanbotheoPTTT>.BaseSchema == null)
				{
					KcbThanhtoanPhanbotheoPTTT.SetSQLProps();
				}
				return RecordBase<KcbThanhtoanPhanbotheoPTTT>.BaseSchema;
			}
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x000948E0 File Offset: 0x00092AE0
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbThanhtoanPhanbotheoPTTT>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_thanhtoan_phanbotheoPTTT", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_thanhtoan";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_pttt";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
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
				tableColumn4.ColumnName = "ma_luotkham";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 10;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "noi_tru";
				tableColumn5.DataType = DbType.Byte;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "tong_tien";
				tableColumn6.DataType = DbType.Decimal;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "so_tien";
				tableColumn7.DataType = DbType.Decimal;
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
				tableColumn8.ColumnName = "nguoi_tao";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 30;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ngay_tao";
				tableColumn9.DataType = DbType.DateTime;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "nguoi_sua";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 30;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ngay_sua";
				tableColumn11.DataType = DbType.DateTime;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				RecordBase<KcbThanhtoanPhanbotheoPTTT>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_thanhtoan_phanbotheoPTTT", table);
			}
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x060026AC RID: 9900 RVA: 0x00094E88 File Offset: 0x00093088
		// (set) Token: 0x060026AD RID: 9901 RVA: 0x00094EA5 File Offset: 0x000930A5
		[XmlAttribute("IdThanhtoan")]
		[Bindable(true)]
		public long IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long>(KcbThanhtoanPhanbotheoPTTT.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x060026AE RID: 9902 RVA: 0x00094EBC File Offset: 0x000930BC
		// (set) Token: 0x060026AF RID: 9903 RVA: 0x00094ED9 File Offset: 0x000930D9
		[XmlAttribute("MaPttt")]
		[Bindable(true)]
		public string MaPttt
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanPhanbotheoPTTT.Columns.MaPttt);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.MaPttt, value);
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x060026B0 RID: 9904 RVA: 0x00094EEC File Offset: 0x000930EC
		// (set) Token: 0x060026B1 RID: 9905 RVA: 0x00094F09 File Offset: 0x00093109
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbThanhtoanPhanbotheoPTTT.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x060026B2 RID: 9906 RVA: 0x00094F20 File Offset: 0x00093120
		// (set) Token: 0x060026B3 RID: 9907 RVA: 0x00094F3D File Offset: 0x0009313D
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanPhanbotheoPTTT.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x060026B4 RID: 9908 RVA: 0x00094F50 File Offset: 0x00093150
		// (set) Token: 0x060026B5 RID: 9909 RVA: 0x00094F6D File Offset: 0x0009316D
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
		public byte NoiTru
		{
			get
			{
				return base.GetColumnValue<byte>(KcbThanhtoanPhanbotheoPTTT.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.NoiTru, value);
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x060026B6 RID: 9910 RVA: 0x00094F84 File Offset: 0x00093184
		// (set) Token: 0x060026B7 RID: 9911 RVA: 0x00094FA1 File Offset: 0x000931A1
		[XmlAttribute("TongTien")]
		[Bindable(true)]
		public decimal TongTien
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoanPhanbotheoPTTT.Columns.TongTien);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.TongTien, value);
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x060026B8 RID: 9912 RVA: 0x00094FB8 File Offset: 0x000931B8
		// (set) Token: 0x060026B9 RID: 9913 RVA: 0x00094FD5 File Offset: 0x000931D5
		[XmlAttribute("SoTien")]
		[Bindable(true)]
		public decimal SoTien
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoanPhanbotheoPTTT.Columns.SoTien);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.SoTien, value);
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x00094FEC File Offset: 0x000931EC
		// (set) Token: 0x060026BB RID: 9915 RVA: 0x00095009 File Offset: 0x00093209
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanPhanbotheoPTTT.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x060026BC RID: 9916 RVA: 0x0009501C File Offset: 0x0009321C
		// (set) Token: 0x060026BD RID: 9917 RVA: 0x00095039 File Offset: 0x00093239
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbThanhtoanPhanbotheoPTTT.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x060026BE RID: 9918 RVA: 0x00095050 File Offset: 0x00093250
		// (set) Token: 0x060026BF RID: 9919 RVA: 0x0009506D File Offset: 0x0009326D
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanPhanbotheoPTTT.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x060026C0 RID: 9920 RVA: 0x00095080 File Offset: 0x00093280
		// (set) Token: 0x060026C1 RID: 9921 RVA: 0x0009509D File Offset: 0x0009329D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbThanhtoanPhanbotheoPTTT.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.NgaySua, value);
			}
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x000950B4 File Offset: 0x000932B4
		public static void Insert(long varIdThanhtoan, string varMaPttt, long varIdBenhnhan, string varMaLuotkham, byte varNoiTru, decimal varTongTien, decimal varSoTien, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbThanhtoanPhanbotheoPTTT kcbThanhtoanPhanbotheoPTTT = new KcbThanhtoanPhanbotheoPTTT();
			kcbThanhtoanPhanbotheoPTTT.IdThanhtoan = varIdThanhtoan;
			kcbThanhtoanPhanbotheoPTTT.MaPttt = varMaPttt;
			kcbThanhtoanPhanbotheoPTTT.IdBenhnhan = varIdBenhnhan;
			kcbThanhtoanPhanbotheoPTTT.MaLuotkham = varMaLuotkham;
			kcbThanhtoanPhanbotheoPTTT.NoiTru = varNoiTru;
			kcbThanhtoanPhanbotheoPTTT.TongTien = varTongTien;
			kcbThanhtoanPhanbotheoPTTT.SoTien = varSoTien;
			kcbThanhtoanPhanbotheoPTTT.NguoiTao = varNguoiTao;
			kcbThanhtoanPhanbotheoPTTT.NgayTao = varNgayTao;
			kcbThanhtoanPhanbotheoPTTT.NguoiSua = varNguoiSua;
			kcbThanhtoanPhanbotheoPTTT.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				kcbThanhtoanPhanbotheoPTTT.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbThanhtoanPhanbotheoPTTT.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x00095168 File Offset: 0x00093368
		public static void Update(long varIdThanhtoan, string varMaPttt, long varIdBenhnhan, string varMaLuotkham, byte varNoiTru, decimal varTongTien, decimal varSoTien, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbThanhtoanPhanbotheoPTTT kcbThanhtoanPhanbotheoPTTT = new KcbThanhtoanPhanbotheoPTTT();
			kcbThanhtoanPhanbotheoPTTT.IdThanhtoan = varIdThanhtoan;
			kcbThanhtoanPhanbotheoPTTT.MaPttt = varMaPttt;
			kcbThanhtoanPhanbotheoPTTT.IdBenhnhan = varIdBenhnhan;
			kcbThanhtoanPhanbotheoPTTT.MaLuotkham = varMaLuotkham;
			kcbThanhtoanPhanbotheoPTTT.NoiTru = varNoiTru;
			kcbThanhtoanPhanbotheoPTTT.TongTien = varTongTien;
			kcbThanhtoanPhanbotheoPTTT.SoTien = varSoTien;
			kcbThanhtoanPhanbotheoPTTT.NguoiTao = varNguoiTao;
			kcbThanhtoanPhanbotheoPTTT.NgayTao = varNgayTao;
			kcbThanhtoanPhanbotheoPTTT.NguoiSua = varNguoiSua;
			kcbThanhtoanPhanbotheoPTTT.NgaySua = varNgaySua;
			kcbThanhtoanPhanbotheoPTTT.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbThanhtoanPhanbotheoPTTT.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbThanhtoanPhanbotheoPTTT.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x060026C4 RID: 9924 RVA: 0x00095224 File Offset: 0x00093424
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[0];
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x00095248 File Offset: 0x00093448
		public static TableSchema.TableColumn MaPtttColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[1];
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x060026C6 RID: 9926 RVA: 0x0009526C File Offset: 0x0009346C
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[2];
			}
		}

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x060026C7 RID: 9927 RVA: 0x00095290 File Offset: 0x00093490
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[3];
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x060026C8 RID: 9928 RVA: 0x000952B4 File Offset: 0x000934B4
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[4];
			}
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x060026C9 RID: 9929 RVA: 0x000952D8 File Offset: 0x000934D8
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[5];
			}
		}

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x060026CA RID: 9930 RVA: 0x000952FC File Offset: 0x000934FC
		public static TableSchema.TableColumn SoTienColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[6];
			}
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x060026CB RID: 9931 RVA: 0x00095320 File Offset: 0x00093520
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[7];
			}
		}

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x060026CC RID: 9932 RVA: 0x00095344 File Offset: 0x00093544
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[8];
			}
		}

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x060026CD RID: 9933 RVA: 0x00095368 File Offset: 0x00093568
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[9];
			}
		}

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x060026CE RID: 9934 RVA: 0x0009538C File Offset: 0x0009358C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[10];
			}
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x000953B0 File Offset: 0x000935B0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060026D0 RID: 9936 RVA: 0x000953C8 File Offset: 0x000935C8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x000953E0 File Offset: 0x000935E0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x000953E8 File Offset: 0x000935E8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x000953F1 File Offset: 0x000935F1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x000953FA File Offset: 0x000935FA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x00095404 File Offset: 0x00093604
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060026D6 RID: 9942 RVA: 0x0009541C File Offset: 0x0009361C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x00095434 File Offset: 0x00093634
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x0009544C File Offset: 0x0009364C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x00095464 File Offset: 0x00093664
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x0009547C File Offset: 0x0009367C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x00095493 File Offset: 0x00093693
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x0009549B File Offset: 0x0009369B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x000954A3 File Offset: 0x000936A3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x000954AC File Offset: 0x000936AC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x000954C4 File Offset: 0x000936C4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x000954DC File Offset: 0x000936DC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x000954F4 File Offset: 0x000936F4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x0009550B File Offset: 0x0009370B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060026E3 RID: 9955 RVA: 0x00095518 File Offset: 0x00093718
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x00095530 File Offset: 0x00093730
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x00095548 File Offset: 0x00093748
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x00095560 File Offset: 0x00093760
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x00095578 File Offset: 0x00093778
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x00095590 File Offset: 0x00093790
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x0009559C File Offset: 0x0009379C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060026EA RID: 9962 RVA: 0x000955B3 File Offset: 0x000937B3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x000955BC File Offset: 0x000937BC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x000955C8 File Offset: 0x000937C8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x000955DF File Offset: 0x000937DF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x000955E7 File Offset: 0x000937E7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x000955EF File Offset: 0x000937EF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x000955F8 File Offset: 0x000937F8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x0009560F File Offset: 0x0009380F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x00095618 File Offset: 0x00093818
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x0009562F File Offset: 0x0009382F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x00095638 File Offset: 0x00093838
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x00095650 File Offset: 0x00093850
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x00095668 File Offset: 0x00093868
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200011C RID: 284
		public struct Columns
		{
			// Token: 0x0400086A RID: 2154
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x0400086B RID: 2155
			public static string MaPttt = "ma_pttt";

			// Token: 0x0400086C RID: 2156
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400086D RID: 2157
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400086E RID: 2158
			public static string NoiTru = "noi_tru";

			// Token: 0x0400086F RID: 2159
			public static string TongTien = "tong_tien";

			// Token: 0x04000870 RID: 2160
			public static string SoTien = "so_tien";

			// Token: 0x04000871 RID: 2161
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000872 RID: 2162
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000873 RID: 2163
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000874 RID: 2164
			public static string NgaySua = "ngay_sua";
		}
	}
}
