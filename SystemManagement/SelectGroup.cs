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
	// Token: 0x0200002F RID: 47
	[DesignerGenerated]
	public partial class SelectGroup : Form
	{
		// Token: 0x06000A65 RID: 2661 RVA: 0x00077838 File Offset: 0x00075C38
		public SelectGroup()
		{
			base.KeyDown += this.SelectUser_KeyDown;
			base.Load += this.SelectUser_Load;
			SelectGroup.__ENCAddToList(this);
			this.CurrGroupList = "";
			this.bCancel = true;
			this.NewCurrGL = "";
			this.InitializeComponent();
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x000778A0 File Offset: 0x00075CA0
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = SelectGroup.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = SelectGroup.__ENCList.Count == SelectGroup.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = SelectGroup.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = SelectGroup.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									SelectGroup.__ENCList[num] = SelectGroup.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						SelectGroup.__ENCList.RemoveRange(num, SelectGroup.__ENCList.Count - num);
						SelectGroup.__ENCList.Capacity = SelectGroup.__ENCList.Count;
					}
					SelectGroup.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x00077C4C File Offset: 0x0007604C
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x00077C64 File Offset: 0x00076064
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

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00077CC4 File Offset: 0x000760C4
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x00077CDC File Offset: 0x000760DC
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

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x00077D3C File Offset: 0x0007613C
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x00077D54 File Offset: 0x00076154
		internal virtual CheckedListBox lstGroup
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lstGroup;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lstGroup = value;
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00077D60 File Offset: 0x00076160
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

		// Token: 0x06000A70 RID: 2672 RVA: 0x00077D9C File Offset: 0x0007619C
		private void SelectUser_Load(object sender, EventArgs e)
		{
			this.loadData();
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00077DA8 File Offset: 0x000761A8
		private void loadData()
		{
			clsUser sv_oclsUser = new clsUser();
			DataSet ds = new DataSet();
			ds = sv_oclsUser.dsGetAllGroupUser();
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
				this.lstGroup.Items.Clear();
				try
				{
					foreach (object obj in ds.Tables[0].Rows)
					{
						DataRow dr = (DataRow)obj;
						flag2 = (Strings.InStr("," + this.CurrGroupList.ToUpper() + ",", string.Concat(new string[]
						{
							",",
							dr["GroupID"].ToString(),
							"#",
							dr["GroupName"].ToString(),
							","
						}), CompareMethod.Text) <= 0);
						if (flag2)
						{
							this.lstGroup.Items.Add(dr["GroupID"].ToString() + "#" + dr["GroupName"].ToString());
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
				this.cmdOK.Enabled = (this.lstGroup.Items.Count > 0);
			}
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00077F68 File Offset: 0x00076368
		private void cmdOK_Click(object sender, EventArgs e)
		{
			bool bFound = false;
			this.NewCurrGL = "";
			int num = 0;
			checked
			{
				int num2 = this.lstGroup.Items.Count - 1;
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
					flag = this.lstGroup.GetItemChecked(i);
					if (flag)
					{
						bFound = true;
						this.NewCurrGL = this.NewCurrGL + this.lstGroup.Items[i].ToString() + ",";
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
					MessageBox.Show("Bạn chưa chọn Group nào. Mời bạn chọn lại hoặc nhấn Cancel để không chọn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00078014 File Offset: 0x00076414
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x04000491 RID: 1169
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000493 RID: 1171
		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		// Token: 0x04000494 RID: 1172
		[AccessedThroughProperty("cmdOK")]
		private Button _cmdOK;

		// Token: 0x04000495 RID: 1173
		[AccessedThroughProperty("lstGroup")]
		private CheckedListBox _lstGroup;

		// Token: 0x04000496 RID: 1174
		public string CurrGroupList;

		// Token: 0x04000497 RID: 1175
		public bool bCancel;

		// Token: 0x04000498 RID: 1176
		public string NewCurrGL;
	}
}
