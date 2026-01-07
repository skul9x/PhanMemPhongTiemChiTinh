using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001EE RID: 494
	[DataObject]
	public class TThethuocController
	{
		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x06003A67 RID: 14951 RVA: 0x000E2598 File Offset: 0x000E0798
		protected string UserName
		{
			get
			{
				if (this.userName.Length == 0)
				{
					if (HttpContext.Current != null)
					{
						this.userName = HttpContext.Current.User.Identity.Name;
					}
					else
					{
						this.userName = Thread.CurrentPrincipal.Identity.Name;
					}
				}
				return this.userName;
			}
		}

		// Token: 0x06003A68 RID: 14952 RVA: 0x000E2608 File Offset: 0x000E0808
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TThethuocCollection FetchAll()
		{
			TThethuocCollection tthethuocCollection = new TThethuocCollection();
			Query query = new Query(TThethuoc.Schema);
			tthethuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tthethuocCollection;
		}

		// Token: 0x06003A69 RID: 14953 RVA: 0x000E263C File Offset: 0x000E083C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThethuocCollection FetchByID(object IdThuoc)
		{
			return new TThethuocCollection().Where("id_thuoc", IdThuoc).Load();
		}

		// Token: 0x06003A6A RID: 14954 RVA: 0x000E2668 File Offset: 0x000E0868
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThethuocCollection FetchByQuery(Query qry)
		{
			TThethuocCollection tthethuocCollection = new TThethuocCollection();
			tthethuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tthethuocCollection;
		}

		// Token: 0x06003A6B RID: 14955 RVA: 0x000E2690 File Offset: 0x000E0890
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThuoc)
		{
			return ActiveRecord<TThethuoc>.Delete(IdThuoc) == 1;
		}

		// Token: 0x06003A6C RID: 14956 RVA: 0x000E26AC File Offset: 0x000E08AC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThuoc)
		{
			return ActiveRecord<TThethuoc>.Destroy(IdThuoc) == 1;
		}

		// Token: 0x06003A6D RID: 14957 RVA: 0x000E26C8 File Offset: 0x000E08C8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long IdThuoc, short IdKho, DateTime NgayHethan, decimal DonGia, DateTime Ngay)
		{
			Query query = new Query(TThethuoc.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdThuoc", IdThuoc).AND("IdKho", IdKho).AND("NgayHethan", NgayHethan).AND("DonGia", DonGia).AND("Ngay", Ngay);
			query.Execute();
			return true;
		}

		// Token: 0x06003A6E RID: 14958 RVA: 0x000E274C File Offset: 0x000E094C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdThuoc, short IdKho, DateTime NgayHethan, decimal DonGia, DateTime Ngay, int TonDaungay, int Nhap, int Xuat, int? Nhapchot, int? Xuatchot)
		{
			new TThethuoc
			{
				IdThuoc = IdThuoc,
				IdKho = IdKho,
				NgayHethan = NgayHethan,
				DonGia = DonGia,
				Ngay = Ngay,
				TonDaungay = TonDaungay,
				Nhap = Nhap,
				Xuat = Xuat,
				Nhapchot = Nhapchot,
				Xuatchot = Xuatchot
			}.Save(this.UserName);
		}

		// Token: 0x06003A6F RID: 14959 RVA: 0x000E27C4 File Offset: 0x000E09C4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdThuoc, short IdKho, DateTime NgayHethan, decimal DonGia, DateTime Ngay, int TonDaungay, int Nhap, int Xuat, int? Nhapchot, int? Xuatchot)
		{
			TThethuoc tthethuoc = new TThethuoc();
			tthethuoc.MarkOld();
			tthethuoc.IsLoaded = true;
			tthethuoc.IdThuoc = IdThuoc;
			tthethuoc.IdKho = IdKho;
			tthethuoc.NgayHethan = NgayHethan;
			tthethuoc.DonGia = DonGia;
			tthethuoc.Ngay = Ngay;
			tthethuoc.TonDaungay = TonDaungay;
			tthethuoc.Nhap = Nhap;
			tthethuoc.Xuat = Xuat;
			tthethuoc.Nhapchot = Nhapchot;
			tthethuoc.Xuatchot = Xuatchot;
			tthethuoc.Save(this.UserName);
		}

		// Token: 0x04000A58 RID: 2648
		private TThethuoc thisSchemaLoad = new TThethuoc();

		// Token: 0x04000A59 RID: 2649
		private string userName = string.Empty;
	}
}
