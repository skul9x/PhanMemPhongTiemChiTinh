using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200010F RID: 271
	[Serializable]
	public class KcbQm : ActiveRecord<KcbQm>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600249F RID: 9375 RVA: 0x0008C43C File Offset: 0x0008A63C
		public KcbQm()
		{
			KcbQm.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x0008C45B File Offset: 0x0008A65B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x0008C468 File Offset: 0x0008A668
		public KcbQm(bool useDatabaseDefaults)
		{
			KcbQm.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x0008C49A File Offset: 0x0008A69A
		public KcbQm(object keyID)
		{
			KcbQm.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x0008C4BA File Offset: 0x0008A6BA
		public KcbQm(string columnName, object columnValue)
		{
			KcbQm.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x0008C4DB File Offset: 0x0008A6DB
		protected static void SetSQLProps()
		{
			KcbQm.GetTableSchema();
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x0008C4E4 File Offset: 0x0008A6E4
		public static Query CreateQuery()
		{
			return new Query(KcbQm.Schema);
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x060024A6 RID: 9382 RVA: 0x0008C500 File Offset: 0x0008A700
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbQm>.BaseSchema == null)
				{
					KcbQm.SetSQLProps();
				}
				return RecordBase<KcbQm>.BaseSchema;
			}
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x0008C52C File Offset: 0x0008A72C
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbQm>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_qms", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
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
				tableColumn2.ColumnName = "so_qms";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "loai_qms";
				tableColumn3.DataType = DbType.Byte;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "((0))";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "uu_tien";
				tableColumn4.DataType = DbType.Byte;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_benhnhan";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "ma_lankham";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 10;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ma_khoakcb";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ma_quay";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 50;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "trang_thai";
				tableColumn9.DataType = DbType.Byte;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "((0))";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngay_tao";
				tableColumn10.DataType = DbType.DateTime;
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
				tableColumn11.ColumnName = "trangthai_in";
				tableColumn11.DataType = DbType.Boolean;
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
				tableColumn12.ColumnName = "ma_doituongKcb";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 30;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "id_khoakcb";
				tableColumn13.DataType = DbType.Int32;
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
				tableColumn14.ColumnName = "id_phongkham";
				tableColumn14.DataType = DbType.Int32;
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
				tableColumn15.ColumnName = "id_kieukham";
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
				tableColumn16.ColumnName = "stt_kham";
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
				tableColumn17.ColumnName = "id_dichvukcb";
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
				RecordBase<KcbQm>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_qms", table);
			}
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x060024A8 RID: 9384 RVA: 0x0008CDC4 File Offset: 0x0008AFC4
		// (set) Token: 0x060024A9 RID: 9385 RVA: 0x0008CDE1 File Offset: 0x0008AFE1
		[Bindable(true)]
		[XmlAttribute("Id")]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(KcbQm.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.Id, value);
			}
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x060024AA RID: 9386 RVA: 0x0008CDF8 File Offset: 0x0008AFF8
		// (set) Token: 0x060024AB RID: 9387 RVA: 0x0008CE15 File Offset: 0x0008B015
		[XmlAttribute("SoQms")]
		[Bindable(true)]
		public int? SoQms
		{
			get
			{
				return base.GetColumnValue<int?>(KcbQm.Columns.SoQms);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.SoQms, value);
			}
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x060024AC RID: 9388 RVA: 0x0008CE2C File Offset: 0x0008B02C
		// (set) Token: 0x060024AD RID: 9389 RVA: 0x0008CE49 File Offset: 0x0008B049
		[Bindable(true)]
		[XmlAttribute("LoaiQms")]
		public byte? LoaiQms
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbQm.Columns.LoaiQms);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.LoaiQms, value);
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x060024AE RID: 9390 RVA: 0x0008CE60 File Offset: 0x0008B060
		// (set) Token: 0x060024AF RID: 9391 RVA: 0x0008CE7D File Offset: 0x0008B07D
		[XmlAttribute("UuTien")]
		[Bindable(true)]
		public byte? UuTien
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbQm.Columns.UuTien);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.UuTien, value);
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x060024B0 RID: 9392 RVA: 0x0008CE94 File Offset: 0x0008B094
		// (set) Token: 0x060024B1 RID: 9393 RVA: 0x0008CEB1 File Offset: 0x0008B0B1
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public int? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<int?>(KcbQm.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x060024B2 RID: 9394 RVA: 0x0008CEC8 File Offset: 0x0008B0C8
		// (set) Token: 0x060024B3 RID: 9395 RVA: 0x0008CEE5 File Offset: 0x0008B0E5
		[XmlAttribute("MaLankham")]
		[Bindable(true)]
		public string MaLankham
		{
			get
			{
				return base.GetColumnValue<string>(KcbQm.Columns.MaLankham);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.MaLankham, value);
			}
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x060024B4 RID: 9396 RVA: 0x0008CEF8 File Offset: 0x0008B0F8
		// (set) Token: 0x060024B5 RID: 9397 RVA: 0x0008CF15 File Offset: 0x0008B115
		[Bindable(true)]
		[XmlAttribute("MaKhoakcb")]
		public string MaKhoakcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbQm.Columns.MaKhoakcb);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.MaKhoakcb, value);
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x060024B6 RID: 9398 RVA: 0x0008CF28 File Offset: 0x0008B128
		// (set) Token: 0x060024B7 RID: 9399 RVA: 0x0008CF45 File Offset: 0x0008B145
		[XmlAttribute("MaQuay")]
		[Bindable(true)]
		public string MaQuay
		{
			get
			{
				return base.GetColumnValue<string>(KcbQm.Columns.MaQuay);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.MaQuay, value);
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x060024B8 RID: 9400 RVA: 0x0008CF58 File Offset: 0x0008B158
		// (set) Token: 0x060024B9 RID: 9401 RVA: 0x0008CF75 File Offset: 0x0008B175
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbQm.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x060024BA RID: 9402 RVA: 0x0008CF8C File Offset: 0x0008B18C
		// (set) Token: 0x060024BB RID: 9403 RVA: 0x0008CFA9 File Offset: 0x0008B1A9
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbQm.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x060024BC RID: 9404 RVA: 0x0008CFC0 File Offset: 0x0008B1C0
		// (set) Token: 0x060024BD RID: 9405 RVA: 0x0008CFDD File Offset: 0x0008B1DD
		[Bindable(true)]
		[XmlAttribute("TrangthaiIn")]
		public bool? TrangthaiIn
		{
			get
			{
				return base.GetColumnValue<bool?>(KcbQm.Columns.TrangthaiIn);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.TrangthaiIn, value);
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x060024BE RID: 9406 RVA: 0x0008CFF4 File Offset: 0x0008B1F4
		// (set) Token: 0x060024BF RID: 9407 RVA: 0x0008D011 File Offset: 0x0008B211
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbQm.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x060024C0 RID: 9408 RVA: 0x0008D024 File Offset: 0x0008B224
		// (set) Token: 0x060024C1 RID: 9409 RVA: 0x0008D041 File Offset: 0x0008B241
		[XmlAttribute("IdKhoakcb")]
		[Bindable(true)]
		public int? IdKhoakcb
		{
			get
			{
				return base.GetColumnValue<int?>(KcbQm.Columns.IdKhoakcb);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.IdKhoakcb, value);
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x060024C2 RID: 9410 RVA: 0x0008D058 File Offset: 0x0008B258
		// (set) Token: 0x060024C3 RID: 9411 RVA: 0x0008D075 File Offset: 0x0008B275
		[XmlAttribute("IdPhongkham")]
		[Bindable(true)]
		public int? IdPhongkham
		{
			get
			{
				return base.GetColumnValue<int?>(KcbQm.Columns.IdPhongkham);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.IdPhongkham, value);
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x060024C4 RID: 9412 RVA: 0x0008D08C File Offset: 0x0008B28C
		// (set) Token: 0x060024C5 RID: 9413 RVA: 0x0008D0A9 File Offset: 0x0008B2A9
		[Bindable(true)]
		[XmlAttribute("IdKieukham")]
		public int? IdKieukham
		{
			get
			{
				return base.GetColumnValue<int?>(KcbQm.Columns.IdKieukham);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.IdKieukham, value);
			}
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x060024C6 RID: 9414 RVA: 0x0008D0C0 File Offset: 0x0008B2C0
		// (set) Token: 0x060024C7 RID: 9415 RVA: 0x0008D0DD File Offset: 0x0008B2DD
		[XmlAttribute("SttKham")]
		[Bindable(true)]
		public int? SttKham
		{
			get
			{
				return base.GetColumnValue<int?>(KcbQm.Columns.SttKham);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.SttKham, value);
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x060024C8 RID: 9416 RVA: 0x0008D0F4 File Offset: 0x0008B2F4
		// (set) Token: 0x060024C9 RID: 9417 RVA: 0x0008D111 File Offset: 0x0008B311
		[XmlAttribute("IdDichvukcb")]
		[Bindable(true)]
		public int? IdDichvukcb
		{
			get
			{
				return base.GetColumnValue<int?>(KcbQm.Columns.IdDichvukcb);
			}
			set
			{
				base.SetColumnValue(KcbQm.Columns.IdDichvukcb, value);
			}
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x0008D128 File Offset: 0x0008B328
		public static void Insert(int? varSoQms, byte? varLoaiQms, byte? varUuTien, int? varIdBenhnhan, string varMaLankham, string varMaKhoakcb, string varMaQuay, byte? varTrangThai, DateTime? varNgayTao, bool? varTrangthaiIn, string varMaDoituongKcb, int? varIdKhoakcb, int? varIdPhongkham, int? varIdKieukham, int? varSttKham, int? varIdDichvukcb)
		{
			KcbQm kcbQm = new KcbQm();
			kcbQm.SoQms = varSoQms;
			kcbQm.LoaiQms = varLoaiQms;
			kcbQm.UuTien = varUuTien;
			kcbQm.IdBenhnhan = varIdBenhnhan;
			kcbQm.MaLankham = varMaLankham;
			kcbQm.MaKhoakcb = varMaKhoakcb;
			kcbQm.MaQuay = varMaQuay;
			kcbQm.TrangThai = varTrangThai;
			kcbQm.NgayTao = varNgayTao;
			kcbQm.TrangthaiIn = varTrangthaiIn;
			kcbQm.MaDoituongKcb = varMaDoituongKcb;
			kcbQm.IdKhoakcb = varIdKhoakcb;
			kcbQm.IdPhongkham = varIdPhongkham;
			kcbQm.IdKieukham = varIdKieukham;
			kcbQm.SttKham = varSttKham;
			kcbQm.IdDichvukcb = varIdDichvukcb;
			if (HttpContext.Current != null)
			{
				kcbQm.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbQm.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x0008D208 File Offset: 0x0008B408
		public static void Update(int varId, int? varSoQms, byte? varLoaiQms, byte? varUuTien, int? varIdBenhnhan, string varMaLankham, string varMaKhoakcb, string varMaQuay, byte? varTrangThai, DateTime? varNgayTao, bool? varTrangthaiIn, string varMaDoituongKcb, int? varIdKhoakcb, int? varIdPhongkham, int? varIdKieukham, int? varSttKham, int? varIdDichvukcb)
		{
			KcbQm kcbQm = new KcbQm();
			kcbQm.Id = varId;
			kcbQm.SoQms = varSoQms;
			kcbQm.LoaiQms = varLoaiQms;
			kcbQm.UuTien = varUuTien;
			kcbQm.IdBenhnhan = varIdBenhnhan;
			kcbQm.MaLankham = varMaLankham;
			kcbQm.MaKhoakcb = varMaKhoakcb;
			kcbQm.MaQuay = varMaQuay;
			kcbQm.TrangThai = varTrangThai;
			kcbQm.NgayTao = varNgayTao;
			kcbQm.TrangthaiIn = varTrangthaiIn;
			kcbQm.MaDoituongKcb = varMaDoituongKcb;
			kcbQm.IdKhoakcb = varIdKhoakcb;
			kcbQm.IdPhongkham = varIdPhongkham;
			kcbQm.IdKieukham = varIdKieukham;
			kcbQm.SttKham = varSttKham;
			kcbQm.IdDichvukcb = varIdDichvukcb;
			kcbQm.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbQm.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbQm.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x060024CC RID: 9420 RVA: 0x0008D2F8 File Offset: 0x0008B4F8
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbQm.Schema.Columns[0];
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x060024CD RID: 9421 RVA: 0x0008D31C File Offset: 0x0008B51C
		public static TableSchema.TableColumn SoQmsColumn
		{
			get
			{
				return KcbQm.Schema.Columns[1];
			}
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x060024CE RID: 9422 RVA: 0x0008D340 File Offset: 0x0008B540
		public static TableSchema.TableColumn LoaiQmsColumn
		{
			get
			{
				return KcbQm.Schema.Columns[2];
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x060024CF RID: 9423 RVA: 0x0008D364 File Offset: 0x0008B564
		public static TableSchema.TableColumn UuTienColumn
		{
			get
			{
				return KcbQm.Schema.Columns[3];
			}
		}

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x060024D0 RID: 9424 RVA: 0x0008D388 File Offset: 0x0008B588
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbQm.Schema.Columns[4];
			}
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x060024D1 RID: 9425 RVA: 0x0008D3AC File Offset: 0x0008B5AC
		public static TableSchema.TableColumn MaLankhamColumn
		{
			get
			{
				return KcbQm.Schema.Columns[5];
			}
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x060024D2 RID: 9426 RVA: 0x0008D3D0 File Offset: 0x0008B5D0
		public static TableSchema.TableColumn MaKhoakcbColumn
		{
			get
			{
				return KcbQm.Schema.Columns[6];
			}
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x060024D3 RID: 9427 RVA: 0x0008D3F4 File Offset: 0x0008B5F4
		public static TableSchema.TableColumn MaQuayColumn
		{
			get
			{
				return KcbQm.Schema.Columns[7];
			}
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x060024D4 RID: 9428 RVA: 0x0008D418 File Offset: 0x0008B618
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbQm.Schema.Columns[8];
			}
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x060024D5 RID: 9429 RVA: 0x0008D43C File Offset: 0x0008B63C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbQm.Schema.Columns[9];
			}
		}

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x060024D6 RID: 9430 RVA: 0x0008D460 File Offset: 0x0008B660
		public static TableSchema.TableColumn TrangthaiInColumn
		{
			get
			{
				return KcbQm.Schema.Columns[10];
			}
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x060024D7 RID: 9431 RVA: 0x0008D484 File Offset: 0x0008B684
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbQm.Schema.Columns[11];
			}
		}

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x060024D8 RID: 9432 RVA: 0x0008D4A8 File Offset: 0x0008B6A8
		public static TableSchema.TableColumn IdKhoakcbColumn
		{
			get
			{
				return KcbQm.Schema.Columns[12];
			}
		}

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x060024D9 RID: 9433 RVA: 0x0008D4CC File Offset: 0x0008B6CC
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return KcbQm.Schema.Columns[13];
			}
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x060024DA RID: 9434 RVA: 0x0008D4F0 File Offset: 0x0008B6F0
		public static TableSchema.TableColumn IdKieukhamColumn
		{
			get
			{
				return KcbQm.Schema.Columns[14];
			}
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x060024DB RID: 9435 RVA: 0x0008D514 File Offset: 0x0008B714
		public static TableSchema.TableColumn SttKhamColumn
		{
			get
			{
				return KcbQm.Schema.Columns[15];
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x060024DC RID: 9436 RVA: 0x0008D538 File Offset: 0x0008B738
		public static TableSchema.TableColumn IdDichvukcbColumn
		{
			get
			{
				return KcbQm.Schema.Columns[16];
			}
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x0008D55C File Offset: 0x0008B75C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x0008D574 File Offset: 0x0008B774
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x0008D58C File Offset: 0x0008B78C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x0008D594 File Offset: 0x0008B794
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x0008D59D File Offset: 0x0008B79D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x0008D5A6 File Offset: 0x0008B7A6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x0008D5B0 File Offset: 0x0008B7B0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x0008D5C8 File Offset: 0x0008B7C8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x0008D5E0 File Offset: 0x0008B7E0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x0008D5F8 File Offset: 0x0008B7F8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x0008D610 File Offset: 0x0008B810
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x0008D628 File Offset: 0x0008B828
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x0008D63F File Offset: 0x0008B83F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x0008D647 File Offset: 0x0008B847
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x0008D64F File Offset: 0x0008B84F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x0008D658 File Offset: 0x0008B858
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x0008D670 File Offset: 0x0008B870
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x0008D688 File Offset: 0x0008B888
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x0008D6A0 File Offset: 0x0008B8A0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x0008D6B7 File Offset: 0x0008B8B7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x0008D6C4 File Offset: 0x0008B8C4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x0008D6DC File Offset: 0x0008B8DC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x0008D6F4 File Offset: 0x0008B8F4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x0008D70C File Offset: 0x0008B90C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x0008D724 File Offset: 0x0008B924
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x0008D73C File Offset: 0x0008B93C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x0008D748 File Offset: 0x0008B948
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x0008D75F File Offset: 0x0008B95F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x0008D768 File Offset: 0x0008B968
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060024FA RID: 9466 RVA: 0x0008D774 File Offset: 0x0008B974
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x0008D78B File Offset: 0x0008B98B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x0008D793 File Offset: 0x0008B993
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x0008D79B File Offset: 0x0008B99B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x0008D7A4 File Offset: 0x0008B9A4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x0008D7BB File Offset: 0x0008B9BB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x0008D7C4 File Offset: 0x0008B9C4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x0008D7DB File Offset: 0x0008B9DB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002502 RID: 9474 RVA: 0x0008D7E4 File Offset: 0x0008B9E4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x0008D7FC File Offset: 0x0008B9FC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x0008D814 File Offset: 0x0008BA14
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000110 RID: 272
		public struct Columns
		{
			// Token: 0x040007F7 RID: 2039
			public static string Id = "id";

			// Token: 0x040007F8 RID: 2040
			public static string SoQms = "so_qms";

			// Token: 0x040007F9 RID: 2041
			public static string LoaiQms = "loai_qms";

			// Token: 0x040007FA RID: 2042
			public static string UuTien = "uu_tien";

			// Token: 0x040007FB RID: 2043
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040007FC RID: 2044
			public static string MaLankham = "ma_lankham";

			// Token: 0x040007FD RID: 2045
			public static string MaKhoakcb = "ma_khoakcb";

			// Token: 0x040007FE RID: 2046
			public static string MaQuay = "ma_quay";

			// Token: 0x040007FF RID: 2047
			public static string TrangThai = "trang_thai";

			// Token: 0x04000800 RID: 2048
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000801 RID: 2049
			public static string TrangthaiIn = "trangthai_in";

			// Token: 0x04000802 RID: 2050
			public static string MaDoituongKcb = "ma_doituongKcb";

			// Token: 0x04000803 RID: 2051
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x04000804 RID: 2052
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x04000805 RID: 2053
			public static string IdKieukham = "id_kieukham";

			// Token: 0x04000806 RID: 2054
			public static string SttKham = "stt_kham";

			// Token: 0x04000807 RID: 2055
			public static string IdDichvukcb = "id_dichvukcb";
		}
	}
}
