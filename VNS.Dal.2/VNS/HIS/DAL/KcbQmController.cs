using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000111 RID: 273
	[DataObject]
	public class KcbQmController
	{
		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06002506 RID: 9478 RVA: 0x0008D8E4 File Offset: 0x0008BAE4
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

		// Token: 0x06002507 RID: 9479 RVA: 0x0008D954 File Offset: 0x0008BB54
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbQmCollection FetchAll()
		{
			KcbQmCollection kcbQmCollection = new KcbQmCollection();
			Query query = new Query(KcbQm.Schema);
			kcbQmCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbQmCollection;
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x0008D988 File Offset: 0x0008BB88
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbQmCollection FetchByID(object Id)
		{
			return new KcbQmCollection().Where("id", Id).Load();
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x0008D9B4 File Offset: 0x0008BBB4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbQmCollection FetchByQuery(Query qry)
		{
			KcbQmCollection kcbQmCollection = new KcbQmCollection();
			kcbQmCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbQmCollection;
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x0008D9DC File Offset: 0x0008BBDC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbQm>.Delete(Id) == 1;
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x0008D9F8 File Offset: 0x0008BBF8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbQm>.Destroy(Id) == 1;
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x0008DA14 File Offset: 0x0008BC14
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int? SoQms, byte? LoaiQms, byte? UuTien, int? IdBenhnhan, string MaLankham, string MaKhoakcb, string MaQuay, byte? TrangThai, DateTime? NgayTao, bool? TrangthaiIn, string MaDoituongKcb, int? IdKhoakcb, int? IdPhongkham, int? IdKieukham, int? SttKham, int? IdDichvukcb)
		{
			new KcbQm
			{
				SoQms = SoQms,
				LoaiQms = LoaiQms,
				UuTien = UuTien,
				IdBenhnhan = IdBenhnhan,
				MaLankham = MaLankham,
				MaKhoakcb = MaKhoakcb,
				MaQuay = MaQuay,
				TrangThai = TrangThai,
				NgayTao = NgayTao,
				TrangthaiIn = TrangthaiIn,
				MaDoituongKcb = MaDoituongKcb,
				IdKhoakcb = IdKhoakcb,
				IdPhongkham = IdPhongkham,
				IdKieukham = IdKieukham,
				SttKham = SttKham,
				IdDichvukcb = IdDichvukcb
			}.Save(this.UserName);
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x0008DAC4 File Offset: 0x0008BCC4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, int? SoQms, byte? LoaiQms, byte? UuTien, int? IdBenhnhan, string MaLankham, string MaKhoakcb, string MaQuay, byte? TrangThai, DateTime? NgayTao, bool? TrangthaiIn, string MaDoituongKcb, int? IdKhoakcb, int? IdPhongkham, int? IdKieukham, int? SttKham, int? IdDichvukcb)
		{
			KcbQm kcbQm = new KcbQm();
			kcbQm.MarkOld();
			kcbQm.IsLoaded = true;
			kcbQm.Id = Id;
			kcbQm.SoQms = SoQms;
			kcbQm.LoaiQms = LoaiQms;
			kcbQm.UuTien = UuTien;
			kcbQm.IdBenhnhan = IdBenhnhan;
			kcbQm.MaLankham = MaLankham;
			kcbQm.MaKhoakcb = MaKhoakcb;
			kcbQm.MaQuay = MaQuay;
			kcbQm.TrangThai = TrangThai;
			kcbQm.NgayTao = NgayTao;
			kcbQm.TrangthaiIn = TrangthaiIn;
			kcbQm.MaDoituongKcb = MaDoituongKcb;
			kcbQm.IdKhoakcb = IdKhoakcb;
			kcbQm.IdPhongkham = IdPhongkham;
			kcbQm.IdKieukham = IdKieukham;
			kcbQm.SttKham = SttKham;
			kcbQm.IdDichvukcb = IdDichvukcb;
			kcbQm.Save(this.UserName);
		}

		// Token: 0x04000808 RID: 2056
		private KcbQm thisSchemaLoad = new KcbQm();

		// Token: 0x04000809 RID: 2057
		private string userName = string.Empty;
	}
}
