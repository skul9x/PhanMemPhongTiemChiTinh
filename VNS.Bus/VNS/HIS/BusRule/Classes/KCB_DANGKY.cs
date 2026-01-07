using System;
using System.Data;
using System.Linq;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x0200001B RID: 27
	public class KCB_DANGKY
	{
		// Token: 0x060001A0 RID: 416 RVA: 0x000197C8 File Offset: 0x000179C8
		public KCB_DANGKY()
		{
			this.log = LogManager.GetLogger("DANGKY_KCB");
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000197E4 File Offset: 0x000179E4
		public long KcbLayIdDoituongKCBHientai(long IdBenhnhan, string ma_luotkham)
		{
			DataTable dataTable = SPs.KcbLayIdDoituongKCBHientai(new long?(IdBenhnhan), ma_luotkham).GetDataSet().Tables[0];
			long result;
			if (dataTable.Rows.Count <= 0)
			{
				result = -1L;
			}
			else
			{
				result = Utility.Int64Dbnull(dataTable.Rows[0][KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb]);
			}
			return result;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00019848 File Offset: 0x00017A48
		public DataTable KcbLaythongtinBenhnhan(long IdBenhnhan)
		{
			return SPs.KcbLaythongtinBenhnhan(new long?(IdBenhnhan)).GetDataSet().Tables[0];
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00019878 File Offset: 0x00017A78
		public DataTable KcbTiepdonTimkiemBenhnhan(DateTime FromDate, DateTime ToDate, int? ObjectTypeID, int? TrangThai, string TenBenhnhan, int? IdBenhnhan, string MaLuotkham, string CMT, string PHONE, string MAKHOATHIEN, byte cachtao, byte trangthaiNoitru, string loaiBN)
		{
			return SPs.KcbTiepdonTimkiemBenhnhan(new DateTime?(FromDate), new DateTime?(ToDate), ObjectTypeID, TrangThai, TenBenhnhan, IdBenhnhan, MaLuotkham, CMT, PHONE, MAKHOATHIEN, new byte?(cachtao), new byte?(trangthaiNoitru), loaiBN).GetDataSet().Tables[0];
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000198CC File Offset: 0x00017ACC
		public DataTable KcbTiepdonLayDanhSachKhachhang(DateTime FromDate, DateTime ToDate, string TenBenhnhan, long? IdBenhnhan, string MaLuotkham, int trangthai)
		{
			return SPs.KnTiepdonLaydanhsachKhachhang(new DateTime?(FromDate), new DateTime?(ToDate), IdBenhnhan, TenBenhnhan, MaLuotkham, new int?(trangthai)).GetDataSet().Tables[0];
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0001990C File Offset: 0x00017B0C
		public ActionResult InsertRegExam(KcbDangkyKcb objKcbDangkyKcb, KcbLuotkham objLuotkham, ref long v_RegId, int KieuKham)
		{
			bool bHasLoaded = false;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						v_RegId = this.AddRegExam(objKcbDangkyKcb, objLuotkham, bHasLoaded, KieuKham);
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception @object)
			{
				this.log.Error(new LogMessageGenerator(@object.ToString));
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000199B8 File Offset: 0x00017BB8
		public long AddRegExam(KcbDangkyKcb objKcbDangkyKcb, KcbLuotkham objLuotkham, bool bHasLoaded, int kieuKham)
		{
			long result = -1L;
			decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						if (objLuotkham != null)
						{
							objLuotkham.MarkOld();
							objLuotkham.IsNew = false;
							objLuotkham.Save();
						}
						if (objKcbDangkyKcb.SttKham == -1)
						{
							objKcbDangkyKcb.SttKham = new short?(THU_VIEN_CHUNG.LaySothutuKCB(Utility.Int32Dbnull(objKcbDangkyKcb.IdPhongkham, -1)));
						}
						objKcbDangkyKcb.PtramBhyt = objLuotkham.PtramBhyt;
						objKcbDangkyKcb.PtramBhytGoc = objLuotkham.PtramBhytGoc;
						if (!THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb))
						{
							objKcbDangkyKcb.TuTuc = new byte?(0);
						}
						if (Utility.ByteDbnull(objKcbDangkyKcb.TuTuc, 0) == 1)
						{
							objKcbDangkyKcb.BhytChitra = new decimal?(0m);
							objKcbDangkyKcb.BnhanChitra = new decimal?(objKcbDangkyKcb.DonGia);
						}
						else
						{
							decimal value;
							if (objLuotkham.DungTuyen == 1)
							{
								value = objKcbDangkyKcb.DonGia * Utility.DecimaltoDbnull(objKcbDangkyKcb.TyleTt) / 100m * Utility.DecimaltoDbnull(objLuotkham.PtramBhyt) / 100m;
							}
							else if (objLuotkham.TrangthaiNoitru <= 0)
							{
								value = objKcbDangkyKcb.DonGia * Utility.DecimaltoDbnull(objKcbDangkyKcb.TyleTt) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
							}
							else
							{
								value = objKcbDangkyKcb.DonGia * Utility.DecimaltoDbnull(objKcbDangkyKcb.TyleTt) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (d / 100m);
							}
							objKcbDangkyKcb.BhytChitra = new decimal?(value);
							objKcbDangkyKcb.BnhanChitra = objKcbDangkyKcb.DonGia * Utility.DecimaltoDbnull(objKcbDangkyKcb.TyleTt) / 100m - objKcbDangkyKcb.BhytChitra;
						}
						objKcbDangkyKcb.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
						objKcbDangkyKcb.TrangThai = new byte?(0);
						StoredProcedure storedProcedure = SPs.SpKcbThemmoiDangkyKCB(new long?(objKcbDangkyKcb.IdKham), new long?(objKcbDangkyKcb.IdBenhnhan), objKcbDangkyKcb.MaLuotkham, objKcbDangkyKcb.MadoituongGia, new decimal?(objKcbDangkyKcb.DonGia), objKcbDangkyKcb.TyleTt, objKcbDangkyKcb.PtramBhytGoc, objKcbDangkyKcb.PtramBhyt, objKcbDangkyKcb.BhytChitra, objKcbDangkyKcb.BnhanChitra, objKcbDangkyKcb.NgayDangky, objKcbDangkyKcb.NgayTiepdon, objKcbDangkyKcb.PhuThu, objKcbDangkyKcb.IdPhongkham, objKcbDangkyKcb.IdBacsikham, new byte?(objKcbDangkyKcb.TrangthaiThanhtoan), objKcbDangkyKcb.IdThanhtoan, objKcbDangkyKcb.NgayThanhtoan, objKcbDangkyKcb.NguoiThanhtoan, objKcbDangkyKcb.TrangthaiIn, objKcbDangkyKcb.TrangThai, objKcbDangkyKcb.TrangthaiHuy, objKcbDangkyKcb.SttKham, objKcbDangkyKcb.IdDichvuKcb, objKcbDangkyKcb.TenDichvuKcb, objKcbDangkyKcb.Noitru, objKcbDangkyKcb.MaKhoaThuchien, objKcbDangkyKcb.TuTuc, objKcbDangkyKcb.KhamNgoaigio, objKcbDangkyKcb.MaPhongStt, objKcbDangkyKcb.IdCha, objKcbDangkyKcb.LaPhidichvukemtheo, objKcbDangkyKcb.MaDoituongkcb, objKcbDangkyKcb.IdDoituongkcb, objKcbDangkyKcb.IdLoaidoituongkcb, objKcbDangkyKcb.IdKhoakcb, objKcbDangkyKcb.NhomBaocao, objKcbDangkyKcb.NguoiChuyen, objKcbDangkyKcb.NgayChuyen, objKcbDangkyKcb.LydoChuyen, objKcbDangkyKcb.TrangthaiChuyen, objKcbDangkyKcb.IdKieukham, objKcbDangkyKcb.TileChietkhau, objKcbDangkyKcb.TienChietkhau, objKcbDangkyKcb.KieuChietkhau, objKcbDangkyKcb.IdGoi, objKcbDangkyKcb.TrongGoi, objKcbDangkyKcb.NguonThanhtoan, objKcbDangkyKcb.NguoiTao, objKcbDangkyKcb.IdLichsuDoituongKcb, objKcbDangkyKcb.MatheBhyt, objKcbDangkyKcb.IpMaytao, objKcbDangkyKcb.TenMaytao, objKcbDangkyKcb.DachidinhCls, objKcbDangkyKcb.DakeDonthuoc);
						storedProcedure.Execute();
						objKcbDangkyKcb.IdKham = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
						NoitruPhanbuonggiuong noitruPhanbuonggiuong = new NoitruPhanbuonggiuong();
						noitruPhanbuonggiuong.IdBenhnhan = objKcbDangkyKcb.IdBenhnhan;
						noitruPhanbuonggiuong.MaLuotkham = objKcbDangkyKcb.MaLuotkham;
						noitruPhanbuonggiuong.IdLichsuDoituongKcb = objKcbDangkyKcb.IdLichsuDoituongKcb;
						noitruPhanbuonggiuong.IdKham = new int?((int)objKcbDangkyKcb.IdKham);
						noitruPhanbuonggiuong.IdKhoanoitru = Utility.Int16Dbnull(objKcbDangkyKcb.IdKhoakcb, -1);
						if (objKcbDangkyKcb.NgayDangky != null)
						{
							noitruPhanbuonggiuong.NgayVaokhoa = objKcbDangkyKcb.NgayDangky.Value;
							noitruPhanbuonggiuong.IdBacsiChidinh = objKcbDangkyKcb.IdBacsikham;
							noitruPhanbuonggiuong.NguoiTao = objKcbDangkyKcb.NguoiTao;
							noitruPhanbuonggiuong.NgayTao = objKcbDangkyKcb.NgayDangky.Value;
						}
						noitruPhanbuonggiuong.NoiTru = new int?(0);
						noitruPhanbuonggiuong.DuyetBhyt = new int?(0);
						noitruPhanbuonggiuong.TrongGoi = new int?(-1);
						noitruPhanbuonggiuong.SoLuong = new decimal?(1m);
						noitruPhanbuonggiuong.DonGia = new decimal?(objKcbDangkyKcb.DonGia);
						noitruPhanbuonggiuong.PhuThu = objKcbDangkyKcb.PhuThu;
						noitruPhanbuonggiuong.BnhanChitra = objKcbDangkyKcb.BnhanChitra;
						noitruPhanbuonggiuong.BhytChitra = objKcbDangkyKcb.BhytChitra;
						noitruPhanbuonggiuong.TenHienthi = objKcbDangkyKcb.TenDichvuKcb;
						NoitruPhanbuonggiuong noitruPhanbuonggiuong2 = noitruPhanbuonggiuong;
						byte? tuTuc = objKcbDangkyKcb.TuTuc;
						noitruPhanbuonggiuong2.TuTuc = ((tuTuc != null) ? new int?((int)tuTuc.GetValueOrDefault()) : null);
						noitruPhanbuonggiuong.TrangthaiXacnhan = new int?(0);
						noitruPhanbuonggiuong.GiaGoc = objKcbDangkyKcb.DonGia + objKcbDangkyKcb.PhuThu;
						noitruPhanbuonggiuong.IdBuong = new short?(-1);
						noitruPhanbuonggiuong.IdGiuong = new short?(-1);
						noitruPhanbuonggiuong.IdChuyen = new int?(-1);
						noitruPhanbuonggiuong.IdNhanvienPhangiuong = new int?(-1);
						storedProcedure = SPs.SpKcbThemmoiNoitruPhanbuonggiuong(new long?(noitruPhanbuonggiuong.Id), new long?(noitruPhanbuonggiuong.IdBenhnhan), noitruPhanbuonggiuong.IdKhoachuyen, noitruPhanbuonggiuong.TrangthaiChuyen, new short?(noitruPhanbuonggiuong.IdKhoanoitru), noitruPhanbuonggiuong.MaLuotkham, noitruPhanbuonggiuong.IdBuong, noitruPhanbuonggiuong.IdGiuong, noitruPhanbuonggiuong.KieuGiuong, new byte?(noitruPhanbuonggiuong.TrangThai), new DateTime?(noitruPhanbuonggiuong.NgayVaokhoa), noitruPhanbuonggiuong.NgayKetthuc, noitruPhanbuonggiuong.IdBacsiChidinh, noitruPhanbuonggiuong.NguonThanhtoan, noitruPhanbuonggiuong.NguoiTao, new DateTime?(noitruPhanbuonggiuong.NgayTao), noitruPhanbuonggiuong.TrangthaiHuy, noitruPhanbuonggiuong.NgayThanhtoan, noitruPhanbuonggiuong.TrangthaiThanhtoan, noitruPhanbuonggiuong.DuyetBhyt, noitruPhanbuonggiuong.NoiTru, noitruPhanbuonggiuong.SoLuong, noitruPhanbuonggiuong.IdGia, noitruPhanbuonggiuong.DonGia, noitruPhanbuonggiuong.TuTuc, noitruPhanbuonggiuong.IdThanhtoan, noitruPhanbuonggiuong.IdKhoaRavien, noitruPhanbuonggiuong.TrangthaiRavien, noitruPhanbuonggiuong.BhytChitra, noitruPhanbuonggiuong.BnhanChitra, noitruPhanbuonggiuong.IdGoi, noitruPhanbuonggiuong.TrongGoi, noitruPhanbuonggiuong.IdNhanvienPhangiuong, noitruPhanbuonggiuong.NgayPhangiuong, noitruPhanbuonggiuong.NguoiPhangiuong, noitruPhanbuonggiuong.PhuThu, noitruPhanbuonggiuong.TrangthaiXacnhan, noitruPhanbuonggiuong.TenHienthi, noitruPhanbuonggiuong.GiaGoc, noitruPhanbuonggiuong.IdKham, noitruPhanbuonggiuong.IdBenhLy, noitruPhanbuonggiuong.IdLoaiBg, noitruPhanbuonggiuong.KieuThue, noitruPhanbuonggiuong.PhuThuNgoaigoi, noitruPhanbuonggiuong.IdChuyen, noitruPhanbuonggiuong.Stt, noitruPhanbuonggiuong.CachtinhSoluong, noitruPhanbuonggiuong.CachtinhGia, noitruPhanbuonggiuong.SoluongGio, noitruPhanbuonggiuong.TrangthaiChotkhoa, noitruPhanbuonggiuong.KhoatonghopChot, noitruPhanbuonggiuong.IdLichsuDoituongKcb, noitruPhanbuonggiuong.MatheBhyt);
						storedProcedure.Execute();
						noitruPhanbuonggiuong.Id = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
						result = (long)Utility.Int32Dbnull(objKcbDangkyKcb.IdKham);
						if (objKcbDangkyKcb.IdKham > 0L)
						{
							kieuKham = Utility.Int32Dbnull(objKcbDangkyKcb.IdDichvuKcb);
							long idKham = objKcbDangkyKcb.IdKham;
							this.THEM_PHI_DVU_KYC(objLuotkham, objKcbDangkyKcb);
						}
						sharedDbConnectionScope.Dispose();
					}
					transactionScope.Complete();
				}
			}
			catch (Exception ex)
			{
				this.log.Error(ex.Message);
			}
			return result;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0001A2F8 File Offset: 0x000184F8
		public void THEM_PHI_DVU_KYC(KcbLuotkham objLuotkham, KcbDangkyKcb objKcbDangkyKcb, int KieuKham)
		{
			using (TransactionScope transactionScope = new TransactionScope())
			{
				DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(KieuKham);
				if (dmucDichvukcb != null)
				{
					if (Utility.Int32Dbnull(dmucDichvukcb.IdPhikemtheo, -1) > 0)
					{
						SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbDangkyKcb.Columns.LaPhidichvukemtheo).IsEqualTo(1).And(KcbDangkyKcb.Columns.IdCha).IsEqualTo(objKcbDangkyKcb.IdKham);
						if (sqlQuery.GetRecordCount() > 0)
						{
							return;
						}
						string[] source = globalVariables.gv_strMaUutien.Split(new char[]
						{
							','
						});
						int keyValue;
						if (globalVariables.MA_KHOA_THIEN != "KYC")
						{
							if (THU_VIEN_CHUNG.IsNgoaiGio())
							{
								keyValue = Utility.Int32Dbnull(dmucDichvukcb.IdPhikemtheongoaigio, -1);
							}
							else if (!source.Contains(Utility.sDbnull(objLuotkham.MaQuyenloi, "0")))
							{
								keyValue = Utility.Int32Dbnull(dmucDichvukcb.IdPhikemtheo, -1);
							}
							else
							{
								keyValue = -1;
							}
						}
						else
						{
							keyValue = Utility.Int32Dbnull(dmucDichvukcb.IdPhikemtheo, -1);
						}
						DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(keyValue);
						long idKham = objKcbDangkyKcb.IdKham;
						if (dmucDichvuclsChitiet != null)
						{
							objKcbDangkyKcb.DonGia = dmucDichvuclsChitiet.DonGia.Value;
							objKcbDangkyKcb.PhuThu = new decimal?(0m);
							objKcbDangkyKcb.BhytChitra = new decimal?(0m);
							objKcbDangkyKcb.BnhanChitra = dmucDichvuclsChitiet.DonGia;
							objKcbDangkyKcb.IdCha = new long?(idKham);
							objKcbDangkyKcb.TrangThai = new byte?(0);
							objKcbDangkyKcb.SttKham = new short?(-1);
							objKcbDangkyKcb.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
							objKcbDangkyKcb.TenDichvuKcb = "Phí dịch vụ kèm theo";
							objKcbDangkyKcb.TuTuc = new byte?(0);
							objKcbDangkyKcb.KhamNgoaigio = new byte?(0);
							objKcbDangkyKcb.LaPhidichvukemtheo = new byte?(1);
							objKcbDangkyKcb.IsNew = true;
							objKcbDangkyKcb.Save();
						}
					}
				}
				transactionScope.Complete();
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0001A5A8 File Offset: 0x000187A8
		public void THEM_PHI_DVU_KYC(KcbLuotkham objLuotkham, KcbDangkyKcb objKcbDangkyKcb)
		{
			using (TransactionScope transactionScope = new TransactionScope())
			{
				DataTable dataTable = SPs.SpDmucGetDmucPhikemtheo(objKcbDangkyKcb.IdKhoakcb).GetDataSet().Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					if (Utility.Int32Dbnull(dataTable.Rows[0]["id_phikemtheo"], -1) > 0)
					{
						DataTable dataTable2 = SPs.SpKcbLayDsachPhikemtheoTheoIdKham(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham, new long?(objKcbDangkyKcb.IdKham)).GetDataSet().Tables[0];
						if (dataTable2 != null && dataTable2.Rows.Count > 0)
						{
							return;
						}
						string[] source = globalVariables.gv_strMaUutien.Split(new char[]
						{
							','
						});
						int keyValue;
						if (globalVariables.MA_KHOA_THIEN != "KYC")
						{
							if (THU_VIEN_CHUNG.IsNgoaiGio())
							{
								keyValue = Utility.Int32Dbnull(dataTable.Rows[0]["id_phikemtheongoaigio"], -1);
							}
							else if (!source.Contains(Utility.sDbnull(objLuotkham.MaQuyenloi, "0")))
							{
								keyValue = Utility.Int32Dbnull(dataTable.Rows[0]["id_phikemtheo"], -1);
							}
							else
							{
								keyValue = -1;
							}
						}
						else
						{
							keyValue = Utility.Int32Dbnull(dataTable.Rows[0]["id_phikemtheo"], -1);
						}
						DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(keyValue);
						long idKham = objKcbDangkyKcb.IdKham;
						if (dmucDichvuclsChitiet != null)
						{
							objKcbDangkyKcb.DonGia = dmucDichvuclsChitiet.DonGia.Value;
							objKcbDangkyKcb.PhuThu = new decimal?(0m);
							objKcbDangkyKcb.BhytChitra = new decimal?(0m);
							objKcbDangkyKcb.BnhanChitra = dmucDichvuclsChitiet.DonGia;
							objKcbDangkyKcb.IdCha = new long?(idKham);
							objKcbDangkyKcb.TrangThai = new byte?(0);
							objKcbDangkyKcb.SttKham = new short?(-1);
							objKcbDangkyKcb.TenDichvuKcb = "Phí dịch vụ kèm theo";
							objKcbDangkyKcb.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
							objKcbDangkyKcb.TuTuc = new byte?(0);
							objKcbDangkyKcb.KhamNgoaigio = new byte?(0);
							objKcbDangkyKcb.LaPhidichvukemtheo = new byte?(1);
							SPs.SpKcbThemmoiDangkyKCB(new long?(objKcbDangkyKcb.IdKham), new long?(objKcbDangkyKcb.IdBenhnhan), objKcbDangkyKcb.MaLuotkham, objKcbDangkyKcb.MadoituongGia, new decimal?(objKcbDangkyKcb.DonGia), objKcbDangkyKcb.TyleTt, objKcbDangkyKcb.PtramBhytGoc, objKcbDangkyKcb.PtramBhyt, objKcbDangkyKcb.BhytChitra, objKcbDangkyKcb.BnhanChitra, objKcbDangkyKcb.NgayDangky, objKcbDangkyKcb.NgayTiepdon, objKcbDangkyKcb.PhuThu, objKcbDangkyKcb.IdPhongkham, objKcbDangkyKcb.IdBacsikham, new byte?(objKcbDangkyKcb.TrangthaiThanhtoan), objKcbDangkyKcb.IdThanhtoan, objKcbDangkyKcb.NgayThanhtoan, objKcbDangkyKcb.NguoiThanhtoan, objKcbDangkyKcb.TrangthaiIn, objKcbDangkyKcb.TrangThai, objKcbDangkyKcb.TrangthaiHuy, objKcbDangkyKcb.SttKham, objKcbDangkyKcb.IdDichvuKcb, objKcbDangkyKcb.TenDichvuKcb, objKcbDangkyKcb.Noitru, objKcbDangkyKcb.MaKhoaThuchien, objKcbDangkyKcb.TuTuc, objKcbDangkyKcb.KhamNgoaigio, objKcbDangkyKcb.MaPhongStt, objKcbDangkyKcb.IdCha, objKcbDangkyKcb.LaPhidichvukemtheo, objKcbDangkyKcb.MaDoituongkcb, objKcbDangkyKcb.IdDoituongkcb, objKcbDangkyKcb.IdLoaidoituongkcb, objKcbDangkyKcb.IdKhoakcb, objKcbDangkyKcb.NhomBaocao, objKcbDangkyKcb.NguoiChuyen, objKcbDangkyKcb.NgayChuyen, objKcbDangkyKcb.LydoChuyen, objKcbDangkyKcb.TrangthaiChuyen, objKcbDangkyKcb.IdKieukham, objKcbDangkyKcb.TileChietkhau, objKcbDangkyKcb.TienChietkhau, objKcbDangkyKcb.KieuChietkhau, objKcbDangkyKcb.IdGoi, objKcbDangkyKcb.TrongGoi, objKcbDangkyKcb.NguonThanhtoan, objKcbDangkyKcb.NguoiTao, objKcbDangkyKcb.IdLichsuDoituongKcb, objKcbDangkyKcb.MatheBhyt, objKcbDangkyKcb.IpMaytao, objKcbDangkyKcb.TenMaytao, objKcbDangkyKcb.DachidinhCls, objKcbDangkyKcb.DakeDonthuoc).Execute();
						}
					}
				}
				transactionScope.Complete();
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0001A9DC File Offset: 0x00018BDC
		public ActionResult PerformActionDeleteRegExam(int IdKham)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						KcbDangkyKcb kcbDangkyKcb = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(IdKham);
						if (kcbDangkyKcb != null)
						{
							SPs.SpKcbDeleteRegExam(new long?((long)IdKham)).Execute();
							SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(kcbDangkyKcb.IdBenhnhan).And(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(kcbDangkyKcb.MaLuotkham);
							if (sqlQuery.GetRecordCount() <= 0)
							{
								KcbLuotkham kcbLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(kcbDangkyKcb.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(kcbDangkyKcb.MaLuotkham).ExecuteSingle<KcbLuotkham>();
								kcbLuotkham.IdKhoanoitru = new short?(-1);
								kcbLuotkham.IdBuong = new short?(-1);
								kcbLuotkham.IdGiuong = new short?(-1);
								kcbLuotkham.IdNhapvien = new long?(-1L);
								kcbLuotkham.IdRavien = new long?(-1L);
								kcbLuotkham.TrangthaiNoitru = 0;
								kcbLuotkham.TrangthaiNgoaitru = new byte?(0);
								kcbLuotkham.TthaiChuyendi = new byte?(0);
								kcbLuotkham.Locked = 0;
								kcbLuotkham.MabenhChinh = "";
								kcbLuotkham.MabenhPhu = "";
								kcbLuotkham.LydoKetthuc = "";
								kcbLuotkham.IdBenhvienDi = new short?(-1);
								kcbLuotkham.MotaNhapvien = "";
								kcbLuotkham.MarkOld();
								kcbLuotkham.IsNew = false;
								kcbLuotkham.Save();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0001AC18 File Offset: 0x00018E18
		public ActionResult PerformActionDeletePatientExam(string v_MaLuotkham, int v_Patient_ID)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						KcbChidinhclCollection kcbChidinhclCollection = new KcbChidinhclController().FetchByQuery(KcbChidinhcl.CreateQuery().AddWhere(KcbChidinhcl.Columns.MaLuotkham, Comparison.Equals, v_MaLuotkham));
						KcbDonthuocCollection kcbDonthuocCollection = new KcbDonthuocController().FetchByQuery(KcbDonthuoc.CreateQuery().AddWhere(KcbDonthuoc.Columns.MaLuotkham, Comparison.Equals, v_MaLuotkham));
						if (kcbDonthuocCollection.Count > 0 || kcbChidinhclCollection.Count > 0)
						{
							return ActionResult.Exception;
						}
						new Delete().From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(v_MaLuotkham).And(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(v_Patient_ID).Execute();
						new Delete().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(v_MaLuotkham).And(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(v_Patient_ID).Execute();
						new Delete().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(v_MaLuotkham).And(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(v_Patient_ID).And(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(0).Execute();
						KcbLuotkhamCollection kcbLuotkhamCollection = new KcbLuotkhamController().FetchByQuery(KcbLuotkham.CreateQuery().AddWhere(KcbLuotkham.Columns.IdBenhnhan, Comparison.Equals, v_Patient_ID));
						new Delete().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(v_MaLuotkham).Execute();
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_SUDUNGLAI_MALUOTKHAM_DAXOA", "0", false) == "1")
						{
							KcbDanhsachBenhnhan kcbDanhsachBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(v_Patient_ID);
							new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(0).Set(KcbDmucLuotkham.Columns.UsedBy).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.StartTime).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(null).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(v_MaLuotkham).And(KcbDmucLuotkham.Columns.Loai).IsEqualTo((kcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1).And(KcbDmucLuotkham.Columns.TrangThai).IsEqualTo(2).Execute();
						}
						if (kcbLuotkhamCollection.Count < 2)
						{
							new Delete().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(v_Patient_ID).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0001AF58 File Offset: 0x00019158
		public ActionResult ThemmoiLuotkhamCapcuu(SysTrace mytrace, KcbDanhsachBenhnhan objKcbDanhsachBenhnhan, KcbLuotkham objLuotkham, KcbDangkySokham objSoKCB, NoitruPhanbuonggiuong objBuonggiuong, DateTime ngaychuyenkhoa, ref string Msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objKcbDanhsachBenhnhan.IsNew = false;
						objKcbDanhsachBenhnhan.IsLoaded = true;
						objKcbDanhsachBenhnhan.MarkOld();
						objKcbDanhsachBenhnhan.Save();
						KcbLichsuDoituongKcb kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
						kcbLichsuDoituongKcb.IdBenhnhan = objLuotkham.IdBenhnhan;
						kcbLichsuDoituongKcb.MaLuotkham = objLuotkham.MaLuotkham;
						kcbLichsuDoituongKcb.NgayHieuluc = objLuotkham.NgayTiepdon;
						kcbLichsuDoituongKcb.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
						kcbLichsuDoituongKcb.MaDoituongKcb = objLuotkham.MaDoituongKcb;
						kcbLichsuDoituongKcb.IdLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
						kcbLichsuDoituongKcb.MatheBhyt = objLuotkham.MatheBhyt;
						kcbLichsuDoituongKcb.PtramBhyt = objLuotkham.PtramBhyt;
						kcbLichsuDoituongKcb.PtramBhytGoc = objLuotkham.PtramBhytGoc;
						kcbLichsuDoituongKcb.NgaybatdauBhyt = objLuotkham.NgaybatdauBhyt;
						kcbLichsuDoituongKcb.NgayketthucBhyt = objLuotkham.NgayketthucBhyt;
						kcbLichsuDoituongKcb.NoicapBhyt = objLuotkham.NoicapBhyt;
						kcbLichsuDoituongKcb.MaNoicapBhyt = objLuotkham.MaNoicapBhyt;
						kcbLichsuDoituongKcb.MaDoituongBhyt = objLuotkham.MaDoituongBhyt;
						kcbLichsuDoituongKcb.MaQuyenloi = objLuotkham.MaQuyenloi;
						kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = objLuotkham.NoiDongtrusoKcbbd;
						kcbLichsuDoituongKcb.MaKcbbd = objLuotkham.MaKcbbd;
						kcbLichsuDoituongKcb.TrangthaiNoitru = new byte?(0);
						kcbLichsuDoituongKcb.DungTuyen = objLuotkham.DungTuyen;
						kcbLichsuDoituongKcb.Cmt = objLuotkham.Cmt;
						kcbLichsuDoituongKcb.IdRavien = objLuotkham.IdRavien;
						kcbLichsuDoituongKcb.IdBuong = objLuotkham.IdBuong;
						kcbLichsuDoituongKcb.IdGiuong = objLuotkham.IdGiuong;
						kcbLichsuDoituongKcb.IdKhoanoitru = objLuotkham.IdKhoanoitru;
						kcbLichsuDoituongKcb.NguoiTao = globalVariables.UserName;
						kcbLichsuDoituongKcb.NgayTao = new DateTime?(globalVariables.SysDate);
						kcbLichsuDoituongKcb.IsNew = true;
						kcbLichsuDoituongKcb.Save();
						this.log.Trace("3. Đã thêm mới Lượt khám Bệnh nhân");
						DataTable dataTable = SPs.SpKcbKiemtraTrungMaLuotkham(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham).GetDataSet().Tables[0];
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							this.log.Trace("3.1 Đã phát hiện trùng mã Bệnh nhân-->Lấy lại mã mới");
							string text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1);
							SPs.SpKcbCapnhatLuotkhamMaluotkham(text, objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan)).Execute();
							SPs.SpKcbCapnhatMaluotkhamLichsudoituongKcb(text, new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb)).Execute();
							this.log.Trace("3.2 Đã Cập nhật lại mã lượt khám mới");
							objLuotkham.MaLuotkham = text;
						}
						objLuotkham.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
						objLuotkham.IsNew = true;
						objLuotkham.Save();
						SPs.SpKcbCapnhatDmucLuotkham(objLuotkham.MaLuotkham, new byte?((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1), new byte?(1), new byte?(2), globalVariables.UserName).Execute();
						this.log.Trace("4.0 Đã đánh dấu mã lần khám được sử dụng");
						if (objSoKCB != null)
						{
							objSoKCB.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
							objSoKCB.IdBenhnhan = (long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
							KcbDangkySokham kcbDangkySokham = new Select().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).ExecuteSingle<KcbDangkySokham>();
							if (kcbDangkySokham == null)
							{
								objSoKCB.NgayTao = globalVariables.SysDate;
								objSoKCB.NguoiTao = globalVariables.UserName;
								objSoKCB.IsNew = true;
								objSoKCB.Save();
							}
							else if (Utility.Int64Dbnull(kcbDangkySokham.IdThanhtoan, 0) > 0L)
							{
								Msg = "Đã thu tiền sổ khám của Bệnh nhân nên không được phép xóa hoặc cập nhật lại";
							}
							else
							{
								kcbDangkySokham.DonGia = objSoKCB.DonGia;
								kcbDangkySokham.BnhanChitra = objSoKCB.BnhanChitra;
								kcbDangkySokham.BhytChitra = objSoKCB.BhytChitra;
								kcbDangkySokham.PtramBhyt = objSoKCB.PtramBhyt;
								kcbDangkySokham.PtramBhytGoc = objSoKCB.PtramBhytGoc;
								kcbDangkySokham.PhuThu = objSoKCB.PhuThu;
								kcbDangkySokham.TuTuc = objSoKCB.TuTuc;
								kcbDangkySokham.NguonThanhtoan = objSoKCB.NguonThanhtoan;
								kcbDangkySokham.IdLoaidoituongkcb = objSoKCB.IdLoaidoituongkcb;
								kcbDangkySokham.IdDoituongkcb = objSoKCB.IdDoituongkcb;
								kcbDangkySokham.MaDoituongkcb = objSoKCB.MaDoituongkcb;
								kcbDangkySokham.Noitru = objSoKCB.Noitru;
								kcbDangkySokham.IdGoi = objSoKCB.IdGoi;
								kcbDangkySokham.TrongGoi = objSoKCB.TrongGoi;
								kcbDangkySokham.IdNhanvien = objSoKCB.IdNhanvien;
								kcbDangkySokham.NgaySua = new DateTime?(globalVariables.SysDate);
								kcbDangkySokham.NguoiSua = globalVariables.UserName;
								kcbDangkySokham.IsNew = false;
								kcbDangkySokham.MarkOld();
								kcbDangkySokham.Save();
							}
						}
						else
						{
							new Delete().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbDangkySokham.Columns.TrangthaiThanhtoan).IsEqualTo(0).Execute();
						}
						if (objBuonggiuong != null)
						{
							objBuonggiuong.IdBenhnhan = objLuotkham.IdBenhnhan;
							objBuonggiuong.MaLuotkham = objLuotkham.MaLuotkham;
							noitru_nhapvien.NhapvienCapcuu(objBuonggiuong, objLuotkham);
							if (Utility.Int16Dbnull(objBuonggiuong.IdBuong) > -1 && Utility.Int16Dbnull(objBuonggiuong.IdGiuong) > -1)
							{
								noitru_nhapvien.PhanGiuongDieuTriCapcuu(objBuonggiuong, objLuotkham, ngaychuyenkhoa, Utility.Int16Dbnull(objBuonggiuong.IdBuong), Utility.Int16Dbnull(objBuonggiuong.IdGiuong));
							}
							objLuotkham.IdKhoanoitru = new short?(objBuonggiuong.IdKhoanoitru);
							objLuotkham.IdBuong = objBuonggiuong.IdBuong;
							objLuotkham.IdGiuong = objBuonggiuong.IdGiuong;
							objLuotkham.IdRavien = new long?(objBuonggiuong.Id);
							objLuotkham.IdNhapvien = new long?(objBuonggiuong.Id);
						}
						THU_VIEN_CHUNG.Log("TiepDonCapCuu", globalVariables.UserName, string.Format("Thêm mới lần khám cấp cứu với mã lần khám {0} - ", objLuotkham.MaLuotkham), action.Insert, "UI");
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0001B670 File Offset: 0x00019870
		public ActionResult UpdateBenhnhanCapcuu(SysTrace mytrace, KcbDanhsachBenhnhan objKcbDanhsachBenhnhan, KcbLuotkham objLuotkham, KcbDangkySokham objSoKCB, NoitruPhanbuonggiuong objBuonggiuong, DateTime ngaychuyenkhoa, decimal PtramBhytCu, decimal PtramBhytgoc, ref string Msg)
		{
			ActionResult actionResult = ActionResult.Success;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objKcbDanhsachBenhnhan.IsNew = false;
						objKcbDanhsachBenhnhan.IsLoaded = true;
						objKcbDanhsachBenhnhan.MarkOld();
						objKcbDanhsachBenhnhan.Save();
						long num = this.KcbLayIdDoituongKCBHientai(objLuotkham.IdBenhnhan, objLuotkham.MaLuotkham);
						KcbLichsuDoituongKcb kcbLichsuDoituongKcb;
						if (num > 0L)
						{
							kcbLichsuDoituongKcb = ReadOnlyRecord<KcbLichsuDoituongKcb>.FetchByID(num);
							kcbLichsuDoituongKcb.MarkOld();
							kcbLichsuDoituongKcb.IsNew = false;
						}
						else
						{
							kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
							kcbLichsuDoituongKcb.IsNew = true;
						}
						if (kcbLichsuDoituongKcb == null)
						{
							Msg = "NULL-->Không lấy được thông tin lịch sử đối tượng KCB của Bệnh nhân";
							result = ActionResult.Error;
						}
						else
						{
							kcbLichsuDoituongKcb.IdBenhnhan = objLuotkham.IdBenhnhan;
							kcbLichsuDoituongKcb.MaLuotkham = objLuotkham.MaLuotkham;
							kcbLichsuDoituongKcb.NgayHieuluc = objLuotkham.NgayTiepdon;
							kcbLichsuDoituongKcb.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
							kcbLichsuDoituongKcb.MaDoituongKcb = objLuotkham.MaDoituongKcb;
							kcbLichsuDoituongKcb.IdLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
							kcbLichsuDoituongKcb.MatheBhyt = objLuotkham.MatheBhyt;
							kcbLichsuDoituongKcb.PtramBhyt = objLuotkham.PtramBhyt;
							kcbLichsuDoituongKcb.PtramBhytGoc = objLuotkham.PtramBhytGoc;
							kcbLichsuDoituongKcb.NgaybatdauBhyt = objLuotkham.NgaybatdauBhyt;
							kcbLichsuDoituongKcb.NgayketthucBhyt = objLuotkham.NgayketthucBhyt;
							kcbLichsuDoituongKcb.NoicapBhyt = objLuotkham.NoicapBhyt;
							kcbLichsuDoituongKcb.MaNoicapBhyt = objLuotkham.MaNoicapBhyt;
							kcbLichsuDoituongKcb.MaDoituongBhyt = objLuotkham.MaDoituongBhyt;
							kcbLichsuDoituongKcb.MaQuyenloi = objLuotkham.MaQuyenloi;
							kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = objLuotkham.NoiDongtrusoKcbbd;
							kcbLichsuDoituongKcb.MaKcbbd = objLuotkham.MaKcbbd;
							kcbLichsuDoituongKcb.TrangthaiNoitru = new byte?(0);
							kcbLichsuDoituongKcb.DungTuyen = objLuotkham.DungTuyen;
							kcbLichsuDoituongKcb.Cmt = objLuotkham.Cmt;
							kcbLichsuDoituongKcb.IdRavien = new long?(objBuonggiuong.Id);
							kcbLichsuDoituongKcb.IdBuong = objBuonggiuong.IdBuong;
							kcbLichsuDoituongKcb.IdGiuong = objBuonggiuong.IdGiuong;
							kcbLichsuDoituongKcb.IdKhoanoitru = new short?(objBuonggiuong.IdKhoanoitru);
							kcbLichsuDoituongKcb.NguoiTao = globalVariables.UserName;
							kcbLichsuDoituongKcb.NgayTao = new DateTime?(globalVariables.SysDate);
							kcbLichsuDoituongKcb.Save();
							objLuotkham.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
							objLuotkham.MarkOld();
							objLuotkham.IsNew = false;
							objLuotkham.Save();
							if (objSoKCB != null)
							{
								objSoKCB.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
								objSoKCB.IdBenhnhan = (long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
								KcbDangkySokham kcbDangkySokham = new Select().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).ExecuteSingle<KcbDangkySokham>();
								if (kcbDangkySokham == null)
								{
									objSoKCB.NgayTao = globalVariables.SysDate;
									objSoKCB.NguoiTao = globalVariables.UserName;
									objSoKCB.IsNew = true;
									objSoKCB.Save();
								}
								else if (Utility.Int64Dbnull(kcbDangkySokham.IdThanhtoan, 0) > 0L)
								{
									Msg = "Đã thu tiền sổ khám của Bệnh nhân nên không được phép xóa hoặc cập nhật lại thông tin sổ khám";
								}
								else
								{
									kcbDangkySokham.DonGia = objSoKCB.DonGia;
									kcbDangkySokham.BnhanChitra = objSoKCB.BnhanChitra;
									kcbDangkySokham.BhytChitra = objSoKCB.BhytChitra;
									kcbDangkySokham.PtramBhyt = objSoKCB.PtramBhyt;
									kcbDangkySokham.PtramBhytGoc = objSoKCB.PtramBhytGoc;
									kcbDangkySokham.PhuThu = objSoKCB.PhuThu;
									kcbDangkySokham.TuTuc = objSoKCB.TuTuc;
									kcbDangkySokham.NguonThanhtoan = objSoKCB.NguonThanhtoan;
									kcbDangkySokham.IdLoaidoituongkcb = objSoKCB.IdLoaidoituongkcb;
									kcbDangkySokham.IdDoituongkcb = objSoKCB.IdDoituongkcb;
									kcbDangkySokham.MaDoituongkcb = objSoKCB.MaDoituongkcb;
									kcbDangkySokham.Noitru = objSoKCB.Noitru;
									kcbDangkySokham.IdGoi = objSoKCB.IdGoi;
									kcbDangkySokham.TrongGoi = objSoKCB.TrongGoi;
									kcbDangkySokham.IdNhanvien = objSoKCB.IdNhanvien;
									kcbDangkySokham.NgaySua = new DateTime?(globalVariables.SysDate);
									kcbDangkySokham.NguoiSua = globalVariables.UserName;
									kcbDangkySokham.IsNew = false;
									kcbDangkySokham.MarkOld();
									kcbDangkySokham.Save();
								}
							}
							else
							{
								new Delete().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbDangkySokham.Columns.TrangthaiThanhtoan).IsEqualTo(0).Execute();
							}
							if (PtramBhytCu != Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) || PtramBhytgoc != Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0))
							{
								actionResult = THU_VIEN_CHUNG.UpdatePtramBhyt(objLuotkham, -1);
							}
							if (actionResult == ActionResult.Cancel)
							{
								result = actionResult;
							}
							else
							{
								if (objBuonggiuong != null)
								{
									if (objBuonggiuong.Id <= 0L)
									{
										objBuonggiuong.IdBenhnhan = objLuotkham.IdBenhnhan;
										objBuonggiuong.MaLuotkham = objLuotkham.MaLuotkham;
										noitru_nhapvien.NhapvienCapcuu(objBuonggiuong, objLuotkham);
									}
									if (Utility.Int16Dbnull(objBuonggiuong.IdBuong) > -1 && Utility.Int16Dbnull(objBuonggiuong.IdGiuong) > -1)
									{
										noitru_nhapvien.PhanGiuongDieuTriCapcuu(objBuonggiuong, objLuotkham, ngaychuyenkhoa, Utility.Int16Dbnull(objBuonggiuong.IdBuong), Utility.Int16Dbnull(objBuonggiuong.IdGiuong));
									}
									objLuotkham.IdKhoanoitru = new short?(objBuonggiuong.IdKhoanoitru);
									objLuotkham.IdBuong = objBuonggiuong.IdBuong;
									objLuotkham.IdGiuong = objBuonggiuong.IdGiuong;
									objLuotkham.IdRavien = new long?(objBuonggiuong.Id);
									objLuotkham.IdNhapvien = new long?(objBuonggiuong.Id);
								}
								THU_VIEN_CHUNG.Log("TiepDonCapCuu", globalVariables.UserName, string.Format("Update bệnh nhân cấp cứu với mã lần khám {0} - ", objLuotkham.MaLuotkham), action.Insert, "UI");
								transactionScope.Complete();
								result = ActionResult.Success;
							}
						}
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh update thong tin benh nhan {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0001BD68 File Offset: 0x00019F68
		public ActionResult ThemmoiBenhnhanCapcuu(SysTrace mytrace, KcbDanhsachBenhnhan objKcbDanhsachBenhnhan, KcbLuotkham objLuotkham, KcbDangkySokham objSoKcb, NoitruPhanbuonggiuong objBuonggiuong, DateTime ngaychuyenkhoa, ref string msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objKcbDanhsachBenhnhan.IsNew = true;
						objKcbDanhsachBenhnhan.Save();
						KcbLichsuDoituongKcb kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
						kcbLichsuDoituongKcb.IdBenhnhan = objKcbDanhsachBenhnhan.IdBenhnhan;
						kcbLichsuDoituongKcb.MaLuotkham = objLuotkham.MaLuotkham;
						kcbLichsuDoituongKcb.NgayHieuluc = objLuotkham.NgayTiepdon;
						kcbLichsuDoituongKcb.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
						kcbLichsuDoituongKcb.MaDoituongKcb = objLuotkham.MaDoituongKcb;
						kcbLichsuDoituongKcb.IdLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
						kcbLichsuDoituongKcb.MatheBhyt = objLuotkham.MatheBhyt;
						kcbLichsuDoituongKcb.PtramBhyt = objLuotkham.PtramBhyt;
						kcbLichsuDoituongKcb.PtramBhytGoc = objLuotkham.PtramBhytGoc;
						kcbLichsuDoituongKcb.NgaybatdauBhyt = objLuotkham.NgaybatdauBhyt;
						kcbLichsuDoituongKcb.NgayketthucBhyt = objLuotkham.NgayketthucBhyt;
						kcbLichsuDoituongKcb.NoicapBhyt = objLuotkham.NoicapBhyt;
						kcbLichsuDoituongKcb.MaNoicapBhyt = objLuotkham.MaNoicapBhyt;
						kcbLichsuDoituongKcb.MaDoituongBhyt = objLuotkham.MaDoituongBhyt;
						kcbLichsuDoituongKcb.MaQuyenloi = objLuotkham.MaQuyenloi;
						kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = objLuotkham.NoiDongtrusoKcbbd;
						kcbLichsuDoituongKcb.MaKcbbd = objLuotkham.MaKcbbd;
						kcbLichsuDoituongKcb.TrangthaiNoitru = new byte?(0);
						kcbLichsuDoituongKcb.DungTuyen = objLuotkham.DungTuyen;
						kcbLichsuDoituongKcb.Cmt = objLuotkham.Cmt;
						kcbLichsuDoituongKcb.IdRavien = objLuotkham.IdRavien;
						kcbLichsuDoituongKcb.IdBuong = objLuotkham.IdBuong;
						kcbLichsuDoituongKcb.IdGiuong = objLuotkham.IdGiuong;
						kcbLichsuDoituongKcb.IdKhoanoitru = objLuotkham.IdKhoanoitru;
						kcbLichsuDoituongKcb.NguoiTao = globalVariables.UserName;
						kcbLichsuDoituongKcb.NgayTao = new DateTime?(globalVariables.SysDate);
						kcbLichsuDoituongKcb.IsNew = true;
						kcbLichsuDoituongKcb.Save();
						objLuotkham.IdBenhnhan = objKcbDanhsachBenhnhan.IdBenhnhan;
						objLuotkham.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
						objLuotkham.SttKham = new int?(THU_VIEN_CHUNG.LaySTTKhamTheoDoituong(objLuotkham.IdDoituongKcb));
						objLuotkham.NgayTao = globalVariables.SysDate;
						objLuotkham.NguoiTao = globalVariables.UserName;
						objLuotkham.IsNew = true;
						objLuotkham.Save();
						this.log.Trace("3. Đã thêm mới Lượt khám Bệnh nhân");
						DataTable dataTable = SPs.SpKcbKiemtraTrungMaLuotkham(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham).GetDataSet().Tables[0];
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							this.log.Trace("3.1 Đã phát hiện trùng mã Bệnh nhân-->Lấy lại mã mới");
							string text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1);
							SPs.SpKcbCapnhatLuotkhamMaluotkham(text, objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan)).Execute();
							SPs.SpKcbCapnhatMaluotkhamLichsudoituongKcb(text, new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb)).Execute();
							this.log.Trace("3.2 Đã Cập nhật lại mã lượt khám mới");
							objLuotkham.MaLuotkham = text;
						}
						SPs.SpKcbCapnhatDmucLuotkham(objLuotkham.MaLuotkham, new byte?((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1), new byte?(1), new byte?(2), globalVariables.UserName).Execute();
						this.log.Trace("4.0 Đã đánh dấu mã lần khám được sử dụng");
						if (objSoKcb != null)
						{
							objSoKcb.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
							objSoKcb.IdBenhnhan = (long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
							KcbDangkySokham kcbDangkySokham = new Select().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).ExecuteSingle<KcbDangkySokham>();
							if (kcbDangkySokham == null)
							{
								objSoKcb.NgayTao = globalVariables.SysDate;
								objSoKcb.NguoiTao = globalVariables.UserName;
								objSoKcb.IsNew = true;
								objSoKcb.Save();
							}
							else if (Utility.Int64Dbnull(kcbDangkySokham.IdThanhtoan, 0) > 0L)
							{
								msg = "Đã thu tiền sổ khám của Bệnh nhân nên không được phép xóa hoặc cập nhật lại";
							}
							else
							{
								kcbDangkySokham.DonGia = objSoKcb.DonGia;
								kcbDangkySokham.BnhanChitra = objSoKcb.BnhanChitra;
								kcbDangkySokham.BhytChitra = objSoKcb.BhytChitra;
								kcbDangkySokham.PtramBhyt = objSoKcb.PtramBhyt;
								kcbDangkySokham.PtramBhytGoc = objSoKcb.PtramBhytGoc;
								kcbDangkySokham.PhuThu = objSoKcb.PhuThu;
								kcbDangkySokham.TuTuc = objSoKcb.TuTuc;
								kcbDangkySokham.NguonThanhtoan = objSoKcb.NguonThanhtoan;
								kcbDangkySokham.IdLoaidoituongkcb = objSoKcb.IdLoaidoituongkcb;
								kcbDangkySokham.IdDoituongkcb = objSoKcb.IdDoituongkcb;
								kcbDangkySokham.MaDoituongkcb = objSoKcb.MaDoituongkcb;
								kcbDangkySokham.Noitru = objSoKcb.Noitru;
								kcbDangkySokham.IdGoi = objSoKcb.IdGoi;
								kcbDangkySokham.TrongGoi = objSoKcb.TrongGoi;
								kcbDangkySokham.IdNhanvien = objSoKcb.IdNhanvien;
								kcbDangkySokham.NgaySua = new DateTime?(globalVariables.SysDate);
								kcbDangkySokham.NguoiSua = globalVariables.UserName;
								kcbDangkySokham.IsNew = false;
								kcbDangkySokham.MarkOld();
								kcbDangkySokham.Save();
							}
						}
						else
						{
							new Delete().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbDangkySokham.Columns.TrangthaiThanhtoan).IsEqualTo(0).Execute();
						}
						if (objBuonggiuong != null)
						{
							objBuonggiuong.IdBenhnhan = objLuotkham.IdBenhnhan;
							objBuonggiuong.MaLuotkham = objLuotkham.MaLuotkham;
							noitru_nhapvien.NhapvienCapcuu(objBuonggiuong, objLuotkham);
							if (Utility.Int16Dbnull(objBuonggiuong.IdBuong) > -1 && Utility.Int16Dbnull(objBuonggiuong.IdGiuong) > -1)
							{
								noitru_nhapvien.PhanGiuongDieuTriCapcuu(objBuonggiuong, objLuotkham, ngaychuyenkhoa, Utility.Int16Dbnull(objBuonggiuong.IdBuong), Utility.Int16Dbnull(objBuonggiuong.IdGiuong));
							}
							objLuotkham.IdKhoanoitru = new short?(objBuonggiuong.IdKhoanoitru);
							objLuotkham.IdBuong = objBuonggiuong.IdBuong;
							objLuotkham.IdGiuong = objBuonggiuong.IdGiuong;
							objLuotkham.IdRavien = new long?(objBuonggiuong.Id);
							objLuotkham.IdNhapvien = new long?(objBuonggiuong.Id);
						}
						THU_VIEN_CHUNG.Log("TiepDonCapCuu", globalVariables.UserName, string.Format("Thêm mới bệnh nhân cấp cứu với mã lần khám {0} - ", objLuotkham.MaLuotkham), action.Insert, "UI");
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Lỗi:" + ex.Message);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0001C4CC File Offset: 0x0001A6CC
		public ActionResult PerformActionDeletePatientExam(SysTrace mytrace, string vMaLuotkham, int vPatientId, ref string errMsg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						KcbChidinhclCollection kcbChidinhclCollection = new KcbChidinhclController().FetchByQuery(KcbChidinhcl.CreateQuery().AddWhere(KcbChidinhcl.Columns.MaLuotkham, Comparison.Equals, vMaLuotkham));
						if (kcbChidinhclCollection.Count > 0)
						{
							errMsg = "Bệnh nhân đã được chỉ định cận lâm sàng nên bạn không thể xóa thông tin. Đề nghị hủy các phiếu chỉ định CLS trước khi xóa";
							return ActionResult.Exception;
						}
						KcbDonthuocCollection kcbDonthuocCollection = new KcbDonthuocController().FetchByQuery(KcbDonthuoc.CreateQuery().AddWhere(KcbDonthuoc.Columns.MaLuotkham, Comparison.Equals, vMaLuotkham));
						if (kcbDonthuocCollection.Count > 0)
						{
							errMsg = "Bệnh nhân đã được kê đơn thuốc nên bạn không thể xóa thông tin. Đề nghị hủy các đơn thuốc trước khi xóa";
							return ActionResult.Exception;
						}
						NoitruTamungCollection noitruTamungCollection = new NoitruTamungController().FetchByQuery(NoitruTamung.CreateQuery().AddWhere(NoitruTamung.Columns.MaLuotkham, Comparison.Equals, vMaLuotkham));
						if (noitruTamungCollection.Count > 0)
						{
							errMsg = "Bệnh nhân đã nộp tiền tạm ứng nên bạn không thể xóa thông tin. Đề nghị hủy thông tin tạm ứng trước khi xóa";
							return ActionResult.Exception;
						}
						KcbLuotkhamCollection kcbLuotkhamCollection = new KcbLuotkhamController().FetchByQuery(KcbLuotkham.CreateQuery().AddWhere(KcbLuotkham.Columns.IdBenhnhan, Comparison.Equals, vPatientId));
						SPs.SpKcbDeleteLuotkham(Utility.sDbnull(vMaLuotkham), new long?(Utility.Int64Dbnull(vPatientId))).Execute();
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_SUDUNGLAI_MALUOTKHAM_DAXOA", "0", false) == "1")
						{
							KcbDanhsachBenhnhan kcbDanhsachBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(vPatientId);
							new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(0).Set(KcbDmucLuotkham.Columns.UsedBy).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.StartTime).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(null).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(vMaLuotkham).And(KcbDmucLuotkham.Columns.Loai).IsEqualTo((kcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1).And(KcbDmucLuotkham.Columns.TrangThai).IsEqualTo(2).Execute();
						}
						if (kcbLuotkhamCollection.Count < 2)
						{
							new Delete().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(vPatientId).Execute();
						}
						if (mytrace != null)
						{
							mytrace.Desc = string.Format("Xóa Bệnh nhân ID={0}, Code={1}, Name={2}", vPatientId, vMaLuotkham, vMaLuotkham);
							mytrace.Lot = 0;
							mytrace.IsNew = true;
							mytrace.Save();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0001C7E0 File Offset: 0x0001A9E0
		public ActionResult KnXoaThongTinChiDinh(SysTrace mytrace, string vMaLuotkham, int vPatientId, ref string errMsg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						KnChidinhXnCollection knChidinhXnCollection = new KnChidinhXnController().FetchByQuery(KnChidinhXn.CreateQuery().AddWhere(KnChidinhXn.Columns.MaDangky, Comparison.Equals, vMaLuotkham));
						if (knChidinhXnCollection.Count > 0)
						{
							errMsg = "Bệnh nhân đã được chỉ định cận lâm sàng nên bạn không thể xóa thông tin. Đề nghị hủy các phiếu chỉ định CLS trước khi xóa";
							return ActionResult.Exception;
						}
						KnDangkyXnCollection knDangkyXnCollection = new KnDangkyXnController().FetchByQuery(KnDangkyXn.CreateQuery().AddWhere(KnDangkyXn.Columns.IdKhachhang, Comparison.Equals, vPatientId));
						SPs.SpKnDeleteDangKy(Utility.sDbnull(vMaLuotkham), new long?(Utility.Int64Dbnull(vPatientId))).Execute();
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_SUDUNGLAI_MALUOTKHAM_DAXOA", "0", false) == "1")
						{
							KnDanhsachKhachhang knDanhsachKhachhang = ReadOnlyRecord<KnDanhsachKhachhang>.FetchByID(vPatientId);
							new Update(KnDmucMadangky.Schema).Set(KnDmucMadangky.Columns.TrangThai).EqualTo(0).Set(KnDmucMadangky.Columns.UsedBy).EqualTo(DBNull.Value).Set(KnDmucMadangky.Columns.StartTime).EqualTo(DBNull.Value).Set(KnDmucMadangky.Columns.EndTime).EqualTo(null).Where(KnDmucMadangky.Columns.MaDangky).IsEqualTo(vMaLuotkham).And(KnDmucMadangky.Columns.Loai).IsEqualTo(1).And(KnDmucMadangky.Columns.TrangThai).IsEqualTo(2).Execute();
						}
						if (knDangkyXnCollection.Count < 2)
						{
							new Delete().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(vPatientId).Execute();
						}
						if (mytrace != null)
						{
							mytrace.Desc = string.Format("Xóa Bệnh nhân ID={0}, Code={1}, Name={2}", vPatientId, vMaLuotkham, vMaLuotkham);
							mytrace.Lot = 0;
							mytrace.IsNew = true;
							mytrace.Save();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0001CA98 File Offset: 0x0001AC98
		private decimal SumOfPaymentDetail_NGOAITRU(KcbThanhtoanChitiet[] objArrPaymentDetail)
		{
			decimal num = 0m;
			decimal num2 = (from loz in objArrPaymentDetail.AsEnumerable<KcbThanhtoanChitiet>()
			where loz.TuTuc == 0
			select loz).Sum((KcbThanhtoanChitiet c) => c.DonGia * Utility.DecimaltoDbnull(c.SoLuong));
			foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in objArrPaymentDetail)
			{
				if (kcbThanhtoanChitiet.TuTuc == 0)
				{
					num += Utility.Int32Dbnull(kcbThanhtoanChitiet.SoLuong) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia);
				}
			}
			return num;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0001CB6C File Offset: 0x0001AD6C
		public decimal LayThongPtramBHYT1(decimal v_decTotalPrice, KcbLuotkham objLuotkham, ref decimal PtramBHYT)
		{
			decimal result = 0m;
			if (!string.IsNullOrEmpty(objLuotkham.MaKcbbd) && THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb.Value))
			{
				if (objLuotkham.DungTuyen == 1)
				{
					if (objLuotkham.MaQuyenloi.ToString() == "1" || objLuotkham.MaQuyenloi.ToString() == "2")
					{
						result = 0m;
						PtramBHYT = 100m;
					}
					else
					{
						string gv_strTuyenBHYT = globalVariables.gv_strTuyenBHYT;
						if (gv_strTuyenBHYT != null)
						{
							if (gv_strTuyenBHYT == "TUYEN1")
							{
								if (v_decTotalPrice >= objLuotkham.LuongCoban * 15m / 100m)
								{
									SqlQuery sqlQuery = new Select().From(DmucDoituongbhyt.Schema).Where(DmucDoituongbhyt.Columns.IdDoituongKcb).IsEqualTo(objLuotkham.IdDoituongKcb).And(DmucDoituongbhyt.Columns.MaDoituongbhyt).IsEqualTo(objLuotkham.MaDoituongBhyt);
									DmucDoituongbhyt dmucDoituongbhyt = sqlQuery.ExecuteSingle<DmucDoituongbhyt>();
									if (dmucDoituongbhyt != null)
									{
										PtramBHYT = Utility.DecimaltoDbnull(dmucDoituongbhyt.PhantramBhyt, 0);
										result = v_decTotalPrice * (100m - Utility.DecimaltoDbnull(dmucDoituongbhyt.PhantramBhyt, 0)) / 100m;
									}
								}
								else
								{
									PtramBHYT = 100m;
									result = 0m;
								}
								goto IL_44C;
							}
							if (gv_strTuyenBHYT == "TW")
							{
								SqlQuery sqlQuery = new Select().From(DmucDoituongbhyt.Schema).Where(DmucDoituongbhyt.Columns.IdDoituongKcb).IsEqualTo(objLuotkham.IdDoituongKcb).And(DmucDoituongbhyt.Columns.MaDoituongbhyt).IsEqualTo(objLuotkham.MaDoituongBhyt);
								DmucDoituongbhyt dmucDoituongbhyt2 = sqlQuery.ExecuteSingle<DmucDoituongbhyt>();
								if (dmucDoituongbhyt2 != null)
								{
									PtramBHYT = Utility.DecimaltoDbnull(dmucDoituongbhyt2.PhantramBhyt, 0);
									result = v_decTotalPrice * (100m - Utility.DecimaltoDbnull(dmucDoituongbhyt2.PhantramBhyt, 0)) / 100m;
								}
								goto IL_44C;
							}
						}
						if (v_decTotalPrice >= objLuotkham.LuongCoban * 15m / 100m)
						{
							SqlQuery sqlQuery = new Select().From(DmucDoituongbhyt.Schema).Where(DmucDoituongbhyt.Columns.IdDoituongKcb).IsEqualTo(objLuotkham.IdDoituongKcb).And(DmucDoituongbhyt.Columns.MaDoituongbhyt).IsEqualTo(objLuotkham.MaDoituongBhyt);
							DmucDoituongbhyt dmucDoituongbhyt = sqlQuery.ExecuteSingle<DmucDoituongbhyt>();
							if (dmucDoituongbhyt != null)
							{
								PtramBHYT = Utility.DecimaltoDbnull(dmucDoituongbhyt.PhantramBhyt, 0);
								result = v_decTotalPrice * (100m - Utility.DecimaltoDbnull(dmucDoituongbhyt.PhantramBhyt, 0)) / 100m;
							}
						}
						else
						{
							PtramBHYT = 100m;
							result = 0m;
						}
						IL_44C:;
					}
				}
				else
				{
					DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)objLuotkham.IdDoituongKcb);
					if (dmucDoituongkcb != null)
					{
						result = v_decTotalPrice * (100m - Utility.DecimaltoDbnull(dmucDoituongkcb.PhantramTraituyen)) / 100m;
						PtramBHYT = Utility.DecimaltoDbnull(dmucDoituongkcb.PhantramTraituyen, 0);
					}
				}
			}
			else
			{
				DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)objLuotkham.IdDoituongKcb);
				if (dmucDoituongkcb != null)
				{
					result = v_decTotalPrice * (100 - Utility.Int32Dbnull(dmucDoituongkcb.PhantramDungtuyen, 0)) / 100m;
				}
				PtramBHYT = Utility.DecimaltoDbnull(dmucDoituongkcb.PhantramDungtuyen, 0);
			}
			return result;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0001D0A8 File Offset: 0x0001B2A8
		public void XuLyChiKhauDacBietBHYT(KcbLuotkham objLuotkham, decimal v_DiscountRate)
		{
			KcbThanhtoanCollection kcbThanhtoanCollection = new KcbThanhtoanController().FetchByQuery(KcbThanhtoan.CreateQuery().AddWhere(KcbThanhtoan.Columns.MaLuotkham, Comparison.Equals, objLuotkham.MaLuotkham).AND(KcbThanhtoan.Columns.IdBenhnhan, Comparison.Equals, objLuotkham.IdBenhnhan));
			foreach (KcbThanhtoan kcbThanhtoan in kcbThanhtoanCollection)
			{
				KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new KcbThanhtoanChitietController().FetchByQuery(KcbThanhtoanChitiet.CreateQuery().AddWhere(KcbThanhtoanChitiet.Columns.IdThanhtoan, Comparison.Equals, kcbThanhtoan.IdThanhtoan).AND(KcbThanhtoanChitiet.Columns.TuTuc, Comparison.Equals, 0));
				string val = "DT";
				DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)objLuotkham.IdDoituongKcb);
				if (dmucDoituongkcb != null)
				{
					string maDoituongKcb = dmucDoituongkcb.MaDoituongKcb;
					if (maDoituongKcb == null)
					{
						goto IL_F5;
					}
					if (!(maDoituongKcb == "BHYT"))
					{
						goto IL_F5;
					}
					if (Utility.Int32Dbnull(objLuotkham.DungTuyen, "0") == 1)
					{
						val = "DT";
					}
					else
					{
						val = "TT";
					}
					goto IL_FE;
					IL_F5:
					val = "KHAC";
				}
				IL_FE:
				foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in kcbThanhtoanChitietCollection)
				{
					SqlQuery sqlQuery = new Select().From(DmucBhytChitraDacbiet.Schema).Where(DmucBhytChitraDacbiet.Columns.IdDichvuChitiet).IsEqualTo(kcbThanhtoanChitiet.IdChitietdichvu).And(DmucBhytChitraDacbiet.Columns.MaLoaithanhtoan).IsEqualTo(kcbThanhtoanChitiet.IdLoaithanhtoan).And(DmucBhytChitraDacbiet.Columns.DungtuyenTraituyen).IsEqualTo(val).And(DmucBhytChitraDacbiet.Columns.MaDoituongKcb).IsEqualTo(objLuotkham.MaDoituongKcb);
					DmucBhytChitraDacbiet dmucBhytChitraDacbiet = sqlQuery.ExecuteSingle<DmucBhytChitraDacbiet>();
					if (dmucBhytChitraDacbiet != null)
					{
						this.log.Info("Neu trong ton tai trong bang cau hinh chi tiet chiet khau void Id_Chitiet=" + kcbThanhtoanChitiet.IdChitiet);
						kcbThanhtoanChitiet.PtramBhyt = dmucBhytChitraDacbiet.TileGiam;
						kcbThanhtoanChitiet.BhytChitra = THU_VIEN_CHUNG.TinhBhytChitra(dmucBhytChitraDacbiet.TileGiam, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
						kcbThanhtoanChitiet.BnhanChitra = THU_VIEN_CHUNG.TinhBnhanChitra(dmucBhytChitraDacbiet.TileGiam, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
					}
					else
					{
						kcbThanhtoanChitiet.PtramBhyt = v_DiscountRate;
						kcbThanhtoanChitiet.BhytChitra = THU_VIEN_CHUNG.TinhBhytChitra(v_DiscountRate, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
						kcbThanhtoanChitiet.BnhanChitra = THU_VIEN_CHUNG.TinhBnhanChitra(v_DiscountRate, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
					}
					this.log.Info("Thuc hien viec cap nhap thong tin lai gia can phai xem lại gia truoc khi thanh toan");
				}
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0001D3C4 File Offset: 0x0001B5C4
		private string LayChiKhauChiTiet()
		{
			string result = "KHONG";
			SqlQuery sqlQuery = new Select().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo("PTRAM_CHITIET");
			SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
			if (sysSystemParameter != null)
			{
				result = sysSystemParameter.SValue;
			}
			return result;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0001D41C File Offset: 0x0001B61C
		private void UpdateTrangThaiBangChucNang(KcbThanhtoan objPayment, KcbThanhtoanChitiet objPaymentDetail)
		{
			using (TransactionScope transactionScope = new TransactionScope())
			{
				switch (objPaymentDetail.IdLoaithanhtoan)
				{
				case 0:
					new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.IdThanhtoan).EqualTo(objPayment.IdThanhtoan).Set(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).EqualTo(1).Set(KcbChidinhclsChitiet.Columns.NgayThanhtoan).EqualTo(objPayment.NgayThanhtoan).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(objPaymentDetail.IdChitietdichvu).Execute();
					new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.IdThanhtoan).EqualTo(objPayment.IdThanhtoan).Set(KcbDangkyKcb.Columns.TrangthaiThanhtoan).EqualTo(1).Set(KcbDangkyKcb.Columns.NgayThanhtoan).EqualTo(objPayment.NgayThanhtoan).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(objPaymentDetail.IdPhieu).And(KcbDangkyKcb.Columns.LaPhidichvukemtheo).IsEqualTo(1).Execute();
					break;
				case 1:
					new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.IdThanhtoan).EqualTo(objPayment.IdThanhtoan).Set(KcbDangkyKcb.Columns.TrangthaiThanhtoan).EqualTo(1).Set(KcbDangkyKcb.Columns.NgayThanhtoan).EqualTo(objPayment.NgayThanhtoan).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(objPaymentDetail.IdPhieu).Execute();
					break;
				case 2:
					new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.IdThanhtoan).EqualTo(objPayment.IdThanhtoan).Set(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).EqualTo(1).Set(KcbChidinhclsChitiet.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbChidinhclsChitiet.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbChidinhclsChitiet.Columns.NgayThanhtoan).EqualTo(objPayment.NgayThanhtoan).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(objPaymentDetail.IdChitietdichvu).Execute();
					break;
				case 3:
					new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdThanhtoan).EqualTo(objPayment.IdThanhtoan).Set(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).EqualTo(1).Set(KcbDonthuocChitiet.Columns.NgayThanhtoan).EqualTo(objPayment.NgayThanhtoan).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(objPaymentDetail.IdChitietdichvu).Execute();
					break;
				case 5:
					new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdThanhtoan).EqualTo(objPayment.IdThanhtoan).Set(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).EqualTo(1).Set(KcbDonthuocChitiet.Columns.NgayThanhtoan).EqualTo(objPayment.NgayThanhtoan).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(objPaymentDetail.IdChitietdichvu).Execute();
					break;
				}
				transactionScope.Complete();
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0001D7A4 File Offset: 0x0001B9A4
		public DataTable LayChiDinhCLS_KhongKham(string MaLuotkham, int IdBenhnhan, int ExamID)
		{
			return SPs.KcbTiepdonLaychidinhclsKhongquaphongkham(MaLuotkham, new int?(IdBenhnhan), new int?(200)).GetDataSet().Tables[0];
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0001D7DC File Offset: 0x0001B9DC
		public DataTable LayDsachDvuKCB(string MaLuotkham, long IdBenhnhan)
		{
			return SPs.KcbLaydanhsachdangkyphongkhamTheoIdCode(MaLuotkham, new long?(IdBenhnhan)).GetDataSet().Tables[0];
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0001D80C File Offset: 0x0001BA0C
		public DataTable LayThongtinInphieuKcb(int regID)
		{
			return SPs.KcbTiepdonInphieukcb(new int?(regID)).GetDataSet().Tables[0];
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0001D83C File Offset: 0x0001BA3C
		public DataTable LayDsachBnhanChoKham()
		{
			return SPs.KcbTiepdonLaydsachBnhanchokham(new DateTime?(globalVariables.SysDate), globalVariables.MA_KHOA_THIEN).GetDataSet().Tables[0];
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0001D874 File Offset: 0x0001BA74
		private void UpdatePatientInfo(KcbDanhsachBenhnhan objKcbDanhsachBenhnhan)
		{
			using (TransactionScope transactionScope = new TransactionScope())
			{
				new Update(KcbDanhsachBenhnhan.Schema).Set(KcbDanhsachBenhnhan.Columns.TenBenhnhan).EqualTo(objKcbDanhsachBenhnhan.TenBenhnhan).Set(KcbDanhsachBenhnhan.Columns.GioiTinh).EqualTo(objKcbDanhsachBenhnhan.GioiTinh).Set(KcbDanhsachBenhnhan.Columns.IdGioitinh).EqualTo(objKcbDanhsachBenhnhan.IdGioitinh).Set(KcbDanhsachBenhnhan.Columns.DiachiBhyt).EqualTo(objKcbDanhsachBenhnhan.DiachiBhyt).Set(KcbDanhsachBenhnhan.Columns.DiaChi).EqualTo(objKcbDanhsachBenhnhan.DiaChi).Set(KcbDanhsachBenhnhan.Columns.NamSinh).EqualTo(objKcbDanhsachBenhnhan.NamSinh).Set(KcbDanhsachBenhnhan.Columns.NgheNghiep).EqualTo(objKcbDanhsachBenhnhan.NgheNghiep).Set(KcbDanhsachBenhnhan.Columns.Email).EqualTo(objKcbDanhsachBenhnhan.Email).Set(KcbDanhsachBenhnhan.Columns.MaQuocgia).EqualTo(objKcbDanhsachBenhnhan.MaQuocgia).Set(KcbDanhsachBenhnhan.Columns.MaTinhThanhpho).EqualTo(objKcbDanhsachBenhnhan.MaTinhThanhpho).Set(KcbDanhsachBenhnhan.Columns.MaQuanhuyen).EqualTo(objKcbDanhsachBenhnhan.MaQuanhuyen).Set(KcbDanhsachBenhnhan.Columns.DienThoai).EqualTo(objKcbDanhsachBenhnhan.DienThoai).Set(KcbDanhsachBenhnhan.Columns.CoQuan).EqualTo(objKcbDanhsachBenhnhan.CoQuan).Set(KcbDanhsachBenhnhan.Columns.NgaySinh).EqualTo(objKcbDanhsachBenhnhan.NgaySinh).Set(KcbDanhsachBenhnhan.Columns.Cmt).EqualTo(objKcbDanhsachBenhnhan.Cmt).Set(KcbDanhsachBenhnhan.Columns.NgayTiepdon).EqualTo(objKcbDanhsachBenhnhan.NgayTiepdon).Set(KcbDanhsachBenhnhan.Columns.NgaySua).EqualTo(objKcbDanhsachBenhnhan.NgaySua).Set(KcbDanhsachBenhnhan.Columns.NguoiSua).EqualTo(objKcbDanhsachBenhnhan.NguoiSua).Set(KcbDanhsachBenhnhan.Columns.DanToc).EqualTo(objKcbDanhsachBenhnhan.DanToc).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(objKcbDanhsachBenhnhan.IdBenhnhan).Execute();
				transactionScope.Complete();
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0001DA98 File Offset: 0x0001BC98
		public ActionResult ThemmoiLuotkham(SysTrace mytrace, KcbDanhsachBenhnhan objKcbDanhsachBenhnhan, KcbLuotkham objLuotkham, KcbDangkyKcb objKcbDangkyKcb, KcbDangkySokham objSoKCB, int KieuKham, ref long id_kham, ref string Msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						StoredProcedure storedProcedure = SPs.SpKcbCapnhatBenhnhan(new long?(objKcbDanhsachBenhnhan.IdBenhnhan), objKcbDanhsachBenhnhan.TenBenhnhan, objKcbDanhsachBenhnhan.NgaySinh, objKcbDanhsachBenhnhan.NamSinh, objKcbDanhsachBenhnhan.IdGioitinh, objKcbDanhsachBenhnhan.GioiTinh, objKcbDanhsachBenhnhan.DiaChi, objKcbDanhsachBenhnhan.DiachiBhyt, objKcbDanhsachBenhnhan.MaQuocgia, objKcbDanhsachBenhnhan.MaTinhThanhpho, objKcbDanhsachBenhnhan.MaQuanhuyen, objKcbDanhsachBenhnhan.NgheNghiep, objKcbDanhsachBenhnhan.CoQuan, objKcbDanhsachBenhnhan.Cmt, objKcbDanhsachBenhnhan.DanToc, objKcbDanhsachBenhnhan.TonGiao, objKcbDanhsachBenhnhan.Email, objKcbDanhsachBenhnhan.NguoiLienhe, objKcbDanhsachBenhnhan.DiachiLienhe, objKcbDanhsachBenhnhan.DienthoaiLienhe, objKcbDanhsachBenhnhan.DienThoai, objKcbDanhsachBenhnhan.Fax, objKcbDanhsachBenhnhan.SoTiemchungQg, new DateTime?(objKcbDanhsachBenhnhan.NgayTiepdon), objKcbDanhsachBenhnhan.NguoiTiepdon, objKcbDanhsachBenhnhan.NgaySua, objKcbDanhsachBenhnhan.NguoiSua, objKcbDanhsachBenhnhan.IpMaysua, objKcbDanhsachBenhnhan.TenMaysua);
						storedProcedure.Execute();
						KcbLichsuDoituongKcb kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
						kcbLichsuDoituongKcb.IdBenhnhan = objKcbDanhsachBenhnhan.IdBenhnhan;
						kcbLichsuDoituongKcb.MaLuotkham = objLuotkham.MaLuotkham;
						kcbLichsuDoituongKcb.NgayHieuluc = objLuotkham.NgayTiepdon;
						kcbLichsuDoituongKcb.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
						kcbLichsuDoituongKcb.MaDoituongKcb = objLuotkham.MaDoituongKcb;
						kcbLichsuDoituongKcb.IdLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
						kcbLichsuDoituongKcb.MatheBhyt = objLuotkham.MatheBhyt;
						kcbLichsuDoituongKcb.PtramBhyt = objLuotkham.PtramBhyt;
						kcbLichsuDoituongKcb.PtramBhytGoc = objLuotkham.PtramBhytGoc;
						kcbLichsuDoituongKcb.NgaybatdauBhyt = objLuotkham.NgaybatdauBhyt;
						kcbLichsuDoituongKcb.NgayketthucBhyt = objLuotkham.NgayketthucBhyt;
						kcbLichsuDoituongKcb.NoicapBhyt = objLuotkham.NoicapBhyt;
						kcbLichsuDoituongKcb.MaNoicapBhyt = objLuotkham.MaNoicapBhyt;
						kcbLichsuDoituongKcb.MaDoituongBhyt = objLuotkham.MaDoituongBhyt;
						kcbLichsuDoituongKcb.MaQuyenloi = objLuotkham.MaQuyenloi;
						kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = objLuotkham.NoiDongtrusoKcbbd;
						kcbLichsuDoituongKcb.MaKcbbd = objLuotkham.MaKcbbd;
						kcbLichsuDoituongKcb.TrangthaiNoitru = new byte?(0);
						kcbLichsuDoituongKcb.DungTuyen = objLuotkham.DungTuyen;
						kcbLichsuDoituongKcb.Cmt = objLuotkham.Cmt;
						kcbLichsuDoituongKcb.IdRavien = new long?(-1L);
						kcbLichsuDoituongKcb.IdBuong = new short?(-1);
						kcbLichsuDoituongKcb.IdGiuong = new short?(-1);
						kcbLichsuDoituongKcb.IdKhoanoitru = new short?(-1);
						kcbLichsuDoituongKcb.NguoiTao = globalVariables.UserName;
						kcbLichsuDoituongKcb.NgayTao = new DateTime?(globalVariables.SysDate);
						storedProcedure = SPs.SpKCBThemmoiLichsuDoituongKCB(new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb), new long?(kcbLichsuDoituongKcb.IdBenhnhan), kcbLichsuDoituongKcb.MaLuotkham, new DateTime?(kcbLichsuDoituongKcb.NgayHieuluc), kcbLichsuDoituongKcb.NgayHethieuluc, kcbLichsuDoituongKcb.IdDoituongKcb, kcbLichsuDoituongKcb.MaDoituongKcb, kcbLichsuDoituongKcb.IdLoaidoituongKcb, kcbLichsuDoituongKcb.MatheBhyt, kcbLichsuDoituongKcb.PtramBhyt, kcbLichsuDoituongKcb.PtramBhytGoc, kcbLichsuDoituongKcb.NgaybatdauBhyt, kcbLichsuDoituongKcb.NgayketthucBhyt, kcbLichsuDoituongKcb.NoicapBhyt, kcbLichsuDoituongKcb.MaNoicapBhyt, kcbLichsuDoituongKcb.MaDoituongBhyt, kcbLichsuDoituongKcb.MaQuyenloi, kcbLichsuDoituongKcb.NoiDongtrusoKcbbd, kcbLichsuDoituongKcb.MaKcbbd, kcbLichsuDoituongKcb.TrangthaiNoitru, kcbLichsuDoituongKcb.DungTuyen, kcbLichsuDoituongKcb.Cmt, kcbLichsuDoituongKcb.IdRavien, kcbLichsuDoituongKcb.IdBuong, kcbLichsuDoituongKcb.IdGiuong, kcbLichsuDoituongKcb.IdKhoanoitru, kcbLichsuDoituongKcb.GiayBhyt, kcbLichsuDoituongKcb.MadtuongSinhsong, kcbLichsuDoituongKcb.DiachiBhyt, kcbLichsuDoituongKcb.TrangthaiCapcuu, kcbLichsuDoituongKcb.NguoiTao, kcbLichsuDoituongKcb.NgayTao);
						storedProcedure.Execute();
						this.log.Trace("2. Đã thêm mới Lịch sử đối tượng KCB của Bệnh nhân");
						kcbLichsuDoituongKcb.IdLichsuDoituongKcb = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
						objLuotkham.IdBenhnhan = objKcbDanhsachBenhnhan.IdBenhnhan;
						objLuotkham.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
						objLuotkham.SttKham = new int?(THU_VIEN_CHUNG.LaySTTKhamTheoDoituong(objLuotkham.IdDoituongKcb));
						objLuotkham.NgayTao = globalVariables.SysDate;
						objLuotkham.NguoiTao = globalVariables.UserName;
						storedProcedure = SPs.SpKcbThemmoiLuotkham(objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan), new DateTime?(objLuotkham.NgayTiepdon), objLuotkham.NguoiTiepdon, new int?(objLuotkham.Tuoi), new byte?(objLuotkham.LoaiTuoi), new short?(objLuotkham.IdDoituongKcb), objLuotkham.MadoituongGia, objLuotkham.MaDoituongKcb, objLuotkham.IdLoaidoituongKcb, objLuotkham.PtramBhytGoc, objLuotkham.PtramBhyt, objLuotkham.MatheBhyt, objLuotkham.NgaybatdauBhyt, objLuotkham.NgayketthucBhyt, objLuotkham.NoicapBhyt, objLuotkham.MaNoicapBhyt, objLuotkham.MaDoituongBhyt, objLuotkham.MaQuyenloi, objLuotkham.NoiDongtrusoKcbbd, objLuotkham.MaKcbbd, objLuotkham.DungTuyen, objLuotkham.Cmt, objLuotkham.LuongCoban, objLuotkham.TrangthaiCapcuu, objLuotkham.TrieuChung, new byte?(objLuotkham.HienthiBaocao), objLuotkham.IdKhoatiepnhan, objLuotkham.SolanKham, objLuotkham.SttKham, objLuotkham.Noitru, objLuotkham.MaKhoaThuchien, objLuotkham.DiaChi, objLuotkham.DiachiBhyt, objLuotkham.IdBenhvienDen, objLuotkham.TthaiChuyenden, objLuotkham.ChandoanChuyenden, objLuotkham.TrangthaiNgoaitru, new byte?(objLuotkham.TrangthaiNoitru), new byte?(objLuotkham.Locked), objLuotkham.TthaiThopNoitru, objLuotkham.TthaiThanhtoannoitru, objLuotkham.NoiGioithieu, objLuotkham.Email, objLuotkham.NhomBenhnhan, objLuotkham.GiayBhyt, objLuotkham.NgayDu5nam, objLuotkham.MadtuongSinhsong, objLuotkham.IpMaytao, objLuotkham.TenMaytao, objLuotkham.IdLichsuDoituongKcb, objLuotkham.CachTao, objLuotkham.KieuKham, objLuotkham.MotaThem, new DateTime?(objLuotkham.NgayTao), objLuotkham.NguoiTao, objLuotkham.LastActionName, objLuotkham.SoBenhAn);
						storedProcedure.Execute();
						this.log.Trace("3. Đã thêm mới Lượt khám Bệnh nhân");
						DataTable dataTable = SPs.SpKcbKiemtraTrungMaLuotkham(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham).GetDataSet().Tables[0];
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							this.log.Trace("3.1 Đã phát hiện trùng mã Bệnh nhân-->Lấy lại mã mới");
							string text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1);
							SPs.SpKcbCapnhatLuotkhamMaluotkham(text, objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan)).Execute();
							SPs.SpKcbCapnhatMaluotkhamLichsudoituongKcb(text, new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb)).Execute();
							this.log.Trace("3.2 Đã Cập nhật lại mã lượt khám mới");
							objLuotkham.MaLuotkham = text;
						}
						SPs.SpKcbCapnhatDmucLuotkham(objLuotkham.MaLuotkham, new byte?((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1), new byte?(1), new byte?(2), globalVariables.UserName).Execute();
						this.log.Trace("4. Đã đánh dấu mã lượt khám đã được sử dụng trong hệ thống");
						if (objSoKCB != null)
						{
							objSoKCB.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
							objSoKCB.IdBenhnhan = (long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
							dataTable = SPs.SpKcbKiemtraDangkySoKCB(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham).GetDataSet().Tables[0];
							if (dataTable == null || dataTable.Rows.Count <= 0)
							{
								objSoKCB.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
								objSoKCB.NgayTao = globalVariables.SysDate;
								objSoKCB.NguoiTao = globalVariables.UserName;
								storedProcedure = SPs.SpKcbThemmoiDangkySokham(new long?(objSoKCB.IdSokcb), new long?(objSoKCB.IdBenhnhan), objSoKCB.MaLuotkham, objSoKCB.MaSokcb, new decimal?(objSoKCB.DonGia), new decimal?(objSoKCB.BhytChitra), new decimal?(objSoKCB.BnhanChitra), new decimal?(objSoKCB.PtramBhytGoc), new decimal?(objSoKCB.PtramBhyt), new decimal?(objSoKCB.PhuThu), new byte?(objSoKCB.TrangthaiThanhtoan), objSoKCB.IdThanhtoan, objSoKCB.NgayThanhtoan, objSoKCB.NguoiThanhtoan, new byte?(objSoKCB.TuTuc), objSoKCB.MaDoituongkcb, new short?(objSoKCB.IdDoituongkcb), new byte?(objSoKCB.IdLoaidoituongkcb), new short?(objSoKCB.IdKhoakcb), objSoKCB.IdNhanvien, objSoKCB.IdGoi, objSoKCB.TrongGoi, objSoKCB.NguonThanhtoan, objSoKCB.Noitru, objSoKCB.IdLichsuDoituongKcb, objSoKCB.MatheBhyt, new DateTime?(objSoKCB.NgayTao), objSoKCB.NguoiTao);
								storedProcedure.Execute();
								this.log.Trace("4.1 Đã thêm mới đăng ký sổ khám của Bệnh nhân");
								objSoKCB.IdSokcb = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
							}
							else if (Utility.Int64Dbnull(dataTable.Rows[0]["Id_Thanhtoan"], 0) > 0L)
							{
								this.log.Trace("Đã thu tiền sổ khám của Bệnh nhân nên không được phép xóa hoặc cập nhật lại");
							}
							else
							{
								SPs.SpKcbCapnhatDangkySokham(new long?(Utility.Int64Dbnull(dataTable.Rows[0]["trangthai_thanhtoan"], 0)), Utility.sDbnull(dataTable.Rows[0]["ma_sokcb"], 0), new decimal?(objSoKCB.DonGia), new decimal?(objSoKCB.BhytChitra), new decimal?(objSoKCB.BnhanChitra), new decimal?(objSoKCB.PtramBhytGoc), new decimal?(objSoKCB.PtramBhyt), new decimal?(objSoKCB.PhuThu), new byte?(objSoKCB.TuTuc), objSoKCB.MaDoituongkcb, new short?(objSoKCB.IdDoituongkcb), new byte?(objSoKCB.IdLoaidoituongkcb), new short?(objSoKCB.IdKhoakcb), objSoKCB.IdNhanvien, objSoKCB.IdGoi, objSoKCB.TrongGoi, objSoKCB.NguonThanhtoan, objSoKCB.Noitru, objSoKCB.IdLichsuDoituongKcb, objSoKCB.MatheBhyt, new DateTime?(globalVariables.SysDate), globalVariables.UserName).Execute();
								this.log.Trace("4.1 Đã cập nhật đăng ký sổ khám của Bệnh nhân");
							}
						}
						else
						{
							SPs.SpKcbXoaDangkySokham(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham).Execute();
							this.log.Trace("4.1 Đã xóa đăng ký sổ khám của Bệnh nhân");
						}
						if (objKcbDangkyKcb != null)
						{
							objKcbDangkyKcb.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
							objKcbDangkyKcb.IdBenhnhan = (long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
							objKcbDangkyKcb.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
							id_kham = this.AddRegExam(objKcbDangkyKcb, objLuotkham, false, KieuKham);
							this.log.Trace("5. Đã đăng ký dịch vụ KCB cho Bệnh nhân");
						}
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0001E598 File Offset: 0x0001C798
		public ActionResult ThemmoiLuotkham(KcbDanhsachBenhnhan objKcbDanhsachBenhnhan, KcbLuotkham objLuotkham, ref string MaLuotkham)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						this.UpdatePatientInfo(objKcbDanhsachBenhnhan);
						SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsNotEqualTo(objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham);
						if (sqlQuery.GetRecordCount() > 0)
						{
							objLuotkham.MaLuotkham = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1);
						}
						objLuotkham.IsNew = true;
						objLuotkham.Save();
						new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(2).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(DateTime.Now).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbDmucLuotkham.Columns.Loai).IsEqualTo((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1).And(KcbDmucLuotkham.Columns.TrangThai).IsLessThanOrEqualTo(1).And(KcbDmucLuotkham.Columns.Nam).IsEqualTo(globalVariables.SysDate.Year).And(KcbDmucLuotkham.Columns.UsedBy).IsLessThanOrEqualTo(globalVariables.UserName).Execute();
						MaLuotkham = objLuotkham.MaLuotkham;
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0001E7B0 File Offset: 0x0001C9B0
		public ActionResult ThemmoiDangkyKiemnghiem(KnDanhsachKhachhang objKcbDanhsachBenhnhan, KnDangkyXn objLuotkham, ref string Msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objKcbDanhsachBenhnhan.IsNew = true;
						objKcbDanhsachBenhnhan.Save();
						objLuotkham.IdKhachhang = objKcbDanhsachBenhnhan.IdKhachhang;
						objLuotkham.NgayTao = new DateTime?(globalVariables.SysDate);
						objLuotkham.NguoiTao = globalVariables.UserName;
						objLuotkham.IsNew = true;
						objLuotkham.Save();
						SqlQuery sqlQuery = new Select().From(KnDangkyXn.Schema).Where(KnDangkyXn.Columns.IdKhachhang).IsNotEqualTo(objLuotkham.IdKhachhang).And(KnDangkyXn.Columns.MaDangky).IsEqualTo(objLuotkham.MaDangky);
						if (sqlQuery.GetRecordCount() > 0)
						{
							string text = THU_VIEN_CHUNG.KN_SINH_MADANGKY(1);
							new Update(KnDangkyXn.Schema).Set(KnDangkyXn.Columns.MaDangky).EqualTo(text).Where(KnDangkyXn.Columns.IdKhachhang).IsEqualTo(objLuotkham.IdKhachhang).And(KnDangkyXn.Columns.MaDangky).IsEqualTo(objLuotkham.MaDangky).Execute();
							objLuotkham.MaDangky = text;
						}
						new Update(KnDmucMadangky.Schema).Set(KnDmucMadangky.Columns.TrangThai).EqualTo(2).Set(KnDmucMadangky.Columns.EndTime).EqualTo(DateTime.Now).Where(KnDmucMadangky.Columns.MaDangky).IsEqualTo(objLuotkham.MaDangky).And(KnDmucMadangky.Columns.TrangThai).IsLessThanOrEqualTo(1).And(KnDmucMadangky.Columns.Loai).IsEqualTo(1).And(KnDmucMadangky.Columns.UsedBy).IsLessThanOrEqualTo(globalVariables.UserName).Execute();
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("loi trong qua trinh cap nhap thong tin them moi thong tin benh nhan tiep don {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0001E9F8 File Offset: 0x0001CBF8
		public ActionResult ThemmoiKhachhangDangkyKiemnghiem(KcbDanhsachBenhnhan objKcbDanhsachBenhnhan, KcbLuotkham objLuotkham, ref string Msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objKcbDanhsachBenhnhan.IsNew = true;
						objKcbDanhsachBenhnhan.Save();
						objLuotkham.IdBenhnhan = objKcbDanhsachBenhnhan.IdBenhnhan;
						objLuotkham.SoBenhAn = string.Empty;
						objLuotkham.SttKham = new int?(THU_VIEN_CHUNG.LaySTTKhamTheoDoituong(objLuotkham.IdDoituongKcb));
						objLuotkham.NgayTao = globalVariables.SysDate;
						objLuotkham.NguoiTao = globalVariables.UserName;
						objLuotkham.IsNew = true;
						objLuotkham.Save();
						SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsNotEqualTo(objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham);
						if (sqlQuery.GetRecordCount() > 0)
						{
							string text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1);
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.MaLuotkham).EqualTo(text).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).Execute();
							objLuotkham.MaLuotkham = text;
						}
						new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(2).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(DateTime.Now).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbDmucLuotkham.Columns.TrangThai).IsLessThanOrEqualTo(1).And(KcbDmucLuotkham.Columns.Loai).IsEqualTo((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1).And(KcbDmucLuotkham.Columns.UsedBy).IsLessThanOrEqualTo(globalVariables.UserName).Execute();
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("loi trong qua trinh cap nhap thong tin them moi thong tin benh nhan tiep don {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0001ECA8 File Offset: 0x0001CEA8
		public ActionResult DangkymauKiemnghiem(KnDanhsachKhachhang objKhachhang, KnDangkyXn objDangkyXn, ref string msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objKhachhang.Save();
						objDangkyXn.MarkOld();
						objDangkyXn.IsNew = false;
						objDangkyXn.Save();
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh update thong tin benh nhan {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0001ED58 File Offset: 0x0001CF58
		public ActionResult CapnhatDangkymauKiemnghiem(KcbDanhsachBenhnhan objKcbDanhsachBenhnhan, KcbLuotkham objLuotkham, ref string Msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objKcbDanhsachBenhnhan.Save();
						objLuotkham.MarkOld();
						objLuotkham.IsNew = false;
						objLuotkham.Save();
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh update thong tin benh nhan {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0001EE08 File Offset: 0x0001D008
		public ActionResult ThemLuotDangkyKiemnghiem(KcbDanhsachBenhnhan objKcbDanhsachBenhnhan, KcbLuotkham objLuotkham, ref string Msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objKcbDanhsachBenhnhan.Save();
						SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsNotEqualTo(objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham);
						if (sqlQuery.GetRecordCount() > 0)
						{
							objLuotkham.MaLuotkham = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1);
						}
						objLuotkham.IsNew = true;
						objLuotkham.Save();
						new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(2).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(DateTime.Now).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbDmucLuotkham.Columns.Loai).IsEqualTo((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1).And(KcbDmucLuotkham.Columns.TrangThai).IsLessThanOrEqualTo(1).And(KcbDmucLuotkham.Columns.Nam).IsEqualTo(globalVariables.SysDate.Year).And(KcbDmucLuotkham.Columns.UsedBy).IsLessThanOrEqualTo(globalVariables.UserName).Execute();
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0001F018 File Offset: 0x0001D218
		public ActionResult ThemLanDangkyKiemnghiem(KnDanhsachKhachhang objKcbDanhsachBenhnhan, KnDangkyXn objLuotkham, ref string Msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objKcbDanhsachBenhnhan.Save();
						SqlQuery sqlQuery = new Select().From(KnDangkyXn.Schema).Where(KnDangkyXn.Columns.IdKhachhang).IsNotEqualTo(objLuotkham.IdKhachhang).And(KnDangkyXn.Columns.MaDangky).IsEqualTo(objLuotkham.MaDangky);
						if (sqlQuery.GetRecordCount() > 0)
						{
							objLuotkham.MaDangky = THU_VIEN_CHUNG.KN_SINH_MADANGKY(1);
						}
						objLuotkham.IsNew = true;
						objLuotkham.Save();
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0001F110 File Offset: 0x0001D310
		public ActionResult ThemmoiBenhnhan(SysTrace mytrace, KcbDanhsachBenhnhan objKcbDanhsachBenhnhan, KcbLuotkham objLuotkham, KcbDangkyKcb objKcbDangkyKcb, KcbDangkySokham objSoKCB, int KieuKham, ref long id_kham, ref string Msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						this.log.Trace("BEGIN INSERTING.........................................................................................................");
						StoredProcedure storedProcedure = SPs.SpKcbThemmoiBenhnhan(new long?(objKcbDanhsachBenhnhan.IdBenhnhan), objKcbDanhsachBenhnhan.TenBenhnhan, objKcbDanhsachBenhnhan.NgaySinh, objKcbDanhsachBenhnhan.NamSinh, objKcbDanhsachBenhnhan.IdGioitinh, objKcbDanhsachBenhnhan.GioiTinh, objKcbDanhsachBenhnhan.DiaChi, objKcbDanhsachBenhnhan.DiachiBhyt, objKcbDanhsachBenhnhan.MaQuocgia, objKcbDanhsachBenhnhan.MaTinhThanhpho, objKcbDanhsachBenhnhan.MaQuanhuyen, objKcbDanhsachBenhnhan.NgheNghiep, objKcbDanhsachBenhnhan.CoQuan, objKcbDanhsachBenhnhan.Cmt, objKcbDanhsachBenhnhan.DanToc, objKcbDanhsachBenhnhan.TonGiao, objKcbDanhsachBenhnhan.NguonGoc, objKcbDanhsachBenhnhan.KieuBenhnhan, objKcbDanhsachBenhnhan.MacDinh, objKcbDanhsachBenhnhan.Email, objKcbDanhsachBenhnhan.NguoiLienhe, objKcbDanhsachBenhnhan.DiachiLienhe, objKcbDanhsachBenhnhan.DienthoaiLienhe, objKcbDanhsachBenhnhan.DienThoai, objKcbDanhsachBenhnhan.Fax, objKcbDanhsachBenhnhan.SoTiemchungQg, objKcbDanhsachBenhnhan.LastActionName, new DateTime?(objKcbDanhsachBenhnhan.NgayTiepdon), objKcbDanhsachBenhnhan.NguoiTiepdon, objKcbDanhsachBenhnhan.NgayTao, objKcbDanhsachBenhnhan.NguoiTao, objKcbDanhsachBenhnhan.IpMaytao, objKcbDanhsachBenhnhan.TenMaytao);
						storedProcedure.Execute();
						this.log.Trace("1. Đã thêm mới bệnh nhân");
						objKcbDanhsachBenhnhan.IdBenhnhan = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
						KcbLichsuDoituongKcb kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
						kcbLichsuDoituongKcb.IdBenhnhan = objKcbDanhsachBenhnhan.IdBenhnhan;
						kcbLichsuDoituongKcb.MaLuotkham = objLuotkham.MaLuotkham;
						kcbLichsuDoituongKcb.NgayHieuluc = objLuotkham.NgayTiepdon;
						kcbLichsuDoituongKcb.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
						kcbLichsuDoituongKcb.MaDoituongKcb = objLuotkham.MaDoituongKcb;
						kcbLichsuDoituongKcb.IdLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
						kcbLichsuDoituongKcb.MatheBhyt = objLuotkham.MatheBhyt;
						kcbLichsuDoituongKcb.PtramBhyt = objLuotkham.PtramBhyt;
						kcbLichsuDoituongKcb.PtramBhytGoc = objLuotkham.PtramBhytGoc;
						kcbLichsuDoituongKcb.NgaybatdauBhyt = objLuotkham.NgaybatdauBhyt;
						kcbLichsuDoituongKcb.NgayketthucBhyt = objLuotkham.NgayketthucBhyt;
						kcbLichsuDoituongKcb.NoicapBhyt = objLuotkham.NoicapBhyt;
						kcbLichsuDoituongKcb.MaNoicapBhyt = objLuotkham.MaNoicapBhyt;
						kcbLichsuDoituongKcb.MaDoituongBhyt = objLuotkham.MaDoituongBhyt;
						kcbLichsuDoituongKcb.MaQuyenloi = objLuotkham.MaQuyenloi;
						kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = objLuotkham.NoiDongtrusoKcbbd;
						kcbLichsuDoituongKcb.MaKcbbd = objLuotkham.MaKcbbd;
						kcbLichsuDoituongKcb.TrangthaiNoitru = new byte?(0);
						kcbLichsuDoituongKcb.DungTuyen = objLuotkham.DungTuyen;
						kcbLichsuDoituongKcb.Cmt = objLuotkham.Cmt;
						kcbLichsuDoituongKcb.IdRavien = new long?(-1L);
						kcbLichsuDoituongKcb.IdBuong = new short?(-1);
						kcbLichsuDoituongKcb.IdGiuong = new short?(-1);
						kcbLichsuDoituongKcb.IdKhoanoitru = new short?(-1);
						kcbLichsuDoituongKcb.NguoiTao = globalVariables.UserName;
						kcbLichsuDoituongKcb.NgayTao = new DateTime?(globalVariables.SysDate);
						storedProcedure = SPs.SpKCBThemmoiLichsuDoituongKCB(new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb), new long?(kcbLichsuDoituongKcb.IdBenhnhan), kcbLichsuDoituongKcb.MaLuotkham, new DateTime?(kcbLichsuDoituongKcb.NgayHieuluc), kcbLichsuDoituongKcb.NgayHethieuluc, kcbLichsuDoituongKcb.IdDoituongKcb, kcbLichsuDoituongKcb.MaDoituongKcb, kcbLichsuDoituongKcb.IdLoaidoituongKcb, kcbLichsuDoituongKcb.MatheBhyt, kcbLichsuDoituongKcb.PtramBhyt, kcbLichsuDoituongKcb.PtramBhytGoc, kcbLichsuDoituongKcb.NgaybatdauBhyt, kcbLichsuDoituongKcb.NgayketthucBhyt, kcbLichsuDoituongKcb.NoicapBhyt, kcbLichsuDoituongKcb.MaNoicapBhyt, kcbLichsuDoituongKcb.MaDoituongBhyt, kcbLichsuDoituongKcb.MaQuyenloi, kcbLichsuDoituongKcb.NoiDongtrusoKcbbd, kcbLichsuDoituongKcb.MaKcbbd, kcbLichsuDoituongKcb.TrangthaiNoitru, kcbLichsuDoituongKcb.DungTuyen, kcbLichsuDoituongKcb.Cmt, kcbLichsuDoituongKcb.IdRavien, kcbLichsuDoituongKcb.IdBuong, kcbLichsuDoituongKcb.IdGiuong, kcbLichsuDoituongKcb.IdKhoanoitru, kcbLichsuDoituongKcb.GiayBhyt, kcbLichsuDoituongKcb.MadtuongSinhsong, kcbLichsuDoituongKcb.DiachiBhyt, kcbLichsuDoituongKcb.TrangthaiCapcuu, kcbLichsuDoituongKcb.NguoiTao, kcbLichsuDoituongKcb.NgayTao);
						storedProcedure.Execute();
						this.log.Trace("2. Đã thêm mới Lịch sử đối tượng KCB của Bệnh nhân");
						kcbLichsuDoituongKcb.IdLichsuDoituongKcb = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
						objLuotkham.IdBenhnhan = objKcbDanhsachBenhnhan.IdBenhnhan;
						objLuotkham.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
						objLuotkham.SttKham = new int?(THU_VIEN_CHUNG.LaySTTKhamTheoDoituong(objLuotkham.IdDoituongKcb));
						objLuotkham.NgayTao = globalVariables.SysDate;
						objLuotkham.NguoiTao = globalVariables.UserName;
						storedProcedure = SPs.SpKcbThemmoiLuotkham(objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan), new DateTime?(objLuotkham.NgayTiepdon), objLuotkham.NguoiTiepdon, new int?(objLuotkham.Tuoi), new byte?(objLuotkham.LoaiTuoi), new short?(objLuotkham.IdDoituongKcb), objLuotkham.MadoituongGia, objLuotkham.MaDoituongKcb, objLuotkham.IdLoaidoituongKcb, objLuotkham.PtramBhytGoc, objLuotkham.PtramBhyt, objLuotkham.MatheBhyt, objLuotkham.NgaybatdauBhyt, objLuotkham.NgayketthucBhyt, objLuotkham.NoicapBhyt, objLuotkham.MaNoicapBhyt, objLuotkham.MaDoituongBhyt, objLuotkham.MaQuyenloi, objLuotkham.NoiDongtrusoKcbbd, objLuotkham.MaKcbbd, objLuotkham.DungTuyen, objLuotkham.Cmt, objLuotkham.LuongCoban, objLuotkham.TrangthaiCapcuu, objLuotkham.TrieuChung, new byte?(objLuotkham.HienthiBaocao), objLuotkham.IdKhoatiepnhan, objLuotkham.SolanKham, objLuotkham.SttKham, objLuotkham.Noitru, objLuotkham.MaKhoaThuchien, objLuotkham.DiaChi, objLuotkham.DiachiBhyt, objLuotkham.IdBenhvienDen, objLuotkham.TthaiChuyenden, objLuotkham.ChandoanChuyenden, objLuotkham.TrangthaiNgoaitru, new byte?(objLuotkham.TrangthaiNoitru), new byte?(objLuotkham.Locked), objLuotkham.TthaiThopNoitru, objLuotkham.TthaiThanhtoannoitru, objLuotkham.NoiGioithieu, objLuotkham.Email, objLuotkham.NhomBenhnhan, objLuotkham.GiayBhyt, objLuotkham.NgayDu5nam, objLuotkham.MadtuongSinhsong, objLuotkham.IpMaytao, objLuotkham.TenMaytao, objLuotkham.IdLichsuDoituongKcb, objLuotkham.CachTao, objLuotkham.KieuKham, objLuotkham.MotaThem, new DateTime?(objLuotkham.NgayTao), objLuotkham.NguoiTao, objLuotkham.LastActionName, objLuotkham.SoBenhAn);
						storedProcedure.Execute();
						this.log.Trace("3. Đã thêm mới Lượt khám Bệnh nhân");
						DataTable dataTable = SPs.SpKcbKiemtraTrungMaLuotkham(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham).GetDataSet().Tables[0];
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							this.log.Trace("3.1 Đã phát hiện trùng mã Bệnh nhân-->Lấy lại mã mới");
							string text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1);
							SPs.SpKcbCapnhatLuotkhamMaluotkham(text, objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan)).Execute();
							SPs.SpKcbCapnhatMaluotkhamLichsudoituongKcb(text, new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb)).Execute();
							this.log.Trace("3.2 Đã Cập nhật lại mã lượt khám mới");
							objLuotkham.MaLuotkham = text;
						}
						SPs.SpKcbCapnhatDmucLuotkham(objLuotkham.MaLuotkham, new byte?((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1), new byte?(1), new byte?(2), globalVariables.UserName).Execute();
						this.log.Trace("4. Đã đánh dấu mã lượt khám đã được sử dụng trong hệ thống");
						if (objSoKCB != null)
						{
							objSoKCB.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
							objSoKCB.IdBenhnhan = (long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
							dataTable = SPs.SpKcbKiemtraDangkySoKCB(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham).GetDataSet().Tables[0];
							if (dataTable == null || dataTable.Rows.Count <= 0)
							{
								objSoKCB.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
								objSoKCB.NgayTao = globalVariables.SysDate;
								objSoKCB.NguoiTao = globalVariables.UserName;
								storedProcedure = SPs.SpKcbThemmoiDangkySokham(new long?(objSoKCB.IdSokcb), new long?(objSoKCB.IdBenhnhan), objSoKCB.MaLuotkham, objSoKCB.MaSokcb, new decimal?(objSoKCB.DonGia), new decimal?(objSoKCB.BhytChitra), new decimal?(objSoKCB.BnhanChitra), new decimal?(objSoKCB.PtramBhytGoc), new decimal?(objSoKCB.PtramBhyt), new decimal?(objSoKCB.PhuThu), new byte?(objSoKCB.TrangthaiThanhtoan), objSoKCB.IdThanhtoan, objSoKCB.NgayThanhtoan, objSoKCB.NguoiThanhtoan, new byte?(objSoKCB.TuTuc), objSoKCB.MaDoituongkcb, new short?(objSoKCB.IdDoituongkcb), new byte?(objSoKCB.IdLoaidoituongkcb), new short?(objSoKCB.IdKhoakcb), objSoKCB.IdNhanvien, objSoKCB.IdGoi, objSoKCB.TrongGoi, objSoKCB.NguonThanhtoan, objSoKCB.Noitru, objSoKCB.IdLichsuDoituongKcb, objSoKCB.MatheBhyt, new DateTime?(objSoKCB.NgayTao), objSoKCB.NguoiTao);
								storedProcedure.Execute();
								this.log.Trace("4.1 Đã thêm mới đăng ký sổ khám của Bệnh nhân");
								objSoKCB.IdSokcb = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
							}
							else if (Utility.Int64Dbnull(dataTable.Rows[0]["Id_Thanhtoan"], 0) > 0L)
							{
								this.log.Trace("Đã thu tiền sổ khám của Bệnh nhân nên không được phép xóa hoặc cập nhật lại");
							}
							else
							{
								SPs.SpKcbCapnhatDangkySokham(new long?(Utility.Int64Dbnull(dataTable.Rows[0]["trangthai_thanhtoan"], 0)), Utility.sDbnull(dataTable.Rows[0]["ma_sokcb"], 0), new decimal?(objSoKCB.DonGia), new decimal?(objSoKCB.BhytChitra), new decimal?(objSoKCB.BnhanChitra), new decimal?(objSoKCB.PtramBhytGoc), new decimal?(objSoKCB.PtramBhyt), new decimal?(objSoKCB.PhuThu), new byte?(objSoKCB.TuTuc), objSoKCB.MaDoituongkcb, new short?(objSoKCB.IdDoituongkcb), new byte?(objSoKCB.IdLoaidoituongkcb), new short?(objSoKCB.IdKhoakcb), objSoKCB.IdNhanvien, objSoKCB.IdGoi, objSoKCB.TrongGoi, objSoKCB.NguonThanhtoan, objSoKCB.Noitru, objSoKCB.IdLichsuDoituongKcb, objSoKCB.MatheBhyt, new DateTime?(globalVariables.SysDate), globalVariables.UserName).Execute();
								this.log.Trace("4.1 Đã cập nhật đăng ký sổ khám của Bệnh nhân");
							}
						}
						else
						{
							SPs.SpKcbXoaDangkySokham(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham).Execute();
							this.log.Trace("4.1 Đã xóa đăng ký sổ khám của Bệnh nhân");
						}
						if (objKcbDangkyKcb != null)
						{
							objKcbDangkyKcb.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
							objKcbDangkyKcb.IdBenhnhan = (long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
							objKcbDangkyKcb.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
							id_kham = this.AddRegExam(objKcbDangkyKcb, objLuotkham, false, KieuKham);
							this.log.Trace("5. Đã đăng ký dịch vụ KCB cho Bệnh nhân");
						}
						sharedDbConnectionScope.Dispose();
						transactionScope.Complete();
						this.log.Trace("END INSERTING.........................................................................................................");
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception ex)
			{
				this.log.Error("Lỗi khi thêm mới Bệnh nhân {0}", ex.Message);
				result = ActionResult.Error;
			}
			finally
			{
				GC.Collect();
			}
			return result;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0001FCF4 File Offset: 0x0001DEF4
		public ActionResult ThemmoiBenhnhan_old(SysTrace mytrace, KcbDanhsachBenhnhan objKcbDanhsachBenhnhan, KcbLuotkham objLuotkham, KcbDangkyKcb objKcbDangkyKcb, KcbDangkySokham objSoKCB, int KieuKham, ref long id_kham, ref string Msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objKcbDanhsachBenhnhan.IsNew = true;
						objKcbDanhsachBenhnhan.Save();
						KcbLichsuDoituongKcb kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
						kcbLichsuDoituongKcb.IdBenhnhan = objKcbDanhsachBenhnhan.IdBenhnhan;
						kcbLichsuDoituongKcb.MaLuotkham = objLuotkham.MaLuotkham;
						kcbLichsuDoituongKcb.NgayHieuluc = objLuotkham.NgayTiepdon;
						kcbLichsuDoituongKcb.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
						kcbLichsuDoituongKcb.MaDoituongKcb = objLuotkham.MaDoituongKcb;
						kcbLichsuDoituongKcb.IdLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
						kcbLichsuDoituongKcb.MatheBhyt = objLuotkham.MatheBhyt;
						kcbLichsuDoituongKcb.PtramBhyt = objLuotkham.PtramBhyt;
						kcbLichsuDoituongKcb.PtramBhytGoc = objLuotkham.PtramBhytGoc;
						kcbLichsuDoituongKcb.NgaybatdauBhyt = objLuotkham.NgaybatdauBhyt;
						kcbLichsuDoituongKcb.NgayketthucBhyt = objLuotkham.NgayketthucBhyt;
						kcbLichsuDoituongKcb.NoicapBhyt = objLuotkham.NoicapBhyt;
						kcbLichsuDoituongKcb.MaNoicapBhyt = objLuotkham.MaNoicapBhyt;
						kcbLichsuDoituongKcb.MaDoituongBhyt = objLuotkham.MaDoituongBhyt;
						kcbLichsuDoituongKcb.MaQuyenloi = objLuotkham.MaQuyenloi;
						kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = objLuotkham.NoiDongtrusoKcbbd;
						kcbLichsuDoituongKcb.MaKcbbd = objLuotkham.MaKcbbd;
						kcbLichsuDoituongKcb.TrangthaiNoitru = new byte?(0);
						kcbLichsuDoituongKcb.DungTuyen = objLuotkham.DungTuyen;
						kcbLichsuDoituongKcb.Cmt = objLuotkham.Cmt;
						kcbLichsuDoituongKcb.IdRavien = new long?(-1L);
						kcbLichsuDoituongKcb.IdBuong = new short?(-1);
						kcbLichsuDoituongKcb.IdGiuong = new short?(-1);
						kcbLichsuDoituongKcb.IdKhoanoitru = new short?(-1);
						kcbLichsuDoituongKcb.NguoiTao = globalVariables.UserName;
						kcbLichsuDoituongKcb.NgayTao = new DateTime?(globalVariables.SysDate);
						kcbLichsuDoituongKcb.IsNew = true;
						kcbLichsuDoituongKcb.Save();
						objLuotkham.MaLuotkham = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1);
						objLuotkham.IdBenhnhan = objKcbDanhsachBenhnhan.IdBenhnhan;
						objLuotkham.SoBenhAn = string.Empty;
						objLuotkham.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
						objLuotkham.SttKham = new int?(THU_VIEN_CHUNG.LaySTTKhamTheoDoituong(objLuotkham.IdDoituongKcb));
						objLuotkham.NgayTao = globalVariables.SysDate;
						objLuotkham.NguoiTao = globalVariables.UserName;
						objLuotkham.IsNew = true;
						objLuotkham.Save();
						SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsNotEqualTo(objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham);
						if (sqlQuery.GetRecordCount() > 0)
						{
							string text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1);
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.MaLuotkham).EqualTo(text).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).Execute();
							new Update(KcbLichsuDoituongKcb.Schema).Set(KcbLichsuDoituongKcb.Columns.MaLuotkham).EqualTo(text).Where(KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb).IsEqualTo(kcbLichsuDoituongKcb.IdLichsuDoituongKcb).Execute();
							objLuotkham.MaLuotkham = text;
						}
						new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(2).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(DateTime.Now).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbDmucLuotkham.Columns.Loai).IsEqualTo((objKcbDanhsachBenhnhan.KieuBenhnhan == 0) ? 0 : 1).And(KcbDmucLuotkham.Columns.TrangThai).IsLessThanOrEqualTo(1).And(KcbDmucLuotkham.Columns.UsedBy).IsLessThanOrEqualTo(globalVariables.UserName).Execute();
						if (objSoKCB != null)
						{
							objSoKCB.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
							objSoKCB.IdBenhnhan = (long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
							KcbDangkySokham kcbDangkySokham = new Select().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).ExecuteSingle<KcbDangkySokham>();
							if (kcbDangkySokham == null)
							{
								objSoKCB.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
								objSoKCB.NgayTao = globalVariables.SysDate;
								objSoKCB.NguoiTao = globalVariables.UserName;
								objSoKCB.IsNew = true;
								objSoKCB.Save();
							}
							else if (Utility.Int64Dbnull(kcbDangkySokham.IdThanhtoan, 0) > 0L)
							{
								Msg = "Đã thu tiền sổ khám của Bệnh nhân nên không được phép xóa hoặc cập nhật lại";
							}
							else
							{
								kcbDangkySokham.DonGia = objSoKCB.DonGia;
								kcbDangkySokham.BnhanChitra = objSoKCB.BnhanChitra;
								kcbDangkySokham.BhytChitra = objSoKCB.BhytChitra;
								kcbDangkySokham.PtramBhyt = objSoKCB.PtramBhyt;
								kcbDangkySokham.PtramBhytGoc = objSoKCB.PtramBhytGoc;
								kcbDangkySokham.PhuThu = objSoKCB.PhuThu;
								kcbDangkySokham.TuTuc = objSoKCB.TuTuc;
								kcbDangkySokham.NguonThanhtoan = objSoKCB.NguonThanhtoan;
								kcbDangkySokham.IdLoaidoituongkcb = objSoKCB.IdLoaidoituongkcb;
								kcbDangkySokham.IdDoituongkcb = objSoKCB.IdDoituongkcb;
								kcbDangkySokham.MaDoituongkcb = objSoKCB.MaDoituongkcb;
								kcbDangkySokham.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
								kcbDangkySokham.Noitru = objSoKCB.Noitru;
								kcbDangkySokham.IdGoi = objSoKCB.IdGoi;
								kcbDangkySokham.TrongGoi = objSoKCB.TrongGoi;
								kcbDangkySokham.IdNhanvien = objSoKCB.IdNhanvien;
								kcbDangkySokham.NgaySua = new DateTime?(globalVariables.SysDate);
								kcbDangkySokham.NguoiSua = globalVariables.UserName;
								kcbDangkySokham.IsNew = false;
								kcbDangkySokham.MarkOld();
								kcbDangkySokham.Save();
							}
						}
						else
						{
							new Delete().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbDangkySokham.Columns.TrangthaiThanhtoan).IsEqualTo(0).Execute();
						}
						if (objKcbDangkyKcb != null)
						{
							objKcbDangkyKcb.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
							objKcbDangkyKcb.IdBenhnhan = (long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
							objKcbDangkyKcb.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
							id_kham = this.AddRegExam(objKcbDangkyKcb, objLuotkham, false, KieuKham);
						}
						mytrace.Desc = string.Format("Thêm mới Bệnh nhân ID={0}, Code={1}, Name={2}", objKcbDanhsachBenhnhan.IdBenhnhan, objLuotkham.MaLuotkham, objKcbDanhsachBenhnhan.TenBenhnhan);
						mytrace.Lot = 0;
						mytrace.IsNew = true;
						mytrace.Save();
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("loi trong qua trinh cap nhap thong tin them moi thong tin benh nhan tiep don {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000204C0 File Offset: 0x0001E6C0
		public ActionResult UpdateLanKham(SysTrace mytrace, KcbDanhsachBenhnhan objKcbDanhsachBenhnhan, KcbLuotkham objLuotkham, KcbDangkyKcb objKcbDangkyKcb, KcbDangkySokham objSoKCB, int KieuKham, decimal PtramBhytCu, decimal PtramBhytgoc, ref string Msg)
		{
			ActionResult actionResult = ActionResult.Success;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						this.log.Trace("BEGIN UPDATING..................................................................................................");
						StoredProcedure storedProcedure = SPs.SpKcbCapnhatBenhnhan(new long?(objKcbDanhsachBenhnhan.IdBenhnhan), objKcbDanhsachBenhnhan.TenBenhnhan, objKcbDanhsachBenhnhan.NgaySinh, objKcbDanhsachBenhnhan.NamSinh, objKcbDanhsachBenhnhan.IdGioitinh, objKcbDanhsachBenhnhan.GioiTinh, objKcbDanhsachBenhnhan.DiaChi, objKcbDanhsachBenhnhan.DiachiBhyt, objKcbDanhsachBenhnhan.MaQuocgia, objKcbDanhsachBenhnhan.MaTinhThanhpho, objKcbDanhsachBenhnhan.MaQuanhuyen, objKcbDanhsachBenhnhan.NgheNghiep, objKcbDanhsachBenhnhan.CoQuan, objKcbDanhsachBenhnhan.Cmt, objKcbDanhsachBenhnhan.DanToc, objKcbDanhsachBenhnhan.TonGiao, objKcbDanhsachBenhnhan.Email, objKcbDanhsachBenhnhan.NguoiLienhe, objKcbDanhsachBenhnhan.DiachiLienhe, objKcbDanhsachBenhnhan.DienthoaiLienhe, objKcbDanhsachBenhnhan.DienThoai, objKcbDanhsachBenhnhan.Fax, objKcbDanhsachBenhnhan.SoTiemchungQg, new DateTime?(objKcbDanhsachBenhnhan.NgayTiepdon), objKcbDanhsachBenhnhan.NguoiTiepdon, objKcbDanhsachBenhnhan.NgaySua, objKcbDanhsachBenhnhan.NguoiSua, objKcbDanhsachBenhnhan.IpMaysua, objKcbDanhsachBenhnhan.TenMaysua);
						storedProcedure.Execute();
						this.log.Trace("1. Đã cập nhật thông tin Bệnh nhân thành công");
						long num = this.KcbLayIdDoituongKCBHientai(objLuotkham.IdBenhnhan, objLuotkham.MaLuotkham);
						KcbLichsuDoituongKcb kcbLichsuDoituongKcb;
						if (num > 0L)
						{
							kcbLichsuDoituongKcb = ReadOnlyRecord<KcbLichsuDoituongKcb>.FetchByID(num);
							kcbLichsuDoituongKcb.MarkOld();
							kcbLichsuDoituongKcb.IsNew = false;
						}
						else
						{
							kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
							kcbLichsuDoituongKcb.IsNew = true;
						}
						if (kcbLichsuDoituongKcb == null)
						{
							Msg = "NULL-->Không lấy được thông tin lịch sử đối tượng KCB của Bệnh nhân";
							result = ActionResult.Error;
						}
						else
						{
							kcbLichsuDoituongKcb.IdBenhnhan = objLuotkham.IdBenhnhan;
							kcbLichsuDoituongKcb.MaLuotkham = objLuotkham.MaLuotkham;
							kcbLichsuDoituongKcb.NgayHieuluc = objLuotkham.NgayTiepdon;
							kcbLichsuDoituongKcb.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
							kcbLichsuDoituongKcb.MaDoituongKcb = objLuotkham.MaDoituongKcb;
							kcbLichsuDoituongKcb.IdLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
							kcbLichsuDoituongKcb.MatheBhyt = objLuotkham.MatheBhyt;
							kcbLichsuDoituongKcb.PtramBhyt = objLuotkham.PtramBhyt;
							kcbLichsuDoituongKcb.PtramBhytGoc = objLuotkham.PtramBhytGoc;
							kcbLichsuDoituongKcb.NgaybatdauBhyt = objLuotkham.NgaybatdauBhyt;
							kcbLichsuDoituongKcb.NgayketthucBhyt = objLuotkham.NgayketthucBhyt;
							kcbLichsuDoituongKcb.NoicapBhyt = objLuotkham.NoicapBhyt;
							kcbLichsuDoituongKcb.MaNoicapBhyt = objLuotkham.MaNoicapBhyt;
							kcbLichsuDoituongKcb.MaDoituongBhyt = objLuotkham.MaDoituongBhyt;
							kcbLichsuDoituongKcb.MaQuyenloi = objLuotkham.MaQuyenloi;
							kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = objLuotkham.NoiDongtrusoKcbbd;
							kcbLichsuDoituongKcb.MaKcbbd = objLuotkham.MaKcbbd;
							kcbLichsuDoituongKcb.TrangthaiNoitru = new byte?(0);
							kcbLichsuDoituongKcb.DungTuyen = objLuotkham.DungTuyen;
							kcbLichsuDoituongKcb.Cmt = objLuotkham.Cmt;
							kcbLichsuDoituongKcb.IdRavien = new long?(-1L);
							kcbLichsuDoituongKcb.IdBuong = new short?(-1);
							kcbLichsuDoituongKcb.IdGiuong = new short?(-1);
							kcbLichsuDoituongKcb.IdKhoanoitru = new short?(-1);
							kcbLichsuDoituongKcb.NguoiTao = globalVariables.UserName;
							kcbLichsuDoituongKcb.NgayTao = new DateTime?(globalVariables.SysDate);
							kcbLichsuDoituongKcb.Save();
							this.log.Trace("2. Đã cập nhật thông tin lịch sử đối tượng KCB của Bệnh nhân");
							objLuotkham.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
							SPs.SpKcbCapnhatLuotkham(objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan), new DateTime?(objLuotkham.NgayTiepdon), objLuotkham.NguoiTiepdon, new int?(objLuotkham.Tuoi), new byte?(objLuotkham.LoaiTuoi), new short?(objLuotkham.IdDoituongKcb), objLuotkham.MadoituongGia, objLuotkham.MaDoituongKcb, objLuotkham.IdLoaidoituongKcb, objLuotkham.PtramBhytGoc, objLuotkham.PtramBhyt, objLuotkham.MatheBhyt, objLuotkham.NgaybatdauBhyt, objLuotkham.NgayketthucBhyt, objLuotkham.NoicapBhyt, objLuotkham.MaNoicapBhyt, objLuotkham.MaDoituongBhyt, objLuotkham.MaQuyenloi, objLuotkham.NoiDongtrusoKcbbd, objLuotkham.MaKcbbd, objLuotkham.DungTuyen, objLuotkham.Cmt, objLuotkham.LuongCoban, objLuotkham.TrangthaiCapcuu, objLuotkham.TrieuChung, objLuotkham.SolanKham, objLuotkham.MaKhoaThuchien, objLuotkham.DiaChi, objLuotkham.DiachiBhyt, objLuotkham.IdBenhvienDen, objLuotkham.TthaiChuyenden, objLuotkham.ChandoanChuyenden, objLuotkham.NoiGioithieu, objLuotkham.Email, objLuotkham.NhomBenhnhan, objLuotkham.GiayBhyt, objLuotkham.NgayDu5nam, objLuotkham.MadtuongSinhsong, objLuotkham.IpMaysua, objLuotkham.TenMaysua, objLuotkham.IdLichsuDoituongKcb, objLuotkham.KieuKham, objLuotkham.MotaThem, objLuotkham.NgaySua, objLuotkham.NguoiSua, objLuotkham.SoBenhAn).Execute();
							this.log.Trace("3. Đã cập nhật thông tin Lượt khám của Bệnh nhân");
							DataTable dataTable = new DataTable();
							if (objSoKCB != null)
							{
								objSoKCB.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
								objSoKCB.IdBenhnhan = (long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
								dataTable = SPs.SpKcbKiemtraDangkySoKCB(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham).GetDataSet().Tables[0];
								if (dataTable == null || dataTable.Rows.Count <= 0)
								{
									objSoKCB.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
									objSoKCB.NgayTao = globalVariables.SysDate;
									objSoKCB.NguoiTao = globalVariables.UserName;
									storedProcedure = SPs.SpKcbThemmoiDangkySokham(new long?(objSoKCB.IdSokcb), new long?(objSoKCB.IdBenhnhan), objSoKCB.MaLuotkham, objSoKCB.MaSokcb, new decimal?(objSoKCB.DonGia), new decimal?(objSoKCB.BhytChitra), new decimal?(objSoKCB.BnhanChitra), new decimal?(objSoKCB.PtramBhytGoc), new decimal?(objSoKCB.PtramBhyt), new decimal?(objSoKCB.PhuThu), new byte?(objSoKCB.TrangthaiThanhtoan), objSoKCB.IdThanhtoan, objSoKCB.NgayThanhtoan, objSoKCB.NguoiThanhtoan, new byte?(objSoKCB.TuTuc), objSoKCB.MaDoituongkcb, new short?(objSoKCB.IdDoituongkcb), new byte?(objSoKCB.IdLoaidoituongkcb), new short?(objSoKCB.IdKhoakcb), objSoKCB.IdNhanvien, objSoKCB.IdGoi, objSoKCB.TrongGoi, objSoKCB.NguonThanhtoan, objSoKCB.Noitru, objSoKCB.IdLichsuDoituongKcb, objSoKCB.MatheBhyt, new DateTime?(objSoKCB.NgayTao), objSoKCB.NguoiTao);
									storedProcedure.Execute();
									this.log.Trace("4. Đã đăng ký sổ khám của Bệnh nhân");
									objSoKCB.IdSokcb = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
								}
								else if (Utility.Int64Dbnull(dataTable.Rows[0]["Id_Thanhtoan"], 0) > 0L)
								{
									this.log.Trace("Đã thu tiền sổ khám của Bệnh nhân nên không được phép xóa hoặc cập nhật lại");
								}
								else
								{
									SPs.SpKcbCapnhatDangkySokham(new long?(Utility.Int64Dbnull(dataTable.Rows[0]["trangthai_thanhtoan"], 0)), Utility.sDbnull(dataTable.Rows[0]["ma_sokcb"], 0), new decimal?(objSoKCB.DonGia), new decimal?(objSoKCB.BhytChitra), new decimal?(objSoKCB.BnhanChitra), new decimal?(objSoKCB.PtramBhytGoc), new decimal?(objSoKCB.PtramBhyt), new decimal?(objSoKCB.PhuThu), new byte?(objSoKCB.TuTuc), objSoKCB.MaDoituongkcb, new short?(objSoKCB.IdDoituongkcb), new byte?(objSoKCB.IdLoaidoituongkcb), new short?(objSoKCB.IdKhoakcb), objSoKCB.IdNhanvien, objSoKCB.IdGoi, objSoKCB.TrongGoi, objSoKCB.NguonThanhtoan, objSoKCB.Noitru, objSoKCB.IdLichsuDoituongKcb, objSoKCB.MatheBhyt, new DateTime?(globalVariables.SysDate), globalVariables.UserName).Execute();
									this.log.Trace("4. Đã cập nhật sổ khám của Bệnh nhân");
								}
							}
							else
							{
								SPs.SpKcbXoaDangkySokham(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham).Execute();
								this.log.Trace("4. Đã xóa sổ khám của Bệnh nhân");
							}
							if (PtramBhytCu != Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) || PtramBhytgoc != Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0))
							{
								actionResult = THU_VIEN_CHUNG.UpdatePtramBhyt(objLuotkham, -1);
							}
							if (actionResult == ActionResult.Cancel)
							{
								result = actionResult;
							}
							else
							{
								if (objKcbDangkyKcb != null)
								{
									objKcbDangkyKcb.IdLichsuDoituongKcb = new long?(kcbLichsuDoituongKcb.IdLichsuDoituongKcb);
									objKcbDangkyKcb.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
									objKcbDangkyKcb.IdBenhnhan = (long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
									this.AddRegExam(objKcbDangkyKcb, objLuotkham, false, KieuKham);
									this.log.Trace("4. Đã thêm đăng ký dịch vụ KCB của Bệnh nhân");
								}
								transactionScope.Complete();
								this.log.Trace("END UPDATING..................................................................................................");
								result = ActionResult.Success;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.log.Error("Lỗi khi cập nhật thông tin Bệnh nhân {0}", ex.Message);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00020E50 File Offset: 0x0001F050
		public DataTable GetClinicCode(string ClinicCode)
		{
			return SPs.KcbLaythongtinNoikcbbd(ClinicCode).GetDataSet().Tables[0];
		}

		// Token: 0x04000035 RID: 53
		private readonly Logger log;
	}
}
