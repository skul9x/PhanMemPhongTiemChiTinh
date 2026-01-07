using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Windows.Forms;
using SubSonic;

namespace VNS.Libs
{
	// Token: 0x020000A2 RID: 162
	public class globalVariables
	{
		// Token: 0x040003D4 RID: 980
		public static string DC_DM_BENHAN = "DM_BA";

		// Token: 0x040003D5 RID: 981
		public static string DC_NHOMIN_CLS = "NHOM_INPHIEU_CLS";

		// Token: 0x040003D6 RID: 982
		public static string BA_THA = "THA";

		// Token: 0x040003D7 RID: 983
		public static string BA_RHM = "RHM";

		// Token: 0x040003D8 RID: 984
		public static string BA_DTD = "DTD";

		// Token: 0x040003D9 RID: 985
		public static string BA_BAS = "BAS";

		// Token: 0x040003DA RID: 986
		public static string BA_COP = "COP";

		// Token: 0x040003DB RID: 987
		public static string BA_VGB = "VGB";

		// Token: 0x040003DC RID: 988
		public static string BA_TMH = "TMH";

		// Token: 0x040003DD RID: 989
		public static string BA_THU = "THU";

		// Token: 0x040003DE RID: 990
		public static bool IsValidLicense = false;

		// Token: 0x040003DF RID: 991
		public static bool IsValidLicenseType = false;

		// Token: 0x040003E0 RID: 992
		public static string StringLicense = "";

		// Token: 0x040003E1 RID: 993
		public static string BHYT79ATH_TIEUDE = "BẢNG TỔNG HỢP ĐỀ NGHỊ THANH TOÁN CHI PHÍ KHÁM CHỮA BỆNH NGOẠI TRÚ";

		// Token: 0x040003E2 RID: 994
		public static string BHYT79ATH = "BHYT79ATH";

		// Token: 0x040003E3 RID: 995
		public static string BHYT79ACT_TIEUDE = "DANH SÁCH ĐỀ NGHỊ THANH TOÁN CHI PHÍ KHÁM CHỮA BỆNH NGOẠI TRÚ";

		// Token: 0x040003E4 RID: 996
		public static string BHYT79ACT = "BHYT79ACT";

		// Token: 0x040003E5 RID: 997
		public static string BHYT05ATH_TIEUDE = "DANH SÁCH CHI PHÍ KHÁM CHỮA BỆNH ĐA TUYẾN NỘI TỈNH";

		// Token: 0x040003E6 RID: 998
		public static string BHYT05ATH = "BHYT05ATH";

		// Token: 0x040003E7 RID: 999
		public static string BHYT05ACT_TIEUDE = "DANH SÁCH ĐỀ NGHỊ THANH TOÁN CHI PHÍ KCB NGOẠI TRÚ";

		// Token: 0x040003E8 RID: 1000
		public static string BHYT05ACT = "BHYT05ACT";

		// Token: 0x040003E9 RID: 1001
		public static string BHYT25ATH_TIEUDE = "DANH SÁCH ĐỀ NGHỊ THANH TOÁN CHI PHÍ KCB NGOẠI TRÚ";

		// Token: 0x040003EA RID: 1002
		public static string BHYT25ATH = "BHYT25ATH";

		// Token: 0x040003EB RID: 1003
		public static string BHYT25ACT_TIEUDE = "DANH SÁCH ĐỀ NGHỊ THANH TOÁN CHI PHÍ KCB NGOẠI TRÚ";

		// Token: 0x040003EC RID: 1004
		public static string BHYT25ACT = "BHYT25ACT";

		// Token: 0x040003ED RID: 1005
		public static string BHYT14A_TIEUDE = "THỐNG KÊ CHI PHÍ KCB NGOẠI TRÚ CÁC NHÓM ĐỐI TƯỢNG THEO TUYỄN CHUYÊN MÔN KỸ THUẬT";

		// Token: 0x040003EE RID: 1006
		public static string BHYT14A = "BHYT14A";

		// Token: 0x040003EF RID: 1007
		public static string BHYT21A_TIEUDE = "THỐNG KÊ TÌNH HÌNH DVKT SỬ DỤNG";

		// Token: 0x040003F0 RID: 1008
		public static string BHYT21A = "BHYT21A";

		// Token: 0x040003F1 RID: 1009
		public static string BHYT20A_TIEUDE = "THỐNG KÊ TÌNH HÌNH THUỐC SỬ DỤNG";

