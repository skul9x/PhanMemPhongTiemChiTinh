using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using AppLogger;
using clsRegistry;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using VBITJSC;
using VNS.Libs;
using VNS.Properties;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000031 RID: 49
	[StandardModule]
	public sealed class globalModule
	{
		// Token: 0x06000A86 RID: 2694 RVA: 0x0007274C File Offset: 0x00070B4C
		[STAThread]
		public static void Main()
		{
			try
			{
				globalModule.gv_oMainForm.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0007278C File Offset: 0x00070B8C
		public static int getGroupID(TreeNode oNode)
		{
			int getGroupID;
			try
			{
				getGroupID = Conversions.ToInteger(oNode.Tag.ToString().Substring(checked(oNode.Tag.ToString().IndexOf("#") + 1)));
			}
			catch (Exception ex)
			{
				getGroupID = -1;
			}
			return getGroupID;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x000727F8 File Offset: 0x00070BF8
		public static int getMaxID(string pv_sFieldName, string pv_sTableName)
		{
			DataTable fv_dt = new DataTable();
			SqlDataAdapter fv_da = new SqlDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalVariables.SqlConn);
			int getMaxID;
			try
			{
				fv_da.Fill(fv_dt);
				bool flag = fv_dt.Rows.Count > 0;
				if (flag)
				{
					getMaxID = Conversions.ToInteger(Operators.AddObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(fv_dt.Rows[0][0])), 0, RuntimeHelpers.GetObjectValue(fv_dt.Rows[0][0])), 1));
				}
				else
				{
					getMaxID = 1;
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
				getMaxID = -1;
			}
			return getMaxID;
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x000728D8 File Offset: 0x00070CD8
		public static int getExactlyMaxID(string pv_sFieldName, string pv_sTableName)
		{
			DataTable fv_dt = new DataTable();
			SqlDataAdapter fv_da = new SqlDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalVariables.SqlConn);
			int getExactlyMaxID;
			try
			{
				fv_da.Fill(fv_dt);
				bool flag = fv_dt.Rows.Count > 0;
				if (flag)
				{
					getExactlyMaxID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(fv_dt.Rows[0][0])), 0, RuntimeHelpers.GetObjectValue(fv_dt.Rows[0][0])));
				}
				else
				{
					getExactlyMaxID = 1;
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
				getExactlyMaxID = -1;
			}
			return getExactlyMaxID;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x000729B0 File Offset: 0x00070DB0
		public static bool InitializeConnection()
		{
			Encrypt sv_oEncrypt = new Encrypt(globalModule.gv_sSymmetricAlgorithmName);
			bool InitializeConnection;
			try
			{
				bool flag = globalModule.bGetConfigInfor(ref globalModule.gv_sSecretUID, ref globalModule.gv_sSecretPWD);
				if (flag)
				{
					bool flag2 = globalModule.gv_sSecretUID == null | globalModule.gv_sSecretPWD == null;
					if (flag2)
					{
						InitializeConnection = false;
					}
					else
					{
						string sv_sConnectionString = string.Concat(new string[]
						{
							"workstation id=",
							globalModule.gv_sComName,
							";packet size=4096;data source=",
							globalModule.gv_sComName,
							";persist security info=False;initial catalog=",
							globalModule.gv_sDBName,
							";uid=",
							globalModule.gv_sSecretUID,
							";pwd=",
							globalModule.gv_sSecretPWD
						});
						globalModule.mv_sConnString = sv_sConnectionString;
						flag2 = Information.IsNothing(globalVariables.SqlConn);
						if (flag2)
						{
							globalVariables.SqlConnectionString = globalModule.mv_sConnString;
							globalVariables.SqlConn = new SqlConnection(sv_sConnectionString);
							globalVariables.SqlConn.Open();
							globalModule.GetBranchInfor(globalVariables.Branch_ID);
						}
						else
						{
							flag2 = (globalVariables.SqlConn.State == ConnectionState.Closed);
							if (flag2)
							{
								globalVariables.SqlConn.Open();
							}
						}
						InitializeConnection = true;
					}
				}
				else
				{
					InitializeConnection = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Không kết nối được vào CSDL. Liên hệ với quản trị hệ thống ", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				InitializeConnection = false;
			}
			return InitializeConnection;
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00072B30 File Offset: 0x00070F30
		public static bool bGetConfigInfor(ref string pv_sUID, ref string pv_sPWD)
		{
			DataSet fv_DS = new DataSet();
			bool bGetConfigInfor;
			try
			{
				globalVariables.m_strPropertiesFolder = Application.StartupPath + "\\Properties\\";
				PropertyLib._ConfigProperties = PropertyLib.GetConfigProperties();
				globalVariables.ServerName = PropertyLib._ConfigProperties.DataBaseServer;
				globalVariables.sUName = PropertyLib._ConfigProperties.UID;
				globalVariables.sPwd = PropertyLib._ConfigProperties.PWD;
				globalVariables.sDbName = PropertyLib._ConfigProperties.DataBaseName;
				globalVariables.sMenuStyle = "DOCKING";
				globalModule.gv_sComName = PropertyLib._ConfigProperties.DataBaseServer;
				globalModule.gv_sBranchID = PropertyLib._ConfigProperties.MaDvi;
				string fv_sUID = PropertyLib._ConfigProperties.UID;
				string fv_sPWD = PropertyLib._ConfigProperties.PWD;
				globalModule.gv_sDBName = PropertyLib._ConfigProperties.DataBaseName;
				object fv_sSqlConstr = string.Concat(new string[]
				{
					"workstation id=",
					globalModule.gv_sComName,
					";packet size=4096;data source=",
					globalModule.gv_sComName,
					";persist security info=False;initial catalog=",
					globalModule.gv_sDBName,
					";uid=",
					fv_sUID,
					";pwd=",
					fv_sPWD
				});
				SqlConnection fv_oSQLCon = new SqlConnection(Conversions.ToString(fv_sSqlConstr));
				try
				{
					fv_oSQLCon.Open();
					pv_sUID = fv_sUID;
					pv_sPWD = fv_sPWD;
				}
				catch (Exception ex)
				{
					MessageBox.Show(string.Concat(new string[]
					{
						"Không đăng nhập được vào CSDL ",
						globalModule.gv_sDBName,
						" bằng tài khoản công khai(UID=",
						fv_sUID,
						";PWD=",
						fv_sPWD,
						"). Hãy cấu hình lại File Config.XML sau đó đăng nhập lại."
					}), globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return false;
				}
				bGetConfigInfor = true;
			}
			catch (Exception ex2)
			{
			}
			return bGetConfigInfor;
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00072D3C File Offset: 0x0007113C
		private static void GetSecretAccount(SqlConnection pv_Conn, ref string pv_sUID, ref string pv_sPWD)
		{
			DataSet sv_Ds = new DataSet();
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter("SELECT * from Sys_SECURITY", pv_Conn);
				sv_DA.Fill(sv_Ds, "Sys_SECURITY");
				bool flag = sv_Ds.Tables[0].Rows.Count > 0;
				if (flag)
				{
					pv_sUID = Conversions.ToString(sv_Ds.Tables[0].Rows[0]["sUID"]);
					pv_sPWD = Conversions.ToString(sv_Ds.Tables[0].Rows[0]["sPWD"]);
				}
				else
				{
					MessageBox.Show("Không tồn tại tài khoản đăng nhập trong bảng Sys_SECURITY! Đề nghị với DBAdmin tạo tài khoản đăng nhập trong bảng đó.", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Bạn cần gán lại quyền truy cập vào bảng Sys_SECURITY cho tài khoản công khai! Đề nghị với DBAdmin thực hiện công việc này bằng tiện ích CreateUser.exe", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00072E24 File Offset: 0x00071224
		public static string IIF_VN(object pv_oObject)
		{
			bool flag = Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_oObject)) | pv_oObject == null;
			string IIF_VN;
			if (flag)
			{
				IIF_VN = "Chưa gán";
			}
			else
			{
				IIF_VN = pv_oObject.ToString();
			}
			return IIF_VN;
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00072E5C File Offset: 0x0007125C
		public static string ValidData(string pv_sValue)
		{
			bool flag = !pv_sValue.Trim().Equals(string.Empty);
			string ValidData;
			if (flag)
			{
				ValidData = pv_sValue.Trim().Replace("'", "''");
			}
			else
			{
				ValidData = " ";
			}
			return ValidData;
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00072EA8 File Offset: 0x000712A8
		public static void gs_SlideMe(Form pv_oForm, double pv_fStepLevel, System.Windows.Forms.Timer pv_oTmr, bool pv_bIncreteOrDecrete = true, int pv_iTimerInterval = 10)
		{
			try
			{
				pv_oTmr.Interval = pv_iTimerInterval;
				switch (pv_bIncreteOrDecrete)
				{
				case false:
				{
					bool flag = pv_oForm.Opacity > 0.0;
					if (flag)
					{
						pv_oForm.Opacity -= pv_fStepLevel;
					}
					else
					{
						pv_oTmr.Enabled = false;
						pv_oForm.Close();
					}
					break;
				}
				case true:
				{
					bool flag = pv_oForm.Opacity < 1.0;
					if (flag)
					{
						pv_oForm.Opacity += pv_fStepLevel;
					}
					else
					{
						pv_oTmr.Enabled = false;
					}
					break;
				}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00072F6C File Offset: 0x0007136C
		public static void GetRegValueForOptions()
		{
			try
			{
				clsRegistry clsReg = new clsRegistry();
				globalModule.gv_sDefaultIconPathForSubSystem = globalModule.s_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "DefaultIconPathForSubSystem"));
				globalModule.gv_sDefaultImgPathForSubSystem = globalModule.s_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "DefaultImgPathForSubSystem"));
				globalModule.gv_sDefaultIconPathForRole = globalModule.s_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "DefaultIconPathForSubRole"));
				globalModule.gv_intRoleLevel = Conversions.ToInteger(globalModule.Int_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "RoleLevel"), 5));
				globalModule.gv_bEnableDragAndDrop = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "EnableDragAndDrop"), true));
				globalModule.gv_bAnnouceBeforeDropRole = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnouceBeforeDropRole"), false));
				globalModule.gv_bCannotDeletePWDOfUID = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "CannotDeletePWDOfUID"), true));
				globalModule.gv_bCannotDeletePWDOfAllUIDs = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "CannotDeletePWDOfAllUIDs"), true));
				globalModule.gv_bCannotDeleteUID = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "CannotDeleteUID"), true));
				globalModule.gv_bMixedRolesOfUsers = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "MixedRolesOfUsers"), true));
				globalModule.gv_bCanDblClickToGetRolesForUser = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "CanDblClickToGetRolesForUser"), true));
				globalModule.gv_bAnnounceAfterInsertingSuccessfully = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnounceAfterInsertingSuccessfully"), false));
				globalModule.gv_bAnnounceAfterUpdatingSuccessfully = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnounceAfterUpdatingSuccessfully"), false));
				globalModule.gv_bAnnounceAfterDeletingSuccessfully = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnounceAfterDeletingSuccessfully"), false));
				globalModule.gv_bAskingBeforeDeleting = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "AskingBeforeDeleting"), true));
				globalModule.gv_bCloseFormAfterDML = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "CloseFormAfterDML"), false));
				globalModule.gv_LockedFunctionColor = Color.FromArgb(Conversions.ToInteger(globalModule.intGetArgb(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "LockedFunctionColor"))));
				globalModule.gv_bAnnouceAfterActivatingFunction = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnouceAfterActivatingFunction"), false));
				globalModule.gv_bAnnouceAfterLockingFunction = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnouceAfterLockingFunction"), false));
				globalModule.gv_bCannotDeleteFunction = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "CannotDeleteFunction"), true));
				globalModule.gv_LockedParamColor = Color.FromArgb(Conversions.ToInteger(globalModule.intGetArgb(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "LockedParamColor"))));
				globalModule.gv_bAnnouceAfterActivatingParam = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnouceAfterActivatingParam"), false));
				globalModule.gv_bAnnouceAfterLockingParam = Conversions.ToBoolean(globalModule.b_IsNothingOrDBNull(RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnouceAfterLockingParam"), false));
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("GetRegValueForOptions.Exception-->" + ex.Message);
			}
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00073300 File Offset: 0x00071700
		public static object intGetArgb(object pv_obj)
		{
			bool flag = (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(pv_obj)) || Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_obj))) | pv_obj == null;
			object intGetArgb;
			if (flag)
			{
				intGetArgb = Color.Red.ToArgb();
			}
			else
			{
				intGetArgb = Conversions.ToInteger(pv_obj);
			}
			return intGetArgb;
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00073360 File Offset: 0x00071760
		public static string b_IsNothingOrDBNull(object pv_oObject, bool pv_bValue = true)
		{
			bool flag = Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_oObject)) || pv_oObject == null;
			string b_IsNothingOrDBNull;
			if (flag)
			{
				b_IsNothingOrDBNull = Conversions.ToString(pv_bValue);
			}
			else
			{
				b_IsNothingOrDBNull = Conversions.ToString(Conversions.ToBoolean(pv_oObject));
			}
			return b_IsNothingOrDBNull;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x000733A4 File Offset: 0x000717A4
		public static bool IsNothingOrDBNull(object pv_oObject)
		{
			return Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_oObject)) || pv_oObject == null;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x000733CC File Offset: 0x000717CC
		public static string Int_IsNothingOrDBNull(object pv_oObject, int pv_bValue)
		{
			bool flag = Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_oObject)) || pv_oObject == null;
			string Int_IsNothingOrDBNull;
			if (flag)
			{
				Int_IsNothingOrDBNull = Conversions.ToString(pv_bValue);
			}
			else
			{
				Int_IsNothingOrDBNull = Conversions.ToString(Conversions.ToInteger(pv_oObject));
			}
			return Int_IsNothingOrDBNull;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00073410 File Offset: 0x00071810
		public static string s_IsNothingOrDBNull(object pv_oObject)
		{
			bool flag = Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_oObject)) | pv_oObject == null;
			string s_IsNothingOrDBNull;
			if (flag)
			{
				s_IsNothingOrDBNull = "";
			}
			else
			{
				s_IsNothingOrDBNull = pv_oObject.ToString();
			}
			return s_IsNothingOrDBNull;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00073448 File Offset: 0x00071848
		private static void GetBranchInfor(string pv_sBranchID)
		{
			DataSet sv_Ds = new DataSet();
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter("SELECT * from Sys_ManagementUnit WHERE PK_sBranchID=N'" + pv_sBranchID + "'", globalVariables.SqlConn);
				sv_DA.Fill(sv_Ds, "Sys_ManagementUnit");
				bool flag = sv_Ds.Tables[0].Rows.Count > 0;
				if (flag)
				{
					globalVariables.Branch_Name = globalModule.sDBnull(RuntimeHelpers.GetObjectValue(sv_Ds.Tables[0].Rows[0]["sName"]), "");
					globalVariables.Branch_Address = globalModule.sDBnull(RuntimeHelpers.GetObjectValue(sv_Ds.Tables[0].Rows[0]["sAddress"]), "");
					globalVariables.Branch_Phone = globalModule.sDBnull(RuntimeHelpers.GetObjectValue(sv_Ds.Tables[0].Rows[0]["sPhone"]), "");
					globalVariables.Branch_Email = globalModule.sDBnull(RuntimeHelpers.GetObjectValue(sv_Ds.Tables[0].Rows[0]["sEMAIL"]), "");
					globalVariables.Branch_Website = globalModule.sDBnull(RuntimeHelpers.GetObjectValue(sv_Ds.Tables[0].Rows[0]["WebSite"]), "");
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x000735E4 File Offset: 0x000719E4
		public static string sDBnull(object pv_obj, string Reval = "")
		{
			bool flag = Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_obj)) | Information.IsNothing(RuntimeHelpers.GetObjectValue(pv_obj));
			string sDBnull;
			if (flag)
			{
				sDBnull = Reval;
			}
			else
			{
				sDBnull = pv_obj.ToString();
			}
			return sDBnull;
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00073620 File Offset: 0x00071A20
		public static DataSet dsGetAllTbrBtnForOutputConfig(string pv_sBranchID)
		{
			DataSet sv_Ds = new DataSet();
			DataSet dsGetAllTbrBtnForOutputConfig;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter("SELECT * from Sys_ToolBarButton WHERE FP_sBranchID=N'" + pv_sBranchID + "'", globalVariables.SqlConn);
				sv_DA.Fill(sv_Ds, "Sys_ToolBarButton");
				bool flag = sv_Ds.Tables.Count > 0;
				if (flag)
				{
					dsGetAllTbrBtnForOutputConfig = sv_Ds;
				}
				else
				{
					dsGetAllTbrBtnForOutputConfig = null;
				}
			}
			catch (Exception ex)
			{
				dsGetAllTbrBtnForOutputConfig = null;
			}
			return dsGetAllTbrBtnForOutputConfig;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x000736AC File Offset: 0x00071AAC
		public static bool bIsValidPath(string pv_sPath)
		{
			bool flag = pv_sPath.Trim().Equals(string.Empty);
			bool bIsValidPath;
			if (flag)
			{
				bIsValidPath = false;
			}
			else
			{
				flag = File.Exists(pv_sPath);
				bIsValidPath = flag;
			}
			return bIsValidPath;
		}

		// Token: 0x040004A1 RID: 1185
		public static int gv_intSubSysID = 0;

		// Token: 0x040004A2 RID: 1186
		public static int gv_intCurrRoleID = 0;

		// Token: 0x040004A3 RID: 1187
		public static string gv_sSubSysName;

		// Token: 0x040004A4 RID: 1188
		public static int gv_intRolePerformed = 0;

		// Token: 0x040004A5 RID: 1189
		public static bool gv_bIncreateOrDecrete = true;

		// Token: 0x040004A6 RID: 1190
		public static string gv_sAnnouncement = "Thông báo";

		// Token: 0x040004A7 RID: 1191
		public static DataSet gv_dsParam = new DataSet();

		// Token: 0x040004A8 RID: 1192
		public static DataSet gv_dsFunction = new DataSet();

		// Token: 0x040004A9 RID: 1193
		public static DataSet gv_dsTbrBtn = new DataSet();

		// Token: 0x040004AA RID: 1194
		public static DataSet gv_dsRole = new DataSet();

		// Token: 0x040004AB RID: 1195
		public static DataSet gv_dsUser = new DataSet();

		// Token: 0x040004AC RID: 1196
		public static DataSet gv_dsGroupUser = new DataSet();

		// Token: 0x040004AD RID: 1197
		public static DataSet gv_dsGroupMember = new DataSet();

		// Token: 0x040004AE RID: 1198
		public static DataSet gv_dsDelegate = new DataSet();

		// Token: 0x040004AF RID: 1199
		public static DataSet gv_dsGroupRoles = new DataSet();

		// Token: 0x040004B0 RID: 1200
		public static DataSet gv_dsRolesForUsers = new DataSet();

		// Token: 0x040004B1 RID: 1201
		public static bool gv_bCallContextMenuFromTreeView = true;

		// Token: 0x040004B2 RID: 1202
		public static bool gv_bCanUpdateByDblClickOnGrid = false;

		// Token: 0x040004B3 RID: 1203
		public static string gv_sBranchID = "HIS";

		// Token: 0x040004B4 RID: 1204
		public static string gv_sBranchName = "  Trung tâm CNTT-EVN  ";

		// Token: 0x040004B5 RID: 1205
		public static string gv_sAddress = "Hà Nội";

		// Token: 0x040004B6 RID: 1206
		public static string gv_sPhone = "0904 648006";

		// Token: 0x040004B7 RID: 1207
		public static string gv_sEmail = "trangdm@daosen.com.vn";

		// Token: 0x040004B8 RID: 1208
		public static string gv_swebsite = "www.daosen.com.vn";

		// Token: 0x040004B9 RID: 1209
		public static string gv_sComName = Environment.MachineName;

		// Token: 0x040004BA RID: 1210
		public static string gv_sDBName = "Assembly";

		// Token: 0x040004BB RID: 1211
		public static string gv_sUID = "CUONGDV";

		// Token: 0x040004BC RID: 1212
		public static string gv_sPWD = "CUONGDV";

		// Token: 0x040004BD RID: 1213
		public static bool gv_bLoginSuccess = false;

		// Token: 0x040004BE RID: 1214
		public static string gv_sSymmetricAlgorithmName = "Rijndael";

		// Token: 0x040004BF RID: 1215
		public static bool gv_ConnectSuccess = false;

		// Token: 0x040004C0 RID: 1216
		public static string gv_sSecretUID;

		// Token: 0x040004C1 RID: 1217
		public static string gv_sSecretPWD;

		// Token: 0x040004C2 RID: 1218
		public static ArrayList gv_arrKeyhasSearched = new ArrayList();

		// Token: 0x040004C3 RID: 1219
		public static ArrayList gv_arrDLLhasSearched = new ArrayList();

		// Token: 0x040004C4 RID: 1220
		public static ArrayList gv_arrFunctionhasSearched = new ArrayList();

		// Token: 0x040004C5 RID: 1221
		public static int gv_intCurrMonth;

		// Token: 0x040004C6 RID: 1222
		public static int gv_intCurrYear;

		// Token: 0x040004C7 RID: 1223
		public static TreeNode gv_oNode;

		// Token: 0x040004C8 RID: 1224
		public static bool gv_bChangeToolBar = true;

		// Token: 0x040004C9 RID: 1225
		private static Mutex gv_mtx;

		// Token: 0x040004CA RID: 1226
		public static frmManSysApp_new gv_oMainForm = new frmManSysApp_new();

		// Token: 0x040004CB RID: 1227
		public static SqlTransaction gv_objTrans;

		// Token: 0x040004CC RID: 1228
		public static ToolTip gv_oTTT = new ToolTip();

		// Token: 0x040004CD RID: 1229
		public static string gv_sDefaultIconPathForSubSystem;

		// Token: 0x040004CE RID: 1230
		public static string gv_sDefaultImgPathForSubSystem;

		// Token: 0x040004CF RID: 1231
		public static string gv_sDefaultIconPathForRole;

		// Token: 0x040004D0 RID: 1232
		public static int gv_intRoleLevel;

		// Token: 0x040004D1 RID: 1233
		public static bool gv_bEnableDragAndDrop;

		// Token: 0x040004D2 RID: 1234
		public static bool gv_bAnnouceBeforeDropRole;

		// Token: 0x040004D3 RID: 1235
		public static bool gv_bCannotDeletePWDOfUID;

		// Token: 0x040004D4 RID: 1236
		public static bool gv_bCannotDeletePWDOfAllUIDs;

		// Token: 0x040004D5 RID: 1237
		public static bool gv_bCannotDeleteUID;

		// Token: 0x040004D6 RID: 1238
		public static bool gv_bMixedRolesOfUsers;

		// Token: 0x040004D7 RID: 1239
		public static bool gv_bCanDblClickToGetRolesForUser;

		// Token: 0x040004D8 RID: 1240
		public static bool gv_bAnnounceAfterInsertingSuccessfully;

		// Token: 0x040004D9 RID: 1241
		public static bool gv_bAnnounceAfterUpdatingSuccessfully;

		// Token: 0x040004DA RID: 1242
		public static bool gv_bAnnounceAfterDeletingSuccessfully;

		// Token: 0x040004DB RID: 1243
		public static bool gv_bAskingBeforeDeleting;

		// Token: 0x040004DC RID: 1244
		public static bool gv_bCloseFormAfterDML;

		// Token: 0x040004DD RID: 1245
		public static Color gv_LockedFunctionColor;

		// Token: 0x040004DE RID: 1246
		public static bool gv_bAnnouceAfterActivatingFunction;

		// Token: 0x040004DF RID: 1247
		public static bool gv_bAnnouceAfterLockingFunction;

		// Token: 0x040004E0 RID: 1248
		public static bool gv_bCannotDeleteFunction;

		// Token: 0x040004E1 RID: 1249
		public static Color gv_LockedParamColor;

		// Token: 0x040004E2 RID: 1250
		public static bool gv_bAnnouceAfterActivatingParam;

		// Token: 0x040004E3 RID: 1251
		public static bool gv_bAnnouceAfterLockingParam;

		// Token: 0x040004E4 RID: 1252
		public static DataSet gv_DSRoleForOutIn = new DataSet();

		// Token: 0x040004E5 RID: 1253
		public static string gv_sXMLFilePath = string.Empty;

		// Token: 0x040004E6 RID: 1254
		public static string mv_sConnString;

		// Token: 0x040004E7 RID: 1255
		public static bool gv_bRoleHasChanged = false;

		// Token: 0x02000032 RID: 50
		public enum NodeStatus
		{
			// Token: 0x040004E9 RID: 1257
			SubSystemNode = -1,
			// Token: 0x040004EA RID: 1258
			MenuLevel1Node,
			// Token: 0x040004EB RID: 1259
			OtherNode
		}

		// Token: 0x02000033 RID: 51
		public enum ImageIndex
		{
			// Token: 0x040004ED RID: 1261
			RootNode,
			// Token: 0x040004EE RID: 1262
			RootUser,
			// Token: 0x040004EF RID: 1263
			NodeUser,
			// Token: 0x040004F0 RID: 1264
			RootFuntion,
			// Token: 0x040004F1 RID: 1265
			NodeFuntion,
			// Token: 0x040004F2 RID: 1266
			RootRole,
			// Token: 0x040004F3 RID: 1267
			NodeRole,
			// Token: 0x040004F4 RID: 1268
			LeafRole,
			// Token: 0x040004F5 RID: 1269
			RootParam,
			// Token: 0x040004F6 RID: 1270
			NodeParam,
			// Token: 0x040004F7 RID: 1271
			Lock = 13,
			// Token: 0x040004F8 RID: 1272
			LockFunction = 17
		}

		// Token: 0x02000034 RID: 52
		public enum Status
		{
			// Token: 0x040004FA RID: 1274
			Insert = 1,
			// Token: 0x040004FB RID: 1275
			Update = 0,
			// Token: 0x040004FC RID: 1276
			Delete = -1,
			// Token: 0x040004FD RID: 1277
			InsertSubSystemNode = 2,
			// Token: 0x040004FE RID: 1278
			InsertMenuLevel1Node
		}
	}
}
