using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200001A RID: 26
	public partial class frm_GetXMLFile : Form
	{
		// Token: 0x06000289 RID: 649 RVA: 0x0001CB80 File Offset: 0x0001AF80
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_GetXMLFile.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_GetXMLFile.__ENCList.Count == frm_GetXMLFile.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_GetXMLFile.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_GetXMLFile.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_GetXMLFile.__ENCList[num] = frm_GetXMLFile.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_GetXMLFile.__ENCList.RemoveRange(num, frm_GetXMLFile.__ENCList.Count - num);
						frm_GetXMLFile.__ENCList.Capacity = frm_GetXMLFile.__ENCList.Count;
					}
					frm_GetXMLFile.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x0600028A RID: 650 RVA: 0x0001CC90 File Offset: 0x0001B090
		public frm_GetXMLFile()
		{
			base.Load += this.frm_GetXMLFile_Load;
			base.KeyDown += this.frm_GetXMLFile_KeyDown;
			frm_GetXMLFile.__ENCAddToList(this);
			this.mv_bCancel = true;
			this.InitializeComponent();
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0001CD20 File Offset: 0x0001B120
		// (set) Token: 0x0600028D RID: 653 RVA: 0x0001CD38 File Offset: 0x0001B138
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

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0001CD44 File Offset: 0x0001B144
		// (set) Token: 0x0600028F RID: 655 RVA: 0x0001CD5C File Offset: 0x0001B15C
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

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0001CD68 File Offset: 0x0001B168
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0001CD80 File Offset: 0x0001B180
		internal virtual Button cmdPath_file
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdPath_file;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdPath_file_Click);
				bool flag = this._cmdPath_file != null;
				if (flag)
				{
					this._cmdPath_file.Click -= value2;
				}
				this._cmdPath_file = value;
				flag = (this._cmdPath_file != null);
				if (flag)
				{
					this._cmdPath_file.Click += value2;
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0001CDE0 File Offset: 0x0001B1E0
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0001CDF8 File Offset: 0x0001B1F8
		internal virtual TextBox txtFilePath
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFilePath;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFilePath = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0001CE04 File Offset: 0x0001B204
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0001CE1C File Offset: 0x0001B21C
		internal virtual Button cmdNext
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdNext;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdNext_Click);
				bool flag = this._cmdNext != null;
				if (flag)
				{
					this._cmdNext.Click -= value2;
				}
				this._cmdNext = value;
				flag = (this._cmdNext != null);
				if (flag)
				{
					this._cmdNext.Click += value2;
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0001CE7C File Offset: 0x0001B27C
		// (set) Token: 0x06000297 RID: 663 RVA: 0x0001CE94 File Offset: 0x0001B294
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

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0001CEF4 File Offset: 0x0001B2F4
		// (set) Token: 0x06000299 RID: 665 RVA: 0x0001CF0C File Offset: 0x0001B30C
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

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0001CF18 File Offset: 0x0001B318
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0001CF30 File Offset: 0x0001B330
		internal virtual Panel Panel1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Panel1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Panel1 = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0001CF3C File Offset: 0x0001B33C
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0001CF54 File Offset: 0x0001B354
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

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0001CF60 File Offset: 0x0001B360
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0001CF78 File Offset: 0x0001B378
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

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0001CF84 File Offset: 0x0001B384
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0001CF9C File Offset: 0x0001B39C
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

		// Token: 0x060002A3 RID: 675 RVA: 0x0001D760 File Offset: 0x0001BB60
		private void cmdPath_file_Click(object sender, EventArgs e)
		{
			OpenFileDialog sv_oDiag = new OpenFileDialog();
			sv_oDiag.Title = "Chọn file XML chứa cấu hình";
			sv_oDiag.Filter = "XML files|*.xml";
			bool flag = sv_oDiag.ShowDialog() == DialogResult.OK;
			if (flag)
			{
				this.txtFilePath.Text = sv_oDiag.FileName;
				flag = this.TestXMLFile(sv_oDiag.FileName);
				if (flag)
				{
					this.cmdNext.Enabled = true;
					globalModule.gv_sXMLFilePath = sv_oDiag.FileName;
					this.ToolTip1.SetToolTip(this.txtFilePath, sv_oDiag.FileName);
				}
				else
				{
					MessageBox.Show("Bạn chưa chọn đúng file lưu cấu hình. Mời bạn chọn lại!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.cmdNext.Enabled = false;
					this.cmdPath_file.Focus();
					globalModule.gv_sXMLFilePath = "";
				}
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0001D82C File Offset: 0x0001BC2C
		private bool TestXMLFile(string pv_sFilePath)
		{
			DataSet DS = new DataSet();
			bool TestXMLFile;
			try
			{
				DS.ReadXml(pv_sFilePath);
				bool flag = DS.Tables.Count == 6;
				if (flag)
				{
					bool flag2 = DS.Tables.Contains("Sys_ToolBarButton") & DS.Tables.Contains("Sys_ROLES") & DS.Tables.Contains("Sys_Params") & DS.Tables.Contains("Sys_USERS") & DS.Tables.Contains("Sys_RFU") & DS.Tables.Contains("Sys_Functions");
					if (flag2)
					{
						TestXMLFile = true;
					}
					else
					{
						TestXMLFile = false;
					}
				}
				else
				{
					TestXMLFile = false;
				}
			}
			catch (Exception ex)
			{
				TestXMLFile = false;
			}
			return TestXMLFile;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0001D908 File Offset: 0x0001BD08
		private void frm_GetXMLFile_Load(object sender, EventArgs e)
		{
			globalModule.gv_sXMLFilePath = "";
			this.txtFilePath.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0001D934 File Offset: 0x0001BD34
		private void cmdNext_Click(object sender, EventArgs e)
		{
			frm_ConfigurationOutput sv_oForm = new frm_ConfigurationOutput();
			sv_oForm.mv_bOutIn = false;
			sv_oForm.Text = "Nhập cấu hình từ file XML";
			sv_oForm.GroupBox2.Text = "Tùy chọn nhập dữ liệu cho User";
			sv_oForm.optAllRoles.Text = "Nhập tất cả các Role của User";
			sv_oForm.optIncludingRolesOfUser.Text = "Nhập cả Role của User";
			sv_oForm.optOnlyUser.Text = "Chỉ nhập dữ liệu người dùng";
			sv_oForm.optOnlySelectedRoles.Text = "Chỉ nhập Role được chọn";
			sv_oForm.cmdXMLOutput.Text = "Full Import";
			sv_oForm.cmdSave.Text = "Nhập theo tùy chọn";
			sv_oForm.mv_oRoleNode = (TreeNode)globalModule.gv_oMainForm.tvwAdminSystem.Nodes[0].Nodes[3].Clone();
			this.Close();
			sv_oForm.ShowDialog();
			this.mv_bCancel = sv_oForm.mv_bCancel;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0001DA20 File Offset: 0x0001BE20
		private void frm_GetXMLFile_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Escape;
			if (flag)
			{
				this.Close();
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0001DA44 File Offset: 0x0001BE44
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.mv_bCancel = true;
			this.Close();
		}

		// Token: 0x0400010F RID: 271
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000110 RID: 272
		public bool mv_bCancel;

		// Token: 0x04000112 RID: 274
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000113 RID: 275
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000114 RID: 276
		[AccessedThroughProperty("cmdPath_file")]
		private Button _cmdPath_file;

		// Token: 0x04000115 RID: 277
		[AccessedThroughProperty("txtFilePath")]
		private TextBox _txtFilePath;

		// Token: 0x04000116 RID: 278
		[AccessedThroughProperty("cmdNext")]
		private Button _cmdNext;

		// Token: 0x04000117 RID: 279
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x04000118 RID: 280
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip _ToolTip1;

		// Token: 0x04000119 RID: 281
		[AccessedThroughProperty("Panel1")]
		private Panel _Panel1;

		// Token: 0x0400011A RID: 282
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400011B RID: 283
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x0400011C RID: 284
		[AccessedThroughProperty("Label3")]
		private Label _Label3;
	}
}
