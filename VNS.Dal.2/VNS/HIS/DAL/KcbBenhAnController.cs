using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000B1 RID: 177
	[DataObject]
	public class KcbBenhAnController
	{
		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x000508DC File Offset: 0x0004EADC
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

		// Token: 0x060015EE RID: 5614 RVA: 0x0005094C File Offset: 0x0004EB4C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbBenhAnCollection FetchAll()
		{
			KcbBenhAnCollection kcbBenhAnCollection = new KcbBenhAnCollection();
			Query query = new Query(KcbBenhAn.Schema);
			kcbBenhAnCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbBenhAnCollection;
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x00050980 File Offset: 0x0004EB80
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBenhAnCollection FetchByID(object Id)
		{
			return new KcbBenhAnCollection().Where("ID", Id).Load();
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x000509AC File Offset: 0x0004EBAC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBenhAnCollection FetchByQuery(Query qry)
		{
			KcbBenhAnCollection kcbBenhAnCollection = new KcbBenhAnCollection();
			kcbBenhAnCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbBenhAnCollection;
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x000509D4 File Offset: 0x0004EBD4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbBenhAn>.Delete(Id) == 1;
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x000509F0 File Offset: 0x0004EBF0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbBenhAn>.Destroy(Id) == 1;
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x00050A0C File Offset: 0x0004EC0C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string SoBenhAn, string LoaiBa, long IdBnhan, string MaLuotkham, string NgaySinh, string ThangSinh, string DanToc, string NoiLamviec, string ThongtinLhe, string DthoaiLhe, string CdoanGioithieu, short? YTe, short? LdoVaovienMm, short? LdoVaovienGsc, short? LdoVaovienKndn, short? LdoVaovienGtl, short? LdoVaovienKhac, string HbNam, string HbNoiCdoan, short? HbDieuTri, short? HbTiemInsulin, string HbInsulin1, string HbInsulin2, string HbThuochaDuonghuyet, string HbHa, string HbRllp, string HbThuocChongdong, short? HtaiMm, short? HtaiGaysc, string HtaiKgDau, string HtaiKgSau, short? HtaiKhatnhieu, string HtaiUong, short? HtaiDainhieu, string HtaiDai, short? HtaiGiamtl, string HtaiKhac, short? TsbBtChuaphathien, short? TsbBtNhoimaucotim, string TsbBtNamNmct, short? TsbBtTbmn, string TsbBtNamTbmn, string TsbHaNam, string TsbHaMax, short? TsbBtCON4000, string TsbBtKhac, short? TsgdDtd, short? TsgdTanghuyetap, short? TsgdNhoimaucotim, string TsgdKhac, short? KcbMatnuoc, short? KcbXuathuyet, short? KcbPhu, string KcbToanthanKhac, string KcbNhiptim, short? KcbTthaiNhiptim, string KcbTiengtim, string KcbHohap, string KcbBung, short? KcbChanphai, string KcbChanphaiKhac, short? KcbChantrai, string KcbChantraiKhac, string KcbMatphai, string KcbMattrai, string KcbRanghammat, string KcbTkinhKhac, string KcbMach, string KcbNhietdo, string KcbHuyetap1, string KcbHuyetap2, string KcbNhiptho, string KcbCannang, string KcbChieucao, string KcbBmi, string KcbTomtatClsChinh, string KcbCdoanBdau, string KcbDaXly, string KcbCdoanRavien, DateTime? KcbDtriTungay, DateTime? KcbDtriDenngay, string TkbaQtrinhBenhlyDbienCls, string TkbaPphapDtri, short? TrangThai, short? NamSinh, string DiaChi, string DoiTuong, string SoBhyt, string IcdBenhChnh, string TenBenhChinh, string IcdBenhPhu, string TenBenhPhu, string TkbaTomtatKqCls, string TkbaTtRavien, string TkbaHuongTtTieptheo, short? TgLlvvMm, short? TgLdvvGsc, short? TgLdvvRct, short? TgLdvvCt, short? TgLdvvMl, short? TgLdvvKhac, string TgLdvvKHAC1, string TgHbQtblChandoan, string TgHbQtblNam, string TgHbQtblNoiChanDoan, short? TgHbQtblDieutriDeu, string TgHbQtblThuocDIEUTRI1, string TgHbQtblThuocDIEUTRI2, string TgHbQtblThuocDIEUTRI3, string TgHbQtblThuocDIEUTRI4, string TgHbQtblThuocDIEUTRI5, short? TgHbHtMm, short? TgHbHtGsc, string TgHbHtKgdau, string TgHbHtKgcuoi, short? TgHbHtRct, short? TgHbHtVtgt, short? TgHbHtMl, short? TgHbHtNnb, short? TgHbHtRlth, string TgHbHtTcp, string TgHbHtSldn, string TgHbHtKhac, short? TgHbTsbHpq, short? TgHbTsbBldd, short? TgHbTsbKn, string TgHbTsbKhac, short? TgHbTsbBasedow, short? TgHbTsbBc, string TgHbTsbKHAC1, short? TgKbKbDna, short? TgKbKbCmmv, short? TgKbKbTr, string TgKbKbNt, short? TgKbKbNtDeu, string TgKbKbTt, short? TgKbKbLa, short? TgKbKbLb, short? TgKbKbLl, short? TgKbKbLll, short? TgKbKbMdm, short? TgKbKbMdc, short? TgKbKbBlt, short? TgKbKbBntp, short? TgKbKbBntt, short? TgKbKbBN2T, short? TgKbKbTtttp, short? TgKbKbTtttt, short? TgKbKbTtltp, short? TgKbKbTtltt, string TgKbKbMp, string TgKbKbMt, string TgKbKbB, string TgKbKbTk, string TgKbKbHh, string TgKbKbTtkqcks, string TgKbKbCdbd, string TgKbKbDxl, string TgKbKbCdrv, DateTime? TgKbKbTungay, DateTime? TgKbKbDenngay, string TgKbKbMach, string TgKbKbNhietdo, string TgKbKbHuyetap, string TgKbKbNhiptho, string TgKbKbCannang, string TgKbKbChieucao, string TgKbKbBmi, short? InPhieuLog, DateTime? NgayIn, string NguoiIn, short? LoaiBenhAn, short? BaLog, DateTime? NgaySua, string NguoiSua, string BatLdvv, string BatBhQtbl, string BatHbBt, string BatHbGd, string BatKbTt, string BatKbCbp, string BatKbKqcls, string BatKbCdbd, string BatKbDxl, string BatKbCdrv, string NguoiTao, DateTime? NgayTao, DateTime? NgayKham, string LastActionName)
		{
			new KcbBenhAn
			{
				SoBenhAn = SoBenhAn,
				LoaiBa = LoaiBa,
				IdBnhan = IdBnhan,
				MaLuotkham = MaLuotkham,
				NgaySinh = NgaySinh,
				ThangSinh = ThangSinh,
				DanToc = DanToc,
				NoiLamviec = NoiLamviec,
				ThongtinLhe = ThongtinLhe,
				DthoaiLhe = DthoaiLhe,
				CdoanGioithieu = CdoanGioithieu,
				YTe = YTe,
				LdoVaovienMm = LdoVaovienMm,
				LdoVaovienGsc = LdoVaovienGsc,
				LdoVaovienKndn = LdoVaovienKndn,
				LdoVaovienGtl = LdoVaovienGtl,
				LdoVaovienKhac = LdoVaovienKhac,
				HbNam = HbNam,
				HbNoiCdoan = HbNoiCdoan,
				HbDieuTri = HbDieuTri,
				HbTiemInsulin = HbTiemInsulin,
				HbInsulin1 = HbInsulin1,
				HbInsulin2 = HbInsulin2,
				HbThuochaDuonghuyet = HbThuochaDuonghuyet,
				HbHa = HbHa,
				HbRllp = HbRllp,
				HbThuocChongdong = HbThuocChongdong,
				HtaiMm = HtaiMm,
				HtaiGaysc = HtaiGaysc,
				HtaiKgDau = HtaiKgDau,
				HtaiKgSau = HtaiKgSau,
				HtaiKhatnhieu = HtaiKhatnhieu,
				HtaiUong = HtaiUong,
				HtaiDainhieu = HtaiDainhieu,
				HtaiDai = HtaiDai,
				HtaiGiamtl = HtaiGiamtl,
				HtaiKhac = HtaiKhac,
				TsbBtChuaphathien = TsbBtChuaphathien,
				TsbBtNhoimaucotim = TsbBtNhoimaucotim,
				TsbBtNamNmct = TsbBtNamNmct,
				TsbBtTbmn = TsbBtTbmn,
				TsbBtNamTbmn = TsbBtNamTbmn,
				TsbHaNam = TsbHaNam,
				TsbHaMax = TsbHaMax,
				TsbBtCON4000 = TsbBtCON4000,
				TsbBtKhac = TsbBtKhac,
				TsgdDtd = TsgdDtd,
				TsgdTanghuyetap = TsgdTanghuyetap,
				TsgdNhoimaucotim = TsgdNhoimaucotim,
				TsgdKhac = TsgdKhac,
				KcbMatnuoc = KcbMatnuoc,
				KcbXuathuyet = KcbXuathuyet,
				KcbPhu = KcbPhu,
				KcbToanthanKhac = KcbToanthanKhac,
				KcbNhiptim = KcbNhiptim,
				KcbTthaiNhiptim = KcbTthaiNhiptim,
				KcbTiengtim = KcbTiengtim,
				KcbHohap = KcbHohap,
				KcbBung = KcbBung,
				KcbChanphai = KcbChanphai,
				KcbChanphaiKhac = KcbChanphaiKhac,
				KcbChantrai = KcbChantrai,
				KcbChantraiKhac = KcbChantraiKhac,
				KcbMatphai = KcbMatphai,
				KcbMattrai = KcbMattrai,
				KcbRanghammat = KcbRanghammat,
				KcbTkinhKhac = KcbTkinhKhac,
				KcbMach = KcbMach,
				KcbNhietdo = KcbNhietdo,
				KcbHuyetap1 = KcbHuyetap1,
				KcbHuyetap2 = KcbHuyetap2,
				KcbNhiptho = KcbNhiptho,
				KcbCannang = KcbCannang,
				KcbChieucao = KcbChieucao,
				KcbBmi = KcbBmi,
				KcbTomtatClsChinh = KcbTomtatClsChinh,
				KcbCdoanBdau = KcbCdoanBdau,
				KcbDaXly = KcbDaXly,
				KcbCdoanRavien = KcbCdoanRavien,
				KcbDtriTungay = KcbDtriTungay,
				KcbDtriDenngay = KcbDtriDenngay,
				TkbaQtrinhBenhlyDbienCls = TkbaQtrinhBenhlyDbienCls,
				TkbaPphapDtri = TkbaPphapDtri,
				TrangThai = TrangThai,
				NamSinh = NamSinh,
				DiaChi = DiaChi,
				DoiTuong = DoiTuong,
				SoBhyt = SoBhyt,
				IcdBenhChnh = IcdBenhChnh,
				TenBenhChinh = TenBenhChinh,
				IcdBenhPhu = IcdBenhPhu,
				TenBenhPhu = TenBenhPhu,
				TkbaTomtatKqCls = TkbaTomtatKqCls,
				TkbaTtRavien = TkbaTtRavien,
				TkbaHuongTtTieptheo = TkbaHuongTtTieptheo,
				TgLlvvMm = TgLlvvMm,
				TgLdvvGsc = TgLdvvGsc,
				TgLdvvRct = TgLdvvRct,
				TgLdvvCt = TgLdvvCt,
				TgLdvvMl = TgLdvvMl,
				TgLdvvKhac = TgLdvvKhac,
				TgLdvvKHAC1 = TgLdvvKHAC1,
				TgHbQtblChandoan = TgHbQtblChandoan,
				TgHbQtblNam = TgHbQtblNam,
				TgHbQtblNoiChanDoan = TgHbQtblNoiChanDoan,
				TgHbQtblDieutriDeu = TgHbQtblDieutriDeu,
				TgHbQtblThuocDIEUTRI1 = TgHbQtblThuocDIEUTRI1,
				TgHbQtblThuocDIEUTRI2 = TgHbQtblThuocDIEUTRI2,
				TgHbQtblThuocDIEUTRI3 = TgHbQtblThuocDIEUTRI3,
				TgHbQtblThuocDIEUTRI4 = TgHbQtblThuocDIEUTRI4,
				TgHbQtblThuocDIEUTRI5 = TgHbQtblThuocDIEUTRI5,
				TgHbHtMm = TgHbHtMm,
				TgHbHtGsc = TgHbHtGsc,
				TgHbHtKgdau = TgHbHtKgdau,
				TgHbHtKgcuoi = TgHbHtKgcuoi,
				TgHbHtRct = TgHbHtRct,
				TgHbHtVtgt = TgHbHtVtgt,
				TgHbHtMl = TgHbHtMl,
				TgHbHtNnb = TgHbHtNnb,
				TgHbHtRlth = TgHbHtRlth,
				TgHbHtTcp = TgHbHtTcp,
				TgHbHtSldn = TgHbHtSldn,
				TgHbHtKhac = TgHbHtKhac,
				TgHbTsbHpq = TgHbTsbHpq,
				TgHbTsbBldd = TgHbTsbBldd,
				TgHbTsbKn = TgHbTsbKn,
				TgHbTsbKhac = TgHbTsbKhac,
				TgHbTsbBasedow = TgHbTsbBasedow,
				TgHbTsbBc = TgHbTsbBc,
				TgHbTsbKHAC1 = TgHbTsbKHAC1,
				TgKbKbDna = TgKbKbDna,
				TgKbKbCmmv = TgKbKbCmmv,
				TgKbKbTr = TgKbKbTr,
				TgKbKbNt = TgKbKbNt,
				TgKbKbNtDeu = TgKbKbNtDeu,
				TgKbKbTt = TgKbKbTt,
				TgKbKbLa = TgKbKbLa,
				TgKbKbLb = TgKbKbLb,
				TgKbKbLl = TgKbKbLl,
				TgKbKbLll = TgKbKbLll,
				TgKbKbMdm = TgKbKbMdm,
				TgKbKbMdc = TgKbKbMdc,
				TgKbKbBlt = TgKbKbBlt,
				TgKbKbBntp = TgKbKbBntp,
				TgKbKbBntt = TgKbKbBntt,
				TgKbKbBN2T = TgKbKbBN2T,
				TgKbKbTtttp = TgKbKbTtttp,
				TgKbKbTtttt = TgKbKbTtttt,
				TgKbKbTtltp = TgKbKbTtltp,
				TgKbKbTtltt = TgKbKbTtltt,
				TgKbKbMp = TgKbKbMp,
				TgKbKbMt = TgKbKbMt,
				TgKbKbB = TgKbKbB,
				TgKbKbTk = TgKbKbTk,
				TgKbKbHh = TgKbKbHh,
				TgKbKbTtkqcks = TgKbKbTtkqcks,
				TgKbKbCdbd = TgKbKbCdbd,
				TgKbKbDxl = TgKbKbDxl,
				TgKbKbCdrv = TgKbKbCdrv,
				TgKbKbTungay = TgKbKbTungay,
				TgKbKbDenngay = TgKbKbDenngay,
				TgKbKbMach = TgKbKbMach,
				TgKbKbNhietdo = TgKbKbNhietdo,
				TgKbKbHuyetap = TgKbKbHuyetap,
				TgKbKbNhiptho = TgKbKbNhiptho,
				TgKbKbCannang = TgKbKbCannang,
				TgKbKbChieucao = TgKbKbChieucao,
				TgKbKbBmi = TgKbKbBmi,
				InPhieuLog = InPhieuLog,
				NgayIn = NgayIn,
				NguoiIn = NguoiIn,
				LoaiBenhAn = LoaiBenhAn,
				BaLog = BaLog,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				BatLdvv = BatLdvv,
				BatBhQtbl = BatBhQtbl,
				BatHbBt = BatHbBt,
				BatHbGd = BatHbGd,
				BatKbTt = BatKbTt,
				BatKbCbp = BatKbCbp,
				BatKbKqcls = BatKbKqcls,
				BatKbCdbd = BatKbCdbd,
				BatKbDxl = BatKbDxl,
				BatKbCdrv = BatKbCdrv,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NgayKham = NgayKham,
				LastActionName = LastActionName
			}.Save(this.UserName);
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x000510D0 File Offset: 0x0004F2D0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, string SoBenhAn, string LoaiBa, long IdBnhan, string MaLuotkham, string NgaySinh, string ThangSinh, string DanToc, string NoiLamviec, string ThongtinLhe, string DthoaiLhe, string CdoanGioithieu, short? YTe, short? LdoVaovienMm, short? LdoVaovienGsc, short? LdoVaovienKndn, short? LdoVaovienGtl, short? LdoVaovienKhac, string HbNam, string HbNoiCdoan, short? HbDieuTri, short? HbTiemInsulin, string HbInsulin1, string HbInsulin2, string HbThuochaDuonghuyet, string HbHa, string HbRllp, string HbThuocChongdong, short? HtaiMm, short? HtaiGaysc, string HtaiKgDau, string HtaiKgSau, short? HtaiKhatnhieu, string HtaiUong, short? HtaiDainhieu, string HtaiDai, short? HtaiGiamtl, string HtaiKhac, short? TsbBtChuaphathien, short? TsbBtNhoimaucotim, string TsbBtNamNmct, short? TsbBtTbmn, string TsbBtNamTbmn, string TsbHaNam, string TsbHaMax, short? TsbBtCON4000, string TsbBtKhac, short? TsgdDtd, short? TsgdTanghuyetap, short? TsgdNhoimaucotim, string TsgdKhac, short? KcbMatnuoc, short? KcbXuathuyet, short? KcbPhu, string KcbToanthanKhac, string KcbNhiptim, short? KcbTthaiNhiptim, string KcbTiengtim, string KcbHohap, string KcbBung, short? KcbChanphai, string KcbChanphaiKhac, short? KcbChantrai, string KcbChantraiKhac, string KcbMatphai, string KcbMattrai, string KcbRanghammat, string KcbTkinhKhac, string KcbMach, string KcbNhietdo, string KcbHuyetap1, string KcbHuyetap2, string KcbNhiptho, string KcbCannang, string KcbChieucao, string KcbBmi, string KcbTomtatClsChinh, string KcbCdoanBdau, string KcbDaXly, string KcbCdoanRavien, DateTime? KcbDtriTungay, DateTime? KcbDtriDenngay, string TkbaQtrinhBenhlyDbienCls, string TkbaPphapDtri, short? TrangThai, short? NamSinh, string DiaChi, string DoiTuong, string SoBhyt, string IcdBenhChnh, string TenBenhChinh, string IcdBenhPhu, string TenBenhPhu, string TkbaTomtatKqCls, string TkbaTtRavien, string TkbaHuongTtTieptheo, short? TgLlvvMm, short? TgLdvvGsc, short? TgLdvvRct, short? TgLdvvCt, short? TgLdvvMl, short? TgLdvvKhac, string TgLdvvKHAC1, string TgHbQtblChandoan, string TgHbQtblNam, string TgHbQtblNoiChanDoan, short? TgHbQtblDieutriDeu, string TgHbQtblThuocDIEUTRI1, string TgHbQtblThuocDIEUTRI2, string TgHbQtblThuocDIEUTRI3, string TgHbQtblThuocDIEUTRI4, string TgHbQtblThuocDIEUTRI5, short? TgHbHtMm, short? TgHbHtGsc, string TgHbHtKgdau, string TgHbHtKgcuoi, short? TgHbHtRct, short? TgHbHtVtgt, short? TgHbHtMl, short? TgHbHtNnb, short? TgHbHtRlth, string TgHbHtTcp, string TgHbHtSldn, string TgHbHtKhac, short? TgHbTsbHpq, short? TgHbTsbBldd, short? TgHbTsbKn, string TgHbTsbKhac, short? TgHbTsbBasedow, short? TgHbTsbBc, string TgHbTsbKHAC1, short? TgKbKbDna, short? TgKbKbCmmv, short? TgKbKbTr, string TgKbKbNt, short? TgKbKbNtDeu, string TgKbKbTt, short? TgKbKbLa, short? TgKbKbLb, short? TgKbKbLl, short? TgKbKbLll, short? TgKbKbMdm, short? TgKbKbMdc, short? TgKbKbBlt, short? TgKbKbBntp, short? TgKbKbBntt, short? TgKbKbBN2T, short? TgKbKbTtttp, short? TgKbKbTtttt, short? TgKbKbTtltp, short? TgKbKbTtltt, string TgKbKbMp, string TgKbKbMt, string TgKbKbB, string TgKbKbTk, string TgKbKbHh, string TgKbKbTtkqcks, string TgKbKbCdbd, string TgKbKbDxl, string TgKbKbCdrv, DateTime? TgKbKbTungay, DateTime? TgKbKbDenngay, string TgKbKbMach, string TgKbKbNhietdo, string TgKbKbHuyetap, string TgKbKbNhiptho, string TgKbKbCannang, string TgKbKbChieucao, string TgKbKbBmi, short? InPhieuLog, DateTime? NgayIn, string NguoiIn, short? LoaiBenhAn, short? BaLog, DateTime? NgaySua, string NguoiSua, string BatLdvv, string BatBhQtbl, string BatHbBt, string BatHbGd, string BatKbTt, string BatKbCbp, string BatKbKqcls, string BatKbCdbd, string BatKbDxl, string BatKbCdrv, string NguoiTao, DateTime? NgayTao, DateTime? NgayKham, string LastActionName)
		{
			KcbBenhAn kcbBenhAn = new KcbBenhAn();
			kcbBenhAn.MarkOld();
			kcbBenhAn.IsLoaded = true;
			kcbBenhAn.Id = Id;
			kcbBenhAn.SoBenhAn = SoBenhAn;
			kcbBenhAn.LoaiBa = LoaiBa;
			kcbBenhAn.IdBnhan = IdBnhan;
			kcbBenhAn.MaLuotkham = MaLuotkham;
			kcbBenhAn.NgaySinh = NgaySinh;
			kcbBenhAn.ThangSinh = ThangSinh;
			kcbBenhAn.DanToc = DanToc;
			kcbBenhAn.NoiLamviec = NoiLamviec;
			kcbBenhAn.ThongtinLhe = ThongtinLhe;
			kcbBenhAn.DthoaiLhe = DthoaiLhe;
			kcbBenhAn.CdoanGioithieu = CdoanGioithieu;
			kcbBenhAn.YTe = YTe;
			kcbBenhAn.LdoVaovienMm = LdoVaovienMm;
			kcbBenhAn.LdoVaovienGsc = LdoVaovienGsc;
			kcbBenhAn.LdoVaovienKndn = LdoVaovienKndn;
			kcbBenhAn.LdoVaovienGtl = LdoVaovienGtl;
			kcbBenhAn.LdoVaovienKhac = LdoVaovienKhac;
			kcbBenhAn.HbNam = HbNam;
			kcbBenhAn.HbNoiCdoan = HbNoiCdoan;
			kcbBenhAn.HbDieuTri = HbDieuTri;
			kcbBenhAn.HbTiemInsulin = HbTiemInsulin;
			kcbBenhAn.HbInsulin1 = HbInsulin1;
			kcbBenhAn.HbInsulin2 = HbInsulin2;
			kcbBenhAn.HbThuochaDuonghuyet = HbThuochaDuonghuyet;
			kcbBenhAn.HbHa = HbHa;
			kcbBenhAn.HbRllp = HbRllp;
			kcbBenhAn.HbThuocChongdong = HbThuocChongdong;
			kcbBenhAn.HtaiMm = HtaiMm;
			kcbBenhAn.HtaiGaysc = HtaiGaysc;
			kcbBenhAn.HtaiKgDau = HtaiKgDau;
			kcbBenhAn.HtaiKgSau = HtaiKgSau;
			kcbBenhAn.HtaiKhatnhieu = HtaiKhatnhieu;
			kcbBenhAn.HtaiUong = HtaiUong;
			kcbBenhAn.HtaiDainhieu = HtaiDainhieu;
			kcbBenhAn.HtaiDai = HtaiDai;
			kcbBenhAn.HtaiGiamtl = HtaiGiamtl;
			kcbBenhAn.HtaiKhac = HtaiKhac;
			kcbBenhAn.TsbBtChuaphathien = TsbBtChuaphathien;
			kcbBenhAn.TsbBtNhoimaucotim = TsbBtNhoimaucotim;
			kcbBenhAn.TsbBtNamNmct = TsbBtNamNmct;
			kcbBenhAn.TsbBtTbmn = TsbBtTbmn;
			kcbBenhAn.TsbBtNamTbmn = TsbBtNamTbmn;
			kcbBenhAn.TsbHaNam = TsbHaNam;
			kcbBenhAn.TsbHaMax = TsbHaMax;
			kcbBenhAn.TsbBtCON4000 = TsbBtCON4000;
			kcbBenhAn.TsbBtKhac = TsbBtKhac;
			kcbBenhAn.TsgdDtd = TsgdDtd;
			kcbBenhAn.TsgdTanghuyetap = TsgdTanghuyetap;
			kcbBenhAn.TsgdNhoimaucotim = TsgdNhoimaucotim;
			kcbBenhAn.TsgdKhac = TsgdKhac;
			kcbBenhAn.KcbMatnuoc = KcbMatnuoc;
			kcbBenhAn.KcbXuathuyet = KcbXuathuyet;
			kcbBenhAn.KcbPhu = KcbPhu;
			kcbBenhAn.KcbToanthanKhac = KcbToanthanKhac;
			kcbBenhAn.KcbNhiptim = KcbNhiptim;
			kcbBenhAn.KcbTthaiNhiptim = KcbTthaiNhiptim;
			kcbBenhAn.KcbTiengtim = KcbTiengtim;
			kcbBenhAn.KcbHohap = KcbHohap;
			kcbBenhAn.KcbBung = KcbBung;
			kcbBenhAn.KcbChanphai = KcbChanphai;
			kcbBenhAn.KcbChanphaiKhac = KcbChanphaiKhac;
			kcbBenhAn.KcbChantrai = KcbChantrai;
			kcbBenhAn.KcbChantraiKhac = KcbChantraiKhac;
			kcbBenhAn.KcbMatphai = KcbMatphai;
			kcbBenhAn.KcbMattrai = KcbMattrai;
			kcbBenhAn.KcbRanghammat = KcbRanghammat;
			kcbBenhAn.KcbTkinhKhac = KcbTkinhKhac;
			kcbBenhAn.KcbMach = KcbMach;
			kcbBenhAn.KcbNhietdo = KcbNhietdo;
			kcbBenhAn.KcbHuyetap1 = KcbHuyetap1;
			kcbBenhAn.KcbHuyetap2 = KcbHuyetap2;
			kcbBenhAn.KcbNhiptho = KcbNhiptho;
			kcbBenhAn.KcbCannang = KcbCannang;
			kcbBenhAn.KcbChieucao = KcbChieucao;
			kcbBenhAn.KcbBmi = KcbBmi;
			kcbBenhAn.KcbTomtatClsChinh = KcbTomtatClsChinh;
			kcbBenhAn.KcbCdoanBdau = KcbCdoanBdau;
			kcbBenhAn.KcbDaXly = KcbDaXly;
			kcbBenhAn.KcbCdoanRavien = KcbCdoanRavien;
			kcbBenhAn.KcbDtriTungay = KcbDtriTungay;
			kcbBenhAn.KcbDtriDenngay = KcbDtriDenngay;
			kcbBenhAn.TkbaQtrinhBenhlyDbienCls = TkbaQtrinhBenhlyDbienCls;
			kcbBenhAn.TkbaPphapDtri = TkbaPphapDtri;
			kcbBenhAn.TrangThai = TrangThai;
			kcbBenhAn.NamSinh = NamSinh;
			kcbBenhAn.DiaChi = DiaChi;
			kcbBenhAn.DoiTuong = DoiTuong;
			kcbBenhAn.SoBhyt = SoBhyt;
			kcbBenhAn.IcdBenhChnh = IcdBenhChnh;
			kcbBenhAn.TenBenhChinh = TenBenhChinh;
			kcbBenhAn.IcdBenhPhu = IcdBenhPhu;
			kcbBenhAn.TenBenhPhu = TenBenhPhu;
			kcbBenhAn.TkbaTomtatKqCls = TkbaTomtatKqCls;
			kcbBenhAn.TkbaTtRavien = TkbaTtRavien;
			kcbBenhAn.TkbaHuongTtTieptheo = TkbaHuongTtTieptheo;
			kcbBenhAn.TgLlvvMm = TgLlvvMm;
			kcbBenhAn.TgLdvvGsc = TgLdvvGsc;
			kcbBenhAn.TgLdvvRct = TgLdvvRct;
			kcbBenhAn.TgLdvvCt = TgLdvvCt;
			kcbBenhAn.TgLdvvMl = TgLdvvMl;
			kcbBenhAn.TgLdvvKhac = TgLdvvKhac;
			kcbBenhAn.TgLdvvKHAC1 = TgLdvvKHAC1;
			kcbBenhAn.TgHbQtblChandoan = TgHbQtblChandoan;
			kcbBenhAn.TgHbQtblNam = TgHbQtblNam;
			kcbBenhAn.TgHbQtblNoiChanDoan = TgHbQtblNoiChanDoan;
			kcbBenhAn.TgHbQtblDieutriDeu = TgHbQtblDieutriDeu;
			kcbBenhAn.TgHbQtblThuocDIEUTRI1 = TgHbQtblThuocDIEUTRI1;
			kcbBenhAn.TgHbQtblThuocDIEUTRI2 = TgHbQtblThuocDIEUTRI2;
			kcbBenhAn.TgHbQtblThuocDIEUTRI3 = TgHbQtblThuocDIEUTRI3;
			kcbBenhAn.TgHbQtblThuocDIEUTRI4 = TgHbQtblThuocDIEUTRI4;
			kcbBenhAn.TgHbQtblThuocDIEUTRI5 = TgHbQtblThuocDIEUTRI5;
			kcbBenhAn.TgHbHtMm = TgHbHtMm;
			kcbBenhAn.TgHbHtGsc = TgHbHtGsc;
			kcbBenhAn.TgHbHtKgdau = TgHbHtKgdau;
			kcbBenhAn.TgHbHtKgcuoi = TgHbHtKgcuoi;
			kcbBenhAn.TgHbHtRct = TgHbHtRct;
			kcbBenhAn.TgHbHtVtgt = TgHbHtVtgt;
			kcbBenhAn.TgHbHtMl = TgHbHtMl;
			kcbBenhAn.TgHbHtNnb = TgHbHtNnb;
			kcbBenhAn.TgHbHtRlth = TgHbHtRlth;
			kcbBenhAn.TgHbHtTcp = TgHbHtTcp;
			kcbBenhAn.TgHbHtSldn = TgHbHtSldn;
			kcbBenhAn.TgHbHtKhac = TgHbHtKhac;
			kcbBenhAn.TgHbTsbHpq = TgHbTsbHpq;
			kcbBenhAn.TgHbTsbBldd = TgHbTsbBldd;
			kcbBenhAn.TgHbTsbKn = TgHbTsbKn;
			kcbBenhAn.TgHbTsbKhac = TgHbTsbKhac;
			kcbBenhAn.TgHbTsbBasedow = TgHbTsbBasedow;
			kcbBenhAn.TgHbTsbBc = TgHbTsbBc;
			kcbBenhAn.TgHbTsbKHAC1 = TgHbTsbKHAC1;
			kcbBenhAn.TgKbKbDna = TgKbKbDna;
			kcbBenhAn.TgKbKbCmmv = TgKbKbCmmv;
			kcbBenhAn.TgKbKbTr = TgKbKbTr;
			kcbBenhAn.TgKbKbNt = TgKbKbNt;
			kcbBenhAn.TgKbKbNtDeu = TgKbKbNtDeu;
			kcbBenhAn.TgKbKbTt = TgKbKbTt;
			kcbBenhAn.TgKbKbLa = TgKbKbLa;
			kcbBenhAn.TgKbKbLb = TgKbKbLb;
			kcbBenhAn.TgKbKbLl = TgKbKbLl;
			kcbBenhAn.TgKbKbLll = TgKbKbLll;
			kcbBenhAn.TgKbKbMdm = TgKbKbMdm;
			kcbBenhAn.TgKbKbMdc = TgKbKbMdc;
			kcbBenhAn.TgKbKbBlt = TgKbKbBlt;
			kcbBenhAn.TgKbKbBntp = TgKbKbBntp;
			kcbBenhAn.TgKbKbBntt = TgKbKbBntt;
			kcbBenhAn.TgKbKbBN2T = TgKbKbBN2T;
			kcbBenhAn.TgKbKbTtttp = TgKbKbTtttp;
			kcbBenhAn.TgKbKbTtttt = TgKbKbTtttt;
			kcbBenhAn.TgKbKbTtltp = TgKbKbTtltp;
			kcbBenhAn.TgKbKbTtltt = TgKbKbTtltt;
			kcbBenhAn.TgKbKbMp = TgKbKbMp;
			kcbBenhAn.TgKbKbMt = TgKbKbMt;
			kcbBenhAn.TgKbKbB = TgKbKbB;
			kcbBenhAn.TgKbKbTk = TgKbKbTk;
			kcbBenhAn.TgKbKbHh = TgKbKbHh;
			kcbBenhAn.TgKbKbTtkqcks = TgKbKbTtkqcks;
			kcbBenhAn.TgKbKbCdbd = TgKbKbCdbd;
			kcbBenhAn.TgKbKbDxl = TgKbKbDxl;
			kcbBenhAn.TgKbKbCdrv = TgKbKbCdrv;
			kcbBenhAn.TgKbKbTungay = TgKbKbTungay;
			kcbBenhAn.TgKbKbDenngay = TgKbKbDenngay;
			kcbBenhAn.TgKbKbMach = TgKbKbMach;
			kcbBenhAn.TgKbKbNhietdo = TgKbKbNhietdo;
			kcbBenhAn.TgKbKbHuyetap = TgKbKbHuyetap;
			kcbBenhAn.TgKbKbNhiptho = TgKbKbNhiptho;
			kcbBenhAn.TgKbKbCannang = TgKbKbCannang;
			kcbBenhAn.TgKbKbChieucao = TgKbKbChieucao;
			kcbBenhAn.TgKbKbBmi = TgKbKbBmi;
			kcbBenhAn.InPhieuLog = InPhieuLog;
			kcbBenhAn.NgayIn = NgayIn;
			kcbBenhAn.NguoiIn = NguoiIn;
			kcbBenhAn.LoaiBenhAn = LoaiBenhAn;
			kcbBenhAn.BaLog = BaLog;
			kcbBenhAn.NgaySua = NgaySua;
			kcbBenhAn.NguoiSua = NguoiSua;
			kcbBenhAn.BatLdvv = BatLdvv;
			kcbBenhAn.BatBhQtbl = BatBhQtbl;
			kcbBenhAn.BatHbBt = BatHbBt;
			kcbBenhAn.BatHbGd = BatHbGd;
			kcbBenhAn.BatKbTt = BatKbTt;
			kcbBenhAn.BatKbCbp = BatKbCbp;
			kcbBenhAn.BatKbKqcls = BatKbKqcls;
			kcbBenhAn.BatKbCdbd = BatKbCdbd;
			kcbBenhAn.BatKbDxl = BatKbDxl;
			kcbBenhAn.BatKbCdrv = BatKbCdrv;
			kcbBenhAn.NguoiTao = NguoiTao;
			kcbBenhAn.NgayTao = NgayTao;
			kcbBenhAn.NgayKham = NgayKham;
			kcbBenhAn.LastActionName = LastActionName;
			kcbBenhAn.Save(this.UserName);
		}

		// Token: 0x040004CA RID: 1226
		private KcbBenhAn thisSchemaLoad = new KcbBenhAn();

		// Token: 0x040004CB RID: 1227
		private string userName = string.Empty;
	}
}
