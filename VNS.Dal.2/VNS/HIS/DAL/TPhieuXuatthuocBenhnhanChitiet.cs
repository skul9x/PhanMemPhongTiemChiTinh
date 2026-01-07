using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200027B RID: 635
	[Serializable]
	public class TPhieuXuatthuocBenhnhanChitiet : ActiveRecord<TPhieuXuatthuocBenhnhanChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004EA0 RID: 20128 RVA: 0x00139CD0 File Offset: 0x00137ED0
		public TPhieuXuatthuocBenhnhanChitiet()
		{
			TPhieuXuatthuocBenhnhanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004EA1 RID: 20129 RVA: 0x00139CEF File Offset: 0x00137EEF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004EA2 RID: 20130 RVA: 0x00139CFC File Offset: 0x00137EFC
		public TPhieuXuatthuocBenhnhanChitiet(bool useDatabaseDefaults)
		{
			TPhieuXuatthuocBenhnhanChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004EA3 RID: 20131 RVA: 0x00139D2E File Offset: 0x00137F2E
		public TPhieuXuatthuocBenhnhanChitiet(object keyID)
		{
			TPhieuXuatthuocBenhnhanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004EA4 RID: 20132 RVA: 0x00139D4E File Offset: 0x00137F4E
		public TPhieuXuatthuocBenhnhanChitiet(string columnName, object columnValue)
		{
			TPhieuXuatthuocBenhnhanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004EA5 RID: 20133 RVA: 0x00139D6F File Offset: 0x00137F6F
		protected static void SetSQLProps()
		{
			TPhieuXuatthuocBenhnhanChitiet.GetTableSchema();
		}

		// Token: 0x06004EA6 RID: 20134 RVA: 0x00139D78 File Offset: 0x00137F78
		public static Query CreateQuery()
		{
			return new Query(TPhieuXuatthuocBenhnhanChitiet.Schema);
		}

		// Token: 0x17001AB5 RID: 6837
		// (get) Token: 0x06004EA7 RID: 20135 RVA: 0x00139D94 File Offset: 0x00137F94
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieuXuatthuocBenhnhanChitiet>.BaseSchema == null)
				{
					TPhieuXuatthuocBenhnhanChitiet.SetSQLProps();
				}
				return RecordBase<TPhieuXuatthuocBenhnhanChitiet>.BaseSchema;
			}
		}

		// Token: 0x06004EA8 RID: 20136 RVA: 0x00139DC0 File Offset: 0x00137FC0
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieuXuatthuocBenhnhanChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieu_xuatthuoc_benhnhan_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieu_chitiet";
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
				tableColumn2.ColumnName = "id_phieu";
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
				tableColumn3.ColumnName = "id_kho";
				tableColumn3.DataType = DbType.Int16;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_thuoc";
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
				tableColumn5.ColumnName = "so_luong";
				tableColumn5.DataType = DbType.Decimal;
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
				tableColumn6.ColumnName = "don_gia";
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
				tableColumn7.ColumnName = "gia_nhap";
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
				tableColumn8.ColumnName = "gia_ban";
				tableColumn8.DataType = DbType.Decimal;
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
				tableColumn9.ColumnName = "gia_bhyt";
				tableColumn9.DataType = DbType.Decimal;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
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
				tableColumn12.ColumnName = "so_lo";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 50;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "vat";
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
				tableColumn14.ColumnName = "ngay_hethan";
				tableColumn14.DataType = DbType.DateTime;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = false;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "id_chitietdonthuoc";
				tableColumn15.DataType = DbType.Int64;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "id_donthuoc";
				tableColumn16.DataType = DbType.Int64;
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
				tableColumn17.ColumnName = "chi_dan";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 500;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "id_thuockho";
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
				tableColumn19.ColumnName = "ma_nhacungcap";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 20;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "ngay_nhap";
				tableColumn20.DataType = DbType.DateTime;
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
				tableColumn21.ColumnName = "so_dky";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 30;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "so_qdinhthau";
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
				RecordBase<TPhieuXuatthuocBenhnhanChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieu_xuatthuoc_benhnhan_chitiet", table);
			}
		}

		// Token: 0x17001AB6 RID: 6838
		// (get) Token: 0x06004EA9 RID: 20137 RVA: 0x0013A8C8 File Offset: 0x00138AC8
		// (set) Token: 0x06004EAA RID: 20138 RVA: 0x0013A8E5 File Offset: 0x00138AE5
		[XmlAttribute("IdPhieuChitiet")]
		[Bindable(true)]
		public long IdPhieuChitiet
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieuChitiet);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieuChitiet, value);
			}
		}

		// Token: 0x17001AB7 RID: 6839
		// (get) Token: 0x06004EAB RID: 20139 RVA: 0x0013A8FC File Offset: 0x00138AFC
		// (set) Token: 0x06004EAC RID: 20140 RVA: 0x0013A919 File Offset: 0x00138B19
		[Bindable(true)]
		[XmlAttribute("IdPhieu")]
		public long IdPhieu
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieu, value);
			}
		}

		// Token: 0x17001AB8 RID: 6840
		// (get) Token: 0x06004EAD RID: 20141 RVA: 0x0013A930 File Offset: 0x00138B30
		// (set) Token: 0x06004EAE RID: 20142 RVA: 0x0013A94D File Offset: 0x00138B4D
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public short? IdKho
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdKho, value);
			}
		}

		// Token: 0x17001AB9 RID: 6841
		// (get) Token: 0x06004EAF RID: 20143 RVA: 0x0013A964 File Offset: 0x00138B64
		// (set) Token: 0x06004EB0 RID: 20144 RVA: 0x0013A981 File Offset: 0x00138B81
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001ABA RID: 6842
		// (get) Token: 0x06004EB1 RID: 20145 RVA: 0x0013A998 File Offset: 0x00138B98
		// (set) Token: 0x06004EB2 RID: 20146 RVA: 0x0013A9B5 File Offset: 0x00138BB5
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public decimal SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieuXuatthuocBenhnhanChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x17001ABB RID: 6843
		// (get) Token: 0x06004EB3 RID: 20147 RVA: 0x0013A9CC File Offset: 0x00138BCC
		// (set) Token: 0x06004EB4 RID: 20148 RVA: 0x0013A9E9 File Offset: 0x00138BE9
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieuXuatthuocBenhnhanChitiet.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.DonGia, value);
			}
		}

		// Token: 0x17001ABC RID: 6844
		// (get) Token: 0x06004EB5 RID: 20149 RVA: 0x0013AA00 File Offset: 0x00138C00
		// (set) Token: 0x06004EB6 RID: 20150 RVA: 0x0013AA1D File Offset: 0x00138C1D
		[XmlAttribute("GiaNhap")]
		[Bindable(true)]
		public decimal GiaNhap
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaNhap);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaNhap, value);
			}
		}

		// Token: 0x17001ABD RID: 6845
		// (get) Token: 0x06004EB7 RID: 20151 RVA: 0x0013AA34 File Offset: 0x00138C34
		// (set) Token: 0x06004EB8 RID: 20152 RVA: 0x0013AA51 File Offset: 0x00138C51
		[XmlAttribute("GiaBan")]
		[Bindable(true)]
		public decimal? GiaBan
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaBan);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaBan, value);
			}
		}

		// Token: 0x17001ABE RID: 6846
		// (get) Token: 0x06004EB9 RID: 20153 RVA: 0x0013AA68 File Offset: 0x00138C68
		// (set) Token: 0x06004EBA RID: 20154 RVA: 0x0013AA85 File Offset: 0x00138C85
		[Bindable(true)]
		[XmlAttribute("GiaBhyt")]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x17001ABF RID: 6847
		// (get) Token: 0x06004EBB RID: 20155 RVA: 0x0013AA9C File Offset: 0x00138C9C
		// (set) Token: 0x06004EBC RID: 20156 RVA: 0x0013AAB9 File Offset: 0x00138CB9
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuXuatthuocBenhnhanChitiet.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x17001AC0 RID: 6848
		// (get) Token: 0x06004EBD RID: 20157 RVA: 0x0013AAD0 File Offset: 0x00138CD0
		// (set) Token: 0x06004EBE RID: 20158 RVA: 0x0013AAED File Offset: 0x00138CED
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuXuatthuocBenhnhanChitiet.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x17001AC1 RID: 6849
		// (get) Token: 0x06004EBF RID: 20159 RVA: 0x0013AB04 File Offset: 0x00138D04
		// (set) Token: 0x06004EC0 RID: 20160 RVA: 0x0013AB21 File Offset: 0x00138D21
		[Bindable(true)]
		[XmlAttribute("SoLo")]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhanChitiet.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.SoLo, value);
			}
		}

		// Token: 0x17001AC2 RID: 6850
		// (get) Token: 0x06004EC1 RID: 20161 RVA: 0x0013AB34 File Offset: 0x00138D34
		// (set) Token: 0x06004EC2 RID: 20162 RVA: 0x0013AB51 File Offset: 0x00138D51
		[XmlAttribute("Vat")]
		[Bindable(true)]
		public int Vat
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuXuatthuocBenhnhanChitiet.Columns.Vat);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.Vat, value);
			}
		}

		// Token: 0x17001AC3 RID: 6851
		// (get) Token: 0x06004EC3 RID: 20163 RVA: 0x0013AB68 File Offset: 0x00138D68
		// (set) Token: 0x06004EC4 RID: 20164 RVA: 0x0013AB85 File Offset: 0x00138D85
		[Bindable(true)]
		[XmlAttribute("NgayHethan")]
		public DateTime NgayHethan
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuXuatthuocBenhnhanChitiet.Columns.NgayHethan);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.NgayHethan, value);
			}
		}

		// Token: 0x17001AC4 RID: 6852
		// (get) Token: 0x06004EC5 RID: 20165 RVA: 0x0013AB9C File Offset: 0x00138D9C
		// (set) Token: 0x06004EC6 RID: 20166 RVA: 0x0013ABB9 File Offset: 0x00138DB9
		[Bindable(true)]
		[XmlAttribute("IdChitietdonthuoc")]
		public long IdChitietdonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdChitietdonthuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdChitietdonthuoc, value);
			}
		}

		// Token: 0x17001AC5 RID: 6853
		// (get) Token: 0x06004EC7 RID: 20167 RVA: 0x0013ABD0 File Offset: 0x00138DD0
		// (set) Token: 0x06004EC8 RID: 20168 RVA: 0x0013ABED File Offset: 0x00138DED
		[XmlAttribute("IdDonthuoc")]
		[Bindable(true)]
		public long? IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x17001AC6 RID: 6854
		// (get) Token: 0x06004EC9 RID: 20169 RVA: 0x0013AC04 File Offset: 0x00138E04
		// (set) Token: 0x06004ECA RID: 20170 RVA: 0x0013AC21 File Offset: 0x00138E21
		[Bindable(true)]
		[XmlAttribute("ChiDan")]
		public string ChiDan
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhanChitiet.Columns.ChiDan);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.ChiDan, value);
			}
		}

		// Token: 0x17001AC7 RID: 6855
		// (get) Token: 0x06004ECB RID: 20171 RVA: 0x0013AC34 File Offset: 0x00138E34
		// (set) Token: 0x06004ECC RID: 20172 RVA: 0x0013AC51 File Offset: 0x00138E51
		[Bindable(true)]
		[XmlAttribute("IdThuockho")]
		public long? IdThuockho
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho, value);
			}
		}

		// Token: 0x17001AC8 RID: 6856
		// (get) Token: 0x06004ECD RID: 20173 RVA: 0x0013AC68 File Offset: 0x00138E68
		// (set) Token: 0x06004ECE RID: 20174 RVA: 0x0013AC85 File Offset: 0x00138E85
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhanChitiet.Columns.MaNhacungcap);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.MaNhacungcap, value);
			}
		}

		// Token: 0x17001AC9 RID: 6857
		// (get) Token: 0x06004ECF RID: 20175 RVA: 0x0013AC98 File Offset: 0x00138E98
		// (set) Token: 0x06004ED0 RID: 20176 RVA: 0x0013ACB5 File Offset: 0x00138EB5
		[XmlAttribute("NgayNhap")]
		[Bindable(true)]
		public DateTime? NgayNhap
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuXuatthuocBenhnhanChitiet.Columns.NgayNhap);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.NgayNhap, value);
			}
		}

		// Token: 0x17001ACA RID: 6858
		// (get) Token: 0x06004ED1 RID: 20177 RVA: 0x0013ACCC File Offset: 0x00138ECC
		// (set) Token: 0x06004ED2 RID: 20178 RVA: 0x0013ACE9 File Offset: 0x00138EE9
		[Bindable(true)]
		[XmlAttribute("SoDky")]
		public string SoDky
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhanChitiet.Columns.SoDky);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.SoDky, value);
			}
		}

		// Token: 0x17001ACB RID: 6859
		// (get) Token: 0x06004ED3 RID: 20179 RVA: 0x0013ACFC File Offset: 0x00138EFC
		// (set) Token: 0x06004ED4 RID: 20180 RVA: 0x0013AD19 File Offset: 0x00138F19
		[XmlAttribute("SoQdinhthau")]
		[Bindable(true)]
		public string SoQdinhthau
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhanChitiet.Columns.SoQdinhthau);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.SoQdinhthau, value);
			}
		}

		// Token: 0x06004ED5 RID: 20181 RVA: 0x0013AD2C File Offset: 0x00138F2C
		public static void Insert(long varIdPhieu, short? varIdKho, int varIdThuoc, decimal varSoLuong, decimal varDonGia, decimal varGiaNhap, decimal? varGiaBan, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varSoLo, int varVat, DateTime varNgayHethan, long varIdChitietdonthuoc, long? varIdDonthuoc, string varChiDan, long? varIdThuockho, string varMaNhacungcap, DateTime? varNgayNhap, string varSoDky, string varSoQdinhthau)
		{
			TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet = new TPhieuXuatthuocBenhnhanChitiet();
			tphieuXuatthuocBenhnhanChitiet.IdPhieu = varIdPhieu;
			tphieuXuatthuocBenhnhanChitiet.IdKho = varIdKho;
			tphieuXuatthuocBenhnhanChitiet.IdThuoc = varIdThuoc;
			tphieuXuatthuocBenhnhanChitiet.SoLuong = varSoLuong;
			tphieuXuatthuocBenhnhanChitiet.DonGia = varDonGia;
			tphieuXuatthuocBenhnhanChitiet.GiaNhap = varGiaNhap;
			tphieuXuatthuocBenhnhanChitiet.GiaBan = varGiaBan;
			tphieuXuatthuocBenhnhanChitiet.GiaBhyt = varGiaBhyt;
			tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			tphieuXuatthuocBenhnhanChitiet.SoLo = varSoLo;
			tphieuXuatthuocBenhnhanChitiet.Vat = varVat;
			tphieuXuatthuocBenhnhanChitiet.NgayHethan = varNgayHethan;
			tphieuXuatthuocBenhnhanChitiet.IdChitietdonthuoc = varIdChitietdonthuoc;
			tphieuXuatthuocBenhnhanChitiet.IdDonthuoc = varIdDonthuoc;
			tphieuXuatthuocBenhnhanChitiet.ChiDan = varChiDan;
			tphieuXuatthuocBenhnhanChitiet.IdThuockho = varIdThuockho;
			tphieuXuatthuocBenhnhanChitiet.MaNhacungcap = varMaNhacungcap;
			tphieuXuatthuocBenhnhanChitiet.NgayNhap = varNgayNhap;
			tphieuXuatthuocBenhnhanChitiet.SoDky = varSoDky;
			tphieuXuatthuocBenhnhanChitiet.SoQdinhthau = varSoQdinhthau;
			if (HttpContext.Current != null)
			{
				tphieuXuatthuocBenhnhanChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuXuatthuocBenhnhanChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004ED6 RID: 20182 RVA: 0x0013AE38 File Offset: 0x00139038
		public static void Update(long varIdPhieuChitiet, long varIdPhieu, short? varIdKho, int varIdThuoc, decimal varSoLuong, decimal varDonGia, decimal varGiaNhap, decimal? varGiaBan, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varSoLo, int varVat, DateTime varNgayHethan, long varIdChitietdonthuoc, long? varIdDonthuoc, string varChiDan, long? varIdThuockho, string varMaNhacungcap, DateTime? varNgayNhap, string varSoDky, string varSoQdinhthau)
		{
			TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet = new TPhieuXuatthuocBenhnhanChitiet();
			tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet = varIdPhieuChitiet;
			tphieuXuatthuocBenhnhanChitiet.IdPhieu = varIdPhieu;
			tphieuXuatthuocBenhnhanChitiet.IdKho = varIdKho;
			tphieuXuatthuocBenhnhanChitiet.IdThuoc = varIdThuoc;
			tphieuXuatthuocBenhnhanChitiet.SoLuong = varSoLuong;
			tphieuXuatthuocBenhnhanChitiet.DonGia = varDonGia;
			tphieuXuatthuocBenhnhanChitiet.GiaNhap = varGiaNhap;
			tphieuXuatthuocBenhnhanChitiet.GiaBan = varGiaBan;
			tphieuXuatthuocBenhnhanChitiet.GiaBhyt = varGiaBhyt;
			tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			tphieuXuatthuocBenhnhanChitiet.SoLo = varSoLo;
			tphieuXuatthuocBenhnhanChitiet.Vat = varVat;
			tphieuXuatthuocBenhnhanChitiet.NgayHethan = varNgayHethan;
			tphieuXuatthuocBenhnhanChitiet.IdChitietdonthuoc = varIdChitietdonthuoc;
			tphieuXuatthuocBenhnhanChitiet.IdDonthuoc = varIdDonthuoc;
			tphieuXuatthuocBenhnhanChitiet.ChiDan = varChiDan;
			tphieuXuatthuocBenhnhanChitiet.IdThuockho = varIdThuockho;
			tphieuXuatthuocBenhnhanChitiet.MaNhacungcap = varMaNhacungcap;
			tphieuXuatthuocBenhnhanChitiet.NgayNhap = varNgayNhap;
			tphieuXuatthuocBenhnhanChitiet.SoDky = varSoDky;
			tphieuXuatthuocBenhnhanChitiet.SoQdinhthau = varSoQdinhthau;
			tphieuXuatthuocBenhnhanChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieuXuatthuocBenhnhanChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuXuatthuocBenhnhanChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001ACC RID: 6860
		// (get) Token: 0x06004ED7 RID: 20183 RVA: 0x0013AF58 File Offset: 0x00139158
		public static TableSchema.TableColumn IdPhieuChitietColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17001ACD RID: 6861
		// (get) Token: 0x06004ED8 RID: 20184 RVA: 0x0013AF7C File Offset: 0x0013917C
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17001ACE RID: 6862
		// (get) Token: 0x06004ED9 RID: 20185 RVA: 0x0013AFA0 File Offset: 0x001391A0
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17001ACF RID: 6863
		// (get) Token: 0x06004EDA RID: 20186 RVA: 0x0013AFC4 File Offset: 0x001391C4
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17001AD0 RID: 6864
		// (get) Token: 0x06004EDB RID: 20187 RVA: 0x0013AFE8 File Offset: 0x001391E8
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17001AD1 RID: 6865
		// (get) Token: 0x06004EDC RID: 20188 RVA: 0x0013B00C File Offset: 0x0013920C
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17001AD2 RID: 6866
		// (get) Token: 0x06004EDD RID: 20189 RVA: 0x0013B030 File Offset: 0x00139230
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17001AD3 RID: 6867
		// (get) Token: 0x06004EDE RID: 20190 RVA: 0x0013B054 File Offset: 0x00139254
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17001AD4 RID: 6868
		// (get) Token: 0x06004EDF RID: 20191 RVA: 0x0013B078 File Offset: 0x00139278
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17001AD5 RID: 6869
		// (get) Token: 0x06004EE0 RID: 20192 RVA: 0x0013B09C File Offset: 0x0013929C
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x17001AD6 RID: 6870
		// (get) Token: 0x06004EE1 RID: 20193 RVA: 0x0013B0C0 File Offset: 0x001392C0
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x17001AD7 RID: 6871
		// (get) Token: 0x06004EE2 RID: 20194 RVA: 0x0013B0E4 File Offset: 0x001392E4
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x17001AD8 RID: 6872
		// (get) Token: 0x06004EE3 RID: 20195 RVA: 0x0013B108 File Offset: 0x00139308
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x17001AD9 RID: 6873
		// (get) Token: 0x06004EE4 RID: 20196 RVA: 0x0013B12C File Offset: 0x0013932C
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x17001ADA RID: 6874
		// (get) Token: 0x06004EE5 RID: 20197 RVA: 0x0013B150 File Offset: 0x00139350
		public static TableSchema.TableColumn IdChitietdonthuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17001ADB RID: 6875
		// (get) Token: 0x06004EE6 RID: 20198 RVA: 0x0013B174 File Offset: 0x00139374
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17001ADC RID: 6876
		// (get) Token: 0x06004EE7 RID: 20199 RVA: 0x0013B198 File Offset: 0x00139398
		public static TableSchema.TableColumn ChiDanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x17001ADD RID: 6877
		// (get) Token: 0x06004EE8 RID: 20200 RVA: 0x0013B1BC File Offset: 0x001393BC
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x17001ADE RID: 6878
		// (get) Token: 0x06004EE9 RID: 20201 RVA: 0x0013B1E0 File Offset: 0x001393E0
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x17001ADF RID: 6879
		// (get) Token: 0x06004EEA RID: 20202 RVA: 0x0013B204 File Offset: 0x00139404
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x17001AE0 RID: 6880
		// (get) Token: 0x06004EEB RID: 20203 RVA: 0x0013B228 File Offset: 0x00139428
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x17001AE1 RID: 6881
		// (get) Token: 0x06004EEC RID: 20204 RVA: 0x0013B24C File Offset: 0x0013944C
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x06004EED RID: 20205 RVA: 0x0013B270 File Offset: 0x00139470
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004EEE RID: 20206 RVA: 0x0013B288 File Offset: 0x00139488
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004EEF RID: 20207 RVA: 0x0013B2A0 File Offset: 0x001394A0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004EF0 RID: 20208 RVA: 0x0013B2A8 File Offset: 0x001394A8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004EF1 RID: 20209 RVA: 0x0013B2B1 File Offset: 0x001394B1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004EF2 RID: 20210 RVA: 0x0013B2BA File Offset: 0x001394BA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004EF3 RID: 20211 RVA: 0x0013B2C4 File Offset: 0x001394C4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004EF4 RID: 20212 RVA: 0x0013B2DC File Offset: 0x001394DC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004EF5 RID: 20213 RVA: 0x0013B2F4 File Offset: 0x001394F4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004EF6 RID: 20214 RVA: 0x0013B30C File Offset: 0x0013950C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004EF7 RID: 20215 RVA: 0x0013B324 File Offset: 0x00139524
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004EF8 RID: 20216 RVA: 0x0013B33C File Offset: 0x0013953C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004EF9 RID: 20217 RVA: 0x0013B353 File Offset: 0x00139553
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004EFA RID: 20218 RVA: 0x0013B35B File Offset: 0x0013955B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004EFB RID: 20219 RVA: 0x0013B363 File Offset: 0x00139563
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004EFC RID: 20220 RVA: 0x0013B36C File Offset: 0x0013956C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004EFD RID: 20221 RVA: 0x0013B384 File Offset: 0x00139584
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004EFE RID: 20222 RVA: 0x0013B39C File Offset: 0x0013959C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004EFF RID: 20223 RVA: 0x0013B3B4 File Offset: 0x001395B4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004F00 RID: 20224 RVA: 0x0013B3CB File Offset: 0x001395CB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004F01 RID: 20225 RVA: 0x0013B3D8 File Offset: 0x001395D8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004F02 RID: 20226 RVA: 0x0013B3F0 File Offset: 0x001395F0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004F03 RID: 20227 RVA: 0x0013B408 File Offset: 0x00139608
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004F04 RID: 20228 RVA: 0x0013B420 File Offset: 0x00139620
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004F05 RID: 20229 RVA: 0x0013B438 File Offset: 0x00139638
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004F06 RID: 20230 RVA: 0x0013B450 File Offset: 0x00139650
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004F07 RID: 20231 RVA: 0x0013B45C File Offset: 0x0013965C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004F08 RID: 20232 RVA: 0x0013B473 File Offset: 0x00139673
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004F09 RID: 20233 RVA: 0x0013B47C File Offset: 0x0013967C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004F0A RID: 20234 RVA: 0x0013B488 File Offset: 0x00139688
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004F0B RID: 20235 RVA: 0x0013B49F File Offset: 0x0013969F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004F0C RID: 20236 RVA: 0x0013B4A7 File Offset: 0x001396A7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004F0D RID: 20237 RVA: 0x0013B4AF File Offset: 0x001396AF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004F0E RID: 20238 RVA: 0x0013B4B8 File Offset: 0x001396B8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004F0F RID: 20239 RVA: 0x0013B4CF File Offset: 0x001396CF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004F10 RID: 20240 RVA: 0x0013B4D8 File Offset: 0x001396D8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004F11 RID: 20241 RVA: 0x0013B4EF File Offset: 0x001396EF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004F12 RID: 20242 RVA: 0x0013B4F8 File Offset: 0x001396F8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004F13 RID: 20243 RVA: 0x0013B510 File Offset: 0x00139710
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004F14 RID: 20244 RVA: 0x0013B528 File Offset: 0x00139728
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200027C RID: 636
		public struct Columns
		{
			// Token: 0x04000E72 RID: 3698
			public static string IdPhieuChitiet = "id_phieu_chitiet";

			// Token: 0x04000E73 RID: 3699
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000E74 RID: 3700
			public static string IdKho = "id_kho";

			// Token: 0x04000E75 RID: 3701
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000E76 RID: 3702
			public static string SoLuong = "so_luong";

			// Token: 0x04000E77 RID: 3703
			public static string DonGia = "don_gia";

			// Token: 0x04000E78 RID: 3704
			public static string GiaNhap = "gia_nhap";

			// Token: 0x04000E79 RID: 3705
			public static string GiaBan = "gia_ban";

			// Token: 0x04000E7A RID: 3706
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000E7B RID: 3707
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000E7C RID: 3708
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000E7D RID: 3709
			public static string SoLo = "so_lo";

			// Token: 0x04000E7E RID: 3710
			public static string Vat = "vat";

			// Token: 0x04000E7F RID: 3711
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000E80 RID: 3712
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x04000E81 RID: 3713
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000E82 RID: 3714
			public static string ChiDan = "chi_dan";

			// Token: 0x04000E83 RID: 3715
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000E84 RID: 3716
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04000E85 RID: 3717
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04000E86 RID: 3718
			public static string SoDky = "so_dky";

			// Token: 0x04000E87 RID: 3719
			public static string SoQdinhthau = "so_qdinhthau";
		}
	}
}
