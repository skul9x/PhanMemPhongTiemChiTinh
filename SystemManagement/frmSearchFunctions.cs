using System;
using System.Collections.Generic;
using System.ComponentModel;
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
	// Token: 0x02000028 RID: 40
	public partial class frmSearchFunctions : Form
	{
		// Token: 0x0600091B RID: 2331 RVA: 0x00068300 File Offset: 0x00066700
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frmSearchFunctions.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frmSearchFunctions.__ENCList.Count == frmSearchFunctions.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frmSearchFunctions.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frmSearchFunctions.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frmSearchFunctions.__ENCList[num] = frmSearchFunctions.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frmSearchFunctions.__ENCList.RemoveRange(num, frmSearchFunctions.__ENCList.Count - num);
						frmSearchFunctions.__ENCList.Capacity = frmSearchFunctions.__ENCList.Count;
					}
					frmSearchFunctions.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x0600091C RID: 2332 RVA: 0x00068410 File Offset: 0x00066810
		public frmSearchFunctions()
		{
			base.Load += this.frmSearchFunctions_Load;
			base.KeyDown += this.frmSearchFunctions_KeyDown;
			base.KeyPress += this._KeyPress;
			frmSearchFunctions.__ENCAddToList(this);
			this.mv_bSearchLike = true;
			this.mv_bHasSearch = false;
			this.InitializeComponent();
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x000684BC File Offset: 0x000668BC
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x000684D4 File Offset: 0x000668D4
		internal virtual Button cmdSearch
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdSearch;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdSearch_Click);
				bool flag = this._cmdSearch != null;
				if (flag)
				{
					this._cmdSearch.Click -= value2;
				}
				this._cmdSearch = value;
				flag = (this._cmdSearch != null);
				if (flag)
				{
					this._cmdSearch.Click += value2;
				}
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x00068534 File Offset: 0x00066934
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x0006854C File Offset: 0x0006694C
		internal virtual Label lblStatus
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblStatus;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblStatus = value;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x00068558 File Offset: 0x00066958
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x00068570 File Offset: 0x00066970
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

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x0006857C File Offset: 0x0006697C
		// (set) Token: 0x06000925 RID: 2341 RVA: 0x00068594 File Offset: 0x00066994
		internal virtual ComboBox cboDLL
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cboDLL;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = new KeyEventHandler(this.cboValue_KeyDown);
				EventHandler value3 = new EventHandler(this.cboValue_SelectedIndexChanged);
				bool flag = this._cboDLL != null;
				if (flag)
				{
					this._cboDLL.KeyDown -= value2;
					this._cboDLL.SelectedIndexChanged -= value3;
				}
				this._cboDLL = value;
				flag = (this._cboDLL != null);
				if (flag)
				{
					this._cboDLL.KeyDown += value2;
					this._cboDLL.SelectedIndexChanged += value3;
				}
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0006861C File Offset: 0x00066A1C
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x00068634 File Offset: 0x00066A34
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

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x00068640 File Offset: 0x00066A40
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x00068658 File Offset: 0x00066A58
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

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x00068664 File Offset: 0x00066A64
		// (set) Token: 0x0600092B RID: 2347 RVA: 0x0006867C File Offset: 0x00066A7C
		internal virtual ComboBox cboFunction
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cboFunction;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = new KeyEventHandler(this.cboValue_KeyDown);
				bool flag = this._cboFunction != null;
				if (flag)
				{
					this._cboFunction.KeyDown -= value2;
				}
				this._cboFunction = value;
				flag = (this._cboFunction != null);
				if (flag)
				{
					this._cboFunction.KeyDown += value2;
				}
			}
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00068BE0 File Offset: 0x00066FE0
		private void frmSearchFunctions_Load(object sender, EventArgs e)
		{
			this.mv_bHasSearch = false;
			this.LoadKeyhasSearched();
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00068BF4 File Offset: 0x00066FF4
		private void LoadKeyhasSearched()
		{
			checked
			{
				try
				{
					int i = globalModule.gv_arrDLLhasSearched.Count - 1;
					for (;;)
					{
						int num = i;
						int num2 = 0;
						if (num < num2)
						{
							break;
						}
						this.cboDLL.Items.Add(RuntimeHelpers.GetObjectValue(globalModule.gv_arrDLLhasSearched[i]));
						i += -1;
					}
					int j = globalModule.gv_arrFunctionhasSearched.Count - 1;
					for (;;)
					{
						int num3 = j;
						int num2 = 0;
						if (num3 < num2)
						{
							break;
						}
						this.cboFunction.Items.Add(RuntimeHelpers.GetObjectValue(globalModule.gv_arrFunctionhasSearched[j]));
						j += -1;
					}
					bool flag = this.cboDLL.Items.Count > 0;
					if (flag)
					{
						this.cboDLL.SelectedIndex = 0;
					}
					flag = (this.cboFunction.Items.Count > 0);
					if (flag)
					{
						this.cboFunction.SelectedIndex = 0;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00068CE8 File Offset: 0x000670E8
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.cboDLL.Text.Trim(), string.Empty, false) == 0 & Operators.CompareString(this.cboFunction.Text.Trim(), string.Empty, false) == 0;
			if (flag)
			{
				this.mv_bHasSearch = false;
				this.cboDLL.Focus();
			}
			else
			{
				flag = !globalModule.gv_arrDLLhasSearched.Contains(this.cboDLL.Text.Trim());
				if (flag)
				{
					globalModule.gv_arrDLLhasSearched.Add(this.cboDLL.Text.Trim());
				}
				flag = !globalModule.gv_arrFunctionhasSearched.Contains(this.cboFunction.Text.Trim());
				if (flag)
				{
					globalModule.gv_arrFunctionhasSearched.Add(this.cboFunction.Text.Trim());
				}
				this.mv_sDLL = this.cboDLL.Text.Trim();
				this.mv_sFunction = this.cboFunction.Text.Trim();
				this.mv_bHasSearch = true;
				this.Close();
			}
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x00068E08 File Offset: 0x00067208
		private void frmSearchFunctions_KeyDown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			bool flag = keyCode == Keys.Return;
			if (flag)
			{
				this.cmdSearch.PerformClick();
			}
			else
			{
				flag = (keyCode == Keys.F3);
				if (flag)
				{
					this.cmdSearch.PerformClick();
				}
				else
				{
					flag = (keyCode == Keys.Escape);
					if (flag)
					{
						this.mv_bHasSearch = false;
						this.Close();
					}
				}
			}
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00068E68 File Offset: 0x00067268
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

		// Token: 0x06000932 RID: 2354 RVA: 0x00068EB8 File Offset: 0x000672B8
		private void cboValue_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00068EBC File Offset: 0x000672BC
		private void cboValue_KeyDown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			bool flag = keyCode == Keys.Return || keyCode == Keys.F3;
			if (flag)
			{
				this.cmdSearch.PerformClick();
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

		// Token: 0x040003F8 RID: 1016
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x040003F9 RID: 1017
		public string mv_sSearch;

		// Token: 0x040003FA RID: 1018
		public string mv_sDLL;

		// Token: 0x040003FB RID: 1019
		public string mv_sFunction;

		// Token: 0x040003FC RID: 1020
		public bool mv_bSearchLike;

		// Token: 0x040003FD RID: 1021
		public bool mv_bHasSearch;

		// Token: 0x040003FE RID: 1022
		public string mv_sOldStatus;

		// Token: 0x04000400 RID: 1024
		[AccessedThroughProperty("cmdSearch")]
		private Button _cmdSearch;

		// Token: 0x04000401 RID: 1025
		[AccessedThroughProperty("lblStatus")]
		private Label _lblStatus;

		// Token: 0x04000402 RID: 1026
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000403 RID: 1027
		[AccessedThroughProperty("cboDLL")]
		private ComboBox _cboDLL;

		// Token: 0x04000404 RID: 1028
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000405 RID: 1029
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x04000406 RID: 1030
		[AccessedThroughProperty("cboFunction")]
		private ComboBox _cboFunction;
	}
}
