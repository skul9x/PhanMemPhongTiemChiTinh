using System;
using System.Collections;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x02000069 RID: 105
	public class globalVariables
	{
		// Token: 0x0400019B RID: 411
		public static string BHYT79ATH_TIEUDE = "BẢNG TỔNG HỢP ĐỀ NGHỊ THANH TOÁN CHI PHÍ KHÁM CHỮA BỆNH NGOẠI TRÚ";

		// Token: 0x0400019C RID: 412
		public static string BHYT79ATH = "BHYT79ATH";

		// Token: 0x0400019D RID: 413
		public static string BHYT79ACT_TIEUDE = "DANH SÁCH ĐỀ NGHỊ THANH TOÁN CHI PHÍ KHÁM CHỮA BỆNH NGOẠI TRÚ";

		// Token: 0x0400019E RID: 414
		public static string BHYT79ACT = "BHYT79ACT";

		// Token: 0x0400019F RID: 415
		public static string BHYT05ATH_TIEUDE = "DANH SÁCH CHI PHÍ KHÁM CHỮA BỆNH ĐA TUYẾN NỘI TỈNH";

		// Token: 0x040001A0 RID: 416
		public static string BHYT05ATH = "BHYT05ATH";

		// Token: 0x040001A1 RID: 417
		public static string BHYT05ACT_TIEUDE = "DANH SÁCH ĐỀ NGHỊ THANH TOÁN CHI PHÍ KCB NGOẠI TRÚ";

		// Token: 0x040001A2 RID: 418
		public static string BHYT05ACT = "BHYT05ACT";

		// Token: 0x040001A3 RID: 419
		public static string BHYT25ATH_TIEUDE = "DANH SÁCH ĐỀ NGHỊ THANH TOÁN CHI PHÍ KCB NGOẠI TRÚ";

		// Token: 0x040001A4 RID: 420
		public static string BHYT25ATH = "BHYT25ATH";

		// Token: 0x040001A5 RID: 421
		public static string BHYT25ACT_TIEUDE = "DANH SÁCH ĐỀ NGHỊ THANH TOÁN CHI PHÍ KCB NGOẠI TRÚ";

		// Token: 0x040001A6 RID: 422
		public static string BHYT25ACT = "BHYT25ACT";

		// Token: 0x040001A7 RID: 423
		public static string BHYT14A_TIEUDE = "THỐNG KÊ CHI PHÍ KCB NGOẠI TRÚ CÁC NHÓM ĐỐI TƯỢNG THEO TUYỄN CHUYÊN MÔN KỸ THUẬT";

		// Token: 0x040001A8 RID: 424
		public static string BHYT14A = "BHYT14A";

		// Token: 0x040001A9 RID: 425
		public static string BHYT21A_TIEUDE = "THỐNG KÊ TÌNH HÌNH DVKT SỬ DỤNG";

		// Token: 0x040001AA RID: 426
		public static string BHYT21A = "BHYT21A";

		// Token: 0x040001AB RID: 427
		public static string BHYT20A_TIEUDE = "THỐNG KÊ TÌNH HÌNH THUỐC SỬ DỤNG";

		// Token: 0x040001AC RID: 428
		public static string BHYT20A = "BHYT20A";

		// Token: 0x040001AD RID: 429
		public static int gv_intChophepchongiathuoc = 0;

		// Token: 0x040001AE RID: 430
		public static string TieudephoiBHYT = "BẢNG KÊ CHI PHÍ KHÁM, CHỮA BỆNH NGOẠI TRÚ";

		// Token: 0x040001AF RID: 431
		public static string TieudeBienlaithutien = "BIÊN LAI THU TIỀN";

		// Token: 0x040001B0 RID: 432
		public static int gv_intChophepChinhgiathuocKhiKedon = 0;

		// Token: 0x040001B1 RID: 433
		public static bool gv_blnApdungChedoDuyetBHYT = false;

		// Token: 0x040001B2 RID: 434
		public static string gv_strMaUutien = "1,2,3";

		// Token: 0x040001B3 RID: 435
		public static string gv_strIPAddress = "127.0.0.1";

		// Token: 0x040001B4 RID: 436
		public static string gv_strComputerName = "MyComputer";

		// Token: 0x040001B5 RID: 437
		public static string gv_strMaQuyenLoiHuongBHYT100Phantram = "1,2";

		// Token: 0x040001B6 RID: 438
		public static DataTable gv_dtSysparams = new DataTable();

		// Token: 0x040001B7 RID: 439
		public static DataTable gv_dtSysTieude = new DataTable();

		// Token: 0x040001B8 RID: 440
		public static DataTable gv_dtDanhmucchung = new DataTable();

		// Token: 0x040001B9 RID: 441
		public static bool gv_bQuyenSuaTieudeBaocao = true;

		// Token: 0x040001BA RID: 442
		public static int CHARACTERCASING = 0;

		// Token: 0x040001BB RID: 443
		public static int SO_BENH_AN = 0;

		// Token: 0x040001BC RID: 444
		public static decimal LUONGCOBAN = 650000m;

		// Token: 0x040001BD RID: 445
		public static bool gv_GiathuoctheoGiatrongKho = true;

		// Token: 0x040001BE RID: 446
		public static short gv_DefaultDanToc = 1;

		// Token: 0x040001BF RID: 447
		public static short gv_DefaultNoiGioiThieu = 2;

		// Token: 0x040001C0 RID: 448
		public static int SoGioTinhNgay = 5;

		// Token: 0x040001C1 RID: 449
		public static string WebPath = "";

		// Token: 0x040001C2 RID: 450
		public static string m_strPropertiesFolder = "";

		// Token: 0x040001C3 RID: 451
		public static DataTable gv_PhongNoitru = new DataTable();

		// Token: 0x040001C4 RID: 452
		public static DataTable gv_KhoaNoitru = new DataTable();

		// Token: 0x040001C5 RID: 453
		public static string NoiDungHoaDonDo = "VIỆN PHÍ NỘI TRÚ";

		// Token: 0x040001C6 RID: 454
		public static bool b_QMS_Stop = true;

		// Token: 0x040001C7 RID: 455
		public static byte gv_NhapKho = 1;

		// Token: 0x040001C8 RID: 456
		public static byte gv_XuatKho = 2;

		// Token: 0x040001C9 RID: 457
		public static byte gv_TraLaiKho = 4;

		// Token: 0x040001CA RID: 458
		public static byte gv_XuatKhoBN = 3;

		// Token: 0x040001CB RID: 459
		public static short ID_Kho = -1;

		// Token: 0x040001CC RID: 460
		public static string KhoaPhong = "";

		// Token: 0x040001CD RID: 461
		public static DataTable gv_LyDoNhapKho = new DataTable();

		// Token: 0x040001CE RID: 462
		public static DataTable gv_ChanDoanPhatthuoc = new DataTable();

		// Token: 0x040001CF RID: 463
		public static int NoiTru = 1;

		// Token: 0x040001D0 RID: 464
		public static byte[] SysLogo = null;

		// Token: 0x040001D1 RID: 465
		public static int NgoaiTru = 0;

		// Token: 0x040001D2 RID: 466
		public static int SONGAYSAOCHEP = 3;

		// Token: 0x040001D3 RID: 467
		public static string sMenuStyle = "";

		// Token: 0x040001D4 RID: 468
		public static string TrongGio = "0:00-23:59";

		// Token: 0x040001D5 RID: 469
		public static string TrongNgay = "2,3,4,5,6,7,CN";

		// Token: 0x040001D6 RID: 470
		public static string IpAddress = "";

		// Token: 0x040001D7 RID: 471
		public static string IpMacAddress = "";

		// Token: 0x040001D8 RID: 472
		public static string gv_sSymmetricAlgorithmName = "Rijndael";

		// Token: 0x040001D9 RID: 473
		public static bool LoginSuceess = false;

		// Token: 0x040001DA RID: 474
		public static int _NumberofBrlink = 0;

		// Token: 0x040001DB RID: 475
		public static int G_DUOCNOITRU = 1;

		// Token: 0x040001DC RID: 476
		public static int gv_intKIEMTRAMATHEBHYT = 0;

		// Token: 0x040001DD RID: 477
		public static int gv_intNHAPGIA_KEDONTHUOC = 0;

		// Token: 0x040001DE RID: 478
		public static int gv_intCHARACTERCASING = 0;

		// Token: 0x040001DF RID: 479
		public static int gv_intBHYT_TUDONGCHECKTRAITUYEN = 0;

		// Token: 0x040001E0 RID: 480
		public static int MIN_STT = 1;

		// Token: 0x040001E1 RID: 481
		public static int MAX_STT = 200;

		// Token: 0x040001E2 RID: 482
		public static int G_DUOCNGOAITRU = 1;

		// Token: 0x040001E3 RID: 483
		public static bool gv_ConnectSuccess = false;

		// Token: 0x040001E4 RID: 484
		public static string gv_strBOTENDIACHINH = "";

		// Token: 0x040001E5 RID: 485
		public static string SOMAYLE = "";

		// Token: 0x040001E6 RID: 486
		public static string ACCOUNTCLINIC = "01065";

		// Token: 0x040001E7 RID: 487
		public static string SERVEY_CODE = "01";

		// Token: 0x040001E8 RID: 488
		public static string BHYT = "BHYT";

		// Token: 0x040001E9 RID: 489
		public static int CURRENT_YEAR = DateTime.Now.Year;

		// Token: 0x040001EA RID: 490
		public static string sFolderName = Application.StartupPath + "/File_Config/";

		// Token: 0x040001EB RID: 491
		public static string SO_LO = "SO_LO";

		// Token: 0x040001EC RID: 492
		public static bool CheckDrugQuantity = false;

		// Token: 0x040001ED RID: 493
		public static bool PressViewSluongTon = false;

		// Token: 0x040001EE RID: 494
		public static bool DonThuocChuyenTheoDoiTuong = false;

		// Token: 0x040001EF RID: 495
		public static string ServerName = ".";

		// Token: 0x040001F0 RID: 496
		public static string sUName = "sa";

		// Token: 0x040001F1 RID: 497
		public static string LOAINHOMTHUOC = "THUOC";

		// Token: 0x040001F2 RID: 498
		public static string sPwd = "sa";

		// Token: 0x040001F3 RID: 499
		public static string sDbName = "RISLINK_DB";

		// Token: 0x040001F4 RID: 500
		public static bool gv_drug_XacNhanTaiChinh = false;

		// Token: 0x040001F5 RID: 501
		public static bool gv_TuSinhSo_BA = false;

		// Token: 0x040001F6 RID: 502
		public static string IsXacNhan = "TATCA";

		// Token: 0x040001F7 RID: 503
		public static string gv_BacSyNgoaitru = "BS_NGOAITRU";

		// Token: 0x040001F8 RID: 504
		public static string gv_BacSyNoitru = "BS_NOITRU";

		// Token: 0x040001F9 RID: 505
		public static string gv_ThuNgan = "NV_THUNGAN";

		// Token: 0x040001FA RID: 506
		public static string gv_YTA = "YTA";

		// Token: 0x040001FB RID: 507
		public static string gv_MaLoaiNhaVien = "MA_LOAI_NVIEN";

		// Token: 0x040001FC RID: 508
		public static bool gv_KiemTraSoLuongGoiDV = false;

		// Token: 0x040001FD RID: 509
		public static string gv_MaKieuGiuongBenh = "GIUONG";

		// Token: 0x040001FE RID: 510
		public static string gv_NhomCLS = "NHOM_CLS";

		// Token: 0x040001FF RID: 511
		public static string gv_MaCLS = "CLS";

		// Token: 0x04000200 RID: 512
		public static string gv_MaThuoc = "THUOC";

		// Token: 0x04000201 RID: 513
		public static string gv_MaGiuong = "GIUONG";

		// Token: 0x04000202 RID: 514
		public static string gv_MaPhong = "PHONG";

		// Token: 0x04000203 RID: 515
		public static int KHOKEDON = -1;

		// Token: 0x04000204 RID: 516
		public static string gv_MaVatTu = "VT";

		// Token: 0x04000205 RID: 517
		public static string gv_MaChiPhiThem = "CHIPHI_THEM";

		// Token: 0x04000206 RID: 518
		public static int PresTypeChiPhiThem = 1;

		// Token: 0x04000207 RID: 519
		public static string gv_PhieuBHYT_NoiTru = "MOI";

		// Token: 0x04000208 RID: 520
		public static int gv_KieuThanhToanNgoaiTru = 0;

		// Token: 0x04000209 RID: 521
		public static int gv_KieuThanhToanNoiTru = 1;

		// Token: 0x0400020A RID: 522
		public static int gv_KieuThanhToanGoiDvu = 3;

		// Token: 0x0400020B RID: 523
		public static int gv_KieuThanhToanTamUng = 2;

		// Token: 0x0400020C RID: 524
		public static string gv_strMaThuTuIn_BHYT = "STT_INPHOIBHYT";

		// Token: 0x0400020D RID: 525
		public static string gv_strMaThuTuIn_DV = "STT_IN_DICHVU";

		// Token: 0x0400020E RID: 526
		public static string MA_KHOA_THIEN = "KYC";

		// Token: 0x0400020F RID: 527
		public static string ten_khoathuchien = "KYC";

		// Token: 0x04000210 RID: 528
		public static DmucKhoaphong _DmucKhoaphong = null;

		// Token: 0x04000211 RID: 529
		public static DmucNhanvien _objNhanvien = null;

		// Token: 0x04000212 RID: 530
		public static string MA_PHONG_THIEN = "108";

		// Token: 0x04000213 RID: 531
		public static string MA_NHOM_BLY = "MA_NHOM_BLY";

		// Token: 0x04000214 RID: 532
		public static bool gv_UserAcceptDeleted = false;

		// Token: 0x04000215 RID: 533
		public static DataTable gv_LyDoPhieuChi = new DataTable();

		// Token: 0x04000216 RID: 534
		public static DataTable gv_LyDoPhieuThu = new DataTable();

		// Token: 0x04000217 RID: 535
		public static DataTable gv_BenhKemTheo = new DataTable();

		// Token: 0x04000218 RID: 536
		public static DataTable gv_ChiDanThemThuoc = new DataTable();

		// Token: 0x04000219 RID: 537
		public static DataTable gv_DataKetLuanGoi = new DataTable();

		// Token: 0x0400021A RID: 538
		public static DataTable gv_DataLoiDanBS = new DataTable();

		// Token: 0x0400021B RID: 539
		public static DataTable gv_DataDonViDung = new DataTable();

		// Token: 0x0400021C RID: 540
		public static DataTable gv_DataCachDung = new DataTable();

		// Token: 0x0400021D RID: 541
		public static DataTable gv_DataSoLanDung = new DataTable();

		// Token: 0x0400021E RID: 542
		public static DataTable gv_DataTaiKham = new DataTable();

		// Token: 0x0400021F RID: 543
		public static DataTable gv_DataLyDotraLai = new DataTable();

		// Token: 0x04000220 RID: 544
		public static DataTable gv_DataNgheNghiep = new DataTable();

		// Token: 0x04000221 RID: 545
		public static DataTable gv_LyDoMienGiam = new DataTable();

		// Token: 0x04000222 RID: 546
		public static string DANHSACHKHO = "";

		// Token: 0x04000223 RID: 547
		public static int gv_SoGioCanhBao = 3;

		// Token: 0x04000224 RID: 548
		public static string gv_strTuyenBHYT = "TUYEN1";

		// Token: 0x04000225 RID: 549
		public static string gv_strReportFolder = Application.StartupPath + "\\Reports\\";

		// Token: 0x04000226 RID: 550
		public static string KhoaDuoc = "KHOA DƯỢC";

		// Token: 0x04000227 RID: 551
		public static DataTable gv_DonThuocMau = new DataTable();

		// Token: 0x04000228 RID: 552
		public static bool QUYEN_MOKHOA_TATCA = false;

		// Token: 0x04000229 RID: 553
		public static bool QUYEN_HUYTHANHTOAN_TATCA = false;

		// Token: 0x0400022A RID: 554
		public static bool QUYEN_TRALAI_TIEN = false;

		// Token: 0x0400022B RID: 555
		public static bool QUYEN_SUANGAY_THANHTOAN = false;

		// Token: 0x0400022C RID: 556
		public static SqlConnection SqlConn;

		// Token: 0x0400022D RID: 557
		public static OleDbConnection OleDbConnection;

		// Token: 0x0400022E RID: 558
		public static string SqlConnectionString;

		// Token: 0x0400022F RID: 559
		public static string ProviderName = "ORM";

		// Token: 0x04000230 RID: 560
		public static SqlDataProvider SQLProvider;

		// Token: 0x04000231 RID: 561
		public static int GioiHanTuoi = -1;

		// Token: 0x04000232 RID: 562
		public static bool gv_ThanhToanKhamTaiTiepDon = false;

		// Token: 0x04000233 RID: 563
		public static string gv_strNoiDKKCBBD = "065";

		// Token: 0x04000234 RID: 564
		public static string Branch_ID = "HIS";

		// Token: 0x04000235 RID: 565
		public static string gv_strNoicapBHYT = "01";

		// Token: 0x04000236 RID: 566
		public static string gv_strTendoituongNoiTinhKCBBD = "A. BỆNH NHÂN NỘI TỈNH KCB BAN ĐẦU";

		// Token: 0x04000237 RID: 567
		public static string gv_strTendoituongNoitinhKhongKCBBD = "B. BỆNH NHÂN NỘI TỈNH ĐẾN";

		// Token: 0x04000238 RID: 568
		public static string gv_strTendoituongNgoaitinh = "C. BỆNH NHÂN NGOẠI TỈNH ĐẾN";

		// Token: 0x04000239 RID: 569
		public static string Branch_Name = "HIS";

		// Token: 0x0400023A RID: 570
		public static string ParentBranch_Name = "Lĩnh Nam";

		// Token: 0x0400023B RID: 571
		public static bool IsAdminLogin = false;

		// Token: 0x0400023C RID: 572
		public static string Branch_Address = "Hà Nội";

		// Token: 0x0400023D RID: 573
		public static string Branch_Phone = "0904 648006";

		// Token: 0x0400023E RID: 574
		public static string Branch_Email = "trangdm@daosen.com.vn";

		// Token: 0x0400023F RID: 575
		public static string Branch_Website = "www.daosen.com.vn";

		// Token: 0x04000240 RID: 576
		public static string UserName = "";

		// Token: 0x04000241 RID: 577
		public static int gv_intCurrMonth;

		// Token: 0x04000242 RID: 578
		public static int gv_intCurrYear;

		// Token: 0x04000243 RID: 579
		public static string DisplayLanguage = "VN";

		// Token: 0x04000244 RID: 580
		public static string gv_sFormat = "### ### ### ### ###.##";

		// Token: 0x04000245 RID: 581
		public static string gv_sAnnouce = "Thông báo";

		// Token: 0x04000246 RID: 582
		public static DataGridView CurrDtGridView;

		// Token: 0x04000247 RID: 583
		public static ArrayList gv_arrKeySearch = new ArrayList();

		// Token: 0x04000248 RID: 584
		public static bool gv_bCrptHasCached = false;

		// Token: 0x04000249 RID: 585
		public static bool IsAdmin = false;

		// Token: 0x0400024A RID: 586
		public static DateTime SysDate = DateTime.Now;

		// Token: 0x0400024B RID: 587
		public static int gv_intServiceType_ID = -1;

		// Token: 0x0400024C RID: 588
		public static string gv_strTenNhanvien = "";

		// Token: 0x0400024D RID: 589
		public static string gv_strDiadiem = "Hà Nội";

		// Token: 0x0400024E RID: 590
		public static short idKhoatheoMay = -1;

		// Token: 0x0400024F RID: 591
		public static short IdKhoaNhanvien = -1;

		// Token: 0x04000250 RID: 592
		public static short gv_intIDNhanvien = -1;

		// Token: 0x04000251 RID: 593
		public static int AnnounceTime = 10;

		// Token: 0x04000252 RID: 594
		public static int CheckByService = 0;

		// Token: 0x04000253 RID: 595
		public static string DelegateUser = "";

		// Token: 0x04000254 RID: 596
		public static ArrayList ArrDelegateUser;

		// Token: 0x04000255 RID: 597
		public static string PaymentList = "";

		// Token: 0x04000256 RID: 598
		public static string ServiceList = "";

		// Token: 0x04000257 RID: 599
		public static string FunctionName = "";

		// Token: 0x04000258 RID: 600
		public static string SubSystemName = "";

		// Token: 0x04000259 RID: 601
		public static int FunctionID = -1;

		// Token: 0x0400025A RID: 602
		public static bool FinishProcess = false;

		// Token: 0x0400025B RID: 603
		public static string CurrCodeGenStatus = "";

		// Token: 0x0400025C RID: 604
		public static string AssName = "";

		// Token: 0x0400025D RID: 605
		public static string AppActiveKey = "";

		// Token: 0x0400025E RID: 606
		public static string StoreKeepers = "";

		// Token: 0x0400025F RID: 607
		public static string Doctors = "";

		// Token: 0x04000260 RID: 608
		public static string Guardian = "";

		// Token: 0x04000261 RID: 609
		public static string Clerk = "";

		// Token: 0x04000262 RID: 610
		public static string Assistant = "";

		// Token: 0x04000263 RID: 611
		public static string Receptionist = "";

		// Token: 0x04000264 RID: 612
		public static string DiagnosticDoctor = "";

		// Token: 0x04000265 RID: 613
		public static string AssignDoctor = "";

		// Token: 0x04000266 RID: 614
		public static string Accountant = "";

		// Token: 0x04000267 RID: 615
		public static string Druggist = "";

		// Token: 0x04000268 RID: 616
		public static string FlowName = "FLOW1";

		// Token: 0x04000269 RID: 617
		public static int Display = 0;

		// Token: 0x0400026A RID: 618
		public static short gv_intPhongNhanvien = -1;

		// Token: 0x0400026B RID: 619
		public static bool CheckDrugLimit = false;

		// Token: 0x0400026C RID: 620
		public static string FORMTITLE = "HISLINK";

		// Token: 0x0400026D RID: 621
		public static bool b_ConnectedLis = false;

		// Token: 0x0400026E RID: 622
		public static bool b_LISConnectionState = false;

		// Token: 0x0400026F RID: 623
		public static DataTable g_dtConfigService = new DataTable();

		// Token: 0x04000270 RID: 624
		public static DataTable gv_dtDmucNoiKCBBD = new DataTable();

		// Token: 0x04000271 RID: 625
		public static DataTable gv_dtDmucPhongban = new DataTable();

		// Token: 0x04000272 RID: 626
		public static DataTable gv_dtDmucBenh = new DataTable();

		// Token: 0x04000273 RID: 627
		public static DataTable g_dtConfigLablink = new DataTable();

		// Token: 0x04000274 RID: 628
		public static DataTable g_dtMeasureUnit = new DataTable();

		// Token: 0x04000275 RID: 629
		public static DataTable gv_dtDmucLoaibenh = new DataTable();

		// Token: 0x04000276 RID: 630
		public static DataTable gv_dtDmucChung = new DataTable();

		// Token: 0x04000277 RID: 631
		public static DataTable gv_dtDmucDichvuKcb = new DataTable();

		// Token: 0x04000278 RID: 632
		public static DataTable gv_DataKetLuan = new DataTable();

		// Token: 0x04000279 RID: 633
		public static DataTable gv_DataChanDoan = new DataTable();

		// Token: 0x0400027A RID: 634
		public static DataTable gv_DataMauChanDoan = new DataTable();

		// Token: 0x0400027B RID: 635
		public static DataTable gv_DiaChi = new DataTable();

		// Token: 0x0400027C RID: 636
		public static DataTable gv_dtDmucNhanvien = new DataTable();

		// Token: 0x0400027D RID: 637
		public static int ChophepNhapkhoLe = 0;

		// Token: 0x0400027E RID: 638
		public static string MaKhoaXn = "XN";

		// Token: 0x0400027F RID: 639
		public static DataTable gv_dtQheDoituongThuoc = new DataTable();

		// Token: 0x04000280 RID: 640
		public static DataTable gv_dtQheDoituongDichvu = new DataTable();

		// Token: 0x04000281 RID: 641
		public static DataTable gv_dtDmucDiachinh = new DataTable();

		// Token: 0x04000282 RID: 642
		public static DataTable gv_dtDmucLoaiDichvuCls = new DataTable();

		// Token: 0x04000283 RID: 643
		public static DataTable gv_dtDmucDichvuCls = new DataTable();

		// Token: 0x04000284 RID: 644
		public static DataTable gv_dtDmucDichvuClsChitiet = new DataTable();

		// Token: 0x04000285 RID: 645
		public static bool HasAddedCols = false;

		// Token: 0x04000286 RID: 646
		public static string str_ConnectionstringLis = "";

		// Token: 0x04000287 RID: 647
		public static DataTable g_dsInsurance_Num = new DataTable();

		// Token: 0x04000288 RID: 648
		public static DataTable g_dtObjectServiceList = new DataTable();

		// Token: 0x04000289 RID: 649
		public static DataTable g_dtObjectTypeRelationSurgery = new DataTable();

		// Token: 0x0400028A RID: 650
		public static DataTable g_dtMaterialList = new DataTable();

		// Token: 0x0400028B RID: 651
		public static Color SystemColor = Color.FromArgb(255, 224, 192);

		// Token: 0x0400028C RID: 652
		public static int gv_intKT_TT_ChuyenCLS_DV = 0;

		// Token: 0x0400028D RID: 653
		public static int gv_intKT_TT_ChuyenCLS_BHYT = 0;

		// Token: 0x0400028E RID: 654
		public static string gv_strBHYT_MAQUYENLOI_UUTIEN = "";

		// Token: 0x0400028F RID: 655
		public static int g_Lock_Pres = 0;

		// Token: 0x04000290 RID: 656
		public static string gv_strICD_BENH_AN_NGOAI_TRU = "";

		// Token: 0x04000291 RID: 657
		public static int gv_intSO_BENH_AN_BATDAU;

		// Token: 0x04000292 RID: 658
		public static string gv_strMA_BHYT_KT = "";
	}
}
