using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E7 RID: 231
	[Serializable]
	public class KcbLichsuDoituongKcb : ActiveRecord<KcbLichsuDoituongKcb>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001F29 RID: 7977 RVA: 0x0007793C File Offset: 0x00075B3C
		public KcbLichsuDoituongKcb()
		{
			KcbLichsuDoituongKcb.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x0007795B File Offset: 0x00075B5B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x00077968 File Offset: 0x00075B68
		public KcbLichsuDoituongKcb(bool useDatabaseDefaults)
		{
			KcbLichsuDoituongKcb.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x0007799A File Offset: 0x00075B9A
		public KcbLichsuDoituongKcb(object keyID)
		{
			KcbLichsuDoituongKcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x000779BA File Offset: 0x00075BBA
		public KcbLichsuDoituongKcb(string columnName, object columnValue)
		{
			KcbLichsuDoituongKcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x000779DB File Offset: 0x00075BDB
		protected static void SetSQLProps()
		{
			KcbLichsuDoituongKcb.GetTableSchema();
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x000779E4 File Offset: 0x00075BE4
		public static Query CreateQuery()
		{
			return new Query(KcbLichsuDoituongKcb.Schema);
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06001F30 RID: 7984 RVA: 0x00077A00 File Offset: 0x00075C00
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbLichsuDoituongKcb>.BaseSchema == null)
				{
					KcbLichsuDoituongKcb.SetSQLProps();
				}
				return RecordBase<KcbLichsuDoituongKcb>.BaseSchema;
			}
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x00077A2C File Offset: 0x00075C2C
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbLichsuDoituongKcb>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_lichsu_doituong_kcb", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_lichsu_doituong_Kcb";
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
				tableColumn2.ColumnName = "id_benhnhan";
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
				tableColumn3.ColumnName = "ma_luotkham";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ngay_hieuluc";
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
				tableColumn5.ColumnName = "ngay_hethieuluc";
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
				tableColumn6.ColumnName = "id_doituong_kcb";
				tableColumn6.DataType = DbType.Int16;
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
				tableColumn7.ColumnName = "ma_doituong_kcb";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 10;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "id_loaidoituong_kcb";
				tableColumn8.DataType = DbType.Byte;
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
				tableColumn9.ColumnName = "mathe_bhyt";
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
				tableColumn10.ColumnName = "ptram_bhyt";
				tableColumn10.DataType = DbType.Decimal;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ptram_bhyt_goc";
				tableColumn11.DataType = DbType.Decimal;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ngaybatdau_bhyt";
				tableColumn12.DataType = DbType.DateTime;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngayketthuc_bhyt";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "noicap_bhyt";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 100;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ma_noicap_bhyt";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 20;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ma_doituong_bhyt";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 20;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ma_quyenloi";
				tableColumn17.DataType = DbType.Int32;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "noi_dongtruso_kcbbd";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 5;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ma_kcbbd";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 5;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "trangthai_noitru";
				tableColumn20.DataType = DbType.Byte;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "dung_tuyen";
				tableColumn21.DataType = DbType.Byte;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "CMT";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 30;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "id_ravien";
				tableColumn23.DataType = DbType.Int64;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "id_buong";
				tableColumn24.DataType = DbType.Int16;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "id_giuong";
				tableColumn25.DataType = DbType.Int16;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "id_khoanoitru";
				tableColumn26.DataType = DbType.Int16;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "giay_bhyt";
				tableColumn27.DataType = DbType.Byte;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "madtuong_sinhsong";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 10;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "diachi_bhyt";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 255;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "trangthai_capcuu";
				tableColumn30.DataType = DbType.Byte;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "nguoi_tao";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 30;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "ngay_tao";
				tableColumn32.DataType = DbType.DateTime;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "nguoi_sua";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 30;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ngay_sua";
				tableColumn34.DataType = DbType.DateTime;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				RecordBase<KcbLichsuDoituongKcb>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_lichsu_doituong_kcb", table);
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06001F32 RID: 7986 RVA: 0x00078B14 File Offset: 0x00076D14
		// (set) Token: 0x06001F33 RID: 7987 RVA: 0x00078B31 File Offset: 0x00076D31
		[XmlAttribute("IdLichsuDoituongKcb")]
		[Bindable(true)]
		public long IdLichsuDoituongKcb
		{
			get
			{
				return base.GetColumnValue<long>(KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb, value);
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06001F34 RID: 7988 RVA: 0x00078B48 File Offset: 0x00076D48
		// (set) Token: 0x06001F35 RID: 7989 RVA: 0x00078B65 File Offset: 0x00076D65
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbLichsuDoituongKcb.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06001F36 RID: 7990 RVA: 0x00078B7C File Offset: 0x00076D7C
		// (set) Token: 0x06001F37 RID: 7991 RVA: 0x00078B99 File Offset: 0x00076D99
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06001F38 RID: 7992 RVA: 0x00078BAC File Offset: 0x00076DAC
		// (set) Token: 0x06001F39 RID: 7993 RVA: 0x00078BC9 File Offset: 0x00076DC9
		[Bindable(true)]
		[XmlAttribute("NgayHieuluc")]
		public DateTime NgayHieuluc
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbLichsuDoituongKcb.Columns.NgayHieuluc);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgayHieuluc, value);
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06001F3A RID: 7994 RVA: 0x00078BE0 File Offset: 0x00076DE0
		// (set) Token: 0x06001F3B RID: 7995 RVA: 0x00078BFD File Offset: 0x00076DFD
		[XmlAttribute("NgayHethieuluc")]
		[Bindable(true)]
		public DateTime? NgayHethieuluc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichsuDoituongKcb.Columns.NgayHethieuluc);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgayHethieuluc, value);
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06001F3C RID: 7996 RVA: 0x00078C14 File Offset: 0x00076E14
		// (set) Token: 0x06001F3D RID: 7997 RVA: 0x00078C31 File Offset: 0x00076E31
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short? IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLichsuDoituongKcb.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x00078C48 File Offset: 0x00076E48
		// (set) Token: 0x06001F3F RID: 7999 RVA: 0x00078C65 File Offset: 0x00076E65
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06001F40 RID: 8000 RVA: 0x00078C78 File Offset: 0x00076E78
		// (set) Token: 0x06001F41 RID: 8001 RVA: 0x00078C95 File Offset: 0x00076E95
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
		public byte? IdLoaidoituongKcb
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLichsuDoituongKcb.Columns.IdLoaidoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdLoaidoituongKcb, value);
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06001F42 RID: 8002 RVA: 0x00078CAC File Offset: 0x00076EAC
		// (set) Token: 0x06001F43 RID: 8003 RVA: 0x00078CC9 File Offset: 0x00076EC9
		[XmlAttribute("MatheBhyt")]
		[Bindable(true)]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06001F44 RID: 8004 RVA: 0x00078CDC File Offset: 0x00076EDC
		// (set) Token: 0x06001F45 RID: 8005 RVA: 0x00078CF9 File Offset: 0x00076EF9
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
		public decimal? PtramBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbLichsuDoituongKcb.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06001F46 RID: 8006 RVA: 0x00078D10 File Offset: 0x00076F10
		// (set) Token: 0x06001F47 RID: 8007 RVA: 0x00078D2D File Offset: 0x00076F2D
		[XmlAttribute("PtramBhytGoc")]
		[Bindable(true)]
		public decimal? PtramBhytGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbLichsuDoituongKcb.Columns.PtramBhytGoc);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.PtramBhytGoc, value);
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06001F48 RID: 8008 RVA: 0x00078D44 File Offset: 0x00076F44
		// (set) Token: 0x06001F49 RID: 8009 RVA: 0x00078D61 File Offset: 0x00076F61
		[XmlAttribute("NgaybatdauBhyt")]
		[Bindable(true)]
		public DateTime? NgaybatdauBhyt
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichsuDoituongKcb.Columns.NgaybatdauBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgaybatdauBhyt, value);
			}
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x06001F4A RID: 8010 RVA: 0x00078D78 File Offset: 0x00076F78
		// (set) Token: 0x06001F4B RID: 8011 RVA: 0x00078D95 File Offset: 0x00076F95
		[Bindable(true)]
		[XmlAttribute("NgayketthucBhyt")]
		public DateTime? NgayketthucBhyt
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichsuDoituongKcb.Columns.NgayketthucBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgayketthucBhyt, value);
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06001F4C RID: 8012 RVA: 0x00078DAC File Offset: 0x00076FAC
		// (set) Token: 0x06001F4D RID: 8013 RVA: 0x00078DC9 File Offset: 0x00076FC9
		[XmlAttribute("NoicapBhyt")]
		[Bindable(true)]
		public string NoicapBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.NoicapBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NoicapBhyt, value);
			}
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06001F4E RID: 8014 RVA: 0x00078DDC File Offset: 0x00076FDC
		// (set) Token: 0x06001F4F RID: 8015 RVA: 0x00078DF9 File Offset: 0x00076FF9
		[Bindable(true)]
		[XmlAttribute("MaNoicapBhyt")]
		public string MaNoicapBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MaNoicapBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaNoicapBhyt, value);
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06001F50 RID: 8016 RVA: 0x00078E0C File Offset: 0x0007700C
		// (set) Token: 0x06001F51 RID: 8017 RVA: 0x00078E29 File Offset: 0x00077029
		[XmlAttribute("MaDoituongBhyt")]
		[Bindable(true)]
		public string MaDoituongBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MaDoituongBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaDoituongBhyt, value);
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x00078E3C File Offset: 0x0007703C
		// (set) Token: 0x06001F53 RID: 8019 RVA: 0x00078E59 File Offset: 0x00077059
		[XmlAttribute("MaQuyenloi")]
		[Bindable(true)]
		public int? MaQuyenloi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbLichsuDoituongKcb.Columns.MaQuyenloi);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaQuyenloi, value);
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06001F54 RID: 8020 RVA: 0x00078E70 File Offset: 0x00077070
		// (set) Token: 0x06001F55 RID: 8021 RVA: 0x00078E8D File Offset: 0x0007708D
		[XmlAttribute("NoiDongtrusoKcbbd")]
		[Bindable(true)]
		public string NoiDongtrusoKcbbd
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.NoiDongtrusoKcbbd);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NoiDongtrusoKcbbd, value);
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06001F56 RID: 8022 RVA: 0x00078EA0 File Offset: 0x000770A0
		// (set) Token: 0x06001F57 RID: 8023 RVA: 0x00078EBD File Offset: 0x000770BD
		[Bindable(true)]
		[XmlAttribute("MaKcbbd")]
		public string MaKcbbd
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MaKcbbd);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MaKcbbd, value);
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x00078ED0 File Offset: 0x000770D0
		// (set) Token: 0x06001F59 RID: 8025 RVA: 0x00078EED File Offset: 0x000770ED
		[Bindable(true)]
		[XmlAttribute("TrangthaiNoitru")]
		public byte? TrangthaiNoitru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLichsuDoituongKcb.Columns.TrangthaiNoitru);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.TrangthaiNoitru, value);
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06001F5A RID: 8026 RVA: 0x00078F04 File Offset: 0x00077104
		// (set) Token: 0x06001F5B RID: 8027 RVA: 0x00078F21 File Offset: 0x00077121
		[XmlAttribute("DungTuyen")]
		[Bindable(true)]
		public byte? DungTuyen
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLichsuDoituongKcb.Columns.DungTuyen);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.DungTuyen, value);
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06001F5C RID: 8028 RVA: 0x00078F38 File Offset: 0x00077138
		// (set) Token: 0x06001F5D RID: 8029 RVA: 0x00078F55 File Offset: 0x00077155
		[Bindable(true)]
		[XmlAttribute("Cmt")]
		public string Cmt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.Cmt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.Cmt, value);
			}
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06001F5E RID: 8030 RVA: 0x00078F68 File Offset: 0x00077168
		// (set) Token: 0x06001F5F RID: 8031 RVA: 0x00078F85 File Offset: 0x00077185
		[XmlAttribute("IdRavien")]
		[Bindable(true)]
		public long? IdRavien
		{
			get
			{
				return base.GetColumnValue<long?>(KcbLichsuDoituongKcb.Columns.IdRavien);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdRavien, value);
			}
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06001F60 RID: 8032 RVA: 0x00078F9C File Offset: 0x0007719C
		// (set) Token: 0x06001F61 RID: 8033 RVA: 0x00078FB9 File Offset: 0x000771B9
		[Bindable(true)]
		[XmlAttribute("IdBuong")]
		public short? IdBuong
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLichsuDoituongKcb.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdBuong, value);
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06001F62 RID: 8034 RVA: 0x00078FD0 File Offset: 0x000771D0
		// (set) Token: 0x06001F63 RID: 8035 RVA: 0x00078FED File Offset: 0x000771ED
		[XmlAttribute("IdGiuong")]
		[Bindable(true)]
		public short? IdGiuong
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLichsuDoituongKcb.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdGiuong, value);
			}
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06001F64 RID: 8036 RVA: 0x00079004 File Offset: 0x00077204
		// (set) Token: 0x06001F65 RID: 8037 RVA: 0x00079021 File Offset: 0x00077221
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
		public short? IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLichsuDoituongKcb.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06001F66 RID: 8038 RVA: 0x00079038 File Offset: 0x00077238
		// (set) Token: 0x06001F67 RID: 8039 RVA: 0x00079055 File Offset: 0x00077255
		[XmlAttribute("GiayBhyt")]
		[Bindable(true)]
		public byte? GiayBhyt
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLichsuDoituongKcb.Columns.GiayBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.GiayBhyt, value);
			}
		}

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06001F68 RID: 8040 RVA: 0x0007906C File Offset: 0x0007726C
		// (set) Token: 0x06001F69 RID: 8041 RVA: 0x00079089 File Offset: 0x00077289
		[XmlAttribute("MadtuongSinhsong")]
		[Bindable(true)]
		public string MadtuongSinhsong
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.MadtuongSinhsong);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.MadtuongSinhsong, value);
			}
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06001F6A RID: 8042 RVA: 0x0007909C File Offset: 0x0007729C
		// (set) Token: 0x06001F6B RID: 8043 RVA: 0x000790B9 File Offset: 0x000772B9
		[XmlAttribute("DiachiBhyt")]
		[Bindable(true)]
		public string DiachiBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.DiachiBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.DiachiBhyt, value);
			}
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06001F6C RID: 8044 RVA: 0x000790CC File Offset: 0x000772CC
		// (set) Token: 0x06001F6D RID: 8045 RVA: 0x000790E9 File Offset: 0x000772E9
		[Bindable(true)]
		[XmlAttribute("TrangthaiCapcuu")]
		public byte? TrangthaiCapcuu
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLichsuDoituongKcb.Columns.TrangthaiCapcuu);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.TrangthaiCapcuu, value);
			}
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x00079100 File Offset: 0x00077300
		// (set) Token: 0x06001F6F RID: 8047 RVA: 0x0007911D File Offset: 0x0007731D
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x00079130 File Offset: 0x00077330
		// (set) Token: 0x06001F71 RID: 8049 RVA: 0x0007914D File Offset: 0x0007734D
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichsuDoituongKcb.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x00079164 File Offset: 0x00077364
		// (set) Token: 0x06001F73 RID: 8051 RVA: 0x00079181 File Offset: 0x00077381
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuDoituongKcb.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06001F74 RID: 8052 RVA: 0x00079194 File Offset: 0x00077394
		// (set) Token: 0x06001F75 RID: 8053 RVA: 0x000791B1 File Offset: 0x000773B1
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichsuDoituongKcb.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbLichsuDoituongKcb.Columns.NgaySua, value);
			}
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x000791C8 File Offset: 0x000773C8
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, DateTime varNgayHieuluc, DateTime? varNgayHethieuluc, short? varIdDoituongKcb, string varMaDoituongKcb, byte? varIdLoaidoituongKcb, string varMatheBhyt, decimal? varPtramBhyt, decimal? varPtramBhytGoc, DateTime? varNgaybatdauBhyt, DateTime? varNgayketthucBhyt, string varNoicapBhyt, string varMaNoicapBhyt, string varMaDoituongBhyt, int? varMaQuyenloi, string varNoiDongtrusoKcbbd, string varMaKcbbd, byte? varTrangthaiNoitru, byte? varDungTuyen, string varCmt, long? varIdRavien, short? varIdBuong, short? varIdGiuong, short? varIdKhoanoitru, byte? varGiayBhyt, string varMadtuongSinhsong, string varDiachiBhyt, byte? varTrangthaiCapcuu, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbLichsuDoituongKcb kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
			kcbLichsuDoituongKcb.IdBenhnhan = varIdBenhnhan;
			kcbLichsuDoituongKcb.MaLuotkham = varMaLuotkham;
			kcbLichsuDoituongKcb.NgayHieuluc = varNgayHieuluc;
			kcbLichsuDoituongKcb.NgayHethieuluc = varNgayHethieuluc;
			kcbLichsuDoituongKcb.IdDoituongKcb = varIdDoituongKcb;
			kcbLichsuDoituongKcb.MaDoituongKcb = varMaDoituongKcb;
			kcbLichsuDoituongKcb.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			kcbLichsuDoituongKcb.MatheBhyt = varMatheBhyt;
			kcbLichsuDoituongKcb.PtramBhyt = varPtramBhyt;
			kcbLichsuDoituongKcb.PtramBhytGoc = varPtramBhytGoc;
			kcbLichsuDoituongKcb.NgaybatdauBhyt = varNgaybatdauBhyt;
			kcbLichsuDoituongKcb.NgayketthucBhyt = varNgayketthucBhyt;
			kcbLichsuDoituongKcb.NoicapBhyt = varNoicapBhyt;
			kcbLichsuDoituongKcb.MaNoicapBhyt = varMaNoicapBhyt;
			kcbLichsuDoituongKcb.MaDoituongBhyt = varMaDoituongBhyt;
			kcbLichsuDoituongKcb.MaQuyenloi = varMaQuyenloi;
			kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = varNoiDongtrusoKcbbd;
			kcbLichsuDoituongKcb.MaKcbbd = varMaKcbbd;
			kcbLichsuDoituongKcb.TrangthaiNoitru = varTrangthaiNoitru;
			kcbLichsuDoituongKcb.DungTuyen = varDungTuyen;
			kcbLichsuDoituongKcb.Cmt = varCmt;
			kcbLichsuDoituongKcb.IdRavien = varIdRavien;
			kcbLichsuDoituongKcb.IdBuong = varIdBuong;
			kcbLichsuDoituongKcb.IdGiuong = varIdGiuong;
			kcbLichsuDoituongKcb.IdKhoanoitru = varIdKhoanoitru;
			kcbLichsuDoituongKcb.GiayBhyt = varGiayBhyt;
			kcbLichsuDoituongKcb.MadtuongSinhsong = varMadtuongSinhsong;
			kcbLichsuDoituongKcb.DiachiBhyt = varDiachiBhyt;
			kcbLichsuDoituongKcb.TrangthaiCapcuu = varTrangthaiCapcuu;
			kcbLichsuDoituongKcb.NguoiTao = varNguoiTao;
			kcbLichsuDoituongKcb.NgayTao = varNgayTao;
			kcbLichsuDoituongKcb.NguoiSua = varNguoiSua;
			kcbLichsuDoituongKcb.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				kcbLichsuDoituongKcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLichsuDoituongKcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x00079340 File Offset: 0x00077540
		public static void Update(long varIdLichsuDoituongKcb, long varIdBenhnhan, string varMaLuotkham, DateTime varNgayHieuluc, DateTime? varNgayHethieuluc, short? varIdDoituongKcb, string varMaDoituongKcb, byte? varIdLoaidoituongKcb, string varMatheBhyt, decimal? varPtramBhyt, decimal? varPtramBhytGoc, DateTime? varNgaybatdauBhyt, DateTime? varNgayketthucBhyt, string varNoicapBhyt, string varMaNoicapBhyt, string varMaDoituongBhyt, int? varMaQuyenloi, string varNoiDongtrusoKcbbd, string varMaKcbbd, byte? varTrangthaiNoitru, byte? varDungTuyen, string varCmt, long? varIdRavien, short? varIdBuong, short? varIdGiuong, short? varIdKhoanoitru, byte? varGiayBhyt, string varMadtuongSinhsong, string varDiachiBhyt, byte? varTrangthaiCapcuu, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbLichsuDoituongKcb kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
			kcbLichsuDoituongKcb.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbLichsuDoituongKcb.IdBenhnhan = varIdBenhnhan;
			kcbLichsuDoituongKcb.MaLuotkham = varMaLuotkham;
			kcbLichsuDoituongKcb.NgayHieuluc = varNgayHieuluc;
			kcbLichsuDoituongKcb.NgayHethieuluc = varNgayHethieuluc;
			kcbLichsuDoituongKcb.IdDoituongKcb = varIdDoituongKcb;
			kcbLichsuDoituongKcb.MaDoituongKcb = varMaDoituongKcb;
			kcbLichsuDoituongKcb.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			kcbLichsuDoituongKcb.MatheBhyt = varMatheBhyt;
			kcbLichsuDoituongKcb.PtramBhyt = varPtramBhyt;
			kcbLichsuDoituongKcb.PtramBhytGoc = varPtramBhytGoc;
			kcbLichsuDoituongKcb.NgaybatdauBhyt = varNgaybatdauBhyt;
			kcbLichsuDoituongKcb.NgayketthucBhyt = varNgayketthucBhyt;
			kcbLichsuDoituongKcb.NoicapBhyt = varNoicapBhyt;
			kcbLichsuDoituongKcb.MaNoicapBhyt = varMaNoicapBhyt;
			kcbLichsuDoituongKcb.MaDoituongBhyt = varMaDoituongBhyt;
			kcbLichsuDoituongKcb.MaQuyenloi = varMaQuyenloi;
			kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = varNoiDongtrusoKcbbd;
			kcbLichsuDoituongKcb.MaKcbbd = varMaKcbbd;
			kcbLichsuDoituongKcb.TrangthaiNoitru = varTrangthaiNoitru;
			kcbLichsuDoituongKcb.DungTuyen = varDungTuyen;
			kcbLichsuDoituongKcb.Cmt = varCmt;
			kcbLichsuDoituongKcb.IdRavien = varIdRavien;
			kcbLichsuDoituongKcb.IdBuong = varIdBuong;
			kcbLichsuDoituongKcb.IdGiuong = varIdGiuong;
			kcbLichsuDoituongKcb.IdKhoanoitru = varIdKhoanoitru;
			kcbLichsuDoituongKcb.GiayBhyt = varGiayBhyt;
			kcbLichsuDoituongKcb.MadtuongSinhsong = varMadtuongSinhsong;
			kcbLichsuDoituongKcb.DiachiBhyt = varDiachiBhyt;
			kcbLichsuDoituongKcb.TrangthaiCapcuu = varTrangthaiCapcuu;
			kcbLichsuDoituongKcb.NguoiTao = varNguoiTao;
			kcbLichsuDoituongKcb.NgayTao = varNgayTao;
			kcbLichsuDoituongKcb.NguoiSua = varNguoiSua;
			kcbLichsuDoituongKcb.NgaySua = varNgaySua;
			kcbLichsuDoituongKcb.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbLichsuDoituongKcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLichsuDoituongKcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x000794CC File Offset: 0x000776CC
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[0];
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06001F79 RID: 8057 RVA: 0x000794F0 File Offset: 0x000776F0
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[1];
			}
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06001F7A RID: 8058 RVA: 0x00079514 File Offset: 0x00077714
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[2];
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06001F7B RID: 8059 RVA: 0x00079538 File Offset: 0x00077738
		public static TableSchema.TableColumn NgayHieulucColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[3];
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06001F7C RID: 8060 RVA: 0x0007955C File Offset: 0x0007775C
		public static TableSchema.TableColumn NgayHethieulucColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[4];
			}
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06001F7D RID: 8061 RVA: 0x00079580 File Offset: 0x00077780
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[5];
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06001F7E RID: 8062 RVA: 0x000795A4 File Offset: 0x000777A4
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[6];
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06001F7F RID: 8063 RVA: 0x000795C8 File Offset: 0x000777C8
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[7];
			}
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06001F80 RID: 8064 RVA: 0x000795EC File Offset: 0x000777EC
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[8];
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06001F81 RID: 8065 RVA: 0x00079610 File Offset: 0x00077810
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[9];
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06001F82 RID: 8066 RVA: 0x00079634 File Offset: 0x00077834
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[10];
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06001F83 RID: 8067 RVA: 0x00079658 File Offset: 0x00077858
		public static TableSchema.TableColumn NgaybatdauBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[11];
			}
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06001F84 RID: 8068 RVA: 0x0007967C File Offset: 0x0007787C
		public static TableSchema.TableColumn NgayketthucBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[12];
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06001F85 RID: 8069 RVA: 0x000796A0 File Offset: 0x000778A0
		public static TableSchema.TableColumn NoicapBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[13];
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06001F86 RID: 8070 RVA: 0x000796C4 File Offset: 0x000778C4
		public static TableSchema.TableColumn MaNoicapBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[14];
			}
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06001F87 RID: 8071 RVA: 0x000796E8 File Offset: 0x000778E8
		public static TableSchema.TableColumn MaDoituongBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[15];
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06001F88 RID: 8072 RVA: 0x0007970C File Offset: 0x0007790C
		public static TableSchema.TableColumn MaQuyenloiColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[16];
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06001F89 RID: 8073 RVA: 0x00079730 File Offset: 0x00077930
		public static TableSchema.TableColumn NoiDongtrusoKcbbdColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[17];
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06001F8A RID: 8074 RVA: 0x00079754 File Offset: 0x00077954
		public static TableSchema.TableColumn MaKcbbdColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[18];
			}
		}

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06001F8B RID: 8075 RVA: 0x00079778 File Offset: 0x00077978
		public static TableSchema.TableColumn TrangthaiNoitruColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[19];
			}
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06001F8C RID: 8076 RVA: 0x0007979C File Offset: 0x0007799C
		public static TableSchema.TableColumn DungTuyenColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[20];
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06001F8D RID: 8077 RVA: 0x000797C0 File Offset: 0x000779C0
		public static TableSchema.TableColumn CmtColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[21];
			}
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06001F8E RID: 8078 RVA: 0x000797E4 File Offset: 0x000779E4
		public static TableSchema.TableColumn IdRavienColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[22];
			}
		}

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06001F8F RID: 8079 RVA: 0x00079808 File Offset: 0x00077A08
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[23];
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06001F90 RID: 8080 RVA: 0x0007982C File Offset: 0x00077A2C
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[24];
			}
		}

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06001F91 RID: 8081 RVA: 0x00079850 File Offset: 0x00077A50
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[25];
			}
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06001F92 RID: 8082 RVA: 0x00079874 File Offset: 0x00077A74
		public static TableSchema.TableColumn GiayBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[26];
			}
		}

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06001F93 RID: 8083 RVA: 0x00079898 File Offset: 0x00077A98
		public static TableSchema.TableColumn MadtuongSinhsongColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[27];
			}
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06001F94 RID: 8084 RVA: 0x000798BC File Offset: 0x00077ABC
		public static TableSchema.TableColumn DiachiBhytColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[28];
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06001F95 RID: 8085 RVA: 0x000798E0 File Offset: 0x00077AE0
		public static TableSchema.TableColumn TrangthaiCapcuuColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[29];
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06001F96 RID: 8086 RVA: 0x00079904 File Offset: 0x00077B04
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[30];
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06001F97 RID: 8087 RVA: 0x00079928 File Offset: 0x00077B28
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[31];
			}
		}

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06001F98 RID: 8088 RVA: 0x0007994C File Offset: 0x00077B4C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[32];
			}
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06001F99 RID: 8089 RVA: 0x00079970 File Offset: 0x00077B70
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbLichsuDoituongKcb.Schema.Columns[33];
			}
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x00079994 File Offset: 0x00077B94
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x000799AC File Offset: 0x00077BAC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x000799C4 File Offset: 0x00077BC4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x000799CC File Offset: 0x00077BCC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x000799D5 File Offset: 0x00077BD5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x000799DE File Offset: 0x00077BDE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x000799E8 File Offset: 0x00077BE8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x00079A00 File Offset: 0x00077C00
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x00079A18 File Offset: 0x00077C18
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x00079A30 File Offset: 0x00077C30
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001FA4 RID: 8100 RVA: 0x00079A48 File Offset: 0x00077C48
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x00079A60 File Offset: 0x00077C60
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x00079A77 File Offset: 0x00077C77
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x00079A7F File Offset: 0x00077C7F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x00079A87 File Offset: 0x00077C87
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001FA9 RID: 8105 RVA: 0x00079A90 File Offset: 0x00077C90
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x00079AA8 File Offset: 0x00077CA8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x00079AC0 File Offset: 0x00077CC0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x00079AD8 File Offset: 0x00077CD8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x00079AEF File Offset: 0x00077CEF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x00079AFC File Offset: 0x00077CFC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001FAF RID: 8111 RVA: 0x00079B14 File Offset: 0x00077D14
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001FB0 RID: 8112 RVA: 0x00079B2C File Offset: 0x00077D2C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x00079B44 File Offset: 0x00077D44
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x00079B5C File Offset: 0x00077D5C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x00079B74 File Offset: 0x00077D74
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x00079B80 File Offset: 0x00077D80
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x00079B97 File Offset: 0x00077D97
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x00079BA0 File Offset: 0x00077DA0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x00079BAC File Offset: 0x00077DAC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x00079BC3 File Offset: 0x00077DC3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x00079BCB File Offset: 0x00077DCB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x00079BD3 File Offset: 0x00077DD3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x00079BDC File Offset: 0x00077DDC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x00079BF3 File Offset: 0x00077DF3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x00079BFC File Offset: 0x00077DFC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x00079C13 File Offset: 0x00077E13
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x00079C1C File Offset: 0x00077E1C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x00079C34 File Offset: 0x00077E34
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x00079C4C File Offset: 0x00077E4C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000E8 RID: 232
		public struct Columns
		{
			// Token: 0x040006E3 RID: 1763
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x040006E4 RID: 1764
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040006E5 RID: 1765
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040006E6 RID: 1766
			public static string NgayHieuluc = "ngay_hieuluc";

			// Token: 0x040006E7 RID: 1767
			public static string NgayHethieuluc = "ngay_hethieuluc";

			// Token: 0x040006E8 RID: 1768
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x040006E9 RID: 1769
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x040006EA RID: 1770
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x040006EB RID: 1771
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x040006EC RID: 1772
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x040006ED RID: 1773
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x040006EE RID: 1774
			public static string NgaybatdauBhyt = "ngaybatdau_bhyt";

			// Token: 0x040006EF RID: 1775
			public static string NgayketthucBhyt = "ngayketthuc_bhyt";

			// Token: 0x040006F0 RID: 1776
			public static string NoicapBhyt = "noicap_bhyt";

			// Token: 0x040006F1 RID: 1777
			public static string MaNoicapBhyt = "ma_noicap_bhyt";

			// Token: 0x040006F2 RID: 1778
			public static string MaDoituongBhyt = "ma_doituong_bhyt";

			// Token: 0x040006F3 RID: 1779
			public static string MaQuyenloi = "ma_quyenloi";

			// Token: 0x040006F4 RID: 1780
			public static string NoiDongtrusoKcbbd = "noi_dongtruso_kcbbd";

			// Token: 0x040006F5 RID: 1781
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x040006F6 RID: 1782
			public static string TrangthaiNoitru = "trangthai_noitru";

			// Token: 0x040006F7 RID: 1783
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x040006F8 RID: 1784
			public static string Cmt = "CMT";

			// Token: 0x040006F9 RID: 1785
			public static string IdRavien = "id_ravien";

			// Token: 0x040006FA RID: 1786
			public static string IdBuong = "id_buong";

			// Token: 0x040006FB RID: 1787
			public static string IdGiuong = "id_giuong";

			// Token: 0x040006FC RID: 1788
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x040006FD RID: 1789
			public static string GiayBhyt = "giay_bhyt";

			// Token: 0x040006FE RID: 1790
			public static string MadtuongSinhsong = "madtuong_sinhsong";

			// Token: 0x040006FF RID: 1791
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x04000700 RID: 1792
			public static string TrangthaiCapcuu = "trangthai_capcuu";

			// Token: 0x04000701 RID: 1793
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000702 RID: 1794
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000703 RID: 1795
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000704 RID: 1796
			public static string NgaySua = "ngay_sua";
		}
	}
}