		// Token: 0x040003F2 RID: 1010
		public static string BHYT20A = "BHYT20A";

		// Token: 0x040003F3 RID: 1011
		public static int gv_intChophepchongiathuoc = 0;

		// Token: 0x040003F4 RID: 1012
		public static string TieudephoiBHYT = "BẢNG KÊ CHI PHÍ KHÁM, CHỮA BỆNH NGOẠI TRÚ";

		// Token: 0x040003F5 RID: 1013
		public static string TieudeBienlaithutien = "BIÊN LAI THU TIỀN";

		// Token: 0x040003F6 RID: 1014
		public static int gv_intChophepChinhgiathuocKhiKedon = 0;

		// Token: 0x040003F7 RID: 1015
		public static bool gv_blnApdungChedoDuyetBHYT = false;

		// Token: 0x040003F8 RID: 1016
		public static string gv_strMaUutien = "1,2,3";

		// Token: 0x040003F9 RID: 1017
		public static string gv_strIPAddress = "";

		// Token: 0x040003FA RID: 1018
		public static string gv_strComputerName = "";

		// Token: 0x040003FB RID: 1019
		public static string gv_strMacAddress = "";

		// Token: 0x040003FC RID: 1020
		public static string gv_strMaQuyenLoiHuongBHYT100Phantram = "1,2";

		// Token: 0x040003FD RID: 1021
		public static DataTable gv_dtSysparams = new DataTable();

		// Token: 0x040003FE RID: 1022
		public static DataTable gv_dtSysTieude = new DataTable();

		// Token: 0x040003FF RID: 1023
		public static DataTable gv_dtDanhmucchung = new DataTable();

		// Token: 0x04000400 RID: 1024
		public static DataTable gv_dtKhoaPhongNgoaiTru = new DataTable();

		// Token: 0x04000401 RID: 1025
		public static DataTable gv_dtDoituong = new DataTable();

		// Token: 0x04000402 RID: 1026
		public static int CHARACTERCASING = 0;

		// Token: 0x04000403 RID: 1027
		public static int SO_BENH_AN = 0;

		// Token: 0x04000404 RID: 1028
		public static decimal LUONGCOBAN = 650000m;

		// Token: 0x04000405 RID: 1029
		public static bool gv_GiathuoctheoGiatrongKho = true;

		// Token: 0x04000406 RID: 1030
		public static short gv_DefaultDanToc = 1;

		// Token: 0x04000407 RID: 1031
		public static short gv_DefaultNoiGioiThieu = 2;

		// Token: 0x04000408 RID: 1032
		public static int SoGioTinhNgay = 5;

		// Token: 0x04000409 RID: 1033
		public static string WebPath = "";

		// Token: 0x0400040A RID: 1034
		public static string m_strPropertiesFolder = "";

		// Token: 0x0400040B RID: 1035
		public static DataTable gv_PhongNoitru = new DataTable();

		// Token: 0x0400040C RID: 1036
		public static DataTable gv_KhoaNoitru = new DataTable();

		// Token: 0x0400040D RID: 1037
		public static DataTable gv_danhmucbenhan = new DataTable();

		// Token: 0x0400040E RID: 1038
		public static string NoiDungHoaDonDo = "VIỆN PHÍ NỘI TRÚ";

		// Token: 0x0400040F RID: 1039
		public static bool b_QMS_Stop = true;

		// Token: 0x04000410 RID: 1040
		public static byte gv_NhapKho = 1;

		// Token: 0x04000411 RID: 1041
		public static byte gv_XuatKho = 2;

		// Token: 0x04000412 RID: 1042
		public static byte gv_TraLaiKho = 4;

		// Token: 0x04000413 RID: 1043
		public static byte gv_XuatKhoBN = 3;

		// Token: 0x04000414 RID: 1044
		public static short ID_Kho = -1;

		// Token: 0x04000415 RID: 1045
		public static string KhoaPhong = "";

		// Token: 0x04000416 RID: 1046
		public static DataTable gv_LyDoNhapKho = new DataTable();

		// Token: 0x04000417 RID: 1047
		public static DataTable gv_ChanDoanPhatthuoc = new DataTable();

		// Token: 0x04000418 RID: 1048
		public static int NoiTru = 1;

		// Token: 0x04000419 RID: 1049
		public static byte[] SysLogo = null;

