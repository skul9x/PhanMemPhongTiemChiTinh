using System;
using System.Collections;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using AppType;

namespace CmLibs
{
	// Token: 0x02000036 RID: 54
	public class globalVariables
	{
		// Token: 0x040000F8 RID: 248
		public static string m_strPropertiesFolder = "";

		// Token: 0x040000F9 RID: 249
		public static AppEnum.DataBaseType g_enDBType = AppEnum.DataBaseType.SQLSERVER;

		// Token: 0x040000FA RID: 250
		public static bool gv_ConnectSuccess = false;

		// Token: 0x040000FB RID: 251
		public static string gv_gOLEDBPath = "";

		// Token: 0x040000FC RID: 252
		public static string ACCOUNTCLINIC = "01065";

		// Token: 0x040000FD RID: 253
		public static string SERVEY_CODE = "01";

		// Token: 0x040000FE RID: 254
		public static string BHYT = "BHYT";

		// Token: 0x040000FF RID: 255
		public static bool KSK = false;

		// Token: 0x04000100 RID: 256
		public static int CURRENT_YEAR = DateTime.Now.Year;

		// Token: 0x04000101 RID: 257
		public static SqlConnection SqlConn;

		// Token: 0x04000102 RID: 258
		public static OleDbConnection OleDbConnection;

		// Token: 0x04000103 RID: 259
		public static string SqlConnectionString;

		// Token: 0x04000104 RID: 260
		public static string ProviderName = "ORM";

		// Token: 0x04000105 RID: 261
		public static string ClinicCode = "065";

		// Token: 0x04000106 RID: 262
		public static string Branch_ID = "HIS";

		// Token: 0x04000107 RID: 263
		public static string InsCityCode = "01";

		// Token: 0x04000108 RID: 264
		public static string Branch_Name = "HIS";

		// Token: 0x04000109 RID: 265
		public static string ParentBranch_Name = "Lĩnh Nam";

		// Token: 0x0400010A RID: 266
		public static bool IsAdminLogin = false;

		// Token: 0x0400010B RID: 267
		public static string Branch_Address = "Hà Nội";

		// Token: 0x0400010C RID: 268
		public static string Branch_Phone = "0904 648006";

		// Token: 0x0400010D RID: 269
		public static string Branch_Email = "trangdm@daosen.com.vn";

		// Token: 0x0400010E RID: 270
		public static string Branch_Website = "www.daosen.com.vn";

		// Token: 0x0400010F RID: 271
		public static string UserName = "";

		// Token: 0x04000110 RID: 272
		public static int gv_intCurrMonth;

		// Token: 0x04000111 RID: 273
		public static int gv_intCurrYear;

		// Token: 0x04000112 RID: 274
		public static string DisplayLanguage = "VN";

		// Token: 0x04000113 RID: 275
		public static string gv_sFormat = "### ### ### ### ###.##";

		// Token: 0x04000114 RID: 276
		public static string gv_sAnnouce = "Thông báo";

		// Token: 0x04000115 RID: 277
		public static DataGridView CurrDtGridView;

		// Token: 0x04000116 RID: 278
		public static ArrayList gv_arrKeySearch = new ArrayList();

		// Token: 0x04000117 RID: 279
		public static bool gv_bCrptHasCached = false;

		// Token: 0x04000118 RID: 280
		public static bool IsAdmin = false;

		// Token: 0x04000119 RID: 281
		public static DateTime SysDate = DateTime.Now;

		// Token: 0x0400011A RID: 282
		public static int gv_intServiceType_ID = -1;

		// Token: 0x0400011B RID: 283
		public static string gv_sStaffName = "";

		// Token: 0x0400011C RID: 284
		public static short DepartmentID = -1;

		// Token: 0x0400011D RID: 285
		public static short gv_StaffID = -1;

		// Token: 0x0400011E RID: 286
		public static int AnnounceTime = 10;

		// Token: 0x0400011F RID: 287
		public static int CheckByService = 0;

		// Token: 0x04000120 RID: 288
		public static string DelegateUser = "";

		// Token: 0x04000121 RID: 289
		public static ArrayList ArrDelegateUser;

		// Token: 0x04000122 RID: 290
		public static string PaymentList = "";

		// Token: 0x04000123 RID: 291
		public static string ServiceList = "";

		// Token: 0x04000124 RID: 292
		public static string FunctionName = "";

		// Token: 0x04000125 RID: 293
		public static string SubSystemName = "";

		// Token: 0x04000126 RID: 294
		public static int FunctionID = -1;

