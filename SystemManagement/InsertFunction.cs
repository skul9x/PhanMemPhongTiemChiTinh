using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200002B RID: 43
	public partial class InsertFunction : Form
	{
		// Token: 0x0600096D RID: 2413 RVA: 0x0006A644 File Offset: 0x00068A44
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = InsertFunction.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = InsertFunction.__ENCList.Count == InsertFunction.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = InsertFunction.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = InsertFunction.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									InsertFunction.__ENCList[num] = InsertFunction.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						InsertFunction.__ENCList.RemoveRange(num, InsertFunction.__ENCList.Count - num);
						InsertFunction.__ENCList.Capacity = InsertFunction.__ENCList.Count;
					}
					InsertFunction.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x0600096E RID: 2414 RVA: 0x0006A754 File Offset: 0x00068B54
		public InsertFunction()
		{
			base.KeyPress += this._KeyPress;
			base.Load += this.InsertFunction_Load;
			base.KeyDown += this.InsertFunction_KeyDown;
			InsertFunction.__ENCAddToList(this);
			this.mv_iStatus = 1;
			this.mv_bSuccess = false;
			this.mv_iID = 0;
			this.mv_sOldFunctionName = "";
			this.mv_bEnable = false;
			this.InitializeComponent();
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0006A7DC File Offset: 0x00068BDC
		public InsertFunction(string pv_sTitle)
		{
			base.KeyPress += this._KeyPress;
			base.Load += this.InsertFunction_Load;
			base.KeyDown += this.InsertFunction_KeyDown;
			InsertFunction.__ENCAddToList(this);
			this.mv_iStatus = 1;
			this.mv_bSuccess = false;
			this.mv_iID = 0;
			this.mv_sOldFunctionName = "";
			this.mv_bEnable = false;
			this.InitializeComponent();
			this.Text = pv_sTitle;
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x0006A8A8 File Offset: 0x00068CA8
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x0006A8C0 File Offset: 0x00068CC0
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

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x0006A8CC File Offset: 0x00068CCC
		// (set) Token: 0x06000974 RID: 2420 RVA: 0x0006A8E4 File Offset: 0x00068CE4
		internal virtual Button cmdSave
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdSave;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdSave_Click);
				bool flag = this._cmdSave != null;
				if (flag)
				{
					this._cmdSave.Click -= value2;
				}
				this._cmdSave = value;
				flag = (this._cmdSave != null);
				if (flag)
				{
					this._cmdSave.Click += value2;
				}
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x0006A944 File Offset: 0x00068D44
		// (set) Token: 0x06000976 RID: 2422 RVA: 0x0006A95C File Offset: 0x00068D5C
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

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x0006A968 File Offset: 0x00068D68
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x0006A980 File Offset: 0x00068D80
		internal virtual TextBox txtDllName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtDllName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtDllName = value;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x0006A98C File Offset: 0x00068D8C
		// (set) Token: 0x0600097A RID: 2426 RVA: 0x0006A9A4 File Offset: 0x00068DA4
		internal virtual CheckBox chkEnable
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkEnable;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkEnable = value;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x0006A9B0 File Offset: 0x00068DB0
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x0006A9C8 File Offset: 0x00068DC8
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

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x0006A9D4 File Offset: 0x00068DD4
		// (set) Token: 0x0600097E RID: 2430 RVA: 0x0006A9EC File Offset: 0x00068DEC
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

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x0006A9F8 File Offset: 0x00068DF8
		// (set) Token: 0x06000980 RID: 2432 RVA: 0x0006AA10 File Offset: 0x00068E10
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

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x0006AA1C File Offset: 0x00068E1C
		// (set) Token: 0x06000982 RID: 2434 RVA: 0x0006AA34 File Offset: 0x00068E34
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

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x0006AA40 File Offset: 0x00068E40
		// (set) Token: 0x06000984 RID: 2436 RVA: 0x0006AA58 File Offset: 0x00068E58
		internal virtual TextBox txtFunctionName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFunctionName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFunctionName = value;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x0006AA64 File Offset: 0x00068E64
		// (set) Token: 0x06000986 RID: 2438 RVA: 0x0006AA7C File Offset: 0x00068E7C
		internal virtual ComboBox CboForms
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CboForms;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = new KeyEventHandler(this.CboForms_KeyDown);
				bool flag = this._CboForms != null;
				if (flag)
				{
					this._CboForms.KeyDown -= value2;
				}
				this._CboForms = value;
				flag = (this._CboForms != null);
				if (flag)
				{
					this._CboForms.KeyDown += value2;
				}
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x0006AADC File Offset: 0x00068EDC
		// (set) Token: 0x06000988 RID: 2440 RVA: 0x0006AAF4 File Offset: 0x00068EF4
		internal virtual Button cmdGetFuntion
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdGetFuntion;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdGetFuntion_Click);
				bool flag = this._cmdGetFuntion != null;
				if (flag)
				{
					this._cmdGetFuntion.Click -= value2;
				}
				this._cmdGetFuntion = value;
				flag = (this._cmdGetFuntion != null);
				if (flag)
				{
					this._cmdGetFuntion.Click += value2;
				}
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0006AB54 File Offset: 0x00068F54
		// (set) Token: 0x0600098A RID: 2442 RVA: 0x0006AB6C File Offset: 0x00068F6C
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
				this._cmdClose = value;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0006B5B0 File Offset: 0x000699B0
		// (set) Token: 0x0600098D RID: 2445 RVA: 0x0006B5C8 File Offset: 0x000699C8
		public string ps_FunctionName
		{
			get
			{
				return this.mv_sFunctionName;
			}
			set
			{
				this.mv_sFunctionName = value;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x0006B5D4 File Offset: 0x000699D4
		// (set) Token: 0x0600098F RID: 2447 RVA: 0x0006B5EC File Offset: 0x000699EC
		public int ps_iID
		{
			get
			{
				return this.mv_iID;
			}
			set
			{
				this.mv_iID = value;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0006B5F8 File Offset: 0x000699F8
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x0006B610 File Offset: 0x00069A10
		public int ps_iStatus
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

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0006B61C File Offset: 0x00069A1C
		// (set) Token: 0x06000993 RID: 2451 RVA: 0x0006B634 File Offset: 0x00069A34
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

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0006B640 File Offset: 0x00069A40
		// (set) Token: 0x06000995 RID: 2453 RVA: 0x0006B658 File Offset: 0x00069A58
		public bool pb_Enable
		{
			get
			{
				return this.mv_bEnable;
			}
			set
			{
				this.mv_bEnable = value;
			}
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x0006B664 File Offset: 0x00069A64
		private void InsertFunction_Load(object sender, EventArgs e)
		{
			try
			{
				switch (this.mv_iStatus)
				{
				case 0:
					this.GetDataForUpdate();
					break;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0006B6BC File Offset: 0x00069ABC
		private void cmdBuild_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0006B6C8 File Offset: 0x00069AC8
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

		// Token: 0x06000999 RID: 2457 RVA: 0x0006B718 File Offset: 0x00069B18
		private void GetDataForUpdate()
		{
			clsFunction clsFunction = new clsFunction();
			DataSet sv_DS = new DataSet();
			try
			{
				this.mv_sOldFunctionName = this.mv_sFunctionName;
				sv_DS = clsFunction.dsGetFunctionInfor(this.mv_iID);
				bool flag = sv_DS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					this.txtFunctionName.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["sFunctionName"]);
					this.txtDllName.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["sDLLName"]);
					this.CboForms.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["sFormName"]);
					this.txtDesc.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["sDesc"]);
					this.chkEnable.Checked = Conversions.ToBoolean(Interaction.IIf(Operators.ConditionalCompareObjectEqual(sv_DS.Tables[0].Rows[0]["bEnable"], 0, false), false, true));
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0006B8B4 File Offset: 0x00069CB4
		private void cmdSave_Click(object sender, EventArgs e)
		{
			clsFunction sv_oMenu = new clsFunction();
			try
			{
				string sv_sFunctionName = this.txtFunctionName.Text.Trim().Replace("'", "''");
				string sv_sDLLName = this.txtDllName.Text.Trim().Replace("'", "''");
				string sv_sFormName = this.CboForms.Text.Trim().Replace("'", "''");
				string sv_sDesc = this.txtDesc.Text.Trim().Replace("'", "''");
				bool sv_bEnable = this.chkEnable.Checked;
				this.mv_sFunctionName = sv_sFunctionName;
				bool flag = !this.mf_bCheckData();
				if (!flag)
				{
					flag = this.mv_sOldFunctionName.Trim().Equals(string.Empty);
					bool sv_bChangeName;
					if (!flag)
					{
						flag = this.mv_sOldFunctionName.Trim().ToUpper().Equals(this.mv_sFunctionName.Trim().ToUpper());
						sv_bChangeName = !flag;
					}
					flag = sv_oMenu.bAddNew(globalModule.gv_sBranchID, this.mv_iID, sv_sFunctionName, sv_sDLLName, sv_sFormName, sv_sDLLName + "." + sv_sFormName, sv_bEnable, sv_sDesc, sv_bChangeName, this.mv_iStatus);
					if (flag)
					{
						this.mv_bSuccess = true;
						this.mv_bEnable = sv_bEnable;
						switch (this.mv_iStatus)
						{
						case 0:
							foreach (DataRow sv_oDR in globalModule.gv_dsFunction.Tables[0].Select("PK_iID =" + Conversions.ToString(this.mv_iID)))
							{
								DataRow dataRow = sv_oDR;
								dataRow["sFunctionName"] = sv_sFunctionName;
								dataRow["sDLLName"] = sv_sDLLName;
								dataRow["sFormName"] = sv_sFormName;
								dataRow["sAssemblyName"] = sv_sDLLName + "." + sv_sFormName;
								dataRow["sDesc"] = sv_sDesc;
								dataRow["bEnable"] = sv_bEnable;
							}
							foreach (DataRow sv_oDR in globalModule.gv_dsRole.Tables[0].Select("FK_iFunctionID=" + Conversions.ToString(this.mv_iID)))
							{
								DataRow dataRow2 = sv_oDR;
								dataRow2["sFunctionName"] = sv_sFunctionName;
								dataRow2["sDLLName"] = sv_sDLLName;
								dataRow2["sFormName"] = sv_sFormName;
								dataRow2["sDesc"] = sv_sDesc;
								dataRow2["bEnable"] = sv_bEnable;
							}
							globalModule.gv_dsFunction.Tables[0].AcceptChanges();
							globalModule.gv_dsRole.Tables[0].AcceptChanges();
							flag = globalModule.gv_bAnnounceAfterUpdatingSuccessfully;
							if (flag)
							{
								MessageBox.Show(Interaction.IIf(this.mv_iStatus == 1, "Thêm mới chức năng thành công!", "Cập nhật chức năng thành công").ToString(), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
							this.Close();
							break;
						case 1:
						{
							this.mv_iID = sv_oMenu.GetBiggestID();
							DataRow sv_oDR2 = globalModule.gv_dsFunction.Tables[0].NewRow();
							DataRow dataRow3 = sv_oDR2;
							dataRow3["PK_iID"] = this.mv_iID;
							dataRow3["sFunctionName"] = sv_sFunctionName;
							dataRow3["sDLLName"] = sv_sDLLName;
							dataRow3["sFormName"] = sv_sFormName;
							dataRow3["sAssemblyName"] = sv_sDLLName + "." + sv_sFormName;
							dataRow3["sDesc"] = sv_sDesc;
							dataRow3["bEnable"] = sv_bEnable;
							globalModule.gv_dsFunction.Tables[0].Rows.Add(sv_oDR2);
							globalModule.gv_dsFunction.Tables[0].AcceptChanges();
							flag = globalModule.gv_bAnnounceAfterInsertingSuccessfully;
							if (flag)
							{
								MessageBox.Show(Interaction.IIf(this.mv_iStatus == 1, "Thêm mới chức năng thành công!", "Cập nhật chức năng thành công").ToString(), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
							flag = globalModule.gv_bCloseFormAfterDML;
							if (flag)
							{
								this.Close();
							}
							flag = this.mv_bSuccess;
							if (flag)
							{
								TreeNode sv_oNode = new TreeNode(this.mv_sFunctionName);
								TreeNode treeNode = sv_oNode;
								treeNode.Tag = "LEAFFUNCTIONS#" + Conversions.ToString(this.mv_iID);
								treeNode.SelectedImageIndex = 4;
								treeNode.ImageIndex = 4;
								treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
								globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.Nodes.Add(sv_oNode);
								globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.ExpandAll();
							}
							this.txtFunctionName.Text = "";
							this.CboForms.Text = "";
							this.txtDesc.Text = "";
							this.txtFunctionName.Focus();
							break;
						}
						}
					}
					else
					{
						MessageBox.Show("Đã tồn tại chức năng có tên:" + sv_sFunctionName, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.txtFunctionName.Focus();
						this.mv_bSuccess = false;
					}
				}
			}
			catch (Exception ex)
			{
				this.mv_bSuccess = false;
			}
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0006BE88 File Offset: 0x0006A288
		private bool mf_bCheckData()
		{
			bool mf_bCheckData;
			switch (this.mv_iStatus)
			{
			case 0:
				mf_bCheckData = true;
				break;
			case 1:
			{
				bool flag = Operators.CompareString(this.txtFunctionName.Text.Trim(), "", false) == 0;
				if (flag)
				{
					MessageBox.Show("Bạn phải nhập tên chức năng", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.txtFunctionName.Focus();
					mf_bCheckData = false;
				}
				else
				{
					flag = (Operators.CompareString(this.txtDllName.Text.Trim(), "", false) == 0);
					if (flag)
					{
						MessageBox.Show("Bạn phải nhập tên phân hệ", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.txtDllName.Focus();
						mf_bCheckData = false;
					}
					else
					{
						flag = (Operators.CompareString(this.CboForms.Text.Trim(), "", false) == 0);
						if (flag)
						{
							MessageBox.Show("Bạn phải nhập tên hàm", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							this.CboForms.Focus();
							mf_bCheckData = false;
						}
						else
						{
							mf_bCheckData = true;
						}
					}
				}
				break;
			}
			}
			return mf_bCheckData;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0006BF9C File Offset: 0x0006A39C
		private void InsertFunction_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x0600099D RID: 2461 RVA: 0x0006BFFC File Offset: 0x0006A3FC
		private void GetAllFrmOfAssembly(Assembly ASS)
		{
			this.CboForms.Items.Clear();
			checked
			{
				try
				{
					Type[] types = ASS.GetTypes();
					int i = 0;
					while (i < types.Length)
					{
						Type t = types[i];
						bool flag = !Information.IsDBNull(t.BaseType) & t.BaseType != null;
						if (Operators.CompareString(t.BaseType.FullName.ToUpper(), "VietBaIT.CommonLibrary.BaseForm".ToUpper(), false) == 0 || t.GetType().FullName.Equals(new Form().GetType().FullName))
						{
							goto IL_A4;
						}
						if (Operators.CompareString(t.BaseType.FullName.ToUpper(), "SYSTEM.WINDOWS.FORMS.FORM", false) == 0)
						{
							goto IL_A4;
						}
						if (t.GetType().BaseType.BaseType.FullName.Equals(new Form().GetType().FullName))
						{
							goto IL_D4;
						}
						bool flag2 = false;
						IL_D5:
						bool flag3 = flag && flag2;
						if (flag3)
						{
							this.CboForms.Items.Add(t.Name);
						}
						i++;
						continue;
						IL_D4:
						flag2 = true;
						goto IL_D5;
						IL_A4:
						goto IL_D4;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0006C138 File Offset: 0x0006A538
		private void cmdGetFuntion_Click(object sender, EventArgs e)
		{
			OpenFileDialog openDlg = new OpenFileDialog();
			try
			{
				openDlg.Filter = "DLL|*.DLL";
				bool flag = openDlg.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					string s = openDlg.FileName.Substring(checked(openDlg.FileName.LastIndexOf("\\") + 1));
					this.txtDllName.Text = s.ToUpper().Replace(".DLL", "").Trim();
					Assembly Ass = Assembly.LoadFrom(openDlg.FileName);
					this.GetAllFrmOfAssembly(Ass);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0006C1E4 File Offset: 0x0006A5E4
		private void CboForms_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				bool flag = e.KeyCode == Keys.Return;
				if (flag)
				{
					this.cmdSave.Focus();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000420 RID: 1056
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000421 RID: 1057
		private int mv_iStatus;

		// Token: 0x04000422 RID: 1058
		private bool mv_bSuccess;

		// Token: 0x04000423 RID: 1059
		private int mv_iID;

		// Token: 0x04000424 RID: 1060
		private string mv_sFunctionName;

		// Token: 0x04000425 RID: 1061
		private string mv_sOldFunctionName;

		// Token: 0x04000426 RID: 1062
		private bool mv_bEnable;

		// Token: 0x04000428 RID: 1064
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000429 RID: 1065
		[AccessedThroughProperty("cmdSave")]
		private Button _cmdSave;

		// Token: 0x0400042A RID: 1066
		[AccessedThroughProperty("txtDesc")]
		private TextBox _txtDesc;

		// Token: 0x0400042B RID: 1067
		[AccessedThroughProperty("txtDllName")]
		private TextBox _txtDllName;

		// Token: 0x0400042C RID: 1068
		[AccessedThroughProperty("chkEnable")]
		private CheckBox _chkEnable;

		// Token: 0x0400042D RID: 1069
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x0400042E RID: 1070
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x0400042F RID: 1071
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x04000430 RID: 1072
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000431 RID: 1073
		[AccessedThroughProperty("txtFunctionName")]
		private TextBox _txtFunctionName;

		// Token: 0x04000432 RID: 1074
		[AccessedThroughProperty("CboForms")]
		private ComboBox _CboForms;

		// Token: 0x04000433 RID: 1075
		[AccessedThroughProperty("cmdGetFuntion")]
		private Button _cmdGetFuntion;

		// Token: 0x04000434 RID: 1076
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;
	}
}
