using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200002C RID: 44
	[DesignerGenerated]
	public partial class InsertGroup : Form
	{
		// Token: 0x060009A1 RID: 2465 RVA: 0x000757D8 File Offset: 0x00073BD8
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = InsertGroup.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = InsertGroup.__ENCList.Count == InsertGroup.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = InsertGroup.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = InsertGroup.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									InsertGroup.__ENCList[num] = InsertGroup.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						InsertGroup.__ENCList.RemoveRange(num, InsertGroup.__ENCList.Count - num);
						InsertGroup.__ENCList.Capacity = InsertGroup.__ENCList.Count;
					}
					InsertGroup.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
				finally
				{
					bool flag3 = flag;
					if (flag3)
					{
						Monitor.Exit(_ENCList);
					}
				}
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00076424 File Offset: 0x00074824
		public InsertGroup()
		{
			base.KeyDown += this.InsertUser_KeyDown;
			base.Load += this.InsertFunction_Load;
			base.KeyPress += this._KeyPress;
			InsertGroup.__ENCAddToList(this);
			this.mv_bSuccess = false;
			this.mv_GroupID = 0;
			this.mv_GroupName = "";
			this.mv_bAdmin = false;
			this.CurrUserList = "";
			this.InitializeComponent();
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x000764B0 File Offset: 0x000748B0
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x000764C8 File Offset: 0x000748C8
		internal virtual Button cmdClose
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdClose;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdClose_Click);
				bool flag = this._cmdClose != null;
				if (flag)
				{
					this._cmdClose.Click -= value2;
				}
				this._cmdClose = value;
				flag = (this._cmdClose != null);
				if (flag)
				{
					this._cmdClose.Click += value2;
				}
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x00076528 File Offset: 0x00074928
		// (set) Token: 0x060009A8 RID: 2472 RVA: 0x00076540 File Offset: 0x00074940
		internal virtual Label Label1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label1 = value;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x0007654C File Offset: 0x0007494C
		// (set) Token: 0x060009AA RID: 2474 RVA: 0x00076564 File Offset: 0x00074964
		internal virtual TextBox txtGroupName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtGroupName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtGroupName = value;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x00076570 File Offset: 0x00074970
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x00076588 File Offset: 0x00074988
		internal virtual ListBox lstMemberList
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lstMemberList;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lstMemberList = value;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x00076594 File Offset: 0x00074994
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x000765AC File Offset: 0x000749AC
		internal virtual Button cmdAddMember
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdAddMember;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdAddMember_Click);
				bool flag = this._cmdAddMember != null;
				if (flag)
				{
					this._cmdAddMember.Click -= value2;
				}
				this._cmdAddMember = value;
				flag = (this._cmdAddMember != null);
				if (flag)
				{
					this._cmdAddMember.Click += value2;
				}
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x0007660C File Offset: 0x00074A0C
		// (set) Token: 0x060009B0 RID: 2480 RVA: 0x00076624 File Offset: 0x00074A24
		internal virtual Label Label2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label2 = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x00076630 File Offset: 0x00074A30
		// (set) Token: 0x060009B2 RID: 2482 RVA: 0x00076648 File Offset: 0x00074A48
		internal virtual TextBox txtDesc
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtDesc;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtDesc = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x00076654 File Offset: 0x00074A54
		// (set) Token: 0x060009B4 RID: 2484 RVA: 0x0007666C File Offset: 0x00074A6C
		internal virtual Label Label3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label3 = value;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x00076678 File Offset: 0x00074A78
		// (set) Token: 0x060009B6 RID: 2486 RVA: 0x00076690 File Offset: 0x00074A90
		internal virtual Button cmdRemoveMember
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdRemoveMember;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdRemoveMember_Click);
				bool flag = this._cmdRemoveMember != null;
				if (flag)
				{
					this._cmdRemoveMember.Click -= value2;
				}
				this._cmdRemoveMember = value;
				flag = (this._cmdRemoveMember != null);
				if (flag)
				{
					this._cmdRemoveMember.Click += value2;
				}
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x000766F0 File Offset: 0x00074AF0
		// (set) Token: 0x060009B8 RID: 2488 RVA: 0x00076708 File Offset: 0x00074B08
		internal virtual Button cmdCreate
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdCreate;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdCreate_Click);
				bool flag = this._cmdCreate != null;
				if (flag)
				{
					this._cmdCreate.Click -= value2;
				}
				this._cmdCreate = value;
				flag = (this._cmdCreate != null);
				if (flag)
				{
					this._cmdCreate.Click += value2;
				}
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x00076768 File Offset: 0x00074B68
		// (set) Token: 0x060009BA RID: 2490 RVA: 0x00076780 File Offset: 0x00074B80
		internal virtual GroupBox GroupBox1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox1 = value;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x0007678C File Offset: 0x00074B8C
		// (set) Token: 0x060009BC RID: 2492 RVA: 0x000767A4 File Offset: 0x00074BA4
		internal virtual CheckBox chkFullAuthority
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkFullAuthority;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkFullAuthority = value;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x000767B0 File Offset: 0x00074BB0
		// (set) Token: 0x060009BE RID: 2494 RVA: 0x000767C8 File Offset: 0x00074BC8
		internal virtual GroupBox GroupBox4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox4 = value;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x000767D4 File Offset: 0x00074BD4
		// (set) Token: 0x060009C0 RID: 2496 RVA: 0x000767EC File Offset: 0x00074BEC
		internal virtual PictureBox PictureBox1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._PictureBox1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._PictureBox1 = value;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x000767F8 File Offset: 0x00074BF8
		// (set) Token: 0x060009C2 RID: 2498 RVA: 0x00076810 File Offset: 0x00074C10
		internal virtual Label Label4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label4 = value;
			}
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0007681C File Offset: 0x00074C1C
		public InsertGroup(string txt)
		{
			base.KeyDown += this.InsertUser_KeyDown;
			base.Load += this.InsertFunction_Load;
			base.KeyPress += this._KeyPress;
			InsertGroup.__ENCAddToList(this);
			this.mv_bSuccess = false;
			this.mv_GroupID = 0;
			this.mv_GroupName = "";
			this.mv_bAdmin = false;
			this.CurrUserList = "";
			this.InitializeComponent();
			this.Text = txt;
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x000768B0 File Offset: 0x00074CB0
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x000768C8 File Offset: 0x00074CC8
		public int ps_GroupID
		{
			get
			{
				return this.mv_GroupID;
			}
			set
			{
				this.mv_GroupID = value;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x000768D4 File Offset: 0x00074CD4
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x000768EC File Offset: 0x00074CEC
		public globalModule.Status ps_iStatus
		{
			get
			{
				return this.mv_iStatus;
			}
			set
			{
				this.mv_iStatus = value;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x000768F8 File Offset: 0x00074CF8
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x00076910 File Offset: 0x00074D10
		public bool pb_Success
		{
			get
			{
				return this.mv_bSuccess;
			}
			set
			{
				this.mv_bSuccess = value;
			}
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0007691C File Offset: 0x00074D1C
		private void InsertFunction_Load(object sender, EventArgs e)
		{
			try
			{
				globalModule.Status status = this.mv_iStatus;
				bool flag = status == globalModule.Status.Update;
				if (flag)
				{
					this.GetDataForUpdate();
					this.cmdCreate.Text = "Apply";
				}
				else
				{
					this.cmdCreate.Text = "Create";
					this.txtGroupName.Enabled = true;
					this.txtDesc.Enabled = true;
					this.cmdAddMember.Enabled = true;
					this.cmdRemoveMember.Enabled = false;
					this.cmdCreate.Enabled = true;
					this.txtGroupName.Focus();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x000769DC File Offset: 0x00074DDC
		private void _KeyPress(object sender, KeyPressEventArgs e)
		{
			try
			{
				bool flag = Strings.Asc(e.KeyChar) == 13;
				if (flag)
				{
					e.Handled = true;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x00076A2C File Offset: 0x00074E2C
		private void GetDataForUpdate()
		{
			clsUser sv_oclsUser = new clsUser();
			DataSet sv_DS = new DataSet();
			try
			{
				this.CurrUserList = "";
				sv_DS = sv_oclsUser.dsGetGroupUserInfor(this.mv_GroupID);
				bool flag = sv_DS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					this.txtGroupName.Enabled = true;
					this.txtDesc.Enabled = true;
					this.chkFullAuthority.Checked = Conversions.ToBoolean(Interaction.IIf(Conversions.ToInteger(sv_DS.Tables[0].Rows[0]["IsAdmin"]) == 1, true, false));
					this.txtGroupName.Text = globalModule.sDBnull(RuntimeHelpers.GetObjectValue(sv_DS.Tables[0].Rows[0]["GroupName"]), "");
					this.txtDesc.Text = globalModule.sDBnull(RuntimeHelpers.GetObjectValue(sv_DS.Tables[0].Rows[0]["DESC"]), "");
					DataRow[] sv_DSMemberOfGroup = globalModule.gv_dsGroupMember.Tables[0].Select("GroupID=" + Conversions.ToString(this.mv_GroupID));
					flag = (!Information.IsNothing(sv_DSMemberOfGroup) && sv_DSMemberOfGroup.GetLength(0) > 0);
					if (flag)
					{
						this.lstMemberList.Items.Clear();
						foreach (DataRow dr in sv_DSMemberOfGroup)
						{
							this.CurrUserList = Conversions.ToString(Operators.ConcatenateObject(this.CurrUserList, Operators.ConcatenateObject(dr["UserID"], ",")));
							this.lstMemberList.Items.Add(RuntimeHelpers.GetObjectValue(dr["UserID"]));
						}
						this.cmdRemoveMember.Enabled = (this.lstMemberList.Items.Count > 0);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00076C7C File Offset: 0x0007507C
		public bool mf_bCheckValidData()
		{
			bool mf_bCheckValidData;
			try
			{
				bool flag = this.txtGroupName.Text.Trim().Equals(string.Empty);
				if (flag)
				{
					MessageBox.Show("Bạn phải nhập tên nhóm người dùng.", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.txtGroupName.Focus();
					mf_bCheckValidData = false;
				}
				else
				{
					mf_bCheckValidData = true;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi cần liên hệ với VietBaIT để giải quyết:" + ex.Message, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				mf_bCheckValidData = false;
			}
			return mf_bCheckValidData;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00076D1C File Offset: 0x0007511C
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00076D28 File Offset: 0x00075128
		private void InsertUser_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				Keys keyCode = e.KeyCode;
				bool flag = keyCode == Keys.Return;
				if (flag)
				{
					this.ProcessTabKey(true);
				}
				else
				{
					flag = (keyCode == Keys.Escape);
					if (flag)
					{
						this.Close();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00076D88 File Offset: 0x00075188
		private void cmdRemoveMember_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.lstMemberList.Items.Count > 0 && !Information.IsNothing(RuntimeHelpers.GetObjectValue(this.lstMemberList.SelectedItem));
				if (flag)
				{
					string UID = this.lstMemberList.SelectedItem.ToString();
					clsUser objUser = new clsUser();
					this.lstMemberList.Items.RemoveAt(this.lstMemberList.SelectedIndex);
					this.cmdRemoveMember.Enabled = (this.lstMemberList.Items.Count > 0);
					flag = (this.lstMemberList.Items.Count > 0);
					if (flag)
					{
						this.lstMemberList.SelectedIndex = 0;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00076E68 File Offset: 0x00075268
		private void cmdCreate_Click(object sender, EventArgs e)
		{
			clsUser sv_oclsUser = new clsUser();
			string sv_sGroupName = "";
			checked
			{
				try
				{
					bool flag = this.mf_bCheckValidData();
					if (flag)
					{
						sv_sGroupName = globalModule.ValidData(this.txtGroupName.Text);
						string sv_sDesc = globalModule.ValidData(this.txtDesc.Text);
						this.mv_GroupName = sv_sGroupName;
						switch (this.mv_iStatus)
						{
						case globalModule.Status.Update:
							flag = sv_oclsUser.UpdateGroup(globalModule.gv_sBranchID, this.mv_GroupID, sv_sGroupName, sv_sDesc, Conversions.ToShort(Interaction.IIf(this.chkFullAuthority.Checked, 1, 0)));
							if (flag)
							{
								this.mv_bSuccess = true;
								try
								{
									foreach (object obj in globalModule.gv_dsGroupUser.Tables[0].Rows)
									{
										DataRow sv_oDR = (DataRow)obj;
										flag = (Conversions.ToInteger(sv_oDR["GroupID"]) == this.mv_GroupID);
										if (flag)
										{
											DataRow dataRow = sv_oDR;
											dataRow["GroupName"] = sv_sGroupName;
											dataRow["IsAdmin"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkFullAuthority.Checked, 1, 0));
											dataRow["Desc"] = sv_sDesc;
											break;
										}
									}
								}
								finally
								{
									IEnumerator enumerator;
									flag = (enumerator is IDisposable);
									if (flag)
									{
										(enumerator as IDisposable).Dispose();
									}
								}
								globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.Text = sv_sGroupName;
								globalModule.gv_dsGroupUser.Tables[0].AcceptChanges();
								sv_oclsUser.DeleteAllMemberOfGroup(this.mv_GroupID);
								int intCount = globalModule.gv_dsGroupMember.Tables[0].Select("GroupID=" + Conversions.ToString(this.mv_GroupID)).GetLength(0);
								while (intCount > 0)
								{
									try
									{
										foreach (object obj2 in globalModule.gv_dsGroupMember.Tables[0].Rows)
										{
											DataRow dr = (DataRow)obj2;
											flag = (Conversions.ToInteger(dr["GroupID"]) == this.mv_GroupID);
											if (flag)
											{
												intCount--;
												globalModule.gv_dsGroupMember.Tables[0].Rows.Remove(dr);
												globalModule.gv_dsGroupMember.Tables[0].AcceptChanges();
												break;
											}
										}
									}
									finally
									{
										IEnumerator enumerator2;
										flag = (enumerator2 is IDisposable);
										if (flag)
										{
											(enumerator2 as IDisposable).Dispose();
										}
									}
								}
								int num = 0;
								int num2 = this.lstMemberList.Items.Count - 1;
								int i = num;
								for (;;)
								{
									int num3 = i;
									int num4 = num2;
									if (num3 > num4)
									{
										break;
									}
									flag = sv_oclsUser.InsertMemberOfGroup(globalModule.gv_sBranchID, this.mv_GroupID, this.lstMemberList.Items[i].ToString());
									if (flag)
									{
										DataRow dr2 = globalModule.gv_dsGroupMember.Tables[0].NewRow();
										dr2["BranchID"] = globalModule.gv_sBranchID;
										dr2["GroupName"] = sv_sGroupName;
										dr2["GroupID"] = this.mv_GroupID;
										dr2["UserID"] = this.lstMemberList.Items[i].ToString();
										globalModule.gv_dsGroupMember.Tables[0].Rows.Add(dr2);
										globalModule.gv_dsGroupMember.Tables[0].AcceptChanges();
									}
									i++;
								}
								this.Close();
							}
							else
							{
								MessageBox.Show("Đã tồn tại nhóm có tên:" + sv_sGroupName, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.mv_bSuccess = false;
							}
							break;
						case globalModule.Status.Insert:
							this.mv_GroupID = sv_oclsUser.InsertGroup(globalModule.gv_sBranchID, sv_sGroupName, sv_sDesc, this.chkFullAuthority.Checked);
							flag = (this.mv_GroupID != -1);
							if (flag)
							{
								this.mv_bSuccess = true;
								DataRow sv_oDR2 = globalModule.gv_dsGroupUser.Tables[0].NewRow();
								DataRow dataRow2 = sv_oDR2;
								dataRow2["BranchID"] = globalModule.gv_sBranchID;
								dataRow2["Isadmin"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkFullAuthority.Checked, 1, 0));
								dataRow2["GroupID"] = this.mv_GroupID;
								dataRow2["GroupName"] = sv_sGroupName;
								dataRow2["Desc"] = sv_sDesc;
								globalModule.gv_dsGroupUser.Tables[0].Rows.Add(sv_oDR2);
								globalModule.gv_dsGroupUser.Tables[0].AcceptChanges();
								sv_oclsUser.DeleteAllMemberOfGroup(this.mv_GroupID);
								int intCount2 = globalModule.gv_dsGroupMember.Tables[0].Select("GroupID=" + Conversions.ToString(this.mv_GroupID)).GetLength(0);
								while (intCount2 > 0)
								{
									try
									{
										foreach (object obj3 in globalModule.gv_dsGroupMember.Tables[0].Rows)
										{
											DataRow dr3 = (DataRow)obj3;
											flag = (Conversions.ToInteger(dr3["GroupID"]) == this.mv_GroupID);
											if (flag)
											{
												intCount2--;
												globalModule.gv_dsGroupMember.Tables[0].Rows.Remove(dr3);
												globalModule.gv_dsGroupMember.Tables[0].AcceptChanges();
												break;
											}
										}
									}
									finally
									{
										IEnumerator enumerator3;
										flag = (enumerator3 is IDisposable);
										if (flag)
										{
											(enumerator3 as IDisposable).Dispose();
										}
									}
								}
								int num5 = 0;
								int num6 = this.lstMemberList.Items.Count - 1;
								int j = num5;
								for (;;)
								{
									int num7 = j;
									int num4 = num6;
									if (num7 > num4)
									{
										break;
									}
									flag = sv_oclsUser.InsertMemberOfGroup(globalModule.gv_sBranchID, this.mv_GroupID, this.lstMemberList.Items[j].ToString());
									if (flag)
									{
										DataRow dr4 = globalModule.gv_dsGroupMember.Tables[0].NewRow();
										dr4["BranchID"] = globalModule.gv_sBranchID;
										dr4["GroupName"] = sv_sGroupName;
										dr4["GroupID"] = this.mv_GroupID;
										dr4["UserID"] = this.lstMemberList.Items[j].ToString();
										globalModule.gv_dsGroupMember.Tables[0].Rows.Add(dr4);
										globalModule.gv_dsGroupMember.Tables[0].AcceptChanges();
									}
									j++;
								}
								flag = this.mv_bSuccess;
								if (flag)
								{
									TreeNode sv_oNode = new TreeNode(sv_sGroupName);
									TreeNode treeNode = sv_oNode;
									treeNode.Tag = "LEAFGROUP#" + Conversions.ToString(this.mv_GroupID);
									treeNode.SelectedImageIndex = 2;
									treeNode.ImageIndex = 2;
									treeNode.ForeColor = Color.Navy;
									treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
									globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.Nodes.Add(sv_oNode);
									globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.ExpandAll();
								}
								flag = globalModule.gv_bCloseFormAfterDML;
								if (flag)
								{
									this.Close();
								}
								else
								{
									this.txtGroupName.Text = "";
									this.txtDesc.Text = "";
									this.lstMemberList.Items.Clear();
									this.cmdRemoveMember.Enabled = false;
									this.txtGroupName.Focus();
								}
							}
							else
							{
								MessageBox.Show("Đã tồn tại nhóm có tên:" + sv_sGroupName, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.txtGroupName.Focus();
								this.mv_bSuccess = false;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.mv_bSuccess = false;
				}
			}
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00077760 File Offset: 0x00075B60
		private void cmdAddMember_Click(object sender, EventArgs e)
		{
			SelectUser SU = new SelectUser();
			SU.CurrUserList = this.CurrUserList;
			SU.ShowDialog();
			bool flag = !SU.bCancel;
			checked
			{
				if (flag)
				{
					this.CurrUserList += SU.NewCurrUL;
					string[] arrUL = SU.NewCurrUL.Split(new char[]
					{
						','
					});
					int num = 0;
					int num2 = arrUL.Length - 1;
					int i = num;
					for (;;)
					{
						int num3 = i;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						flag = (Operators.CompareString(arrUL[i].Trim(), "", false) != 0);
						if (flag)
						{
							this.lstMemberList.Items.Add(arrUL[i]);
							flag = (this.mv_iStatus == globalModule.Status.Update);
							if (flag)
							{
							}
						}
						i++;
					}
				}
			}
		}

		// Token: 0x04000435 RID: 1077
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000437 RID: 1079
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x04000438 RID: 1080
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000439 RID: 1081
		[AccessedThroughProperty("txtGroupName")]
		private TextBox _txtGroupName;

		// Token: 0x0400043A RID: 1082
		[AccessedThroughProperty("lstMemberList")]
		private ListBox _lstMemberList;

		// Token: 0x0400043B RID: 1083
		[AccessedThroughProperty("cmdAddMember")]
		private Button _cmdAddMember;

		// Token: 0x0400043C RID: 1084
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400043D RID: 1085
		[AccessedThroughProperty("txtDesc")]
		private TextBox _txtDesc;

		// Token: 0x0400043E RID: 1086
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x0400043F RID: 1087
		[AccessedThroughProperty("cmdRemoveMember")]
		private Button _cmdRemoveMember;

		// Token: 0x04000440 RID: 1088
		[AccessedThroughProperty("cmdCreate")]
		private Button _cmdCreate;

		// Token: 0x04000441 RID: 1089
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000442 RID: 1090
		[AccessedThroughProperty("chkFullAuthority")]
		private CheckBox _chkFullAuthority;

		// Token: 0x04000443 RID: 1091
		[AccessedThroughProperty("GroupBox4")]
		private GroupBox _GroupBox4;

		// Token: 0x04000444 RID: 1092
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000445 RID: 1093
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x04000446 RID: 1094
		private globalModule.Status mv_iStatus;

		// Token: 0x04000447 RID: 1095
		private bool mv_bSuccess;

		// Token: 0x04000448 RID: 1096
		private int mv_GroupID;

		// Token: 0x04000449 RID: 1097
		private string mv_GroupName;

		// Token: 0x0400044A RID: 1098
		public bool mv_bAdmin;

		// Token: 0x0400044B RID: 1099
		public string CurrUserList;
	}
}
