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
	// Token: 0x0200002E RID: 46
	public partial class InsertUser : Form
	{
		// Token: 0x06000A1E RID: 2590 RVA: 0x0006F2D8 File Offset: 0x0006D6D8
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = InsertUser.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = InsertUser.__ENCList.Count == InsertUser.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = InsertUser.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = InsertUser.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									InsertUser.__ENCList[num] = InsertUser.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						InsertUser.__ENCList.RemoveRange(num, InsertUser.__ENCList.Count - num);
						InsertUser.__ENCList.Capacity = InsertUser.__ENCList.Count;
					}
					InsertUser.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x0006F3E8 File Offset: 0x0006D7E8
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x0006F400 File Offset: 0x0006D800
		internal virtual TabControl TabControl1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabControl1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TabControl1 = value;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x0006F40C File Offset: 0x0006D80C
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x0006F424 File Offset: 0x0006D824
		internal virtual TabPage TabPage1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabPage1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TabPage1 = value;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x0006F430 File Offset: 0x0006D830
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x0006F448 File Offset: 0x0006D848
		internal virtual TabPage TabPage2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabPage2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TabPage2 = value;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x0006F454 File Offset: 0x0006D854
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x0006F46C File Offset: 0x0006D86C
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

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x0006F4CC File Offset: 0x0006D8CC
		// (set) Token: 0x06000A28 RID: 2600 RVA: 0x0006F4E4 File Offset: 0x0006D8E4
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
				EventHandler value2 = new EventHandler(this.cmdSave_Click);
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

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x0006F544 File Offset: 0x0006D944
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x0006F55C File Offset: 0x0006D95C
		internal virtual Button cmdRemoveGroup
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdRemoveGroup;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdRemoveMember_Click);
				bool flag = this._cmdRemoveGroup != null;
				if (flag)
				{
					this._cmdRemoveGroup.Click -= value2;
				}
				this._cmdRemoveGroup = value;
				flag = (this._cmdRemoveGroup != null);
				if (flag)
				{
					this._cmdRemoveGroup.Click += value2;
				}
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x0006F5BC File Offset: 0x0006D9BC
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x0006F5D4 File Offset: 0x0006D9D4
		internal virtual Button cmdAddGroup
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdAddGroup;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdAddGroup_Click);
				bool flag = this._cmdAddGroup != null;
				if (flag)
				{
					this._cmdAddGroup.Click -= value2;
				}
				this._cmdAddGroup = value;
				flag = (this._cmdAddGroup != null);
				if (flag)
				{
					this._cmdAddGroup.Click += value2;
				}
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0006F634 File Offset: 0x0006DA34
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x0006F64C File Offset: 0x0006DA4C
		internal virtual ListBox lstGroupList
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lstGroupList;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lstGroupList = value;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x0006F658 File Offset: 0x0006DA58
		// (set) Token: 0x06000A30 RID: 2608 RVA: 0x0006F670 File Offset: 0x0006DA70
		internal virtual Label lblName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblName = value;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x0006F67C File Offset: 0x0006DA7C
		// (set) Token: 0x06000A32 RID: 2610 RVA: 0x0006F694 File Offset: 0x0006DA94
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

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0006F6A0 File Offset: 0x0006DAA0
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x0006F6B8 File Offset: 0x0006DAB8
		internal virtual GroupBox GroupBox2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox2 = value;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0006F6C4 File Offset: 0x0006DAC4
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x0006F6DC File Offset: 0x0006DADC
		internal virtual TabPage TabPage3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabPage3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TabPage3 = value;
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x0006F6E8 File Offset: 0x0006DAE8
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x0006F700 File Offset: 0x0006DB00
		internal virtual Button cmdRemoveDelegate
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdRemoveDelegate;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdRemoveDelegate_Click);
				bool flag = this._cmdRemoveDelegate != null;
				if (flag)
				{
					this._cmdRemoveDelegate.Click -= value2;
				}
				this._cmdRemoveDelegate = value;
				flag = (this._cmdRemoveDelegate != null);
				if (flag)
				{
					this._cmdRemoveDelegate.Click += value2;
				}
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x0006F760 File Offset: 0x0006DB60
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x0006F778 File Offset: 0x0006DB78
		internal virtual Button cmdAddDelegate
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdAddDelegate;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdAddDelegate_Click);
				bool flag = this._cmdAddDelegate != null;
				if (flag)
				{
					this._cmdAddDelegate.Click -= value2;
				}
				this._cmdAddDelegate = value;
				flag = (this._cmdAddDelegate != null);
				if (flag)
				{
					this._cmdAddDelegate.Click += value2;
				}
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0006F7D8 File Offset: 0x0006DBD8
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x0006F7F0 File Offset: 0x0006DBF0
		internal virtual ListBox lstDelegate
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lstDelegate;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lstDelegate = value;
			}
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0006F7FC File Offset: 0x0006DBFC
		public InsertUser()
		{
			base.KeyPress += this._KeyPress;
			base.Load += this.InsertFunction_Load;
			base.KeyDown += this.InsertUser_KeyDown;
			InsertUser.__ENCAddToList(this);
			this.mv_bSuccess = false;
			this.mv_sUserName = "UnKnown";
			this.CurrGroupList = "";
			this.CurrDelegateList = "";
			this.NewGroupList = "";
			this.mv_bAdmin = false;
			this.InitializeComponent();
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0006F898 File Offset: 0x0006DC98
		public InsertUser(string pv_sTitle)
		{
			base.KeyPress += this._KeyPress;
			base.Load += this.InsertFunction_Load;
			base.KeyDown += this.InsertUser_KeyDown;
			InsertUser.__ENCAddToList(this);
			this.mv_bSuccess = false;
			this.mv_sUserName = "UnKnown";
			this.CurrGroupList = "";
			this.CurrDelegateList = "";
			this.NewGroupList = "";
			this.mv_bAdmin = false;
			this.InitializeComponent();
			this.Text = pv_sTitle;
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0006F978 File Offset: 0x0006DD78
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x0006F990 File Offset: 0x0006DD90
		internal virtual GroupBox grbInfor
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grbInfor;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._grbInfor = value;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0006F99C File Offset: 0x0006DD9C
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x0006F9B4 File Offset: 0x0006DDB4
		protected internal virtual TextBox txtDepart
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtDepart;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtDepart = value;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0006F9C0 File Offset: 0x0006DDC0
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x0006F9D8 File Offset: 0x0006DDD8
		protected internal virtual TextBox txtDesc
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

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x0006F9E4 File Offset: 0x0006DDE4
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x0006F9FC File Offset: 0x0006DDFC
		protected internal virtual TextBox txtFullName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFullName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFullName = value;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x0006FA08 File Offset: 0x0006DE08
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x0006FA20 File Offset: 0x0006DE20
		protected internal virtual TextBox txtUserName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtUserName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtUserName = value;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x0006FA2C File Offset: 0x0006DE2C
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x0006FA44 File Offset: 0x0006DE44
		protected internal virtual Label lblMoTa
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblMoTa;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblMoTa = value;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0006FA50 File Offset: 0x0006DE50
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x0006FA68 File Offset: 0x0006DE68
		protected internal virtual Label lblDonVi
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblDonVi;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblDonVi = value;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x0006FA74 File Offset: 0x0006DE74
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x0006FA8C File Offset: 0x0006DE8C
		protected internal virtual Label lblTenNguoiDung
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblTenNguoiDung;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblTenNguoiDung = value;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x0006FA98 File Offset: 0x0006DE98
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x0006FAB0 File Offset: 0x0006DEB0
		protected internal virtual Label lblTenDangNhap
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblTenDangNhap;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblTenDangNhap = value;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x00070D3C File Offset: 0x0006F13C
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x00070D54 File Offset: 0x0006F154
		public string ps_UserName
		{
			get
			{
				return this.mv_sUserName;
			}
			set
			{
				this.mv_sUserName = value;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x00070D60 File Offset: 0x0006F160
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x00070D78 File Offset: 0x0006F178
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

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x00070D84 File Offset: 0x0006F184
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x00070D9C File Offset: 0x0006F19C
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

		// Token: 0x06000A59 RID: 2649 RVA: 0x00070DA8 File Offset: 0x0006F1A8
		private void InsertFunction_Load(object sender, EventArgs e)
		{
			try
			{
				globalModule.Status status = this.mv_iStatus;
				bool flag = status == globalModule.Status.Update;
				if (flag)
				{
					this.cmdCreate.Text = "Apply";
					this.GetDataForUpdate();
				}
				else
				{
					this.cmdCreate.Text = "Create";
				}
				flag = this.mv_bAdmin;
				if (flag)
				{
					this.Text = "Thêm mới quản trị hệ thống";
					this.grbInfor.Text = "Thông tin Admin";
					this.lblName.Text = "Quản trị hệ thống";
					this.TabControl1.TabPages.Remove(this.TabPage2);
					this.TabControl1.TabPages.Remove(this.TabPage3);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00070E80 File Offset: 0x0006F280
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

		// Token: 0x06000A5B RID: 2651 RVA: 0x00070ED0 File Offset: 0x0006F2D0
		private void GetDataForUpdate()
		{
			clsUser sv_oclsUser = new clsUser();
			DataSet sv_DS = new DataSet();
			try
			{
				this.CurrGroupList = "";
				sv_DS = sv_oclsUser.dsGetUserInfor(this.mv_sUserName);
				bool flag = sv_DS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					this.txtUserName.Enabled = false;
					this.txtUserName.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["PK_sUID"]);
					this.txtFullName.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["sFullName"]);
					this.txtDepart.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["sDepart"]);
					this.txtDesc.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["sDesc"]);
					DataRow[] sv_DSGroupOfMember = globalModule.gv_dsGroupMember.Tables[0].Select("UserID='" + this.mv_sUserName + "'");
					flag = (!Information.IsNothing(sv_DSGroupOfMember) && sv_DSGroupOfMember.GetLength(0) > 0);
					if (flag)
					{
						this.lstGroupList.Items.Clear();
						foreach (DataRow dr in sv_DSGroupOfMember)
						{
							this.CurrGroupList = Conversions.ToString(Operators.ConcatenateObject(this.CurrGroupList, Operators.ConcatenateObject(Operators.ConcatenateObject(dr["GroupID"].ToString() + "#", dr["GroupName"]), ",")));
							this.lstGroupList.Items.Add(Operators.ConcatenateObject(dr["GroupID"].ToString() + "#", dr["GroupName"]));
						}
						this.cmdRemoveGroup.Enabled = (this.lstGroupList.Items.Count > 0);
					}
					DataRow[] sv_DSDelegate = globalModule.gv_dsDelegate.Tables[0].Select("MainUser='" + this.mv_sUserName + "'");
					flag = (!Information.IsNothing(sv_DSDelegate) && sv_DSDelegate.GetLength(0) > 0);
					if (flag)
					{
						this.lstDelegate.Items.Clear();
						foreach (DataRow dr2 in sv_DSDelegate)
						{
							this.CurrDelegateList += dr2["DelegateUser"].ToString();
							this.lstDelegate.Items.Add(dr2["DelegateUser"].ToString());
						}
						this.cmdRemoveDelegate.Enabled = (this.lstDelegate.Items.Count > 0);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00071240 File Offset: 0x0006F640
		public bool mf_bCheckValidData()
		{
			bool mf_bCheckValidData;
			try
			{
				bool flag = this.txtUserName.Text.Trim().Equals(string.Empty);
				if (flag)
				{
					MessageBox.Show("Bạn phải nhập UserName(tên truy cập)", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.txtUserName.Focus();
					mf_bCheckValidData = false;
				}
				else
				{
					mf_bCheckValidData = true;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi cần gặp người lập trình" + ex.Message, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				mf_bCheckValidData = false;
			}
			return mf_bCheckValidData;
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x000712E0 File Offset: 0x0006F6E0
		private void cmdSave_Click(object sender, EventArgs e)
		{
			clsUser sv_oclsUser = new clsUser();
			string sv_sUserName = "";
			Encrypt sv_oEncrypt = new Encrypt(globalModule.gv_sSymmetricAlgorithmName);
			checked
			{
				try
				{
					bool flag = this.mf_bCheckValidData();
					if (flag)
					{
						sv_sUserName = globalModule.ValidData(this.txtUserName.Text);
						string sv_sFullName = globalModule.ValidData(this.txtFullName.Text);
						string sv_sDepart = globalModule.ValidData(this.txtDepart.Text);
						string sv_sDesc = globalModule.ValidData(this.txtDesc.Text);
						this.mv_sUserName = sv_sUserName;
						switch (this.mv_iStatus)
						{
						case globalModule.Status.Update:
							flag = sv_oclsUser.UpdateUser(globalModule.gv_sBranchID, sv_sUserName, sv_sFullName, sv_sDepart, sv_sDesc);
							if (flag)
							{
								this.mv_bSuccess = true;
								try
								{
									foreach (object obj in globalModule.gv_dsUser.Tables[0].Rows)
									{
										DataRow sv_oDR = (DataRow)obj;
										flag = sv_oDR["PK_sUID"].ToString().Trim().ToUpper().Equals(sv_sUserName.ToUpper());
										if (flag)
										{
											DataRow dataRow = sv_oDR;
											dataRow["sFullName"] = sv_sFullName;
											dataRow["sDepart"] = sv_sDepart;
											dataRow["sDesc"] = sv_sDesc;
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
								globalModule.gv_dsUser.Tables[0].AcceptChanges();
								globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.Text = sv_sUserName;
								globalModule.gv_dsGroupUser.Tables[0].AcceptChanges();
								sv_oclsUser.DeleteAllDelegateOfUser(sv_sUserName);
								int intCount = globalModule.gv_dsDelegate.Tables[0].Select("MainUser='" + sv_sUserName + "'").GetLength(0);
								while (intCount > 0)
								{
									try
									{
										foreach (object obj2 in globalModule.gv_dsDelegate.Tables[0].Rows)
										{
											DataRow dr = (DataRow)obj2;
											flag = (Operators.CompareString(dr["MainUser"].ToString().Trim().ToUpper(), sv_sUserName.Trim().ToUpper(), false) == 0);
											if (flag)
											{
												intCount--;
												globalModule.gv_dsDelegate.Tables[0].Rows.Remove(dr);
												globalModule.gv_dsDelegate.Tables[0].AcceptChanges();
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
								int num2 = this.lstDelegate.Items.Count - 1;
								int i = num;
								for (;;)
								{
									int num3 = i;
									int num4 = num2;
									if (num3 > num4)
									{
										break;
									}
									flag = (Operators.CompareString(this.lstDelegate.Items[i].ToString().Trim(), "", false) != 0);
									if (flag)
									{
										int ID = sv_oclsUser.InsertDelegate(sv_sUserName, this.lstDelegate.Items[i].ToString());
										flag = (ID != -1);
										if (flag)
										{
											DataRow dr2 = globalModule.gv_dsDelegate.Tables[0].NewRow();
											dr2["ID"] = ID;
											dr2["MainUser"] = sv_sUserName;
											dr2["DelegateUser"] = this.lstDelegate.Items[i].ToString().Trim();
											globalModule.gv_dsDelegate.Tables[0].Rows.Add(dr2);
											globalModule.gv_dsDelegate.Tables[0].AcceptChanges();
										}
									}
									i++;
								}
								sv_oclsUser.DeleteAllGroupOfMember(sv_sUserName);
								int intCount2 = globalModule.gv_dsGroupMember.Tables[0].Select("UserID='" + sv_sUserName + "'").GetLength(0);
								while (intCount2 > 0)
								{
									try
									{
										foreach (object obj3 in globalModule.gv_dsGroupMember.Tables[0].Rows)
										{
											DataRow dr3 = (DataRow)obj3;
											flag = (Operators.CompareString(dr3["UserID"].ToString().ToUpper(), sv_sUserName.ToUpper(), false) == 0);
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
								int num6 = this.lstGroupList.Items.Count - 1;
								int j = num5;
								for (;;)
								{
									int num7 = j;
									int num4 = num6;
									if (num7 > num4)
									{
										break;
									}
									flag = sv_oclsUser.InsertMemberOfGroup(globalModule.gv_sBranchID, Conversions.ToInteger(this.lstGroupList.Items[j].ToString().Substring(0, this.lstGroupList.Items[j].ToString().IndexOf("#"))), sv_sUserName);
									if (flag)
									{
										DataRow dr4 = globalModule.gv_dsGroupMember.Tables[0].NewRow();
										dr4["BranchID"] = globalModule.gv_sBranchID;
										dr4["GroupName"] = this.lstGroupList.Items[j].ToString().Substring(this.lstGroupList.Items[j].ToString().IndexOf("#") + 1);
										dr4["GroupID"] = Conversions.ToInteger(this.lstGroupList.Items[j].ToString().Substring(0, this.lstGroupList.Items[j].ToString().IndexOf("#")));
										dr4["UserID"] = sv_sUserName;
										globalModule.gv_dsGroupMember.Tables[0].Rows.Add(dr4);
										globalModule.gv_dsGroupMember.Tables[0].AcceptChanges();
									}
									j++;
								}
								this.Close();
							}
							else
							{
								MessageBox.Show("Lỗi cập nhật người dùng", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.mv_bSuccess = false;
							}
							break;
						case globalModule.Status.Insert:
							flag = sv_oclsUser.InsertUser(globalModule.gv_sBranchID, sv_sUserName, sv_sFullName, sv_oEncrypt.Mahoa(""), 0, sv_sDepart, sv_sDesc, this.mv_bAdmin);
							if (flag)
							{
								this.mv_bSuccess = true;
								flag = !this.mv_bAdmin;
								if (flag)
								{
									DataRow sv_oDR2 = globalModule.gv_dsUser.Tables[0].NewRow();
									DataRow dataRow2 = sv_oDR2;
									dataRow2["spwd"] = sv_oEncrypt.Mahoa("");
									dataRow2["iSecurityLevel"] = 0;
									dataRow2["PK_sUID"] = sv_sUserName;
									dataRow2["sFullName"] = sv_sFullName;
									dataRow2["sDepart"] = sv_sDepart;
									dataRow2["sDesc"] = sv_sDesc;
									globalModule.gv_dsUser.Tables[0].Rows.Add(sv_oDR2);
									globalModule.gv_dsUser.Tables[0].AcceptChanges();
								}
								flag = !this.mv_bAdmin;
								if (flag)
								{
									sv_oclsUser.DeleteAllDelegateOfUser(sv_sUserName);
									int intCount3 = globalModule.gv_dsDelegate.Tables[0].Select("MainUser='" + sv_sUserName + "'").GetLength(0);
									while (intCount3 > 0)
									{
										try
										{
											foreach (object obj4 in globalModule.gv_dsDelegate.Tables[0].Rows)
											{
												DataRow dr5 = (DataRow)obj4;
												flag = (Operators.CompareString(dr5["MainUser"].ToString().Trim().ToUpper(), sv_sUserName.Trim().ToUpper(), false) == 0);
												if (flag)
												{
													intCount3--;
													globalModule.gv_dsDelegate.Tables[0].Rows.Remove(dr5);
													globalModule.gv_dsDelegate.Tables[0].AcceptChanges();
													break;
												}
											}
										}
										finally
										{
											IEnumerator enumerator4;
											flag = (enumerator4 is IDisposable);
											if (flag)
											{
												(enumerator4 as IDisposable).Dispose();
											}
										}
									}
									int num8 = 0;
									int num9 = this.lstDelegate.Items.Count - 1;
									int k = num8;
									for (;;)
									{
										int num10 = k;
										int num4 = num9;
										if (num10 > num4)
										{
											break;
										}
										flag = (Operators.CompareString(this.lstDelegate.Items[k].ToString().Trim(), "", false) != 0);
										if (flag)
										{
											int ID2 = sv_oclsUser.InsertDelegate(sv_sUserName, this.lstDelegate.Items[k].ToString());
											flag = (ID2 != -1);
											if (flag)
											{
												DataRow dr6 = globalModule.gv_dsDelegate.Tables[0].NewRow();
												dr6["ID"] = ID2;
												dr6["MainUser"] = sv_sUserName;
												dr6["DelegateUser"] = this.lstDelegate.Items[k].ToString().Trim();
												globalModule.gv_dsDelegate.Tables[0].Rows.Add(dr6);
												globalModule.gv_dsDelegate.Tables[0].AcceptChanges();
											}
										}
										k++;
									}
									sv_oclsUser.DeleteAllGroupOfMember(sv_sUserName);
									int intCount4 = globalModule.gv_dsGroupMember.Tables[0].Select("UserID='" + sv_sUserName + "'").GetLength(0);
									while (intCount4 > 0)
									{
										try
										{
											foreach (object obj5 in globalModule.gv_dsGroupMember.Tables[0].Rows)
											{
												DataRow dr7 = (DataRow)obj5;
												flag = (Operators.CompareString(dr7["UserID"].ToString().ToUpper(), sv_sUserName.ToUpper(), false) == 0);
												if (flag)
												{
													intCount4--;
													globalModule.gv_dsGroupMember.Tables[0].Rows.Remove(dr7);
													globalModule.gv_dsGroupMember.Tables[0].AcceptChanges();
													break;
												}
											}
										}
										finally
										{
											IEnumerator enumerator5;
											flag = (enumerator5 is IDisposable);
											if (flag)
											{
												(enumerator5 as IDisposable).Dispose();
											}
										}
									}
									int num11 = 0;
									int num12 = this.lstGroupList.Items.Count - 1;
									int l = num11;
									for (;;)
									{
										int num13 = l;
										int num4 = num12;
										if (num13 > num4)
										{
											break;
										}
										flag = sv_oclsUser.InsertMemberOfGroup(globalModule.gv_sBranchID, Conversions.ToInteger(this.lstGroupList.Items[l].ToString().Substring(0, this.lstGroupList.Items[l].ToString().IndexOf("#"))), sv_sUserName);
										if (flag)
										{
											DataRow dr8 = globalModule.gv_dsGroupMember.Tables[0].NewRow();
											dr8["BranchID"] = globalModule.gv_sBranchID;
											dr8["GroupName"] = this.lstGroupList.Items[l].ToString().Substring(this.lstGroupList.Items[l].ToString().IndexOf("#") + 1);
											dr8["GroupID"] = Conversions.ToInteger(this.lstGroupList.Items[l].ToString().Substring(0, this.lstGroupList.Items[l].ToString().IndexOf("#")));
											dr8["UserID"] = sv_sUserName;
											globalModule.gv_dsGroupMember.Tables[0].Rows.Add(dr8);
											globalModule.gv_dsGroupMember.Tables[0].AcceptChanges();
										}
										l++;
									}
								}
								flag = this.mv_bAdmin;
								if (flag)
								{
									this.Close();
								}
								else
								{
									flag = this.mv_bSuccess;
									if (flag)
									{
										TreeNode sv_oNode = new TreeNode(sv_sUserName);
										TreeNode treeNode = sv_oNode;
										treeNode.Tag = "LEAFUSER#";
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
										this.txtUserName.Text = "";
										this.txtFullName.Text = "";
										this.txtDepart.Text = "";
										this.txtDesc.Text = "";
										this.txtUserName.Focus();
									}
								}
							}
							else
							{
								MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Đã tồn tại ", Interaction.IIf(this.mv_bAdmin, " quản trị", " người dùng")), " có UserName như vậy")), globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.txtUserName.Focus();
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

		// Token: 0x06000A5E RID: 2654 RVA: 0x00072238 File Offset: 0x00070638
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00072244 File Offset: 0x00070644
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

		// Token: 0x06000A60 RID: 2656 RVA: 0x000722A4 File Offset: 0x000706A4
		private void cmdRemoveMember_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.lstGroupList.Items.Count > 0 && !Information.IsNothing(RuntimeHelpers.GetObjectValue(this.lstGroupList.SelectedItem));
				if (flag)
				{
					int mv_GroupID = Conversions.ToInteger(this.lstGroupList.SelectedItem.ToString().Substring(0, this.lstGroupList.SelectedItem.ToString().IndexOf("#")));
					clsUser objUser = new clsUser();
					this.lstGroupList.Items.RemoveAt(this.lstGroupList.SelectedIndex);
					this.cmdRemoveGroup.Enabled = (this.lstGroupList.Items.Count > 0);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00072384 File Offset: 0x00070784
		private void cmdAddGroup_Click(object sender, EventArgs e)
		{
			SelectGroup SU = new SelectGroup();
			SU.CurrGroupList = this.CurrGroupList;
			SU.ShowDialog();
			bool flag = !SU.bCancel;
			checked
			{
				if (flag)
				{
					this.CurrGroupList += SU.NewCurrGL;
					string[] arrUL = SU.NewCurrGL.Split(new char[]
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
							this.lstGroupList.Items.Add(arrUL[i]);
						}
						i++;
					}
				}
			}
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0007243C File Offset: 0x0007083C
		private void cmdAddDelegate_Click(object sender, EventArgs e)
		{
			SelectUser SU = new SelectUser("Main User: " + this.mv_sUserName);
			this.CurrDelegateList = this.CurrDelegateList + "," + this.mv_sUserName;
			SU.CurrUserList = this.CurrDelegateList;
			SU.ShowDialog();
			bool flag = !SU.bCancel;
			checked
			{
				if (flag)
				{
					this.CurrDelegateList += SU.NewCurrUL;
					this.CurrDelegateList = this.CurrDelegateList + "," + this.mv_sUserName;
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
							this.lstDelegate.Items.Add(arrUL[i]);
						}
						i++;
					}
				}
			}
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0007253C File Offset: 0x0007093C
		private void cmdRemoveDelegate_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.lstDelegate.Items.Count > 0 && !Information.IsNothing(RuntimeHelpers.GetObjectValue(this.lstDelegate.SelectedItem));
				if (flag)
				{
					this.lstDelegate.Items.RemoveAt(this.lstDelegate.SelectedIndex);
					this.cmdRemoveDelegate.Enabled = (this.lstDelegate.Items.Count > 0);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000470 RID: 1136
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000471 RID: 1137
		private globalModule.Status mv_iStatus;

		// Token: 0x04000472 RID: 1138
		private bool mv_bSuccess;

		// Token: 0x04000473 RID: 1139
		private string mv_sUserName;

		// Token: 0x04000474 RID: 1140
		public string CurrGroupList;

		// Token: 0x04000475 RID: 1141
		public string CurrDelegateList;

		// Token: 0x04000476 RID: 1142
		public string NewGroupList;

		// Token: 0x04000477 RID: 1143
		[AccessedThroughProperty("TabControl1")]
		private TabControl _TabControl1;

		// Token: 0x04000478 RID: 1144
		[AccessedThroughProperty("TabPage1")]
		private TabPage _TabPage1;

		// Token: 0x04000479 RID: 1145
		[AccessedThroughProperty("TabPage2")]
		private TabPage _TabPage2;

		// Token: 0x0400047A RID: 1146
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x0400047B RID: 1147
		[AccessedThroughProperty("cmdCreate")]
		private Button _cmdCreate;

		// Token: 0x0400047C RID: 1148
		[AccessedThroughProperty("cmdRemoveGroup")]
		private Button _cmdRemoveGroup;

		// Token: 0x0400047D RID: 1149
		[AccessedThroughProperty("cmdAddGroup")]
		private Button _cmdAddGroup;

		// Token: 0x0400047E RID: 1150
		[AccessedThroughProperty("lstGroupList")]
		private ListBox _lstGroupList;

		// Token: 0x0400047F RID: 1151
		[AccessedThroughProperty("lblName")]
		private Label _lblName;

		// Token: 0x04000480 RID: 1152
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000481 RID: 1153
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x04000482 RID: 1154
		[AccessedThroughProperty("TabPage3")]
		private TabPage _TabPage3;

		// Token: 0x04000483 RID: 1155
		[AccessedThroughProperty("cmdRemoveDelegate")]
		private Button _cmdRemoveDelegate;

		// Token: 0x04000484 RID: 1156
		[AccessedThroughProperty("cmdAddDelegate")]
		private Button _cmdAddDelegate;

		// Token: 0x04000485 RID: 1157
		[AccessedThroughProperty("lstDelegate")]
		private ListBox _lstDelegate;

		// Token: 0x04000486 RID: 1158
		public bool mv_bAdmin;

		// Token: 0x04000488 RID: 1160
		[AccessedThroughProperty("grbInfor")]
		private GroupBox _grbInfor;

		// Token: 0x04000489 RID: 1161
		[AccessedThroughProperty("txtDepart")]
		private TextBox _txtDepart;

		// Token: 0x0400048A RID: 1162
		[AccessedThroughProperty("txtDesc")]
		private TextBox _txtDesc;

		// Token: 0x0400048B RID: 1163
		[AccessedThroughProperty("txtFullName")]
		private TextBox _txtFullName;

		// Token: 0x0400048C RID: 1164
		[AccessedThroughProperty("txtUserName")]
		private TextBox _txtUserName;

		// Token: 0x0400048D RID: 1165
		[AccessedThroughProperty("lblMoTa")]
		private Label _lblMoTa;

		// Token: 0x0400048E RID: 1166
		[AccessedThroughProperty("lblDonVi")]
		private Label _lblDonVi;

		// Token: 0x0400048F RID: 1167
		[AccessedThroughProperty("lblTenNguoiDung")]
		private Label _lblTenNguoiDung;

		// Token: 0x04000490 RID: 1168
		[AccessedThroughProperty("lblTenDangNhap")]
		private Label _lblTenDangNhap;
	}
}