		// Token: 0x04000127 RID: 295
		public static bool FinishProcess = false;

		// Token: 0x04000128 RID: 296
		public static string CurrCodeGenStatus = "";

		// Token: 0x04000129 RID: 297
		public static string AssName = "";

		// Token: 0x0400012A RID: 298
		public static string AppActiveKey = "";

		// Token: 0x0400012B RID: 299
		public static string StoreKeepers = "";

		// Token: 0x0400012C RID: 300
		public static string Doctors = "";

		// Token: 0x0400012D RID: 301
		public static string Guardian = "";

		// Token: 0x0400012E RID: 302
		public static string Clerk = "";

		// Token: 0x0400012F RID: 303
		public static string Assistant = "";

		// Token: 0x04000130 RID: 304
		public static string Receptionist = "";

		// Token: 0x04000131 RID: 305
		public static string DiagnosticDoctor = "";

		// Token: 0x04000132 RID: 306
		public static string AssignDoctor = "";

		// Token: 0x04000133 RID: 307
		public static string Accountant = "";

		// Token: 0x04000134 RID: 308
		public static string Druggist = "";

		// Token: 0x04000135 RID: 309
		public static string FlowName = "FLOW1";

		// Token: 0x04000136 RID: 310
		public static int Display = 0;

		// Token: 0x04000137 RID: 311
		public static bool IsValidLicense = false;

		// Token: 0x04000138 RID: 312
		public static string FORMTITLE = "VietBaIT.JSC";

		// Token: 0x04000139 RID: 313
		public static bool b_ConnectedLis = false;

		// Token: 0x0400013A RID: 314
		public static bool b_LISConnectionState = false;

		// Token: 0x0400013B RID: 315
		public static DateTime v_dtGetDateTime = DateTime.Now;

		// Token: 0x0400013C RID: 316
		public static DataTable g_dtConfigService = new DataTable();

		// Token: 0x0400013D RID: 317
		public static DataTable g_dtClinic = new DataTable();

		// Token: 0x0400013E RID: 318
		public static DataTable g_dtDepartment = new DataTable();

		// Token: 0x0400013F RID: 319
		public static DataTable g_dtGroupService = new DataTable();

		// Token: 0x04000140 RID: 320
		public static DataTable g_dtDiseaseList = new DataTable();

		// Token: 0x04000141 RID: 321
		public static DataTable g_dtConfigLablink = new DataTable();

		// Token: 0x04000142 RID: 322
		public static DataTable g_dtPreUse = new DataTable();

		// Token: 0x04000143 RID: 323
		public static DataTable g_dtMeasureUnit = new DataTable();

		// Token: 0x04000144 RID: 324
		public static DataTable g_dtDisease_Type = new DataTable();

		// Token: 0x04000145 RID: 325
		public static DataTable g_dtServiceObjectRelation = new DataTable();

		// Token: 0x04000146 RID: 326
		public static DataTable g_dtStaffs = new DataTable();

		// Token: 0x04000147 RID: 327
		public static DataTable g_dtRanks = new DataTable();

		// Token: 0x04000148 RID: 328
		public static DataTable g_dtDrugObjectRelation = new DataTable();

		// Token: 0x04000149 RID: 329
		public static DataTable g_dsSurvey = new DataTable();

		// Token: 0x0400014A RID: 330
		public static DataTable g_dtServiceTypeList = new DataTable();

		// Token: 0x0400014B RID: 331
		public static DataTable g_dtServiceList = new DataTable();

		// Token: 0x0400014C RID: 332
		public static DataTable g_dtServiceDetailList = new DataTable();

		// Token: 0x0400014D RID: 333
		public static bool HasAddedCols = false;

		// Token: 0x0400014E RID: 334
		public static decimal v_BasicSalary = 650000m;

		// Token: 0x0400014F RID: 335
		public static string str_ConnectionstringLis = "";

		// Token: 0x04000150 RID: 336
		public static DataTable g_dsInsurance_Num = new DataTable();

		// Token: 0x04000151 RID: 337
		public static DataTable g_dtObjectServiceList = new DataTable();

		// Token: 0x04000152 RID: 338
		public static DataTable g_dtObjectTypeRelationSurgery = new DataTable();

		// Token: 0x04000153 RID: 339
		public static DataTable g_dtMaterialList = new DataTable();

		// Token: 0x04000154 RID: 340
		public static Color SystemColor = Color.FromArgb(255, 224, 192);

		// Token: 0x04000155 RID: 341
		public static int g_Lock_Pres = 0;
	}
}
