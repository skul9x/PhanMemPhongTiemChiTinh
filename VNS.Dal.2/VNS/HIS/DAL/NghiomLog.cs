using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000167 RID: 359
	[Serializable]
	public class NghiomLog : ActiveRecord<NghiomLog>, IActiveRecord, IRecordBase
	{
		// Token: 0x060030E1 RID: 12513 RVA: 0x000BB114 File Offset: 0x000B9314
		public NghiomLog()
		{
			NghiomLog.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x000BB133 File Offset: 0x000B9333
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x000BB140 File Offset: 0x000B9340
		public NghiomLog(bool useDatabaseDefaults)
		{
			NghiomLog.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x000BB172 File Offset: 0x000B9372
		public NghiomLog(object keyID)
		{
			NghiomLog.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x000BB192 File Offset: 0x000B9392
		public NghiomLog(string columnName, object columnValue)
		{
			NghiomLog.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x000BB1B3 File Offset: 0x000B93B3
		protected static void SetSQLProps()
		{
			NghiomLog.GetTableSchema();
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x000BB1BC File Offset: 0x000B93BC
		public static Query CreateQuery()
		{
			return new Query(NghiomLog.Schema);
		}

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x060030E8 RID: 12520 RVA: 0x000BB1D8 File Offset: 0x000B93D8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NghiomLog>.BaseSchema == null)
				{
					NghiomLog.SetSQLProps();
				}
				return RecordBase<NghiomLog>.BaseSchema;
			}
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x000BB204 File Offset: 0x000B9404
		private static void GetTableSchema()
		{
			if (!RecordBase<NghiomLog>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("nghiom_logs", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_nghiom_log";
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
				tableColumn2.ColumnName = "id_capphat";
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
				tableColumn3.ColumnName = "mau_nghiom";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ki_hieu";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ma_quyen";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 20;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "serie";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 20;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_benhnhan";
				tableColumn7.DataType = DbType.Int64;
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
				tableColumn8.ColumnName = "ma_luotkham";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 20;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "donvi_lamviec";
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
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "chandoan_ppdt";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 255;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "nghi_tungay";
				tableColumn11.DataType = DbType.DateTime;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nghi_denngay";
				tableColumn12.DataType = DbType.DateTime;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = false;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "nghi_songay";
				tableColumn13.DataType = DbType.Decimal;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = false;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "hoten_cha";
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
				tableColumn15.ColumnName = "hoten_me";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 100;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "id_nhanvien";
				tableColumn16.DataType = DbType.Int16;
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
				tableColumn17.ColumnName = "bacsy_khambenh";
				tableColumn17.DataType = DbType.Int16;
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
				tableColumn18.ColumnName = "trang_thai";
				tableColumn18.DataType = DbType.Int16;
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
				tableColumn19.ColumnName = "ma_lydo";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 255;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "nguoi_huy";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 20;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ghi_chu";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 255;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ngay_capphat";
				tableColumn22.DataType = DbType.DateTime;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = false;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ngay_tao";
				tableColumn23.DataType = DbType.DateTime;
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
				tableColumn24.ColumnName = "nguoi_tao";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 20;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "nguoi_sua";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 20;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ngay_sua";
				tableColumn26.DataType = DbType.DateTime;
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
				tableColumn27.ColumnName = "ngay_in";
				tableColumn27.DataType = DbType.DateTime;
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
				tableColumn28.ColumnName = "ip_maytao";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 30;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ip_maysua";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 30;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "lan_in";
				tableColumn30.DataType = DbType.Int32;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "((0))";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "nguoi_in";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 20;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				RecordBase<NghiomLog>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("nghiom_logs", table);
			}
		}

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x060030EA RID: 12522 RVA: 0x000BC188 File Offset: 0x000BA388
		// (set) Token: 0x060030EB RID: 12523 RVA: 0x000BC1A5 File Offset: 0x000BA3A5
		[XmlAttribute("IdNghiomLog")]
		[Bindable(true)]
		public long IdNghiomLog
		{
			get
			{
				return base.GetColumnValue<long>(NghiomLog.Columns.IdNghiomLog);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.IdNghiomLog, value);
			}
		}

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x060030EC RID: 12524 RVA: 0x000BC1BC File Offset: 0x000BA3BC
		// (set) Token: 0x060030ED RID: 12525 RVA: 0x000BC1D9 File Offset: 0x000BA3D9
		[Bindable(true)]
		[XmlAttribute("IdCapphat")]
		public long IdCapphat
		{
			get
			{
				return base.GetColumnValue<long>(NghiomLog.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.IdCapphat, value);
			}
		}

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x060030EE RID: 12526 RVA: 0x000BC1F0 File Offset: 0x000BA3F0
		// (set) Token: 0x060030EF RID: 12527 RVA: 0x000BC20D File Offset: 0x000BA40D
		[XmlAttribute("MauNghiom")]
		[Bindable(true)]
		public string MauNghiom
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.MauNghiom);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.MauNghiom, value);
			}
		}

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x060030F0 RID: 12528 RVA: 0x000BC220 File Offset: 0x000BA420
		// (set) Token: 0x060030F1 RID: 12529 RVA: 0x000BC23D File Offset: 0x000BA43D
		[XmlAttribute("KiHieu")]
		[Bindable(true)]
		public string KiHieu
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.KiHieu);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.KiHieu, value);
			}
		}

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x060030F2 RID: 12530 RVA: 0x000BC250 File Offset: 0x000BA450
		// (set) Token: 0x060030F3 RID: 12531 RVA: 0x000BC26D File Offset: 0x000BA46D
		[XmlAttribute("MaQuyen")]
		[Bindable(true)]
		public string MaQuyen
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.MaQuyen);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.MaQuyen, value);
			}
		}

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x060030F4 RID: 12532 RVA: 0x000BC280 File Offset: 0x000BA480
		// (set) Token: 0x060030F5 RID: 12533 RVA: 0x000BC29D File Offset: 0x000BA49D
		[Bindable(true)]
		[XmlAttribute("Serie")]
		public string Serie
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.Serie);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.Serie, value);
			}
		}

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x060030F6 RID: 12534 RVA: 0x000BC2B0 File Offset: 0x000BA4B0
		// (set) Token: 0x060030F7 RID: 12535 RVA: 0x000BC2CD File Offset: 0x000BA4CD
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(NghiomLog.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x060030F8 RID: 12536 RVA: 0x000BC2E4 File Offset: 0x000BA4E4
		// (set) Token: 0x060030F9 RID: 12537 RVA: 0x000BC301 File Offset: 0x000BA501
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x060030FA RID: 12538 RVA: 0x000BC314 File Offset: 0x000BA514
		// (set) Token: 0x060030FB RID: 12539 RVA: 0x000BC331 File Offset: 0x000BA531
		[Bindable(true)]
		[XmlAttribute("DonviLamviec")]
		public string DonviLamviec
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.DonviLamviec);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.DonviLamviec, value);
			}
		}

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x060030FC RID: 12540 RVA: 0x000BC344 File Offset: 0x000BA544
		// (set) Token: 0x060030FD RID: 12541 RVA: 0x000BC361 File Offset: 0x000BA561
		[Bindable(true)]
		[XmlAttribute("ChandoanPpdt")]
		public string ChandoanPpdt
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.ChandoanPpdt);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.ChandoanPpdt, value);
			}
		}

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x060030FE RID: 12542 RVA: 0x000BC374 File Offset: 0x000BA574
		// (set) Token: 0x060030FF RID: 12543 RVA: 0x000BC391 File Offset: 0x000BA591
		[XmlAttribute("NghiTungay")]
		[Bindable(true)]
		public DateTime NghiTungay
		{
			get
			{
				return base.GetColumnValue<DateTime>(NghiomLog.Columns.NghiTungay);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.NghiTungay, value);
			}
		}

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x06003100 RID: 12544 RVA: 0x000BC3A8 File Offset: 0x000BA5A8
		// (set) Token: 0x06003101 RID: 12545 RVA: 0x000BC3C5 File Offset: 0x000BA5C5
		[Bindable(true)]
		[XmlAttribute("NghiDenngay")]
		public DateTime NghiDenngay
		{
			get
			{
				return base.GetColumnValue<DateTime>(NghiomLog.Columns.NghiDenngay);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.NghiDenngay, value);
			}
		}

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x06003102 RID: 12546 RVA: 0x000BC3DC File Offset: 0x000BA5DC
		// (set) Token: 0x06003103 RID: 12547 RVA: 0x000BC3F9 File Offset: 0x000BA5F9
		[XmlAttribute("NghiSongay")]
		[Bindable(true)]
		public decimal NghiSongay
		{
			get
			{
				return base.GetColumnValue<decimal>(NghiomLog.Columns.NghiSongay);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.NghiSongay, value);
			}
		}

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x06003104 RID: 12548 RVA: 0x000BC410 File Offset: 0x000BA610
		// (set) Token: 0x06003105 RID: 12549 RVA: 0x000BC42D File Offset: 0x000BA62D
		[XmlAttribute("HotenCha")]
		[Bindable(true)]
		public string HotenCha
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.HotenCha);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.HotenCha, value);
			}
		}

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x06003106 RID: 12550 RVA: 0x000BC440 File Offset: 0x000BA640
		// (set) Token: 0x06003107 RID: 12551 RVA: 0x000BC45D File Offset: 0x000BA65D
		[Bindable(true)]
		[XmlAttribute("HotenMe")]
		public string HotenMe
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.HotenMe);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.HotenMe, value);
			}
		}

		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x06003108 RID: 12552 RVA: 0x000BC470 File Offset: 0x000BA670
		// (set) Token: 0x06003109 RID: 12553 RVA: 0x000BC48D File Offset: 0x000BA68D
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public short? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short?>(NghiomLog.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x0600310A RID: 12554 RVA: 0x000BC4A4 File Offset: 0x000BA6A4
		// (set) Token: 0x0600310B RID: 12555 RVA: 0x000BC4C1 File Offset: 0x000BA6C1
		[Bindable(true)]
		[XmlAttribute("BacsyKhambenh")]
		public short? BacsyKhambenh
		{
			get
			{
				return base.GetColumnValue<short?>(NghiomLog.Columns.BacsyKhambenh);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.BacsyKhambenh, value);
			}
		}

		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x0600310C RID: 12556 RVA: 0x000BC4D8 File Offset: 0x000BA6D8
		// (set) Token: 0x0600310D RID: 12557 RVA: 0x000BC4F5 File Offset: 0x000BA6F5
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public short? TrangThai
		{
			get
			{
				return base.GetColumnValue<short?>(NghiomLog.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x0600310E RID: 12558 RVA: 0x000BC50C File Offset: 0x000BA70C
		// (set) Token: 0x0600310F RID: 12559 RVA: 0x000BC529 File Offset: 0x000BA729
		[Bindable(true)]
		[XmlAttribute("MaLydo")]
		public string MaLydo
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.MaLydo);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.MaLydo, value);
			}
		}

		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x06003110 RID: 12560 RVA: 0x000BC53C File Offset: 0x000BA73C
		// (set) Token: 0x06003111 RID: 12561 RVA: 0x000BC559 File Offset: 0x000BA759
		[XmlAttribute("NguoiHuy")]
		[Bindable(true)]
		public string NguoiHuy
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.NguoiHuy);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.NguoiHuy, value);
			}
		}

		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x06003112 RID: 12562 RVA: 0x000BC56C File Offset: 0x000BA76C
		// (set) Token: 0x06003113 RID: 12563 RVA: 0x000BC589 File Offset: 0x000BA789
		[Bindable(true)]
		[XmlAttribute("GhiChu")]
		public string GhiChu
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.GhiChu);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.GhiChu, value);
			}
		}

		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x06003114 RID: 12564 RVA: 0x000BC59C File Offset: 0x000BA79C
		// (set) Token: 0x06003115 RID: 12565 RVA: 0x000BC5B9 File Offset: 0x000BA7B9
		[Bindable(true)]
		[XmlAttribute("NgayCapphat")]
		public DateTime NgayCapphat
		{
			get
			{
				return base.GetColumnValue<DateTime>(NghiomLog.Columns.NgayCapphat);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.NgayCapphat, value);
			}
		}

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x06003116 RID: 12566 RVA: 0x000BC5D0 File Offset: 0x000BA7D0
		// (set) Token: 0x06003117 RID: 12567 RVA: 0x000BC5ED File Offset: 0x000BA7ED
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NghiomLog.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x06003118 RID: 12568 RVA: 0x000BC604 File Offset: 0x000BA804
		// (set) Token: 0x06003119 RID: 12569 RVA: 0x000BC621 File Offset: 0x000BA821
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x0600311A RID: 12570 RVA: 0x000BC634 File Offset: 0x000BA834
		// (set) Token: 0x0600311B RID: 12571 RVA: 0x000BC651 File Offset: 0x000BA851
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x0600311C RID: 12572 RVA: 0x000BC664 File Offset: 0x000BA864
		// (set) Token: 0x0600311D RID: 12573 RVA: 0x000BC681 File Offset: 0x000BA881
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NghiomLog.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x0600311E RID: 12574 RVA: 0x000BC698 File Offset: 0x000BA898
		// (set) Token: 0x0600311F RID: 12575 RVA: 0x000BC6B5 File Offset: 0x000BA8B5
		[Bindable(true)]
		[XmlAttribute("NgayIn")]
		public DateTime? NgayIn
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NghiomLog.Columns.NgayIn);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.NgayIn, value);
			}
		}

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x06003120 RID: 12576 RVA: 0x000BC6CC File Offset: 0x000BA8CC
		// (set) Token: 0x06003121 RID: 12577 RVA: 0x000BC6E9 File Offset: 0x000BA8E9
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x06003122 RID: 12578 RVA: 0x000BC6FC File Offset: 0x000BA8FC
		// (set) Token: 0x06003123 RID: 12579 RVA: 0x000BC719 File Offset: 0x000BA919
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.IpMaysua, value);
			}
		}

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x06003124 RID: 12580 RVA: 0x000BC72C File Offset: 0x000BA92C
		// (set) Token: 0x06003125 RID: 12581 RVA: 0x000BC749 File Offset: 0x000BA949
		[XmlAttribute("LanIn")]
		[Bindable(true)]
		public int? LanIn
		{
			get
			{
				return base.GetColumnValue<int?>(NghiomLog.Columns.LanIn);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.LanIn, value);
			}
		}

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x06003126 RID: 12582 RVA: 0x000BC760 File Offset: 0x000BA960
		// (set) Token: 0x06003127 RID: 12583 RVA: 0x000BC77D File Offset: 0x000BA97D
		[XmlAttribute("NguoiIn")]
		[Bindable(true)]
		public string NguoiIn
		{
			get
			{
				return base.GetColumnValue<string>(NghiomLog.Columns.NguoiIn);
			}
			set
			{
				base.SetColumnValue(NghiomLog.Columns.NguoiIn, value);
			}
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x000BC790 File Offset: 0x000BA990
		public static void Insert(long varIdCapphat, string varMauNghiom, string varKiHieu, string varMaQuyen, string varSerie, long varIdBenhnhan, string varMaLuotkham, string varDonviLamviec, string varChandoanPpdt, DateTime varNghiTungay, DateTime varNghiDenngay, decimal varNghiSongay, string varHotenCha, string varHotenMe, short? varIdNhanvien, short? varBacsyKhambenh, short? varTrangThai, string varMaLydo, string varNguoiHuy, string varGhiChu, DateTime varNgayCapphat, DateTime? varNgayTao, string varNguoiTao, string varNguoiSua, DateTime? varNgaySua, DateTime? varNgayIn, string varIpMaytao, string varIpMaysua, int? varLanIn, string varNguoiIn)
		{
			NghiomLog nghiomLog = new NghiomLog();
			nghiomLog.IdCapphat = varIdCapphat;
			nghiomLog.MauNghiom = varMauNghiom;
			nghiomLog.KiHieu = varKiHieu;
			nghiomLog.MaQuyen = varMaQuyen;
			nghiomLog.Serie = varSerie;
			nghiomLog.IdBenhnhan = varIdBenhnhan;
			nghiomLog.MaLuotkham = varMaLuotkham;
			nghiomLog.DonviLamviec = varDonviLamviec;
			nghiomLog.ChandoanPpdt = varChandoanPpdt;
			nghiomLog.NghiTungay = varNghiTungay;
			nghiomLog.NghiDenngay = varNghiDenngay;
			nghiomLog.NghiSongay = varNghiSongay;
			nghiomLog.HotenCha = varHotenCha;
			nghiomLog.HotenMe = varHotenMe;
			nghiomLog.IdNhanvien = varIdNhanvien;
			nghiomLog.BacsyKhambenh = varBacsyKhambenh;
			nghiomLog.TrangThai = varTrangThai;
			nghiomLog.MaLydo = varMaLydo;
			nghiomLog.NguoiHuy = varNguoiHuy;
			nghiomLog.GhiChu = varGhiChu;
			nghiomLog.NgayCapphat = varNgayCapphat;
			nghiomLog.NgayTao = varNgayTao;
			nghiomLog.NguoiTao = varNguoiTao;
			nghiomLog.NguoiSua = varNguoiSua;
			nghiomLog.NgaySua = varNgaySua;
			nghiomLog.NgayIn = varNgayIn;
			nghiomLog.IpMaytao = varIpMaytao;
			nghiomLog.IpMaysua = varIpMaysua;
			nghiomLog.LanIn = varLanIn;
			nghiomLog.NguoiIn = varNguoiIn;
			if (HttpContext.Current != null)
			{
				nghiomLog.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				nghiomLog.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x000BC8F0 File Offset: 0x000BAAF0
		public static void Update(long varIdNghiomLog, long varIdCapphat, string varMauNghiom, string varKiHieu, string varMaQuyen, string varSerie, long varIdBenhnhan, string varMaLuotkham, string varDonviLamviec, string varChandoanPpdt, DateTime varNghiTungay, DateTime varNghiDenngay, decimal varNghiSongay, string varHotenCha, string varHotenMe, short? varIdNhanvien, short? varBacsyKhambenh, short? varTrangThai, string varMaLydo, string varNguoiHuy, string varGhiChu, DateTime varNgayCapphat, DateTime? varNgayTao, string varNguoiTao, string varNguoiSua, DateTime? varNgaySua, DateTime? varNgayIn, string varIpMaytao, string varIpMaysua, int? varLanIn, string varNguoiIn)
		{
			NghiomLog nghiomLog = new NghiomLog();
			nghiomLog.IdNghiomLog = varIdNghiomLog;
			nghiomLog.IdCapphat = varIdCapphat;
			nghiomLog.MauNghiom = varMauNghiom;
			nghiomLog.KiHieu = varKiHieu;
			nghiomLog.MaQuyen = varMaQuyen;
			nghiomLog.Serie = varSerie;
			nghiomLog.IdBenhnhan = varIdBenhnhan;
			nghiomLog.MaLuotkham = varMaLuotkham;
			nghiomLog.DonviLamviec = varDonviLamviec;
			nghiomLog.ChandoanPpdt = varChandoanPpdt;
			nghiomLog.NghiTungay = varNghiTungay;
			nghiomLog.NghiDenngay = varNghiDenngay;
			nghiomLog.NghiSongay = varNghiSongay;
			nghiomLog.HotenCha = varHotenCha;
			nghiomLog.HotenMe = varHotenMe;
			nghiomLog.IdNhanvien = varIdNhanvien;
			nghiomLog.BacsyKhambenh = varBacsyKhambenh;
			nghiomLog.TrangThai = varTrangThai;
			nghiomLog.MaLydo = varMaLydo;
			nghiomLog.NguoiHuy = varNguoiHuy;
			nghiomLog.GhiChu = varGhiChu;
			nghiomLog.NgayCapphat = varNgayCapphat;
			nghiomLog.NgayTao = varNgayTao;
			nghiomLog.NguoiTao = varNguoiTao;
			nghiomLog.NguoiSua = varNguoiSua;
			nghiomLog.NgaySua = varNgaySua;
			nghiomLog.NgayIn = varNgayIn;
			nghiomLog.IpMaytao = varIpMaytao;
			nghiomLog.IpMaysua = varIpMaysua;
			nghiomLog.LanIn = varLanIn;
			nghiomLog.NguoiIn = varNguoiIn;
			nghiomLog.IsNew = false;
			if (HttpContext.Current != null)
			{
				nghiomLog.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				nghiomLog.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x0600312A RID: 12586 RVA: 0x000BCA60 File Offset: 0x000BAC60
		public static TableSchema.TableColumn IdNghiomLogColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[0];
			}
		}

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x0600312B RID: 12587 RVA: 0x000BCA84 File Offset: 0x000BAC84
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[1];
			}
		}

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x0600312C RID: 12588 RVA: 0x000BCAA8 File Offset: 0x000BACA8
		public static TableSchema.TableColumn MauNghiomColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[2];
			}
		}

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x0600312D RID: 12589 RVA: 0x000BCACC File Offset: 0x000BACCC
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[3];
			}
		}

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x0600312E RID: 12590 RVA: 0x000BCAF0 File Offset: 0x000BACF0
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[4];
			}
		}

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x0600312F RID: 12591 RVA: 0x000BCB14 File Offset: 0x000BAD14
		public static TableSchema.TableColumn SerieColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[5];
			}
		}

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x06003130 RID: 12592 RVA: 0x000BCB38 File Offset: 0x000BAD38
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[6];
			}
		}

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x06003131 RID: 12593 RVA: 0x000BCB5C File Offset: 0x000BAD5C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[7];
			}
		}

		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x06003132 RID: 12594 RVA: 0x000BCB80 File Offset: 0x000BAD80
		public static TableSchema.TableColumn DonviLamviecColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[8];
			}
		}

		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x06003133 RID: 12595 RVA: 0x000BCBA4 File Offset: 0x000BADA4
		public static TableSchema.TableColumn ChandoanPpdtColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[9];
			}
		}

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x06003134 RID: 12596 RVA: 0x000BCBC8 File Offset: 0x000BADC8
		public static TableSchema.TableColumn NghiTungayColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[10];
			}
		}

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x06003135 RID: 12597 RVA: 0x000BCBEC File Offset: 0x000BADEC
		public static TableSchema.TableColumn NghiDenngayColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[11];
			}
		}

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x06003136 RID: 12598 RVA: 0x000BCC10 File Offset: 0x000BAE10
		public static TableSchema.TableColumn NghiSongayColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[12];
			}
		}

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x06003137 RID: 12599 RVA: 0x000BCC34 File Offset: 0x000BAE34
		public static TableSchema.TableColumn HotenChaColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[13];
			}
		}

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x06003138 RID: 12600 RVA: 0x000BCC58 File Offset: 0x000BAE58
		public static TableSchema.TableColumn HotenMeColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[14];
			}
		}

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x06003139 RID: 12601 RVA: 0x000BCC7C File Offset: 0x000BAE7C
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[15];
			}
		}

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x0600313A RID: 12602 RVA: 0x000BCCA0 File Offset: 0x000BAEA0
		public static TableSchema.TableColumn BacsyKhambenhColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[16];
			}
		}

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x0600313B RID: 12603 RVA: 0x000BCCC4 File Offset: 0x000BAEC4
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[17];
			}
		}

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x0600313C RID: 12604 RVA: 0x000BCCE8 File Offset: 0x000BAEE8
		public static TableSchema.TableColumn MaLydoColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[18];
			}
		}

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x0600313D RID: 12605 RVA: 0x000BCD0C File Offset: 0x000BAF0C
		public static TableSchema.TableColumn NguoiHuyColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[19];
			}
		}

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x0600313E RID: 12606 RVA: 0x000BCD30 File Offset: 0x000BAF30
		public static TableSchema.TableColumn GhiChuColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[20];
			}
		}

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x0600313F RID: 12607 RVA: 0x000BCD54 File Offset: 0x000BAF54
		public static TableSchema.TableColumn NgayCapphatColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[21];
			}
		}

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x06003140 RID: 12608 RVA: 0x000BCD78 File Offset: 0x000BAF78
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[22];
			}
		}

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x06003141 RID: 12609 RVA: 0x000BCD9C File Offset: 0x000BAF9C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[23];
			}
		}

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x06003142 RID: 12610 RVA: 0x000BCDC0 File Offset: 0x000BAFC0
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[24];
			}
		}

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x06003143 RID: 12611 RVA: 0x000BCDE4 File Offset: 0x000BAFE4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[25];
			}
		}

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x06003144 RID: 12612 RVA: 0x000BCE08 File Offset: 0x000BB008
		public static TableSchema.TableColumn NgayInColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[26];
			}
		}

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x06003145 RID: 12613 RVA: 0x000BCE2C File Offset: 0x000BB02C
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[27];
			}
		}

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x06003146 RID: 12614 RVA: 0x000BCE50 File Offset: 0x000BB050
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[28];
			}
		}

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x06003147 RID: 12615 RVA: 0x000BCE74 File Offset: 0x000BB074
		public static TableSchema.TableColumn LanInColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[29];
			}
		}

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x06003148 RID: 12616 RVA: 0x000BCE98 File Offset: 0x000BB098
		public static TableSchema.TableColumn NguoiInColumn
		{
			get
			{
				return NghiomLog.Schema.Columns[30];
			}
		}

		// Token: 0x06003149 RID: 12617 RVA: 0x000BCEBC File Offset: 0x000BB0BC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600314A RID: 12618 RVA: 0x000BCED4 File Offset: 0x000BB0D4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600314B RID: 12619 RVA: 0x000BCEEC File Offset: 0x000BB0EC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600314C RID: 12620 RVA: 0x000BCEF4 File Offset: 0x000BB0F4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600314D RID: 12621 RVA: 0x000BCEFD File Offset: 0x000BB0FD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x000BCF06 File Offset: 0x000BB106
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600314F RID: 12623 RVA: 0x000BCF10 File Offset: 0x000BB110
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003150 RID: 12624 RVA: 0x000BCF28 File Offset: 0x000BB128
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x000BCF40 File Offset: 0x000BB140
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x000BCF58 File Offset: 0x000BB158
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003153 RID: 12627 RVA: 0x000BCF70 File Offset: 0x000BB170
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x000BCF88 File Offset: 0x000BB188
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003155 RID: 12629 RVA: 0x000BCF9F File Offset: 0x000BB19F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003156 RID: 12630 RVA: 0x000BCFA7 File Offset: 0x000BB1A7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x000BCFAF File Offset: 0x000BB1AF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003158 RID: 12632 RVA: 0x000BCFB8 File Offset: 0x000BB1B8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003159 RID: 12633 RVA: 0x000BCFD0 File Offset: 0x000BB1D0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600315A RID: 12634 RVA: 0x000BCFE8 File Offset: 0x000BB1E8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600315B RID: 12635 RVA: 0x000BD000 File Offset: 0x000BB200
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600315C RID: 12636 RVA: 0x000BD017 File Offset: 0x000BB217
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600315D RID: 12637 RVA: 0x000BD024 File Offset: 0x000BB224
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600315E RID: 12638 RVA: 0x000BD03C File Offset: 0x000BB23C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600315F RID: 12639 RVA: 0x000BD054 File Offset: 0x000BB254
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003160 RID: 12640 RVA: 0x000BD06C File Offset: 0x000BB26C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003161 RID: 12641 RVA: 0x000BD084 File Offset: 0x000BB284
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003162 RID: 12642 RVA: 0x000BD09C File Offset: 0x000BB29C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003163 RID: 12643 RVA: 0x000BD0A8 File Offset: 0x000BB2A8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003164 RID: 12644 RVA: 0x000BD0BF File Offset: 0x000BB2BF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003165 RID: 12645 RVA: 0x000BD0C8 File Offset: 0x000BB2C8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003166 RID: 12646 RVA: 0x000BD0D4 File Offset: 0x000BB2D4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003167 RID: 12647 RVA: 0x000BD0EB File Offset: 0x000BB2EB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003168 RID: 12648 RVA: 0x000BD0F3 File Offset: 0x000BB2F3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003169 RID: 12649 RVA: 0x000BD0FB File Offset: 0x000BB2FB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600316A RID: 12650 RVA: 0x000BD104 File Offset: 0x000BB304
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x000BD11B File Offset: 0x000BB31B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600316C RID: 12652 RVA: 0x000BD124 File Offset: 0x000BB324
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x000BD13B File Offset: 0x000BB33B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x000BD144 File Offset: 0x000BB344
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x000BD15C File Offset: 0x000BB35C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003170 RID: 12656 RVA: 0x000BD174 File Offset: 0x000BB374
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000168 RID: 360
		public struct Columns
		{
			// Token: 0x04000A6A RID: 2666
			public static string IdNghiomLog = "id_nghiom_log";

			// Token: 0x04000A6B RID: 2667
			public static string IdCapphat = "id_capphat";

			// Token: 0x04000A6C RID: 2668
			public static string MauNghiom = "mau_nghiom";

			// Token: 0x04000A6D RID: 2669
			public static string KiHieu = "ki_hieu";

			// Token: 0x04000A6E RID: 2670
			public static string MaQuyen = "ma_quyen";

			// Token: 0x04000A6F RID: 2671
			public static string Serie = "serie";

			// Token: 0x04000A70 RID: 2672
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000A71 RID: 2673
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000A72 RID: 2674
			public static string DonviLamviec = "donvi_lamviec";

			// Token: 0x04000A73 RID: 2675
			public static string ChandoanPpdt = "chandoan_ppdt";

			// Token: 0x04000A74 RID: 2676
			public static string NghiTungay = "nghi_tungay";

			// Token: 0x04000A75 RID: 2677
			public static string NghiDenngay = "nghi_denngay";

			// Token: 0x04000A76 RID: 2678
			public static string NghiSongay = "nghi_songay";

			// Token: 0x04000A77 RID: 2679
			public static string HotenCha = "hoten_cha";

			// Token: 0x04000A78 RID: 2680
			public static string HotenMe = "hoten_me";

			// Token: 0x04000A79 RID: 2681
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000A7A RID: 2682
			public static string BacsyKhambenh = "bacsy_khambenh";

			// Token: 0x04000A7B RID: 2683
			public static string TrangThai = "trang_thai";

			// Token: 0x04000A7C RID: 2684
			public static string MaLydo = "ma_lydo";

			// Token: 0x04000A7D RID: 2685
			public static string NguoiHuy = "nguoi_huy";

			// Token: 0x04000A7E RID: 2686
			public static string GhiChu = "ghi_chu";

			// Token: 0x04000A7F RID: 2687
			public static string NgayCapphat = "ngay_capphat";

			// Token: 0x04000A80 RID: 2688
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000A81 RID: 2689
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000A82 RID: 2690
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000A83 RID: 2691
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000A84 RID: 2692
			public static string NgayIn = "ngay_in";

			// Token: 0x04000A85 RID: 2693
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000A86 RID: 2694
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000A87 RID: 2695
			public static string LanIn = "lan_in";

			// Token: 0x04000A88 RID: 2696
			public static string NguoiIn = "nguoi_in";
		}
	}
}
