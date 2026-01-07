using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SubSonic;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000053 RID: 83
	public class GlobalVariables
	{
		// Token: 0x04000162 RID: 354
		public static SqlConnection SqlConn;

		// Token: 0x04000163 RID: 355
		public static string SqlConnectionString;

		// Token: 0x04000164 RID: 356
		public static string ProviderName = "ORM";

		// Token: 0x04000165 RID: 357
		public static SqlDataProvider SqlProvider;

		// Token: 0x04000166 RID: 358
		public static string ClinicCode = "065";

		// Token: 0x04000167 RID: 359
		public static string BranchId = "HIS";

		// Token: 0x04000168 RID: 360
		public static string BranchName = "HIS";

		// Token: 0x04000169 RID: 361
		public static string ParentBranchName = "Hà Nội Phố";

		// Token: 0x0400016A RID: 362
		public static string BranchAddress = "Hà Nội";

		// Token: 0x0400016B RID: 363
		public static string BranchPhone = "0904 648006";

		// Token: 0x0400016C RID: 364
		public static string BranchEmail = "anhpham132@gmail.com";

		// Token: 0x0400016D RID: 365
		public static string BranchWebsite = "www.24h.com.vn";

		// Token: 0x0400016E RID: 366
		public static string UserName = "";

		// Token: 0x0400016F RID: 367
		public static int GvIntCurrMonth;

		// Token: 0x04000170 RID: 368
		public static int GvIntCurrYear;

		// Token: 0x04000171 RID: 369
		public static string DisplayLanguage = "VN";

		// Token: 0x04000172 RID: 370
		public static string GvSFormat = "### ### ### ### ###.##";

		// Token: 0x04000173 RID: 371
		public static string GvSAnnouce = "Thông báo";

		// Token: 0x04000174 RID: 372
		public static DataGridView CurrDtGridView;

		// Token: 0x04000175 RID: 373
		public static ArrayList GvArrKeySearch = new ArrayList();

		// Token: 0x04000176 RID: 374
		public static bool GvBCrptHasCached = false;

		// Token: 0x04000177 RID: 375
		public static bool IsAdmin = false;

		// Token: 0x04000178 RID: 376
		public static DateTime SysDate = DateTime.Now;

		// Token: 0x04000179 RID: 377
		public static int GvIntServiceTypeId = -1;

		// Token: 0x0400017A RID: 378
		public static string GvSStaffName = "";

		// Token: 0x0400017B RID: 379
		public static short DepartmentId = -1;

		// Token: 0x0400017C RID: 380
		public static short GvStaffId = -1;

		// Token: 0x0400017D RID: 381
		public static int AnnounceTime = 10;

		// Token: 0x0400017E RID: 382
		public static int CheckByService = 0;

		// Token: 0x0400017F RID: 383
		public static string DelegateUser = "";

		// Token: 0x04000180 RID: 384
		public static ArrayList ArrDelegateUser;

		// Token: 0x04000181 RID: 385
		public static string PaymentList = "";

		// Token: 0x04000182 RID: 386
		public static string ServiceList = "";

		// Token: 0x04000183 RID: 387
		public static string FunctionName = "";

		// Token: 0x04000184 RID: 388
		public static string SubSystemName = "";

		// Token: 0x04000185 RID: 389
		public static int FunctionId = -1;

		// Token: 0x04000186 RID: 390
		public static bool FinishProcess = false;

		// Token: 0x04000187 RID: 391
		public static string CurrCodeGenStatus = "";

		// Token: 0x04000188 RID: 392
		public static string AssName = "";

		// Token: 0x04000189 RID: 393
		public static string AppActiveKey = "";

		// Token: 0x0400018A RID: 394
		public static string StoreKeepers = "";

		// Token: 0x0400018B RID: 395
		public static string Doctors = "";

		// Token: 0x0400018C RID: 396
		public static string Guardian = "";

		// Token: 0x0400018D RID: 397
		public static string Clerk = "";

		// Token: 0x0400018E RID: 398
		public static string Assistant = "";

		// Token: 0x0400018F RID: 399
		public static string Receptionist = "";

		// Token: 0x04000190 RID: 400
		public static string DiagnosticDoctor = "";

		// Token: 0x04000191 RID: 401
		public static string AssignDoctor = "";

		// Token: 0x04000192 RID: 402
		public static string Accountant = "";

		// Token: 0x04000193 RID: 403
		public static string Druggist = "";

		// Token: 0x04000194 RID: 404
		public static string FlowName = "FLOW1";

		// Token: 0x04000195 RID: 405
		public static int Display = 0;

		// Token: 0x04000196 RID: 406
		public static byte[] ImageLogo;

		// Token: 0x04000197 RID: 407
		public static string ServerName = ".";

		// Token: 0x04000198 RID: 408
		public static bool GvReportFtp = false;

		// Token: 0x04000199 RID: 409
		public static string GvSSymmetricAlgorithmName = "Rijndael";

		// Token: 0x0400019A RID: 410
		public static bool LoginSuceess = false;

		// Token: 0x0400019B RID: 411
		public static int NumberofBrlink = 0;

		// Token: 0x0400019C RID: 412
		public static byte[] SysLogo = null;

		// Token: 0x0400019D RID: 413
		public static string SMenuStyle = "";

		// Token: 0x0400019E RID: 414
		public static string SuName = "sa";

		// Token: 0x0400019F RID: 415
		public static string SPwd = "sa";

		// Token: 0x040001A0 RID: 416
		public static string SDbName = "RISLINK_DB";

		// Token: 0x040001A1 RID: 417
		public static string MaKhoaThien = "KYC";

		// Token: 0x040001A2 RID: 418
		public static string TenKhoathuchien = "KYC";

		// Token: 0x040001A3 RID: 419
		public static string SOMAYLE = "";

		// Token: 0x040001A4 RID: 420
		public static int MinStt = 1;

		// Token: 0x040001A5 RID: 421
		public static int MaxStt = 200;

		// Token: 0x040001A6 RID: 422
		public static string MaPhongThien = "108";

		// Token: 0x040001A7 RID: 423
		public static string MaNhomBly = "MA_NHOM_BLY";

		// Token: 0x040001A8 RID: 424
		public static bool IsValidLicense = false;

		// Token: 0x040001A9 RID: 425
		public static string GetStrIpAddress = "";

		// Token: 0x040001AA RID: 426
		public static string GetStrComputerName = "";

		// Token: 0x040001AB RID: 427
		public static string GetStrMacAddress = "";

		// Token: 0x040001AC RID: 428
		public static DataTable GetDtSysparams = new DataTable();

		// Token: 0x040001AD RID: 429
		public static string MStrPropertiesFolder = "";

		// Token: 0x040001AE RID: 430
		public static DataTable GvDtSysTieude = new DataTable();

		// Token: 0x040001AF RID: 431
		public static short IdKhoatheoMay = -1;

		// Token: 0x040001B0 RID: 432
		public static DataTable GvDtDmucChung = new DataTable();

		// Token: 0x040001B1 RID: 433
		public static DataTable GvDtQuyenNhanVien = new DataTable();

		// Token: 0x040001B2 RID: 434
		public static DataTable GvDtNhanVien = new DataTable();

		// Token: 0x040001B3 RID: 435
		public static DataTable gv_dtSysTieude = new DataTable();

		// Token: 0x040001B4 RID: 436
		public static DataTable gv_DoiTuongList = new DataTable();

		// Token: 0x040001B5 RID: 437
		public static DataTable gv_testType_List = new DataTable();

		// Token: 0x040001B6 RID: 438
		public static DataTable gv_DtStandardTest = new DataTable();

		// Token: 0x040001B7 RID: 439
		public static string gv_strTenNhanvien = "";

		// Token: 0x040001B8 RID: 440
		public static string gv_strDiadiem = "";

		// Token: 0x040001B9 RID: 441
		public static string sFolderName = Application.StartupPath + "/File_Config/";

		// Token: 0x040001BA RID: 442
		public static int CHARACTERCASING = 0;

		// Token: 0x040001BB RID: 443
		public static string Formtitle = "VMS.LIS.JSC";

		// Token: 0x040001BC RID: 444
		public static bool BConnectedLis = false;

		// Token: 0x040001BD RID: 445
		public static bool BLisConnectionState = false;

		// Token: 0x040001BE RID: 446
		public static DateTime VDtGetDateTime = DateTime.Now;

		// Token: 0x040001BF RID: 447
		public static DataTable GDtConfigService = new DataTable();

		// Token: 0x040001C0 RID: 448
		public static DataTable GDtClinic = new DataTable();

		// Token: 0x040001C1 RID: 449
		public static DataTable GDtDepartment = new DataTable();

		// Token: 0x040001C2 RID: 450
		public static DataTable GDtGroupService = new DataTable();

		// Token: 0x040001C3 RID: 451
		public static DataTable GDtDiseaseList = new DataTable();

		// Token: 0x040001C4 RID: 452
		public static DataTable GDtConfigLablink = new DataTable();

		// Token: 0x040001C5 RID: 453
		public static DataTable GDtPreUse = new DataTable();

		// Token: 0x040001C6 RID: 454
		public static DataTable GDtMeasureUnit = new DataTable();

		// Token: 0x040001C7 RID: 455
		public static DataTable GDtDiseaseType = new DataTable();

		// Token: 0x040001C8 RID: 456
		public static DataTable GDtServiceObjectRelation = new DataTable();

		// Token: 0x040001C9 RID: 457
		public static DataTable GDtStaffs = new DataTable();

		// Token: 0x040001CA RID: 458
		public static DataTable GDtRanks = new DataTable();

		// Token: 0x040001CB RID: 459
		public static DataTable GDtDrugObjectRelation = new DataTable();

		// Token: 0x040001CC RID: 460
		public static DataTable GDsSurvey = new DataTable();

		// Token: 0x040001CD RID: 461
		public static DataTable GDtServiceTypeList = new DataTable();

		// Token: 0x040001CE RID: 462
		public static DataTable GDtServiceList = new DataTable();

		// Token: 0x040001CF RID: 463
		public static DataTable GDtServiceDetailList = new DataTable();

		// Token: 0x040001D0 RID: 464
		public static bool HasAddedCols = false;

		// Token: 0x040001D1 RID: 465
		public static decimal VBasicSalary = 650000m;

		// Token: 0x040001D2 RID: 466
		public static string StrConnectionstringLis = "";

		// Token: 0x040001D3 RID: 467
		public static DataTable GDsInsuranceNum = new DataTable();

		// Token: 0x040001D4 RID: 468
		public static DataTable GDtObjectServiceList = new DataTable();

		// Token: 0x040001D5 RID: 469
		public static DataTable GDtObjectTypeRelationSurgery = new DataTable();

		// Token: 0x040001D6 RID: 470
		public static DataTable GDtMaterialList = new DataTable();

		// Token: 0x040001D7 RID: 471
		public static Color SystemColor = Color.FromArgb(255, 224, 192);
	}
}
