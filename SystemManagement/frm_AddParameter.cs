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
	// Token: 0x02000016 RID: 22
	public partial class frm_AddParameter : Form
	{
		// Token: 0x0600012C RID: 300 RVA: 0x0000D98C File Offset: 0x0000BD8C
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_AddParameter.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_AddParameter.__ENCList.Count == frm_AddParameter.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_AddParameter.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_AddParameter.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_AddParameter.__ENCList[num] = frm_AddParameter.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_AddParameter.__ENCList.RemoveRange(num, frm_AddParameter.__ENCList.Count - num);
						frm_AddParameter.__ENCList.Capacity = frm_AddParameter.__ENCList.Count;
					}
					frm_AddParameter.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x0600012D RID: 301 RVA: 0x0000DA9C File Offset: 0x0000BE9C
		public frm_AddParameter(string pv_sTitle)
		{
			base.Load += this.frm_AddParameter_Load;
			base.KeyDown += this.frm_AddParameter_KeyDown;
			base.KeyPress += this._KeyPress;
			frm_AddParameter.__ENCAddToList(this);
			this.mv_bSuccess = false;
			this.mv_sParamName = "UnKnown";
			this.InitializeComponent();
			this.Text = pv_sTitle;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000DB54 File Offset: 0x0000BF54
		// (set) Token: 0x06000130 RID: 304 RVA: 0x0000DB6C File Offset: 0x0000BF6C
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000DB78 File Offset: 0x0000BF78
		// (set) Token: 0x06000132 RID: 306 RVA: 0x0000DB90 File Offset: 0x0000BF90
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000DB9C File Offset: 0x0000BF9C
		// (set) Token: 0x06000134 RID: 308 RVA: 0x0000DBB4 File Offset: 0x0000BFB4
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000DBC0 File Offset: 0x0000BFC0
		// (set) Token: 0x06000136 RID: 310 RVA: 0x0000DBD8 File Offset: 0x0000BFD8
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000DBE4 File Offset: 0x0000BFE4
		// (set) Token: 0x06000138 RID: 312 RVA: 0x0000DBFC File Offset: 0x0000BFFC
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000DC08 File Offset: 0x0000C008
		// (set) Token: 0x0600013A RID: 314 RVA: 0x0000DC20 File Offset: 0x0000C020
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600013B RID: 315 RVA: 0x0000DC2C File Offset: 0x0000C02C
		// (set) Token: 0x0600013C RID: 316 RVA: 0x0000DC44 File Offset: 0x0000C044
		internal virtual TextBox txtParamValue
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtParamValue;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtParamValue = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600013D RID: 317 RVA: 0x0000DC50 File Offset: 0x0000C050
		// (set) Token: 0x0600013E RID: 318 RVA: 0x0000DC68 File Offset: 0x0000C068
		internal virtual TextBox txtParamName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtParamName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtParamName = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600013F RID: 319 RVA: 0x0000DC74 File Offset: 0x0000C074
		// (set) Token: 0x06000140 RID: 320 RVA: 0x0000DC8C File Offset: 0x0000C08C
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000DCEC File Offset: 0x0000C0EC
		// (set) Token: 0x06000142 RID: 322 RVA: 0x0000DD04 File Offset: 0x0000C104
		internal virtual ComboBox cboParamType
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cboParamType;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._cboParamType = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000DD10 File Offset: 0x0000C110
		// (set) Token: 0x06000144 RID: 324 RVA: 0x0000DD28 File Offset: 0x0000C128
		internal virtual TextBox txt_ID
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txt_ID;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txt_ID = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000DD34 File Offset: 0x0000C134
		// (set) Token: 0x06000146 RID: 326 RVA: 0x0000DD4C File Offset: 0x0000C14C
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

		// Token: 0x06000148 RID: 328 RVA: 0x0000E738 File Offset: 0x0000CB38
		private void frm_AddParameter_Load(object sender, EventArgs e)
		{
			try
			{
				this.cboParamType.SelectedIndex = 0;
				globalModule.Status status = this.mv_iStatus;
				bool flag = status == globalModule.Status.Update;
				if (flag)
				{
					this.GetDataForUpdate();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000E794 File Offset: 0x0000CB94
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

		// Token: 0x0600014A RID: 330 RVA: 0x0000E7E4 File Offset: 0x0000CBE4
		private void GetDataForUpdate()
		{
			cls_Parameter sv_oclsParam = new cls_Parameter();
			DataSet sv_DS = new DataSet();
			try
			{
				sv_DS = sv_oclsParam.dsGetParamInfor(this.mv_sParamName);
				bool flag = sv_DS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					this.txtParamName.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["sName"]);
					this.txtParamValue.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["sValue"]);
					this.cboParamType.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["sDataType"]);
					this.txtDesc.Text = Conversions.ToString(sv_DS.Tables[0].Rows[0]["sDesc"]);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000E918 File Offset: 0x0000CD18
		public bool mf_bCheckValidData()
		{
			bool mf_bCheckValidData;
			try
			{
				bool flag = this.txtParamName.Text.Trim().Equals(string.Empty);
				if (flag)
				{
					MessageBox.Show("Bạn phải nhập tên tham số", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.txtParamName.Focus();
					mf_bCheckValidData = false;
				}
				else
				{
					flag = this.txtParamValue.Text.Trim().Equals(string.Empty);
					if (flag)
					{
						MessageBox.Show("Bạn phải nhập giá trị tham số", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.txtParamValue.Focus();
						mf_bCheckValidData = false;
					}
					else
					{
						mf_bCheckValidData = true;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi cần gặp người lập trình" + ex.Message, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				mf_bCheckValidData = false;
			}
			return mf_bCheckValidData;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000E9FC File Offset: 0x0000CDFC
		private void cmdSave_Click(object sender, EventArgs e)
		{
			cls_Parameter sv_oclsParam = new cls_Parameter();
			string sv_sName = "";
			try
			{
				bool flag = this.mf_bCheckValidData();
				if (flag)
				{
					sv_sName = globalModule.ValidData(this.txtParamName.Text);
					string sv_sValue = globalModule.ValidData(this.txtParamValue.Text);
					string sv_sDataType = globalModule.ValidData(this.cboParamType.Text);
					string sv_sDesc = globalModule.ValidData(this.txtDesc.Text);
					switch (this.mv_iStatus)
					{
					case globalModule.Status.Update:
					{
						flag = !this.mv_sParamName.Trim().ToUpper().Equals(sv_sName.Trim().ToUpper());
						bool flag2;
						if (flag)
						{
							flag2 = sv_oclsParam.bIsexited(sv_sName, globalModule.gv_sBranchID);
							if (flag2)
							{
								MessageBox.Show("Đã tồn tại tham số có tên: " + sv_sName, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.txtParamName.Focus();
								this.mv_bSuccess = false;
								break;
							}
						}
						flag2 = sv_oclsParam.bAddNew(-1, globalModule.gv_sBranchID, sv_sName, sv_sValue, sv_sDataType, sv_sDesc, globalModule.gv_intCurrMonth, globalModule.gv_intCurrYear, (int)this.mv_iStatus, this.mv_sParamName.ToUpper());
						if (flag2)
						{
							this.mv_bSuccess = true;
							try
							{
								foreach (object obj in globalModule.gv_dsParam.Tables[0].Rows)
								{
									DataRow sv_oDR = (DataRow)obj;
									flag2 = sv_oDR["sName"].ToString().Trim().ToUpper().Equals(this.mv_sParamName.ToUpper());
									if (flag2)
									{
										DataRow dataRow = sv_oDR;
										dataRow["sName"] = sv_sName;
										dataRow["sValue"] = sv_sValue;
										dataRow["sDataType"] = sv_sDataType;
										dataRow["sDesc"] = sv_sDesc;
										break;
									}
								}
							}
							finally
							{
								IEnumerator enumerator;
								flag2 = (enumerator is IDisposable);
								if (flag2)
								{
									(enumerator as IDisposable).Dispose();
								}
							}
							globalModule.gv_dsParam.Tables[0].AcceptChanges();
							this.mv_sParamName = sv_sName;
							this.Close();
						}
						else
						{
							this.mv_bSuccess = false;
						}
						break;
					}
					case globalModule.Status.Insert:
					{
						bool flag2 = sv_oclsParam.bIsexited(sv_sName, globalModule.gv_sBranchID);
						if (flag2)
						{
							MessageBox.Show("Đã tồn tại tham số có tên: " + sv_sName, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							this.txtParamName.Focus();
							this.mv_bSuccess = false;
						}
						else
						{
							flag2 = sv_oclsParam.bAddNew(-1, globalModule.gv_sBranchID, sv_sName, sv_sValue, sv_sDataType, sv_sDesc, globalModule.gv_intCurrMonth, globalModule.gv_intCurrYear, (int)this.mv_iStatus, "OPTIONAL");
							if (flag2)
							{
								this.mv_bSuccess = true;
								DataRow sv_oDR2 = globalModule.gv_dsParam.Tables[0].NewRow();
								DataRow dataRow2 = sv_oDR2;
								dataRow2["sName"] = sv_sName;
								dataRow2["sValue"] = sv_sValue;
								dataRow2["sDataType"] = sv_sDataType;
								dataRow2["iMonth"] = globalModule.gv_intCurrMonth;
								dataRow2["iYear"] = globalModule.gv_intCurrYear;
								dataRow2["sDesc"] = sv_sDesc;
								globalModule.gv_dsParam.Tables[0].Rows.Add(sv_oDR2);
								globalModule.gv_dsParam.Tables[0].AcceptChanges();
								this.mv_sParamName = sv_sName;
								flag2 = this.mv_bSuccess;
								if (flag2)
								{
									TreeNode sv_oNode = new TreeNode(this.mv_sParamName);
									TreeNode treeNode = sv_oNode;
									treeNode.Tag = "NODEPARAM";
									treeNode.SelectedImageIndex = 9;
									treeNode.ImageIndex = 9;
									treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
									globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.Nodes.Add(sv_oNode);
									globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.ExpandAll();
								}
								flag2 = globalModule.gv_bCloseFormAfterDML;
								if (flag2)
								{
									this.Close();
								}
								else
								{
									this.txtParamName.Text = "";
									this.txtParamValue.Text = "";
									this.txtDesc.Text = "";
									this.txtParamName.Focus();
								}
							}
							else
							{
								MessageBox.Show("Đã tồn tại tham số có tên: " + sv_sName, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.txtParamName.Focus();
								this.mv_bSuccess = false;
							}
						}
						break;
					}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.mv_bSuccess = false;
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000EF20 File Offset: 0x0000D320
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000EF2C File Offset: 0x0000D32C
		private void frm_AddParameter_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x04000074 RID: 116
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000075 RID: 117
		public globalModule.Status mv_iStatus;

		// Token: 0x04000076 RID: 118
		public bool mv_bSuccess;

		// Token: 0x04000077 RID: 119
		public string mv_sParamName;

		// Token: 0x04000078 RID: 120
		public int mv_intID;

		// Token: 0x0400007A RID: 122
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x0400007B RID: 123
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x0400007C RID: 124
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400007D RID: 125
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x0400007E RID: 126
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x0400007F RID: 127
		[AccessedThroughProperty("txtDesc")]
		private TextBox _txtDesc;

		// Token: 0x04000080 RID: 128
		[AccessedThroughProperty("txtParamValue")]
		private TextBox _txtParamValue;

		// Token: 0x04000081 RID: 129
		[AccessedThroughProperty("txtParamName")]
		private TextBox _txtParamName;

		// Token: 0x04000082 RID: 130
		[AccessedThroughProperty("cmdSave")]
		private Button _cmdSave;

		// Token: 0x04000083 RID: 131
		[AccessedThroughProperty("cboParamType")]
		private ComboBox _cboParamType;

		// Token: 0x04000084 RID: 132
		[AccessedThroughProperty("txt_ID")]
		private TextBox _txt_ID;

		// Token: 0x04000085 RID: 133
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;
	}
}
