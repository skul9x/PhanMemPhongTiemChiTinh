using System;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using AppLogger;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000009 RID: 9
	public class clsBuildTreeView
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00002B58 File Offset: 0x00000F58
		public clsBuildTreeView()
		{
			try
			{
				clsUser sv_oclsUser = new clsUser();
				clsFunction cls_Menu = new clsFunction();
				clsRole cls_Role = new clsRole();
				cls_Parameter cls_Param = new cls_Parameter();
				clsTbrButton cls_TbrBtn = new clsTbrButton();
				globalModule.gv_dsTbrBtn = cls_TbrBtn.dsGetButton(true);
				globalModule.gv_dsFunction = cls_Menu.dsGetAllFunction();
				globalModule.gv_dsRole = cls_Menu.dsGetAllRole();
				globalModule.gv_DSRoleForOutIn = cls_Menu.dsGetAllRoleForOutIn();
				globalModule.gv_dsUser = sv_oclsUser.dsGetAllUser();
				globalModule.gv_dsGroupUser = sv_oclsUser.dsGetAllGroupUser();
				globalModule.gv_dsGroupMember = sv_oclsUser.dsGetAllGroupMember();
				globalModule.gv_dsDelegate = sv_oclsUser.dsGetDelegate();
				globalModule.gv_dsParam = cls_Param.dsGetAllParams();
				globalModule.gv_dsRolesForUsers = cls_Role.dsGetAllRoleOfUser();
				globalModule.gv_dsGroupRoles = cls_Role.dsGetAllRoleOfGroup();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002C3C File Offset: 0x0000103C
		public void BuildTreeView(TreeView pv_otvw, ImageList pv_oImgList)
		{
			TreeNode sv_oRootNode = new TreeNode("QTHT");
			try
			{
				pv_otvw.ImageList = pv_oImgList;
				this.CreateRootNode(pv_otvw, "Quản trị hệ thống", globalModule.ImageIndex.RootNode, globalModule.ImageIndex.RootNode);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002C9C File Offset: 0x0000109C
		private void CreateRootNode(TreeView pv_otvw, string pv_sRoleName, globalModule.ImageIndex pv_oImgIndex, globalModule.ImageIndex pv_oSelectedImageIndex)
		{
			TreeNode sv_oRootNode = new TreeNode();
			TreeNode treeNode = sv_oRootNode;
			treeNode.Text = pv_sRoleName;
			treeNode.Tag = "QTHT";
			treeNode.SelectedImageIndex = (int)pv_oSelectedImageIndex;
			treeNode.ImageIndex = (int)pv_oImgIndex;
			treeNode.ForeColor = Color.DarkRed;
			treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
			pv_otvw.Nodes.Add(sv_oRootNode);
			pv_otvw.SelectedNode = sv_oRootNode;
			NLogAction.Log.Trace("CreateDefaultNode...");
			this.CreateDefaultNode(pv_otvw, pv_otvw.SelectedNode);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002D34 File Offset: 0x00001134
		private void CreateDefaultNode(TreeView pv_otvw, TreeNode pv_oNode)
		{
			try
			{
				TreeNode sv_oGroupUserNode = new TreeNode("Groups");
				TreeNode sv_oUserNode = new TreeNode("Users");
				TreeNode sv_oFunctionNode = new TreeNode("Functions");
				TreeNode sv_oRoleNode = new TreeNode("Roles");
				TreeNode sv_oParamNode = new TreeNode("Parameters");
				TreeNode treeNode = sv_oGroupUserNode;
				treeNode.Text = "Nhóm người dùng";
				treeNode.Tag = "ROOTGROUP";
				treeNode.SelectedImageIndex = 1;
				treeNode.ImageIndex = 1;
				treeNode.ForeColor = Color.DarkBlue;
				treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
				TreeNode treeNode2 = sv_oUserNode;
				treeNode2.Text = "Người dùng";
				treeNode2.Tag = "ROOTUSER";
				treeNode2.SelectedImageIndex = 1;
				treeNode2.ImageIndex = 1;
				treeNode2.ForeColor = Color.DarkBlue;
				treeNode2.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
				TreeNode treeNode3 = sv_oFunctionNode;
				treeNode3.Text = "Chức năng";
				treeNode3.Tag = "ROOTFUNCTION";
				treeNode3.SelectedImageIndex = 3;
				treeNode3.ImageIndex = 3;
				treeNode3.ForeColor = Color.DarkBlue;
				treeNode3.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
				TreeNode treeNode4 = sv_oRoleNode;
				treeNode4.Text = "Menu";
				treeNode4.Tag = "ROOTROLE#-2";
				treeNode4.SelectedImageIndex = 5;
				treeNode4.ImageIndex = 5;
				treeNode4.ForeColor = Color.DarkBlue;
				treeNode4.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
				TreeNode treeNode5 = sv_oParamNode;
				treeNode5.Text = "Tham số hệ thống";
				treeNode5.Tag = "ROOTPARAM";
				treeNode5.SelectedImageIndex = 8;
				treeNode5.ImageIndex = 8;
				treeNode5.ForeColor = Color.DarkBlue;
				treeNode5.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
				pv_oNode.Nodes.Add(sv_oGroupUserNode);
				pv_oNode.Nodes.Add(sv_oUserNode);
				pv_oNode.Nodes.Add(sv_oFunctionNode);
				pv_oNode.Nodes.Add(sv_oRoleNode);
				pv_oNode.Nodes.Add(sv_oParamNode);
				this.CreateGroupUserNode(pv_otvw, sv_oGroupUserNode, globalModule.ImageIndex.NodeUser, globalModule.ImageIndex.NodeUser);
				this.CreateUserNode(pv_otvw, sv_oUserNode, globalModule.ImageIndex.NodeUser, globalModule.ImageIndex.NodeUser);
				this.CreateFunctionNode(pv_otvw, sv_oFunctionNode, globalModule.ImageIndex.NodeFuntion, globalModule.ImageIndex.NodeFuntion);
				this.CreateRoleNode(pv_otvw, sv_oRoleNode, globalModule.ImageIndex.LeafRole, globalModule.ImageIndex.LeafRole);
				this.CreateParameterNode(pv_otvw, sv_oParamNode, globalModule.ImageIndex.NodeParam, globalModule.ImageIndex.NodeParam);
				sv_oGroupUserNode.Collapse();
				sv_oFunctionNode.Collapse();
				sv_oRoleNode.Collapse();
				sv_oUserNode.Collapse();
				sv_oParamNode.Collapse();
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("CreateDefaultNode.Exception..." + ex.Message);
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000302C File Offset: 0x0000142C
		private void CreateParameterNode(TreeView pv_otvw, TreeNode pv_oNode, globalModule.ImageIndex pv_oImgIndex, globalModule.ImageIndex pv_oSelectedImageIndex)
		{
			checked
			{
				try
				{
					bool flag = globalModule.gv_dsParam.Tables[0].Rows.Count > 0;
					if (flag)
					{
						int num = 0;
						int num2 = globalModule.gv_dsParam.Tables[0].Rows.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							TreeNode sv_oNode = new TreeNode();
							TreeNode treeNode = sv_oNode;
							treeNode.Text = globalModule.gv_dsParam.Tables[0].Rows[i]["sName"].ToString();
							treeNode.Tag = "NODEPARAM";
							flag = (Conversions.ToInteger(globalModule.gv_dsParam.Tables[0].Rows[i]["iStatus"]) == 0);
							if (flag)
							{
								treeNode.ForeColor = globalModule.gv_LockedParamColor;
							}
							else
							{
								treeNode.ForeColor = Color.Navy;
							}
							treeNode.SelectedImageIndex = (int)pv_oSelectedImageIndex;
							treeNode.ImageIndex = (int)pv_oImgIndex;
							treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
							pv_oNode.Nodes.Add(sv_oNode);
							i++;
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("CreateParameterNode-->" + ex.Message);
				}
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000031B4 File Offset: 0x000015B4
		private void CreateGroupUserNode(TreeView pv_otvw, TreeNode pv_oNode, globalModule.ImageIndex pv_oImgIndex, globalModule.ImageIndex pv_oSelectedImageIndex)
		{
			checked
			{
				try
				{
					bool flag = globalModule.gv_dsGroupUser.Tables[0].Rows.Count > 0;
					if (flag)
					{
						int num = 0;
						int num2 = globalModule.gv_dsGroupUser.Tables[0].Rows.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							TreeNode sv_oNode = new TreeNode();
							TreeNode treeNode = sv_oNode;
							treeNode.Text = globalModule.gv_dsGroupUser.Tables[0].Rows[i]["GroupName"].ToString();
							treeNode.Tag = "LEAFGROUP#" + globalModule.gv_dsGroupUser.Tables[0].Rows[i]["GroupID"].ToString();
							treeNode.ForeColor = Color.Navy;
							treeNode.SelectedImageIndex = (int)pv_oSelectedImageIndex;
							treeNode.ImageIndex = (int)pv_oImgIndex;
							treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
							pv_oNode.Nodes.Add(sv_oNode);
							i++;
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("CreateGroupUserNode-->" + ex.Message);
				}
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003328 File Offset: 0x00001728
		private void CreateUserNode(TreeView pv_otvw, TreeNode pv_oNode, globalModule.ImageIndex pv_oImgIndex, globalModule.ImageIndex pv_oSelectedImageIndex)
		{
			checked
			{
				try
				{
					bool flag = globalModule.gv_dsUser.Tables[0].Rows.Count > 0;
					if (flag)
					{
						int num = 0;
						int num2 = globalModule.gv_dsUser.Tables[0].Rows.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							TreeNode sv_oNode = new TreeNode();
							TreeNode treeNode = sv_oNode;
							treeNode.Text = globalModule.gv_dsUser.Tables[0].Rows[i]["PK_sUID"].ToString();
							treeNode.Tag = "LEAFUSER#";
							treeNode.ForeColor = Color.Navy;
							treeNode.SelectedImageIndex = (int)pv_oSelectedImageIndex;
							treeNode.ImageIndex = (int)pv_oImgIndex;
							treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
							pv_oNode.Nodes.Add(sv_oNode);
							i++;
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("CreateUserNode-->" + ex.Message);
				}
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003460 File Offset: 0x00001860
		private void CreateFunctionNode(TreeView pv_otvw, TreeNode pv_oNode, globalModule.ImageIndex pv_oImgIndex, globalModule.ImageIndex pv_oSelectedImageIndex)
		{
			checked
			{
				try
				{
					bool flag = globalModule.gv_dsFunction.Tables[0].Rows.Count > 0;
					if (flag)
					{
						int num = 0;
						int num2 = globalModule.gv_dsFunction.Tables[0].Rows.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							TreeNode sv_oNode = new TreeNode();
							TreeNode treeNode = sv_oNode;
							treeNode.Text = globalModule.gv_dsFunction.Tables[0].Rows[i]["sFunctionName"].ToString();
							treeNode.Tag = "LEAFFUNCTIONS#" + globalModule.gv_dsFunction.Tables[0].Rows[i]["PK_iID"].ToString();
							flag = !Conversions.ToBoolean(globalModule.gv_dsFunction.Tables[0].Rows[i]["bEnable"]);
							if (flag)
							{
								treeNode.ForeColor = globalModule.gv_LockedFunctionColor;
								treeNode.SelectedImageIndex = 17;
								treeNode.ImageIndex = 17;
							}
							else
							{
								treeNode.ForeColor = Color.Navy;
								treeNode.SelectedImageIndex = (int)pv_oSelectedImageIndex;
								treeNode.ImageIndex = (int)pv_oImgIndex;
							}
							treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
							pv_oNode.Nodes.Add(sv_oNode);
							i++;
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("CreateFunctionNode-->" + ex.Message);
				}
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000362C File Offset: 0x00001A2C
		private void CreateRoleNode(TreeView pv_otvw, TreeNode pv_oNode, globalModule.ImageIndex pv_oImgIndex, globalModule.ImageIndex pv_oSelectedImageIndex)
		{
			checked
			{
				try
				{
					bool flag = globalModule.gv_dsRole.Tables[0].Rows.Count > 0;
					if (flag)
					{
						int num = 0;
						int num2 = globalModule.gv_dsRole.Tables[0].Rows.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							bool flag2 = Conversions.ToInteger(globalModule.gv_dsRole.Tables[0].Rows[i]["iParentRole"]) == -2;
							if (flag2)
							{
								bool flag3 = globalModule.bIsValidPath(Conversions.ToString(globalModule.gv_dsRole.Tables[0].Rows[i]["sIconPath"]));
								if (flag3)
								{
									pv_otvw.ImageList.Images.Add(Image.FromFile(Conversions.ToString(globalModule.gv_dsRole.Tables[0].Rows[i]["sIconPath"])));
									this.AddNewTreeNode(pv_otvw, pv_oNode, Conversions.ToInteger(globalModule.gv_dsRole.Tables[0].Rows[i]["iRole"]), Conversions.ToString(globalModule.gv_dsRole.Tables[0].Rows[i]["sRoleName"]), Conversions.ToInteger(globalModule.Int_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(globalModule.gv_dsRole.Tables[0].Rows[i]["FK_iFunctionID"]), -1)), (globalModule.ImageIndex)(pv_otvw.ImageList.Images.Count - 1), (globalModule.ImageIndex)(pv_otvw.ImageList.Images.Count - 1), -2);
								}
								else
								{
									this.AddNewTreeNode(pv_otvw, pv_oNode, Conversions.ToInteger(globalModule.gv_dsRole.Tables[0].Rows[i]["iRole"]), Conversions.ToString(globalModule.gv_dsRole.Tables[0].Rows[i]["sRoleName"]), Conversions.ToInteger(globalModule.Int_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(globalModule.gv_dsRole.Tables[0].Rows[i]["FK_iFunctionID"]), -1)), globalModule.ImageIndex.NodeRole, globalModule.ImageIndex.NodeRole, -2);
								}
								this.CreateChildNode(pv_otvw, pv_otvw.SelectedNode, Conversions.ToInteger(pv_otvw.SelectedNode.Tag.ToString().Substring(pv_otvw.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
							}
							i++;
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("CreateRoleNode-->" + ex.Message);
				}
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003928 File Offset: 0x00001D28
		private void AddNewTreeNode(TreeView pv_oTvw, TreeNode pv_oParentNode, int pv_iRole, string pv_sRoleName, int pv_iFunctionID, globalModule.ImageIndex pv_oIndex, globalModule.ImageIndex pv_oSelectedIndex, int pv_iParentRole = -1)
		{
			TreeNode sv_oNode = new TreeNode();
			try
			{
				TreeNode treeNode = sv_oNode;
				treeNode.Text = pv_sRoleName;
				treeNode.Tag = "LEAFROLES|" + Conversions.ToString(pv_iFunctionID) + "#" + Conversions.ToString(pv_iRole);
				treeNode.SelectedImageIndex = (int)pv_oSelectedIndex;
				treeNode.ImageIndex = (int)pv_oIndex;
				treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
				pv_oParentNode.Nodes.Add(sv_oNode);
				pv_oTvw.SelectedNode = sv_oNode;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000039D0 File Offset: 0x00001DD0
		private void CreateChildNode(TreeView pv_oTvw, TreeNode pv_oNode, int pv_iRole)
		{
			checked
			{
				try
				{
					DataRow[] arrDR = globalModule.gv_dsRole.Tables[0].Select("iParentRole=" + Conversions.ToString(pv_iRole), "iOrder");
					bool flag = Information.UBound(arrDR, 1) >= 0;
					if (flag)
					{
						int num = 0;
						int num2 = arrDR.Length - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							TreeNode sv_oNode = new TreeNode(Conversions.ToString(arrDR[i]["sRoleName"]));
							sv_oNode.Tag = RuntimeHelpers.GetObjectValue(arrDR[i]["iRole"]);
							sv_oNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
							this.AddNewTreeNode(pv_oTvw, pv_oNode, Conversions.ToInteger(sv_oNode.Tag), sv_oNode.Text, Conversions.ToInteger(globalModule.Int_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(arrDR[i]["FK_iFunctionID"]), -1)), globalModule.ImageIndex.LeafRole, globalModule.ImageIndex.LeafRole, -1);
							this.CreateChildNode(pv_oTvw, pv_oTvw.SelectedNode, Conversions.ToInteger(sv_oNode.Tag));
							i++;
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}
	}
}