		// Token: 0x0400041A RID: 1050
		public static int NgoaiTru = 0;

		// Token: 0x0400041B RID: 1051
		public static int SONGAYSAOCHEP = 3;

		// Token: 0x0400041C RID: 1052
		public static string sMenuStyle = "";

		// Token: 0x0400041D RID: 1053
		public static string TrongGio = "0:00-23:59";

		// Token: 0x0400041E RID: 1054
		public static string TrongNgay = "2,3,4,5,6,7,CN";

		// Token: 0x0400041F RID: 1055
		public static string gv_sSymmetricAlgorithmName = "Rijndael";

		// Token: 0x04000420 RID: 1056
		public static bool LoginSuceess = false;

		// Token: 0x04000421 RID: 1057
		public static int _NumberofBrlink = 0;

		// Token: 0x04000422 RID: 1058
		public static int G_DUOCNOITRU = 1;

		// Token: 0x04000423 RID: 1059
		public static int gv_intKIEMTRAMATHEBHYT = 0;

		// Token: 0x04000424 RID: 1060
		public static int gv_intNHAPGIA_KEDONTHUOC = 0;

		// Token: 0x04000425 RID: 1061
		public static int gv_intCHARACTERCASING = 0;

		// Token: 0x04000426 RID: 1062
		public static int gv_intBHYT_TUDONGCHECKTRAITUYEN = 0;

		// Token: 0x04000427 RID: 1063
		public static int MIN_STT = 1;

		// Token: 0x04000428 RID: 1064
		public static int MAX_STT = 200;

		// Token: 0x04000429 RID: 1065
		public static int G_DUOCNGOAITRU = 1;

		// Token: 0x0400042A RID: 1066
		public static bool gv_ConnectSuccess = false;

		// Token: 0x0400042B RID: 1067
		public static string gv_strBOTENDIACHINH = "";

		// Token: 0x0400042C RID: 1068
		public static string SOMAYLE = "";

		// Token: 0x0400042D RID: 1069
		public static string ACCOUNTCLINIC = "01065";

		// Token: 0x0400042E RID: 1070
		public static string SERVEY_CODE = "01";

		// Token: 0x0400042F RID: 1071
		public static string BHYT = "BHYT";

		// Token: 0x04000430 RID: 1072
		public static int CURRENT_YEAR = DateTime.Now.Year;

		// Token: 0x04000431 RID: 1073
		public static string sFolderName = Application.StartupPath + "/File_Config/";

		// Token: 0x04000432 RID: 1074
		public static string SO_LO = "SO_LO";

		// Token: 0x04000433 RID: 1075
		public static bool CheckDrugQuantity = false;

		// Token: 0x04000434 RID: 1076
		public static bool PressViewSluongTon = false;

		// Token: 0x04000435 RID: 1077
		public static bool DonThuocChuyenTheoDoiTuong = false;

		// Token: 0x04000436 RID: 1078
		public static string ServerName = ".";

		// Token: 0x04000437 RID: 1079
		public static string sUName = "sa";

		// Token: 0x04000438 RID: 1080
		public static string LOAINHOMTHUOC = "THUOC";

		// Token: 0x04000439 RID: 1081
		public static string sPwd = "sa";

		// Token: 0x0400043A RID: 1082
		public static string sDbName = "RISLINK_DB";

		// Token: 0x0400043B RID: 1083
		public static bool gv_drug_XacNhanTaiChinh = false;

		// Token: 0x0400043C RID: 1084
		public static bool gv_TuSinhSo_BA = false;

		// Token: 0x0400043D RID: 1085
		public static string IsXacNhan = "TATCA";

		// Token: 0x0400043E RID: 1086
		public static string gv_BacSyNgoaitru = "BS_NGOAITRU";

		// Token: 0x0400043F RID: 1087
		public static string gv_BacSyNoitru = "BS_NOITRU";

		// Token: 0x04000440 RID: 1088
		public static string gv_ThuNgan = "NV_THUNGAN";

		// Token: 0x04000441 RID: 1089
		public static string gv_YTA = "YTA";

		// Token: 0x04000442 RID: 1090
		public static string gv_MaLoaiNhaVien = "MA_LOAI_NVIEN";

		// Token: 0x04000443 RID: 1091
		public static bool gv_KiemTraSoLuongGoiDV = false;

