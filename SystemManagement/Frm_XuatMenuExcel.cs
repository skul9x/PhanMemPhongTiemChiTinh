using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000023 RID: 35
	public partial class Frm_XuatMenuExcel : Form
	{
		// Token: 0x06000554 RID: 1364 RVA: 0x00035D04 File Offset: 0x00034104
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = Frm_XuatMenuExcel.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = Frm_XuatMenuExcel.__ENCList.Count == Frm_XuatMenuExcel.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = Frm_XuatMenuExcel.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = Frm_XuatMenuExcel.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									Frm_XuatMenuExcel.__ENCList[num] = Frm_XuatMenuExcel.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						Frm_XuatMenuExcel.__ENCList.RemoveRange(num, Frm_XuatMenuExcel.__ENCList.Count - num);
						Frm_XuatMenuExcel.__ENCList.Capacity = Frm_XuatMenuExcel.__ENCList.Count;
					}
					Frm_XuatMenuExcel.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x06000555 RID: 1365 RVA: 0x00035E14 File Offset: 0x00034214
		public Frm_XuatMenuExcel()
		{
			base.KeyDown += this.Frm_XuatMenuExcel_KeyDown;
			base.Load += this.Form1_Load;
			Frm_XuatMenuExcel.__ENCAddToList(this);
			this.dsQuanTri = new DataSet();
			this.mv_iCurrRow = 0;
			this.mv_bFound = false;
			this.mv_intLevel = 0;
			this.bDangXuatFile = false;
			this.mv_bToolBar = false;
			this.mv_bCancel = true;
			this.mv_sRoleName = string.Empty;
			this.InitializeComponent();
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00035EDC File Offset: 0x000342DC
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00035EF4 File Offset: 0x000342F4
		internal virtual TreeView tvwQT
		{
			[DebuggerNonUserCode]
			get
			{
				return this._tvwQT;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.tvwQT_DoubleClick);
				MouseEventHandler value3 = new MouseEventHandler(this.tvwQT_MouseDown);
				TreeViewEventHandler value4 = new TreeViewEventHandler(this.tvwQT_AfterSelect);
				bool flag = this._tvwQT != null;
				if (flag)
				{
					this._tvwQT.DoubleClick -= value2;
					this._tvwQT.MouseDown -= value3;
					this._tvwQT.AfterSelect -= value4;
				}
				this._tvwQT = value;
				flag = (this._tvwQT != null);
				if (flag)
				{
					this._tvwQT.DoubleClick += value2;
					this._tvwQT.MouseDown += value3;
					this._tvwQT.AfterSelect += value4;
				}
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00035FA4 File Offset: 0x000343A4
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00035FBC File Offset: 0x000343BC
		internal virtual Button cmdExcel
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdExcel;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdExcel_Click);
				bool flag = this._cmdExcel != null;
				if (flag)
				{
					this._cmdExcel.Click -= value2;
				}
				this._cmdExcel = value;
				flag = (this._cmdExcel != null);
				if (flag)
				{
					this._cmdExcel.Click += value2;
				}
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x0003601C File Offset: 0x0003441C
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x00036034 File Offset: 0x00034434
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

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00036094 File Offset: 0x00034494
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x000360AC File Offset: 0x000344AC
		internal virtual CheckBox chkVisible
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkVisible;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.CheckBox1_CheckedChanged);
				bool flag = this._chkVisible != null;
				if (flag)
				{
					this._chkVisible.CheckedChanged -= value2;
				}
				this._chkVisible = value;
				flag = (this._chkVisible != null);
				if (flag)
				{
					this._chkVisible.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0003610C File Offset: 0x0003450C
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x00036124 File Offset: 0x00034524
		internal virtual ProgressBar pgrBar
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pgrBar;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pgrBar = value;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00036130 File Offset: 0x00034530
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x00036148 File Offset: 0x00034548
		internal virtual ImageList imlQuanTri
		{
			[DebuggerNonUserCode]
			get
			{
				return this._imlQuanTri;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._imlQuanTri = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x00036154 File Offset: 0x00034554
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x0003616C File Offset: 0x0003456C
		internal virtual Label lblPercent
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblPercent;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblPercent = value;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00036178 File Offset: 0x00034578
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x00036190 File Offset: 0x00034590
		internal virtual ImageList imgAdminnistration
		{
			[DebuggerNonUserCode]
			get
			{
				return this._imgAdminnistration;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._imgAdminnistration = value;
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00036748 File Offset: 0x00034B48
		private void Form1_Load(object sender, EventArgs e)
		{
			this.tvwQT.ImageList = globalModule.gv_oMainForm.tvwAdminSystem.ImageList;
			this.BuildTreeView();
			bool flag = this.mv_bToolBar;
			if (flag)
			{
				this.cmdExcel.Text = "Chọn";
				this.chkVisible.Visible = false;
				this.pgrBar.Visible = false;
				this.lblPercent.Visible = false;
			}
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x000367BC File Offset: 0x00034BBC
		private void BuildTreeView()
		{
			try
			{
				this.tvwQT.Nodes.Clear();
				NewLateBinding.LateCall(this.tvwQT.Nodes, null, "Add", new object[]
				{
					RuntimeHelpers.GetObjectValue(this.mv_oNode.Clone())
				}, null, null, null, true);
				TreeView tvwQT = this.tvwQT;
				tvwQT.TopNode.ImageIndex = 5;
				tvwQT.TopNode.SelectedImageIndex = 5;
				tvwQT.ImageIndex = 7;
				tvwQT.SelectedImageIndex = 7;
				this.tvwQT.SelectedNode = this.tvwQT.Nodes[0];
				this.tvwQT.Nodes[0].Expand();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000368A0 File Offset: 0x00034CA0
		public void XuatFileExcel()
		{
			this.Excel = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application", ""));
			NewLateBinding.LateSet(this.Excel, null, "Visible", new object[]
			{
				this.chkVisible.Checked
			}, null, null);
			string strAppPath = "C:\\MENU.XLS";
			checked
			{
				try
				{
					this.mv_iCurrRow = 0;
					this.cmdClose.Enabled = false;
					this.pgrBar.Visible = true;
					this.lblPercent.Visible = true;
					this.chkVisible.Enabled = false;
					this.cmdExcel.Enabled = false;
					this.pgrBar.Maximum = globalModule.gv_dsRole.Tables[0].Rows.Count;
					this.pgrBar.Minimum = 0;
					this.pgrBar.Step = 1;
					this.pgrBar.Value = this.pgrBar.Minimum;
					this.bDangXuatFile = true;
					object excel = this.Excel;
					NewLateBinding.LateSet(excel, null, "SheetsInNewWorkbook", new object[]
					{
						1
					}, null, null);
					NewLateBinding.LateCall(NewLateBinding.LateGet(excel, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null, true);
					NewLateBinding.LateCall(NewLateBinding.LateGet(excel, null, "Worksheets", new object[]
					{
						1
					}, null, null, null), null, "Select", new object[0], null, null, null, true);
					bool flag = globalModule.gv_dsRole.Tables[0].Rows.Count > 0;
					if (flag)
					{
						DataRow[] Roots = globalModule.gv_dsRole.Tables[0].Select("FP_sBranchID='" + globalModule.gv_sBranchID + "' and (iParentRole IS NULL OR iParentRole='-2')", "iOrder");
						flag = (Information.UBound(Roots, 1) >= 0);
						if (flag)
						{
							int num = 0;
							int num2 = Information.UBound(Roots, 1);
							int i = num;
							for (;;)
							{
								int num3 = i;
								int num4 = num2;
								if (num3 > num4)
								{
									break;
								}
								flag = Information.IsDBNull(RuntimeHelpers.GetObjectValue(Roots[i]["FK_iFunctionID"]));
								if (!flag)
								{
									flag = (Operators.CompareString(Conversions.ToString(Roots[i]["FK_iFunctionID"]).Trim(), string.Empty, false) == 0);
									if (flag)
									{
									}
								}
								flag = (this.mv_iCurrRow == 0);
								if (flag)
								{
									int num5 = 0;
									int num6 = globalModule.gv_dsRole.Tables[0].Columns.Count - 1;
									int intColumn = num5;
									for (;;)
									{
										int num7 = intColumn;
										num4 = num6;
										if (num7 > num4)
										{
											break;
										}
										NewLateBinding.LateSetComplex(NewLateBinding.LateGet(excel, null, "Cells", new object[]
										{
											1,
											intColumn + 1
										}, null, null, null), null, "Value", new object[]
										{
											globalModule.gv_dsRole.Tables[0].Columns[intColumn].ColumnName.ToString()
										}, null, null, false, true);
										intColumn++;
									}
								}
								this.mv_iCurrRow++;
								ProgressBar pgrBar = this.pgrBar;
								pgrBar.Value++;
								this.lblPercent.Text = ((int)Math.Round((double)(this.pgrBar.Value * 100) / (double)this.pgrBar.Maximum)).ToString() + " %";
								this.lblPercent.Refresh();
								int num8 = 0;
								int num9 = globalModule.gv_dsRole.Tables[0].Columns.Count - 1;
								int intColumnValue = num8;
								for (;;)
								{
									int num10 = intColumnValue;
									num4 = num9;
									if (num10 > num4)
									{
										break;
									}
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(excel, null, "Cells", new object[]
									{
										this.mv_iCurrRow + 2,
										intColumnValue + 1
									}, null, null, null), null, "Value", new object[]
									{
										Roots[i].ItemArray[intColumnValue].ToString()
									}, null, null, false, true);
									intColumnValue++;
								}
								this.DuyetDeQuy_Excel(globalModule.gv_dsRole.Tables[0], ref this.Excel, Conversions.ToString(Roots[i]["iRole"]));
								i++;
							}
							this.pgrBar.Value = this.pgrBar.Maximum;
							this.Text = "Xuất Menu ra file Excel";
							flag = Conversions.ToBoolean(Operators.NotObject(NewLateBinding.LateGet(this.Excel, null, "Visible", new object[0], null, null, null)));
							if (flag)
							{
								NewLateBinding.LateSet(this.Excel, null, "Visible", new object[]
								{
									true
								}, null, null);
							}
						}
					}
					object instance = NewLateBinding.LateGet(excel, null, "ActiveWorkbook", new object[0], null, null, null);
					Type type = null;
					string memberName = "SaveAs";
					object[] array = new object[]
					{
						strAppPath
					};
					object[] arguments = array;
					string[] argumentNames = null;
					Type[] typeArguments = null;
					bool[] array2 = new bool[]
					{
						true
					};
					NewLateBinding.LateCall(instance, type, memberName, arguments, argumentNames, typeArguments, array2, true);
					if (array2[0])
					{
						strAppPath = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
					}
					NewLateBinding.LateCall(NewLateBinding.LateGet(excel, null, "ActiveWorkbook", new object[0], null, null, null), null, "Close", new object[0], null, null, null, true);
					NewLateBinding.LateCall(this.Excel, null, "Quit", new object[0], null, null, null, true);
					this.Excel = null;
					GC.Collect();
					this.bDangXuatFile = false;
					this.cmdClose.Enabled = true;
					this.chkVisible.Enabled = true;
					this.cmdExcel.Enabled = true;
					this.pgrBar.Visible = false;
					this.lblPercent.Visible = false;
				}
				catch (Exception ex)
				{
					NewLateBinding.LateCall(this.Excel, null, "Quit", new object[0], null, null, null, true);
					this.Excel = null;
					GC.Collect();
					this.bDangXuatFile = false;
					this.cmdClose.Enabled = true;
					this.chkVisible.Enabled = true;
					this.cmdExcel.Enabled = true;
					this.pgrBar.Visible = false;
					this.lblPercent.Visible = false;
				}
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00036F60 File Offset: 0x00035360
		public void DuyetDeQuy_Excel(DataTable Table, ref object ex, string Ma_Role)
		{
			DataRow[] Roles = Table.Select(string.Concat(new string[]
			{
				"FP_sBranchID='",
				globalModule.gv_sBranchID,
				"' AND iParentRole='",
				Ma_Role,
				"'"
			}), "iOrder");
			object excel = this.Excel;
			bool flag = Information.UBound(Roles, 1) >= 0;
			checked
			{
				if (flag)
				{
					int num = 0;
					int num2 = Information.UBound(Roles, 1);
					int i = num;
					for (;;)
					{
						int num3 = i;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						bool flag2 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(Roles[i]["FK_iFunctionID"]));
						if (!flag2)
						{
							flag2 = (Operators.CompareString(Conversions.ToString(Roles[i]["FK_iFunctionID"]).Trim(), string.Empty, false) == 0);
							if (flag2)
							{
							}
						}
						this.mv_iCurrRow++;
						ProgressBar pgrBar = this.pgrBar;
						pgrBar.Value++;
						this.lblPercent.Text = ((int)Math.Round((double)(this.pgrBar.Value * 100) / (double)this.pgrBar.Maximum)).ToString() + " %";
						this.lblPercent.Refresh();
						this.mv_intLevel = 0;
						this.intGetlevel(Conversions.ToInteger(Roles[i]["iParentRole"]));
						int num5 = 0;
						int num6 = Table.Columns.Count - 1;
						int intColumnValue = num5;
						for (;;)
						{
							int num7 = intColumnValue;
							num4 = num6;
							if (num7 > num4)
							{
								break;
							}
							flag2 = (intColumnValue == 4 | intColumnValue == 5);
							if (flag2)
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(excel, null, "Cells", new object[]
								{
									this.mv_iCurrRow + 2,
									intColumnValue + 1
								}, null, null, null), null, "Value", new object[]
								{
									this.sGetSpace(this.mv_intLevel) + Roles[i].ItemArray[intColumnValue].ToString()
								}, null, null, false, true);
							}
							else
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(excel, null, "Cells", new object[]
								{
									this.mv_iCurrRow + 2,
									intColumnValue + 1
								}, null, null, null), null, "Value", new object[]
								{
									Roles[i].ItemArray[intColumnValue].ToString()
								}, null, null, false, true);
							}
							intColumnValue++;
						}
						this.DuyetDeQuy_Excel(globalModule.gv_dsRole.Tables[0], ref ex, Conversions.ToString(Roles[i]["iRole"]));
						i++;
					}
				}
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00037230 File Offset: 0x00035630
		private void intGetlevel(int pv_intParentRoleID)
		{
			checked
			{
				this.mv_intLevel++;
				DataRow[] Roles = globalModule.gv_dsRole.Tables[0].Select("iRole='" + Conversions.ToString(pv_intParentRoleID) + "'", "iOrder");
				bool flag = Conversions.ToBoolean(Operators.OrObject(Information.IsDBNull(RuntimeHelpers.GetObjectValue(Roles[0]["iParentRole"])), Operators.CompareObjectEqual(Roles[0]["iParentRole"], "-2", false)));
				if (!flag)
				{
					flag = Roles[0]["iParentRole"].ToString().Trim().Equals(string.Empty);
					if (!flag)
					{
						this.intGetlevel(Conversions.ToInteger(Roles[0]["iParentRole"]));
					}
				}
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00037308 File Offset: 0x00035708
		private string sGetSpace(int intTime)
		{
			string sGetSpace;
			switch (intTime)
			{
			case 1:
				sGetSpace = "       ";
				break;
			case 2:
				sGetSpace = "              ";
				break;
			case 3:
				sGetSpace = "                     ";
				break;
			case 4:
				sGetSpace = "                            ";
				break;
			case 5:
				sGetSpace = "                                   ";
				break;
			default:
				sGetSpace = "                                          ";
				break;
			}
			return sGetSpace;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0003737C File Offset: 0x0003577C
		private void cmdExcel_Click(object sender, EventArgs e)
		{
			bool flag = this.mv_bToolBar;
			if (flag)
			{
				this.mv_sRoleName = this.tvwQT.SelectedNode.Text;
				globalModule.gv_intRolePerformed = Conversions.ToInteger(this.tvwQT.SelectedNode.Tag.ToString().Substring(checked(this.tvwQT.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
				this.mv_bCancel = false;
				this.Close();
			}
			else
			{
				try
				{
					Thread t = new Thread(new ThreadStart(this.XuatFileExcel));
					t.Start();
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00037440 File Offset: 0x00035840
		private void CheckBox1_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = this.bDangXuatFile;
			if (flag)
			{
				NewLateBinding.LateSet(this.Excel, null, "Visible", new object[]
				{
					this.chkVisible.Checked
				}, null, null);
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0003748C File Offset: 0x0003588C
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.mv_bCancel = true;
			this.Close();
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x000374A0 File Offset: 0x000358A0
		private void tvwQT_AfterSelect(object sender, TreeViewEventArgs e)
		{
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x000374A4 File Offset: 0x000358A4
		private void tvwQT_MouseDown(object sender, MouseEventArgs e)
		{
			bool flag = this.tvwQT.SelectedNode != this.tvwQT.GetNodeAt(e.X, e.Y);
			if (flag)
			{
				this.tvwQT.SelectedNode = this.tvwQT.GetNodeAt(e.X, e.Y);
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00037504 File Offset: 0x00035904
		private void tvwQT_DoubleClick(object sender, EventArgs e)
		{
			this.cmdExcel.PerformClick();
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00037514 File Offset: 0x00035914
		private void Frm_XuatMenuExcel_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Return;
			if (flag)
			{
				this.cmdExcel.PerformClick();
			}
			flag = (e.KeyCode == Keys.Escape);
			if (flag)
			{
				this.cmdClose.PerformClick();
			}
			flag = (e.KeyCode == Keys.F3);
			if (flag)
			{
				this.SearchStart();
			}
			flag = (e.KeyCode == Keys.F);
			if (flag)
			{
				bool flag2 = e.Modifiers == Keys.Control;
				if (flag2)
				{
					this.SearchStart();
				}
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00037598 File Offset: 0x00035998
		private void SearchStart()
		{
			frmSearchTree sv_oForm = new frmSearchTree();
			this.mv_bFound = false;
			TreeNode oNode = this.tvwQT.SelectedNode;
			string sTag = oNode.Tag.ToString().ToUpper();
			string sSeachType = string.Empty;
			string sStatus = string.Empty;
			string sNotFound = "";
			bool flag = Strings.InStr(sTag, "QTHT", CompareMethod.Binary) > 0;
			if (flag)
			{
				sStatus = "Tìm kiếm trên toàn cây";
				sSeachType = "QTHT";
				sNotFound = "Không tìm được Node nào trên cây có giá trị: ";
			}
			else
			{
				flag = (Strings.InStr(sTag, "USER", CompareMethod.Binary) > 0);
				if (flag)
				{
					sSeachType = "USER";
					sStatus = "Tìm kiếm người dùng";
					sNotFound = "Không tìm thấy người dùng: ";
				}
				else
				{
					flag = (Strings.InStr(sTag, "FUNCTION", CompareMethod.Binary) > 0);
					if (flag)
					{
						sSeachType = "FUNCTION";
						sNotFound = "Không tìm thấy chức năng: ";
						sStatus = "Tìm kiếm chức năng";
					}
					else
					{
						flag = (Strings.InStr(sTag, "ROLE", CompareMethod.Binary) > 0);
						if (flag)
						{
							sSeachType = "ROLE";
							sNotFound = "Không tìm thấy Role: ";
							sStatus = "Tìm kiếm Role";
						}
						else
						{
							flag = (Strings.InStr(sTag, "PARAM", CompareMethod.Binary) > 0);
							if (flag)
							{
								sSeachType = "PARAM";
								sNotFound = "Không tìm thấy tham số: ";
								sStatus = "Tìm kiếm tham số";
							}
						}
					}
				}
			}
			sv_oForm.lblStatus.Text = sStatus;
			sv_oForm.mv_sOldStatus = sStatus;
			sv_oForm.Text = sStatus;
			sv_oForm.chkSearchBranch.Enabled = false;
			flag = (Operators.CompareString(sSeachType, "QTHT", false) == 0);
			if (flag)
			{
				sv_oForm.chkSearchBranch.Visible = false;
			}
			else
			{
				sv_oForm.chkSearchBranch.Visible = true;
			}
			sv_oForm.ShowDialog();
			flag = sv_oForm.mv_bHasSearch;
			if (flag)
			{
				this.SearchTree(sv_oForm.chkSearchBranch.Checked, sSeachType, sv_oForm.mv_bSearchLike, sv_oForm.mv_sValue);
				flag = !this.mv_bFound;
				if (flag)
				{
					MessageBox.Show(sNotFound + sv_oForm.mv_sValue, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00037780 File Offset: 0x00035B80
		private void SearchTree(bool pv_bSeachBranch, string pv_sSearchType, bool pv_bSearchLike, string pv_sValue)
		{
			try
			{
				bool flag = !pv_bSeachBranch;
				if (flag)
				{
					this.SearchNode(this.tvwQT.Nodes[0], Conversions.ToString(pv_bSearchLike), pv_sValue);
				}
				else
				{
					flag = (Operators.CompareString(pv_sSearchType, "QTHT", false) == 0);
					if (flag)
					{
						this.SearchNode(this.tvwQT.Nodes[0], Conversions.ToString(pv_bSearchLike), pv_sValue);
					}
					else
					{
						flag = (Operators.CompareString(pv_sSearchType, "USER", false) == 0);
						if (flag)
						{
							this.SearchNode(this.tvwQT.Nodes[0].Nodes[0], Conversions.ToString(pv_bSearchLike), pv_sValue);
						}
						else
						{
							flag = (Operators.CompareString(pv_sSearchType, "FUNCTION", false) == 0);
							if (flag)
							{
								this.SearchNode(this.tvwQT.Nodes[0].Nodes[1], Conversions.ToString(pv_bSearchLike), pv_sValue);
							}
							else
							{
								flag = (Operators.CompareString(pv_sSearchType, "ROLE", false) == 0);
								if (flag)
								{
									this.SearchNode(this.tvwQT.Nodes[0], Conversions.ToString(pv_bSearchLike), pv_sValue);
								}
								else
								{
									flag = (Operators.CompareString(pv_sSearchType, "PARAM", false) == 0);
									if (flag)
									{
										this.SearchNode(this.tvwQT.Nodes[0].Nodes[3], Conversions.ToString(pv_bSearchLike), pv_sValue);
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0003792C File Offset: 0x00035D2C
		private void SearchNode(TreeNode pv_oNode, string pv_sSearchLike, string pv_sValue)
		{
			try
			{
				foreach (object obj in pv_oNode.Nodes)
				{
					TreeNode oNode = (TreeNode)obj;
					bool flag = Conversions.ToBoolean(pv_sSearchLike);
					bool flag2;
					if (flag)
					{
						flag2 = (Strings.InStr(oNode.Text.ToUpper(), pv_sValue.ToUpper(), CompareMethod.Binary) > 0 & !this.mv_bFound);
						if (flag2)
						{
							this.tvwQT.SelectedNode = oNode;
							this.mv_bFound = true;
							break;
						}
					}
					else
					{
						flag2 = (Operators.CompareString(oNode.Text.Trim().ToUpper(), pv_sValue.ToUpper(), false) == 0 & !this.mv_bFound);
						if (flag2)
						{
							this.tvwQT.SelectedNode = oNode;
							this.mv_bFound = true;
							break;
						}
					}
					flag2 = !this.mv_bFound;
					if (flag2)
					{
						this.SearchNode(oNode, pv_sSearchLike, pv_sValue);
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				bool flag2 = enumerator is IDisposable;
				if (flag2)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x0400025E RID: 606
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x0400025F RID: 607
		public DataSet dsQuanTri;

		// Token: 0x04000260 RID: 608
		private int mv_iCurrRow;

		// Token: 0x04000261 RID: 609
		private object Excel;

		// Token: 0x04000262 RID: 610
		private object WB;

		// Token: 0x04000263 RID: 611
		private object WS;

		// Token: 0x04000264 RID: 612
		private bool mv_bFound;

		// Token: 0x04000265 RID: 613
		private int mv_intLevel;

		// Token: 0x04000266 RID: 614
		private bool bDangXuatFile;

		// Token: 0x04000267 RID: 615
		public TreeNode mv_oNode;

		// Token: 0x04000268 RID: 616
		public bool mv_bToolBar;

		// Token: 0x04000269 RID: 617
		public bool mv_bCancel;

		// Token: 0x0400026A RID: 618
		public string mv_sRoleName;

		// Token: 0x0400026C RID: 620
		[AccessedThroughProperty("tvwQT")]
		private TreeView _tvwQT;

		// Token: 0x0400026D RID: 621
		[AccessedThroughProperty("cmdExcel")]
		private Button _cmdExcel;

		// Token: 0x0400026E RID: 622
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x0400026F RID: 623
		[AccessedThroughProperty("chkVisible")]
		private CheckBox _chkVisible;

		// Token: 0x04000270 RID: 624
		[AccessedThroughProperty("pgrBar")]
		private ProgressBar _pgrBar;

		// Token: 0x04000271 RID: 625
		[AccessedThroughProperty("imlQuanTri")]
		private ImageList _imlQuanTri;

		// Token: 0x04000272 RID: 626
		[AccessedThroughProperty("lblPercent")]
		private Label _lblPercent;

		// Token: 0x04000273 RID: 627
		[AccessedThroughProperty("imgAdminnistration")]
		private ImageList _imgAdminnistration;
	}
}
