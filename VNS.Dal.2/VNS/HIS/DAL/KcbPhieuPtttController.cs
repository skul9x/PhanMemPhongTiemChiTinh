using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000109 RID: 265
	[DataObject]
	public class KcbPhieuPtttController
	{
		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06002407 RID: 9223 RVA: 0x00089E48 File Offset: 0x00088048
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

		// Token: 0x06002408 RID: 9224 RVA: 0x00089EB8 File Offset: 0x000880B8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbPhieuPtttCollection FetchAll()
		{
			KcbPhieuPtttCollection kcbPhieuPtttCollection = new KcbPhieuPtttCollection();
			Query query = new Query(KcbPhieuPttt.Schema);
			kcbPhieuPtttCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbPhieuPtttCollection;
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x00089EEC File Offset: 0x000880EC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuPtttCollection FetchByID(object Id)
		{
			return new KcbPhieuPtttCollection().Where("Id", Id).Load();
		}

		// Token: 0x0600240A RID: 9226 RVA: 0x00089F18 File Offset: 0x00088118
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuPtttCollection FetchByQuery(Query qry)
		{
			KcbPhieuPtttCollection kcbPhieuPtttCollection = new KcbPhieuPtttCollection();
			kcbPhieuPtttCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbPhieuPtttCollection;
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x00089F40 File Offset: 0x00088140
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbPhieuPttt>.Delete(Id) == 1;
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x00089F5C File Offset: 0x0008815C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbPhieuPttt>.Destroy(Id) == 1;
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x00089F78 File Offset: 0x00088178
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdChidinhChitiet, long IdChitietDichvu, string MaLuotkham, DateTime? NgayPhauthuat, string ChandoanTruocpt, string ChandoanSaupt, string PhuongphapPt, string LoaiPt, string PpVocam, string BacsyPt, string Yta1, string Yta2, string Yta3, string Yta4, string BacsyGayme, string LuocdoDanluu, string LuocdoBac, DateTime? LuocdoNgayrut, DateTime? LuocdoNgaycatchi, string LuocdoKhac, DateTime? Ngaytao, string Nguoitao, string IpMaytao, string Nguoisua, DateTime? Ngaysua)
		{
			new KcbPhieuPttt
			{
				IdChidinhChitiet = IdChidinhChitiet,
				IdChitietDichvu = IdChitietDichvu,
				MaLuotkham = MaLuotkham,
				NgayPhauthuat = NgayPhauthuat,
				ChandoanTruocpt = ChandoanTruocpt,
				ChandoanSaupt = ChandoanSaupt,
				PhuongphapPt = PhuongphapPt,
				LoaiPt = LoaiPt,
				PpVocam = PpVocam,
				BacsyPt = BacsyPt,
				Yta1 = Yta1,
				Yta2 = Yta2,
				Yta3 = Yta3,
				Yta4 = Yta4,
				BacsyGayme = BacsyGayme,
				LuocdoDanluu = LuocdoDanluu,
				LuocdoBac = LuocdoBac,
				LuocdoNgayrut = LuocdoNgayrut,
				LuocdoNgaycatchi = LuocdoNgaycatchi,
				LuocdoKhac = LuocdoKhac,
				Ngaytao = Ngaytao,
				Nguoitao = Nguoitao,
				IpMaytao = IpMaytao,
				Nguoisua = Nguoisua,
				Ngaysua = Ngaysua
			}.Save(this.UserName);
		}

		// Token: 0x0600240E RID: 9230 RVA: 0x0008A078 File Offset: 0x00088278
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long IdChidinhChitiet, long IdChitietDichvu, string MaLuotkham, DateTime? NgayPhauthuat, string ChandoanTruocpt, string ChandoanSaupt, string PhuongphapPt, string LoaiPt, string PpVocam, string BacsyPt, string Yta1, string Yta2, string Yta3, string Yta4, string BacsyGayme, string LuocdoDanluu, string LuocdoBac, DateTime? LuocdoNgayrut, DateTime? LuocdoNgaycatchi, string LuocdoKhac, DateTime? Ngaytao, string Nguoitao, string IpMaytao, string Nguoisua, DateTime? Ngaysua)
		{
			KcbPhieuPttt kcbPhieuPttt = new KcbPhieuPttt();
			kcbPhieuPttt.MarkOld();
			kcbPhieuPttt.IsLoaded = true;
			kcbPhieuPttt.Id = Id;
			kcbPhieuPttt.IdChidinhChitiet = IdChidinhChitiet;
			kcbPhieuPttt.IdChitietDichvu = IdChitietDichvu;
			kcbPhieuPttt.MaLuotkham = MaLuotkham;
			kcbPhieuPttt.NgayPhauthuat = NgayPhauthuat;
			kcbPhieuPttt.ChandoanTruocpt = ChandoanTruocpt;
			kcbPhieuPttt.ChandoanSaupt = ChandoanSaupt;
			kcbPhieuPttt.PhuongphapPt = PhuongphapPt;
			kcbPhieuPttt.LoaiPt = LoaiPt;
			kcbPhieuPttt.PpVocam = PpVocam;
			kcbPhieuPttt.BacsyPt = BacsyPt;
			kcbPhieuPttt.Yta1 = Yta1;
			kcbPhieuPttt.Yta2 = Yta2;
			kcbPhieuPttt.Yta3 = Yta3;
			kcbPhieuPttt.Yta4 = Yta4;
			kcbPhieuPttt.BacsyGayme = BacsyGayme;
			kcbPhieuPttt.LuocdoDanluu = LuocdoDanluu;
			kcbPhieuPttt.LuocdoBac = LuocdoBac;
			kcbPhieuPttt.LuocdoNgayrut = LuocdoNgayrut;
			kcbPhieuPttt.LuocdoNgaycatchi = LuocdoNgaycatchi;
			kcbPhieuPttt.LuocdoKhac = LuocdoKhac;
			kcbPhieuPttt.Ngaytao = Ngaytao;
			kcbPhieuPttt.Nguoitao = Nguoitao;
			kcbPhieuPttt.IpMaytao = IpMaytao;
			kcbPhieuPttt.Nguoisua = Nguoisua;
			kcbPhieuPttt.Ngaysua = Ngaysua;
			kcbPhieuPttt.Save(this.UserName);
		}

		// Token: 0x040007D9 RID: 2009
		private KcbPhieuPttt thisSchemaLoad = new KcbPhieuPttt();

		// Token: 0x040007DA RID: 2010
		private string userName = string.Empty;
	}
}
