using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D7 RID: 215
	[Serializable]
	public class KcbQm : ActiveRecord<KcbQm>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001C17 RID: 7191 RVA: 0x0006B3DC File Offset: 0x000695DC
		public KcbQm()
		{
			KcbQm.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x0006B3FB File Offset: 0x000695FB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x0006B408 File Offset: 0x00069608
		public KcbQm(bool useDatabaseDefaults)
		{
			KcbQm.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x0006B43A File Offset: 0x0006963A
		public KcbQm(object keyID)
		{
			KcbQm.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x0006B45A File Offset: 0x0006965A
		public KcbQm(string columnName, object columnValue)
		{
			KcbQm.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x0006B47B File Offset: 0x0006967B
		protected static void SetSQLProps()
		{
			KcbQm.GetTableSchema();
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x0006B484 File Offset: 0x00069684
		public static Query CreateQuery()
		{
			return new Query(KcbQm.Schema);
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06001C1E RID: 7198 RVA: 0x0006B4A0 File Offset: 0x000696A0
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

		// Token: 0x06001C1F RID: 7199 RVA: 0x0006B4CC File Offset: 0x000696CC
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

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06001C20 RID: 7200 RVA: 0x0006BD64 File Offset: 0x00069F64
		// (set) Token: 0x06001C21 RID: 7201 RVA: 0x0006BD81 File Offset: 0x00069F81
		[XmlAttribute("Id")]
		[Bindable(true)]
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

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x0006BD98 File Offset: 0x00069F98
		// (set) Token: 0x06001C23 RID: 7203 RVA: 0x0006BDB5 File Offset: 0x00069FB5
		[Bindable(true)]
		[XmlAttribute("SoQms")]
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

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06001C24 RID: 7204 RVA: 0x0006BDCC File Offset: 0x00069FCC
		// (set) Token: 0x06001C25 RID: 7205 RVA: 0x0006BDE9 File Offset: 0x00069FE9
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

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06001C26 RID: 7206 RVA: 0x0006BE00 File Offset: 0x0006A000
		// (set) Token: 0x06001C27 RID: 7207 RVA: 0x0006BE1D File Offset: 0x0006A01D
		[Bindable(true)]
		[XmlAttribute("UuTien")]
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

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06001C28 RID: 7208 RVA: 0x0006BE34 File Offset: 0x0006A034
		// (set) Token: 0x06001C29 RID: 7209 RVA: 0x0006BE51 File Offset: 0x0006A051
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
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

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06001C2A RID: 7210 RVA: 0x0006BE68 File Offset: 0x0006A068
		// (set) Token: 0x06001C2B RID: 7211 RVA: 0x0006BE85 File Offset: 0x0006A085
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

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06001C2C RID: 7212 RVA: 0x0006BE98 File Offset: 0x0006A098
		// (set) Token: 0x06001C2D RID: 7213 RVA: 0x0006BEB5 File Offset: 0x0006A0B5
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

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06001C2E RID: 7214 RVA: 0x0006BEC8 File Offset: 0x0006A0C8
		// (set) Token: 0x06001C2F RID: 7215 RVA: 0x0006BEE5 File Offset: 0x0006A0E5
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

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06001C30 RID: 7216 RVA: 0x0006BEF8 File Offset: 0x0006A0F8
		// (set) Token: 0x06001C31 RID: 7217 RVA: 0x0006BF15 File Offset: 0x0006A115
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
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

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06001C32 RID: 7218 RVA: 0x0006BF2C File Offset: 0x0006A12C
		// (set) Token: 0x06001C33 RID: 7219 RVA: 0x0006BF49 File Offset: 0x0006A149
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

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06001C34 RID: 7220 RVA: 0x0006BF60 File Offset: 0x0006A160
		// (set) Token: 0x06001C35 RID: 7221 RVA: 0x0006BF7D File Offset: 0x0006A17D
		[XmlAttribute("TrangthaiIn")]
		[Bindable(true)]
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

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06001C36 RID: 7222 RVA: 0x0006BF94 File Offset: 0x0006A194
		// (set) Token: 0x06001C37 RID: 7223 RVA: 0x0006BFB1 File Offset: 0x0006A1B1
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

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06001C38 RID: 7224 RVA: 0x0006BFC4 File Offset: 0x0006A1C4
		// (set) Token: 0x06001C39 RID: 7225 RVA: 0x0006BFE1 File Offset: 0x0006A1E1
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

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06001C3A RID: 7226 RVA: 0x0006BFF8 File Offset: 0x0006A1F8
		// (set) Token: 0x06001C3B RID: 7227 RVA: 0x0006C015 File Offset: 0x0006A215
		[Bindable(true)]
		[XmlAttribute("IdPhongkham")]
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

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06001C3C RID: 7228 RVA: 0x0006C02C File Offset: 0x0006A22C
		// (set) Token: 0x06001C3D RID: 7229 RVA: 0x0006C049 File Offset: 0x0006A249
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

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06001C3E RID: 7230 RVA: 0x0006C060 File Offset: 0x0006A260
		// (set) Token: 0x06001C3F RID: 7231 RVA: 0x0006C07D File Offset: 0x0006A27D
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

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06001C40 RID: 7232 RVA: 0x0006C094 File Offset: 0x0006A294
		// (set) Token: 0x06001C41 RID: 7233 RVA: 0x0006C0B1 File Offset: 0x0006A2B1
		[Bindable(true)]
		[XmlAttribute("IdDichvukcb")]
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

		// Token: 0x06001C42 RID: 7234 RVA: 0x0006C0C8 File Offset: 0x0006A2C8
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

		// Token: 0x06001C43 RID: 7235 RVA: 0x0006C1A8 File Offset: 0x0006A3A8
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

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06001C44 RID: 7236 RVA: 0x0006C298 File Offset: 0x0006A498
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbQm.Schema.Columns[0];
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x0006C2BC File Offset: 0x0006A4BC
		public static TableSchema.TableColumn SoQmsColumn
		{
			get
			{
				return KcbQm.Schema.Columns[1];
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06001C46 RID: 7238 RVA: 0x0006C2E0 File Offset: 0x0006A4E0
		public static TableSchema.TableColumn LoaiQmsColumn
		{
			get
			{
				return KcbQm.Schema.Columns[2];
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06001C47 RID: 7239 RVA: 0x0006C304 File Offset: 0x0006A504
		public static TableSchema.TableColumn UuTienColumn
		{
			get
			{
				return KcbQm.Schema.Columns[3];
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06001C48 RID: 7240 RVA: 0x0006C328 File Offset: 0x0006A528
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbQm.Schema.Columns[4];
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06001C49 RID: 7241 RVA: 0x0006C34C File Offset: 0x0006A54C
		public static TableSchema.TableColumn MaLankhamColumn
		{
			get
			{
				return KcbQm.Schema.Columns[5];
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06001C4A RID: 7242 RVA: 0x0006C370 File Offset: 0x0006A570
		public static TableSchema.TableColumn MaKhoakcbColumn
		{
			get
			{
				return KcbQm.Schema.Columns[6];
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06001C4B RID: 7243 RVA: 0x0006C394 File Offset: 0x0006A594
		public static TableSchema.TableColumn MaQuayColumn
		{
			get
			{
				return KcbQm.Schema.Columns[7];
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06001C4C RID: 7244 RVA: 0x0006C3B8 File Offset: 0x0006A5B8
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbQm.Schema.Columns[8];
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06001C4D RID: 7245 RVA: 0x0006C3DC File Offset: 0x0006A5DC
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbQm.Schema.Columns[9];
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06001C4E RID: 7246 RVA: 0x0006C400 File Offset: 0x0006A600
		public static TableSchema.TableColumn TrangthaiInColumn
		{
			get
			{
				return KcbQm.Schema.Columns[10];
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06001C4F RID: 7247 RVA: 0x0006C424 File Offset: 0x0006A624
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbQm.Schema.Columns[11];
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06001C50 RID: 7248 RVA: 0x0006C448 File Offset: 0x0006A648
		public static TableSchema.TableColumn IdKhoakcbColumn
		{
			get
			{
				return KcbQm.Schema.Columns[12];
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06001C51 RID: 7249 RVA: 0x0006C46C File Offset: 0x0006A66C
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return KcbQm.Schema.Columns[13];
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06001C52 RID: 7250 RVA: 0x0006C490 File Offset: 0x0006A690
		public static TableSchema.TableColumn IdKieukhamColumn
		{
			get
			{
				return KcbQm.Schema.Columns[14];
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06001C53 RID: 7251 RVA: 0x0006C4B4 File Offset: 0x0006A6B4
		public static TableSchema.TableColumn SttKhamColumn
		{
			get
			{
				return KcbQm.Schema.Columns[15];
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06001C54 RID: 7252 RVA: 0x0006C4D8 File Offset: 0x0006A6D8
		public static TableSchema.TableColumn IdDichvukcbColumn
		{
			get
			{
				return KcbQm.Schema.Columns[16];
			}
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x0006C4FC File Offset: 0x0006A6FC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x0006C514 File Offset: 0x0006A714
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x0006C52C File Offset: 0x0006A72C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x0006C534 File Offset: 0x0006A734
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x0006C53D File Offset: 0x0006A73D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x0006C546 File Offset: 0x0006A746
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x0006C550 File Offset: 0x0006A750
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x0006C568 File Offset: 0x0006A768
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x0006C580 File Offset: 0x0006A780
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x0006C598 File Offset: 0x0006A798
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x0006C5B0 File Offset: 0x0006A7B0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x0006C5C8 File Offset: 0x0006A7C8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x0006C5DF File Offset: 0x0006A7DF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x0006C5E7 File Offset: 0x0006A7E7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x0006C5EF File Offset: 0x0006A7EF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x0006C5F8 File Offset: 0x0006A7F8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x0006C610 File Offset: 0x0006A810
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x0006C628 File Offset: 0x0006A828
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x0006C640 File Offset: 0x0006A840
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x0006C657 File Offset: 0x0006A857
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x0006C664 File Offset: 0x0006A864
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x0006C67C File Offset: 0x0006A87C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x0006C694 File Offset: 0x0006A894
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x0006C6AC File Offset: 0x0006A8AC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x0006C6C4 File Offset: 0x0006A8C4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x0006C6DC File Offset: 0x0006A8DC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x0006C6E8 File Offset: 0x0006A8E8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x0006C6FF File Offset: 0x0006A8FF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x0006C708 File Offset: 0x0006A908
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x0006C714 File Offset: 0x0006A914
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x0006C72B File Offset: 0x0006A92B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x0006C733 File Offset: 0x0006A933
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x0006C73B File Offset: 0x0006A93B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x0006C744 File Offset: 0x0006A944
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x0006C75B File Offset: 0x0006A95B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x0006C764 File Offset: 0x0006A964
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x0006C77B File Offset: 0x0006A97B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x0006C784 File Offset: 0x0006A984
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x0006C79C File Offset: 0x0006A99C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x0006C7B4 File Offset: 0x0006A9B4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000D8 RID: 216
		public struct Columns
		{
			// Token: 0x04000605 RID: 1541
			public static string Id = "id";

			// Token: 0x04000606 RID: 1542
			public static string SoQms = "so_qms";

			// Token: 0x04000607 RID: 1543
			public static string LoaiQms = "loai_qms";

			// Token: 0x04000608 RID: 1544
			public static string UuTien = "uu_tien";

			// Token: 0x04000609 RID: 1545
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400060A RID: 1546
			public static string MaLankham = "ma_lankham";

			// Token: 0x0400060B RID: 1547
			public static string MaKhoakcb = "ma_khoakcb";

			// Token: 0x0400060C RID: 1548
			public static string MaQuay = "ma_quay";

			// Token: 0x0400060D RID: 1549
			public static string TrangThai = "trang_thai";

			// Token: 0x0400060E RID: 1550
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400060F RID: 1551
			public static string TrangthaiIn = "trangthai_in";

			// Token: 0x04000610 RID: 1552
			public static string MaDoituongKcb = "ma_doituongKcb";

			// Token: 0x04000611 RID: 1553
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x04000612 RID: 1554
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x04000613 RID: 1555
			public static string IdKieukham = "id_kieukham";

			// Token: 0x04000614 RID: 1556
			public static string SttKham = "stt_kham";

			// Token: 0x04000615 RID: 1557
			public static string IdDichvukcb = "id_dichvukcb";
		}
	}
}
