using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200002D RID: 45
	public partial class InsertRole : Form
	{
		// Token: 0x060009D4 RID: 2516 RVA: 0x0006C244 File Offset: 0x0006A644
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = InsertRole.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = InsertRole.__ENCList.Count == InsertRole.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = InsertRole.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = InsertRole.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									InsertRole.__ENCList[num] = InsertRole.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						InsertRole.__ENCList.RemoveRange(num, InsertRole.__ENCList.Count - num);
						InsertRole.__ENCList.Capacity = InsertRole.__ENCList.Count;
					}
					InsertRole.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0006C354 File Offset: 0x0006A754
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x0006C36C File Offset: 0x0006A76C
		internal virtual CheckBox chkIsTabview
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkIsTabview;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkIsTabview = value;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x0006C378 File Offset: 0x0006A778
		// (set) Token: 0x060009D8 RID: 2520 RVA: 0x0006C390 File Offset: 0x0006A790
		internal virtual TextBox txtParamList
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtParamList;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtParamList = value;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0006C39C File Offset: 0x0006A79C
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x0006C3B4 File Offset: 0x0006A7B4
		internal virtual Label Label5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label5 = value;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x0006C3C0 File Offset: 0x0006A7C0
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x0006C3D8 File Offset: 0x0006A7D8
		internal virtual CheckBox chkMultiview
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkMultiview;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkMultiview = value;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x0006C3E4 File Offset: 0x0006A7E4
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x0006C3FC File Offset: 0x0006A7FC
		internal virtual CheckBox chkEnabled
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkEnabled;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkEnabled = value;
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0006C408 File Offset: 0x0006A808
		public InsertRole()
		{
			base.Load += this.InsertRole_Load;
			base.KeyDown += this.InsertRole_KeyDown;
			base.KeyPress += this._KeyPress;
			InsertRole.__ENCAddToList(this);
			this.mv_bSuccess = false;
			this.mv_intShortCutKey = -1;
			this.mv_sIconPath = "";
			this.mv_bMenuLevel1 = false;
			this.mv_bChangeIconPath = false;
			this.InitializeComponent();
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0006C490 File Offset: 0x0006A890
		public InsertRole(string pv_sTitle)
		{
			base.Load += this.InsertRole_Load;
			base.KeyDown += this.InsertRole_KeyDown;
			base.KeyPress += this._KeyPress;
			InsertRole.__ENCAddToList(this);
			this.mv_bSuccess = false;
			this.mv_intShortCutKey = -1;
			this.mv_sIconPath = "";
			this.mv_bMenuLevel1 = false;
			this.mv_bChangeIconPath = false;
			this.Text = pv_sTitle;
			this.InitializeComponent();
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x0006C55C File Offset: 0x0006A95C
		// (set) Token: 0x060009E3 RID: 2531 RVA: 0x0006C574 File Offset: 0x0006A974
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

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x0006C5D4 File Offset: 0x0006A9D4
		// (set) Token: 0x060009E5 RID: 2533 RVA: 0x0006C5EC File Offset: 0x0006A9EC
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

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x0006C5F8 File Offset: 0x0006A9F8
		// (set) Token: 0x060009E7 RID: 2535 RVA: 0x0006C610 File Offset: 0x0006AA10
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

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x0006C61C File Offset: 0x0006AA1C
		// (set) Token: 0x060009E9 RID: 2537 RVA: 0x0006C634 File Offset: 0x0006AA34
		internal virtual TextBox txtOrder
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtOrder;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtOrder = value;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x0006C640 File Offset: 0x0006AA40
		// (set) Token: 0x060009EB RID: 2539 RVA: 0x0006C658 File Offset: 0x0006AA58
		internal virtual TextBox txtRoleName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtRoleName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtRoleName = value;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x0006C664 File Offset: 0x0006AA64
		// (set) Token: 0x060009ED RID: 2541 RVA: 0x0006C67C File Offset: 0x0006AA7C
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

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x0006C688 File Offset: 0x0006AA88
		// (set) Token: 0x060009EF RID: 2543 RVA: 0x0006C6A0 File Offset: 0x0006AAA0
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

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0006C6AC File Offset: 0x0006AAAC
		// (set) Token: 0x060009F1 RID: 2545 RVA: 0x0006C6C4 File Offset: 0x0006AAC4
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

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x0006C6D0 File Offset: 0x0006AAD0
		// (set) Token: 0x060009F3 RID: 2547 RVA: 0x0006C6E8 File Offset: 0x0006AAE8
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

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x0006C6F4 File Offset: 0x0006AAF4
		// (set) Token: 0x060009F5 RID: 2549 RVA: 0x0006C70C File Offset: 0x0006AB0C
		internal virtual TextBox txtEngRoleName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtEngRoleName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtEngRoleName = value;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x0006C718 File Offset: 0x0006AB18
		// (set) Token: 0x060009F7 RID: 2551 RVA: 0x0006C730 File Offset: 0x0006AB30
		internal virtual Label Label7
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label7;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label7 = value;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x0006C73C File Offset: 0x0006AB3C
		// (set) Token: 0x060009F9 RID: 2553 RVA: 0x0006C754 File Offset: 0x0006AB54
		internal virtual Label Label6
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label6;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label6 = value;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x0006C760 File Offset: 0x0006AB60
		// (set) Token: 0x060009FB RID: 2555 RVA: 0x0006C778 File Offset: 0x0006AB78
		internal virtual ComboBox CboName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CboName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.CboName_SelectedIndexChanged);
				bool flag = this._CboName != null;
				if (flag)
				{
					this._CboName.SelectedIndexChanged -= value2;
				}
				this._CboName = value;
				flag = (this._CboName != null);
				if (flag)
				{
					this._CboName.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x0006C7D8 File Offset: 0x0006ABD8
		// (set) Token: 0x060009FD RID: 2557 RVA: 0x0006C7F0 File Offset: 0x0006ABF0
		internal virtual ComboBox CboValue
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CboValue;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.CboName_SelectedIndexChanged);
				bool flag = this._CboValue != null;
				if (flag)
				{
					this._CboValue.SelectedIndexChanged -= value2;
				}
				this._CboValue = value;
				flag = (this._CboValue != null);
				if (flag)
				{
					this._CboValue.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x0006C850 File Offset: 0x0006AC50
		// (set) Token: 0x060009FF RID: 2559 RVA: 0x0006C868 File Offset: 0x0006AC68
		internal virtual TextBox txtIconPath
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtIconPath;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtIconPath = value;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0006C874 File Offset: 0x0006AC74
		// (set) Token: 0x06000A01 RID: 2561 RVA: 0x0006C88C File Offset: 0x0006AC8C
		internal virtual PictureBox picIcon1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._picIcon1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.picIcon_MouseDown);
				bool flag = this._picIcon1 != null;
				if (flag)
				{
					this._picIcon1.MouseDown -= value2;
				}
				this._picIcon1 = value;
				flag = (this._picIcon1 != null);
				if (flag)
				{
					this._picIcon1.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x0006C8EC File Offset: 0x0006ACEC
		// (set) Token: 0x06000A03 RID: 2563 RVA: 0x0006C904 File Offset: 0x0006AD04
		internal virtual ToolTip ToolTip1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolTip1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolTip1 = value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0006C910 File Offset: 0x0006AD10
		// (set) Token: 0x06000A05 RID: 2565 RVA: 0x0006C928 File Offset: 0x0006AD28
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

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x0006DA0C File Offset: 0x0006BE0C
		// (set) Token: 0x06000A08 RID: 2568 RVA: 0x0006DA24 File Offset: 0x0006BE24
		public globalModule.Status pi_Order
		{
			get
			{
				return (globalModule.Status)this.mv_iOrder;
			}
			set
			{
				this.mv_iOrder = (int)value;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x0006DA30 File Offset: 0x0006BE30
		// (set) Token: 0x06000A0A RID: 2570 RVA: 0x0006DA48 File Offset: 0x0006BE48
		public globalModule.Status pi_Status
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

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x0006DA54 File Offset: 0x0006BE54
		// (set) Token: 0x06000A0C RID: 2572 RVA: 0x0006DA6C File Offset: 0x0006BE6C
		public string ps_RoleName
		{
			get
			{
				return this.mv_sRoleName;
			}
			set
			{
				this.mv_sRoleName = value;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x0006DA78 File Offset: 0x0006BE78
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x0006DA90 File Offset: 0x0006BE90
		public int pi_ParentRoleID
		{
			get
			{
				return this.mv_iParentRoleID;
			}
			set
			{
				this.mv_iParentRoleID = value;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x0006DA9C File Offset: 0x0006BE9C
		// (set) Token: 0x06000A10 RID: 2576 RVA: 0x0006DAB4 File Offset: 0x0006BEB4
		public int pi_RoleID
		{
			get
			{
				return this.mv_iRoleID;
			}
			set
			{
				this.mv_iRoleID = value;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0006DAC0 File Offset: 0x0006BEC0
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0006DAD8 File Offset: 0x0006BED8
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

		// Token: 0x06000A13 RID: 2579 RVA: 0x0006DAE4 File Offset: 0x0006BEE4
		private void cmdSave_Click(object sender, EventArgs e)
		{
			checked
			{
				try
				{
					this.mv_bSuccess = false;
					bool flag = this.mf_bCheckValidData();
					if (flag)
					{
						clsRole sv_oRole = new clsRole();
						string sv_sRoleName = globalModule.ValidData(this.txtRoleName.Text);
						string sv_sEngRoleName = globalModule.ValidData(this.txtEngRoleName.Text);
						int sv_iOrder = Conversions.ToInteger(this.txtOrder.Text.Trim());
						string sv_sParamList = this.txtParamList.Text.Trim().Replace("'", "''");
						string sv_sDesc = globalModule.ValidData(this.txtDesc.Text);
						this.mv_sRoleName = sv_sRoleName;
						try
						{
							switch (this.mv_iStatus)
							{
							case globalModule.Status.Update:
								flag = sv_oRole.UpdateRole(this.mv_iRoleID, sv_sRoleName, sv_sEngRoleName, sv_iOrder, Conversions.ToInteger(this.CboValue.SelectedItem), this.txtIconPath.Text.Trim(), sv_sDesc, sv_sParamList, Conversions.ToInteger(Interaction.IIf(this.chkIsTabview.Checked, 1, 0)), Conversions.ToInteger(Interaction.IIf(this.chkMultiview.Checked, 1, 0)), Conversions.ToInteger(Interaction.IIf(this.chkEnabled.Checked, 1, 0)));
								if (flag)
								{
									this.mv_bSuccess = true;
									try
									{
										foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
										{
											DataRow sv_oDR = (DataRow)obj;
											flag = Operators.ConditionalCompareObjectEqual(sv_oDR["iRole"], this.mv_iRoleID, false);
											if (flag)
											{
												DataRow dataRow = sv_oDR;
												dataRow["sRoleName"] = sv_sRoleName;
												dataRow["sEngRoleName"] = sv_sEngRoleName;
												dataRow["iOrder"] = sv_iOrder;
												dataRow["sDesc"] = sv_sDesc;
												dataRow["bEnabled"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkEnabled.Checked, 1, 0));
												dataRow["sParameterList"] = sv_sParamList;
												dataRow["isTabView"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkIsTabview.Checked, 1, 0));
												dataRow["ismultiView"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkMultiview.Checked, 1, 0));
												dataRow["intShortCutKey"] = Conversions.ToInteger(this.CboValue.SelectedItem);
												flag = dataRow["sIconPath"].ToString().Trim().ToUpper().Equals(this.txtIconPath.Text.Trim().ToUpper());
												if (!flag)
												{
													this.mv_bChangeIconPath = true;
												}
												dataRow["sIconPath"] = this.txtIconPath.Text.Trim();
												globalModule.gv_dsRole.Tables[0].AcceptChanges();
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
									this.mv_iOrder = sv_iOrder;
									flag = globalModule.gv_bAnnounceAfterUpdatingSuccessfully;
									if (flag)
									{
										MessageBox.Show(Interaction.IIf(this.mv_iStatus == globalModule.Status.Insert, "Thêm mới Role thành công!", "Cập nhật Role thành công").ToString(), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
									}
									this.Close();
								}
								break;
							case globalModule.Status.Insert:
								flag = sv_oRole.InsertRole(this.mv_iParentRoleID, sv_sRoleName, sv_sEngRoleName, sv_iOrder, Conversions.ToInteger(this.CboValue.SelectedItem), this.txtIconPath.Text.Trim(), sv_sDesc, sv_sParamList, Conversions.ToInteger(Interaction.IIf(this.chkIsTabview.Checked, 1, 0)), Conversions.ToInteger(Interaction.IIf(this.chkMultiview.Checked, 1, 0)), Conversions.ToInteger(Interaction.IIf(this.chkEnabled.Checked, 1, 0)));
								if (flag)
								{
									this.mv_bSuccess = true;
									this.mv_iRoleID = sv_oRole.iGetNewestRole();
									DataRow sv_oDR2 = globalModule.gv_dsRole.Tables[0].NewRow();
									DataRow dataRow2 = sv_oDR2;
									dataRow2["FK_iFunctionID"] = -1;
									dataRow2["FP_sBranchID"] = globalModule.gv_sBranchID;
									dataRow2["iRole"] = this.mv_iRoleID;
									dataRow2["iParentRole"] = this.mv_iParentRoleID;
									dataRow2["sRoleName"] = sv_sRoleName;
									dataRow2["sParameterList"] = sv_sParamList;
									dataRow2["bEnabled"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkEnabled.Checked, 1, 0));
									dataRow2["isTabView"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkIsTabview.Checked, 1, 0));
									dataRow2["ismultiView"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkMultiview.Checked, 1, 0));
									dataRow2["sEngRoleName"] = sv_sEngRoleName;
									dataRow2["iOrder"] = sv_iOrder;
									dataRow2["sDesc"] = sv_sDesc;
									dataRow2["sImgPath"] = globalModule.gv_sDefaultImgPathForSubSystem;
									dataRow2["intShortCutKey"] = Conversions.ToInteger(this.CboValue.SelectedItem);
									dataRow2["sIconPath"] = this.txtIconPath.Text.Trim();
									globalModule.gv_dsRole.Tables[0].Rows.Add(sv_oDR2);
									globalModule.gv_dsRole.Tables[0].AcceptChanges();
									flag = this.mv_bSuccess;
									if (flag)
									{
										TreeNode sv_oNode = new TreeNode(sv_sRoleName);
										TreeNode treeNode = sv_oNode;
										treeNode.Tag = "LEAFROLES|-1#" + this.mv_iRoleID.ToString();
										treeNode.SelectedImageIndex = 7;
										treeNode.ImageIndex = 7;
										treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
										globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.Nodes.Add(sv_oNode);
										globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.ExpandAll();
									}
									this.txtRoleName.Text = "";
									this.txtEngRoleName.Text = "";
									this.txtOrder.Text = (Conversions.ToInteger(this.txtOrder.Text) + 1).ToString();
									this.txtDesc.Text = "";
									this.txtParamList.Clear();
									this.txtRoleName.Focus();
									flag = globalModule.gv_bAnnounceAfterInsertingSuccessfully;
									if (flag)
									{
										MessageBox.Show(Interaction.IIf(this.mv_iStatus == globalModule.Status.Insert, "Thêm mới Role thành công!", "Cập nhật Role thành công").ToString(), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
									}
									flag = globalModule.gv_bCloseFormAfterDML;
									if (flag)
									{
										this.Close();
									}
									else
									{
										flag = ((Operators.CompareString(globalModule.gv_sDefaultIconPathForRole, null, false) != 0 && !globalModule.gv_sDefaultIconPathForRole.Trim().Equals(string.Empty)) & File.Exists(globalModule.gv_sDefaultIconPathForRole));
										if (flag)
										{
											this.txtIconPath.Text = globalModule.gv_sDefaultIconPathForRole;
											this.picIcon1.Image = Image.FromFile(globalModule.gv_sDefaultIconPathForRole);
										}
									}
								}
								break;
							case globalModule.Status.InsertSubSystemNode:
								flag = sv_oRole.InsertSubSystemRole(sv_sRoleName, sv_sEngRoleName, sv_iOrder, Conversions.ToInteger(this.CboValue.SelectedItem), this.txtIconPath.Text.Trim(), globalModule.gv_sDefaultImgPathForSubSystem, sv_sDesc, Conversions.ToInteger(Interaction.IIf(this.chkIsTabview.Checked, 1, 0)), Conversions.ToInteger(Interaction.IIf(this.chkMultiview.Checked, 1, 0)), Conversions.ToInteger(Interaction.IIf(this.chkEnabled.Checked, 1, 0)));
								if (flag)
								{
									this.mv_bSuccess = true;
									this.mv_iRoleID = sv_oRole.iGetNewestRole();
									DataRow sv_oDR3 = globalModule.gv_dsRole.Tables[0].NewRow();
									DataRow dataRow3 = sv_oDR3;
									dataRow3["iRole"] = this.mv_iRoleID;
									dataRow3["FP_sBranchID"] = globalModule.gv_sBranchID;
									dataRow3["iParentRole"] = -2;
									dataRow3["sRoleName"] = sv_sRoleName;
									dataRow3["sEngRoleName"] = sv_sEngRoleName;
									dataRow3["iOrder"] = sv_iOrder;
									dataRow3["FK_iFunctionID"] = -1;
									dataRow3["sDesc"] = sv_sDesc;
									dataRow3["intShortCutKey"] = Conversions.ToInteger(this.CboValue.SelectedItem);
									dataRow3["sImgPath"] = globalModule.gv_sDefaultImgPathForSubSystem;
									dataRow3["sIconPath"] = this.txtIconPath.Text.Trim();
									globalModule.gv_dsRole.Tables[0].Rows.Add(sv_oDR3);
									globalModule.gv_dsRole.Tables[0].AcceptChanges();
									flag = this.mv_bSuccess;
									if (flag)
									{
										TreeNode sv_oNode2 = new TreeNode(sv_sRoleName);
										TreeNode treeNode2 = sv_oNode2;
										treeNode2.Tag = "LEAFROLES|-2#" + this.mv_iRoleID.ToString();
										flag = globalModule.bIsValidPath(this.txtIconPath.Text.Trim());
										if (flag)
										{
											globalModule.gv_oMainForm.tvwAdminSystem.ImageList.Images.Add(Image.FromFile(this.txtIconPath.Text.Trim()));
											treeNode2.SelectedImageIndex = globalModule.gv_oMainForm.tvwAdminSystem.ImageList.Images.Count - 1;
											treeNode2.ImageIndex = globalModule.gv_oMainForm.tvwAdminSystem.ImageList.Images.Count - 1;
										}
										else
										{
											treeNode2.SelectedImageIndex = 6;
											treeNode2.ImageIndex = 6;
										}
										treeNode2.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
										globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.Nodes.Add(sv_oNode2);
										globalModule.gv_oMainForm.tvwAdminSystem.SelectedNode.Expand();
										this.txtRoleName.Text = "";
										this.txtEngRoleName.Text = "";
										this.txtOrder.Text = (Conversions.ToInteger(this.txtOrder.Text) + 1).ToString();
										this.txtDesc.Text = "";
										this.txtRoleName.Focus();
									}
									flag = globalModule.gv_bAnnounceAfterInsertingSuccessfully;
									if (flag)
									{
										MessageBox.Show(Interaction.IIf(this.mv_iStatus == globalModule.Status.Insert, "Thêm mới Role thành công!", "Cập nhật Role thành công").ToString(), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
									}
									flag = globalModule.gv_bCloseFormAfterDML;
									if (flag)
									{
										this.Close();
									}
									else
									{
										flag = ((Operators.CompareString(globalModule.gv_sDefaultIconPathForRole, null, false) != 0 && !globalModule.gv_sDefaultIconPathForSubSystem.Trim().Equals(string.Empty)) & File.Exists(globalModule.gv_sDefaultIconPathForSubSystem));
										if (flag)
										{
											this.txtIconPath.Text = globalModule.gv_sDefaultIconPathForSubSystem;
											this.picIcon1.Image = Image.FromFile(globalModule.gv_sDefaultIconPathForSubSystem);
										}
									}
								}
								break;
							}
						}
						catch (Exception ex)
						{
							MessageBox.Show("Có lỗi khi thêm Role mới. Liên hệ với người lập trình", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						this.mv_intShortCutKey = Conversions.ToInteger(this.CboValue.SelectedItem);
						this.mv_sIconPath = this.txtIconPath.Text.Trim();
					}
				}
				catch (Exception ex2)
				{
					this.mv_bSuccess = false;
				}
			}
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0006E7C4 File Offset: 0x0006CBC4
		public bool mf_bCheckValidData()
		{
			bool mf_bCheckValidData;
			try
			{
				bool flag = this.txtRoleName.Text.Trim().Equals(string.Empty);
				if (flag)
				{
					MessageBox.Show("Bạn phải nhập tên Role", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.txtRoleName.Focus();
					mf_bCheckValidData = false;
				}
				else
				{
					flag = this.txtOrder.Text.Trim().Equals(string.Empty);
					if (flag)
					{
						MessageBox.Show("Bạn phải nhập số thứ tự", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.txtOrder.Focus();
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
				MessageBox.Show("Lỗi cần gặp người lập trình", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				mf_bCheckValidData = false;
			}
			return mf_bCheckValidData;
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0006E89C File Offset: 0x0006CC9C
		private void InsertRole_Load(object sender, EventArgs e)
		{
			checked
			{
				try
				{
					this.mv_bChangeIconPath = false;
					this.mv_bSuccess = false;
					this.getShortCutKey();
					globalModule.Status status = this.mv_iStatus;
					bool flag = status == globalModule.Status.Update;
					if (flag)
					{
						bool flag2 = this.mv_bMenuLevel1;
						if (flag2)
						{
							this.Label6.Enabled = false;
							this.CboName.Enabled = false;
						}
						else
						{
							this.Label6.Enabled = true;
							this.CboName.Enabled = true;
						}
						this.GetDataForUpdate();
					}
					else
					{
						this.Text = "Thêm Role";
						this.txtOrder.Text = Conversions.ToString(this.mv_iOrder);
						this.txtOrder.Enabled = false;
						bool sv_bHasShortCutKey = false;
						int num = 0;
						int num2 = this.CboValue.Items.Count - 1;
						int i = num;
						bool flag2;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								goto IL_115;
							}
							flag2 = (Operators.CompareString(this.CboValue.Items[i].ToString().Trim(), "0", false) == 0);
							if (flag2)
							{
								break;
							}
							i++;
						}
						this.CboValue.SelectedIndex = i;
						sv_bHasShortCutKey = true;
						IL_115:
						flag2 = !sv_bHasShortCutKey;
						if (flag2)
						{
							this.CboValue.SelectedIndex = -1;
						}
						switch (this.mv_iStatus)
						{
						case globalModule.Status.Insert:
							flag2 = this.mv_bMenuLevel1;
							if (flag2)
							{
								this.Label6.Enabled = false;
								this.CboName.Enabled = false;
							}
							else
							{
								this.Label6.Enabled = true;
								this.CboName.Enabled = true;
							}
							flag2 = (!globalModule.gv_sDefaultIconPathForRole.Trim().Equals(string.Empty) & File.Exists(globalModule.gv_sDefaultIconPathForRole));
							if (flag2)
							{
								this.txtIconPath.Text = globalModule.gv_sDefaultIconPathForRole;
								this.picIcon1.Image = Image.FromFile(globalModule.gv_sDefaultIconPathForRole);
							}
							break;
						case globalModule.Status.InsertSubSystemNode:
							this.Label6.Enabled = false;
							this.CboName.Enabled = false;
							flag2 = (!globalModule.gv_sDefaultIconPathForSubSystem.Trim().Equals(string.Empty) & File.Exists(globalModule.gv_sDefaultIconPathForSubSystem));
							if (flag2)
							{
								this.txtIconPath.Text = globalModule.gv_sDefaultIconPathForSubSystem;
								this.picIcon1.Image = Image.FromFile(globalModule.gv_sDefaultIconPathForSubSystem);
							}
							break;
						}
					}
					this.txtRoleName.Focus();
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0006EB38 File Offset: 0x0006CF38
		private void CboName_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.CboValue.Items.Count == this.CboName.Items.Count;
			if (flag)
			{
				bool flag2 = sender.Equals(this.CboName);
				if (flag2)
				{
					this.CboValue.SelectedIndex = this.CboName.SelectedIndex;
				}
				else
				{
					this.CboName.SelectedIndex = this.CboValue.SelectedIndex;
				}
			}
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0006EBB0 File Offset: 0x0006CFB0
		private void getShortCutKey()
		{
			checked
			{
				try
				{
					Type en = typeof(Shortcut);
					int i = 0;
					foreach (string s in Enum.GetNames(en))
					{
						this.CboName.Items.Add(Operators.ConcatenateObject(s + "-", Enum.GetValues(en).GetValue(i)));
						i++;
					}
					int num = 0;
					int num2 = this.CboName.Items.Count - 1;
					int j = num;
					for (;;)
					{
						int num3 = j;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						this.CboValue.Items.Add(this.CboName.Items[j].ToString().Substring(this.CboName.Items[j].ToString().IndexOf("-") + 1));
						this.CboName.Items[j] = this.CboName.Items[j].ToString().Substring(0, this.CboName.Items[j].ToString().IndexOf("-"));
						j++;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0006ED20 File Offset: 0x0006D120
		private void GetDataForUpdate()
		{
			DataSet sv_ds = new DataSet();
			clsRole sv_oRole = new clsRole();
			checked
			{
				try
				{
					sv_ds = sv_oRole.dsGetRoleInfor(this.mv_iRoleID);
					bool flag = sv_ds != null;
					if (flag)
					{
						this.txtRoleName.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["sRoleName"]));
						this.txtEngRoleName.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["sEngRoleName"]));
						this.txtOrder.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["iOrder"]));
						this.txtParamList.Text = Conversions.ToString(sv_ds.Tables[0].Rows[0]["sParameterList"]);
						this.mv_currOrder = Conversions.ToInteger(this.txtOrder.Text.Trim());
						this.chkIsTabview.Checked = (Utility.Int32Dbnull(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["IsTabview"]), 0) == 1);
						this.chkMultiview.Checked = (Utility.Int32Dbnull(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["isMultiview"]), 0) == 1);
						this.chkEnabled.Checked = (Utility.Int32Dbnull(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["bEnabled"]), 0) == 1);
						this.txtDesc.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["sDesc"]));
						bool sv_bHasShortCutKey = false;
						int num = 0;
						int num2 = this.CboValue.Items.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								goto IL_2A4;
							}
							flag = (Operators.CompareString(this.CboValue.Items[i].ToString().Trim(), globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["intShortCutKey"])), false) == 0);
							if (flag)
							{
								break;
							}
							i++;
						}
						this.CboValue.SelectedIndex = i;
						sv_bHasShortCutKey = true;
						IL_2A4:
						flag = !sv_bHasShortCutKey;
						if (flag)
						{
							this.CboValue.SelectedIndex = -1;
						}
						this.txtIconPath.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["sIconPath"]));
						flag = (!globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["sIconPath"])).Trim().ToUpper().Equals("UNKNOWN") & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["sIconPath"])) & File.Exists(globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_ds.Tables[0].Rows[0]["sIconPath"]))));
						if (flag)
						{
							this.picIcon1.Image = Image.FromFile(Conversions.ToString(sv_ds.Tables[0].Rows[0]["sIconPath"]));
						}
						else
						{
							this.picIcon1.Image = null;
						}
					}
					else
					{
						MessageBox.Show("Lỗi lấy thông tin để cập nhật Role. Liên hệ với người lập trình", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0006F158 File Offset: 0x0006D558
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.mv_bSuccess = false;
			this.Close();
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0006F16C File Offset: 0x0006D56C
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

		// Token: 0x06000A1B RID: 2587 RVA: 0x0006F1BC File Offset: 0x0006D5BC
		private void InsertRole_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000A1C RID: 2588 RVA: 0x0006F21C File Offset: 0x0006D61C
		private void picIcon_MouseDown(object sender, MouseEventArgs e)
		{
			OpenFileDialog openDiag = new OpenFileDialog();
			try
			{
				bool flag = e.Button == MouseButtons.Left;
				if (flag)
				{
					openDiag.Title = "Chọn biểu tượng cho Menu";
					openDiag.Filter = "Icon|*.ico|Gif|*.gif|Jpg|*.Jpg|Bmp|*.Bmp|PNG|*.PNG";
					flag = (openDiag.ShowDialog() == DialogResult.OK);
					if (flag)
					{
						this.txtIconPath.Text = openDiag.FileName;
						this.picIcon1.Image = Image.FromFile(openDiag.FileName);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Icon bạn vừa chọn không sử dụng được. Mời bạn chọn lại!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x0400044C RID: 1100
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x0400044D RID: 1101
		private int mv_iParentRoleID;

		// Token: 0x0400044E RID: 1102
		private string mv_sRoleName;

		// Token: 0x0400044F RID: 1103
		private int mv_iRoleID;

		// Token: 0x04000450 RID: 1104
		private bool mv_bSuccess;

		// Token: 0x04000451 RID: 1105
		private globalModule.Status mv_iStatus;

		// Token: 0x04000452 RID: 1106
		public int mv_iOrder;

		// Token: 0x04000453 RID: 1107
		public int mv_currOrder;

		// Token: 0x04000454 RID: 1108
		public int mv_intShortCutKey;

		// Token: 0x04000455 RID: 1109
		public string mv_sIconPath;

		// Token: 0x04000456 RID: 1110
		public bool mv_bMenuLevel1;

		// Token: 0x04000457 RID: 1111
		[AccessedThroughProperty("chkIsTabview")]
		private CheckBox _chkIsTabview;

		// Token: 0x04000458 RID: 1112
		[AccessedThroughProperty("txtParamList")]
		private TextBox _txtParamList;

		// Token: 0x04000459 RID: 1113
		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		// Token: 0x0400045A RID: 1114
		[AccessedThroughProperty("chkMultiview")]
		private CheckBox _chkMultiview;

		// Token: 0x0400045B RID: 1115
		[AccessedThroughProperty("chkEnabled")]
		private CheckBox _chkEnabled;

		// Token: 0x0400045C RID: 1116
		public bool mv_bChangeIconPath;

		// Token: 0x0400045E RID: 1118
		[AccessedThroughProperty("cmdSave")]
		private Button _cmdSave;

		// Token: 0x0400045F RID: 1119
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000460 RID: 1120
		[AccessedThroughProperty("txtDesc")]
		private TextBox _txtDesc;

		// Token: 0x04000461 RID: 1121
		[AccessedThroughProperty("txtOrder")]
		private TextBox _txtOrder;

		// Token: 0x04000462 RID: 1122
		[AccessedThroughProperty("txtRoleName")]
		private TextBox _txtRoleName;

		// Token: 0x04000463 RID: 1123
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x04000464 RID: 1124
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x04000465 RID: 1125
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000466 RID: 1126
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x04000467 RID: 1127
		[AccessedThroughProperty("txtEngRoleName")]
		private TextBox _txtEngRoleName;

		// Token: 0x04000468 RID: 1128
		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		// Token: 0x04000469 RID: 1129
		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		// Token: 0x0400046A RID: 1130
		[AccessedThroughProperty("CboName")]
		private ComboBox _CboName;

		// Token: 0x0400046B RID: 1131
		[AccessedThroughProperty("CboValue")]
		private ComboBox _CboValue;

		// Token: 0x0400046C RID: 1132
		[AccessedThroughProperty("txtIconPath")]
		private TextBox _txtIconPath;

		// Token: 0x0400046D RID: 1133
		[AccessedThroughProperty("picIcon1")]
		private PictureBox _picIcon1;

		// Token: 0x0400046E RID: 1134
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip _ToolTip1;

		// Token: 0x0400046F RID: 1135
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;
	}
}