		// Token: 0x04000444 RID: 1092
		public static string gv_MaKieuGiuongBenh = "GIUONG";

		// Token: 0x04000445 RID: 1093
		public static string gv_NhomCLS = "NHOM_CLS";

		// Token: 0x04000446 RID: 1094
		public static string gv_MaCLS = "CLS";

		// Token: 0x04000447 RID: 1095
		public static string gv_MaThuoc = "THUOC";

		// Token: 0x04000448 RID: 1096
		public static string gv_MaGiuong = "GIUONG";

		// Token: 0x04000449 RID: 1097
		public static string gv_MaPhong = "PHONG";

		// Token: 0x0400044A RID: 1098
		public static int KHOKEDON = -1;

		// Token: 0x0400044B RID: 1099
		public static string gv_MaVatTu = "VT";

		// Token: 0x0400044C RID: 1100
		public static string gv_MaChiPhiThem = "CHIPHI_THEM";

		// Token: 0x0400044D RID: 1101
		public static int PresTypeChiPhiThem = 1;

		// Token: 0x0400044E RID: 1102
		public static string gv_PhieuBHYT_NoiTru = "MOI";

		// Token: 0x0400044F RID: 1103
		public static int gv_KieuThanhToanNgoaiTru = 0;

		// Token: 0x04000450 RID: 1104
		public static int gv_KieuThanhToanNoiTru = 1;

		// Token: 0x04000451 RID: 1105
		public static int gv_KieuThanhToanGoiDvu = 3;

		// Token: 0x04000452 RID: 1106
		public static int gv_KieuThanhToanTamUng = 2;

		// Token: 0x04000453 RID: 1107
		public static string MA_KHOA_THIEN = "KYC";

		// Token: 0x04000454 RID: 1108
		public static string ten_khoathuchien = "KYC";

		// Token: 0x04000455 RID: 1109
		public static string MA_PHONG_THIEN = "108";

		// Token: 0x04000456 RID: 1110
		public static string MA_NHOM_BLY = "MA_NHOM_BLY";

		// Token: 0x04000457 RID: 1111
		public static bool gv_UserAcceptDeleted = false;

		// Token: 0x04000458 RID: 1112
		public static DataTable gv_LyDoPhieuChi = new DataTable();

		// Token: 0x04000459 RID: 1113
		public static DataTable gv_LyDoPhieuThu = new DataTable();

		// Token: 0x0400045A RID: 1114
		public static DataTable gv_BenhKemTheo = new DataTable();

		// Token: 0x0400045B RID: 1115
		public static DataTable gv_ChiDanThemThuoc = new DataTable();

		// Token: 0x0400045C RID: 1116
		public static DataTable gv_DataKetLuanGoi = new DataTable();

		// Token: 0x0400045D RID: 1117
		public static DataTable gv_DataLoiDanBS = new DataTable();

		// Token: 0x0400045E RID: 1118
		public static DataTable gv_DataDonViDung = new DataTable();

		// Token: 0x0400045F RID: 1119
		public static DataTable gv_DataCachDung = new DataTable();

		// Token: 0x04000460 RID: 1120
		public static DataTable gv_DataSoLanDung = new DataTable();

		// Token: 0x04000461 RID: 1121
		public static DataTable gv_DataTaiKham = new DataTable();

		// Token: 0x04000462 RID: 1122
		public static DataTable gv_DataLyDotraLai = new DataTable();

		// Token: 0x04000463 RID: 1123
		public static DataTable gv_DataNgheNghiep = new DataTable();

		// Token: 0x04000464 RID: 1124
		public static DataTable gv_LyDoMienGiam = new DataTable();

		// Token: 0x04000465 RID: 1125
		public static string DANHSACHKHO = "";

		// Token: 0x04000466 RID: 1126
		public static int gv_SoGioCanhBao = 3;

		// Token: 0x04000467 RID: 1127
		public static string gv_strTuyenBHYT = "TUYEN1";

		// Token: 0x04000468 RID: 1128
		public static string gv_strReportFolder = Application.StartupPath + "\\Reports\\";

		// Token: 0x04000469 RID: 1129
		public static string KhoaDuoc = "KHOA DƯỢC";

		// Token: 0x0400046A RID: 1130
		public static DataTable gv_DonThuocMau = new DataTable();

		// Token: 0x0400046B RID: 1131
		public static SqlConnection SqlConn;

