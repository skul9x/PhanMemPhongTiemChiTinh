using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000286 RID: 646
	[DataObject]
	public class TThethuocController
	{
		// Token: 0x17001B03 RID: 6915
		// (get) Token: 0x06004FC7 RID: 20423 RVA: 0x0013D7F4 File Offset: 0x0013B9F4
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

		// Token: 0x06004FC8 RID: 20424 RVA: 0x0013D864 File Offset: 0x0013BA64
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TThethuocCollection FetchAll()
		{
			TThethuocCollection tthethuocCollection = new TThethuocCollection();
			Query query = new Query(TThethuoc.Schema);
			tthethuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tthethuocCollection;
		}

		// Token: 0x06004FC9 RID: 20425 RVA: 0x0013D898 File Offset: 0x0013BA98
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThethuocCollection FetchByID(object IdThuoc)
		{
			return new TThethuocCollection().Where("id_thuoc", IdThuoc).Load();
		}

		// Token: 0x06004FCA RID: 20426 RVA: 0x0013D8C4 File Offset: 0x0013BAC4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThethuocCollection FetchByQuery(Query qry)
		{
			TThethuocCollection tthethuocCollection = new TThethuocCollection();
			tthethuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tthethuocCollection;
		}

		// Token: 0x06004FCB RID: 20427 RVA: 0x0013D8EC File Offset: 0x0013BAEC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThuoc)
		{
			return ActiveRecord<TThethuoc>.Delete(IdThuoc) == 1;
		}

		// Token: 0x06004FCC RID: 20428 RVA: 0x0013D908 File Offset: 0x0013BB08
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThuoc)
		{
			return ActiveRecord<TThethuoc>.Destroy(IdThuoc) == 1;
		}

		// Token: 0x06004FCD RID: 20429 RVA: 0x0013D924 File Offset: 0x0013BB24
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long IdThuoc, short IdKho, DateTime NgayHethan, decimal DonGia, DateTime Ngay)
		{
			Query query = new Query(TThethuoc.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdThuoc", IdThuoc).AND("IdKho", IdKho).AND("NgayHethan", NgayHethan).AND("DonGia", DonGia).AND("Ngay", Ngay);
			query.Execute();
			return true;
		}

		// Token: 0x06004FCE RID: 20430 RVA: 0x0013D9A8 File Offset: 0x0013BBA8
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

		// Token: 0x06004FCF RID: 20431 RVA: 0x0013DA20 File Offset: 0x0013BC20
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

		// Token: 0x04000E9C RID: 3740
		private TThethuoc thisSchemaLoad = new TThethuoc();

		// Token: 0x04000E9D RID: 3741
		private string userName = string.Empty;
	}
}
