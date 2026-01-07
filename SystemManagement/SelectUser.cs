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
	// Token: 0x02000030 RID: 48
	[DesignerGenerated]
	public partial class SelectUser : Form
	{
		// Token: 0x06000A75 RID: 2677 RVA: 0x00078030 File Offset: 0x00076430
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = SelectUser.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = SelectUser.__ENCList.Count == SelectUser.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = SelectUser.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = SelectUser.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									SelectUser.__ENCList[num] = SelectUser.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						SelectUser.__ENCList.RemoveRange(num, SelectUser.__ENCList.Count - num);
						SelectUser.__ENCList.Capacity = SelectUser.__ENCList.Count;
					}
					SelectUser.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x000783F8 File Offset: 0x000767F8
		// (set) Token: 0x06000A79 RID: 2681 RVA: 0x00078410 File Offset: 0x00076810
		internal virtual CheckedListBox lstUser
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lstUser;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lstUser = value;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x0007841C File Offset: 0x0007681C
		// (set) Token: 0x06000A7B RID: 2683 RVA: 0x00078434 File Offset: 0x00076834
		internal virtual Button cmdOK
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdOK;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdOK_Click);
				bool flag = this._cmdOK != null;
				if (flag)
				{
					this._cmdOK.Click -= value2;
				}
				this._cmdOK = value;
				flag = (this._cmdOK != null);
				if (flag)
				{
					this._cmdOK.Click += value2;
				}
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000A7C RID: 2684 RVA: 0x00078494 File Offset: 0x00076894
		// (set) Token: 0x06000A7D RID: 2685 RVA: 0x000784AC File Offset: 0x000768AC
		internal virtual Button cmdCancel
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdCancel;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdCancel_Click);
				bool flag = this._cmdCancel != null;
				if (flag)
				{
					this._cmdCancel.Click -= value2;
				}
				this._cmdCancel = value;
				flag = (this._cmdCancel != null);
				if (flag)
				{
					this._cmdCancel.Click += value2;
				}
			}
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x0007850C File Offset: 0x0007690C
		private void SelectUser_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Return;
			if (flag)
			{
				this.ProcessTabKey(true);
			}
			flag = (e.KeyCode == Keys.Escape);
			if (flag)
			{
				this.Close();
			}
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00078548 File Offset: 0x00076948
		private void SelectUser_Load(object sender, EventArgs e)
		{
			this.loadData();
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00078554 File Offset: 0x00076954
		private void loadData()
		{
			clsUser sv_oclsUser = new clsUser();
			DataSet ds = new DataSet();
			ds = sv_oclsUser.dsGetAllUser();
			bool flag;
			if (!Information.IsNothing(ds) && ds.Tables.Count >= 0)
			{
				if (ds.Tables[0].Rows.Count >= 0)
				{
					flag = false;
					goto IL_49;
				}
			}
			flag = true;
			IL_49:
			bool flag2 = flag;
			if (!flag2)
			{
				this.lstUser.Items.Clear();
				try
				{
					foreach (object obj in ds.Tables[0].Rows)
					{
						DataRow dr = (DataRow)obj;
						flag2 = (Strings.InStr("," + this.CurrUserList.ToUpper() + ",", "," + dr["PK_sUID"].ToString().ToUpper() + ",", CompareMethod.Text) <= 0);
						if (flag2)
						{
							this.lstUser.Items.Add(dr["PK_sUID"].ToString() + "::" + dr["sFullName"].ToString());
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
				this.cmdOK.Enabled = (this.lstUser.Items.Count > 0);
			}
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x000786E0 File Offset: 0x00076AE0
		private void cmdOK_Click(object sender, EventArgs e)
		{
			bool bFound = false;
			this.NewCurrUL = "";
			int num = 0;
			checked
			{
				int num2 = this.lstUser.Items.Count - 1;
				int i = num;
				bool flag;
				for (;;)
				{
					int num3 = i;
					int num4 = num2;
					if (num3 > num4)
					{
						break;
					}
					flag = this.lstUser.GetItemChecked(i);
					if (flag)
					{
						bFound = true;
						this.NewCurrUL = this.NewCurrUL + this.lstUser.Items[i].ToString().Split(new char[]
						{
							':'
						})[0] + ",";
					}
					i++;
				}
				this.bCancel = !bFound;
				flag = bFound;
				if (flag)
				{
					this.Close();
				}
				else
				{
					MessageBox.Show("Bạn chưa chọn User nào. Mời bạn chọn lại hoặc nhấn Cancel để không chọn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x000787A4 File Offset: 0x00076BA4
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x000787B0 File Offset: 0x00076BB0
		public SelectUser()
		{
			base.KeyDown += this.SelectUser_KeyDown;
			base.Load += this.SelectUser_Load;
			SelectUser.__ENCAddToList(this);
			this.CurrUserList = "";
			this.bCancel = true;
			this.NewCurrUL = "";
			this.InitializeComponent();
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x0007881C File Offset: 0x00076C1C
		public SelectUser(string txt)
		{
			base.KeyDown += this.SelectUser_KeyDown;
			base.Load += this.SelectUser_Load;
			SelectUser.__ENCAddToList(this);
			this.CurrUserList = "";
			this.bCancel = true;
			this.NewCurrUL = "";
			this.InitializeComponent();
			this.Text = txt;
		}

		// Token: 0x04000499 RID: 1177
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x0400049B RID: 1179
		[AccessedThroughProperty("lstUser")]
		private CheckedListBox _lstUser;

		// Token: 0x0400049C RID: 1180
		[AccessedThroughProperty("cmdOK")]
		private Button _cmdOK;

		// Token: 0x0400049D RID: 1181
		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		// Token: 0x0400049E RID: 1182
		public string CurrUserList;

		// Token: 0x0400049F RID: 1183
		public bool bCancel;

		// Token: 0x040004A0 RID: 1184
		public string NewCurrUL;
	}
}