		// Token: 0x0400046C RID: 1132
		public static OleDbConnection OleDbConnection;

		// Token: 0x0400046D RID: 1133
		public static string SqlConnectionString;

		// Token: 0x0400046E RID: 1134
		public static string ProviderName = "ORM";

		// Token: 0x0400046F RID: 1135
		public static SqlDataProvider SQLProvider;

		// Token: 0x04000470 RID: 1136
		public static int GioiHanTuoi = -1;

		// Token: 0x04000471 RID: 1137
		public static bool gv_ThanhToanKhamTaiTiepDon = false;

		// Token: 0x04000472 RID: 1138
		public static string gv_strNoiDKKCBBD = "065";

		// Token: 0x04000473 RID: 1139
		public static string Branch_ID = "HIS";

		// Token: 0x04000474 RID: 1140
		public static string gv_strNoicapBHYT = "01";

		// Token: 0x04000475 RID: 1141
		public static string GvStrTendoituongNoiTinhKcbbd = "A. BỆNH NHÂN NỘI TỈNH KCB BAN ĐẦU";

		// Token: 0x04000476 RID: 1142
		public static string GvStrTendoituongNoitinhKhongKcbbd = "B. BỆNH NHÂN NỘI TỈNH ĐẾN";

		// Token: 0x04000477 RID: 1143
		public static string GvStrTendoituongNgoaitinh = "C. BỆNH NHÂN NGOẠI TỈNH ĐẾN";

		// Token: 0x04000478 RID: 1144
		public static string Branch_Name = "HIS";

		// Token: 0x04000479 RID: 1145
		public static string ParentBranch_Name = "Lĩnh Nam";

		// Token: 0x0400047A RID: 1146
		public static string Branch_Address = "Hà Nội";

		// Token: 0x0400047B RID: 1147
		public static string Branch_Phone = "0904 648006";

		// Token: 0x0400047C RID: 1148
		public static string Branch_Email = "trangdm@daosen.com.vn";

		// Token: 0x0400047D RID: 1149
		public static string Branch_Website = "www.daosen.com.vn";

		// Token: 0x0400047E RID: 1150
		public static string UserName = "";

		// Token: 0x0400047F RID: 1151
		public static int gv_intCurrMonth;

		// Token: 0x04000480 RID: 1152
		public static int gv_intCurrYear;

		// Token: 0x04000481 RID: 1153
		public static string DisplayLanguage = "VN";

		// Token: 0x04000482 RID: 1154
		public static string gv_sFormat = "### ### ### ### ###.##";

		// Token: 0x04000483 RID: 1155
		public static string gv_sAnnouce = "Thông báo";

		// Token: 0x04000484 RID: 1156
		public static DataGridView CurrDtGridView;

		// Token: 0x04000485 RID: 1157
		public static ArrayList gv_arrKeySearch = new ArrayList();

		// Token: 0x04000486 RID: 1158
		public static bool gv_bCrptHasCached = false;

		// Token: 0x04000487 RID: 1159
		public static bool IsAdmin = false;

		// Token: 0x04000488 RID: 1160
		public static DateTime SysDate = DateTime.Now;

		// Token: 0x04000489 RID: 1161
		public static int gv_intServiceType_ID = -1;

		// Token: 0x0400048A RID: 1162
		public static string gv_strTenNhanvien = "";

		// Token: 0x0400048B RID: 1163
		public static string gv_strDiadiem = "Hà Nội";

		// Token: 0x0400048C RID: 1164
		public static short idKhoatheoMay = -1;

		// Token: 0x0400048D RID: 1165
		public static short IdKhoaNhanvien = -1;

		// Token: 0x0400048E RID: 1166
		public static short IdPhongNhanvien = -1;

		// Token: 0x0400048F RID: 1167
		public static DataTable dtQuyennhanvien = null;

		// Token: 0x04000490 RID: 1168
		public static short gv_intIDNhanvien = -1;

		// Token: 0x04000491 RID: 1169
		public static int AnnounceTime = 10;

		// Token: 0x04000492 RID: 1170
		public static int CheckByService = 0;

		// Token: 0x04000493 RID: 1171
		public static string DelegateUser = "";

		// Token: 0x04000494 RID: 1172
		public static ArrayList ArrDelegateUser;

		// Token: 0x04000495 RID: 1173
		public static string PaymentList = "";

