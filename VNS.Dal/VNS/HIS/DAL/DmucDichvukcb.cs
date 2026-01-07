using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class DmucDichvukcb : ActiveRecord<DmucDichvukcb>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000452 RID: 1106 RVA: 0x0000FCD4 File Offset: 0x0000DED4
		public DmucDichvukcb()
		{
			DmucDichvukcb.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0000FCF3 File Offset: 0x0000DEF3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0000FD00 File Offset: 0x0000DF00
		public DmucDichvukcb(bool useDatabaseDefaults)
		{
			DmucDichvukcb.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0000FD32 File Offset: 0x0000DF32
		public DmucDichvukcb(object keyID)
		{
			DmucDichvukcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0000FD52 File Offset: 0x0000DF52
		public DmucDichvukcb(string columnName, object columnValue)
		{
			DmucDichvukcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0000FD73 File Offset: 0x0000DF73
		protected static void SetSQLProps()
		{
			DmucDichvukcb.GetTableSchema();
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0000FD7C File Offset: 0x0000DF7C
		public static Query CreateQuery()
		{
			return new Query(DmucDichvukcb.Schema);
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0000FD98 File Offset: 0x0000DF98
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucDichvukcb>.BaseSchema == null)
				{
					DmucDichvukcb.SetSQLProps();
				}
				return RecordBase<DmucDichvukcb>.BaseSchema;
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0000FDC4 File Offset: 0x0000DFC4
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucDichvukcb>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_dichvukcb", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_dichvukcb";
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
				tableColumn2.ColumnName = "ma_dichvukcb";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_dichvukcb";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_kieukham";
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
				tableColumn5.ColumnName = "id_khoaphong";
				tableColumn5.DataType = DbType.Int16;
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
				tableColumn6.ColumnName = "id_bacsy";
				tableColumn6.DataType = DbType.Int16;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "((-1))";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_doituong_kcb";
				tableColumn7.DataType = DbType.Int16;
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
				tableColumn8.ColumnName = "id_phongkham";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "don_gia";
				tableColumn9.DataType = DbType.Decimal;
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
				tableColumn10.ColumnName = "phuthu_dungtuyen";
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
				tableColumn11.ColumnName = "phuthu_traituyen";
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
				tableColumn12.ColumnName = "dongia_ngoaigio";
				tableColumn12.DataType = DbType.Decimal;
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
				tableColumn13.ColumnName = "phuthu_ngoaigio";
				tableColumn13.DataType = DbType.Decimal;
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
				tableColumn14.ColumnName = "ma_doituong_kcb";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 50;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "id_phikemtheo";
				tableColumn15.DataType = DbType.Int32;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "id_phikemtheongoaigio";
				tableColumn16.DataType = DbType.Int32;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nhom_baocao";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 20;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "tu_tuc";
				tableColumn18.DataType = DbType.Byte;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "stt_hthi";
				tableColumn19.DataType = DbType.Int16;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "mota_them";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 255;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				RecordBase<DmucDichvukcb>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_dichvukcb", table);
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x000107D4 File Offset: 0x0000E9D4
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x000107F1 File Offset: 0x0000E9F1
		[XmlAttribute("IdDichvukcb")]
		[Bindable(true)]
		public int IdDichvukcb
		{
			get
			{
				return base.GetColumnValue<int>(DmucDichvukcb.Columns.IdDichvukcb);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdDichvukcb, value);
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00010808 File Offset: 0x0000EA08
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x00010825 File Offset: 0x0000EA25
		[XmlAttribute("MaDichvukcb")]
		[Bindable(true)]
		public string MaDichvukcb
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.MaDichvukcb);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.MaDichvukcb, value);
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00010838 File Offset: 0x0000EA38
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x00010855 File Offset: 0x0000EA55
		[XmlAttribute("TenDichvukcb")]
		[Bindable(true)]
		public string TenDichvukcb
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.TenDichvukcb);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.TenDichvukcb, value);
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x00010868 File Offset: 0x0000EA68
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x00010885 File Offset: 0x0000EA85
		[Bindable(true)]
		[XmlAttribute("IdKieukham")]
		public short IdKieukham
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvukcb.Columns.IdKieukham);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdKieukham, value);
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0001089C File Offset: 0x0000EA9C
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x000108B9 File Offset: 0x0000EAB9
		[XmlAttribute("IdKhoaphong")]
		[Bindable(true)]
		public short IdKhoaphong
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvukcb.Columns.IdKhoaphong);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdKhoaphong, value);
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x000108D0 File Offset: 0x0000EAD0
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x000108ED File Offset: 0x0000EAED
		[XmlAttribute("IdBacsy")]
		[Bindable(true)]
		public short IdBacsy
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvukcb.Columns.IdBacsy);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdBacsy, value);
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x00010904 File Offset: 0x0000EB04
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x00010921 File Offset: 0x0000EB21
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
		public short IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvukcb.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00010938 File Offset: 0x0000EB38
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x00010955 File Offset: 0x0000EB55
		[Bindable(true)]
		[XmlAttribute("IdPhongkham")]
		public short IdPhongkham
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvukcb.Columns.IdPhongkham);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdPhongkham, value);
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x0001096C File Offset: 0x0000EB6C
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x00010989 File Offset: 0x0000EB89
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(DmucDichvukcb.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.DonGia, value);
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x000109A0 File Offset: 0x0000EBA0
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x000109BD File Offset: 0x0000EBBD
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvukcb.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x000109D4 File Offset: 0x0000EBD4
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x000109F1 File Offset: 0x0000EBF1
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvukcb.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00010A08 File Offset: 0x0000EC08
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x00010A25 File Offset: 0x0000EC25
		[Bindable(true)]
		[XmlAttribute("DongiaNgoaigio")]
		public decimal? DongiaNgoaigio
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvukcb.Columns.DongiaNgoaigio);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.DongiaNgoaigio, value);
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00010A3C File Offset: 0x0000EC3C
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x00010A59 File Offset: 0x0000EC59
		[XmlAttribute("PhuthuNgoaigio")]
		[Bindable(true)]
		public decimal? PhuthuNgoaigio
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvukcb.Columns.PhuthuNgoaigio);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.PhuthuNgoaigio, value);
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x00010A70 File Offset: 0x0000EC70
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x00010A8D File Offset: 0x0000EC8D
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x00010AA0 File Offset: 0x0000ECA0
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x00010ABD File Offset: 0x0000ECBD
		[XmlAttribute("IdPhikemtheo")]
		[Bindable(true)]
		public int? IdPhikemtheo
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvukcb.Columns.IdPhikemtheo);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdPhikemtheo, value);
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00010AD4 File Offset: 0x0000ECD4
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x00010AF1 File Offset: 0x0000ECF1
		[Bindable(true)]
		[XmlAttribute("IdPhikemtheongoaigio")]
		public int? IdPhikemtheongoaigio
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvukcb.Columns.IdPhikemtheongoaigio);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdPhikemtheongoaigio, value);
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00010B08 File Offset: 0x0000ED08
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x00010B25 File Offset: 0x0000ED25
		[XmlAttribute("NhomBaocao")]
		[Bindable(true)]
		public string NhomBaocao
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.NhomBaocao);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.NhomBaocao, value);
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x00010B38 File Offset: 0x0000ED38
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x00010B55 File Offset: 0x0000ED55
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte? TuTuc
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvukcb.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.TuTuc, value);
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00010B6C File Offset: 0x0000ED6C
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x00010B89 File Offset: 0x0000ED89
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short? SttHthi
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDichvukcb.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.SttHthi, value);
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x00010BA0 File Offset: 0x0000EDA0
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x00010BBD File Offset: 0x0000EDBD
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.MotaThem, value);
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00010BD0 File Offset: 0x0000EDD0
		public static void Insert(string varMaDichvukcb, string varTenDichvukcb, short varIdKieukham, short varIdKhoaphong, short varIdBacsy, short varIdDoituongKcb, short varIdPhongkham, decimal varDonGia, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, decimal? varDongiaNgoaigio, decimal? varPhuthuNgoaigio, string varMaDoituongKcb, int? varIdPhikemtheo, int? varIdPhikemtheongoaigio, string varNhomBaocao, byte? varTuTuc, short? varSttHthi, string varMotaThem)
		{
			DmucDichvukcb dmucDichvukcb = new DmucDichvukcb();
			dmucDichvukcb.MaDichvukcb = varMaDichvukcb;
			dmucDichvukcb.TenDichvukcb = varTenDichvukcb;
			dmucDichvukcb.IdKieukham = varIdKieukham;
			dmucDichvukcb.IdKhoaphong = varIdKhoaphong;
			dmucDichvukcb.IdBacsy = varIdBacsy;
			dmucDichvukcb.IdDoituongKcb = varIdDoituongKcb;
			dmucDichvukcb.IdPhongkham = varIdPhongkham;
			dmucDichvukcb.DonGia = varDonGia;
			dmucDichvukcb.PhuthuDungtuyen = varPhuthuDungtuyen;
			dmucDichvukcb.PhuthuTraituyen = varPhuthuTraituyen;
			dmucDichvukcb.DongiaNgoaigio = varDongiaNgoaigio;
			dmucDichvukcb.PhuthuNgoaigio = varPhuthuNgoaigio;
			dmucDichvukcb.MaDoituongKcb = varMaDoituongKcb;
			dmucDichvukcb.IdPhikemtheo = varIdPhikemtheo;
			dmucDichvukcb.IdPhikemtheongoaigio = varIdPhikemtheongoaigio;
			dmucDichvukcb.NhomBaocao = varNhomBaocao;
			dmucDichvukcb.TuTuc = varTuTuc;
			dmucDichvukcb.SttHthi = varSttHthi;
			dmucDichvukcb.MotaThem = varMotaThem;
			if (HttpContext.Current != null)
			{
				dmucDichvukcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDichvukcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00010CCC File Offset: 0x0000EECC
		public static void Update(int varIdDichvukcb, string varMaDichvukcb, string varTenDichvukcb, short varIdKieukham, short varIdKhoaphong, short varIdBacsy, short varIdDoituongKcb, short varIdPhongkham, decimal varDonGia, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, decimal? varDongiaNgoaigio, decimal? varPhuthuNgoaigio, string varMaDoituongKcb, int? varIdPhikemtheo, int? varIdPhikemtheongoaigio, string varNhomBaocao, byte? varTuTuc, short? varSttHthi, string varMotaThem)
		{
			DmucDichvukcb dmucDichvukcb = new DmucDichvukcb();
			dmucDichvukcb.IdDichvukcb = varIdDichvukcb;
			dmucDichvukcb.MaDichvukcb = varMaDichvukcb;
			dmucDichvukcb.TenDichvukcb = varTenDichvukcb;
			dmucDichvukcb.IdKieukham = varIdKieukham;
			dmucDichvukcb.IdKhoaphong = varIdKhoaphong;
			dmucDichvukcb.IdBacsy = varIdBacsy;
			dmucDichvukcb.IdDoituongKcb = varIdDoituongKcb;
			dmucDichvukcb.IdPhongkham = varIdPhongkham;
			dmucDichvukcb.DonGia = varDonGia;
			dmucDichvukcb.PhuthuDungtuyen = varPhuthuDungtuyen;
			dmucDichvukcb.PhuthuTraituyen = varPhuthuTraituyen;
			dmucDichvukcb.DongiaNgoaigio = varDongiaNgoaigio;
			dmucDichvukcb.PhuthuNgoaigio = varPhuthuNgoaigio;
			dmucDichvukcb.MaDoituongKcb = varMaDoituongKcb;
			dmucDichvukcb.IdPhikemtheo = varIdPhikemtheo;
			dmucDichvukcb.IdPhikemtheongoaigio = varIdPhikemtheongoaigio;
			dmucDichvukcb.NhomBaocao = varNhomBaocao;
			dmucDichvukcb.TuTuc = varTuTuc;
			dmucDichvukcb.SttHthi = varSttHthi;
			dmucDichvukcb.MotaThem = varMotaThem;
			dmucDichvukcb.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucDichvukcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDichvukcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00010DD8 File Offset: 0x0000EFD8
		public static TableSchema.TableColumn IdDichvukcbColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[0];
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00010DFC File Offset: 0x0000EFFC
		public static TableSchema.TableColumn MaDichvukcbColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[1];
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00010E20 File Offset: 0x0000F020
		public static TableSchema.TableColumn TenDichvukcbColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[2];
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00010E44 File Offset: 0x0000F044
		public static TableSchema.TableColumn IdKieukhamColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[3];
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00010E68 File Offset: 0x0000F068
		public static TableSchema.TableColumn IdKhoaphongColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[4];
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00010E8C File Offset: 0x0000F08C
		public static TableSchema.TableColumn IdBacsyColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[5];
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00010EB0 File Offset: 0x0000F0B0
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[6];
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00010ED4 File Offset: 0x0000F0D4
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[7];
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00010EF8 File Offset: 0x0000F0F8
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[8];
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00010F1C File Offset: 0x0000F11C
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[9];
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00010F40 File Offset: 0x0000F140
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[10];
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00010F64 File Offset: 0x0000F164
		public static TableSchema.TableColumn DongiaNgoaigioColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[11];
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00010F88 File Offset: 0x0000F188
		public static TableSchema.TableColumn PhuthuNgoaigioColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[12];
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00010FAC File Offset: 0x0000F1AC
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[13];
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x00010FD0 File Offset: 0x0000F1D0
		public static TableSchema.TableColumn IdPhikemtheoColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[14];
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00010FF4 File Offset: 0x0000F1F4
		public static TableSchema.TableColumn IdPhikemtheongoaigioColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[15];
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00011018 File Offset: 0x0000F218
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[16];
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0001103C File Offset: 0x0000F23C
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[17];
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00011060 File Offset: 0x0000F260
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[18];
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00011084 File Offset: 0x0000F284
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[19];
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000110A8 File Offset: 0x0000F2A8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000110C0 File Offset: 0x0000F2C0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x000110D8 File Offset: 0x0000F2D8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000110E0 File Offset: 0x0000F2E0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x000110E9 File Offset: 0x0000F2E9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000110F2 File Offset: 0x0000F2F2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000110FC File Offset: 0x0000F2FC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00011114 File Offset: 0x0000F314
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001112C File Offset: 0x0000F32C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00011144 File Offset: 0x0000F344
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001115C File Offset: 0x0000F35C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00011174 File Offset: 0x0000F374
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0001118B File Offset: 0x0000F38B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00011193 File Offset: 0x0000F393
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0001119B File Offset: 0x0000F39B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x000111A4 File Offset: 0x0000F3A4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000111BC File Offset: 0x0000F3BC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x000111D4 File Offset: 0x0000F3D4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000111EC File Offset: 0x0000F3EC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00011203 File Offset: 0x0000F403
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00011210 File Offset: 0x0000F410
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00011228 File Offset: 0x0000F428
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00011240 File Offset: 0x0000F440
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00011258 File Offset: 0x0000F458
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00011270 File Offset: 0x0000F470
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00011288 File Offset: 0x0000F488
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00011294 File Offset: 0x0000F494
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x000112AB File Offset: 0x0000F4AB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x000112B4 File Offset: 0x0000F4B4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x000112C0 File Offset: 0x0000F4C0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x000112D7 File Offset: 0x0000F4D7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000112DF File Offset: 0x0000F4DF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000112E7 File Offset: 0x0000F4E7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x000112F0 File Offset: 0x0000F4F0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00011307 File Offset: 0x0000F507
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00011310 File Offset: 0x0000F510
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00011327 File Offset: 0x0000F527
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00011330 File Offset: 0x0000F530
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00011348 File Offset: 0x0000F548
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00011360 File Offset: 0x0000F560
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000030 RID: 48
		public struct Columns
		{
			// Token: 0x04000138 RID: 312
			public static string IdDichvukcb = "id_dichvukcb";

			// Token: 0x04000139 RID: 313
			public static string MaDichvukcb = "ma_dichvukcb";

			// Token: 0x0400013A RID: 314
			public static string TenDichvukcb = "ten_dichvukcb";

			// Token: 0x0400013B RID: 315
			public static string IdKieukham = "id_kieukham";

			// Token: 0x0400013C RID: 316
			public static string IdKhoaphong = "id_khoaphong";

			// Token: 0x0400013D RID: 317
			public static string IdBacsy = "id_bacsy";

			// Token: 0x0400013E RID: 318
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400013F RID: 319
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x04000140 RID: 320
			public static string DonGia = "don_gia";

			// Token: 0x04000141 RID: 321
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000142 RID: 322
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000143 RID: 323
			public static string DongiaNgoaigio = "dongia_ngoaigio";

			// Token: 0x04000144 RID: 324
			public static string PhuthuNgoaigio = "phuthu_ngoaigio";

			// Token: 0x04000145 RID: 325
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000146 RID: 326
			public static string IdPhikemtheo = "id_phikemtheo";

			// Token: 0x04000147 RID: 327
			public static string IdPhikemtheongoaigio = "id_phikemtheongoaigio";

			// Token: 0x04000148 RID: 328
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x04000149 RID: 329
			public static string TuTuc = "tu_tuc";

			// Token: 0x0400014A RID: 330
			public static string SttHthi = "stt_hthi";

			// Token: 0x0400014B RID: 331
			public static string MotaThem = "mota_them";
		}
	}
}
