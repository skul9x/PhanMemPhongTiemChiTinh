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
	// Token: 0x02000029 RID: 41
	public partial class frmSearchTree : Form
	{
		// Token: 0x06000935 RID: 2357 RVA: 0x00068F18 File Offset: 0x00067318
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frmSearchTree.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frmSearchTree.__ENCList.Count == frmSearchTree.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frmSearchTree.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frmSearchTree.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frmSearchTree.__ENCList[num] = frmSearchTree.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frmSearchTree.__ENCList.RemoveRange(num, frmSearchTree.__ENCList.Count - num);
						frmSearchTree.__ENCList.Capacity = frmSearchTree.__ENCList.Count;
					}
					frmSearchTree.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x06000936 RID: 2358 RVA: 0x00069028 File Offset: 0x00067428
		public frmSearchTree()
		{
			base.KeyPress += this._KeyPress;
			base.Load += this.frmSearchTree_Load;
			base.KeyDown += this.frmSearchTree_KeyDown;
			frmSearchTree.__ENCAddToList(this);
			this.mv_bSearchLike = true;
			this.mv_bHasSearch = false;
			this.InitializeComponent();
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x000690D4 File Offset: 0x000674D4
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x000690EC File Offset: 0x000674EC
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

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0006914C File Offset: 0x0006754C
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x00069164 File Offset: 0x00067564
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

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x00069170 File Offset: 0x00067570
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x00069188 File Offset: 0x00067588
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

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x00069194 File Offset: 0x00067594
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x000691AC File Offset: 0x000675AC
		internal virtual CheckBox chkSearchLike
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkSearchLike;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkSearchLike = value;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x000691B8 File Offset: 0x000675B8
		// (set) Token: 0x06000941 RID: 2369 RVA: 0x000691D0 File Offset: 0x000675D0
		internal virtual CheckBox chkSearchBranch
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkSearchBranch;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.chkSearchBranch_CheckedChanged);
				bool flag = this._chkSearchBranch != null;
				if (flag)
				{
					this._chkSearchBranch.CheckedChanged -= value2;
				}
				this._chkSearchBranch = value;
				flag = (this._chkSearchBranch != null);
				if (flag)
				{
					this._chkSearchBranch.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00069230 File Offset: 0x00067630
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x00069248 File Offset: 0x00067648
		internal virtual ComboBox cboValue
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cboValue;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = new KeyEventHandler(this.cboValue_KeyDown);
				EventHandler value3 = new EventHandler(this.cboValue_SelectedIndexChanged);
				bool flag = this._cboValue != null;
				if (flag)
				{
					this._cboValue.KeyDown -= value2;
					this._cboValue.SelectedIndexChanged -= value3;
				}
				this._cboValue = value;
				flag = (this._cboValue != null);
				if (flag)
				{
					this._cboValue.KeyDown += value2;
					this._cboValue.SelectedIndexChanged += value3;
				}
			}
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00069748 File Offset: 0x00067B48
		private void frmSearchTree_Load(object sender, EventArgs e)
		{
			this.mv_bHasSearch = false;
			this.LoadKeyhasSearched();
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0006975C File Offset: 0x00067B5C
		private void LoadKeyhasSearched()
		{
			checked
			{
				try
				{
					int i = globalModule.gv_arrKeyhasSearched.Count - 1;
					for (;;)
					{
						int num = i;
						int num2 = 0;
						if (num < num2)
						{
							break;
						}
						this.cboValue.Items.Add(RuntimeHelpers.GetObjectValue(globalModule.gv_arrKeyhasSearched[i]));
						i += -1;
					}
					bool flag = this.cboValue.Items.Count > 0;
					if (flag)
					{
						this.cboValue.SelectedIndex = 0;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x000697F0 File Offset: 0x00067BF0
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.cboValue.Text.Trim(), string.Empty, false) == 0;
			if (flag)
			{
				this.mv_bHasSearch = false;
				this.cboValue.Focus();
			}
			else
			{
				flag = !globalModule.gv_arrKeyhasSearched.Contains(this.cboValue.Text.Trim());
				if (flag)
				{
					globalModule.gv_arrKeyhasSearched.Add(this.cboValue.Text.Trim());
				}
				this.mv_sValue = this.cboValue.Text.Trim();
				this.mv_bHasSearch = true;
				this.mv_bSearchLike = !this.chkSearchLike.Checked;
				this.Close();
			}
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x000698B0 File Offset: 0x00067CB0
		private void frmSearchTree_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000949 RID: 2377 RVA: 0x00069910 File Offset: 0x00067D10
		private void chkSearchBranch_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				bool @checked = this.chkSearchBranch.Checked;
				if (@checked)
				{
					this.lblStatus.Text = this.mv_sOldStatus;
				}
				else
				{
					this.lblStatus.Text = "Tìm kiếm trên toàn cây";
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00069978 File Offset: 0x00067D78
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

		// Token: 0x0600094B RID: 2379 RVA: 0x000699C8 File Offset: 0x00067DC8
		private void cboValue_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x000699CC File Offset: 0x00067DCC
		private void cboValue_KeyDown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			bool flag = keyCode == Keys.Return;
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

		// Token: 0x04000407 RID: 1031
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000408 RID: 1032
		public string mv_sSearch;

		// Token: 0x04000409 RID: 1033
		public string mv_sValue;

		// Token: 0x0400040A RID: 1034
		public bool mv_bSearchLike;

		// Token: 0x0400040B RID: 1035
		public bool mv_bHasSearch;

		// Token: 0x0400040C RID: 1036
		public string mv_sOldStatus;

		// Token: 0x0400040E RID: 1038
		[AccessedThroughProperty("cmdSearch")]
		private Button _cmdSearch;

		// Token: 0x0400040F RID: 1039
		[AccessedThroughProperty("lblStatus")]
		private Label _lblStatus;

		// Token: 0x04000410 RID: 1040
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000411 RID: 1041
		[AccessedThroughProperty("chkSearchLike")]
		private CheckBox _chkSearchLike;

		// Token: 0x04000412 RID: 1042
		[AccessedThroughProperty("chkSearchBranch")]
		private CheckBox _chkSearchBranch;

		// Token: 0x04000413 RID: 1043
		[AccessedThroughProperty("cboValue")]
		private ComboBox _cboValue;
	}
}