		// Token: 0x04000496 RID: 1174
		public static string ServiceList = "";

		// Token: 0x04000497 RID: 1175
		public static string FunctionName = "";

		// Token: 0x04000498 RID: 1176
		public static string SubSystemName = "";

		// Token: 0x04000499 RID: 1177
		public static int FunctionID = -1;

		// Token: 0x0400049A RID: 1178
		public static bool FinishProcess = false;

		// Token: 0x0400049B RID: 1179
		public static string CurrCodeGenStatus = "";

		// Token: 0x0400049C RID: 1180
		public static string AssName = "";

		// Token: 0x0400049D RID: 1181
		public static string AppActiveKey = "";

		// Token: 0x0400049E RID: 1182
		public static string StoreKeepers = "";

		// Token: 0x0400049F RID: 1183
		public static string Doctors = "";

		// Token: 0x040004A0 RID: 1184
		public static string Guardian = "";

		// Token: 0x040004A1 RID: 1185
		public static string Clerk = "";

		// Token: 0x040004A2 RID: 1186
		public static string Assistant = "";

		// Token: 0x040004A3 RID: 1187
		public static string Receptionist = "";

		// Token: 0x040004A4 RID: 1188
		public static string DiagnosticDoctor = "";

		// Token: 0x040004A5 RID: 1189
		public static string AssignDoctor = "";

		// Token: 0x040004A6 RID: 1190
		public static string Accountant = "";

		// Token: 0x040004A7 RID: 1191
		public static string Druggist = "";

		// Token: 0x040004A8 RID: 1192
		public static string FlowName = "FLOW1";

		// Token: 0x040004A9 RID: 1193
		public static string StrQheNvpk = "";

		// Token: 0x040004AA RID: 1194
		public static int Display = 0;

		// Token: 0x040004AB RID: 1195
		public static short gv_intPhongNhanvien = -1;

		// Token: 0x040004AC RID: 1196
		public static bool CheckDrugLimit = false;

		// Token: 0x040004AD RID: 1197
		public static string BHXH_WebCode = "BHXHVN";

		// Token: 0x040004AE RID: 1198
		public static string BHXH_WebPath = "http://127.0.0.1:8589/LichSuKCB.svc";

		// Token: 0x040004AF RID: 1199
		public static string Invoice_WebCode = "VIETTEL";

		// Token: 0x040004B0 RID: 1200
		public static string Invoice_WebPath = "http://localhost:8008/InvoiceTranfer.svc";

		// Token: 0x040004B1 RID: 1201
		public static string pharmacy_WebCode = "PHARMACY";

		// Token: 0x040004B2 RID: 1202
		public static string pharmacy_WebPath = "http://localhost:8077/Pharmacy.svc";

		// Token: 0x040004B3 RID: 1203
		public static string FORMTITLE = "HISLINK";

		// Token: 0x040004B4 RID: 1204
		public static bool b_ConnectedLis = false;

		// Token: 0x040004B5 RID: 1205
		public static bool b_LISConnectionState = false;

		// Token: 0x040004B6 RID: 1206
		public static DataTable qh_NhanVienPhongKham = new DataTable();

		// Token: 0x040004B7 RID: 1207
		public static DataTable g_dtConfigService = new DataTable();

		// Token: 0x040004B8 RID: 1208
		public static DataTable gv_dtDmucNoiKCBBD = new DataTable();

		// Token: 0x040004B9 RID: 1209
		public static DataTable gv_dtDmucPhongban = new DataTable();

		// Token: 0x040004BA RID: 1210
		public static DataTable gv_dtDmucBenh = new DataTable();

		// Token: 0x040004BB RID: 1211
		public static DataTable g_dtConfigLablink = new DataTable();

		// Token: 0x040004BC RID: 1212
		public static DataTable g_dtMeasureUnit = new DataTable();

		// Token: 0x040004BD RID: 1213
		public static DataTable gv_dtDmucLoaibenh = new DataTable();

		// Token: 0x040004BE RID: 1214
		public static DataTable gv_dtDmucChung = new DataTable();

		// Token: 0x040004BF RID: 1215
		public static DataTable gv_dtDangbaoche = new DataTable();

		// Token: 0x040004C0 RID: 1216
		public static DataTable gv_dtDanhMucThuoc = new DataTable();

		// Token: 0x040004C1 RID: 1217
		public static DataTable gv_dtLoaiThuoc = new DataTable();

