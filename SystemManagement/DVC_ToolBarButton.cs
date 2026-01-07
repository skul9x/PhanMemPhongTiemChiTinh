using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000010 RID: 16
	public class DVC_ToolBarButton
	{
		// Token: 0x0600007E RID: 126 RVA: 0x00008824 File Offset: 0x00006C24
		public DVC_ToolBarButton()
		{
			this.mv_DS = new DataSet();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000883C File Offset: 0x00006C3C
		public ToolBarBtn GetToolBarButton(string pv_sRoleName, string pv_sText, string pv_sToolTipText, int pv_iRole, string pv_sDLLName, string pv_sFormName, string pv_sAssemblyName, string pv_sParameterList, ImageList pv_oImgList, string pv_sIconPath, int pv_intIgmIndex, int pv_intStyle, ref ToolBar pv_tbr, bool pv_bDisplayText = false)
		{
			ContextMenu fv_objCtxMenu = this.objGetPopupMenu(pv_iRole);
			bool flag = fv_objCtxMenu == null;
			bool fv_bCtxMenu = !flag;
			ToolBarBtn fv_oToolBarButton = new ToolBarBtn(pv_sText, pv_sToolTipText, pv_intIgmIndex, pv_bDisplayText, Conversions.ToBoolean(Interaction.IIf(pv_intStyle == 0, false, true)), fv_bCtxMenu, fv_objCtxMenu);
			ToolBarBtn toolBarBtn = fv_oToolBarButton;
			toolBarBtn.mv_sRoleName = pv_sRoleName;
			toolBarBtn.mv_sParameterList = pv_sParameterList;
			toolBarBtn.mv_sText = pv_sText;
			toolBarBtn.mv_iID = pv_iRole;
			toolBarBtn.mv_sAssemblyName = pv_sAssemblyName;
			toolBarBtn.mv_sDLLName = pv_sDLLName;
			toolBarBtn.mv_sFormName = pv_sFormName;
			toolBarBtn.mv_intImgIndex = pv_intIgmIndex;
			pv_tbr.Buttons.Add(fv_oToolBarButton);
			return fv_oToolBarButton;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000088F0 File Offset: 0x00006CF0
		private ContextMenu objGetPopupMenu(int pv_intRolePerformed)
		{
			ContextMenu objGetPopupMenu;
			try
			{
				bool flag = this.bRoleHasChildren(pv_intRolePerformed);
				if (flag)
				{
					objGetPopupMenu = this.CtxGetMenu(pv_intRolePerformed);
				}
				else
				{
					objGetPopupMenu = null;
				}
			}
			catch (Exception ex)
			{
			}
			return objGetPopupMenu;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00008940 File Offset: 0x00006D40
		private bool bRoleHasChildren(int pv_intRolePerformed)
		{
			DataSet sv_Ds = new DataSet();
			bool bRoleHasChildren;
			try
			{
				string sv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_ROLES WHERE iParentRole=",
					Conversions.ToString(pv_intRolePerformed),
					" AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				SqlDataAdapter sv_DA = new SqlDataAdapter(sv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_Ds, "Sys_ROLES");
				bool flag = sv_Ds.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bRoleHasChildren = true;
				}
				else
				{
					bRoleHasChildren = false;
				}
			}
			catch (Exception ex)
			{
				bRoleHasChildren = false;
			}
			return bRoleHasChildren;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00008A0C File Offset: 0x00006E0C
		private ContextMenu CtxGetMenu(int pv_intRolePerformed)
		{
			ContextMenu fv_oCtxMenu = new ContextMenu();
			DVC_MenuItemForToolBar fv_oMnu = new DVC_MenuItemForToolBar();
			checked
			{
				ContextMenu CtxGetMenu;
				try
				{
					DataRow[] sv_oDR = this.mv_DS.Tables[0].Select("iParentRole=" + Conversions.ToString(pv_intRolePerformed));
					int num = 0;
					int num2 = sv_oDR.Length - 1;
					int i = num;
					for (;;)
					{
						int num3 = i;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						IconMenuItem sv_oMenuItem = fv_oMnu.GetMenuItem(this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sRoleName"])), Conversions.ToInteger(sv_oDR[i]["iRole"]), this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sDLLName"])), this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sFormName"])), this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sAssemblyName"])), this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sParameterList"])), this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sIconPath"])), this.ShortCutZero(Conversions.ToInteger(sv_oDR[i]["intShortCutKey"])));
						bool flag = !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDR[i]["bEnable"]));
						if (flag)
						{
							bool flag2 = !Conversions.ToBoolean(sv_oDR[i]["bEnable"]);
							if (flag2)
							{
								sv_oMenuItem.Enabled = false;
							}
						}
						this.AddMenuItem(sv_oMenuItem, Conversions.ToInteger(sv_oDR[i]["iRole"]));
						fv_oCtxMenu.MenuItems.Add(sv_oMenuItem);
						i++;
					}
					CtxGetMenu = fv_oCtxMenu;
				}
				catch (Exception ex)
				{
				}
				return CtxGetMenu;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00008BE4 File Offset: 0x00006FE4
		private void AddMenuItem(MenuItem pv_oParentMenuItem, int pv_oRoleID)
		{
			DVC_MenuItemForToolBar fv_oMnu = new DVC_MenuItemForToolBar();
			checked
			{
				try
				{
					DataRow[] sv_oDR = this.mv_DS.Tables[0].Select("iParentRole=" + Conversions.ToString(pv_oRoleID));
					int num = 0;
					int num2 = sv_oDR.Length - 1;
					int i = num;
					for (;;)
					{
						int num3 = i;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						IconMenuItem sv_oMenuItem = fv_oMnu.GetMenuItem(this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sRoleName"])), Conversions.ToInteger(sv_oDR[i]["iRole"]), this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sDLLName"])), this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sFormName"])), this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sAssemblyName"])), this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sParameterList"])), this.IsNull_VN(RuntimeHelpers.GetObjectValue(sv_oDR[i]["sIconPath"])), this.ShortCutZero(Conversions.ToInteger(sv_oDR[i]["intShortCutKey"])));
						bool flag = !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDR[i]["bEnable"]));
						if (flag)
						{
							bool flag2 = !Conversions.ToBoolean(sv_oDR[i]["bEnable"]);
							if (flag2)
							{
								sv_oMenuItem.Enabled = false;
							}
						}
						pv_oParentMenuItem.MenuItems.Add(sv_oMenuItem);
						this.AddMenuItem(sv_oMenuItem, Conversions.ToInteger(sv_oDR[i]["iRole"]));
						i++;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00008DA0 File Offset: 0x000071A0
		private string IsNull_VN(object pv_obj)
		{
			return Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_obj)), " ", pv_obj.ToString()));
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00008DD4 File Offset: 0x000071D4
		private string IsNull_VNEN(object pv_obj, object pv_obj1)
		{
			bool flag = pv_obj1.ToString().Trim().Equals(string.Empty);
			string IsNull_VNEN;
			if (flag)
			{
				IsNull_VNEN = pv_obj.ToString();
			}
			else
			{
				IsNull_VNEN = pv_obj1.ToString();
			}
			return IsNull_VNEN;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00008E14 File Offset: 0x00007214
		private int ShortCutZero(int pv_intValue)
		{
			bool flag = pv_intValue == -1;
			int ShortCutZero;
			if (flag)
			{
				ShortCutZero = 0;
			}
			else
			{
				ShortCutZero = pv_intValue;
			}
			return ShortCutZero;
		}

		// Token: 0x04000017 RID: 23
		public DataSet mv_DS;
	}
}
