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
	// Token: 0x0200001F RID: 31
	public class KCB_THAMKHAM
	{
		// Token: 0x060001F8 RID: 504 RVA: 0x000243B6 File Offset: 0x000225B6
		public KCB_THAMKHAM()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000243CC File Offset: 0x000225CC
		public DataTable KcbTiemchungInbangketruocTiemchung(long? IdBenhnhan, string maluotkham, long? Idkham, long? Iddonthuoc, int? Idthuoc)
		{
			return SPs.KcbTiemchungInbangketruocTiemchung(IdBenhnhan, maluotkham, Idkham, Iddonthuoc, Idthuoc).GetDataSet().Tables[0];
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000243FC File Offset: 0x000225FC
		public ActionResult DanhdautrangthaiTiem(KcbDonthuocChitiet objChitiet, long _IdKham, bool Da_tiem)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objChitiet != null)
						{
							objChitiet.IsNew = false;
							objChitiet.DaDung = new byte?(Utility.Bool2byte(Da_tiem));
							objChitiet.MarkOld();
							objChitiet.Save();
						}
						else
						{
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.DaDung).EqualTo(Utility.Bool2byte(Da_tiem)).Where(KcbDonthuocChitiet.Columns.IdKham).IsEqualTo(_IdKham).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh chuyen vien khoi noi tru {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00024508 File Offset: 0x00022708
		public ActionResult LuuHoibenhvaChandoan(KcbChandoanKetluan objDiagInfo, KcbDonthuocChitiet objChitiet, bool luudulieutiemchung)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						if (objChitiet != null)
						{
							objChitiet.IsNew = false;
							if (objDiagInfo != null)
							{
								objChitiet.PhanungSautiem = objDiagInfo.PhanungSautiemchung;
								objChitiet.Xutri = objDiagInfo.HuongDieutri;
								objChitiet.KetQua = objDiagInfo.Ketluan;
								objChitiet.KetluanNguyennhan = objDiagInfo.KetluanNguyennhan;
							}
							objChitiet.MarkOld();
							objChitiet.Save();
						}
						if (objDiagInfo != null)
						{
							this.log.Trace("1. Bắt đầu lưu chẩn đoán của bệnh nhân: " + objDiagInfo.MaLuotkham);
							if (objDiagInfo.IsNew)
							{
								SPs.SpKcbThemmoiChandoanKetluan(new long?(objDiagInfo.IdChandoan), new long?(objDiagInfo.IdKham), new long?(objDiagInfo.IdBenhnhan), objDiagInfo.MaLuotkham, new short?(objDiagInfo.IdBacsikham), new DateTime?(objDiagInfo.NgayChandoan), objDiagInfo.NguoiTao, new DateTime?(objDiagInfo.NgayTao), objDiagInfo.IdKhoanoitru, objDiagInfo.IdBuonggiuong, objDiagInfo.IdBuong, objDiagInfo.IdGiuong, objDiagInfo.IdPhieudieutri, new byte?(objDiagInfo.Noitru), objDiagInfo.IdPhongkham, objDiagInfo.TenPhongkham, objDiagInfo.Mach, objDiagInfo.Nhietdo, objDiagInfo.Huyetap, objDiagInfo.Nhiptim, objDiagInfo.Nhiptho, objDiagInfo.Cannang, objDiagInfo.Chieucao, objDiagInfo.Nhommau, objDiagInfo.Ketluan, objDiagInfo.LydoSangloc, objDiagInfo.KetquaHbsag, objDiagInfo.ChedoDinhduong, objDiagInfo.HuongDieutri, objDiagInfo.SongayDieutri, objDiagInfo.TrieuchungBandau, objDiagInfo.Chandoan, objDiagInfo.ChandoanKemtheo, objDiagInfo.MabenhChinh, objDiagInfo.MabenhPhu, objDiagInfo.MotaBenhchinh, objDiagInfo.IpMaytao, objDiagInfo.TenMaytao, objDiagInfo.PhanungSautiemchung, objDiagInfo.KPL1, objDiagInfo.KPL2, objDiagInfo.KPL3, objDiagInfo.KPL4, objDiagInfo.KPL5, objDiagInfo.KPL6, objDiagInfo.KPL7, objDiagInfo.KPL8, objDiagInfo.KPL9, objDiagInfo.KPL10, objDiagInfo.KPL11, objDiagInfo.KL1, objDiagInfo.KL2, objDiagInfo.KL3, objDiagInfo.KetluanNguyennhan, objDiagInfo.NhanXet, objDiagInfo.ChongchidinhKhac, objDiagInfo.SoNgayhen, objDiagInfo.ChisoIbm, objDiagInfo.ThilucMp, objDiagInfo.ThilucMt, objDiagInfo.NhanapMp, objDiagInfo.NhanapMt).Execute();
								this.log.Trace("1.1 Thêm mới lưu chẩn đoán của bệnh nhân: " + objDiagInfo.MaLuotkham);
							}
							else
							{
								SPs.SpKcbCapnhatChandoanKetluan(new long?(objDiagInfo.IdChandoan), new short?(objDiagInfo.IdBacsikham), new DateTime?(objDiagInfo.NgayChandoan), objDiagInfo.NguoiSua, objDiagInfo.NgaySua, objDiagInfo.IdPhieudieutri, new byte?(objDiagInfo.Noitru), objDiagInfo.IdPhongkham, objDiagInfo.TenPhongkham, objDiagInfo.Mach, objDiagInfo.Nhietdo, objDiagInfo.Huyetap, objDiagInfo.Nhiptim, objDiagInfo.Nhiptho, objDiagInfo.Cannang, objDiagInfo.Chieucao, objDiagInfo.Nhommau, objDiagInfo.Ketluan, objDiagInfo.LydoSangloc, objDiagInfo.KetquaHbsag, objDiagInfo.ChedoDinhduong, objDiagInfo.HuongDieutri, objDiagInfo.SongayDieutri, objDiagInfo.TrieuchungBandau, objDiagInfo.Chandoan, objDiagInfo.ChandoanKemtheo, objDiagInfo.MabenhChinh, objDiagInfo.MabenhPhu, objDiagInfo.MotaBenhchinh, objDiagInfo.IpMaysua, objDiagInfo.TenMaysua, objDiagInfo.PhanungSautiemchung, objDiagInfo.KPL1, objDiagInfo.KPL2, objDiagInfo.KPL3, objDiagInfo.KPL4, objDiagInfo.KPL5, objDiagInfo.KPL6, objDiagInfo.KPL7, objDiagInfo.KPL8, objDiagInfo.KPL9, objDiagInfo.KPL10, objDiagInfo.KPL11, objDiagInfo.KL1, objDiagInfo.KL2, objDiagInfo.KL3, objDiagInfo.KetluanNguyennhan, objDiagInfo.NhanXet, objDiagInfo.ChongchidinhKhac, objDiagInfo.SoNgayhen, objDiagInfo.ChisoIbm, objDiagInfo.ThilucMp, objDiagInfo.ThilucMt, objDiagInfo.NhanapMp, objDiagInfo.NhanapMt, new long?(objDiagInfo.IdKham), new long?(objDiagInfo.IdBenhnhan), objDiagInfo.MaLuotkham).Execute();
								this.log.Trace("1.2 Cập nhật chẩn đoán của bệnh nhân: " + objDiagInfo.MaLuotkham);
							}
							if (luudulieutiemchung && objChitiet == null)
							{
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.PhanungSautiem).EqualTo(objDiagInfo.PhanungSautiemchung).Set(KcbDonthuocChitiet.Columns.Xutri).EqualTo(objDiagInfo.HuongDieutri).Set(KcbDonthuocChitiet.Columns.KetQua).EqualTo(objDiagInfo.Ketluan).Set(KcbDonthuocChitiet.Columns.KetluanNguyennhan).EqualTo(objDiagInfo.KetluanNguyennhan).Where(KcbDonthuocChitiet.Columns.IdKham).IsEqualTo(objDiagInfo.IdKham).Execute();
							}
							this.log.Trace("2.Kết thúc lưu chẩn đoán của bệnh nhân: " + objDiagInfo.MaLuotkham);
						}
						this.log.Trace("");
						sharedDbConnectionScope.Dispose();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh chuyen vien khoi noi tru {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00024C10 File Offset: 0x00022E10
		public ActionResult UpdateExamInfo(KcbChandoanKetluan objDiagInfo, KcbDangkyKcb objRegExam, KcbLuotkham objPatientExam)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						if (objDiagInfo != null)
						{
							this.log.Trace("1.1 Bat dau ket thuc benh nhan: " + objDiagInfo.MaLuotkham);
							if (objDiagInfo.IsNew)
							{
								SPs.SpKcbThemmoiChandoanKetluan(new long?(objDiagInfo.IdChandoan), new long?(objDiagInfo.IdKham), new long?(objDiagInfo.IdBenhnhan), objDiagInfo.MaLuotkham, new short?(objDiagInfo.IdBacsikham), new DateTime?(objDiagInfo.NgayChandoan), objDiagInfo.NguoiTao, new DateTime?(objDiagInfo.NgayTao), objDiagInfo.IdKhoanoitru, objDiagInfo.IdBuonggiuong, objDiagInfo.IdBuong, objDiagInfo.IdGiuong, objDiagInfo.IdPhieudieutri, new byte?(objDiagInfo.Noitru), objDiagInfo.IdPhongkham, objDiagInfo.TenPhongkham, objDiagInfo.Mach, objDiagInfo.Nhietdo, objDiagInfo.Huyetap, objDiagInfo.Nhiptim, objDiagInfo.Nhiptho, objDiagInfo.Cannang, objDiagInfo.Chieucao, objDiagInfo.Nhommau, objDiagInfo.Ketluan, objDiagInfo.LydoSangloc, objDiagInfo.KetquaHbsag, objDiagInfo.ChedoDinhduong, objDiagInfo.HuongDieutri, objDiagInfo.SongayDieutri, objDiagInfo.TrieuchungBandau, objDiagInfo.Chandoan, objDiagInfo.ChandoanKemtheo, objDiagInfo.MabenhChinh, objDiagInfo.MabenhPhu, objDiagInfo.MotaBenhchinh, objDiagInfo.IpMaytao, objDiagInfo.TenMaytao, objDiagInfo.PhanungSautiemchung, objDiagInfo.KPL1, objDiagInfo.KPL2, objDiagInfo.KPL3, objDiagInfo.KPL4, objDiagInfo.KPL5, objDiagInfo.KPL6, objDiagInfo.KPL7, objDiagInfo.KPL8, objDiagInfo.KPL9, objDiagInfo.KPL10, objDiagInfo.KPL11, objDiagInfo.KL1, objDiagInfo.KL2, objDiagInfo.KL3, objDiagInfo.KetluanNguyennhan, objDiagInfo.NhanXet, objDiagInfo.ChongchidinhKhac, objDiagInfo.SoNgayhen, objDiagInfo.ChisoIbm, objDiagInfo.ThilucMp, objDiagInfo.ThilucMt, objDiagInfo.NhanapMp, objDiagInfo.NhanapMt).Execute();
							}
							else
							{
								SPs.SpKcbCapnhatChandoanKetluan(new long?(objDiagInfo.IdChandoan), new short?(objDiagInfo.IdBacsikham), new DateTime?(objDiagInfo.NgayChandoan), objDiagInfo.NguoiSua, objDiagInfo.NgaySua, objDiagInfo.IdPhieudieutri, new byte?(objDiagInfo.Noitru), objDiagInfo.IdPhongkham, objDiagInfo.TenPhongkham, objDiagInfo.Mach, objDiagInfo.Nhietdo, objDiagInfo.Huyetap, objDiagInfo.Nhiptim, objDiagInfo.Nhiptho, objDiagInfo.Cannang, objDiagInfo.Chieucao, objDiagInfo.Nhommau, objDiagInfo.Ketluan, objDiagInfo.LydoSangloc, objDiagInfo.KetquaHbsag, objDiagInfo.ChedoDinhduong, objDiagInfo.HuongDieutri, objDiagInfo.SongayDieutri, objDiagInfo.TrieuchungBandau, objDiagInfo.Chandoan, objDiagInfo.ChandoanKemtheo, objDiagInfo.MabenhChinh, objDiagInfo.MabenhPhu, objDiagInfo.MotaBenhchinh, objDiagInfo.IpMaysua, objDiagInfo.TenMaysua, objDiagInfo.PhanungSautiemchung, objDiagInfo.KPL1, objDiagInfo.KPL2, objDiagInfo.KPL3, objDiagInfo.KPL4, objDiagInfo.KPL5, objDiagInfo.KPL6, objDiagInfo.KPL7, objDiagInfo.KPL8, objDiagInfo.KPL9, objDiagInfo.KPL10, objDiagInfo.KPL11, objDiagInfo.KL1, objDiagInfo.KL2, objDiagInfo.KL3, objDiagInfo.KetluanNguyennhan, objDiagInfo.NhanXet, objDiagInfo.ChongchidinhKhac, objDiagInfo.SoNgayhen, objDiagInfo.ChisoIbm, objDiagInfo.ThilucMp, objDiagInfo.ThilucMt, objDiagInfo.NhanapMp, objDiagInfo.NhanapMt, new long?(objDiagInfo.IdKham), new long?(objDiagInfo.IdBenhnhan), objDiagInfo.MaLuotkham).Execute();
							}
						}
						if (objDiagInfo != null)
						{
							this.log.Trace("1.2 Luu xong chan doan cua benh nhan: " + objDiagInfo.MaLuotkham);
							SqlQuery sqlQuery = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(KcbChandoanKetluan.Columns.IdBenhnhan).IsEqualTo(objPatientExam.IdBenhnhan).And(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(objRegExam.IdKham).OrderAsc(new string[]
							{
								KcbChandoanKetluan.Columns.NgayChandoan
							});
							KcbChandoanKetluanCollection source = sqlQuery.ExecuteAsCollection<KcbChandoanKetluanCollection>();
							string[] value = (from chandoan in source.AsEnumerable<KcbChandoanKetluan>()
							let y = Utility.sDbnull(chandoan.Chandoan)
							where y != ""
							select y).ToArray<string>();
							string text = string.Join(";", value);
							string[] value2 = (from chandoan in source.AsEnumerable<KcbChandoanKetluan>()
							let y = Utility.sDbnull(chandoan.ChandoanKemtheo)
							where y != ""
							select y).ToArray<string>();
							string text2 = string.Join(";", value2);
							string[] value3 = (from benhchinh in source.AsEnumerable<KcbChandoanKetluan>()
							let y = Utility.sDbnull(benhchinh.MabenhChinh)
							where y != ""
							select y).ToArray<string>();
							string text3 = string.Join(";", value3);
							string[] value4 = (from benhphu in source.AsEnumerable<KcbChandoanKetluan>()
							let y = Utility.sDbnull(benhphu.MabenhPhu)
							where y != ""
							select y).ToArray<string>();
							string text4 = string.Join(";", value4);
							long? idbenhnhan = new long?(objPatientExam.IdBenhnhan);
							string maLuotkham = objPatientExam.MaLuotkham;
							byte? b = objPatientExam.TrangthaiNgoaitru;
							int? trangthaingoaitru = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
							b = objPatientExam.Noitru;
							int? noitrungoaitru = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
							string mabenhchinh = text3;
							string mabenhphu = text4;
							string ketLuan = objPatientExam.KetLuan;
							string huongDieutri = objPatientExam.HuongDieutri;
							string cdchinh = text;
							string cdphu = text2;
							int? lockX = new int?((int)objPatientExam.Locked);
							int? songayDieutri = objPatientExam.SongayDieutri;
							string trieuChung = objPatientExam.TrieuChung;
							string userName = globalVariables.UserName;
							DateTime? dateX = new DateTime?(globalVariables.SysDate);
							string gv_strIPAddress = globalVariables.gv_strIPAddress;
							string gv_strComputerName = globalVariables.gv_strComputerName;
							int? idbacssykham = new int?((int)objDiagInfo.IdBacsikham);
							b = objRegExam.TrangThai;
							SPs.KcbLuotkhamTrangthaiketthuckham(idbenhnhan, maLuotkham, trangthaingoaitru, noitrungoaitru, mabenhchinh, mabenhphu, ketLuan, huongDieutri, cdchinh, cdphu, lockX, songayDieutri, trieuChung, userName, dateX, gv_strIPAddress, gv_strComputerName, idbacssykham, (b != null) ? new int?((int)b.GetValueOrDefault()) : null, new long?(objRegExam.IdKham)).Execute();
							this.log.Trace("1.3 Update thanh cong trang thai cua benh nhan: " + objDiagInfo.MaLuotkham);
						}
						sharedDbConnectionScope.Dispose();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh ket thuc benh nhan", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00025410 File Offset: 0x00023610
		public ActionResult LockExamInfo(KcbLuotkham objPatientExam)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.Locked).EqualTo(objPatientExam.Locked).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(objPatientExam.NguoiKetthuc).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(objPatientExam.NgayKetthuc).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPatientExam.IdBenhnhan).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh lưu phiếu điều trị {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0002552C File Offset: 0x0002372C
		public DataTable NoitruTimkiembenhnhan(string regFrom, string regTo, string patientName, short capcuu, string maluotkham, int DepartmentID, int tthaiBuonggiuong, int chuyenkhoa)
		{
			return SPs.NoitruTimkiembenhnhan(new int?(DepartmentID), maluotkham, new int?(1), regFrom, regTo, patientName, new short?(capcuu), new int?(tthaiBuonggiuong), new int?(chuyenkhoa)).GetDataSet().Tables[0];
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0002557C File Offset: 0x0002377C
		public DataTable LayDSachBnhanThamkham(DateTime regFrom, DateTime regTo, string patientName, int Status, int SoPhieu, string DepartmentID, string LoaiBN, string MaKhoaThucHien)
		{
			return SPs.KcbThamkhamLaydanhsachBnhanChokham(new DateTime?(regFrom), new DateTime?(regTo), patientName, new int?(Status), new int?(SoPhieu), DepartmentID, LoaiBN, MaKhoaThucHien).GetDataSet().Tables[0];
		}

		// Token: 0x06000200 RID: 512 RVA: 0x000255C4 File Offset: 0x000237C4
		public DataTable LayDSachBnhanThamkhamTiemchung(DateTime regFrom, DateTime regTo, string patientName, int Status, int SoPhieu, int DepartmentID, string LoaiBN, string MaKhoaThucHien)
		{
			return SPs.KcbThamkhamLaydanhsachBnhanTiemchungChokham(new DateTime?(regFrom), new DateTime?(regTo), patientName, new int?(Status), new int?(SoPhieu), new int?(DepartmentID), LoaiBN, MaKhoaThucHien).GetDataSet().Tables[0];
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00025614 File Offset: 0x00023814
		public DataTable LayThongtinBenhnhanKCB(string PatientCode, int PatientID, int RegID)
		{
			return SPs.KcbThamkhamLaythongtinBenhnhankcb(PatientCode, new int?(PatientID), new int?(RegID)).GetDataSet().Tables[0];
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00025648 File Offset: 0x00023848
		public DataTable NoitruLaythongtinBenhnhan(string PatientCode, int PatientID)
		{
			return SPs.NoitruLaythongtinbenhnhan(PatientCode, new int?(PatientID)).GetDataSet().Tables[0];
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00025678 File Offset: 0x00023878
		public DataTable NoitruTimkiemphieudieutriTheoluotkham(byte IsAdmin, string ngaylapphieu, string PatientCode, int PatientID, string idkhoanoitru, int songayhienthi)
		{
			return SPs.NoitruTimkiemphieudieutriTheoluotkham(globalVariables.UserName, new byte?(IsAdmin), ngaylapphieu, PatientCode, new int?(PatientID), idkhoanoitru, new int?(songayhienthi)).GetDataSet().Tables[0];
		}

		// Token: 0x06000204 RID: 516 RVA: 0x000256BC File Offset: 0x000238BC
		public DataTable NoitruTimkiemlichsuBuonggiuong(string PatientCode, int PatientID, string idKhoanoitru)
		{
			return SPs.NoitruTimkiemlichsuBuonggiuong(PatientCode, new int?(PatientID), idKhoanoitru).GetDataSet().Tables[0];
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000256EC File Offset: 0x000238EC
		public DataTable NoitruTimkiemlichsuNoptientamung(string PatientCode, int PatientID, short kieutamung, int idkhoanoitru, byte noitru)
		{
			return SPs.NoitruTimkiemlichsuNoptientamung(PatientCode, new int?(PatientID), new short?(kieutamung), new int?(idkhoanoitru), new byte?(noitru)).GetDataSet().Tables[0];
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00025730 File Offset: 0x00023930
		public DataTable TimkiemBenhnhan(string PatientCode, int DepartmentId, byte noitru, int Locked)
		{
			return SPs.KcbThamkhamTimkiembenhnhan(PatientCode, new int?(DepartmentId), new byte?(noitru), new int?(Locked)).GetDataSet().Tables[0];
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0002576C File Offset: 0x0002396C
		public DataTable KcbLichsuKcbTimkiemBenhnhan(DateTime tungay, DateTime denngay, string maluotkham, int? idbenhnhan, string tenBenhnhan, string matheBhyt, int idbacsikham, string loaiBn)
		{
			DateTime? tungay2 = new DateTime?(tungay);
			DateTime? denngay2 = new DateTime?(denngay);
			int? num = idbenhnhan;
			return SPs.KcbLichsukcbTimkiembenhnhan(tungay2, denngay2, maluotkham, (num != null) ? new long?((long)num.GetValueOrDefault()) : null, tenBenhnhan, matheBhyt, new int?(idbacsikham), loaiBn).GetDataSet().Tables[0];
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000257D4 File Offset: 0x000239D4
		public DataTable KcbLichsuKcbLuotkham(int? idbenhnhan)
		{
			return SPs.KcbLichsukcbLuotkham(idbenhnhan).GetDataSet().Tables[0];
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000257FC File Offset: 0x000239FC
		public DataTable KcbLichsuKcbTimkiemphongkham(string Maluotkham)
		{
			return SPs.KcbLichsukcbTimkiemphongkham(Maluotkham).GetDataSet().Tables[0];
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00025824 File Offset: 0x00023A24
		public DataTable TimkiemThongtinBenhnhansaukhigoMaBN(string PatientCODE, int DepartmentId, string makhoathien)
		{
			return SPs.KcbThamkhamTimkiemBnhanSaukhinhapmabn(PatientCODE, new int?(DepartmentId), makhoathien).GetDataSet().Tables[0];
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00025854 File Offset: 0x00023A54
		public DataTable NoitruTimkiemThongtinBenhnhansaukhigoMaBN(string PatientCODE, int DepartmentId, string makhoathien)
		{
			return SPs.NoitruTimkiemBnhanSaukhinhapmabn(PatientCODE, new int?(DepartmentId), makhoathien).GetDataSet().Tables[0];
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00025884 File Offset: 0x00023A84
		public DataSet LaythongtinInphieuTtatDtriNgoaitru(long IdKham, string ma_luotkham)
		{
			return SPs.KcbThamkhamLaydulieuInphieuTtatDtriNgoaitru(new long?(IdKham), ma_luotkham).GetDataSet();
		}

		// Token: 0x0600020D RID: 525 RVA: 0x000258A8 File Offset: 0x00023AA8
		public DataSet LaythongtinCLSVaThuoc(int PatientID, string PatientCode, int ExamID)
		{
			return SPs.KcbThamkhamLaythongtinclsThuocTheolankham(new int?(PatientID), PatientCode, new int?(ExamID)).GetDataSet();
		}

		// Token: 0x0600020E RID: 526 RVA: 0x000258D4 File Offset: 0x00023AD4
		public DataSet NoitruLaythongtinclsThuocTheophieudieutri(int PatientID, string PatientCode, int idPhieudieutri, byte layca_dulieu_ngoaitru_chuathanhtoan, string idKhoanoitru)
		{
			return SPs.NoitruLaythongtinclsThuocTheophieudieutri(new int?(PatientID), PatientCode, new int?(idPhieudieutri), new byte?(layca_dulieu_ngoaitru_chuathanhtoan), idKhoanoitru).GetDataSet();
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00025908 File Offset: 0x00023B08
		public DataSet NoitruLayDanhsachVtthGoidichvu(int PatientID, string PatientCode)
		{
			return SPs.NoitruLaydanhsachVtthGoidichvu(new int?(PatientID), PatientCode).GetDataSet();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0002592C File Offset: 0x00023B2C
		public DataSet InMauPhieuChuyenKhoa(string maluotkham, long idbenhnhan)
		{
			return SPs.ThamkhamInmauphieuChuyenkhoa(maluotkham, new long?(idbenhnhan)).GetDataSet();
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00025950 File Offset: 0x00023B50
		public DataSet NoitruLaythongtinVTTHTrongoi(int PatientID, string PatientCode, int idPhieudieutri, int Idgoi)
		{
			return SPs.NoitruLaythongtinvtthTrongoi(new int?(PatientID), PatientCode, new int?(idPhieudieutri), new int?(Idgoi)).GetDataSet();
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00025980 File Offset: 0x00023B80
		public DataSet KcbThamkhamLaydulieuInphieuCls(int PatientID, string PatientCode, string Machidinh, string nhomincls)
		{
			return SPs.KcbThamkhamLaydulieuInphieuCls(Machidinh, nhomincls, PatientCode, new int?(PatientID)).GetDataSet();
		}

		// Token: 0x06000213 RID: 531 RVA: 0x000259A8 File Offset: 0x00023BA8
		public DataTable ClsLaokhoaInphieuChidinhCls(string AssignCode, string PatientCode, int PatientID)
		{
			return SPs.KcbThamkhamLaythongtinclsInphieuTach(AssignCode, PatientCode, new int?(PatientID)).GetDataSet().Tables[0];
		}

		// Token: 0x06000214 RID: 532 RVA: 0x000259D8 File Offset: 0x00023BD8
		public DataTable LaydanhsachBenh()
		{
			return new Select().From(DmucBenh.Schema).ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00025A0C File Offset: 0x00023C0C
		public DataTable LayThongtinInphieuCLS(int AssingID, int ServicePrintType)
		{
			return SPs.KcbThamkhamLaythongtinclsInphieuChung(new int?(AssingID), new int?(ServicePrintType)).GetDataSet().Tables[0];
		}

		// Token: 0x04000046 RID: 70
		private Logger log;
	}
}
