using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000214 RID: 532
	[Serializable]
	public class VDmucDichvukcb : ReadOnlyRecord<VDmucDichvukcb>, IReadOnlyRecord
	{
		// Token: 0x06003EB4 RID: 16052 RVA: 0x000F32EE File Offset: 0x000F14EE
		protected static void SetSQLProps()
		{
			VDmucDichvukcb.GetTableSchema();
		}

		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x06003EB5 RID: 16053 RVA: 0x000F32F8 File Offset: 0x000F14F8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VDmucDichvukcb>.BaseSchema == null)
				{
					VDmucDichvukcb.SetSQLProps();
				}
				return RecordBase<VDmucDichvukcb>.BaseSchema;
			}
		}

		// Token: 0x06003EB6 RID: 16054 RVA: 0x000F3328 File Offset: 0x000F1528
		private static void GetTableSchema()
		{
			if (!RecordBase<VDmucDichvukcb>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_dmuc_dichvukcb", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_dichvukcb";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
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
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ten_bacsi";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 100;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = false;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ten_khoa";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 100;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = false;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ten_phong";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 100;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = false;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "ten_kieukham";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 100;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ten_doituong_kcb";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 100;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = false;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				RecordBase<VDmucDichvukcb>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_dichvukcb", table);
			}
		}

		// Token: 0x06003EB7 RID: 16055 RVA: 0x000F3D2C File Offset: 0x000F1F2C
		public static Query CreateQuery()
		{
			return new Query(VDmucDichvukcb.Schema);
		}

		// Token: 0x06003EB8 RID: 16056 RVA: 0x000F3D48 File Offset: 0x000F1F48
		public VDmucDichvukcb()
		{
			VDmucDichvukcb.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003EB9 RID: 16057 RVA: 0x000F3D68 File Offset: 0x000F1F68
		public VDmucDichvukcb(bool useDatabaseDefaults)
		{
			VDmucDichvukcb.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003EBA RID: 16058 RVA: 0x000F3D9C File Offset: 0x000F1F9C
		public VDmucDichvukcb(object keyID)
		{
			VDmucDichvukcb.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003EBB RID: 16059 RVA: 0x000F3DB5 File Offset: 0x000F1FB5
		public VDmucDichvukcb(string columnName, object columnValue)
		{
			VDmucDichvukcb.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x06003EBC RID: 16060 RVA: 0x000F3DD0 File Offset: 0x000F1FD0
		// (set) Token: 0x06003EBD RID: 16061 RVA: 0x000F3DED File Offset: 0x000F1FED
		[XmlAttribute("IdDichvukcb")]
		[Bindable(true)]
		public int IdDichvukcb
		{
			get
			{
				return this.GetColumnValue<int>("id_dichvukcb");
			}
			set
			{
				base.SetColumnValue("id_dichvukcb", value);
			}
		}

		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x06003EBE RID: 16062 RVA: 0x000F3E04 File Offset: 0x000F2004
		// (set) Token: 0x06003EBF RID: 16063 RVA: 0x000F3E21 File Offset: 0x000F2021
		[Bindable(true)]
		[XmlAttribute("MaDichvukcb")]
		public string MaDichvukcb
		{
			get
			{
				return this.GetColumnValue<string>("ma_dichvukcb");
			}
			set
			{
				base.SetColumnValue("ma_dichvukcb", value);
			}
		}

		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x06003EC0 RID: 16064 RVA: 0x000F3E34 File Offset: 0x000F2034
		// (set) Token: 0x06003EC1 RID: 16065 RVA: 0x000F3E51 File Offset: 0x000F2051
		[Bindable(true)]
		[XmlAttribute("TenDichvukcb")]
		public string TenDichvukcb
		{
			get
			{
				return this.GetColumnValue<string>("ten_dichvukcb");
			}
			set
			{
				base.SetColumnValue("ten_dichvukcb", value);
			}
		}

		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x06003EC2 RID: 16066 RVA: 0x000F3E64 File Offset: 0x000F2064
		// (set) Token: 0x06003EC3 RID: 16067 RVA: 0x000F3E81 File Offset: 0x000F2081
		[Bindable(true)]
		[XmlAttribute("IdKieukham")]
		public short IdKieukham
		{
			get
			{
				return this.GetColumnValue<short>("id_kieukham");
			}
			set
			{
				base.SetColumnValue("id_kieukham", value);
			}
		}

		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x06003EC4 RID: 16068 RVA: 0x000F3E98 File Offset: 0x000F2098
		// (set) Token: 0x06003EC5 RID: 16069 RVA: 0x000F3EB5 File Offset: 0x000F20B5
		[XmlAttribute("IdKhoaphong")]
		[Bindable(true)]
		public short IdKhoaphong
		{
			get
			{
				return this.GetColumnValue<short>("id_khoaphong");
			}
			set
			{
				base.SetColumnValue("id_khoaphong", value);
			}
		}

		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x06003EC6 RID: 16070 RVA: 0x000F3ECC File Offset: 0x000F20CC
		// (set) Token: 0x06003EC7 RID: 16071 RVA: 0x000F3EE9 File Offset: 0x000F20E9
		[XmlAttribute("IdBacsy")]
		[Bindable(true)]
		public short IdBacsy
		{
			get
			{
				return this.GetColumnValue<short>("id_bacsy");
			}
			set
			{
				base.SetColumnValue("id_bacsy", value);
			}
		}

		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x06003EC8 RID: 16072 RVA: 0x000F3F00 File Offset: 0x000F2100
		// (set) Token: 0x06003EC9 RID: 16073 RVA: 0x000F3F1D File Offset: 0x000F211D
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short IdDoituongKcb
		{
			get
			{
				return this.GetColumnValue<short>("id_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_doituong_kcb", value);
			}
		}

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x06003ECA RID: 16074 RVA: 0x000F3F34 File Offset: 0x000F2134
		// (set) Token: 0x06003ECB RID: 16075 RVA: 0x000F3F51 File Offset: 0x000F2151
		[XmlAttribute("IdPhongkham")]
		[Bindable(true)]
		public short IdPhongkham
		{
			get
			{
				return this.GetColumnValue<short>("id_phongkham");
			}
			set
			{
				base.SetColumnValue("id_phongkham", value);
			}
		}

		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x06003ECC RID: 16076 RVA: 0x000F3F68 File Offset: 0x000F2168
		// (set) Token: 0x06003ECD RID: 16077 RVA: 0x000F3F85 File Offset: 0x000F2185
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return this.GetColumnValue<decimal>("don_gia");
			}
			set
			{
				base.SetColumnValue("don_gia", value);
			}
		}

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x06003ECE RID: 16078 RVA: 0x000F3F9C File Offset: 0x000F219C
		// (set) Token: 0x06003ECF RID: 16079 RVA: 0x000F3FB9 File Offset: 0x000F21B9
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_dungtuyen");
			}
			set
			{
				base.SetColumnValue("phuthu_dungtuyen", value);
			}
		}

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x06003ED0 RID: 16080 RVA: 0x000F3FD0 File Offset: 0x000F21D0
		// (set) Token: 0x06003ED1 RID: 16081 RVA: 0x000F3FED File Offset: 0x000F21ED
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_traituyen");
			}
			set
			{
				base.SetColumnValue("phuthu_traituyen", value);
			}
		}

		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x06003ED2 RID: 16082 RVA: 0x000F4004 File Offset: 0x000F2204
		// (set) Token: 0x06003ED3 RID: 16083 RVA: 0x000F4021 File Offset: 0x000F2221
		[Bindable(true)]
		[XmlAttribute("DongiaNgoaigio")]
		public decimal? DongiaNgoaigio
		{
			get
			{
				return this.GetColumnValue<decimal?>("dongia_ngoaigio");
			}
			set
			{
				base.SetColumnValue("dongia_ngoaigio", value);
			}
		}

		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x06003ED4 RID: 16084 RVA: 0x000F4038 File Offset: 0x000F2238
		// (set) Token: 0x06003ED5 RID: 16085 RVA: 0x000F4055 File Offset: 0x000F2255
		[XmlAttribute("PhuthuNgoaigio")]
		[Bindable(true)]
		public decimal? PhuthuNgoaigio
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_ngoaigio");
			}
			set
			{
				base.SetColumnValue("phuthu_ngoaigio", value);
			}
		}

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x06003ED6 RID: 16086 RVA: 0x000F406C File Offset: 0x000F226C
		// (set) Token: 0x06003ED7 RID: 16087 RVA: 0x000F4089 File Offset: 0x000F2289
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ma_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ma_doituong_kcb", value);
			}
		}

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x06003ED8 RID: 16088 RVA: 0x000F409C File Offset: 0x000F229C
		// (set) Token: 0x06003ED9 RID: 16089 RVA: 0x000F40B9 File Offset: 0x000F22B9
		[XmlAttribute("IdPhikemtheo")]
		[Bindable(true)]
		public int? IdPhikemtheo
		{
			get
			{
				return this.GetColumnValue<int?>("id_phikemtheo");
			}
			set
			{
				base.SetColumnValue("id_phikemtheo", value);
			}
		}

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x06003EDA RID: 16090 RVA: 0x000F40D0 File Offset: 0x000F22D0
		// (set) Token: 0x06003EDB RID: 16091 RVA: 0x000F40ED File Offset: 0x000F22ED
		[Bindable(true)]
		[XmlAttribute("IdPhikemtheongoaigio")]
		public int? IdPhikemtheongoaigio
		{
			get
			{
				return this.GetColumnValue<int?>("id_phikemtheongoaigio");
			}
			set
			{
				base.SetColumnValue("id_phikemtheongoaigio", value);
			}
		}

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x06003EDC RID: 16092 RVA: 0x000F4104 File Offset: 0x000F2304
		// (set) Token: 0x06003EDD RID: 16093 RVA: 0x000F4121 File Offset: 0x000F2321
		[Bindable(true)]
		[XmlAttribute("NhomBaocao")]
		public string NhomBaocao
		{
			get
			{
				return this.GetColumnValue<string>("nhom_baocao");
			}
			set
			{
				base.SetColumnValue("nhom_baocao", value);
			}
		}

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x06003EDE RID: 16094 RVA: 0x000F4134 File Offset: 0x000F2334
		// (set) Token: 0x06003EDF RID: 16095 RVA: 0x000F4151 File Offset: 0x000F2351
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte? TuTuc
		{
			get
			{
				return this.GetColumnValue<byte?>("tu_tuc");
			}
			set
			{
				base.SetColumnValue("tu_tuc", value);
			}
		}

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x06003EE0 RID: 16096 RVA: 0x000F4168 File Offset: 0x000F2368
		// (set) Token: 0x06003EE1 RID: 16097 RVA: 0x000F4185 File Offset: 0x000F2385
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short? SttHthi
		{
			get
			{
				return this.GetColumnValue<short?>("stt_hthi");
			}
			set
			{
				base.SetColumnValue("stt_hthi", value);
			}
		}

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x06003EE2 RID: 16098 RVA: 0x000F419C File Offset: 0x000F239C
		// (set) Token: 0x06003EE3 RID: 16099 RVA: 0x000F41B9 File Offset: 0x000F23B9
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return this.GetColumnValue<string>("mota_them");
			}
			set
			{
				base.SetColumnValue("mota_them", value);
			}
		}

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x06003EE4 RID: 16100 RVA: 0x000F41CC File Offset: 0x000F23CC
		// (set) Token: 0x06003EE5 RID: 16101 RVA: 0x000F41E9 File Offset: 0x000F23E9
		[XmlAttribute("TenBacsi")]
		[Bindable(true)]
		public string TenBacsi
		{
			get
			{
				return this.GetColumnValue<string>("ten_bacsi");
			}
			set
			{
				base.SetColumnValue("ten_bacsi", value);
			}
		}

		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x06003EE6 RID: 16102 RVA: 0x000F41FC File Offset: 0x000F23FC
		// (set) Token: 0x06003EE7 RID: 16103 RVA: 0x000F4219 File Offset: 0x000F2419
		[XmlAttribute("TenKhoa")]
		[Bindable(true)]
		public string TenKhoa
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoa");
			}
			set
			{
				base.SetColumnValue("ten_khoa", value);
			}
		}

		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x06003EE8 RID: 16104 RVA: 0x000F422C File Offset: 0x000F242C
		// (set) Token: 0x06003EE9 RID: 16105 RVA: 0x000F4249 File Offset: 0x000F2449
		[XmlAttribute("TenPhong")]
		[Bindable(true)]
		public string TenPhong
		{
			get
			{
				return this.GetColumnValue<string>("ten_phong");
			}
			set
			{
				base.SetColumnValue("ten_phong", value);
			}
		}

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x06003EEA RID: 16106 RVA: 0x000F425C File Offset: 0x000F245C
		// (set) Token: 0x06003EEB RID: 16107 RVA: 0x000F4279 File Offset: 0x000F2479
		[Bindable(true)]
		[XmlAttribute("TenKieukham")]
		public string TenKieukham
		{
			get
			{
				return this.GetColumnValue<string>("ten_kieukham");
			}
			set
			{
				base.SetColumnValue("ten_kieukham", value);
			}
		}

		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x06003EEC RID: 16108 RVA: 0x000F428C File Offset: 0x000F248C
		// (set) Token: 0x06003EED RID: 16109 RVA: 0x000F42A9 File Offset: 0x000F24A9
		[XmlAttribute("TenDoituongKcb")]
		[Bindable(true)]
		public string TenDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ten_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ten_doituong_kcb", value);
			}
		}

		// Token: 0x06003EEE RID: 16110 RVA: 0x000F42BC File Offset: 0x000F24BC
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06003EEF RID: 16111 RVA: 0x000F42D8 File Offset: 0x000F24D8
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000215 RID: 533
		public struct Columns
		{
			// Token: 0x04000B71 RID: 2929
			public static string IdDichvukcb = "id_dichvukcb";

			// Token: 0x04000B72 RID: 2930
			public static string MaDichvukcb = "ma_dichvukcb";

			// Token: 0x04000B73 RID: 2931
			public static string TenDichvukcb = "ten_dichvukcb";

			// Token: 0x04000B74 RID: 2932
			public static string IdKieukham = "id_kieukham";

			// Token: 0x04000B75 RID: 2933
			public static string IdKhoaphong = "id_khoaphong";

			// Token: 0x04000B76 RID: 2934
			public static string IdBacsy = "id_bacsy";

			// Token: 0x04000B77 RID: 2935
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000B78 RID: 2936
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x04000B79 RID: 2937
			public static string DonGia = "don_gia";

			// Token: 0x04000B7A RID: 2938
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000B7B RID: 2939
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000B7C RID: 2940
			public static string DongiaNgoaigio = "dongia_ngoaigio";

			// Token: 0x04000B7D RID: 2941
			public static string PhuthuNgoaigio = "phuthu_ngoaigio";

			// Token: 0x04000B7E RID: 2942
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000B7F RID: 2943
			public static string IdPhikemtheo = "id_phikemtheo";

			// Token: 0x04000B80 RID: 2944
			public static string IdPhikemtheongoaigio = "id_phikemtheongoaigio";

			// Token: 0x04000B81 RID: 2945
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x04000B82 RID: 2946
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000B83 RID: 2947
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000B84 RID: 2948
			public static string MotaThem = "mota_them";

			// Token: 0x04000B85 RID: 2949
			public static string TenBacsi = "ten_bacsi";

			// Token: 0x04000B86 RID: 2950
			public static string TenKhoa = "ten_khoa";

			// Token: 0x04000B87 RID: 2951
			public static string TenPhong = "ten_phong";

			// Token: 0x04000B88 RID: 2952
			public static string TenKieukham = "ten_kieukham";

			// Token: 0x04000B89 RID: 2953
			public static string TenDoituongKcb = "ten_doituong_kcb";
		}
	}
}