		// Token: 0x040004C2 RID: 1218
		public static DataTable gv_dtDmucDichvuKcb = new DataTable();

		// Token: 0x040004C3 RID: 1219
		public static DataTable gv_DataKetLuan = new DataTable();

		// Token: 0x040004C4 RID: 1220
		public static DataTable gv_DataChanDoan = new DataTable();

		// Token: 0x040004C5 RID: 1221
		public static DataTable gv_DataMauChanDoan = new DataTable();

		// Token: 0x040004C6 RID: 1222
		public static DataTable gv_DiaChi = new DataTable();

		// Token: 0x040004C7 RID: 1223
		public static DataTable gv_dtDmucNhanvien = new DataTable();

		// Token: 0x040004C8 RID: 1224
		public static DataTable gv_dtQuyenNhanvien = new DataTable();

		// Token: 0x040004C9 RID: 1225
		public static DataTable gv_dtQuyenNhanvien_Dmuc = new DataTable();

		// Token: 0x040004CA RID: 1226
		public static int ChophepNhapkhoLe = 0;

		// Token: 0x040004CB RID: 1227
		public static string MaKhoaXn = "XN";

		// Token: 0x040004CC RID: 1228
		public static DataTable gv_dtQheDoituongThuoc = new DataTable();

		// Token: 0x040004CD RID: 1229
		public static DataTable gv_dtQheDoituongDichvu = new DataTable();

		// Token: 0x040004CE RID: 1230
		public static DataTable gv_dtDmucDiachinh = new DataTable();

		// Token: 0x040004CF RID: 1231
		public static DataTable gv_dtDmucBenhVien = new DataTable();

		// Token: 0x040004D0 RID: 1232
		public static DataTable gv_dtDantoc = new DataTable();

		// Token: 0x040004D1 RID: 1233
		public static DataTable gv_dtKhoaPhong = new DataTable();

		// Token: 0x040004D2 RID: 1234
		public static DataTable gv_dtDmucLoaiDichvuCls = new DataTable();

		// Token: 0x040004D3 RID: 1235
		public static DataTable gv_dtDmucDichvuCls = new DataTable();

		// Token: 0x040004D4 RID: 1236
		public static DataTable gv_dtNhomDichVuCLS = new DataTable();

		// Token: 0x040004D5 RID: 1237
		public static DataTable gv_dtDmucDichvuClsChitiet = new DataTable();

		// Token: 0x040004D6 RID: 1238
		public static bool HasAddedCols = false;

		// Token: 0x040004D7 RID: 1239
		public static DataTable gv_dtDmucQheCamCLSChungPhieu = new DataTable();

		// Token: 0x040004D8 RID: 1240
		public static DataTable gv_dtNhomInCLS = new DataTable();

		// Token: 0x040004D9 RID: 1241
		public static string str_ConnectionstringLis = "";

		// Token: 0x040004DA RID: 1242
		public static DataTable g_dsInsurance_Num = new DataTable();

		// Token: 0x040004DB RID: 1243
		public static DataTable g_dtObjectServiceList = new DataTable();

		// Token: 0x040004DC RID: 1244
		public static DataTable g_dtObjectTypeRelationSurgery = new DataTable();

		// Token: 0x040004DD RID: 1245
		public static DataTable g_dtMaterialList = new DataTable();

		// Token: 0x040004DE RID: 1246
		public static int gv_intKT_TT_ChuyenCLS_DV = 0;

		// Token: 0x040004DF RID: 1247
		public static int gv_intKT_TT_ChuyenCLS_BHYT = 0;

		// Token: 0x040004E0 RID: 1248
		public static string gv_strBHYT_MAQUYENLOI_UUTIEN = "";

		// Token: 0x040004E1 RID: 1249
		public static DataTable dtAutocompleteAddress = null;

		// Token: 0x040004E2 RID: 1250
		public static List<string> LstAutocompleteAddressSource = null;

		// Token: 0x040004E3 RID: 1251
		public static int g_Lock_Pres = 0;

		// Token: 0x040004E4 RID: 1252
		public static string gv_strICD_BENH_AN_NGOAI_TRU = "";

		// Token: 0x040004E5 RID: 1253
		public static int gv_intSO_BENH_AN_BATDAU;

		// Token: 0x040004E6 RID: 1254
		public static string gv_strMA_BHYT_KT = "";
	}
}
