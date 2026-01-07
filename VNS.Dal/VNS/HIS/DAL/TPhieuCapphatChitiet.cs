using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C8 RID: 456
	[Serializable]
	public class TPhieuCapphatChitiet : ActiveRecord<TPhieuCapphatChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003538 RID: 13624 RVA: 0x000CF1C8 File Offset: 0x000CD3C8
		public TPhieuCapphatChitiet()
		{
			TPhieuCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003539 RID: 13625 RVA: 0x000CF1E7 File Offset: 0x000CD3E7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600353A RID: 13626 RVA: 0x000CF1F4 File Offset: 0x000CD3F4
		public TPhieuCapphatChitiet(bool useDatabaseDefaults)
		{
			TPhieuCapphatChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600353B RID: 13627 RVA: 0x000CF226 File Offset: 0x000CD426
		public TPhieuCapphatChitiet(object keyID)
		{
			TPhieuCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600353C RID: 13628 RVA: 0x000CF246 File Offset: 0x000CD446
		public TPhieuCapphatChitiet(string columnName, object columnValue)
		{
			TPhieuCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600353D RID: 13629 RVA: 0x000CF267 File Offset: 0x000CD467
		protected static void SetSQLProps()
		{
			TPhieuCapphatChitiet.GetTableSchema();
		}

		// Token: 0x0600353E RID: 13630 RVA: 0x000CF270 File Offset: 0x000CD470
		public static Query CreateQuery()
		{
			return new Query(TPhieuCapphatChitiet.Schema);
		}

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x0600353F RID: 13631 RVA: 0x000CF28C File Offset: 0x000CD48C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieuCapphatChitiet>.BaseSchema == null)
				{
					TPhieuCapphatChitiet.SetSQLProps();
				}
				return RecordBase<TPhieuCapphatChitiet>.BaseSchema;
			}
		}

		// Token: 0x06003540 RID: 13632 RVA: 0x000CF2B8 File Offset: 0x000CD4B8
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieuCapphatChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieu_capphat_chitiet", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "id_capphat";
				tableColumn2.DataType = DbType.Int32;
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
				tableColumn3.ColumnName = "id_donthuoc";
				tableColumn3.DataType = DbType.Int32;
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
				tableColumn4.ColumnName = "id_chitietdonthuoc";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "ngay_kedon";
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
				tableColumn6.ColumnName = "id_benhnhan";
				tableColumn6.DataType = DbType.Int64;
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
				tableColumn7.ColumnName = "ma_luotkham";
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
				tableColumn8.ColumnName = "da_linh";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((0))";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "so_luong";
				tableColumn9.DataType = DbType.Int32;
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
				tableColumn10.ColumnName = "thuc_linh";
				tableColumn10.DataType = DbType.Int32;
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
				tableColumn11.ColumnName = "so_luongtralai";
				tableColumn11.DataType = DbType.Int32;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "((0))";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "id_thuoc";
				tableColumn12.DataType = DbType.Int32;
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
				tableColumn13.ColumnName = "id_kho";
				tableColumn13.DataType = DbType.Int32;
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
				tableColumn14.ColumnName = "id_thuockho";
				tableColumn14.DataType = DbType.Int64;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "id_phieuxuatthuoc_benhnhan";
				tableColumn15.DataType = DbType.Int64;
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
				tableColumn16.ColumnName = "nguoi_sua";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 30;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ngay_sua";
				tableColumn17.DataType = DbType.DateTime;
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
				tableColumn18.ColumnName = "id_phieutralai";
				tableColumn18.DataType = DbType.Int64;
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
				tableColumn19.ColumnName = "trangthai_tralai";
				tableColumn19.DataType = DbType.Byte;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				RecordBase<TPhieuCapphatChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieu_capphat_chitiet", table);
			}
		}

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x06003541 RID: 13633 RVA: 0x000CFC48 File Offset: 0x000CDE48
		// (set) Token: 0x06003542 RID: 13634 RVA: 0x000CFC65 File Offset: 0x000CDE65
		[Bindable(true)]
		[XmlAttribute("IdChitiet")]
		public long IdChitiet
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuCapphatChitiet.Columns.IdChitiet);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdChitiet, value);
			}
		}

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x06003543 RID: 13635 RVA: 0x000CFC7C File Offset: 0x000CDE7C
		// (set) Token: 0x06003544 RID: 13636 RVA: 0x000CFC99 File Offset: 0x000CDE99
		[XmlAttribute("IdCapphat")]
		[Bindable(true)]
		public int IdCapphat
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatChitiet.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdCapphat, value);
			}
		}

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x06003545 RID: 13637 RVA: 0x000CFCB0 File Offset: 0x000CDEB0
		// (set) Token: 0x06003546 RID: 13638 RVA: 0x000CFCCD File Offset: 0x000CDECD
		[Bindable(true)]
		[XmlAttribute("IdDonthuoc")]
		public int IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatChitiet.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x06003547 RID: 13639 RVA: 0x000CFCE4 File Offset: 0x000CDEE4
		// (set) Token: 0x06003548 RID: 13640 RVA: 0x000CFD01 File Offset: 0x000CDF01
		[Bindable(true)]
		[XmlAttribute("IdChitietdonthuoc")]
		public int IdChitietdonthuoc
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatChitiet.Columns.IdChitietdonthuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdChitietdonthuoc, value);
			}
		}

		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06003549 RID: 13641 RVA: 0x000CFD18 File Offset: 0x000CDF18
		// (set) Token: 0x0600354A RID: 13642 RVA: 0x000CFD35 File Offset: 0x000CDF35
		[XmlAttribute("NgayKedon")]
		[Bindable(true)]
		public DateTime? NgayKedon
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatChitiet.Columns.NgayKedon);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.NgayKedon, value);
			}
		}

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x0600354B RID: 13643 RVA: 0x000CFD4C File Offset: 0x000CDF4C
		// (set) Token: 0x0600354C RID: 13644 RVA: 0x000CFD69 File Offset: 0x000CDF69
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuCapphatChitiet.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x0600354D RID: 13645 RVA: 0x000CFD80 File Offset: 0x000CDF80
		// (set) Token: 0x0600354E RID: 13646 RVA: 0x000CFD9D File Offset: 0x000CDF9D
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatChitiet.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x0600354F RID: 13647 RVA: 0x000CFDB0 File Offset: 0x000CDFB0
		// (set) Token: 0x06003550 RID: 13648 RVA: 0x000CFDCD File Offset: 0x000CDFCD
		[Bindable(true)]
		[XmlAttribute("DaLinh")]
		public short? DaLinh
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuCapphatChitiet.Columns.DaLinh);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.DaLinh, value);
			}
		}

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06003551 RID: 13649 RVA: 0x000CFDE4 File Offset: 0x000CDFE4
		// (set) Token: 0x06003552 RID: 13650 RVA: 0x000CFE01 File Offset: 0x000CE001
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06003553 RID: 13651 RVA: 0x000CFE18 File Offset: 0x000CE018
		// (set) Token: 0x06003554 RID: 13652 RVA: 0x000CFE35 File Offset: 0x000CE035
		[Bindable(true)]
		[XmlAttribute("ThucLinh")]
		public int? ThucLinh
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuCapphatChitiet.Columns.ThucLinh);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.ThucLinh, value);
			}
		}

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06003555 RID: 13653 RVA: 0x000CFE4C File Offset: 0x000CE04C
		// (set) Token: 0x06003556 RID: 13654 RVA: 0x000CFE69 File Offset: 0x000CE069
		[Bindable(true)]
		[XmlAttribute("SoLuongtralai")]
		public int? SoLuongtralai
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuCapphatChitiet.Columns.SoLuongtralai);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.SoLuongtralai, value);
			}
		}

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06003557 RID: 13655 RVA: 0x000CFE80 File Offset: 0x000CE080
		// (set) Token: 0x06003558 RID: 13656 RVA: 0x000CFE9D File Offset: 0x000CE09D
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06003559 RID: 13657 RVA: 0x000CFEB4 File Offset: 0x000CE0B4
		// (set) Token: 0x0600355A RID: 13658 RVA: 0x000CFED1 File Offset: 0x000CE0D1
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public int IdKho
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatChitiet.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdKho, value);
			}
		}

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x0600355B RID: 13659 RVA: 0x000CFEE8 File Offset: 0x000CE0E8
		// (set) Token: 0x0600355C RID: 13660 RVA: 0x000CFF05 File Offset: 0x000CE105
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
		public long? IdThuockho
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuCapphatChitiet.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdThuockho, value);
			}
		}

		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x0600355D RID: 13661 RVA: 0x000CFF1C File Offset: 0x000CE11C
		// (set) Token: 0x0600355E RID: 13662 RVA: 0x000CFF39 File Offset: 0x000CE139
		[XmlAttribute("IdPhieuxuatthuocBenhnhan")]
		[Bindable(true)]
		public long? IdPhieuxuatthuocBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuCapphatChitiet.Columns.IdPhieuxuatthuocBenhnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdPhieuxuatthuocBenhnhan, value);
			}
		}

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x0600355F RID: 13663 RVA: 0x000CFF50 File Offset: 0x000CE150
		// (set) Token: 0x06003560 RID: 13664 RVA: 0x000CFF6D File Offset: 0x000CE16D
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatChitiet.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x06003561 RID: 13665 RVA: 0x000CFF80 File Offset: 0x000CE180
		// (set) Token: 0x06003562 RID: 13666 RVA: 0x000CFF9D File Offset: 0x000CE19D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatChitiet.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x06003563 RID: 13667 RVA: 0x000CFFB4 File Offset: 0x000CE1B4
		// (set) Token: 0x06003564 RID: 13668 RVA: 0x000CFFD1 File Offset: 0x000CE1D1
		[XmlAttribute("IdPhieutralai")]
		[Bindable(true)]
		public long? IdPhieutralai
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuCapphatChitiet.Columns.IdPhieutralai);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.IdPhieutralai, value);
			}
		}

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06003565 RID: 13669 RVA: 0x000CFFE8 File Offset: 0x000CE1E8
		// (set) Token: 0x06003566 RID: 13670 RVA: 0x000D0005 File Offset: 0x000CE205
		[Bindable(true)]
		[XmlAttribute("TrangthaiTralai")]
		public byte? TrangthaiTralai
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuCapphatChitiet.Columns.TrangthaiTralai);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatChitiet.Columns.TrangthaiTralai, value);
			}
		}

		// Token: 0x06003567 RID: 13671 RVA: 0x000D001C File Offset: 0x000CE21C
		public static void Insert(int varIdCapphat, int varIdDonthuoc, int varIdChitietdonthuoc, DateTime? varNgayKedon, long? varIdBenhnhan, string varMaLuotkham, short? varDaLinh, int varSoLuong, int? varThucLinh, int? varSoLuongtralai, int varIdThuoc, int varIdKho, long? varIdThuockho, long? varIdPhieuxuatthuocBenhnhan, string varNguoiSua, DateTime? varNgaySua, long? varIdPhieutralai, byte? varTrangthaiTralai)
		{
			TPhieuCapphatChitiet tphieuCapphatChitiet = new TPhieuCapphatChitiet();
			tphieuCapphatChitiet.IdCapphat = varIdCapphat;
			tphieuCapphatChitiet.IdDonthuoc = varIdDonthuoc;
			tphieuCapphatChitiet.IdChitietdonthuoc = varIdChitietdonthuoc;
			tphieuCapphatChitiet.NgayKedon = varNgayKedon;
			tphieuCapphatChitiet.IdBenhnhan = varIdBenhnhan;
			tphieuCapphatChitiet.MaLuotkham = varMaLuotkham;
			tphieuCapphatChitiet.DaLinh = varDaLinh;
			tphieuCapphatChitiet.SoLuong = varSoLuong;
			tphieuCapphatChitiet.ThucLinh = varThucLinh;
			tphieuCapphatChitiet.SoLuongtralai = varSoLuongtralai;
			tphieuCapphatChitiet.IdThuoc = varIdThuoc;
			tphieuCapphatChitiet.IdKho = varIdKho;
			tphieuCapphatChitiet.IdThuockho = varIdThuockho;
			tphieuCapphatChitiet.IdPhieuxuatthuocBenhnhan = varIdPhieuxuatthuocBenhnhan;
			tphieuCapphatChitiet.NguoiSua = varNguoiSua;
			tphieuCapphatChitiet.NgaySua = varNgaySua;
			tphieuCapphatChitiet.IdPhieutralai = varIdPhieutralai;
			tphieuCapphatChitiet.TrangthaiTralai = varTrangthaiTralai;
			if (HttpContext.Current != null)
			{
				tphieuCapphatChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuCapphatChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003568 RID: 13672 RVA: 0x000D0110 File Offset: 0x000CE310
		public static void Update(long varIdChitiet, int varIdCapphat, int varIdDonthuoc, int varIdChitietdonthuoc, DateTime? varNgayKedon, long? varIdBenhnhan, string varMaLuotkham, short? varDaLinh, int varSoLuong, int? varThucLinh, int? varSoLuongtralai, int varIdThuoc, int varIdKho, long? varIdThuockho, long? varIdPhieuxuatthuocBenhnhan, string varNguoiSua, DateTime? varNgaySua, long? varIdPhieutralai, byte? varTrangthaiTralai)
		{
			TPhieuCapphatChitiet tphieuCapphatChitiet = new TPhieuCapphatChitiet();
			tphieuCapphatChitiet.IdChitiet = varIdChitiet;
			tphieuCapphatChitiet.IdCapphat = varIdCapphat;
			tphieuCapphatChitiet.IdDonthuoc = varIdDonthuoc;
			tphieuCapphatChitiet.IdChitietdonthuoc = varIdChitietdonthuoc;
			tphieuCapphatChitiet.NgayKedon = varNgayKedon;
			tphieuCapphatChitiet.IdBenhnhan = varIdBenhnhan;
			tphieuCapphatChitiet.MaLuotkham = varMaLuotkham;
			tphieuCapphatChitiet.DaLinh = varDaLinh;
			tphieuCapphatChitiet.SoLuong = varSoLuong;
			tphieuCapphatChitiet.ThucLinh = varThucLinh;
			tphieuCapphatChitiet.SoLuongtralai = varSoLuongtralai;
			tphieuCapphatChitiet.IdThuoc = varIdThuoc;
			tphieuCapphatChitiet.IdKho = varIdKho;
			tphieuCapphatChitiet.IdThuockho = varIdThuockho;
			tphieuCapphatChitiet.IdPhieuxuatthuocBenhnhan = varIdPhieuxuatthuocBenhnhan;
			tphieuCapphatChitiet.NguoiSua = varNguoiSua;
			tphieuCapphatChitiet.NgaySua = varNgaySua;
			tphieuCapphatChitiet.IdPhieutralai = varIdPhieutralai;
			tphieuCapphatChitiet.TrangthaiTralai = varTrangthaiTralai;
			tphieuCapphatChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieuCapphatChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuCapphatChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06003569 RID: 13673 RVA: 0x000D0214 File Offset: 0x000CE414
		public static TableSchema.TableColumn IdChitietColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x0600356A RID: 13674 RVA: 0x000D0238 File Offset: 0x000CE438
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x0600356B RID: 13675 RVA: 0x000D025C File Offset: 0x000CE45C
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x0600356C RID: 13676 RVA: 0x000D0280 File Offset: 0x000CE480
		public static TableSchema.TableColumn IdChitietdonthuocColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x0600356D RID: 13677 RVA: 0x000D02A4 File Offset: 0x000CE4A4
		public static TableSchema.TableColumn NgayKedonColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x0600356E RID: 13678 RVA: 0x000D02C8 File Offset: 0x000CE4C8
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x0600356F RID: 13679 RVA: 0x000D02EC File Offset: 0x000CE4EC
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x06003570 RID: 13680 RVA: 0x000D0310 File Offset: 0x000CE510
		public static TableSchema.TableColumn DaLinhColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06003571 RID: 13681 RVA: 0x000D0334 File Offset: 0x000CE534
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06003572 RID: 13682 RVA: 0x000D0358 File Offset: 0x000CE558
		public static TableSchema.TableColumn ThucLinhColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x06003573 RID: 13683 RVA: 0x000D037C File Offset: 0x000CE57C
		public static TableSchema.TableColumn SoLuongtralaiColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06003574 RID: 13684 RVA: 0x000D03A0 File Offset: 0x000CE5A0
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06003575 RID: 13685 RVA: 0x000D03C4 File Offset: 0x000CE5C4
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06003576 RID: 13686 RVA: 0x000D03E8 File Offset: 0x000CE5E8
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06003577 RID: 13687 RVA: 0x000D040C File Offset: 0x000CE60C
		public static TableSchema.TableColumn IdPhieuxuatthuocBenhnhanColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06003578 RID: 13688 RVA: 0x000D0430 File Offset: 0x000CE630
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x06003579 RID: 13689 RVA: 0x000D0454 File Offset: 0x000CE654
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x0600357A RID: 13690 RVA: 0x000D0478 File Offset: 0x000CE678
		public static TableSchema.TableColumn IdPhieutralaiColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x0600357B RID: 13691 RVA: 0x000D049C File Offset: 0x000CE69C
		public static TableSchema.TableColumn TrangthaiTralaiColumn
		{
			get
			{
				return TPhieuCapphatChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x0600357C RID: 13692 RVA: 0x000D04C0 File Offset: 0x000CE6C0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600357D RID: 13693 RVA: 0x000D04D8 File Offset: 0x000CE6D8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600357E RID: 13694 RVA: 0x000D04F0 File Offset: 0x000CE6F0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600357F RID: 13695 RVA: 0x000D04F8 File Offset: 0x000CE6F8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003580 RID: 13696 RVA: 0x000D0501 File Offset: 0x000CE701
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003581 RID: 13697 RVA: 0x000D050A File Offset: 0x000CE70A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003582 RID: 13698 RVA: 0x000D0514 File Offset: 0x000CE714
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003583 RID: 13699 RVA: 0x000D052C File Offset: 0x000CE72C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003584 RID: 13700 RVA: 0x000D0544 File Offset: 0x000CE744
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003585 RID: 13701 RVA: 0x000D055C File Offset: 0x000CE75C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003586 RID: 13702 RVA: 0x000D0574 File Offset: 0x000CE774
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x000D058C File Offset: 0x000CE78C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003588 RID: 13704 RVA: 0x000D05A3 File Offset: 0x000CE7A3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x000D05AB File Offset: 0x000CE7AB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x000D05B3 File Offset: 0x000CE7B3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x000D05BC File Offset: 0x000CE7BC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600358C RID: 13708 RVA: 0x000D05D4 File Offset: 0x000CE7D4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x000D05EC File Offset: 0x000CE7EC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600358E RID: 13710 RVA: 0x000D0604 File Offset: 0x000CE804
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600358F RID: 13711 RVA: 0x000D061B File Offset: 0x000CE81B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003590 RID: 13712 RVA: 0x000D0628 File Offset: 0x000CE828
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003591 RID: 13713 RVA: 0x000D0640 File Offset: 0x000CE840
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003592 RID: 13714 RVA: 0x000D0658 File Offset: 0x000CE858
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003593 RID: 13715 RVA: 0x000D0670 File Offset: 0x000CE870
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003594 RID: 13716 RVA: 0x000D0688 File Offset: 0x000CE888
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003595 RID: 13717 RVA: 0x000D06A0 File Offset: 0x000CE8A0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003596 RID: 13718 RVA: 0x000D06AC File Offset: 0x000CE8AC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x000D06C3 File Offset: 0x000CE8C3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003598 RID: 13720 RVA: 0x000D06CC File Offset: 0x000CE8CC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x000D06D8 File Offset: 0x000CE8D8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600359A RID: 13722 RVA: 0x000D06EF File Offset: 0x000CE8EF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x000D06F7 File Offset: 0x000CE8F7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x000D06FF File Offset: 0x000CE8FF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600359D RID: 13725 RVA: 0x000D0708 File Offset: 0x000CE908
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600359E RID: 13726 RVA: 0x000D071F File Offset: 0x000CE91F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600359F RID: 13727 RVA: 0x000D0728 File Offset: 0x000CE928
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060035A0 RID: 13728 RVA: 0x000D073F File Offset: 0x000CE93F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060035A1 RID: 13729 RVA: 0x000D0748 File Offset: 0x000CE948
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060035A2 RID: 13730 RVA: 0x000D0760 File Offset: 0x000CE960
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060035A3 RID: 13731 RVA: 0x000D0778 File Offset: 0x000CE978
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001C9 RID: 457
		public struct Columns
		{
			// Token: 0x0400095A RID: 2394
			public static string IdChitiet = "id_chitiet";

			// Token: 0x0400095B RID: 2395
			public static string IdCapphat = "id_capphat";

			// Token: 0x0400095C RID: 2396
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x0400095D RID: 2397
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x0400095E RID: 2398
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x0400095F RID: 2399
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000960 RID: 2400
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000961 RID: 2401
			public static string DaLinh = "da_linh";

			// Token: 0x04000962 RID: 2402
			public static string SoLuong = "so_luong";

			// Token: 0x04000963 RID: 2403
			public static string ThucLinh = "thuc_linh";

			// Token: 0x04000964 RID: 2404
			public static string SoLuongtralai = "so_luongtralai";

			// Token: 0x04000965 RID: 2405
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000966 RID: 2406
			public static string IdKho = "id_kho";

			// Token: 0x04000967 RID: 2407
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000968 RID: 2408
			public static string IdPhieuxuatthuocBenhnhan = "id_phieuxuatthuoc_benhnhan";

			// Token: 0x04000969 RID: 2409
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400096A RID: 2410
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400096B RID: 2411
			public static string IdPhieutralai = "id_phieutralai";

			// Token: 0x0400096C RID: 2412
			public static string TrangthaiTralai = "trangthai_tralai";
		}
	}
}
